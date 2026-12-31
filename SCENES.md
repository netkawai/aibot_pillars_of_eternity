# Game scene log (2026-12-30)

Running record of what was on screen when the game was started and the edited
save ("MaxLevel Normal") was loaded, captured with the `gamebot` engine
(`gamebot/bot.ps1`, screenshots in `scenes/`).

## State of play

- **Save loaded:** `MaxLevel Normal` (`...25089570 PassageoftheSix.savegame`),
  Chapter 3, **Passage of the Six** (Hearthsong), difficulty **Normal**.
- **Party status:** characters are at **66,000 XP** (level-12 cap) but their
  `Level` is still 8 (Durance 9) — every active portrait shows the golden **"+"**
  level-up prompt. **Not yet level 12** until the level-ups are taken in-game.
- **Achievements:** enabled (`m_disableAchievements = 0`, `CheatsEnabled = 0`).
- **Main quest:** *The Assassin at Large* — "Seek audience with the anamenfath in
  the Passage of the Six".
- **Pending side goal:** *The Battle of Yenwood Field* (see
  [`YENWOOD-UNSTICK-PLAN.md`](YENWOOD-UNSTICK-PLAN.md)).

## Scenes captured

| # | File | What it shows |
| --- | --- | --- |
| 1 | `scenes/01-main-menu.png` | First launch: Kickstarter "made possible by" splash screen |
| 2 | `scenes/02-main-menu.png` | Loading screen (loading tips, "LOADING...") while the main menu loads (slow first start) |
| 3 | `scenes/03-main-menu.png` | Same loading screen ~25 s later (first launch is slow on this machine, ~1–2 min) |
| 4 | `scenes/04-main-menu.png` | Desktop capture (OpenCode window in front, game behind) — not a clean game scene |
| 5 | `scenes/05-main-menu.png` | Game already **in-game** (Passage of the Six, windowed, bottom UI cut off by the taskbar; OpenCode popup visible) |
| 6 | `scenes/06-window-mode.png` | In-game, window mode 1296×807 at (35, −19): bottom party bar cut off by the taskbar |
| 7 | `scenes/07-game-printwindow.png` | Full game window captured with `PrintWindow` (works even when the window is covered): Passage of the Six, party in the Hearthsong passage, combat log "Pallegina activates Zealous Focus." |
| 7b | `scenes/07b-party-bar-zoom.png` | Zoom of the party bar: all six active portraits show the golden **"+"** level-up icon (six of the nine characters; every portrait has a pending level-up) |
| 8 | `scenes/08-bgkey-test.png` | Background `PostMessage` input test — inconclusive: the game window was minimized at that moment, only the title bar was captured |
| 9 | `scenes/09-focused.png` | Game window restored from the taskbar and focused via `SendInput` test script (in-game, Passage of the Six) |
| 10 | `scenes/10-console-open.png` | First `~` right after focus — not registered yet (game needs ~1 s after focus) |
| 11 | `scenes/11-console-closed.png` | Second `~` opened the console: "Press Enter to input a command." at top-left — **keyboard SendInput works** |
| 12 | `scenes/12-mouse-hover.png` | Cursor moved onto Kusanagi's portrait → tooltip "Kusanagi — Endurance: 175/175, Health: 875/875" — **mouse SendInput works** |
| 13 | `scenes/13-levelup-click.png` | Mouse click on the portrait's "+" while the console was open — no level-up screen (console was open; click missed the "+") |
| 14 | `scenes/14-console-closed.png` | `Esc` closed the console; game left clean, then minimized again |

## How it was captured (reproducible)

```powershell
cd pillars_of_eternity\gamebot
.\bot.ps1 windows
.\bot.ps1 focus PillarsOfEternity
.\bot.ps1 screenshot ..\scenes\06-window-mode.png PillarsOfEternity

# Occluded / background capture (no focus steal):
Import-Module .\GameBot.psm1 -Force -DisableNameChecking
Save-GBScreenshot -Path ..\scenes\07-game-printwindow.png -Process PillarsOfEternity -PrintWindow
```

## Input control test (SendInput)

- **Keyboard:** verified — `~` opened/closed the in-game console (scene 11).
- **Mouse:** verified — moving the cursor over a portrait showed its tooltip (scene 12).
- **Gotcha:** the very first key sent right after restoring/focusing the window was
  swallowed (scene 10). Wait ~1 s after `focus` before sending keys.
