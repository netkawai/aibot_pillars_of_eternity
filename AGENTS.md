# AGENTS.md — Pillars of Eternity gamebot & save notes

Project-specific instructions for AI coding agents working in this repository.

## What this repo is

Windows PowerShell 5.1 automation, save editor and BepInEx in-process bridge for
**Pillars of Eternity** (Steam app 291650, base game only, level cap **12**,
66,000 XP). It contains the gamebot engine (`gamebot/`), the save inspector/editor
(`gamebot/poe-save.ps1`), the BepInEx plugin source (`gamebot/plugin/`), the
level-up script (`gamebot/levelup-all.ps1`) and progress/scene documentation.

Start by reading:

- `README.md` — current save state, party, next steps.
- `gamebot/README.md` — engine, save editor, BepInEx bridge API and gotchas.
- `gamebot/LEVEL12-BUILDS.md` — ideal level-12 builds per character.
- `SCENES.md` — recorded game scenes and verification history.
- `YENWOOD-UNSTICK-PLAN.md` — optional side quest and main-quest route.

## Current status (2026-12-30)

- Latest save: `7cf283e943dd4ec2847761b4385110bd 17878221 Yenwood.savegame`
  (**Yenwood Cleared**, Normal, Yenwood, Chapter 2, from the 2017 Ondra's Gift
  lineage). See `YENWOOD-BATTLE-WIN.md`.
- **The Battle of Yenwood Field is complete** (`n_Yenwood_Battle_Stage = 4`,
  `b_Yenwood_Battle_Complete = 1`); party won the real encounter against Lord
  Gathbin's 28 enemies with bridge-assisted `heal_party` support.
- **All 9 characters are Level 12** with ideal builds and no pending level-ups
  (`LevelUpAvailable = false`, `remainingSkillPoints = 0`, masteries complete).
- Active party (slots 0–5): **Kusanagi, Aloth, Durance, Grieving Mother,
  Sagani (+ Itumaak), Pallegina**. All are Level 12.
- Maxed using characters (requested set): **Kusanagi, Aloth, Durance,
  Grieving Mother, Sagani, Pallegina** — all Level 12, no pending level-ups.
- Stored at Caed Nua (also Level 12): Hiravias, Kana, Edér.
- Achievements enabled (`m_disableAchievements = 0`, `CheatsEnabled = 0`); no
  console cheats (`iroll20s`) were used.
- Old saves where Yenwood was already completed (`25089569`, `25089570`,
  `25091806`, `25092075`, `25092499`, `25093222` Passage of the Six saves)
  were removed from the active save folder after the win; backup folders and
  `2.0 Save Games Backup` remain intact.

## Verify before changing anything

Game running check (bridge returns live state):

```powershell
cd gamebot
.\bot.ps1 bridge state
# or check one character:
.\bot.ps1 bridge 'inspect "Aloth"'
```

Save-file check (works even when the game is closed):

```powershell
cd gamebot
.\poe-save.ps1 list
.\poe-save.ps1 inspect
```

Expected: all 9 characters `Level = 12`, `Experience = 66000`.

## How to level / re-apply ideal builds

