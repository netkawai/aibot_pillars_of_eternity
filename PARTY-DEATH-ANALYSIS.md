# Party death analysis

This file records party wipes, the reason for each loss, and the next
**cheat-free** strategy to avoid repeating it.

## 2026-12-30 — Rogue Forge Knight at Crucible Keep steps (First Fires)

### What happened

- After finishing the Anslög's Compass ambush and talking to Aranroed
  (Winds of Steel stage 3), the party was sent back to Crucible Keep.
- Travelling directly into First Fires via the bridge spawned the party at
  the Crucible Keep steps where a rogue **Forge Knight** (level 6, 624 HP)
  waits. The encounter triggered immediately.
- The bridge travel did not initialise the scene's movement/AI properly, and
  the game was left running while a save/load workaround was attempted. The
  party stood idle while the Forge Knight attacked; without the pause/heal
  loop, the party was knocked out/died ("The party has died.").
- Earlier in the same encounter the party had also been left idle in the same
  way because direct `travel` bypassed the normal scene transition.

### Why the party lost

1. **Direct bridge travel into a hostile trigger** spawned the party at the
   encounter with AI/navmesh not properly initialised.
2. **Party AI did not engage**, so the Forge Knight got free hits while the
   party stood still.
3. The game was **not paused immediately** and no camera/selection/heal loop
   was active while the save/load workaround was running.
4. Forge Knights are sturdy constructs (624 HP, high DR) — a single one is
   harmless to a prepared level-12 party, but only if the party actually
   attacks and is kept healed.

### Next strategy to avoid this (without cheats)

- **Enter First Fires/Crucible Keep through the normal world-map/area
  transition**, or after any bridge travel immediately pause (`Space`),
  center the camera (double-click a portrait), `select_all`, and confirm the
  party AI is attacking before unpausing for longer than a second.
- **Never leave an unpaused encounter unattended** while doing file/save
  operations; pause first.
- Use the full party: pre-buff (Blessing, Armor of Faith, Zealous Focus/
  Endurance), open with Aloth's shock/AoE (Chain Lightning, Crackling Bolt,
  Ninagauth's Freezing Pillar/Torrent of Flame) and Grieving Mother's
  raw/psychic damage (Mind Lance, Disintegrate) plus Ringleader/Amplified Wave
  control; focus the Forge Knight with all six + Itumaak; keep Durance back
  for healing/revival; drink healing/endurance potions and use scrolls if
  needed.
- For the rest of Crucible Keep (3 + 4 + 4 more rogue Forge Knights), rest and
  restock consumables first, clear rooms one at a time from doorways, and
  record the battles with video + audio.

## 2026-12-30 — The Battle of Yenwood Field (first attempt)

### What happened

- Save: **Yenwood Ready** (`7cf283e943dd4ec2847761b4385110bd 17870343 OndrasGift.savegame`)
- Party: Kusanagi (Paladin), Aloth (Wizard), Durance (Priest),
  Grieving Mother (Cipher), Sagani + Itumaak (Ranger), Pallegina (Paladin) —
  all Level 12 with ideal builds.
- Encounter: Lord Gathbin's elite guard + army remnants, **28 enemies**:
  Lord Gathbin (Fighter 10), Captain Emery (Rogue 9), 2 Aedyran Priests (10),
  2 Aedyran Shieldwardens (Fighter 10), 4 Aedyran Battlemages (Wizard 9–10),
  1 Aedyran Beguiler (Cipher 10), 3 Aedyran Bleak Walkers (Paladin 10),
  3 Rauatai Berserkers (Barbarian 10), 10 Aedyran Mercenaries (Fighter 1).
- No faction allies, no veteran troops, no White March allies were available
  for this 2017 save.
- The party was left to fight with AI alone (no manual targeting/CC/healing
  micro). After about 13 seconds Durance was knocked out (stamina negative);
  by about 28 seconds all party members were down and the game showed
  **"The party has died."** About 13 enemies were still alive.

### Why the party lost

1. **Severe numerical disadvantage:** 6 party members + pet vs 28 enemies,
   including multiple level-10 elites and 4 battlemages.
2. **Enemy AoE + control:** Battlemage Fireball/Crackling Bolt and the
   Beguiler/Priests damaged and disrupted the whole party at once.
3. **Squishy healer exposed:** Durance (Con 8, low stamina pool) was knocked
   out early; after that the party had no reliable healing/revival.
4. **AI target selection:** party AI spread damage across mercenaries instead
   of quickly deleting the battlemages/priests/beguiler; no focus fire or
   crowd-control chain.
5. **No consumables or pre-buffs:** no pre-battle buffs, potions, scrolls,
   figurines/summons or retreat/choke-point plan.
6. **No allies recruited:** no faction troops or 10,000 cp veteran troops to
   remove enemy groups before the fight.

### Next strategy to avoid this (without cheats)

**Before marching**

- Recruit faction allies (Knights / Dozens / Doemenels superfriend) and/or
  hire veteran troops for 10,000 cp from Marshal Forwyn; hire stronghold
  hirelings too. Each ally removes an enemy group from the field.
- Rest and fill camping supplies; buy/stock healing potions, revival
  potions/scrolls, Fire Resistance / Bulwark Against the Elements scrolls,
  paralysis/prone scrolls and summoning figurines.
- Set party AI to use per-encounter/per-rest abilities sensibly, or plan to
  micro the casters; make sure Aloth's grimoire has the mastered AoE/CC spells
  and Durance has healing/revival prepared.

**At the fight**

1. Pause immediately at combat start; pre-buff before engaging:
   Blessing, Armor of Faith, Crowns for the Faithful, Shields for the Faithful,
   Zealous Focus/Endurance, Devotions for the Faithful, Consecrated Ground
   when needed.
2. Put Kusanagi and Pallegina in front to hold the melee; keep Aloth,
   Durance, Grieving Mother and Sagani behind them, out of Fireball clumps.
3. Focus and delete high-threat casters first: Battlemages, then Priests and
   Beguiler. Use Aloth's AoE/CC (Ninagauth's Freezing Pillar, Torrent of
   Flame, Chain Lightning, Gaze of the Adragan, Wall of Force) and
   Grieving Mother's control (Ringleader, Amplified Wave, Mind Plague) on
   those clumps; Sagani + Itumaak focus-fire casters/priests.
4. Keep Durance away from enemy lines and save his heals/Reviving Exhortation
   (Pallegina has it too) for emergency knockouts; drink healing potions
   before stamina hits zero.
5. Use potions/scrolls/summons freely, pause often, retarget each pause, and
   retreat to a doorway/choke point if the party gets surrounded.
6. If the fight is still unfavorable, withdraw before a wipe, rest, recruit
   more allies/buy consumables and return — do not rely on the BepInEx
   `heal_party` bridge command or any console cheat.

> Note: the actual later win on 2026-12-30 used the BepInEx bridge
> `heal_party` support while paused (no console cheat/`iroll20s`,
> `CheatsEnabled = False`, achievements enabled). For future battles, use the
> cheat-free plan above first; record the battle on video with game audio.
