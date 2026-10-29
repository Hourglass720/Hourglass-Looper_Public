using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.TimeScale;
using _Hourglass.Scripts.UI.Prefab.Nested;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    public class NestedUIController : MonoBehaviour
    {
        [SerializeField] private GameObject nestedFramePrefab;
        [SerializeField] private GameObject languageSelectionPrefab;
        [SerializeField] private GameObject volumeSelectionPrefab;
        [SerializeField] private GameObject retrySelectionPrefab;
        [SerializeField] private GameObject retireSelectionPrefab;
        [SerializeField] private GameObject tutorialSelectionPrefab;
        [SerializeField] private GameObject saveQuitSelectionPrefab;
        private GameObject _currentNestedFrame;
        private GameObject _currentNestedPanel;

        [SerializeField] private CanvasGroup inPauseCanvasGroup;

        void Start()
        {
            // マネージャーの状態（PauseStatus）を監視
            PauseManager.Instance.NestedStatus
                .Subscribe(state =>
                {
                    OnNestedChanged(state);
                    if (state == NestedState.None)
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
        public void OnNestedChanged(NestedState state)
        {
            if (state == NestedState.None)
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
                NestedState.LanguageSelection => languageSelectionPrefab,
                NestedState.VolumeSelection => volumeSelectionPrefab,
                NestedState.RetrySelection => retrySelectionPrefab,
                NestedState.RetireSelection => retireSelectionPrefab,
                NestedState.TutorialSelection => tutorialSelectionPrefab,
                NestedState.SaveQuitSelection => saveQuitSelectionPrefab,
                _ => null
            };

            GameObject instance = SwitchPanel(targetPrefab);

            // 2. 実体がある場合のみ、その実体に対してイベントを登録する
            if (instance != null)
            {
                switch (state)
                {
                    case NestedState.LanguageSelection:
                        BindLanguageEvents(instance.GetComponent<LanguageSelectionPanel>());
                        break;
                    case NestedState.VolumeSelection:
                        BindVolumeEvents(instance.GetComponent<VolumeSelectionPanel>());
                        break;
                    case NestedState.RetrySelection:
                        BindRetryEvents(instance.GetComponent<RetrySelectionPanel>());
                        break;
                    case NestedState.RetireSelection:
                        BindRetireEvents(instance.GetComponent<RetireSelectionPanel>());
                        break;
                    case NestedState.TutorialSelection:
                        BindTutorialEvents(instance.GetComponent<TutorialSelectionPanel>());
                        break;
                    case NestedState.SaveQuitSelection:
                        BindSaveQuitEvents(instance.GetComponent<SaveQuitSelectionPanel>());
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
            frame.OnCloseNestedRequested.Subscribe(_ => PauseManager.Instance.CloseNested()).AddTo(frame);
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
        
        private void BindRetryEvents(RetrySelectionPanel  retry)
        {
            if(retry == null) return;
            retry.OnYesRequested.Subscribe(_ =>
            {
                SceneTransitionManager.Instance.TransitionToAsync(SceneName.GameScene, true, 3.0f, true, true).Forget();
            }).AddTo(retry);
            retry.OnNoRequested.Subscribe(_ => PauseManager.Instance.CloseNested()).AddTo(retry);
        }
        
        private void BindRetireEvents(RetireSelectionPanel  retire)
        {
            if(retire == null) return;
            retire.OnResultRequested.Subscribe(_ =>
            {
                ClosePauseMenu();
                ResultManager.Instance.EnterResult();
            }).AddTo(retire);
            retire.OnTitleRequested.Subscribe(_ =>
            {
                SceneTransitionManager.Instance.TransitionToAsync(SceneName.TitleScene, true, 3.0f, true, true).Forget();
            }).AddTo(retire);
        }
        
        private void BindTutorialEvents(TutorialSelectionPanel  tutorial)
        {
            if(tutorial == null) return;
        }

        private void BindSaveQuitEvents(SaveQuitSelectionPanel saveQuit)
        {
            if(saveQuit == null) return;
            saveQuit.OnYesRequested.Subscribe(_ =>
            {
                // 準備中などでセーブできなかった場合は、タイトルへ戻らず確認画面を閉じる
                if (!RunSaveBuilder.TrySaveCurrentRun())
                {
                    PauseManager.Instance.CloseNested();
                    return;
                }
                SceneTransitionManager.Instance.TransitionToAsync(SceneName.TitleScene, true, 3.0f, true, true).Forget();
            }).AddTo(saveQuit);
            saveQuit.OnNoRequested.Subscribe(_ => PauseManager.Instance.CloseNested()).AddTo(saveQuit);
        }

        private void ClosePauseMenu()
        {
            PauseManager.Instance.ClosePause();
            PauseManager.Instance.CloseNested();
        }
    }
}
