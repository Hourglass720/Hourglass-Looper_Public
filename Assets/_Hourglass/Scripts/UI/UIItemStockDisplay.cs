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
        //private int _fragImgMax;
        
        [SerializeField] private TextMeshProUGUI coinStockValueText;
        //[SerializeField] private TextMeshProUGUI removeObjectValueText;
        //public List<Image> flagImageList = new List<Image>();
        [SerializeField] private Image speedUpImage;
        [SerializeField] private Image powerUpImage;
        [SerializeField] private Image bombImage;
        [SerializeField] private Image scoreBonusImage;
        [SerializeField] private FlagManager flagManager;
        [SerializeField] private ItemStatusManager itemStatusManager; // インスペクターからテキストを紐付け
        //[SerializeField] private int _hp = 0;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // if (itemStatusManager == null || flagImageList == null) return;
            //
            // // 1. リストの数を超えないように制限をかける (Mathf.Min)
            // _fragImgMax = Mathf.Min(flagManager.FlagMax, flagImageList.Count);
            //
            // for (int i = 0; i < _fragImgMax; i++)
            // {
            //     // 初期状態は半透明にする
            //     flagImageList[i].color = new Color(1, 1, 1, 0.5f);
            // }
            //
            powerUpImage.color = new Color(1, 1, 1, 0.5f);
            speedUpImage.color = new Color(1, 1, 1, 0.5f);
            bombImage.color = new Color(1, 1, 1, 0.5f);
            scoreBonusImage.color = new Color(1, 1, 1, 0.5f);
            //
            // flagManager.FlagItemStockProperty.Subscribe(value =>
            // {
            //     for (int i = 0; i < flagImageList.Count; i++)
            //     {
            //         // 現在の数（value）より下のインデックスなら表示、それ以上なら非表示
            //         bool isActive = i < value;
            //
            //         // 1. 色（透明度）で制御する場合
            //         flagImageList[i].color = isActive ? Color.white : new Color(1, 1, 1, 0.5f);
            //
            //         // 2. もしくはSetActiveで制御する場合（おすすめ）
            //         // flagImageList[i].gameObject.SetActive(isActive);
            //     }
            // }).AddTo(this);
            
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
            
            
            // itemStatusManager.RemoveObjectItemStockProperty.Subscribe(value =>
            // {
            //     removeObjectValueText.text = value.ToString(CultureInfo.InvariantCulture);
            // })
            //     .AddTo(this);
            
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
