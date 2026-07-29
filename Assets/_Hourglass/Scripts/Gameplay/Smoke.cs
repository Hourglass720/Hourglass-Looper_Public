using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay
{
    public class Smoke : MonoBehaviour
    {
        [SerializeField] private float attackDuration = 0.3f;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            StartCoroutine(AttackProcess());
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        IEnumerator AttackProcess()
        {
            yield return new WaitForSeconds(attackDuration);
            Destroy(gameObject);
        }
    }
}
