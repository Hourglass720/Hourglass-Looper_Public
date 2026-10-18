using _Hourglass.Scripts.Core.System;
using _Hourglass.Scripts.UI.Prefab.Message;
using Cysharp.Threading.Tasks;
using TMPro;
using UniRx;
using UnityEngine;

namespace _Hourglass.Scripts.UI
{
    public class UITouchMessage : MonoBehaviour
    {
        //[SerializeField] private TextMeshProUGUI textElement;
        [SerializeField] private GameObject messagePrefab;
        [SerializeField] private ObjectTouchNotifier  objectTouchNotifier;
        [SerializeField] private GameObject topButton;
        [SerializeField] private GameObject bottomButton;

        [SerializeField] private float topButtonMassageOffset;
        [SerializeField] private float bottomButtonMassageOffset;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            objectTouchNotifier.OnObjectTouched.Subscribe(obj =>
            {
                if(obj == topButton) SpawnTopButtonMassage(obj);
                if(obj == bottomButton) SpawnBottomButtonMassage(obj);
            }).AddTo(this);
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        private void SpawnTopButtonMassage(GameObject obj)
        {
            // 1. 生成（親はCanvasなどUIの土台を想定）
            GameObject messageObj = Instantiate(messagePrefab, transform);
            RectTransform rectTransform = messageObj.transform as RectTransform;

            if (rectTransform != null)
            {
                // 2. 2Dオブジェクトのワールド座標をスクリーン（画面）座標に変換
                Vector2 screenPoint = Camera.main.WorldToScreenPoint(obj.transform.position);

                // 3. スクリーン座標を、Canvas（このスクリプトが貼られた親）内のUIローカル座標に変換
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    transform as RectTransform, 
                    screenPoint, 
                    Camera.main, // CanvasがOverlayモードならnullでOK
                    out var localPoint
                );

                // 4. UI座標としてオフセットを足して配置（topButtonMassageOffsetはピクセル単位の感覚で指定）
                rectTransform.anchoredPosition = localPoint + new Vector2(0, topButtonMassageOffset);
            }

            // 5. メッセージ表示開始
            var messageScript = messageObj.GetComponent<UIMessagePrefab>();
            if (messageScript != null) 
            {
                messageScript.ShowMessage(LanguageManager.GetText("game_press_up_space"),this.GetCancellationTokenOnDestroy()).Forget();
            }
        }
        
        private void SpawnBottomButtonMassage(GameObject obj)
        {
            // 1. 生成（親はCanvasなどUIの土台を想定）
            GameObject messageObj = Instantiate(messagePrefab, transform);
            RectTransform rectTransform = messageObj.transform as RectTransform;

            if (rectTransform != null)
            {
                // 2. 2Dオブジェクトのワールド座標をスクリーン（画面）座標に変換
                Vector2 screenPoint = Camera.main.WorldToScreenPoint(obj.transform.position);

                // 3. スクリーン座標を、Canvas（このスクリプトが貼られた親）内のUIローカル座標に変換
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    transform as RectTransform, 
                    screenPoint, 
                    Camera.main, // CanvasがOverlayモードならnullでOK
                    out var localPoint
                );

                // 4. UI座標としてオフセットを足して配置（topButtonMassageOffsetはピクセル単位の感覚で指定）
                rectTransform.anchoredPosition = localPoint + new Vector2(0, bottomButtonMassageOffset);
            }

            var messageScript = messageObj.GetComponent<UIMessagePrefab>();
            if (messageScript != null)
            {
                messageScript.ShowMessage(LanguageManager.GetText("game_press_down_space"),this.GetCancellationTokenOnDestroy()).Forget();
            }
        }
        
    }
}
