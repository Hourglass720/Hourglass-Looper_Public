using System;
using System.Collections.Generic;
using System.Globalization;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    // 翻訳は Resources の JSON から読む。unityroom は StreamingAssets を配信できず、Addressables が使えないため
    // JSON は Localization Tables の UIText から LocalizationExporter が書き出す（ビルド時にも自動で更新される）
    public static class LanguageManager
    {
        public const string ResourcePath = "Localization/UIText";

        public const string English = "en";
        public const string Japanese = "ja";

        // 以前の Player Pref Locale Selector と同じキー。遊んだ人の言語設定を引き継ぐ
        private const string PlayerPrefKey = "selected-locale";

        [Serializable]
        public class Entry
        {
            public string key;
            public string en;
            public string ja;
        }

        [Serializable]
        public class TextFile
        {
            public List<Entry> entries = new List<Entry>();
        }

        private static Dictionary<string, Entry> _entries;
        private static string _current;

        // 言語が切り替わったときに呼ばれる（引数は新しい言語コード）
        public static event Action<string> LanguageChanged;

        public static string CurrentLanguage => _current ??= LoadInitialLanguage();

        // 言語が切り替わったことを UniRx で知らせる。購読する側は、TakeUntilDisable などで購読を止める
        public static IObservable<string> OnLocaleChanged =>
            Observable.FromEvent<string>(
                handler => LanguageChanged += handler,
                handler => LanguageChanged -= handler);

        // Enter Play Mode でドメインリロードを切っていても、前回の状態を持ち越さない
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetState()
        {
            _entries = null;
            _current = null;
            LanguageChanged = null;
        }

        // 言語を切り替えて保存する（次回起動時も復元される）
        public static void ChangeLanguage(string code)
        {
            if (code != English && code != Japanese) return;
            if (code == CurrentLanguage) return;

            _current = code;
            PlayerPrefs.SetString(PlayerPrefKey, code);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke(code);
        }

        // コードから文言を取得する（args は {0}, {1} ... に入る）
        public static string GetText(string key, params object[] args)
        {
            var text = Lookup(key);
            return args == null || args.Length == 0
                ? text
                : string.Format(CultureInfo.InvariantCulture, text, args);
        }

        // モード（ノーマル / ハード）の表示名
        public static string GetModeName(Difficulty difficulty)
        {
            return GetText(difficulty == Difficulty.Hard ? "mode_hard" : "mode_normal");
        }

        private static string Lookup(string key)
        {
            if (string.IsNullOrEmpty(key)) return "";

            _entries ??= LoadEntries();
            if (!_entries.TryGetValue(key, out var entry))
            {
                Debug.LogWarning($"[LanguageManager] 翻訳キーが見つかりません: {key}");
                return key;
            }

            var text = CurrentLanguage == Japanese ? entry.ja : entry.en;
            return string.IsNullOrEmpty(text) ? entry.en ?? "" : text;
        }

        private static Dictionary<string, Entry> LoadEntries()
        {
            var map = new Dictionary<string, Entry>();
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                Debug.LogError($"[LanguageManager] Resources/{ResourcePath}.json が見つかりません");
                return map;
            }

            foreach (var entry in JsonUtility.FromJson<TextFile>(asset.text).entries)
            {
                map[entry.key] = entry;
            }
            Resources.UnloadAsset(asset);
            return map;
        }

        // 言語を選んだことがあればその言語、初回は英語で始める
        private static string LoadInitialLanguage()
        {
            var saved = PlayerPrefs.GetString(PlayerPrefKey, "");
            if (saved == English || saved == Japanese) return saved;
            return English;
        }
    }
}
