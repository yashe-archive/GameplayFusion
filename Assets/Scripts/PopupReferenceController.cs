using UnityEngine;

public class PopupReferenceController : MonoBehaviour
{
    [field: SerializeField] public MainMenuViewPresenter MainMenuViewPresenter { get; private set; }
    [field: SerializeField] public SettingsMenuViewPresenter SettingsMenuViewPresenter { get; private set; }
    [field: SerializeField] public OptionsMenuViewPresenter OptionsMenuViewPresenter { get; private set; }
    [field: SerializeField] public GameLoseViewPresenter GameLoseViewPresenter { get; private set; }
}
