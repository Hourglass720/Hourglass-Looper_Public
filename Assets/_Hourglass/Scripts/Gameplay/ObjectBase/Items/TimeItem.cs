using _Hourglass.Scripts.Core.System.Counter;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Items
{
    public class TimeItem : ItemBase
    {
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddTimeItemSpawnCount();
        }
        
        public override void GetDroppedObjectCount()
        {
            ItemDropCountManager.Instance.AddTimeBonusItemDropCount();
        }
        protected override void DestroySelf()
        {
            base.DestroySelf();
            ItemGetCounter.Instance.AddTimeItemGetCount();
        }
    }
}
