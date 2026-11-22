using _Hourglass.Scripts.Core.System;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    // 指定したキーの文言を TMP に表示し、言語が切り替わったら書き換える
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;
        [SerializeField] private TMP_Text target;

        private void Awake()
        {
            if (target == null) target = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            LanguageManager.LanguageChanged += Apply;
            Apply(LanguageManager.CurrentLanguage);
        }

        private void OnDisable() => LanguageManager.LanguageChanged -= Apply;

        private void Apply(string _)
        {
            if (target != null) target.text = LanguageManager.GetText(key);
        }

#if UNITY_EDITOR
        public void Setup(string newKey, TMP_Text newTarget)
        {
            key = newKey;
            target = newTarget;
        }
#endif
    }
}
