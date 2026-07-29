using _Hourglass.Scripts.Core.System.Counter;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Items
{
    public class CoinItem : ItemBase
    {
        [Header("CoinRewardValues")]
        [SerializeField] private int coinReward = 0;
        public int CoinReward => coinReward;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        // Update is called once per frame
        
        public override void GetSpawnedObjectCount()
        {
            if (objectName == "NormalCoin")
            {
                ObjectSpawnCounter.Instance.AddNormalCoinItemSpawnCount();
            }
            else if (objectName == "ManyCoin")
            {
                ObjectSpawnCounter.Instance.AddManyCoinItemSpawnCount();
            }
            else if (objectName == "AbundantCoin")
            {
                ObjectSpawnCounter.Instance.AddAbundantCoinItemSpawnCount();
            }
        }
        
        public override void GetDroppedObjectCount()
        {
            if (objectName == "NormalCoin")
            {
                ItemDropCountManager.Instance.AddNormalCoinItemDropCount();
            }
            else if (objectName == "ManyCoin")
            {
                ItemDropCountManager.Instance.AddManyCoinItemDropCount();
            }
            else if (objectName == "AbundantCoin")
            {
                ItemDropCountManager.Instance.AddAbundantCoinItemDropCount();
            }
        }
        
        protected override void DestroySelf()
        {
            base.DestroySelf();
            if(objectName == "NormalCoin")
            {
                ItemGetCounter.Instance.AddNormalCoinItemGetCount();
            }
            else if(objectName == "ManyCoin")
            {
                ItemGetCounter.Instance.AddManyCoinItemGetCount();
            }
            else if(objectName == "AbundantCoin")
            {
                ItemGetCounter.Instance.AddAbundantCoinItemGetCount();
            }
        }
    }
}
