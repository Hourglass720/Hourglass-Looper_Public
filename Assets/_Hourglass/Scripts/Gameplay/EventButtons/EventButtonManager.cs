using _Hourglass.Scripts.Core.System;
using DG.Tweening;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.EventButtons
{
    public class EventButtonManager : MonoBehaviour
    {
        [SerializeField] private EventManager eventManager;
        [SerializeField] FlagManager flagManager;
        private bool _canExecuteButton;
        public bool CanExecuteButton => _canExecuteButton;
        [SerializeField] TopEventButton topEventButton;
        [SerializeField] BottomEventButton bottomEventButton;
        private SpriteRenderer _topEventButtonSpriteRenderer;
        private SpriteRenderer _bottomEventButtonSpriteRenderer;
        
        public AudioClip pressButtonSe; 
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            
            transform.position = new Vector2(0,0);
            eventManager.OnGameSetUpObservable.Subscribe(_=>
            {
                if (eventManager.IsEvenModeProperty.Value == true)
                {
                    transform.DOMove(new Vector2(0, 0), 1f);
                }
                else
                {
                    transform.DOMove(new Vector2(0, 0.25f), 1f);
                }
                topEventButton.ChangeEventColor(eventManager.IsEvenModeProperty.Value);
                bottomEventButton.ChangeEventColor(eventManager.IsEvenModeProperty.Value);
                DisableEventButton();
                
            }).AddTo(this);
            // セーブからの再開は SetUp を経由しないので、色と位置をここで整える
            eventManager.OnResumedObservable.Subscribe(_ =>
            {
                bool isEven = eventManager.IsEvenModeProperty.Value;
                transform.position = isEven ? new Vector2(0, 0) : new Vector2(0, 0.25f);
                topEventButton.ChangeEventColor(isEven);
                bottomEventButton.ChangeEventColor(isEven);
                if (flagManager.FlagItemStockProperty.Value == flagManager.FlagMax) EnableEventButton();
                else DisableEventButton();
            }).AddTo(this);
            flagManager.FlagItemStockProperty.Subscribe(value =>
            {
                if (value == flagManager.FlagMax)
                {
                    EnableEventButton();
                }
            }).AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        public void EnableEventButton()
        {
            _canExecuteButton = true;
            topEventButton.EnableEventButton();
            bottomEventButton.EnableEventButton();
            
        }

        public void DisableEventButton()
        {
            _canExecuteButton = false;
            topEventButton.DisableEventButton();
            bottomEventButton.DisableEventButton();
        }

        public void SendButtonEvent()
        {
            eventManager.OnButtonPressed();
        }
    }
}
