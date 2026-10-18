using _Hourglass.Scripts.Core.System.TimeScale;
using _Hourglass.Scripts.Title.Core;
using _Hourglass.Scripts.UI.Prefab.Pause;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Title.UI
{
    public class TitleUIController : MonoBehaviour
    {
        [SerializeField] private GameObject pauseFramePrefab;
        [SerializeField] private GameObject settingsPrefab;
        [SerializeField] private GameObject howToPrefab;
        
        [SerializeField] private CanvasGroup inTitleButtonsCanvasGroup;

        private GameObject _currentFrame;
        private GameObject _currentPanel;

        void Start()
        {
            // マネージャーの状態（PauseStatus）を監視
            // 1. 「ポーズボタン（CanvasGroup）を触れるかどうか」を判定する信号を作る
            // 条件：ゲーム中(Playing)であり、かつポーズメニューが開いていない(None)こと
            var titleReadyStream = TitleModeManager.Instance.TitleStatus
                .Select(title => title == TitleState.None)
                .DistinctUntilChanged();

            // 2. ボタンの見た目に反映
            titleReadyStream
                // ★演出中（IsAnimating == true）の時は、この先の処理をさせない
                .Where(_ => !TitleScreenManager.Instance.IsAnimating.Value) 
                .Subscribe(canInteract => {
                    if (inTitleButtonsCanvasGroup == null) return;
                    inTitleButtonsCanvasGroup.interactable = canInteract;
                    inTitleButtonsCanvasGroup.alpha = canInteract ? 1.0f : 0.5f;
                })
                .AddTo(this);

            // 3. パネルの生成・破棄（OnStateChanged）の管理
            // ゲーム中じゃない時（Resultなど）は無視するガードを入れる
            TitleModeManager.Instance.TitleStatus
                // 現在のゲーム進行が「開始演出中」か「プレイ中」の時だけ、ポーズ変更を許可する
                .Subscribe(isPaused =>
                {
                    // isPaused は bool値 (trueならポーズ中)
                    OnTitleChanged(isPaused);
                })
                .AddTo(this);
        }
        
        public void ToHowTo()    => TitleModeManager.Instance.SetTitleState(TitleState.HowTo);
        public void ToSettings()    => TitleModeManager.Instance.SetTitleState(TitleState.Settings);

        private void OnTitleChanged(TitleState state)
        {
            if (state == TitleState.None)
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
                TitleState.Settings => settingsPrefab,
                TitleState.HowTo => howToPrefab,
                _ => null
            };

            GameObject instance = SwitchPanel(targetPrefab);

            // 2. 実体がある場合のみ、その実体に対してイベントを登録する
            if (instance != null)
            {
                switch (state)
                {
                    case TitleState.Settings:
                        BindSettingsEvents(instance.GetComponent<SettingsPanel>());
                        break;
                    case TitleState.HowTo:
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
            frame.OnClosePauseRequested.Subscribe(_ => TitleModeManager.Instance.ClosePause()).AddTo(frame);
            // ... 他のボタンも同様
        }

        private void BindSettingsEvents(SettingsPanel settings)
        {
            settings.OnDisplayLayoutRequested.Subscribe(_ => TitleModeManager.Instance.ClosePause()).AddTo(settings);
            settings.OnVolumeRequested.Subscribe(_ => TitleModeManager.Instance.SetTitleNestedState(TitleNestedState.VolumeSelection)).AddTo(settings);
            settings.OnLanguageRequested.Subscribe(_ => TitleModeManager.Instance.SetTitleNestedState(TitleNestedState.LanguageSelection)).AddTo(settings);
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