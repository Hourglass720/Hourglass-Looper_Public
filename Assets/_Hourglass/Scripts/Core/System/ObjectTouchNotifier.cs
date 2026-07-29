using System;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public class ObjectTouchNotifier : MonoBehaviour
    {
        public static ObjectTouchNotifier Instance { get; private set; }
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private readonly Subject<GameObject> _onObjectTouched = new Subject<GameObject>();
       // private readonly Subject<GameObject> _onBottomButtonTouched = new Subject<GameObject>();
        
        public IObservable<GameObject> OnObjectTouched => _onObjectTouched;
       // public IObservable<Unit> OnBottomButtonTouched => _onBottomButtonTouched;
        void Start()
        {
            // 既に他にInstanceが存在していないか確認する
            if (Instance == null)
            {
                Instance = this;
                // シーンを切り替えても消したくない場合は以下の1行を追加
                // DontDestroyOnLoad(gameObject);
            }
            else
            {
                // 2つ目が存在してしまったら、自分を消して重複を防ぐ
                Destroy(gameObject);
            }
        }
        
        public void NotifyObjectTouch(GameObject obj)
        {
            _onObjectTouched.OnNext(obj);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
