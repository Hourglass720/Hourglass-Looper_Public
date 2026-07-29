using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using _Hourglass.Scripts.Gameplay.ObjectBase.Enemies.EnemySensor;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase
{
    public class EnemyBase : DestructibleObjectBase
    {
        //public int currentHealth=1;
        public float moveSpeed=1;
        public float direction=1;
        
        protected Rigidbody2D Rb;
        protected Collider2D MainCollider;
        
        public EnemyWallSensor enemyWallSensor;
        public EnemyToeSensor  enemyToeSensor;
        public EnemyGroundChecker enemyGroundChecker;
        
        // 内部では変更できるが、外からは読み取り専用
        [Header("DamageValues")]
        [SerializeField] private int hpDamage = 0;
        public int HpDamage => hpDamage;
        [SerializeField] private int healthReduction = 0;
        public int HealthReduction => healthReduction;
        [SerializeField] private int coinPenalty = 0;
        public int CoinPenalty => coinPenalty;

        public string attackTag = "attack";
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        protected override void Start()
        {   
            base.Start();
            enemyWallSensor = GetComponent<EnemyWallSensor>();
            enemyToeSensor = GetComponent<EnemyToeSensor>();
            enemyGroundChecker = GetComponent<EnemyGroundChecker>();
            
            Rb = GetComponent<Rigidbody2D>();
            MainCollider = GetComponent<Collider2D>();
            
            moveSpeed = 1;
            direction = 1;
        }

        // Update is called once per frame
        protected override void Update()
        {
            
        }
        
        public override void FixedUpdate()
        {
            
        }

//         protected override void DetermineIfDropping()
//         {
//             DropChance = 5f;
//             float randomValue = Random.Range(0f, 100f);
//             if (randomValue <= DropChance)
//             { // アイテムを出す処理
//                 IsItemDropMode = true;
// //                GameObject child = Instantiate(luckyMark, parentTransform);
//                 //SpawnObjectData objData = lotteryHandler.Lottery(itemDataTable.spawnObjectDataList);
//             }
//             else
//             {
//                 IsItemDropMode = false;
//             }
//         }

        public virtual void Move()
        {
            
        }
        
        // 敵のColliderが他のColliderと接触した時に呼ばれる
        // void OnTriggerStay2D(Collider2D other) // 2Dの場合は OnTriggerEnter2D
        // {
        //     if (other.CompareTag("PlayerAttack"))
        //     {
        //         // (1) 衝突相手のタグが「PlayerAttack」であるかを確認
        //         AttackBase attackBase = other.GetComponent<AttackBase>();
        //
        //         if (attackBase != null)
        //         {
        //             // --- ダメージ処理 ---
        //             int damageAmount = attackBase.GetDamageValue();
        //             TakeDamage(damageAmount);
        //
        //             // (2) ★★★ 最重要: 攻撃オブジェクトのヒット後処理を呼び出す ★★★
        //             // これにより、攻撃の種類（パンチか魔法弾か）に応じた処理が実行される
        //             attackBase.OnHitObject();
        //         }
        //     }
        // }
        //
        // // ダメージ処理の関数（前の回答で定義したもの）
        // protected virtual void TakeDamage(int amount)
        // {
        //     currentHealth -= amount;
        //     //Debug.Log(gameObject.name + " がダメージを受けました。残りHP: " + currentHealth);
        //
        //     if (currentHealth <= 0)
        //     {
        //         Die();
        //     }
        // }
        //
        // protected virtual void Die()
        // {
        //     // ... 死亡処理 ...
        //     Destroy(gameObject);
        // }

        protected override void DestroySelf()
        {
            base.DestroySelf();
            // プロパティのおかげで、ここでの条件式は常に一つで済む
            
            if (destroySe != null)
            {
                AudioManager.Instance.PlaySe(destroySe);
            }
            else
            {
                AudioManager.Instance.PlayDefaultKillEnemySe();
            }
            float roll = Random.Range(0f, 100f);
        
            if (roll <= normalDropChance)
            {
                DropItem();
            }
            RemoveFromGrid();
        }

        protected override void DropItem()
        {
            // 1. 抽選
            SpawnObjectData itemData = LotteryHandler.Lottery(itemDataTable.spawnObjectDataList);

            if (itemData != null && itemData.prefab != null)
            {
                // 2. 生成（名前を実体らしく spawnedItem に変更）
                GameObject spawnedItem = Instantiate(itemData.prefab, transform.position, Quaternion.identity);
                var spawnedScript = spawnedItem.GetComponent<SpawnedObjectBase>(); 
                if (spawnedScript != null)
                {
                    spawnedScript.objectName  = itemData.objectName;
                    spawnedScript.GetDroppedObjectCount();
                }
            }
        }

        public virtual void FlipDirection()
        {
            // 進行方向と見た目を反転させるロジック
            direction *= -1;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
