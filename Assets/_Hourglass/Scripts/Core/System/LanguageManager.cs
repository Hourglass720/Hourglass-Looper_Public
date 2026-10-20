using Cysharp.Threading.Tasks;
using UnityEngine.Localization.Settings;

namespace _Hourglass.Scripts.Core.System
{
    public static class LanguageManager
    {
        // Localization Tables で作った String Table Collection の名前
        public const string TableName = "UIText";

        public const string English = "en";
        public const string Japanese = "ja";

        // 言語を切り替える（Player Pref Locale Selector により次回起動時も復元される）
        public static async UniTask ChangeLanguageAsync(string code)
        {
            await LocalizationSettings.InitializationOperation.Task;
            var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
            if (locale != null) LocalizationSettings.SelectedLocale = locale;
        }

        // コードから文言を取得する（args は Smart String の {0}, {1} ... に入る）
        // テーブルは Preload 済みである前提（WebGL では同期読み込みができないため）
        public static string GetText(string key, params object[] args)
        {
            return LocalizationSettings.StringDatabase.GetLocalizedString(TableName, key, args);
        }
    }
}
