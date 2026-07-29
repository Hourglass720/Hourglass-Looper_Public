using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class ItemDropCountManager : MonoBehaviour
    {
        public static ItemDropCountManager Instance { get; private set; }
        //Subjects
        //private readonly ReactiveProperty<int> _flagItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _normalCoinItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _manyCoinItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _abundantCoinItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _removeObjectItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _timeItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _healthItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _powerUpItemDropCount = new ReactiveProperty<int>(0);
        // private readonly ReactiveProperty<int> _jumpUpItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _speedUpItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _scoreBonusItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _bombItemDropCount = new ReactiveProperty<int>(0);
        
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        //public IReadOnlyReactiveProperty<int> flagItemDropProperty => _flagItemDropCount;
        public IReadOnlyReactiveProperty<int> NormalCoinItemDropCountProperty => _normalCoinItemDropCount;
        public IReadOnlyReactiveProperty<int> ManayCoinItemDropCountProperty => _manyCoinItemDropCount;
        public IReadOnlyReactiveProperty<int> AbundantCoinItemDropCountProperty => _abundantCoinItemDropCount;
        public IReadOnlyReactiveProperty<int> RemoveObjectItemDropCountProperty => _removeObjectItemDropCount;
        public IReadOnlyReactiveProperty<int> TimeItemDropCountProperty => _timeItemDropCount;
        public IReadOnlyReactiveProperty<int> HealthItemProperty => _healthItemDropCount;
        public IReadOnlyReactiveProperty<int> PowerUpItemProperty => _powerUpItemDropCount;
        // public IReadOnlyReactiveProperty<int> JumpUpItemDropCountProperty => _jumpItemDropCount;
        public IReadOnlyReactiveProperty<int> SpeedUpItemDropCountProperty => _speedUpItemDropCount;
        public IReadOnlyReactiveProperty<int> ScoreBonusItemDropCountProperty => _scoreBonusItemDropCount;
        public IReadOnlyReactiveProperty<int> BombItemDropCountProperty => _bombItemDropCount;
        
        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
        
        public void AddNormalCoinItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _normalCoinItemDropCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_dropCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddManyCoinItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _manyCoinItemDropCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_dropCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddAbundantCoinItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _abundantCoinItemDropCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_dropCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddRemoveObjectItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _removeObjectItemDropCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddTimeBonusItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _timeItemDropCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        public void AddHealthItemDropCount(int amount = 1)
        {
            if (amount <= 0) return;
            _healthItemDropCount.Value += amount;
        }

        public void AddPowerUpItemDropCount(int amount = 1)
        {
            if (amount <= 0) return;
            _powerUpItemDropCount.Value += amount;
        }
        
        // public void AddJumpUpItemDropCount(int amount = 1)
        // {
        //     if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ
        //
        //     _jumpUpItemDropCount.Value += amount;
        //
        //     // ここに、数が増えたときに必要なロジックを集約する
        //
        //     // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        // }
        //
        public void AddSpeedUpItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ
        
            _speedUpItemDropCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
        
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddScoreBonusItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _scoreBonusItemDropCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddBombItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _bombItemDropCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
