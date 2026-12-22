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
            bool contract = __instance.questDef == InternalDefOf.VQEMH_MonsterContract;
            if (__instance.questDef != InternalDefOf.VQEMH_MonsterHunt && !contract || __instance.tickToFire <= 0 ||
                Find.TickManager.TicksGame < __instance.tickToFire || QuestNode_Root_MonsterHunt.CanGenerate(contract))
                return true;

            __instance.tickToFire = Find.TickManager.TicksGame + GenDate.TicksPerDay;
            __result = false;
            return false;
        }
    }
}
