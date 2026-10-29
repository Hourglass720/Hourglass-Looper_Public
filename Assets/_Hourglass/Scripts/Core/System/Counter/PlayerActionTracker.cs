using System.Collections.Generic;
using _Hourglass.Scripts.Unility;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class PlayerActionTracker : MonoBehaviour, ISaveCounter
    {
        public static  PlayerActionTracker Instance { get; private set; }
        
        //Subjects
        private readonly ReactiveProperty<int> _playerJumpCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _playerRunCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _playerNormalPunchCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _playerUpPunchCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _playerLowPunchCount = new ReactiveProperty<int>(0);
    
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> PlayerJumpCount => _playerJumpCount;
        public IReadOnlyReactiveProperty<int> PlayerRunCount => _playerRunCount;
        public IReadOnlyReactiveProperty<int> PlayerNormalPunchCount => _playerNormalPunchCount;
        public IReadOnlyReactiveProperty<int> PlayerUpPunchCount => _playerUpPunchCount;
        public IReadOnlyReactiveProperty<int> PlayerLowPunchCount => _playerLowPunchCount;
        
        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
        
        public void AddPlayerJumpCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _playerJumpCount.Value += amount;

            // ここに、キル数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddPlayerRunCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _playerRunCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddPlayerNormalPunchCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _playerNormalPunchCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddPlayerUpPunchCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _playerUpPunchCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddPlayerLowPunchCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _playerLowPunchCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        struct Count
        {

        }

        private Dictionary<string, ReactiveProperty<int>> _saveFields;
        private Dictionary<string, ReactiveProperty<int>> SaveFields => _saveFields ??= new Dictionary<string, ReactiveProperty<int>>
        {
            { "Jump", _playerJumpCount },
            { "Run", _playerRunCount },
            { "NormalPunch", _playerNormalPunchCount },
            { "UpPunch", _playerUpPunchCount },
            { "LowPunch", _playerLowPunchCount },
        };

        public void Export(List<IntEntry> list) => SaveCounterUtil.Export("Action.", SaveFields, list);
        public void Import(string key, int value) => SaveCounterUtil.Import("Action.", SaveFields, key, value);

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
