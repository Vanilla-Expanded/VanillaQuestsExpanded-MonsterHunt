using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using VEF.Monsters;
using Verse;

namespace VQEMonsterHunt
{

    [HarmonyPatch(typeof(ThingDefGenerator_Corpses), "GenerateCorpseDef")]
    public static class VQEMonsterHunt_ThingDefGenerator_Corpses_GenerateCorpseDef_Patch
    {
        [HarmonyPostfix]
        public static void HandleCorpses(ThingDef pawnDef, bool hotReload, ThingDef __result)
        {
            if (!hotReload && pawnDef.GetCompProperties<CompProperties_MonsterWithAttributes>() is CompProperties_MonsterWithAttributes comp && comp.canTurnIntoTrophy)
            {
                __result.comps.Add(new CompProperties_ConvertIntoSculpture());

            }

        }
    }


}