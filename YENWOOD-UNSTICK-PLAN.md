# Unsticking "The Battle of Yenwood Field" — plan & recommendations

Date: 2026-12-30
Goal: pass the Yenwood battle, finish pending side quests, then return to the main
quest and finish the game. Keep achievements unlockable. Max-level party is allowed.

## TL;DR — what is already done

| Item | Result |
| --- | --- |
| Edited save created | `7cf283e943dd4ec2847761b4385110bd 25089570 PassageoftheSix.savegame` (listed as **MaxLevel Normal**) |
| Difficulty | **Normal** (was Easy) — in `MobileObjects.save` GameState and `saveinfo.xml` |
| Party XP | all 9 characters set to **66,000 XP** = level 12 cap (base game; no White March installed) |
| Character Level | **DONE — all 9 characters are Level 12** with ideal attributes/skills/picks/masteries via the BepInEx bridge (`gamebot\levelup-all.ps1`); final save **Level 12 Ideal** (`...25093222...`), active party Kusanagi, Aloth, Durance, Grieving Mother, Sagani, Pallegina |
| Achievements | **enabled** (`m_disableAchievements = 0`, `CheatsEnabled = 0`) — console `iroll20s` was NOT used |
| Backup | `C:\Users\kawai\Saved Games\Pillars of Eternity backup 2026-12-30-135619` |
| Original save | untouched (`...25089569 PassageoftheSix.savegame`) |

Check status any time:

```powershell
cd pillars_of_eternity\gamebot
.\poe-save.ps1 list
.\poe-save.ps1 inspect          # latest save: difficulty, achievements flag, each character Level + XP
```

## What is in your save (analysed from `MobileObjects.save`)

- Player **Kusanagi**, Chapter 3, scene **Passage of the Six** (Hearthsong), BaseGame only.
- Before the edit: Difficulty **Easy**, party Level 8–9, XP 31,272–37,300.
- Characters found (9): Kusanagi (L8, 35,656 XP), Durance (L9, 37,300), Kana (L8,
  31,272), Grieving Mother (L8, 32,004), Hiravias (L8, 33,450), Pallegina (L8,
  34,061), Edér (L8, 35,004), Aloth (L8, 35,144), Sagani (L8, 35,339).
- Install: Steam app **291650**, base game only (depots 291651 + 291652, no White
  March depots) → **level cap 12** (XP table: L9 36,000 · L10 45,000 · L11 55,000 ·
  L12 66,000; L14 91,000 and L16 120,000 need White March 1 / 2).
- Main quest at this save: **The Assassin at Large** — "Seek audience with the
  anamenfath in the Passage of the Six".

## Are the characters max level yet?

**Yes — done on 2026-12-30.** All 9 characters are Level 12 (66,000 XP) with
ideal attributes, skill allocations, level 9–12 class abilities/spells/powers/
phrases/talents and spell masteries, applied by `gamebot\levelup-all.ps1`
through the in-game BepInEx bridge plugin. The final save is **Level 12 Ideal**
(`...25093222 PassageoftheSix.savegame`); see `gamebot/LEVEL12-BUILDS.md` and
`SCENES.md`. The golden "+" level-up prompts are gone.

- Active party: Kusanagi, Aloth, Durance, Grieving Mother, Sagani (+ Itumaak),
  Pallegina.
- Stored at Caed Nua (also Level 12): Hiravias, Kana, Edér.
- Achievements remain enabled (`m_disableAchievements = 0`, `CheatsEnabled = 0`);
  no `iroll20s` console cheats were used.
- The earlier XP-only edited save (**MaxLevel Normal**, `...25089570...`) is
  still kept as a backup; it is the pre-level-up state (Level 8/9, XP 66,000).

The old manual route (clicking the "+" on each portrait and choosing picks) is
no longer needed, but still works if you ever load MaxLevel Normal.

## Steam anti-cheat check

- **Pillars of Eternity has no VAC, no anti-cheat and no multiplayer.** The Steam
  store page lists only Single-player, Steam Achievements, Trading Cards, Steam
  Cloud, Commentary, Remote Play on Tablet and Family Sharing — no "Valve
  Anti-Cheat enabled" tag. VAC bans only apply to VAC-secured multiplayer
  servers; single-player save editing cannot trigger anything on Steam.
