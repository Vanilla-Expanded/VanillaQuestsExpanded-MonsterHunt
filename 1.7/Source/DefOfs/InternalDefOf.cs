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


        static InternalDefOf()
		{
			DefOfHelper.EnsureInitializedInCtor(typeof(InternalDefOf));
		}
		
	}
}
