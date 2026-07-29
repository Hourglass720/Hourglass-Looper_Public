using _Hourglass.Scripts.Unility;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Nested
{
    public class VolumeSelectionPanel : MonoBehaviour
    {
        [SerializeField] private Slider bgmSlider;
        [SerializeField] private Slider seSlider;

        void Start()
        {
            // --- BGMスライダーの制御 ---
            // 1. 初期値を現在の設定から反映
            bgmSlider.value = GameConfig.BGMVolume.Value;

            // 2. スライダーを動かしたらデータを更新
            bgmSlider.OnValueChangedAsObservable()
                .Subscribe(v => GameConfig.BGMVolume.Value = v)
                .AddTo(this);

            // --- SEスライダーの制御 ---
            seSlider.value = GameConfig.SeVolume.Value;
            seSlider.OnValueChangedAsObservable()
                .Subscribe(v => GameConfig.SeVolume.Value = v)
                .AddTo(this);
        }
    }
}
