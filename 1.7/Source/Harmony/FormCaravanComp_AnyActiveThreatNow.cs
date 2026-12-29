using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using System;
using System.Linq;
using VEF.AnimalBehaviours;
using Verse;

namespace VQEMonsterHunt
{
    [HarmonyPatch(typeof(FormCaravanComp), nameof(FormCaravanComp.AnyActiveThreatNow),MethodType.Getter)]
    public static class VQEMonsterHunt_FormCaravanComp_AnyActiveThreatNow_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(FormCaravanComp __instance,ref bool __result)
        {
            if (__instance.parent.def == InternalDefOf.VQEMH_MonsterHuntSite && !__result)
            {
                Map map = ((MapParent)(__instance.parent))?.Map;
                if (map is null) return;

                if (map.listerThings.GetThingsOfType<Pawn_Charger>().Count() > 0 || map.listerThings.GetThingsOfType<PawnFlyer>().Count() > 0)
                {
                    __result = true;
                }
            }
        }
    }
}
