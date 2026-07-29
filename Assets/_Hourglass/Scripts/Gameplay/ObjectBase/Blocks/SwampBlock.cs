using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Gameplay.Player;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Blocks
{
    // BlockBaseを継承しているため、他のブロックとの共通ロジックがあるかもしれません
    public class SwampBlock : BlockBase
    {
        //物理的な衝突（OnCollisionEnter2D）を検知します
        public void OnCollisionStay2D(Collision2D collision) // 引数名を 'collision' に変更
        {   
            // ログメッセージを衝突イベントに合わせて修正
            Debug.Log("SwampBlock OnCollisionEnter2D: Player Enter");
            
            // 衝突相手の GameObject からコンポーネントを取得
            // ⚠️ collision.gameObject に対して GetComponent を呼び出すのが正しい
            PlayerMoveController player = collision.gameObject.GetComponent<PlayerMoveController>();
            
            if (player != null)
            {
                // 接触している間、毎FixedUpdate、プレイヤーに「触れているよ」と通知
                player.NotifySwampContact(); 
            }            
        }
        
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddSwampBlockSpawnCount();
        }
        
        protected override void DestroySelf()
        {
            base.DestroySelf();
            BlockDestroyCountManager.Instance.AddSwampBlockDestroyCount();
        }
        
        // 物理的な衝突（OnCollisionExit2D）が終了した瞬間に検知します
        // ⚠️ OnTriggerExit2D ではなく OnCollisionExit2D に修正し、引数を合わせます
        // void OnCollisionExit2D(Collision2D collision)
        // {
        //     Debug.Log("SwampBlock OnCollisionEnter2D: Player Enter");
        //     // 衝突相手の GameObject からコンポーネントを取得
        //     PlayerMoveController playerMoveController = collision.gameObject.GetComponent<PlayerMoveController>();
        //     
        //     if (playerMoveController != null)
        //     {
        //         // プレイヤーが検出された場合
        //         
        //         // 沼から抜けたので、状態を解除します
        //         // プレイヤー側のロジックで IsGrounded のチェックが行われるのが望ましいですが、
        //         // 一旦ここでは単純に状態を解除します。
        //         playerMoveController.isSink = false;
        //         
        //         // 補足：
        //         // 元コードにあった `if (!playerMoveController.IsGrounded)` のチェックは、
        //         // OnCollisionExit2D の中で行うのではなく、
        //         // プレイヤーの動きを制御している PlayerMoveController 側で管理するのが理想的です。
        //         // 例： SetSunkStatus(false) が呼ばれたときに、プレイヤーが空中にいるなら
        //         //     「沼状態」を解除する代わりに「落下状態」に移行するなど。
        //     }
        // }
        
        // BlockBase のコンフリクトや未使用のメソッドはコメントアウトを維持しました
        // void Start()
        // {
        //
        // }
        //
        // void Update()
        // {
        //
        // }
    }
}
