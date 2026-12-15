# NewLife.UI – framework de UI leve e totalmente gerenciado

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Русский](README.ru.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> English | 简体中文 | 繁體中文 | Español | Deutsch | 日本語 | Français | **[Português](README.pt.md)** | Русский | 한국어 | العربية

Um framework de UI leve e totalmente gerenciado para .NET: árvore de elementos, layout em duas fases, estilos, controles frequentes e roteamento de entrada. O pacote principal não contém código nativo; pacotes de ponte de plataforma podem chamar bibliotecas nativas do sistema, e o rasterizador gerenciado do [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) serve como renderizador de fallback. O foco são HMIs industriais, painéis de monitoramento, telas de logs, relatórios e ferramentas de escritório em Linux doméstico: Linux e Android são obrigatórios, Windows é a primeira plataforma de produção e macOS/iOS são compromissos de longo prazo. A execução padrão usa JIT; NativeAOT é um objetivo de otimização.

Fonte: https://github.com/NewLifeX/NewLife.UI  
NuGet:

[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging)

NuGet: `NewLife.UI`

## Início rápido

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "Olá, NewLife.UI" });

var button = new Button { Content = "OK" };
button.Click += (s, e) => Console.WriteLine("clicado");
root.Children.Add(button);

// Sem janela: renderiza a árvore de elementos direto em PNG, sem precisar de janela
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

Tem como alvo `net8.0` e `net10.0`. Os pacotes de plataforma recebem o nome do sistema operacional, não do protocolo de janela.


## Pacotes

| Pacote | Função |
| --- | --- |
| `NewLife.UI` | Árvore de elementos, layout Measure/Arrange, estilos e temas, controles, roteamento de entrada, compositor |
| `NewLife.UI.Windows` | Janela do Windows, loop de mensagens, DPI Per-Monitor V2 e apresentação via GDI |
| `NewLife.UI.Linux` | Detecção do servidor de exibição (X11 e Wayland), janelas e apresentação X11/Wayland |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | Back-ends de plataforma macOS (Mac Catalyst), Android e iOS |
| `NewLife.UI.Desktop` | Metapacote: `NewLife.UI` mais o back-end de desktop atual |

## Recursos

O pacote principal traz a árvore de elementos com visibilidade e invalidação, layout Measure/Arrange em duas fases, seletores de estilo por tipo, classe e nome com vinculação de propriedades em cascata, teste de acerto e roteamento de entrada com propagação, um compositor guiado por tema que chama o rasterizador de imagem, sondagem de fontes e composição de texto, e um host sem janela que converte qualquer árvore de elementos em um quadro de imagem ou PNG.

<details>
<summary><b>Layout</b></summary>
| Recurso | O que oferece |
| --- | --- |
| Árvore de elementos | Relações pai/filho, visibilidade (visível, oculto, recolhido), coordenadas de janela |
| Layout em duas fases | Measure calcula o tamanho desejado, Arrange grava os limites finais com margens e preenchimento |
| Painel de pilha | Empilhamento horizontal e vertical com espaçamento |
| Grade | Divisão uniforme em linhas e colunas |
| Lista | Lista vertical com seleção por clique |
| Controle de conteúdo | Mostra um filho por vez para troca de página |

</details>

<details>
<summary><b>Estilos e temas</b></summary>
| Recurso | O que oferece |
| --- | --- |
| Seletores | Correspondência por tipo de elemento, classe de estilo ou nome do elemento |
| Cascata | Regras posteriores substituem as anteriores |
| Vinculação de propriedades | Converte textos, números, booleanos e enumerações para o tipo de destino com reflexão em cache |
| Temas | Paletas clara e escura com raio de canto e tamanho de fonte |

</details>

<details>
<summary><b>Controles</b></summary>
| Controle | Observações |
| --- | --- |
| Label | Texto com largura estimada caractere a caractere |
| Button | Soltar o botão esquerdo dispara `Click` |
| TextBox | Entrada de texto de uma linha, ainda sem cursor |
| ListBox | Itens com evento de mudança de seleção |
| Panel / Border / Spacer | Contêineres de layout e preenchedores |

