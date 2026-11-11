using System.Collections.Generic;
using Verse;

namespace VEF.Monsters
{
    public class AttributeSymbolPack
    {
        public class WeightedSymbol
        {
            [MustTranslate]
            public string symbol;

            public float weight = 1f;
        }

        public List<WeightedSymbol> prefixSymbols;

        public List<WeightedSymbol> suffixSymbols;

        public List<WeightedSymbol> adjectives;

        public List<WeightedSymbol> traits;


    }
}