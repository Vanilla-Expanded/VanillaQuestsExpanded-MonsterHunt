
using RimWorld;
using System.Collections.Generic;
using Verse;

namespace VQEMonsterHunt
{
    public class ThoughtWorker_BeasthideApparel : ThoughtWorker
    {
        public static List<ThingDef> beasthides = new List<ThingDef>() { InternalDefOf.VQEMH_Leather_Beasthide,InternalDefOf.VQEMH_Leather_ThickBeasthide, InternalDefOf.VQEMH_Leather_ArmouredBeasthide };

        public static ThoughtState CurrentThoughtState(Pawn p)
        {
            string text = null;
            int num = 0;
            List<Apparel> wornApparel = p.apparel.WornApparel;
            for (int i = 0; i < wornApparel.Count; i++)
            {
                if (beasthides.Contains(wornApparel[i].Stuff))
                {
                    if (text == null)
                    {
                        text = wornApparel[i].def.label;
                    }
                    num++;
                }
            }
            if (num == 0)
            {
                return ThoughtState.Inactive;
            }
            if (num >= 5)
            {
                return ThoughtState.ActiveAtStage(4, text);
            }
            return ThoughtState.ActiveAtStage(num - 1, text);
        }

        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            return CurrentThoughtState(p);
        }
    }
}