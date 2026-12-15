# NewLife.UI: framework de interfaz ligero y gestionado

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> English | 简体中文 | 繁體中文 | **[Español](README.es.md)** | Deutsch | 日本語 | Français | Português | Русский | 한국어 | العربية

Un framework de interfaz ligero y totalmente gestionado para .NET: árbol de elementos, diseño en dos fases, estilos, controles frecuentes y enrutamiento de entrada. El paquete principal no contiene código nativo; los paquetes puente de plataforma pueden llamar bibliotecas nativas del sistema, y el rasterizador gestionado de [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) actúa como renderizador de respaldo. Se orienta a HMI industriales, paneles de supervisión, pantallas de registros, informes y herramientas de oficina en Linux doméstico: Linux y Android son obligatorios, Windows es la primera plataforma de producción y macOS/iOS son compromisos a largo plazo. La ejecución predeterminada usa JIT; NativeAOT es un objetivo de optimización.

Origen: https://github.com/NewLifeX/NewLife.UI  
NuGet: `NewLife.UI`

## Inicio rápido

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "Hola, NewLife.UI" });

var button = new Button { Content = "Aceptar" };
button.Click += (s, e) => Console.WriteLine("clic");
root.Children.Add(button);

// Sin ventana: renderiza el árbol de elementos directamente a PNG, sin necesidad de ventana
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

Admite `net8.0` y `net10.0`. Los paquetes de plataforma se nombran según el sistema operativo, no según el protocolo de ventanas.

## Paquetes

| Paquete | Función |
| --- | --- |
| `NewLife.UI` | Árbol de elementos, diseño Measure/Arrange, estilos y temas, controles, enrutamiento de entrada, compositor |
| `NewLife.UI.Windows` | Ventana de Windows, bucle de mensajes, DPI Per-Monitor V2 y presentación por GDI |
| `NewLife.UI.Linux` | Detección del servidor de pantalla (X11 y Wayland), ventanas y presentación X11/Wayland |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | Back-ends de plataforma macOS (Mac Catalyst), Android e iOS |
| `NewLife.UI.Desktop` | Meta-paquete: `NewLife.UI` más el back-end de escritorio actual |

## Características

El paquete principal incluye el árbol de elementos con visibilidad e invalidación, un diseño Measure/Arrange en dos fases, selectores de estilo por tipo, clase y nombre con enlace de propiedades en cascada, pruebas de impacto y enrutamiento de entrada con propagación ascendente, un compositor basado en temas que llama al rasterizador de imagen, sondeo de fuentes y composición de texto, y un host sin ventana que convierte cualquier árbol de elementos en un fotograma o un PNG.

<details>
<summary><b>Diseño</b></summary>
| Capacidad | Qué aporta |
| --- | --- |
| Árbol de elementos | Relaciones padre/hijo, visibilidad (visible, oculto, contraído), coordenadas de ventana |
| Diseño en dos fases | Measure calcula el tamaño deseado; Arrange fija los límites finales con márgenes y relleno |
| Panel de pila | Apilamiento horizontal y vertical con espaciado |
| Cuadrícula | Reparto uniforme de filas y columnas |
| Lista | Lista vertical con selección por clic |
| Contenedor de contenido | Muestra un hijo cada vez para cambiar de página |

</details>

<details>
<summary><b>Estilos y temas</b></summary>
| Capacidad | Qué aporta |
| --- | --- |
| Selectores | Coincidencia por tipo de elemento, clase de estilo o nombre de elemento |
| Cascada | Las reglas posteriores anulan a las anteriores |
| Enlace de propiedades | Convierte cadenas, números, booleanos y enumeraciones al tipo de destino con reflexión en caché |
| Temas | Paletas clara y oscura con radio de esquina y tamaño de fuente |

</details>

<details>
<summary><b>Controles</b></summary>
| Control | Notas |
| --- | --- |
| Label | Texto con ancho estimado por carácter |
| Button | Soltar el botón izquierdo genera `Click` |
| TextBox | Entrada de texto de una sola línea, aún sin cursor |
| ListBox | Elementos con evento de cambio de selección |
| Panel / Border / Spacer | Contenedores de diseño y rellenos |

