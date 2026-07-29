using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
// ボタンを扱うために必要

// マウスオーバーなどを検知する場合

namespace _Hourglass.Scripts.Core.System.Audio
{
    [RequireComponent(typeof(Button))]
    public class ButtonAudioHandler : MonoBehaviour
    {
        [Header("SEの設定")]
        [SerializeField] private AudioClip clickSe; // クリック時のSE名
        [SerializeField] private AudioClip hoverSe; // マウスが乗った時のSE名（任意）

        private Button _button;

        void Awake()
        {
            _button = GetComponent<Button>();

            // ボタンがクリックされた時のイベントに、音を鳴らす処理を登録
            _button.onClick.AddListener(PlayClickSe);
        }
        
        // クリック音を鳴らす
        public void PlayClickSe()
        {

            if (clickSe != null)
            {
                AudioManager.Instance.PlaySe(clickSe);
            }
            else
            {
                AudioManager.Instance.PlayButtonClickSe();
            }
        }
        
        // マウスがボタンに乗った時に自動で呼ばれる
        public void OnPointerEnter(PointerEventData eventData)
        {
            // ボタンが「無効(Interactable = false)」の時は鳴らさないのが一般的
            if (_button.interactable)
            {
                if(hoverSe != null)
                {
                    // ホバー音はクリックより少し音量を下げたり、ピッチを上げると心地よいです
                    AudioManager.Instance.PlaySe(hoverSe);
                }
                else
                {
                    AudioManager.Instance.PlayButtonClickSe();
                }
            }
        }
    }
}
