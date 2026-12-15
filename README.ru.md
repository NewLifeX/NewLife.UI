# NewLife.UI — лёгкий управляемый UI-фреймворк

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [한국어](README.ko.md) | [العربية](README.ar.md)
<!-- lang:end -->

> English | 简体中文 | 繁體中文 | Español | Deutsch | 日本語 | Français | Português | **[Русский](README.ru.md)** | 한국어 | العربية

Лёгкий, полностью управляемый UI-фреймворк для .NET: дерево элементов, двухфазная компоновка, стили, часто используемые элементы управления и маршрутизация ввода. Основной пакет не содержит нативного кода; пакеты мостов платформ могут вызывать системные нативные библиотеки, а управляемый растеризатор [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) используется как резервный рендерер. Ориентирован на промышленные HMI, панели мониторинга, экраны журналов, отчёты и офисные инструменты для отечественного Linux: Linux и Android обязательны, Windows — первая производственная платформа, macOS/iOS — долгосрочные цели. По умолчанию используется JIT; NativeAOT является целью оптимизации.

Исходный код: https://github.com/NewLifeX/NewLife.UI  
NuGet:

[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging)

NuGet: `NewLife.UI`

## Быстрый старт

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "Привет, NewLife.UI" });

var button = new Button { Content = "ОК" };
button.Click += (s, e) => Console.WriteLine("нажато");
root.Children.Add(button);

// Без окна: рендерим дерево элементов сразу в PNG, окно не нужно
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

Целевые платформы — `net8.0` и `net10.0`. Пакеты платформ названы по операционной системе, а не по оконному протоколу.


## Пакеты

| Пакет | Назначение |
| --- | --- |
| `NewLife.UI` | Дерево элементов, компоновка Measure/Arrange, стили и темы, элементы управления, маршрутизация ввода, композитор |
| `NewLife.UI.Windows` | Окно Windows, цикл сообщений, DPI Per-Monitor V2 и вывод через GDI |
| `NewLife.UI.Linux` | Определение дисплейного сервера (X11 и Wayland), окна и вывод X11/Wayland |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | Платформенные бэкенды macOS (Mac Catalyst), Android и iOS |
| `NewLife.UI.Desktop` | Метапакет: `NewLife.UI` плюс текущий десктопный бэкенд |

## Возможности

Основной пакет содержит дерево элементов с видимостью и инвалидацией, двухфазную компоновку Measure/Arrange, селекторы стилей по типу, классу и имени с каскадной привязкой свойств, проверку попадания и всплывающую маршрутизацию ввода, композитор на основе темы, вызывающий растеризатор изображений, поиск шрифтов и вёрстку текста, а также хост без окна, превращающий любое дерево элементов в кадр изображения или PNG.

<details>
<summary><b>Компоновка</b></summary>
| Возможность | Что даёт |
| --- | --- |
| Дерево элементов | Отношения родитель/потомок, видимость (видим, скрыт, свёрнут), оконные координаты |
| Двухфазная компоновка | Measure вычисляет желаемый размер, Arrange записывает итоговые границы с учётом отступов |
| Стековая панель | Горизонтальное и вертикальное размещение с интервалом |
| Сетка | Равномерное деление на строки и столбцы |
| Список | Вертикальный список с выбором по клику |
| Контейнер содержимого | Показывает один дочерний элемент за раз для переключения страниц |

</details>

<details>
<summary><b>Стили и темы</b></summary>
| Возможность | Что даёт |
| --- | --- |
| Селекторы | Совпадение по типу элемента, классу стиля или имени элемента |
| Каскад | Более поздние правила перекрывают более ранние |
| Привязка свойств | Преобразование строк, чисел, логических значений и перечислений в целевой тип с кэшированием рефлексии |
| Темы | Светлая и тёмная палитры с радиусом скругления и размером шрифта |

</details>

<details>
<summary><b>Элементы управления</b></summary>
| Элемент | Примечания |
| --- | --- |
| Label | Текст с шириной, оцениваемой посимвольно |
| Button | Отпускание левой кнопки мыши вызывает `Click` |
| TextBox | Однострочный ввод текста, курсора пока нет |
| ListBox | Элементы с событием изменения выбора |
| Panel / Border / Spacer | Контейнеры компоновки и заполнители |

