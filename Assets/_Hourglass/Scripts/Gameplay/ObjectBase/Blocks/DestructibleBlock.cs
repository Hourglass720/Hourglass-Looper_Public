using _Hourglass.Scripts.Core.System.Counter;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Blocks
{
    public class DestructibleBlock : BlockBase
    {
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddDestructibleBlockSpawnCount();
        }

        protected override void DestroySelf()
        {
            base.DestroySelf();
            BlockDestroyCountManager.Instance.AddDestructibleBlockDestroyCount();
        }
    }
}
