using _Hourglass.Scripts.Core.System.Counter;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Enemies
{
    public class WalkingEnemy : EnemyBase
    {
        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddWalkingEnemySpawnCount();
        }
        
        // Update is called once per frame
        public override void FixedUpdate()
        {
            // 崖センサーなど、他のチェックもここに追加できます
            if ((enemyGroundChecker != null && enemyGroundChecker.IsGrounded && enemyToeSensor != null && enemyToeSensor.IsToeGrounded == false) || enemyWallSensor != null && enemyWallSensor.IsWalled)
            {
                    // 呼び出す時は、シンプルにメソッド名と引数（もしあれば）を書きます
                    // ★壁に当たっているため、進行方向を反転させる★
                    FlipDirection();
            }

            // 方向転換後、または壁に当たっていない場合に移動を実行
            Move();
        }

        public override void Move()
        {
            // 現在の進行方向 (direction) と速度 (moveSpeed) を掛け合わせる
            float horizontalMovement = direction * moveSpeed;

            // Rigidbody2Dの速度を直接設定して移動させる
            // Y軸速度はそのまま保持するか、0にする
            Rb.linearVelocity = new Vector2(horizontalMovement, Rb.linearVelocity.y);
        }
        
        protected override void DestroySelf()
        {
            base.DestroySelf();
            KillCountManager.Instance.AddWalkingEnemyKillCount();
        }
    }
}