</details>

<details>
<summary><b>Ввод</b></summary>
| Возможность | Что даёт |
| --- | --- |
| Проверка попадания | Самый глубокий видимый элемент; более поздние соседи выигрывают |
| Всплытие | Обработчики выполняются от элемента попадания вверх по цепочке родителей до обработки |
| События указателя | Нажатие, перемещение, отпускание и колесо |
| События клавиатуры | Нажатие и отпускание клавиш, ввод текста |

</details>

<details>
<summary><b>Платформенные бэкенды</b></summary>
| Платформа | Окно | Вывод | Состояние |
| --- | --- | --- | --- |
| Windows | Цикл сообщений User32, DPI Per-Monitor V2 | GDI и Direct2D | Реализовано |
| Linux | X11 через `dlopen` и нативный Wayland | XPutImage и wl_shm | Реализовано |
| macOS | Mac Catalyst (UIKit) | CoreGraphics | Реализовано; вид на устройстве не проверен |
| Android | JNI Activity и Surface | JNI/Surface | Реализовано; проверено на эмуляторе |
| iOS | UIKit | CoreGraphics | Реализовано; касания на устройстве не проверены |

</details>

## Направление зависимостей

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` никогда не ссылается на типы UI. Пакеты мостов платформ могут вызывать системные нативные библиотеки; необязательные внешние пакеты мостов могут ссылаться на сторонние нативные UI-библиотеки, но основной пакет и `NewLife.UI.Desktop` от них не зависят.

## Карта экосистемы

NewLife — это многоуровневая экосистема независимо версионируемых проектов с открытым исходным кодом. Эта карта общая для всех репозиториев NewLife.

| Проект | Назначение | Загрузки |
| --- | --- | --- |
| **Основа** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | Данные и обмен сообщениями | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | Web и распределённые системы | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | ИИ и компьютерное зрение | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | Промышленность и IoT | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | Телематика транспорта | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | Прикладные компоненты | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **Инструменты и продукты** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | Логирование, конфигурация, кеширование, сети, сериализация, планирование и трассировка APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | Промежуточное ПО для данных: одиночные таблицы масштабом в десятки миллиардов строк, автоматическое шардирование, разделение чтения и записи, более 10 СУБД. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | Высокопроизводительная сетевая библиотека: 1,77 млн pps / 14,5 Гбит/с на одной машине (TCP 1 КБ, 10-2026), 4 млн долгоживущих TCP-соединений. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | Протокольная связь и RPC-фреймворк для клиент-серверных приложений и IoT-устройств. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | Устанавливает .NET-приложения как системные демоны: службы Windows и systemd в Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | Шаблоны проектов `dotnet new` для консольных, веб-, API-, сервисных, data- и IoT-проектов. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | Клиент Redis с микросекундной задержкой, миллионами операций в секунду и встроенными очередями сообщений. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **Полностью управляемый клиент RocketMQ для Apache RocketMQ и службы очередей сообщений Alibaba Cloud.** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | Клиент и сервер MQTT, включая подключение к Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | Гибридная база данных на C#: встраиваемая или сетевая, реляционная, временные ряды, очередь сообщений и KV в одном. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | Драйвер MySql и вспомогательный слой на стеке данных NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | Полностью управляемый драйвер TDengine ADO.NET с транспортами REST, WebSocket и нативным RPC, без нативных зависимостей. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **Драйвер Presto/Trino ADO.NET на чистом C# без сторонних зависимостей с интеграцией ORM XCode.** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | Фреймворк для быстрого создания административных платформ: права доступа, SSO, OAuth-сервер и каркас CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | Пример разделённого фронтенда для Cube: бэкенд WebAPI со Swagger и клиенты на React, Vue и Blazor. | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | Платформа распределённых сервисов: управление узлами, APM, центр конфигурации, реестр и центр публикации. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | Платформа распределённых задач и планирования данных в реальном времени с шардированием, повторными попытками и донаполнением. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | Единый клиент для 46 провайдеров LLM плюс ChatAI — готовое веб-приложение для чата. | — |
| **Полностью управляемая библиотека изображений: модель пикселей, контракты кодеков, рисование и метаданные без нативных зависимостей.** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | Лёгкий полностью управляемый UI-фреймворк: дерево элементов, компоновка, стили, элементы управления и платформенные бэкенды поверх растеризатора изображений. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | Алгоритмы компьютерного зрения: OCR, штрихкоды, обнаружение объектов и распознавание лиц на базе NewLife.Imaging. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | Табличное машинное обучение для .NET: превращайте таблицы баз данных и листы Excel в готовые к развёртыванию модели прогнозирования и классификации. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | Стандартная библиотека IoT, определяющая контракты протоколов и абстракции устройств. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | Реализация Modbus TCP/RTU/ASCII на базе NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | Протокол ПЛК Siemens на базе NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | Протокол ПЛК Omron на базе NewLife.IoT. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | Протокол ПЛК Mitsubishi Melsec на базе NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | Драйвер связи с ПЛК Schneider на основе Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | Клиент OPC для доступа к промышленным данным. | — |
| **Стек протокола автоматизации зданий BACnet.** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | Протокол LoRaWAN с низким энергопотреблением для дальних IoT-соединений. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | Лёгкая открытая IoT-платформа с управлением шлюзами и устройствами. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | Протокол позиционирования транспорта JT/T 808: более 70 типов сообщений, версии 2011/2013/2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **Межплатформенный протокол JT/T 809 для транспортных ведомств.** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | Бортовое видео JT/T 1078: разбор RTP, ремуксинг FLV/fMP4 и потоковая трансляция. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | Один пакет для Excel, Word, PPT, PDF и более 15 форматов документов. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | Кроссплатформенное аудио: кодеки, ввод-вывод устройств, DSP, контейнеры и потоковая передача. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | Видеокодеки, контейнерные форматы, обработка кадров и потоковая передача. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | Единый интерфейс к Baidu, AMap, Tencent и Tianditu с геокодированием и преобразованием координат. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | Геолокация IPv4 с офлайн-базой, отображённой в память, и онлайн-API в качестве резерва. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **Библиотека определения китайских праздников и переносов рабочих дней со встроенными годовыми данными и поддержкой лунных праздников, полностью офлайн.** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | Набор инструментов разработчика: сеть, последовательный порт, криптография, регулярные выражения, Modbus и MQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | Расширения для модульных тестов: базовые классы, тесты на основе данных и помощники внедрения зависимостей. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | Самостоятельно размещаемая система управления исходным кодом Git. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | Автоматически устанавливает подходящую среду выполнения .NET при запуске из более старой среды. | — |

> Значки показывают основной пакет каждого проекта; пакеты тем, расширений и сопутствующие пакеты перечислены на их страницах NuGet. Более 30 пакетов, не перечисленных здесь (FTP, расширения Office, драйверы протоколов и другие), доступны в [организации NewLifeX](https://github.com/NewLifeX) и на [newlifex.com](https://newlifex.com).

## Документация

| Документ | Описание |
| --- | --- |
| [Требования](Doc/需求文档.md) | Видение, уровни платформ и границы модулей |
| [Список функций](Doc/功能清单.md) | Состояние реализации, тестов и документации |
| [Архитектура](Doc/架构设计.md) | Ответственность слоёв, ключевые контракты и проектные решения |
| [Анализ конкурентов](Doc/竞品分析.md) | Сравнение с Avalonia, WPF, GTK, Qt и другими |
| [Учебник по графике и UI](Doc/图形与UI教程.md) | Десятиэтапный графический конвейер и разделение на пакеты |
| [Руководство по использованию](Doc/使用规范.md) | Выбор пакетов, зависимости, именование и потоки |

## Участие в разработке

Мы рады issues и pull request. Перед отправкой выполните те же проверки, что и в CI:

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## Условия лицензии

[MIT License](LICENSE)
