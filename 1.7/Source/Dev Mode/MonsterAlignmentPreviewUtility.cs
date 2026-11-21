using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using VEF.AestheticScaling;
using Verse;

namespace VEF.Monsters
{
    public static class MonsterAlignmentPreviewUtility
    {
        internal const int CellSpacing = 10;
        internal static readonly Rot4[] Facings = { Rot4.South, Rot4.East, Rot4.North };

        public static void SpawnGrid(Map map, IntVec3 center, MonsterAttributeDef head, MonsterAttributeDef tail)
        {
            if (map == null) return;

            MonsterAttributeDef wings = DefDatabase<MonsterAttributeDef>.GetNamedSilentFail("VQEMH_Featherwings");
            MonsterAttributeDef leather = DefDatabase<MonsterAttributeDef>.GetNamedSilentFail("VQEMH_Lightleathered");
            if (head == null || tail == null || wings == null || leather == null)
            {
                Reject("Alignment grid: the head, tail, featherwings or lightleather definition is missing.");
                return;
            }

            List<PawnKindDef> kinds = GetBodyKinds(out List<string> missingBodies);
            if (missingBodies.Count > 0 || kinds.Count == 0)
            {
                Reject("Alignment grid: no monster pawn kind for body attributes: " + string.Join(", ", missingBodies));
                return;
            }
            if (!TryGetLayout(center, map.Size, kinds.Count, out CellRect bounds, out int rowsPerBlock))
            {
                Reject("Alignment grid: this map is too small to display three copies of every body.");
                return;
            }

            List<Thing> things = bounds.Cells.SelectMany(cell => cell.GetThingList(map)).Distinct().ToList();
            List<Thing> contents = new List<Thing>();
            foreach (Thing thing in things)
            {
                if (thing is Pawn pawn && pawn.TryGetComp<CompMonsterWithAttributes>()?.alignmentPreview != true)
                {
                    Reject("Alignment grid: choose an area without existing pawns. Only previous alignment previews can be replaced.");
                    return;
                }
                if (thing is IThingHolder holder)
                {
                    ThingOwnerUtility.GetAllThingsRecursively(holder, contents);
                    if (contents.OfType<Pawn>().Any(pawn => !pawn.Dead))
                    {
                        Reject("Alignment grid: the area contains a pawn inside a container. Choose another area.");
                        return;
                    }
                }
            }

            // Generate everything before clearing the map, so a generation failure leaves the area intact.
            List<(Pawn pawn, IntVec3 cell, Rot4 facing)> previews = new List<(Pawn, IntVec3, Rot4)>();
            try
            {
                for (int bodyIndex = 0; bodyIndex < kinds.Count; bodyIndex++)
                {
                    PawnKindDef kind = kinds[bodyIndex];
                    MonsterAttributeDef body = kind.race.GetCompProperties<CompProperties_MonsterWithAttributes>().forcedBodyAttribute;
                    float age = kind.race.race.lifeStageAges.Last().minAge + 1f;
                    int seed = Rand.Int;
                    for (int direction = 0; direction < Facings.Length; direction++)
                    {
                        Pawn pawn;
                        Rand.PushState(seed);
                        try
                        {
                            pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind,
                                faction: null, tile: map.Tile, forceGenerateNewPawn: true,
                                allowDead: false, allowDowned: false, canGeneratePawnRelations: false,
                                allowPregnant: false, allowFood: false, allowAddictions: false,
                                fixedBiologicalAge: age, fixedChronologicalAge: age, fixedGender: Gender.Male,
                                forceNoIdeo: true, forceNoGear: true, developmentalStages: DevelopmentalStage.Adult));
                        }
                        finally
                        {
                            Rand.PopState();
                        }
                        Rot4 facing = Facings[direction];
                        previews.Add((pawn, GetPosition(bounds, rowsPerBlock, bodyIndex, direction), facing));
                        CompMonsterWithAttributes comp = pawn.GetComp<CompMonsterWithAttributes>();
                        comp.alignmentPreview = true;
                        comp.alignmentPreviewRotation = facing;
                        comp.attributesGenerated = true;
                        comp.hasGeneratedName = true;
                        pawn.Name = new NameSingle(body.LabelCap + " - " + facing.ToStringHuman());
                        // This is deliberately a forced visual combination, including on limbless/non-feathered bodies.
                        foreach (MonsterAttributeDef attribute in new[] { body, head, leather, tail, wings })
                            MonsterAttributeUtility.AddAttribute(comp, attribute);
                        // White is the normal "choose a random leather color" sentinel; use a fixed neutral gray instead.
                        comp.cachedLeatherColor = new Color(0.8f, 0.8f, 0.8f);
                        PawnDataCache.GetPawnDataCache(pawn, true);
                    }
                }
            }
            catch (Exception exception)
            {
                foreach (var preview in previews)
                    if (!preview.pawn.Destroyed) preview.pawn.Destroy(DestroyMode.Vanish);
                Log.Error("[VQE - Monster Hunt] Could not generate alignment previews: " + exception);
                Reject("Alignment grid: generation failed. See the error log; the area has not been cleared.");
                return;
            }

