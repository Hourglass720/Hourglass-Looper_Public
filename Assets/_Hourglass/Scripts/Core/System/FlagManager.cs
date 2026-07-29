using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public class FlagManager : MonoBehaviour
    {
        public static FlagManager Instance { get; private set; }
        
        private readonly ReactiveProperty<int> _flagItemStock = new ReactiveProperty<int>(0);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> FlagItemStockProperty => _flagItemStock;
        
        public EventManager eventManager;
        
        [SerializeField] private int flagMax = 3;
        public int FlagMax => flagMax;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            // 1つしかなければ自分を登録、既にあれば自分を消す（重複防止）
            if (Instance == null)
            {
                Instance = this;
                // DontDestroyOnLoad(gameObject); // ステージ移動してもスコアを残したいならこれ
            }
            else
            {
                Destroy(gameObject);
            }
            
            eventManager.OnGameSetUpObservable.Subscribe(_ =>
            {
                _flagItemStock.Value = 0;
            }).AddTo(this);

        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public bool TryChangeFlagItemStock(int amount = 1)
        {
            // 1. まずは計算後の値を仮で作る
            int nextHealth = _flagItemStock.Value + amount;

            // 2. 値が範囲内に収まるように「補正」する
            // 0 から healthMax の間に収める
            int clampedHealth = Mathf.Clamp(nextHealth, 0, flagMax);

            // 3. もし現在の値と全く変わらない（既に満タンで回復、既に0でダメージなど）なら
            // 処理失敗として返すこともできる
            if (Mathf.Approximately(_flagItemStock.Value, clampedHealth))
            {
                return false;
            }

            // 4. 反映させる
            _flagItemStock.Value = clampedHealth;
            return true;
        }
    }
}
