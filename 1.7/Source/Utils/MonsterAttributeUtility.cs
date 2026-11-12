using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using VEF.Monsters;
using Verse;
using Verse.AI.Group;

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
           
            Pawn pawn = comp?.parent as Pawn;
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

        public static void AddRandomAttribute(CompMonsterWithAttributes comp, MonsterAttributeCategoryDef attributeCategory, string partsPack)
        {
            MonsterAttributeDef attribute = DefDatabase<MonsterAttributeDef>.AllDefsListForReading.Where(x => x.category == attributeCategory && x.belongsToPartsPack==partsPack).RandomElementByWeight(x => x.commonality);
            AddAttribute(comp, attribute);

        }

        public static void RemoveAttribute(CompMonsterWithAttributes comp, MonsterAttributeDef attribute)
        {
            comp?.attributes?.Remove(attribute);
          
            Pawn pawn = comp?.parent as Pawn;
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

        public static void SpawnRandomMonster(IntVec3 pos, Map map,int basePowerLevelBudget = -1, bool doPostSpawn = false)
        {
            
            int powerLevelBudget = basePowerLevelBudget;
            if (powerLevelBudget == -1)
            {
                powerLevelBudget = new IntRange(1, 30).RandomInRange;
            }

            //Choosing the body, which also chooses the ThingDef of the monster

            List<ThingDef> possibleBaseAnimalsWithBodyInBudget = StaticCollections.monsters.Where(x => x.GetCompProperties<CompProperties_MonsterWithAttributes>() is CompProperties_MonsterWithAttributes compProperties &&
            compProperties.forcedBodyAttribute.powerLevel <= powerLevelBudget).ToList();

            ThingDef chosenMonster = possibleBaseAnimalsWithBodyInBudget.RandomElementByWeight(x =>
                x.GetCompProperties<CompProperties_MonsterWithAttributes>() is CompProperties_MonsterWithAttributes compProperties
                    ? compProperties.forcedBodyAttribute.commonality
                    : 0f); 
            PawnKindDef chosenMonsterPawnKind = DefDatabase<PawnKindDef>.AllDefsListForReading.Where(x => x.race == chosenMonster).First();
            Faction faction = FactionUtility.DefaultFactionFrom(chosenMonsterPawnKind.defaultFactionDef);
            Pawn pawn = PawnGenerator.GeneratePawn(chosenMonsterPawnKind, faction, Find.CurrentMap.Tile);
            CompMonsterWithAttributes comp = pawn.TryGetComp<CompMonsterWithAttributes>();
            
            //Discount body level from budget

            powerLevelBudget -= comp.Props.forcedBodyAttribute.powerLevel;
            if (powerLevelBudget <= 0) { powerLevelBudget = 0; }

            //Select head attribute

            List<MonsterAttributeDef> possibleHeadsInBudget = DefDatabase<MonsterAttributeDef>.AllDefsListForReading.Where(x => x.powerLevel <= powerLevelBudget && 
            x.category==InternalDefOf.VQEMH_Head && x.belongsToPartsPack == comp.Props.partsPack).ToList();
            MonsterAttributeDef chosenHead = possibleHeadsInBudget.RandomElementByWeight(x => x.commonality);
            AddAttribute(comp, chosenHead);

            //Discount head level from budget

            powerLevelBudget -= chosenHead.powerLevel;
            if (powerLevelBudget <= 0) { powerLevelBudget = 0; }

            //Select leather attribute

            List<MonsterAttributeDef> possibleLeathersInBudget = DefDatabase<MonsterAttributeDef>.AllDefsListForReading.Where(x => x.powerLevel <= powerLevelBudget && 
            x.category == InternalDefOf.VQEMH_Leather && x.belongsToPartsPack == comp.Props.partsPack).ToList();
            MonsterAttributeDef chosenLeather = possibleLeathersInBudget.RandomElementByWeight(x => x.commonality);
            AddAttribute(comp, chosenLeather);

            //Discount leather level from budget

            powerLevelBudget -= chosenLeather.powerLevel;
            if (powerLevelBudget <= 0) { powerLevelBudget = 0; }

            //Select tail attribute ONLY IF BODY SUPPORTS THIS!

            if (comp.Props.forcedBodyAttribute.attributeTags.Contains("TailSocket"))
            {
                List<MonsterAttributeDef> possibleTailsInBudget = DefDatabase<MonsterAttributeDef>.AllDefsListForReading.Where(x => x.powerLevel <= powerLevelBudget && 
                x.category == InternalDefOf.VQEMH_Tail && x.belongsToPartsPack == comp.Props.partsPack).ToList();
                MonsterAttributeDef chosenTail = possibleTailsInBudget.RandomElementByWeight(x => x.commonality);
                AddAttribute(comp, chosenTail);

                //Discount tail level from budget

                powerLevelBudget -= chosenTail.powerLevel;
                if (powerLevelBudget <= 0) { powerLevelBudget = 0; }
            }

            

            //Spawn finished monster

            GenSpawn.Spawn(pawn, pos, map);
            if (doPostSpawn)
            {
                PostPawnSpawn(pawn);
            }

           
           

        }

        public static void PostPawnSpawn(Pawn pawn)
        {
            if (pawn.Spawned && pawn.Faction != null && pawn.Faction != Faction.OfPlayer)
            {
                Lord lord = null;
                if (pawn.Map.mapPawns.SpawnedPawnsInFaction(pawn.Faction).Any((Pawn p) => p != pawn))
                {
                    lord = ((Pawn)GenClosest.ClosestThing_Global(pawn.Position, pawn.Map.mapPawns.SpawnedPawnsInFaction(pawn.Faction), 99999f, (Thing p) => p != pawn && ((Pawn)p).GetLord() != null))?.GetLord();
                }
                if (lord == null || !lord.CanAddPawn(pawn))
                {
                    lord = LordMaker.MakeNewLord(pawn.Faction, new LordJob_DefendPoint(pawn.Position), Find.CurrentMap);
                }
                if (lord != null && lord.LordJob.CanAutoAddPawns)
                {
                    lord.AddPawn(pawn);
                }
            }
            pawn.Rotation = Rot4.South;
        }

        


    }
}
