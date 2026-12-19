# The Wolf of Two Bloods: World Structure and Hub Regions

**Status:** design, version 1 (Unity planning). **Owner:** world and level design.
This document decides how the game's world is put together: which places are free-roam hubs and
which are linear missions, how the player moves through them over the 17 years of the story, what
each hub holds (layout, people, services, side content, ambient life), how hubs change with the
seasons and with the player's faction standing, how day, night and weather are used, and the full
list of Unity scenes.

Binding sources, in this order: [`story-bible.md`](story-bible.md) (names, ids, flags, canon),
[`playtime-budget.md`](playtime-budget.md) (minutes), then the act documents
([`act1-missions.md`](act1-missions.md), [`act2-missions.md`](act2-missions.md),
[`act3-missions.md`](act3-missions.md), [`act4-missions-and-endings.md`](act4-missions-and-endings.md))
and [`side-content.md`](side-content.md). Where this document changes or settles something, it is
listed in section 1.5 with the reason.

## The answer in one table

| Question | Answer |
|---|---|
| **Structure** | **Linear story missions + five semi-open hub regions** that the player lives in between missions, one or two per act, each revisited in new seasons and states. No open world. |
| **The five hub regions** | **H1 The Ouse lands** (Sigtrygg's steading, Act I) · **H2 Jorvik** (Act I, and the Act IV muster) · **H3 Cyneburh** (Act II) · **H4 The Fens** (Act III) · **H5 The Northumbria road and the Haldwick approaches** (Act IV) |
| **Bookend level** | **Haldwick** (Prologue 867, Ch 15–16 in 884, the Epilogue vignettes): one mission level built once and re-dressed three times |
| **Linear missions** | the first raid farmstead, St Cuthred's (with the *Sea-Wolf* voyage), Ashby road and ford, Somerset road and Brueford, Whitestone Hill, plus side-quest levels (grove, Hagwood, Wealdham, the Haldwick cliffs, the Pictish fort, Selwood, Thornford, Holm, the deep fens, Hrolf's winter camp) |
| **Critical path by place** | hub regions **258.5 min**, Haldwick **103 min**, linear missions **120.5 min** = **482 min** (section 2.6) |
| **Side content by hub (all / typical)** | H1 114 / 66.5 · H2 14 / 10.5 · H3 137 / 83 · H4 120 / 67 · H5 74 / 48 = **459 / 275 min** (incl. 24 / 13 of scheduled companion content), exactly `playtime-budget.md` 4.4 (section 12) |
| **Time spent per hub, typical player** | H1 ~2.0 h · H2 ~0.7 h · H3 ~3.1 h · H4 ~2.0 h · H5 ~1.1 h; Haldwick ~1.7 h; linear missions 2.0 h; total **about 757 min (12.6 h)** |
| **Travel rule** | no critical-path objective in a hub more than 60 s of jogging from the last one (median); no stretch of travel over 90 s (critical path) or 60 s (side content) without content; travel cuts between regions are at most 20 s and hide loading |
| **Fast travel** | none needed in H1–H3 (small); 4 landing stages in H4; 6 waypoints in H5; riding maps for satellite areas in H1 and H3 |
| **Day and night** | authored **time slots** (dawn, day, dusk, night), never a running clock in hubs; resting at a bed moves to the next slot; missions run on story time |
| **Unity scenes** | **89 scenes** (87 in the build): 6 system (2 development-only), 2 cutscene-only, 5 hub bases, 17 hub state layers, 12 streamed road cells, 47 missions, mission layers and satellites (section 13) |

---

## Contents

