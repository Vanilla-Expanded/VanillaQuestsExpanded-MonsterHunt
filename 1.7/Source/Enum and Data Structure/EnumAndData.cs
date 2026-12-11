using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Verse;

namespace VQEMonsterHunt
{
    public class MonsterPartGraphic
    {
        public Graphic_Multi outlineGraphic;
        public Graphic_Multi mainGraphic;
        public List<DrawData> drawOffsets;
    }

    public enum SculpturePart
    {
        Body,
        Head,
        Tail,
        Attachment,
        Wings
    }

    public class SculptureDrawEntry
    {
        public Graphic_Multi graphic;
        public Material overlayMaterial;
        public Vector3 offset;
        public int layer;
        public int order;
    }
}
