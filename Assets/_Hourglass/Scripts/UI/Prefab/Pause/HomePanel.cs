using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Pause
{
    public class HomePanel : MonoBehaviour
    {
        [SerializeField] private Button returnButton;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private Button tutorialButton;

        public IObservable<Unit> OnReturnRequested => returnButton != null 
            ? returnButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnRetryRequested => retryButton != null 
            ? retryButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnQuitRequested => quitButton != null 
            ? quitButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnTutorialRequested => tutorialButton != null 
            ? tutorialButton.OnClickAsObservable() 
            : Observable.Empty<Unit>();
    }
}