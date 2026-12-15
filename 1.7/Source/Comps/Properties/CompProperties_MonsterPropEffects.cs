using Verse;

namespace VQEMonsterHunt
{
    public class CompProperties_MonsterPropEffects : CompProperties
    {
        public ThingDef filthDef;
        public int filthCount;
        public float filthRadius = 2f;
        public ThingDef resourceDef;
        public int resourceCount;
        public bool sprayBlood;

        public CompProperties_MonsterPropEffects()
        {
            compClass = typeof(CompMonsterPropEffects);
        }
    }
}
