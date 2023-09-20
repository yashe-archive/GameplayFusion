using System;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

public class AppController : MonoBehaviour
{
    public SceneSwitcher sceneSwitcherInstance;
    public PopupReferenceController popupReferenceControllerInstance;
    private PopupManager _popupManagerInstance;
    public static AppController AppControllerInstance;
    [SerializeField] private InputAction backButtonInputAction;

    private void Awake()
    {
        if (AppControllerInstance == null)
            AppControllerInstance = this;
        else
            Destroy(this);
        DontDestroyOnLoad(this);
        Application.targetFrameRate = -1;
        _popupManagerInstance = new PopupManager();
        backButtonInputAction.performed -= OnBackButtonPressed;
        backButtonInputAction.performed += OnBackButtonPressed;
        backButtonInputAction.Enable();
    }
    
    private void OnDisable()
    {
        backButtonInputAction.performed -= OnBackButtonPressed;
        backButtonInputAction.Disable();
    }
    
    private void OnBackButtonPressed(InputAction.CallbackContext obj)
    {
        switch (sceneSwitcherInstance.CurrentSceneType)
        {
            case SceneType.MainMenu:
                 popupReferenceControllerInstance.OnBackButtonClicked?.Invoke();
                break;
            case SceneType.BaseGame:
                //sceneSwitcherInstance.SwitchToScene(SceneType.MainMenu);
                break;
            case SceneType.Match3Game:
                //sceneSwitcherInstance.SwitchToScene(SceneType.BaseGame);
                break;
            case SceneType.BrickBreakerGame:
                //sceneSwitcherInstance.SwitchToScene(SceneType.BaseGame);
                break;
            case SceneType.NinJumpGame:
                //sceneSwitcherInstance.SwitchToScene(SceneType.BaseGame);
                break;
            case SceneType.FightingGame:
                //sceneSwitcherInstance.SwitchToScene(SceneType.BaseGame);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
