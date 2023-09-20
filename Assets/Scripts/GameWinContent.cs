using UnityEngine;
using UnityEngine.UI;

public class GameWinContent : MonoBehaviour
{
    [SerializeField] private Button backButton;

    private void OnEnable()
    {
        if (!backButton) return;
        backButton.onClick.RemoveAllListeners();
        backButton.onClick.AddListener(OnBackButtonCalled);
    }
        
    private void OnDisable()
    {
        if (backButton) 
            backButton.onClick.RemoveAllListeners();
    }
        
    private static void OnBackButtonCalled()
    {
        AppController.AppControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.BaseGame);
    }
}