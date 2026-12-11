using RimWorld;
using System.Collections.Generic;
using UnityEngine;
using VEF.Monsters;
using Verse;

namespace VQEMonsterHunt
{
   
    public class Building_MonsterSculpture : Building_Art
    {
        //I have tried to cache as many things as possible here to avoid tps impact. I may have overdone it
        public string cachedName;
        public int cachedPowerlevel;
        public float partsScale;
        public Color cachedColor;
        
        public MonsterAttributeDef cachedBodyAttribute;
        public List<MonsterAttributeDef> cachedHeadAttributes= new List<MonsterAttributeDef>();
        public List<MonsterAttributeDef> cachedTailAttributes = new List<MonsterAttributeDef>();
        public List<MonsterAttributeDef> cachedAttachmentAttributes = new List<MonsterAttributeDef>();
        public List<MonsterAttributeDef> cachedWingsAttributes = new List<MonsterAttributeDef>();

        public Graphic_Multi cachedBodyOutlineGraphic;
        public Graphic_Multi cachedBodyMainGraphic;
        private List<MonsterPartGraphic> cachedHeadGraphics;
        private List<MonsterPartGraphic> cachedTailGraphics;
        private List<MonsterPartGraphic> cachedAttachmentGraphics;
        private List<MonsterPartGraphic> cachedWingsGraphics;

        private readonly List<SculptureDrawEntry>[] cachedDrawEntriesByRotation = new List<SculptureDrawEntry>[4];

        private Verse.Graphic cachedMinifiedGraphic;

        public override Verse.Graphic Graphic
        {
            get
            {
                if (Spawned)
                    return base.Graphic;

                return cachedMinifiedGraphic ??= GraphicDatabase.Get<Graphic_Single>("Things/Building/Trophy/TrophyPodium_MenuIcon", ShaderDatabase.Cutout, new Vector2(4,4), Color.white);
            }
        }

