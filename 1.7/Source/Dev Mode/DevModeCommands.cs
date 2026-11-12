using LudeonTK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace VEF.Monsters
{
    public static class DevModeCommands
    {

        [DebugAction("VQE - Monster Hunt", "Random monster with level", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap, displayPriority = 1000)]
        public static List<DebugActionNode> SpawnMonster()
        {
            List<DebugActionNode> list = new List<DebugActionNode>();
            for (int i=1;i<31;i++)
            {
                int level = i;
                list.Add(new DebugActionNode("VQEMH_PowerLevel".Translate()+": "+ level, DebugActionType.ToolMap)
                {
                    
                    action = () =>
                    {
                        MonsterAttributeUtility.SpawnRandomMonster(UI.MouseCell(), Find.CurrentMap, level, true);
                    }
                });
            }
            return list;
        }
        [DebugAction("VQE - Monster Hunt", "Random monster", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void SpawnRandomMonster()
        {
            Map currentMap = Find.CurrentMap;
            MonsterAttributeUtility.SpawnRandomMonster(UI.MouseCell(), Find.CurrentMap, doPostSpawn:true);
        }


    }
}
