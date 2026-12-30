#requires -Version 5.1
<#
    SaveEditor — minimal, safe Pillars of Eternity save inspector/editor for
    Windows (PowerShell 5.1 + .NET, no Java/Python needed).

    What it does (binary format knowledge from open-source projects):
      - Reads saveinfo.xml metadata.
      - Reads MobileObjects.save (SharpSerializer binary): GameState.Difficulty
        and every CharacterStats (Level, Experience).
      - Creates a NEW edited .savegame (never overwrites the source):
          * Difficulty -> Normal (1) in both GameState and saveinfo.xml
          * Experience -> XP needed for the level cap (66,000 for level 12,
            base game) for every character below the cap, so the game offers
            the level-ups on load. Level is left untouched; the player picks
            abilities/talents/skills in-game.
          * UserSaveName + RealTimestamp updated so the new save is easy to find.

    Format references / prior art (GPL-3.0 open source):
      - Eternity Keeper  https://github.com/phanto17/eternity-keeper
      - Eternity SSGE   https://github.com/groboclown/eternity-ssge
      - Universal Save Editor https://github.com/Lucasifium/universal-save-editor
    This module is an independent implementation and does not copy their code.
#>

Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem

if (-not ('PoeSave.Tool' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace PoeSave
{
    public class CharState
    {
        public string Name;
        public int Level;
        public int Experience;
        public int LevelOffset;
        public int XpOffset;
        public override string ToString() { return Name + " L" + Level + " XP " + Experience; }
    }

    public class SaveState
    {
        public int DifficultyValue = -1;
        public string DifficultyName = "Unknown";
        public int DifficultyOffset = -1;
        public bool AchievementsEnabled = true;
        public bool CheatsEnabled = false;
        public int AchievementsOffset = -1;
        public List<CharState> Characters = new List<CharState>();
    }

    public static class Tool
    {
        static byte[] Ascii(string s) { return Encoding.ASCII.GetBytes(s); }

        static byte[] Cat(params byte[][] parts)
        {
            int len = 0;
            foreach (byte[] p in parts) len += p.Length;
            byte[] r = new byte[len];
            int o = 0;
            foreach (byte[] p in parts) { Buffer.BlockCopy(p, 0, r, o, p.Length); o += p.Length; }
            return r;
        }

        static int Find(byte[] b, byte[] pat, int start, int end)
        {
            int last = Math.Min(end, b.Length) - pat.Length;
            for (int i = Math.Max(0, start); i <= last; i++)
            {
                if (b[i] != pat[0]) continue;
                bool ok = true;
                for (int j = 1; j < pat.Length; j++) { if (b[i + j] != pat[j]) { ok = false; break; } }
                if (ok) return i;
            }
            return -1;
        }

        static List<int> FindAll(byte[] b, byte[] pat, int start)
        {
            List<int> hits = new List<int>();
            int pos = start;
            while (true)
            {
                int i = Find(b, pat, pos, b.Length);
                if (i < 0) break;
                hits.Add(i);
                pos = i + 1;
            }
            return hits;
        }

        static string DifficultyName(int v)
        {
            switch (v)
            {
                case 0: return "Easy";
                case 1: return "Normal";
                case 2: return "Hard";
                case 3: return "PathOfTheDamned";
                case 4: return "StoryTime";
                default: return "Unknown(" + v + ")";
            }
        }

        public static int ExperienceForLevel(int level) { return 500 * level * (level - 1); }

        public static SaveState Parse(byte[] b)
        {
            SaveState s = new SaveState();

            byte[] diffPat = Cat(new byte[] { 0x0A }, Ascii("Difficulty"), new byte[] { 0x06, 0x01, 0x11, 0x01, 0x05, 0x01 });
            int dp = Find(b, diffPat, 0, b.Length);
            if (dp >= 0 && dp + 21 <= b.Length)
            {
                s.DifficultyOffset = dp + 17;
                s.DifficultyValue = BitConverter.ToInt32(b, dp + 17);
                s.DifficultyName = DifficultyName(s.DifficultyValue);
            }

            // AchievementTracker.m_disableAchievements (bool) and GameState.CheatsEnabled (bool)
            byte[] achPat = Cat(new byte[] { 0x15 }, Ascii("m_disableAchievements"), new byte[] { 0x06, 0x01, 0x11, 0x01, 0x15, 0x01 });
            int ap = Find(b, achPat, 0, b.Length);
            if (ap >= 0 && ap + 28 < b.Length)
            {
                s.AchievementsOffset = ap + 28;
                s.AchievementsEnabled = (b[ap + 28] == 0);
            }
            byte[] cheatPat = Cat(new byte[] { 0x0D }, Ascii("CheatsEnabled"), new byte[] { 0x06, 0x01, 0x11, 0x01, 0x07, 0x01 });
            int cp = Find(b, cheatPat, 0, b.Length);
            if (cp >= 0 && cp + 20 < b.Length) s.CheatsEnabled = (b[cp + 20] != 0);

            byte[] ovPat = Cat(new byte[] { 0x0C }, Ascii("OverrideName"));
            byte[] lvlPrefix = Cat(new byte[] { 0x05 }, Ascii("Level"), new byte[] { 0x06, 0x01, 0x11, 0x01 });
            byte[] xpPrefix = Cat(new byte[] { 0x0A }, Ascii("Experience"), new byte[] { 0x06, 0x01, 0x11, 0x01 });

            foreach (int pos in FindAll(b, ovPat, 0))
            {
                int nameLenPos = pos + 1 + 12 + 6;
                if (nameLenPos >= b.Length) continue;
                int nl = b[nameLenPos];
                if (nl < 0 || nl > 64 || nameLenPos + 1 + nl > b.Length) continue;
                string name = Encoding.UTF8.GetString(b, nameLenPos + 1, nl);
                if (name.Length == 0) continue; // templates / animal companions have no OverrideName

                int lvlPos = Find(b, lvlPrefix, pos, pos + 30000);
                int xpPos = Find(b, xpPrefix, pos, pos + 30000);
                if (lvlPos < 0 || xpPos < 0) continue;
                if (lvlPos + 16 > b.Length || xpPos + 21 > b.Length) continue;
                byte lt = b[lvlPos + 10]; byte lk = b[lvlPos + 11];
                byte xt = b[xpPos + 15]; byte xk = b[xpPos + 16];
                if ((lt != 0x0B && lt != 0x15) || lk != 0x01) continue;
                if ((xt != 0x0B && xt != 0x15) || xk != 0x01) continue;
                int lvl = BitConverter.ToInt32(b, lvlPos + 12);
                int xp = BitConverter.ToInt32(b, xpPos + 17);
                if (xp < 1000 || xp > 2000000 || lvl < 2 || lvl > 30) continue;

                CharState c = new CharState();
                c.Name = name; c.Level = lvl; c.Experience = xp;
                c.LevelOffset = lvlPos + 12; c.XpOffset = xpPos + 17;
                s.Characters.Add(c);
            }
            return s;
        }

        public static bool SetDifficulty(byte[] b, int value)
        {
            SaveState s = Parse(b);
            if (s.DifficultyOffset < 0) return false;
            BitConverter.GetBytes(value).CopyTo(b, s.DifficultyOffset);
            return true;
        }

        public static bool EnableAchievements(byte[] b)
        {
            SaveState s = Parse(b);
            if (s.AchievementsOffset < 0) return false;
            b[s.AchievementsOffset] = 0;
            return true;
        }

        public static int SetExperienceToLevel(byte[] b, int maxLevel)
        {
            int xp = ExperienceForLevel(maxLevel);
            SaveState s = Parse(b);
            int count = 0;
            foreach (CharState c in s.Characters)
            {
                if (c.Level < maxLevel && c.Experience < xp)
                {
                    BitConverter.GetBytes(xp).CopyTo(b, c.XpOffset);
                    count++;
                }
            }
            return count;
        }
    }
}
'@
}

function Get-PoeSaveFolder {
    <# Default Pillars of Eternity save folder on Windows. #>
    param([string]$Path)
    if ($Path) { return $Path }
    Join-Path ([Environment]::GetFolderPath('UserProfile')) 'Saved Games\Pillars of Eternity'
}

function Read-PoeZipEntryBytes {
    param([System.IO.Compression.ZipArchive]$Zip, [string]$Name)
    $entry = $Zip.GetEntry($Name)
    if (-not $entry) { return $null }
    $ms = New-Object System.IO.MemoryStream
    $s = $entry.Open()
    try { $s.CopyTo($ms) } finally { $s.Close() }
    return $ms.ToArray()
}

function Get-PoeSaveInfo {
    <# Parses saveinfo.xml from a .savegame. #>
    param([Parameter(Mandatory)][string]$Path)
    $full = (Resolve-Path $Path).Path
    $zip = [System.IO.Compression.ZipFile]::OpenRead($full)
    try {
        $bytes = Read-PoeZipEntryBytes -Zip $zip -Name 'saveinfo.xml'
    } finally { $zip.Dispose() }
    if (-not $bytes) { throw "saveinfo.xml not found in $full" }
    $raw = [System.Text.Encoding]::UTF8.GetString($bytes).TrimStart([char]0xFEFF)
    [xml]$x = $raw
    $p = @{}
    foreach ($s in $x.Complex.Properties.Simple) { $p[$s.name] = $s.value }
    [pscustomobject]@{
        Path             = $full
        FileName         = Split-Path -Leaf $full
        PlayerName       = $p['PlayerName']
        SceneTitle       = $p['SceneTitle']
        MapName          = $p['MapName']
        Chapter          = if ($p['Chapter']) { [int]$p['Chapter'] } else { 0 }
        Difficulty       = $p['Difficulty']
        PlaytimeHours    = if ($p['PlaytimeSeconds']) { [math]::Round(([double]$p['PlaytimeSeconds']) / 3600, 1) } else { 0 }
        RealtimeHours    = if ($p['RealtimePlayDurationSeconds']) { [math]::Round(([double]$p['RealtimePlayDurationSeconds']) / 3600, 1) } else { 0 }
        RealTimestamp    = $p['RealTimestamp']
        GameComplete     = $p['GameComplete']
        ActivePackages   = $p['ActivePackages']
        UserSaveName     = $p['UserSaveName']
        SaveVersion      = $p['SaveVersion']
        SessionID        = $p['SessionID']
    }
}

function Get-PoeSaveState {
    <# Reads GameState.Difficulty and all CharacterStats (Level, Experience) from MobileObjects.save. #>
    param([Parameter(Mandatory)][string]$Path)
    $full = (Resolve-Path $Path).Path
    $zip = [System.IO.Compression.ZipFile]::OpenRead($full)
    try {
        $bytes = Read-PoeZipEntryBytes -Zip $zip -Name 'MobileObjects.save'
    } finally { $zip.Dispose() }
    if (-not $bytes) { throw "MobileObjects.save not found in $full" }
    $st = [PoeSave.Tool]::Parse($bytes)
    [pscustomobject]@{
        Path                = $full
        Difficulty          = $st.DifficultyName
        DifficultyValue     = $st.DifficultyValue
        AchievementsEnabled = $st.AchievementsEnabled
        CheatsEnabled       = $st.CheatsEnabled
        Characters          = @($st.Characters | ForEach-Object {
            [pscustomobject]@{ Name = $_.Name; Level = $_.Level; Experience = $_.Experience }
        } | Sort-Object Experience -Descending)
    }
}

function Get-PoeSaves {
    <# Lists all .savegame files in the save folder with metadata and party state. #>
    param([string]$Folder)
    $dir = Get-PoeSaveFolder -Path $Folder
    if (-not (Test-Path $dir)) { return @() }
    $files = Get-ChildItem -Path $dir -Filter '*.savegame' -File | Sort-Object LastWriteTime -Descending
    foreach ($f in $files) {
        try {
            $info = Get-PoeSaveInfo -Path $f.FullName
            $state = Get-PoeSaveState -Path $f.FullName
            [pscustomobject]@{
                FileName      = $f.Name
                Modified      = $f.LastWriteTime
                Scene         = $info.SceneTitle
                Chapter       = $info.Chapter
                Difficulty    = $state.Difficulty
                SaveName      = $info.UserSaveName
                RealTimestamp = $info.RealTimestamp
                PlaytimeHours = $info.PlaytimeHours
                MinLevel      = ($state.Characters | Measure-Object Level -Minimum).Minimum
                MaxLevel      = ($state.Characters | Measure-Object Level -Maximum).Maximum
                Characters    = $state.Characters.Count
                ActivePackages = $info.ActivePackages
            }
        } catch {
            Write-Warning "Could not read $($f.Name): $($_.Exception.Message)"
        }
    }
}

function Backup-PoeSaves {
    <# Copies the whole save folder to a sibling backup folder. Never overwrites an existing backup. #>
    param([string]$Folder, [string]$BackupRoot)
    $dir = Get-PoeSaveFolder -Path $Folder
    if (-not (Test-Path $dir)) { throw "Save folder not found: $dir" }
    $stamp = Get-Date -Format 'yyyy-MM-dd-HHmmss'
    if (-not $BackupRoot) { $BackupRoot = Join-Path (Split-Path -Parent $dir) ("Pillars of Eternity backup " + $stamp) }
    if (Test-Path $BackupRoot) { throw "Backup destination already exists: $BackupRoot" }
    New-Item -ItemType Directory -Force -Path $BackupRoot | Out-Null
    Get-ChildItem -Path $dir -Force | ForEach-Object {
        Copy-Item -Path $_.FullName -Destination (Join-Path $BackupRoot $_.Name) -Recurse -Force
    }
    return (Resolve-Path $BackupRoot).Path
}

function New-PoeEditedSave {
    <#
    .SYNOPSIS
        Creates a NEW .savegame next to the source: difficulty Normal, every
        character's Experience raised to the level-cap threshold (66,000 for
        base-game level 12) so the game offers level-ups on load. The source
        save is never modified.
    #>
    param(
        [Parameter(Mandatory)][string]$Source,
        [string]$OutFolder,
        [ValidateSet('Normal', 'Easy', 'Hard')][string]$Difficulty = 'Normal',
        [ValidateSet(12, 14, 16)][int]$MaxLevel = 12,
        [string]$Name = 'MaxLevel Normal'
    )
    $src = (Resolve-Path $Source).Path
    if (-not $OutFolder) { $OutFolder = Split-Path -Parent $src }
    if (-not (Test-Path $OutFolder)) { New-Item -ItemType Directory -Force -Path $OutFolder | Out-Null }
    $outDir = (Resolve-Path $OutFolder).Path

    $zipIn = [System.IO.Compression.ZipFile]::OpenRead($src)
    try {
        $mo = Read-PoeZipEntryBytes -Zip $zipIn -Name 'MobileObjects.save'
        $siBytes = Read-PoeZipEntryBytes -Zip $zipIn -Name 'saveinfo.xml'
        $entryNames = @($zipIn.Entries | ForEach-Object { $_.FullName })
    } finally { $zipIn.Dispose() }
    if (-not $mo) { throw 'MobileObjects.save not found in source save.' }
    if (-not $siBytes) { throw 'saveinfo.xml not found in source save.' }

    # --- patch MobileObjects.save ---
    $patched = [byte[]]$mo.Clone()
    $state = [PoeSave.Tool]::Parse($patched)
    if ($state.Characters.Count -eq 0) { throw 'No CharacterStats found in save; refusing to edit.' }

    $diffValue = switch ($Difficulty) { 'Easy' { 0 } 'Normal' { 1 } 'Hard' { 2 } }
    if (-not [PoeSave.Tool]::SetDifficulty($patched, $diffValue)) { throw 'Could not locate GameState.Difficulty in save.' }
    $changed = [PoeSave.Tool]::SetExperienceToLevel($patched, $MaxLevel)
    $xpTarget = [PoeSave.Tool]::ExperienceForLevel($MaxLevel)
    # Keep achievements unlockable: clear AchievementTracker.m_disableAchievements (never touch CheatsEnabled).
    [void][PoeSave.Tool]::EnableAchievements($patched)

    # --- patch saveinfo.xml ---
    $xmlText = [System.Text.Encoding]::UTF8.GetString($siBytes).TrimStart([char]0xFEFF)
    $xmlText = [regex]::Replace($xmlText, '(<Simple\s+name="Difficulty"[^>]*?value=")[^"]*(")', ('${1}' + $Difficulty + '${2}'))
    $xmlText = [regex]::Replace($xmlText, '(<Simple\s+name="UserSaveName"[^>]*?value=")[^"]*(")', ('${1}' + $Name + '${2}'))
    $stamp = (Get-Date).ToString('MM/dd/yyyy HH:mm:ss', [System.Globalization.CultureInfo]::InvariantCulture)
    $xmlText = [regex]::Replace($xmlText, '(<Simple\s+name="RealTimestamp"[^>]*?value=")[^"]*(")', ('${1}' + $stamp + '${2}'))
    $newSi = [System.Text.Encoding]::UTF8.GetBytes($xmlText)

    # --- destination file name: <sessionID> <newGameID> <Scene>.savegame ---
    $base = [System.IO.Path]::GetFileNameWithoutExtension($src)
    $parts = $base -split ' '
    if ($parts.Count -ge 3 -and $parts[1] -match '^\d+$') {
        $session = $parts[0]
        $newId = [long]$parts[1] + 1
        $scene = ($parts[2..($parts.Count - 1)] -join ' ')
        do {
            $destName = "$session $newId $scene.savegame"
            $dest = Join-Path $outDir $destName
            $newId++
        } while (Test-Path $dest)
    } else {
        $dest = Join-Path $outDir ($base + '.edited.savegame')
    }
    if (Test-Path $dest) { throw "Destination already exists: $dest" }

    # --- write new zip (same entry order, patched entries replaced) ---
    $zipIn = [System.IO.Compression.ZipFile]::OpenRead($src)
    $zipOut = [System.IO.Compression.ZipFile]::Open($dest, [System.IO.Compression.ZipArchiveMode]::Create)
    try {
        foreach ($entryName in $entryNames) {
            $e = $zipIn.GetEntry($entryName)
            $ne = $zipOut.CreateEntry($entryName, [System.IO.Compression.CompressionLevel]::Optimal)
            $os = $ne.Open()
            try {
                if ($entryName -eq 'MobileObjects.save') {
                    $os.Write($patched, 0, $patched.Length)
                } elseif ($entryName -eq 'saveinfo.xml') {
                    $os.Write($newSi, 0, $newSi.Length)
                } else {
                    $is = $e.Open()
                    try { $is.CopyTo($os) } finally { $is.Close() }
                }
            } finally { $os.Close() }
        }
    } finally {
        $zipOut.Dispose()
        $zipIn.Dispose()
    }

    # --- verify ---
    $newInfo = Get-PoeSaveInfo -Path $dest
    $newState = Get-PoeSaveState -Path $dest
    [pscustomobject]@{
        Path             = $dest
        Source           = $src
        Difficulty       = $newState.Difficulty
        SaveInfoDiff     = $newInfo.Difficulty
        SaveName         = $newInfo.UserSaveName
        MaxLevel         = $MaxLevel
        TargetXP         = $xpTarget
        CharactersEdited = $changed
        AchievementsEnabled = $newState.AchievementsEnabled
        CheatsEnabled    = $newState.CheatsEnabled
        Characters       = $newState.Characters
    }
}

Export-ModuleMember -Function *-Poe*
