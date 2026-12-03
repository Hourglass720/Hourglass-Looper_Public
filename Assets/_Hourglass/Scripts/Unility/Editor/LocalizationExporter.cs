#if UNITY_EDITOR
using System.IO;
using System.Text;
using _Hourglass.Scripts.Core.System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Localization;
using UnityEngine;

namespace _Hourglass.Scripts.Unility.Editor
{
    // Localization Tables の UIText を、実行時に読む Resources の JSON へ書き出す
    // 文言の編集は今まで通り Localization Tables で行い、ビルド時に自動で反映される
    public class LocalizationExporter : IPreprocessBuildWithReport
    {
        private const string TableName = "UIText";
        private const string OutputPath = "Assets/_Hourglass/Resources/" + LanguageManager.ResourcePath + ".json";

        public int callbackOrder => -100;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (!Export()) throw new BuildFailedException("[LocalizationExporter] 翻訳データを書き出せませんでした");
        }

        [MenuItem("Hourglass/Localization/Export To Resources")]
        private static void ExportFromMenu() => Export();

        // コマンドラインのビルドからも呼べるようにしておく
        public static void ExportBatch()
        {
            if (!Export()) EditorApplication.Exit(1);
        }

        public static bool Export()
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
            var en = collection != null ? collection.GetTable(LanguageManager.English) as UnityEngine.Localization.Tables.StringTable : null;
            var ja = collection != null ? collection.GetTable(LanguageManager.Japanese) as UnityEngine.Localization.Tables.StringTable : null;
            if (en == null || ja == null)
            {
                Debug.LogError($"[LocalizationExporter] String Table '{TableName}' の en / ja が見つかりません");
                return false;
            }

            var file = new LanguageManager.TextFile();
            foreach (var shared in collection.SharedData.Entries)
            {
                file.entries.Add(new LanguageManager.Entry
                {
                    key = shared.Key,
                    en = en.GetEntry(shared.Id)?.Value ?? "",
                    ja = ja.GetEntry(shared.Id)?.Value ?? ""
                });
            }

            var json = JsonUtility.ToJson(file, true);
            if (File.Exists(OutputPath) && File.ReadAllText(OutputPath, Encoding.UTF8) == json) return true;

            Directory.CreateDirectory(Path.GetDirectoryName(OutputPath));
            File.WriteAllText(OutputPath, json, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(OutputPath);
            Debug.Log($"[LocalizationExporter] {file.entries.Count} 件を書き出しました: {OutputPath}");
            return true;
        }
    }
}
#endif
