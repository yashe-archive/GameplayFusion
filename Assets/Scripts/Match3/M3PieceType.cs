using System;
using UnityEngine;

namespace Match3
{
    public enum M3PieceType
    {
        Empty,
        Normal,
        Collectible,
    }

    [Serializable]
    public struct M3PiecePrefab
    {
        public M3PieceType type;
        public GameObject prefab;
    }
}