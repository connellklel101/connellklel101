# The Wolf of Two Bloods: Act IV Mission Design and the Endings, "Haldwick" (Chapters 14–16 and the Epilogue)

**Status:** build design, version 1 (Unity planning). **Owner:** mission design, Act IV and endings.
**Binding sources:** [`story-bible.md`](story-bible.md) (names, ids, flags, dates and the ending rules; it
wins every disagreement) and [`playtime-budget.md`](playtime-budget.md) (minute targets). Canon sources:
[`../storyline.md`](../storyline.md), [`../dialogue-scripts.md`](../dialogue-scripts.md) (Scene 10 "Blood
Price" is used here in full), [`../combat-and-skills.md`](../combat-and-skills.md) (siege variant 2.8,
Hrolf boss 1.10, companions 2.6, capstones 3.3–3.5). Sibling designs: [`act1-missions.md`](act1-missions.md)
(the Haldwick 867 layout, which Act IV must match) and [`act2-missions.md`](act2-missions.md) (Act II flags
that Act IV reads).

This document is what Act IV and the six endings are built from: the Northumbria road hub, the muster,
the six ways into Haldwick, the duel with Hrolf, the standoff with Osric, "Who are you now?", the ending
resolver, every ending's cutscene and playable epilogue, and the fates of every major character. Act IV
has no prototype scenes (the browser prototype stopped at the end of Act I), so every scene here is new;
Prologue and Act I names, flags and lines are reused wherever Act IV calls back to them, and Scene 10 of
`dialogue-scripts.md` is kept line for line except where canon change C1 ("sixteen years") applies.

| Chapter | Title | Critical path (budget) | Critical path (this doc) | Optional content it unlocks | Intensity |
|---|---|---|---|---|---|
| 14 | The Road North | 22 | **22** | **71** (SQ19 28, SQ20 12, SQ21 11, D1 8, D2 8, D3 4) | 3 calm → build |
| 15 | The Siege of Haldwick | 35 (every route 35 ± 2) | **35 on every one of the six routes** | 0 | 5 peak (the biggest set piece in the game) |
| 16 | Blood Price | 28 | **28** | 0 | 5 peak |
| Epilogue | Endings | 20 | **20 on every ending** | 0 | 1 calm |
| **Act IV + Epilogue** | | **105** | **105** | **71 all / 46 typical** | |

Every chapter hits its budget exactly; every branch lands within ±15% of its chapter and every Ch 15
route within 35 ± 2 (section 10); each chapter's type mix matches the budget row (section 11).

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
| Epilogue | Endings | Midsummer Day 884 to Yule 884; Hall coda 900 | `haldwick` and ending-specific | 20 (4 0 0 0 5 11 0) | — | **twist 7: Wynstan's chronicle** (Hall of Two Peoples) |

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
| A4-21 | Act IV adds **Folk-negative and Folk-positive choices** (food for the army, the harbour village, the Tees guides, sparing or killing the surrendered). | none | Keeps the Kinslayer (Folk ≤ −40) and the Hall (Folk ≥ 40) reachable at the end of the game (story bible 7.2 note), and gives the common people a voice in the finale. |
| A4-22 | **Ceolberht**, the gate-captain who sold Cyneburh's gate (Act II), commands Haldwick's gate tower; **Tidwine** the groom (Act II) works Haldwick's stables. | Act II open questions 1 and 5 | Answers both questions and lets the act rhyme: the man who sells gates meets the man whose gate was sold. |
| A4-23 | After Hrolf falls, the player chooses what to do with **Bone-Breaker**: take it, burn it in the hall fire, or give it to Eydis. | "taken after the final duel" | A ten-second identity choice; the axe is the bible's item `bone_breaker_axe`. |
| A4-24 | With **exactly 4 Oath-Tokens**, one old retainer falls at the gate tower on the postern route; with 5 none do. | 4+: route; 5: "no friendly losses" | Makes the bible's 4-versus-5 difference something the player sees. |
| A4-25 | The **Parley cannot fail**: its result is graded `great` / `good` / `poor`, and a poor result adds a fight instead of ending the route. | "win and the defenders leave" | No dead end in the finale. |

### 1.6 Faction and Name changes available in Act IV

These keep every ending reachable at the end of the game and show the player that Act IV choices still
count. Values are applied immediately (the snapshot is taken at the map table, 2.1).

