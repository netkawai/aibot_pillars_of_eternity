#requires -Version 5.1
<#
.SYNOPSIS
    Levels every Pillars of Eternity party member (active + stored companions) to
    level 12 with an ideal build, using the in-game PoEBotBridge BepInEx plugin.

.DESCRIPTION
    The game must be running with the PoEBotBridge plugin installed
    (plugin\build.ps1). If -StartGame is given and the game is not running, the
    script launches the desktop shortcut, waits for the main menu, loads the most
    recent save ("Continue") and waits until the area has loaded.

    For each of the 9 characters it writes a plan file into the plugin bridge
    folder (plan-<name>.txt) and sends one apply_build command. The plugin
    applies the plan through the game's own APIs on the main thread (no mouse
    clicking, no iroll20s / console cheats, achievements stay enabled).

    Finally it verifies every character and (unless -NoSave) writes a NEW save
    named "Level 12 Ideal" with GameResources.SaveGame.

.EXAMPLE
    powershell -ExecutionPolicy Bypass -File .\levelup-all.ps1 -StartGame
#>
param(
    [switch]$StartGame,
    [switch]$PlanOnly,
    [switch]$NoSave,
    [string]$SaveName = 'Level 12 Ideal',
    [string]$Party = '',
    [string]$Shortcut = 'C:\Users\kawai\OneDrive\Desktop\Pillars of Eternity.url'
)

$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'GameBot.psm1') -Force -DisableNameChecking

