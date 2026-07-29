using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Gameplay.Player;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Blocks
{
    public class IceBlock : BlockBase
    {
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddIceBlockSpawnCount();
        }
        //物理的な衝突（OnCollisionEnter2D）を検知します
        public void OnCollisionStay2D(Collision2D collision) // 引数名を 'collision' に変更
        {   
            // ログメッセージを衝突イベントに合わせて修正
            Debug.Log("IceBlock OnCollisionEnter2D: Player Enter");
            
            // 衝突相手の GameObject からコンポーネントを取得
            // ⚠️ collision.gameObject に対して GetComponent を呼び出すのが正しい
            PlayerMoveController player = collision.gameObject.GetComponent<PlayerMoveController>();
            
            if (player != null)
            {
                // 接触している間、毎FixedUpdate、プレイヤーに「触れているよ」と通知
                player.NotifyIceContact(); 
            }            
        }
        
        protected override void DestroySelf()
        {
            base.DestroySelf();
            BlockDestroyCountManager.Instance.AddIceBlockDestroyCount();
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        // void Start()
        // {
        //
        // }
        //
        // // Update is called once per frame
        // void Update()
        // {
        //
        // }
        // public override void OnTriggerEnter2D(Collider2D other)
        // {
        //     PlayerMoveController playerMoveController = other.GetComponent<PlayerMoveController>();
        //     if (playerMoveController != null)
        //     {
        //         playerMoveController.IsOnIce = true;
        //     }
        //     base.OnTriggerEnter2D(other);
        // }
        // void OnTriggerExit2D(Collider2D other)
        // {
        //     PlayerMoveController playerMoveController = other.GetComponent<PlayerMoveController>();
        //     if (playerMoveController != null)
        //     {
        //         playerMoveController.IsOnIce = false;
        //     }
        // }
    }
}
