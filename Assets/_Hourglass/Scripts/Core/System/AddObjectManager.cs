using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public class AddObjectManager : MonoBehaviour
    {
        public static AddObjectManager Instance { get; private set; }

        private readonly ReactiveProperty<int> _addObjectCountCount = new ReactiveProperty<int>(0);
        private readonly ReactiveProperty<int> _addItemCount = new ReactiveProperty<int>(0);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> AddObjectCountProperty => _addObjectCountCount;
        public IReadOnlyReactiveProperty<int> AddItemCountProperty => _addItemCount;
        
        [SerializeField] private EventManager eventManager;
        
        private float _currentMinCount = 6.0f;
        private float _currentMaxCount = 12.0f;
        
        // 外から参照する用の int
        public int MinCurrentCount => Mathf.FloorToInt(_currentMinCount);
        public int MaxCurrentCount => Mathf.FloorToInt(_currentMaxCount);

        // セーブ用（小数のまま持っているため）
        public float CurrentMinCountRaw => _currentMinCount;
        public float CurrentMaxCountRaw => _currentMaxCount;

        // インスペクターで設定する「増える幅」
        [SerializeField] private float minCountIncrement = 0.1f;
        [SerializeField] private float maxCountIncrement = 0.1f;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            Instance = this;
            // 難易度ごとの初期の追加数（セーブからの再開では RestoreCounts が上書きする）
            _currentMinCount = GameDifficulty.Settings.initialMinCount;
            _currentMaxCount = GameDifficulty.Settings.initialMaxCount;
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public bool TryChangeAddBlockCount(int amount)
        {
            // (1) ゼロ未満にならないかチェック（amountが負の場合に主に機能する）
            // 変更後の合計が 0 以上であるか？
            if (_addObjectCountCount.Value + amount < 0)
            {
                // 処理をブロック：在庫不足または不正な減算
                return false;
            }
            // (2) ゼロ未満チェックを通過した、または加算（amount > 0）の場合は実行
            _addObjectCountCount.Value += amount; 

            // UniRxが自動で購読者に通知 (Valueが変更されたため)
    
            // (3) 処理が成功したことを返す
            return true;
        }

        // セーブからの再開用。次のLapで生成する数と、その増え方の範囲を戻す
        public void RestoreCounts(float minCount, float maxCount, int nextObjectCount, int nextItemCount)
        {
            _currentMinCount = minCount;
            _currentMaxCount = maxCount;
            _addObjectCountCount.Value = nextObjectCount;
            _addItemCount.Value = nextItemCount;
        }

        private void IncreaseAddObjRange()
        {
            float multiplier = GameDifficulty.Settings.countIncrementMultiplier;
            _currentMinCount += minCountIncrement * multiplier;
            _currentMaxCount += maxCountIncrement * multiplier;
        }

        public void CalculateAddObjectCount()
        {
            _addObjectCountCount.Value = Random.Range(MinCurrentCount, MaxCurrentCount);
            _addItemCount.Value = Random.Range(MinCurrentCount*2/3, MaxCurrentCount*2/3);
            IncreaseAddObjRange();
        }
    }
}
