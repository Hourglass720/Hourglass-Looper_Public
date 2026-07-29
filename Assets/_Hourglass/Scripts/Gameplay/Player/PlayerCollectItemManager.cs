using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.Core.System.HP;
using _Hourglass.Scripts.Gameplay.ObjectBase.Items;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.Player
{
    public class PlayerCollectItemManager : MonoBehaviour
    {
        [SerializeField] FlagManager flagManager;
        [SerializeField] ItemStatusManager itemStatusManager;
        [SerializeField] HpManager hpManager;
        [SerializeField] AddObjectManager addObjectManager;
        public HealthManager healthManager;
        
        private int _coinReward;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (other.CompareTag("CoinItem"))
            {
                CoinItem coinItem = other.GetComponent<CoinItem>();
                if (coinItem != null)
                {
                    _coinReward = coinItem.CoinReward;
                    itemStatusManager.TryChangeCoinItemStock(_coinReward);
                }
            }
            else if (other.CompareTag("RemoveObjectItem"))
            {
                RemoveObjectItem removeObjectItem = other.GetComponent<RemoveObjectItem>();
                if (removeObjectItem != null)
                {
                    addObjectManager.TryChangeAddBlockCount(-1);
                }
            }
            else if (other.CompareTag("TimeItem"))
            {
                TimeItem timeItem = other.GetComponent<TimeItem>();
                if (timeItem != null)
                {
                    hpManager.TryChangeHpCount(200);
                }
            }
            else if (other.CompareTag("HealthItem"))
            {
                HealthItem healthItem = other.GetComponent<HealthItem>();
                if (healthItem != null)
                {
                    healthManager.TryChangeHealthCount(50);
                }
            }
            else if (other.CompareTag("PowerUpItem"))
            {
                PowerUpItem powerUpItem = other.GetComponent<PowerUpItem>();
                if (powerUpItem != null)
                {
                    itemStatusManager.SetPowerUpItemStatus();
                }
            }
            else if (other.CompareTag("SpeedUpItem"))
            {
                SpeedUpItem speedUpItem = other.GetComponent<SpeedUpItem>();
                if (speedUpItem != null)
                {
                    itemStatusManager.SetSpeedUpItemStatus();
                }
            }
            else if (other.CompareTag("ScoreBonusItem"))
            {
                ScoreBonusItem scoreBonusItem = other.GetComponent<ScoreBonusItem>();
                if (scoreBonusItem != null)
                {
                    itemStatusManager.SetScoreBonusItemStatus();
                }
            }
            else if (other.CompareTag("BombItem"))
            {
                BombItem bombItem = other.GetComponent<BombItem>();
                if (bombItem != null)
                {
                    itemStatusManager.SetBombItemStatus();
                }
            }
        }
    }
}
