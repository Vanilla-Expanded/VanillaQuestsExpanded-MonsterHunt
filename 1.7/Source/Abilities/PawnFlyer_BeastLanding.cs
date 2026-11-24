using HarmonyLib;
using RimWorld;
using VEF.Monsters;

namespace VQEMonsterHunt
{
    [HarmonyPatch(typeof(PawnFlyer), "LandingEffects")]
    public static class PawnFlyer_BeastLanding
    {
        public static bool IsAirborneMonster(PawnFlyer flyer)
        {
            return flyer.Spawned && flyer.def.pawnFlyer.heightFactor > 0f
                && flyer.FlyingPawn?.GetComp<CompMonsterWithAttributes>() != null;
        }

        public static void Postfix(PawnFlyer __instance)
        {
            if (IsAirborneMonster(__instance))
                BeastAbilityEffects.LandingImpact(__instance.FlyingPawn, __instance.DestinationPos, __instance.Map);
        }
    }
}
