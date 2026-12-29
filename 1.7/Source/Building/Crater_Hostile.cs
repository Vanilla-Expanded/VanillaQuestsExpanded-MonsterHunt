using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;
using Verse.AI;

namespace VQEMonsterHunt
{
    public class Crater_Hostile : Building, IAttackTarget
    {
        Thing IAttackTarget.Thing => this;

        public float TargetPriorityFactor => 0.4f;

        public LocalTargetInfo TargetCurrentlyAimingAt => LocalTargetInfo.Invalid;

        public bool ThreatDisabled(IAttackTargetSearcher disabledFor)
        {
            if (!Spawned)
            {
                return true;
            }
           
            return false;
        }
    }
}
