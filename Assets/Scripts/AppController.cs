using UI;
using UnityEngine;

public class AppController : MonoBehaviour
{
    public SceneSwitcher sceneSwitcherInstance;
    public PopupReferenceController popupReferenceControllerInstance;
    private PopupManager _popupManagerInstance;
    public static AppController AppControllerInstance;

    private void Awake()
    {
        DontDestroyOnLoad(this);
        AppControllerInstance = this;
        
        _popupManagerInstance = new PopupManager();
    }

    private void Update()
    {
        if(Input.GetKey(KeyCode.Escape))
            _popupManagerInstance.ClearLastPopup();
    }
}
