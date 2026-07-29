using System;
using System.Threading;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.HP;
using Cysharp.Threading.Tasks; // HpManagerのnamespace
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UniRx;

public class SandClock : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HpManager hpManager;

    [Header("UI Components")]
    [SerializeField] private Image fillTopImage;
    [SerializeField] private Image fillBottomImage;
    [SerializeField] private Image sandDotsImage;
    [SerializeField] private RectTransform sandPyramidRect;
    [SerializeField] private AudioClip sandClockSe;
    
    private readonly ReactiveProperty<bool> _isAnimating = new ReactiveProperty<bool>(false);
    public IReadOnlyReactiveProperty<bool> IsAnimating => _isAnimating;

    private float defaultSandPyramidYPos;
    private bool isFlowing = false; // アニメーション中かどうかのフラグ

    void Start()
    {
        // 初期設定
        defaultSandPyramidYPos = sandPyramidRect.anchoredPosition.y;
        sandDotsImage.DOFade(0f, 0f);

        // 1. HP（砂の量）の変動を監視して見た目を更新
        hpManager.HpCountProperty
            .Subscribe(hp => UpdateVisuals(hp))
            .AddTo(this);

        // 3. HPが尽きた（砂が落ちきった）時の回転演出
        // eventManagerにHP枯渇イベントがある前提
        EventManager.Instance.OnGameSetUpObservable // ※実際のイベント名に合わせてください
            .Subscribe(_ => OnSandDepleted(this.GetCancellationTokenOnDestroy()).Forget())
            .AddTo(this);
        
        // 2. ゲーム開始イベントで演出を開始
        EventManager.Instance.OnGameEventObservable.Subscribe(_ =>
        {
            ResetClock();
        }).AddTo(this);
    }

    /// <summary>
    /// HpManagerの値に基づいてUIを更新
    /// </summary>
    private void UpdateVisuals(float currentHp)
    {
        PlaySandFlowAnimation();
        float ratio = currentHp / hpManager.HpMax;

        // 砂の量の同期
        fillTopImage.fillAmount = ratio;
        fillBottomImage.fillAmount = 1f - ratio;

        // 山の演出（砂の減りに合わせて山が沈む/小さくなる表現）
        sandPyramidRect.anchoredPosition = new Vector2(0, defaultSandPyramidYPos * ratio);
        sandPyramidRect.localScale = new Vector3(1f, Mathf.Clamp01(1f - ratio), 1f);
    }

    /// <summary>
    /// 砂が流れる中央のドット演出
    /// </summary>

    private void PlaySandFlowAnimation()
    {
        // すでに再生中なら、何もしないでリターンする
        if (isFlowing) return;

        isFlowing = true; // 「再生中」にする

        sandDotsImage.DOKill();
        sandDotsImage.DOFade(1f, 0.5f);
    
        sandDotsImage.material.DOKill();
        sandDotsImage.material.DOOffset(Vector2.down * 10f, 5f)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Incremental);
    }

// 砂を止めるとき用のメソッドも作っておくと便利です
    private void StopSandFlowAnimation()
    {
        isFlowing = false; // フラグを戻す
        sandDotsImage.DOKill();
        sandDotsImage.DOFade(0f, 0.5f);
        transform.DOKill();
        sandDotsImage.material.DOKill();
    }

    /// <summary>
    /// 砂がなくなった時の回転アニメーション
    /// </summary>
    public async UniTask OnSandDepleted(CancellationToken ct)
    {
        // 開始時にフラグを立てる
        _isAnimating.Value = true;

        try 
        {
            StopSandFlowAnimation();
            sandDotsImage.DOFade(0f, 0.2f);

            // 回転を待機
            await transform.DORotate(Vector3.forward * -180f, 1.5f, RotateMode.FastBeyond360)
                .OnStart(() =>
                {
                    AudioManager.Instance.PlaySe(sandClockSe); 
                })
                .From(Vector3.zero)
                .SetEase(Ease.InOutBack)
                .ToUniTask(cancellationToken: ct);

            // 必要であればここで次の処理
            // hpManager.RestartHp(); 
            // PlaySandFlowAnimation();
        }
        finally 
        {
            // 正常終了しても、途中でキャンセルされても、必ずフラグを下ろす
            _isAnimating.Value = false;
            Debug.Log(IsAnimating);
        }
    }

    public void ResetClock()
    {
        transform.DOKill();
        transform.rotation = Quaternion.Euler(Vector3.zero);
        sandDotsImage.DOFade(0f, 0f);
        // HpManager側のリセットはHpManager.StopHpMethodなどで別途行う
    }
}
