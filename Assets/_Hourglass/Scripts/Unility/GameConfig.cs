using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Unility
{
    public static class GameConfig
    {
        private const string BGMKey = "BGMVolume";
        private const string SeKey = "SEVolume";

        private const string BestScoreKey = "BestScore";
        private const string BestLapKey = "BestLap";
        private const string RunSaveKey = "RunSave";

        public static readonly ReactiveProperty<float> BGMVolume;
        public static readonly ReactiveProperty<float> SeVolume;

        public static int BestScore { get; private set; }
        public static int BestLap { get; private set; }

        static GameConfig()
        {
            BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
            BestLap = PlayerPrefs.GetInt(BestLapKey, 0);

            // ロード処理
            BGMVolume = new ReactiveProperty<float>(PlayerPrefs.GetFloat(BGMKey, 0.5f));
            SeVolume = new ReactiveProperty<float>(PlayerPrefs.GetFloat(SeKey, 0.5f));

            // .AddTo() を削除して Subscribe で止める
            BGMVolume.Skip(1).Subscribe(v => {
                PlayerPrefs.SetFloat(BGMKey, v);
                PlayerPrefs.Save(); // 念のため Save も呼んでおくと確実です
            });

            SeVolume.Skip(1).Subscribe(v => {
                PlayerPrefs.SetFloat(SeKey, v);
                PlayerPrefs.Save();
            });
        }

        // 過去最高を超えていれば更新して保存する
        public static void TryUpdateBest(int score, int laps)
        {
            bool changed = false;
            if (score > BestScore)
            {
                BestScore = score;
                PlayerPrefs.SetInt(BestScoreKey, score);
                changed = true;
            }
            if (laps > BestLap)
            {
                BestLap = laps;
                PlayerPrefs.SetInt(BestLapKey, laps);
                changed = true;
            }
            if (changed) PlayerPrefs.Save();
        }

        // --- 「セーブして終了」のデータ ---
        public static bool HasRunSave => PlayerPrefs.HasKey(RunSaveKey);

        // タイトルの「つづきから」で立て、ゲームシーンの開始時に EventManager が消費する
        public static bool IsResumeRequested { get; set; }

        public static void SaveRun(SaveData data)
        {
            PlayerPrefs.SetString(RunSaveKey, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        // セーブが無い・壊れている・古い形式のときは null
        public static SaveData LoadRun()
        {
            if (!HasRunSave) return null;
            try
            {
                var data = JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(RunSaveKey));
                if (data == null || data.version != 1) return null;
                data.cells ??= new System.Collections.Generic.List<CellSave>();
                data.counters ??= new System.Collections.Generic.List<IntEntry>();
                return data;
            }
            catch (System.ArgumentException e)
            {
                Debug.LogWarning($"セーブデータを読み込めませんでした: {e.Message}");
                return null;
            }
        }

        public static void ClearRun()
        {
            if (!HasRunSave) return;
            PlayerPrefs.DeleteKey(RunSaveKey);
            PlayerPrefs.Save();
        }
    }
}