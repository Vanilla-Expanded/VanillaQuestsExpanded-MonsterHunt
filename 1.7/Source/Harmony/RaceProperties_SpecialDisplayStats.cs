using HarmonyLib;
using RimWorld;
using System.Collections.Generic;

using Verse;
using System.Linq;
namespace VEF.Monsters
{
    [HarmonyPatch(typeof(RaceProperties), nameof(RaceProperties.SpecialDisplayStats))]
    public static class VEF_Monsters_RaceProperties_SpecialDisplayStats_Patch
    {
        public static IEnumerable<StatDrawEntry> Postfix(IEnumerable<StatDrawEntry> __result, ThingDef parentDef, StatRequest req)
        {
            Pawn pawn = req.Pawn ?? req.Thing as Pawn;
            CompMonsterWithAttributes comp = pawn?.MonsterAttributes;

            foreach (StatDrawEntry entry in __result)
            {
                if (comp != null && comp.Props.useProceduralDescription && entry.category == StatCategoryDefOf.BasicsPawn && entry.DisplayPriorityWithinCategory == 4205)
                {
                    entry.SetReportText(comp.Description);
                }

                yield return entry;
            }
        }
    }
}
