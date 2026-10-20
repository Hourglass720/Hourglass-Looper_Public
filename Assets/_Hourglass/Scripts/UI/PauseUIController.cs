using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.TimeScale;
using _Hourglass.Scripts.UI.Prefab.Pause;
using _Hourglass.Scripts.Unility;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    public class PauseUIController : MonoBehaviour
    {
        [SerializeField] private GameObject pauseFramePrefab;
        [SerializeField] private GameObject homePrefab;
        [SerializeField] private GameObject settingsPrefab;
        [SerializeField] private GameObject howToPrefab;
        
        [SerializeField] private CanvasGroup inMenuButtonsCanvasGroup;

        private GameObject _currentFrame;
        private GameObject _currentPanel;

        void Start()
        {
            // マネージャーの状態（PauseStatus）を監視
            // 1. 「ポーズボタン（CanvasGroup）を触れるかどうか」を判定する信号を作る
            // 条件：ゲーム中(Playing)であり、かつポーズメニューが開いていない(None)こと
            var canInteractStream = Observable.CombineLatest(
                GameFlowManager.Instance.CurrentState,
                PauseManager.Instance.PauseStatus,
                (flow, pause) => flow is GameFlowManager.GameState.StartUp or GameFlowManager.GameState.Playing && pause == PauseState.None
            ).DistinctUntilChanged();

            // 2. ボタンの見た目に反映（ここを1回書くだけでOK！）
            canInteractStream
                .Subscribe(canInteract => {
                    if (inMenuButtonsCanvasGroup == null) return;
                    inMenuButtonsCanvasGroup.interactable = canInteract;
                    inMenuButtonsCanvasGroup.alpha = canInteract ? 1.0f : 0.5f;
                })
                .AddTo(this);

            // 3. パネルの生成・破棄（OnStateChanged）の管理
            // ゲーム中じゃない時（Resultなど）は無視するガードを入れる
            PauseManager.Instance.PauseStatus
                // 現在のゲーム進行が「開始演出中」か「プレイ中」の時だけ、ポーズ変更を許可する
                .Where(_ => GameFlowManager.Instance.CurrentState.Value == GameFlowManager.GameState.StartUp || 
                            GameFlowManager.Instance.CurrentState.Value == GameFlowManager.GameState.Playing)
                .Subscribe(isPaused => 
                {
                    // isPaused は bool値 (trueならポーズ中)
                    OnStateChanged(isPaused);
                })
                .AddTo(this);
        }
        
        public void ToHowTo()    => PauseManager.Instance.SetPauseState(PauseState.HowTo);
        public void ToSettings()    => PauseManager.Instance.SetPauseState(PauseState.Settings);
        public void ToHome()    => PauseManager.Instance.SetPauseState(PauseState.Home);

        private void OnStateChanged(PauseState state)
        {
            if (state == PauseState.None)
            {
                if (_currentFrame != null) Destroy(_currentFrame);
                return;
            }

            // 枠がなければ作る
            if (_currentFrame == null)
            {
                _currentFrame = Instantiate(pauseFramePrefab, transform);
                // 枠のボタンイベントをマネージャーに繋ぐ
                var frameScript = _currentFrame.GetComponent<PauseFrame>();
                BindFrameEvents(frameScript);
            }

            // 状態に応じたパネルを生成
            GameObject targetPrefab = state switch
            {
                PauseState.Home => homePrefab,
                PauseState.Settings => settingsPrefab,
                PauseState.HowTo => howToPrefab,
                _ => null
            };

            GameObject instance = SwitchPanel(targetPrefab);

            // 2. 実体がある場合のみ、その実体に対してイベントを登録する
            if (instance != null)
            {
                switch (state)
                {
                    case PauseState.Home:
                        BindHomeEvents(instance.GetComponent<HomePanel>());
                        break;
                    case PauseState.Settings:
                        BindSettingsEvents(instance.GetComponent<SettingsPanel>());
                        break;
                    case PauseState.HowTo:
                        BindHowToEvents(instance.GetComponent<HowToPanel>());
                        break;
                }
            }
        }

        private GameObject SwitchPanel(GameObject prefab)
        {
            if (_currentPanel != null) Destroy(_currentPanel);
            if (prefab != null)
            {
                _currentPanel = Instantiate(prefab, _currentFrame.transform);
                return _currentPanel; // 生成した実体を返す
            }
            return null;
        }

        private void BindFrameEvents(PauseFrame frame)
        {
            // UIがボタン入力を受けて、コアに「状態変更」を依頼する形
            frame.OnHowToRequested.Subscribe(_ => ToHowTo()).AddTo(frame);
            frame.OnSettingsRequested.Subscribe(_ => ToSettings()).AddTo(frame);
            frame.OnHomeRequested.Subscribe(_ => ToHome()).AddTo(frame);
            
            frame.OnClosePauseRequested.Subscribe(_ => PauseManager.Instance.ClosePause()).AddTo(frame);
            // ... 他のボタンも同様
        }

        private void BindHomeEvents(HomePanel home)
        {
            home.OnReturnRequested.Subscribe(_ => PauseManager.Instance.ClosePause()).AddTo(home);
            home.OnRetryRequested.Subscribe(_ => PauseManager.Instance.SetNestedState(NestedState.RetrySelection)).AddTo(home);
            home.OnQuitRequested.Subscribe( _ => PauseManager.Instance.SetNestedState(NestedState.RetireSelection)).AddTo(home);
            home.OnTutorialRequested.Subscribe(_ => PauseManager.Instance.SetNestedState(NestedState.TutorialSelection)).AddTo(home);

            // 「セーブして終了」だけを、状態に合わせて押せる/押せないにする（ポーズボタン自体は触らない）
            Observable.CombineLatest(
                    GameFlowManager.Instance.CurrentState,
                    EventManager.Instance.EventStatus,
                    EventManager.Instance.IsPreparingEvent,
                    (_, __, ___) => RunSaveBuilder.CanSave())
                .Subscribe(canSave => home.SetSaveQuitInteractable(canSave))
                .AddTo(home);
            home.OnSaveQuitRequested.Subscribe(_ => SaveAndQuit()).AddTo(home);
        }

        private void SaveAndQuit()
        {
            // ボタン側でも見ているが、押せてしまった場合の保険
            if (!RunSaveBuilder.CanSave()) return;

            var data = RunSaveBuilder.Build();
            GameConfig.SaveRun(data);
            Debug.Log($"セーブしました: {JsonUtility.ToJson(data)}");

            SceneTransitionManager.Instance.TransitionToAsync(SceneName.TitleScene, true, 3.0f, true, true).Forget();
        }
        
        private void BindSettingsEvents(SettingsPanel settings)
        {
            settings.OnDisplayLayoutRequested.Subscribe(_ => PauseManager.Instance.ClosePause()).AddTo(settings);
            settings.OnVolumeRequested.Subscribe(_ => PauseManager.Instance.SetNestedState(NestedState.VolumeSelection)).AddTo(settings);
            settings.OnLanguageRequested.Subscribe(_ => PauseManager.Instance.SetNestedState(NestedState.LanguageSelection)).AddTo(settings);
            settings.OnScreenResolutionRequested.Subscribe().AddTo(settings);
            settings.OnVisualEffectsRequested.Subscribe().AddTo(settings);
            settings.OnHealthPreviewRequested.Subscribe().AddTo(settings);
        }

        private void BindHowToEvents(HowToPanel howTo)
        {
            howTo.BackButtonRequested.Subscribe(_ => howTo.TryChangeResultPageCount(-1)).AddTo(howTo);
            howTo.NextButtonRequested.Subscribe(_ => howTo.TryChangeResultPageCount(+1)).AddTo(howTo);
        }
    }
}
