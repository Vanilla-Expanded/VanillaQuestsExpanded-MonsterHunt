using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace VQEMonsterHunt
{
    public class MonsterHuntSite : Site
    {
        public MonsterHuntContractIcon contractIcon;

        public override Texture2D ExpandingIcon => contractIcon?.Texture ?? base.ExpandingIcon;
        public override Color ExpandingIconColor => Color.white;
        public override Material Material => contractIcon?.WorldMaterial ?? base.Material;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref contractIcon, "contractIcon");
        }
    }
}
