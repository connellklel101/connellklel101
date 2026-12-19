# Side Content: the 21 Side Quests, the Activities and the Companion Arcs

This document designs every side quest and every optional activity in the game, act by act. It
gives each one the same structure: a header table, a short summary, a steps table with minutes, a
choices table and the rewards. It does **not** design main-story chapters; those are in
`act1-missions.md`, `act2-missions.md`, `act3-missions.md` and `act4-missions-and-endings.md`.

Binding sources, in this order: `story-bible.md` (names, ids, flags, canon), `playtime-budget.md`
(minutes), then the act documents. Where this document differs from a source, the change is listed
in section 16 with its reason.

## The answer in one table

| Item | All (completionist) | Typical | Source of the number |
|---|---|---|---|
| 21 side quests (SQ1–SQ21) | **306 min** | **197 min** | budget 4.2; every quest's steps table below adds up to its budget minutes |
| 16 optional activities (A1–A5, B1–B4, C1–C4, D1–D3) | **129 min** | **65 min** | budget 4.3 (audit pass 2: A1 +4, B1 +4, C4 +4, D1 +3, each with new designed talks) |
| Scheduled companion content (section 11: SQ-R1, Leofrun's memory, Sigtrygg's flashback) | **24 min** | **13 min** | budget 4.4 (moved from the reserve list in audit pass 2) |
| **Side content in the budget** | **459 min (7.65 h)** | **275 min (4.6 h)** | budget 4.4 |
| Critical path (other documents) | 482 min | 482 min | budget 2 |
| **Whole game** | **941 min (15.7 h)**; a merciful completionist who cannot open SQ3, SQ15, SQ18 or the flashback plays **900** (15.0 h) | **about 757 min (12.6 h)** | 482 + side; target "at least 660 typical" is met with about 97 min to spare |

The 10-hour target is met without new side quests: the 21 quests, 16 activities and the three
scheduled companion pieces give about 757 typical minutes. Typical figures are rounded per row
(budget 4.1); summed without rounding they land within ±2 minutes of the figures shown.

---

## Contents

