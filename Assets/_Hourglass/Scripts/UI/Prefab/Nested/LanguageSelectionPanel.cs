using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Nested
{
    public class LanguageSelectionPanel : MonoBehaviour
    {
        [SerializeField] private Button englishButton;
        [SerializeField] private Button japaneseButton;

        public IObservable<Unit> OnEnglishRequested => englishButton != null
            ? englishButton.OnClickAsObservable()
            : Observable.Empty<Unit>();

        public IObservable<Unit> OnJapaneseRequested => japaneseButton != null
            ? japaneseButton.OnClickAsObservable()
            : Observable.Empty<Unit>();
    }
}
