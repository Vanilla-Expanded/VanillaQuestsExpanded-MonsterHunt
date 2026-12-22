using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using UnityEngine;
using VEF.Monsters;
using Verse;

namespace VQEMonsterHunt
{
    public class QuestNode_Root_MonsterHunt : QuestNode
    {
        private const float HelperPoints = 400f;
        private const string PartsPack = "VQE_MonsterHunt_PartsPack";
        private static readonly IntRange MonsterPowerBudget = new IntRange(16, 18);
        private static readonly IntRange[] ContractPowerBudgets =
        {
            new IntRange(5, 10),
            new IntRange(10, 20),
            new IntRange(20, 30)
        };

        public bool isContract;

        public static bool CanGenerate(bool contract = false)
        {
            return (!contract || LairPrefabs().Any()) && MonsterKinds(contract ? 5 : MonsterPowerBudget.min).Any() &&
                EligibleHomeMaps().Any(map => NearbyTiles(map).Any(tile => RequestingFactions(tile, contract).Any()));
        }

        protected override bool TestRunInt(Slate slate)
        {
            return CanGenerate(isContract);
        }

        protected override void RunInt()
        {
            Map homeMap = EligibleHomeMaps().Where(map => NearbyTiles(map).Any(tile => RequestingFactions(tile, isContract).Any())).RandomElement();
            PlanetTile tile = NearbyTiles(homeMap).Where(tile => RequestingFactions(tile, isContract).Any()).RandomElement();
            Faction faction = RequestingFactions(tile, isContract).RandomElement();
            int budget = ChoosePowerBudget(homeMap);
            PawnKindDef kind = MonsterKinds(budget).RandomElementByWeight(k => k.race.GetCompProperties<CompProperties_MonsterWithAttributes>().forcedBodyAttribute.commonality);
            Pawn monster = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, Faction.OfAncientsHostile,tile: tile, forceGenerateNewPawn: true, canGeneratePawnRelations: false));
            MonsterAttributeUtility.SpawnRandomMonster(IntVec3.Zero, homeMap, budget, existingPawn: monster);
            CompMonsterWithAttributes comp = monster.MonsterAttributes;
            comp.attributesGenerated = true;
            MonsterAttributeDef leather = comp.attributes.FirstOrDefault(a => a.category == VEF.Monsters.InternalDefOf.VQEMH_Leather);
            if (leather != null && !leather.colorOverrides.NullOrEmpty())
            {
                comp.cachedLeatherColor = leather.colorOverrides.RandomElement().ToColor;
            }
               

            List<Pawn> helpers = isContract ? new List<Pawn>() : PawnGroupMakerUtility.GeneratePawnKindsExample(HelperParms(faction, tile))
            .Select(helperKind => PawnGenerator.GeneratePawn(new PawnGenerationRequest(helperKind, faction,
            tile: tile, forceGenerateNewPawn: true, canGeneratePawnRelations: false,mustBeCapableOfViolence: true, forceAddFreeWarmLayerIfNeeded: true))).ToList();

            Quest quest = QuestGen.quest;
            MonsterHuntSite site = (MonsterHuntSite)QuestGen_Sites.GenerateSite(new[]
            {
                new SitePartDefWithParams(isContract ? InternalDefOf.VQEMH_MonsterContractEncounter : InternalDefOf.VQEMH_MonsterHuntEncounter, new SitePartParams())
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
                inSignal = isContract ? quest.InitiateSignal : quest.AddedSignal,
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
                durationTicks = (isContract ? 7 : 15) * GenDate.TicksPerDay,
                isContract = isContract,
                inSignalEnable = isContract ? quest.InitiateSignal : quest.AddedSignal,
                signalListenMode = QuestPart.SignalListenMode.OngoingOrNotYetAccepted,
                siteTag = siteTag
            };
            if (isContract)
            {
                hunt.lairPrefab = LairPrefabs().RandomElement();
                hunt.lairRotation = PrefabUtility.ValidateRotation(hunt.lairPrefab, Rot4.Random);
                hunt.successSignal = QuestGen.GenerateNewSignal("MonsterKilled");
            }
            quest.AddPart(hunt);
            if (helpers.Count > 0)
            {
                quest.AddPart(new QuestPart_ExtraFaction
                {
                    extraFaction = new ExtraFaction(faction, ExtraFactionType.HomeFaction),
                    affectedPawns = new List<Pawn>(helpers),
                    areHelpers = true,
                    inSignalEnable = quest.AddedSignal,
                    signalListenMode = QuestPart.SignalListenMode.OngoingOrNotYetAccepted
                });
            }

            KeepPawn(monster);
            foreach (Pawn helper in helpers)
            {
                KeepPawn(helper);
            }
                

            QuestGen.slate.Set("map", homeMap);
            QuestGen.slate.Set("site", site);
            QuestGen.slate.Set("asker", faction.leader);
            QuestGen.slate.Set("monsterName", monster.LabelShortCap.ToString());
            QuestGen.slate.Set("monsterDescription", comp.Description);
            QuestGen.slate.Set("helperCount", helpers.Count);
            if (isContract)
            {
                QuestGen.slate.Set("map", Find.AnyPlayerHomeMap ?? homeMap);
                AddContractRewards(hunt.successSignal, faction);
            }
        }

