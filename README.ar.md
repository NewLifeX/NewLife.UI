# NewLife.UI - إطار عمل واجهة مستخدم خفيف مُدار بالكامل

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
🌐 [English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [Español](README.es.md) | [Deutsch](README.de.md) | [日本語](README.ja.md) | [Français](README.fr.md) | [Português](README.pt.md) | [Русский](README.ru.md) | [한국어](README.ko.md)
<!-- lang:end -->

> English | 简体中文 | 繁體中文 | Español | Deutsch | 日本語 | Français | Português | Русский | 한국어 | **[العربية](README.ar.md)**

إطار واجهة مستخدم خفيف ومُدار بالكامل لـ .NET: شجرة عناصر، وتخطيط على مرحلتين، وأنماط، وعناصر تحكم شائعة، وتوجيه للإدخال. لا تحتوي الحزمة الرئيسية على شيفرة أصلية؛ يمكن لحزم جسر المنصات استدعاء مكتبات النظام الأصلية، ويُستخدم المُرسِم النقطي المُدار في [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) كمُرسِم احتياطي. يستهدف واجهات HMI الصناعية ولوحات المراقبة وشاشات السجلات والتقارير وأدوات المكتب لنظام Linux المحلي: Linux وAndroid إلزاميان، وWindows أول منصة إنتاج، وmacOS/iOS التزامات طويلة الأجل. التنفيذ الافتراضي يستخدم JIT؛ وNativeAOT هدف تحسين.

المصدر: https://github.com/NewLifeX/NewLife.UI  
NuGet:

[NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging)

NuGet: `NewLife.UI`

## بدء سريع

```bash
dotnet add package NewLife.UI.Desktop
```

```csharp
using NewLife.UI.Controls;
using NewLife.UI.Layout;

var root = new StackPanel { Spacing = 8, Padding = new UiThickness(16) };
root.Children.Add(new Label { Text = "مرحبًا، NewLife.UI" });

var button = new Button { Content = "موافق" };
button.Click += (s, e) => Console.WriteLine("تم النقر");
root.Children.Add(button);

// بلا نافذة: ارسم شجرة العناصر مباشرةً إلى PNG دون الحاجة إلى نافذة
var png = NewLife.UI.Drawing.UiRenderer.RenderToPng(root, 480, 320);
File.WriteAllBytes("ui.png", png);
```

يستهدف `net8.0` و`net10.0`. تُسمّى حزم المنصات تبعًا لنظام التشغيل لا وفق بروتوكول النوافذ.


## الحزم

| الحزمة | الدور |
| --- | --- |
| `NewLife.UI` | شجرة العناصر، وتخطيط Measure/Arrange، والأنماط والسمات، وعناصر التحكم، وتوجيه الإدخال، والمُركِّب |
| `NewLife.UI.Windows` | نافذة Windows، وحلقة الرسائل، ودقة DPI لكل شاشة بالإصدار الثاني، والعرض عبر GDI |
| `NewLife.UI.Linux` | اكتشاف خادم العرض (X11 وWayland)، ونوافذ وعرض X11/Wayland |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | خلفيات منصات macOS (Mac Catalyst) وAndroid وiOS |
| `NewLife.UI.Desktop` | حزمة وصفية: `NewLife.UI` مع خلفية سطح المكتب الحالية |

## الميزات

تتضمن الحزمة الرئيسية شجرة العناصر مع إمكانية الإظهار والإبطال، وتخطيط Measure/Arrange على مرحلتين، ومحددات أنماط حسب النوع والصنف والاسم مع ربط خصائص متتالٍ، واختبار الإصابة وتوجيه إدخال تصاعدي، ومُركِّبًا مدفوعًا بالسمات يستدعي مُرسم الصور النقطي، والتنقيب عن الخطوط وتنسيق النصوص، ومضيفًا بلا نافذة يحوّل أي شجرة عناصر إلى إطار صورة أو ملف PNG.

<details>
<summary><b>التخطيط</b></summary>
| القدرة | ما تقدمه |
| --- | --- |
| شجرة العناصر | علاقات الأب/التابع، والإظهار (ظاهر، مخفي، مطوي)، وإحداثيات النافذة |
| تخطيط على مرحلتين | يحسب Measure الحجم المطلوب، ويكتب Arrange الحدود النهائية مع الهوامش والحشو |
| لوحة تكديس | تكديس أفقي وعمودي مع تباعد |
| شبكة | تقسيم متساوٍ للصفوف والأعمدة |
| قائمة | قائمة رأسية مع التحديد بالنقر |
| حاوية المحتوى | تعرض تابعًا واحدًا في كل مرة لتبديل الصفحات |

</details>

<details>
<summary><b>الأنماط والسمات</b></summary>
| القدرة | ما تقدمه |
| --- | --- |
| المحددات | المطابقة حسب نوع العنصر أو صنف النمط أو اسم العنصر |
| التتالي | تتجاوز القواعد اللاحقة القواعد السابقة |
| ربط الخصائص | تحويل السلاسل والأرقام والقيم المنطقية والتعدادات إلى النوع الهدف مع تخزين الانعكاس مؤقتًا |
| السمات | لوحات ألوان فاتحة وداكنة مع انحناء الزوايا وحجم الخط |

</details>

<details>
<summary><b>عناصر التحكم</b></summary>
| العنصر | ملاحظات |
| --- | --- |
| Label | نص يُقدَّر عرضه لكل حرف |
| Button | إفلات الزر الأيسر يُطلق `Click` |
| TextBox | إدخال نص من سطر واحد، دون مؤشر بعد |
| ListBox | عناصر مع حدث تغيّر التحديد |
| Panel / Border / Spacer | حاويات تخطيط وعناصر حشو |

</details>

<details>
<summary><b>الإدخال</b></summary>
| القدرة | ما تقدمها |
| --- | --- |
| اختبار الإصابة | أعمق عنصر ظاهر؛ تفوز العناصر الشقيقة اللاحقة |
| التصاعد | تُنفَّذ المعالجات من العنصر المصاب صعودًا في سلسلة الآباء حتى تتم المعالجة |
| أحداث المؤشر | الضغط والحركة والإفلات والعجلة |
| أحداث لوحة المفاتيح | ضغط المفتاح وإفلاته وإدخال النص |

</details>

<details>
<summary><b>الخلفيات الخاصة بالمنصات</b></summary>
| المنصة | النافذة | العرض | الحالة |
| --- | --- | --- | --- |
| Windows | حلقة رسائل User32، ودقة DPI لكل شاشة بالإصدار الثاني | GDI وDirect2D | منفذ |
| Linux | X11 عبر `dlopen` وWayland الأصلي | XPutImage وwl_shm | منفذ |
| macOS | Mac Catalyst (UIKit) | CoreGraphics | منفذ؛ المظهر على الجهاز قيد المراجعة |
| Android | JNI Activity وSurface | JNI/Surface | منفذ؛ تم التحقق على المحاكي |
| iOS | UIKit | CoreGraphics | منفذ؛ اللمس على الجهاز قيد المراجعة |

</details>

## اتجاه التبعيات

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

لا يشير `NewLife.Imaging` أبدًا إلى أنواع واجهة المستخدم. يمكن لحزم جسر المنصات استدعاء مكتبات النظام الأصلية، ويمكن لحزم الجسر الخارجية الاختيارية الرجوع إلى مكتبات واجهة المستخدم الأصلية التابعة لجهات خارجية، بينما تظل الحزمة الرئيسية و`NewLife.UI.Desktop` خاليين من هذه التبعيات.

## خريطة المنظومة

NewLife منظومة متعددة الطبقات من مشاريع مفتوحة المصدر تُصدَر بإصدارات مستقلة. هذه الخريطة مشتركة بين جميع مستودعات NewLife.

| المشروع | الوظيفة | التنزيلات |
| --- | --- | --- |
| **الأساسيات** | | |
| [NewLife.Core](https://github.com/NewLifeX/X) | البيانات والرسائل | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Core?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Core) |
| [NewLife.XCode](https://github.com/NewLifeX/NewLife.XCode) | الويب والأنظمة الموزعة | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCode?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCode) |
| [NewLife.Net](https://github.com/NewLifeX/NewLife.Net) | الذكاء الاصطناعي والرؤية | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Net?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Net) |
| [NewLife.Remoting](https://github.com/NewLifeX/NewLife.Remoting) | الصناعة وإنترنت الأشياء | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Remoting?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Remoting) |
| [NewLife.Agent](https://github.com/NewLifeX/NewLife.Agent) | تليماتية المركبات | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Agent?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Agent) |
| [NewLife.Templates](https://github.com/NewLifeX/NewLife.Zero) | مكونات المجال | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Templates?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Templates) |
| **الأدوات والمنتجات** | | |
| [NewLife.Redis](https://github.com/NewLifeX/NewLife.Redis) | التسجيل والإعداد والتخزين المؤقت والشبكات والتسلسل والجدولة وتتبع APM. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Redis?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Redis) |
| [NewLife.RocketMQ](https://github.com/NewLifeX/NewLife.RocketMQ) | برمجية وسيطة للبيانات: جداول مفردة بمقياس عشرات المليارات، والتجزئة التلقائية، وفصل القراءة والكتابة، وأكثر من 10 قواعد بيانات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.RocketMQ?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.RocketMQ) |
| [NewLife.MQTT](https://github.com/NewLifeX/NewLife.MQTT) | مكتبة شبكات عالية الأداء: 1.77 مليون حزمة/ثانية و14.5 جيجابت/ثانية على جهاز واحد (TCP بحجم 1 كيلوبايت، 2026-10)، و4 ملايين اتصال TCP طويل الأمد. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MQTT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MQTT) |
| [NewLife.NovaDb](https://github.com/NewLifeX/NewLife.NovaDb) | إطار اتصال بالبروتوكولات واستدعاء إجراءات عن بُعد لتطبيقات العميل/الخادم وأجهزة إنترنت الأشياء. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.NovaDb?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.NovaDb) |
| [NewLife.MySql](https://github.com/NewLifeX/NewLife.MySql) | يثبّت تطبيقات .NET كخدمات خلفية في نظام التشغيل: خدمات Windows وsystemd في Linux. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.MySql?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.MySql) |
| [NewLife.TDengine](https://github.com/NewLifeX/NewLife.TDengine) | قوالب مشاريع `dotnet new` لمشاريع الطرفية والويب وواجهات API والخدمات والبيانات وإنترنت الأشياء. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.TDengine?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.TDengine) |
| [NewLife.Presto](https://github.com/NewLifeX/NewLife.Presto) | عميل Redis بزمن استجابة بالميكروثانية وملايين العمليات في الثانية وقوائم رسائل مدمجة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Presto?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Presto) |
| **عميل RocketMQ مُدار بالكامل لـ Apache RocketMQ وخدمة قوائم الرسائل في Alibaba Cloud.** | | |
| [NewLife.Cube](https://github.com/NewLifeX/NewLife.Cube) | عميل وخادم MQTT، بما في ذلك الاتصال بـ Alibaba Cloud IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube) |
| [NewLife.Cube.React](https://github.com/NewLifeX/NewLife.Cube.React) | قاعدة بيانات هجينة بلغة C#: مضمّنة أو شبكية، وعلائقية، وسلاسل زمنية، وقائمة رسائل، وKV في آنٍ واحد. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Cube.React?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Cube.React) |
| [Stardust](https://github.com/NewLifeX/Stardust) | مشغّل MySql وطبقة مساعدة مبنية على حزمة بيانات NewLife. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Stardust?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Stardust) |
| [AntJob](https://github.com/NewLifeX/AntJob) | مشغّل TDengine ADO.NET مُدار بالكامل مع وسائل نقل REST وWebSocket وRPC أصلي، دون تبعية أصلية. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AntJob?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AntJob) |
| **مشغّل Presto/Trino ADO.NET بلغة C# خالصة دون تبعيات خارجية ومتكامل مع ORM XCode.** | | |
| [NewLife.AI](https://github.com/NewLifeX/NewLife.AI) | إطار لبناء منصات الإدارة بسرعة: الصلاحيات، وSSO، وخادم OAuth، وهيكل CRUD. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.AI?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.AI) |
| [NewLife.Imaging](https://github.com/NewLifeX/NewLife.Imaging) | نموذج واجهة أمامية مفصولة لـ Cube: خلفية WebAPI مع Swagger وعملاء React وVue وBlazor. | — |
| [NewLife.UI](https://github.com/NewLifeX/NewLife.UI) | منصة خدمات موزعة: إدارة العقد، وAPM، ومركز الإعداد، والسجل، ومركز الإصدارات. | — |
| [NewLife.Vision](https://github.com/NewLifeX/NewLife.Vision) | منصة للمهام الموزعة وجدولة البيانات في الزمن الحقيقي مع التجزئة وإعادة المحاولة والتعبئة اللاحقة. | — |
| [NewLife.ML](https://github.com/NewLifeX/NewLife.ML) | عميل موحّد لـ 46 مزود LLM بالإضافة إلى ChatAI، تطبيق محادثة ويب جاهز للاستخدام. | — |
| **مكتبة صور مُدارة بالكامل: نموذج البكسل، وعقود الترميز، والرسم، والبيانات الوصفية دون أي تبعيات أصلية.** | | |
| [NewLife.IoT](https://github.com/NewLifeX/NewLife.IoT) | إطار واجهة مستخدم خفيف مُدار بالكامل: شجرة العناصر، والتخطيط، والأنماط، وعناصر التحكم، وخلفيات المنصات فوق مُرسم الصور النقطي. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IoT?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IoT) |
| [NewLife.Modbus](https://github.com/NewLifeX/NewLife.Modbus) | خوارزميات رؤية: OCR والباركود والكشف عن الأجسام والتعرّف على الوجوه فوق NewLife.Imaging. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Modbus?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Modbus) |
| [NewLife.Siemens](https://github.com/NewLifeX/NewLife.Siemens) | تعلّم آلي جدولي لـ .NET: حوّل جداول قواعد البيانات وأوراق Excel إلى نماذج تنبؤ وتصنيف جاهزة للنشر. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Siemens?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Siemens) |
| [NewLife.Omron](https://github.com/NewLifeX/NewLife.Omron) | مكتبة معيارية لإنترنت الأشياء تعرّف عقود البروتوكولات وتجريدات الأجهزة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Omron?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Omron) |
| [NewLife.Melsec](https://github.com/NewLifeX/NewLife.Melsec) | تطبيق Modbus TCP/RTU/ASCII فوق NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Melsec?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Melsec) |
| [NewLife.Schneider](https://github.com/NewLifeX/NewLife.Schneider) | بروتوكول متحكمات Siemens المنطقية فوق NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Schneider?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Schneider) |
| [NewLife.OPC](https://github.com/NewLifeX/NewLife.OPC) | بروتوكول متحكمات Omron المنطقية فوق NewLife.IoT. | — |
| [NewLife.BACnet](https://github.com/NewLifeX/NewLife.BACnet) | بروتوكول متحكمات Mitsubishi Melsec المنطقية فوق NewLife.IoT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.BACnet?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.BACnet) |
| [NewLife.LoRa](https://github.com/NewLifeX/NewLife.LoRa) | مشغّل اتصال بمتحكمات Schneider المنطقية مبني على Modbus TCP. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.LoRa?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.LoRa) |
| [ZeroIoT](https://github.com/NewLifeX/ZeroIoT) | عميل OPC للوصول إلى البيانات الصناعية. | — |
| **مكدس بروتوكول BACnet لأتمتة المباني.** | | |
| [NewLife.JT808](https://github.com/NewLifeX/NewLife.JT808) | بروتوكول LoRaWAN منخفض الطاقة وواسع النطاق للاتصال البعيد في إنترنت الأشياء. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT808?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT808) |
| [NewLife.JT809](https://github.com/NewLifeX/NewLife.JT809) | منصة إنترنت أشياء مفتوحة المصدر وخفيفة مع إدارة البوابات والأجهزة. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT809?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT809) |
| [NewLife.JT1078](https://github.com/NewLifeX/NewLife.JT1078) | بروتوكول تحديد موقع المركبات JT/T 808: أكثر من 70 جسم رسالة، إصدارات 2011 و2013 و2019. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.JT1078?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.JT1078) |
| **بروتوكول JT/T 809 بين المنصات لهيئات النقل.** | | |
| [NewLife.Office](https://github.com/NewLifeX/NewLife.Office) | فيديو مركبة JT/T 1078: تحليل RTP وإعادة تغليف FLV/fMP4 والبث المباشر. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Office?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Office) |
| [NewLife.Audio](https://github.com/NewLifeX/NewLife.Audio) | حزمة واحدة لـ Excel وWord وPPT وPDF وأكثر من 15 صيغة مستند. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Audio?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Audio) |
| [NewLife.Video](https://github.com/NewLifeX/NewLife.Video) | صوت متعدد المنصات: الترميزات، وإدخال/إخراج الأجهزة، ومعالجة الإشارات الرقمية، والحاويات، والبث. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Video?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Video) |
| [NewLife.Map](https://github.com/NewLifeX/NewLife.Map) | ترميزات الفيديو وصيغ الحاويات ومعالجة الإطارات والبث. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Map?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Map) |
| [NewLife.IP](https://github.com/NewLifeX/NewLife.IP) | واجهة موحّدة فوق Baidu وAMap وTencent وTianditu مع الترميز الجغرافي وتحويل الإحداثيات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.IP?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.IP) |
| [NewLife.Holiday](https://github.com/NewLifeX/NewLife.Holiday) | تحديد المواقع الجغرافية لعناوين IPv4 بقاعدة بيانات دون اتصال معيّنة في الذاكرة وواجهة برمجية عبر الإنترنت كبديل. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.Holiday?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.Holiday) |
| **مكتبة لتحديد الأعياد الصينية وأيام العمل المعدّلة مع بيانات سنوية مدمجة ودعم الأعياد القمرية، تعمل دون اتصال بالكامل.** | | |
| [CrazyCoder](https://github.com/NewLifeX/XCoder) | صندوق أدوات للمطورين: الشبكات، والمنفذ التسلسلي، والتشفير، والتعبيرات النمطية، وModbus، وMQTT. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.XCoder?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.XCoder) |
| [NewLife.UnitTest](https://github.com/NewLifeX/NewLife.UnitTest) | إضافات اختبار الوحدة: أصناف اختبار أساسية، واختبارات مدفوعة بالبيانات، ومساعدات حقن التبعيات. | [![NuGet](https://img.shields.io/nuget/dt/NewLife.UnitTest?style=flat-square&logo=nuget&label=downloads)](https://www.nuget.org/packages/NewLife.UnitTest) |
| [GitCandy](https://github.com/NewLifeX/GitCandy) | نظام إدارة شيفرة مصدرية Git مستضاف ذاتيًا. | — |
| [LuckyClover](https://github.com/NewLifeX/LuckyClover) | يثبّت تلقائيًا بيئة تشغيل .NET المطابقة عند التشغيل من مضيف أقدم. | — |

> تُظهر الشارات الحزمة الأساسية لكل مشروع؛ وتُدرج حزم السمات والتمديدات والحزم المساندة في صفحاتها على NuGet. أما الحزم التي تزيد على 30 حزمة وغير المدرجة هنا (FTP وامتدادات Office وبرامج تشغيل البروتوكولات وغيرها) فهي متاحة في [مؤسسة NewLifeX](https://github.com/NewLifeX) وعلى [newlifex.com](https://newlifex.com).

## التوثيق

| المستند | الوصف |
| --- | --- |
| [المتطلبات](Doc/需求文档.md) | الرؤية ومستويات المنصات ونطاق الوحدات |
| [قائمة الميزات](Doc/功能清单.md) | حالة التنفيذ والاختبار والتوثيق |
| [التصميم المعماري](Doc/架构设计.md) | مسؤوليات الطبقات والعقود الأساسية وقرارات التصميم |
| [تحليل المنافسين](Doc/竞品分析.md) | المقارنة مع Avalonia وWPF وGTK وQt وغيرها |
| [دورة الرسوميات وواجهة المستخدم](Doc/图形与UI教程.md) | خط معالجة الرسوميات ذو المراحل العشر وتقسيم الحزم |
| [دليل الاستخدام](Doc/使用规范.md) | اختيار الحزم والتبعيات والتسمية والخيوط |

## المساهمة

نرحّب بالمشكلات وطلبات السحب. يُرجى تشغيل الفحوصات نفسها التي يجرها التكامل المستمر قبل الإرسال:

```bash
dotnet build NewLife.UI.slnx -c Release
dotnet test XUnitTest/XUnitTest.csproj -c Release
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0
dotnet run --project Samples/UiDemo/UiDemo.csproj -c Release -f net10.0 -- --once --png Bin/ui-demo.png
pwsh -File Tools/Scripts/check-readmes.ps1
```

## شروط الرخصة

[MIT License](LICENSE)
