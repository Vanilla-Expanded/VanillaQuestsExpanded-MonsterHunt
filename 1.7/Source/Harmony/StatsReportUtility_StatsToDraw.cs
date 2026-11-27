using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace VEF.Monsters
{
    [HarmonyPatch(typeof(StatsReportUtility), "StatsToDraw", new[] { typeof(Thing) })]
    public static class VEF_Monsters_StatsReportUtility_StatsToDraw_Patch
    {
        public static IEnumerable<StatDrawEntry> Postfix(IEnumerable<StatDrawEntry> __result, Thing thing)
        {
            Pawn pawn = thing as Pawn;
            CompMonsterWithAttributes comp = pawn?.MonsterAttributes;

           
            foreach (StatDrawEntry entry in __result)
            {
                if (comp != null && comp.Props.useProceduralDescription && entry.category == StatCategoryDefOf.BasicsImportant && entry.DisplayPriorityWithinCategory == 99999)
                {
                    entry.SetReportText(comp.Description);
                }

                yield return entry;
            }
        }
    }
}
