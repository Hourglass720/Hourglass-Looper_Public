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
        private readonly ReactiveProperty<bool> _isPreparingEvent = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<EventState> _eventStatus = new ReactiveProperty<EventState>(EventState.Playing);
        private readonly ReactiveProperty<bool> _isEventPaused  = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool>  _isBounusCoinAnimationFinished = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool>  _isHourglassAnimationFinished = new ReactiveProperty<bool>(false);
        
        public IObservable<Unit> OnGamePreparingObservable => _onGamePreparing;
        public IObservable<Unit> OnGameEventObservable => _onGameEvent;
        public IReadOnlyReactiveProperty<bool> IsEvenModeProperty => _isEvenMode;
        public IObservable<Unit> OnGameSetUpObservable => _onGameSetUp;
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
            // hpManager.HpCountProperty.Where(value => value <= 0).Subscribe(value =>
            // {
            //     _onGameEvent.OnNext(Unit.Default);
            // })
            // .AddTo(this);
            
            // OnGameEventObservable.Subscribe(_ =>
            //     {
            //     })
            //     .AddTo(this);
            
            
            gameFlowManager.CurrentState.Where(value => value == GameFlowManager.GameState.Playing).Subscribe(_ =>
            {
                Debug.Log("GameFlowManager.GameState.Playing");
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
            
            // lapManager.LapCountProperty.Subscribe(value =>
            // {
            //     _lapCount = lapManager.LapCountProperty.Value;
            //     if (_lapCount % 2 == 0)
            //     {
            //         _isEvenMode.Value = true;
            //     }
            //     else
            //     {
            //         _isEvenMode.Value = false;
            //     }
            //     //Debug.Log(value);
            // })
            //     .AddTo(this);
        }
        
        // void Start()
        // {
        //     Setup();
        // }
            
        // public void Setup()
        // {
        //     // 複数の信号を一つにまとめる（マージ）
        //     Observable.Merge(
        //             hpManager.OnRestartObservable,   // HPリセット時
        //             // timerManager.OnTimeUpObservable, // タイムアップ時
        //             // goalManager.OnGoalObservable     // ゴール時
        //         )
        //         .Subscribe(async _ =>
        //         {
        //             await ExecuteSequence();
        //         })
        //         .AddTo(this);
        // }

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

        // public void TryChangeIsBonusCoinAnimationFinished(bool shouldActive = true)
        // {
        //     _isBounusCoinAnimationFinished.Value = shouldActive;
        // }
        //
        // public void TryChangeIsHourglassAnimationFinished(bool shouldActive = true)
        // {
        //     _isHourglassAnimationFinished.Value = shouldActive;
        // }
        //
        // private IEnumerator WaitAndResetRoutine()
        // {
        //     _isBounusCoinAnimationFinished.Value = false;
        //     _isHourglassAnimationFinished.Value = false;
        //     
        //     yield return new WaitForSeconds(1.0f);
        //     // フラグが true になるまで、このメソッドの中で待機
        //     yield return new WaitUntil(() => _isBounusCoinAnimationFinished.Value && _isHourglassAnimationFinished.Value);
        //         
        //     _isPreparingEvent.Value = false;
        //     // 処理が終わったら「再開」を通知する（ここはUniRxが便利）
        //     _onGameEvent.OnNext(Unit.Default);
        // }
    }
}