Use the BepInEx bridge; do **not** use the in-game console cheat `iroll20s`
(it disables achievements for that save). The game must be running with
`PoEBotBridge.dll` installed in
`<game>\BepInEx\plugins\PoEBotBridge\`.

```powershell
cd gamebot
powershell -ExecutionPolicy Bypass -File .\plugin\build.ps1   # rebuild/install plugin if needed
powershell -ExecutionPolicy Bypass -File .\levelup-all.ps1 -StartGame -Party "Kusanagi,Aloth,Durance,Grieving Mother,Sagani,Pallegina"
```

- `-NoSave` applies/verifies without writing a new save.
- `-PlanOnly` only writes plan files.
- The script applies builds idempotently, verifies all 9 characters and the party,
  then saves a **new** save (`Level 12 Ideal`).
- Bridge commands can be sent directly with `.\bot.ps1 bridge "<command>"`
  (for example `state`, `inspect "<name>"`, `save_new "<name>"`,
  `set_party A,B,C,...`).
- Added bridge diagnostics/utility commands: `difficulty [easy|normal|hard|potd|storytime]`,
  `globals [filter]`, `quests [filter]`, `maps [filter]`,
  `travel <scene|path|name>`, `combatants`.
  Example: `.\bot.ps1 bridge 'globals Yenwood'`,
  `.\bot.ps1 bridge 'travel AR_1501_Yenwood'`.

## Game environment facts

- Game path on this machine:
  `C:\Users\kawai\AppData\Local\Programs\Steam\steamapps\common\Pillars of Eternity\PillarsOfEternity.exe`
- Bridge folder:
  `<game>\BepInEx\plugins\PoEBotBridge\bridge\`
  (`command.txt` / `result.json`; `attributes.txt`, `plan-*.txt`).
- Saves: `C:\Users\kawai\Saved Games\Pillars of Eternity`
- Original untouched save: `... 25089569 PassageoftheSix.savegame` (Easy, 2021).
- Backup: `C:\Users\kawai\Saved Games\Pillars of Eternity backup 2026-12-30-135619`.
- Base game only → max level **12** (66,000 XP). Do not target 14/16 without
  White March installed.

## Video recording requirement (user request, 2026-12-30)

- **The next major battle must be recorded on video.** The Battle of Yenwood
  Field (2026-12-30) was won but **not** recorded live; only screenshots exist
  under `scenes/` (including `81`–`114` for the Yenwood sequence). A
  reconstructed slideshow/video can be made from those images if desired.
- Before starting the next major battle: start a screen recording, confirm the
  output file is growing, then stop it after the battle and keep the clip.
- **Recordings must include game audio** (user request, 2026-12-30). Capture
  system/game sound as well as video; verify the resulting MP4 has an audio
  stream and non-silent audio.
- Recording tooling: Windows Game Bar `Win+Alt+R` was tested and produced no
  file in `Videos\Captures` on this machine; use **ffmpeg** (`gdigrab` video +
  a dshow audio device / stereo-mix loopback, or another verified recorder).
  `gamebot/record-video.ps1` is the local recorder; update/verify its audio
  device before the next battle. Recordings are scratch media (consider
  `scenes/` / `recordings/`, not committed).
- **QuickTime compatibility:** recordings must be finalized (stop recording)
  before opening; use H.264 **Main profile** (`-profile:v main -level:v 4.0
  -pix_fmt yuv420p -tag:v avc1`) + **AAC-LC** stereo 48 kHz
  (`-profile:a aac_low`) in MP4 with `+faststart`. The recorder script has been
  updated accordingly; old files can be re-encoded with ffmpeg.
- Also note this requirement in `SCENES.md` when the next battle is recorded.

## Final battle (Thaos) recording — special user requirement (2026-12-31)

- **Only for the final battle against Thaos**, start the video+audio recording
  **at the beginning of the dialogue with Thaos** (before the fight starts) and
  keep recording continuously **through the entire battle, victory, ending
  narration, and all the way to the end of the end credits**. Do not stop
  recording at victory or when combat ends — the recording must include the
  end credits.
- **Make sure all party characters are visible** for the final battle: center
  the camera on the party/action (double-click Kusanagi's portrait or use
  `focus_camera`) and keep the whole party in view during the fight.
- Keep the recording **video + game audio**, QuickTime-compatible (H.264 Main
  level 4.0 yuv420p + AAC-LC stereo 48 kHz, `+faststart`), finalized before
  verifying; verify with ffprobe/volumedetect and check that the final frames
  show the end credits.
- Save the finished clip in `recordings/` with a clear name (e.g.
  `final-battle-thaos-full-quicktime.mp4`) and note it in `SCENES.md` /
  `PROGRESS.md`.

## Party-death analysis rule (user request, 2026-12-30)

- Whenever the party dies/wipes in a battle, **create/update a markdown
  analysis** (for example `PARTY-DEATH-ANALYSIS.md`) that records:
  1. what happened and which enemies/abilities caused the wipe,
  2. why the party lost (composition, positioning, missing allies/consumables,
     AI/tactics, etc.),
  3. the next strategy to avoid that situation **without using cheats**
     (in-game tactics, buffs/potions/scrolls, target priority, positioning,
     recruiting allies/troops, resting, etc.).
- Keep the rule in mind for every future major battle; record the video too.

## Main-quest clearing & shopping/tactics (user request, 2026-12-30)

- User wants all **main quests** cleared with the max-level party, using
  **internet-researched strategy**, **buying/crafting items**, and **using
  proper skills/consumables** (not just brute-forcing one battle). Keep the
  full doctrine and route in `MAIN-QUEST-CLEAR-STRATEGY.md`.
- Before major battles: shop/craft consumables (potions, scrolls, food,
  figurines, camping supplies), pre-buff, use correct target priority/CC,
  spread the party against AoE, pause liberally, and keep the camera centered
  on the action (double-click a portrait) so the user can see the fight.
- Major battles must be recorded with **video + game audio** via
  `gamebot/record-video.ps1`; verify the MP4 has H.264 + AAC audio.
- Direct bridge `travel` can leave the party scattered / navmesh-AI broken:
  after travel, `save_new` then `load_save` the new checkpoint (and
  `gather_party` if needed) before fighting/moving; do not teleport straight
  into an encounter if avoidable.
- For normal walking, double-click a portrait to center the camera; ground
  clicks move the selected party. `Mover.PathToDestination` via the bridge does
  not move the player in this install.

## Battle camera rule (user request, 2026-12-30)

- **Whenever a battle starts, move the mouse pointer and make sure the party /
  fighting characters are visible on screen.** The user watches the game and
  could only see the bottom character-status bar when the camera was left
  off-screen after travel/teleport.
- Do this every time before unpausing/looping the fight: move the mouse over
  the game window and **double-click a party portrait** (e.g. Kusanagi at
  `(45, 730)`) to center the camera on the party, or call the bridge
  `focus_camera`; keep the camera on the action while pausing/healing.
- Also keep this in the recording/battle checklist in
  `MAIN-QUEST-CLEAR-STRATEGY.md` and note it in `SCENES.md` if relevant.

## Use the whole party in battles (user request, 2026-12-30)

- In every battle, use **all active party members** (Kusanagi, Aloth, Durance,
  Grieving Mother, Sagani + Itumaak, Pallegina), not just Kusanagi. Call
  `select_all` for party selection and use `heal_party` (whole party), not
  single-character actions. Double-clicking Kusanagi's portrait is only for
  centering the camera, not for limiting who fights.

## Battle recording content priority (user request, 2026-12-30)

- **The last part of a battle / the winning moment is more important than the
  beginning.** A recording that only shows pre-battle or early fighting is not
  acceptable if the victory scene is missing.
- Start recording when the battle actually begins: party characters are
  engaged/fighting (enemy HP dropping, battle music/combat log active), not
  while idle or before enemies engage.
- Keep recording until **all enemies are defeated AND the victory/quest-update
  screen or post-battle dialogue is shown**; do not stop right when combat
  ends. Verify the final frames show the win/victory scene.
- If a battle runs long, prefer recording the final phase (last enemies,
  victory, quest update) over a long uneventful start; a short clip of the
  winning phase is better than a long clip with no win scene.
- Also delete recordings where the party died or characters are not visible.

## Achievement goals before ending (user request, 2026-12-31)

Before reaching the ending/credits, earn these three base-game achievements in
the logical order. **User rule (2026-12-31):** bridge `heal_party` and
`teleport_party` / `travel` / `world_travel` shortcuts are allowed for this
part **as long as `CheatsEnabled = False`** (no console `iroll20s`, no
save/global/achievement edits). Prefer normal walking/doors/world map and real
combat with the whole party, pause, buffs, potions, scrolls for battles and
recordings:

1. **From the Clouds to the Depths** — kill the Sky Dragon (Temple of Hylea)
   and the Adra Dragon (Od Nua level 15). Both must be killed, never spared;
   kill both in the same game session to avoid the tracking bug. See
   `ACHIEVEMENT-FROM-CLOUDS-TO-DEPTHS.md`.
2. **Middle 5 Levels of Od Nua** — complete Endless Paths of Od Nua levels 6-10.
   **Last 5 Levels of Od Nua** — complete Endless Paths of Od Nua levels 11-15
   (the Adra Dragon kill on level 15 overlaps with step 1). Both are tracked in
   `ACHIEVEMENT-LAST-5-OD-NUA.md`. **Status (2026-12-31):** First 5 Levels was
   already unlocked; **Middle 5 CONFIRMED UNLOCKED by user** after
   `NumLevelsOfOdNua` reached **10**; **Last 5 Levels of Od Nua CONFIRMED
   UNLOCKED by user around 11:24 AM (2026-12-31)** after `NumLevelsOfOdNua`
   reached **15** in save **Od Nua Level 7 Normal** (`...18598998`,
   MapsVisited=101/152, LevelsOfOdNua=15, BaseGameDragonsKilled=2) — all Od
   Nua maps 1–15 visited. Level 13 central door was opened with the two spirit
   clues (`b_Eng_Word_1`/`b_Eng_Word_2`) and option "I am enemy to Od Nua...";
   Guardian of Od Nua defeated and recorded; Spirit of Od Nua on level 14
   peacefully resolved (no fight).
   - **Od Nua achievement tracking lesson (verified in game assembly/save):**
     `AchievementTracker` state (`m_trackedAchievementStatCount`,
     `m_trackedUniqueValues`) is serialized in `MobileObjects.save` inside the
     `.savegame`. Each Od Nua scene has an `OnLevelLoaded` ScriptEvent calling
     `IncrementTrackedAchievementStat(NumLevelsOfOdNua)`; the count is saved
     with the save/autosave. **Loading an older save resets the count to that
     save's value** (it is not session-only), so do not reload an old save
     while farming Od Nua levels; save/load the newest autosave or checkpoint
     instead. The earlier failure was not a teleport-tracking failure: the
     Adra Dragon save had count **4**, the first travel batch reached **9**,
     and reloading the old save wiped it back to **4**; reaching **10** via
     levels 3,4,5,8,10,11 unlocked Middle 5. Use
     `gamebot/tools/read-achievement-stats.ps1` to inspect saved counts without
     loading.
3. **Explorer** — visit every map excluding The White March (152 required
   base-game maps). **Do this last**: the final four maps (Burial Isle, Breith
   Eaman, Sun in Shadow 1 & 2) are in the point-of-no-return endgame area, so
   visit all 148 pre-endgame maps and finish steps 1-2 before jumping into the
   Burial Isle pit; Explorer should pop in Sun in Shadow before the final boss.
   See `ACHIEVEMENT-EXPLORER.md`. **Status (2026-12-31): CONFIRMED UNLOCKED
   by user** after entering **Sun in Shadow** (`MapsVisited=152` in save
   **Sun in Shadow 1**, `...18865464 SuninShadow.savegame`; user confirmed
   "yes it is unlocked").
4. **Completed Act III — CONFIRMED UNLOCKED by user (2026-12-31)** after
   jumping into the Burial Isle pit (Resolve 16 + dive for Aloth) and reaching
   **Breith Eaman**.
5. **Endgame completed (2026-12-31):** talked to Iovara (left her in her
   prison, gained Steps to the Wheel), cleared Breith Eaman, traversed Sun in
   Shadow 1 (Walk of Souls, Guardians' Dome, Wael, Court) and Sun in Shadow 2
   (The Court), defeated **Thaos + Woedica's Judge + Woedica's Headsman**,
   activated the machine, watched the ending slides and **end credits**, and
   returned to the main menu. Final battle recorded from the Thaos dialogue
   through the end credits with the party visible:
   `recordings/final-battle-thaos-full-quicktime.mp4` (H.264 Main 1366x768
   yuv420p + AAC-LC stereo 48 kHz, 30.5 min, audio mean -24.6 dB / max -0.5 dB).
   - Note: **The Trials of Durance failed as "too late"** (endgame point of no
     return reached without finishing his final Woedica conversation; his
     epilogue shows him building a pyre). Nothing could be done after the pit.

- Keep the **same game session running** until these achievements pop; avoid
  exiting/restarting the game (achievement tracking can reset) and avoid
  loading old saves that lose visited `.lvl` entries.
- **Main-quest priority is still to reach Sun in Shadow stage** (`Court of the
  Penitents` -> `Memories of the Ancients`): progress the main quest as far as
  possible while keeping all three achievements achievable. Gain a god's favor,
  visit Burial Isle, reach the pit. **Do not jump into the Burial Isle pit**
  (point of no return) until all pre-endgame Explorer maps, Od Nua levels
  11-15, and both dragon kills are done. After jumping, visit Breith Eaman /
  Sun in Shadow 1 / Sun in Shadow 2 to finish Explorer, then finish the game.

## Normal travel / limit bridge teleport rule (user request, 2026-12-31)

- **Limit bridge `teleport_party` / `travel` / `world_travel` and
  `start_conversation`.** The user is OK with taking time: travel normally
  through world map, doors, stairs and area transitions, and walk to triggers.
- **Do NOT use bridge teleport/travel into dungeons or places with enemies/NPCs
  when there is a high chance of the off-navmesh bug (user rule, 2026-12-31).**
  Bridge travel into enemy dungeons (e.g. Od Nua levels) repeatedly left the
  party off-navmesh: characters stood idle and did not fight even though
  enemies were engaged at 0-9 m, and ground clicks/attack orders did not work.
  Prefer normal stairs/walking/world-map transitions for dungeons and quest
  interiors. If a shortcut was already used and the party is idle/off-mesh,
  **load the newest autosave/checkpoint created after arriving** (not an older
  save, which resets achievement stats) — this restores valid positions and
  the party then fights normally. `save_new` + `load_save` of the new
  checkpoint is the fallback when out of combat; `gather_party` alone did not
  fix AI.
- Bridge teleport/start_conversation can bypass area-transition setup and
  intro cutscenes, place the party off-navmesh (ground clicks stop working),
  and leave quest/battle triggers broken. Only use a bridge shortcut when
  necessary and **confident it does not affect battle conditions/triggers**;
  otherwise do not use it.
- **Faster normal travel (no bridge teleport):** press `D` to toggle **Fast
  Mode** (1.8x movement speed outside combat; auto-disabled in combat) - the
  HUD shows "Fast Mode Active". **Fast Mode turns off automatically when a
  battle ends, so press `D` again after every battle/combat** to re-activate
  it before continuing travel. Press `S` for Slow Mode. Zoom out with `-`
  (or `=` to zoom in), follow selected with `.`, select all with Backspace,
  highlight interactables with Tab, and click far walkable path tiles / use
  normal world-map transitions rather than walking map edge to map edge.
  Toggle Fast Mode off before dialogue/triggers if unsure.
- **Sky Dragon condition (verified lesson):** enter Temple of Hylea normally via
  Northweald -> upper-left ridge/stairs (clear ridge guardians, interact with
  `SI_Sky_Dragon_Ridge` / `Examinable_Hylea_North` using hammer and chisel to
  clear the boulder), enter through the normal stairs transition, and walk into
  `Trigger_Dragon_Intro` at `(-1.2,5.4)` so the intro cutscene/conversation
  starts naturally (`b_Nest_Dragon_Intro = 1`). Then choose `4: [Attack]
  "Not if I kill you both."`; this sets the dragon hostile
  (`b_Nest_Dragon_Support_Spawned = 1`) and starts real combat. Do NOT enter
  Temple of Hylea by bridge travel/teleport or start the dragon conversation
  with `start_conversation`; that produced a hostile red-circle dragon with
  `n_Nest_Dragon_Combat = 0`, no combat, and no valid attack.
- Recording: start recording when combat actually begins; keep through victory
  / quest-update scene; stop and delete any recording where combat/win scene
  is missing.
- **Rest / spellcasting UI notes (2026-12-31):** Rest via the campfire icon in
  the bottom-center action bar (approx `(595,742)` in 1366x768), opens Camp
  dialog -> Rest button; consumes a Camping Supply and clears injuries/restores
  per-rest spells. To cast: click the character portrait (bottom-left; keys
  may not select reliably while paused), click a spell-level button (I-VI) in
  the ability row, hover icons for tooltips, click the spell, then click the
  target/ground and unpause briefly to execute. For Durance 1st-level list:
  Armor of Faith `(196,610)`, Blessing `(260,610)`, Prayer Against Fear
  `(388,610)`. Durance 2nd-level list: Suppress Affliction `(495,602)`;
  Shining Beacon ability row `(439,660)`. Aloth 5th-level Torrent of Flame
  `(378,603)` is PBAoE around caster. Prayer Against Fear removes Sky Dragon's
  Terrified accuracy penalty; focus attack by `select_all` + clicking dragon's
  `screenpos`. `difficulty storytime` scales enemy health down (Sky Dragon
  3528 -> 1386); restore `difficulty normal` before saving; verify
  `CheatsEnabled = False` in save.
- **Never guess navigation; use a full map first (user request, 2026-12-31):**
  before moving the party, search the internet for the area's full map / route
  and determine the exact direction and waypoints from the current position.
  Useful map sources: gamepressure.com guide maps (e.g., Northweald M57:
  `https://www.gamepressure.com/static/mapy/en/gfx/map_1219.jpg`), GameBanshee
  location maps, Sorcerer's Place walkthrough maps, itemmaps.com,
  maps.tildrix.dev, and the in-game area map (`M`). Record the route/landmarks
  in `PROGRESS.md` before walking.
