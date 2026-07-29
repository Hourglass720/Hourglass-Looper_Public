using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Enemies.EnemySensor
{
    public class EnemyGroundChecker : MonoBehaviour
    {
        private EnemyBase _enemyBase;
        private Collider2D _collider; // 親オブジェクトのコライダー
        private BoxCollider2D _boxCol;
        private LayerMask _groundLayer;        
        private bool _isGrounded;
        
        // --- インスペクタ設定 ---
        public float checkOffset = -0f; // レイの始点をコライダーの中心からどれだけ前方にずらすか
        public string groundLayerName = "Block";
        public float checkDistance = 0.05f;

        // 外部（EnemyBase）から状態を取得するためのプロパティ
        public bool IsGrounded => _isGrounded; 

        void Start()
        {
            // 1. 同じオブジェクトから EnemyBase と Collider2D を取得
            _enemyBase = GetComponent<EnemyBase>();
            _collider = GetComponent<Collider2D>();
            _boxCol = GetComponent<BoxCollider2D>();
            
            // 親のメインコライダーを取得
            
            if (_enemyBase == null || _collider == null)
            {
                 Debug.LogError("EnemyBase または Collider2D が見つかりません。", this);
                 return;
            }
            
            // 2. LayerMask の初期化 (ロジックはそのまま)
            int layerIndex = LayerMask.NameToLayer(groundLayerName);
            if (layerIndex != -1)
            {
                _groundLayer = 1 << layerIndex;
            }
            else
            {
                 Debug.LogError($"指定されたレイヤー名が見つかりません: {groundLayerName}", this);
            }
        }

        void FixedUpdate()
        {
            CheckForWall();
            // ★ FlipDirection() は引き続き EnemyBase 側で呼び出します ★
        }

        private void CheckForWall()
        {
            // 敵の進行方向 (EnemyBaseが公開していると仮定)
            float direction = _enemyBase.direction; 
            
            float radius = (_boxCol != null) ? _boxCol.edgeRadius : 0f;
            
            // 1. レイキャストの始点: 親のコライダーの中心からオフセット
            
            // X座標: コライダーの中心 + (オフセット * 進行方向)
            float startX = _collider.bounds.center.x;
            
            // Y座標: コライダーの中心 (高さは体の真ん中とする)
            float startY = _collider.bounds.min.y + checkOffset - radius;
            
            Vector2 startPoint = new Vector2(startX, startY);
            
            // 2. レイキャストの方向
            Vector2 directionVector = new Vector2(0,-1); 

            // 3. レイキャストを発射
            Collider2D hit = Physics2D.OverlapCircle(startPoint, checkDistance, _groundLayer);

            // 4. 判定
            _isGrounded = (hit != null);

            // デバッグ表示
            //Debug.DrawRay(startPoint, directionVector * checkDistance, _isWalled ? Color.blue : Color.yellow);
        }
    }
}
