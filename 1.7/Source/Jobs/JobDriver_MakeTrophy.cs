using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace VQEMonsterHunt
{
    public class JobDriver_MakeTrophy : JobDriver
    {
        public const int WorkDuration = 1200;

        private CompConvertIntoSculpture TrophyComp => job.targetA.Thing?.TryGetComp<CompConvertIntoSculpture>();

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, errorOnFailed: errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
            this.FailOn(() => TrophyComp == null || !TrophyComp.CanMakeTrophy || !TrophyComp.IsDesignated);

            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            yield return Toils_General.WaitWith(TargetIndex.A, WorkDuration,useProgressBar: true, face: TargetIndex.A).WithEffect(InternalDefOf.ButcherFlesh, TargetIndex.A).PlaySustainerOrSound(InternalDefOf.Recipe_ButcherCorpseFlesh);
            yield return Toils_General.Do(() =>
            {
                if (TrophyComp == null || !TrophyComp.TryMakeTrophy(pawn))
                {
                    EndJobWith(JobCondition.Incompletable);
                }
                    
            });
        }
    }
}
