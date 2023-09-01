using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class OptionsMenuViewPresenter : PopupBase
    {
        public Action<float> OnSoundSliderValueChanged;
        public Action<float> OnMusicSliderValueChanged;
    
        [SerializeField] private Slider soundSlider;
        [SerializeField] private Slider musicSlider;

        public override void OnShow()
        {
            base.OnShow();
        
            if (soundSlider != null)
            {
                soundSlider.onValueChanged.RemoveAllListeners();
                soundSlider.onValueChanged.AddListener(value =>
                {
                    OnSoundSliderValueChanged?.Invoke(value);
                });
            }
        
            if (musicSlider != null)
            {
                musicSlider.onValueChanged.RemoveAllListeners();
                musicSlider.onValueChanged.AddListener(value =>
                {
                    OnMusicSliderValueChanged?.Invoke(value);
                });
            }
        }

        public override void OnHide()
        {
            if (soundSlider != null)
            {
                soundSlider.onValueChanged.RemoveAllListeners();
            }

            if (musicSlider != null)
            {
                musicSlider.onValueChanged.RemoveAllListeners();
            }
        
            base.OnHide();
        }
    }
}
