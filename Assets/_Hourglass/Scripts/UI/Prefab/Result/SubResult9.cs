using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Counter;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult9 : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private TextMeshProUGUI coinBonusValueText;
        [SerializeField] private TextMeshProUGUI timeBonusValueText;
        [SerializeField] private TextMeshProUGUI totalScoreBonusValueText;
        [SerializeField] private TextMeshProUGUI totalScoreValueText;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // .Value を明示的に指定して文字列に変換する
            int coinBonus = ScoreCounter.Instance.ScoreCountDict["CoinBonus"];
            int timeBonus = ScoreCounter.Instance.ScoreCountDict["TimeBonus"];
            int totalScoreBonus = coinBonus + timeBonus;
            int totalScore = ScoreManager.Instance.ScoreCountProperty.Value;
            coinBonusValueText.text = coinBonus.ToString();
            timeBonusValueText.text = timeBonus.ToString();
            totalScoreBonusValueText.text = totalScoreBonus.ToString();
            totalScoreValueText.text = totalScore.ToString();
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
