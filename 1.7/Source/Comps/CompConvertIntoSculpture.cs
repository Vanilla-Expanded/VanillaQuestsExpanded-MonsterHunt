using RimWorld;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using VEF.AestheticScaling;
using VEF.Monsters;
using Verse;
using static UnityEngine.UI.GridLayoutGroup;

namespace VQEMonsterHunt
{
    [StaticConstructorOnStartup]
    public class CompConvertIntoSculpture : ThingComp
    {
        private static readonly Texture2D MakeTrophyIcon = ContentFinder<Texture2D>.Get("UI/Gizmo/MakeTrophy_Gizmo");

        private Corpse Corpse => parent as Corpse;
        private CompMonsterWithAttributes MonsterComp => Corpse?.InnerPawn?.MonsterAttributes;

        private static MonsterAttributeDef BodyAttribute(CompMonsterWithAttributes comp)
        {
            return comp?.Props.forcedBodyAttribute ?? comp?.attributes?.FirstOrDefault(attribute => attribute?.category == VEF.Monsters.InternalDefOf.VQEMH_Body);
        }

        public bool CanMakeTrophy => Corpse != null && Corpse.Spawned && !Corpse.Destroyed  && Corpse.InnerPawn != null && Corpse.InnerPawn.Dead
        && MonsterComp != null && MonsterComp.Props.canTurnIntoTrophy && BodyAttribute(MonsterComp) != null;

        public bool IsDesignated => parent.Spawned && parent.Map.designationManager.DesignationOn(parent, InternalDefOf.VQEMH_MakeTrophy) != null;

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo gizmo in base.CompGetGizmosExtra())
                yield return gizmo;

            if (!CanMakeTrophy)
                yield break;

            yield return new Command_Toggle
            {
                defaultLabel = "VQEMH_MakeTrophy".Translate(),
                defaultDesc = "VQEMH_MakeTrophyDesc".Translate(),
                icon = MakeTrophyIcon,
                isActive = () => IsDesignated,
                toggleAction = ToggleDesignation
            };
        }

        private void ToggleDesignation()
        {
            if (!parent.Spawned)
                return;

            Designation existing = parent.Map.designationManager.DesignationOn(parent, InternalDefOf.VQEMH_MakeTrophy);
            if (existing != null)
            {
                parent.Map.designationManager.RemoveDesignation(existing);
            }
            else if (CanMakeTrophy)
            {
                parent.SetForbidden(false, false);
                parent.Map.designationManager.AddDesignation(new Designation(parent, InternalDefOf.VQEMH_MakeTrophy));
            }
        }

        public bool TryMakeTrophy(Pawn actor)
        {
            if (!CanMakeTrophy || !IsDesignated)
            {
                return false;
            }
                
            Corpse corpse = Corpse;
            Pawn monster = corpse.InnerPawn;
            CompMonsterWithAttributes source = MonsterComp;
            Map map = corpse.Map;
            IntVec3 position = corpse.Position;
            List<MonsterAttributeDef> attributes = (source.attributes ?? new List<MonsterAttributeDef>()).Append(source.Props.forcedBodyAttribute).Where(attribute => attribute != null).Distinct().ToList();

            Building_MonsterSculpture trophy = (Building_MonsterSculpture)ThingMaker.MakeThing(InternalDefOf.VQEMH_MonsterSculpture);
            trophy.SetFaction(Faction.OfPlayer);
            trophy.cachedName = monster.Name?.ToStringShort ?? monster.LabelNoCount;
            trophy.cachedPowerlevel = attributes.Sum(attribute => attribute.powerLevel);
            trophy.partsScale = monster.kindDef.lifeStages.Last().bodyGraphicData.Graphic.drawSize.x * monster.ScalingData().bodyRenderSize;
            trophy.cachedBodyAttribute = BodyAttribute(source);
            trophy.cachedHeadAttributes = attributes.Where(attribute => attribute.category == VEF.Monsters.InternalDefOf.VQEMH_Head).ToList();
            trophy.cachedTailAttributes = attributes.Where(attribute => attribute.category == VEF.Monsters.InternalDefOf.VQEMH_Tail).ToList();
            trophy.cachedAttachmentAttributes = attributes.Where(attribute => attribute.category == VEF.Monsters.InternalDefOf.VQEMH_Attachment).ToList();
            trophy.cachedWingsAttributes = attributes.Where(attribute => attribute.category == VEF.Monsters.InternalDefOf.VQEMH_Wings).ToList();
            trophy.cachedColor = source.cachedLeatherColor;

            CompMonsterWithAttributes trophyComp = trophy.MonsterAttributes;
            trophy.cachedMonsterDescription = source.Description;
            trophyComp.buildingDescription = trophy.cachedMonsterDescription;
            trophyComp.attributes = attributes;
            trophyComp.attributesGenerated = true;
            trophy.ResetAllSculptureCaches();

            CompQuality compQuality = trophy.TryGetComp<CompQuality>();
            if (compQuality != null)
            {
                bool inspirationFlag = actor.InspirationDef == InternalDefOf.Frenzy_Shoot;
                QualityCategory q = QualityUtility.GenerateQualityCreatedByPawn(actor, SkillDefOf.Shooting, inspirationFlag);

                if (ModsConfig.IdeologyActive && actor.Ideo != null)
                {
                    Precept_Role role = actor.Ideo.GetRole(actor);
                    if (role != null && role.def == InternalDefOf.IdeoRole_ShootingSpecialist)
                    {
                        q = AddLevels(q, 1);
                    }
                }
                if (inspirationFlag)
                {
                    actor.mindState.inspirationHandler.EndInspiration(InternalDefOf.Frenzy_Shoot);
                }
                compQuality.SetQuality(q, null);
            }

            Thing minified = trophy.MakeMinified();
            if (!GenPlace.TryPlaceThing(minified, position, map, ThingPlaceMode.Near, out _))
            {
                minified.Destroy();
                Messages.Message("VQEMH_TrophyNoSpace".Translate(), corpse, MessageTypeDefOf.RejectInput);
                return false;
            }

           

            ThingDef blood = monster.RaceProps.BloodDef;
            if (blood != null)
            {
                for (int i = 0; i < 5; i++)
                {
                    IntVec3 cell = position + GenAdj.AdjacentCellsAndInside.RandomElement();
                    if (cell.InBounds(map))
                        FilthMaker.TryMakeFilth(cell, map, blood);
                }
            }
            map.designationManager.RemoveAllDesignationsOn(corpse);
            corpse.Destroy();
            return true;
        }

        private static QualityCategory AddLevels(QualityCategory quality, int levels)
        {
            return (QualityCategory)Mathf.Min((int)quality + levels, 6);
        }
    }
}
