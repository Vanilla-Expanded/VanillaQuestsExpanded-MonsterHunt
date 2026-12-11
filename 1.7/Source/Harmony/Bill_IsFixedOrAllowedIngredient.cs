using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VQEMonsterHunt
{
    [HarmonyPatch(typeof(Bill), nameof(Bill.IsFixedOrAllowedIngredient), new Type[] { typeof(Thing) })]
    public static class Bill_IsFixedOrAllowedIngredient_TrophyPatch
    {
        [HarmonyPostfix]
        public static void Postfix(Bill __instance, Thing thing, ref bool __result)
        {
            if (__result && thing is Corpse
                && __instance.recipe.specialProducts?.Contains(SpecialProductType.Butchery) == true
                && thing.TryGetComp<CompConvertIntoSculpture>()?.IsDesignated == true)
            {
                __result = false;
            }
        }
    }
}
