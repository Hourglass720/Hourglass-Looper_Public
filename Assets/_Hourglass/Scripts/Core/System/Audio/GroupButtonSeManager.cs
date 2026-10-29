using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections.Generic;
using _Hourglass.Scripts.Core.System.Audio;

[System.Serializable]
public class ButtonSESetting
{
    public Button targetButton;    // 対象のボタン
    public AudioClip clickSe; // クリック音
    public AudioClip hoverSe;    // ホバー音
    // クリック音が未設定（None）のとき、デフォルトのクリック音を鳴らすか。false なら無音（コード側で鳴らすボタン用）
    public bool playDefaultClickWhenEmpty = true;
}

public class GroupButtonSeManager : MonoBehaviour
{
    [Header("ButtonSEList")]
    [SerializeField] private List<ButtonSESetting> buttonSettings = new List<ButtonSESetting>();

    void Awake()
    {
        // リストに登録されたすべてのボタンにイベントを登録
        foreach (var setting in buttonSettings)
        {
            if (setting.targetButton == null) continue;

            // クリックイベントの登録
            setting.targetButton.onClick.AddListener(() => {
                if (setting.clickSe != null)
                {
                    AudioManager.Instance.PlaySe(setting.clickSe);
                }
                else if (setting.playDefaultClickWhenEmpty)
                {
                    AudioManager.Instance.PlayButtonClickSe();
                }
            });

            // ホバーイベント（スクリプトから動的に追加）
            var trigger = setting.targetButton.gameObject.AddComponent<EventTrigger>();
            var entry = new EventTrigger.Entry();
            entry.eventID = EventTriggerType.PointerEnter;
            entry.callback.AddListener((data) => {
                if (setting.targetButton.interactable)
                {
                    if (setting.hoverSe != null)
                    {
                        AudioManager.Instance.PlaySe(setting.hoverSe);
                    }
                    else
                    {
                        AudioManager.Instance.PlayButtonHoverSe();
                    }
                }
            });
            trigger.triggers.Add(entry);
        }
    }
}
