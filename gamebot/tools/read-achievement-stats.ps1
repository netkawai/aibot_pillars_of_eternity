param(
    [Parameter(Mandatory=$false)]
    [string]$SavePath,
    [switch]$LatestAutosave
)

# Reads tracked achievement stats out of a Pillars of Eternity .savegame archive.
# The game serializes AchievementTracker in MobileObjects.save; the field
# m_trackedAchievementStatCount is a 43-entry int array. This script locates the
# field and decodes the serialized ints so progress can be checked without
# restarting or loading a save.

Add-Type -AssemblyName System.IO.Compression.FileSystem

$saveDir = Join-Path ([Environment]::GetFolderPath('UserProfile')) 'Saved Games\Pillars of Eternity'
if (-not $SavePath) {
    if ($LatestAutosave) {
        $SavePath = Get-ChildItem $saveDir -Filter '*autosave_0.savegame' | Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName
    } else {
        $SavePath = Get-ChildItem $saveDir -Filter '*.savegame' | Sort-Object LastWriteTime -Descending | Select-Object -First 1 -ExpandProperty FullName
    }
}
if (-not $SavePath -or -not (Test-Path -LiteralPath $SavePath)) {
    throw "Save file not found: $SavePath"
}

$zip = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $SavePath).Path)
try {
    $levels = @($zip.Entries | Where-Object { $_.FullName -match 'AR_\d+.*\.lvl$' } | ForEach-Object { [IO.Path]::GetFileName($_.FullName) })
    $entry = $zip.Entries | Where-Object { $_.FullName -eq 'MobileObjects.save' }
    if (-not $entry) { throw "MobileObjects.save not found in $SavePath" }
    $ms = New-Object IO.MemoryStream
    $stream = $entry.Open()
    try { $stream.CopyTo($ms) } finally { $stream.Close() }
    $bytes = $ms.ToArray()
    $ms.Dispose()
} finally {
    $zip.Dispose()
}

$ascii = [Text.Encoding]::ASCII.GetString($bytes)
$idx = $ascii.IndexOf('m_trackedAchievementStatCount')
if ($idx -lt 0) { throw "m_trackedAchievementStatCount not found in MobileObjects.save" }

$hex = [BitConverter]::ToString($bytes, $idx, [Math]::Min(600, $bytes.Length - $idx))
$pattern = '06-01-11-01-01-01-([0-9A-F]{2})-([0-9A-F]{2})-([0-9A-F]{2})-([0-9A-F]{2})'
$values = @()
foreach ($m in [regex]::Matches($hex, $pattern)) {
    $b = @(
        [Convert]::ToByte($m.Groups[1].Value, 16),
        [Convert]::ToByte($m.Groups[2].Value, 16),
        [Convert]::ToByte($m.Groups[3].Value, 16),
        [Convert]::ToByte($m.Groups[4].Value, 16)
    )
    $values += [BitConverter]::ToInt32($b, 0)
    if ($values.Count -eq 43) { break }
}

if ($values.Count -lt 43) {
    throw "Expected 43 tracked achievement stats, decoded $($values.Count)"
}

[pscustomobject]@{
    Save = (Split-Path -Leaf $SavePath)
    LastWriteTime = (Get-Item -LiteralPath $SavePath).LastWriteTime
    MapsVisited = $values[19]
    LevelsOfOdNua = $values[23]
    BaseGameDragonsKilled = $values[18]
    LvlFiles = $levels.Count
    OdNuaLvlFiles = @($levels | Where-Object { $_ -match 'AR_10' } | Sort-Object)
    RawStats = $values
}
