# NewLife.UI - 輕量受控介面框架

![GitHub top language](https://img.shields.io/github/languages/top/newlifex/NewLife.UI?logo=github)
![GitHub License](https://img.shields.io/github/license/NewLifeX/NewLife.UI?logo=github)
![NuGet Downloads](https://img.shields.io/nuget/dt/NewLife.UI?logo=nuget)
![NuGet](https://img.shields.io/nuget/v/NewLife.UI?logo=nuget)
![NuGet prerelease](https://img.shields.io/nuget/vpre/NewLife.UI?label=dev%20nuget&logo=nuget)
[![test](https://github.com/NewLifeX/NewLife.UI/actions/workflows/test.yml/badge.svg?branch=master)](https://github.com/NewLifeX/NewLife.UI/actions/workflows/test.yml)
![locales](https://img.shields.io/badge/locales-11-2ea44f?logo=dotnet)
![platform](https://img.shields.io/badge/platform-Windows%20%7C%20Linux%20%7C%20macOS%20%7C%20Android%20%7C%20iOS-blue)
![arch](https://img.shields.io/badge/arch-AnyCPU-orange)
[![contributors](https://img.shields.io/github/contributors/NewLifeX/NewLife.UI?logo=github)](https://github.com/NewLifeX/NewLife.UI/graphs/contributors)

<!-- lang:start -->
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> English | 简体中文 | **[繁體中文](README.zh-TW.md)** | Español | Deutsch | 日本語 | Français | Português | Русский | 한국어 | العربية

輕量、純受控的 .NET 介面框架：介面樹、兩階段版面配置、樣式、高頻控制項與輸入路由。主套件內部不含原生程式碼；平台橋接套件可呼叫系統原生程式庫，[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) 純受控光柵作為備援渲染。定位為工控領域的操作類 HMI、監控面板、日誌螢幕、報表，以及信創辦公工具：Linux 桌面與 Android 是必達平台，Windows 是第一個生產平台，macOS/iOS 長期必達；預設使用 JIT，NativeAOT 是優化目標。

原始碼： https://github.com/NewLifeX/NewLife.UI  
NuGet：

[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging)

NuGet: `NewLife.UI`

## 快速開始

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "你好，NewLife.UI" });

var button = new Button { Content = "確定" };
button.Click += (s, e) => Console.WriteLine("clicked");
root.Children.Add(button);

// 無視窗渲染：介面樹直接輸出 PNG
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

目標框架為 `net8.0` 與 `net10.0`。平台套件按作業系統命名，而不是按視窗協定命名。


## 套件結構

| 套件 | 職責 |
| --- | --- |
| `NewLife.UI` | 介面樹、Measure/Arrange 版面配置、樣式與主題、控制項、輸入路由、合成器 |
| `NewLife.UI.Windows` | Windows 視窗、訊息迴圈、Per-Monitor V2 DPI 與 GDI 呈現 |
| `NewLife.UI.Linux` | 顯示伺服器探測（X11 與 Wayland），X11 與原生 Wayland 建窗與呈現 |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | macOS（Mac Catalyst）、Android 與 iOS 平台後端 |
| `NewLife.UI.Desktop` | 中繼套件：`NewLife.UI` 加目前桌面後端 |

## 功能特性

主套件提供帶可視性與失效標記的介面樹、兩階段 Measure/Arrange 版面配置、按類型與類名和名稱比對並可級聯的樣式、命中測試與冒泡事件路由、呼叫影像光柵的主題化合成器、字型探測與文字排版，以及把任意介面樹算繪為影像影格或 PNG 的無視窗宿主。

<details>
<summary><b>版面配置</b></summary>
| 能力 | 說明 |
| --- | --- |
| 介面樹 | 父子關係、可視性（可見、隱藏、摺疊）、視窗座標 |
| 兩階段版面配置 | Measure 計算期望尺寸，Arrange 寫入最終位置並計入邊距與內距 |
| 堆疊容器 | 橫向與縱向堆疊，可設間距 |
| 格線容器 | 行列均分 |
| 清單 | 縱向清單，點擊選取 |
| 內容容器 | 同一時刻只顯示一個子元素，用於頁面切換 |

</details>

<details>
<summary><b>樣式與主題</b></summary>
| 能力 | 說明 |
| --- | --- |
| 選擇器 | 按元素類型、樣式類名或元素名稱比對 |
| 級聯 | 後註冊的規則覆蓋先註冊的規則 |
| 屬性綁定 | 字串、數字、布林與列舉按目標屬性類型轉換，反射結果帶快取 |
| 主題 | 淺色與深色配色，含圓角與字級 |

</details>

<details>
<summary><b>控制項</b></summary>
| 控制項 | 說明 |
| --- | --- |
| 標籤 | 按字元寬度估算文字尺寸 |
| 按鈕 | 左鍵放開觸發 `Click` |
| 輸入框 | 單行文字輸入，暫無游標 |
| 清單 | 清單項目與選取變更事件 |
| 面板 / 邊框 / 佔位塊 | 版面容器與填充元素 |

</details>

<details>
<summary><b>輸入</b></summary>
| 能力 | 說明 |
| --- | --- |
| 命中測試 | 取最深的可見元素，後加入的兄弟元素在上層 |
| 冒泡 | 處理常式從命中元素向父鏈執行，處理即停止 |
| 指標事件 | 按下、移動、放開與滾輪 |
| 鍵盤事件 | 按鍵按下、放開與文字輸入類型 |

</details>

<details>
<summary><b>平台後端</b></summary>
| 平台 | 視窗 | 呈現 | 狀態 |
| --- | --- | --- | --- |
| Windows | User32 訊息迴圈、Per-Monitor V2 DPI | GDI 與 Direct2D | 已實作 |
| Linux | 按需 `dlopen` X11 與原生 Wayland | XPutImage 與 wl_shm | 已實作 |
| macOS | Mac Catalyst（UIKit） | CoreGraphics | 已實作，真機外觀待複核 |
| Android | JNI Activity 與 Surface | JNI/Surface | 已實作，模擬器驗證 |
| iOS | UIKit | CoreGraphics | 已實作，真機觸控待複核 |

</details>

## 相依方向

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` 不參考任何介面類型。平台橋接套件可呼叫系統原生程式庫，可選的第三方外部橋接套件可引用第三方原生 UI 程式庫；主套件與 `NewLife.UI.Desktop` 不直接依賴這些程式庫。

## 生態版圖

NewLife 是由多個獨立版本號的開源專案組成的分層生態，本表在各儲存庫間共用。

| 專案 | 定位 | 下載量 |
| --- | --- | --- |
| **基礎框架** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | 資料與訊息 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Web 與分散式 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | AI 與視覺 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 工業與物聯網 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 車載與遙測 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | 領域元件 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **工具與產品** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | 記錄、設定、快取、網路、序列化、排程與 APM 追蹤。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | 資料中介軟體：單表百億級、自動分表、讀寫分離、10+ 種資料庫。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | 高效能網路庫：單機 177 萬 pps / 14.5 Gbps（TCP 1KB，2026-10），400 萬長連線。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | 面向用戶端/伺服端應用與物聯網裝置的協定通訊與 RPC 框架。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | 把 .NET 應用安裝為作業系統守護行程：Windows 服務與 Linux systemd。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | 用於主控台、Web、API、服務、資料與物聯網專案的 `dotnet new` 專案範本。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | 微秒級延遲、每秒數百萬次操作、內建訊息佇列的 Redis 用戶端。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **面向 Apache RocketMQ 與阿里雲訊息佇列的純受控 RocketMQ 用戶端。** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | MQTT 用戶端與伺服端，包含阿里雲物聯網接入。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | C# 混合資料庫：內嵌或聯網、關聯式、時序、訊息佇列與 KV 合一。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | 建構於 NewLife 資料堆疊之上的 MySql 驅動與輔助層。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | 純受控 TDengine ADO.NET 驅動，支援 REST、WebSocket 與原生 RPC 傳輸，無原生相依。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **零第三方相依且整合 XCode ORM 的純 C# Presto/Trino ADO.NET 驅動。** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | 快速後台管理平台框架：權限、SSO、OAuth 伺服端與 CRUD 腳手架。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Cube 的解耦前端範例：WebAPI 後端（含 Swagger）加 React、Vue 與 Blazor 用戶端。 | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 分散式服務平台：節點管理、APM、設定中心、註冊中心與發布中心。 | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | 分散式任務與即時資料排程平台，支援分片、重試與回填。 | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | 統一接入 46 家 LLM 提供者的用戶端，外加開箱即用的網頁聊天應用 ChatAI。 | — |
| **純受控影像基礎庫：像素模型、編解碼契約、光柵器、繪製原語與文字，零原生相依。** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | 輕量純受控介面框架：介面樹、版面配置、樣式、控制項與各平台後端，建構在影像光柵核心之上。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | 視覺演算法：OCR、條碼、目標偵測與人臉辨識，建構於 NewLife.Imaging 之上。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | 面向 .NET 的表格機器學習：把資料庫表與 Excel 表變成可部署的預測與分類模型。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | 定義協定契約與裝置抽象的物聯網標準庫。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | 建構於 NewLife.IoT 之上的 Modbus TCP/RTU/ASCII 實作。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | 建構於 NewLife.IoT 之上的西門子 PLC 協定。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | 建構於 NewLife.IoT 之上的歐姆龍 PLC 協定。 | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | 建構於 NewLife.IoT 之上的三菱 Melsec PLC 協定。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | 基於 Modbus TCP 的施耐德 PLC 通訊驅動。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 面向工業資料存取的 OPC 用戶端。 | — |
| **BACnet 樓宇自控協定堆疊。** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | 面向遠距離物聯網連線的 LoRaWAN 低功耗廣域協定。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | 輕量開源物聯網平台，含閘道與裝置管理。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 808 車輛定位協定：70+ 訊息體，2011/2013/2019 版。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **面向交通運輸主管部門的 JT/T 809 平台間協定。** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | JT/T 1078 車載影片：RTP 解析、FLV/fMP4 轉封裝與直播推流。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | 一個套件涵蓋 Excel、Word、PPT、PDF 與 15+ 種文件格式。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | 跨平台音訊：編解碼、裝置 I/O、DSP、容器與串流處理。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 影片編解碼、容器格式、影格處理與串流處理。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | 統一封裝百度、高德、騰訊與天地圖，提供地理編碼與座標轉換。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | IPv4 地理位置定位，離線記憶體映射資料庫加線上 API 兜底。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **中國節假日與調休辨識庫，內建年度資料並支援農曆節日，完全離線。** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 開發者工具箱：網路、串列埠、加密、正則、Modbus 與 MQTT。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | 單元測試擴充：測試基類、資料驅動測試與相依注入輔助。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | 自託管的 Git 原始碼管理系統。 | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 從舊宿主啟動時自動安裝相符的 .NET 執行階段。 | — |

> 徽章顯示各專案的主要套件，主題、擴充與附屬套件列於其 NuGet 頁面。未列出的 30 多個套件（FTP、Office 擴充、協定驅動等）可在 [NewLifeX 組織](https://github.com/NewLifeX) 與 [newlifex.com](https://newlifex.com) 取得。

## 文件

| 文件 | 說明 |
| --- | --- |
| [需求文件](Doc/需求文档.md) | 願景、平台分級與模組範圍 |
| [功能清單](Doc/功能清单.md) | 實作、測試與註解狀態 |
| [架構設計](Doc/架构设计.md) | 分層歸屬、核心契約與設計決策 |
| [競品分析](Doc/竞品分析.md) | 與 Avalonia、WPF、GTK#、Qt 等的比較 |
| [圖形與UI教學](Doc/图形与UI教程.md) | 十環節圖形管線與拆包思路 |
| [使用規範](Doc/使用规范.md) | 套件選擇、相依邊界、命名與執行緒約定 |

## 參與貢獻

歡迎提交 Issue 與 Pull Request。提交前請執行與 CI 相同的檢查：

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## 授權條款

[MIT License](LICENSE)
