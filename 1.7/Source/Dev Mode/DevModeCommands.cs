using LudeonTK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VEF.Monsters;
using Verse;

namespace VQEMonsterHunt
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

        [DebugAction("VQE - Monster Hunt", "Remove attribute", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static void RemoveAttributeFromAnimal()
        {
            Thing item = Find.CurrentMap.thingGrid.ThingsAt(UI.MouseCell()).Where(x => x is Pawn pawn && pawn.MonsterAttributes != null)?.First();
            if (item != null)
            {
                Find.WindowStack.Add(new Dialog_DebugOptionListLister(Options_RemoveAttribute(item)));
            }
        }

        public static List<DebugMenuOption> Options_RemoveAttribute(Thing thing)
        {
            Pawn pawn = thing as Pawn;
            List<DebugMenuOption> list = new List<DebugMenuOption>();
            CompMonsterWithAttributes comp = pawn.MonsterAttributes;
            if (comp != null)
            {
                foreach (MonsterAttributeDef item in comp.attributes)
                {
                    
                    list.Add(new DebugMenuOption(item.LabelCap, DebugMenuOptionMode.Action, delegate
                    {
                        MonsterAttributeUtility.RemoveAttribute(comp, item);
                        DebugActionsUtility.DustPuffFrom(thing);
                    }));
                }
                return list;
            }


            return list;
        }


        [DebugAction("VQE - Monster Hunt", "Monster alignment grid", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        public static List<DebugActionNode> SpawnAlignmentGrid()
        {
            return DefDatabase<MonsterAttributeDef>.AllDefsListForReading
                .Where(attribute => attribute.category == VEF.Monsters.InternalDefOf.VQEMH_Head && !attribute.texturePath.NullOrEmpty() && attribute.belongsToPartsPacks?.Contains("VQE_MonsterHunt_PartsPack") == true)
                .OrderBy(attribute => attribute.label)
                .Select(head => new DebugActionNode("Head: " + head.LabelCap)
                {
                    childGetter = () => DefDatabase<MonsterAttributeDef>.AllDefsListForReading
                        .Where(attribute => attribute.category == VEF.Monsters.InternalDefOf.VQEMH_Tail && !attribute.texturePath.NullOrEmpty() && attribute.belongsToPartsPacks?.Contains("VQE_MonsterHunt_PartsPack") == true)
                        .OrderBy(attribute => attribute.label)
                        .Select(tail => new DebugActionNode("Tail: " + tail.LabelCap, DebugActionType.ToolMap)
                        {
                            action = () => MonsterAlignmentPreviewUtility.SpawnGrid(Find.CurrentMap, UI.MouseCell(), head, tail)
                        }).ToList()
                }).ToList();
        }


    }
}
