# The Wolf of Two Bloods: Act IV Mission Design and the Endings, "Haldwick" (Chapters 14–16 and the Epilogue)

**Status:** build design, version 1 (Unity planning). **Owner:** mission design, Act IV and endings.
**Binding sources:** [`story-bible.md`](story-bible.md) (names, ids, flags, dates and the ending rules; it
wins every disagreement) and [`playtime-budget.md`](playtime-budget.md) (minute targets). Canon sources:
[`../storyline.md`](../storyline.md), [`../dialogue-scripts.md`](../dialogue-scripts.md) (Scene 10 "Blood
Price" is used here in full), [`../combat-and-skills.md`](../combat-and-skills.md) (siege variant 2.8,
Hrolf boss 1.10, companions 2.6, capstones 3.3–3.5). Sibling designs: [`act1-missions.md`](act1-missions.md)
(the Haldwick 867 layout, which Act IV must match) and [`act2-missions.md`](act2-missions.md) (Act II flags
that Act IV reads), and [`act3-missions.md`](act3-missions.md) (the Act III hand-off, section 14).

This document is what Act IV and the six endings are built from: the Northumbria road hub, the muster,
the six ways into Haldwick, the duel with Hrolf, the standoff with Osric, "Who are you now?", the ending
resolver, every ending's cutscene and playable epilogue, and the fates of every major character. Act IV
has no prototype scenes (the browser prototype stopped at the end of Act I), so every scene here is new;
Prologue and Act I names, flags and lines are reused wherever Act IV calls back to them, and Scene 10 of
`dialogue-scripts.md` is kept line for line except where canon change C1 ("sixteen years") applies.

| Chapter | Title | Critical path (budget) | Critical path (this doc) | Optional content it unlocks | Intensity |
|---|---|---|---|---|---|
| 14 | The Road North | 22 | **22** | **74** (SQ19 28, SQ20 12, SQ21 11, D1 11, D2 8, D3 4) | 3 calm → build |
| 15 | The Siege of Haldwick | 35 (every route 35 ± 2) | **35 on every one of the six routes** | 0 | 5 peak (the biggest set piece in the game) |
| 16 | Blood Price | 28 | **28** | 0 | 5 peak |
| Epilogue | Endings | 20 | **20 on every ending** | 0 | 1 calm |
| **Act IV + Epilogue** | | **105** | **105** | **74 all / 48 typical** | |

Every chapter hits its budget exactly; every branch lands within ± 2 minutes of its chapter target and
every Ch 15 route within 35 ± 2 (section 10; the "Let the saga end here" path is shorter by design, 7.11);
each chapter's type mix matches the budget row (section 11).

---

## Contents

