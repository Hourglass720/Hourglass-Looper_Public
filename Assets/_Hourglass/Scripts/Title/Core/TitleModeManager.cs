using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Title.Core
{
    public enum TitleState
    {
        None,       // ポーズしていない（IsNotPausing）
        //Home,       // ホーム画面
        Settings,   // 設定画面
        HowTo       // 説明画面
    }
    public enum TitleNestedState
    {
        None,
        LanguageSelection,
        VolumeSelection,
        TutorialSelection,
        RetrySelection,
        RetireSelection,
    }
    public class TitleModeManager : MonoBehaviour
    {
        public static TitleModeManager Instance { get; private set; }

        // 状態だけを管理（UIの実体は知らない）
        private readonly ReactiveProperty<TitleState> _titleStatus = new ReactiveProperty<TitleState>(TitleState.None);
        private readonly ReactiveProperty<TitleNestedState> _titleNestedStatus = new ReactiveProperty<TitleNestedState>(TitleNestedState.None);
        private readonly ReactiveProperty<bool> _isPausing = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool> _isNesting = new ReactiveProperty<bool>(false);
        public IReadOnlyReactiveProperty<TitleState> TitleStatus => _titleStatus;
        public IReadOnlyReactiveProperty<TitleNestedState> TitleNestedStatus => _titleNestedStatus;
        public IReadOnlyReactiveProperty<bool> IsPausing => _isPausing;
        public IReadOnlyReactiveProperty<bool> IsNesting => _isNesting;

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
            _titleStatus.Subscribe(value =>
            {
                if (value == TitleState.None)
                {
                    _isPausing.Value = false;
                }
                else
                {
                    _isPausing.Value = true;
                }
            }).AddTo(this);

            _titleNestedStatus.Subscribe(value =>
            {
                if (value == TitleNestedState.None)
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
        public void SetTitleState(TitleState newState)
        {
            _titleStatus.Value = newState;
            // ロジックとしての仕事（時間停止）のみ実行
            Time.timeScale = (newState == TitleState.None) ? 1.0f : 0.0f;
        }
        
        public void SetTitleNestedState(TitleNestedState newState)
        {
            _titleNestedStatus.Value = newState;
            // ロジックとしての仕事（時間停止）のみ実行
            //Time.timeScale = (newState == PauseState.None) ? 1.0f : 0.0f;
        }

        public void ClosePause() => SetTitleState(TitleState.None);

        public void CloseNested() => SetTitleNestedState(TitleNestedState.None);
    }
}
