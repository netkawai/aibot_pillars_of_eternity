#requires -Version 5.1
<#
.SYNOPSIS
    Builds PoEBotBridge.dll and installs it into the Pillars of Eternity BepInEx plugins folder.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\build.ps1
#>
param(
    [string]$GameDir = 'C:\Users\kawai\AppData\Local\Programs\Steam\steamapps\common\Pillars of Eternity',
    [switch]$NoInstall
)

$ErrorActionPreference = 'Stop'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw "csc.exe not found at $csc" }
$managed = Join-Path $GameDir 'PillarsOfEternity_Data\Managed'
$bepCore = Join-Path $GameDir 'BepInEx\core'
if (-not (Test-Path (Join-Path $bepCore 'BepInEx.dll'))) { throw "BepInEx is not installed in $GameDir (missing BepInEx\core\BepInEx.dll)" }

$src = Join-Path $PSScriptRoot 'PoEBotBridge.cs'
$outDir = Join-Path $PSScriptRoot 'bin'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$dll = Join-Path $outDir 'PoEBotBridge.dll'

$refs = @(
    (Join-Path $bepCore 'BepInEx.dll'),
    (Join-Path $bepCore '0Harmony.dll'),
    (Join-Path $managed 'UnityEngine.CoreModule.dll'),
    (Join-Path $managed 'UnityEngine.dll'),
    (Join-Path $managed 'Assembly-CSharp.dll')
)
$args = @('/nologo', '/target:library', '/optimize+', '/debug-', "/out:$dll")
foreach ($r in $refs) { $args += "/r:$r" }
$args += $src

& $csc @args
if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE" }
Write-Host "Built: $dll ($((Get-Item $dll).Length) bytes)"

if (-not $NoInstall) {
    $pluginDir = Join-Path $GameDir 'BepInEx\plugins\PoEBotBridge'
    New-Item -ItemType Directory -Force -Path $pluginDir | Out-Null
    Copy-Item -Path $dll -Destination (Join-Path $pluginDir 'PoEBotBridge.dll') -Force
    Write-Host "Installed: $(Join-Path $pluginDir 'PoEBotBridge.dll')"
}
