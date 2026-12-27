param(
    [string[]]$Runtimes = @("linux-x64", "win-x64")
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$ProjectPath = Join-Path $RepoRoot "src\WindowFactory.Desktop\WindowFactory.Desktop.csproj"
$DistRoot = Join-Path $RepoRoot "dist"

# Находим dotnet с установленным SDK 10
$Dotnet = "dotnet"
$sdks = & $Dotnet --list-sdks 2>$null
if (-not $sdks) {
    $userDotnet = Join-Path $env:USERPROFILE ".dotnet\dotnet.exe"
    if (Test-Path $userDotnet) {
        $Dotnet = $userDotnet
    } else {
        throw "Не найден .NET SDK 10."
    }
}

Write-Host "Using dotnet: $Dotnet" -ForegroundColor Cyan

$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

$portableAppSettings = @"
{
  "Database": {
    "Provider": "Sqlite"
  },
  "ConnectionStrings": {
    "Default": "Data Source=window_factory.db"
  }
}
"@

$readmeText = @"
Фабрика светопрозрачных конструкций (вариант 16) — портативная версия
=====================================================================

Работает из коробки без установки .NET SDK и без MySQL/MariaDB (используется
встроенная БД SQLite: файл window_factory.db создаётся автоматически при первом
запуске и наполняется демо-данными).

Запуск на Linux (РЕД ОС x64):
  1. Распакуйте архив: tar -xzf WindowFactory-linux-x64.tar.gz
  2. Запустите: ./WindowFactory-linux-x64/run.sh
     (или из папки: sh run.sh)
  3. Сброс БД к исходным демо-данным: ./WindowFactory-linux-x64/reset-db.sh

Запуск на Windows (x64):
  1. Распакуйте архив и запустите WindowFactory.Desktop.exe
  2. Сброс БД к исходным демо-данным: reset-db.bat

Демо-учётные записи:
  - Главный технолог: technolog / Tech#2024 (также technolog2)
  - Менеджер:         manager   / Manager#2024 (также manager2..manager4)

Переключение на MySQL/MariaDB (при необходимости):
  В appsettings.json укажите "Provider": "MySql" и строку подключения MySQL.
"@

$runSh = @"
#!/usr/bin/env bash
set -e
DIR="`$(cd "`$(dirname "`$0")" && pwd)"
chmod +x "`$DIR/WindowFactory.Desktop" "`$DIR/reset-db.sh" 2>/dev/null || true
cd "`$DIR"
exec "`$DIR/WindowFactory.Desktop" "`$@"
"@ -replace "`r`n", "`n"

$resetSh = @"
#!/usr/bin/env bash
set -e
DIR="`$(cd "`$(dirname "`$0")" && pwd)"
rm -f "`$DIR/window_factory.db" "`$DIR/window_factory.db-wal" "`$DIR/window_factory.db-shm"
echo "База данных сброшена. При следующем запуске приложения демо-данные восстановятся автоматически."
"@ -replace "`r`n", "`n"

$resetBat = @"
@echo off
chcp 65001 >nul
del /f /q "%~dp0window_factory.db" "%~dp0window_factory.db-wal" "%~dp0window_factory.db-shm" 2>nul
echo База данных сброшена. При следующем запуске приложения демо-данные восстановятся автоматически.
pause
"@

New-Item -ItemType Directory -Force -Path $DistRoot | Out-Null

foreach ($rid in $Runtimes) {
    $outName = "WindowFactory-$rid"
    $outDir = Join-Path $DistRoot $outName
    if (Test-Path $outDir) {
        Remove-Item -Recurse -Force $outDir
    }

    Write-Host "`n=== Publishing $rid ===" -ForegroundColor Green
    & $Dotnet publish $ProjectPath `
        -c Release `
        -r $rid `
        --self-contained true `
        -p:DebugType=None `
        -p:DebugSymbols=false `
        -o $outDir

    if ($LASTEXITCODE -ne 0) {
        throw "dotnet publish failed for $rid"
    }

    # Удаляем возможные старые файлы БД
    Get-ChildItem -Path $outDir -Filter "window_factory.db*" -ErrorAction SilentlyContinue | Remove-Item -Force

    # Портативный appsettings.json (SQLite) и памятка
    [System.IO.File]::WriteAllText((Join-Path $outDir "appsettings.json"), $portableAppSettings, $utf8NoBom)
    [System.IO.File]::WriteAllText((Join-Path $outDir "README_PORTABLE.txt"), ($readmeText -replace "`r`n", "`n"), $utf8NoBom)

    if ($rid -like "linux-*") {
        [System.IO.File]::WriteAllText((Join-Path $outDir "run.sh"), $runSh, $utf8NoBom)
        [System.IO.File]::WriteAllText((Join-Path $outDir "reset-db.sh"), $resetSh, $utf8NoBom)

        $archivePath = Join-Path $DistRoot "$outName.tar.gz"
        if (Test-Path $archivePath) { Remove-Item -Force $archivePath }

        $python = (Get-Command python -ErrorAction SilentlyContinue).Source
        if (-not $python) { $python = (Get-Command python3 -ErrorAction SilentlyContinue).Source }

        if ($python) {
            Write-Host "Packing $archivePath with POSIX +x permissions via Python..." -ForegroundColor Cyan
            $pyScript = @'
import os, sys, tarfile
src_dir, out_tar, root_name = sys.argv[1], sys.argv[2], sys.argv[3]
exec_names = {'WindowFactory.Desktop', 'run.sh', 'reset-db.sh'}
with tarfile.open(out_tar, 'w:gz') as tf:
    for dirpath, dirnames, filenames in os.walk(src_dir):
        dirnames.sort()
        filenames.sort()
        rel_dir = os.path.relpath(dirpath, src_dir)
        arc_dir = root_name if rel_dir == '.' else os.path.join(root_name, rel_dir).replace('\\', '/')
        di = tarfile.TarInfo(arc_dir)
        di.type = tarfile.DIRTYPE
        di.mode = 0o755
        tf.addfile(di)
        for fn in filenames:
            full = os.path.join(dirpath, fn)
            arc = arc_dir + '/' + fn
            ti = tf.gettarinfo(full, arcname=arc)
            ti.mode = 0o755 if (rel_dir == '.' and fn in exec_names) else 0o644
            with open(full, 'rb') as f:
                tf.addfile(ti, f)
'@
            & $python -c $pyScript $outDir $archivePath $outName
            if ($LASTEXITCODE -ne 0) { throw "Failed to pack tar.gz via Python" }
        } else {
            Write-Host "Packing $archivePath via tar..." -ForegroundColor Cyan
            & tar -czf $archivePath -C $DistRoot $outName
        }
    }
    elseif ($rid -like "win-*") {
        [System.IO.File]::WriteAllText((Join-Path $outDir "reset-db.bat"), $resetBat, $utf8NoBom)

        $zipPath = Join-Path $DistRoot "$outName.zip"
        if (Test-Path $zipPath) { Remove-Item -Force $zipPath }
        Write-Host "Packing $zipPath..." -ForegroundColor Cyan
        Compress-Archive -Path $outDir -DestinationPath $zipPath -CompressionLevel Optimal
    }
}

Write-Host "`nDone! Artifacts in ${DistRoot}:" -ForegroundColor Green
Get-ChildItem $DistRoot | Select-Object Name, Length | Format-Table -AutoSize
