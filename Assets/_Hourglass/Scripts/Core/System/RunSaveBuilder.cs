using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Core.System.HP;
using _Hourglass.Scripts.Core.System.ObjectGripSystem;
using _Hourglass.Scripts.Gameplay.Player;
using _Hourglass.Scripts.Unility;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    // 今のゲーム状態を SaveData に詰める
    public static class RunSaveBuilder
    {
        // セーブできるのは「Playing の定常状態」だけ
        // 準備中（予約済みで未生成のマスがある）や開始演出中は不可
        public static bool CanSave()
        {
            if (GameFlowManager.Instance == null || EventManager.Instance == null) return false;
            if (GameFlowManager.Instance.CurrentState.Value != GameFlowManager.GameState.Playing) return false;
            if (EventManager.Instance.EventStatus.Value != EventState.Playing) return false;
            if (EventManager.Instance.IsPreparingEvent.Value) return false;
            return true;
        }

        // 現在の状態をセーブする。セーブできない状況なら何もせず false
        public static bool TrySaveCurrentRun()
        {
            if (!CanSave()) return false;

            var data = Build();
            GameConfig.SaveRun(data);
            Debug.Log($"セーブしました: {JsonUtility.ToJson(data)}");
            return true;
        }

        public static SaveData Build()
        {
            var data = new SaveData();

            data.lap = LapManager.Instance.LapCountProperty.Value;
            data.score = ScoreManager.Instance.ScoreCountProperty.Value;

            data.health = HealthManager.Instance.HealthCountProperty.Value;
            data.hp = HpManager.Instance.HpCountProperty.Value;
            data.dpsRate = HpManager.Instance.CurrentDpsRateProperty.Value;

            var addObject = AddObjectManager.Instance;
            data.addMinCount = addObject.CurrentMinCountRaw;
            data.addMaxCount = addObject.CurrentMaxCountRaw;
            data.nextAddObjectCount = addObject.AddObjectCountProperty.Value;
            data.nextAddItemCount = addObject.AddItemCountProperty.Value;

            var itemStatus = ItemStatusManager.Instance;
            data.flagStock = FlagManager.Instance.FlagItemStockProperty.Value;
            data.coinStock = itemStatus.CoinItemStockProperty.Value;
            data.removeObjectStock = itemStatus.RemoveObjectItemStockProperty.Value;
            data.hasBombItem = itemStatus.HasBombItemProperty.Value;

            var player = UnityEngine.Object.FindFirstObjectByType<PlayerMoveController>();
            if (player != null) data.playerPosition = player.transform.position;

            // 置かれているマスだけ（予約だけのマスは isBlocked が false なので入らない）
            var grid = ObjectGridManager.Instance;
            for (int x = 0; x < grid.width; x++)
            {
                for (int y = 0; y < grid.height; y++)
                {
                    var cell = grid.Grid[x, y];
                    if (!cell.isBlocked || cell.objectData == null) continue;
                    data.cells.Add(new CellSave { x = x, y = y, objectName = cell.objectData.objectName });
                }
            }

            foreach (var counter in GetCounters())
            {
                counter.Export(data.counters);
            }

            return data;
        }

        // 書き出し・書き戻しの対象にするカウンター
        public static List<ISaveCounter> GetCounters()
        {
            var list = new List<ISaveCounter>();
            if (ScoreCounter.Instance != null) list.Add(ScoreCounter.Instance);
            if (PlayerDamageCount.Instance != null) list.Add(PlayerDamageCount.Instance);
            if (BlockDestroyCountManager.Instance != null) list.Add(BlockDestroyCountManager.Instance);
            if (KillCountManager.Instance != null) list.Add(KillCountManager.Instance);
            if (ItemDropCountManager.Instance != null) list.Add(ItemDropCountManager.Instance);
            if (ItemGetCounter.Instance != null) list.Add(ItemGetCounter.Instance);
            if (ObjectSpawnCounter.Instance != null) list.Add(ObjectSpawnCounter.Instance);
            if (PlayerActionTracker.Instance != null) list.Add(PlayerActionTracker.Instance);
            return list;
        }
    }
}