        public Graphic_Multi GetBodyOutlineGraphic{  
            get { 
                if(cachedBodyOutlineGraphic is null)
                {
                    Vector2 scale = new Vector2(partsScale, partsScale);
                    Log.Message(scale);
                    cachedBodyOutlineGraphic= (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(cachedBodyAttribute.outlinePath, ShaderTypeDefOf.Cutout.Shader, scale, Color.black);
                }
                return cachedBodyOutlineGraphic;         
            } 
        }       

        public Graphic_Multi GetBodyMainGraphic{
            get
            {
                if (cachedBodyMainGraphic is null)
                {
                    Vector2 scale = new Vector2(partsScale, partsScale);
                    cachedBodyMainGraphic = (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(cachedBodyAttribute.texturePath, cachedBodyAttribute.shaderOverride?.Shader ?? ShaderTypeDefOf.Cutout.Shader, scale, cachedColor);
                }
                return cachedBodyMainGraphic;
            }
        }

        private List<MonsterPartGraphic> GeneratePartGraphics(List<MonsterAttributeDef> attributes, float attachmentScale, List<DrawData> attachmentPoints)
        {
            List<MonsterPartGraphic> graphics = new List<MonsterPartGraphic>();

            Vector2 scale = Vector2.one * partsScale * attachmentScale;

            foreach (MonsterAttributeDef attribute in attributes)
            {
                graphics.Add(new MonsterPartGraphic
                {
                    outlineGraphic = (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(attribute.outlinePath,ShaderTypeDefOf.Cutout.Shader,scale,Color.black),
                    mainGraphic = (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(attribute.texturePath,attribute.shaderOverride?.Shader ?? ShaderTypeDefOf.Cutout.Shader,scale,cachedColor),
                    drawOffsets = attachmentPoints
                });
            }

            return graphics;
        }

        public List<MonsterPartGraphic> HeadGraphics => cachedHeadGraphics ??= GeneratePartGraphics(cachedHeadAttributes,cachedBodyAttribute.headAttachmentScale,cachedBodyAttribute.headAttachmentPoints);
        public List<MonsterPartGraphic> TailGraphics => cachedTailGraphics ??= GeneratePartGraphics(cachedTailAttributes,cachedBodyAttribute.tailAttachmentScale,cachedBodyAttribute.tailAttachmentPoints);
        public List<MonsterPartGraphic> AttachmentsGraphics => cachedAttachmentGraphics ??= GeneratePartGraphics(cachedAttachmentAttributes, cachedBodyAttribute.genericAttachmentScale, cachedBodyAttribute.genericAttachmentPoints);
        public List<MonsterPartGraphic> WingGraphics => cachedWingsGraphics ??= GeneratePartGraphics(cachedWingsAttributes,cachedBodyAttribute.wingAttachmentScale,cachedBodyAttribute.wingAttachmentPoints);

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref cachedName, "cachedName");
            Scribe_Values.Look(ref cachedPowerlevel, "cachedPowerlevel");
            Scribe_Values.Look(ref partsScale, "partsScale");
            Scribe_Defs.Look(ref cachedBodyAttribute, "cachedBodyAttribute");
            Scribe_Collections.Look(ref cachedHeadAttributes, "cachedHeadAttributes", LookMode.Def);
            Scribe_Collections.Look(ref cachedTailAttributes, "cachedTailAttributes", LookMode.Def);
            Scribe_Collections.Look(ref cachedAttachmentAttributes, "cachedAttachmentAttributes", LookMode.Def);
            Scribe_Collections.Look(ref cachedWingsAttributes, "cachedWingsAttributes", LookMode.Def);

            Scribe_Values.Look(ref cachedColor, "cachedColor");

            if (Scribe.mode == LoadSaveMode.PostLoadInit)
                ResetAllSculptureCaches();
        }

        public void ResetAllSculptureCaches()
        {
            cachedBodyOutlineGraphic = null;
            cachedBodyMainGraphic = null;

            cachedHeadGraphics = null;
            cachedTailGraphics = null;
            cachedAttachmentGraphics = null;
            cachedWingsGraphics = null;

            for (int i = 0; i < cachedDrawEntriesByRotation.Length; i++)
                cachedDrawEntriesByRotation[i] = null;
        }

        public override string LabelNoCount
        {
            get
            {
                return !cachedName.NullOrEmpty() ? "VQEMH_Trophy".Translate(cachedName) : base.LabelNoCount;
            }
        }

        private int GetLayer(SculpturePart part, bool outline, Rot4 rotation)
        {
            //This directly converted from the pawnrendernodes numbers I more or less randomly asigned...
            switch (part)
            {
                case SculpturePart.Body:
                    return outline ? 0 : 12;

                case SculpturePart.Head:
                    switch (rotation.AsInt)
                    {
                        case 0: return outline ? 4 : 10;
                        case 1: return outline ? 8 : 14;
                        case 2: return outline ? 10 : 16;
                        default: return outline ? 8 : 14;
                    }

                case SculpturePart.Tail:
                    return rotation == Rot4.North ? (outline ? 8 : 16) : (outline ? -4 : -2);

                case SculpturePart.Attachment:
                    switch (rotation.AsInt)
                    {
                        case 0: return outline ? 6 : 14;
                        case 1: return outline ? 10 : 16;
                        case 2: return outline ? 8 : 14;
                        default: return outline ? 10 : 16;
                    }

                case SculpturePart.Wings:
                    switch (rotation.AsInt)
                    {
                        case 0: return outline ? 6 : 7;
                        case 1: return outline ? 10 : 16;
                        case 2: return outline ? 8 : 14;
                        default: return outline ? 10 : 16;
                    }

                default:
                    return 0;
            }
        }

        private static int CompareDrawEntries(SculptureDrawEntry a, SculptureDrawEntry b)
        {
            int result = a.layer.CompareTo(b.layer);
            return result != 0 ? result : a.order.CompareTo(b.order);
        }

        private void AddDrawEntry(List<SculptureDrawEntry> entries, Graphic_Multi graphic, Vector3 offset, int layer, ref int order)
        {
            if (graphic == null)
                return;

            entries.Add(new SculptureDrawEntry
            {
                graphic = graphic,
                offset = offset,
                layer = layer,
                order = order++
            });
        }

        private void AddPartDrawEntries(List<SculptureDrawEntry> entries, List<MonsterPartGraphic> graphics, SculpturePart part, Rot4 rotation, ref int order)
        {
            if (graphics.NullOrEmpty())
                return;

            for (int i = 0; i < graphics.Count; i++)
            {
                MonsterPartGraphic graphic = graphics[i];

                Vector3 offset = graphic.drawOffsets != null && i < graphic.drawOffsets.Count && graphic.drawOffsets[i] != null
                    ? graphic.drawOffsets[i].OffsetForRot(rotation) : Vector3.zero;

                AddDrawEntry(entries, graphic.outlineGraphic, offset, GetLayer(part, true, rotation), ref order);
                AddDrawEntry(entries, graphic.mainGraphic, offset, GetLayer(part, false, rotation), ref order);
            }
        }

        private List<SculptureDrawEntry> BuildDrawEntries(Rot4 rotation)
        {
            List<SculptureDrawEntry> entries = new List<SculptureDrawEntry>();
            int order = 0;

            AddDrawEntry(entries, GetBodyOutlineGraphic, Vector3.zero, GetLayer(SculpturePart.Body, true, rotation), ref order);
            AddDrawEntry(entries, GetBodyMainGraphic, Vector3.zero, GetLayer(SculpturePart.Body, false, rotation), ref order);

            AddPartDrawEntries(entries, HeadGraphics, SculpturePart.Head, rotation, ref order);
            AddPartDrawEntries(entries, TailGraphics, SculpturePart.Tail, rotation, ref order);
            AddPartDrawEntries(entries, AttachmentsGraphics, SculpturePart.Attachment, rotation, ref order);
            AddPartDrawEntries(entries, WingGraphics, SculpturePart.Wings, rotation, ref order);

            entries.Sort(CompareDrawEntries);

            return entries;
        }

        private List<SculptureDrawEntry> GetDrawEntries()
        {
            int rotationIndex = Rotation.AsInt;

            return cachedDrawEntriesByRotation[rotationIndex] ??= BuildDrawEntries(Rotation);
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            base.DrawAt(drawLoc, flip);

            Vector3 drawPos = DrawPos + Altitudes.AltIncVect + new Vector3(0f, 0f, 0.5f);
            List<SculptureDrawEntry> entries = GetDrawEntries();

            for (int i = 0; i < entries.Count; i++)
            {
                SculptureDrawEntry entry = entries[i];
                Vector3 position = drawPos + entry.offset;
                position.y += (i + 1) * Altitudes.AltInc;

                entry.graphic.DrawFromDef(position, Rotation, null, 0);
            }
        }
    }


}

