using System.Collections;
using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.Counter;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public class ScoreManager : MonoBehaviour
    {
        public static ScoreManager Instance { get; private set; }
        
        private readonly ReactiveProperty<int> _scoreCount = new ReactiveProperty<int>(0);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> ScoreCountProperty => _scoreCount;

        public ItemStatusManager itemStatusManager;

        private bool _isDoubleScoreActive;
        private int _changeScoreFactor;
        public int ChangeScoreFactor => _changeScoreFactor;
        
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
            
            itemStatusManager.IsScoreBonusActiveProperty.Subscribe(value =>
            {
                _isDoubleScoreActive = value;
                
                _changeScoreFactor = _isDoubleScoreActive ? 2 : 1;
            })
                .AddTo(gameObject);

            //_changeScoreFactor = 1;
        }
        
        public bool TryChangeScoreCount(int amount,string scoreType)
        {
            // (1) ゼロ未満にならないかチェック（amountが負の場合に主に機能する）
            // 変更後の合計が 0 以上であるか？
            if (_scoreCount.Value + amount < 0)
            {
                // 処理をブロック：在庫不足または不正な減算
                //Debug.LogWarning($"処理失敗：在庫不足。要求量: {amount}, 現在: {_flagItemStock.Value}");
                return false; 
            }
            // (2) ゼロ未満チェックを通過した、または加算（amount > 0）の場合は実行
            int changeAmount = CalculateChangeAmount(amount);
            _scoreCount.Value += changeAmount; 

            ScoreCounter.Instance.ScoreCountDict.TryAdd(scoreType, 0);
            ScoreCounter.Instance.ScoreCountDict[scoreType] += changeAmount;
            // UniRxが自動で購読者に通知 (Valueが変更されたため)
            // (3) 処理が成功したことを返す
            return true;
        }
        
        // 「計算方法」そのものを担当するプライベート関数
        private int CalculateChangeAmount(int basePoint)
        {
            // ここに2倍、コンボ、レベル補正などの「増え方のルール」を集約する
            return basePoint * _changeScoreFactor;
        }
        
        // スコア計算と演出のコルーチン
        public IEnumerator CalculateRoutine()
        {
            Debug.Log("スコア集計中...");

            // 例：物理が落ち着くまで1秒待つ
            yield return new WaitForSeconds(1.0f);

            // 例：HPバーの色が目標に届くまでループで待つ
            // yield return StartCoroutine(WaitForColorChange());

            Debug.Log("スコア集計完了！");
        }

        // 非同期で計算を行うAPI
        // public async UniTask CalculateAsync()
        // {
        //     Debug.Log("計算中...");
        //
        //     // ここで「物理的な変化」や「演出」を待つ
        //     // 例：1秒待機
        //     await UniTask.Delay(1000); 
        //
        //     Debug.Log("計算が終わりました！");
        // }
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        // Update is called once per frame
        void Update()
        {
            
        }
    }
}
