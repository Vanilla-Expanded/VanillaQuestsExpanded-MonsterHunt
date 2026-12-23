using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace VQEMonsterHunt
{
    public class LordJob_MonsterHunt : LordJob
    {
        private Pawn monster;
        private Quest quest;

        public LordJob_MonsterHunt() { }

        public LordJob_MonsterHunt(Pawn monster, Quest quest)
        {
            this.monster = monster;
            this.quest = quest;
        }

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
            leave.AddTrigger(new Trigger_TickCondition(() => quest.Historical));
            leave.AddPostAction(new TransitionAction_EndAllJobs());
            graph.AddTransition(leave);
            return graph;
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref monster, "monster");
            Scribe_References.Look(ref quest, "quest");
        }
    }
}