            ClearArea(map, bounds, things);
            foreach (var preview in previews)
            {
                GenSpawn.Spawn(preview.pawn, preview.cell, map, preview.facing);
                preview.pawn.jobs.StopAll();
                preview.pawn.pather.StopDead();
                preview.pawn.Rotation = preview.facing;
            }
            Messages.Message($"Spawned {previews.Count} alignment previews. Columns face South, East, North; one row per body. Previews stay frozen, including after saving/loading.",
                MessageTypeDefOf.TaskCompletion, false);
        }

        internal static List<PawnKindDef> GetBodyKinds(out List<string> missingBodies)
        {
            missingBodies = new List<string>();
            List<PawnKindDef> kinds = new List<PawnKindDef>();
            foreach (MonsterAttributeDef body in DefDatabase<MonsterAttributeDef>.AllDefsListForReading
                .Where(attribute => attribute.category == InternalDefOf.VQEMH_Body)
                .OrderBy(attribute => attribute.uiOrder).ThenBy(attribute => attribute.defName))
            {
                PawnKindDef kind = DefDatabase<PawnKindDef>.AllDefsListForReading
                    .Where(candidate => candidate.race?.GetCompProperties<CompProperties_MonsterWithAttributes>()?.forcedBodyAttribute == body)
                    .OrderByDescending(candidate => candidate.race.GetCompProperties<CompProperties_MonsterWithAttributes>().goManhunterOnSpawn)
                    .ThenBy(candidate => candidate.defName).FirstOrDefault();
                if (kind == null) missingBodies.Add(body.defName);
                else kinds.Add(kind);
            }
            return kinds;
        }

        internal static bool TryGetLayout(IntVec3 center, IntVec3 mapSize, int bodyCount, out CellRect bounds, out int rowsPerBlock)
        {
            bounds = default;
            rowsPerBlock = Math.Min(bodyCount, (mapSize.z - 2) / CellSpacing);
            if (bodyCount <= 0 || rowsPerBlock <= 0) return false;
            int blocks = (bodyCount + rowsPerBlock - 1) / rowsPerBlock;
            int width = blocks * Facings.Length * CellSpacing + 1;
            int height = rowsPerBlock * CellSpacing + 1;
            if (width > mapSize.x - 2 || height > mapSize.z - 2) return false;
            int minX = Mathf.Clamp(center.x - width / 2, 1, mapSize.x - width - 1);
            int minZ = Mathf.Clamp(center.z - height / 2, 1, mapSize.z - height - 1);
            bounds = new CellRect(minX, minZ, width, height);
            return true;
        }

        internal static IntVec3 GetPosition(CellRect bounds, int rowsPerBlock, int bodyIndex, int direction)
        {
            int block = bodyIndex / rowsPerBlock;
            int row = bodyIndex % rowsPerBlock;
            return new IntVec3(bounds.minX + (block * Facings.Length + direction) * CellSpacing + CellSpacing / 2,
                0, bounds.maxZ - row * CellSpacing - CellSpacing / 2);
        }

        private static void ClearArea(Map map, CellRect bounds, List<Thing> things)
        {
            // Remove roofs first so destroying supports does not collapse roofs onto the display.
            foreach (IntVec3 cell in bounds.Cells) map.roofGrid.SetRoof(cell, null);
            foreach (Thing thing in things)
                if (!thing.Destroyed) thing.Destroy(DestroyMode.Vanish);
            TerrainDef floor = DefDatabase<TerrainDef>.GetNamed("Concrete");
            TerrainDef line = DefDatabase<TerrainDef>.GetNamed("MetalTile");
            foreach (IntVec3 cell in bounds.Cells)
            {
                int x = cell.x - bounds.minX;
                int z = cell.z - bounds.minZ;
                bool gridLine = x % CellSpacing == 0 || z % CellSpacing == 0;
                bool centerMark = x % CellSpacing == CellSpacing / 2 && z % CellSpacing == CellSpacing / 2;
                map.terrainGrid.SetTerrain(cell, gridLine || centerMark ? line : floor);
                map.snowGrid.SetDepth(cell, 0f);
                map.sandGrid.SetDepth(cell, 0f);
                map.fogGrid.Unfog(cell);
            }
        }

        private static void Reject(string message) => Messages.Message(message, MessageTypeDefOf.RejectInput, false);
    }
}
