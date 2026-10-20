using System;
using System.Collections.Generic;
using UniRx;

namespace _Hourglass.Scripts.Unility
{
    // リザルト用カウンターをセーブデータに出し入れするための約束
    // キーは "接頭辞.項目名"。自分の接頭辞以外のキーは Import で無視する
    public interface ISaveCounter
    {
        void Export(List<IntEntry> list);
        void Import(string key, int value);
    }

    public static class SaveCounterUtil
    {
        public static void Export(string prefix, Dictionary<string, ReactiveProperty<int>> fields, List<IntEntry> list)
        {
            foreach (var kv in fields)
            {
                list.Add(new IntEntry { key = prefix + kv.Key, value = kv.Value.Value });
            }
        }

        public static void Import(string prefix, Dictionary<string, ReactiveProperty<int>> fields, string key, int value)
        {
            if (!key.StartsWith(prefix, StringComparison.Ordinal)) return;
            if (fields.TryGetValue(key.Substring(prefix.Length), out var property))
            {
                property.Value = value;
            }
        }

        public static void ExportDict(string prefix, Dictionary<string, int> dict, List<IntEntry> list)
        {
            foreach (var kv in dict)
            {
                list.Add(new IntEntry { key = prefix + kv.Key, value = kv.Value });
            }
        }

        public static void ImportDict(string prefix, Dictionary<string, int> dict, string key, int value)
        {
            if (!key.StartsWith(prefix, StringComparison.Ordinal)) return;
            dict[key.Substring(prefix.Length)] = value;
        }
    }
}
