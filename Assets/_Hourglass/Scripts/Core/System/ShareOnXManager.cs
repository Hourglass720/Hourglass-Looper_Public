using UnityEngine;
using UnityEngine.Networking;

namespace _Hourglass.Scripts.Core.System
{
    public class ShareOnXManager : MonoBehaviour
    {
        // 投稿文は UIText テーブルの share_text（選択中の言語）を使い、ハッシュタグは遊んでいるサイトで決める
        [Header("unityroom")]
        [SerializeField] private string jpHashTags = "unityroom,HourglassLooper";

        [Header("itch.io")]
        [SerializeField] private string enHashTags = "indiedev,itchio,HourglassLooper";

        public void Tweet()
        {
            if (LapManager.Instance == null || ScoreManager.Instance == null)
            {
                Debug.LogError("LapManager or ScoreManager is null.");
                return;
            }

            int laps = LapManager.Instance.LapCountProperty.Value;
            int score = ScoreManager.Instance.ScoreCountProperty.Value;

            string currentUrl = Application.absoluteURL;

            if (string.IsNullOrEmpty(currentUrl))
            {
                currentUrl = "https://unityroom.com";
            }

            string message = LanguageManager.GetText("share_text", laps, score);
            string gameUrl = currentUrl.Split('?')[0];

            // --- unityroom用 / itch.io・その他 ---
            string hashTags = currentUrl.Contains("unityroom.com") ? jpHashTags : enHashTags;

            OpenTwitterWebIntent(message, hashTags, gameUrl);
        }

        private void OpenTwitterWebIntent(string text, string tags, string url)
        {
            string escapedText = UnityWebRequest.EscapeURL(text);
            string escapedUrl = UnityWebRequest.EscapeURL(url);

            string tweetUrl =
                $"https://twitter.com/intent/tweet?text={escapedText}&hashtags={tags}&url={escapedUrl}";

#if UNITY_WEBGL && !UNITY_EDITOR
            Application.ExternalEval($"window.open('{tweetUrl}','_blank')");
#else
            Application.OpenURL(tweetUrl);
#endif
        }
    }
}
