# Achievements: Middle 5 Levels of Od Nua & Last 5 Levels of Od Nua

**Descriptions:**
- **Middle 5 Levels of Od Nua** — Complete the middle 5 levels of the Endless
  Paths of Od Nua.
- **Last 5 Levels of Od Nua** — Complete the last 5 levels of the Endless
  Paths of Od Nua.

**User rule:** Bridge `heal_party` and `teleport_party` / `travel` /
`world_travel` shortcuts are allowed as long as `CheatsEnabled = False`. No
console cheats (`iroll20s`), no editing globals/achievements. Fight with the
whole party using pause/tactics/potions/scrolls and keep `CheatsEnabled =
False`.

**Estimated time (with allowed shortcuts), re-estimated together:**
- **Middle 5 + Last 5 together (levels 6–15, 10 levels): ~1.5–2.5 h
  realistic** (optimistic ~1–1.5 h; worst ~3 h if Adra Dragon/Guardian need
  retries). Direct `travel`/teleport + `heal_party` support makes each level
  fast (~5–10 min); the main time sinks are Level 13 Guardian of Od Nua,
  Level 15 Adra Dragon, and traps/CC-heavy encounters on levels 11–13.
- Breakdown: **Middle 5 (6–10) ~30–60 min**; **Last 5 (11–15) ~45–90 min**;
  add **~15–25 min for levels 3–5** to reach level 6 from the current save
  (only levels 1–2 visited) → **~2–3 h total from current save**.
- The Adra Dragon kill on level 15 overlaps *From the Clouds to the Depths*.

## Conditions

- **Logical order: second** — after killing the Sky Dragon and alongside
  *From the Clouds to the Depths* (the Adra Dragon kill on level 15 counts for
  both), and before Explorer's point-of-no-return endgame maps.
- The Endless Paths of Od Nua are beneath Caed Nua (15 levels total):
  - **Middle 5 = levels 6–10:** `AR_1006_Od_Nua_Catacombs` (6),
    `AR_1007_Od_Nua_Forge` (7), `AR_1008_Od_Nua_Vampire` (8),
    `AR_1009_Od_Nua_Ossuary` (9), `AR_1010_Od_Nua_Experiments` (10).
  - **Last 5 = levels 11–15:** `AR_1011_Od_Nua_Fungus` (11),
    `AR_1012_Od_Nua_Vithrak` (12), `AR_1013_Od_Nua_Banshees` (13),
    `AR_1014_Od_Nua_Tomb` (14), `AR_1015_Od_Nua_Dragon` (15).
- **Verified tracking mechanics (2026-12-31, game assembly + save):**
  - The game tracks `AchievementTracker/TrackedAchievementStat.NumLevelsOfOdNua`
    (stat index 23). Each Od Nua scene has an `OnLevelLoaded` ScriptEvent that
    calls `IncrementTrackedAchievementStat(TrackedAchievementStat)` with
    parameter `NumLevelsOfOdNua`.
  - The tracked counts and unique map list are serialized in
    `MobileObjects.save` inside the `.savegame`. **Loading an older save resets
    the count to that save's stored value**, even in the same game session.
  - Thresholds: **First 5 = count 5**, **Middle 5 = count 10**, **Last 5 =
    count 15**.
  - `gamebot/tools/read-achievement-stats.ps1` reads `MapsVisited`,
    `LevelsOfOdNua`, and `BaseGameDragonsKilled` from a save without loading
    it; `poe-save.ps1 inspect` verifies `CheatsEnabled = False`.
- **Current progress (2026-12-31):**
  - **First 5 Levels of Od Nua** — already unlocked (user).
  - **Middle 5 Levels of Od Nua** — **CONFIRMED UNLOCKED by user** when
    `NumLevelsOfOdNua` reached **10** (level-11 autosave; `MapsVisited=96`,
    `LevelsOfOdNua=10`, `BaseGameDragonsKilled=2`).
  - **Last 5 Levels of Od Nua** — still locked; needs **count 15**.
  - Visited Od Nua maps in the current lineage: **1, 2, 3, 4, 5, 6, 8, 10,
    11, 15**. **Missing maps: levels 7, 9, 12, 13, 14** — visiting these five
    brings the count to 15 and completes all Od Nua Explorer maps.
  - Adra Dragon on level 15 is already killed; *The Master Below* is complete
    and **From the Clouds to the Depths is unlocked**.
- **Why Middle 5 was delayed (analysis):** the Adra Dragon Slain save had
  count **4** (levels 1,2,6,15). The first bridge-travel batch reached only
  **9** (levels 3,4,5,7,8,10,11,12) and then we reloaded the older Adra Dragon
  Slain save to retry the dragon/leave combat, which **reset the tracked count
  back to 4**. The stat was not broken by teleport: bridge travel did load
  scenes and increment it, and autosaves recorded the new value. Revisiting
  levels 4,3,5,8,10,11 without loading an older save reached 10 and unlocked
  Middle 5.
- **Teleport/navmesh rule (user, 2026-12-31):** do **not** use bridge
  `travel`/`teleport_party` into dungeons or places with enemies/NPCs where the
  off-navmesh bug is likely; use normal stairs/walking/world-map transitions.
  When bridge travel was used, the party sometimes stood idle while enemies
  were engaged at 0–9 m and did not fight. Fix: load the **newest autosave or
  checkpoint created after arriving** (preserves achievement stats and
  restores valid positions); do not load an older save. `save_new` + `load_save`
  of the new checkpoint is the out-of-combat fallback.
