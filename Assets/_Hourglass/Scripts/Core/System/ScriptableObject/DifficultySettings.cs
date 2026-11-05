using UnityEngine;
using UnityEngine.Serialization;

namespace _Hourglass.Scripts.Core.System
{
    public enum Difficulty
    {
        Normal,
        Hard,
    }

    // 難易度ごとの調整値。Normal / Hard それぞれ別のアセットを作って、インスペクターで調整する
    // 既定値は従来のノーマルと同じ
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
        [Tooltip("ゲーム開始時の、砂時計が減る速さ（1秒あたり）。最初のLapの制限時間 ≒ 砂時計の最大値 ÷ この値")]
        public float initialDpsRate = 100f;
        [Tooltip("Lapが進むごとに、砂時計が減る速さに足される量（1秒あたり）")]
        public float dpsRateIncreasePerLap = 1f;
        [Tooltip("砂時計が0になった（時間切れ）とき、ハートが減る量（旗を全部取っているときは除く）。ハートの最大値以上にすると、1回の時間切れでゲームオーバーになる")]
        public float timeoutHealthPenalty = 400f;

        // ─────────────────────────────
        // 敵・ダメージブロックのダメージ（敵やトゲに当たったとき）
        // 敵ごとのダメージ（Enemy / SpikeBlock の healthReduction・hpDamage）に、この倍率を掛ける
        // ─────────────────────────────
        [Header("■ 敵のダメージ（敵・トゲ・溶岩に当たったとき）")]
        [Tooltip("敵・トゲ・溶岩に当たったときに、ハートが減る量の倍率（敵ごとの値に掛ける）")]
        [FormerlySerializedAs("healthDamageMultiplier")]
        public float enemyHealthDamageMultiplier = 1f;
        [Tooltip("敵・トゲ・溶岩に当たったときに、砂時計が減る量の倍率（敵ごとの hpDamage に掛ける。今は全員 0 なので変えても効果なし）")]
        [FormerlySerializedAs("hpDamageMultiplier")]
        public float enemyHpDamageMultiplier = 1f;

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
