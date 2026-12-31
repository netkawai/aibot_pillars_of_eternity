# Main-quest clearing strategy (max-level party, base game)

Date: 2026-12-30
Goal: finish **all main quests** from the current save
(**Yenwood Cleared**, Chapter 2, Normal) with the level-12 party:
Kusanagi (Paladin), Aloth (Wizard), Durance (Priest), Grieving Mother (Cipher),
Sagani + Itumaak (Ranger), Pallegina (Paladin). Stored: Kana, Hiravias, Edér
(all Level 12).

## General principles

1. **Only main quests.** Track with the bridge:
   `.\bot.ps1 bridge 'quests critical_path'`; ignore side quests unless they
   unlock required allies/items for a main-quest battle.
2. **No console cheats / no `iroll20s`.** Keep `CheatsEnabled = False` and
   achievements enabled. Prefer in-game tactics and consumables; do not rely on
   `heal_party` / `kill_hostiles` bridge helpers to win battles (document any
   use if ever unavoidable).
3. **Record every major battle on video with game audio** using
   `gamebot\record-video.ps1` (ffmpeg gdigrab + Stereo Mix; verified MP4 has
   H.264 video + AAC audio). Start before the encounter, verify the file is
   growing, stop after victory.
4. **Save a new checkpoint after every major quest step/battle** with
   `save_new "<name>"` and verify the save (`poe-save.ps1 inspect`, bridge
   `state`, `globals`).
5. **If the party wipes**, update `PARTY-DEATH-ANALYSIS.md` with the cause and
   a cheat-free strategy before retrying.

## Party combat doctrine (cheat-free)

### Before the fight

- Rest at camp/inn to clear injuries and restore per-rest abilities.
- Pre-buff: Durance (Blessing, Armor of Faith, Crowns for the Faithful,
  Shields for the Faithful, Devotions for the Faithful, Holy Meditation,
  Consecrated Ground when needed); Paladins (Zealous Focus / Zealous Endurance,
  Flames of Devotion setup); Aloth (Bulwark Against the Elements / defensive
  spells when useful); Grieving Mother (Borrowed Instinct / Tactical Meld).
- Stock and use consumables: healing/revival potions, Fire Resistance /
  Bulwark scrolls, paralysis/prone scrolls, summoning figurines, food.
- Position tanks (Kusanagi, Pallegina) in front, casters/archer behind, Durance
  out of enemy Fireball clumps.

### During the fight

0. **Camera + whole party first:** whenever combat starts, move the mouse
   pointer over the game, call `select_all`, and **double-click a party
   portrait** (or call bridge `focus_camera`) so the party and enemies are
   visible on screen before unpausing/looping. Use **all active party
   members** in the fight (Kusanagi, Aloth, Durance, Grieving Mother,
   Sagani + Itumaak, Pallegina), not just Kusanagi. Never leave the user
   looking at an off-screen battlefield / only the bottom status bar.
1. **Pause immediately at combat start** and re-pause frequently (every few
   seconds or after each cast).
2. **Kill high-threat enemies first:** enemy wizards/battlemages, priests,
   ciphers/beguilers, then high-damage melee (barbarians/paladins), then
   mooks. Focus fire; do not let AI spread damage across low-threat mercenaries.
3. **Aloth:** open with control/AoE on caster clumps — Ninagauth's Freezing
   Pillar, Torrent of Flame, Gaze of the Adragan, Wall of Force, Chain
   Lightning, Ninagauth's Bitter Mooring. Use mastered spells per encounter.
4. **Grieving Mother:** Ringleader / Amplified Wave / Mind Plague to disable
   groups; Disintegration / Mind Lance on priority targets; build focus from
   weak enemies.
5. **Durance:** keep him behind the tanks; heal/revive with Restore Minor
   Endurance / Shining Beacon / Reviving Exhortation (Pallegina also has
   Reviving Exhortation); use Consecrated Ground for sustained healing.
6. **Sagani + Itumaak:** focus-fire casters/priests; use Marked Prey,
   Wounding Shot, Stunning Shots, Driving Flight.
7. **Kusanagi / Pallegina:** hold the front line, use Lay on Hands / Greater
   Lay on Hands, Zealous auras, Flames of Devotion/Wrath of Five Suns,
   Inspiring Triumph; Pallegina uses Reviving Exhortation if someone drops.
8. Use potions/scrolls/summons freely; if surrounded, pull back to a doorway
   or choke point instead of fighting in the open.
9. If a fight is clearly lost, retreat before a wipe, rest, re-prepare and
   return; never intentionally wipe.

## Main-quest route from the current save

Current state (Yenwood Cleared):

- Completed: Acts 1 main quests, *Through Death's Gate*, *The Man Who Waits*,
  *Never Far from the Queen*.
- Active: **The Hermit of Hadret House** (stage 1, "Speak to Lady Webb" — told
  her about Sanitarium; she needs more evidence), **Undying Heritage** (stage
  2, "Climb the Tower" at Heritage Hill).
- Next: finish **Undying Heritage** (Heritage Hill tower: climb, learn about
  machine, find Icantha, deal with machine), return to **Lady Webb** at Hadret
  House, then follow the Act 2 animancy hearing / Ducal Palace chain.
