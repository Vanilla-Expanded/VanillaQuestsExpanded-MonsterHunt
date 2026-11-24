using RimWorld;
using UnityEngine;

namespace VQEMonsterHunt
{
    public class Mote_BeastCastBubble : MoteBubble
    {
        public CompAbilityEffect_BeastTelegraph owner;

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (owner != null && owner.Active)
                base.DrawAt(drawLoc, flip);
        }

        protected override void TimeInterval(float deltaTime)
        {
            if (owner == null || !owner.Active)
                Destroy();
            else
                base.TimeInterval(deltaTime);
        }
    }
}
