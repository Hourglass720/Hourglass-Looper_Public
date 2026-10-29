using System;
using System.Collections.Generic;
using UnityEngine;

namespace _Hourglass.Scripts.Unility
{
    // 「セーブして終了」で保存する、プレイ途中の状態
    [Serializable]
    public class SaveData
    {
        public int version = 1;

        // --- 進行 ---
        public int lap;
        public int score;

        // --- 体力 ---
        public float health;        // HealthManager（ハート）
        public float hp;            // HpManager（砂時計）
        public float dpsRate;       // HpManager の現在の減少速度

        // --- 追加数（AddObjectManager） ---
        public float addMinCount;
        public float addMaxCount;
        public int nextAddObjectCount;  // 次のLap用
        public int nextAddItemCount;    // 次のLap用

        // --- 所持品 ---
        public int flagStock;
        public int coinStock;
        public int removeObjectStock;
        public bool hasBombItem;

        // --- プレイヤー ---
        public Vector2 playerPosition;

        // --- 盤面（置かれているマスだけ） ---
        public List<CellSave> cells = new List<CellSave>();

        // --- リザルト内訳用のカウンター全般 ---
        public List<IntEntry> counters = new List<IntEntry>();
    }

    [Serializable]
    public class CellSave
    {
        public int x;
        public int y;
        public string objectName;   // SpawnObjectData.objectName
    }

    // JsonUtility は Dictionary を扱えないので、キーと値のリストにする
    [Serializable]
    public class IntEntry
    {
        public string key;
        public int value;
    }
}
