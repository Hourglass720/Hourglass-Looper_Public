using _Hourglass.Scripts.Core.System.Counter;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult3 : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private TextMeshProUGUI normalCoinValueText;
        [SerializeField] private TextMeshProUGUI manyCoinValueText;
        [SerializeField] private TextMeshProUGUI abundantCoinValueText;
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
            int normalCoin = ObjectSpawnCounter.Instance.NormalCoinItemSpawnCountProperty.Value;
            int manyCoin = ObjectSpawnCounter.Instance.ManyCoinItemSpawnCountProperty.Value;
            int abundantCoin = ObjectSpawnCounter.Instance.AbundantCoinItemSpawnCountProperty.Value;
            int remove = ObjectSpawnCounter.Instance.RemoveObjectItemSpawnCountProperty.Value;
            int time = ObjectSpawnCounter.Instance.TimeBonusItemSpawnCountProperty.Value;
            int speedUp = ObjectSpawnCounter.Instance.SwampBlockSpawnCountProperty.Value;
            int powerUp = ObjectSpawnCounter.Instance.PowerUpItemSpawnCountProperty.Value;
            int bomb = ObjectSpawnCounter.Instance.BombItemSpawnCountProperty.Value;
            int score = ObjectSpawnCounter.Instance.ScoreBonusItemSpawnCountProperty.Value;
            int health = ObjectSpawnCounter.Instance.HealthItemSpawnCountProperty.Value;
            int totalItem = normalCoin + manyCoin + abundantCoin + remove + time + speedUp + powerUp + bomb + score +  health;
            normalCoinValueText.text = normalCoin.ToString();
            manyCoinValueText.text = manyCoin.ToString();
            abundantCoinValueText.text = abundantCoin.ToString();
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
