using System;
using _Hourglass.Scripts.Core.System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Pause
{
    public class PauseFrame : MonoBehaviour
    {
        [SerializeField] private CanvasGroup buttonGroup;
        [SerializeField] private Button howToButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button homeButton;
        [SerializeField] private Button closePauseButton;

        void Start()
        {
            SceneTransitionManager.Instance.OnSceneTransitionCompleted.Where(state => state == SceneName.TitleScene).Subscribe(_ =>
            {
                buttonGroup.gameObject.SetActive(false);
            }).AddTo(this);
        }
        
        public IObservable<Unit> OnHowToRequested => howToButton.OnClickAsObservable();
        public IObservable<Unit> OnSettingsRequested => settingsButton.OnClickAsObservable();
        public IObservable<Unit> OnHomeRequested => homeButton.OnClickAsObservable();
        // 閉じるボタンのイベント通知
        public IObservable<Unit> OnClosePauseRequested => closePauseButton.OnClickAsObservable();
    }
}
