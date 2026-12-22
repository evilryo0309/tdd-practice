# TDD Practice

> A Unity practice project in C# that puts a heart-based health bar under NUnit edit mode tests with test data builders.

Unity 單元測試練習專案。2021 年 4 月提交到 GitHub,`.meta` 檔記錄的檔案建立時間是 2017 年 9 月。題目是一條用愛心表示的血條,邏輯放在不繼承 `MonoBehaviour` 的類別裡,並用 NUnit 測試。

## 內容

- `Player.cs` 管理目前與最大生命值,補血和受傷時發出 `Healed`、`Damaged` 事件。
- `Heart.cs` 把一張 UI Image 的 `fillAmount` 當成四分之一格的愛心。
- `HeartContainer.cs` 把補血和扣血依序分配到多顆愛心。
- `App.cs` 把三者接起來,上方向鍵補血,下方向鍵扣血。
- `Assets/Editor` 內有 34 個 NUnit 測試,分成 `PlayerTests`、`HeartTests`、`HeartContainerTests`。

## 學到的東西

- 把遊戲邏輯從 `MonoBehaviour` 抽出來,讓它可以在 Edit Mode 測試。
- 用巢狀類別依受測成員分組,例如 `TheHealMethod`、`TheDamagedEvent`。
- 用 Test Data Builder 組測試資料,例如 `A.Heart().With(An.Image().WithFillAmount(1))`,並用隱含轉換省掉 `Build()` (`Assets/Editor/Infrastructure`)。

## 技術

Unity 2020.3.3f1、C#、Unity Test Framework 1.1.24 (NUnit)、Unity UI。

## 執行方式

1. 用 Unity 2020.3.3f1 開啟專案資料夾。
2. 跑測試,開啟 Window > General > Test Runner,在 EditMode 頁籤按 Run All。
3. 看畫面,開啟 `Assets/Main.unity` 後按 Play,再按上下方向鍵。