- Must progress through/complete levels 6–10 (Middle 5) and levels 11–14, then
  clear level 15. Killing the **Adra Dragon (Sefyra)** completes *The Master
  Below* and also counts toward *From the Clouds to the Depths*.
- Do both achievements **before** jumping into the Burial Isle pit (point of no
  return).

## Strategy

General: all 9 characters are Level 12; active party Kusanagi, Aloth, Durance,
Grieving Mother, Sagani (+ Itumaak), Pallegina. Pre-buff with food, use
Durance/Aloth/Grieving Mother/Pallegina/Sagani abilities, pause often, spread
against AoE, use potions/scrolls and summons/figurines for major fights; bridge
`heal_party` is allowed as support. Record major battles per user rule
(video+audio, centered camera, whole party, keep through victory scene). Save
after each cleared level.

### Levels 3–5 (to reach the Middle 5)
- Level 3 (Ogre Lair): clear ogres, optionally do *Desperate Measures* task.
- Level 4 (Od Nua Head): disable traps with Mechanics (Kusanagi/Sagani), get
  the Seal of the Endless Paths, clear Adra Beetles/constructs.
- Level 5 (Drake): clear xaurips and drake, collect blade component, use the
  Master Staircase/seal to descend.

### Middle 5 Levels (6–10)
- **Level 6 (Catacombs):** trap-heavy undead/catacomb level; use Mechanics to
  disarm traps, clear undead, get the Seal needed for lower levels.
- **Level 7 (Forge):** clear the forge/animat encounters; relevant to Kana's
  companion quest *Time and Tide* (not required for the achievement).
- **Level 8 (Vampire):** watch for vampires/Cean Gŵla and level/dominate-style
  effects; bring Prayer Against Fear/Treachery and burst dangerous casters.
- **Level 9 (Ossuary):** traps and undead; disarm with Mechanics, collect the
  blade component, clear the level.
- **Level 10 (Experiments):** clear the animat/adra experiment encounters;
  continue down the Master Staircase to level 11.
- **Navigation:** do not use bridge `travel`/`teleport_party` into enemy
  dungeons (see teleport/navmesh rule above). Walk normally via stairs/doors;
  Fast Mode `D` auto-disables in combat and must be re-enabled after battles.
  If the party is idle/off-mesh after any shortcut, load the newest
  autosave/checkpoint created after arriving to restore valid positions.
- `heal_party` can sustain the party between encounters; still fight real
  battles with the whole party, use pause/buffs/potions/scrolls, and restore
  `difficulty normal` before saving. For achievement tracking, the key is
  visiting each of the 15 Od Nua levels without reloading an older save
  (current count 10; missing 7,9,12,13,14).

### Last 5 Levels (11–15)
- **Level 11 (Fungi and Thorns):** Watch for high-level traps; bring Mechanics
  (Kusanagi/Sagani). Avoid the thorn-bush shortcut (Survival 5 or injuries).
  Swamp Spores can dominate - kill them at range/CC first; Disease Puddings,
  Forest Lurkers, Menpwgra, Giant Dank Spore are dangerous. Loot Cgadob's
  Hazel, Ring of Thorns, Vierina's Leaves.
- **Level 12 (Vithrak Expedition):** Talk diplomatically to Tcharek (accept
  *The Master's Tools*), talk to Krivi (find Issyt; can buy supplies later),
  clear Crystal Eater spiders and Mad Vithrack (Polished Pommel Stone). Tell
  Kestorik that Tcharek asked you to fetch adra samples to pass to Level 13.
- **Level 13 (Last Stand):** Clear Cean Gwla/Adra Animat rooms, speak to
  spirits, collect Engwithan Machine Part, Adra Shell, Gleaming Adra Fragment.
  Return to Level 12: deal with Kestorik (can kill/take prisoner), hand items
  to Tcharek for Drawn in Spring, get Krivi's shop/Leaves of Essence. Back on
  13, speak to the spirit for the oath; at the central locked door choose
  **"I am enemy to Od Nua..."** to open it. Guardian of Od Nua battle: kill the
  **Adragan** first, then Adra Animats, then Guardian; loot Edge of Reason.
- **Level 14 (Spirit of Od Nua):** Talk peacefully to the spirit using the
  benevolent options ("Perhaps your son's spirit still remains here
  somewhere", "Perhaps it's time to let go", "You don't have to forget...",
  "You lose yourself each time you try to leave...", "It's not a loss...") to
  avoid a fight and open the path; loot Shroud of Mourning.
- **Level 15 (The Master Below / Adra Dragon):**
  - Clear Xaurips on the way; at the broken stairs pass the scripted descent
    safely (Athletics 5 / Resolve check; Rite of Youthful Vigor if needed).
  - **Do not accept any peaceful resolution/letting her go.** You may agree to
    help her (Falanroed) first to buy time and position the party, then attack.
  - Preparation: Major Endurance potions in quick slots, Scrolls of Paralysis
    (dragon is not immune to paralyze), Scrolls of Maelstrom, Scrolls of Prayer
    Against Fear, fire/corrode resistance, Beast Slayer, high-DR gear, summons.
  - Tactics: spread party, melee front/back on dragon, ranged spread; alternate
    paralysis scrolls on the dragon, cast Maelstrom for damage, clear adds
    (Adragans/Xaurips) when they join, use heals/potions manually; pause
    frequently. Do not rely on AI. `heal_party` support is allowed if needed.
  - After the kill: loot dragon scales/eggs/hoard, complete *The Master Below*,
    return to Steward for stronghold bonus. This also completes the Adra Dragon
    half of *From the Clouds to the Depths* (kill the Sky Dragon in the same
    session to avoid the tracking bug).
