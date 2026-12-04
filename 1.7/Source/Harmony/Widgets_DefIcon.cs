using HarmonyLib;
using RimWorld;
using UnityEngine;

using Verse;

namespace VEF.Monsters
{

    [HarmonyPatch(typeof(Widgets))]
    [HarmonyPatch("DefIcon")]
    public class VEF_Monsters_Widgets_DefIcon_Patch
    {
        [HarmonyPostfix]
        public static void DoAttributeDefIcon(Rect rect, Def def, Color? color, float scale, Material material, float alpha)
        {
            MonsterAttributeDef attributeDef = def as MonsterAttributeDef;
            if (attributeDef != null)
            {
                GUI.color = color ?? attributeDef.IconColor;
                Widgets.DrawTextureFitted(rect, attributeDef.Icon, scale, material, alpha);
                GUI.color = Color.white;
            }

        }
    }
}