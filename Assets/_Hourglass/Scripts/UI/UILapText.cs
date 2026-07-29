using _Hourglass.Scripts.Core.System;
using TMPro;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    public class UILapText : MonoBehaviour
    {
        [SerializeField] private LapManager lapManager;
        [SerializeField] private TextMeshProUGUI lapValueText;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if(lapManager == null) return;
            lapManager.LapCountProperty.Subscribe(value =>
                {
                    lapValueText.text = value.ToString();
                })
                .AddTo(gameObject);
        }
    }
}
