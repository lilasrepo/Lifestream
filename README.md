# Lifestream（繁中服移植版）

加快都市傳送網移動與跨界傳送，一個指令就能前往其他伺服器、市場布告板或房屋。

這是 [NightmareXIV/Lifestream](https://github.com/NightmareXIV/Lifestream) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 一鍵前往其他伺服器或資料中心
- 在地圖上點擊都市傳送網水晶即可傳送
- 快速回到個人房屋、部隊房屋或公寓
- 可自訂別名與通訊錄

## 搭配的插件

| 插件 | 用途 | 必要 |
|---|---|---|
| [vnavmesh](https://github.com/lilasrepo/ffxiv_navmesh) | 自訂別名中的自動走路步驟 | 否 |

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **Lifestream** 並安裝。

## 使用方式

輸入 `/li 伺服器名稱` 就會前往該伺服器。輸入 `/lifestream` 可開啟設定，「說明」分頁有完整指令。

| 指令 | 說明 |
|---|---|
| `/li` | 回到原本的伺服器 |
| `/li <伺服器>` | 前往指定的伺服器 |
| `/li <都市傳送網地點>` | 前往指定的都市傳送網地點 |
| `/li mb` | 前往市場布告板 |
| `/li home` | 前往個人房屋 |
| `/li fc` | 前往部隊房屋 |
| `/li apt` | 前往公寓 |
| `/li gc` | 前往所屬的大國防聯軍 |
| `/lifestream` | 開啟設定 |

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：NightmareXIV
- 原始 repo：[NightmareXIV/Lifestream](https://github.com/NightmareXIV/Lifestream)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [NightmareXIV/Lifestream](https://github.com/NightmareXIV/Lifestream) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
