using _Hourglass.Scripts.Core.Interface;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.TimeScale
{
    public enum PauseState
    {
        None,       // ポーズしていない（IsNotPausing）
        Home,       // ホーム画面
        Settings,   // 設定画面
        HowTo       // 説明画面
    }
    public enum NestedState
    {
        None,
        LanguageSelection,
        VolumeSelection,
        TutorialSelection,
        RetrySelection,
        RetireSelection,
    }
    public class PauseManager : MonoBehaviour
    {
        public static PauseManager Instance { get; private set; }

        // 状態だけを管理（UIの実体は知らない）
        private readonly ReactiveProperty<PauseState> _pauseStatus = new ReactiveProperty<PauseState>(PauseState.None);
        private readonly ReactiveProperty<NestedState> _nestedStatus = new ReactiveProperty<NestedState>(NestedState.None);
        private readonly ReactiveProperty<bool> _isPausing = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool> _isNesting = new ReactiveProperty<bool>(false);
        public IReadOnlyReactiveProperty<PauseState> PauseStatus => _pauseStatus;
        public IReadOnlyReactiveProperty<NestedState> NestedStatus => _nestedStatus;
        public IReadOnlyReactiveProperty<bool> IsPausing => _isPausing;
        public IReadOnlyReactiveProperty<bool> IsNesting => _isNesting;

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
            _pauseStatus.Subscribe(value =>
            {
                if (value == PauseState.None)
                {
                    _isPausing.Value = false;
                }
                else
                {
                    _isPausing.Value = true;
                }
            }).AddTo(this);

            _nestedStatus.Subscribe(value =>
            {
                if (value == NestedState.None)
                {
                    _isNesting.Value = false;
                }
                else
                {
                    _isNesting.Value = true;
                }
            }).AddTo(this);
        }

        // 外部（ボタン等）からは「状態を変えて」と頼むだけ
        public void SetPauseState(PauseState newState)
        {
            _pauseStatus.Value = newState;
            // ロジックとしての仕事（時間停止）のみ実行
            Time.timeScale = (newState == PauseState.None) ? 1.0f : 0.0f;
        }
        
        public void SetNestedState(NestedState newState)
        {
            _nestedStatus.Value = newState;
            // ロジックとしての仕事（時間停止）のみ実行
            //Time.timeScale = (newState == PauseState.None) ? 1.0f : 0.0f;
        }

        public void ClosePause() => SetPauseState(PauseState.None);

        public void CloseNested() => SetNestedState(NestedState.None);
    }
}