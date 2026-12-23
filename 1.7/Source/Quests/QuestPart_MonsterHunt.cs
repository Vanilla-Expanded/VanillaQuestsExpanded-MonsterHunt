using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using VEF.Monsters;
using VEF.Storyteller;
using Verse;

namespace VQEMonsterHunt
{
    [StaticConstructorOnStartup]
    public class QuestPart_MonsterHunt : QuestPartActivable, IQuestTitleIcon
    {
        public MonsterHuntSite site;
        public MonsterData monsterData;
        public List<PawnKindDef> helperKinds = [];
        public Pawn monster;
        public Faction requestingFaction;
        public int durationTicks;
        public bool isContract;
        public string siteMapGeneratedSignal;
        public string siteMapRemovedSignal;
        public string siteDestroyedSignal;
        public string successSignal;
        private Texture2D titleIcon;

        public Texture2D TitleIcon => titleIcon ??= Create(monsterData);

        private TimeoutComp SiteTimeout => site.GetComponent<TimeoutComp>();

        public override IEnumerable<GlobalTargetInfo> QuestLookTargets
        {
            get
            {
                if (site != null && !site.Destroyed)
                    yield return site;
            }
        }

        public override IEnumerable<Faction> InvolvedFactions
        {
            get { yield return requestingFaction; }
        }

        public override string ExpiryInfoPart => quest.Historical || site is null || SiteTimeout.Active is false ? null : "VQEMH_HuntTimeRemaining".Translate(SiteTimeout.TicksLeft.ToStringTicksToPeriod());

        public override string DescriptionPart => quest.State == QuestState.NotYetAccepted ? ExpiryInfoPart : null;
        private const int Size = 256;
        private const float HeadScale = 1.64f;
        private static readonly Texture2D Background = ContentFinder<Texture2D>.Get("UI/MapIcons/QuestIcon_MonsterContract");

        protected override void Enable(SignalArgs receivedArgs)
        {
            base.Enable(receivedArgs);
            SiteTimeout.StartTimeout(durationTicks);
        }

        protected override void ProcessQuestSignal(Signal signal)
        {
            if (quest.Historical)
                return;
            if (signal.tag == siteMapGeneratedSignal)
            {
                SiteTimeout.StopTimeout();
                quest.Accept(null);
            }
            else if (signal.tag == siteMapRemovedSignal || signal.tag == siteDestroyedSignal)
            {
                if (monster is not null && Find.WorldPawns.GetSituation(monster) != WorldPawnSituation.Free)
                {
                    if (signal.tag == siteDestroyedSignal)
                    {
                        site = null;
                    }
                    return;
                }
                Fail(SiteTimeout.Passed
                    ? isContract ? "VQEMH_ContractDeadline" : "VQEMH_HuntDeadline"
                    : isContract ? "VQEMH_ContractRetreated" : "VQEMH_HuntRetreated");
            }
        }

        public override void Notify_PawnDiscarded(Pawn pawn)
        {
            if (pawn == monster && quest.Historical is false)
            {
                Fail(isContract ? "VQEMH_ContractRetreated" : "VQEMH_HuntRetreated");
            }
        }

        private void Fail(string message)
        {
            Messages.Message(message.Translate(monsterData.Label), MessageTypeDefOf.NegativeEvent, false);
            quest.End(QuestEndOutcome.Fail);
        }

        public override void Notify_PawnKilled(Pawn pawn, DamageInfo? dinfo)
        {
            if (pawn == monster && quest.Historical is false)
            {
                if (isContract)
                {
                    Find.SignalManager.SendSignal(new Signal(successSignal));
                }
                quest.End(QuestEndOutcome.Success);
            }
        }

        public override void Cleanup()
        {
            base.Cleanup();
            monster = null;
            if (site?.Spawned is true && site.HasMap is false)
            {
                site.Destroy();
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref site, "site");
            Scribe_Deep.Look(ref monsterData, "monsterData");
            Scribe_Collections.Look(ref helperKinds, "helperKinds", LookMode.Def);
            Scribe_References.Look(ref monster, "monster");
            Scribe_References.Look(ref requestingFaction, "requestingFaction");
            Scribe_Values.Look(ref durationTicks, "durationTicks");
            Scribe_Values.Look(ref isContract, "isContract");
            Scribe_Values.Look(ref siteMapGeneratedSignal, "siteMapGeneratedSignal");
            Scribe_Values.Look(ref siteMapRemovedSignal, "siteMapRemovedSignal");
            Scribe_Values.Look(ref siteDestroyedSignal, "siteDestroyedSignal");
            Scribe_Values.Look(ref successSignal, "successSignal");
        }

        private static Texture2D Create(MonsterData monster)
        {
            var head = monster.attributes.FirstOrDefault(x => x.category == VEF.Monsters.InternalDefOf.VQEMH_Head);
            if (head is null)
            {
                return Background;
            }

            var female = monster.gender == Gender.Female;
            string outlinePath = female && !head.femaleOutlinePath.NullOrEmpty() ? head.femaleOutlinePath : head.outlinePath;
            string headPath = female && !head.femaleTexturePath.NullOrEmpty() ? head.femaleTexturePath : head.texturePath;
            var shader = head.shaderOverride?.Shader ?? ShaderDatabase.Cutout;

            var pixels = ReadLayer(Background, 1f);
            if (!outlinePath.NullOrEmpty())
            {
                BlendLayer(pixels, ReadLayer(SouthMaterial(outlinePath, ShaderDatabase.Cutout, Color.white).mainTexture, HeadScale), null, Color.black);
            }
            Color headColor = head.neverTint ? Color.white : monster.leatherColor;
            var headMaterial = SouthMaterial(headPath, shader, headColor);
            var mask = shader.SupportsMaskTex() ? ReadLayer(headMaterial.GetMaskTexture(), HeadScale) : null;
            BlendLayer(pixels, ReadLayer(headMaterial.mainTexture, HeadScale), mask, headColor);

            var result = new Texture2D(Size, Size, TextureFormat.RGBA32, true)
            {
                name = $"VQEMH_MonsterContract_{head.defName}",
                wrapMode = TextureWrapMode.Clamp
            };
            result.SetPixels32(pixels);
            result.Apply(true, true);
            return result;
        }

        private static Material SouthMaterial(string path, Shader shader, Color color)
        {
            return GraphicDatabase.Get<Graphic_Multi>(path, shader, Vector2.one, color).MatSouth;
        }

        private static Color32[] ReadLayer(Texture texture, float scale)
        {
            var previous = RenderTexture.active;
            var target = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32);
            var visible = 1f / scale;
            Graphics.Blit(texture, target, Vector2.one * visible, Vector2.one * ((1f - visible) / 2f));
            RenderTexture.active = target;
            var readable = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            readable.ReadPixels(new Rect(0f, 0f, Size, Size), 0, 0);
            var pixels = readable.GetPixels32();
            Object.Destroy(readable);
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target);
            return pixels;
        }

        private static void BlendLayer(Color32[] pixels, Color32[] layer, Color32[] mask, Color color)
        {
            for (var i = 0; i < pixels.Length; i++)
            {
                if (layer[i].a == 0)
                {
                    continue;
                }
                Color bottom = pixels[i];
                Color top = layer[i];
                top *= mask is null ? color : Color.Lerp(Color.white, color, mask[i].r / 255f);
                var bottomAlpha = bottom.a * (1f - top.a);
                var alpha = top.a + bottomAlpha;
                var blended = (top * top.a + bottom * bottomAlpha) / alpha;
                blended.a = alpha;
                pixels[i] = blended;
            }
        }
    }
}