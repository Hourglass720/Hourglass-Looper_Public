using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class ScoreCounter : MonoBehaviour
    {
        public static ScoreCounter Instance { get; private set; }
        public  Dictionary<string, int> ScoreCountDict = new Dictionary<string, int>();

        [SerializeField] private SpawnObjectDataTable blockData;
        [SerializeField] private SpawnObjectDataTable enemyData;
        [SerializeField] private SpawnObjectDataTable itemData;
        private List<SpawnObjectData> _allObjectDataList = new List<SpawnObjectData>();
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
            _allObjectDataList.AddRange(blockData.spawnObjectDataList);
            _allObjectDataList.AddRange(enemyData.spawnObjectDataList);
            _allObjectDataList.AddRange(itemData.spawnObjectDataList);
            for (int i = 0; i < _allObjectDataList.Count; i++)
            {
                string objectName = _allObjectDataList[i].objectName;

                // すでに Dictionary に登録されていないか確認
                ScoreCountDict.TryAdd(objectName, 0);
            }
            ScoreCountDict.TryAdd("FlagItem", 0);
            ScoreCountDict.TryAdd("CoinBonus", 0);
            ScoreCountDict.TryAdd("TimeBonus", 0);
            ScoreCountDict.TryAdd("LapBonus", 0);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
