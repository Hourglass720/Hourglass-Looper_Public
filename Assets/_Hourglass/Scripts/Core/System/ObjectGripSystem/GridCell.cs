using _Hourglass.Scripts.Core.System.ScriptableObject;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.ObjectGripSystem
{
    [global::System.Serializable] // インスペクターで見やすくするため
    public class GridCell
    {
        public SpawnObjectData objectData;
        public GameObject spawnedInstance;// 置かれているオブジェクト（なければnull）
        public bool isPlacementDisabled;
        public bool isReserved;
        public bool isBlocked;             // オブジェクトがなくても「通行・設置不可」ならtrue
        public bool isPlayerArea;
        //public bool isItemDropMode;

        // 設置可能かどうかを判定する便利なプロパティ
        public bool CanPlace => !isBlocked && !isReserved && !isPlacementDisabled && !isPlayerArea/* && installedObject == null*/;
    }
}
