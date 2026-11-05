using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    // 今遊んでいる難易度を持つ。調整値の中身は DifficultySettings、保存の仕組みは GameConfig が担当
    public static class GameDifficulty
    {
        // タイトルでスタートを押したときに決まる。アセット未設定のときは null のまま（Settings を読むと NullReferenceException になる）
        // 未設定のときに既定値（従来のノーマルの値）を作る処理は、使わないので止めてある。必要になったらコメントを外す
        // private static DifficultySettings _defaultSettings;
        public static DifficultySettings CurrentSettings { get; private set; }

        public static DifficultySettings Settings
        {
            get
            {
                // if (CurrentSettings != null) return CurrentSettings;
                // if (_defaultSettings == null) _defaultSettings = UnityEngine.ScriptableObject.CreateInstance<DifficultySettings>();
                // return _defaultSettings;
                return CurrentSettings;
            }
        }

        public static Difficulty Current => Settings.difficulty;
        public static bool IsHardMode => Current == Difficulty.Hard;

        public static void SetDifficulty(DifficultySettings settings) => CurrentSettings = settings;

        // 保存キーの後ろに付ける文字。ノーマルは付けない（既存の記録とセーブを引き継ぐ）。ハードだけ別枠にする
        public static string SaveKeySuffix => SaveKeySuffixFor(Current);

        // 難易度を指定して、保存キーの後ろに付ける文字を返す（まだ選んでいない難易度の記録を読むときに使う）
        public static string SaveKeySuffixFor(Difficulty difficulty) => difficulty == Difficulty.Normal ? "" : $"_{difficulty}";
    }
}
