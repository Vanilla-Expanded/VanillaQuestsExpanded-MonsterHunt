using UnityEngine;
using Verse;

namespace VQEMonsterHunt
{
    public enum BeastTelegraphShape { Cone, Blast, Landing, Charge }

    public class BeastTelegraphAnimation : DefModExtension
    {
        public int frames = 7;
        public Vector2 pivot = new Vector2(0.5f, 0.041667f);
        public float radius = 0.565f;
        public float aspectRatio = 1f;
    }

    public static class BeastTelegraphUtility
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
