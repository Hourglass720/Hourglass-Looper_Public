using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class ObjectSpawnCounter : MonoBehaviour
    { 
        public static ObjectSpawnCounter Instance { get; private set; }
        
        private readonly ReactiveProperty<int> _destructibleBlockSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _iceBlockSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _spikeBlockSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _toughBlockSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _swampBlockSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _luckyBlockSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _walkingEnemySpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _flyingEnemySpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _flagItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _normalCoinItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _manyCoinItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _abundantCoinItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _removeObjectItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _timeItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _healthItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _powerUpItemSpawnCount = new ReactiveProperty<int>(0);
        // private readonly ReactiveProperty<int> _jumpUpItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _speedUpItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _scoreBonusItemSpawnCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _bombItemSpawnCount = new ReactiveProperty<int>(0);
        
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> DestructibleBlockSpawnCountProperty => _destructibleBlockSpawnCount;
        public IReadOnlyReactiveProperty<int> IceBlockSpawnCountProperty => _iceBlockSpawnCount;
        public IReadOnlyReactiveProperty<int> SpikeBlockSpawnCountProperty => _spikeBlockSpawnCount;
        public IReadOnlyReactiveProperty<int> ToughBlockSpawnCountProperty => _toughBlockSpawnCount;
        public IReadOnlyReactiveProperty<int> SwampBlockSpawnCountProperty => _swampBlockSpawnCount;
        public IReadOnlyReactiveProperty<int> LuckyBlockSpawnCountProperty => _luckyBlockSpawnCount;
        public IReadOnlyReactiveProperty<int> WalkingEnemySpawnCountProperty => _walkingEnemySpawnCount;
        public IReadOnlyReactiveProperty<int> FlyingEnemySpawnCountProperty => _flyingEnemySpawnCount;
        public IReadOnlyReactiveProperty<int> FlagItemSpawnProperty => _flagItemSpawnCount;
        public IReadOnlyReactiveProperty<int> NormalCoinItemSpawnCountProperty => _normalCoinItemSpawnCount;
        public IReadOnlyReactiveProperty<int> ManyCoinItemSpawnCountProperty => _manyCoinItemSpawnCount;
        public IReadOnlyReactiveProperty<int> AbundantCoinItemSpawnCountProperty => _abundantCoinItemSpawnCount;
        public IReadOnlyReactiveProperty<int> RemoveObjectItemSpawnCountProperty => _removeObjectItemSpawnCount;
        public IReadOnlyReactiveProperty<int> TimeBonusItemSpawnCountProperty => _timeItemSpawnCount;
        public IReadOnlyReactiveProperty<int> HealthItemSpawnCountProperty => _healthItemSpawnCount;
        public IReadOnlyReactiveProperty<int> PowerUpItemSpawnCountProperty => _powerUpItemSpawnCount;
        // public IReadOnlyReactiveProperty<int> JumpUpItemSpawnCountProperty => _jumpUpItemSpawnCount;
        public IReadOnlyReactiveProperty<int> SpeedUpItemSpawnCountProperty => _speedUpItemSpawnCount;
        public IReadOnlyReactiveProperty<int> ScoreBonusItemSpawnCountProperty => _scoreBonusItemSpawnCount;
        public IReadOnlyReactiveProperty<int> BombItemSpawnCountProperty => _bombItemSpawnCount;

        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
        
        public void AddDestructibleBlockSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _destructibleBlockSpawnCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] キル数が {amount} 追加されました。合計: {_walkingEnemyKillCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }

        public void AddIceBlockSpawnCount(int amount = 1)
        {
            if (amount <= 0) return;
            _iceBlockSpawnCount.Value += amount;
        }
        
        public void AddSpikeBlockSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _spikeBlockSpawnCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddToughBlockSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _toughBlockSpawnCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        public void AddSwampBlockSpawnCount(int amount = 1)
        {
            if (amount <= 0) return;
            _swampBlockSpawnCount.Value += amount;
        }

        public void AddLuckyBlockSpawnCount(int amount = 1)
        {
            if (amount <= 0) return;
            _luckyBlockSpawnCount.Value += amount;
        }

        public void AddWalkingEnemySpawnCount(int amount = 1)
        {
            if (amount <= 0) return;
            _walkingEnemySpawnCount.Value += amount;
        }

        public void AddFlyingEnemySpawnCount(int amount = 1)
        {
            if (amount <= 0) return;
            _flyingEnemySpawnCount.Value += amount;
        }
        
        public void AddNormalCoinItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _normalCoinItemSpawnCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_SpawnCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddManyCoinItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _manyCoinItemSpawnCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_SpawnCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddAbundantCoinItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _abundantCoinItemSpawnCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] 数が {amount} 追加されました。合計: {_SpawnCoinItemCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddRemoveObjectItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _removeObjectItemSpawnCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddTimeItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _timeItemSpawnCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        public void AddHealthItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return;
            _healthItemSpawnCount.Value += amount;
        }

        public void AddPowerUpItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return;
            _powerUpItemSpawnCount.Value += amount;
        }
        
        // public void AddJumpUpItemSpawnCount(int amount = 1)
        // {
        //     if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ
        //
        //     _jumpUpItemSpawnCount.Value += amount;
        //
        //     // ここに、数が増えたときに必要なロジックを集約する
        //
        //     // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        // }
        
        public void AddSpeedUpItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _speedUpItemSpawnCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddScoreBonusItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _scoreBonusItemSpawnCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddBombItemSpawnCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _bombItemSpawnCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
