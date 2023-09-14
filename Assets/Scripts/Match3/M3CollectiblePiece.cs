using System;
using UnityEngine;

namespace Match3
{
    public class M3CollectiblePiece : MonoBehaviour
    {
        public Action OnCollected;

        public void OnWin()
        {
            Debug.LogError("Reached last row");
        }
    }
}
