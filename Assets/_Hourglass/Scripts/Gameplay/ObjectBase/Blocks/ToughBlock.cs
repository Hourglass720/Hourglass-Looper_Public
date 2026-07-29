using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.Audio;
using _Hourglass.Scripts.Core.System.Counter;
using UnityEngine;

namespace _Hourglass.Scripts.Gameplay.ObjectBase.Blocks
{
    public class ToughBlock : BlockBase
    {
        public GameObject crack;
        public List<Sprite> crackSprite = new List<Sprite>(); 
        
        // SpriteRendererをキャッシュ（保持）しておくと処理が速くなります
        private SpriteRenderer _crackRenderer;
        [SerializeField] private AudioClip crackDamageSe;

        protected override void Start()
        {
            healthMax = 3;
            base.Start();

            // crackオブジェクトからSpriteRendererを取得しておく
            if (crack != null)
            {
                _crackRenderer = crack.GetComponent<SpriteRenderer>();
            }
            
            // 最初はヒビを消しておく
            UpdateCrackDisplay();
        }

        protected override void TakeDamage(float amount)
        {
            base.TakeDamage(amount);
            if(CurrentHealth != 0) AudioManager.Instance.PlaySe(crackDamageSe);
            UpdateCrackDisplay();
        }

        public override void GetSpawnedObjectCount()
        {
            ObjectSpawnCounter.Instance.AddToughBlockSpawnCount();
        }

        // ダメージを受けた時にこのメソッドを呼ぶようにするとベストです
        // もしBlockBaseにOnDamageのような関数があればそこで呼びます
        // protected override void Update()
        // {
        //     // 現状の構成に合わせるならここで呼び出しますが、
        //     // 本来は「HPが変化した瞬間」だけ実行するのが理想です
        //     UpdateCrackDisplay();
        // }

        private void UpdateCrackDisplay()
        {
            if (_crackRenderer == null) return;

            if (CurrentHealth == 2)
            {
                _crackRenderer.sprite = crackSprite[0];
                _crackRenderer.enabled = true; // 表示する
            }
            else if (CurrentHealth == 1)
            {
                _crackRenderer.sprite = crackSprite[1];
                _crackRenderer.enabled = true; // 表示する
            }
            else
            {
                // HPが3の時や0の時はヒビを表示しない
                _crackRenderer.sprite = null; 
                _crackRenderer.enabled = false; // コンポーネントごとオフにする（確実）
            }
        }
        
        protected override void DestroySelf()
        {
            base.DestroySelf();
            BlockDestroyCountManager.Instance.AddToughBlockDestroyCount();
        }

        // Update is called once per frame
        // void Update()
        // {
        //
        // }

    }
}

