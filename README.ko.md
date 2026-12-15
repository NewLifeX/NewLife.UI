# NewLife.UI - 경량 관리형 UI 프레임워크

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [العربية](README.ar.md)
<!-- lang:end -->

> English | 简体中文 | 繁體中文 | Español | Deutsch | 日本語 | Français | Português | Русский | **[한국어](README.ko.md)** | العربية

.NET용 경량 완전 관리형 UI 프레임워크입니다. 요소 트리, 2단계 레이아웃, 스타일, 자주 쓰는 컨트롤, 입력 라우팅을 제공합니다. 메인 패키지에는 네이티브 코드가 없으며, 플랫폼 브리지 패키지가 시스템 네이티브 라이브러리를 호출할 수 있습니다. [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging)의 관리형 래스터라이저는 폴백 렌더러입니다. 산업용 HMI, 모니터링 패널, 로그 화면, 보고서 및 국내 Linux 사무 도구를 대상으로 하며 Linux 데스크톱과 Android는 필수, Windows는 첫 번째 생산 플랫폼, macOS/iOS는 장기 지원 대상입니다. 기본 실행은 JIT이며 NativeAOT는 최적화 목표입니다.

소스: https://github.com/NewLifeX/NewLife.UI  
NuGet:

[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging)

NuGet: `NewLife.UI`

## 빠른 시작

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "안녕하세요, NewLife.UI" });

var button = new Button { Content = "확인" };
button.Click += (s, e) => Console.WriteLine("클릭됨");
root.Children.Add(button);

// 헤드리스: 요소 트리를 곧바로 PNG로 렌더링하며 창이 필요 없음
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

`net8.0`과 `net10.0`을 지원합니다. 플랫폼 패키지는 창 프로토콜이 아니라 운영체제 이름으로 명명됩니다.


## 패키지

| 패키지 | 역할 |
| --- | --- |
| `NewLife.UI` | 요소 트리, Measure/Arrange 레이아웃, 스타일과 테마, 컨트롤, 입력 라우팅, 컴포지터 |
| `NewLife.UI.Windows` | Windows 창, 메시지 루프, Per-Monitor V2 DPI, GDI 표시 |
| `NewLife.UI.Linux` | 디스플레이 서버 감지(X11 및 Wayland), X11/Wayland 창 및 표시 |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | macOS(Mac Catalyst), Android, iOS 플랫폼 백엔드 |
| `NewLife.UI.Desktop` | 메타 패키지: `NewLife.UI`와 현재 데스크톱 백엔드 |

## 기능

기본 패키지에는 표시 여부와 무효화를 갖춘 요소 트리, 2단계 Measure/Arrange 레이아웃, 타입·클래스·이름별 스타일 선택자와 캐스케이드 속성 바인딩, 적중 테스트와 버블링 입력 라우팅, 이미징 래스터라이저를 호출하는 테마 기반 컴포지터, 글꼴 탐색과 텍스트 레이아웃, 그리고 어떤 요소 트리든 이미지 프레임이나 PNG로 변환하는 헤드리스 호스트가 포함됩니다.

<details>
<summary><b>레이아웃</b></summary>
| 기능 | 제공 사항 |
| --- | --- |
| 요소 트리 | 부모/자식 관계, 표시 여부(표시, 숨김, 축소), 창 좌표 |
| 2단계 레이아웃 | Measure가 원하는 크기를 계산하고 Arrange가 여백과 패딩을 반영해 최종 경계를 기록 |
| 스택 패널 | 간격을 둔 가로·세로 배치 |
| 그리드 | 행과 열의 균등 분할 |
| 목록 | 클릭으로 선택하는 세로 목록 |
| 콘텐츠 컨트롤 | 페이지 전환을 위해 한 번에 하나의 자식만 표시 |

</details>

<details>
<summary><b>스타일과 테마</b></summary>
| 기능 | 제공 사항 |
| --- | --- |
| 선택자 | 요소 타입, 스타일 클래스 또는 요소 이름으로 매칭 |
| 캐스케이드 | 나중 규칙이 이전 규칙을 덮어씀 |
| 속성 바인딩 | 문자열, 숫자, 불리언, 열거형을 캐시된 리플렉션으로 대상 타입에 변환 |
| 테마 | 모서리 반경과 글꼴 크기를 포함한 라이트/다크 색상 |

</details>

<details>
<summary><b>컨트롤</b></summary>
| 컨트롤 | 비고 |
| --- | --- |
| Label | 문자 단위로 너비를 추정하는 텍스트 |
| Button | 마우스 왼쪽 버튼을 놓으면 `Click` 발생 |
| TextBox | 한 줄 텍스트 입력, 캐럿은 아직 없음 |
| ListBox | 선택 변경 이벤트가 있는 항목 |
| Panel / Border / Spacer | 레이아웃 컨테이너와 채움 요소 |

