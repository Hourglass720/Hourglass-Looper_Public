using System.Globalization;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.HP;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.HP
{
    public class UIHpDisplay : MonoBehaviour
    {
        [SerializeField] private HpManager hpManager;
        [SerializeField] private EventManager eventManager;
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Image hpBarBackground;
        [SerializeField] private Image hpBarFill;
        private float _hpMax;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (hpManager == null || hpSlider == null) return;
            
            _hpMax = hpManager.HpMax;
            
            hpSlider.maxValue = _hpMax;
            
            hpManager.HpCountProperty.Subscribe(value =>
            {
                hpSlider.value = value;
            })
            .AddTo(gameObject);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
