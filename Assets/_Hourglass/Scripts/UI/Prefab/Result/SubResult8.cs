using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Counter;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult8 : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI destructibleValueText;
        [SerializeField] private TextMeshProUGUI toughValueText;
        [SerializeField] private TextMeshProUGUI swampValueText;
        [SerializeField] private TextMeshProUGUI lavaValueText;
        [SerializeField] private TextMeshProUGUI totalBlockValueText;
        [SerializeField] private TextMeshProUGUI walkingValueText;
        [SerializeField] private TextMeshProUGUI flyingValueText;
        [SerializeField] private TextMeshProUGUI totalEnemyValueText;
        [SerializeField] private TextMeshProUGUI totalItemValueText;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
                // .Value を明示的に指定して文字列に変換する
                int destructible = ScoreCounter.Instance.ScoreCountDict["DestructibleBlock"];
                int tough = ScoreCounter.Instance.ScoreCountDict["ToughBlock"];
                int swamp = ScoreCounter.Instance.ScoreCountDict["SwampBlock"];
                int lava = ScoreCounter.Instance.ScoreCountDict["LavaBlock"];
                int totalBlock = destructible + tough + swamp + lava;
                destructibleValueText.text = destructible.ToString();
                toughValueText.text = tough.ToString();
                swampValueText.text = swamp.ToString();
                lavaValueText.text = lava.ToString();
                totalBlockValueText.text = totalBlock.ToString();

                int walking = ScoreCounter.Instance.ScoreCountDict["Slime"];
                int flying = ScoreCounter.Instance.ScoreCountDict["Vulture"];
                int totalEnemy = walking + flying;
                walkingValueText.text = walking.ToString();
                flyingValueText.text = flying.ToString();
                totalEnemyValueText.text = totalEnemy.ToString();
                
                // .Value を明示的に指定して文字列に変換する
                int flag = ScoreCounter.Instance.ScoreCountDict["FlagItem"];
                int normalCoin = ScoreCounter.Instance.ScoreCountDict["NormalCoin"];
                int manyCoin = ScoreCounter.Instance.ScoreCountDict["ManyCoin"];
                int abundantCoin = ScoreCounter.Instance.ScoreCountDict["AbundantCoin"];
                int remove = ScoreCounter.Instance.ScoreCountDict["RemoveItem"];
                int time = ScoreCounter.Instance.ScoreCountDict["TimeItem"];
                int speedUp = ScoreCounter.Instance.ScoreCountDict["SpeedUpItem"];
                int powerUp = ScoreCounter.Instance.ScoreCountDict["PowerUpItem"];
                int bomb = ScoreCounter.Instance.ScoreCountDict["BombItem"];
                int score = ScoreCounter.Instance.ScoreCountDict["ScoreBonusItem"];
                int health = ScoreCounter.Instance.ScoreCountDict["HealthItem"];
                int totalItem = flag+ normalCoin + manyCoin + abundantCoin + remove + time + speedUp + powerUp + bomb + score +  health;
                totalItemValueText.text = totalItem.ToString();
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
