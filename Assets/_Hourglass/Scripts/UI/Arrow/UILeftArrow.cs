using System.Threading;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Unility;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Arrow
{
    public class UILeftArrow : MonoBehaviour
    {
        private float _startRotationZ;
        private float _rotateDirection = -1.0f;
        private CancellationTokenSource _cts; // キャンセル信号の送信機
        [SerializeField] private AudioClip arrowSe;
        
        private 
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            gameObject.SetActive(false);
            transform.localEulerAngles = new Vector3(0, 0, -45);
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        public void RotateArrow(bool value)
        {
            if (value == true)
            {
                ArrowEvenMode();
            }
            else
            {
                ArrowOddMode();
            }
            StartArrowRotateSequence().Forget();
        }

        public async UniTaskVoid StartArrowRotateSequence()
        {
            // 1. 実行前に前回のものをリセット
            ResetCts();
        
            var token = CancellationTokenSource.CreateLinkedTokenSource(
                _cts.Token, 
                this.GetCancellationTokenOnDestroy()
            ).Token;

            try
            {
                transform.localEulerAngles = new Vector3(0, 0, _startRotationZ);
                await UniTask.Delay(100, cancellationToken: token);
                
                for (int i = 0; i < 3; i++)
                {
                    // Z軸を回転
                    await transform.DOLocalRotate(new Vector3(0, 0, 360 * _rotateDirection), 0.8f, RotateMode.LocalAxisAdd)
                        .OnStart(() =>
                        {
                            AudioManager.Instance.PlaySe(arrowSe);
                        })
                        .SetEase(Ease.OutQuad)
                        .ToUniTask(TweenCancelBehaviour.Kill, token);

                    await UniTask.Delay(100, cancellationToken: token);
                }
            }
            catch (System.OperationCanceledException)
            {
                // Cancel() が呼ばれるとここに来る
                Debug.Log("Arrow Animation Forced Stop");
            }
        }

        // セーブからの復元用。回転演出（と効果音）なしで、回転が終わったあとの向きで表示する
        public void ShowStatic(bool isEvenMode)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
            transform.DOKill();

            if (isEvenMode) ArrowEvenMode();
            else ArrowOddMode();
            transform.localEulerAngles = new Vector3(0, 0, _startRotationZ);
            gameObject.SetActive(true);
        }

        // --- ここが「消去処理」のコア ---
        public void HideAndCancel()
        {
            // 1. アニメーションとTaskを中断
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;

            // 2. DOTween自体も念のためこのオブジェクトから消す
            transform.DOKill();

            // 3. 非表示にする
            gameObject.SetActive(false);
        }

        private void ResetCts()
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
        }

        private void OnDestroy()
        {
            // Unityがこのコンポーネントを破棄するときに安全に止める
            _cts?.Cancel();
            _cts?.Dispose();
        }
    
        
        private void ArrowEvenMode()
        {
            _startRotationZ = -45; 
            _rotateDirection = 1.0f;
        }

        private void ArrowOddMode()
        {
            _startRotationZ = -135;
            _rotateDirection = -1.0f;
            
        }
    }
}
