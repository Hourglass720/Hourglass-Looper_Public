
https://github.com/user-attachments/assets/3b8854cd-c00f-4487-a252-57fb3b7f5d60
# Hourglass Looper

砂時計が落ちきる前に旗を集めろ！ブロックや敵をパンチで壊しながら、ラップとスコアを伸ばしていく2Dアクションゲームです！

ブラウザで遊ぶ↓
- unityroom：https://unityroom.com/games/hourglass-looper
- itch.io：https://hourglass720.itch.io/hourglass-looper

<img width="1288" height="720" alt="HourglassLooper宣伝2" src="https://github.com/user-attachments/assets/863f743e-06b8-460a-90f0-3ac52353d8b8" />

## 紹介動画

https://github.com/user-attachments/assets/02bc651c-3e37-4a6c-ad04-6b6294e6f377

## ルール
- 制限時間に到達するか、旗を3つ集めて光るボタンをパンチすると、ラップが加算されます
- 制限時間内に旗を集められないとダメージを受け、体力ゲージが0になるとゲームオーバーです
- ノーマルモードと、時間切れで即ゲームオーバーになるハードモードがあります

## 操作方法
| 操作 | キー |
|---|---|
| 移動 | ← → / A D |
| ジャンプ | ↑ / W |
| 通常パンチ | スペース |
| 上パンチ | ↑ / W + スペース |
| 下パンチ | ↓ / S + スペース |

## 開発環境
- Unity 6000.0.58f2
- 使用ライブラリ：UniRx / UniTask / DOTween / Unity Localization / unityroom Client Library
- 開発人数 1人
- 期間 2025/11～2026/3（メイン、約300時間）
- アップデート 2026/10～2026/11（日本語・英語の切り替え、ハードモード、中断セーブ、ベストスコアの保存）

## 主なコード
コードは `Assets/_Hourglass/Scripts` にあります。

- ゲームの進行：[GameFlowManager](Assets/_Hourglass/Scripts/Core/System/GameFlowManager.cs) / [EventManager](Assets/_Hourglass/Scripts/Core/System/EventManager.cs)
- ブロック・敵・アイテムの基底クラス：[BlockBase](Assets/_Hourglass/Scripts/Gameplay/ObjectBase/BlockBase.cs) / [EnemyBase](Assets/_Hourglass/Scripts/Gameplay/ObjectBase/EnemyBase.cs) / [ItemBase](Assets/_Hourglass/Scripts/Gameplay/ObjectBase/ItemBase.cs)
- 中断セーブと再開：[RunSaveBuilder](Assets/_Hourglass/Scripts/Core/System/RunSaveBuilder.cs) / [RunSaveRestorer](Assets/_Hourglass/Scripts/Core/System/RunSaveRestorer.cs)
- 日本語・英語の切り替え：[LanguageManager](Assets/_Hourglass/Scripts/Core/System/LanguageManager.cs)

## クラス図
コードを役割ごとに `Core`・`UI`・`Gameplay` の3つに分けています。

- `Core`：ゲームの進行、スコア、HP、セーブなどの管理
- `UI`：ゲーム画面、ポーズ画面、リザルト画面の表示
- `Gameplay`：プレイヤー、ブロック、敵、アイテムの動き

下の図は制作初期の設計です。現在のコードとは、クラス名や構成が異なる部分があります。

![クラス図](Design/クラス図.png)

## 素材・セットアップについて
- 画像・音源・フォントとAsset Storeの素材は、再配布を避けるため含めていません。Unityで開くと、画像や音は表示・再生されません。
- UniRxとDOTweenは含めていないので、Unityで開く場合はAsset Storeから別途インポートしてください。
- TextMesh Proの基本データも含めていません。`Window > TextMeshPro > Import TMP Essential Resources` からインポートしてください。
- unityroomのランキング用のキーは空にしています。

## クレジット
- 砂時計のUI（[SandClock](Assets/_Hourglass/Scripts/UI/Hourglass/SandClock.cs)）は、[herbou/Unity_SandClockUI](https://github.com/herbou/Unity_SandClockUI)（MIT License）を元に改変しています。ライセンス文は [THIRD_PARTY_NOTICES.txt](THIRD_PARTY_NOTICES.txt) にあります。
