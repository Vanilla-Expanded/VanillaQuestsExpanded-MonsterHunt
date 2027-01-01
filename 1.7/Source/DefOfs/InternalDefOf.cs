using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;
using RimWorld;
namespace VQEMonsterHunt
{
    [DefOf]
    public static class InternalDefOf
    {
        [MayRequireIdeology]
        public static PreceptDef IdeoRole_ShootingSpecialist;

        public static InspirationDef Frenzy_Shoot;

        public static ThingDef VQEMH_Leather_Beasthide;
        public static ThingDef VQEMH_Leather_ThickBeasthide;
        public static ThingDef VQEMH_Leather_ArmouredBeasthide;
        public static ThingDef VQEMH_MonsterSculpture;

        public static DesignationDef VQEMH_MakeTrophy;

        public static JobDef VQEMH_MakeMonsterTrophy;

        public static EffecterDef ButcherFlesh;

        public static SoundDef Recipe_ButcherCorpseFlesh;

        public static QuestScriptDef VQEMH_MonsterHunt;
        public static QuestScriptDef VQEMH_MonsterContract;
        public static QuestScriptDef Util_RandomizePointsChallengeRating;

        public static SitePartDef VQEMH_MonsterHuntEncounter;
        public static SitePartDef VQEMH_MonsterContractEncounter;

        public static WorldObjectDef VQEMH_MonsterHuntSite;

        


        static InternalDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(InternalDefOf));
        }

    }
}
