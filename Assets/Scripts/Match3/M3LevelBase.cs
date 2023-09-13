using System;
using System.Collections;
using UnityEngine;

namespace Match3
{
    public sealed class M3LevelBase : MonoBehaviour
    {
        [SerializeField] private M3TopHud m3TopHud;

        private int _remainingMoves;
        private bool _didWin;

        private void Awake()
        {
            M3Grid.OnGameOver -= OnGameOver;
            M3Grid.OnGameOver += OnGameOver;
            
            M3Grid.OnMovesCountChanged -= OnMovesCountChanged;
            M3Grid.OnMovesCountChanged += OnMovesCountChanged;
        }

        private void OnGameOver(int obj)
        {
            switch (obj)
            {
                case 0:
                    GameLose();
                    break;
                case 1:
                    GameWin();
                    break;
            }
        }

        private void OnMovesCountChanged(int obj)
        {
            if(obj <= 0)
            {
                GameLose();
            }
            m3TopHud.SetRemainingMoves(obj);
        }

        private void OnDisable()
        {
            M3Grid.OnGameOver -= OnGameOver;
            M3Grid.OnMovesCountChanged -= OnMovesCountChanged;
        }

        private void GameWin()
        {
            _didWin = true;
            StartCoroutine(WaitForGridFill());
        }

        private void GameLose()
        {
            _didWin = false;
            StartCoroutine(WaitForGridFill());
        }
        
        private IEnumerator WaitForGridFill()
        {
            while(M3Grid.IsFilling)
                yield return null;

            if(_didWin)
                m3TopHud.OnGameWin();
            else
                m3TopHud.OnGameLose();
        }
    }
}