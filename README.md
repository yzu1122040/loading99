# Loading...99

《Loading...99》是我們的小畢制，運用 Unity 做了一款結合跑酷和情境題的遊戲，並做了一台有兩顆實體按鈕的機台。玩家用同一組按鈕選選項、讓角色左右移動、釋放技能，也用它完成 NPC 的情境遊戲。

![Loading...99 機台，螢幕下方有兩顆實體按鈕](arcade-cabinet.jpeg)

## 遊戲與機台

第一關是嬰兒投胎。我們把玩家選的答案記下來，在關卡結束時決定角色投胎到哪個家庭，以及第二關能用什麼技能。到了第二關，玩家要一邊趕校車，一邊閃避施工路段、泥巴和突然衝出的野狗。途中遇到 NPC 會進入情境遊戲，關卡時間會繼續倒數。玩家要在時間內解鎖所有 NPC，並累積到指定的菁英值。

![第二關的跑酷畫面，包含野狗障礙、倒數、技能體力值、菁英值和 NPC 狀態](school-bus-run.png)

## 按鈕接遊戲

按鈕接到 Arduino 的 **18、19 腳位**。在 Unity 裡新增 `ArduinoInput.cs`，用它開啟 `COM6`，鮑率設為 `9600`。腳本逐行讀取序列訊息，並更新 `InputSimulator` 的按鍵狀態。

| 收到的訊息 | `ArduinoInput.cs` 怎麼處理 |
| --- | --- |
| `A_DOWN` | 將 `leftPressed` 和 `leftDown` 設為 `true`。 |
| `A_UP` | 將 `leftPressed` 設為 `false`。 |
| `D_DOWN` | 將 `rightPressed` 和 `rightDown` 設為 `true`。 |
| `D_UP` | 將 `rightPressed` 設為 `false`。 |

我們把按鍵狀態交給遊戲判斷。跑酷時，左鍵和右鍵讓角色往對應方向移動。技能體力值集滿後，兩顆一起按就可以放技能。進入阿嬤關後，同樣是兩顆一起按，這次會讓黑色指標停住。玩家要看準指標進入紅色區域的時機，再按下去。

![阿嬤關的黑色指標、紅色目標區和進度](grandma-timing.png)

## Unity 連線設定

1. 在 Unity 把 `ArduinoInput.cs` 掛到 GameObject，並確認專案中有 `InputSimulator`。
2. 在 Windows 裝置管理員確認 Arduino 的 COM 編號。目前腳本使用 `COM6`。若編號不同，修改 `new SerialPort("COM6", 9600)` 裡的埠號。按鈕韌體的鮑率也要設為 `9600`，每筆訊息以換行結尾。
3. 若 Unity 編譯時找不到 `System.IO.Ports`，到 **Edit → Project Settings → Player → Other Settings → Configuration → API Compatibility Level**，嘗試切換為 **.NET Framework**。[Unity 官方文件](https://docs.unity3d.com/cn/6000.0/Manual/dotnet-profile-support.html)
4. 關閉 Arduino 的序列監控視窗，再進入 Play Mode。

## 檔案說明

| 檔案或模組 | 專案裡的用途 |
| --- | --- |
| `ArduinoInput.cs` | Unity 端的序列接收腳本。透過 `COM6`、`9600` 讀取按鍵訊息，再寫入 `InputSimulator`。 |
| `InputSimulator` | 提供遊戲使用的左右鍵狀態，包括目前是否按住，以及按下時的狀態。 |
| `Arduino/NewProject1.toe/NewProject1.toe.ino` | 提供的 Arduino 原始檔，用 `IRremote` 測試 NEC 紅外線收發。程式裡的 18 腳位用於發射、19 腳位用於接收，每三秒送一次測試訊號，並以 `115200` 輸出測試紀錄。 |

