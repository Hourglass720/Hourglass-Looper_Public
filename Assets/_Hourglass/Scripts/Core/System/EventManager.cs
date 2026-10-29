using System;
using System.Collections;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Core.System.HP;
using _Hourglass.Scripts.UI;
using _Hourglass.Scripts.Unility;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
   public enum EventState
    {
        Playing,
        Bonusing,
        Damaging,
    }
    public class EventManager : MonoBehaviour
    {
        public static EventManager Instance { get; private set; }
        
        private readonly Subject<Unit> _onGamePreparing = new Subject<Unit>();
        private readonly ReactiveProperty<bool> _isEvenMode = new ReactiveProperty<bool>(true);
        private readonly Subject<Unit> _onGameEvent = new Subject<Unit>();
        private readonly Subject<Unit> _onGameSetUp = new Subject<Unit>();
        private readonly Subject<Unit> _onResumed = new Subject<Unit>();
        private readonly ReactiveProperty<bool> _isPreparingEvent = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<EventState> _eventStatus = new ReactiveProperty<EventState>(EventState.Playing);
        private readonly ReactiveProperty<bool> _isEventPaused  = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool>  _isBounusCoinAnimationFinished = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool>  _isHourglassAnimationFinished = new ReactiveProperty<bool>(false);
        
        public IObservable<Unit> OnGamePreparingObservable => _onGamePreparing;
        public IObservable<Unit> OnGameEventObservable => _onGameEvent;
        public IReadOnlyReactiveProperty<bool> IsEvenModeProperty => _isEvenMode;
        public IObservable<Unit> OnGameSetUpObservable => _onGameSetUp;
        // セーブからの復元が終わった（SetUp を経由しない再開で、見た目を整えるために使う）
        public IObservable<Unit> OnResumedObservable => _onResumed;
        public IReadOnlyReactiveProperty<bool> IsPreparingEvent => _isPreparingEvent;
        public IReadOnlyReactiveProperty<EventState> EventStatus => _eventStatus;
        public IReadOnlyReactiveProperty<bool> IsEventPaused => _isEventPaused;
        public IReadOnlyReactiveProperty<bool> IsBounusCoinAnimationFinished  => _isBounusCoinAnimationFinished;
        public IReadOnlyReactiveProperty<bool> IsHourglassAnimationFinished  => _isHourglassAnimationFinished;

        [SerializeField] private GameFlowManager gameFlowManager;
        [SerializeField] private HpManager hpManager;
        [SerializeField] private HealthManager healthManager;
        [SerializeField] private LapManager lapManager;
        [SerializeField] private FlagManager flagManager;        
        [SerializeField] private ItemStatusManager itemStatusManager;
        [SerializeField] private UIScoreBonusDisplay uiScoreBonusDisplay;
        [SerializeField] private SandClock sandClock;

        private int _penaltyHealthDamage = 400;
        public int PenaltyHealthDamage => _penaltyHealthDamage;
        private int _penaltyDamageOnAllFlagsCaptured = 0;
        public int PenaltyDamageOnAllFlagsCaptured => _penaltyDamageOnAllFlagsCaptured;
        private int _lapCount;
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        private void Awake()
        {
            // 既に他にInstanceが存在していないか確認する
            if (Instance == null)
            {
                Instance = this;
                // シーンを切り替えても消したくない場合は以下の1行を追加
                // DontDestroyOnLoad(gameObject);
            }
            else
            {
                // 2つ目が存在してしまったら、自分を消して重複を防ぐ
                Destroy(gameObject);
            }
        }

        void Start()
        {
            // 「つづきから」のときは、開始演出（3,2,1）の前に盤面と数値を復元しておく
            gameFlowManager.CurrentState.Where(value => value == GameFlowManager.GameState.StartUp)
                .Subscribe(_ => PrepareResumeFromSave())
                .AddTo(this);

            gameFlowManager.CurrentState.Where(value => value == GameFlowManager.GameState.Playing).Subscribe(_ =>
            {
                Debug.Log("GameFlowManager.GameState.Playing");
                // 復元済みなら、通常の開始（盤面の予約と生成、HPの満タン化）は行わず、HPの減少だけ再開する
                if (_resumeData != null)
                {
                    FinishResume();
                    return;
                }
                _onGameSetUp.OnNext(Unit.Default);
                _onGameEvent.OnNext(Unit.Default);
            })
            .AddTo(this);

            // 1. ゲーム準備（ラップ更新など）のストリーム
            _onGamePreparing
                .Where(_ => GameFlowManager.Instance.CurrentState.Value == GameFlowManager.GameState.Playing) // ★Playing中のみ通過
                .Do(_ => lapManager.AddLapCount()) 
                .Select(_ => lapManager.LapCountProperty.Value) 
                .Select(lap => lap % 2 == 0) 
                .Do(isEven => _isEvenMode.Value = isEven)
                .Subscribe(_ =>
                {
                    _onGameSetUp.OnNext(Unit.Default);
                }).AddTo(this);

            // 2. イベント開始のストリーム
            _onGameEvent
                .Where(_ => GameFlowManager.Instance.CurrentState.Value == GameFlowManager.GameState.Playing) // ★Playing中のみ通過
                .Subscribe(_ =>
                {
                    _eventStatus.Value = EventState.Playing;
                })
                .AddTo(this);

            // 3. イベントステータス変更のストリーム
            _eventStatus
                .Where(_ => GameFlowManager.Instance.CurrentState.Value == GameFlowManager.GameState.Playing) // ★Playing中のみ通過
                .Subscribe(value =>
                {
                    if (value == EventState.Playing)
                    {
                        _isEventPaused.Value = false;
                    }
                    else
                    {
                        _isEventPaused.Value = true;
                    }
                })
                .AddTo(this);
        }

        // 再開で復元したセーブ。Playing になって HP の減少を再開するまで持っておく
        private SaveData _resumeData;

        // 3,2,1 の前に、盤面と数値を復元する。HP の減少は Playing まで始めない
        // 「つづきから」のときは、ロード画面を明ける前に SceneTransitionManager から呼ばれる
        // （StartUp でも呼ばれるが、再開フラグは使い切っているので 2 回目は何もしない）
        public void PrepareResumeFromSave()
        {
            if (!GameConfig.IsResumeRequested) return;
            GameConfig.IsResumeRequested = false;

            var data = GameConfig.LoadRun();
            if (data == null) return;

            // 偶数奇数は準備ストリームの中で Lap から決まる値。再開では通らないので自分で入れる
            _isEvenMode.Value = data.lap % 2 == 0;
            RunSaveRestorer.Apply(data);

            // 3,2,1 の間に敵が動いたり、当たり判定が働いたりしないよう止めておく
            _isEventPaused.Value = true;
            _resumeData = data;

            // 通常は SetUp で整える見た目（イベントボタンの色など）を、再開用に整えてもらう
            _onResumed.OnNext(Unit.Default);
        }

        // Playing になった瞬間。HP を保存した値から減らし始め、敵などを動かす
        private void FinishResume()
        {
            RunSaveRestorer.ImportCounters(_resumeData);
            HpManager.Instance.DecreaseHpMethod();
            _isEventPaused.Value = false;
            _resumeData = null;

            // 遊び始められた時点でセーブを消す（演出中に閉じた場合はセーブを残す）
            GameConfig.ClearRun();
        }

        // Update is called once per frame
        void Update()
        {

        }
        
        private bool _isProcessing = false;
        public void OnButtonPressed()
        {
            _eventStatus.Value = EventState.Bonusing;
            itemStatusManager.AddCoinToBonusScore();
            ReadyNextEvent();
        }
        
        public void OnHpDepleted()
        {
            itemStatusManager.DiscardCoin();
            _eventStatus.Value = EventState.Damaging;
            if (flagManager.FlagItemStockProperty.Value != flagManager.FlagMax)
            {
                // ハードモードは、時間に間に合わなかったらその場でゲームオーバー（ResultManager がハート0を検知する）
                if (GameDifficulty.Settings.instantDeathOnTimeout)
                {
                    int remainingHealth = Mathf.CeilToInt(healthManager.HealthCountProperty.Value);
                    healthManager.TryChangeHealthCount(-healthManager.HealthMax);
                    PlayerDamageCount.Instance.AddHourglassDamageCount(remainingHealth);
                    AudioManager.Instance.PlayDamageHealthSe();
                    return;
                }
                healthManager.TryChangeHealthCount(-_penaltyHealthDamage);
                PlayerDamageCount.Instance.AddHourglassDamageCount(_penaltyHealthDamage);
                AudioManager.Instance.PlayDamageHealthSe();
            }
            else
            {
                // ReSharper disable once PossibleLossOfFraction
                healthManager.TryChangeHealthCount(-_penaltyDamageOnAllFlagsCaptured);
                PlayerDamageCount.Instance.AddHourglassDamageCount(_penaltyDamageOnAllFlagsCaptured);
            }
            ReadyNextEvent();
        }
        
        // --- これがGameplay層から叩く「API」 ---
        public void ReadyNextEvent()
        {
            
            // 外部（HPやタイマー）からこのメソッドが呼ばれる
            PrepareEventRoutine().Forget();
        }

        private async UniTask PrepareEventRoutine()
        {
            if (_isProcessing) return; 
            _isProcessing = true;

            try {
                _isPreparingEvent.Value = true;
                _onGamePreparing.OnNext(Unit.Default);

                // --- ここで演出の「開始」は指示せず、ただ「終了」を待つ ---
                // どこか別の場所（UIのSubscribe等）で演出が始まった後、
                // 両方のフラグが「false」になる瞬間までここで待機し続けます。
                await UniTask.WhenAll(
                    sandClock.IsAnimating.WaitUntilFalseAsync(this.GetCancellationTokenOnDestroy()),
                    uiScoreBonusDisplay.IsAnimating.WaitUntilFalseAsync(this.GetCancellationTokenOnDestroy())
                );

                _isPreparingEvent.Value = false;
                _onGameEvent.OnNext(Unit.Default);
            }
            finally {
                _isProcessing = false;
            }
        }
    }
}
