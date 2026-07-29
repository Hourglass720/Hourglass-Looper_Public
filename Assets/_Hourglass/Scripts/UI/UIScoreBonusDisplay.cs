using System;
using System.Threading;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI
{
    public class UIScoreBonusDisplay : MonoBehaviour
    {
        [SerializeField] private GameObject scoreBonusPrefab;
        [SerializeField] private Sprite coinBonusSprite;
        [SerializeField] private Sprite timeBonusSprite;
        [SerializeField] private Sprite lapBonusSprite;
        private RectTransform _rect;
        [SerializeField] private EventManager eventManager;
        [SerializeField] private ScoreBonusManager scoreBonusManager;
        [SerializeField] private AudioClip bonusScoreSe;
        
        private readonly ReactiveProperty<bool> _isAnimating = new ReactiveProperty<bool>(false);
        public IReadOnlyReactiveProperty<bool> IsAnimating => _isAnimating;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _rect = GetComponent<RectTransform>();
            eventManager.OnGameSetUpObservable.Subscribe(_ =>
            {
                ApplyScoreBonusAsync(this.GetCancellationTokenOnDestroy()).Forget();
            }).AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        public async UniTask ApplyScoreBonusAsync(CancellationToken ct)
        {
            _isAnimating.Value = true;
            try
            {
                // 1. コインボーナス
                if (scoreBonusManager.CoinScoreBonusProperty.Value != 0)
                {
                    // Forgetせず、演出が終わるまで待ちたい場合はここをawaitにする（Spawn側もUniTaskを返す前提）
                    // 今回はとりあえず「演出開始」だけして少し待つ元のロジックを継承
                    SpawnScoreBonus(coinBonusSprite, scoreBonusManager.CoinScoreBonusProperty.Value, "CoinBonus", ct)
                        .Forget();

                    await UniTask.Delay(TimeSpan.FromMilliseconds(400), cancellationToken: ct);
                    scoreBonusManager.CalculateCoinBonusScore();
                }

                // 2. タイムボーナス
                if (scoreBonusManager.TimeScoreBonusProperty.Value != 0)
                {
                    SpawnScoreBonus(timeBonusSprite, scoreBonusManager.TimeScoreBonusProperty.Value, "TimeBonus", ct)
                        .Forget();

                    await UniTask.Delay(TimeSpan.FromMilliseconds(400), cancellationToken: ct);
                    scoreBonusManager.CalculateTimeBonusScore();
                }

                // 3. ラップボーナス
                if (scoreBonusManager.LapScoreBonusProperty.Value != 0)
                {
                    SpawnScoreBonus(lapBonusSprite, scoreBonusManager.LapScoreBonusProperty.Value, "LapBonus", ct)
                        .Forget();

                    await UniTask.Delay(TimeSpan.FromMilliseconds(400), cancellationToken: ct);
                    scoreBonusManager.CalculateLapBonusScore();
                }

                // 最後に「全部終わったよ」を保証するために少しだけ余韻を入れるなら
                await UniTask.Yield(ct);
            }
            catch (OperationCanceledException)
            {
                // スキップされた場合、演出を待たずにスコア計算だけ一瞬で終わらせる
                scoreBonusManager.CalculateCoinBonusScore();
                scoreBonusManager.CalculateTimeBonusScore();
                scoreBonusManager.CalculateLapBonusScore();
            }
            finally
            {    
                _isAnimating.Value = false;   
                Debug.Log(IsAnimating);
            }

        }

        public async UniTask SpawnScoreBonus(Sprite bonusSprite, int bonusScoreValue, string bonusType, CancellationToken ct)
        {
            // 1. 生成してスケールをリセット（UIでは必須）
            RectTransform bonusRect = Instantiate(scoreBonusPrefab, transform).GetComponent<RectTransform>();
            bonusRect.localScale = Vector3.one; 
            bonusRect.anchoredPosition = _rect.anchoredPosition;

            // 2. 安全なコンポーネント取得（?. を使うと Find 失敗時にエラーにならず null を返す）
            var bonusImage = bonusRect.Find("Img_ScoreBonusType")?.GetComponent<Image>();
            if (bonusImage != null) bonusImage.sprite = bonusSprite;

            var scoreValueText = bonusRect.Find("TMP_ScoreBonus_Value")?.GetComponent<TextMeshProUGUI>();
            if (scoreValueText != null) scoreValueText.text = $"+{bonusScoreValue}";

            var typeText = bonusRect.Find("Lbl_ScoreBonus")?.GetComponent<TextMeshProUGUI>();
            if (typeText != null) typeText.text = bonusType;

            // 3. 演出（相対移動を使うと計算が楽）
            await bonusRect.DOAnchorPos(new Vector2(0, 15), 0.5f)
                .OnStart(() =>
                {
                   AudioManager.Instance.PlaySe(bonusScoreSe); 
                })
                .SetRelative() 
                .SetEase(Ease.OutCubic)
                .ToUniTask(cancellationToken: ct);

            // 4. 破棄
            if (bonusRect != null)
            {
                Destroy(bonusRect.gameObject);
            }
        }
    }
}
