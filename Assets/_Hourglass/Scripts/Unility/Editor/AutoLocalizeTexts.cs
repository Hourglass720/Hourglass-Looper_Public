#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.SceneManagement;

namespace _Hourglass.Scripts.Unility.Editor
{
    // TMP_Text の文言が UIText テーブルの日本語/英語どちらかと完全一致したら、
    // LocalizeStringEvent を付けてキーを設定し、更新先を TMP_Text.text にする。
    // 一致しない/複数キーに一致するものは付けず、Library/AutoLocalizeReport.txt に書き出す。
    public static class AutoLocalizeTexts
    {
        private const string TableName = "UIText";
        private const string PrefabRoot = "Assets/_Hourglass/Prefabs";
        private const string SceneRoot = "Assets/_Hourglass/Scenes";
        private const string ReportPath = "Library/AutoLocalizeReport.txt";

        // コードが実行時に文字を書き換えるテキスト。ここに付けるとコードの値と取り合うので対象外にする
        // (Lbl_ScoreBonus: UIScoreBonusDisplay が CoinBonus / TimeBonus / LapBonus を入れる)
        // (TMP_AddBlock_Times: 見た目の仮文字 "Menu" が入っているだけで、実行時は数字に置き換わる)
        private static readonly HashSet<string> CodeDrivenNames = new HashSet<string> { "Lbl_ScoreBonus", "TMP_AddBlock_Times" };

        [MenuItem("Hourglass/Localization/Auto Attach (Dry Run)")]
        private static void DryRun() => Run(false);

        [MenuItem("Hourglass/Localization/Auto Attach (Apply)")]
        private static void Apply()
        {
            if (!EditorUtility.DisplayDialog("Auto Attach",
                    "Prefabs / Scenes に LocalizeStringEvent を一括で付けて保存します。\n先にコミットかバックアップを取ってから実行してください。",
                    "実行", "キャンセル")) return;
            Run(true);
        }

        private sealed class Report
        {
            public int Attached, AlreadyLocalized, NoLetters, InInstance;
            public readonly List<string> Matched = new List<string>();
            public readonly List<string> Ambiguous = new List<string>();
            public readonly List<string> Unmatched = new List<string>();
        }

        private static void Run(bool apply)
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
            if (collection == null)
            {
                Debug.LogError($"[AutoLocalize] String Table '{TableName}' が見つかりません");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var map = BuildMap(collection);
            var report = new Report();
            var originalScene = SceneManager.GetActiveScene().path;

            try
            {
                foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { PrefabRoot }))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (path.Contains("BuckUp") || path.Contains("Backup")) continue;

                    var root = PrefabUtility.LoadPrefabContents(path);
                    try
                    {
                        var texts = root.GetComponentsInChildren<TMP_Text>(true);
                        var changed = Process(texts, path, map, collection, apply, report);
                        if (apply && changed) PrefabUtility.SaveAsPrefabAsset(root, path);
                    }
                    finally
                    {
                        PrefabUtility.UnloadPrefabContents(root);
                    }
                }

