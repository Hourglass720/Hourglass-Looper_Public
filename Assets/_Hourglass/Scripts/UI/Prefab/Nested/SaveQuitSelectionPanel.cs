using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Nested
{
    public class SaveQuitSelectionPanel : MonoBehaviour
    {
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;

        public IObservable<Unit> OnYesRequested => yesButton.OnClickAsObservable();
        public IObservable<Unit> OnNoRequested => noButton.OnClickAsObservable();
    }
}
