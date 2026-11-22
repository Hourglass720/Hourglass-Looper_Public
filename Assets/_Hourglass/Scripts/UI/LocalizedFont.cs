using _Hourglass.Scripts.Core.System;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    // 選択中の言語に合わせて TMP のフォントを差し替える
    [RequireComponent(typeof(TMP_Text))]
    public class LocalizedFont : MonoBehaviour
    {
        [SerializeField] private TMP_FontAsset englishFont;
        [SerializeField] private TMP_FontAsset japaneseFont;

        private TMP_Text _text;

        private void Awake() => _text = GetComponent<TMP_Text>();

        private void OnEnable()
        {
            LanguageManager.LanguageChanged += Apply;
            Apply(LanguageManager.CurrentLanguage);
        }

        private void OnDisable() => LanguageManager.LanguageChanged -= Apply;

        private void Apply(string language)
        {
            if (_text == null) return;
            var font = language == LanguageManager.Japanese ? japaneseFont : englishFont;
            if (font != null) _text.font = font;
        }
    }
}
