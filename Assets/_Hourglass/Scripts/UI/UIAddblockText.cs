using _Hourglass.Scripts.Core.System;
using TMPro;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    public class UIAddblockText : MonoBehaviour
    {
        [SerializeField] private AddObjectManager addObjectManager;
        [SerializeField] private TextMeshProUGUI addObjectValueText;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if(addObjectManager == null) return;
            addObjectManager.AddObjectCountProperty.Subscribe(value =>
                {
                    addObjectValueText.text = value.ToString();
                })
                .AddTo(gameObject);
        }
    }
}
