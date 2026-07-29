using System.Collections;
using System.Collections.Generic;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Core.System.HP;
using _Hourglass.Scripts.Core.System.TimeScale;
using _Hourglass.Scripts.Gameplay.ObjectBase;
using _Hourglass.Scripts.Gameplay.ObjectBase.Blocks;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.Player
{
    public class PlayerDamageManager : MonoBehaviour
    {
        [Header("Damage Setting")]
        private int _hpDamage;
        private int _healthReduction;
        private int _coinPenalty;
        
        public HpManager hpManager;
        public HealthManager healthManager;
        public ItemStatusManager itemStatusManager;
        
        public SpriteRenderer playerRenderer; // インスペクターでプレイヤーのSpriteRendererをセット
        public float invincibilityDuration = 1.0f; // 無敵時間（秒）
        public float flickerInterval = 0.1f;    // 点滅の間隔

        private bool _isInvincible = false;
        [SerializeField] AudioClip damageSe;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("DamageBlock"))
            {
                // 2. 敵のスクリプトから攻撃力を参照
                // 敵側に EnemyStatus などのスクリプトがあり、damage 変数がある想定
                SpikeBlock damageBlock = collision.gameObject.GetComponent<SpikeBlock>();
        
                if (damageBlock!= null)
                {
                    TakeDamage(damageBlock.HpDamage,damageBlock.HealthReduction,damageBlock.CoinReward,damageBlock.objectName);
                    // PlayerEnemyCollisionCount.Instance.AddDamageBlockCollisionCount();
                    // PlayerDamageCount.Instance.AddDamageBlockDamageCount(damageBlock.HealthReduction);
                    // 3. HealthManager（コア層）にアクセスしてダメージを伝える
                    // シングルトンなどの場合は HealthManager.Instance.TakeDamage(damageAmount);
                }
            }
        }
        
        private void OnTriggerStay2D(Collider2D other)
        {
            //Debug.Log("OnTriggerEnter2D");
            // 1. 当たった相手が「敵」タグを持っているか確認
            if (other.gameObject.CompareTag("Enemy"))
            {
                // 2. 敵のスクリプトから攻撃力を参照
                // 敵側に EnemyStatus などのスクリプトがあり、damage 変数がある想定
                EnemyBase enemy = other.gameObject.GetComponent<EnemyBase>();
                
                if (enemy!= null)
                {
                    TakeDamage(enemy.HpDamage,enemy.HealthReduction,enemy.CoinPenalty,enemy.objectName);
                    // 3. HealthManager（コア層）にアクセスしてダメージを伝える
                    // シングルトンなどの場合は HealthManager.Instance.TakeDamage(damageAmount);
                }
            }
        }
        
        public void TakeDamage(int hpDamage, int healthReduction, int coinPenalty,string objName)
        {
            if (_isInvincible) return; // 無敵中なら何もしない
            
            _hpDamage = hpDamage;
            _healthReduction = healthReduction;
            _coinPenalty = coinPenalty;
            
            hpManager.TryChangeHpCount(-_hpDamage);
            healthManager.TryChangeHealthCount(-_healthReduction);
            itemStatusManager.TryChangeCoinItemStock(-_coinPenalty);
            
            PlayerEnemyCollisionCount.Instance.CollisionDict.TryAdd(objName,0);
            PlayerDamageCount.Instance.DamageDict.TryAdd(objName, 0);
            PlayerEnemyCollisionCount.Instance.CollisionDict[objName] += 1;
            PlayerDamageCount.Instance.DamageDict[objName] += healthReduction;
            AudioManager.Instance.PlaySe(damageSe);
            // HPを減らす処理（HealthManagerに任せるならそちらを呼ぶ）
            //Debug.Log(damage + " のダメージを受けた！");
            // 無敵モード開始
            StartCoroutine(InvincibilityRoutine());
        }

        private IEnumerator InvincibilityRoutine()
        {
            _isInvincible = true;
            // 無敵時間の間、ループを回す
            float timer = 0;
            while (timer < invincibilityDuration)
            {
                // // SpriteRendererの表示・非表示を切り替える
                // playerRenderer.enabled = !playerRenderer.enabled;
                //
                // // 指定した秒数だけ待機
                //yield return new WaitForSeconds(flickerInterval);
                playerRenderer.color = new Color(1, 1, 1, 0.5f); 
                yield return CoroutineHelper.PauseAwareWait(flickerInterval);
                // 元に戻す
                playerRenderer.color = new Color(1, 1, 1, 1f);
                yield return CoroutineHelper.PauseAwareWait(flickerInterval);
                timer += flickerInterval*2;
            }
            
            // 最後に必ず表示状態にして、無敵を解除する
            playerRenderer.color = new Color(1, 1, 1, 1f);
            //playerRenderer.enabled = true;
            _isInvincible = false;
        }
    }
}
