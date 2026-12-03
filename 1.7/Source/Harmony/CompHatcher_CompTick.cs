using HarmonyLib;
using RimWorld;

namespace VEF.Monsters
{

    [HarmonyPatch(typeof(CompHatcher))]
    [HarmonyPatch("CompTick")]
    public class VEF_AnimalGenes_CompHatcher_CompTick_Patch
    {
        [HarmonyPostfix]
        public static void RemoveIfRuined(CompHatcher __instance)
        {
            if (__instance.TemperatureDamaged)
            {
                __instance.parent.MonsterAttributes?.active = false;
            }

        }
    }
}