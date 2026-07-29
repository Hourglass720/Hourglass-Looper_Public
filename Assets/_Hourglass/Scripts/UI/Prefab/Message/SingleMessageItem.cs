using DG.Tweening;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab
{
    public class SingleMessageItem : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI text;

        public void Play(string message, Color color, float duration)
        {
            float fadeIn = 0.2f;
            float fadeOut = 0.3f;
            float keep = Mathf.Max(0, duration - (fadeIn + fadeOut));

            text.text = message;
            text.color = color;
        
            // 初期状態
            transform.localScale = Vector3.one * 2f;
            text.alpha = 1f;

            // アニメーション
            Sequence seq = DOTween.Sequence();
            seq.Append(transform.DOScale(1f, fadeIn).SetEase(Ease.OutBack))
                .AppendInterval(keep)
                .Append(text.DOFade(0, fadeOut))
                .OnComplete(() => Destroy(gameObject)); // 終わったら自分を消す
        }
    }
}
