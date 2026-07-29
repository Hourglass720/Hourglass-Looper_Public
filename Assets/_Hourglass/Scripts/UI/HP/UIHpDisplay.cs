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
        //[SerializeField] private TextMeshProUGUI hpValueText;
        [SerializeField] private Slider hpSlider;
        [SerializeField] private Image hpBarBackground;
        [SerializeField] private Image hpBarFill;
        private float _hpMax;
        // インスペクターからテキストを紐付け
        //[SerializeField] private int _hp = 0;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (hpManager == null || hpSlider == null) return;
            
            _hpMax = hpManager.HpMax;
            
            hpSlider.maxValue = _hpMax;
            
            hpManager.HpCountProperty.Subscribe(value =>
            {
               // hpValueText.text = value.ToString(CultureInfo.InvariantCulture);
                hpSlider.value = value;
            })
            .AddTo(gameObject);
            
            // eventManager.IsEvenModeProperty.Subscribe(value =>
            // {
            //         if (value)
            //         {
            //             Debug.Log("EvenColor");
            //             hpBarFill.color = ColorSettings.EvenColor;
            //             hpBarBackground.color = ColorSettings.OddColor;
            //         }
            //         else
            //         {
            //             hpBarFill.color = ColorSettings.OddColor;
            //             hpBarBackground.color = ColorSettings.EvenColor;
            //         }
            //
            //         eventManager.HpSetCompleted();
            // })
            // .AddTo(gameObject);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
