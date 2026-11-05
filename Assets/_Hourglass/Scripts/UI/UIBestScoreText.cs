using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Unility;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    // ベストスコアの数字を表示する。表示したいテキスト（TextMeshPro）と同じオブジェクトに付ける
    // 既定は「今遊んでいるモード」の記録。タイトルのように、モードを選ぶ前に出したいときは、下の「モードを固定する」を使う
    public class UIBestScoreText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI bestScoreText;

        [Header("モードを固定する（タイトルなど、モードを選ぶ前に出すとき）")]
        [SerializeField] private bool useFixedDifficulty;
        [SerializeField] private Difficulty fixedDifficulty = Difficulty.Normal;

        private bool _started;

        void Awake()
        {
            if (bestScoreText == null) bestScoreText = GetComponent<TextMeshProUGUI>();
        }

        // リザルトは、生成した直後にベストスコアを更新する。更新のあとに読むため、最初の読み込みは Start で行う
        void Start()
        {
            _started = true;
            Refresh();
        }

        void OnEnable()
        {
            if (_started) Refresh();
        }

        public void Refresh()
        {
            if (bestScoreText == null) return;

            if (useFixedDifficulty)
            {
                bestScoreText.text = GameConfig.GetBestScore(fixedDifficulty).ToString();
                return;
            }

            // タイトルを通らずに再生したとき（難易度が未選択のとき）は、何も出さない
            if (GameDifficulty.CurrentSettings == null) return;
            bestScoreText.text = GameConfig.BestScore.ToString();
        }
    }
}
