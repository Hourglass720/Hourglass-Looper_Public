using System.Collections;
using System.Collections.Generic;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.UI.HP;
using _Hourglass.Scripts.UI.Prefab.Result;
using _Hourglass.Scripts.Unility;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    public class UIResultController : MonoBehaviour
    {
        [SerializeField]　private UIHealthDisplay uIHealthDisplay;
        [SerializeField] private GameObject resultFramePrefab;
        //[SerializeField] private GameObject buttonPrefabs;
        //[SerializeField] CanvasGroup resultCanvasGroup;
        //[SerializeField] private int pageMax = 6;
        
        private GameObject _currentResultFrame;
        //private bool _isVisible = true;

        // private readonly ReactiveProperty<int> _pageCount = new ReactiveProperty<int>(0);
        // public IReadOnlyReactiveProperty<int> PageCountProperty => _pageCount;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            GameFlowManager.Instance.CurrentState.Where(state => state == GameFlowManager.GameState.Result).Subscribe(_ =>
            {
                BuildResultViewRoutine().Forget();
            }).AddTo(this);
        }


        // 1. 演出や流れを制御するコルーチン
        async UniTask BuildResultViewRoutine()
        {
            // 明示的に実時間で1秒待つ
            await UniTask.Delay(1000, ignoreTimeScale: true, cancellationToken: this.GetCancellationTokenOnDestroy());
    
            // timeScale に左右されないタイミングでフラグを監視
            await uIHealthDisplay.IsAnimating.WaitUntilFalseAsync(this.GetCancellationTokenOnDestroy());

            SetupResultView();
        }

        // 2. 実際の生成・バインドを行うメソッド
        public void SetupResultView()
        {
            // プレハブを生成
            _currentResultFrame = Instantiate(resultFramePrefab, transform);
            AudioManager.Instance.PlayBGM(ResultManager.Instance.ResultBGM);
            ResultManager.Instance.SendScore();
    
            // スクリプトの取得とイベント登録
            var frameScript = _currentResultFrame.GetComponent<ResultFrame>();
            if (frameScript != null)
            {
                BindFrameEvents(frameScript);
            }
        }

        private void BindFrameEvents(ResultFrame frame)
        {
            frame.BackButtonRequested.Subscribe(_ => frame.TryChangeResultPageCount(-1)).AddTo(frame);
            frame.NextButtonRequested.Subscribe(_ => frame.TryChangeResultPageCount(+1)).AddTo(frame);
            frame.RetryRequested.Subscribe(_ =>
            {
                SceneTransitionManager.Instance.TransitionToAsync(SceneName.GameScene,true,3.0f,true,true).Forget();
            }).AddTo(frame);
            frame.TitleRequested.Subscribe(_ =>
            {
                SceneTransitionManager.Instance.TransitionToAsync(SceneName.TitleScene,true,3.0f,true,true).Forget();
            }).AddTo(frame);
            frame.CloseResultMenu.Subscribe(_ => frame.SetResultVisible()).AddTo(frame);
        }

        // public void ApplyResultData(int value)
        // {
        //     foreach (var resultPrefab in resultPrefabs)
        //     {
        //         if (resultPrefab != null)  resultPrefab.SetActive(false);
        //     }
        //     if(resultPrefabs[value] != null) resultPrefabs[value].SetActive(true);
        // }
        //
        // public bool TryChangeResultPageCount(int amount)
        // {
        //     // 1. まずは計算後の値を仮で作る
        //     int nextHp = _pageCount.Value + amount;
        //
        //     // 2. 値が範囲内に収まるように「補正」する
        //     // 0 から healthMax の間に収める
        //     int clampedPage = Mathf.Clamp(nextHp, 0, pageMax-1);
        //
        //     // 3. もし現在の値と全く変わらない（既に満タンで回復、既に0でダメージなど）なら
        //     // 処理失敗として返すこともできる
        //     if (Mathf.Approximately( pageMax, clampedPage))
        //     {
        //         return false;
        //     }
        //
        //     // 4. 反映させる
        //     _pageCount.Value = clampedPage;
        //     return true;
        // }

        // Update is called once per frame
        void Update()
        {
        
        }
        
    }
}
