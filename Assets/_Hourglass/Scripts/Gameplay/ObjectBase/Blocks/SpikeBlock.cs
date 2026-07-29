using _Hourglass.Scripts.Core.System.Counter;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Blocks
{
    public class SpikeBlock : BlockBase
    {
        [Header("DamageValues")]
        [SerializeField] private int hpDamage = 0;
        public int HpDamage => hpDamage;
        [SerializeField] private int healthReduction = 0;
        public int HealthReduction => healthReduction;
        [SerializeField] private int coinReward = 0;
        public int CoinReward => coinReward;
        
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddSpikeBlockSpawnCount();
        }
        
        protected override void DestroySelf()
        {
            base.DestroySelf();
            BlockDestroyCountManager.Instance.AddSpikeBlockDestroyCount();
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        // void Start()
        // {
        //
        // }
        //
        // // Update is called once per frame
        // void Update()
        // {
        //
        // }
    }
}
