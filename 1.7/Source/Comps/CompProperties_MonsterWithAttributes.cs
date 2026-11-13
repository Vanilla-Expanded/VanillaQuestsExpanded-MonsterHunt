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

        public List<MonsterAttributeDef> extraForcedAttributes;

        public string partsPack = "VQE-MonsterHunt";

        public int maxAmountOfAttributes = 12;

        public bool goManhunterOnSpawn = true;

        public CompProperties_MonsterWithAttributes()
        {
            compClass = typeof(CompMonsterWithAttributes);
        }
    }
}
