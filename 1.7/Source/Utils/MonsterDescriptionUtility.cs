using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Verse;
using Verse.Grammar;

namespace VEF.Monsters
{
    public static class MonsterDescriptionUtility
    {
        public const int FormatVersion = 3;

        private static readonly string[] SectionKinds = { "Body", "Head", "Leather", "Tail", "EssentialAttachment", "Attachment", "Wings", "Misc" };

        public static string GenerateDescription(CompMonsterWithAttributes comp)
        {
            string voice = Rand.Element("scientific", "oral", "field");
            Pawn pawn = (Pawn)comp.parent;
            string name = pawn.Name?.ToStringShort ?? pawn.LabelNoCount;
            List<MonsterAttributeDef> attributes = comp.attributes.Append(comp.Props.forcedBodyAttribute).Where(attribute => attribute != null)
            .Distinct().OrderBy(attribute => attribute.uiOrder).ToList();

            List<MonsterAttributeDef> forcedDescriptions = attributes.Where(attribute => attribute != comp.Props.forcedBodyAttribute && !string.IsNullOrWhiteSpace(attribute.forceDescription)).ToList();

            if (forcedDescriptions.Count > 0)
            {
                if (!string.IsNullOrWhiteSpace(comp.Props.forcedBodyAttribute?.forceDescription))
                {
                    forcedDescriptions.Add(comp.Props.forcedBodyAttribute);
                }
                return string.Join("\n\n", forcedDescriptions.Select(attribute => attribute.forceDescription.Trim()));
            }

            Dictionary<string, List<string>> sections = SectionKinds.ToDictionary(kind => kind, kind => new List<string>());
            Dictionary<string, List<string>> sectionTraits = SectionKinds.ToDictionary(kind => kind, kind => new List<string>());
            List<string> additionalTraits = new List<string>();

            foreach (MonsterAttributeDef attribute in attributes)
            {
                string kind = attribute.category.LabelCap;
                List<string> traits = Words(attribute.symbolPacks?.traits);
                string trait = traits.RandomElementWithFallback(attribute.label + " features");
                string adjective = Words(attribute.symbolPacks?.adjectives).RandomElementWithFallback("unusual");
                GrammarRequest observation = CreateRequest(voice, name);
                observation.Includes.Add(comp.Props.descriptionMaker_Observations != null ? comp.Props.descriptionMaker_Observations : InternalDefOf.VQEMH_MonsterDescription_Observations);
                observation.Constants["AttributeKind"] = kind;
                observation.Constants["AttributeDef"] = attribute.defName;
                observation.Rules.Add(new Rule_String("AttributeAdjective", adjective));
                observation.Rules.Add(new Rule_String("AttributeTrait", trait));
                sections[kind].Add(GrammarResolver.Resolve("r_observation", observation, capitalizeFirstSentence: false));
                sectionTraits[kind].Add(trait);
                if (kind != "Misc")
                {
                    additionalTraits.AddRange(traits.Where(word => word != trait));
                }
            }

            GrammarRequest request = CreateRequest(voice, name);
            request.Includes.Add(comp.Props.descriptionMaker != null ? comp.Props.descriptionMaker : InternalDefOf.VQEMH_MonsterDescription);
            foreach (string kind in SectionKinds)
            {
                request.Rules.Add(new Rule_String(kind + "Details", JoinList(sections[kind])));
                request.Rules.Add(new Rule_String(kind + "Traits", JoinList(sectionTraits[kind])));
                request.Constants["Has" + kind] = sections[kind].Count > 0 ? "true" : "false";
            }

            // Keep all selected traits, but group miscellaneous traits into at most two sentences.
            List<string> misc = sections["Misc"].InRandomOrder().ToList();
            int split = misc.Count > 3 ? (misc.Count + 1) / 2 : misc.Count;
            request.Rules.Add(new Rule_String("MiscFirst", JoinList(misc.Take(split))));
            request.Rules.Add(new Rule_String("MiscSecond", JoinList(misc.Skip(split))));
            request.Constants["HasSecondMisc"] = misc.Count > split ? "true" : "false";

            int sentenceCount = (sections["Body"].Count > 0 ? 1 : 0)
                + (sections["Head"].Count > 0 ? 1 : 0)
                + (sections["Leather"].Count > 0 || sections["Tail"].Count > 0 ? 1 : 0)
                + (sections["Attachment"].Count > 0 ? 1 : 0)
                + (sections["EssentialAttachment"].Count > 0 ? 1 : 0)
                + (sections["Wings"].Count > 0 ? 1 : 0)
                + (misc.Count > 0 ? 1 : 0)
                + (misc.Count > split ? 1 : 0);
            List<string> details = additionalTraits.Distinct(StringComparer.OrdinalIgnoreCase)
                .InRandomOrder().Take(2).ToList();
            request.Constants["HasDetails"] = sentenceCount < 4 && details.Count > 0 ? "true" : "false";
            request.Rules.Add(new Rule_String("DetailTraits", JoinList(details)));

            string description = GrammarResolver.Resolve("r_description", request);
            return Regex.Replace(description, @"\s+", " ").Trim();
        }

        private static GrammarRequest CreateRequest(string voice, string name)
        {
            GrammarRequest request = new GrammarRequest();
            request.Constants["Voice"] = voice;
            request.Rules.Add(new Rule_String("MonsterName", name));
            return request;
        }



        private static List<string> Words(List<string> symbols)
        {
            return symbols?
                .Where(symbol => !string.IsNullOrWhiteSpace(symbol))
                .Select(symbol => symbol.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();
        }

        private static string JoinList(IEnumerable<string> words)
        {
            List<string> list = words.ToList();
            if (list.Count < 2)
            {
                return list.FirstOrDefault() ?? string.Empty;
            }
            if (list.Count == 2)
            {
                return list[0] + " and " + list[1];
            }
            return string.Join(", ", list.Take(list.Count - 1)) + ", and " + list[list.Count - 1];
        }
    }
}
