using UnityEngine;

namespace _Hourglass.Scripts.Gameplay
{
    public class AttackBase : MonoBehaviour
    {
        // すべての攻撃が持つべき基本ダメージ値
        [SerializeField] private float damageValue = 1;
        [SerializeField] private AudioClip attackSe;

        // 継承先で独自の破壊処理などを記述するための共通メソッド
        // virtual を付けて、派生クラスで override できるようにする
        public virtual void OnHitObject()
        {
            // 基本的には、ここで攻撃を消滅させる（派生クラスで上書き可能）
            // Destroy(gameObject);
        }
    
        // 敵にダメージ量を渡すための公開メソッド（変更禁止なら sealed にしても良い）
       
        public void TryChangeDamageValue(float value)
        {
            damageValue = value;
        }
        
        public float GetDamageValue()
        {
            return damageValue;
        }
    }
}
