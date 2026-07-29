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
        [SerializeField] private GameFlowManager gameFlowManager;
        [SerializeField] private EventManager eventManager;
        [SerializeField] private ObjectGridManager objectGridManager;
        [SerializeField] private AddObjectManager addObjectManager;
        //[SerializeField] private LotteryHandler lotteryHandler;
        [SerializeField] private GameObject player;
        
        [SerializeField] private SpawnObjectData flagData;
        // private GameObject _flagItem1;
        // private GameObject _flagItem2;
        // private GameObject _flagItem3;
       //[SerializeField] private List<GameObject> objList = new List<GameObject>();
       
        [SerializeField] private SpawnObjectDataTable itemDataTable;
        [SerializeField] private SpawnObjectDataTable blockDataTable;
        [SerializeField] private SpawnObjectDataTable enemyDataTable;
        
        //[SerializeField] private List<SpawnObjectData> itemDatas = new List<SpawnObjectData>();
        // [SerializeField] private List<SpawnObjectData> blockDatas = new List<SpawnObjectData>();
        // [SerializeField] private List<SpawnObjectData> enemyDatas = new List<SpawnObjectData>();
        
        private List<SpawnObjectData> _objectSpawnCandidates = new List<SpawnObjectData>();
        //private List<(SpawnObjectData data, Vector2Int pos)> _reservationList = new();

        //private int _objPrefabNumber;
        private int _objectSpawnCount;
        private int _itemSpawnCount;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        void Awake()
        {
            
            _objectSpawnCandidates.Clear();
            // 各カテゴリのリストを順番に合体させていく
            //_allSpawnCandidates.AddRange(itemDatas);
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
            //_objPrefabNumber = 0;
            // gameFlowManager.CurrentState.Where(value => value == GameFlowManager.GameState.Playing).Subscribe(_ =>
            //     {
            //         SpawnRoutineAsync();
            //     })
            //     .AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
            //HandleMouseClick();

            //ChangePrefabInput();
        }
        
        // public void HandleMouseClick()
        // {
        //     // 1. 左クリックを検知
        //     if (Input.GetMouseButtonDown(0))
        //     {
        //         // 2. マウスのスクリーン座標をワールド座標に変換
        //         // ※2Dの場合は Camera.main.ScreenToWorldPoint(Input.mousePosition)
        //         // ※3Dの場合は Raycast を使うのが一般的です
        //         Vector3 mouseWorldPos = GetMouseWorldPosition();
        //
        //         // 3. ワールド座標を配列のインデックス (x, y) に変換
        //         Vector2Int gridPos = objectGridManager.WorldToGrid(mouseWorldPos);
        //
        //         // 4. そのマスが範囲内、かつ設置可能かチェック
        //         if (objectGridManager.CanPlaceObject(gridPos.x, gridPos.y))
        //         {
        //             // 5. 配置処理を実行
        //             PlaceObjectAt(gridPos.x, gridPos.y,objList[_objPrefabNumber]);
        //         }
        //     }
        // }
        
        // private void PlaceObjectAt(int x, int y,GameObject prefab)
        // {
        //     // 配置したいプレハブを取得（例: 選択中の家具など）
        //    // GameObject prefab = objList[_objPrefabNumber];
        //
        //     // ワールド座標の「中心」を計算
        //     Vector3 spawnPos = objectGridManager.GridToWorld(x, y);
        //
        //     // 実際に生成
        //     GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);
        //
        //     // 【重要】GridManagerの配列に情報を格納する
        //     objectGridManager.SetObject(x, y);
        // }
        
        // private Vector3 GetMouseWorldPosition()
        // {
        //     Vector3 mousePos = Input.mousePosition;
        //     mousePos.z = 10f; 
        //
        //     if (Camera.main != null)
        //     {
        //         return Camera.main.ScreenToWorldPoint(mousePos);
        //     }
        //     else
        //     {
        //         // 修正ポイント：Vector3型として正しく返す
        //         return Vector3.zero; 
        //     }
        // }
        //
        // private void ChangePrefabInput()
        // {
        //     if (Input.GetKeyDown(KeyCode.UpArrow))
        //     {
        //         TryChangePrefabNumber(-1);
        //     }
        //     else if (Input.GetKeyDown(KeyCode.DownArrow))
        //     {
        //         TryChangePrefabNumber(1);
        //     }
        // }

        // public bool TryChangePrefabNumber(int amount)
        // {
        //     // 1. まずは計算後の値を仮で作る
        //     int nextObjPrefabNumber = _objPrefabNumber + amount;
        //
        //     // 2. 値が範囲内に収まるように「補正」する
        //     // 0 から healthMax の間に収める
        //     int clampedNextObjPrefabNumber = Mathf.Clamp(nextObjPrefabNumber, 0,objList.Count-1);
        //
        //     // 3. もし現在の値と全く変わらない（既に満タンで回復、既に0でダメージなど）なら
        //     // 処理失敗として返すこともできる
        //     if (Mathf.Approximately(_objPrefabNumber,clampedNextObjPrefabNumber))
        //     {
        //         return false;
        //     }
        //
        //     // 4. 反映させる
        //     _objPrefabNumber = clampedNextObjPrefabNumber;
        //     return true;
        // }
        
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
            
            // for (x = 0; x < objectGridManager.width; x++)
            // {
            //     for (y = min; y <= max; y++)
            //     {
            //         if (objectGridManager.CanPlaceObject(x, y))
            //         {
            //             isAnySpotAvailable = true; // 旗を立てる
            //
            //             // --- ここで本来の生成処理（ClearForOverwriteなど）を行う ---
            //             // ExecuteSpawn(x, y); 
            //         }
            //     }
            // }
            // if (availableCells.Count > 0)
            // {
            //         Vector2Int pos = availableCells[Random.Range(0, availableCells.Count)];
            //         x = pos.x;
            //         y = pos.y;
            // }
            // else
            // {
            while(!isSuccess)
            {  
                x = Random.Range(0,objectGridManager.width-1);
                y = Random.Range(min,max);
                isSuccess = !objectGridManager.Grid[x,y].isPlayerArea && !objectGridManager.Grid[x,y].isPlacementDisabled;
            }
            // }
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
            // for (x = 0; x < objectGridManager.width; x++)
            // {
            //     for (y = 0; y < objectGridManager.height; y++)
            //     {
            //         if (objectGridManager.CanPlaceObject(x, y))
            //         {
            //             isAnySpotAvailable = true; // 旗を立てる
            //
            //             // --- ここで本来の生成処理（ClearForOverwriteなど）を行う ---
            //             // ExecuteSpawn(x, y); 
            //         }
            //     }
            // }
            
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
        
        // public SpawnObjectData Lottery(List<SpawnObjectData> spawnObjects)
        // {
        //     // 1. 全体の合計値を計算する（範囲の最大値を決める）
        //     int totalWeight = 0;
        //     foreach (var candidate in spawnObjects)
        //     {
        //         totalWeight += candidate.spawnWeight;
        //     }
        //
        //     // 2. 0から合計値の間でランダムな数字を出す（サイコロを振る）
        //     int randomValue = Random.Range(0, totalWeight);
        //
        //     // 3. どの範囲に入っているかチェックする
        //     int currentRangeMax = 0;
        //     foreach (var candidate in spawnObjects)
        //     {
        //         // 現在のチェック範囲を更新
        //         // 例：1つ目が10なら、0〜10が範囲
        //         // 　　2つ目が20なら、10〜30が範囲
        //         currentRangeMax += candidate.spawnWeight;
        //
        //         if (randomValue < currentRangeMax)
        //         {
        //             // 出た数字がこの範囲内なら、このオブジェクトに決定！
        //             return candidate;
        //         }
        //     }
        //
        //     return null;
        // }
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
        
        private  void PlaceObjectAtAsync(int x, int y)
        {
            // 配置したいプレハブを取得（例: 選択中の家具など）
            // GameObject prefab = objList[_objPrefabNumber];

            SpawnObjectData spawnData = objectGridManager.Grid[x, y].objectData;
            // ワールド座標の「中心」を計算
            Vector3 spawnPos = objectGridManager.GridToWorld(x, y);
            // 実際に生成
            GameObject spawnObj = Instantiate(spawnData.prefab, spawnPos, Quaternion.identity);
    
            // 4. 安全にコンポーネントを取得して設定
            if (spawnObj.TryGetComponent<SpawnedObjectBase>(out var spawnedBase))
            {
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
        
        

        
        // private void ReserveSpawnObj(int x, int y,SpawnObjectData data)
        // {
        //     _reservationList.Add((flagData, new Vector2Int(x, y)));
        //     objectGridManager.ReserveObject(x,y,data);
        // }
        
        // foreach (var res in _reservationList)
        // {
        //     // data の中に入っている prefab を取り出して生成！
        //     Instantiate(res.data.prefab, GridToWorld(res.pos), Quaternion.identity);
        // }
    }
}
