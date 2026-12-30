# LUMIO — GLOBAL APOCALYPSE: LAST TRAIN

**PLAY BEYOND LIMITS.**

《全球末日列車》是 LUMIO 旗下第一款末日生存探索遊戲。玩家將帶領倖存者搭乘移動列車穿越災區，探索、搜集資源、維持生存並逐步擴建列車基地。

## Alpha 0.1 原型

目前版本以 Unity C# 腳本建立可遊玩的離線單人玩法骨架：
- 執行時生成廢棄鐵道、原型火車頭與三節車廂
- WASD 移動、Shift 奔跑、Space 跳躍
- V 切換第一／第三人稱視角
- E 搜集金屬廢料、飲水、罐頭與燃料
- 生命、飢餓、口渴及資源 HUD

## 開始使用

1. 使用 Unity 2022.3 LTS 或更新的 LTS 版本建立 **3D Core** 專案。
2. 將本倉庫的 `Assets` 資料夾複製到 Unity 專案。
3. 在 Project Settings → Player → Active Input Handling 選擇 **Both** 或 **Input Manager (Old)**。
4. 開啟場景並按 Play。

## 操作

| 按鍵 | 功能 |
|---|---|
| WASD | 移動 |
| Shift | 奔跑 |
| Space | 跳躍 |
| V | 第一／第三人稱切換 |
| E | 搜集附近資源 |
| Esc | 釋放滑鼠 |

## 開發路線

- [x] Alpha 0.1：基礎場景、玩家移動、視角切換、資源搜集、生存數值
- [ ] Alpha 0.2：列車駕駛、燃料／速度／耐久、車廂自由進出
- [ ] Alpha 0.3：背包、物品使用、製作與建造升級
- [ ] Alpha 0.4：本機存檔與讀檔、災害事件與探索任務
- [ ] Alpha 0.5：多人伺服器原型與雲端同步測試

## 重要說明

本倉庫目前提供的是原始碼原型，不是已編譯的 Windows、Android 或 iOS 成品。正式大型多人模式、雲端同步、帳號系統及伺服器權威驗證尚未完成。多人模式中的交易、物品與角色重要狀態必須由伺服器驗證。
