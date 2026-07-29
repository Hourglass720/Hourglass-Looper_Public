using _Hourglass.Scripts.Core.System.Counter;
using TMPro;
using UnityEngine;

namespace _Hourglass.Scripts.UI.Prefab.Result
{
    public class SubResult6 : MonoBehaviour
    {
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        [SerializeField] private TextMeshProUGUI runValueText;
        [SerializeField] private TextMeshProUGUI jumpValueText;
        [SerializeField] private TextMeshProUGUI normalPunchValueText;
        [SerializeField] private TextMeshProUGUI upPunchValueText;
        [SerializeField] private TextMeshProUGUI lowPunchValueText;
        [SerializeField] private TextMeshProUGUI totalPunchValueText;
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            // .Value を明示的に指定して文字列に変換する
            int run = PlayerActionTracker.Instance.PlayerRunCount.Value;
            int jump = PlayerActionTracker.Instance.PlayerJumpCount.Value;
            int normalPunch = PlayerActionTracker.Instance.PlayerNormalPunchCount.Value;
            int upPunch = PlayerActionTracker.Instance.PlayerUpPunchCount.Value;
            int lowPunch = PlayerActionTracker.Instance.PlayerLowPunchCount.Value;
            int totalPunch= normalPunch + upPunch + lowPunch;
            runValueText.text = run.ToString();
            jumpValueText.text = jump.ToString();
            normalPunchValueText.text = normalPunch.ToString();
            upPunchValueText.text = upPunch.ToString();
            lowPunchValueText.text = lowPunch.ToString();
            totalPunchValueText.text = totalPunch.ToString();
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
