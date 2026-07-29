using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.TimeScale;

namespace _Hourglass.Scripts.Gameplay.Player
{
    public class PlayerAttack : AttackBase
    {
        [SerializeField] private float attackDuration = 0.3f;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            StartCoroutine(AttackProcess());
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        IEnumerator AttackProcess()
        {
            yield return CoroutineHelper.PauseAwareWait(attackDuration);
            Destroy(this.gameObject);
        }
    }
}
