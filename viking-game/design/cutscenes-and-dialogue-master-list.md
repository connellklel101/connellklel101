# The Wolf of Two Bloods: Cutscenes and Dialogue Master List

**Status:** master index, version 1 (Unity planning). **Owner:** narrative design.
**Covers:** every cutscene, dialogue scene, bark set and ending sequence named in the design
documents, collected in one place, with totals, a duplicate and id-clash audit, and the voice
cast for placeholder TTS voices and later real actors.

**Binding sources.** Ids, flags and characters come from [`story-bible.md`](story-bible.md);
minutes come from [`playtime-budget.md`](playtime-budget.md). The scene rows are collected from
[`act1-missions.md`](act1-missions.md) (Prologue, Ch 1–5, Act I hubs),
[`act2-missions.md`](act2-missions.md) (Ch 6–10),
[`act3-missions.md`](act3-missions.md) (Ch 11–13),
[`act4-missions-and-endings.md`](act4-missions-and-endings.md) (Ch 14–16, Epilogue, SQ19–21, D1–D3),
[`side-content.md`](side-content.md) (SQ1–21, activities A1–D3, scheduled companion content: SQ-R1, Leofrun's memory, Sigtrygg's flashback),
[`world-and-hubs.md`](world-and-hubs.md) (hub states, ambient barks, overheard scenes) and
[`unity-technical-design.md`](unity-technical-design.md) (Saga Script, `CutsceneDef`,
`BarkSetDef`, the TTS pipeline). Line sources are
[`../dialogue-scripts.md`](../dialogue-scripts.md) (10 key scenes) and the paused browser prototype
`../game/js/content/*.js`.

This document **adds no story content and no flags**. Where it proposes an id (a side-quest
scene, a memory insert, an ambient bark set) the id is marked *(proposed)*; where it finds two
documents disagreeing it says which one should win and why (section 11).

---

## The answer in one table

