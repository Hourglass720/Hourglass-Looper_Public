using _Hourglass.Scripts.Core.System.Audio;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay
{
    public class Bomb : MonoBehaviour
    {
        private Rigidbody2D _rb;

        [SerializeField] private GameObject attackPrefab;
        [SerializeField] private AudioClip explosionSe;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public void SetHeldState(bool isHeld)
        {
            _rb.simulated = !isHeld;
        }
        
        void OnCollisionEnter2D(Collision2D collision)
        {
            DestroySelf();
        }

        public void DestroySelf()
        {
            if(attackPrefab != null) Instantiate(attackPrefab,transform.position, Quaternion.identity);
            AudioManager.Instance.PlaySe(explosionSe);
            Destroy(gameObject);
        }
    }
}
