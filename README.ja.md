# NewLife.UI - 軽量マネージド UI フレームワーク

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> English | 简体中文 | 繁體中文 | Español | Deutsch | **[日本語](README.ja.md)** | Français | Português | Русский | 한국어 | العربية

.NET 向けの軽量で完全マネージドな UI フレームワーク。要素ツリー、2 段階レイアウト、スタイル、よく使うコントロール、入力ルーティングを備えます。メイン パッケージにネイティブ コードは含まれず、プラットフォーム ブリッジ パッケージからシステム ネイティブ ライブラリを呼び出せます。[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) のマネージド ラスタライザはフォールバック レンダラーです。産業用 HMI、監視パネル、ログ画面、レポート、国産 Linux のオフィス ツールを対象とし、Linux デスクトップと Android は必須、Windows は主要な実運用プラットフォーム、macOS/iOS は長期的な対応対象です。既定は JIT で、NativeAOT は最適化目標です。

ソース: https://github.com/NewLifeX/NewLife.UI  
NuGet: `NewLife.UI`

## クイックスタート

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "こんにちは、NewLife.UI" });

var button = new Button { Content = "OK" };
button.Click += (s, e) => Console.WriteLine("クリックされました");
root.Children.Add(button);

// ヘッドレス: 要素ツリーをそのまま PNG に描画（ウィンドウ不要）
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

`net8.0` と `net10.0` を対象とします。プラットフォームパッケージはウィンドウプロトコルではなく OS 名で命名されます。

## パッケージ

| パッケージ | 役割 |
| --- | --- |
| `NewLife.UI` | 要素ツリー、Measure/Arrange レイアウト、スタイルとテーマ、コントロール、入力ルーティング、コンポジタ |
| `NewLife.UI.Windows` | Windows ウィンドウ、メッセージループ、Per-Monitor V2 DPI、GDI による表示 |
| `NewLife.UI.Linux` | ディスプレイサーバ検出（X11 と Wayland）、X11/Wayland ウィンドウと表示 |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | macOS（Mac Catalyst）、Android、iOS のプラットフォームバックエンド |
| `NewLife.UI.Desktop` | メタパッケージ: `NewLife.UI` と現在のデスクトップバックエンド |

## 機能

メインパッケージには、可視性と無効化を備えた要素ツリー、2 段階の Measure/Arrange レイアウト、型・クラス・名前によるスタイルセレクタとカスケードするプロパティバインディング、ヒットテストとバブリングする入力ルーティング、イメージングラスタライザを呼び出すテーマ駆動のコンポジタ、フォント検出とテキストレイアウト、任意の要素ツリーを画像フレームや PNG に変換するヘッドレスホストが含まれます。

<details>
<summary><b>レイアウト</b></summary>
| 機能 | 提供内容 |
| --- | --- |
| 要素ツリー | 親子関係、可視性（表示・非表示・折りたたみ）、ウィンドウ座標 |
| 2 段階レイアウト | Measure が希望サイズを計算し、Arrange がマージンとパディングを加味して最終境界を書き込む |
| スタックパネル | 間隔を指定した横方向・縦方向の積み重ね |
| グリッド | 行と列の均等分割 |
| リスト | クリックで選択できる縦方向リスト |
| コンテンツコントロール | ページ切り替え用に子を 1 つずつ表示 |

</details>

<details>
<summary><b>スタイルとテーマ</b></summary>
| 機能 | 提供内容 |
| --- | --- |
| セレクタ | 要素の型、スタイルクラス、要素名によるマッチング |
| カスケード | 後のルールが前のルールを上書き |
| プロパティバインディング | 文字列・数値・真偽値・列挙型をキャッシュ済みリフレクションで対象の型に変換 |
| テーマ | 角丸とフォントサイズを含むライト／ダーク配色 |

</details>

<details>
<summary><b>コントロール</b></summary>
| コントロール | 備考 |
| --- | --- |
| Label | 文字ごとに幅を見積もるテキスト |
| Button | 左ボタンを離すと `Click` が発生 |
| TextBox | 単一行のテキスト入力、キャレットは未対応 |
| ListBox | 選択変更イベント付きの項目 |
| Panel / Border / Spacer | レイアウト用コンテナとフィラー |

