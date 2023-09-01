using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UI
{
    public class PopupManager
    {
        private readonly AppController _appControllerInstance;
        private readonly PopupReferenceController _popupReferenceController;
        private PopupBase _activePopup;
        private readonly List<PopupBase> _previousPopups = new();
    
        public PopupManager()
        {
            _appControllerInstance = AppController.AppControllerInstance;
            _popupReferenceController = _appControllerInstance.popupReferenceControllerInstance;
            _previousPopups.Clear();
        
            Unsubscribe();
            Subscribe();
        
            MenuButtonClickedHandler();
        }

        private void Subscribe()
        {
            if (_popupReferenceController == null)
            {
                Debug.LogError("Missing PopupReferenceController reference");
                return;
            }

            _popupReferenceController.OnBackButtonClicked += OnBackButtonClicked;
        
            //Main Menu Subscriptions
            _popupReferenceController.MainMenuViewPresenter.PlayButtonClickedHandler += PlayButtonClickedHandler;
            _popupReferenceController.MainMenuViewPresenter.SettingsButtonClickedHandler += SettingsButtonClickedHandler;
            _popupReferenceController.MainMenuViewPresenter.OptionsButtonClickedHandler += OptionsButtonClickedHandler;
        
            //Settings Menu Subscriptions
            _popupReferenceController.SettingsMenuViewPresenter.MenuButtonClickedHandler += MenuButtonClickedHandler;
        
            //Game Replay Subscriptions
            _popupReferenceController.GameLoseViewPresenter.OnReplayButtonClicked += OnReplayButtonClicked;
        
            //Game Exit Subscriptions
            _popupReferenceController.GameExitViewPresenter.OnExitButtonClicked += OnExitButtonClicked;
        }

        private void Unsubscribe()
        {
            if (_popupReferenceController == null)
            {
                Debug.LogError("Missing PopupReferenceController reference");
                return;
            }
        
            _popupReferenceController.OnBackButtonClicked -= OnBackButtonClicked;
        
            //Main Menu Subscriptions
            _popupReferenceController.MainMenuViewPresenter.PlayButtonClickedHandler -= PlayButtonClickedHandler;
            _popupReferenceController.MainMenuViewPresenter.SettingsButtonClickedHandler -= SettingsButtonClickedHandler;
            _popupReferenceController.MainMenuViewPresenter.OptionsButtonClickedHandler -= OptionsButtonClickedHandler;
        
            //Settings Menu Subscriptions
            _popupReferenceController.SettingsMenuViewPresenter.MenuButtonClickedHandler -= MenuButtonClickedHandler;
        
            //Game Replay Subscriptions
            _popupReferenceController.GameLoseViewPresenter.OnReplayButtonClicked -= OnReplayButtonClicked;
        
            //Game Exit Subscriptions
            _popupReferenceController.GameExitViewPresenter.OnExitButtonClicked -= OnExitButtonClicked;
        }

        private void OnReplayButtonClicked()
        {
            //Handle game specific replay state
            Debug.LogError("Replay Button Clicked");
        }

    
        private void PlayButtonClickedHandler()
        {
            ClearAllPopups();
            _appControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.BaseGame, () =>
            {
                //Handle Base Game Transitions UI/ Pre-Requisites here
            });
        }
    
        private void SettingsButtonClickedHandler()
        {
            ClearLastPopup();
            var popup = _popupReferenceController.SettingsMenuViewPresenter;
            popup.OnShow();
            _activePopup = popup;
        }
    
        private void MenuButtonClickedHandler()
        {
            ClearLastPopup();
            var popup = _popupReferenceController.MainMenuViewPresenter;
            popup.OnShow();
            _activePopup = popup;
        }

        private void OptionsButtonClickedHandler()
        {
            ClearLastPopup();
            var popup = _popupReferenceController.OptionsMenuViewPresenter;
            popup.OnShow();
            _activePopup = popup;
        }

        private void SetupLastPopupList(PopupBase popupBase)
        {
            _previousPopups.Add(popupBase);
        }

        private void OnExitButtonClicked()
        {
            Application.Quit();
        }

        public void ClearLastPopup()
        {
            if(_activePopup == null) return;
            SetupLastPopupList(_activePopup);
            _activePopup.OnHide();
            _activePopup = null;
        }

        private void OnBackButtonClicked()
        {
            var popup = _previousPopups.Last();
            popup.OnShow();
            _previousPopups.Remove(popup);
        }

        private void ClearAllPopups()
        {
            if(_activePopup == null) return;
            _activePopup.OnHide();
            _activePopup = null;
            _previousPopups?.Clear();
        }
    }
}
