using _Hourglass.Scripts.Core.System.Counter;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Items
{
    public class HealthItem : ItemBase
    {
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddHealthItemSpawnCount();
        }
        
        public override void GetDroppedObjectCount()
        {
            ItemDropCountManager.Instance.AddHealthItemDropCount();
        }
        
        protected override void DestroySelf()
        {
            base.DestroySelf();
            ItemGetCounter.Instance.AddHealthItemGetCount();
        }
    }
}
