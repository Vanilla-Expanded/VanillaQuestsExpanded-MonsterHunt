using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace VQEMonsterHunt
{
    public class WorkGiver_MakeTrophy : WorkGiver_Scanner
    {
        public override PathEndMode PathEndMode => PathEndMode.Touch;

        public override IEnumerable<Thing> PotentialWorkThingsGlobal(Pawn pawn)
        {
            foreach (Designation designation in pawn.Map.designationManager
                .SpawnedDesignationsOfDef(InternalDefOf.VQEMH_MakeTrophy))
            {
                yield return designation.target.Thing;
            }
        }

        public override bool ShouldSkip(Pawn pawn, bool forced = false)
        {
            return !pawn.Map.designationManager.AnySpawnedDesignationOfDef(InternalDefOf.VQEMH_MakeTrophy);
        }

        public override bool HasJobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            CompConvertIntoSculpture comp = t.TryGetComp<CompConvertIntoSculpture>();
            return comp != null && comp.CanMakeTrophy && comp.IsDesignated
                && !t.IsForbidden(pawn)
                && pawn.CanReserve(t, ignoreOtherReservations: forced);
        }

        public override Job JobOnThing(Pawn pawn, Thing t, bool forced = false)
        {
            return JobMaker.MakeJob(InternalDefOf.VQEMH_MakeMonsterTrophy, t);
        }
    }
}
