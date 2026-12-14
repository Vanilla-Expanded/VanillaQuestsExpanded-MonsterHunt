using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using VEF.Monsters;
using Verse;

namespace VQEMonsterHunt
{
    public class QuestNode_Root_MonsterHunt : QuestNode
    {
        private const float HelperPoints = 400f;
        private const string PartsPack = "VQE_MonsterHunt_PartsPack";
        private static readonly IntRange MonsterPowerBudget = new IntRange(16, 18);

        public static bool CanGenerate()
        {
            return MonsterKinds().Any() && EligibleHomeMaps().Any(map =>
                RequestingFactions(map.Tile).Any() && NearbyTiles(map).Any());
        }

        protected override bool TestRunInt(Slate slate)
        {
            return CanGenerate();
        }

        protected override void RunInt()
        {
            Map homeMap = EligibleHomeMaps().Where(map =>
                RequestingFactions(map.Tile).Any() && NearbyTiles(map).Any()).RandomElement();
            PlanetTile tile = NearbyTiles(homeMap).RandomElement();
            Faction faction = RequestingFactions(tile).RandomElement();
            int budget = MonsterPowerBudget.RandomInRange;
            PawnKindDef kind = MonsterKinds().RandomElementByWeight(k =>
                k.race.GetCompProperties<CompProperties_MonsterWithAttributes>().forcedBodyAttribute.commonality);

            Pawn monster = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, Faction.OfAncientsHostile,
                tile: tile, forceGenerateNewPawn: true, canGeneratePawnRelations: false));
            MonsterAttributeUtility.SpawnRandomMonster(IntVec3.Zero, homeMap, budget, existingPawn: monster);
            CompMonsterWithAttributes comp = monster.TryGetComp<CompMonsterWithAttributes>();
            // The existing-pawn generation path does not set this flag itself.
            comp.attributesGenerated = true;
            MonsterAttributeDef leather = comp.attributes.FirstOrDefault(a => a.category == VEF.Monsters.InternalDefOf.VQEMH_Leather);
            if (leather != null && !leather.colorOverrides.NullOrEmpty())
                comp.cachedLeatherColor = leather.colorOverrides.RandomElement().ToColor;

            List<Pawn> helpers = PawnGroupMakerUtility.GeneratePawnKindsExample(HelperParms(faction, tile))
                .Select(helperKind => PawnGenerator.GeneratePawn(new PawnGenerationRequest(helperKind, faction,
                    tile: tile, forceGenerateNewPawn: true, canGeneratePawnRelations: false,
                    mustBeCapableOfViolence: true, forceAddFreeWarmLayerIfNeeded: true))).ToList();

            Quest quest = QuestGen.quest;
            MonsterHuntSite site = (MonsterHuntSite)QuestGen_Sites.GenerateSite(new[]
            {
                new SitePartDefWithParams(InternalDefOf.VQEMH_MonsterHuntEncounter, new SitePartParams())
            }, tile, null, worldObjectDef: InternalDefOf.VQEMH_MonsterHuntSite);
            MonsterAttributeDef head = comp.attributes.First(a => a.category == VEF.Monsters.InternalDefOf.VQEMH_Head);
            site.contractIcon = new MonsterHuntContractIcon(head, comp.cachedLeatherColor, monster.gender);
            site.customLabel = monster.LabelShortCap;
            string siteTag = QuestGen.GenerateNewTargetQuestTag("monsterHuntSite");
            site.questTags ??= new List<string>();
            site.questTags.Add(siteTag);

            quest.AddPart(new QuestPart_SpawnWorldObject
            {
                worldObject = site,
                inSignal = quest.AddedSignal,
                signalListenMode = QuestPart.SignalListenMode.OngoingOrNotYetAccepted
            });
            QuestPart_MonsterHunt hunt = new QuestPart_MonsterHunt
            {
                site = site,
                monster = monster,
                helpers = helpers,
                requestingFaction = faction,
                powerBudget = budget,
                contractIcon = new MonsterHuntContractIcon(head, comp.cachedLeatherColor, monster.gender),
                inSignalEnable = quest.AddedSignal,
                signalListenMode = QuestPart.SignalListenMode.OngoingOrNotYetAccepted,
                siteTag = siteTag
            };
            quest.AddPart(hunt);
            quest.AddPart(new QuestPart_ExtraFaction
            {
                extraFaction = new ExtraFaction(faction, ExtraFactionType.HomeFaction),
                affectedPawns = new List<Pawn>(helpers),
                areHelpers = true,
                inSignalEnable = quest.AddedSignal,
                signalListenMode = QuestPart.SignalListenMode.OngoingOrNotYetAccepted
            });

            KeepPawn(monster);
            foreach (Pawn helper in helpers)
                KeepPawn(helper);

            QuestGen.slate.Set("map", homeMap);
            QuestGen.slate.Set("site", site);
            QuestGen.slate.Set("asker", faction.leader);
            QuestGen.slate.Set("monsterName", monster.LabelShortCap.ToString());
            QuestGen.slate.Set("monsterDescription", comp.Description);
            QuestGen.slate.Set("helperCount", helpers.Count);
        }

        private static void KeepPawn(Pawn pawn)
        {
            QuestGen.AddToGeneratedPawns(pawn);
            if (!pawn.IsWorldPawn())
                Find.WorldPawns.PassToWorld(pawn);
        }

        private static IEnumerable<Map> EligibleHomeMaps()
        {
            return Find.Maps.Where(map => map.IsPlayerHome && !map.Tile.LayerDef.isSpace);
        }

        private static IEnumerable<PlanetTile> NearbyTiles(Map map)
        {
            return QuestNode_Root_WorkSite.PotentialSiteTiles(map.Tile).Where(tile =>
                VEF.Storyteller.QuestNode_Site.IsValidTile(tile) && !Find.WorldObjects.AnyWorldObjectAt(tile));
        }

        private static IEnumerable<Faction> RequestingFactions(PlanetTile tile)
        {
            return Find.FactionManager.AllFactionsVisible.Where(faction =>
                !faction.IsPlayer && !faction.defeated && !faction.temporary && faction.def.humanlikeFaction &&
                faction.leader != null && !faction.HostileTo(Faction.OfPlayer) &&
                faction.def.pawnGroupMakers?.Any(maker => maker.kindDef == PawnGroupKindDefOf.Combat &&
                    maker.CanGenerateFrom(HelperParms(faction, tile))) == true);
        }

        private static PawnGroupMakerParms HelperParms(Faction faction, PlanetTile tile)
        {
            return new PawnGroupMakerParms
            {
                faction = faction,
                tile = tile,
                groupKind = PawnGroupKindDefOf.Combat,
                points = HelperPoints,
                generateFightersOnly = true,
                dontUseSingleUseRocketLaunchers = true,
                raidStrategy = RaidStrategyDefOf.ImmediateAttack
            };
        }

        private static IEnumerable<PawnKindDef> MonsterKinds()
        {
            return DefDatabase<PawnKindDef>.AllDefsListForReading.Where(kind =>
            {
                CompProperties_MonsterWithAttributes props = kind.race.GetCompProperties<CompProperties_MonsterWithAttributes>();
                return props?.partsPacks?.Contains(PartsPack) == true && props.goManhunterOnSpawn &&
                    props.forcedBodyAttribute != null && props.forcedBodyAttribute.commonality > 0f &&
                    props.forcedBodyAttribute.powerLevel <= MonsterPowerBudget.min;
            });
        }
    }
}
