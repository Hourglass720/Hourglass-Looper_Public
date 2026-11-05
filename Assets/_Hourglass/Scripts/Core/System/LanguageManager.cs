using System;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine.Localization;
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

        // 言語が切り替わったことを知らせる（引数は新しく選ばれた言語）
        // Unity Localization のイベントを UniRx に変えて公開する。購読する側は、TakeUntilDisable などで購読を止める
        public static IObservable<Locale> OnLocaleChanged =>
            Observable.FromEvent<Locale>(
                handler => LocalizationSettings.SelectedLocaleChanged += handler,
                handler => LocalizationSettings.SelectedLocaleChanged -= handler);

        // モード（ノーマル / ハード）の表示名
        public static string GetModeName(Difficulty difficulty)
        {
            return GetText(difficulty == Difficulty.Hard ? "mode_hard" : "mode_normal");
        }
    }
}
