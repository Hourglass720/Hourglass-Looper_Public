using System;
using System.Collections;
using _Hourglass.Scripts.Core.System.Audio;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UniRx;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace _Hourglass.Scripts.Core.System
{
    public enum SceneName
    {
        TitleScene,
        LoadScene, // ロード画面用シーン
        GameScene,
    }

    // public enum LoadType
    // {
    //     Direct, // 暗転してすぐ次のシーンへ
    //     WithLoad // 暗転して一旦Loadingシーンへ
    // }

    public class SceneTransitionManager : MonoBehaviour
    {
        public static SceneTransitionManager Instance { get; private set; }
        [SerializeField] private CanvasGroup fadePanelCanvasGroup;
        //public SceneName CurrentScene { get; private set; }
        //private float _extraWaitTime = 2.0f;
        // 定数：前のシーンのUIを「次」より確実に上にするための底上げ値
        // private const int UISortOffset = 100;
        // private const int CameraDepthOffset = 100;

        private bool _isTitleInitialized;
        public bool IsTitleInitialized => _isTitleInitialized;
        
        // --- UniRx: シーン遷移完了を知らせる通知の窓口 ---
        // private readonly Subject<SceneName> _onSceneTransitionCompleted = new Subject<SceneName>();
        // public IObservable<SceneName> OnSceneTransitionCompleted => _onSceneTransitionCompleted;
        
        // ReactivePropertyにすることで、「現在の値の保持」と「通知」を両立させます
        private readonly ReactiveProperty<SceneName> _currentScene = new ReactiveProperty<SceneName>(SceneName.TitleScene);

        // 外部から購読（Subscribe）専用で見せたい場合はこちら
        public IReadOnlyReactiveProperty<SceneName> OnSceneTransitionCompleted => _currentScene;

        private void Awake()
        {
            _isTitleInitialized = true;
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
            _currentScene.Value = SceneName.TitleScene;
            fadePanelCanvasGroup.alpha = 0f;
            fadePanelCanvasGroup.blocksRaycasts = false;
        }

        public void SetInitialState()
        {
            _isTitleInitialized = false;
        }
        // void PrioritizeCurrentScene()
        // {
        //     // 0. 操作をブロック
        //     fadePanelCanvasGroup.blocksRaycasts = true;
        //
        //     // --- 1. 現在のシーンを「蓋」にする準備 ---
        //
        //     // カメラの優先順位を一時的に引き上げる
        //     Camera previousCamera = Camera.main;
        //     if (previousCamera != null)
        //     {
        //         previousCamera.depth += CameraDepthOffset;
        //     }
        //
        //     // 全てのCanvasを取得し、現在の重なり順を維持したまま底上げする
        //     Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        //     foreach (var canvas in canvases)
        //     {
        //         // マネージャー自身のフェード用Canvasは除外
        //         if (canvas.gameObject != fadePanelCanvasGroup.gameObject)
        //         {
        //             canvas.sortingOrder += UISortOffset;
        //         }
        //     }
        // }

        public async UniTask TransitionToAsync(SceneName nextScene,bool showLoadingView,float extraWaitTime ,bool useFadeIn,bool useFadeOut)
        {
            fadePanelCanvasGroup.alpha = 0f;
            fadePanelCanvasGroup.blocksRaycasts = true;
            AudioManager.Instance.StopBGM();
            
            //PrioritizeCurrentScene();
            
            // 1. 暗転
            if (useFadeIn)
            {
                await fadePanelCanvasGroup.DOFade(1f, 0.5f).SetUpdate(true);
                //await fadePanelCanvasGroup.DOFade(0f, 0f);
            }
            
            Time.timeScale = 1;
            
            if(showLoadingView) await SceneManager.LoadSceneAsync(nameof(SceneName.LoadScene), LoadSceneMode.Single).ToUniTask();
            _currentScene.Value = SceneName.LoadScene;
           // _onSceneTransitionCompleted.OnNext(_currentScene);
                //Scene previousScene = SceneManager.GetActiveScene();
            // 4. 次のシーンを裏で読み込む (Additive)
            // ロード画面を消さずに、その裏に本命を配置する
            
            await UniTask.Delay((int)(extraWaitTime * 1000));
            
            if(!useFadeIn && useFadeOut)
            {
                fadePanelCanvasGroup.alpha = 1.0f;
            }
            
            await SceneManager.LoadSceneAsync(nextScene.ToString(), LoadSceneMode.Single).ToUniTask();

            // 5. ロード完了後の追加待ち（演出用）

            // 6. 本命シーンを「主役」に設定
            //SceneManager.SetActiveScene(SceneManager.GetSceneByName(nextScene.ToString()));

            // 7. 用済みになった「ロードシーン」を消す
            // ※LoadSceneAsync(..., Single)で来た場合、
            // 今のUnity内には「Loading」と「本命」の2つしかないのでこれを消せばOK
            //if (useFade) await fadePanelCanvasGroup.DOFade(1f, 0f);
            //await SceneManager.UnloadSceneAsync(previousScene);
            if(useFadeOut) await fadePanelCanvasGroup.DOFade(0f, 0.5f);
            
            fadePanelCanvasGroup.alpha = 0f;
            fadePanelCanvasGroup.blocksRaycasts = false;
            
            _currentScene.Value = nextScene;
            //_onSceneTransitionCompleted.OnNext(nextScene);
        }
        
        public async UniTask TransitionWithLoadingAsync(SceneName nextScene,float extraWaitTime,bool useFadeIn,bool useFadeOut)
        {
            fadePanelCanvasGroup.alpha = 0f;
            fadePanelCanvasGroup.blocksRaycasts = true;
            AudioManager.Instance.StopBGM();
            
            // 1. 暗転
            if (useFadeIn) await fadePanelCanvasGroup.DOFade(1f, 0.5f);
            // 2. ロードシーンへ直接移動 (Singleモード)
            // これでタイトルシーンのメモリは綺麗に解放される
            await SceneManager.LoadSceneAsync(nameof(SceneName.LoadScene), LoadSceneMode.Single);

            // 3. 明転（ロード画面を見せる）
            if(useFadeIn) await fadePanelCanvasGroup.DOFade(0f, 0f);
            // --- ここから本命シーンの準備 ---

            // 4. 次のシーンを裏で読み込む (Additive)
            // ロード画面を消さずに、その裏に本命を配置する
            await SceneManager.LoadSceneAsync(nextScene.ToString(), LoadSceneMode.Additive).ToUniTask();
            _currentScene.Value = SceneName.LoadScene;
            
            // 5. ロード完了後の追加待ち（演出用）
            await UniTask.Delay((int)(extraWaitTime * 1000));

            // 6. 本命シーンを「主役」に設定
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(nextScene.ToString()));

            // 7. 用済みになった「ロードシーン」を消す
            // ※LoadSceneAsync(..., Single)で来た場合、
            // 今のUnity内には「Loading」と「本命」の2つしかないのでこれを消せばOK
            if (useFadeOut) await fadePanelCanvasGroup.DOFade(1f, 0f);
            await SceneManager.UnloadSceneAsync(nameof(SceneName.LoadScene));
            if(useFadeOut) await fadePanelCanvasGroup.DOFade(0f, 0.5f);

            fadePanelCanvasGroup.blocksRaycasts = false;
            
            _currentScene.Value = nextScene;
        }
    }
}
