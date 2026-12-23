# TDD Practice

[![tests](https://github.com/evilryo0309/tdd-practice/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/evilryo0309/tdd-practice/actions/workflows/tests.yml?query=branch%3Amain)

> A Unity practice project in C# that puts a heart-based health bar under NUnit edit mode tests with test data builders. It follows the "TDD in Unity" video series by Infallible Code.

Unity 單元測試練習專案。2021 年 4 月提交到 GitHub,`.meta` 檔記錄的檔案建立時間是 2017 年 9 月。題目是一條用愛心表示的血條,邏輯放在不繼承 `MonoBehaviour` 的類別裡,並用 NUnit 測試。

**[作品頁 Work page](https://evilryo0309.github.io/work/tdd-practice/)** · [執行方式 How to run](#執行方式-how-to-run)

![五顆愛心隨著 player.Damage 和 player.Heal 扣血、補血，每一格是四分之一顆，下面是 34 個通過的測試 Five hearts empty and fill by quarters as the player takes damage and heals, above 34 passing tests](docs/hearts.gif)

愛心的血量由這個 repo 的程式算出，畫面是另外畫的。*The code in this repo computed each fill. The picture is drawn from those numbers.*

## 執行方式 How to run

不裝 Unity 也能跑這 34 個測試,只需要 .NET 10 SDK。*The 34 tests run without Unity. You need only the .NET 10 SDK:*

```
dotnet test DotnetTests.slnx
```

這時測試用的是 `DotnetTests/UnityStandIn.cs` 裡的簡單替身,不是真正的 Unity 引擎。替身只涵蓋測試用到的 `Mathf`、`GameObject` 和 `Image`。GitHub Actions 也用這個方式跑測試,上方的徽章是 `main` 的結果。

用 Unity 執行:

1. 用 Unity 2020.3.3f1 開啟專案資料夾。
2. 跑測試,開啟 Window > General > Test Runner,在 EditMode 頁籤按 Run All。
3. 看畫面,開啟 `Assets/Main.unity` 後按 Play,再按上下方向鍵。

## 課程來源

這個專案跟著 Infallible Code 的 [TDD in Unity](https://youtu.be/R1aO4Tmw3zA) 影片系列練習。系列的原始碼在 [charlieamat/tdd-in-unity](https://github.com/charlieamat/tdd-in-unity),這裡的大部分程式碼和它相同。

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
