using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace VQEMonsterHunt
{
    [HarmonyPatch(typeof(MainTabWindow_Quests), "DoTitle")]
    public static class MonsterHuntQuestIcon
    {
        public static void Prefix(ref Rect innerRect, float curY, Quest ___selected)
        {
            MonsterHuntContractIcon icon = ___selected.GetFirstPartOfType<QuestPart_MonsterHunt>()?.contractIcon;
            if (icon == null) return;

            GUI.DrawTexture(new Rect(innerRect.x, curY, 32f, 32f), icon.Texture);
            innerRect.xMin += 40f;

            float headerButtonsWidth = 32f + 26f + 32f + 4f;
            if (ModsConfig.IdeologyActive && ___selected.charity)
            {
                headerButtonsWidth += 32f + 4f;
            }
               
            innerRect.xMax -= headerButtonsWidth;
        }
    }
}