        private int ChoosePowerBudget(Map homeMap)
        {
            if (!isContract)
                return MonsterPowerBudget.RandomInRange;

            if (QuestGen.slate.Get("points", 0f) <= 0f)
                QuestGen.slate.Set("points", StorytellerUtility.DefaultThreatPointsNow(homeMap));

            DefDatabase<QuestScriptDef>.GetNamed("Util_RandomizePointsChallengeRating").Run();
            QuestScriptDefOf.Util_GetDefaultRewardValueFromPoints.Run();
            return ContractPowerBudgets[QuestGen.quest.challengeRating - 1].RandomInRange;
        }

        private static void AddContractRewards(string successSignal, Faction faction)
        {
            float value = Mathf.Max(250f, QuestGen.slate.Get<float>("rewardValue") * Find.Storyteller.difficulty.EffectiveQuestRewardValueFactor);
            RewardsGeneratorParams parms = new RewardsGeneratorParams
            {
                rewardValue = value,
                giverFaction = faction,
                thingRewardRequired = true,
                thingRewardItemsOnly = true
            };
            // Disable the social-only variant so hostile factions still offer two normal item rewards.
            QuestPart_Choice choices = QuestGen.quest.GiveRewards(parms, successSignal, asker: faction.leader,
                useDifficultyFactor: false, variants: 2);
            if (choices == null)
                return; // The base-game reward-value debugging mode does not generate reward things.

            var restoreInfo = QuestGen.slate.GetRestoreInfo(SlateNames.InSignal);
            QuestGen.slate.Set(SlateNames.InSignal, successSignal);
            try
            {
                while (choices.choices.Count < 2)
                {
                    Reward_Items items = new Reward_Items();
                    items.InitFromValue(value, parms, out _);
                    AddRewardChoice(choices, parms, new List<Reward> { items });
                }

                List<Reward> guaranteed = new List<Reward>();
                float silverValue = value;
                if (faction.CanEverGiveGoodwillRewards && faction.PlayerGoodwill < DiplomacyTuning.MaxGoodwill)
                {
                    Reward_Goodwill goodwill = new Reward_Goodwill();
                    goodwill.InitFromValue(value * 0.3f, parms, out float goodwillValue);
                    guaranteed.Add(goodwill);
                    silverValue -= goodwillValue;
                }

                Reward_Items silver = new Reward_Items();
                int remaining = Mathf.Max(1, Mathf.RoundToInt(silverValue));
                while (remaining > 0)
                {
                    Thing stack = ThingMaker.MakeThing(ThingDefOf.Silver);
                    stack.stackCount = Mathf.Min(remaining, stack.def.stackLimit);
                    silver.items.Add(stack);
                    remaining -= stack.stackCount;
                }
                guaranteed.Add(silver);
                AddRewardChoice(choices, parms, guaranteed);
            }
            finally
            {
                QuestGen.slate.Restore(restoreInfo);
            }
        }

        private static void AddRewardChoice(QuestPart_Choice choices, RewardsGeneratorParams parms, List<Reward> rewards)
        {
            QuestPart_Choice.Choice choice = new QuestPart_Choice.Choice { rewards = rewards };
            for (int i = 0; i < rewards.Count; i++)
            {
                foreach (QuestPart part in rewards[i].GenerateQuestParts(i, parms, null, null, null, null))
                {
                    QuestGen.quest.AddPart(part);
                    choice.questParts.Add(part);
                }
            }
            choices.choices.Add(choice);
        }

        private static IEnumerable<PrefabDef> LairPrefabs()
        {
            return DefDatabase<PrefabDef>.AllDefsListForReading.Where(prefab => prefab.defName.StartsWith("VQEMH_MonsterLair_"));
        }

        private static void KeepPawn(Pawn pawn)
        {
            QuestGen.AddToGeneratedPawns(pawn);
            if (!pawn.IsWorldPawn())
            {
                Find.WorldPawns.PassToWorld(pawn);
            }
                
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

        private static IEnumerable<Faction> RequestingFactions(PlanetTile tile, bool contract)
        {
            return Find.FactionManager.AllFactionsVisible.Where(faction =>
                !faction.IsPlayer && !faction.defeated && !faction.temporary && faction.def.humanlikeFaction &&
                faction.leader != null && (contract || !faction.HostileTo(Faction.OfPlayer) &&
                faction.def.pawnGroupMakers?.Any(maker => maker.kindDef == PawnGroupKindDefOf.Combat &&
                    maker.CanGenerateFrom(HelperParms(faction, tile))) == true));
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

        private static IEnumerable<PawnKindDef> MonsterKinds(int budget)
        {
            return DefDatabase<PawnKindDef>.AllDefsListForReading.Where(kind =>
            {
                CompProperties_MonsterWithAttributes props = kind.race.GetCompProperties<CompProperties_MonsterWithAttributes>();
                return props?.partsPacks?.Contains(PartsPack) == true && props.canTurnIntoTrophy &&
                props.forcedBodyAttribute != null && props.forcedBodyAttribute.commonality > 0f &&
                props.forcedBodyAttribute.powerLevel <= budget;
            });
        }
    }
}
