using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.Counter;
using _Hourglass.Scripts.Core.System.TimeScale;
using UniRx;

namespace _Hourglass.Scripts.Gameplay.Player
{
    public class PlayerActionController : MonoBehaviour
    {
        [SerializeField] private GameObject bomb;
        public enum PunchType { Normal, Up, Low }
        
        [SerializeField] private int animType;
        // アニメーターパラメーター名（定数）
        private static readonly int UpPunch = Animator.StringToHash("upPunch");
        private static readonly int LowPunch = Animator.StringToHash("lowPunch");
        private static readonly int NormalPunch = Animator.StringToHash("normalPunch");
        [SerializeField] private AudioClip punchSe;
        
        [Header("Attack Settings")]
        [Tooltip("パンチアニメーションの再生時間（秒）")]
        [SerializeField] private float upPunchDuration;
        [SerializeField] private float lowPunchDuration;
        [SerializeField] private float normalPunchDuration ;
        [SerializeField] private float upSpawnAttackDelay = 0f;
        [SerializeField] private float lowSpawnAttackDelay = 0f;
        [SerializeField] private float normalSpawnAttackDelay = 0f;
        
        [Tooltip("次の攻撃が可能になるまでのクールダウン時間（秒）")]
        [SerializeField] private float animeCoolDown = 0f;
        
        private Animator _animator;
        private Vector2 _spawnAttackPosition;
        private bool _isAttacking = false; // B: 入力ロック用フラグ

        public GameObject attackPrefab;
        public PlayerMoveController playerMoveController;
        public ItemStatusManager itemStatusManager;
        
        // ---パワーアップ設定---
        private bool _isPowerUp;
        
        // ---スピードアップ設定---
        private bool _isSpeedUp;
        private float _attackSizeFactor = 1;
        private float _damageValue;
        
        // ---ボム設定---
        [SerializeField] private GameObject currentBomb;
        [SerializeField] private Bomb currentBombScript;
        [SerializeField] private Rigidbody2D currentBombRb;
        [SerializeField] private AudioClip throwBombSe;
        
        private bool _hasBomb;
        [SerializeField] private float bombThrowPower = 10f;

        void Start()
        {
            _animator = GetComponent<Animator>();
            _isPowerUp = false;
            _isSpeedUp = false;
            
            itemStatusManager.IsPowerUpItemActiveProperty.Subscribe(value =>
            {
                _isPowerUp = value ? true : false;
            })
            .AddTo(this);
            
            itemStatusManager.IsSpeedUpItemActiveProperty.Subscribe(value =>
            {
                _isSpeedUp = value ? true : false;
            })
                .AddTo(this);
            
            itemStatusManager.HasBombItemProperty.Where(value => value == true)  // 2. かつ、値が「true」の時だけ通す
            .Subscribe(value  =>
            {
                _hasBomb = value;
                // 3. ここに実行したい処理（ハンドル）を書く
                HandleSpawnBomb();
            })
            .AddTo(this);

            EventManager.Instance.OnGameSetUpObservable.Where(_ => _hasBomb)
                .Subscribe(_ =>
                {
                    RemoveBomb();
                })
                .AddTo(this);
        }

        void Update()
        {
            if (GameFlowManager.Instance.CurrentState.Value != GameFlowManager.GameState.Playing) return;
            
            HandleDuration();

            HandlePower();
            
            if (Input.GetKeyDown(KeyCode.Space) && !_isAttacking)
            { 
                // B: パンチ中でないときのみ入力を受け付ける
                PunchType type = PunchType.Normal; // デフォルトは通常パンチ

                if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                {
                    type = PunchType.Up;
                }
                else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                {
                    type = PunchType.Low;
                }

                // 共通のコルーチンを呼び出し、タイプに応じて処理を分岐
                if (_hasBomb)
                {
                    HandleThrowBomb(type);
                }
                else
                {
                    StartCoroutine(ExecutePunch(type));
                }
            }
        }

// B: コルーチンを一つに統合する
        IEnumerator ExecutePunch(PunchType type)
        {
            _isAttacking = true;
            float animeDuration = 0f;

            // タイプによってアニメーション名と尺を設定
            switch (type)
            {
                case PunchType.Up:
                    animType = UpPunch;
                    animeDuration = upPunchDuration;
                    break;
                case PunchType.Low:
                    animType = LowPunch;
                    animeDuration= lowPunchDuration;
                    break;
                case PunchType.Normal:
                default:
                    animType = NormalPunch;
                    animeDuration = normalPunchDuration;
                    break;
            }

            StartCoroutine(SpawnAttackProcess(type));
            
            // アニメーション再生
            _animator.SetBool(animType,true);
            AudioManager.Instance.PlaySe(punchSe);

            // 共通の待機とクールダウン処理
            yield return CoroutineHelper.PauseAwareWait(animeDuration);
            
            _animator.SetBool(animType,false);
            
            yield return CoroutineHelper.PauseAwareWait(animeCoolDown);

            _isAttacking = false;
        }

