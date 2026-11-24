using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace VEF.Monsters
{
    public  class Verb_CastAbility_TryStartCastOn
    {

        [HarmonyPatch(typeof(Verb_CastAbility), nameof(Verb_CastAbility.TryStartCastOn),
        new[] { typeof(LocalTargetInfo), typeof(LocalTargetInfo), typeof(bool), typeof(bool), typeof(bool), typeof(bool) })]
        public static class VEF_Monsters_Verb_CastAbility_TryStartCastOn
        {
            public static void Postfix(Verb_CastAbility __instance, bool __result)
            {
                if (__result && __instance.ability?.CompOfType<CompAbilityEffect_BeastTelegraph>() is { } telegraph
                    && telegraph.Props.lockTargetTile)
                    BeastAbilityTargeting.LockWarmupTarget(__instance);
            }
        }
    }
}
