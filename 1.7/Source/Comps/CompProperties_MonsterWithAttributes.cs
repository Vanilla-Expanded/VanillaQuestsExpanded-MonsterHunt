using RimWorld;
using Verse;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VEF.Monsters
{
    public class CompProperties_MonsterWithAttributes : CompProperties
    {
        public MonsterAttributeDef forcedBodyAttribute;

        public string partsPack = "VQE-MonsterHunt";

        public int maxAmountOfAttributes = 12;

        public bool goManhunterOnSpawn = true;

        public int headAmount = 1;

        public int tailAmount = 1;

        public int attachmentAmount = 1;

        public CompProperties_MonsterWithAttributes()
        {
            compClass = typeof(CompMonsterWithAttributes);
        }
    }
}
