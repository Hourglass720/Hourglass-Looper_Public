using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Nested
{
    public class NestedFrame : MonoBehaviour
    {
        [SerializeField] private Button closeNestedButton;
        
        // // UI専用のRectTransformとして定義
        // [SerializeField] private RectTransform contentParent; 
        
        //[SerializeField] private Animator animator;

        // // プロパティもRectTransformを返すように変更
        // public RectTransform ContentParent => contentParent;

        // もしアニメーションを使うなら復活させてOK
        // public void PlayOpenAnimation() => animator.SetTrigger("Open");
        public IObservable<Unit> OnCloseNestedRequested => closeNestedButton.OnClickAsObservable();
    }
}
