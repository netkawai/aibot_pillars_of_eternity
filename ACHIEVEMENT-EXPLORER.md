# Achievement: Explorer

**Description:** Visit every map (excluding those in The White March).

**STATUS (2026-12-31): CONFIRMED UNLOCKED by user** ("yes it is unlocked").
Reached `MapsVisited=152` upon entering **Sun in Shadow** (`AR_1404_Sun_In_Shadow_01`)
in save **Sun in Shadow 1** (`7cf283e943dd4ec2847761b4385110bd 18865464
SuninShadow.savegame`, Normal, all 9 Level 12, `CheatsEnabled=False`,
`LevelsOfOdNua=15`, `BaseGameDragonsKilled=2`). The 32 missing maps at the
previous 120-map checkpoint were visited in batches (Twin Elms interiors /
Oldsong / Elms' Reach, wilderness caves, lighthouse floors, Burial Isle
Exterior, Breith Eaman, Sun in Shadow). First Fires houses `AR_0202`–`AR_0206`
and `AR_0308_Ondras_Gift_Hideout` were NOT visited (travel to them hung/stuck
loading) — Explorer still unlocked at 152 `AR_*.lvl` entries, confirming the
effective required list excludes those unreachable/test maps. The game was
then completed (Thaos defeated, ending + credits reached).

**User rule:** Bridge `heal_party` and `teleport_party` / `travel` /
`world_travel` shortcuts are allowed as long as `CheatsEnabled = False` (no
console `iroll20s`, no save/global/achievement edits). Prefer normal gameplay
travel (walking, doors, world map) when practical.

**Estimated time (with allowed shortcuts):** **~1–2 hours** for the 69 missing
maps (optimistic ~1 h; realistic ~1.5–2 h). Loading each map + verifying
`.lvl` entry takes ~20–60 s; allow ~15–30 min for quest-locked interiors
(Llensi's Dwelling, Wailing Banshee lighthouse, Doemenel Manor, Raedric's
Hold, Temple of Hylea) and ~5–10 min for the final four endgame maps after
jumping into the pit. Do this last so the endgame jump does not lock out the
other two achievements.

## Conditions

- **Logical order: do Explorer LAST** (after *From the Clouds to the Depths*
  and *Last 5 Levels of Od Nua*). Explorer requires the dead-end endgame maps
  (`Breith Eaman`, `Sun in Shadow 1 & 2`) that are only reachable after jumping
  into the Burial Isle pit (point of no return). Visit all 148 pre-endgame maps
  first, then jump and reach Sun in Shadow so Explorer pops before the final
  boss.
- Base game only: **152 required maps** (all named base-game `AR_*` maps except
  `AR_0507_Heritage_Hill_Mausoleum_03`, `AR_1302_Weald_Of_Fates` and the bonus
  `AR_1501_Yenwood`; White March `PX1_*` / `PX2_*` maps do not count).
- Visited maps are recorded as `AR_####_*.lvl` files inside the savegame
  archive. Compare them against the 152-map list to track progress.
- Current checkpoint (`...18139748 PassageoftheSix.savegame`, "Twin Elms
  Access") has **84 / 152** visited maps; **69 missing** at that save (Elms'
  Reach is currently visited live but not yet saved). Recount after each save.
- Achievement tracking is fragile: keep the **same game session running** until
  Explorer pops (avoid exiting/restarting the game or loading old saves that
  lack the `.lvl` files). Save often with `save_new`; never load an older save
  unless unavoidable.
- The final four maps are endgame-gated: `AR_1401_Burial_Isle_Exterior`
  (accessible before the point of no return via Dorvahl in Oldsong),
  `AR_1402_Court_of_the_Penitents` (Breith Eaman), `AR_1404_Sun_In_Shadow_01`
  and `AR_1405_Sun_In_Shadow_02`. The last three are only reachable after
  jumping into the Burial Isle pit, which is the **point of no return**.
- Explorer should pop in Sun in Shadow before the final boss if all other 148
  maps were visited first.

## Strategy / route

1. **Keep the game running** (no exit/restart) until Explorer unlocks. Use
   manual saves; keep the current lineage save as the only active save.
2. Clear the missing maps by region during normal questing/exploration:
   - **Defiance Bay:** Copperlane (Thieves' Hideout, Goose and Fox upper floor);
     Ondra's Gift (Lighthouse floors 1-3, Wailing Banshee after completing
     *The Wailing Banshee*, Ondra's Gift House 02, Ramshackle House);
     Brackenbury (Doemenel Manor lower/upper, Charred Barrel upper/cellar);
     Heritage Hill (Mausoleum 1 & 2, Valtas Manor); Caed Nua stronghold buildings
     (Warden's Lodge, Chapel, Craft Hall, Artificer's Hall, Curio Shop).
   - **Gilded Vale / Dyrford / wilderness:** Raedric's Hold exterior + interior
     1-3, Aufra's Home, Elmshore + Cave, Pearlwood Bluff + Cave, Lle a Rhemen
     floors 1-2, Ruined House in Magran's Fork, Searing Falls Cave, Northweald +
     Cave, Gilded Vale home(s), Dyrford buildings.
   - **Twin Elms:** Hearthsong, Market, both dwellings + Llensi's Dwelling (baby
     quest/key), Celestial Sapling; Oldsong, Galawain's Maw, Noonfrost, Temple
     of Hylea (The Nest); Elms' Reach, Teir Evron, Hall of Warriors, Blood Sands,
     Elms' Reach dwellings; Northweald + Cave.
   - **Endless Paths of Od Nua:** levels 3-15 (also required for Last 5 Levels
     and From the Clouds to the Depths).
   - **Endgame (after all 148 other maps and both other achievements):** jump
     into Burial Isle pit -> Breith Eaman -> Sun in Shadow 1 -> Sun in Shadow 2.
3. Quest-locked/hard-to-find maps to watch:
   - `AR_1105_Hearthsong_Home_02` (Llensi's Dwelling) - accessible via the
     Hearthsong baby side quest/key.
   - `AR_0311_Ondras_Gift_Lighthouse_01b` (The Wailing Banshee) - revisit the
     restored lighthouse after finishing *The Wailing Banshee*.
   - Temple of Hylea (`AR_1204_Oldsong_The_Nest`) - via Northweald stairs
     (hammer and chisel on boulder).
   - Doemenel Manor (`AR_0408/0409`) - side quest/faction or lockpick/stealth.
   - Raedric's Hold interiors (`AR_0708/0709/0710`).
   - Lle a Rhemen (`AR_0807/0808`) and Elmshore Cave (`AR_0814`).
4. Track progress from the save archive: count/extract `AR_*.lvl` entries and
   diff against the 152-map list (exclude the 3 non-counting maps above).
5. **Do not jump into the Burial Isle pit** until all pre-endgame maps, Last 5
   Levels of Od Nua, and both dragon kills are done. Jumping makes the surface
   inaccessible.
