using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Camera
{
    [ExecuteAlways] // エディタ上でもリアルタイムに反映されるようになります
    public class AspectRatioController : MonoBehaviour
    {
        public float targetAspectX = 16.0f;
        public float targetAspectY = 9.0f;

        void Update()
        {
            float targetAspect = targetAspectX / targetAspectY;
        
            // 現在のウィンドウのアスペクト比
            float windowAspect = (float)Screen.width / (float)Screen.height;
            // 現在の比率 / ターゲット比率
            float scaleHeight = windowAspect / targetAspect;

            UnityEngine.Camera camera = GetComponent<UnityEngine.Camera>();

            if (scaleHeight < 1.0f)
            {
                // 縦に長い場合（上下に黒帯）
                Rect rect = camera.rect;
                rect.width = 1.0f;
                rect.height = scaleHeight;
                rect.x = 0;
                rect.y = (1.0f - scaleHeight) / 2.0f;
                camera.rect = rect;
            }
            else
            {
                // 横に長い場合（左右に黒帯）
                float scaleWidth = 1.0f / scaleHeight;
                Rect rect = camera.rect;
                rect.width = scaleWidth;
                rect.height = 1.0f;
                rect.x = (1.0f - scaleWidth) / 2.0f;
                rect.y = 0;
                camera.rect = rect;
            }
        }
    }
}
