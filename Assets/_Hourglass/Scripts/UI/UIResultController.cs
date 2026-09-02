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

        private GameObject _currentResultFrame;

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

        // Update is called once per frame
        void Update()
        {
        
        }
        
    }
}
