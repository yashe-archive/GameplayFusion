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
        [field: SerializeField] public BaseGameMenuPopup BaseGameMenuPopup { get; private set; }

        public Action OnBackButtonClicked;
    }
}
