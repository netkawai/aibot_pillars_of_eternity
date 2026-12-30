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
