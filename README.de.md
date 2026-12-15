# NewLife.UI – schlankes, vollständig verwaltetes UI-Framework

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> English | 简体中文 | 繁體中文 | Español | **[Deutsch](README.de.md)** | 日本語 | Français | Português | Русский | 한국어 | العربية

Ein schlankes, vollständig verwaltetes UI-Framework für .NET: Elementbaum, zweiphasiges Layout, Stile, häufig genutzte Steuerelemente und Eingabe-Routing. Das Hauptpaket enthält keinen nativen Code; Plattform-Bridge-Pakete können systemeigene Bibliotheken aufrufen, und der verwaltete Rasterizer von [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) dient als Fallback-Renderer. Ziel sind industrielle HMI, Monitoring-Panels, Log-Bildschirme, Berichte und Bürowerkzeuge für heimisches Linux: Linux-Desktop und Android sind erforderlich, Windows ist die erste Produktionsplattform, macOS/iOS langfristige Ziele. Standardmäßig läuft die Anwendung mit JIT; NativeAOT ist ein Optimierungsziel.

Quelle: https://github.com/NewLifeX/NewLife.UI  
NuGet: `NewLife.UI`

## Schnellstart

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "Hallo, NewLife.UI" });

var button = new Button { Content = "OK" };
button.Click += (s, e) => Console.WriteLine("geklickt");
root.Children.Add(button);

// Ohne Fenster: den Elementbaum direkt als PNG rendern, ganz ohne Fenster
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

Unterstützt `net8.0` und `net10.0`. Plattformpakete sind nach dem Betriebssystem benannt, nicht nach dem Fensterprotokoll.

## Pakete

| Paket | Rolle |
| --- | --- |
| `NewLife.UI` | Elementbaum, Measure/Arrange-Layout, Stile und Themes, Steuerelemente, Eingabe-Routing, Compositor |
| `NewLife.UI.Windows` | Windows-Fenster, Nachrichtenschleife, Per-Monitor-V2-DPI und GDI-Darstellung |
| `NewLife.UI.Linux` | Erkennung des Display-Servers (X11 und Wayland), Fenster und Darstellung für X11/Wayland |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | Plattform-Backends macOS (Mac Catalyst), Android und iOS |
| `NewLife.UI.Desktop` | Metapaket: `NewLife.UI` plus das aktuelle Desktop-Backend |

## Funktionen

Das Hauptpaket enthält den Elementbaum mit Sichtbarkeit und Invalidierung, ein zweiphasiges Measure/Arrange-Layout, Stilselektoren nach Typ, Klasse und Name mit kaskadierender Eigenschaftsbindung, Treffertests und sprudelndes Eingabe-Routing, einen themenbasierten Compositor, der den Bild-Rasterizer aufruft, Schriftart-Erkennung und Textlayout sowie einen fensterlosen Host, der jeden Elementbaum in ein Bild oder PNG verwandelt.

<details>
<summary><b>Layout</b></summary>
| Fähigkeit | Nutzen |
| --- | --- |
| Elementbaum | Eltern-Kind-Beziehungen, Sichtbarkeit (sichtbar, verborgen, eingeklappt), Fensterkoordinaten |
| Zweiphasiges Layout | Measure berechnet die Wunschgröße, Arrange schreibt die endgültigen Grenzen inklusive Rändern und Innenabstand |
| Stack-Panel | Horizontales und vertikales Stapeln mit Abstand |
| Raster | Gleichmäßige Aufteilung in Zeilen und Spalten |
| Liste | Vertikale Liste mit Auswahl per Klick |
| Inhaltssteuerelement | Zeigt jeweils ein Kind für den Seitenwechsel |

</details>

<details>
<summary><b>Stile und Themes</b></summary>
| Fähigkeit | Nutzen |
| --- | --- |
| Selektoren | Treffer nach Elementtyp, Stilklasse oder Elementname |
| Kaskade | Spätere Regeln überschreiben frühere |
| Eigenschaftsbindung | Wandelt Zeichenfolgen, Zahlen, Wahrheitswerte und Enumerationen mit zwischengespeicherter Reflexion in den Zieltyp um |
| Themes | Helle und dunkle Farbschemata mit Eckenradius und Schriftgröße |

</details>

<details>
<summary><b>Steuerelemente</b></summary>
| Steuerelement | Hinweise |
| --- | --- |
| Label | Text mit pro Zeichen geschätzter Breite |
| Button | Das Loslassen der linken Maustaste löst `Click` aus |
| TextBox | Einzeilige Texteingabe, noch ohne Cursor |
| ListBox | Einträge mit Ereignis bei geänderter Auswahl |
| Panel / Border / Spacer | Layout-Container und Füllflächen |

