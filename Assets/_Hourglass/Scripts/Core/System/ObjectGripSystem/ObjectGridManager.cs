using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using _Hourglass.Scripts.Gameplay;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace _Hourglass.Scripts.Core.System.ObjectGripSystem
{
    public class ObjectGridManager : MonoBehaviour
    {
        public static ObjectGridManager Instance { get; private set; }
        
        [Header("Grid Settings")]
        public int width = 24;
        public int height = 15;
        public float cellSize = 0.5f;
        
        [SerializeField] private Tilemap obstacleTilemap;
        [SerializeField] private GameObject player;
        [SerializeField] private AddObjectManager addObjectManager;
        [SerializeField] private ObjectSpawner objectSpawner;

        // オブジェクトの実体を管理する配列
        private GridCell[,] _grid;
        public GridCell[,] Grid=> _grid;

        // グリッドの「左下隅」の座標
        private Vector3 _originPosition;

        void Awake()
        {
            // シーンに1つだけであることを保証する
            if (Instance == null)
            {
                Instance = this;
                //InitializeGrid(); // グリッドの初期化（new GridCellなど）
            }
            else
            {
                Destroy(gameObject);
            }
            // 2. 原点(0,0,0)がグリッドの中心になるように左下の開始地点を計算
            // 24 / 2 = 12.0, 15 / 2 = 7.5 ずらす
            _originPosition = new Vector2(-(width * cellSize) / 2,-(height * cellSize) / 2f);
            
            // 1. 配列の初期化
            _grid = new GridCell[width, height];

            // 配列の中身（Cellオブジェクト）を生成
            for (int x = 0; x < width; x++) {
                for (int y = 0; y < height; y++) {
                    _grid[x, y] = new GridCell();
                }
            }
            SyncTilemap(obstacleTilemap);
        }

        // --- ワールド座標(マウス位置など)をグリッドの添え字(x, y)に変換 ---
        public Vector2Int WorldToGrid(Vector2 worldPos)
        {
            // 原点からの相対位置を計算
            float localX = worldPos.x - _originPosition.x;
            float localY = worldPos.y - _originPosition.y;

            int x = Mathf.FloorToInt(localX / cellSize);
            int y = Mathf.FloorToInt(localY / cellSize);

            return new Vector2Int(x, y);
        }

        // --- グリッドの添え字(x, y)をワールド座標(中心位置)に変換 ---
        public Vector2 GridToWorld(int x, int y)
        {
            // x + 0.5f することで、マスの「角」ではなく「中心」の座標にする
            float posX = (x + 0.5f) * cellSize + _originPosition.x;
            float posY = (y + 0.5f) * cellSize + _originPosition.y;

            return new Vector2(posX,posY);
        }
        
        public void SyncTilemap(Tilemap tilemap)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // グリッド座標をTilemapの座標（Vector3Int）に変換
                    Vector3 worldPos = GridToWorld(x, y);
                    Vector3Int tilePos = tilemap.WorldToCell(worldPos);

                    // その場所にタイルがあるかチェック
                    if (tilemap.HasTile(tilePos))
                    {
                        // タイルがあったら「設置不可」としてマーク
                        _grid[x, y].isPlacementDisabled = true;
                        //Debug.Log($"TilePos: {tilePos}, grid: {x},{y}");
                    }
                }
            }
        }

        // --- 指定したマスにオブジェクトがあるかチェック ---
        public bool CanPlaceObject(int x, int y)
        {
            if (x >= 0 && x < width && y >= 0 && y < height)
            {
                return _grid[x, y].CanPlace;
            }
            return false; // 範囲外は「置けない」として扱う
        }

        // --- データの登録と削除 ---
        public void ReserveObject(int x, int y,SpawnObjectData data)
        {
            if (_grid[x, y].isBlocked)
            {
                ClearGrid(x, y);
            }
            _grid[x, y].objectData = data;
            _grid[x, y].isReserved = true;
        }
        public void SetObject(int x, int y,GameObject obj,SpawnObjectData data)
        {
            _grid[x, y].objectData = data;
            _grid[x, y].spawnedInstance = obj;
            _grid[x, y].isReserved = false;
            /*if(data.type != ObjectType.Enemy)*/ _grid[x, y].isBlocked = true;
        }
        public void ClearGrid(int x, int y)
        {   
            if(_grid[x, y].spawnedInstance != null) objectSpawner.ClearForOverwriteObject(_grid[x, y].spawnedInstance);// _grid[x, y] = null; ← これをやってしまうと、箱そのものが消えてしまう！
            _grid[x, y].objectData = null;        // 中身を空にする
            _grid[x, y].spawnedInstance = null;
            _grid[x, y].isBlocked = false;       // 設置禁止を解除する
        }
        
        public void ExecuteEventClearance(ObjectType targetType)
        {
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (Grid[x, y].objectData != null)
                    {
                        // 3. イベントの対象タイプ（例：アイテムだけ）と一致したら消す
                        if (Grid[x, y].objectData.type == targetType)
                        {
                            RemoveByGrid(x, y);
                        }
                    }
                }
            }
        }

        private void RemoveByGrid(int x, int y)
        {
            objectSpawner.CleanupInstance(_grid[x, y].spawnedInstance);
            ClearGrid(x, y);
        }