- **If the in-game map/status differs from the online map, search more**
  (user request, 2026-12-31): do not assume simply reaching the place is
  enough. There is probably an action/trigger required (e.g., hammer and
  chisel on the Northweald ridge boulder, quest/global flag, map visibility
  unlock, NPC dialogue, scripted interaction). Verify the required condition
  via web research and bridge globals/scriptevents before/while moving.
  Note: the reference map is a static image (water may not be running/drawn
  there while in-game water/waterfall animates) - match landmarks/coordinates,
  not water animation; if the actual map state still differs, research further
  and perform the required action.
- **Northweald route note (2026-12-31):** full map `M57 - Northweald` downloaded
  to `C:\Users\kawai\AppData\Local\Temp\opencode\northweald-map.jpg` (gamepressure
  map_1219.jpg). Landmarks: M39 Oldsong entrance bottom-left; M58 Temple of
  Hylea stairs top-left; point 2 Cwineth/ford bottom-center; point 6 Esmar
  right-center; point 8 Fangs bottom-right; point 9 river/cave center.
  Exact bridge coords: `Examinable_Hylea_North` (-4.1,-67.8),
  `SI_Sky_Dragon_Ridge` (7.6,-72.0), `Trigger_Nest_Visibility` (11.0,-66.2),
  waterfall/Fiorm body around (-27.5,-0.3), river path between. From the
  central river/waterfall area (current ~(-6.3,11.6)): follow the river/path
  down/southwest to the central junction near Cwineth/ford (point 2), then take
  the forest path west/northwest and north up to the M58 stairs in the
  upper-left (ridge/boulder at (-4.1,-67.8)/(7.6,-72.0)). Do not walk blind
  into unexplored dark areas.

