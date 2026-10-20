using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using _Hourglass.Scripts.Unility;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Counter
{
    public class ScoreCounter : MonoBehaviour, ISaveCounter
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

        // 内訳は TryChangeScoreCount を通すと倍率が掛かるので、辞書へ直接書き戻す
        public void Export(List<IntEntry> list) => SaveCounterUtil.ExportDict("Score.", ScoreCountDict, list);
        public void Import(string key, int value) => SaveCounterUtil.ImportDict("Score.", ScoreCountDict, key, value);

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