- The only "cheat detection" is the game's own achievement flag:
  `AchievementTracker.m_disableAchievements` in the save. The in-game console
  command `iroll20s` sets it (disables achievements for that save); it does **not**
  affect Steam or other saves. Eternity Keeper's Console tab (or our editor) can
  set it back to enabled. Your edited save was created **without** touching
  `CheatsEnabled` and with achievements enabled.
- Steam Cloud simply syncs the save folder; it does not scan save contents. If
  Steam ever restores an old cloud copy over your local save, turn off Steam Cloud
  for Pillars of Eternity while editing, then re-enable it.

## Recommended route (most feasible first)

### 1. Use the already-created edited save (best: keeps achievements, no console)

1. Close the game before replacing/adding saves (already done while the game was
   closed).
2. In game: **Load Game → "MaxLevel Normal"** (Passage of the Six, difficulty
   Normal).
3. Click the golden **"+"** on each portrait and take all level-ups to level 12.
   Pick AoE / crowd-control abilities for casters (Wizard: Chillfog, Wall of
   Flame, Combusting Wounds; Priest: Shining Beacon; Chanter: Dragon Thrashed;
   Druid: Relentless Storm; Cipher: Ring Leader, Amplified Wave) — they carry the
   Yenwood fight.
4. Save the game. Run `poe-save.ps1 inspect` afterwards to confirm every character
   is Level 12.
5. Go do the Yenwood battle (below) and then continue the main quest.

### 2. Open-source alternative: Eternity Keeper 1.3.0 (standalone, no Java)

- Source: <https://github.com/phanto17/eternity-keeper>
- Release: <https://github.com/phanto17/eternity-keeper/releases/tag/v1.3.0>
  (`EternityKeeper-1.3.0-win64-setup.exe` or `-win64.zip`; 64-bit Win10/11; GPL-3.0)
- Can edit XP/level, attributes, skills, inventory, abilities/talents, stronghold,
  difficulty/Expert/Trial of Iron, and toggle the achievements flag back on. Has
  "Heal, level up and resupply everyone at once". It never overwrites the save you
  open — it writes a new `.savegame`.
- Use this if you prefer a GUI, want to hand-pick abilities/talents, or want to
  re-enable achievements after a console cheat.

### 3. Browser alternative: Universal Save Editor

- <https://universalsaveeditor.com/app/> (client-side, nothing uploaded; GPL-3.0
  source: <https://github.com/Lucasifium/universal-save-editor>)
- Edits difficulty, each party member's XP, attributes, skills, money and stack
  sizes. Simpler than Eternity Keeper, fewer features.

### 4. Fallback: in-game console (fast, but disables achievements for this save)

Open console with **`~`** (key above Tab), type:

```
iroll20s                 # enables cheats (sets m_disableAchievements for this save)
Difficulty 1             # Easy=0, Normal=1, Hard=2, PathOfTheDamned=3
AddExperienceToLevel 12  # gives the party the XP needed for level 12
HealParty                # optional: full heal
God                      # optional: toggle invulnerability during the fight (run again to turn off)
Rest                     # optional: rest without supplies
```

Do not use this route if you care about achievements on this save, unless you
later flip `m_disableAchievements` back to 0 with Eternity Keeper (Console tab →
Achievements) or our editor.

### 5. Manual hex edit (not recommended)

Our editor already does this safely; see `gamebot/SaveEditor.psm1` for the exact
fields (GameState.Difficulty, CharacterStats.Experience). Do not hand-edit the
save; use `poe-save.ps1 edit` on a copy.

## The Battle of Yenwood Field — how to win it

It is a **Caed Nua stronghold side quest** (chain: *A Call to Court* → *A Return
to Court* → *The Battle of Yenwood Field*), given by **Marshal Forwyn** in the
Great Hall of Caed Nua. It is **optional and has no timer** — you can postpone it
or skip it entirely; the game will not punish you. Target level is roughly 10–12
(party was 8–9 on Easy, which is why it felt impossible).

