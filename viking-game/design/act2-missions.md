# The Wolf of Two Bloods: Act II Mission Design, "The Saxon Court" (Chapters 6–10)

**Status:** build design, version 1 (Unity planning). **Owner:** mission design, Act II.
**Binding sources:** [`story-bible.md`](story-bible.md) (names, ids, flags, dates; it wins every
disagreement) and [`playtime-budget.md`](playtime-budget.md) (minute targets). Canon sources:
[`../storyline.md`](../storyline.md), [`../dialogue-scripts.md`](../dialogue-scripts.md) (Scenes 6, 7
and 8 are used here), [`../combat-and-skills.md`](../combat-and-skills.md).

This document is what Act II is built from: the Cyneburh hub, five chapter missions, every beat,
fight, choice, cutscene and key line, with minute estimates that add up to the budget. Act II has
no prototype scenes (the browser prototype stopped at the end of Act I), so every scene here is new;
prototype names, flags and lines from Act I are reused wherever Act II calls back to them.

| Chapter | Title | Critical path (budget) | Critical path (this doc) | Optional content it unlocks | Intensity |
|---|---|---|---|---|---|
| 6 | Heathen in a Christian Hall | 21 | **21** | 39 | 2 calm |
| 7 | The Ealdorman's Welcome | 25 | **25** | 55 | 3 build |
| 8 | The King's Errand | 24 | **24** | 21 | 4 build |
| 9 | Proof | 30 | **30** | 0 | 4 peak |
| 10 | Twelfth Night | 26 | **26** | 0 | 5 peak |
| **Act II** | | **126** | **126** | **119** (SQ7–SQ12 87 + B1–B4 32) | |

Every chapter hits its budget exactly, every branch lands within ±15% of its chapter (section 11),
and the type mix of each chapter matches the budget row (section 12).

---

## Contents

