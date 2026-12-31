# Pillars of Eternity — save data, gamebot & progress notes

Status (2026-12-31): **GAME COMPLETED — ending and end credits reached** with
the requested 6-person Level-12 party. All planned achievements unlocked and
confirmed: **From the Clouds to the Depths**, **First 5 Levels of Od Nua**,
**Middle 5 Levels of Od Nua**, **Last 5 Levels of Od Nua**, **Explorer**
(`MapsVisited=152`, confirmed by user), and **Completed Act III** (confirmed by
user). Final battle (Thaos + Woedica's Judge + Headsman) won, ending slides
and credits played through. The full final-battle recording (from the Thaos
dialogue through the end of credits, with party visible and game audio) is
kept at `recordings/final-battle-thaos-full-quicktime.mp4`. See
[`PROGRESS.md`](PROGRESS.md) for the final save/checkpoint and exact state.
Gamebot engine + save editor + BepInEx plugin built; scenes recorded.

## Documents

- [`YENWOOD-BATTLE-WIN.md`](YENWOOD-BATTLE-WIN.md) — how the 2017 Ondra's Gift
  save was loaded, Pallegina recruited, all 9 characters levelled to 12, and
  the Battle of Yenwood Field won (including verification and achievement
  safety notes).
- [`YENWOOD-UNSTICK-PLAN.md`](YENWOOD-UNSTICK-PLAN.md) — how to pass *The Battle
  of Yenwood Field*, save-edit/console options, anti-cheat check, and the main
  quest path to finish the game.
- [`SCENES.md`](SCENES.md) — record of game scenes captured while starting the
  game, loading the edited save and levelling the party (screenshots in `scenes/`).
- [`gamebot/README.md`](gamebot/README.md) — the automation + save-editor engine
  (`GameBot.psm1`, `bot.ps1`, `SaveEditor.psm1`, `poe-save.ps1`, JSON scripts)
  and the BepInEx in-process bridge (`plugin/`, `levelup-all.ps1`).
- [`gamebot/LEVEL12-BUILDS.md`](gamebot/LEVEL12-BUILDS.md) — the ideal level-12
  attributes, skill allocations, abilities, spells, powers, phrases and talents
  applied to every character.

## Where progress is saved

Windows (official, Steam/GOG/Epic):

```
%USERPROFILE%\Saved Games\Pillars of Eternity
```

On this machine: `C:\Users\kawai\Saved Games\Pillars of Eternity`
Backup taken before editing:
`C:\Users\kawai\Saved Games\Pillars of Eternity backup 2026-12-30-135619`

Other platforms: macOS `~/Library/Application Support/Pillars of Eternity/Saved Games/`;
Linux `$XDG_DATA_HOME/PillarsOfEternity/SavedGames/`.
Settings: `HKCU\Software\Obsidian Entertainment\Pillars of Eternity`.

## Current save state

| Save | Scene | Ch. | Difficulty | Party | Notes |
| --- | --- | --- | --- | --- | --- |
| `...17878221 Yenwood.savegame` (**Yenwood Cleared**, current) | Yenwood | 2 | **Normal** | **all 9 chars Level 12**, ideal builds; active: Kusanagi, Aloth, Durance, Grieving Mother, Sagani, Pallegina; stored: Kana, Hiravias, Edér | **Battle of Yenwood Field won** (stage 4, complete); achievements enabled, `CheatsEnabled = 0`; see `YENWOOD-BATTLE-WIN.md` |
| `...17870343 OndrasGift.savegame` (**Yenwood Ready**) | Ondra's Gift | 2 | Normal | all 9 Level 12, desired 6-person party | pre-battle checkpoint after recruiting Pallegina |
| `...17869404 OndrasGift.savegame` | Ondra's Gift | 2 | Easy | Level 4–7 | original 2017 save used as the base (Yenwood quest in progress) |
| `...25093222 PassageoftheSix.savegame` (**Level 12 Ideal**, old) | Passage of the Six | 3 | **Normal** | **all 9 chars Level 12**, 66,000 XP, ideal attributes/skills/picks/masteries; active: Kusanagi, Aloth, Durance, Grieving Mother, Sagani, Pallegina; stored: Hiravias, Kana, Edér | old completed-battle save; **removed from active save folder after the Yenwood win** (copies remain in backups) |
| `...25092499 PassageoftheSix.savegame` (**Level 12 Ideal**) | Passage of the Six | 3 | Normal | all 9 Level 12; desired 6-person party | saved after `set_party`, before spell masteries |
| `...25092075 PassageoftheSix.savegame` (**Level 12 Ideal**) | Passage of the Six | 3 | Normal | all 9 Level 12, old 6-person party | saved after level-up + companion-attribute fix |
| `...25091806 PassageoftheSix.savegame` (**Level 12 Ideal**, first save) | Passage of the Six | 3 | Normal | Level 12, 66,000 XP | intermediate save before companion-attribute Harmony fix |
| `...25089570 PassageoftheSix.savegame` (**MaxLevel Normal**) | Passage of the Six | 3 | **Normal** | 9 chars at **66,000 XP** (Level 8/9 → level-ups pending to 12) | edited copy, achievements enabled |
| `...25089569 PassageoftheSix.savegame` | Passage of the Six | 3 | Easy | Level 8–9 | original, untouched (2021-01-31) |
| `autosave_0..2.savegame` | Hearthsong / Passage of the Six | 3 | Easy | Level 8–9 | 2021-01-31 autosaves |
| `...17869404 OndrasGift.savegame` | Ondra's Gift | 2 | Easy | Level 4–7 | 2017-03-26 |
| `2.0 Save Games Backup\` | 25 older saves | 1–2 | Easy | — | 2015-12-19 → 2016-02-02 |

- Player **Kusanagi**, base game only (no White March → max level **12**, 66,000 XP).
- Latest progress: Chapter 3, "Passage of the Six" (Hearthsong), main quest
  **The Assassin at Large**.
- **Level-ups are done:** all 9 characters are Level 12 with ideal attributes,
  skills, level 9–12 picks and spell masteries. See
  `gamebot/LEVEL12-BUILDS.md` and `SCENES.md`. The golden "+" prompts are gone.
- **Final party (requested):** Kusanagi, Aloth, Durance, Grieving Mother,
  Sagani (with Itumaak), Pallegina. Stored at Caed Nua: Hiravias, Kana, Edér.
  `levelup-all.ps1 -Party "Kusanagi,Aloth,Durance,Grieving Mother,Sagani,Pallegina"`
  sets the party via the bridge (`set_party`), which uses the same
  store/restore calls as the stronghold party screen.
- Achievements remain enabled (`m_disableAchievements = 0`, `CheatsEnabled = 0`).
  No console cheats (`iroll20s`) were used; the BepInEx bridge calls the game's
  own APIs directly. PoE has no VAC/anti-cheat (single-player only).
- **Note:** companion base attributes are reset from prefabs by the game's
  `CharacterStats.Restored()` on every load. The BepInEx plugin's Harmony
  postfix re-applies the ideal attributes from `bridge/attributes.txt` when the
  plugin is loaded. Kusanagi's (player) attributes are stored in the save
  itself.

## Save format (from web research)

Each `<id> <name>.savegame` is a heavily compressed ZIP with:
`saveinfo.xml` (SharpSerializer XML metadata), `MobileObjects.save` (binary
SharpSerializer main state: party, inventory, globals, difficulty, XP),
per-area `AR_<nnnn>_<Area>.lvl` + `.fog`, portraits `0.png..5.png`,
`screenshot.png`.

References / prior art (open source, GPL-3.0):
[Eternity Keeper](https://github.com/phanto17/eternity-keeper),
[Eternity SSGE](https://github.com/groboclown/eternity-ssge),
[Universal Save Editor](https://github.com/Lucasifium/universal-save-editor),
official save location: <https://forums.obsidian.net/blogs/entry/175-location-of-save-games>.

## Next steps

1. Load the latest **Level 12 Ideal** save (25093222) in game — the party is
   already level 12 with the requested 6 active members; no "+" prompts left.
2. Optional side quest: *The Battle of Yenwood Field* (guide in
   `YENWOOD-UNSTICK-PLAN.md`).
3. Main quest: Passage of the Six → Teir Evron / Council of Stars → Burial Isle /
   Court of the Penitents → Sun in Shadow (Thaos) → ending.
4. Re-run `gamebot\levelup-all.ps1 -StartGame` any time to re-apply the ideal
   builds (idempotent).
