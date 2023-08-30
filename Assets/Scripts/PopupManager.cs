using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PopupManager
{
    private readonly AppController _appControllerInstance;
    private readonly PopupReferenceController _popupReferenceController;
    private readonly List<PopupBase> _activePopups = new();
    
    public PopupManager()
    {
        _appControllerInstance = AppController.AppControllerInstance;
        _popupReferenceController = _appControllerInstance.popupReferenceControllerInstance;
        _activePopups.Clear();
        
        Unsubscribe();
        Subscribe();
        
        InitMainMenu();
    }

    private void InitMainMenu()
    {
        _popupReferenceController.MainMenuViewPresenter.OnShow();
        _activePopups.Add(_popupReferenceController.MainMenuViewPresenter);
    }
    
    private void Subscribe()
    {
        if (_popupReferenceController == null)
        {
            Debug.LogError("Missing PopupReferenceController reference");
            return;
        }
        
        //Main Menu Subscriptions
        _popupReferenceController.MainMenuViewPresenter.PlayButtonClickedHandler += PlayButtonClickedHandler;
        _popupReferenceController.MainMenuViewPresenter.SettingsButtonClickedHandler += SettingsButtonClickedHandler;
        _popupReferenceController.MainMenuViewPresenter.OptionsButtonClickedHandler += OptionsButtonClickedHandler;
        
        //Settings Menu Subscriptions
        _popupReferenceController.SettingsMenuViewPresenter.MenuButtonClickedHandler += MenuButtonClickedHandler;
        
        //Game Replay Subscriptions
        _popupReferenceController.GameLoseViewPresenter.OnReplayButtonClicked += OnReplayButtonClicked;
    }
    
    private void Unsubscribe()
    {
        if (_popupReferenceController == null)
        {
            Debug.LogError("Missing PopupReferenceController reference");
            return;
        }
        
        //Main Menu Subscriptions
        _popupReferenceController.MainMenuViewPresenter.PlayButtonClickedHandler -= PlayButtonClickedHandler;
        _popupReferenceController.MainMenuViewPresenter.SettingsButtonClickedHandler -= SettingsButtonClickedHandler;
        _popupReferenceController.MainMenuViewPresenter.OptionsButtonClickedHandler -= OptionsButtonClickedHandler;
        
        //Settings Menu Subscriptions
        _popupReferenceController.SettingsMenuViewPresenter.MenuButtonClickedHandler -= MenuButtonClickedHandler;
        
        //Game Replay Subscriptions
        _popupReferenceController.GameLoseViewPresenter.OnReplayButtonClicked -= OnReplayButtonClicked;
    }

    private void OnReplayButtonClicked()
    {
        //Handle game specific replay state
        Debug.LogError("Replay Button Clicked");
    }

    
    private void PlayButtonClickedHandler()
    {
        ClearAllPopups();
        _appControllerInstance.sceneSwitcherInstance.SwitchToScene(SceneType.BaseGame, null);
    }
    
    private void SettingsButtonClickedHandler()
    {
        ClearLastPopup();
        _popupReferenceController.SettingsMenuViewPresenter.OnShow();
        _activePopups.Add(_popupReferenceController.SettingsMenuViewPresenter);
    }
    
    private void MenuButtonClickedHandler()
    {
        ClearLastPopup();
        _popupReferenceController.MainMenuViewPresenter.OnShow();
        _activePopups.Add(_popupReferenceController.MainMenuViewPresenter);
    }
    
    private void OptionsButtonClickedHandler()
    {
        ClearLastPopup();
        _popupReferenceController.OptionsMenuViewPresenter.OnShow();
        _activePopups.Add(_popupReferenceController.OptionsMenuViewPresenter);
    }

    public void ClearLastPopup()
    {
        if (_activePopups == null || _activePopups.Count == 0) return;
        var lastActivePopup = _activePopups.Last();
        if (lastActivePopup == null) return;
        lastActivePopup.OnHide();
        _activePopups.Remove(lastActivePopup);
    }

    private void ClearAllPopups()
    {
        if (_activePopups == null || _activePopups.Count == 0) return;
        foreach (var popupBase in _activePopups.Where(popupBase => popupBase != null)) 
            popupBase.OnHide();
        _activePopups.Clear();
    }
}
