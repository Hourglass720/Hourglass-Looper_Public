using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.EventButtons
{
    public class TopEventButton : MonoBehaviour
    {
        [SerializeField] public EventButtonManager eventButtonManager;
        [SerializeField] public EventManager eventManager;
        [SerializeField] public ObjectTouchNotifier objectTouchNotifier;
        private SpriteRenderer _topEventButtonSpriteRenderer;
        private Color _currentColor;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _topEventButtonSpriteRenderer = GetComponent<SpriteRenderer>();
            _topEventButtonSpriteRenderer.color = Color.Lerp(ColorSettings.EvenColor, Color.black, 0.5f);
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        public void ChangeEventColor(bool value)
        {
            if (value == true)
            {
                _currentColor = ColorSettings.EvenColor;
            }
            else
            {
                _currentColor = ColorSettings.OddColor;
            }
            _topEventButtonSpriteRenderer.color = _currentColor;
        }

        public void EnableEventButton()
        {
            _topEventButtonSpriteRenderer.color = _currentColor;
        }

        public void DisableEventButton()
        {
            _topEventButtonSpriteRenderer.color = _currentColor * Color.Lerp(_currentColor, Color.black, 0.5f);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                if (eventButtonManager.CanExecuteButton && eventManager.IsEvenModeProperty.Value == true)
                {
                    objectTouchNotifier.NotifyObjectTouch(this.gameObject);  
                }
            }
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("PlayerAttack"))
            {
                AttackBase attackBase = other.GetComponent<AttackBase>();
                if (attackBase != null && eventButtonManager != null)
                {
                    if (eventButtonManager.CanExecuteButton && eventManager.IsEvenModeProperty.Value == true)
                    {
                        eventButtonManager.SendButtonEvent();
                        AudioManager.Instance.PlaySe(eventButtonManager.pressButtonSe);
                    }
                }
            }
        }
    }
}