</details>

<details>
<summary><b>Eingabe</b></summary>
| Fähigkeit | Nutzen |
| --- | --- |
| Treffertest | Das tiefste sichtbare Element; spätere Geschwister gewinnen |
| Sprudeln | Handler laufen vom getroffenen Element die Elternkette hinauf, bis das Ereignis behandelt ist |
| Zeigerereignisse | Drücken, Bewegen, Loslassen und Mausrad |
| Tastaturereignisse | Tastendruck, Tastenloslassen und Texteingabe |

</details>

<details>
<summary><b>Plattform-Backends</b></summary>
| Plattform | Fenster | Darstellung | Status |
| --- | --- | --- | --- |
| Windows | User32-Nachrichtenschleife, Per-Monitor-V2-DPI | GDI und Direct2D | Implementiert |
| Linux | X11 über `dlopen` und natives Wayland | XPutImage und wl_shm | Implementiert |
| macOS | Mac Catalyst (UIKit) | CoreGraphics | Implementiert; Geräteansicht ausstehend |
| Android | JNI Activity und Surface | JNI/Surface | Implementiert; im Emulator geprüft |
| iOS | UIKit | CoreGraphics | Implementiert; Geräte-Touch ausstehend |

</details>

## Abhängigkeitsrichtung

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` referenziert nie UI-Typen. Plattform-Bridge-Pakete dürfen native Betriebssystembibliotheken aufrufen; optionale externe Bridge-Pakete dürfen native UI-Bibliotheken von Drittanbietern referenzieren, während das Hauptpaket und `NewLife.UI.Desktop` nicht direkt von ihnen abhängen.

## Ökosystem-Karte

NewLife ist ein geschichtetes Ökosystem unabhängig versionierter Open-Source-Projekte. Diese Karte wird von allen NewLife-Repositories gemeinsam genutzt.

| Projekt | Zweck | Downloads |
| --- | --- | --- |
| **Grundlagen** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Daten und Messaging | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Web und verteilte Systeme | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | KI und Vision | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Industrie und IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Fahrzeugtelematik | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Domänenkomponenten | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Werkzeuge und Produkte** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Protokollierung, Konfiguration, Caching, Netzwerk, Serialisierung, Planung und APM-Tracing. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Daten-Middleware: einzelne Tabellen im Maßstab von Dutzenden Milliarden Zeilen, automatisches Sharding, Lese-/Schreibtrennung und über 10 Datenbanken. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Hochleistungs-Netzwerkbibliothek: 1,77 Mio. pps / 14,5 Gbit/s auf einer Maschine (TCP 1 KB, 10-2026) und 4 Mio. langlebige TCP-Verbindungen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Protokollkommunikation und RPC-Framework für Client/Server-Anwendungen und IoT-Geräte. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Installiert .NET-Anwendungen als Betriebssystemdienste: Windows-Dienste und Linux systemd. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | `dotnet new`-Projektvorlagen für Konsolen-, Web-, API-, Dienst-, Daten- und IoT-Projekte. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Redis-Client mit Mikrosekunden-Latenz, Millionen Operationen pro Sekunde und integrierten Nachrichtenwarteschlangen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Vollständig verwalteter RocketMQ-Client für Apache RocketMQ und den Message-Queue-Dienst von Alibaba Cloud.** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | MQTT-Client und -Server, einschließlich Anbindung an Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Hybride Datenbank in C#: eingebettet oder im Netz, relational, Zeitreihen, Nachrichtenwarteschlange und KV in einem. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | MySql-Treiber und Hilfsschicht auf dem NewLife-Daten-Stack. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Vollständig verwalteter TDengine-ADO.NET-Treiber mit REST-, WebSocket- und native-RPC-Transport, ohne native Abhängigkeit. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **Reiner C#-Presto/Trino-ADO.NET-Treiber ohne Abhängigkeiten von Drittanbietern und mit XCode-ORM-Integration.** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Framework für schnell aufgebaute Admin-Plattformen: Berechtigungen, SSO, OAuth-Server und CRUD-Gerüste. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Entkoppeltes Frontend-Beispiel für Cube: WebAPI-Backend mit Swagger sowie React-, Vue- und Blazor-Clients. | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Plattform für verteilte Dienste: Knotenverwaltung, APM, Konfigurationscenter, Registry und Release-Center. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Plattform für verteilte Aufgaben und Echtzeit-Datenplanung mit Sharding, Wiederholungen und Backfill. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Einheitlicher Client für 46 LLM-Anbieter plus ChatAI, eine sofort einsatzbereite Web-Chat-Anwendung. | — |
| **Vollständig verwaltete Bildbibliothek: Pixelmodell, Codec-Verträge, Zeichnen und Metadaten ohne native Abhängigkeiten.** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Schlankes, vollständig verwaltetes UI-Framework: Elementbaum, Layout, Stile, Steuerelemente und Plattform-Backends auf dem Bild-Rasterizer. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Vision-Algorithmen: OCR, Barcodes, Objekterkennung und Gesichtserkennung auf Basis von NewLife.Imaging. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Tabellarisches maschinelles Lernen für .NET: Datenbanktabellen und Excel-Blätter in einsatzbereite Prognose- und Klassifikationsmodelle verwandeln. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | IoT-Standardbibliothek mit Protokollverträgen und Geräteabstraktionen. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Modbus-TCP/RTU/ASCII-Implementierung auf Basis von NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Siemens-PLC-Protokoll auf Basis von NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Omron-PLC-Protokoll auf Basis von NewLife.IoT. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Mitsubishi-Melsec-PLC-Protokoll auf Basis von NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Kommunikationstreiber für Schneider-SPS auf Basis von Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | OPC-Client für den Zugriff auf Industriedaten. | — |
| **Protokollstapel für die Gebäudeautomation BACnet.** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | LoRaWAN-Protokoll für stromsparende Weitbereichsverbindungen im IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Schlanke Open-Source-IoT-Plattform mit Gateway- und Geräteverwaltung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Fahrzeugortungsprotokoll JT/T 808: über 70 Nachrichtenkörper, 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Plattform-zu-Plattform-Protokoll JT/T 809 für Verkehrsbehörden.** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Fahrzeuginternes Video nach JT/T 1078: RTP-Parsing, FLV/fMP4-Remuxing und Live-Streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Ein Paket für Excel, Word, PPT, PDF und über 15 Dokumentformate. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Plattformübergreifendes Audio: Codecs, Geräte-E/A, DSP, Container und Streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Videocodecs, Containerformate, Bildverarbeitung und Streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Einheitliche Schnittstelle zu Baidu, AMap, Tencent und Tianditu mit Geokodierung und Koordinatenumrechnung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | IPv4-Geolokalisierung mit einer Offline-Datenbank im Speicher-Mapping und einer Online-API als Ausweichlösung. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Bibliothek zur Erkennung chinesischer Feiertage und verschobener Arbeitstage mit eingebauten Jahresdaten und Unterstützung für Mondfesttage, vollständig offline.** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Werkzeugkasten für Entwickler: Netzwerk, serielle Schnittstelle, Kryptografie, reguläre Ausdrücke, Modbus und MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Erweiterungen für Unit-Tests: Testbasisklassen, datengetriebene Tests und Hilfen für Dependency Injection. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Selbst gehostetes Git-Quellcode-Verwaltungssystem. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Installiert bei einem Start aus einem älteren Host automatisch die passende .NET-Runtime. | — |

> Die Badges zeigen das Hauptpaket jedes Projekts; Theme-, Erweiterungs- und Zusatzpakete sind auf den jeweiligen NuGet-Seiten zu finden. Die über 30 hier nicht aufgeführten Pakete (FTP, Office-Erweiterungen, Protokolltreiber und mehr) sind in der [NewLifeX-Organisation](https://github.com/NewLifeX) und auf [newlifex.com](https://newlifex.com) verfügbar.

## Dokumentation

| Dokument | Beschreibung |
| --- | --- |
| [Anforderungen](Doc/需求文档.md) | Vision, Plattformstufen und Modulumfang |
| [Funktionsliste](Doc/功能清单.md) | Status von Umsetzung, Tests und Dokumentation |
| [Architektur](Doc/架构设计.md) | Schichtzuständigkeit, zentrale Verträge und Designentscheidungen |
| [Wettbewerbsanalyse](Doc/竞品分析.md) | Vergleich mit Avalonia, WPF, GTK, Qt und anderen |
| [Grafik- und UI-Tutorial](Doc/图形与UI教程.md) | Zehnteilige Grafik-Pipeline und Paketaufteilung |
| [Nutzungsleitfaden](Doc/使用规范.md) | Paketauswahl, Abhängigkeiten, Benennung und Threading |

## Mitwirken

Issues und Pull Requests sind willkommen. Bitte führe vor dem Einreichen dieselben Prüfungen wie die CI aus:

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## Lizenzbedingungen

[MIT License](LICENSE)
