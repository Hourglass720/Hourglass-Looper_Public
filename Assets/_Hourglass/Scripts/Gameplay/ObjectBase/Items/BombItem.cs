using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Items
{
    public class BombItem : ItemBase
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        // Update is called once per frame
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddBombItemSpawnCount();
        }
        
        public override void GetDroppedObjectCount()
        {
            ItemDropCountManager.Instance.AddBombItemDropCount();
        }
        protected override void DestroySelf()
        {
            base.DestroySelf();
            ItemGetCounter.Instance.AddBombItemGetCount();
        }
    }
}
