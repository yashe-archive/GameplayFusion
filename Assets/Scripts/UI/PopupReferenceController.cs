using System;
using JetBrains.Annotations;
using UnityEngine;

namespace UI
{
    public class PopupReferenceController : MonoBehaviour
    {
        [field: SerializeField] public MainMenuViewPresenter MainMenuViewPresenter { get; [UsedImplicitly] private set; }
        [field: SerializeField] public SettingsMenuViewPresenter SettingsMenuViewPresenter { get; [UsedImplicitly] private set; }
        [field: SerializeField] public OptionsMenuViewPresenter OptionsMenuViewPresenter { get; [UsedImplicitly] private set; }
        [field: SerializeField] public GameLoseViewPresenter GameLoseViewPresenter { get; [UsedImplicitly] private set; }
        [field: SerializeField] public GameExitViewPresenter GameExitViewPresenter { get; [UsedImplicitly] private set; }
        //[field: SerializeField] public BaseGameMenuPopup BaseGameMenuPopup { get; [UsedImplicitly] private set; }

        public Action OnBackButtonClicked;
    }
}
