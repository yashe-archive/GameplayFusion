using System;
using UnityEngine;
using UnityEngine.UI;

public class GameLoseContent : MonoBehaviour
{
    [SerializeField] private Button replayButton;
    [SerializeField] private Button backButton;
    [SerializeField] private SceneType gameType;

    private void OnEnable()
    {
        if (backButton)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(OnReplayButtonCalled);
        }
            
        if (!replayButton) return;
        replayButton.onClick.RemoveAllListeners();
        replayButton.onClick.AddListener(OnReplayButtonClicked);
    }
    private void OnDisable()
    {
        if (backButton) 
            backButton.onClick.RemoveAllListeners();

        if (!replayButton) return;
        replayButton.onClick.RemoveAllListeners();
    }
        
    private static void OnReplayButtonCalled()
    {
        AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.BaseGame);
    }

    private void OnReplayButtonClicked()
    {
        AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(gameType);
    }
}