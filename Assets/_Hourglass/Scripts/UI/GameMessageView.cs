using _Hourglass.Scripts.UI.Prefab;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    public class GameMessageView : MonoBehaviour
    {
        [SerializeField] private SingleMessageItem messagePrefab; // プレハブをアサイン
        [SerializeField] private Transform container; // 文字を出す親要素（Canvasなど）

        public void ShowMessage(string message, Color color, float duration = 1.0f)
        {
            // プレハブを生成
            var item = Instantiate(messagePrefab, container);
            
            // 演出開始
            item.Play(message, color, duration);
        }
    }
}