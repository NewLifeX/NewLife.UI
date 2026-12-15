# NewLife.UI – framework UI léger entièrement managé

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> English | 简体中文 | 繁體中文 | Español | Deutsch | 日本語 | **[Français](README.fr.md)** | Português | Русский | 한국어 | العربية

Un framework UI léger et entièrement managé pour .NET : arbre d’éléments, mise en page en deux phases, styles, contrôles fréquents et routage des entrées. Le paquet principal ne contient aucun code natif ; les paquets pont de plateforme peuvent appeler les bibliothèques natives du système, et le rasterizer managé de [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) sert de rendu de repli. Il cible les HMI industrielles, les panneaux de supervision, les écrans de journaux, les rapports et les outils bureautiques Linux domestiques : Linux et Android sont obligatoires, Windows est la première plateforme de production, macOS/iOS sont des engagements à long terme. L’exécution par défaut utilise JIT ; NativeAOT est un objectif d’optimisation.

Source : https://github.com/NewLifeX/NewLife.UI  
NuGet :

[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging)

NuGet: `NewLife.UI`

## Démarrage rapide

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "Bonjour, NewLife.UI" });

var button = new Button { Content = "OK" };
button.Click += (s, e) => Console.WriteLine("clic");
root.Children.Add(button);

// Sans fenêtre : rendre l'arbre d'éléments directement en PNG, aucune fenêtre requise
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

Cible `net8.0` et `net10.0`. Les packages de plateforme portent le nom du système d'exploitation, pas celui du protocole de fenêtre.


## Installation

| Package | Rôle |
| --- | --- |
| `NewLife.UI` | Arbre d'éléments, mise en page Measure/Arrange, styles et thèmes, contrôles, routage des entrées, compositeur |
| `NewLife.UI.Windows` | Fenêtre Windows, boucle de messages, DPI Per-Monitor V2 et présentation GDI |
| `NewLife.UI.Linux` | Détection du serveur d'affichage (X11 et Wayland), fenêtres et présentation X11/Wayland |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | Back-ends de plateforme macOS (Mac Catalyst), Android et iOS |
| `NewLife.UI.Desktop` | Méta-package : `NewLife.UI` plus le back-end de bureau actuel |

## Fonctionnalités

Le package principal fournit l'arbre d'éléments avec visibilité et invalidation, une mise en page Measure/Arrange en deux phases, des sélecteurs de style par type, classe et nom avec liaison de propriétés en cascade, le test de survol et un routage des entrées par propagation, un compositeur piloté par le thème qui appelle le rastériseur d'image, la détection des polices et la composition de texte, ainsi qu'un hôte sans fenêtre qui transforme n'importe quel arbre d'éléments en image ou en PNG.

<details>
<summary><b>Mise en page</b></summary>
| Capacité | Ce qu'elle apporte |
| --- | --- |
| Arbre d'éléments | Relations parent/enfant, visibilité (visible, masqué, réduit), coordonnées de fenêtre |
| Mise en page en deux phases | Measure calcule la taille souhaitée, Arrange fixe les limites finales avec marges et remplissage |
| Panneau empilé | Empilement horizontal et vertical avec espacement |
| Grille | Répartition régulière en lignes et colonnes |
| Liste | Liste verticale avec sélection au clic |
| Conteneur de contenu | Affiche un seul enfant à la fois pour changer de page |

</details>

<details>
<summary><b>Styles et thèmes</b></summary>
| Capacité | Ce qu'elle apporte |
| --- | --- |
| Sélecteurs | Correspondance par type d'élément, classe de style ou nom d'élément |
| Cascade | Les règles plus récentes remplacent les précédentes |
| Liaison de propriétés | Convertit chaînes, nombres, booléens et énumérations vers le type cible avec réflexion mise en cache |
| Thèmes | Palettes claire et sombre avec rayon d'angle et taille de police |

</details>