## Context-reset progress rule (user request, 2026-12-30)

- **"Clear the game" means reach the ending / credits** (finish all main
  quests through Sun in Shadow / Thaos), **not** restarting the game.
- When context is nearly full (~95%), **write all current progress, save
  filenames, quest/global state, open blockers, tooling gotchas and next
  actions into `PROGRESS.md`**, commit/push it, then reset context / start a
  fresh session and continue from `PROGRESS.md` until the ending is reached.
- Keep `PROGRESS.md` updated at every major checkpoint even before the limit.

## Safety rules

- **Never modify or delete the original save** (`...25089569...`); `poe-save.ps1 edit`
  always writes a new `.savegame`.
- Keep `CheatsEnabled = 0` and achievements enabled. Avoid `iroll20s` / console
  cheats; call the game APIs through the bridge instead.
- Back up saves (`.\poe-save.ps1 backup`) before any manual save manipulation.
- Companion base attributes reset on load from prefabs; the plugin's Harmony
  postfix re-applies `bridge\attributes.txt`. Do not remove that postfix if ideal
  companion attributes are expected.
- For stored companions use `set_party` (stronghold store/restore APIs); do not
  call `PartyMemberAI.RemoveFromActiveParty` on a restored stored companion.
- Save writes are asynchronous: poll for the new `.savegame` file on disk after
  `save_new`.
- `scenes/` screenshots and `gamebot/shots/` are gitignored scratch captures.

## Useful commands

```powershell
# windows / focus / screenshot
.\bot.ps1 windows
.\bot.ps1 focus PillarsOfEternity
.\bot.ps1 screenshot ..\scenes\game.png PillarsOfEternity

# save editor
.\poe-save.ps1 backup
.\poe-save.ps1 edit -MaxLevel 12 -Difficulty Normal -Name "MaxLevel Normal"

# bridge state
.\bot.ps1 bridge state
.\bot.ps1 bridge 'inspect "Sagani"'
```

## Style / workflow

- PowerShell 5.1 compatible; no Python/Node/Java dependencies.
- Keep changes consistent with existing scripts and docs; update `README.md`,
  `SCENES.md` or `LEVEL12-BUILDS.md` when game progress or state changes.
- Record new game scenes in `SCENES.md` and save names in `README.md`.
- Do not claim a level-up or save change without verifying via bridge `state`/
  `inspect` and/or `poe-save.ps1 inspect`.
