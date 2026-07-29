using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Counter;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult7 : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI damageBlockCollisionValueText;
        [SerializeField] private TextMeshProUGUI walkingCollisionValueText;
        [SerializeField] private TextMeshProUGUI flyingCollisionValueText;
        [SerializeField] private TextMeshProUGUI totalEnemyCollisionValueText;
        
        [SerializeField] private TextMeshProUGUI damageBlockDamageValueText;
        [SerializeField] private TextMeshProUGUI walkingDamageValueText;
        [SerializeField] private TextMeshProUGUI flyingDamageValueText;
        [SerializeField] private TextMeshProUGUI hourglassDamageValueText;
        [SerializeField] private TextMeshProUGUI totalEnemyDamageValueText;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            int damageBlockCollision = PlayerEnemyCollisionCount.Instance.CollisionDict["LavaBlock"];
            int walkingCollision = PlayerEnemyCollisionCount.Instance.CollisionDict["Slime"];
            int flyingCollision = PlayerEnemyCollisionCount.Instance.CollisionDict["Vulture"];
            int totalEnemyCollision = damageBlockCollision + walkingCollision + flyingCollision;
            damageBlockCollisionValueText.text = damageBlockCollision.ToString();
            walkingCollisionValueText.text = walkingCollision.ToString();
            flyingCollisionValueText.text = flyingCollision.ToString();
            totalEnemyCollisionValueText.text = totalEnemyCollision.ToString();
            
            int damageBlockDamage = PlayerDamageCount.Instance.DamageDict["LavaBlock"];
            int walkingDamage = PlayerDamageCount.Instance.DamageDict["Slime"];
            int flyingDamage = PlayerDamageCount.Instance.DamageDict["Vulture"];
            int hourglassDamage = PlayerDamageCount.Instance.HourglassDamageCount.Value;
            int totalEnemyDamage = damageBlockDamage + walkingDamage + flyingDamage +  hourglassDamage;
            damageBlockDamageValueText.text = damageBlockDamage.ToString();
            walkingDamageValueText.text = walkingDamage.ToString();
            flyingDamageValueText.text = flyingDamage.ToString();
            hourglassDamageValueText.text = hourglassDamage.ToString();
            totalEnemyDamageValueText.text = totalEnemyDamage.ToString();
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
