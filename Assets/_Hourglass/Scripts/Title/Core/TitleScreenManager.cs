using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Unility;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.Title.Core
{
    public class TitleScreenManager : MonoBehaviour {
        
        public static TitleScreenManager Instance { get; private set; }
        
        [SerializeField] CanvasGroup gameLogo;
        [SerializeField] CanvasGroup subUIGroup;
        [SerializeField] private RectTransform logoRectTransform;
        
        private readonly ReactiveProperty<bool> _isAnimating = new ReactiveProperty<bool>(false);
        public IReadOnlyReactiveProperty<bool> IsAnimating => _isAnimating;

        [SerializeField] private Button startButton;       // ノーマルでスタート
        [SerializeField] private Button hardStartButton;   // ハードでスタート（未設定なら出さない）
        [SerializeField] private DifficultySettings normalSettings;
        [SerializeField] private DifficultySettings hardSettings;

        [SerializeField] private AudioClip startTapSe;
        [SerializeField] private AudioClip startSeWithSave;   // 「スタート」を押した音（セーブがあるとき）
        [SerializeField] private AudioClip startSeNoSave;     // 「スタート」を押した音（セーブがないとき。未設定なら通常のクリック音）
        [SerializeField] private AudioClip logoFadeSe;
        [SerializeField] private AudioClip logoMoveSe;
        [SerializeField] private AudioClip titleBGM;
        
        [SerializeField] private TextMeshProUGUI tapTMP;

        void Start()
        {
            _isAnimating.Value = true;
            gameLogo.alpha = 0;
            logoRectTransform.anchoredPosition = new Vector2(0, 0);
            subUIGroup.alpha = 0;              // 見えなくする
            subUIGroup.interactable = false;   // ボタンを押せなくする
            subUIGroup.blocksRaycasts = false; // クリック判定を消す
            if (!SceneTransitionManager.Instance.IsTitleInitialized)
            {
                tapTMP.alpha = 0;
                StartGame();
            }
    
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }
        void Update()
        {
            if (SceneTransitionManager.Instance.IsTitleInitialized && Input.GetMouseButtonDown(0))
            {
                SceneTransitionManager.Instance.SetInitialState();
                AudioManager.Instance.PlaySe(startTapSe);
                tapTMP.DOFade(0, 0.5f)
                    .OnStart(() =>
                    {
                        DOVirtual.DelayedCall(0.5f, () =>
                        {
                            StartGame();
                        });
                    });
            }
        }
        private void StartGame()
        {
            // --- 初期化 ---
            // --- ロゴの演出（これまでの流れ） ---
            gameLogo.DOFade(1.0f, 0.5f).SetDelay(0.8f)
                .OnStart(() =>
                {
                    AudioManager.Instance.PlaySe(logoFadeSe);
                })
                .OnComplete(() => {
                AudioManager.Instance.PlayBGM(titleBGM);
                logoRectTransform.DOAnchorPos(new Vector2(0,110f), 0.8f).SetEase(Ease.Linear).
                    OnStart(() =>
                    {
                        AudioManager.Instance.PlaySe(logoMoveSe);
                    }).SetDelay(0.5f)
                    .OnComplete(() => {
            
                    // --- サブUIを表示し、操作を解禁する ---
                    subUIGroup.DOFade(1f, 0.5f).OnComplete(() => {
                
                        subUIGroup.interactable = true;   // 操作可能にする
                        subUIGroup.blocksRaycasts = true; // クリック判定を有効にする
                        // 直接AudioManagerを呼ぶ
                        _isAnimating.Value = false;
                        Debug.Log("操作解禁！");
                
                    });
                });
            });
                // AddListener の中で async を使うことができる
                startButton.onClick.AddListener(() => OnClickStart(normalSettings).Forget());
                if (hardStartButton != null)
                    hardStartButton.onClick.AddListener(() => OnClickStart(hardSettings).Forget());
        }
        private async UniTaskVoid OnClickStart(DifficultySettings settings)
        {
            // 選択画面が開いている間は何もしない
            if (TitleModeManager.Instance.IsNesting.Value) return;

            // 難易度を決める（セーブの有無や記録は、この難易度のものを見る）
            GameDifficulty.SetDifficulty(settings);

            // セーブがあれば「つづきから / はじめから」を選んでもらう
            if (GameConfig.HasRunSave)
            {
                AudioManager.Instance.PlaySe(startSeWithSave);
                TitleModeManager.Instance.SetTitleNestedState(TitleNestedState.ResumeSelection);
                return;
            }

            if (startSeNoSave != null) AudioManager.Instance.PlaySe(startSeNoSave);
            else AudioManager.Instance.PlayButtonClickSe();
            GameConfig.IsResumeRequested = false;
            await SceneTransitionManager.Instance.TransitionToAsync(SceneName.GameScene,true,3f,true,true);
        }
    }
}
