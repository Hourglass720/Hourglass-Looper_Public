using System;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public class ItemStatusManager : MonoBehaviour
    {
        // [SerializeField] private int flagMax = 3;
        // public int FlagMax => flagMax;
        //Subjects
        //private readonly ReactiveProperty<int> _flagItemStock = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _coinItemStock = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _removeObjectItemStock = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _timeBonusItemEvent = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _healthItemEvent = new ReactiveProperty<int>(0);
        // private readonly ReactiveProperty<bool> _isJumpItemActive = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool> _isSpeedUpItemActive = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool> _isPowerUpItemActive = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool> _isScoreBonusActive = new ReactiveProperty<bool>(false);
        private readonly ReactiveProperty<bool> _hasBombItem = new ReactiveProperty<bool>(false);
        
        //private readonly SerialDisposable _jumpTimerDisposable = new SerialDisposable();
        private readonly SerialDisposable _speedTimerDisposable = new SerialDisposable();
        private readonly SerialDisposable _powerTimerDisposable = new SerialDisposable();
        private readonly SerialDisposable _scoreBonusTimerDisposable = new SerialDisposable();
        
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        //public IReadOnlyReactiveProperty<int> FlagItemStockProperty => _flagItemStock;
        public IReadOnlyReactiveProperty<int> CoinItemStockProperty => _coinItemStock;
        public IReadOnlyReactiveProperty<int> RemoveObjectItemStockProperty => _removeObjectItemStock;
        public IReadOnlyReactiveProperty<int> TimeBonusItemEventProperty => _timeBonusItemEvent;
        public IReadOnlyReactiveProperty<int> HealthItemEventProperty => _healthItemEvent;
        // public IReadOnlyReactiveProperty<bool> IsJumpItemActiveProperty => _isJumpItemActive;
        public IReadOnlyReactiveProperty<bool> IsSpeedUpItemActiveProperty => _isSpeedUpItemActive;
        public IReadOnlyReactiveProperty<bool> IsPowerUpItemActiveProperty => _isPowerUpItemActive;
        public IReadOnlyReactiveProperty<bool> IsScoreBonusActiveProperty => _isScoreBonusActive;
        public IReadOnlyReactiveProperty<bool> HasBombItemProperty => _hasBombItem;
        
        //[SerializeField] private EventManager eventManager;
        [SerializeField] ScoreBonusManager scoreBonusManager;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            EventManager.Instance.OnGameSetUpObservable.Subscribe(_ =>
            {
                StopPowerUpTimer();
                StopSpeedUpTimer();
                StopScoreBonusTimer();
            })
                .AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        // public bool TryChangeFlagItemStock(int amount = 1)
        // {
        //     // 1. まずは計算後の値を仮で作る
        //     int nextHealth = _flagItemStock.Value + amount;
        //
        //     // 2. 値が範囲内に収まるように「補正」する
        //     // 0 から healthMax の間に収める
        //     int clampedHealth = Mathf.Clamp(nextHealth, 0, flagMax);
        //
        //     // 3. もし現在の値と全く変わらない（既に満タンで回復、既に0でダメージなど）なら
        //     // 処理失敗として返すこともできる
        //     if (Mathf.Approximately(_flagItemStock.Value, clampedHealth))
        //     {
        //         return false;
        //     }
        //
        //     // 4. 反映させる
        //     _flagItemStock.Value = clampedHealth;
        //     return true;
        // }
        
        public void TryChangeCoinItemStock(int amount)
        {
            // 1. 補正（2倍など）をかけた後の変動値を計算
            int changeAmount = CalculateChangeAmount(amount);

            // 2. 現在の値に足して、0未満なら0に固定する
            int nextStock = _coinItemStock.Value + changeAmount;
            int clampedStock = Mathf.Max(nextStock, 0);

            // 3. 値が変わらない（既に0でさらに減らそうとした等）なら、無駄な通知を避けて終了
            if (_coinItemStock.Value == clampedStock) return;

            // 4. 反映
            _coinItemStock.Value = clampedStock;
        }
        
        // 「計算方法」そのものを担当するプライベート関数
        private int CalculateChangeAmount(int basePoint)
        {
            // ここに2倍、コンボ、レベル補正などの「増え方のルール」を集約する
            return basePoint * ScoreManager.Instance.ChangeScoreFactor;
        }

        public void AddCoinToBonusScore()
        {
            scoreBonusManager.TryChangeCoinScoreBonusCount(_coinItemStock.Value * 10);
            _coinItemStock.Value = 0;
        }
        

        public void DiscardCoin()
        {
            _coinItemStock.Value = 0;
        }
        
        public bool TryChangeRemoveObjectItemStock(int amount = 1)
        {
            // (1) ゼロ未満にならないかチェック（amountが負の場合に主に機能する）
            // 変更後の合計が 0 以上であるか？
            if (_removeObjectItemStock.Value + amount < 0)
            {
                // 処理をブロック：在庫不足または不正な減算
                return false; 
            }

            // (2) ゼロ未満チェックを通過した、または加算（amount > 0）の場合は実行
            _removeObjectItemStock.Value += amount; 

            // UniRxが自動で購読者に通知 (Valueが変更されたため)
    
            // (3) 処理が成功したことを返す
            return true;
        }
        
        public bool TryTimeBonusItemEvent(int amount)
        {
            // (1) ゼロ未満にならないかチェック（amountが負の場合に主に機能する）
            // 変更後の合計が 0 以上であるか？
            if (_removeObjectItemStock.Value + amount < 0)
            {
                // 処理をブロック：在庫不足または不正な減算
                return false; 
            }

            // (2) ゼロ未満チェックを通過した、または加算（amount > 0）の場合は実行
            _removeObjectItemStock.Value += amount; 

            // UniRxが自動で購読者に通知 (Valueが変更されたため)
    
            // (3) 処理が成功したことを返す
            return true;
        }

        public bool TryHealthItemEvent(int amount)
        {
            if (_healthItemEvent.Value + amount < 0)
            {
                return false;
            }
            
            _healthItemEvent.Value += amount;
            
            return true;
        }
        
        public void SetPowerUpItemStatus(bool shouldActivate = true)
        {
            IDisposable timerSubscription = null;
            if (shouldActivate == true)
            {
                _isPowerUpItemActive.Value = true;

                // (2) 新しいタイマーを定義（10秒後にfalseにする）
                timerSubscription = Observable
                    .Timer(TimeSpan.FromSeconds(10))
                    .Subscribe(__ =>
                    {
                        // 10秒経過後、タイマーが完了したら状態を非アクティブに戻す
                        _isPowerUpItemActive.Value = false;
                        //Debug.Log("効果時間終了: falseに設定されました。");
                    })
                    .AddTo(this); // コンポーネント破棄時に自動でDispose

                // (3) SerialDisposableに新しいタイマーをセット
                //     => ここで、前のタイマーが自動的にキャンセルされます (Dispose)
                _powerTimerDisposable.Disposable = timerSubscription;
            }
            else
            {
                _isPowerUpItemActive.Value = false;
                _powerTimerDisposable.Disposable = Disposable.Empty;
                //Debug.Log("効果が手動で終了されました。タイマーキャンセル。");
            }
        }
        
        // public void SetJumpUpItemStatus(bool shouldActivate = true)
        // {
        //     IDisposable timerSubscription = null;
        //     if (shouldActivate == true)
        //     {
        //         _isJumpItemActive.Value = true;
        //
        //         // (2) 新しいタイマーを定義（10秒後にfalseにする）
        //         timerSubscription = Observable
        //             .Timer(TimeSpan.FromSeconds(10))
        //             .Subscribe(__ =>
        //             {
        //                 // 10秒経過後、タイマーが完了したら状態を非アクティブに戻す
        //                 _isJumpItemActive.Value = false;
        //                 //Debug.Log("効果時間終了: falseに設定されました。");
        //             })
        //             .AddTo(this); // コンポーネント破棄時に自動でDispose
        //
        //         // (3) SerialDisposableに新しいタイマーをセット
        //         //     => ここで、前のタイマーが自動的にキャンセルされます (Dispose)
        //         _jumpTimerDisposable.Disposable = timerSubscription;
        //     }
        //     else
        //     {
        //         _isJumpItemActive.Value = false;
        //         _speedTimerDisposable.Disposable = Disposable.Empty;
        //         //Debug.Log("効果が手動で終了されました。タイマーキャンセル。");
        //     }
        // }
        //
        public void SetSpeedUpItemStatus(bool shouldActivate = true)
        {
            IDisposable timerSubscription = null;
            if (shouldActivate == true)
            {
                _isSpeedUpItemActive.Value = true;
        
                // (2) 新しいタイマーを定義（10秒後にfalseにする）
                timerSubscription = Observable
                    .Timer(TimeSpan.FromSeconds(10))
                    .Subscribe(__ =>
                    {
                        // 10秒経過後、タイマーが完了したら状態を非アクティブに戻す
                        _isSpeedUpItemActive.Value = false;
                        //Debug.Log("効果時間終了: falseに設定されました。");
                    })
                    .AddTo(this); // コンポーネント破棄時に自動でDispose
        
                // (3) SerialDisposableに新しいタイマーをセット
                //     => ここで、前のタイマーが自動的にキャンセルされます (Dispose)
                _speedTimerDisposable.Disposable = timerSubscription;
            }
            else
            {
                _isSpeedUpItemActive.Value = false;
                _speedTimerDisposable.Disposable = Disposable.Empty;
                //Debug.Log("効果が手動で終了されました。タイマーキャンセル。");
            }
        }
        
        public void SetScoreBonusItemStatus(bool shouldActivate = true)
        {
            IDisposable timerSubscription = null;
            if (shouldActivate == true)
            {
                _isScoreBonusActive.Value = true;

                // (2) 新しいタイマーを定義（10秒後にfalseにする）
                timerSubscription = Observable
                    .Timer(TimeSpan.FromSeconds(10))
                    .Subscribe(__ =>
                    {
                        // 10秒経過後、タイマーが完了したら状態を非アクティブに戻す
                        _isScoreBonusActive.Value = false;
                        //Debug.Log("効果時間終了: falseに設定されました。");
                    })
                    .AddTo(this); // コンポーネント破棄時に自動でDispose

                // (3) SerialDisposableに新しいタイマーをセット
                //     => ここで、前のタイマーが自動的にキャンセルされます (Dispose)
                _scoreBonusTimerDisposable.Disposable = timerSubscription;
            }
            else
            {
                _isScoreBonusActive.Value = false;
                _scoreBonusTimerDisposable.Disposable = Disposable.Empty;
                //Debug.Log("効果が手動で終了されました。タイマーキャンセル。");
            }
        }

        public void SetBombItemStatus(bool shouldActivate = true)
        {
            _hasBombItem.Value = shouldActivate;
        }
        
        public void StopPowerUpTimer()
        {
            // これだけで、実行中の Observable.Timer が即座に破棄・キャンセルされます
            _powerTimerDisposable.Disposable = Disposable.Empty;
    
            // 必要ならステータスも更新
            _isPowerUpItemActive.Value = false;
        }

        public void StopSpeedUpTimer()
        {
            _speedTimerDisposable.Disposable = Disposable.Empty;
            
            _isSpeedUpItemActive.Value = false;
        }

        public void StopScoreBonusTimer()
        {
            _scoreBonusTimerDisposable.Disposable = Disposable.Empty;
            
            _isScoreBonusActive.Value = false;
        }
        //Bombの使う処理
    }
}
