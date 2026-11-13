
using System.Linq;
using UnityEngine;
using Verse;

namespace VEF.Monsters
{
    public class PawnRenderNodeWorker_MonsterGraphics_Offset
        : PawnRenderNodeWorker
    {
        public MonsterAttributeDef GetAttribute(PawnDrawParms parms)
        {
            CompMonsterWithAttributes comp = parms.pawn.GetComp<CompMonsterWithAttributes>();
            return comp.attributes.FirstOrFallback(x => x.category == InternalDefOf.VQEMH_Body);
        }

        public override Vector3 OffsetFor(PawnRenderNode node, PawnDrawParms parms, out Vector3 pivot)
        {
            pivot = PivotFor(node, parms);
            Vector3 vector = new Vector3();
            MonsterAttributeDef attribute;
            if (((PawnRenderNode_MonsterGraphics)node).Props.category == InternalDefOf.VQEMH_Head)
            {
                attribute = GetAttribute(parms);
                if (attribute.headAttachmentPoints != null)
                {
                    vector = attribute.headAttachmentPoints.OffsetForRot(parms.facing);
                    if (attribute.headAttachmentPoints.scaleOffsetByBodySize)
                    {
                        vector *= ConversionRatio(parms.pawn);
                        return vector;
                    }
                }             
            }
            if (((PawnRenderNode_MonsterGraphics)node).Props.category == InternalDefOf.VQEMH_Tail)
            {
                
                attribute = GetAttribute(parms);
                if (attribute.tailAttachmentPoints != null)
                {
                    vector = attribute.tailAttachmentPoints.OffsetForRot(parms.facing);
                    if (attribute.tailAttachmentPoints.scaleOffsetByBodySize)
                    {
                        vector *= ConversionRatio(parms.pawn);
                        return vector;
                    }
                }
            }
            if (((PawnRenderNode_MonsterGraphics)node).Props.category == InternalDefOf.VQEMH_Attachment)
            {
                attribute = GetAttribute(parms);
                if (attribute.genericAttachmentPoints != null)
                {
                    vector = attribute.genericAttachmentPoints.OffsetForRot(parms.facing);
                    if (attribute.genericAttachmentPoints.scaleOffsetByBodySize)
                    {
                        vector *= ConversionRatio(parms.pawn);
                        return vector;
                    }
                }      
            }
            return vector;
        }

        public float ConversionRatio(Pawn pawn)
        {
            return pawn.ageTracker.CurKindLifeStage.bodyGraphicData.drawSize.magnitude / pawn.kindDef.lifeStages.Last().bodyGraphicData.drawSize.magnitude;
        }
    }

   

}
