using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public enum PopupType
    {
        Main,
        Settings,
        Options,
        Replay,
        Exit,
        BaseGameMenu,
    }
    
    public abstract class PopupBase : MonoBehaviour
    {
        [SerializeField] private Button closeButton;
        
        public PopupType popupType;
    
        public virtual void OnShow()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(() =>
                {
                    OnHide();
                    AppController.AppControllerInstance.popupReferenceControllerInstance.OnBackButtonClicked?.Invoke();
                });
            }
            gameObject.SetActive(true);
        }

        public virtual void OnHide()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
            }
            gameObject.SetActive(false);
        }
    }
}