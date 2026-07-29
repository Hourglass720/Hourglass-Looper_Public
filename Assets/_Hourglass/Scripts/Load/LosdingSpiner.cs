using UnityEngine;

namespace _Hourglass.Scripts.Load
{
    public class LoadingSpinner : MonoBehaviour
    {
        [SerializeField] private float rotationSpeed = 200f; // 回転速度

        void Update()
        {
            // Z軸を中心に回転させる（反時計回りの場合は正の数、時計回りの場合は負の数）
            transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime);
        }
    }
}