0. [How to read this document](#0-how-to-read-this-document)
1. [Act IV at a glance](#1-act-iv-at-a-glance)
2. [Systems new or changed in Act IV](#2-systems-new-or-changed-in-act-iv)
3. [The Northumbria road: the Act IV hub](#3-the-northumbria-road-the-act-iv-hub)
4. [Haldwick in 884: the level for Ch 15, Ch 16 and the Epilogue](#4-haldwick-in-884-the-level-for-ch-15-ch-16-and-the-epilogue)
5. [Chapter 14: The Road North](#5-chapter-14-the-road-north)
6. [Chapter 15: The Siege of Haldwick](#6-chapter-15-the-siege-of-haldwick)
7. [Chapter 16: Blood Price](#7-chapter-16-blood-price)
8. [The Epilogue and the six endings](#8-the-epilogue-and-the-six-endings)
9. [Act IV side content: SQ19–SQ21 and activities D1–D3](#9-act-iv-side-content-sq19sq21-and-activities-d1d3)
10. [Branch timing check](#10-branch-timing-check)
11. [Minute summary against the budget](#11-minute-summary-against-the-budget)
12. [Build notes for Unity](#12-build-notes-for-unity)
13. [New ids: characters, places, items, enemies](#13-new-ids-characters-places-items-enemies)
14. [Flags this document needs from Act III](#14-flags-this-document-needs-from-act-iii)
15. [Open questions](#15-open-questions)
16. [New flags](#16-new-flags)

---

## 0. How to read this document

### 0.1 Minutes and their assumptions

Every minute uses the assumptions in `playtime-budget.md` section 1. The ones used most:

| Assumption | Value | Source |
|---|---|---|
| Player | first playthrough, Warrior (Normal), watches cutscenes, explores modestly | budget 1.1 |
| Voiced dialogue | 150 words per minute, +10% for camera and acting; a D minute ≈ 128 spoken words, a K minute ≈ 90 | budget 1.3; act1 2.3 |
| Choices | ordinary 10 s, key 30 s, major 60 s (Osric's fate, "Who are you now?"), timed 6–8 s | budget 1.3 |
| Movement | walk 1.5 m/s, crouch 1.0, jog 3.5, sprint 6 (8 s), canter 9, trot 5, coble (rowing boat) 2.5 m/s | budget 1.2; act1 2.1 |
| Encounter lengths (first successful try) | skirmish 1.2–1.6 min; large skirmish 3.2; duel 1.2–1.5; boss three phases 7; shield-wall small 2.5, large 6–7 (here split into segments of 1.7–5 min); stealth short 1–2.5, medium 3.3–5, long 10–13 | budget 1.4 |
| Retry factors (already inside every C, S, W minute below) | skirmish ×1.25; duel and boss ×1.4; stealth ×1.2; shield-wall ×1.2 | budget 1.5 |
| Debate rounds (Parley) | one round ≈ 2 min: ~150 words of argument and counter + 1 key choice (30 s) + crowd reaction | Ch 4 Thing debate (act1 8.4), scaled |
| Menus | ~1 min per chapter, inside the Explore column | budget 1.6 |
| Checkpoints | at least one every 3 minutes of action | budget 1.5 |

A beat's **Min** column is what an average player spends; its **Assumptions** column shows the arithmetic.
Half minutes are used so that a chapter's beats match the budget's type columns exactly.

### 0.2 Type codes

From `playtime-budget.md` section 3: **E** explore / travel / menus, **C** combat, **S** stealth,
**W** shield-wall, **D** dialogue and choices, **K** cutscenes, **I** puzzles / investigation.

### 0.3 Notation

| Notation | Meaning |
|---|---|
| `a4_flag` | a story flag (story bible section 6); flags new in this document are listed in section 16 |
| `{IF cond}` | the line or block plays only if the condition is true |
| `Crown +10` | faction change (clamped −100..+100); tiers from story bible 4.2 (Sworn ≥ 75, Honoured ≥ 40, Trusted ≥ 10, Neutral −9..9, Distrusted ≤ −10, Hostile ≤ −40, Blood-Enemy ≤ −75) |
| `Name +1` | Name meter (positive = Aldric, negative = Ulfr) |
| `bond.eydis +1`, `trust.cenwulf −1` | bond and trust counters |
| **NAME:** line | spoken line; *(italics)* stage directions; **(N)** spoken in Norse, subtitled; **(E)** English; *Latin* in italics |
| **PLAYER** | the hero; the name shown follows `state.playerName` (Aldric or Ulfr, from the Name band at the start of each chapter) |
| `cs_ch15_postern` | a cutscene id; `dlg_ch15_postern` a dialogue scene id; `enc_ch15_yard` an encounter id; `evt_` an ally support event |
| "Kin ≥ 40" etc. | the value in the **muster snapshot** (2.1) when the text is about Ch 15–16 allies; the live value elsewhere |

### 0.4 Unity systems named in the beat sheets

Every system reports seconds to the `PlaytimeTracker` under the type code in brackets (budget 7.1).

| System | Type | What it does in Act IV |
|---|---|---|
| `PlayerController` / `TraversalController` | E | third-person movement, climb, crouch, ladders, the sea stair, the cave chimney; Cinemachine 3.x `CinemachineCamera` follow rig |
| `RideController` | E | canter, trot, mounted walk-and-talk, herding (SQ19 sheep) |
| `ShipDeck` | E/W | walkable longship deck with sway (sea assault, Ch 15), oar rhythm |
| `CombatDirector` | C | real-time melee with attacker tokens, waves, morale and surrender (combat doc 1.8), wounds |
| `BossDirector` | C | Hrolf's three phases, falling beams, the death screen (2.6, 2.7) |
| `StealthDirector` | S | visibility and noise, guard states, takedowns, language bluff, hounds (new: scent cones) |
| `ShieldWallDirector` + `SiegeKit` | W | the wall (combat doc Part 2) plus the ram, ladders, Shield-Roof on a deck, gate holds, murder holes (2.3) |
| `MusterService` | — | the faction snapshot at the map table; sets `a4_allies_*`, `a4_sworn_*`, `a4_enemy_*`, route availability (2.1) |
| `RouteDirector` + `RouteDef` | — | loads the chosen Ch 15 route and its support events (2.2) |
| `AllyEventDirector` | — | plays support events as live in-world moments (no loss of control) and applies their effects |
| `ParleyDuel` | D/I | the Parley route's speech duel, built on Ch 4's Thing debate system (2.4) |
| `StandoffController` | I | the solar: Osric's gaze, positioning, proofs (2.5) |
| `DialogueRunner` + dialogue camera | D | voiced lines, choices, timed choices, walk-and-talk |
| `CutscenePlayer` | K | Unity Timeline + Cinemachine; every cutscene skippable |
| `InvestigationSystem` | I | the map table, tide reading, the gate windlass, tracking, the rune-stone words |
| `EndingResolver` | — | the story bible 7.2 rules, in order (2.8) |
| `EpilogueDirector` + `FateCardDef` | K/E/D | the ending cinematic, the playable vignette and the saga cards (2.9) |
| `FactionService`, `StoryState`, `NameMeter`, `CheckpointService`, `PlaytimeTracker`, `BarkSystem` | — | standings, flags, Name, checkpoints, telemetry, barks |

---

## 1. Act IV at a glance

### 1.1 The act in one paragraph

Act IV is the homecoming, and it is built so that **everything the player did comes back as people**.
At the Thing-field outside Jorvik, where Ulfr once argued about war, envoys come or do not come: Danish
longships, Arnbjorn's war-band, the King's thegns and a battering ram, the bishop's banners, fishermen
who know a cave. On the road north the player finds his father's last sworn men, each of whom asks to see
the scar. On the moor above Haldwick, at a map table carved from driftwood, the player learns the act's
twist: **the gate his family was destroyed through is the gate his father's men will open for him**. On
Midsummer Eve he takes Haldwick by one of six routes that his standings have earned (the postern, the
sea-cave, the longships, the full siege, the parley, or a desperate frontal assault), with every ally he
did not choose appearing as an event inside the route he did. Then the same hall, the same fire, the same
high table: Hrolf, with Eydis at his side or alone; Osric in the solar with a knife, or with Leofrun
beside him, asking to be told he was wrong; and, at dawn on the walls, the question the whole game has
been asking. The Epilogue shows what the answer, and every earlier choice, made of Haldwick.

### 1.2 Chapter table

| Ch | Title | Dates | Location ids | Critical (E C S W D K I) | Key choice (flags) | Twist or reveal |
|---|---|---|---|---|---|---|
| 14 | The Road North | 26 May – 22 June 884 (muster 26 May; Tees 30 May; camp on the moor from 2 June) | `jorvik` (Thing-field), `northumbria_road`, `tees_crossing`, `haldwick_siege_camp` | 22 (8 4 0 0 6 3 1) | the route (`a4_route`); food (`a4_food`); the harbour village (`a4_village`) | **twist 6 set up: the postern** (with Oath-Tokens 4+) |
| 15 | The Siege of Haldwick | Midsummer Eve, 23 June 884, ~22:00 to ~02:30 | `haldwick` and sub-areas, `haldwick_siege_camp` | 35 on every route (route mixes in 6.1) | inside each route (Cynewald, Ceolberht, the parley, the frontal price) | **twist 6 played: the postern** (postern route) |
| 16 | Blood Price | the same night and dawn, 24 June 884, ~02:30 to ~04:40 | `haldwick_hall`, `haldwick_solar`, `haldwick_walls` | 28 (2 10 0 0 7 7 2) | Osric's fate (`a4_osric_fate`); "Who are you now?" (`a4_final_*`) | Osric's confession in front of Leofrun |
| Epilogue | Endings | Midsummer Day 884 to Yule 884; Hall coda 900 | `haldwick` and ending-specific | 20 (4 0 0 0 6 10 0) | — | **twist 7: Wynstan's chronicle** (Hall of Two Peoples) |

Ages in June 884 (story bible 1.3): Aldric 25, Leofrun 20, Eydis 22, Sigtrygg 52, Hrolf 46, Osric 54,
Wynstan 26, Cenwulf 69, Beornoth 39, Wulfgar 55, Beorhtel 71, Ecca and Ebba 47, Saewine 13, Cola (new) 17.

### 1.3 Pacing across the act

```
Intensity  5 |                         ########## Ch15   ######## Ch16
           4 |
           3 |  ######## Ch14
           2 |  (hub: SQ19-21, D1-D3)
           1 |                                                      ###### Epilogue
             +---------------------------------------------------------------------
               muster -> ride -> Tees -> HUB OPEN -> council | no hub after this point
```

Ch 14 is the calm opening of the act (budget section 6): a muster, a ride with the army, one fight and
then the Northumbria road opens as a hub for the side quests. The war council is the **point of no
return** (the game warns and lists unfinished Act IV content). Ch 15 and Ch 16 then run back to back with
no hub, as the budget requires ("none, keeps momentum"), and the Epilogue lets the player breathe.

### 1.4 What Act IV reads from earlier acts (inputs)

| Input (flag or counter) | Where Act IV reads it | What changes |
|---|---|---|
| Faction values (all five) | Ch 14 muster (envoys), Ch 14 map table (snapshot) | allies, routes, enemies and support events (2.1, 2.2) |
| `oath` (0–5) and the token flags (`cenwulf_freed` / `_bought`, `sq_cliffs_revealed`, `sq_hermit_sobered`, `sq_oaths_*`, `sq_ships_cenwulf_found`) | Ch 14 council; Ch 15; Ch 16 dawn | 1–3: those retainers fight with you; 4+: the postern route; exactly 4: one old retainer falls on the postern route; 5: no losses and the Oath of Haldwick scene |
| `cenwulf_freed` / `_bought` / `_sold`, `a2_cenwulf_north`, `trust.cenwulf` | Ch 14 council (who opens the postern), Ch 15, Ch 16 dawn fallback, Epilogue | `a4_cenwulf_inside` |
| `a3_sigtrygg_forgiven` / `_rejected` / `_killed` / `_captive`, `a3_pleaded_for_sigtrygg`, `bond.sigtrygg`, `a3_grey_ships_turned` | muster (who leads the Kin), night before, Ch 16 option 5 and the survival roll, Epilogue | `a4_sigtrygg_present`, `a4_sigtrygg_died` |
| `bond.eydis`, `eydis_romance`, `sq_eydis_deserted` / `_spy`, `a3_eydis_dueled_champion`, `a2_eydis_*` | muster, night before, Ch 15 Eydis duel (Kin Hostile), Ch 16 "Together?", Epilogue | `a4_eydis_with_you`, `a4_eydis_together` |
| `a2_saved_leofrun`, `a3_leofrun_taken` / `_went`, `sq_letters_told_truth` / `_agent` / `_betrayed`, `bond.leofrun`, `a2_leofrun_promise_kept`, `pro_promised_leofrun`, item `mother_brooch`, `memories` | Ch 15 start (`a4_leofrun_knows_truth`), Ch 15 agent event, Ch 16 standoff variant and fate option 4, Red Ground stone, Epilogue | |
| `a3_wynstan_left`, `a3_wynstan_faith_broken`, `trust.wynstan`, `monastery_burned`, `sq_gospel_done`, `hub_s_wrote_aldric` / `_ulfr` / `_both`, `ch5_wynstan_name_*` | Ch 16 Church option and dawn; the Hall coda (the chronicle's title is the name Wynstan wrote for you in Act I) | |
| `sq_wager_won`, Crown tier, `a2_yard_test_won` | Beornoth's presence (every battle if `sq_wager_won`), the siege route, Epilogue | |
| `bjarki_dead` / `bjarki_spared` / `lost_to_bjarki`, `sq_feud_*` | Ch 15 parley (Bjarki speaks), great-door duel, Ch 16 Hrolf's taunt and last words | |
| `a2_cynewald_hanged`, `a2_ring_how`, `a2_bassa_fled`, `a2_played_along` / `a2_pushed_osric` / `a2_osric_warned`, `pro_took_osric_penny` | Ch 15 (Cynewald at the postern; Tidwine at the stables), Ch 16 Osric's lines, SQ20 Radbod | |
| Items `boar_ring`, `charter`, `mother_brooch`, `grey_wolf_axe`, `haldwick_sword` | Ch 16 standoff proofs; Hrolf recognises the sword | |
| `sq_thrall_helped`, `sq_cliffs_revealed` / `_betrayed` / `_lantern`, `sq_ferry_recruited` / `_wulfmaer`, `spared_saxon_boy`, `a3_fen_archers` | muster Folk envoy; sea-cave guide; the postern signal; archers | |
| `sq_raven_recruited` | Ch 15 (Thrand's Berserk Charge, may die) | `a4_thrand_dead` |
| `a3_camp_strength` (0–8) | Ch 15 Line Strength (+2 per point) and troop count on screen (+5 men per point) | |
| `a2_saved_king`, `a2_case_strength`, `a2_knows_gate_leak` | Ch 14 Crown envoy lines | |
| `monastery_burned`, `monks_freed`, `a2_monks_died`, `a2_baptized_*`, `a3_baptism_exposed` | Church envoy, Osric's priest, Epilogue | |
| `name` (Name meter), capstones (Wolf of Two Bloods, Odin's Chosen, Shield of the Kingdom) | lines; "Both" availability; Red Ground stone | |
| Prologue callbacks: `pro_asked_grandfather`, `pro_postern_hwita` / `_ran` / `_screamed`, `pro_promised_leofrun`, `pro_hwita_trick`, `pro_confessed_cake`, `pro_took_osric_penny`, `scar_given`, `name_said` / `stayed_silent` / `spat_at_sigtrygg` | Ch 15 postern thought; Ch 16 memory echoes and the standoff; SQ19 (the scar); SQ20 (Radbod) | |

### 1.5 Canon changes made in this document

Everything else in the source documents is kept. Each change below is deliberate.

| # | Change | Was | Why |
|---|---|---|---|
| A4-1 | Osric's speech says **"Sixteen years of peace on this coast"**; Hrolf says "sixteen years" where he counts. | "Fifteen years" (Scene 10) | Story bible C1. |
| A4-2 | The **muster snapshot** that decides allies is taken at the **war council map table** (end of Ch 14), not when the envoys arrive at the start of the chapter. The opening muster shows who is coming by the standings at that moment; the final roll is called at the map table. | "checked once, at the Ch 14 muster" | The Act IV side quests (SQ19–SQ21) and D-activities change standings and Oath-Tokens; they must count. |
| A4-3 | If several routes are unlocked, the player **chooses one** at the map table; every other ally who came appears as a **support event** inside the chosen route (2.2). The frontal assault can always be chosen, with or without allies. | "depends on which allies came" | Lets the player pick the fantasy (stealth, ships, siege, words) without losing what the other allies earned. |
| A4-4 | The **sea assault** is also unlocked by SQ20's Frisian fleet (`sq_ships_outbid` or `sq_ships_blackmail`), not only by Kin Honoured. | Kin Honoured only | SQ20 is "Ships for Silver"; the bible lists its flags as read by "Ch 15 sea routes". |
| A4-5 | **Postern opener fallback:** Cenwulf if `a4_cenwulf_inside`, otherwise Wulfgar. If Wulfgar was never reached in SQ19 (`sq_oaths_wulfgar` false) but the player has 4+ tokens, the old men carry word to him at the council (Wulfstan's boat or Beorhtel's grandson); he opens the gate, and the sword **Haldwick** is given at dawn instead of before the siege. | "otherwise Wulfgar" (unconditional) | Six token sources allow 4+ tokens without Wulfgar; the route must still open. |
| A4-6 | On Midsummer Eve, Cenwulf gets **inside the burh** as Wulfgar's hooded, "deaf" striker, carrying charcoal for the siege forge in the yard. The postern is opened by **a hooded old man**, the mirror of 867. | unstated | The postern is in the burh wall; the village is outside it. The mirror is the act's emotional payoff. |
| A4-7 | "Eydis can become a boss" (Kin Hostile) is a **duel in Ch 15**; she always survives it (dragged off by her crew at low health). | "can become a boss" | She must live for the Kinslayer's "Eydis swears vengeance". |
| A4-8 | Sigtrygg's "hidden roll" is **seeded per save and documented** (base 30%, +20% Kin Honoured, +15% Kin Sworn, +20% `bond.sigtrygg` ≥ 3, +10% `a3_grey_ships_turned`, cap 85%). It is rolled once when the option is chosen; reloading does not change it. | hidden roll on Kin standing | The story bible gives `bond.sigtrygg` 3+ a bonus; a seeded roll stops save-scumming and lets testers reproduce it. |
| A4-9 | If Leofrun does not already know the truth, she **hears it from Osric himself** in the solar (the "beside him" variant, 2.5). This sets `a4_leofrun_learned_in_solar`, which does **not** unlock her killing him. | she stands beside him "confused" | The canon speech is a confession; she cannot unhear it. Only a sister who already knew and loves Aldric completely (bond 5) is ready to kill. |
| A4-10 | **Red Ground on the frontal route** (every faction below Trusted): the player fights Hrolf and decides Osric's fate as normal; the dawn scene becomes the death scene. Leofrun asks "Who are you now?" and he dies before he can answer; the stone answers for him (story bible 7.4). `a4_final_*` stay false. | "you die of your wounds at dawn" | Keeps the question in the game's last scene on every path. |
| A4-11 | **"Who are you now?" speaker fallbacks** when Eydis or Wynstan is absent (7.8). | both always present | They can be dead, gone or enemies (Scene 10 note). |
| A4-12 | In the Hall of Two Peoples, **Wynstan writes the chronicle even if he left in Act III**: he arrives at the gate at Easter 885 ("I heard there was a hall that needed a chronicler"). | "Wynstan (if still with you)" | Twist 7 is the best ending's payoff and must not be lost to an Act III choice the player has already paid for. |
| A4-13 | The muster takes place on **Jorvik's Thing-field** (the Ch 4 location), where Ottar the Law-Speaker hears the envoys. | unstated | The bible lists Ottar and the Jorvik volva for Act IV; the callback frames the act. |
| A4-14 | Haldwick gains three named parts needed by the routes: the **main gate** (south wall, gate tower), the **harbour gate** and **sea stair** (east wall), and the sea-cave's **cut stair** into the bakehouse cellar. The 884 layout follows the Act I *map* (solar stair at the west end of the dais; kitchen passage and bakehouse at the east end); see open question 1. | not specified | Sea assault and sea-cave routes need a way in; the hall itself is unchanged. |
| A4-15 | **Leofrun's shield-wall companion role** (combat doc 2.6) is not used: she is inside Haldwick on every path. Instead, if `sq_letters_agent` and she knows the truth, she acts as your **agent inside** (drugged ale for the gate watch: a support event). | Leofrun "Act IV only, behind the line" | Story bible: in Act IV she is in Haldwick (taken or went). |
| A4-16 | **Why Midsummer Eve:** the lowest spring tide of the summer opens the sea-cave, and Osric's garrison keeps the Midsummer fires and drinks. Cenwulf and Wulfstan both advise it at the council. | date given, no reason | A reason the army waits three weeks on the moor (and room for the hub). |
| A4-17 | **Frontal route casualties** are defined: Kolbeinn (if with you), Thrand (if recruited) and the eldest old retainer present. | "some companions may die" | Story bible: Kolbeinn "lives unless the frontal assault"; Thrand "may die in his Berserk Charge". |
| A4-18 | SQ20 **betrayal is deterministic:** Radbod betrays only on the blackmail route and only if no watcher is left aboard his ship. | "he may betray you later" | A visible rule the player can act on. |
| A4-19 | Osric fate **"Give him to the Church"** is offered if Wynstan is present **or** Church ≥ 10; without Wynstan the player speaks the line. | Wynstan's line only | Wynstan may have left (Act III). |
| A4-20 | The **Lord's mail** (combat doc 1.7, "Act IV reward") is Eadwulf's own mail, kept wrapped in fleeces by Beorhtel and given in SQ19. | reward unplaced | Gives the unique armour a story. |
| A4-21 | Act IV adds **Folk-negative and Folk-positive choices** (food for the army, the harbour village, the Tees guides, sparing or killing the surrendered). | none | Keeps the Kinslayer (Folk ≤ −10, bible C16) and the Hall (Folk ≥ 40) reachable at the end of the game (story bible 7.2 note), and gives the common people a voice in the finale. |
| A4-22 | **Ceolberht**, the gate-captain who sold Cyneburh's gate (Act II), commands Haldwick's gate tower; **Tidwine** the groom (Act II) works Haldwick's stables. | Act II open questions 1 and 5 | Answers both questions and lets the act rhyme: the man who sells gates meets the man whose gate was sold. |
| A4-23 | After Hrolf falls, the player chooses what to do with **Bone-Breaker**: take it, burn it in the hall fire, or give it to Eydis. | "taken after the final duel" | A ten-second identity choice; the axe is the bible's item `bone_breaker_axe`. |
| A4-24 | With **exactly 4 Oath-Tokens**, one old retainer falls at the gate tower on the postern route; with 5 none do. | 4+: route; 5: "no friendly losses" | Makes the bible's 4-versus-5 difference something the player sees. |
| A4-25 | The **Parley cannot fail**: its result is graded `great` / `good` / `poor`, and a poor result adds a fight instead of ending the route. | "win and the defenders leave" | No dead end in the finale. |
| A4-26 | **Red Ground deaths and bearers:** on the "Let the saga end here" path Cenwulf dies in the hall beside you (as the bible says); on the frontal Red Ground path (death at dawn on the wall) he dies **holding the hall door** during the Hrolf fight, and Beornoth (if present) carries the body **down from the wall**. | Cenwulf "dies in the hall beside you"; Beornoth "carries your body out of the hall" | On the frontal path the hero dies at dawn on the wall (bible 7.2), not in the hall. |
| A4-27 | **"Leofrun marries for love"** (Lord, Hall) is made concrete: she chooses **Wilfrith the Aetheling** herself if live Crown ≥ 40 (he wrote to her every week of the summer); otherwise "a man of her own choosing", unnamed. | "marries for love"; Wilfrith "married to Leofrun only in endings where she chooses him" | Gives the card a face without contradicting the bible. |
| A4-28 | With **Kin Hostile**, Eydis duels you only on the loud routes (sea, siege, frontal). On the stealth routes she patrols the harbour wall and, if she sees you, **lets you pass** once (`a4_eydis_let_pass`); she is absent from the parley. | "Eydis can become a boss" | A duel needs an open arena; her hesitation is a strong beat for the Kinslayer and Wolf Alone epilogues. |
| A4-29 | **Red Ground (frontal):** the unspoken dawn answer nudges the stone's name by one Name point (Aldric +1, Ulfr −1) **for the stone only**. | bible 7.4 uses the Name meter only | The player's last choice should still count, even when he cannot say it. |
| A4-30 | **Act IV force size.** Act III hands over 300 / 450 / 600 men by `a3_whitestone_margin` "for Ch 14 to tune". After the Peace of Whitestone that host goes home; the men who follow the player north are his **own retinue: 30 / 45 / 60** (narrow / clear / crushing), plus `a3_camp_strength` × 5 fen recruits, plus the faction contingents of 2.1. | 300–600 men | Keeps Act IV's battles about faction choices (the act's design goal) and within what a 200-agent crowd can show. |

### 1.6 Faction and Name changes available in Act IV

These keep every ending reachable at the end of the game and show the player that Act IV choices still
count. Values are applied immediately (the snapshot is taken at the map table, 2.1).

| Where | Choice | Effect |
|---|---|---|
| Ch 14 muster | Feed the army: buy (`a4_food = bought`) / take from the villages (`taken`) / ask the villages (`given`, needs Folk ≥ 10) | −100 silver / `Folk −20`, `Army +5` / `Folk +5` |
| Ch 14 Tees | Osric's two Saxon guides at the outpost: spare / hang | `Folk +3` / `Folk −5`, `Army +2` |
| Ch 14 map table (sea, siege, frontal routes) | The harbour village: warn it to leave / fire it for smoke cover / leave it be | `Folk +5` (defenders forewarned: +1 archer group) / `Folk −30`, `Army +5`, `Church −5` (−1 archer group) / none |
| SQ19 | each retainer found | Oath-Token; `Folk +2` each |
| SQ20 | outbid / blackmail / free Folkmar's thralls | none / `Folk +10` / `Folk +5`, `Army −3` |
| SQ21 | protect Cola / use him as bait | `Folk +10` / `Army +5`, `Folk −20` |
| D2 | each outpost cleared | `Folk +2` |
| Ch 15 (all fights) | spare or kill those who surrender (combat doc 1.8) | `Folk +1` / `Army +1` each; Folk capped at +5 and Army at +10 per chapter |
| Ch 15 postern | Cynewald: kill / let go / bind for the King | `Army +2`, `Folk −2` / `Folk +2`, `Crown −3` / `Crown +5` |
| Ch 15 (postern, siege) | Ceolberht: hang / spare / pay him | `Army +2` / `Folk +2` / −50 silver |
| Ch 16 | Bone-Breaker: take / burn / give to Eydis | `Name −1`, `Army +3` / `Name +1`, `Church +2` / `bond.eydis +1`, `Kin +3` |
| Ch 16 | Osric's fate | Scene 10 Part B values (7.6) |

The largest Folk swing available in Act IV is **+48** (given food +5, spare guides +3, warn the village +5,
SQ19 ×3 +6, SQ20 blackmail +10, SQ21 protect +10, D2 ×2 +4, spared surrenders +5) or **−77** (taken food −20,
hang guides −5, fire the village −30, SQ21 bait −20, kill Cynewald −2), so a player can still cross the Hall
threshold (Folk 40) or the Kinslayer threshold (Folk ≤ −10, story bible C16) in the last act. These values
follow the Folk rebalance of story bible C15 (audit F05): in faction model v2 the median end Folk is 46 and
Folk ends at −10 or lower in 10% of random runs.

---

## 2. Systems new or changed in Act IV

### 2.0 From the original combat document to real-time third person: what changed for Act IV

`act1-missions.md` section 3 already adapted the core combat, stealth and shield-wall rules. These are the
Act IV-specific changes to `combat-and-skills.md`.

| Rule in combat-and-skills.md | Change for the 3D game | Why |
|---|---|---|
| 2.8 Siege variant: six routes, one gameplay paragraph each | Each route is a full 35-minute level (section 6) built from the same `L_haldwick_884` scene with route layers; allies the player did not choose become **support events** (2.2) | Six levels from one scene keeps the art cost to one Haldwick |
| Postern: "pure stealth, small team, no shield-wall" | kept; the small team is the player and **two chosen companions** who follow your stance (`CompanionAI` stealth mode: they crouch when you crouch, take the second guard on a double takedown, never trigger detection on their own) | AI that can spoil stealth feels unfair |
| Sea-cave: "stealth into a close-quarters fight, then open the main gate" | kept, plus a **tide puzzle** at the start and a **gate hold** at the end | the budget gives the route I 2 and C 12 |
| Sea assault: "Shield-Roof on the beach, then a shield-wall on the sand" | Shield-Roof is raised **on the deck** during the run-in (`ShipDeck` sways; arrows and fire-pots), then the beach wall, then a **wall up the sea stair** | the stair gives the route a second, different wall |
| Full siege: "push a ram up the road behind a shield-wall; ladders" | `SiegeKit.Ram` (HP 400, advances only while your wall holds a Heave rhythm; fire-pots set it burning, a Brace-and-smother prompt puts it out); ladders are `NavMeshLink`s that defenders can push off (a kick prompt at the top) | makes "protect the ram" a verb, not a cutscene |
| Parley: "a speech duel instead of a fight" | `ParleyDuel`: four rounds before Hrolf's men, a **sway meter** per listening group, argument cards earned across the game; result graded, never failed (2.4) | the Thing debate (Ch 4) is the template |
| Frontal: "a ram with no protection, heavy losses, companions can die" | kept, with the casualties defined (A4-17) and a visible Line Strength drain while the ram is exposed | |
| 1.10 Hrolf: three phases, beams, Eydis draws his attention | kept, specified in 2.6; with Eydis he gains HP and two hirdmen so the fight is not shorter | the budget fixes the boss at 10 minutes |
| 1.10 Osric: "a timing and positioning challenge, not a fight" | `StandoffController` (2.5) with two variants (knife at Leofrun's throat, or Leofrun beside him) | the second variant follows Scene 10's `{ELSE}` |
| 2.7 Faction ally events "mainly the Whitestone Hill" | reused in Ch 15 as support events, played **live** (camera nudge, barks, a visible change in the level) rather than as cutscenes | Ch 15's K minutes are fixed per route |
| 1.12 Stealth | adds **hounds**: a scent cone (6 m, 120°) that ignores light and crouching but not wind direction (marked by the Midsummer fire smoke) | Osric keeps dogs at the postern; callback to Hwita |
| 1.6 Legendary weapons: "Haldwick" +25% damage against Osric's men | kept. Hrolf **recognises** it (a line) but takes no extra damage from it | Hrolf is not Osric's man |
| Death | dying to Hrolf offers **Retry from checkpoint** (default) or **Let the saga end here** (2.7) | story bible C10 |

### 2.1 The muster (`MusterService`) and the order of battle

**When.** The envoy scene at the start of Ch 14 shows who intends to come, from the live standings. The
**snapshot** is taken when the player confirms a route at the map table (Ch 14 beat 5). From then on
Ch 15–16 read the snapshot values `a4_muster_kin`, `a4_muster_army`, `a4_muster_crown`, `a4_muster_church`,
`a4_muster_folk` (numbers), so a standing change during the siege (a spared surrender, Osric's fate) does
not make allies vanish mid-battle. The **ending check** still uses the live values after Osric's fate
(story bible 7.1).

**Flags set at the snapshot.**

| Flag | Rule |
|---|---|
| `a4_allies_<faction>` (bible) | snapshot value ≥ 40 (Honoured or Sworn) |
| `a4_sworn_<faction>` (new) | snapshot value ≥ 75 |
| `a4_enemy_<faction>` (bible) | snapshot value ≤ −40 (Hostile or Blood-Enemy) |
| `a4_muster_<faction>` (new, number) | the snapshot value |
| `a4_cenwulf_inside` (bible) | `a2_cenwulf_north`, **or** (`cenwulf_bought` **and** route = `postern`: he is sent ahead that night) |
| `a4_sigtrygg_present` (new) | `a3_sigtrygg_forgiven` and Sigtrygg alive (he is always alive if forgiven before Ch 16) |
| `a4_eydis_with_you` (new) | not `a3_sigtrygg_killed` **and** snapshot Kin ≥ 10 **and** (`bond.eydis` ≥ 2 **or** `sq_eydis_deserted` **or** `sq_eydis_spy` **or** `a3_sigtrygg_forgiven` **or** `a3_eydis_dueled_champion`) |
| `a4_named_heir` (new) | snapshot Crown ≥ 75 (the King's charter is read at the muster when Crown is already Sworn, or brought by Beornoth's rider at the council if it becomes Sworn during the hub) |

**Order of battle: what each tier sends to Haldwick.** This is the table that makes "allied troops depend
on which factions are Sworn" concrete. Each tier includes the effects of the tiers between it and Neutral.
Troop numbers are what the player sees on the moor in `cs_ch15_eve` and what the shield-wall director
turns into Line Strength (+1 Line Strength per 5 men, cap +40 from allies).

| Faction | Trusted (10–39) | Honoured (40–74) | **Sworn (75+)** | Hostile (−40 to −74) | Blood-Enemy (≤ −75) |
|---|---|---|---|---|---|
| **Kin** | Asgeir, Kolbeinn and 10 Kin hirdmen march with you (+12 men; 2 of them fight beside you in the yard and great-door fights) | **Sigtrygg's longships:** 3 ships, ~90 men, under Sigtrygg (if `a4_sigtrygg_present`) or Eydis; unlocks the **sea assault**; on other routes: `evt_grey_sails` | **The Kin in full:** 6 ships, ~180 men; 4 Kin hirdmen join every yard and great-door fight; Eydis's Shield-Breaker recharges once per segment; Kin warriors guard the camp (no night assassins from any faction) | **Eydis's ships fight for Hrolf:** 2 ships in the harbour; the **Eydis duel** in Ch 15 (sea, siege and frontal routes); on stealth routes she patrols the harbour wall | Kin assassins attack the camp the night before (Ch 14 beat 6); a Kin war-band holds the hall yard for Hrolf (+1 wave at the great door) |
| **Great Army** | Danish sentries accept bluffs more easily (+20% bluff success in Ch 15) | **Half of Hrolf's men desert** before the battle: every Danish enemy group −1 man and its berserkers become raiders; 20 deserters join your camp; unlocks the **Parley** | **Arnbjorn's war-band** (his sons and 40 men) arrives; they fight at the great door; on the Parley route only Hrolf's 12 hearth-men stay | **Extra berserkers on the walls:** +1 berserker in every wall, gate and great-door encounter; a godi chants on the gate tower | Army assassins (night before); a Danish war-band joins Hrolf (+1 wave at the main gate or yard) |
| **Crown** | a royal letter of safe-conduct; no troops (Beornoth comes anyway if `sq_wager_won`) | **Royal thegns (60), fyrd (40), Beornoth, siege equipment** (the ram "Old Mother", 6 ladders); unlocks the **full siege**; on other routes: `evt_thegns_feint` | **The King names you heir to Haldwick** (`a4_named_heir`): +60 fyrd; Beornoth's herald reads the charter at the gate, and Osric's Saxon spearmen surrender at 50% morale instead of 25% | **No royal troops**; the King will not recognise your claim (Epilogue) | Crown assassins (night before); Ealdorman Wighelm's royal company of 20 reinforces Osric's men at the main gate (+1 wave) and reaches Haldwick at dawn to arrest you (Epilogue) |
| **Church** | monks in the camp heal for free | **Sanctuary banners**; Osric's priest Father Ceolred refuses to bless Osric's men (`cs_ch15_eve` insert); Saxon defenders start at −20 morale | **Bishop Aethelhard blesses the army in person** on the eve: +20 starting Morale; your Hold! lasts 50% longer | The bishop calls your cause sinful; your Saxon troops waver (Line Strength −10, Morale −10); Ceolred blesses Osric's men (+10 defender morale) | as Hostile, and the camp's Saxon fyrd desert (−20 men); no monk healing |
| **Folk** | villages share food: free healing in the camp, +2 bandages | **Fishermen show the sea-cave** (Saewine if `sq_thrall_helped`, otherwise Wulfstan); unlocks the **sea-cave**; on other routes: `evt_rock_archers` | **The villages rise with you:** the harbour village opens the harbour gate (`evt_harbour_rising`); +30 villagers with slings and boat-hooks | **Villagers warn Osric:** sea-cave closed; stealth routes start with the garrison at Suspicious and +2 sentries | as Hostile, and harbour villagers join the beach defence (stones from the roofs on the sea route) |

**Other forces (not faction tiers).**

| Source | Effect in Ch 15–16 |
|---|---|
| Oath-Tokens 1–3 | each retainer found fights with you as a named ally NPC: Cenwulf (spear, "Old Man's Trick"), Wulfstan (boat-hook), Ealhstan (no weapon; heals one wound per segment), Beorhtel (spear, slow), Ecca and Ebba (slings), Wulfgar (forge hammer, knocks down shields) |
| Oath-Tokens 4+ | the **postern route**; exactly 4: one retainer falls at the gate tower (A4-24) |
| Oath-Tokens 5 | postern route with no friendly losses; the **Oath of Haldwick** scene at dawn (`cs_ch16_oath`) |
| `a3_camp_strength` (0–8) | +5 men and +2 Line Strength per point (the Fen Kingdom's recruits followed you north) |
| `sq_wager_won` | Beornoth fights beside you in every battle (story bible) |
| `sq_raven_recruited` | Thrand: in the wall, enemies near him lose Morale twice as fast; Berserk Charge once per battle; dies in the frontal route |
| `sq_ferry_recruited` (Wulfmaer if `sq_ferry_wulfmaer`) or `a3_fen_archers` | 12 fen archers: the **Open Ranks** volley is available once per battle even without Command 3 |
| SQ20 fleet (outbid or blackmail) | unlocks the sea route; on other routes, Radbod's two cogs blockade the harbour (the Corpse-Gull cannot leave; Epilogue line) |
| SQ20 never done before the council (`sq_ships_sold_to_hrolf`) | Radbod sells Hrolf a ship: +1 enemy ship crew at the harbour on the sea route |
| SQ20 `sq_ships_betrayed` | Radbod sold your plan: the garrison starts at Suspicious; on the sea route his cogs turn away during the run-in (`evt_radbod_turns`, Morale −15) |
| SQ21 `sq_runaway_protected` | Cola's map: one patrol removed on every route; the solar's wall-walk door is known (Ch 16 standoff: a second approach) |
| D2 `a4_outpost_1`, `a4_outpost_2` | each removes one wall archer group; if Gallow Law (`a4_outpost_2`) is not cleared, its beacon warns Haldwick (+2 sentries on stealth routes) |
| `sq_letters_agent` and `a4_leofrun_knows_truth` | `evt_leofrun_ale`: Leofrun drugs the gate watch's Midsummer ale (gate-tower guards' sight cones −30%; the gate-tower fight has 1 fewer man) |
| `a4_cenwulf_inside` on a non-postern route | `evt_forge_holds`: Cenwulf and Wulfgar hold the siege forge in the yard and join the great-door fight |

### 2.2 Routes (`RouteDef`) and support events

**Availability** (evaluated on the snapshot):

| Route (`a4_route`) | Unlocked when | Plan presented by | Expected share (budget) |
|---|---|---|---|
| `postern` | `oath` ≥ 4 | Cenwulf (or Wulfgar's message, A4-5) | 25% |
| `seacave` | Folk ≥ 40 | Saewine (if `sq_thrall_helped`) or Wulfstan | 15% |
| `sea` | Kin ≥ 40, **or** `sq_ships_outbid` / `sq_ships_blackmail` | Sigtrygg / Eydis, or Radbod | 15% |
| `siege` | Crown ≥ 40 | Beornoth | 20% |
| `parley` | Army ≥ 40 | Arnbjorn | 10% |
| `frontal` | always | the player ("There's no clever way in.") | 15% |

**The map table** (`InvestigationSystem`, Ch 14 beat 5) is a driftwood model of Haldwick that Wulfstan
and the old men built. Each unlocked route is a carved token on its entry point; a locked route shows its
token greyed with the reason ("Four of your father's men inside would do it. You have three."). The
player picks up a token to hear its captain's plan (20 s each), then sets one on the gate to choose.

**Support events.** Every ally who came but whose route was not chosen, and every Sworn bonus, becomes a
live event in the chosen route. Events never take control away; they are a camera nudge (≤ 2 s, optional),
barks and a visible change (fires at the harbour, a gate crowded with men). Their effect is to remove or
weaken enemies, so the `CombatDirector` caps removals at **2 enemies per encounter** and each event plays
20–30 s of look-at content, which keeps every route within 35 ± 2 minutes (section 10).

| Event | Condition | Plays in routes | What the player sees | Effect |
|---|---|---|---|---|
| `evt_grey_sails` | Kin ≥ 40 and route ≠ `sea` | postern, seacave, siege, parley, frontal | longships with grey sails row at the harbour with torches; horns | 3 guards leave the yard for the sea wall; the harbour gate fight is not needed |
| `evt_kin_full` | Kin ≥ 75 | all | Kin hirdmen in red-brown pour into the yard behind you | +4 Kin allies in yard and great-door fights |
| `evt_deserters` | Army ≥ 40 and route ≠ `parley` | all | Danes climbing down the walls on ropes and walking away into the dark | every Danish group −1; berserkers → raiders |
| `evt_war_band` | Army ≥ 75 | all | Arnbjorn's sons' raven banner at the main gate | +4 Danish allies at the great door |
| `evt_thegns_feint` | Crown ≥ 40 and route ≠ `siege` | postern, seacave, sea, parley, frontal | royal thegns drum shields on the moor road; torches at the main gate | the main gate garrison is held at the gate (−2 yard sentries; −1 wave in the yard on loud routes) |
| `evt_heir_proclaimed` | Crown ≥ 75 | all | Beornoth's herald reads the King's charter at the gate; Osric's men listening | Osric's spearmen surrender at 50% morale |
| `evt_banners` | Church ≥ 40 | all | sanctuary banners on the moor; Father Ceolred walks away from Osric's men | Saxon defenders −20 morale |
| `evt_bishop` | Church ≥ 75 | all (in `cs_ch15_eve`) | Aethelhard blesses the army | +20 Morale; Hold! +50% |
| `evt_rock_archers` | Folk ≥ 40 and route ≠ `seacave` | all others | fishermen's cobles under the cliffs; arrows from the rocks | one wall archer group silenced |
| `evt_harbour_rising` | Folk ≥ 75 | all | the harbour villagers open the harbour gate and riot in the lower yard | stealth routes: 3 guards drawn off; loud routes: a second way in, −1 wave |
| `evt_leofrun_ale` | `sq_letters_agent` and `a4_leofrun_knows_truth` | all | gate-tower watch yawning, a spilled cup, Leofrun's pale cloak at a window | gate-tower sight cones −30%; −1 man in the gate-tower fight |
| `evt_forge_holds` | `a4_cenwulf_inside` and route ≠ `postern` | all others | the forge in the yard burning bright; two old men with hammer and spear | Cenwulf and Wulfgar join the great-door fight |
| `evt_eydis_ships` | Kin ≤ −40 | sea (in the run-in), siege and frontal (at the harbour) | two longships with Eydis's painted shields | +1 enemy crew; the Eydis duel |
| `evt_radbod_turns` | `sq_ships_betrayed` | sea | the Frisian cogs put about and run | Morale −15; −20 Line Strength on the beach |

### 2.3 Siege tools (`ShieldWallDirector` + `SiegeKit`)

| Tool | Used in | How it plays | Tuning (Normal) |
|---|---|---|---|
| **Ram "Old Mother"** (Crown) / **the mast ram** (frontal) | siege, frontal | the ram moves 1 m per correct Heave beat while your wall holds in front of it; fire-pots land on it (2 s telegraph: a hiss and a trail); **Brace-and-smother** (hold block near the fire, 2 s) puts it out; 6 hits on the gate break the outer gate | Old Mother: 400 HP, roofed (arrows do nothing); mast ram: 250 HP, no roof (each volley kills 1–2 carriers: Line Strength −3) |
| **Shield-Roof on a deck** | sea | the Shield-Roof command on a swaying deck; between volleys, pull fire-arrows out of the sail or kick fire-pots over the side | 6 volleys in 1.7 min; a volley with the roof down costs Line −5 |
| **Ladders** | siege | six ladder points; at the top a defender tries to push the ladder off (a kick or shield-bash prompt, 1.2 s window); on the wall-walk, fighting is 2 m wide (one attacker token) | 4 defenders per section, 2 sections |
| **Gate passage wall** | siege, frontal | a short wall in a 4 m passage between outer and inner gates; **murder hole** stones (telegraphed dust, 1.5 s) break shields under them; Step Back avoids them | Line 100 vs 100; 3 murder-hole drops |
| **Gate hold** (`HoldPointObjective`) | sea-cave | hold the opened gate passage until the army arrives (a horn bar fills over 3 min); enemies try to close the gate (a winch interact: if they hold it 5 s the gate starts closing; kick them off) | 2 waves of 4 |
| **Yard wall** | siege, frontal | Hrolf's hirdmen lock shields between the well and the great door; the Push Bar ends against the well (Push Bar win = they are pushed into the well's stone ring: Line −20) | Line 100 vs 120 (frontal) / 90 (siege) |
| **Sea stair wall** | sea | a wall climbing 90 steps; defenders roll barrels (a dodge-step or Lock Shields); the Push Bar is a climb meter | 3.3 min |

### 2.4 The Parley duel (`ParleyDuel`)

Built on the Ch 4 Thing debate (act1 8.4). The player stands before the main gate under Arnbjorn's green
branch; Hrolf speaks from the gate tower; about 120 Danes listen on the walls and in the gate.

- **Listening groups** (each with a sway meter 0–100, starting values from the snapshot):
  *the old hands* (start 40; care about law and oaths), *the young blades* (start 20; care about glory
  and silver), *the Bone-Breaker's kin* (start 10; care about blood and family), *the hired men* (start 30;
  care about pay and their skins).
- **Rounds:** 4. In each round Hrolf (or his speaker) makes a claim; the player answers with **one card**
  from the cards he holds, aimed at one group. A card that fits the group's care gives +30 to that group
  and +10 to the others; a poor fit +10 to the target only; a card that insults the group's care −10.
  Hrolf's counter can lower one group by 10–20.
- **Cards** (earned across the game; the player brings 4 chosen in Ch 15 beat 2):

| Card | Earned by | Best group |
|---|---|---|
| *Osric's silver* ("He paid you to kill my father; he will pay you to die for him") | `knows_osric_traitor` (always by Act IV) | hired men |
| *The Peace of Whitestone* ("You are outlaws; no jarl in Jorvik will take you in") | always (Ch 13) | old hands |
| *Ashby Ridge* ("He stepped back and left his own wall to die") | `eydis_saw_betrayal` or `a2_eydis_witness` or `ch5_named_hrolf` | Bone-Breaker's kin, young blades |
| *The truce on Swanholm* ("He sent men to murder Sigtrygg under a truce flag") | `a3_truce_ambushed` | old hands |
| *Bjarki on the cloak* ("I had his sister's son on the cloak, and I let him up") | `bjarki_spared` | Bone-Breaker's kin |
| *The Thing at Jorvik* ("I argued for your harvests once; I'll argue for them again") | `argued_against_war` | old hands, hired men |
| *Wolf's eyes* (Ulfr's own Danish name and deeds) | Name ≤ −3 or Odin's Chosen capstone | young blades |
| *Arnbjorn's word* ("Walk out, and the Army forgets you were here") | Army ≥ 75 | everyone +10 |
| *The Grey Wolf* (Sigtrygg's axe) | item `grey_wolf_axe` | old hands, Bone-Breaker's kin |

- **Result** (`a4_parley_result`): average sway ≥ 60 → `great` (all but Hrolf's 12 hearth-men walk out);
  40–59 → `good` (most walk out; +1 yard wave); below 40 → `poor` (only the Army-Honoured deserters walk;
  the slip-in becomes a gate fight, +2 enemies in the yard). The **Honeyed Words** skill adds a fifth card
  slot; **Peace-Weaver** lets one round be answered twice.

### 2.5 The standoff in the solar (`StandoffController`)

The solar is 10 × 8 m, above the west end of the hall; one door from the stair behind the tapestry, one
door to the west wall-walk (known only with Cola's map), one window over the ravine and the postern.

**Variant A, "the knife"** (`a4_leofrun_knows_truth`): Osric holds a knife to Leofrun's throat by the
window. While he speaks, his **gaze** moves between three targets: the player, the stair door (where your
companions are) and the window (the fires; the dawn). The player may move only while he is not looking at
him (a clear eye icon and a sound cue show where he looks). The distance ring goes from 7 m to 2 m in four
steps, each to a piece of cover (the bed post, the chest, the loom, the brazier). Dialogue answers can
steer his gaze: "Look at her when you say it" turns it to Leofrun for 4 s. A thrown axe (if carried) at
his knife hand works only while he looks at the window.
- **A mistake** (moving while watched): he presses the knife; Leofrun cries out (a thin cut, no death). After
  **three** mistakes the standoff breaks: with `bond.leofrun` ≥ 3 she stamps on his foot and twists free;
  otherwise he shoves her at you and runs for the wall-walk door, and you catch him there after a 20 s
  chase. Result `a4_standoff_result` = `clean` (0 mistakes), `cut` (1–2), `chase` (3).
- **Cola's map** adds the wall-walk door: a companion appears there, adding a fourth gaze target (more
  windows to move).

**Variant B, "beside him"** (she does not know): Leofrun stands between them, uncertain; Osric keeps the
knife low. The puzzle is to **make him confess in front of her** by presenting proofs (`InvestigationSystem`
card picker). Strong proofs: the `boar_ring` with *OSRIC MEC AH*, the `charter` with the nicked seal,
Cenwulf (if present: "I checked the bar at dusk"), Ealhstan (if `sq_hermit_sobered`: "I wrote it"). Proofs
that move Leofrun: `mother_brooch`, any Haldwick memory (`memories` ≥ 1: "Hwita died on Mother's grave"),
`a2_leofrun_promise_kept` ("wolf-queen"). Each proof gets an evasion from Osric; after **two strong proofs
or one strong and one Leofrun proof** his pride breaks and he gives the canon speech. Weak proofs only make
the exchange longer (the beat cannot fail). Sets `a4_leofrun_learned_in_solar`; a quick win (two proofs, no
weak ones) also gives `bond.leofrun +1`.

Both variants end in Scene 10 Part B's speech and the fate choice (7.6).

### 2.6 Hrolf Bone-Breaker (`BossDirector`)

| | Phase 1 (100–60%) | Phase 2 (60–25%) | Phase 3 (below 25%) |
|---|---|---|---|
| Kit | bearded axe and iron-rimmed shield | throws the shield away; **Bone-Breaker** two-handed | berserk: no stagger, unblockable attacks only (red glint, 0.6 s telegraph) |
| Signature moves | **Hook** every third attack (pulls your shield down 1 s); trestle kick (sends a bench at you); shield charge | **Cleave** through a pillar (the pillar falls, a fire line on the floor); **burning beams** fall every ~20 s (embers and a creak, 2 s telegraph; `NavMeshObstacle` carves the fire); hurls a burning bench | **Three-swing chain** then a 1.5 s winded window; grabs you if you stand still (Berserker difficulty and up); his berserk burns out after 40 s and he drops to one knee for 4 s, then resumes |
| How to win | parry the hook, punish the charge with a bash | stay among standing pillars; punish the cleave's recovery; never stand under a creaking beam | dodge-step, punish the winded window; Valour abilities that cannot be blocked (Blood-Eagle, Saint's Shield parries) |
| Arena | the hall, 40 × 15 m, the hearth 8 m long, two rows of 6 pillars, the dais at the north end — the 867 layout | the east half of the roof starts to fall; the arena narrows to the dais half | the dais and the high table only (15 × 4 m plus the hearth end) |
| Checkpoint | at phase start | at phase start | at phase start |
| First-try length | 2.5 min | 2.5 min | 2.0 min |

**With Eydis ("Together")**: Hrolf has +30% health and calls two hirdmen from the burning doorway in phase
2, so the fight keeps its length; Eydis draws his attention every fourth attack and uses Shield-Breaker on
his shield in phase 1. At 0 health in phase 3 Hrolf falls against the high table and a two-option prompt
appears: **Strike** (your blow) or **hold to let Eydis** (`a4_eydis_final_blow`).

**Solo**: at 0 health the final blow is yours. **Story difficulty**: phase 3 telegraphs are 1.0 s;
**Berserker**: phase 3 adds the grab; **Valhalla**: no beam warnings in phase 2.

### 2.7 The death screen ("Let the saga end here")

Dying in the Hrolf fight shows two options: **Retry from the checkpoint** (default, highlighted) and **Let
the saga end here**. The second asks once more ("This ends the story. Hrolf will not be the last thing
that happens in this hall, but you will not see the rest.") and then sets `a4_fell_in_duel`, plays
`cs_ch16_fallen` (Hrolf is killed moments later by Eydis if `a4_eydis_together`, otherwise by your
father's men if `oath` ≥ 1, otherwise by Beornoth or Asgeir, otherwise by Hrolf's own wounds), sets
`a4_hrolf_dead`, sets Osric's fate by the story bible's rule "the highest-standing ally takes him" (if
Crown is the player's highest live standing and at least Trusted, the King's men take him south and hang
him: `king`; otherwise Leofrun sends him over the sea with nothing: `exile`) and goes to the Red Ground
(section 8). Death anywhere else in Act IV only offers a retry.

### 2.8 The ending resolver (`EndingResolver`)

Exactly story bible 7.2, in order; the first match wins. Values are the **live** faction values after the
Ch 16 Osric choice has applied its standing changes, except rule 1, which reads the **map-table snapshot**
(`a4_muster_*`, 2.1). The final answer applies no standing change.

```csharp
// Called after "Who are you now?" (a4_final_* set), or after Osric's fate on the frontal route
// (to decide whether the dawn scene is the Red Ground death scene), or at once when the player
// chooses "Let the saga end here".
public static string Resolve(StoryState s, FactionService f)
{
    int kin = f.Get("kin"), army = f.Get("army"), crown = f.Get("crown"),
        church = f.Get("church"), folk = f.Get("folk");

    // Rule 1 uses the snapshot taken when the route was chosen (bible C10).
    string[] ids = { "kin", "army", "crown", "church", "folk" };
    int sworn = 0, belowTrusted = 0;
    foreach (var id in ids)
    {
        int v = s.Int("a4_muster_" + id);
        if (v >= 75) sworn++;
        if (v < 10) belowTrusted++;
    }
    if (s.Flag("a4_fell_in_duel") ||
        (s.Str("a4_route") == "frontal" && sworn == 0 && belowTrusted >= 3))
        return "red_ground";                                                             // 1
    if (s.Flag("a3_sigtrygg_killed") && s.Str("a4_osric_fate") == "killed_by_you" && folk <= -10)
        return "kinslayer";                                                              // 2
    if (s.Flag("a4_final_both") && kin >= 10 && crown >= 10 && folk >= 40 && (church >= 10 || army >= 10))
        return "hall";                                                                   // 3
    if (kin <= -10 && crown <= 9 && !s.Flag("a4_final_both"))
        return "wolf_alone";                                                             // 4
    if (s.Flag("a4_final_aldric") && crown >= 40)
        return "lord";                                                                   // 5
    if (s.Flag("a4_final_ulfr") && (kin >= 40 || army >= 40))
        return "jarl";                                                                   // 6
    if (s.Flag("a4_final_aldric") || (s.Flag("a4_final_both") && crown >= System.Math.Max(kin, army)))
        return "lord_uneasy";                                                            // 7a
    return "jarl_uneasy";                                                                // 7b
}
```

The result is stored in `a4_ending`. Unit tests cover one save per line plus the overlap cases named in
the bible (Kinslayer also matching the Wolf Alone; Hall impossible with Kinslayer or Wolf Alone; Wolf Alone
blocked by a "Both" answer; frontal Red Ground blocked by one Sworn faction at the snapshot). The faction
model that checks every rule is reachable is summarised in story bible 7.5.

### 2.9 The Epilogue director and fate cards

Each ending is an `EndingDef` asset: the Part 1 Timeline, the vignette scene and its talk list, the card
order, the final image and the final line. Each **fate card** is a `FateCardDef`: character id, portrait
pose, a list of (condition, text) pairs evaluated top to bottom (first match wins), and a slow push-in on a
placeholder tableau that lasts as long as the narration (~20 s) and advances on narration end or any input (8.1). The director shows **10–12 cards** per ending:
- always: Leofrun, Eydis, Sigtrygg, Wynstan, Osric, Hrolf, Eadric, and the hero (last);
- if present in Act IV: Beornoth (Crown ≥ 10 or `sq_wager_won`), Cenwulf (freed, bought or found);
- up to two **"people you touched"**, chosen by priority from: Gytha and her children (`sq_thrall_helped`),
  Wulfmaer (`spared_saxon_boy`), Thrand (`sq_raven_recruited`), Kolbeinn, Bjarki (if alive), Cola
  (`sq_runaway_protected`), Radbod (SQ20 done), Ealhstan (`sq_hermit_sobered`: he lived; `sq_hermit_threatened` uses a second card, he
  drank himself to death in the winter of 884), the old retainers (`oath` ≥ 3),
  Wilfrith the Aetheling (if Leofrun marries him).

---

## 3. The Northumbria road: the Act IV hub

### 3.1 Overview

| Item | Value |
|---|---|
| Scene | `L_northumbria_road` (region, 3 km west–east × 4 km south–north, the sea along the east edge), streamed as 12 additive cells of 1 × 1 km; plus `L_jorvik_thingfield` (a 200 × 150 m slice of the Ch 4 Jorvik camp) for the muster |
| Look | late spring in the north: sheep-cropped moor, gorse in flower, three rivers (Tees, Wear, Tyne) cutting east to the sea, Roman road ("the Street") running north, burned steadings from Hrolf's foraging, a black headland on the coast |
| Time states | `road_day` (Ch 14 and the hub), `road_dusk` (hub evenings, D1 campfires), `road_eve` (23 June, the army marching out; Ch 15 start only) |
| Travel | canter 9 m/s on the road and moor; the army follows as a crowd ribbon on the road during Ch 14 beats 2–4, then encamps |
| Fast travel | "muster points once found" (budget 1.2): the Tees crossing, Burnt Mill ford, the Wear-mouth ferry (only if `sq_oaths_beorhtel`: Beorhtel ferries you across the Wear mouth), the camp on the moor, Wulfstan's hut, Frisa-wic |
| Side content | SQ19 (three parts across the map), SQ20 (Frisa-wic), SQ21 (below Haldwick), D1 (the camp), D2 (two outposts), D3 (the Wending Stone) |
| Anti-padding | road events every 300–500 m (about 40–60 s at a canter): see 3.5; the longest content-free ride on the critical path is 45 s |

### 3.2 Map

```
 y (km)  W  x=0.0                1.0                 2.0                3.0  E (sea)
  4.0    moor ............................................ Frisa-wic ? ~~~~~   (SQ20, Tyne mouth)
  3.6    ===========the Tyne (Roman bridge)================================~~~~
  3.0    moor, gorse ..........................  Wulfstan's hut ?  cliffs ~~~~   (haldwick_cliffs)
  2.6    ..........................  the moor  ..........  HALDWICK  L1 ~~~~~~   (headland)
  2.4    .....................C CAMP (haldwick_siege_camp) X ......  village/harbour ~~
  2.2    ..........=the Street=.........................  ? SQ21 gorse ......~~
  1.9    Gallow Law ? (D2 #2, beacon) ...................................~~~~~~
  1.8    ===the Wear====== Burnt Mill ford C =========== Wear-mouth ferry ? ~~ (SQ19 Beorhtel)
  1.3    ................... Wending Stone ? (D3, Hallvard) ............ ~~~~~
  1.0    .........=the Street=............................................~~~
  0.8    Twin Oaks farm ? ==the Tees== X TEES CROSSING C (Hrolf's outpost) ~~~
         (SQ19 Ecca & Ebba)                                                ~~~
  0.4    Barrow Watch ? (D2 #1)    ......  =the Street=  ...................~~
  0.0    ..................... P south entry (from Jorvik) ...................
 L1 = the headland and Haldwick, visible from the whole north half of the map.
 Critical path: P -> Tees crossing (leg A, 1.0 km) -> fight -> camp (leg B, 1.4 km).
```

### 3.3 Places

| Id | Place | Size | Landmark | Used by | Opens |
|---|---|---|---|---|---|
| `northumbria_road` (south entry) | where the Street enters from Jorvik | — | a Roman milestone with a raven scratched on it | Ch 14 beat 2 | Ch 14 |
| `barrow_watch` (new) | Hrolf's lookout on a Bronze Age barrow | 60 × 40 m | a pole with a horse skull | D2 #1 | Ch 14 beat 2 (seen from the road) |
| `tees_crossing` | ford with Hrolf's stockade on the north bank | 150 × 100 m | the stockade tower; the ford stones | Ch 14 beat 3 | Ch 14 |
| `twin_oaks_farm` (new) | Ecca and Ebba's farm upstream on the Tees | 120 × 80 m, plus a moor fold 400 m north | two oaks grown together over the gate | SQ19 part A | after the Tees |
| `wending_stone` (new) | the site on the Street where Hallvard the Carver works | 40 × 30 m | a raw grey stone on rollers | D3 | after the Tees |
| `burnt_mill_ford` (new) | the Street's ford over the Wear; a burned mill | 80 × 60 m | the mill wheel, charred | critical path (leg B) | Ch 14 |
| `gallow_law` (new) | hill with Hrolf's beacon | 100 × 80 m | the beacon cage | D2 #2 | after the Tees |
| `wearmouth_ferry` | Beorhtel's ferry at the mouth of the Wear | 120 × 60 m | the ferry raft and its rope; Beorhtel's hut on stilts | SQ19 part B | after the Tees |
| `haldwick_siege_camp` | your camp on the moor, 1.1 km south-west of Haldwick | 200 × 150 m | the war council tent and the driftwood model; the fires | Ch 14 beats 4–6, D1, SQ19 part D, Ch 15 start | Ch 14 |
| `haldwick_village` (new sub-area) and `haldwick_harbour` | the harbour village below the headland | 160 × 90 m | Wulfgar's smithy, the jetty, the Corpse-Gull at anchor | SQ19 part C, Ch 15 sea route | after the camp |
| `haldwick_cliffs` | Wulfstan's fishing hut | 80 × 60 m | the hut, a cross of whalebone | SQ19 reunion messenger, Ch 15 sea-cave start | after the camp |
| `frisa_wic` | Frisian trading strand at the Tyne mouth | 220 × 120 m | Radbod's cog *Golden Hen*; the booths | SQ20 | after the camp |

### 3.4 Travel times from the camp (canter 9 m/s, road distance)

| To | Distance | Time | Content on the way |
|---|---|---|---|
| Haldwick village edge | 1.2 km | 2.2 min | first view of the walls; a patrol of Osric's riders to avoid or bluff |
| Wulfstan's hut | 0.9 km | 1.7 min | the cliff path; gulls; a cross |
| Frisa-wic | 1.8 km | 3.3 min | the Tyne bridge (a toll-keeper who asks your name) |
| Wear-mouth ferry | 1.7 km | 3.1 min | burned steading with a survivor (road event 3) |
| Twin Oaks farm | 2.0 km | 3.7 min | the Tees crossing (now yours: your sentries salute) |
| Gallow Law | 1.2 km | 2.2 min | the beacon visible on the skyline the whole way |
| Barrow Watch | 2.4 km | 4.4 min | the Tees crossing; the milestone |
| Wending Stone | 1.1 km | 2.0 min | Hallvard's chisel heard before he is seen |

### 3.5 Road events (anti-padding)

Short authored moments, each 20–45 s, placed so no ride is silent for more than 60 s. Each plays once.

| # | Where | What | Effect |
|---|---|---|---|
| 1 | south of the Tees | a Danish settler family on the road ask which lord is coming; answer "Aldric" or "Ulfr" | `Name ±1` (once) |
| 2 | the Street near the Wending Stone | a Saxon wayside cross with Eadwulf's boar cut on the base | a Haldwick memory if `memories` < 12 |
| 3 | between Burnt Mill and the ferry | a burned steading; a survivor names Hrolf's foragers | marks the Twin Oaks fold (SQ19 A) |
| 4 | the moor below the camp | Saewine (if `sq_thrall_helped`) or a fisher-girl brings fish to the camp | Folk Trusted: +2 bandages |
| 5 | the Tyne bridge | the toll-keeper, a former Haldwick thrall, waves you across for free if Folk ≥ 10 | 5 silver saved, a line about Osric's tithes |
| 6 | near Haldwick | Osric's riders on patrol (4); avoid, bluff in English, or fight | skirmish 1.2 min if fought (not counted on the critical path) |

---

## 4. Haldwick in 884: the level for Ch 15, Ch 16 and the Epilogue

### 4.1 Overview

| Item | Value |
|---|---|
| Scene | `L_haldwick_884` (the burh, the neck of the headland and the approaches, 600 × 450 m with the moor road), with additive route layers `L_haldwick_ravine`, `L_haldwick_sea_cave`, `L_haldwick_harbour` and the state layers below |
| Rule | **The hall, yard, postern and solar are the 867 layout** (act1 4.3, map): same hall (40 × 15 m), same high table on the north dais, same two rows of six pillars, same hearth, same yard (70 × 45 m) with the well at its centre, same chapel, kennels, weaving shed and woodpile, same postern and 60 m ravine path. Built from the same modular kit as `L_haldwick_867`, re-dressed for sixteen years of Osric (green hangings beside the old blue, a new iron-bound postern door, Danish tents in the yard). |
| Orientation | north = sea cliffs. Following the Act I map: the solar stair is behind the tapestry at the **west** end of the dais and the solar is above the hall's west end; the kitchen passage and bakehouse are at the **east** end (see open question 1) |
| State layers | `haldwick_884_night` (Ch 15: Midsummer fires on the walls, a thin moon), `haldwick_884_burning` (Ch 16: hall fire volumes, smoke), `haldwick_884_dawn` (Ch 16 end: fires out, smoke over the sea), and one Epilogue layer per ending (`_lord`, `_jarl`, `_hall`, `_wolf`, `_kinslayer`, `_grave`) |
| Lighting | URP with a Volume per state: night (cool blue key, warm Midsummer fire pools, exposure for readable silhouettes), burning (orange key, smoke fog, bloom on embers, *reduce flicker* option), dawn (a Timeline-driven blend from the night Volume to a dawn Volume over the 2-minute `cs_ch16_dawn`) |
| Navigation | one `NavMeshSurface` for humanoids over the burh; `NavMeshLink`s for ladders, the sea stair, the cave chimney and the wall-walk stairs; `NavMeshObstacle` (carving) on fire volumes, fallen beams and the ram |

### 4.2 Map

```
                              N  (sea cliffs, 30 m drop)
  ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
  ~                                                         sea-cave mouth (under the
  ~                                                         NE cliff; open at low tide) S1
  ###################################################################################~~
  # SOLAR (above) [solar stair]== behind tapestry ==[kitchen passage] BAKEHOUSE      #~~
  #  wall-walk door   #################################### |  (cellar: cut stair S1)  #~~
  #   (Cola's map)    #        HIGH TABLE (dais)  L1      # +---+                    #~~
  #                   #   o    o    o    o    o    o      #                          #~~
  #   chapel ####     #       ======= HEARTH =======      #     siege forge (Wulfgar) #~
  #   #  + #  grave   #   o    o    o    o    o    o      #                          #~~
  #   ####   (Eadwulf)######### great door +###############   stables (Tidwine)     A + harbour gate
  #  kennels (hounds)          C2          well L2               byre (thralls)       #  \
  #                  h woodpile    Hrolf's tents   Midsummer fire (yard)              #   \ sea stair
  #  weaving shed h            h barrels                                              #    \ (90 steps)
  #           C1                                                                      #   harbour,
  ####+ POSTERN #################################[ MAIN GATE + tower ]#################   village, beach
      =  S  ravine path (60 m), then the beck ravine (140 m) to the shore    =            ~~~~~~~~~~~~
      =                                                                     = road up the neck (350 m)
  ~~~~~~ beck ~~~~~~                                                        =
                                                         moor ... camp (1.1 km SW)
 L1 = the high table and the boar tapestry (blue, now hung beside Osric's green).
 L2 = the well (the yard's hub, always visible). C1/C2 = yard checkpoints. h = hiding spots.
```

### 4.3 Areas

| # | Id | Area | Size | Landmarks | Routes that use it |
|---|---|---|---|---|---|
| 1 | `haldwick_siege_camp` edge, the moor road | the approach: road up the neck of the headland, ditches both sides | road 350 m × 6 m; neck 120 m wide | a gallows Osric put up at the bend; Midsummer fires on the walls above | siege, parley, frontal (all routes see it in `cs_ch15_eve`) |
| 2 | `haldwick_main_gate` (new) | south wall gate: outer gate, 10 m passage, inner gate; timber tower 8 m with murder holes | passage 10 × 4 m; tower 6 × 6 m, 3 floors | the windlass and the double bar; Ceolberht's tally-board | all routes end here or pass through |
| 3 | `haldwick_walls` | palisade on a stone footing; wall-walk 2 m wide; 4 corner towers; perimeter ~560 m | wall 5 m high | the Midsummer fire baskets on the SE and SW towers | postern (wall-walk), siege (ladders), sea (archers above the stair) |
| 4 | `haldwick_ravine` (new) and `haldwick_postern` | the beck ravine (140 m from the shore to the foot of the path) and the 867 path (60 m × 3 m) up to the postern in the west wall | 200 m in all | the new iron-bound postern door (SQ5); the old torch bracket; gorse and alders | postern |
| 5 | `haldwick_yard` | the 867 yard, now with Hrolf's tents, a siege forge (NE), the thralls' byre (E) | 70 × 45 m | the well (L2); the yard's own Midsummer fire | every route |
| 6 | `haldwick_hall` | the 867 hall | 40 × 15 m, ridge 9 m | the high table, the boar tapestry, Osric's green hangings, Eadwulf's chair (Osric has kept it) | Ch 15 ends at the great door; Ch 16 |
| 7 | `haldwick_solar` | above the west end of the hall | 10 × 8 m | Osric's bed, chest, loom, brazier; a window over the ravine and the postern; a door to the west wall-walk | Ch 16 |
| 8 | `haldwick_kitchen_passage` (new), `haldwick_bakehouse` (new) | the 867 kitchen passage (25 × 3 m) and bakehouse (10 × 8 m) with a cellar | as 867 | the bread oven; the cellar's cut stair down to the sea-cave | sea-cave; Ch 16 (alternate way into the hall) |
| 9 | `haldwick_chapel` | the 867 chapel; Eadwulf's grave beside it under a boar-stone | 12 × 6 m | Father Ceolred's lamp | Ch 15 eve insert; Red Ground Epilogue (the grave) |
| 10 | `haldwick_harbour`, `haldwick_village` (new), `haldwick_sea_stair` (new), `haldwick_harbour_gate` (new) | beach (120 m of shingle), jetty, 20 houses; 90 steps cut in the rock (80 m) up to a small gate in the east wall | village 160 × 90 m | the Corpse-Gull at anchor; Wulfgar's smithy; the harbour gate's iron grille | sea; SQ19 part C |
| 11 | `haldwick_sea_cave` | under the NE cliff, open at the lowest tides | three chambers: the tide hall (40 × 12 m), Osric's store (25 × 15 m), the chimney and cut stair (30 m rise) | the drowning bell (a tide marker hung by smugglers); crates of Osric's silver and Hrolf's spare arms | sea-cave |

### 4.4 The garrison on Midsummer Eve (baseline, before allies)

| Group | Men | Where | Notes |
|---|---|---|---|
| Hrolf's Danes | 110 | walls (40), yard tents (40), the hall (Hrolf and his 12 hearth-men), the harbour and the Corpse-Gull (18) | raiders, hirdmen, 6 berserkers, 10 Danish bowmen, 1 godi |
| Osric's Saxons | 70 | main gate and tower (20, under Ceolberht), solar guard (6), postern and ravine patrol (6 + 2 hounds), the rest on the walls | `osric_spearman`, fyrdmen, 6 `saxon_archer` |
| Ealdhun, captain of Osric's guard | 1 | the main gate yard | named; surrenders if Osric's men break |
| Thralls | 25 | the byre | freeable on every route (Folk +2 each group of 5, max +10; counted in the ±10 cap) |

Allies and enemies from 2.1 modify these numbers through the encounter tables in section 6.

### 4.5 Which route enters where

| Route | Start point | Way in | Objective inside | Converges at |
|---|---|---|---|---|
| Postern | the ravine head, 200 m west of the burh | the ravine and the postern | silence three horn posts, open the main gate | the great door |
| Sea-cave | Wulfstan's cove under the cliffs | coble → sea-cave → cut stair → bakehouse | open the main gate and hold it | the great door |
| Sea assault | the bay, 600 m offshore | longships → beach → village → sea stair → harbour gate | break into the lower yard | the great door |
| Full siege | the moor road | ram → outer gate; ladders → south wall; gate passage → yard | break the yard wall | the great door |
| Parley | the moor road, under a green branch | the main gate, opened for the exodus | Hrolf's personal guard in the yard | the great door |
| Frontal | the moor road | mast ram → breach | the yard wall | the great door |

---

## 5. Chapter 14: The Road North

### 5.1 Header

| Item | Value |
|---|---|
| Chapter | 14: **The Road North** |
| Year and season | late May to 22 June 884 (muster 26 May; Tees crossing 30 May; camp on the moor from 2 June; the war council on the night of 21 June; the night before on 22 June). Spring into high summer; long light evenings. |
| Location ids | `jorvik` (the Thing-field), `northumbria_road`, `tees_crossing`, `burnt_mill_ford`, `haldwick_siege_camp`; hub places in 3.3 |
| Unity scenes | `L_jorvik_thingfield`, `L_northumbria_road` (12 streamed cells), the camp as part of the region |
| Critical-path target | **22 min** (E 8, C 4, D 6, K 3, I 1) |
| Optional target | **71 min** unlocked here: SQ19 The Old Oaths 28, SQ20 Ships for Silver 12, SQ21 Hrolf's Thrall 11, D1 campfire conversations 8, D2 Hrolf's outposts 8, D3 Eadwulf's rune-stone 4 (typical 46) |
| Intensity | 3 (calm muster and ride → one fight → the hub → the council builds to the eve) |
| Playable character | `ulfr` (shown name by the Name band) |

### 5.2 Goals, story purpose and what the player learns

| | |
|---|---|
| **Player goals** | "Gather your army on the Thing-field." → "Ride north." → "Take the Tees crossing." → "Make camp above Haldwick." (hub: "Find your father's men", "Find ships", optional) → "Hold the war council." → "Rest before Midsummer Eve." |
| **Story purpose** | Turn the whole game's standings into **people who come or do not come**. Bring the player home to Northumbria and to the sight of Haldwick. Give the last free time of the game to the old men of Haldwick (SQ19), who make the postern possible. Reveal **twist 6**: the gate that destroyed his family is the gate his father's men will open. |
| **What the player learns** | Who his allies are and why (each envoy names the choices that brought them); how the route system works (the map table shows every route and why each is open or shut); that Midsummer Eve is chosen for the tide and the drink (A4-16); that the postern is possible with four sworn men inside (and how many he has). Systems: the muster and map table; herding on horseback (SQ19); no new combat verbs, so the act's fights can be about consequence. |

### 5.3 Level layout

| # | Area | Size | Landmarks | Routes | Checkpoint | Optional content here |
|---|---|---|---|---|---|---|
| 1 | The Thing-field outside Jorvik (`L_jorvik_thingfield`) | 200 × 150 m | Ottar's mound; the war-arrow post; envoy pavilions in faction colours (or empty, staked places); the volva Thordis's tent at the field edge | free walk between the five envoy places | C1 on arrival | respec with Thordis (Kin ≥ Neutral, 200 silver); the reserve "holmgang circuit" (budget 8.3) if scheduled |
| 2 | Leg A: the Street to the Tees | 1.0 km | the raven milestone (stop 1); Barrow Watch on the west skyline | the road; the column follows | — | Barrow Watch (D2 #1) marked when seen |
| 3 | The Tees crossing | 150 × 100 m | the ford stones; the stockade and its tower; Twin Oaks upstream | main: the ford (waist-deep, 40 m); **alternate:** the upstream deer ford (200 m west, found by exploring or shown by fishermen if Folk ≥ 40) to flank the stockade | C2 before the ford; C3 between waves | Twin Oaks (SQ19 A) visible upstream |
| 4 | Leg B: the Street to the moor | 1.4 km | Burnt Mill ford over the Wear (stop 2); the moor crest and **the first sight of Haldwick** (stop 3) | the road | — | Wending Stone (D3), Gallow Law (D2 #2) and the Wear-mouth ferry (SQ19 B) marked |
| 5 | The camp on the moor (`haldwick_siege_camp`) | 200 × 150 m | the council tent with the driftwood model; fires by faction; the horse lines | free roam; the hub opens from here | C4 at the council tent | D1 campfires; SQ19 D reunion; SQ21 starts on the second night |

```
 THE TEES CROSSING (area 3)                     N
 ===the Street===>  C2 ................ ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ the Tees ~~~~
                      \  E1 ford (4 raiders)  ~~~~~~~ ford stones ~~~~~~~~~~~~~~~~~~
   A deer ford <==========(200 m west)=========== ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~
   (Folk >= 40, or explore)   \                    ###### STOCKADE ######
                               \---> flank gap --> #  C3   E2 (3 + Bolli) #  tower L
                                                   #  guides !  pen (Ecca#  (bowman)
                                                   #  & Ebba's sheep)    #
                                                   ######+ gate ##########
                                                          =the Street=> north
```

### 5.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | **The muster on the Thing-field** (`cs_ch14_muster`, `dlg_ch14_envoy_*`, `dlg_ch14_food`) | K 1, D 2, E 1 | 4 | Ottar the Law-Speaker calls the host. The player walks the field to five envoy places; each plays a 20–30 s micro-scene by that faction's tier (5.8). Asgeir asks how to feed the army: buy, take or ask (`a4_food`). | `CutscenePlayer`, `DialogueRunner`, `PlayerController` | cutscene 60 s; 5 envoys × ~48 words ≈ 240 words ≈ 1.6 min + food choice ~40 words and 10 s ≈ 2 min D; walking ~150 m between places at jog with menus ≈ 1 min E |
| 2 | **Leg A: the road to the Tees** (`dlg_ch14_ride_a`) | E 2 | 2 | Ride north with the army behind; mounted walk-and-talk with the companion of choice; stop 1 at the raven milestone: the column passes in review (troop blocks by faction, so the player *sees* the order of battle); road event 1 | `RideController`, `CrowdDirector`, `DialogueRunner` (walk-and-talk) | (1,000 m − 150 m) ÷ 9 m/s = 94 s + 30 s trot stop = 124 s ≈ 2 min |
| 3 | **The Tees crossing** (`enc_ch14_tees`, `dlg_ch14_guides`) | C 4 | 4 | Hrolf's outpost: wave 1 at the ford, wave 2 in the stockade under Bolli of the Tees; the bowman on the tower. Two of Osric's Saxon guides surrender: spare or hang (`a4_tees_guides`). Ecca and Ebba's stolen sheep bleat in the pen (SQ19 hook) | `CombatDirector` | large skirmish 3.2 × 1.25 = 4; the guides' choice (10 s) is inside the post-fight cool-down |
| 4 | **Leg B: the road to the moor; Haldwick** (`dlg_ch14_ride_b`) | E 3 | 3 | Stop 2 at Burnt Mill ford (the Wear). Stop 3 on the moor crest: the camera eases onto the black headland with the hall's roof (the Prologue's "torch on a black rock" framing, in-engine, no loss of control); memory echo (Father's voice: "Haldwick has stood on that rock for two hundred years."). Arrive at the camp; the hub opens. | `RideController`, `BarkSystem` | (1,400 m − 300 m) ÷ 9 = 122 s + 2 stops × 30 s = 182 s ≈ 3 min |
| — | *Hub (optional, not counted): SQ19–SQ21, D1–D3; transit to the council tent is inside beat 5's minute when the player is already in camp* | | | | | |
| 5 | **The war council at the map table** (`cs_ch14_council`, `dlg_ch14_council`) | K 1, D 2, I 1 | 4 | The driftwood model of Haldwick. **Twist 6** if `oath` ≥ 4 (the postern; 5.8). Each captain present explains a route (pick up tokens); the player sets one on the gate (**key choice**, `a4_route`), and, on sea, siege or frontal routes, decides the harbour village (`a4_village`). Point of no return warning lists unfinished Act IV content. `MusterService` takes the snapshot. | `CutscenePlayer`, `InvestigationSystem` (map table), `DialogueRunner`, `MusterService` | cutscene 60 s; ~230 words of council + plans ≈ 1.5 min + key choice 30 s = 2 min D; 3 tokens examined × 20 s = 1 min I |
| 6 | **The night before** (`dlg_ch14_night_*`, `cs_ch14_last_night`) | E 2, D 2, K 1 | 5 | Walk the camp after dark (fires, songs, barks from every contingent that came). Choose **two** last talks from up to five (Eydis, Wynstan, Sigtrygg, Cenwulf, Beornoth). If any faction is Blood-Enemy and the Kin are not Sworn, assassins strike between the fires (`enc_ch14_assassins`). Then the army sleeps; Midsummer Eve card. | `PlayerController`, `DialogueRunner`, `CombatDirector`, `CutscenePlayer` | camp walk ~180 m at walk with 6 bark stops ≈ 2 min E; 2 talks × ~64 words + 1 choice each ≈ 2 min D; cutscene 60 s |
| | **Total** | E 8, C 4, D 6, K 3, I 1 | **22** | | | |

### 5.5 Encounters

| Encounter | Enemies | Arena | Normal tuning | Difficulty scaling | Faction and choice effects |
|---|---|---|---|---|---|
| `enc_ch14_tees` wave 1 | 4 `raider` in the ford; 1 `danish_bowman` on the stockade tower (shoots across both waves) | the ford, 40 m wide, waist-deep (move −20%; a kick into the deep channel sweeps a raider away) | 1.6 min; 2 attacker tokens; the bowman needs a throwing axe or the tower ladder | Skald: 3 raiders, no bowman; Berserker: 5 raiders | **Folk ≥ 40:** fishermen show the deer ford: flank the stockade, wave 1 is skipped and wave 2 starts from behind (the bowman is taken from his ladder: same total time, a stealthy opening) |
| `enc_ch14_tees` wave 2 | 3 `raider` + **Bolli of the Tees** (`hirdman` leader: shield hooks, 2× health) | the stockade yard 30 × 25 m; the sheep pen; the tower | 1.6 min | Skald: 2 + Bolli; Berserker: 4 + Bolli | **Army ≥ 40:** two raiders throw down their axes before the fight ("We're done dying for an outlaw"): wave 2 is Bolli + 1. **Army ≤ −40:** +1 `berserker`. **Kin ≥ 10:** Asgeir and Kolbeinn fight beside you; **Kin ≥ 75:** four Kin riders smash the stockade gate. **Crown ≥ 40** or `sq_wager_won`: Beornoth fights beside you. Allies remove at most 2 enemies. |
| `enc_ch14_assassins` (conditional) | 4 assassins by faction: Kin (2 `shieldmaiden`, 2 `hirdman` in grey cloaks); Army (1 `berserker`, 3 `raider`); Crown (2 `saxon_thegn`, 2 `hired_knife`); Church and Folk Blood-Enemy add 2 `hired_knife` to whichever comes | between the fires, 40 × 30 m, tents as cover | 1.5 min × 1.25 ≈ 1.9 min; replaces about 1 min of the camp walk (net +1 min, section 10) | Skald: 3; Berserker: 5 | **only** if any snapshot value ≤ −75 and Kin < 75; companions present at the fire join |

### 5.6 Choices

| Choice | Options | Immediate effects | Long-term consequences |
|---|---|---|---|
| **Feed the army** (beat 1, 10 s) | Buy it (−100 silver; if short, Beornoth or Asgeir lends the rest: "Pay me in Danish heads") / Take it from the villages / Ask the villages (needs Folk ≥ 10) | `a4_food = bought` / `taken`: `Folk −20`, `Army +5` / `given`: `Folk +5` | camp barks for the whole hub (hungry or fed); `taken`: road event 4 does not happen and the Epilogue Folk card mentions "the hungry spring"; `given`: Saewine or the fisher-girl brings fish every day (+2 bandages) |
| **Osric's guides** (beat 3, 10 s) | Spare them / Hang them on the stockade | `a4_tees_guides = spared`: `Folk +3` / `hanged`: `Folk −5`, `Army +2` | spared: one of them (Beorn the guide) is at the Haldwick village gate in SQ19 C and waves you through (the bluff succeeds automatically); hanged: Osric's men in Ch 15 bark about it ("They hanged Ceadwalla's boys at the Tees") |
| **The route** (beat 5, key, 30 s) | every unlocked route (2.2) | `a4_route`; the snapshot (2.1) | Ch 15 level and support events; frontal + all < 10 → Red Ground (8.1) |
| **Send Cenwulf ahead** (beat 5, only if `cenwulf_bought` and route = `postern`) | Send him / Keep him with me | send: `a4_cenwulf_inside`; keep: Wulfgar opens the postern (A4-5) and Cenwulf joins your small team | Ch 15 postern reunion lines; Cenwulf at your side in the yard |
| **The harbour village** (beat 5, only on sea, siege or frontal) | Warn it to leave / Fire it for smoke cover / Leave it be | `a4_village = warned`: `Folk +5` (defenders forewarned: +1 archer group) / `fired`: `Folk −30`, `Army +5`, `Church −5` (−1 archer group; smoke drifts across the beach) / `left`: none | sea route: the beach and village look and fight differently; Epilogue harbour cards (Gytha, the fishermen) |
| **Last talks** (beat 6, 2 of up to 5) | Eydis / Wynstan / Sigtrygg / Cenwulf / Beornoth | +1 to that companion's bond or trust (5.8) | Ch 16 lines; Epilogue cards; the talks not chosen remain as D1 campfire talks only before the council |
| **Eydis's night** (beat 6, if `eydis_romance` and `a4_eydis_with_you`) | "Stay." / "Sleep. Tomorrow's long." | `a4_eydis_night` | Ch 16 "Together?" line; Jarl and Hall marriages; Lord ending summer visits |

### 5.7 Cutscenes

| Id | Length | Type | Shot outline (camera; characters; action; key line) |
|---|---|---|---|
| `cs_ch14_muster` | 60 s | Timeline | 1. Wide, morning: the Thing-field below Jorvik's Roman walls; the war-arrow passed hand to hand (callback Ch 4) (10 s). 2. Low angle: Ottar the Law-Speaker on his mound, staff raised (8 s). 3. Tracking shot along the field edge: five envoy places, each dressed by tier — the Kin's red-brown wolf shields or an empty stake with a split arrow; Arnbjorn's raven banner or Svein spitting; blue cross shields and a ram on a wagon or one reeve on a nag; white Church banners or a closed letter; fishermen's green hoods or shut village doors (5 tracks, muted by flags; 20 s). 4. Close: the scarred palm on the reins (`scar` detail) (5 s). 5. Ottar to the player (17 s). Key line: **OTTAR (N):** "Last summer you stood on this field and argued about a war. This summer you've brought one. Who calls the host?" |
| `cs_ch14_council` | 60 s | Timeline, hands off to the dialogue camera | 1. Night, inside the council tent: candles, the driftwood model of Haldwick (14 s, slow push-in over the stakes, the hall roof, the little well). 2. Wulfstan's weathered hands placing the last stake (8 s). 3. Faces round the table, lit from below: whoever came (captains by snapshot; 15 s). 4. Close: a finger on the small gate in the west wall (8 s). 5. Memory flash, 2 s: the 867 postern bar lifting, the ring catching the torch. 6. Back on the player (13 s). Key line: see 5.8 `dlg_ch14_council`. |
| `cs_ch14_last_night` | 60 s | Timeline | 1. Crane over the camp: fires by faction colour, men asleep under cloaks (15 s). 2. Haldwick at dusk across the moor: men stacking Midsummer fire-wood on the walls (10 s). 3. A pale cloak on the west wall-walk above the postern: Leofrun, alone, looking at the sea (the SQ5 image; 10 s). 4. The player awake by the embers, turning the boar ring or the charter in his fingers (by inventory; 15 s). 5. Card: "The next evening. Midsummer Eve." (10 s). |

### 5.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch14_envoy_kin` | Sigtrygg / Eydis / Asgeir and Kolbeinn / a Kin rider (by state) | 4–6 | 0 | new |
| `dlg_ch14_envoy_army` | Arnbjorn / Svein Red-Shield | 4 | 0 | new |
| `dlg_ch14_envoy_crown` | Beornoth / Sigeric the reeve | 4–6 | 0 | new |
| `dlg_ch14_envoy_church` | Wynstan and Brother Oswig / Bishop Aethelhard (Sworn) | 4 | 0 | new |
| `dlg_ch14_envoy_folk` | Saewine / a fisher-girl with Wulfstan's message / a village reeve | 4 | 0 | new |
| `dlg_ch14_food` | Asgeir (or Beornoth), player | 4 | 1 | new |
| `dlg_ch14_ride_a`, `dlg_ch14_ride_b` | companion of choice, player | 6 each | 0 | walk-and-talk |
| `bark_ch14_tees` | Bolli, raiders, allies | 8 barks | 0 | |
| `dlg_ch14_guides` | two Saxon guides (Beorn and Ceadwalla), player | 5 | 1 | new |
| `dlg_ch14_council` | captains by snapshot, Cenwulf or Wulfstan, player | ~20 including plans | 3 | new; turning point below |
| `dlg_ch14_night_eydis`, `_wynstan`, `_sigtrygg`, `_cenwulf`, `_beornoth` | that companion, player | 8 each | 1 each | new; turning points below |

**Envoy turning points** (the line each tier is built around).

> **Kin, Honoured and `a4_sigtrygg_present`**
> **SIGTRYGG (N):** *(swinging down from his horse, stiffly)* Three ships. All I have that floats. The rest
> of the Kin come behind with whatever Hrolf didn't burn.
> **PLAYER (N):** You didn't have to come.
> **SIGTRYGG (N):** I did. I've a debt in that hall. *(He looks north.)* I'll pay it in the coin it was taken in.
>
> **Kin, Trusted, Sigtrygg rejected or captive**
> **ASGEIR (N):** *(limping up, Kolbeinn grinning behind him)* The Grey One stays on the Ouse. Said you'd
> not want his face. He never said we couldn't come.
>
> **Kin, Hostile**
> **KIN RIDER (N):** *(throwing down an arrow snapped in two)* Eydis Sigtryggsdottir sends you half. She'll
> give you the other half in Haldwick harbour.
>
> **Great Army, Honoured**
> **ARNBJORN (N):** *(leaning on his two sticks)* Hrolf is an outlaw under the Whitestone peace. Half his
> men know it. The other half will learn it when the silver stops. If you want to talk them out of that
> hall, boy, I'll walk up the road beside you. I'm too old to be shot at, and too stubborn to notice.
>
> **Great Army, Hostile**
> **SVEIN RED-SHIELD (N):** Hrolf pays in silver. You pay in speeches. *(He spits.)* We'll be on the walls.
>
> **Crown, Honoured**
> **BEORNOTH (E):** *(dismounting with a grunt)* Sixty thegns, forty fyrd, six ladders, and a ram the lads
> call Old Mother, on account of she never stops knocking. And the King's word: take it, hold it, and
> don't make him sorry.
> `{IF a2_saved_king}` **BEORNOTH:** He said to tell you he remembers who came for him through the fire.
> `{IF Crown ≥ 75}` **BEORNOTH:** *(producing a charter with a blue seal)* "Aldric, son of Eadwulf, is heir to
> Haldwick by our gift." He made me learn it by heart in case I lost it. I nearly did. Twice.
>
> **Crown, Hostile**
> **SIGERIC THE REEVE (E):** The King takes no side in a quarrel between a Danish raider and an outlaw. He
> will remember who wins.
>
> **Church, Honoured**
> **WYNSTAN (E):** The bishop sends banners, Brother Oswig, and a letter forbidding any priest in Northumbria
> to bless Osric's men. *(dry)* The letter is longer than the banners.
> `{IF Church ≥ 75}` **AETHELHARD (E):** I will come to Haldwick myself. I have buried enough men in the name
> of that hall. I would like to bless some who mean to live.
>
> **Folk, Honoured, `sq_thrall_helped`**
> **SAEWINE (E):** *(thirteen, out of breath)* Mother says the fishermen remember. There's a cave under
> Haldwick, my lord. I've been in it twice. *(beat)* Once on purpose.

**`dlg_ch14_council`: the postern (twist 6).** Plays after `cs_ch14_council`.

> **WULFSTAN (E):** Built it from memory and wreck-wood. Every stake where it stands. Every torch where
> they hang it.
> `{IF Beornoth present}` **BEORNOTH (E):** It's very good. Is that a sheep?
> **WULFSTAN:** That's the well.
>
> `{IF oath ≥ 4 AND Cenwulf at the council}`
> **CENWULF (E):** *(He puts one finger on the small gate in the west wall.)* Here.
> **PLAYER:** The postern.
> **CENWULF:** Your uncle opened it once, for Danes. *(He looks round the table: Wulfgar, Beorhtel, the twins,
> Wulfstan, whoever came.)* I told you in a slave-pen, lad. When you come home, we'll be waiting.
> *(beat)* We waited.
> **PLAYER:** Sixteen years.
> **CENWULF:** I was counting.
> `{IF sq_oaths_wulfgar}` **WULFGAR (E):** *(slow, deep)* The garrison wants its horses shod and its mail
> mended for Midsummer. I'm the only smith on the headland. They let me in by the main gate every
> morning. On Midsummer Eve I'll bring my striker. *(He looks at Cenwulf.)* A deaf old man in a hood.
> **CENWULF:** I can be deaf.
>
> `{IF oath ≥ 4 AND a2_cenwulf_north}` *(Cenwulf has been in the village since winter; Wulfstan speaks for him.)*
> **WULFSTAN:** Cenwulf says the bar's new, and heavy, and he's been practising lifting it. *(beat)* He says to
> tell you his back hurts.
>
> `{IF oath ≥ 4 AND Cenwulf not available AND NOT sq_oaths_wulfgar}` *(A4-5)*
> **WULFSTAN:** Wulfgar the Ox keeps the forge under the walls. He doesn't know you. He knew your father.
> I'll row down tonight and tell him the boy with the scar has come home. He'll open it.
>
> `{IF oath < 4}` *(The postern token is grey. The player touches it.)*
> **PLAYER (thought, voiced):** Four of Father's men inside the walls would do it. I have *{oath}*.
> `{IF Cenwulf present}` **CENWULF:** We're too few, lad. Old men, and fewer of them than I'd like.

**Route plans** (one line each when the token is picked up):

| Token (shape) | Captain | Line |
|---|---|---|
| Postern (a key) | Cenwulf / Wulfstan | "Small team, no mail, the ravine at the change of the watch. When the bar lifts you're inside before they've finished their prayers." |
| Sea-cave (a fish) | Saewine / Wulfstan | "Lowest water of the summer's on Midsummer Eve. The cave comes up under the bakehouse. Smugglers' stair. Osric's smugglers." |
| Sea (a prow) | Sigtrygg / Eydis / Radbod | "We row in under the walls, beach at the village and go up the sea stair with our shields over our heads. Loud. Honest. Danish." (Radbod: "I bring you to the beach. What happens on the beach is not in our contract.") |
| Siege (a ram's head) | Beornoth | "Old Mother up the road, ladders on the south wall, and we keep knocking till somebody answers." |
| Parley (a green branch) | Arnbjorn | "I walk up to the gate and remind a hundred Danes their silver comes from a Saxon outlawed by two kings. You talk. I lean." |
| Frontal (a fist) | the player | "There's no clever way in. Then we go in the stupid way, and we go in first." |

**Why Midsummer Eve** (any captain, after the choice): "Midsummer Eve. Osric keeps the fires like his
father did, and the garrison keeps the ale. And the sea goes further out that night than any other this
summer."

**Night-before turning points.**

> **`dlg_ch14_night_eydis`** (`a4_eydis_with_you`)
> **EYDIS (N):** Tomorrow you walk into the hall where it started. *(She turns a small knife over in her
> fingers.)* `{IF pro_eydis_friend}` Do you remember this?
> **PLAYER (N):** You gave it to me in the yard. You were ten. You said if I cried you'd cut my ear off.
> **EYDIS (N):** I meant it. *(beat)* Whatever you call yourself after tomorrow, I want to be the one who
> says it first. Not Hrolf. Not a priest. Me.
> ▶ "Then say it now." / "Wait for dawn." / `{IF eydis_romance}` "Stay." → `bond.eydis +1`; "Stay." sets `a4_eydis_night`.
>
> **`dlg_ch14_night_wynstan`** (Wynstan present)
> **WYNSTAN (E):** Two hundred pages about you. *(He lifts the satchel.)* I've left the last one blank.
> **PLAYER:** Superstition?
> **WYNSTAN:** Craft. I don't know how it ends, and I won't lie in ink. *(beat)* Last spring I wrote a name on
> the first page. `{IF hub_s_wrote_aldric}` "Aldric." `{IF hub_s_wrote_ulfr}` "Ulfr." `{IF hub_s_wrote_both}`
> "Both", which my old abbot would call bad Latin. I can scratch it out.
> `{IF a3_wynstan_faith_broken}` **WYNSTAN:** I stopped praying in the fens. I didn't stop writing. Make of that
> what you like.
> ▶ "Leave it." / "Scratch it out. Write it tomorrow." → `trust.wynstan +1`
>
> **`dlg_ch14_night_sigtrygg`** (`a4_sigtrygg_present`)
> **SIGTRYGG (N):** *(He drops a leather bag by the fire; it chinks.)* Thirty pieces. Not the same coins. The
> same weight. I've carried it since the fens.
> **PLAYER (N):** What will you do with it?
> **SIGTRYGG (N):** Give it back. There's a man in that solar who paid it. *(grim)* I'd like him to have his change.
> ▶ "It isn't your debt alone." / "Then pay it." → `bond.sigtrygg +1` (foreshadows Ch 16 option 5)
>
> **`dlg_ch14_night_cenwulf`** (Cenwulf with you, not inside)
> **CENWULF (E):** Hwita'd be sixteen. Old for a dog. *(beat)* I put her on your mother's grave myself. She
> wouldn't come off it.
> **PLAYER:** Leofrun dreams of a white dog.
> **CENWULF:** Then she remembers more than she knows. *(He turns the player's scarred hand palm up.)*
> The sharp end, lad. Tomorrow you make sure it belongs to the other fellow.
> → `trust.cenwulf +1`
>
> **`dlg_ch14_night_beornoth`** (Beornoth present)
> **BEORNOTH (E):** Know what I like about you? You're the only man I ever met who can lose an argument in
> two languages. *(He passes a flask.)* If it goes wrong tomorrow, I'll carry you out. If it goes right,
> I'll still carry you. I'll just complain more.
> ▶ Drink / Hand it back → `Crown +2` / none

### 5.9 Side content unlocked and companion moments

- **Unlocked when the hub opens (beat 4):** SQ19 The Old Oaths (journal entry lists the men Cenwulf named in
  Ch 3 if `ch3_asked_men`; otherwise Wulfstan names them), SQ20 Ships for Silver (Radbod's cog seen from the
  moor crest), D1 campfires, D2 outposts (both marked when seen), D3 the Wending Stone.
- **SQ21 Hrolf's Thrall** starts on the camp's second night (horns and dogs below Haldwick).
- **Respec:** Thordis the volva on the Thing-field (beat 1 only; Act IV's last respec before the finale).
- **Companion moments:** the walk-and-talk rides (beats 2 and 4) with any companion; Kolbeinn's first look at
  Haldwick ("It's *small*." Asgeir: "So's a knife."); Beornoth and Arnbjorn meeting (if both present) and
  finding they fought on opposite sides at Whitestone ("You were the one with the stupid helmet." "It's a
  very good helmet."); Eydis racing Kolfaxi on the moor if `bond.eydis` ≥ 3.

### 5.10 Failure states and retries

| Beat | Can fail? | What happens |
|---|---|---|
| 1, 2, 4, 5 | no | |
| 3 Tees | yes | death returns to C2 (wave 1) or C3 (wave 2) |
| 6 assassins | yes | death returns to the start of the attack (the talk already chosen is kept) |

Checkpoints: C1 Thing-field, C2 the ford bank, C3 the stockade, C4 the council tent (also the hub's save
point). Leaving the region by the south road asks "Return to Jorvik?" (fast travel to the Thing-field for
the volva) and back.

### 5.11 Accessibility

- **Follow the column:** hold a button and the horse follows the road at a canter (rides become pure
  walk-and-talk).
- **Map table:** each route token has a distinct shape and name, not only a colour; locked tokens state the
  reason in text and voice.
- The ford's deep channel is marked with foam and a lower camera angle, not colour alone.
- All five envoy micro-scenes are subtitled with speaker and language tags; the field has seats where the
  scene can be watched without walking (accessibility "skip walking" teleports to the next envoy).

### 5.12 Reactivity

1. **Every envoy scene** is chosen by that faction's tier (5.8); empty envoy places stay empty in the camp.
2. **Who leads the Kin**: Sigtrygg (forgiven), Eydis (Kin Honoured, Sigtrygg absent), Asgeir and Kolbeinn
   (Trusted), a rider with a split arrow (Hostile).
3. **`a2_saved_king`** adds Eadric's message through Beornoth; `a4_named_heir` brings the charter.
4. **`sq_thrall_helped`** makes Saewine the Folk envoy and the sea-cave guide; `sq_cliffs_betrayed`
   changes Wulfstan's message to an apology ("I sold you to Osric's riders once. Let me pay that back.").
5. **The postern reveal** has four versions (Cenwulf at the table, Cenwulf already inside, Wulfgar by
   message, too few tokens).
6. **`hub_s_wrote_*`** decides the name in Wynstan's first page; `a3_wynstan_faith_broken` adds his line.
7. **`bjarki_spared`**: at the Tees Bolli says Bjarki "won't fight you, and Hrolf hates him for it"; with
   `bjarki_dead`, Bolli was Bjarki's foster-brother and fights to the death (no surrender).
8. **`a3_camp_strength`**: the fen recruits ride in the column at the milestone review (+5 men a point).
9. **`a4_food`** changes camp barks for the whole hub; **`a4_tees_guides`** changes SQ19 C and Ch 15 barks.
10. **`pro_promised_leofrun`**: in `cs_ch14_last_night` the cloaked figure on the wall turns, for one second,
    toward the moor, as if called.

---

## 6. Chapter 15: The Siege of Haldwick

### 6.1 Header

| Item | Value |
|---|---|
| Chapter | 15: **The Siege of Haldwick** |
| Year and season | Midsummer Eve, 23 June 884, about 22:00 to 02:30 (short northern night: dusk till 23:00, dark till 02:30, first grey light at the end; Ch 16 runs to sunrise at 04:40) |
| Location ids | `haldwick_siege_camp` (the eve), `haldwick` and its sub-areas (4.3): `haldwick_ravine`, `haldwick_postern`, `haldwick_main_gate`, `haldwick_yard`, `haldwick_well`, `haldwick_chapel`, `haldwick_bakehouse`, `haldwick_kitchen_passage`, `haldwick_sea_cave`, `haldwick_village`, `haldwick_sea_stair`, `haldwick_harbour_gate`, `haldwick_hall` (the great door only) |
| Unity scene | `L_haldwick_884` (4.1) with a route-specific additive scene: `L_h884_postern`, `L_h884_seacave`, `L_h884_sea`, `L_h884_siege`, `L_h884_parley`, `L_h884_frontal` (each holds that route's `RouteDef`, encounters and set dressing) |
| Critical-path target | **35 min on every route** (35 ± 2 is the pass mark, section 10). Type mixes by route are in 6.3. |
| Optional target | none inside the chapter (the hub is closed from the council on). Each route has 1–3 *side moments* (freeing thralls, the chapel, a memory echo) of 20–40 s that are counted inside the route's E minutes. |
| Intensity | 5, the biggest set piece in the game: 6 routes × (stealth or wall) + allied events. |
| Playable character | `ulfr` |

### 6.2 Goals, story purpose and what the player learns

| | |
|---|---|
| **Player goal** | "Take Haldwick." Sub-goals are route-specific (6.5–6.10) but every route ends with the same two: **"Break the great door."** and **"Find Hrolf."** |
| **Story purpose** | Pay off the whole game in one night. Every faction choice becomes visible as men on the walls, ships in the bay or empty places. The postern route turns the act's central wound (a gate opened for killers in 867) into healing: the same gate, opened by the same household, for the son. Every route ends at the same door, so Ch 16 can be one fixed set piece. |
| **What the player learns** | What his choices *built*. The muster screen (6.4) names every contingent and the choice behind it; the eve speech names the dead; the barks during the fight name the deeds (the Tees guides, the food, the village, the Witan, Ashby Ridge). Systems: nothing new; every route reuses a mastered system at its largest scale (stealth from Ch 3, Ch 7 and Ch 9; the shield wall from Ch 5 and Ch 12; the Thing debate from Ch 4). |

### 6.3 Route summary (pick one at the Ch 14 map table)

| Route | Type mix (min) | Core play | Signature moment | Share |
|---|---|---|---|---|
| **Postern** (6.5) | E 3, C 6, S 16, D 4, K 5, I 1 = 35 | small-team stealth; silence three horn posts; open the main gate from inside | an old man in a hood lifts the bar of the postern, for the son, in the same torchlight as 867 | 25% |
| **Sea-cave** (6.6) | E 3, C 12, S 10, D 3, K 5, I 2 = 35 | a coble at low tide; the smugglers' store; up the cut stair into the bakehouse | the honey-cake baker of 867 recognises the boy who stole them | 15% |
| **Sea assault** (6.7) | E 3, C 11, W 12, D 3, K 6 = 35 | longships, beach landing, the sea stair under rolling barrels | the shield-roof run-in under fire-arrows; the harbour gate falls | 15% |
| **Full siege** (6.8) | E 2, C 10, W 15, D 2, K 5, I 1 = 35 | the ram "Old Mother", ladders, the gate passage, the yard wall | Osric on the wall in the torchlight, shouting down to "the Dane" | 20% |
| **Parley** (6.9) | E 4, C 8, S 2, D 12, K 6, I 3 = 35 | the speech duel at the gate with Arnbjorn | half of Hrolf's army walks out of Haldwick with their shields reversed | 10% |
| **Frontal** (6.10) | E 2, C 14, W 12, D 2, K 5 = 35 | mast ram without a roof; breach; the yard wall | a friend dies in the breach, by name | 15% |

All six converge on the **great door** (`enc_ch15_great_door`, 6.11) and end in **`cs_ch15_hall_fire`**
(Hrolf sets the hall alight rather than give it up), which hands straight into Ch 16.

### 6.4 Shared opening: the eve (`cs_ch15_eve`, 60 s, every route's beat 1)

The camp at dusk on Midsummer Eve. The army is drawn up by contingent; the player's eve speech is the
cutscene's last shot.

| Shot | Length | Camera and action | Variants |
|---|---|---|---|
| 1 | 8 s | Wide from the moor crest: Haldwick on its rock, the Midsummer fires being lit along its walls, the sea gone far out below (the low tide) | `a4_village = fired`: a red glow on the harbour roofs below the burh |
| 2 | 14 s | Slow dolly along the drawn-up army from the left: each contingent held 2 s (Kin red-brown wolf shields; ravens; blue cross shields with Old Mother behind; white Church banners; fishermen with boat-hooks; the old men of Haldwick in a knot of six); an empty contingent is shown as bare trampled grass and a dropped banner pole | built from the snapshot; the dolly length is fixed, the hold per contingent is longer if fewer came |
| 3 | 6 s | Medium: the companions who came, in a row: Eydis (or Asgeir), Wynstan, Beornoth, Sigtrygg, Cenwulf | absent companions leave gaps; `a4_sigtrygg_present`: Sigtrygg strapping on the Grey Wolf (or an old axe) |
| 4 | 10 s | `evt_bishop` only: Aethelhard on a cart blessing the front ranks; otherwise Wynstan alone, quietly, with no stole (or, with `a3_wynstan_faith_broken`, simply standing with them) | |
| 5 | 22 s | The player on horseback in front of the army; the eve speech (one of three by Name band; below) | `a4_named_heir`: Beornoth holds up the charter as he begins |

**Eve speech** (written in full; voice in one breath, 50–60 words).

> **Name ≥ +3 (Aldric):** "Sixteen years ago I ran from that hall with my father's blood on the floor behind me. Tonight
> I'm going back up that road. Not for revenge. Revenge is what Hrolf came for. I'm going home. If you came
> for silver, there's silver in that hall. If you came for me, stay close. Haldwick!"
>
> **Name −2..+2 (between):** "Some of you call me Aldric. Most of you call me Ulfr. Tonight I don't care
> what you call me, as long as you call it from inside those walls. Hrolf burned my home once. He doesn't
> get to keep it. Up!"
>
> **Name ≤ −3 (Ulfr):** "The man in that hall took my father's head and my Danish father's ships. He thinks
> his walls are high. They're wood. Wood burns. And a wolf can climb. Odin's watching. Let's give him
> something to look at!"

The army's cheer is a `CrowdDirector` layer whose volume is the total men present; with fewer than 40 men
(the Red Ground frontal case) there is no cheer, only Kolbeinn shouting "Ha!" alone, and a beat of silence.

**The troop display** (`MusterService` UI, during the hand-off to play, 0 s of extra time): a parchment
card along the bottom of the screen for 6 s listing "Who came" in two columns, e.g. "Sigtrygg's longships,
90 men (you forgave him at Swanholm)" / "No royal thegns (the King remembers the Witan)". It can be reopened
from the pause menu (the order of battle, 2.1). This is the act's clearest piece of reactivity, so every
line names its cause.

### 6.5 Route A: the Postern (`L_h884_postern`)

**Conditions:** `oath` ≥ 4. The opener is Cenwulf (`a4_cenwulf_inside`) or Wulfgar (A4-5).
**Team:** the player and **two companions** chosen at the prep beat (stealth-capable companions are
marked; Beornoth "is not built for small doors" but can still be taken, and is louder: sight cones +10%
toward the team).

#### 6.5.1 Layout

| # | Area | Size | Landmarks | Routes | Checkpoint |
|---|---|---|---|---|---|
| 1 | The ravine head | 40 × 30 m | a dead ash; the beck; the place where the boy was found unconscious in 867 (memory echo if `memories` ≥ 2) | — | P1 |
| 2 | The ravine path | 200 m long, 3–8 m wide | gorse banks, the beck crossing on stepping-stones, the old shepherd's hut (cover) | **main:** the path (2 patrols of 2 and a hound; if `sq_watch_protected`, Leodred is in the second patrol and throws down his spear when he sees Cenwulf's sign: that patrol is one man); **alternate:** the beck bed (crouch-wade, slower, no scent for the hound); **secret:** Cola's goat-track along the ravine wall (SQ21 protect), skips the second patrol | P2 at the hut |
| 3 | Under the postern | 20 × 15 m | the postern door in the SW corner (new, iron-bound since SQ5); a lantern niche | — | P3 |
| 4 | The west yard and the well | 70 × 45 m yard; well at the centre | horn post 1 at the well; the Midsummer fire in the yard; Osric's Saxons drinking; byre with thralls | **main:** along the stables (Tidwine's) and the byre; **alternate:** under the hall's west eaves (dark, but under the solar windows) | P4 at the byre |
| 5 | The chapel and the wall-walk | chapel 12 × 6 m; wall-walk 2 m wide | Eadwulf's grave (inside, interact: memory); horn post 2 on the wall-walk by the chapel | **main:** the wall-walk ladder; **alternate:** through the chapel and up its bell-ladder | P5 in the chapel |
| 6 | The main gate tower | gate passage 10 × 5 m; tower 6 × 6 m, 3 floors | horn post 3 on the tower top; the windlass on the first floor | the stair; or the outside of the tower via the beam ends (climb) | P6 at the tower foot |
| 7 | The yard to the great door | 70 m | the well; the hall's great door | — | P7 |

```
  POSTERN ROUTE                                             N
                         ##### NORTH WALL ####################################
   ravine head (P1)      #  SOLAR  ==========  THE HALL  ===========  bakehouse #
    \  dead ash          #  (west)  [great door, south face] (P7)   kitchen    #
     \  patrol 1 + hound #                                                      #
      \ ~~beck~~         #   stables(Tidwine)        (1) WELL horn post         #  harbour
   hut (P2)  patrol 2    #   byre/thralls (P4)       yard fire                  #  gate
      \   Cola's goat-   #                                                      #
       \  track (secret) #  chapel (P5) + Eadwulf's grave                       #
  P3 [POSTERN] SW corner #   (2) wall-walk horn post                            #
                         ####################[ MAIN GATE ](3) tower top ########
                                              windlass 1st floor (P6)
                                                 |  the road down the neck  -> army
```

#### 6.5.2 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The eve (`cs_ch15_eve`) | K 1 | 1 | 6.4 | `CutscenePlayer` | 60 s |
| 2 | Prep | E 1 | 1 | The quartermaster's cart in the camp: swap mail for wool (silent movement +25%, armour −40%) or keep it; blacken the blade; pick up the hooded lantern | `PlayerController`, `InventoryService` | 3 interacts × 20 s |
| 3 | Choose the team; the walk down | D 1, E 1 | 2 | Pick two companions (one-line accept each; a decline from anyone whose bond is low: "Take someone who wants to die quietly"); walk to the ravine head in the dark with the army's torches moving off toward the road behind you | `DialogueRunner`, `PartyService` | 2 × ~30 words + choice 30 s ≈ 1 min D; 90 m at walk ≈ 1 min E |
| 4 | The ravine (`enc_ch15_ravine`) | S 4 | 4 | 200 m of ravine; patrol 1 (2 spearmen + a `war_hound` on a leash: the hound smells, the men see); patrol 2 (2 spearmen) at the hut; takedowns or slip past | `StealthDirector` (scent cones for hounds) | 160 m at crouch 1 m/s = 2.7 min + the 40 m beck section at walk 1.5 m/s = 0.4 min + patrol waits 0.3 min = 3.4 min × 1.2 retry ≈ 4 (the path was 250 m; the old sum was 4.2 min before retries, so it is shortened rather than the minutes raised) |
| 5 | The signal; the bar lifts (`cs_ch15_postern`) | K 1.5 | 1.5 | Swing the hooded lantern three times (`sq_cliffs_lantern` sets it as Wulfstan's old signal; otherwise Cenwulf's). The cutscene mirrors 867 shot for shot (6.5.4) | `CutscenePlayer` | 90 s |
| 6 | The reunion inside the postern (`dlg_ch15_postern_reunion`) | D 1.5 | 1.5 | Cenwulf (or Wulfgar) and the old men inside; whispered. **If `a2_cynewald_hanged` is false:** Cynewald the steward came to check the bar at the watch-change and is bound and gagged in the corner: kill, let go or leave bound (`a4_cynewald_fate`) | `DialogueRunner` | ~150 words ≈ 1.1 min + a 30 s key choice (only if Cynewald lives; otherwise Cenwulf's extra lines fill it) |
| 7 | The west yard and the well horn (`enc_ch15_yard_stealth`) | S 5 | 5 | Cross the yard during the Midsummer drinking: 8 Saxon drinkers (wide but sleepy cones), 4 Danish sentries, Tidwine the groom in the stables; silence horn post 1 at the well (one guard with a horn; kill or steal the horn) | `StealthDirector`, `CrowdDirector` (drinkers) | 70 m crossed by a 3-leg path at crouch (~2.5 min) + one takedown sequence + waits; × 1.2 ≈ 5 |
| 8 | The chapel and the wall-walk horn | S 3 | 3 | Through the chapel (Eadwulf's grave: 20 s interact, optional, counted here); up to the wall-walk; horn post 2 (2 guards who walk apart and together) | `StealthDirector` | ~40 m + 2 takedowns; × 1.2 ≈ 3 |
| 9 | The gate tower approach | S 4 | 4 | Along the wall-walk to the gate tower; the tower top horn post 3 (Ceolberht's watch: 3 men). Silence the top first or go for the windlass; each horn blown starts the "go loud" fallback | `StealthDirector` | ~60 m on a 2 m walk with 3 watchers + a climb; × 1.2 ≈ 4 |
| 10 | The windlass | I 1 | 1 | The gate's double bar is held by a windlass and a pin: a 3-step sequence (knock out the pin, cut the counter-weight rope, turn the windlass) with the guards in the room below listening (each loud step needs to wait for the yard's noise: a song, a cheer at the fire) | `InteractionSystem` with timing | 3 steps × 20 s |
| 11 | The tower fight (`enc_ch15_tower`) | C 2 | 2 | The men in the guardroom hear the bar fall: 4 `osric_spearman` on the stair (2 m wide, one at a time) | `CombatDirector` | small skirmish 1.6 min × 1.25 = 2 |
| 12 | The gate opens (`cs_ch15_gate_open`) | K 1 | 1 | The main gate swings in; the army's torches come up the road at a run | `CutscenePlayer` | 60 s |
| 13 | Ceolberht (`dlg_ch15_ceolberht`) | D 1 | 1 | Ceolberht, the gate-captain, trapped in the gate passage between your army and his own: he offers the solar stair and Osric's guard roster for his life. Hang, spare, or pay him to go south (`a4_ceolberht_fate`) | `DialogueRunner` | ~90 words + 30 s key choice |
| 14 | Regroup | E 1 | 1 | The army fills the yard; allies' support events play here at their largest (the old men of Haldwick form up with the army; thralls freed from the byre, if done); walk to the great door with the army | `CrowdDirector`, `AllyEventDirector` | 70 m at jog with 2 event look-ats ≈ 1 min |
| 15 | At the great door (`dlg_ch15_hall_door`) | D 0.5 | 0.5 | One companion line at the door (6.11.2) | `BarkSystem` | ~30 words |
| 16 | The great door (`enc_ch15_great_door`) | C 4 | 4 | 6.11 | `CombatDirector` | large skirmish 3.2 × 1.25 = 4 |
| 17 | The hall fire (`cs_ch15_hall_fire`) | K 1.5 | 1.5 | 6.11.3 | `CutscenePlayer` | 90 s |
| | **Total** | E 3, C 6, S 16, D 4, K 5, I 1 | **35** | | | |

**Go loud** (`a4_postern_loud`). If any horn is blown before beat 10, a horn sounds across the burh, the
garrison wakes to Alert, and the route changes from beat 7 onward: the rest of the stealth (whatever is
left of beats 7–9) is replaced by an equal length of combat in the same spaces at 1.25× (fewer minutes
of play because combat is faster than stealth: the replacement uses 0.8 × the remaining stealth minutes as
combat, plus the cutscene `cs_ch15_horn`, 30 s, and the old men's charge from the postern, 20 s) so the
total stays within 35 ± 1. The gate still has to be opened by the windlass, now under arrows. The old men
take the risk: **if loud, one of them always falls** (the same order as below), even with 5 tokens.

**Who falls with exactly 4 tokens** (`a4_retainer_fell`; with 5 nobody falls unless loud): the first
present in this order: Beorhtel, Wulfstan, Ebba. He dies in the tower fight's last moments, on the windlass,
holding the bar up (an in-engine 10 s moment inside beat 11; his last line is below). Cenwulf never falls in
Ch 15 (A4-6); in the Red Ground he dies in Ch 16 (A4-26).

#### 6.5.3 Encounters

| Encounter | Enemies | Arena | Normal tuning | Difficulty | Faction and choice effects |
|---|---|---|---|---|---|
| `enc_ch15_ravine` | patrol 1: 2 `osric_spearman` + 1 `war_hound`; patrol 2: 2 `osric_spearman` | the ravine path, 200 m | hound scent cone 8 m, ignores darkness, blocked by water; 1 detection = alert, 2 = horn | Story: no hounds; Berserker: +1 patrol of 2 | **Folk ≤ −10:** +2 sentries at the hut. **`sq_cliffs_betrayed`** and Wulfstan not in the team: patrol 1 waits at the beck instead of walking. **Cola's map (SQ21 protect):** the goat-track (skips patrol 2). **`evt_thegns_feint`:** patrol 2 is called to the main gate after 60 s. |
| `enc_ch15_yard_stealth` | 8 Saxon drinkers (seated; vision 50%), 4 Danish sentries, horn guard 1 | the west yard, 70 × 45 m | drinkers are cover and danger: a drinker who stands up to piss is a moving sight cone | Story: 2 sentries; Berserker: 6 | **`evt_leofrun_ale`:** drinkers asleep (no cones). **`evt_harbour_rising`:** 3 sentries leave for the harbour. **`evt_grey_sails`:** 2 sentries leave for the sea wall. **Kin ≤ −40:** Eydis patrols the harbour wall at the yard's east edge (a strong cone; avoid her; she does not cross the yard). |
| horn post 2 | 2 `osric_spearman` | wall-walk 2 m wide | | | `evt_rock_archers`: one is shot from the rocks (look-at moment) |
| horn post 3 + `enc_ch15_tower` | tower top: 3 `danish_bowman`; guardroom: 4 `osric_spearman` | tower 6 × 6 m, stair 2 m | | Story: 2 + 2; Berserker: 4 + 5 | `evt_leofrun_ale`: −1 man in the guardroom; `a4_tees_guides = hanged`: the guardroom men refuse to surrender at 25% morale |
| go-loud fallback | the remaining stealth enemies wake: about 10–14 men in the remaining spaces, in 2 waves | same | 0.8 × remaining stealth minutes × 1.25 | | |

#### 6.5.4 Cutscene `cs_ch15_postern` (90 s, Timeline; the mirror of `cs_pro_postern`, act1 Prologue)

Every shot repeats an 867 shot's framing, lens and timing, with the roles changed. The 867 version is
intercut for 1 second at three points (marked ◆) as a desaturated flash.

| Shot | Length | Camera and action |
|---|---|---|
| 1 | 10 s | Low angle from the ravine path: the dark wall; the lantern in the player's hand swung three times (the 867 shot: a torch swung once from the wall) |
| 2 | 8 s | Inside, on the far side of the door: a hooded old man shuffles down the wall's inner stair; we do not see his face |
| 3 | 6 s | ◆ 867: a man's hand on the bar, a boar ring catching the torch. 2026 reverse: an old, scarred, ringless hand on the same bar |
| 4 | 12 s | Extreme close: the iron-bound bar lifting, slowly, with effort; a grunt of an old back |
| 5 | 8 s | The door opens a hand's width; torchlight from inside falls across the player's face and his scarred palm |
| 6 | 6 s | ◆ 867: Danes pushing in through the same gap, axes up |
| 7 | 15 s | Reverse: the hood goes back. **Cenwulf** (or **Wulfgar**, a big grey man in a smith's apron). Behind him in the dark: the old men who came (each shown: Wulfstan's beard, Beorhtel's ferryman hat, the twins' scarred hands, Ealhstan with a pen-knife instead of a blade) |
| 8 | 6 s | ◆ 867: the boy in the yard, turning to look at a door that should have been shut |
| 9 | 19 s | Two-shot in the doorway. Cenwulf's line (below); the player steps in; the door is closed gently behind the team; the bar is laid in its brackets **but not dropped** |

> **CENWULF (E):** *(very quietly)* I've been waiting at this door since your mother died. *(beat)* You took
> your time, lad.
> `{IF Wulfgar opens (A4-5)}` **WULFGAR (E):** *(slow)* Wulfstan said a boy with a scar. *(He takes the
> player's right hand and turns it over. A long look at the palm.)* Eadwulf's boy. Come in. Quietly. Your
> uncle doesn't sleep.

#### 6.5.5 Dialogue: `dlg_ch15_postern_reunion` (beat 6, ~150 words; whispered; dialogue camera in a 4 × 3 m space)

> **PLAYER (E):** How many of you are there?
> **CENWULF:** *{oath}*. Old, slow and as quiet as our knees let us. *(He counts on his fingers.)* Ecca and Ebba
> have the byre; they'll free the thralls when you open the gate. Beorhtel's on the sea wall with a boat-hook.
> Wulfstan's — `{IF Wulfstan in team}` with you, God help you. `{ELSE}` where he always is. Being right about tides.
> `{IF Ealhstan token}` **EALHSTAN (E):** I have the guard roster. *(beat)* I copied it. Old habits.
> **CENWULF:** There are three horns. Well, wall, gate tower. If one sounds, every Dane on this rock wakes up
> with an axe in his hand. *(beat)* Don't let one sound.
> `{IF oath = 5}` **CENWULF:** All six came, lad. All six. I didn't think we'd get the twins off their sheep.
> **EBBA (E):** The sheep came too.
> **ECCA (E):** One sheep.

**The Cynewald choice** (`a2_cynewald_hanged` false; Cynewald bound and gagged in the corner; the gag
pulled down for one line):

> **CYNEWALD:** I only kept his books! I never — *(Cenwulf puts the gag back.)*
> **CENWULF:** He came down to check the bar. He's checked it every Midsummer Eve for sixteen years. He knew
> what this door is.
> ▶ **"Kill him."** → `a4_cynewald_fate = killed`; `Army +2`, `Folk −2`; done off-screen by Wulfgar with one sound
> ▶ **"Let him go. He'll run."** → `let_go`; `Folk +2`, `Crown −3`; **risk:** if the garrison is at Suspicious (Folk ≤ −10 or
> `sq_ships_betrayed`), Cynewald raises horn post 1 himself (a scripted detection at the well, so it is "go
> loud" unless the player gets to the well first: a 15 s chase across the yard's edge)
> ▶ **"Leave him tied. For the King."** → `bound`; `Crown +5`; Osric's fate scene adds a line (Cynewald testifies if the
> King takes Osric; 8.3)

#### 6.5.6 Other key lines

> **Retainer's fall** (with 4 tokens, on the windlass; 10 s in-engine):
> **BEORHTEL (E):** *(the bar on his shoulder, an arrow in his side)* Held a ferry rope through a flood in
> sixty-nine. *(He doesn't let go.)* This is nothing. Go on, Aldric. *(He calls him Aldric whatever the Name
> band; it is the only name the old men know.)*
> `{IF Wulfstan falls}` **WULFSTAN (E):** Tide's turning. *(He smiles.)* Told you it would.
> `{IF Ebba falls}` **EBBA (E):** Ecca. Ecca, mind the sheep. *(Ecca, beside him, says nothing at all.)*

### 6.6 Route B: the Sea-cave (`L_h884_seacave`)

**Conditions:** Folk ≥ 40. **Guide:** Saewine (`sq_thrall_helped`) or Wulfstan. **Team:** the player, the
guide (non-combat after the cave), and one companion; 20 picked men follow through the cave after beat 9
and hold the gate with you.

#### 6.6.1 Layout

| # | Area | Size | Landmarks | Routes | Checkpoint |
|---|---|---|---|---|---|
| 1 | Wulfstan's cove | 30 × 20 m | the beached coble, nets, a driftwood fire | — | V1 |
| 2 | The cliffs by water | 500 m of coast | the Mare's Teeth (rocks that show only at low tide); the Corpse-Gull's anchor light | the coble (2.5 m/s) | — |
| 3 | The sea-cave mouth and tide hall | tide hall 40 × 20 m, 6 m high | weed-hung walls; the waterline marks; channels that flood as the tide turns | **main:** the channel gates (puzzle); **alternate:** the swim through the drowned arch (faster, 30 s of held breath, no torch) | V2 |
| 4 | Osric's store | 30 × 15 m | barrels of Frisian wine, Osric's tally sticks, wool bales, a chest of Rhenish glass | **main:** between the stacks; **alternate:** the gallery of the old smugglers above | V3 |
| 5 | The chimney and the cut stair | 25 m vertical | rope ladder, cut steps, the bakehouse floor-stone above | climb | V4 |
| 6 | The bakehouse and kitchen passage | bakehouse 10 × 8 m; passage 20 m | ovens; Tidburh the baker; the passage door to the hall's east end (barred: not the way) | out into the yard by the bakehouse door | V5 |
| 7 | The east yard to the main gate | 90 m | the harbour gate on the right; the siege forge; the well | **main:** behind the forge and the byre; **alternate:** the wall-walk | V6 |
| 8 | The gate passage | 10 × 5 m | the windlass, the winch, two gates | hold point | V7 |

#### 6.6.2 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The eve | K 1 | 1 | 6.4 | `CutscenePlayer` | 60 s |
| 2 | The cave mouth (`cs_ch15_cove`) | K 0.5 | 0.5 | The coble pushed off from the cove; the cliffs black; the Mare's Teeth showing | `CutscenePlayer` | 30 s |
| 3 | Prep | E 1 | 1 | In the cove: choose the companion; wool or mail (mail: −1 stealth tier but +40% armour); muffle the oars; the guide's torch-pot | `PlayerController` | 3 interacts × 20 s |
| 4 | The row (`dlg_ch15_coble`) | D 1.5, E 1.5 | 3 | Row the coble 500 m along the cliffs at low tide, threading the Mare's Teeth, under the Corpse-Gull's anchor light (a sweeping lantern: stop rowing when it passes) while the guide talks | `ShipDeck` (rowing), `DialogueRunner` walk-and-talk | 500 m ÷ 2.5 m/s = 200 s + 2 light waits × 20 s ≈ 4 min total, of which talk fills 1.5 min (~200 words) |
| 5 | The tide hall (`puzzle_ch15_tide`) | I 2 | 2 | The tide is turning: three wooden sluice-gates (the old smugglers' channels) route the inflowing water; set them so the path to the store stays dry for 2 minutes. Wrong settings flood a channel (wade, slower; never lethal) | `InteractionSystem`, water volume driven by a `TideClock` | 3 gates × 2 states; first try ~90 s + walking 30 s |
| 6 | Osric's store (`enc_ch15_store_stealth`) | S 5 | 5 | Six of Osric's men and Thorgils the quartermaster count casks by lantern; get through between the stacks or along the gallery; read Osric's tally sticks (journal: *Osric's trade*, 15 s, counted here) | `StealthDirector` | 30 m store, 6 guards; 3 sections × ~80 s; × 1.2 ≈ 5 |
| 7 | The store fight (`enc_ch15_store`) | C 4 | 4 | Thorgils catches the team at the chimney foot (scripted: he counts one cask short and comes looking); Thorgils + 4 men | `CombatDirector` | large skirmish 3.2 × 1.25 = 4 |
| 8 | The chimney | E 0.5 | 0.5 | Climb the cut stair | `PlayerController` climb | 25 m at 1 m/s ≈ 25 s |
| 9 | Up into the bakehouse (`cs_ch15_cellar`) | K 1 | 1 | The floor-stone pushed up; flour falls; Tidburh with a bread paddle | `CutscenePlayer` | 60 s |
| 10 | Tidburh (`dlg_ch15_tidburh`) | D 1 | 1 | The baker of 867 recognises him | `DialogueRunner` | ~130 words |
| 11 | The yard to the gate (`enc_ch15_east_yard`) | S 5 | 5 | 90 m through the east yard: the forge, the byre, Danes at the Midsummer fire, the harbour-gate watch; 20 men come up the chimney behind you and wait in the bakehouse until the gate is opened | `StealthDirector` | 90 m with 3 cover legs at crouch (~3 min) + 2 takedowns + waits; × 1.2 ≈ 5 |
| 12 | Hold the gate (`enc_ch15_gate_hold`) | C 4 | 4 | Open the windlass (10 s, under the hold's start) and hold the gate passage 3 min while the army runs up the 350 m road: 2 waves of 4; enemies try the winch | `HoldPointObjective`, `CombatDirector` | 3 min hold + first-wave setup; × 1.25 ≈ 4 |
| 13 | The gate opens fully (`cs_ch15_gate_open`) | K 1 | 1 | The army arrives at a run | `CutscenePlayer` | 60 s |
| 14 | The great door | C 4 | 4 | 6.11 | `CombatDirector` | 3.2 × 1.25 = 4 |
| 15 | The hall fire | K 1.5 | 1.5 | 6.11.3 | `CutscenePlayer` | 90 s |
| 16 | At the great door, after the fire starts | D 0.5 | 0.5 | One companion line (6.11.2) | `BarkSystem` | ~30 words |
| | **Total** | E 3, C 12, S 10, D 3, K 5, I 2 | **35** | | | |

(On this route the hall-door line plays after the fire, as the player looks at the burning doorway, because
the great-door fight follows the gate hold with no breathing space.)

#### 6.6.3 Encounters

| Encounter | Enemies | Arena | Normal tuning | Difficulty | Faction and choice effects |
|---|---|---|---|---|---|
| `enc_ch15_store_stealth` | 6 `osric_spearman` (2 static, 4 counting and moving) + Thorgils (static) | 30 × 15 m store | lanterns make bright pools; casks are cover; the gallery is dark but creaks (move slowly) | Story: 4; Berserker: 8 | **`a4_village = warned`** (not used on this route: the village choice is not offered on stealth routes). **Folk ≥ 75:** a fisherman inside the store (Gytha's cousin) knocks a lantern out at the right moment |
| `enc_ch15_store` | **Thorgils the quartermaster** (`saxon_thegn` variant: tally-staff and seax, 2× health, throws casks) + 4 `osric_spearman` | the chimney foot, 15 × 10 m, wet | 3.2 min | Story: Thorgils + 2; Berserker: + 6 | the companion fights; the guide hides (Saewine may throw a stone: a 2 s stagger) |
| `enc_ch15_east_yard` | 4 Danish sentries, 6 drinkers at the fire, 2 on the harbour gate, a `war_hound` at the forge | east yard | | | **`evt_leofrun_ale`:** drinkers asleep. **`evt_forge_holds`:** the forge is held by Cenwulf and Wulfgar (no hound; they signal the safe path with the forge's bellows). **Kin ≤ −40:** Eydis patrols the harbour wall; **`evt_harbour_rising`:** the harbour-gate watch leaves to fight the villagers |
| `enc_ch15_gate_hold` | wave 1: 4 `osric_spearman` from the tower; wave 2: 2 `raider` + 1 `berserker` + Ealdhun (who tries the winch) | gate passage 10 × 5 m + 10 m of yard | horn bar 3 min; the winch interact at 5 s closes the gate (kick them off) | Story: 3 + 3, 2 min; Berserker: 5 + 5 | the 20 picked men hold the passage with you (they lock shields as a 4-man wall at the inner gate; you are the free man). **`evt_thegns_feint`:** wave 1 −2. **`evt_deserters`:** wave 2's berserker becomes a raider. **`evt_heir_proclaimed`:** Ealdhun surrenders at 50% instead of 25% |

#### 6.6.4 Key lines

> **`dlg_ch15_coble`** (~200 words; the guide rows; whispered under the oars)
> `{IF Saewine}` **SAEWINE (E):** Mother says you're the lord's son. *(beat)* I said you can't be, you can't row.
> **PLAYER:** I can row.
> **SAEWINE:** Not quietly. *(beat)* That's the Mare's Teeth. You only see them twice a year. Midsummer and
> Midwinter. If we'd come tomorrow we'd be on them.
> `{IF Wulfstan guides}` **WULFSTAN (E):** I rowed Osric's wine in here for ten winters. *(He spits over the side.)*
> Every barrel paid for a Danish axe. I didn't ask. A man with nets to mend doesn't ask. `{IF sq_cliffs_betrayed}`
> And when his riders came asking about a boy with a scar, I told them which cave. *(beat)* So. Here's the cave.
> *(The Corpse-Gull's lantern sweeps toward them.)* **GUIDE:** Down. Oars up. *(Everyone holds still for 15 s;
> the light passes.)*

> **`dlg_ch15_tidburh`** (~130 words; the bakehouse; flour in the air)
> **TIDBURH (E):** *(a broad woman of fifty, the bread paddle raised like an axe)* Out! Out of my ovens, or by
> Saint Cuthbert — *(She stops. She looks at the player's face for a long time.)*
> **TIDBURH:** You. *(beat)* You stole one of my honey cakes. Off the bishop's own platter, at your father's
> last feast. I baked that pile myself.
> **PLAYER:** `{Name ≥ 0}` He caught me. `{Name < 0}` *(in Norse, then in English)* ... He caught me.
> `{IF pro_confessed_cake}` **TIDBURH:** And you owned up to him. The only one in this house who ever owned up to
> anything. `{IF pro_lied_cake}` **TIDBURH:** And you lied to a bishop's face. I laughed for a week.
> **TIDBURH:** *(She lowers the paddle.)* They said you were dead. I baked for the men who said it for sixteen
> years. *(beat)* The bar on the kitchen passage is on the hall side. Go out by the
> yard door. And Aldric — *(she presses a honey cake into his hand)* — you didn't steal this one.
> → +1 `honey_cake` (consumable: heals 30%, and a 5 s memory echo when eaten in Ch 16). Sets `memories +1` if
> the player has not found all of them.

### 6.7 Route C: the Sea Assault (`L_h884_sea`)

**Conditions:** Kin ≥ 40, or a Frisian deal in SQ20 (`sq_ships_outbid` / `sq_ships_blackmail`).
**Ships:** Sigtrygg's three (or the Kin's six at Sworn); or Radbod's two cogs and the *Sea-Wolf*. The
player is on the *Sea-Wolf* (his own ship since Act III) with his companions.

#### 6.7.1 Layout

| # | Area | Size | Landmarks | Checkpoint |
|---|---|---|---|---|
| 1 | The *Sea-Wolf*'s deck | 22 × 5 m | the mast, the steering oar, the shield rack | S1 |
| 2 | The run-in | 600 m of bay | the Corpse-Gull at anchor; the harbour mouth; archers on the sea wall | — |
| 3 | The beach below the village | 120 × 30 m | boat-sheds, net racks, the slip; Hrolf's beach wall of 20 | S2 |
| 4 | The village lanes | 150 × 80 m | Gytha's house, the smoke-houses, the well-head | S3 at the well-head |
| 5 | The sea stair | 90 steps, 4 m wide, 40 m climb | barrels; the turn halfway ("the Widow's Landing") | S4 at the Widow's Landing |
| 6 | The harbour gate and the lower yard | gate 6 m wide; yard 40 × 30 m | the siege forge; the byre | S5 |
| 7 | The yard to the great door | 70 m | the well | S6 |

#### 6.7.2 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The eve | K 1 | 1 | 6.4 (the dolly is along the beached ships instead of the moor) | `CutscenePlayer` | 60 s |
| 2 | Prep | E 1 | 1 | On the beach of the camp cove: choose shield and spear; tie the crew's shields along the rail; push off | `PlayerController` | 3 interacts × 20 s |
| 3 | On the deck (`dlg_ch15_deck`) | D 1.5, E 1.5 | 3 | Walk the deck while the crew row out; talk to the captain of the ships (Sigtrygg, Eydis, or Radbod) and the companions; a song begins at the oars | `ShipDeck`, `DialogueRunner` | deck walk with 4 stops ≈ 1.5 min; ~200 words ≈ 1.5 min |
| 4 | The run-in (`wall_ch15_runin`) | W 2 | 2 | Shield-Roof on the swaying deck under 6 volleys and fire-pots from the sea wall and the Corpse-Gull; pull fire-arrows from the sail | `ShieldWallDirector` (deck mode) | 6 volleys in 1.7 min; × 1.2 ≈ 2 |
| 5 | The landing (`cs_ch15_landing`) | K 1.5 | 1.5 | Keels on shingle; the crew over the side into knee-deep water; the beach wall waiting | `CutscenePlayer` | 90 s |
| 6 | The beach wall (`wall_ch15_beach`) | W 6 | 6 | Your crew wall against Hrolf's 20 on the shingle; a second line of 10 behind; the Push Bar runs from the waterline to the boat-sheds | `ShieldWallDirector` | 2 wall phases × 2.5 min; × 1.2 = 6 |
| 7 | The village lanes (`enc_ch15_lanes`) | C 4 | 4 | Small fights between houses as Hrolf's men fall back; villagers in doorways; the smoke-houses | `CombatDirector` | 2 small skirmishes × 1.6 × 1.25 = 4 |
| 8 | The rally at the well-head (`dlg_ch15_rally`) | D 1 | 1 | Gather the crews; the captain's line; Gytha (if alive and `a4_village ≠ fired`) tells you which stair is barrelled | `DialogueRunner` | ~100 words + 10 s choice |
| 9 | The sea stair (`wall_ch15_stair`) | W 4 | 4 | Climb 90 steps as a wall under rolling barrels; the Push Bar is the climb | `ShieldWallDirector` (stair mode) | 3.3 min × 1.2 = 4 |
| 10 | The harbour gate falls (`cs_ch15_harbour_gate`) | K 1.5 | 1.5 | An axe-crew at the gate; the gate's bar splinters | `CutscenePlayer` | 90 s |
| 11 | The ships' moment (`cs_ch15_ships`) | K 1 | 1 | Looking back from the gate: the bay behind, the ships, and what they do (by snapshot; below) | `CutscenePlayer` | 60 s |
| 12 | The lower yard (`enc_ch15_lower_yard`) | C 3 | 3 | Hrolf's men fall back through the lower yard to the hall | `CombatDirector` | medium skirmish 2.4 × 1.25 = 3 |
| 13 | The great door | C 4 | 4 | 6.11 | `CombatDirector` | 3.2 × 1.25 = 4 |
| 14 | The hall fire | K 1 | 1 | 6.11.3, the short cut (no landing recap) | `CutscenePlayer` | 60 s |
| 15 | At the great door | D 0.5 | 0.5 | One companion line (6.11.2) | `BarkSystem` | ~30 words |
| 16 | Into the smoke | E 0.5 | 0.5 | Walk to the burning door with your companions; the hand-off to Ch 16 | `PlayerController` | ~30 m at walk 1.5 m/s = 20 s, then the companions' threshold bark (~10 s, played while walking); no wait |
| | **Total** | E 3, C 11, W 12, D 3, K 6 | **35** | | | |

**The Eydis duel on this route** (Kin ≤ −40, `evt_eydis_ships`): Eydis's two ships join the defence. Her
duel replaces the first of the two lane skirmishes (1.6 × 1.25 = 2 min, replaced by the duel 1.5 × 1.4 =
2.1 min). See 6.12.

#### 6.7.3 Encounters

| Encounter | Enemies | Arena | Normal tuning | Difficulty | Faction and choice effects |
|---|---|---|---|---|---|
| `wall_ch15_runin` | sea-wall archers (2 groups of 5), the Corpse-Gull's crew (fire-pots) | the deck | 6 volleys; fire on the sail spreads in 10 s if not pulled | Story: 4 volleys | **`evt_rock_archers`:** one archer group silenced. **`a4_village = fired`:** smoke drifts across the bay (−1 volley, but −10 Line from coughing crews). **`a4_village = warned`:** +1 archer group (the defenders were forewarned). **`evt_radbod_turns`:** the cogs put about (Morale −15). **`evt_eydis_ships`:** 2 Kin longships ram your flank (Line −10; they are then fought in the lanes) |
| `wall_ch15_beach` | front line 20 (12 `raider`, 6 `hirdman`, 2 `berserker`), second line 10 | shingle, 120 × 30 m; waves | Line 100 vs 110 | Story: vs 80; Berserker: vs 130 | **Kin ≥ 75:** six ships land at once (Line 130 vs 110). **Folk ≤ −40:** villagers throw stones from the roofs (Morale −10). **`evt_deserters`:** −1 of each type; **Army ≥ 75:** Arnbjorn's sons land on the flank (Push Bar +15) |
| `enc_ch15_lanes` | 2 groups: 3 `raider` + 1 `danish_bowman`; 2 `hirdman` + 1 `berserker` | houses and lanes 4 m wide | | | **`a4_village = warned`:** lanes empty of villagers (no civilian risk); **`fired`:** lanes burning (fire volumes; fewer enemies, +smoke); **`left`:** villagers in doorways; harming one costs Folk −2 (a 1 s warning highlight) |
| `wall_ch15_stair` | 12 defenders at the top; 6 barrels; 4 archers | 90 steps | climb meter 0→100 | | **`evt_harbour_rising`:** villagers open the gate at the top before you get there: the last 1/3 of the stair is a run (−1 min) and the gate cutscene changes (the villagers, not your axes, open it; +1 min of the lower-yard fight to balance) |
| `enc_ch15_lower_yard` | 4 `raider`, 2 `hirdman`, 1 `danish_bowman` on the byre roof | 40 × 30 m | | | `evt_forge_holds` (if Cenwulf is inside on this route): the forge's old men join; free the thralls in the byre (+Folk) |

#### 6.7.4 `cs_ch15_ships` (60 s) by snapshot

| Snapshot | What the ships do |
|---|---|
| Kin Sworn (`evt_kin_full`) | the extra three Kin ships row past the harbour, beach under the north cliff and their crews climb toward the hall's back wall with ropes: Asgeir waving with his whole arm |
| Sigtrygg leads | Sigtrygg, at the steering oar, raises the Grey Wolf to you, then turns to burn the Corpse-Gull at anchor ("Hrolf's ship. He won't need it.") |
| Eydis leads | Eydis's ship rams the Corpse-Gull; she leaps across with the boarding crew, laughing |
| Radbod's cogs (Frisian deal) | the cogs stand off at the harbour mouth, with their lanterns lit, and do nothing; Radbod, through cupped hands: "Contract says: to the beach!" |
| `evt_radbod_turns` | the cogs are gone; only the *Sea-Wolf* on the shingle; the player's crew is thinner. Asgeir (or a crewman): "Frisians." |
| `evt_eydis_ships` | Eydis's two ships, beached and burning; her crew dragging her into the water (the duel's aftermath) |

#### 6.7.5 Key lines

> **`dlg_ch15_deck`**
> `{IF Sigtrygg}` **SIGTRYGG (N):** Sixteen years ago I rowed into this bay with Hrolf on my left hand. *(He
> looks at the sea wall.)* Tonight he's on the wall and you're on my left. Which is how it should have been.
> `{IF Eydis}` **EYDIS (N):** My father always said never attack up a stair. *(beat)* Father's not here.
> `{IF Radbod}` **RADBOD (N, Frisian accent):** My ships go to the beach. From the beach you are walking.
> Walking is not in my contract. *(beat)* Also, please bleed on the Danes, not on my deck.
> **The oar-song** (crew, 15 s, Norse, subtitled): "Row for the rock, the rock rows not. / Row for the hall,
> the hall burns hot."

### 6.8 Route D: the Full Siege (`L_h884_siege`)

**Conditions:** Crown ≥ 40. **With:** Beornoth, 60 royal thegns, 40 fyrd (100 at Crown Sworn), the ram
"Old Mother", 6 ladders.

#### 6.8.1 Layout

| # | Area | Size | Landmarks | Checkpoint |
|---|---|---|---|---|
| 1 | The deployment field | 150 × 100 m on the neck's root | the King's tent; the ram under its hide roof; the ladder carts | D1 |
| 2 | The neck road | 350 m × 12 m, rising | the old milestone; the ditch | — |
| 3 | The outer gate | 8 m wide; tower 12 m | Osric's banner; the gate tower (Ceolberht) | D2 at the milestone |
| 4 | The south wall | 80 m of wall-walk, 2 m wide | six ladder points; two tower stubs | D3 |
| 5 | The gate passage | 10 × 4 m between outer and inner gates | murder holes; the windlass room above | D4 |
| 6 | The yard and the yard wall | 70 × 45 m | the well (the Push Bar's end); the great door | D5 |

#### 6.8.2 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The eve | K 1 | 1 | 6.4 | `CutscenePlayer` | 60 s |
| 2 | Prep | E 1 | 1 | The siege lines: check the ram (Beornoth's crew), the ladders, the archers' arrow-bundles; a bark at each | `PlayerController` | 3 stops × 20 s |
| 3 | The deployment table (`puzzle_ch15_deploy`) | E 1, I 1 | 2 | Beornoth's sand-table: place 4 groups (ram crew, two ladder teams, archers, the reserve) on 6 marked points; the board shows what each point faces (the scouting, SQ21 map, Wighelm's company if Crown ≤ −40 elsewhere: never on this route). A poor deployment costs Line Strength in the wall beats, never a failure | `InvestigationSystem` (placement) | 4 placements × 15 s = 1 min I; walking around the table and Beornoth's summary 1 min E |
| 4 | The herald and the wall (`cs_ch15_herald`, `dlg_ch15_wall`) | K 1, D 1 | 2 | Beornoth's herald calls Osric to yield; **Osric appears on the wall** in the torchlight (his only appearance before Ch 16 on any route); the exchange | `CutscenePlayer`, `DialogueRunner` | cutscene 60 s; ~120 words + 10 s choice |
| 5 | The ram (`wall_ch15_ram`) | W 6 | 6 | Push Old Mother up the 350 m neck road with the shield wall in front; fire-pots, stones, archers; Brace-and-smother | `ShieldWallDirector` + `SiegeKit` | 350 m at 1 m per Heave beat; ~2 Heave beats a second in the best case; 2.5 min of push + 2 fire phases; × 1.2 ≈ 6 |
| 6 | Old Mother knocks (`cs_ch15_ram`) | K 1 | 1 | Six blows; the outer gate gives | `CutscenePlayer` | 60 s |
| 7 | The ladders (`enc_ch15_ladders`) | C 4 | 4 | While the ram crew re-sets, take a ladder team up the south wall; push-off prompts; two wall sections of 4 | `CombatDirector`, `SiegeKit` | 2 sections × 1.6 min × 1.25 = 4 |
| 8 | Ceolberht's offer (`dlg_ch15_ceolberht`) | D 1 | 1 | From the wall-walk the player reaches the windlass room: Ceolberht, alone with two men, offers to raise the inner gate's bar for his life (hang, spare, pay) | `DialogueRunner` | ~90 words + 30 s key choice |
| 9 | The gate passage (`wall_ch15_passage`) | W 5 | 5 | Down into the passage: your wall vs Osric's spearmen between the gates, murder holes overhead (if Ceolberht was hanged, his men drop the stones; if spared, the holes are silent: −1 wall phase, +1 min of yard melee) | `ShieldWallDirector` | 2 phases × 2 min; × 1.2 ≈ 5 |
| 10 | The yard wall (`wall_ch15_yard`) | W 4 | 4 | Hrolf's hirdmen lock shields between the well and the great door (Line 100 vs 90) | `ShieldWallDirector` | 1 phase 3.3 min × 1.2 = 4 |
| 11 | The yard wall breaks (`cs_ch15_yard_break`) | K 1 | 1 | Pushed into the well's stone ring; the line goes | `CutscenePlayer` | 60 s |
| 12 | The melee | C 2 | 2 | The last of the yard, by the well | `CombatDirector` | small skirmish 1.6 × 1.25 = 2 |
| 13 | The great door | C 4 | 4 | 6.11 (the hall-door companion line plays as a bark during the fight, 0 extra time) | `CombatDirector` | 3.2 × 1.25 = 4 |
| 14 | The hall fire | K 1 | 1 | 6.11.3 short cut | `CutscenePlayer` | 60 s |
| | **Total** | E 2, C 10, W 15, D 2, K 5, I 1 | **35** | | | |

#### 6.8.3 Encounters

| Encounter | Enemies | Arena | Normal tuning | Difficulty | Faction and choice effects |
|---|---|---|---|---|---|
| `wall_ch15_ram` | wall archers (3 groups of 4), fire-pot men (2 points), stone droppers above the gate | the neck road | Old Mother 400 HP; 4 fire-pots; volleys every 12 s | Story: 2 archer groups; Berserker: 4 | **Crown ≥ 75:** +60 fyrd: a second wall beside yours (Line +20). **`evt_rock_archers`:** one archer group silenced. **`evt_banners`:** Saxon archers −20 morale (their volleys come every 16 s). **`evt_grey_sails`:** 3 Danes leave the wall. **Kin ≤ −40:** Eydis's ships beach at the harbour; her crew reaches the outer gate's flank after beat 6 (the Eydis duel replaces one ladder section) |
| `enc_ch15_ladders` | section 1: 4 `osric_spearman`; section 2: 3 `raider` + 1 `berserker` | wall-walk 2 m | push-off prompt 1.2 s | | `evt_deserters`: berserker → raider. `evt_leofrun_ale`: section 1's men are drunk (slow attacks) |
| `wall_ch15_passage` | 2 ranks of 6 `osric_spearman` + Ealdhun | 10 × 4 m | Line 100 vs 100; 3 murder-hole drops | | **`evt_heir_proclaimed`:** Osric's spearmen surrender at 50% morale (Ealdhun throws down his sword: a short look-at). `a4_ceolberht_fate = spared`: no murder holes |
| `wall_ch15_yard` | 14 Danish hirdmen (Hrolf's) | 70 × 45 m yard | Line 100 vs 90 | Story: vs 70; Berserker: vs 110 | `evt_kin_full`: Kin pour in on the flank (Push +15). `evt_war_band`: +4 Danish allies |
| yard melee | 4 `raider` + 1 `hirdman` | by the well | | | |

#### 6.8.4 `dlg_ch15_wall`: Osric on the wall (written in full)

> *(Torchlight on the gate tower. Osric in a fine blue cloak, a cup still in his hand. He looks down at the
> army as if it were weather.)*
> **BEORNOTH'S HERALD (E):** Osric of Haldwick! By the King's word —
> **OSRIC (E):** — I know the King's word. I've paid for several of them. *(He looks for the player and finds
> him.)* Nephew. Or is it Ulfr tonight? It's so hard to keep up.
> ▶ "Open the gate, uncle." / "Come down and say that." / `{Name ≤ −3}` (Norse) "I'll open it myself."
> **OSRIC:** *(to the army, loudly)* Look at what's come to rob a Christian hall on a saint's eve! A Dane, with
> a Dane's name and a Dane's manners, and a pack of Wessex thegns paid to hold his coat. *(He raises the cup.)*
> Haldwick has been taken by a back door once. It will not be taken through the front.
> `{IF a4_named_heir}` **BEORNOTH:** *(not a herald's voice at all)* It's got the King's charter, Osric. The
> real one. The seal isn't even nicked.
> *(For the first time Osric's face changes. He leaves the wall.)*
> `{ELSE}` *(Osric drinks, and goes in.)*

(Osric's "taken by a back door" boast is answered by the Jarl ending's final line, 8.5.)

### 6.9 Route E: the Parley (`L_h884_parley`)

**Conditions:** Army ≥ 40. **With:** Arnbjorn (on two sticks), a green branch, and the player's chosen
companions; the army waits on the moor out of bowshot.

#### 6.9.1 Layout

| # | Area | Size | Landmarks | Checkpoint |
|---|---|---|---|---|
| 1 | The army's line on the moor | 150 m wide | Arnbjorn's carrying chair (he refuses it) | R1 |
| 2 | The neck road | 350 m | the milestone (bowshot mark: "From here they can kill us. Keep walking.") | — |
| 3 | Before the main gate | 40 × 25 m | the gate; Hrolf on the tower; Danes on both sides of the wall; Saxons above | R2 (the duel) |
| 4 | The gate passage and the south yard | 10 × 5 m + 40 × 30 m | the Danes' tents; the Midsummer fire; the hearth-guard | R3 |
| 5 | The yard to the great door | 70 m | | R4 |

#### 6.9.2 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The eve | K 1 | 1 | 6.4 | `CutscenePlayer` | 60 s |
| 2 | Prep and the cards (`puzzle_ch15_cards`) | E 1, I 1.5 | 2.5 | In Arnbjorn's tent: choose 4 cards (5 with Honeyed Words) from those earned (2.4); Arnbjorn comments on each pick ("Ashby Ridge? Good. The young ones hate a coward more than they love silver.") | `ParleyDuel` card picker | 1 min E walking in the tent and to the line; ~9 cards × 10 s reading = 1.5 min I |
| 3 | The captains (`dlg_ch15_captains`) | D 1 | 1 | Beornoth, Sigtrygg/Eydis, Asgeir: who waits where, what signal means "come" | `DialogueRunner` | ~120 words |
| 4 | The walk up the neck (`dlg_ch15_walk`) | E 2, D 1 | 3 | Walk the 350 m road beside Arnbjorn at his pace under the green branch; he talks; bowmen on the wall track you (the milestone moment) | `PlayerController` (escort pace 1.5 m/s), `DialogueRunner` | 350 m ÷ 1.5 m/s = 233 s ≈ 4 min, shortened by a 120 m cut (the cutscene of beat 5 starts at 230 m) → 3 min; ~140 words of talk = 1 min |
| 5 | At the gate (`cs_ch15_gate_parley`) | K 1 | 1 | The gate tower: Hrolf, his hearth-men, Bjarki (if alive), Svein Red-Shield (if Army ≤ −40, as Hrolf's speaker) or a Danish skald | `CutscenePlayer` | 60 s |
| 6 | The speech duel (`ParleyDuel`) | D 8, I 1.5 | 9.5 | 4 rounds: Hrolf's claim (~50 words), the player's answer with a card (~40 words), the crowd's reaction (barks), the counter; 6.9.4 | `ParleyDuel`, `DialogueRunner`, `CrowdDirector` | 4 rounds × (90 words ≈ 40 s + 20 s barks + 30 s card choice + 30 s counter and transitions) = 4 × 2.1 min ≈ 8.5 min; plus the opening and the verdict (~1 min); split as 8 D (speech, barks, verdict) and 1.5 I (card choices) |
| 7 | Hrolf kills his own man (`cs_ch15_svein`) | K 1.5 | 1.5 | As the vote turns against him, Svein Red-Shield (or the Danish skald) shouts for the men to stay; one of the walking men knocks him down; Hrolf comes down from the tower and kills **Svein** with one blow for "losing them" (if Svein is Hrolf's speaker; otherwise he kills the skald) | `CutscenePlayer` | 90 s |
| 8 | The exodus (`cs_ch15_exodus`) | K 1.5 | 1.5 | The gate opens; the Danes walk out with shields reversed, past the player and Arnbjorn, down the road (number by result) | `CutscenePlayer`, `CrowdDirector` | 90 s |
| 9 | Slip in (`enc_ch15_slip_in`) | S 2 | 2 | In the confusion, slip through the gate among the walking men with a Norse bluff (if `Name ≤ 0` or the player speaks Norse: a dialogue "challenge" at the gate guard; otherwise a short crowd-stealth path) and reach the yard ahead of your army | `StealthDirector` (crowd blending), `DialogueRunner` | 40 m in crowd at walk + one 20 s challenge ≈ 1.7 min; × 1.2 = 2 |
| 10 | The hearth-guard in the yard (`enc_ch15_hearthguard`) | C 4 | 4 | Hrolf's sworn men (the ones who will not walk) hold the south yard while the army comes up | `CombatDirector` | large skirmish 3.2 × 1.25 = 4 |
| 11 | Bjarki (or Arnbjorn) (`dlg_ch15_bjarki`) | D 1 | 1 | If `bjarki_spared`: Bjarki, who walked out, comes back through the gate and stands with you for this fight ("I owe you a cloak"); otherwise Arnbjorn arrives and speaks to the last of Hrolf's men | `DialogueRunner` | ~100 words + 10 s |
| 12 | The great door | C 4 | 4 | 6.11 | `CombatDirector` | 3.2 × 1.25 = 4 |
| 13 | At the great door | D 1 | 1 | The hall-door line, plus Hrolf's voice from inside the hall (6.11.2) | `DialogueRunner` | ~90 words |
| 14 | The hall fire | K 1 | 1 | 6.11.3 short cut | `CutscenePlayer` | 60 s |
| 15 | Into the smoke | E 1 | 1 | Walk through the empty Danish tents in the yard to the burning door; the camera passes Svein's body | `PlayerController` | ~60 m at walk with 2 look-ats |
| | **Total** | E 4, C 8, S 2, D 12, K 6, I 3 | **35** | | | |

**Poor result** (`a4_parley_result = poor`): beat 9 becomes a fight at the gate (`enc_ch15_gate_parley_poor`,
2.5 min: 5 `raider` and a `berserker`, × 1.25 is over the slip-in's 2 min by 0.5 min), and +2 enemies in the
yard; total 35.5.

#### 6.9.3 Encounters

| Encounter | Enemies | Normal tuning | Faction and choice effects |
|---|---|---|---|
| `enc_ch15_slip_in` | 1 gate guard (challenge), 6 Danes watching the crowd | blend in the crowd: crouching or running breaks the blend | `Name ≤ 0` or Odin's Chosen: the challenge has a Norse answer ("I'm one of Bolli's men, from the Tees." `{a4_tees_guides}` "Bolli's dead." "So am I, nearly.") |
| `enc_ch15_hearthguard` | `great`: 6 hearth-men (`hirdman`, shield hooks); `good`: + a wave of 3 `raider`; `poor`: + 2 | | `evt_kin_full`: +4 Kin; `evt_war_band`: Arnbjorn's sons hold the gate (the poor-result reinforcements never arrive) |

#### 6.9.4 The speech duel: Hrolf's four claims and the player's answers

Each round: **Hrolf's claim** (written in full), **counter** (if the player's card misses), and the **ideal
answer** for its best group. Answers to every card are written in the dialogue scripts at ~40 words each;
the four examples below set the tone.

| Round | Hrolf's claim | Counter (lowers one group −10 to −20) | Example answer (card → group) |
|---|---|---|---|
| 1, silver | "Who has paid you this year? I have. Who fed you through the winter when the Kings made peace and the jarls sent you home with nothing? I have. This boy brings you a speech. I bring you silver." | "And when the Saxon's silver runs out, I'll take the Saxon's." (lowers the hired men) | *Osric's silver* → hired men: "Look where it comes from. Osric bought my father's head with it. He'll buy yours the day the King's men come up that road. Ask Bolli of the Tees how well he was paid." |
| 2, law | "Law? Jorvik's law is three old men with sticks. Out here law is a man with an axe and the will to use it." | "Your Peace of Whitestone isn't worth the ink. Ask Guthfrith." (lowers the old hands) | *The Peace of Whitestone* → old hands: "Then you're outlaws. No jarl will take you in. No ship of the Kin will row you home. When this hall falls, and it will, where do you go? Up the coast, to be hunted?" |
| 3, courage | "I've stood in the wall since before he was born. Which of you has seen me step back?" | "He's a Saxon's whelp with a Danish name. He'll run at the first blood. He did once." (lowers the young blades) | *Ashby Ridge* → Bone-Breaker's kin: "I have. Ashby Ridge. He stepped out of his own wall and let it die. Your brothers were in that wall, Thorkel. Ask him where he was." |
| 4, blood | "I am Hrolf Bone-Breaker. I have no son and no brother. You are my kin, all of you. Will you leave your kin?" | "Go, then. And when you sit by a Saxon fire, remember who you left." (lowers the Bone-Breaker's kin) | *Bjarki on the cloak* → Bone-Breaker's kin: "I had his sister's son on the cloak at Jorvik, and I let him up. Ask Bjarki which of us treats kin like kin." |

**Verdict line by result** (Arnbjorn speaks into the silence):

> `great`: **ARNBJORN (N):** *(leaning on his sticks)* Well, lads. You heard him. I'm cold and I want my bed.
> Anyone who'd rather live through the summer, walk with me. *(He turns his back on the gate.)*
> `good`: **ARNBJORN:** Most of you have sense. The rest of you, I'll pray for. I won't mean it.
> `poor`: **ARNBJORN:** *(quietly, to the player)* We've lost them, boy. Get behind me. I'm old. They might
> miss me.

#### 6.9.5 `dlg_ch15_bjarki` (if `bjarki_spared`)

> **BJARKI (N):** *(walking back through the gate against the stream of men)* I walked out. Then I walked back.
> **PLAYER:** Why?
> **BJARKI:** You let me up off the cloak. *(He sets his shield beside the player's.)* I'll stand with you till
> the door. Not through it. Don't ask me through it. He's my mother's brother.

### 6.10 Route F: Frontal (`L_h884_frontal`)

**Conditions:** always. **This is the hard and grieving route:** chosen by players with few allies or by
choice. If, at the map-table snapshot, no faction is Sworn (≥ 75) and at least three are below Trusted (< 10)
(bible 7.2 rule 1, C10), the Red Ground ending is locked in at the council
(the map table warns: "Everyone you have is the men in this camp. It may not be enough.").

#### 6.10.1 Layout

Same neck road, outer gate and yard as the siege (6.8.1), with these changes: no deployment field; a
**breach** in the south wall beside the gate (a timber section weakened by the mast ram, 5 m wide) instead of
the outer gate; no ladders; a **burning gap** after the breach.

#### 6.10.2 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The eve | K 1 | 1 | 6.4 (a small army; with < 40 men, no cheer) | `CutscenePlayer` | 60 s |
| 2 | Prep | E 1 | 1 | The crew lashes a ship's mast into a ram; the player takes a shield from a rack of too-few shields | `PlayerController` | 3 interacts × 20 s |
| 3 | The speech (`dlg_ch15_frontal`) | D 1 | 1 | "There's no clever way in." (below) | `DialogueRunner` | ~110 words + 10 s |
| 4 | The mast ram (`wall_ch15_mastram`) | W 6 | 6 | The ram has no roof: each volley kills 1–2 carriers (Line −3); 250 HP; carry it 350 m | `ShieldWallDirector` + `SiegeKit` | as siege beat 5 |
| 5 | The breach (`cs_ch15_breach`) | K 1.5 | 1.5 | The wall gives; a fire behind it; **Thrand's charge** (Thrand the Raven-Feeder, if recruited in SQ17 and alive after Whitestone: `a3_thrand_dead` false) and **Kolbeinn's death** (if Kolbeinn is with you: Kin ≥ 10). Canon change A4-17: both can die here; if both are present the shots are intercut inside the same 90 s | `CutscenePlayer` | 90 s |
| 6 | The breach fight (`enc_ch15_breach`) | C 5 | 5 | Through the burning gap into the south yard: 3 waves | `CombatDirector` | 2 medium skirmishes (2.4 × 1.25 = 3) + 1 small (1.6 × 1.25 = 2) = 5 |
| 7 | The yard wall (`wall_ch15_yard_frontal`) | W 6 | 6 | Line 100 vs 120: the hardest wall in the game | `ShieldWallDirector` | 2 phases × 2.5 min × 1.2 = 6 |
| 8 | The wall breaks; a friend falls (`cs_ch15_wall_frontal`) | K 1.5 | 1.5 | The line breaks into the well; one of the old men (with ≥ 1 token: Beorhtel > Wulfstan > Ebba > Ecca > Ealhstan; Cenwulf never) or, with none, a named crewman (Halli of the *Sea-Wolf*) dies in the push | `CutscenePlayer` | 90 s |
| 9 | The melee | C 5 | 5 | The yard, by the well and the forge: 2 waves | `CombatDirector` | 2 medium skirmishes × 2.4 × 1.25 = 6, cut to 5 by Hrolf's men falling back at 70% of the second wave |
| 10 | The great door | C 4 | 4 | 6.11 | `CombatDirector` | 3.2 × 1.25 = 4 |
| 11 | The hall fire | K 1 | 1 | 6.11.3 short cut | `CutscenePlayer` | 60 s |
| 12 | The dying companion (`dlg_ch15_dying`) | D 1 | 1 | Kneel beside whoever fell in beat 8 (if it was not already a cutscene death) or Kolbeinn (if he died in beat 5): last words | `DialogueRunner` | ~80 words + 10 s |
| 13 | Into the smoke | E 1 | 1 | Walk to the burning door with the few left | `PlayerController` | ~60 m at walk |
| | **Total** | E 2, C 14, W 12, D 2, K 5 | **35** | | | |

**Red Ground on this route** (snapshot: none ≥ 75 and at least three < 10): the same beats, the same length; the army is only the player's own
retinue (30–60 men by `a3_whitestone_margin`, A4-30), the fen recruits and any old men, the yard wall is Line 70 vs 120 (the Push Bar is scripted to
reach the well only after 2 phases, so it cannot be lost by numbers alone; the hard part is staying alive),
and beat 13 shows the camera staying a second longer on the dead. Ch 16 then runs in full; the Red Ground
plays at dawn (8.7).

#### 6.10.3 Encounters

| Encounter | Enemies | Normal tuning | Faction and choice effects |
|---|---|---|---|
| `wall_ch15_mastram` | 3 archer groups, fire-pots, stone droppers | mast ram 250 HP; carrier loss Line −3 per volley | `evt_rock_archers`: one group silenced. `evt_deserters`: 2 Danes climb down the wall during the push (a look-at). `evt_thegns_feint`: no change here (the thegns drum on the moor; Saxon morale −10). **Kin ≤ −40:** Eydis's crew at the breach (her duel replaces wave 1 of the breach fight) |
| `enc_ch15_breach` | W1: 3 `raider` + 1 `danish_bowman`; W2: 3 `osric_spearman` + Ealdhun; W3: 2 `berserker` | the burning gap is a choke 5 m wide; fire volumes | `evt_heir_proclaimed`: Ealdhun surrenders at 50% (W2 ends early). `evt_leofrun_ale`: W2 is drunk |
| `wall_ch15_yard_frontal` | 18 Danish hirdmen | Line 100 vs 120 | `evt_kin_full` (Kin Sworn on a frontal route): Kin pour in (Line +20); `evt_war_band`: +4 Danish allies |
| yard melee | W1: 3 `raider` + 1 `hirdman`; W2: 2 `hirdman` + 1 `berserker` + 1 `godi` (buffs) | | `evt_forge_holds`: the old men at the forge |

#### 6.10.4 Key lines

> **`dlg_ch15_frontal`** (the player's speech; ~110 words; voiced in the Name band's language mix)
> **PLAYER:** There's no clever way in. No back door, no cave, no King, no fleet. *(beat)* I asked. They said
> no. That's on me, not you. *(He looks along the line.)* So we go in the stupid way. Up the road, at the gate,
> with a mast for a ram and no roof over it. And I go in first. *(beat)* If you want to go home, go now. Nobody
> here will call you anything but sensible.
> *(Nobody goes.)*
> `{IF Kolbeinn present}` **KOLBEINN (N):** Ha! The stupid way. *(He punches Asgeir's shoulder.)* I've been
> waiting my whole life for the stupid way.

> **Kolbeinn's death** (`cs_ch15_breach`, if Kolbeinn is with you): Kolbeinn is first
> through the burning breach, a wall of three Danes in front of him. He goes into them roaring. When the
> player gets through, he is sitting against the wall with the axe across his knees and the three of them
> on the ground. **KOLBEINN (N):** *(grinning, grey)* The stupid way. *(beat)* Tell Asgeir it worked.
> `a4_kolbeinn_dead`.
>
> **Thrand's charge** (if Thrand the Raven-Feeder was recruited in SQ17): Thrand goes through the breach first,
> bare-chested, chanting, the bear-claw necklace rattling. **THRAND (N):** *(over his shoulder, almost
> happy)* The ravens have been hungry since the fens. I promised them a feast. *(He uses his Berserk Charge;
> story bible: he "may die in his Berserk Charge".)* He dies in the gap; his body holds the burning beam off
> the path for long enough. `a4_thrand_dead`.

> **`dlg_ch15_dying`** (Beorhtel, example):
> **BEORHTEL (E):** Is it open? The door. Is it — *(He can't see it.)*
> **PLAYER:** It's open.
> **BEORHTEL:** *(satisfied)* Good. Eadwulf'd want it open. He always hated that door shut. *(He dies.)*
> (The door is not open: it is burning. The player may answer "It's burning, old man." instead; the line
> then is "Then it's open enough.")

### 6.11 Shared ending of every route: the great door

#### 6.11.1 `enc_ch15_great_door` (C 4 on every route)

The hall's great door is in the middle of the south face (act1 layout), oak, iron-studded, 3 m wide.
Hrolf's hearth-men hold the steps in front of it while others inside bar it. The player's allies form up
behind him; the fight is the act's last open-air combat and is tuned as a **large skirmish** (3.2 min first
try × 1.25 = 4).

| Wave | Enemies | Notes |
|---|---|---|
| 1 | 4 `hirdman` (Hrolf's hearth-men: shield hooks, they fight as a pair-wall of 2 + 2) | the steps give them +0.5 m height: attacks from below are slower |
| 2 | 2 `hirdman` + 1 `berserker` + **the door-ward**: Thorkel Long-Arm (alive unless `a3_champion = thorkel` **and** `a3_champion_killed`, Act III) or a second `berserker` | Thorkel: long-hafted Dane-axe, 2.5 m reach, 2× health, sweeps; recognises the player from Ch 13 ("The Kin's pup. Again."). He is **never killed here**: at 0 health he drops to one knee, throws the axe down the steps and yields ("Not for Hrolf. Not twice."), and is left alive on the steps. This keeps him for the Kinslayer Epilogue (8.6, the hired captain) and matches story bible 1.8 |
| Door | the door itself: the player's allies bring a bench (or Old Mother's head on the siege route) as a ram; the player must hold the steps for 30 s while they swing | `HoldPointObjective` 30 s |

| Scaling and effects | |
|---|---|
| Story | wave 1: 3; wave 2: 1 + the door-ward |
| Berserker | wave 1: 5; wave 2 adds a `danish_bowman` on the hall roof |
| Allies | 2 named companions fight; `evt_kin_full` +4 Kin; `evt_war_band` +4 Danes; `evt_forge_holds` Cenwulf and Wulfgar; at most 2 enemies removed by events (2.2) |
| Enemies | Kin ≤ −75: a Kin war-band holds the door with Hrolf's men (+1 wave of 3); Crown ≤ −75: no change here (Wighelm's company comes at dawn, Epilogue) |
| Parley | `great`: only the 6 hearth-men of the yard fight are left; the door wave 1 is 3 |
| Surrender | Hrolf's hearth-men never surrender (they are his sworn kin) |

#### 6.11.2 The hall-door line (`dlg_ch15_hall_door`, D 0.5–1)

One line by the first present of: Eydis, Cenwulf, Sigtrygg, Beornoth, Wynstan, Asgeir. The player answers
with one line in his Name band.

> **EYDIS (N):** Last time you came out of that door you were crying.
> **PLAYER:** `{Name ≥ 0}` I was eight. `{Name < 0}` I was eight. I've stopped.
>
> **CENWULF (E):** Same door, lad. *(He touches the iron studs.)* I put these on. With your father. Thirty
> years ago.
> **PLAYER:** Then you know where it's weak.
> **CENWULF:** Lad, I made sure it hasn't got a weak place. *(beat)* Use the bench.
>
> **SIGTRYGG (N):** I came through this door the other way. *(He doesn't say more.)*
>
> **BEORNOTH (E):** Big door. *(beat)* I like a big door. Means there's a big table behind it.

On the parley route, Hrolf's voice from inside (D 1 in total): **HROLF (N):** *(through the oak)* You talked
my men out of my hall, boy. Clever. Saxon-clever. *(beat)* Come in and talk to me.

#### 6.11.3 `cs_ch15_hall_fire` (90 s long cut; 60 s short cut)

| Shot | Length (long/short) | Camera and action |
|---|---|---|
| 1 | 10 / 8 s | The bench swings; the door bursts inward; the bar splits |
| 2 | 15 / 10 s | Inside, from the dais: the hall dark except for the hearth; Hrolf alone at the high table with Bone-Breaker across it, drinking; his remaining hearth-men behind him |
| 3 | 10 / 6 s | Hrolf stands. He takes a torch from the hearth and walks, unhurried, to the nearest pillar |
| 4 | 15 / 10 s | He sets the torch to the hangings; then to the thatch above the side benches; the fire runs along the old dry roof; the hearth-men open the shutters to feed it |
| 5 | 10 / 8 s | Reverse on the player in the doorway; the heat pushes his companions back; Hrolf's men go out by the kitchen passage door, which they bar behind them: Hrolf is alone in the hall with the player's party |
| 6 | 15 / 10 s | **HROLF (N):** "Your father died in this hall. I've kept it warm for you." *(The roof catches fully.)* |
| 7 | 15 / 8 s | (long cut only, on routes with no hall-door bark) the companions' faces lit orange; Eydis steps up beside the player; Wynstan crosses himself; Cenwulf says "Eadwulf." under his breath. Short cut: one face only |

Ch 16 starts in the burning hall with no loading screen (the scene stays loaded; the hall's fire state
changes from `HallFire.Stage0` to `Stage1`).

### 6.12 The Eydis duel (Kin ≤ −40; `a4_eydis_duel`)

| Item | Value |
|---|---|
| Where | sea: the village lanes (replaces skirmish 1); siege: the outer gate flank (replaces ladder section 1); frontal: the breach (replaces wave 1); postern and sea-cave: **no duel** (she patrols the harbour wall; a strong cone to avoid; if she sees you, she shouts once, then hesitates: "Go. Before I change my mind." and lets you pass, `a4_eydis_let_pass`) ; parley: she is not at Haldwick (she will not stand in Hrolf's gate while a lawman speaks: "My father's people don't hide behind speeches.") |
| Kit | combat doc 2.6 Eydis kit as an enemy: two-handed spear, the Shield-Breaker (breaks the player's shield for 8 s; telegraphed by her stance) and the war-cry (her crew's Morale +). Health 2.5× a hirdman |
| Length | 1.5 min first try × 1.4 = 2.1 min (replaces about 2 min of combat; section 10) |
| Rules | her crew stays out of the duel (a ring of shields); at 15% health her crew drags her into the water / off the wall; she cannot be killed (A4-7) |
| Lines | at the start: **EYDIS (N):** "You chose the Saxons. *(She levels the spear.)* I choose my father's people. Come on, Ulfr. Let's see what Haldwick taught you." At the end, dragged away: **EYDIS:** "This isn't finished! Do you hear me? This is not finished!" |
| Bond | `bond.eydis` cannot be raised after this; if the player wins without using the Shield-Breaker counter even once (hard), Eydis's Kinslayer card changes (8.6: "she remembered that you never struck her shield") |

### 6.13 Shared dialogue: Ceolberht (`dlg_ch15_ceolberht`, postern beat 13 and siege beat 8)

~90 words plus a key choice. Ceolberht, once the King's gate-captain at Cyneburh (Act II), sold that gate;
now he keeps Osric's.

> **CEOLBERHT (E):** *(on his knees in the gate passage or the windlass room, a purse already in his hand)* My
> lord! My lord. I know the solar stair. I know which of Osric's men will stand and which will run. I know
> where he keeps the silver. *(beat)* I only keep gates. I never chose who comes through them.
> `{IF a2_heard_gate_boots}` **PLAYER:** Nice boots.
> *(Ceolberht looks down at his red leather boots, and up again, and understands.)*
> `{IF Beornoth present}` **BEORNOTH:** He kept the King's gate at Cyneburh, too. Sold the King's riders to a
> beacon.
> ▶ **"Hang him from his own gate."** → `a4_ceolberht_fate = hanged`; `Army +2`; siege: his men drop the
>   murder-hole stones in revenge (2.3)
> ▶ **"Spare him. Get out of my sight."** → `spared`; `Folk +2`; siege: no murder holes; the Epilogue shows him
>   keeping a ferry on the Tyne (Lord) or begging at Jorvik's gate (Jarl)
> ▶ **"Here. Fifty pieces. Take the south road and never keep a gate again."** → `paid`; −50 silver (1.6); in
>   return he tells you of the **solar wall-walk door** (as Cola's map does, 2.5) if Cola's map was not found

### 6.14 Choices in Chapter 15

| Choice | Where | Options | Immediate | Long-term |
|---|---|---|---|---|
| Team | postern, sea-cave prep | two companions / one companion | who is with you | hall-door line; who stands beside you in Ch 16 |
| Wool or mail | postern, sea-cave prep | wool / mail | stealth +25% / armour | none |
| Cynewald | postern | kill / let go / bind | 1.6 values | `bound`: he testifies in Osric's fate (King option) and appears in the Lord Epilogue |
| Ceolberht | postern, siege | hang / spare / pay | 6.13 | Epilogue cameo |
| Parley cards | parley prep | 4 (5) of 9 | duel result | `a4_parley_result`: Epilogue Army card ("the men who walked out of Haldwick") |
| Bluff | parley slip-in | Norse answer / crowd stealth | — | — |
| Surrenders | every fight | spare / kill (combat doc 1.8) | `Folk +1` / `Army +1` each; Folk cap +5, Army cap +10 | Folk thresholds for Hall and Kinslayer |
| Thralls in the byre | every route (20 s interact) | free / leave | `Folk +2` per 5, max +10 | Epilogue Folk card |
| Eydis's let-pass | postern, sea-cave (if seen) | go / attack her | none / she fights (the duel plays, +2.1 min) | `a4_eydis_let_pass`: one line in the Kinslayer and Wolf Alone Epilogues |

### 6.15 Cutscene list (Chapter 15)

| Id | Route | Length | Type |
|---|---|---|---|
| `cs_ch15_eve` | all | 60 s | Timeline (6.4) |
| `cs_ch15_postern` | postern | 90 s | Timeline (6.5.4) |
| `cs_ch15_horn` | postern (loud) | 30 s | Timeline |
| `cs_ch15_gate_open` | postern, sea-cave | 60 s | Timeline: the bar falls; the gate swings in; the army's torches running up the neck; the old men standing aside to let them through |
| `cs_ch15_cove` | sea-cave | 30 s | Timeline |
| `cs_ch15_cellar` | sea-cave | 60 s | Timeline: the floor-stone lifts; flour; the oven glow; Tidburh's paddle |
| `cs_ch15_landing` | sea | 90 s | Timeline: keels on shingle, men over the side, the beach wall's shields locking |
| `cs_ch15_harbour_gate` | sea | 90 s | Timeline |
| `cs_ch15_ships` | sea | 60 s | Timeline (6.7.4) |
| `cs_ch15_herald` | siege | 60 s | Timeline into dialogue camera (6.8.4) |
| `cs_ch15_ram` | siege | 60 s | Timeline: six blows, the hide roof smoking, the gate's left leaf falling inward |
| `cs_ch15_yard_break` | siege | 60 s | Timeline |
| `cs_ch15_gate_parley` | parley | 60 s | Timeline |
| `cs_ch15_svein` | parley | 90 s | Timeline |
| `cs_ch15_exodus` | parley | 90 s | Timeline: the Danes reversing their shields; Arnbjorn nodding to each old hand by name; the number walking out by result |
| `cs_ch15_breach` | frontal | 90 s | Timeline |
| `cs_ch15_wall_frontal` | frontal | 90 s | Timeline |
| `cs_ch15_hall_fire` | all | 90 / 60 s | Timeline (6.11.3) |

### 6.16 Dialogue scene list (Chapter 15)

| Id | Participants | Lines | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch15_team` | companions | 6 | 1 | choose the team |
| `dlg_ch15_postern_reunion` | Cenwulf / Wulfgar, old men, Cynewald | 12–16 | 1 | 6.5.5 |
| `dlg_ch15_coble` | Saewine / Wulfstan | 10 | 0 | 6.6.4 |
| `dlg_ch15_tidburh` | Tidburh | 8 | 0 | 6.6.4 |
| `dlg_ch15_deck` | Sigtrygg / Eydis / Radbod, companions | 10 | 0 | 6.7.5 |
| `dlg_ch15_rally` | captain, Gytha | 6 | 1 | |
| `dlg_ch15_wall` | Osric, herald, Beornoth | 8 | 1 | 6.8.4 |
| `dlg_ch15_ceolberht` | Ceolberht, Beornoth | 6 | 1 (key) | 6.13 |
| `dlg_ch15_captains`, `dlg_ch15_walk` | Arnbjorn, captains | 14 | 0 | |
| `ParleyDuel` rounds | Hrolf / Svein / skald, the player, crowd barks | 4 × 6 + verdict | 4 (key) | 6.9.4 |
| `dlg_ch15_bjarki` | Bjarki / Arnbjorn | 6 | 0 | 6.9.5 |
| `dlg_ch15_frontal` | the player, Kolbeinn | 4 | 0 | 6.10.4 |
| `dlg_ch15_dying` | the fallen | 4 | 1 | 6.10.4 |
| `dlg_ch15_hall_door` | first companion present | 2–4 | 0 | 6.11.2 |

### 6.17 Companion moments

- **Wynstan** carries no weapon on stealth routes; in a fight he binds wounds (a revive within 10 m) and
  says the names of the dead under his breath (barks).
- **Beornoth** on the postern route is too loud and knows it ("I'm breathing quietly. This *is* quietly.").
- **Sigtrygg** at the harbour gate (sea) pauses at the spot where, in 867, he came ashore: "Here. I stood
  here." No more.
- **Eydis** on any route where she is an ally: at the well, "This is where you hit me with a bucket.
  `{pro_eydis_friend}` I was nine. I let you."
- **Cenwulf** inside (any route): at the chapel he stops at Eadwulf's grave for 5 s, whatever is happening.
- **The old men** each have one bark when they see a place they knew (Beorhtel at the sea wall; the twins
  at the byre; Wulfstan at the sea stair; Ealhstan at the chapel: "I copied the charter there. God forgive
  me.").

### 6.18 Failure states and retries

| Situation | Result |
|---|---|
| Death in any fight or wall | retry from the last checkpoint (each route has 6–7) |
| Detection on the postern | "go loud" (not a failure) |
| Detection in the sea-cave store | the store fight starts early (the stealth time becomes combat; no failure) |
| Detection on the east yard (sea-cave) | an alarm: the gate hold starts with one extra wave (no failure) |
| Ram destroyed (siege, frontal) | retry from the start of the ram beat (Old Mother cannot be destroyed on Story) |
| The gate closes in the gate hold | retry the hold from its start |
| Parley | cannot fail (A4-25) |
| A companion "falls" in a fight | downed, revived later (only scripted deaths kill in Ch 15) |

### 6.19 Accessibility

- **Stealth assist** (Options): sight cones drawn on the ground; the hound's scent cone drawn as a yellow
  ripple; detection meters doubled.
- **Shield-wall assist**: the Heave beat is shown as a ring that shrinks, not only a sound; "hold Lock" can
  be a toggle; the ram's fire-pots have a big icon and a sound with a direction.
- **Parley**: the four sway meters are shown as numbers and labelled bars; the cards show their best group
  in text.
- **Story difficulty** on every route as in 2.0; the frontal route's yard wall on Story is Line 100 vs 90.
- **Subtitles**: every Norse line is subtitled with a language tag; the oar-song too.
- **Photosensitivity**: the hall fire's flicker is capped (no more than 3 bright flashes a second); "reduce
  flashing" replaces flicker with a steady glow.

### 6.20 Reactivity (Chapter 15)

1. **The order of battle** decides who is on the field and who is on the walls (2.1) and the troop display
   names each cause.
2. **Support events** (2.2) bring every unchosen ally into the chosen route as a visible moment.
3. **Oath-Tokens:** 4 = one retainer falls; 5 = none fall and all six are seen in `cs_ch15_postern`.
4. **`a2_cynewald_hanged`**: Cynewald is either at the postern or not.
5. **`a2_heard_gate_boots`** gives the player the "Nice boots" line against Ceolberht.
6. **`sq_thrall_helped`** makes Saewine the sea-cave guide; **`sq_cliffs_betrayed`** gives Wulfstan his
   confession in the coble.
7. **Prologue cake** (`pro_saw_bishop`): Tidburh recognises the boy who stole from the bishop's platter;
   `pro_confessed_cake` and `pro_lied_cake` each give her a different line (6.6.4). Without the Prologue visit
   she recognises only the scar ("Eadwulf's boy. Cenwulf's lesson.").
8. **`a4_village`** changes the sea route's beach and lanes (smoke, empty lanes or people in doorways).
9. **`bjarki_spared`** brings Bjarki back through the gate on the parley route; **`bjarki_dead`** makes the
   Bone-Breaker's kin start the parley at 0 instead of 10.
10. **`a4_named_heir`** makes Osric leave the wall (siege), and Osric's spearmen surrender at 50% morale on
    every route.
11. **`sq_raven_recruited`** and Kolbeinn's presence decide who dies at the frontal breach.
12. **`a4_tees_guides = hanged`** makes Osric's tower guard refuse to surrender; the parley bluff can use
    Bolli's name.

---

## 7. Chapter 16: Blood Price

### 7.1 Header

| Item | Value |
|---|---|
| Chapter | 16: **Blood Price** |
| Year and season | 24 June 884 (Midsummer Day), about 02:30 to sunrise at 04:40 |
| Location ids | `haldwick_hall` (burning), `haldwick_solar`, `haldwick_walls` (dawn, the south wall-walk above the main gate) |
| Unity scene | `L_haldwick_884` (still loaded from Ch 15) + additive `L_h884_finale` (the hall fire stages, the solar, the dawn set) |
| Critical-path target | **28 min** (E 2, C 10, D 7, K 7, I 2) on every path except `a4_fell_in_duel` (exempt; 7.11) |
| Optional target | none (no side content; the memory echoes in beat 1 are inside its E minutes) |
| Intensity | 5 → 2 (the boss, then the quiet of the solar, then dawn) |
| Playable character | `ulfr`; the dawn question is the game's last choice |

### 7.2 Goals, story purpose and what the player learns

| | |
|---|---|
| **Player goals** | "Reach Hrolf." → "Kill Hrolf Bone-Breaker." → "Find Osric." → "Decide Osric's fate." → "Go up to the walls." |
| **Story purpose** | Close the three debts of the story in order: the blood debt (Hrolf, who swung the axe), the betrayal (Osric, who paid for it), and the name (the question the whole game has asked). The hall burns again, the same hall, so the player ends where the boy began, with the power the boy did not have. |
| **What the player learns** | The last piece of the truth in Osric's own mouth ("I simply paid them"); that Leofrun's knowledge was shaped by the player's choices (she knows, or she hears it now); what the old men, the Kin and the Crown think he is, in the words of whoever stands beside him at dawn. |

### 7.3 Level layout

| # | Area | Size | Landmarks | Routes | Checkpoint |
|---|---|---|---|---|---|
| 1 | The burning hall, south half | 40 × 8 m | the great door; the side benches burning; two rows of 6 pillars; the hearth (8 m) | **main:** along the west benches (the fire is lower); **alternate:** over the hearth stones (faster, heat damage over time); the direct line is blocked by a fallen roof-beam | F1 inside the door |
| 2 | The dais and the high table | 15 × 7 m | the high table (Hrolf kicks it); Eadwulf's chair; the tapestry hiding the solar stair at the **west** end (A4-14) | the boss arena (2.6) | F2–F4 at phase starts |
| 3 | The solar stair | 2 m wide, 14 steps | smoke coming up; a single rush-light | — | F5 at the foot |
| 4 | The solar | 10 × 8 m | the bed, the chest, the loom, the brazier (standoff cover); the window over the ravine and the postern; the wall-walk door (with Cola's map or Ceolberht's word) | the standoff (2.5) | F6 |
| 5 | The south wall-walk at dawn | 30 m of wall above the main gate | the gate tower; the view: the yard, the burning hall's shell, the harbour and the ships, the moor and the camp | free walk 20 m to the speakers | F7 |

```
  THE HALL ON FIRE (beat 1 and the boss)                   N
   ###################### NORTH WALL OF THE HALL ########################
   #  [tapestry]  D A I S   Eadwulf's chair   HIGH TABLE   (east end)     #
   #  solar stair  ===================================  kitchen passage   #
   #   (west)      F2-F4 boss arena (phase 3 = dais only)  (barred by      #
   #   o   o   o   o   o   o        pillars, 2 rows of 6     Hrolf's men)  #
   #  ~~ west benches burning ~~  [====== HEARTH 8 m ======]  ~~ east ~~  #
   #   o   o   o   o   o   o        X fallen beam blocks the middle       #
   #  memory echoes: (a) Godric's harp  (b) under the table  (c) the cake #
   ####################[ GREAT DOOR ] F1 #################################
```

### 7.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | **The burning hall** | E 2, K 1 | 3 | Cross the hall to the dais through fire, smoke and falling hangings (2 routes, 7.3). Three proximity **memory echoes** of 867 play as voices and a brief desaturated overlay, not cutscenes: (a) at the west pillar, Godric the Scop's harp and a line of his song; (b) by the high table, the boy under it and Leofrun whispering to Hwita; (c) at the bishop's end, a honey cake falling (with Tidburh's cake in the inventory: "Eat it?" → a 5 s echo of his mother's voice). Then `cs_ch16_same_hall` (60 s): Hrolf on the dais, Scene 10 Part A to "the same courtesy" | `PlayerController`, `HallFireController` (spreading fire volumes; `NavMeshObstacle` carving), `MemoryEcho`, `CutscenePlayer` | 40 m at walk through obstacles with 3 echoes × 15 s ≈ 2 min; cutscene 60 s (~70 words of Part A + shots) |
| 2 | **"Together?"** | D 1, K 1 | 2 | With `a4_eydis_with_you`: Eydis steps up (Part A, "I want a piece of this"); choice **Together / No. This one's mine.** (`a4_eydis_together`). Without her: Hrolf's taunt variant and the player's answer (7.7). Then `cs_ch16_first_blow` (60 s): Hrolf's hearth-men's door slams; the companions are cut off by a falling beam at the door (they hold it against Hrolf's men trying to return, so the fight is the player's, or the player's and Eydis's) | `DialogueRunner`, `CutscenePlayer` | ~70 words + a 30 s key choice ≈ 1 min; cutscene 60 s |
| 3 | **Hrolf Bone-Breaker** (`boss_ch16_hrolf`) | C 10 | 10 | Three phases (2.6) in the burning hall; the arena shrinks with the fire | `BossDirector`, `HallFireController` | first try 2.5 + 2.5 + 2.0 = 7 min × 1.4 = 9.8 ≈ 10 |
| 4 | **Last words** (`cs_ch16_hrolf_falls`) | K 1 | 1 | Hrolf against the high table: "Osric's upstairs..." (Part A); his last line by state (7.7); the **Bone-Breaker choice** (10 s inside the cutscene's held last shot: take / burn / give to Eydis) | `CutscenePlayer`, `ChoiceOverlay` | ~50 words + 10 s ordinary choice; 60 s |
| 5 | **The solar** | K 1, I 2, D 3 | 6 | `cs_ch16_solar` (60 s): up the stair behind the tapestry; the door; Osric by the window with a knife, Leofrun with him (where she stands depends on `a4_leofrun_knows_truth`). Then the **standoff** (2.5: variant A "the knife" or B "beside him"), and Scene 10 Part B's speech with the additions in 7.8 | `CutscenePlayer`, `StandoffController`, `InvestigationSystem` (variant B), `DialogueRunner` | cutscene 60 s; standoff 2 min (A: 4 moves × ~20 s + gaze waits; B: 2–3 proofs × 30 s + reading); dialogue ~400 words (Osric's speech ~150, Leofrun ~50, variant exchanges ~200) ≈ 2.7 min + acting 10% ≈ 3 |
| 6 | **Osric's fate** | D 2, K 1 | 3 | The **major choice** (7.9): up to five options; each option's spoken lines; then a 60 s aftermath cutscene (`cs_ch16_fate_*`) | `DialogueRunner`, `CutscenePlayer` | major choice 60 s + ~100 words of the option's lines ≈ 0.8 min ≈ 2 min D; cutscene 60 s |
| 7 | **"Who are you now?"** | K 2, D 1 | 3 | `cs_ch16_dawn` (60 s): the walk up to the south wall at sunrise; the fires out; smoke over the sea. With `oath` = 5, the **Oath of Haldwick** (40 s) plays first (7.10). Scene 10 Part C (speakers by 7.10 fallbacks) and the **final choice**: Aldric / Ulfr / Both (`a4_final_*`). Then `cs_ch16_answer` (60 s): the answer's reaction lines and the pull-back over Haldwick; `EndingResolver` runs at the cut (2.8) | `CutscenePlayer`, `DialogueRunner`, `EndingResolver` | cutscene 60 s; ~90 words of Part C + a 60 s major choice ≈ 1 min D (the choice is a held shot, timed inside both); reaction cutscene 60 s |
| | **Total** | E 2, C 10, D 7, K 7, I 2 | **28** | | | |

### 7.5 The Hrolf encounter

`boss_ch16_hrolf` as specified in 2.6 (phases, arena, Together rules, final blow, difficulty). Additions
that depend on this chapter's state:

| State | Effect |
|---|---|
| `a4_haldwick_sword` | Hrolf recognises the sword at phase 1 start ("That's Eadwulf's blade. It was in his hand when I took his head.") and fights more carefully in phase 1 (shield charge less often: −20% phase 1 length, +20% phase 2). |
| `a4_retainer_fell` / `a4_kolbeinn_dead` / `a4_thrand_dead` | one bark from the player at phase 2 start naming the dead ("Kolbeinn's watching, Hrolf.") |
| `a4_parley_result = great` | Hrolf is alone in the hall from the start (no hirdmen called in phase 2 even with Eydis; her +30% health rule then sets +15%) |
| `bjarki_dead` | phase 3 taunt about Bjarki; Hrolf's berserk lasts 45 s instead of 40 s ("For my sister's son!") |
| Kin ≤ −40 | Eydis is not here (she was dragged off in Ch 15); no "Together" |
| Crown ≥ 75 (`a4_named_heir`) | none in the fight; the King's charter is quoted at dawn |
| Valour abilities | Blood-Eagle (Odin's Chosen) and Saint's Shield (Shield of the Kingdom) parries are the counters the designers expect for phase 3 |

**The death screen** (2.7) offers "Let the saga end here" in this fight only.

### 7.6 Choices in Chapter 16

| Choice | Beat | Options | Immediate | Long-term |
|---|---|---|---|---|
| Together? | 2 | Together / No. This one's mine. | `a4_eydis_together`; Eydis's line ("Then win, damn you.") | the final blow option; Eydis's Epilogue cards |
| The final blow | 3 (Together only) | Strike / let Eydis | `a4_eydis_final_blow` | Jarl and Hall Epilogue: "Eydis Hrolf's-Bane" in her saga card |
| Bone-Breaker | 4 | take / burn / give to Eydis | 1.6 values; `a4_bone_breaker` | take: the player's weapon in the Epilogue vignette and NG+; burn: Wynstan notes it; give: Eydis carries it in her card art |
| Standoff play | 5 | moves and proofs | `a4_standoff_result` / `a4_leofrun_learned_in_solar` | `cut`: Leofrun has a scar on her throat in the Epilogue (and her card mentions it, 8.2) |
| Osric's fate | 6 | up to 5 (7.9) | Scene 10 values; `a4_osric_fate` | the ending check (Kinslayer); every Epilogue's Osric card |
| Who are you now? | 7 | Aldric / Ulfr / Both | `a4_final_*`; the ending | everything in section 8 |

### 7.7 Hrolf: Scene 10 Part A, variants and additions

Scene 10 Part A is used as written, with these additions (new lines in full):

> **No Eydis** (beat 2 instead of "Together?"): **HROLF (N):** Your friends are on the other side of that beam.
> *(He looks at the burning doorway.)* Good. I've never liked an audience.
> ▶ "Then nobody will see you die." / "I don't need them." / `{Name ≤ −3}` (Norse) "Odin sees." → no values;
> sets the tone of Hrolf's reply ("Ha! He'll see something.")
>
> **Bjarki taunts** (story bible: `bjarki_*` read in Ch 16):
> `{IF bjarki_dead}` **HROLF:** You killed my sister's son on a cloak at Jorvik. I've kept a place for you.
> `{IF bjarki_spared}` **HROLF:** You let Bjarki up off the cloak. He's been soft ever since. *(He spits.)* He
> walked out of my hall tonight. You did that.
> `{IF lost_to_bjarki}` **HROLF:** Bjarki beat you once. *Bjarki.* I'll be ashamed to bleed for you.
>
> **Last words by state** (after "They never pay enough."):
> `{IF a4_eydis_final_blow}` **HROLF:** *(looking up at Eydis)* Sigtrygg's girl. *(almost pleased)* At least it
> was a Dane.
> `{IF a4_haldwick_sword}` **HROLF:** *(looking at the sword in the player's hand)* It suits you better. *(dies)*
> `{ELSE}` **HROLF:** *(laughing, then not)* Same hall. Same fire. *(dies)*

**Bone-Breaker** (beat 4, a 10 s held shot of the axe on the burning floor):
▶ **Take it** (`taken`): "It broke enough bones. It can break some for me." · ▶ **Burn it** (`burned`): he throws it
into the hearth fire; the head glows. · ▶ **Give it to Eydis** (`given`, only if she is here): **EYDIS:** *(weighing
it)* For my brother. *(beat)* It's too heavy. *(She keeps it.)*

### 7.8 Osric: Scene 10 Part B, variants and additions

Part B is used as written, with **"Sixteen years of peace on this coast"** (A4-1). New lines:

> **Variant A, the knife: during the standoff** (between moves; Osric's lines rotate, 6 total):
> **OSRIC:** Stand still, nephew. You were always a fidget. *(gaze to the window)* Midsummer. Your father died
> at Winterfylleth. I've never cared for feasts since. Too many guests.
> **OSRIC:** *(gaze to the stair door)* Tell your friends to stay where they are. I only need one of you to listen.
> **LEOFRUN:** *(very still)* Aldric. *(beat)* I heard the horns. I knew it was you.
>
> **Variant B, beside him: the proofs** (each proof and its evasion; two examples):
> *Proof: the boar ring.* **OSRIC:** A ring. Rings are stolen every day. Danes steal them off dead men's fingers.
> **LEOFRUN:** *(looking at it)* That's your ring, Uncle. You wore it at Mother's grave.
> *Proof: Cenwulf.* **CENWULF (E, at the stair door):** I checked the bar at dusk, Osric. Every night for twenty years
> I checked it. It was down at dusk. *(beat)* You lifted it.
> *When his pride breaks:* **OSRIC:** *(a sigh, almost relief)* Oh, very well. Do you want to know why?
> *(Then the canon speech.)*
>
> **After "I simply paid them."** (new, before the fate choice):
> `{IF a4_leofrun_learned_in_solar}` **LEOFRUN:** *(stepping away from him, toward the player, one step, then
> another)* You let me grieve the wrong people. *(beat)* For sixteen years.
> `{IF pro_took_osric_penny}` **OSRIC:** *(to the player, with real amusement)* You still have my penny, don't you?
> I could tell. You were always a boy who kept things.

**What Leofrun knows decides where she stands** (Scene 10): knows → the knife at her throat (Variant A);
does not → beside him (Variant B). `a4_leofrun_knows_truth` is derived at the start of Ch 15 (story bible
6.6): (`sq_letters_told_truth` **and** `bond.leofrun` ≥ 3) **or** `a3_told_leofrun_truth` (told in Act III
**and she believed it**; a player who told her and was not believed has `a3_told_leofrun_disbelieved`, which
does not count) **or** `a3_leofrun_went` (she went to Osric to learn the truth for herself; she knows enough
to frighten him).

### 7.9 Osric's fate (beat 6, major choice)

| # | Option | Shown when | Spoken lines | Values | `a4_osric_fate` | Aftermath cutscene (60 s) |
|---|---|---|---|---|---|---|
| 1 | **Kill him yourself.** | always | Scene 10 (ULFR: "A debt of blood is paid in blood.") | `Kin +10`, `Army +10` | `killed_by_you` | `cs_ch16_fate_killed`: one blow; Osric falls by the window; Leofrun turns away (if she knew: she does not); the knife on the floor |
| 2 | **Take him to the King for judgment.** | always | Scene 10 ("Smile, uncle. Everyone's watching."); `{a4_cynewald_fate = bound}` **PLAYER:** "Your steward will speak at the Witan too. He's very keen to." | `Crown +20` | `king` | `cs_ch16_fate_king`: Beornoth (or two of the player's men) binding Osric's wrists with his own fine belt; Osric smiling with effort |
| 3 | **Give him to the Church.** | Wynstan present **or** Church ≥ 10 (A4-19) | Scene 10 (Wynstan's monastery on a rock). Without Wynstan, the player: "There's a rock in the sea with a monastery on it, and no wine. You'll have forty years to pray." | `Church +20` | `church` | `cs_ch16_fate_church`: Wynstan (or Father Ceolred) taking Osric's arm; Osric looking at the plain wool habit offered him as if it were a shroud |
| 4 | **Let Leofrun decide.** | `bond.leofrun` ≥ 3 | Scene 10 ("Let him go. Over the sea, with nothing."); at bond 5 **and** `a4_leofrun_knows_truth` she instead takes the knife (below) | none | `exile` or `leofrun_killed` | `cs_ch16_fate_exile` (Osric walked out through the postern at dawn, alone, with nothing; the bar dropped behind him) or `cs_ch16_fate_leofrun` (below) |
| 5 | **Let Sigtrygg settle it.** | `a3_sigtrygg_forgiven` **and** `a4_sigtrygg_present` | Scene 10 ("This debt is mine...") | none | `sigtrygg` | `cs_ch16_fate_sigtrygg` (below); the seeded roll (A4-8) sets `a4_sigtrygg_died` |

**Leofrun kills him** (bond 5 and she knew; new lines in full):
> **LEOFRUN:** *(after a long silence, holding out her hand)* Give me the knife, Uncle.
> **OSRIC:** *(amused, giving it to her handle first)* My dear, what would you —
> *(She does it once, as Cenwulf taught her brother to do it: the sharp end toward the other fellow.)*
> **LEOFRUN:** *(not crying)* You held me every night and told me it was the Danes. *(beat)* Goodnight, Uncle.

**Sigtrygg's duel** (`cs_ch16_fate_sigtrygg`, 60 s; Sigtrygg pays the thirty pieces of silver back into Osric's
lap before he draws, if the night talk was chosen in Ch 14):
> **SIGTRYGG (N):** *(dropping the bag at Osric's feet)* Thirty pieces. Count it. *(He draws.)* You never told me,
> Saxon. Was it worth it?
> **OSRIC:** *(drawing a fine, little-used sword)* Every day of it.
> *(The fight is short and ugly. Osric is not a fighter, but he has nothing left to lose; Sigtrygg is old and
> already wounded from the night.)*
> `{IF survives}` **SIGTRYGG:** *(sitting down heavily on Osric's bed)* Paid. *(He laughs, and it hurts.)* Help me
> up, son. I want to see the sea.
> `{IF a4_sigtrygg_died}` **SIGTRYGG:** *(on the floor, the player holding him)* Paid. *(beat)* Don't let them burn
> me Christian, boy. And don't let them burn me Danish either. Let Eydis choose. She'll pick something loud.

### 7.10 Dawn: Scene 10 Part C, speakers, the Oath of Haldwick, and Red Ground

**Speakers** (A4-11). Part C has two voices: the banner voice (Wynstan) and the question voice (Eydis).

| Role | First choice | Fallback 1 | Fallback 2 | If nobody |
|---|---|---|---|---|
| Banner voice ("what to put on the banner") | Wynstan (present) | Cenwulf: "The lads want a banner, lad. Boar or raven? They're arguing, and the Danes are winning, because they're louder." | Beornoth: "Banner. Boar? Raven? I can do you a very nice boar." | the player reads the men's faces (no line) |
| Question voice ("So. Who are you now?") | Eydis (`a4_eydis_with_you`) | Leofrun: "Everyone in that yard has a different name for you. *(beat)* I had a brother called Aldric. Who are you now?" | Sigtrygg (present, alive): "My son, or Eadwulf's? I won't mind either. Much. Who are you now?" | the player, alone on the wall, says it himself, quietly: "So. Who are you now?" |

The reaction lines in Part C follow the speaker: Eydis's lines go to whoever asked; Wynstan's "Welcome home"
and "That's either the wisest thing..." go to the banner voice (Cenwulf: "Welcome home, lad." / "Either the
wisest thing I've heard or the daftest."). When the speaker is Leofrun, "Aldric" is answered with "*(she
smiles for the first time)* Welcome home." and "Ulfr" with "*(a long look)* Then I'll learn to say it."

**"Both" availability:** Kin ≥ 10 **and** Crown ≥ 10, **or** the Wolf of Two Bloods capstone **and** Kin ≥ 10
**or** Crown ≥ 10 (story bible C8). If not available it is shown greyed with the reason ("The Kin and the
King would both have to listen.").

**The Oath of Haldwick** (`a4_oath_scene`; `oath` = 5; 40 s before the question; Timeline): the six old men
(Cenwulf, Wulfstan, Ealhstan, Beorhtel, Ecca and Ebba, Wulfgar) come up onto the wall-walk in a line, kneel
(slowly; Ecca helps Ebba), and Cenwulf speaks for them:
> **CENWULF (E):** We swore to Eadwulf of Haldwick, in that hall, to hold his gate and his children. We failed
> the gate. *(beat)* We give the oath again, to his son, and we will not fail it twice.
> *(The player may answer by raising them: a held prompt. No values; the scene counts for the Hall ending's
> chronicle and every Epilogue's old men card.)*

**Red Ground on the frontal route** (A4-10; snapshot: no faction ≥ 75 and at least three < 10). Beat 7 changes: `cs_ch16_dawn_red`
replaces `cs_ch16_dawn`. The player is wounded from Hrolf's last swing (a dark stain shows through his mail
from phase 3 onward on this path only). He walks up the wall-walk slowly, and sits with his back to the
parapet. Leofrun (always present on this path; she came up from the solar) kneels beside him.

> **LEOFRUN:** *(holding his hand; the scarred palm up)* They're asking for you in the yard. Danes and Saxons.
> What there is of them. *(beat)* They want to know what to call you.
> **LEOFRUN:** *(softly)* Aldric. *(beat)* So. Who are you now?
> *(The choice appears: Aldric / Ulfr / Both. Whatever the player picks, he opens his mouth to say it, and the
> sun comes over the sea into his eyes, and he doesn't say it. His hand goes still in hers.)*
> **LEOFRUN:** *(after a long time)* I'll tell them.

The chosen answer is recorded for the stone (story bible 7.4 uses the Name meter; this answer adds one nudge:
a chosen "Aldric" counts as +1 Name and "Ulfr" as −1 for the stone only), but `a4_final_*` stay false
(A4-10). Timing: the same 3 minutes (K 2, D 1).

### 7.11 Path exempt from the 28-minute target: `a4_fell_in_duel`

The player chooses "Let the saga end here" (2.7) on any death in the Hrolf fight. Ch 16 ends at that point:
beats 1–2 (5 min) + the boss up to the death (1–10 min) + `cs_ch16_fallen` (90 s): the burning hall; the player
on the floor by the high table where the boy hid; who kills Hrolf (2.7); Leofrun brought down the stair to
him; the fire. Osric's fate is set by the rule in 2.7. Then the Red Ground Epilogue (8.7). This path is
**7–16 minutes**, deliberately short: the player chose to end the saga, and padding it would cheapen the
choice (section 10).

### 7.12 Cutscenes (Chapter 16)

| Id | Length | Type | Shot outline |
|---|---|---|---|
| `cs_ch16_same_hall` | 60 s | Timeline into dialogue camera | 1. Through flames: Hrolf on the dais (6 s). 2. Low angle from where the boy hid under the high table, the same lens as 867 (8 s). 3. Hrolf kicks the table; it slides (5 s). 4. Two-shot over the hearth (Part A lines; 35 s). 5. Hrolf takes up his shield (6 s). |
| `cs_ch16_first_blow` | 60 s | Timeline | 1. A beam falls across the great door; the companions on the far side (8 s). 2. Companions' faces (who is there) and a line from the first: "We'll hold the door! Go!" (12 s). 3. Hrolf and the player (and Eydis) circle; the heat haze (20 s). 4. The first exchange, ending in a bind (20 s): hand-off to play on the bind |
| `cs_ch16_hrolf_falls` | 60 s | Timeline | 1. Hrolf down against the high table (10 s). 2. Last words (Part A + 7.7; 30 s). 3. His hand loosens on Bone-Breaker; the axe on the boards (10 s; the choice is held here). 4. The roof groans; the player looks up at the solar stair behind the tapestry (10 s). |
| `cs_ch16_solar` | 60 s | Timeline | 1. The tapestry pulled aside; smoke up the stair (8 s). 2. The player climbs, the light of the solar above (10 s). 3. The door opens: the solar, a brazier, the window grey with first light; Osric with the knife (12 s). 4. Leofrun: at his knife (A) or at his side (B) (10 s). 5. Osric: "Aldric. Nephew." (20 s; hand-off to the standoff) |
| `cs_ch16_fate_*` | 60 s each | Timeline | 7.9 |
| `cs_ch16_dawn` / `cs_ch16_dawn_red` | 60 s | Timeline | 1. The walk out of the hall's shell into the yard; men of every contingent who came, resting; thralls freed (15 s). 2. The stair to the south wall (10 s). 3. On the wall: the sun not yet up; smoke on the sea; ships in the harbour (Danish longships if Kin came; Frisian cogs; none) (15 s). 4. The speakers turn (20 s; Part C begins) |
| `cs_ch16_answer` | 60 s | Timeline | 1. The answer's reaction lines (Part C; 25 s). 2. The banner going up: the **boar** (Aldric), the **raven** (Ulfr) or **a boar and a raven on one cloth**, stitched overnight by Tidburh and the women of the hall (Both) (10 s). 3. The yard looking up; a cheer, or (if few came) a few voices (10 s). 4. Crane up and back over Haldwick into the sun (15 s). Cut to the Epilogue's title card. |
| `cs_ch16_oath` | 40 s | Timeline | 7.10: the six old men kneel on the wall-walk; Cenwulf's oath; the held prompt to raise them |
| `cs_ch16_fallen` | 90 s | Timeline | 7.11 |

### 7.13 Dialogue scenes (Chapter 16)

| Id | Participants | Lines | Choice points | Source |
|---|---|---|---|---|
| `dlg_ch16_hrolf` | Hrolf, the player, Eydis | 10–12 | 1 (Together) | Scene 10 Part A + 7.7 |
| `bark_ch16_boss` | Hrolf, Eydis | 24 barks | 0 | new |
| `dlg_ch16_bone_breaker` | the player, Eydis | 2 | 1 | 7.7 |
| `dlg_ch16_standoff` | Osric, Leofrun, the player, Cenwulf / Ealhstan (proofs) | 14–20 | 4–6 (moves or proofs) | 7.8 |
| `dlg_ch16_osric` | Osric, Leofrun, the player | 10 | 1 (major) | Scene 10 Part B + 7.8 |
| `dlg_ch16_fate_*` | per option | 3–8 | 0 | Scene 10 + 7.9 |
| `dlg_ch16_dawn` | banner voice, question voice, the player | 6–8 | 1 (major) | Scene 10 Part C + 7.10 |
| `dlg_ch16_oath` | Cenwulf, the old men | 2 | 1 (held prompt) | 7.10 |
| `dlg_ch16_red_dawn` | Leofrun, the player | 4 | 1 | 7.10 |

### 7.14 Companion moments

- Holding the door (beat 2 to beat 4): the companions' barks are heard through the fire during the boss
  ("Still here!" Beornoth; "Get on with it!" Asgeir; a hymn from Wynstan, badly).
- After Hrolf falls, Eydis (Together) sits on the dais step for a moment: "My brother's paid for." If she
  gave the final blow, she does not say more.
- On the solar stair, Cenwulf (if inside) catches up and stops at the door: "I'll be here, lad. I'm the one
  who checks the door."
- At dawn, every present companion stands somewhere on the wall: Beornoth sitting on the parapet eating;
  Sigtrygg (alive) looking at the ships; Asgeir counting the Kin; the old men in a knot.

### 7.15 Failure, retries and accessibility

| Situation | Result |
|---|---|
| Fire damage in beat 1 | slow damage; death retries at F1 (only on Berserker and up; on lower difficulties the fire pushes back, never kills) |
| Death in the boss | retry at the phase start, or "Let the saga end here" (2.7) |
| Standoff mistakes | 3 → the standoff breaks (`chase`); never a failure; Leofrun is never killed by Osric |
| Proofs | cannot fail (weak proofs lengthen the exchange) |

Accessibility: the boss's unblockable attacks have a sound cue as well as the red glint; "boss assist" adds
1 s to every phase 3 telegraph; the gaze puzzle shows Osric's gaze as an icon and a direction in text for
players who cannot see the eye icon; the final choices are timed only if the player turns on "timed
choices" (off by default).

### 7.16 Reactivity (Chapter 16)

1. **Eydis** offers "Together" only if she is with you (`a4_eydis_with_you`); her last line differs with
   `a4_eydis_night` ("Then win, damn you. I'm not sleeping alone tomorrow.").
2. **Bjarki** state changes Hrolf's taunt and his phase 3 berserk.
3. **`a4_haldwick_sword`**: Hrolf recognises Eadwulf's sword; his last line changes.
4. **`a4_leofrun_knows_truth`** decides the standoff variant and whether Leofrun can kill Osric.
5. **Proofs** in the solar come from items and flags across the whole game (ring, charter, brooch,
   Cenwulf's testimony, Ealhstan's confession, Hwita memory, the wolf-queen promise).
6. **`a4_cynewald_fate = bound`** adds the steward's testimony to the King option.
7. **`pro_took_osric_penny`** gives Osric his last joke.
8. **Who stands on the wall at dawn** comes from who survived and who came; the speaker fallbacks keep
   the question on every path.
9. **`oath` = 5** plays the Oath of Haldwick.
10. **The banner** in `cs_ch16_answer` shows the answer; on the Hall path it is a boar and a raven on one
    cloth.

---

## 8. The Epilogue and the six endings

Six endings, plus two uneasy variants of Lord and Jarl that count as their parent ending.

### 8.1 Structure and timing (every ending)

Every ending is an `EndingDef` (2.9) with the same four parts, so every ending is **20 minutes** and the
budget holds whatever the player did. The parts, their types and their assumptions:

| Part | What | Type | Min | Assumptions |
|---|---|---|---|---|
| 1 | **The ending cinematic** (`cs_epi_<ending>`): what happened to Haldwick in the weeks after Midsummer, and the day the vignette takes place | K 5 | 5 | one Timeline of ~300 s, 9–12 shots, narrated by the ending's narrator (below) at ~110 words a minute over music (~450 words of narration with pauses) |
| 2 | **The vignette** (`L_epi_<ending>`): a short playable scene on one day; walk a small space and talk to up to 6 people; each talk is a 3–6 line exchange with at most one small choice; one talk per ending is the **long talk** with the narrator (~130 words more: what they kept, what they lost) | E 4, D 6 | 10 | 5 talks × ~108 words + 1 long talk of ~240 words ≈ 780 words ÷ 150 wpm = 5.2 min + 10% acting ≈ 5.7 ≈ 6 min D; walking between 6 spots in a space of ~120 × 80 m at walk (1.5 m/s) ~2.5 min + looking at the place (memory spots, set dressing) ~1.5 min = 4 min E |
| 3 | **The saga montage** (`EpilogueDirector`): fate cards, one per character (2.9) | K 4 | 4 | 10–12 cards × ~45 words ÷ 150 wpm ≈ 18 s narration + 2 s for the push-in to settle ≈ 20 s a card; 12 cards = 240 s. Each card **advances when its narration ends or on any input**; no card is held on a silent image (audit F8: the v1 25–30 s holds were ~8 s of silence per card) |
| 4 | **The final image and line** (`cs_epi_<ending>_final`) | K 1 | 1 | 60 s: the image, the hero's (or narrator's) final line, title card *The Wolf of Two Bloods*, credits start |
| | **Total** | E 4, D 6, K 10 | **20** | |

**Narrators.** Lord: Leofrun. Jarl: Hallbjorn the Skald (a new Danish skald at Jorvik, `hallbjorn_skald`). Hall:
Wynstan. Wolf Alone: Eydis (bond ≥ 3 and with you) or Cenwulf. Kinslayer: Wynstan's damning chronicle read
by Wynstan (if he was with you) or by Father Ceolred. Red Ground: Leofrun.

**Uneasy variants** use their parent's `EndingDef` with an override list (different shots, two different
talks, different cards for Eadric and the hero, a different final line). They count as the parent ending
for achievements (story bible 7.2 notes).

### 8.2 The decision tree

The check runs once, after the final answer (or as 7.3 of the bible says on the Red Ground paths), on the
**live** values after Osric's fate, except the frontal Red Ground test, which reads the map-table snapshot
(`a4_muster_*`). The first "yes" wins.

```
                         AFTER CH 16 (live standings, after Osric's fate)
                                          |
          [1] a4_fell_in_duel? --------------------------------- yes --> RED GROUND (fallen in the hall)
                                          | no
          [1] route = frontal AND at the map-table snapshot no faction >= 75
              AND at least three factions < 10 ? --------------------- yes --> RED GROUND (dies at dawn)
                                          | no
          [2] a3_sigtrygg_killed AND Osric = killed_by_you AND Folk <= -10 ? -- yes --> THE KINSLAYER
                                          | no
          [3] answer = Both AND Kin >= 10 AND Crown >= 10 AND Folk >= 40
              AND (Church >= 10 OR Army >= 10) ? --------------------- yes --> HALL OF TWO PEOPLES
                                          | no
          [4] Kin <= -10 AND Crown <= 9 AND answer is not Both ? ---------------- yes --> THE WOLF ALONE
                                          | no
          [5] answer = Aldric AND Crown >= 40 ? -------------------------------- yes --> LORD OF HALDWICK
                                          | no
          [6] answer = Ulfr AND (Kin >= 40 OR Army >= 40) ? -------------------- yes --> JARL OF HALDWICK
                                          | no
          [7a] answer = Aldric, OR (answer = Both AND Crown >= max(Kin, Army)) ? yes --> LORD (uneasy)
                                          | no
          [7b] ---------------------------------------------------------------------> JARL (uneasy)
```

**Where the inputs come from** (so designers can check every ending stays reachable from Act IV):

```
  Ch 14 food / Tees guides / village ---------+
  SQ19 (+2 per retainer) / SQ20 / SQ21 / D2 --+--> FOLK ---------------------> [2] [3]
  Ch 15 surrenders, thralls, Cynewald, Ceolberht+
  Ch 16 Osric: kill (+10 Kin, +10 Army) ------+--> KIN, ARMY -----------------> [3] [4] [6] [7]
           King (+20 Crown) ------------------+--> CROWN ---------------------> [3] [4] [5] [7]
           Church (+20 Church) ---------------+--> CHURCH --------------------> [3]
  Act III: Sigtrygg killed -------------------+--> a3_sigtrygg_killed --------> [2]
  Ch 14 map table: route and snapshot --------+--> a4_route, a4_muster_* -----> [1]
  Ch 16 death screen -------------------------+--> a4_fell_in_duel -----------> [1]
  Ch 16 dawn: Aldric / Ulfr / Both -----------+--> a4_final_* ----------------> [3] [5] [6] [7]
     ("Both" needs Kin >= 10 AND Crown >= 10, or the Wolf of Two Bloods capstone AND
      Kin >= 10 OR Crown >= 10; story bible C8)
```

**Shared card rules** (used by every ending's montage, first match wins):

| Card | Condition | Text (narrator) |
|---|---|---|
| **Osric** | `killed_by_you` | "Osric of Haldwick was buried outside the chapel wall, not beside his brother. Nobody asked to move him." |
| | `king` | "Osric stood before the Witan at Christmas and smiled through all of it. He was hanged at Cyneburh on Twelfth Night in a fine blue cloak, which the hangman kept." `{a4_cynewald_fate = bound}` "His steward told them everything, at length." |
| | `church` | "Osric lived eleven years on the rock in the sea. The monks say he never once complained and never once prayed. He wrote to Leofrun every month." `{bond.leofrun ≥ 3}` "She read one." `{else}` "She burned them." |
| | `exile` | "Osric walked out through the postern at dawn with nothing. A Frisian swore he saw him in Dorestad, keeping a wine merchant's accounts. Nobody went to look." |
| | `leofrun_killed` | "Osric was buried by night. Leofrun never spoke of the solar, and she never dreamed of the white dog again." |
| | `sigtrygg` | "Osric died in the solar of the hall he had bought, by a Danish axe, paid back in Danish silver." |
| **Hrolf** | `a4_eydis_final_blow` | "Hrolf Bone-Breaker died in the hall he burned twice. The skalds give the blow to Eydis Hrolf's-Bane, and she lets them." |
| | `a4_bone_breaker = burned` | "Hrolf Bone-Breaker died in the hall he burned twice. His axe went into the hearth with him. The smith who raked the ashes kept the head and never used it." |
| | `a4_bone_breaker = taken` | "Hrolf Bone-Breaker died in the hall he burned twice. His axe hangs over the high table now. Guests ask about it. They are told." |
| | else | "Hrolf Bone-Breaker died in the hall he burned twice. The Danes say he went to Odin. The Saxons say he went somewhere warmer." |
| **Leofrun** (rider) | `a4_standoff_result = cut` | add to her card: "She kept the thin scar on her throat and wore no necklace over it." |
| **People you touched** (2 at most, priority order) | Gytha and her children (`sq_thrall_helped`); Wulfmaer (`spared_saxon_boy`); Thrand (`sq_raven_recruited` and alive); Kolbeinn (alive); Bjarki (alive); Cola (`sq_runaway_protected`); Radbod (SQ20 done); Ealhstan (`sq_hermit_sobered`; or the second card if `sq_hermit_threatened`: "Father Ealhstan drank the winter away and was found in the spring with his pen still in his hand. Nobody heard his last confession."); the old retainers (`oath` ≥ 3); Wilfrith (if Leofrun chose him) | one line each, by ending: e.g. Gytha: "Gytha's son Saewine became the best boatman on the coast, and never once rowed quietly."; Cola (Lord/Hall): "Cola, who once ran from Hrolf's hounds, became Haldwick's huntsman and kept no dogs."; Kolbeinn (alive): "Kolbeinn told the story of the stupid way until even Asgeir laughed."; Bjarki: "Bjarki went home to his mother's farm and never stood in a wall again."; the old men: "The old men of Haldwick sat on the bench by the gate, and no stranger ever got past them without being asked his business." |

### 8.3 Lord of Haldwick (`lord`) and Lord, uneasy (`lord_uneasy`)

| Item | Lord | Lord (uneasy) |
|---|---|---|
| **Unlock** (bible 7.2) | 5: `a4_final_aldric` **and** Crown ≥ 40 (and 1–4 did not match) | 7a: none of 1–6 **and** (`a4_final_aldric` **or** (`a4_final_both` **and** Crown ≥ max(Kin, Army))) |
| **Day of the vignette** | **Winterfylleth, about 6 October 884**, the first feast in the rebuilt hall, seventeen years after the Prologue's feast | the same feast; a royal reeve at the high table |
| **Narrator** | Leofrun | Leofrun |

**Part 1: `cs_epi_lord` (300 s)**

| Shot | Length | Content |
|---|---|---|
| 1 | 25 s | Summer: the burned hall's shell pulled down; Saxon carpenters and (if Kin ≥ 10) Danish shipwrights raising new posts on the old post-holes. **LEOFRUN (V.O.):** "We rebuilt the hall on the same stones. My brother wanted every post where Father's had been." |
| 2 | 25 s | The chapel: Eadwulf's grave; a new stone beside it for their mother Eadgyth, and a small carved white dog at its foot (Hwita). `{a4_runestone_done}` Outside the gate, Hallvard's memorial stone for Eadwulf with the words chosen in D3 |
| 3 | 35 s | Late summer: a royal party up the neck road; Beornoth (if loyal) in front, horribly pleased; the King's charter in a box |
| 4 | 30 s | The yard: the charter read aloud by the King's priest. "Aldric, son of Eadwulf, ealdorman of Haldwick." The yard cheers; in the crowd, two Saxon women whisper, and one mouths *the Dane* |
| 5 | 25 s | Sigtrygg (alive) at the gate at the end of the summer, an old Dane at a Saxon gate; the player meets him; they clasp arms; he does not come in. (If dead: a Kin ship's sail far out at sea, a burial-mound on the Ouse) |
| 6 | 30 s | Eydis on a ship leaving the harbour, "a little sad"; `{eydis_romance}` she looks back and raises a hand: "Next summer." |
| 7 | 30 s | Leofrun walking the beach with Wilfrith the Aetheling (she chose him herself; he wrote to her every week of the summer) |
| 8 | 35 s | Autumn: the new hall's roof (it still smells of pitch); the boar banner; the old men of Haldwick hanging the hall's new door |
| 9 | 35 s | The Winterfylleth feast begins: the same framing as the Prologue's opening (`cs_pro_opening` shot 5): firelight, a full hall, the high table |
| 10 | 30 s | The player stands at the high table where his father stood; he lifts a cup; **hand-off to play** |

`lord_uneasy` overrides: shot 3: a smaller royal party; a thin, careful man in grey (Sigeric the reeve) unpacks
his ink and tally-sticks; shot 4: "Aldric, son of Eadwulf, to hold Haldwick under the King's reeve." The cheer is
shorter. Shot 7, if live Crown < 40: Leofrun walks the beach with a young man the camera never shows clearly
(A4-27).

**Part 2: the vignette `L_epi_lord`** (the hall, the yard, the chapel; Winterfylleth night)

The player gives the feast's toast (a choice of three toasts, 10 s; all mirror Eadwulf's "Haldwick toasts its
own!"), then walks the hall. Talks (6 of up to 8 available; ~650 words in all):

| # | Who | Where | Key lines |
|---|---|---|---|
| 1 | Leofrun (and Wilfrith) | the high table | **LEOFRUN:** "He asked me himself. Nobody arranged it. *(beat)* I said I'd think about it for a year. He said he'd wait two." |
| 2 | Cenwulf (if alive) | the door | **CENWULF:** "Tested the bar at dusk, lad. Every night. I'll do it till I can't lift it." *(He is very old now.)* |
| 3 | Beornoth (if loyal) | the benches | **BEORNOTH:** "The King's man and your friend. I asked if I had to choose. He said, 'Beornoth, you never have.'" |
| 4 | Wynstan (if with you) | the chapel | Abbot of the new minster at Haldwick: **WYNSTAN:** "An abbot. Me. *(beat)* God has a sense of humour, and it is not a kind one." |
| 5 | Two Saxon thegns | the fire | overheard: "...the Dane, they call him..." They fall silent when they see him. The player: ▶ "Say it to my face." / let it pass / laugh |
| 6 | Tidburh | the kitchen passage | honey cakes for the bishop's end of the table, and one set aside: "For the lord. Who doesn't have to steal it." |
| 7 | (uneasy) Sigeric the reeve | the high table | **SIGERIC:** "Your tally of the sheep is a little high, my lord. I'm sure it's a mistake. I'll write to the King that it's a mistake." |
| 8 | (uneasy) Beornoth | the yard | **BEORNOTH:** "The reeve's not a bad sort. *(beat)* For a weasel." |

**Part 3: saga cards** (in order; 11 cards, each as long as its narration, ~20 s; 8.1)

| Character | Card text |
|---|---|
| Leofrun | `{Crown ≥ 40}` "Leofrun married Wilfrith the Aetheling at Easter, because she chose to." `{else}` "Leofrun married at Easter, a man of her own choosing, which was the point." "She kept a white dog, and called it Hwita, and nobody argued." (+ scar rider, 8.2) |
| Eydis | "Eydis went home to the Kin a little sad. `{eydis_romance}` She came back every summer and refused, every summer, to be a Saxon lord's wife." |
| Sigtrygg | `{alive}` "Sigtrygg went home to the Ouse. He came once more, an old Dane at a Saxon gate, and would not come in." `{a4_sigtrygg_died}` "Sigtrygg was buried in a ship on the Ouse with his debt paid. Eydis chose something loud." `{a3_sigtrygg_killed}` "Sigtrygg the Grey lay where he fell in the fens. Nobody in Haldwick spoke his name." |
| Wynstan | `{with you}` "Wynstan became abbot of a new minster at Haldwick, and was a terrible one, and was loved." `{left}` "Wynstan heard the news at a minster in Wessex and wrote one line in the margin of his psalter: *He went home.*" |
| Osric | shared (8.2) |
| Hrolf | shared (8.2) |
| Eadric | "King Eadric granted Haldwick by charter, sealed with an unbroken seal. He wrote to the new ealdorman twice a year and read every reply twice." |
| Beornoth | `{loyal}` "Beornoth stayed the King's man, and Aldric's friend, and grew fat, and won every wager but one." |
| Cenwulf | "Cenwulf tested the bar at dusk until the winter he could not lift it. He is buried beside Eadwulf." |
| 2 people you touched | 8.2 |
| **The hero** (last) | "Aldric, son of Eadwulf, ruled Haldwick as a Saxon ealdorman for thirty years. Behind him, all his life, they whispered *the Dane*. He never once told them to stop." |

`lord_uneasy` card overrides: **Eadric:** "King Eadric granted Haldwick to Aldric to hold under a royal reeve. The
reeve's letters went south every week. Most of them were about sheep." **The hero:** "Aldric held Haldwick under
the King's eye for thirty years. Nobody ever trusted him completely. He learned to find it restful."

**Part 4: the final image and line** (`cs_epi_lord_final`, 60 s): the high table after the feast, empty
benches, the player alone with a cup, looking at the place under the table where a boy once hid. He speaks
to his father:

> **ALDRIC:** "They call me lord to my face, and Dane behind my back. Both are true, Father. You'd have laughed."

`lord_uneasy` final line: **ALDRIC:** "The King's reeve counts my cattle, my men and my prayers. Let him count,
Father. He'll never get the same number twice."

### 8.4 The Hall of Two Peoples (`hall`, the best ending)

| Item | Value |
|---|---|
| **Unlock** (bible 7.2) | 3: `a4_final_both` **and** Kin ≥ 10 **and** Crown ≥ 10 **and** Folk ≥ 40 **and** (Church ≥ 10 **or** Army ≥ 10) (and 1–2 did not match) |
| **Day of the vignette** | **Yule 884**, the first Yule in the rebuilt hall, Danes and Saxons at one feast; then a **coda in 900** (twist 7: Wynstan's chronicle) |
| **Narrator** | Wynstan (always: A4-12; if he left in Act III he arrives at Easter 885 and narrates from then) |

**Part 1: `cs_epi_hall` (300 s)**

| Shot | Length | Content |
|---|---|---|
| 1 | 30 s | Summer: Saxon carpenters and Danish shipwrights raising the new hall together, arguing in two languages about the same post. **WYNSTAN (V.O.):** "They rebuilt the hall in the summer of our Lord 884. It took twice as long as it should have, because everybody had an opinion." |
| 2 | 30 s | The two banners on one cloth (the boar and the raven, Tidburh's stitching) over the new great door |
| 3 | 30 s | The harbour: Kin longships and Saxon cobles moored side by side; Saewine (if alive) and a Danish boy racing boats |
| 4 | 30 s | Eydis leading the Danish half of the hall at a law-meeting in the yard: she shouts, the Saxons shout back, nobody draws a blade |
| 5 | 25 s | `{SQ4 rune-stone done}` the rune-stone from the Boar of Hagwood set up by the gate with both names carved on it (storyline SQ4 note). `{a4_runestone_text}` Eadwulf's stone beside it, with the words chosen in D3 |
| 6 | 30 s | A royal rider with a new treaty: King Eadric recognises the hall, "grudgingly". Beornoth teaching Danish boys to ride, very loudly |
| 7 | 30 s | Sigtrygg (alive), wrapped in furs by the hearth, asleep, a Saxon child using his boot as a footstool |
| 8 | 30 s | Leofrun, lady of the hall, at the high table beside her brother; Wilfrith (if she chose him) beside her |
| 9 | 35 s | Yule: snow on Haldwick; the hall full; Danish and Saxon songs at the same time, badly |
| 10 | 30 s | The player at the high table; hand-off to play |

**Part 2: the vignette `L_epi_hall`** (the hall at Yule)

| # | Who | Where | Key lines |
|---|---|---|---|
| 1 | Eydis | the Danish benches | **EYDIS:** "Half of them think you're a Dane who learned to pray. The other half think you're a Saxon who learned to fight. *(beat)* I told them both they're right." `{eydis_romance}` "And I told them I'm marrying you in the spring, so they can stop asking." |
| 2 | Sigtrygg (alive) | the hearth | **SIGTRYGG:** "I'll grow old here, if you'll have me. By your fire. *(beat)* I was going to say 'by my fire.' I'm learning." |
| 3 | Leofrun | the high table | **LEOFRUN:** "Wynstan asked me what to call you in his book. I said, 'My brother.' He said that wasn't a name. I said it was the only one that mattered." |
| 4 | Beornoth | the yard | **BEORNOTH:** "The Danish lads ride like sacks of turnips. *(beat)* Give me a year." |
| 5 | Cenwulf (if alive) | Eadwulf's grave in the chapel | **CENWULF:** "Danes in the hall at Yule, and your father's banner beside a raven. *(He looks at the grave.)* He'd have hated it for a week. Then he'd have drunk with them." |
| 6 | Wynstan | his desk in the corner, writing | **WYNSTAN:** "I'm writing all of it. *(beat)* Yes, the honey cake. Yes, the bit where you fell in the fen. Posterity deserves to know." ▶ "Leave out the fen." / "Write it all." → his book's last page changes (coda) |

**Part 3: saga cards** (12 cards, each as long as its narration, ~20 s; 8.1)

| Character | Card text |
|---|---|
| Leofrun | "Leofrun was lady of the hall beside her brother, and married for love: `{Crown ≥ 40}` Wilfrith the Aetheling, who learned to drink with Danes `{else}` a man of her own choosing, which was the point." (A4-27) |
| Eydis | "Eydis led the Danish half of the hall, and argued with the Saxon half every Thing-day for thirty years. `{eydis_romance}` She married the lord of Haldwick in the spring and never once let him win an argument." `{SQ4}` "Her mother's rune-stone stands at the gate, with both their names." |
| Sigtrygg | `{alive}` "Sigtrygg the Grey grew old by the fire at Haldwick. He died in his sleep at the hearth eight winters later, with his feet warm." `{else}` shared death text (8.3) |
| Wynstan | "Wynstan wrote it all down." (the coda follows) |
| Osric | shared |
| Hrolf | shared |
| Eadric | "King Eadric recognised the hall in a new treaty. He called it 'an experiment'. It outlived him." |
| Beornoth | "Beornoth stayed, and taught a generation of Danish boys to ride. They all sit their horses like Saxons, and none of them will admit it." |
| Cenwulf | "Cenwulf died old at Haldwick, and is buried beside Eadwulf, at his feet, where a shield-man belongs." |
| 2 people you touched | 8.2 |
| **The hero** | "He ruled a hall of two peoples for thirty years. Danes called him Ulfr. Saxons called him Aldric. His sister called him brother. He answered to all three." |

**Part 4 and the coda: `cs_epi_hall_final` (60 s)**

| Shot | Content |
|---|---|
| 1 | Card: "The Year of Our Lord 900." A small room in the minster at Haldwick; Wynstan (42, grey early, ink to the elbow) at a desk; candle; the last page of a thick book |
| 2 | Close: the title page, in his hand: *The Saga of Aldric* (`hub_s_wrote_aldric`) / *The Saga of Ulfr* (`hub_s_wrote_ulfr`) / *The Book of Both* (`hub_s_wrote_both`) / *The Wolf of Two Bloods* (none) |
| 3 | He turns to the first page and we read, in his hand, the opening words of the game's first cutscene: "Haldwick stands on a fist of black rock above the sea." (the reveal of twist 7: the opening captions were his chronicle) |
| 4 | Back to the last page; he writes the final line, read in his older voice |

> **WYNSTAN (V.O., older):** "Haldwick still stands on its fist of black rock above the sea. Its walls fell once,
> from the inside. Now its gates stand open, and both its peoples go in and out of them, and argue, and eat.
> *(He dips the pen.)* Let whoever reads this choose what to call him. He never would."

He closes the book. Cut to black; the title.

### 8.5 Jarl of Haldwick (`jarl`) and Jarl, uneasy (`jarl_uneasy`)

| Item | Jarl | Jarl (uneasy) |
|---|---|---|
| **Unlock** (bible 7.2) | 6: `a4_final_ulfr` **and** (Kin ≥ 40 **or** Army ≥ 40) (and 1–5 did not match) | 7b: none of 1–6 or 7a matched (in practice: answered Ulfr without a Danish host, or answered Both with Kin or Army above Crown and not enough for the Hall) |
| **Day of the vignette** | **Winter Nights, mid-October 884**, the Danish autumn feast in the rebuilt hall, the same week of the year as the Prologue's Winterfylleth feast | the same feast, half-empty benches |
| **Narrator** | Hallbjorn the Skald (`hallbjorn_skald`, new), who is making the saga that will be sung in Jorvik | Hallbjorn |

**Part 1: `cs_epi_jarl` (300 s)**

| Shot | Length | Content |
|---|---|---|
| 1 | 25 s | Summer: the hall rebuilt with a dragon-headed gable; the raven banner over the great door. **HALLBJORN (V.O., Norse, subtitled):** "Hear now of Ulfr Sigtryggsson, who took back a Saxon hall and made it a Danish one." |
| 2 | 30 s | The harbour full of longships (Kin colours if Kin ≥ 40; ravens if Army ≥ 40); a Thing held in the yard |
| 3 | 30 s | A Wessex rider at the gate with a sealed letter; the player reads it, then hands it to Eydis, who laughs. **HALLBJORN:** "The King in Wessex called it treason. Ulfr called it home." |
| 4 | 30 s | Beornoth (if loyal) at the gate on his horse, leaving: he and the player clasp arms; he turns at the bend of the neck road and raises his sword: a promise and a threat |
| 5 | 30 s | Sigtrygg (alive) at the player's right hand at the high table, in the chair of honour |
| 6 | 30 s | Leofrun: `{bond ≥ 3}` in the yard, speaking for the Saxon fishermen at the Thing (the voice of the Saxon folk); `{else}` on a cart going south to Wessex with Wilfrith's escort |
| 7 | 30 s | Wynstan (with you) at a desk in a corner of the hall, writing with a scowl: "In Latin. Out of spite." |
| 8 | 30 s | Cenwulf (alive) sharpening a spear and grumbling at the Danish guard on the gate ("Hold it with both hands, you great Dane.") |
| 9 | 35 s | Winter Nights: the hall full; the skald stands to begin the saga |
| 10 | 30 s | The player at the high table; hand-off to play |

`jarl_uneasy` overrides: shot 2: a few ships, half the harbour empty; shot 3: the letter is read and thrown in the
fire; nobody laughs; shot 9: the hall half full.

**Part 2: the vignette `L_epi_jarl`** (the hall, the yard and the harbour on Winter Nights)

| # | Who | Where | Key lines |
|---|---|---|---|
| 1 | Eydis | the high table | **EYDIS:** "*Never* a Saxon. I told Father. *(beat)* `{eydis_romance}` I'll marry you at Yule. Don't make a speech." |
| 2 | Sigtrygg (alive) | the chair of honour | **SIGTRYGG:** "A jarl at fifty-two. My son, a jarl. *(He coughs: a winter cough.)* Sit by me. I want to hear the skald get it wrong." |
| 3 | Hallbjorn the Skald | the hearth | ▶ choose what the saga calls the night of the siege (three kennings tied to `a4_route`: "the night the old men opened the door" / "the night of the shield-roof" / "the night the ram knocked") → the line appears in the final card |
| 4 | Leofrun (bond ≥ 3) or a Saxon fisherman | the yard | **LEOFRUN:** "The fishermen want to know if they're your people or your thralls. *(beat)* I told them I'd ask. I'm asking." ▶ "My people." / "Haldwick's people." / "Ask me after the harvest." |
| 5 | Wynstan | his desk | **WYNSTAN:** "*Ulfr Sigtryggsson, a Dane of uncommon wit.* I'm being generous in the second clause." |
| 6 | Cenwulf (alive) | the gate | **CENWULF:** "Serve you? Aye. I'll serve you. *(beat)* Grumbling's free." |
| 7 | (uneasy) a Kin captain who did not come | the harbour | **ASGEIR (or a ship-master):** "The Kin won't row for you, Ulfr. Not this year. *(beat)* Hold it yourself. If you can." |

**Part 3: saga cards** (11 cards)

| Character | Card text |
|---|---|
| Leofrun | `{bond ≥ 3}` "Leofrun stayed, the voice of the Saxon folk in a Danish hall. When they had something to say to the jarl, they said it to her." `{else}` "Leofrun went south to Wessex, and married, and sent no letters." (+ scar rider) |
| Eydis | "Eydis stood at the jarl's side for the rest of her life. `{eydis_romance}` She married him at Yule, and he did not make a speech." |
| Sigtrygg | `{alive}` "Sigtrygg the Grey sat at his son's right hand all that autumn. He died at the hearth at Haldwick the next winter, and they burned him in a ship below the cliffs." `{else}` shared death text |
| Wynstan | "Wynstan wrote the jarl's saga in Latin, out of spite. It is the only Latin saga in the world. It is very good." |
| Osric | shared |
| Hrolf | shared |
| Eadric | "King Eadric declared the jarldom of Haldwick treason against the Peace of Whitestone. He was a patient man. War came again, in time." |
| Beornoth | `{loyal}` "Beornoth went home to Wessex, swearing that the next time he saw his friend it would be across a shield-wall. He meant it, and was sorry." |
| Cenwulf | "Cenwulf served the jarl until he died, and grumbled every day of it, in Saxon, so the guards wouldn't understand." |
| 2 people you touched | 8.2 |
| **The hero** | "Ulfr Sigtryggsson ruled Haldwick as a Danish jarl, and his saga was sung in Jorvik while he was still alive to hear it. `{Hallbjorn's kenning}` They still sing of *{kenning}*." |

`jarl_uneasy` card overrides: **Eadric:** "King Eadric declared it treason, and waited. Haldwick had no host behind it.
He could afford to wait." **The hero:** "Ulfr held Haldwick by his own sword, with no Danish host behind him and no
king above him. It held. Every year someone came to test it, and every year it held."

**Part 4: the final image and line** (`cs_epi_jarl_final`, 60 s): the player on the south wall above the main
gate, where Osric stood with his cup on Midsummer Eve; longships in the bay; the raven banner over his head.

> **ULFR:** "Let the king come. Haldwick has been taken by a back door before. Nobody takes it through the front."
> `{IF a4_route in (siege, frontal, sea)}` *(after a beat, a grin)* "Well. Nobody else."

`jarl_uneasy` final line: **ULFR:** "No host behind me. No king above me. A hall, a sword and the sea. Let them
come one at a time."

### 8.6 The Kinslayer (`kinslayer`, the dark ending)

| Item | Value |
|---|---|
| **Unlock** (bible 7.2) | 2: `a3_sigtrygg_killed` **and** `a4_osric_fate = killed_by_you` **and** Folk ≤ −10 (and 1 did not match). Checked before the Wolf Alone, so the darker ending wins when both are true. |
| **Day of the vignette** | **Yule 884** at Haldwick: a cold hall, a few hired men, thralls who flinch |
| **Narrator** | Wynstan, reading the damning chronicle he left to write (if he was with you at the end of Act III); otherwise Father Ceolred, reading it from the pulpit of the minster at Jorvik |

**Part 1: `cs_epi_kinslayer` (300 s)**

| Shot | Length | Content |
|---|---|---|
| 1 | 30 s | Summer: the hall rebuilt by thralls under guard; nobody sings at the work. **WYNSTAN (V.O.):** "In the year 884 a man took Haldwick back from the men who had stolen it, and became one of them." |
| 2 | 30 s | The harbour village: doors shut as the lord rides past; a woman pulls a child indoors |
| 3 | 30 s | Eydis at the harbour mouth on her ship, standing off; she throws Sigtrygg's broken arrow-shaft into the sea toward Haldwick: the vengeance oath (bible). `{a4_eydis_let_pass}` "She remembered that you once walked past her and she let you. She did not forgive herself for it." `{6.12: never struck her shield}` "She remembered that you never struck her shield. It made her angrier." |
| 4 | 30 s | A Wessex rider reads a writ of outlawry at the gate; the gate does not open; the rider nails it to the door |
| 5 | 30 s | Cenwulf (alive) walking out through the main gate with a bundle on his back; he does not look back; the guards let him go |
| 6 | 30 s | Beornoth (if he came) on the neck road, riding south; he stops once, and doesn't turn round |
| 7 | 30 s | Leofrun: `{bond ≥ 3}` at the gate of a nunnery in Wessex, her hair cut; `{else}` in the yard, spitting on the ground at the player's feet before she leaves (the curse is in Part 2) |
| 8 | 30 s | Wynstan (if he was with you) at a desk in a cold cell, writing; then the narrator reads from what he wrote |
| 9 | 35 s | Yule night: the hall; a fire, too big; long tables with few people; hired Danes drinking quietly; thralls serving |
| 10 | 30 s | The player at the high table, alone in the middle of it; hand-off to play |

**Part 2: the vignette `L_epi_kinslayer`** (the hall at Yule; the yard; the gate)

| # | Who | Where | Key lines |
|---|---|---|---|
| 1 | A hired Danish captain (Thorkel Long-Arm if alive, as above; else a sell-sword) | the benches | "Silver's good. Hall's warm. *(He doesn't meet the player's eyes.)* Men don't talk much here, jarl. They don't like to." |
| 2 | A thrall girl with a jug | the high table | she flinches when he reaches past her for a cup; ▶ "Easy." / nothing / "Get out." (no values; only her face changes) |
| 3 | Tidburh (if alive) | the kitchen passage | she gives him bread, not cake: "No cakes this year, lord. *(beat)* Nobody felt like baking." |
| 4 | Leofrun's letter (bond ≥ 3) or **Leofrun's curse** (bond < 3) | the chapel | letter: "I am going where I can pray for you, because no one in Haldwick will." Curse (in the yard, before she left; replayed as a memory): **LEOFRUN:** "You were the boy who stole a cake and owned up to it. *(beat)* I hope you remember him every night. I hope it's the only thing you remember." |
| 5 | Eadwulf's grave | the chapel | no one speaks; the player may kneel (20 s); the candle gutters |
| 6 | The empty chair | the high table | the player sits at last; the hall's barks drop away to the fire |

**Part 3: saga cards** (10 cards)

| Character | Card text |
|---|---|
| Leofrun | `{bond ≥ 3}` "Leofrun took the veil at Wimborne and prayed for her brother every day of her life. She never wrote to him." `{else}` "Leofrun went south and cursed her brother's name in two kingdoms." |
| Eydis | "Eydis Sigtryggsdottir swore on her father's grave to burn Haldwick a third time. The skalds say she is still coming." |
| Sigtrygg | "Sigtrygg the Grey died in the fens by his foster-son's hand. The Kin do not say his foster-son's name." |
| Wynstan | `{with you in Act III}` "Wynstan left, and wrote a chronicle of the lord of Haldwick. It was read aloud in every minster in Wessex. It was not kind, and every word of it was true." `{else}` "A priest named Ceolred read the chronicle aloud in Jorvik. Nobody knew who wrote it." |
| Osric | shared (`killed_by_you`) |
| Hrolf | shared |
| Eadric | "King Eadric declared the lord of Haldwick an outlaw, and set a price on his head that went up every year." |
| Beornoth | `{came}` "Beornoth refused him to his face and rode home to Wessex. He never spoke of Haldwick again, even drunk." |
| Cenwulf | "Cenwulf walked out of the gate he had guarded for nearly forty years, and did not come back." |
| **The hero** | "He ruled Haldwick by fear. He sat where Osric had sat, at the high table, alone, and the hall was always quiet when he came in." |

**Part 4: the final image and line** (`cs_epi_kinslayer_final`, 60 s): the high table, the exact framing of
Osric at the Prologue's feast (`cs_pro_opening`, the close-up "who smiles at every guest") reversed: the
benches are empty, the fire too big. The player lifts his cup to nobody.

> **ULFR** *(or ALDRIC, by the Name band)*: "Smile. Everyone's watching."

*(No one is.)* Cut to black.

### 8.7 The Red Ground (`red_ground`, the tragic ending)

| Item | Value |
|---|---|
| **Unlock** (bible 7.2) | 1: `a4_fell_in_duel` (chose "Let the saga end here", 2.7) **or** (`a4_route = frontal` **and**, at the map-table snapshot `a4_muster_*`, no faction ≥ 75 **and** at least three < 10: he kills Hrolf and dies of his wounds at dawn, 7.10) |
| **Day of the vignette** | **Midsummer Day evening, 24 June 884**, and the next morning: the burial on the headland above the sea, beside the chapel |
| **Narrator** | Leofrun. **The vignette is played as Leofrun** (`PlayerController` swaps to `leofrun`: walk only, no combat) |
| **The stone** | the name by bible 7.4 (Name ≥ +3 "Aldric, son of Eadwulf"; ≤ −3 "Ulfr Sigtryggsson"; between with `bond.leofrun` ≥ 3 "Aldric, whom the Danes called Ulfr"; otherwise "Ulfr"); on the frontal path the dawn answer nudges Name by ±1 for the stone only (7.10, A4-10); stored as `a4_red_stone_name` |

**Part 1: `cs_epi_red` (300 s)**

| Shot | Length | Content |
|---|---|---|
| 1 | 30 s | The hall's shell smoking at noon. `{fell}` Beornoth (if present) or the player's men carrying the body out of the hall on a shield; `{frontal}` carrying it down from the wall (A4-26). **LEOFRUN (V.O.):** "My brother came home on Midsummer Eve. He stayed one night." |
| 2 | 30 s | Hrolf's body dragged out (`{fell}` with Eydis's spear in him, or the old men's) |
| 3 | 30 s | Cenwulf: `{fell}` laid beside the player in the hall, where he died beside him (bible); `{frontal}` found at the hall door, still against the post (A4-26) |
| 4 | 30 s | Osric's fate shown (the 2.7 rule on the fell path; the player's choice on the frontal path) |
| 5 | 30 s | Eydis (if alive and not at sea) with a mallet and chisel at a grey stone; `{a3_sigtrygg_killed}` she carves, on the back where only she will see it, her father's name |
| 6 | 30 s | Wynstan (if with you) writing the epitaph by candlelight; he crosses out three drafts |
| 7 | 30 s | A royal messenger (always: the King grants Haldwick to Leofrun) |
| 8 | 30 s | Sigtrygg (alive) arriving on a single ship at dusk, too late; he sits down on the grass |
| 9 | 30 s | Evening: the grave dug on the headland beside the chapel, above the sea |
| 10 | 30 s | Leofrun at the grave's edge; hand-off to play, as Leofrun |

**Part 2: the vignette `L_epi_red`** (played as Leofrun; the headland, the chapel, the yard)

| # | Who | Where | Key lines |
|---|---|---|---|
| 1 | Sigtrygg (alive) | the grave | **SIGTRYGG:** "I'll sit with him tonight. A day and a night. That's the custom." *(beat)* "He was the best thing I ever stole." |
| 2 | Eydis | the stone | **EYDIS:** "Read it." *(The stone's name is shown and read aloud by Leofrun.)* "You chose well. `{name is Ulfr*}` He'd have liked that. `{name is Aldric*}` He'd have argued. Then he'd have liked it." |
| 3 | Wynstan (if with you) | the chapel door | reads his epitaph (one sentence written for each stone name; e.g. "Here lies a man who was two men, and was a good one.") |
| 4 | Beornoth (if present) | the yard | **BEORNOTH:** "I carried him. He was heavier than he looked. *(beat)* I'll carry anything else you need, lady." |
| 5 | The old men (if any lived) | the gate | they kneel to Leofrun: **WULFSTAN (or the eldest alive):** "We swore to Eadwulf's children. *(beat)* You're the one that's left." |
| 6 | The grave | the headland | Leofrun alone; the white-dog memory: a dog's bark carried on the wind, or nothing; she puts their mother's brooch (`mother_brooch`, if the player had it) on the stone |

**Part 3: saga cards** (10 cards)

| Character | Card text |
|---|---|
| Leofrun | "Leofrun ruled Haldwick as its lady for forty years, by the King's grant. She buried her brother under the name she chose, and visited him every Midsummer." |
| Eydis | "Eydis carved the stone, and sailed home, and named her first son after him." |
| Sigtrygg | `{alive}` "Sigtrygg sat by the grave for a day and a night, then sailed home to the Ouse, and did not speak for a month." `{else}` shared death text |
| Wynstan | "Wynstan wrote the epitaph. It is one sentence. He said it was the hardest thing he ever wrote." |
| Osric | shared |
| Hrolf | `{fell, a4_eydis_together}` "Hrolf Bone-Breaker outlived the man who came for him by the time it takes to draw a breath. Eydis saw to that." `{fell, oath ≥ 1}` "...the old men of Haldwick saw to that." `{else}` shared |
| Eadric | "King Eadric granted Haldwick to Leofrun, daughter of Eadwulf, and wrote her a letter in his own hand, which kings do not do." |
| Beornoth | "Beornoth carried his friend's body out, and went home, and drank his health every Midsummer for the rest of his life." |
| Cenwulf | `{fell}` "Cenwulf died in the hall beside the boy he taught to hold a sword." `{frontal}` "Cenwulf held the hall door. He was found there in the morning, still standing against the post." |
| **The hero** | "{stone name}. He came home to Haldwick after sixteen years, and died in his father's hall, and is buried on the headland above the sea." |

**Part 4: the final image and line** (`cs_epi_red_final`, 60 s): morning; the grave on the headland; the stone
with the name; Leofrun standing beside it; the sea.

> **LEOFRUN:** "He came home. That's the whole of it."

### 8.8 The Wolf Alone (`wolf_alone`)

| Item | Value |
|---|---|
| **Unlock** (bible 7.2) | 4: Kin ≤ −10 **and** Crown ≤ 9 **and not** `a4_final_both` (and 1–3 did not match) |
| **Day of the vignette** | **Lammas, 1 August 884**: the harbour at Haldwick on the morning he sails west |
| **Narrator** | Eydis (bond ≥ 3 and sailing with you) or Cenwulf (who stays) |
| **Who sails with him** | "his loyal misfits": the *Sea-Wolf*'s crew and the fen-camp outcasts (`a3_camp_strength` × 5 men), plus any of: Thrand (alive), Wulfmaer, Cola, Kolbeinn (alive, if Kin still lets him go: always on this ending, he goes anyway), Wynstan (bible: "sails west as your chronicler"), Eydis (bond ≥ 3) |

**Part 1: `cs_epi_wolf` (300 s)**

| Shot | Length | Content |
|---|---|---|
| 1 | 30 s | The hall's shell; the player alone in it the day after Midsummer. **EYDIS (V.O.)** or **CENWULF (V.O.):** "Nobody wanted him. Not the Danes, not the King. He won his father's hall and found out it didn't want him either." |
| 2 | 30 s | A Wessex rider: King Eadric rejects his claim; the letter read on the steps |
| 3 | 30 s | A Kin rider: the Kin will not have him on the Ouse; a split arrow left on the step |
| 4 | 30 s | The player in the chapel, kneeling at Eadwulf's grave; then he takes off the boar ring or the charter and lays it on the grave |
| 5 | 30 s | The yard: he calls the people of Haldwick together and gives the hall to Leofrun (the oath-taking in miniature) |
| 6 | 30 s | Beornoth (if he came) sent home; he goes, cursing ("You great stubborn — I'll — oh, *go then*!") |
| 7 | 30 s | Summer: the *Sea-Wolf* refitted at the slip; the misfits loading barrels |
| 8 | 30 s | Sigtrygg (alive), on the Ouse, far away, looking at the sea; he does not know where his son has gone |
| 9 | 30 s | Lammas morning: loaf-mass bread blessed at the chapel; the harbour |
| 10 | 30 s | The player on the harbour steps; hand-off to play |

**Part 2: the vignette `L_epi_wolf`** (the harbour village and the sea stair, Lammas morning)

| # | Who | Where | Key lines |
|---|---|---|---|
| 1 | Leofrun | the top of the sea stair | **LEOFRUN:** "You gave me Haldwick. *(beat)* You didn't ask if I wanted it." **PLAYER:** "Do you?" **LEOFRUN:** "...Yes. Isn't that awful?" |
| 2 | Cenwulf (alive) | the harbour gate | **CENWULF:** "I'm staying, lad. Someone's got to check her door." *(He grips the player's scarred hand.)* "Sharp end toward the other fellow." |
| 3 | Eydis (bond ≥ 3) | the *Sea-Wolf*'s prow | **EYDIS:** "The Kin threw you out. *(beat)* They threw me out for saying so. West, then. I've always wanted to see if the world ends." |
| 4 | Wynstan | the deck, with his satchel | **WYNSTAN:** "Somebody has to write it down. And there might be heathens in the west who need annoying." |
| 5 | The misfits (Thrand / Kolbeinn / Wulfmaer / Cola: first two alive) | the oars | one line each: e.g. **KOLBEINN:** "West! Is it the stupid way?" **PLAYER:** "It's the only way." **KOLBEINN:** "Ha!" |
| 6 | Gytha, or the harbour children | the slip | a Lammas loaf for the voyage |

**Part 3: saga cards** (11 cards)

| Character | Card text |
|---|---|
| Leofrun | "Leofrun ruled Haldwick as its lady. She kept a lamp burning in the west window for twenty years, though she told everyone it was for the fishermen." |
| Eydis | `{bond ≥ 3}` "Eydis sailed west with him, and was never sorry, and said so often." `{else}` "Eydis stayed with the Kin, and did not speak of him, and watched the west." |
| Sigtrygg | `{alive}` "Sigtrygg stayed on the Ouse. He never saw his foster-son again. He asked every ship that came from the west." `{else}` shared |
| Wynstan | "Wynstan sailed west as his chronicler. The chronicle ends in the middle of a sentence, on an island with no name." |
| Osric | shared |
| Hrolf | shared |
| Eadric | "King Eadric rejected the claim and granted nothing. Haldwick passed to Leofrun anyway; he let it, which was as close as he came to an apology." |
| Beornoth | `{came}` "Beornoth went home, cursing, and cursed for a year. Then he started telling the story at feasts, and stopped cursing." |
| Cenwulf | "Cenwulf stayed, and served Leofrun, and tested the bar at dusk." |
| 2 people you touched | 8.2 (the misfits on the ship take priority) |
| **The hero** | "He sailed west from Haldwick with the men nobody else wanted, and was not seen again in England. In the islands of the west there is a story of a man with a scarred hand and two names who would answer to neither." |

**Part 4: the final image and line** (`cs_epi_wolf_final`, 60 s): the *Sea-Wolf* from high above, small on
a wide grey sea, heading into the sun's path; Haldwick behind on its rock.

> **ULFR / ALDRIC** *(at the steering oar; the player's last answer was whatever it was)*: "Somewhere nobody's ever
> heard of either of my names."

### 8.9 Achievements, credits and after the credits

| Achievement | Condition |
|---|---|
| *Haldwick Toasts Its Own* | finish with `lord` or `lord_uneasy` |
| *Raven Over the Rock* | finish with `jarl` or `jarl_uneasy` |
| *Two Bloods, One Hall* | finish with `hall` |
| *The Whale-Road West* | finish with `wolf_alone` |
| *Everyone's Watching* | finish with `kinslayer` |
| *The Red Ground* | finish with `red_ground` |
| *The Old Oath* | see the Oath of Haldwick (`a4_oath_scene`) |
| *Not One Fell* | take the postern with 5 Oath-Tokens and no horn blown |
| *Every Way In* | finish Ch 15 on all six routes (across any saves) |
| *Hrolf's-Bane* | let Eydis strike the final blow |
| *Silver Tongue* | a `great` parley |
| *The Stupid Way* | finish the frontal route with Kolbeinn alive (needs Kin ≥ 10 and a strong wall) |
| *The Bishop's Cake* | eat Tidburh's honey cake in the burning hall |

**Credits** roll over the ending's last image (2 min, not counted in the 20). **After the credits**, the game
offers "Return to the eve of Midsummer" (the automatic save made at the Ch 14 map table, before the point of
no return) so the player can choose another route and see another ending without replaying the hub.

---

## 9. Act IV side content: SQ19–SQ21 and activities D1–D3

All Act IV side content opens on the Northumbria road (section 3) and closes at the war council (Ch 14 beat
5: the point of no return lists what is unfinished). Travel is counted **inside each quest's E minutes from
the nearest point of the Street or the camp**, because most players take each quest as a detour on the ride
north (3.4 lists full camp-to-site times for players who come back later; the ferry becomes a fast-travel
node after SQ19 B).

| Content | Budget (min) | Type mix (budget) | Take-up | Typical |
|---|---|---|---|---|
| SQ19 The Old Oaths | 28 | E 8, C 6, D 9, K 3, I 2 | 80% | 22 |
| SQ20 Ships for Silver | 12 | E 2, C 2, D 6, K 1, I 1 | 60% | 7 |
| SQ21 Hrolf's Thrall | 11 | E 2, C 4, S 1, D 3, K 1 | 60% | 7 |
| D1 Campfire conversations | 8 | D 7, K 1 | 60% | 5 |
| D2 Hrolf's outposts | 8 | E 2, C 5, S 1 | 40% | 3 |
| D3 Eadwulf's rune-stone | 4 | E 2, I 1, D 1 | 40% | 2 |
| **Total** | **71** | | | **46** |

### 9.1 SQ19 The Old Oaths (`sq_oaths`, 28 min)

**Hook:** Cenwulf (if `ch3_asked_men`, he named them in Ch 3) or Wulfstan at the camp: "Your father had men
who are still alive. Old, and scattered, and owed an oath. Find them." Three retainers, ~8 minutes each, any
order, then a 4-minute reunion. Each found retainer is an **Oath-Token** (story bible 4.4) and `Folk +2` (bible C15).

**Part A: Ecca and Ebba at Twin Oaks** (`sq_oaths_twins`; 8 min)

| # | Beat | Type | Min | What happens | Assumptions |
|---|---|---|---|---|---|
| A1 | The detour | E 1 | 1 | from the Tees crossing 0.6 km upstream to Twin Oaks (the road event 3 survivor marks it) | 600 m ÷ 9 m/s ≈ 67 s |
| A2 | The twins (`dlg_sq19_twins`) | D 2.5 | 2.5 | two identical old men with one crook between them; suspicious; they will not believe he is Eadwulf's son until he shows the **scar** (`scar_given`): Ecca: "Cenwulf's lesson. He gave me one too." (He shows the same white line on his palm.) They swear only if he gets their flock back from Hrolf's foragers | ~330 words incl. one choice ≈ 2.5 min |
| A3 | Track the flock | I 1 | 1 | three clues from the farm to the moor fold (wool on gorse, a dropped forager's knife, hoof and sheep prints mixed) with `InvestigationSystem` | 3 clues × 20 s |
| A4 | The drovers (`enc_sq19_drovers`) | C 2 | 2 | 4 Danish foragers at the fold (3 `raider`, 1 `danish_bowman`); spare or kill | small skirmish 1.6 × 1.25 = 2 |
| A5 | Herd them home | E 1 | 1 | herd 30 sheep 400 m on horseback (`HerdController`: the flock follows the horse; a dog would help; there is no dog: Ebba whistles); the stolen sheep from the Tees stockade pen join if the player freed them in Ch 14 | 400 m at trot 5 m/s ≈ 80 s with corrections |
| A6 | The oath (`cs_sq19_twins`) | K 0.5 | 0.5 | the twins kneel at the two oaks (Ecca helps Ebba). **EBBA:** "We'll come. *(beat)* We'll bring a sheep." | 30 s |
| | **Part A** | E 2, D 2.5, I 1, C 2, K 0.5 | **8** | | |

**Part B: Beorhtel at the Wear-mouth ferry** (`sq_oaths_beorhtel`; 8 min)

| # | Beat | Type | Min | What happens | Assumptions |
|---|---|---|---|---|---|
| B1 | The detour | E 1.5 | 1.5 | from Burnt Mill ford down the Wear 0.9 km to the ferry | 900 m ÷ 9 ≈ 100 s |
| B2 | The seized ferry (`enc_sq19_ferry`) | C 2 | 2 | 4 Danes of Hrolf's have taken the ferry raft and are charging silver to cross; Beorhtel tied to his own hut's stilts | small skirmish 1.6 × 1.25 = 2 |
| B3 | Beorhtel (`dlg_sq19_beorhtel`) | D 3 | 3 | an old ferryman with a ferry-hat; he wants proof (the scar) and **his favour**: "Take her across. Once. With me at the rope. I want to feel her move under me before I die." | ~400 words with one choice ≈ 3 min |
| B4 | The crossing | E 0.5 | 0.5 | work the ferry rope across the Wear together (a rhythm interact: pull on the swell) | 60 m at ~2 m/s |
| B5 | Eadwulf's mail (`cs_sq19_mail`) | K 1 | 1 | in the hut, Beorhtel unwraps a long bundle of fleeces: **the Lord's mail** (A4-20), Eadwulf's own, kept oiled for sixteen years. **BEORHTEL:** "He left it at my hut the night before the feast to have the rings mended. *(beat)* I mended them." The ferry becomes a fast-travel node | 60 s |
| | **Part B** | E 2, C 2, D 3, K 1 | **8** | | |

**Part C: Wulfgar the Ox in Haldwick village** (`sq_oaths_wulfgar`; 8 min)

| # | Beat | Type | Min | What happens | Assumptions |
|---|---|---|---|---|---|
| C1 | Down to the village | E 1.5 | 1.5 | from the camp 1.2 km to the village edge at a trot (cautious; Osric's riders, road event 6) | 1,200 m at mixed canter and trot ≈ 90 s |
| C2 | The village gate bluff | D 0.5 | 0.5 | Osric's two watchmen at the village gate; a bluff ("a smith's customer from the Tyne") or a bribe (10 silver); auto-success if `a4_tees_guides = spared` (Beorn the guide waves you through) | ~60 words |
| C3 | The village | E 1 | 1 | walk the lanes (Gytha's house, the smoke-houses, the jetty: a scouting look at the Corpse-Gull and the harbour gate, which marks them on the Ch 14 map table) to the smithy | 150 m at walk with 3 look-ats |
| C4 | The forge (`enc_sq19_forge`) | C 2 | 2 | 3 of Osric's men are in the forge ordering Wulfgar to make arrowheads; they recognise the scar or the player's face (scripted); fight in a forge (environmental: the quench barrel, the hot iron) | small skirmish 1.6 × 1.25 = 2 |
| C5 | Wulfgar (`dlg_sq19_wulfgar`) | D 1.5 | 1.5 | **WULFGAR:** *(slow, deep)* "Eadwulf's boy. *(He looks at the scar.)* Cenwulf's lesson." He swears; with `sq_letters_agent` he carries Leofrun's message: "She knows. She says: the gate watch drinks at Midsummer." | ~200 words |
| C6 | The sword under the anvil stone | I 1 | 1 | the anvil's stone base has to be shifted: find the iron bar, the right lever point (3 tries), lift with Wulfgar | 3 × 20 s |
| C7 | **Haldwick** (`cs_sq19_sword`) | K 0.5 | 0.5 | Eadwulf's sword wrapped in waxed linen; `a4_haldwick_sword`; item `haldwick_sword` (+25% damage against Osric's men, combat doc) | 30 s |
| | **Part C** | E 2.5, D 2, C 2, I 1, K 0.5 | **8** | | |

**Part D: the reunion at the camp** (`sq_oaths_reunion_done`; 4 min; after at least 2 retainers found)

| # | Beat | Type | Min | What happens | Assumptions |
|---|---|---|---|---|---|
| D1 | Gathering | E 1.5 | 1.5 | the old men arrive at the camp at dusk by ferry, cart and on foot; the player walks out to meet each | 3 arrivals × 30 s |
| D2 | The old men's fire (`dlg_sq19_reunion`) | D 1.5 | 1.5 | Cenwulf (if present) counts them; they remember Eadwulf's last feast; each tells one story about him (one of them is about Osric: "He used to count the spoons after a feast.") | ~200 words |
| D3 | The oath sworn (`cs_sq19_oath`) | K 1 | 1 | a rehearsal of the Oath of Haldwick (7.10), unfinished: "We'll say the rest when we're inside." | 60 s |
| | **Part D** | E 1.5, D 1.5, K 1 | **4** | | |

**SQ19 total:** E 8 (2 + 2 + 2.5 + 1.5), C 6, D 9 (2.5 + 3 + 2 + 1.5), K 3 (0.5 + 1 + 0.5 + 1), I 2 = **28**. ✓

**Reactivity:** `scar_given` (the twins and Beorhtel need the scar; without it they ask for a Haldwick memory
instead, using `memories` ≥ 3); `ch3_asked_men` (Cenwulf names them); `sq_letters_agent` (Leofrun's message);
`a4_tees_guides` (the village bluff); the freed Tees sheep join the flock; `cenwulf_sold` (Cenwulf is not at
the reunion unless found in SQ20).

### 9.2 SQ20 Ships for Silver (`sq_ships`, 12 min)

**Hook:** from the moor crest the player sees a Frisian cog in the Tyne mouth; Asgeir: "Frisians. They'd sell
their mothers' teeth. They'll sell us ships." **Place:** `frisa_wic` (3.3). Radbod is the Frisian trader of the
Prologue who took a penny from Osric (`pro_took_osric_penny` was the player taking the penny; Radbod was
there).

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | To Frisa-wic | E 2 | 2 | ride to the Tyne bridge (road event 5), then walk the strand among the booths to the *Golden Hen*; with the Ch 3 tally card *Folkmar – Frisa-wic* (act1 change 22) Ulfr knows Folkmar's booth by its sign. The quest ends at the *Golden Hen*; home is a fast-travel cut (0) | `RideController`, `PlayerController` | fast travel to the Tyne bridge node, then 0.7 km canter ≈ 80 s + 40 s on foot |
| 2 | Radbod (`dlg_sq20_radbod`) | D 2 | 2 | **RADBOD:** "I know your face. *(beat)* No, I know your uncle's face in your face. He gave a penny to a boy at a feast, long ago. `{pro_took_osric_penny}` You took it. I remember: you bit it." Hrolf has already offered 200 silver for Radbod to stay away from Haldwick | `DialogueRunner` | ~280 words |
| 3 | The manifest | I 1 | 1 | read Radbod's manifest and tally (3 clues): what Hrolf offered, what the cogs carry, and a line that does not add up (thralls listed as "wool") | `InvestigationSystem` | 3 clues × 20 s |
| 4 | The deal | D 1 | 1 | **outbid** (120 silver: `sq_ships_outbid`; world-and-hubs 3.4 economy) or **blackmail** with the "wool" line (`sq_ships_blackmail`: `Folk +10`; Radbod: "You are a hard man for a boy who bit a penny.") | `DialogueRunner` | ~100 words + 30 s key choice |
| 5 | Folkmar's men (`enc_sq20_pen`) | C 2 | 2 | the "wool" is a slave pen behind Folkmar's booth (the slaver of Ch 3); Folkmar's 4 guards fight; Folkmar runs (or, with `ch3_folkmar_debt` unpaid, stays to bargain and is knocked down) | `CombatDirector` | small skirmish 1.6 × 1.25 = 2 |
| 6 | The pen | D 2 | 2 | **If `cenwulf_sold`:** Cenwulf is in the pen, thin and furious (`sq_ships_cenwulf_found`, an Oath-Token; he "never fully trusts you": `trust.cenwulf` max 3). **CENWULF:** "You sold me, lad. *(beat)* And you came back. I'll take the second one and think about the first." **Otherwise:** free the 8 thralls (`sq_ships_thralls_freed`: `Folk +5`, `Army −3`) | `DialogueRunner` | ~260 words |
| 7 | The watcher | D 1 | 1 | who stays aboard Radbod's ship until Midsummer: Asgeir, Beornoth or Cenwulf (`sq_ships_watcher`); or nobody. A4-18: **betrayal happens only on the blackmail route and only if no watcher is left** (`sq_ships_betrayed`) | `DialogueRunner` | ~80 words + 30 s choice |
| 8 | The cogs sail (`cs_sq20_sail`) | K 1 | 1 | two cogs and the *Golden Hen* round the headland toward the camp's cove; the sea route is now open (A4-4) | `CutscenePlayer` | 60 s |
| | **Total** | E 2, C 2, D 6, K 1, I 1 | **12** | | | ✓ |

### 9.3 SQ21 Hrolf's Thrall (`sq_runaway`, 11 min)

**Hook:** the camp's second night (Ch 14 hub): horns and dogs below Haldwick. **Person:** Cola
(`cola_runaway`, 17), a thrall from Haldwick's stables who ran when Hrolf's men beat him for a lame horse.

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | Toward the dogs | E 1 | 1 | down from the camp to the gorse below the neck (400 m) at night | `PlayerController` | 400 m at jog 3.5 m/s ≈ 2 min, cut by starting at the camp's edge marker; ≈ 1 min |
| 2 | Find Cola | S 1 | 1 | reach the boy in the gorse before the hounds do (2 hounds' scent cones sweep the slope) | `StealthDirector` | 60 m at crouch + waits |
| 3 | Cola (`dlg_sq21_cola`) | D 1.5 | 1.5 | he knows the burh: the solar's wall-walk door that Osric uses to look at the sea; the goat-track in the ravine; the garrison's habits. **COLA:** "Don't send me back. *(beat)* I'll tell you everything. I'll draw it." | `DialogueRunner` | ~210 words |
| 4 | The choice | D 0.5 | 0.5 | **Protect him** (`sq_runaway_protected`: `Folk +10`) / **use him as bait** to draw the hunters into an ambush (`sq_runaway_bait`: `Army +5`, `Folk −20`; Cola dies) | `DialogueRunner` | 30 s key choice |
| 5 | Hallkel's hunters (`enc_sq21_hunters`) | C 4 | 4 | **Protect:** 2 waves (3 `raider` + 1 `war_hound`; then **Hallkel the Houndsman** with 2 hounds and 2 raiders) while Cola hides behind you. **Bait:** the same fight as an ambush from cover (first wave surprised, −1 enemy), but Cola is run down in the opening seconds | `CombatDirector` | large skirmish 3.2 × 1.25 = 4 |
| 6 | Back to camp | E 1 | 1 | carry or walk Cola back (protect), or walk back alone (bait) | `PlayerController` | 400 m uphill at walk, cut by a fade at the camp edge |
| 7 | Cola's map / Cola's death (`cs_sq21_map` / `cs_sq21_bait`) | K 1 | 1 | **Protect:** Cola draws the solar, the wall-walk door and the goat-track in charcoal on a board; Wulfstan adds it to the driftwood model. **Bait:** the boy in the heather; Wynstan (or Asgeir) closes his eyes | `CutscenePlayer` | 60 s |
| 8 | Aftermath | D 1 | 1 | **Protect:** Cola asks for a job ("I'm good with horses. Not lame ones."). **Bait:** Wynstan: "Was it worth it?" ▶ "Yes." / "No." / silence (no values; Wynstan's line in the Epilogue changes) | `DialogueRunner` | ~140 words |
| | **Total** | E 2, C 4, S 1, D 3, K 1 | **11** | | | ✓ |

**Effects in Ch 15 and 16 (protect):** one patrol removed on every route (2.1: on the postern it is the
ravine's goat-track that skips patrol 2, 6.5.1); the solar's wall-walk door (2.5); on siege and frontal routes, Cola names the rotten section of the south wall (the ram needs 5 hits
instead of 6: about −20 s, balanced by the cap in 2.2). **Bait:** no map; Army +5. Cola appears as a "person you
touched" in the Lord and Hall endings (8.2).

### 9.4 D1 Campfire conversations (11 min; D 10, K 1)

Ten fires in the camp (fires 8–10 added in audit pass 2, F2, to carry lines cut from Acts II–III), each a 1-minute conversation (~130 words + one small choice of 10 s) with a
companion or a group. Available from the camp's arrival until the council (the two "night before" talks in Ch
14 beat 6 are separate and always available). Each sets `a4_fire_<who>` and gives the listed reward.

| Fire | Who | Topic and key line | Choice | Reward |
|---|---|---|---|---|
| 1 | Eydis (`a4_fire_eydis`) | her brother at Ashby: "He was a fool and he was brave and Hrolf left him to die. I'm not going to cry about it in front of Danes." | "Cry in front of me." / let it be | `bond.eydis +1` |
| 2 | Wynstan (`a4_fire_wynstan`) | the satchel of pages; what he will do after: "If I live, I'd like a small church with a large library. If I don't, I'd like a large church with a small sermon." | "You'll live." / "Write the sermon now." | `trust.wynstan +1` |
| 3 | Beornoth (`a4_fire_beornoth`) | he lost men at Ashby by name (Act II); he says them again, slowly | listen / drink with him | `Crown +2` |
| 4 | Cenwulf (`a4_fire_cenwulf`) | the night of the fall: "I checked the bar at dusk. It was down. *(beat)* I've checked every bar since twice." | "It wasn't your fault." / "I know." | `trust.cenwulf +1` |
| 5 | Sigtrygg (`a4_fire_sigtrygg`, if present) | the boy he carried out of the hall; the saga of Arnor Foster-Son (winter hub callback) | "Tell me the end." / "I know the end." | `bond.sigtrygg +1` (counts for A4-8) |
| 6 | Asgeir and Kolbeinn (`a4_fire_asgeir`) | Kolbeinn's first real battle; Asgeir's knee; a bet on who kills more | bet / don't | Kin +2 |
| 7 | The misfits (`a4_fire_misfits`) | the fen-camp outcasts (`a3_camp_strength`) and the *Sea-Wolf* crew sing a bad song about the player | join in / listen | Morale +5 in Ch 15's first wall (any route) |
| 8 | Hild (if `a2_hild_spared` and Eydis is with you) / a Kin rider | Brueford from the other side of the farmstead fence: "I told her it was you. She said I was drunk. I was, a bit." | "You warned her. Good." / say nothing | `bond.eydis +1` if Hild was spared |
| 9 | Tidwine the groom (if `a2_ring_how = bribe`) / Bassa (if he fled north) / a Haldwick carter | what Haldwick's stables say about Osric this spring: he sleeps in his boots | ask about the solar / about the stables | one Ch 15 bark changes |
| 10 | Mildgyth's cousin (if `a3_fen_archers`) / Cudda | the fens after the Peace; whether the borrowed boats came home | — | `Folk +2` if `a3_boats_returned` |
| K | `cs_ch14_campfire_song` (60 s) | after the fourth fire done: the whole camp sings, Danes and Saxons in turn, one verse each | — | — |

Assumptions: 10 × 1 min D (130 words ≈ 52 s + 10 s choice) + one 60 s cutscene = 11 min. (side-content.md 10.1 lists the same talks by substitute order.)

### 9.5 D2 Hrolf's outposts (8 min; E 2, C 5, S 1)

| Outpost | Place | Enemies | Play | Minutes | Effect in Ch 15 |
|---|---|---|---|---|---|
| #1 Barrow Watch (`a4_outpost_1`) | `barrow_watch`, a Bronze Age barrow on leg A's skyline; the horse-skull pole | 3 `raider` + 1 `danish_bowman` | stealth approach up the barrow's ditch (S 1), then fight or take them one by one (C 2.5) | E 1 (detour 0.5 km ≈ 1 min), S 1, C 2.5 = 4.5 | one wall archer group removed on every route (2.1; on stealth routes they are a pair of wall sentries) |
| #2 Gallow Law beacon (`a4_outpost_2`) | `gallow_law`, the beacon cage on the hill | 4 `raider` (one tries to light the beacon: kill him or kick the fire-pot over within 10 s) | fight (C 2.5) | E 1 (detour from leg B ≈ 1 min), C 2.5 = 3.5 | one wall archer group removed (2.1); **if not cleared:** the beacon warns Haldwick on Midsummer Eve: +2 sentries on stealth routes, +1 small wave on loud routes |
| | | | | **8** | each cleared: `Folk +2` (villagers stop paying the beacon-men) |

Assumptions: each fight is a small/medium skirmish (2.0 min first try × 1.25 = 2.5); detours of ~0.5 km at canter
plus the climb.

### 9.6 D3 Eadwulf's rune-stone (4 min; E 2, I 1, D 1)

Hallvard the Carver (existing id) is cutting stones on the Street at the Wending Stone. If the player tells him
whose son he is, he offers to carve a memorial for Eadwulf ("A Saxon lord on a Danish stone. That'll start
arguments for a hundred years. I like it.").

| # | Beat | Type | Min | What happens | Assumptions |
|---|---|---|---|---|---|
| 1 | Hallvard (`dlg_d3_hallvard`) | D 0.5 | 0.5 | the offer | ~70 words |
| 2 | Gather the words | E 2 | 2 | six phrase fragments can be found at nearby places on the Street (the wayside cross of road event 2, the Tees stockade's burned post, Burnt Mill, the old men's stories if met, the milestone, the moor crest view): each is a 5 s interact and a line of memory | 6 places within 300 m of the road, 3 needed; ~40 s each including riding |
| 3 | Choose three | I 1 | 1 | pick 3 of 6 in order: "who held the gate" · "who fed every guest at Winterfylleth" · "struck down by a brother's silver" · "whose son came home" · "sixteen winters remembered" · "Saxon born, friend to some Danes" (`a4_runestone_text`) | 6 cards × 10 s |
| 4 | Hallvard reads it back | D 0.5 | 0.5 | in Norse, then in English: "Aldric raised this stone for Eadwulf his father, {1}, {2}, {3}." (with Name ≤ −3: "Ulfr raised this stone...") `a4_runestone_done` | ~40 words |
| | **Total** | E 2, I 1, D 1 | **4** | | ✓ |

The stone appears outside Haldwick's gate in the Lord and Hall endings (8.3 shot 2, 8.4 shot 5).

---

## 10. Branch timing check

Pass mark: every branch of a chapter is within **± 2 minutes** of its target (Ch 15: 35 ± 2 on every route).
"Δ" is the change from the base beat sheet; the assumption column says why.

### 10.1 Chapter 14 (target 22)

| Branch | Δ | Total | Assumption |
|---|---|---|---|
| base | 0 | 22 | 5.4 |
| Folk ≥ 40: the deer ford flank at the Tees | 0 | 22 | wave 1 becomes a stealthy opening of the same length |
| Army ≥ 40: two raiders throw down axes | −0.3 | 21.7 | 2 fewer enemies; the surrender barks fill 10 s |
| Blood-Enemy faction: assassins at the fires | +1 | 23 | 1.9 min fight replaces ~1 min of the camp walk |
| Postern reveal with Cenwulf vs. greyed token | ±0.2 | 21.8–22.2 | 4 versions of ~30–60 words |

### 10.2 Chapter 15 (target 35 ± 2, every route)

| Route | Base | Branches that change length | Range |
|---|---|---|---|
| Postern | 35 | go loud (0.8 × remaining stealth as combat at 1.25, + 50 s of cutscene and charge: −1 to +1); Cynewald absent (Cenwulf's extra lines fill: 0); retainer falls (inside beat 11: 0); Eydis let-pass refused (the duel replaces 2 min of remaining stealth and triggers loud: +0.1); support events (each removal −20 s, each look-at +20–30 s: ±0.5) | **34–36.1** |
| Sea-cave | 35 | early detection in the store (stealth becomes the fight: −0.5); east-yard alarm (+1 wave in the gate hold: +0.8); swim through the drowned arch (−0.3); events (±0.5) | **34.2–36.3** |
| Sea assault | 35 | Eydis duel (+0.1); `evt_harbour_rising` (−1 on the stair, +1 in the lower yard: 0); `evt_radbod_turns` (0: thinner wall, same Push Bar); Kin Sworn (stronger wall: −0.5); events (±0.5) | **34–35.6** |
| Full siege | 35 | Ceolberht spared (−1 wall phase, +1 min yard melee: 0); Cola's rotten wall (−0.3); Eydis duel replaces ladder section 1 (+0.1); Crown Sworn second wall (−0.5); events (±0.5) | **33.7–35.6** |
| Parley | 35 | `poor` (+0.5); `great` (door wave 1 smaller: −0.4); Honeyed Words fifth card (+0.3 reading); Peace-Weaver double answer (+0.5); events (±0.5) | **34.1–36.8** |
| Frontal | 35 | Red Ground variant (0: scripted Push Bar); Eydis duel (+0.1); Kin Sworn (−0.5); events (±0.5) | **34–35.6** |

**Share-weighted Ch 15** (shares 25 / 15 / 15 / 20 / 10 / 15): E 2.75, C 9.85, S 5.7, W 6.6, D 3.8, K 5.25,
I 1.05 = **35.0**.

### 10.3 Chapter 16 (target 28)

| Branch | Δ | Total | Assumption |
|---|---|---|---|
| base (Together or solo) | 0 | 28 | Together adds +30% boss health and draws attention: same length by design (2.6) |
| no Eydis (taunt choice instead of "Together?") | 0 | 28 | same word count |
| `a4_parley_result = great` (Hrolf alone) | −0.3 | 27.7 | no hirdmen in phase 2 |
| standoff variant B with weak proofs | +0.5 | 28.5 | each weak proof +15 s, two at most before a hint |
| standoff `chase` | +0.3 | 28.3 | 20 s chase |
| Oath of Haldwick (`oath` = 5) | +0.7 | 28.7 | 40 s scene |
| Red Ground dawn (frontal) | 0 | 28 | the same 3 minutes |
| `a4_fell_in_duel` | **exempt** | 7–16 | the player chose to end the saga (7.11); padding would cheapen it |

### 10.4 Epilogue (target 20)

| Branch | Δ | Total | Assumption |
|---|---|---|---|
| any ending | 0 | 20 | fixed four-part structure (8.1); each card lasts as long as its narration (~20 s); with 10 cards the montage is ~200 s, 40 s under, which is within the ±10% chapter tolerance |
| fewer than 6 named talks available (dead or absent people) | 0 | 20 | generic talks (Gytha, a fisherman, a Kin rider, a thrall, Tidburh) fill the vignette to 6 |
| skip-friendly | — | — | cutscenes can be skipped after first viewing; the budget counts first viewing |

---

## 11. Minute summary against the budget

### 11.1 Critical path (every player)

| Part | Target | This document | E | C | S | W | D | K | I |
|---|---|---|---|---|---|---|---|---|---|
| Ch 14 The Road North | 22 | **22** | 8 | 4 | — | — | 6 | 3 | 1 |
| Ch 15 The Siege of Haldwick (share-weighted) | 35 | **35** | 2.75 | 9.85 | 5.7 | 6.6 | 3.8 | 5.25 | 1.05 |
| Ch 16 Blood Price | 28 | **28** | 2 | 10 | — | — | 7 | 7 | 2 |
| Epilogue (any ending) | 20 | **20** | 4 | — | — | — | 6 | 10 | — |
| **Act IV + Epilogue** | **105** | **105** | 16.75 | 23.85 | 5.7 | 6.6 | 22.8 | 25.25 | 4.05 |

Cutscenes are 24% of the act (25 of 105 minutes): higher than earlier acts (about 15%) because the act holds
the game's resolution and six endings. Without the Epilogue, Ch 14–16 are 15% cutscene (15.25 of 85).

### 11.2 Optional (Act IV hub)

| Content | All | Typical | Section |
|---|---|---|---|
| SQ19 The Old Oaths | 28 | 22 | 9.1 |
| SQ20 Ships for Silver | 12 | 7 | 9.2 |
| SQ21 Hrolf's Thrall | 11 | 7 | 9.3 |
| D1 Campfire conversations | 11 | 7 | 9.4 |
| D2 Hrolf's outposts | 8 | 3 | 9.5 |
| D3 Eadwulf's rune-stone | 4 | 2 | 9.6 |
| **Optional total** | **74** | **48** | |

### 11.3 What Act IV adds to the game's hours

| Measure | Act IV + Epilogue | Whole game (playtime-budget.md) |
|---|---|---|
| Critical path | 105 min (1 h 45) | 482 min (8.0 h) |
| Typical (critical + optional by take-up) | 153 min (2 h 33) | about 757 min (12.6 h) |
| Completionist (one ending) | 179 min (2 h 59) | 900–941 min (15.0–15.7 h; the range depends on which conditional quests a run can open) |
| Replay content (other routes and endings, not counted above) | 5 more Ch 15 routes × 35 = 175 min; 5 more endings × 20 = 100 min | |

The "10 hours of gameplay" goal is met by the typical player (about 12.6 h) and nearly by the critical path
alone (8.0 h); the budget's pass floor for the median measured player is 465 minutes of critical path
(playtime-budget 7.2). Act IV's share is real content: every minute above is a beat with a type, an assumption and a system;
there are no fetch loops, no repeated arenas and no forced grinding. The route system and the six endings
add a further **4 h 35 min** of distinct content for players who replay from the "Eve of Midsummer" save.

---

## 12. Build notes for Unity

Unity 6 LTS with URP, kept upgradable to Unity 7.

| Area | Note |
|---|---|
| **Scenes** | `L_jorvik_thingfield`; `L_northumbria_road` (12 streamed cells, 250 × 333 m each, Addressables scene loading by distance); `L_haldwick_884` (base) + one additive route scene per `RouteDef` + `L_h884_finale`; `L_epi_<ending>` × 6 (uneasy variants reuse their parent). Ch 15 → Ch 16 has no load: the base scene stays, the route scene unloads behind the burning-hall door. |
| **Data** | ScriptableObjects: `RouteDef` (id, unlock rule, beats, encounters, support-event slots, checkpoints); `EncounterDef` (waves, difficulty scaling, faction modifiers as rules); `SupportEventDef` (condition, routes, look-at Timeline, effect, removal count); `EndingDef` (Part 1 Timeline, vignette scene, talk list, card list, final image Timeline, final line, uneasy overrides); `FateCardDef` (character, ordered (condition, text) list, tableau prefab). Conditions use the shared flag-expression parser from Acts I–III. |
| **Muster** | `MusterService.TakeSnapshot()` at the map table writes `a4_muster_*` and the derived flags; Ch 15–16 never read live faction values except the `EndingResolver`. |
| **Crowds** | the army on the moor and the parley's 120 Danes: at most 30 NavMesh agents active at once, the rest an animated impostor crowd (GPU-instanced placeholder capsules in faction colours, three LODs). Shield walls use the existing `ShieldWallDirector` formation slots, not free agents. |
| **Navigation** | AI Navigation 2.x `NavMeshSurface` per route scene; ladders, the sea stair's barrels, the cave chimney and the solar stair as `NavMeshLink`s; burning beams, the ram and fallen pillars as carving `NavMeshObstacle`s; the hall fire stages (`HallFireController.Stage0–3`) toggle carving volumes so companions never path through fire. |
| **Cameras** | Cinemachine 3.x `CinemachineCamera` rigs: third-person follow; a dialogue rig (shot/reverse-shot with look-at groups); a shield-wall rig (low, behind the line); the gaze-puzzle rig in the solar (fixed, slight drift). Timelines drive cutscene cameras with blends back to gameplay of 0.5 s. |
| **Lighting and post** | URP Volumes: `Vol_MidsummerDusk` → `Vol_Night` → `Vol_FireInterior` (hall) → `Vol_Dawn`, blended by Timeline weight tracks over Ch 15–16 (the night is short: the sky is never fully black). Bloom and colour adjustments only; flicker capped for photosensitivity (6.19). |
| **Tides and water** | `TideClock` drives the sea-cave water volume and the Mare's Teeth rocks (sea-cave route), a single float per scene; no simulation. |
| **Audio** | crowd layers scaled by troop count (the cheer in `cs_ch15_eve`); the oar-song; the hall fire's roar ducked under dialogue. |
| **Voice** | placeholder TTS at 150 wpm for every line; Act IV + Epilogue have roughly 14,000 words of new dialogue and narration across all branches (Ch 14 ~1,600; Ch 15 ~4,800; Ch 16 ~1,900; Epilogue ~5,700), of which a single playthrough hears about 4,000. |
| **Saves** | autosaves at every checkpoint; a named save **"Eve of Midsummer"** at the map table confirmation (offered again after the credits, 8.9). The Sigtrygg roll seed is stored in the save (A4-8). |
| **Testing** | one fixture save per route (6) and per ending (8 including uneasy), plus the overlap cases of story bible 7.2 (Kinslayer + Wolf Alone; Hall blocked by Folk 39); an automated "minutes" playthrough bot logs beat times against section 10. |
| **Placeholder art** | capsules and primitive props in faction colours; the hall built from greybox modules at the Act I dimensions; a simple fire VFX graph for the burning hall; tableau cards for the saga montage made from posed capsules with a parchment overlay. |

---

## 13. New ids: characters, places, items, enemies

### 13.1 Characters

| Id | Name | Role | Faction | First seen |
|---|---|---|---|---|
| `tidburh_baker` | Tidburh | Haldwick's baker since before 867; baked the bishop's honey cakes | Folk | Ch 15 sea-cave; Epilogues |
| `father_ceolred` | Father Ceolred | Osric's priest at Haldwick; walks away from Osric's men under the Church banners | Church | Ch 15 (`evt_banners`); Ch 16 Church option; Kinslayer narrator |
| `sigeric_reeve` | Sigeric | the King's reeve: Crown envoy when Crown is Hostile; the watcher in Lord (uneasy) | Crown | Ch 14; Epilogue |
| `hallkel_houndsman` | Hallkel the Houndsman | Hrolf's huntsman | Great Army (outlaw) | SQ21 |
| `bolli_tees` | Bolli of the Tees | commander of Hrolf's Tees outpost | Great Army (outlaw) | Ch 14 |
| `thorgils_quartermaster` | Thorgils | Osric's quartermaster in the sea-cave store | Osric | Ch 15 sea-cave |
| `hallbjorn_skald` | Hallbjorn the Skald | the Jorvik skald who makes Ulfr's saga | Great Army | Jarl Epilogue (narrator) |
| `beorn_guide`, `ceadwalla_guide` | Beorn and Ceadwalla | Osric's Saxon guides at the Tees | Osric | Ch 14; SQ19 C |
| `halli_seawolf` | Halli | a named crewman of the *Sea-Wolf* (falls on the frontal route when no retainer is present) | the player | Ch 15 |
| existing, reused | `cola_runaway`, `ealdhun_captain`, `ceolberht`, `tidwine`, `cynewald`, `wighelm`, `svein_red_shield`, `thorkel_long_arm`, `ottar`, `hallvard`, `thordis`, `radbod`, `folkmar`, `gytha`, `saewine`, `wilfrith_aetheling`, `aethelhard`, `arnbjorn`, `asgeir`, `kolbeinn`, `thrand`, `bjarki`, the old retainers | | | |

### 13.2 Enemies

| Id | Description |
|---|---|
| `war_hound` | Hrolf's and Osric's dogs: a scent cone (8 m, ignores darkness, blocked by water), a lunge that knocks down; in combat a fast low-health enemy that the player can scare off with a shield-bash |
| variants | `thorgils_quartermaster` (tally-staff, throws casks); `bolli_tees` (`hirdman` leader); the door-ward (Thorkel Long-Arm, Act III kit) |

### 13.3 Places and scenes

`jorvik_thing_field`, `barrow_watch`, `twin_oaks_farm`, `wending_stone`, `burnt_mill_ford`, `gallow_law`,
`haldwick_village`, `haldwick_main_gate`, `haldwick_ravine`, `haldwick_kitchen_passage`, `haldwick_bakehouse`,
`haldwick_sea_stair`, `haldwick_harbour_gate` (3.3, 4.3); scenes in section 12.

### 13.4 Items and props

| Id | What | Where |
|---|---|---|
| `lords_mail` | Eadwulf's mail (unique armour, combat doc 1.7) | SQ19 B |
| `honey_cake` | consumable; heals 30%; a memory echo in Ch 16 | Ch 15 sea-cave (Tidburh) |
| `radbod_manifest` | Radbod's tally with the "wool" line | SQ20 |
| `cola_map` | Cola's charcoal map (the solar wall-walk door; the goat-track) | SQ21 |
| `old_mother_ram` | the royal ram "Old Mother" (prop) | Ch 15 siege |
| `golden_hen` | Radbod's cog (prop) | SQ20, Ch 15 sea |
| reused | `haldwick_sword`, `bone_breaker_axe`, `boar_ring`, `charter`, `mother_brooch`, `grey_wolf_axe`, `osric_penny`, `raven_arm_ring` | |

### 13.5 Cutscenes, dialogue and encounters

All ids are listed in their chapter sections: Ch 14 (5.7, 5.8), Ch 15 (6.15, 6.16, route encounter tables),
Ch 16 (7.12, 7.13), Epilogue (`cs_epi_<ending>`, `cs_epi_<ending>_final`, `L_epi_<ending>`), side content
(section 9).

---

## 14. Flags this document needs from Act III

Checked against `act3-missions.md`. Every need is met by a flag Act III already sets; no new Act III flag is
requested.

| Need | Act III flag used | Note |
|---|---|---|
| Leofrun told the truth in Act III | `a3_told_leofrun_truth` | used in `a4_leofrun_knows_truth` (7.8) |
| Thrand alive for Act IV | `sq_raven_recruited` **and not** `a3_thrand_dead` | the frontal casualty rule (A4-17) |
| Thorkel Long-Arm alive (great-door door-ward; Kinslayer captain) | **not** (`a3_champion = thorkel` **and** `a3_champion_killed`) | |
| Bjarki alive (parley return, Ch 16 taunts) | not `bjarki_dead` **and not** (`a3_champion = bjarki` **and** `a3_champion_killed`) | if Bjarki died at Whitestone, Hrolf's `bjarki_dead` taunt is used |
| Eydis as Hrolf's champion at Whitestone (A3-7) | `a3_eydis_champion_foe` | counts as Kin Hostile for the Eydis duel (A4-28) if Kin ≤ −40 at the snapshot |
| Army size | `a3_whitestone_margin` | A4-30 |
| The Kin's ships | `a3_grey_ships_turned`, `a3_sigtrygg_released` | muster lines |
| The parley's evidence | `a3_parley_success`, `a3_peace_translation`, `raven_arm_ring` | `a3_parley_success` gives the parley's old hands +10 at start; `raven_arm_ring` is a parley card equal to *Arnbjorn's word* (+10 to all) if Army < 75 |
| The Grey Wolf | `a3_grey_wolf_given` / `a3_grey_wolf_taken` | parley card; Sigtrygg's eve shot |

---

## 15. Open questions

1. **Hall orientation.** The Act I map puts the solar stair at the west end and the kitchen passage at the east
   end; the Act I text says the reverse in one place. This document follows the map (A4-14). Please confirm.
2. **Postern side.** The prototype's opening caption says the postern is on "the seaward side"; the story bible
   and Act I put it in the landward SW wall over the ravine. The Hall coda quotes the opening caption, so the
   Unity opening caption should drop "seaward". Confirm.
3. **Name clash.** The prototype's Ch 3 mentions "young Wilfrith, who had the seaward wall-walk", a guard at
   Haldwick, which clashes with Wilfrith the Aetheling. Rename the guard in the Unity port (suggestion: "young
   Wigstan").
4. **Sigtrygg's survival odds** (A4-8: 30% base, up to 85%) need a design sign-off.
5. **Three weeks on the moor.** The army camps in sight of Haldwick from 2 to 23 June. Hrolf's reason not to
   attack is that he is waiting for Osric's promised royal pardon and Eydis's ships (Kin Hostile) or simply
   holding walls with fewer men. Is three weeks acceptable, or should the camp arrive on ~16 June (the hub
   is untimed, so dates only change cards)?
6. **Bjarki after Whitestone.** If Act III kills Bjarki as champion, his parley return and the *Bjarki on the
   cloak* card are lost. Confirm that this is intended.
7. **Force numbers** (A4-30): confirm with the Act III planner that 300–600 at Whitestone becomes a 30–60 personal
   retinue at Haldwick.
8. **Leofrun and Wilfrith** (A4-27): Act II's herb-garth talk could set a flag (proposed
   `a2_leofrun_wants_marriage`) to seed her choice properly.
9. **Red Ground as Leofrun:** the vignette needs a walk-only adult Leofrun controller (animation cost; she has no
   combat kit). Acceptable?
10. **Cutscene share** in the act is 25% (Epilogue included). Acceptable for the finale, or should Part 1 of each
    Epilogue drop to 4 minutes and the vignette grow to 10?
11. **Voice budget:** about 14,000 new words for Act IV and the Epilogue (12). Real voice work is out of scope for
    the placeholder build; confirm TTS placeholders are fine until then.
12. **Kinslayer reachability (closed, audit pass 2):** the Kinslayer now needs Folk ≤ −10 (bible C16), and
    killing Sigtrygg under the fen-folk's truce costs Folk −20 (C15). Faction model v2 reaches the Kinslayer
    in 1.2% of random runs and in 89% of runs that aim for it (bible 7.5).

---

## 16. New flags

All new flags use the `a4_` prefix or the side quest's `sq_<quest>_` prefix. Flags already in the story
bible (6.6 and the side-quest rows) are marked "(bible)".

| Flag | Type | Set where | Read where |
|---|---|---|---|
| `a4_muster_kin` / `_army` / `_crown` / `_church` / `_folk` | number | Ch 14 map table snapshot (2.1) | Ch 15–16 allies, routes, events |
| `a4_sworn_kin` / `_army` / `_crown` / `_church` / `_folk` | bool | snapshot (≥ 75) | order of battle, support events |
| `a4_allies_<faction>`, `a4_enemy_<faction>` (bible) | bool | snapshot | Ch 15 |
| `a4_named_heir` | bool | snapshot (Crown ≥ 75) | `evt_heir_proclaimed`; Ch 15 siege wall; Lord Epilogue |
| `a4_sigtrygg_present` | bool | snapshot | night talk; sea route; Ch 16 option 5; dawn fallback |
| `a4_eydis_with_you` | bool | snapshot (rule in 2.1) | night talk; Ch 16 "Together?"; dawn speaker |
| `a4_cenwulf_inside` (bible) | bool | snapshot / map table choice | postern opener; `evt_forge_holds` |
| `a4_route` (bible) | string | map table | Ch 15; ending check |
| `a4_food` | string `bought` / `taken` / `given` | Ch 14 beat 1 | camp barks; road event 4; Epilogue Folk lines |
| `a4_tees_guides` | string `spared` / `hanged` | Ch 14 beat 3 | SQ19 C bluff; Ch 15 barks and tower surrender |
| `a4_village` | string `warned` / `fired` / `left` | Ch 14 map table (sea, siege, frontal) | Ch 15 sea route; `cs_ch15_eve`; Epilogue |
| `a4_eydis_night` | bool | Ch 14 beat 6 | Ch 16 Eydis line; Jarl and Hall Epilogues |
| `a4_fire_eydis`, `_wynstan`, `_beornoth`, `_cenwulf`, `_sigtrygg`, `_asgeir`, `_misfits` | bool | D1 | D1 once-only; `a4_fire_misfits`: Morale +5 in Ch 15's first wall |
| `a4_outpost_1`, `a4_outpost_2` (bible) | bool | D2 | Ch 15 archers and beacon |
| `a4_runestone_text` | string (three phrase ids) | D3 | Lord and Hall Epilogues |
| `a4_runestone_done` (bible) | bool | D3 | Lord and Hall Epilogues |
| `a4_haldwick_sword` (bible) | bool | SQ19 C (or dawn, A4-5) | Ch 16 Hrolf lines |
| `a4_leofrun_knows_truth` (bible) | bool | Ch 15 start (derived, 7.8) | standoff variant; Leofrun's fate option; `evt_leofrun_ale` |
| `a4_postern_loud` | bool | Ch 15 postern (a horn blown) | retainer loss; barks |
| `a4_retainer_fell` | string (retainer id) or empty | Ch 15 postern (4 tokens or loud) / frontal | Ch 16 bark; Oath scene (the fallen man's place in the kneeling line is left empty); Epilogue old men card |
| `a4_cynewald_fate` | string `killed` / `let_go` / `bound` | Ch 15 postern | King option line; Lord Epilogue |
| `a4_ceolberht_fate` | string `hanged` / `spared` / `paid` | Ch 15 postern or siege | murder holes; Epilogue cameo |
| `a4_parley_result` | string `great` / `good` / `poor` | Ch 15 parley | yard waves; Ch 16 Hrolf alone; Jarl Epilogue |
| `a4_kolbeinn_dead` | bool | Ch 15 frontal | Ch 16 bark; Epilogue cards; achievement |
| `a4_thrand_dead` | bool | Ch 15 frontal | Epilogue cards |
| `a4_eydis_duel` | bool | Ch 15 (Kin ≤ −40, loud routes) | Ch 16 (no Eydis); Kinslayer card |
| `a4_eydis_let_pass` | bool | Ch 15 stealth routes | Kinslayer and Wolf Alone lines |
| `a4_eydis_together` (bible) | bool | Ch 16 beat 2 | boss; cards |
| `a4_eydis_final_blow` | bool | Ch 16 beat 3 | Hrolf card; achievement |
| `a4_hrolf_dead` (bible) | bool | Ch 16 beat 4 or `cs_ch16_fallen` | Epilogue |
| `a4_bone_breaker` | string `taken` / `burned` / `given` | Ch 16 beat 4 | Hrolf card; item |
| `a4_standoff_result` | string `clean` / `cut` / `chase` | Ch 16 beat 5 (variant A) | Leofrun's scar rider |
| `a4_leofrun_learned_in_solar` | bool | Ch 16 beat 5 (variant B) | her lines; does not unlock option 4's killing |
| `a4_osric_fate` (bible) | string | Ch 16 beat 6 | ending check; Osric card |
| `a4_sigtrygg_died` (bible) | bool | Ch 16 option 5 (seeded roll) | Epilogue |
| `a4_oath_scene` | bool | Ch 16 beat 7 (`oath` = 5) | old men card; achievement |
| `a4_final_aldric` / `_ulfr` / `_both` (bible) | bool | Ch 16 beat 7 | ending check |
| `a4_fell_in_duel` (bible) | bool | Ch 16 death screen | ending check |
| `a4_ending` (bible) | string | after Ch 16 | Epilogue |
| `a4_red_stone_name` | string | Red Ground (7.4 rule + A4-29) | Red Ground Epilogue |
| `a4_wynstan_returned` | bool | Hall Epilogue (Wynstan had left: arrives Easter 885, A4-12) | Hall cards and coda |
| `a4_saga_kenning` | string `postern` / `shield_roof` / `ram` | Jarl vignette (Hallbjorn) | Jarl hero card |
| `a4_chronicle_fen` | bool | Hall vignette (Wynstan: leave out the fen / write it all) | Hall coda's last page |
| `sq_oaths_twins`, `sq_oaths_beorhtel`, `sq_oaths_wulfgar`, `sq_oaths_done` (bible) | bool | SQ19 A, B, C | Oath-Tokens; Ch 15 |
| `sq_oaths_reunion_done` | bool | SQ19 D | Oath scene rehearsal; Ch 15 postern lines |
| `sq_ships_outbid`, `sq_ships_blackmail`, `sq_ships_cenwulf_found`, `sq_ships_betrayed`, `sq_ships_done` (bible) | bool | SQ20 | sea route; Oath-Token; `evt_radbod_turns` |
| `sq_ships_thralls_freed` | bool | SQ20 beat 6 | Folk; Epilogue |
| `sq_ships_watcher` | string `asgeir` / `beornoth` / `cenwulf` / none | SQ20 beat 7 | betrayal rule (A4-18) |
| `sq_ships_sold_to_hrolf` | bool | the map table, if SQ20 was never started | +1 enemy crew at the harbour (sea route) |
| `sq_runaway_protected`, `sq_runaway_bait`, `sq_runaway_done` (bible) | bool | SQ21 | Cola's map; Epilogue |
| `sq_runaway_answer` | string `yes` / `no` / `silent` | SQ21 bait aftermath | Wynstan's Epilogue line |
