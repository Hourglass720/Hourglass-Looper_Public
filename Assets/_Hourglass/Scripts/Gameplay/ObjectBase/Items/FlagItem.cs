using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Counter;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Items
{
    public class FlagItem : ItemBase
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created

        // Update is called once per frame
        void Update()
        {
        
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("PlayerAttack"))
            {
                // (1) 衝突相手のタグが「PlayerAttack」であるかを確認
                AttackBase attackBase = other.GetComponent<AttackBase>();

                if (attackBase != null)
                {
                    OnCollected();
                }
            }
        }
        
        protected override void OnCollected()
        {
            //currentHealth -= amount;
            //Debug.Log(gameObject.name + " がダメージを受けました。残りHP: " + currentHealth);
        
            // if (currentHealth <= 0)
            // {
            FlagManager.Instance.TryChangeFlagItemStock();
            base.OnCollected();
            //}
        }
    }
}
