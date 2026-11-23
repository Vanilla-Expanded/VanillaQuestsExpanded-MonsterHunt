using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;
using RimWorld;
namespace VEF.Monsters
{
	[DefOf]
	public static class InternalDefOf
	{
		public static MonsterAttributeCategoryDef VQEMH_Body;
        public static MonsterAttributeCategoryDef VQEMH_Head;
        public static MonsterAttributeCategoryDef VQEMH_Tail;
        public static MonsterAttributeCategoryDef VQEMH_Leather;
        public static MonsterAttributeCategoryDef VQEMH_Wings;
        public static MonsterAttributeCategoryDef VQEMH_Attachment;
        public static MonsterAttributeCategoryDef VQEMH_Misc;

        public static RulePackDef VQEMH_MonsterName;
        public static RulePackDef VQEMH_MonsterDescription;
        public static RulePackDef VQEMH_MonsterDescription_Observations;

        public static ThingDef VQEMH_Leather_Beasthide;
        public static ThingDef VQEMH_Leather_ThickBeasthide;
        public static ThingDef VQEMH_Leather_ArmouredBeasthide;

        public static PawnRenderNodeTagDef Root;

    


        static InternalDefOf()
		{
			DefOfHelper.EnsureInitializedInCtor(typeof(InternalDefOf));
		}
		
	}
}
