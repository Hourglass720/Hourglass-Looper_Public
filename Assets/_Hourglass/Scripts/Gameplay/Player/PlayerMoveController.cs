using System.Collections;
using System.Collections.Generic;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Core.System.HP;
using UniRx;
using Unity.VisualScripting;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.Player
{
    public partial class PlayerMoveController : MonoBehaviour
    {
        // アニメーターハッシュ (定数として定義)
        private static readonly int RunHash = Animator.StringToHash("run");
        private static readonly int JumpHash = Animator.StringToHash("jump");

        // --- 移動設定 ---
        [Header("Movement Settings")]
        private float _moveInput;
        public float moveSpeed = 5.0f;
        private float _direction = 1.0f;
        public float Direction => _direction;
        public float movementFactor = 1.0f;
        // 1に近いほど瞬時に最高速になり、0に近いほど動き出しがゆっくりになります
        public float groundAcceleration = 0.2f;
        [SerializeField] private float footstepFactor = 0.3f;
        private float _footstepTimer;
        private float _lastX;
        private float _traveledDist;
        private const float Threshold = 0.5f;
        [SerializeField] AudioClip footstepSe;

        // --- ジャンプ設定 ---
        [Header("Variable Jump Settings")]
        public float initialJumpForce = 50f; 
        public float holdForce = 10f;        
        public float maxJumpTime = 0.2f; 
        public float jumpFactor = 1.0f;
        private bool _isJumping;
        private float _jumpTimer;
        [SerializeField] AudioClip jumpSe;
        
        // --- 重力設定 ---
        [Header("Gravity Settings")] 
        public float fallFactor = 1f;
        
        // --- 地面判定設定 ---
        [Header("Ground Detection")]
        public Transform groundCheck;         
        public float checkRadius = 0.2f;      
        public LayerMask whatIsGround;
        
        // --- 沼上設定 ---
        [Header("Swamp Setting")]
        public bool HitSwamp { get; private set; }
        // 沼にハマっているかどうかを保持するフィールド
        [SerializeField] private bool isSunk = false; 
        // 外部から読み取り専用のプロパティ
        public bool IsSunk => isSunk;
        // 現在のフレームで沼ブロックと接触したかどうかのフラグ
        private bool _hitSwampThisFrame = false; 

        //public string swampTagName = "SwampBlock";
        
        // --- 氷上設定 ---
        [Header("Ice Settings")]
        // Lerp補間係数として使用 (高いほどレスポンスが速くなる)
        public float iceFactor = 0.5f; 
        [SerializeField]private bool isOnIce = false;
        public bool IsOnIce => isOnIce;
        private bool _hitIceThisFrame;
        
        // --- 状態プロパティ (外部参照用) ---
        public bool IsGrounded { get; private set; }
        //public string CurrentGroundTag { get; private set; } = "";
        public string HitTag { get; private set; } = "";
        
        // --- プライベート変数 ---
        private Rigidbody2D _rb;
        private Animator _animator;
        
        // ---パワーアップ設定---
        public ItemStatusManager itemStatusManager;
        private bool _isSpeedUp;
        [SerializeField] private float movePowerUpFactor;
        [SerializeField] private float jumpPowerUpFactor;
        
        // 不要なフィールド (jumpForce, IsOnIce, NormalDrag, IceDrag) は削除しました

        void Start()
        {
            _isSpeedUp = false;
            movePowerUpFactor = 1.0f;
            jumpPowerUpFactor = 1.0f;
            _lastX = transform.position.x;
            //_isInvincible = false;
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            //playerRenderer = GetComponent<SpriteRenderer>();
            
            itemStatusManager.IsSpeedUpItemActiveProperty.Subscribe(value =>
            {
                _isSpeedUp = value ? true : false;
            })
            .AddTo(this);
            // NOTE: Physics設定は変更しない。そのまま維持。
        }
        
        void Update()
        {
            // Playingでなければ、ここで処理を終了して入力を受け付けない
            if (GameFlowManager.Instance.CurrentState.Value != GameFlowManager.GameState.Playing) return;
            
            if (Time.timeScale <= 0) return;
            // Updateは入力受付に集中
            _moveInput = Input.GetAxisRaw("Horizontal");
            
            // ジャンプ開始の入力チェック
            if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W)) && IsGrounded)
            {
                _isJumping = true;
                _jumpTimer = 0f;
                ExecuteInitialJump();
            }

            // ジャンプの中断（キーを離した瞬間）
            if (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W))
            {
                _isJumping = false;
                _animator.SetBool(JumpHash, false); // アニメーションリセット
            }
        }
        
        void FixedUpdate()
        {
            HandleIsSunk();
            
            HandleIsOnIce();
            // 1. 状態の更新 (物理判定はFixedUpdateの最初に実行)
            UpdateGroundStatusAndTag();
            
            HandleMobilityFactor();
            
            // 2. 向きとアニメーションの制御
            HandleDirectionAndAnimation(_moveInput);
            
            // 3. 移動と摩擦の処理
            HandleMovementAndFriction(_moveInput);
            
            // 4. 可変ジャンプの継続処理
            HandleVariableJumpContinuation();

            HandleMovementStepSound(_moveInput);

            HandleDistanceCount();
        }

        // --- 補助メソッド ---

        private void HandleIsSunk()
        {
            if (isSunk && !_hitSwampThisFrame)
            {
                isSunk = false;
            }

            // フラグをリセットし、次のFixedUpdateに備える
            _hitSwampThisFrame = false;
        }
        
        private void HandleIsOnIce()
        {
            if (isOnIce && !_hitIceThisFrame)
            {
                isOnIce = false;
            }

            // フラグをリセットし、次のFixedUpdateに備える
            _hitIceThisFrame = false;
        }

        private void ExecuteInitialJump()
        {
            // 既存のY速度をリセットし、初期ジャンプ力を加える
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, 0f);
            PlayerActionTracker.Instance.AddPlayerJumpCount();
            AudioManager.Instance.PlaySe(jumpSe);
            _rb.AddForce(Vector2.up * (initialJumpForce * jumpFactor));
        }

        private void HandleDirectionAndAnimation(float moveInput)
        {
            if (moveInput != 0)
            { 
                _direction = Mathf.Sign(moveInput);
                // 向きを変える
                transform.localScale = new Vector3(_direction, transform.localScale.y, transform.localScale.z);
            }
            // 走行アニメーションを設定
            _animator.SetBool(RunHash, moveInput != 0);
        }

        private void HandleMovementAndFriction(float moveInput)
        {
            // float targetX = moveInput * moveSpeed;
            // float newVelocityY = _rb.linearVelocity.y * fallFactor;
            //
            // if (IsGrounded && isOnIce)
            // {
            //     // ★ 氷上ロジック (現状維持) ★
            //     float factor;
            //
            //     // 補間係数 factor を決定
            //     if (moveInput != 0)
            //     {
            //         factor = iceFactor; // 加速係数
            //     }
            //     else
            //     {
            //         factor = iceFactor / 2f; // 減速係数
            //     }
            //
            //     // Lerpで速度を更新
            //     float newVelocityX = Mathf.Lerp(
            //         _rb.linearVelocity.x,
            //         targetX,
            //         factor
            //     );
            //
            //     // 完全に停止させるための調整
            //     if (Mathf.Abs(newVelocityX) < 0.1f && moveInput == 0)
            //     {
            //         newVelocityX = 0f;
            //     }
            //
            //     _rb.linearVelocity = new Vector2(newVelocityX, newVelocityY);
            // }
            // else
            // {
            //     // ★ 通常の床・空中ロジック (現状維持) ★
            //     if (moveInput != 0)
            //     {
            //         // 入力あり: 即座に加速/移動
            //         _rb.linearVelocity = new Vector2(targetX * movementFactor, newVelocityY);
            //     }
            //     else
            //     {
            //         // 入力なし: 即座に停止
            //         _rb.linearVelocity = new Vector2(0f, newVelocityY);
            //     }
            // }
            float targetX = moveInput * moveSpeed * movementFactor;
            float newVelocityY = _rb.linearVelocity.y * fallFactor;
            float currentX = _rb.linearVelocity.x;

            // 1. 氷の上にいる場合（ここだけは滑る挙動を維持）
            if (IsGrounded && isOnIce)
            {
                float factor = (moveInput != 0) ? iceFactor : iceFactor / 2f;
                float newVelocityX = Mathf.Lerp(currentX, targetX, factor);
        
                if (Mathf.Abs(newVelocityX) < 0.1f && moveInput == 0) newVelocityX = 0f;
                _rb.linearVelocity = new Vector2(newVelocityX, newVelocityY);
            }
            // 2. 通常の地面、または空中
            else
            {
                if (moveInput != 0)
                {
                    // 加速中：groundAcceleration を使ってじわっと最高速へ
                    // これにより、空中でも「チョン押し」でわずかに動くことが可能になります
                    float newVelocityX = Mathf.Lerp(currentX, targetX, groundAcceleration);
                    _rb.linearVelocity = new Vector2(newVelocityX, newVelocityY);
                }
                else
                {
                    // 入力なし：即座に停止
                    // 空中でも指を離せばその場に垂直に落ちる、キレのある挙動になります
                    _rb.linearVelocity = new Vector2(0f, newVelocityY);
                }
            }
        }
        
        private void HandleVariableJumpContinuation()
        {
            // 可変ジャンプの継続処理 (ロジックは現状維持)
            if (_isJumping)
            {
                _jumpTimer += Time.fixedDeltaTime;

                // 最大ジャンプ時間に達したか、または Y軸速度が下がり始めたかチェック
                if (_jumpTimer < maxJumpTime && _rb.linearVelocity.y >= 0)
                {
                    _rb.AddForce(Vector2.up * (holdForce * jumpFactor));
                    _animator.SetBool(JumpHash, true);
                }
                else
                {
                    // 終了条件に達したらジャンプフラグをOFFにする
                    _isJumping = false;
                    _animator.SetBool(JumpHash, false);
                }
            }
        }

        private void UpdateGroundStatusAndTag()
        {
            // 地面に接触しているかどうかをチェックする関数 (ロジックは現状維持)
            Collider2D hitCollider = Physics2D.OverlapCircle(
                groundCheck.position,
                checkRadius,
                whatIsGround
            );

            if (hitCollider != null)
            {
                IsGrounded = true;
                // CurrentGroundTag = hitCollider.gameObject.tag;
                // // _isSunk = hitCollider.gameObject.CompareTag(swampTagName);
            }
            else
            {
                IsGrounded = false;
                // CurrentGroundTag = "";
            }
        }

        private void HandleMovementStepSound(float moveInput)
        {
            // moveInputのベクトルの長さが0より大きい ＝ 入力がある
            if (Mathf.Abs(moveInput) > 0.1f) 
            {
                // タイマーを進める
                _footstepTimer += Time.deltaTime;

                // 指定した間隔（係数）を超えたら鳴らす
                if (_footstepTimer >= footstepFactor)
                {
                    AudioManager.Instance.PlaySe(footstepSe);
                    _footstepTimer = 0f;
                }
            }
            else
            {
                // 入力がない（止まった）ときはタイマーをリセット
                // これをやらないと、次に動き出した瞬間に音が鳴ってしまうため
                _footstepTimer = footstepFactor; 
            }
        }

        void OnCollisionStay2D(Collision2D collision)
        {
            // 衝突相手の GameObject を取得
            GameObject otherObject = collision.gameObject;

            // 衝突相手のタグを取得
            HitTag = otherObject.tag;
    
            // または、タグが特定の文字列であるか比較する（推奨）
            HitSwamp = otherObject.CompareTag("SwampBlock");
        }

        // public void SetSunkStatus(bool isSunk)
        // {
        //     // 状態を保持するプライベートプロパティに値を設定
        //     // IsSunk が get; private set; のプロパティであることを想定
        //     if (isSunk)
        //     {
        //         IsSunk = isSunk;
        //     }
        //     else
        //     {
        //         if (IsGrounded)
        //         {
        //             IsSunk = isSunk;
        //         }
        //     }
        //
        //     // 沼にハマった/抜けた際に、ここでプレイヤーの速度係数や抵抗などを変更します
        //     if (IsSunk)
        //     {
        //         movementFactor = 0.5f;
        //         jumpFactor = 0.6f;
        //     }
        //     else
        //     {
        //         movementFactor = 1f;
        //         jumpFactor = 1f;
        //     }
        // }
        
        private void HandleMobilityFactor()
        {
            //Debug.Log((isSink));
            movePowerUpFactor = _isSpeedUp ? 1.8f : 1.0f;
            jumpPowerUpFactor = _isSpeedUp ? 1.4f : 1.0f;
            
            movementFactor = (HitSwamp || IsSunk ? 0.4f : 1.0f)*movePowerUpFactor;
            jumpFactor = (HitSwamp || IsSunk  ? 0.6f : 1.0f)*jumpPowerUpFactor;
            fallFactor  = (IsSunk ? 0.8f : 1.0f);
        }

        public void HandleDistanceCount()
        {
            // 1. 移動の差分を計算
            float deltaX = Mathf.Abs(transform.position.x - _lastX);
            _traveledDist += deltaX;

            // 2. 0.5溜まるごとにスコア加算
            while (_traveledDist >= Threshold) {
                PlayerActionTracker.Instance.AddPlayerRunCount();
                _traveledDist -= Threshold;
            }

            // 3. 座標を更新
            _lastX = transform.position.x;
        }
        
        // 沼ブロックから呼び出されるメソッド
        public void NotifySwampContact()
        {
            // 接触があったことをフラグに記録
            _hitSwampThisFrame = true;

            // まだ沼状態でない、または優先度が上書きを許可する場合
            if (!isSunk /* || 優先度チェック */)
            {
                isSunk = true;
            }
        }
        
        public void NotifyIceContact()
        {
            // 接触があったことをフラグに記録
            _hitIceThisFrame = true;

            // まだ沼状態でない、または優先度が上書きを許可する場合
            if (!isOnIce /* || 優先度チェック */)
            {
                isOnIce = true;
            }
        }
    }
}
