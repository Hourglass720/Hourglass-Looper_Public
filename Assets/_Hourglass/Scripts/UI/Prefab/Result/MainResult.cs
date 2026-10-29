using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Unility;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class MainResult : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreValueText;
        [SerializeField] private TextMeshProUGUI lapValueText;
        [SerializeField] private TextMeshProUGUI bestScoreValueText;
        [SerializeField] private TextMeshProUGUI bestLapValueText;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (bestScoreValueText != null) bestScoreValueText.text = GameConfig.BestScore.ToString();
            if (bestLapValueText != null) bestLapValueText.text = GameConfig.BestLap.ToString();

            if (ScoreManager.Instance != null && scoreValueText != null)
            {
                // .Value を明示的に指定して文字列に変換する
                scoreValueText.text = ScoreManager.Instance.ScoreCountProperty.Value.ToString();
            }

            if (LapManager.Instance != null && lapValueText != null)
            {
                lapValueText.text = LapManager.Instance.LapCountProperty.Value.ToString();
            }
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
