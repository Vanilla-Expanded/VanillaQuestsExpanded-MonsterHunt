using UnityEngine;
using Verse;

namespace VEF.Monsters
{
    public enum BeastTelegraphShape { Cone, Blast, Landing, Charge }

    public static class MonsterTelegraphUtility
    {
        public static float Progress(int ticksLeft, int durationTicks)
        {
            return Mathf.Clamp01(1f - (float)ticksLeft / Mathf.Max(1, durationTicks));
        }

        public static float WarmupLineLength(float distance, float lengthFactor, float maxLength)
        {
            float length = distance * Mathf.Clamp01(lengthFactor);
            return maxLength > 0f ? Mathf.Min(length, maxLength) : length;
        }

        // The circle sheet has one extra pixel after its seven square frames.
        public static float ShaderFrameCount(int textureWidth, int frames)
        {
            return (float)textureWidth / Mathf.Max(1, textureWidth / frames);
        }
    }
}
