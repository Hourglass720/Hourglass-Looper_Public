using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Unility
{
    public static class GameConfig
    {
        private const string BGMKey = "BGMVolume";
        private const string SeKey = "SEVolume";

        public static readonly ReactiveProperty<float> BGMVolume;
        public static readonly ReactiveProperty<float> SeVolume;

        static GameConfig()
        {
            // ロード処理
            BGMVolume = new ReactiveProperty<float>(PlayerPrefs.GetFloat(BGMKey, 0.5f));
            SeVolume = new ReactiveProperty<float>(PlayerPrefs.GetFloat(SeKey, 0.5f));

            // .AddTo() を削除して Subscribe で止める
            BGMVolume.Skip(1).Subscribe(v => {
                PlayerPrefs.SetFloat(BGMKey, v);
                PlayerPrefs.Save(); // 念のため Save も呼んでおくと確実です
            });

            SeVolume.Skip(1).Subscribe(v => {
                PlayerPrefs.SetFloat(SeKey, v);
                PlayerPrefs.Save();
            });
        }
    }
}