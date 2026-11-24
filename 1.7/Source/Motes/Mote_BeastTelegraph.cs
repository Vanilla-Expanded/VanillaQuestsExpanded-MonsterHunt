using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace VEF.Monsters
{
    public class Mote_BeastTelegraph : Mote
    {
        public CompAbilityEffect_BeastTelegraph owner;
        public bool isWarmupLine;

        private Mesh mesh;
        private MaterialPropertyBlock propertyBlock;
        private readonly List<Vector3> vertices = new List<Vector3>(4);
        private readonly List<Vector2> uvs = new List<Vector2>(4)
        {
            new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f)
        };
        private static readonly int[] Triangles = { 0, 1, 2, 0, 2, 3 };
        private IntVec3 lastCaster = IntVec3.Invalid;
        private IntVec3 lastTarget = IntVec3.Invalid;
        private MonsterTelegraphAnimationExtension animation;
        private MonsterTelegraphAnimationExtension Animation => animation ??= def.GetModExtension<MonsterTelegraphAnimationExtension>();

        public void UpdateGeometry()
        {
            var caster = owner.parent.pawn.Position;
            var target = owner.parent.verb.CurrentTarget.Cell;
            if (mesh != null && caster == lastCaster && target == lastTarget)
                return;
            lastCaster = caster;
            lastTarget = target;

            var delta = (target - caster).ToVector3();
            float distance = delta.magnitude;
            var forward = distance > 0f ? delta / distance : Vector3.forward;
            bool circle = !isWarmupLine && (owner.Props.shape == BeastTelegraphShape.Blast || owner.Props.shape == BeastTelegraphShape.Landing);
            Position = circle ? target : caster;
            exactPosition = Position.ToVector3Shifted();
            exactPosition.y = def.altitudeLayer.AltitudeFor();

            float width;
            float length;
            Vector2 pivot;
            if (isWarmupLine)
            {
                width = owner.Props.warmupLineWidth;
                length = MonsterTelegraphUtility.WarmupLineLength(distance, owner.Props.warmupLineLengthFactor, owner.Props.warmupLineMaxLength);
                pivot = new Vector2(0.5f, 0f);
            }
            else if (circle)
            {
                width = length = owner.TargetRadius / Animation.radius;
                pivot = new Vector2(0.5f, 0.5f);
                forward = Vector3.forward;
            }
            else if (owner.Props.shape == BeastTelegraphShape.Cone)
            {
                // Draw the supplied sector as a complete square sprite, with its tip at the caster.
                // Do not warp its angle or cut it into damage cells.
                width = length = owner.ConeRange * owner.Props.coneVisualScale / Animation.radius;
                pivot = Animation.pivot;
            }
            else
            {
                // One strip from caster to target, preserving the 200 x 768 frame proportions.
                // The old damage envelope added seven tiles of length and forced a seven-tile width.
                length = distance;
                width = length * Animation.aspectRatio;
                pivot = new Vector2(0.5f, 0f);
            }

            var side = new Vector3(forward.z, 0f, -forward.x);
            vertices.Clear();
            foreach (var uv in uvs)
                vertices.Add(side * ((uv.x - pivot.x) * width) + forward * ((uv.y - pivot.y) * length));

            if (mesh == null)
            {
                mesh = new Mesh { name = "Beast ability telegraph" };
                mesh.MarkDynamic();
            }
            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(Triangles, 0);
            mesh.RecalculateBounds();
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            if (owner == null || !owner.Active || mesh == null || Find.UIRoot.HideMotes)
                return;
            propertyBlock ??= new MaterialPropertyBlock();
            var material = Graphic.MatSingle;
            // The Core aim shader doubles RGBA. Cancel that boost so the artwork's red channel
            // does not clip first and shift the warning toward orange; also preserve linear fades.
            propertyBlock.SetColor(ShaderPropertyIDs.Color, instanceColor * new Color(0.5f, 0.5f, 0.5f, Alpha * 0.5f));
            propertyBlock.SetFloat("_NumFrames", MonsterTelegraphUtility.ShaderFrameCount(material.mainTexture.width, Animation.frames));
            propertyBlock.SetFloat("_FramesPerSec", 1f);
            // Drive the shader's frame crossfade from the stance, including stuns and save/load.
            propertyBlock.SetFloat("_AgeSecs", owner.Progress * (Animation.frames - 1));
            UnityEngine.Graphics.DrawMesh(mesh, exactPosition, Quaternion.identity, material, 0, null, 0, propertyBlock);
        }

        protected override void TimeInterval(float deltaTime)
        {
            if (owner == null || !owner.Active)
            {
                Destroy();
                return;
            }
            base.TimeInterval(deltaTime);
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            ReleaseMesh();
            base.DeSpawn(mode);
        }

        public override void Notify_MyMapRemoved()
        {
            ReleaseMesh();
            base.Notify_MyMapRemoved();
        }

        private void ReleaseMesh()
        {
            if (mesh != null) Object.Destroy(mesh);
            mesh = null;
        }
    }
}
