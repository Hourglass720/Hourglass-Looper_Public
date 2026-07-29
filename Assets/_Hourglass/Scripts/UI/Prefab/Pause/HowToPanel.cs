using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Pause
{
    public class HowToPanel : MonoBehaviour
    {
        [SerializeField] private Button backButton;
        [SerializeField] private Button nextButton;
        
        [SerializeField] private List<GameObject> resultPrefabs;
        [SerializeField] private int pageMax = 12;
        //private bool _isVisible = true;
        
        
        private readonly ReactiveProperty<int> _pageCount = new ReactiveProperty<int>(0);
        public IReadOnlyReactiveProperty<int> PageCountProperty => _pageCount;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // resultCanvasGroup.alpha = 1.0f;
            // resultCanvasGroup.blocksRaycasts = true;
            _pageCount.Subscribe(value =>
            {
                ApplyResultData(value);
            }).AddTo(this);
        }
        
        public void ApplyResultData(int value)
        {
            foreach (var resultPrefab in resultPrefabs)
            {
                if (resultPrefab != null)  resultPrefab.SetActive(false);
            }
            if(resultPrefabs[value] != null) resultPrefabs[value].SetActive(true);
        }
        
        public bool TryChangeResultPageCount(int amount)
        {
            // 1. 次のページ番号を計算（現在の値 + 増分）
            int nextValue = _pageCount.Value + amount;

            // 2. ループ処理（0未満になったら最大値へ、最大値を超えたら0へ）
            // (値 + 最大値) % 最大値 とすることで、マイナスになっても正しくループします
            int loopedPage = (nextValue % pageMax + pageMax) % pageMax;

            // 3. 値が変わらない場合は false を返す（ページが1枚しかない場合など）
            if (_pageCount.Value == loopedPage)
            {
                return false;
            }

            // 4. 反映させる
            _pageCount.Value = loopedPage;
    
            return true;
        }
        
        public IObservable<Unit> BackButtonRequested => backButton.OnClickAsObservable();
        public IObservable<Unit> NextButtonRequested => nextButton.OnClickAsObservable();
    }
    
    
}