# ---------------------------------------------------------------------------
# Ideal level-12 builds (base game, level cap 12)
#   attributes: base scores, total 75 (10 each + 15 creation points)
#   skills:     skill POINTS (rank r costs r*(r+1)/2 points; total 66 at level 12)
#   picks:      class abilities / spells / powers / phrases / invocations / talents
#               for levels 9-12 (Durance starts at 9 -> levels 10-12)
# ---------------------------------------------------------------------------
$Builds = [ordered]@{
    'Kusanagi' = @{
        File = 'plan-kusanagi.txt'
        Class = 'Paladin (Shieldbearers of St Elcga)'
        Role = 'Tank / support'
        Attributes = @{ might = 16; constitution = 12; dexterity = 10; perception = 12; resolve = 16; intellect = 9 }
        Skills = @{ stealth = 0; athletics = 10; lore = 1; mechanics = 55; survival = 0 }
        Picks = @(
            'ZealousFocus',                 # L9  Paladin ability: +6 accuracy aura
            'TLN_Shielding_Flames',         # L10 talent: Shieldbearers order upgrade for Flames of Devotion
            'InspiringTriumph',             # L11 Paladin ability: party heal + accuracy on kill
            'TLN_Deep_Faith'                # L12 talent: stronger Faith and Conviction defenses
        )
        Notes = 'Mechanics 10 (rank 10 = 55 pts) for locks/traps; Athletics 4.'
    }
    'Pallegina' = @{
        File = 'plan-pallegina.txt'
        Class = 'Paladin (Frermas Mes Canc Suolias)'
        Role = 'Support / off-tank'
        Attributes = @{ might = 16; constitution = 12; dexterity = 10; perception = 12; resolve = 14; intellect = 11 }
        Skills = @{ stealth = 1; athletics = 28; lore = 15; mechanics = 1; survival = 21 }
        Picks = @(
            'ZealousEndurance',             # L9  Paladin ability: +DR aura
            'TLN_Wrath_of_Five_Suns',       # L10 talent: Five Suns order talent
            'RevivingExhortation',          # L11 Paladin ability: in-combat revive
            'TLN_Vielo_Vidorio'             # L12 talent: Five Suns order talent
        )
        Notes = 'Athletics 7, Survival 6, Lore 5.'
    }
    'Edér' = @{
        File = 'plan-eder.txt'
        Class = 'Fighter'
        Role = 'Main tank'
        Attributes = @{ might = 16; constitution = 16; dexterity = 10; perception = 10; resolve = 14; intellect = 9 }
        Skills = @{ stealth = 0; athletics = 45; lore = 6; mechanics = 0; survival = 15 }
        Picks = @(
            'Unbending',                    # L9  Fighter ability: strong self-heal/DR
            'TLN_Weapon_Mastery_Knight',    # L10 talent: Knight weapon accuracy/damage upgrade
            'ArmoredGrace',                 # L11 Fighter ability: less armor recovery penalty
            'TLN_Superior_Deflection_Talent' # L12 talent: +10 Deflection
        )
        Notes = 'Athletics 9, Survival 5, Lore 3.'
    }
    'Aloth' = @{
        File = 'plan-aloth.txt'
        Class = 'Wizard'
        Role = 'AoE damage / control'
        Attributes = @{ might = 16; constitution = 8; dexterity = 14; perception = 10; resolve = 10; intellect = 17 }
        Skills = @{ stealth = 0; athletics = 0; lore = 55; mechanics = 10; survival = 1 }
        Picks = @(
            'Wall_of_Force',                # L9  Wizard spell (level 5): control wall
            'Torrent_of_Flame',             # L9  Wizard spell (level 5): cone fire damage
            'Ninagauths_Bitter_Mooring',    # L10 Wizard spell (level 5): freeze/paralyze
            'TLN_Scion_of_Flame_Talent',    # L10 talent: +25% burn damage
            'Gaze_of_the_Adragan',          # L11 Wizard spell (level 6): petrify
            'Ninagauths_Freezing_Pillar',   # L11 Wizard spell (level 6): AoE freeze
            'Chain_Lightning',              # L12 Wizard spell (level 6): bouncing shock
            'TLN_Secrets_of_Rime_Talent'    # L12 talent: +25% freeze damage
        )
        Master = @('Torrent_of_Flame', 'Ninagauths_Freezing_Pillar')  # per-encounter spell mastery (2 at L12)
        SyncGrimoire = $true
        Notes = 'Lore 10 (scrolls), Mechanics 4; new spells are pushed into the equipped grimoire.'
    }
    'Durance' = @{
        File = 'plan-durance.txt'
        Class = 'Priest (Magran)'
        Role = 'Healer / buffer'
        Attributes = @{ might = 16; constitution = 8; dexterity = 12; perception = 10; resolve = 11; intellect = 18 }
        Skills = @{ stealth = 0; athletics = 6; lore = 45; mechanics = 15; survival = 0 }
        Picks = @(
            'TLN_Scion_of_Flame_Talent',    # L10 talent: +25% burn damage
            'TLN_Bonus_4th_Level_Spell_Talent' # L12 talent: extra 4th-level spell slots
        )
        Master = @('Shining_Beacon')    # Durance already has Restore Minor Endurance mastered (1/2 at L9); this makes 2/2
        Unmaster = @('Devotions_for_the_Faithful')  # keep exactly 2/2 mastered spells (removes an extra copy if present)
        Notes = 'Starts at level 9; level-up auto-grants new priest spells. Lore 9, Mechanics 5, Athletics 3.'
    }
    'Kana' = @{
        File = 'plan-kana.txt'
        Class = 'Chanter'
        Role = 'Summoner / support / AoE'
        Attributes = @{ might = 16; constitution = 10; dexterity = 10; perception = 10; resolve = 10; intellect = 19 }
        Skills = @{ stealth = 3; athletics = 36; lore = 6; mechanics = 0; survival = 21 }
        Picks = @(
            'The_Dragon_Thrashed',          # L9  phrase: AoE burn chant
            'Rise_Again_Rise_Again',        # L10 invocation: mass revive
            'TLN_Scion_of_Flame_Talent',    # L10 talent: +25% burn damage (Dragon Thrashed)
            'Aefyllath',                    # L11 phrase: party weapon burn lash
            'The_Bride_Caught_Their_Ruse',  # L12 invocation: charm/control
            'TLN_Superior_Deflection_Talent' # L12 talent: +10 Deflection
        )
        Notes = 'Athletics 8, Survival 6, Lore 3, Stealth 2.'
    }
    'Grieving Mother' = @{
        File = 'plan-gm.txt'
        Class = 'Cipher'
        Role = 'Control / damage'
        Attributes = @{ might = 16; constitution = 8; dexterity = 14; perception = 12; resolve = 10; intellect = 15 }
        Skills = @{ stealth = 21; athletics = 6; lore = 36; mechanics = 0; survival = 3 }
        Picks = @(
            'Ringleader',                   # L9  Cipher power (level 5): AoE dominate
            'Borrowed_Instinct',            # L9  Cipher power (level 5): accuracy/deflection buff
            'Tactical_Meld',                # L10 Cipher power (level 5): flanking/accuracy
            'TLN_Brutal_Backlash',          # L10 talent: stronger Psychic Backlash
            'Amplified_Wave',               # L11 Cipher power (level 6): AoE prone
            'Mind_Plague',                  # L11 Cipher power (level 6): AoE control
            'Disintegration',               # L12 Cipher power (level 6): heavy damage
            'TLN_Superior_Deflection_Talent' # L12 talent: +10 Deflection
        )
        Notes = 'Stored at Caed Nua; restored, levelled and re-stored in one plugin call. Lore 8, Stealth 6.'
    }
    'Hiravias' = @{
        File = 'plan-hiravias.txt'
        Class = 'Druid'
        Role = 'Elemental AoE caster'
        Attributes = @{ might = 16; constitution = 8; dexterity = 12; perception = 10; resolve = 10; intellect = 19 }
        Skills = @{ stealth = 6; athletics = 15; lore = 45; mechanics = 0; survival = 0 }
        Picks = @(
            'TLN_Heart_of_the_Storm_Talent', # L10 talent: +25% shock damage (Relentless Storm)
            'TLN_Scion_of_Flame_Talent'      # L12 talent: +25% burn damage (Sunbeam/Burst of Summer Flame)
        )
        Master = @('Relentless_Storm', 'Plague_of_Insects')  # per-encounter spell mastery (2 at L12)
        Notes = 'Stored at Caed Nua; level-up auto-grants new druid spells. Lore 9, Athletics 5, Stealth 3.'
    }
    'Sagani' = @{
        File = 'plan-sagani.txt'
        Class = 'Ranger'
        Role = 'Ranged damage / pet'
        Attributes = @{ might = 16; constitution = 10; dexterity = 16; perception = 14; resolve = 9; intellect = 10 }
        Skills = @{ stealth = 21; athletics = 6; lore = 0; mechanics = 36; survival = 3 }
        Picks = @(
            'DrivingFlight',                # L9  Ranger ability: arrows bounce to a second target
            'TLN_Marksman',                 # L10 talent: +accuracy with ranged weapons
            'StunningShots',                # L11 Ranger ability: stun on hit
            'TLN_Merciless_Companion'       # L12 talent: pet damage
        )
        Notes = 'Stored at Caed Nua; animal companion is levelled too. Mechanics 8, Stealth 6.'
    }
}