0. [How to read this document](#0-how-to-read-this-document)
1. [Act II at a glance](#1-act-ii-at-a-glance)
2. [Cyneburh: the Act II hub level](#2-cyneburh-the-act-ii-hub-level)
3. [Systems new or changed in Act II](#3-systems-new-or-changed-in-act-ii)
4. [Chapter 6: Heathen in a Christian Hall](#4-chapter-6-heathen-in-a-christian-hall)
5. [Chapter 7: The Ealdorman's Welcome](#5-chapter-7-the-ealdormans-welcome)
6. [Chapter 8: The King's Errand](#6-chapter-8-the-kings-errand)
7. [Chapter 9: Proof](#7-chapter-9-proof)
8. [Chapter 10: Twelfth Night](#8-chapter-10-twelfth-night)
9. [Act II side content and companion moments](#9-act-ii-side-content-and-companion-moments)
10. [What Act II hands to Act III](#10-what-act-ii-hands-to-act-iii)
11. [Branch timing check](#11-branch-timing-check)
12. [Minute summary against the budget](#12-minute-summary-against-the-budget)
13. [Build notes for Unity](#13-build-notes-for-unity)
14. [New ids: characters, places, items, enemies](#14-new-ids-characters-places-items-enemies)
15. [Open questions](#15-open-questions)
16. [New flags](#16-new-flags)

---

## 0. How to read this document

### 0.1 Minutes and their assumptions

Every minute here uses the assumptions in `playtime-budget.md` section 1. The ones used most:

| Assumption | Value | Source |
|---|---|---|
| Player | first playthrough, Warrior (Normal), watches cutscenes, explores modestly | budget 1.1 |
| Voiced dialogue | 150 words per minute, +10% for camera and acting | budget 1.3 |
| Reading (letters, charters, tablet cards) | 200 words per minute | budget 1.3 |
| Choices | ordinary 10 s, key 30 s, timed 6–8 s | budget 1.3 |
| Speech share | a dialogue minute is ~85% speech; a cutscene minute ~60% | budget 1.3 |
| Movement | walk 1.5 m/s (chained walk, walk-and-talk, indoors), jog 3.5 m/s, sprint 6 m/s, canter 9 m/s, crouch 1.0 m/s | budget 1.2 |
| Encounter lengths (first successful try) | skirmish 1.2–1.6 min, large skirmish 3.2, duel 1.2–1.5, boss two phases 5, small shield-wall 2.5, stealth medium 3.3–5 | budget 1.4 |
| Retry factors (already inside every combat, stealth and wall minute) | skirmish ×1.25, duel/boss ×1.4, stealth ×1.2, shield-wall ×1.2 | budget 1.5 |
| Investigation | tablet link or "press" with a clue ~20 s; examine an object ~30–40 s; question a witness ~40 s (≈90 words + 1 choice) | this doc, 3.1 |
| Menus | ~1 min per chapter, inside the Explore column | budget 1.6 |

A beat's **Min** column is the minutes an average player spends; its **Assumptions** column shows
the arithmetic. Some beats use half minutes so that a chapter's beats match the budget's type
columns exactly.

### 0.2 Type codes

From `playtime-budget.md` section 3: **E** explore / travel / menus, **C** combat, **S** stealth,
**W** shield-wall, **D** dialogue and choices, **K** cutscenes, **I** puzzles / investigation.

### 0.3 Notation

| Notation | Meaning |
|---|---|
| `a2_flag` | a story flag (story bible section 6); new ones are listed in section 16 |
| `{IF cond}` | the line or block plays only if the condition is true |
| `Crown +10` | faction change (clamped −100..+100); tiers from story bible 4.2 |
| `Name +1` | Name meter (positive = Aldric, negative = Ulfr) |
| `bond.leofrun +1`, `trust.wynstan −1` | bond and trust counters |
| **NAME:** line | spoken line; *(italics)* are stage directions; (N) = spoken in Norse, subtitled; otherwise English |
| `cs_ch06_cart` | a cutscene id; `dlg_ch06_king` a dialogue scene id; `enc_ch08_lane` an encounter id |
| **PLAYER** | the hero; the shown name follows `state.playerName` |

### 0.4 Unity systems named in the beat sheets

These are the gameplay services the beats call on. They are named here so every chapter uses the
same words; their full technical design lives in the systems documents.

| System | What it does in Act II |
|---|---|
| `PlayerController` | third-person movement, climb, crouch, carry; Cinemachine 3.x `CinemachineCamera` third-person follow rig (interior distance ~4.5 m, exterior ~6 m) |
| `CombatDirector` | real-time melee (combat doc Part 1): max attackers by difficulty, morale, surrender, wounds |
| `StealthDirector` | visibility and noise, guard states (Suspicious → Searching → Alert), takedowns, language bluff |
| `TailController` | new in Act II: following a target through crowds (section 3.2) |
| `ShieldWallDirector` | the wall (combat doc Part 2): Brace, Heave, stabs, Fill/Exploit the gap, commands |
| `DialogueRunner` + dialogue camera | voiced lines, choices, a Cinemachine shot/reverse-shot rig; walk-and-talk mode keeps control |
| `CutscenePlayer` | Unity Timeline sequences with Cinemachine cameras; all skippable |
| `InvestigationBoard` | new in Act II: Wynstan's wax tablet (section 3.1) |
| `MiniGameHost` | Horn and Hold, the Pax, the bargain translation, tafl (section 3.3) |
| `RideController` | horse riding and mounted walk-and-talk (section 3.5) |
| `CrowdDirector` | ambient townsfolk on a NavMesh (AI Navigation package `com.unity.ai.navigation` 2.x); crowds react to faction tier |
| `FactionService`, `StoryState`, `CheckpointService`, `PlaytimeTracker`, `BarkSystem` | standings and tiers, flags, checkpoints, telemetry (budget section 7), short ambient lines |

---

## 1. Act II at a glance

### 1.1 The act in one paragraph

Act I made the player a Dane. Act II drops him, chained and half-dead, into the Saxon kingdom he
was born for, and asks whether he can be a Saxon. The answer is never given by the game; it is
given by the player, in public, again and again: before the King (Ch 6), at the font (Ch 6), in
Osric's arms in front of the court (Ch 7), on a riverbank facing his sister (Ch 8), before the
Witan (Ch 9) and in a burning town where he can save only one person he loves (Ch 10). Act I's
weapons were the axe and the shield-wall. Act II adds **words and proof**: an investigation
system, a court case built from evidence the player has to find, bluffs, a drinking contest and a
pickpocket at Mass. The act still has its action peaks: the river fight with Eydis's war-band
(Ch 8), the trial by combat against Waldric the Frank (Ch 9) and the night Cyneburh burns (Ch 10).

### 1.2 Chapter table

| Ch | Title | Dates | Location ids | Critical (E C S W D K I) | Key choice (flags) | Twist or reveal |
|---|---|---|---|---|---|---|
| 6 | Heathen in a Christian Hall | 27–29 Aug 883 | `cyneburh` | 21 (5 2 0 1 8 4 1) | identity (`a2_claimed_*`, `a2_honest_with_eadric`); baptism (`a2_baptized_*`) | Wessex remembers Haldwick; Osric is coming |
| 7 | The Ealdorman's Welcome | 6–8 Sep 883 | `cyneburh` | 25 (3 3 3 0 6 4 6) | answer to Osric (`a2_played_along` / `a2_pushed_osric` / `a2_osric_warned`) | **twist 2: Leofrun is alive and loves Osric** |
| 8 | The King's Errand | 14–15 Oct 883 | `cyneburh`, `brueford` | 24 (5 6 0 3 6 4 0) | Eydis (`a2_eydis_captured` / `_freed` / `_bargain`) | Eydis leads the war-band; Hrolf's "ravens" watch her |
| 9 | Proof | 26–28 Dec 883 | `cyneburh` | 30 (3 7 4 0 6 4 6) | evidence routes (`a2_witness`, `a2_ring_how`, `a2_stole_osric_charter`); Waldric's fate | the Witan hears the proof; Osric claims the judgment of God |
| 10 | Twelfth Night | night of 5–6 Jan 884 | `cyneburh` | 26 (2 10 0 3 4 5 2) | save the King / Leofrun / Wynstan (`a2_saved_*`) | **twist 4: Osric sold the gate watch** |

Leofrun is 19 when Aldric meets her on 6 September and turns 20 on 20 September (story bible
C11); her birthday falls inside SQ10 Letters for Leofrun. Aldric is 24 throughout.

### 1.3 Pacing across the act

```
Intensity  5 |                                         ##### Ch10
           4 |                     ##### Ch8  ##### Ch9
           3 |          ##### Ch7
           2 | ##### Ch6
           1 |
             +--------------------------------------------------------
               hub opens  (hub)     hub: SQ10, SQ11, SQ12   no hub between 9 and 10
```

The hub is open between every chapter until the Witan (Ch 9 beat 5). Ch 6 is deliberately calm
after the Act I finale (budget section 6). Ch 9 runs straight into Ch 10 to keep the momentum of
the act's two peaks; the eight days between them pass on a chapter card.

### 1.4 What Act II reads from earlier acts (inputs)

| Input (flag or counter) | Where Act II reads it | What changes |
|---|---|---|
| `ch5_held_short` / `_mid` / `_long` → `a2_ashby_held` (1/2/3) | Ch 6 start | **no faction change** (Ch 5 already applied Ashby's Crown reward; story bible 6.4, audit F01); Beornoth's and the King's lines; thegns from the ridge salute you in the yard if long |
| `ch5_told_beornoth_aldric` / `_ulfr` / `_silent` | Ch 6 walk and interrogation | what Beornoth wrote in his report; the King's opening |
| `ch5_named_hrolf` | Ch 6 interrogation, Ch 9 rebuttal 3 | the King already knows Hrolf's wing stepped back |
| `ch5_spared_scout` | Ch 6 walk, Ch 7 witnesses, Ch 9 rebuttal 3, Ch 10 companion | Cuthwine greets and vouches for you: `Crown +5`, `a2_cuthwine_vouched` (Ch 6 beat 2; moved here from Ch 5 by act1 canon change 6, audit F11) |
| `ch5_spoke_across_river` | Ch 6 walk | Saebald jokes about the talking Dane |
| `ch4_cenwulf_tells_wessex` | Ch 6 walk and interrogation | Cenwulf is already in Cyneburh and has told everyone your name; it backs your claim |
| `ch4_told_cenwulf`, `cenwulf_freed` / `cenwulf_bought` / `cenwulf_sold` | Ch 6–10 | whether and when Cenwulf is at court; Ch 9 witness; Ch 10 companion |
| `argued_for_war` / `argued_against_war` / `ch4_thing_silent` | Ch 6 interrogation | the King's Frisian gossip about the Thing |
| `knows_osric_traitor`, `ch4_saw_ring_only`, `heard_finish_it` | Ch 7 embrace option 3; Ch 9 your own testimony | |
| `knows_leofrun_alive` | Ch 7 Leofrun scene | whether twist 2 is a confirmation or a shock |
| `pro_promised_leofrun`, `pro_took_osric_penny` / `pro_refused_osric_penny`, `pro_hwita_trick` | Ch 7 | callbacks: "wolf-queen", Osric's new penny |
| `searched_archive` + item `charter`, `ch2_charter_burned` | Ch 6 backing; Ch 9 charter route | |
| `monks_freed` / `monastery_burned` / `wynstan_thrall`, `ch3_wynstan_collared`, `trust.wynstan` | Ch 6 (Wynstan's oath, the bishop's coldness, the collar), Ch 10 | |
| `thor_hammer_given`, `ch3_hammer_traded`, `ch1_prayed_christ` | Ch 6 baptism | the hammer on the altar steps; "the old words" |
| `horse_sacrificed` | Ch 6 stables, Ch 8 ride | Kolfaxi or a Saxon horse |
| `eydis_saw_betrayal`, `bond.eydis`, `eydis_romance`, `yielded_to_bjarki`, `ch5_eydis_night` | Ch 8 | Eydis's lines; witness flag |
| `hub_w_taught_kolbeinn`, `ch2_stopped_kolbeinn` | Ch 8 lane wall | Kolbeinn's reaction |
| `ch2_translated_*`, `ch5_translate_*` | Ch 8 bargain | Beornoth's and Eydis's read of you as a translator |
| `bjarki_spared` / `bjarki_dead` / `lost_to_bjarki` | Ch 8 ravens' barks; Ch 10 | Hrolf's men hate you for Bjarki (dead) or mock you (lost) |
| Faction tiers (all five) | everywhere | bluffs, guards, prices, crowd barks, ally events (section 3.0) |

### 1.5 Canon changes made in this document

Everything else in the source documents is kept. Each change below is deliberate.

| # | Change | Was | Why |
|---|---|---|---|
| A2-1 | Osric's embrace line says **"Sixteen years I've prayed for this."** | "Fifteen years" (Scene 7) | Story bible C1 (Sep 883 is sixteen years after Oct 867). |
| A2-2 | The baptism **choice is made at the river**, two days after the interrogation, on the feast of the Beheading of St John the Baptist (29 Aug). The King's offer stays in the hall scene; all canon lines are kept. | choice in the hall | A real-time 3D game needs the ceremony staged where it happens; the two-day gap fits Beornoth's yard test between them. |
| A2-3 | **Who backs the "Aldric" claim:** the charter (item `charter`), **or** Wynstan if `monks_freed` or `trust.wynstan` ≥ 2, **or** Cenwulf's rumour if `ch4_cenwulf_tells_wessex`. | `has_charter OR wynstan present` | `wynstan_joined` is true on every Act I path, so the canon rule made the "mocked" branch unreachable. |
| A2-4 | Baptism moves the Name meter: accept `Name +1`, refuse `Name −1`, pretend 0. | no Name change | The most public identity act in the game should touch the meter. |
| A2-5 | "I saw the ring" (Ch 7) is offered if `knows_osric_traitor` **or** `ch4_saw_ring_only`. | `knows_osric_traitor` only | A player caught at the bathhouse still saw the ring. |
| A2-6 | Ch 7's poison is **wolfsbane** (monkshood). The trail reaches the steward if the player secures **2 of 3 links** (Bassa's confession, Tette's identification, the keys deduction); otherwise it goes cold. | "mini investigation", outcome unspecified | Makes `a2_poison_trail` (`steward` / `cold`) a result of play. |
| A2-7 | Ch 8 keeps the **small shield-wall on all three branches**; the bargain branch adds a translated negotiation instead. Every branch ends with a short fight against **Hrolf's "ravens"**, men Hrolf put in Eydis's band to watch her (new minor character Skuli the Crow). | "skipped on the bargain path" (budget beat note) | The choice happens after the wall; the ravens give every branch an equal gameplay beat and show Hrolf's reach. Minutes are unchanged. |
| A2-8 | **Beornoth understands some Norse.** He says so only after the river. | unstated | Pays off the canon joke "She's... surrendering terms." and gives his "slipped away" line its weight. |
| A2-9 | **Ch 9 dates and the horns.** The Witan and the trial are on 28 December. The horns at the end of Ch 9 are a **false alarm**: a beacon lit on Eorlsdun draws the King and his hearth-troop out for three days, and the verdict is postponed to Twelfth Night with Osric under guard. In Ch 10 the player learns the beacon was Hrolf's rehearsal for timing the watch. | "before the verdict can be given, horns sound" with the attack itself on 5 Jan | Reconciles the storyline with the dated timeline (Christmas vs 5–6 January) and makes twist 4 fairer. |
| A2-10 | **Trial by combat** is Frankish law that Osric invokes; Eadric allows it because the Witan is split. | unexplained | Wessex did not use judicial combat; a line from Wynstan covers it. |
| A2-11 | **How the ring proves anything:** Osric's ring is inscribed **"+ OSRIC MEC AH"** ("Osric owns me") and its boar has a **nick across the snout** that also shows in the wax seal on the forged charter. Cenwulf buried Eadwulf's own boar ring with him. | "the Ring" as evidence, unspecified | Gives the Witan a real, readable proof chain and answers "any kinsman might wear a boar". |
| A2-12 | `a2_witness` gets a fourth value, **`self`**: if no witness is available the player testifies alone. The Witan never fails; evidence quality sets **Witan favour** and `a2_case_strength`. | three values | No playthrough can be blocked at the Witan. |
| A2-13 | Players who **already hold the charter** defend it from Cynewald's hired thieves in the scriptorium (reverse stealth) instead of stealing Osric's copy. | only the theft route | Keeps both charter routes equal in length (S4) and real content. |
| A2-14 | Ch 10: those you do not save also cost something small: King `Crown −5`; Wynstan `trust.wynstan −1`, `Church −5`; Leofrun `bond.leofrun −1`. | "remembers that you didn't come" | Makes "remembers" mechanical as well as spoken. |
| A2-15 | **Captured Eydis escapes** in the Twelfth Night attack (Hrolf's men break the hostages' house) and spares you in the burning yard. New flag `a2_eydis_escaped`. | unstated | Act III needs her back with the Danes (SQ15, Ch 13). |
| A2-16 | **Cenwulf in Act II.** If `ch4_told_cenwulf`, he is in Cyneburh from Ch 6 (a "pilgrim with a bad knee" at the minster guest-house). Otherwise, if freed or bought, he arrives after Ch 7, drawn by talk of Osric's embrace. If freed, he leaves for Haldwick after Ch 10 (`a2_cenwulf_north`); if bought, he stays with you. | his Act II whereabouts unstated | Needed for the Ch 9 witness and the story bible's Ch 15 opener rule. |
| A2-17 | Ch 6 **lodging** follows the identity claim: minster guest-house (Aldric, backed), Beornoth's hall (Aldric unbacked, or "I don't know"), the hostages' house (Ulfr). New flag `a2_lodging`. | unstated | Cheap, visible reactivity; seeds SQ9. |
| A2-18 | Ch 6's yard test grants **1 bonus skill point ("Beornoth's lesson")** for the Thegn tree. | tutorial only | Part of the ~8 story bonus points (combat doc 3.1); it teaches the player to try the Saxon tree. |
| A2-19 | **Saving the King is `Crown +15`**, not +30; the Witan's Crown reward is +0/+3/+6/+10; capturing Eydis is `Crown +15`; and Act II adds two Crown costs: shielding Tette from the reeve (C7.5, −15) and defying the Brueford levy (C8.0, −20). | canon `Crown +30`; no Crown costs in Act II | Story bible C14: with v1 values Crown ended Sworn in 79% of random runs and Hostile almost never; Crown content below Trusted was dead. |
| A2-20 | **No Crown at the Ch 6 gate for Ashby** (`a2_ashby_held` changes lines only); Cuthwine's vouching (`ch5_spared_scout`) gives `Crown +5` in the Ch 6 walk. | `Crown +5/+10/+15` at the gate | Ch 5 already paid Ashby's Crown (double count, audit F01); act1 canon change 6 moved Cuthwine's +5 here (audit F11). |
| A2-21 | **Ch 6 is 21 minutes** with a fyrd drill (W 1) and a walked baptism procession; Ch 8's pickets carry the first hint of Eydis (Hild) and of Hrolf's ravens (the token); Ch 9's witness beat is a fetch walk (E 1, D 1) and the Witan walk starts at the minster close (90 m); the Ch 10 recap is uncounted and replaced by Osric's ship leaving the water-gate. | v1 beats | Audit pass 2 (F1, F8, F10, F11). |

---

## 2. Cyneburh: the Act II hub level

### 2.1 Overview

| Item | Value |
|---|---|
| Scene | `L_cyneburh` (hub), with state layers `cyneburh_summer` (Ch 6), `cyneburh_autumn` (Ch 7–8 and the hub after them), `cyneburh_christmas` (Ch 9, Ch 10 feast), `cyneburh_burning` (Ch 10 after the gates open) |
| Size | 400 × 300 m inside the walls (budget 1.2: ~2 min to jog across); the approach road and river meadows add ~150 m outside the south and west walls |
| Look | a West Saxon burh on a low rise in a river bend: earth bank and timber palisade, thatched halls, one stone minster church, the gold dragon of Wessex over the King's hall. Crown blue `#2c4f86` on guards; Church brown `#6b5136`; Folk green `#5d6b3a`. Osric's household wears Haldwick blue-and-gold with a green band (his own colour) and the boar. |
| Fast travel | none; the median distance to the next critical objective is under 60 s of jogging (budget 1.2 rule) |
| Parole | Ch 6–7: the player cannot leave by any gate (guards turn him back with a bark). From Ch 8 the King's errand grants free passage. |

### 2.2 Map

```
                          N    the river (flows west to east)
 ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
 |  [HOSTAGES']   [NORTH WATER-GATE + 3 jetties]                    [RIVER STEPS]  |
 |  [ HOUSE   ]   [TANNERS' LANE: tannery yard, Tette's hut]        [ baptism ]    |
 |                                                                                  |
 |  [ GUEST-HALL ]   [BUTTERY][====== KING'S HALL ======][BOWER]   [ ST MARY'S    ] |
 |  [ (Osric's   ]   [kitchen]   (royal mound, +2 m)      [stair]  [ MINSTER:     ] |
 W  [  lodging)  ]          [   COURTYARD 60 x 40   ]               [ church, bell ] E
 |  [WEST WICKET]           [   (trial ground)      ]   [STABLES]  [ tower, scrip-] |
 |   (postern)              [===== WITAN HALL =====]               [ torium, guest] |
 |                                                          ==== EAST GATE ====>  to
 |  [THEGNS' HALLS]     M a r k e t   S t r e e t           [infirmary, garth]  Eorlsdun
 |  [BEORNOTH'S HALL]   (200 m, 8 m wide)       [SMITHY]                             |
 |  [ practice yard ]   [ MARKET SQUARE 90 x 60, Mother Hunig's stall ]             |
 |                      [====== SOUTH GATE ======]                                   |
 ------------------------------|----------------------------------------------------- 
                               |  the Wessex road (cart approach, 300 m)
                               S
```

### 2.3 Districts

| Sub-area id | What and where | Size | Landmark | Used in |
|---|---|---|---|---|
| `cyneburh_south_gate` | main gate on the Wessex road; Ceolberht's gatehouse | gate passage 10 × 6 m | twin timber towers, the watch-fire brazier | Ch 6 arrival, Ch 10 |
| `cyneburh_market` | market square and Market Street | square 90 × 60 m; street 200 × 8 m | the market cross; Mother Hunig's herb stall | Ch 6 rumours, Ch 7 herb-wives, Ch 10 Wynstan route, SQ7 |
| `cyneburh_kings_hall` | the King's hall on the royal mound | 40 × 12 m inside, 7 m to the ridge | the high seat under the gold dragon; two hearths | Ch 6, 7, 10 |
| `cyneburh_bower` | the King's two-storey chamber, east of the hall, outside stair | 14 × 10 m | the stair (3 m wide, 18 steps) | Ch 10 King route |
| `cyneburh_buttery` | buttery and kitchen west of the hall; ale cellar beneath | 16 × 10 m + cellar 20 × 6 m | the "high jug" on its hook | Ch 7 search, Ch 10 King route |
| `cyneburh_courtyard` | open ground between hall and Witan hall | 60 × 40 m | hazel-rod lists set up in Ch 9 | Ch 6 yard test (practice corner), Ch 9 trial |
| `cyneburh_witan_hall` | council hall | 25 × 10 m | benches in a horseshoe; the King's chair; a gallery | Ch 9 |
| `cyneburh_minster` | St Mary's minster: church, bell tower, scriptorium, infirmary, guest-house, herb garth | 80 × 70 m | the wooden bell tower (14 m) | Ch 6, Ch 7 infirmary, Ch 9 Mass and scriptorium, Ch 10 Wynstan route |
| `cyneburh_river_steps` | stone steps into the river below the minster | 20 × 12 m | a carved stone cross at the water | Ch 6 baptism |
| `cyneburh_guest_hall` | lodging for great guests; Osric's from Ch 7 | 30 × 14 m, two floors; yard 40 × 25 m | the iron-bound chests in the upper solar | Ch 7, Ch 9 theft, Ch 10 Leofrun route |
| `cyneburh_west_wicket` | a small postern in the west wall beside the guest-hall | 1.2 m door | newly greased bar (Ch 9 clue) | Ch 9, Ch 10 |
| `cyneburh_hostages_house` | the house of Danish peace-hostages, steward Heahmund | 18 × 8 m | Tosti's carved wooden ship on the sill | Ch 6 lodging (Ulfr), SQ9, Ch 10 (Eydis's cell) |
| `cyneburh_water_gate` | North water-gate and three jetties | gate 6 m; jetties 30 m | Osric's ships moored here from Ch 7 | Ch 7, Ch 10 Leofrun route |
| `cyneburh_tanners_lane` | lane along the river: tannery yard, lime pits, Tette's hut | lane 120 × 5 m; yard 30 × 20 m | the lime pits | Ch 7 tail and fight, Ch 10 Leofrun route |
| `cyneburh_thegns_halls` | Beornoth's hall and two others, practice yard | yard 30 × 20 m | Beornoth's bull banner | Ch 6 lodging, SQ8 |
| `cyneburh_stables` | royal stables by the East Gate | 40 × 15 m | Kolfaxi (or the Saxon grey) in the end stall | Ch 6, Ch 8 |
| `cyneburh_east_gate` | gate to the downs road | 10 × 6 m | view of Eorlsdun beacon hill 3 km north-east | Ch 8, Ch 9 horns |

### 2.4 Hub states and who is where

| State | Season and light | What changes | NPCs of note (default positions) |
|---|---|---|---|
| `cyneburh_summer` (Ch 6) | late-August sun, harvest carts, open gates | crowds stare at "the Dane"; children follow you | Wynstan (scriptorium), Hereswith (infirmary), Beornoth (practice yard), Cuthwine (south gate, if spared), Cenwulf (minster guest-house porch, if `ch4_cenwulf_tells_wessex`) |
| `cyneburh_autumn` (Ch 7–8 and after) | September gold to October rain | Osric's two ships at the jetties; 40 of his men tented in the west meadow; Osric's banner on the guest-hall | + Osric, Leofrun, Cynewald, Bassa (guest-hall); Wilfrith (King's hall); Cenwulf (minster, from after Ch 7 if not already there) |
| `cyneburh_christmas` (Ch 9, Ch 10 feast) | snow, holly and ivy, torches at 16:00 | Christmas fair in the market; lists in the courtyard (Ch 9) | + Waldric (guest-hall yard, training); ealdormen Wighelm and Sigeweard; Eydis (Ch 9 only, under safe-conduct, if summoned) |
| `cyneburh_burning` (Ch 10) | midnight, fire | streets blocked by fire volumes and wreckage; three branch routes (section 8) | raiders, Osric's men, townsfolk fleeing |

### 2.5 Your lodging (Ch 6 to Ch 10)

Set in Ch 6 by the identity claim (`a2_lodging`). Each lodging has a bed (save point and rest:
heals Cracked ribs and Head blow, combat doc 1.5), a chest (stash) and a morning scene at the start
of Ch 7, Ch 8 and Ch 9.

| `a2_lodging` | When | Where | Who wakes you | Effect |
|---|---|---|---|---|
| `minster` | claimed Aldric and backed | minster guest-house, next to the scriptorium | Wynstan, with a lesson nobody asked for | Church barks warm up; reading lessons (B4) are one door away |
| `beornoth` | claimed Aldric but mocked, or "I don't know" | a bench in Beornoth's hall | Beornoth's snoring, then Beornoth | Crown barks; SQ8 starts here |
| `hostages` | claimed Ulfr | the hostages' house, with Tosti and Bersi | Tosti, asking if you have killed anyone today | SQ9 starts automatically; Heahmund the steward watches you |

### 2.6 Routes and access inside the hub

| Route | From → to | Notes |
|---|---|---|
| Main | South Gate → Market Street → courtyard → King's hall | the default path; 200 m, ~60 s jogging |
| Back lanes | thegns' halls → behind the market → Tanners' lane | narrower, darker; used for the Ch 7 tail and the Ch 9 theft approach |
| Minster path | market square → minster gate → river steps | church bells mark the hours (helps players read time of day) |
| Walls | wall-walk on the palisade (south and east only) | climbable from the gate towers in Ch 9 horns and Ch 10 |
| West wicket | guest-hall yard → outside the west wall | locked until Ch 9 (theft exit) |
| Minster drain | herb garth → under the church | secret; revealed by a Haldwick memory (B4 #9) or by Folk Trusted townsfolk in Ch 10; an alternate way into the chapel in Ch 10 |

---

## 3. Systems new or changed in Act II

### 3.0 From the original combat document to real-time third person: what changed for Act II

`combat-and-skills.md` was written so it could also serve a 2D or turn-based build. In Unity the
game is a real-time third-person action RPG. For the systems Act II uses:

| Area | Original document | Unity Act II version | Why |
|---|---|---|---|
| Group fights | "at most 2 enemies attack at once" | kept, enforced by `CombatDirector` attack tokens (Story 1, Normal 2, Hard 3); the others circle, throw, shout | the rule already suits real time |
| Duels and bosses | phases described in prose | phases are driven by thresholds (shield integrity, health %) with a **mid-boss checkpoint** at each phase change | budget 1.5: no retry costs more than ~3 minutes |
| Stealth | visibility meter + noise | kept; detection is a 3D vision cone (90°, 14 m lit / 7 m dark) and a hearing radius (wool 3 m, mail 8 m when jogging) | the doc's numbers become spatial |
| Language bluff | Speech skill + standing + clothes | kept as a dialogue interrupt when a guard turns Suspicious; success chance shown with the "Read the Room" skill; costs nothing to try once per guard | lets the hero's two languages matter in 3D spaces |
| Investigation | "question servants, search the buttery" (prose) | a full system (3.1) | the brief requires investigation that plays, not reads |
| Small shield-wall | Ch 8 "can be resolved without a full fight" | always fought (A2-7), 2.5 min; lane 6 m wide; the player's place in the line is fixed, commands Lock Shields, Heave Together, Hold! | equal branches |
| Thegn fighting style | a skill tree | the yard test teaches parry-and-counter with a sword and gives the "Beornoth's lesson" bonus point (A2-18); style switching stays a capstone feature | teaches without forcing a build |
| Wounds | list | Act II starts with **Cracked ribs** from Ashby (stamina regen −30%) so Hereswith's infirmary teaches healing in Ch 6 | tutorial through story |
| Faith trinkets | baptism changes trinket strength | applied from the moment of the Ch 6 ceremony; Saxon NPC barks react to a visible Thor's hammer (`Church −2` once per chapter if worn in the King's hall) | combat doc 3.6 |

**How faction tiers change Act II encounters (applies in every chapter):**

| Tier | Effect in Act II |
|---|---|
| Crown Trusted+ | Saxon guards accept English bluffs more easily (+20%); Beornoth covers for you in Ch 8 |
| Crown Honoured+ | royal armoury opens (long mail, Fine swords); huscarls join you in Ch 10's King route |
| Crown Distrusted− | guards follow you in the hub (a watcher NPC who must be lost before the Ch 9 theft: +1 min stealth, counted in its retry factor) |
| Kin Trusted+ | Danish raiders in Ch 8 hesitate (bluff succeeds automatically once); Eydis bargain option |
| Army Trusted+ / Honoured+ | Norse bluffs succeed more / automatically; in Ch 10 one raider per skirmish walks away from "Sigtrygg's son" |
| Army Hostile− | +1 berserker in Ch 10's final fight of each route |
| Church Trusted+ | free healing at the infirmary; Wynstan's bell signal shows the way in Ch 10 |
| Folk Trusted+ | townsfolk point the way (route hints) in Ch 7 and Ch 10; the tanner helps in Ch 7's fight |
| Folk Distrusted− | market prices +20%; a townsman reports your Ch 9 theft attempt (one extra guard) |

### 3.1 Investigation: Wynstan's wax tablet (`InvestigationBoard`)

Used in Ch 6 (tutorial), Ch 7 (the poison), Ch 9 (the case and the Witan) and the investigation
side quests (SQ7 The Bishop's Relic, SQ12 The Border Court). The design goal is that the player
**does** the investigating: looks at things in the world, asks the right person the right
question, connects facts and commits to a conclusion that can be wrong.

**The fiction.** Wynstan keeps a wax tablet for his chronicle. From Ch 6 he keeps a second one for
you "because you can't read yet, and I can't bear to watch you try to remember things." The UI is
that tablet (UI Toolkit), opened with the Journal button or automatically when a clue is found.

**Clue cards.** Every fact is a card with an icon, a one-line title and up to 40 words of text.

| Card type | How you get it | Example (Ch 7) |
|---|---|---|
| **Testimony** | asking a person (dialogue) | "Saethryth: your cup came from the high jug, not the round." |
| **Object** | examining a thing in 3D: pick it up, rotate, zoom; a detail must be found on the object | the twist of cloth with blue-purple dust in Bassa's bench |
| **Place** | noticing a trace in the world: footprints, a lock not forced, a burned candle | "The buttery door was opened with a key, not forced." |
| **Document** | reading (at 200 wpm; Wynstan reads aloud if the player has not learned letters) | Tette's sale-tally |
| **Memory** | a Haldwick memory or a prior chapter's knowledge, added automatically when relevant | "The postern: a hand with a boar ring lifted the bar." (Prologue) |

**Examine mode.** Hold the Examine button: the camera lowers to a shoulder close-up, interactable
objects within 4 m get a soft rim light (Normal: only within 2 m of the camera's centre; Story: all
within 4 m; Hard: none). An examined object opens in a viewer; rotating it to the right angle and
zooming on the detail (a highlighted region appears on Story and Normal after 15 s) creates the card.

**Questioning.** In dialogue, two extra verbs appear when the person has something to hide:

- **Ask** a topic (the normal choices).
- **Press** with a card: pick a card from the tablet to contradict them. The right card opens new
  testimony; a wrong card makes them close up for that topic (Normal: one more try; Hard: none).

**Deductions.** On the tablet, drag one card onto another. If the two connect, they fuse into a
**Deduction** card in Wynstan's handwriting (and he says a line). Wrong links cost only time and get
a dry Wynstan bark ("Those two have never met. Introduce them to something else."). There are no
penalties for experimenting except at an **Accusation**.

**Accusations.** A few moments are commitments: the player chooses a person, a place or an answer
and backs it with up to two cards. Accusations can be wrong, and a wrong one has a story
consequence (it never blocks the critical path; the story moves on with less).

**Hints.** After 60 s with no progress (Normal), Wynstan offers one hint line; Story offers it after
20 s and can highlight the next card to use; Hard offers none unless asked from the tablet menu.

**Telemetry.** All tablet time is type **I**. Time spent walking between clues is **E**.

**Minute rules used in the beat sheets:** examine an object 30–40 s; question a witness about 40 s
(≈90 spoken words, one Ask or Press); a deduction 20 s; an accusation 30 s (key choice).

### 3.2 Tailing (`TailController`)

Used in Ch 7 (Bassa) and SQ7 (the relic thief).

| Rule | Value |
|---|---|
| Follow band | stay 5–25 m behind the target; closer than 5 m raises Suspicion fast, farther than 25 m starts a **lose-sight timer** (15 s) shown as the target's icon fading |
| Look-backs | the target stops and looks back at authored **look-back points** (4 per tail) and at random once per 40 s; being in his cone (60°, 18 m) outside cover fills Suspicion |
| Cover | crowds (stand within 1.5 m of 2+ NPCs), carts, doorways, market stalls, shadows (dark areas halve the cone range) |
| Blend actions | stop at a stall and "browse", lean on a wall, carry a sack (picked up from a cart: +25% blend, −30% speed) |
| Suspicion | fills over 2 s in view (Normal); full = the target runs; a 20 s sprint chase follows; catching him (tackle prompt) continues the tail as an escort; losing him resets to the last look-back point (checkpoint) |
| Assists | Story: wider band 4–35 m, look-backs telegraphed by a cough, ghost trail shows the target's path; Normal: cough only; Hard: no cough, look-backs at random |

### 3.3 Mini-games (`MiniGameHost`)

All mini-games can be set to "assisted" in Accessibility (a single button press succeeds), and none
of them can block the story (see each chapter's failure states).

**Horn and Hold (drinking contest, Ch 9 and SQ8).** Three rounds. Each round the player lifts the
horn and must keep a sway marker inside a shrinking zone for 6 s (the horn tilts with the camera's
drunken drift; left stick counters). Each round adds a Drunk level: wider drift, slower input. The
opponent drinks on a script that can be beaten by reading his tell (Ch 9: Osric's horn is watered;
Examine shows its pale colour, and the player can swap horns during a toast). Failing a round lets
the player retry the contest once at the same table; failing twice falls forward (Ch 9 section).

**The Pax (pickpocket at Mass, Ch 9).** During the kiss of peace the player embraces the target; a
ring of three timing beats appears on the target's hand (he turns the ring when nervous). Press on
the beat as his attention leaves you (his eye icon goes to the altar). Three hits = the ring slides
off. A miss pauses (he looks at you); two misses end the Pax without the ring and the player must
use another route (Ch 9).

**The bargain translation (Ch 8).** Three exchanges between Beornoth and Eydis. Each line is heard
in its own language, then the player chooses how to translate it: **True**, **Kind** (softened) or
**Hard** (sharpened). The words chosen change the other side's reply and the deal (Ch 8 section).
This is the prototype's translation choice (`ch2_translated_*`, `ch5_translate_*`) in 3D.

### 3.4 Poison (Ch 7)

`Poisoned` is a status, not a wound: vision narrows to a vignette, sound dulls, movement drops to a
walk with a stagger, and the lock-on is disabled. In the scripted cup scene the player controls a
short stagger (section 5). It cannot kill on the critical path except in the `a2_osric_warned`
variant on Hard, where failing to reach help in time returns to the feast checkpoint.

### 3.5 Riding and mounted walk-and-talk (`RideController`)

Canter 9 m/s, gallop 13 m/s in 8-second bursts. During a mounted conversation, the companion rides
beside the player; if the player falls more than 25 m behind or gallops ahead, the line pauses and
resumes at the sentence break. Kolfaxi (black) or the Saxon grey (if `horse_sacrificed`). Camera
smoothing and an "auto-ride along the road" option are in Accessibility.

### 3.6 Witan favour (Ch 9)

A meter from 0 to 100 shown as a row of thegns' heads in the Witan hall who nod or look away. It
does not fail; it decides `a2_case_strength` and the Crown reward. Full rules in section 7.

---

## 4. Chapter 6: Heathen in a Christian Hall

### 4.1 Header

| Item | Value |
|---|---|
| Chapter | **6. Heathen in a Christian Hall** (Act II opens) |
| When | 27–29 August 883, late summer. The baptism is on 29 August, the feast of the Beheading of St John the Baptist. |
| Location ids | `cyneburh` (`cyneburh_south_gate`, `cyneburh_market`, `cyneburh_kings_hall`, `cyneburh_courtyard`, `cyneburh_thegns_halls`, `cyneburh_minster`, `cyneburh_river_steps`, `cyneburh_stables`); hub state `cyneburh_summer` |
| Critical path | **21 min** (E 5, C 2, S 0, W 1, D 8, K 4, I 1) |
| Optional unlocked | **39 min**: SQ7 The Bishop's Relic (13), SQ9 The Danish Hostages (11), B1 Court conversations (10), B4 Reading lessons and Haldwick memories (5) |
| Intensity | **2 (calm)**. The breath after Ashby Ridge. |
| Checkpoints | CP6.1 King's hall door; CP6.2 practice yard (after the drill); CP6.3 minster door (procession); autosave at the start of free roam |
| Companions | Beornoth (escort), Wynstan (from the interrogation on) |

### 4.2 Player goals and story purpose

**Player goals (as the objective list shows them):** "Stand before the King." → "Show Beornoth how
you fight." → "Go down to the river." → "Find your feet in Cyneburh (Wynstan, the infirmary, the
market)."

**Story purpose.**
- Turn Act I inside out: the Dane among Saxons, in chains, stared at, mocked by children.
- Introduce King Eadric (clever, calm, unreadable), Bishop Aethelhard, Abbess Hereswith, the burh,
  and the hub's rules (parole, lodging, the tablet).
- Make the player say **who he is** in public, and decide what to do with **faith**.
- Seed Osric's arrival (rumours), the hostages (SQ9), Ceolberht the gate-captain's sudden money
  (twist 4, deniable), and Wynstan's tablet (the investigation tutorial).

**What the player learns.**
- Wessex thinks Haldwick "burned with every soul in it". Osric is the King's honoured ally in the north.
- Eadric already knows more about the hero than he shows (Beornoth's report; a Frisian's gossip
  about the Spear-Thing; Cenwulf's rumour).
- The King values proof above all: "A charter proves a grant, not a murder."
- Osric is coming to court "with ships and silver" and a ward to marry the King's nephew.
- Cuthwine lived (if spared); Wynstan came over the ford of his own will; Kolfaxi is in the stables.

### 4.3 Level layout

| # | Area | Size | Landmarks | Routes | Content |
|---|---|---|---|---|---|
| 1 | The Wessex road, south approach | 300 × 20 m (cutscene only) | the palisade on its rise, the gold dragon banner | — | `cs_ch06_cart` |
| 2 | South Gate and Market Street | gate 10 × 6 m; street 180 m walked | Ceolberht's gatehouse, the market cross, the royal mound ahead | main only (escorted); the player walks in chains at 1.5 m/s | 4 content stops (beat 2) |
| 3 | King's hall | 40 × 12 m | high seat, two hearths, Wynstan standing by a pillar | — | interrogation (CP6.1 at the door) |
| 4 | Practice yard behind Beornoth's hall | 30 × 20 m | hay-butts, a weapons rack, a water trough (kick target) | — | yard test (CP6.2) |
| 5 | River steps below the minster | 20 × 12 m + river shallows 15 m | stone cross at the water; townsfolk on the bank | — | baptism (CP6.3) |
| 6 | The hub (free roam) | 400 × 300 m | see section 2 | main, back lanes, minster path; gates closed by parole | Wynstan, Hereswith, rumours, all Act II optional starts |

```
   Ch 6 critical path inside the hub (numbers = beats)

   [river steps]5-6 .........................................
        ^                                                     .
        | minster path                                        .
   [minster: Wynstan 7, infirmary 8]     [KING'S HALL] 3      .
        ^                                 ^                    .
        |                     courtyard   |                    .
        |   [practice yard] 4 <---------- +                    .
        |                                 | Market Street      .
        +------ [MARKET SQUARE: rumours 9] <-+                 .
                       ^                                       .
                 [SOUTH GATE] 2  <---- cart 1 (Wessex road)    .
```

Optional content in Ch 6's free roam: SQ7 starts at the minster (the relic's empty reliquary);
SQ9 starts at the hostages' house (automatic if `a2_lodging = hostages`, otherwise from Beornoth's
bark "Heahmund's beating those Danish boys again"); B1 (court conversations) unlock at the hall in
the evening; B4 (reading lessons) at the scriptorium.

### 4.4 Beat sheet

| # | Beat | Type | What happens | Min | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The cart (`cs_ch06_cart`) | K 1 | The cart of wounded reaches Cyneburh at dusk; Beornoth's bad hymn; Ceolberht at the gate wants "the Danes in the pit"; "This one's the king's." | 1 | `CutscenePlayer` | 1 Timeline shot list, 60 s |
| 2 | The walk in chains (`dlg_ch06_walk`) | E 2 | Escorted walk-and-talk with Beornoth up Market Street. Four stops: a child with a wooden sword ("Dane!"); Cuthwine (if spared: he tells Beornoth in front of the street "He had my life at Ashby and gave it back", `Crown +5`, `a2_cuthwine_vouched`) or Saebald; Cenwulf shouting your name from the minster porch (if `ch4_cenwulf_tells_wessex`) or two Danish hostage boys at the well; Kolfaxi (or a Saxon grey) in the royal stables | 2 | `PlayerController` (chained: walk only), `DialogueRunner` walk-and-talk, `CrowdDirector` | 180 m at 1.5 m/s = 120 s; ~200 words spoken across the walk |
| 3 | Before the King (`cs_ch06_hall_entry` then `dlg_ch06_king`) | K 1, D 3 | Pushed to your knees; Eadric reads Beornoth's report; reactivity lines; **key choice: who are you?**; backing; lodging; the bishop's offer; "The bishop wants your soul. I only want your sword." | 4 | `CutscenePlayer`, `DialogueRunner`, `FactionService` | entry 60 s; ~330 words + key choice 30 s + reactions = ~3 min |
| 4 | Beornoth's yard test (`enc_ch06_yard`) | C 2 | Next morning: blunted swords, first to three touches. Teaches parry, counter, shield bash, the sword's wider parry window; grants "Beornoth's lesson" (+1 Thegn point) | 2 | `CombatDirector` (sparring rules: no wounds, no death) | duel 1.5 min × 1.25 (tutorial fights use the skirmish factor, budget Prologue beat 9) = 1.9 |
| 4b | The fyrd drill (`enc_ch06_drill`) | W 1 | After the bout Beornoth puts you in the front rank of twenty fyrdmen: "You'll stand in a Saxon wall before Yule. Learn the words." Two commands taught by doing: **"Scyldas!"** (shields: lock and brace) and **"Stæpe!"** (step: the whole rank pushes one pace); one 30 s practice push against Saebald's rank. The same commands are called by Beornoth in Ch 8's wall and Ch 10's yard wall | 1 | `ShieldWallDirector` (drill rules: no Line Strength loss, no failure) | 2 commands × 15 s + one 30 s push = 60 s; no retry factor because the drill cannot be failed |
| 5 | The procession and the water (`dlg_ch06_baptism`) | E 1, D 2 | 29 August. **Walk the procession** from the minster door down to the river steps behind the bishop's cross and choir: townsfolk line the lane, children play "baptise the Dane", Wynstan falls in beside you for two lines, and you wade out yourself. Then, knee-deep in the river, the bishop asks the renunciation. **Key choice: accept, refuse or pretend.** Wynstan's follow-up if pretended | 3 | `PlayerController` (procession pace), `CrowdDirector`, `DialogueRunner` | walk 90 m at 1.5 m/s = 60 s, choir and crowd barks over it (no wait) = E 1; ~180 words + key choice 30 s + follow-up = D 2 |
| 6 | The baptism (`cs_ch06_baptism_accept` / `_pretend` / `_refuse`) | K 2 | Three variants (see 4.8); a memory flash of the Haldwick chapel; the King's nod or dry line; on refusal the bishop baptises two Danish hostage boys instead | 2 | `CutscenePlayer` | 120 s each variant (the walk down and the wade, which v1 showed as 27 s of cutscene, are now played in beat 5) |
| 7 | Wynstan (`dlg_ch06_wynstan`) | D 1 | At the scriptorium: Wynstan's tablet ("you can't read yet"); the thor's hammer returned (if laid down); the wooden cross (if trust ≥ 2); the collar (thrall path) | 1 | `DialogueRunner`, `InvestigationBoard` intro | ~110 words + 1 choice |
| 8 | The infirmary (`dlg_ch06_hereswith`) | D 1 | Abbess Hereswith binds the cracked ribs from Ashby; explains healing, rest and respec; her view of Osric's gifts to the minster | 1 | `DialogueRunner`, wound system, respec menu intro | ~110 words; the wound is cured on the spot |
| 9 | Ear to the crowd (`dlg_ch06_rumours`) | E 2, D 1, I 1 | Free roam to the market: overhear 3 of 5 rumours at eavesdrop spots; each makes a tablet card; link two cards into the first Deduction ("Osric of Haldwick is coming to court, with a ward to marry"). Objective completes at 3 rumours + 1 deduction; the hub is then fully open | 4 | `PlayerController`, `BarkSystem`, `InvestigationBoard` | walking between spots ~2 min (minster → market 150 m and around the square, with menus); 3 rumours × ~20 s speech = 1 min D; 2 cards read + 1 deduction ~1 min I |
| | **Chapter total** | E 5, C 2, W 1, D 8, K 4, I 1 | | **21** | | |

**Why 21 (audit F1, pass 2).** v1 Ch 6 was 65% dialogue and cutscene (D 8 + K 5 of 20): an act opener with
almost nothing to do. The pass keeps every line, makes the baptism procession playable (K 1 becomes E 1),
and adds one minute of real play that later chapters use: the fyrd drill teaches the Saxon wall commands
before Ch 8 and Ch 10 call them. Ch 6 is now 57% D + K (12 of 21), under the 65% chapter ceiling
(playtime-budget 7.4).

### 4.5 Encounters

**`enc_ch06_yard` — Beornoth's yard test**

| Item | Value |
|---|---|
| Opponent | Beornoth (`beornoth`, `saxon_thegn` moveset): blunted sword, linden shield; patient, counters, punishes heavy swings |
| Arena | practice yard 30 × 20 m; hay-butts (break line), water trough (kick Beornoth into it for a free touch, once), weapons rack |
| Rules | first to **3 touches**; a touch = any clean hit; no wounds, no death; the player must use the sword (the axe is "in the King's armoury") |
| Tutorial prompts | 1) parry (tap block on the flash), 2) riposte after a perfect parry, 3) shield bash to open his guard, 4) "Beornoth never swings first. Make him." (feint with a light attack, then heavy) |
| Difficulty | Story: Beornoth attacks slowly and telegraphs, parry window +50%; Normal: as above; Hard: he feints and needs 4 touches to beat |
| Outcomes | **Win** (3 touches first): `Crown +3`, flag `a2_yard_test_won`, Beornoth: "You fight like a Saxon who's been told about Saxons by a Dane." **Lose**: no Crown change; "You fight like a Dane: all teeth, no patience. We'll fix it." Either way **+1 skill point "Beornoth's lesson"** (Thegn tree only) |
| Faction / choice effects | if `a2_claimed_ulfr`, Beornoth's thegns jeer you ("Wolf! Wolf!") and Beornoth tells them to shut up; if `ch5_held_long`, two thegns who were on the ridge salute you before the bout |
| Failure | none (sparring); losing is a valid outcome |

No other fights in Ch 6. Two short **non-combat tensions** keep the walk alive: the child with the
wooden sword (you can kneel and let him "kill" you: `Folk +2`) and a man spitting at you (Beornoth
knocks his hat off).

### 4.6 Choices

**C6.1 Who are you? (key choice, `dlg_ch06_king`)**

| Option | Immediate effects | Lodging | Long-term consequences |
|---|---|---|---|
| **"I am Aldric, son of Ealdorman Eadwulf of Haldwick."** | `Name +1`, flag `a2_claimed_aldric`, `playerName = "Aldric"`. **If backed** (item `charter`, **or** Wynstan swears because `monks_freed` or `trust.wynstan` ≥ 2, **or** `ch4_cenwulf_tells_wessex`): `Crown +5`, flag `a2_identity_backed`. **If not backed:** `Crown −5`; Beornoth: "And I'm the Queen of the Franks." | backed: `minster`; not backed: `beornoth` | Ch 7: Osric must greet "Aldric" in front of the court (backed) or can treat it as a Danish trick (unbacked). Ch 9: backed claim `+5` Witan favour. Saxons call you Aldric. |
| **"I am Ulfr Sigtryggsson, son of Jarl Sigtrygg the Grey."** | `Name −1`, `Army +5`, `Crown −10`, flag `a2_claimed_ulfr`, `playerName = "Ulfr"`; "worth more alive than dead" | `hostages` | SQ9 starts at once; Ch 7: Osric: "The Danes' hostage? My nephew?"; Ch 8: Eadric's test is sharper ("Show me which side of the river you stand on"); Ch 9: `−5` Witan favour, Osric's rebuttal 3 lands harder. |
| **"I don't know any more, lord."** | `Crown +5`, flag `a2_honest_with_eadric`; `playerName` from the Name band (≥ +3 Aldric, otherwise Ulfr) | `beornoth` | Ch 6 refusal line becomes "Honest, again. It's becoming a bad habit." Ch 9: `+5` Witan favour (the King trusts your account); Ch 10: Eadric's last line before the verdict ("the first honest prisoner I had in a year"). |

How the three backers play (only the first that applies plays; the others get one line each later):

| Backer | Condition | What plays |
|---|---|---|
| The charter | item `charter` | Beornoth produces it from his satchel ("This was in his shirt, lord, wrapped in oilcloth like a relic"). Eadric reads it, looks at you, and gives it back: "A charter proves a grant, not a murder. Keep it. You'll want it if you ever accuse anyone of anything." |
| Wynstan | `monks_freed` or `trust.wynstan` ≥ 2 | the canon Scene 6 lines ("Lord King, I can swear to it...") |
| Cenwulf's rumour | `ch4_cenwulf_tells_wessex` | Eadric: "Then my pilgrim with the bad knee is either a prophet or your accomplice. Either way he has been right about something, which is more than my confessor manages." |

**C6.2 The baptism (key choice, `dlg_ch06_baptism`)**

| Option | Immediate effects | Items | Long-term consequences |
|---|---|---|---|
| **Accept, and mean it.** | `Church +20`, `Crown +10`, `Kin −15`, `Army −15`, `Name +1` (A2-4), flag `a2_baptized_true`. If you carry `thor_hammer`, you lay it on the steps: flag `a2_hammer_on_altar` (Wynstan returns it in beat 7: "God is not so small that He's jealous of a bit of iron.") | `pilgrim_badge` from Aethelhard | Trinkets: relics +50%, charms 50% (combat doc 3.6). Ch 8: Eydis's "dunked in a barrel" lines and the cross at your neck; she notes the missing hammer. Ch 9: the Pax pickpocket route; the bishop blesses your sword before the trial. Ch 12: Sigtrygg sees the cross (and the hammer, or its absence). Ch 16. |
| **Refuse.** | `Church −15`, `Crown −10`, `Kin +10`, `Army +10`, `Name −1`, flag `a2_baptism_refused` | — | Trinkets: charms +50%, relics 50%. The bishop baptises two Danish hostage boys instead (Tosti and Bersi; SQ9 reads it: Bersi's grudge). Ch 8: Eydis: "Still no cross on you. Good." Ch 9: no Pax route; the bishop refuses to bless you before the trial (Wynstan blesses you anyway if trust ≥ 2). |
| **Pretend.** | `Church +20`, `Crown +10`, flag `a2_baptized_false`; private thought on screen: "Forgive me, Odin. It's only water." | `pilgrim_badge` | Trinkets: both at 100%. Ch 8 lines as "accept". Ch 9: Pax route open (private thought at Mass: "Forgive me, Odin. It's only a church."). Act III: if exposed (`a3_baptism_exposed`), `Church −30`. |

**C6.2b Wynstan's question (only if `a2_baptized_false` and `trust.wynstan` ≥ 2)**

| Option | Effects | Long-term |
|---|---|---|
| "No." | `trust.wynstan −1`; he keeps your secret | Act III exposure cannot come from Wynstan |
| "Of course I did." | flag `a2_lied_to_wynstan` | Act III: if the lie is found out, `Church −30` and Wynstan may leave (story bible 6.5) |

**C6.3 The collar (only if `wynstan_thrall`)**: Eadric orders Wynstan's collar struck off in the
hall ("No man in my hall wears another man's iron but me").

| Option | Effects | Long-term |
|---|---|---|
| "He's free. He always was." | `trust.wynstan +1`, `Church +3` | Wynstan's tablet scene is warm |
| "He's mine by right of the sword." | `trust.wynstan −1`, `Army +2`, `Crown −3`, flag `a2_objected_to_release`; he is freed anyway | Ch 10: if you go to the King or Leofrun, Wynstan's "remembers" line is harsher; Act III: counts toward Wynstan leaving |
| (Say nothing.) | none | — |

**Small choices:** the child with the wooden sword (`Folk +2` if you play dead); Cuthwine's
greeting ("I owe you a rope." / say nothing); yard test outcome (C6.4, section 4.5).

### 4.7 Dialogue scenes

| Id | Participants | Lines (approx.) | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch06_walk` | Beornoth, Saebald, Cuthwine or Cenwulf (conditional), child, townsfolk barks | 25 | 1 small | walk-and-talk; new, key lines below |
| `dlg_ch06_king` | Eadric, Aethelhard, Beornoth, Wynstan, player | 55 | key C6.1; C6.3 (thrall path) | **Scene 6** from `dialogue-scripts.md`, first half, plus the additions below |
| `dlg_ch06_yard` | Beornoth, thegns (barks) | 14 + barks | — | new |
| `dlg_ch06_baptism` | Aethelhard, Eadric, Wynstan, player | 20 | key C6.2; C6.2b | **Scene 6** "The baptism" lines, moved to the river (A2-2), plus the renunciation below |
| `dlg_ch06_wynstan` | Wynstan | 16 | 1 small | new |
| `dlg_ch06_hereswith` | Abbess Hereswith | 12 | — | new |
| `dlg_ch06_rumours` | 5 townsfolk pairs | 5 × 6 | — | new; barks heard at eavesdrop spots |

**Additions to Scene 6 (`dlg_ch06_king`).** The canon scene starts with Eadric reading "a letter".
The letter is Beornoth's report, and Eadric reads more of it before "Who are you?":

> **EADRIC:** *(not looking up)* Beornoth tells me you fought like a devil and cursed like a
> Northumbrian. Which is it?
>
> **PLAYER:** Both, lord.
>
> **EADRIC:** *(looking up, interested)* "Lord." Not "Saxon swine". Not "Christ-worshipper". Danes
> don't usually manage manners.
>
> `{IF ch5_told_beornoth_aldric}` **EADRIC:** He writes that you lay in the river and told him you were
> Aldric of Haldwick. Beornoth's spelling is a penance, but his eyes are good. He underlined it twice.
>
> `{IF ch5_told_beornoth_ulfr}` **EADRIC:** He writes that you told him you were Ulfr, son of
> Sigtrygg. And then, he says, you prayed to Saint Cuthbert in a Northumbrian accent when Saebald
> pulled the spear out.
>
> `{IF ch5_told_beornoth_silent}` **EADRIC:** He writes that you would not give him a name. He found
> that restful.
>
> `{IF ch5_named_hrolf}` **EADRIC:** He also writes that Hrolf Bone-Breaker's own wing stepped back
> and left you standing in the river alone. Beornoth does not usually write about Danish manners.
> He found that one remarkable.
>
> `{IF argued_against_war}` **EADRIC:** A Frisian who sells me wool and Danish gossip tells me a young
> man stood at the stone in Jorvik this midsummer and told the Great Army to stay at home. With a
> Northumbrian accent. I have wondered all summer what a Northumbrian was doing at a Danish Thing.
>
> `{IF argued_for_war}` **EADRIC:** A Frisian who sells me wool and Danish gossip tells me a young man
> stood at the stone in Jorvik and told the Great Army exactly how to beat me. My burhs, my harvests,
> the lot. With a Northumbrian accent. I have wanted to meet him all summer.
>
> `{IF ch4_cenwulf_tells_wessex}` **EADRIC:** And since midsummer an old pilgrim with a bad knee has
> been telling my cook, my doorkeeper and my confessor that Eadwulf of Haldwick's son is alive and
> marching with the Danes. My confessor asked me to make him stop.
>
> **EADRIC:** *(he puts the letter down)* So. Who are you?

`▶ C6.1` (canon options and lines, with the backing rules above.)

After the choice, the canon offer, then a new close that sends the player out of the hall:

> **AETHELHARD:** There is one way to make a heathen into a free Saxon, my king. The water and the word.
>
> **EADRIC:** *(to the player)* The bishop wants your soul. I only want your sword. Being baptised
> would make it easier for me to trust you with it.
>
> `{IF monastery_burned}` **AETHELHARD:** *(coldly)* St Cuthred's burned this spring. The smoke was seen
> all down the coast. I would know, before I pour water on him, whether he carried the torch.
>
> `{IF monastery_burned}` **EADRIC:** You would know, and he would lie, and we would all be wiser.
> *(to the player)* Think on it until the feast of the Baptist's beheading. The bishop finds the
> date encouraging. I find it ominous.
>
> `{IF NOT monastery_burned}` **EADRIC:** Think on it until the feast of the Baptist's beheading. The
> bishop finds the date encouraging. I find it ominous.
>
> **EADRIC:** Beornoth. He's yours until then. Feed him, try him, and don't let him leave.
>
> **BEORNOTH:** Try him, lord?
>
> **EADRIC:** With a sword, Beornoth. I want to know which half of him fights.

**`dlg_ch06_walk`, key lines.**

> **BEORNOTH:** Mind the step. Mind the dog. Mind the dung. Cyneburh: the King's town. Smells better
> than Jorvik, I'm told. I wouldn't know. I've only smelled Jorvik from upwind.
>
> **BEORNOTH:** Your monk came over the ford at dawn after the fight, with a bit of altar-cloth on a
> stick, asking for you by name. Both names. He's at the minster now, being fed by the abbess and
> complaining about the ink.
>
> `{IF ch5_spared_scout}` **CUTHWINE:** *(falling in beside the cart-guards, grinning)* Lord Beornoth
> says I'm to walk you to the King and keep my mouth shut. I'll manage the walking. *(quietly)* I owe
> you a rope, Northumbrian.
>
> `{IF ch4_cenwulf_tells_wessex}` **CENWULF:** *(from the minster porch, on his stick, roaring)* Aldric!
> Aldric of Haldwick! I TOLD them! I told every one of the deaf, God-forsaken —
>
> **BEORNOTH:** *(not turning his head)* That's your lunatic, is it? He's been shouting that since
> Lammas. The King's cook has started answering him.
>
> `{IF NOT horse_sacrificed}` *(Stop 4, the stables.)* **BEORNOTH:** Black devil in the end stall bit
> two of my grooms. Came over the ford with your baggage. Yours?
>
> `{IF horse_sacrificed}` **BEORNOTH:** You'll need a horse if the King keeps you. That grey's no
> warhorse, but she won't bite you, which is more than I'd say for most of Wessex.

(`a2_horse_returned` is set at this stop.)

**`dlg_ch06_yard`, key lines.**

> **BEORNOTH:** *(tossing a blunted sword; it lands at your feet)* Pick it up. Not the axe. The sword.
> In Wessex a man's sword is his word, and I want to hear what yours says.
>
> **PLAYER:** It says I'd rather have the axe.
>
> **BEORNOTH:** Everyone in the river at Ashby said that. Most of them are still in the river.
> *(raising his shield)* I don't swing first. Never have. A Dane swings first and I'm still alive.
> Think about that.
>
> *(After the bout, win:)* **BEORNOTH:** You fight like a Saxon who's been told about Saxons by a Dane.
> It'll do. It'll more than do.
>
> *(After the bout, lose:)* **BEORNOTH:** All teeth, no patience. That's the Dane in you. The patience
> is in there somewhere. I saw it in the river. We'll dig it out.

**`dlg_ch06_baptism`: the renunciation at the river (new framing; the canon choice lines follow
unchanged).**

> *(The bishop stands waist-deep. The player wades in to the knee. The town watches from the bank.)*
>
> **AETHELHARD:** Do you renounce the devil, and all his works, and all his words? Do you renounce
> Thunor and Woden and all their company?
>
> `{IF ch1_prayed_christ}` *(Private thought on screen: "Pater noster, qui es in caelis. The old words
> came without asking, at Yule. They're here again.")*
>
> `{IF item thor_hammer}` *(The hammer is cold against your chest. The bishop's eyes go to it.)*

`▶ C6.2` (canon options and lines; then C6.2b in the scriptorium afterwards.)

**`dlg_ch06_wynstan`, key lines.**

> **WYNSTAN:** I've made you a tablet. Two, actually: one for my chronicle and one for you, because
> you can't read yet and I can't bear to watch you try to remember things.
>
> `{IF a2_hammer_on_altar}` **WYNSTAN:** *(holding out the hammer)* The bishop's boy was going to melt
> this for a candlestick. Your father gave it to you. Your other father. *(beat)* God is not so small
> that He's jealous of a bit of iron.
>
> `{IF trust.wynstan >= 2}` **WYNSTAN:** And this. *(a small wooden cross on a thong)* I carved it on
> the cart. It's very bad. Wear it or don't.
>
> **WYNSTAN:** Now. A court is a battlefield where everyone smiles. Listen to it. Write down what you
> hear, or tell me and I will. Start in the market. Markets know everything a week before kings do.

(The tablet unlocks; item `wooden_cross` if trust ≥ 2.)

**`dlg_ch06_hereswith`, key lines.**

> **HERESWITH:** Sit. No, there, where the light is. *(she presses your side; you flinch)* Two ribs,
> cracked, a week old, and you've been sleeping on them in a cart. Danes. You think pain is a kind of
> conversation.
>
> **HERESWITH:** Rest heals ribs. Monks heal wounds, for nothing if the Church thinks well of you, and
> for a price if it doesn't. And if you ever want to unlearn something you've taught your arms, come
> to me. It costs silver, and humility. Most men find the silver easier.
>
> **HERESWITH:** *(binding)* The Ealdorman of Haldwick sent us a silver chalice at Easter. He sends one
> every Easter. *(she ties the knot hard)* There. You'll live.

**`dlg_ch06_rumours`: the five rumours (player hears any 3).**

| Spot | Who | Rumour (core line) | Card | Notes |
|---|---|---|---|---|
| Market cross | two wool-wives | "Osric of Haldwick is coming before Michaelmas, with two ships and chests of silver, and the King's to feast him." | *Osric is coming* | always available |
| Well | a groom and a girl | "They say the King's nephew Wilfrith is to marry a northern girl. The ealdorman's ward. Pretty, and her people all dead." | *A northern ward to marry* | always |
| Smithy | the smith and a thegn | "That Dane at Ashby, they say his own side walked off and left him. Danes don't do that. Not unless they're paid to." | *The wall stepped back* | if `ch5_named_hrolf` or `ch5_held_long`, otherwise replaced by "Hrolf's wing ran at Ashby." |
| Minster gate | two pilgrims | "The old Northumbrian with the knee says Eadwulf's son lives. Says he knows who opened the gate." | *The pilgrim's tale* | if `ch4_cenwulf_tells_wessex`; otherwise "The abbess says the Danish prisoner asked for a priest in his sleep." |
| Gatehouse | two watchmen | "Ceolberht's got new boots. Red leather. On a gate-captain's pay. His dice must have turned honest." | *Ceolberht's new boots* | sets `a2_heard_gate_boots`; deniable seed for twist 4 |

The first Deduction is *Osric is coming* + *A northern ward to marry* → "Osric brings Leofrun to
marry into the King's house." If `knows_leofrun_alive`, the deduction card names her and the
private thought plays: "A northern girl. Her people all dead. Leofrun." Otherwise it reads "a ward".

### 4.8 Cutscenes

| Id | Length | Type | Shot-by-shot | Key line |
|---|---|---|---|---|
| `cs_ch06_cart` | 60 s | in-engine Timeline | 1. Wide, dusk: the cart of wounded crawling over the downs, Beornoth riding alongside on a horse too small for him (8 s). 2. POV from the straw: Cyneburh's palisade on its rise, the gold dragon lifting in the wind (8 s). 3. Medium: the South Gate; Ceolberht the gate-captain with a tally-stick counting heads (10 s). 4. Two-shot Ceolberht / Beornoth (15 s). 5. Insert: the scarred palm on the cart rail (5 s). 6. Low angle: the gate closing behind the cart; townsfolk staring (14 s). | **CEOLBERHT:** Danes in the cart? Put 'em in the pit. **BEORNOTH:** This one's the King's. Count him twice. |
| `cs_ch06_hall_entry` | 60 s | Timeline, then hands off to the dialogue camera | 1. Tracking behind the player through the hall door into smoke and light (10 s). 2. Wide: the hall falls quiet; thegns on benches (10 s). 3. Saebald kicks the back of the player's knee; he goes down (6 s). 4. Slow push on Eadric at the high table, reading, ink on his fingers (12 s). 5. Aethelhard beside him, crozier, watching (8 s). 6. Wynstan by a pillar, catching your eye, a tiny shake of the head (8 s). 7. Close-up Eadric, not looking up (6 s). | (into Scene 6) |
| `cs_ch06_baptism_accept` | 120 s | Timeline (starts as the player, already in the river, reaches the bishop; the procession and the wade are played in beat 5) | 3. Over-shoulder: Aethelhard's hand on the player's head; Latin (20 s). 4. Under the water, silence; **memory flash** (prototype `ch5` memory): a chapel of grey stone above the sea, candles, Father's hand on the back of the neck, Mother singing, Leofrun asleep on her shoulder (30 s). 5. He breaks the surface; sound rushes back; the bishop's "The prodigal returns" (15 s). 6. Close-up Wynstan on the bank, not hiding his face (12 s). 7. Eadric gives one nod (8 s). 8. A white linen robe is put on the player; a small lead cross (20 s). 10. The player alone on the steps, wringing out his hair; the hammer (if laid down) on the stone beside him (15 s). (v1 shots 1, 2 and 9 are now played in beat 5.) | **AETHELHARD:** The prodigal returns. |
| `cs_ch06_baptism_pretend` | 120 s | Timeline | Same staging as accept, but shot 4 (under water) is a flash of **Sigtrygg's Yule toast** and the hammer, and the private-thought text "Forgive me, Odin. It's only water." holds on screen. Shot 10 adds Wynstan watching too long (if trust ≥ 2). | "Forgive me, Odin. It's only water." |
| `cs_ch06_baptism_refuse` | 120 s | Timeline (starts after the player has turned and waded out himself, at the end of beat 5) | 2. A gasp on the bank (8 s). 3. Aethelhard, dripping, denounces "the hardness of the heathen heart" (25 s). 4. Eadric's dry line (12 s). 5. The bishop, not to be cheated of a Danish soul, has two Danish hostage boys brought down from the hostages' house (20 s). 6. Tosti, small and solemn, baptised; Bersi struggling, held under by the steward Heahmund (30 s). 7. Close-up Bersi coming up coughing, staring at the player (15 s). 8. The player alone on the steps (10 s). | **EADRIC:** Honest, again. It's becoming a bad habit. *(or, without `a2_honest_with_eadric`:)* Honest. I could grow used to it. |

Total K: 60 + 60 + 120 = 240 s = 4 min on every branch.

### 4.9 Side content unlocked and companion moments

| Content | Unlocks | Where it starts | Minutes (all / typical) | Note |
|---|---|---|---|---|
| SQ7 The Bishop's Relic | end of beat 6 | minster: the empty reliquary, a weeping sacristan | 13 / 7 | Ketil the Christian (`ketil_convert`) and his daughter Asa; uses tailing and the tablet |
| SQ9 The Danish Hostages | end of beat 3 (automatic if `a2_lodging = hostages`) | hostages' house | 11 / 6 | Tosti and Bersi; Heahmund; reads `a2_baptism_refused` |
| B1 Court conversations | evening of Ch 6 | King's hall, Beornoth's hall, minster | 10 / 6 | Eadric's evening audiences (one per chapter break) |
| B4 Reading lessons and Haldwick memories | beat 7 | scriptorium | 5 / 2 | 12 memories in Acts I–II; Act II holds memories #7–#12 (one is the minster drain, #9) |

**Companion moments.** Wynstan's tablet (beat 7) is the first; Beornoth's first respect (beat 4);
Cuthwine's "I owe you a rope" (beat 2); Kolfaxi in the stables (stroke his neck: a 5-second
moment with no prompt text).

### 4.10 Failure states and retries

| Moment | Can it fail? | What happens |
|---|---|---|
| The walk in chains | no | walking off the route: Saebald tugs the chain back |
| Interrogation | no | every answer is valid |
| Yard test | no | losing is an outcome |
| Baptism | no | every answer is valid |
| Free roam | no | trying a gate: the guard's parole bark; nothing else |

### 4.11 Accessibility

- Chained walk: hold-to-walk with auto-follow available; no input is required to progress.
- Yard test: hold-to-parry option; parry flash shown as both colour and an icon.
- Baptism under water: the memory flash avoids strobing; reduced-motion setting replaces the
  underwater camera drift with a slow fade.
- Rumours: every overheard line is subtitled with speaker names; eavesdrop spots show an ear icon
  (Story and Normal) so players do not need to hear the lines to find them.
- Language: every line carries a language tag ([Norse] / [English]) as text, not only colour.

### 4.12 Reactivity (from earlier choices)

1. **Who backs your claim** (A2-3): the charter, Wynstan (`monks_freed` / trust) or Cenwulf's rumour; or nobody, and you are mocked.
2. **Beornoth's report** reads `ch5_told_beornoth_*` and `ch5_named_hrolf`; the King's opening changes.
3. **The Thing** (`argued_for_war` / `argued_against_war`) is gossip the King has already heard.
4. **`a2_ashby_held`** (from `ch5_held_*`): **no faction change** here (Ch 5 already paid Ashby's Crown; v1 paid it twice, audit F01). It changes lines only: Beornoth's report, the King's "Wessex remembers Ashby", and thegns from the ridge salute you in the yard if long.
5. **Cuthwine** greets you if `ch5_spared_scout` and tells Beornoth so in the street (`Crown +5`, `a2_cuthwine_vouched`); **Cenwulf** shouts your name if `ch4_cenwulf_tells_wessex`.
6. **St Cuthred's**: the bishop's cold line if `monastery_burned`; the collar scene if `wynstan_thrall`.
7. **The hammer** at the font if `thor_hammer` is carried (it is not carried if `ch3_hammer_traded`); "the old words" if `ch1_prayed_christ`.
8. **Kolfaxi or the Saxon grey** by `horse_sacrificed`.
9. **Lodging** by the identity claim (A2-17).

---

## 5. Chapter 7: The Ealdorman's Welcome

### 5.1 Header

| Item | Value |
|---|---|
| Chapter | **7. The Ealdorman's Welcome** |
| When | 6–8 September 883, early autumn. Leofrun is 19 (she turns 20 on 20 September, during SQ10). |
| Location ids | `cyneburh` (`cyneburh_water_gate`, `cyneburh_market`, `cyneburh_kings_hall`, `cyneburh_buttery`, `cyneburh_minster` infirmary, `cyneburh_tanners_lane`, `cyneburh_guest_hall`); hub state `cyneburh_autumn` |
| Critical path | **25 min** (E 3, C 3, S 3, W 0, D 6, K 4, I 6) |
| Optional unlocked | **55 min**: SQ8 The Thegn's Wager (14), SQ10 Letters for Leofrun (20), SQ11 The Hermit Priest (16), B2 Tafl at the King's table (5) |
| Intensity | **3 (build)** |
| Checkpoints | CP7.1 hall doors before the arrival; CP7.2 the feast (after Leofrun); CP7.3 infirmary (investigation start); CP7.4 tannery yard (before the fight); CP7.5 market (herb-wives) |
| Companions | Wynstan (investigation, tablet); Beornoth (feast); Cuthwine (witness, if spared) |

### 5.2 Player goals and story purpose

**Player goals:** "Greet the Ealdorman of Haldwick." → "Meet his ward." → "Enjoy the feast." →
(poisoned) → "Find out who poisoned your cup." → "Follow the cupbearer." → "Find who sold the
poison."

**Story purpose.**
- Put the hero face to face with his father's murderer in the one place he cannot draw a blade:
  a king's hall, with the whole court watching. "Smile, nephew. Everyone's watching."
- **Twist 2:** Leofrun is alive, nineteen, gentle, and loves the man who destroyed her family.
- Show Osric's method: smiles in public, poison in private, a steward to take the blame.
- Teach the investigation system properly; make its result (`a2_poison_trail`) matter in Ch 9.
- Seed twist 4: the player sees Cynewald the steward deep in talk with Ceolberht the gate-captain.

**What the player learns.**
- Osric's public face; Leofrun's betrothal to Wilfrith the Aetheling; Osric's household
  (Cynewald the steward, Bassa the cupbearer, Waldric the Frank, 40 spearmen, two ships).
- Leofrun remembers only a white dog (if the hero names Hwita).
- Someone in Osric's household bought wolfsbane; the trail reaches the steward and stops.

### 5.3 Level layout

| # | Area | Size | Landmarks | Routes | Content |
|---|---|---|---|---|---|
| 1 | Market Street to the King's hall (the procession route) | 200 × 8 m, lined with crowds | Osric's banner (gold boar on blue, green border) | — | `cs_ch07_arrival` |
| 2 | King's hall, feast state | 40 × 12 m; two long tables, the high table | Leofrun's seat beside Wilfrith; the buttery hatch | free inside the hall | beats 2–5 |
| 3 | Minster infirmary | 16 × 8 m | Hereswith's herb shelf | — | wake-up (end of beat 5), investigation start |
| 4 | Buttery and kitchen | 16 × 10 m + cellar stair | the high jug, Bassa's bench, the lock | — | search and witnesses (beat 6) |
| 5 | Night streets: guest-hall → back lanes → Tanners' lane | route 320 m | 4 look-back points (LB1 guest-hall gate, LB2 the smithy corner, LB3 the shrine at the lane mouth, LB4 the tannery gate) | main tail route; alternate roof route over the tannery sheds (blocks LB4's view) | tail (beat 7) |
| 6 | Tannery yard | 30 × 20 m | three lime pits, hanging hides, barrels | gate from the lane; back door to the river | fight (beat 8) |
| 7 | Market square, morning | 90 × 60 m | three herb sellers: Mother Hunig's stall (square), Breguswith (minster garth gate), Tette's hut (Tanners' lane) | — | deduction (beat 9) |
| 8 | Guest-hall yard | 40 × 25 m | Osric's chests being aired; Waldric training | — | Cynewald confrontation (beat 9) |

```
   Ch 7 night tail (beat 7)                        N (river)
   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
      [TANNERY YARD]<--LB4--(lane)--LB3 [shrine]
           ^  ^ roof route over sheds        ^
           |                                  |  Tanners' lane
           +--------------------------------- +
                                              ^
   [GUEST-HALL]--LB1-->  back lane  --LB2 [smithy corner]
     (start: Bassa slips out the yard gate)
```

### 5.4 Beat sheet

| # | Beat | Type | What happens | Min | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | Osric's arrival (`cs_ch07_arrival`) | K 2 | Ships at the water-gate; the procession of silver and spearmen up Market Street; the herald; Osric sees you; the blank face; the joy; the embrace; "Smile, nephew. Everyone's watching." | 2 | `CutscenePlayer` | 120 s Timeline |
| 2 | The embrace (`dlg_ch07_embrace`) | D 2 | **Key choice: play along, push him away, or "I saw the ring."** Court reactions; Osric's recovery; callback to his penny | 2 | `DialogueRunner` (dialogue camera locked on the embrace) | ~200 words + key choice 30 s |
| 3 | Leofrun (`dlg_ch07_leofrun`, then `cs_ch07_lookback`) | D 2, K 1 | Scene 7 "Leofrun": "...A white dog." The parting choice ("wolf-queen" if `pro_promised_leofrun`); she looks back once; memory flash of Hwita | 3 | `DialogueRunner`, `CutscenePlayer` | ~230 words + 1 choice = 2 min; look-back 60 s |
| 4 | The feast (free roam) | E 2, D 1 | Talk to Wilfrith, Beornoth and Wynstan (any order; ~20 s of speech each); Wynstan points out Cynewald with Ceolberht by the door (tablet card *Steward and gate-captain*) | 3 | `PlayerController`, `DialogueRunner`, `InvestigationBoard` | hall 40 × 12 m, 3 talks × (40 s walking + 20 s speech) |
| 5 | The cup (`cs_ch07_cup`) | K 1 | Bassa refills your cup at the high table (he pours with his left sleeve over the cup); you drink; the hall's sound dulls; Osric raises his cup across the room; you stagger 6 m (playable, slowed) and fall; black; you wake in the infirmary | 1 | `CutscenePlayer` with a 15 s playable stagger (status `Poisoned`) | 60 s |
| 6 | Who poisoned the cup? (investigation, day) | I 4 | Hereswith names the poison (wolfsbane). The tablet opens. Question 4 of 6 witnesses (40 s each) and search the buttery (40 s): 3 objects. Two deductions available | 4 | `InvestigationBoard`, `DialogueRunner` (Ask / Press), examine mode | 4 witnesses × 40 s = 160 s; buttery 40 s; 2 deductions × 20 s = 40 s; total 240 s. Walking infirmary → buttery is 110 m (~30 s), counted in beat 9's E |
| 7 | The night tail (`tail_ch07_bassa`) | S 3 | Bassa slips out of the guest-hall at midnight. Follow him through the back lanes to Tanners' lane | 3 | `TailController`, `StealthDirector` | tail 2.5 min × 1.2 = 3 |
| 8 | Cynewald's knives (`enc_ch07_tannery`) | C 3 | Four hired knives are waiting to silence Bassa. Fight them; keep Bassa alive; he confesses (if alive) | 3 | `CombatDirector` (escort sub-goal), environmental kills (lime pits) | skirmish 4 enemies, 2.4 min × 1.25 = 3 |
| 9 | The herb-wives and the steward | E 1, I 2, D 1 | Morning: walk to the market (E 1: the walk, with the infirmary-to-buttery leg of beat 6; menus are not counted, budget 1.6); **Accusation: which herb-wife sold the wolfsbane?** (3 suspects, deduce from 3 clues); Tette's testimony; confront Cynewald in the guest-hall yard (Osric intervenes); the trail stops at the steward | 4 | `InvestigationBoard`, `DialogueRunner` | walking 60 s; 3 suspects × 20 s + accusation 30 s + Tette 30 s = 2 min I; Cynewald scene ~130 words = 1 min D; C7.5 (the reeve's men, ~40 words + 10 s choice ≈ 25 s) is taken from the walking minute: the reeve's men meet you in Tanners' lane, so the walk back to the guest-hall yard is 25 s shorter |
| | **Chapter total** | E 3, C 3, S 3, D 6, K 4, I 6 | | **25** | | |

**Variant: `a2_osric_warned`** ("the poisoning comes sooner and is harder to survive"). Bassa
serves the poisoned cup during beat 4, before the player finishes the free roam: beat 4 shrinks to
**1 min** (one talk; E 1, D 0). The cup scene becomes **"Reach Wynstan"**: 2 min playable (K 1
cutscene + a 1 min staggering walk the length of the hall through the crowd, vision closing, while
Osric watches and nobody helps; reaching Wynstan within 75 s on Hard, or at all on Normal and
Story, ends it; E 1, D 1 of barks and Osric's whisper as you pass him). Net chapter length stays
25 min (beat 4 −2, beat 5 +2); type mix shifts by E −1, D −1, K 0, E +1, D +1, so it is unchanged.

### 5.5 The investigation in detail (beat 6 and beat 9)

**Starting cards** (given automatically): *Wolfsbane* (Hereswith: "monkshood, fresh-dried, enough to
kill a horse; you are a very large horse"), *Bassa poured my last cup* (Memory, from `cs_ch07_cup`),
and, if found in beat 4, *Steward and gate-captain*.

**Witnesses (question any 4; each ~40 s):**

| Witness | Id | Language | What they say if Asked | What a Press with the right card opens | Card |
|---|---|---|---|---|---|
| Saethryth the buttery-wife | `saethryth_alewife` | English | "Cups for the high table come from the high jug, not the round. Bassa took the high jug himself." | Press with *Wolfsbane*: "He wouldn't let me pour. Said the Ealdorman's own man should serve the Ealdorman's own kin." | *The high jug* |
| Ecgi the spit-boy | `ecgi_spitboy` | English | "I didn't see nothing." | Press with *Bassa poured my last cup* (or give him a honey cake from the kitchen, `pro_confessed_cake` adds a private grin): "He shook his sleeve over your cup. Like salt. I thought it was salt." | *The sleeve* |
| Alfdis, a Danish kitchen thrall | `alfdis_thrall` | **Norse only** (nobody else in Cyneburh can question her) | (N) "Before the feast a man came into the buttery. Grey tunic. Keys on his belt, many keys. He unlocked the cellar door and let the cupbearer in, and locked it after." | Press with *Steward and gate-captain*: (N) "That one. The one with the oily voice. He laughed at the gate-man's jokes and didn't think they were funny." | *A man with keys* |
| Cuthwine (if `ch5_spared_scout`) or Saebald | `saxon_warrior` named | English | "I had the door. Bassa went out before the second course. Toward the guest-hall, quick, with his hand in his sleeve." | Press with *The sleeve*: "He was holding it like it was full of bees." | *Bassa left early* |
| Wilfrith the Aetheling | `wilfrith_aetheling` | English | "Your cup came separately. Not from the round. I noticed because I wanted more and didn't get it." | Press with *The high jug*: "My uncle-to-be's cupbearer. Osric's. Oh. Oh, God." (Wilfrith goes pale; he will not repeat it publicly) | *A separate cup* |
| Bishop's chaplain | `saxon_monk` named Brother Oswig | English | "The Ealdorman left the hall during the third course. Briefly. To pray, he said." | none (a red herring: Osric really did go to the chapel, to be seen) | *Osric left to pray* |

**Buttery search (40 s, 3 objects):**

| Object | What to find in examine mode | Card |
|---|---|---|
| The high jug | inside the rim: nothing; the jug is clean (the poison was in the sleeve, not the jug) | *The jug is clean* |
| Bassa's bench | under the bench, a twist of blue-dyed cloth with purple flower-dust in the fold | item `wolfsbane_twist`, card *Twist of wolfsbane* |
| Cellar door lock | the lock is unscratched; a smear of fresh wax by the keyhole | *Opened with a key* |

**Deductions available in beat 6 (20 s each):**

| Link | Result card | Wynstan's line |
|---|---|---|
| *The sleeve* + *Twist of wolfsbane* (or *Bassa poured my last cup* + *Twist of wolfsbane*) | **D1: Bassa poisoned the cup from his sleeve** | "Not the jug. The sleeve. He didn't need the jug at all. Clever, and nasty." |
| *Opened with a key* + *A man with keys* | **D2: Someone with keys let Bassa into the cellar before the feast** (the **keys link**) | "Stewards have keys. Cellarers have keys. Bishops have keys, but ours was praying." |

D1 is required to end beat 6 (it points the player at Bassa, so the tail can start). D2 is
optional but is one of the three links (below).

**Beat 9 Accusation: which herb-wife sold the wolfsbane?** Wynstan: "Monkshood doesn't grow on trees.
Well, it does not grow on trees. Someone grew it, dried it and sold it." Three sellers; the clues
are on the twist and in the testimony:

| Clue | Where it comes from |
|---|---|
| The flower-dust is **fresh-dried**, picked this month | Hereswith (starting card) |
| The cloth is dyed with **woad** | examine the twist: blue fibres |
| Bassa (if alive): "She gave it to me in a twist and told me not to lick my fingers" (a woman sold it **by night**) | Bassa's confession (beat 8) |

| Suspect | Id | Where | Tell |
|---|---|---|---|
| Mother Hunig | `mother_hunig` | market stall | sells dried herbs, but all last year's; her cloth is undyed linen |
| Breguswith | `breguswith_herbwife` | minster garth gate | grows monkshood for the infirmary; but she sells only to Hereswith and her twists are red (madder) |
| Tette | `tette_herbwife` | Tanners' lane hut, by the dye-vats | fresh monkshood drying under her eaves; woad-blue cloth; trades at night |

Accusing **Tette** (with any two of the clues) is correct: flag `a2_tette_found`, and she confesses:

> **TETTE:** *(not looking at you)* I sell what grows. I don't ask what it's for. *(beat)* A man came
> after dark, the day the ships came in. Grey tunic. A ring of keys like a gaoler. Paid in new
> pennies: Haldwick pennies, with the boar. Nobody here pays in Haldwick pennies.
>
> **TETTE:** He said it was for wolves. *(she looks up at you for the first time)* I suppose it was.

Accusing the wrong woman: she throws you out (`Folk −3`), and that link is lost. The player may
still question Tette afterwards, but she will not talk ("You've called one honest woman a
poisoner today. Go away.").

**The 2-of-3 rule.** `a2_poison_trail = "steward"` if the player holds at least two of:
1. **Bassa's confession** (Bassa alive at the end of beat 8; flag `a2_bassa_alive`),
2. **Tette's identification** (`a2_tette_found`),
3. **The keys link** (deduction D2).

Otherwise `a2_poison_trail = "cold"`. The tablet shows the three links as empty slots from the
start of beat 9, so the player knows what is missing.

### 5.6 Encounters

**`enc_ch07_tannery` — Cynewald's knives**

| Item | Value |
|---|---|
| Enemies | 4 × `hired_knife` (Saxon cutthroats: seax + club, padded tunics; fast, weak to kicks); on Hard 5, one with a sling |
| Arena | tannery yard 30 × 20 m: three lime pits (kick an enemy in = instant down, and he screams; Folk does not mind), hanging hides on frames (break line of sight; can be cut down onto an enemy), stacked barrels (climbable), one torch (knock it over to darken half the yard) |
| Escort sub-goal | Bassa (`bassa_cupbearer`, 60 HP) cowers by the hides. Every ~12 s, a knife not engaged with the player goes for him. If Bassa dies, the fight continues and the confession link is lost (fail-forward) |
| Max attackers | Story 1, Normal 2, Hard 3 |
| Duration | ~2.4 min first try; ×1.25 |
| Difficulty scaling | Story: 3 knives, Bassa cannot die until the last knife; Normal: 4; Hard: 5 + sling, Bassa 40 HP |
| Faction effects | Folk Trusted+: the old tanner throws a lime bucket from his door (stuns one knife for 4 s). Crown Trusted+ and `ch5_spared_scout`: Cuthwine arrives with two of the watch at the end (saves Bassa if he is under 25% HP). Kit choice: mail makes the tail harder (noise) but this fight easier; wool the reverse (combat doc 1.7, 1.12) |
| Surrender | when two knives fall, the rest may surrender (morale, combat doc 1.8): spare (`Folk +2`) or kill (`Army +1`). A spared knife adds one line: "Paid us in boar-pennies. Didn't say whose." |

**Bassa's confession (`dlg_ch07_bassa`, if alive):**

> **BASSA:** *(on his knees in the lime-dust, shaking)* They were going to kill me. They said meet me
> here for the rest of the silver and they were going to — *(he stares at the bodies)* — they were
> going to kill me.
>
> **PLAYER:** Who sent you to my cup?
>
> **BASSA:** Cynewald. The steward. He gave me the twist and the silver. He said the Ealdorman — no.
> No. He said *he* wanted it done. He never said the Ealdorman. He never says the Ealdorman. *(beat)*
> Please. I have a mother in Haldwick.
>
> `▶` "Then go home to her. Tonight." → `Folk +3`, flag `a2_bassa_fled`; Bassa runs north before
> dawn. His confession still counts as a link for the poison trail (you heard it, and Wynstan wrote
> it down), but in Ch 9 he cannot be bribed for the ring; the bribe route uses Osric's groom Tidwine.
> `▶` "You'll say it again, before the King, when I ask." → Bassa stays in Cyneburh, terrified (the
> Ch 9 bribe route can use him, for free)

### 5.7 Choices

**C7.1 The embrace (key choice, `dlg_ch07_embrace`)**

| Option | Requires | Immediate effects | Long-term consequences |
|---|---|---|---|
| **Embrace him back. Play along.** | — | `Crown +5`, flag `a2_played_along`; Osric relaxes and underestimates you | Ch 9: the guest-hall has 4 guards, not 6; Osric accepts the drinking challenge lightly ("Gladly, nephew"); his rebuttals at the Witan are slower (one rebuttal gets a weaker counter from him: `+5` favour). Ch 16: "You smiled so well, nephew." |
| **Push him away: "Don't touch me."** | — | `Crown −10`, flag `a2_pushed_osric`; the court gasps | Ch 9: 6 guards in the guest-hall; Osric refuses the drinking challenge unless Crown ≥ Trusted shames him into it. Ch 10: Osric's last line is contempt. |
| **Whisper: "I saw the ring."** | `knows_osric_traitor` or `ch4_saw_ring_only` (A2-5) | flag `a2_osric_warned`; the poisoning comes sooner and harder (5.4 variant) | Ch 9: 6 guards; the scriptorium thieves come a night earlier; Osric's rebuttal 2 is prepared (needs the strongest answer). Ch 16. |

Osric's penny (plays inside the embrace, before the choice):

> `{IF pro_took_osric_penny}` *(Osric's hand closes yours around something cold: a new silver penny,
> bright as a fish-scale.)* **OSRIC:** *(whisper)* You always liked them new.
>
> `{IF pro_refused_osric_penny}` **OSRIC:** *(whisper)* You wouldn't take my penny, the last time. I
> remember. I remember everything about that night, nephew. Do you?

**C7.2 Leofrun's parting (`dlg_ch07_leofrun`, after the canon scene)**

| Option | Requires | Effects | Long-term |
|---|---|---|---|
| **"Goodnight, wolf-queen."** | `pro_promised_leofrun` | `bond.leofrun +1` (in addition to the scene's canon +1), flag `a2_leofrun_promise_kept` | SQ10 first meeting opens with "Who taught you to call me that?"; Ch 10 Leofrun route line; Ch 16 |
| "We'll talk, sister." | — | none (canon +1 only) | — |
| (Say nothing.) | — | none | — |

The canon scene sets `a2_met_leofrun` and `bond.leofrun +1` and starts SQ10 Letters for Leofrun.

**C7.3 The herb-wife accusation** (section 5.5): correct → `a2_tette_found`; wrong → `Folk −3`.

**C7.5 Tette and the reeve** (only if `a2_tette_found`; ordinary choice, 10 s, inside beat 9's Tette
minute). As Tette finishes her confession, the town reeve's two men come down Tanners' lane: "Poison
sold in the King's burh. She hangs at Michaelmas." Tette looks at you, not at them.

| Option | Effects | Long-term |
|---|---|---|
| Stand in the doorway: "She sold herbs. The man who bought them is the one you want." | `Crown −15` (you defied the King's reeve in front of the lane), `Folk +5`, `a2_tette_shielded` | Ch 9: the poison card's last word gains "and the woman who sold it is still alive to say so" (no favour change); Ch 10 Wynstan route: Tette hides two monks in her dye-vats (one bark). Story bible C14 |
| Step aside. | `Crown +3`, `Folk −5`, `a2_tette_given_up` | Ch 9: the last word is unchanged; Ch 10: Tette's hut is dark and the vats are cold (set dressing) |
| (Say nothing.) | as "step aside" | — |

**C7.4 Cynewald (`dlg_ch07_cynewald`, end of beat 9)**

| Option | Effects | Long-term |
|---|---|---|
| **Accuse him before the King now.** | `a2_poison_trail = steward`: `Crown +3` (the King takes note); `cold`: `Crown −5` (slander of a guest's household). Flag `a2_poison_accused_early` | Ch 9: Cynewald is watched by the King's men (he cannot run the scriptorium thieves himself; they are hired knives only). The Witan cannot be surprised by the poison card (no surprise bonus). |
| **Keep it for the Witan.** | none now | Ch 9: if the trail is `steward`, playing the poison card at the Witan is a surprise: `+10` favour instead of `+5`, and Cynewald is seized on the spot (`a2_cynewald_hanged`). |

**Small choices:** what you say to Wilfrith ("Do you love her?" / "Be good to her." / "Who chose
you?"), Beornoth's view of Osric's ships, Bassa's fate (above).

### 5.8 Dialogue scenes

| Id | Participants | Lines | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch07_embrace` | Osric, player, court barks | 20 | key C7.1 | **Scene 7** "The Loving Uncle", with A2-1 ("Sixteen years") and the penny |
| `dlg_ch07_leofrun` | Osric, Leofrun, player | 16 | C7.2 | **Scene 7** "Leofrun", plus the parting choice and `knows_leofrun_alive` variant |
| `dlg_ch07_wilfrith` | Wilfrith | 10 | 1 | new |
| `dlg_ch07_beornoth_feast` | Beornoth | 8 | — | new |
| `dlg_ch07_wynstan_feast` | Wynstan | 8 | — | new; gives *Steward and gate-captain* |
| `dlg_ch07_infirmary` | Hereswith, Wynstan | 12 | — | new; opens the tablet |
| `dlg_ch07_witnesses` | 6 witnesses | 6 × 6 | Ask / Press | new (5.5) |
| `dlg_ch07_bassa` | Bassa | 10 | 1 | new (5.6) |
| `dlg_ch07_herbwives` | Mother Hunig, Breguswith, Tette | 3 × 4 + 6 | accusation | new (5.5) |
| `dlg_ch07_cynewald` | Cynewald, Osric, player | 16 | C7.4 | new, key lines below |

**What is added to Scene 7.**

> `{IF knows_leofrun_alive}` *(Before Osric speaks her name, the player already knows. Private thought:
> "Cenwulf said she might live. She lives. She's standing next to him.")*
>
> `{IF NOT knows_leofrun_alive}` *(Osric: "Leofrun, my dear. Your brother." The camera holds on the
> player: the twist lands as a shock. Private thought: "Leofrun. Leofrun burned. Everybody burned.")*
>
> **OSRIC:** God be praised. Sixteen years I've prayed for this. *(A2-1)*

**`dlg_ch07_wilfrith`, key lines.**

> **WILFRITH:** You're her brother. The Danish one. I'm sorry, that came out — I'm Wilfrith. I'm to
> marry her. At Easter, my uncle says. Or Whitsun. My uncle hasn't decided, and Lord Osric decides
> things for him quite often.
>
> `▶` "Do you love her?"
> **WILFRITH:** I've met her four times. She's kind to my horse. *(beat)* That's more than most
> people manage, at court.

**`dlg_ch07_wynstan_feast`, key lines (gives the twist-4 seed).**

> **WYNSTAN:** Don't look now. By the door. The man in grey with the keys is Osric's steward,
> Cynewald. The man laughing too loudly is Ceolberht, who keeps the King's gates.
>
> `{IF a2_heard_gate_boots}` **WYNSTAN:** In new red boots. You did say the market was right about
> everything.
>
> **WYNSTAN:** A steward and a gate-captain, best friends since Tuesday. I'll write it down. I write
> everything down. It's a sickness.

**`dlg_ch07_cynewald`, full key exchange (guest-hall yard).**

> *(Osric's chests stand open in the sun to air. Waldric the Frank trains in a corner with a sword as
> long as a man. Cynewald counts linen. He looks up and smiles.)*
>
> **CYNEWALD:** My lord Aldric. *(or "Master Ulfr")* On your feet so soon. The abbess must be a saint.
>
> `{IF a2_poison_trail = steward}` **PLAYER:** Your cupbearer says you gave him a twist of wolfsbane
> and a purse. The herb-wife says a man with your keys bought it with Haldwick pennies. *(or whichever
> two links the player holds)*
>
> **CYNEWALD:** *(still smiling, but the smile is now doing work)* A frightened boy and a hedge-witch.
> My lord, I keep the Ealdorman's keys. Half of Wessex has seen my keys.
>
> `{IF a2_poison_trail = cold}` **PLAYER:** Someone in this household put wolfsbane in my cup.
>
> **CYNEWALD:** Someone in this household? Or someone who wanted it to look like this household? The
> Danes have long arms, my lord. Hrolf Bone-Breaker, I hear, is not your friend.
>
> *(Osric comes down the outside stair, robe and ring, arms already open.)*
>
> **OSRIC:** Nephew! Up and walking. I prayed all night. *(to the yard, loudly)* Is it true? Someone in
> my house? *(he takes Cynewald by the collar, gently, the way a man takes a dog)* Cynewald, if you
> have done this, you will hang, and I will pull the rope.
>
> **CYNEWALD:** *(not afraid at all)* My lord.
>
> **OSRIC:** *(turning to the player, low, warm, for him alone)* You see how it is. A steward is a
> steward. He sees a Dane at his master's table and he thinks he is being loyal. *(beat)* Let the
> King judge it, at the Christmas court, when the Witan sits. I'll stand beside you when you accuse
> him. Isn't that what family does?

`▶ C7.4`

> *(Either way, the chapter closes on Osric's back going up the stair. Private thought:)* "The
> cupbearer. The herb-wife. The steward. And at the top of the stair, a man with clean hands, who
> prayed all night."

### 5.9 Cutscenes

| Id | Length | Type | Shot-by-shot | Key line |
|---|---|---|---|---|
| `cs_ch07_arrival` | 120 s | Timeline, hands off to the dialogue camera for the whisper | 1. Wide from the river: two ships with blue sails and a gold boar nosing into the jetties (10 s). 2. Tracking along Market Street: chests of silver carried two men to a chest, forty spearmen with boar shields, the crowd craning (15 s). 3. Insert: Waldric the Frank, a head taller than the spearmen, looking at nothing (6 s). 4. The hall: the herald at the door (8 s). 5. Osric enters, robe and ring, Leofrun on his arm in a light veil (12 s). 6. Osric bows to Eadric (8 s). 7. He turns; he sees the player; **his face goes completely blank** for two full seconds, close-up (10 s). 8. The face lights up like sunrise (6 s). 9. Arms wide, voice breaking; the court murmurs (15 s). 10. The embrace, a crushing two-shot, court behind (10 s). 11. Extreme close-up: the boar ring on the hand on the player's back (`ring` detail); a one-frame memory flash of the postern bar lifting (5 s). 12. Profile close-up as Osric whispers (15 s). | **HERALD:** Osric, Ealdorman of Haldwick, friend of the King! / **OSRIC:** No. No, it can't be. Aldric? My brother's boy? ... *(whisper)* Smile, nephew. Everyone's watching. |
| `cs_ch07_lookback` | 60 s | Timeline | 1. Osric leads Leofrun away down the hall (10 s). 2. She looks back once, over her shoulder (8 s). 3. Memory flash: the Haldwick hall, a little girl and a white dog under the bishop's table, the dog stealing a fish (20 s). 4. Back to the present: she is gone through the curtain; Wilfrith bows to her (10 s). 5. The player's hand closes on the edge of the table (12 s). | none (music) |
| `cs_ch07_cup` | 60 s | Timeline with a 15 s playable stagger | 1. Bassa leans in to pour; his left sleeve passes over the cup (insert, 5 s; readable on a second watch) (8 s). 2. The player drinks; Beornoth is telling a story (8 s). 3. Sound drops out; vignette (6 s). 4. Across the hall Osric raises his cup to the player, smiling (6 s). 5. **Playable:** stagger 6 m toward the door; the hall tilts (15 s). 6. Falling; black (5 s). 7. Fade up: the infirmary, Hereswith's face (12 s). | **HERESWITH:** Wolfsbane. You're too big to die of it and too stupid to have smelled it. |

Total K on the default path: 120 + 60 + 60 = 240 s = 4 min.

### 5.10 Side content unlocked and companion moments

| Content | Unlocks | Where | Minutes (all / typical) | Note |
|---|---|---|---|---|
| SQ10 Letters for Leofrun | end of beat 3 | a letter left at your lodging by her maid | 20 / 17 | four secret meetings; memory dialogue puzzles fed by `memories`; reads `a2_leofrun_promise_kept`; her 20th birthday (20 Sep) is meeting 2 |
| SQ8 The Thegn's Wager | end of chapter (Beornoth: "If you're going to die in my care I want to know what you're worth first.") | Beornoth's hall | 14 / 10 | horse race, Horn and Hold, wrestling; reads `a2_yard_test_won`; `sq_wager_won` before Ch 8 makes Beornoth cover you there |
| SQ11 The Hermit Priest | end of chapter (see note) | minster: Wynstan, or Cenwulf, or Leofrun's letter | 16 / 10 | **how everyone hears of Ealhstan:** if you hold the charter, Wynstan reads the scribe's mark ("written by Ealhstan, priest"); otherwise Cenwulf (if at court) remembers "the priest-scribe who ran south"; otherwise Leofrun's first letter mentions "Father Ealhstan, who taught me letters and left when I was small" |
| B2 Tafl at the King's table | after beat 9 (the King asks to see you) | King's bower | 5 / 2 | Eadric learned tafl from a Danish hostage; two games across Ch 7–8 |

Cenwulf arrives at court after Ch 7 if he is freed or bought and was not already there (A2-16):
`dlg_hub_cenwulf_arrives` plays at your lodging ("They're saying in every alehouse from here to
the Thames that Osric hugged his dead nephew in the King's hall. I thought I'd better come and see
which of you was lying.").

**Companion moments:** Wynstan at your sickbed (he has not slept; he pretends he has); Beornoth
sitting outside the infirmary door with his sword across his knees all night (only seen if you
wake the second time, a 10 s optional moment); Leofrun's look back.

### 5.11 Failure states and retries

| Moment | Failure | Result |
|---|---|---|
| The cup, `a2_osric_warned` on Hard | not reaching Wynstan within 75 s | death screen, retry from CP7.2 (the feast) |
| Investigation | none: missing clues only weakens the trail | |
| Tail | Bassa spots you (Suspicion full) and escapes the 20 s chase | retry from the last look-back point (CP within the tail) |
| Tannery fight | player dies | retry from CP7.4 |
| Tannery fight | Bassa dies | no retry; the confession link is lost (fail-forward). Players can reload a checkpoint if they want to try again; nothing forces it |
| Accusation | wrong herb-wife | no retry; `Folk −3`, link lost |

### 5.12 Accessibility

- Tail assists (3.2): Story ghost trail; a "follow distance" ring on the ground; look-back coughs.
- The poison vignette respects the reduced-motion setting (no tilt, only darkening and a heartbeat).
- Investigation: every card is readable text; Wynstan can read any card aloud; Press options are
  listed as text choices, not only drag-and-drop; colour-blind safe icons for card types.
- Norse-only witness (Alfdis): her lines are subtitled; the hero's translations appear under them.

### 5.13 Reactivity

1. **The ring option** exists only if you saw it in Ch 4 (`knows_osric_traitor` or `ch4_saw_ring_only`).
2. **Osric's penny** (`pro_took_osric_penny` / `pro_refused_osric_penny`).
3. **Leofrun**: confirmation or shock by `knows_leofrun_alive`; "wolf-queen" by `pro_promised_leofrun`.
4. **The identity claim**: Osric calls you "Aldric" in public if `a2_identity_backed`; "my poor nephew, whom the Danes call Ulfr" if `a2_claimed_ulfr`; Cynewald's form of address follows it.
5. **Cuthwine** is a witness and may rescue Bassa if `ch5_spared_scout`.
6. **The gate-boots rumour** (`a2_heard_gate_boots`) adds Wynstan's line about Ceolberht.
7. **Faction tiers**: Folk (the tanner), Crown (the watch), and your armour choice in the fight.

---

## 6. Chapter 8: The King's Errand

### 6.1 Header

| Item | Value |
|---|---|
| Chapter | **8. The King's Errand** |
| When | 14–15 October 883, autumn rain. Two days' ride west of Cyneburh, through Selwood, to the Somerset Levels. |
| Location ids | `cyneburh` (`cyneburh_kings_hall`, `cyneburh_stables`); `brueford` (`somerset_road`, `brueford_causeway`, `brueford_farmstead`, `brueford_lane`, `brueford_landing`) |
| Critical path | **24 min** (E 5, C 6, S 0, W 3, D 6, K 4, I 0) |
| Optional unlocked | **21 min**: SQ12 The Border Court (13), B3 Defend the Somerset farms (8) |
| Intensity | **4 (build)**. The biggest choice of Act II. |
| Checkpoints | CP8.1 stables; CP8.2 causeway head; CP8.3 farmstead; CP8.4 the lane; CP8.5 the landing (before the choice) |
| Companions | Beornoth and 9 of his thegns and fyrdmen (Saebald among them); Cuthwine if `ch5_spared_scout` |

### 6.2 Player goals and story purpose

**Player goals:** "Hear the King's errand." → "Ride to Brueford with Beornoth." → "Clear the raiders
from the road." → "Break the raiders' wall in the lane." → "Face the war-band's leader." → (choice)
→ "Return to Cyneburh."

**Story purpose.**
- The King tests whose side the hero is on by sending him against Danes. The Danes are his sister.
- The biggest swing in Act II: Eydis captured, freed or bargained with (Crown vs Kin).
- Show Hrolf's reach: his "ravens" in Eydis's band, sent to watch her and to kill "the Saxon-lover"
  on sight. In the capture branch they step back and leave Eydis alone in the river, exactly as
  Hrolf's men left the hero at Ashby.
- Make the hero fight his own people in a shield-wall for the first time (Kolbeinn).
- Create (or not) Eydis as a witness for Ch 9 (`a2_eydis_witness`).

**What the player learns.**
- Hrolf told the Great Army that Ulfr ran from the wall at Ashby. Sigtrygg did not believe it.
- Sigtrygg refused Hrolf his ships for a summer raid; Eydis came anyway "to show Hrolf that
  Sigtrygg's house doesn't need him", and Hrolf "lent" her ten men.
- Beornoth understands more Norse than he lets on (A2-8).

### 6.3 Level layout

| # | Area | Size | Landmarks | Routes | Content |
|---|---|---|---|---|---|
| 1 | King's hall, morning | 40 × 12 m | Eadric at a map board with ships drawn on wax | — | beat 1 |
| 2 | Stables → East Gate | 60 m walk | Kolfaxi / the grey saddled | — | mount (CP8.1) |
| 3 | `somerset_road`: the edge of the Levels | 1.2 km road, 12 m wide, willows and dykes | the smoke column of Brueford on the horizon the whole way | road only (fences and dykes); a shortcut over a footbridge for players who know it (saves 20 s) | ride and talk (beat 2) |
| 4 | `brueford_causeway` head and the ditch picket | 60 × 30 m | a cart dragged across the causeway as a barricade | main over the cart; alternate along the dyke bank (flank the bowman) | picket 1 (CP8.2) |
| 5 | `brueford_farmstead` | 50 × 40 m: house, byre, hay-rick | a burning hay-rick, a dead dog in the yard | front gate; rear through the orchard (surprise) | picket 2 (CP8.3) |
| 6 | `brueford_lane` | 60 × 6 m between burning houses | the church of St Bridget (wooden, smoking), the market post | lane only (a wall fight) | small shield-wall (CP8.4) |
| 7 | `brueford_landing` | 40 × 25 m + shallows 20 × 12 m + jetty 25 m | 3 Danish boats, the cattle pen, the captives' pen, reed beds | — | Eydis, branch fights (CP8.5) |

```
   BRUEFORD on the Parrett (beats 3–6)                         N
                                                   ~~~~ river Parrett ~~~~~~~~~~~~~~
        reeds   [JETTY + 3 BOATS]  shallows  reeds          ~~~~
                [LANDING 40x25: cattle pen | captives' pen]
                          ^
                [THE LANE 60x6]  <- small shield-wall: push them north to the landing
                 burning houses | St Bridget's church
                          ^
   [FARMSTEAD]---------- village green -------------
       ^   (picket 2)                                      levels and dykes
       |
   [CAUSEWAY HEAD: cart barricade] (picket 1)
       ^
   somerset_road (1.2 km ride from the willows)  <---- from Cyneburh, two days east
```

### 6.4 Beat sheet

| # | Beat | Type | What happens | Min | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The King's test (`dlg_ch08_test`) | D 1 | Eadric: a Danish war-band burns Somerset; "Take Beornoth. Deal with it. I want to see what you do." Kolfaxi saddled | 1 | `DialogueRunner` | ~130 words |
| 2 | The ride and the levy (`dlg_ch08_ride`, C8.0) | E 3 | Walk 60 m to the stables, mount; card "Two days west, through Selwood"; ride the last 1.0 km of the Somerset road at a canter with Beornoth beside you, talking; the smoke grows. Halfway, at the Brueford barley field, the hundred's reeve and his men are dragging harvesters off the field for the King's levy while the women shout that the barley will rot. The horses stop; **C8.0 the levy** (key choice, below) | 3 | `RideController`, `DialogueRunner` (mounted walk-and-talk) | stables 30 s; card 10 s; 1.0 km ÷ 9 m/s = 111 s; the levy stop ~60 words + key choice 30 s; dismount ~10 s; total 191 s ≈ 3.2 → 3. ~200 words spoken during the ride (≈80 s of the 111). The ride was 1.2 km in v1; 200 m are cut to pay for the stop |
| 3 | Raider pickets (`enc_ch08_ditch`, `enc_ch08_farm`) | C 4 | Picket 1: the cart barricade at the causeway head (3 raiders + 1 bowman). The bowman wears a **raven-feather token** on a thong (Skuli's mark); Beornoth, turning it over: "Hrolf's mark. What's Hrolf's man doing in this band?" (seeds the ravens, A2-7). Picket 2: looters at a farmstead (4 raiders + 1 shieldmaiden, **Hild**, of Eydis's own crew), with a Norse bluff option to send two of them away. When Hild yields she lets slip (N) "The jarl's daughter leads us. She'll have your ears.": the first hint of the reveal. **Spare her** (`a2_hild_spared`) and she runs to the landing to warn Eydis (Scene 8 opens with Eydis: (N) "Hild said it was you. I told her she was drunk."); kill her and the line is not said | 4 | `CombatDirector`, language bluff, companion orders | 2 skirmishes × 1.6 min × 1.25 = 4 |
| 4 | The lane (`enc_ch08_lane`) | W 3 | Eydis's rearguard locks shields across the lane to cover the boats. Beornoth's wall, with you in it, pushes them 40 m to the landing. Kolbeinn in the enemy line | 3 | `ShieldWallDirector` | small wall 2.5 min × 1.2 = 3 |
| 5 | Eydis at the river (`cs_ch08_eydis_turns`, `dlg_ch08_river`) | K 2, D 3 | The raiders' leader turns: Eydis. **Scene 8**, with reactivity; "She's... surrendering terms." **Key choice: capture, free, or bargain** | 5 | `CutscenePlayer`, `DialogueRunner` | cutscene 60 s + mid-scene acting shot 60 s; ~380 words + key choice 30 s = 3 min |
| 6 | The branch (see 6.5) | C 2, D 1, K 1 | Capture: duel with Eydis in the shallows. Free: Hrolf's ravens attack you on the jetty and Eydis fights beside you. Bargain: the translated negotiation, then the ravens attack the captives | 4 | `CombatDirector`, `MiniGameHost` (translation), `CutscenePlayer` | fight 2 min (duel 1.5 × 1.4 = 2.1 / skirmish 1.6 × 1.25 = 2.0); ~110 words; branch cutscene 60 s |
| 7 | Beornoth's look (`dlg_ch08_look`) | D 1 | Beornoth arrives from the lane. His reaction; the Norse reveal | 1 | `DialogueRunner`, `FactionService` | ~100 words + 1 choice |
| 8 | The ride back (`dlg_ch08_return`, `cs_ch08_return`) | E 2, K 1 | A shorter mounted walk-and-talk out of Brueford (with Eydis bound on Grani, or with freed captives walking, or alone with Beornoth); card; Cyneburh: the King on the hall steps, Osric on the guest-hall stair | 3 | `RideController`, `DialogueRunner`, `CutscenePlayer` | 0.9 km ÷ 9 m/s = 100 s + 20 s mounting and card = 2 min; return cutscene 60 s |
| | **Chapter total** | E 5, C 6, W 3, D 6, K 4 | | **24** | | |

### 6.5 The three branches (beats 6–8)

Each branch is **8 minutes** across beats 6–8 (C 2, D 2, K 2, E 2).

**Branch A — Capture (`a2_eydis_captured`).**

| Step | Type | Min | What happens |
|---|---|---|---|
| A1 | D | 1 | Eydis: (N) "Then fight me, brother." Skuli the Crow and the ravens step back from her, together, no horn, and push off in the third boat. Eydis sees it. (N) "Skuli? SKULI!" She turns back to you alone. After the duel, as she is bound: (N) "Don't. Don't say anything kind. I'll bite you." (~110 words in all) |
| A1b | C | 2 | **Duel in the shallows** (`enc_ch08_eydis_duel`) |
| A2 | K | 1 | `cs_ch08_capture`: disarmed, on her knees in the water. "Look at me, Ulfr. *Look at me.* I'll remember your face like this." Then, quieter: "They stepped back. Like Ashby. Like you said." |
| A3 | D | 1 | Beornoth's look (capture variant) |
| A4 | E + K | 2 + 1 | Ride back with Eydis bound on Grani on a leading rein. She says nothing unless you speak to her (3 optional lines; she answers only the third: "Ask me again when I'm not tied to a horse."); return cutscene |

**Branch B — Free her (`a2_eydis_freed`).**

| Step | Type | Min | What happens |
|---|---|---|---|
| B1 | D | 1 | You close in as if to seize her and whisper (N) "Run. The boat. Now." She runs. On the jetty Skuli's ravens see their chance: (N) "Sigtrygg's whelp. Hrolf pays a pound of silver for your head." Eydis, turning back: (N) "You still can't guard your left!" (~110 words, partly during the fight) |
| B1b | C | 2 | **Skirmish on the jetty** (`enc_ch08_jetty`): Eydis fights beside you |
| B2 | K | 1 | `cs_ch08_freed`: Eydis shoves off. "This makes us even for the knife-throwing!" If `a2_eydis_witness`: her canon last line about Ashby, and she throws you a twist of silver wire from her braid (item `eydis_wire`) |
| B3 | D | 1 | Beornoth's look (free variant: covered, or seen) |
| B4 | E + K | 2 + 1 | Ride back with Beornoth; return cutscene |

**Branch C — Bargain (`a2_eydis_bargain`; needs Kin ≥ 10 or Crown ≥ 10).**

| Step | Type | Min | What happens |
|---|---|---|---|
| C1 | D | 1 | **The translation** (3 exchanges, `MiniGameHost` 3.3) between Beornoth and Eydis (~110 words + 3 choices × 10 s) |
| C2 | C | 2 | The ravens refuse the deal: (N) "Hrolf said nothing about cattle. He said kill the Saxon-lover." They go for the captives' pen. **Protect the captives** (`enc_ch08_pen`), with Eydis and Beornoth's men |
| C3 | K | 1 | `cs_ch08_bargain`: Eydis whistles; her raiders open the pen; "Decide quickly, brother. Hrolf won't wait for you." If `a2_eydis_witness`: her Ashby line and the wire |
| C4 | D | 1 | Beornoth's look (bargain variant) |
| C5 | E + K | 2 + 1 | Ride back with the freed captives walking behind (their thanks are the walk-and-talk); return cutscene |

### 6.6 Encounters

| Id | Enemies (Normal) | Arena | Notes and scaling | Faction / choice effects |
|---|---|---|---|---|
| `enc_ch08_ditch` | 3 `raider`, 1 `danish_bowman` | causeway head 60 × 30 m; the cart barricade; dyke banks | the bowman fires from behind the cart: flank him along the dyke or throw an axe; Beornoth's men hold the road. Story: 2 raiders, bowman slow; Hard: +1 raider, bowman volleys | if `bjarki_dead`, a raider barks "Bjarki's killer!" and targets you first; if `lost_to_bjarki`, "The one Bjarki beat!" |
| `enc_ch08_farm` | 4 `raider`, 1 `shieldmaiden` | farmstead 50 × 40 m; burning hay-rick (fire hazard; kick enemies into it); byre doorway (choke point) | **Bluff** before the fight (as Suspicious raiders turn): (N) "Eydis wants every man at the boats. Now." Succeeds automatically if Kin ≥ Trusted or Army ≥ Trusted (story bible 4.3), otherwise by Speech chance; success sends 2 raiders away (the fight is 3). Rear approach through the orchard gives one free takedown | a farmer hiding in the byre is saved if no enemy reaches the byre (`Folk +3`) |
| `enc_ch08_lane` | Eydis's rearguard: 10 `raider`, 1 `shieldmaiden`, Kolbeinn (`kolbeinn`) | lane 60 × 6 m between burning houses | **Small shield-wall.** Your line: you, Beornoth, 9 thegns and fyrdmen. Line Strength 100 vs Enemy 90; Push Bar: drive them 40 m to the landing. Commands: Lock Shields, Heave Together, Hold! (plus any unlocked). Burning thatch falls on the edge files twice (−5 Line Strength to whichever side is under it; the second fall is timed to the enemy side if the player Heaves on the beat). Beornoth passive +15% Line Strength in his section. Story: Enemy 70, Heave window wide; Hard: Enemy 110, a bowman behind their line | **Kolbeinn moment:** when the gap opens on Kolbeinn, the Exploit prompt shows his face and two buttons for 3 s: **Shove** (bash him back through his own line, unhurt: `Kin +3`, `a2_kolbeinn_spared`) or **Strike** (`a2_kolbeinn_wounded`). No input = Shove. If `hub_w_taught_kolbeinn` or `ch2_stopped_kolbeinn`: he recognises you first: (N) "Ulfr? *Ulfr?* They said you were dead!" |
| `enc_ch08_eydis_duel` (A) | Eydis (`eydis`, shieldmaiden moveset, painted war shield 160 integrity) | the shallows 20 × 12 m: knee-deep water slows dodges by 30% (both fighters); a sandbar (normal footing) | named duel 1.5 min × 1.4. She feints (watch for the real attack), throws a knife at range (callback: the Yule knife-throwing; block or dodge), and uses Shield-Breaker on you once at half health. Ends at her health < 20% (disarm). Story: no knife; Hard: two Shield-Breakers | if `bond.eydis` ≥ 4, she pulls her heavy attacks (−25% damage) and the camera shows it; if `ch1_let_eydis_win`, her knife throw is telegraphed by a smirk |
| `enc_ch08_jetty` (B) | Skuli the Crow (`skuli_crow`, hirdman moveset), 2 `hirdman`, 1 `raider` | jetty 25 × 3 m + landing edge; the river (kick enemies in: out of the fight) | skirmish 1.6 min × 1.25. Eydis is an AI ally (draws one attacker). Skuli hooks shields | Eydis kills Skuli herself if she saw Ashby (`eydis_saw_betrayal`): (N) "That's for Ashby." Otherwise you do. Flag `a2_skuli_dead` |
| `enc_ch08_pen` (C) | Skuli + 2 `hirdman` + 1 `raider` | landing 40 × 25 m; captives' pen (8 villagers, wattle fence the ravens hack at) | protect the captives: each raven that reaches the pen kills one villager every 8 s. **Success = 6+ captives alive** (`Folk +5` extra); fewer: no extra. Eydis and 3 of Beornoth's men fight with you | `a2_skuli_dead` as above |

### 6.7 Choices

**C8.1 Eydis (key choice; the biggest swing in Act II)**

| Option | Requires | Immediate effects | Flags and items | Long-term consequences |
|---|---|---|---|---|
| **Fight her and take her prisoner.** | — | `Crown +15` (story bible C14), `Kin −25` | `a2_eydis_captured` | Ch 9: Eydis cannot testify; she is held in the hostages' house (SQ9 reacts). Ch 10: Hrolf's raiders break her out; she spares you in the burning yard (`a2_eydis_escaped`). Act III: SQ15 Eydis's Choice reads it (she hates you; harder to win); Ch 13: she does not duel the champion for you unless won back; Act IV: with Kin Hostile, her ships fight for Hrolf. |
| **Let her escape; tell Beornoth she slipped away.** | — | `Kin +20`. If Crown ≥ 10 **or** `sq_wager_won`: Beornoth covers (`a2_beornoth_covered`). Otherwise Beornoth saw: `Crown −15` | `a2_eydis_freed`; `a2_eydis_witness` and item `eydis_wire` if `eydis_saw_betrayal` | Ch 9: Eydis can be summoned as a witness. SQ8: Beornoth's first line reads `a2_beornoth_covered`. Act III: SQ15, Ch 13 (she duels Hrolf's champion in your place). |
| **Negotiate: the Saxon captives for her safe retreat.** | Kin ≥ 10 or Crown ≥ 10 (shown locked otherwise, with the reason) | `Crown +5`, `Kin +10`, `Folk +5`; `Folk +5` more if 6+ captives survive the ravens (story bible C15) | `a2_eydis_bargain`; `a2_eydis_witness` and `eydis_wire` if `eydis_saw_betrayal`; `a2_translated_straight` if 2+ of the 3 translations were True | Ch 9 witness as above. SQ8 and the ride home: Beornoth's Norse reveal. Act III: SQ15, Ch 13. |

**C8.0 The levy at Brueford** (key choice, beat 2). The reeve: "The King's levy, lord. Every man of
the hundred, harvest or no." A woman with a sickle: "Then the King can eat the straw."

| Option | Effects | Long-term |
|---|---|---|
| "The King needs spears. Bring them." | `Crown +5`, `Folk −15`, `a2_levy_enforced`; six levied men join Beornoth's wall in the lane (+5 Line Strength) | ride back: the women at the field edge turn their backs; B3 raid barks; Ch 11: Mildgyth has heard ("You took men from a harvest. We have one harvest.") |
| "Let them cut their barley. I'll answer for it." | `Crown −20` (you overruled the King's reeve on the King's own errand), `Folk +10`, `a2_levy_defied` | ride back: bread and ale held up from the field; Ch 10: Eadric's dawn line "I hear you have opinions about my levies"; Ch 11 Mildgyth: "You sent the harvesters home. Sit down." |
| "The King's reeve, the King's business." (ride on) | none | none |

**C8.2 Kolbeinn** (inside the lane wall): Shove (`Kin +3`, `a2_kolbeinn_spared`) or Strike
(`a2_kolbeinn_wounded`). Kolbeinn lives either way (story bible: "Lives unless the frontal
assault"). Read in Ch 13 (a Kin line about you) and Ch 14 (the muster).

**C8.3 The bargain translation (branch C only).** Three exchanges; each translated **True**, **Kind**
or **Hard**.

| # | Speaker and line (original language) | True | Kind | Hard |
|---|---|---|---|---|
| 1 | **BEORNOTH:** Tell her: the captives walk free, the cattle stay, and she leaves her boats and walks home to the Danelaw. | (N) as said. **EYDIS:** (N) "Tell the bull I'll swim home with a cow under each arm." | (N) "He wants the captives. He might let you keep the boats." **EYDIS:** (N) "Might. I like might." | (N) "He says he'll hang you from your own mast." **EYDIS:** (N) "He can try. He'd need a taller mast." |
| 2 | **EYDIS:** (N) The people for the cattle and the river. And I want the bull's oath on his god that his men won't follow us down the Parrett. | as said. **BEORNOTH:** "An oath? To a Dane? ...Aye. On Christ and my mother. They'll not follow." | "She asks for the cattle. She'll trust your word." **BEORNOTH:** "Will she, now." | "She wants your oath, and she says Saxon oaths are worth a cow-pat." **BEORNOTH:** "Does she." (he swears anyway, through his teeth) |
| 3 | **BEORNOTH:** Ask her who sent her to burn Somerset at harvest. | (N) as asked. **EYDIS:** (N) "Nobody sends me. Hrolf wanted Father's ships for a summer raid. Father said no. So I came, with whoever would follow me, to show Hrolf that Sigtrygg's house doesn't need him. He lent me ten of his ravens. Generous." | (N) "He asks why you came." (her answer is the same, a little softer) | (N) "He asks how many Saxon children you've burned." **EYDIS:** (N) "...None. Tell him none. Tell him true, Ulfr." (she looks hurt; `bond.eydis −1`) |

Effects: 2+ True → `a2_translated_straight`. Any Hard in exchange 3 → `bond.eydis −1`. The deal
goes through on every combination (the option's canon effects apply).

### 6.8 Dialogue scenes

| Id | Participants | Lines | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch08_test` | Eadric, Beornoth, player | 12 | 1 small | new |
| `dlg_ch08_ride` | Beornoth (mounted), player | 22 | 2 small | new walk-and-talk |
| `dlg_ch08_river` | Eydis, Beornoth, player, Skuli (bark) | 30 | key C8.1 | **Scene 8** "Eydis at the River", with the additions below |
| `dlg_ch08_translation` | Beornoth, Eydis, player | 12 | 3 translations | new (C8.3) |
| `dlg_ch08_look` | Beornoth, player | 8 per branch | 1 | new |
| `dlg_ch08_return` | branch-dependent | 8–10 | 1 | new |

**`dlg_ch08_test`, key lines.**

> **EADRIC:** *(at a board of wax with ships scratched into it)* A Danish war-band came up the Parrett
> a week ago. Three boats. They've burned two villages and they're loading cattle at Brueford. My
> reeve in Somerset says the leader has a painted shield. My reeve in Somerset says a great many things.
>
> **EADRIC:** Take Beornoth. Take his men. Deal with it.
>
> `{IF a2_claimed_ulfr}` **EADRIC:** You told me you were Sigtrygg's son. Go and show me which side of
> the river Sigtrygg's son stands on.
>
> `{IF NOT a2_claimed_ulfr}` **EADRIC:** I won't tell you how. I want to see what you do. That's the
> whole of the test, and I've told you it's a test, which is more than most kings would.
>
> **BEORNOTH:** And if he runs off to the Danes, lord?
>
> **EADRIC:** Then you'll have learned something, Beornoth, and so will I. Bring me back whatever you learn.

**`dlg_ch08_ride`, key lines (mounted walk-and-talk).**

> **BEORNOTH:** Your black devil's taking the road like he owns it. *(or, for the grey:)* That grey of
> yours runs like she's apologising.
>
> `{IF a2_yard_test_won}` **BEORNOTH:** I've been thinking about our bout. You turned my blade on the
> third touch the way the old Northumbrian thegns did. Saw one do it at the Thames crossing, years
> back. That's not a Danish trick.
>
> **PLAYER:** My father's shield-man taught me. Before.
>
> **BEORNOTH:** Before. Aye. *(beat)* There's always a before with you, isn't there.
>
> **BEORNOTH:** I'll tell you what I think of your uncle, since nobody asked. A man who gives the
> Church a chalice every Easter has usually got something he wants the Church not to look at.
>
> `▶` "You don't like Osric." / "He's my blood." / (Say nothing.)
>
> **BEORNOTH:** *(to "You don't like Osric")* I don't like anybody who smiles while he's counting. *(to
> "He's my blood")* So's a nosebleed. *(to silence)* That's a Danish silence. I'm learning them.
>
> *(The smoke column ahead thickens. Beornoth stands in his stirrups.)*
>
> **BEORNOTH:** That's Brueford. That's a church, burning. Right. Whatever you are, you're mine till
> sundown. Keep your shield up.

**Additions to Scene 8 (`dlg_ch08_river`).** The canon scene plays as written (with
`baptized_true` / `baptized_false` read as `a2_baptized_true` / `a2_baptized_false`), plus:

> `{IF a2_hammer_on_altar}` **EYDIS:** (N) And where's Father's hammer? *(she sees your face)* You
> gave it to them. You gave Father's hammer to a *bishop*.
>
> `{IF yielded_to_bjarki}` **EYDIS:** (N) Are you going to let me win this one too? Like you let
> Bjarki?
>
> `{IF eydis_romance}` **EYDIS:** (N) *(very low, so only he hears)* I lit a fire for you on the
> ridge. Every night. Until Father made me stop. Don't you dare make that stupid.
>
> `{IF ch5_eydis_night AND NOT eydis_romance}` **EYDIS:** (N) The night before the ford, you said
> you'd never stand in a Saxon wall. Look at you.
>
> *(After "She's... surrendering terms.", Beornoth's face is unreadable. The camera holds on it a
> half-second too long: a tell for the A2-8 reveal.)*
>
> **EYDIS:** (N) *(about Hrolf, after "He's working with a Saxon")* ...Hrolf is a pig. But that's a big
> accusation to make from the other side of the river. *(her eyes go to the third boat, where Skuli
> and his ravens are watching, not loading)* And those are his pigs, there. Ten of them. He lent them
> to me. I keep wondering why.

**`dlg_ch08_look`, Beornoth's look (by branch).**

> *(Capture.)* **BEORNOTH:** A jarl's daughter, in chains, at Brueford. The King will be pleased.
> *(he looks at you)* You're not. *(beat)* I won't tell him that part.
>
> *(Free, covered: Crown ≥ 10 or `sq_wager_won`.)* **BEORNOTH:** *(long look)* ...She slipped away. Aye.
> Damn slippery, these Danes. *(then, in bad, careful Norse)* (N) "Run. The boat. Now." *(in English)*
> My mother's people farmed the Danelaw edge. I know enough Danish to buy a horse and to know when I'm
> being lied to. *(beat)* Surrendering terms. You'll owe me for that one, Northumbrian.
>
> *(Free, seen: Crown < 10.)* **BEORNOTH:** I saw that. *(beat)* I'll not lie to my King for you. Not
> yet. Maybe not ever. Get on your horse.
>
> *(Bargain.)* **BEORNOTH:** "Surrendering terms," you told me. *(he watches the captives running to
> their families)* Well. In the end they were. `{IF a2_translated_straight}` And you put my words into
> Danish straight, every one, even the rude ones. I'd have heard if you hadn't. I know more Danish than
> I let on. `{ELSE}` You softened me, there, at the end. I heard. I know more Danish than I let on.
> I'll let it go, this once.

**`dlg_ch08_return`, key lines (branch C, the freed captives).**

> **OLD MAN (captive):** You talked to the shield-woman in her own tongue. Are you a Dane?
>
> `▶` "I was." / "I don't know." / "I'm from Northumbria."
>
> **OLD MAN:** *(to "I was")* Well, you're a better one than the last lot. *(to the others)* Thank the
> Dane, Wulfa. Go on. He won't bite.

### 6.9 Cutscenes

| Id | Length | Type | Shot-by-shot | Key line |
|---|---|---|---|---|
| `cs_ch08_eydis_turns` | 60 s | Timeline | 1. From the mouth of the lane: the landing, cattle being whipped up planks into boats, smoke (10 s). 2. Beornoth's men fanning out, spears down (8 s). 3. A raider with a painted shield on her back directing the loading, back to camera (10 s). 4. She hears the shout, turns; the helmet comes off; red-gold braids (8 s). 5. Close-up: Eydis's grin, delighted and furious at once (8 s). 6. Reverse: the player, in Saxon mail, with a Saxon shield (8 s). 7. Wide: the two lines facing across 15 m of mud (8 s). | **EYDIS:** (N) There you are! We heard you were dead. Then we heard you were *baptised*, which is worse. |
| (mid-scene) `cs_ch08_river_ravens` | 60 s | Timeline inside the dialogue | 1. Eydis steps into the water to the knee, shield lowered, to talk (15 s). 2. Beornoth raises a hand: his men lower spears (10 s). 3. On the third boat, Skuli the Crow and his ravens do not lower theirs (12 s). 4. Close-up Skuli: crow feathers braided in his beard, watching the player, not Eydis (8 s). 5. Eydis and the player face to face in the river (15 s). | none (sets up all three branches) |
| `cs_ch08_capture` | 60 s | Timeline | 1. Her sword spins away into the reeds (6 s). 2. She drops to her knees in the water (8 s). 3. Close-up, the canon line (15 s). 4. The third boat already far out on the Parrett, ravens rowing (10 s). 5. Her line about Ashby (12 s). 6. Beornoth's men bind her hands (9 s). | **EYDIS:** Look at me, Ulfr. *Look at me.* I'll remember your face like this. |
| `cs_ch08_freed` | 60 s | Timeline | 1. Eydis shoves the boat off the jetty with her foot (8 s). 2. Her raiders at the oars (8 s). 3. She stands in the stern, grinning (10 s): the canon line. 4. `{IF a2_eydis_witness}` the Ashby line; the silver wire thrown, caught (20 s). 5. The boat into the reeds (14 s). | **EYDIS:** This makes us even for the knife-throwing! |
| `cs_ch08_bargain` | 60 s | Timeline | 1. Eydis whistles; her raiders open the pen (10 s). 2. Villagers run to their families (12 s). 3. Cattle driven onto the boats (8 s). 4. The canon exchange: "Tell him I haven't decided." (20 s). 5. `{IF a2_eydis_witness}` the Ashby line and the wire (10 s, overlapping 4 when absent). | **EYDIS:** Decide quickly, brother. Hrolf won't wait for you. |
| `cs_ch08_return` | 60 s | Timeline | 1. Cyneburh's East Gate in the rain (8 s). 2. The riders come in (branch variant: Eydis on Grani bound; or captives behind) (12 s). 3. Eadric on the hall steps, cloak over his head against the rain (10 s). 4. **Capture variant:** Osric on the guest-hall stair, watching Eydis go by with great interest (12 s); **other variants:** Osric watching the player, and only the player (12 s). 5. Eadric's line (18 s). | **EADRIC:** *(capture)* Sigtrygg's daughter. You've brought me a hostage worth a fleet. *(free, covered)* No leader? Danes are so careless with themselves. *(free, seen)* Beornoth will tell me the rest, I think. *(bargain)* You bought back my people with cattle. I've known kings do worse with gold. |

Total K per branch: beat 5 (60 + 60) + branch cutscene 60 + return 60 = 240 s = 4 min.

### 6.10 Side content unlocked and companion moments

| Content | Unlocks | Where | Minutes (all / typical) | Note |
|---|---|---|---|---|
| SQ12 The Border Court | after `cs_ch08_return`: Eadric names you his voice at Thornford ("You talk to both sides. Go and listen to both sides.") | Thornford (`thornford`), reached from the East Gate road | 13 / 7 | investigation: boundary stones, two witnesses, a forged tally (tablet) |
| B3 Defend the Somerset farms | after Ch 8 | Somerset Levels around Brueford (`brueford`) | 8 / 3 | 2 raider incursions; some raiders knew Eydis (lines change by C8.1) |

**Companion moments:** Beornoth's Norse reveal (all branches); the ride talk; Eydis's look as the
boat pulls away (free), her silence on Grani (capture), her whistle (bargain). After Ch 8, Beornoth
has a hub line about Eydis in his hall: "Your shield-sister. She'd make a fine Saxon. Don't tell her
I said so."

If **captured**, Eydis is held in the hostages' house cell. Two optional visits are available
before Ch 9 (part of B1 court conversations, 2 min each): she refuses to speak at the first; at
the second, if `bond.eydis` ≥ 3, she asks one question: (N) "Did Father know? About Hrolf. About any
of it." (The player can only say "I don't know." Spoiler rule 8.3: nothing confirms Sigtrygg's part.)

### 6.11 Failure states and retries

| Moment | Failure | Result |
|---|---|---|
| Ride | falling far behind Beornoth | the line pauses; no failure |
| Pickets, lane, branch fights | player dies | retry from the chapter checkpoint before the fight |
| Lane wall | your Line Strength reaches 0 | the wall breaks; a 30 s open melee in the lane; if you survive it, the wall reforms (the raiders also break); if you die, retry from CP8.4 |
| Eydis duel | you lose | Eydis does not kill you: she knocks you down and runs for the boat. **This is not a game over**: "Get up" prompt, the duel restarts from her escape attempt (equivalent to a checkpoint retry). The capture outcome stays the same |
| Pen defence | fewer than 6 captives survive | no retry; no extra Folk reward (fail-forward) |
| Bargain locked | Kin < 10 and Crown < 10 | the option shows locked with "Needs Kin or Crown Trusted" |

### 6.12 Accessibility

- Riding: "auto-ride along the road" option; camera smoothing; conversations pause rather than end.
- Shield-wall: Heave rhythm assist (combat doc Part 5); the Kolbeinn prompt defaults to Shove if no
  input, so nobody is forced into a fast moral choice.
- Translation mini-game: the original line is shown in both languages' subtitles for players who
  want to check the meaning; the three options are text buttons.
- Water in the duel: footing changes are shown by a ripple icon under the player.

### 6.13 Reactivity

1. **Eydis's lines** read `a2_baptized_*`, `a2_hammer_on_altar`, `yielded_to_bjarki`, `eydis_romance`, `ch5_eydis_night`, `bond.eydis` (pulled blows in the duel).
2. **The witness** flag `a2_eydis_witness` needs `eydis_saw_betrayal` from Ch 5.
3. **Kolbeinn** recognises you if `hub_w_taught_kolbeinn` or `ch2_stopped_kolbeinn`.
4. **Beornoth's cover** reads Crown tier and `sq_wager_won`.
5. **Bluff** at the farmstead reads Kin and Army tiers.
6. **Hrolf's raiders** taunt you by your Ch 1 result (`bjarki_dead` / `lost_to_bjarki`).
7. **The King's test** line reads `a2_claimed_ulfr`; Beornoth's ride line reads `a2_yard_test_won`.
8. **Translation history**: Beornoth's line differs if you were a straight translator (`ch2_translated_true` / `ch5_translate_true` add "You did it for the monk, too, I hear.").


---

## 7. Chapter 9: Proof

### 7.1 Header

| Item | Value |
|---|---|
| Chapter | **9. Proof** |
| When | 26–28 December 883: St Stephen's day (the feast), St John's day (Mass), Holy Innocents (the Witan and the trial). Snow on the ground; torches lit at 16:00. |
| Location ids | `cyneburh` in state `cyneburh_christmas`: `cyneburh_minster` (scriptorium, church), `cyneburh_kings_hall`, `cyneburh_guest_hall`, `cyneburh_west_wicket`, `cyneburh_stables`, `cyneburh_market`, `cyneburh_witan_hall`, `cyneburh_courtyard`, `cyneburh_east_gate`; `eorlsdun` (the beacon hill, seen from the wall) |
| Critical path | **30 min** (E 3, C 7, S 4, W 0, D 6, K 4, I 6) |
| Optional unlocked | **0 min.** No new side content. Open SQ7–SQ12 and B1–B4 can still be finished in the hub until the player walks to the Witan (beat 5); they are counted in the chapters that unlocked them. |
| Intensity | **4 (peak).** No hub between Ch 9 and Ch 10 after the Witan. |
| Checkpoints | CP9.1 your lodging (the tablet); CP9.2 the charter task start (guest-hall yard wall, or scriptorium); CP9.3 Witan hall door (point of no return); CP9.4 the lists (boss start); CP9.5 Waldric phase 2 (mid-boss); CP9.6 East Gate wall-walk |
| Companions | Wynstan (tablet, Witan); Beornoth (Witan, lists); the witness; Leofrun's help if `sq_letters_agent` |

### 7.2 Player goals and story purpose

**Player goals (as shown on screen):** "Open the case with Wynstan." → "Bring a witness to court."
→ "Get Osric's ring." → "Get the charter" (steal Osric's copy, **or** guard yours) → "Go to the
Witan." → "Make your case." → "Face Osric's champion." → "The horns."

**Story purpose.**
- Pay off every evidence thread from the Prologue to Ch 8 (twist 1 is proven to the court).
- Make the case a thing the player builds: what they did in Acts I and II decides which proof they
  hold, how good it is, and which answers they have to Osric's rebuttals.
- Show that proof is not enough against a powerful man: Osric escapes judgment by demanding the
  judgment of God (trial by combat).
- The most demanding fight of Act II (Waldric the Frank) as the emotional release after 20 minutes
  of talk and sneaking.
- Seed twist 4 fairly: Osric is far too calm under guard; the guest-hall's west wicket bar is newly
  greased; the gate-captain Ceolberht counts the King's riders out; a beacon sends the King away.

**What the player learns.**
- The seal on the charter was pressed with **Osric's** ring, not Eadwulf's (A2-11).
- The ring says **"+ OSRIC MEC AH"**: "Osric owns me".
- Depending on the witness: how the charter was written (Ealhstan), how Eadwulf's ring was buried
  (Cenwulf), or how Hrolf's men stepped back at Ashby and that Hrolf has moved ships upriver (Eydis).
- If Waldric is spared: "He paid me in Danish silver."

### 7.3 Level layout

Ch 9 uses the whole hub in its Christmas state. The three evidence tasks can be done in any order
inside a simple **day structure**: the hub has three time slots, and each task belongs to one.

| Slot | Time | What is open | Advance by |
|---|---|---|---|
| Day 1 | 26 Dec, St Stephen's: afternoon and the feast | tablet (beat 1), witness (beat 2), ring by **drinking** (feast) or **bribe** | "Sleep" at your lodging, or leaving the feast |
| Day 2 | 27 Dec, St John's: morning Mass to night | ring by **Pax** (Mass) or **bribe**; the **charter** task (night: Osric keeps the vigil of the Holy Innocents at the minster) | the charter task ends the night |
| Day 3 | 28 Dec, Holy Innocents | walk to the Witan (beat 5) and the rest of the chapter | — |

If `a2_osric_warned`, the scriptorium thieves come on the night of Day 1 instead of Day 2 (5.7).
The game never lets a slot close on an unfinished required task: the Day 2 night does not start
until the ring is held (the bribe stays open as the fallback), and Day 3 does not start until the
charter is held.

| # | Area | Size | Landmarks | Routes | Content |
|---|---|---|---|---|---|
| 1 | Your lodging (`a2_lodging`) | room 6 × 5 m | the tablet on the table; Wynstan's candle | — | beat 1 (CP9.1) |
| 2 | Witness location | varies: minster guest-house (Cenwulf, Ealhstan); North water-gate, under the King's safe-conduct (Eydis) | Eydis's boat with a green branch at the prow | from any district, 1–2 min on foot (E, inside beat 2's time via fast-travel to the district gate) | beat 2 |
| 3 | `cyneburh_kings_hall` at the St Stephen's feast | 40 × 12 m | Osric at the high table's left hand, under guard of nobody yet; his horn-bearer | — | ring by drinking |
| 4 | `cyneburh_minster` church, Mass of St John | nave 30 × 9 m | the rood; the Pax board passed along the front rank | — | ring by Pax |
| 5 | `cyneburh_stables` / the guest-hall porch | stables 30 × 15 m | Tidwine the groom mucking out the grey; the laver (wash-basin) in the porch | — | ring by bribe |
| 6 | `cyneburh_guest_hall` at night | yard 40 × 25 m; hall 30 × 14 m, two floors | the hound's kennel; the iron-bound chests in the upper solar; the bronze boar candle-stand | see map | charter theft (CP9.2) |
| 7 | `cyneburh_minster` scriptorium at night | 18 × 8 m + cloister 30 × 30 m | the armarium (book-press) where the charter is kept; lecterns; one lamp | see map | charter defence (CP9.2) |
| 8 | minster close → `cyneburh_witan_hall` | 90 m walk (Day 3 starts at the close) | the Christmas fair packing up beyond the close gate; thegns' horses | — | beat 5 (point of no return, CP9.3) |
| 9 | `cyneburh_witan_hall` | 25 × 10 m | benches in a horseshoe; the King's chair; the gallery; a lectern for proofs | — | beat 6 |
| 10 | `cyneburh_courtyard`, the lists | lists 24 × 16 m inside hazel rods; crowd on three sides | the marshal's staff; two braziers | — | boss (CP9.4, CP9.5) |
| 11 | `cyneburh_east_gate` wall-walk | 60 m of wall | Eorlsdun beacon 3 km north-east | — | beat 10 (CP9.6) |

**The guest-hall at night (charter theft).**

```
                         N
   [WEST WALL]======================================== palisade =====
        |  [WEST WICKET] <- exit: bar newly greased (Place card: twist 4 seed)
        |      |
        |  GUEST-HALL YARD 40x25                     [YARD GATE] -> Market St
        |   hound kennel (H)   woodpile   well          guard G1 (bluff point)
        |   stable lean-to roof (climb) ---+
        |                                  |   patrol G2 (loop: gate-well-kennel)
        |  +------------------ GUEST-HALL 30x14 -------------------+
        |  | GROUND: hearth hall. Osric's household asleep on      |
        |  |  benches (6); Cynewald dozing by the hearth, KEYS (K1)|
        |  |  hall door guard G3            stair --> up           |
        |  | UPPER: landing guard G4 ; SOLAR: two iron-bound chests,|
        |  |  bronze boar candle-stand (KEY K2 under it), shuttered |
        |  |  window onto the lean-to roof                         |
        |  +--------------------------------------------------------+
   6-guard version (pushed / warned / letters betrayed): G5 on the solar landing, G6 second yard patrol
```

| Route | Path | Needs | Notes |
|---|---|---|---|
| Main | yard gate → yard → hall door → stair → solar | **English bluff** at G1 ("The Ealdorman sent for his fur cloak; he's cold in that church.") succeeds automatically at Crown Trusted+, otherwise by Speech chance; or wait for G1's change at the half-hour bell | crosses the sleeping household: wool kit recommended (noise) |
| Alternate | over the woodpile → stable lean-to roof → solar shutter | distract the hound: a bone from the kitchen midden thrown into the far corner (or a Folk Trusted+ kitchen girl gives you one) | skips the ground floor entirely, so the key must be **K2** (under the candle-stand) |
| Secret | Leofrun's bower door at the back of the hall (only if `sq_letters_agent`) | her maid unbars it at the bell | lands you at the foot of the stair, behind G3 |
| Exit | the **west wicket**, 15 m from the hall's back door | the bar slides without a sound: it has been greased, recently. Examine it: Place card *The greased bar* | leaving by the yard gate also works but G1 sees you leave (no alarm, but Osric's R1 rebuttal gets "my nephew was seen at my gate", turning one strong answer weak) |

**The keys.** The chests open with Cynewald's ring of keys (K1: pickpocket him at the hearth, a
3-beat timing like the Pax) **or** the spare key under the boar candle-stand (K2: found in Examine
mode by the wax drips around the base, which are smeared where it is lifted every night; Leofrun's
letter tells you outright if `sq_letters_agent`).

**What is in the chests:** Osric's copy of the charter (item `charter`, flag
`a2_stole_osric_charter`), a purse of Haldwick boar-pennies, a letter in Norse runes on a wooden
tally that Wynstan cannot read and you can: (N) "Half now. Half when the gate is open." It is
**not** signed and **not** dated (Memory-safe: it reads as the 867 bargain; in Ch 10 it is
re-read as the new one: twist 4 in hindsight). Taking the tally gives card *The rune-tally*.

**The scriptorium at night (charter defence: the player already holds the charter).**

```
                N
   [CLOISTER ROOF ridge] <- knives 1 and 2 drop from here
   +----------------------- CLOISTER 30x30 (snow, footprints show) ---------------+
   |   herb garth gate (knife 3 with a lantern; Cynewald watches from here)       |
   |                                                                               |
   |   +---------------- SCRIPTORIUM 18x8 ----------------+                        |
   |   | lecterns (cover) x6    ARMARIUM (charter) at E end |  door to church      |
   |   | one oil lamp (put it out: whole room dark)        |                        |
   |   | Wynstan hidden behind the armarium                 |                        |
   |   +----------------------------------------------------+                        |
   +--------------------------------------------------------------------------------+
```

### 7.4 Beat sheet

| # | Beat | Type | What happens | Min | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The tablet (`dlg_ch09_board`) | I 1, D 1 | Wynstan lays out the three empty slots (Charter, Witness, Ring) and fills what you hold. He brings the minster's own 864 Haldwick grant: card *Eadwulf's true seal* (a whole boar). "Three days, three proofs, and one very angry ealdorman." | 2 | `InvestigationBoard`, `DialogueRunner` | ~120 words (50 s); examine the 864 seal and the charter seal side by side 40 s; slot check and route cards 30 s |
| 2 | The witness (`dlg_ch09_witness_*`) | E 1, D 1 | Secure one witness (C9.1): Cenwulf, Ealhstan or Eydis; or none (you testify yourself). **Fetch walk:** go to the witness yourself, with Wynstan reading the case aloud from the tablet as you walk (minster guest-house for Cenwulf, the hermit's cell by the river gate for Ealhstan, the hostages' house for Eydis; ~90 m from the scriptorium to each) | 2 | `PlayerController`, `DialogueRunner` (walk-and-talk) | walk 90 m at 1.5 m/s = 60 s with ~60 words of Wynstan over it (E 1); ~120 words + choice 10 s at the door (D 1). v1 said "travel inside the same minute by district fast-travel", which hid the walk (audit F11) |
| 3 | The ring (route by choice) | I 2 | **Drinking** at the feast (Horn and Hold), **Pax** at Mass, or **bribe** (Bassa or Tidwine). Then examine the ring: cards *OSRIC MEC AH* and *The nicked boar*; optional deduction *Osric's ring sealed the charter* | 2 | `MiniGameHost`, `InvestigationBoard` | each route ~80 s of play (see 7.5.3) + examine 30 s + deduction 10 s |
| 4 | The charter (route by item) | S 4 | **Theft:** Osric's chest in the guest-hall during the vigil. **Defence:** Cynewald's hired knives come for your charter in the scriptorium | 4 | `StealthDirector`, `CombatDirector` (takedowns), `InvestigationBoard` | stealth 3.3 min × 1.2 = 4.0 (both routes) |
| 5 | The walk to the Witan | E 1 | Day 3. Wynstan and Beornoth meet you at the minster close (Day 3 opens there after the vigil). A walk of 90 m across the close and up to the King's hall; the smith and the shrine are at the close gate for last stops. Bark lines from townsfolk by Folk tier. **Point of no return** prompt at the Witan door | 1 | `PlayerController`, `BarkSystem`, `CheckpointService` | 90 m ÷ 1.5 m/s = 60 s; the barks play over it. v1 counted 220 m (147 s) as 2 min (audit F11); the start point moves instead of the minutes stretching |
| 6 | The Witan opens (`cs_ch09_witan_opens`) | K 1 | The council sits; Osric enters smiling; Waldric at the door | 1 | `CutscenePlayer` | 60 s |
| 7 | The case (`dlg_ch09_witan`) | I 3, D 2 | **Present** the three proofs in an order you choose (links); the witness testifies; **answer** Osric's three rebuttals with cards; the **last word** (the poison card, if held) | 5 | `InvestigationBoard` (court mode), `DialogueRunner`, Witan favour | ordering 3 × 20 s = 1 min; rebuttals 3 × 40 s = 2 min (I 3); witness ~120 words 50 s + Osric's answer and demand ~100 words 45 s + last word 25 s = 2 min (D 2) |
| 8 | The judgment of God (`cs_ch09_judgment_of_god`) | K 1 | Osric invokes the Frankish custom; the Witan is split; Eadric allows it. The lists are set | 1 | `CutscenePlayer` | 60 s |
| 9 | **Boss: Waldric the Frank** (`enc_ch09_waldric`), and the yield | C 7, D 1 | Two phases in the lists. At the end he yields: spare or kill (C9.6) | 8 | `CombatDirector` (boss), `DialogueRunner` | boss 5 min × 1.4 = 7; yield ~80 words + key choice 30 s = 1 |
| 10 | Horns (`cs_ch09_horns`, `dlg_ch09_horns`, `cs_ch09_too_calm`) | K 2, D 1, E 1 | Before the verdict: horns; the Eorlsdun beacon burns. Eadric rides out with his hearth-troop; the verdict waits for Twelfth Night; Osric under guard. Walk the wall with Beornoth (Ceolberht counting riders). Osric at his window, smiling | 4 | `CutscenePlayer`, `DialogueRunner`, `PlayerController` | 2 cutscenes × 60 s; ~100 words + 1 small choice; wall walk 60 m + stair ÷ 1.5 m/s ≈ 1 min |
| | **Chapter total** | E 3, C 7, S 4, D 6, K 4, I 6 | | **30** | | |

### 7.5 The case in detail

#### 7.5.1 The tablet (beat 1)

The tablet opens in **case mode**: three large slots, and below them every card the player has
carried since the Prologue that bears on Osric (Memory cards are added automatically).

| Slot | Filled at the start of Ch 9 if | Otherwise the task is |
|---|---|---|
| **Charter** | item `charter` (from Ch 2) | steal Osric's copy (7.5.4) |
| **Witness** | never (a witness must be brought in person) | beat 2 |
| **Ring** | never | beat 3 |

**Starting cards (automatic).**

| Card | From | Used for |
|---|---|---|
| *The postern: a hand with a boar ring lifted the bar* | Prologue memory | your testimony |
| *The bathhouse: Osric's face* | `knows_osric_traitor` | your testimony; R3 |
| *"Finish what we began"* | `heard_finish_it` | your testimony |
| *The ring only* | `ch4_saw_ring_only` | your testimony (weaker) |
| *Hrolf's wing stepped back* | Ch 5 (always) | R3 |
| *Wolfsbane: the steward* | `a2_poison_trail = steward` | the last word |
| *Wolfsbane: a cold trail* | `a2_poison_trail = cold` | the last word (weak) |
| *Eadwulf's true seal* | Wynstan, this beat | R1 |

**Wynstan's key lines (`dlg_ch09_board`).**

> **WYNSTAN:** *(setting a second parchment beside yours, very carefully)* The minster's own copy of
> a grant your father made us in 864. Two hides at Ebbesford. His seal. Look at the boar.
>
> *(Examine: the boar on the 864 seal is whole. Rotate the charter's seal to the same angle: a thin
> line crosses the snout.)*
>
> **WYNSTAN:** Same boar. Not the same seal. Somebody pressed that charter with a different ring.
>
> **WYNSTAN:** The Witan won't hang a man on a feeling, even a very good feeling. They'll want a
> writing, a witness and a thing they can hold. *(he taps the three slots)* Three days. Three proofs.
> And one very angry ealdorman who knows exactly what we're doing, because he's not a fool.
>
> `{IF a2_poison_trail = "steward" AND NOT a2_poison_accused_early}` **WYNSTAN:** And the wolfsbane.
> Keep that in your sleeve. *(beat)* That came out wrong.

#### 7.5.2 The witness (beat 2, C9.1)

Who can come (the player chooses one if more than one is possible):

| Witness | Available if | Where you fetch them | Strength |
|---|---|---|---|
| **Cenwulf** | `cenwulf_freed` or `cenwulf_bought` (and not `cenwulf_sold`); at court since Ch 6 or Ch 7 (A2-16) | minster guest-house | strong on R2 (he buried Eadwulf's ring); strong testimony |
| **Father Ealhstan** | `sq_hermit_done` | minster guest-house (brought in by SQ11) | `sq_hermit_sobered`: strong on R1 (he wrote the charter); `sq_hermit_threatened`: he testifies but shakes (testimony counts as weak; R1 answer weak) |
| **Eydis** | `a2_eydis_witness` (so freed or bargain in Ch 8) **and** Crown > −10 (the King grants her safe-conduct on your word) | North water-gate: her boat with a green branch | strong on R3 (she saw Ashby); her presence costs nothing in favour but Osric uses it ("He brings a Danish raider into the King's council!") unless Crown ≥ Trusted |
| **Yourself alone** (`a2_witness = "self"`, A2-12) | none of the above, or the player prefers it | — | your own testimony uses the starting Memory cards; it counts as weak unless you hold *The bathhouse: Osric's face* |

**Key lines.**

> *(Cenwulf, at the guest-house, polishing a pilgrim's staff that he does not need.)*
>
> **CENWULF:** I put the ring on his hand myself. His own ring, the whole boar. I closed his fist
> over it and I put the earth on him with my hands because there was no spade left in Haldwick that
> wasn't broken. *(beat)* Aye, I'll say it to the King. I've waited sixteen years for somebody to ask.
>
> *(Ealhstan, sobered: grey, clean, a borrowed habit.)*
>
> **EALHSTAN:** I wrote it in his hall. In his hall, in September, by his fire, and he warmed the wax
> himself and pressed it with that ring, the one with the chipped boar, and laughed. "Now it's mine,"
> he said. *(beat)* Thirty pennies. That was my price. I thought it was a grant against a bad year.
> I have told myself that every day since. I'll say it in front of God, if God will have me there.
>
> *(Ealhstan, threatened: shaking, sweating.)*
>
> **EALHSTAN:** I'll say it. I'll say it. Only don't — I'll say it. *(his hands never stop moving)*
>
> *(Eydis, at the water-gate, sitting on the gunwale with the green branch over her knee.)*
>
> **EYDIS:** (N) A green branch and a King's word. If he hangs me anyway, I'll haunt you, and I'll be
> very boring about it. *(beat)* (N) One more thing, and then I'll say it in front of all your
> Saxons. Hrolf has moved his ships. Upriver, past where he ought to winter. I don't know why.
> Nobody moves ships in winter for nothing.
>
> *(Nobody, the player alone, at the tablet.)*
>
> **WYNSTAN:** Then it's you. Your memory, against his reputation. *(beat)* Tell it plainly. Don't
> tell it well. Men who tell it well are lying.

Flag: `a2_witness` = `cenwulf` / `ealhstan` / `eydis` / `self`.

#### 7.5.3 The ring (beat 3)

Every route ends with the ring (item `boar_ring`) and `a2_ring_how` set. Then, in Examine mode:
the inside of the band carries the inscription (card *OSRIC MEC AH*; Wynstan reads it if you have
not learned letters in B4: "'Osric owns me.' Even his jewellery is vain."), and the boar's snout
carries the nick (card *The nicked boar*). Dragging *The nicked boar* onto *Eadwulf's true seal* or
onto the charter makes the deduction **D: Osric's ring sealed the charter** (Wynstan: "He signed it.
He signed it with his own hand and never thought anyone would look.").

**Route A: Horn and Hold at the St Stephen's feast (`a2_ring_how = "drinking"`).**

| Step | Time | What happens |
|---|---|---|
| Challenge | 15 s | At the feast, you challenge Osric before the hall: a ring against your best piece (the pilgrim badge, Thor's hammer or your sword). Osric accepts lightly if `a2_played_along` ("Gladly, nephew. I've drunk Danes under tables."). If `a2_pushed_osric`, he refuses unless Crown ≥ Trusted, when the King says "Surely Haldwick won't refuse a Christmas cup?" and he must. If refused, this route closes (bribe or Pax remain) |
| Tell | 20 s | Examine Osric's horn as the horn-bearer fills it: its ale is pale, a straw colour beside yours. Card *Watered ale*. Leofrun's letter warns you of it if `sq_letters_agent` |
| Three rounds | 3 × 6 s + toasts = 35 s | Horn and Hold (3.3). If you swapped horns during the second toast (a timing prompt while Osric raises his to the King), Osric drinks your strong ale from round 2 and his sway grows; otherwise he does not tire and you must win on skill alone (Normal: still winnable) |
| Stake | 10 s | Osric, flushed, twists the ring off and drops it in your horn. "Christmas," he says. "I'm generous at Christmas." |

Fail-forward: fail two contests and Osric wins your stake, laughing; he washes his hands at the
laver by the door after, too drunk to be careful, and you palm the ring there (one prompt). The
ring is held; Osric's R1 rebuttal gains "My nephew robbed me in my cups" (favour −5 unless R1 is
answered strongly).

**Route B: The Pax at the Mass of St John (`a2_ring_how = "pickpocket"`; needs `a2_baptized_true`
or `a2_baptized_false`).** The kiss of peace passes along the front rank of the nobility; you
stand beside Osric because you are his kin. The Pax mini-game (3.3): three beats as Osric's eye
goes to the altar; he turns the ring on his finger when the bishop looks at him. Private thought,
on screen: `{IF a2_baptized_false}` "Forgive me, Odin. It's only a church." `{IF
a2_baptized_true}` "Forgive me, Lord. He'd have hanged me for less." Two misses end the Pax
without the ring (Osric only frowns; no alarm); the bribe remains. Time ~80 s (walk to your place
20 s, Mass compressed by a cut 20 s, the Pax 25 s, leave 15 s).

**Route C: The bribe (`a2_ring_how = "bribe"`).** Osric takes the ring off to wash at the
guest-hall laver every dawn; the towel-boy stands next to it.

| If | Who | Price | Notes |
|---|---|---|---|
| `a2_bassa_alive` and not `a2_bassa_fled` | Bassa (Cynewald dismissed him to the laundry rather than draw notice) | free | "I owe you a life. I'd rather owe you a ring." He swaps the ring for a brass one from the smith that you pay for (10 silver) |
| otherwise | Tidwine the groom (`tidwine_groom`) | 25 silver (world-and-hubs 3.4 economy; or any item worth 25; Beornoth lends it if `sq_wager_won`: "Pay me back in Danish heads.") | Tidwine wants the decoy too |

**The decoy.** Buy a brass boar ring from the smith (10 silver, `brass_boar_ring`) and the
servant leaves it on the laver: Osric does not miss his ring until the Witan, where he reaches for
it and finds brass (`+5` favour: the gallery laughs). Without the decoy, Osric notices the same
morning; he is ready at the Witan (R1 gains "a ring stolen from me two days ago, as I told the
reeve", favour −5 unless R1 is answered strongly).

Time ~80 s (find the servant 20 s, the talk and the price ~40 s, smith 20 s).

#### 7.5.4 The charter (beat 4)

**Route 1: the theft (no item `charter`).** The night of Day 2. Osric, Leofrun and most of the
household keep the vigil of the Holy Innocents in the minster. The guest-hall holds Osric's
guards and the sleeping servants. Layout and routes in 7.3.

| Element | Rule |
|---|---|
| Guards | 4 (`a2_played_along`) or 6 (`a2_pushed_osric`, `a2_osric_warned`, or `sq_letters_betrayed`). Saxon `osric_spearman` (vision cone 90°, 14 m lit / 7 m dark; one lantern each) |
| Hound | sleeps in the kennel; wakes to noise within 8 m; barks after 3 s of seeing you; a thrown bone (kitchen midden) sends it to the far corner for 40 s |
| The watcher | if Crown ≤ Distrusted: a King's man follows you from your lodging; lose him in the market crowd (Tail rules in reverse: break his line of sight for 10 s) |
| Townsman | if Folk ≤ Distrusted: a townsman reports you at the yard gate (G1 is Alert from the start) |
| Takedowns | non-lethal (choke, 3 s) or lethal (seax, 1 s). A **body** or a missing man found by a patrol raises the alarm. Any lethal takedown sets `a2_theft_bloody`: at the Witan, Osric's R1 gains "my servant murdered in the night to plant this" (one strong answer becomes weak) |
| Alarm | full alarm: the guards search, the gate is shut; reach the west wicket and get out (the chase is 20 s); being caught = retry from CP9.2 (never a game over). Escaping after an alarm sets nothing worse than a Witan bark ("Someone was in my rooms, lord.") |
| Leofrun | if `sq_letters_agent`: her letter names the candle-stand key and the bower door, and at the vigil she asks Cynewald to fetch her a cloak, which takes him out of the hall (no key K1; the hearth is empty) |

On the way out, the **west wicket**: the bar slides without a sound. Examine: Place card *The
greased bar* ("Fresh tallow on an old bar. Somebody wants this door to open quietly. Soon.").
It means nothing to the Witan and everything in Ch 10.

**Route 2: the defence (item `charter`).** Wynstan keeps the charter in the scriptorium armarium.
Cynewald hires three knives to burn it. The night of Day 2 (Day 1 if `a2_osric_warned`; Leofrun's
letter warns you which night and that they will come "over the cloister roof" if
`sq_letters_agent`).

| Element | Rule |
|---|---|
| Set-up | 30 s before they come: put out the lamp (the room goes dark: their lanterns are then the only light, and they become easy to see while you are not), place Wynstan (behind the armarium or in the church doorway), bar or leave open the church door |
| Knives | 3 `hired_knife`, each with a lantern; 1 and 2 drop from the cloister roof; 3 comes through the herb-garth gate. They split up to search. On Hard, a fourth waits in the cloister |
| Goal | take them down before any reaches the armarium. One that reaches it smashes the lamp oil on the press: 8 s to smother it (prompt), else retry from CP9.2 |
| Non-lethal | if at least one knife is taken alive (choke takedown), he talks: "Cynewald. The steward. Paid in boar-pennies. Said burn the box and nothing else." Flag `a2_thief_confessed`, card *The thief's confession* (R3 strong, and +5 to the last word) |
| Cynewald | unless `a2_poison_accused_early` (the King's men watch him), Cynewald stands at the garth gate with the third lantern and runs when the second knife falls. Examine his dropped lantern: card *Cynewald's lantern* (the last word +5) |
| Wynstan | if found by a knife he shouts; that knife turns on him (save him within 6 s or retry). He has one line after: "I hid behind the Gospels. I think they'd approve." |

Both routes take the same time (3.3 min × 1.2 = 4.0) and both end with the charter in the slot.

#### 7.5.5 The Witan (beat 7)

**Witan favour** (3.6) is a 0–100 meter shown as nodding or turning heads on the benches. It
never fails. It sets `a2_case_strength` and the Crown reward.

**Starting favour:**

| Factor | Change |
|---|---|
| Base | 40 |
| Crown tier | Sworn +25, Honoured +20, Trusted +10, Neutral 0, Distrusted −10, Hostile or worse −20 |
| Ch 6 claim | `a2_claimed_aldric` with `a2_identity_backed` +5; `a2_honest_with_eadric` +5; `a2_claimed_ulfr` −5 |
| Ashby | `ch5_named_hrolf` +5 (the King already heard it from you) |
| Witness | strong (Cenwulf, sobered Ealhstan, Eydis) 0; shaky (threatened Ealhstan) −5; yourself alone −10 (+5 back if you hold *The bathhouse: Osric's face*) |

**Step 1: Present (I, ~1 min).** The player puts the three proofs on the lectern one at a time.
Each proof answers one question and raises the next. A proof that answers the question the last
one raised is a **link** (+10). A proof that does not is a **gap** (−5; a thegn mutters).

| Proof | It proves | It raises |
|---|---|---|
| **Charter** | a grant of Haldwick to Osric, dated a week before the raid | "Who sealed it?" → answered by the **Ring** |
| **Ring** | the seal was pressed with Osric's own ring (needs the deduction for full effect; without it Wynstan explains it aloud, still a link) | "A seal shows a hand, not a heart. Who says he knew?" → answered by the **Witness** |
| **Witness** | the betrayal, told by a person | "Words. Where is it written?" → answered by the **Charter** |

So Charter → Ring → Witness, Ring → Witness → Charter and Witness → Charter → Ring each give two
links (+20). Any other order gives one link and one gap (+5). The tablet shows the question each
proof raises as it is placed, so a player who reads it will see the answer.

**Step 2: The witness speaks (D, ~50 s).** The lines from 7.5.2 are given in full before the
Witan, with one more line each:

> **CENWULF:** *(to Osric)* You came to the burial, lord. You stood at the back. You didn't throw
> any earth.
>
> **EALHSTAN (sobered):** *(holding up his hands)* These wrote it. I'd cut them off if it would
> unwrite it.
>
> **EYDIS:** (N; you translate, and the translation choice is True only: the court has Beornoth in
> it) At Ashby, Hrolf's wing stepped back together, with no horn. They had been told. Somebody told
> them. *(she looks at Osric)* I don't know you, lord. But somebody paid Hrolf to want my brother
> dead, and it wasn't a Dane.
>
> **YOURSELF:** I was eight. I saw a hand lift the postern bar, and the ring on it. I saw it again
> this summer in a bathhouse in Jorvik, and I saw the face above it. *(if `heard_finish_it`)* And I
> heard him say "finish what we began."

**Step 3: Osric's rebuttals (I, 3 × 40 s).** Osric speaks to the Witan, not to you, warm and
reasonable. For each rebuttal the player plays one card (or two where noted) from the tablet.
**Strong** +10, **weak** +5, **wrong** −10 (the card does not answer him, and he smiles). A timer
is not used; Wynstan whispers a hint after 30 s on Story and Normal.

| Rebuttal | Osric says | Strong answers | Weak answers | Changes |
|---|---|---|---|---|
| **R1 Forgery** | "A parchment found in a Dane's shirt, among stolen things. Any clerk with a knife and a candle can cut a seal." | deduction *Osric's ring sealed the charter*; Ealhstan (sobered) "I held the wax"; *From your own chest* (theft route: "Then it's your forgery, lord. I took it out of your chest two nights ago.") | *Eadwulf's true seal* alone; Wynstan's word that he found it at St Cuthred's | `a2_theft_bloody`: one strong answer of your choice counts weak. Decoy missing: "a ring stolen from me two days ago" (needs a strong answer or −5). Drinking fail-forward: "robbed me in my cups" (same) |
| **R2 The boar** | "The boar is my father's sign. My brother wore it. My cousins wear it. Half the thegns of Haldwick have a boar on their belts." | *OSRIC MEC AH* (Wynstan reads it aloud to the Witan; the hall goes quiet); Cenwulf "I buried Eadwulf's ring on his hand" | *The nicked boar* alone | `a2_osric_warned` (prepared): "And the letters? Scratched last week by a smith my nephew paid." Now a strong answer needs **two** cards (*OSRIC MEC AH* + Cenwulf, or + the deduction, or + *The changed watch*); one is weak. *The changed watch* (SQ-R1, `sq_watch_protected`; side-content 11.1): Leodred at the back of the hall, "He moved me off the postern that night. Him. With that ring on his hand." counts as one strong card here |
| **R3 Hrolf's creature** | "And who brings this? A man raised by the Danes who killed my brother. Who stood in Hrolf's army this year. The Danes would pay well to see Wessex hang its loyal men." | Beornoth stands (needs Crown ≥ Trusted or `sq_wager_won`): "I stood next to him at Ashby. Hrolf's wing stepped back and left him to die. Hrolf's creature, is it?"; Eydis (as witness); Cuthwine (`ch5_spared_scout`): "He had my life at Ashby and gave it back"; *The thief's confession* | Beornoth when he does not trust you yet ("He fought well. That's all I'll swear to."); *Hrolf's wing stepped back* card alone | `a2_claimed_ulfr`: Osric adds "He told this King himself he is Sigtrygg's son." Strong now needs **two** answers; one is weak. Eydis as witness without Crown ≥ Trusted: R3 gains "He brings a Danish raider into the council" (Beornoth's or Cuthwine's answer still strong) |

`a2_played_along`: Osric underestimates you and fumbles one rebuttal (the first one the player
answers strongly gets an extra +5: "He hesitates. For the first time.").

**Step 4: The last word (D, ~25 s).** If the player holds a poison card, they may play it now
against Osric's household:

> **PLAYER:** Then answer one more thing, lord. Why did your steward buy wolfsbane from a herb-wife
> in Tanners' lane, two days after your ships came in?

| Card | Effect |
|---|---|
| *Wolfsbane: the steward*, kept for the Witan (`NOT a2_poison_accused_early`) | **+10**, and Cynewald is seized in the gallery by the King's men (`a2_cynewald_hanged`: he hangs on 30 December; he is gone from Ch 10) |
| *Wolfsbane: the steward*, already accused in Ch 7 | +5 (the Witan has heard it) |
| *Wolfsbane: a cold trail* | +0; Osric: "A herb-wife's gossip. Shall we hear from the alewives next?" |
| *The thief's confession* or *Cynewald's lantern* held as well | +5 more (max one) |
| The decoy discovered (bribe route with the brass ring) | +5 (this happens on its own when Osric reaches for his ring) |

**Result.** Favour is clamped to 0–100.

| Favour | `a2_case_strength` | Crown | What the Witan does |
|---|---|---|---|
| < 50 | 0 | +0 | the benches are split; Wighelm and Sigeweard back Osric openly |
| 50–69 | 1 | +3 | most benches lean your way; Sigeweard wavers |
| 70–89 | 2 | +6 | the Witan is with you; Wighelm alone speaks for Osric |
| ≥ 90 | 3 | +10 | Wighelm himself turns away from Osric |

(Crown rewards were +0/+5/+10/+15 in v1; story bible C14 lowers them so that a strong case is no longer a
near-certain step to Crown Sworn.)

**However the case goes, Osric demands the judgment of God** (canon): a guilty verdict at any
strength would end him, and he gambles on his champion. At strength 3 he is desperate; at 0 he is
contemptuous. The demand line changes; the outcome does not.

**Worked example (typical player):** Crown Trusted (+10), backed Aldric (+5), Cenwulf (0), order
Charter → Ring → Witness (+20), R1 deduction (+10), R2 inscription (+10), R3 Beornoth weak (+5),
poison steward kept (+10): 40 + 10 + 5 + 20 + 10 + 10 + 5 + 10 = **110 → 100**, strength 3. A
player who did little in Act II: Crown Neutral, Ulfr (−5), self alone (−10), one link (+5), weak,
wrong, weak (+5 −10 +5), cold trail (0) = **30**, strength 0. Both reach the trial.

### 7.6 Encounters

**`enc_ch09_guest_hall` (stealth, theft route)** and **`enc_ch09_scriptorium` (reverse stealth,
defence route)**: rules in 7.5.4.

| Item | Guest-hall | Scriptorium |
|---|---|---|
| Enemies (Normal) | 4 or 6 `osric_spearman`, 1 hound | 3 `hired_knife` with lanterns |
| Story | 3 or 4 guards, hound sleeps through noise, guard cones 70° | 2 knives, they search slowly, Wynstan cannot be found |
| Hard | 6 or 7 guards, no bluff, second hound | 4 knives, one stays in the cloister to watch |
| Time | 3.3 min first clean try × 1.2 = 4.0 | 3.3 min × 1.2 = 4.0 |

**`enc_ch09_waldric` — Boss: Waldric the Frank (`waldric_frank`)**

| Item | Value |
|---|---|
| Arena | the lists: 24 × 16 m inside hazel rods, packed snow (normal footing), two braziers (knock him into one: 4 s burn, once per phase). The crowd stands outside the rods; crossing the rods = forfeit warning (the camera pulls you back; no penalty) |
| Who fights | the accuser fights for himself (Wynstan: "Under Frankish law the accuser may stand for himself. Under any law, I wish you wouldn't."). No companions |
| Phase 1: the wall of iron | sword and kite-shaped shield (integrity 240). He parries ~70% of light attacks from the front and ripostes. **Answer:** heavy attacks, guard-break kicks and Shield-Breaker (skill) wear the shield; circling to his left (his shield side is slow to turn) opens his back for 1.5 s after his overhead. When the shield breaks, **the marshal** (Ealdorman Sigeweard with the staff) halts the fight: 10 s pause, a drink of water, **mid-boss checkpoint CP9.5** |
| Phase 2: the long sword | he takes a two-handed long sword (reach 2.4 m). Three-hit combos (sweep, sweep, overhead) that he must finish; after each combo he **tires** (2.5 s open stance, breath visible in the cold). At 40% health he adds a charge across the lists (dodge sideways; he hits the hazel rods and staggers). Ends at health < 10%: he goes to one knee and drives the sword into the snow |
| Damage scaling | Story: −40% damage, parry 50%, tire window 4 s; Normal as written; Hard: +20% damage, parry 85%, combos of four, no marshal pause (the checkpoint still saves) |
| Time | boss 5 min first try × 1.4 = 7 (budget 2.2) |
| Faction and choice effects | **Blessing:** `a2_baptized_true` or `a2_baptized_false`: the bishop blesses your sword (Relic trinkets +10% this fight); `a2_baptism_refused`: the bishop refuses; Wynstan blesses you anyway if `trust.wynstan` ≥ 2 (same bonus) — "God can overrule a bishop. I've read about it." **Beornoth's shield:** `sq_wager_won`: he lends you his bull-hide shield (+60 shield integrity). **Folk Trusted+:** the crowd cheers your hits (+10% stamina regeneration while you are winning an exchange). **Army Honoured+ or Kin Honoured+:** a Danish hostage at the rods shouts Waldric's tell in Norse once per phase. **`a2_yard_test_won`:** Beornoth calls "Third touch!" when Waldric's riposte is coming |
| Failure | death → retry from CP9.4 (phase 1) or CP9.5 (phase 2); retries never cost more than ~3 minutes |

### 7.7 Choices

| Id | Choice | Options | Immediate effects | Long-term consequences |
|---|---|---|---|---|
| C9.1 | **The witness** | Cenwulf / Ealhstan / Eydis / yourself (7.5.2) | `a2_witness`; Eydis: `Kin +5` (you trusted her before Saxons), `bond.eydis +1` | Epilogue (who testified); Ealhstan threatened drinks himself to death in 884 (canon); Eydis's hint about ships is remembered in Ch 10 ("Upriver. She said upriver.") |
| C9.2 | **The ring route** | drinking / Pax / bribe | `a2_ring_how`; Pax: `Church −3` if `a2_baptized_true` (Wynstan knows: "At the *Pax*?"), none otherwise; bribe with Tidwine: −25 silver; drinking win: `Army +2` (the story reaches the hostages) | Ch 12: you show the ring to Sigtrygg (`a2_ring_how` gives one line: "You stole it at Mass? You *are* my son."/"You drank him under the table? Better."/"You paid a groom? Sensible. Boring."); Tidwine appears in Act IV as a groom at Haldwick who knows you |
| C9.3 | **Guards: kill or choke** (theft route) | non-lethal / lethal | lethal: `a2_theft_bloody` | Witan R1; the Leofrun route in Ch 10: one of Osric's men says "You killed Wulfric in the yard. He had children." |
| C9.4 | **The order of proof** | six orders | favour ±, see 7.5.5 | `a2_case_strength` |
| C9.5 | **The last word** | play the poison card / hold it | as 7.5.5 | `a2_cynewald_hanged` |
| C9.6 | **Waldric yields** (key) | **Spare him** / **Kill him** | spare: `Folk +3`, `Church +5`, `Name +1`, `a2_waldric_spared`; kill: `Army +3`, `Name −1` | spare: in Ch 10 Waldric fights beside you at the hall door (Line Strength +10) and on the King's route; his line at the yield adds a card *Danish silver* (Ch 10 aftermath reads it: Eadric "Danish silver for a Frankish sword. Osric's purse is very international."). Kill: the bishop's look; Wynstan says nothing for the rest of the chapter. `a2_champion_beaten` is set either way |

**C9.6 lines.**

> **WALDRIC:** *(one knee in the snow, the long sword upright in front of him like a cross; Frankish
> accent, clipped)* Enough. I yield. Your God has spoken. Mine is less talkative.
>
> `▶` "Then live." (spare) / (Kill him.)
>
> **WALDRIC:** *(spared, quietly, as the marshal reaches him)* A word, since you were generous. He paid
> me in Danish silver. New coin. Not Saxon. *(he looks toward the gallery, where Osric is not
> applauding)* I thought you should know whose money is betting against you.
>
> *(Killed.)* **BEORNOTH:** *(after a long moment)* Well. God spoke. *(beat)* Loudly.

### 7.8 Dialogue scenes

| Id | Participants | Lines | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch09_board` | Wynstan, player | 14 | 0 | new; case-mode tutorial |
| `dlg_ch09_witness_cenwulf` / `_ealhstan` / `_eydis` / `_self` | witness, player (Wynstan in `_self`) | 8–10 each | C9.1 confirm | new |
| `dlg_ch09_feast_challenge` | Osric, Eadric, player | 10 | challenge stake | new (drinking route) |
| `dlg_ch09_bribe_bassa` / `_tidwine` | Bassa or Tidwine, player | 8 | price, decoy | new |
| `dlg_ch09_thief` | hired knife, player | 4 | spare/finish | new (defence route) |
| `dlg_ch09_witan` | Eadric, Osric, Aethelhard, Wighelm, Sigeweard, Wynstan, Beornoth, witness, player | ~40 | order, 3 rebuttals, last word | new; the heart of the chapter |
| `dlg_ch09_yield` | Waldric, Beornoth, player | 6 | C9.6 | new |
| `dlg_ch09_horns` | Eadric, Osric, Beornoth, player | 12 | 1 small | new |

**`dlg_ch09_witan`, opening and Osric's demand (key lines).**

> **EADRIC:** *(to the benches)* We are here because a man I took into my hall as a prisoner says
> that a man I took into my hall as a friend bought his father's death. One of them is lying to me
> at Christmas. I find I mind that more than I expected.
>
> **EADRIC:** *(to the player)* Make your case. Make it short. Bishop Aethelhard has a Mass at noon
> and he will not wait for murder.
>
> *(… the case is made …)*
>
> **OSRIC:** *(rising, open-handed, sorrowful)* My lords. My King. I have listened to my brother's
> son — if he is my brother's son — accuse me of my brother's death with a scrap of parchment, a ring
> and a story. I won't insult this council by arguing with a story. *(beat)* I'll do what the
> Franks do, who are Christian men and wiser in law than we are, when a man's honour is beyond
> words. I ask for the judgment of God.
>
> `{IF a2_case_strength = 3}` **OSRIC:** *(quieter, only for the King)* You have already decided,
> lord. Then let God undecide it.
>
> `{IF a2_case_strength = 0}` **OSRIC:** *(amused)* Though I see half my lords don't think God need
> trouble Himself.
>
> **WIGHELM:** That is Frankish law, not ours.
>
> **WYNSTAN:** *(low, to the player)* The Franks settle lawsuits by hitting each other. It saves on
> parchment.
>
> **EADRIC:** *(a long silence)* The law of Wessex does not know this custom. The law of the Franks
> does, and this Witan is split, and I will not have it said in Haldwick that I hanged an ealdorman
> while my own council argued. *(beat)* God may speak in the courtyard. Then I will speak after Him.

**`dlg_ch09_horns`, key lines.**

> *(Eadric stands to give judgment. The first horn sounds from the east wall. Then a second. Every head
> turns. On Eorlsdun, three miles away, a beacon is burning.)*
>
> **CEOLBERHT (from the wall):** Fire on Eorlsdun, lord! The beacon's lit!
>
> **EADRIC:** *(already moving)* Beornoth, my horse. Forty riders. *(to the court)* The verdict will
> wait for Twelfth Night, when I am back in my own hall. *(to his reeve)* The Ealdorman of Haldwick
> stays in the guest-hall under guard until then. Every door.
>
> **OSRIC:** *(bowing, entirely calm)* Of course, lord. I wouldn't dream of leaving.
>
> `{IF a2_eydis_witness AND a2_witness = "eydis"}` **PLAYER (thought):** Upriver. She said Hrolf
> moved his ships upriver.
>
> *(On the wall, with Beornoth, watching the riders' torches stream away north-east.)*
>
> **BEORNOTH:** That's a lot of the King's best going to look at a bonfire.
>
> `▶` "You think it's false?" / "Then we watch the walls." / (Say nothing.)
>
> **BEORNOTH:** *(to "false")* I think beacons don't light themselves at Christmas. *(to "walls")* Aye.
> We'll watch the walls. *(to silence)* That's twice you've done that. I'm getting fond of it.
>
> *(Below, at the East Gate, Ceolberht is counting the riders out under his breath, marking each one
> on a stick with his knife.)*

### 7.9 Cutscenes

| Id | Length | Type | Shot-by-shot | Key line |
|---|---|---|---|---|
| `cs_ch09_witan_opens` | 60 s | Timeline | 1. Snow falling past the Witan hall's open doors; thegns stamping in (10 s). 2. The horseshoe of benches; Wighelm and Sigeweard taking their places (10 s). 3. Eadric sits; the bishop beside him (8 s). 4. The doors again: Osric enters in green, alone, smiling at friends (12 s). 5. Behind him, filling the doorway, Waldric the Frank in mail, who does not come in (10 s). 6. The player at the lectern, Wynstan with the tablet at his elbow (10 s). | **OSRIC:** *(passing the player)* Merry Christmas, nephew. |
| `cs_ch09_judgment_of_god` | 60 s | Timeline | 1. Eadric's line ends; silence (6 s). 2. Servants run hazel rods out into the courtyard snow (12 s). 3. Waldric strips his cloak; a squire hands him the kite shield (10 s). 4. The bishop blesses (or refuses to bless) the player's sword; Wynstan's variant (12 s). 5. Leofrun in the gallery, her hands knotted around the carved dog (8 s). 6. The marshal's staff comes down (12 s). | **SIGEWEARD (marshal):** Let God show the right. Begin. |
| `cs_ch09_horns` | 60 s | Timeline | 1. Eadric rises in the courtyard for the verdict (8 s). 2. A horn from the east wall; heads turn (6 s). 3. Wide from the wall: the Eorlsdun beacon burning on the dark hill (10 s). 4. Riders mounting in the stable-yard, torches (12 s). 5. The reeve's men closing round Osric, who offers his wrists, smiling (12 s). 6. The East Gate opening, riders streaming out (12 s). | **EADRIC:** The verdict will wait for Twelfth Night. |
| `cs_ch09_too_calm` | 60 s | Timeline | 1. Night; the guest-hall under guard, two spearmen at each door (10 s). 2. Upstairs window: Osric playing tafl alone by candle, moving both sides (14 s). 3. Close-up: he takes a white piece with a black one (8 s). 4. Leofrun at the bower window across the yard, watching her guardian (10 s). 5. Ceolberht on the gate tower, tally stick in hand, looking toward the guest-hall (10 s). 6. Card: "Twelfth Night. Eight days later." (8 s). | none |

Total K: 4 × 60 s = 4 min.

### 7.10 Side content and companion moments

No new side content (budget: Ch 9 keeps momentum). The hub stays open from beat 1 until the
Witan door (beat 5); a reminder at the door lists open quests that will close or change:

| Quest | What happens at the Witan door |
|---|---|
| SQ7 The Bishop's Relic | closes (outcome as it stands; if unfinished, the relic stays lost) |
| SQ8 The Thegn's Wager | closes; `sq_wager_won` only if finished and won |
| SQ9 The Danish Hostages | closes; unfinished counts as `sq_hostages_ignored` (canon flag; Bersi spies in Ch 11) |
| SQ10 Letters for Leofrun | **stays open** for one last meeting at the Twelfth Night feast (Ch 10 beat 1, 2 min; counted inside SQ10's 20) |
| SQ11 The Hermit Priest | closes; if unfinished, Ealhstan cannot be the witness |
| SQ12 The Border Court | closes |
| B1–B4 | close (B4 memories found so far still feed Letters for Leofrun) |

**Companion moments.** Wynstan's tablet scene and his Frankish-law line; Beornoth standing up at
R3 (if he trusts you) and on the wall; the witness's walk to court with you (Cenwulf: "Don't let
me limp in front of him." Eydis: "If they stare at me I'll stare back. I'm better at it.");
Leofrun's face in the gallery during the trial; if `sq_letters_agent`, a note pushed under your
door that night: "I watched you fight. I don't know what I believe any more. L."

### 7.11 Failure states and retries

| Moment | Failure | Result |
|---|---|---|
| Drinking contest | lose twice | fail-forward: you palm the ring at the laver; R1 gains "robbed me in my cups" |
| Pax | two misses | the route ends; bribe remains (the Day 2 night waits for the ring) |
| Bribe | not enough silver | Beornoth lends it if `sq_wager_won`; otherwise Tidwine accepts any item worth 40 (inventory picker); otherwise Wynstan gives you the minster's alms purse ("God will understand. The cellarer won't.") — the critical path never locks |
| Theft | caught | retry from CP9.2 |
| Defence | a knife fires the armarium and you fail to smother it, or a knife kills Wynstan | retry from CP9.2 |
| Witan | low favour | no failure: `a2_case_strength` 0 and the trial still happens |
| Waldric | death | retry from CP9.4 or CP9.5 |

### 7.12 Accessibility

- Tablet case mode reads every card aloud on request; the "question each proof raises" line is
  always visible; on Story, Wynstan offers the best order outright after 20 s.
- Rebuttals have no timer. Cards that are strong are marked with a small seal on Story.
- Horn and Hold and the Pax: "assisted" option (one press per round or beat). Swapping horns is a
  hold prompt with a long window.
- Stealth: a "visible vision cones" option; the hound's wake radius shown as a ring.
- Boss: Waldric's tells have sound cues (scrape of the shield rim, the long sword's whistle) and a
  screen-edge flash; the "tired" window is shown by his breath cloud and a ring around his feet.

### 7.13 Reactivity

1. **Which proofs you start with:** `searched_archive` + item `charter` decides defence vs theft.
2. **The witness:** `cenwulf_freed`/`_bought`, `sq_hermit_sobered`/`_threatened`, `a2_eydis_witness`, Crown tier.
3. **Guards in the guest-hall:** `a2_played_along` 4, `a2_pushed_osric` / `a2_osric_warned` / `sq_letters_betrayed` 6.
4. **The drinking challenge:** `a2_played_along` (accepts), `a2_pushed_osric` (refuses unless Crown Trusted+).
5. **The Pax:** only with `a2_baptized_true` / `a2_baptized_false`; different private thought for each.
6. **The bribe:** Bassa if `a2_bassa_alive` and not `a2_bassa_fled`, otherwise Tidwine.
7. **The thieves' night:** a night earlier with `a2_osric_warned`; Cynewald absent with `a2_poison_accused_early`.
8. **Witan favour:** Crown tier, `a2_claimed_*`, `a2_honest_with_eadric`, `a2_identity_backed`, `ch5_named_hrolf`, `ch5_spared_scout`, `sq_wager_won`, `a2_poison_trail`, `a2_poison_accused_early`, `a2_theft_bloody`, `knows_osric_traitor`, `heard_finish_it`.
9. **The boss:** blessing by baptism flag and `trust.wynstan`; Beornoth's shield (`sq_wager_won`); crowd (Folk); Norse shouts (Army/Kin); "Third touch!" (`a2_yard_test_won`).
10. **Leofrun's help** (`sq_letters_agent`) in every route; her note that night.

---

## 8. Chapter 10: Twelfth Night

### 8.1 Header

| Item | Value |
|---|---|
| Chapter | **10. Twelfth Night** (Act II finale) |
| When | The night of 5–6 January 884, the vigil of the Epiphany. Hard frost, a clear sky, the river half-frozen at the edges. The feast from dusk; the verdict at midnight; the attack at midnight; dawn at about 08:00. |
| Location ids | `cyneburh` in state `cyneburh_christmas` (beat 1) then `cyneburh_burning`: `cyneburh_kings_hall`, `cyneburh_courtyard`, `cyneburh_south_gate`; King route `cyneburh_buttery` (and cellar), `cyneburh_bower`; Leofrun route `cyneburh_guest_hall`, `cyneburh_tanners_lane`, `cyneburh_water_gate`; Wynstan route `cyneburh_market`, `cyneburh_minster`; `cyneburh_hostages_house` (Eydis, if captured); the riverbank below the water-gate at dawn |
| Critical path | **26 min** (E 2, C 10, S 0, W 3, D 4, K 5, I 2) |
| Optional unlocked | **0 min.** The last SQ10 meeting (2 min) can be taken at the feast; it is counted in SQ10. |
| Intensity | **5 (peak).** The Act break follows (into the Fen hub, Ch 11). |
| Checkpoints | CP10.1 the feast; CP10.2 the hall door; CP10.3 the three fires (the choice); CP10.4 route, after the second fight; CP10.5 route, before the last fight; CP10.6 dawn |
| Companions | Beornoth (the door; then the King route, or another route if `sq_wager_won`); Waldric if `a2_waldric_spared`; a route companion (8.5) |

### 8.2 Player goals and story purpose

**Player goals:** "Twelfth Night: the verdict." → "Hold the hall door." → (choice) "Reach the
King." / "Reach Leofrun." / "Reach Wynstan and the monks." → "Get them out." → "Dawn."

**Story purpose.**
- The Act II finale: everything the hero built in Wessex burns in one night, and he can carry
  only one person out of it. The choice is about who he is: the King's man, his sister's brother,
  or the friend who taught him to read.
- **Twist 4:** Osric sold the gate watch, the same trick as Haldwick. Every route reveals it in a
  different way (8.4 beat 9), so every player learns it (`a2_knows_gate_leak`).
- Osric escapes on every route (canon), taking Leofrun if she was not saved.
- Close the Eydis thread for Act II (a captured Eydis escapes and spares you: `a2_eydis_escaped`).
- Hand over to Act III: Wessex is almost lost; the King goes west into the frozen Fens.

**What the player learns.** The beacon on Eorlsdun was a rehearsal: Hrolf timed how fast the King
rides out and how many he takes. The gate-captain Ceolberht was paid by Cynewald. The watch was
changed early on an order bearing a seal the King never gave. Osric's last line to you.

### 8.3 Level layout

The burning burh is the hub map with the `cyneburh_burning` layer: fire volumes, fallen
wreckage and invisible walls of smoke close every street that is not part of the chosen route,
so each route is a linear path through a familiar place (players recognise where they are, which
is the point). Every route is about 300 m long.

```
                                   N
                      ~~~~~~~~~~ RIVER ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
          [WATER-GATE + JETTIES] (L final: Osric's boat)
                 ^  L4 fire wall / sluice puzzle
     [TANNERS' LANE] L3                                       [BOWER + STAIR] (K final)
                 ^                                                  ^  K3 bower yard
     [GUEST-HALL] L2  [WEST WICKET]                                 |
                 ^                                         [CELLAR] K2 + beam puzzle
     [COURTYARD] L1 <------- [KING'S HALL: the door, beat 4] -----> [BUTTERY] K1
                                        |
                                        v  W1
                               [MARKET SQUARE]  (South Gate: raiders still pouring in)
                                        v  W2
                               [MINSTER GATE]
                                        v  W3 cloister
                            [CHAPEL: monks barricaded] (W final) + bell tower / drain puzzle
```

| # | Area | Size | Landmarks | Content |
|---|---|---|---|---|
| 1 | `cyneburh_kings_hall` at the feast | 40 × 12 m | the Twelfth Night bean-cake; holly over the high table; Osric between two guards | beat 1 (CP10.1) |
| 2 | The hall door and its porch | door 3 m wide; porch 6 × 4 m; the courtyard beyond | the hall's carved door-posts; the courtyard braziers knocked over | beat 4 (CP10.2) |
| 3 | The hall steps | 10 m wide | the view: three fires (bower, water-gate, minster) | beat 5 (CP10.3) |
| 4–7 | Route areas (8.5) | ~300 m per route | see each route | beats 6–7 (CP10.4, CP10.5) |
| 8 | Riverbank below the water-gate, dawn | 80 × 30 m | punts and two ships drawn up; the burning burh behind | beat 9 (CP10.6) |

### 8.4 Beat sheet

| # | Beat | Type | What happens | Min | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The Twelfth Night feast (`dlg_ch10_feast`) | E 2, D 1 | Eadric is back from Eorlsdun ("a burned-out fire and hoofprints going east"). Walk the hall: Leofrun, Wynstan (leaving for the midnight office), Beornoth, Wilfrith, the bean-cake king. Osric under guard at the end of the high table. Optional: the last SQ10 meeting | 3 | `PlayerController`, `DialogueRunner`, `BarkSystem` | free roam in the hall and courtyard ~2 min (4 talk spots 10–20 s each plus walking); ~150 words of key talk (1 min) |
| 2 | The verdict (`cs_ch10_verdict`) | K 1 | At midnight Eadric rises: "Osric of Haldwick..." The watch-fire on the South Gate goes dark; the minster hymn stops | 1 | `CutscenePlayer` | 60 s |
| 3 | The gates are open (`cs_ch10_gates`) | K 1 | The South Gate stands open; raiders pour in; fire arrows on the hall roof; Osric's disguised servers cut down his guards; Osric takes Leofrun out of the side door; huscarls drag the King east to his bower | 1 | `CutscenePlayer` | 60 s |
| 4 | Hold the hall door (`enc_ch10_door`) | W 3 | You, Beornoth and the thegns lock shields in the doorway while the women and servants get out through the buttery | 3 | `ShieldWallDirector` | doorway wall 2.5 min × 1.2 = 3 |
| 5 | Three fires (`cs_ch10_three_fires`, key choice C10.1) | K 0.5, D 0.5 | On the hall steps: the bower burning, the water-gate burning, the minster bell ringing wildly. Hrolf in the South Gate. **Choose one** | 1 | `CutscenePlayer`, `DialogueRunner` | 30 s cutscene; key choice 30 s |
| 6 | Through the burning burh (route) | C 6, I 2 | Three fights and one fire puzzle on the chosen route; the Eydis moment if she was captured | 8 | `CombatDirector`, `InvestigationBoard`-free puzzle (world interaction), `FactionService` | 3 skirmishes × 1.6 × 1.25 = 6; route puzzle 2 min |
| 7 | Reach them (route final) | C 4 | The large fight at the bower stair, the jetty, or the chapel doors | 4 | `CombatDirector` | large skirmish 3.2 × 1.25 = 4 |
| 8 | The rescue (`cs_ch10_rescue_king` / `_leofrun` / `_wynstan`) | K 1 | The one you reached; Osric's escape seen or heard; the twist 4 line for this route | 1 | `CutscenePlayer` | 60 s |
| 9 | Dawn (`cs_ch10_dawn`, `dlg_ch10_dawn`) | K 1.5, D 2.5 | The riverbank. Who you saved; who remembers you did not come; the King's decision: west, into the Fens. Osric's ship slipping out of the water-gate | 4 | `CutscenePlayer`, `DialogueRunner` | cutscene 90 s (60 s scene + 30 s Osric's ship); ~340 words + 2 small choices (2.5 min). The Act II recap is now an optional, skippable journal screen after the title card and is **not counted** (audit F8) |
| | **Chapter total** | E 2, C 10, W 3, D 4, K 5, I 2 | | **26** | | |

### 8.5 The three routes (beats 6–8)

Each route is **13 minutes** across beats 6–8 (C 10, I 2, K 1) and follows the same shape:
**fight 1 → fight 2 → (CP10.4) → puzzle → fight 3 → (CP10.5) → final fight → rescue cutscene.**
The puzzle's place differs (before or after fight 3) to suit the geography; the time does not.

**Route companion.** King route: Beornoth (and Waldric if spared). Leofrun or Wynstan route:
Beornoth if `sq_wager_won` (he sends Saebald to the King: "The King's got huscarls. You've got me.
Go."), otherwise Cenwulf if he is at court, otherwise Cuthwine if `ch5_spared_scout`, otherwise you
go alone (the fights then have one enemy fewer each: Story and Normal only).

**Route-wide faction effects.**

| Condition | Effect |
|---|---|
| Army Honoured+ | in each skirmish, one raider recognises "Sigtrygg's son" and walks away (−1 enemy) |
| Army Hostile or worse | +1 `berserker` in the route's final fight |
| Folk Trusted+ | townsfolk shout the way at junctions; on the Leofrun route the tanner opens his back door (skips part of fight 3's approach) |
| Church Trusted+ | on the Wynstan route, the bell signal (puzzle option 3) is open |
| Crown Honoured+ | on the King route, 2 `huscarl` join you from the buttery |
| `sq_hostages_protected` | Tosti and Bersi show you a gap in the palisade behind the hostages' house (a shortcut that removes fight 1's second wave on any route) |
| `sq_hostages_ignored` | Bersi points you out to the raiders (+2 enemies in fight 1) |
| `a2_case_strength` ≥ 2 | two more thegns from the Witan fight at the door (beat 4) |

**The Eydis moment (if `a2_eydis_captured`).** During fight 1 on any route, Hrolf's men have
broken open the hostages' house. A raider gets behind you; Eydis, in a dead hirdman's mail with
her hands still red from the rope, kills him. (Fight 1 has one enemy fewer to pay for the time.)

> **EYDIS:** (N) Don't. Don't thank me. *(she wipes her blade on the raider's cloak)* I owe you a
> knife in the back, brother, and I'm not having some fat Dane pay it for me. *(beat)* Not tonight.
>
> `▶` (Let her go.) → `Kin +5`, `a2_eydis_escaped`; she is gone into the smoke.
> `▶` "Guards! Here! The jarl's daughter!" → `Crown +3`, `Kin −5`, `bond.eydis −1`; nobody comes;
> she looks at you, once, and runs. `a2_eydis_escaped` either way.

**Hrolf.** In `cs_ch10_three_fires`, Hrolf sits his horse in the South Gate, Bone-Breaker across
his shoulder. He sees the player on the hall steps and lifts the axe to him. **HROLF:** "Next time,
whelp." He rides out (he does not fight in Ch 10; story bible: "mostly off-screen").

#### Route 1: The King (`a2_saved_king`)

| Step | Area | Type | Min | What happens | Encounter |
|---|---|---|---|---|---|
| 1 | `cyneburh_buttery` | C | 2 | Raiders looting the buttery; the high jug from Ch 7 smashes on the floor | `enc_ch10_k_buttery`: 3 `raider` (+ 2 `huscarl` allies if Crown Honoured+) |
| 2 | The ale cellar (20 × 6 m, dark, barrels) | C | 2 | Two of Osric's servers (the ones who cut down his guards) and a hirdman are using the cellar to reach the bower yard first | `enc_ch10_k_cellar`: 2 `osric_spearman` (as servers, seax only), 1 `hirdman`; knock lanterns over to darken the far end. One server carries a tally stick (`watch_tally`, optional, Examine the body) |
| 3 | Cellar stair (CP10.4) | I | 2 | **Puzzle: the burning beam.** A roof-beam has fallen across the cellar stair. Option 1: knock the wedges from under the great ale-tun so it rolls down the cellar's slope and smashes the beam (first clear three small barrels from its path). Option 2: the coal chute: climb it with the rope from the buttery (it must be fetched: going back takes ~30 s). Option 3 (`a2_yard_test_won` or Strength build): lift the beam with Beornoth ("On three. Danish three or Saxon three?") | none |
| 4 | Bower yard | C | 2 | Hirdmen hold the yard so the stair can burn | `enc_ch10_k_yard`: 4 `hirdman` |
| 5 | The bower stair (CP10.5) | C | 4 | The stair is on fire at the bottom. At the top, Eadric and two huscarls, with a seax in his hand and his crown knocked off | `enc_ch10_k_stair`: 6 `raider`, 2 `berserker`, Skuli the Crow if not `a2_skuli_dead` (leads) |
| 6 | `cs_ch10_rescue_king` | K | 1 | see 8.9 | |

**Twist 4 on this route:** Eadric, on the stair, cut and furious: "The watch was changed at the
ninth hour. I never ordered it. I've seen the order. It had my seal on it."

#### Route 2: Leofrun (`a2_saved_leofrun`)

| Step | Area | Type | Min | What happens | Encounter |
|---|---|---|---|---|---|
| 1 | `cyneburh_courtyard` | C | 2 | Osric's men cover his retreat from the hall | `enc_ch10_l_courtyard`: 3 `osric_spearman` |
| 2 | `cyneburh_guest_hall` | C | 2 | Cynewald (if not `a2_cynewald_hanged`) is loading Osric's chests with two knives; he runs when hurt, toward the river (he escapes with Osric: canon). If he was hanged, three knives instead. If `a2_theft_bloody`, a spearman's bark: "You killed Wulfric in the yard. He had children." | `enc_ch10_l_guesthall`: Cynewald + 2 `hired_knife` (or 3) |
| 3 | `cyneburh_tanners_lane` (CP10.4) | C | 2 | Raiders in the lane, setting fire to the tannery | `enc_ch10_l_lane`: 3 `raider` (Folk Trusted+: the tanner's back door lets you take one from behind) |
| 4 | The fire wall at the dye-vats | I | 2 | **Puzzle: the fire wall.** Burning thatch has fallen across the lane. Option 1: the tannery roofs: up the barrels, along the drying-loft, cut a hide frame so it falls as a bridge over the gap. Option 2: the river sluice that feeds the soaking pits: find the wheel (behind the vats, under ice), break the ice with your axe, turn it; the lane floods ankle-deep and the burning thatch hisses out | none |
| 5 | `cyneburh_water_gate` jetty (CP10.5) | C | 4 | Osric's household guards hold the jetty while his boat is loaded. Leofrun is in the boat, pulling against Osric's hand | `enc_ch10_l_jetty`: 6 `osric_spearman` (2 with torches; kick them into the river) |
| 6 | `cs_ch10_rescue_leofrun` | K | 1 | see 8.9 | |

**Twist 4 on this route:** Osric, from the boat as it pulls away: "Every gate has a man who can be
bought, nephew. I should know. I bought two." And Leofrun, after: "I saw Cynewald pay the
gate-captain. At Michaelmas. I thought it was for horses." Cynewald drops a tally stick on the
jetty as he jumps into the boat (`watch_tally`, optional).

#### Route 3: Wynstan and the monks (`a2_saved_wynstan`)

| Step | Area | Type | Min | What happens | Encounter |
|---|---|---|---|---|---|
| 1 | `cyneburh_market` | C | 2 | Raiders robbing townsfolk at the market cross; Mother Hunig's stall burning | `enc_ch10_w_market`: 4 `raider`; each family you reach before its attacker strikes: `Folk +2` (3 families, max `Folk +6`) |
| 2 | Minster gate | C | 2 | The gate is held: a bowman on the wall | `enc_ch10_w_gate`: 3 `raider`, 1 `danish_bowman` |
| 3 | Cloister (CP10.4) | C | 2 | Raiders dragging books out into the snow | `enc_ch10_w_cloister`: 3 `raider` |
| 4 | The chapel | I | 2 | **Puzzle: the barricade.** The monks have barred the chapel from inside; the raiders are piling burning straw at the doors. Get in some other way and get them out the back. Option 1: the bell tower: climb the scaffold, cut the bell rope so it drops into the choir, slide down it. Option 2 (secret): the minster drain from the herb garth (known from B4 memory #9, or shown by a townsman at Folk Trusted+). Option 3 (Church Trusted+): ring the bell **three times** from the tower's foot: Wynstan's signal from the minster drill; the monks unbar the vestry door | none |
| 5 | Chapel doors (CP10.5) | C | 4 | Once inside, the monks must get out through the vestry while you hold the doors against the raiders who break in. A godi chants; while he lives, raiders do not break morale | `enc_ch10_w_chapel`: 5 `raider`, 1 `godi_enemy`, 2 `berserker` |
| 6 | `cs_ch10_rescue_wynstan` | K | 1 | see 8.9 | |

**Twist 4 on this route:** a dying Dane in the cloister, whom you can ask (one prompt, Norse):
(N) "The Saxon lord sold us the watch. Midnight, when the hymn ends. We were told the King would be
drunk." (If the player does not ask, Wynstan heard it: he speaks Norse now, a little.) A tally
stick is in the Dane's belt (`watch_tally`, optional).

### 8.6 Encounters

| Id | Enemies (Normal) | Arena | Notes and scaling |
|---|---|---|---|
| `enc_ch10_door` | waves of `raider` (3 waves, 6–8 each), 1 `hirdman` captain | the hall doorway 3 m wide, porch 6 × 4 m, courtyard beyond | **Doorway shield-wall.** Your line: you, Beornoth, 6 thegns (+2 if `a2_case_strength` ≥ 2, + Waldric if spared: Line Strength +10). The goal is **time, not distance**: an *Evacuation* bar fills over 2.5 min as the women and servants escape through the buttery; Line Strength 100 must not reach 0. Fire falls from the roof twice (the camera warns; Heave on the beat to step the line back under the lintel). Story: waves of 5; Hard: a bowman on the courtyard wall |
| King, Leofrun, Wynstan fights | see 8.5 | see 8.5 | Skirmishes: Story −1 enemy each, Hard +1 each; finals: Story −2, Hard +2 (one more `berserker`) |
| `enc_ch10_k_stair` | 6 `raider`, 2 `berserker`, Skuli | bower stair 3 m wide, 18 steps, burning at the bottom; the yard below | fight up the stair: the high ground favours whoever holds it; kicking an enemy down the stair knocks down those below. Skuli taunts by Ch 8 branch ("Eydis's brother! She sends her love!" if freed; "You put her in a cage!" if captured) |
| `enc_ch10_l_jetty` | 6 `osric_spearman` | jetty 30 × 4 m, ice at the edges (slippery; kick into the river) | Osric's boat is pushing off; the fight has a soft timer: when the last guard falls the boat is 10 m out (always: Osric escapes) |
| `enc_ch10_w_chapel` | 5 `raider`, 1 `godi_enemy`, 2 `berserker` | chapel nave 20 × 8 m, benches, the rood; the doors on fire | kill or silence the godi first (his chant gives raiders +20% damage and no morale breaks); a monk carrying the reliquary from SQ7 crosses the nave (if `sq_relic_returned`) and must not be reached |

### 8.7 Choices

**C10.1 Three fires (key choice; the Act II finale choice)**

| Option | Immediate effects | Flags | Long-term consequences |
|---|---|---|---|
| **The King** | `Crown +15` (was +30 in canon; A2-19, story bible C14) | `a2_saved_king` | Act III: Eadric owes you his life; the Fen hub's war council listens to you first; Act IV muster (story bible). Leofrun: taken north by Osric (`bond.leofrun −1`, A2-14). Wynstan: `trust.wynstan −1`, `Church −5`, `a2_monks_died` (A2-14). |
| **Leofrun** | `bond.leofrun +2`, she begins to doubt Osric (canon) | `a2_saved_leofrun` | Act III: she is with you in the Fens; Ch 16. The King: `Crown −5` ("I will remember it all the same."). Wynstan: as above. |
| **Wynstan and the monks** | `Church +25`, `Folk +10` (canon) | `a2_saved_wynstan` | Act III: Ch 13 relics (story bible); the monks of Cyneburh pray for you. The King: `Crown −5`. Leofrun: taken north (`bond.leofrun −1`). No monks die. |

Always: `a2_knows_gate_leak`. Optional: `a2_watch_tally_found` (item `watch_tally`).
`a2_monks_died` is set on the King and Leofrun routes ("Seven brothers. I counted them.").

**Small choices.** The Eydis moment (8.5); the Norse question to the dying Dane (Wynstan route);
at dawn, what you say to those you did not reach (8.8); with Cenwulf freed, his farewell.

### 8.8 Dialogue scenes

| Id | Participants | Lines | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch10_feast` | Eadric, Leofrun, Wynstan, Beornoth, Wilfrith, Osric (1 line), player | 4 talk spots × 3–5 lines | 2 small | new |
| `dlg_ch10_three_fires` | Beornoth, player | 3 | C10.1 | new |
| `dlg_ch10_eydis` | Eydis, player | 3 | 1 small | new (if captured) |
| `dlg_ch10_dawn_<saved>` | the saved person, player | 8–10 | 1 small | new |
| `dlg_ch10_remembers` | the two not saved, player | 3 each | 1 small (what you say) | new |
| `dlg_ch10_king_decides` | Eadric, Beornoth, player | 5 | 0 | new; ends Act II |

**`dlg_ch10_feast`, key lines.**

> **EADRIC:** *(cracking a walnut, which he does not eat)* Nothing on Eorlsdun. A burned-out fire,
> a pile of wet straw and the hoofprints of three horses going east. Three days in the saddle to look
> at a bonfire. *(beat)* Someone wanted to see me ride. I'd like to know why.
>
> **LEOFRUN:** *(by the hearth, turning the carved dog on its cord)* He's been so kind to me all week.
> Uncle Osric. Kinder than ever. *(beat)* That's what frightens me, I think. `{IF sq_letters_agent}`
> I've done what you asked. I'll do no more until the King speaks. Please don't ask me to.
>
> **WYNSTAN:** *(cloak on, by the door)* The brothers sing the midnight office for the Epiphany. I
> promised I'd hold a candle and not correct anyone's Latin. *(beat)* I'll be back for the verdict.
> Save me some of that cake with the bean in it. I've never been king of anything.
>
> `{IF a2_tafl_2}` **EADRIC:** *(as you pass)* You play like a hostage: always looking for the edge of
> the board. Tonight I'd like you to look at the doors.
>
> **BEORNOTH:** *(watching the doors, not the feast)* Half the watch are new faces. Ceolberht says the
> old lot have the Christmas flux. *(beat)* I've never known a flux that only took sober men.
>
> **OSRIC:** *(as you pass the end of the high table, very quiet, without looking up)* Enjoy the cake,
> nephew. It's the last Christmas this hall will have.

**`cs_ch10_verdict` (the verdict line, in full; it is cut off).**

> **EADRIC:** *(standing, the hall falling silent)* Osric of Haldwick. You claimed the judgment of God,
> and God gave it, in my courtyard, in front of my people. `{IF a2_case_strength >= 2}` My Witan has
> heard proof enough to hang three men. `{IF a2_case_strength <= 1}` My Witan was divided. God was
> not. `{IF a2_honest_with_eadric}` And the man who brought it to me was the first honest prisoner I
> had in a year. *(beat)* Therefore—

*(The watch-fire on the South Gate goes dark. Far off, in the minster, the hymn stops in the middle
of a line.)*

**`dlg_ch10_three_fires`, key lines.**

> **BEORNOTH:** *(blood in his beard, shield split)* The bower's burning. The King's in it. *(he looks
> the other way)* That's Osric's boat at the water-gate. He's got the girl. *(the minster bell is
> ringing, wildly, wrong)* And that's your monk's bell. *(beat)* Go. Wherever you go, I'll tell them
> I sent you.
>
> `▶` **The King.** / **Leofrun.** / **Wynstan and the monks.**

**`dlg_ch10_dawn`, the saved person (key lines).**

> *(The King.)* **EADRIC:** *(arm bound, sitting on an upturned punt)* I watched a Northumbrian Dane
> climb a burning stair for a Saxon king. I will be telling that story when I'm old, if I get old.
> *(beat)* I owe you my life. Kings hate that. Remind me of it often.
>
> *(Leofrun.)* **LEOFRUN:** *(wrapped in your cloak, staring at the river)* He held out his hand. "Come,
> child." The way he did when I was little and afraid of the dark. *(beat)* And I didn't take it. I
> don't know why I didn't take it. *(she looks at you)* Yes, I do. `{IF a2_leofrun_promise_kept}`
> Wolf-queen. Nobody's called me that since — I don't know since when. Since I was someone else.
>
> *(Wynstan.)* **WYNSTAN:** *(counting monks on the riverbank, again, and again)* All of them. All of
> them. *(he stops counting)* You came. I sat in that chapel with the smoke coming under the door and
> I said to Brother Oswig, he'll come, and Oswig said, he's a Dane, and I said, he's *my* Dane. *(beat)*
> Don't tell anyone I said that. I have a reputation for disliking you.

**`dlg_ch10_remembers`, the two you did not reach (each ~3 lines; the player may answer).**

> *(The King, if not saved.)* **EADRIC:** My huscarls got me down the stair. Two of them didn't get
> down after me. *(beat)* You went to them. I understand it. I will remember it all the same.
>
> *(Leofrun, if not saved; heard through Wilfrith.)* **WILFRITH:** She called your name. From the
> boat. Then she stopped. *(beat)* He's taking her north. He said she's betrothed to me and he'll
> keep her safe till I come for her. *(he laughs, horribly)* Till I come for her.
>
> *(Wynstan, if not saved: his hands wrapped in rags, burned.)* **WYNSTAN:** I got the door open in
> the end. With these. *(he holds them up)* Seven brothers. I counted them. *(beat)* I'm not angry. I
> want you to know I'm not angry. I'll be angry later, and I'll tell God about it, not you.
> `{IF a2_objected_to_release}` *(colder)* A man's property doesn't get rescued first. I learned that
> as a thrall. I'd forgotten it.
>
> `▶` (to each) "I'm sorry." / "I made a choice." / (Say nothing.)

**`dlg_ch10_king_decides`, key lines (all routes; the end of Act II).**

> **EADRIC:** *(looking at the burning burh)* They knew when the watch changed. They knew how fast I
> ride and how many I take. They knew the King of Wessex would be drunk on Twelfth Night. *(beat)*
> He's been counting me, your uncle. Like a man counts sheep.
>
> `{IF a2_watch_tally_found}` *(you give him the tally stick; he runs his thumb along the notches)*
> **EADRIC:** Forty riders to Eorlsdun. And here, the watch, hour by hour. *(he snaps it)* Thank you.
> `Crown +5`.
>
> `{IF card "The rune-tally" (Ch 9 theft route)}` **PLAYER:** "Half now. Half when the gate is open."
> It was in his chest. I thought it was sixteen years old. *(beat)* It wasn't.
>
> `{IF a2_heard_gate_boots}` **PLAYER:** Ceolberht's new boots. Red leather. The whole market knew.
>
> **EADRIC:** The whole market knew, and the King did not. *(beat)* Remember that, if you're ever a
> lord of anything.
>
> **EADRIC:** We go west. Into the Levels, into the Fens, where their horses drown and their ships
> freeze. I'll be a king in a marsh for a while. *(he stands)* Beornoth. Find us boats.
>
> `{IF cenwulf_freed AND Cenwulf at court}` **CENWULF:** *(shouldering a pack)* Not me, lad. North. If
> Osric runs, he runs home to Haldwick, and somebody should be there with their eyes open when he
> does. *(he grips your arm)* I'll keep a lamp at the old postern. `a2_cenwulf_north`.

### 8.9 Cutscenes

| Id | Length | Type | Shot-by-shot | Key line |
|---|---|---|---|---|
| `cs_ch10_verdict` | 60 s | Timeline | 1. The hall from the gallery: the feast stilled (8 s). 2. Eadric rises (6 s). 3. Osric between his guards, perfectly still (8 s). 4. Eadric's line (24 s, variants above). 5. Through the open smoke-hole: the South Gate's watch-fire, a point of orange... which goes out (8 s). 6. Silence: the minster hymn stops mid-line; Wynstan's voice the last to stop (6 s). | **EADRIC:** Therefore— |
| `cs_ch10_gates` | 60 s | Timeline | 1. The South Gate from outside: the bar lifted from inside, the gates swinging open; a man on the tower with a tally stick in his teeth (Ceolberht) (10 s). 2. Raiders running in, silent, then the war-cry (8 s). 3. Fire arrows arcing onto the hall's thatch (8 s). 4. Inside: two servers draw seaxes and cut down Osric's guards (8 s). 5. Osric takes Leofrun's wrist: "Come, child." Side door (10 s). 6. Huscarls bundle Eadric out of the east door (6 s). 7. Beornoth, roaring, dragging a table to the main door: "Shields! The door! *The door!*" (10 s). | **BEORNOTH:** Shields on the door! |
| `cs_ch10_three_fires` | 30 s | Timeline | 1. The hall steps; the player steps out of the smoke (5 s). 2. East: the bower on fire, its stair a ladder of flame (6 s). 3. North: the water-gate, a boat being loaded by torchlight (6 s). 4. South: the minster bell tower, the bell swinging wildly (6 s). 5. The South Gate: Hrolf on his horse, axe lifted (7 s). | **HROLF:** Next time, whelp. |
| `cs_ch10_rescue_king` | 60 s | Timeline | 1. The last raider falls down the burning stair (8 s). 2. The player climbs through fire (10 s). 3. Eadric at the top, seax red, one huscarl dead beside him (10 s). 4. The twist 4 line (14 s). 5. The player and Beornoth carry/drag Eadric down as the stair collapses behind them (18 s). | **EADRIC:** I never ordered it. It had my seal on it. |
| `cs_ch10_rescue_leofrun` | 60 s | Timeline | 1. The last guard into the river (6 s). 2. The boat 10 m out; Osric standing, holding out his hand to Leofrun (10 s). 3. Leofrun looks at Osric, then at the player on the jetty (8 s). 4. She jumps; the player catches her wrist; she is pulled onto the jetty soaked (12 s). 5. Osric's twist 4 line, unhurried, as the oars take the boat into the dark (14 s). 6. Leofrun, shaking, watching the boat go (10 s). | **OSRIC:** Every gate has a man who can be bought, nephew. I should know. I bought two. |
| `cs_ch10_rescue_wynstan` | 60 s | Timeline | 1. The vestry door opens; monks pour out into the snow (10 s). 2. Wynstan last, carrying a book under each arm and one in his teeth (8 s). 3. He drops the books to grip the player's arms (8 s). 4. The chapel roof falls in behind them (10 s). 5. From the burning minster gate, the player sees Osric's boat slide past on the river, far off (12 s). 6. Wynstan counting monks (12 s). | **WYNSTAN:** All of them. All of them. |
| `cs_ch10_dawn` | 90 s | Timeline | 1. Dawn on the riverbank; smoke over Cyneburh (10 s). 2. Survivors in the snow; Beornoth hauling punts (10 s). 3. The saved person beside the player (variant) (15 s). 4. Eadric looking west at the frozen Levels (15 s), then **Osric's ship** (30 s): through the smoke, a long ship slipping out of the burh's water-gate on the black river; Osric in green at the stern, `{IF NOT a2_saved_leofrun}` a cloaked girl beside him; he does not look back. (The v1 recap of Wynstan's tablet is an optional journal screen after the title card, not counted.) 5. Title card: "Act III: The Broken Winter." (10 s) | none (the dialogue follows the scene, before the title card in play order) |

Total K per route: 60 + 60 + 30 + 60 + 90 = 300 s = 5 min.

### 8.10 Side content and companion moments

No new side content. The last SQ10 meeting happens at the feast (Leofrun at the hearth); if SQ10
is finished there with `sq_letters_told_truth`, her dawn line on the Leofrun route adds "You told
me the truth in a letter. I've read it nine times."

**Companion moments.** Beornoth at the door and his "I'll tell them I sent you"; Waldric at the
door (spared: "I fight for whoever paid me last. You paid me with my life. It's a good price.");
the route companion's lines; Eydis's "Not tonight"; Cenwulf's farewell. Act III picks up from
here: who is beside you at dawn is who walks into the Fens with you.

### 8.11 Failure states and retries

| Moment | Failure | Result |
|---|---|---|
| Hall door | Line Strength 0 | the door breaks; a 30 s melee in the hall; survive it and the line reforms; die and retry from CP10.2 |
| Route fights | death | retry from CP10.3, CP10.4 or CP10.5 |
| Puzzles | no failure; fire damage only (you can be burned, not killed: the puzzle space has no lethal fire) | Story: the right object glows after 20 s; Normal: Beornoth or the companion hints after 45 s |
| Wynstan route chapel | the godi lives too long | no failure; harder fight |
| Leofrun route jetty | the boat leaves | no failure: the boat always pushes off when the last guard falls (scripted) |
| Market families | a family is killed | no retry; no Folk for that family |

### 8.12 Accessibility

- The three-fires choice has no timer; the camera holds on the steps until the player chooses.
- Fire: a "reduce fire flicker" option for photosensitive players; smoke darkening can be turned
  down; heat haze off.
- Doorway wall: Heave rhythm assist; the Evacuation bar is also shown as a percentage.
- Puzzles: every option is marked by a world cue (a rope coil glints, the sluice wheel steams);
  Story mode lets the companion solve the puzzle on request.

### 8.13 Reactivity

1. **The verdict line** reads `a2_case_strength` and `a2_honest_with_eadric`.
2. **The door** reads `a2_case_strength` (two more thegns) and `a2_waldric_spared`.
3. **Companions on the routes** read `sq_wager_won`, Cenwulf's presence, `ch5_spared_scout`.
4. **The Eydis moment** reads `a2_eydis_captured`; Skuli's taunt reads the Ch 8 branch and `a2_skuli_dead`.
5. **Faction effects** across the routes: Army, Folk, Church, Crown tiers; `sq_hostages_protected` / `_ignored`.
6. **Cynewald** is in the Leofrun route only if not `a2_cynewald_hanged`; `a2_theft_bloody` gives a spearman's bark.
7. **Wynstan's "remembers" line** reads `a2_objected_to_release`; Leofrun's reads `a2_leofrun_promise_kept` and `sq_letters_told_truth`.
8. **The monk with the reliquary** appears if `sq_relic_returned`.
9. **Cenwulf's farewell** reads `cenwulf_freed` / `cenwulf_bought`.
10. **The recap** (optional journal screen, skippable, not counted) shows every Act II key choice.

---

## 9. Act II side content and companion moments

### 9.1 When each piece opens and closes

Minutes are the budget's (`playtime-budget.md` 4.2 and 4.3): **all** = completionist, **typical** =
the budget's take-up-weighted figure.

| Code | Id | Name | Opens | Where | Min (all / typical) | Types (budget) | Closes | Flags it sets | Read in Act II |
|---|---|---|---|---|---|---|---|---|---|
| SQ7 | `sq_relic` | The Bishop's Relic | Ch 6, after beat 6 | minster: the empty reliquary | 13 / 7 | E 2, C 1, S 1, D 5, K 1, I 3 | Witan door (Ch 9 beat 5) | `sq_relic_done`, `_returned`, `_prayed`, `_danes` | Ch 10 Wynstan route: the reliquary monk |
| SQ8 | `sq_wager` | The Thegn's Wager | end of Ch 7 | Beornoth's hall | 14 / 10 | E 4, C 3, D 5, K 1, I 1 | Witan door | `sq_wager_done`, `sq_wager_won` | Ch 8 cover; Ch 9 R3, shield, bribe loan; Ch 10 companion |
| SQ9 | `sq_hostages` | The Danish Hostages | Ch 6, after beat 3 (at once if `a2_lodging = hostages`) | hostages' house | 11 / 6 | E 2, C 2, D 5, K 1, I 1 | Witan door (unfinished = `sq_hostages_ignored`) | `sq_hostages_done`, `_protected`, `_reported`, `_ignored` | Ch 10 palisade gap or Bersi's betrayal |
| SQ10 | `sq_letters` | Letters for Leofrun | Ch 7, after beat 3 | your lodging (her maid's letter); 4 secret meetings | 20 / 17 | E 4, S 2, D 10, K 2, I 2 | the Ch 10 feast (meeting 4 can happen there) | `sq_letters_done`, `_told_truth`, `_agent`, `_betrayed` | Ch 9 (Leofrun's help, or +2 guards when betrayed); Ch 10 lines |
| SQ11 | `sq_hermit` | The Hermit Priest | end of Ch 7 | Selwood (`selwood_forest`) | 16 / 10 | E 4, C 3, D 6, K 1, I 2 | Witan door | `sq_hermit_done`, `_sobered`, `_threatened` | Ch 9 witness (Ealhstan) |
| SQ12 | `sq_border` | The Border Court | after Ch 8 | Thornford (`thornford`) | 13 / 7 | E 2, D 6, K 1, I 4 | Witan door | `sq_border_done`, `_saxon`, `_dane`, `_split` | Epilogue |
| B1 | — | Court conversations | Ch 6 evening | King's hall, Beornoth's hall, minster, hostages' house, south gate, infirmary | 14 / 8 | D 13, K 1 | Witan door | (bond and trust changes) | Crown and Church trust; Eadric's lines |
| B2 | `a2_tafl_1`, `a2_tafl_2` | Tafl at the King's table | Ch 7, after beat 9 | King's bower | 5 / 2 | I 4, D 1 | Witan door | `a2_tafl_1`, `a2_tafl_2` (story bible activity flags) | Eadric's Ch 10 feast line ("You play like a hostage: always looking for the edge of the board.") |
| B3 | `a2_farm_raid_1`, `a2_farm_raid_2` | Defend the Somerset farms | after Ch 8 | around Brueford | 8 / 3 | E 2, C 5, D 1 | Witan door | `a2_farm_raid_1`, `a2_farm_raid_2` | Folk |
| B4 | — | Reading lessons and Haldwick memories | Ch 6, beat 7 | scriptorium and around the hub | 5 / 2 | E 2, I 2, D 1 | Witan door | `memories` (+1 each) | Letters for Leofrun options; Ch 9 (Wynstan reads the ring unless you can); Ch 10 drain |
| | | **Act II side total** | | | **119 / 72** | | | | |

### 9.2 Hub windows

| Window | Dates | What is open | Typical play (budget typical side) |
|---|---|---|---|
| After Ch 6 | early September 883 | SQ7, SQ9, B1, B4 | ~17 min |
| After Ch 7 | September–October | + SQ8, SQ10, SQ11, B2 | ~25 min |
| After Ch 8 | October–December | + SQ12, B3 | ~20 min |
| Ch 9, Days 1–2 | 26–27 December | everything still open, until the Witan door | ~8 min |

A card at each window shows what is open and what the next chapter will close, so nothing closes
without warning.

### 9.3 B1 Court conversations (14 min: D 13, K 1)

| # | When | Who | Min | What it is about | Effect |
|---|---|---|---|---|---|
| 1 | after Ch 6 | Eadric, evening audience 1 | 2 | "Why did you come back at Ashby?" | `Crown +2` for any answer that is not a lie the King can see through (he knows the Ch 6 claim) |
| 2 | after Ch 6 | Wynstan, scriptorium | 1.5 | his chronicle; what to call you in it ("Aldric? Ulfr? 'The tall one'?") | `trust.wynstan +1` if you let him choose |
| 3 | after Ch 7 | Eadric, evening audience 2 | 2 | Osric's chalice at Easter; Eadric's doubts about his ealdormen | `Crown +2` |
| 4 | after Ch 7 | Beornoth, his hall | 1.5 | the men he lost at Ashby, by name | `Crown +2` |
| 5 | after Ch 8 | Eadric, evening audience 3 (with a 1 min cutscene in his private chapel: he prays in Norse, badly, for the hostages) | 2 | Eydis and the King's test result | `Crown +3` |
| 6 | after Ch 8 | Leofrun in the herb garth (if `a2_met_leofrun`) | 1 | Wilfrith; whether she wants the marriage | `bond.leofrun +1` |
| 7 | from Ch 6 | Cuthwine at the south gate (if `ch5_spared_scout`) / Saebald | 2 | the Ashby night from the Saxon side, the longer talk that Ch 6 beat 2's short meeting only opens (~250 words: who carried the Dane up the bank, what the thegns said, the King's first question; audit F2) | `Crown +2` if you ask after the men who fell |
| 8 | from Ch 6 | Abbess Hereswith, infirmary garden | 2 | the Ch 6 infirmary lines trimmed from beat 8: her years at Haldwick's sister-house, Osric's gifts, what wolfsbane does (audit F2) | `Church +2`; one extra Ch 7 card, *Hereswith's herbal* |

If `a2_eydis_captured`, the two cell visits (2 min each, section 6.10) replace talks 4 and 6
(B1 then totals 14.5 min).

### 9.4 B4 Haldwick memories in Cyneburh (#7–#12)

Each memory is an object in the hub. Examine it: a 15–20 s memory scene (Haldwick in 867,
desaturated), `memories +1`, and a new dialogue option in Letters for Leofrun.

| # | Object | Where | Memory | Letters for Leofrun option |
|---|---|---|---|---|
| 7 | a merchant's white bitch asleep under a stall | market | Leofrun, four, asleep against Hwita by the Haldwick hearth | "Do you remember a white dog's ears? One stood up, one fell over." |
| 8 | St Mary's bell at the hour | minster bell tower | your mother singing the hours in Haldwick's chapel, off-key | "Our mother sang flat. On purpose, I think. To make Father laugh." |
| 9 | the drain grating in the herb garth | minster herb garth | you and Cenwulf's boy crawling through Haldwick's drain to steal honey cakes; the masons built both the same way | opens the **minster drain** (Ch 10 Wynstan route option 2) and "Did you ever find the honey-cake tunnel?" |
| 10 | a tafl board in the King's bower | King's bower | Eadwulf: "The king must run for the corner. Never for the middle." | "Father cheated at tafl. Badly." |
| 11 | carved door-posts at Beornoth's hall | thegns' halls | Eadwulf marking your height on the hall door-post with his knife | "There's a mark on the hall door at Haldwick. It's mine. Is it still there?" |
| 12 | a Haldwick boar-penny in the tannery mud | Tanners' lane | Osric pressing the penny "bright as a fish-scale" into your hand (Prologue) | "He gave me a penny once. He gives everyone a penny once." |

### 9.5 Companion moments across Act II

| Companion | Ch 6 | Ch 7 | Ch 8 | Ch 9 | Ch 10 |
|---|---|---|---|---|---|
| **Wynstan** | swears for you (if he can); the tablet; the collar or the cross | the investigation partner; "Introduce them to something else." | (stays in Cyneburh) a letter to you at Brueford in his best Latin, which you cannot read | the case: tablet, Frankish law, the blessing if the bishop refuses | the feast; leaves for the office; route 3, or "Seven brothers" |
| **Beornoth** | captor; the yard test | doorman at the feast (witness); SQ8 | the ride; the river; the Norse reveal | R3; his shield; the wall | the door; "I'll tell them I sent you"; route 1 or your companion |
| **Leofrun** | (rumour only) | "A white dog"; SQ10 starts | (SQ10 meetings) | help as agent; the gallery; her note | the feast; route 2, or taken north |
| **Eydis** | — | — | the river; the choice | witness (if freed/bargain) or prisoner | "Not tonight" (if captured) |
| **Cenwulf** | at court if told (A2-16) | arrives after Ch 7 if freed or bought | — | witness | route companion; goes north if freed |
| **Cuthwine** (if spared) | greets you | a witness in Ch 7 | rides with Beornoth | R3 | route companion (if no one else) |
| **Waldric** (if spared) | — | — | — | the yield | the door; the King route |

---

## 10. What Act II hands to Act III

| State | Values | Read in |
|---|---|---|
| Who you saved | `a2_saved_king` / `a2_saved_leofrun` / `a2_saved_wynstan` | Act III throughout (story bible 6.4); the Fen hub's war council, Leofrun's presence, Ch 13 relics; Act IV muster; Ch 16 |
| Monks | `a2_monks_died` | Epilogue; Wynstan's Act III mood |
| Leofrun's place | with you (saved) or in Haldwick with Osric (not saved) | Act III, Act IV, `a4_leofrun_knows_truth` |
| Twist 4 | `a2_knows_gate_leak` (always), `a2_watch_tally_found` (optional) | Ch 11 (Eadric's trust), Ch 12 |
| The ring | item `boar_ring`, `a2_ring_how` | Ch 12 (you show the ring to Sigtrygg) |
| The charter | item `charter`, `a2_stole_osric_charter` | Ch 12 |
| Identity | `a2_claimed_*`, `a2_honest_with_eadric`, `a2_identity_backed`, Name meter | the whole game |
| Faith | `a2_baptized_*`, `a2_hammer_on_altar`, `a2_lied_to_wynstan` | trinkets; Ch 12 (Sigtrygg sees the cross or the missing hammer); `a3_baptism_exposed` |
| Eydis | `a2_eydis_captured` / `_freed` / `_bargain`, `a2_eydis_escaped`, `a2_eydis_witness`, `bond.eydis` | SQ15, Ch 13 (who duels the champion), Act IV |
| Hrolf's ravens | `a2_skuli_dead` | Ch 12 ambush (Skuli leads it if alive: proposal) |
| Kolbeinn | `a2_kolbeinn_spared` / `_wounded` | Ch 13, Ch 14 |
| Osric's household | `a2_cynewald_hanged` | Act IV (Cynewald at Haldwick if not hanged) |
| The court's view | `a2_case_strength`, Crown standing | Act III: at strength 2+, two Witan thegns follow you into the Fens (proposal: `a3_camp_strength +1`) |
| Companions | `sq_wager_won` (Beornoth in every battle), `a2_waldric_spared` (Waldric in Ch 13: proposal), `a2_cenwulf_north` (Cenwulf in Haldwick for Ch 15) | Act III, Act IV |
| Hostages | `sq_hostages_ignored` → Bersi spies in Ch 11 (story bible) | Ch 11 |
| Witness | `a2_witness` | Epilogue; Ealhstan's fate |

**How the act ends on screen:** dawn on the riverbank, the King looking west, the Act II recap
of Wynstan's tablet cards, then the title "Act III: The Broken Winter". Ch 11 opens on the punts
in the frozen Fens (budget Ch 11 beat 1), with whoever stood beside you at dawn.

---

## 11. Branch timing check

Budget rule: every branch within ±15% of its chapter's minutes.

| Chapter | Branch | Minutes | vs chapter | Notes |
|---|---|---|---|---|
| 6 (20) | claim Aldric / Ulfr / "I don't know" | 20 / 20 / 20 | 0% | lines differ by ±10 s; lodging differs (no time) |
| 6 | baptism accept / pretend / refuse | 20 / 20 / 20 | 0% | each cutscene 180 s; pretend adds Wynstan's question only if trust ≥ 2 (+15 s, inside beat 7's minute) |
| 7 (25) | played along / pushed / warned | 25 / 25 / 25 | 0% | warned variant re-times beats 4–5 (section 5.4) |
| 7 | Bassa dies in the tannery | 24.4 | −2% | no confession (~35 s) |
| 7 | wrong herb-wife | 24.8 | −1% | Tette's confession skipped, the refusal line plays |
| 8 (24) | capture / free / bargain | 24 / 24 / 24 | 0% | each 8 min across beats 6–8 (C 2, D 2, K 2, E 2) |
| 8 | bargain without 6 captives saved | 24 | 0% | — |
| 9 (30) | charter theft / defence | 30 / 30 | 0% | both 3.3 × 1.2 = 4.0 |
| 9 | ring drinking / Pax / bribe | 30 / 30 / 30 | 0% | each ~80 s play + 40 s examine and deduction |
| 9 | witness Cenwulf / Ealhstan / Eydis / self | 30 / 30 / 30 / 29.7 | 0 to −1% | self: Wynstan's short line instead of a fetch |
| 9 | Waldric spared / killed | 30 / 30 | 0% | Waldric's line vs Beornoth's line |
| 10 (26) | King / Leofrun / Wynstan | 26 / 26 / 26 | 0% | each route 13 min across beats 6–8 |
| 10 | alone on the route (no companion) | 25.5 | −2% | one enemy fewer per fight (Story, Normal) |
| 10 | captured Eydis moment | 26 | 0% | one enemy fewer in fight 1 pays for her 30 s |
| **Act II** | widest spread | 24.4–30 | **all within ±2%** | |

---

## 12. Minute summary against the budget

### 12.1 Critical path by type

| Chapter | E | C | S | W | D | K | I | Total | Budget | Match |
|---|---|---|---|---|---|---|---|---|---|---|
| 6 Heathen in a Christian Hall | 5 | 2 | 0 | 1 | 8 | 4 | 1 | **21** | 21 (E 5, C 2, W 1, D 8, K 4, I 1) | exact |
| 7 The Ealdorman's Welcome | 3 | 3 | 3 | 0 | 6 | 4 | 6 | **25** | 25 (E 3, C 3, S 3, D 6, K 4, I 6) | exact |
| 8 The King's Errand | 5 | 6 | 0 | 3 | 6 | 4 | 0 | **24** | 24 (E 5, C 6, W 3, D 6, K 4) | exact |
| 9 Proof | 3 | 7 | 4 | 0 | 6 | 4 | 6 | **30** | 30 (E 3, C 7, S 4, D 6, K 4, I 6) | exact |
| 10 Twelfth Night | 2 | 10 | 0 | 3 | 4 | 5 | 2 | **26** | 26 (E 2, C 10, W 3, D 4, K 5, I 2) | exact |
| **Act II** | **18** | **28** | **7** | **7** | **30** | **21** | **15** | **126** | **126** | exact |

Share of play by type (Act II critical path): action (C + S + W) 42 min (33%); dialogue and
cutscenes (D + K) 51 min (40.5%); investigation (I) 15 min (12%); exploring (E) 18 min (14%). Act II
is the game's talk-and-intrigue act by design (budget section 6); the two finales (Ch 9 boss,
Ch 10 burning burh) give it its two action peaks.

### 12.2 Act II totals

| Measure | Minutes | Hours |
|---|---|---|
| Critical path (5 chapters) | 126 | 2.1 |
| Side quests SQ7–SQ12, all | 87 | 1.5 |
| Activities B1–B4, all | 32 | 0.5 |
| **Completionist Act II** | **245** | **4.1** |
| Side quests, typical | 57 | |
| Activities, typical | 15 | |
| **Typical Act II** (critical 126 + side 72) | **198** | **3.3** |

These match the budget's Act II row (4.4: quests 57 / 87 + activities 15 / 32 = side 72 typical / 119 all, after audit pass 2 added B1 talks 7–8) and chapter rows (3.2). The two scheduled companion pieces set in Act II, SQ-R1 The Changed Watch (12 / 7) and Leofrun's playable memory (6 / 4; side-content 11.1–11.2), are counted in the budget's scheduled-companion column (11 typical / 18 all), not here; with them Act II is 209 typical / 263 completionist (budget 5.1).
Act II supplies about a third of the ~10-hour typical playthrough.

### 12.3 Where the minute estimates come from (summary)

| Kind | Rule used | Example |
|---|---|---|
| Voiced dialogue | words ÷ 150 × 1.1, plus 10 s per small choice and 30 s per key choice | Ch 9 Witan witness: ~120 words = 53 s |
| Reading | 200 wpm | the rune-tally, clue cards |
| Walking | 1.5 m/s walk, 3.5 m/s jog, 9 m/s canter | Ch 9 Witan walk: 90 m ÷ 1.5 = 60 s |
| Fights | budget 2.2 first-try times × retry factor (skirmish ×1.25, duel/boss ×1.4, stealth ×1.2, wall ×1.2) | Waldric 5 × 1.4 = 7 |
| Investigation | examine 30–40 s; question 40 s; deduction 20 s; accusation 30 s; rebuttal 40 s | Ch 9 rebuttals 3 × 40 s = 2 min |
| Cutscenes | Timeline length | 60 s each unless stated |

---

## 13. Build notes for Unity

**Engine and packages.** Unity 6 LTS with URP (the upgrade path to Unity 7 when it ships);
Cinemachine 3.x (`CinemachineCamera`), Timeline, AI Navigation (`com.unity.ai.navigation` 2.x),
Input System, UI Toolkit (tablet, Witan favour row, mini-games).

**Scenes.**

| Scene | Contents | Notes |
|---|---|---|
| `L_cyneburh` | the hub (400 × 300 m): districts, interiors, NavMesh | base scene, always loaded in Act II |
| `L_cyneburh_summer`, `_autumn`, `_christmas`, `_burning` | additive dressing and lighting scenes (props, NPC schedules, lighting volume, weather VFX, fire volumes) | load one at a time on top of `L_cyneburh`; `_burning` also loads route blockers |
| `L_somerset_road`, `L_brueford` | Ch 8, B3 | separate scenes; the ride uses a road spline |
| `L_selwood`, `L_thornford` | SQ11, SQ12 | separate |
| `L_ch09_lists`, `L_ch09_witan` | additive set dressing for the trial and the council | loaded into `L_cyneburh` for Ch 9 |

**Navigation.** One NavMeshSurface for humanoids on `L_cyneburh`; NavMeshModifier volumes mark
crowd-only areas (market) and the lists; NavMeshObstacles with carving on fire volumes and
wreckage in `_burning`; NavMeshLinks on the bower stair, the cellar stair, the wall-walk ladders
and the jetties. Tailing targets (Ch 7) follow authored splines, not free pathing, so look-back
points are exact.

**Cameras.** Exploration: third-person follow (`CinemachineCamera` with Orbital Follow and Rotation
Composer). Dialogue: a shot-selector rig (over-shoulder pairs, a wide) chosen per line. Boss
(Waldric): Target Group of player + boss so the long sword's reach is always on screen. Shield-wall:
a fixed rail camera behind the line. Mini-games: dedicated close cameras (horn, Pax hand).

**Timelines.** 25 Timeline assets in Act II: Ch 6 (5: cart, hall entry, baptism × 3), Ch 7 (3),
Ch 8 (6), Ch 9 (4), Ch 10 (7: verdict, gates, three fires, rescue × 3, dawn). Each binds placeholder
characters by role; variants are separate tracks muted by flags at play time, not separate assets,
where the variant is under 15 s.

**Data.** Flags, cards, encounters and dialogue are ScriptableObjects: `StoryFlag` (id, type, default),
`ClueCard` (id, type, text ≤ 40 words, icon), `Deduction` (two card ids → result), `RebuttalDef`
(strong / weak card lists, modifiers by flag), `EncounterDef` (enemy list per difficulty, arena,
token count), `RouteDef` (Ch 10). Faction and favour arithmetic lives in `FactionService` and a
`WitanFavour` calculator with unit tests for the worked examples in 7.5.5.

**Placeholder art (agreed).** Capsule-and-box characters with faction colours (Saxon blue, Danish
red, Osric's household green, Church white, townsfolk brown), name tags on; weapons as simple
meshes; fire as URP particle systems; buildings as greybox blocks with the landmark props modelled
roughly (bell tower, hall door-posts, the bower stair) so players can navigate by them. Audio: temp
VO by text-to-speech or silent subtitles with 150 wpm timing so the minute estimates can be tested.

**Telemetry.** `PlaytimeTracker` records time per beat and type (E C S W D K I) to check the
estimates in playtests (budget section 7). Ch 9 also logs Witan favour and which cards were played.

**Performance budget (placeholder art).** Ch 7 arrival ~120 NPCs (crowd LODs, GPU instancing);
Ch 10 up to ~30 active combatants + ~40 fleeing townsfolk per route; fire particles capped per
camera frustum.

---

## 14. New ids: characters, places, items, enemies

Ids not in the story bible yet. All are minor; none uses a forbidden name.

**Characters.**

| Id | Name | Role | First seen |
|---|---|---|---|
| `skuli_crow` | Skuli the Crow | leader of Hrolf's "ravens" in Eydis's band; crow feathers in his beard | Ch 8 |
| `ceolberht_gatewarden` | Ceolberht | Cyneburh's gate-captain; bought by Cynewald; opens the South Gate on Twelfth Night and flees with the Danes | Ch 6 |
| `tidwine_groom` | Tidwine | Osric's groom; takes a bribe for the ring | Ch 9 |
| `saethryth_alewife` | Saethryth | buttery-wife | Ch 7 |
| `ecgi_spitboy` | Ecgi | kitchen spit-boy | Ch 7 |
| `alfdis_thrall` | Alfdis | Danish kitchen thrall, speaks only Norse | Ch 7 |
| `mother_hunig` | Mother Hunig | market herb-seller (innocent) | Ch 7 |
| `breguswith_herbwife` | Breguswith | the minster's herb-grower (innocent) | Ch 7 |
| `wighelm_ealdorman` | Ealdorman Wighelm | Witan member who backs Osric | Ch 9 |
| `sigeweard_ealdorman` | Ealdorman Sigeweard | Witan member; marshal of the lists | Ch 9 |
| `saxon_monk` (named) | Brother Oswig | the bishop's chaplain (Ch 7 red herring); a monk in the chapel (Ch 10) | Ch 7 |

`bassa_cupbearer`, `tette_herbwife`, `cynewald_steward`, `waldric_frank`, `ealhstan`, `heahmund_reeve`,
`tosti`, `bersi`, `ketil_convert`, `wilfrith_aetheling`, `hereswith`, `aethelhard` are story bible ids.

**Places (sub-areas of `cyneburh` and `brueford`, and one new place).**

| Id | What |
|---|---|
| `cyneburh_south_gate`, `cyneburh_market`, `cyneburh_kings_hall`, `cyneburh_bower`, `cyneburh_buttery`, `cyneburh_courtyard`, `cyneburh_witan_hall`, `cyneburh_minster`, `cyneburh_stables`, `cyneburh_guest_hall`, `cyneburh_west_wicket`, `cyneburh_hostages_house`, `cyneburh_water_gate`, `cyneburh_tanners_lane`, `cyneburh_thegns_halls`, `cyneburh_east_gate` | Cyneburh districts (section 2) |
| `somerset_road`, `brueford_causeway`, `brueford_farmstead`, `brueford_lane`, `brueford_landing` | Ch 8 areas |
| `eorlsdun` | Eorlsdun, the beacon hill 3 km north-east of Cyneburh (seen in Ch 9; mentioned in Ch 10) |

**Items.**

| Id | Name | Where | Use |
|---|---|---|---|
| `wolfsbane_twist` | Twist of wolfsbane | Ch 7 buttery | poison evidence |
| `eydis_wire` | Eydis's silver wire | Ch 8 (freed or bargain, with `a2_eydis_witness`) | the token that brings her to court under safe-conduct; Act III keepsake |
| `brass_boar_ring` | Brass boar ring | Ch 9 smith (10 silver) | the decoy |
| `watch_tally` | The watch tally | Ch 10 (optional, any route) | proof of the sold watch; give it to Eadric |

**Enemy variants.**

| Id | Base | Notes |
|---|---|---|
| `hired_knife` | `saxon_spearman` stats, seax + club, padded tunic | Ch 7 tannery, Ch 9 scriptorium, Ch 10 guest-hall; weak to kicks |
| `osric_spearman` | `saxon_spearman` in Osric's green | Ch 9 guest-hall, Ch 10 Leofrun route |

**Clue cards** added in Ch 9: *Eadwulf's true seal*, *OSRIC MEC AH*, *The nicked boar*,
*Osric's ring sealed the charter* (deduction), *Watered ale*, *The greased bar*, *The rune-tally*,
*From your own chest*, *The thief's confession*, *Cynewald's lantern*, *Danish silver*.

---

## 15. Open questions

1. **Ceolberht's fate.** He opens the gate and flees with the Danes. Should he appear in Act III
   (Hrolf's winter camp, SQ15) or Act IV, or die off-screen? This document leaves him alive.
2. **Waldric in Act III.** If spared, does he follow you into the Fens (proposed: a Ch 13 sword)?
   Needs the Act III planner's agreement.
3. **`a2_case_strength` in Act III.** Proposed: at 2+, two Witan thegns join the Fen camp
   (`a3_camp_strength +1`). Needs the Act III planner.
4. **Skuli the Crow** leading the Ch 12 ambush if alive: proposal for the Act III planner.
5. **Tidwine at Haldwick** (Act IV) as a groom who recognises you: proposal for the Act IV planner.
6. **The rune-tally** ("Half now. Half when the gate is open.") is in Osric's chest on the theft
   route only. Should players on the defence route get an equal clue (for example, from the
   captured thief)? Currently they get *The thief's confession* instead.
7. **The Pax with `a2_baptized_true`** costs `Church −3` because Wynstan knows; is that too
   punishing for a sincere convert? Alternative: no cost, but a guilt line in Act III.
8. **Eydis as a witness in a Saxon council** needs a safe-conduct; is Crown > −10 the right
   threshold, or should it be Neutral (> −10 is "not Distrusted")? This document uses > −10.
9. **Voice budget.** Act II's critical-path dialogue (30 min of D at 150 wpm, less 10% for acting)
   is roughly 4,000 spoken words, plus cutscene lines; the side content adds about as much again.
   Placeholder text-to-speech is assumed until voice casting.
10. **A real 9th-century detail check** (judicial combat in Wessex, the Pax at a royal Mass, a
    chirograph-style second copy of a charter) is covered by in-fiction lines; a history reader
    should still look over Ch 9.

---

## 16. New flags

New flags introduced by this document (all prefixed `a2_`; story bible rule C2).

| Flag | Type | Set where | Read where | Meaning |
|---|---|---|---|---|
| `a2_lodging` | string: `minster` / `beornoth` / `hostages` | Ch 6 beat 3 (by the identity claim) | the hub (bed, who wakes you); SQ9 start; Ch 9 beat 1 location | where you sleep in Act II |
| `a2_yard_test_won` | bool | Ch 6 beat 4 | SQ8; Ch 8 ride; Ch 9 boss ("Third touch!"); Ch 10 King route puzzle | beat Beornoth in the yard |
| `a2_hammer_on_altar` | bool | Ch 6 beat 5 (accept, carrying `thor_hammer`) | Ch 6 beat 7 (returned); Ch 8 Eydis; Ch 12 Sigtrygg (proposal) | laid Thor's hammer on the baptism steps |
| `a2_objected_to_release` | bool | Ch 6 beat 7 (thrall path) | Ch 10 Wynstan's "remembers" line; Act III (Wynstan leaving) | objected to Wynstan's collar being struck off |
| `a2_heard_gate_boots` | bool | Ch 6 beat 9 (rumour) | Ch 7 Wynstan line; Ch 10 dawn line | heard of Ceolberht's new boots |
| `a2_leofrun_promise_kept` | bool | Ch 7 beat 3 ("Goodnight, wolf-queen.") | SQ10 meeting 1; Ch 10 Leofrun route dawn line; Ch 16 | kept the Prologue promise |
| `a2_bassa_alive` | bool | Ch 7 beat 8 | Ch 7 2-of-3 rule; Ch 9 bribe | Bassa survived the tannery |
| `a2_bassa_fled` | bool | Ch 7 beat 8 ("go home to her") | Ch 9 bribe (Tidwine instead); Act IV (proposal) | Bassa ran north |
| `a2_tette_found` | bool | Ch 7 beat 9 | Ch 7 2-of-3 rule | accused the right herb-wife |
| `a2_poison_accused_early` | bool | Ch 7 end choice | Ch 9 scriptorium (no Cynewald), Witan last word (+5 not +10) | accused Cynewald before the King in Ch 7 |
| `a2_kolbeinn_spared` | bool | Ch 8 beat 4 (Shove) | Ch 13, Ch 14 | shoved Kolbeinn back unhurt |
| `a2_kolbeinn_wounded` | bool | Ch 8 beat 4 (Strike) | Ch 13, Ch 14 | struck Kolbeinn |
| `a2_translated_straight` | bool | Ch 8 branch C (2+ True) | Ch 8 Beornoth's look; Act III (proposal: Beornoth trusts your translations) | translated honestly in the bargain |
| `a2_skuli_dead` | bool | Ch 8 branches B and C (jetty or pen) | Ch 10 King route final; Ch 12 (proposal) | Skuli the Crow is dead |
| `a2_theft_bloody` | bool | Ch 9 beat 4 (a lethal takedown in the guest-hall) | Ch 9 Witan R1; Ch 10 Leofrun route bark | killed one of Osric's men stealing the charter |
| `a2_hild_spared` (**NEW**, audit pass 2) | bool | Ch 8 beat 3 (picket 2: Hild yields and is spared) | Ch 8 Scene 8 (Eydis's first line); D1 talk 10 (side-content 10.1) | Eydis's shieldmaiden Hild lived |
| `a2_thief_confessed` | bool | Ch 9 beat 4 (defence; a knife taken alive) | Ch 9 Witan R3 and last word | a hired knife named Cynewald |
| `a2_case_strength` | number 0–3 | Ch 9 beat 7 (Witan favour) | Ch 9 Crown reward; Ch 10 verdict line, door thegns; Act III (proposal) | how well the Witan was convinced |
| `a2_cynewald_hanged` | bool | Ch 9 beat 7 (poison card kept for the Witan, trail `steward`) | Ch 10 Leofrun route; Act IV | Cynewald was seized and hanged on 30 December |
| `a2_waldric_spared` | bool | Ch 9 beat 9 | Ch 10 door and King route; Act III (proposal) | spared Osric's champion |
| `a2_eydis_escaped` | bool | Ch 10 (Eydis moment; only if `a2_eydis_captured`) | SQ15, Ch 13 | the captured Eydis broke out and spared you |
| `a2_watch_tally_found` | bool | Ch 10 route (optional; item `watch_tally`) | Ch 10 dawn (`Crown +5`); Ch 11 (Eadric's trust) | found the tally of the sold watch |
| `a2_cenwulf_north` | bool | Ch 10 dawn (`cenwulf_freed` and at court) | Ch 15 opener (Cenwulf inside Haldwick) | Cenwulf went home to watch Haldwick |

**Extended value of a story bible flag:** `a2_witness` gains `self` (A2-12), set in Ch 9 beat 2;
read in Ch 9 (favour −10) and the Epilogue.

**Story bible flags this document sets (where exactly).**

| Flag | Set in this document | Read in this document |
|---|---|---|
| `a2_ashby_held` | Ch 6 start (from `ch5_held_*`) | Ch 6 lines only (no faction change) |
| `a2_cuthwine_vouched` | Ch 6 beat 2 (`ch5_spared_scout`) | Crown +5; Ch 7 witness; Ch 9 R3 |
| `a2_claimed_aldric`, `a2_claimed_ulfr`, `a2_honest_with_eadric`, `a2_identity_backed` | Ch 6 beat 3 | Ch 7, Ch 8, Ch 9 favour, Ch 10 verdict |
| `a2_baptized_true`, `a2_baptized_false`, `a2_baptism_refused`, `a2_lied_to_wynstan` | Ch 6 beats 5–6 | Ch 8 Eydis, Ch 9 Pax and blessing |
| `a2_horse_returned` | Ch 6 beat 2 | Ch 8 ride |
| `a2_played_along`, `a2_pushed_osric`, `a2_osric_warned`, `a2_met_leofrun` | Ch 7 beats 2–3 | Ch 7 variant, Ch 9 guards, drinking, R2, thieves' night |
| `a2_poison_trail` | Ch 7 beat 9 | Ch 9 last word |
| `a2_eydis_captured`, `a2_eydis_freed`, `a2_eydis_bargain`, `a2_beornoth_covered`, `a2_eydis_witness` | Ch 8 beats 5–7 | Ch 9 witness, Ch 10 Eydis moment, Skuli's taunt |
| `a2_stole_osric_charter`, `a2_witness`, `a2_ring_how`, `a2_champion_beaten` | Ch 9 beats 2–4, 9 | Ch 9 Witan; Ch 12 |
| `a2_saved_king`, `a2_saved_leofrun`, `a2_saved_wynstan`, `a2_monks_died`, `a2_knows_gate_leak` | Ch 10 beats 5–8 | Ch 10 dawn |
| `a2_tafl_1`, `a2_tafl_2`, `a2_farm_raid_1`, `a2_farm_raid_2` | B2, B3 | B1 lines, Folk |
