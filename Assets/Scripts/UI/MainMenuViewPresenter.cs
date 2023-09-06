using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class MainMenuViewPresenter : PopupBase
    {
        public Action PlayButtonClickedHandler;
        public Action SettingsButtonClickedHandler;
        public Action OptionsButtonClickedHandler;
    
        [SerializeField]private Button playButton;
        [SerializeField]private Button settingsButton;
        [SerializeField]private Button optionsButton;

        public override void OnShow()
        {
            base.OnShow();
        
            if (playButton != null)
            {
                playButton.onClick.RemoveAllListeners();
                playButton.onClick.AddListener(() => PlayButtonClickedHandler?.Invoke());
            } 
        
            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveAllListeners();
                settingsButton.onClick.AddListener(() => SettingsButtonClickedHandler?.Invoke());
            }
        
            if (optionsButton != null)
            {
                optionsButton.onClick.RemoveAllListeners();
                optionsButton.onClick.AddListener(() => OptionsButtonClickedHandler?.Invoke());
            }
        }

        public override void OnHide()
        {
            if (playButton != null)
            {
                playButton.onClick.RemoveAllListeners();
            }
        
            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveAllListeners();
            }
        
            if (optionsButton != null)
            {
                optionsButton.onClick.RemoveAllListeners();
            }
        
            base.OnHide();
        }
    }
}
