using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UniRx; // UniRxを追加
using _Hourglass.Scripts.Core.System; // EventManagerのnamespaceに合わせて調整

namespace _Hourglass.Scripts.UI.Prefab.Message
{
    public class UIMessagePrefab : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI text;

        public async UniTask ShowMessage(string content, CancellationToken token)
        {
            // --- 1. UniRxで「外部からの消去命令」を待ち受ける ---
            // メッセージが表示されている間だけ購読し、通知が来たらこのGameObjectを消す
            EventManager.Instance.OnGameEventObservable // ←EventManager側のイベント名に合わせてください
                .Subscribe(_ => {
                    Destroy(gameObject);
                })
                .AddTo(this); // オブジェクトが壊れたら購読も止める

            try 
            {
                text.text = content;
                gameObject.SetActive(true);

                // 2. 指定時間待つ（この間にDestroyされると、下のfinallyへ飛ぶ）
                await UniTask.Delay(2000, cancellationToken: token);
            }
            catch (OperationCanceledException)
            {
                // キャンセル時の処理
            }
            finally
            {
                // 3. 2秒経った、あるいはDestroyされた場合に確実に掃除する
                if (this != null && gameObject != null)
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
