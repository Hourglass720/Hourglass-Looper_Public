using System;
using System.Collections.Generic;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Unility;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.Title.UI
{
    // カーソルを乗せているボタンのモードの、ベストスコアを出す。リストにないボタンに乗せたときや、乗せていないときは、何も出さない
    // ラベルと数字を、まとめて持つオブジェクトに付ける
    public class TitleBestScoreText : MonoBehaviour
    {
        [Serializable]
        public class Target
        {
            public Button button;            // ベストスコアを出すボタン
            public Difficulty difficulty;    // このボタンのモード
        }

        [SerializeField] private TitleModeHover hover;
        [SerializeField] private List<Target> targets = new List<Target>();   // ベストスコアを出すボタンと、そのモード
        [SerializeField] private TextMeshProUGUI labelText;   // 「ベストスコア:」のラベル（乗せている間だけ表示。常に出すなら、空のままでよい）
        [SerializeField] private TextMeshProUGUI valueText;   // ベストスコアの数字

        void Start()
        {
            if (hover == null) return;

            hover.Hovered
                .Subscribe(Refresh)
                .AddTo(this);
        }

        private void Refresh(TitleModeHover.Entry entry)
        {
            // 乗っているボタンが、リストにあるときだけ表示する
            var target = entry == null ? null : targets.Find(t => t.button == entry.button);
            bool isShowing = target != null;

            if (valueText != null) valueText.text = isShowing ? GameConfig.GetBestScore(target.difficulty).ToString() : "";
            if (labelText != null) labelText.enabled = isShowing;
        }
    }
}
