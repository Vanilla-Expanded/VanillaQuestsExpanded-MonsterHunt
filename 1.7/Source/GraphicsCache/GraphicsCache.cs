using System;
using UnityEngine;
using Verse;
using HarmonyLib;

namespace VQEMonsterHunt
{
    [StaticConstructorOnStartup]
    public static class GraphicsCache
    {
        public static readonly CachedTexture TrophyOverlay = new CachedTexture("Effects/TrophyOverlay");
    }
}
