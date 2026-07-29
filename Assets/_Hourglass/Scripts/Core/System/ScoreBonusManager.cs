using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.Core.System
{
    public class ScoreBonusManager : MonoBehaviour
    {
        private readonly ReactiveProperty<int> _coinScoreBonusCount = new ReactiveProperty<int>(0);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> CoinScoreBonusProperty => _coinScoreBonusCount;
        private readonly ReactiveProperty<int> _timeScoreBonusCount = new ReactiveProperty<int>(0);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> TimeScoreBonusProperty => _timeScoreBonusCount;
        private readonly ReactiveProperty<int> _lapScoreBonusCount = new ReactiveProperty<int>(0);
        // 外部には IReadOnlyReactiveProperty<T> として公開し、購読のみを許可する
        public IReadOnlyReactiveProperty<int> LapScoreBonusProperty => _lapScoreBonusCount;

        public ScoreManager scoreManager;
        //public ItemStatusManager itemStatusManager;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
        
        }
        
        public bool TryChangeCoinScoreBonusCount(int amount)
        {
            _coinScoreBonusCount.Value = amount;
            return true;
        }
        
        public bool TryChangeTimeScoreCountCount(int amount)
        {
            _timeScoreBonusCount.Value = amount;
            return true;
        }
        
        public bool TryChangeLapScoreBonusCount(int amount)
        {
            _lapScoreBonusCount.Value = amount;
            return true;
        }

        public void CalculateCoinBonusScore()
        {
            scoreManager.TryChangeScoreCount(_coinScoreBonusCount.Value,"CoinBonus");
            _coinScoreBonusCount.Value = 0;
        }
        
        public void CalculateTimeBonusScore()
        {
            scoreManager.TryChangeScoreCount(_timeScoreBonusCount.Value,"TimeBonus");
            _timeScoreBonusCount.Value = 0;
        }
        
        public void CalculateLapBonusScore()
        {
            scoreManager.TryChangeScoreCount(_lapScoreBonusCount.Value,"LapBonus");
            _lapScoreBonusCount.Value = 0;
        }
    }
}
