using _Hourglass.Scripts.Core.System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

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
            LocalizationSettings.SelectedLocaleChanged += Apply;
            var op = LocalizationSettings.SelectedLocaleAsync;
            if (op.IsDone) Apply(op.Result);
            else op.Completed += handle => Apply(handle.Result);
        }

        private void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= Apply;

        private void Apply(Locale locale)
        {
            if (locale == null || _text == null) return;
            var font = locale.Identifier.Code == LanguageManager.Japanese ? japaneseFont : englishFont;
            if (font != null) _text.font = font;
        }
    }
}
