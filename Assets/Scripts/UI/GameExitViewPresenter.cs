using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class GameExitViewPresenter : PopupBase
    {
        public Action OnExitButtonClicked;
    
        [SerializeField] private Button exitButton;

        public override void OnShow()
        {
            base.OnShow();
            if (exitButton == null) return;
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(() =>
            {
                OnExitButtonClicked?.Invoke();
            });
        }

        public override void OnHide()
        {
            if (exitButton != null)
            {
                exitButton.onClick.RemoveAllListeners();
            }
            base.OnHide();
        }
    }
}
