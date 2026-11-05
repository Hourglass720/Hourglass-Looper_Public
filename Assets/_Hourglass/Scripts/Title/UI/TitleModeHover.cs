using System;
using System.Collections.Generic;
using UniRx;
using UniRx.Triggers;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.Title.UI
{
    // スタートボタンにカーソルを乗せたことを見張って、「今、どのモードのボタンに乗っているか」を公開する
    // 説明やベストスコアの表示は、この値を見る部品（TitleModeDescriptionText / TitleBestScoreText）が担当する
    // 1か所に付けて、リストに「ボタン・説明のキー」を並べる
    public class TitleModeHover : MonoBehaviour
    {
        [Serializable]
        public class Entry
        {
            public Button button;            // カーソルを乗せるボタン
            public string descriptionKey;    // このボタンの説明（Localization Tables の UIText のキー）
        }

        [SerializeField] private List<Entry> entries = new List<Entry>();

        // 今カーソルが乗っているボタンの設定。どのボタンにも乗っていないときは null
        private readonly ReactiveProperty<Entry> _hovered = new ReactiveProperty<Entry>(null);
        public IReadOnlyReactiveProperty<Entry> Hovered => _hovered;

        void Start()
        {
            foreach (var entry in entries)
            {
                if (entry.button == null) continue;

                var current = entry;
                entry.button.OnPointerEnterAsObservable()
                    .Subscribe(_ => _hovered.Value = current)
                    .AddTo(this);

                entry.button.OnPointerExitAsObservable()
                    .Subscribe(_ => Release(current))
                    .AddTo(this);

                // ボタンが無効になったとき（選択画面が開いたときなど）も、乗っていない扱いにする
                entry.button.OnDisableAsObservable()
                    .Subscribe(_ => Release(current))
                    .AddTo(this);
            }
        }

        // 外れたのが、今乗っているボタンのときだけ、「どこにも乗っていない」に戻す
        // （ボタンからボタンへ移ったときに、先に出る Exit が、次の Enter を消さないようにするため）
        private void Release(Entry entry)
        {
            if (_hovered.Value == entry) _hovered.Value = null;
        }
    }
}
