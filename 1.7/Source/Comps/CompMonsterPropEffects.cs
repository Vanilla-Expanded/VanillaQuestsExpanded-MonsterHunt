using System.Linq;
using RimWorld;
using Verse;

namespace VQEMonsterHunt
{
    public class CompMonsterPropEffects : ThingComp
    {
        private bool leavingsGenerated;
        private CompProperties_MonsterPropEffects Props => (CompProperties_MonsterPropEffects)props;

        public override void PostPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            if (Props.sprayBlood && totalDamageDealt > 0f && parent.Spawned)
                SprayBlood(parent.Map);
        }

        public override void PostDestroy(DestroyMode mode, Map previousMap)
        {
            if (previousMap == null || leavingsGenerated ||
                (mode != DestroyMode.KillFinalize && mode != DestroyMode.Deconstruct))
                return;

            leavingsGenerated = true;
            // A lethal hit despawns the pile before PostPostApplyDamage, so emit its final spray here.
            if (Props.sprayBlood && mode == DestroyMode.KillFinalize)
                SprayBlood(previousMap);

            if (Props.filthDef != null)
            {
                int remaining = Props.filthCount;
                var cells = GenRadial.RadialCellsAround(parent.Position, Props.filthRadius, true)
                    .Where(cell => cell.InBounds(previousMap) && cell.Walkable(previousMap)).InRandomOrder().ToList();
                while (remaining > 0)
                {
                    int before = remaining;
                    foreach (IntVec3 cell in cells)
                    {
                        if (remaining <= 0)
                            break;
                        if (FilthMaker.TryMakeFilth(cell, previousMap, Props.filthDef))
                            remaining--;
                    }
                    // Reuse cells near map edges when possible, but stop if none can accept more filth.
                    if (remaining == before)
                        break;
                }
            }

            if (Props.resourceDef != null)
            {
                int remaining = Props.resourceCount;
                while (remaining > 0)
                {
                    Thing resource = ThingMaker.MakeThing(Props.resourceDef);
                    resource.stackCount = System.Math.Min(remaining, Props.resourceDef.stackLimit);
                    remaining -= resource.stackCount;
                    if (!GenPlace.TryPlaceThing(resource, parent.Position, previousMap, ThingPlaceMode.Near))
                        resource.Destroy(DestroyMode.Vanish);
                }
            }
        }

        private void SprayBlood(Map map)
        {
            TargetInfo target = new TargetInfo(parent.Position, map);
            Effecter effecter = InternalDefOf.Damage_HitFlesh.Spawn();
            effecter.Trigger(target, target);
            effecter.Cleanup();
            FilthMaker.TryMakeFilth(parent.Position, map, ThingDefOf.Filth_Blood);
        }
    }
}