function Get-AsciiName([string]$s) {
    $s = $s -replace ' ', '_'
    $s = $s -replace 'é', 'e'
    return $s.ToLowerInvariant()
}

function New-PlanFile($name, $b) {
    $bridge = Get-GBBridgeDir
    if (-not (Test-Path $bridge)) { throw "Bridge folder not found: $bridge. Is the game running with PoEBotBridge installed?" }
    $lines = New-Object System.Collections.Generic.List[string]
    $lines.Add("# $name - $($b.Class) - $($b.Role) - ideal level 12 build")
    $lines.Add("levelup_to 12")
    $lines.Add("xp 66000")
    foreach ($k in 'might','constitution','dexterity','perception','resolve','intellect') {
        $lines.Add("attr $k $($b.Attributes[$k])")
    }
    foreach ($k in 'stealth','athletics','lore','mechanics','survival') {
        $lines.Add("skill $k $($b.Skills[$k])")
    }
    $lines.Add("remaining 0")
    foreach ($p in $b.Picks) { $lines.Add("add $p") }
    if ($b.Unmaster) { foreach ($u in $b.Unmaster) { $lines.Add("unmaster $u") } }
    if ($b.Master) { foreach ($m in $b.Master) { $lines.Add("master $m") } }
    if ($b.SyncGrimoire) { $lines.Add("sync_grimoire") }
    $lines.Add("heal")
    $path = Join-Path $bridge $b.File
    [System.IO.File]::WriteAllLines($path, $lines, (New-Object System.Text.UTF8Encoding($false)))
    return $path
}

function Wait-InGame([int]$TimeoutSec = 150) {
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $TimeoutSec) {
        try {
            $s = Invoke-GBBridge -Command 'state' -TimeoutMs 5000
            if ($s.inGame -and -not $s.isLoading) { return $s }
        } catch { }
        Start-Sleep -Seconds 3
    }
    throw "Game did not reach in-game state within $TimeoutSec s"
}

