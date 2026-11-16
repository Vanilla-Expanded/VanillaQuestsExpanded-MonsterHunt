using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;


namespace VEF.Monsters
{
    public class CompMonsterWithAttributes : ThingComp
    {

        public List<MonsterAttributeDef> attributes = new List<MonsterAttributeDef>();

       

        public CompProperties_MonsterWithAttributes Props => (CompProperties_MonsterWithAttributes)props;

        public override string TransformLabel(string label)
        {
            

            return "BLA BLAAA";
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);

            Pawn pawn = parent as Pawn;
            if (Props.goManhunterOnSpawn)
            {
                
                pawn?.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent);
            }

            if (!respawningAfterLoad)
            {
                if (Props.forcedBodyAttribute != null)
                {
                    MonsterAttributeUtility.AddAttribute(this, Props.forcedBodyAttribute);
                }
                
                if (attributes.Count == 1)
                {
                    MonsterAttributeUtility.SpawnRandomMonster(IntVec3.Zero, null, doPostSpawn:false, existingPawn: pawn);
                }
               
            }
        }

        public override void PostExposeData()
        {
            base.PostExposeData();

            Scribe_Collections.Look(ref attributes, "attributes", LookMode.Def);

        }






    }
}
