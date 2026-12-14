using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace VQEMonsterHunt
{
    [HarmonyPatch(typeof(MainTabWindow_Quests), "DoTitle")]
    public static class MonsterHuntQuestIcon
    {
        private static void Prefix(ref Rect innerRect, float curY, Quest ___selected)
        {
            MonsterHuntContractIcon icon = ___selected.GetFirstPartOfType<QuestPart_MonsterHunt>()?.contractIcon;
            if (icon == null)
                return;

            // The individual contract has its own portrait beside the title. VEF continues to draw
            // the chain badge and its tooltip in the quest list and the detail header.
            GUI.DrawTexture(new Rect(innerRect.x, curY, 32f, 32f), icon.Texture);
            innerRect.xMin += 40f;

            // Reserve the area used by VEF's chain badge and the vanilla header buttons.
            float headerButtonsWidth = 32f + 26f + 32f + 4f;
            if (ModsConfig.IdeologyActive && ___selected.charity)
                headerButtonsWidth += 32f + 4f;
            innerRect.xMax -= headerButtonsWidth;
        }
    }
}
