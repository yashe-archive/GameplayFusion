using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class GameLoseViewPresenter : PopupBase
    {
        public Action OnReplayButtonClicked;
    
        [SerializeField] private Button replayButton;
    
        public override void OnShow()
        {
            base.OnShow();
            if (replayButton == null) return;
            replayButton.onClick.RemoveAllListeners();
            replayButton.onClick.AddListener(() =>
            {
                OnReplayButtonClicked?.Invoke();
            });
        }

        public override void OnHide()
        {
            if (replayButton != null)
            {
                replayButton.onClick.RemoveAllListeners();
            }
            base.OnHide();
        }
    }
}
