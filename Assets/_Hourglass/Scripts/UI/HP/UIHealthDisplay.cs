using System;
using System.Globalization;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.HP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.HP
{
    public class UIHealthDisplay : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI healthValueText;
        [SerializeField] private HealthManager healthManager;// インスペクターからテキストを紐付け
        [SerializeField] private Slider healthSlider;
        [SerializeField] private Slider damageHealthSlider;
        [SerializeField] private EventManager eventManager;
        [SerializeField] private FlagManager flagManager;
        private float _healthMax;
        
        private readonly ReactiveProperty<bool> _isAnimating = new ReactiveProperty<bool>(false);
        public IReadOnlyReactiveProperty<bool> IsAnimating => _isAnimating;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (healthManager == null || healthSlider == null || eventManager == null) return;
            
            _healthMax = healthManager.HealthMax;
            
            healthSlider.maxValue = _healthMax;
            damageHealthSlider.maxValue = _healthMax;
            
            healthManager.HealthCountProperty.Subscribe(value =>
                {
                    UpdateHealthGaugeAsync(value).Forget();
                })
                .AddTo(gameObject);

            // セーブからの再開時は、満タンから減るアニメーションを出さず、保存した値にそのまま合わせる
            healthManager.OnRestoredObservable
                .Subscribe(SnapHealthGauge)
                .AddTo(gameObject);
        }

        private void SnapHealthGauge(float value)
        {
            healthSlider.DOKill();
            healthSlider.value = value;
            healthValueText.text = value.ToString(CultureInfo.InvariantCulture);
            _isAnimating.Value = false;
        }

        async UniTask UpdateHealthGaugeAsync(float value)
        {
            _isAnimating.Value = true;
            try
            {
                healthValueText.text = value.ToString(CultureInfo.InvariantCulture);
                healthSlider.DOKill();

                // 0.5秒かけて、少し遅れて（SetDelay）値を減らす演出
                await healthSlider.DOValue(value, 0.5f)
                    .SetEase(Ease.OutQuad).SetUpdate(true)
                    .ToUniTask();
            }
            finally
            {
                _isAnimating.Value = false;
            }
        }
        // Update is called once per frame
        void Update()
        {
            if (eventManager.EventStatus.Value == EventState.Playing)
            {
                if (flagManager.FlagItemStockProperty.Value == flagManager.FlagMax)
                {
                    damageHealthSlider.value = healthManager.HealthCountProperty.Value -
                                               eventManager.PenaltyDamageOnAllFlagsCaptured;
                }
                else
                {
                    damageHealthSlider.value = healthManager.HealthCountProperty.Value - eventManager.PenaltyHealthDamage;
                }
            }
        }
    }
}
