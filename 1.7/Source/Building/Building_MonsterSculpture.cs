using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using VEF.Monsters;
using Verse;
using Verse.Noise;

namespace VQEMonsterHunt
{
    public class MonsterPartGraphic
    {
        public Graphic_Multi outlineGraphic;
        public Graphic_Multi mainGraphic;
        public List<DrawData> drawOffsets;
    }

    public class Building_MonsterSculpture : Building_Art
    {
        public string cachedName;
        public int cachedPowerlevel;
        public float partsScale;
        public Color cachedColor;

        public MonsterAttributeDef cachedBodyAttribute;
        public List<MonsterAttributeDef> cachedHeadAttributes= new List<MonsterAttributeDef>();
        public List<MonsterAttributeDef> cachedTailAttributes = new List<MonsterAttributeDef>();
        public List<MonsterAttributeDef> cachedAttachmentAttributes = new List<MonsterAttributeDef>();
        public List<MonsterAttributeDef> cachedWingsAttributes = new List<MonsterAttributeDef>();

        public Graphic_Multi cachedBodyOutlineGraphic;
        public Graphic_Multi cachedBodyMainGraphic;
        private List<MonsterPartGraphic> cachedHeadGraphics;
        private List<MonsterPartGraphic> cachedTailGraphics;
        private List<MonsterPartGraphic> cachedAttachmentGraphics;
        private List<MonsterPartGraphic> cachedWingsGraphics;

        public Graphic_Multi GetBodyOutlineGraphic{  
            get { 
                if(cachedBodyOutlineGraphic is null)
                {
                    Vector2 scale = new Vector2(partsScale, partsScale);
                    Log.Message(scale);
                    cachedBodyOutlineGraphic= (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(cachedBodyAttribute.outlinePath, ShaderTypeDefOf.Cutout.Shader, scale, Color.black);
                }
                return cachedBodyOutlineGraphic;         
            } 
        }       

        public Graphic_Multi GetBodyMainGraphic{
            get
            {
                if (cachedBodyMainGraphic is null)
                {
                    Vector2 scale = new Vector2(partsScale, partsScale);
                    cachedBodyMainGraphic = (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(cachedBodyAttribute.texturePath, cachedBodyAttribute.shaderOverride?.Shader ?? ShaderTypeDefOf.Cutout.Shader, scale, cachedColor);
                }
                return cachedBodyMainGraphic;
            }
        }

        private List<MonsterPartGraphic> GeneratePartGraphics(List<MonsterAttributeDef> attributes, float attachmentScale, List<DrawData> attachmentPoints)
        {
            List<MonsterPartGraphic> graphics = new List<MonsterPartGraphic>();

            Vector2 scale = Vector2.one * partsScale * attachmentScale;

            foreach (MonsterAttributeDef attribute in attributes)
            {
                graphics.Add(new MonsterPartGraphic
                {
                    outlineGraphic = (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(attribute.outlinePath,ShaderTypeDefOf.Cutout.Shader,scale,Color.black),

                    mainGraphic = (Graphic_Multi)GraphicDatabase.Get<Graphic_Multi>(attribute.texturePath,attribute.shaderOverride?.Shader ?? ShaderTypeDefOf.Cutout.Shader,scale,cachedColor),

                    drawOffsets = attachmentPoints
                });
            }

            return graphics;
        }

        public List<MonsterPartGraphic> HeadGraphics => cachedHeadGraphics ??= GeneratePartGraphics(cachedHeadAttributes,cachedBodyAttribute.headAttachmentScale,cachedBodyAttribute.headAttachmentPoints);

        public List<MonsterPartGraphic> TailGraphics => cachedTailGraphics ??= GeneratePartGraphics(cachedTailAttributes,cachedBodyAttribute.tailAttachmentScale,cachedBodyAttribute.tailAttachmentPoints);

        public List<MonsterPartGraphic> AttachmentsGraphics => cachedAttachmentGraphics ??= GeneratePartGraphics(cachedAttachmentAttributes, cachedBodyAttribute.genericAttachmentScale, cachedBodyAttribute.genericAttachmentPoints);

        public List<MonsterPartGraphic> WingGraphics => cachedWingsGraphics ??= GeneratePartGraphics(cachedWingsAttributes,cachedBodyAttribute.wingAttachmentScale,cachedBodyAttribute.wingAttachmentPoints);

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref cachedName, "cachedName");
            Scribe_Values.Look(ref cachedPowerlevel, "cachedPowerlevel");
            Scribe_Values.Look(ref partsScale, "partsScale");
            Scribe_Defs.Look(ref cachedBodyAttribute, "cachedBodyAttribute");
            Scribe_Collections.Look(ref cachedHeadAttributes, "cachedHeadAttributes", LookMode.Def);
            Scribe_Collections.Look(ref cachedTailAttributes, "cachedTailAttributes", LookMode.Def);
            Scribe_Collections.Look(ref cachedAttachmentAttributes, "cachedAttachmentAttributes", LookMode.Def);
            Scribe_Collections.Look(ref cachedWingsAttributes, "cachedWingsAttributes", LookMode.Def);


            Scribe_Values.Look(ref cachedColor, "cachedColor");
        }

        public override string LabelNoCount
        {
            get
            {
                return !cachedName.NullOrEmpty() ? "VQEMH_Trophy".Translate(cachedName) : base.LabelNoCount;
            }
        }

        private void DrawPartGraphics(List<MonsterPartGraphic> graphics, Vector3 drawPos)
        {
            if (graphics.NullOrEmpty())
                return;

            for (int i = 0; i < graphics.Count; i++)
            {
                MonsterPartGraphic graphic = graphics[i];

                Vector3 offset = graphic.drawOffsets != null && i < graphic.drawOffsets.Count
                    ? graphic.drawOffsets[i].OffsetForRot(Rotation)
                    : Vector3.zero;

                Vector3 partPos = drawPos + offset;

                graphic.outlineGraphic.DrawFromDef(partPos, Rotation, null, 0);

                partPos.y += Altitudes.AltInc;

                graphic.mainGraphic.DrawFromDef(partPos, Rotation, null, 0);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            base.DrawAt(drawLoc, flip);


            Vector3 vector = DrawPos + Altitudes.AltIncVect + new Vector3(0f, 0f, 0.5f);
            Vector3 vectorOffset = Vector3.zero;


            vector.y += Altitudes.AltInc;          
            GetBodyOutlineGraphic.DrawFromDef(vector + vectorOffset, Rotation, null, 0);
            vector.y += Altitudes.AltInc;
            GetBodyMainGraphic.DrawFromDef(vector + vectorOffset, Rotation, null, 0);
            vector.y += Altitudes.AltInc;
           
            DrawPartGraphics(HeadGraphics, vector);
            DrawPartGraphics(TailGraphics, vector);
            DrawPartGraphics(AttachmentsGraphics, vector);
            DrawPartGraphics(WingGraphics, vector);

        }


    }
}