</details>

<details>
<summary><b>Entrada</b></summary>
| Capacidad | Qué aporta |
| --- | --- |
| Pruebas de impacto | El elemento visible más profundo; ganan los hermanos posteriores |
| Propagación ascendente | Los controladores se ejecutan desde el elemento alcanzado hacia la cadena de ancestros hasta que se maneja el evento |
| Eventos de puntero | Pulsación, movimiento, liberación y rueda |
| Eventos de teclado | Pulsación y liberación de teclas y entrada de texto |

</details>

<details>
<summary><b>Back-ends de plataforma</b></summary>
| Plataforma | Ventana | Presentación | Estado |
| --- | --- | --- | --- |
| Windows | Bucle de mensajes de User32, DPI Per-Monitor V2 | GDI y Direct2D | Implementado |
| Linux | X11 mediante `dlopen` y Wayland nativo | XPutImage y wl_shm | Implementado |
| macOS | Mac Catalyst (UIKit) | CoreGraphics | Implementado; apariencia real pendiente |
| Android | Activity y Surface mediante JNI | JNI/Surface | Implementado; verificado en emulador |
| iOS | UIKit | CoreGraphics | Implementado; toque real pendiente |

</details>

## Dirección de dependencias

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` nunca referencia tipos de interfaz. Los paquetes puente de plataforma pueden llamar bibliotecas nativas del sistema; los paquetes puente externos opcionales pueden referenciar bibliotecas de UI nativas de terceros, mientras que el paquete principal y `NewLife.UI.Desktop` permanecen libres de esas dependencias.

## Mapa del ecosistema

NewLife es un ecosistema por capas de proyectos de código abierto con versiones independientes. Este mapa es compartido por todos los repositorios de NewLife.

| Proyecto | Qué hace | Descargas |
| --- | --- | --- |
| **Fundamentos** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Datos y mensajería | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Web y distribuido | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | IA y visión | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Industrial e IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Telemática de vehículos | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Componentes de dominio | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Herramientas y productos** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Registro, configuración, caché, red, serialización, programación y trazas APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Middleware de datos: tablas únicas a escala de decenas de miles de millones, fragmentación automática, separación de lectura y escritura y más de 10 bases de datos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Biblioteca de red de alto rendimiento: 1,77 M pps / 14,5 Gbps en una sola máquina (TCP de 1 KB, 10-2026) y 4 M de conexiones TCP persistentes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Marco de comunicación por protocolo y de RPC para aplicaciones cliente/servidor y dispositivos IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Instala aplicaciones .NET como demonios del sistema operativo: servicios de Windows y systemd de Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Plantillas de proyecto de `dotnet new` para consola, web, API, servicios, datos e IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Cliente Redis con latencia de microsegundos, millones de operaciones por segundo y colas de mensajes integradas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Cliente RocketMQ totalmente gestionado para Apache RocketMQ y el servicio de colas de mensajes de Alibaba Cloud.** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Cliente y servidor MQTT, incluida la conectividad con Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Base de datos híbrida en C#: integrada o en red, relacional, de series temporales, cola de mensajes y KV en una sola. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Controlador y capa de ayuda de MySql construidos sobre la pila de datos de NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Controlador ADO.NET de TDengine totalmente gestionado con transportes REST, WebSocket y RPC nativo, sin dependencias nativas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **Controlador ADO.NET de Presto/Trino en C# puro, sin dependencias de terceros e integración con el ORM XCode.** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Framework para crear rápidamente plataformas de administración: permisos, SSO, servidor OAuth y andamiaje CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Ejemplo de front-end desacoplado para Cube: back-end WebAPI con Swagger y clientes React, Vue y Blazor. | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Plataforma de servicios distribuidos: gestión de nodos, APM, centro de configuración, registro y centro de despliegue. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Plataforma de tareas distribuidas y programación de datos en tiempo real con fragmentación, reintentos y relleno de datos. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Cliente unificado para 46 proveedores de LLM más ChatAI, una aplicación web de chat lista para usar. | — |
| **Base de imagen totalmente gestionada: modelo de píxeles, contratos de códec, dibujo y metadatos sin dependencias nativas.** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Framework de interfaz ligero y totalmente gestionado: árbol de elementos, diseño, estilos, controles y back-ends de plataforma sobre el rasterizador de imagen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Algoritmos de visión: OCR, códigos de barras, detección de objetos y reconocimiento facial sobre NewLife.Imaging. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Aprendizaje automático tabular para .NET: convierte tablas de bases de datos y hojas de Excel en modelos de predicción y clasificación desplegables. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Biblioteca estándar de IoT que define contratos de protocolo y abstracciones de dispositivos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Implementación de Modbus TCP/RTU/ASCII sobre NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Protocolo de PLC Siemens sobre NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Protocolo de PLC Omron sobre NewLife.IoT. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Protocolo de PLC Mitsubishi Melsec sobre NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Controlador de comunicación para PLC Schneider basado en Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Cliente OPC para acceso a datos industriales. | — |
| **Pila del protocolo de automatización de edificios BACnet.** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protocolo LoRaWAN de baja potencia y área amplia para conectividad IoT de largo alcance. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Plataforma IoT de código abierto y ligera con gestión de pasarelas y dispositivos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocolo de posicionamiento de vehículos JT/T 808: más de 70 cuerpos de mensaje, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Protocolo plataforma a plataforma JT/T 809 para autoridades de transporte.** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Vídeo a bordo JT/T 1078: análisis RTP, remultiplexado FLV/fMP4 y transmisión en vivo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Un solo paquete para Excel, Word, PPT, PDF y más de 15 formatos de documento. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Audio multiplataforma: códecs, E/S de dispositivos, DSP, contenedores y transmisión. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Códecs de vídeo, formatos de contenedor, procesamiento de fotogramas y transmisión. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Interfaz unificada sobre Baidu, AMap, Tencent y Tianditu con geocodificación y conversión de coordenadas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Geolocalización IPv4 con una base de datos offline mapeada en memoria y una API en línea como respaldo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Biblioteca para identificar festivos chinos y días laborables ajustados, con datos anuales integrados y compatibilidad con festivales lunares, totalmente offline.** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Caja de herramientas para desarrolladores: red, puerto serie, criptografía, expresiones regulares, Modbus y MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Extensiones de pruebas unitarias: clases base de prueba, pruebas basadas en datos y utilidades de inyección de dependencias. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistema autohospedado de gestión de código fuente Git. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Instala automáticamente el entorno de ejecución de .NET correspondiente cuando se inicia desde un host más antiguo. | — |

> Las insignias muestran el paquete principal de cada proyecto; los paquetes de temas, extensiones y satélites se muestran en sus páginas de NuGet. Los más de 30 paquetes que no aparecen aquí (FTP, extensiones de Office, controladores de protocolos y más) están disponibles en la [organización NewLifeX](https://github.com/NewLifeX) y en [newlifex.com](https://newlifex.com).

## Documentación

| Documento | Descripción |
| --- | --- |
| [Requisitos](Doc/需求文档.md) | Visión, niveles de plataforma y alcance del módulo |
| [Lista de funciones](Doc/功能清单.md) | Estado de implementación, pruebas y documentación |
| [Arquitectura](Doc/架构设计.md) | Propiedad de capas, contratos principales y decisiones de diseño |
| [Análisis competitivo](Doc/竞品分析.md) | Comparación con Avalonia, WPF, GTK, Qt y otros |
| [Tutorial de gráficos e interfaz](Doc/图形与UI教程.md) | Canal gráfico de diez etapas y división de paquetes |
| [Guía de uso](Doc/使用规范.md) | Selección de paquetes, dependencias, nombres e hilos |

## Contribuir

Las incidencias y las solicitudes de incorporación de cambios son bienvenidas. Ejecuta las mismas comprobaciones que la integración continua antes de enviar:

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## Licencia del proyecto

[MIT License](LICENSE)
