using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class ItemGetCounter : MonoBehaviour
    { 
        public static ItemGetCounter Instance { get; private set; }
        //Subjects
        private readonly ReactiveProperty<int> _flagItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _normalCoinItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _manyCoinItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _abundantCoinItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _removeObjectItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _timeItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _healthItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _powerUpItemGetCount = new ReactiveProperty<int>(0);
        // private readonly ReactiveProperty<int> _jumpUpItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _speedUpItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _scoreBonusItemGetCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _bombItemGetCount = new ReactiveProperty<int>(0);
        
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> FlagItemGetProperty => _flagItemGetCount;
        public IReadOnlyReactiveProperty<int> NormalCoinItemGetCountProperty => _normalCoinItemGetCount;
        public IReadOnlyReactiveProperty<int> ManyCoinItemGetCountProperty => _manyCoinItemGetCount;
        public IReadOnlyReactiveProperty<int> AbundantCoinItemGetCountProperty => _abundantCoinItemGetCount;
        public IReadOnlyReactiveProperty<int> RemoveObjectItemGetCountProperty => _removeObjectItemGetCount;
        public IReadOnlyReactiveProperty<int> TimeItemGetCountProperty => _timeItemGetCount;
        public IReadOnlyReactiveProperty<int> HealthItemGetCountProperty => _healthItemGetCount;
        public IReadOnlyReactiveProperty<int> PowerUpItemGetCountProperty => _powerUpItemGetCount;
        // public IReadOnlyReactiveProperty<int> JumpUpItemGetCountProperty => _jumpUpItemGetCount;
        public IReadOnlyReactiveProperty<int> SpeedUpItemGetCountProperty => _speedUpItemGetCount;
        public IReadOnlyReactiveProperty<int> ScoreBonusItemGetCountProperty => _scoreBonusItemGetCount;
        public IReadOnlyReactiveProperty<int> BombItemGetCountProperty => _bombItemGetCount;
        
        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
        
        public void AddNormalCoinItemGetCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _normalCoinItemGetCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_GetCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddManyCoinItemGetCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _manyCoinItemGetCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_GetCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddAbundantCoinItemGetCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _abundantCoinItemGetCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_GetCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddRemoveObjectItemGetCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _removeObjectItemGetCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddTimeItemGetCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _timeItemGetCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        public void AddHealthItemGetCount(int amount = 1)
        {
            if (amount <= 0) return;
            _healthItemGetCount.Value += amount;
        }

        public void AddPowerUpItemGetCount(int amount = 1)
        {
            if (amount <= 0) return;
            _powerUpItemGetCount.Value += amount;
        }
        
        // public void AddJumpUpItemGetCount(int amount = 1)
        // {
        //     if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ
        //
        //     _jumpUpItemGetCount.Value += amount;
        //
        //     // ここに、数が増えたときに必要なロジックを集約する
        //
        //     // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        // }
        //
        public void AddSpeedUpItemGetCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ
        
            _speedUpItemGetCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
        
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        //
        public void AddScoreBonusItemGetCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _scoreBonusItemGetCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddBombItemGetCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _bombItemGetCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }        
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