function Start-AndLoadGame {
    $proc = Get-Process -Name PillarsOfEternity -ErrorAction SilentlyContinue
    if (-not $proc) {
        if (-not (Test-Path $Shortcut)) { throw "Game shortcut not found: $Shortcut" }
        Write-Host "[bot] launching $Shortcut"
        Start-Process $Shortcut
    }
    # wait for the bridge to answer and main menu to become active
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    $menu = $false
    while ($sw.Elapsed.TotalSeconds -lt 180) {
        try {
            $s = Invoke-GBBridge -Command 'state' -TimeoutMs 3000
            if ($s.mainMenuActive) { $menu = $true; break }
            if ($s.inGame -and -not $s.isLoading) { return }
        } catch { }
        Start-Sleep -Seconds 3
    }
    if (-not $menu) { throw 'Main menu not reached within 180 s' }
    Write-Host "[bot] main menu active after $([int]$sw.Elapsed.TotalSeconds)s - loading most recent save (Continue)"
    [void](Invoke-GBBridge -Command 'load_last' -TimeoutMs 15000)
    $s = Wait-InGame 150
    Write-Host "[bot] loaded: $($s.area) - player $($s.player)"
}

# ---------------------------------------------------------------------------
if ($StartGame) { Start-AndLoadGame }

# quick bridge check
try { $ping = Invoke-GBBridge -Command 'ping' -TimeoutMs 5000 }
catch { throw "PoEBotBridge not responding. Start the game (with BepInEx + PoEBotBridge.dll) first, or pass -StartGame. ($($_.Exception.Message))" }

Write-Host "[bot] bridge ok (scene $($ping.scene))"

$plans = @()
foreach ($name in $Builds.Keys) {
    $b = $Builds[$name]
    $path = New-PlanFile $name $b
    $plans += [pscustomobject]@{ Name = $name; File = $b.File; Path = $path; Build = $b }
}
Write-Host "[bot] wrote $($plans.Count) plan files to $(Get-GBBridgeDir)"

# attributes.txt is re-applied by the plugin's Harmony postfix after CharacterStats.Restored(),
# because the game resets companion base attributes from the prefab on every load.
$attrLines = @()
foreach ($name in $Builds.Keys) {
    $a = $Builds[$name].Attributes
    $attrLines += ("{0}|{1}|{2}|{3}|{4}|{5}|{6}" -f $name, $a.might, $a.constitution, $a.dexterity, $a.perception, $a.resolve, $a.intellect)
}
[System.IO.File]::WriteAllLines((Join-Path (Get-GBBridgeDir) 'attributes.txt'), [string[]]$attrLines, (New-Object System.Text.UTF8Encoding($false)))

if ($PlanOnly) {
    $plans | Select-Object Name, File, Path | Format-Table -AutoSize
    return
}

# apply every build
$results = @()
foreach ($p in $plans) {
    Write-Host "[bot] applying $($p.Name) ($($p.Build.Class)) ..."
    $cmd = 'apply_build "' + $p.Name + '" ' + $p.File
    $r = Invoke-GBBridge -Command $cmd -TimeoutMs 60000
    if (-not $r.ok) { throw "apply_build failed for $($p.Name): $($r.error)" }
    $cs = $r.characterState
    $results += [pscustomobject]@{
        Name = $p.Name
        Level = $cs.level
        XP = $cs.experience
        MaxLevel = $cs.maxLevel
        LevelUpAvailable = $cs.levelUpAvailable
        Added = @($r.added).Count
        RemainingSkillPoints = $cs.remainingSkillPoints
        Abilities = @($cs.abilities).Count
        Talents = @($cs.talents).Count
        Phrases = @($cs.phrases).Count
        AnimalCompanion = if ($cs.animalCompanion) { "$($cs.animalCompanion.name) L$($cs.animalCompanion.level)" } else { '' }
    }
}
$results | Format-Table -AutoSize | Out-String -Width 220 | Write-Host

if ($Party) {
    Write-Host "[bot] setting party: $Party"
    $pr = Invoke-GBBridge -Command ('set_party ' + $Party) -TimeoutMs 60000
    if (-not $pr.ok) { throw "set_party failed: $($pr.error)" }
    Write-Host ("[bot] party: " + (($pr.party | ForEach-Object { "$($_.name) (slot $($_.slot))" }) -join ', '))
    Write-Host ("[bot] stored: " + (@($pr.stored) -join ', '))
}

