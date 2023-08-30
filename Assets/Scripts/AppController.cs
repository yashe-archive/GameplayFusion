using System;
using UnityEngine;
using UnityEngine.Serialization;

public class AppController : MonoBehaviour
{
    public SceneSwitcher sceneSwitcherInstance;
    public PopupReferenceController popupReferenceControllerInstance;
    public PopupManager PopupManagerInstance;
    public static AppController AppControllerInstance;

    private void Awake()
    {
        DontDestroyOnLoad(this);
        AppControllerInstance = this;
        
        PopupManagerInstance = new PopupManager();
        
    }

    private void Update()
    {
        if(Input.GetKey(KeyCode.Escape))
            PopupManagerInstance.ClearLastPopup();
    }
}
