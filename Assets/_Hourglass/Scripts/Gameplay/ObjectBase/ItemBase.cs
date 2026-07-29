using _Hourglass.Scripts.Gameplay.Player;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase
{
    public class ItemBase : SpawnedObjectBase
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        // void Start()
        // {
        //
        // }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        void OnTriggerStay2D(Collider2D other) // 2Dの場合は OnTriggerEnter2D
        {
            if (other.CompareTag("Player"))
            {
                // (1) 衝突相手のタグが「PlayerAttack」であるかを確認
                PlayerMoveController playerMoveController = other.GetComponent<PlayerMoveController>();

                if (playerMoveController != null)
                {
                    // --- ダメージ処理 ---
                    //int damageAmount = attackBase.GetDamageValue();
                    OnCollected();

                    // (2) ★★★ 最重要: 攻撃オブジェクトのヒット後処理を呼び出す ★★★
                    // これにより、攻撃の種類（パンチか魔法弾か）に応じた処理が実行される
                    //attackBase.OnHitObject();
                }
            }
        }
        
        // ダメージ処理の関数（前の回答で定義したもの）
        protected virtual void OnCollected()
        {
            //currentHealth -= amount;
            //Debug.Log(gameObject.name + " がダメージを受けました。残りHP: " + currentHealth);
        
            // if (currentHealth <= 0)
            // {
                RemoveFromGrid();
                DestroySelf();
            //}
        }
    
        // protected virtual void DestroySelf()
        // {
        //     ObjectGridManager.Instance.ClearGrid(_myGridPos.x, _myGridPos.y);
        //     // ... 死亡処理 ...
        //     Destroy(gameObject);
        // }
        //
        // public void SetGridPosition(Vector2Int pos)
        // {
        //     _myGridPos = pos;
        //     Debug.Log($"私は座標 {pos} に設置されました！");
        // }
    }
}
