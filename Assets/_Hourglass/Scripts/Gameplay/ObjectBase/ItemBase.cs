using _Hourglass.Scripts.Gameplay.Player;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase
{
    public class ItemBase : SpawnedObjectBase
    {
        // Update is called once per frame
        void Update()
        {
        
        }
        
        void OnTriggerStay2D(Collider2D other) // 2Dの場合は OnTriggerEnter2D
        {
            if (other.CompareTag("Player"))
            {
                // (1) 衝突相手のタグが「PlayerAttack」であるかを確認
                PlayerMoveController playerMoveController = other.GetComponent<PlayerMoveController>();

                if (playerMoveController != null)
                {
                    OnCollected();
                }
            }
        }
        
        protected virtual void OnCollected()
        {
            RemoveFromGrid();
            DestroySelf();
        }
    }
}
