using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Unility;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Arrow
{
    public class UIArrowController : MonoBehaviour
    {
        [SerializeField] FlagManager flagManager;
        [SerializeField] UILeftArrow leftArrow;
        [SerializeField] UIRightArrow rightArrow;
        
        [SerializeField] private EventManager eventManager;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            flagManager.FlagItemStockProperty.Subscribe(value =>
            {
                if (value == flagManager.FlagMax)
                {
                    EnableEventArrow();
                }
            }).AddTo(this);
            
            eventManager.OnGamePreparingObservable.Subscribe(_ =>
            {
                leftArrow.HideAndCancel();
                rightArrow.HideAndCancel();
            }).AddTo(this);

            // セーブからの復元では、旗の数が戻った時点で回転が始まってしまう。
            // 復元が終わった通知で回転を止め、止まった向きの矢印だけを表示する
            eventManager.OnResumedObservable.Subscribe(_ =>
            {
                if (flagManager.FlagItemStockProperty.Value != flagManager.FlagMax) return;
                leftArrow.ShowStatic(eventManager.IsEvenModeProperty.Value);
                rightArrow.ShowStatic(eventManager.IsEvenModeProperty.Value);
            }).AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        private void EnableEventArrow()
        {
            leftArrow.gameObject.SetActive(true);
            rightArrow.gameObject.SetActive(true);
            leftArrow.RotateArrow(eventManager.IsEvenModeProperty.Value);
            rightArrow.RotateArrow(eventManager.IsEvenModeProperty.Value);
        }
    }
}
