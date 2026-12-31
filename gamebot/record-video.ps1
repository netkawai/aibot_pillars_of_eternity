#requires -Version 5.1
<#
.SYNOPSIS
    Start/stop screen recording of the Pillars of Eternity window with ffmpeg.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\record-video.ps1 -Action Start -Name "next-boss"
    # ... play the battle ...
    powershell -ExecutionPolicy Bypass -File .\record-video.ps1 -Action Stop

    The recording is written to ..\recordings\<timestamp>-<name>.mp4 (not committed).
#>
param(
    [ValidateSet('Start', 'Stop', 'Worker')]
    [string]$Action = 'Start',
    [string]$Name = 'battle',
    [int]$Fps = 15,
    [string]$Title = 'Pillars of Eternity',
    [string]$AudioDevice = 'Stereo Mix (Realtek(R) Audio)',
    [string]$OutputDir,
    [string]$Output,
    [string]$StopFlag,
    [string]$Log
)

$ErrorActionPreference = 'Stop'

function Get-FfmpegPath {
    $cmd = Get-Command ffmpeg.exe -ErrorAction SilentlyContinue
    if ($cmd) { return $cmd.Source }
    $known = 'C:\Users\kawai\AppData\Local\Microsoft\WinGet\Packages\Gyan.FFmpeg_Microsoft.Winget.Source_8wekyb3d8bbwe\ffmpeg-9.1-full_build\bin\ffmpeg.exe'
    if (Test-Path $known) { return $known }
    throw 'ffmpeg.exe not found (install with: winget install --id Gyan.FFmpeg --exact)'
}

if (-not $OutputDir) {
    $OutputDir = Join-Path (Split-Path -Parent $PSScriptRoot) 'recordings'
}

if ($Action -eq 'Worker') {
    $ff = Get-FfmpegPath
    $psi = New-Object System.Diagnostics.ProcessStartInfo
    $psi.FileName = $ff
    $audioArgs = ''
    if ($AudioDevice) {
        $audioArgs = (' -f dshow -i "audio={0}" -af "loudnorm=I=-18:TP=-1.5:LRA=11" -c:a aac -profile:a aac_low -b:a 128k -ac 2 -ar 48000' -f $AudioDevice)
    }
    $psi.Arguments = ('-y -hide_banner -loglevel warning -filter_complex "ddagrab=output_idx=0:framerate={0},hwdownload,format=bgra,fps={0}"{1} -c:v h264_qsv -preset veryfast -global_quality 23 -profile:v main -pix_fmt nv12 -tag:v avc1 -fps_mode cfr -movflags +faststart "{2}"' -f $Fps, $audioArgs, $Output)
    $psi.UseShellExecute = $false
    $psi.CreateNoWindow = $true
    $psi.RedirectStandardInput = $true
    $psi.RedirectStandardError = $true
    $p = New-Object System.Diagnostics.Process
    $p.StartInfo = $psi
    [void]$p.Start()
    $errTask = $p.StandardError.ReadToEndAsync()
    while (-not $p.HasExited) {
        if (Test-Path -LiteralPath $StopFlag) { break }
        Start-Sleep -Milliseconds 150
    }
    if (-not $p.HasExited) {
        try { $p.StandardInput.WriteLine('q'); $p.StandardInput.Flush() } catch { }
        if (-not $p.WaitForExit(15000)) { try { $p.Kill() } catch { } }
    }
    try {
        $err = $errTask.Result
        if ($Log -and $err) { Set-Content -LiteralPath $Log -Value $err -Encoding UTF8 }
    } catch { }
    exit 0
}

if ($Action -eq 'Start') {
    New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null
    $stopFlag = Join-Path $OutputDir 'stop.flag'
    if (Test-Path -LiteralPath $stopFlag) { Remove-Item -LiteralPath $stopFlag -Force }
    $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
    $out = Join-Path $OutputDir ("$stamp-$Name.mp4")
    $log = "$out.log"
    $workerArgs = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', "`"$PSCommandPath`"", '-Action', 'Worker', '-Output', "`"$out`"", '-StopFlag', "`"$stopFlag`"", '-Log', "`"$log`"", '-Fps', $Fps, '-Title', "`"$Title`"", '-AudioDevice', "`"$AudioDevice`"")
    $wp = Start-Process -FilePath 'powershell.exe' -ArgumentList $workerArgs -WindowStyle Hidden -PassThru
    $meta = [pscustomobject]@{
        WorkerPid = $wp.Id
        Output    = $out
        Log       = $log
        StopFlag  = $stopFlag
        Started   = (Get-Date).ToString('o')
    }
    $metaPath = Join-Path $OutputDir 'current-recording.json'
    $meta | ConvertTo-Json | Set-Content -LiteralPath $metaPath -Encoding UTF8
    Start-Sleep -Seconds 2
    if (Test-Path -LiteralPath $out) {
        Write-Host "Recording started: $out ($((Get-Item -LiteralPath $out).Length) bytes)"
    } else {
        Write-Host "Recording worker started (pid $($wp.Id)); output not created yet: $out"
    }
    return
}

if ($Action -eq 'Stop') {
    $metaPath = Join-Path $OutputDir 'current-recording.json'
    if (-not (Test-Path -LiteralPath $metaPath)) { throw "No active recording metadata: $metaPath" }
    $meta = Get-Content -LiteralPath $metaPath -Raw | ConvertFrom-Json
    Set-Content -LiteralPath $meta.StopFlag -Value 'stop' -Encoding ASCII
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt 30) {
        $alive = Get-Process -Id $meta.WorkerPid -ErrorAction SilentlyContinue
        if (-not $alive) { break }
        Start-Sleep -Milliseconds 300
    }
    Start-Sleep -Milliseconds 500
    if (Test-Path -LiteralPath $meta.Output) {
        Write-Host "Recording stopped: $($meta.Output) ($((Get-Item -LiteralPath $meta.Output).Length) bytes)"
    } else {
        Write-Host "Recording stopped, but output file was not found: $($meta.Output)"
    }
    if (Test-Path -LiteralPath $meta.Log) { Write-Host "ffmpeg log: $($meta.Log)" }
    Remove-Item -LiteralPath $metaPath -Force -ErrorAction SilentlyContinue
    Remove-Item -LiteralPath $meta.StopFlag -Force -ErrorAction SilentlyContinue
    return
}
