using System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.HP;
using _Hourglass.Scripts.UI;
using Cysharp.Threading.Tasks;
using UniRx;
using Unity.VisualScripting;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public class GameFlowManager : MonoBehaviour
    {
        public enum  GameState
        {
            None,
            StartUp,  // 0 (自動)
            Playing,      // 1 (自動)
            Result,     // 11 (Pausedの次なので自動で10 + 1 = 11)
            Loading       // 12 (自動で11 + 1 = 12)
        }
        
        public static GameFlowManager Instance { get; private set; }

        [SerializeField] private HpManager hpManager;
        [SerializeField] private GameFlowPresenter gameFlowPresenter;
        [SerializeField] private AudioClip gameBGM;
        
        private readonly ReactiveProperty<GameState> _currentState = new ReactiveProperty<GameState>(GameState.None);
        public IReadOnlyReactiveProperty<GameState> CurrentState => _currentState;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            
            if (Instance == null)
            {
                Instance = this;
                // DontDestroyOnLoad(gameObject); // ステージ移動してもスコアを残したいならこれ
            }
            else
            {
                Destroy(gameObject);
            }
            
            //シーンがGameSceneに移ったら、GameStateをStartUpにする
            SceneTransitionManager.Instance.OnSceneTransitionCompleted.Where(sceneName => sceneName == SceneName.GameScene).Subscribe(sceneName =>
            {
                _currentState.Value = GameState.StartUp;
            }).AddTo(this);
            
            //GameStateの状態が変わった瞬間に行う処理たち
            _currentState.Where(state => state == GameState.StartUp).Subscribe( _ =>
            {
                StartGameSequenceAsync().Forget();
            }).AddTo(this);
            
            _currentState.Where(state => state == GameState.Playing).Subscribe(_ =>
            {
                AudioManager.Instance.PlayBGM(gameBGM);
                Debug.Log("Playing BGM");
            }).AddTo(this);
            
            _currentState.Where(state => state == GameState.Result).Subscribe( _ =>
            {
                AudioManager.Instance.StopBGM(0f);
                Time.timeScale = 0;
            }).AddTo(this);
        }
        
        //SetGameState(GameState newState)は、内部の_currentState(private)を外部に直接公開せず、状態変更を行うための唯一の公開窓口（API）になっている。
        public void SetGameState(GameState newState)
        {
            _currentState.Value = newState;
        }
        
        public async UniTask StartGameSequenceAsync()
        {
            await UniTask.Delay(500);
            await gameFlowPresenter.PlayStartSequenceAsync();
            _currentState.Value = GameState.Playing;
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
