using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using Unity.VisualScripting;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.EventButtons
{
    public class BottomEventButton : MonoBehaviour
    {
        [SerializeField] private EventButtonManager eventButtonManager;
        [SerializeField] private EventManager eventManager;
        [SerializeField] private ObjectTouchNotifier objectTouchNotifier ;
        private SpriteRenderer _bottomEventButtonSpriteRenderer;
        
        private Color _currentColor;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            _bottomEventButtonSpriteRenderer = GetComponent<SpriteRenderer>();
            _bottomEventButtonSpriteRenderer.color = Color.Lerp(ColorSettings.OddColor, Color.black, 0.5f);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public void ChangeEventColor(bool value)
        {
            if (value == false)
            {
                _currentColor = ColorSettings.EvenColor;
            }
            else
            {
                _currentColor = ColorSettings.OddColor;
            }
            _bottomEventButtonSpriteRenderer.color = _currentColor;
        }

        public void EnableEventButton()
        {
            _bottomEventButtonSpriteRenderer.color = _currentColor;
        }

        public void DisableEventButton()
        {
            _bottomEventButtonSpriteRenderer.color = Color.Lerp(_currentColor, Color.black, 0.5f);
        }
        
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                if (eventButtonManager.CanExecuteButton && eventManager.IsEvenModeProperty.Value == false)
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
                    if (eventButtonManager.CanExecuteButton && eventManager.IsEvenModeProperty.Value == false)
                    {
                        eventButtonManager.SendButtonEvent();
                        AudioManager.Instance.PlaySe(eventButtonManager.pressButtonSe);
                    }
                }
            }
        }
    }
}
