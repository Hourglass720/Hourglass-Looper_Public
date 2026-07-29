using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase
{
    public class DestructibleObjectBase : SpawnedObjectBase
    {
        //[SerializeField] protected LotteryHandler lotteryHandler;
        
        //[SerializeField] private int pointValue;
        protected float CurrentHealth;
        public float healthMax = 1;

        [SerializeField] protected SpawnObjectDataTable itemDataTable;
        
        [Header("ドロップ設定")]
        [SerializeField] protected float normalDropChance = 10;
        
        // これがONの時だけドロップ判定を行う
        // ドロップする確率
        
        //public GameObject luckyMark;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Start()
        {
            base.Start();
            CurrentHealth = healthMax;
        }

        // Update is called once per frame
        protected virtual void Update()
        {
        
        }
        
        public virtual void FixedUpdate()
        {
            
        }
        
        public virtual void OnTriggerEnter2D(Collider2D other) // 2Dの場合は OnTriggerEnter2D
        {
            if (other.CompareTag("PlayerAttack"))
            {
                // (1) 衝突相手のタグが「PlayerAttack」であるかを確認
                AttackBase attackBase = other.GetComponent<AttackBase>();

                if (attackBase != null)
                {
                    // --- ダメージ処理 ---
                    float damageAmount = attackBase.GetDamageValue();
                    TakeDamage(damageAmount);

                    // (2) ★★★ 最重要: 攻撃オブジェクトのヒット後処理を呼び出す ★★★
                    // これにより、攻撃の種類（パンチか魔法弾か）に応じた処理が実行される
                    attackBase.OnHitObject();
                }
            }
        }
    
        // ダメージ処理の関数（前の回答で定義したもの）
        protected virtual void TakeDamage(float amount)
        {
            CurrentHealth -= amount;
            //Debug.Log(gameObject.name + " がダメージを受けました。残りHP: " + currentHealth);
        
            if (CurrentHealth <= 0)
            {
                DestroySelf();
            }
        }
    
        protected override void DestroySelf()
        {
            base.DestroySelf();
            if(smokePrefab != null) Instantiate(smokePrefab,transform.position, Quaternion.identity);
        }

        protected virtual void DropItem()
        {
            
        }
        
        // // スポナーから呼び出して、座標をセットしてもらう関数
        // public void SetGridPosition(Vector2Int pos)
        // {
        //     _myGridPos = pos;
        //     Debug.Log($"私は座標 {pos} に設置されました！");
        // }
        
        
        
        // protected void SpawnItem()
        // {
        //     if (spawnPrefab != null)
        //     {
        //         Vector2 spawnPos = (Vector2)transform.position + spawnOffset;
        //         Instantiate(spawnPrefab, spawnPos, Quaternion.identity);
        //     }
        // }
    }
}
