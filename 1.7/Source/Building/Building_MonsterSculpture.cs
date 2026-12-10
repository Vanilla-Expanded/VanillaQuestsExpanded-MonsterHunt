using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using VEF.Monsters;
using Verse;

namespace VQEMonsterHunt
{
    public class Building_MonsterSculpture: Building_Art
    {

        public string cachedName;
        public int cachedPowerlevel;
        public float partsScale;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref cachedName, "cachedName");
            Scribe_Values.Look(ref cachedPowerlevel, "cachedPowerlevel");
            Scribe_Values.Look(ref partsScale, "partsScale");

        }

        public override string LabelNoCount
        {
            get
            {
               
                return cachedName!="" ? "VQEMH_Trophy".Translate(cachedName) : base.LabelNoCount;
            }
        }

        public override float GetBeauty(bool outside)
        {
            return 20 * cachedPowerlevel;
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            base.DrawAt(drawLoc, flip);
           
            
                var vector = DrawPos + Altitudes.AltIncVect;
                foreach (MonsterAttributeDef attribute in this.MonsterAttributes.attributes)
                {



                   /* vector.y += Altitudes.AltInc;
                    Vector3 vectorOffset = Vector3.zero;

                    Graphic graphic = GraphicDatabase.Get<Graphic_Multi>(partGraphic, cachedShader != null ? cachedShader.Shader : OGgraphic.Shader, PartScale(pawn) * OGgraphic.drawSize * extraOutlineScale, PartColor(pawn));


                if (overlay.Value.Item2 != Vector2.zero)
                    {
                        vectorOffset.x = overlay.Value.Item2.x;
                        vectorOffset.z = overlay.Value.Item2.y;
                    }
                    overlay.Key.DrawFromDef(vector + vectorOffset, Rot4.North, null, overlay.Value.Item1 ? extrarot : 0);*/
                }
            
        }
    }
}
