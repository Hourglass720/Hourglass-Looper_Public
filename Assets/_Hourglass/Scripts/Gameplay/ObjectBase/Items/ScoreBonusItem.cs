using _Hourglass.Scripts.Core.System.Counter;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Items
{
    public class ScoreBonusItem : ItemBase
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        // Update is called once per frame
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddScoreBonusItemSpawnCount();
        }
        
        public override void GetDroppedObjectCount()
        {
            ItemDropCountManager.Instance.AddScoreBonusItemDropCount();
        }
        protected override void DestroySelf()
        {
            base.DestroySelf();
            ItemGetCounter.Instance.AddScoreBonusItemGetCount();
        }
    }
}
