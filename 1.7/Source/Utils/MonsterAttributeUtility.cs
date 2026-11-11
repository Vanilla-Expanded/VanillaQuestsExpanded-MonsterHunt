using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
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

        public static void AddAttribute(CompMonsterWithAttributes comp, MonsterAttributeDef attribute)
        {
            comp.attributes.Add(attribute);
           
            Pawn pawn = comp.parent as Pawn;
            if (pawn != null)
            {
                foreach (StatModifier statModifier in attribute.statFactors)
                {
                    statModifier.stat.Worker.ClearCacheForThing(pawn);
                }
                foreach (StatModifier statModifier2 in attribute.statOffsets)
                {
                    statModifier2.stat.Worker.ClearCacheForThing(pawn);
                }
                if (attribute.hediffToAdd != null)
                {
                    pawn.health.AddHediff(attribute.hediffToAdd);
                }
                if (attribute.abilityToAdd != null)
                {
                    if (pawn.abilities is null)
                    {
                        pawn.abilities = new Pawn_AbilityTracker(pawn);
                    }
                    pawn.abilities.GainAbility(attribute.abilityToAdd);
                }
            }
        }


        public static void RemoveAttribute(CompMonsterWithAttributes comp, MonsterAttributeDef attribute)
        {
            comp?.attributes?.Remove(attribute);
          
            Pawn pawn = comp.parent as Pawn;
            if (pawn != null)
            {
                foreach (StatModifier statModifier in attribute.statFactors)
                {
                    statModifier.stat.Worker.ClearCacheForThing(pawn);
                }
                foreach (StatModifier statModifier2 in attribute.statOffsets)
                {
                    statModifier2.stat.Worker.ClearCacheForThing(pawn);
                }
                if (attribute.hediffToAdd != null)
                {
                    Hediff hediffToRemove = pawn.health.hediffSet.GetFirstHediffOfDef(attribute.hediffToAdd);
                    if (hediffToRemove != null)
                    {
                        pawn.health.RemoveHediff(hediffToRemove);
                    }
                }
                if (attribute.abilityToAdd != null)
                {
                    pawn.abilities.RemoveAbility(attribute.abilityToAdd);
                }
            }
        }


    }
}
