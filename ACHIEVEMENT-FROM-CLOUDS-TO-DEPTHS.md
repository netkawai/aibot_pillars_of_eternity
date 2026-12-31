# Achievement: From the Clouds to the Depths

**Description:** Kill the sky dragon and adra dragon.

**User rule:** Bridge `heal_party` and `teleport_party` / `travel` /
`world_travel` shortcuts are allowed as long as `CheatsEnabled = False`. No
console cheats (`iroll20s`) or global/save/achievement edits. Fight both
dragons with the whole party, pause, buffs, potions and scrolls.

**Estimated time (with allowed shortcuts):** **~30–90 minutes** (optimistic
~30–45 min; realistic ~1–1.5 h including retries and recording). Sky Dragon
fight ~5–10 min; Adra Dragon fight ~10–25 min with retries; prep/travel/loot
~10–15 min. Keep both kills in the same game session.

## Conditions

- **Logical order: first** — do this before Explorer's point-of-no-return
  endgame maps; kill the Sky Dragon, then clear Od Nua levels 11-15 and kill
  the Adra Dragon in the same game session (also completes *Last 5 Levels of Od
  Nua*).
- **MISSABLE:** Both dragons must be **killed in battle**. Any dialogue choice
  that lets a dragon stay/leave/be spared voids the achievement.
- **Sky Dragon:** Temple of Hylea (`AR_1204_Oldsong_The_Nest`), reached via the
  upper-left stairs in Northweald (`AR_0812_Twin_Elms_Northweald`; use hammer
  and chisel on the boulder). Quest: *The Nest Above the Clouds* (from Hylea
  at Teir Evron or Casfath/Onwen in Oldsong). At the dragon, choose the attack
  dialogue option; do not choose the peaceful "you should stay" path.
- **Adra Dragon (Sefyra):** Endless Paths of Od Nua Level 15
  (`AR_1015_Od_Nua_Dragon`), quest *The Master Below*. Do not accept the
  peaceful/talk-down resolution; agreeing to help her first to position the
  party is fine, then kill her.
- **Tracking bug warning:** Achievement tracking can fail if the game is
  exited/restarted between the two dragon kills. Keep the **same game session
  running** and kill both before quitting. Do both after Explorer/Last 5 levels
  prep so they can be finished back-to-back.
- Killing the Sky Dragon gives **Hylea's favor** for *Court of the Penitents*
  (safe jump into the Burial Isle pit), so it fits naturally with the main
  quest plan.
- **Progress (2026-12-31): Sky Dragon KILLED** at Temple of Hylea; saved as
  **Sky Dragon Slain** (`...18215410 TempleofHylea.savegame`), Normal,
  `CheatsEnabled = False`; reported to Hylea -> **The Nest Above the Clouds
  complete**, Hylea granted aid; saved **Hylea Favor** (`...18216187
  TeirEvron.savegame`). Valid recording:
  `recordings/20261231-053150-sky-dragon-win-quicktime.mp4` (final frame shows
  dead dragon + XP). **Adra Dragon (Sefyra) KILLED** on Od Nua level 15
  (2026-12-31); *The Master Below* complete (`states=[2]`, `endStateId=0`);
  saved **Adra Dragon Slain** (`...18252669
  EndlessPathsofOdNuaLevel15.savegame`), Normal, `CheatsEnabled = False`.
  Valid recording: `recordings/20261231-065015-adra-dragon-win-quicktime.mp4`
  (final frame shows combat end/kill log). Both dragons were killed in the
  same game session → **CONFIRMED UNLOCKED by user (2026-12-31)**.

## Strategy

### Sky Dragon (Temple of Hylea)

- **Entry/trigger condition (do not bypass):** travel normally via Northweald
  -> upper-left ridge/stairs (clear ridge guardians, use `SI_Sky_Dragon_Ridge`
  / `Examinable_Hylea_North` with hammer and chisel to clear the boulder) and
  enter Temple of Hylea through the normal stairs transition. Walk into
  `Trigger_Dragon_Intro` at `(-1.2,5.4)` so the intro cutscene/conversation
  starts naturally (`b_Nest_Dragon_Intro = 1`). Then choose `4: [Attack]
  "Not if I kill you both."` - this sets the dragon hostile and starts real
  combat (`n_Nest_Dragon_Combat = 1`). Do **not** use bridge
  `travel`/`world_travel`/`teleport_party` to enter Temple or
  `start_conversation` to start the dragon dialogue; that bypassed the intro
  trigger and produced a red hostile dragon with no combat/attack.
- Level 12 party; pre-buff with fire/lightning resistance food and potions,
  spread the party against breath/stun AoE, use summons/figurines and healing
  potions/spells.
- Dragon is immune to Freezing and Corrosive damage and has high DR; use
  physical/slashing and other damage types. It is **not immune to paralysis**;
  use paralysis scrolls/spells and focus fire.
- Kill the Wind/Water Blights and the wurmling as needed; keep Durance healing,
  Aloth/Grieving Mother controlling, Pallegina/Kusanagi tanking, Sagani+Itumaak
  ranged damage.
- Loot: Godansthunyr, Pensiavi mes Rei, Willbreaker, 2 Sky Dragon Eyes. Then
  report to Hylea at Teir Evron (killed dragon option) for her favor.
- Record the fight with video+audio, centered camera, whole party, through
  victory/quest update.

### Adra Dragon (Od Nua Level 15)

- One of the hardest base-game fights. Clear levels 11-14 first; prepare
  Major Endurance potions (everyone, more on tanks), 10-15 Scrolls of
  Paralysis, 10+ Scrolls of Maelstrom, Prayer Against Fear, fire/corrode
  resistance, Beast Slayer, best high-DR gear, summons/figurines, camping rest
  before descending.
- During dialogue, agreeing to help her buys time; position party around the
  dragon (melee front/back, ranged spread out of tail reach), save, then
  attack. Alternatively trigger via Xaurips and kill adds first.
- Alternate paralysis scrolls every ~5s, Maelstrom for damage, focus adds
  (Adragans) when they join, use potions/spells manually and pause often.
- Kill her, loot dragon scales/eggs/hoard, complete *The Master Below* and
  *Last 5 Levels of Od Nua*; the achievement should unlock after both dragons
  are dead.
