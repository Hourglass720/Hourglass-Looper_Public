using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Nested
{
    public class TutorialSelectionPanel : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private Button yesButton;
        [SerializeField] private Button noButton;
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public IObservable<Unit> OnYesRequested => yesButton.OnClickAsObservable();
        public IObservable<Unit> OnNoRequested => noButton.OnClickAsObservable();
    }
}
