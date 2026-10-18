using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.ScriptableObject;
using _Hourglass.Scripts.Gameplay.ObjectBase.Enemies.EnemySensor;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase
{
    public class EnemyBase : DestructibleObjectBase
    {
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

        public virtual void Move()
        {

        }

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