</details>

<details>
<summary><b>Entrada</b></summary>
| Recurso | O que oferece |
| --- | --- |
| Teste de acerto | O elemento visível mais profundo; irmãos posteriores vencem |
| Propagação | Os manipuladores executam do elemento atingido subindo pela cadeia de pais até ser tratado |
| Eventos de ponteiro | Pressão, movimento, soltura e roda |
| Eventos de teclado | Pressão e soltura de teclas e entrada de texto |

</details>

<details>
<summary><b>Back-ends de plataforma</b></summary>
| Plataforma | Janela | Apresentação | Status |
| --- | --- | --- | --- |
| Windows | Loop de mensagens User32, DPI Per-Monitor V2 | GDI e Direct2D | Implementado |
| Linux | X11 via `dlopen` e Wayland nativo | XPutImage e wl_shm | Implementado |
| macOS | Mac Catalyst (UIKit) | CoreGraphics | Implementado; aparência real pendente |
| Android | JNI Activity e Surface | JNI/Surface | Implementado; verificado em emulador |
| iOS | UIKit | CoreGraphics | Implementado; toque real pendente |

</details>

## Direção das dependências

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` nunca referencia tipos de UI. Os pacotes de ponte de plataforma podem chamar bibliotecas nativas do sistema; pacotes de ponte externos opcionais podem referenciar bibliotecas de UI nativas de terceiros, enquanto o pacote principal e `NewLife.UI.Desktop` permanecem livres dessas dependências.

## Mapa do ecossistema

NewLife é um ecossistema em camadas de projetos de código aberto com versionamento independente. Este mapa é compartilhado por todos os repositórios NewLife.

| Projeto | O que faz | Downloads |
| --- | --- | --- |
| **Base** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Dados e mensagens | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Web e distribuído | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | IA e visão | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Industrial e IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Telemetria veicular | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Componentes de domínio | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Ferramentas e produtos** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Logs, configuração, cache, rede, serialização, agendamento e rastreamento APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Middleware de dados: tabelas únicas na escala de dezenas de bilhões, particionamento automático, separação de leitura e escrita e mais de 10 bancos de dados. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Biblioteca de rede de alto desempenho: 1,77 M pps / 14,5 Gbps em uma única máquina (TCP 1 KB, 10-2026) e 4 M de conexões TCP persistentes. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Framework de comunicação por protocolo e RPC para aplicações cliente/servidor e dispositivos IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Instala aplicações .NET como daemons do sistema operacional: serviços do Windows e systemd do Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Modelos de projeto `dotnet new` para projetos de console, web, API, serviço, dados e IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Cliente Redis com latência de microssegundos, milhões de operações por segundo e filas de mensagens integradas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Cliente RocketMQ totalmente gerenciado para Apache RocketMQ e o serviço de filas de mensagens do Alibaba Cloud.** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Cliente e servidor MQTT, incluindo conectividade com o Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Banco de dados híbrido em C#: embarcado ou em rede, relacional, séries temporais, fila de mensagens e KV em um só. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Driver MySql e camada auxiliar construídos sobre a pilha de dados NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Driver ADO.NET TDengine totalmente gerenciado com transportes REST, WebSocket e RPC nativo, sem dependência nativa. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **Driver ADO.NET Presto/Trino em C# puro, sem dependências de terceiros e com integração ao ORM XCode.** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Framework para montar rapidamente plataformas administrativas: permissões, SSO, servidor OAuth e scaffolding CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Exemplo de front-end desacoplado para o Cube: back-end WebAPI com Swagger e clientes React, Vue e Blazor. | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Plataforma de serviços distribuídos: gerenciamento de nós, APM, central de configuração, registro e central de publicação. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Plataforma de tarefas distribuídas e agendamento de dados em tempo real com particionamento, novas tentativas e backfill. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Cliente unificado para 46 provedores de LLM mais o ChatAI, um aplicativo web de chat pronto para uso. | — |
| **Biblioteca de imagens totalmente gerenciada: modelo de pixels, contratos de codec, desenho e metadados sem dependências nativas.** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Framework de UI leve e totalmente gerenciado: árvore de elementos, layout, estilos, controles e back-ends de plataforma sobre o rasterizador de imagens. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Algoritmos de visão: OCR, códigos de barras, detecção de objetos e reconhecimento facial sobre o NewLife.Imaging. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Aprendizado de máquina tabular para .NET: transforme tabelas de bancos de dados e planilhas Excel em modelos de previsão e classificação prontos para implantar. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Biblioteca padrão de IoT que define contratos de protocolo e abstrações de dispositivos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Implementação Modbus TCP/RTU/ASCII sobre o NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Protocolo de CLP Siemens sobre o NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Protocolo de CLP Omron sobre o NewLife.IoT. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Protocolo de CLP Mitsubishi Melsec sobre o NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Driver de comunicação para CLP Schneider construído sobre Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Cliente OPC para acesso a dados industriais. | — |
| **Pilha do protocolo de automação predial BACnet.** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Protocolo LoRaWAN de baixo consumo e longa distância para conectividade IoT de longo alcance. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Plataforma IoT de código aberto e leve com gerenciamento de gateways e dispositivos. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Protocolo de posicionamento veicular JT/T 808: mais de 70 corpos de mensagem, versões 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Protocolo plataforma a plataforma JT/T 809 para órgãos de transporte.** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Vídeo embarcado JT/T 1078: análise RTP, remuxagem FLV/fMP4 e transmissão ao vivo. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Um único pacote para Excel, Word, PPT, PDF e mais de 15 formatos de documento. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Áudio multiplataforma: codecs, E/S de dispositivos, DSP, contêineres e streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Codecs de vídeo, formatos de contêiner, processamento de quadros e streaming. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Interface unificada sobre Baidu, AMap, Tencent e Tianditu com geocodificação e conversão de coordenadas. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Geolocalização IPv4 com banco de dados offline mapeado em memória e API online como alternativa. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Biblioteca para identificar feriados chineses e dias úteis ajustados, com dados anuais embutidos e suporte a festivais lunares, totalmente offline.** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Caixa de ferramentas para desenvolvedores: rede, porta serial, criptografia, expressões regulares, Modbus e MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Extensões para testes unitários: classes base de teste, testes orientados a dados e auxiliares de injeção de dependência. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Sistema auto-hospedado de gerenciamento de código-fonte Git. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Instala automaticamente o runtime .NET correspondente quando iniciado a partir de um host mais antigo. | — |

> Os selos mostram o pacote principal de cada projeto; pacotes de tema, extensão e satélites aparecem nas respectivas páginas do NuGet. Os mais de 30 pacotes não listados aqui (FTP, extensões do Office, drivers de protocolo e outros) estão disponíveis na [organização NewLifeX](https://github.com/NewLifeX) e em [newlifex.com](https://newlifex.com).

## Documentação

| Documento | Descrição |
| --- | --- |
| [Requisitos](Doc/需求文档.md) | Visão, níveis de plataforma e escopo dos módulos |
| [Lista de recursos](Doc/功能清单.md) | Status de implementação, testes e documentação |
| [Arquitetura](Doc/架构设计.md) | Responsabilidades das camadas, contratos centrais e decisões de design |
| [Análise competitiva](Doc/竞品分析.md) | Comparação com Avalonia, WPF, GTK, Qt e outros |
| [Tutorial de gráficos e UI](Doc/图形与UI教程.md) | Pipeline gráfico em dez etapas e divisão de pacotes |
| [Guia de uso](Doc/使用规范.md) | Escolha de pacotes, dependências, nomenclatura e threads |

## Contribuição

Issues e pull requests são bem-vindos. Execute as mesmas verificações da CI antes de enviar:

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## Licença do projeto

[MIT License](LICENSE)