        IEnumerator SpawnAttackProcess(PunchType type)
        { 
            float spawnAttackDelay;
            switch (type)
            {
                case PunchType.Up:
                    spawnAttackDelay = upSpawnAttackDelay;
                    _spawnAttackPosition = (Vector2)transform.position + new Vector2(0, 0.5f);
                    PlayerActionTracker.Instance.AddPlayerUpPunchCount();
                    break;
                case PunchType.Low:
                    spawnAttackDelay = lowSpawnAttackDelay;
                    _spawnAttackPosition = (Vector2)transform.position + new Vector2(0, -0.5f);
                    PlayerActionTracker.Instance.AddPlayerLowPunchCount();
                    break;
                case PunchType.Normal:
                    default:
                        spawnAttackDelay = normalSpawnAttackDelay;
                        _spawnAttackPosition =  (Vector2)transform.position + new Vector2(playerMoveController.Direction * 0.5f, 0f);
                        PlayerActionTracker.Instance.AddPlayerNormalPunchCount();
                        break;
            }
            yield return CoroutineHelper.PauseAwareWait(spawnAttackDelay);
            SpawnAttackPrefab(_spawnAttackPosition);
        }

        void SpawnAttackPrefab(Vector2 spawnAttackPosition)
        {
            GameObject attack =  Instantiate(attackPrefab, spawnAttackPosition, Quaternion.identity);
            attack.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f) * _attackSizeFactor;
            attack.GetComponent<AttackBase>().TryChangeDamageValue(_damageValue);
        }

        private void HandlePower()
        { 
            _attackSizeFactor = _isPowerUp ? 2 : 1;
            _damageValue = _isPowerUp ? 5 : 1;
        }
        
        private void HandleDuration()
        { 
            upPunchDuration = _isSpeedUp ? 0.2f : 0.4f;
            lowPunchDuration = _isSpeedUp ? 0.25f : 0.5f;
            normalPunchDuration  = _isSpeedUp ? 0.1f : 0.2f;
            _animator.speed = _isSpeedUp ? 2f : 1f;
        }
        
        private void HandleSpawnBomb()
        {
            if (bomb == null) return;

            // 第2引数に「transform」を渡すことで、このオブジェクトの子になります
            currentBomb = Instantiate(bomb,transform);
            
            // 【重要】位置を親と同じ場所に合わせる
            currentBomb.transform.localPosition = new Vector3(0.2f, 0.2f, 0);
            currentBomb.transform.localRotation = Quaternion.identity;

            currentBombScript = currentBomb.GetComponent<Bomb>();
                // ボム側のスクリプトに「持たれた時の処理」を丸投げする
            if(currentBombScript != null) currentBombScript.SetHeldState(true);
        }
        
        private void HandleThrowBomb(PunchType type)
        {
            if (currentBomb == null) return;
            // ★ここで親子関係を解消！（nullを入れるとヒエラルキーの最上位へ移動する）
            currentBomb.transform.SetParent(null);
            
            // 物理をオンにして飛ばす
            currentBombRb = currentBomb.GetComponent<Rigidbody2D>();
            if (currentBombRb != null)
            {
                Vector2 throwDirection = new Vector2(0,0);
                switch (type)
                {
                    case PunchType.Up:
                        throwDirection = (new Vector2(0, 1)).normalized;
                        break;
                    case PunchType.Low:
                        throwDirection = (new Vector2(0, -1)).normalized;
                        break;
                    case PunchType.Normal:
                    default:
                        float xDir = transform.localScale.x; 
                        throwDirection = (new Vector2(xDir, 0.75f)).normalized;
                        break;
                }
                currentBombRb.AddForce(throwDirection * bombThrowPower, ForceMode2D.Impulse);
                if(currentBombScript != null) currentBombScript.SetHeldState(false);
            }
            
            AudioManager.Instance.PlaySe(throwBombSe);
            _hasBomb = false;
            itemStatusManager.SetBombItemStatus(false);
            
            currentBomb = null;
            currentBombScript = null;
            currentBombRb = null;
        }

        public void RemoveBomb()
        {
            if(currentBombScript != null) currentBombScript.DestroySelf();
            _hasBomb = false;
            itemStatusManager.SetBombItemStatus(false);
            
            currentBomb = null;
            currentBombScript = null;
            currentBombRb = null;
        }
    }
}
