using _Hourglass.Scripts.Core.System;
using TMPro;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    // 今遊んでいるモード（ノーマル / ハード）の名前を表示する。言語を切り替えたら、その場で書き換わる
    // 表示したいテキスト（TextMeshPro）と同じオブジェクトに付ける
    public class UIModeText : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI modeText;

        [Tooltip("オン: 言語に合わせて、ノーマルモード / Normal Mode などと出す。オフ: 言語に関係なく、Normal / Hard と出す")]
        [SerializeField] private bool useLocalization = true;

        void Awake()
        {
            if (modeText == null) modeText = GetComponent<TextMeshProUGUI>();
        }

        void OnEnable()
        {
            // 言語が切り替わるたびに書き換える。このオブジェクトが無効になったら、自動で購読をやめる
            // 言語に関係なく同じ文字を出すときは、書き換える必要がないので、購読しない
            if (useLocalization)
            {
                LanguageManager.OnLocaleChanged
                    .TakeUntilDisable(this)
                    .Subscribe(_ => Refresh());
            }

            Refresh();
        }

        private void Refresh()
        {
            // タイトルを通らずに再生したとき（難易度が未選択のとき）は、何も出さない
            if (modeText == null || GameDifficulty.CurrentSettings == null) return;

            modeText.text = useLocalization
                ? LanguageManager.GetModeName(GameDifficulty.Current)
                : GameDifficulty.Current.ToString();
        }
    }
}
