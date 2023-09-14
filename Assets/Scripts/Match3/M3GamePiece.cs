using JetBrains.Annotations;
using UnityEngine;

namespace Match3
{
    public class M3GamePiece : MonoBehaviour
    {
        [field: SerializeField] public M3MovablePiece M3MovableComponent { get; [UsedImplicitly] private set; }
        [field: SerializeField] public M3ColorPiece M3ColorComponent { get; [UsedImplicitly] private set; }
        [field: SerializeField] public M3ClearablePiece M3ClearableComponent { get; [UsedImplicitly] private set;}
        [field: SerializeField] public M3CollectiblePiece M3CollectibleComponent { get; [UsedImplicitly] private set;}
        public M3PieceType Type { get; private set; }
        public M3Grid M3GridRef { get; private set; }
        public bool IsMovable => M3MovableComponent != null;
        public bool IsColored => M3ColorComponent != null;
        public bool IsClearable => M3ClearableComponent != null;
        public bool IsCollectible => M3CollectibleComponent != null;

        private int _x;
        private int _y;

        public int X
        {
            get => _x;
            set
            {
                if (!IsMovable) return;
                _x = value;
            }
        }

        public int Y
        {
            get => _y;
            set
            {
                if (!IsMovable) return;
                _y = value;
            }
        }
        
        public void Init(int x, int y, M3Grid m3Grid, M3PieceType type)
        {
            _x = x;
            _y = y;
            M3GridRef = m3Grid;
            Type = type;
        }

        private void OnMouseEnter()
        {
            M3GridRef.EnterPiece(this);
        }

        private void OnMouseDown()
        {
            M3GridRef.PressPiece(this);
        }

        private void OnMouseUp()
        {
            M3GridRef.ReleasePiece();
        }
    }
}
