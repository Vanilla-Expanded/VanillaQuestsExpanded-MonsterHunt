using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using VEF.Monsters;
using Verse;

namespace VEF.Monsters
{
    public static class MonsterAttributeUtility
    {
       

        public static int GetTotalPowerLevel(CompMonsterWithAttributes comp)
        {
            int totalPowerLevel = 0;
            foreach (MonsterAttributeDef attribute in comp.attributes)
            {
                totalPowerLevel += attribute.powerLevel;
            }
            return totalPowerLevel;
        }

        
    }
}
