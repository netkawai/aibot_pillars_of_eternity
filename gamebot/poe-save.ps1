#requires -Version 5.1
<#
.SYNOPSIS
    Pillars of Eternity save inspector/editor CLI.

.EXAMPLES
    .\poe-save.ps1 list
    .\poe-save.ps1 inspect
    .\poe-save.ps1 inspect "C:\Users\me\Saved Games\Pillars of Eternity\<save>.savegame"
    .\poe-save.ps1 backup
    .\poe-save.ps1 edit -MaxLevel 12 -Difficulty Normal -Name "MaxLevel Normal"
#>
param(
    [Parameter(Position = 0)][string]$Command = 'help',
    [Parameter(Position = 1)][string]$Path,
    [ValidateSet(12, 14, 16)][int]$MaxLevel = 12,
    [ValidateSet('Normal', 'Easy', 'Hard')][string]$Difficulty = 'Normal',
    [string]$Name = 'MaxLevel Normal',
    [string]$OutFolder,
    [switch]$Yes
)

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'SaveEditor.psm1') -Force

function Get-LatestSave {
    $dir = Get-PoeSaveFolder
    $f = Get-ChildItem -Path $dir -Filter '*.savegame' -File | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if (-not $f) { throw "No .savegame found in $dir" }
    $f.FullName
}

function Show-Usage {
    @'
Poe Save Editor CLI (Pillars of Eternity, Windows)

  poe-save.ps1 list                          list saves with metadata + party levels
  poe-save.ps1 inspect [save]                show difficulty + every character (level, XP)
  poe-save.ps1 backup                        copy the save folder to a sibling backup folder
  poe-save.ps1 edit [save] [-MaxLevel 12|14|16] [-Difficulty Normal|Easy|Hard]
                     [-Name "MaxLevel Normal"] [-OutFolder <dir>]
                                             create a NEW edited save (source untouched):
                                             difficulty -> Normal, all characters' XP -> cap
                                             (66,000 for level 12) so the game offers level-ups

  Default save = most recently modified .savegame in %USERPROFILE%\Saved Games\Pillars of Eternity
'@
}

switch ($Command.ToLowerInvariant()) {
    'help' { Show-Usage }
    'list' {
        Get-PoeSaves | Format-Table FileName, Scene, Chapter, Difficulty, MinLevel, MaxLevel, Characters, PlaytimeHours, RealTimestamp, ActivePackages -AutoSize | Out-String -Width 260 | Write-Host
    }
    'inspect' {
        $p = if ($Path) { $Path } else { Get-LatestSave }
        $info = Get-PoeSaveInfo -Path $p
        $state = Get-PoeSaveState -Path $p
        Write-Host "Save      : $($info.FileName)"
        Write-Host "Player    : $($info.PlayerName)   Scene: $($info.SceneTitle) (ch. $($info.Chapter))   Packages: $($info.ActivePackages)"
        Write-Host "Difficulty: $($state.Difficulty) (saveinfo: $($info.Difficulty))   Playtime: $($info.PlaytimeHours) h   Timestamp: $($info.RealTimestamp)"
        Write-Host "Save name : $($info.UserSaveName)"
        Write-Host "Achievements enabled: $($state.AchievementsEnabled)   CheatsEnabled: $($state.CheatsEnabled)"
        Write-Host ''
        $state.Characters | Format-Table Name, Level, Experience -AutoSize | Out-String | Write-Host
    }
    'backup' {
        $dest = Backup-PoeSaves
        Write-Host "Backup created: $dest"
    }
    'edit' {
        $p = if ($Path) { $Path } else { Get-LatestSave }
        if (-not $Yes) {
            Write-Host "Source    : $p"
            Write-Host "Changes   : Difficulty -> $Difficulty, characters below level $MaxLevel -> XP $([PoeSave.Tool]::ExperienceForLevel($MaxLevel))"
            Write-Host "Writes    : a NEW .savegame file (source is never modified)"
        }
        $r = New-PoeEditedSave -Source $p -OutFolder $OutFolder -Difficulty $Difficulty -MaxLevel $MaxLevel -Name $Name
        Write-Host ''
        Write-Host "Created   : $($r.Path)"
        Write-Host "Difficulty: $($r.Difficulty) (saveinfo: $($r.SaveInfoDiff))   Save name: $($r.SaveName)"
        Write-Host "Edited    : $($r.CharactersEdited) character(s) -> XP $($r.TargetXP) (level $($r.MaxLevel))"
        Write-Host "Achievements enabled: $($r.AchievementsEnabled)   CheatsEnabled: $($r.CheatsEnabled)"
        Write-Host ''
        $r.Characters | Format-Table Name, Level, Experience -AutoSize | Out-String | Write-Host
    }
    default { Show-Usage }
}
