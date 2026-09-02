using System.Collections.Generic;
using System.Globalization;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.HP;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI
{
    public class UIItemStockDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI coinStockValueText;
        [SerializeField] private Image speedUpImage;
        [SerializeField] private Image powerUpImage;
        [SerializeField] private Image bombImage;
        [SerializeField] private Image scoreBonusImage;
        [SerializeField] private FlagManager flagManager;
        [SerializeField] private ItemStatusManager itemStatusManager; // インスペクターからテキストを紐付け
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            powerUpImage.color = new Color(1, 1, 1, 0.5f);
            speedUpImage.color = new Color(1, 1, 1, 0.5f);
            bombImage.color = new Color(1, 1, 1, 0.5f);
            scoreBonusImage.color = new Color(1, 1, 1, 0.5f);

            itemStatusManager.CoinItemStockProperty.Subscribe(value =>
            {
                coinStockValueText.text = value.ToString(CultureInfo.InvariantCulture);
            })
            .AddTo(this);
            
            itemStatusManager.IsPowerUpItemActiveProperty.Subscribe(value =>
            {
                powerUpImage.color = value? Color.white : new Color(1, 1, 1, 0.5f);
            }).AddTo(this);
            
            itemStatusManager.IsSpeedUpItemActiveProperty.Subscribe(value =>
            {
                speedUpImage.color = value ? Color.white : new Color(1, 1, 1, 0.5f);
            })
            .AddTo(this);

            itemStatusManager.IsScoreBonusActiveProperty.Subscribe(value =>
            {
                scoreBonusImage.color = value ? Color.white : new Color(1, 1, 1, 0.5f);
            })
                .AddTo(this);

            itemStatusManager.HasBombItemProperty.Subscribe(value =>
            {
                bombImage.color = value ? Color.white : new Color(1, 1, 1, 0.5f);
            })
            .AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
