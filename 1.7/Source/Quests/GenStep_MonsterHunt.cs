using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace VQEMonsterHunt
{
    public class GenStep_MonsterHunt : GenStep
    {
        private const int LairSearchRadius = 40;
        public bool spawnLair;

        public static IEnumerable<PrefabDef> Prefabs => DefDatabase<PrefabDef>.AllDefsListForReading.Where(prefab => prefab.defName.StartsWith("VQEMH_MonsterLair_"));

        public override int SeedPart => 684213597;

        public override void Generate(Map map, GenStepParams parms)
        {
            var hunt = ((MonsterHuntSite)parms.sitePart.site).Hunt;
            if ((spawnLair is false || !TrySpawnLair(map, out var center)) &&
                !RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith(cell => IsFreeAccessibleCell(map, cell), map, out center))
            {
                center = map.AllCells.Where(cell => cell.Standable(map)).RandomElement();
            }

            hunt.monster = hunt.monsterData.GeneratePawn(Faction.OfAncientsHostile, map.Tile);
            GenSpawn.Spawn(hunt.monster, center, map);
            if (hunt.helperKinds.Count > 0)
            {
                SpawnHelpers(hunt, map, center);
            }
        }

        private void SpawnHelpers(QuestPart_MonsterHunt hunt, Map map, IntVec3 center)
        {
            if (!CellRect.WholeMap(map).EdgeCells.Where(cell => cell.Standable(map) && !InUsedRect(cell) && map.reachability.CanReach(cell, center, PathEndMode.OnCell,
                TraverseParms.For(TraverseMode.PassDoors))).TryRandomElement(out IntVec3 entry))
            {
                entry = CellFinder.RandomClosewalkCellNear(center, map, 25, cell => !InUsedRect(cell));
                Log.Warning("[VQEMH] No accessible map-edge arrival for the hunt scouts; using a nearby arrival instead.");
            }

            List<Pawn> helpers = [];
            foreach (var kind in hunt.helperKinds)
            {
                var helper = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, hunt.requestingFaction, tile: map.Tile, forceGenerateNewPawn: true,
                    canGeneratePawnRelations: false, mustBeCapableOfViolence: true, forceAddFreeWarmLayerIfNeeded: true));
                GenSpawn.Spawn(helper, CellFinder.RandomClosewalkCellNear(entry, map, 6, cell => !InUsedRect(cell)), map);
                helpers.Add(helper);
            }
            hunt.quest.GetFirstPartOfType<QuestPart_ExtraFaction>().affectedPawns.AddRange(helpers);
            LordMaker.MakeNewLord(hunt.requestingFaction, new LordJob_MonsterHunt(hunt.monster, hunt.quest), map, helpers);
        }

        private bool TrySpawnLair(Map map, out IntVec3 monsterCell)
        {
            monsterCell = IntVec3.Invalid;
            var lairPrefab = Prefabs.RandomElement();
            var lairRotation = PrefabUtility.ValidateRotation(lairPrefab, Rot4.Random);

            map.regionAndRoomUpdater.RebuildAllRegionsAndRooms();
            if (!CellFinder.TryFindRandomCellNear(map.Center, map, LairSearchRadius, cell => CanPlaceLair(map, cell, lairPrefab, lairRotation), out var center) &&
                !RCellFinder.TryFindRandomCellNearTheCenterOfTheMapWith(cell => CanPlaceLair(map, cell, lairPrefab, lairRotation), map, out center))
            {
                return false;
            }

            var rect = GenAdj.OccupiedRect(center, lairRotation, lairPrefab.size);
            foreach (var cell in rect.Cells)
            {
                map.roofGrid.SetRoof(cell, null);
                var things = cell.GetThingList(map);
                for (int i = things.Count - 1; i >= 0; i--)
                {
                    if (things[i] is Plant or Mineable)
                    {
                        things[i].Destroy(DestroyMode.Vanish);
                    }
                }
            }

            PrefabUtility.SpawnPrefab(lairPrefab, map, center, lairRotation, Faction.OfAncientsHostile);
            MapGenerator.UsedRects.Add(rect);
            map.regionAndRoomUpdater.RebuildAllRegionsAndRooms();
            if (rect.Cells.Where(cell => cell.Standable(map) && map.reachability.CanReachMapEdge(cell, TraverseParms.For(TraverseMode.PassDoors))).TryRandomElement(out monsterCell))
            {
                return true;
            }

            var found = CellFinder.TryFindRandomCellNear(center, map, LairSearchRadius, cell => IsFreeAccessibleCell(map, cell), out monsterCell);
            if (found)
            {
                Log.Warning("[VQEMH] The monster lair has no accessible standing cell; spawning the beast nearby instead.");
            }
            return found;
        }

        private static bool IsFreeAccessibleCell(Map map, IntVec3 cell)
        {
            return cell.Standable(map) && !InUsedRect(cell) && map.reachability.CanReachMapEdge(cell, TraverseParms.For(TraverseMode.PassDoors));
        }

        private static bool InUsedRect(IntVec3 cell) => MapGenerator.UsedRects.Any(used => used.Contains(cell));

        private static bool CanPlaceLair(Map map, IntVec3 center, PrefabDef lairPrefab, Rot4 lairRotation)
        {
            var rect = GenAdj.OccupiedRect(center, lairRotation, lairPrefab.size);
            if (!rect.ExpandedBy(1).Cells.All(cell => cell.InBounds(map)) || MapGenerator.UsedRects.Any(used => used.Overlaps(rect)))
            {
                return false;
            }

            foreach (var cell in rect.Cells)
            {
                if (cell.GetTerrain(map).passability == Traversability.Impassable || cell.GetRoof(map)?.isNatural is false)
                {
                    return false;
                }
                foreach (var thing in cell.GetThingList(map))
                {
                    if (thing is Pawn || thing is Building && thing is not Mineable || !thing.questTags.NullOrEmpty())
                    {
                        return false;
                    }
                }
            }

            return rect.ExpandedBy(1).EdgeCells.Any(cell => cell.Standable(map) &&
                map.reachability.CanReachMapEdge(cell, TraverseParms.For(TraverseMode.PassDoors)));
        }
    }
}
