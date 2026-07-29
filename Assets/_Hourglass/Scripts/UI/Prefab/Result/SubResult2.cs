using _Hourglass.Scripts.Core.System.Counter;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult2 : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private TextMeshProUGUI destructibleValueText;
        [SerializeField] private TextMeshProUGUI toughValueText;
        [SerializeField] private TextMeshProUGUI swampValueText;
        [SerializeField] private TextMeshProUGUI lavaValueText;
        [SerializeField] private TextMeshProUGUI luckyValueText;
        [SerializeField] private TextMeshProUGUI totalBlockValueText;
        [SerializeField] private TextMeshProUGUI walkingValueText;
        [SerializeField] private TextMeshProUGUI flyingValueText;
        [SerializeField] private TextMeshProUGUI totalEnemyValueText;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // .Value を明示的に指定して文字列に変換する
            int destructible = BlockDestroyCountManager.Instance.DestructibleBlockDestroyCountProperty.Value;
            int tough = BlockDestroyCountManager.Instance.ToughBlockDestroyCountProperty.Value;
            int swamp = BlockDestroyCountManager.Instance.SwampBlockDestroyCountProperty.Value;
            int lava = BlockDestroyCountManager.Instance.SpikeBlockDestroyCountProperty.Value;
            int lucky = BlockDestroyCountManager.Instance.LuckyBlockDestroyCountProperty.Value;
            int totalBlock = destructible + tough + swamp + lava;
            destructibleValueText.text = destructible.ToString();
            toughValueText.text = tough.ToString();
            swampValueText.text = swamp.ToString();
            lavaValueText.text = lava.ToString();
            luckyValueText.text = lucky.ToString();
            totalBlockValueText.text = totalBlock.ToString();

            int walking = KillCountManager.Instance.WalkingEnemyKillCount.Value;
            int flying = KillCountManager.Instance.FlyingEnemyKillCount.Value;
            int totalEnemy = walking + flying;
            walkingValueText.text = walking.ToString();
            flyingValueText.text = flying.ToString();
            totalEnemyValueText.text = totalEnemy.ToString();
        }
        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
