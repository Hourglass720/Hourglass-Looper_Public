using _Hourglass.Scripts.Core.System;
using TMPro;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Title.UI
{
    // カーソルを乗せているボタンのモードの説明を出す。乗せていないときは、何も出さない
    // 説明を出したいテキスト（TextMeshPro）に付ける
    public class TitleModeDescriptionText : MonoBehaviour
    {
        [SerializeField] private TitleModeHover hover;
        [SerializeField] private TextMeshProUGUI descriptionText;

        void Awake()
        {
            if (descriptionText == null) descriptionText = GetComponent<TextMeshProUGUI>();
        }

        void Start()
        {
            if (hover == null) return;

            // 乗せているボタンが変わったとき、または言語が切り替わったときに、表示を作り直す
            hover.Hovered.Select(_ => Unit.Default)
                .Merge(LanguageManager.OnLocaleChanged.Select(_ => Unit.Default))
                .Subscribe(_ => Refresh())
                .AddTo(this);
        }

        private void Refresh()
        {
            if (descriptionText == null) return;

            var entry = hover.Hovered.Value;
            descriptionText.text = entry == null ? "" : LanguageManager.GetText(entry.descriptionKey);
        }
    }
}
