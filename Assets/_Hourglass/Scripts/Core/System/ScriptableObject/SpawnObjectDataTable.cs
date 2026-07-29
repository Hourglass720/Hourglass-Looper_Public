using System.Collections.Generic;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.ScriptableObject
{
    [CreateAssetMenu(fileName = "SpawnObjectDataTable", menuName = "Scriptable Objects/SpawnObjectDataTable")]
    public class SpawnObjectDataTable : UnityEngine.ScriptableObject
    {
        public List<SpawnObjectData> spawnObjectDataList;
    }
}
