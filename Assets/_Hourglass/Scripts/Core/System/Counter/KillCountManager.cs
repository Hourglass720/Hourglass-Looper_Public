using System;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class KillCountManager : MonoBehaviour
    {
        public static KillCountManager Instance { get; private set; }
        //Subjects
        private readonly ReactiveProperty<int> _walkingEnemyKillCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _flyingEnemyKillCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _stampableEnemyKillCount = new ReactiveProperty<int>(0);

        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> WalkingEnemyKillCount => _walkingEnemyKillCount;
        public IReadOnlyReactiveProperty<int> FlyingEnemyKillCount => _flyingEnemyKillCount;
        public IReadOnlyReactiveProperty<int> StampableEnemyKillCount => _stampableEnemyKillCount;
        
        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
        
        public void AddWalkingEnemyKillCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _walkingEnemyKillCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] キル数が {amount} 追加されました。合計: {_walkingEnemyKillCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddFlyingEnemyKillCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _flyingEnemyKillCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddStampableEnemyKillCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _stampableEnemyKillCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