All numbers are estimates with the assumptions in [section 0.3](#03-how-the-totals-are-worked-out).
"One path" is one first playthrough of the critical path (482 min after audit pass 2), the same
player the budget uses. "Authored" is everything that must be written, staged and voiced: every branch, route,
variant and ending.

| Measure | One critical path | Typical playthrough (12+ h) | Completionist (one ending) | Authored (all branches) |
|---|---|---|---|---|
| Cutscenes played / built | ~87 | ~112 | ~134 | **191** `CutsceneDef`s (no reserve: SQ-R1 is scheduled) |
| Cutscene minutes | **90** (budget K) | ~112 | ~130 | **~254** (235 Timeline + ~19 of montage card time beyond one ending) |
| Dialogue scenes played / written | ~146 | ~235 | ~290 | **395** dialogue sequences |
| Bark sets heard / written | ~35 | ~45 | ~55 | **66** `BarkSetDef`s |
| Spoken words | **~28,100** | ~45,300 | ~59,800 | **~120,000** (word model; the documents' line targets give ~97,500) |
| Spoken lines (≈15 words a line) | ~1,875 | ~3,020 | ~3,990 | **~8,000** (the line targets sum to ~6,800) |
| VO minutes (words ÷ 150 wpm) | **~187** | ~302 | ~399 | **~800 (13.3 h)**; plan recording for this upper figure |

Audit pass 2 changes behind these numbers: critical-path K fell from 93 to 90 (Ch 6 baptisms 180 →
120 s; `cs_ch13_victory` 180 → 90 s with the Peace now played as `dlg_ch13_peace`; Epilogue fate cards
advance on narration end, 300 → 240 s) and D rose from 113 to 116; 11 new optional talks (A1 W5, S4;
B1 7, 8; C4 7–10; D1 10–12, +15 completionist minutes) and the scheduled companion content (SQ-R1,
Leofrun's memory, Sigtrygg's flashback: 9 dialogue sequences, 5 cutscenes, 24 minutes) were added.

Two findings matter for planning:

1. **The line targets in the act documents add up to more speech than the budget's D minutes
   allow.** Summed one-path line targets × 16 words a line give ~22,700 words of scene dialogue
   against the budget's ~14,800 (116 D minutes × 128 words). **Resolved as a process in audit pass 2
   (F2):** the `SagaImporter` now runs a **word-ceiling validator** per scene and per chapter,
   ceiling = (D minutes × 128) + (K minutes × 90), and fails the import when a chapter is more than
   10% over (unity-technical-design 8.5). Surplus lines are not deleted: they move into the counted
   optional talks. Audit pass 2 already moved about 1,900 words this way (11 new talks, +15
   completionist / +8 typical minutes: side-content 4.1, 6.1, 8; act3 7.10; act4 9.4). Whatever
   gap remains is measured at import, chapter by chapter, not cut by guess at the first playtest.
2. **Eleven duplicates or id clashes** need a decision before Saga files are written
   (section 11). The biggest: SQ19–SQ21 and D1 are designed twice with different step tables
   (act4 §9 and side-content §9–10); Act I dialogue ids use one digit (`dlg_ch1_*`) where every
   other document uses two (`dlg_ch06_*`, `dlg_ch01_holmgang`); and two characters share the
   name Tidburh.

---

## Contents

0. [How to read this document](#0-how-to-read-this-document)
1. [Totals](#1-totals)
2. [Prologue](#2-prologue-the-night-of-wolves)
3. [Act I: Chapters 1–5 and the Act I hubs](#3-act-i-chapters-15-and-the-act-i-hubs)
4. [Act II: Chapters 6–10 and Cyneburh](#4-act-ii-chapters-610-and-cyneburh)
5. [Act III: Chapters 11–13 and the Fens](#5-act-iii-chapters-1113-and-the-fens)
6. [Act IV: Chapters 14–16](#6-act-iv-chapters-1416)
7. [Epilogue and the endings](#7-epilogue-and-the-endings)
8. [Side quests SQ1–SQ21 and the scheduled companion content](#8-side-quests-sq1sq21-and-the-scheduled-companion-content)
9. [Activities A1–D3](#9-activities-a1d3)
10. [Bark sets](#10-bark-sets)
11. [Duplicates and id clashes](#11-duplicates-and-id-clashes)
12. [Voice cast](#12-voice-cast)
13. [Production notes: writing, TTS and recording order](#13-production-notes-writing-tts-and-recording-order)
14. [Changes proposed by this document](#14-changes-proposed-by-this-document)
15. [Open questions](#15-open-questions)
16. [New flags](#16-new-flags)

---

## 0. How to read this document

### 0.1 Columns

| Column | Meaning |
|---|---|
| **Id** | the `CutsceneDef` (`cs_…`), Saga sequence (`dlg_…`) or `BarkSetDef` (`bark_…`) id. *(proposed)* = no document names it yet; the id follows the act4 pattern (`dlg_sq19_twins`) |
| **Ch** | `P` Prologue, `1`–`16` chapters, `H1`–`H5` hubs (world-and-hubs), `SQn` side quest, `A1`–`D3` activities, `E` Epilogue |
| **Type** | see 0.2 |
| **Participants** | speaking characters by name (ids are in the voice cast, section 12). "player" is Aldric/Ulfr |
| **Length** | cutscenes in **seconds** (from the act documents); dialogue in **lines** (the act documents' line targets; "per variant" means each branch has that many) |
| **Choices** | number of choice points: *key* (30 s), *major* (60 s), *timed* (6–15 s), otherwise ordinary (10 s) |
| **Flags** | the main flags the scene **R**eads and **S**ets. Not exhaustive: the Saga importer writes the full dependency list per sequence (unity-technical-design 4.x, `SagaScriptAsset`). Faction and bond changes are left out unless they are the point of the scene |
| **Status** | see 0.2 |

### 0.2 Type and status codes

| Type | Meaning | Unity system |
|---|---|---|
| **TL** | Timeline cutscene: camera and acting fully authored | `TimelineDirector`, `CutsceneDef` |
| **TL→DC** | Timeline that hands off to the dialogue camera for a choice | both |
| **DC** | dialogue scene on the dialogue camera (shot selector, 6 cameras) | `DialogueRunner`, `DialogueShotSelector` |
| **WT** | walk-and-talk: dialogue on the gameplay camera (a DC variant) | `DialogueRunner` |
| **BK** | bark set: one-line shouts, overheard lines, ambient lines; story (combat, stealth) or ambient | `BarkSystem`, `BarkSetDef` |
| **EN** | ending sequence: Epilogue cinematic, vignette talk, saga montage, final image | `EpilogueDirector`, `EndingDef` |
| **MEM** | memory insert: a 15–20 s desaturated Timeline (Haldwick memories #1–#12) | `TimelineDirector` |

| Status | Meaning |
|---|---|
| **DS** | full script in `dialogue-scripts.md` (Scene n) |
| **BP** | full lines in the browser prototype (`file:scene`); port and trim (act1 2.3) |
| **DD** | full lines (or a full shot list with every spoken line) written in a design document |
| **DK** | **needs writing:** a design document has the shot list or beat and the key lines only |
| **NW** | **needs writing:** named or implied only; no lines anywhere |

Combinations are written with `+`, e.g. `BP + DD` = ported prototype scene plus new lines already
written in the act document.

### 0.3 How the totals are worked out

| Quantity | Rule | Source |
|---|---|---|
| Voiced speech rate | 150 words a minute | budget 1.3 |
| Speech in a dialogue (D) minute | ~85% → ~128 words | budget 1.3, act1 2.3 |
| Speech in a cutscene (K) minute | ~60% → ~90 words | budget 1.3 |
| Walk-and-talk | ~50 words per E minute where it runs; assumed on half of all E minutes | act1 2.3 |
| Combat, stealth, shield-wall barks | ~20 words per action minute, no extra time | act1 2.3 |
| Words per line | **16** for dialogue (the prototype measures 17.8 spoken words a line; the trim rule cuts ~10%); **20** for narration; **9** for barks (world-and-hubs 3.7: barks are 5–15 words) | prototype export (section 12.1), this document |
| VO minutes | spoken words ÷ 150 | budget 1.3 |
| One-path cutscene seconds | the act documents' cutscene lengths on the path each chapter's K budget assumes; they match the budget to the minute (section 1.1) | act docs |
| Authored cutscene seconds | every variant counted once at its stated length | act docs |
| Authored words, Prologue and Act I | measured prototype spoken words, all branches (34,987 including 9,195 of "think"), minus unvoiced think lines, minus the trim (10–25%) → ~22,000 | act1 2.3 |
| Authored words, Acts II–IV | one-path words × 2.2 (branch factor: the Act I ratio after trimming is 2.0–2.7) plus the Ch 15 routes and the endings counted route by route | this document |
| Authored words, side content | one route per quest (D 109, K 27 min) × 1.4 for alternative routes (on average 30–40% of a quest's steps differ by route, side-content 3–9) | side-content 14 |

---

## 1. Totals

### 1.1 Cutscenes by act

"One path" seconds are the cutscenes a player sees on the path the budget assumes; they equal
the budget's K column, which is the check that every act document stayed on budget.

| Part | Cutscene ids | One path (s) | Budget K (min) | Authored (s, all variants) | Notes |
|---|---|---|---|---|---|
| Prologue | 8 | 400 | 7 (6.7) | 400 | no variants; choices are inside the cutscenes |
| Act I, Ch 1–5 | 29 (incl. `cs_ch05_hrolf_tally`; the Act I summary screen is optional and not counted) | 1,380 + 25 in D | 23 | 2,055 | `cs_ch01_hrolf_entry` (25 s) is counted in D; the tally's 70 s replace the summary's (audit pass 2, F8) |
| Act II, Ch 6–10 | 25 | 1,260 | 21 | 1,740 | the three baptisms (3 × 120 s since audit pass 2; the procession is walked) are the largest variant set; the Ch 10 recap is optional and not counted |
| Act III, Ch 11–13 | 21 (Ch 13 ally inserts as 4 ids × 3 versions) | 810 (+15 champion intro inside the duel) | 14 (13.5) | 1,485 | `cs_ch13_victory` 180 → 90 s; the Peace is played (`dlg_ch13_peace`) |
| Act IV, Ch 14–16 | 36 | 915 (Ch 15 share-weighted 5.25 min) | 15 (15.25) | 2,410 | Ch 15 has 18 cutscenes across six routes; a player sees 4–5 |
| Epilogue | 12 Timelines + 1 montage | 600 | 10 | 2,280 + ~1,350 montage | 6 endings × (300 s cinematic + 60 s final) + one 240 s montage (cards ~20 s, advance on narration end or input); uneasy variants override their parent (+2 × 60 s) |
| **Critical-path chapters** | **133** | **5,365 (89.4 min)** | **90** | **10,370 Timeline + ~1,350 montage** | |
| Side quests SQ1–21 | 36 | 1,620 one route each (27 min) | 27 (side) | 3,120 | |
| Activities A1–D3 | 5 | 300 (5 min) | 5 (side) | 300 | |
| Memory inserts #1–#12 | 12 *(proposed ids)* | 6 × 18 inside quests' K + 6 × 18 in B4 | (inside I/K) | 216 | B4's six are counted in its I minutes |
| Scheduled companion content (SQ-R1, Leofrun's memory, Sigtrygg's flashback) | 5 | 180 (3 min) | 3 (side) | 180 | `cs_sqr1_outcome` 60 s; `cs_memleofrun_fade` 30 s, `cs_memleofrun_osric` 30 s; `cs_flashback_fire` 30 s, `cs_flashback_boy` 30 s |
| **Whole game** | **191** | | | **~14,080 Timeline (235 min) + ~1,350 montage** | unity-technical-design 4.x expects "~200 `CutsceneDef`s (291 ids referenced)": consistent |

### 1.2 Dialogue scenes and bark sets by act

| Part | Dialogue sequences (ids) | of which variants by branch | Bark sets | One-path lines (targets) | Authored lines (targets, all branches) |
|---|---|---|---|---|---|
| Prologue | 11 | 0 | 2 | 104 + 14 barks | 109 + 14 barks |
| Act I, Ch 1–5 | 62 | 9 (Ch 1 aftermath ×5, Ch 2 decision ×3, Ch 4 tells ×4 as one each) | 7 | 443 | 594 + 82 barks |
| Act II, Ch 6–10 | 44 | 9 | 0 (rumours and thegn barks counted as dialogue in act2) | 523 | 660 |
| Act III, Ch 11–13 | 27 (+ `dlg_ch13_peace`) | 8 | 4 | 168 | 260 + ~96 barks |
| Act IV, Ch 14–16 | 43 | 12 | 2 | 165 | 369 + 32 barks |
| Epilogue (talks) | 40 (6 endings × 6 talks + 4 uneasy) | — | 0 | 30 talk lines + ~50 narration lines | ~200 talk lines + ~360 narration lines |
| **Critical-path chapters** | **227** | | **15** | **~1,485** | **~2,555 + ~225 barks** |
| Side quests SQ1–21 | 103 | route variants inside | 0 | — | ~1,430 (one route each ~1,020) |
| Activities A1–D3 | 56 (+11 talks in audit pass 2) | | 0 | — | ~720 |
| Scheduled companion content | 9 (SQ-R1 5; memory 2; flashback 2) | | 0 | — | ~64 |
| Hub ambient bark sets | — | | 13 *(proposed)* | — | ~585 barks + ~78 overheard scenes (~390 lines) |
| Companion hub bark sets | — | | 10 *(proposed)* | — | ~400 barks |
| Generic enemy and crowd bark sets | — | | 28 *(proposed)* | — | ~375 barks |
| Story bark sets (listed in chapters) | — | | (above) | — | ~225 barks |
| **Whole game** | **395** (227 + 103 + 56 + 9) | | **66** | | **~5,150 dialogue and narration lines + ~1,585 bark lines ≈ 6,800 by line targets; ~7,900 by the word model (1.3)** |

The line targets are the act documents' own; they are not a count of written text. Many are
"per variant" (Ch 1's five holmgang aftermaths, Ch 12's four outcomes) and are multiplied out in
the "authored" column.

### 1.3 Words and VO minutes

| Part | One path (words) | Typical (words) | Completionist, one ending (words) | Authored, all branches (words) | Authored VO (min) |
|---|---|---|---|---|---|
| Critical-path D and K speech | 22,950 (116 D × 128 + 90 K × 90, budget 1.3; audit pass 2) | 22,950 | 22,950 | — | — |
| Walk-and-talk on the critical path | ~1,925 (77 E min × 0.5 × 50) | ~1,925 | ~1,925 | — | — |
| Story barks on the critical path | ~3,260 (163 action min × 20) | ~3,260 | ~3,260 | — | — |
| **Critical path subtotal** | **~28,100** | | | | |
| Prologue + Act I (all branches) | | | | ~22,000 | 147 |
| Act II | | | | ~12,800 (5,820 one path × 2.2) | 85 |
| Act III | | | | ~8,000 (3,654 × 2.2) | 53 |
| Act IV, Ch 14–16 | | | | ~10,800 (Ch 14 ~2,600; Ch 15 six routes ~5,750; Ch 16 with six fates and the Red dawn ~2,450) | 72 |
| Epilogue | | | | ~12,300 (6 × ~1,140 cinematic, talks and final; ~600 uneasy; ~4,900 fate-card pool) | 82 |
| Side quests | | ~10,500 (16,382 × 64% take-up) | ~16,400 | ~22,900 (16,382 × 1.4) | 153 |
| Activities | | ~3,900 (7,874 × 50%; D 58 × 128 + K 5 × 90) | ~7,900 | ~13,400 | 89 |
| Scheduled companion content | | ~770 (1,422 × 54%; D 9 × 128 + K 3 × 90) | ~1,400 | ~1,900 | 13 |
| Side walk-and-talk and barks | | ~2,000 | ~4,000 | (inside the bark rows) | — |
| Hub ambient barks and overheard scenes | | ~2,000 heard | ~2,000 heard | ~11,700 (13 states × 45 barks × 10 words + 13 × 6 scenes × 75 words) | 78 |
| Companion hub barks, generic enemy barks, story bark sets | | (inside the critical-path barks) | | ~8,000 (400 × 10 + 375 × 6 + 225 × 8) | 53 |
| **Total** | **~28,100** | **~45,300** | **~59,800** | **~120,000** (range 110,000–130,000) | **~800 (13.3 h)** |

**How to replace these estimates with counts.** Once the `.saga` files exist, the
`SagaImporter` already writes a line table per sequence (unity-technical-design 6.2, step 4).
Add a word count and a "one path" flag to the import report, and run the story bot
(unity-technical-design 8.4) over 1,000 seeded playthroughs: its median spoken-word count per
chapter replaces the "one path" column, and the line table's total replaces the "authored"
column. If the bot's median is more than 10% above a chapter's D + K word ceiling, trim (act1 2.3
rule 4; budget 7.4).

---
## 2. Prologue: The Night of Wolves

Source: act1 4.7–4.8 (budget: D 6, K 7). Prototype file `prologue.js` (18 scenes, 199 spoken and
thought lines, 2,859 words, all branches). Canon text: `dialogue-scripts.md` Scene 1 (Parts A–E).
The Saga entry sequence is `dlg_pro_start` (unity-technical-design 8.5 reachability root; no
lines; it calls `cs_pro_opening`).

### 2.1 Cutscenes (8; 400 s; every one plays)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_pro_opening` | P | TL | (no lines) Eadwulf, Osric, Cenwulf, Godric, Hwita; hands control to Aldric with no cut | 60 s | 0 | — | DD (act1 4.7 shot list); BP `pro_start` shots |
| `cs_pro_scar` | P | DC + 2 s TL insert | Cenwulf, Aldric, Leofrun (1 line) | 40 s | 0 (choice in `dlg_pro_scar`) | S `scar_given` | DS Scene 1A; BP `pro_scar` |
| `cs_pro_postern` | P | TL | hooded man (Osric), Hwita; Aldric's thought | 60 s | 1 timed (10 s) | R `pro_asked_grandfather`; S `pro_postern_screamed` / `_ran` / `_hwita` | DS Scene 1C; BP `pro_postern` |
| `cs_pro_table` | P | TL→DC | Eadwulf, Hrolf, Sigtrygg, Aldric | 70 s | 1 timed (15 s) | S `name_said` / `stayed_silent` / `spat_at_sigtrygg` | DS Scene 1D; BP `pro_table` |
| `cs_pro_carried` | P | TL | Sigtrygg, Aldric | 50 s | 1 | S `pro_called_for_leofrun` | BP `pro_carried` |
| `cs_pro_871` | P | TL | (no lines) | 35 s | 0 | — | BP `pro_montage_871` (shots) |
| `cs_pro_875` | P | TL | Ulfr (16), Sigtrygg, Eydis (14) | 35 s | 0 | R `pro_eydis_friend` | BP `pro_montage_875` |
| `cs_pro_seven_winters` | P | TL + 10 s card | (no lines) | 50 s | 0 | — | DD (act1 4.7); world-and-hubs 2.6 places it in `L_cs_saga_montage` |

### 2.2 Dialogue scenes and bark sets (11 + 2)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_pro_feast` | P | DC | Eadwulf, Aldric, Godric (song) | 10 lines + song | 1 | S `pro_asked_danes` / `_sword` / `_grandfather` | BP `pro_feast` |
| `dlg_pro_hall_leofrun` | P | DC | Leofrun (4), Aldric, Hwita | 8 | 1 | S `pro_promised_leofrun` / `pro_hwita_trick` / `pro_teased_leofrun` | BP `pro_hall_leofrun` |
| `dlg_pro_hall_osric` | P | DC | Osric, Radbod, Aldric | 9 | 1 | S `pro_took_osric_penny` / `pro_refused_osric_penny` | BP `pro_hall_osric` |
| `dlg_pro_hall_bishop` | P | DC | Bishop Wigmund, Aldric | 8 | 1 | S `pro_confessed_cake` / `pro_lied_cake` | BP `pro_hall_bishop` |
| `dlg_pro_scar` | P | DC | Cenwulf, Aldric, Leofrun | 14 | 1 | S `scar_given` | DS Scene 1A; BP `pro_scar` |
| `dlg_pro_tapestry` | P | DC (hidden listen) | Osric, Eadwulf (overheard), Aldric | 12 | 1 | S `pro_osric_saw_you` (peek) | DS Scene 1B; BP `pro_tapestry` |
| `bark_pro_yard` | P | BK (stealth) | watchmen, Radbod | 8 barks | 0 | R `pro_osric_saw_you` (adds Radbod) | BP `pro_night` (narration turned into barks) |
| `bark_pro_attack` | P | BK (combat) | Cenwulf, Eadwulf, raiders | 6 barks | 0 | — | BP `pro_attack` |
| `dlg_pro_kitchen` | P | DC (alternate route) | Godric, Aldric | 5 | 0 | — | DD (act1 4.8, full lines) |
| `dlg_pro_table` | P | DC (inside `cs_pro_table`) | Hrolf, Sigtrygg, Aldric | 8 | 1 timed | as `cs_pro_table` | DS Scene 1D; BP `pro_table` |
| `dlg_pro_training` | P | WT + DC (trough) | Sigtrygg, Eydis (10), Ulfr (12) | 18 | 4 | S `pro_norse_answer` / `pro_english_answer`, `pro_eydis_friend`, `pro_told_sigtrygg_gate` | BP `pro_training` |
| `dlg_pro_farmstead` | P | DC | Wulfmaer (the Saxon boy), Hrolf, Sigtrygg, Ulfr (16) | 9 | 1 key | S `spared_saxon_boy` / `killed_saxon_boy`; R `pro_wall_held` / `pro_wall_broke` | DS Scene 1E; BP `pro_farmstead` |
| `dlg_pro_ships` | P | WT (on deck) | Sigtrygg, Ulfr (16) | 8 | 1 | — | BP `pro_ships` |

---

## 3. Act I: Chapters 1–5 and the Act I hubs

Sources: act1 5–10; prototype `ch1.js`–`ch5.js`, `hubs.js`; `dialogue-scripts.md` Scenes 2–5.
**Id note:** act1 writes dialogue ids with one digit (`dlg_ch1_arrive`) and cutscene ids with two
(`cs_ch01_arrival`). Section 11, clash 1, proposes two digits for both; this table keeps act1's
spelling so it can be searched.

### 3.1 Chapter 1: Ulfr Sigtryggsson (K 5 = 300 s on one path)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch01_arrival` | 1 | TL | (no lines) Asgeir's horn | 60 s | 0 | — | DD (act1 5.7) |
| `cs_ch01_hrolf_entry` | 1 | DC (counted in D) | Hrolf and his ravens (no lines) | 25 s | 0 | — | DD |
| `cs_ch01_toast` | 1 | TL→DC | Sigtrygg (toast), cut-aways | 120 s | 0 (hands to `dlg_ch1_hammer`) | R `spared_saxon_boy` / `killed_saxon_boy`, `name_said`; S `thor_hammer_given` | DS Scene 2; BP `ch1_toast` |
| `cs_ch01_holmgang` | 1 | TL | Thorvald (the law), Bjarki | 30 s | 0 | — | DD; unity-tech example calls it `cs_ch01_cloak` (clash 2) |
| `cs_ch01_aftermath` | 1 | TL, 4 variants | Hrolf, Bjarki, Sigtrygg | 50 s × 4 | 0 | R `bjarki_dead` / `bjarki_spared` / `ch1_bjarki_ransomed` / `lost_to_bjarki` | DS Scene 2 (after the duel); BP `ch1_after_*` |
| `cs_ch01_end` | 1 | TL | Hrolf | 40 s | 0 | R holmgang result (variant key line) | DD |
| `dlg_ch1_arrive` | 1 | DC | Asgeir, Ulfr | 6 | 1 | — | BP `ch1_arrive` |
| `dlg_ch1_hall_entry` | 1 | WT | Eydis, Ulfr | 6 | 0 | — | BP `ch1_hall_entry` |
| `dlg_ch1_eydis_knives` | 1 | DC (hotspot) | Eydis, Ulfr | 8 (+1 new) | 2 | R `pro_eydis_friend`; S `ch1_beat_eydis_knives` / `ch1_let_eydis_win`, `ch1_asked_eydis_mother` | BP `ch1_hall_eydis` + DD (new line) |
| `dlg_ch1_sigtrygg` | 1 | DC (hotspot) | Sigtrygg, Ulfr | 6 | 1 | — | BP `ch1_hall_sigtrygg` |
| `dlg_ch1_skald` | 1 | DC (hotspot) | Hallbjorn, Ulfr | 7 | 2 | R `pro_promised_leofrun`; S `ch1_skald_haldwick`, `ch1_paid_skald` | BP `ch1_hall_skald` |
| `dlg_ch1_thrall` | 1 | DC (hotspot) | Orm, Gytha, Ulfr | 7 | 1 | S `ch1_defended_gytha` / `ch1_spoke_english_gytha` / `ch1_laughed_at_gytha` | BP `ch1_hall_thrall` |
| `dlg_ch1_godi_invite` | 1 | DC (hotspot) | Thorvald, Ulfr | 4 | 0 | — | BP `ch1_hall_godi` (first part) |
| `dlg_ch1_hrolf` | 1 | DC (forced) | Hrolf, Bjarki, Ulfr | 7 | 1 | S `ch1_defied_hrolf` / `ch1_welcomed_hrolf` / `ch1_stared_hrolf` | BP `ch1_hall_hrolf` |
| `dlg_ch1_hammer` | 1 | DC | Sigtrygg, Ulfr | 3 | 1 | S `ch1_hammer_worn` / `ch1_hammer_kissed` | BP `ch1_toast` |
| `dlg_ch1_insult` | 1 | DC | Bjarki, Ulfr, Thorvald | 9 | 1 key | S `ch1_answer_sword` / `_goat` / `_ignored` | DS Scene 2; BP `ch1_insult` |
| `dlg_ch1_forge` | 1 | DC | Eydis, Ulfr, Sigtrygg (1 line) | 12 | 2 | S `ch1_told_eydis_afraid`; weapon choice | BP `ch1_night`, `ch1_weapon` |
| `dlg_ch1_grove` | 1 | DC | Ulfr (prayer), Thorvald | 8 | 2 | R `pro_confessed_cake`; S `ch1_prayed_thor` / `_christ` / `_none`, `ch1_rune_reading` | BP `ch1_vigil` + `ch1_hall_godi` (rune part) |
| `bark_ch1_holmgang` | 1 | BK (combat) | Bjarki, Eydis, crowd | 10 barks | 0 | R `ch1_answer_goat` / `_ignored` (Bjarki's AI) | BP `ch1_holmgang` |
| `dlg_ch1_after_*` | 1 | DC, 5 variants | Hrolf, Bjarki, Sigtrygg, Eydis | 6–8 per variant | 1 key (the result) + take the axe | S `bjarki_dead` / `bjarki_spared` / `ch1_bjarki_ransomed` / `lost_to_bjarki` + `yielded_to_bjarki` | DS Scene 2; BP `ch1_win`, `ch1_after_kill` / `_spare` / `_ransom` / `_yield` / `_loss` |
| `dlg_ch1_fireside` | 1 | DC | Sigtrygg, Ulfr | 12 | 1 | S `ch1_asked_haldwick` | BP `ch1_fireside` |

### 3.2 Chapter 2: The Monastery Raid (K 5)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch02_open` | 2 | TL | (no lines) | 60 s | 0 | — | DD |
| `cs_ch02_chapel` | 2 | TL→DC | Ulfr, Wynstan | 60 s | 0 | — | DS Scene 3; BP `ch2_chapel` |
| `cs_ch02_decision` | 2 | TL, 3 variants | Hrolf (freed variant), Wynstan; "The fyrd!" | 60 s × 3 | 0 | R `monks_freed` / `monastery_burned` / `wynstan_thrall` | DS Scene 3; BP `ch2_freed` / `_burned` / `_thrall` |
| `cs_ch02_departure` | 2 | TL | (no lines) | 50 s | 0 | — | DD |
| `cs_ch02_voyage_home` | 2 | TL | (no lines) | 30 s | 0 | — | DD |
| `cs_ch02_end` | 2 | TL | (no lines) Cenwulf looks at Ulfr | 40 s | 0 | — | DD |
| `dlg_ch2_oars` | 2 | WT (on deck) | Eydis, Kolbeinn, Asgeir, Hrolf (shouted), Ulfr | 16 | 2 | S `ch2_hrolf_answered` / `ch2_hrolf_mocked`, `ch2_eydis_prayer_joke` | BP `ch2_oars` (trimmed) |
| `bark_ch2_landing` | 2 | BK (combat) | allies, fyrd | 15 barks | 0 | R `spared_saxon_boy` (Kolbeinn) | BP `ch2_landing` + NW (new wave barks) |
| `dlg_ch2_gatefield` | 2 | DC | Asgeir, Cenwulf (grey lay-brother), Eanbald, Kolbeinn, the miller's daughter, Ulfr | 12 | 2 (1 timed) | S `ch2_saved_old_man` / `ch2_old_man_left`, `ch2_let_child_go` / `ch2_stopped_kolbeinn` / `ch2_child_taken` | BP `ch2_gatefield` |
| `dlg_ch2_porch` | 2 | DC | Grim, 2 ravens, Ulfr | 9 | 1 | S `ch2_told_grim_plate` / `ch2_hid_the_plate` | DD (act1 6.8, full lines) |
| `dlg_ch2_chapel` | 2 | DC | Wynstan, Ulfr, old monks | 16 | 2 | S `ch2_wynstan_dead_mother` / `_dont_remember` / `_disarmed`, `ch2_cross_secret` | DS Scene 3; BP `ch2_chapel` |
| `dlg_ch2_archive` | 2 | DC | Wynstan, Ulfr | 10 (with) / 6 (alone) | 1 | S `searched_archive`, `ch2_charter_read`, `ch2_charter_hidden_wynstan`, `ch2_archive_left` → `ch2_charter_burned`; item `charter` | DS Scene 3 (the charter); BP `ch2_archive_with` / `_alone` / `_late` |
| `dlg_ch2_decision` | 2 | DC, 3 variants | Ulfr, Wynstan, Hrolf, Eydis | 8 per variant | 1 key + 1 | S `monks_freed` / `monastery_burned` / `wynstan_thrall` | DS Scene 3; BP `ch2_decision`, `ch2_freed` / `_thrall` / `_burned` |
| `dlg_ch2_camp` | 2 | DC | Hrolf, Sigtrygg, Wynstan, Ulfr | 14 | 2 | R `ch2_told_grim_plate` / `ch2_hid_the_plate`, `ch1_defied_hrolf`; S `ch2_hrolf_suspicion_*`, `ch2_letters_yes` / `_curses` / `_no` | BP `ch2_departure`, `ch2_camp`, `ch2_letters` |
| `dlg_ch2_voyage` | 2 | DC | Eydis, Wynstan, Ulfr | 7 | 1 (translate) | S `ch2_translated_*` | BP `ch2_voyage` |
| `dlg_ch2_night` | 2 | DC | Eydis, Ulfr | 8 | 1 | S `ch2_told_eydis_charter` | BP `ch2_night` |

### 3.3 Chapter 3: The Old Man in Chains (K 4)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch03_homecoming` | 3 | TL | (no lines) | 60 s | 0 | — | DD |
| `cs_ch03_recognition` | 3 | TL→DC | Cenwulf, Ulfr | 60 s | 0 | R `scar_given`; S `met_cenwulf` | DS Scene 4; BP `ch3_pen` |
| `cs_ch03_flash` | 3 | TL (memory style) | Cenwulf (young), Eadwulf, Leofrun (voice) | 60 s | 0 | — | DD; reuses `cs_pro_scar` staging |
| `cs_ch03_release` | 3 | TL, 3 variants | Cenwulf, Sigtrygg | 60 s × 3 | 0 | R `cenwulf_freed` (success / caught) / `cenwulf_bought` | BP `ch3_end`, `ch3_free_success` / `_caught` + DD |
| `cs_ch03_frisian_ship` | 3 | TL (leave route) | (no lines) | 60 s | 0 | R `cenwulf_sold` | DD |
| `dlg_ch3_homecoming` | 3 | DC | Wynstan, Sigtrygg, Ulfr | 8 | 1 | S `ch3_wynstan_collared` / `_no_collar` (thrall path) | BP `ch3_homecoming` |
| `dlg_ch3_evening` | 3 | DC | Thorvald, Ulfr | 5 | 0 | — | BP `ch3_evening` |
| `dlg_ch3_pen` | 3 | DC | Cenwulf, the miller's daughter, Ulfr | 12 | 1 | R `ch2_child_taken`; S `ch3_fed_girl` | DS Scene 4; BP `ch3_pen` |
| `dlg_ch3_questions` | 3 | DC | Cenwulf, Ulfr | 6 per question (4 of 6 asked) | 6 | S `ch3_asked_monastery`, `ch3_asked_leofrun` → `knows_leofrun_alive`, `ch3_asked_men`, `ch3_asked_search`, `ch3_asked_postern`, `ch3_told_ring` | BP `ch3_cenwulf_talk` (contains the "young Wilfrith" name clash, section 11) |
| `dlg_ch3_board` | 3 | DC (thoughts) | Ulfr (2 voiced thoughts), Cenwulf (1) | 3 | 0 | R `pro_osric_saw_you`; S `ch3_memory_board_complete` | NW (act1 lists it as new; no lines) |
| `dlg_ch3_pen_leave` | 3 | DC | Geir, Ulfr | 3 | 0 | — | BP `ch3_pen_leave` |
| `dlg_ch3_reckoning` | 3 | DC (inner voice) | Ulfr | 2 voiced; rest to Journal | 0 | — | BP `ch3_reckoning` |
| `dlg_ch3_wynstan` | 3 | DC | Wynstan, Ulfr | 10 | 1–2 | S `ch3_wynstan_three_things`, `ch3_told_wynstan` | BP `ch3_wynstan_talk` |
| `dlg_ch3_eydis` | 3 | DC | Eydis, Ulfr | 7 | 1 | S `ch3_told_eydis` | BP `ch3_eydis_talk` |
| `dlg_ch3_decide` | 3 | DC | Ulfr | 1 | 1 key | S `cenwulf_freed` / `cenwulf_bought` / `cenwulf_sold` | BP `ch3_decide` |
| `bark_ch3_free` | 3 | BK (stealth) | Geir, household men, Thorvald, Cenwulf | 12 barks | 1 (bluff) | S `ch3_mail_on` / `_off` | BP `ch3_free_prep`, `ch3_free_partial` |
| `dlg_ch3_free_end` | 3 | DC | Cenwulf, Sigtrygg, Ulfr | 8 | 1 (gift) | S `ch3_gave_seax` / `_silver` / `_cloak` | BP `ch3_free_success`, `ch3_free_caught` |
| `dlg_ch3_buy` | 3 | DC | Sigtrygg, Ulfr | 8 | 1 | S `ch3_hammer_traded` / `ch3_owes_sigtrygg` | BP `ch3_buy` |
| `dlg_ch3_folkmar` | 3 | DC | Folkmar, Orm or the steersman, Cenwulf, Ulfr | 12 | 1 key | R `sq_thrall_orm_price`; S `ch3_folkmar_debt` / `ch3_folkmar_wager` | DD (act1 7.8, full lines) |
| `dlg_ch3_leave` | 3 | DC | Cenwulf (across the water), Ulfr | 5 | 0 | S `ch3_left_cenwulf_watched` | BP `ch3_leave` |

### 3.4 Chapter 4: The Spear-Thing (K 4)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch04_open` | 4 | TL | (no lines) | 60 s | 0 | — | DD |
| `cs_ch04_thing` | 4 | TL→DC | Ottar, Hrolf | 60 s | 0 | — | DD; BP `ch4_thing` |
| `cs_ch04_reveal` | 4 | TL→DC | Osric (face first shown), Hrolf | 90 s | 0 (seax choice follows) | R `ch3_memory_board_complete` (flash timing); S `knows_osric_traitor`, `heard_finish_it` | DS Scene 5; BP `ch4_reveal` |
| `cs_ch04_partial` | 4 | TL (partial branch) | Osric (half seen), Hrolf | 90 s | 0 | S `knows_osric_traitor` | BP `ch4_partial` |
| `cs_ch04_ring_only` | 4 | TL (caught branch) | hooded man (no lines) | 60 s | 0 | S `ch4_saw_ring_only` (act2 A2-5 read) | DD |
| `cs_ch04_end` | 4 | TL | (no lines) | 30 s | 0 | — | DD |
| `dlg_ch4_arrival` | 4 | WT | Eydis, Wynstan, Ulfr | 6 | 0 | R `ch3_folkmar_wager` (1 Eydis line) | BP `ch4_arrival` |
| `dlg_ch4_cenwulf_jorvik` | 4 | DC | Cenwulf (pilgrim), Ulfr | 8 | 1 | R `cenwulf_freed` / `_bought` | BP `ch4_cenwulf_jorvik` |
| `dlg_ch4_market` | 4 | DC (visit) | Wigbert, grain-seller, Wynstan, Ulfr | 9 | 2 | S `ch4_psalter_bought` / `_tricked`, `ch4_arg_harvest`, `ch4_did_market` | BP `ch4_market` + NW (2 grain-seller lines) |
| `dlg_ch4_sigtrygg_tent` | 4 | DC (visit) | Sigtrygg, Ulfr | 8 | 1 | S `ch4_arg_tally`, `ch4_did_sigtrygg` | BP `ch4_sigtrygg_tent` |
| `dlg_ch4_eydis_river` | 4 | DC (visit) | Eydis, Ulfr | 9 | 2 | R `eydis_romance`; S `ch4_eydis_told_leofrun`, `ch4_eydis_kissed`, `ch4_arg_jarls` | BP `ch4_eydis_river` |
| `dlg_ch4_hrolf_ships` | 4 | DC (visit) | Hrolf, Grim, the baker's boy, Ulfr | 8 | 1 | S `ch4_hrolf_greeted` / `_cold`, `ch4_saw_messenger`, `ch4_arg_ships` | BP `ch4_hrolf_ships` |
| `dlg_ch4_debate` | 4 | DC (debate mode) | Ottar, Arnbjorn, Hrolf, Hauk, Sigtrygg, Bjarki (if alive), Ulfr | 18 | 4 rounds (final key) | R `ch4_arg_*`, `bjarki_dead`; S `ch4_hinted_traitors`, `ch4_stood_with_*`, `ch4_turned_on_hrolf`, `argued_for_war` / `argued_against_war` / `ch4_thing_silent` | BP `ch4_thing`, `ch4_debate`, `ch4_silent`, `ch4_vote` + DD (round 3 lines) |
| `dlg_ch4_after_thing` | 4 | DC | Arnbjorn, Ulfr | 6 | 1 | S `ch4_arnbjorn_ring` / `ch4_arnbjorn_respect` | BP `ch4_after_thing` |
| `dlg_ch4_night` | 4 | DC | Eydis, Ulfr | 5 | 2 | S `ch4_eydis_came`; wool or mail | BP `ch4_night` |
| `bark_ch4_bathhouse` | 4 | BK (stealth, overheard) | Osric, Hrolf (7 overheard lines), Grim, ravens (6 barks) | 7 lines + 6 barks | 0 | S `heard_finish_it` (all 7 heard) | DS Scene 5; BP `ch4_follow`, `ch4_reveal`, `ch4_partial` |
| `dlg_ch4_caught` | 4 | DC (caught branch) | Grim, Eydis, Ulfr | 6 | 1 | R `ch2_told_grim_plate`, `ch4_eydis_came` | BP `ch4_caught` |
| `dlg_ch4_dawn` | 4 | DC | Hrolf, Sigtrygg, Ulfr | 8 | 0 | R `pro_told_sigtrygg_gate` ("Children dream" echo) | BP `ch4_dawn` |
| `dlg_ch4_tell_*` | 4 | DC, 4 variants (1 on the path) | Eydis / Wynstan / Cenwulf / Sigtrygg, Ulfr | 8 each | 1 key | S `ch4_told_eydis` / `_wynstan` / `_cenwulf` (+ `ch4_cenwulf_tells_wessex`) / `_sigtrygg` (+ `ch4_sigtrygg_pressed`) / `ch4_kept_secret` | BP `ch4_tell_eydis` / `_wynstan` / `_cenwulf` / `_sigtrygg` |

### 3.5 Chapter 5: The Ford at Ashby Ridge (K 5)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| (march opening) | 5 | camera rails in play | (no lines) | 0 (playable) | 0 | — | DD (act1 9.7) |
| `cs_ch05_dawn` | 5 | TL | Hrolf ("RAVENS!") | 30 s | 1 timed (battle cry, 10 s) | R items `thor_hammer` / cross; S `ch5_battle_odin` / `_prayer` / `_both` | DD; BP `ch5_battle_morning` |
| `cs_ch05_betrayal` | 5 | TL, 2 variants | Eydis | 50 s × 2 | 0 | R `eydis_saw_betrayal` | DD; BP `ch5_battle_*` |
| `cs_ch05_struck_down` | 5 | TL | memory voice (Cenwulf) | 25 s | 0 | — | DD |
| `cs_ch05_aftermath` | 5 | DC inside TL | Saebald, Beornoth, Ulfr | 105 s | 2 key (inside `dlg_ch5_aftermath`) | R `ch5_held_*` | BP `ch5_aftermath` (first half) |
| `cs_ch05_cart` | 5 | TL | Beornoth (hymn), Ulfr (1 thought) | 20 s | 0 | — | DD |
| `cs_ch05_hrolf_tally` | 5 | TL + card | Grim, Hrolf (no lines from Sigtrygg) | 70 s | 0 | — | DD (act1 5.4, 5-shot list; audit pass 2, F8) |
| `cs_ch05_act1_summary` *(proposed id)* | 5 | UI, **optional, not counted** (skippable; offered from the pause menu) | (no voice; ~12 summary lines on screen) | (70 s, uncounted) | 0 | R Act I choice flags | BP `act1_end` (text) |
| `dlg_ch5_road` | 5 | WT | Wynstan, Eydis, Ulfr | 8 | 1 (translate) | R `ch2_translated_wicked`; S `ch5_translate_true` / `_kind` / `_wicked` | BP `ch5_road` |
| `bark_ch5_looters` | 5 | BK (combat) | looters, Ulfr | 8 barks | 0 | — | NW |
| `dlg_ch5_village` | 5 | DC | Grim, the old woman, Ulfr, Wynstan (after) | 9 | 1 key | S `ch5_village_saved` / `_claimed` / `_left` | BP `ch5_village` |
| `bark_ch5_chase` | 5 | BK (chase) | Cuthwine, Ulfr | 4 | 0 | S `ch5_scout_outran` (if lost) | DD (act1 9.8, full lines) |
| `dlg_ch5_scout` | 5 | DC | Hrolf, Cuthwine, Ulfr | 10 | 2 (1 key) | S `ch5_scout_true` / `_soft`, `ch5_spared_scout` / `ch5_scout_died` | BP `ch5_scout` |
| `dlg_ch5_camp` | 5 | DC | Grim, Hrolf, Sigtrygg, Arnbjorn, Ulfr | 10 | 1 | R `ch4_arnbjorn_respect`; S `ch5_warned_hrolf` / `ch5_asked_sigtrygg_wall` | BP `ch5_camp` |
| `dlg_ch5_camp_eydis` | 5 | DC (2 of 4 talks on the path) | Eydis, Ulfr | 8 | 1 | S `ch5_eydis_night` / `ch5_eydis_close` | BP `ch5_camp_eydis` |
| `dlg_ch5_camp_wynstan` | 5 | DC (talk) | Wynstan, Ulfr | 8 | 1–2 | S `ch5_wynstan_name_aldric` / `_ulfr` / `_both` | BP `ch5_camp_wynstan` |
| `dlg_ch5_camp_sigtrygg` | 5 | DC (talk) | Sigtrygg, Ulfr | 9 | 2 | R `ch3_hammer_traded`; S `ch5_sigtrygg_almost`, `ch5_hammer_returned` | BP `ch5_camp_sigtrygg` |
| `dlg_ch5_camp_river` | 5 | DC (talk) | the Saxon sentry, Ulfr | 7 | 1–2 | S `ch5_spoke_across_river` | BP `ch5_camp_river` |
| `bark_ch5_wall` | 5 | BK (shield-wall) | Eydis, Grim, Hrolf, Saxons, Ulfr | 20 barks | 1 (the shout) | R `ch5_warned_hrolf`, `ch5_spared_scout`; S `ch5_held_short` / `_mid` / `_long`, `eydis_saw_betrayal`, `ch5_covered_eydis`, `ch5_shouted_warning` | BP `ch5_battle_morning` + DD (the shout) |
| `dlg_ch5_aftermath` | 5 | DC (inside `cs_ch05_aftermath`) | Saebald, Beornoth, Ulfr | 12 (trimmed from ~30) | 2 key | S `ch5_told_beornoth_aldric` / `_ulfr` / `_silent`, `ch5_named_hrolf`, `captured_by_beornoth` | BP `ch5_aftermath`; the second half moves to `dlg_ch06_walk` (act1 change 6) |

**Counting rule.** `cs_ch05_aftermath` and `dlg_ch5_aftermath` are one scene: its 105 s are
counted once, in K. The same applies to `cs_pro_table` / `dlg_pro_table` and `cs_ch01_toast` /
`dlg_ch1_hammer`.

### 3.6 Act I hubs (winter `hub_winter`, spring `hub_spring`)

The hearth talks are activity A1 (section 9). Only the scene that belongs to a chapter's minutes
is listed here.

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_hub_s_empty_pen` | H1 (spring; Ch 3 leave route) | DC | Wynstan (or Eydis if `bond.eydis` ≥ 3), Ulfr | 8 | 0 | R `cenwulf_sold`; S `hub_s_pen_mark`, `hub_s_empty_pen_done` | DD (act1 7.8, full lines); **duplicates A1 S2 `hub_s_pen`** (clash 5) |

---
## 4. Act II: Chapters 6–10 and Cyneburh

Source: act2 4.7–8.9, 9.3–9.4. Canon text: `dialogue-scripts.md` Scenes 6 (Before the King),
7 (The Loving Uncle) and 8 (Eydis at the River). Every Act II scene is new except those three;
act2 writes key lines in full for most new scenes, so most rows are **DK** (key lines written,
the rest needs writing).

### 4.1 Chapter 6: Heathen in a Christian Hall (K 5)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch06_cart` | 6 | TL | Ceolberht, Beornoth | 60 s | 0 | — | DD (act2 4.8, shots and key lines) |
| `cs_ch06_hall_entry` | 6 | TL→DC | (no lines) Eadric, Aethelhard, Wynstan, Saebald | 60 s | 0 | — | DD |
| `cs_ch06_baptism_accept` | 6 | TL (variant) | Aethelhard | 120 s | 0 | R `a2_baptized_true`, `a2_hammer_on_altar` | DD |
| `cs_ch06_baptism_pretend` | 6 | TL (variant) | Aethelhard; on-screen thought | 120 s | 0 | R `a2_baptized_false`, `trust.wynstan` | DD |
| `cs_ch06_baptism_refuse` | 6 | TL (variant) | Aethelhard, Eadric, Tosti, Bersi, Heahmund | 120 s | 0 | R `a2_baptism_refused`, `a2_honest_with_eadric` | DD |
| `dlg_ch06_walk` | 6 | WT | Beornoth, Saebald, Cuthwine or Cenwulf, a child, townsfolk | 25 | 1 small | R `ch5_spared_scout`, `ch5_spoke_across_river` (moved from Ch 5, act1 change 6) | DK (act2 4.7) + BP `ch5_aftermath` second half |
| `dlg_ch06_king` | 6 | DC | Eadric, Aethelhard, Beornoth, Wynstan, player | 55 | key C6.1; C6.3 (thrall path) | R item `charter`, `monks_freed`, `trust.wynstan`, `ch4_cenwulf_tells_wessex`, `wynstan_thrall`; S `a2_claimed_aldric` / `a2_claimed_ulfr` / `a2_honest_with_eadric`, `a2_identity_backed`, `a2_objected_to_release` | DS Scene 6 (first half) + DD (additions) |
| `dlg_ch06_yard` | 6 | DC + BK | Beornoth, thegns | 14 + barks | 0 | S yard test result (`a2_yard_test_won`) | DK |
| `dlg_ch06_baptism` | 6 | DC | Aethelhard, Eadric, Wynstan, player | 20 | key C6.2; C6.2b | R `thor_hammer_given`, `ch3_hammer_traded`, `ch1_prayed_christ`; S `a2_baptized_true` / `a2_baptized_false` / `a2_baptism_refused`, `a2_hammer_on_altar`, `a2_lied_to_wynstan` | DS Scene 6 (the baptism) + DD (renunciation) |
| `dlg_ch06_wynstan` | 6 | DC | Wynstan | 16 | 1 small | — | DK |
| `dlg_ch06_hereswith` | 6 | DC | Abbess Hereswith | 12 | 0 | — | DK |
| `dlg_ch06_rumours` | 6 | BK (overheard pairs; act2 lists it as dialogue) | 5 townsfolk pairs | 5 × 6 | 0 | R `ch5_named_hrolf`, `ch5_held_long`, `ch4_cenwulf_tells_wessex`; S `a2_heard_gate_boots` | DD (act2 4.7, core line per pair); NW (the other 5 lines per pair) |

### 4.2 Chapter 7: The Ealdorman's Welcome (K 4)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch07_arrival` | 7 | TL→DC | herald, Osric | 120 s | 0 | — | DS Scene 7 (opening) + DD |
| `cs_ch07_lookback` | 7 | TL (music) | (no lines) | 60 s | 0 | S `a2_parole_lifted` (world-and-hubs W8) | DD |
| `cs_ch07_cup` | 7 | TL with 15 s playable | Hereswith | 60 s | 0 | R `a2_osric_warned` (variant timing) | DD |
| `dlg_ch07_embrace` | 7 | DC | Osric, player, court barks | 20 | key C7.1 | R `knows_osric_traitor`, `ch4_saw_ring_only`, `pro_took_osric_penny`; S `a2_played_along` / `a2_pushed_osric` / `a2_osric_warned` | DS Scene 7 + DD (A2-1 "Sixteen years", the penny) |
| `dlg_ch07_leofrun` | 7 | DC | Osric, Leofrun, player | 16 | C7.2 | R `pro_promised_leofrun`, `knows_leofrun_alive`; S `a2_met_leofrun`, `a2_leofrun_promise_kept` | DS Scene 7 (Leofrun) + DD |
| `dlg_ch07_wilfrith` | 7 | DC | Wilfrith | 10 | 1 | — | DK |
| `dlg_ch07_beornoth_feast` | 7 | DC | Beornoth | 8 | 0 | — | DK |
| `dlg_ch07_wynstan_feast` | 7 | DC | Wynstan | 8 | 0 | gives the *Steward and gate-captain* card | DK |
| `dlg_ch07_infirmary` | 7 | DC | Hereswith, Wynstan | 12 | 0 | opens the tablet | DK |
| `dlg_ch07_witnesses` | 7 | DC (investigation) | 6 witnesses | 6 × 6 | Ask / Press | tablet cards | DK (act2 5.5) |
| `dlg_ch07_bassa` | 7 | DC | Bassa | 10 | 1 | — | DK |
| `dlg_ch07_herbwives` | 7 | DC (investigation) | Mother Hunig, Breguswith, Tette | 3 × 4 + 6 | accusation | S `a2_tette_found` | DK |
| `dlg_ch07_cynewald` | 7 | DC | Cynewald, Osric, player | 16 | C7.4 | S `a2_poison_trail`, `a2_poison_accused_early` | DD (act2 5.8 key lines) |
| `dlg_hub_cenwulf_arrives` | H3 (after Ch 7) | DC | Cenwulf, player | ~6 | 0 | R `cenwulf_freed` / `cenwulf_bought` | DK (act2 5.10, one line) |

### 4.3 Chapter 8: The King's Errand (K 4)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch08_eydis_turns` | 8 | TL | Eydis | 60 s | 0 | — | DS Scene 8 + DD |
| `cs_ch08_river_ravens` | 8 | TL inside the dialogue | (no lines) Skuli | 60 s | 0 | — | DD |
| `cs_ch08_capture` | 8 | TL (branch) | Eydis | 60 s | 0 | R `eydis_saw_betrayal`; S `a2_eydis_captured` | DS Scene 8 + DD |
| `cs_ch08_freed` | 8 | TL (branch) | Eydis | 60 s | 0 | S `a2_eydis_freed`, `a2_eydis_witness`, item `eydis_wire` | DS Scene 8 + DD |
| `cs_ch08_bargain` | 8 | TL (branch) | Eydis | 60 s | 0 | S `a2_eydis_bargain`, `a2_eydis_witness` | DS Scene 8 + DD |
| `cs_ch08_return` | 8 | TL, 4 line variants | Eadric | 60 s | 0 | R branch flags, `a2_beornoth_covered` | DD |
| `dlg_ch08_test` | 8 | DC | Eadric, Beornoth, player | 12 | 1 small | R `a2_claimed_ulfr` (sharper test) | DK |
| `dlg_ch08_ride` | 8 | WT (mounted) | Beornoth, player | 22 | 2 small | — | DK |
| `dlg_ch08_river` | 8 | DC | Eydis, Beornoth, player, Skuli (bark) | 30 | key C8.1 | R Kin / Crown ≥ 10 (bargain), `sq_wager_won`, `eydis_saw_betrayal`; S `a2_eydis_captured` / `a2_eydis_freed` / `a2_eydis_bargain`, `a2_beornoth_covered`; C8.2 `a2_kolbeinn_spared` | DS Scene 8 + DD (additions) |
| `dlg_ch08_translation` | 8 | DC (bargain branch) | Beornoth, Eydis, player | 12 | 3 translations | — | DD (act2 6.7, full lines) |
| `dlg_ch08_look` | 8 | DC, 3 variants | Beornoth, player | 8 per branch | 1 | — | DK |
| `dlg_ch08_return` | 8 | DC, 3 variants | branch-dependent | 8–10 | 1 | — | DK |

### 4.4 Chapter 9: Proof (K 4)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch09_witan_opens` | 9 | TL | Osric | 60 s | 0 | — | DD |
| `cs_ch09_judgment_of_god` | 9 | TL | Sigeweard; bishop or Wynstan blessing | 60 s | 0 | R `a2_baptism_refused`, `trust.wynstan` | DD |
| `cs_ch09_horns` | 9 | TL | Eadric | 60 s | 0 | — | DD |
| `cs_ch09_too_calm` | 9 | TL + card | (no lines) | 60 s | 0 | — | DD |
| `dlg_ch09_board` | 9 | DC (case tutorial) | Wynstan, player | 14 | 0 | — | DK |
| `dlg_ch09_witness_cenwulf` | 9 | DC (1 of 4) | Cenwulf, player | 8–10 | C9.1 | S `a2_witness` = `cenwulf` | DK |
| `dlg_ch09_witness_ealhstan` | 9 | DC (1 of 4) | Ealhstan, player | 8–10 | C9.1 | R `sq_hermit_*`; S `a2_witness` = `ealhstan` | DK |
| `dlg_ch09_witness_eydis` | 9 | DC (1 of 4) | Eydis, player | 8–10 | C9.1 | R `a2_eydis_witness`; S `a2_witness` = `eydis` | DK |
| `dlg_ch09_witness_self` | 9 | DC (1 of 4) | Wynstan, player | 8–10 | C9.1 | S `a2_witness` = `self` | DK |
| `dlg_ch09_feast_challenge` | 9 | DC (drinking route) | Osric, Eadric, player | 10 | stake | R `a2_played_along` / `a2_pushed_osric`; S `a2_ring_how` | DK |
| `dlg_ch09_bribe_bassa` | 9 | DC (bribe route) | Bassa, player | 8 | price, decoy | S `a2_ring_how` | DK |
| `dlg_ch09_bribe_tidwine` | 9 | DC (bribe route) | Tidwine, player | 8 | price, decoy | S `a2_ring_how` | DK |
| `dlg_ch09_thief` | 9 | DC (defence route) | a hired knife, player | 4 | spare / finish | S `a2_theft_bloody` (lethal) | DK |
| `dlg_ch09_witan` | 9 | DC (case mode) | Eadric, Osric, Aethelhard, Wighelm, Sigeweard, Wynstan, Beornoth, the witness, player | ~40 | order, 3 rebuttals, last word | R `a2_identity_backed`, `a2_claimed_ulfr`, `a2_honest_with_eadric`, `a2_poison_trail`; S `a2_case_strength`, `a2_cynewald_hanged` | DK (act2 7.5) |
| `dlg_ch09_yield` | 9 | DC | Waldric, Beornoth, player | 6 | C9.6 key | S `a2_waldric_spared` | DD (act2 7.7 lines) |
| `dlg_ch09_horns` | 9 | DC | Eadric, Osric, Beornoth, player | 12 | 1 small | — | DK |

### 4.5 Chapter 10: Twelfth Night (K 5)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch10_verdict` | 10 | TL | Eadric (variants by case strength) | 60 s | 0 | R `a2_case_strength` | DD |
| `cs_ch10_gates` | 10 | TL | Osric, Beornoth | 60 s | 0 | — | DD |
| `cs_ch10_three_fires` | 10 | TL | Hrolf ("Next time, whelp.") | 30 s | 0 (C10.1 follows) | — | DD |
| `cs_ch10_rescue_king` | 10 | TL (branch) | Eadric (twist 4 line) | 60 s | 0 | S `a2_saved_king` | DD |
| `cs_ch10_rescue_leofrun` | 10 | TL (branch) | Osric (twist 4 line), Leofrun | 60 s | 0 | S `a2_saved_leofrun` | DD |
| `cs_ch10_rescue_wynstan` | 10 | TL (branch) | Wynstan | 60 s | 0 | S `a2_saved_wynstan` | DD |
| `cs_ch10_dawn` | 10 | TL + title card; Osric's ship leaving the water-gate (the new fact, audit pass 2, F8) | (no lines) | 90 s | 0 | — (the Act II recap cards are optional, skippable and not counted) | DD |
| `dlg_ch10_feast` | 10 | DC (4 talk spots) | Eadric, Leofrun, Wynstan, Beornoth, Wilfrith, Osric (1 line), player | 4 × 3–5 | 2 small | R `sq_letters_*` (SQ10 meeting 4 at the feast) | DK |
| `dlg_ch10_three_fires` | 10 | DC | Beornoth, player | 3 | C10.1 key | S `a2_saved_king` / `a2_saved_leofrun` / `a2_saved_wynstan` | DK |
| `dlg_ch10_eydis` | 10 | DC (if captured) | Eydis, player | 3 | 1 small | R `a2_eydis_captured`; S `a2_eydis_escaped` | DK |
| `dlg_ch10_dawn` (container) → `dlg_ch10_dawn_king` / `_leofrun` / `_wynstan` | 10 | DC, 3 variants | the saved person, player | 8–10 | 1 small | R C10.1 result | DD (act2 8.8 key lines) |
| `dlg_ch10_remembers` | 10 | DC | the two not saved, player | 3 each | 1 small | R C10.1 result | DK |
| `dlg_ch10_king_decides` | 10 | DC | Eadric, Beornoth, player | 5 | 0 | — | DK |

### 4.6 Cyneburh hub scenes outside the chapters

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_ch08_cell_1`, `dlg_ch08_cell_2` *(proposed ids)* | H3 (if `a2_eydis_captured`) | DC | Eydis, player | ~16 each (2 min) | 1 each | R `a2_eydis_captured`; replace B1 talks 4 and 6 | DK (act2 6.10) |

Court conversations B1 and memories B4 are in section 9.

---

## 5. Act III: Chapters 11–13 and the Fens

Source: act3 4.8–6.10, 7.10. Canon text: `dialogue-scripts.md` Scene 9 (Sigtrygg's Truth): act3
keeps 26 of its lines and adds 19.

### 5.1 Chapter 11: The Fen Kingdom (K 3)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch11_reeds` | 11 | TL + act and chapter cards | (no lines) | 60 s | 0 | R `a2_saved_king` (Eadric's sling) | DD |
| `cs_ch11_hartsey` | 11 | TL | Eadric | 60 s | 0 | — | DD |
| `cs_ch11_hurdle_fire` | 11 | TL (branch A) | Cudda, Mildgyth (bark) | 60 s | 0 | R `a3_fen_scouts` | DD |
| `cs_ch11_informer` | 11 | DC inside TL (branch B1) | Beonna or Bersi | 60 s | 1 (fate) | R `sq_hostages_ignored`; S `a3_informer_caught` | DD |
| `cs_ch11_night_raid` | 11 | TL (branches B2, C) | Beornoth (bellow) | 60 s | 0 | R `sq_cliffs_lantern` (memory insert) | DD |
| `dlg_ch11_punt` | 11 | WT (punt) | Wynstan, Beornoth, Leofrun or Eadric | 8 | 0 | R `a2_saved_leofrun` / `a2_saved_king` | DD (act3 4.8 lines) |
| `dlg_ch11_council` | 11 | DC | Eadric, Aethelhard, Beornoth, Mildgyth, player | 16 | 1 + 1 key | S `a3_war_way` | DD (key lines) |
| `dlg_ch11_leofrun` | 11 | DC (if saved) | Leofrun, player | 6 | 1 key | R `a2_saved_leofrun`, `bond.leofrun`; S `a3_told_leofrun_truth` | DD |
| `dlg_ch11_camp_face` | 11 | DC (replaces the above), 5 versions | Cenwulf / Cuthwine / Tosti / Bersi / Wynstan, player | 5 | 0–1 | R `cenwulf_*`, `ch5_spared_scout`, `sq_hostages_*` | NW |
| `dlg_ch11_skates` | 11 | WT (skating) | Mildgyth, player | 6 | 0 | — | DK |
| `bark_ch11_foragers` | 11 | BK + 1 choice | Hogni, foragers, Mildgyth, player | 12 barks | 1 | S `a3_foragers_fate` | DD (act3 4.8 lines) |
| `dlg_ch11_eels` | 11 | DC | Mildgyth, player | 4 | 1 | S `a3_eel_payment` | DK |
| `dlg_ch11_wain` | 11 | DC | Ecgbald (message), Wynstan, player | 4 | 1 | S `a3_forge` (bell choice, beat 7) | DK |
| `dlg_ch11_boats` | 11 | DC | Mildgyth, a boatwright, Beornoth, player | 6 | 1 key | S `a3_boats_how` | DK |
| `dlg_ch11_scouts` | 11 | DC (branch A) | Mildgyth, Cudda, player | 5 | 0–1 | S `a3_fen_scouts` | DK |
| `dlg_ch11_informer` | 11 | DC (branch B) | Mildgyth, Beonna or Bersi, Wilburh, Ceolwine, player | 10 | 1 key + 1 | S `a3_informer_caught` / `a3_wrong_accused` | DK |
| `dlg_ch11_betrayed` | 11 | DC (branch C) | Beornoth, Eadric, player | 6 | 1 | — | DK |
| `dlg_ch11_truce_request` | 11 | DC | Eadric, player (Wynstan present) | 6 | 1 | S `a3_truce_requested`, `a3_truce_messenger` | DD (act3 4.8 lines) |

### 5.2 Chapter 12: Sigtrygg's Truth (K 5)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch12_swanholm` | 12 | TL + card | (no lines) Sigtrygg, Kolbeinn | 45 s | 0 | — | DD |
| `cs_ch12_ring` | 12 | DC inside TL | Sigtrygg ("I knew.") | 30 s | 0 | R item `boar_ring` or `charter` | DS Scene 9 + DD |
| `cs_ch12_the_hall` | 12 | TL (memory, Sigtrygg's eyes) | (no lines) | 75 s | 0 | R `hub_w_asked_finding` (the bite) | DD |
| `cs_ch12_silence` | 12 | DC (no lines) | — | 30 s | 0 (the major choice follows) | — | DD |
| `cs_ch12_forgive` | 12 | TL (outcome) | Sigtrygg, Kolbeinn | 60 s | 0 | S `a3_sigtrygg_forgiven` | DS Scene 9 + DD |
| `cs_ch12_reject` | 12 | TL (outcome) | (no lines) | 60 s | 0 | S `a3_sigtrygg_rejected` | DS Scene 9 + DD |
| `cs_ch12_kill` | 12 | TL (outcome) | Sigtrygg ("Tell Eydis..."), Kolbeinn | 60 s | 1 (the Grey Wolf) | S `a3_sigtrygg_killed`, `a3_grey_wolf_taken` | DS Scene 9 + DD |
| `cs_ch12_bind` | 12 | TL (outcome) | Sigtrygg, Kolbeinn | 60 s | 1 timed (cut his bonds) | S `a3_sigtrygg_captive`, `a3_sigtrygg_unbound` | DD |
| `cs_ch12_return` | 12 | TL, 4 variants | Eadric, Sigtrygg (bind variant) | 60 s | 0 | R the outcome | DD |
| `dlg_ch12_arrow` | 12 | DC | Beornoth, Wynstan, the messenger (Tosti / forager / Hogni / punt-woman), player | 7 | 0 | R `a3_truce_messenger` | DD (act3 5.8 lines) |
| `dlg_ch12_crossing` | 12 | WT (skating) | Wynstan, player | 6 | 0 | — | DD |
| `dlg_ch12_truth` | 12 | DC | Sigtrygg, player (Wynstan far off) | 45 (26 kept + 19 new) + conditionals | 2 + 1 major | R `a2_baptized_*`, `spat_at_sigtrygg`, A3 tafl hints, `sq_thrall_confessed`; S `a3_sigtrygg_knows_leofrun`; the major choice | DS Scene 9 + DD (act3 5.8, new lines in full) |
| `bark_ch12_ambush` | 12 | BK (combat) | Grim, ravens, Sigtrygg, Kolbeinn, Wynstan | 16 barks | 1 timed (bind) | — | DD |
| `dlg_ch12_search` | 12 | DC (thoughts) | player (thoughts), Wynstan | 3 | 0 | item: Grim's raven arm-ring | DD |
| `bark_ch12_return` | 12 | BK (ambient) | camp barks by outcome | 8 | 0 | R the outcome | NW |

### 5.3 Chapter 13: The Whitestone Hill (K 7)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch13_march` | 13 | TL + card | Aethelhard (if exposed); Wynstan's letter (if left) | 60 s | 0 | R `a3_bell_returned`, `a3_baptism_confessed`, `a3_baptism_told_bishop`, `a3_wynstan_left`; S `a3_baptism_exposed` | DD |
| `cs_ch13_ally_kin` *(proposed id)* | 13 | TL, 3 versions | (horn; no lines) | 45 s | 1 (blow the horn, 5 s) | R `a3_sigtrygg_forgiven`; Kin tier | DD (act3 6.6) |
| `cs_ch13_ally_folk` *(proposed id)* | 13 | TL, 3 versions | Mildgyth (bark) | 45 s | 0 | R Folk tier; S `a3_fen_archers` | DD |
| `cs_ch13_ally_church` *(proposed id)* | 13 | TL, 3 versions | monks singing; Wynstan | 45 s | 0 | R Church tier, `a3_wynstan_left`; S `a3_relics_carried` | DD |
| `cs_ch13_ally_crown` *(proposed id)* | 13 | TL, 3 versions | Eadric | 45 s | 0 | R Crown tier; S `a3_huscarls_held` | DD |
| `cs_ch13_champion` | 13 | TL (inside the duel) | (no lines) | 15 s | 0 | R `lost_to_bjarki` / `bjarki_dead` (champion) | DD |
| `cs_ch13_victory` | 13 | TL (the flight north and the outlawing; the translation choice moved to `dlg_ch13_peace`) | Arnbjorn, Eadric | 90 s | 0 | R `a3_chased_rout`, `a3_sigtrygg_released`, `a3_pleaded_for_sigtrygg`, `a3_sigtrygg_forgiven`, `a3_leofrun_went` / `_taken`, `a3_boats_how`; S `a3_grey_wolf_given` | DD |
| `dlg_ch13_peace` | 13 | DC, playable at the white stone (audit pass 2, F11) | Eadric, Arnbjorn, player, Sigtrygg / Kolbeinn, a messenger (Leofrun's news) | ~16 (~225 words) | 1 (`a3_peace_translation`) | R `a3_boats_how`, `a3_leofrun_went` / `_taken`, `a3_sigtrygg_*`; S `a3_boats_returned` (if `oath`) | DD (act3 6.4 beat 8) |
| `dlg_ch13_eve_plea` | 13 | DC (priority 1) | Eydis, player (Eadric if the plea goes to him) | 10 | 1 key | R `a3_sigtrygg_captive`, `a3_sigtrygg_unbound`; S `a3_pleaded_for_sigtrygg` | DK |
| `dlg_ch13_eve_vow` | 13 | DC (priority 2) | Eydis, player | 6 | 1 | R `a3_sigtrygg_killed`, `a3_grey_wolf_taken` | DK |
| `dlg_ch13_eve_eydis` | 13 | DC (priority 3) | Eydis, player | 6 | 0–1 | R `sq_eydis_deserted` | DK |
| `dlg_ch13_eve_leofrun` | 13 | DC (priority 4) | Leofrun, player | 6 | 1 | R `a2_saved_leofrun` | DK |
| `dlg_ch13_eve_wynstan` | 13 | DC (priority 5) | Wynstan, player | 6 | 0 | R `a3_wynstan_left` (falls to Beornoth) | DK |
| `dlg_ch13_eve_beornoth` | 13 | DC (priority 5 fallback) | Beornoth, player | 6 | 0 | — | NW |
| `dlg_ch13_speech` | 13 | DC + army barks | player, the army | 3 lines per register × 4 (the 4th, `writ`, tears the King's writ: `a3_writ_torn`) | 1 key | — | DD (act3 6.8) |
| `dlg_ch13_parley` | 13 | DC (speech duel) | Arnbjorn or Hrolf, player | ~18 (3 rounds) | 3 rounds | R `ch4_arnbjorn_respect`, `ch5_shouted_warning` (open question in act1) | DD (act3 6.9, line by line) |
| `dlg_ch13_taunt` | 13 | DC | Hrolf, player | ~6 | 1 | — | DD |
| `bark_ch13_wall` | 13 | BK (battle) | companions, Danes, fyrd | ~60 barks | 0 | R who is in your section | NW |

---

## 6. Act IV: Chapters 14–16

Source: act4 5.7–5.8, 6.15–6.16, 7.12–7.13. Canon text: `dialogue-scripts.md` Scene 10 (Blood
Price, Parts A–C), extended by act4 7.7–7.10.

### 6.1 Chapter 14: The Road North (K 3)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch14_muster` | 14 | TL (5 muted tracks by tier) | Ottar | 60 s | 0 | R the five faction tiers | DD |
| `cs_ch14_council` | 14 | TL→DC | (no lines; hands to the council) | 60 s | 0 | — | DD |
| `cs_ch14_last_night` | 14 | TL + card | (no lines) | 60 s | 0 | R inventory (`boar_ring` / `charter`) | DD |
| `dlg_ch14_envoy_kin` | 14 | DC, 3–4 versions by tier | Sigtrygg / Eydis / Asgeir and Kolbeinn / a Kin rider | 4–6 | 0 | R Kin tier, `a4_sigtrygg_present` | DD (act4 5.8, turning-point lines) |
| `dlg_ch14_envoy_army` | 14 | DC, 2 versions | Arnbjorn / Svein Red-Shield | 4 | 0 | R Army tier | DD |
| `dlg_ch14_envoy_crown` | 14 | DC, 2 versions | Beornoth / Sigeric the reeve | 4–6 | 0 | R Crown tier | DD |
| `dlg_ch14_envoy_church` | 14 | DC, 2 versions | Wynstan and Brother Oswig / Bishop Aethelhard | 4 | 0 | R Church tier | DD |
| `dlg_ch14_envoy_folk` | 14 | DC, 3 versions | Saewine / a fisher-girl / a village reeve | 4 | 0 | R Folk tier, `sq_thrall_helped` | DD |
| `dlg_ch14_food` | 14 | DC | Asgeir (or Beornoth), player | 4 | 1 | S `a4_food` | DK |
| `dlg_ch14_ride_a` | 14 | WT (riding) | companion of choice, player | 6 | 0 | — | NW |
| `dlg_ch14_ride_b` | 14 | WT (riding) | companion of choice, player | 6 | 0 | — | NW |
| `bark_ch14_tees` | 14 | BK (combat) | Bolli, raiders, allies | 8 barks | 0 | R Army ≥ 40 (surrender barks) | NW |
| `dlg_ch14_guides` | 14 | DC | Beorn and Ceadwalla, player | 5 | 1 | S `a4_tees_guides` | DK |
| `dlg_ch14_council` | 14 | DC | captains (by snapshot), Cenwulf or Wulfstan, player | ~20 | 3 (route key; send Cenwulf; the village) | S `a4_route`, `a4_cenwulf_inside`, `a4_village` | DD (turning point) |
| `dlg_ch14_night_eydis` | 14 | DC (2 of 5 on the path) | Eydis, player | 8 | 1 (+ "Stay." if romance) | S `bond.eydis`, `a4_eydis_night` | DD (turning point) |
| `dlg_ch14_night_wynstan` | 14 | DC | Wynstan, player | 8 | 1 | — | DD (turning point) |
| `dlg_ch14_night_sigtrygg` | 14 | DC | Sigtrygg, player | 8 | 1 | R `a3_sigtrygg_forgiven`; feeds Ch 16 fate 5 (the silver) | DD (turning point) |
| `dlg_ch14_night_cenwulf` | 14 | DC | Cenwulf, player | 8 | 1 | — | DD (turning point) |
| `dlg_ch14_night_beornoth` | 14 | DC | Beornoth, player | 8 | 1 | — | DD (turning point) |

### 6.2 Chapter 15: The Siege of Haldwick (K 5.25 share-weighted; 4–5 cutscenes per route)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch15_eve` | 15 (all) | TL | (by route) | 60 s | 0 | R `a4_route` | DD (act4 6.4) |
| `cs_ch15_postern` | 15 (postern) | TL (mirror of `cs_pro_postern`) | Cenwulf / Wulfgar | 90 s | 0 | R `a4_cenwulf_inside`, `oath` ≥ 4 | DD (act4 6.5.4) |
| `cs_ch15_horn` | 15 (postern, loud) | TL | (no lines) | 30 s | 0 | — | DK |
| `cs_ch15_gate_open` | 15 (postern, sea-cave) | TL | (no lines) | 60 s | 0 | — | DD |
| `cs_ch15_cove` | 15 (sea-cave) | TL | Saewine / Wulfstan | 30 s | 0 | R `sq_thrall_helped` | DK |
| `cs_ch15_cellar` | 15 (sea-cave) | TL | Tidburh | 60 s | 0 | — | DD |
| `cs_ch15_landing` | 15 (sea) | TL | (barks) | 90 s | 0 | R `a4_village` (smoke) | DD |
| `cs_ch15_harbour_gate` | 15 (sea) | TL | — | 90 s | 0 | — | DK |
| `cs_ch15_ships` | 15 (sea) | TL | — | 60 s | 0 | R `sq_ships_*` | DD (act4 6.7.4) |
| `cs_ch15_herald` | 15 (siege) | TL→DC | herald, Osric | 60 s | 0 | — | DD (act4 6.8.4) |
| `cs_ch15_ram` | 15 (siege) | TL | (no lines) | 60 s | 0 | — | DD |
| `cs_ch15_yard_break` | 15 (siege) | TL | — | 60 s | 0 | — | DK |
| `cs_ch15_gate_parley` | 15 (parley) | TL | Arnbjorn, Svein | 60 s | 0 | — | DK |
| `cs_ch15_svein` | 15 (parley) | TL | Svein | 90 s | 0 | — | DK |
| `cs_ch15_exodus` | 15 (parley) | TL | Arnbjorn | 90 s | 0 | R `a4_parley_result` | DD |
| `cs_ch15_breach` | 15 (frontal) | TL | — | 90 s | 0 | — | DK |
| `cs_ch15_wall_frontal` | 15 (frontal) | TL | Kolbeinn | 90 s | 0 | — | DK |
| `cs_ch15_hall_fire` | 15 (all) | TL, 2 lengths | (hall door) | 90 / 60 s | 0 | — | DD (act4 6.11.3) |
| `dlg_ch15_team` | 15 (postern, sea-cave) | DC | companions | 6 | 1 | S team | DK |
| `dlg_ch15_postern_reunion` | 15 (postern) | DC (whispered) | Cenwulf / Wulfgar, the old men, Cynewald | 12–16 | 1 (Cynewald) | R `a4_cenwulf_inside`, `sq_oaths_*`; S `a4_cynewald_fate` | DD (act4 6.5.5) |
| `dlg_ch15_coble` | 15 (sea-cave) | WT (boat) | Saewine / Wulfstan | 10 | 0 | — | DD (act4 6.6.4) |
| `dlg_ch15_tidburh` | 15 (sea-cave) | DC | Tidburh | 8 | 0 | — | DD (act4 6.6.4, ~130 words) |
| `dlg_ch15_deck` | 15 (sea) | DC | Sigtrygg / Eydis / Radbod, companions | 10 | 0 | R `a4_sigtrygg_present`, `sq_ships_*` | DD (act4 6.7.5) |
| `dlg_ch15_rally` | 15 | DC | a captain, Gytha | 6 | 1 | — | NW |
| `dlg_ch15_wall` | 15 (siege) | DC | Osric, herald, Beornoth | 8 | 1 | — | DD (act4 6.8.4) |
| `dlg_ch15_ceolberht` | 15 (postern, siege) | DC | Ceolberht, Beornoth | 6 | 1 key | S Ceolberht's fate (hang / spare / pay) | DD (act4 6.13) |
| `dlg_ch15_captains` | 15 (parley) | DC | Arnbjorn, captains | ~7 | 0 | — | NW |
| `dlg_ch15_walk` | 15 (parley) | WT | Arnbjorn | ~7 | 0 | — | NW |
| `dlg_ch15_parley` *(proposed id for the `ParleyDuel` rounds)* | 15 (parley) | DC (speech duel) + crowd barks | Hrolf / Svein / a skald, player, crowd | 4 × 6 + verdict | 4 key | S `a4_parley_result` | DD (act4 6.9.4) |
| `dlg_ch15_bjarki` | 15 (parley) | DC | Bjarki / Arnbjorn | 6 | 0 | R `bjarki_spared` | DD (act4 6.9.5) |
| `dlg_ch15_frontal` | 15 (frontal) | DC | player, Kolbeinn | 4 | 0 | — | DD (act4 6.10.4) |
| `dlg_ch15_dying` | 15 (frontal) | DC | the fallen | 4 | 1 | — | DD (act4 6.10.4) |
| `dlg_ch15_hall_door` | 15 (all) | DC | first companion present | 2–4 | 0 | R team | DD (act4 6.11.2) |

### 6.3 Chapter 16: Blood Price (K 7)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_ch16_same_hall` | 16 | TL→DC | Hrolf | 60 s | 0 | — | DS Scene 10A + DD |
| `cs_ch16_first_blow` | 16 | TL | first companion ("We'll hold the door!") | 60 s | 0 | R team | DD |
| `cs_ch16_hrolf_falls` | 16 | TL (choice held) | Hrolf | 60 s | 1 (Bone-Breaker) | S `a4_bone_breaker` | DS Scene 10A + DD (act4 7.7) |
| `cs_ch16_solar` | 16 | TL→DC | Osric, Leofrun | 60 s | 0 | R standoff variant A / B | DS Scene 10B + DD |
| `cs_ch16_fate_killed` | 16 | TL (fate) | — | 60 s | 0 | S `a4_osric_fate` = `killed_by_you` | DS Scene 10B + DD (act4 7.9) |
| `cs_ch16_fate_king` | 16 | TL (fate) | Osric, Beornoth | 60 s | 0 | `king`; R `a4_cynewald_fate` | DD |
| `cs_ch16_fate_church` | 16 | TL (fate) | Wynstan or Father Ceolred, Osric | 60 s | 0 | `church` | DS Scene 10B + DD |
| `cs_ch16_fate_exile` | 16 | TL (fate) | — | 60 s | 0 | `exile` | DD |
| `cs_ch16_fate_leofrun` | 16 | TL (fate) | Leofrun, Osric | 60 s | 0 | `leofrun_killed`; R `bond.leofrun` = 5, `a4_leofrun_knows_truth` | DD (act4 7.9, full lines) |
| `cs_ch16_fate_sigtrygg` | 16 | TL (fate) | Sigtrygg, Osric | 60 s | 0 | `sigtrygg`; S `a4_sigtrygg_died` (seeded roll) | DD (act4 7.9, full lines) |
| `cs_ch16_dawn` | 16 | TL→DC | the speakers | 60 s | 0 | — | DS Scene 10C + DD |
| `cs_ch16_dawn_red` | 16 | TL (Red Ground frontal) | Leofrun | 60 s | 0 | R `a4_route` = `frontal`, all factions < 10 | DD |
| `cs_ch16_answer` | 16 | TL | reaction lines | 60 s | 0 | R `a4_final_aldric` / `_ulfr` / `_both` | DS Scene 10C + DD |
| `cs_ch16_oath` | 16 | TL + held prompt | Cenwulf, the old men | 40 s | 1 (held prompt) | R `oath` = 5 | DD (act4 7.10) |
| `cs_ch16_fallen` | 16 | TL (exempt path) | — | 90 s | 0 | R `a4_fell_in_duel` | DD (act4 7.11) |
| `dlg_ch16_hrolf` | 16 | DC | Hrolf, player, Eydis | 10–12 | 1 ("Together?") | S `a4_eydis_together` | DS Scene 10A + DD |
| `bark_ch16_boss` | 16 | BK (boss) | Hrolf, Eydis | 24 barks | 0 | S `a4_eydis_final_blow` (choice in phase 3) | NW |
| `dlg_ch16_bone_breaker` | 16 | DC | player, Eydis | 2 | 1 | S `a4_bone_breaker` | DD (act4 7.7) |
| `dlg_ch16_standoff` | 16 | DC (standoff) | Osric, Leofrun, player, Cenwulf / Ealhstan (proofs) | 14–20 | 4–6 (moves or proofs) | S `a4_standoff_result`, `a4_leofrun_learned_in_solar` | DD (act4 7.8) |
| `dlg_ch16_osric` | 16 | DC | Osric, Leofrun, player | 10 | 1 major | S `a4_osric_fate` | DS Scene 10B + DD |
| `dlg_ch16_fate_*` | 16 | DC, 6 variants | per option | 3–8 | 0 | as the fate | DS Scene 10B + DD (act4 7.9) |
| `dlg_ch16_dawn` | 16 | DC | banner voice, question voice, player | 6–8 | 1 major | S `a4_final_aldric` / `_ulfr` / `_both` | DS Scene 10C + DD (act4 7.10) |
| `dlg_ch16_oath` | 16 | DC | Cenwulf, the old men | 2 | 1 (held) | R `oath` = 5 | DD |
| `dlg_ch16_red_dawn` | 16 | DC | Leofrun, player | 4 | 1 | Red Ground frontal | DD (act4 7.10) |

---
## 7. Epilogue and the endings

Source: act4 8.1–8.8; bible 7. Every ending has the same four parts (act4 8.1): the cinematic
`cs_epi_<ending>` (300 s, ~450 words of narration over music), the playable vignette `L_epi_<ending>`
(up to 6 talks of 3–6 lines plus one long talk per ending; D 6), the saga montage (10–12 fate cards read by
the narrator, each ~20 s and advancing when its narration ends or on any input; K 4)
and the final image `cs_epi_<ending>_final` (60 s). Uneasy variants reuse their parent with an
override list. **Ending ids** (`a4_ending`, bible 7.3) are `lord`, `lord_uneasy`, `jarl`,
`jarl_uneasy`, `hall`, `wolf_alone`, `kinslayer`, `red_ground`; the cutscene and scene ids
shorten two of them (`cs_epi_red`, `cs_epi_wolf`; clash 7).

| Id | Ch | Type | Participants (narrator first) | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `cs_epi_lord` | E | EN (TL, 9 shots) | Leofrun (V.O.) | 300 s | 0 | R `a4_ending` = `lord` / `lord_uneasy`; `a4_runestone_done`, `eydis_romance`, `sigtrygg` alive | DK (act4 8.3, shot list + narration key lines) |
| `L_epi_lord` talks (6 + 2 uneasy) | E | EN (DC talks) | Leofrun and Wilfrith, Cenwulf, Beornoth, Wynstan, two thegns, Tidburh; uneasy: Sigeric, Beornoth | 6 × 3–6 lines (+2) | 1 ("Say it to my face.") | R alive / loyal flags | DK (key line per talk) |
| `cs_epi_lord_final` | E | EN (TL) | player or Leofrun | 60 s | 0 | — | DK |
| `cs_epi_hall` | E | EN (TL) | Wynstan (V.O.) | 300 s | 0 | R `a4_ending` = `hall`; SQ4 stone, `a4_runestone_text` | DK (act4 8.4) |
| `L_epi_hall` talks (6) | E | EN (DC talks) | Eydis, Sigtrygg, Leofrun, Beornoth, Cenwulf, Wynstan | 6 × 3–6 | 0–1 | R alive flags | DK |
| `cs_epi_hall_final` (+ coda in `L_cs_hall_coda_900`) | E | EN (TL) | Wynstan (older voice) | 60 s | 0 | R `hub_s_wrote_aldric` / `_ulfr` / `_both`, `a4_chronicle_name` | DK |
| `cs_epi_jarl` | E | EN (TL) | Hallbjorn the Skald (V.O., Norse, subtitled) | 300 s | 0 | R `a4_ending` = `jarl` / `jarl_uneasy`; Kin / Army ≥ 40 | DK (act4 8.5) |
| `L_epi_jarl` talks (6 + 2 uneasy) | E | EN (DC talks) | Eydis, Sigtrygg, Hallbjorn, Leofrun or a fisherman, Wynstan, Cenwulf; uneasy: Asgeir, a ship-master | 6 × 3–6 (+2) | 1 (the saga's kenning for the siege, by `a4_route`) | R `eydis_romance`, `bond.leofrun` | DK |
| `cs_epi_jarl_final` | E | EN (TL) | player | 60 s | 0 | — | DK |
| `cs_epi_kinslayer` | E | EN (TL) | Wynstan (V.O.) or Father Ceolred | 300 s | 0 | R `a4_ending` = `kinslayer`; `a4_eydis_let_pass` | DK (act4 8.6) |
| `L_epi_kinslayer` talks (6) | E | EN (DC talks) | a hired captain (Thorkel), a thrall girl, Tidburh, Leofrun's letter or curse, the grave (silent), the empty chair (silent) | 4 spoken talks × 3–6 + 2 silent | 1 | R `bond.leofrun` ≥ 3 | DK |
| `cs_epi_kinslayer_final` | E | EN (TL) | player | 60 s | 0 | — | DK |
| `cs_epi_red` | E | EN (TL) | Leofrun (V.O.) | 300 s | 0 | R `a4_ending` = `red_ground`; `a4_fell_in_duel` vs frontal; `a3_sigtrygg_killed` | DK (act4 8.7) |
| `L_epi_red` talks (6; played as Leofrun) | E | EN (DC talks) | Sigtrygg, Eydis, Wynstan, Beornoth, Wulfstan (or eldest alive), Leofrun alone | 6 × 3–6 | 0–1 | R the stone name (bible 7.4), `mother_brooch` | DK |
| `cs_epi_red_final` | E | EN (TL) | Leofrun | 60 s | 0 | — | DK |
| `cs_epi_wolf` | E | EN (TL) | Eydis (V.O.) if bond ≥ 3 and with you, else Cenwulf | 300 s | 0 | R `a4_ending` = `wolf_alone`; `bond.eydis` | DK (act4 8.8) |
| `L_epi_wolf` talks (6) | E | EN (DC talks) | Leofrun, Cenwulf, Eydis, Wynstan, the misfits (Thrand / Kolbeinn / Wulfmaer / Cola), Gytha or children | 6 × 3–6 | 0–1 | R `sq_raven_recruited`, `sq_ferry_recruited`, `sq_runaway_*` | DK |
| `cs_epi_wolf_final` | E | EN (TL) | player | 60 s | 0 | — | DK |
| uneasy overrides on `cs_epi_lord_final` and `cs_epi_jarl_final` (a `VariantGroupTrack`, not new ids) | E | EN (TL override) | player | 60 s each | 0 | R `lord_uneasy` / `jarl_uneasy` | NW (act4: "a different final line") |
| saga montage (`EpilogueDirector`, `L_cs_saga_montage`) | E | EN (cards) | the ending's narrator | 240 s (10–12 cards × ~20 s; a card advances when its narration ends or on input: audit pass 2, F8) | 0 | shared card rules (act4 8.2): Osric ×6, Hrolf ×4, Leofrun rider, "people you touched" | DK (card texts for Osric, Hrolf and some others written; the rest NW) |

**Narrators to cast (section 12):** Leofrun (Lord, Lord uneasy, Red Ground), Hallbjorn (Jarl, Jarl
uneasy), Wynstan (Hall, Kinslayer), Father Ceolred (Kinslayer without Wynstan), Eydis or Cenwulf
(Wolf Alone). Each narrator reads ~450 words of cinematic and ~500 words of cards per ending.

---

## 8. Side quests SQ1–SQ21 and the scheduled companion content

Source: side-content 3, 5, 7, 9, 11 (steps tables); act4 9.1–9.3 (scene ids for SQ19–SQ21);
prototype `sidequests_act1.js` (SQ1–SQ6, 52 scenes, 631 lines, 13,746 words). No document names
Saga ids for SQ1–SQ18; the ids below are **proposed** in the act4 pattern (`dlg_sq19_twins`):
`dlg_sqNN_<prototype scene or step name>` and `cs_sqNN_<step>`. Lengths: D steps are given in the
quest tables as minutes and words; lines here = words ÷ 16. K steps are 60 s unless stated.

### 8.1 Act I side quests (SQ1–SQ6): all ported from the prototype

| Id *(proposed)* | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_sq01_plea` | SQ1 | DC | Gytha, Ulfr | ~12 (190 words) | 2 | R `ch1_defended_gytha`, `ch1_spoke_english_gytha`; S `sq_thrall_start`, `sq_thrall_heard_osric` | BP `sq_thrall_start`, `sq_thrall_plea` |
| `dlg_sq01_jorvik` | SQ1 | DC (3 leads) | slave-dealer's boy, thralls at the well, Ulfr | ~10 | 1 | S `sq_thrall_knows_dice`, `sq_thrall_knows_sick` | BP `sq_thrall_jorvik` |
| `dlg_sq01_orm_first` | SQ1 | DC | Orm, Ulfr | ~8 | 1 | S `sq_thrall_told_children` | BP `sq_thrall_orm_first` |
| `dlg_sq01_choice` | SQ1 | DC | Gytha, Ulfr | ~4 + thoughts | 1 key | S `sq_thrall_freed` / `_bought` / `_sold` | BP `sq_thrall_choice` |
| `dlg_sq01_free` / `_buy` / `_sell` | SQ1 | DC, 3 variants | Gytha, Sigtrygg, Orm | ~4 each | 0 | — | BP `sq_thrall_free` / `_buy` / `_sell` |
| `dlg_sq01_orm_children` | SQ1 | DC | Orm, Ulfr | ~6 | 1 | S `sq_thrall_orm_price` | BP `sq_thrall_orm_children` + NW (quay fight barks, SC-3) |
| `cs_sq01_reunion` | SQ1 | TL + MEM #3, 2 variants | Gytha (song), Saewine | 60 s | 0 | S `sq_thrall_helped`, `sq_thrall_memory` | BP `sq_thrall_reunion` |
| `dlg_sq01_saewine` | SQ1 | DC | Saewine, Ulfr | ~4 | 1 | Name ± | BP `sq_thrall_reunion` (end) |
| `dlg_sq01_aftermath` | SQ1 | DC | Sigtrygg, Ulfr | ~4 | 1 | S `sq_thrall_confessed` | BP `sq_thrall_aftermath` |
| `dlg_sq02_start` | SQ2 | DC | Thorvald, Eydis (aside), Ulfr | ~12 | 0 | R `bond.eydis` | BP `sq_odin_start` |
| `dlg_sq02_byre` | SQ2 | DC | Tidhelm, Ulfr | ~8 | 1 | S `sq_odin_spoke_english` | BP `sq_odin_byre` |
| `dlg_sq02_decide` | SQ2 | DC | Ulfr | ~2 | 1 key | S route (fake / captive / horse) | BP `sq_odin_decide` |
| `dlg_sq02_night` | SQ2 | DC (fake route) | Tidhelm, Geir (barks) | ~4 | 0 | — | BP `sq_odin_night` + NW (SC-4 third night) |
| `cs_sq02_blot_fake` | SQ2 | TL | Thorvald | 60 s | 0 | — | BP `sq_odin_blot_fake` |
| `dlg_sq02_signs` | SQ2 | DC | Thorvald, Ulfr | ~8 | 1 | — | BP `sq_odin_blot_fake` |
| `cs_sq02_fake_success` / `cs_sq02_fake_caught` | SQ2 | TL, 2 ids (one plays) | Thorvald | 60 s | 0 | S `sq_odin_fake_success` / `_caught` | BP `sq_odin_fake_success` / `_caught` |
| `dlg_sq02_beg` | SQ2 | DC (captive route) | Tidhelm, Ulfr | ~4 | 1 | — | NW (SC-4) |
| `cs_sq02_blot_captive` | SQ2 | TL | Thorvald | 60 s | 0 | — | BP `sq_odin_blot_captive` |
| `dlg_sq02_last_words` | SQ2 | DC | Tidhelm ("Tell Aelfled..."), Thorvald | ~8 | 0 | — | BP `sq_odin_blot_captive` |
| `cs_sq02_feast` | SQ2 | TL | Eydis or Sigtrygg | 60 s | 0 | — | NW |
| `dlg_sq02_horse` | SQ2 | DC (horse route) | Ulfr, Kolfaxi | ~4 | 1 | R `hub_w_kolfaxi_apple`; S `horse_sacrificed` | BP `sq_odin_horse` |
| `cs_sq02_blot_horse` | SQ2 | TL | — | 60 s | 0 | — | NW |
| `dlg_sq02_after` | SQ2 | DC, 3 variants | Sigtrygg / Thorvald, Ulfr | ~4–8 | 1 | — | BP (route ends) + NW |
| `dlg_sq03_start` | SQ3 | DC | Kolr, Ulfr | ~12 | 1 | R `bjarki_dead` | BP `sq_feud_start` |
| `dlg_sq03_counsel` | SQ3 | DC | Sigtrygg or Thorvald | ~4 | 0 | — | BP `sq_feud_counsel` |
| `dlg_sq03_choice` | SQ3 | DC | Ulfr | ~2 | 1 key | S route (fight / pay / thing) | BP `sq_feud_start` |
| `dlg_sq03_fight_after` + `cs_sq03_coda` | SQ3 | DC + TL | Kolr, Hrolf (far bank) | ~12 + 60 s | 1 | S `brothers_axe` | BP `sq_feud_fight` |
| `dlg_sq03_pay` + `cs_sq03_tally` | SQ3 | DC + TL | Solvi, Kolr, Thorvald | ~12 + 60 s | 0 | S `wergild_receipt` | BP `sq_feud_pay` + NW (SC-5 bout) |
| `dlg_sq03_thing` + `cs_sq03_ruling` | SQ3 | DC + TL | Grimkell, brothers, Ulfr | ~22 + 60 s | 3 | — | BP `sq_feud_thing` + NW (SC-5 witness hunt) |
| `dlg_sq04_start` | SQ4 | DC | Eydis, Ulfr | ~8 | 1 | R `ch1_asked_eydis_mother`; `bond.eydis` | BP `sq_boar_start` |
| `dlg_sq04_ride` | SQ4 | WT (riding) | Eydis, Ulfr | ~8 | 0 | — | BP `sq_boar_hunt` |
| `dlg_sq04_oddi` | SQ4 | DC, 2 visits | Oddi, Ulfr | ~4 + 4 | 0 | — | BP (as "Ottar of Hagwood", renamed by bible C6) |
| `dlg_sq04_bait` | SQ4 | DC | Eydis, Ulfr | ~3 | 1 | S `sq_boar_bait` | BP `sq_boar_hunt` |
| `cs_sq04_kill` | SQ4 | TL | Eydis | 60 s | 0 | item `boar_tusk` | BP `sq_boar_hunt` |
| `dlg_sq04_stone` | SQ4 | DC | Hallvard, Eydis, Ulfr | ~4 | 1 (the rune) | S `sq_boar_rune_goose` | BP `sq_boar_stone` |
| `cs_sq04_stone_raised` | SQ4 | TL | Eydis ("Mother, are you watching?") | 60 s | 0 | — | BP `sq_boar_stone` |
| `dlg_sq04_after` | SQ4 | DC | Eydis, Ulfr | ~8 | 1 key | S `eydis_romance` / `sq_boar_siblings` | BP `sq_boar_stone` |
| `dlg_sq05_start` | SQ5 | DC | Halli, Ulfr | ~3 | 1 | S `sq_cliffs_mail` | BP `sq_cliffs_start` |
| `cs_sq05_sail` | SQ5 | TL | — | 60 s | 0 | — | BP `sq_cliffs_landing` |
| `cs_sq05_view` | SQ5 | TL + MEM #2 + 1 choice | Ulfr (thought) | 60 s | 1 | S `sq_cliffs_memory` | BP `sq_cliffs_view` |
| `dlg_sq05_wulfstan` | SQ5 | DC | Wulfstan, Ulfr | ~16 | up to 3 | R `sq_thrall_helped`; S `sq_cliffs_ask_*`, `sq_cliffs_lantern`, `sq_cliffs_patrols_learned` | BP `sq_cliffs_wulfstan`, `sq_cliffs_talk` |
| `dlg_sq05_decide` | SQ5 | DC, 3 variants | Wulfstan, Ulfr | ~4 + 4 | 1 key | S `sq_cliffs_reveal_good` / `_bad` / `_silent` (Oath-Token #2) | BP `sq_cliffs_decide`, `_reveal_*`, `_silent` |
| `dlg_sq05_home` | SQ5 | DC | Cenwulf or Sigtrygg | ~4 | 0 | — | BP `sq_cliffs_home` |
| `dlg_sq06_start` | SQ6 | DC | Wigheard, Ulfr | ~4 | 0 | — | BP `sq_hoard_start`, `sq_hoard_arrive` |
| `dlg_sq06_inquiry` | SQ6 | DC (translate) | Toki, Wigheard, Eadgifu, Hauk, Ulfr | ~12 | 2 | — | BP `sq_hoard_inquiry`, `_eadgifu`, `_toki_talk` (Toki's dead brother renamed Gauti, SC-2) |
| `dlg_sq06_judge` | SQ6 | DC | Ulfr, both sides | ~12 | 1 key | S verdict | BP `sq_hoard_judge` |
| `cs_sq06_verdict` | SQ6 | TL, 4 variants | — | 60 s | 0 | `end_dane` / `end_village` / `end_split` / `end_keep` | BP `sq_hoard_end_*` |
| `dlg_sq06_home` | SQ6 | DC | Sigtrygg, Ulfr | ~8 | 0 | S `sq_hoard_memory` (memory #4) | BP `sq_hoard_home` |

### 8.2 Act II side quests (SQ7–SQ12)

| Id *(proposed)* | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_sq07_start` | SQ7 | DC | Aelfhere, Bishop Aethelhard, player | ~8 | 0 | — | NW |
| `dlg_sq07_market` | SQ7 | DC | Mother Hunig, Danish traders | ~12 | 2 | — | DK (side-content 5.1) |
| `dlg_sq07_ketil` | SQ7 | DC | Ketil (Norse), Asa | ~8 | 0 | — | DK (one line) |
| `dlg_sq07_choice` | SQ7 | DC | player | ~2 | 1 key | S `sq_relic_*`, `sq_relic_returned` (SC-6) | NW |
| `cs_sq07_outcome` | SQ7 | TL, 3 variants | — | 60 s | 0 | — | NW |
| `dlg_sq07_after` | SQ7 | DC, 2 variants | Aethelhard or Ketil | ~8 | 0 | — | NW |
| `dlg_sq08_challenge` | SQ8 | DC | Beornoth, player | ~8 | 0 | R `a2_yard_test_won`, `a2_beornoth_covered` | DK |
| `dlg_sq08_horn_and_hold` | SQ8 | DC (mini-game boasts) | Beornoth, thegns, Cuthwine (cheering) | ~7 | 3 rounds | — | NW |
| `cs_sq08_verdict` + `dlg_sq08_verdict` | SQ8 | TL + DC, 2 variants | Beornoth | 60 s + ~16 | 0 | S `sq_wager_won` | NW |
| `dlg_sq09_tosti` | SQ9 | DC | Tosti (or Beornoth's bark) | ~8 | 0 | — | NW |
| `dlg_sq09_boys` | SQ9 | DC | Tosti, Bersi | ~8 | 0 | R `a2_baptism_refused` (Bersi's grudge) | NW |
| `dlg_sq09_woodpile` | SQ9 | DC | Heahmund, Bersi, player | ~4 | 1 key | S `sq_hostages_protected` / `_reported` / `_ignored` | NW |
| `cs_sq09_outcome` | SQ9 | TL, 3 variants | — | 60 s | 0 | — | NW |
| `dlg_sq09_after` | SQ9 | DC, 3 variants | Tosti, Bersi | ~16 | 0 | — | NW |
| `dlg_sq10_m1_garth` | SQ10 | DC | Leofrun, player | ~16 | 1 (memory question 1) | R `a2_leofrun_promise_kept`, `a2_memory_7`, `pro_hwita_trick`, `ch3_memory_board_complete` | DK (side-content 5.4 questions and answers) |
| `dlg_sq10_m2_meadow` + `cs_sq10_meadow` | SQ10 | DC + TL | Leofrun, player | ~16 + 60 s | 2 (question 2; the gift) | R `a2_memory_8`, `sq_thrall_memory`, `sq_boar_rune_goose` | DK |
| `dlg_sq10_m3_bower` | SQ10 | DC | Leofrun, player | ~20 | 1 key (the truth) + question 3 | S `sq_letters_told_truth`, `sq_letters_agent` / `sq_letters_betrayed` | DK |
| `dlg_sq10_m4_hall` + `cs_sq10_brooch` | SQ10 | DC + TL | Leofrun, player | ~16 + 60 s | 1 (question 4) | R memories #4–#6, #10–#12; S item `mother_brooch` | DK |
| `dlg_sq11_start` | SQ11 | DC, 3 variants | Wynstan / Cenwulf / Leofrun's letter | ~8 | 0 | R item `charter` | DK (act2 5.10) |
| `dlg_sq11_ealhstan` | SQ11 | DC | Ealhstan (drunk), player | ~16 | 0 | — | DK ("I held the wax.") |
| `dlg_sq11_choice` | SQ11 | DC | player | ~2 | 1 key | S sober / threaten route | NW |
| `dlg_sq11_confession` + `cs_sq11_dawn` | SQ11 | DC + TL (sober) | Ealhstan | ~16 + 60 s | 0 | S `sq_hermit_*` (witness, Oath-Token) | NW |
| `dlg_sq11_walk` | SQ11 | WT | Ealhstan | ~4 | 0 | — | NW |
| `dlg_sq11_knife` + `cs_sq11_caught` | SQ11 | DC + TL (threaten) | Ealhstan | ~12 + 60 s | 0 | — | NW |
| `dlg_sq12_moot` | SQ12 | DC (translate) | Ceolmund, Gunnar, player | ~12 | 2 | — | NW |
| `dlg_sq12_witnesses` | SQ12 | DC (tablet) | Herewulf, Hroald | ~8 | Ask / Press | — | NW |
| `dlg_sq12_verdict` + `cs_sq12_verdict` | SQ12 | DC + TL, 3 variants | Eanred (clerk), the village | ~12 + 60 s | 1 key | S verdict | NW |
| `dlg_sq12_after` | SQ12 | DC | Ceolmund, Gunnar | ~8 | 0 | — | NW |

### 8.3 Act III side quests (SQ13–SQ18)

| Id *(proposed)* | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_sq13_ask` | SQ13 | DC | Beornoth | ~6 | 0 | — | NW |
| `dlg_sq13_toll_fire` | SQ13 | DC | Wulfmaer (if `spared_saxon_boy`) or Black Ceadda | ~16 | 0 | R `spared_saxon_boy` | NW |
| `dlg_sq13_choice` + `cs_sq13_outcome` | SQ13 | DC + TL, 2 variants | the outlaw leader | ~12 + 60 s | 1 key | S `sq_ferry_recruited` | NW |
| `dlg_sq14_infirmary` | SQ14 | DC | Wynstan, the sick | ~8 | 0 | — | NW |
| `dlg_sq14_steal` | SQ14 | DC (steal route) | the thrall-woman | ~6 | 1 (free her) | — | NW |
| `dlg_sq14_trade` | SQ14 | DC + bluff (trade route) | Bard of Holm | ~16 | 3 bluff checks | R Army ≥ 10 | NW |
| `dlg_sq14_draught` + `cs_sq14_recovery` | SQ14 | DC + TL | Wynstan | ~16 + 60 s | 0 | R `trust.wynstan` ≥ 4 (wooden cross); S faith outcome | NW |
| `dlg_sq15_message` | SQ15 | DC (message on bark) | Kolbeinn or Asgeir | ~4 | 0 | — | DK (one line) |
| `dlg_sq15_church` | SQ15 | DC | Eydis, player | ~20 (320 words) | 1 key | R `a2_eydis_captured`; S `sq_eydis_spy` / `sq_eydis_deserted` | NW |
| `dlg_sq15_after` + `cs_sq15_outcome` | SQ15 | DC + TL, 2 variants | Eydis | ~6 + 60 s | 0 | — | NW |
| `dlg_sq16_penny` | SQ16 | DC | (finder) | ~6 | 0 | — | NW |
| `dlg_sq16_traders` | SQ16 | DC | fen traders | ~6 | 0 | — | NW |
| `dlg_sq16_wermund` + `cs_sq16_outcome` | SQ16 | DC + TL, 2 variants | Wermund ("I cheat everyone equally.") | ~12 + 60 s | 1 key | S `sq_coin_*` | DK (one line) |
| `dlg_sq17_ask` | SQ17 | DC | Mildgyth | ~6 | 0 | — | NW |
| `dlg_sq17_kill` / `dlg_sq17_talk_down` | SQ17 | DC, 2 routes | Thrand (Norse), player | ~12 / ~20 | 3 exchanges (talk) | S `sq_raven_recruited` | NW |
| `cs_sq17_outcome` + `dlg_sq17_mildgyth` | SQ17 | TL + DC, 2 variants | Mildgyth | 60 s + ~6 | 0 | — | NW |
| `dlg_sq18_news` | SQ18 | DC | Wynstan | ~6 | 0 | R `monastery_burned` | NW |
| `dlg_sq18_wigbert` | SQ18 | DC | Wigbert, Wynstan ("a dog in a hat") | ~12 | 1 | — | DK (one line) |
| `dlg_sq18_book` + `cs_sq18_book` | SQ18 | DC + TL | Wynstan | ~6 + 60 s | 0 | R `trust.wynstan` = 5 (buy) | NW |

### 8.4 Act IV side quests (SQ19–SQ21): ids from act4 §9, steps from side-content §9 (clash 3)

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_sq19_twins` | SQ19 A | DC | Ecca, Ebba, player | ~12 | 1 (the rams) | R `scar_given` | DD (act4 9.1, key lines) |
| `cs_sq19_twins` | SQ19 A | TL | Ebba | 30 s | 0 | S `sq_oaths_twins` | DD |
| `dlg_sq19_beorhtel` | SQ19 B | DC | Beorhtel, Osgar, player | ~12–25 (act4: 400 words; side-content: 190) | 1 | R `scar_given` | DD (act4) |
| `cs_sq19_mail` | SQ19 B | TL | Beorhtel | 60 s | 0 | item Lord's mail | DD |
| `dlg_sq19_oath_beorhtel` *(proposed)* | SQ19 B | DC | Beorhtel | ~8 | 0 | S `sq_oaths_beorhtel` | NW |
| `dlg_sq19_gate` *(proposed)* | SQ19 C | DC (bluff) | Beorn or the gate guard | ~6 | 2 bluff details | R `a4_tees_guides` | NW |
| `dlg_sq19_wulfgar` | SQ19 C | DC | Wulfgar, player | ~12 | 0 | R `sq_letters_agent` | DD (act4) |
| `cs_sq19_sword` | SQ19 C | TL | — | 30 s | 0 | S `a4_haldwick_sword` | DD |
| `dlg_sq19_reunion` | SQ19 D | DC | Cenwulf, the old men | ~12 | 0 | — | DD |
| `cs_sq19_oath` | SQ19 D | TL | the old men | 60 s | 0 | — | DD |
| `dlg_sq20_radbod` | SQ20 | DC | Radbod, player | ~20 | 1 (haggle) | R `pro_took_osric_penny` | DD (act4 9.2) |
| `dlg_sq20_pen` *(proposed)* | SQ20 | DC | Cenwulf (if sold), Gytha's family (if sold) | ~8 | 0 | R `cenwulf_sold`, `sq_thrall_sold`; S `sq_ships_cenwulf_found` | DK (side-content 9.2, one line) |
| `dlg_sq20_choice` *(proposed)* | SQ20 | DC | player | ~4 | 1 key | S `sq_ships_*`, `sq_ships_freed` | NW |
| `cs_sq20_sail` (+ pen-opens variant) | SQ20 | TL, 2 variants | — | 60 s | 0 | — | DD (sail) / NW (pen) |
| `dlg_sq20_after` *(proposed)* | SQ20 | DC | the watcher, Cenwulf or Gytha | ~12 | 0 | — | NW |
| `dlg_sq21_woken` *(proposed)* | SQ21 | DC | Kolbeinn or Asgeir | ~4 | 0 | — | NW |
| `dlg_sq21_cola` | SQ21 | DC | Cola, player | ~13 | 1 key | S `sq_runaway_*` | DD (act4 9.3) |
| `cs_sq21_map` / `cs_sq21_bait` | SQ21 | TL, 2 variants | Cola, Wulfstan / Wynstan or Asgeir | 60 s | 0 | — | DD |
| `dlg_sq21_after` *(proposed)* | SQ21 | WT | Wynstan, Beornoth or Eydis | ~8 | 0 | — | NW |

**Count check.** Sections 8.1–8.4 name 36 cutscene ids and 96 dialogue sequence ids. Section 1
counts 103 dialogue sequences because seven branch variants need their own sequence: SQ1 `_buy` and
`_sell` (+2), `dlg_sq02_after` ×3 (+2), `dlg_sq09_after` ×3 (+2), `dlg_sq07_after` ×2 (+1).

### 8.5 Scheduled companion content (counted since audit pass 2; side-content 11)

SQ-R1 The Changed Watch (12 min), Leofrun's memory (6 min) and Sigtrygg's flashback (6 min) moved
from the reserve list to the schedule (budget 4.4, F4). Their scenes:

| Id *(proposed)* | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_sqr1_start` | SQ-R1 | DC | Cenwulf ("That's Leodred.") | ~8 | 0 | — | DK |
| `dlg_sqr1_leodred` | SQ-R1 | DC (tablet) | Leodred, Cenwulf | ~16 | Ask + Deduction | — | NW |
| `dlg_sqr1_choice` | SQ-R1 | DC | player | ~8 | 1 key | S `sq_watch_*` | NW |
| `cs_sqr1_outcome` | SQ-R1 | TL, 3 variants | Leodred | 60 s | 0 | — | NW |
| `dlg_sqr1_after` | SQ-R1 | DC | Cenwulf | ~4 | 0 | — | NW |
| `dlg_memleofrun_start` | memory (side-content 11.2) | DC + V.O. | Leofrun (adult, V.O. over the memory) | ~6 | 1 (remember the ring / close your eyes) | S `sq_memleofrun_ring` | DK |
| `cs_memleofrun_fade` | memory | TL (bower → 867 rain) | — | 30 s | 0 | — | NW |
| `cs_memleofrun_osric` | memory | TL | Osric ("Uncle has you.") | 30 s | 0 | — | DK |
| `dlg_memleofrun_end` | memory | DC | Leofrun, player | ~8 | 0 | S `sq_memleofrun_done` | DK |
| `dlg_flashback_start` | flashback (side-content 11.3) | DC | Sigtrygg, player | ~4 | 0 | R `a3_sigtrygg_forgiven` | DK |
| `cs_flashback_fire` | flashback | TL (Hartsey fire → Haldwick fire) | — | 30 s | 0 | — | NW |
| `cs_flashback_boy` | flashback | TL→DC | Sigtrygg, Aldric (8, the bite) | 30 s | 1 (the refused "Leave him for Hrolf.") | R `hub_w_asked_finding` | DK |
| `dlg_flashback_end` | flashback | DC | Sigtrygg, player | ~8 | 0 | S `a3_flashback_seen` | DK |

---
## 9. Activities A1–D3

Source: side-content 4, 6, 8, 10; act4 9.4–9.6. Activity talk ids A1 come from act1 10 and the
prototype `hubs.js` (they lack the `dlg_` prefix: clash 3; the table shows the proposed `dlg_` form
with the old id in the status column). Memory inserts use the proposed ids `cs_mem_01`…`cs_mem_12`
(bible 4: twelve memories; #1–#6 Act I, #7–#12 Act II B4).

| Id | Ch | Type | Participants | Length | Choices | Flags | Status |
|---|---|---|---|---|---|---|---|
| `dlg_hub_w_eydis` | A1 W1 | DC, 3 visits | Eydis, Ulfr | ~30 | 2 | R/S `hub_w_eydis_*` | BP `hub_w_eydis` |
| `dlg_hub_w_sigtrygg` + `cs_hub_w_saga` | A1 W2 | DC + TL (saga tableau) | Sigtrygg, Hallbjorn (song) | ~25 + 60 s | 1 | S `hub_w_sigtrygg_*` | BP `hub_w_sigtrygg` |
| `dlg_hub_w_thorvald` | A1 W3 | DC, 2 visits | Thorvald, Ulfr | ~20 | 1 | — | BP `hub_w_thorvald` |
| `dlg_hub_w_walk` | A1 W4 | WT | Eydis or Hrolf | ~16 | 1 | S `hub_w_kolfaxi_apple` | BP `hub_w_walk` |
| `dlg_hub_s_wynstan` (nodes `_letters`, `_anger`) | A1 S1 | DC, 1 sequence, 3 visits | Wynstan, Aldric | ~45 | 3 | S `hub_s_wrote_aldric` / `_ulfr` / `_both` | BP `hub_s_wynstan`, `hub_s_wynstan_letters`, `hub_s_wynstan_anger` (the prototype's ids, `hubs.js`; the short forms used here before audit pass 2 were wrong, F15) |
| `dlg_hub_s_cenwulf` (variant `dlg_hub_s_pen`) + `cs_mem_05` | A1 S2 | DC, 1 variant group + MEM #5 | Cenwulf (or the empty pen) | ~30 + 18 s | 1 | R `cenwulf_sold`; S `hub_s_pen_mark`, `hub_s_memory_banner` | BP `hub_s_cenwulf`, `hub_s_pen` (merge with `dlg_hub_s_empty_pen`, clash 5) |
| `dlg_hub_s_eydis` + `cs_hub_s_song` | A1 S3 | DC + TL | Eydis, Aldric | ~20 + 60 s | 1 | — | BP `hub_s_eydis` |
| `dlg_hub_w_hallbjorn` | A1 W5 (**new**, audit pass 2) | DC | Hallbjorn, Ulfr | ~16 (~250 words) | 1 | S `hub_w_verse_corrected` | DK (side-content 4.1: the Yule-hall lines trimmed from Ch 1 beat 2) |
| `dlg_hub_s_asgeir` | A1 S4 (**new**, audit pass 2) | DC | Asgeir, Aldric | ~16 (~250 words) | 1 | S `hub_s_raid_regret` | DK (side-content 4.1: the St Cuthred's lines trimmed from Ch 2) |
| `dlg_a2_fort_*` (3) + `cs_a2_fort_saga` | A2 | DC + TL | Hallbjorn, Pictish guide | ~30 + 60 s | 1 | S `a2_fort_*` (side-content 6.1) | DK |
| `dlg_a3_tafl_*` (3) | A3 | DC (table talk) | Sigtrygg, Grimkell, Eadric (by act) | ~24 | 0 | — | NW |
| `dlg_b1_eadric_1` / `_2` / `_3` + `cs_b1_chapel` | B1 | DC + TL (private chapel) | Eadric, player | ~45 + 60 s | 2 | R `a2_baptism_*` | DK (act2 9.3) |
| `dlg_b1_cuthwine` (Saebald variant), `dlg_b1_hereswith` | B1 talks 7–8 (**new**, audit pass 2) | DC | Cuthwine or Saebald; Abbess Hereswith | ~16 each (~250 words) | 1 each | R `ch5_spared_scout`, `ch5_spoke_across_river` | DK (side-content 6.1) |
| `dlg_b1_wynstan`, `dlg_b1_beornoth`, `dlg_b1_leofrun` | B1 | DC | Wynstan / Beornoth / Leofrun | ~15 each | 1 each | `trust.*`, `bond.leofrun` | DK |
| `dlg_b2_*` (2) | B2 | DC | the reeve, a ceorl | ~16 | 1 | — | NW |
| `dlg_b3_*` (1) | B3 | DC | the horse-master | ~8 | 0 | — | NW |
| `cs_mem_07` … `cs_mem_12` | B4 | MEM, 6 inserts | Aldric child, mother, father, Leofrun child, Cenwulf (867) | 6 × 18 s | 0 | S `a2_memory_7` … `a2_memory_12` | DK (act2 9.4 lists the six) |
| `dlg_b4_lesson_1` / `_2` | B4 | DC | Wynstan (letters lesson) | ~16 | 1 each | — | DK |
| `dlg_c1_task_*` (5) | C1 | DC, 5 task talks | Hogni, Mildgyth, Kolbeinn, Cuthwine, Wulfmaer | ~40 | 0–1 | S `a3_camp_*` | NW |
| `dlg_c3_*` (2) | C3 | DC | Asgeir, Eydis | ~16 | 1 | — | NW |
| `dlg_c4_beornoth_skate`, `dlg_c4_cudda_arrow`, `dlg_c4_prisoner`, `dlg_c4_last_fire` | C4 talks 7–10 (**new**, audit pass 2) | DC, 2–3 versions each by Sigtrygg outcome | Beornoth; Cudda and Mildgyth; Hogni / Bersi / Tosti; the highest-bond companion | ~32 authored (~8 per talk) | 1 each | R `a3_sigtrygg_*` | DK (act3 7.10) |
| `dlg_c4_*` (6, 2–3 versions each) | C4 | DC (pre-battle evening) | Hogni / Cuthwine / Beornoth; Mildgyth / Leofrun; Wynstan; Eydis / Leofrun / Kolbeinn; Aethelhard; Eadric | ~70 authored | 1 each | R `a3_sigtrygg_*` (versions per Sigtrygg outcome) | DK (act3 7.10 / side-content 8.4) |
| `dlg_d1_fire_1` … `_7` + `cs_ch14_campfire_song` | D1 | DC, 7 fires + TL | the seven fires' companions (act4 9.4) | ~70 + 90 s |
| `dlg_d1_fire_8` … `_10` | D1 fires 8–10 / side-content talks 10–12 (**new**, audit pass 2) | DC | Hild or a Kin rider; Tidwine / Bassa / a Haldwick carter; Mildgyth's cousin or Cudda | ~24 (~8 each) | 1 each | R `a2_hild_spared`, `a2_ring_how`, `a2_bassa_fled`, `a3_fen_archers`, `a3_boats_returned` | DD (act4 9.4) | 1 each | S `a4_fire_*`, `a4_chronicle_name` | DD (act4) / DK (side-content 10.1, 9 rows: clash 8) |
| `dlg_d3_hallvard` | D3 | DC (ends on a held shot of the stone; no Timeline) | Hallvard the carver | ~12 | 1 (the rune text) | S `a4_runestone_text`, `a4_runestone_done` | DD (act4 9.6) |

Activities total: 56 dialogue sequences (45 + 11 new talks in audit pass 2), 5 cutscenes (saga tableau, song, fort saga, chapel, campfire
song; the D3 stone is a held dialogue shot, not a cutscene), 12 memory inserts (`cs_mem_01`–`_12`, 216 s;
#1–#4 and #6 sit in Prologue / Act I / SQ1 / SQ5 / SQ6 but are counted here once).

---

## 10. Bark sets

`BarkSetDef` ids are proposed here (`bark_<context>`). A bark is one or two lines with no camera.
Lines per set are authored lines, not lines heard.

| Group | Sets | Ids *(proposed unless stated)* | Lines | Status |
|---|---|---|---|---|
| Story barks (missions) | 15 | `bark_pro_raid`, `bark_pro_flight`, `bark_ch01_holmgang_crowd`, `bark_ch02_sea`, `bark_ch03_raid`, `bark_ch04_jorvik`, `bark_ch05_fight`, `bark_ch06_rumours` (was `dlg_ch06_rumours`, clash 4), `bark_ch07_wedding`, `bark_ch12_ring` / `_silence` (were `cs_ch12_*`), `bark_ch11_march`, `bark_ch13_siege`, `bark_ch14_road`, `bark_ch15_battle`, `bark_ch16_aftermath` | ~225 | DD / NW |
| Ambient hub states (world 3.7) | 13 | `bark_amb_steading_yule`, `_steading_spring`, `_jorvik_winter`, `_jorvik_spring`, `_jorvik_thing`, `_jorvik_thingfield`, `_cyneburh_summer`, `_cyneburh_autumn`, `_cyneburh_christmas`, `_fens_frozen`, `_fens_thaw`, `_road_day`, `_road_dusk` | ~585 barks + ~78 overheard scenes (~390 lines) | NW (world 3.7 gives counts only: 30–60 barks and 4–8 overheard scenes per state) |
| Companion hub sets | 10 | `bark_comp_eydis`, `_sigtrygg`, `_wynstan`, `_hrolf`, `_cenwulf`, `_leofrun`, `_beornoth`, `_hallbjorn`, `_asgeir`, `_kolbeinn` | ~400 | NW (side-content 12 lists topics) |
| Generic archetypes | 25 | `bark_gen_<archetype>`: dane_warrior, dane_farmer, dane_child, dane_old, skald, thrall, trader, saxon_thegn, saxon_ceorl, saxon_wife, saxon_child, priest, monk, reeve, guard_dane, guard_saxon, fen_folk, outlaw, frisian, sailor, horse_master, smith, alewife, beggar, slave_dealer | ~300 | NW |
| Crowds | 3 | `bark_crowd_thing`, `bark_crowd_court`, `bark_crowd_parley` | ~75 | NW |
| **Total** | **66** | | **~1,585 + ~390 overheard** | |

---

## 11. Duplicates and id clashes

| # | What clashes | Where | Recommendation |
|---|---|---|---|
| 1 | Chapter number width in scene ids: `dlg_ch1_*` (act1, prototype) vs `dlg_ch06_*` (act2) and `dlg_ch01_*` (unity 6.3, 7.1) | act1 4–9, act2, unity | Use two digits for all scene and cutscene ids (`dlg_ch01_`…`dlg_ch16_`). Flags keep their one-digit form (`ch1_*`); no flag rename. |
| 2 | `cs_ch01_cloak` (unity 7.1 example) vs `cs_ch01_holmgang` (act1 4.7); reachability root `dlg_pro_start` (unity) is not in the act1 list | unity 7.1, act1 | Unity examples should use `cs_ch01_holmgang`; add `dlg_pro_start` as the id of the Prologue's first talk (act1 4.7 row 1). |
| 3 | Act I hub talk ids `hub_w_*` / `hub_s_*` have no `dlg_` prefix and look like flags (`hub_s_pen` scene vs `hub_s_pen_mark` flag) | act1 10, prototype | Rename scenes to `dlg_hub_w_*` / `dlg_hub_s_*`; flags unchanged. |
| 4 | Barks typed as cutscenes or dialogue: `cs_ch01_hrolf_entry`, `cs_ch12_ring`, `cs_ch12_silence`, `dlg_ch06_rumours` | act1, act2, act3 | Re-id as `bark_*` (section 10), or as `dlg_*` if they keep a camera. `cs_ch01_hrolf_entry` stays a cutscene only if it gets a Timeline. |
| 5 | `dlg_hub_s_empty_pen` (act1, leave route, Ch 3) duplicates A1 S2 `hub_s_pen` (side-content) | act1, side-content 4 | One scene: `dlg_hub_s_pen`, counted once under A1 S2. Both read `cenwulf_sold` and set `hub_s_pen_mark`. |
| 6 | Hallbjorn: bible and side-content `hallbjorn` vs act4 8.1 "new skald `hallbjorn_skald`" | bible 1.x, act4 8.1 | Use the existing `hallbjorn` (Sigtrygg's skald). He is not new. |
| 7 | Ending ids `red_ground`, `wolf_alone` vs `cs_epi_red`, `cs_epi_wolf`, `L_epi_red`, `L_epi_wolf` | bible 7.3, act4 8 | Keep the short asset ids; `EndingDef` holds the mapping. Documented here, no rename. |
| 8 | SQ19–SQ21, D1 and D3 designed twice with different steps and minutes (twins D 2.5 vs 1.5; D1 7 fires vs 9 rows + `a4_chronicle_name`; SC-11 says act4 §9 was never written) | act4 9, side-content 9–10 | side-content is canonical for steps and minutes; adopt act4's scene ids and key lines (section 8.4). |
| 9 | SQ13–SQ18 and C1–C4 in both act3 7 and side-content 7–8 (minutes agree, wording differs) | act3, side-content | side-content canonical. |
| 10 | Two people named Tidburh: `tidburh_fletcher` (Hartsey, act3 / world) and `tidburh_baker` (Haldwick, act4) break "one name, one person" | act3, world, act4 | Rename the fletcher to Wynflaed (`wynflaed_fletcher`); the name is unused elsewhere. |
| 11 | Short character ids in act4 13.1 (`ceolberht`, `tidwine`, `cynewald`, `wighelm`, `ottar`, `hallvard`, `thordis`, `folkmar`; act3 `hogni`) vs bible / act2 long ids (`ceolberht_gatewarden`, `tidwine_groom`, `cynewald_steward`, `wighelm_ealdorman`, `ottar_lawspeaker`, `hallvard_carver`, `thordis_volva`, `folkmar_frisian`, `hogni_salt_eye`) | act3, act4, bible | Use the bible's long ids in every `CharacterDef`. |

**Smaller notes (no action beyond the counting rule):** `dlg_ch10_dawn` is a container for
`dlg_ch10_dawn_<saved>` (counted once per variant group); `dlg_ch15_postern` in act4's notation
example is `dlg_ch15_postern_reunion`; the prototype's "young Wilfrith" guard (`dlg_ch3_questions`)
is not Wilfrith the Aetheling (side-content OQ4: rename the guard); `cs_ch05_aftermath` and
`dlg_ch5_aftermath` are the same scene, counted once; `father_ceolred` (act4) has no bible cast
row; the Kolfaxi bible row error (SC-17) has no dialogue impact.

---

## 12. Voice cast

How to read: **prototype lines** are measured from `game/js/content` (say lines, speaker as
written; think lines go to the player). **Authored total** = prototype × 0.85 (the act1 2.3 trim)
+ new lines estimated from the step tables above at 16 words per line. **TTS preset** is the
proposed `VoicePreset` id for the offline pipeline (unity 5.14); the casting note is taken from the
bible's voice line. Priority: 1 = record first (Prologue + Ch 1 vertical slice, M1), 2 = critical
path, 3 = side content and barks.

### 12.1 Main and recurring characters

| Id | Name | Variants | Languages | Prototype lines | New lines (est.) | Authored total (est.) | TTS preset | Casting note | Priority |
|---|---|---|---|---|---|---|---|---|---|
| `player` | Ulfr / Aldric (spoken + thought) | `aldric_child` (~30), `ulfr_teen` (~15) | Norse, English, a little Latin | 437 say + 612 think | ~555 | ~1,440 (+45) | `vp_player`, `vp_player_think` (inner voice, act1 OQ8), `vp_aldric_child` | Low, controlled; must play both languages as native | 1 |
| `sigtrygg` | Sigtrygg | — | Norse | 325 | ~110 | ~385 | `vp_sigtrygg` | Big, warm, dangerous; laughs before he threatens | 1 |
| `eydis` | Eydis | `eydis_young` (~10) | Norse (some English from Act II) | 326 | ~215 | ~490 | `vp_eydis` | Dry, quick, never sentimental out loud | 1 |
| `wynstan` | Wynstan | — | English, Latin, a little Norse | 262 | ~325 | ~550 | `vp_wynstan` | Gentle, precise, a scholar's rhythm; narrator for Hall and Kinslayer | 1 |
| `hrolf` | Hrolf | — | Norse | 147 | ~55 | ~180 | `vp_hrolf` | Flat, clipped, contempt worn as calm | 1 |
| `cenwulf` | Cenwulf (867) | — | English | 15 | ~2 | ~15 | `vp_cenwulf_young` | Same actor as old Cenwulf, younger read | 1 |
| `cenwulf_old` | Cenwulf | — | English, some Norse | 89 | ~165 | ~240 | `vp_cenwulf` | Gravel, loyal, plain words; Wolf ending narrator (fallback) | 2 |
| `thorvald` | Thorvald | — | Norse | 87 | ~0 | ~75 | `vp_thorvald` | Old priest's cadence, chant-ready | 1 |
| `osric` | Osric (also the hooded man) | `hooded_man` | English, Norse | 19 | ~105 | ~120 | `vp_osric` | Courteous, soft, never raises his voice | 1 |
| `eadwulf` | Eadwulf (father) | — | English | 16 | ~6 | ~20 | `vp_eadwulf` | Warm lord's voice, heard in memory | 1 |
| `leofrun` | Leofrun (adult) | `leofrun_child` (10) | English, Latin, Norse from Act II | 10 (child) | ~305 | ~315 | `vp_leofrun`, `vp_leofrun_child` | Bright, sharp, grief held in; narrator for Lord and Red Ground | 2 |
| `eadric` | Eadric | — | English, Latin | 0 | ~165 | ~165 | `vp_eadric` | Pious, tired, clever | 2 |
| `beornoth` | Beornoth | — | English | 33 | ~190 | ~220 | `vp_beornoth` | Hearty thegn, loud honesty | 2 |
| `arnbjorn` | Arnbjorn | — | Norse | 33 | ~35 | ~65 | `vp_arnbjorn` | Rough sea voice | 2 |
| `aethelhard` | Bishop Aethelhard | — | English, Latin | 0 | ~50 | ~50 | `vp_aethelhard` | Smooth, political | 2 |
| `gytha` | Gytha | — | English | 38 | ~8 | ~40 | `vp_gytha` | Quiet, Northumbrian; sings | 3 |
| `wulfstan` | Wulfstan | — | English | 38 | ~18 | ~50 | `vp_wulfstan` | Old soldier, slow | 3 |
| `hallbjorn` | Hallbjorn the Skald | — | Norse (chant) | 10 | ~85 | ~95 | `vp_hallbjorn` | Performer; Jarl ending narrator | 2 |
| `asgeir` | Asgeir | — | Norse | 23 | ~18 | ~38 | `vp_asgeir` | Young, eager | 2 |
| `kolbeinn` | Kolbeinn | — | Norse | 11 | ~25 | ~35 | `vp_kolbeinn` | Wry | 3 |
| `mildgyth` | Mildgyth | — | English | 0 | ~55 | ~55 | `vp_mildgyth` | Fen woman, hard | 3 |
| `father_ceolred` | Father Ceolred | — | English, Latin | 0 | ~55 | ~55 | `vp_ceolred` | Kinslayer narrator alt.; needs a bible row (OQ) | 3 |
| `ealhstan` | Ealhstan | — | English | 0 | ~40 | ~40 | `vp_ealhstan` | Drunk, ashamed | 3 |

### 12.2 Minor named characters (one TTS preset each, may share an actor)

| Id | Lines (est.) | Id | Lines (est.) | Id | Lines (est.) |
|---|---|---|---|---|---|
| `orm` | 27 | `kolr` / `geirr` / `solvi` | ~35 | `tidhelm` | 16 |
| `grimkell_lawspeaker` | 14 | `toki` | 14 | `bjarki` | ~25 |
| `eadgifu` | 9 | `wigmund` | 7 | `dudda` | 7 |
| `grim` | ~20 | saxon sentry (generic) | 6 | `saewine` | ~25 |
| `cuthwine` | ~18 | `saebald` | ~13 | `radbod` | ~33 |
| `wigbert` | ~13 | `ottar_lawspeaker` | ~10 | `svein` | ~9 |
| `hallvard_carver` | ~7 | `godric` | ~6 | `hereswith` | ~25 |
| `cynewald_steward` | ~21 | `bassa` | 10 | `wilfrith` (Aetheling) | 15 |
| `waldric` | 6 | `ceolberht_gatewarden` | 14 | `cudda` | 6+ |
| `hogni_salt_eye` | 6 | `bersi` | 25 | `tosti` | 20 |
| `beonna` | 5 | `heahmund` | 6 | `ketil` | 10 |
| `asa` | 3 | `aelfhere` | 8 | `thrand` | ~23 |
| `wulfmaer` | ~18 | `ceadda` | 15 | `bard_of_holm` | 15 |
| `wermund` | 15 | `thorkel` | 5 | `tidburh_baker` | 8 |
| `ealdhun` | 5 | `cola` | 15 | `ecca` / `ebba` | 20 |
| `beorhtel` | 15 | `wulfgar` | ~23 | `folkmar_frisian` | ~16 |
| `mother_hunig` | 10 | `tette` | 6 | `breguswith` | 4 |
| `wighelm_ealdorman` / `sigeweard` | 10 | herald | 5 | `skuli` | 3 |
| `tidwine_groom` | 5 | `sigeric` | 4 | `oswig` | 3 |
| `beorn` / `ceadwalla` | 5 | `oddi` (was "Ottar of Hagwood") | 8 | `wigheard`, `hauk` | 9 |

Minor named total: ~800 lines. Main and recurring total (12.1): ~4,560 lines (player counted with
think lines). **Named characters ≈ 5,360 lines.**

### 12.3 Generic voice pools

| Pool | Voices | Used by | Lines (est.) |
|---|---|---|---|
| Danish men | 3 (young, grown, old) | dane archetypes, guards, sailors, crowds | ~520 |
| Danish women and children | 2 | dane_farmer wives, children, thralls | ~260 |
| English men | 3 (young, grown, old) | thegns, ceorls, guards, reeves, monks | ~520 |
| English women and children | 2 | wives, children, alewife | ~285 |
| **Total** | **~10 voices** (6–8 if pitch-shifted) | 66 bark sets + overheard scenes | **~1,585 + ~390** |

**Grand total for VO: ~7,900 lines** (named ~5,560 after audit pass 2's new talks and scheduled
companion scenes + barks and overheard ~1,975 + epilogue cards read by narrators ~365), matching
section 1 within rounding.

---

## 13. Production notes: writing, TTS and recording order

1. **One line id per recorded file.** `Audio/VO/<locale>/<line id>.wav`; the TTS tool writes the
   placeholder and a real actor's take replaces it under the same id (unity 5.14). Never reuse a
   line id after a line is cut.
2. **Both languages are voiced in the player's locale**; the subtitle tag ([N] / (E) / italic Latin)
   carries the language. Norse chants and Hallbjorn's saga may be recorded in reconstructed Old
   Norse as an option (OQ).
3. **Think lines** (612 in the prototype) use a separate inner-voice preset for the same actor
   (`vp_player_think`), quieter and closer (act1 OQ8).
4. **Recording order:** M1 = Prologue + Ch 1 (~880 lines, the vertical slice); M2 = rest of Act I and
   SQ1–SQ6; M3 = Act II; M4 = Acts III–IV and epilogues; barks last, after the hub states are final.
5. **Line ids are stable before TTS:** run the Saga importer's id check (no duplicates, every `#ln:`
   present) before any batch; TTS cost is per line, and a re-id re-generates the file.
6. **Counting check:** after each act is written, replace the estimates in sections 1–9 with the
   importer's counts (lines, words) and the story bot's average one-path seconds.

---

## 14. Changes proposed by this document

No story content and no flags are added. The changes are id hygiene and canonical-source decisions:

| # | Change | Reason |
|---|---|---|
| P1 | Scene and cutscene ids use two-digit chapters (`dlg_ch01_*`) | clash 1; flags unchanged |
| P2 | A1 hub talk ids gain the `dlg_` prefix | clash 3 |
| P3 | `dlg_hub_s_empty_pen` merged into `dlg_hub_s_pen` | clash 5 |
| P4 | Bark-like `cs_` / `dlg_` ids re-id as `bark_*` | clash 4 |
| P5 | Tidburh the fletcher renamed Wynflaed (`wynflaed_fletcher`) | clash 10 |
| P6 | Hallbjorn is the existing `hallbjorn`, not a new `hallbjorn_skald` | clash 6 |
| P7 | side-content is canonical for SQ13–SQ21, C1–C4, D1, D3 steps and minutes; act4 scene ids adopted | clashes 8–9 |
| P8 | Long bible character ids used everywhere | clash 11 |
| P9 | Proposed new ids: `cs_mem_01`–`_12`, `bark_*` (66), `dlg_sqNN_*` / `cs_sqNN_*`, `dlg_ch08_cell_1` / `_2`, `cs_ch13_ally_*`, `dlg_ch15_parley`, `cs_ch05_act1_summary`, `dlg_pro_start` (as the Prologue's first talk) | gaps in the source docs |

---

## 15. Open questions

1. **Line targets vs budget.** The scene line targets in act1–act4 add up to ~22,700 spoken words on
   one path, but the D-minute budget allows ~14,800 (116 D × 128). Either cut scene targets ~35% or accept longer
   dialogue minutes (a typical run would grow from ~12.6 h to ~13.4 h). Audit pass 2 made the default a
   process: the `SagaImporter` word-ceiling validator moves surplus lines into counted optional talks
   (see "The answer in one table"); confirm before M2 writing.
2. Approve two-digit chapter numbers in scene ids (P1)?
3. Approve side-content as canonical for SQ19–SQ21 and D1 (P7), including D1's ninth row and
   `a4_chronicle_name`?
4. Approve merging the empty-pen scene (P3)?
5. Approve renaming Tidburh the fletcher to Wynflaed (P5)?
6. Add `father_ceolred` to the bible cast, or give the Kinslayer narration to Wynstan only?
7. TTS engine and licence for shipped placeholder VO (unity Q9).
8. Think lines: a separate inner-voice preset, or the same voice with a filter (act1 OQ8)?
9. Ch 15 ParleyDuel: one sequence `dlg_ch15_parley` with rounds, or one sequence per round?
10. Record Norse chants and the Jarl saga in reconstructed Old Norse, or in the player's locale?
11. Rename the prototype's "young Wilfrith" guard (side-content OQ4)?

---

## 16. New flags

This document adds **no flags**. Every flag in the tables above comes from the story bible, the act
documents or side-content.

| Id | Set where | Read where |
|---|---|---|
| — (none) | — | — |
