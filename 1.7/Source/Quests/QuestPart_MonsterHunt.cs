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
        private const int DurationTicks = 15 * GenDate.TicksPerDay;
        public MonsterHuntSite site;
        public Pawn monster;
        public List<Pawn> helpers = new List<Pawn>();
        public Faction requestingFaction;
        public int powerBudget;
        public MonsterHuntContractIcon contractIcon;
        public string siteTag;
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

        public override string ExpiryInfoPart => quest.Historical || deadlineTick < 0 ? null :
            "VQEMH_HuntTimeRemaining".Translate(Mathf.Max(0, deadlineTick - Find.TickManager.TicksGame).ToStringTicksToPeriod());

        public override string DescriptionPart => quest.State == QuestState.NotYetAccepted ? ExpiryInfoPart : null;

        protected override void Enable(SignalArgs receivedArgs)
        {
            base.Enable(receivedArgs);
            deadlineTick = Find.TickManager.TicksGame + DurationTicks;
        }

        protected override void ProcessQuestSignal(Signal signal)
        {
            if (quest.Historical)
                return;
            if (signal.tag == siteTag + ".MapGenerated" && !encounterSpawned)
            {
                // Traveling directly to an offered contract also accepts it.
                quest.Accept(null);
                SpawnEncounter();
            }
            else if (signal.tag == siteTag + ".MapRemoved" || signal.tag == siteTag + ".Destroyed")
                Finish(monster?.Dead == true, "VQEMH_HuntRetreated");
        }

        private void SpawnEncounter()
        {
            Map map = site.Map;
            if (!RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith(
                cell => cell.Standable(map) && map.reachability.CanReachMapEdge(cell,
                    TraverseParms.For(TraverseMode.PassDoors)), map, out IntVec3 center))
            {
                Finish(false, "VQEMH_HuntLost");
                return;
            }
            if (!CellRect.WholeMap(map).EdgeCells.Where(cell => cell.Standable(map) &&
                map.reachability.CanReach(cell, center, PathEndMode.OnCell,
                    TraverseParms.For(TraverseMode.PassDoors))).TryRandomElement(out IntVec3 entry))
            {
                Finish(false, "VQEMH_HuntLost");
                return;
            }

            GenSpawn.Spawn(monster, center, map);
            foreach (Pawn helper in helpers)
                GenSpawn.Spawn(helper, CellFinder.RandomClosewalkCellNear(entry, map, 6), map);
            LordMaker.MakeNewLord(requestingFaction, new LordJob_MonsterHunt(monster), map, helpers);
            encounterSpawned = true;
            StartAggression();
        }

        private void StartAggression()
        {
            // Comp.PostSpawnSetup runs before Pawn.SpawnSetup removes a saved pawn from WorldPawns,
            // so the normal manhunter-on-spawn hook is rejected there. Start it after spawning finishes.
            monster.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent,
                forced: true, forceWake: true, transitionSilently: true);
            aggressionStarted = monster.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
            if (aggressionStarted)
                monster.jobs.CheckForJobOverride();
        }

        public override void QuestPartTick()
        {
            if (Find.TickManager.TicksGame % 60 != 0)
                return;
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
                Finish(false, "VQEMH_HuntDeadline");
                return;
            }
            Map map = site?.Map;
            if (!encounterSpawned || map == null)
                return;
            if (monster.MapHeld != map)
            {
                Finish(false, "VQEMH_HuntLost");
                return;
            }

            // Also repair hunts whose encounters were spawned before aggression was initialized explicitly.
            if (!aggressionStarted && monster.Spawned && !monster.Downed)
                StartAggression();

            List<Pawn> expedition = map.mapPawns.AllPawns.Where(pawn => pawn.Faction == Faction.OfPlayer &&
                pawn.SpawnedOrAnyParentSpawned && (pawn.IsColonist || pawn.IsColonySubhuman ||
                    pawn.IsColonyMechPlayerControlled)).ToList();
            playerArrived |= expedition.Count > 0;
            if (!playerArrived || expedition.Any(pawn => !pawn.Dead && !pawn.Downed || pawn.HasDeathRefusalOrResurrecting))
                noStandingColonistsSince = -1;
            else if (noStandingColonistsSince < 0)
                noStandingColonistsSince = Find.TickManager.TicksGame;
            // Avoid resolving defeat during a brief transition into or out of a transport.
            else if (Find.TickManager.TicksGame - noStandingColonistsSince >= 600)
                Finish(false, "VQEMH_HuntRetreated");
        }

        public override void Notify_PawnKilled(Pawn pawn, DamageInfo? dinfo)
        {
            if (pawn == monster && !quest.Historical)
                Finish(true);
        }

        private void Finish(bool success, string failureMessage = null)
        {
            if (quest.Historical)
                return;
            if (!success && failureMessage != null)
                Messages.Message(failureMessage.Translate(monster?.LabelShortCap ?? quest.name),
                    MessageTypeDefOf.NegativeEvent, false);
            quest.End(success ? QuestEndOutcome.Success : QuestEndOutcome.Fail);
        }

        public override void Cleanup()
        {
            base.Cleanup();
            foreach (Lord lord in helpers.Where(pawn => pawn != null && pawn.Spawned && !pawn.Dead)
                .Select(pawn => pawn.GetLord()).Where(lord => lord?.LordJob is LordJob_MonsterHunt).Distinct().ToList())
                lord.ReceiveMemo(LordJob_MonsterHunt.LeaveMemo);
            // Keep an occupied map, including the corpse, available for trophy-making and recovery.
            if (site != null && !site.Destroyed && !site.HasMap)
                site.Destroy();
        }

        public override bool QuestPartReserves(Pawn pawn)
        {
            return pawn == monster || helpers.Contains(pawn);
        }

        public override void ReplacePawnReferences(Pawn replace, Pawn with)
        {
            if (monster == replace)
                monster = with;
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
            Scribe_Values.Look(ref deadlineTick, "deadlineTick", -1);
            Scribe_Values.Look(ref noStandingColonistsSince, "noStandingColonistsSince", -1);
            Scribe_Values.Look(ref encounterSpawned, "encounterSpawned");
            Scribe_Values.Look(ref aggressionStarted, "aggressionStarted");
            Scribe_Values.Look(ref playerArrived, "playerArrived");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
                helpers.RemoveAll(pawn => pawn == null);
        }
    }
}
