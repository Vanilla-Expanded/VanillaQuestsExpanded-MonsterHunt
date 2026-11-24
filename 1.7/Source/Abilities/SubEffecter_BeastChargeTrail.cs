using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace VEF.Monsters
{
    // Distance-based emission leaves an even trail regardless of flight speed or tick batching.
    public class BeastChargeTrailTracker
    {
        private bool initialized;
        private bool left = true;
        private Vector3 lastPosition;
        private float distanceToNextStep;

        public void Advance(Vector3 position, Vector3 initialDirection, float spacing, Action<Vector3, Vector3, bool> emit)
        {
            spacing = Mathf.Max(0.1f, spacing);
            if (!initialized)
            {
                initialized = true;
                lastPosition = position;
                distanceToNextStep = spacing;
                emit(position, initialDirection, left);
                left = !left;
                return;
            }

            var segment = position - lastPosition;
            float remaining = segment.magnitude;
            if (remaining < 0.0001f)
                return;
            var direction = segment / remaining;
            int emitted = 0;
            while (remaining >= distanceToNextStep && emitted < 16)
            {
                lastPosition += direction * distanceToNextStep;
                remaining -= distanceToNextStep;
                emit(lastPosition, direction, left);
                left = !left;
                distanceToNextStep = spacing;
                emitted++;
            }
            distanceToNextStep = emitted == 16 ? spacing : distanceToNextStep - remaining;
            lastPosition = position;
        }
    }

    public class SubEffecter_BeastChargeTrail : SubEffecter
    {
        private readonly BeastChargeTrailTracker tracker = new BeastChargeTrailTracker();
        private readonly Action<Vector3, Vector3, bool> emitStep;
        private Map map;
        private float scale;

        public SubEffecter_BeastChargeTrail(SubEffecterDef def, Effecter parent) : base(def, parent)
        {
            emitStep = EmitStep;
        }

        public override void SubTrigger(TargetInfo A, TargetInfo B, int overrideSpawnTick = -1, bool force = false)
        {
            UpdateTrail(A);
        }

        public override void SubEffectTick(TargetInfo A, TargetInfo B)
        {
            UpdateTrail(A);
        }

        private void UpdateTrail(TargetInfo source)
        {
            if (!(source.Thing is PawnFlyer flyer) || !flyer.Spawned || flyer.FlyingPawn == null)
                return;
            map = flyer.Map;
            scale = MonsterAbilityEffects.FootprintScale(flyer.FlyingPawn);
            // Charge's flyer has heightFactor=0, so DrawPos is its actual ground position.
            var position = flyer.DrawPos.Yto0();
            var direction = (flyer.DestinationPos.Yto0() - position).normalized;
            if (direction == Vector3.zero)
                direction = flyer.Rotation.FacingCell.ToVector3();
            tracker.Advance(position, direction, 0.9f * scale, emitStep);
        }

        private void EmitStep(Vector3 position, Vector3 direction, bool left)
        {
            MonsterAbilityEffects.ChargeStep(map, position, direction, left, scale);
        }
    }
}
