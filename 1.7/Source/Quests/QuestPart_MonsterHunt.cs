using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace VQEMonsterHunt
{
    public class QuestPart_MonsterHunt : QuestPartActivable
    {
        private const int LairSearchRadius = 40;
        public MonsterHuntSite site;
        public Pawn monster;
        public List<Pawn> helpers = new List<Pawn>();
        public Faction requestingFaction;
        public int powerBudget;
        public MonsterHuntContractIcon contractIcon;
        public string siteTag;
        public int durationTicks = 15 * GenDate.TicksPerDay;
        public bool isContract;
        public PrefabDef lairPrefab;
        public Rot4 lairRotation;
        public string successSignal;
        private int deadlineTick = -1;
        private int noStandingColonistsSince = -1;
        private bool encounterSpawned;
        private bool aggressionStarted;
        private bool playerArrived;

        public override IEnumerable<GlobalTargetInfo> QuestLookTargets
        {
            get
            {
                if (site != null && !site.Destroyed)
                    yield return site;
            }
        }

        public override IEnumerable<Faction> InvolvedFactions
        {
            get { yield return requestingFaction; }
        }

        public override string ExpiryInfoPart => quest.Historical || deadlineTick < 0 ? null : "VQEMH_HuntTimeRemaining".Translate(Mathf.Max(0, deadlineTick - Find.TickManager.TicksGame).ToStringTicksToPeriod());

        public override string DescriptionPart => quest.State == QuestState.NotYetAccepted ? ExpiryInfoPart : null;

        protected override void Enable(SignalArgs receivedArgs)
        {
            base.Enable(receivedArgs);
            deadlineTick = Find.TickManager.TicksGame + durationTicks;
        }

        protected override void ProcessQuestSignal(Signal signal)
        {
            if (quest.Historical)
                return;
            if (signal.tag == siteTag + ".MapGenerated" && !encounterSpawned)
            {
                quest.Accept(null);
                SpawnEncounter();
            }
            else if (signal.tag == siteTag + ".MapRemoved" || signal.tag == siteTag + ".Destroyed")
            {
                Finish(monster?.Dead == true, isContract ? "VQEMH_ContractRetreated" : "VQEMH_HuntRetreated");
            }
                
        }

        private void SpawnEncounter()
        {
            Map map = site.Map;
            IntVec3 center;
            if (isContract ? !TrySpawnLair(map, out center) :
                !RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith(cell => cell.Standable(map) && map.reachability.CanReachMapEdge(cell,
                    TraverseParms.For(TraverseMode.PassDoors)), map, out center))
            {
                Finish(false, "VQEMH_HuntLost");
                return;
            }
            IntVec3 entry = IntVec3.Invalid;
            if (helpers.Count > 0 && !CellRect.WholeMap(map).EdgeCells.Where(cell => cell.Standable(map) && map.reachability.CanReach(cell, center, PathEndMode.OnCell,
                TraverseParms.For(TraverseMode.PassDoors))).TryRandomElement(out entry))
            {
                entry = CellFinder.RandomClosewalkCellNear(center, map, 25);
                Log.Warning("[VQEMH] No accessible map-edge arrival for the hunt scouts; using a nearby arrival instead.");
            }

            GenSpawn.Spawn(monster, center, map);
            foreach (Pawn helper in helpers)
            {
                GenSpawn.Spawn(helper, CellFinder.RandomClosewalkCellNear(entry, map, 6), map);
            }
                
            if (helpers.Count > 0)
                LordMaker.MakeNewLord(requestingFaction, new LordJob_MonsterHunt(monster), map, helpers);
            encounterSpawned = true;
            StartAggression();
        }

        private bool TrySpawnLair(Map map, out IntVec3 monsterCell)
        {
            monsterCell = IntVec3.Invalid;
            if (lairPrefab == null)
                return false;

            map.regionAndRoomUpdater.RebuildAllRegionsAndRooms();
            if (!CellFinder.TryFindRandomCellNear(map.Center, map, LairSearchRadius, cell => CanPlaceLair(map, cell), out IntVec3 center) &&
                !RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith(cell => CanPlaceLair(map, cell), map, out center))
                return false;

            CellRect rect = GenAdj.OccupiedRect(center, lairRotation, lairPrefab.size);
            foreach (IntVec3 cell in rect.Cells)
            {
                map.roofGrid.SetRoof(cell, null);
                List<Thing> things = cell.GetThingList(map);
                for (int i = things.Count - 1; i >= 0; i--)
                {
                    if (things[i] is Plant || things[i] is Mineable)
                        things[i].Destroy(DestroyMode.Vanish);
                }
            }

            PrefabUtility.SpawnPrefab(lairPrefab, map, center, lairRotation);
            map.regionAndRoomUpdater.RebuildAllRegionsAndRooms();
            if (rect.Cells.Where(cell => cell.Standable(map) && map.reachability.CanReachMapEdge(cell,
                TraverseParms.For(TraverseMode.PassDoors))).TryRandomElement(out monsterCell))
                return true;

            bool found = CellFinder.TryFindRandomCellNear(center, map, LairSearchRadius,
                cell => cell.Standable(map) && map.reachability.CanReachMapEdge(cell, TraverseParms.For(TraverseMode.PassDoors)), out monsterCell);
            if (found)
                Log.Warning("[VQEMH] The monster lair has no accessible standing cell; spawning the beast nearby instead.");
            return found;
        }

        private bool CanPlaceLair(Map map, IntVec3 center)
        {
            CellRect rect = GenAdj.OccupiedRect(center, lairRotation, lairPrefab.size);
            if (!rect.ExpandedBy(1).Cells.All(cell => cell.InBounds(map)))
                return false;

            foreach (IntVec3 cell in rect.Cells)
            {
                if (cell.GetTerrain(map).passability == Traversability.Impassable || cell.GetRoof(map) is { isNatural: false })
                    return false;
                foreach (Thing thing in cell.GetThingList(map))
                {
                    if (thing is Pawn || thing is Building && thing is not Mineable || !thing.questTags.NullOrEmpty())
                        return false;
                }
            }

            // Rocks and plants inside the footprint will be cleared. Test access from outside it.
            return rect.ExpandedBy(1).EdgeCells.Any(cell => cell.Standable(map) &&
                map.reachability.CanReachMapEdge(cell, TraverseParms.For(TraverseMode.PassDoors)));
        }

        private void StartAggression()
        {
            monster.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent,forced: true, forceWake: true, transitionSilently: true);
            aggressionStarted = monster.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
            if (aggressionStarted)
            {
                monster.jobs.CheckForJobOverride();
            }
                
        }

        public override void QuestPartTick()
        {
            if (Find.TickManager.TicksGame % 60 != 0) return;
            if (monster == null)
            {
                Finish(false, "VQEMH_HuntLost");
                return;
            }
            if (monster.Dead)
            {
                Finish(true);
                return;
            }
            if (Find.TickManager.TicksGame >= deadlineTick)
            {
                Finish(false, isContract ? "VQEMH_ContractDeadline" : "VQEMH_HuntDeadline");
                return;
            }
            Map map = site?.Map;
            if (!encounterSpawned || map == null) return;
            if (monster.MapHeld != map)
            {
                Finish(false, "VQEMH_HuntLost");
                return;
            }


            if (!aggressionStarted && monster.Spawned && !monster.Downed)
            {
                StartAggression();
            }
                

            List<Pawn> expedition = map.mapPawns.AllPawns.Where(pawn => pawn.Faction == Faction.OfPlayer && pawn.SpawnedOrAnyParentSpawned && (pawn.IsColonist || pawn.IsColonySubhuman ||
            pawn.IsColonyMechPlayerControlled)).ToList();
            playerArrived |= expedition.Count > 0;
            if (!playerArrived || expedition.Any(pawn => !pawn.Dead && !pawn.Downed || pawn.HasDeathRefusalOrResurrecting))
            {
                noStandingColonistsSince = -1;
            } else if (noStandingColonistsSince < 0)
            {
                noStandingColonistsSince = Find.TickManager.TicksGame;
            } else if (Find.TickManager.TicksGame - noStandingColonistsSince >= 600)
            {
                Finish(false, isContract ? "VQEMH_ContractRetreated" : "VQEMH_HuntRetreated");
            }
                
        }

        public override void Notify_PawnKilled(Pawn pawn, DamageInfo? dinfo)
        {
            if (pawn == monster && !quest.Historical)
            {
                Finish(true);
            }
                
        }

        private void Finish(bool success, string failureMessage = null)
        {
            if (quest.Historical)  return;
            if (!success && failureMessage != null)
            {
                Messages.Message(failureMessage.Translate(monster?.LabelShortCap ?? quest.name), MessageTypeDefOf.NegativeEvent, false);
            }
                
            if (success && !successSignal.NullOrEmpty())
                Find.SignalManager.SendSignal(new Signal(successSignal));

            quest.End(success ? QuestEndOutcome.Success : QuestEndOutcome.Fail);
        }

        public override void Cleanup()
        {
            base.Cleanup();
            foreach (Lord lord in helpers.Where(pawn => pawn != null && pawn.Spawned && !pawn.Dead)
            .Select(pawn => pawn.GetLord()).Where(lord => lord?.LordJob is LordJob_MonsterHunt).Distinct().ToList())
            lord.ReceiveMemo(LordJob_MonsterHunt.LeaveMemo);

            if (site != null && site.Spawned && !site.Destroyed && !site.HasMap)
            {
                site.Destroy();
            }
                
        }

        public override bool QuestPartReserves(Pawn pawn)
        {
            return pawn == monster || helpers.Contains(pawn);
        }

        public override void ReplacePawnReferences(Pawn replace, Pawn with)
        {
            if (monster == replace)
            {
                monster = with;
            }
                
            helpers.Replace(replace, with);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref site, "site");
            Scribe_References.Look(ref monster, "monster");
            Scribe_References.Look(ref requestingFaction, "requestingFaction");
            Scribe_Collections.Look(ref helpers, "helpers", LookMode.Reference);
            Scribe_Deep.Look(ref contractIcon, "contractIcon");
            Scribe_Values.Look(ref siteTag, "siteTag");
            Scribe_Values.Look(ref powerBudget, "powerBudget");
            Scribe_Values.Look(ref durationTicks, "durationTicks", 15 * GenDate.TicksPerDay);
            Scribe_Values.Look(ref isContract, "isContract");
            Scribe_Defs.Look(ref lairPrefab, "lairPrefab");
            Scribe_Values.Look(ref lairRotation, "lairRotation");
            Scribe_Values.Look(ref successSignal, "successSignal");
            Scribe_Values.Look(ref deadlineTick, "deadlineTick", -1);
            Scribe_Values.Look(ref noStandingColonistsSince, "noStandingColonistsSince", -1);
            Scribe_Values.Look(ref encounterSpawned, "encounterSpawned");
            Scribe_Values.Look(ref aggressionStarted, "aggressionStarted");
            Scribe_Values.Look(ref playerArrived, "playerArrived");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                helpers.RemoveAll(pawn => pawn == null);
            }
                
        }
    }
}