- **Method:** `SendInput` scancodes / absolute mouse events from the game window's
  foreground state. No VM/QEMU needed; see `gamebot/README.md` for alternatives
  (background `PostMessage` is unreliable for Unity; Windows Sandbox has a virtual
  GPU but requires reinstalling Steam + the game; Interception driver is the
  fallback if `SendInput` ever gets ignored).

## BepInEx bridge + level 12 ideal run (2026-12-30 afternoon)

| # | File | What it shows |
| --- | --- | --- |
| 31 | `scenes/31-bepinex-launch.png` | Game launched via the OneDrive desktop shortcut with BepInEx 5.4.23.2 + PoEBotBridge loaded (`CompanyIntro`) |
| 32 | `scenes/32-bepinex-loaded.png` | `load_last` ("Continue") loaded *MaxLevel Normal* (Passage of the Six, party 6, stored 3) |
| 33 | `scenes/33-level12-in-game.png` | Level 12 in-game capture (taken while testing the old stored-companion re-store path, which briefly removed 2 party members in memory only; saved file was unaffected) |
| 33b | `scenes/33b-level12-party-bar-zoom.png` | Zoom of that temporary 4-portrait bar |
| 34 | `scenes/34-level12-ideal-party.png` | After `set_party` restored the desired 6-person party and save 25092499 was loaded |
| 34b | `scenes/34b-level12-ideal-party-bar.png` | Party bar: Kusanagi, Aloth, Durance, Grieving Mother, Sagani (+ Itumaak), Pallegina |
| 35 | `scenes/35-level12-ideal-final.png` | Final in-game capture after masteries were applied and save 25093222 was written |
| 35b | `scenes/35b-level12-ideal-final-party-bar.png` | Party bar zoom from that capture |
| 36 | `scenes/36-level12-ideal-check.png` | Second capture after the UI settled |
| 36b | `scenes/36b-level12-ideal-check-party-bar.png` | Final party bar zoom: 6 desired portraits, no level-up "+" prompts (only aura/status icons on some portraits) |

### Level-up result

- **All 9 characters are Level 12** (66,000 XP), with ideal attributes, skill
  allocations, abilities/spells/powers/phrases/talents and spell masteries
  applied via the in-game **PoEBotBridge** BepInEx plugin (no `iroll20s`, no
  console cheats; achievements enabled, `CheatsEnabled = 0`).
- **Final active party:** Kusanagi (Paladin), Aloth (Wizard), Durance (Priest),
  Grieving Mother (Cipher), Sagani (Ranger + Itumaak), Pallegina (Paladin).
- **Stored at Caed Nua:** Hiravias (Druid), Kana (Chanter), Edér (Fighter) —
  also Level 12 with their ideal builds.
- **Final save:** `7cf283e943dd4ec2847761b4385110bd 25093222 PassageoftheSix.savegame`
  ("Level 12 Ideal", Normal, 2026-12-30 15:59:59).
- **Verification:** `levelup-all.ps1` inspected all 9 characters from a fresh
  load: level 12, `LevelUpAvailable = False`, attributes/skills match, all
  picks + masteries present (Aloth 2/2, Durance 2/2, Hiravias 2/2), party 6
  and stored 3 as expected. `poe-save.ps1 inspect` shows all 9 at Level 12.

## Video / battle recording notes (2026-12-30, later)

- The Yenwood battle was won but not recorded live; a slideshow summary was
  reconstructed from the captured screenshots:
  `scenes/yenwood-battle-summary.mp4` (not committed; `scenes/` is gitignored).
- Recording tooling installed/verified: **ffmpeg 9.1** via winget; Windows Game
  Bar `Win+Alt+R` produced no file on this machine. `gamebot/record-video.ps1`
  records the game window with **video + game audio** (gdigrab + Stereo Mix
  AAC); verified MP4 has H.264 video and AAC stereo audio.
- Main-quest continuation (only main quests): *Undying Heritage* at Heritage
  Hill Tower is in progress; Tower Level 1 and Tower Level 2 skeleton/undead
  battles are being recorded. See `MAIN-QUEST-CLEAR-STRATEGY.md` and
  `PARTY-DEATH-ANALYSIS.md`.

## Notes / next steps

