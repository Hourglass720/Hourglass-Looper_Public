using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.HP
{
    public class HealthManager : MonoBehaviour
    {
        public static HealthManager Instance { get; private set; }

        private readonly ReactiveProperty<float> _healthCount = new ReactiveProperty<float>(1000);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<float> HealthCountProperty => _healthCount;

        [SerializeField] private float healthMax = 1000;
        public float HealthMax => healthMax;
        
        void Awake()
        {
            Instance = this;
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }
        
        public bool TryChangeHealthCount(float amount = 1)
        {
            // 1. まずは計算後の値を仮で作る
            float nextHealth = _healthCount.Value + amount;

            // 2. 値が範囲内に収まるように「補正」する
            // 0 から healthMax の間に収める
            float clampedHealth = Mathf.Clamp(nextHealth, 0, healthMax);

            // 3. もし現在の値と全く変わらない（既に満タンで回復、既に0でダメージなど）なら
            // 処理失敗として返すこともできる
            if (Mathf.Approximately(_healthCount.Value, clampedHealth))
            {
                return false;
            }

            // 4. 反映させる
            
            _healthCount.Value = clampedHealth;
            return true;
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
