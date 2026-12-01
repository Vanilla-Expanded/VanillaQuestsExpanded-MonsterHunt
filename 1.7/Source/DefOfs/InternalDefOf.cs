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
        public static MonsterAttributeCategoryDef VQEMH_EssentialAttachment;
        public static MonsterAttributeCategoryDef VQEMH_Attachment;
        public static MonsterAttributeCategoryDef VQEMH_Misc;

        public static RulePackDef VQEMH_MonsterName;
        public static RulePackDef VQEMH_MonsterDescription;
        public static RulePackDef VQEMH_MonsterDescription_Observations;

        public static ThingDef VQEMH_Leather_Beasthide;
        public static ThingDef VQEMH_Leather_ThickBeasthide;
        public static ThingDef VQEMH_Leather_ArmouredBeasthide;
        public static ThingDef VQEMH_Mote_CastBubble;
        public static ThingDef VQEMH_Mote_TailSwish;
        public static ThingDef VQEMH_Mote_TailDistortion;

        public static PawnRenderNodeTagDef Body;

        public static FleckDef VQEMH_DirtShot;
        public static FleckDef VQEMH_TailDirtShot;
        public static FleckDef VQEMH_MonsterFootprint;
        public static FleckDef VQEMH_TrampleRocks;
        public static FleckDef VQEMH_GroundCrack;
        public static FleckDef VQEMH_LandingCrack;
        public static FleckDef VQEMH_LandingShockwave;
        public static FleckDef VQEMH_FlightWake;

        public static JobDef VQEMH_MonsterHunt;

        static InternalDefOf()
		{
			DefOfHelper.EnsureInitializedInCtor(typeof(InternalDefOf));
		}
		
	}
}