- Act 3: *The Assassin at Large* → Twin Elms / Teir Evron → **Council of
  Stars** → Burial Isle / **Court of the Penitents** → **Memories of the
  Ancients** (Sun in Shadow, Thaos) → ending.

Use bridge `travel`/`talk` for navigation and dialogue, `globals`/`quests` for
verification, and `record-video.ps1` for each major battle.

## Web-researched tactics (2026-12-30)

Sources: GameBanshee/Sorcerer's Place/Prima/Fandom walkthroughs for
*Undying Heritage* / *The Hermit of Hadret House*, Gamepressure combat guide,
Fextralife combat guide, Obsidian forum consumable/tactics threads.

### Fight-winning doctrine

- **Kill order:** enemy wizards/druids/ciphers and monsters with dangerous
  disables first; then priests/healers; then archers/ranged DPS; then melee
  tanks/DPS last. CC (paralyze/prone/petrify/charm/confuse) is faster and safer
  than raw damage; apply CC then focus-fire one target at a time.
- **Accuracy + debuffs:** Accuracy is the key offensive stat. Use accuracy buffs
  (Eldritch Aim / Flask of War Paint / Zealous Focus) and debuffs that target
  weak defenses (Miasma of Dull-Mindedness, Divine Mark, Expose Vulnerabilities,
  Borrowed Instinct, Tactical Meld). Flank enemies to lower Deflection.
- **Formation:** tanks (Kusanagi, Pallegina) in front; keep squishy casters and
  Durance spread out and behind so enemy AoE (Fireball etc.) cannot hit clumps.
  Put the main tank as party leader. Do not break engagement unless necessary.
- **Pause liberally** (Space) and re-target each pause; queue heals/CC before
  unpausing. Move the camera to the party/action with a double-click on a
  portrait when needed.
- **Consumables and shopping:** before major fights, buy/craft and use:
  healing/endurance/regen potions, revival scrolls/potions, Bulwark Against the
  Elements / Fire Resistance potions, Scroll of Paralysis / Confusion / Maelstrom
  / Prayer Against Fear / Prayer Against Imprisonment, Flask of War Paint,
  summoning figurines (e.g. Obsidian Figurine), food buffs, camping supplies.
  High-Lore characters (Aloth Lore 10, Durance Lore 9, GM Lore 8, Hiravias 9)
  should carry and use scrolls. Rest at inn/keep for long-term stat buffs.
- **Pre-buff** with Durance (Blessing, Armor of Faith, Crowns/Shields for the
  Faithful, Devotions for the Faithful, Holy Meditation, Consecrated Ground),
  Paladin auras (Zealous Focus / Zealous Endurance), and defensive potions.
- **Summons and mind control** (Aloth/GM/figurines) buy time and soak damage;
  confuse/charm enemy groups to make them fight each other.

### Undying Heritage (Heritage Hill) route

- Enter Heritage Hill (gate: bribe, Might 18, Wyla's name, or Marshal Wenfeld),
  fight/avoid the undead outside, enter the tower through the scripted door
  (requires *Never Far from the Queen*, which is already complete).
- Tower Level 1: clear initial undead (3 Guls, Dargul, Skeletal Wizard) and
  side groups (Skeletons/Revenants/Gul) for loot/XP; take stairs up.
- Tower Level 2: large circular chamber with Revenants/Guls/Darguls (and
  optional bounty target Ysly); clear, then take southwest stairs to roof.
- Tower Level 3 (roof): talk to **Aldhelm** by the machine/console; he says
  **Icantha** knows the runes to operate the machine; he also asks for living
  victims if you want the Gift of the Machine talent.
- Go down and travel to **Icantha's House** (northwest Heritage Hill); talk
  Icantha and convince her to teach you the Engwithan words; this triggers an
  Awakening and ability to read Engwithan. Optional: free her prisoners (or
  send them to Aldhelm for the talent, which is cruel).
- Return to the roof, talk to Aldhelm, interact with the machine console; choose
  **"End"** (turn it off) or overload it to finish the quest (absorbing souls
  gives Gift from the Machine +1 Might/+5% Endurance but is cruel). Exit tower;
  a Dunryd Row messenger points to Lady Webb.
- After Undying Heritage, return to Lady Webb (Hadret House upper floor), report
  findings. Then get an invitation to the animancy hearings (faction delegate:
  Knights = Built to Last + Winds of Steel; Dozens = Rogue Knight + Bronze
  Beneath the Lake; Doemenel = A Two Story Job + Changing of the Guard; or Lady
  Webb if enemies of all three factions). Talk to Lady Webb again, then attend
  the hearing at Ducal Palace (side door from the gallery) and follow the
  cutscene to the end of Act 2 / *The Assassin at Large*.
- Act 3/4: Twin Elms / Teir Evron → Council of Stars → Burial Isle / Court of
  the Penitents → Sun in Shadow (Thaos) → ending.

## Known gotchas

- Direct `travel` to an interior can scatter companions from the player; use
  `gather_party` to bring them to the player before interacting/fighting.
- Do **not** teleport the party straight into an encounter: the party AI may
  fail to engage properly (enemies attack while the party stands idle). Move
  normally / trigger encounters through the game's own area transitions or
  walking so both sides enter combat correctly.
- The offline `SaveEditor` parser lists only 7 characters for this old-2017
  lineage; the live bridge `state` confirms all 9.
