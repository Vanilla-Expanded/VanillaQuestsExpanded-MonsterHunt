using System.Collections.Generic;
using System.Text;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VEF.Monsters
{
    [HarmonyPatch(typeof(StatWorker))]
    [HarmonyPatch("GetOffsetsAndFactorsExplanation")]
    public class VEF_Monsters_StatWorker_GetOffsetsAndFactorsExplanation_Patch
    {
        public static string whitespace = "";
        [HarmonyPostfix]
        public static void ApplyStatModifiersExplanations(StatDef ___stat, StatRequest req, StringBuilder sb, StatWorker __instance)
        {
            Pawn pawn = req.Thing as Pawn;
            if (pawn != null)
            {
                if (pawn?.TryGetComp<CompMonsterWithAttributes>() is CompMonsterWithAttributes comp)
                {

                    bool flag2 = false;
                    List<MonsterAttributeDef> attributeListForReading = comp.attributes;
                    for (int num4 = 0; num4 < attributeListForReading.Count; num4++)
                    {

                        float statOffsetFromList3 = attributeListForReading[num4].statOffsets.GetStatOffsetFromList(___stat);
                        if (statOffsetFromList3 != 0f)
                        {
                            if (!flag2)
                            {
                                sb.AppendLine(whitespace + "VQEMH_StatsReport_Attributes".Translate());
                                flag2 = true;
                            }
                            sb.AppendLine(whitespace + "    " + attributeListForReading[num4].LabelCap + ": " + __instance.ValueToString(statOffsetFromList3, finalized: false, ToStringNumberSense.Offset));
                        }
                        float statFactorFromList3 = attributeListForReading[num4].statFactors.GetStatFactorFromList(___stat);
                        if (statFactorFromList3 != 1f)
                        {
                            if (!flag2)
                            {
                                sb.AppendLine(whitespace + "VQEMH_StatsReport_Attributes".Translate());
                                flag2 = true;
                            }
                            sb.AppendLine(whitespace + "    " + attributeListForReading[num4].LabelCap + ": " + __instance.ValueToString(statFactorFromList3, finalized: false, ToStringNumberSense.Factor));
                        }
                    }
                }
            }
        }
    }
}