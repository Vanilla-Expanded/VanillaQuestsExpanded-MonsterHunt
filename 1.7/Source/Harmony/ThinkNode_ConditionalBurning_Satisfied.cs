using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using System;
using System.Linq;
using VEF.AnimalBehaviours;
using VEF.Monsters;
using Verse;

namespace VQEMonsterHunt
{
    [HarmonyPatch(typeof(ThinkNode_ConditionalBurning), "Satisfied")]
    public static class VQEMonsterHunt_ThinkNode_ConditionalBurning_Satisfied_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(Pawn pawn, ref bool __result)
        {
            if (__result)
            {               
                if (pawn.MonsterAttributes?.Props.goManhunterOnSpawn == true)
                {
                    __result = false;
                }
            }
        }
    }
}
