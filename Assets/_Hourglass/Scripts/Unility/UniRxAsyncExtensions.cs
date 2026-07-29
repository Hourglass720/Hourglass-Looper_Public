using System.Threading;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Unility
{
    public static class UniRxAsyncExtensions
    {
        /// <summary>
        /// ReactivePropertyが false になるまで待機する
        /// </summary>
        public static async UniTask WaitUntilFalseAsync(this IReadOnlyReactiveProperty<bool> property, CancellationToken ct)
        {
            // timeScale の影響を受けない Update ライフサイクルでチェックするように指定します
            // これでゲーム内の時間が止まっていても、実時間でループが回り続けます
            await UniTask.WaitUntil(() => property.Value == false, 
                timing: PlayerLoopTiming.Update, // もしくは .LastUpdate 等
                cancellationToken: ct);

            Debug.Log("完了");
        }
    }
}
