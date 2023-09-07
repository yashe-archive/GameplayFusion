using System;
using UnityEngine;

namespace Match3
{
    public enum M3ColorType
    {
        None = 0,
        Red = 1,
        Green = 2,
        Purple = 3,
        Blue = 4,
        Yellow = 5,
        Collectible = 6,
    }

    [Serializable]
    public struct M3ColorSprite
    {
        public M3ColorType color;
        public Sprite sprite;
    }
}