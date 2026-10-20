using System.Collections.Generic;
using _Hourglass.Scripts.Unility;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class BlockDestroyCountManager : MonoBehaviour, ISaveCounter
    {
        public static BlockDestroyCountManager Instance { get; private set; }
        //Subjects
        private readonly ReactiveProperty<int> _destructibleBlockDestroyCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _spikeBlockDestroyCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _toughBlockDestroyCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _swampBlockDestroyCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _iceBlockDestroyCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _luckyBlockDestroyCount = new ReactiveProperty<int>(0);
        
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> DestructibleBlockDestroyCountProperty => _destructibleBlockDestroyCount;
        public IReadOnlyReactiveProperty<int> SpikeBlockDestroyCountProperty => _spikeBlockDestroyCount;
        public IReadOnlyReactiveProperty<int> ToughBlockDestroyCountProperty => _toughBlockDestroyCount;
        public IReadOnlyReactiveProperty<int> IceBlockDestroyCountProperty => _iceBlockDestroyCount;
        public IReadOnlyReactiveProperty<int> LuckyBlockDestroyCountProperty => _luckyBlockDestroyCount;
        public IReadOnlyReactiveProperty<int> SwampBlockDestroyCountProperty => _swampBlockDestroyCount;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
        
        public void AddDestructibleBlockDestroyCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _destructibleBlockDestroyCount.Value += amount;

            // ここに、キル数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddSpikeBlockDestroyCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _spikeBlockDestroyCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddToughBlockDestroyCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _toughBlockDestroyCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddIceBlockDestroyCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _iceBlockDestroyCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddLuckyBlockDestroyCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _luckyBlockDestroyCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        public void AddSwampBlockDestroyCount(int amount = 1)
        {
            if (amount <= 0) return;
            _swampBlockDestroyCount.Value += amount;
        }

        private Dictionary<string, ReactiveProperty<int>> _saveFields;
        private Dictionary<string, ReactiveProperty<int>> SaveFields => _saveFields ??= new Dictionary<string, ReactiveProperty<int>>
        {
            { "Destructible", _destructibleBlockDestroyCount },
            { "Spike", _spikeBlockDestroyCount },
            { "Tough", _toughBlockDestroyCount },
            { "Swamp", _swampBlockDestroyCount },
            { "Ice", _iceBlockDestroyCount },
            { "Lucky", _luckyBlockDestroyCount },
        };

        public void Export(List<IntEntry> list) => SaveCounterUtil.Export("BlockDestroy.", SaveFields, list);
        public void Import(string key, int value) => SaveCounterUtil.Import("BlockDestroy.", SaveFields, key, value);

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
