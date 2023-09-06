using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI
{
    public class BaseGameMenuPopup : MonoBehaviour
    {
        private enum GameState
        {
            //Don't change the numbers
            Pause = 0,
            Play = 1,
        }
        
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button playButton;

        private void Start()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.RemoveAllListeners();
                pauseButton.onClick.AddListener(() =>
                {
                    SetGameStateButtonState(GameState.Pause);
                    GameStateButtonClicked(GameState.Pause);
                });
            }

            if (playButton != null)
            {
                playButton.onClick.RemoveAllListeners();
                playButton.onClick.AddListener(() =>
                {
                    SetGameStateButtonState(GameState.Play);
                    GameStateButtonClicked(GameState.Play);
                });
            }
        }

        private void OnDestroy()
        {
            if (pauseButton != null)
            {
                pauseButton.onClick.RemoveAllListeners();
            }

            if (playButton != null)
            {
                playButton.onClick.RemoveAllListeners();
            }
        }

        private static void GameStateButtonClicked(GameState state)
        {
            Time.timeScale = (int)state;
        }
        
        private void SetGameStateButtonState(GameState state)
        {
            var boolState = Convert.ToBoolean(state);
            pauseButton.gameObject.SetActive(boolState);
            playButton.gameObject.SetActive(!boolState);
        }
    }
}
