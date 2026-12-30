# Level 12 ideal builds (Pillars of Eternity, base game)

Applied by `levelup-all.ps1` through the in-game **PoEBotBridge** BepInEx plugin
on 2026-12-30. All 9 characters are Level 12 (66,000 XP), achievements enabled,
no console cheats (`CheatsEnabled = 0`).

## Final save and party

- Save: `7cf283e943dd4ec2847761b4385110bd 25093222 PassageoftheSix.savegame`
  (**Level 12 Ideal**, Normal, Passage of the Six, 2026-12-30 15:59:59).
- Active party (slots 0–5): **Kusanagi, Aloth, Durance, Grieving Mother,
  Sagani (+ Itumaak), Pallegina**.
- Stored at Caed Nua (Level 12 too): **Hiravias, Kana, Edér**.

## How to re-apply

```powershell
cd pillars_of_eternity\gamebot
powershell -ExecutionPolicy Bypass -File .\plugin\build.ps1   # install/update the BepInEx plugin
powershell -ExecutionPolicy Bypass -File .\levelup-all.ps1 -StartGame -Party "Kusanagi,Aloth,Durance,Grieving Mother,Sagani,Pallegina"
```

The script writes plan files (`plan-*.txt`) and `attributes.txt` into
`BepInEx\plugins\PoEBotBridge\bridge\`, applies every plan idempotently, sets
the party if `-Party` is given, verifies all 9 characters (level, attributes,
skill points, picks, spell masteries, party composition) and writes a new save.
Use `-NoSave` to verify/apply without saving.

## Attributes (base scores, total 75 = 10 each + 15 creation points)

| Character | Class | Might | Con | Dex | Per | Res | Int | Role |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Kusanagi | Paladin (Shieldbearers of St Elcga) | 16 | 12 | 10 | 12 | 16 | 9 | Tank / support |
| Pallegina | Paladin (Frermas Mes Canc Suolias) | 16 | 12 | 10 | 12 | 14 | 11 | Support / off-tank |
| Edér | Fighter | 16 | 16 | 10 | 10 | 14 | 9 | Main tank |
| Aloth | Wizard | 16 | 8 | 14 | 10 | 10 | 17 | AoE damage / control |
| Durance | Priest (Magran) | 16 | 8 | 12 | 10 | 11 | 18 | Healer / buffer |
| Kana | Chanter | 16 | 10 | 10 | 10 | 10 | 19 | Support / AoE / summons |
| Grieving Mother | Cipher | 16 | 8 | 14 | 12 | 10 | 15 | Control / damage |
| Hiravias | Druid | 16 | 8 | 12 | 10 | 10 | 19 | Elemental AoE caster |
| Sagani | Ranger | 16 | 10 | 16 | 14 | 9 | 10 | Ranged damage / pet |

> The game resets companion base attributes from prefabs in
> `CharacterStats.Restored()` on every load. The plugin's Harmony postfix
> re-applies the table above from `bridge/attributes.txt`; Kusanagi's
> attributes are persisted directly in the save.

## Skills (skill POINTS; rank r costs r·(r+1)/2; total 66 at level 12)

| Character | Stealth | Athletics | Lore | Mechanics | Survival | Resulting ranks (S/A/L/M/Su) |
| --- | --- | --- | --- | --- | --- | --- |
| Kusanagi | 0 | 10 | 1 | 55 | 0 | 0 / 4 / 1 / 10 / 0 |
| Pallegina | 1 | 28 | 15 | 1 | 21 | 1 / 7 / 5 / 1 / 6 |
| Edér | 0 | 45 | 6 | 0 | 15 | 0 / 9 / 3 / 0 / 5 |
| Aloth | 0 | 0 | 55 | 10 | 1 | 0 / 0 / 10 / 4 / 1 |
| Durance | 0 | 6 | 45 | 15 | 0 | 0 / 3 / 9 / 5 / 0 |
| Kana | 3 | 36 | 6 | 0 | 21 | 2 / 8 / 3 / 0 / 6 |
| Grieving Mother | 21 | 6 | 36 | 0 | 3 | 6 / 3 / 8 / 0 / 2 |
| Hiravias | 6 | 15 | 45 | 0 | 0 | 3 / 5 / 9 / 0 / 0 |
| Sagani | 21 | 6 | 0 | 36 | 3 | 6 / 3 / 0 / 8 / 2 |

## Level 9–12 picks and spell masteries

| Character | Picks (levels 9–12) | Spell mastery (2 at L12 for Wizard/Druid/Priest) |
| --- | --- | --- |
| **Kusanagi** | L9 `ZealousFocus`; L10 `TLN_Shielding_Flames`; L11 `InspiringTriumph`; L12 `TLN_Deep_Faith` | — |
| **Pallegina** | L9 `ZealousEndurance`; L10 `TLN_Wrath_of_Five_Suns`; L11 `RevivingExhortation`; L12 `TLN_Vielo_Vidorio` | — |
| **Edér** | L9 `Unbending`; L10 `TLN_Weapon_Mastery_Knight`; L11 `ArmoredGrace`; L12 `TLN_Superior_Deflection_Talent` | — |
| **Aloth** | L9 `Wall_of_Force`, `Torrent_of_Flame`; L10 `Ninagauths_Bitter_Mooring`, `TLN_Scion_of_Flame_Talent`; L11 `Gaze_of_the_Adragan`, `Ninagauths_Freezing_Pillar`; L12 `Chain_Lightning`, `TLN_Secrets_of_Rime_Talent`; new spells pushed into grimoire | `Torrent_of_Flame`, `Ninagauths_Freezing_Pillar` |
| **Durance** | L10 `TLN_Scion_of_Flame_Talent`; L12 `TLN_Bonus_4th_Level_Spell_Talent` (level-up auto-grants new priest spells) | `Shining_Beacon` + existing `Restore_Minor_Stamina` |
| **Kana** | L9 phrase `The_Dragon_Thrashed`; L10 invocation `Rise_Again_Rise_Again`, `TLN_Scion_of_Flame_Talent`; L11 phrase `Aefyllath`; L12 invocation `The_Bride_Caught_Their_Ruse`, `TLN_Superior_Deflection_Talent` | — |
| **Grieving Mother** | L9 `Ringleader`, `Borrowed_Instinct`; L10 `Tactical_Meld`, `TLN_Brutal_Backlash`; L11 `Amplified_Wave`, `Mind_Plague`; L12 `Disintegration`, `TLN_Superior_Deflection_Talent` | — |
| **Hiravias** | L10 `TLN_Heart_of_the_Storm_Talent`; L12 `TLN_Scion_of_Flame_Talent` (level-up auto-grants new druid spells) | `Relentless_Storm`, `Plague_of_Insects` |
| **Sagani** | L9 `DrivingFlight`; L10 `TLN_Marksman`; L11 `StunningShots`; L12 `TLN_Merciless_Companion`; animal companion Itumaak levelled to 12 | — |

Notes:

- Durance starts at level 9 (3 level-ups: 10–12); everyone else starts at 8
  (4 level-ups: 9–12).
- `LevelUpToLevel(12)` applies auto-granted class abilities/talents and new
  priest/druid spells; the picks above are then granted with
  `AbilityProgressionTable.AddAbilityToCharacter` (handles abilities, spells,
  powers, talents and chanter phrases). Wizard spells are pushed into the
  equipped grimoire by `sync_grimoire`.
- Durance already had `Restore Minor Endurance` mastered from the original
  save; `unmaster` removes any extra copy so he stays at exactly 2/2 masteries.
- All characters end with `RemainingSkillPoints = 0`, `LevelUpAvailable = False`
  and `numMastered == maxMastered` (no golden "+" prompts).
