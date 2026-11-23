using HarmonyLib;
using RimWorld;
using Verse;

namespace VQEMonsterHunt
{
    public static class BeastAbilityTargeting
    {
        private static readonly AccessTools.FieldRef<Verb, LocalTargetInfo> CurrentTarget =
            AccessTools.FieldRefAccess<Verb, LocalTargetInfo>("currentTarget");

        public static void LockWarmupTarget(Verb_CastAbility verb)
        {
            var stance = verb.WarmupStance;
            if (stance == null || !verb.CurrentTarget.IsValid)
                return;

            // Replace the Thing reference, not just its drawing position. Core saves both of these
            // targets, and effects/projectiles/charge all resolve against the verb's current target.
            LocalTargetInfo tile = new LocalTargetInfo(verb.CurrentTarget.Cell);
            CurrentTarget(verb) = tile;
            stance.focusTarg = tile;

            // Keep job failure checks from following or cancelling because of the original pawn.
            var job = verb.CasterPawn.CurJob;
            if (job != null && job.verbToUse == verb && job.ability == verb.ability)
                job.targetA = tile;
        }
    }

    [HarmonyPatch(typeof(Verb_CastAbility), nameof(Verb_CastAbility.TryStartCastOn),
        new[] { typeof(LocalTargetInfo), typeof(LocalTargetInfo), typeof(bool), typeof(bool), typeof(bool), typeof(bool) })]
    public static class Verb_CastAbility_LockBeastTarget
    {
        public static void Postfix(Verb_CastAbility __instance, bool __result)
        {
            if (__result && __instance.ability?.CompOfType<CompAbilityEffect_BeastTelegraph>() is { } telegraph
                && telegraph.Props.lockTargetTile)
                BeastAbilityTargeting.LockWarmupTarget(__instance);
        }
    }
}
