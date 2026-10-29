using System;
using System.Collections;
using System.Diagnostics;
using _Hourglass.Scripts.Core.System.Audio;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;

namespace _Hourglass.Scripts.Core.System.HP
{
    public class HpManager : MonoBehaviour
    { 
        public static HpManager Instance { get; private set; }
        
        [SerializeField] private GameFlowManager gameFlowManager;
        [SerializeField] private EventManager eventManager;
        [SerializeField] private ScoreBonusManager scoreBonusManager;
        //Subjects
        private readonly ReactiveProperty<float> _hpCount = new ReactiveProperty<float>(4000);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        private readonly ReactiveProperty<float> _currentDpsRate = new ReactiveProperty<float>(100f);
         [SerializeField] private float hpMax = 4000;
         [SerializeField] private float initialDpsRate = 100;
         [SerializeField] private float hpRate = 1f;
         public float HpMax => hpMax;

         public float InitialDpsRate => initialDpsRate;

         private bool _isHpModeOn;
             
        // 継続ダメージの購読を管理・リセットする機構
        private readonly SerialDisposable _dotDisposable = new SerialDisposable();
        
        public IReadOnlyReactiveProperty<float> HpCountProperty => _hpCount;
        public IReadOnlyReactiveProperty<float> CurrentDpsRateProperty => _currentDpsRate;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            // 既に他にInstanceが存在していないか確認する
            if (Instance == null)
            {
                Instance = this;
                // シーンを切り替えても消したくない場合は以下の1行を追加
                // DontDestroyOnLoad(gameObject);
            }
            else
            {
                // 2つ目が存在してしまったら、自分を消して重複を防ぐ
                Destroy(gameObject);
            }

            // 難易度ごとの最大値（インスペクターの hpMax は、ここで上書きされる）
            hpMax = GameDifficulty.Settings.hpMax;
            _hpCount.Value = hpMax;
            _currentDpsRate.Value = initialDpsRate * GameDifficulty.Settings.dpsRateMultiplier;
            eventManager.OnGamePreparingObservable.Subscribe(_ =>
            {
                StopHpMethod();
                AddCurrentDpsRate(hpRate);
            })
                .AddTo(this);
            eventManager.OnGameEventObservable.Subscribe(_ =>
                {
                    RestartHp();
                })
                .AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public bool TryChangeHpCount(float amount)
        {
            // 1. まずは計算後の値を仮で作る
            float nextHp = _hpCount.Value + amount;

            // 2. 値が範囲内に収まるように「補正」する
            // 0 から healthMax の間に収める
            float clampedHealth = Mathf.Clamp(nextHp, 0, hpMax);

            // 3. もし現在の値と全く変わらない（既に満タンで回復、既に0でダメージなど）なら
            // 処理失敗として返すこともできる
            if (Mathf.Approximately(_hpCount.Value, clampedHealth))
            {
                return false;
            }

            // 4. 反映させる
            _hpCount.Value = clampedHealth;
            return true;
        }
        
        public void AddCurrentDpsRate(float amount)
        {
            if (amount <= 0) return; // マイナスやゼロの値を無効化するロジックを内部に持つ

            _currentDpsRate.Value += amount * GameDifficulty.Settings.dpsRateMultiplier;

            // ここに、キル数が増えたときに必要なロジックを集約する
        }

        // ----------------------------------------------------------------------
        // 継続ダメージの開始（durationを削除）
        // ----------------------------------------------------------------------
        /// <summary>
        /// HPが明示的に停止されるまで減り続ける継続ダメージを開始します。
        /// </summary>
        /// <param name="initialDps">開始時の1秒あたりのダメージ量</param>
        public void DecreaseHpMethod()
        {
            // 既存のDOT購読をキャンセルし、初期ダメージレートを設定
            _dotDisposable.Disposable = Disposable.Empty;

            // 【連続的な減算ロジックの核】
            IDisposable continuousDamage = Observable.EveryUpdate()
        
                // ★ 修正点: HPが1以上である間だけ実行し続ける (TakeWhile) ★
                .TakeWhile(_ => _hpCount.Value > 0) 
        
                .Subscribe(_ =>
                    {
                        // 速度のチェックは既に _currentDpsRate で行われているので、そのまま使用
                        float damageThisFrame = _currentDpsRate.Value * Time.deltaTime; 
        
                        // TryChangeHpCountを呼び出す
                        TryChangeHpCount(-damageThisFrame); 
                    },
                    // OnCompleted は、HPが0になったり、外部から停止されたりしたときに呼ばれる
                    () => 
                    {
                        if (_hpCount.Value <= 0)
                        {
                            eventManager.OnHpDepleted();
                            
                        }
                        Debug.Log("DOTストリームが完了しました (HP 0 または外部停止)。");
                    }) 
                .AddTo(this);

            _dotDisposable.Disposable = continuousDamage;
        }
        
        public void StopHpMethod()
        {
            // 空の Disposable を入れることで、前のストリームを安全に停止させます
            _dotDisposable.Disposable = Disposable.Empty;
            scoreBonusManager.TryChangeTimeScoreCountCount((int)_hpCount.Value);
            Debug.Log("外部からの命令によりダメージストリームを停止しました。");
        }

        public void RestartHp()
        {
            _hpCount.Value = HpMax;
            DecreaseHpMethod();
        }

        // セーブからの再開用。値だけを戻す（砂時計の見た目も合う）。減り始めるのは DecreaseHpMethod を呼んでから
        public void RestoreHp(float hp, float dpsRate)
        {
            _currentDpsRate.Value = dpsRate;
            _hpCount.Value = Mathf.Clamp(hp, 0, hpMax);
        }
    }
}
