using _Hourglass.Scripts.Core.System.HP;
using _Hourglass.Scripts.Unility;
using UniRx;
using UnityEngine;
using unityroom.Api;

namespace _Hourglass.Scripts.Core.System
{
    public class ResultManager : MonoBehaviour
    {
        [SerializeField] HealthManager  healthManager;
        [SerializeField] private AudioClip resultBGM;
        public AudioClip ResultBGM => resultBGM;
        
        public static ResultManager Instance { get; private set; }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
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
            
            healthManager.HealthCountProperty.Where(h => h <= 0) // 0以下になった時だけ通す
            .Take(1)            // 1回だけ実行（リザルトが重なるのを防ぐ）
            .Subscribe(_ => 
            {
                // 砂時計さんが言っていた「リザルト画面の生成」を開始！
                EnterResult();
            })
            .AddTo(this);
        }

        public void EnterResult()
        {
            GameFlowManager.Instance.SetGameState(GameFlowManager.GameState.Result);
        }
        // Update is called once per frame

        // SNS共有とランキング送信を一括で行う関数
        public void SendScore()
        {
            int laps = LapManager.Instance.LapCountProperty.Value;
            int score = ScoreManager.Instance.ScoreCountProperty.Value;

            GameConfig.TryUpdateBest(score, laps);

            // 2. unityroomのランキング（ボード）へ送信
        #if UNITY_WEBGL && !UNITY_EDITOR
            if (Application.absoluteURL.Contains("unityroom.com"))
            {
                // 第1引数はボード番号、第2は値、第3は更新ルール
                UnityroomApiClient.Instance.SendScore(1, (float)score, ScoreboardWriteMode.HighScoreDesc);
                UnityroomApiClient.Instance.SendScore(2, (float)laps, ScoreboardWriteMode.HighScoreDesc);
            }
        #endif
        }
        void Update()
        {
        
        }
    }
}
