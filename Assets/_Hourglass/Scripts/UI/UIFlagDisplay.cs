using System.Collections.Generic;
using _Hourglass.Scripts.Core.System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI
{
    public class UIFlagDisplay : MonoBehaviour
    {
        private int _fragImgMax;
        public List<Image> flagImageList = new List<Image>();
        
        [SerializeField] private FlagManager flagManager;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (flagManager == null || flagImageList == null) return;

            // 1. リストの数を超えないように制限をかける (Mathf.Min)
            _fragImgMax = Mathf.Min(flagManager.FlagMax, flagImageList.Count);

            for (int i = 0; i < _fragImgMax; i++)
            {
                // 初期状態は半透明にする
                flagImageList[i].color = new Color(1, 1, 1, 0.5f);
            }
            
            flagManager.FlagItemStockProperty.Subscribe(value =>
            {
                for (int i = 0; i < flagImageList.Count; i++)
                {
                    // 現在の数（value）より下のインデックスなら表示、それ以上なら非表示
                    bool isActive = i < value;
        
                    // 1. 色（透明度）で制御する場合
                    flagImageList[i].color = isActive ? Color.white : new Color(1, 1, 1, 0.5f);

                    // 2. もしくはSetActiveで制御する場合（おすすめ）
                    // flagImageList[i].gameObject.SetActive(isActive);
                }
            }).AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
