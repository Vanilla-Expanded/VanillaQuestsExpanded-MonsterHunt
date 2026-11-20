using HarmonyLib;
using RimWorld;
using VEF.Monsters;
using Verse;

namespace VEF.Monsters
{
    [HarmonyPatch(typeof(InspectPaneUtility), "DoTabs")]
    public static class VEF_Monsters_InspectPaneUtility_DoTabs_Patch
    {
        public static void Prefix(IInspectPane pane)
        {
            if (pane.CurTabs == null || Current.Game == null || Find.CurrentMap == null)
            {
                return;
            }

            Thing thing = Find.Selector.SingleSelectedThing;
            Thing pawn = thing as Pawn ?? (thing as Corpse)?.InnerPawn;

            string label = pawn?.TryGetComp<CompMonsterWithAttributes>() is CompMonsterWithAttributes comp
                ? comp.Props.tabLabel
                : "VQEMH_TabMonster";

            foreach (InspectTabBase tab in pane.CurTabs)
            {
                if (tab is ITab_MonsterAttributes)
                {
                    tab.labelKey = label;
                    break;
                }
            }
        }
    }
}