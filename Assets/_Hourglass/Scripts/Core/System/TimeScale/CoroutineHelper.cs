using System.Collections;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.TimeScale
{
    public static class CoroutineHelper
    {
        // staticにすることで、どこからでも CoroutineHelper.PauseAwareWait(...) で呼べる
        public static IEnumerator PauseAwareWait(float duration)
        {
            float remainingTime = duration;
            while (remainingTime > 0)
            {
                if (!EventManager.Instance.IsEventPaused.Value)
                {
                    remainingTime -= Time.deltaTime;
                }
                yield return null;
            }
        }
    }
}
