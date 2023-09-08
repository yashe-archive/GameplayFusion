using System;
using System.Collections;
using UnityEngine;

namespace Match3
{
    public sealed class M3LevelBase : MonoBehaviour
    {
        public Action OnGameOver;
        [SerializeField] private M3TopHud m3TopHud;
        [SerializeField] private int movesLimit;

        private int _remainingMoves;
        private bool _didWin;

        private void Start()
        {
            _remainingMoves = movesLimit;
            m3TopHud.SetRemainingMoves(_remainingMoves);
        }

        public void GameWin()
        {
            OnGameOver?.Invoke();
            _didWin = true;
            StartCoroutine(WaitForGridFill());
        }

        private void GameLose()
        {
            OnGameOver?.Invoke();
            _didWin = false;
            StartCoroutine(WaitForGridFill());
        }

        public void OnMove()
        {
            _remainingMoves--;
            //TODO: Add Win/Lose logic
            if (_remainingMoves <= 0)
            {
                GameLose();
            }
            m3TopHud.SetRemainingMoves(_remainingMoves);
        }

        public static void OnPieceCleared(M3GamePiece piece)
        {
            switch (piece.Type)
            {
                case M3PieceType.Empty:
                    break;
                case M3PieceType.Normal:
                    break;
                case M3PieceType.Collectible:
                    //TODO: Add 'Key' Collectible Logic here
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private IEnumerator WaitForGridFill()
        {
            while (M3Grid.IsFilling)
                yield return null;

            if (_didWin)
                m3TopHud.OnGameWin();
            else
                m3TopHud.OnGameLose();
        }
    }
}