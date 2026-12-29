
using RimWorld;
using System;
using Verse;
namespace VQEMonsterHunt
{
    public class StatPart_TrophyMarketValue : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            Building_MonsterSculpture trophy = req.Thing as Building_MonsterSculpture;
            if (trophy != null)
            {           
                val = val + trophy.cachedPowerlevel*50;
            }
        }

        public override string ExplanationPart(StatRequest req)
        {
            Building_MonsterSculpture trophy = req.Thing as Building_MonsterSculpture;
            if (trophy != null)
            {
                int multiplier = trophy.cachedPowerlevel;
               
                return "VQEMH_ValueByPowerLevel".Translate(multiplier);
            }
            return null;
        }
    }
}