0. [How to read this document](#0-how-to-read-this-document)
1. [The world structure: decision and justification](#1-the-world-structure-decision-and-justification)
2. [The world map and the progression](#2-the-world-map-and-the-progression)
3. [Shared hub rules](#3-shared-hub-rules)
4. [Hub 1: The Ouse lands (Sigtrygg's steading), Act I](#4-hub-1-the-ouse-lands-sigtryggs-steading-act-i)
5. [Hub 2: Jorvik, Act I and Act IV](#5-hub-2-jorvik-act-i-and-act-iv)
6. [Hub 3: Cyneburh, Act II](#6-hub-3-cyneburh-act-ii)
7. [Hub 4: The Fens, Act III](#7-hub-4-the-fens-act-iii)
8. [Hub 5: The Northumbria road and the Haldwick approaches, Act IV](#8-hub-5-the-northumbria-road-and-the-haldwick-approaches-act-iv)
9. [Haldwick: the level that opens and closes the game](#9-haldwick-the-level-that-opens-and-closes-the-game)
10. [Hub-like moments inside missions](#10-hub-like-moments-inside-missions)
11. [Day, night and weather](#11-day-night-and-weather)
12. [Exploration time per hub, checked against the budget](#12-exploration-time-per-hub-checked-against-the-budget)
13. [The Unity scene list](#13-the-unity-scene-list)
14. [Build notes for Unity](#14-build-notes-for-unity)
15. [New ids: characters and places](#15-new-ids-characters-and-places)
16. [Open questions](#16-open-questions)
17. [New flags](#17-new-flags)

---

## 0. How to read this document

### 0.1 Minutes and their assumptions

Every minute here uses the rates in `playtime-budget.md` section 1. Nothing in this document adds
minutes to the budget: hub content minutes are the side quests' and activities' budget minutes,
and critical-path minutes are the chapters' budget minutes, sorted by the place where they are
played.

| Item | Rate used | Budget section |
|---|---|---|
| Player | first playthrough, Warrior (Normal), watches cutscenes, explores modestly | 1.1 |
| Walk / crouch / jog / sprint | 1.5 / 1.0 / 3.5 / 6 m/s (sprint 8 s at a time) | 1.2 |
| Horse: trot / canter / gallop | 5 / 9 / 13 m/s | 1.2 and act1 2.1 |
| Punt / skates | 2.5 m/s (3.2 with timed strokes) / 5 m/s on black ice, 3 m/s on white ice | 1.2 and act3 3.1 |
| Route factor in towns and fens | straight-line distance × 1.2 for streets, lanes and channels (this document's assumption; act maps are measured in straight lines) | — |
| Travel without content | at most 90 s on the critical path, 60 s in side content | 1.2, 7.3 |
| Travel cut between regions | at most 20 s, a short in-engine riding, sailing or punting shot with a companion line; counted as E inside the quest or chapter that uses it | 7.3 rule 4 |
| Typical | completionist minutes × take-up | 4.1 |

Distances in travel tables are measured on the maps in this document and the act documents, then
divided by the speed above. For example "Smithy 60 m: 17 s" means 60 m ÷ 3.5 m/s = 17 s at a jog.

### 0.2 Type codes

**E** explore, travel and menus; **C** combat; **S** stealth; **W** shield-wall; **D** dialogue and
choices; **K** cutscenes; **I** puzzles and investigation.

### 0.3 Notation

- `snake_case` ids come from `story-bible.md` (characters 1.4–1.7, places 3, flags 6). New ids are
  marked **NEW** and listed in sections 15 and 17.
- Faction keys are `kin`, `army`, `crown`, `church`, `folk`; tiers are the bible's (4.2): Sworn ≥ 75,
  Honoured 40–74, Trusted 10–39, Neutral −9..9, Distrusted −39..−10, Hostile −74..−40,
  Blood-Enemy ≤ −75. "Kin ≥ 10" means Trusted or better.
- **H1–H5** are the hub regions. Their region ids (`hub_ouse`, `hub_jorvik`, `hub_cyneburh`,
  `hub_fens`, `hub_north`) are used by the telemetry and the save file, not as story flags.
- Scene ids follow the bible: `L_<id>` for levels; this document adds `S_<id>` for system scenes
  and `L_cs_<id>` for cutscene-only scenes.
- In ASCII maps: `#` wall or building edge, `.` open ground, `~` water, `=` road or path, `+` door
  or gate, `L` landmark, `?` optional content, `!` critical-path objective, `F` fast-travel point,
  `C` checkpoint or camp fire, `P` the player's start.

---

## 1. The world structure: decision and justification

### 1.1 Decision

The game is built as **linear story missions joined by five semi-open hub regions**.

- A **mission** is a level built for one chapter or one side quest. It has a start, a direction and
  an end. The player cannot wander off; side paths exist only as alternate and secret routes to the
  same objective (as in the act documents' "main / alternate / secret" routes).
- A **hub region** is a free-roam area the player lives in between missions: a home, a town or a
  stretch of country with people to talk to, services, side quests and activities, and doors out to
  missions and to small satellite areas. Each hub is used in one act (Jorvik in two), is visited
  more than once, and **changes state between visits**: the season, the light, who is there and how
  they treat you.
- **Haldwick** is neither: it is the mission level that opens the game (867), hosts the finale (884)
  and holds the playable ending vignettes. It is built once and re-dressed.
- The story moves in one direction across England (Northumbria, Wessex, the Fens, Northumbria again)
  and never returns to an earlier act's hub, except Jorvik, which the Act IV muster reuses on
  purpose (the army gathers where the Act I Thing was held).

### 1.2 Options considered

| Option | What it would mean | Gains | Costs and risks | Verdict |
|---|---|---|---|---|
| **A. Open world** (one continuous England) | ride anywhere, any time | freedom; "big" feel | the story spans 17 years and four seasons per act, so one world would have to change constantly; huge empty distances break the budget's anti-padding rules (7.3: empty travel is subtracted); far too much terrain for placeholder art; the plot's windows (Yule, Midsummer, the Witan) need the player in one place at one time | **rejected** |
| **B. Pure linear** (chapter after chapter, no free roam) | missions only, side quests as menu items | cheapest; tight | the 275 typical side minutes (budget 4.4) need places to live; the prototype's hubs (`hub_winter`, `hub_spring`) already prove the "breathing room" rhythm (budget 6); no sense of home, court or camp | **rejected** |
| **C. Hub and mission** (chosen) | missions for the story's set pieces; small, dense hubs between them that change with the story | every hub minute is near content; the same geometry is reused in several states, which is cheap content (a new season costs dressing and lighting, not a new level); hubs carry the side quests' windows; fits Unity scene-per-region loading | hubs must be dense and must really change between visits, or they feel like corridors with shops | **chosen** |
| **D. One big hub** (a home base the whole game) | a single camp travelling with the army | fewest scenes | contradicts the story: Ulfr loses his home in Ch 5, lives as a hostage in Act II and as a fugitive in Act III; one base would flatten that | **rejected** |

### 1.3 Why this structure gives 10+ hours of real content and no padding

1. **Hubs hold the side content.** All 21 side quests, 16 activities and the 3 scheduled companion
   pieces (459 completionist minutes, 275 typical) start in a hub or in a satellite reached from one. Without hubs those minutes have
   nowhere to live (section 12).
2. **Hubs are small enough to stay dense.** H1–H3 can be crossed in about 70 s to 2.4 min at a jog
   (budget 1.2). Every hotspot is a short jog from the last, and section 3.7 places a discovery
   or an ambient scene within about 30 s anywhere a player can walk, which is the budget's test for
   exploration that counts (7.3).
3. **The larger hubs have fast travel and road events.** The Fens (1.5 × 1.2 km) and the
   Northumbria road (3 × 4 km) need travel, so they get fast travel once a place is found, a "fen
   moment" every 60 s of punting (act3 2.4) and a road event every 40–60 s of riding (act4 3.5).
4. **Repeat visits are new content, not backtracking.** The steading at Yule and in spring rain,
   Cyneburh in summer, autumn, Christmas and fire, the Fens frozen and thawed: each state has new
   people, new talks and new quests, so the padding rule against backtracking (7.3 rule 2) is not
   triggered ("new dialogue, enemies or a changed state make it content again").
5. **No region is revisited without a reason.** The game never sends the player back to an earlier
   act's hub. Jorvik's second visit is a 4-minute critical-path muster beat on a re-dressed field.
6. **Missions keep the critical path tight.** The 482 critical minutes are measured chapter by
   chapter in the act documents. Hub transit and menus are not counted as content; the tracker
   reports them separately (budget 1.6; audit pass 2, F7).

### 1.4 What "semi-open" means here

| Rule | Detail |
|---|---|
| **Bounded** | each hub has a visible, story-true edge: a river, a wall, a forest, the reed-sea, the sea. Leaving the edge offers a travel cut or a companion line calling you back; there are no invisible walls in open ground |
| **Windowed** | each visit is a window (section 3.8). Content open in a window is listed on the hub's board, and the next chapter's start warns what will close |
| **Story-gated areas** | parts of a hub can be closed by story (Cyneburh's gates in Ch 6–7, the Fens north of the watch-willow in Ch 11). A closed area is closed by a person or an event, never by a locked door with no reason |
| **One bed, one stash, one board** | each hub has a bed (save, rest, time of day), a stash chest (shared across the game), and a board that lists open content |
| **Critical path inside a hub** | when a chapter is played inside a hub, the hub's other content is paused for that chapter (people are busy, gates shut) and returns in the next window |
| **No grind** | services sell and repair; no resource needs farming to pass a gate (budget 7.3 rule 3). Activities have a fixed number of authored instances (budget 4.3) |

### 1.5 Changes made in this document

Each change needs design sign-off. None renames a flag, changes an ending condition or adds
budget minutes.

| # | Change | Was | Why |
|---|---|---|---|
| W1 | **Five hub regions** named and given region ids (H1–H5). **Jorvik becomes a hub region** with four states (Act I town in winter and in spring, the Ch 4 Thing camp, the Act IV muster). | budget: five hubs counted as winter steading, spring steading, Cyneburh, Fens, Northumbria road; Jorvik "both (Ch 4 camp is a small hub)" | SQ1 already needs Jorvik's town in winter and spring, and the Act IV muster reuses its Thing-field; one scene family serves all of them. The steading's winter and spring hubs are one region (H1) in two states |
| W2 | **Steading size:** a **250 × 250 m core** (budget 1.2) that contains act1's built map (220 × 160 m), the holmgang field and the jetty, inside a **1.2 × 0.6 km riding ring** of home-fields (the ford, the district Thing-mound, the Hagwood trail-marker, the Wealdham road head, the river road). | budget 250 × 250 m; act1 220 × 160 m | both numbers hold; the ring is needed because SQ3's ford is ~600 m away and A4's trail-marker is "within 60 s of the gate at a canter" (≈ 540 m), in opposite directions |
| W3 | **Haldwick size:** the burh is about **260 × 180 m** (close to budget 1.2's 300 × 200); the Ch 15 level with the neck of the headland and the moor road is **600 × 450 m** (act4 4.1). | two numbers | both describe different extents |
| W4 | `L_sigtrygg_steading_871` and `L_sigtrygg_steading_875` are built as **state layers** on `L_sigtrygg_steading`, not as separate full scenes. Ids kept. | act1: separate scenes | one geometry, three ages; the 871 walk then really teaches the hub layout (act1 4.3) |
| W5 | `L_jorvik_thingfield` is a **state layer** of `L_jorvik` (play fenced to its 200 × 150 m field). Id kept. | act4: a separate slice | reuses the Ch 4 Thing-field geometry |
| W6 | The six `L_epi_<ending>` scenes are **additive layers on `L_haldwick_884`** (act4 4.1 already calls them layers; act4 section 12 lists them as scenes: both hold, a layer is a scene). The Red ending's layer, which act4 4.1 calls `_grave`, is the scene `L_epi_red`. The Hall ending's coda in 900 gets its own small cutscene-only scene `L_cs_hall_coda_900`. | act4: "`L_epi_<ending>` × 6" and "`_grave`" | one hall, one kit (act4 4.1 rule); the 900 room is a minster that does not exist in 884 |
| W7 | **SQ3's "district Thing-mound below Jorvik"** is a low mound with a ring of stones on the east bank by the ford, where the river road runs down to Jorvik, inside the H1 ring; Grimkell the Lawspeaker presides. | unplaced | the bible calls Grimkell "lawspeaker of the district Thing near the steading"; placing it by the ford keeps SQ3 in one region and costs one small set |
| W8 | **Cyneburh parole ends at the end of Ch 7**, not at the start of Ch 8: Eadric grants "the freedom of the gates" once the poison trail is followed (new flag `a2_parole_lifted`). | act2 2.1: parole Ch 6–7, free passage from Ch 8 | act2 9.1 opens SQ11 (Selwood) at the end of Ch 7, which needs the gates open |
| W9 | `L_haldwick_harbour` (the village, jetty and sea stair) is **one additive scene shared** by the Ch 15 sea route and the Act IV hub (SQ19 part C, SQ21). | act4: a route layer, and the village also listed in the road hub | one village, built once |
| W10 | `L_northumbria_road` streams **12 cells of 1 × 1 km** (act4 3.1). | act4 section 12 says "250 × 333 m each" | 12 cells of 250 × 333 m cover only 1 km²; the region is 3 × 4 km |
| W11 | `L_haldwick_cliffs` (SQ5, Act I) is built from **the same terrain tile** as the road hub's cliff cell (Wulfstan's hut, Act IV), dressed for spring 883. | two places with one id | the bible gives one place id for both visits |
| W12 | **Hub time never passes by itself.** Hubs use authored time slots; resting at a bed moves to the next slot. Time-gated content shows a sun or moon icon on the board. | unstated | no waiting is ever needed (budget 7.3 rule 4) |
| W13 | **Service NPCs added** (smiths, healers, traders) where the sources name a service but no person: section 15. | unnamed | every service needs a person and a place |
| W14 | **One global stash**, opened at any bed. | act2: a chest per lodging | the player never loses gear by changing act |
| W15 | **No respec on the Northumbria road**: Thordis on the Thing-field (Ch 14 beat 1) stays the last respec before the finale, as act4 says. Healing on the road never fails: a generic camp leech heals for 10 a wound whatever the faction tiers. | act4: Thordis beat 1 only; healing by faction | keeps act4's rule; the leech is a safety net so no player is stuck with a lame leg before Ch 15 |
| W16 | **Price baseline and modifiers** (section 3.4) are proposals for the economy pass. | none | services need numbers to be built and tested |

---

## 2. The world map and the progression

### 2.1 The map of the whole game

England is shown as the player sees it on the **saga map** (the pause-menu map and the travel-cut
background). It is not walkable; it shows where each region sits and the route of the story.
Distances are real-world approximations, used only for the travel-cut lines ("nine days to
Wessex"), never for play time.

```
                         N
                         ^           NORTH SEA
   . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . .
   .  [PICTISH FORT, 879]                                              .
   .   flashback only (A2)       (H5) THE NORTHUMBRIA ROAD  3 x 4 km    .
   .                              Tees crossing ... Wear-mouth ferry    .
   .                              ... HALDWICK (headland, the sea)  <---- Prologue 867,
   .                              ... HALDWICK CLIFFS (SQ5, Act I)       .  Ch 15-16, Epilogue
   .                                     ^                               .
   .                                     |  Ch 14: "the road north", 3 weeks
   .                                     |                               .
   .        (H1) THE OUSE LANDS  ---- 20 s ----  (H2) JORVIK             .
   .        Sigtrygg's steading         river      camp, market, Thing-field
   .        Hagwood, Wealdham, the grove           (Ch 4; Act IV muster)  .
   .            |   \__ sail north 1 day: ST CUTHRED'S (Ch 2), coast      .
   .            |                                                         .
   .            v  Ch 5 march south, 6 days                               .
   .        ASHBY ROAD -> ASHBY FORD (Ch 5, the Mercian border)           .
   .            |                                                         .
   .            v  Ch 6 cart west, 9 days      (H4) THE FENS 1.5 x 1.2 km  .
   .                                           Hartsey, Stowmere, the     .
   .                                           Crossings, Holm, deep fens .
   .                                           Whitestone Hill (Ch 13)    .
   .                                              ^                       .
   .  (H3) CYNEBURH (Wessex)  -- Ch 10 fire, flight east 5 days --+       .
   .  Selwood, Thornford, Somerset road, Brueford                         .
   . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . . .
                                                         SOUTH
```

The route draws a loop: north (Haldwick) → the Ouse lands and Jorvik → south-west to Wessex →
east to the Fens → north again to Haldwick. The player sees the same headland at the start and at
the end of the game: the loop is the shape of the story ("a wolf of two bloods comes home").

### 2.2 The progression, chapter by chapter

**Read this table as:** where each chapter is played, the hub state before and after it, how the
player gets there, and whether earlier content closes.

"Transit" is the budget's ~2 minutes per hub visit, already counted in the next chapter's E
(budget 1.6). "PONR" is a point of no return: content that closes for good. The game warns at
each one (section 3.8).

| # | Chapter (budget min) | Date | Played in | Type | Region | Arrives by | Leaves by | Hub window after | PONR |
|---|---|---|---|---|---|---|---|---|---|
| 1 | Prologue (35) | Oct 867; 871; Aug 875 | `L_haldwick_867` → `L_sigtrygg_steading` + `_871` → `_875` → `L_first_raid_farmstead` | mission + hub layers | Haldwick, H1 | new game | `cs_pro_seven_winters` montage | — | Haldwick 867 (cannot return; Act IV rebuilds it) |
| 2 | Ch 1 Ulfr Sigtryggsson (24) | Yule 882 | `L_sigtrygg_steading` + `_yule` + `_ch01`; `L_sacred_grove` | hub played as mission | H1 | chapter card | holmgang at dawn | **H1 winter window** (`hub_winter`) | — |
| 3 | Ch 2 The Monastery Raid (30) | early spring 883 | `L_sea_wolf_voyage` → `L_st_cuthreds` | linear | coast | the jetty, *Sea-Wolf* sails | `cs_ch02_voyage_home` | — | **winter-only content closes** (SQ2, A5 Yule games, winter A1 talks) |
| 4 | Ch 3 The Old Man in Chains (22) | spring 883 | `L_sigtrygg_steading` + `_spring` + `_ch03` | hub played as mission | H1 | `cs_ch03_homecoming` | `cs_ch03_release` or the buy | **H1 spring window** (`hub_spring`), Jorvik town open | — |
| 5 | Ch 4 The Spear-Thing (28) | Midsummer 883 | `L_jorvik` + `L_jorvik_thing` (+ `L_jorvik_ruins_night`) | hub played as mission | H2 | travel cut by river (20 s) | `cs_ch04_end` | — (Ch 5 follows at once) | **the spring window ends** when Ch 4 starts; quests still open resolve at the end of Act I as `side-content.md` says ("closes after Ch 5") (section 4.12) |
| 6 | Ch 5 The Ford at Ashby Ridge (26) | Aug 883 | `L_ashby_road` → `L_ashby_ford` | linear | Mercian border | march card "six days south" | `cs_ch05_cart` | — | **Act I and the Ouse lands close for good** |
| 7 | Ch 6 Heathen in a Christian Hall (21) | late Aug 883 | `L_cyneburh` + `_summer` | hub played as mission | H3 | cart, `cs_ch06_cart` | baptism, beat 6 | **Cyneburh summer window** (inside the walls only, parole) | — |
| 8 | Ch 7 The Ealdorman's Welcome (25) | Sep 883 | `L_cyneburh` + `_autumn` | hub played as mission | H3 | chapter card | `cs_ch07_lookback`; parole lifted (W8) | **Cyneburh autumn window**; ride-outs open | — |
| 9 | Ch 8 The King's Errand (24) | Oct 883 | `L_cyneburh` (2) → `L_somerset_road` (5) → `L_brueford` (17) | linear | H3 satellites | the stables, ride card | `cs_ch08_return` | **Cyneburh autumn window 2** (SQ12, B3 open) | — |
| 10 | Ch 9 Proof (30) | Christmas 883 | `L_cyneburh` + `_christmas` + `L_ch09_lists`/`L_ch09_witan` | hub played as mission | H3 | chapter card | the Witan's verdict | short **Christmas window** (~8 typical min) | **the Witan door** closes SQ7–SQ12 and B-activities (the board says so) |
| 11 | Ch 10 Twelfth Night (26) | 5–6 Jan 884 | `L_cyneburh` + `_christmas` → `_burning` | hub played as mission | H3 | chapter card | `cs_ch10_dawn`, flight east | — | **Act II and Cyneburh close for good** |
| 12 | Ch 11 The Fen Kingdom (30) | Jan–Feb 884 | `L_fens` + `L_fens_frozen` | hub played as mission | H4 | punt card "five days east" | `cs_ch11_night_raid` | **Fens frozen window** | — |
| 13 | Ch 12 Sigtrygg's Truth (20) | late Feb 884 | `L_fens` + `_frozen` + `L_swanholm` | hub played as mission | H4 | chapter card | thaw swap behind the next card | **Fens thaw window** | **SQ14 closes when Ch 12 starts** (deadline); frozen-only content closes |
| 14 | Ch 13 The Whitestone Hill (36) | Apr 884 | `L_whitestone_hill` | linear | Fen edge | `cs_ch13_march` from the war-board | `cs_ch13_victory` | — | **Act III and the Fens close for good** |
| 15 | Ch 14 The Road North (22) | May 884 | `L_jorvik` + `L_jorvik_thingfield` (4) → `L_northumbria_road` (18) | hub played as mission | H2, H5 | chapter card | the war council's map table | **Northumbria road window** (from the Tees, beat 3, to the map table) | **the map table** closes SQ19–SQ21 and D-activities |
| 16 | Ch 15 The Siege of Haldwick (35) | 23 Jun 884 | `L_haldwick_884` + one route layer (`L_h884_*`) | mission | Haldwick | the chosen route | the hall | — | **the hub closes for good** |
| 17 | Ch 16 Blood Price (28) | 24 Jun 884 | `L_haldwick_884` + `L_h884_finale` | mission | Haldwick | continuous | `cs_ch16_answer` | — | the ending is fixed |
| 18 | Epilogue (20) | Jun–Dec 884 (and 900) | one `L_epi_<ending>` layer on `L_haldwick_884`; `L_cs_hall_coda_900` | mission (vignette) | Haldwick | `EpilogueDirector` | credits | — | — |

**Sum:** 35 + 24 + 30 + 22 + 28 + 26 + 21 + 25 + 24 + 30 + 26 + 30 + 20 + 36 + 22 + 35 + 28 + 20 =
**482 min**, the budget's critical path (budget 2; audit pass 2 added 1 minute each to Ch 6 and Ch 13).

### 2.3 Region transitions

Every move between regions is a **travel cut** or a **chapter card**, never a walk. Both hide
the loading of the next region behind story content.

| Transition | Kind | Length | What the player sees | Loading done behind it |
|---|---|---|---|---|
| Haldwick 867 → steading 871 | cutscene | `cs_pro_carried` (in Prologue K) | the boy in a cart under a sealskin; snow, then spring | unload `L_haldwick_867`; load `L_sigtrygg_steading` + `_871` |
| 871 → 875 | cutscene | `cs_pro_875` | the same yard four summers later | swap `_871` → `_875` |
| steading → farmstead (875) | cutscene | in Prologue K | the boat rowing up a Saxon river at dawn | load `L_first_raid_farmstead` |
| farmstead → Ch 1 | montage | `cs_pro_seven_winters` | seven winters on the saga map, the boy becoming the man | load the base steading + `_yule` + `_ch01` |
| steading ↔ Jorvik (Act I) | travel cut | 15–20 s | a sledge on the frozen Ouse (winter) or a rowing boat (spring), a companion line | swap regions; base steading unloaded, `L_jorvik` + town state loaded |
| steading → *Sea-Wolf* (Ch 2) | play | the jetty boarding (Ch 2 E) | the voyage is played | load `L_sea_wolf_voyage` |
| St Cuthred's → steading (Ch 3) | cutscene | `cs_ch02_voyage_home`, `cs_ch03_homecoming` | the ship in rain; the yard at night | swap `_yule` → `_spring`, add `_ch03` |
| steading → Jorvik (Ch 4) | travel cut | 20 s | Sigtrygg's ships on the river at Midsummer | load `L_jorvik` + `L_jorvik_thing` |
| Jorvik → Ashby (Ch 5) | chapter card | card + march line | the army leaves by the south road | load `L_ashby_road` |
| Ashby → Cyneburh (Ch 6) | cutscene | `cs_ch06_cart` | the cart, Wessex hills, the burh's south gate | load `L_cyneburh` + `_summer` |
| Cyneburh → ride-outs (Ch 8 and Act II windows) | travel cut | 15–20 s | riding out of the East or South Gate | load the satellite scene; keep `L_cyneburh` unloaded |
| Cyneburh → the Fens (Ch 11) | chapter card | card + punt line | the flight east in snow; the reed-sea | load `L_fens` + `_frozen` |
| Fens → Whitestone (Ch 13) | cutscene | `cs_ch13_march` | the host leaving Hartsey at dusk | load `L_whitestone_hill` |
| Whitestone → Jorvik (Ch 14) | chapter card | card | May; the host on the Thing-field | load `L_jorvik` + `L_jorvik_thingfield` |
| Jorvik → road (Ch 14 beat 2) | travel cut | 20 s | the host on the north road | load `L_northumbria_road` (streaming cells) |
| road → Haldwick (Ch 15) | cutscene | `cs_ch14_last_night`, route intro | the camp asleep; the route begins | load `L_haldwick_884` + the route layer |
| Haldwick → Epilogue | fate cards | `L_cs_saga_montage` | the ending's fate cards | load the `L_epi_<ending>` layer |

### 2.4 The world in numbers

| Region | Playable size | Walkable or rideable ground | Hub states | Visits (windows) | Critical min | Side min (all / typical) |
|---|---|---|---|---|---|---|
| H1 The Ouse lands | core 250 × 250 m in a 1.2 × 0.6 km riding ring; satellites | ~0.72 km² + satellites | 871, 875, Yule, spring | Prologue, Ch 1, winter window, Ch 3, spring window | 54.5 | 114 / 66.5 |
| H2 Jorvik | 500 × 350 m | ~0.15 km² | town winter, town spring, Thing camp, Act IV muster | winter and spring windows (SQ1's town part), Ch 4, Ch 14 beat 1 | 32 | 14 / 10.5 |
| H3 Cyneburh | 400 × 300 m burh in 700 × 550 m of meadow and downs; satellites | ~0.39 km² + satellites | summer, autumn, Christmas, burning | Ch 6–10, three windows | 104 | 137 / 83 (incl. SQ-R1 and Leofrun's memory) |
| H4 The Fens | 1.5 × 1.2 km | ~1.8 km² (mostly water and ice) | frozen, thaw | Ch 11–12, two windows | 50 | 120 / 67 (incl. Sigtrygg's flashback) |
| H5 Northumbria road | 3 × 4 km | ~12 km² streamed | day, dusk, eve | Ch 14, one window | 18 | 74 / 48 |
| Haldwick | 600 × 450 m level; burh ~260 × 180 m | — | 867, 884 night / burning / dawn, six epilogue layers | Prologue, Ch 15–16, Epilogue | 103 | 0 |
| Linear missions | 90 × 70 m to 1 × 0.4 km | — | — | once each | 120.5 | 0 (side-quest levels counted under their hub) |
| **Total** | | | | | **482** | **459 / 275** |

### 2.5 Points of no return and how the game warns

| PONR | Closes | Warning |
|---|---|---|
| Ch 2 starts (the *Sea-Wolf* sails) | SQ2 (`sq_odin`), A5 Yule games, winter-only A1 talks; SQ1/SQ3/SQ4 pause until spring | the war-arrow board in the longhall: "The *Sea-Wolf* sails at first light. The Yule fires go out." The jetty prompt asks "Sail now?" with a list of what closes |
| Ch 4 starts | the last free play in Act I: SQ1, SQ3–SQ6, A1, A3, A4 can no longer be started or continued; open quests resolve at the end of Act I as `side-content.md` says | board line "Midsummer. The Thing at Jorvik." and the same prompt at the river boat |
| Ch 5 starts (end of Ch 4) | Act I; the Ouse lands; Jorvik town | the end of Ch 4 has no free play; the warning is shown at the Ch 4 prompt (one prompt for both) |
| The Witan door (Ch 9 beat 4) | SQ7–SQ12, B1–B4 (B4 memories that are not found are lost) | Cyneburh board: "The Witan meets at the Christmas court." and a prompt at the Witan hall door |
| Ch 10 starts | Cyneburh | — (the Christmas window ends at the Witan) |
| Ch 12 starts | SQ14 (deadline), frozen-only content (skating races, ice fishing in C1–C3) | war-board in the war-tent: "The fever will not wait for Sigtrygg." |
| The march (Ch 13) | SQ13, SQ15–SQ18, C1–C4; the Fens | war-board; the march prompt lists what closes |
| The map table (Ch 14 beat 5) | SQ19–SQ21, D1–D3, the road | the map table prompt: "When we leave this table, we march." |
| Ch 15 starts | everything; from here the game is the finale | the "last night" camp scene; a save is made before it |

### 2.6 Where the 482 critical minutes are played

**Assumptions:** a chapter's minutes are counted in the scene where they are played, from the beat
tables in the act documents. Chapters that move between scenes are split by their beats.

| Chapter | Scene (minutes) | Region |
|---|---|---|
| Prologue 35 | `L_haldwick_867` 20 · steading `_871` 5 · steading `_875` 3.5 · `L_first_raid_farmstead` 4.5 · cutscene transitions 2 | Haldwick 20; H1 8.5; linear 6.5 |
| Ch 1 24 | steading `_yule` + `_ch01` 20 · `L_sacred_grove` 4 | H1 24 |
| Ch 2 30 | `L_sea_wolf_voyage` 6 · `L_st_cuthreds` 24 | linear 30 |
| Ch 3 22 | steading `_spring` + `_ch03` 22 | H1 22 |
| Ch 4 28 | `L_jorvik` + `L_jorvik_thing` (+ ruins at night) 28 | H2 28 |
| Ch 5 26 | `L_ashby_road` 13 · `L_ashby_ford` 13 | linear 26 |
| Ch 6 21 | `L_cyneburh` + `_summer` 21 | H3 21 |
| Ch 7 25 | `L_cyneburh` + `_autumn` 25 | H3 25 |
| Ch 8 24 | `L_cyneburh` 2 · `L_somerset_road` 5 · `L_brueford` 17 | H3 2; linear 22 |
| Ch 9 30 | `L_cyneburh` + `_christmas` + `L_ch09_*` 30 | H3 30 |
| Ch 10 26 | `L_cyneburh` + `_christmas`/`_burning` 26 | H3 26 |
| Ch 11 30 | `L_fens` + `_frozen` 30 | H4 30 |
| Ch 12 20 | `L_fens` + `_frozen` + `L_swanholm` 20 | H4 20 |
| Ch 13 36 | `L_whitestone_hill` 36 | linear 36 |
| Ch 14 22 | `L_jorvik` + `L_jorvik_thingfield` 4 · `L_northumbria_road` 18 | H2 4; H5 18 |
| Ch 15 35 | `L_haldwick_884` + route layer 35 | Haldwick 35 |
| Ch 16 28 | `L_haldwick_884` + `L_h884_finale` 28 | Haldwick 28 |
| Epilogue 20 | `L_epi_<ending>` 20 (one ending per playthrough) | Haldwick 20 |

| Region | Critical minutes | Share |
|---|---|---|
| H1 The Ouse lands (incl. the grove) | 8.5 + 24 + 22 = **54.5** | 11% |
| H2 Jorvik | 28 + 4 = **32** | 7% |
| H3 Cyneburh | 21 + 25 + 2 + 30 + 26 = **104** | 22% |
| H4 The Fens | 30 + 20 = **50** | 10% |
| H5 Northumbria road | **18** | 4% |
| Haldwick | 20 + 35 + 28 + 20 = **103** | 21% |
| Linear missions | 6.5 + 30 + 26 + 22 + 36 = **120.5** | 25% |
| **Total** | **482** | 100% |

So **258.5 of the 482 critical minutes (54%) are played inside hub regions**, often as hubs
dressed for a mission. Hub geometry is the game's main reusable asset, and must be built and
lit to that standard.

---

## 3. Shared hub rules

Every hub is built from the same parts and follows the same rules, so the player learns them once
in the steading and uses them for the rest of the game.

### 3.1 Hub anatomy

| Part | Rule | Unity |
|---|---|---|
| **Arrival point** | where a travel cut or chapter card puts the player; always within 20 s of a companion with something new to say | `SpawnPoint` per entry, chosen by `StoryState` |
| **Bed** | saves the game; advances the time slot (3 s fade, section 11.2); opens the stash; rests away camp wounds (cracked ribs, head blow; combat doc 1.8) | `RestPoint` |
| **Stash** | one global chest (W14). Always at the bed | `StashService` |
| **Board** | one per hub: the in-world list of open content (act1 calls it the war-arrow board; section 3.8). Reading it costs nothing and marks the journal | `HubBoard` + `JournalService` |
| **Services** | smith, healer, priest or godi, trader, training ground (3.2). Each is a named person at a fixed place, open in stated time slots | `ServiceNPC` + `ShopDef` |
| **Talk spots** | companion hotspots (A1, B1, C4, D1) placed where the act docs say | `DialogueTrigger` |
| **Discoveries** | small findable things: memory objects (B4), journal entries, loot caches, overheard scenes, view-points. Spaced so one is within about 30 s of any walkable point (3.7) | `Discoverable` |
| **Exits** | each exit is a person or an object (stables, jetty, landing stage, gate) with a prompt naming the destination and its travel time | `ExitPoint` + `TravelService` |
| **Map** | the hub map (pause menu, Map tab) shows the hub, its services, discoveries found, quest markers and exits. No minimap; a compass strip with the next objective (option: off) | `HubMapView` (UI Toolkit) |
| **Edge** | a story-true edge (1.4). Walking to it plays a companion line, then a soft turn-back | `HubBoundary` volumes |

### 3.2 Services catalogue

Five kinds of service. Each hub section lists who offers which and where.

| Service | What it does | Rules |
|---|---|---|
| **Smith** | buy and sell weapons, armour, shields; **repair** (restores shield integrity and the notched-blade penalty); **upgrade** one tier (Common → Fine, Fine → Masterwork) for silver and the old item | stock is per smith and per tier (3.4); Masterwork axes only from Sigtrygg's smiths at Kin Honoured (bible 4.3); long mail and Fine swords from the royal armoury at Crown Honoured. Legendary items are never sold: they come from the story (the sword **Haldwick**, the grey-wolf axe) |
| **Healer** | cures **Broken shield arm** and **Lame leg** (combat doc 1.8); restores health to full; sells bandages and poultices | free, normal or refused by faction tier (3.5). A healer is never the only cure on the critical path: every mission that can cause these wounds has a free camp-healer scene or a checkpoint before the next fight |
| **Priest or godi** | (1) **respec** where the combat doc names one (Thordis; Abbess Hereswith); (2) the **rites** the story needs (baptism, blót, the holmgang law); (3) **one blessing per window**: a spoken blessing that gives +10 max health until the end of the next chapter (proposal; see 16, Q4). Faith matters: a godi will not bless a man who was sincerely baptised; a priest will not bless a man who refused baptism | blessings are once per window, so they cannot be farmed; their dialogue changes with the faction tier and the baptism flags |
| **Trader** | buys loot (all items except quest items), sells food, bandages, throwing axes, arrows, torches, a few trinket-less charms (cosmetic), and dyes for the cloak | prices follow 3.4. A trader can be a merchant, a market, a tinker or the camp quartermaster |
| **Training ground** | a practice ring with a named trainer. **Drills**: short authored exercises (30–60 s each) that teach one move from the skill trees; each drill gives XP **once** and then can be replayed without reward. Also a sparring bout with a companion (once per window) | drills are tutorials, not a grind. Their minutes are counted inside the activities and hub E budget (A1/B1 talks happen during sparring) |

### 3.3 Hours of service and the time slots

Each service is open in the slots listed in its hub section. Defaults:

| Service | Dawn | Day | Dusk | Night |
|---|---|---|---|---|
| Smith | — | open | open | closed (fire banked; you can still sell at the door) |
| Healer | open | open | open | open (healers are woken) |
| Priest or godi | open (rites) | open | open | the godi at the grove only |
| Trader or market | — | open | open (market packs up; half the stalls) | closed |
| Training ground | open | open | — | — |

A closed service never blocks a quest step, and the board shows when it opens. Resting at the bed
moves to the next slot in 3 s (section 11.2), so no one ever waits.

### 3.4 Prices (proposal for the economy pass)

**Assumptions (rebased in audit pass 2, F10):** silver is the only currency (the holmgang ransom
is "3 marks" = 3 × 64 = 192 silver pennies, combat doc 1.11; here 1 silver = 1 penny). The faction
model's replay of the prototype's Act I silver showed **74.8% of runs ending Act I with under 50
silver** (the ransom is rare and Act I spends on Cenwulf, the hammer and the feast), not the ~250
v1 assumed. So the economy is built on: **~50 silver at the end of Act I**, then **~150 per act**
(loot, quest rewards, Plunderer perk +20%), i.e. about 200 entering Act III and 350 entering Act IV.
Story prices are set to that curve:

| Story price | Act | v1 | Now | Why |
|---|---|---|---|---|
| Ch 9 ring bribe (Tidwine) | II | 40 | **25** | affordable on ~50 + Act II loot before Ch 9 |
| SQ18 Heron Gospel (buy) | III | 150 | **90** | about half of an act's silver, a real but possible sacrifice |
| SQ16 take-over payout | III | 300 | **120** | the temptation stays large next to the act's ~150 |
| Ch 14 food (buy) | IV | 100 | 100 | unchanged |
| SQ20 outbid the Frisians | IV | 200–250 | **120** | food + outbid (220) fits the ~350 entering Act IV with change for repairs |

The faction model credited +150 silver per act and did not re-model these prices; the economy pass
should replay them. Item prices below are unchanged.

| Item | Base price | Sold by |
|---|---|---|
| Bandage (cures Bleeding) | 3 | healers, traders |
| Food (restores 30 health) | 2 | traders, cooks |
| Poultice (restores 60 health) | 8 | healers |
| Throwing axe | 6 | smiths, traders |
| Arrows (12) | 4 | traders, the fletcher |
| Torch | 1 | traders |
| Common sword / axe / spear | 30 | smiths |
| Fine sword / axe / spear | 80 | smiths (Fine swords: royal armoury at Crown Honoured) |
| Masterwork axe | 150 | Sigtrygg's smiths at Kin Honoured |
| Round shield, Common / Fine | 10 / 25 | smiths |
| Wool tunic (5%) | 5 | traders |
| Gambeson (15%) | 25 | smiths, traders |
| Mail shirt (30%) | 90 | smiths |
| Long mail (40%) | 180 | royal armoury (Crown Honoured); Act IV camp at Crown Honoured |
| Lord's mail (45%) | not sold | story reward (act4) |
| Open helmet / spectacle helmet | 30 / 70 | smiths |
| Repair (per item) | 3 (shield), 5 (weapon), 8 (mail) | smiths; free at camp with Shield-Mender |
| Upgrade one tier | half the new tier's price + the old item | smiths |
| Healer: cure one serious wound | 10 | healers (free by tier, 3.5) |
| Respec | 200 (unchanged; on the rebased curve it is a deliberate sink, about one per game unless free at Church Honoured) | Thordis (Kin ≥ Neutral); Hereswith (Church ≥ Neutral; free at Church Honoured) |
| Selling | the buyer pays 40% of base price | any trader or smith |

**Faction price modifiers** (applied by the hub's owning faction; they stack only once: the worst
applicable modifier is used):

| Condition | Effect | Where |
|---|---|---|
| Kin Distrusted (≤ −10) | +20% | Kin land: the Ouse lands, Sigtrygg's tents at Jorvik (Ch 4), Ozur at the Kin fires (Act IV) |
| Army Distrusted (≤ −10) | +20% | Danish markets: Jorvik market, the Danish traders' row in Cyneburh, Stowmere's Danish half |
| Folk Distrusted (≤ −10) | +20% | villages: Wealdham, Thornford, Hartsey fen-folk, Stowmere's English half, Haldwick village, Frisa-wic's English booths |
| Folk Blood-Enemy (≤ −75) | nobody in a village sells to you | as above; smiths at Kin or Crown sites still sell |
| Crown Honoured (≥ 40) | the royal armoury opens (long mail, Fine swords) | Eadnoth's forge, Cyneburh; Act IV: Beornoth's wagon at the camp |
| Kin Honoured (≥ 40) | Masterwork axes | Ozur's smithy in the steading; Act IV: Ozur at the Kin fires (Kin ≥ 10 brings him) |
| Church Trusted (≥ 10) | monks heal free | minster infirmary, Hereswith's infirmary, chapel tents |
| Church Distrusted (≤ −10) | monks charge 10 a wound | as above |
| Church Hostile (≤ −40) | monks refuse; Wynstan may leave (story) | as above |
| Kin Trusted (≥ 10) | völva healing free | Thordis |
| Folk Trusted (≥ 10) | villages share food: free healing on the road | the road hub's farms; Hartsey fen-folk; Wealdham |

### 3.5 How faction standing changes a hub (shared rules)

Faction tiers change **who stands where, what they say and what they sell**. They never lock a
critical-path door. Each hub section has its own table; the shared rules are:

| Tier | Change visible in a hub |
|---|---|
| Trusted | named NPCs of that faction greet you by name; extra talk options (bible 4.3) |
| Honoured | that faction's best stock; one ambient scene of gratitude per hub (a gift, a song, a child named for you) |
| Sworn | that faction's people salute or bow; that faction's banner appears at your lodging |
| Distrusted | prices +20% on that faction's ground; guards of that faction follow you at 6 m in the hub ("guards watch you") |
| Hostile | that faction's services refuse you; one hub event per window (Kin: raiders at the camp; Army: a berserker ambush on a ride-out; Crown: a patrol tries to arrest you in Wessex; Church: monks refuse to heal; Folk: villagers report you, so one ride-out starts with an ambush) |
| Blood-Enemy | assassins on the night before the next mission (Act IV: the camp, act4 beat 6) |

### 3.6 Fast travel, travel cuts and riding maps

| Tool | Where | Rule |
|---|---|---|
| **No fast travel** | H1 core, H2, H3 | these hubs cross in 70 s to 2.4 min at a jog; fast travel would remove the walk past content |
| **Riding map** | H1 (stables), H3 (stables) | a list of unlocked satellite destinations; choosing one plays a **travel cut** (15–20 s riding shot with a companion line) and loads the satellite. Destinations unlock when a quest or activity first sends you there (`hub_ride_*`, `a2_ride_*`) |
| **River boat / sledge** | H1 jetty ↔ Jorvik water-gate | a 15–20 s travel cut; open in both Act I windows (`hub_ride_jorvik`) |
| **Landing stages** | H4: Hartsey, Sedgeholt, Stowmere, the Crossings | punt fast travel between found stages; a 6 s punting shot. Hartsey is known from the start; the others are found by landing there (`a3_landing_*`); the Crossings needs SQ13 done (act3) |
| **Waypoints** | H5: Tees crossing, Burnt Mill ford, Wear-mouth ferry, the camp, Wulfstan's hut, Frisa-wic | ride fast travel between found waypoints; a 6 s riding shot. Found by reaching them (`a4_waypoint_*`); the ferry needs `sq_oaths_beorhtel` (act4) |
| **Horse call** | H1 ring, H3 meadows, H5 | whistle (hold Interact on the horse key); the horse arrives within 8 s from out of sight. Not in towns |
| **Return to hub** | from any satellite once its content is done | an exit prompt at the satellite's start ("Ride home") plays the same 15–20 s travel cut |

**Travel-cut rule:** 20 s at most, with a companion line or ambient event, skippable after 3 s
(budget 7.3 rule 4). Loading must finish inside the cut; if it does not, a still frame with the
saga-map icon covers the rest (target: under 5 s extra on the minimum-spec PC).

### 3.7 Ambient life

The hubs must feel lived in without costing hours of authored scenes. `AmbientDirector` (**NEW**
system) drives it.

| Layer | What it is | Density | Authoring cost |
|---|---|---|---|
| **Schedules** | each named NPC has a place per time slot (4 places a day) and per hub state; generic NPCs (thralls, monks, fyrdmen) have role schedules (work, eat, pray, drill, sleep) | every named NPC in the hub tables | one `ScheduleDef` per NPC per state |
| **Work loops** | 20–40 s animated loops at work stations: the forge, the loom, the quern, the woodpile, the net-mending, the punt-pole, the eel trap, drill | 3–6 per 50 × 50 m of populated hub | shared animation set |
| **Barks** | 5–15 word lines when the player passes (2.5 m) or does something (draws a weapon in a hall, wears a cross in a Danish camp) | max one bark every 8 s in earshot; a bark is not repeated in the same window | 30–60 per hub state |
| **Overheard scenes** | 20–40 s two-person conversations that trigger when the player stands within 6 m; they tell the hub's news (the war, the season, the player's last choice) | 4–8 per hub state; each plays once | counted in A1/B1/C4/D1 or hub E |
| **Reactive moments** | people react to the player's flags: the yard falls silent if `bjarki_dead`; children follow you in Hartsey if Folk ≥ 40; Danish traders spit if Army ≤ −40 | 2–4 per hub state | flag-checked `AmbientEvent` |
| **Animals and weather life** | dogs, chickens, ravens, gulls, eels in the trap, the herd; smoke from roofs; snow falling off eaves | everywhere | shared prefabs |
| **Crowds** | markets and feasts: 30–80 low-cost NPCs with GPU instancing and LOD; only 8–12 near the player are full agents | markets, Thing camp, Christmas court, Hartsey | crowd system |

**The 30-second rule** (budget 7.3 "something findable within about 30 s"): from any walkable
point in a hub, the player can reach a discovery, a talk spot, a service, an overheard scene or a
work loop within 30 s at a jog (≈ 105 m; ≈ 75 m with the town route factor). Level design checks
this with a debug heat-map (section 14.6).

### 3.8 Windows and signposting

| Rule | Detail |
|---|---|
| **A window** | the free-roam time between two chapters. Each hub section lists its windows, what opens in each, and the typical minutes |
| **The board** | lists every open quest and activity in the hub, with an icon for time-gated content (sun or moon) and a red mark for content that closes at the next chapter |
| **Next chapter** | always started by a person or an object (Sigtrygg's "We sail at first light", the war-board, the Witan door). The prompt names what will close and asks to confirm |
| **Companion nudges** | if the player has done nothing new for 4 minutes, a companion suggests the nearest open content (one line; option: off) |
| **No hidden closes** | everything that closes is on the board first. The only exception is the deliberate SQ14 deadline, shown on the board in red from the moment it opens |

### 3.9 Saving in hubs

| Event | Save |
|---|---|
| Arriving in a hub | autosave |
| Resting at the bed | manual save slot + autosave |
| Starting a side quest, finishing a step | autosave (`CheckpointService`) |
| Before a chapter prompt is confirmed | autosave named "Before <chapter>" (kept in a separate slot so a player can go back to the window) |

---

## 4. Hub 1: The Ouse lands (Sigtrygg's steading), Act I

### 4.1 Role

The steading is **home**: the place the player is taught to read, the place that changes most
over the game's first hour (867 snow, 871, 875, Yule 882, spring 883), and the place lost for
good when Act I ends. Everything else in the game is measured against it. It is a **small,
dense, warm** hub: one big hall, a yard, a smithy, a river, a hill, and a ring of home-fields
the player rides out through to Hagwood, Wealdham, the ford and (by boat) Jorvik.

| | |
|---|---|
| Region id | `hub_ouse` |
| Place ids | `sigtrygg_steading`, `sacred_grove`, `hagwood`, `wealdham`, `haldwick_cliffs` (SQ5), `pictish_fort` (A2 flashback) |
| Scenes | `L_sigtrygg_steading` (base terrain and buildings, core + ring); state layers `L_sigtrygg_steading_871`, `_875`, `_yule` (**NEW**), `_spring` (**NEW**); mission layers `_ch01` (**NEW**), `_ch03` (**NEW**); satellites `L_sacred_grove`, `L_hagwood`, `L_wealdham`, `L_haldwick_cliffs`, `L_pictish_fort` |
| Visits | Prologue 871 and 875 (critical, 8.5 min); Ch 1 (24); **winter window** (`hub_winter`); Ch 3 (22); **spring window** (`hub_spring`) |
| Critical minutes | 54.5 |
| Side minutes (all / typical) | 110 / 64.5 (section 4.12) |
| Owning faction | Kin (prices, guards); Folk for Wealdham and the thralls |

### 4.2 Layout and size

| Extent | Size | Contents | Movement |
|---|---|---|---|
| **The built steading** (act1 5.3) | 220 × 160 m | gate, yard, longhall, smithy, pen and byre, stables, brewhouse, watch hut, kitchen and weaving house, storehouse, boat-shed, jetty | on foot; crossing it takes ~63 s at a jog (220 m) |
| **The core** (budget 1.2) | 250 × 250 m | the built steading plus the hill path's lower half, the holmgang field on the riverbank, the practice ground, the fold and the barley strips | on foot; ~70 s across at a jog |
| **The riding ring** (W2) | 1.2 km W–E × 0.6 km S–N | the Ouse and its bend, the ford with the district Thing-mound, the Hagwood trail-marker, the Wealdham road head, the lookout rise, Ragnhild's stone site on the bank, the river road east toward Jorvik | horse (call it anywhere outside the walls); ~2.2 min across at a canter (1,200 m ÷ 9 m/s) |
| **Satellites** | see 4.9 | the grove, Hagwood, Wealdham, the Haldwick cliffs, the Pictish fort | the hill path (grove); riding map or ride-through (Hagwood, Wealdham); jetty boat (cliffs, Jorvik); hearth story (fort) |

**Ring coordinates** (metres from the ring's south-west corner; x east, y north):

| Point | x, y | From the gate (straight line) | Notes |
|---|---|---|---|
| Steading gate | 600, 220 | — | wolf-head gate-posts |
| Longhall door | 690, 285 | 110 m | the hub's centre; most distances below are from here |
| Jetty | 760, 190 | 165 m | the boat to Jorvik; the *Sea-Wolf* (Ch 2); Halli's boat (SQ5) |
| Holmgang field | 800, 175 | 205 m | 40 × 30 m on the bank; frozen in winter |
| Hill path foot / grove | 700, 350 / 690, 500 | 165 m / 295 m | 150 m path, lantern posts every 30 m |
| Lookout rise (act1 L3) | 760, 470 | 300 m | where Sigtrygg watched in Ch 3; a view-point over the whole ring |
| Ragnhild's stone site (SQ4) | 900, 165 | 305 m | the river bank where Eydis raises her mother's stone |
| The ford and the district Thing-mound (SQ3) | 1150, 110 | 560 m (≈ 600 m along the river) | the ford ambush; the Thing-mound on the east bank by the Jorvik road (W7) |
| Hagwood trail-marker (A4, SQ4) | 60, 260 | 540 m | the wood's edge; the exit to `L_hagwood` (A4: "within 60 s of the gate at a canter") |
| Wealdham road head (SQ6) | 250, 560 | 490 m | the exit to `L_wealdham` |
| River road east | 1200, 140 | 610 m | the ring's east edge; a companion line turns you back ("Jorvik's a day by road. Take the boat.") |

```
 y=600 ------------------------------------------------------------------------------------
      |  Wealdham road head F>(L_wealdham)            lookout rise L3 (view-point)          |
      |   =                                     grove (L_sacred_grove) ^                     |
      |    =     sheep fold     barley strips         hill path ||                           |
      |  ?A4      =                         +------------- core 250 x 250 -----------+        |
      |  cairn ?   =                        |  [built steading 220 x 160: act1 5.3]   |       |
 y=300|<F Hagwood   ======= west track ======+ gate   yard   LONGHALL   stables        |       |
      |  trail-marker                       |  smithy  pen/byre  brewhouse  boat-shed |        |
      |  (A4, SQ4 exit)     ? hunting hide   |  watch hut                jetty ~       |       |
      |                                     +--------------------- holmgang field ---+        |
 y=150|~~~~~~~~~~~~~~~~~~~~~~ the Ouse (frozen at Yule) ~~~~~~~~~~~~~~ ? Ragnhild's stone ~~~~ |
      |                                                         ~~~~~~~~~~ ford ! Thing-mound F>|
 y=0  ------------------------------------------------------------------------------------ x=1200
       F> = exit (riding map / travel cut)   ? = discovery   ! = side-quest objective
```

### 4.3 Districts and landmarks

| # | Area | Size | Landmarks (read from a distance) | Function |
|---|---|---|---|---|
| 1 | Gate and road | gate 4 m; road 120 m | the wolf-head gate-posts (Sigtrygg's grey wolf); the watch hut with its horn | arrivals; Kolr's challenge (SQ3); Wigheard (SQ6); Dudda the Tinker (spring) |
| 2 | The yard | 60 × 40 m | the Yule bonfire (winter) / the maypole stump and the mud (spring); the knife-throwing post; Asgeir's practice ring | training; A5; companions pass through |
| 3 | The longhall | 45 × 12 m | the long hearth; Sigtrygg's high seat under the shields of eleven walls; Thorvald's god-post alcove; the skald's stool; the thrall corner; the tafl board; **the war-arrow board** by the door | the hub's centre; A1, A2, A3; the board; the bed (Ulfr's sleeping bench, west end) |
| 4 | The smithy | 12 × 8 m | the forge glow at night; the grinding wheel; the rune-stone Eydis cannot afford (SQ4) | **smith**; Eydis (Ch 1, SQ4) |
| 5 | Pen and byre | pen 8 × 6 m in a 20 × 15 m byre-yard | iron ring-bolts; the water trough | Ch 3; the empty-pen scene; SQ2 (the byre) |
| 6 | Stables | 25 × 10 m | Kolfaxi's stall | **riding map**; horse |
| 7 | Kitchen and weaving house | 18 × 8 m (dressing on act1's unnamed buildings north of the yard) | the quern, the looms, the smoke-hole | **healer** (Gunnvor); SQ2 (the kitchen); ambient work |
| 8 | Storehouse | 10 × 8 m (beside the brewhouse) | the tally-sticks on the door-post (Ch 3) | **trader** (Ingunn Key-Bearer); stash access is at the bed |
| 9 | Brewhouse | 12 × 8 m | the vats | Ch 3 buy route; ambient |
| 10 | Boat-shed and jetty | shed 15 × 6 m; jetty 40 m | the *Sea-Wolf* (Ch 1–2); Halli's fishing boat (spring) | **river boat to Jorvik**; Ch 2 start; SQ5 start; A1 (Eydis in the boat-shed) |
| 11 | Holmgang field | 40 × 30 m on the bank | the hazel-rod square, the cloak (Ch 1) | Ch 1 duel; A5 on the ice (winter) |
| 12 | Hill path | 150 m | Thorvald's lantern posts, the raven on a stump | to the grove; A1 (the dusk walk) |
| 13 | The sacred grove | 60 × 50 m (satellite) | nine god-posts, the blót stone, Odin's ash | **godi** (night); Ch 1; SQ2 |
| 14 | The ring | 1.2 × 0.6 km | the ford, the Thing-mound, the lookout rise, Ragnhild's stone, the trail-marker, the fold | rides to SQ3, SQ4, SQ6, A4 |

### 4.4 People and merchants

**Named NPCs and their places per time slot** (winter window / spring window). Ids from the
bible; **NEW** ids are listed in section 15.

| Person | Role | Dawn | Day | Dusk | Night | Winter | Spring | Content |
|---|---|---|---|---|---|---|---|---|
| Sigtrygg (`sigtrygg`) | jarl, father | yard | high seat | tafl board | high seat (asleep at the hearth) | ✓ | ✓ | A1, **A3** (dusk) |
| Eydis (`eydis`) | sister | practice ring | smithy | boat-shed | the frozen river (winter) / boat-shed | ✓ | ✓ | A1, **SQ4** |
| Thorvald the Godi (`thorvald`) | godi | grove | god-post alcove | grove edge | grove | ✓ | ✓ | **godi**; SQ2; A1 |
| Hallbjorn the Skald (`hallbjorn`) | skald | — | stool | hearth | hearth | ✓ | ✓ | **A2** (hearth); barks |
| Asgeir (`asgeir`) | old hirdman | practice ring | practice ring | yard | hall | ✓ | ✓ | **trainer** |
| Kolbeinn (`kolbeinn`) | young hirdman | stables | yard | hill path (dusk walk) | watch hut | ✓ | ✓ | A1 (`hub_w_walk`); drills |
| Gytha (`gytha`) | thrall | quern | byre door (winter) / well (spring) | kitchen | thrall corner | ✓ | ✓ | **SQ1** |
| Brother Wynstan (`wynstan`) | thrall or free monk | — | upturned boat by the jetty | storehouse (letters) | thrall corner | — | ✓ (if taken in Ch 2) | A1 spring talks |
| Cenwulf (`cenwulf_old`) | old retainer | — | the pen (if not yet freed) / gone | — | — | — | if `cenwulf_bought` and kept | A1 `hub_s_cenwulf`; SQ5 unlock |
| Geir the Watchman (`geir_watchman`) | night watch | asleep | asleep | watch hut | gate round | ✓ | ✓ | barks; Ch 3 |
| Halli of the *Sea-Wolf* (`halli_seawolf`) | crewman | jetty | jetty | — | — | — | ✓ | **SQ5** giver |
| Dudda the Tinker (`dudda_tinker`) | travelling trader | — | gate | gate | gone | — | ✓ | **trader** (spring); carries Cenwulf's token-message |
| Kolr (`kolr`) | Bjarki's brother | — | gate | — | — | ✓ if `bjarki_dead` | ✓ if not done | **SQ3** giver |
| Wigheard the Reeve (`wigheard_reeve`) | reeve of Wealdham | — | gate | — | — | — | ✓ | **SQ6** giver |
| **Ozur Soot-Hand** (`ozur_smith`, NEW) | the steading's smith | — | smithy | smithy | — | ✓ | ✓ | **smith** |
| **Gunnvor Herb-Wife** (`gunnvor_herbwife`, NEW) | healer | kitchen | weaving house | kitchen | kitchen (woken) | ✓ | ✓ | **healer** |
| **Ingunn Key-Bearer** (`ingunn_keys`, NEW) | steward of the stores | storehouse | storehouse | longhall | — | ✓ | ✓ | **trader** |

Generic people: 10 Kin hirdmen (drill, dice, watch), 6 thralls (quern, wood, water, byre), 4
household women (looms, kitchen), 5 children (snow fights in winter, lambs in spring), 2 dogs,
Kolfaxi and 8 horses, hens, the sheep in the fold, ravens on the god-posts.

### 4.5 Services

| Service | Who, where | Hours | Stock and price | Faction rules |
|---|---|---|---|---|
| **Smith** | Ozur Soot-Hand, the smithy | day, dusk | Common axes, swords, spears; Fine axes; round shields; gambeson; mail shirt (from the spring window, "the mail from St Cuthred's has been re-riveted"); open helmet; repairs; upgrades | Kin Honoured: Masterwork axes (bible 4.3). Kin Distrusted: +20%, and Ozur "has no time" for upgrades |
| **Healer** | Gunnvor Herb-Wife, the kitchen / weaving house | all | cures broken shield arm and lame leg; poultices; bandages | free while Kin ≥ Neutral (household); 10 a wound at Kin Distrusted; refuses at Kin Hostile |
| **Godi** | Thorvald, god-post alcove (day) or the grove (night) | all (grove at night) | one blessing per window (+10 max health to the end of the next chapter; proposal, Q4); the Yule blót (Ch 1); SQ2's rite | no blessing if `baptized_true` (not possible in Act I; listed for consistency). No respec here: Thordis in Jorvik |
| **Trader** | Ingunn Key-Bearer, storehouse; Dudda the Tinker at the gate (spring) | day, dusk | food, bandages, arrows, throwing axes, torches; buys loot. Dudda: cosmetic cloak-pins, dyes, a "lucky" hare's foot (no effect; a joke line) | Kin Distrusted: +20% (Ulfhild); Dudda is Folk: Folk Distrusted +20% |
| **Training** | Asgeir, the practice ring | dawn, day | winter drills: **shield-bash**, **feint**, **throwing axe**, **holmgang footwork** (four drills, 30–60 s each, XP once); spring drills (Kolbeinn): **crouch and takedown**, **horse-mounted strike**; sparring with Eydis once per window | none |
| **Bed and stash** | Ulfr's sleeping bench, longhall west end | all | save, rest, slot change, stash | — |
| **Riding map** | the stables (Kolfaxi) | all | Hagwood, Wealdham, the ford (as unlocked) | Kin Hostile: Kolfaxi is "not yours to take" (walk) |
| **River boat** | the jetty | dawn, day, dusk | Jorvik (20 s cut) | — |

### 4.6 How the steading changes between visits

| State (layer) | Date and light | What is different | Who is there | Open content |
|---|---|---|---|---|
| **871** (`_871`) | spring 871; day; soft overcast | younger timber, a lower palisade, no brewhouse, no watch hut; the longhall's shields are seven, not eleven; the smithy is a lean-to | Sigtrygg (39), a young Eydis, Asgeir without his limp, Thorvald, Hallbjorn | the Prologue walk (critical): teaches the yard, hall, smithy, stables, gate |
| **875** (`_875`) | August 875; summer day, dust | the training yard (30 × 20 m) staked out in the yard; nine shields; the brewhouse half-built | the same, older; Kolbeinn as a small boy | the Prologue training (critical) |
| **Yule** (`_yule`) + Ch 1 (`_ch01`) | Yule 882; afternoon, dusk, night, dawn (Ch 1 is scripted) | snow 30 cm; the Ouse frozen; the bonfire; the Yule post; the holmgang field marked out; Hrolf's ships moored and his men in the hall (Ch 1 only) | everyone, plus Hrolf, Bjarki and their men (Ch 1 only) | Ch 1 (critical) |
| **Winter window** (`_yule`, after Ch 1) | Yule-tide 882–883; the slot the player chooses | the bonfire down to embers; hall half-empty after the guests leave; tracks in the snow (section 11) | household; Kolr at the gate (if `bjarki_dead`) | SQ1, SQ2, SQ3, SQ4, A1 winter, A2, A3, A4, A5 |
| **Spring** (`_spring`) + Ch 3 (`_ch03`) | spring 883; night in rain (Ch 3 is scripted) | thaw, mud, the Ouse running high; the pen holding the St Cuthred's captives; Folkmar's ship at the jetty; the watch hut lit; the brewhouse open | household; Folkmar; the captives; Geir | Ch 3 (critical) |
| **Spring window** (`_spring`, after Ch 3) | spring 883 (April); the slot the player chooses | the pen empty (or Cenwulf in it if bought and kept); lambs; ploughing; the *Sea-Wolf* hauled up for tarring; Halli's boat at the jetty | household; Wynstan (if taken); Dudda; Halli; Wigheard | SQ1, SQ3, SQ4 (if not done), SQ5, SQ6, A1 spring, A3, A4 |

**Story-flag changes** (applied in both windows unless stated):

| Flag | Change |
|---|---|
| `bjarki_dead` | the hall goes quiet when you enter for the first time; Kolr waits at the gate; two of Hrolf's hirdmen spit in the yard (winter) |
| `bjarki_spared` / `yielded_to_bjarki` / `lost_to_bjarki` | barks change (respect, scorn or pity); `lost_to_bjarki`: Asgeir offers a free extra drill ("You'll not lose twice") |
| `thor_hammer_given` | Sigtrygg touches the hammer at your throat when he passes |
| `horse_sacrificed` (SQ2) | Kolfaxi is gone (bible: lost until Ch 6); his stall is empty with the bridle on its peg and the grove's ash has a fresh horse skull. For the ring rides, Asgeir lends his old grey mare (canter only, no gallop; she stays home when the host marches, so Ch 5 is still on foot as act1 says) |
| `monastery_burned` | spring: Wynstan (if taken) will not look at the smoke from the forge; Thorvald's blessing line praises the fire |
| `monks_freed` | spring: a monk's psalter hangs in the storehouse as a trade good; Ulfhild sells it for 40 silver (sells on, no effect) |
| `wynstan_thrall` / `wynstan_joined` | spring: Wynstan sleeps in the thrall corner / on a bench in the hall |
| `cenwulf_freed` / `cenwulf_bought` / `cenwulf_sold` | spring: the pen is empty with the mark (`hub_s_pen_mark`) / Cenwulf mends nets by the jetty / Folkmar's ship is gone and the pen smells of tar |
| `eydis_romance` | dusk: Eydis waits in the boat-shed with two cups |
| `hub_thordis_met` (NEW) | spring: Gunnvor mentions "the Jorvik völva sent you this" (a free rune-carved bone if you have none; the bone is Thordis's gift, bible 3.6) |

### 4.7 How faction standing changes the steading

| Faction | Trusted / better | Distrusted / worse |
|---|---|---|
| **Kin** | Trusted: hirdmen invite you to dice (a 20 s ambient scene); Kolfaxi is groomed and ready. Honoured: Masterwork axes at Ozur's; Sigtrygg's shield-wall men salute; the skald's song names you | Distrusted: +20% prices; two hirdmen follow at 6 m ("guards watch you"); Kolbeinn's dusk walk is cold. Hostile (rare in Act I): Gunnvor and Ulfhild refuse you; you sleep in the byre (the bed moves there) |
| **Folk** | Trusted: Gytha's children bring you a carved toy (discovery); thralls tell you where Halli moors (SQ5 marker appears early) | Distrusted: the thralls stop talking when you pass; Dudda +20% |
| **Church** | Trusted (spring, if Wynstan is taken): Wynstan teaches you three letters (journal entry, 1 memory hint, counted in A1) | Distrusted: Wynstan reads alone; no change in services |
| **Army** | Trusted: Hrolf's men (Ch 1 only) raise cups to you | Distrusted: they shove you in the yard in Ch 1 (bark only) |
| **Crown** | not present in Act I | — |

### 4.8 Side content that lives here

| Content | Window | Starts at (giver) | Played in | From the longhall door | Minutes all / typical | Source |
|---|---|---|---|---|---|---|
| SQ1 The Thrall's Bargain (`sq_thrall`), steading part | winter, spring | Gytha, thrall corner (winter) / well (spring) | the steading (the ask, the return); the Jorvik part is in H2 | 15 m / 60 m | 2 / 1.5 (rest in H2: 14 / 10.5) | side-content 3.1 |
| SQ2 Odin's Due (`sq_odin`) | **winter only** | Thorvald at the god-post, the day after the grove night | grove; byre, stables, kitchen, frozen river | 20 m | 14 / 8 | side-content 3.2 |
| SQ3 Bjarki's Blood-Feud (`sq_feud`) | winter, spring; needs `bjarki_dead` | Kolr at the gate | the gate; the ford ambush; the district Thing-mound (W7) | 110 m; ford 600 m by horse (67 s) | 12 / 3 | side-content 3.3 |
| SQ4 The Boar of Hagwood (`sq_boar`) | winter, spring | Eydis at the smithy | the smithy; `L_hagwood` (Oddi's farm, the stream, the thicket); Ragnhild's stone site | 60 m; trail-marker 540 m by horse (60 s) + 6 s cut | 18 / 15 | side-content 3.4 |
| SQ5 Haldwick's Shadow (`sq_cliffs`) | **spring only**; needs `met_cenwulf` | Halli at the jetty | `L_haldwick_cliffs` (cove, gully, cliff path, clifftop, strand, Wulfstan's hut) | 120 m | 16 / 11 | side-content 3.5 |
| SQ6 The Silver Hoard (`sq_hoard`) | **spring only** | Wigheard at the gate | `L_wealdham` (the field on the border, St Cynebald's church, the churchyard) | 110 m; road head 490 m by horse (54 s) + 15 s cut | 12 / 7 | side-content 3.6 |
| A1 Hall and hearth conversations | winter (4 talks), spring (6 talks) | the shore, the long-fire, the grove edge, the yard, the boat-shed, the gate | the steading | all within 60 s | 16 / 10 | side-content 4.1 |
| A2 Saga flashback: the Pictish fort (879) | winter | Hallbjorn at the hearth | `L_pictish_fort` | 12 m | 6 / 3 | side-content 4.2 |
| A3 Hnefatafl with Sigtrygg | winter, spring (dusk) | Sigtrygg's board by the long-fire | the longhall | 10 m | 5 / 2 | side-content 4.3 |
| A4 Hagwood hunts | winter, spring | the Hagwood trail-marker | `L_hagwood` and the Wealdham edge | 540 m by horse (60 s) | 5 / 2 | side-content 4.4 |
| A5 Yule games | **winter only** | the yard's Yule post; the frozen river; the practice ground | the steading | 25–90 m | 4 / 2 | side-content 4.5 |
| **Total in H1** | | | | | **110 / 64.5** | |

Memories #1–#6 (the B4 counter) are placed in Act I content as `side-content.md` says; this
document does not move them.

### 4.9 Satellites

| Satellite | Scene | Size | Reached by | Travel time | Used by | Contents |
|---|---|---|---|---|---|---|
| The sacred grove | `L_sacred_grove` | 60 × 50 m clearing + the upper 75 m of path | the hill path, on foot; streamed in at the third lantern post (no cut) | 210 m from the longhall door: ~70 s at an icy jog (3 m/s) | Ch 1, SQ2, A1 (grove edge) | nine god-posts, the blót stone, Odin's ash with its hollow (`raven_feather`); at night Thorvald's fire |
| Hagwood | `L_hagwood` | ~600 × 400 m of oak and holly, one 1.2 km rideable track loop | the trail-marker (ride in; 6 s riding cut while the wood loads) | 60 s canter + 6 s | SQ4, A4 | Oddi's farm (Oddi of Hagwood, `oddi_hagwood`); the stream; the thicket (the boar); the Wealdham fold at the wood's east edge (A4 hunt #1); the charcoal hollow (hunt #2); the wolf rocks (hunt #3); a hunters' shrine (discovery) |
| Wealdham | `L_wealdham` | ~250 × 200 m | riding map (15 s cut from the road head or the stables) | 54 s + 15 s | SQ6, A4 (edge) | the field on the border; St Cynebald's church and churchyard; Wigheard's hall; Old Eadgifu (`eadgifu`) at the priest's house; a well; a Saxon village of 9 houses, ~25 people. **Folk** village: Folk Distrusted makes the villagers shut their doors (SQ6 still completes) |
| The Haldwick cliffs | `L_haldwick_cliffs` | ~500 × 250 m of coast | Halli's boat (60 s sailing cutscene inside SQ5) | — | SQ5 | the cove, the gully, the cliff path, the clifftop view of Haldwick (the burh is a distant, low-detail model), the strand, Wulfstan's hut. Built from **the same terrain tile** as the Act IV road's cliff cell (W11) |
| The Pictish fort (879) | `L_pictish_fort` | ~120 × 80 m hill-fort | Hallbjorn's story (a fade from the hearth) | — | A2 | the uphill wall fight; flashback grade (section 11.6) |

### 4.10 Travel times

**Assumptions:** jog 3.5 m/s with a route factor of 1.2 inside the walls, straight line outside them; canter 9 m/s in the ring; distances from the ring coordinates in 4.2.

| From the longhall door to | Distance | On foot | On horse |
|---|---|---|---|
| Yard centre | 25 m | 9 s | — |
| Brewhouse / storehouse | 30 m | 10 s | — |
| Smithy | 60 m | 21 s | — |
| Pen and byre | 70 m | 24 s | — |
| Stables | 70 m | 24 s | — |
| Gate | 110 m | 38 s | — |
| Jetty and boat-shed | 120 m | 41 s | — |
| Holmgang field | 155 m | 53 s | — |
| Hill path foot | 70 m | 24 s | — |
| The grove | 210 m | ~70 s (icy path) | — |
| Lookout rise | 190 m | 54 s | 21 s |
| Ragnhild's stone site | 240 m | 69 s | 27 s |
| Wealdham road head | 520 m | 2.5 min | 58 s |
| Hagwood trail-marker | 640 m | 3.0 min | 71 s |
| The ford and the Thing-mound | 490 m (≈ 600 m along the bank) | 2.3 min | 55–67 s |

**Median from the door to the hub's objectives** (the 15 rows above, on foot): **~41 s**, inside the budget's 60 s. The four ring rows are
always ridden and each has content on the way (4.11), so no ride is longer than 60 s without
something to see.

### 4.11 Ambient life

| Time | Winter window | Spring window |
|---|---|---|
| Dawn | Asgeir and Eydis at the practice ring; thralls carrying water through the snow; smoke | lambs in the fold; ploughing oxen on the barley strips; mist on the Ouse |
| Day | children skating on the frozen Ouse; the smith's hammer; dice by the hearth; Hallbjorn practising a verse and getting it wrong | tarring the *Sea-Wolf*; Wynstan on the upturned boat; Dudda's pack spread at the gate |
| Dusk | the dusk walk; the tafl board; snow falling off the eaves; a horn from the watch hut | swallows over the yard; the herd brought in; Eydis in the boat-shed |
| Night | the hall asleep, Sigtrygg at the hearth; Geir's round; wolves heard from Hagwood (A4 hint) | rain on the roofs; frogs; Geir's round; a lamp in the storehouse (Wynstan's letters) |

**On the ring rides** (60 s rule): a cairn and a hunting hide on the west track; the sheep fold
(a shepherd bark about wolves, A4); the lookout rise view; the stone site; ravens on a gibbet by the
ford (`bjarki_dead`: Kolr's brothers camped there). Each is placed so that a ride never goes 60 s
without something to see or hear.

### 4.12 Windows and exploration time

**Assumptions:** content open in both windows is played 60% in winter, 40% in spring (players
start what they see first). A1 is split half and half (4 winter talks, 6 shorter, conditional
spring talks). Minutes are side-content budget minutes (budget 4.4); the hub adds no extra.

| Window | Content only in this window (all / typical) | Content open in both (all / typical) | Typical played here | Closes |
|---|---|---|---|---|
| **Winter** (after Ch 1) | SQ2 14/8 · A2 6/3 · A5 4/2 · A1 half 8/5 = **32 / 18** | SQ1 16/12 · SQ3 12/3 · SQ4 18/15 · A3 5/2 · A4 5/2 = **56 / 34** | 18 + 60% × 34 = **~38 min** | when Ch 2 starts at the jetty |
| **Spring** (after Ch 3) | SQ5 16/11 · SQ6 12/7 · A1 half 8/5 = **36 / 23** | (the rest of the above) | 23 + 40% × 34 = **~37 min** | when Ch 4 starts (the river boat to the Thing) |
| **Act I total** | | | **124 / 75** (75 typical = 38 + 37) | |

Of these, 14 / 10.5 are played in Jorvik (SQ1's town part, H2) and 110 / 64.5 in the Ouse lands.

---

## 5. Hub 2: Jorvik, Act I and Act IV

### 5.1 Role

Jorvik is **the Danish world at its widest**: ships, markets, thralls in pens, the Thing where
jarls argue a war, and an old Roman city in ruins that the Danes live beside but not in. It is
the steading's opposite: crowded, noisy, for sale. The player visits it four times, each in a
different state, and it is where the game's first and last musters happen (the Ch 4 Thing and
the Ch 14 host).

| | |
|---|---|
| Region id | `hub_jorvik` |
| Place ids | `jorvik`; sub-areas below (5.3); `jorvik_thing_field` (act4) |
| Scenes | `L_jorvik` (base: river, bridge, strand, walls, ruins, meadow); state layers `L_jorvik_town_winter` (**NEW**), `L_jorvik_town_spring` (**NEW**), `L_jorvik_thing` (**NEW**, the Ch 4 camp), `L_jorvik_thingfield` (act4; a layer, W5); streamed sub-scene `L_jorvik_ruins_night` (**NEW**, Ch 4 tail and bathhouse) |
| Visits | Act I winter window and spring window (SQ1's town part; services); Ch 4 (critical, 28 min); Ch 14 beat 1 (critical, 4 min) |
| Critical minutes | 32 |
| Side minutes (all / typical) | 14 / 10.5 (SQ1's town part) |
| Owning faction | Great Army (Danish market prices); Kin for Sigtrygg's tents (Ch 4) and Thordis |

### 5.2 Layout and size

**Size:** 500 × 350 m (budget 1.2), ~2.4 min across at a jog. The Ouse runs west to east
through the lower third. North of it: the water-gate quarter and the Roman walls with the ruins
inside them. South of it: the strand, the quay, the slave pens by the bridge, and the meadow where
the Thing camp is pitched at Midsummer and the host musters in Act IV.

**Coordinates** (metres from the south-west corner):

| Point | x, y | From the bridge foot | Jog (×1.2 route) |
|---|---|---|---|
| Bridge foot (south end): **arrival** by river boat in the Act I windows | 300, 160 | — | — |
| Slave pens (under an awning) | 320, 150 | 25 m | 9 s |
| Strand market (120 × 30 m) | 300–420, 140–155 | 60 m to its centre | 21 s |
| The quay and Hrolf's jetty (60 m) | 440–500, 150 | 170 m | 58 s |
| Water-gate, alehouse, tannery, Orm's shed (40 × 30 m) | 250, 210 | 70 m | 24 s |
| The well square (inside the water-gate) | 250, 235 | 90 m | 31 s |
| The ruins (150 × 100 m) and the bathhouse (30 × 20 m) | 150–300, 230–330; bathhouse 190, 260 | 160 m | 55 s |
| Eydis's willows (30 × 20 m) and **Thordis's turf house** | 80, 140 | 220 m | 75 s |
| The meadow / Ch 4 camp (200 × 150 m) | 150–350, 0–140 | 100 m to its centre | 34 s |
| The Thing field (80 × 60 m) and the law-stone | 380–460, 30–90 | 160 m | 55 s |

```
 y=350 ######################### ROMAN WALL ################################################
       #  RUINS 150x100: colonnade, fallen basilica, the statue's head (L3) ?   [walls close  #
       #     BATHHOUSE 30x20 (barred by Hrolf's men in the windows; Ch 4 night only)         #
       #  well square ?SQ1        houses in the ruin edge                                     #
 y=220 #######+ WATER-GATE: alehouse ?SQ1, tannery, Orm's shed !SQ1 #########################
       ~~~~~~~~~~~~~~~ the OUSE ~~~~~~~ BRIDGE ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 y=160  Thordis's  Eydis's        P bridge foot | slave pens !SQ1 | STRAND market ...| QUAY + Hrolf's jetty
        house F   willows ?              (arrival)                                      (Corpse-Gull)
            THE MEADOW: winter booths and sledge-ground / spring horse fair /
            Ch 4: the Thing camp 200x150 (tents by jarl: grey wolf, white horse, ravens) L1
            Act IV: the host's muster (L_jorvik_thingfield)                THING FIELD 80x60 L2 law-stone
 y=0  ---------------------------------------------------------------------------------- x=500
```

### 5.3 Districts and landmarks

| # | District | Size | Landmarks | Function |
|---|---|---|---|---|
| 1 | The bridge and the slave pens | bridge 35 m; pens 20 × 10 m | the timber bridge on stone piers; the pens under a stained awning | arrival (Act I windows); SQ1 (the slave-dealer's boy); the story's first sight of English thralls for sale |
| 2 | The strand market | 120 × 30 m | booths: Wigbert's books, Hauk's bread, the grain-seller, Vigfus's weapons rack; amber and furs in winter | **smith/arms-trader**, **trader**; Ch 4 market visit |
| 3 | The quay and Hrolf's jetty | 60 m jetty, 4 ships (Ch 4) / 1 laid-up ship (windows) | the *Corpse-Gull*'s raven prow | SQ1 (the quay); Ch 4 ships visit; Ch 14 boats |
| 4 | The water-gate quarter | 40 × 30 m outside the gate + the well square | the tavern-hut, the tannery vats, Orm's shed; the stink | SQ1 (alehouse, Orm's shed, well); Ch 4 tail (crowd blend) |
| 5 | The ruins | 150 × 100 m | colonnade stumps, the fallen basilica, the statue's head (L3), the bathhouse vault (L4) | discoveries by day (windows); Ch 4 night tail and reveal (`L_jorvik_ruins_night`) |
| 6 | Eydis's willows and Thordis's house | 30 × 20 m + a turf house 8 × 5 m | the upturned boat; Thordis's bone wind-chimes | **healer**, **respec**, **seeress**; Ch 4 river visit |
| 7 | The meadow | 200 × 150 m | winter: sledge-ground and booths; spring: the horse fair; Ch 4: the tents by jarl and the war-arrow post (L1); Act IV: the host | Ch 4 camp; Ch 14 muster |
| 8 | The Thing field | 80 × 60 m (Act IV: part of the 200 × 150 m muster ground) | the law-stone (L2); Ottar's speaking place | Ch 4 Thing; Ch 14 envoys; reserve: the holmgang circuit (budget 8.3, not built) |

### 5.4 People and merchants

| Person | Role | Where | States | Content |
|---|---|---|---|---|
| Thordis the Völva (`thordis_volva`) | seeress, healer | her turf house by the willows (windows, Ch 4); her tent at the Thing-field edge (Act IV) | all | **healer**, **respec**, the rune-carved bone (bible 3.6), a seeress's reading (A1-style talk, counted in hub E) |
| Ottar the Law-Speaker (`ottar_lawspeaker`) | law | the law-stone | Ch 4, Act IV | Ch 4 Thing; Ch 14 muster |
| Wigbert the Frisian (`wigbert_frisian`) | book-trader | strand booth | windows, Ch 4 | sells looted books (journal entries, 5–15 silver; no stat effect); buys Church loot |
| Hauk Barley-Beard (`hauk_barley_beard`) | Danish farmer and baker | strand booth (bread); the Thing (Ch 4) | windows, Ch 4 | **trader** (food); Ch 4 debate |
| Orm Ale-Belly (`orm_ale_belly`) | Hrolf's drunk crewman | the alehouse; Orm's shed | windows | SQ1 antagonist |
| the slave-dealer's boy (`slave_dealers_boy`) | | by the pens | windows | SQ1 (tells where Gytha's children are) |
| **Vigfus Arm-Ring** (`vigfus_armring`, NEW) | arms-trader | strand (weapons rack) | windows, Ch 4, Act IV (the muster's edge) | **smith** (no forge: buys, sells and repairs) |
| Arnbjorn, Hrolf, Svein Red-Shield, Grim | jarls and warriors | the camp and the Thing | Ch 4 | Ch 4 (critical) |
| Asgeir (`asgeir`) | | the muster | Act IV | `a4_food` question |

Generic people: windows 30–40 (traders, sledge-drivers, thralls, Danish families, two Frisian
sailors, children skating); Ch 4 80 (warriors by jarl, camp women, skalds, wrestlers, a horse
fair); Act IV 120 shown (crowd system; 12 full agents near the player).

### 5.5 Services

| Service | Who, where | Hours | Stock | Faction rules |
|---|---|---|---|---|
| **Arms-trader** (smith without a forge) | Vigfus Arm-Ring, strand | day, dusk | Common and Fine axes and spears; mail shirt; spectacle helmet; shields; repairs. Jorvik is richer than the steading: it is the only place in Act I to buy a spectacle helmet | Army Distrusted: +20%. Army Honoured: a "jarl's price" (−10%; proposal) |
| **Healer** | Thordis, her house | all | cures serious wounds; poultices | Kin Trusted: free (bible 4.3); otherwise 10 a wound |
| **Respec** | Thordis | all | 200 silver | Kin ≥ Neutral (combat doc 3.7). Not offered on the Ch 4 night (beats 4–5) |
| **Seeress / godi** | Thordis | dusk, night | a reading once per window (a short talk that names one memory's place as a hint); a blessing once per window (proposal, Q4) | refuses a sincerely baptised man (Act IV): "Your new god can read for you." |
| **Trader** | Hauk Barley-Beard (food); Wigbert (books); Vigfus buys loot | day, dusk | food, bandages, arrows; books | Army Distrusted: +20% (Danish market) |
| **Bed** | windows: the alehouse loft (2 silver); Ch 4: Sigtrygg's tent; Act IV: none (beat 1 only) | — | save, rest, stash | — |
| **River boat** | the bridge foot | dawn, day, dusk | back to the steading (20 s cut) | — |

### 5.6 How Jorvik changes between visits

| State (layer) | Date and light | What is different | Open content |
|---|---|---|---|
| **Town in winter** (`L_jorvik_town_winter`) | Yule-tide 882–883; short days; snow; the Ouse frozen (sledges on the ice) | the meadow is a sledge-ground with fur and amber booths; one ship laid up; the alehouse full; the bathhouse barred by two of Hrolf's men dicing at the door | SQ1 town part; services |
| **Town in spring** (`L_jorvik_town_spring`) | April 883; showers; the river high | ships back on the strand; a horse fair on the meadow; the slave pens fuller (spring raids); the bathhouse still barred | SQ1 town part; services |
| **The Thing camp** (`L_jorvik_thing` + night `L_jorvik_ruins_night`) | Midsummer 883; day, dusk and the short twilight night (section 11) | the tents by jarl under banners; the war-arrow post; 4 of Hrolf's ships; crowds; the Thing field ringed with men | Ch 4 (critical). No side content (SQ1 has closed or resolved by then) |
| **The muster** (`L_jorvik_thingfield`) | May 884; bright day | the host on the meadow; five envoy places in faction colours or empty staked places (act4 5.8); Thordis's tent at the edge; the bridge and the town fenced off by blockers (crowd and carts) | Ch 14 beat 1 (critical, 4 min); the last respec (act4) |

**Story-flag changes:**

| Flag | Change |
|---|---|
| `sq_thrall_*` (SQ1 outcome) | Ch 4: Gytha's children are or are not in the pens; Saewine waves from the bridge if freed |
| `hub_jorvik_visited` (NEW) | Ch 4 beat 1: Eydis's arrival line skips the "first time in Jorvik" talk |
| `cenwulf_freed` / `cenwulf_bought` | Ch 4 beat 1: the pilgrim beggar at the bridge (act1 8.4) |
| `bjarki_dead` | Ch 4: Hrolf's ravens wear black arm-cloths; Orm (windows) is drunk and dangerous |
| `ch4_*` (Ch 4 outcome) | Act IV muster: Hrolf's old tent-place is empty and burned |

### 5.7 How faction standing changes Jorvik

| Faction | Better | Worse |
|---|---|---|
| **Army** | Trusted: Danish guards let you past the bathhouse door by day (a discovery: the plunge pool, no story); Honoured: "jarl's price" at Vigfus | Distrusted: +20% at every Jorvik booth; Hostile: Hrolf's men pick a fight at the water-gate on your first visit in a window (a 1-minute brawl, fists only, counted in hub E); Blood-Enemy: no Jorvik services in Act IV except Thordis |
| **Kin** | Trusted: free healing at Thordis; Honoured: Sigtrygg's tents have a place set for you (Ch 4) | Distrusted: Thordis charges; Hostile: Thordis will not respec you (Kin < Neutral) |
| **Folk** | Trusted: the slave-dealer's boy tells you more (SQ1 shortcut, already in side-content) | Distrusted: the thralls in the pens turn away |
| **Church** | Trusted: Wigbert sells you a psalter "for your monk" (gift line for Wynstan, A1) | — |
| **Crown** | Act IV only: the royal envoy's place (act4 5.8) | Act IV: an empty staked place |

### 5.8 Side content that lives here

| Content | Window | Starts at | Played in | Minutes all / typical | Source |
|---|---|---|---|---|---|
| SQ1 The Thrall's Bargain, town part | winter, spring | Gytha (steading); arrives at the bridge foot | the bridge by the slave pens, the well, the alehouse by the water-gate, Orm's tannery shed, the quay | 14 / 10.5 | side-content 3.1 |
| Services visits (Thordis, Vigfus) | winter, spring, Act IV beat 1 | — | — | 0 budgeted (inside SQ1's and the hub's E) | — |
| Reserve: the Jorvik holmgang circuit | (not built) | Svein Red-Shield at the Thing field | the Thing field | 10 (reserve, budget 8.3) | budget 8.3 |

### 5.9 Travel times

See 5.2. **Assumptions:** jog 3.5 m/s × 1.2 route factor. From the Ch 4 war-arrow post (L1, the
camp's centre) every camp visit is within 80 s at a walk (act1 8.3). In the windows, SQ1's five
places are all within 90 m of the bridge: the longest leg (bridge → quay) is 58 s.

### 5.10 Ambient life

| State | Ambient |
|---|---|
| Winter | sledges on the river ice; children skating; ice-fishers; bargaining over furs; a horn-blower who cannot play; smoke from the water-gate quarter |
| Spring | ships unloading; the horse fair (racing, haggling); a thrall auction (heard, not shown close; the camera never lingers) |
| Ch 4 | wrestling (glima) in a ring of shields; skalds' contests; dogs fighting over bones; the war-arrow passing hand to hand; dusk: fires, drinking songs |
| Act IV | the host: smiths at portable forges; priests and godar keeping apart; men from Wessex and from Jorvik eyeing each other; the envoys (5.8 of act4) |

### 5.11 Exploration time

| Visit | Minutes (all / typical) | Counted in |
|---|---|---|
| Winter window, town | SQ1 share ≈ 60% × 14 / 10.5 = **8.4 / 6.3** | Act I side (4.12) |
| Spring window, town | ≈ 40% = **5.6 / 4.2** | Act I side |
| Ch 4 | **28** critical | Ch 4 |
| Act IV muster | **4** critical | Ch 14 beat 1 |
| **Total in H2** | **32 critical + 14 / 10.5 side** | |

---

## 6. Hub 3: Cyneburh, Act II

### 6.1 Role

Cyneburh is **the other blood's home**: a Christian king's burh where the player is a hostage,
then a guest, then a man the court cannot do without, until it burns. It is the biggest hub by
critical minutes (103) and holds the most side content (115 / 70). It is a **town**: lanes,
gates, bells, a church, a hall on a mound. Its layout is fixed by `act2-missions.md` section 2;
this section adds the services, the people by slot, the ride-outs and the minutes.

| | |
|---|---|
| Region id | `hub_cyneburh` |
| Place ids | `cyneburh` and its sub-areas (act2 2.3); `selwood_forest`, `thornford`, `brueford`, `somerset_road`; `eorlsdun` (the beacon hill) |
| Scenes | `L_cyneburh` (base: burh and 700 × 550 m of meadow); state layers `L_cyneburh_summer`, `_autumn`, `_christmas`, `_burning`; Ch 9 layers `L_ch09_lists`, `L_ch09_witan`; satellites `L_selwood`, `L_thornford`, `L_brueford` (+ `L_brueford_raids`, **NEW** layer for B3), `L_eorlsdun_downs` (**NEW**, SQ8 race); linear `L_somerset_road` (Ch 8) |
| Visits | Ch 6, window 1, Ch 7, window 2, Ch 8 (2 min here), window 3, Ch 9 (with window 4 on days 1–2), Ch 10 |
| Critical minutes | 103 |
| Side minutes (all / typical) | 115 / 70 |
| Owning faction | Crown (the hall, gates, guards); Church (the minster); Folk (the market, the lanes) |

### 6.2 Layout and size

| Extent | Size | Contents | Movement |
|---|---|---|---|
| **The burh** (act2 2.1) | 400 × 300 m inside the walls | 17 sub-areas (act2 2.3) | on foot; ~2 min across at a jog |
| **The meadows** | 700 × 550 m of terrain around and under the burh | the river on the north; the river meadow outside the South Gate (SQ10 meeting); the west meadow (Osric's 40 men tented, autumn); the cart road south (300 m); the downs road head east of the East Gate | on foot or horse (from Ch 8; Ch 7 end with W8) |
| **Satellites** | see 6.9 | Selwood, Thornford, Brueford, the Eorlsdun downs | riding map at the stables; East Gate |

**Coordinates** inside the walls (metres from the south-west corner of the palisade; the river
runs along y ≈ 300). The **courtyard** is the hub's practical centre: every service and most
quest steps are within ~60 s of it.

| Point | x, y | From the courtyard | Jog (×1.2) |
|---|---|---|---|
| Courtyard (60 × 40 m) | 200, 160 | — | — |
| Witan hall | 200, 130 | 30 m | 10 s |
| King's hall on its mound | 200, 200 | 40 m | 14 s |
| Buttery and kitchen | 140, 200 | 72 m | 25 s |
| King's bower | 270, 200 | 82 m | 28 s |
| Stables | 290, 130 | 95 m | 33 s |
| Tanners' lane (centre) | 190, 265 | 105 m | 36 s |
| Market cross / Mother Hunig's stall | 180, 50 / 170, 45 | 112 / 120 m | 38 / 41 s |
| The smithy (Eadnoth) | 260, 70 | 108 m | 37 s |
| Leofgifu's chandlery (Market Street) | 190, 110 | 51 m | 17 s |
| St Mary's minster (church door) | 330, 190 | 133 m | 46 s |
| Infirmary and herb garth | 340, 110 | 149 m | 51 s |
| Guest-hall | 50, 180 | 151 m | 52 s |
| North water-gate | 130, 295 | 152 m | 52 s |
| South Gate | 180, 0 | 161 m | 55 s |
| Thegns' halls and practice yard (Beornoth) | 50, 70 | 175 m | 60 s |
| Hostages' house | 40, 270 | 194 m | 67 s |
| River steps | 350, 290 | 198 m | 68 s |
| East Gate | 400, 110 | 206 m | 71 s |

**Median from the courtyard to the 18 points: ~45 s** (budget rule: ≤ 60 s). The three points over
60 s are on the hub's edges (a gate, the steps, the hostages' house) and each has a quest step or
a discovery on the way (6.11).

```
 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ the river (W -> E) ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
      west    | HOSTAGES' HOUSE (bed if `hostages`)  WATER-GATE  TANNERS' LANE ?#12   RIVER STEPS |
     meadow   |                                                                              |
   (Osric's   | GUEST-HALL (Osric)      BUTTERY  [== KING'S HALL ==]  BOWER ?#10 (B2)  MINSTER  |
   40 men,    | west wicket+                     COURTYARD (centre)            (bed if `minster`)|
   autumn)    |                                  WITAN HALL     STABLES F (riding map)  bell ?#8|
              | THEGNS' HALLS ?#11                 Market St.                  infirmary, garth  E GATE F>
              | practice yard (Saebald)            LEOFGIFU'S CHANDLERY           ?#9 drain     the downs
              | (bed if `beornoth`)     MARKET SQUARE  cross, Hunig ?#7   SMITHY (Eadnoth)  (SQ8, SQ12, B3)
              ----------------------------- SOUTH GATE -------------------------------------------
                    river meadow (SQ10 meeting)  |   cart road south (300 m)
```

### 6.3 Districts and landmarks

The sub-areas and their sizes are `act2-missions.md` 2.3; they are not repeated here. Landmarks
that orient the player from anywhere in the burh: **the minster's wooden bell tower** (14 m,
east), **the King's hall on its mound** with the gold dragon (centre), **the South Gate's twin
towers**, and the **smoke of the tannery** (north). The bell tower rings the hours, which also
tells the player the time slot (act2 2.6).

### 6.4 People and merchants

**Assumptions:** positions are the default for the time slot in the autumn state; act2 2.4 lists
the changes per state.

| Person | Role | Dawn | Day | Dusk | Night | Content |
|---|---|---|---|---|---|---|
| King Eadric (`eadric`) | king | chapel | King's hall | bower (evening audience) | bower | B1 #1, #3, #5; B2 (tafl); SQ12 giver |
| Bishop Aethelhard (`aethelhard`) | bishop | minster | minster | King's hall | minster | SQ7 giver; **priest** (blessing) |
| Abbess Hereswith (`hereswith`) | abbess, healer | infirmary | infirmary | church | infirmary | **healer**, **respec** |
| Brother Wynstan (`wynstan`) | monk, friend | church | scriptorium | your lodging or the garth | scriptorium | B1 #2; B4 lessons; SQ11 giver (charter) |
| Beornoth (`beornoth`) | thegn | practice yard | practice yard | his hall | his hall | SQ8 giver; B1 #4 |
| Saebald (`saebald`) | Beornoth's man | practice yard | practice yard | his hall | — | **trainer** (drills) |
| Leofrun (`leofrun`) | sister (unknown to most) | herb garth | guest-hall | herb garth | guest-hall bower | SQ10 meetings; B1 #6 |
| Osric (`osric`) | ealdorman of Haldwick | guest-hall | King's hall | guest-hall | guest-hall | (critical; avoid) |
| Tosti (`tosti`), Bersi (`bersi`) | Danish hostages | hostages' house | yard of the house | market (under guard) | house | SQ9 |
| Heahmund (`heahmund_reeve`) | steward of the hostages | house | house | buttery | house | SQ9 |
| Mother Hunig (`mother_hunig`) | herb-wife | stall | stall | stall | her hut | **healer (Folk)**, SQ7 clue |
| Ceolberht (`ceolberht_gatewarden`) | gate-warden | South Gate | South Gate | South Gate | gatehouse | barks; parole guard |
| Tidwine (`tidwine_groom`) | groom | stables | stables | stables | — | **riding map** |
| Cenwulf (`cenwulf_old`) | old retainer | minster porch | minster porch | guest-house | guest-house | at court per act2 A2-16; SQ11 giver (if Wynstan cannot read the mark) |
| **Eadnoth the King's Smith** (`eadnoth_smith`, NEW) | smith | — | smithy | smithy | — | **smith**; the brass boar ring in Ch 9 (act2's unnamed smith) |
| **Leofgifu the Chandler** (`leofgifu_chandler`, NEW) | merchant | — | chandlery | chandlery | — | **trader** |
| Danish traders' row (3 Danish merchants, unnamed) | merchants | — | market | — | — | trader (Danish goods: throwing axes, Danish arrows); SQ7 Danes route |

Generic people: summer 60 townsfolk on the streets, harvest carts; autumn 50 + Osric's 40 men in
the west meadow; Christmas 90 (the fair); the court (20 thegns and ealdormen, 12 monks, 8 nuns,
6 royal huscarls on doors).

### 6.5 Services

| Service | Who, where | Hours | Stock | Faction rules |
|---|---|---|---|---|
| **Smith** | Eadnoth the King's Smith, the smithy by the market | day, dusk | Common swords, spears, seaxes; Fine spears; gambeson; mail shirt; open helmet; kite-free round shields painted in Crown blue; repairs; upgrades. Ch 9: the brass boar ring (10 silver; act2) | **Crown Honoured: the royal armoury** (long mail, Fine swords; bible 4.3). Crown Distrusted: "Saxon guards watch you" in the forge. Folk Distrusted: +20% (he is a townsman) |
| **Healer** | Abbess Hereswith, minster infirmary; Mother Hunig, market stall | all (infirmary); day, dusk (stall) | Hereswith: cures serious wounds, poultices. Hunig: poultices, bandages, a cure-all that is not (a joke line) | Church Trusted: Hereswith free; Church Distrusted: 10 a wound; Church Hostile: refuses (Hunig still sells). Folk Distrusted: Hunig +20% |
| **Respec** | Abbess Hereswith | day | 200 silver; free at Church Honoured | Church ≥ Neutral (combat doc 3.7) |
| **Priest** | Bishop Aethelhard, minster | dawn, day | one blessing per window (proposal, Q4); the baptism (Ch 6, critical); the pilgrim's badge (given at the Ch 6 baptism, as act2 says) | no blessing if `a2_baptism_refused`; Church Hostile: he will not see you |
| **Trader** | Leofgifu the Chandler (Market Street); the Danish traders' row | day, dusk | food, bandages, arrows, torches, candles (a light source for B4 lessons, cosmetic); buys loot. The Danish row sells throwing axes | Folk Distrusted: +20% at Leofgifu; Army Distrusted: +20% at the Danish row; Folk Blood-Enemy: Leofgifu will not sell |
| **Training** | Saebald, Beornoth's practice yard | dawn, day | Saxon drills: **spear-and-shield thrust**, **shield-wall lock** (prepares for Ch 13 and Ch 15 walls), **mounted spear** (after Ch 8). 30–60 s each, XP once; sparring with Beornoth once per window | Crown Distrusted: Saebald drills you "for the King's sake" with no warmth (line only) |
| **Bed and stash** | your lodging (`a2_lodging`: minster guest-house, Beornoth's hall or the hostages' house) | all | save, rest, slot change, global stash (W14) | — |
| **Riding map** | Tidwine at the stables | dawn, day, dusk | Selwood, Thornford, Brueford (B3), the downs (SQ8) as unlocked | Crown Hostile: the stables are closed to you; ride-outs go on foot from the East Gate with a patrol event (6.7) |

### 6.6 How Cyneburh changes between visits

The four states are act2 2.4. What this document adds is **what the player can do in each**:

| Visit | State | Gates | Open side content | Typical minutes (act2 9.2) |
|---|---|---|---|---|
| Ch 6 (critical, 20) | `_summer` | closed (parole) | — | — |
| **Window 1**: after Ch 6 | `_summer` | closed (parole); inside the walls only | SQ7, SQ9, B1 #1–#2, B4 | ~17 |
| Ch 7 (critical, 25) | `_autumn` | closed (parole) until the end of the chapter | — | — |
| **Window 2**: after Ch 7 | `_autumn` | **open** (`a2_parole_lifted`, W8): South and East Gates, the riding map | + SQ8, SQ10, SQ11, B2, B1 #3–#4 | ~25 |
| Ch 8 (critical, 2 here) | `_autumn` (rain) | — | — | — |
| **Window 3**: after Ch 8 | `_autumn` (late, October to December; rain and first frost) | open | + SQ12, B3, B1 #5–#6 | ~20 |
| **Window 4**: Ch 9 days 1–2 | `_christmas` | open | everything still open, until the Witan door | ~8 |
| Ch 9 rest, Ch 10 (critical, 30 + 26) | `_christmas` → `_burning` | closed (Ch 10: the burning) | — | — |

**Story-flag changes** (beyond those in act2's chapter reactivity tables):

| Flag | Change |
|---|---|
| `a2_lodging` | where the bed, stash and morning scene are; which talk is closest |
| `baptized_true` / `baptized_false` / `a2_baptism_refused` | barks from monks and townsfolk; Hunig's price line; Aethelhard's blessing |
| `sq_relic_returned` | the reliquary is back: pilgrims kneel in the church (ambient), Aethelhard greets you first |
| `sq_hostages_protected` / `_reported` | Tosti's carved ship on the sill or an empty sill; Heahmund's barks |
| `sq_wager_won` | Beornoth's men salute; the practice yard opens a third drill early |
| `a2_eydis_captured` | Eydis's cell in the hostages' house (two B1 visits replace #4 and #6, act2 9.3) |
| `a2_memory_7` … `_12` | the object no longer glints |
| `cenwulf_*` | Cenwulf on the minster porch (A2-16) |

### 6.7 How faction standing changes Cyneburh

| Faction | Better | Worse |
|---|---|---|
| **Crown** | Trusted: huscarls nod; Tidwine saddles your horse unasked. Honoured: royal armoury at Eadnoth's; a seat at the King's table at Christmas (ambient). Sworn: the dragon banner over your lodging door | Distrusted: guards follow at 6 m; the King's hall door asks your business each time (2 s bark). Hostile: **a patrol tries to arrest you** on your first ride-out of each window (fight or escape, ~1.5 min, counted in that quest's E/C; bible 4.3) |
| **Church** | Trusted: free healing; monks share news (an overheard scene). Honoured: free respec; relics +25% (combat doc); the bell rings once when you enter the minster (ambient) | Distrusted: healing costs 10. Hostile: monks refuse healing; Wynstan may leave (story) |
| **Folk** | Trusted: market children follow you (summer) and run errands (they point to the nearest memory object if you ask: −30% search time for B4). Honoured: a townsman shows you the minster drain (act2 2.6, Ch 10) | Distrusted: +20% at the market; doors shut in the lanes. Hostile: villagers report you, so one ride-out per window starts with an ambush. Blood-Enemy: nobody in the market sells to you |
| **Army** | Trusted: the Danish row gives you news of Eydis | Distrusted: +20% at the Danish row. Hostile: a berserker ambush on one ride-out (Selwood or the downs) |
| **Kin** | Trusted: B3's young raider listens (side-content 6.3) | Hostile: no hub effect in Cyneburh (Kin land is far away) |

### 6.8 Side content that lives here

**Assumptions:** places from `side-content.md`; travel from the courtyard as 6.2; ride-out times
as 6.10.

| Content | Window(s) | Starts at | Played in | Minutes all / typical | Source |
|---|---|---|---|---|---|
| SQ7 The Bishop's Relic (`sq_relic`) | 1–4 | Aethelhard, the empty reliquary (minster) | minster; market (Hunig's stall, the Danish row); Tanners' lane (Ketil's house); water-gate | 13 / 7 | side-content 5.1 |
| SQ8 The Thegn's Wager (`sq_wager`) | 2–4 | Beornoth, his hall | thegns' halls; East Gate; `L_eorlsdun_downs` (the race) | 14 / 10 | side-content 5.2 |
| SQ9 The Danish Hostages (`sq_hostages`) | 1–4 | Tosti (or a Beornoth bark) | hostages' house; market; the back lanes; King's hall | 11 / 6 | side-content 5.3 |
| SQ10 Letters for Leofrun (`sq_letters`) | 2–4 (meeting 4 can be at the Ch 10 feast) | a letter at your lodging | herb garth; river meadow outside the South Gate; guest-hall; King's hall | 20 / 17 | side-content 5.4 |
| SQ11 The Hermit Priest (`sq_hermit`) | 2–4 | Wynstan / Cenwulf / Leofrun's letter | `L_selwood` | 16 / 10 | side-content 5.5 |
| SQ12 The Border Court (`sq_border`) | 3–4 | Eadric | `L_thornford` | 13 / 7 | side-content 5.6 |
| B1 Court conversations | 1–4 | King's hall, Beornoth's hall, minster, hostages' house | the burh | 10 / 6 | side-content 6.1, act2 9.3 |
| B2 Tafl at the King's table (`a2_tafl_1`, `_2`) | 2–4 | King's bower | the bower | 5 / 2 | side-content 6.2 |
| B3 Defend the Somerset farms (`a2_farm_raid_1`, `_2`) | 3–4 | a farmer at the East Gate | `L_brueford` + `L_brueford_raids` | 8 / 3 | side-content 6.3 |
| B4 Reading lessons and memories #7–#12 | 1–4 | the scriptorium; objects around the burh | the burh | 5 / 2 | side-content 6.4, act2 9.4 |
| **Total** | | | | **115 / 70** | |
| SQ-R1 The Changed Watch (Cenwulf at court) | — | Cenwulf on the minster porch | minster; the west meadow | 12 / 7 (scheduled companion content) | side-content 11.1 |
| Leofrun's memory | — | Leofrun in her bower (guest-hall) | bower; `L_haldwick_867` reused | 6 / 4 (scheduled companion content) | side-content 11.2 |

**By place:** the burh 78 / 50 (SQ7, SQ8 except the race, SQ9, SQ10, B1, B2, B4; the race's 4
minutes are counted here with SQ8 for simplicity); Selwood 16 / 10; Thornford 13 / 7; Brueford
8 / 3.

### 6.9 Satellites

| Satellite | Scene | Size | Reached by | Used by | Contents |
|---|---|---|---|---|---|
| Selwood | `L_selwood` | ~600 × 450 m of old forest | riding map, 20 s cut ("a day's ride west", the cut shows the forest edge at dusk) | SQ11 | the charcoal-burners' clearing; the wine-carter's track; the hermit's spring; the hermitage. A Folk Hostile or Army Hostile ambush, if due, is placed on the wine-carter's track |
| Thornford | `L_thornford` | ~300 × 250 m | riding map or East Gate road, 15 s cut | SQ12 | the moot oak; the disputed strip by the ford; the boundary stones; the reeve's hut; a Danish farm and a Saxon farm facing each other across the ford |
| Brueford | `L_brueford` + `L_brueford_raids` | the Ch 8 map (causeway, farmstead 50 × 40 m, lane, landing) + two raid sites | a farmer at the East Gate, 20 s cut | Ch 8 (critical), B3 | B3 #1 Wulfhild's farm (re-dressed farmstead); #2 the mill on the Parrett (a mill and boat landing added at the landing) |
| The Eorlsdun downs | `L_eorlsdun_downs` (**NEW**) | ~1.4 × 0.9 km of open chalk downs, low detail | out of the East Gate, 6 s riding cut | SQ8 race | the 2.3 km course round the hill's southern shoulder (the summit and beacon stay on the skyline 3 km off, act2 2.3); the hidden ford; the boggy water-meadow shortcut; the beacon flag. Built as terrain + a handful of markers: the cheapest satellite in the game |
| The Somerset road | `L_somerset_road` | 1.2 km linear | Ch 8 only | Ch 8 (critical, 5) | linear mission (act2) |

### 6.10 Travel times

| Trip | Distance | Time | Assumptions |
|---|---|---|---|
| Courtyard → any burh point | 30–206 m | 10–71 s (median ~45 s) | jog 3.5 m/s × 1.2 route factor (6.2) |
| Lodging → courtyard | minster 133 m / Beornoth 175 m / hostages' house 194 m | 46 / 60 / 67 s | the same |
| Courtyard → stables → riding map | 95 m | 33 s, then a 15–20 s cut | — |
| East Gate → downs course start | 0 m | 6 s cut | — |
| South Gate → river meadow (SQ10) | 120 m | 41 s jog / 13 s canter | outside the walls |
| Courtyard → west meadow (Osric's men) | 260 m (via the west wicket in Ch 9, or round by the South Gate: 420 m) | 89 s / 2.4 min jog; 47 s canter | only used by SQ-R1 (scheduled, side-content 11.1) |

### 6.11 Ambient life

| State | Ambient |
|---|---|
| Summer (Ch 6, window 1) | harvest carts at the South Gate; children follow "the Dane" (Folk ≥ Neutral) or throw clods (Folk ≤ −10); monks processing to the hours; laundry at the river steps; a dog asleep under a stall (memory #7) |
| Autumn (Ch 7, windows 2–3) | Osric's ships at the jetties; his men dicing in the west meadow; leaves in the lanes; geese driven to market; rain from Ch 8 (section 11); a thegn's hawk on the courtyard rail |
| Christmas (Ch 9, window 4, Ch 10 feast) | the Christmas fair: mummers, a bear-ward without a bear, roast chestnuts; torches lit at 16:00; snow; carols from the minster; the lists in the courtyard |
| Burning (Ch 10) | (critical only) fire, smoke, bells rung backwards, people fleeing through the gates |

Discoveries placed for the 30-second rule: the six memory objects (#7–#12), Wynstan's chronicle
pages in the scriptorium (journal), the King's falcons (an overheard scene), a Danish rune
scratched on the hostages' house door-post (journal), the gallows outside the South Gate
(empty, then not, after Ch 8 if `a2_farm_raider_message` was not sent: a raider hanged), the
minster drain grating, three loot caches (a purse in the tannery, a lost knife in the lists, a
pilgrim's coin under the river steps).

### 6.12 Exploration time

| Window | New content | All (assumption: all new content is offered at once) | Typical (act2 9.2) |
|---|---|---|---|
| 1, after Ch 6 | SQ7 13 · SQ9 11 · B1 #1–#2 3.5 · B4 5 | 32.5 | ~17 |
| 2, after Ch 7 | SQ8 14 · SQ10 20 · SQ11 16 · B2 5 · B1 #3–#4 3.5 | 58.5 | ~25 |
| 3, after Ch 8 | SQ12 13 · B3 8 · B1 #5–#6 3 | 24 | ~20 |
| 4, Ch 9 days 1–2 | (leftovers) | — | ~8 |
| **Total** | | **115** | **70** |

Player time in Cyneburh (typical): 103 critical + 70 side = **173 min (2.9 h)**, the game's
largest hub. That is why it has four states and three gates' worth of ride-outs: the player sees
something new each visit.

---

## 7. Hub 4: The Fens, Act III

### 7.1 Role

The Fens are **exile**: a king without a hall, a camp on a low island, a white world of ice that
turns to black water. It is the only hub that is mostly **not walkable**: the player crosses it
on skates (frozen) or by punt (thaw), so the hub changes its whole movement model between its two
states. Its layout, areas and coordinates are fixed by `act3-missions.md` section 2; this section
adds services, schedules, faction changes and the minutes.

| | |
|---|---|
| Region id | `hub_fens` |
| Place ids | `fens`, `hartsey_camp`, `swanholm`, `fen_crossings`, `holm_island`, `stowmere_market`, `deep_fens`, `danish_winter_camp`, and act3's `fens_*` sub-areas |
| Scenes | `L_fens` (base); state layers `L_fens_frozen`, `L_fens_thaw`; mission layers `L_swanholm` (Ch 12), `L_holm_island` (SQ14), `L_danish_winter_camp` (SQ15), `L_deep_fens` (SQ17); Ch 13 is `L_whitestone_hill` (linear) |
| Visits | Ch 11, **frozen window**, Ch 12, **thaw window** |
| Critical minutes | 50 |
| Side minutes (all / typical) | 110 / 63 |
| Owning faction | Crown (Hartsey); Folk (Sedgeholt, Ottersey, Stowmere's English side); Army (Stowmere's Danish side) |

### 7.2 Layout and size

**1.5 × 1.2 km** (budget 1.2; act3 2.1). The map, the 15 sub-areas and their coordinates are in
act3 2.2–2.3. The player's anchor is **Hartsey camp** (x 900, y 250), 220 × 160 m, whose smoke is
visible from everywhere and acts as the compass.

| Movement | Speed | Corner to corner (~1.9 km diagonal, ×1.2 channel factor for punts) |
|---|---|---|
| Punt (thaw; running channels in frozen) | 2.5 m/s (3.2 with timed strokes) | ~10 min (budget 1.2) |
| Skates on black ice (frozen) | 5 m/s; 3 m/s on white ice | ~5 min over the meres (act3 2.1) |
| Walking on islands | jog 3.5; mud 1.8 (thaw) | — |
| Fast travel | between found landing stages | a 6 s punt or skate shot (act3 says a 3 s fade; either is inside the 20 s rule) |

### 7.3 Districts and landmarks

See act3 2.3 for the full table. The hub reads as **five places with water between them**:

| District | Coordinates | What it is for the player |
|---|---|---|
| **Hartsey camp** | 900, 250 | home: bed, war-board, smith, infirmary, chapel tent, campfires (C4), practice ground |
| **Sedgeholt** | 380, 300 | the fen-folk: Mildgyth, eels, stew, the chapel of St Botwine with no bell |
| **Stowmere market** | 1400, 420 | trade: the market cross with a ring-knot on one side and a cross on the other; both armies' coin |
| **The Crossings** | 150, 620 | the outlaws' causeway (SQ13) |
| **The north**: Wide Mere, Swanholm, Holm, Gull Reach, the deep fens | 600–1400, 650–1000 | danger: the Danish supply route, Holm's herb garden, the Raven-Feeder's fog |
| Landmarks | the watch-willow (650, 470: the only high point); Hartsey's smoke; the dead alder on Swanholm; Gull Reach's gulls | |

### 7.4 People and merchants

| Person | Role | Where (frozen / thaw) | Slot notes | Content |
|---|---|---|---|---|
| King Eadric (`eadric`) | king in exile | fowler's hut, Hartsey | evenings: audiences (C4) | critical; C4 |
| Beornoth (`beornoth`) | thegn | fowler's hut door; practice ground | dawn: drills | **trainer**; SQ13 giver |
| Abbess Hereswith (`hereswith`) | abbess, healer | infirmary, Hartsey | all slots | **healer**, **respec**; SQ14 |
| Bishop Aethelhard (`aethelhard`) | bishop | chapel tent, Hartsey | dawn: Mass | **priest** (blessing) |
| Brother Wynstan (`wynstan`) | monk | scriptorium corner of the chapel tent | — | SQ14, SQ18; C4 |
| Ecgbald the smith (`ecgbald_smith`) | smith | Hartsey forge (after Ch 11 task 2) | day, dusk | **smith** |
| Tidburh the fletcher (`tidburh_fletcher`) | fletcher | Hartsey | day | **trader** (arrows); C1 task 2 |
| Mildgyth (`mildgyth`), Cudda (`cudda_fenboy`) | fen-folk | Sedgeholt (Mildgyth at Hartsey after Ch 11 if Folk ≥ 10) | — | C3; SQ17 giver; **trader** (food, eel stew) |
| Wermund the Moneyer (`wermund_moneyer`) | Osric's agent | Stowmere | day | SQ16 (antagonist) |
| Wigbert the Frisian (`wigbert_frisian`) | trader | Stowmere (thaw) | day, dusk | **trader**; SQ18 |
| Bard of Holm (`bard_of_holm`) | Danish steward | Holm | — | SQ14 |
| Hogni Salt-Eye, Sigtrygg (conditional) | prisoners | Hartsey pen | — | C4 |
| Tosti, Bersi, Cuthwine, Leofrun, Cenwulf (conditional) | | Hartsey (act3 2.7) | — | C4 |
| **Aelfwaru of Stowmere** (`aelfwaru_stowmere`, NEW) | market-wife (the English half of Stowmere) | Stowmere | day, dusk | **trader** (buys loot, sells food, bandages, torches) |

Generic people: Hartsey ~300 men in Ch 11, growing with `a3_camp_strength` (act3 3.5): shown as
40–80 crowd agents; fen-folk 25 at Sedgeholt, 15 at Ottersey; Stowmere 30 (both peoples);
outlaws 12 at the Crossings; Danish sledge and boat crews on Gull Reach.

### 7.5 Services

| Service | Who, where | Hours | Stock | Faction rules |
|---|---|---|---|---|
| **Smith** | Ecgbald, Hartsey forge (opens after Ch 11 task 2) | day, dusk | Common and Fine swords, spears, axes; gambeson; mail shirt; repairs; **ice-axe** and skate repairs (act3 kit items) | Crown Honoured: the royal armoury carts are here with the King (long mail, Fine swords). Before task 2: repairs only, at the bishop's tent (a monk-armourer, 2× price) |
| **Healer** | Hereswith, infirmary; Mildgyth's eel stew (food and Warmth) at Sedgeholt | all | cures; poultices; stew | Church Trusted: free; Distrusted: 10 a wound; Hostile: refuses. Folk Trusted: stew free (act3 3.8) |
| **Respec** | Hereswith | day | 200 silver; free at Church Honoured | Church ≥ Neutral |
| **Priest** | Aethelhard, chapel tent | dawn, day | one blessing per window (proposal, Q4); Mass on Candlemas Eve (ambient, act3) | as Cyneburh |
| **Godi** | **none** in the Fens (deliberate: the player's Danish side is starved here) | — | — | — |
| **Trader** | Tidburh (arrows), Hartsey; Mildgyth's people (food, reed-moss dressings), Sedgeholt; Aelfwaru and the Danish stalls, Stowmere; Wigbert (thaw) | day, dusk | food, bandages, arrows, torches, fire-kit refills; Stowmere buys loot | Folk Distrusted: +20% at Stowmere and Sedgeholt (act3 3.8); Army Distrusted: +20% at Stowmere's Danish stalls; Folk Blood-Enemy: nobody sells at Sedgeholt or Stowmere's English half |
| **Training** | Beornoth, the practice ground (and the fyrd drill if `a3_war_way = burh`) | dawn, day | **ice footing** (fighting on skates), **punt-pole strike**, **wall brace and stab** (for Ch 13); XP once each | none |
| **Bed and stash** | your bed, Hartsey | all | save, rest, "Rest until the answer comes" starts Ch 12 (act3) | — |
| **Fast travel** | landing stages (braziers) | all | Hartsey, Sedgeholt, Stowmere, the Crossings (after SQ13); **Holm Reach, the deep-fen edge and the Crossings reach** (revealed from the watch-willow in Ch 11 beat 6; act3 2.4, A3-32; audit pass 2, F3) | none |
| **Warmth** | fires at landing stages, Sedgeholt, Ottersey; the fire-kit | frozen | act3 3.2 | Folk Trusted: stew refill |

### 7.6 How the Fens change between visits

| State | When | Movement | What changes | Open content (act3 1.2) | Typical minutes |
|---|---|---|---|---|---|
| Ch 11 (critical, 30) | Jan–Feb 884 | skates; walk on white ice | (act3 4) | — | — |
| **Frozen window** | after Ch 11 to Ch 12 | skates | snow; Danish sledges on Gull Reach; Warmth | SQ13, SQ14 (deadline: Ch 12), SQ16, C1, C2 #1, C3 #1, C4 talks 1–2 | **61 / 39** |
| Ch 12 (critical, 20) | late Feb | skates; Swanholm | (act3 5) | — | — |
| **Thaw window** | Mar to 27 Apr | punts; mud | fog mornings; geese; Danish **boats** on Gull Reach; Frisians back at Stowmere | + SQ15 (Kin ≥ 10), SQ17, SQ18 (`monastery_burned`), C2 #2–3, C3 #2, C4 talks 3–6; SQ13, SQ16, C1 still open | **49 / 24** |

**The camp grows** with `a3_camp_strength` and the Ch 11 tasks (act3 2.6): the forge (task 2),
the smoke racks (task 1), the boat-yard (task 3), the palisade (`a3_war_way = burh`). Each
addition is a prop layer inside `L_fens_frozen`/`_thaw` toggled by flag, so the player sees the
Fen Kingdom being built.

**Story-flag changes:** Sigtrygg in the pen (`a3_sigtrygg_captive`) or not; Leofrun in the
infirmary (`a2_saved_leofrun`); Eydis at Hartsey (`sq_eydis_deserted`); the outlaws or Thrand in
camp if recruited; Hogni in the pen if kept. Act3 2.7 has the full list.

### 7.7 How faction standing changes the Fens

Act3 3.8 is the binding table. Hub-visible parts, in one place:

| Faction | Better | Worse |
|---|---|---|
| **Folk** | Trusted: stew refills Warmth at Sedgeholt; reed-cutters warn of Danish patrols (an icon). Honoured: fen scouts in camp; children skate beside you | Distrusted: +20% at Stowmere; fen-folk hide when you pole past. Hostile: the camp is betrayed once (Ch 11) |
| **Church** | Trusted: free healing. Honoured: free respec | Distrusted: monks charge. Hostile: refuse |
| **Crown** | Trusted: Beornoth backs your orders. Honoured: the royal armoury at Ecgbald's | Distrusted: a royal thegn watches you in camp |
| **Army** | Trusted: Norse bluffs +20% (SQ14, SQ15) | Hostile: a berserker ambush on one hub route in the thaw |
| **Kin** | Trusted: SQ15 opens | Hostile: Danish raiders attack Hartsey once in the thaw (replaces C2 #3) |

### 7.8 Side content that lives here

| Content | Window | Starts at | Played in (landing stage) | Minutes all / typical | Source |
|---|---|---|---|---|---|
| SQ13 The Ferryman's Toll (`sq_ferry`) | both | Beornoth, war-tent | `fen_crossings` (the Crossings) | 13 / 9 | side-content 7.1 |
| SQ14 Fever in the Fens (`sq_fever`) | frozen (deadline) | Wynstan and Hereswith, infirmary | `L_holm_island` (no landing stage: skate in) | 16 / 13 | 7.2 |
| SQ15 Eydis's Choice (`sq_eydis`) | thaw; Kin ≥ 10 | a red-cloth message (Kolbeinn) | a burned church at the fen edge, 300 m from `L_danish_winter_camp` (travel cut from Gull Reach) | 14 / 8 | 7.3 |
| SQ16 The Coin of Two Kings (`sq_coin`) | both | a fyrdman, Hartsey | `stowmere_market`; the eel-house mint | 15 / 8 | 7.4 |
| SQ17 The Raven-Feeder (`sq_raven`) | thaw | Mildgyth | `L_deep_fens` | 13 / 7 | 7.5 |
| SQ18 The Heron Gospel (`sq_gospel`) | thaw; `monastery_burned` | Wynstan | `stowmere_market` | 9 / 3 | 7.6 |
| C1 Build the Fen Kingdom | both | the camp board (war-tent) | Hartsey and around | 10 / 5 | 8 |
| C2 Supply-boat raids and village defence | #1 frozen; #2–3 thaw | the war-board | Gull Reach; Ottersey | 10 / 4 | 8 |
| C3 Fowling and eel-traps | #1 frozen; #2 thaw | Mildgyth; Cudda | Sedgeholt and the meres | 4 / 2 | 8 |
| C4 Fen campfire conversations | 2 frozen; 4 thaw | campfires, Hartsey | Hartsey | 6 / 4 | 8 |
| **Total** | | | | **110 / 63** | |

### 7.9 Travel times

**Assumptions:** straight-line distances from act3's coordinates, ×1.2 for channels; punt 2.5 m/s;
skates 4 m/s average (black and white ice mixed); fast travel 6 s. Every leg has a fen moment at
least every 60 s (act3 2.4), so no leg is empty travel.

| From Hartsey (900, 250) to | Distance | Punt (thaw) | Skates (frozen) | Fast travel |
|---|---|---|---|---|
| Ottersey (560, 160) | 352 m | 2.8 min | 1.8 min | — |
| Watch-willow (650, 470) | 333 m | 2.7 min | 1.7 min | — |
| Swanholm (900, 650) via the north landing | 400 m | 3.2 min | 2.0 min | — |
| Sedgeholt (380, 300) | 522 m | 4.2 min | 2.6 min | 6 s |
| Stowmere (1400, 420) | 528 m | 4.2 min | 2.6 min | 6 s |
| Black Mere (600, 650) | 500 m | 4.0 min | 2.5 min (thin ice: walk) | — |
| The Crossings (150, 620) | 836 m | 6.7 min | 4.2 min | 6 s to the **Crossings reach** stage (from Ch 11 beat 6), then ~300 m on foot (2.0 min with SQ13's toll-rope beat); the ferry stage itself after SQ13 |
| Holm (1350, 1000) | 874 m | 7.0 min | 4.4 min | 6 s to **Holm Reach**, then ~300 m through the reed-bed (2.0 min with SQ14's signal beat) |
| The deep fens (250, 1000) | 991 m | 7.9 min | 5.0 min | 6 s to **the deep-fen edge**, then ~300 m (2.0 min with SQ15's or SQ17's beat) |
| Hrolf's winter camp (1.8 km north) | off-map | travel cut (20 s) from Gull Reach | — | — |

Quest legs that are long (Holm, the deep fens, the Crossings) are **not** walked or punted for the
budget: the quest fast-travels to the matching reach stage (counted 0) and counts only the last
~300 m, which holds a story beat; every quest returns home by fast travel (0). The long punt and
skate legs in this table stay open for players who want them and are not budgeted (side-content 0.1;
act3 2.4; audit pass 2, F3).
Inside Hartsey camp everything is within 160 m of the bed (≤ 55 s at a jog).

### 7.10 Ambient life

| State | Ambient |
|---|---|
| Frozen | breath steam; skaters; ice-fishers at holes; Danish sledges far off on Gull Reach (avoid or ambush); snow-laden reeds that shed when brushed; fowlers' nets; a frozen Danish horse; wolves heard at night |
| Thaw | morning fog that burns off by the day slot; geese and herons; reed-cutters; eel-traps lifted; Frisian sails at Stowmere; frogs at night; mud on every path; boats on Gull Reach |
| Hartsey (both) | the camp board's pegs; men drilling; the King walking alone at dusk; Mass at dawn in the chapel tent; the smoke racks |

### 7.11 Exploration time

| Window | All / typical (act3 1.2) |
|---|---|
| Frozen (after Ch 11) | 61 / 39 |
| Thaw (after Ch 12) | 49 / 24 |
| **Total** | **110 / 63** |

Player time in the Fens (typical): 50 critical + 63 side = **113 min (1.9 h)**.

---

## 8. Hub 5: The Northumbria road and the Haldwick approaches, Act IV

### 8.1 Role

The road is **the way home**: open moor under a big sky, three rivers, the Roman Street running
north, and from halfway up the map the black headland of Haldwick always on the skyline. It is
the largest hub (3 × 4 km) and the shortest stay (one window): a riding hub where the player
gathers the old oaths, buys ships, clears outposts and waits for the night of the siege. Its
layout, places and travel times are `act4-missions-and-endings.md` section 3; this section adds
the services, people, faction changes, scenes and minutes.

| | |
|---|---|
| Region id | `hub_north` |
| Place ids | `northumbria_road`, `barrow_watch`, `tees_crossing`, `twin_oaks_farm`, `wending_stone`, `burnt_mill_ford`, `gallow_law`, `wearmouth_ferry`, `haldwick_siege_camp`, `haldwick_village`, `haldwick_harbour`, `haldwick_cliffs`, `frisa_wic` |
| Scenes | `L_northumbria_road` (the region's persistent scene: lighting, sky, the sea, the streaming controller, the camp's systems); 12 streamed cells `L_road_a1` … `L_road_c4` (**NEW** ids, W10); time states `L_road_day`, `L_road_dusk`, `L_road_eve` (**NEW** scene ids for act4's states); `L_haldwick_harbour` (shared with Ch 15, W9) |
| Visits | Ch 14 beats 2–6 (critical, 18 min) with **one window** from the Tees (beat 3) to the map table (beat 5); Ch 15 starts here (`road_eve`) |
| Critical minutes | 18 |
| Side minutes (all / typical) | 71 / 46 |
| Owning faction | none: the camp belongs to whoever came (Kin, Crown, Church, Folk, Army by their tiers at the muster) |

### 8.2 Layout and size

**3 km west–east × 4 km south–north**, the sea along the east edge (act4 3.1–3.2). Streamed as
12 cells of 1 × 1 km (W10). The camp on the moor (200 × 150 m) is the hub's centre; Haldwick's
headland is visible from the whole north half.

| Cell | x (km) | y (km) | Contents |
|---|---|---|---|
| `L_road_a1` | 0–1 | 0–1 | Barrow Watch (D2 #1); Twin Oaks farm and its fold (SQ19 A) |
| `L_road_b1` | 1–2 | 0–1 | the south entry from Jorvik (the raven milestone); the Tees crossing (Ch 14 beat 3) |
| `L_road_c1` | 2–3 | 0–1 | the coast, empty farms; road event 1 |
| `L_road_a2` | 0–1 | 1–2 | Gallow Law and its beacon (D2 #2) |
| `L_road_b2` | 1–2 | 1–2 | the Street; the Wending Stone (D3); Burnt Mill ford (critical leg B); road events 2–3 |
| `L_road_c2` | 2–3 | 1–2 | the Wear-mouth ferry (SQ19 B) |
| `L_road_a3` | 0–1 | 2–3 | high moor; gorse; sheep |
| `L_road_b3` | 1–2 | 2–3 | **the camp on the moor** (`haldwick_siege_camp`); road event 4 |
| `L_road_c3` | 2–3 | 2–3 | **the Haldwick headland** (exterior only, HLOD); the village and harbour (`L_haldwick_harbour` streamed in when within 150 m); the gorse slope (SQ21); road event 6 |
| `L_road_a4` | 0–1 | 3–4 | moor to the Tyne |
| `L_road_b4` | 1–2 | 3–4 | the Tyne and its Roman bridge (road event 5) |
| `L_road_c4` | 2–3 | 3–4 | Wulfstan's hut and the cliffs (`haldwick_cliffs`, W11); Frisa-wic (SQ20) at the Tyne mouth |

**Streaming rule:** the player's cell and its 8 neighbours are loaded (at most 9 of 12); the far
cells show only a terrain HLOD and the skyline (Haldwick, Gallow Law's beacon, the sea). At a
gallop (13 m/s) a cell is crossed in ~77 s, so the 3 × 3 window gives at least 77 s of warning to
load a new row (target load time per cell: ≤ 3 s).

### 8.3 Landmarks

| Landmark | Where | Read from |
|---|---|---|
| The Haldwick headland and burh (L1) | c3 | everywhere north of y = 1.5 km |
| Gallow Law's beacon cage | a2 | the whole south-west; lit at night after D2 #2 is not done |
| The Roman Street | runs S → N through b1–b4 | it is the critical path; milestones every 1,000 paces |
| The three rivers (Tees, Wear, Tyne) | rows 1, 2, 4 | each a line across the map: the player always knows which "row" he is in |
| The sea | the east edge | sound and light; gulls |
| The camp's smoke and banners | b3 | from the moor; banners by faction present (act4 5.8) |

### 8.4 People and merchants

| Person | Role | Where | Content |
|---|---|---|---|
| Asgeir (`asgeir`), Kolbeinn (`kolbeinn`) | Kin captains (Kin ≥ 10) | the Kin fires in camp | **trainer**; D1; Kin blót (8.5) |
| Beornoth (`beornoth`) | Crown captain (Crown ≥ 10 or `sq_wager_won`) | the royal lines | D1; **royal armoury** wagon at Crown Honoured |
| Brother Wynstan (`wynstan`) | (if still with you) | the chapel tent | D1; blessing (if no bishop) |
| Bishop Aethelhard (`aethelhard`) | (Church Sworn only, `evt_bishop`) | the chapel tent | blessing |
| Eydis (`eydis`) | (by Act III outcome) | the Kin fires or the sea | D1 |
| Hauk Barley-Beard (`hauk_barley_beard`) | the host's sutler; runs **the quartermaster's cart** (act4 Ch 15 beat 2) | camp | **trader** |
| **Vigfus Arm-Ring** (`vigfus_armring`, NEW in 5.4) | arms-trader following the host | a forge wagon in camp | **smith** |
| **Ozur Soot-Hand** (`ozur_smith`, NEW in 4.4) | Sigtrygg's smith, with the Kin men (Kin ≥ 10) | the Kin fires | Masterwork axes at Kin Honoured |
| Hallvard the Carver (`hallvard_carver`) | carver | the Wending Stone | D3 |
| Wulfstan (`wulfstan`) | fisherman | his hut on the cliffs | SQ19; Ch 15 sea-cave guide |
| Beorhtel (`beorhtel`) | ferryman | the Wear-mouth ferry | SQ19 B; fast travel at the ferry |
| Ecca and Ebba | twins | Twin Oaks farm | SQ19 A |
| Wulfgar the Ox (`wulfgar_ox`) | smith inside Haldwick village (enemy-held) | his smithy | SQ19 C (no services) |
| Radbod the Frisian (`radbod`) | ship-captain | the *Golden Hen*, Frisa-wic | SQ20; **trader** (buys loot at +10%; proposal) |
| Saewine (`saewine`) or a fisher-girl | | the moor below the camp | road event 4 |
| Cola (`cola_runaway`) | runaway thrall | the gorse slope | SQ21 |

Generic people: the host in camp (shown as 60–120 crowd agents by faction), sentries, horse
lines, camp women and cooks, Osric's rider patrols (road event 6), Hrolf's outpost garrisons (D2),
settler families on the road, Frisian traders at Frisa-wic (25).

### 8.5 Services

| Service | Who, where | Hours | Stock | Faction rules (read at the muster, bible 4.3) |
|---|---|---|---|---|
| **Smith** | Vigfus Arm-Ring, the forge wagon | day, dusk | Common and Fine weapons; mail shirt; spectacle helmet; shields; repairs | Kin Honoured: Ozur sells Masterwork axes at the Kin fires. **Crown Honoured: Beornoth's wagon** with long mail and Fine swords (the royal armoury). Army Distrusted: Vigfus +20% |
| **Healer** | the monks in the chapel tent; a camp leech (generic, always present) | all | cures (monks); the leech cures for 10 a wound | Church Trusted: monks heal free (act4 5.8). Church Hostile: monks refuse (the leech still serves). Folk Trusted: villages share food: free healing in the camp, +2 bandages (act4) |
| **Respec** | **none** | — | — | Thordis on the Thing-field (Ch 14 beat 1) is the last respec before the finale (act4) |
| **Priest or godi** | the camp monks or Wynstan (Christian); Asgeir's blót at the Kin fire (pagan, Kin ≥ 10) | dusk | one blessing in the window (proposal, Q4) | the faith rules of 3.2 |
| **Trader** | Hauk Barley-Beard, the quartermaster's cart; Radbod and the Frisian booths, Frisa-wic | day, dusk | food, bandages, arrows, torches; the hooded lantern (Ch 15 stealth routes); buys loot. Radbod: amber, wine, a Frisian cloak (cosmetic) | Folk Distrusted: +20% at the village and road traders; Army Distrusted: +20% at Hauk's cart; Folk Blood-Enemy: no village sells |
| **Training** | the sparring ring by the council tent: Asgeir (Kin ≥ 10), otherwise Beornoth (Crown ≥ 10), otherwise Kolbeinn | dawn, day | drills for the Ch 15 routes: **ladder climb and push-off**, **night takedown in wool**, **ram team** (30–60 s each, XP once) | — |
| **Bed and stash** | your tent in camp | all | save; rest; the second rest triggers SQ21's night (act4) | — |
| **Fast travel** | six waypoints (8.6) | all | — | the ferry needs `sq_oaths_beorhtel` |

### 8.6 Fast travel and travel times

| Waypoint | Cell | Found by | Flag (NEW) | From the camp by road (act4 3.4) |
|---|---|---|---|---|
| The Tees crossing | b1 | Ch 14 beat 3 (always) | `a4_waypoint_tees` | 2.0 km ≈ 3.7 min via Twin Oaks road; ~3.0 min direct |
| Burnt Mill ford | b2 | Ch 14 leg B (always) | `a4_waypoint_burnt_mill` | ~0.9 km ≈ 1.7 min |
| The camp on the moor | b3 | Ch 14 beat 4 (always) | `a4_waypoint_camp` | — |
| The Wear-mouth ferry | c2 | reaching it **and** `sq_oaths_beorhtel` | `a4_waypoint_ferry` | 1.7 km ≈ 3.1 min |
| Wulfstan's hut | c4 | reaching it | `a4_waypoint_wulfstan` | 0.9 km ≈ 1.7 min |
| Frisa-wic | c4 | reaching it | `a4_waypoint_frisawic` | 1.8 km ≈ 3.3 min |

Fast travel between found waypoints is a 6 s riding shot. **Not** named `a4_muster_*`: that
prefix belongs to `MusterService` (act4). Other times are act4 3.4 (canter 9 m/s, road distance):
Haldwick village edge 2.2 min; Gallow Law 2.2; Barrow Watch 4.4; the Wending Stone 2.0; Twin Oaks
3.7. Road events (act4 3.5) keep every ride under 60 s of silence.

### 8.7 How the road changes

| State | When | What changes |
|---|---|---|
| `road_day` (`L_road_day`) | Ch 14 beats 2–4 and the window | the host as a crowd ribbon on the Street (beats 2–4), then encamped; gorse in flower; larks |
| `road_dusk` (`L_road_dusk`) | the window's evenings (rest at the tent) | fires by faction; D1 campfire talks; Haldwick's windows lit across the moor |
| night (scripted) | the second night only | SQ21: horns and dogs below Haldwick (act4) |
| `road_eve` (`L_road_eve`) | 23 June, Ch 15 start | the army marching out; the camp emptied; the route's intro |

**Flag-driven changes:** which faction fires exist (Kin, Crown, Church, Folk, Army by tier;
act4 5.8); `a4_food` (hungry or fed camp barks; `taken` removes road event 4); oath retainers
arriving at the camp (SQ19 D: the old men at dusk); `a4_sigtrygg_present`; ships in the bay
(Sigtrygg's, Eydis's, Radbod's *Golden Hen* by SQ20's outcome); D2 outposts burned or not
(Gallow Law's beacon dark or lit).

### 8.8 How faction standing changes the road

Read **once at the muster** (bible 4.3; act4 5.8): who comes, and therefore which services, fires
and companions are in camp.

| Faction | Better | Worse |
|---|---|---|
| **Kin** | Trusted: Asgeir, Kolbeinn and 10 hirdmen; the Kin fire and blót; Honoured: Ozur's Masterwork axes; Sigtrygg's longships | Hostile: Kin assassins the night before (Ch 14 beat 6); Eydis's ships for Hrolf |
| **Crown** | Trusted: Beornoth's men; Honoured: royal thegns, siege equipment, the royal armoury wagon | Hostile: no royal troops; the King will not recognise your claim |
| **Church** | Trusted: monks heal free; Honoured: sanctuary banners; Sworn: the bishop in person | Distrusted: monks charge; Hostile: monks refuse, Saxon troops waver |
| **Folk** | Trusted: villages share food (free healing, +2 bandages); Honoured: fishermen show the sea-cave | Distrusted: +20% at road traders; Hostile: villagers warn Osric; the sea-cave closes; an ambush on one ride (road event 6 becomes a fight) |
| **Army** | Trusted: Danish guards accept bluffs; Honoured: half of Hrolf's men desert | Hostile: berserker ambushes in the wild (one per window, on the road to Barrow Watch or Gallow Law) |

### 8.9 Side content that lives here

| Content | Starts at | Played in (cells) | Minutes all / typical | Source |
|---|---|---|---|---|
| SQ19 The Old Oaths (`sq_oaths`) | the journal (Cenwulf's names) or Wulfstan | Twin Oaks (a1), the ferry (c2), Haldwick village (c3), the camp (b3) | 28 / 22 | side-content 9.1 |
| SQ20 Ships for Silver (`sq_ships`) | Radbod, the *Golden Hen* | Frisa-wic (c4) | 12 / 7 | 9.2 |
| SQ21 Hrolf's Thrall (`sq_runaway`) | Kolbeinn or the sentry, the second night | the gorse slope and the beck below Haldwick (c3) | 11 / 7 | 9.3 |
| D1 Campfire conversations | the camp fires | the camp (b3) | 8 / 5 | 10.1 |
| D2 Clear Hrolf's outposts (`a4_outpost_1`, `_2`) | the war-board in the council tent | Barrow Watch (a1), Gallow Law (a2) | 8 / 3 | 10.2 |
| D3 Eadwulf's rune-stone (`a4_runestone_done`) | Hallvard | the Wending Stone (b2) | 4 / 2 | 10.3 |
| **Total** | | | **71 / 46** | |

### 8.10 Ambient life

Larks and curlews over the moor; sheep that scatter from the horse; gorse smell (a line);
burned steadings; the host: smiths at the forge wagon, dice, a priest and a godi pointedly
ignoring each other, a Frisian sail in the bay, children from the village bringing fish (road
event 4); at dusk the faction fires and singing; Haldwick's lights on the headland; at night the
sea and Osric's watch-horns.

### 8.11 Exploration time

One window: **71 / 46** (budget 4.4, Act IV). Player time on the road (typical): 18 critical +
46 side = **64 min (1.1 h)**, plus 4 critical minutes at the Jorvik muster (counted in H2).

---

## 9. Haldwick: the level that opens and closes the game

### 9.1 Role and rule

Haldwick is not a hub: the player never shops or idles there. It is the game's **bookend
level**: the burning of 867 (the Prologue, 20 min), the siege of 884 (Ch 15–16, 63 min) and the
six playable ending vignettes (20 min). It is the single most important space in the game, and
the rule that governs it is the bible's: **the hall, yard, postern and solar keep one layout in
867 and 884** (bible 3.1; act1 4.3; act4 4.1). The player who learned the hall as a boy finds his
way through it as a man.

| | |
|---|---|
| Place ids | `haldwick` and its sub-areas: `haldwick_hall`, `haldwick_yard`, `haldwick_postern`, `haldwick_solar`, `haldwick_chapel`, `haldwick_walls`, `haldwick_harbour`, `haldwick_sea_cave` (bible); act4 adds `haldwick_village`, `haldwick_sea_stair`, `haldwick_ravine`, `haldwick_main_gate`, `haldwick_kitchen_passage`, `haldwick_harbour_gate`, `haldwick_bakehouse` |
| Scenes | `L_haldwick_867` (Prologue); `L_haldwick_884` (base for Ch 15, Ch 16 and the Epilogue) with geometry layers `L_haldwick_ravine`, `L_haldwick_sea_cave`, `L_haldwick_harbour` (shared, W9); route layers `L_h884_postern`, `_seacave`, `_sea`, `_siege`, `_parley`, `_frontal`; `L_h884_finale`; state layers `L_haldwick_884_night`, `_burning`, `_dawn` (act4's `haldwick_884_*` with the `L_` prefix); Epilogue layers `L_epi_lord`, `_hall`, `_jarl`, `_kinslayer`, `_red`, `_wolf` (W6); `L_cs_hall_coda_900` |
| Size | 867: the headland ~260 × 180 m (the burh; budget 1.2 says ~300 × 200 m, W3). 884: the level is 600 × 450 m (the burh, the neck of the headland, the approaches and the moor road; act4 4.1) |
| Critical minutes | Prologue 20 · Ch 15 35 · Ch 16 28 · Epilogue 20 = **103** |
| Side minutes | 0 (SQ19 part C, SQ21 and the Ch 15 sea route use the village, which is part of H5) |

### 9.2 How one hall is built twice

| Part | 867 (`L_haldwick_867`) | 884 (`L_haldwick_884`) | Shared |
|---|---|---|---|
| Hall (40 × 15 m) | Eadwulf's: boar tapestry, bright shields, the feast | Osric's: the boar tapestry hung beside Osric's green; new benches; a second hearth-chain | **one prefab** `PF_haldwick_hall` with two dressing sets; same pillars, dais, hearth, doors |
| Yard (70 × 45 m) | the well; the kennels; the weaving shed | the well; Hrolf's tents; the Midsummer fire; Wulfgar's siege forge | the yard's ground mesh, the well, the buildings' shells |
| Postern and 60 m ravine path | the escape (`cs_pro_postern`) | the Postern route (`oath` ≥ 4) | one prefab and one `NavMeshLink` set |
| Solar | Eadwulf's chamber | Osric's chamber (the hostage timing scene) | one prefab |
| Walls | timber, low | re-built in stone at the gate; higher palisade | the line of the walls is the same; only the wall kit differs |
| Outside | not playable beyond the burh | the neck, the moor road, the harbour, the sea | — |

**Originality:** Haldwick is designed from the story's needs: a black basalt headland with one
neck of land, a timber hall on stone footings, a whitewashed chapel, a 90-step sea stair and a
tidal cave (act4 4.2). It is **not** modelled on any real or televised fortress; references for
the art pass are generic (Northumbrian coastal geology, excavated Anglo-Saxon hall plans), never
a specific castle or a set from a film or series.

### 9.3 States and days

| Visit | Date | Time and light (section 11) | Layers |
|---|---|---|---|
| Prologue | October 867 | the feast at dusk; the attack at night; the escape by the postern in the dark | `L_haldwick_867` |
| Ch 15 | 23 June 884 | 22:00–02:30, a Midsummer night that never goes fully dark; fires on the walls; a thin moon | `L_haldwick_884` + `_night` + one route |
| Ch 16 | 24 June 884 | the burning hall; dawn at 04:40 | `_burning` → `_dawn` |
| Epilogue | Lord: Winterfylleth night (Oct 884) · Hall: Yule 884 (coda: 900, the minster) · Jarl: Winter Nights, mid-October · Kinslayer: Yule · Red: Midsummer Day evening and the next morning · Wolf: Lammas morning, 1 August | one vignette ~120 × 80 m each (act4 7) | `L_haldwick_884` + one `L_epi_*` layer |

---

## 10. Hub-like moments inside missions

Several critical-path chapters contain a short free-walk "camp" where the player talks to
companions before a battle. They are **not hubs**: no services, no side content, no windows.
They are listed so the level team builds them with the same anatomy (a fire, talk spots, a bed
that ends the scene) and the same ambient rules.

| Chapter | Place | Size | Minutes (in the chapter's budget) | Contents |
|---|---|---|---|---|
| Ch 2 | the beach camp below St Cuthred's (`L_st_cuthreds`) | ~60 × 40 m | inside Ch 2 (act1 6) | the fire; `dlg_ch2_camp`, `dlg_ch2_night` |
| Ch 4 | the Thing camp (H2) | 200 × 150 m | Ch 4 beat 2: 9 | three of four camp visits (act1 8.4) |
| Ch 5 | the camp slope above Ashby (`L_ashby_road`) | 150 × 100 m | inside Ch 5 (act1 9) | `dlg_ch5_camp_*` (Sigtrygg, Eydis, Wynstan, the river) |
| Ch 13 | the eve at Hartsey before the march (H4, `L_fens`) | Hartsey camp | inside Ch 13 (act3) | `dlg_ch13_eve_*` (vow, plea, Leofrun, Wynstan, Eydis) |
| Ch 14 | the last night in camp (H5) | 200 × 150 m | Ch 14 beat 6: 5 | `dlg_ch14_night_*`, `cs_ch14_last_night` (act4) |
| Ch 15 | the quartermaster's cart (H5 camp, `road_eve`) | — | Ch 15 beat 2: 1 | swap mail for wool; blacken the blade; the hooded lantern (act4) |

---

## 11. Day, night and weather

### 11.1 Principles

1. **Authored, not simulated.** Every mission has a scripted time and weather taken from the
   story's dates (bible 2). Hubs use **time slots**, not a clock. Nothing waits on the sun.
2. **Light tells the story.** The game moves from the warm fire-light of the steading to the grey
   of Cyneburh's autumn, the white of the Fens, and the never-dark Midsummer night of the siege.
   Each act has one dominant light; each hub state has its own Volume.
3. **Weather is a state, not a dice roll.** A hub state has two or three authored weather presets
   (e.g. spring steading: rain / showers / clear after rain). The preset is picked when the player
   rests, never changes in front of him, and never blocks content.
4. **Light and weather change play only in ways the player can read** (11.4): darker means
   harder to see, rain means harder to hear, snow keeps tracks, ice and mud change movement.

### 11.2 Hub time slots

| Slot | Clock (for lighting only) | Sun | What it is for |
|---|---|---|---|
| **Dawn** | 05:00–08:00 (by season) | low, warm-cool | training, Mass, Thorvald at the grove, fog in the Fens |
| **Day** | 08:00–17:00 | high | most services and quests |
| **Dusk** | 17:00–20:00 | low, warm | hearth talks (A1, B1, C4, D1), tafl, evening audiences |
| **Night** | 20:00–05:00 | moon or none | stealth steps, the grove, Geir's rounds, SQ21 |

- Arriving in a hub puts the player in the slot the story says (e.g. the winter window opens at
  **day**, the morning after the holmgang).
- **Resting at the bed** moves to the next slot with a 3 s fade (and saves). Two rests in a row
  move two slots. There is no wait menu and no hour counter.
- **Quest steps that need a slot** (SQ2's night theft; SQ10's secret meetings; B2 tafl at dusk)
  show a sun or moon icon on the board and in the journal. When the player talks to the giver in
  the wrong slot, the giver offers "Meet me after dark" and the bed's prompt says "Rest until
  dark" (one press).
- Slots per hub: H1 all four; H2 day, dusk, night (the alehouse loft); H3 all four (the minster
  bell rings each slot); H4 all four (frozen nights drain Warmth outdoors, act3 3.2); H5 day and
  dusk, plus the scripted second night (SQ21).

### 11.3 Time and weather in every chapter

| Chapter | Date (bible 2) | Time of day | Weather | Light and grade | Gameplay effect |
|---|---|---|---|---|---|
| Prologue (867) | October 867 | dusk feast → night attack → the postern in the dark | clear, cold; then smoke | warm hall-light; the attack lit by fire; the escape in blue-black | darkness: the child's stealth uses the half-range cones (11.4) |
| Prologue (871, 875) | spring 871; August 875 | day | soft overcast; summer dust | warm, bright, a slightly bleached "memory" grade | none |
| Ch 1 | Yule 882 | afternoon arrival → the feast at dusk → night (the forge, the grove) → the holmgang at dawn | snow lying; light snow at dawn | fire-lit hall; blue moonlight on snow; a pale dawn | snow keeps tracks (not used in Ch 1); ice on the hill path (slower jog) |
| Winter window | Yule-tide | player's slot | presets: still and clear / light snow / grey thaw-day | as Ch 1 | snow tracks in the yard (ambient); the frozen river is walkable |
| Ch 2 | early spring 883 (Lent) | the voyage by day; the landing at dawn; the beach camp at night | sea mist at the landing; smoke from the burning | grey-green sea, white mist | fog cuts sight cones by 40% at the landing (helps the quiet approach) |
| Ch 3 | spring 883 | night | rain | wet, dark; lantern pools | rain cuts hearing radius by 30% and masks Cenwulf's cough at the weir (act1 7.3) |
| Spring window | April 883 | player's slot | presets: showers / clear after rain / fog at dawn | greener, brighter | mud in the yard (cosmetic) |
| Ch 4 | Midsummer 883 | day visits → dusk Thing → the short night tail (never fully dark, ~23:00–02:00) → grey dawn | clear, warm | long golden dusk; a blue twilight night | twilight: cones at 75% range (not the full night half-range) |
| Ch 5 | mid-August 883 | the march by day; the camp at night; the battle in dawn mist; the aftermath at evening | dry; dawn ground-mist | dust and gold; white mist at the ford | mist: enemy archers' range −30% in the first wall segment (act1 9 if used; otherwise visual only) |
| Ch 6 | late August 883 | day | sun | warm, saturated; Crown blue reads strongly | none |
| Ch 7 | early September 883 | evening feast → night streets (the tail) | clear, cool | candle-light; moonlit lanes | darkness for the tail |
| Ch 8 | October 883 | the ride by day; Brueford at dusk and night | rain | grey, low cloud | rain: hearing −30%; tracks wash out |
| Ch 9 | Christmas 883 | days 1–2 (window 4); the trial by day; the Witan; torches at 16:00 | snow | white, holly-red; early dark | snow tracks in the courtyard (the theft investigation can read them) |
| Ch 10 | 5–6 January 884 | the feast at dusk → the fire at midnight → dawn about 08:00 | hard frost, clear | fire-orange against blue snow | fire volumes block routes; smoke cuts sight |
| Ch 11 | January–February 884 | days; the night raid | frozen; clear or snow | flat white, low sky | ice traversal; Warmth; snow tracks (act3 3.3) |
| Frozen window | | player's slot | presets: clear frost / snow / freezing fog | | as Ch 11 |
| Ch 12 | late February 884 | day; snow from noon; the truce on Swanholm | snow | darkening white | snow tracks |
| Thaw window | March–April 884 | player's slot | presets: morning fog / showers / clear | green, wet | punts; mud slows to 1.8 m/s on islands |
| Ch 13 | April 884 (after Easter) | the march at dusk; the battle from dawn in fog | dawn fog that burns off by segment 3 | grey-white to clear | fog: sight −40% in the opening (used by the Fen path tactic) |
| Ch 14 | May 884 | day; camp at dusk; the last night | fair; wind off the sea | big sky; long dusk | none |
| Road window | May–June | day / dusk | presets: bright / blowing cloud / sea fret at dusk | | sea fret: sight −40% near the coast (Osric's patrols are easier to avoid) |
| Ch 15 | 23 June 884 | 22:00 → 02:30 | clear; a thin moon | "never fully dark": blue twilight with warm fire pools (act4 4.1) | twilight cones (75%); dark under walls and in the ravine (50%) |
| Ch 16 | 24 June 884 | the burning hall → dawn at 04:40 | smoke; then still | orange, then pale gold | fire, smoke |
| Epilogue | per ending (9.3) | one day each | per ending: autumn night, Yule snow, Midsummer evening, Lammas morning | each vignette has its own Volume | none |

### 11.4 How light and weather change play

**Assumptions:** these modify the stealth and combat systems already defined (combat doc 1.12;
act3 3.3); values are starting points for tuning.

| Condition | Effect | Systems |
|---|---|---|
| Day | full sight cones (the combat doc's values) | `StealthDirector` |
| Twilight (dusk, Midsummer nights) | enemy sight range × 0.75 | `StealthDirector` reads `TimeOfDayService.LightLevel` |
| Night (no fire nearby) | enemy sight range × 0.5; torches and fires restore full range within their radius | the same; light sources register with `StealthDirector` |
| Fog / sea fret / mist | sight range × 0.6; sound unchanged | `WeatherService` → `StealthDirector` |
| Rain | hearing radius × 0.7; tracks wash out | `WeatherService` → `StealthDirector`, `TrackSystem` |
| Snow on the ground | footprints persist and can be followed by enemies and by the player: fresh snow fills them after 90 s of falling snow, never on a clear night (act3 3.3) | `TrackSystem` (**NEW** name for act3 3.3's tracks) |
| Ice (black / white / thin) | skating speeds; thin ice cracks (act3 3.1) | `IceSurfaceSystem` |
| Mud | walk and jog × 0.5 on marked areas | NavMesh area `Mud` cost; `PlayerController` |
| Cold (frozen Fens) | Warmth drains outdoors (act3 3.2) | `WarmthSystem` |
| Fire | blocks routes (carving obstacles), smoke cuts sight | `NavMeshObstacle`, VFX |

No weather ever changes a quest's outcome by itself, and no condition makes a critical step
impossible: every stealth step built for night has a checkpoint and a fight fallback (act docs).

### 11.5 Building it in URP

| Piece | How |
|---|---|
| **`TimeOfDayService`** (NEW) | holds the current slot (hubs) or the scripted time (missions, set by the chapter's Timeline or `StoryState`). Exposes `LightLevel` (0–1) for stealth and NPC schedules. Never advances on its own |
| **`WeatherService`** (NEW) | holds the current preset; drives particles (rain, snow, sea spray), wetness, wind on foliage, fog values; exposes `SightMultiplier` and `HearingMultiplier` |
| **Main light** | one Directional Light per scene, rotated and coloured per slot from a `LightingPreset` ScriptableObject (sun angle, colour, intensity, shadow strength). Fires and torches are realtime point lights (Forward+ allows many per tile; keep under ~16 visible) |
| **Volumes** | one global Volume per hub **state** (summer, autumn…) plus one per **slot**; blend by setting `Volume.weight` over the 3 s fade. Overrides used: Tonemapping (ACES), Color Adjustments, White Balance, Bloom (needs HDR on the URP asset), Vignette, Film Grain (flashbacks), Depth of Field (cutscenes only). Change `weight` or an instanced profile at runtime, **never the shared profile asset** |
| **Fog** | URP has no fog Volume override: use `RenderSettings.fog` (linear for interiors, exponential squared outside), set by `WeatherService`; heavier fog in the Fens and at Whitestone uses a few large soft-particle fog cards as well |
| **Sky** | a procedural or gradient skybox material per slot; `RenderSettings.ambientMode = Trilight` (gradient) with sky / equator / ground colours from the preset |
| **Indirect light** | hubs: realtime sun + baked indirect is too costly for 4 slots × 4 states; use **Adaptive Probe Volumes with lighting scenarios** (one per slot) if the installed Unity 6.x supports scenario blending in URP (verify), otherwise light probes + SSAO + gradient ambient. Missions with one fixed time bake their indirect light normally |
| **Particles** | rain, snow, sea spray, embers, smoke: Particle System (works on every URP target); VFX Graph only if the target platforms support compute |
| **Decals** | footprints, wet patches, scorch marks: URP Decal Projector (needs the Decal renderer feature on the URP renderer) |
| **Camera** | `renderPostProcessing` on for the gameplay camera; the UI camera off |
| **Flashbacks and memories** | a "memory" Volume (Color Adjustments saturation −80, Vignette 0.35, Film Grain), blended in over 0.5 s for B4 memories, the A2 flashback and the Prologue montage |

### 11.6 Accessibility

| Option | What it does |
|---|---|
| Weather intensity (0–100%) | scales particle density and screen wetness; does **not** change the gameplay multipliers |
| Reduce flicker | fire and lightning light intensity changes are smoothed (act4 already requires this for the burning hall) |
| Night readability | raises the minimum ambient light at night by up to 30% for players who need it; enemies' outlines brighten when within 10 m |
| Brightness and gamma | the standard calibration screen at first launch |
| Subtitles for weather sounds | "[rain on thatch]", "[ice cracking]" where they matter for play |

---

## 12. Exploration time per hub, checked against the budget

### 12.1 Assumptions

- Critical minutes per place: section 2.6 (from the act documents' beat sheets).
- Side minutes: `playtime-budget.md` 4.4 (459 all / 275 typical, including 24 / 13 of scheduled
  companion content), placed by where each piece is **played** (sections 4.12, 5.11, 6.12, 7.11,
  8.11). SQ1 is split: the ask and the return at the
  steading (2 / 1.5), the search in Jorvik (14 / 10.5); split by its steps in side-content 3.1.
- Free wandering, shopping, services, menus and hub transit are **not** budget content and are not
  inside any E minute (audit pass 2, F7). `PlaytimeTracker` records menu and transit time
  separately; it is reported beside the content minutes and left out of the 600-minute check
  (budget 1.6). This document adds no minutes.

### 12.2 Minutes by hub

| Region | Critical | Side all | Side typical | **Typical player** | **Completionist** | Windows |
|---|---|---|---|---|---|---|
| H1 The Ouse lands | 54.5 | 114 | 66.5 | **121 (2.0 h)** | 168.5 | winter ~39 typical (incl. Jorvik), spring ~38 |
| H2 Jorvik | 32 | 14 | 10.5 | **42.5 (0.7 h)** | 46 | (inside the Act I windows) |
| H3 Cyneburh | 104 | 137 | 83 | **187 (3.1 h)** | 241 | 18 / 32 / 23 / 10 typical |
| H4 The Fens | 50 | 120 | 67 | **117 (2.0 h)** | 170 | frozen 62 / 40; thaw 58 / 27 (incl. the flashback) |
| H5 Northumbria road | 18 | 74 | 48 | **66 (1.1 h)** | 92 | one window, 74 / 48 |
| Haldwick | 103 | 0 | 0 | **103 (1.7 h)** | 103 | — |
| Linear missions | 120.5 | 0 | 0 | **120.5 (2.0 h)** | 120.5 | — |
| **Total** | **482** | **459** | **275** | **757 (12.6 h)** | **941 (15.7 h)** | |

**Check against the budget:** critical 482 = budget 2 (audit pass 2: Ch 6 +1 in Cyneburh, Ch 13 +1
at Whitestone, a linear mission); typical 482 + 275 = **757** = budget 4.4; completionist 482 +
459 = **941** = budget 4.4 (900 for a merciful completionist who cannot open SQ3, SQ15, SQ18 or the
flashback). Side minutes now include A1 +4, B1 +4, C4 +4, D1 +3 and the scheduled companion content
(SQ-R1 and Leofrun's memory in H3, 18 / 11; Sigtrygg's flashback in H4, 6 / 2). By act: Act I 165 +
77 = 242 typical; Act II 126 + 72 + 11 = 209; Act III 86 + 65 + 2 = 153; Act IV and Epilogue 105 +
48 = 153. Sum 757 ✓.

**"10 hours of gameplay":** main story only is **8.0 h**. 10 h needs about **118 side minutes**
(just under half of a typical player's 275). A typical first playthrough is **about 12.6 h**. Hubs
carry **8.9 h** of the typical 12.6 h (258.5 critical + 275 side = 533.5 min; the earlier "4.2 h" was an arithmetic slip for 511.5 min), which is why they must
be dense and must change between visits.

### 12.3 Where the reserve and scheduled companion content lives

Placements follow the budget (8.3; audit pass 2, F13). Three items are now **scheduled** and counted
(side-content 11); the rest stay in reserve for short playtests.

| Item (budget 8.3) | Status | Minutes | Place | Window |
|---|---|---|---|---|
| SQ-R1 The Changed Watch | scheduled | 12 | H3, the minster porch and the west meadow | Cyneburh windows 2–4 (after Ch 7, to the Witan door) |
| Leofrun's memory of the night Haldwick fell | scheduled | 6 | H3, Leofrun's bower in the guest-hall; the memory reuses `L_haldwick_867` | after SQ10 meeting 3, to the Ch 10 feast |
| Sigtrygg's flashback (the night he found you) | scheduled | 6 | H4, the Hartsey hearth; the memory reuses `L_haldwick_867` | thaw window, **forgive path only** (`a3_sigtrygg_forgiven`) |
| The Jorvik holmgang circuit | reserve | 10 | H2, the Thing field (Svein Red-Shield) | Act I spring window |
| Eydis's raid on a Wessex burh, from her side | reserve | 8 | H4, from the deep-fen edge (her side of the fens) | thaw window, before SQ15, if `a2_eydis_freed` |
| A second fen defence wave | reserve | 5 | H4, Sedgeholt | thaw window |
| **Scheduled / reserve** | | **24 / 23** | | |

### 12.4 Density checks the level team must pass

| Check | Target | Tool |
|---|---|---|
| Median jog from a hub's centre to its objectives | ≤ 60 s (budget 1.2) | measured in each hub's travel table: H1 ~41 s; H2 ~34 s (from the bridge foot); H3 ~45 s; H4 n/a (water: by landing stage); H5 n/a (riding: road events) |
| Something findable from any walkable point | ≤ 30 s at a jog (budget 7.3) | debug heat-map (14.6) |
| Longest silent ride or punt | ≤ 60 s in side content; ≤ 90 s on the critical path (budget 7.3) | `PlaytimeTracker` "longest stretch with no content" (budget 7.1) |
| Travel cuts | ≤ 20 s, skippable after 3 s | `TravelService` |

---

## 13. The Unity scene list

### 13.1 Rules

- **Type** is one of: **system**; **hub base** (terrain and permanent buildings of a hub);
  **hub state layer** (additive: dressing, NPC schedules, lighting Volume, weather, NavMesh for
  that state); **mission** (a level loaded for a chapter or quest); **mission layer** (additive
  on a hub or mission base); **satellite** (a hub's side-content level); **streamed cell**;
  **cutscene-only**.
- **Every state layer carries its own `NavMeshSurface`s** (one per agent type: humanoid, horse,
  boat where used) because states change walkable ground (ice, fire, tents). Base scenes carry
  no NavMesh of their own unless no state ever changes the ground.
- Scene file path: `Assets/_Game/Scenes/<Region>/<SceneId>.unity`. Ids follow the bible
  (`L_<id>`); system scenes use `S_`.

### 13.2 The list

| # | Scene id | Type | Region | Approx. size | Used by | Load |
|---|---|---|---|---|---|---|
| 1 | `S_boot` | system | — | — | game start: services, save, settings | single (first scene) |
| 2 | `S_main_menu` | system | — | — | title, load, options | single |
| 3 | `S_ui` | system | — | — | HUD, menus, map, journal, dialogue UI (UI Toolkit); persistent | additive, always |
| 4 | `S_travel` | system | — | a small stage | travel cuts, chapter cards, loading cover | additive |
| 5 | `S_dev_gym_combat` | system (development only) | — | 60 × 60 m | combat tuning | not in build |
| 6 | `S_dev_gym_traversal` | system (development only) | — | 200 × 200 m | ice, punt, horse, NavMesh link tests | not in build |
| 7 | `L_cs_saga_montage` | cutscene-only | — | 10 × 10 m stage | Prologue "seven winters"; act cards; the Epilogue's fate cards | additive |
| 8 | `L_cs_hall_coda_900` | cutscene-only | Haldwick | 20 × 10 m minster | Epilogue (Hall coda, 900) | additive |
| 9 | `L_sigtrygg_steading` | hub base | H1 | 1.2 × 0.6 km (core 250 × 250 m) | Prologue, Ch 1, Ch 3, winter and spring windows | single |
| 10 | `L_sigtrygg_steading_871` | hub state layer | H1 | (dressing) | Prologue (871) | additive |
| 11 | `L_sigtrygg_steading_875` | hub state layer | H1 | (dressing; training yard 30 × 20 m) | Prologue (875) | additive |
| 12 | `L_sigtrygg_steading_yule` | hub state layer (**NEW**) | H1 | (dressing, snow, ice) | Ch 1, winter window | additive |
| 13 | `L_sigtrygg_steading_spring` | hub state layer (**NEW**) | H1 | (dressing, thaw, rain) | Ch 3, spring window | additive |
| 14 | `L_sigtrygg_steading_ch01` | mission layer (**NEW**) | H1 | (feast, Hrolf's men, the holmgang square) | Ch 1 | additive |
| 15 | `L_sigtrygg_steading_ch03` | mission layer (**NEW**) | H1 | (captives, Folkmar's ship, brewhouse) | Ch 3 | additive |
| 16 | `L_sacred_grove` | satellite / mission | H1 | 60 × 50 m + 75 m path | Ch 1, SQ2, A1 | additive (streamed from the path) |
| 17 | `L_hagwood` | satellite | H1 | ~600 × 400 m | SQ4, A4 | single (travel cut) |
| 18 | `L_wealdham` | satellite | H1 | ~250 × 200 m | SQ6, A4 edge | single (travel cut) |
| 19 | `L_haldwick_cliffs` | satellite | H1 | ~500 × 250 m (terrain shared with `L_road_c4`) | SQ5 | single |
| 20 | `L_pictish_fort` | satellite (flashback) | H1 | ~120 × 80 m | A2 | single |
| 21 | `L_jorvik` | hub base | H2 | 500 × 350 m | windows (SQ1), Ch 4, Ch 14 beat 1 | single |
| 22 | `L_jorvik_town_winter` | hub state layer (**NEW**) | H2 | (dressing) | winter window | additive |
| 23 | `L_jorvik_town_spring` | hub state layer (**NEW**) | H2 | (dressing) | spring window | additive |
| 24 | `L_jorvik_thing` | hub state layer (**NEW**) | H2 | (Thing camp 200 × 150 m) | Ch 4 | additive |
| 25 | `L_jorvik_ruins_night` | mission layer (**NEW**) | H2 | 150 × 100 m + bathhouse | Ch 4 night | additive (streamed) |
| 26 | `L_jorvik_thingfield` | hub state layer | H2 | 200 × 150 m (fenced) | Ch 14 beat 1 | additive |
| 27 | `L_cyneburh` | hub base | H3 | 700 × 550 m (burh 400 × 300 m) | Ch 6–10, windows 1–4, Ch 8 start | single |
| 28 | `L_cyneburh_summer` | hub state layer | H3 | (dressing) | Ch 6, window 1 | additive |
| 29 | `L_cyneburh_autumn` | hub state layer | H3 | (dressing; Osric's camp) | Ch 7, Ch 8 start, windows 2–3 | additive |
| 30 | `L_cyneburh_christmas` | hub state layer | H3 | (dressing; the fair) | Ch 9, window 4, Ch 10 feast | additive |
| 31 | `L_cyneburh_burning` | hub state layer | H3 | (fire volumes, blockers) | Ch 10 | additive |
| 32 | `L_ch09_lists` | mission layer | H3 | (the lists in the courtyard) | Ch 9 | additive |
| 33 | `L_ch09_witan` | mission layer | H3 | (the Witan) | Ch 9 | additive |
| 34 | `L_selwood` | satellite | H3 | ~600 × 450 m | SQ11 | single (travel cut) |
| 35 | `L_thornford` | satellite | H3 | ~300 × 250 m | SQ12 | single (travel cut) |
| 36 | `L_brueford` | mission / satellite | H3 | ~300 × 200 m (causeway, farmstead 50 × 40 m, lane, landing) | Ch 8, B3 | single |
| 37 | `L_brueford_raids` | mission layer (**NEW**) | H3 | (Wulfhild's farm; the mill on the Parrett) | B3 | additive |
| 38 | `L_eorlsdun_downs` | satellite (**NEW**) | H3 | ~1.4 × 0.9 km, low detail | SQ8 race | single (6 s cut) |
| 39 | `L_somerset_road` | mission | — | 1.2 km linear | Ch 8 | single |
| 40 | `L_fens` | hub base | H4 | 1.5 × 1.2 km | Ch 11, Ch 12, Ch 13 eve, frozen and thaw windows | single |
| 41 | `L_fens_frozen` | hub state layer | H4 | (ice, snow) | Ch 11, Ch 12, frozen window | additive |
| 42 | `L_fens_thaw` | hub state layer | H4 | (water, mud) | thaw window, Ch 13 eve | additive |
| 43 | `L_swanholm` | mission layer | H4 | 40 × 30 m island + Wide Mere lighting | Ch 12 | additive |
| 44 | `L_holm_island` | satellite (mission layer) | H4 | 180 × 140 m | SQ14 | additive |
| 45 | `L_danish_winter_camp` | satellite | H4 | 400 × 250 m | SQ15 | single (travel cut) |
| 46 | `L_deep_fens` | satellite (mission layer) | H4 | 400 × 300 m | SQ17 | additive |
| 47 | `L_whitestone_hill` | mission | — | ~1 × 0.4 km | Ch 13 | single |
| 48 | `L_northumbria_road` | hub base (persistent) | H5 | 3 × 4 km region | Ch 14, road window, Ch 15 start | single |
| 49–60 | `L_road_a1`, `_b1`, `_c1`, `_a2`, `_b2`, `_c2`, `_a3`, `_b3`, `_c3`, `_a4`, `_b4`, `_c4` | streamed cells (**NEW** ids) | H5 | 1 × 1 km each | as 8.2 | additive (Addressables, by distance) |
| 61 | `L_road_day` | hub state layer (**NEW** id) | H5 | (lighting, host) | Ch 14, window | additive |
| 62 | `L_road_dusk` | hub state layer (**NEW** id) | H5 | (lighting, fires) | window evenings, Ch 14 beat 6 | additive |
| 63 | `L_road_eve` | hub state layer (**NEW** id) | H5 | (the army marching out) | Ch 15 start | additive |
| 64 | `L_haldwick_harbour` | mission layer (shared, W9) | H5 / Haldwick | 160 × 90 m + sea stair | SQ19 C, SQ21 approach, Ch 15 sea route, Epilogue Wolf | additive |
| 65 | `L_haldwick_867` | mission | Haldwick | ~260 × 180 m | Prologue | single |
| 66 | `L_haldwick_884` | mission (base) | Haldwick | 600 × 450 m | Ch 15, Ch 16, Epilogue | single |
| 67 | `L_haldwick_ravine` | mission layer | Haldwick | 60 m path + 140 m beck ravine | Ch 15 postern route | additive |
| 68 | `L_haldwick_sea_cave` | mission layer | Haldwick | the cave and chimney | Ch 15 sea-cave route | additive |
| 69–74 | `L_h884_postern`, `_seacave`, `_sea`, `_siege`, `_parley`, `_frontal` | mission layers (routes) | Haldwick | (route dressing, encounters) | Ch 15 (one per play) | additive |
| 75 | `L_h884_finale` | mission layer | Haldwick | the burning hall and solar | Ch 16 | additive |
| 76 | `L_haldwick_884_night` | state layer | Haldwick | (lighting, fires) | Ch 15 | additive |
| 77 | `L_haldwick_884_burning` | state layer | Haldwick | (fire, smoke) | Ch 16 | additive |
| 78 | `L_haldwick_884_dawn` | state layer | Haldwick | (dawn) | Ch 16 end | additive |
| 79–84 | `L_epi_lord`, `_hall`, `_jarl`, `_kinslayer`, `_red`, `_wolf` | mission layers (vignettes) | Haldwick | ~120 × 80 m of play each | Epilogue (one per play) | additive on `L_haldwick_884` |
| 85 | `L_first_raid_farmstead` | mission | — | 90 × 70 m | Prologue (875) | single |
| 86 | `L_sea_wolf_voyage` | mission | — | a 24 m ship on a sea plane | Ch 2 | single |
| 87 | `L_st_cuthreds` | mission | — | ~300 × 200 m | Ch 2 | single |
| 88 | `L_ashby_road` | mission | — | 400 m road, village 90 × 80 m, hazel wood 120 × 80 m, camp slope 150 × 100 m | Ch 5 | single |
| 89 | `L_ashby_ford` | mission | — | ford 150 × 40 m below a 60 m ridge | Ch 5 | single |

**Totals:** 89 scenes: 6 system (2 development-only), 2 cutscene-only, 5 hub bases, 17 hub state
layers, 12 streamed cells, 47 missions, mission layers, satellites and Haldwick's 3 state layers. **87 ship
in the build.**

### 13.3 Load sets (what is open at once)

| Moment | Loaded |
|---|---|
| Any time | `S_ui` (+ `S_travel` during a cut) |
| Prologue, 867 | `L_haldwick_867` |
| Prologue, 871 / 875 | `L_sigtrygg_steading` + `_871` / `_875` |
| Ch 1 | `L_sigtrygg_steading` + `_yule` + `_ch01` (+ `L_sacred_grove` on the path) |
| Winter window | `L_sigtrygg_steading` + `_yule` (+ the grove) · or `L_jorvik` + `_town_winter` · or one satellite |
| Ch 3 / spring window | `L_sigtrygg_steading` + `_spring` (+ `_ch03` in Ch 3) · or `L_jorvik` + `_town_spring` · or one satellite |
| Ch 4 | `L_jorvik` + `L_jorvik_thing` (+ `L_jorvik_ruins_night` at night) |
| Act II | `L_cyneburh` + one state (+ `L_ch09_*` in Ch 9) · or one satellite · or `L_somerset_road` / `L_brueford` |
| Act III | `L_fens` + `_frozen` or `_thaw` (+ `L_swanholm` / `L_holm_island` / `L_deep_fens`) · or `L_danish_winter_camp` · or `L_whitestone_hill` |
| Ch 14 beat 1 | `L_jorvik` + `L_jorvik_thingfield` |
| Act IV road | `L_northumbria_road` + up to 9 cells + one time state (+ `L_haldwick_harbour` near the village) |
| Ch 15 | `L_haldwick_884` + `_night` + one route layer (+ `L_haldwick_ravine` / `_sea_cave` / `_harbour` as the route needs) |
| Ch 16 | `L_haldwick_884` + `_burning` + `L_h884_finale` → `_dawn` |
| Epilogue | `L_haldwick_884` + one `L_epi_*` (+ `L_haldwick_harbour` for Wolf; `L_cs_hall_coda_900` for Hall) |

---

## 14. Build notes for Unity

### 14.1 Data

| Asset (ScriptableObject) | Holds |
|---|---|
| `HubDefinition` | region id, base scene, state layers by `StoryState` condition, arrival points, bed, board, exits, services, slot list, weather presets per state, the hub map texture |
| `HubStateDef` | the state layer scene, the Volume profile, NPC schedules, which exits are open (parole, gates), which content is offered |
| `ServiceDef` / `ShopDef` | service type, NPC id, hours by slot, stock lists by faction-tier condition, price modifiers (3.4) |
| `ScheduleDef` | an NPC's position and activity per slot per hub state |
| `ExitDef` | destination scene(s), travel cut clip, unlock condition (flag), riding map entry |
| `LightingPreset`, `WeatherPreset` | 11.5 |

### 14.2 Systems this document adds (NEW)

`AmbientDirector` (schedules, barks, overheard scenes, reactive moments), `TimeOfDayService`,
`WeatherService`, `TravelService` (riding maps, landing stages, waypoints, travel cuts),
`HubBoard` (the board UI and data), `StashService`, `RestPoint`, `ExitPoint`, `HubBoundary`,
`HubMapView`, `TrackSystem` (the name for act3 3.3's tracks). All other systems are the act
documents'.

### 14.3 Navigation (AI Navigation 2.x)

- One `NavMeshSurface` per agent type per **state layer**; agent types: Humanoid, Horse (the
  rider's mount and NPC riders), Boat (punts in the thaw; Gull Reach traffic).
- Areas: `Walkable`, `Ice` (cost 1, skating), `ThinIce` (cost 5, enemies avoid), `Reeds`
  (cost 2, hides), `Mud` (cost 3), `Water` (boats only).
- `NavMeshLink` (not the deprecated OffMeshLink) for ladders, stairs on walls, the sea stair,
  jetties, the bathhouse hypocaust, the minster drain, punt landings.
- `NavMeshObstacle` with carving for fire volumes, carts, fallen beams, tents that appear by
  state; `NavMeshModifierVolume` for state-specific areas (the frozen river is `Ice` only in the
  Yule layer).

### 14.4 Streaming and memory

- Hub bases plus one state layer must fit the target memory budget with 40–120 crowd agents:
  GPU instancing (or the GPU Resident Drawer where supported) for crowd meshes; LOD groups on
  every building; HLOD for the far road cells and for Haldwick seen from the road.
- The road's 12 cells are Addressable scenes loaded by distance (8.2). Every other scene loads
  behind a travel cut or a chapter card (2.3).

### 14.5 Unity 7 readiness

Use only current APIs: Input System (not the legacy Input Manager), Cinemachine 3
(`CinemachineCamera`), UI Toolkit for menus and the map, AI Navigation package components (no
legacy NavMesh baking window, no OffMeshLink), URP Volumes (no post-processing stack v2),
Addressables for streamed scenes. Keep all world data in ScriptableObjects and scene layers so a
future engine upgrade re-imports content rather than re-authoring it.

### 14.6 Level-design tools

| Tool | Purpose |
|---|---|
| **Density heat-map** (editor) | samples the walkable NavMesh on a 5 m grid; colours each sample by jog time to the nearest `Discoverable`/`DialogueTrigger`/`ServiceNPC`/work loop; red over 30 s (3.7) |
| **Travel matrix** (editor) | computes NavMesh path lengths between all hub points of interest and writes the travel tables in this document as CSV (checks the ×1.2 route factor) |
| **Silence meter** (runtime, telemetry) | `PlaytimeTracker`'s longest stretch with no content (budget 7.1), tagged with the region id |
| **State preview** (editor) | loads a hub base with any state layer and slot so artists can check every combination |

---

## 15. New ids: characters and places

### 15.1 New characters (all minor service NPCs)

Names follow the bible's rules (Saxon: two Old English elements; Norse: a name and an epithet)
and avoid the banned list.

| id | Name | Role | Where | Faction | Look (placeholder) |
|---|---|---|---|---|---|
| `ozur_smith` | Ozur Soot-Hand | the steading's smith; marches with the Kin men in Act IV (Kin ≥ 10) | H1 smithy; H5 Kin fires | Kin | broad, bald, burn-scarred forearms, leather apron |
| `gunnvor_herbwife` | Gunnvor Herb-Wife | the steading's healer | H1 kitchen and weaving house | Kin | grey braids, a belt of pouches |
| `ingunn_keys` | Ingunn Key-Bearer | steward of the steading's stores | H1 storehouse | Kin | keys at her belt; sharp; counts everything |
| `vigfus_armring` | Vigfus Arm-Ring | Jorvik arms-trader; follows the host in Act IV | H2 strand; Act IV muster and camp | Army | silver arm-rings to the elbow; a merchant's smile |
| `eadnoth_smith` | Eadnoth the King's Smith | Cyneburh's smith; act2's unnamed Ch 9 smith (the brass boar ring) | H3 smithy | Crown | tall, soot-black, a scalded cheek |
| `leofgifu_chandler` | Leofgifu the Chandler | Cyneburh merchant (candles, food, goods) | H3 Market Street | Folk | plump, quick, flour on her sleeves |
| `aelfwaru_stowmere` | Aelfwaru of Stowmere | market-wife of Stowmere's English half | H4 Stowmere | Folk | eel-skin cloak, a trader's scales |

### 15.2 Existing characters given a hub role

| id | Role added here | Fits the bible because |
|---|---|---|
| `thordis_volva` | Jorvik healer and seeress in the Act I windows (bible: "healer, skill respec") | already her role |
| `hauk_barley_beard` | strand bread-seller (Act I windows); the host's sutler running the quartermaster's cart (Act IV) | "Danish farmer and baker" |
| `dudda_tinker` | spring-window trader at the steading gate | "travelling" tinker carrying Cenwulf's message |
| `tidwine_groom` | Cyneburh's riding map at the stables | the royal groom (act2) |
| `wigbert_frisian` | book-trader in Jorvik and Stowmere | "trader selling looted books" |
| `asgeir` | H1 trainer; Act IV trainer and blót at the Kin fire | Sigtrygg's old hirdman |
| `saebald` | H3 trainer (drills) | Beornoth's man |
| `beornoth` | H4 trainer; H5 royal armoury wagon (Crown Honoured) | the thegn |

### 15.3 New place ids

| id | What | Region |
|---|---|---|
| `steading_ford` | the ford ~600 m below the steading with the district Thing-mound on its east bank (W7) | H1 |
| `eorlsdun_downs` | the chalk downs east of Cyneburh, the SQ8 race course; `eorlsdun` (act2) is the beacon hill on them | H3 |

---

## 16. Open questions

| # | Question | Default if not answered |
|---|---|---|
| Q1 | SQ3's Thing-mound: is "below Jorvik" (side-content) satisfied by the mound by the ford on the river road to Jorvik (W7), or does the quest owner want the Jorvik law-stone itself? | the ford (keeps SQ3 in H1, matches the bible's "near the steading") |
| Q2 | Parole: does the act2 owner accept lifting it at the end of Ch 7 (W8), or should SQ11 open after Ch 8 instead? | end of Ch 7 |
| Q3 | Economy: are the prices and silver income in 3.4 right? They need a pass with loot tables and quest rewards | 3.4 as written |
| Q4 | The **blessing** service (+10 max health until the end of the next chapter, once per window, from a priest or godi) is new. Does the combat owner want it, a different buff, or no buff (rites and respec only)? | keep it, flagged as a proposal |
| Q5 | Do the installed Unity 6.x and URP support **APV lighting-scenario blending** for the hub slots? | if not: light probes + SSAO + gradient ambient per slot (11.5) |
| Q6 | Jorvik holds only 14 side minutes. Build the reserve holmgang circuit (10 min, 12.3) now so H2 feels like a hub in the Act I windows? | not built (reserve) |
| Q7 | The Fens have no godi and no pagan blessing (deliberate). Acceptable for players who refused baptism? | yes; the Act III theme is exile from the Kin |
| Q8 | Does the steading sit **upstream** of Jorvik (the river boat goes downstream to the town)? The ring map and travel-cut shots assume so | upstream |
| Q9 | `horse_sacrificed`: is Asgeir's old mare for the spring ring rides acceptable, or should the player use the riding map's travel cuts on foot? | Asgeir's mare |
| Q10 | The SQ8 race goes round Eorlsdun's southern shoulder (~1 km out) while the beacon summit stays 3 km off. Accept, or move the beacon closer? | accept |
| Q11 | Should Haldwick village (H5) have any service (Wulfgar is the only smith on the headland) after SQ19 part C, e.g. repairs at Wulfgar's forge on the last day? | no service (the village is enemy-held) |
| Q12 | The Act IV camp leech (W15) is a generic NPC. Name him, or leave generic? | generic |

---

## 17. New flags

All new flags follow the bible's prefixes (Act I `hub_`; Act II `a2_`; Act III `a3_`; Act IV
`a4_`). None replaces an existing flag. Activity, quest and story flags used in this document
are the bible's and the act documents'.

| Flag | Type | Set where | Read where |
|---|---|---|---|
| `hub_jorvik_visited` | bool | first arrival at Jorvik's bridge foot in an Act I window (5.6) | Ch 4 beat 1 (Eydis's arrival line); Thordis's greeting |
| `hub_thordis_met` | bool | first talk with Thordis in an Act I window (5.4) | H1 spring (Gunnvor's line and the rune-bone gift, 4.6); Ch 14 beat 1 (Thordis's muster line) |
| `hub_ride_jorvik` | bool | first time SQ1 sends the player to Jorvik (the river boat is offered) | H1 jetty exit; riding map |
| `hub_ride_hagwood` | bool | first time SQ4 or A4 sends the player to Hagwood (or he reaches the trail-marker) | H1 riding map |
| `hub_ride_wealdham` | bool | SQ6 accepted (or the road head reached) | H1 riding map |
| `hub_ride_ford` | bool | SQ3 accepted (or the ford reached) | H1 riding map |
| `a2_parole_lifted` | bool | end of Ch 7 (`cs_ch07_lookback`; Eadric grants "the freedom of the gates", W8) | Cyneburh gates (Ceolberht), the stables' riding map, SQ8/SQ10/SQ11 starts |
| `a2_ride_selwood` | bool | SQ11 accepted | H3 riding map |
| `a2_ride_thornford` | bool | SQ12 accepted | H3 riding map |
| `a2_ride_brueford` | bool | B3 first offered by the farmer at the East Gate | H3 riding map |
| `a2_ride_downs` | bool | SQ8 accepted | East Gate exit; H3 riding map |
| `a3_landing_sedgeholt` | bool | first landing at Sedgeholt's stage (Ch 11 beat 3 sets it on the critical path) | H4 fast travel |
| `a3_landing_stowmere` | bool | first landing at Stowmere's stage | H4 fast travel |
| `a3_landing_crossings` | bool | SQ13 done and the player lands at the Crossings (act3: "only after SQ13") | H4 fast travel |
| `a4_waypoint_tees` | bool | Ch 14 beat 3 (the Tees crossing taken) | H5 fast travel |
| `a4_waypoint_burnt_mill` | bool | Ch 14 leg B (Burnt Mill ford reached) | H5 fast travel |
| `a4_waypoint_camp` | bool | Ch 14 beat 4 (the camp pitched) | H5 fast travel |
| `a4_waypoint_ferry` | bool | Wear-mouth ferry reached **and** `sq_oaths_beorhtel` | H5 fast travel |
| `a4_waypoint_wulfstan` | bool | Wulfstan's hut reached | H5 fast travel |
| `a4_waypoint_frisawic` | bool | Frisa-wic reached | H5 fast travel |
| `hub_blessing_winter`, `hub_blessing_spring`, `a2_blessing_w1` … `a2_blessing_w4`, `a3_blessing_frozen`, `a3_blessing_thaw`, `a4_blessing_road` | bool | a blessing taken in that window (3.2; Q4) | the priest or godi (once per window); the +10 max health buff's end at the next chapter |

Hartsey's landing stage is known from the start and needs no flag. The fast-travel flags do
**not** use `a4_muster_*`, which belongs to `MusterService` (act4).
