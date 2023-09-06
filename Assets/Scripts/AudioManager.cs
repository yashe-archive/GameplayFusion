using UI;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource soundSource;
    [SerializeField] private AudioSource musicSource;

    private PopupReferenceController _popupReferenceController;
    
    private void Start()
    {
        _popupReferenceController = AppController.AppControllerInstance.popupReferenceControllerInstance;
        Unsubscribe();
        Subscribe();
    }

    private void Subscribe()
    {
        _popupReferenceController.SettingsMenuViewPresenter.MusicToggleClickedHandler += OnMusicToggleState;
        _popupReferenceController.SettingsMenuViewPresenter.SoundToggleClickedHandler += OnSoundToggleState;
        
        _popupReferenceController.OptionsMenuViewPresenter.OnSoundSliderValueChanged += OnSoundValueChanged;
        _popupReferenceController.OptionsMenuViewPresenter.OnMusicSliderValueChanged += OnMusicValueChanged;
    }

    private void Unsubscribe()
    {
        _popupReferenceController.SettingsMenuViewPresenter.MusicToggleClickedHandler -= OnMusicToggleState; 
        _popupReferenceController.SettingsMenuViewPresenter.SoundToggleClickedHandler -= OnSoundToggleState;
        
        _popupReferenceController.OptionsMenuViewPresenter.OnSoundSliderValueChanged -= OnSoundValueChanged;
        _popupReferenceController.OptionsMenuViewPresenter.OnMusicSliderValueChanged -= OnMusicValueChanged;
    }

    private void OnMusicValueChanged(float value)
    {
        if (musicSource == null)
            return;
        
        Debug.LogError($"Music Value {value}");
        musicSource.volume = value;
    }

    private void OnSoundValueChanged(float value)
    {
        if (soundSource == null)
            return;

        Debug.LogError($"Sound Value {value}");
        soundSource.volume = value;
    }

    private void OnMusicToggleState()
    {
        if (musicSource == null)
            return;
        
        Debug.LogError("Music Toggle");
        
        if (musicSource.isPlaying) 
        {
            musicSource.Stop();
            return;
        }
        musicSource.Play();
    }

    private void OnSoundToggleState()
    {
        if (soundSource == null) 
            return;
        
        Debug.LogError("Sound Toggle");
        
        if (soundSource.isPlaying)
        {
            soundSource.Stop();
            return;
        }
        soundSource.Play();
    }
}
