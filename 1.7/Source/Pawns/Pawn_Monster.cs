using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace VEF.Monsters
{
    public class Pawn_Monster: Pawn
    {

        public override string LabelNoCount
        {
            get
            {
                CompMonsterWithAttributes comp = GetComp<CompMonsterWithAttributes>();

                if (comp != null)
                {
                    string forcedLabel = comp.attributes.FirstOrDefault(x => !x.forceLabel.NullOrEmpty())?.forceLabel;

                    if (!forcedLabel.NullOrEmpty())
                    {
                        return forcedLabel;
                    }
                }

                return base.LabelNoCount;
            }
        }
    }
}
