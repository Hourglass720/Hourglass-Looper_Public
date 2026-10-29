using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System.Audio
{
    public class BgmSpeedManager : MonoBehaviour
    {
        [SerializeField] private AudioClip[] speedBgms; // 0:等速, 1:1.1倍... と並べる
        private int currentStep = 0;

        void Start()
        {
           LapManager.Instance.LapCountProperty.Subscribe(value =>
           {
               OnLapChanged(value);
           }).AddTo(this);

           // 再開では Playing の前（BGM がまだ鳴っていない間）に Lap が復元される。
           // そのとき段階だけ進んで曲が切り替わらないので、BGM が鳴り始めた時点で合わせ直す
           GameFlowManager.Instance.CurrentState
               .Where(state => state == GameFlowManager.GameState.Playing)
               .Subscribe(_ =>
               {
                   currentStep = 0;
                   OnLapChanged(LapManager.Instance.LapCountProperty.Value);
               }).AddTo(this);
        }
        
        public void OnLapChanged(int totalLaps)
        {
            // 10ラップごとに1段階上げる
            int nextStep = totalLaps / 10;
            nextStep = Mathf.Clamp(nextStep, 0, speedBgms.Length - 1);

            // ステップが変わった時だけ切り替え
            if (nextStep != currentStep)
            {
                currentStep = nextStep;
                SwitchBgm(currentStep);
            }
        }

        private void SwitchBgm(int step)
        {
            // 1. 次に流すべきクリップを配列から取得
            AudioClip nextClip = speedBgms[step];

            // 2. AudioManagerにクリップだけを渡す
            // ※ speedRatio を計算したり渡したりする処理は消してOK！
            AudioManager.Instance.SwitchBgmWithSync(nextClip);
        }
    }
}
