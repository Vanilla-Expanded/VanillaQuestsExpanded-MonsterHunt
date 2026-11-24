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
        public Color cachedLeatherColor = Color.white;
        public bool hasGeneratedName;
        private string generatedDescription;
        private int descriptionVersion;
        public bool attributesGenerated;
        public bool alignmentPreview;
        public Rot4 alignmentPreviewRotation = Rot4.South;

       

        public string Description
        {
            get
            {
                if (generatedDescription.NullOrEmpty() || descriptionVersion != MonsterDescriptionUtility.FormatVersion)
                {
                    generatedDescription = MonsterDescriptionUtility.GenerateDescription(this);
                    descriptionVersion = MonsterDescriptionUtility.FormatVersion;
                }
                return generatedDescription;
            }
        }

        public void InvalidateDescription()
        {
            generatedDescription = null;
        }


        public CompProperties_MonsterWithAttributes Props => (CompProperties_MonsterWithAttributes)props;

        public override void PostPostMake()
        {
            base.PostPostMake();

            if (parent is Pawn pawn)
            {
                pawn.MonsterAttributes = this;
            }
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);

            Pawn pawn = parent as Pawn;
  
            if (alignmentPreview && pawn != null)
            {
                pawn.Rotation = alignmentPreviewRotation;
                return;
            }
            if (Props.goManhunterOnSpawn)
            {
                pawn?.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent);
            }
            if (Props.forcedBodyAttribute != null && !attributes.Contains(Props.forcedBodyAttribute))
            {
                MonsterAttributeUtility.AddAttribute(this, Props.forcedBodyAttribute);
            }
            if (!respawningAfterLoad && !attributesGenerated)
            {
               
                MonsterAttributeUtility.SpawnRandomMonster(IntVec3.Zero, null, doPostSpawn: false, existingPawn: pawn);
                attributesGenerated = true;
            }

            MonsterNameUtility.EnsureName(this);
            _ = Description;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();

            Scribe_Collections.Look(ref attributes, "attributes", LookMode.Def);
            Scribe_Values.Look(ref cachedLeatherColor, "cachedLeatherColor", Color.white);
            Scribe_Values.Look(ref hasGeneratedName, "hasGeneratedName");
            Scribe_Values.Look(ref generatedDescription, "generatedDescription");
            Scribe_Values.Look(ref descriptionVersion, "descriptionVersion");
            Scribe_Values.Look(ref attributesGenerated, "attributesGenerated");
            Scribe_Values.Look(ref alignmentPreview, "alignmentPreview");
            Scribe_Values.Look(ref alignmentPreviewRotation, "alignmentPreviewRotation", Rot4.South);

            // Preserve names assigned before procedural naming was introduced, including player names.
            if (Scribe.mode == LoadSaveMode.PostLoadInit && parent is Pawn pawn && pawn.Name?.IsValid == true)
            {
                hasGeneratedName = true;
            }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo item in base.CompGetGizmosExtra())
            {
                yield return item;
            }

            

            if (DebugSettings.ShowDevGizmos && parent is Pawn pawn&& pawn.IsColonyAnimal)
            {

                Command_Action command_Action = new Command_Action();
                command_Action.defaultLabel = "DEV: Do birth";
                command_Action.action = delegate
                {
                    Pawn pawn = parent as Pawn;
                    Hediff pregnantHediff = pawn?.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Pregnant);
                    if (pregnantHediff != null)
                    {
                        pregnantHediff.Severity = 1;
                    }
                    else Messages.Message("VRE_NotPregnant".Translate(), pawn, MessageTypeDefOf.RejectInput);

                };
                yield return command_Action;


            }
        }




    }
}
