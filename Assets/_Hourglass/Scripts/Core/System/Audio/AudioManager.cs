using _Hourglass.Scripts.Core.System.HP;
using _Hourglass.Scripts.Unility;
using DG.Tweening;
using UniRx;
using UnityEngine;
using UnityEngine.Audio;

// DOTweenを使えるようにする

namespace _Hourglass.Scripts.Core.System.Audio
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance;

        [Header("Audio Sources")]
        [SerializeField] private AudioMixer mainMixer;
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource seSource;
        
        //[SerializeField] private float masterSeVolume = 1.0f;
        [SerializeField] private float initialBGMSpeed = 0.9f;
        [SerializeField] private float bgmSpeedRate = 0.005f;
        
        [Header("GameSe")]
        [SerializeField] private AudioClip spawnSe;
        [SerializeField] private AudioClip destroyBlockSe;
        [SerializeField] private AudioClip killEnemySe;
        [SerializeField] private AudioClip damageSe;
        
        [Header("Utility")]
        [SerializeField] private AudioClip clickSe;
        [SerializeField] private AudioClip hoverSe;
        
        //[SerializeField] private HpManager hpManager;
        private float _gameBpmSpeed;

        // ゲームモードの管理
        //public bool IsGameMode { get; set; } = false;

        void Awake()
        {
            // シングルトンの設定（シーンを跨いでも1つだけ存在させる）
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
            // EventManager.Instance.OnGameEventObservable.Subscribe(_ =>
            // {
            //     SetBGMSpeed((HpManager.Instance.HpMax/HpManager.Instance.InitialDpsRate)/(HpManager.Instance.HpMax/HpManager.Instance.CurrentDpsRateProperty.Value));
            // }).AddTo(this);
        }
        
        void Start()
        {
            // BGM音量の監視と反映
            GameConfig.BGMVolume
                .Subscribe(v => SetMixerVolume("BGMVol", v))
                .AddTo(this);

            // SE音量の監視と反映
            GameConfig.SeVolume
                .Subscribe(v => SetMixerVolume("SEVol", v))
                .AddTo(this);
        }
        
        // 音量をデシベルに変換して Mixer にセットする共通メソッド
        private void SetMixerVolume(string parameterName, float normalizedValue)
        {
            // スライダーの 0~1 を デシベル（-80dB ~ 0dB）に変換
            // 0.0001f を足すのは Log10(0) でエラーにならないようにするため
            float dB = Mathf.Log10(Mathf.Max(normalizedValue, 0.0001f)) * 20f;
            mainMixer.SetFloat(parameterName, dB);
        }

        // --- BGM用のメソッド ---
        public void PlayBGM(AudioClip clip, bool loop = true)
        {
            //if (bgmSource.clip == clip) return;
        
            bgmSource.clip = clip;
            bgmSource.loop = loop;
            bgmSource.pitch = 1.0f; // 念のためピッチをリセット
            mainMixer.SetFloat("BGMPitchShift", 1.0f);
            bgmSource.Play();
        }
        
        public void SwitchBgmWithSync(AudioClip nextClip)
        {
            if (bgmSource == null || nextClip == null || bgmSource.clip == null) return;

            // 1. 今の曲の進行度を 0.0 ～ 1.0 で出す
            // (現在の再生秒数 / 現在のクリップの全秒数)
            float progress = bgmSource.time / bgmSource.clip.length;

            // 2. クリップを新しい速度のものに入れ替える
            bgmSource.clip = nextClip;

            // 3. 新しい曲の「同じ進行度」の地点を計算してセットする
            // (進行度 * 新しいクリップの全秒数)
            bgmSource.time = progress * nextClip.length;

            bgmSource.Play();
        }

        // //BGMのピッチ（速度）変更
        // public void SetBGMSpeed(float value)
        // {
        //     // if (SceneTransitionManager.Instance.CurrentScene == SceneName.GameScene)
        //     // {
        //         float speed = Mathf.Clamp(initialBGMSpeed + value * bgmSpeedRate, 0.5f, 2);
        //         bgmSource.pitch = speed;
        //     //}
        //     float reversePitch = 1.0f / speed;
        //     // 先ほど名前をつけたパラメータに値を送る
        //     mainMixer.SetFloat("BGMPitchShift", reversePitch);
        // }
        
        public void StopBGM(float duration = 1.0f)
        {
            bgmSource.DOKill();
        
            // SetUpdate(true) をつけると、Time.timeScale = 0 でも動くようになる！
            bgmSource.DOFade(0, duration)
                .SetUpdate(true) 
                .OnComplete(() =>
                {
                    bgmSource.Stop();
                    bgmSource.volume = 1f;
                });
        }

        // --- SE用のメソッド ---
        public void PlaySe(AudioClip clip,float volumeScale = 1.0f)
        {
            if (clip != null)
            {
                // 1. スピーカーの回転数を指定された速さにセット
                //seSource.pitch = speed;

                // 2. 鳴らす（PlayOneShotは呼んだ瞬間のピッチで固定される）
                seSource.PlayOneShot(clip, volumeScale);

                // 3. 次に鳴らすSEのために、速さを標準(1.0)に戻しておく
                //seSource.pitch = 1.0f;
            }
        }
        //GameSe
        
        public void PlayDefaultSpawnSe()
        {
            // "Spawn_Common" という名前のSEを鳴らすように固定しておく
            PlaySe(spawnSe,0.25f); 
        }
        
        public void PlayDefaultDestroyBlockSe()
        {
            PlaySe(destroyBlockSe); 
        }
        
        public void PlayDefaultKillEnemySe()
        {
            PlaySe(killEnemySe); 
        }
        
        public void PlayDamageHealthSe()
        {
            // "Spawn_Common" という名前のSEを鳴らすように固定しておく
            PlaySe(damageSe); 
        }
        
        //UtilitySe

        public void PlayButtonClickSe()
        {
            PlaySe(clickSe);
        }
        
        public void PlayButtonHoverSe()
        {
            PlaySe(hoverSe);
        }
    }
}
