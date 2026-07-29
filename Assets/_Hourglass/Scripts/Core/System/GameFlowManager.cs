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
            //Paused = 10,  // 10 (明示的に指定)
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
            //_currentState.Value = GameState.Playing;
            
            SceneTransitionManager.Instance.OnSceneTransitionCompleted.Where(sceneName => sceneName == SceneName.GameScene).Subscribe(sceneName =>
            {
                _currentState.Value = GameState.StartUp;
            }).AddTo(this);
            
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
        
        public void SetGameState(GameState newState)
        {
            _currentState.Value = newState;
            // ロジックとしての仕事（時間停止）のみ実行
            //Time.timeScale = (newState == PauseState.None) ? 1.0f : 0.0f;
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
