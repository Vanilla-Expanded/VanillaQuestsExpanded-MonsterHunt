using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace VQEMonsterHunt
{
    public class LordJob_MonsterHunt : LordJob
    {
        public const string LeaveMemo = "VQEMH_HuntFinished";
        private Pawn monster;

        public LordJob_MonsterHunt() { }

        public LordJob_MonsterHunt(Pawn monster)
        {
            this.monster = monster;
        }

        // Wounded scouts must still receive the exit duty if they recover after the hunt.
        public override bool ShouldRemovePawn(Pawn pawn, PawnLostCondition reason)
        {
            return reason != PawnLostCondition.Incapped && reason != PawnLostCondition.InMentalState;
        }

        public override StateGraph CreateGraph()
        {
            StateGraph graph = new StateGraph();
            LordToil assault = new LordToil_AssaultThings(new[] { monster });
            LordToil exit = new LordToil_ExitMap(LocomotionUrgency.Jog, canDig: true);
            graph.AddToil(assault);
            graph.AddToil(exit);
            Transition leave = new Transition(assault, exit);
            leave.AddTrigger(new Trigger_Memo(LeaveMemo));
            leave.AddPostAction(new TransitionAction_EndAllJobs());
            graph.AddTransition(leave);
            return graph;
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref monster, "monster");
        }
    }
}
