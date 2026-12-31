# Progress log (resume point)

Last updated: 2026-12-30

> **"Clear the game" means finish the story and reach the ending / credits**
> (all main quests through Sun in Shadow / Thaos), **not** restarting the game.

This file is the single place to resume from if context is reset or a new
session starts. Keep it updated at every major checkpoint.

## Current game state

- Active save: **Heritage Hill Complete** (`...17895160 TowerLevel3.savegame`)
  then progressed further without saving after entering Crucible Keep.
- Current live position: **Crucible Keep** (`AR_0207_First_Fires_Keep`),
  inside the Keep, **Winds of Steel stage 3** (`n_Clyver_Quest_Stage = 3`,
  `n_Aranroed_State = 4`), not in combat, game paused.
- Useful recent checkpoints (in `%USERPROFILE%\Saved Games\Pillars of Eternity`):
  - `...17878221 Yenwood.savegame` — **Yenwood Cleared** (Yenwood battle won)
  - `...17895160 TowerLevel3.savegame` — **Heritage Hill Complete**
  - `...17895410 HadretHouse.savegame` — **Lady Webb Findings**
  - `...17900359 AnslgsCompass.savegame` — **Winds of Steel Ambush Cleared**
  - `...17904485 AnslgsCompass.savegame` — **Winds of Steel Crew Met** (stage 3)
  - `...18087528 FirstFires.savegame` — **First Fires Arrived**
- Party (all Level 12, ideal builds):
  - Active: **Kusanagi, Aloth, Durance, Grieving Mother, Sagani (+ Itumaak),
    Pallegina**
  - Stored: **Kana, Hiravias, Edér**
- Difficulty: **Normal**. Achievements enabled, `CheatsEnabled = False` (no
  console cheats / no `iroll20s`).

## Main quest status

Completed:
- All Act 1 main quests.
- *Never Far from the Queen*, *Through Death's Gate*, *The Man Who Waits*.
- **Undying Heritage** — completed: Heritage Hill Tower cleared, Aldhelm and
  Icantha spoken to, machine turned off (`n_HH_Quest_Stage = 6`,
  `b_HH_Critpath_Complete = 1`, `b_Tower_Off = 1`).

In progress:
- **The Hermit of Hadret House** — stage 2 (**Get Invite**). Reported findings
  to Lady Webb; she requires an invitation to the animancy hearings.
- Pursuing **Crucible Knights** invitation:
  - **Winds of Steel** active, **stage 3** ("Return to Crucible Keep").
  - Started from Commander Clyver, delivered Vianna's research to Aranroed at
    Anslög's Compass, won Padebald's 6-enemy ambush, talked Aranroed (stage 3).
  - Returned to First Fires; defeated the rogue Forge Knight at the Crucible
    Keep steps (won); entered Crucible Keep through the front door.
  - **Blocker:** stage is still 3 and interior rogue Forge Knights are still
    inactive. Need trigger stage 4 / clear interior rogue Forge Knights, then
    talk to Commander Clyver (node 76/46 sets `b_Knights_Superfriend = 1`,
    `n_Palace_Quest_Stage = 3`, gives invite and rewards).

Next main-quest steps after Winds of Steel:
- Return to Lady Webb, attend animancy hearing at Ducal Palace (end of Act 2,
  *The Assassin at Large*), then Act 3/4: Twin Elms → Teir Evron → Council of
  Stars → Burial Isle / Court of the Penitents → Sun in Shadow (Thaos) →
  ending.

## Tooling / bridge notes

- Plugin source: `gamebot/plugin/PoEBotBridge.cs`; rebuild/install:
  `powershell -ExecutionPolicy Bypass -File .\gamebot\plugin\build.ps1`.
- Installed game path:
  `C:\Users\kawai\AppData\Local\Programs\Steam\steamapps\common\Pillars of Eternity`
- Bridge commands used: `state`, `load_save`, `save_new`, `travel`,
  `world_travel`, `talk`, `use_object`, `usables`, `npcs`, `components`,
  `globals`, `quests`, `maps`, `difficulty`, `select_all`, `focus_camera`,
  `gather_party`, `teleport_party`, `heal_party`, `combatants`, `inspect`,
  `apply_build`, `set_party`.
- **Direct `travel`/`teleport_party` into encounters can leave party AI idle
  or navmesh broken.** Reliable fixes:
  - Use `world_travel <map>` (UIWorldMapManager.DoTransition) for normal map
    travel; or `save_new` + `load_save` after travel.
  - Never call `FinalizeLevelLoad` manually (it froze the game; command removed).
  - Do not save while `inCombat = true` (`save_new` returns `ok:false`).
- **Camera:** double-click a party portrait (e.g. Kusanagi at `(45,730)`) to
  center on the party; user cannot see characters if camera stays off-screen.
- **Whole party:** call `select_all`; `heal_party` heals/revives all active
  party members including Itumaak. In battle use all six, not just Kusanagi.
- **Recording:** `gamebot/record-video.ps1 -Action Start -Name "<name>" -Fps 10`
  and `-Action Stop`. ffmpeg 9.1 at
  `C:\Users\kawai\AppData\Local\Microsoft\WinGet\Packages\Gyan.FFmpeg_Microsoft.Winget.Source_8wekyb3d8bbwe\ffmpeg-9.1-full_build\bin\ffmpeg.exe`.
  Captures gdigrab video + Stereo Mix AAC; script now applies `loudnorm`.
  Always start recording before a battle, center camera first, stop after win.
  Delete any recording where party died or characters not visible; keep only
  winning battles with audio + visible characters.
- **QuickTime compatibility:** stop/finalize a recording before opening it
  (in-progress MP4 is incomplete). `record-video.ps1` now uses H.264 Main
  profile level 4.0 yuv420p + AAC-LC stereo 48 kHz + faststart; re-encode old
  recordings if QuickTime rejects them.
- Recordings folder (`recordings/`, gitignored) currently keeps only
  `20261230-223042-winds-of-steel-forge-knights.mp4` (Forge Knight steps win).
  Yenwood summary slideshow: `scenes/yenwood-battle-summary.mp4`.
- `heal_party` is a bridge API convenience, not console cheat; no
  `CheatsEnabled`/achievement flag changes. For cheat-free death analysis see
  `PARTY-DEATH-ANALYSIS.md`.

## Docs / memory

- `AGENTS.md` — all user rules (video+audio, camera, whole party, death
  analysis, shopping/tactics, context-reset progress rule).
- `MAIN-QUEST-CLEAR-STRATEGY.md` — web-researched combat/consumable tactics and
  main-quest route.
- `PARTY-DEATH-ANALYSIS.md` — Yenwood wipe and Forge Knight steps death
  analyses + cheat-free next strategies.
- `YENWOOD-BATTLE-WIN.md` — how Yenwood was won.
- `SCENES.md` — scene/recording history.

## Immediate next actions

1. Resolve Winds of Steel stage 3 → 4 trigger inside Crucible Keep (inspect
   scene triggers/ScriptEvents if needed via a new bridge diagnostic command).
2. Clear interior rogue Forge Knights, recording video+audio with camera
   centered and whole party fighting.
3. Talk to Commander Clyver, choose research ending option, verify
   `b_Knights_Superfriend=1`, `n_Palace_Quest_Stage=3`, save new checkpoint.
4. Return to Lady Webb → Ducal Palace hearing → continue all main quests to the
   ending.
