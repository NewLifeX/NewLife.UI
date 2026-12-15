# NewLife.UI - 轻量托管界面框架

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
🌐 [English](README.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> **[English](README.md)** | 简体中文

轻量、纯托管的 .NET 界面框架：界面树、两阶段布局、样式、高频控件与输入路由。主包内部不含原生代码；平台桥接包可调用系统原生库，[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) 纯托管光栅作为兜底渲染。定位为工控领域的操作类 HMI、监控面板、日志屏、报表，以及信创办公工具：Linux 桌面和 Android 是必达平台，Windows 是第一生产平台，macOS/iOS 长期必达；默认使用 JIT，NativeAOT 是优化目标。

源码：https://github.com/NewLifeX/NewLife.UI  
NuGet：`NewLife.UI`

## 快速开始

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "你好，NewLife.UI" });

var button = new Button { Content = "确定" };
button.Click += (s, e) => Console.WriteLine("clicked");
root.Children.Add(button);

// 无窗口渲染：界面树直接出 PNG
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

目标框架为 `net8.0` 与 `net10.0`。平台包按操作系统命名，而不是按窗口协议命名。

`Samples/UiDemo` 是跨平台统一样例：在 Windows 与 Linux 打开真实窗口（macOS 走 Mac Catalyst），各平台渲染出同一棵界面树、同一套外观。加 `--once --png out.png` 则不开窗口，只渲染一帧，供 CI 使用。

## 包结构

| 包 | 职责 |
| --- | --- |
| `NewLife.UI` | 界面树、Measure/Arrange 布局、样式与主题、控件、输入路由、合成器 |
| `NewLife.UI.Windows` | Windows 窗口、消息循环、Per-Monitor V2 DPI 与 GDI 呈现 |
| `NewLife.UI.Linux` | 显示服务器探测（X11 与 Wayland），X11 与原生 Wayland 建窗与呈现 |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | macOS（Mac Catalyst）、Android 与 iOS 平台后端 |
| `NewLife.UI.Desktop` | 元包：`NewLife.UI` 加当前桌面后端 |

## 功能特性

主包提供带可见性与失效标记的界面树、两阶段 Measure/Arrange 布局、按类型与类名和名称匹配并可级联的样式、命中测试与冒泡事件路由、调用图像光栅的主题化合成器、字体探测与文本排版，以及把任意界面树渲染为图像帧或 PNG 的无窗口宿主。

<details>
<summary><b>布局</b></summary>

| 能力 | 说明 |
| --- | --- |
| 界面树 | 父子关系、可见性（可见、隐藏、折叠）、窗口坐标 |
| 两阶段布局 | Measure 计算期望尺寸，Arrange 写入最终位置并计入边距与内边距 |
| 堆叠容器 | 横向与纵向堆叠，可设间距 |
| 网格容器 | 行列均分 |
| 列表 | 纵向列表，点击选中 |
| 内容容器 | 同一时刻只显示一个子元素，用于页面切换 |

</details>

<details>
<summary><b>样式与主题</b></summary>

| 能力 | 说明 |
| --- | --- |
| 选择器 | 按元素类型、样式类名或元素名称匹配 |
| 级联 | 后注册的规则覆盖先注册的规则 |
| 属性绑定 | 字符串、数字、布尔与枚举按目标属性类型转换，反射结果带缓存 |
| 主题 | 浅色与深色配色，含圆角与字号 |

</details>

<details>
<summary><b>控件</b></summary>

| 控件 | 说明 |
| --- | --- |
| 标签 | 按字符宽度估算文本尺寸 |
| 按钮 | 左键抬起触发 `Click` |
| 输入框 | 单行文本输入，暂无光标 |
| 列表 | 列表项与选中变化事件 |
| 面板 / 边框 / 占位块 | 布局容器与填充元素 |

</details>

<details>
<summary><b>输入</b></summary>

| 能力 | 说明 |
| --- | --- |
| 命中测试 | 取最深的可见元素，后添加的兄弟元素在上层 |
| 冒泡 | 处理器从命中元素向父链执行，处理即停止 |
| 指针事件 | 按下、移动、抬起与滚轮 |
| 键盘事件 | 按键按下、抬起与文本输入类型 |

</details>

<details>
<summary><b>平台后端</b></summary>

| 平台 | 窗口 | 呈现 | 状态 |
| --- | --- | --- | --- |
| Windows | User32 消息循环、Per-Monitor V2 DPI | GDI 与 Direct2D | 已实现 |
| Linux | 按需 `dlopen` X11 与原生 Wayland | XPutImage 与 wl_shm | 已实现 |
| macOS | Mac Catalyst（UIKit） | CoreGraphics | 已实现，真机外观待复核 |
| Android | JNI Activity 与 Surface | JNI/Surface | 已实现，模拟器验证 |
| iOS | UIKit | CoreGraphics | 已实现，真机触控待复核 |

</details>

## 依赖方向

```text
NewLife.Imaging（像素模型、光栅器、绘制原语、文字、合成）
        ▲
NewLife.UI（界面树、布局、样式、控件、事件）
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` 不引用任何界面类型。平台桥接包可以调用系统原生库，可选的第三方外部桥接包可以引用第三方原生 UI 库；主包和 `NewLife.UI.Desktop` 不直接依赖这些库。

## 生态版图

