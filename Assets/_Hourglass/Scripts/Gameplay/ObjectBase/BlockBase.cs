using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Core.System.ObjectGripSystem;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase
{
    public class BlockBase : DestructibleObjectBase
    {
        [SerializeField] private GameObject luckyMark;

        [SerializeField] private float luckyChance = 10;
        private bool _isLucky = false;

        protected override void Start()
        {
            SetupLuckyMode(luckyChance);
            base.Start();
            EventManager.Instance.OnGameEventObservable.Where(_ => !_isLucky).Subscribe(_ =>
                {
                    SetupLuckyMode(luckyChance);
                })
            .AddTo(this);
        }

        public void SetupLuckyMode(float chance)
        {
                Debug.Log("SetupLuckyMode");
                // まずは抽選

                _isLucky = Random.Range(0f, 100f) <= chance;

                // --- 見た目の更新処理 ---
                // 既存の子（古いマーク）を掃除
                foreach (Transform child in transform)
                {
                    // 指定したタグがついている子だけを削除
                    if (child.CompareTag("LuckyMark"))
                    {
                        Destroy(child.gameObject);
                    }
                }

                // ラッキーに決定したなら、マークを生成
                if (_isLucky)
                {
                    Instantiate(luckyMark, transform);
                    ObjectSpawnCounter.Instance.AddLuckyBlockSpawnCount();
                }
        }

        protected override void DestroySelf()
        {
            base.DestroySelf();
            
            if (destroySe != null)
            {
                AudioManager.Instance.PlaySe(destroySe);
            }
            else
            {
                AudioManager.Instance.PlayDefaultDestroyBlockSe();
            }
        // プロパティのおかげで、ここでの条件式は常に一つで済む
            float roll = Random.Range(0f, 100f);
            
            if (roll <= FinalDropChance)
            {
                Debug.Log(_isLucky ? "ラッキー確定ドロップ！" : "通常確率でドロップ成功！");
                DropItem();
            }
            else
            {
                RemoveFromGrid();
            }
        }

        private float FinalDropChance
        {
            get
            {
                // ラッキーなら問答無用で100、そうでなければ通常確率を返す
                if (_isLucky)
                {
                    BlockDestroyCountManager.Instance.AddLuckyBlockDestroyCount();
                    return 100f;
                }
                return normalDropChance;
            }
        }

        protected override void DropItem()
        {
            // 1. 抽選
            SpawnObjectData itemData = LotteryHandler.Lottery(itemDataTable.spawnObjectDataList);
    
            if (itemData != null && itemData.prefab != null)
            { 
                
                // 2. 生成（名前を実体らしく spawnedItem に変更）
                GameObject spawnedItem = Instantiate(itemData.prefab, transform.position, Quaternion.identity);
        
                // 3. 生成されたオブジェクトにグリッド位置を教え込む
                // ※ GetComponent の型名は、SetGridPosition を持っているクラス名に合わせてください
                var spawnedScript = spawnedItem.GetComponent<SpawnedObjectBase>(); 
                if (spawnedScript != null)
                {
                    spawnedScript.SetGridPosition(MyGridPos);
                    spawnedScript.objectName  = itemData.objectName;
                    spawnedScript.GetDroppedObjectCount();
                }

                // 4. グリッドマネージャーに登録
                ObjectGridManager.Instance.SetObject(MyGridPos.x, MyGridPos.y, spawnedItem, itemData);
                Destroy(gameObject);
            }
        }

        public virtual void Feature()
        {
            
        }
    }
}
