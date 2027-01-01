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

## 生态版图

NewLife 生态按依赖分层，各项目独立版本、独立发版。下面的版图在所有 NewLife 仓库中逐字一致；每个项目链接到代码仓库与对应的 NuGet 包。

| 项目 | 一句话定位 | 下载量 |
| --- | --- | --- |
| **基础底座** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | 日志、配置、缓存、网络、序列化、定时调度与 APM 追踪。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | 数据中间件：单表百亿级、自动分表、读写分离，支持 10 多种数据库。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | 高性能网络库：单机 177 万 pps、14.5 Gbps（TCP 1KB，2026-10 实测），400 万 Tcp 长连接。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 协议通信与 RPC 框架，面向 CS 应用与物联网设备。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 把 .NET 应用安装为操作系统守护进程：Windows 服务与 Linux systemd。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | `dotnet new` 项目模板：控制台、Web、WebApi、服务、数据与物联网。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **数据存储与消息** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Redis 客户端：微秒级延迟、百万级吞吐，内置消息队列。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | 纯托管 RocketMQ 客户端，支持 Apache RocketMQ 与阿里云消息队列。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | MQTT 客户端与服务端，客户端支持阿里云物联网。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | C# 混合数据库：嵌入/网络双模，关系型、时序、消息队列与 KV 于一体。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | MySql 驱动与数据访问辅助层，基于 NewLife 数据栈实现。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | 纯托管 TDengine ADO.NET 驱动：REST、WebSocket 与原生 RPC 三种连接方式，零本机依赖。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | 纯 C# Presto/Trino ADO.NET 驱动，零第三方依赖，支持 XCode ORM 集成。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Web 与分布式** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | 魔方快速开发平台：用户权限、SSO、OAuth 服务端与 CRUD 脚手架。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.Vue](https://github.com/NewLifeX/NewLife.Cube/tree/master/NewLife.Cube.Vue) | 魔方 Vue 皮肤：基于 Vue 3 与 Element Plus，由后端字段元数据驱动，开箱即用的第三代管理后台前端。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.Vue?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.Vue) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | 魔方 React 皮肤：由后端字段元数据驱动，开箱即用的第三代管理后台前端。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | 星尘分布式服务平台：节点管理、APM、配置中心、注册中心与发布中心。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | 蚂蚁调度：分布式任务与实时数据平台，支持分片、重试与回溯补算。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **AI、界面与视觉** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | 开源 AI 基础库：统一接入 47 家主流大模型服务商，支持函数调用、MCP、多模态与多智能体。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [ChatAI](https://github.com/NewLifeX/NewLife.AI/tree/master/NewLife.ChatAI) | 基于 NewLife.AI 的开箱即用 Web 对话应用与统一 AI 网关，可独立部署或嵌入 ASP.NET Core 项目。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ChatAI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ChatAI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | 纯托管图像基础库：内置 JPEG、PNG、GIF、BMP、TIFF、WebP 等编解码，支持像素处理、绘制、文字与元数据，零原生依赖。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Imaging?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Imaging) |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 轻量纯托管界面框架：界面树、布局、样式、控件与输入路由，面向工控 HMI、监控面板与信创桌面，基于 NewLife.Imaging 提供光栅渲染。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UI) |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | 视觉算法库：OCR、条码、目标检测与人脸识别，构建在 NewLife.Imaging 之上。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Vision?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Vision) |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | 面向 .NET 的表格机器学习：把数据库表与 Excel 变成可部署的预测与分类模型。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.ML?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.ML) |
| **工业与物联网** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | IoT 标准库，定义物联网通信协议契约与设备抽象。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Modbus TCP/RTU/ASCII，基于 NewLife.IoT 实现。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | 西门子 PLC 协议，基于 NewLife.IoT 实现。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | 欧姆龙 PLC 协议，基于 NewLife.IoT 实现。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | 三菱 Melsec PLC 协议，基于 NewLife.IoT 实现。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | 施耐德 PLC 通信驱动，基于 Modbus TCP。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | OPC UA / OPC DA 客户端，用于过程控制与工业数据采集。 | [![OPC UA](https://img.shields.io/nuget/dt/NewLife.OpcUa?style=flat-square&logo=nuget&label=OPC%20UA)](https://www.nuget.org/packages/NewLife.OpcUa) [![OPC DA](https://img.shields.io/nuget/dt/NewLife.OpcDa?style=flat-square&logo=nuget&label=OPC%20DA)](https://www.nuget.org/packages/NewLife.OpcDa) |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | BACnet 楼宇自控协议栈。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | 超低功耗物联网远程通信协议 LoRaWAN。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 开源轻量级 IoT 平台，含网关与设备管理。 | — |
| **车联网** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | JT/T 808 车辆定位协议：70+ 消息体，覆盖 2011/2013/2019 三个版本。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | JT/T 809 部标平台互联协议，面向运输管理部门。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 1078 车载视频：RTP 解析、FLV/fMP4 转封装与直播推送。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **领域组件** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | 一个包覆盖 Excel、Word、PPT、PDF 等 15+ 文档格式。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | 跨平台音频：编解码、设备 IO、DSP、容器与流式处理。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | 视频编解码、封装格式、帧处理与流媒体。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 百度/高德/腾讯/天地图统一接口，支持地理编码与坐标转换。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | IPv4 归属地：离线内存映射库 + 在线 API 双源。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | 中国假期识别库：内置每年假期与调休数据，支持农历节日，完全离线。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **工具与产品** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 码神工具：网络、串口、加解密、正则、Modbus 与 MQTT。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | 单元测试扩展库：测试基类、数据驱动与依赖注入辅助。 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [XProxy](https://github.com/NewLifeX/XProxy) | 代理服务器宿主：内置 NAT 反向代理、HTTP 正向代理与 HTTP 反向代理，支持服务托管、配置热更新与 NativeAOT。 | — |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | 自托管 Git 源代码管理系统。 | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 从低版本宿主启动时，自动安装匹配的 .NET 运行时。 | — |

> 徽章取各项目主要 NuGet 包；OPC 并列展示 UA 与 DA 两个包，其它主题包、扩展包与卫星包见对应 NuGet 页面。未在表中列出的其它组件（Office 扩展、各类协议驱动与皮肤等）见 [NewLifeX 组织](https://github.com/NewLifeX) 与 [newlifex.com](https://newlifex.com)。

## 新生命开发团队

<img src="https://newlifex.com/logo.png" width="48" align="right" alt="NewLife" />

新生命团队（NewLife）成立于 2002 年，二十余年专注 .NET、物联网与 AI 技术生态，主导开源项目近百个（生态版图收录 48 个主干项目），以“学无先后达者为师”为信条。

开源项目覆盖电力、物流快递、医疗健康、汽车电子、工业控制、教育、跨境电商、企业管理、互联网、大数据与信创等行业，为这些行业提供软硬件一体化解决方案。

开源组件在 NuGet 累计下载 <!--nuget-total:start-->6.97M<!--nuget-total:end--> 次（全生态口径，截至 2026-12）。

官网：https://newlifex.com · 开源组织：https://github.com/NewLifeX · NuGet：https://www.nuget.org/profiles/newlife

<details>
<summary>微信公众号：智能大石头（扫码关注）</summary>

![智能大石头](https://newlifex.com/stone.jpg)

</details>

## 许可证

[MIT License](LICENSE)
