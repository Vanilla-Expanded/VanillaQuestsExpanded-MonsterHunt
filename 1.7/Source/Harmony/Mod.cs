using Verse;
using HarmonyLib;
using System.Reflection;

namespace VEF.Monsters
{

    public class MonsterHunt_Mod : Mod
    {

        public MonsterHunt_Mod(ModContentPack content) : base(content)
        {
            var harmony = new Harmony("com.VQEMonsterHunt");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }


    }

}
