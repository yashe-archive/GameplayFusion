using System;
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
    }

    public abstract class PopupBase : MonoBehaviour
    {
        [SerializeField] private Button closeButton;
        public Action OnCloseButtonClicked;

        public PopupType popupType;
    
        public virtual void OnShow()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(OnHide);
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