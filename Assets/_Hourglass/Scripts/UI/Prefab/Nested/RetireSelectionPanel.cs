using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Nested
{
    public class RetireSelectionPanel : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private Button resultButton;
        [SerializeField] private Button titleButton;
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public IObservable<Unit> OnResultRequested => resultButton.OnClickAsObservable();
        public IObservable<Unit> OnTitleRequested => titleButton.OnClickAsObservable();
    }
}
