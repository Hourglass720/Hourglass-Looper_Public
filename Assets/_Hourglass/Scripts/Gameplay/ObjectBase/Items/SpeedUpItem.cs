using _Hourglass.Scripts.Core.System.Counter;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Items
{
    public class SpeedUpItem : ItemBase
    {
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddSpeedUpItemSpawnCount();
        }
        
        public override void GetDroppedObjectCount()
        {
            ItemDropCountManager.Instance.AddSpeedUpItemDropCount();
        }
        protected override void DestroySelf()
        {
            base.DestroySelf();
            ItemGetCounter.Instance.AddSpeedUpItemGetCount();
        }
    }
}
