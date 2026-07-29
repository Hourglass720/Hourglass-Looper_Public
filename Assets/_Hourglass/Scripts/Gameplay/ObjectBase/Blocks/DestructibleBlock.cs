using _Hourglass.Scripts.Core.System.Counter;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Blocks
{
    public class DestructibleBlock : BlockBase
    {
        // // Start is called once before the first execution of Update after the MonoBehaviour is created
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddDestructibleBlockSpawnCount();
        }
        //
        // // Update is called once per frame
        // void Update()
        // {
        //
        // }
        protected override void DestroySelf()
        {
            base.DestroySelf();
            BlockDestroyCountManager.Instance.AddDestructibleBlockDestroyCount();
        }
    }
}
