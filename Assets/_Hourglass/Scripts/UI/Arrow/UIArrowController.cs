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
                // else
                // {
                //     DisableEventButton();
                // }
            }).AddTo(this);
            
            eventManager.OnGamePreparingObservable.Subscribe(_ =>
            {
                leftArrow.HideAndCancel();
                rightArrow.HideAndCancel();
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
