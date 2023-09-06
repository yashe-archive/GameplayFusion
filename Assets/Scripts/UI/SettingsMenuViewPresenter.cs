using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SettingsMenuViewPresenter : PopupBase
    {
        public Action SoundToggleClickedHandler;
        public Action MusicToggleClickedHandler;
        public Action MenuButtonClickedHandler;
    
        [SerializeField] private Toggle soundToggle;
        [SerializeField] private Toggle musicToggle;
        [SerializeField] private Button menuButton;

        public override void OnShow()
        {
            base.OnShow();
        
            if (soundToggle != null)
            {
                soundToggle.onValueChanged.RemoveAllListeners();
                soundToggle.onValueChanged.AddListener(_ =>
                {
                    SoundToggleClickedHandler?.Invoke();
                });
            }
        
            if (musicToggle != null)
            {
                musicToggle.onValueChanged.RemoveAllListeners();
                musicToggle.onValueChanged.AddListener(_ =>
                {
                    MusicToggleClickedHandler?.Invoke();                                                                                                                                                                                                                                                                                                                                                                                                                                                                             
                });
            }

            if (menuButton != null)
            {
                menuButton.onClick.RemoveAllListeners();
                menuButton.onClick.AddListener(() =>
                {                                                            
                    MenuButtonClickedHandler?.Invoke();
                });
            }
        }

        public override void OnHide()
        {
            if (soundToggle != null)
            {
                soundToggle.onValueChanged.RemoveAllListeners();
            }

            if (musicToggle != null)
            {
                musicToggle.onValueChanged.RemoveAllListeners();
            }

            if (menuButton != null)
            {
                menuButton.onClick.RemoveAllListeners();
            }
        
            base.OnHide();
        }
    }
}