                foreach (var s in EditorBuildSettings.scenes)
                {
                    if (!s.enabled || !s.path.StartsWith(SceneRoot)) continue;

                    var scene = EditorSceneManager.OpenScene(s.path, OpenSceneMode.Single);
                    var texts = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)).ToArray();
                    var changed = Process(texts, s.path, map, collection, apply, report);
                    if (apply && changed)
                    {
                        EditorSceneManager.MarkSceneDirty(scene);
                        EditorSceneManager.SaveScene(scene);
                    }
                }
            }
            finally
            {
                if (!string.IsNullOrEmpty(originalScene)) EditorSceneManager.OpenScene(originalScene, OpenSceneMode.Single);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
            }

            WriteReport(report, apply);
        }

        // 正規化した文言 → キー一覧（日本語・英語の両方から引ける）
        private static Dictionary<string, List<string>> BuildMap(StringTableCollection collection)
        {
            var map = new Dictionary<string, List<string>>();
            foreach (var table in collection.StringTables)
            {
                foreach (var entry in collection.SharedData.Entries)
                {
                    var value = table.GetEntry(entry.Id)?.Value;
                    if (string.IsNullOrEmpty(value)) continue;

                    var norm = Normalize(value);
                    if (!map.TryGetValue(norm, out var keys)) map[norm] = keys = new List<string>();
                    if (!keys.Contains(entry.Key)) keys.Add(entry.Key);
                }
            }
            return map;
        }

        private static string Normalize(string s) => Regex.Replace(s ?? "", @"\s+", " ").Trim();

        private static bool Process(IEnumerable<TMP_Text> texts, string where, Dictionary<string, List<string>> map,
            StringTableCollection collection, bool apply, Report report)
        {
            var changed = false;
            var setter = typeof(TMP_Text).GetProperty("text").GetSetMethod();

            foreach (var tmp in texts)
            {
                var go = tmp.gameObject;

                // 入れ子プレハブの中身は、そのプレハブ自身を処理した時に付く（二重に付けない）
                if (PrefabUtility.IsPartOfPrefabInstance(go)) { report.InInstance++; continue; }
                if (go.GetComponentInParent<TMP_InputField>() != null) continue;
                if (CodeDrivenNames.Contains(go.name)) continue;
                if (go.GetComponent<LocalizeStringEvent>() != null) { report.AlreadyLocalized++; continue; }

                var text = Normalize(tmp.text);
                if (!Regex.IsMatch(text, @"\p{L}")) { report.NoLetters++; continue; }

                var label = $"{where} : {GetPath(go)} : \"{text}\"";

                if (!map.TryGetValue(text, out var keys))
                {
                    var hint = Hint(text, map);
                    report.Unmatched.Add(hint == null ? label : $"{label}  (候補: {hint})");
                    continue;
                }
                if (keys.Count > 1)
                {
                    var picked = Disambiguate(where, keys);
                    if (picked == null)
                    {
                        report.Ambiguous.Add($"{label}  (キー候補: {string.Join(" | ", keys)})");
                        continue;
                    }
                    keys = new List<string> { picked };
                }

                report.Matched.Add($"{label} -> {keys[0]}");
                report.Attached++;
                if (!apply) continue;

                var evt = ObjectFactory.AddComponent<LocalizeStringEvent>(go);
                evt.StringReference = new LocalizedString(collection.TableCollectionNameReference, keys[0]);
                var action = (UnityAction<string>)Delegate.CreateDelegate(typeof(UnityAction<string>), tmp, setter);
                UnityEventTools.AddPersistentListener(evt.OnUpdateString, action);
                // 既定の「再生中のみ」だとエディタで言語を切り替えても変わらないので、エディタでも更新する
                evt.OnUpdateString.SetPersistentListenerState(evt.OnUpdateString.GetPersistentEventCount() - 1,
                    UnityEventCallState.EditorAndRuntime);
                EditorUtility.SetDirty(evt);
                changed = true;
            }
            return changed;
        }

        // 同じ文言のキーが複数ある時の振り分け: GameScene は game_*、それ以外(プレハブ)は common_* を使う
        private static string Disambiguate(string where, List<string> keys)
        {
            var prefix = where.EndsWith("GameScene.unity") ? "game_" : "common_";
            var hits = keys.Where(k => k.StartsWith(prefix)).ToList();
            return hits.Count == 1 ? hits[0] : null;
        }

        // 「Desert Block ×」「Lava Block :」のように末尾の記号だけ違う場合の手がかり
        private static string Hint(string text, Dictionary<string, List<string>> map)
        {
            var stripped = Normalize(Regex.Replace(text, @"[\s:：×xX]+$", ""));
            if (stripped.Length == 0 || stripped == text) return null;
            return map.TryGetValue(stripped, out var keys) ? $"{string.Join(" | ", keys)} + 末尾の記号" : null;
        }

        private static string GetPath(GameObject go)
        {
            var sb = new StringBuilder(go.name);
            for (var t = go.transform.parent; t != null; t = t.parent) sb.Insert(0, t.name + "/");
            return sb.ToString();
        }

        private static void WriteReport(Report r, bool apply)
        {
            var sb = new StringBuilder();
            sb.AppendLine(apply ? "== Apply ==" : "== Dry Run ==");
            sb.AppendLine($"付与{(apply ? "済み" : "予定")}: {r.Attached}");
            sb.AppendLine($"既に対応済み: {r.AlreadyLocalized}");
            sb.AppendLine($"文字なし(数字・記号のみ)でスキップ: {r.NoLetters}");
            sb.AppendLine($"入れ子プレハブ内でスキップ: {r.InInstance}");
            sb.AppendLine($"テーブルに無い: {r.Unmatched.Count}");
            sb.AppendLine($"キーが複数ありスキップ: {r.Ambiguous.Count}");
            sb.AppendLine();
            sb.AppendLine("-- 付与" + (apply ? "した" : "する") + "もの --");
            r.Matched.ForEach(l => sb.AppendLine(l));
            sb.AppendLine();
            sb.AppendLine("-- キーが複数あって決められないもの --");
            r.Ambiguous.ForEach(l => sb.AppendLine(l));
            sb.AppendLine();
            sb.AppendLine("-- テーブルに無いもの(キー追加が必要) --");
            r.Unmatched.ForEach(l => sb.AppendLine(l));

            File.WriteAllText(ReportPath, sb.ToString(), new UTF8Encoding(false));
            Debug.Log($"[AutoLocalize] {(apply ? "付与" : "付与予定")} {r.Attached} / 対応済み {r.AlreadyLocalized} / " +
                      $"テーブルに無い {r.Unmatched.Count} / キー複数 {r.Ambiguous.Count}  詳細: {ReportPath}");
        }
    }
}
#endif
