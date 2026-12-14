using HarmonyLib;
using RimWorld;
using VEF.Storyteller;
using Verse;

namespace VQEMonsterHunt
{
    [HarmonyPatch(typeof(FutureQuestInfo), nameof(FutureQuestInfo.TryFire))]
    public static class MonsterHuntQuestAvailability
    {
        private static bool Prefix(FutureQuestInfo __instance, ref bool __result)
        {
            if (__instance.questDef != InternalDefOf.VQEMH_MonsterHunt || __instance.tickToFire <= 0 ||
                Find.TickManager.TicksGame < __instance.tickToFire || QuestNode_Root_MonsterHunt.CanGenerate())
                return true;

            // VEF grants scheduled quests without testing their root. Keep this offer queued when there
            // is no home map, suitable faction or nearby tile, rather than losing the chain's first quest.
            __instance.tickToFire = Find.TickManager.TicksGame + GenDate.TicksPerDay;
            __result = false;
            return false;
        }
    }
}
