using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public enum PopupType
    {
        [UsedImplicitly] Main,
        [UsedImplicitly] Settings,
        [UsedImplicitly] Options,
        [UsedImplicitly] Replay,
        [UsedImplicitly] Exit,
        [UsedImplicitly] BaseGameMenu,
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