using RimWorld;
using System;
using System.Collections.Generic;
using VEF.AestheticScaling;
using VEF.Monsters;
using Verse;
using Verse.Noise;

namespace VQEMonsterHunt
{

    public class CompConvertIntoSculpture : ThingComp
    {


        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {



            foreach (Gizmo item in base.CompGetGizmosExtra())
            {
                yield return item;
            }
           
                Command_Action command_Action = new Command_Action();
                command_Action.defaultLabel = "Sculpt";
                command_Action.action = () =>
                {
                    Pawn pawn = ((Corpse)parent).InnerPawn;
                    CompMonsterWithAttributes originComp = pawn.MonsterAttributes;
                    string originDescription = originComp.generatedDescription;

                    Thing building = ThingMaker.MakeThing(InternalDefOf.VQEMH_MonsterSculpture, null);
                    Building_MonsterSculpture building_as_MonsterSculpture = building as Building_MonsterSculpture;
                    building_as_MonsterSculpture?.cachedName = pawn.Name.ToString();
                    building_as_MonsterSculpture?.cachedPowerlevel = MonsterAttributeUtility.GetTotalPowerLevel(originComp);
                    building_as_MonsterSculpture?.partsScale = pawn.ScalingData().bodyRenderSize * pawn.ageTracker.CurKindLifeStage.bodyGraphicData.Graphic.drawSize.magnitude;

                    CompMonsterWithAttributes buildingComp = building.MonsterAttributes;
                    buildingComp.buildingDescription= originDescription;
                    buildingComp.attributes= originComp.attributes;
                    buildingComp.attributesGenerated = true;
                    Thing minifiedBuilding = building.MakeMinified();
                    GenPlace.TryPlaceThing(minifiedBuilding, parent.Position, parent.Map, ThingPlaceMode.Near, out var lastResultingThing);
                    parent.Destroy();


                };
                yield return command_Action;

        }

    }
}
