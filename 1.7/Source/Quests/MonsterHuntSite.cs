using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace VQEMonsterHunt
{
    public class MonsterHuntSite : Site
    {
        private const float TileDrawSize = 0.7f;
        private const float UprightRotation = 90f;
        public Quest quest;
        private Material material;

        public QuestPart_MonsterHunt Hunt => quest.GetFirstPartOfType<QuestPart_MonsterHunt>();
        public override Texture2D ExpandingIcon => Hunt?.TitleIcon ?? base.ExpandingIcon;
        public override Color ExpandingIconColor => Color.white;
        public override Material Material => material ??= Hunt is null ? base.Material : MaterialPool.MatFrom(Hunt.TitleIcon, ShaderDatabase.WorldOverlayTransparentLit, Color.white, WorldMaterials.WorldObjectRenderQueue);

        public override void Print(LayerSubMesh subMesh)
        {
            var altitude = 0.03f + Rand.RangeSeeded(0f, 0.01f, ID) + def.drawAltitudeOffset;
            WorldRendererUtility.PrintQuadTangentialToPlanet(DrawPos, TileDrawSize * Tile.Layer.AverageTileSize, altitude, subMesh, rotation: UprightRotation);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref quest, "quest");
        }
    }
}