NewLife 是由多个独立版本号的开源项目组成的分层生态，本表在各仓库间共享。

| 项目 | 一句话定位 | 下载量 |
| --- | --- | --- |
| **基础框架** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | 日志、配置、缓存、网络、序列化、调度与 APM 追踪。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | 数据中间件：单表百亿级、自动分表、读写分离、10+ 种数据库。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | 高性能网络库：单机 177 万 pps / 14.5 Gbps（TCP 1KB，2026-10），400 万长连接。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 面向客户端/服务端应用与物联网设备的协议通信与 RPC 框架。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 把 .NET 应用安装为操作系统守护进程：Windows 服务与 Linux systemd。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | 用于控制台、Web、API、服务、数据与物联网项目的 `dotnet new` 项目模板。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **数据与消息** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | 微秒级延迟、每秒数百万次操作、内建消息队列的 Redis 客户端。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | 面向 Apache RocketMQ 与阿里云消息队列的纯托管 RocketMQ 客户端。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT 客户端与服务端，包含阿里云物联网接入。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | C# 混合数据库：嵌入或联网、关系型、时序、消息队列与 KV 合一。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | 构建于 NewLife 数据栈之上的 MySql 驱动与辅助层。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | 纯托管 TDengine ADO.NET 驱动，支持 REST、WebSocket 与原生 RPC 传输，无原生依赖。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | 零第三方依赖且集成 XCode ORM 的纯 C# Presto/Trino ADO.NET 驱动。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web 与分布式** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | 快速后台管理平台框架：权限、SSO、OAuth 服务端与 CRUD 脚手架。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Cube 的解耦前端示例：WebAPI 后端（含 Swagger）加 React、Vue 与 Blazor 客户端。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | 分布式服务平台：节点管理、APM、配置中心、注册中心与发布中心。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | 分布式任务与实时数据调度平台，支持分片、重试与回填。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI 与视觉** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | 统一接入 46 家 LLM 提供商的客户端，外加开箱即用的网页聊天应用 ChatAI。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | 纯托管图像基础库：像素模型、编解码契约、光栅器、绘制原语与文字，零原生依赖。 | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 轻量纯托管界面框架：界面树、布局、样式、控件与各平台后端，构建在图像光栅内核之上。 | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | 视觉算法：OCR、条码、目标检测与人脸识别，构建于 NewLife.Imaging 之上。 | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | 面向 .NET 的表格机器学习：把数据库表与 Excel 表变成可部署的预测与分类模型。 | — |
| **工业与物联网** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | 定义协议契约与设备抽象的物联网标准库。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | 构建于 NewLife.IoT 之上的 Modbus TCP/RTU/ASCII 实现。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | 构建于 NewLife.IoT 之上的西门子 PLC 协议。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | 构建于 NewLife.IoT 之上的欧姆龙 PLC 协议。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | 构建于 NewLife.IoT 之上的三菱 Melsec PLC 协议。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | 基于 Modbus TCP 的施耐德 PLC 通信驱动。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | 面向工业数据访问的 OPC 客户端。 | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet 楼宇自控协议栈。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | 面向远距离物联网连接的 LoRaWAN 低功耗广域协议。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 轻量开源物联网平台，含网关与设备管理。 | — |
| **车载与遥测** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 车辆定位协议：70+ 消息体，2011/2013/2019 版。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | 面向交通运输主管部门的 JT/T 809 平台间协议。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 车载视频：RTP 解析、FLV/fMP4 转封装与直播推流。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **领域组件** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | 一个包涵盖 Excel、Word、PPT、PDF 与 15+ 种文档格式。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | 跨平台音频：编解码、设备 I/O、DSP、容器与流式处理。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | 视频编解码、容器格式、帧处理与流式处理。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 统一封装百度、高德、腾讯与天地图，提供地理编码与坐标转换。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | IPv4 地理位置定位，离线内存映射数据库加在线 API 兜底。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | 中国节假日与调休识别库，内建年度数据并支持农历节日，完全离线。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **工具与产品** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 开发者工具箱：网络、串口、加密、正则、Modbus 与 MQTT。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | 单元测试扩展：测试基类、数据驱动测试与依赖注入辅助。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | 自托管的 Git 源码管理系统。 | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 从旧宿主启动时自动安装匹配的 .NET 运行时。 | — |

> Badges show the primary package of each project; theme, extension and satellite packages are listed on their NuGet pages. The 30+ packages not listed here (FTP, Office extensions, protocol drivers and more) are available under the [NewLifeX organization](https://github.com/NewLifeX) and on [newlifex.com](https://newlifex.com).

## 文档

| 文档 | 说明 |
| --- | --- |
| [需求文档](Doc/需求文档.md) | 愿景、平台分档与模块范围 |
| [功能清单](Doc/功能清单.md) | 实现、测试与注释状态 |
| [架构设计](Doc/架构设计.md) | 分层归属、核心契约与设计决策 |
| [竞品分析](Doc/竞品分析.md) | 与 Avalonia、WPF、GTK#、Qt 等的对比 |
| [图形与UI教程](Doc/图形与UI教程.md) | 十环节图形管线与拆包思路 |
| [使用规范](Doc/使用规范.md) | 包选择、依赖边界、命名与线程约定 |

## 参与贡献

欢迎提交 Issue 与 Pull Request。提交前请运行与 CI 相同的检查：

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## 许可

[MIT License](LICENSE)
