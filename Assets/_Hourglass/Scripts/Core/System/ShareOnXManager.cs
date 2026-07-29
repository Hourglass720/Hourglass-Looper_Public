using UnityEngine;
using UnityEngine.Networking;

namespace _Hourglass.Scripts.Core.System
{
    public class ShareOnXManager : MonoBehaviour
    {
        [Header("Japanese (unityroom)")]
        [SerializeField] private string jpText1 = "「Hourglass Looper」で ";
        [SerializeField] private string jpText2 = " ラップし、スコア ";
        [SerializeField] private string jpText3 = " 点を獲得しました！";
        [SerializeField] private string jpHashTags = "unityroom,HourglassLooper";

        [Header("English (itch.io)")]
        [SerializeField] private string enText1 = "Reached ";
        [SerializeField] private string enText2 = " Laps with a score of ";
        [SerializeField] private string enText3 = " in Hourglass Looper!";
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

            if (currentUrl.Contains("unityroom.com"))
            {
                // --- unityroom用 ---
                string message = jpText1 + laps + jpText2 + score + jpText3;

                string gameUrl = currentUrl.Split('?')[0];

                OpenTwitterWebIntent(message, jpHashTags, gameUrl);
            }
            else
            {
                // --- itch.io / その他 ---
                string message = enText1 + laps + enText2 + score + enText3;

                string gameUrl = currentUrl.Split('?')[0];

                OpenTwitterWebIntent(message, enHashTags, gameUrl);
            }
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
