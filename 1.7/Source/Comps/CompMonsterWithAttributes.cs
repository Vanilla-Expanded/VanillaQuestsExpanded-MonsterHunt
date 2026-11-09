using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;


namespace VEF.Monsters
{
    public class CompMonsterWithAttributes : ThingComp
    {
       
        public List<MonsterAttributeDef> attributes = new List<MonsterAttributeDef>();
    

        public CompProperties_MonsterWithAttributes Props => (CompProperties_MonsterWithAttributes)props;

      

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);

            

        }

      
        public override void PostExposeData()
        {
            base.PostExposeData();
          
            Scribe_Collections.Look(ref attributes, "attributes", LookMode.Def);
          
        }

       

     


    }
}
