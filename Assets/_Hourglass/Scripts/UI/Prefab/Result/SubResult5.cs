using _Hourglass.Scripts.Core.System.Counter;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult5 : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private TextMeshProUGUI normalCoinValueText;
        [SerializeField] private TextMeshProUGUI manyCoinValueText;
        [SerializeField] private TextMeshProUGUI abundantCoinValueText;
       // [SerializeField] private TextMeshProUGUI totalCoinValueText;
        [SerializeField] private TextMeshProUGUI removeValueText;
        [SerializeField] private TextMeshProUGUI timeValueText;
        [SerializeField] private TextMeshProUGUI speedUpValueText;
        [SerializeField] private TextMeshProUGUI powerUpValueText;
        [SerializeField] private TextMeshProUGUI bombValueText;
        [SerializeField] private TextMeshProUGUI scoreBonusValueText;
        [SerializeField] private TextMeshProUGUI healthValueText;
        [SerializeField] private TextMeshProUGUI totalItemValueText;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // .Value を明示的に指定して文字列に変換する
            int normalCoin = ItemGetCounter.Instance.NormalCoinItemGetCountProperty.Value;
            int manyCoin = ItemGetCounter.Instance.ManyCoinItemGetCountProperty.Value;
            int abundantCoin = ItemGetCounter.Instance.AbundantCoinItemGetCountProperty.Value;
            //int totalCoin = normalCoin + manyCoin + abundantCoin;
            int remove = ItemGetCounter.Instance.RemoveObjectItemGetCountProperty.Value;
            int time = ItemGetCounter.Instance.TimeItemGetCountProperty.Value;
            int speedUp = ItemGetCounter.Instance.SpeedUpItemGetCountProperty.Value;
            int powerUp = ItemGetCounter.Instance.PowerUpItemGetCountProperty.Value;
            int bomb = ItemGetCounter.Instance.BombItemGetCountProperty.Value;
            int score = ItemGetCounter.Instance.ScoreBonusItemGetCountProperty.Value;
            int health = ItemGetCounter.Instance.HealthItemGetCountProperty.Value;
            int totalItem = normalCoin + manyCoin + abundantCoin + remove + time + speedUp + powerUp + bomb + score +  health;
            normalCoinValueText.text = normalCoin.ToString();
            manyCoinValueText.text = manyCoin.ToString();
            abundantCoinValueText.text = abundantCoin.ToString();
           // totalCoinValueText.text = totalCoin.ToString();
            removeValueText.text = remove.ToString();
            timeValueText.text = time.ToString();
            speedUpValueText.text = speedUp.ToString();
            powerUpValueText.text = powerUp.ToString();
            bombValueText.text = bomb.ToString();
            scoreBonusValueText.text = score.ToString();
            healthValueText.text = health.ToString();
            totalItemValueText.text = totalItem.ToString();
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
