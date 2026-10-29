using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.TimeScale;
using _Hourglass.Scripts.Title.Core;
using _Hourglass.Scripts.UI.Prefab.Nested;
using _Hourglass.Scripts.Unility;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Title.UI
{
    public class TitleNestedUIController : MonoBehaviour
    {
        [SerializeField] private GameObject nestedFramePrefab;
        [SerializeField] private GameObject languageSelectionPrefab;
        [SerializeField] private GameObject volumeSelectionPrefab;
        [SerializeField] private GameObject resumeSelectionPrefab;
        private bool _isTransitioning;
        private GameObject _currentNestedFrame;
        private GameObject _currentNestedPanel;

        [SerializeField] private CanvasGroup inPauseCanvasGroup;

        void Start()
        {
            // マネージャーの状態（PauseStatus）を監視
            TitleModeManager.Instance.TitleNestedStatus
                .Subscribe(state =>
                {
                    OnNestedChanged(state);
                    if (state == TitleNestedState.None)
                    {
                        if (inPauseCanvasGroup != null)
                        {
                            inPauseCanvasGroup.interactable = true;
                            inPauseCanvasGroup.alpha = 1.0f;
                        }
                    }
                    else
                    {
                        if (inPauseCanvasGroup != null)
                        {
                            inPauseCanvasGroup.interactable = false;
                            inPauseCanvasGroup.alpha = 0.5f;
                        }
                    }
                })
                .AddTo(this);
        }

        // ネストが必要な時（例：言語選択ボタンが押された等）に呼ばれる
        public void OnNestedChanged(TitleNestedState state)
        {
            if (state == TitleNestedState.None)
            {
                if (_currentNestedFrame != null) Destroy(_currentNestedFrame);
                return;
            }

            // 枠がなければ作る
            if (_currentNestedFrame == null)
            {
                _currentNestedFrame = Instantiate(nestedFramePrefab, transform);
                // 枠のボタンイベントをマネージャーに繋ぐ
                var nestedFrameScript = _currentNestedFrame.GetComponent<NestedFrame>();
                BindNestedFrameEvents(nestedFrameScript);
            }

            // 状態に応じたパネルを生成
            GameObject targetPrefab = state switch
            {
                TitleNestedState.LanguageSelection => languageSelectionPrefab,
                TitleNestedState.VolumeSelection => volumeSelectionPrefab,
                TitleNestedState.ResumeSelection => resumeSelectionPrefab,
                _ => null
            };

            GameObject instance = SwitchPanel(targetPrefab);

            // 2. 実体がある場合のみ、その実体に対してイベントを登録する
            if (instance != null)
            {
                switch (state)
                {
                    case TitleNestedState.LanguageSelection:
                        BindLanguageEvents(instance.GetComponent<LanguageSelectionPanel>());
                        break;
                    case TitleNestedState.VolumeSelection:
                        BindVolumeEvents(instance.GetComponent<VolumeSelectionPanel>());
                        break;
                    case TitleNestedState.ResumeSelection:
                        BindResumeEvents(instance.GetComponent<ResumeSelectionPanel>());
                        break;
                }
            }
        }

        private GameObject SwitchPanel(GameObject prefab)
        {
            if (_currentNestedPanel != null) Destroy(_currentNestedPanel);
            if (prefab != null)
            {
                _currentNestedPanel = Instantiate(prefab, _currentNestedFrame.transform);
                return _currentNestedPanel; // 生成した実体を返す
            }

            return null;
        }

        private void BindNestedFrameEvents(NestedFrame frame)
        {
            frame.OnCloseNestedRequested.Subscribe(_ => TitleModeManager.Instance.CloseNested()).AddTo(frame);
            // ... 他のボタンも同様
        }
        
        private void BindLanguageEvents(LanguageSelectionPanel  language)
        {
            if(language == null) return;
            language.OnEnglishRequested.Subscribe(_ => LanguageManager.ChangeLanguageAsync(LanguageManager.English).Forget()).AddTo(language);
            language.OnJapaneseRequested.Subscribe(_ => LanguageManager.ChangeLanguageAsync(LanguageManager.Japanese).Forget()).AddTo(language);
        }
        
        private void BindVolumeEvents(VolumeSelectionPanel  volume)
        {
            if(volume == null) return;
        }
        
        private void BindResumeEvents(ResumeSelectionPanel resume)
        {
            if(resume == null) return;
            resume.OnResumeRequested.Subscribe(_ => StartGame(true)).AddTo(resume);
            resume.OnNewGameRequested.Subscribe(_ => StartGame(false)).AddTo(resume);
        }

        // 画面を閉じずに遷移する（閉じると「スタート」を押し直せて、二重に遷移してしまうため）
        private void StartGame(bool resume)
        {
            if (_isTransitioning) return;
            _isTransitioning = true;

            GameConfig.IsResumeRequested = resume;
            // 「はじめから」を選んだら、古いセーブは削除する
            if (!resume) GameConfig.ClearRun();
            SceneTransitionManager.Instance.TransitionToAsync(SceneName.GameScene, true, 3f, true, true).Forget();
        }

        private void ClosePauseMenu()
        {
            TitleModeManager.Instance.ClosePause();
            TitleModeManager.Instance.CloseNested();
        }
    }
}
