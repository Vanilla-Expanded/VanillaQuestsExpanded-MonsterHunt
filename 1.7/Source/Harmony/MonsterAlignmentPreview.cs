using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace VEF.Monsters
{
    // Preview specimens are visual references, not active animals: no AI, hunger, ageing or ability ticks.
    [HarmonyPatch]
    public static class MonsterAlignmentPreviewTicks
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.Method(typeof(Pawn), "Tick");
            yield return AccessTools.Method(typeof(Pawn), "TickInterval");
        }

        public static bool Prefix(Pawn __instance) => __instance.TryGetComp<CompMonsterWithAttributes>()?.alignmentPreview != true;
    }

    [HarmonyPatch(typeof(Pawn_RotationTracker), nameof(Pawn_RotationTracker.UpdateRotation))]
    public static class MonsterAlignmentPreviewRotation
    {
        public static bool Prefix(Pawn ___pawn)
        {
            CompMonsterWithAttributes comp = ___pawn.TryGetComp<CompMonsterWithAttributes>();
            if (comp?.alignmentPreview != true) return true;
            ___pawn.Rotation = comp.alignmentPreviewRotation;
            return false;
        }
    }
}
