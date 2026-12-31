# LUMIO — GLOBAL APOCALYPSE: LAST TRAIN

**PLAY BEYOND LIMITS.**

《全球末日列車》是 LUMIO 旗下第一款末日生存探索遊戲。玩家將帶領倖存者搭乘移動列車穿越災區，探索、搜集資源、維持生存並逐步擴建列車基地。

## Alpha 0.5
- 執行時生成廢棄鐵道、火車頭與三節車廂，列車組件可一起移動
- WASD 移動、Shift 奔跑、Space 跳躍；V 切換第一／第三人稱
- E 搜集金屬廢料、飲水、罐頭與燃料
- I 開啟背包；1 使用食物（飢餓 +28）；2 使用飲水（口渴 +35）
- C 消耗 3 個金屬廢料製作急救包；H 使用急救包（生命 +40）
- F 進入／離開駕駛室；駕駛時 W 前進、S 倒退／減速
- Android 觸控原型：左側虛擬搖桿移動／駕駛，右側滑動轉向，按鈕支援跳躍、奔跑、互動、上下車、視角、背包、食物、飲水、存檔、讀檔、製作、治療、維修與補油
- 列車燃料消耗、耐久、補充燃料與維修

## Unity 專案
使用 Unity 2022.3 LTS，開啟倉庫根目錄作為 Unity 專案。透過 Unity Hub 安裝 Android Build Support、Android SDK & NDK Tools 與 OpenJDK。

## 操作
| 按鍵 | 功能 |
|---|---|
| WASD / Shift / Space | 移動、奔跑、跳躍 |
| V | 第一／第三人稱切換 |
| E / I | 搜集物資／開啟背包 |
| 1 / 2 | 使用食物／飲水 |
| C / H | 製作／使用急救包 |
| F | 進入／離開駕駛室 |
| W / S | 駕駛時前進／減速倒退 |
| T / R | 補充列車燃料／維修列車 |
| Esc | 釋放滑鼠；點擊重新鎖定 |

## Android APK 自動建置
1. 在 GitHub Repository → Settings → Secrets and variables → Actions 新增 repository secret：`UNITY_LICENSE`（Unity 授權檔內容）。
2. 在 Actions 頁面執行 **Build Android APK** workflow。
3. 成功後在該次 workflow run 的 Artifacts 下載 `LUMIO-Android-APK`。

輸出檔名：`LUMIO-Global-Apocalypse-Last-Train.apk`。此流程輸出測試用 APK，尚未使用正式商店簽章。正式上架前仍須設定 Android keystore、隱私權文件並進行裝置測試。

## 開發路線
- [x] Alpha 0.1：基礎場景、移動、視角、資源搜集、生存數值
- [x] Alpha 0.2：列車駕駛、燃料／速度／耐久、上下車、維修與補給
- [x] Alpha 0.3：背包、食物／飲水使用、急救包製作與使用
- [x] Alpha 0.4（第一階段）：版本化本機 JSON 存檔／讀檔、每 60 秒自動存檔、暫停／退出時存檔、F5 手動存檔、F9 讀檔；保存玩家生存數值、背包、列車狀態與資源點狀態。
- [ ] Alpha 0.5（程式已接線，待驗證）：Android 觸控操作原型（虛擬移動、鏡頭、互動、駕駛與生存快捷操作）；尚未完成 Unity 編譯與 Android 實機測試
- [ ] Alpha 0.6：完整任務／事件、世界區域與列車車廂擴建
- [ ] Alpha 0.7：Android 裝置相容性、效能與長時間存檔測試
- [ ] Alpha 0.8：多人伺服器原型與雲端同步測試
- [ ] Beta 1.0：完整內容、測試、商店簽章與正式發佈

## 重要說明
本倉庫是持續開發中的 Unity 原型。程式碼已推送不代表已通過 Unity Editor 編譯或實機測試。列車移動目前是沿軌道方向的原型運動，尚非完整輪軌物理模擬。大型多人模式、雲端同步、帳號系統及伺服器權威驗證尚未完成。


## 網頁版（實驗原型）

瀏覽器版原型位於 `web/index.html`，使用 Three.js 以獨立網頁實作，不需要 Unity Editor 或 Unity 授權。此版本目前提供 3D 廢棄鐵道場景、角色移動與視角、物資搜集、生存數值、列車駕駛原型、背包，以及瀏覽器 localStorage 本機存檔。

### 網頁版操作
- 電腦：WASD 移動、Shift 奔跑、E 搜集、F 駕駛列車、I 背包、1 使用食物、2 使用飲水；滑鼠拖曳畫面轉向。
- Android：左側虛擬搖桿移動，滑動 3D 畫面轉向，底部按鈕執行互動、駕駛、食物、飲水及背包操作。
- 進度目前只儲存在同一瀏覽器裝置，不會跨裝置同步；尚未連接帳號、雲端資料庫或官方網站登入。

### 網頁版目前限制
此為第一階段可玩原型，尚未完成正式部署、跨裝置帳號／雲端存檔、完整任務系統、完整世界地圖、多人連線、音效與效能測試。Three.js 網頁版是獨立實作，並非 Unity 專案的 WebGL 匯出。Android Unity APK 仍需合法 Unity 建置環境，與此網頁原型分開處理。