</details>

<details>
<summary><b>入力</b></summary>
| 機能 | 提供内容 |
| --- | --- | 
| ヒットテスト | 最も深い可視要素を取得、後から追加した兄弟が優先 |
| バブリング | ハンドラはヒットした要素から親の連鎖をさかのぼり、処理されるまで実行 |
| ポインタイベント | 押下、移動、離上、ホイール |
| キーボードイベント | キー押下、キー離上、テキスト入力 |

</details>

<details>
<summary><b>プラットフォームバックエンド</b></summary>
| プラットフォーム | ウィンドウ | 表示 | 状態 |
| --- | --- | --- | --- |
| Windows | User32 メッセージループ、Per-Monitor V2 DPI | GDI と Direct2D | 実装済み |
| Linux | オンデマンド `dlopen` による X11、ネイティブ Wayland | XPutImage と wl_shm | 実装済み |
| macOS | Mac Catalyst（UIKit） | CoreGraphics | 実装済み、実機外観は未確認 |
| Android | JNI Activity と Surface | JNI/Surface | 実装済み、エミュレーターで確認 |
| iOS | UIKit | CoreGraphics | 実装済み、実機タッチは未確認 |

</details>

## 依存関係の方向

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` は UI 型を一切参照しません。プラットフォーム ブリッジ パッケージは OS のネイティブ ライブラリを呼び出せます。オプションの外部ブリッジ パッケージはサードパーティのネイティブ UI ライブラリを参照できますが、メイン パッケージと `NewLife.UI.Desktop` はそれらに依存しません。

## エコシステムマップ

NewLife は独立したバージョン管理を持つオープンソースプロジェクトによる階層型エコシステムです。このマップはすべての NewLife リポジトリで共有されています。

| プロジェクト | 概要 | ダウンロード数 |
| --- | --- | --- |
| **基盤** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | データとメッセージング | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Web と分散システム | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | AI とビジョン | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 産業と IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 車載テレマティクス | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | ドメインコンポーネント | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **ツールとプロダクト** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | ログ、設定、キャッシュ、ネットワーク、シリアライズ、スケジューリング、APM トレーシング。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | データミドルウェア: 数百億行規模の単一テーブル、自動シャーディング、読み書き分離、10 種類以上のデータベースに対応。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | 高性能ネットワークライブラリ: 単一マシンで 177 万 pps / 14.5 Gbps（TCP 1KB、2026-10）、400 万の長時間 TCP 接続。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | クライアント/サーバーアプリと IoT デバイス向けのプロトコル通信および RPC フレームワーク。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | .NET アプリを OS のデーモンとしてインストールします: Windows サービスと Linux systemd。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | コンソール、Web、API、サービス、データ、IoT プロジェクト向けの `dotnet new` プロジェクトテンプレート。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | マイクロ秒級のレイテンシ、毎秒数百万の操作、メッセージキュー内蔵の Redis クライアント。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Apache RocketMQ と Alibaba Cloud Message Queue 向けの純マネージド RocketMQ クライアント。** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Alibaba Cloud IoT 接続を含む MQTT クライアントとサーバー。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | C# によるハイブリッドデータベース: 組み込みまたはネットワーク、リレーショナル、時系列、メッセージキュー、KV を 1 つに統合。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | NewLife データスタック上に構築された MySql ドライバとヘルパー層。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | REST、WebSocket、ネイティブ RPC トランスポートに対応した純マネージド TDengine ADO.NET ドライバ。ネイティブ依存なし。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **サードパーティ依存ゼロで XCode ORM と統合された純 C# の Presto/Trino ADO.NET ドライバ。** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | 迅速な管理プラットフォーム構築フレームワーク: 権限、SSO、OAuth サーバー、CRUD スキャフォールディング。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Cube 向けの分離フロントエンド例: Swagger 付き WebAPI バックエンドと React、Vue、Blazor クライアント。 | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 分散サービスプラットフォーム: ノード管理、APM、設定センター、レジストリ、リリースセンター。 | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | シャーディング、リトライ、バックフィルを備えた分散タスクとリアルタイムデータスケジューリングのプラットフォーム。 | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | 46 社の LLM プロバイダーを統合するクライアントと、すぐに使える Web チャットアプリ ChatAI。 | — |
| **純マネージド画像ライブラリ: ネイティブ依存なしのピクセルモデル、コーデック契約、描画、メタデータ。** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | 軽量で完全マネージドの UI フレームワーク: イメージングラスタライザの上に要素ツリー、レイアウト、スタイル、コントロール、プラットフォームバックエンドを提供。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | ビジョンアルゴリズム: NewLife.Imaging 上の OCR、バーコード、物体検出、顔認識。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | .NET 向け表形式機械学習: データベースのテーブルや Excel シートを配備可能な予測・分類モデルに変換。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | プロトコル契約とデバイス抽象を定義する IoT 標準ライブラリ。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | NewLife.IoT 上の Modbus TCP/RTU/ASCII 実装。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | NewLife.IoT 上のシーメンス PLC プロトコル。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | NewLife.IoT 上のオムロン PLC プロトコル。 | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | NewLife.IoT 上の三菱 Melsec PLC プロトコル。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Modbus TCP 上に構築されたシュナイダー PLC 通信用ドライバ。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 産業データアクセス向けの OPC クライアント。 | — |
| **BACnet ビルオートメーションプロトコルスタック。** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | 長距離 IoT 接続向けの LoRaWAN 低電力広域プロトコル。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | ゲートウェイとデバイス管理を備えた軽量オープンソース IoT プラットフォーム。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 808 車両位置測位プロトコル: 2011/2013/2019 年版、70 以上のメッセージボディ。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **交通管理部門向けの JT/T 809 プラットフォーム間プロトコル。** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | JT/T 1078 車載動画: RTP 解析、FLV/fMP4 再多重化、ライブストリーミング。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Excel、Word、PPT、PDF と 15 種類以上の文書形式を 1 つのパッケージで扱えます。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | クロスプラットフォーム音声: コーデック、デバイス I/O、DSP、コンテナ、ストリーミング。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 動画コーデック、コンテナ形式、フレーム処理、ストリーミング。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | 百度、Amap、Tencent、天地図を統合し、ジオコーディングと座標変換を提供。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | オフラインのメモリマップドデータベースとオンライン API フォールバックによる IPv4 ジオロケーション。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **中国の祝日と振替出勤日を判定するライブラリ。年間データを内蔵し旧暦の祝日にも対応、完全オフライン。** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 開発者向けツールボックス: ネットワーク、シリアルポート、暗号、正規表現、Modbus、MQTT。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | ユニットテスト拡張: テスト基底クラス、データ駆動テスト、依存性注入ヘルパー。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | セルフホスト型 Git ソースコード管理システム。 | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 古いホストから起動した際に対応する .NET ランタイムを自動でインストールします。 | — |

> バッジは各プロジェクトの主要パッケージを示します。テーマ、拡張、サテライトパッケージは各 NuGet ページに一覧があります。ここに掲載していない 30 以上のパッケージ（FTP、Office 拡張、プロトコルドライバなど）は [NewLifeX 組織](https://github.com/NewLifeX) と [newlifex.com](https://newlifex.com) で入手できます。

## ドキュメント

| ドキュメント | 説明 |
| --- | --- |
| [要件定義](Doc/需求文档.md) | ビジョン、プラットフォームの段階、モジュール範囲 |
| [機能一覧](Doc/功能清单.md) | 実装、テスト、ドキュメントの状況 |
| [アーキテクチャ設計](Doc/架构设计.md) | レイヤーの責務、中核となる契約、設計上の決定 |
| [競合分析](Doc/竞品分析.md) | Avalonia、WPF、GTK、Qt などとの比較 |
| [グラフィックスと UI のチュートリアル](Doc/图形与UI教程.md) | 10 段階のグラフィックスパイプラインとパッケージ分割 |
| [利用ガイド](Doc/使用规范.md) | パッケージ選択、依存関係、命名、スレッド |

## コントリビュート

Issue とプルリクエストを歓迎します。送信前に CI と同じチェックを実行してください:

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## 使用許諾

[MIT License](LICENSE)
