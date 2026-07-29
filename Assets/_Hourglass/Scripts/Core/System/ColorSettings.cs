using UnityEngine; // System.Drawing ではなく UnityEngine に変更

namespace _Hourglass.Scripts.Core.System
{
    public static class ColorSettings
    {
        // UnityEngine.Color を使う
        public static readonly Color EvenColor = Color.green;
        public static readonly Color OddColor = Color.red;
        public static readonly Color CautionColor = Color.yellow;
    }
}
