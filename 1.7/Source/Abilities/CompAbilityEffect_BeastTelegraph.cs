using RimWorld;
using UnityEngine;
using VEF.AnimalBehaviours;
using Verse;

namespace VQEMonsterHunt
{
    public class CompProperties_BeastTelegraph : CompProperties_AbilityEffect
    {
        public BeastTelegraphShape shape;
        public ThingDef aimMote;
        public ThingDef warmupMote;
        public float radius = 0.75f;
        public float coneVisualScale = 0.85f;
        public float warmupLineWidth = 0.8f;
        public float warmupLineLengthFactor = 1f;
        public float warmupLineMaxLength = -1f;
        public bool lockTargetTile = true;
        public bool tailSwish;
        public bool groundCracks;

        public CompProperties_BeastTelegraph()
        {
            compClass = typeof(CompAbilityEffect_BeastTelegraph);
        }
    }

    public class CompAbilityEffect_BeastTelegraph : CompAbilityEffect
    {
        private Stance_Warmup trackedStance;
        private int warmupStartedTick = -1;
        private int warmupDurationTicks;
        private Mote_BeastTelegraph aimMote;
        private Mote_BeastTelegraph warmupMote;
        private Mote_BeastCastBubble castBubble;

        public new CompProperties_BeastTelegraph Props => (CompProperties_BeastTelegraph)props;
        public float Progress => BeastTelegraphUtility.Progress(trackedStance?.ticksLeft ?? 0, warmupDurationTicks);
        public bool Active => parent.pawn.Spawned && !parent.pawn.Dead && !parent.pawn.Downed
            && trackedStance != null && parent.verb.WarmupStance == trackedStance
            && parent.verb.CurrentTarget.IsValid
            && (!parent.verb.CurrentTarget.HasThing ||
                (parent.verb.CurrentTarget.Thing.Spawned && parent.verb.CurrentTarget.Thing.Map == parent.pawn.Map));

        public override void CompTick()
        {
            var stance = parent.verb.WarmupStance;
            if (stance == null || !parent.pawn.Spawned || parent.pawn.Dead || parent.pawn.Downed)
            {
                Cleanup();
                return;
            }

            if (stance != trackedStance)
            {
                // Also covers warmups loaded from a save made before target locking was added.
                if (Props.lockTargetTile)
                    BeastAbilityTargeting.LockWarmupTarget((Verb_CastAbility)parent.verb);
                DestroyMotes();
                // Preserve the original duration across save/load, including time spent stunned.
                if (warmupStartedTick != stance.startedTick || warmupDurationTicks <= 0)
                    warmupDurationTicks = Mathf.Max(1, stance.ticksLeft + Find.TickManager.TicksGame - stance.startedTick);
                warmupStartedTick = stance.startedTick;
                trackedStance = stance;
            }

            if (!Active || !parent.verb.CurrentTarget.Cell.InBounds(parent.pawn.Map))
            {
                DestroyMotes();
                return;
            }

            MaintainMote(ref aimMote, Props.aimMote, false);
            MaintainMote(ref warmupMote, Props.warmupMote, true);
            MaintainCastBubble();
        }

        private void MaintainCastBubble()
        {
            if (castBubble == null || castBubble.Destroyed)
            {
                castBubble = (Mote_BeastCastBubble)ThingMaker.MakeThing(BeastEffectDefOf.VQEMH_Mote_CastBubble);
                castBubble.owner = this;
                castBubble.SetupMoteBubble(parent.def.uiIcon, null);
                // Interaction bubbles already point down-left. Lift larger beasts' bubbles a little
                // further so the icon stays clear of the body.
                castBubble.Attach(parent.pawn, new Vector3(0f, 0f, Mathf.Clamp(Mathf.Sqrt(parent.pawn.BodySize) * 0.2f, 0.15f, 0.65f)));
                GenSpawn.Spawn(castBubble, parent.pawn.Position, parent.pawn.Map);
            }
            castBubble.Maintain();
        }

        private void MaintainMote(ref Mote_BeastTelegraph mote, ThingDef def, bool line)
        {
            if (def == null)
                return;
            if (mote == null || mote.Destroyed)
            {
                mote = (Mote_BeastTelegraph)ThingMaker.MakeThing(def);
                mote.owner = this;
                mote.isWarmupLine = line;
                var cell = !line && (Props.shape == BeastTelegraphShape.Blast || Props.shape == BeastTelegraphShape.Landing)
                    ? parent.verb.CurrentTarget.Cell : parent.pawn.Position;
                GenSpawn.Spawn(mote, cell, parent.pawn.Map);
            }
            mote.Maintain();
            mote.UpdateGeometry();
        }

        public float ConeRange
        {
            get
            {
                var comp = parent.CompOfType<CompAbilityConicalSpew>();
                return comp != null ? ((CompProperties_AbilityConicalSpew)comp.props).range : parent.verb.EffectiveRange;
            }
        }

        public float TargetRadius
        {
            get
            {
                if (Props.shape == BeastTelegraphShape.Blast)
                {
                    var launch = parent.CompOfType<CompAbilityEffect_LaunchProjectile>();
                    if (launch != null)
                        return launch.Props.projectileDef.projectile.explosionRadius;
                }
                return Props.radius;
            }
        }

        public override void Apply(LocalTargetInfo target, LocalTargetInfo dest)
        {
            if (Props.tailSwish)
                BeastAbilityEffects.TailImpact(this, target);
            Cleanup();
            base.Apply(target, dest);
        }

        private void Cleanup()
        {
            DestroyMotes();
            trackedStance = null;
            warmupStartedTick = -1;
            warmupDurationTicks = 0;
        }

        private void DestroyMotes()
        {
            if (aimMote != null && !aimMote.Destroyed) aimMote.Destroy();
            if (warmupMote != null && !warmupMote.Destroyed) warmupMote.Destroy();
            if (castBubble != null && !castBubble.Destroyed) castBubble.Destroy();
            aimMote = null;
            warmupMote = null;
            castBubble = null;
        }

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref warmupStartedTick, "telegraphWarmupStartedTick", -1);
            Scribe_Values.Look(ref warmupDurationTicks, "telegraphWarmupDurationTicks");
        }
    }
}
