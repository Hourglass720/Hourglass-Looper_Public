using _Hourglass.Scripts.Core.System.HP;
using _Hourglass.Scripts.Gameplay;
using _Hourglass.Scripts.Gameplay.Player;
using _Hourglass.Scripts.Unility;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    // SaveData の中身を、ゲーム開始直後の状態に流し込む
    // 通常の開始（盤面の予約や HP の満タン化）は EventManager 側で行わせず、ここで代わりに作る
    public static class RunSaveRestorer
    {
        public static void Apply(SaveData data)
        {
            // 1. 盤面。生成するとスポーン数のカウンターが増えるので、カウンターの復元より先に行う
            var spawner = ObjectSpawner.Instance;
            foreach (var cell in data.cells)
            {
                var objectData = spawner.FindDataByName(cell.objectName);
                if (objectData == null)
                {
                    Debug.LogWarning($"セーブにあるオブジェクトが見つかりません: {cell.objectName}");
                    continue;
                }
                spawner.RestoreObject(cell.x, cell.y, objectData);
            }

            // 2. 進行と体力
            // Lap は BGM の速度切り替えにも使われる。Playing の BGM 再生より後なので順番は問題ない
            LapManager.Instance.AddLapCount(data.lap);
            ScoreManager.Instance.RestoreScore(data.score);
            HealthManager.Instance.RestoreHealth(data.health);

            // 3. 次のLap用の数と所持品
            AddObjectManager.Instance.RestoreCounts(
                data.addMinCount, data.addMaxCount, data.nextAddObjectCount, data.nextAddItemCount);
            FlagManager.Instance.TryChangeFlagItemStock(data.flagStock);
            ItemStatusManager.Instance.RestoreStock(data.coinStock, data.removeObjectStock, data.hasBombItem);

            // 4. プレイヤーの位置
            var player = UnityEngine.Object.FindFirstObjectByType<PlayerMoveController>();
            if (player != null) player.TeleportTo(data.playerPosition);

            // 5. リザルト用のカウンター（盤面の生成で増えた分を、保存値で上書きする）
            ImportCounters(data);

            // 6. 砂時計のHPは値だけ戻す（満タンのまま 3,2,1 を見せない）。
            // 減り始めるのは Playing になってからなので、EventManager.FinishResume が DecreaseHpMethod を呼ぶ
            HpManager.Instance.RestoreHp(data.hp, data.dpsRate);
        }

        // 生成したブロックは次のフレームの Start でもカウンターを増やす（ラッキーブロックの抽選）ので、
        // 演出のあと（Playing の直前）にもう一度呼んで保存値に合わせる
        public static void ImportCounters(SaveData data)
        {
            foreach (var counter in RunSaveBuilder.GetCounters())
            {
                foreach (var entry in data.counters)
                {
                    counter.Import(entry.key, entry.value);
                }
            }
        }
    }
}