- **Window mode note:** the earlier window-mode window was 1296×807 at
  Y = −19 on a 1366×768 screen (bottom party bar under the taskbar). The game
  is now running fullscreen 1366×768; `PrintWindow` captures the full window.
- **Level-ups are done:** all 9 characters are Level 12 with ideal builds in
  save **Level 12 Ideal** (see above). No golden "+" prompts remain.
- **Then:** *The Battle of Yenwood Field* (optional side quest; guide in
  `YENWOOD-UNSTICK-PLAN.md`) → main quest: Passage of the Six → Teir Evron /
  Council of Stars → Burial Isle / Court of the Penitents → Sun in Shadow
  (Thaos) → ending.

## Od Nua & dragon recordings (2026-12-31)

Valid QuickTime-compatible victory clips kept in `recordings/` (H.264 Main
level 4.0 yuv420p 1366x768 15 fps + AAC-LC stereo 48 kHz, non-silent audio;
raw clips deleted):
- `20261231-053150-sky-dragon-win-quicktime.mp4` — Sky Dragon killed (final
  frame dead dragon + XP).
- `20261231-065015-adra-dragon-win-quicktime.mp4` — Adra Dragon killed
  (combat end/kill log).
- `20261231-081647-od-nua-l12-vithrack-quicktime.mp4` — Level 12 Vithrack
  sentries.
- `20261231-083220-od-nua-l12-kestorik-quicktime.mp4` — Level 12 Kestorik +
  scouts.
- `20261231-103729-od-nua-l13-guardian-quicktime.mp4` — Level 13 Guardian of
  Od Nua + Adra Animats + Adragan.

Od Nua progress: all 15 Od Nua maps visited (`LevelsOfOdNua=15` in **Od Nua
Level 7 Normal**, `...18598998 EndlessPathsofOdNuaLevel7.savegame`, Normal,
`CheatsEnabled=False`); **Last 5 Levels of Od Nua confirmed unlocked by user
around 11:24 AM (2026-12-31)**. Level 13 central door opened with the two
spirit clues; Spirit of Od Nua on level 14 resolved peacefully (no fight).
Explorer progress 101/152 maps.

## Endgame & final battle recording (2026-12-31)

- **Explorer confirmed unlocked by user** after entering **Sun in Shadow**
  (`MapsVisited=152`, save **Sun in Shadow 1** `...18865464
  SuninShadow.savegame`, Normal, `CheatsEnabled=False`). **Completed Act III
  confirmed unlocked by user** after the Burial Isle pit jump / Breith Eaman.
- **Endgame path:** Burial Isle pit (Resolve 16 + dive for Aloth) → Breith
  Eaman (Iovara dialogue, left in her prison, gained Steps to the Wheel) →
  Sun in Shadow 1 (Walk of Souls, Guardians' Dome, Wael, Court) → Sun in
  Shadow 2 (The Court) → Thaos.
- **Final battle won:** **Thaos + Woedica's Judge + Woedica's Headsman**
  defeated with the whole party (Kusanagi, Aloth, Durance, Grieving Mother,
  Sagani + Itumaak, Pallegina) visible on screen. Then explored Thaos' soul,
  activated the machine, watched ending slides and **end credits**, returned
  to the main menu.
- **Final battle recording (special user requirement):**
  `recordings/final-battle-thaos-full-quicktime.mp4` — recording started at
  the beginning of the **dialogue with Thaos** and ran continuously through
  the dialogue, entire battle, victory, ending slides, and **all the way to
  the end of the end credits** (credits sped up in-game with the credits
  speed button to 4x/8x/32x). Verified: H.264 Main 1366x768 yuv420p, AAC-LC
  stereo 48 kHz, faststart, 1834.1 s (30.5 min), 101,094,714 bytes, audio
  mean -24.6 dB / max -0.5 dB. Final frame shows the main menu after credits;
  checked frames show Thaos dialogue, battle with party visible, and credits.
- Screenshots: `scenes/1014`–`1215` cover Burial Isle, Breith Eaman, Iovara,
  Sun in Shadow, Thaos fight, ending slides, credits; `scenes/rec-check-*.png`
  and `1216`/`1217` are recording verification frames.
- **Side quest:** *The Trials of Durance* failed as "too late" (endgame
  reached without his final Woedica conversation); Durance's epilogue shows
  him building a pyre.
