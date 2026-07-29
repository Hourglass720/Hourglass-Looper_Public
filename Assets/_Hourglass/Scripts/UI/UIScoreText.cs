using _Hourglass.Scripts.Core.System;
using TMPro;
using UnityEngine;
using UniRx;

namespace _Hourglass.Scripts.UI
{
    public class UIScoreText : MonoBehaviour
    {
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private TextMeshProUGUI scoreValueText;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if(scoreManager == null) return;
            scoreManager.ScoreCountProperty.Subscribe(value =>
            {
                scoreValueText.text = value.ToString();
            })
            .AddTo(gameObject);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
