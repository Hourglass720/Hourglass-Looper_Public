using UnityEngine;
using UniRx;
using System.Linq;
using System.Collections.Generic;

namespace _Hourglass.Scripts.Core.System.TimeScale
{
    public class EventPauseHandler : MonoBehaviour
    {
        private Rigidbody2D _rb2d;
        private Animator _anim;
        private MonoBehaviour[] _cachedScripts;
        
        // 状態保存用
        private RigidbodyType2D _originalType;
        private Vector2 _prePauseVelocity;
        private bool _isPaused;
        
        // 複数のColliderに対応するため辞書で元の状態を保存
        private Dictionary<Collider2D, bool> _originalColliderStates = new Dictionary<Collider2D, bool>();

        public bool IsPaused => _isPaused;

        void Awake()
        {
            _rb2d = GetComponent<Rigidbody2D>();
            _anim = GetComponent<Animator>();
            
            // 自分以外のスクリプトを取得
            _cachedScripts = GetComponents<MonoBehaviour>()
                .Where(c => c != this)
                .ToArray();
        }

        void Start()
        {
            if (EventManager.Instance == null) return;

            EventManager.Instance.IsEventPaused
                .Subscribe(paused =>
                {
                    _isPaused = paused;

                    // 1. 物理の停止・再開
                    HandlePhysics(paused);

                    // 2. アニメーションの停止・再開
                    if (_anim != null) _anim.speed = paused ? 0f : 1f;

                    // 3. 他の全スクリプトの停止・再開
                    foreach (var script in _cachedScripts)
                    {
                        if (script == null) continue;
                        script.enabled = !paused;
                        
                        // ※タイマー時間を保持したい場合は、ここでの StopAllCoroutines は呼ばない
                    }
                })
                .AddTo(this);
        }

        private void HandlePhysics(bool paused)
        {
            if (_rb2d == null) return;

            if (paused)
            {
                // --- ポーズ開始時の処理 ---
                _originalType = _rb2d.bodyType;
                _prePauseVelocity = _rb2d.linearVelocity;

                // 全てのColliderの現在の有効状態を記録してからオフにする
                _originalColliderStates.Clear();
                foreach (var col in GetComponents<Collider2D>())
                {
                    _originalColliderStates[col] = col.enabled;
                    col.enabled = false; // ポーズ中は当たり判定を消す（厄介な衝突を防止）
                }

                _rb2d.bodyType = RigidbodyType2D.Kinematic;
                _rb2d.linearVelocity = Vector2.zero;
            }
            else
            {
                // --- ポーズ解除時の処理 ---
                _rb2d.bodyType = _originalType;
                _rb2d.linearVelocity = _prePauseVelocity;

                // 記録しておいた元の状態にのみ復元する
                foreach (var kvp in _originalColliderStates)
                {
                    if (kvp.Key != null) kvp.Key.enabled = kvp.Value;
                }
            }
        }
    }
}
