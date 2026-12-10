using HarmonyLib;
using RimWorld;
using System.Reflection;
using UnityEngine;
using Verse;

namespace VQEMonsterHunt
{
    public class VQEMonsterHunt_Mod : Mod
    {
        public static Harmony harmony;

        public VQEMonsterHunt_Mod(ModContentPack content) : base(content)
        {
            harmony = new Harmony("com.VQEMonsterHunt");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            
        }
    



        

    }


}
