using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class PlayerDamageCount : MonoBehaviour
    {
        public static PlayerDamageCount Instance { get; private set; }
        //Subjects
        private readonly ReactiveProperty<int> _walkingEnemyDamageCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _flyingEnemyDamageCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _stampableEnemyDamageCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _damageBlockDamageCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _hourglassDamageCount = new ReactiveProperty<int>(0);

        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> WalkingEnemyDamageCount => _walkingEnemyDamageCount;
        public IReadOnlyReactiveProperty<int> FlyingEnemyDamageCount => _flyingEnemyDamageCount;
        public IReadOnlyReactiveProperty<int> StampableEnemyDamageCount => _stampableEnemyDamageCount;
        public IReadOnlyReactiveProperty<int> HourglassDamageCount => _hourglassDamageCount;
        public IReadOnlyReactiveProperty<int> DamageBlockDamageCount => _damageBlockDamageCount;
        
        [SerializeField] private SpawnObjectDataTable enemyData;
        public  Dictionary<string, int> DamageDict = new Dictionary<string, int>();
        
        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
            for (int i = 0; i < enemyData.spawnObjectDataList.Count; i++)
            {
                string objectName = enemyData.spawnObjectDataList[i].objectName;

                // すでに Dictionary に登録されていないか確認
                DamageDict.TryAdd(objectName, 0);
            }
            DamageDict.TryAdd("LavaBlock", 0);
        }
        
        public void AddWalkingEnemyDamageCount(int amount)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _walkingEnemyDamageCount.Value += amount;
        
            // ここに、キル数が増えたときに必要なロジックを集約する
            //Debug.Log($"[Core] キル数が {amount} 追加されました。合計: {_walkingEnemyKillCount}");

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
            // onCoinUpdated.OnNext(totalCoins); 
        }
        
        public void AddFlyingEnemyDamageCount(int amount)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _flyingEnemyDamageCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する

            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }
        
        public void AddStampableEnemyDamageCount(int amount)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _stampableEnemyDamageCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        public void AddDamageBlockDamageCount(int amount)
        {
            if (amount <= 0) return;
            _damageBlockDamageCount.Value += amount;
        }
        
        public void AddHourglassDamageCount(int amount)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _hourglassDamageCount.Value += amount;
        
            // ここに、数が増えたときに必要なロジックを集約する
            
            // (例: UIマネージャーにイベントで通知するロジックなどをここに書く)
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
