
using System.Linq;
using UnityEngine;
using Verse;

namespace VEF.Monsters
{
    public class PawnRenderNodeWorker_MonsterGraphics_Offset
        : PawnRenderNodeWorker
    {
        public MonsterAttributeDef cachedAttribute;

        public MonsterAttributeDef GetAttribute(PawnDrawParms parms)
        {
            if (cachedAttribute is null)
            {
                CompMonsterWithAttributes comp = parms.pawn.GetComp<CompMonsterWithAttributes>();
                cachedAttribute = comp.attributes.Where(x => x.category == InternalDefOf.VQEMH_Body).FirstOrDefault();
            }
            return cachedAttribute;
        }

        public override Vector3 OffsetFor(PawnRenderNode node, PawnDrawParms parms, out Vector3 pivot)
        {
            pivot = PivotFor(node, parms);
            Vector3 vector = new Vector3();
            if (((PawnRenderNode_MonsterGraphics)node).Props.category == InternalDefOf.VQEMH_Head)
            {
                vector = GetAttribute(parms).headAttachmentPoints.OffsetForRot(parms.facing);
                if (GetAttribute(parms).headAttachmentPoints.scaleOffsetByBodySize && parms.pawn.story != null)
                {
                    Vector2 bodyGraphicScale = parms.pawn.story.bodyType.bodyGraphicScale;
                    float num = (bodyGraphicScale.x + bodyGraphicScale.y) / 2f;
                    vector *= num;
                }

            }
            if (((PawnRenderNode_MonsterGraphics)node).Props.category == InternalDefOf.VQEMH_Tail)
            {
                vector = GetAttribute(parms).tailAttachmentPoints.OffsetForRot(parms.facing);
                if (GetAttribute(parms).tailAttachmentPoints.scaleOffsetByBodySize && parms.pawn.story != null)
                {
                    Vector2 bodyGraphicScale = parms.pawn.story.bodyType.bodyGraphicScale;
                    float num = (bodyGraphicScale.x + bodyGraphicScale.y) / 2f;
                    vector *= num;
                }

            }
             
            return vector;
        }


    }
}