<details>
<summary><b>Contrôles</b></summary>
| Contrôle | Remarques |
| --- | --- |
| Label | Texte dont la largeur est estimée caractère par caractère |
| Button | Le relâchement du bouton gauche déclenche `Click` |
| TextBox | Saisie de texte sur une ligne, pas encore de curseur |
| ListBox | Éléments avec événement de changement de sélection |
| Panel / Border / Spacer | Conteneurs de mise en page et éléments de remplissage |

</details>

<details>
<summary><b>Entrées</b></summary>
| Capacité | Ce qu'elle apporte |
| --- | --- |
| Test de survol | L'élément visible le plus profond ; les frères suivants l'emportent |
| Propagation | Les gestionnaires s'exécutent de l'élément touché jusqu'à la chaîne des parents jusqu'à traitement |
| Événements de pointeur | Appui, déplacement, relâchement et molette |
| Événements clavier | Appui, relâchement de touche et saisie de texte |

</details>

<details>
<summary><b>Back-ends de plateforme</b></summary>
| Plateforme | Fenêtre | Présentation | État |
| --- | --- | --- | --- |
| Windows | Boucle de messages User32, DPI Per-Monitor V2 | GDI et Direct2D | Implémenté |
| Linux | X11 via `dlopen` et Wayland natif | XPutImage et wl_shm | Implémenté |
| macOS | Mac Catalyst (UIKit) | CoreGraphics | Implémenté; apparence réelle à vérifier |
| Android | JNI Activity et Surface | JNI/Surface | Implémenté; vérifié sur émulateur |
| iOS | UIKit | CoreGraphics | Implémenté; tactile réel à vérifier |

</details>

