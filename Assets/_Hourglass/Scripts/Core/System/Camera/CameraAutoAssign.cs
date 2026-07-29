using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Camera
{
    public class CameraAutoAssign : MonoBehaviour
    {
        private Canvas _canvas;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            _canvas = GetComponent<Canvas>();
            SceneTransitionManager.Instance.OnSceneTransitionCompleted.Subscribe(_ =>
            {
                AssignCamera();
                Debug.Log($"{nameof(CameraAutoAssign)}: OnSceneTransitionCompleted");
            }).AddTo(this);
        }
        
        // シーンが切り替わった時にUIを持ち越している（DontDestroyOnLoad）場合
        // もしくは、後からカメラをセットし直したい時に呼ぶメソッド
        public void AssignCamera()
        {
            //DontDestroyOnLoad(gameObject);
            Debug.Log(_canvas.renderMode);
            
            // カメラがMissing、またはNoneの場合にのみ実行
            if (_canvas.worldCamera == null)
            {
                // シーン内のMainCameraを自動取得
                _canvas.worldCamera = UnityEngine.Camera.main;
                    
                // Overlay化を防ぐため、距離も再設定
                _canvas.planeDistance = 1f;
                    
                Debug.Log($"{_canvas.name} にカメラを再割り当てしました。");
            }
            // Render ModeがScreen Space - Cameraの時だけ実行
            // if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
            // {
            //     // シーン内のタグが "MainCamera" のカメラを探して割り当て
            //     canvas.worldCamera = Camera.main;
            //
            //     // UIを最前面に出すためにPlane Distanceを調整（例：5）
            //     //canvas.planeDistance = 5f;
            //
            //     // ログを出しておくとデバッグが楽になります
            //     if (canvas.worldCamera != null) {
            //         Debug.Log($"{gameObject.name}: {canvas.worldCamera.name} を割り当てました");
            //     } else {
            //         Debug.LogWarning($"{gameObject.name}: メインカメラが見つかりません。Tagを確認してください");
            //     }
            //}
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
