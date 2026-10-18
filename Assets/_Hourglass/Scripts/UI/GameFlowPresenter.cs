using System;
using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.Audio;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    public class GameFlowPresenter : MonoBehaviour 
    {
        [SerializeField] private GameMessageView messageView;
        [SerializeField] private AudioClip countDown;
        [SerializeField] private AudioClip countDownGo;
        [SerializeField] private AudioClip airHorn;

        void Start()
        {
        }
        
        public async UniTask PlayStartSequenceAsync()
        {
            // 3 -> 2 -> 1
            for (int i = 3; i > 0; i--)
            {
                messageView.ShowMessage(i.ToString(),Color.black, 1.0f);
                AudioManager.Instance.PlaySe(countDown);
                // 1秒待つ
                await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: this.GetCancellationTokenOnDestroy());
            }

            // GO!
            messageView.ShowMessage(LanguageManager.GetText("game_go"),Color.black, 1.0f);
            AudioManager.Instance.PlaySe(countDownGo);
            
        
            // GO! を表示している時間を少し待機
            await UniTask.Delay(TimeSpan.FromSeconds(1), cancellationToken: this.GetCancellationTokenOnDestroy());
        
            Debug.Log("シーケンス完了！");
        }
    }
}
