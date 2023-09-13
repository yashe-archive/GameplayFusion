using UnityEngine;
using UnityEngine.UI;

namespace Match3
{
    public class M3WinContent : MonoBehaviour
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
}
