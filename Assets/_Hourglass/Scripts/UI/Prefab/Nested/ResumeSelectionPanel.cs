using System;
using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace _Hourglass.Scripts.UI.Prefab.Nested
{
    // タイトルで「スタート」を押したとき、セーブがあれば出す選択画面
    public class ResumeSelectionPanel : MonoBehaviour
    {
        [SerializeField] private Button resumeButton;   // つづきから
        [SerializeField] private Button newGameButton;  // はじめから

        public IObservable<Unit> OnResumeRequested => resumeButton.OnClickAsObservable();
        public IObservable<Unit> OnNewGameRequested => newGameButton.OnClickAsObservable();
    }
}
