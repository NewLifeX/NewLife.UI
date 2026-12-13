# README 生态版图同步与校验
#
# 单一事实源：各语言生态版图放在 Tools/Ecosystem/ecosystem.{lang}.md。
# README 中只用 <!-- ecosystem:include:<file> --> 占位，生成与校验时把内容内联展开，
# 保证"同一版图在所有 NewLife 仓库逐字一致"可被 CI 强制。
#
# 用法：
#   pwsh -File Tools/Scripts/sync-ecosystem.ps1            # 用版图文件内容替换各 README 的占位
#   pwsh -File Tools/Scripts/sync-ecosystem.ps1 -Check     # 只校验，不一致退出码 1（CI 使用）
param(
    [Switch]$Check,
    [String]$Root = (Split-Path -Parent (Split-Path -Parent $PSScriptRoot)),
    [String]$Config = "readme-languages.json",
    [String]$Folder = "Tools/Ecosystem"
)

$ErrorActionPreference = "Stop"

$configPath = Join-Path $Root $Config
if (!(Test-Path -LiteralPath $configPath)) { throw "未找到语言配置：$configPath" }

$languages = @((Get-Content -LiteralPath $configPath -Raw -Encoding UTF8 | ConvertFrom-Json).languages)
if ($languages.Count -eq 0) { throw "$Config 未配置任何语种" }

$utf8 = New-Object System.Text.UTF8Encoding($false)
$errors = 0
$changed = 0

foreach ($item in $languages) {
    $readme = Join-Path $Root $item.file
    if (!(Test-Path -LiteralPath $readme)) { continue }

    $text = [IO.File]::ReadAllText($readme)
    $pattern = '<!-- ecosystem:include:([^>]+?) -->'
    $match = [regex]::Match($text, $pattern)
    if (!$match.Success) { continue }

    $name = $match.Groups[1].Value.Trim()
    $source = Join-Path $Root (Join-Path $Folder $name)
    if (!(Test-Path -LiteralPath $source)) {
        Write-Host "✗ $($item.file)：占位指向的版图文件不存在 $Folder/$name" -ForegroundColor Red
        $errors++
        continue
    }

    $table = ([IO.File]::ReadAllText($source)).TrimEnd("`r", "`n")
    $expected = $text.Substring(0, $match.Index) + $table + $text.Substring($match.Index + $match.Length)

    if ($expected -ne $text) {
        $changed++
        if ($Check) {
            $errors++
            Write-Host "✗ $($item.file)：内联版图与 $Folder/$name 不一致" -ForegroundColor Red
        }
        else {
            [IO.File]::WriteAllText($readme, $expected, $utf8)
            Write-Host "✓ $($item.file) ← $Folder/$name"
        }
    }
}

if ($Check) {
    if ($errors -gt 0) {
        Write-Host "`n生态版图校验失败：$errors 项。请运行 pwsh -File Tools/Scripts/sync-ecosystem.ps1 后提交。" -ForegroundColor Red
        exit 1
    }
    Write-Host "生态版图一致" -ForegroundColor Green
}
elseif ($changed -eq 0) {
    Write-Host "生态版图已是最新"
}
