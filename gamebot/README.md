# GameBot — Pillars of Eternity automation + save editor

A small, dependency-free Windows automation engine and save editor built for
**Pillars of Eternity** (Steam app 291650). Pure PowerShell 5.1 + C# compiled on
the fly with `Add-Type` — no Python, Node, Java or installer needed.

## Files

| File | Purpose |
| --- | --- |
| `GameBot.psm1` | Engine: window focus/move, keyboard + mouse `SendInput`, screenshots (`CopyFromScreen` + `PrintWindow`), JSON script runner, background `PostMessage` input (experimental), `Invoke-GBBridge` file-bridge client |
| `bot.ps1` | CLI: `windows`, `focus`, `screenshot`, `key`, `type`, `click`, `scroll`, `console`, `run`, `bridge`, `state` |
| `SaveEditor.psm1` | Save parser/patcher: `saveinfo.xml` + `MobileObjects.save` (difficulty, characters Level/XP, achievements flag) |
| `poe-save.ps1` | CLI: `list`, `inspect`, `backup`, `edit` |
| `plugin/PoEBotBridge.cs` | **BepInEx 5 plugin** loaded inside the game (Unity 2019.4 Mono): live state introspection, load/save, level-up, attributes/skills/abilities/talents/phrases/spell mastery, party store/restore/set_party, progression dump, Harmony postfix for companion attributes |
| `plugin/build.ps1` | Compiles `PoEBotBridge.dll` with .NET Framework `csc.exe` and installs it into `BepInEx\plugins\PoEBotBridge\` |
| `levelup-all.ps1` | One-shot script: start game → Continue → apply ideal level-12 builds to all 9 characters → optional `-Party` swap → verify → save new game |
| `LEVEL12-BUILDS.md` | The ideal attributes/skills/picks/masteries applied to every character |
| `record-video.ps1` | Start/stop ffmpeg screen recording of the game with **game audio** (gdigrab video + Stereo Mix AAC); writes `../recordings/*.mp4` |
| `scripts/` | JSON bot scripts (`launch.json`, `console-fallback.json`) |
| `shots/` | Scratch screenshots from `bot.ps1 screenshot` (not tracked) |

Game scenes captured during this session are in `../scenes/` and documented in
`../SCENES.md`.

## Inspired by open-source projects

The engine is an independent implementation; format knowledge and design ideas
come from these open-source (GPL-3.0 / MIT) projects:

| Project | What was borrowed as an idea |
| --- | --- |
| [Eternity Keeper](https://github.com/phanto17/eternity-keeper) (GPL-3.0) | PoE save layout: `GameState.Difficulty`, `CharacterStats.Level/Experience`, `AchievementTracker.m_disableAchievements`; "set XP to level-cap threshold, let the game offer level-ups"; never overwrite the opened save |
| [Eternity SSGE](https://github.com/groboclown/eternity-ssge) (GPL-3.0) | CLI-first save inspection approach |
| [Universal Save Editor](https://github.com/Lucasifium/universal-save-editor) (GPL-3.0) | `pillars.rs` SharpSerializer field table; difficulty + XP editing; load-screen copy follows saveinfo |
| [Pixeler](https://github.com/Klobbix/Pixeler) | GameBot concept: screen capture → decide → mouse/keyboard actions |
| [Antigravity Computer Use](https://github.com/Olegu621/antigravity-computer-use) | DirectInput scancode key injection, window-targeted screenshots, game macro chaining |
| [AutoKeyBot](https://github.com/NavehVH/AutoKeyBot) | C# Win32 key/mouse automation structure |
| [GameAgent](https://github.com/b200077/gameAgent) | Image-driven automation / verification mindset |

## Quick start

```powershell
cd pillars_of_eternity\gamebot

# list visible windows / find the game
.\bot.ps1 windows

# screenshot the game window (foreground) or any window even if covered
.\bot.ps1 focus PillarsOfEternity
.\bot.ps1 screenshot ..\scenes\game.png PillarsOfEternity
Import-Module .\GameBot.psm1 -Force -DisableNameChecking
Save-GBScreenshot -Path ..\scenes\game-bg.png -Process PillarsOfEternity -PrintWindow

# keyboard / mouse
.\bot.ps1 key "~"
.\bot.ps1 type "Difficulty 1"
.\bot.ps1 click 640 360
.\bot.ps1 scroll -120

# run a JSON script
.\bot.ps1 run .\scripts\console-fallback.json
```

Safety: hold **Ctrl+Alt+Q** or create `gamebot/stop.flag` to abort a running
script. The script runner checks before every step.

## JSON script format

```json
{
  "name": "example",
  "steps": [
    { "action": "launch", "path": "C:\\...\\PillarsOfEternity.exe" },
    { "action": "wait_window", "process": "PillarsOfEternity", "timeout_ms": 60000 },
    { "action": "sleep", "ms": 5000 },
    { "action": "focus", "process": "PillarsOfEternity" },
    { "action": "key", "keys": "~" },
    { "action": "console", "command": "Difficulty 1" },
    { "action": "close_console" },
    { "action": "screenshot", "path": "../scenes/after.png", "process": "PillarsOfEternity" }
  ]
}
```

| Action | Fields | Notes |
| --- | --- | --- |
| `log` | `message` | prints a line |
| `sleep` | `ms` | wait |
| `launch` | `path`, optional `args` | start a process |
| `launch_steam_app` | `app_id` | `steam://rungameid/<id>` (Steam client must be running) |
| `wait_window` | `process`, `title`, `timeout_ms` | throws on timeout |
| `focus` | `process`, `title` | foreground the window |
| `key` | `keys` | combo like `enter`, `~`, `ctrl+a` |
| `type` | `text`, optional `delay_ms` | US scancodes, unicode fallback |
| `click` | `x`, `y`, optional `button`, `double` | screen coordinates |
| `move` | `x`, `y` | move cursor |
| `scroll` | `amount` | 120 = one wheel notch |
| `screenshot` | `path` (relative to script), `process`/`title`, optional `fullscreen` | captures window rect or screen |
| `open_console` / `close_console` | — | sends `~` |
| `console` | `command` | types command + Enter into an open console |

## Save editor (`poe-save.ps1`)

```powershell
.\poe-save.ps1 list
.\poe-save.ps1 inspect
.\poe-save.ps1 backup
.\poe-save.ps1 edit -MaxLevel 12 -Difficulty Normal -Name "MaxLevel Normal"
```

`edit` always writes a **new** `.savegame` (`<sessionID> <id+1> <Scene>.savegame`)
and never modifies the source. What it changes:

- `MobileObjects.save`: `GameState.Difficulty` → Normal (1); every
  `CharacterStats.Experience` below the cap → `500·L·(L−1)` for `-MaxLevel`
  (12 → 66,000; 14 → 91,000; 16 → 120,000); `m_disableAchievements` → 0.
  `Level` is left alone so the game offers the real level-ups (abilities,
  talents, spells, skill points) on load.
- `saveinfo.xml`: `Difficulty`, `UserSaveName` (display name), `RealTimestamp`
  (invariant `MM/dd/yyyy HH:mm:ss`).

`Level` is only 12 once you take the level-ups in game. `CheatsEnabled` is never
touched. Achievements stay enabled; if a console cheat ever disabled them, the
editor's `EnableAchievements` clears the flag again.

## BepInEx in-process bridge (best control + screen understanding)

PoE is Unity 2019.4.41 **Mono** (`PillarsOfEternity_Data\Managed\Assembly-CSharp.dll`),
so it can be modded in-process. **BepInEx 5.4.23.2 x64** is installed in the game
folder (`winhttp.dll`, `doorstop_config.ini`, `BepInEx\`) and loads
`BepInEx\plugins\PoEBotBridge\PoEBotBridge.dll` at startup.

Instead of guessing from pixels or clicking blindly, the plugin runs on the
game's main thread and talks to PowerShell through a tiny file bridge:

```
BepInEx\plugins\PoEBotBridge\bridge\command.txt  ->  result.json
```

PowerShell side: `Invoke-GBBridge -Command 'state'` or `.\bot.ps1 bridge state`.
The plugin can:

- **Understand the screen/state directly** — active scene, loading/combat,
  main menu, character-creation/level-up visibility, active party, stored
  companions, and every character's level, XP, attributes, skill points,
  abilities, talents, chanter phrases, spell mastery, health/stamina, animal
  companion (`state`, `inspect "<name>"`).
- **Start/continue** — `load_last` calls `GameResources.LoadLastGame(true)`
  (same as the Continue button); `save_new "<name>"` calls
  `GameResources.SaveGame(SaveGameInfo.GetSaveFileName(), name)` and waits for
  the file to appear.
- **Level up with ideal parameters** — `levelup_to <name> 12`,
  `add_ability`/`add_talent`/`add` (via
  `AbilityProgressionTable.AddAbilityToCharacter`), `set_attr`, `set_skill`,
  `set_remaining_skill_points`, `master`/`unmaster` spell mastery,
  `sync_grimoire` (pushes wizard spells into the equipped grimoire), `heal`.
  A whole build is applied atomically per character by `apply_build <name>`
  reading `bridge\plan-<name>.txt`.
- **Manage the party** — `set_party A, B, C, ...` stores unwanted active
  companions with `Stronghold.StoreCompanion` and restores stored ones with
  `Stronghold.RestoreCompanion` (the same calls the stronghold party screen
  uses), then reorders slots with `PartyMemberAI.SwapWith`.
- **Plan builds** — `dump_progression` writes `bridge\progression.json` with
  every class/talent table, unlockable ability, unlock style and requirement.
- **Quest / travel / battle diagnostics** — `difficulty [easy|normal|hard|potd|storytime]`
  reads or sets the live game difficulty; `globals [filter]` dumps save global
  flags; `quests [filter]` lists loaded quests, states and completion;
  `maps [filter]` lists world-map destinations; `travel <scene|path|name>`
  changes level via `GameState.ChangeLevel`; `combatants` lists active
  combatants with faction, health, stamina and distance.
- **Loading / interaction / combat helpers** — `load_save "<fileName>"`
  loads a specific save via `GameResources.LoadGame`; `npcs [filter]` lists
  scene characters with positions; `components <name>` lists components;
  `talk <npc>` starts an NPC conversation; `use <npc>` tries Usable/NPCDialogue;
  `walkto <npc|x,z>` paths the player; `screenpos <npc>` projects world to
  screen; `heal_party` / `revive_party` restores all active party health/stamina
  and revives unconscious members; `kill_hostiles` damages non-party combatants
  (debug/fallback only). All are direct in-process game API calls and do not set
  `CheatsEnabled` or disable achievements.

### Key findings / gotchas

- **No console cheat needed:** calling the game's own APIs directly does not
  set `CheatsEnabled` or `m_disableAchievements`; achievements stay enabled.
- **Companion attributes reset on load:** `CharacterStats.Restored()` copies
  `BaseMight`/`Constitution`/`Dexterity`/`Perception`/`Resolve`/`Intellect`
  from the prefab for any character with `CompanionInstanceID`. The plugin uses
  a **Harmony postfix** on `CharacterStats.Restored` to re-apply the ideal
  attributes from `bridge\attributes.txt` on every load. Kusanagi (player) has
  no `CompanionInstanceID`, so his attributes persist in the save itself.
- **Do not call `PartyMemberAI.RemoveFromActiveParty` on a restored stored
  companion:** the restored prefab has a default `PartyMemberAI` slot that can
  collide with an active member and silently drop them from the party. The
  plugin detaches the restored copy's `PartyMemberAI` (and its persistence
  packet) without touching active slots before re-storing; animal companions
  are stored separately first.
- **Spell mastery is separate from levelling:** Wizard/Druid/Priest get 1
  mastery at level 9 and 2 at level 11+ (`MaxMasteredAbilitiesAllowed`). The
  portrait golden "+" also appears when
  `MaxMasteredAbilitiesAllowed() > GetNumMasteredAbilities()`; master spells
  (`GenericAbility.MasterAbility`) until `numMastered == maxMastered`.
- **Prefab assets vs scene objects:** `Resources.FindObjectsOfTypeAll` also
  returns prefab assets (inactive, no valid scene). Filter with
  `gameObject.scene.IsValid()` / `activeInHierarchy` or `inspect` will read a
  prefab's default stats instead of the live character.
- **Stored companions** are packed `StoredCharacterInfo` objects; the plugin
  restores one with `RestoreCharacter(false)`, applies the plan, then creates
  a new stored entry and replaces the old one in `Stronghold.m_storedCompanions`
  (reflection). `set_party` handles bringing them into the active party.
- **Save writing is slightly asynchronous:** `save_new` returns the filename
  immediately but the `.savegame` appears on disk a moment later; poll for it.

## Controlling the game: what works, what doesn't

| Approach | Isolates host input? | Reliability for PoE (Unity 2019) |
| --- | --- | --- |
| **BepInEx in-process bridge (PoEBotBridge)** | No input injection needed — direct game API calls on the main thread; file bridge to PowerShell | **Best for game logic (verified 2026-12-30):** levelled all 9 characters, set attributes/skills/picks/masteries, swapped party, saved new game, reloaded and verified — no mouse clicks, no console cheats. UI menus (e.g., new game, options) can still be driven with `SendInput`; state queries tell you where you are. |
| `SendInput` scancodes + mouse (default) | No — needs the game focused; uses the real cursor/keyboard | **Verified working on this install (2026-12-30):** `~` toggled the in-game console, cursor hover showed the portrait tooltip (scenes 10–14). Wait ~1 s after `focus` — the first key right after restore/focus was swallowed. |
| `PrintWindow` screenshot | n/a — read-only | **Works** even when the window is covered/minimized (minimized gives only title bar) |
| `PostMessage` WM_KEYDOWN / WM_CHAR / mouse messages (`Send-GBBackgroundKey`, `Send-GBBackgroundText`, `Invoke-GBBackgroundClick`) | Yes — no focus steal, no real cursor movement | **Unverified / often ignored** by Unity games; test needed |
| QEMU / VM with GPU passthrough | Yes — fully isolated | Heavy (17 GB install, GPU setup); overkill |
| Second Windows session / RDP loopback | Yes | Software rendering, slow for a 3D game |
| Second PC + capture card + USB HID (Arduino/Pico) | Yes | Most robust but needs extra hardware |

**Easiest for now:** keep using the same desktop with `SendInput`, run scripts
in short bursts when you are not typing, and use `PrintWindow` to inspect the
game without stealing focus. See `../YENWOOD-UNSTICK-PLAN.md` for the anti-cheat
check (PoE has no VAC / anti-cheat; single-player only).

### Why not QEMU / Windows Sandbox?

- **QEMU** without GPU passthrough gives no usable DirectX acceleration for a
  Unity 2019 3D game; with passthrough it is a heavy setup (second GPU / IOMMU)
  just to avoid a focus requirement. Overkill.
- **Windows Sandbox** has a virtual GPU (DirectX works in basic form) but it is
  disposable: Steam + the ~8 GB game would have to be downloaded and installed
  inside it every session (or its .wsb mapped folder used, which still needs a
  Steam install inside), and performance is poor. Not worth it for input
  isolation.
- **Interception driver** (<https://github.com/oblitum/Interception>) is the
  fallback if a game ever ignores `SendInput`: it injects at the driver level
  (needs admin to install) and still moves the same desktop's cursor/keyboard.
- **Hardware HID (Arduino/Pico) + second PC/capture card** is the only way to
  fully decouple physical input, but needs extra hardware.

### Recommended operating pattern

1. Use `PrintWindow` screenshots to observe the game (no focus steal).
2. When a real action is needed: `focus` the game, `sleep 1000`, then send the
   keys/clicks (scenes 10–14 show the verified sequence).
3. Restore the previous foreground window (and minimize the game again) when the
   script finishes, so the desktop is left as it was.

## Limitations

- Windows 10/11, 64-bit, US keyboard layout for `type` (non-ASCII falls back to
  unicode events).
- `SendInput` requires the game window to be foreground; the OpenCode window
  coming to front will steal input.
- The save editor's binary parser targets the PoE v3.x SharpSerializer format
  (base game + White March); it was verified against the local 2026-12-30 save
  (9 characters, 223 zip entries, 28 changed bytes: 1 difficulty + 27 XP bytes).
- First game launch on this machine takes ~1–2 minutes to reach the main menu.
- The BepInEx plugin modifies the game process and installs `winhttp.dll` /
  `BepInEx\` into the game folder; remove those (and
  `BepInEx\plugins\PoEBotBridge\`) to return to a vanilla install. Companion
  ideal attributes depend on the plugin's Harmony postfix being loaded; without
  it the game resets companions to their prefab attributes on load.
- `set_party` uses the stronghold store/restore APIs, so it works from any
  area (no travel to Caed Nua needed) but requires `GameState.Stronghold` to
  be available (owned stronghold).
