using UnityEngine;

namespace _Hourglass.Scripts.Core.System.ScriptableObject
{
    public enum ObjectType
    {
        Block,
        Enemy,
        Item
    }
    [CreateAssetMenu(fileName = "SpawnObjectData", menuName = "Scriptable Objects/SpawnObjectData")]
    public class SpawnObjectData : UnityEngine.ScriptableObject
    {
        public string objectName;
        public GameObject prefab;

        [Header("出現設定")]
        [Tooltip("数値が高いほど出やすくなる（重み付け抽選用）")]
        public int spawnWeight;
        
        // インスペクターで選べるようになる
        public ObjectType type;

        // [Header("個数増加の設定")]
        // public float minCountStep = 0.05f;
        // public float maxCountStep = 0.1f;
    }
}