### Preparation (before marching)

1. Talk to **Marshal Forwyn** in the Great Hall of Caed Nua.
2. Recruit every ally you can — each one removes enemy groups from the final fight:
   - **Faction troops** from your Defiance Bay alliance (Crucible Knights / The
     Dozens / House Doemenel) — comes from *A Call to Court* / *A Return to Court*.
   - **Hirelings** employed at Caed Nua at the time of the battle (hire all you
     can from the stronghold screen).
   - **10,000 copper** to Marshal Forwyn for an extra group of mercenaries
     (worth it if you have the coin; `GivePlayerMoney` via console if you use it).
   - *Not available here:* Matron Beregan's ogres and Adaryc's longbowmen require
     The White March Part 1 / Part 2 — this install is base game only.
3. Rest before the battle, carry full camping supplies (Normal cap: 4), potions,
   scrolls and food.

### Scripted deployment

Before the field fight you assign your allies against Gathbin's three threats:

| Enemy threat | Best counter |
| --- | --- |
| Ruautai Berserkers | Faction troops (Crucible Knights / Dozens / Doemenels) |
| Battlemages | Ogres (White March 1 ally — unavailable here) |
| Bleak Walkers | Archers (Adaryc's longbowmen, White March 2 — unavailable here) |

With base game only, assign your faction troops against the Berserkers; the
Battlemages and Bleak Walkers stay in the fight. Neutralising all three would
also let you persuade **Captain Emery** to switch sides. More allies = fewer
regulars in the final fight.

### The fight itself

- 30+ enemies including Lord Gathbin, battlemages, priests and archers. With a
  **level 12 party** it is straightforward.
- **Flank left** around the main melee to take out archers, mages and priests
  first (they are the real damage).
- Use **AoE and crowd control**: Wizard (Chillfog, Wall of Flame, Combusting
  Wounds, Kalakoth's Minor Blights / Citzal's Spirit Lance), Priest (Shining
  Beacon), Chanter (Dragon Thrashed), Druid (Relentless Storm, Overbearing Wave),
  Cipher (Ring Leader, Amplified Wave — farm focus from the many weak soldiers).
- Summons, buffs and potions/scrolls before engaging; pause freely (real-time
  with pause). Keep the healer out of the front line.
- If you are still stuck, toggle `God` in the console for this one fight (then run
  `God` again to turn it off) — see the achievement caveat above.

### Rewards / outcome

Defeating Lord Gathbin ends his claim to Caed Nua and completes the quest
(`Lord Gathbin is dead and his claim to Caed Nua is ended.`). Fine/Exceptional
gear drops, and you can loot the battlefield afterwards.

## Back to the main quest (finish the game)

Do **not** override quest flags — the quest chain is linear and already active:

1. **The Assassin at Large** (current, Chapter 3): go to **Passage of the Six**
   in Hearthsong and seek audience with the anamenfath; search Twin Elms for
   signs of Thaos; speak with the delemgan at **Teir Evron** in Elms' Reach.
2. **Council of Stars**: pray to the gods at Teir Evron; earn divine favor;
   descend the pit in the Burial Isle to Breith Eaman.
3. **Court of the Penitents**: travel to the **Burial Isle**; find the Court of
   the Penitents; leap into the pit.
4. **Memories of the Ancients**: enter **Sun in Shadow**; search for **Thaos**;
   defeat him → endgame.

Suggested order: finish the Yenwood battle and any other pending side quests you
care about (now with a level 12 party), then follow the four main-quest steps
above straight to the finale.

## Safety notes

- Backup created before editing:
  `C:\Users\kawai\Saved Games\Pillars of Eternity backup 2026-12-30-135619`.
- If the edited save ever misbehaves, delete `...25089570 PassageoftheSix.savegame`
  and load the untouched `...25089569 PassageoftheSix.savegame`.
- Re-running the editor always creates another new save; it never overwrites the
  source. `.\poe-save.ps1 edit -OutFolder <dir>` writes elsewhere for testing.
