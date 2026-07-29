using _Hourglass.Scripts.Core.System.Counter;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult4 : MonoBehaviour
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
            int normalCoin = ItemDropCountManager.Instance.NormalCoinItemDropCountProperty.Value;
            int manyCoin = ItemDropCountManager.Instance.ManayCoinItemDropCountProperty.Value;
            int abundantCoin = ItemDropCountManager.Instance.AbundantCoinItemDropCountProperty.Value;
            int remove = ItemDropCountManager.Instance.RemoveObjectItemDropCountProperty.Value;
            int time = ItemDropCountManager.Instance.TimeItemDropCountProperty.Value;
            int speedUp = ItemDropCountManager.Instance.SpeedUpItemDropCountProperty.Value;
            int powerUp = ItemDropCountManager.Instance.PowerUpItemProperty.Value;
            int bomb = ItemDropCountManager.Instance.BombItemDropCountProperty.Value;
            int score = ItemDropCountManager.Instance.ScoreBonusItemDropCountProperty.Value;
            int health = ItemDropCountManager.Instance.HealthItemProperty.Value;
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
