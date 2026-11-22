using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using Verse;

namespace VEF.Monsters
{
    [HarmonyPatch(typeof(Hediff_Pregnant))]
    [HarmonyPatch("DoBirthSpawn")]
    public static class VEF_Monsters_Hediff_Pregnant_DoBirthSpawn_Patch
    {
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> AddAttributes(IEnumerable<CodeInstruction> codeInstructions)
        {
            var codes = codeInstructions.ToList();
            var adjustAttributesTargetMethod = AccessTools.Method(typeof(TaleRecorder), "RecordTale");
            

            var adjustAttributesMethod = AccessTools.Method(typeof(VEF_Monsters_Hediff_Pregnant_DoBirthSpawn_Patch), "AdjustAttributes");
     

            for (var i = 0; i < codes.Count; i++)
            {

                if (i > 0 && codes[i - 1].opcode == OpCodes.Call && codes[i - 1].OperandIs(adjustAttributesTargetMethod))
                {
                    yield return codes[i];
                    yield return new CodeInstruction(OpCodes.Ldloc_2);
                    yield return new CodeInstruction(OpCodes.Ldarg_0);
                    yield return new CodeInstruction(OpCodes.Ldarg_1);
                    yield return new CodeInstruction(OpCodes.Call, adjustAttributesMethod);
                }
                
                    else yield return codes[i];
            }
        }

        public static void AdjustAttributes(Pawn pawn, Pawn mother, Pawn father)
        {
           
            CompMonsterWithAttributes comp = pawn?.TryGetComp<CompMonsterWithAttributes>();
            CompMonsterWithAttributes compMother = mother?.TryGetComp<CompMonsterWithAttributes>();

            if (comp == null || compMother == null) { return; }

            // Remove randomly generated attributes, preserving the body
            foreach (MonsterAttributeDef attribute in comp.attributes.ToList())
            {
                if (attribute.category != InternalDefOf.VQEMH_Body)
                {
                    MonsterAttributeUtility.RemoveAttribute(comp, attribute);
                }
            }

            CompMonsterWithAttributes compFather = father?.TryGetComp<CompMonsterWithAttributes>();

            // If there is no father, inherit all the mother's attributes
            if (compFather == null)
            {
                foreach (MonsterAttributeDef attribute in compMother.attributes)
                {
                    if (attribute.category != InternalDefOf.VQEMH_Body)
                    {
                        MonsterAttributeUtility.AddAttribute(comp, attribute);
                    }
                }
               
                return;
            }

            List<MonsterAttributeDef> motherAttributes = compMother.attributes;
            List<MonsterAttributeDef> fatherAttributes = compFather.attributes;

            InheritAttributes(comp, motherAttributes, fatherAttributes, x => x.category == InternalDefOf.VQEMH_Head, comp.Props.headAmount);
            InheritAttributes(comp, motherAttributes, fatherAttributes, x => x.category == InternalDefOf.VQEMH_Tail, comp.Props.tailAmount);
            InheritAttributes(comp, motherAttributes, fatherAttributes, x => x.category == InternalDefOf.VQEMH_Attachment, comp.Props.attachmentAmount);
            InheritAttributes(comp, motherAttributes, fatherAttributes, x => x.category == InternalDefOf.VQEMH_Leather, 1);

            int remainingSlots = comp.Props.maxAmountOfAttributes - comp.attributes.Count;

            if (remainingSlots > 0)
            {
                InheritAttributes(comp, motherAttributes, fatherAttributes, x => x.category == InternalDefOf.VQEMH_Misc, remainingSlots);
            }
            comp.attributesGenerated = true;

        }

        private static void InheritAttributes(CompMonsterWithAttributes comp, List<MonsterAttributeDef> motherAttributes, List<MonsterAttributeDef> fatherAttributes, Func<MonsterAttributeDef, bool> predicate, int amount)
        {
            List<MonsterAttributeDef> candidates = motherAttributes.Concat(fatherAttributes).Where(x => predicate(x) && !comp.attributes.Contains(x)).Distinct().ToList();

            for (int i = 0; i < amount && candidates.Count > 0; i++)
            {
                MonsterAttributeDef chosen = candidates.RandomElement();
                candidates.Remove(chosen);
                MonsterAttributeUtility.AddAttribute(comp, chosen);
            }
        }



    

    }
}