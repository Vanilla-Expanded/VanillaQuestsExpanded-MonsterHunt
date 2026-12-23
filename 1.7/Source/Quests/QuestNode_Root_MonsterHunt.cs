using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using UnityEngine;
using VEF.Monsters;
using VEF.Storyteller;
using Verse;

namespace VQEMonsterHunt
{
    public class QuestNode_Root_MonsterHunt : QuestNode_Site
    {
        private const float HelperPoints = 400f;
        private const int MaxMonsterRolls = 100;
        private const string PartsPack = "VQE_MonsterHunt_PartsPack";
        private static readonly IntRange MonsterPowerBudget = new IntRange(16, 18);
        private static readonly IntRange[] ContractPowerBudgets =
        {
            new IntRange(5, 10),
            new IntRange(10, 20),
            new IntRange(20, 30)
        };

        public bool isContract;

        protected override bool TestRunInt(Slate slate)
        {
            return (isContract is false || GenStep_MonsterHunt.Prefabs.Any()) && MonsterKinds(isContract ? ContractPowerBudgets[0].min : MonsterPowerBudget.min).Any() &&
                Find.Maps.Any(map => map.IsPlayerHome && TryFindHuntTile(map, out _));
        }

        protected override void RunInt()
        {
            var tile = PlanetTile.Invalid;
            var homeMap = Find.Maps.Where(map => map.IsPlayerHome).InRandomOrder().First(map => TryFindHuntTile(map, out tile));
            Faction faction = RequestingFactions(tile, isContract).RandomElement();
            var powerRange = ChoosePowerRange(homeMap);
            MonsterData monsterData;
            int power;
            var rolls = 0;
            do
            {
                var budget = powerRange.RandomInRange;
                PawnKindDef kind = MonsterKinds(budget).RandomElementByWeight(k => k.race.GetCompProperties<CompProperties_MonsterWithAttributes>().forcedBodyAttribute.commonality);
                monsterData = new MonsterData(kind, budget);
                power = monsterData.attributes.Sum(x => x.powerLevel);
                rolls++;
            }
            while ((power < powerRange.min || power > powerRange.max) && rolls < MaxMonsterRolls);

            Quest quest = QuestGen.quest;
            string startSignal = isContract ? quest.InitiateSignal : quest.AddedSignal;
            var site = (MonsterHuntSite)GenerateSite(0f, tile, null, QuestGen.slate, out var siteMapGeneratedSignal, out var siteMapRemovedSignal,
                failWhenMapRemoved: false, timeoutTicks: 0, worldObjectDef: InternalDefOf.VQEMH_MonsterHuntSite, spawnSignal: startSignal,
                spawnListenMode: QuestPart.SignalListenMode.OngoingOrNotYetAccepted);
            site.quest = quest;
            site.customLabel = monsterData.Label;

            var hunt = new QuestPart_MonsterHunt
            {
                site = site,
                monsterData = monsterData,
                requestingFaction = faction,
                durationTicks = (isContract ? 7 : 15) * GenDate.TicksPerDay,
                isContract = isContract,
                inSignalEnable = startSignal,
                signalListenMode = QuestPart.SignalListenMode.OngoingOrNotYetAccepted,
                siteMapGeneratedSignal = siteMapGeneratedSignal,
                siteMapRemovedSignal = siteMapRemovedSignal,
                siteDestroyedSignal = QuestGenUtility.HardcodedSignalWithQuestID("site.Destroyed")
            };
            if (isContract)
            {
                hunt.successSignal = QuestGen.GenerateNewSignal("MonsterKilled");
            }
            else
            {
                hunt.helperKinds = PawnGroupMakerUtility.GeneratePawnKindsExample(HelperParms(faction, tile)).ToList();
                quest.AddPart(new QuestPart_ExtraFaction
                {
                    extraFaction = new ExtraFaction(faction, ExtraFactionType.HomeFaction),
                    areHelpers = true,
                    inSignalEnable = quest.AddedSignal,
                    signalListenMode = QuestPart.SignalListenMode.OngoingOrNotYetAccepted
                });
                QuestGen.slate.Set("faction", faction);
                quest.End(QuestEndOutcome.Fail, inSignal: QuestGenUtility.HardcodedSignalWithQuestID("faction.BecameHostileToPlayer"),
                    signalListenMode: QuestPart.SignalListenMode.OngoingOrNotYetAccepted, sendStandardLetter: true);
            }
            quest.AddPart(hunt);

            QuestGen.slate.Set("map", homeMap);
            QuestGen.slate.Set("asker", faction.leader);
            QuestGen.slate.Set("monsterName", monsterData.Label);
            QuestGen.slate.Set("monsterDescription", monsterData.description);
            QuestGen.slate.Set("helperCount", hunt.helperKinds.Count);
            if (isContract)
            {
                AddContractRewards(hunt.successSignal, faction);
            }
        }

        private bool TryFindHuntTile(Map map, out PlanetTile tile)
        {
            return TryFindSiteTile(map, out tile, x => RequestingFactions(x, isContract).Any());
        }

        private IntRange ChoosePowerRange(Map homeMap)
        {
            if (!isContract)
            {
                return MonsterPowerBudget;
            }

            if (QuestGen.slate.Get("points", 0f) <= 0f)
                QuestGen.slate.Set("points", StorytellerUtility.DefaultThreatPointsNow(homeMap));

            InternalDefOf.Util_RandomizePointsChallengeRating.Run();
            QuestScriptDefOf.Util_GetDefaultRewardValueFromPoints.Run();
            return ContractPowerBudgets[QuestGen.quest.challengeRating - 1];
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
