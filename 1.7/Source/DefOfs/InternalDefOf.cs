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
        public static ThingDef VQEMH_Leather_Beasthide;
        public static ThingDef VQEMH_Leather_ThickBeasthide;
        public static ThingDef VQEMH_Leather_ArmouredBeasthide;
        public static ThingDef VQEMH_MonsterSculpture;

        public static DesignationDef VQEMH_MakeTrophy;

        public static JobDef VQEMH_MakeMonsterTrophy;

        public static EffecterDef ButcherFlesh;

        public static SoundDef Recipe_ButcherCorpseFlesh;

        public static QuestScriptDef VQEMH_MonsterHunt;

        public static SitePartDef VQEMH_MonsterHuntEncounter;

        public static WorldObjectDef VQEMH_MonsterHuntSite;

        public static EffecterDef Damage_HitFlesh;

        static InternalDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(InternalDefOf));
        }

    }
}
