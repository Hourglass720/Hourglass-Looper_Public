using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class PlayerEnemyCollisionCount : MonoBehaviour
    {
        public static PlayerEnemyCollisionCount Instance { get; private set; }
        //Subjects
        private readonly ReactiveProperty<int> _walkingEnemyCollisionCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _flyingEnemyCollisionCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _stampableEnemyCollisionCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _damageBlockCollisionCount = new ReactiveProperty<int>(0);

        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> WalkingEnemyKillCount => _walkingEnemyCollisionCount;
        public IReadOnlyReactiveProperty<int> FlyingEnemyKillCount => _flyingEnemyCollisionCount;
        public IReadOnlyReactiveProperty<int> StampableEnemyKillCount => _stampableEnemyCollisionCount;
        public IReadOnlyReactiveProperty<int> DamageBlockCollisionCount => _damageBlockCollisionCount;
        
        [SerializeField] private SpawnObjectDataTable enemyData;
        public  Dictionary<string, int> CollisionDict = new Dictionary<string, int>();
        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
            for (int i = 0; i < enemyData.spawnObjectDataList.Count; i++)
            {
                string objectName = enemyData.spawnObjectDataList[i].objectName;

                // すでに Dictionary に登録されていないか確認
                CollisionDict.TryAdd(objectName, 0);
            }
            CollisionDict.TryAdd("LavaBlock", 0);
        }
        
        public void AddWalkingEnemyCollisionCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _walkingEnemyCollisionCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] キル数が {amount} 追加されました。合計: {_walkingEnemyKillCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddFlyingEnemyCollisionCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _flyingEnemyCollisionCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddStampableEnemyCollisionCount(int amount = 1)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _stampableEnemyCollisionCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        public void AddDamageBlockCollisionCount(int amount = 1)
        {
            if (amount <= 0) return;
            _damageBlockCollisionCount.Value += amount;
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
