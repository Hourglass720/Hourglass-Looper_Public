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
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
