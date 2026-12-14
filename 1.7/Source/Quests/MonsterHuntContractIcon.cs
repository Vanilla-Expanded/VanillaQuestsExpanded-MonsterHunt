using System.Collections.Generic;
using RimWorld.Planet;
using UnityEngine;
using VEF.Graphics;
using VEF.Monsters;
using Verse;

namespace VQEMonsterHunt
{
    [StaticConstructorOnStartup]
    public class MonsterHuntContractIcon : IExposable
    {
        private const int Size = 256;
        private const float HeadScale = 1.64f;
        private static readonly Texture2D Background = ContentFinder<Texture2D>.Get("UI/MapIcons/QuestIcon_MonsterContract");
        // World sites and quest titles share the same composited texture for an appearance.
        private static readonly Dictionary<(MonsterAttributeDef, Color, Gender), Texture2D> Icons = new();
        private MonsterAttributeDef head;
        private Color color = Color.white;
        private Gender gender;
        private Material cachedWorldMaterial;

        public Material WorldMaterial => cachedWorldMaterial ??= MaterialPool.MatFrom(Texture,
            ShaderDatabase.WorldOverlayTransparentLit, Color.white, WorldMaterials.WorldObjectRenderQueue);

        public MonsterHuntContractIcon() { }

        public MonsterHuntContractIcon(MonsterAttributeDef head, Color color, Gender gender)
        {
            this.head = head;
            this.color = color;
            this.gender = gender;
        }

        public Texture2D Texture
        {
            get
            {
                if (head == null)
                    return Background;
                var key = (head, color, gender);
                if (!Icons.TryGetValue(key, out Texture2D texture))
                {
                    texture = CreateTexture();
                    Icons.Add(key, texture);
                }
                return texture;
            }
        }

        private Texture2D CreateTexture()
        {
            Color[] pixels = new Color[Size * Size];
            AddLayer(pixels, Background, Color.white, 1f);
            bool female = gender == Gender.Female;
            string outlinePath = female && !head.femaleOutlinePath.NullOrEmpty() ? head.femaleOutlinePath : head.outlinePath;
            string headPath = female && !head.femaleTexturePath.NullOrEmpty() ? head.femaleTexturePath : head.texturePath;
            if (!outlinePath.NullOrEmpty())
                AddLayer(pixels, SouthTexture(outlinePath), Color.black, HeadScale);
            AddLayer(pixels, SouthTexture(headPath), color, HeadScale);

            Texture2D result = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            result.name = "VQEMH_MonsterContract_" + head.defName;
            result.wrapMode = TextureWrapMode.Clamp;
            result.SetPixels(pixels);
            result.Apply(false, true);
            return result;
        }

        private static Texture2D SouthTexture(string path)
        {
            return (Texture2D)GraphicDatabase.Get<Graphic_Multi>(path, ShaderDatabase.Cutout,
                Vector2.one, Color.white).MatSouth.mainTexture;
        }

        private static void AddLayer(Color[] destination, Texture2D source, Color tint, float scale)
        {
            Texture2D readable = TextureUtils.GetReadableTexture(source);
            try
            {
                int width = Mathf.RoundToInt(Size * scale);
                int offset = (Size - width) / 2;
                // Head art has transparent padding, so its scaled layer can extend past the icon canvas.
                int start = Mathf.Max(0, offset);
                int end = Mathf.Min(Size, offset + width);
                for (int y = start; y < end; y++)
                {
                    for (int x = start; x < end; x++)
                    {
                        Color foreground = readable.GetPixelBilinear((x - offset + 0.5f) / width,
                            (y - offset + 0.5f) / width) * tint;
                        int index = y * Size + x;
                        Color background = destination[index];
                        float alpha = foreground.a + background.a * (1f - foreground.a);
                        if (alpha <= 0f)
                            continue;
                        Color combined = (foreground * foreground.a + background * background.a * (1f - foreground.a)) / alpha;
                        combined.a = alpha;
                        destination[index] = combined;
                    }
                }
            }
            finally
            {
                Object.Destroy(readable);
            }
        }

        public void ExposeData()
        {
            Scribe_Defs.Look(ref head, "head");
            Scribe_Values.Look(ref color, "color", Color.white);
            Scribe_Values.Look(ref gender, "gender");
        }
    }
}
