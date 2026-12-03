using UnityEngine;
using UnityEngine.Networking;

namespace _Hourglass.Scripts.Core.System
{
    public class ShareOnXManager : MonoBehaviour
    {
        // 投稿文は UIText テーブルの share_text（選択中の言語）を使い、ハッシュタグは遊んでいるサイトで決める
        // Application.absoluteURL はゲーム本体を埋め込んだ枠のURL（*.play.unityroom.com など）なので、
        // 投稿するリンクにはここで指定した公開ページのURLを使う
        [Header("unityroom")]
        [Tooltip("公開ページのURL（例: https://unityroom.com/games/ゲームID）")]
        [SerializeField] private string unityroomPageUrl = "";
        [SerializeField] private string jpHashTags = "unityroom,HourglassLooper";

        [Header("itch.io")]
        [Tooltip("公開ページのURL（例: https://ユーザー名.itch.io/ゲーム名）")]
        [SerializeField] private string itchPageUrl = "";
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

            // エディタ上では absoluteURL が空になるので、unityroom扱いにする
            bool isUnityroom = string.IsNullOrEmpty(currentUrl) || currentUrl.Contains("unityroom.com");

            string message = LanguageManager.GetText("share_text", laps, score);

            // --- unityroom用 / itch.io・その他 ---
            string hashTags = isUnityroom ? jpHashTags : enHashTags;
            string gameUrl = isUnityroom ? GetUnityroomUrl() : GetOtherSiteUrl(currentUrl);

            OpenTwitterWebIntent(message, hashTags, gameUrl);
        }

        private string GetUnityroomUrl()
        {
            if (!string.IsNullOrEmpty(unityroomPageUrl))
            {
                return unityroomPageUrl;
            }

            // 未設定でも枠のURLは投稿しない（見慣れないドメインで、不審なリンクに見えるため）
            Debug.LogWarning("unityroomPageUrl is not set.");
            return "https://unityroom.com";
        }

        private string GetOtherSiteUrl(string currentUrl)
        {
            return string.IsNullOrEmpty(itchPageUrl) ? currentUrl.Split('?')[0] : itchPageUrl;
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
