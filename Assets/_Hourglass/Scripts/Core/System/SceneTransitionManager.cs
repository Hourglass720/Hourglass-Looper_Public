using System;
using System.Collections;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Unility;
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

    public class SceneTransitionManager : MonoBehaviour
    {
        public static SceneTransitionManager Instance { get; private set; }
        [SerializeField] private CanvasGroup fadePanelCanvasGroup;

        private bool _isTitleInitialized;
        public bool IsTitleInitialized => _isTitleInitialized;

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

        public async UniTask TransitionToAsync(SceneName nextScene,bool showLoadingView,float extraWaitTime ,bool useFadeIn,bool useFadeOut)
        {
            fadePanelCanvasGroup.alpha = 0f;
            fadePanelCanvasGroup.blocksRaycasts = true;
            AudioManager.Instance.StopBGM();

            // 1. 暗転
            if (useFadeIn)
            {
                await fadePanelCanvasGroup.DOFade(1f, 0.5f).SetUpdate(true);
            }

            Time.timeScale = 1;

            if(showLoadingView) await SceneManager.LoadSceneAsync(nameof(SceneName.LoadScene), LoadSceneMode.Single).ToUniTask();
            _currentScene.Value = SceneName.LoadScene;
            // 4. 次のシーンを裏で読み込む (Additive)
            // ロード画面を消さずに、その裏に本命を配置する
            
            await UniTask.Delay((int)(extraWaitTime * 1000));
            
            if(!useFadeIn && useFadeOut)
            {
                fadePanelCanvasGroup.alpha = 1.0f;
            }
            
            await SceneManager.LoadSceneAsync(nextScene.ToString(), LoadSceneMode.Single).ToUniTask();

            // 「つづきから」のときは、画面を明けるより前にセーブデータを復元しておく
            if (nextScene == SceneName.GameScene && GameConfig.IsResumeRequested)
            {
                await UniTask.NextFrame();   // 読み込んだシーンの Start が走るのを待つ
                if (EventManager.Instance != null) EventManager.Instance.PrepareResumeFromSave();
                await UniTask.NextFrame();   // 復元で生成したオブジェクトの Start が走るのを待つ
            }

            if(useFadeOut) await fadePanelCanvasGroup.DOFade(0f, 0.5f);

            fadePanelCanvasGroup.alpha = 0f;
            fadePanelCanvasGroup.blocksRaycasts = false;

            _currentScene.Value = nextScene;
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
