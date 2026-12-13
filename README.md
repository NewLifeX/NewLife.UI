# NewLife.UI

Minimal, fully managed, AOT-friendly UI framework for .NET: element tree, layout, styling, controls and input routing on top of the `NewLife.Imaging` rasterizer. Windows and Chinese domestic Linux desktops (UnionTech UOS, Kylin, deepin) first; macOS next; Android and iOS are long-term commitments.

## Packages

| Package | Role |
| --- | --- |
| `NewLife.UI` | Element tree, layout (Measure/Arrange), styles and templates, controls, input routing |
| `NewLife.UI.Windows` | Windows window, message loop, input collection and GDI presentation |
| `NewLife.UI.Linux` | Linux display-server detection with X11 first and Wayland next |
| `NewLife.UI.macOS` / `.Android` / `.iOS` | Platform back-ends (planned) |
| `NewLife.UI.Desktop` | Meta-package: `NewLife.UI` plus the current desktop back-end |

## Dependency direction

```text
NewLife.Imaging (pixel model, rasterizer, drawing primitives, text, composition)
        ▲
NewLife.UI (element tree, layout, styles, controls, events)
        ▲
NewLife.UI.{Windows,Linux,macOS,Android,iOS}
```

`NewLife.Imaging` never references UI types. Platform packages only call operating-system libraries: no third-party NuGet packages, no native binaries shipped in the package.

## Documentation

- [Requirements](Doc/需求文档.md)
- [Architecture](Doc/架构设计.md)
- [Feature List](Doc/功能清单.md)
- [Competitive Analysis](Doc/竞品分析.md)
- [Graphics & UI Tutorial](Doc/图形与UI教程.md)
- [Usage Guide](Doc/使用规范.md)

## License

MIT