| Where | Choice | Effect |
|---|---|---|
| Ch 14 muster | Feed the army: buy (`a4_food = bought`) / take from the villages (`taken`) / ask the villages (`given`, needs Folk ≥ 10) | −100 silver / `Folk −15`, `Army +5` / `Folk +5` |
| Ch 14 Tees | Osric's two Saxon guides at the outpost: spare / hang | `Folk +3` / `Folk −5`, `Army +2` |
| Ch 14 map table (sea, siege, frontal routes) | The harbour village: warn it to leave / fire it for smoke cover / leave it be | `Folk +5` (defenders forewarned: +1 archer group) / `Folk −20`, `Army +5`, `Church −5` (−1 archer group) / none |
| SQ19 | each retainer found | Oath-Token; `Folk +3` each |
| SQ20 | outbid / blackmail / free Folkmar's thralls | none / `Folk +10` / `Folk +5`, `Army −3` |
| SQ21 | protect Cola / use him as bait | `Folk +10` / `Army +5`, `Folk −15` |
| D2 | each outpost cleared | `Folk +2` |
| Ch 15 (all fights) | spare or kill those who surrender (combat doc 1.8) | `Folk +2` / `Army +1` each, capped at ±10 per chapter |
| Ch 15 postern | Cynewald: kill / let go / bind for the King | `Army +2`, `Folk −2` / `Folk +2`, `Crown −3` / `Crown +5` |
| Ch 15 (postern, siege) | Ceolberht: hang / spare / pay him | `Army +2` / `Folk +2` / −50 silver |
| Ch 16 | Bone-Breaker: take / burn / give to Eydis | `Name −1`, `Army +3` / `Name +1`, `Church +2` / `bond.eydis +1`, `Kin +3` |
| Ch 16 | Osric's fate | Scene 10 Part B values (7.6) |

The largest Folk swing available in Act IV is **+40** (given food, spare guides, warn the village, SQ19
×3, SQ20 blackmail, SQ21 protect, D2 ×2, spared surrenders) or **−65** (taken food, hang guides, fire the
village, SQ21 bait, kill surrenders), so a player can still cross the Hall threshold (Folk 40) or the
Kinslayer threshold (Folk −40) from Neutral in the last act.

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
Ch 16 Osric choice has applied its standing changes. The final answer applies no standing change.

```csharp
// Called after "Who are you now?" (a4_final_* set), or after Osric's fate on the frontal route
// (to decide whether the dawn scene is the Red Ground death scene), or at once when the player
// chooses "Let the saga end here".
public static string Resolve(StoryState s, FactionService f)
{
    int kin = f.Get("kin"), army = f.Get("army"), crown = f.Get("crown"),
        church = f.Get("church"), folk = f.Get("folk");

    if (s.Flag("a4_fell_in_duel") ||
        (s.Str("a4_route") == "frontal" && kin < 10 && army < 10 && crown < 10 && church < 10 && folk < 10))
        return "red_ground";                                                             // 1
    if (s.Flag("a3_sigtrygg_killed") && s.Str("a4_osric_fate") == "killed_by_you" && folk <= -40)
        return "kinslayer";                                                              // 2
    if (s.Flag("a4_final_both") && kin >= 10 && crown >= 10 && folk >= 40)
        return "hall";                                                                   // 3
    if (kin <= -10 && crown <= -10)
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
the bible (Kinslayer also matching the Wolf Alone; Hall impossible with Kinslayer or Wolf Alone).

### 2.9 The Epilogue director and fate cards

Each ending is an `EndingDef` asset: the Part 1 Timeline, the vignette scene and its talk list, the card
order, the final image and the final line. Each **fate card** is a `FateCardDef`: character id, portrait
pose, a list of (condition, text) pairs evaluated top to bottom (first match wins), and a 25–30 s hold with
a slow push-in on a placeholder tableau. The director shows **10–12 cards** per ending:
- always: Leofrun, Eydis, Sigtrygg, Wynstan, Osric, Hrolf, Eadric, and the hero (last);
- if present in Act IV: Beornoth (Crown ≥ 10 or `sq_wager_won`), Cenwulf (freed, bought or found);
- up to two **"people you touched"**, chosen by priority from: Gytha and her children (`sq_thrall_helped`),
  Wulfmaer (`spared_saxon_boy`), Thrand (`sq_raven_recruited`), Kolbeinn, Bjarki (if alive), Cola
  (`sq_runaway_protected`), Radbod (SQ20 done), Ealhstan (SQ11 done), the old retainers (`oath` ≥ 3),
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
| Postern | the ravine head, 250 m west of the burh | the ravine and the postern | silence three horn posts, open the main gate | the great door |
| Sea-cave | Wulfstan's cove under the cliffs | coble → sea-cave → cut stair → bakehouse | open the main gate and hold it | the great door |
| Sea assault | the bay, 600 m offshore | longships → beach → village → sea stair → harbour gate | break into the lower yard | the great door |
| Full siege | the moor road | ram → outer gate; ladders → south wall; gate passage → yard | break the yard wall | the great door |
| Parley | the moor road, under a green branch | the main gate, opened for the exodus | Hrolf's personal guard in the yard | the great door |
| Frontal | the moor road | mast ram → breach | the yard wall | the great door |
