using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Pause
{
    public class SettingsPanel : MonoBehaviour
    {
        [SerializeField] private Button displayLayoutButton;
        [SerializeField] private Button volumeButton;
        [SerializeField] private Button languageButton;
        [SerializeField] private Button screenResolutionButton;
        [SerializeField] private Button visualEffectsButton;
        [SerializeField] private Button healthPreviewButton;

        public IObservable<Unit> OnDisplayLayoutRequested => displayLayoutButton != null 
            ? displayLayoutButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnVolumeRequested => volumeButton != null 
            ? volumeButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnLanguageRequested => languageButton != null 
            ? languageButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnScreenResolutionRequested => screenResolutionButton != null 
            ? screenResolutionButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnVisualEffectsRequested => visualEffectsButton != null 
            ? visualEffectsButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnHealthPreviewRequested => healthPreviewButton != null 
            ? healthPreviewButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();
    }
}
