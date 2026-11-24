using HarmonyLib;
using RimWorld;
using Verse;

namespace VEF.Monsters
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

    
}
