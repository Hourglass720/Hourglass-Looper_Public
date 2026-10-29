using System.Collections.Generic;
using _Hourglass.Scripts.Unility;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class ItemDropCountManager : MonoBehaviour, ISaveCounter
    {
        public static ItemDropCountManager Instance { get; private set; }
        //Subjects
        private readonly ReactiveProperty<int> _normalCoinItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _manyCoinItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _abundantCoinItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _removeObjectItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _timeItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _healthItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _powerUpItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _speedUpItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _scoreBonusItemDropCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _bombItemDropCount = new ReactiveProperty<int>(0);
        
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> NormalCoinItemDropCountProperty => _normalCoinItemDropCount;
        public IReadOnlyReactiveProperty<int> ManayCoinItemDropCountProperty => _manyCoinItemDropCount;
        public IReadOnlyReactiveProperty<int> AbundantCoinItemDropCountProperty => _abundantCoinItemDropCount;
        public IReadOnlyReactiveProperty<int> RemoveObjectItemDropCountProperty => _removeObjectItemDropCount;
        public IReadOnlyReactiveProperty<int> TimeItemDropCountProperty => _timeItemDropCount;
        public IReadOnlyReactiveProperty<int> HealthItemProperty => _healthItemDropCount;
        public IReadOnlyReactiveProperty<int> PowerUpItemProperty => _powerUpItemDropCount;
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

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddManyCoinItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _manyCoinItemDropCount.Value += amount;

            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddAbundantCoinItemDropCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _abundantCoinItemDropCount.Value += amount;

            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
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

        private Dictionary<string, ReactiveProperty<int>> _saveFields;
        private Dictionary<string, ReactiveProperty<int>> SaveFields => _saveFields ??= new Dictionary<string, ReactiveProperty<int>>
        {
            { "NormalCoin", _normalCoinItemDropCount },
            { "ManyCoin", _manyCoinItemDropCount },
            { "AbundantCoin", _abundantCoinItemDropCount },
            { "RemoveObject", _removeObjectItemDropCount },
            { "Time", _timeItemDropCount },
            { "Health", _healthItemDropCount },
            { "PowerUp", _powerUpItemDropCount },
            { "SpeedUp", _speedUpItemDropCount },
            { "ScoreBonus", _scoreBonusItemDropCount },
            { "Bomb", _bombItemDropCount },
        };

        public void Export(List<IntEntry> list) => SaveCounterUtil.Export("Drop.", SaveFields, list);
        public void Import(string key, int value) => SaveCounterUtil.Import("Drop.", SaveFields, key, value);

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
