using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public enum Difficulty
    {
        Normal,
        Hard,
    }

    // 難易度ごとの調整値。Normal / Hard それぞれ別のアセットを作って、インスペクターで調整する
    // 既定値は従来のノーマルと同じ（アセット未設定でも今までどおり動く）
    [CreateAssetMenu(fileName = "DifficultySettings", menuName = "Scriptable Objects/DifficultySettings")]
    // 同じフォルダの SpawnObjectData などと同様に、名前空間 ...Core.System.ScriptableObject と衝突しないよう UnityEngine. を付ける
    public class DifficultySettings : UnityEngine.ScriptableObject
    {
        // ─────────────────────────────
        // 基本
        // ─────────────────────────────
        [Header("■ 基本")]
        public Difficulty difficulty = Difficulty.Normal;

        // ─────────────────────────────
        // ハート（HealthManager。0になるとゲームオーバー）
        // ─────────────────────────────
        [Header("■ ハート（Health）")]
        [Tooltip("ハートの最大値。ゲーム開始時はこの値で満タンになる")]
        public float healthMax = 1000f;

        // ─────────────────────────────
        // 砂時計（HpManager。0になると時間切れ）
        // ─────────────────────────────
        [Header("■ 砂時計（Hp / 時間切れ）")]
        [Tooltip("砂時計の最大値。Lapの開始ごとにこの値で満タンになる")]
        public float hpMax = 4000f;
        [Tooltip("砂時計が減る速さ（初期値と、Lapごとの加速）の倍率")]
        public float dpsRateMultiplier = 1f;
        [Tooltip("時間切れになったら、その場でゲームオーバーにする（旗を全部取っているときは除く）")]
        public bool instantDeathOnTimeout = false;

        // ─────────────────────────────
        // ダメージ（敵・トゲに当たったとき）
        // ─────────────────────────────
        [Header("■ ダメージ倍率")]
        [Tooltip("ハートが減る量の倍率")]
        public float healthDamageMultiplier = 1f;
        [Tooltip("砂時計が減る量の倍率")]
        public float hpDamageMultiplier = 1f;

        // ─────────────────────────────
        // 追加されるオブジェクト数（Lapごとに増える）
        // ─────────────────────────────
        [Header("■ 追加されるオブジェクト数")]
        public float initialMinCount = 6f;
        public float initialMaxCount = 12f;
        [Tooltip("Lapごとに増える幅（AddObjectManager側の値に掛ける）")]
        public float countIncrementMultiplier = 1f;
    }
}
