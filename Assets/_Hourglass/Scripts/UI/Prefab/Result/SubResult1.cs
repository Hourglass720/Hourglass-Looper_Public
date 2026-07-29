using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Gameplay.ObjectBase.Blocks;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult1 : MonoBehaviour
    {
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
                int destructible = ObjectSpawnCounter.Instance.DestructibleBlockSpawnCountProperty.Value;
                int tough = ObjectSpawnCounter.Instance.ToughBlockSpawnCountProperty.Value;
                int swamp = ObjectSpawnCounter.Instance.SwampBlockSpawnCountProperty.Value;
                int lava = ObjectSpawnCounter.Instance.SpikeBlockSpawnCountProperty.Value;
                int lucky = ObjectSpawnCounter.Instance.LuckyBlockSpawnCountProperty.Value;
                int totalBlock = destructible + tough + swamp + lava;
                destructibleValueText.text = destructible.ToString();
                toughValueText.text = tough.ToString();
                swampValueText.text = swamp.ToString();
                lavaValueText.text = lava.ToString();
                luckyValueText.text = lucky.ToString();
                totalBlockValueText.text = totalBlock.ToString();

                int walking = ObjectSpawnCounter.Instance.WalkingEnemySpawnCountProperty.Value;
                int flying = ObjectSpawnCounter.Instance.FlyingEnemySpawnCountProperty.Value;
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
