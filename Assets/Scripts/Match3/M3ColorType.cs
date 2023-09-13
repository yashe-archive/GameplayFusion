using System;
using JetBrains.Annotations;
using UnityEngine;

namespace Match3
{
    public enum M3ColorType
    {
        [UsedImplicitly] None = 0,
        [UsedImplicitly] Red = 1,
        [UsedImplicitly] Green = 2,
        [UsedImplicitly] Purple = 3,
        [UsedImplicitly] Blue = 4,
        [UsedImplicitly] Yellow = 5,
    }

    [Serializable]
    public struct M3ColorSprite
    {
        public M3ColorType color;
        public Sprite sprite;
    }
}