## Sens des dépendances

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` ne référence jamais de types UI. Les packages pont de plateforme peuvent appeler les bibliothèques natives du système ; les packages pont externes optionnels peuvent référencer des bibliothèques UI natives tierces, tandis que le package principal et `NewLife.UI.Desktop` restent indépendants de ces dépendances.

## Carte de l'écosystème

NewLife est un écosystème en couches de projets open source versionnés indépendamment. Cette carte est partagée par tous les dépôts NewLife.

| Projet | Rôle | Téléchargements |
| --- | --- | --- |
| **Fondations** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Données et messagerie | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Web et distribué | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | IA et vision | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Industrie et IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Télématique embarquée | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Composants métier | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Outils et produits** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Journalisation, configuration, cache, réseau, sérialisation, planification et traçage APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Middleware de données : tables uniques à l'échelle de dizaines de milliards, partitionnement automatique, séparation lecture/écriture et plus de 10 bases de données. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Bibliothèque réseau haute performance : 1,77 M pps / 14,5 Gbit/s sur une seule machine (TCP 1 Ko, 10-2026) et 4 M de connexions TCP persistantes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Communication par protocole et framework RPC pour les applications client/serveur et les appareils IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Installe les applications .NET comme démons du système : services Windows et systemd sous Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Modèles de projet `dotnet new` pour les projets console, web, API, service, données et IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Client Redis à latence de l'ordre de la microseconde, des millions d'opérations par seconde et des files de messages intégrées. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Client RocketMQ entièrement managé pour Apache RocketMQ et le service de files de messages d'Alibaba Cloud.** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Client et serveur MQTT, y compris la connectivité Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Base de données hybride en C# : embarquée ou en réseau, relationnelle, séries temporelles, file de messages et KV réunis. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Pilote MySql et couche d'aide construits sur la pile de données NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Pilote ADO.NET TDengine entièrement managé avec transports REST, WebSocket et RPC natif, sans dépendance native. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **Pilote ADO.NET Presto/Trino en C# pur, sans dépendance tierce et intégré à l'ORM XCode.** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Framework pour bâtir rapidement une plateforme d'administration : permissions, SSO, serveur OAuth et échafaudage CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Exemple de front-end découplé pour Cube : back-end WebAPI avec Swagger et clients React, Vue et Blazor. | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Plateforme de services distribués : gestion des nœuds, APM, centre de configuration, registre et centre de publication. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Plateforme de tâches distribuées et de planification de données en temps réel avec partitionnement, nouvelles tentatives et rattrapage. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Client unifié pour 46 fournisseurs de LLM, plus ChatAI, une application web de chat prête à l'emploi. | — |
| **Bibliothèque d'image entièrement managée : modèle de pixels, contrats de codec, dessin et métadonnées sans dépendance native.** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Framework UI léger et entièrement managé : arbre d'éléments, mise en page, styles, contrôles et back-ends de plateforme sur le rastériseur d'images. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Algorithmes de vision : OCR, codes-barres, détection d'objets et reconnaissance faciale sur NewLife.Imaging. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Apprentissage automatique tabulaire pour .NET : transformez des tables de base de données et des feuilles Excel en modèles de prédiction et de classification déployables. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Bibliothèque standard IoT définissant des contrats de protocole et des abstractions d'appareils. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Implémentation Modbus TCP/RTU/ASCII sur NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Protocole PLC Siemens sur NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Protocole PLC Omron sur NewLife.IoT. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Protocole PLC Mitsubishi Melsec sur NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Pilote de communication pour automates Schneider fondé sur Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Client OPC pour l'accès aux données industrielles. | — |
| **Pile de protocole d'automatisation du bâtiment BACnet.** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protocole LoRaWAN basse consommation à large zone pour la connectivité IoT longue portée. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Plateforme IoT open source légère avec gestion des passerelles et des appareils. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocole de localisation de véhicules JT/T 808 : plus de 70 corps de message, versions 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Protocole inter-plateformes JT/T 809 pour les autorités de transport.** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Vidéo embarquée JT/T 1078 : analyse RTP, remultiplexage FLV/fMP4 et diffusion en direct. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Un seul package pour Excel, Word, PPT, PDF et plus de 15 formats de documents. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Audio multiplateforme : codecs, E/S d'appareils, DSP, conteneurs et diffusion en continu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Codecs vidéo, formats de conteneur, traitement des images et diffusion en continu. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Interface unifiée sur Baidu, AMap, Tencent et Tianditu avec géocodage et conversion de coordonnées. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Géolocalisation IPv4 avec une base hors ligne mappée en mémoire et une API en ligne en secours. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Bibliothèque d'identification des jours fériés chinois et des jours travaillés décalés, avec données annuelles intégrées et support des fêtes lunaires, entièrement hors ligne.** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Boîte à outils pour développeurs : réseau, port série, cryptographie, expressions régulières, Modbus et MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Extensions de tests unitaires : classes de base, tests pilotés par les données et aides à l'injection de dépendances. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Système de gestion de code source Git auto-hébergé. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Installe automatiquement le runtime .NET correspondant lorsqu'il est lancé depuis un hôte plus ancien. | — |

> Les badges indiquent le package principal de chaque projet ; les packages de thème, d'extension et satellites sont listés sur leurs pages NuGet. Les 30+ packages non listés ici (FTP, extensions Office, pilotes de protocole, etc.) sont disponibles dans l'[organisation NewLifeX](https://github.com/NewLifeX) et sur [newlifex.com](https://newlifex.com).

## Documentation

| Document | Description |
| --- | --- |
| [Exigences](Doc/需求文档.md) | Vision, niveaux de plateforme et périmètre des modules |
| [Liste des fonctionnalités](Doc/功能清单.md) | État de l'implémentation, des tests et de la documentation |
| [Architecture](Doc/架构设计.md) | Responsabilités des couches, contrats clés et décisions de conception |
| [Analyse concurrentielle](Doc/竞品分析.md) | Comparaison avec Avalonia, WPF, GTK, Qt et autres |
| [Tutoriel graphismes et UI](Doc/图形与UI教程.md) | Pipeline graphique en dix étapes et découpage des packages |
| [Guide d'utilisation](Doc/使用规范.md) | Choix des packages, dépendances, nommage et threading |

## Contribuer

Les issues et pull requests sont les bienvenues. Veuillez exécuter les mêmes vérifications que la CI avant de soumettre :

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## Licence du projet

[MIT License](LICENSE)