// void ではなく async UniTask に変更
        public void SetPlayerArea()
        {
            Vector3 playerWorldPos = player.transform.position;
            Vector2Int gridPos = WorldToGrid(playerWorldPos);

            if (CanPlaceObject(gridPos.x, gridPos.y))
            {
                // ここで終わるまで待機（await）する
                for (int i = -1; i <= 1; i++)
                {
                    for (int j = -1; j <= 1; j++)
                    {
                        Vector2Int playerAreaPos = new Vector2Int(gridPos.x + i, gridPos.y + j);
                        if (CanPlaceObject(playerAreaPos.x, playerAreaPos.y))
                        {
                            _grid[playerAreaPos.x, playerAreaPos.y].isPlayerArea = true;
                
                            // もし「1マスずつパパパッと演出を入れたい」なら、ここで待てる
                            // await UniTask.Delay(50); // 50ミリ秒待機
                        }
                    }
                }
                // ここに到達するのは SetPlayerAreaAsync が全部終わった後
                Debug.Log("プレイヤーエリアの指定が完了しました！");
            }
            // ループが終わったら自動的に「完了」として呼び出し元に戻る
            //await UniTask.Yield(); // 1フレーム待つ（必要なければ消してもOK）
        }

        public void ClearPlayerArea()
        {
            for (int x = 0; x < width; x++) {
                for (int y = 0; y < height; y++) {
                    _grid[x,y].isPlayerArea = false;
                }
            }
        }

        public List<Vector2Int> GetAvailableCells(int min,int max)
        {
            List<Vector2Int> availableList = new List<Vector2Int>();

            for (int x = 0; x < width; x++)
            {
                for (int y = min; y <= max; y++)
                {
                    // グリッドの状態をチェック
                    if (CanPlaceObject(x,y))
                    {
                        availableList.Add(new Vector2Int(x, y));
                    }
                }
            }
            return availableList; // スポナーに「封筒」を渡す
        }
    

        // --- デバッグ用：エディタ上にグリッド線を表示 ---
        // private void OnDrawGizmos()
        // {
        //     // Awakeの前でもプレビューできるように計算
        //     Vector2 previewOrigin = new Vector2(-(width * cellSize) / 2f, -(height * cellSize) / 2f);
        //     //デバッグ用の補助表示
        //     Gizmos.color = Color.cyan;
        //
        //     for (int x = 0; x <= width; x++)
        //     {
        //         Vector2 start = previewOrigin + new Vector2(x * cellSize, 0);
        //         Vector2 end = start + new Vector2(0,height * cellSize);
        //         Gizmos.DrawLine(start, end);
        //     }
        //     for (int y = 0; y <= height; y++)
        //     {
        //         Vector2 start = previewOrigin + new Vector2(0, y * cellSize);
        //         Vector2 end = start + new Vector2(width * cellSize, 0);
        //         Gizmos.DrawLine(start, end);
        //     }
        // }
        
        private void OnDrawGizmos()
        {
            // 実行中（grid配列が生成された後）のみ描画する
            if (_grid == null) return;

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // 状態によって色を分ける
                    if (_grid[x, y].isBlocked)
                    {
                        // タイルマップや障害物でふさがっている場所は「赤」
                        Gizmos.color = new Color(1, 0, 0, 0.5f); 
                    }
                    else if (_grid[x, y].objectData != null)
                    {
                        // すでにオブジェクトが置かれている場所は「黄」
                        Gizmos.color = new Color(1, 1, 0, 0.5f);
                    }
                    else
                    {
                        // 何もなくて置ける場所は「青」
                        Gizmos.color = new Color(0, 0, 1, 0.2f);
                    }

                    if (_grid[x, y].isPlayerArea)
                    {
                        Gizmos.color = new Color(0, 1, 1, 0.2f);
                    }
                    // マスの中心座標を取得して、四角を描画
                    Vector3 center = GridToWorld(x, y);
                    Gizmos.DrawCube(center, new Vector3(cellSize * 0.9f, cellSize * 0.9f, 0.1f)); 
                    // ※3Dの場合は new Vector3(cellSize * 0.9f, 0.1f, cellSize * 0.9f) にしてください
                }
            }
        }
    }
}
