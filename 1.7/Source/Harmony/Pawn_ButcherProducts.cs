using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using UnityEngine;
using VEF.AnimalGenes;
using VEF.Monsters;
using Verse;

namespace VEF.Monsters
{

    [HarmonyPatch(typeof(Pawn))]
    [HarmonyPatch("ButcherProducts")]
    public class VEF_Monsters_Pawn_ButcherProducts_Patch
    {
        [HarmonyPostfix]
        public static IEnumerable<Thing> AddAdditionalButcherProducts(IEnumerable<Thing> values, Pawn __instance, float efficiency)
        {
            foreach (var thing in values) yield return thing;

            if (__instance?.TryGetComp<CompMonsterWithAttributes>() is CompMonsterWithAttributes comp)
            {

                foreach (MonsterAttributeDef attribute in comp.attributes)
                {
                    if (attribute.leatherOverride!=null)
                    {

                        int num2 = GenMath.RoundRandom(__instance.GetStatValue(StatDefOf.LeatherAmount) * efficiency);
                        if (num2 > 0)
                        {
                            Thing thing2 = ThingMaker.MakeThing(attribute.leatherOverride);
                            thing2.stackCount = num2;
                            yield return thing2;
                        }                     
                    }
                }
            }
        }
    }
}