</details>

<details>
<summary><b>입력</b></summary>
| 기능 | 제공 사항 |
| --- | --- |
| 적중 테스트 | 가장 깊은 표시 요소를 찾고, 나중에 추가된 형제가 우선 |
| 버블링 | 처리될 때까지 적중 요소에서 부모 체인으로 핸들러 실행 |
| 포인터 이벤트 | 누름, 이동, 놓음, 휠 |
| 키보드 이벤트 | 키 누름, 키 놓음, 텍스트 입력 |

</details>

<details>
<summary><b>플랫폼 백엔드</b></summary>
| 플랫폼 | 창 | 표시 | 상태 |
| --- | --- | --- | --- |
| Windows | User32 메시지 루프, Per-Monitor V2 DPI | GDI 및 Direct2D | 구현됨 |
| Linux | 필요 시 `dlopen`으로 X11, 네이티브 Wayland | XPutImage 및 wl_shm | 구현됨 |
| macOS | Mac Catalyst(UIKit) | CoreGraphics | 구현됨, 실기 외관 확인 필요 |
| Android | JNI Activity 및 Surface | JNI/Surface | 구현됨, 에뮬레이터 확인 |
| iOS | UIKit | CoreGraphics | 구현됨, 실기 터치 확인 필요 |

</details>

