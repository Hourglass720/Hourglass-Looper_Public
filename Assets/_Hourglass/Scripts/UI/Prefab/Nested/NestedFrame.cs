using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Nested
{
    public class NestedFrame : MonoBehaviour
    {
        [SerializeField] private Button closeNestedButton;

        public IObservable<Unit> OnCloseNestedRequested => closeNestedButton.OnClickAsObservable();
    }
}
