using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public class LapManager : MonoBehaviour
    {
        public static LapManager Instance { get; private set; }
        
        private readonly ReactiveProperty<int> _lapCount = new ReactiveProperty<int>(0);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> LapCountProperty => _lapCount;
        [SerializeField] private EventManager eventManager;
        
        void Start()
        {
            if (Instance == null)
            {
                Instance = this;
                // DontDestroyOnLoad(gameObject); // ステージ移動してもスコアを残したいならこれ
            }
            else
            {
                Destroy(gameObject);
            }
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public bool AddLapCount(int amount = 1)
        {
            // (1) ゼロ未満にならないかチェック（amountが負の場合に主に機能する）
            // 変更後の合計が 0 以上であるか？
            if (_lapCount.Value + amount < 0)
            {
                // 処理をブロック：在庫不足または不正な減算
                //Debug.LogWarning($"処理失敗：在庫不足。要求量: {amount}, 現在: {_flagItemStock.Value}");
                return false; 
            }            // (2) ゼロ未満チェックを通過した、または加算（amount > 0）の場合は実行
            _lapCount.Value += amount; 

            // UniRxが自動で購読者に通知 (Valueが変更されたため)
    
            // (3) 処理が成功したことを返す
            return true;
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    }
}
