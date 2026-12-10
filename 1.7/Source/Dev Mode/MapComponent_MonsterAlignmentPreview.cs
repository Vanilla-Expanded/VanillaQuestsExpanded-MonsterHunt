using UnityEngine;
using Verse;
using VEF.Monsters;

namespace VQEMonsterHunt
{
    public class MapComponent_MonsterAlignmentPreview : MapComponent
    {
        public MapComponent_MonsterAlignmentPreview(Map map) : base(map) { }

        public override void MapComponentOnGUI()
        {
            if (!Prefs.DevMode || Find.CurrentMap != map) return;
            GameFont oldFont = Text.Font;
            TextAnchor oldAnchor = Text.Anchor;
            Color oldColor = GUI.color;
            foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
            {
                if (pawn.MonsterAttributes?.alignmentPreview != true) continue;
                if (!Find.CameraDriver.CurrentViewRect.ExpandedBy(5).Contains(pawn.Position)) continue;
                Vector2 labelPosition = GenMapUI.LabelDrawPosFor(pawn.Position + new IntVec3(0, 0, -4));
                GenMapUI.DrawThingLabel(labelPosition, pawn.Name.ToStringShort, Color.white);
            }
            Text.Font = oldFont;
            Text.Anchor = oldAnchor;
            GUI.color = oldColor;
        }
    }
}
