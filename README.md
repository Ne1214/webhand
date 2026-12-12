# WebHand - AUTOSTEREOSCOPIC 3D REALITY SYSTEM AND METHOD FOR PROVIDING AUTOSTEREOSCOPIC 3D REALITY

一個基於 Unity 和 Python 的**多人實時手勢辨識系統**，支援 Photon 網路同步、手勢追蹤與互動場景。
## DEMO
[WebHand - AUTOSTEREOSCOPIC 3D REALITY SYSTEM AND METHOD FOR PROVIDING AUTOSTEREOSCOPIC 3D REALITY](https://youtu.be/F-VZLwJfYaE)

## 🎯 主要功能

- **多人協作遊戲**：通過 Photon PUN 2 實現實時多人房間管理與場景同步
- **手勢辨識**：使用 MediaPipe 和 OpenCV 進行雙手實時姿態檢測與分類
- **網路通訊**：支援 UDP 協議傳輸手勢數據至 Unity
- **互動場景**：左右手分別控制 3D 物件（抓取、指向、展示模式）
- **跨平台支援**：Windows 環境主要開發，可擴展至其他平台

## 🛠 技術棧

### 後端 (Unity 3D)
- **引擎**：Unity 2022.3.11f1
- **網路**：Photon PUN 2 (v2.0+)
- **C#**：.NET Standard 2.1
- **場景管理**：多場景分層（啟動 → 大廳 → 房間 → 遊戲）

### 前端 (Python 手勢檢測)
- **視覺處理**：OpenCV 4.x
- **手勢檢測**：MediaPipe Hands
- **通訊**：Socket (UDP/TCP)
- **多進程**：multiprocessing 支援多攝像頭

## 📋 系統需求

### Unity 開發環境
- Unity 2022.3.11f1 或更新版本
- Visual Studio 2019/2022（C# 支援）
- .NET 5.0+ SDK

### Python 環境
- Python 3.8+
- 攝像頭設備（1個或多個）
- 足夠的 GPU 或多核 CPU（MediaPipe 建議）

### 網路需求
- 有效的 Photon AppID（免費帳戶支援）
- 本地網路或公網連接

## 📦 安裝步驟

### 1. 克隆專案
```bash
git clone https://github.com/your-username/webhand.git
cd webhand
```

### 2. 配置 Unity
1. 使用 Unity Hub 打開此專案（選擇 Unity 2022.3.11f1）
2. 等待 Photon 資源導入完成
3. 在 `Assets/Photon/PhotonUnityNetworking/Resources/PhotonServerSettings.asset` 中：
   - 填入你的 Photon AppID（[取得免費 AppID](https://dashboard.photonengine.com)）

### 3. 配置 Python 環境
```bash
# 建立虛擬環境（建議）
python -m venv venv
source venv/Scripts/activate  # Windows: venv\Scripts\activate

# 安裝依賴
pip install -r requirements.txt
```

### 4. 修改通訊設定

#### Unity 端（可選）
編輯 `Assets/Scripts/websocket.cs` 或 `Socket_Sever.cs`，調整埠號：
```csharp
// websocket.cs 或 Socket_Sever.cs 第 15 行
public int port = 8080;
```

#### Python 端
編輯 `Assets/python/example_unity_udp.py` 最後幾行：
```python
SERVER_IP = "127.0.0.1"   # 本機測試
# SERVER_IP = "YOUR_MACHINE_IP"  # 遠端連接
SERVER_PORT = 8080
CAM_ID = 0  # 攝像頭 ID
```

## 🚀 使用說明

### 本機單人測試
1. **啟動 Python 手勢檢測**
   ```bash
   cd Assets/python
   python example_unity_udp.py
   ```
   - 按 `ESC` 退出

2. **啟動 Unity**
   - 在 Unity Editor 點擊 Play
   - 點擊「Start」進入開始場景
   - 觀察控制台輸出與手勢同步

### 多人遊戲流程
1. **玩家 1**
   - 點擊「Start」連接 Photon
   - 建立房間（輸入房間名稱 & 玩家名稱）

2. **玩家 2**
   - 點擊「Start」連接 Photon
   - 加入玩家 1 的房間

3. **開始遊戲**
   - 房主點擊「Start Game」
   - 所有玩家會同步載入 `Gametest` 場景
   - 兩個客戶端的 Python 分別啟動手勢檢測

## 🏗 專案結構

```
webhand/
├── Assets/
│   ├── Scripts/              # C# 遊戲邏輯
│   │   ├── StartScene.cs           # 啟動 & Photon 連接
│   │   ├── LobbyScene.cs           # 房間大廳
│   │   ├── roomScripts.cs          # 房間管理
│   │   ├── GameScripts.cs          # 遊戲主邏輯 & 手勢控制
│   │   ├── Socket_Sever.cs         # UDP 接收伺服器
│   │   ├── websocket.cs            # UDP 接收服務（舊版，已改）
│   │   └── LoadPython.cs           # Python 進程啟動
│   ├── python/               # Python 手勢檢測
│   │   ├── example_unity_udp.py    # UDP 傳送（推薦標準）
│   │   ├── example_unity.py        # UDP 傳送（舊版本）
│   │   └── test.py                 # 測試服務器
│   ├── Scenes/               # Unity 場景
│   │   ├── StartScene.unity        # 啟動場景
│   │   ├── LobbyScene.unity        # 大廳場景
│   │   ├── RoomScene.unity         # 房間場景
│   │   └── Gametest.unity          # 主遊戲場景
│   ├── Resources/            # Prefab 資源
│   │   ├── lcatch/lpoint/lshow     # 左手模型
│   │   └── rcatch/rpoint/rshow     # 右手模型
│   └── Photon/               # Photon SDK
├── ProjectSettings/          # Unity 專案配置
├── README.md                 # 本檔案
└── requirements.txt          # Python 依賴
```

## 🔄 通訊協議

### UDP 格式（統一標準）
```
格式: 'r[x, y, z, gesture]'  或  'l[x, y, z, gesture]'
範例: 'r[123, 456, 789, 5]'
說明:
  - r/l: 右手/左手標記
  - x, y: 手部位置座標
  - z: 深度信息
  - gesture: 手勢分類 (0-10)
```

**所有通訊均採用 UDP 協議，確保低延遲與高效率。**

## 🎮 手勢類型

| 值  | 手勢 | 說明 |
|-----|------|------|
| 0  | 拳頭 | 五指都捲縮 |
| 1  | 食指 | 只伸出食指 |
| 2  | 二指 | 伸出食指和中指 |
| 3  | 三指 | 伸出食指、中指、無名指 |
| 4  | 四指 | 除大拇指外都伸出 |
| 5  | 開掌 | 五指都伸出 |
| 6-9 | 其他 | 組合姿態 |
| 99 | 未定義 | 無法分類 |

### 已知問題與改進方向

#### 通訊協議（已統一為 UDP）✅
- 所有通訊現已統一為 UDP 格式 `'r[x,y,z,gesture]'` 
- 移除了 TCP 與 WebSocket 實現，降低複雜度
- 新增 `example_unity_udp.py` 作為推薦實現

#### 當前限制
- ⚠️ **硬編碼路徑**：Python 路徑寫死在 `LoadPython.cs`，換機需要修改
- ⚠️ **多攝像頭支援待驗證**：`example_unity.py` 中的多進程邏輯有潛在 BUG

### 待改進
- [ ] 使用環境變數或設定檔管理 IP/Port/路徑
- [ ] 添加重連機制與連接狀態監控
- [ ] 優化手勢檢測模型（降低延遲）
- [ ] 完整的錯誤處理與日誌系統
- [ ] 單元測試與集成測試

## 🔧 除錯技巧

### Unity 控制台輸出
```csharp
Debug.Log("訊息");        // 一般訊息
Debug.LogWarning("警告");  // 警告
Debug.LogError("錯誤");    // 錯誤
```

### Python 除錯
```bash
# 顯示詳細輸出
python -u example_unity_tcp.py

# 檢查連接
netstat -an | grep 8080  # Windows: netstat -ano | findstr 8080
```

### 連接測試
```bash
# 測試 TCP 連接
python Assets/python/test.py

# 測試 UDP 連接
nc -u 127.0.0.1 8080  # Linux/Mac
```

## 🤝 貢獻指南

歡迎提交 Issue 和 Pull Request！

1. Fork 本專案
2. 建立特性分支：`git checkout -b feature/你的功能`
3. 提交更改：`git commit -m 'Add: 功能說明'`
4. 推送到分支：`git push origin feature/你的功能`
5. 開啟 Pull Request


## 🔗 相關資源

- [Photon PUN 2 文檔](https://doc.photonengine.com/pun/v2)
- [MediaPipe 官方文檔](https://mediapipe.dev/)
- [Unity 2022.3 LTS 文檔](https://docs.unity3d.com/2022.3/Documentation/)
- [OpenCV Python 教程](https://docs.opencv.org/master/d6/d00/tutorial_py_root.html)

---

**最後更新**：2024 年 12 月  
**版本**：1.0.0
