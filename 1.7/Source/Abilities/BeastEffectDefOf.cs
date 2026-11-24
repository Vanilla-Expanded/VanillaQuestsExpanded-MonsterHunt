using RimWorld;
using Verse;

namespace VQEMonsterHunt
{
    [DefOf]
    public static class BeastEffectDefOf
    {
        public static ThingDef VQEMH_Mote_CastBubble;
        public static ThingDef VQEMH_Mote_TailSwish;
        public static ThingDef VQEMH_Mote_TailDistortion;
        public static FleckDef VQEMH_DirtShot;
        public static FleckDef VQEMH_TailDirtShot;
        public static FleckDef VQEMH_MonsterFootprint;
        public static FleckDef VQEMH_TrampleRocks;
        public static FleckDef VQEMH_GroundCrack;
        public static FleckDef VQEMH_LandingCrack;
        public static FleckDef VQEMH_LandingShockwave;
        public static FleckDef VQEMH_FlightWake;

        static BeastEffectDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(BeastEffectDefOf));
        }
    }
}
