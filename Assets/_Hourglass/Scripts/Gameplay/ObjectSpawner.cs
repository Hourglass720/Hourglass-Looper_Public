using System.Collections.Generic;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.ObjectGripSystem;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UniRx;
using UnityEngine;
using UnityEngine.PlayerLoop;

namespace _Hourglass.Scripts.Gameplay
{
    public class ObjectSpawner : MonoBehaviour
    {
        public static ObjectSpawner Instance { get; private set; }

        [SerializeField] private GameFlowManager gameFlowManager;
        [SerializeField] private EventManager eventManager;
        [SerializeField] private ObjectGridManager objectGridManager;
        [SerializeField] private AddObjectManager addObjectManager;
        [SerializeField] private GameObject player;

        [SerializeField] private SpawnObjectData flagData;

        [SerializeField] private SpawnObjectDataTable itemDataTable;
        [SerializeField] private SpawnObjectDataTable blockDataTable;
        [SerializeField] private SpawnObjectDataTable enemyDataTable;

        private List<SpawnObjectData> _objectSpawnCandidates = new List<SpawnObjectData>();

        private int _objectSpawnCount;
        private int _itemSpawnCount;

        void Awake()
        {
            Instance = this;
            _objectSpawnCandidates.Clear();
            // 各カテゴリのリストを順番に合体させていく
            _objectSpawnCandidates.AddRange(blockDataTable.spawnObjectDataList);
            _objectSpawnCandidates.AddRange(enemyDataTable.spawnObjectDataList);
            
            eventManager.OnGameSetUpObservable.Subscribe( _ =>
            {
                GridSpawnRoutine();
            })
            .AddTo(this);
            eventManager.OnGameEventObservable.Subscribe(_ =>
            { 
                ObjectSpawnRoutine();
            })
                .AddTo(this);
            
        }
        void Start()
        {
        }

        // Update is called once per frame
        void Update()
        {
        }

        public void GridSpawnRoutine()
        {
            objectGridManager.SetPlayerArea();
            objectGridManager.ExecuteEventClearance(ObjectType.Item);
            ReserveSpawnProcess(addObjectManager.AddObjectCountProperty.Value,_objectSpawnCandidates);
            ReserveSpawnProcess(addObjectManager.AddItemCountProperty.Value,itemDataTable.spawnObjectDataList);
            if (eventManager.IsEvenModeProperty.Value)
            {
                ReserveFlagItem(4, 6);
                ReserveFlagItem(8, 10);
                ReserveFlagItem(12, 14);
            }
            else
            {
                ReserveFlagItem(0, 2);
                ReserveFlagItem(4, 6);
                ReserveFlagItem(8, 10);
            }
        }

        public void ObjectSpawnRoutine()
        {
            ExecuteSpawn();
            objectGridManager.ClearPlayerArea();
            addObjectManager.CalculateAddObjectCount();
        }

        private void ReserveFlagItem(int min,int max)
        {
            bool isSuccess = false;
            int x = 0;
            int y = 0;
            List<Vector2Int> availableCells = objectGridManager.GetAvailableCells(min,max);

            while(!isSuccess)
            {
                x = Random.Range(0,objectGridManager.width-1);
                y = Random.Range(min,max);
                isSuccess = !objectGridManager.Grid[x,y].isPlayerArea && !objectGridManager.Grid[x,y].isPlacementDisabled;
            }
            objectGridManager.ReserveObject(x,y,flagData);
        }

        public void ReserveSpawnProcess(int spawnCount,List<SpawnObjectData> spawnProcess)
        {
            Debug.Log(addObjectManager.AddObjectCountProperty.Value);
            for (int i = 0; i < spawnCount; i++)
            {
                ReserveSpawnObject(spawnProcess);
            }
        }

        public void ReserveSpawnObject(List<SpawnObjectData> spawnProcess)
        {
            bool isSuccess = false;
            SpawnObjectData objData = LotteryHandler.Lottery(spawnProcess);
            int x = 0;
            int y = 0;
            List<Vector2Int> availableCells = objectGridManager.GetAvailableCells(0,objectGridManager.height-1);

            if (availableCells.Count > 0)
            {
                    Vector2Int pos = availableCells[Random.Range(0, availableCells.Count)];
                    x = pos.x;
                    y = pos.y;
            }
            else
            {
                while(!isSuccess)
                {  
                    x = Random.Range(0,objectGridManager.width);
                    y = Random.Range(0,objectGridManager.height);
                    isSuccess = !objectGridManager.Grid[x,y].isPlayerArea && !objectGridManager.Grid[x,y].isPlacementDisabled;
                }
            }
            objectGridManager.ReserveObject(x,y,objData);
        }
        
        public void ExecuteSpawn()
        {
            for (int x = 0; x < objectGridManager.width; x++) {
                for (int y = 0; y < objectGridManager.height; y++) {
                    if (objectGridManager.Grid[x, y].isReserved && objectGridManager.Grid[x, y].objectData != null)
                    {
                        PlaceObjectAtAsync(x, y);
                    }
                }
            }
        }
        
        // セーブデータの名前から、生成に使うデータを探す
        public SpawnObjectData FindDataByName(string objectName)
        {
            if (flagData != null && flagData.objectName == objectName) return flagData;
            foreach (var table in new[] { blockDataTable, enemyDataTable, itemDataTable })
            {
                foreach (var data in table.spawnObjectDataList)
                {
                    if (data.objectName == objectName) return data;
                }
            }
            return null;
        }

        // セーブからの再開用。予約を挟まず、指定のマスにそのまま生成する
        public void RestoreObject(int x, int y, SpawnObjectData data)
        {
            objectGridManager.ReserveObject(x, y, data);
            PlaceObjectAtAsync(x, y, true);
        }

        private  void PlaceObjectAtAsync(int x, int y, bool fromSave = false)
        {
            SpawnObjectData spawnData = objectGridManager.Grid[x, y].objectData;
            // ワールド座標の「中心」を計算
            Vector3 spawnPos = objectGridManager.GridToWorld(x, y);
            // 実際に生成
            GameObject spawnObj = Instantiate(spawnData.prefab, spawnPos, Quaternion.identity);
    
            // 4. 安全にコンポーネントを取得して設定
            if (spawnObj.TryGetComponent<SpawnedObjectBase>(out var spawnedBase))
            {
                spawnedBase.IsRestoredFromSave = fromSave;
                spawnedBase.objectName = spawnData.objectName;
                spawnedBase.SetGridPosition(new Vector2Int(x, y));
                spawnedBase.GetSpawnedObjectCount();
            }
            else
            {
                Debug.LogError($"{spawnData.prefab.name} に SpawnedObjectBase がついていません！");
            }

            // 5. GridManagerの情報を更新
            objectGridManager.SetObject(x, y, spawnObj, spawnData);
        }
        
        // 2. グリッドマネージャーが掃除した時（煙）
        public void CleanupInstance(GameObject obj)
        {
            var cleanObj =  obj.GetComponent<SpawnedObjectBase>();
            if(cleanObj != null)  cleanObj.ExecuteGridDestructionProcess();
        }
        
        public void ClearForOverwriteObject(GameObject obj)
        {
            Destroy(obj);
        }
    }
}
