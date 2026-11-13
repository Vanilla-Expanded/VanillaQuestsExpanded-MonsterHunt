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



        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);

            if (Props.goManhunterOnSpawn)
            {
                Pawn pawn = parent as Pawn;
                pawn?.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent);
            }

            if (!respawningAfterLoad)
            {
                if (Props.forcedBodyAttribute != null)
                {
                    MonsterAttributeUtility.AddAttribute(this, Props.forcedBodyAttribute);
                }
                if (!Props.extraForcedAttributes.NullOrEmpty())
                {
                    foreach (MonsterAttributeDef attribute in Props.extraForcedAttributes)
                    {
                        if (!attributes.Contains(attribute))
                        {
                            MonsterAttributeUtility.AddAttribute(this, attribute);
                        }
                    }
                }
                if (attributes.Where(x => x.category == InternalDefOf.VQEMH_Body).ToList().Count < 1)
                {
                    MonsterAttributeUtility.AddRandomAttribute(this, InternalDefOf.VQEMH_Body, Props.partsPack);
                }
                if (attributes.Where(x=>x.category== InternalDefOf.VQEMH_Head).ToList().Count < 1)
                {
                    MonsterAttributeUtility.AddRandomAttribute(this, InternalDefOf.VQEMH_Head, Props.partsPack);
                }
                if (attributes.Where(x => x.category == InternalDefOf.VQEMH_Leather).ToList().Count < 1)
                {
                    MonsterAttributeUtility.AddRandomAttribute(this, InternalDefOf.VQEMH_Leather, Props.partsPack);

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