# verify every character from scratch
Write-Host "[bot] verifying all characters..."
$fail = 0
foreach ($name in $Builds.Keys) {
    $b = $Builds[$name]
    $c = Invoke-GBBridge -Command ('inspect "' + $name + '"') -TimeoutMs 30000
    if (-not $c -or -not $c.name) { Write-Warning "inspect failed for $name"; $fail++; continue }
    $problems = @()
    if ($c.level -ne 12) { $problems += "level=$($c.level)" }
    if ($c.levelUpAvailable) { $problems += 'level-up still available' }
    foreach ($k in $b.Attributes.Keys) { if ($c.attributes.$k -ne $b.Attributes[$k]) { $problems += "attr $k=$($c.attributes.$k) (want $($b.Attributes[$k]))" } }
    foreach ($k in $b.Skills.Keys) { if ($c.skills.$k -ne $b.Skills[$k]) { $problems += "skill $k=$($c.skills.$k) (want $($b.Skills[$k]))" } }
    if ($c.remainingSkillPoints -ne 0) { $problems += "remainingSkillPoints=$($c.remainingSkillPoints)" }
    $owned = @()
    $owned += @($c.abilities | ForEach-Object { $_.prefab })
    $owned += @($c.talents | ForEach-Object { $_.prefab })
    $owned += @($c.phrases | ForEach-Object { $_.prefab })
    foreach ($pick in $b.Picks) {
        if ($owned -notcontains $pick) { $problems += "missing $pick" }
    }
    if ($b.Master) {
        foreach ($m in $b.Master) { if (@($c.mastered) -notcontains $m) { $problems += "missing mastered $m" } }
    }
    if ($c.numMastered -ne $c.maxMastered) { $problems += "mastered $($c.numMastered)/$($c.maxMastered)" }
    if ($problems.Count -gt 0) {
        $fail++
        Write-Warning "$name : $($problems -join '; ')"
    } else {
        Write-Host ("  OK {0,-16} {1,-8} L{2} attrs {3} skills {4} abilities {5} talents {6} phrases {7} mastered {8}" -f $c.name, $c.class, $c.level,
            (($c.attributes.PSObject.Properties | ForEach-Object { $_.Value }) -join '/'),
            (($c.skills.PSObject.Properties | ForEach-Object { $_.Value }) -join '/'),
            @($c.abilities).Count, @($c.talents).Count, @($c.phrases).Count,
            (@($c.mastered) -join '+'))
    }
}
if ($fail -gt 0) { throw "$fail character(s) failed verification" }

# verify party composition
$st = Invoke-GBBridge -Command 'state' -TimeoutMs 15000
$activeNames = @($st.party | Where-Object { -not $_.secondary } | Sort-Object slot | ForEach-Object { $_.name })
if ($Party) {
    $want = @($Party -split ',' | ForEach-Object { $_.Trim() })
    if (($activeNames -join ',') -ne ($want -join ',')) { throw "party mismatch: active=$($activeNames -join ', ') want=$($want -join ', ')" }
} elseif ($activeNames.Count -ne 6) {
    throw "expected 6 active party members, found $($activeNames.Count): $($activeNames -join ', ')"
}
Write-Host ("  OK party: " + ($activeNames -join ', ') + " | stored: " + (@($st.stored | ForEach-Object { $_.name }) -join ', '))

if (-not $NoSave) {
    Write-Host "[bot] saving new game: '$SaveName' ..."
    $s = Invoke-GBBridge -Command ('save_new "' + $SaveName + '"') -TimeoutMs 120000
    if (-not $s.ok) { throw "save_new failed: $($s.error)" }
    $saveDir = Join-Path ([Environment]::GetFolderPath('UserProfile')) 'Saved Games\Pillars of Eternity'
    $savePath = Join-Path $saveDir $s.fileName
    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    while (-not (Test-Path $savePath) -and $sw.Elapsed.TotalSeconds -lt 60) { Start-Sleep -Milliseconds 500 }
    if (-not (Test-Path $savePath)) { throw "Save file did not appear: $savePath" }
    Write-Host "[bot] saved: $savePath ($((Get-Item $savePath).Length) bytes)"
}
Write-Host "[bot] done."