## 의존성 방향

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging`은 UI 타입을 참조하지 않습니다. 플랫폼 브리지 패키지는 운영체제 네이티브 라이브러리를 호출할 수 있고, 선택적 외부 브리지 패키지는 타사 네이티브 UI 라이브러리를 참조할 수 있지만 메인 패키지와 `NewLife.UI.Desktop`은 해당 의존성이 없습니다.

## 생태계 지도

NewLife는 독립적으로 버전이 매겨진 오픈 소스 프로젝트들의 계층형 생태계입니다. 이 지도는 모든 NewLife 저장소가 공유합니다.

| 프로젝트 | 설명 | 다운로드 |
| --- | --- | --- |
| **기반** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | 데이터와 메시징 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | 웹과 분산 시스템 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | AI와 비전 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | 산업과 IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | 차량 텔레매틱스 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | 도메인 컴포넌트 | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **도구와 제품** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | 로깅, 구성, 캐싱, 네트워킹, 직렬화, 스케줄링, APM 추적. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | 데이터 미들웨어: 수백억 행 규모의 단일 테이블, 자동 샤딩, 읽기/쓰기 분리, 10종 이상의 데이터베이스 지원. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | 고성능 네트워크 라이브러리: 단일 머신에서 177만 pps / 14.5 Gbps(TCP 1KB, 2026-10), 400만 개의 장수 TCP 연결. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | 클라이언트/서버 애플리케이션과 IoT 기기를 위한 프로토콜 통신 및 RPC 프레임워크. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | .NET 애플리케이션을 운영체제 데몬으로 설치합니다: Windows 서비스와 Linux systemd. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | 콘솔, 웹, API, 서비스, 데이터, IoT 프로젝트용 `dotnet new` 프로젝트 템플릿. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | 마이크로초 지연, 초당 수백만 건의 연산, 내장 메시지 큐를 갖춘 Redis 클라이언트. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Apache RocketMQ와 Alibaba Cloud 메시지 큐를 위한 순수 관리형 RocketMQ 클라이언트.** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Alibaba Cloud IoT 연결을 포함한 MQTT 클라이언트와 서버. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | C#로 작성한 하이브리드 데이터베이스: 임베디드 또는 네트워크, 관계형, 시계열, 메시지 큐, KV를 하나로. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | NewLife 데이터 스택 위에 구축된 MySql 드라이버와 보조 계층. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | REST, WebSocket, 네이티브 RPC 전송을 지원하는 순수 관리형 TDengine ADO.NET 드라이버로, 네이티브 의존성이 없습니다. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **서드파티 의존성 없이 XCode ORM과 통합된 순수 C# Presto/Trino ADO.NET 드라이버.** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | 빠른 관리 플랫폼 구축 프레임워크: 권한, SSO, OAuth 서버, CRUD 스캐폴딩. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Cube용 분리형 프런트엔드 예제: Swagger가 포함된 WebAPI 백엔드와 React, Vue, Blazor 클라이언트. | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | 분산 서비스 플랫폼: 노드 관리, APM, 구성 센터, 레지스트리, 릴리스 센터. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | 샤딩, 재시도, 백필을 지원하는 분산 작업 및 실시간 데이터 스케줄링 플랫폼. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | 46개 LLM 제공업체를 위한 통합 클라이언트와 바로 사용할 수 있는 웹 채팅 애플리케이션 ChatAI. | — |
| **순수 관리형 이미지 라이브러리: 네이티브 의존성이 없는 픽셀 모델, 코덱 계약, 그리기, 메타데이터.** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | 경량의 완전 관리형 UI 프레임워크: 이미징 래스터라이저 위에 요소 트리, 레이아웃, 스타일, 컨트롤, 플랫폼 백엔드를 제공. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | 비전 알고리즘: NewLife.Imaging 기반의 OCR, 바코드, 객체 감지, 얼굴 인식. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | .NET용 표 형식 머신러닝: 데이터베이스 테이블과 Excel 시트를 배포 가능한 예측 및 분류 모델로 변환. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | 프로토콜 계약과 기기 추상화를 정의하는 IoT 표준 라이브러리. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | NewLife.IoT 기반 Modbus TCP/RTU/ASCII 구현. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | NewLife.IoT 기반 지멘스 PLC 프로토콜. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | NewLife.IoT 기반 오므론 PLC 프로토콜. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | NewLife.IoT 기반 미쓰비시 Melsec PLC 프로토콜. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Modbus TCP 기반 슈나이더 PLC 통신 드라이버. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | 산업 데이터 액세스를 위한 OPC 클라이언트. | — |
| **BACnet 빌딩 자동화 프로토콜 스택.** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | 장거리 IoT 연결을 위한 LoRaWAN 저전력 광역 프로토콜. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | 게이트웨이와 기기 관리를 갖춘 경량 오픈 소스 IoT 플랫폼. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | JT/T 808 차량 위치 프로토콜: 2011/2013/2019 버전, 70개 이상의 메시지 본문. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **교통 당국을 위한 JT/T 809 플랫폼 간 프로토콜.** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | JT/T 1078 차량용 영상: RTP 파싱, FLV/fMP4 리먹싱, 라이브 스트리밍. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Excel, Word, PPT, PDF와 15가지 이상의 문서 형식을 하나의 패키지로 제공. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | 크로스 플랫폼 오디오: 코덱, 기기 입출력, DSP, 컨테이너, 스트리밍. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | 비디오 코덱, 컨테이너 형식, 프레임 처리, 스트리밍. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Baidu, AMap, Tencent, Tianditu를 통합한 인터페이스로 지오코딩과 좌표 변환을 제공. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | 오프라인 메모리 매핑 데이터베이스와 온라인 API 대체 수단을 갖춘 IPv4 지오로케이션. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **중국 공휴일과 조정 근무일을 식별하는 라이브러리: 연간 데이터 내장, 음력 명절 지원, 완전 오프라인.** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | 개발자 도구 모음: 네트워크, 시리얼 포트, 암호화, 정규식, Modbus, MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | 단위 테스트 확장: 테스트 기본 클래스, 데이터 기반 테스트, 의존성 주입 도우미. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | 자체 호스팅 Git 소스 코드 관리 시스템. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | 구버전 호스트에서 시작하면 일치하는 .NET 런타임을 자동으로 설치합니다. | — |

> 배지는 각 프로젝트의 기본 패키지를 보여 줍니다. 테마, 확장, 부속 패키지는 각 NuGet 페이지에 나열되어 있습니다. 여기에 없는 30개 이상의 패키지(FTP, Office 확장, 프로토콜 드라이버 등)는 [NewLifeX 조직](https://github.com/NewLifeX)과 [newlifex.com](https://newlifex.com)에서 제공됩니다.

## 문서

| 문서 | 설명 |
| --- | --- |
| [요구사항](Doc/需求文档.md) | 비전, 플랫폼 단계, 모듈 범위 |
| [기능 목록](Doc/功能清单.md) | 구현, 테스트, 문서 상태 |
| [아키텍처 설계](Doc/架构设计.md) | 계층 책임, 핵심 계약, 설계 결정 |
| [경쟁 분석](Doc/竞品分析.md) | Avalonia, WPF, GTK, Qt 등과의 비교 |
| [그래픽과 UI 튜토리얼](Doc/图形与UI教程.md) | 10단계 그래픽 파이프라인과 패키지 분할 |
| [사용 가이드](Doc/使用规范.md) | 패키지 선택, 의존성, 명명, 스레드 |

## 기여하기

이슈와 풀 리퀘스트를 환영합니다. 제출 전에 CI와 동일한 검사를 실행해 주세요:

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## 라이선스 조건

[MIT License](LICENSE)
