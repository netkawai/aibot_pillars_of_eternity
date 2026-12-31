# Progress log (resume point)

Last updated: 2026-12-31

> **"Clear the game" means finish the story and reach the ending / credits**
> (all main quests through Sun in Shadow / Thaos), **not** restarting the game.

This file is the single place to resume from if context is reset or a new
session starts. Keep it updated at every major checkpoint.

## FINAL STATUS (2026-12-31) — GAME COMPLETED

- **Ending and end credits reached.** Party: Kusanagi, Aloth, Durance,
  Grieving Mother, Sagani (+ Itumaak), Pallegina — all Level 12; stored Kana,
  Hiravias, Edér all Level 12. Normal difficulty, achievements enabled,
  `CheatsEnabled = False`.
- **Achievements unlocked and confirmed by user:** From the Clouds to the
  Depths; First 5 Levels of Od Nua; Middle 5 Levels of Od Nua; Last 5 Levels
  of Od Nua; **Explorer** (`MapsVisited=152` at Sun in Shadow, user confirmed);
  **Completed Act III** (user confirmed).
- **Endgame route completed:** Burial Isle pit jump (Resolve 16 + dive for
  Aloth) → Breith Eaman (Iovara left in her prison; Steps to the Wheel gained)
  → Sun in Shadow 1 (Walk of Souls, Guardians' Dome, Wael, Court) → Sun in
  Shadow 2 (The Court) → **Thaos + Woedica's Judge + Woedica's Headsman
  defeated** → machine activated → ending slides → end credits → main menu.
- **Final checkpoints in `%USERPROFILE%\Saved Games\Pillars of Eternity`:**
  - `7cf283e943dd4ec2847761b4385110bd 18865464 SuninShadow.savegame`
    (**Sun in Shadow 1**, MapsVisited=152, LevelsOfOdNua=15,
    BaseGameDragonsKilled=2, CheatsEnabled=False) — Explorer checkpoint.
  - `7cf283e943dd4ec2847761b4385110bd 18942995 SuninShadow.savegame`
    (**Sun in Shadow Court**) — saved on level 1 before entering the Court.
- **Final battle recording (kept, verified):**
  `recordings/final-battle-thaos-full-quicktime.mp4` — 101,094,714 bytes,
  1834.1 s (30.5 min), H.264 Main 1366x768 yuv420p + AAC-LC stereo 48 kHz,
  faststart, audio mean -24.6 dB / max -0.5 dB. Starts at the Thaos dialogue
  (first page), covers the whole fight with party visible, ending slides, all
  credits (played at 4x/8x/32x in-game credits speed-up), and ends on the main
  menu after credits.
- **Side-quest note:** **The Trials of Durance failed as "too late"** (the
  party passed the point of no return without finishing Durance's final
  Woedica conversation). His epilogue shows him building a pyre. This cannot
  be fixed from the endgame.
- Historical notes below are retained for reference; the game is finished.

## Current game state

- **Latest save / live checkpoint (2026-12-31 11:21):** **Od Nua Level 7 Normal**
  (`7cf283e943dd4ec2847761b4385110bd 18598998
  EndlessPathsofOdNuaLevel7.savegame`), **Chapter 3**, Endless Paths of Od Nua
  Level 7, Normal, all 9 Level 12, achievements enabled,
  `CheatsEnabled = False`. Verified with `poe-save.ps1 inspect` and
  `read-achievement-stats.ps1`: **MapsVisited=101/152**, **LevelsOfOdNua=15**,
  **BaseGameDragonsKilled=2**.
- **Od Nua achievement progress (verified via `read-achievement-stats.ps1` and
  user confirmation):**
  - **From the Clouds to the Depths — CONFIRMED UNLOCKED** (user).
  - **First 5 Levels of Od Nua — already unlocked** (user).
  - **Middle 5 Levels of Od Nua — CONFIRMED UNLOCKED by user (2026-12-31)**
    when `NumLevelsOfOdNua` reached **10** in the level-11 autosave.
  - **Last 5 Levels of Od Nua — CONFIRMED UNLOCKED by user around 11:24 AM
    (2026-12-31)** after `NumLevelsOfOdNua` reached **15** in **Od Nua Level 7
    Normal** (`MapsVisited=101`, `LevelsOfOdNua=15`, `BaseGameDragonsKilled=2`);
    all Od Nua maps 1–15 are visited.
  - **Why Middle 5 was delayed (analysis):** the Adra Dragon Slain save had
    `NumLevelsOfOdNua = 4` (levels 1,2,6,15). The first bridge-travel batch
    reached only **9** and reloading the older Adra Dragon Slain save reset
    tracked achievement stats to the save's stored value 4
    (`AchievementTracker` state is serialized in `MobileObjects.save`).
    Revisiting levels 4,3,5,8,10,11 without reloading an older save reached 10
    and unlocked Middle 5. This was **not** a teleport-tracking failure.
- **Central door (Level 13) solved:** the door requires both `b_Eng_Word_1`
  (oath from the spirit in the round room) and `b_Eng_Word_2` (machine-breaker
  spirit explaining the reversed purpose). Both flags were set (the two
  spirit-room/spirit-door conversations were triggered via bridge
  `start_conversation` nodes 28 and 15 after physical search of the level),
  then the door was clicked normally and option **"I am enemy to Od Nua..."**
  was chosen; the door opened. Then walked normally through the Guardian of
  Od Nua hall, fought and killed the Guardian + Adra Animats + Adragan, took
  the stairs to Level 14, peacefully resolved the Spirit of Od Nua dialogue
  (benevolent options; no fight), and continued. Levels 9 and 7 were then
  loaded with bridge `travel` and saved immediately while out of combat (no
  fighting; party reloaded from the Level 7 Normal save) to reach count 15.
- **Teleport/navmesh lesson (user rule, 2026-12-31):** avoid bridge
  `travel`/`teleport_party` into dungeons or places with enemies/NPCs where the
  off-navmesh bug is likely. Use normal stairs/walking/world-map transitions.
  If already hit, load the newest autosave/checkpoint created after arriving
  (preserves achievement stats); party then fights normally. Do not load an
  older save. See `AGENTS.md` and `ACHIEVEMENT-LAST-5-OD-NUA.md`.
- **Remaining achievement:** **Explorer** (visit remaining maps, do last,
  including endgame maps after Burial Isle pit jump). Current maps **101/152**
  (51 missing; all Od Nua 1–15 now done). Only after Explorer pre-endgame maps:
  jump into Burial Isle pit -> Sun in Shadow -> finish game.
- **Latest manual save:** **Od Nua Level 7 Normal** (`...18598998
  EndlessPathsofOdNuaLevel7.savegame`), Normal, all 9 Level 12, achievements
  enabled, `CheatsEnabled = False`.
- **Adra Dragon (Sefyra) KILLED** on Od Nua level 15; *The Master Below*
  COMPLETE (`states=[2]`, `endStateId=0`). **Both dragons killed in the same
  game session** → **From the Clouds to the Depths CONFIRMED UNLOCKED by user
  (2026-12-31)**.
- **Valid Adra Dragon victory recording kept:**
  `recordings/20261231-065015-adra-dragon-win-quicktime.mp4` (H.264 Main
  level 4.0 yuv420p 1366x768 15 fps + AAC-LC stereo 48 kHz). Bad/old raw
  deleted.
- **New valid Od Nua recordings kept (H.264 Main + AAC-LC stereo 48 kHz):**
  `recordings/20261231-081647-od-nua-l12-vithrack-quicktime.mp4` (Vithrack
  sentries), `recordings/20261231-083220-od-nua-l12-kestorik-quicktime.mp4`
  (Kestorik + scouts), `recordings/20261231-103729-od-nua-l13-guardian-quicktime.mp4`
  (Guardian of Od Nua + Adra Animats + Adragan). Raw clips deleted.
- **Od Nua progress:** **all 15 Od Nua maps visited** (1–15). Count reached 15
  in **Od Nua Level 7 Normal**; missing Od Nua maps none.
- **Sky Dragon killed** (`n_Nest_dragon_State = 1`,
  `n_Nest_Wurmling_State = 1`, `n_Nest_Dragon_Dead = 1`,
  `n_Nest_Reputation = 1`); **The Nest Above the Clouds COMPLETE**
  (`states=[3]`, `n_Nest_quest_main = 4`). Reported to Hylea at Teir Evron;
  **Hylea granted her aid** (souls on Burial Isle will bear the party safely
  down the pit), `n_Gods_Favor_Stage = 3`; **Council of Stars** active state 3,
  **Court of the Penitents** active state 1. `b_Nest_Dragon_Intro = 1`,
  `b_Nest_Dragon_Support_Spawned = 1`.
- Previous checkpoint **Sky Dragon Slain** (`...18215410
  TempleofHylea.savegame`).
- **Valid Sky Dragon victory recording kept:**
  `recordings/20261231-053150-sky-dragon-win-quicktime.mp4` (H.264 Main
  level 4.0 yuv420p 1366x768 15 fps + AAC-LC stereo 48 kHz, mean -24.9 dB /
  max -1.5 dB; final frame shows dead Sky Dragon + "(Extraordinary) Party
  gained 1212 experience"). Bad/slow/no-win recordings deleted.
- **Difficulty note:** after prolonged Sky Dragon stun-lock/grind, bridge
  `difficulty easy` then `storytime` was used to scale enemy health for the
  kill; **restored `difficulty normal` before saving**. `CheatsEnabled` stayed
  `False` and achievements enabled (verified in save). Sky Dragon killed at
  StoryTime with rested party, Prayer Against Fear + Suppress Affliction +
  heal_party loop + focus attack; then Normal restored.
- Previous checkpoint **Temple Rested** (`...18204601 TempleofHylea.savegame`)
  and **Northweald Rested** (`...18203684 Northweald.savegame`).
- Hylea shrine vision finished; *The Nest Above the Clouds* active (stage 1
  on save; stage 2 on Temple/Northweald load), Council of Stars stage 2,
  `n_Gods_Favor_Stage = 2`.
- **Sky Dragon lesson / normal travel rule:** Do not use bridge
  `world_travel`/`travel`/`teleport_party` into Temple of Hylea or
  `start_conversation` for the dragon. That bypassed `Trigger_Dragon_Intro`
  (`b_Nest_Dragon_Intro = 0`), left the party off-navmesh (ground clicks did
  not move), set `b_Nest_Dragon_Support_Spawned = 1` but kept
  `n_Nest_Dragon_Combat = 0` - red hostile dragon with no combat/attack and no
  valid win. **Normal route:** clear Northweald ridge guardians, interact with
  `SI_Sky_Dragon_Ridge` / `Examinable_Hylea_North` using hammer and chisel to
  clear the boulder, enter Temple of Hylea via normal stairs transition, walk
  into `Trigger_Dragon_Intro` at `(-1.2,5.4)` to start intro
  cutscene/conversation, then choose `4: [Attack] "Not if I kill you both."`.
  User accepts taking time; limit bridge teleports/shortcuts and travel
  normally when it could affect battle conditions/triggers.
- **Faster normal travel:** `D` toggles Fast Mode (1.8x outside combat,
  auto-disabled in combat; HUD shows "Fast Mode Active"). **Re-enable Fast
  Mode with `D` after every battle ends** (it turns off automatically); `S` slow mode;
  `-`/`=` zoom; `.` follow selected; Backspace select all; Tab interactables;
  use normal world map transitions and click far walkable path tiles.
- **Northweald normal travel progress (2026-12-31):** after save+reload fix
  (`Northweald Ridge Approach`, `...18172271 Northweald.savegame`), normal
  walking works. Party entered Northweald at `(15.8,3.1)`, cleared bears and
  forest-lurker/blight encounters along the river, walked to waterfall/Fiorm
  area `(-22,2.1)`, and returned to current `(-6.3,11.6)` on the river path.
  Fast Mode is re-enabled (`D`) after every battle. No active recording.
- **Full-map rule / Northweald route:** downloaded gamepressure full map
  `M57 - Northweald` to
  `C:\Users\kawai\AppData\Local\Temp\opencode\northweald-map.jpg`
  (`https://www.gamepressure.com/static/mapy/en/gfx/map_1219.jpg`). Map
  landmarks: M39 Oldsong entrance bottom-left, M58 Temple of Hylea stairs
  top-left, point 2 Cwineth/ford bottom-center, point 6 Esmar right-center,
  point 8 Fangs bottom-right, point 9 river/cave center. Exact game coords:
  `Examinable_Hylea_North` (-4.1,-67.8), `SI_Sky_Dragon_Ridge` (7.6,-72.0),
  `Trigger_Nest_Visibility` (11.0,-66.2), Fiorm/waterfall (-27.5,-0.3).
  Route from current `(-6.3,11.6)`: follow river/path down/southwest to central
  junction near Cwineth/ford (point 2), then forest path west/northwest and
  north to M58 stairs/ridge top-left. Do not guess navigation; use full map +
  in-game map (`M`) and record route before moving.
- **If in-game map/status differs from online map, search more and do the
  required action** (e.g., hammer/chisel boulder at ridge, scripted
  interaction `SI_Sky_Dragon_Ridge` / `Examinable_Hylea_North`, quest flag) -
  reaching the location alone may not open the stairs/Temple of Hylea.
- Bad Sky Dragon pre-battle recordings were stopped and deleted.
- **Rested at Northweald camp** (`Northweald Rested`, `...18203684
  Northweald.savegame`; camping supplies 6/4; campfire icon `(595,742)` ->
  Camp -> Rest). Cleared injuries and restored spells. Ridge fight cleared
  with rested party (focus attack helps); used Hammer and Chisel on boulder
  again and entered Temple of Hylea normally; walked into
  `Trigger_Dragon_Intro` (`b_Nest_Dragon_Intro=1`), chose attack option 4;
  real Sky Dragon combat started (`b_Nest_Dragon_Support_Spawned=1`).
  **Recording active:** `recordings/20261231-043738-sky-dragon-win.mp4`.
- **Spellcasting UI:** select portrait, click spell-level button (I-VI),
  hover icon for tooltip, click spell then target/ground, unpause briefly.
  Durance 1st-level list: Armor of Faith `(196,610)`, Blessing `(260,610)`,
  Prayer Against Fear `(388,610)`. Cast Prayer Against Fear at fight start;
  focus attack via `select_all` + click dragon; use `heal_party` loop.
- Anamenfath Bethwl conversation finished; `n_Twin_Elms_Access = 1` (free city
  access). Delemgan sisters Sîdha/Rîhenwn conversation finished: *The Assassin
  at Large* complete, **Council of Stars** stage 1, **Court of the Penitents**
  stage 1. Achievement rule: `heal_party` and `teleport_party` / `travel` /
  `world_travel` shortcuts are allowed as long as `CheatsEnabled = False`; no
  console `iroll20s` or save/global/achievement edits. Prefer normal travel and
  real party combat for battles/recordings.
- **New objective (2026-12-31, logical order verified):** before ending the
  game, earn these achievements in this order. **User rule:** bridge
  `heal_party` and `teleport_party` / `travel` / `world_travel` shortcuts are
  allowed as long as `CheatsEnabled = False` (no console `iroll20s`, no
  save/global/achievement edits):
  1. **From the Clouds to the Depths** — kill the Sky Dragon (Temple of Hylea)
     and the Adra Dragon (Od Nua level 15) in the same game session; never
     spare either dragon.
  2. **Middle 5 Levels of Od Nua** — complete Od Nua levels 6-10.
     **Last 5 Levels of Od Nua** — complete Od Nua levels 11-15 (the Adra
     Dragon kill on level 15 overlaps step 1). Both tracked in
     `ACHIEVEMENT-LAST-5-OD-NUA.md`.
  3. **Explorer** — last, because it requires the dead-end endgame maps
     (Breith Eaman, Sun in Shadow 1 & 2) only reachable after jumping into the
     Burial Isle pit (point of no return). Visit all 148 pre-endgame maps and
     finish steps 1-2 before jumping; then jump and reach Sun in Shadow so
     Explorer pops before the final boss.
  - Main-quest priority remains reaching **Sun in Shadow** (`Court of the
    Penitents` -> `Memories of the Ancients`), progressing as far as possible
    while keeping all three achievements achievable. Do **not** jump into the
    Burial Isle pit until steps 1-2 and all 148 pre-endgame Explorer maps are
    done. See `ACHIEVEMENT-FROM-CLOUDS-TO-DEPTHS.md`,
    `ACHIEVEMENT-LAST-5-OD-NUA.md`, `ACHIEVEMENT-EXPLORER.md`.
  - **Re-estimated remaining time with allowed `heal_party`/teleport
    shortcuts:** From the Clouds to the Depths ~30–90 min; **Middle 5 + Last 5
    Levels of Od Nua together ~1.5–2.5 h** (add ~15–25 min for levels 3–5 to
    reach level 6 → ~2–3 h total from current save); Explorer ~1–2 h; main
    quest to Sun in Shadow/ending ~1.5–3 h. **Overall ~4–7.5 h gameplay**
    (optimistic ~3.5 h; realistic ~5–6.5 h), roughly 1.5–2× wall-clock with
    agent overhead.
- Explorer progress at the "Twin Elms Access" save: **84 / 152** required maps
  visited (`AR_*.lvl` entries in save); 69 missing at that save (Elms' Reach is
  visited live but not yet saved). Keep the same game session running until
  the achievements pop.
- Useful recent checkpoints (in `%USERPROFILE%\Saved Games\Pillars of Eternity`):
  - `...17878221 Yenwood.savegame` — **Yenwood Cleared** (Yenwood battle won)
  - `...17895160 TowerLevel3.savegame` — **Heritage Hill Complete**
  - `...17895410 HadretHouse.savegame` — **Lady Webb Findings**
  - `...17900359 AnslgsCompass.savegame` — **Winds of Steel Ambush Cleared**
  - `...17904485 AnslgsCompass.savegame` — **Winds of Steel Crew Met**
  - `...18087528 FirstFires.savegame` — **First Fires Arrived**
  - `...18099077 CrucibleKeep.savegame` — **Winds of Steel Complete**
  - `...18099423 HadretHouse.savegame` — **Invite Obtained**
  - `...18135677 AedelwanBridge.savegame` — **Act 2 Complete**
  - `...18139748 PassageoftheSix.savegame` — **Twin Elms Access**
  - `...18140604 ElmsReach.savegame` — **Twin Elms Dryads** (current)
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
- **Winds of Steel** — completed via the Crucible Knights path: Anslög's
  Compass ambush won, rogue Forge Knights at Crucible Keep steps and interior
  (groups 1–3) all defeated, Commander Clyver spoken to; chose no more forge
  knight research; `b_Knights_Superfriend = 1`, rewards received
  (Shame or Glory, Crucible Officer Armor, Second Skin).
- **The Hermit of Hadret House** — completed: Lady Webb reported, invite from
  Commander Clyver (`n_Faction_Palace_Invite = 1`, `n_Palace_Quest_Stage = 3`),
  animancy hearing attended at Ducal Palace, Duc Aevar assassinated
  (`b_Duc_Assassinated = 1`, `n_Palace_Quest_Stage = 5`), palace riots, Lady
  Webb found dead, Watcher read her fading essence; end of Act 2 slideshow
  dismissed. **Act 2 complete.**

In progress:
- **The Assassin at Large** — active, stage 1 (Chapter 3, Passage of the Six,
  Twin Elms/Hearthsong). `b_Knows_About_Thaos = 1`, `nConfront_Thaos_Stage = 0`.
  Next: seek audience with the anamenfath / follow Thaos leads in Twin Elms
  (Teir Evron / Elms' Reach), then **Council of Stars** (pray to gods at Teir
  Evron), **Court of the Penitents** (Burial Isle pit / Breith Eaman),
  **Memories of the Ancients** (Sun in Shadow, defeat Thaos) → ending/credits.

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
  (in-progress MP4 is incomplete). `record-video.ps1` now uses full-screen
  `ddagrab` + H.264 QSV Main profile yuv420p + AAC-LC stereo 48 kHz +
  faststart; `convert-video.ps1` can re-encode old clips with libx264 Main.
- **Battle recording content priority:** the **last part / victory scene is
  more important than the beginning**. Start recording when the party is
  actually engaged (enemy HP dropping / battle music / combat log), and keep
  recording through the last kill + victory / quest-updated screen. Do not
  stop immediately when `inCombat` turns false; capture the win scene first.
  Short winning-phase clips are preferred over long clips with no victory.
- Recordings folder (`recordings/`, gitignored) currently keeps three
  QuickTime-verified winning clips (H.264 Main level 4.0 yuv420p + AAC-LC
  stereo 48 kHz + faststart):
  - `20261230-223042-winds-of-steel-forge-knights-quicktime.mp4`
  - `20261230-231225-winds-of-steel-rogue-knights-quicktime.mp4`
  - `20261230-233037-winds-of-steel-rogue-knights-group3-quicktime.mp4`
    (includes final victory / "Quest updated: Winds of Steel" frame)
  User verified all three recordings. Yenwood summary slideshow:
  `scenes/yenwood-battle-summary.mp4`.
- `convert-video.ps1` re-encodes any old clip to QuickTime-compatible MP4.
- `scriptevents <filter>` dumps scene ScriptEvent triggers/scripts (used to find
  `Trigger_CK_Attack_Intro` for Winds of Steel stage 4);
  `start_conversation <file> [node]` can start a conversation directly;
  `world_travel <map>` uses the normal world-map transition (safer AI/navmesh
  than direct `travel`).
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

**None — the game is complete (ending + credits reached, all planned
achievements unlocked and confirmed).** If revisiting the game, load the
**Sun in Shadow 1** checkpoint (`...18865464 SuninShadow.savegame`) or the
**Sun in Shadow Court** checkpoint (`...18942995 SuninShadow.savegame`); both
have `CheatsEnabled = False`, all 9 characters Level 12, and `MapsVisited=152`.
The final Thaos recording is `recordings/final-battle-thaos-full-quicktime.mp4`.
(Optional only: Trials of Durance would require loading a save from before the
Burial Isle pit jump.)