0. [How to read this document](#0-how-to-read-this-document)
1. [Shared rules for all side content](#1-shared-rules-for-all-side-content)
2. [Side content by act](#2-side-content-by-act)
3. [Act I side quests (SQ1–SQ6)](#3-act-i-side-quests-sq1sq6)
4. [Act I activities (A1–A5)](#4-act-i-activities-a1a5)
5. [Act II side quests (SQ7–SQ12)](#5-act-ii-side-quests-sq7sq12)
6. [Act II activities (B1–B4)](#6-act-ii-activities-b1b4)
7. [Act III side quests (SQ13–SQ18)](#7-act-iii-side-quests-sq13sq18)
8. [Act III activities (C1–C4)](#8-act-iii-activities-c1c4)
9. [Act IV side quests (SQ19–SQ21)](#9-act-iv-side-quests-sq19sq21)
10. [Act IV activities (D1–D3)](#10-act-iv-activities-d1d3)
11. [Scheduled companion content (audit pass 2; counted)](#11-scheduled-companion-content-audit-pass-2-counted)
12. [Companion arcs and conversations](#12-companion-arcs-and-conversations)
13. [How side content feeds later content](#13-how-side-content-feeds-later-content)
14. [Minute check](#14-minute-check)
15. [Build notes for Unity](#15-build-notes-for-unity)
16. [Canon changes made in this document](#16-canon-changes-made-in-this-document)
17. [Open questions](#17-open-questions)
18. [New flags](#18-new-flags)

---

## 0. How to read this document

### 0.1 Minutes and their assumptions

Every number below comes from `playtime-budget.md` section 1. The same rates are used in every act
document.

| What | Rate used | Budget section |
|---|---|---|
| Player | first playthrough, Warrior (Normal), watches cutscenes, explores modestly | 1.1 |
| Voiced dialogue | 150 words a minute plus 10% for acting and pauses: **one D minute ≈ 128 spoken words** | 1.3 |
| Cutscenes | **one K minute ≈ 90 spoken words**, or 60 s of staged action | 1.3 |
| Reading (letters, ledgers, tablets) | 200 words a minute | 1.3 |
| Choices | ordinary 10 s, key 30 s, major 60 s, timed 6–8 s | 1.3 |
| Movement | walk 1.5 m/s, jog 3.5, sprint 6, canter 9, gallop 13, punt 2.5, skates 5 m/s | 1.2 |
| Skirmish (first attempt) | 1.2–1.6 min (large: 3.2) | 1.4 |
| Duel | 1.2–1.5 min; holmgang 2.7 | 1.4 |
| Boss | 2 phases 5 min, 3 phases 7 min | 1.4 |
| Small shield-wall | 2.5 min | 1.4 |
| Stealth | short 1–2.5 min, medium 3.3–5, long 10–13 | 1.4 |
| Hunt | 2–4 min | 1.4 |
| Retries on Normal | skirmish ×1.25; duel and boss ×1.4; stealth ×1.2; wall ×1.2 | 1.5 |
| Typical minutes | completionist minutes × take-up, rounded | 4.1 |
| Padding | no more than 60 s of empty travel in side content; no backtracking, grind or collect-N | 7.3 |
| Travel cuts and fast travel | **count 0**; only the walked or punted last stretch (normally ≤ 300 m, with a story beat on it) is counted in E (audit pass 2, F3) | world-and-hubs 7.5, 7.9 |
| Menus | not counted in any step (reported separately by `PlaytimeTracker`; budget 1.6) | 1.6 |
| Branches | every route through a quest is within ±15% of its budget minutes | 7.3 (branch rule) |

When a step says "C 2 (1.6 × 1.25)", the first number is the first-attempt length of the
encounter and the second is the retry factor. When a step says "D 1 (~130 words)", the words are
the voiced line budget for that step.

### 0.2 Type codes

**E** explore, travel and menus; **C** combat; **S** stealth; **W** shield-wall; **D** dialogue and
choices; **K** cutscenes; **I** puzzles and investigation.

### 0.3 Notation

- `snake_case` ids are from `story-bible.md` (characters 1.4–1.7, places 3, flags 6, items 6.8).
- `Kin +10` means the faction value goes up by 10. Faction keys are `kin`, `army`, `crown`,
  `church`, `folk`. Size guide: small ±2–5, medium ±10–15, large ±20–30 (bible 4.1).
- `oath +1` is an Oath-Token (bible 4.4). `Name +1` leans Aldric, `Name −1` leans Ulfr (bible 4.5).
- `bond.eydis`, `bond.leofrun`, `bond.sigtrygg` (0–5), `trust.wynstan` (0–5), `trust.cenwulf`
  (0–3) and `memories` (0–12) are the bible's counters (4.6).
- Every quest sets `sq_<quest>_done` when it ends (bible 6, rule 2). That flag is not repeated in
  every choices table.
- **NEW** marks content or flags that no source document has.

### 0.4 The quest template

Every quest uses these five parts, in this order.

1. **Header table:** code and id, budget minutes and type mix, act and window (when it opens and
   closes), giver, unlock condition, places, people, take-up and typical minutes, and **two
   bloods** (how the quest turns on the game's theme: a man with a Saxon birth and a Danish
   upbringing).
2. **Summary:** what happens, in a few sentences.
3. **Steps table:** every step with its place, type, minutes and the assumption behind them. The
   table always adds up to the budget minutes.
4. **Choices table:** every choice, its size (ordinary, key, major, timed), the options, their
   effects and where later content reads them.
5. **Rewards and follow-ups:** XP, silver, items, skill points, trinkets and what changes later.

---

## 1. Shared rules for all side content

### 1.1 How a quest is offered, opened and closed

| Rule | Detail |
|---|---|
| **Offer** | A quest is offered by a person, never by a notice board. The giver has a short bark when the player passes (20–40 words) and a full ask when spoken to. |
| **Signposting** | Each hub has one board that lists what is open and what the next chapter will close: Act I the **war-arrow board** in the longhall, Act II the **window card** (act2 9.2), Act III the **war-board** in the Hartsey tent, Act IV the **map table** in the council tent. Signposting raises take-up (budget 7.4). |
| **Journal** | `JournalService` shows the quest's current step in one sentence and marks its place on the map. It never shows a choice's faction effect before it is made (spoiler rule, bible 8.3). |
| **Windows** | Each quest has a window: the hubs in which it can be started and finished. Section 2.2 lists them. |
| **Closing** | A quest open when its window ends **closes with the outcome it has at that moment** (for example SQ9 unfinished counts as `sq_hostages_ignored`). A card warns the player one step before the point of no return. Nothing closes silently. |
| **Fail forward** | No side quest has a game-over. Death in combat or a failed stealth check restarts the checkpoint (2 per quest at most). A failed skill test changes the route, not the end of the quest (SQ2 "caught", SQ5 "the riders"). |
| **Repeats** | A finished quest never repeats. Activities have a fixed number of authored instances; anything after the last instance is free play and does not count toward the budget (budget 4.3). |
| **Branch length** | Every route through a quest is within ±15% of its budget minutes (checked in each steps table). A refusal at the giver is not a route: it ends the offer and costs 0 minutes. |

### 1.2 How rewards are sized

| Reward | Rule | Why |
|---|---|---|
| **XP** | **2 × the quest's completionist minutes, rounded to 5**, the same on every route of a quest. Activity instances: 2 × their minutes. | The combat document (Part 3.1) gives XP from quests but no table. One scale for the whole game keeps tuning simple. Same XP on every route means the game does not pay the player for one moral choice over another; the choice is paid in factions, people and items. (Section 16, SC-1.) |
| **Silver** | Act I prices from the prototype (2–40); Act II 25 (Ch 9 bribe); Act III 90 (SQ18) and 120 (SQ16 take-over); Act IV 100 (food) and 120 (SQ20 outbid). | rebased in audit pass 2 to ~50 silver at the end of Act I and ~150 per act (world-and-hubs 3.4, audit F10) |
| **Faction changes** | storyline.md's numbers, unchanged. Small extra changes (±2–5) for in-quest choices are new and marked. | canon |
| **Bonus skill points** | Four of the combat document's "about 8 bonus points" come from side content: SQ4 (done), SQ8 (won), SQ14 (done) and SQ19 (all three retainers found). | combat doc 3.1; act2 A2-18 gives one more (Ch 6 yard test) |
| **Trinkets** | Only the bible's trinkets (6.8): `raven_feather` (SQ2), `freyja_boar_charm` (SQ4 or later), `saint_finger_bone` (SQ7), `wooden_cross` (SQ14 if trust ≥ 4), `heron_gospel_leaf` (SQ18). Their strength follows the baptism choice (combat doc 3.6). | canon |
| **Unique items** | `brothers_axe` (SQ3), `boar_tusk` (SQ4), `hoard_arm_ring` (SQ6), `mother_brooch` (SQ10), Lord's mail (SQ19 B), `haldwick_sword` (SQ19 C). | bible 6.8; act4 A4-20 |

### 1.3 The "two bloods" rule

Every side quest must put the player's two identities in play at least once. Each header table
names how. The tools are the same throughout:

| Tool | What it does | Where |
|---|---|---|
| **Two Tongues** | the player translates between Norse and English and can translate truly, kindly or hard (the bargain-translation mini-game, `MiniGameHost`). What he chooses to say is a choice. | SQ1, SQ6, SQ9, SQ12, SQ16, SQ17, B3 |
| **The Name** | someone asks the player what he is or what to call him; the answer moves the Name meter. | SQ1, SQ2, SQ4, SQ5, SQ19, D3 |
| **Passing** | the player passes as Ulfr among Danes or as Aldric among Saxons (bluff checks, social stealth). | SQ5, SQ14, SQ15, SQ19 C, SQ20 |
| **Two laws** | Danish and Saxon law are both shown pricing the same deed (wergild, boundaries, sanctuary, oaths). | SQ3, SQ6, SQ7, SQ12, SQ19 |
| **Two faiths** | charms and relics; the blot and the Mass; the volva and the abbess. | SQ2, SQ7, SQ11, SQ14, SQ18 |

### 1.4 Telemetry

`PlaytimeTracker` logs, for every quest and activity instance: start, each step's start and end,
the type code of each step, the route taken, deaths and retries per checkpoint, and the end. Ids are
`side.<quest_id>.<step_no>` (for example `side.sq_boar.07`). This lets playtests compare each
step's measured minutes with the steps tables below (budget 7.1).

---

## 2. Side content by act

### 2.1 Minutes per act

Per-act minutes are exactly budget 4.4 (the budget folds the scheduled companion row into Acts II and
III; here it is a separate row). "Type mix" is the all-content mix for the act.

| Act | Hubs and regions | Side quests | Quests (all / typical) | Activities | Activities (all / typical) | **Side total (all / typical)** | Type mix (all) |
|---|---|---|---|---|---|---|---|
| I | winter hub, spring hub (`sigtrygg_steading`); `sacred_grove`, `hagwood`, `wealdham`, `jorvik`, `haldwick_cliffs` | SQ1–SQ6 | 88 / 56 | A1–A5 | 40 / 21 | **128 / 77** | E 17.5, C 22, S 10, W 3, D 47.5, K 12, I 16 |
| II | `cyneburh` hub; `selwood_forest`, `thornford`, `brueford` | SQ7–SQ12 | 87 / 57 | B1–B4 | 32 / 15 | **119 / 72** | E 22, C 14, S 3, D 53, K 8, I 19 |
| III | `fens` hub (`hartsey_camp`); `fen_crossings`, `holm_island`, `stowmere_market`, `deep_fens`, `danish_winter_camp` | SQ13–SQ18 | 80 / 48 | C1–C4 | 34 / 17 | **114 / 65** | E 22, C 22, S 12, D 38, K 6, I 14 |
| IV | `northumbria_road` hub (`haldwick_siege_camp`); `twin_oaks_farm`, `wearmouth_ferry`, `haldwick_village`, `frisa_wic`, `haldwick_cliffs` | SQ19–SQ21 | 51 / 36 | D1–D3 | 23 / 12 | **74 / 48** | E 16, C 17, S 2, D 29, K 6, I 4 |
| **Total** | | **21** | **306 / 197** | **16** | **129 / 65** | **435 / 262** | **E 77.5, C 75, S 27, W 3, D 167.5, K 32, I 53** |
| Scheduled companion content (section 11) | Act II (SQ-R1, Leofrun's memory), Act III (flashback) | | | 3 | 24 / 13 | **24 / 13** | E 4, C 2, S 4, D 9, K 3, I 2 |

How the per-act typical figures arise: each quest's typical minutes are its completionist minutes
× its budget take-up (4.2), and each activity's are the same (4.3). The take-up for every quest is
repeated in its header table below.

### 2.2 Windows: when each piece of side content can be played

| Act | Window (hub) | Story time | Open in this window | Closed by |
|---|---|---|---|---|
| I | **Winter hub** (after Ch 1) | Yule 882 | SQ1, SQ2, SQ3 (if `bjarki_dead`), SQ4; A1 (winter talks), A2, A3, A4, A5 | Ch 2 (sailing): SQ2 and A5 close (they are Yule-bound); A2 closes |
| I | **Spring hub** (after Ch 3) | spring 883 | SQ1, SQ3, SQ4 if not done; SQ5 (needs `met_cenwulf`); SQ6; A1 (spring talks), A3, A4 | Ch 4 → Ch 5: all Act I side content closes after Ch 5 ("Lost to the war"); in practice the last chance is the spring hub |
| II | After Ch 6 | early Sep 883 | SQ7, SQ9, B1, B4 | — |
| II | After Ch 7 | Sep–Oct 883 | + SQ8, SQ10, SQ11, B2; SQ-R1 (if Cenwulf is at court); Leofrun's memory (after SQ10 meeting 3) | — |
| II | After Ch 8 | Oct–Dec 883 | + SQ12, B3 | — |
| II | Ch 9, days 1–2 | 26–27 Dec 883 | everything still open | the Witan door (Ch 9 beat 5) closes all but SQ10; SQ10's last meeting can be played at the Ch 10 feast |
| III | Frozen hub (after Ch 11) | Jan–Feb 884 | SQ13, SQ14 (deadline: Ch 12), SQ16; C1, C2 #1, C3 #1, C4 #1–2 and #7 | Ch 12 (the thaw) closes C2 #1 and C3 #1; SQ14 fails if unfinished |
| III | Thaw hub (after Ch 12) | Mar–Apr 884 | SQ13, SQ16 if not done; SQ15 (Kin ≥ 10), SQ17, SQ18 (if `monastery_burned`); C1, C2 #2–3, C3 #2, C4 #3–6 and #8–10; Sigtrygg's flashback (if `a3_sigtrygg_forgiven`) | Ch 13 (the march) closes everything |
| IV | Road hub (Ch 14, after the Tees, then the camp) | late May – 22 Jun 884 | SQ19, SQ20, SQ21 (from the camp's second night); D1, D2, D3 | the war council's map table (Ch 14 beat 5) closes everything except D1 talks already started; its warning lists unfinished content (act4 5.4) |

---
## 3. Act I side quests (SQ1–SQ6)

All six are already written as text scenes in the prototype (`game/js/content/sidequests_act1.js`).
The prototype's scene ids are kept as `DialogueRunner` script ids; the steps tables below add the
3D gameplay each quest needs (budget 4.2, last column) and fix the minutes. Prices are the
prototype's: `THRALL_PRICE` 15, `CHILD_PRICE` 8, `ORM_PAYS` 10, `WERGILD` 30, `HALF_WERGILD` 15,
`HOARD_SILVER` 40.

### 3.1 SQ1 The Thrall's Bargain (`sq_thrall`) — 16 min (E 3, C 3, S 2, D 5, K 1, I 2)

| Item | Value |
|---|---|
| Window | winter hub and spring hub (closes after Ch 5) |
| Giver | **Gytha** (`gytha`) at the thrall corner of the longhall (winter: by the byre door; spring: by the well) |
| Unlock | after Ch 1. If `ch1_defended_gytha` or `ch1_spoke_english_gytha`, she asks at once; otherwise she only watches you until you speak to her (prototype `hub_winter` options) |
| Places | `sigtrygg_steading`; `jorvik`: the bridge by the slave pens, the well, the alehouse by the water-gate, Orm's tannery shed, the quay |
| People | Gytha; her children **Saewine** (`saewine`, 12) and **Wilgyth** (`wilgyth`, 8; bible canon change C5); **Orm Ale-Belly** (`orm_ale_belly`); the slave-dealer's boy (`slave_dealers_boy`); two of **Folkmar the Frisian**'s (`folkmar_frisian`) men; Sigtrygg (aftermath) |
| Take-up | 75% → typical 12 min |
| Two bloods | Ulfr steals (or buys) a Saxon family from his Danish father. Gytha speaks only English, Orm only Norse: Ulfr carries every word between them. At the end Saewine asks him the question the game keeps asking: "What are you?" |

**Summary.** Gytha, a fisher-widow from Osric's coast handed to the Danes in his tribute, begs Ulfr
to find her children, bought at Jorvik by Orm Ale-Belly for the Frisian trade. Ulfr follows three
leads through night-time Jorvik, finds the children in a tannery shed by the water-gate, and must
decide: free Gytha, buy her freedom, or sell her to Orm so the family stays together in slavery.
Orm has also promised the same goods to Folkmar the Frisian, and Folkmar's men come to collect.
Orm survives every route (he is needed for the Ch 3 debt task, act1 change 5).

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | The plea (`sq_thrall_start`, `plea`): her story; Osric's tribute in people | longhall | D 1.5 | 1.5 | ~190 words incl. 2 ordinary choices (ask about the lord: `sq_thrall_heard_osric`) |
| 2 | Ride to Jorvik with a travel cut; walk the night river market to the bridge | steading → `jorvik` | E 1 | 1 | travel cut (0, F9) + ~90 m at a walk with market barks (60 s) |
| 3 | Three leads: the slave-dealer's boy at the bridge (2 silver: `sq_thrall_knows_dice`), the thralls at the well in English (`sq_thrall_knows_sick`), the tally-board at the slave pens (Orm's mark beside two names) | Jorvik bridge, well, pens | I 2, E 0.5 | 2.5 | 3 clue objects × 40 s; ~120 m between them at a jog |
| 4 | Orm in the alehouse by the water-gate (`orm_first`); his Bjarki line | alehouse | D 1 | 1 | ~130 words |
| 5 | Slip past Orm's two drinking-friends into the tannery shed; see the children (`sq_thrall_told_children` if you asked first) | tannery yard | S 2 | 2 | short stealth 1.7 × 1.2; lime pits and hides as cover; if seen, Orm's friends throw you out (no fight) and you go in by the roof |
| 6 | Back to the steading (travel cut, counts 0); the choice at Gytha's feet (`choice`) | steading | E 0.5, D 0.5 | 1 | E: the walk from the steading gate to Gytha's loom (~45 m at a walk, 30 s); D: key choice 30 s with thoughts on screen |
| 7 | The route scene: cut the collar at night (`free`), Sigtrygg's scales (`buy`) or Orm's offer (`sell`) | steading | D 0.5 | 0.5 | ~60 words |
| 8 | Ride back; Orm's price for the children (`orm_children`): pay 8, dice with the loaded dice exposed, or threaten | Jorvik alehouse | E 0.5, D 0.5 | 1 | ordinary choice; on `sell` this is Orm counting out 10 silver |
| 9 | **"Orm sells everything twice."** On the quay, two of Folkmar's men arrive: Orm promised them the children (free, buy) or owes them the silver he just paid you (sell). They draw knives | the quay | C 3 | 3 | skirmish of 4 (2.4 × 1.25); Orm hides behind a barrel and survives every outcome |
| 10 | Reunion (`reunion`): Gytha and the children on the salt-merchant's sledge north. Memory #3 (`sq_thrall_memory`): Gytha sings Wilgyth to sleep with the Haldwick fishing song your nurse sang. On `sell`: the shed door closing on Gytha's face | steading gate | K 1 | 1 | 60 s; memory 15–20 s inside it (free and buy routes only) |
| 11 | Saewine's question (free, buy) / Orm's thanks and Sigtrygg's silence (sell) | steading gate | D 0.5 | 0.5 | ordinary choice |
| 12 | Aftermath with Sigtrygg (`aftermath`); walk back up from the gate | longhall | D 0.5, E 0.5 | 1 | ordinary choice (confess or not) |
| | **Total** | | **E 3, C 3, S 2, D 5, K 1, I 2** | **16** | all three routes are the same length (only the meaning of steps 7–11 changes) |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| Gytha's lord (step 1) | ordinary | ask who her lord was / don't | `sq_thrall_heard_osric` (`Name +1`) | Ch 4 (Osric's name is already familiar) |
| How to get the leads (step 3) | ordinary | pay the boy 2 silver / ask the thralls in English / both | `sq_thrall_knows_dice` (`silver −2`); `sq_thrall_knows_sick` (`Folk +2`) | step 8 (dice option); step 5 (the sick child: you carry her out first) |
| See them first (step 5) | ordinary | "I want to see them first." / talk price now | `sq_thrall_told_children` (`Name +1`) / `Name −1` | Orm's price line |
| **Free, buy or sell** (step 6) | **key** | **Free her tonight** / **Buy her freedom** (15 silver) / **Sell her to Orm** | free: `Folk +10`, `Kin −5`, `sq_thrall_freed`; buy: `Folk +10`, `silver −15`, `sq_thrall_bought`; sell: `Army +5`, `Folk −15`, `silver +10`, `sq_thrall_sold` | Act IV (below) |
| Orm's price (step 8, free and buy) | ordinary | pay 8 silver / dice with his own loaded dice (needs `sq_thrall_knows_dice`) / threaten him | `sq_thrall_orm_price` = `paid` (`silver −8`) / `diced` (no cost) / `threatened` (`Army −5`) (**NEW** flag) | Ch 3 buy route: Orm's mood when Ulfr collects his debt (threatened: he pays at once, sullen; diced: he pays and sulks; paid: he pays and offers you a drink) |
| Saewine's question (step 11) | ordinary | "I'm a Saxon. My name was Aldric." / "I'm a Dane." / "Yes." | `Name +1` / `Name −1` / `Folk +2` | D1 campfire (Saewine, Act IV) repeats the question and remembers the answer |
| Confess to Sigtrygg (step 12, free route) | ordinary | "I did it. Take the price from my share." / say nothing | `bond.sigtrygg +1`, `sq_thrall_confessed` / none | A3 tafl game 2 line; Ch 12 (Sigtrygg: "You stole a cow from me once, and told me.") |

**Rewards.** XP 30 (every route). Free and buy: `sq_thrall_helped`, memory #3 (`memories +1`).
Sell: 10 silver.

**Follow-ups.**
- `sq_thrall_helped`: SQ5 (Wulfstan is Gytha's father: `sq_cliffs_told_gytha`, and the good reveal
  is certain); Act IV Saewine is the Folk envoy, road event 4 and the sea-cave guide (bible 4.3,
  act4 5.12); Epilogue: Gytha lives at Haldwick harbour.
- `sq_thrall_sold`: Orm sold the family on to Folkmar the Frisian. **Gytha, Saewine and Wilgyth are
  among Folkmar's thralls at Frisa-wic in SQ20** (section 9.2); freeing them there gives the
  `sq_thrall_helped` Act IV effects late (Saewine guides the sea-cave), but Gytha does not speak
  to you.
- Ch 3: `sq_thrall_orm_price` colours the Orm-debt task on the buy route (act1 change 5).

### 3.2 SQ2 Odin's Due (`sq_odin`) — 14 min (E 2, S 3, D 5, K 2, I 2)

| Item | Value |
|---|---|
| Window | **winter hub only** (the midwinter blot); closes when the Sea-Wolf sails (Ch 2) |
| Giver | **Thorvald the Godi** (`thorvald`) at the god-post, the day after the grove night of Ch 1 |
| Unlock | after Ch 1 |
| Places | `sacred_grove`; `sigtrygg_steading` (the byre, the stables, the kitchen, the frozen river) |
| People | Thorvald; the captive **Tidhelm Eadsige's son** (`tidhelm`, betrothed to `aelfled`); Gytha (pig's blood); **Geir the Watchman** (`geir_watchman`); Orm Ale-Belly and two of Hrolf's men (horse route); Eydis (bond lines); Sigtrygg |
| Take-up | 60% → typical 8 min |
| Two bloods | A Saxon captive and a Danish god, and Ulfr is the only person on the steading who can speak to both. Tidhelm asks for a saint in English; Thorvald asks for Odin in Norse. On the fake route Ulfr lies to his gods for a stranger of his own blood. |

**Summary.** Thorvald demands that Sigtrygg's son give Odin his due at the blot: the Saxon captive
Tidhelm, or Ulfr's own warhorse Kolfaxi. Ulfr can obey, give the horse, or free the captive and fake
the sign of Odin's wolves. Each route is **three nights in the snow** of playable time, so all three
are 14 minutes.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | Thorvald's demand (`start`); Eydis's aside if `bond.eydis` ≥ 1 | god-post | D 1.5 | 1.5 | ~190 words |
| 2 | Night 1: walk down to the byre; Tidhelm in chains (`byre`); speak English or Norse | byre | E 0.5, D 1 | 1.5 | ~130 words; `sq_odin_spoke_english` |
| 3 | The decision (`decide`) | byre door | D 0.5 | 0.5 | key choice 30 s |
| **Fake route** | | | | | |
| 4f | Night 2: slip past Geir the Watchman, cut Tidhelm loose, send him across the river ice (food and silver option) | yard → byre → river | S 3, D 0.5 | 3.5 | medium stealth 2.5 × 1.2; Geir's lantern circuit; snow tracks show (act3's track rule first used here) |
| 5f | Make the sign: wake Gytha for the pig's blood (`sq_odin_blood`); press wolf tracks in the snow (forepaw and hindpaw in a wolf's gait: `sq_odin_tracks_good`; or a few quick prints: `sq_odin_tracks_poor`) | kitchen, byre yard | I 2 | 2 | placement puzzle, 4 track stamps; the journal shows a wolf's gait drawn by Eydis if bond ≥ 2 |
| 6f | Out to the treeline to leave the trail; back before dawn | yard → treeline | E 1 | 1 | ~200 m each way at a jog, with the owl and the dogs |
| 7f | Night 3 to dawn: the blot (`blot_fake`) | grove | K 1 | 1 | the steading gathers; the empty byre |
| 8f | Thorvald reads the signs; your words (calm / point to the tracks / "Wolves!") | grove | D 1 | 1 | ordinary choice; `ODIN_SUCCESS` decides (below) |
| 9f | Outcome (`fake_success` / `fake_caught`) | grove | K 1 | 1 | — |
| 10f | Sigtrygg after; walk home | longhall | D 0.5, E 0.5 | 1 | ordinary choice |
| | **Fake total** | | **E 2, S 3, D 5, K 2, I 2** | **14** | |
| **Captive route** | | | | | |
| 4c | Night 2: Tidhelm picks his chain with a nail and runs. Track him across the river before the steading wakes: his trail doubles back once | byre → river → reeds | I 2, E 1 | 3 | 2 track-reading choices; ~350 m at a jog |
| 5c | Catch him quietly in the reed-beds (no dogs, no shout) | reeds | S 3 | 3 | medium stealth 2.5 × 1.2 |
| 6c | He begs: let him run, or bring him back | reeds | D 0.5 | 0.5 | ordinary choice; **let him run converts to the fake route's dawn** (steps 7f–10f) with no blood and no prints: success only if `bond.eydis` ≥ 3 |
| 7c | Night 3 to dawn: the blot (`blot_captive`). Not shown: the knife rises; cut to the ravens | grove | K 1 | 1 | — |
| 8c | Tidhelm's last words in English: "Tell Aelfled..."; Thorvald gives you the raven feather | grove | D 1 | 1 | ~130 words |
| 9c | The feast after; Eydis or Sigtrygg; walk home | longhall | K 1, D 0.5, E 0.5 | 2 | — |
| | **Captive total** | | **E 2, S 3, D 5, K 2, I 2** | **14** | |
| **Horse route** | | | | | |
| 4h | Night 2: Kolfaxi's last night; the apple (`horse`) | stables | D 0.5 | 0.5 | ordinary choice (`hub_w_kolfaxi_apple` line if set) |
| 5h | Orm Ale-Belly and two of Hrolf's men mean to take the Saxon anyway and sell him south. Follow their tracks from the byre | byre → river | I 2, E 1 | 3 | 2 track readings; ~350 m |
| 6h | Stop them quietly at the river: knock them down one by one without waking the steading | river bank | S 3 | 3 | medium stealth 2.5 × 1.2 with 3 takedowns; Orm is left tied to a post with his own belt (`sq_odin_orm_stopped`) |
| 7h | Night 3 to dawn: the blot. Not shown: the horse led into the grove; cut to the god-post | grove | K 1 | 1 | — |
| 8h | Thorvald's blessing and the raven feather; Tidhelm is to be ransomed south | grove | D 1 | 1 | ~130 words |
| 9h | Sigtrygg after; the empty stall; walk home | stables | K 1, D 0.5, E 0.5 | 2 | — |
| | **Horse total** | | **E 2, S 3, D 5, K 2, I 2** | **14** | |

`ODIN_SUCCESS` (ported exactly from the prototype): **success** if `bond.eydis` ≥ 3 (Eydis swears
she saw the wolves), **or** if NOT (`sq_odin_pointed` AND `sq_odin_tracks_poor`) AND
((`sq_odin_tracks_good` AND `sq_odin_blood`) OR ((`sq_odin_tracks_good` OR `sq_odin_blood`) AND NOT
`sq_odin_overeager`)).

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| Speak to Tidhelm (step 2) | ordinary | English / Norse | `sq_odin_spoke_english`, `Name +1` / `Name −1` | Tidhelm's lines on every route |
| **The offering** (step 3) | **key** | **Give the captive** / **Give your horse** / **Free him and fake it** | captive: `Army +15`, `Church −20`, `sq_odin_captive_given`, `raven_feather`; horse: `Kin +10`, `horse_sacrificed`, `raven_feather`, `bond.sigtrygg +1`; fake: success `Church +10`, `Folk +5`, `sq_odin_faked`; caught `Army −25`, `sq_odin_caught` | Ch 3, Ch 5, hubs (bible flag table); Act II Ch 6: Beornoth gives a Saxon grey if `horse_sacrificed` |
| Send-off (step 4f) | ordinary | food and 3 silver / nothing | `silver −3`, `Folk +2` | Tidhelm's Act II mention (below) |
| The tracks (step 5f) | ordinary | wolf's gait / quick prints | `sq_odin_tracks_good` / `sq_odin_tracks_poor` | `ODIN_SUCCESS` |
| At the blot (step 8f) | ordinary | say nothing / point to the tracks / "Wolves!" | `sq_odin_calm` / `sq_odin_pointed` / `sq_odin_overeager` | `ODIN_SUCCESS` |
| Let him run (step 6c) | ordinary | let him go / bring him back | `sq_odin_let_run` (**NEW**) → fake dawn / captive route continues | `ODIN_SUCCESS` (no blood, no prints) |
| After (step 10f, caught) | ordinary | own it before Sigtrygg / blame the wolves | `Name +1` / `bond.sigtrygg +1` (he laughs) | — |

**Rewards.** XP 30 (every route). `raven_feather` (+15% Valour; charm) on the captive and horse
routes only (prototype rule).

**Follow-ups.** `horse_sacrificed`: Kolfaxi is gone for good; Beornoth gives you a Saxon grey in
Ch 6 (bible flag table and act2; see section 17, question 7 on the bible's Kolfaxi row).
`sq_odin_faked` (success): in Act II Ch 6, a Saxon thegn at court is Tidhelm's uncle and nods to
you in the hall (B1 bark, 1 line). `sq_odin_captive_given`: Wynstan's spring-hub anger has an
extra line if he hears of it (A1). `sq_odin_orm_stopped`: Orm's grudge line in Ch 3.

### 3.3 SQ3 Bjarki's Blood-Feud (`sq_feud`) — 12 min (E 1.5, C 5, D 4.5, K 1)

| Item | Value |
|---|---|
| Window | winter hub (Kolr at the gate) and spring hub ("the brothers have come back from Jorvik") |
| Giver | **Kolr** (`kolr`), eldest of Bjarki's three brothers, with Bjarki's axe across his saddle |
| Unlock | `bjarki_dead` (about 35% of players) |
| Places | `sigtrygg_steading` gate; the ford below the steading; the district Thing-mound below Jorvik |
| People | Kolr, **Geirr** (`geirr`), **Solvi** (`solvi`); Thorvald; **Grimkell the Lawspeaker** (`grimkell_lawspeaker`); a Jorvik moneyer; Hrolf (coda) |
| Take-up | 28% (35% × 80%) → typical 3 min |
| Two bloods | Wergild is a Danish word and a Saxon word for the same thing: both peoples price a man's life in silver. Wynstan, if present, says so: "We call it wergild too. It's the one law we share." Solvi refuses: "He wasn't a horse." |

**Summary.** Bjarki's brothers offer three roads: pay the wergild, fight all three at the ford, or
take the feud to the Thing. Each road is one playable set piece.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | Kolr at the gate (`start`): the axe; the three roads | gate | D 1.5 | 1.5 | ~190 words incl. one ordinary choice (the axe line: `Army +2` / `Kin +2` / `Army +2, Kin −2`) |
| 2 | Counsel (`counsel`): Sigtrygg or Thorvald on each road | longhall | D 0.5 | 0.5 | ~60 words |
| 3 | The choice | longhall | D 0.5 | 0.5 | key choice 30 s |
| **Fight route** (`fight`) | | | | | |
| 4 | Ride to the ford at dusk | steading → ford | E 1.5 | 1.5 | ~600 m at a canter with Eydis or Asgeir talking (walk-and-talk) |
| 5 | Three bouts in the shallows: Solvi, Geirr, then Kolr | the ford | C 5 | 5 | 3 duels × 1.2 × 1.4 = 5.0; water slows dodges; each brother yields at low health (you may not kill them: the law of the ford) |
| 6 | After: Kolr gives you the brothers' iron (`brothers_axe`); return Bjarki's axe or keep it | the ford | D 1.5 | 1.5 | ~190 words; ordinary choice |
| 7 | Coda: Hrolf on the far bank: "Twice now your family has cost mine." | the ford | K 1 | 1 | 60 s |
| 8 | The brothers carry Solvi off; Eydis (or Asgeir) on blood-feuds: "In Wessex they'd hang all four of you. Here we just get wet." | the ford | D 0.5 | 0.5 | ~50 words + 1 reply; then a travel cut home (0 min: travel cuts are not counted, audit F9) |
| | **Fight total** | | **E 1.5, C 5, D 4.5, K 1** | **12** | |
| **Pay route** (`pay`) | | | | | |
| 4p | Ride to the ford with the silver | steading → ford | E 1.5 | 1.5 | as above |
| 5p | Weigh the wergild on the moneyer's scales: make 30 from hack-silver, coin and a cut arm-ring, and spot the clipped Frankish piece | the ford | I 1 | 1 | weighing puzzle, 4 pieces to choose |
| 6p | Solvi will not take silver for his brother and asks for one bout first, bare-handed | the ford | D 1, C 2 | 3 | duel 1.2 × 1.4 = 1.7; non-lethal |
| 7p | Kolr: "Take it. For our mother." Solvi takes the silver; Thorvald splits the tally-stick | the ford | D 1, K 1 | 2 | ~130 words; `wergild_receipt` |
| 8p | Travel cut home (0); Sigtrygg on the cost: "Thirty pieces for a son. The Saxons sell theirs cheaper." | longhall | D 1 | 1 | ~120 words |
| | **Pay total** | | **E 1.5, C 2, D 5.5, K 1, I 1** | **11** | −8% |
| **Thing route** (`thing`) | | | | | |
| 4t | Find a witness: Thorvald at the grove, Eydis in the yard or Hrolf at his ship | steading | I 1, E 0.5 | 1.5 | 3 people; each witness choice is a flag |
| 5t | Ride to the Thing-mound; Geirr will not wait for the law and ambushes you with two friends on the road | road | E 1, C 2 | 3 | skirmish of 3 (1.6 × 1.25); Geirr yields |
| 6t | The Thing (`thing`): three argument choices before Grimkell | Thing-mound | D 2.5 | 2.5 | ~290 words + 3 ordinary choices (30 s) |
| 7t | Grimkell's ruling: cleared, half wergild or full | Thing-mound | K 1 | 1 | — |
| 8t | The brothers' answer; Grimkell's last word on the law of the ford; travel cut home (0) | Thing-mound | D 1.5 | 1.5 | ~180 words |
| | **Thing total** | | **E 1.5, C 2, D 6.5, K 1, I 1** | **12** | |

The ruling: three arguments, each scored. **Cleared** (2+ strong: `sq_feud_arg_law`,
`sq_feud_arg_witness`, `sq_feud_arg_axe`); **half** (1 strong); **full** (none). Calling Hrolf
(`sq_feud_hrolf_witness`) counts as strong but `Army −3` (he resents being made a witness).

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **The road** (step 3) | **key** | Pay the wergild (30 silver) / Fight all three / Take it to the Thing | pay: `Army +10`, `silver −30`, `sq_feud_paid`; fight: `Army −10`, `sq_feud_fought`; Thing: `Kin +5`, `sq_feud_thing` | Ch 4 (Kolr at the Thing: a nod, or a spit), Ch 5 (bark), hubs |
| Bjarki's axe (step 6, fight) | ordinary | return it / keep it | `Kin +3` (returned) / `Army +3`, keep `bjarki_axe` | — |
| Witness (step 4t) | ordinary | Thorvald / Eydis / Hrolf | `sq_feud_arg_witness`; Hrolf also `sq_feud_hrolf_witness` | ruling |
| Arguments (step 6t) | ordinary ×3 | the law of the challenge / the witness / return the axe here | `sq_feud_arg_law`, `sq_feud_arg_witness`, `sq_feud_arg_axe` (`Kin +2`, removes `bjarki_axe`) | ruling |
| Ruling outcome | — | cleared / half / full | `sq_feud_cleared` / `sq_feud_half` (`silver −15`, `wergild_receipt`) / `sq_feud_full` (`silver −30`, `Kin −3`) | — |

**Rewards.** XP 25 (every route). Fight: `brothers_axe` (unique Danish axe, Masterwork stats).
Pay and Thing (half or full): `wergild_receipt` (keepsake). If you are short of silver at the
choice, the pay option is shown locked with "Needs 30 silver".

### 3.4 SQ4 The Boar of Hagwood (`sq_boar`, companion quest: Eydis) — 18 min (E 4, C 5, D 5, K 2, I 2)

| Item | Value |
|---|---|
| Window | winter hub and spring hub ("the last snow lies in the deep hollows") |
| Giver | **Eydis** (`eydis`) at the smithy, pricing a rune-stone she cannot afford |
| Unlock | after Ch 1 |
| Places | `sigtrygg_steading` smithy; `hagwood` (Oddi's farm, the stream, the thicket); the river bank where the stone is raised |
| People | Eydis; **Oddi of Hagwood** (`oddi_hagwood`); **Hallvard the Carver** (`hallvard_carver`); the boar |
| Take-up | 85% → typical 15 min |
| Two bloods | The stone is carved in runes, and Hallvard asks which name to cut beside Eydis's: "Ulfr, her foster-brother", a goose for the mother who feared geese, or nothing. The rune-stone returns in the Hall ending "with both names" (fate matrix). |

**Summary.** A boar "as big as a pony" has killed two men in Hagwood. The farmers have put up silver
for its head, and Eydis wants that silver for a rune-stone for her mother, Ragnhild. Ulfr and Eydis
track it, kill it together and raise the stone. This is the romance hook.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | Eydis at the smithy (`start`): Ragnhild, the stone, the bounty | smithy | D 1 | 1 | ~130 words; ordinary choice (`bond.eydis +1` either way; `Kin +2` on one) |
| 2 | Ride to Hagwood side by side (Grani and Kolfaxi or the borrowed horse) | steading → `hagwood` | E 1.5, D 1 | 2.5 | ~800 m at a canter (90 s) as walk-and-talk: Ragnhild was afraid of geese |
| 3 | Oddi at the farm edge: the dead men, the bounty | Oddi's farm | D 0.5, E 0.5 | 1 | ~60 words |
| 4 | Tracking (`hunt`): which slots are fresh (`sq_boar_tracks`); where the wind is (`sq_boar_wind`); the rubbing-tree height | stream, thicket edge | I 1.5 | 1.5 | 3 readings; a wrong reading makes the boar charge early (`hp −5` / `−15` in the prototype; in 3D, a surprise charge) |
| 5 | Stalk to the thicket | the thicket | E 1 | 1 | ~150 m crouched |
| 6 | Spear or bait: who goes in first | thicket | D 0.5 | 0.5 | ordinary choice; `sq_boar_bait` if you go first |
| 7 | **The boar** | thicket and stream bank | C 5 | 5 | boss, 2 phases 3.5 × 1.4 = 4.9: (1) charges in the thicket, dodge into trees; (2) wounded, it holds the stream bank: Eydis pins it when you call "Now!" |
| 8 | The kill: two spears | stream bank | K 1 | 1 | `boar_tusk`, `bond.eydis +1` |
| 9 | Back to Oddi with the head; the silver goes to Eydis | Oddi's farm | E 0.5, D 0.5 | 1 | Oddi: the farmers paid more than they could |
| 10 | The stone with Hallvard: choose the rune (your name, the goose, or leave it) | river bank | I 0.5, D 0.5 | 1 | layout choice on the stone's band (ordinary) + ~50 words |
| 11 | The stone raised: "Mother, are you watching?" | river bank | K 1 | 1 | 60 s |
| 12 | The moment after: the kiss (`eydis_romance`) or "You're my sister" (`sq_boar_siblings`) or silence; walk back to the horses | river bank | D 1, E 0.5 | 1.5 | key choice 30 s |
| | **Total** | | **E 4, C 5, D 5, K 2, I 2** | **18** | one route; the choices change bond and flags, not length |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| Bait (step 6) | ordinary | "I'll go in first and draw him." / Eydis goes first | `sq_boar_bait` (`bond.eydis +1`) / none | boss phase 1: who is targeted first |
| The rune (step 10) | ordinary | cut "and Ulfr, her foster-son" / a goose / leave it | `sq_boar_rune_name` (`Name −1`, `Kin +2`) / `sq_boar_rune_goose` (`bond.eydis +1`) / none | Hall ending (the stone with both names); D1 Eydis talk |
| **After the stone** (step 12) | **key** | kiss her / "You're my sister, Eydis." / say nothing | `eydis_romance`, `bond.eydis +1` / `sq_boar_siblings`, `bond.eydis +1` / none | romance path (bible 1.4); Ch 14 "Stay."; endings |

**Rewards.** XP 35. `Kin +10`. `boar_tusk`. **1 bonus skill point** ("Hunter's patience", any
tree) (section 1.2). **Freyja's boar charm** (`freyja_boar_charm`, +15% healing from food): given at
the stone if `eydis_romance` is set here or `bond.eydis` ≥ 4; otherwise Eydis gives it the first
time either condition becomes true later (SQ15 epilogue, Ch 14 night, or D1 talk 1). Flag
`sq_boar_charm_given` (**NEW**) stops a second gift.

**Follow-ups.** `sq_boar_done` is read in Ch 2, Ch 4, Ch 5 and the hubs (bible). The stone is in
the Hall ending, and in D1 Eydis's last talk ("Hallvard says the goose is the best thing he ever
cut.").

### 3.5 SQ5 Haldwick's Shadow (`sq_cliffs`) — 16 min (E 3, C 2, S 5, D 4, K 2)

| Item | Value |
|---|---|
| Window | spring hub (closes after Ch 5) |
| Giver | the fishing boat at the steading jetty: **Halli of the Sea-Wolf** (named crewman, act4 6.10) offers to take you north "to look, not to touch" |
| Unlock | `met_cenwulf` (Ch 3) |
| Places | the jetty; a cove north of Haldwick; `haldwick_cliffs` (the clifftop, Wulfstan's hut, the strand) |
| People | Halli; **Wulfstan** (`wulfstan`); three of Osric's riders (bad reveal) or a dawn patrol |
| Take-up | 70% → typical 11 min |
| Two bloods | A Dane in mail climbs up from the sea toward Haldwick, as Danes did in 867, and he is Haldwick's lost son. Wulfstan sees a raider and must decide whether to believe a scar. |

**Summary.** Ulfr sails north, climbs past Osric's patrols and looks down on the hall where he was
born. On the strand, the old fisherman Wulfstan sees him. Tell him who you are (Oath-Token #2, if
Folk allows) or stay silent and learn the patrols.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | At the jetty (`start`): mail on or off (`sq_cliffs_mail`) | jetty | D 0.5 | 0.5 | ordinary choice |
| 2 | Three days' sail north, compressed | at sea | K 1 | 1 | 60 s |
| 3 | Land in the cove; up the gully | cove | E 1 | 1 | ~150 m with Halli's line |
| 4 | Climb past Osric's patrols to the clifftop | cliff path | S 5 | 5 | medium stealth 4.2 × 1.2 = 5.0; 2 patrols of 2 and a sheep-dog; with mail you are louder (+25% noise), without it a fall costs a wound |
| 5 | The view (`view`): Haldwick from above, the green banner on the blue hall. **Memory #2** (`sq_cliffs_memory`): the kitchen-passage door you hid behind | clifftop | K 1 | 1 | 60 s with one ordinary choice inside (Name or Sigtrygg thought: `Name −1` / `bond.sigtrygg +1`, `Name +1`) |
| 6 | Down the cliff path to the strand and the hut with the whalebone cross | cliffs → strand | E 2 | 2 | ~350 m at a walk; gulls, a fish-rack, a child's boat; no stretch over 60 s without an event |
| 7 | Wulfstan at his nets (`wulfstan`, `talk`): ask about the old lord, the night, Osric now; Gytha (if helped) | hut | D 2 | 2 | ~250 words; up to 3 ordinary choices (`sq_cliffs_ask_*`; the night: `sq_cliffs_lantern`; Gytha: `sq_cliffs_told_gytha`, `Folk +3`) |
| 8 | Tell him or not (`decide`) | hut | D 1 | 1 | key choice 30 s + ~60 words |
| 9 | Leaving at dawn: a patrol on the shingle (silent, good reveal) or **Osric's three riders** (bad reveal) | strand | C 2 | 2 | skirmish of 3 (1.6 × 1.25) |
| 10 | Home: Cenwulf (if at the steading) or Sigtrygg hears of it | steading | D 0.5 | 0.5 | ~60 words; Cenwulf: "Wulfstan! He still owes me a net." |
| | **Total** | | **E 3, C 2, S 5, D 4, K 2** | **16** | the same on all three outcomes |

The reveal: **good** if `Folk` ≥ 0 **or** `sq_thrall_helped` (prototype rule); otherwise **bad**
(Wulfstan sends his grandson to the burh at night, and three riders find you at dawn).

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| Mail (step 1) | ordinary | keep it on / leave it | `sq_cliffs_mail` / none | step 4 noise or fall |
| **Tell him** (step 8) | **key** | tell him who you are / stay silent and ask about the patrols | good: `oath +1`, `Folk +3`, `Name +1`, `sq_cliffs_revealed`; bad: `sq_cliffs_betrayed`, `sq_cliffs_fought`; silent: `sq_cliffs_patrols_learned` | Act IV: Wulfstan's envoy line, the sea-cave guide (if not Saewine), Ch 15 ravine patrols (act4 6.5) |

**Rewards.** XP 30 (every outcome). Memory #2 (`memories +1`). Good reveal: Oath-Token #2.

**Follow-ups.** `sq_cliffs_lantern` (the lantern swung three times at the postern) is evidence Osric
signalled the ships: Ch 12 and Ch 16 lines. `sq_cliffs_patrols_learned`: in Ch 15 the stealth
routes start with patrol paths pre-marked (**NEW** use of an existing flag; act4 owner to confirm).
`sq_cliffs_betrayed`: act4's ravine patrol change (6.5).

### 3.6 SQ6 The Silver Hoard (`sq_hoard`) — 12 min (E 2, D 5, K 1, I 4)

| Item | Value |
|---|---|
| Window | spring hub |
| Giver | **Wigheard the Reeve** (`wigheard_reeve`) of Wealdham at the steading gate: "Sigtrygg wants his son to judge." |
| Unlock | after Ch 3 |
| Places | `wealdham` (the field on the border, the church of St Cynebald, the churchyard) |
| People | Wigheard; **Toki Half-Hand** (`toki_half_hand`); **Old Eadgifu** (`eadgifu`); **Hauk Barley-Beard** (`hauk_barley_beard`, the baker whose oven stands on the boundary) |
| Take-up | 55% → typical 7 min |
| Two bloods | The hoard has two layers: Danish silver on top of Saxon church plate. Ulfr translates between Toki's Norse and Wigheard's English and can soften the insults or say them straight. He judges by Danish law or Saxon right, or splits the hoard down the middle. |

**Summary.** A Danish settler's plough turned up a hoard on the border. Toki says it is his field;
Wealdham says the silver is theirs. The layers tell the truth: Toki's dead brother **Gauti** (was
"Hauk" in the prototype; see section 16, SC-2) killed Wealdham's priest at the church door in 876
and buried his own silver on top of the church's plate.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | Wigheard at the gate (`start`) | steading gate | D 0.5 | 0.5 | ~60 words |
| 2 | Ride to Wealdham with a travel cut; walk to the field (`arrive`) | → `wealdham` | E 1 | 1 | travel cut (0, F9) + ~90 m walk-and-talk to the field (60 s) |
| 3 | Both sides shout; you translate (`inquiry`): true words or soft words | the field | D 1.5 | 1.5 | ~190 words, 2 ordinary translation choices |
| 4 | Four clues (in any order): the **layers** (`sq_hoard_layers`: plate below, silver above, an arm-ring reading GAUTI); the **stones** (`sq_hoard_stones`: moss on the wrong side; Hauk Barley-Beard saw them moved "the spring after the priest died"); the **widow** (`sq_hoard_widow`: Eadgifu saw a hawk-shield man at the church door); **Toki alone** (`sq_hoard_toki`: his brother's shield and his shame) | field, boundary, churchyard, Toki's hut | I 4, E 0.5 | 4.5 | 4 clues × 1 min; ~150 m between them. Kneeling in the church on the way (optional, 10 s): **memory #4** (`sq_hoard_memory`): Bishop Wigmund catching you with the honey cake at the Haldwick feast; `Church +3` |
| 5 | Judge (`judge`): your verdict and your words | the field | D 2 | 2 | key choice 30 s + ~190 words |
| 6 | The verdict carried out (`end_dane` / `end_village` / `end_split` / `end_keep`) | field, church | K 1 | 1 | — |
| 7 | Home (`home`): Sigtrygg's view; walk back | longhall | D 1, E 0.5 | 1.5 | ~130 words |
| | **Total** | | **E 2, D 5, K 1, I 4** | **12** | the same on all four verdicts |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| Translation (step 3) | ordinary ×2 | straight ("He calls you pig-thieves.") / soft ("He fears you'll take what is his.") | `sq_hoard_true_words` (`Name +1`) / `sq_hoard_soft_words` (`Folk +2`, `Army −2`) | Wigheard's and Toki's tone at the verdict |
| **The verdict** (step 5) | **key** | for the Dane / for the village / split / keep it | Dane: `Army +10`, `Folk −5`, `sq_hoard_dane`; village: `Folk +15`, `Army −10`, `sq_hoard_village`; split: `Folk +5`, `Army +5`, `hoard_arm_ring`, `sq_hoard_split`; keep: `silver +40`, `Folk −10`, `Kin −5`, `bond.sigtrygg −1`, `sq_hoard_kept` | Ch 5 (bark), hubs, A4 hunt #1 (Wealdham's welcome), Epilogue (none) |

**Rewards.** XP 25 (every verdict). Split: `hoard_arm_ring` (the judge's fee). Keep: 40 silver.
Memory #4 if you knelt (`memories +1`). If Wynstan is with you and you keep the hoard:
`trust.wynstan −1` (prototype).

---
## 4. Act I activities (A1–A5)

Activities are finite: each has a fixed number of authored instances, each instance changes
something the story notices, and none blocks the critical path (budget 4.3 rules). Minutes are the
completionist figure for **all** instances; typical uses the budget take-up.

### 4.1 A1 Hall and hearth conversations — 20 min (D 18, K 2)

| Item | Value |
|---|---|
| Instances | 9 talks per player on any route: 5 in the winter hub, 4 in the spring hub. The prototype has 9 talk scenes; the spring ones have variants chosen by Ch 2 and Ch 3 outcomes, so each player sees 7 of them, plus **W5 and S4** (audit pass 2, F2), which carry lines cut from the Ch 1 and Ch 2 critical path |
| Where | `sigtrygg_steading` (the shore, the long-fire, the grove edge, the yard, the boat-shed, the gate) |
| Rules | Each talk is a walk-and-talk or seated scene (`DialogueRunner`) ported from `game/js/content/hubs.js`. A talk is offered once and marked done (`hub_w_*_done`, `hub_s_*_done`). Talks are about 2 minutes (~250 words plus choices) |
| Take-up | 60% → typical 12 min |
| Rewards | the prototype's bond, trust and Name changes (clamped, bible C17); 4 XP per talk; memory #5 |

| # | Hub | Scene id | With | Subject | Type | Min | Flags (prototype) and payoffs |
|---|---|---|---|---|---|---|---|
| W1 | winter | `hub_w_eydis` | Eydis | on the river ice after the stone-skimming (A5 #1): the war, her mother, what you remember | D 2 | 2 | `hub_w_remembered_dog` / `_nothing` / `_ragnhild`; SQ4 bond |
| W2 | winter | `hub_w_sigtrygg` | Sigtrygg | carving horses; the saga of Arnor Foster-Son (a story that mirrors your own), told as a tableau; the night he found you | D 2, K 1 | 3 | `hub_w_saga_corrected` / `_kept`, `hub_w_asked_finding`; Ch 12 echoes the saga |
| W3 | winter | `hub_w_thorvald` | Thorvald | the Norns, the ravens, what the runes said at the holmgang | D 2 | 2 | `hub_w_norns_change` / `_christ` / `_runes` |
| W4 | winter | `hub_w_walk` | the steading at dusk; Kolbeinn; Kolfaxi (or the empty stall) | home, or the nearest thing to it | D 2 | 2 | `hub_w_kolfaxi_apple`, `hub_w_taught_kolbeinn` |
| S1 | spring | `hub_s_wynstan` (letters variant if `monks_freed` or `wynstan_thrall`; anger variant if `monastery_burned`) | Wynstan | on the upturned boat: letters and the name he will write for you; or three days of silence and the burned books | D 2 | 2 | `hub_s_wrote_aldric` / `_ulfr` / `_both`, `hub_s_promised_collar`; anger: `hub_s_books_remembered` / `_sorry` / `_war` |
| S2 | spring | `hub_s_cenwulf` (if `cenwulf_freed` or `_bought`) **or** `hub_s_pen` (if `cenwulf_sold`) | Dudda the tinker (`dudda_tinker`) with Cenwulf's bone boar token; or the empty pen | a message from Cenwulf; or the boar-on-a-ship mark he scratched in the post. **Memory #5** (`hub_s_memory_banner`, **NEW**): Eadwulf's banner of the boar on the ship over the hall door | D 2 | 2 | `hub_s_message_aldric` / `_wolf` / `_none`; `hub_s_pen_mark`; `memories +1` |
| S3 | spring | `hub_s_eydis` | Eydis | in the boat-shed with a whetstone: the war that is coming; she sings | D 2, K 1 | 3 | `hub_s_war_beside` / `_doubt` / `_peace`; her song returns in Ch 13 and D1 |
| W5 | winter | `hub_w_hallbjorn` (**NEW**, F2) | Hallbjorn the skald, mending a harp-string by the long-fire | the verse he is making about your holmgang, and the lines of the Yule hall that Ch 1 beat 2 trimmed (his second exchange, Thorvald's riddle, Gytha on Orm's temper; ~250 words of prototype text) | D 2 | 2 | ordinary choice: correct his verse (`hub_w_verse_corrected`, Name +1 if you give your Saxon name) / let it stand; Hallbjorn narrates the Jarl ending (act4 8.1) and quotes the verse |
| S4 | spring | `hub_s_asgeir` (**NEW**, F2) | Asgeir at the boat-shed, caulking the *Sea-Wolf* | the raid on St Cuthred's from the oar-bench: the lines Ch 2's trim moved out (the porch talk about Grim's fake gilding, what the monks shouted, Kolbeinn's first wave; ~250 words) | D 2 | 2 | ordinary choice: "It was a good raid." / "It was a bad day's work." (`hub_s_raid_regret`, Kin −1, trust.wynstan +1 if Wynstan hears of it) |
| | **Total** | | | | **D 18, K 2** | **20** | |

### 4.2 A2 Saga flashback: the Pictish fort (879) — 6 min (W 3, C 2, K 1)

| Item | Value |
|---|---|
| Instances | 1 (winter hub only; it is told at the Yule fire) |
| Giver | **Hallbjorn the Skald** (`hallbjorn`) at the hearth, singing the deed Sigtrygg boasted of in his Yule toast |
| Where | `pictish_fort` (flashback; canon change C7 makes it optional) |
| Take-up | 50% → typical 3 min |
| Two bloods | In 879 a Saxon-born boy of 20 fought for Danes against a third people. Inside the fort, the chief's son hides under a cart, as Aldric once hid under a table. |

| # | Step | Type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Hallbjorn begins the song; the hall fades to the hillside in the rain | K 0.5 | 0.5 | 30 s |
| 2 | The uphill wall: Sigtrygg's line against the Pictish wall on the slope (`ShieldWallDirector`) | W 3 | 3 | small shield-wall 2.5 × 1.2 = 3.0; uphill: Heave costs more stamina |
| 3 | The chief on the rampart (`pict_warrior` chief variant) | C 2 | 2 | duel 1.4 × 1.4 = 2.0. A timed choice (8 s) inside the fight: the chief's son under the cart: **spare him** / leave him to the others |
| 4 | Back at the fire: Hallbjorn's version is bigger than the truth: correct him or let the boast stand | K 0.5 | 0.5 | 30 s with an ordinary choice |
| | **Total** | **W 3, C 2, K 1** | **6** | |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| The boy under the cart | timed 8 s | spare him / leave him | `hub_pictish_boy_spared` (**NEW**), `Name +1` / none | Ch 12: Sigtrygg remembers "the Pict boy you put back under the cart" |
| The saga | ordinary | "He was old, and already dying." / let it stand | `hub_pictish_saga_corrected` (**NEW**), `bond.sigtrygg +1` / `hub_pictish_saga_kept` (**NEW**), `Kin +2` | Epilogue (Jarl ending): Hallbjorn sings the true or the bigger version |

**Rewards.** XP 10. `hub_pictish_fort_done` (bible).

### 4.3 A3 Hnefatafl with Sigtrygg — 5 min (I 4, D 1)

| Item | Value |
|---|---|
| Instances | 3 games (both Act I hubs) |
| Where | Sigtrygg's board by the long-fire |
| Rules | 9 × 9 board, king's side escapes to a corner. To keep a game near 80 s, each starts from a position "the way my father left it" with 6–8 moves to a decision. Win or lose, the game counts once (`hub_tafl_1` … `_3`, bible). Replays after that are free play and not counted |
| Take-up | 40% → typical 2 min |
| Two bloods | The game is Danish; Eadric learned it from a Danish hostage (B2). The player who learns Sigtrygg's style here plays the king differently in Act II. |

| Game | Type | Min | If you win (`hub_tafl_hint_n`, **NEW**) | If you lose |
|---|---|---|---|---|
| 1 | I 1.33, D 0.33 | 1.66 | Sigtrygg: "I owed Steinar Bone-Breaker my life. I paid his son instead. Some debts you pay to the wrong man." | "Again tomorrow. You think like a Saxon: straight lines." |
| 2 | I 1.33, D 0.33 | 1.66 | "Never take a price you can't give back." (if `sq_thrall_confessed`: "You told me about the cow. Remember that I never told you about mine.") | a laugh |
| 3 | I 1.34, D 0.34 | 1.68 | "Some silver is heavier than the rest. You carry it in your arm, not your purse." | "The king runs for the corner. Never the middle." |
| **Total** | **I 4, D 1** | **5** | each hint is deniable; together they seed twist 4 for Ch 12, which quotes any hint the player won | |

**Rewards.** XP 3 per game. Ch 12 reads `hub_tafl_hint_1` … `_3`.

### 4.4 A4 Hagwood hunts — 5 min (E 2, C 3)

| Item | Value |
|---|---|
| Instances | 3 authored hunts (both hubs) |
| Where | `hagwood` and the Wealdham edge |
| Rules | Each hunt starts from a trail-marker at the Hagwood track (within 60 s of the steading gate at a canter). A short read of the trail (inside E), then the fight. No repeat spawns |
| Take-up | 40% → typical 2 min |
| Two bloods | The wolves take Saxon sheep from Wealdham, a village under a Danish jarl. Hunting them is a Danish lord's duty to Saxon tenants. |

| Hunt | Flag (bible) | What happens | Type | Min | Reward |
|---|---|---|---|---|---|
| #1 The Wealdham fold | `hub_hunt_1` | two wolves at the sheepfold on Wealdham's edge; the shepherd boy is up a tree | E 0.67, C 1 | 1.67 | `Folk +2`; 2 pelts (3 silver each); if `sq_hoard_village`, Wigheard sends bread |
| #2 The den above Oddi's farm | `hub_hunt_2` | the she-wolf that leads them; cubs in the den. Kill her, or drive her off with fire | E 0.67, C 1 | 1.67 | ordinary choice: kill (`Folk +2`, pelt) / drive off (`hub_hunt_den_spared`, **NEW**: Eydis bond line in D1 "the wolf you let go") |
| #3 The feast stag | `hub_hunt_3` | with Kolbeinn and a bow: a stag for the steading's feast; then wolves come for the carcass | E 0.66, C 1 | 1.66 | `Kin +2`; meat for the feast (A1 barks) |
| **Total** | | | **E 2, C 3** | **5** | combat: skirmish of 2–3 wolves, 0.8 × 1.25 = 1.0 each |

**Rewards.** XP 3 per hunt.

### 4.5 A5 Yule games — 4 min (I 2, C 2)

| Item | Value |
|---|---|
| Instances | 3 games (winter hub only; they are part of Yule) |
| Where | the frozen river below the steading; the yard's Yule post; the practice ground |
| Rules | Each game is played once for its story result; replays are free play |
| Take-up | 50% → typical 2 min |
| Two bloods | Memory #6 surfaces on the ice: skimming stones off Haldwick harbour with Eadwulf. The same throw, two fathers. |

| Game | What happens | Type | Min | Flags and reward |
|---|---|---|---|---|
| #1 Stone-skimming on the ice | with Eydis: angle and timing; the stone "sings" on the ice. Then the W1 talk can begin. **Memory #6** (`hub_w_memory_harbour`, **NEW**): Eadwulf teaching you to skim at Haldwick harbour | I 1 | 1 | `hub_w_ice_won` / `_lost` (watching instead sets `hub_w_ice_watched`); `memories +1` |
| #2 Knife-throwing at the Yule post | three throws against Eydis | I 1 | 1 | `hub_games_knife_won` (**NEW**); win or lose: `bond.eydis +1` once; D1 talk 1 has her rematch line |
| #3 Practice bouts with Kolbeinn | two bouts teaching him to block | C 2 | 2 | 2 light duels 0.8 × 1.25 = 1.0 each; `hub_games_bouts_done` (**NEW**): in Ch 2 wave 3, Kolbeinn blocks the first blow himself (one bark) before the scripted rescue |
| **Total** | | **I 2, C 2** | **4** | |

**Rewards.** XP 2 per game.

---
## 5. Act II side quests (SQ7–SQ12)

Windows, places and the flags read in Act II are fixed by `act2-missions.md` section 9.1; this
section designs the quests inside those windows. All six close at the Witan door (Ch 9 beat 5)
except SQ10.

### 5.1 SQ7 The Bishop's Relic (`sq_relic`) — 13 min (E 2, C 1, S 1, D 5, K 1, I 3)

| Item | Value |
|---|---|
| Window | after Ch 6 beat 6, to the Witan door |
| Giver | **Bishop Aethelhard** (`aethelhard`) and a weeping sacristan, **Brother Aelfhere** (**NEW** minor character), at the empty reliquary in St Mary's minster |
| Unlock | after Ch 6 beat 6 |
| Places | `cyneburh_minster`; `cyneburh_market` (Mother Hunig's stall, the Danish traders' row); `cyneburh_tanners_lane` (Ketil's house); `cyneburh_water_gate` (Danes route) |
| People | Aethelhard; Aelfhere; **Ketil the Christian** (`ketil_convert`) and his daughter **Asa** (`asa`); Ketil's two cousins; the bishop's reeve's men |
| Take-up | 55% → typical 7 min |
| Two bloods | Ketil is a Dane who took the cross. The Danes call him a traitor, the Saxons call him a thief. He stole a Saxon saint's bone to save a half-Danish child, and the player is the only person at court who can speak to him in his own tongue. |

**Summary.** The finger-bone of St Mary's saint is gone. The tablet clues and the market lead to
Ketil, who believes the relic will heal his dying daughter. Return it and expose him (he is
hanged), let him pray with it one night and then return it, or hand him to the Danish traders to be
taken home.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | The empty reliquary; Aelfhere weeps; the bishop asks the "Dane" for help through gritted teeth | minster | D 1 | 1 | ~130 words |
| 2 | Three clues on Wynstan's tablet (`InvestigationBoard`): tallow wax (not the minster's beeswax: a layman's candle), a blue thread knotted the Norse way on the grille, a pilgrim's lead flask | minster | I 1.5 | 1.5 | 3 clues × 30 s |
| 3 | Ask the market: Mother Hunig sold willow bark "to a Dane with a cross"; the Danish traders' row goes quiet | market | D 1.5, E 0.5 | 2 | ~190 words with 2 ordinary choices; ~150 m |
| 4 | Tail Ketil from the market to Tanners' lane (`TailController`, act2 3.2) | Market Street → Tanners' lane | S 1, E 1 | 2 | 1 tail with 2 look-back points; ~200 m |
| 5 | Ketil's house: Asa feverish; the bone under her pillow. Deduction on the tablet: why he took it | Ketil's house | I 1.5 | 1.5 | 2 Ask + 1 Deduction |
| 6 | Ketil, in Norse: "Your Christ heals. They say so. I gave Him my name and my silver." | Ketil's house | D 1 | 1 | ~130 words |
| 7 | The choice | Ketil's house | D 0.5 | 0.5 | key choice 30 s |
| 8 | The fight: expose: Ketil's cousins draw knives; pray: the reeve's men come early and you hold the door till dawn (non-lethal); Danes: the reeve's men at the water-gate | house / water-gate | C 1 | 1 | skirmish of 2–3 (0.8 × 1.25 = 1.0) |
| 9 | Outcome: the gallows seen from the minster steps / the bone back on the altar at dawn, Asa's fever broken / a Danish boat on the river | minster or water-gate | K 1 | 1 | — |
| 10 | The bishop's word or the Danes' thanks; walk back | minster or jetty | D 1, E 0.5 | 1.5 | ~130 words |
| | **Total** | | **E 2, C 1, S 1, D 5, K 1, I 3** | **13** | all three routes are the same length |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **Ketil** (step 7) | **key** | Return the relic and expose him / Let him keep it one night to pray, then return it / Hand him to the Danish traders | expose: `Church +15`, `Crown +5`, `sq_relic_returned`; pray: `Church +5`, `Folk +10` (bible C15), `sq_relic_prayed` **and** `sq_relic_returned` (SC-6); Danes: `Army +10`, `Church −15`, `sq_relic_danes` | Ch 10 Wynstan route: the reliquary monk crosses the chapel if `sq_relic_returned` (act2 8.6); Epilogue |
| The fever (step 9, pray) | — | (no choice) | Asa lives. Wynstan: "Or it was the willow bark Hereswith sent. I sent that too." | C4 talk 5 (Easter Mass: Ketil and Asa in the Hartsey congregation, if Church ≥ 10) |

**Rewards.** XP 25. `saint_finger_bone` (relic: wound chance −20%) on expose and pray routes (the
bishop gives it "to the man who found it", having a spare saint). Danes route: Ketil gives you his
silver cross (no stats; worth 10 silver).

### 5.2 SQ8 The Thegn's Wager (`sq_wager`, companion quest: Beornoth) — 14 min (E 4, C 3, D 5, K 1, I 1)

| Item | Value |
|---|---|
| Window | end of Ch 7, to the Witan door. Winning **before Ch 8** also gives Beornoth's cover in Ch 8 (act2 6.7) |
| Giver | **Beornoth** (`beornoth`) in his hall: "If you're going to die in my care I want to know what you're worth first." |
| Unlock | end of Ch 7 |
| Places | `cyneburh_thegns_halls` (Beornoth's hall, the practice yard); the downs road from `cyneburh_east_gate` round Eorlsdun beacon hill |
| People | Beornoth; **Saebald** (`saebald`) as judge; Cuthwine (if spared) cheering; the thegns |
| Take-up | 70% → typical 10 min |
| Two bloods | A Saxon thegn tests "the Dane" with three tests both peoples share: a horse race, a drinking contest and a wrestling bout. In Horn and Hold the boasts are traded in English; boast in Norse and the hall goes quiet, then laughs. |

**Summary.** Beornoth challenges you to three contests. Win two of the three and he is your man in
every later battle.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | The challenge; reads `a2_yard_test_won` ("You took three touches off me in the yard. Let's see if that was luck.") and `a2_beornoth_covered` | Beornoth's hall | D 1 | 1 | ~130 words |
| 2 | To the stables and the East Gate; Saebald explains the course | stables → East Gate | E 1 | 1 | ~200 m at a jog; walk-and-talk |
| 3 | **The race**: from the East Gate round Eorlsdun and back. Read the course: the hidden ford, the boggy water-meadow shortcut, the beacon's flag | the downs | E 3, I 1 | 4 | ~2.3 km at a gallop (13 m/s) ≈ 3 min; 2 route choices read from the land (I) |
| 4 | **Horn and Hold** in the hall (act2 3.3): three rounds, a boast between each | Beornoth's hall | D 2 | 2 | 3 rounds × 25 s of mini-game + ~110 words of boasts |
| 5 | **The wrestling bout** in the practice yard: best of three falls | practice yard | C 3 | 3 | 3 falls × 0.8 min × 1.25 = 3.0 (grapple, trip, throw verbs from the combat doc's unarmed set) |
| 6 | Beornoth's verdict; win: he gives his hand; lose: he gives his respect | practice yard | K 1, D 2 | 3 | cutscene 60 s + ~250 words: the thegn tells you what he lost at Ashby if you won |
| | **Total** | | **E 4, C 3, D 5, K 1, I 1** | **14** | win and lose are the same length |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| The race line (step 3) | ordinary ×2 | the ford / the bridge; the water-meadow / the road | a good read wins the race against Beornoth's scripted time | — |
| Boasts (step 4) | ordinary ×2 | in English / in Norse | Norse: `Army +2` and a hall laugh | — |
| **Result** | — (skill) | win 2 of 3 / lose | win: `Crown +10` (bible C14), `sq_wager_won`; lose: `Crown +5` | Ch 8 cover; Ch 9 R3, his shield, the bribe loan; Ch 10 companion; Beornoth in every later battle (bible); Ch 13 "Hold!"; Ch 15 |

**Rewards.** XP 30. Win: **1 bonus skill point** ("Thegn's grip", Thegn tree). Win or lose:
Beornoth's spare spangenhelm (light helm, cosmetic). Accessibility: each contest has an assisted
mode (act2 3.3) and a failed contest can be retried once at the table.

### 5.3 SQ9 The Danish Hostages (`sq_hostages`) — 11 min (E 2, C 2, D 5, K 1, I 1)

| Item | Value |
|---|---|
| Window | Ch 6 after beat 3 (at once if `a2_lodging = hostages`), to the Witan door. Unfinished counts as `sq_hostages_ignored` |
| Giver | **Tosti** (`tosti`) asking if you have killed anyone today; or Beornoth's bark "Heahmund's beating those Danish boys again" |
| Unlock | Ch 6 beat 3 |
| Places | `cyneburh_hostages_house`; `cyneburh_market` (where the King's bread is sold); the back lanes; `cyneburh_kings_hall` (report route) |
| People | Tosti and **Bersi** (`bersi`); **Heahmund** (`heahmund_reeve`); his two men; Eadric (report) |
| Take-up | 50% → typical 6 min |
| Two bloods | Two Danish boys held by Saxons, as a Saxon boy was once held by Danes. If you refused baptism (`a2_baptism_refused`), the bishop baptised Bersi in your place: "They put me in the river because you wouldn't go." |

**Summary.** Heahmund is starving and beating the hostages and selling the King's bread. Catch him
in the act, then protect the boys openly, report him to the King, or walk away.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | Tosti's question, or Beornoth's bark and the walk over | hostages' house | D 1 | 1 | ~130 words |
| 2 | The boys: the bruises; Tosti's carved ship; Bersi's silence (and his grudge line if `a2_baptism_refused`) | hostages' house | D 1 | 1 | ~130 words |
| 3 | Watch the house that night from the loft opposite; find the proof: the King's bread tally against what the boys are given, and the bread on a market stall at dawn | lane, loft, market | E 1, I 1 | 2 | 1 tally comparison + 1 market find; ~150 m |
| 4 | Heahmund at the woodpile with his stick raised over Bersi: the choice | hostages' yard | D 1 | 1 | key choice 30 s + ~60 words |
| 5 | The fight: protect: Heahmund's two men in the yard; report: they try to stop you reaching the hall with the tally; ignore: they warn you off in the back lane anyway ("A Dane who saw is a Dane who talks") | yard / lanes | C 2 | 2 | skirmish of 3 (1.6 × 1.25) |
| 6 | Outcome: the boys asleep under your cloak / Heahmund led out before Eadric / Bersi watching you from the window as you walk away | house / hall | K 1 | 1 | 60 s |
| 7 | Tosti and Bersi after (protect, report) or Tosti alone asking why (ignore); walk back | house | D 2, E 1 | 3 | ~250 words |
| | **Total** | | **E 2, C 2, D 5, K 1, I 1** | **11** | the three outcomes are the same length |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **Heahmund** (step 4) | **key** | Protect them openly / Report him to the King / Walk away | protect: `Kin +15`, `Army +10`, `Crown −10`, `sq_hostages_protected`; report: `Crown +5`, `Kin +5`, `sq_hostages_reported`; walk away: `sq_hostages_ignored` | Ch 10: palisade gap (protected) or Bersi points you out (+2 enemies, ignored) (act2 8.5); Ch 11: Bersi spies for Hrolf (ignored; act3 `a3_bersi_fate`); Tosti as truce messenger (act3) |

**Rewards.** XP 20. Protect: Tosti gives you his carved wooden ship (keepsake; it is on the sill
again at Haldwick in the Hall ending if Tosti lives).

### 5.4 SQ10 Letters for Leofrun (`sq_letters`, companion quest: Leofrun) — 20 min (E 4, S 2, D 10, K 2, I 2)

| Item | Value |
|---|---|
| Window | Ch 7 after beat 3, to the Ch 10 feast (meeting 4 can be played at the feast) |
| Giver | a letter left at your lodging by **Leofrun**'s (`leofrun`) maid |
| Unlock | `a2_met_leofrun` (Ch 7 beat 3) |
| Places | `cyneburh_minster` herb garth; the river meadow outside the south gate; `cyneburh_guest_hall` (her bower, Osric's lodging); the King's hall at the Christmas court or the Twelfth Night feast |
| People | Leofrun; her maid; **Mother Hunig** (Act II market herb-wife) who passes the herb-code letters; **Cynewald** (`cynewald_steward`) and Osric's men (meeting 3) |
| Take-up | 85% → typical 17 min |
| Two bloods | She was raised a Saxon lady by the man who sold her family to the Danes; he was raised a Dane by the man who took the silver. Each meeting she tests him with a question only her brother could answer. His answers come from Haldwick memories, which he finds in both lives. |

**Summary.** Four secret meetings with a sister who does not remember him. Each meeting has a
**memory question**: a correct answer raises `bond.leofrun` by 1. At meeting 3 he can tell her the
truth about Osric: with bond 3 or more she becomes his agent in Osric's household; below 3 she tells
Osric. Meeting 4 is her gift of their mother's brooch.

| # | Meeting and step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| M1 | **The herb garth, by day.** Carry a basket as cover past the scriptorium; she opens with "Who taught you to call me that?" if `a2_leofrun_promise_kept`. Memory question 1 | herb garth | E 1, D 2.5 | 3.5 | ~250 m at a walk; ~260 words + 1 question (30 s) |
| M2 | **Her 20th birthday, 20 September, the river meadow.** Her letter is in herb-code (rue, sage, heartsease): decode the place and time. Memory question 2. She lets her veil down in the meadow wind | river meadow | E 1, I 1, D 2.5, K 1 | 5.5 | letter ~60 words read + 4 herb tokens to match; ~260 words; 60 s cutscene |
| M3 | **Her bower at night**, past Cynewald's men in the guest-hall yard; the candle in the third window is the sign. Memory question 3; **the truth** | guest-hall | E 1, I 1, S 2, D 3 | 7 | short stealth 1.7 × 1.2 = 2.0; window sign puzzle 1 min; ~320 words + key choice 30 s |
| M4 | **The last meeting**: at the Christmas court (Ch 9 days 1–2) or at the hearth of the Twelfth Night feast (Ch 10 beat 1). Memory question 4; the brooch | King's hall | E 1, D 2, K 1 | 4 | ~200 m through the crowded hall avoiding Osric's eye; ~250 words; 60 s cutscene |
| | **Total** | | **E 4, S 2, D 10, K 2, I 2** | **20** | one route; the truth choice changes later chapters, not length |

**The memory questions.** Each question shows one answer per memory or Prologue flag the player
has that fits, plus one plain answer that is always available and never correct. A fitting answer
raises `bond.leofrun` by 1 (once per meeting). Every question accepts at least one Act I or
Prologue source, so a player who found no Act II memories can still succeed.

| Q | Her question | Accepted answers (flag) |
|---|---|---|
| 1 (M1) | "Tell me one thing only my brother could know." | the white dog's ears (`a2_memory_7`); the trick you taught Hwita (`pro_hwita_trick`); Cenwulf's stories of the hall (`ch3_memory_board_complete`, memory #1) |
| 2 (M2) | "What did our mother sing?" | she sang flat to make Father laugh (`a2_memory_8`); the Haldwick fishing song (`sq_thrall_memory`, memory #3) |
| 3 (M3) | "Where were you when the hall burned?" | under the table, then the kitchen-passage door (`sq_cliffs_memory`, memory #2); the honey-cake tunnel (`a2_memory_9`); the postern (`pro_postern_hwita` / `pro_postern_ran` / `pro_postern_screamed`) |
| 4 (M4) | "What did Father leave behind him?" | his tafl cheating (`a2_memory_10`); the height marks on the door (`a2_memory_11`); the boar-on-a-ship banner (`hub_s_memory_banner`, memory #5); skimming stones at the harbour (`hub_w_memory_harbour`, memory #6); Osric's penny (`a2_memory_12`, she flinches: correct, and `Name +1`); the honey cake and the bishop (`sq_hoard_memory`, memory #4) |

**Bond arithmetic (audit pass 2, F07).** At the start of Act II `bond.leofrun` is set to
**min(Act I value, 2)** (story bible C17, act2 1.4): Act I's five Prologue sources could otherwise
carry it to 5 before she is met. Ch 7 then adds the canon +1 (`a2_met_leofrun`) and +1 if
`a2_leofrun_promise_kept`, but the value going into SQ10 is capped at 2 as well, so SQ10 always
starts at 1 or 2. M1 and M2 can add 1 each, so 3 is reachable by M3 on every route (two correct
answers from 1, or one from 2) and 5 needs every memory right and the truth. Every change is
clamped 0–5.

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| Birthday gift (M2) | ordinary | a sprig of heartsease / a carved goose (if `sq_boar_rune_goose`) / nothing | `bond.leofrun +1` once if not already raised at M2 | M4 line |
| **The truth** (M3) | **key** | Tell her about Osric now / "Not yet." | now, bond ≥ 3: `sq_letters_told_truth`, `sq_letters_agent`; now, bond < 3: `sq_letters_told_truth`, `sq_letters_betrayed`; not yet: none (she can be told in Act III: `a3_told_leofrun_truth`) | Ch 9: her help (agent) or +2 guards (betrayed); Ch 10 lines; Ch 12 warning (`a3_leofrun_warning`); `a4_leofrun_knows_truth` |
| The brooch (M4) | — | (given if `bond.leofrun` ≥ 3) | `mother_brooch` | Epilogue; Ch 16 |

**Rewards.** XP 40. `mother_brooch` (keepsake; at Ch 16 dawn, if you hold it, Leofrun pins it on
your cloak). If `sq_letters_betrayed`, M4 is cold ("My uncle says you are a Danish liar. I came to
see your face when you lie.") and the brooch is given only if bond is 3 or more after M4.

### 5.5 SQ11 The Hermit Priest (`sq_hermit`) — 16 min (E 4, C 3, D 6, K 1, I 2)

| Item | Value |
|---|---|
| Window | end of Ch 7, to the Witan door |
| Giver | whoever tells you of Ealhstan (act2 5.10): **Wynstan** reading the scribe's mark on the charter; or **Cenwulf** (if at court) remembering "the priest-scribe who ran south"; or Leofrun's first letter ("Father Ealhstan, who taught me letters") |
| Unlock | end of Ch 7 |
| Places | `selwood_forest`: charcoal-burners' clearing, the wine-carter's track, the hermit's spring, the hermitage |
| People | **Father Ealhstan** (`ealhstan`); the companion who told you (walk-and-talk); a wolf pack |
| Take-up | 65% → typical 10 min |
| Two bloods | Ealhstan wrote, in Latin, the charter by which a Saxon lord paid Danes to murder his brother. He asks the man the Danes raised to hear his confession. "God doesn't mind what tongue a confession is heard in. I've checked." |

**Summary.** Find the drunk hermit in Selwood, past the wolves, and bring him to court as a witness:
sober him up and help him confess (Oath-Token #3), or threaten him into testifying.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | How you hear of him; the companion's account | minster | D 1 | 1 | ~130 words |
| 2 | Ride west to Selwood with that companion (travel cut, then the forest road) | → `selwood_forest` | E 1.5 | 1.5 | travel cut (0, F9) + ~300 m of forest road at 3.5 m/s with walk-and-talk (~90 s) |
| 3 | Find the hermitage: crosses cut in the bark, the wine-carter's wheel ruts, the charcoal-burners' word | forest | I 1.5, E 1 | 2.5 | 3 signs; ~300 m on foot |
| 4 | Wolves at the hermit's spring | the spring | C 3 | 3 | skirmish of 4 wolves (2.4 × 1.25 = 3.0) |
| 5 | Ealhstan, drunk: the charter; "I held the wax." | hermitage | D 2 | 2 | ~250 words |
| 6 | The choice | hermitage | D 0.5 | 0.5 | key choice 30 s |
| **Sober route** | | | | | |
| 7s | The night: find his three hidden wine-skins and pour them into the spring; hear his confession | hermitage | I 0.5, D 2 | 2.5 | 3 hiding places; ~250 words |
| 8s | Dawn: he washes in the spring | spring | K 1 | 1 | 60 s |
| 9s | Walk him back to the forest edge and the horses | forest | E 1.5, D 0.5 | 2 | walk-and-talk at his pace |
| | **Sober total** | | **E 4, C 3, D 6, K 1, I 2** | **16** | |
| **Threaten route** | | | | | |
| 7t | The knife; he agrees, shaking | hermitage | D 1.5 | 1.5 | ~190 words |
| 8t | In the night he bolts. Follow his trail of spilled wine through the trees | forest | I 0.5, E 1 | 1.5 | ~250 m |
| 9t | Caught at the forest edge, weeping | forest edge | K 1 | 1 | 60 s |
| 10t | Back to the horses: Ealhstan asks whether God hears a confession made at knife-point; the companion answers | forest | D 0.5 | 0.5 | ~60 words (F9: the empty return became a line) |
| | **Threaten total** | | **E 3.5, C 3, D 5.5, K 1, I 2** | **15** | −6% |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **Ealhstan** (step 6) | **key** | Sober him up and hear his confession / Threaten him | sober: `Church +15`, `oath +1`, `sq_hermit_sobered`; threaten: `Church −5`, `sq_hermit_threatened` | Ch 9 witness (strong or shaky, act2 7.5); Ealhstan drinks himself to death in 884 if threatened (bible); Act IV: he stands with the old men at the postern (sobered) |

**Rewards.** XP 30. Both routes make Ealhstan available as the Ch 9 witness.

### 5.6 SQ12 The Border Court (`sq_border`) — 13 min (E 2, D 6, K 1, I 4)

| Item | Value |
|---|---|
| Window | after Ch 8 (`cs_ch08_return`), to the Witan door |
| Giver | **Eadric** (`eadric`): "You talk to both sides. Go and listen to both sides." |
| Unlock | after Ch 8 |
| Places | `thornford` (the moot oak, the disputed strip by the ford, the boundary stones, the reeve's hut); reached from the East Gate road |
| People | **Ceolmund** (`ceolmund`, Saxon farmer) and **Gunnar** (`gunnar_settler`, Danish settler); witnesses **Herewulf** the swineherd (Saxon) and **Hroald** the ploughman (Danish) (**NEW** minor characters); **Eanred**, the reeve's clerk (**NEW**) |
| Take-up | 50% → typical 7 min |
| Two bloods | A village of both peoples asks the King's voice, a Dane-raised Saxon, to judge between them. Every word is translated, and both men are partly right and partly lying. |

**Summary.** Ceolmund says the strip by the ford was his father's; Gunnar says the King's peace gave
it to him. The investigation shows that both cheated: Gunnar moved a boundary stone twenty paces at
night, and Ceolmund paid the clerk to recut the tax tally. The old land-bounds split the strip.

| # | Step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| 1 | Ride to Thornford (travel cut and the last 300 m) | → `thornford` | E 1 | 1 | travel cut (0, F9) + the last 300 m at 3.5 m/s (~85 s), rounded to 1 |
| 2 | The moot under the oak: both men speak; you translate (True / Kind / Hard, act2 3.3) | moot oak | D 2 | 2 | ~200 words + 2 translation choices |
| 3 | Clue: the boundary stone with fresh soil at its foot | the strip | I 1 | 1 | — |
| 4 | Clue: the two witnesses (Ask and Press on the tablet) | the fields | I 1, D 1 | 2 | ~130 words |
| 5 | Clue: the tax tally in the reeve's hut, its notches recut | reeve's hut | I 1 | 1 | — |
| 6 | Clue: the land-bounds in the minster book Wynstan copied for you: "from the old thorn to the ford", and the thorn's stump | strip, ford | I 1 | 1 | reading ~40 words + finding the stump |
| 7 | Walking between the places | Thornford | E 1 | 1 | ~250 m in total |
| 8 | The verdict before the village | moot oak | D 2 | 2 | key choice 30 s + ~190 words |
| 9 | The stones reset / the strip given / the strip split | the strip | K 1 | 1 | 60 s |
| 10 | After: the two men share ale, or one spits | moot oak | D 1 | 1 | ~130 words |
| | **Total** | | **E 2, D 6, K 1, I 4** | **13** | the same for all verdicts |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **The verdict** (step 8) | **key** | For the Saxon / For the Dane / Split it (needs the deductions "both cheated" and "the old bounds") | Saxon: `Crown +10`, `Army −10`, `sq_border_saxon`; Dane: `Army +10`, `Crown −10`, `sq_border_dane`; split: `Folk +10` (bible C15), `sq_border_split` | Epilogue card (Thornford); Ch 13: if split, Thornford sends 10 men of both peoples to Whitestone (one bark) |
| Eanred the clerk | ordinary | expose him to the King's reeve / let it pass | `Crown +2` / none | — |

**Rewards.** XP 25. Split: Gunnar and Ceolmund each give you a judge's fee of 5 silver.

---

## 6. Act II activities (B1–B4)

### 6.1 B1 Court conversations — 14 min (D 13, K 1)

Already specified in `act2-missions.md` 9.3; summarised here with rules and rewards.

| Item | Value |
|---|---|
| Instances | 8 talks: two per window (after Ch 6, after Ch 7, after Ch 8), plus talks 7 and 8 (audit pass 2, F2), open from Ch 6 |
| Rules | Each is offered at a fixed place and time of day (evening audiences in the King's hall; Wynstan in the scriptorium; Beornoth in his hall; Leofrun in the herb garth). If `a2_eydis_captured`, the two cell visits replace talks 4 and 6 (10.5 min) |
| Take-up | 60% → typical 8 min |

| # | With | Min | Type | Subject | Effect |
|---|---|---|---|---|---|
| 1 | Eadric (audience 1) | 2 | D 2 | "Why did you come back at Ashby?" | `Crown +2` unless you lie and he can see it |
| 2 | Wynstan | 1.5 | D 1.5 | his chronicle; what to call you in it | `trust.wynstan +1` if you let him choose |
| 3 | Eadric (audience 2) | 2 | D 2 | Osric's chalice; his doubts about his ealdormen | `Crown +2` |
| 4 | Beornoth | 1.5 | D 1.5 | the men he lost at Ashby, by name | `Crown +2` |
| 5 | Eadric (audience 3) with the private-chapel cutscene (he prays in Norse, badly, for the hostages) | 2 | D 1, K 1 | Eydis and the King's test | `Crown +3` |
| 6 | Leofrun in the herb garth (if `a2_met_leofrun`) | 1 | D 1 | Wilfrith; whether she wants the marriage | `bond.leofrun +1` |
| 7 (**NEW**, F2) | Cuthwine at the south gate (if `ch5_spared_scout`) / Saebald | 2 | D 2 | the Ashby night from the Saxon side of the river, the longer talk that act2 Ch 6 beat 2's short meeting only opens (~250 words: who carried the Dane up the bank, what the thegns said, the King's first question) | `Crown +2` if you ask after the men who fell; `ch5_spoke_across_river`: Saebald does the voice |
| 8 (**NEW**, F2) | Abbess Hereswith in the infirmary garden | 2 | D 2 | the Ch 6 infirmary lines trimmed for the beat-8 minute (her years at Haldwick's sister-house, Osric's gifts, what wolfsbane does; ~250 words) | `Church +2`; sets up the Ch 7 poison deduction (one extra card, *Hereswith's herbal*) |
| | **Total** | **14** | **D 13, K 1** | | XP 2 per minute |

### 6.2 B2 Tafl at the King's table — 5 min (I 4, D 1)

| Item | Value |
|---|---|
| Instances | 2 games (after Ch 7 beat 9) in the King's bower |
| Rules | as A3 (9 × 9, from a set position, ~2 min each). Eadric always plays the attackers. If you won A3 game 3 (`hub_tafl_hint_3`), you know Sigtrygg's corner-run and game 2 starts one move better |
| Take-up | 40% → typical 2 min |
| Two bloods | Eadric learned tafl from a Danish hostage; you learned it from a Danish jarl. Two Saxons playing a Danish game, each with a Dane's lessons. |

| Game | Flag (bible) | Type | Min | Result |
|---|---|---|---|---|
| 1 | `a2_tafl_1` | I 2, D 0.5 | 2.5 | `Crown +1`; Eadric on the hostage who taught him |
| 2 | `a2_tafl_2` | I 2, D 0.5 | 2.5 | win: `Crown +2` and Eadric's Ch 10 line ("You play like a hostage: always looking for the edge of the board."); lose: `Crown +1` |
| **Total** | | **I 4, D 1** | **5** | XP 5 per game |

### 6.3 B3 Defend the Somerset farms — 8 min (E 2, C 5, D 1)

| Item | Value |
|---|---|
| Instances | 2 raider incursions near `brueford` (after Ch 8) |
| Rules | A farmer comes to the East Gate with news; a travel cut to the farm, then the defence. No respawns |
| Take-up | 40% → typical 3 min |
| Two bloods | The raiders are Eydis's people. One of them knows you: "Eydis's brother, fighting for the Saxon king?" |

| Raid | Flag (bible) | What happens | Type | Min | Effects |
|---|---|---|---|---|---|
| #1 Wulfhild's farm (**NEW** name) | `a2_farm_raid_1` | six raiders at the byre; the family in the loft | E 1, C 2.5, D 0.5 | 4 | large skirmish 2.0 × 1.25; `Folk +2` (bible C15) |
| #2 The mill on the Parrett | `a2_farm_raid_2` | raiders loading the miller's grain onto a boat; a young raider recognises you | E 1, C 2.5, D 0.5 | 4 | `Folk +2`; ordinary choice: let the young raider go with a message for Eydis (`a2_farm_raider_message`, **NEW**; `Kin +2`; Ch 9 Eydis: "Your message came.") / hand him to the reeve (`Crown +2`) |
| **Total** | | | **E 2, C 5, D 1** | **8** | XP 8 per raid |

### 6.4 B4 Reading lessons and Haldwick memories — 5 min (E 2, I 2, D 1)

| Item | Value |
|---|---|
| Instances | 2 reading lessons with Wynstan + 6 memory objects (#7–#12, act2 9.4) |
| Rules | A memory object glints faintly when within 8 m (no map markers: they are found, not collected). Examining one plays a 15–20 s desaturated memory of Haldwick, sets its flag, and adds `memories +1` |
| Take-up | 40% → typical 2 min |

| Part | Where | Type | Min | Flag | Payoff |
|---|---|---|---|---|---|
| Reading lessons 1–2 | scriptorium | D 1 | 1 | `a2_reading_lessons` (**NEW**, set after lesson 2) | Ch 9: you can read Osric's ring yourself (act2: "Wynstan reads the ring unless you can") |
| #7 the white bitch under a stall | market | E 0.33, I 0.33 | 0.66 | `a2_memory_7` (**NEW**) | SQ10 question 1 |
| #8 St Mary's bell at the hour | minster tower | E 0.33, I 0.33 | 0.66 | `a2_memory_8` (**NEW**) | SQ10 question 2 |
| #9 the drain grating | herb garth | E 0.34, I 0.34 | 0.68 | `a2_memory_9` (**NEW**) | opens the minster drain (Ch 10 Wynstan route); SQ10 question 3 |
| #10 the tafl board | King's bower | E 0.33, I 0.33 | 0.66 | `a2_memory_10` (**NEW**) | SQ10 question 4 |
| #11 the door-posts | Beornoth's hall | E 0.33, I 0.33 | 0.66 | `a2_memory_11` (**NEW**) | SQ10 question 4 |
| #12 the boar-penny in the tannery mud | Tanners' lane | E 0.34, I 0.34 | 0.68 | `a2_memory_12` (**NEW**) | SQ10 question 4 |
| **Total** | | **E 2, I 2, D 1** | **5** | | XP 1 per memory, 2 per lesson |

---
## 7. Act III side quests (SQ13–SQ18)

`act3-missions.md` section 7 already gives the beats of SQ13–SQ18 and C1–C4. This section puts them
in the shared template, adds rewards and follow-ups, and keeps every minute, flag and effect
unchanged. Where the two documents differ, act3 wins for the beats and this document wins for
rewards (section 1.2).

### 7.1 SQ13 The Ferryman's Toll (`sq_ferry`) — 13 min (E 3, C 3, D 5, K 1, I 1)

| Item | Value |
|---|---|
| Window | after Ch 11 (frozen and thaw) to the march (Ch 13) |
| Giver | **Beornoth** at the war-tent: "Three of the King's messengers turned back at the Crossings this week. One came back without his boots." |
| Unlock | after Ch 11 |
| Places | `fen_crossings` (the old causeway, the toll-rope hung with cattle skulls, the toll fire, the reeds) |
| People | **Wulfmaer** (`wulfmaer`) if `spared_saxon_boy` (`sq_ferry_wulfmaer`); otherwise **Black Ceadda** (`ceadda_black`); the outlaws; a Danish sledge patrol or boat |
| Take-up | 70% → typical 9 min |
| Two bloods | Wulfmaer is the Saxon boy a 16-year-old Ulfr spared in the 875 raid. He has waited nine years to ask what the Dane wanted for his life. Now Ulfr comes as the Saxon king's man. |

**Summary.** Outlaws hold the fen crossings against the King's men because the King's reeves hanged
or fined them. Recruit them with the promise of pardons, or destroy them.

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Beornoth's ask | Hartsey war-tent | D 1 | 1 | ~100 words |
| 2 | The toll-rope at the Crossings reach | Crossings reach landing stage → the causeway | E 2 | 2 | fast travel to the Crossings reach stage (0 min; act3 2.4, A3-32); then ~300 m of broken causeway at jog 3.5 m/s ≈ 1.4 min + the toll-rope beat (cattle skulls, one with a carved tally "Eanred, fined two cows", a lookout boy who runs ahead) ≈ 0.5 → 2 |
| 3 | The leader at the toll fire | toll fire | D 2 | 2 | ~250 words |
| 4 | The outlaws' tally-stick of men hanged or fined by the King's reeves | toll fire | I 1 | 1 | the clue that makes pardons a real offer |
| 5 | The choice | toll fire | D 2 | 2 | key choice + ~190 words |
| 6 | Recruit: "Show us": fight the Danish patrol that comes for the toll, beside the outlaws. Destroy: fight the outlaws in the reeds | crossings | C 3 | 3 | skirmish 2.4 × 1.25 = 3.0 |
| 7 | Outcome; the walk back across the causeway; the Crossings ferry stage unlocks | crossings | K 1, E 1 | 2 | cutscene 60 s; 150 m of causeway with the leader naming the hanged men (recruit) or Beornoth's sergeant counting skulls into a sack (destroy), ~60 words, cut by a fade at the stage ≈ 1; home by fast travel (0) |
| | **Total** | | **E 3, C 3, D 5, K 1, I 1** | **13** | both routes the same length |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **The outlaws** | **key** | Recruit them (pardons in the King's name) / Destroy them | recruit: `Folk +10` (bible C15), `Crown −5` (`Crown +0` with Wulfmaer), `sq_ferry_recruited`; destroy: `Crown +10`, `Folk −15`, `sq_ferry_destroyed` | Ch 13 outlaw volley and the Hidden bows trick; Act IV troops (act3 8); D1 talk 8 (Wulfmaer) |

**Rewards.** XP 25. Recruit: Wulfmaer's reed-cloak (stealth: −15% noise in reeds and heather;
works in the Act IV moor too). Destroy: the outlaws' toll-box (30 silver).

### 7.2 SQ14 Fever in the Fens (`sq_fever`, companion quest: Wynstan) — 16 min (E 3, C 2, S 5, D 4, K 1, I 1)

| Item | Value |
|---|---|
| Window | two days after Ch 11; **deadline: Ch 12 starts** (war-board: "The fever will not wait for Sigtrygg.") |
| Giver | **Wynstan** (`wynstan`) and **Abbess Hereswith** (`hereswith`) at the infirmary |
| Unlock | Ch 11 done |
| Places | `hartsey_camp` infirmary; `holm_island` (the walled herb garden of a ruined priory cell) |
| People | Wynstan; Hereswith; **Bard of Holm** (`bard_of_holm`); a Saxon thrall-woman in the garden; Bard's best wrestler (trade route) |
| Take-up | 80% → typical 13 min |
| Two bloods | The herbs were planted by Saxon monks and are now held by Danes. To get them by day Aldric must pass as Ulfr among the people who raised him, for the sake of a Saxon king's sick men. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | The infirmary: eleven men shaking | infirmary | D 1 | 1 | ~130 words |
| 2 | Read the symptoms against Hereswith's herbal | infirmary | I 1 | 1 | 3 cards |
| 3 | Holm Reach to the priory wall; the thrall-woman's signal | Holm Reach landing stage → the wall | E 2 | 2 | fast travel to Holm Reach (0 min); ~300 m through the reed-bed at ~3 m/s ≈ 1.7 min + watching her rushlight signal twice ≈ 0.3 → 2 |
| 4a | **Steal** by night: over the wall; the thrall-woman shows the horehound (free her: `Folk +5`); the guards catch you at the boat | Holm | S 5, D 1, C 2 | 8 | medium-long stealth 4.2 × 1.2 = 5.0; skirmish of 2 (1.6 × 1.25) |
| 4b | **Trade** by day: pass as Ulfr with Bard (3 bluff checks; Army ≥ 10: +20%); walk the island under watch; Bard's price: a wrestling bout with his best man | Holm | D 3, S 2, C 2 | 7 | social stealth 1.7 × 1.2 = 2.0; bout 1.5 × 1.4 = 2.1 |
| 5 | Back at the infirmary; Wynstan makes the draught | infirmary | D 2 | 2 | ~250 words; the wooden cross if `trust.wynstan` ≥ 4 |
| 6 | The camp recovers | Hartsey | K 1, E 1 | 2 | cutscene 60 s; walk the infirmary's two rows with Hereswith: three men you stood beside thank you, ~60 words ≈ 1 |
| | **Total (steal)** | | **E 3, C 2, S 5, D 4, K 1, I 1** | **16** | trade route E 3, C 2, S 2, D 6, K 1, I 1 = **15** (−6%) |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **How** | **key** | Steal them / Trade for them / Refuse ("Let them pray.") | steal: `Church +15`, `Folk +10` (bible C15), `sq_fever_stolen`; trade: `Church +10`, `Army +5`, `sq_fever_traded`; refuse or deadline passes: `sq_fever_failed`, `a3_wynstan_faith_broken`, `trust.wynstan −2` | A3-6 Wynstan leave check; Ch 13 relics; Act IV Wynstan; endings |
| The thrall-woman (4a) | ordinary | take her with you / leave her | `Folk +5`, `sq_fever_thrall_freed` (**NEW**) / none | C4 talk 2 (Mildgyth: "the woman from Holm is cooking for us now") |

**Rewards.** XP 30 (steal or trade). **1 bonus skill point** ("Physician's hand", any tree).
`wooden_cross` (relic: +10 max stamina) if `trust.wynstan` ≥ 4. Failed: no XP.

### 7.3 SQ15 Eydis's Choice (`sq_eydis`, companion quest: Eydis) — 14 min (E 2, C 3, S 3, D 5, K 1)

| Item | Value |
|---|---|
| Window | after Ch 12, in the thaw, to the march |
| Giver | a message tied with red cloth from Eydis's shield-strap, brought by **Kolbeinn** (`kolbeinn`) (or a fen-boy) |
| Unlock | Kin ≥ 10 (A3-16); not on the kill path |
| Places | a burned church at the fen edge, 300 m from the `danish_winter_camp` pickets |
| People | Eydis; Hrolf's men who followed her; the pickets |
| Take-up | 54% (60% × 90%) → typical 8 min |
| Two bloods | She meets him in a burned Saxon church, a Dane who has stopped believing in a Danish war, asking her Saxon brother to take her in. If she stays as his spy, she must pretend to hunt him. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | The message: "The burned church. Moonrise. Come alone, little brother." | Hartsey | D 1 | 1 | — |
| 2 | Fog at the deep-fen edge | deep-fen edge landing stage → the church | E 2 | 2 | fast travel (0 min); ~300 m on foot in fog along a drowned hedge-line at ~2.5 m/s = 2 min: Kolbeinn's bone whistle, a sunk picket-boat with Hrolf's raven on the bow and a red strip of Eydis's shield-cloth on its oar |
| 3 | Past the Danish pickets (Army ≥ 10: one picket can be bluffed) | fen edge | S 3 | 3 | medium stealth 2.5 × 1.2 |
| 4 | The burned church: Eydis on Grim, Hrolf and the truce; the choice. If `a2_eydis_captured`, she opens angry and the choice needs one more line of persuasion (no extra minutes: it replaces her Ashby line) | church | D 3 | 3 | ~320 words + key choice |
| 5 | The way out: desert: fight Hrolf's men at the church door together; spy: the pickets catch you and she "misses" you twice | church, pickets | C 3 | 3 | skirmish 2.4 × 1.25 = 3.0 |
| 6 | Epilogue: she walks into Hartsey / her first message on bark | Hartsey | D 1, K 1 | 2 | home by fast travel (0) |
| | **Total** | | **E 2, C 3, S 3, D 5, K 1** | **14** | both choices the same length |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **Eydis** | **key** | Help her desert / Ask her to stay as your spy | desert: `Kin +20`, `Army −20`, `sq_eydis_deserted` (she and 30 of her crew join); spy: `Kin +10`, `sq_eydis_spy` (she feeds you Hrolf's plan) | Ch 13 champion and plan; Act IV `a4_eydis_with_you`; Ch 15 Eydis duel only if Kin Hostile |

**Rewards.** XP 30. `bond.eydis +1`. `freyja_boar_charm` here if `eydis_romance` or
`bond.eydis` ≥ 4 and `sq_boar_charm_given` is not set.

### 7.4 SQ16 The Coin of Two Kings (`sq_coin`) — 15 min (E 3, C 2, D 4, K 1, I 5)

| Item | Value |
|---|---|
| Window | after Ch 11, to the march |
| Giver | a fyrdman at Hartsey whose pay-penny bends in his fingers |
| Unlock | after Ch 11 |
| Places | `stowmere_market`; the mint hidden in an eel-house on the causeway |
| People | **Wermund the Moneyer** (`wermund_moneyer`), Osric's agent; his Danish partner and guards |
| Take-up | 55% → typical 8 min |
| Two bloods | Wermund strikes false coin for both kings, and Osric's own pennies. The only quest that raises both Crown and Army: the cheat robs Dane and Saxon alike. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | The bent penny | Hartsey | D 1 | 1 | — |
| 2 | The market cross | Stowmere (fast travel, 0 min) | E 2 | 2 | overhear the moneyer's man warning a trader off Ricola's balance; follow him ~120 m through the stalls at walk with two stops ≈ 1.5 + ~40 words ≈ 2 |
| 3 | Weigh and compare coins: weight, ring, edge, the die flaw (a cracked letter); the `osric_penny` from Ch 12 has the same flaw | trader's balance | I 2 | 2 | 4 coins |
| 4 | Ask the traders who pays in that coin | market | D 1 | 1 | — |
| 5 | Trace the flaw to the mint; find the dies in an eel-trap | causeway | I 3 | 3 | route puzzle + hidden-object search |
| 6 | Wermund ("I cheat everyone equally."); the choice | eel-house | D 2 | 2 | key choice |
| 7 | The fight: his guards (expose) or his partner (take over) | eel-house | C 2 | 2 | skirmish 1.6 × 1.25 |
| 8 | Outcome; Wermund's ledger | eel-house | K 1, E 1 | 2 | cutscene 60 s; search the eel-house (three hiding places) for **Wermund's ledger**: "O. of H." pays for 2,000 pennies a month (journal entry read in Act IV) ≈ 1; home by fast travel (0) |
| | **Total** | | **E 3, C 2, D 4, K 1, I 5** | **15** | both routes the same |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **Wermund** | **key** | Expose the plot / Take over the operation | expose: `Crown +15`, `Army +10`, `sq_coin_exposed`; take over: `silver +120` (world-and-hubs 3.4 economy), `Folk −10`, `sq_coin_took_over`; at the Peace, if Folk < 10: `sq_coin_found_out`, `Crown −30` (A3-17) | Ch 13 Peace; Ch 16 Osric's lines (his false coin); Epilogue |

**Rewards.** XP 30. Expose: Wermund's true dies (keepsake; Eadric's Epilogue line).

### 7.5 SQ17 The Raven-Feeder (`sq_raven`) — 13 min (E 2, C 5, D 4, K 1, I 1)

| Item | Value |
|---|---|
| Window | after Ch 12, in the thaw, to the march |
| Giver | **Mildgyth** (`mildgyth`): an eel-man found dead with his mouth full of black feathers |
| Unlock | thaw |
| Places | `deep_fens` (fog, peat-mud, drowned trees, the mound) |
| People | **Thrand the Raven-Feeder** (`thrand`) |
| Take-up | 50% → typical 7 min |
| Two bloods | A Dane abandoned by Hrolf is killing Saxon fen-folk. Only Norse, and the names of his dead crew, can reach him. The Saxons fear him either way. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Mildgyth's ask | Hartsey | D 1 | 1 | — |
| 2 | The eel-man's punt | deep-fen edge landing stage → the drowned alder | E 2 | 2 | fast travel (0 min); ~300 m by punt in fog at 2.5 m/s = 2 min to the eel-man's punt, tied to a drowned alder: feathers on the thwart, a raven skull on the prow, Mildgyth's cousin keeping watch |
| 3 | The bones laid out as runes: "HROLF LEFT US" and eleven names | the mound | I 1 | 1 | opens the Norse talk |
| 4a | **Kill him**: fog boss; his last words; Mildgyth after | the mound | C 5, D 2 | 7 | boss 3.6 × 1.4 = 5.0 |
| 4b | **Talk him down in Norse** (needs step 3): fight until he is wounded, then three exchanges naming his crew | the mound | C 3.5, D 3.5 | 7 | phase 1 only 2.5 × 1.4 |
| 5 | Outcome and Mildgyth's word | Hartsey | K 1, D 1 | 2 | home by fast travel (0) |
| | **Total (kill)** | | **E 2, C 5, D 4, K 1, I 1** | **13** | talk route E 2, C 3.5, D 5.5, K 1, I 1 = **13** |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **Thrand** | **key** | Kill him / Talk him down | kill: `Folk +10` (bible C15), `Crown +5`, `sq_raven_killed`; talk: `Army +10`, `Folk −5`, `sq_raven_recruited` | Ch 13 wall (Berserk Charge, combat doc); Act IV troops; D1 talk 8; `a3_thrand_dead`, `a4_thrand_dead` |

**Rewards.** XP 25. Kill: his bear-claw necklace (keepsake). Recruit: Thrand as a shield-wall
companion with Berserk Charge.

### 7.6 SQ18 The Heron Gospel (`sq_gospel`, companion quest: Wynstan) — 9 min (E 2, S 2, D 4, K 1)

| Item | Value |
|---|---|
| Window | after Ch 12, in the thaw, to the march |
| Giver | **Wynstan**, white-faced, back from Stowmere |
| Unlock | `monastery_burned` (story bible C3 renamed the quest) |
| Places | `stowmere_market` (Wigbert's table; a Danish jarl's wife's tent) |
| People | Wynstan; **Wigbert the Frisian** (`wigbert_frisian`) |
| Take-up | 32% (40% × 80%) → typical 3 min |
| Two bloods | The book Ulfr's raid burned (he thought) survives on a Frisian's table between a cooking pot and boots. He can buy back what his Danish crew stole, or steal it back from the Danes' market. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Wynstan's news | Hartsey | D 1 | 1 | — |
| 2 | Through the market with Wynstan | Stowmere (fast travel, 0 min) | E 2 | 2 | walk-and-talk about the night St Cuthred's library burned and the books he can still name, ~200 words ≈ 1.5 min with acting, over ~180 m at walk 1.5 m/s = 2 |
| 3 | Wigbert; Wynstan proves it by Brother Eadfrith's camel ("It looks like a dog in a hat.") | market | D 2 | 2 | — |
| 4a | **Buy** (90 silver): one leaf is missing, sold to a jarl's wife; lift it from her tent at night | tent | S 2 | 2 | short stealth 1.7 × 1.2 |
| 4b | **Steal** the book and slip away | market | S 2 | 2 | short stealth 1.7 × 1.2 |
| 5 | Wynstan with the book | Hartsey | D 1, K 1 | 2 | home by fast travel (0) |
| | **Total** | | **E 2, S 2, D 4, K 1** | **9** | both routes the same |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **The Gospel** | **key** | Buy it back (90 silver) / Steal it | buy: `Church +20`, `trust.wynstan` = 5, `sq_gospel_bought`; steal: `Church +10`, `Army −10`, `sq_gospel_stolen` | Ch 13 relics; Epilogue (the Gospel on the altar at Haldwick in the Lord ending) |

**Rewards.** XP 20. `heron_gospel_leaf` (relic: immune to fear effects) on both routes.

---

## 8. Act III activities (C1–C4)

Designed in `act3-missions.md` 7.7–7.10; summarised here with rules, instances and rewards.

| Code | Activity | Instances and rules | Type | All / typical | Rewards | Detail |
|---|---|---|---|---|---|---|
| C1 | Build the Fen Kingdom | 5 tasks of 2 min, one peg each on the camp board (`CampService`): the deserters (`a3_task_1`), Tidburh's arrows (`a3_task_2`), the infirmary roof (`a3_task_3`), the beacon willows (`a3_task_4`), the ice-fair bout with Big Sigewulf (`a3_task_5`). Both hub states | E 3, I 4, D 2, C 1 | 10 / 5 | each peg raises `a3_camp_strength` (Ch 13 order of battle); XP 4 each | act3 7.7 |
| C2 | Supply-boat raids and village defence | 3 authored: #1 the sledge train (frozen only), #2 the Gull Reach boat (thaw), #3 Ottersey (thaw). `AmbushPlanner` tricks | E 2, C 6, S 2 | 10 / 4 | Enemy Line Strength −3 each at Whitestone; Folk and Crown (act3); XP 6–7 each | act3 7.8 |
| C3 | Fowling and eel-traps | 2: eels under the ice with Mildgyth (frozen), fowling with Cudda (thaw); not offered if `a3_eel_payment = seized` until Folk is Trusted again | E 2, I 2 | 4 / 2 | `Folk +2` each; eel stew (Warmth); Mildgyth's two stories; XP 4 each | act3 7.9 |
| C4 | Fen campfire conversations | 10 talks of ~1 min at Hartsey (three frozen, seven thaw; talks 7–10 added in audit pass 2, F2), each with a version for each Sigtrygg outcome | D 10 | 10 / 6 | bond and trust changes (act3 7.10); XP 2 each | act3 7.10 |
| | **Total** | | **E 7, C 7, S 2, D 12, I 6** | **34 / 17** | | |

Two bloods in Act III's activities: the fen-folk are Saxons who hate both kings' reeves; Ottersey
(C2 #3) is a village of Saxon and Danish settler families, and the player chooses whose boat-shed to
save; C4 talks are where each companion reacts to what Ulfr did to the man who raised him.

---
## 9. Act IV side quests (SQ19–SQ21)

`act4-missions-and-endings.md` places these quests on the road hub (3.2–3.5), names what they
change in Ch 15–16 (2.2, 6.x) and links to a side-content section that was never written. This
section is that design. Every place, flag and effect below matches the act4 references; anything
new is marked **NEW**.

Hub travel (act4 3.4): canter 9 m/s; fast travel between muster points once found; road events
every 300–500 m so no ride is silent for more than 60 s. Travel minutes below assume the first
visit is ridden (with its road event) and later visits use fast travel.

### 9.1 SQ19 The Old Oaths (`sq_oaths`, companion quest: Cenwulf and the old men) — 28 min (E 8, C 6, D 9, K 3, I 2)

| Item | Value |
|---|---|
| Window | from the Tees (Ch 14 beat 3) to the war council's map table (Ch 14 beat 5) |
| Giver | the journal: the men Cenwulf named in Ch 3 if `ch3_asked_men` ("Wulfgar the Ox, Ecca and Ebba, old Beorhtel"); otherwise Wulfstan names them at the camp (act4 5.9) |
| Unlock | Ch 14 beat 3 (the Tees). Part D needs at least one retainer found |
| Places | Part A `twin_oaks_farm` and its moor fold; Part B `wearmouth_ferry`; Part C `haldwick_village` (Wulfgar's smithy); Part D `haldwick_siege_camp` |
| People | **Ecca and Ebba** (`ecca`, `ebba`); **Beorhtel** (`beorhtel`) and his grandson **Osgar** (**NEW** minor character, act4 A4-5's "Beorhtel's grandson"); **Wulfgar the Ox** (`wulfgar_ox`); **Beorn** the spared guide (act4 5.6); Cenwulf (`cenwulf_old`) or Wulfstan for the reunion |
| Take-up | 80% → typical 22 min |
| Two bloods | Eadwulf's last sworn men meet a man in Danish mail, leading Danes, who says he is their lord's son. Each asks for proof only Aldric could give, and each sees Ulfr first. |

**Summary.** Find three of your father's scattered retainers. Each needs proof of who you are and a
favour. Each one found is an Oath-Token and stands with you at Haldwick. Then they meet the other old
men at the camp. This quest decides whether the Postern route opens (Oath-Tokens 4+).

| # | Part and step | Where | Type | Min | Assumptions and notes |
|---|---|---|---|---|---|
| **A** | **Ecca and Ebba** | | | | |
| A1 | Ride upstream from the Tees crossing to Twin Oaks | Tees → `twin_oaks_farm` | E 1 | 1 | fast travel to the Tees, then ~550 m at a canter (60 s) with road event 3 already marking the fold |
| A2 | The twins at the gate under the two oaks, finishing each other's sentences. Half their flock was in Hrolf's pen at the Tees (freed in Ch 14); the rest are at the foragers' fold. Their test: "What did your father call our rams?" | farm gate | D 1.5 | 1.5 | ~190 words + ordinary choice (the Twelve Apostles / wrong answers); a wrong answer is forgiven once the flock is home |
| A3 | Read the foragers' trail onto the moor | moor | I 1 | 1 | 2 track readings |
| A4 | The fold: four of Hrolf's foragers | moor fold | C 2 | 2 | skirmish of 4 (1.6 × 1.25) |
| A5 | Herd the flock home on horseback with the twins (`RideController` herding) | moor → farm | E 1.5 | 1.5 | ~400 m at a trot, two strays |
| A6 | Their oath at the gate | farm gate | K 0.5, D 0.5 | 1 | 30 s + ~60 words |
| | Part A total | | E 2.5, C 2, D 2, K 0.5, I 1 | **8** | `sq_oaths_twins`, `oath +1`, `Folk +2` |
| **B** | **Beorhtel the ferryman** | | | | |
| B1 | Ride to the Wear-mouth | camp → `wearmouth_ferry` | E 1.5 | 1.5 | 1.7 km (act4 3.4: 3.1 min) on first visit, shortened by a fast-travel cut to Burnt Mill ford; road event 3 on the way |
| B2 | Hrolf's toll-men hold the raft and Beorhtel's hut on stilts; Osgar is tied to the rope-post | ferry | C 2 | 2 | skirmish of 4 (1.6 × 1.25) |
| B3 | Beorhtel, very old, weeps; he will not believe you: "Show me your hand." The scar Cenwulf gave you (`scar_given`), or answer his question: "What did your father keep on the hall door?" | Beorhtel's hut | I 0.5, D 1.5 | 2 | ordinary choice; ~190 words |
| B4 | The Lord's mail, Eadwulf's own, unwrapped from fleeces | hut | K 1 | 1 | 60 s |
| B5 | His oath; across the Wear on the raft (the ferry works again) | ferry | D 1, E 0.5 | 1.5 | ~130 words |
| | Part B total | | E 2, C 2, D 2.5, K 1, I 0.5 | **8** | `sq_oaths_beorhtel`, `oath +1`, `Folk +2`; Lord's mail (act4 A4-20); Wear-mouth fast travel |
| **C** | **Wulfgar the Ox** | | | | |
| C1 | Ride to the village edge, past Osric's riders (road event 6: avoid, bluff or fight, not counted) | camp → `haldwick_village` | E 1 | 1 | 1.2 km (2.2 min) shortened by the moor path; first sight of the walls up close |
| C2 | The village gate: **Beorn** waves you through if `a4_tees_guides = spared`; otherwise bluff in English as a horse-coper from Jorvik | village gate | D 1, I 0.5 | 1.5 | bluff: choose 2 details (the horseshoe mark, the buyer's name); Folk ≤ −40: the bluff needs Name ≥ +3, or the lane fight (C4) starts here instead |
| C3 | Walk the village to the smithy; the boar-on-a-ship cut into the anvil block | village | E 1 | 1 | ~150 m among fishermen and Osric's spearmen |
| C4 | Wulfgar: slow, deep: "I knew your father." He lifts the forge floor: the sword **Haldwick** | smithy | K 1, D 1.5 | 2.5 | 60 s + ~190 words |
| C5 | Ealdhun's men come early for their shod horses: a fight in the lane behind the smithy, Wulfgar with his hammer | lane | C 2 | 2 | skirmish of 4 (1.6 × 1.25) |
| | Part C total | | E 2, C 2, D 2.5, K 1, I 0.5 | **8** | `sq_oaths_wulfgar`, `oath +1`, `Folk +2`; `haldwick_sword` (`a4_haldwick_sword`) |
| **D** | **The old men at the camp** (needs 1+ retainer found) | | | | |
| D1 | Walk the fires with them: they look at Danes and Saxons sharing a camp | camp | E 1.5 | 1.5 | ~200 m at a walk, barks from both peoples |
| D2 | Cenwulf counts them: "We were twelve once." (Wulfstan hosts if Cenwulf is not in camp) | council-tent fire | D 2 | 2 | ~250 words; one line per retainer found |
| D3 | They drink from Eadwulf's old horn | fire | K 0.5 | 0.5 | 30 s |
| | Part D total | | E 1.5, D 2, K 0.5 | **4** | `sq_oaths_reunion` (**NEW**) |
| | **Total** | | **E 8, C 6, D 9, K 3, I 2** | **28** | parts can be done in any order |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| The twins' test (A2) | ordinary | "The Twelve Apostles. Judas was the black one." / other answers | right: `Name +1` / wrong: none (forgiven after A5) | Ch 15 Ebba's line |
| Beorhtel's proof (B3) | ordinary | show the scar (`scar_given`) / answer: the height marks (`a2_memory_11`) or the boar-on-a-ship banner (`hub_s_memory_banner`) / "I'm Ulfr. Take it or don't." | scar or a right answer: `Name +1` / "Ulfr": `Name −1`; he swears on every option ("Eadwulf's boy, whatever they call you.") | Ch 15 postern reunion line |
| The gate (C2) | ordinary | Beorn's wave / bluff / force | bluff: `Name +1`; force: the lane fight moves to the gate | Ch 15 barks (act4 5.12) |
| Keep the old men out of it (D2) | ordinary | "Stay in the camp." / "Stand with me." | stay: they do not fight in Ch 15 but the Oath-Tokens count; stand: they fight and can fall (act4 6.10 frontal) | Ch 15, Ch 16 Oath of Haldwick |

**Rewards.** XP 55 (A 15, B 15, C 15, D 10). Oath-Tokens up to 3; `Folk +2` each (bible C15). Lord's mail
(45% armour, act4 A4-20). Sword **Haldwick**. All three retainers found: **1 bonus skill point**
("Oath of the old men", Thegn tree). If `sq_oaths_wulfgar` is not set and Oath-Tokens reach 4,
act4 A4-5 applies (word carried to Wulfgar; the sword at dawn).

### 9.2 SQ20 Ships for Silver (`sq_ships`) — 12 min (E 2, C 2, D 6, K 1, I 1)

| Item | Value |
|---|---|
| Window | when the hub opens at the camp (Radbod's cog seen from the moor crest), to the map table. Not done by then: `sq_ships_sold_to_hrolf` |
| Giver | **Radbod the Frisian** (`radbod`) aboard his cog *Golden Hen* |
| Unlock | Ch 14 beat 4 |
| Places | `frisa_wic` (the strand of booths, the *Golden Hen*, Folkmar's winter pen) |
| People | Radbod; **Folkmar the Frisian** (`folkmar_frisian`) and his guards; Cenwulf (if `cenwulf_sold`); Gytha, Saewine and Wilgyth (if `sq_thrall_sold`); Hrolf's agent and his men |
| Take-up | 60% → typical 7 min |
| Two bloods | Radbod sat at the Haldwick feast in 867 and has sold ships to Hrolf since. He sells to Danes and Saxons alike, and so does his slave trade. Cenwulf, if you left him in Ch 3, was sold by the Dane you were. |

**Summary.** Hire Radbod's fleet for the sea route: outbid Hrolf, blackmail Radbod with his slave
ledger, or use the ledger to free Folkmar's thralls and sail without ships. Old debts wait in
Folkmar's pen.

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Ride to Frisa-wic over the Tyne bridge (road event 5, the toll-keeper), then walk the strand among the booths to the *Golden Hen*; if the Ch 3 tally card *Folkmar – Frisa-wic* is held (act1 change 22), Ulfr recognises Folkmar's booth by its sign | camp → `frisa_wic` | E 2 | 2 | fast travel to the Tyne bridge node (0), then 0.7 km canter ≈ 80 s + 40 s on foot (act4 9.2) |
| 2 | Radbod aboard the *Golden Hen*: haggling; he remembers Haldwick ("You had a penny from your uncle. I sold him the ring he wore.") if `pro_took_osric_penny` | the cog | D 2.5 | 2.5 | ~320 words |
| 3 | Look before you pay: the cogs' hulls (one is rotten) and, in a salt barrel, Radbod's slave ledger with Folkmar's cargo ("one old man, Northumbrian, 2 marks") | the strand, the cog | I 1 | 1 | 2 inspections |
| 4 | Folkmar's pen: who is in it | pen | D 1 | 1 | ~130 words: Cenwulf (bitter: "You left me on a jetty.") and/or Gytha's family, or strangers including a Haldwick fisher-boy |
| 5 | The choice | the cog | D 1 | 1 | key choice + ~60 words |
| 6 | The fight: outbid: Hrolf's agent's men try to fire the cog at night; blackmail: Radbod's mate and two crew draw when you name the ledger; free: Folkmar's guards | strand | C 2 | 2 | skirmish of 4 (1.6 × 1.25) |
| 7 | Outcome: the sails go up / the pen opens | strand | K 1 | 1 | 60 s |
| 8 | After: the watcher (blackmail) and Cenwulf's or Gytha's word | strand | D 1.5 | 1.5 | ~190 words |
| | **Total** | | **E 2, C 2, D 6, K 1, I 1** | **12** | all three routes the same length |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **The deal** (step 5) | **key** | Outbid Hrolf (120 silver) / Blackmail Radbod with the ledger / Use the ledger to free Folkmar's thralls (no ships) | outbid: `silver −120`, `sq_ships_outbid`; blackmail: `Folk +10`, `sq_ships_blackmail`; free: `Folk +5`, `Army −3`, `sq_ships_freed` (**NEW**) | Ch 15 sea route opens on outbid or blackmail (act4 A4-4); otherwise Radbod's cogs blockade the harbour (act4 2.2) |
| The watcher (step 8, blackmail) | ordinary | leave Kolbeinn (or Halli) aboard / trust him | watcher: none; trust: `sq_ships_betrayed` (act4 A4-18) | Ch 15: garrison Suspicious; `evt_radbod_turns` |
| Cenwulf (step 4, if `cenwulf_sold`) | — | (freed on every route: Radbod "throws in the old ones; they eat more than they fetch") | `sq_ships_cenwulf_found`, `oath +1` (late token), `trust.cenwulf` set to 1 and capped at 1 for the rest of the game | Ch 14 council (he can open the postern); Ch 16 |
| Gytha's family (step 4, if `sq_thrall_sold`) | — | (freed on every route, as above) | `sq_ships_gytha_freed` (**NEW**): Saewine guides the sea-cave as if `sq_thrall_helped`; Gytha never speaks to you | Ch 15 sea-cave guide; Epilogue harbour card |

**Rewards.** XP 25. Outbid or blackmail: Radbod's two cogs for the sea route. Free: the thanks of
Folkmar's thralls (two Haldwick fishermen join the harbour rising if Folk ≥ 75).

### 9.3 SQ21 Hrolf's Thrall (`sq_runaway`) — 11 min (E 2, C 4, S 1, D 3, K 1)

| Item | Value |
|---|---|
| Window | starts on the camp's **second night** (horns and dogs below Haldwick); open to the map table |
| Giver | **Kolbeinn** (or the camp sentry) wakes you: "They're hunting something in the gorse." |
| Unlock | second night at `haldwick_siege_camp` |
| Places | the gorse slope below Haldwick (the SQ21 marker on act4's map, 3.2), the beck |
| People | **Cola** (`cola_runaway`), a thrall escaped from Haldwick; Hrolf's huntsmen and hounds |
| Take-up | 60% → typical 7 min |
| Two bloods | Cola is a Saxon thrall of the Danes in the hall where Aldric was born. Saving him or using him is a choice between the people Haldwick enslaves and the war to take it back. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Woken: the horns, the dogs | camp | D 0.5 | 0.5 | ~60 words |
| 2 | Down to the gorse at a run | camp → gorse | E 1 | 1 | ~300 m at a jog/sprint with the hounds' baying |
| 3 | Find Cola before the hounds do; hide him in the beck (water kills the scent) | gorse, beck | S 1 | 1 | short stealth 0.85 × 1.2 ≈ 1.0 |
| 4 | Cola: the walls, the solar's wall-walk door, the goat-track along the ravine, where Leofrun is kept | beck | D 1 | 1 | ~130 words |
| 5 | The choice | beck | D 0.5 | 0.5 | key choice 30 s |
| 6 | Protect: hold off two waves of huntsmen while he climbs to the camp; bait: Cola runs the beck to draw them and you ambush them, too late for him | gorse | C 4 | 4 | 2 skirmishes × 1.6 × 1.25 = 4.0 |
| 7 | Cola draws the map in the ash at the council fire / Cola's body in the beck | camp / beck | K 1 | 1 | 60 s |
| 8 | Walk back; a companion's word (Wynstan, Beornoth or Eydis) | → camp | E 1, D 1 | 2 | ~130 words |
| | **Total** | | **E 2, C 4, S 1, D 3, K 1** | **11** | both routes the same |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **Cola** | **key** | Protect him from Hrolf's hunters / Use him as bait | protect: `Folk +10`, `sq_runaway_protected`; bait: `Army +5`, `Folk −20` (bible C15), `sq_runaway_bait` | protect: Cola's map removes one patrol on every route, shows the solar wall-walk door and the goat-track (act4 2.2, 6.5); bait: **NEW** proposal: the huntsmen are dead, so the `war_hound` leaves Ch 15 ravine patrol 1 (act4 owner to confirm); D1 talk 2 (Wynstan) |

**Rewards.** XP 20. Protect: Cola joins the Epilogue cards (act4 2.9).

---

## 10. Act IV activities (D1–D3)

### 10.1 D1 Campfire conversations on the road north — 11 min (D 10, K 1)

| Item | Value |
|---|---|
| Instances | **10 talks** of about 1 minute (~110 words + a choice) and **1 cutscene** (talks 10–12 added in audit pass 2, F2), at the camp fires in the `road_dusk` state, before the map table |
| Rules | Ch 14 beat 6 lets the player take 2 of up to 5 "last talks" (Eydis, Wynstan, Sigtrygg, Cenwulf, Beornoth; act4 5.6). **The 3 not taken are D1 talks 1–5 here.** Talks 6–9 fill the other 4 slots. If a named person is absent (dead, left, hostile), the next substitute fills the slot, so every player has 7 talks. Each talk can be taken once |
| Take-up | 60% → typical 7 min |
| Two bloods | The camp is half Danish and half Saxon. The cutscene is the night two songs become one. |

| # | With (substitute) | Subject | Type | Min | Choice and effect |
|---|---|---|---|---|---|
| 1 | Eydis (if `a4_eydis_with_you`) / Kolbeinn | the stone with the goose; the knife rematch (`hub_games_knife_won`); the wolf you let go (`hub_hunt_den_spared`) | D 1 | 1 | `bond.eydis +1`; `freyja_boar_charm` if due and not given |
| 2 | Wynstan / Cuthwine reading a letter from Abbess Hereswith | the chronicle's last page: what name to end it with | D 1 | 1 | `trust.wynstan +1`; `a4_chronicle_name` (**NEW**: aldric / ulfr / both), read by the Hall ending's coda |
| 3 | Sigtrygg (if present, not hostile) / Asgeir | one move on the tafl board; the silver, without the word for it | D 1 | 1 | `bond.sigtrygg +1` |
| 4 | Cenwulf / Wulfstan | three days in the ash after the fall | D 1 | 1 | `trust.cenwulf +1` (never above the SQ20 cap) |
| 5 | Beornoth / Saebald | his flask ("If it goes wrong tomorrow, I'll carry you out.") | D 1 | 1 | `Crown +2` |
| 6 | the old men of SQ19 / Wulfstan's grandson | Ecca and Ebba argue about Eadwulf's wedding; Beorhtel weeps | D 1 | 1 | `Folk +2` |
| 7 | Saewine (if `sq_thrall_helped` or `sq_ships_gytha_freed`) / a fisher-girl | "What are you, now?" (SQ1's question again; he remembers your first answer) | D 1 | 1 | `Name +1` / `Name −1` / none |
| 8 | Thrand (if `sq_raven_recruited`) / Wulfmaer (if `sq_ferry_recruited`) / Cuthwine | what they want after the war | D 1 | 1 | `Army +2` / `Folk +2` / `Crown +2` |
| 9 | Kolbeinn and Asgeir / Halli of the Sea-Wolf | Kolbeinn's first siege; Asgeir's knees | D 1 | 1 | `Kin +2` |
| 10 (**NEW**, F2) | Hild (if `a2_hild_spared` and Eydis is with you) / a Kin rider | the day at Brueford from the other side of the farmstead fence | D 1 | 1 | `bond.eydis +1` if Hild was spared |
| 11 (**NEW**, F2) | Tidwine the groom (if `a2_ring_how = bribe`) / Bassa (if he fled north) / a Haldwick carter | what Haldwick's stables say about Osric this spring | D 1 | 1 | one Ch 15 bark changes; no faction change |
| 12 (**NEW**, F2) | Mildgyth's cousin with the fen archers (if `a3_fen_archers`) / Cudda | the fens after the Peace; whether the boats came home | D 1 | 1 | `Folk +2` if `a3_boats_returned` |
| — | **The night song**, after the fourth talk taken: a Danish rowing song at one fire and a Saxon harvest song at another; the tunes meet | the whole camp | K 1 | 1 | `a4_night_song` (**NEW**): at Ch 16 dawn someone hums it (one line) |
| | **Total per player:** the 3 of talks 1–5 not taken in Ch 14 + talks 6–12 + the song | | **D 10, K 1** | **11** | 3 × 1 + 7 × 1 + 1 = 11 min on every route |

A substitute never speaks twice: if the same person is the substitute for two slots (for example
Wulfstan for Cenwulf and for the old men), the second slot moves down the list to the next person
present.

### 10.2 D2 Clear Hrolf's outposts — 8 min (E 2, C 5, S 1)

| Item | Value |
|---|---|
| Instances | 2 outposts beyond the required Tees crossing (both marked when seen in Ch 14) |
| Rules | Approach unseen if you can (a short stealth window), then the fight, then destroy the outpost's sign. No respawns |
| Take-up | 40% → typical 3 min |
| Two bloods | Each outpost watches the road for Hrolf. The Saxon farms they rob send a boy to thank the Danish-looking lord. |

| Outpost | Flag (bible) | Where | What happens | Type | Min | Effects |
|---|---|---|---|---|---|---|
| #1 Barrow Watch | `a4_outpost_1` | `barrow_watch` | crawl up the barrow past the lookout's dog; five lookouts; cut down the horse-skull pole | E 1, S 0.5, C 2.5 | 4 | `Folk +2`; removes one wall archer group in Ch 15 (act4 2.2) |
| #2 Gallow Law | `a4_outpost_2` | `gallow_law` | climb the hill under the beacon cage; five men; douse the beacon before it is lit | E 1, S 0.5, C 2.5 | 4 | `Folk +2`; removes one wall archer group; if **not** cleared, the beacon warns Haldwick (+2 sentries on stealth routes) |
| **Total** | | | | **E 2, S 1, C 5** | **8** | E: fast travel to the nearest muster point + ~45 s ride; S: short approach 0.4 × 1.2 ≈ 0.5; C: skirmish of 5 (2.0 × 1.25) |

XP 8 per outpost.

### 10.3 D3 Eadwulf's rune-stone — 4 min (E 2, I 1, D 1)

| Item | Value |
|---|---|
| Instances | 1 (after the Tees) |
| Giver | **Hallvard the Carver** (`hallvard_carver`) at the `wending_stone`, cutting stones for the Kin dead; he offers to cut one for your father |
| Rules | Gather the words: your father's deeds from Wulfstan at his hut, then choose how the stone is written |
| Take-up | 40% → typical 2 min |
| Two bloods | A Danish carver cuts a stone for a Saxon lord killed by Danes, raised by the son the Danes raised. Runes, Latin letters, or both on one stone. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Ride to the Wending Stone; Hallvard's chisel is heard before he is seen | → `wending_stone` | E 0.5 | 0.5 | fast travel (0, F9) + 30 s of riding to the stone |
| 2 | Ride to Wulfstan's hut and back for the words ("He gave the fish-tithe back in the bad winter.") | → `haldwick_cliffs` → stone | E 1.5, D 0.5 | 2 | 2 rides of ~45 s with road events 2 and 4 nearby |
| 3 | Lay out the band: the words, the script (runes / Latin letters / both) | the stone | I 1 | 1 | layout puzzle |
| 4 | Who raised it: "Aldric son of Eadwulf" / "Ulfr Sigtryggsson" / "Aldric who was called Ulfr" | the stone | D 0.5 | 0.5 | ordinary choice |
| | **Total** | | **E 2, I 1, D 1** | **4** | |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| The script | ordinary | runes / Latin letters / both | `a4_runestone_script` (**NEW**) | Lord and Hall endings (the stone, budget 4.3); Wynstan's coda reads "both" |
| The name | ordinary | Aldric / Ulfr / both | `Name +1` / `Name −1` / none; `a4_runestone_name` (**NEW**) | the stone's text in the endings |

**Rewards.** XP 8. `a4_runestone_done` (bible).

---
## 11. Scheduled companion content (audit pass 2; counted)

**Status: scheduled and counted.** Before audit pass 2 this section held one reserve quest outside
every total. The 10-hour target is met without it (section 14), but the budget's pass floor is now
measured on the median critical path (budget 7.2), and three companions had no playable content of
their own. Three items move from the reserve list (budget 8.3) to the schedule. They are built,
and they are counted in a separate row of every total ("scheduled companion content", budget 4.4):

| # | Item | Companion | Window | Minutes (all / typical) | Take-up |
|---|---|---|---|---|---|
| 11.1 | SQ-R1 The Changed Watch | Cenwulf | Act II, after Ch 7, to the Witan door | 12 / 7 | ~56% (Cenwulf at court ~70% × 80%) |
| 11.2 | Leofrun's memory: the weaving shed | Leofrun | Act II, after SQ10 meeting 3, to the Ch 10 feast | 6 / 4 | ~64% (SQ10 85% × 75%) |
| 11.3 | Sigtrygg's flashback: the night he found you | Sigtrygg | Act III thaw, forgive path only | 6 / 2 | ~35% (forgive path ~45% × 80%, rounded down) |
| | **Total** | | | **24 / 13** | |

Still in reserve (budget 8.3): the holmgang circuit (10), Eydis's raid on a Wessex burh (8, Act III
thaw, before SQ15, if `a2_eydis_freed`) and the second Fen defence wave (5).

### 11.1 SQ-R1 The Changed Watch (`sq_watch`, companion quest: Cenwulf) — 12 min (E 2, S 2, D 5, K 1, I 2)

| Item | Value |
|---|---|
| Window | Act II, after Ch 7, to the Witan door |
| Giver | **Cenwulf** (`cenwulf_old`) on the minster porch, white in the face |
| Unlock | Cenwulf at court (act2 A2-16: from Ch 6 if `ch4_told_cenwulf`, otherwise after Ch 7 if `cenwulf_freed` or `cenwulf_bought`) |
| Places | `cyneburh_minster`; the west meadow where 40 of Osric's men are tented (act2 2.4) |
| People | Cenwulf; **Leodred** (**NEW** minor character), once a Haldwick wall-guard, now one of Osric's spearmen; Beornoth |
| Take-up | ~56% of all players (Cenwulf at court ~70% × 80%) → 7 min typical |
| Two bloods | Leodred is a Saxon who betrayed his lord by obeying a Saxon lord, and took his silver. Aldric, raised on Danish silver, has to decide what such a man deserves. |

**Summary.** Cenwulf recognises Leodred among Osric's men. On the Night of Wolves Osric moved
Leodred off the postern watch to the seaward wall; when he came back the postern was open. He has
said nothing for sixteen years and drinks Osric's ale. Bring him under the King's protection to
testify, frighten him into running, or leave him.

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Cenwulf: "That's Leodred. He had the postern that night." | minster porch | D 1 | 1 | ~130 words |
| 2 | Walk to the west meadow | Market Street → west meadow | E 1 | 1 | ~250 m |
| 3 | Reach Leodred's fire without Osric's men seeing Cenwulf (social stealth among the tents) | west meadow | S 2 | 2 | short stealth 1.7 × 1.2 |
| 4 | Leodred at his fire; the tablet: his arm-ring is one of Osric's gifts (the boar pattern); his story against Cenwulf's memory of the watch | west meadow | D 2, I 2 | 4 | ~250 words; 1 Ask + 1 Deduction |
| 5 | The choice | west meadow | D 1.5 | 1.5 | key choice 30 s + ~130 words |
| 6 | Outcome: Leodred walks to Beornoth's hall / runs north in the night / stays by his fire | meadow | K 1 | 1 | 60 s |
| 7 | Back to the minster; Cenwulf | minster | E 1, D 0.5 | 1.5 | ~60 words |
| | **Total** | | **E 2, S 2, D 5, K 1, I 2** | **12** | all routes the same |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| **Leodred** | **key** | Bring him under the King's protection through Beornoth / Threaten him / Leave him | protect: `Crown +5`, `trust.cenwulf +1`, `sq_watch_protected`; threaten: `Folk −2`, `sq_watch_fled`; leave: `sq_watch_left` | Ch 9 Witan: *The changed watch* counts as a strong card for R2 (act2 Ch 9 rebuttal table); Ch 15 postern route: if protected, Leodred is in the second ravine patrol and throws down his spear (that patrol is one man; act4 6.x ravine table); if fled or left, one yard bark ("Leodred's dead. Ran the wrong way.") |

**Rewards.** XP 25.

### 11.2 Leofrun's memory: the weaving shed (`sq_memleofrun`) — 6 min (E 1, S 2, D 2, K 1)

| Item | Value |
|---|---|
| Window | Act II, after SQ10 meeting 3, to the Ch 10 feast |
| Giver | **Leofrun** in her bower, after meeting 3: "I was four. Everyone tells me what I saw. Let me tell you, once." |
| Unlock | SQ10 meeting 3 played (the quest need not be finished) |
| Places | `cyneburh_guest_hall` (her bower); the memory plays in `L_haldwick_867` (the Prologue level, reused at night, rain, child camera height 1.0 m) |
| People | Leofrun (adult, voice-over); Leofrun aged 4 (`leofrun_child`, played); Hwita; a hooded man at the postern; Osric |
| Take-up | ~64% → 4 min typical |
| Two bloods | The only time the player is a Saxon child of Haldwick with no Danish blood in the story yet. The Danes are noise and fire; the danger she does not see is the Saxon at the gate. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Leofrun begins; the bower fades to rain on the weaving-shed roof | bower → memory | D 0.5, K 0.5 | 1 | ~60 words + 30 s fade and title card |
| 2 | Play as Leofrun: follow Hwita across the yard to the weaving shed; the hall is shouting | Haldwick yard (867) | E 1 | 1 | ~50 m at a child's walk (1.0 m/s) = 50 s + 10 s looking at the hall door |
| 3 | Hide with Hwita between the looms while Danes search the shed; keep Hwita quiet (hold to stroke her when she growls) | weaving shed | S 2 | 2 | short stealth 1.7 × 1.2; 2 searchers; no fail state but a restart from the shed door |
| 4 | Through the shed's knot-hole: a hooded man at the postern lifts the bar; his ring catches the torch (the boar). Choice: "Remember the ring." / "Close your eyes." | knot-hole view | D 0.5 | 0.5 | ordinary choice 10 s + 3 lines of voice-over |
| 5 | Osric finds her and carries her out through the smoke: "You're safe now, little one. Uncle has you." | yard | K 0.5 | 0.5 | 30 s; the line she was told for sixteen years |
| 6 | Back in the bower; Leofrun: what she remembered, and what she was told it was | bower | D 1 | 1 | ~130 words |
| | **Total** | | **E 1, S 2, D 2, K 1** | **6** | one route (the choice changes a flag, not the length) |

| Choice | Size | Options | Effects | Read where |
|---|---|---|---|---|
| The ring | ordinary | Remember the ring / Close your eyes | remember: `sq_memleofrun_ring`, `bond.leofrun +1`, `memories +1`; close: none | Ch 16 standoff (one extra Leofrun line to Osric: "You had it on your hand at the gate. I was in the weaving shed."); SQ10 meeting 4 (she asks you about the ring) |

**Rewards.** XP 10. Sets `sq_memleofrun_done`.

### 11.3 Sigtrygg's flashback: the night he found you (`sq_flashback`) — 6 min (E 1, C 2, D 2, K 1)

| Item | Value |
|---|---|
| Window | Act III thaw hub, after Ch 12, **only if `a3_sigtrygg_forgiven`**, to the Ch 13 march |
| Giver | **Sigtrygg** at the Hartsey hearth, the first evening the player rests in the thaw: "You asked me once about the night I found you. I lied about the half that matters." |
| Places | `hartsey_camp` hearth; the memory plays in `L_haldwick_867` (Prologue level, reused) |
| People | Sigtrygg (aged 35, played); Hrolf; Haldwick hall guards; Aldric aged 8 |
| Take-up | ~35% (forgive path ~45% × 80%) → 2 min typical |
| Two bloods | The same night as the Prologue from the Danish side of the table: the silver, the fire, and the moment a Dane decides a Saxon boy is his son. |

| # | Step | Where | Type | Min | Assumptions |
|---|---|---|---|---|---|
| 1 | Sigtrygg at the hearth; the fire becomes the Haldwick fire | Hartsey → memory | D 0.5, K 0.5 | 1 | ~60 words + 30 s transition |
| 2 | Play as Sigtrygg: up from the beach with Hrolf's men; the postern already open | beach → postern | E 1 | 1 | ~140 m at a jog with the crew (3.5 m/s = 40 s) + 20 s at the postern (Hrolf hands him the silver: "Thirty. For not asking.") |
| 3 | The hall guard at the yard steps | yard | C 2 | 2 | skirmish of 3 (1.6 × 1.25) |
| 4 | The boy in the yard with a seax; he bites Sigtrygg's hand (`hub_w_asked_finding` callback); choice: "Take him." / "Leave him for Hrolf." (the second is greyed: Sigtrygg will not; the line is said and refused) | yard | K 0.5, D 0.5 | 1 | 30 s staged action + ordinary choice 10 s + ~40 words |
| 5 | Back at the hearth: what the silver was, and why he kept the boy | Hartsey | D 1 | 1 | ~130 words |
| | **Total** | | **E 1, C 2, D 2, K 1** | **6** | one route |

**Effects.** `a3_flashback_seen`, `bond.sigtrygg +1`. Read in: Ch 14 last talk with Sigtrygg (one
line: "Now you've been me for a night. Don't make a habit of it."), D1 talk 3. **Rewards.** XP 10.

---

## 12. Companion arcs and conversations

### 12.1 Where each companion's side content is

"Talks" are the activity conversations (A1, B1, C4, D1). Minutes are completionist minutes of
content centred on that person (shared scenes counted once, under the person who carries them).

| Companion | Act I | Act II | Act III | Act IV | Centred minutes (all) | Thresholds that matter |
|---|---|---|---|---|---|---|
| **Eydis** (`eydis`) | **SQ4** (her quest; romance hook); A1 W1, S3; A5 #1–2; SQ3 witness; SQ2 oath at the blot (bond ≥ 3) | (Ch 8 main story) | **SQ15** (her choice); C4 #4 if deserted | D1 #1; Ch 14 night ("Stay.") | 40 (SQ4 18, SQ15 14, A1 5, A5 2, D1 1) | `bond.eydis` 2 (sees the betrayal), 3 (sails west; SQ2 alibi), 4 (charm); `eydis_romance` |
| **Wynstan** (`wynstan`) | A1 S1 (letters or anger); SQ6 (keep: trust −1) | B1 #2; B4 lessons; SQ7 tablet; SQ11 giver (charter) | **SQ14** (Fever), **SQ18** (Gospel, if burned); C4 #3 | D1 #2; SQ21 word | 31.5 (SQ14 16, SQ18 9, A1 2, B1 1.5, B4 1, C4 1, D1 1) | `trust.wynstan` 2 (baptism), 4 (wooden cross), 5 (SQ18 buy); faith broken (SQ14 fail) |
| **Cenwulf** (`cenwulf`, `cenwulf_old`) | Ch 3 (main); A1 S2 (token or empty pen); SQ5 home line; names the men (`ch3_asked_men`) | at court (A2-16); SQ11 giver if Wynstan cannot read the mark; SQ-R1 (scheduled) | — | **SQ19** part D (hosts the old men); SQ20 (found again if sold); D1 #4 | 19 (SQ-R1 12, A1 2, SQ19 D 4, D1 1) + SQ20 scenes | `trust.cenwulf` 1 (opens the postern); capped at 1 if found in SQ20 |
| **Beornoth** (`beornoth`) | (end of Ch 5) | **SQ8** (his wager); B1 #4; SQ9 bark; SQ-R1 (takes Leodred in) | SQ13 giver; C4 #7, #10 | D1 #5 | 18.5 (SQ8 14, B1 1.5, SQ13 1, C4 1, D1 1) | `sq_wager_won` (every battle); Crown Trusted (Ch 8 cover) |
| **Leofrun** (`leofrun`) | (memories #1–#6 feed her quest) | **SQ10** (four meetings); B1 #6; SQ11 giver (letter); **her memory** (11.2) | C4 #2, #4, #10 | (in Haldwick) SQ21 (Cola knows her room) | 29 (SQ10 20, memory 6, B1 1, C4 2) | `bond.leofrun` 3 (agent; "Let Leofrun decide"), 5 with the truth (she kills Osric) |
| **Sigtrygg** (`sigtrygg`) | A1 W2; A3 tafl (3 hints); SQ1, SQ3, SQ6 aftermaths; A2 saga | — | C4 versions; Ch 12 reads A3 hints; **his flashback** (11.3, forgive only) | D1 #3 (if present) | 15 (A1 3, A3 5, flashback 6, D1 1) | `bond.sigtrygg` 3+ (Ch 16 survival bonus) |
| **Kolbeinn** and **Asgeir** (`kolbeinn`, `asgeir`) | A1 W4; A4 #3; A5 #3 | B3 (a raider knows him) | SQ15 messenger; C4 #4 | SQ20 watcher; SQ21 waker; D1 #9 | ~5 | — |
| **Thrand** (`thrand`) | — | — | SQ17 | D1 #8 | 14 | `sq_raven_recruited` |
| **Wulfmaer** (`wulfmaer`) | (Prologue, 875) | — | SQ13 | D1 #8 | 14 | `spared_saxon_boy`, `sq_ferry_recruited` |
| **Mildgyth** and **Cudda** | — | — | SQ17 giver; C3; C4 #2, #8 | D1 #12 | ~8 | Folk Trusted (C3) |
| **Cuthwine** (`cuthwine`) | (Ch 5) | B1 #7; SQ8 cheering | C4 #1 | D1 #2 and #8 substitute | ~4 | `ch5_spared_scout` |
| **Eadric** (`eadric`) | — | B1 #1, #3, #5; B2 tafl; SQ12 giver | C4 #6 | — | 11 (B1 6, B2 5) | Crown tiers |

### 12.2 Companion quests, in short

| Quest | Companion | What the companion does | What the bond changes |
|---|---|---|---|
| SQ4 The Boar of Hagwood | Eydis | hunts beside you; pins the boar on your call; raises her mother's stone | romance, the charm, the Hall-ending stone |
| SQ8 The Thegn's Wager | Beornoth | races, drinks and wrestles you | his loyalty in every battle |
| SQ10 Letters for Leofrun | Leofrun | tests your memories; chooses whether to believe you | her role as your agent; her trust at the end |
| SQ14 Fever in the Fens | Wynstan | makes the draught; judges how you got the herbs | his faith; the wooden cross |
| SQ15 Eydis's Choice | Eydis | asks you to take her in or keep her where she is | whether she stands with you at Whitestone and Haldwick |
| SQ18 The Heron Gospel | Wynstan | proves the book is his monastery's | full forgiveness for the raid |
| SQ19 The Old Oaths (part D) | Cenwulf | counts the old men; hosts the reunion | the postern route (4+ tokens) and the Oath of Haldwick (5) |
| SQ-R1 The Changed Watch (scheduled, 11.1) | Cenwulf | recognises Leodred; must not be seen by Osric's men | Cenwulf's trust; a Ch 9 card; a Ch 15 man who lays down his spear |
| Leofrun's memory (scheduled, 11.2) | Leofrun | is the player, aged four, on the Night of Wolves | `bond.leofrun +1` and her line to Osric at the standoff |
| Sigtrygg's flashback (scheduled, 11.3) | Sigtrygg | is the player, on the night he found Aldric | `bond.sigtrygg +1` (Ch 16 survival bonus at 3+) |

### 12.3 Conversation rules shared by A1, B1, C4 and D1

| Rule | Value |
|---|---|
| Length | ~1–2 minutes each; ~110–250 words; at most one key choice |
| Availability | each talk has a place and a time state (dusk, fire, morning); it is offered once and marked done |
| Reactivity | every talk reads at least two earlier flags (listed in its row); a talk whose condition fails is replaced by its substitute, so minutes stay the same |
| Barks | each companion has 3–5 hub barks per window that react to the newest side-quest outcome (for example Eydis after SQ6 "keep": "Father won't look at you. I would, if you shared."). Barks are not counted as minutes |
| Romance | only Eydis has a romance path (bible). Leofrun's lines are a sister's; Wynstan's a friend's. No other romance is added |

---

## 13. How side content feeds later content

The main consequences, in the order they pay off. Every row is either canon (bible or act documents)
or marked NEW.

| Set in | Flag or state | Pays off in | How |
|---|---|---|---|
| SQ1 | `sq_thrall_helped` | SQ5; Act IV envoy, road event 4, sea-cave guide; Epilogue | Gytha's family returns to Haldwick harbour |
| SQ1 | `sq_thrall_sold` | SQ20 (NEW) | Gytha's family in Folkmar's pen |
| SQ1 | `sq_thrall_orm_price` (NEW) | Ch 3 buy route | Orm's mood when he pays his debt |
| SQ2 | `horse_sacrificed` / `sq_odin_*` | Ch 3–5, Ch 6 | the empty stall; Beornoth's Saxon grey |
| SQ3 | `sq_feud_*` | Ch 4, Ch 5 | Kolr's nod or spit |
| SQ4 | `eydis_romance`, `sq_boar_rune_*` | Ch 14 night, Ch 16, endings | romance; the stone with both names |
| SQ5 | `sq_cliffs_revealed`, `_betrayed`, `_patrols_learned`, `_lantern` | Oath-Tokens; Ch 15; Ch 12, Ch 16 | Wulfstan's token; patrols; the lantern evidence |
| SQ6 | `sq_hoard_*` | Ch 5 bark; A4 #1 | Wealdham remembers |
| A1–A5 | memories #1–#6 (NEW flags) | SQ10 | answers to Leofrun's questions |
| A3 | `hub_tafl_hint_*` (NEW) | Ch 12 | Sigtrygg quotes his own hints |
| SQ7 | `sq_relic_returned` | Ch 10 | the reliquary monk in the burning chapel |
| SQ8 | `sq_wager_won` | Ch 8, Ch 9, Ch 10, every battle | Beornoth's cover, shield, loan and sword-arm |
| SQ9 | `sq_hostages_*` | Ch 10, Ch 11 | the palisade gap; Bersi the spy |
| SQ10 | `sq_letters_agent` / `_betrayed` / `_told_truth` | Ch 9, Ch 10, Ch 12, Act IV | Leofrun's help or Osric's guards; her knowledge |
| SQ11 | `sq_hermit_*` | Ch 9; Oath-Token | Ealhstan as witness; at the postern |
| SQ12 | `sq_border_*` | Ch 13 (split: Thornford men, NEW bark); Epilogue | — |
| B4 | `a2_memory_9` (NEW) | Ch 10 | the minster drain |
| SQ13 | `sq_ferry_*` | Ch 13, Act IV | outlaw archers |
| SQ14 | `sq_fever_*` | Ch 13 (A3-6), endings | Wynstan's faith |
| SQ15 | `sq_eydis_*` | Ch 13, Act IV | Eydis with you or in Hrolf's camp |
| SQ16 | `sq_coin_*` | the Peace; Ch 16 | Crown −30 if found out |
| SQ17 | `sq_raven_*` | Ch 13, Act IV | Thrand's Berserk Charge |
| SQ18 | `sq_gospel_*` | Ch 13; Epilogue | relics; the Gospel at Haldwick |
| SQ19 | `sq_oaths_*`, `oath` | Ch 14 council; Ch 15 postern; Ch 16 Oath scene | the route itself |
| SQ20 | `sq_ships_*` | Ch 15 sea route; harbour | the fleet, the blockade or the betrayal |
| SQ21 | `sq_runaway_*` | Ch 15 every route; Ch 16 standoff | Cola's map |
| D2 | `a4_outpost_*` | Ch 15 | fewer wall archers; no beacon |
| D3 | `a4_runestone_*` | Lord and Hall endings | the stone's text |

---

## 14. Minute check

### 14.1 Side quests

| # | Quest | Budget (all) | This document | Routes and lengths | Within ±15%? | Take-up | Typical |
|---|---|---|---|---|---|---|---|
| 1 | `sq_thrall` | 16 | 16 | free 16, buy 16, sell 16 | yes | 75% | 12 |
| 2 | `sq_odin` | 14 | 14 | fake 14, captive 14, horse 14 | yes | 60% | 8 |
| 3 | `sq_feud` | 12 | 12 | fight 12, pay 11 (−8%), Thing 12 | yes | 28% | 3 |
| 4 | `sq_boar` | 18 | 18 | one route | yes | 85% | 15 |
| 5 | `sq_cliffs` | 16 | 16 | good 16, bad 16, silent 16 | yes | 70% | 11 |
| 6 | `sq_hoard` | 12 | 12 | four verdicts, 12 each | yes | 55% | 7 |
| 7 | `sq_relic` | 13 | 13 | three routes, 13 each | yes | 55% | 7 |
| 8 | `sq_wager` | 14 | 14 | win 14, lose 14 | yes | 70% | 10 |
| 9 | `sq_hostages` | 11 | 11 | three routes, 11 each | yes | 50% | 6 |
| 10 | `sq_letters` | 20 | 20 | one route | yes | 85% | 17 |
| 11 | `sq_hermit` | 16 | 16 | sober 16, threaten 15 (−6%) | yes | 65% | 10 |
| 12 | `sq_border` | 13 | 13 | three verdicts, 13 each | yes | 50% | 7 |
| 13 | `sq_ferry` | 13 | 13 | 13, 13 | yes | 70% | 9 |
| 14 | `sq_fever` | 16 | 16 | steal 16, trade 15 (−6%) | yes | 80% | 13 |
| 15 | `sq_eydis` | 14 | 14 | 14, 14 | yes | 54% | 8 |
| 16 | `sq_coin` | 15 | 15 | 15, 15 | yes | 55% | 8 |
| 17 | `sq_raven` | 13 | 13 | 13, 13 | yes | 50% | 7 |
| 18 | `sq_gospel` | 9 | 9 | 9, 9 | yes | 32% | 3 |
| 19 | `sq_oaths` | 28 | 28 | parts A 8, B 8, C 8, D 4 | yes | 80% | 22 |
| 20 | `sq_ships` | 12 | 12 | three routes, 12 each | yes | 60% | 7 |
| 21 | `sq_runaway` | 11 | 11 | 11, 11 | yes | 60% | 7 |
| | **Total** | **306** | **306** | | | 64% | **197** |

Type totals of the 21 steps tables (budget routes): **E 60.5, C 51, S 24, D 109.5, K 27, I 34** = 306,
the same as budget 4.2 (audit pass 2 replaced half a minute of SQ3 walking with a travel cut and gave it to dialogue; 3.3).
Per act: I E 15.5, C 15, S 10, D 28.5, K 9, I 10 (88); II E 18, C 9, S 3, D 37,
K 7, I 13 (87); III E 15, C 15, S 10, D 26, K 6, I 8 (80); IV E 12, C 12, S 1, D 18, K 5, I 3 (51).

### 14.2 Activities

| Code | Budget (all) | This document | Instances | Take-up | Typical |
|---|---|---|---|---|---|
| A1 | 20 | 20 (D 18, K 2) | 9 talks per player | 60% | 12 |
| A2 | 6 | 6 (W 3, C 2, K 1) | 1 | 50% | 3 |
| A3 | 5 | 5 (I 4, D 1) | 3 games | 40% | 2 |
| A4 | 5 | 5 (E 2, C 3) | 3 hunts | 40% | 2 |
| A5 | 4 | 4 (I 2, C 2) | 3 games | 50% | 2 |
| B1 | 14 | 14 (D 13, K 1) | 8 talks | 60% | 8 |
| B2 | 5 | 5 (I 4, D 1) | 2 games | 40% | 2 |
| B3 | 8 | 8 (E 2, C 5, D 1) | 2 raids | 40% | 3 |
| B4 | 5 | 5 (E 2, I 2, D 1) | 2 lessons + 6 memories | 40% | 2 |
| C1 | 10 | 10 (E 3, I 4, D 2, C 1) | 5 tasks | 50% | 5 |
| C2 | 10 | 10 (E 2, C 6, S 2) | 3 raids | 40% | 4 |
| C3 | 4 | 4 (E 2, I 2) | 2 | 40% | 2 |
| C4 | 10 | 10 (D 10) | 10 talks | 60% | 6 |
| D1 | 11 | 11 (D 10, K 1) | 10 talks + 1 song | 60% | 7 |
| D2 | 8 | 8 (E 2, C 5, S 1) | 2 outposts | 40% | 3 |
| D3 | 4 | 4 (E 2, I 1, D 1) | 1 | 40% | 2 |
| **Total** | **129** | **129** | | 50% | **65** |

Type totals: **E 17, C 24, S 3, W 3, D 58, K 5, I 19** = 129 (budget 4.3). Audit pass 2 added 15
minutes, all as new talks with named speakers, subjects and choices (A1 W5 and S4; B1 7 and 8; C4
7–10; D1 10–12): the critical-path dialogue trimmed for the 65% D+K chapter ceiling moved here.

### 14.3 The whole game

| | All | Typical |
|---|---|---|
| Critical path | 482 | 482 |
| Side quests | 306 | 197 |
| Activities | 129 | 65 |
| Scheduled companion content (section 11) | 24 | 13 |
| **Total** | **941 min (15.7 h)** | **about 757 min (12.6 h)** |
| Merciful completionist: spared Bjarki (no SQ3), freed the monks (no SQ18), Kin below Trusted at the thaw (no SQ15), did not forgive Sigtrygg (no flashback) | 900 min (15.0 h) | — |

Completionist is therefore a range, **900–941 min**, depending on which conditional content a run
can open. The user's target of **10 hours of gameplay** (600 min) is met by the typical player
(about 757 min, +26%). Main story only is 8.0 h; 10 h needs about 118 side minutes, which is just
under half of a typical player's side content (275). The budget's floor for typical play (660 min,
budget 7.4) has about 97 min of margin; the remaining reserve (budget 8.3: 23 min) is held for
short playtests.

---

## 15. Build notes for Unity

### 15.1 Data

All side content is data (ScriptableObjects), driven by the shared services named in the act
documents (`QuestService`, `JournalService`, `DialogueRunner`, `CombatDirector`, `StealthDirector`,
`TailController`, `InvestigationBoard`, `MiniGameHost`, `RideController`, `CampService`,
`AmbushPlanner`, `WarmthSystem`, `MusterService`, `PlaytimeTracker`).

| Asset type | Fields | Notes |
|---|---|---|
| `QuestDef` | id (`sq_*`), code (SQ1…), act, budget minutes, budget type mix, take-up, giver (character id), unlock `Condition`, window open and close events, routes (list of `RouteDef`), rewards (`RewardDef`), two-bloods note (designer text) | one asset per quest |
| `RouteDef` | id, steps (list of `QuestStepDef`), condition | at least one per quest |
| `QuestStepDef` | number, place id, type code(s) with minutes, linked asset (dialogue script id, encounter id, stealth layout id, puzzle id, cutscene id), checkpoint flag | minutes are design data, used by the validator and by telemetry |
| `ChoiceDef` | size (ordinary / key / major / timed), options with `Effects` (faction, Name, oath, bond, trust, flags, items, silver) | the ENGINE effect schema |
| `RewardDef` | XP, silver, items, skill points, trinkets | XP = 2 × budget minutes (validator warns if not) |
| `ActivityDef` / `ActivityInstanceDef` | code (A1…), instances with minutes, type mix, flags, rewards | instances are finite |
| `MemoryDef` | number (1–12), trigger object or scene, flag, 15–20 s memory timeline, SQ10 question tags | the SQ10 questions read the tags |

### 15.2 Validators (Editor)

An Editor validator runs on every `QuestDef` and `ActivityDef` and fails the build if:

1. a route's step minutes do not add up to the budget minutes, or are outside ±15% of them;
2. the budget type mix of the main route does not match the steps' type totals;
3. a flag written by a choice is not in the flag registry (bible 6 plus section 18 of this document);
4. a quest has no two-bloods note, or no closing event;
5. an item or trinket id is not in the item registry (bible 6.8).

### 15.3 Scenes

Side-quest levels use the bible's place ids as scene names (`L_<id>`): `L_hagwood`, `L_wealdham`,
`L_haldwick_cliffs`, `L_selwood`, `L_thornford`, the fen islands as cells of `L_fens`, and the
Act IV places as cells of `L_northumbria_road`. Night Jorvik (SQ1) reuses the Ch 4 `L_jorvik` with a
`jorvik_night` lighting and population state; the sacred grove (SQ2) reuses Ch 1's grove at night.
`L_pictish_fort` is a small flashback scene loaded additively from the steading.

### 15.4 Telemetry and tests

- `PlaytimeTracker` events as in section 1.4. A playtest report compares each step's measured
  minutes with its `QuestStepDef` minutes and flags any step more than 30% long.
- PlayMode smoke tests: for each quest, an automated run of each route with the "assisted" setting
  checks that every route reaches `sq_<quest>_done` and writes only registered flags.

---
## 16. Canon changes made in this document

Each change needs design sign-off. None renames a bible flag or changes an ending condition.

| # | Change | Source it differs from | Why |
|---|---|---|---|
| SC-1 | **XP for side content = 2 × completionist minutes, rounded to 5, the same on every route.** The prototype's Act I values (10–30, lower on "dark" routes) are replaced | prototype `sidequests_act1.js` | one scale for the whole game; the game should not pay XP for one moral choice over another |
| SC-2 | **SQ6: Toki's dead brother is renamed Gauti** (ring reads GAUTI). Hauk Barley-Beard stays as the living baker and becomes the witness who saw the stones moved | prototype (dead brother "Hauk") | bible section 9 "one name, one person"; the bible lists `hauk_barley_beard` as a living baker in Ch 4 and SQ6. "Hogni" was not used because act3 already has a Hogni |
| SC-3 | **SQ1: Orm survives every route.** Folkmar the Frisian's men fight Ulfr on the quay on all routes. On the sell route, Orm sells Gytha's family on to Folkmar, and they are in Folkmar's pen in SQ20 | prototype; storyline | answers act1 open question 4 (the Ch 3 buy route needs Orm's debt); gives every route the budget's C 3; ties SQ1 to SQ20 |
| SC-4 | **SQ2 is three playable nights on every route.** Captive route: Tidhelm escapes and is caught (or let go, which turns into the fake dawn). Horse route: Orm and two of Hrolf's men try to take Tidhelm; Tidhelm is ransomed south | prototype (text scenes) | budget S 3, I 2 on the quest; the ±15% branch rule |
| SC-5 | **SQ3:** the pay route adds the weighing puzzle and Solvi's bare-handed bout; the Thing route adds the witness hunt and Geirr's ambush | prototype | branch rule |
| SC-6 | **SQ7: "let him pray, then return it" also sets `sq_relic_returned`**, so the Ch 10 reliquary monk and the `saint_finger_bone` follow the relic | act2 9.1 lists the flags separately | storyline says the relic is returned on that route |
| SC-7 | **Haldwick memories #1–#6 are placed in Act I** (Ch 3 board, SQ5, SQ1, SQ6, A1 S2, A5 #1), and per-memory flags `a2_memory_7` … `_12` are added for Act II | bible 4.6 ("scattered in Acts I–II", unplaced); act2 9.4 (no per-memory flags) | SQ10's questions need to know which memories the player has |
| SC-8 | **SQ10:** letters are in a herb code passed by Mother Hunig; four fixed memory questions; meeting 4 at the Ch 10 feast is **4 min** (E 1, D 2, K 1), not 2 | act2 9.1, 8.10 ("2 min") | keeps SQ10 at 20 min on both meeting-4 timings |
| SC-9 | **SQ9: walking away still has a fight** (Heahmund's men warn you off) and ends with Bersi watching from the window | storyline ("no change") | the branch rule; makes the cost of ignoring visible. No faction change is added |
| SC-10 | **SQ12: both men cheated** (Gunnar moved a stone; Ceolmund paid the clerk to recut the tally). The split is the found truth. New minor characters Herewulf, Hroald, Eanred | storyline ("both have partial claims") | gives the investigation real evidence |
| SC-11 | **SQ19 favours defined:** the twins' flock at the moor fold; Beorhtel's ferry held by Hrolf's toll-men; Wulfgar's lane fight with Ealdhun's men. Beorhtel's grandson is named **Osgar**. A wrong answer to a proof question never loses the token if the favour is done | act4 (references only) | act4 section 9 was never written |
| SC-12 | **SQ20:** a third route "use the ledger to free Folkmar's thralls" gives no fleet (`sq_ships_freed`, **NEW** flag). Cenwulf (if sold) and Gytha's family (if sold) are freed on **every** route. `trust.cenwulf` is capped at 1 after `sq_ships_cenwulf_found` | act4 1.6 (effects only); bible ("never fully trusts you") | act4 lists the free-thralls effects without a flag; the cap makes "never fully trusts you" a rule while still letting him open the postern (trust 1) |
| SC-13 | **SQ21 bait route:** the dead huntsmen remove the `war_hound` from Ch 15 ravine patrol 1 (proposal) | act4 2.2 (bait has no siege effect) | the storyline says bait "draws out Hrolf's men"; a small, visible benefit for a dark choice |
| SC-14 | **Four bonus skill points come from side content:** SQ4, SQ8 (won), SQ14, SQ19 (all three retainers) | combat doc 3.1 (unplaced) | places half of the "about 8 bonus points" |
| SC-15 | **SQ5's boat** belongs to Halli of the Sea-Wolf (act4's named crewman) | prototype (unnamed fishing boat) | reuse a named person instead of adding one |
| SC-16 | **`sq_cliffs_patrols_learned`** pre-marks patrol paths on Ch 15 stealth routes (proposal) | bible flag table ("not read yet") | the silent route needs a payoff |
| SC-17 | **Kolfaxi dies on the horse route** (follows the bible flag table, act2 and the prototype). The bible's cast row "returned by Beornoth in Ch 6" is treated as an error | bible 1.7 row | the bible contradicts itself; three sources agree on the flag table |
| SC-18 | **A2:** two new choices (the Pict boy under the cart; correct or keep the saga) | budget A2 (no choices) | an activity must change something the story notices (budget 4.3) |
| SC-19 | **A3 tafl wins give three deniable hints** that Ch 12 quotes | budget A3 ("one memory Sigtrygg will not tell outright") | defines the hints within the spoiler rules |
| SC-20 | **D1 always gives 7 talks per player** (the 3 Ch 14 last talks not taken + 4 more, with substitutes) and the night-song cutscene | act4 5.6 (talks not chosen "remain as D1") | keeps D1 at 8 min on every route |
| SC-21 | **D3:** the player chooses the script (runes, Latin or both) and the raiser's name | budget D3 | the two-bloods rule; a Name choice |
| SC-22 | **Freyja's boar charm** is given at the first moment its condition is true (SQ4, SQ15, the Ch 14 night or D1 #1), once | bible 6.8 (source only) | the condition can become true in several acts |
| SC-23 | **New minor characters:** Brother Aelfhere (SQ7), Wulfhild (B3), Herewulf, Hroald and Eanred (SQ12), Osgar (SQ19), Gauti (dead, SQ6), Leodred (SQ-R1, scheduled in audit pass 2). Each name was checked against the design documents and the prototype for clashes | bible 1.6 | the bible allows act planners to add rows (section 9 rules) |

---

## 17. Open questions

1. **The reserve quest (closed, audit pass 2).** SQ-R1 is scheduled and counted (section 11), with
   Leofrun's memory and Sigtrygg's flashback. Its Ch 9 card is in act2's Witan table (R2) and its
   Ch 15 effect in act4 6.5.1 (ravine patrol 2).
2. **XP scale (SC-1).** Is 2 XP per side-quest minute right for the level curve (cap 30)? The
   combat document has no XP table; the combat owner should set the curve with this as an input.
3. **Bonus skill points (SC-14).** Confirm that four of the "about 8" story points come from SQ4,
   SQ8 (won), SQ14 and SQ19 (all three). Two of these are gated on success; is that acceptable?
4. **A name clash in Act I.** The prototype's Ch 3 (`ch3.js`, Cenwulf's postern answer) calls the
   Haldwick guard found with his throat cut "young Wilfrith", the same name as Wilfrith the
   Aetheling. Rename the guard (Act I owner)? The reserve quest's Leodred is written to fit either way.
5. **Act IV section 9.** `act4-missions-and-endings.md` lists a section 9 for side content in its
   contents, but the file ends at 7.16. Should act4 link to sections 9 and 10 of this document
   instead?
6. **SQ21 bait benefit (SC-13) and SQ5 patrols (SC-16)** need the Act IV owner's agreement.
7. **The bible's Kolfaxi row (SC-17)** should be corrected to "killed at the blot if
   `horse_sacrificed`; Beornoth gives a Saxon grey in Ch 6".
8. **SQ10 meeting 4 at the feast (SC-8)** is 4 min. The Act II owner should check that it does not
   crowd Ch 10 beat 1.
9. **SQ20 silver (closed, audit pass 2).** Outbid now costs 120 (world-and-hubs 3.4 rebase); food +
   outbid = 220 against ~350 silver entering Act IV. The loan rule (act4 5.6) stays for food only.
10. **New minor characters (SC-23)** should be added to bible 1.6.
11. **Act I memories.** Memory #1 is the Ch 3 memory board (`ch3_memory_board_complete`), which
    act1 already defines. Is a 15–20 s memory scene there acceptable, or is the board itself the
    memory?
12. **A1 count (closed, audit pass 2).** Each player now gets 9 talks (the prototype's 7 per player
    plus the new W5 `hub_w_hallbjorn` and S4 `hub_s_asgeir`), 20 min, typical 12.

---

## 18. New flags

Bible prefixes (bible 6, rule 2): Act I hub content keeps `hub_`; side quests use `sq_<quest>_`;
Act II–IV content uses `a2_`, `a3_`, `a4_` by the act where the flag is first set. Only flags new in
this document are listed. Every quest also sets its bible `sq_<quest>_done`.

| Flag | Type | Set where | Read where |
|---|---|---|---|
| `sq_thrall_orm_price` | string `paid` / `diced` / `threatened` | SQ1 step 8 | Ch 3 buy route (Orm's debt task, act1 change 5) |
| `sq_thrall_memory` | bool | SQ1 step 10 (free and buy routes) | SQ10 question 2; `memories` (#3) |
| `sq_odin_let_run` | bool | SQ2 step 6c | SQ2 dawn (fake-route scene, no blood, no prints) |
| `sq_odin_orm_stopped` | bool | SQ2 step 6h | Ch 3 (Orm's grudge line) |
| `sq_boar_charm_given` | bool | SQ4 step 11, SQ15 epilogue, Ch 14 night or D1 #1 (whichever first) | SQ15, Ch 14, D1 (no second gift) |
| `sq_cliffs_memory` | bool | SQ5 step 5 | SQ10 question 3; `memories` (#2) |
| `sq_hoard_memory` | bool | SQ6 step 4 (kneel in the church) | SQ10 question 4; `memories` (#4) |
| `hub_s_memory_banner` | bool | A1 S2 (`hub_s_cenwulf` or `hub_s_pen`) | SQ10 question 4; SQ19 B3; `memories` (#5) |
| `hub_w_memory_harbour` | bool | A5 #1 | SQ10 question 4; `memories` (#6) |
| `hub_pictish_boy_spared` | bool | A2 step 3 | Ch 12 (Sigtrygg's line) |
| `hub_pictish_saga_corrected`, `hub_pictish_saga_kept` | bool | A2 step 4 | Epilogue (Jarl ending: Hallbjorn's song) |
| `hub_tafl_hint_1`, `hub_tafl_hint_2`, `hub_tafl_hint_3` | bool | A3 games 1–3 (win) | Ch 12 (Sigtrygg quotes them); B2 game 2 (`_3`) |
| `hub_hunt_den_spared` | bool | A4 #2 | D1 #1 (Eydis) |
| `hub_games_knife_won` | bool | A5 #2 | D1 #1 (the rematch) |
| `hub_games_bouts_done` | bool | A5 #3 | Ch 2 wave 3 (Kolbeinn blocks once) |
| `a2_memory_7` … `a2_memory_12` | bool | B4 memory objects #7–#12 | SQ10 questions 1–4; `a2_memory_9` also Ch 10 (minster drain) |
| `a2_reading_lessons` | bool | B4 (after lesson 2) | Ch 9 (you read Osric's ring yourself) |
| `a2_farm_raider_message` | bool | B3 #2 | Ch 9 (Eydis: "Your message came.") |
| `sq_fever_thrall_freed` | bool | SQ14 step 4a | C4 #2 (Mildgyth) |
| `sq_oaths_reunion` | bool | SQ19 part D | Ch 15 postern reunion (who is present); Ch 16 Oath of Haldwick scene |
| `sq_ships_freed` | bool | SQ20 step 5 (free-thralls route) | Ch 15 harbour rising (+2 fishermen at Folk ≥ 75); Epilogue |
| `sq_ships_gytha_freed` | bool | SQ20 step 4 (if `sq_thrall_sold`) | Ch 15 sea-cave guide (Saewine); D1 #7; Epilogue harbour card |
| `a4_chronicle_name` | string `aldric` / `ulfr` / `both` | D1 #2 | Hall ending coda (Wynstan's chronicle) |
| `a4_night_song` | bool | D1 (the night song) | Ch 16 dawn (one line) |
| `a4_runestone_script` | string `runes` / `latin` / `both` | D3 step 3 | Lord and Hall endings (the stone) |
| `a4_runestone_name` | string `aldric` / `ulfr` / `both` | D3 step 4 | Lord and Hall endings (the stone's text) |
| `sq_watch_protected`, `sq_watch_fled`, `sq_watch_left`, `sq_watch_done` | bool | SQ-R1 step 5 (scheduled) | Ch 9 Witan R2 (*The changed watch*); Ch 15 postern ravine patrol 2 (act4 6.5.1) |
| `sq_memleofrun_done`, `sq_memleofrun_ring` | bool | Leofrun's memory (11.2) step 4 | SQ10 meeting 4; Ch 16 standoff (one Leofrun line) |
| `a3_flashback_seen` | bool | Sigtrygg's flashback (11.3) | Ch 14 last talk with Sigtrygg; D1 #3 |
| `hub_w_verse_corrected` | bool | A1 W5 (`hub_w_hallbjorn`) | Jarl ending (Hallbjorn's verse); `Name +1` if the Saxon name is given |
| `hub_s_raid_regret` | bool | A1 S4 (`hub_s_asgeir`) | `trust.wynstan +1` when Wynstan hears it (Ch 2 aftermath or the spring hub) |
| `a2_hild_spared` | bool | act2 Ch 8 beat 3 | Ch 8 Scene 8; D1 #10 |
