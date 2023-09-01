using System;
using UnityEngine;

namespace UI
{
    public class PopupReferenceController : MonoBehaviour
    {
        [field: SerializeField] public MainMenuViewPresenter MainMenuViewPresenter { get; private set; }
        [field: SerializeField] public SettingsMenuViewPresenter SettingsMenuViewPresenter { get; private set; }
        [field: SerializeField] public OptionsMenuViewPresenter OptionsMenuViewPresenter { get; private set; }
        [field: SerializeField] public GameLoseViewPresenter GameLoseViewPresenter { get; private set; }
        [field: SerializeField] public GameExitViewPresenter GameExitViewPresenter { get; private set; }

        public Action OnBackButtonClicked;
    
        private void Awake()
        {
            Unsubscribe();
            Subscribe();
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            MainMenuViewPresenter.OnCloseButtonClicked += BackButtonClicked;
            SettingsMenuViewPresenter.OnCloseButtonClicked += BackButtonClicked;
            OptionsMenuViewPresenter.OnCloseButtonClicked += BackButtonClicked;
            GameLoseViewPresenter.OnCloseButtonClicked += BackButtonClicked;
            GameExitViewPresenter.OnCloseButtonClicked += BackButtonClicked;
        }
    
        private void Unsubscribe()
        {
            MainMenuViewPresenter.OnCloseButtonClicked -= BackButtonClicked;
            SettingsMenuViewPresenter.OnCloseButtonClicked -= BackButtonClicked;
            OptionsMenuViewPresenter.OnCloseButtonClicked -= BackButtonClicked;
            GameLoseViewPresenter.OnCloseButtonClicked -= BackButtonClicked;
            GameExitViewPresenter.OnCloseButtonClicked -= BackButtonClicked;
        }

        private void BackButtonClicked()
        {
            OnBackButtonClicked.Invoke();
        }
    }
}
