# The Wolf of Two Bloods: Playtime Budget

**Status:** master time budget, version 1 (Unity planning). **Owner:** design.
This document shows that the game holds **at least 10 hours of real gameplay** and sets the minute
target that every chapter, side quest and activity is built and tested against. Names, ids, dates
and flags come from [`story-bible.md`](story-bible.md), which wins if the two ever disagree.

## The answer in one table

| Kind of playthrough | Who | Minutes | Hours |
|---|---|---|---|
| **Critical path** | main story only, average player, Normal difficulty | **482** | **8.0 h** |
| **Typical** | main story + about 60% of side content (275 of 459 side minutes, including 13 of 24 minutes of scheduled companion content) | **about 757** | **12.6 h** |
| **Completionist** | main story + every side quest, activity and scheduled companion piece one run can open | **900–941** | **15.0–15.7 h** |

Targets from the brief: critical path about 480 minutes (8 h), typical at least 660 (11 h),
completionist about 900 (15 h). All three are met. A typical player gets
**about 97 minutes more than the 11-hour target** and **about 157 minutes more than
the 10-hour hard requirement**, which leaves room for playtest surprises (section 8).

**Ranges, not points (audit pass 2, F14).** Completionist depends on conditional content: 941 needs
`bjarki_dead` (SQ3), `monastery_burned` (SQ18), Kin Trusted at the thaw (SQ15) and
`a3_sigtrygg_forgiven` (the flashback); a merciful completionist who opens none of them plays
941 − 12 − 9 − 14 − 6 = **900**. Typical is the sum of per-row rounded figures; summed without
rounding it lands within ±2 minutes, so it is given as "about 757". Main story only is 8.0 h; 10 h
needs about 118 side minutes, just under half of a typical player's side content.

All tables in this file are generated from one data sheet, so every total is a sum of the rows
above it. If a number changes, regenerate the tables rather than editing a total by hand.

## Contents

1. [Assumptions](#1-assumptions)
2. [Critical path: minutes per chapter by gameplay type](#2-critical-path-minutes-per-chapter-by-gameplay-type)
3. [Chapter beats: where every minute comes from](#3-chapter-beats-where-every-minute-comes-from)
4. [Side content: the 21 side quests and the optional activities](#4-side-content-the-21-side-quests-and-the-optional-activities)
5. [Master table: critical path, typical, completionist](#5-master-table-critical-path-typical-completionist)
6. [Pacing curve](#6-pacing-curve)
7. [How we will measure it](#7-how-we-will-measure-it)
8. [Content added to reach the targets](#8-content-added-to-reach-the-targets)
9. [Final verification (fresh-eyes pass)](#9-final-verification-fresh-eyes-pass)

---

## 1. Assumptions

Every minute in this document rests on the numbers below. A beat's "assumptions" column (section
3) shows which of these it uses.

### 1.1 The average player

- First playthrough, **Warrior (Normal)** difficulty, default settings.
- Listens to all voiced dialogue and watches cutscenes (they can be skipped; telemetry records skips).
- Explores modestly: talks to the people a scene points at, picks up what is on the path, does not
  comb every corner.
- Plays in sessions of 60–120 minutes. Chapters are 20–35 minutes, so one session is 2–4 chapters.

### 1.2 Movement and travel

| Mode | Speed | Used for |
|---|---|---|
| Walk | 1.5 m/s | indoors, walk-and-talk scenes, stealth crouch-walk 1.0 m/s |
| Jog (default on foot) | 3.5 m/s | hubs and missions |
| Sprint | 6 m/s for up to 8 s (stamina) | escapes, chases |
| Horse, canter (default riding) | 9 m/s | Ch 8, Ch 14, Northumbria in Act IV |
| Horse, gallop | 13 m/s, short bursts | chases |
| Punt / small boat | 2.5 m/s | the Fens (Act III) |
| Longship | cutscene or walkable deck | Ch 2, sea routes in Ch 15 |

| Area | Approximate size | Crossing time | Fast travel |
|---|---|---|---|
| Sigtrygg's steading (Act I hub) | 250 × 250 m | ~70 s jogging | none needed |
| Jorvik camp and market (Ch 4) | 500 × 350 m | ~2.4 min jogging | none |
| Cyneburh (Act II hub) | 400 × 300 m | ~2 min jogging | none |
| The Fens (Act III hub) | 1.5 × 1.2 km | ~10 min by punt | 4 landing stages once found |
| Northumbria road (Act IV hub) | 4 × 3 km | ~7 min at a canter | muster points once found |
| Haldwick (Prologue, Ch 15–16) | 300 × 200 m | ~1.5 min jogging | none |

**Travel rules (anti-padding):** on the critical path no stretch of travel lasts more than 90
seconds without content (a conversation, an event, an enemy, a discovery or a view that tells
the story). Median distance to the next critical-path objective in a hub: 60 seconds of jogging
or less. Long rides are walk-and-talk scenes, not silent rides.

### 1.3 Dialogue, reading and choices

| Item | Rate | Note |
|---|---|---|
| Voiced dialogue (placeholder TTS) | **150 words per minute** | placeholder voices are fully voiced from the first build |
| Reading (letters, charters, journal, codex) | **200 words per minute** | not voiced |
| Ordinary choice | 10 s to decide | |
| Key choice (about 25 in the game) | 30 s | the chapter's main decision |
| Major choice (Ch 12 Sigtrygg, Ch 16 Osric and "Who are you now?") | 60 s | |
| Timed choice | 6–8 s | used sparingly, as in the prototype |
| Camera and acting beats | +10% on top of speech | pauses, looks, gestures |

A dialogue minute is about 85% speech; a cutscene minute is about 60% speech (the rest is staging).
That gives the **voiced script budget for one playthrough of the critical path**:

| Part | Minutes | Speech share | Words (at 150 wpm) |
|---|---|---|---|
| Dialogue and choices | 113 | 85% | about 14,400 |
| Cutscenes | 93 | 60% | about 8,400 |
| **Total spoken words on one path** | | | **about 22,800** |

Check against the prototype: on one average path through the Prologue and Act I the prototype
has about **6,600 spoken words** (measured from `game/js/content/*.js` by averaging over the
branches) plus about 13,700 words of narration. The Prologue and Act I budget here is 43 dialogue
and 30 cutscene minutes, so about **8,200 spoken words**: the prototype dialogue ports
almost whole, and about a quarter more is written by turning narration into spoken lines and acting.
The rest of the narration becomes staging, camera and gameplay.

### 1.4 Combat, stealth and shield-wall encounters

Times are for one **successful attempt** on Normal. Retries are added with the factor in 1.5.

| Encounter | First-attempt length | Example |
|---|---|---|
| Skirmish (3–5 enemies, max 2 attacking at once) | 1.2–1.6 min | raider pickets (Ch 8) |
| Large skirmish (6–10 enemies, in waves) | 3.2 min | the foraging party (Ch 11) |
| Duel (named non-boss) | 1.2–1.5 min | Grim (Ch 4), Eydis (Ch 8) |
| Holmgang | 2.7 min | Bjarki (Ch 1) |
| Boss, two phases | 5 min | Waldric the Frank (Ch 9) |
| Boss, three phases | 7 min | Hrolf (Ch 16) |
| Shield-wall, small | 2.5 min | training wall (Prologue), the hall door (Ch 10) |
| Shield-wall, large | 6–7 min | Ashby Ridge (Ch 5) |
| Shield-wall, huge | 3 segments × 4.2 min | Whitestone Hill (Ch 13) |
| Stealth, short | 1–2.5 min | the postern yard (Prologue) |
| Stealth, medium | 3.3–5 min | freeing Cenwulf (Ch 3), the bathhouse (Ch 4) |
| Stealth, long | 10–13 min | the Postern route (Ch 15) |
| Hunt | 2–4 min | the Hagwood boar (SQ4) |

### 1.5 Deaths and retries on Normal

| Encounter type | Retry factor | Why |
|---|---|---|
| Skirmish | × 1.25 | about one retry in four fights |
| Duel, holmgang, boss | × 1.4 | bosses are learned |
| Stealth | × 1.2 | detection resets to a nearby checkpoint |
| Shield-wall | × 1.2 | battles checkpoint between phases |

Checkpoints come at least every 3 minutes of action, so one retry never costs more than about 3
minutes. **All combat, stealth and shield-wall minutes in the tables already include these factors.**

Other difficulties change only the action minutes (combat + stealth + shield-wall = 163
minutes on the critical path, about 128 before retries at an average factor of 1.27):

| Difficulty | Average retry factor | Action minutes | Critical path |
|---|---|---|---|
| Skald (Story) | 1.05 | 135 | about 454 |
| **Warrior (Normal)** | **1.27** | **163** | **482** |
| Berserker (Hard) | 1.6 | 205 | about 524 |

### 1.6 Menus, inventory and hub time

- **Menus and inventory** (skills, gear, map, journal) and **critical-path transit through a hub**
  (walking to the next mission, a quick shop) are **not budget content** (audit pass 2, F7). The
  beat sheets never contained them. `PlaytimeTracker` already tags menu time; it now tags hub
  transit too, and both are **reported separately** beside the content minutes and left out of
  the 600-minute check. Expect about 1 minute of menus per chapter and about 2 minutes of transit
  per hub visit (~17 + ~10 minutes in a typical run), so real session clocks run ~27 minutes
  longer than the content figures.
- **Optional hub time** (talks, side quests, activities, shopping) is not in the critical path. It
  is counted only in section 4, quest by quest and activity by activity.

---

## 2. Critical path: minutes per chapter by gameplay type

The critical path is everything a player must do to see an ending. It totals **482 minutes**
(audit pass 2 added 1 minute each to Ch 6 and Ch 13; every row equals its act document).
Ch 15 differs by route; its row is the weighted average of the six routes (section 3).

| Chapter | Title | When | Explore / travel | Combat | Stealth | Shield-wall | Dialogue & choices | Cutscenes | Puzzles / investigation | **Total** |
|---|---|---|---|---|---|---|---|---|---|---|
| Prologue | The Night of Wolves | Oct 867, 871, 875 | 7 | 5 | 6 | 3 | 6 | 7 | 1 | **35** |
| Ch 1 | Ulfr Sigtryggsson | Yule 882 | 5 | 4 | · | · | 9 | 5 | 1 | **24** |
| Ch 2 | The Monastery Raid | early spring 883 | 4 | 9 | · | · | 7 | 5 | 5 | **30** |
| Ch 3 | The Old Man in Chains | spring 883 | 3 | 1 | 6 | · | 7 | 4 | 1 | **22** |
| Ch 4 | The Spear-Thing | Midsummer 883 | 6 | 1 | 7 | · | 8 | 4 | 2 | **28** |
| Ch 5 | The Ford at Ashby Ridge | August 883 | 4 | 3 | · | 8 | 6 | 5 | · | **26** |
| **Act I subtotal (Ch 1–5; the Prologue is its own row)** | | | **22** | **18** | **13** | **8** | **37** | **23** | **9** | **130** |
| Ch 6 | Heathen in a Christian Hall | late August 883 | 5 | 2 | · | 1 | 8 | 4 | 1 | **21** |
| Ch 7 | The Ealdorman's Welcome | early September 883 | 3 | 3 | 3 | · | 6 | 4 | 6 | **25** |
| Ch 8 | The King's Errand | October 883 | 5 | 6 | · | 3 | 6 | 4 | · | **24** |
| Ch 9 | Proof | Christmas 883 | 3 | 7 | 4 | · | 6 | 4 | 6 | **30** |
| Ch 10 | Twelfth Night | 5-6 January 884 | 2 | 10 | · | 3 | 4 | 5 | 2 | **26** |
| **Act II subtotal** | | | **18** | **28** | **7** | **7** | **30** | **21** | **15** | **126** |
| Ch 11 | The Fen Kingdom | January-February 884 | 8 | 6 | · | · | 7 | 3 | 6 | **30** |
| Ch 12 | Sigtrygg's Truth | late February 884 | 3 | 3 | · | · | 8 | 5 | 1 | **20** |
| Ch 13 | The Whitestone Hill | April 884 | 2 | 8 | · | 15 | 5 | 6 | · | **36** |
| **Act III subtotal** | | | **13** | **17** | **0** | **15** | **20** | **14** | **7** | **86** |
| Ch 14 | The Road North | May 884 | 8 | 4 | · | · | 6 | 3 | 1 | **22** |
| Ch 15 | The Siege of Haldwick | Midsummer Eve 884 | 3 | 10 | 6 | 6 | 4 | 5 | 1 | **35** |
| Ch 16 | Blood Price | Midsummer night 884 | 2 | 10 | · | · | 7 | 7 | 2 | **28** |
| **Act IV subtotal** | | | **13** | **24** | **6** | **6** | **17** | **15** | **4** | **85** |
| Epilogue | Endings | Midsummer 884 to Yule 884; coda 900 | 4 | · | · | · | 6 | 10 | · | **20** |
| **CRITICAL PATH TOTAL** | | | **77** | **92** | **32** | **39** | **116** | **90** | **36** | **482** |
| Share of total | | | 16% | 19% | 7% | 8% | 24% | 19% | 7% | 100% |

**Reading the mix.** About 57% of the critical path is hands-on play (explore, fight,
sneak, hold the wall, investigate) and 43% (206 of 482) is dialogue and cutscenes. That suits a
story-driven action RPG, but it is the upper limit: if a chapter's dialogue and cutscenes go over
their budget in playtests, cut words before adding gameplay.

---

## 3. Chapter beats: where every minute comes from

Type codes: **E** explore / travel / menus, **C** combat, **S** stealth, **W** shield-wall,
**D** dialogue and choices, **K** cutscenes, **I** puzzles / investigation. Each chapter's beats
add up to its row in section 2.

**Route and branch rule.** Where a chapter branches (Ch 3 free / buy / leave, Ch 8 capture / free /
bargain, Ch 10 king / Leofrun / Wynstan, Ch 15 routes), **every branch must land within ±15% of the
chapter's minutes**. A shorter branch gets a gameplay beat, not filler: for example in Ch 3 the
"buy" branch makes Ulfr earn Folkmar's price (a debt to collect or a wager to win, about 4 minutes)
instead of the stealth rescue, and the "leave" branch plays the Frisian ship's departure and a
spring-hub reaction scene.


#### Prologue: The Night of Wolves (35 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Opening shot: Haldwick, "a torch on a black rock"; the feast | K 1 | 1 | 1 establishing cinematic, ~60 s |
| 2 | Hall free roam: honey cakes, Leofrun and Hwita, Bishop Wigmund, Radbod, Godric the scop; movement tutorial | E 4, D 1 | 5 | hall ~40 x 15 m, 5 optional interactions x ~45 s; ~150 spoken words |
| 3 | Cenwulf's first lesson: the scar | D 1, K 1 | 2 | scripted scene ~150 words + 1 choice |
| 4 | Behind the tapestry: Osric and Eadwulf quarrel (stay hidden, listen) | S 1, D 1 | 2 | listen-zone stealth 60 s; ~140 words of quarrel |
| 5 | Night: follow Hwita's barking and paw-prints across the yard | I 1 | 1 | tracking trail, 3 clue points x 20 s |
| 6 | The yard and the postern (cannot fail; being seen resets to last hiding spot) | S 3, K 1 | 4 | short stealth 2.5 min x 1.2 retry; ring close-up and gate opening 60 s |
| 7 | Escape through the burning hall (hide-and-run) | S 2 | 2 | chase 1.7 min x 1.2 |
| 8 | Under the high table: Eadwulf dies, Hrolf, Sigtrygg, "Name, boy?" | K 2, D 1 | 3 | cinematic 2 min; 1 key choice (30 s) + reactions |
| 9 | Montage 871 (age 12): sword lesson with Sigtrygg, Norse lesson, little Eydis's knife | E 2, C 2, D 1 | 5 | walk the steading (teaches the Act I hub layout); tutorial duel 1.5 min x 1.25 (tutorial fights use the skirmish factor) |
| 10 | Montage 875 (age 16): training shield-wall, the first raid, the Saxon boy | E 1, W 3, C 3, D 1 | 8 | tutorial wall 2.5 min x 1.2; farmstead skirmish 2 waves x 1.2 min x 1.25; key choice 30 s |
| 11 | Montage transitions; "Fifteen winters later" | K 2 | 2 | 3 transition shots + chapter card |
| | **Chapter total** | E 7, C 5, S 6, W 3, D 6, K 7, I 1 | **35** | |

#### Ch 1: Ulfr Sigtryggsson (24 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Arrival at the longhall: Kolfaxi, Asgeir, the Yule fires | K 1, E 1 | 2 | title + 60 s arrival; 60 s walk to the hall |
| 2 | Yule feast free roam: Eydis (knife-throwing), Hallbjorn the skald, Gytha and Orm, Thorvald, Hrolf arrives | E 3, D 3 | 6 | 5 conversation hotspots, player picks 4; ~450 spoken words + 4 choices |
| 3 | Sigtrygg's toast and the Thor's hammer | K 2, D 1 | 3 | toast speech ~180 words acted with crowd reactions |
| 4 | Bjarki's insult: your answer | D 1 | 1 | ~100 words + 1 key choice (30 s) |
| 5 | Night before the holmgang: Eydis, a prayer, Thorvald casts the runes | E 1, D 2, I 1 | 4 | walk to the grove 60 s; ~250 words; rune reading (pick 3 staves, interpret) 60 s |
| 6 | Holmgang at dawn against Bjarki (3 shields, the cloak) | C 4 | 4 | duel 2.7 min first try x 1.4 |
| 7 | Aftermath: kill, spare, ransom or lose; Hrolf's answer | D 2, K 2 | 4 | key choice + ~220 words; Hrolf over the body |
| | **Chapter total** | E 5, C 4, D 9, K 5, I 1 | **24** | |

#### Ch 2: The Monastery Raid (30 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Voyage on the Sea-Wolf beside Hrolf's Corpse-Gull | E 2, D 1, K 1 | 4 | walkable deck 2 min (talk to the crew while rowing); ~150 words |
| 2 | Landing at St Cuthred's: beach and gate-field fight | C 5 | 5 | 3 waves x 1.3 min = 3.9 x 1.25 |
| 3 | The grey lay-brother at the gate (Cenwulf, unrecognised); the monk with the child; the gilded altar-cross | D 1, C 1, I 1 | 3 | scuffle with Kolbeinn 0.8 x 1.25; spot the fake gilding 60 s |
| 4 | The chapel: Wynstan, "a Saxon wearing a Dane's skin" | D 2, K 1 | 3 | ~300 words + 1 choice |
| 5 | The archive under rising smoke: find the Haldwick seal | I 4, D 1 | 5 | search ~12 shelves for 3 clues, smoke timer 4 min; Wynstan reads the charter ~120 words |
| 6 | The monks: free, burn or claim; fight out through the fire | C 3, K 1 | 4 | key choice; running fight 2.4 x 1.25 |
| 7 | Beach camp and voyage home: Hrolf's suspicion, Wynstan's offer to teach letters | E 2, D 2, K 2 | 6 | camp walk 2 min; ~300 words + 3 choices |
| | **Chapter total** | E 4, C 9, D 7, K 5, I 5 | **30** | |

#### Ch 3: The Old Man in Chains (22 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Homecoming; captives to the pen; Wynstan's collar (thrall path) | K 1, E 1, D 1 | 3 | 60 s arrival; 60 s walk; ~150 words |
| 2 | The pen at night: the scar, "the sharp end", memory flash | K 2, D 2 | 4 | memory flash 60 s; ~300 words |
| 3 | Questions for Cenwulf: postern, Leofrun, the men, Hwita | D 2, I 1 | 3 | ask 4 of 6 questions ~250 words; piece the night together (memory board) 60 s |
| 4 | Night talk with Wynstan or Eydis | E 1, D 1 | 2 | 60 s walk; ~150 words |
| 5 | Free him (stealth), buy him (bargain + task) or leave him (the Frisian ship) | S 6, C 1, E 1, D 1, K 1 | 10 | route-weighted: free = stealth 5 min x 1.2; caught branch fight 0.8 x 1.25; see route note |
| | **Chapter total** | E 3, C 1, S 6, D 7, K 4, I 1 | **22** | |

#### Ch 4: The Spear-Thing (28 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Arrival at the Jorvik camp; the war-arrow; Cenwulf finds you (if freed/bought) | K 1, E 1, D 1 | 3 | 60 s arrival; ~150 words |
| 2 | Camp visits (3 of 4): market and the psalter, Sigtrygg's tent, Eydis by the river, Hrolf's ships | E 4, D 3, I 2 | 9 | 3 visits x (80 s walk + ~150 words); gather arguments the jarls care about |
| 3 | The Thing: Ottar the Law-Speaker, Arnbjorn, Hrolf; argue for or against war | D 3, K 1 | 4 | debate: 4 rounds x 40 s choice + ~200 words |
| 4 | Night: tail Hrolf through the ruins, then the bathhouse listening zone | S 7, C 1 | 8 | tail 2.5 + listen 3.3 = 5.8 x 1.2; caught branch: duel with Grim 1.2 x 1.4 weighted ~50% |
| 5 | Osric's face; memory flash; who do you tell? | K 2, D 1, E 1 | 4 | reveal 2 min; ~150 words; walk back 60 s |
| | **Chapter total** | E 6, C 1, S 7, D 8, K 4, I 2 | **28** | |

#### Ch 5: The Ford at Ashby Ridge (26 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | March south with Eydis and Wynstan (translate choices) | E 2, D 1 | 3 | march path 2 min with walk-and-talk |
| 2 | The burned village: the old woman; save, claim or leave | E 1, C 2, D 1 | 4 | looters 1.6 x 1.25 |
| 3 | The captured scout Cuthwine; Hrolf's orders | D 1, C 1 | 2 | escape attempt chase 0.8 x 1.25 |
| 4 | Camp night: Eydis, Wynstan's book, Sigtrygg's almost-confession, the river sentry | E 1, D 3 | 4 | 3 of 4 conversations, ~400 words |
| 5 | The wall at Ashby Ridge: it holds, then Hrolf's section steps back; survive | W 8 | 8 | large battle 6 min + collapse hold ~0.7 min = 6.7 x 1.2 |
| 6 | Betrayal camera; struck down; "This one's breathing"; Hrolf's tally across the river | K 5 | 5 | `cs_ch05_dawn` 30 s before the wall + betrayal to cart 200 s + `cs_ch05_hrolf_tally` 70 s = 300 s (act1 5.4). The End of Act I summary screen is optional and **not counted** (audit pass 2, F8) |
| | **Chapter total** | E 4, C 3, W 8, D 6, K 5 | **26** | |

#### Ch 6: Heathen in a Christian Hall (21 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | The cart reaches Cyneburh at dusk | K 1 | 1 | `cs_ch06_cart`, 60 s |
| 2 | The walk in chains with Beornoth up Market Street (Cuthwine's greeting if `ch5_spared_scout`) | E 2 | 2 | ~200 m at a walk with four stops and walk-and-talk |
| 3 | Before the King: who are you? | K 1, D 3 | 4 | hall entry 60 s; interrogation ~350 words + key choice |
| 4 | Beornoth's yard test: sword and shield the Saxon way | C 2 | 2 | tutorial sparring 1.5 x 1.25 (teaches the Thegn style) |
| 4b | The fyrd drill: the Saxon wall commands ("Scyldas!", "Stæpe!") | W 1 | 1 | two commands taught in a 20-man wall, 50 s x 1.2 (audit pass 2, F1) |
| 5 | The baptism procession: walk behind the bishop's cross to the river steps | E 1, D 2 | 3 | ~90 m at a walk with the choir + key choice and ~200 words |
| 6 | The baptism (accept, pretend or refuse) | K 2 | 2 | one of three 120 s cutscenes |
| 7 | Wynstan at the scriptorium | D 1 | 1 | ~130 words |
| 8 | Abbess Hereswith in the infirmary | D 1 | 1 | ~130 words (her longer lines moved to B1 talk 8) |
| 9 | Ear to the crowd: overhear 3 of 5 rumours | E 2, D 1, I 1 | 4 | market free roam 2 min; ~130 words; 3 rumours x 20 s |
| | **Chapter total** | E 5, C 2, W 1, D 8, K 4, I 1 | **21** | act2 4.4; D+K 57% |

#### Ch 7: The Ealdorman's Welcome (25 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Osric's arrival and embrace: "Smile, nephew" | K 2, D 2 | 4 | ~250 words + key choice |
| 2 | Leofrun: "a white dog" | D 2, K 1 | 3 | ~250 words |
| 3 | Feast free roam: Wilfrith the Aetheling, Beornoth, Wynstan | E 2, D 1 | 3 | 3 short talks |
| 4 | The poisoned cup | K 1 | 1 | 60 s; harder if `a2_osric_warned` |
| 5 | Investigation: question servants, search the buttery | I 4 | 4 | 5 witnesses x 40 s + search 40 s |
| 6 | Follow the cupbearer Bassa through the night streets; the steward's hired men | S 3, C 3 | 6 | tail 2.5 x 1.2; skirmish 4 enemies 2.4 x 1.25 |
| 7 | Tette the herb-wife; the trail stops at Cynewald the steward | I 2, D 1, E 1 | 4 | deduce the seller from 3 clues |
| | **Chapter total** | E 3, C 3, S 3, D 6, K 4, I 6 | **25** | |

#### Ch 8: The King's Errand (24 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Eadric's test; ride out with Beornoth; the levy at Brueford (C8.0) | D 1, E 3 | 4 | 60 m walk to the stables + the last 1.0 km at a canter with walk-and-talk (~2 min) + the levy key choice (30 s) on the ride; D 1 is the King's test ~130 words (act2 6.4 beats 1–2) |
| 2 | Raider pickets on the road (Hild; the raven token) | C 4 | 4 | 2 skirmishes x 1.6 x 1.25 |
| 3 | The burning village at the river: hold the rearguard | W 3 | 3 | small shield-wall 2.5 x 1.2 (skipped on the bargain path, replaced by talk) |
| 4 | Eydis at the river | D 3, K 2 | 5 | ~400 words |
| 5 | Capture, free or bargain; Beornoth's look; ride back | C 2, D 2, K 2, E 2 | 8 | capture path duel with Eydis 1.5 x 1.4; key choice |
| | **Chapter total** | E 5, C 6, W 3, D 6, K 4 | **24** | |

#### Ch 9: Proof (30 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | The evidence board with Wynstan: what do you already hold? | I 1, D 1 | 2 | checks charter, witness, ring |
| 2 | The witness: fetch Cenwulf, Ealhstan or Eydis | E 1, D 1 | 2 | a fetch walk of ~90 m with walk-and-talk + ~130 words (audit pass 2, F10) |
| 3 | The ring: drinking, the Pax or a bribe (25 silver) | I 2 | 2 | examine the ring 40 s + route mini-game ~80 s |
| 4 | The charter: chest theft or the defence | S 4 | 4 | stealth 3.3 x 1.2 |
| 5 | Walk to the Witan from the minster close | E 1 | 1 | 90 m at a walk with Wynstan and Beornoth + the last-chance prompt |
| 6 | The Witan opens | K 1 | 1 | 60 s |
| 7 | The case: present proofs, answer Osric's rebuttals | I 3, D 2 | 5 | order 3 pieces of evidence; 3 rebuttals x 40 s; ~250 words |
| 8 | Osric demands trial by combat | K 1 | 1 | 60 s |
| 9 | Boss: Waldric the Frank (2 phases), and the yield | C 7, D 1 | 8 | boss 5 min first try x 1.4; spare/kill choice + ~100 words |
| 10 | Horns in the night | K 2, D 1, E 1 | 4 | 120 s of cutscene; ~130 words; 60 s walk to the gate |
| | **Chapter total** | E 3, C 7, S 4, D 6, K 4, I 6 | **30** | act2 7.4 |

#### Ch 10: Twelfth Night (26 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | The Twelfth Night feast | E 2, D 1, K 1 | 4 | last calm walk through the hall |
| 2 | The gates are open | K 1 | 1 | — |
| 3 | Hold the hall door with Beornoth | W 3 | 3 | doorway wall 2.5 x 1.2 |
| 4 | Fight through the burning burh; find a way through the fire | C 6, I 2 | 8 | 3 skirmishes x 1.6 x 1.25; route puzzle 2 min |
| 5 | Reach one: the King, Leofrun, or Wynstan and the monks | C 4 | 4 | large skirmish 3.2 x 1.25 |
| 6 | Who you saved; who remembers you did not come; Osric's ship leaves the water-gate | K 3, D 3 | 6 | key choice (Three fires) 30 s + ~300 words; rescue 60 s + dawn 90 s + Osric's ship 30 s. The old recap screen is optional and not counted (audit pass 2, F8) |
| | **Chapter total** | E 2, C 10, W 3, D 4, K 5, I 2 | **26** | |

#### Ch 11: The Fen Kingdom (30 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Flight into the frozen fens; the Ottersey refugees (ordinary choice) | K 1, E 2 | 3 | 60 s cutscene; the last leg by punt ~250 m at 2.5 m/s with the choice on the way |
| 2 | Hartsey camp: council with Eadric; Mildgyth of the fen-folk | K 1, D 3 | 4 | ~400 words |
| 3 | To Sedgeholt: skates and the ice | E 2 | 2 | pole 150 m (1 min) + ~200 m on skates at 4 m/s with the skating lesson (1 min) |
| 4 | Secure the camp: the Danish foragers at the eel-stores | C 4 | 4 | large skirmish 3.2 x 1.25 |
| 5 | Task 1: eels under the ice | I 2, D 0.5 | 2.5 | read the ice; ~60 words |
| 6 | Across Black Mere; the watch-willow at Withy Lode (map and landing-stage reveal) | E 2 | 2 | 400 m at 4 m/s = 100 s + the climb 20 s |
| 7 | Task 2: the drowned wain | I 2, D 0.5 | 2.5 | sound the ice; ~60 words |
| 8 | Task 3: the frozen boats | I 2, D 1 | 3 | cut a channel; ~130 words + ordinary choice |
| 9 | Folk decides: scouts bring news, or the camp is betrayed once (ambush) | E 2, C 2, D 2, K 1 | 7 | ambush weighted ~40% of players: 3.2 x 1.25 x 0.4 ~ 1.6 |
| | **Chapter total** | E 8, C 6, D 7, K 3, I 6 | **30** | act3 4.4 (its beat 8 is merged into beat 6) |

#### Ch 12: Sigtrygg's Truth (20 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | The truce arrow; cross the frozen fen to Swanholm with Wynstan | E 2, D 1 | 3 | walk-and-talk on the ice |
| 2 | The fire on the island: Sigtrygg's truth | D 5, K 3 | 8 | ~750 words (Scene 9 script) acted slowly |
| 3 | The choice: forgive, reject, kill, or bind him for the King | D 2, K 1 | 3 | major choice ~60 s + reactions |
| 4 | Hrolf's men ambush the truce on the way back | C 3, I 1 | 4 | skirmish 2.4 x 1.25; find Hrolf's mark on an arm-ring |
| 5 | Back at camp | E 1, K 1 | 2 | — |
| | **Chapter total** | E 3, C 3, D 8, K 5, I 1 | **20** | |

#### Ch 13: The Whitestone Hill (36 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | The march; Eydis pleads (if Sigtrygg is captive); the speech in one of four registers | K 1, D 2 | 3 | `cs_ch13_march` 60 s; plea and speech ~250 words + key choice |
| 2 | Deploy: formation, companions, opening tactic | E 2 | 2 | — |
| 3 | Segment 1: the clash on the slope | W 5 | 5 | 4.2 x 1.2 |
| 4 | Faction ally events (Grey Ships, relics, fen archers, huscarls) | K 3 | 3 | up to 4 events x 45 s |
| 5 | Segment 2: hold the centre; parley option | W 5, D 1 | 6 | — |
| 6 | The champion and the break: open melee | C 8 | 8 | champion duel 2.5 x 1.4 = 3.5, plus break melee 3.6 x 1.25 = 4.5 |
| 7 | Segment 3: rout or rally | W 5 | 5 | — |
| 8 | Victory; the Peace of Whitestone, played; Hrolf and Osric flee north | K 1.5, D 2.5 | 4 | `cs_ch13_victory` 90 s + `dlg_ch13_peace` ~225 words with one key choice (30 s) and ~20 s of walking to the table (audit pass 2, F1). The act summary is optional and not counted |
| | **Chapter total** | E 2, C 8, W 15, D 5.5, K 5.5 | **36** | act3 6.4; shown in section 2 as D 5, K 6 (rounded, as in act3 section 10) |

#### Ch 14: The Road North (22 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Muster: which envoys come, which refuse | D 2, K 1 | 3 | one short scene per faction tier |
| 2 | Ride north through Northumbria to the muster points | E 6 | 6 | ~3 km at a canter (9 m/s) with 3 stops and walk-and-talk |
| 3 | The Tees crossing: Hrolf's outpost | C 4 | 4 | large skirmish 3.2 x 1.25 |
| 4 | War council at the map table: choose the route into Haldwick | D 2, I 1, K 1 | 4 | — |
| 5 | The night before: last talks | D 2, E 2, K 1 | 5 | — |
| | **Chapter total** | E 8, C 4, D 6, K 3, I 1 | **22** | |

#### Ch 15: The Siege of Haldwick (35 min)

Ch 15 plays differently on each route, so it is budgeted per route. Every route must land at 35 ± 2 minutes. The chapter row in the main table is the weighted average of the routes (by the expected share of players), rounded so it still totals 35.

| Route | Expected share | Explore / travel | Combat | Stealth | Shield-wall | Dialogue & choices | Cutscenes | Puzzles / investigation | Total |
|---|---|---|---|---|---|---|---|---|---|
| Postern (Oath-Tokens 4+) | 25% | 3 | 6 | 16 | · | 4 | 5 | 1 | **35** |
| Sea-cave (Folk Honoured) | 15% | 3 | 12 | 10 | · | 3 | 5 | 2 | **35** |
| Sea assault (Kin Honoured) | 15% | 3 | 11 | · | 12 | 3 | 6 | · | **35** |
| Full siege (Crown Honoured) | 20% | 2 | 10 | · | 15 | 2 | 5 | 1 | **35** |
| Parley (Great Army Honoured) | 10% | 4 | 8 | 2 | · | 12 | 6 | 3 | **35** |
| Frontal assault (no allies) | 15% | 2 | 14 | · | 12 | 2 | 5 | · | **35** |
| **Weighted average (exact)** | 100% | 2.75 | 9.85 | 5.70 | 6.60 | 3.80 | 5.25 | 1.05 | 35.00 |
| **Budget row (rounded)** | | 3 | 10 | 6 | 6 | 4 | 5 | 1 | **35** |

#### Ch 16: Blood Price (28 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | The burning hall; the same high table (memory echo) | E 2, K 1 | 3 | — |
| 2 | Hrolf: "Same hall. Same fire. Same whelp."; Eydis asks "Together?" | D 1, K 1 | 2 | — |
| 3 | Boss: Hrolf Bone-Breaker, 3 phases | C 10 | 10 | boss 7 min first try x 1.4 |
| 4 | Hrolf's last words | K 1 | 1 | — |
| 5 | The solar: Osric's speech; the hostage (timing and positioning) | D 3, K 1, I 2 | 6 | — |
| 6 | Osric's fate | D 2, K 1 | 3 | major choice |
| 7 | Dawn on the walls: "Who are you now?" | D 1, K 2 | 3 | final choice |
| | **Chapter total** | E 2, C 10, D 7, K 7, I 2 | **28** | |

#### Epilogue: Endings (20 min)

| # | Beat | Minutes by type | Min | Assumptions |
|---|---|---|---|---|
| 1 | Ending cinematic, part 1 | K 5 | 5 | one Timeline of ~300 s |
| 2 | Playable ending vignette: walk Haldwick (or the ship, or the grave) and speak to whoever survived | E 4, D 6 | 10 | up to 6 short talks plus one long talk per ending, ~770 words in all (act4 8.1) |
| 3 | Saga montage: what became of everyone (by flags) | K 4 | 4 | 10–12 cards × ~20 s (≈ 45 words of narration at 150 wpm + 2 s settle); a card advances when its narration ends or on any input |
| 4 | Final image: the rune-stone, or Wynstan closing his book | K 1 | 1 | 60 s |
| | **Chapter total** | E 4, D 6, K 10 | **20** | act4 8.1 |

---

## 4. Side content: the 21 side quests and the optional activities

### 4.1 How "typical" is calculated

For each quest or activity, **Typical = Completionist minutes × take-up**, rounded to the minute.
Take-up is the share of players expected to do it, from three things: whether it is offered on
every route (conditional quests are lower), how close it sits to the main story (companion quests
are higher), and how it is signposted. Overall the typical player does **60%** of the
side minutes, which matches "about 60% of side content".

### 4.2 The 21 side quests

All 21 come from `storyline.md`. None is padding: each one changes a faction, a companion, an
Oath-Token or an ending condition. The last column names the gameplay beat that makes a written
quest into a 3D one.

| # | Quest id | Title | Act | Where | Minutes by type | Completionist | Take-up (typical) | Typical | Added gameplay beat / note |
|---|---|---|---|---|---|---|---|---|---|
| 1 | `sq_thrall` | The Thrall's Bargain | Act I | steading, Jorvik water-gate | E 3, C 3, S 2, D 5, K 1, I 2 | 16 | 75% | 12 | trace the children to Orm's shed by the Jorvik water-gate |
| 2 | `sq_odin` | Odin's Due | Act I | sacred grove | E 2, S 3, D 5, K 2, I 2 | 14 | 60% | 8 | night theft of the captive Tidhelm and pig's blood for the fake |
| 3 | `sq_feud` | Bjarki's Blood-Feud | Act I | steading, the ford, the district Thing | E 1.5, C 5, D 4.5, K 1 | 12 | 28% | 3 | only if `bjarki_dead` (~35% of players) x 80% take-up |
| 4 | `sq_boar` | The Boar of Hagwood | Act I | Hagwood | E 4, C 5, D 5, K 2, I 2 | 18 | 85% | 15 | tracking the boar (spoor, wind, bait); carving the stone with Hallvard |
| 5 | `sq_cliffs` | Haldwick's Shadow | Act I | Haldwick cliffs | E 3, C 2, S 5, D 4, K 2 | 16 | 70% | 11 | sail-and-climb approach past Osric's patrols |
| 6 | `sq_hoard` | The Silver Hoard | Act I | Wealdham | E 2, D 5, K 1, I 4 | 12 | 55% | 7 | read the bounds, the church plate and the layers of the hoard pit |
| 7 | `sq_relic` | The Bishop's Relic | Act II | Cyneburh | E 2, C 1, S 1, D 5, K 1, I 3 | 13 | 55% | 7 | track the thief through the burh by questioning the market |
| 8 | `sq_wager` | The Thegn's Wager | Act II | Cyneburh | E 4, C 3, D 5, K 1, I 1 | 14 | 70% | 10 | horse race course, drinking game and wrestling bout |
| 9 | `sq_hostages` | The Danish Hostages | Act II | Cyneburh | E 2, C 2, D 5, K 1, I 1 | 11 | 50% | 6 | catch the steward Heahmund in the act |
| 10 | `sq_letters` | Letters for Leofrun | Act II | Cyneburh | E 4, S 2, D 10, K 2, I 2 | 20 | 85% | 17 | 4 secret meetings; memory dialogue puzzles fed by Haldwick memories |
| 11 | `sq_hermit` | The Hermit Priest | Act II | Selwood Forest | E 4, C 3, D 6, K 1, I 2 | 16 | 65% | 10 | find the hermitage; wolves in Selwood |
| 12 | `sq_border` | The Border Court | Act II | Thornford | E 2, D 6, K 1, I 4 | 13 | 50% | 7 | investigation: boundary stones, two witnesses, a forged tally |
| 13 | `sq_ferry` | The Ferryman's Toll | Act III | fen crossings | E 3, C 3, D 5, K 1, I 1 | 13 | 70% | 9 | if `spared_saxon_boy`, Wulfmaer leads the outlaws and recognises you |
| 14 | `sq_fever` | Fever in the Fens | Act III | Holm (Danish island) | E 3, C 2, S 5, D 4, K 1, I 1 | 16 | 80% | 13 | night infiltration of the herb island |
| 15 | `sq_eydis` | Eydis's Choice | Act III | Danish winter camp | E 2, C 3, S 3, D 5, K 1 | 14 | 54% | 8 | needs Kin Trusted (~60% of players) x 90% take-up |
| 16 | `sq_coin` | The Coin of Two Kings | Act III | fen market | E 3, C 2, D 4, K 1, I 5 | 15 | 55% | 8 | weigh and compare coins; find the moneyer's dies |
| 17 | `sq_raven` | The Raven-Feeder | Act III | deep fens | E 2, C 5, D 4, K 1, I 1 | 13 | 50% | 7 | fog boss, or talk him down in Norse |
| 18 | `sq_gospel` | The Heron Gospel (was "The Lost Psalter") | Act III | fen market | E 2, S 2, D 4, K 1 | 9 | 32% | 3 | only if `monastery_burned` (~40%) x 80% take-up |
| 19 | `sq_oaths` | The Old Oaths | Act IV | Wear-mouth, the Tees, Haldwick village | E 8, C 6, D 9, K 3, I 2 | 28 | 80% | 22 | three retainers (Beorhtel, Ecca and Ebba, Wulfgar), ~8 min each, + 4 min reunion |
| 20 | `sq_ships` | Ships for Silver | Act IV | Frisa-wic (Tyne mouth) | E 2, C 2, D 6, K 1, I 1 | 12 | 60% | 7 | find Radbod's slave ledger for the blackmail route |
| 21 | `sq_runaway` | Hrolf's Thrall | Act IV | outside Haldwick | E 2, C 4, S 1, D 3, K 1 | 11 | 60% | 7 | protect Cola from Hrolf's hunters at night |
| | | **All 21 side quests** | | | E 60.5, C 51, S 24, D 109.5, K 27, I 34 | **306** | 64% | **197** | |

**Completionist routes.** Four pieces depend on earlier choices that exclude other content:
SQ3 needs `bjarki_dead` (12), SQ18 needs `monastery_burned` (9), SQ15 needs Kin Trusted at the thaw
(14) and Sigtrygg's flashback needs `a3_sigtrygg_forgiven` (6). A completionist who opens none of
them still has **900 minutes (15.0 h)**; one who opens all has 941 (15.7 h). "About 15 hours" holds
on every route (audit pass 2, F14 corrected the earlier 879, which left out SQ15).

### 4.3 Optional activities per region

Activities are finite and authored: each instance is a small piece of story with a named person
or place, and none repeats endlessly. **Only the authored instances count toward the budget**;
anything a player repeats after that is free play and is never counted.

| Code | Act | Activity | Region | Minutes by type | Completionist | Take-up (typical) | Typical | Why it belongs in the story |
|---|---|---|---|---|---|---|---|---|
| A1 | Act I | Hall and hearth conversations (7 prototype talks per player + W5 Hallbjorn and S4 Asgeir, audit pass 2) | steading | D 18, K 2 | 20 | 60% | 12 | backstory: Ragnhild, the night Sigtrygg found you, Wynstan's name for you |
| A2 | Act I | Saga flashback: the Pictish fort (879) | steading (told by Hallbjorn) | W 3, C 2, K 1 | 6 | 50% | 3 | plays the deed Sigtrygg boasts of in his Yule toast |
| A3 | Act I | Hnefatafl with Sigtrygg (3 games) | steading | I 4, D 1 | 5 | 40% | 2 | each game unlocks one memory Sigtrygg will not tell outright (seeds Ch 12) |
| A4 | Act I | Hagwood hunts (3 authored hunts) | Hagwood | E 2, C 3 | 5 | 40% | 2 | pelts and meat for the steading; wolves threatening Wealdham sheep (Folk) |
| A5 | Act I | Yule games: stone-skimming on the ice, knife-throwing, practice bouts | steading | I 2, C 2 | 4 | 50% | 2 | Eydis rivalry (bond); Kolbeinn's training (callback Ch 2) |
| B1 | Act II | Court conversations (Wynstan, Beornoth, Leofrun, the King's evening audiences; Cuthwine/Saebald and Hereswith added in audit pass 2) | Cyneburh | D 13, K 1 | 14 | 60% | 8 | Crown and Church trust; Eadric's doubts |
| B2 | Act II | Tafl at the King's table (2 games) | Cyneburh | I 4, D 1 | 5 | 40% | 2 | Eadric learned tafl from a Danish hostage; he tests how you think |
| B3 | Act II | Defend the Somerset farms (2 raider incursions) | Somerset | E 2, C 5, D 1 | 8 | 40% | 3 | Folk standing; some raiders know Eydis |
| B4 | Act II | Reading lessons and Haldwick memories (collectibles) | Cyneburh | E 2, I 2, D 1 | 5 | 40% | 2 | each memory found adds a dialogue option in Letters for Leofrun |
| C1 | Act III | Build the Fen Kingdom: 5 extra recruit and supply tasks | fens | E 3, I 4, D 2, C 1 | 10 | 50% | 5 | more troops and supplies at Whitestone |
| C2 | Act III | Danish supply-boat raids and village defence (3 authored) | fens | E 2, C 6, S 2 | 10 | 40% | 4 | Folk and Crown; weakens the Danish reserve |
| C3 | Act III | Fowling and eel-traps with the fen-folk | fens | E 2, I 2 | 4 | 40% | 2 | feeds the camp (Folk); Mildgyth's stories |
| C4 | Act III | Fen campfire conversations (10 talks; talks 7–10 added in audit pass 2) | Hartsey camp | D 10 | 10 | 60% | 6 | companions react to Sigtrygg's truth |
| D1 | Act IV | Campfire conversations on the road north (talks 10–12 added in audit pass 2) | Northumbria | D 10, K 1 | 11 | 60% | 7 | last chance to settle bonds before the finale |
| D2 | Act IV | Clear Hrolf's outposts (2 beyond the required Tees crossing) | Northumbria | E 2, C 5, S 1 | 8 | 40% | 3 | fewer defenders on the walls in Ch 15 |
| D3 | Act IV | Eadwulf's rune-stone: gather the words for your father's memorial | Northumbria | E 2, I 1, D 1 | 4 | 40% | 2 | the stone appears in the Lord and Hall endings |
| | | **All activities** | | E 17, C 24, S 3, W 3, D 58, K 5, I 19 | **129** | 50% | **65** | |

**Why the activities grew (audit pass 2).** Holding chapters under the 65% D+K ceiling (7.4) moved
spoken lines off the critical path. Those lines were not cut: they became 15 minutes of new talks
with named speakers, subjects and choices (side-content 4.1, 6.1, 8 and act3 7.10, act4 9.4).

Rules for activities:
- Each one must change something the story notices: a bond, a faction, a memory, troops in a later
  battle, or a line in the epilogue (the right-hand column).
- None is required, and none blocks the critical path.
- No collect-ten-of-X tasks. The Haldwick memories (B4) are 12 hand-placed objects, each with a
  short memory scene and a payoff in Letters for Leofrun.

### 4.4 Side content per act

| Act | Side quests | Quest minutes (typical / all) | Activities (typical / all) | Scheduled companion content (typical / all) | Side total (typical / all) |
|---|---|---|---|---|---|
| Act I | SQ1–SQ6 (6) | 56 / 88 | 21 / 40 | 0 / 0 | 77 / 128 |
| Act II | SQ7–SQ12 (6) | 57 / 87 | 15 / 32 | 11 / 18 (SQ-R1 7 / 12; Leofrun's memory 4 / 6) | 83 / 137 |
| Act III | SQ13–SQ18 (6) | 48 / 80 | 17 / 34 | 2 / 6 (Sigtrygg's flashback) | 67 / 120 |
| Act IV | SQ19–SQ21 (3) | 36 / 51 | 12 / 23 | 0 / 0 | 48 / 74 |
| **Total** | **21** | **197 / 306** | **65 / 129** | **13 / 24** | **275 / 459** |

Side content type mix (all 459 minutes): Explore / travel 81.5, Combat 77, Stealth 31, Shield-wall 3,
Dialogue & choices 176.5, Cutscenes 35, Puzzles / investigation 55.

**Scheduled companion content (audit pass 2).** Three items moved from the reserve list (8.3) to the
schedule and are built and counted: SQ-R1 The Changed Watch (Cenwulf), Leofrun's memory of the night
Haldwick fell, and Sigtrygg's flashback of the night he found Aldric (forgive path only). Beats,
assumptions and flags are in side-content 11. Each gives a companion who had no playable content of
their own a scene the story reads later.

---

## 5. Master table: critical path, typical, completionist

| Section | Critical path | Typical | Completionist |
|---|---|---|---|
| Prologue: The Night of Wolves | 35 | 35 | 35 |
| Ch 1: Ulfr Sigtryggsson | 24 | 24 | 24 |
| Ch 2: The Monastery Raid | 30 | 30 | 30 |
| Ch 3: The Old Man in Chains | 22 | 22 | 22 |
| Ch 4: The Spear-Thing | 28 | 28 | 28 |
| Ch 5: The Ford at Ashby Ridge | 26 | 26 | 26 |
| Act I side quests (6) | 0 | 56 | 88 |
| Act I activities | 0 | 21 | 40 |
| **Act I subtotal (Ch 1–5 + Act I side content; the Prologue is counted on its own row)** | **130** | **207** | **258** |
| Ch 6: Heathen in a Christian Hall | 21 | 21 | 21 |
| Ch 7: The Ealdorman's Welcome | 25 | 25 | 25 |
| Ch 8: The King's Errand | 24 | 24 | 24 |
| Ch 9: Proof | 30 | 30 | 30 |
| Ch 10: Twelfth Night | 26 | 26 | 26 |
| Act II side quests (6) | 0 | 57 | 87 |
| Act II activities | 0 | 15 | 32 |
| Act II scheduled companion content (SQ-R1, Leofrun's memory) | 0 | 11 | 18 |
| **Act II subtotal** | **126** | **209** | **263** |
| Ch 11: The Fen Kingdom | 30 | 30 | 30 |
| Ch 12: Sigtrygg's Truth | 20 | 20 | 20 |
| Ch 13: The Whitestone Hill | 36 | 36 | 36 |
| Act III side quests (6) | 0 | 48 | 80 |
| Act III activities | 0 | 17 | 34 |
| Act III scheduled companion content (Sigtrygg's flashback) | 0 | 2 | 6 |
| **Act III subtotal** | **86** | **153** | **206** |
| Ch 14: The Road North | 22 | 22 | 22 |
| Ch 15: The Siege of Haldwick | 35 | 35 | 35 |
| Ch 16: Blood Price | 28 | 28 | 28 |
| Act IV side quests (3) | 0 | 36 | 51 |
| Act IV activities | 0 | 12 | 23 |
| **Act IV subtotal** | **85** | **133** | **159** |
| Epilogue: Endings | 20 | 20 | 20 |
| **GRAND TOTAL (minutes)** | **482** | **about 757** | **941** (900 on the merciful route, 4.2) |
| **GRAND TOTAL (hours)** | **8.0 h** | **12.6 h** | **15.7 h** (15.0 h) |

### 5.1 Per-act summary

| Act | Critical path | Side quests (typical / all) | Activities (typical / all) | Scheduled companion (typical / all) | Typical | Completionist | Typical hours | Completionist hours |
|---|---|---|---|---|---|---|---|---|
| Prologue | 35 | 0 / 0 | 0 / 0 | 0 / 0 | 35 | 35 | 0.58 | 0.58 |
| Act I | 130 | 56 / 88 | 21 / 40 | 0 / 0 | 207 | 258 | 3.45 | 4.30 |
| Act II | 126 | 57 / 87 | 15 / 32 | 11 / 18 | 209 | 263 | 3.48 | 4.38 |
| Act III | 86 | 48 / 80 | 17 / 34 | 2 / 6 | 153 | 206 | 2.55 | 3.43 |
| Act IV | 85 | 36 / 51 | 12 / 23 | 0 / 0 | 133 | 159 | 2.22 | 2.65 |
| Epilogue | 20 | 0 / 0 | 0 / 0 | 0 / 0 | 20 | 20 | 0.33 | 0.33 |
| **Total** | **482** | **197 / 306** | **65 / 129** | **13 / 24** | **757** | **941** | **12.62** | **15.68** |

The act documents report their own act totals without the scheduled companion column (act2 12.2:
198 / 245; act3 section 10: 151 / 200); adding it gives the rows above.

---

## 6. Pacing curve

Intensity is how hard the chapter pushes the player (action, tension, emotional weight):
1 = calm, 3 = build, 5 = peak. The rule for 10+ hours that do not drag: **never more than two peak
chapters in a row without a calm beat or a hub**, and **every act opens calm** so the player can
breathe, explore and pick up side content.

| Chapter | Minutes | Intensity (1 calm – 5 peak) | Shape | Breathing room after it |
|---|---|---|---|---|
| Prologue: The Night of Wolves | 35 | 4 ■■■■□ | build → peak | none (keeps momentum) |
| Ch 1: Ulfr Sigtryggsson | 24 | 3 ■■■□□ | build | Winter hub (`hub_winter`): side quests and hearth talks |
| Ch 2: The Monastery Raid | 30 | 4 ■■■■□ | peak | none (keeps momentum) |
| Ch 3: The Old Man in Chains | 22 | 3 ■■■□□ | build | Spring hub (`hub_spring`) |
| Ch 4: The Spear-Thing | 28 | 3 ■■■□□ | build | none (keeps momentum) |
| Ch 5: The Ford at Ashby Ridge | 26 | 5 ■■■■■ | peak | Act break; Ch 6 is deliberately calm |
| Ch 6: Heathen in a Christian Hall | 21 | 2 ■■□□□ | calm | Cyneburh hub opens (Act II side quests) |
| Ch 7: The Ealdorman's Welcome | 25 | 3 ■■■□□ | build | none (keeps momentum) |
| Ch 8: The King's Errand | 24 | 4 ■■■■□ | build | Cyneburh hub (Letters for Leofrun, Hermit Priest) |
| Ch 9: Proof | 30 | 4 ■■■■□ | peak | none (keeps momentum) |
| Ch 10: Twelfth Night | 26 | 5 ■■■■■ | peak | Act break into the Fen hub |
| Ch 11: The Fen Kingdom | 30 | 2 ■■□□□ | calm | Fen hub stays open until Ch 13 |
| Ch 12: Sigtrygg's Truth | 20 | 3 ■■■□□ | emotional peak | Fen hub (Act III side quests) |
| Ch 13: The Whitestone Hill | 36 | 5 ■■■■■ | peak | Act break; Ch 14 is the road-north hub |
| Ch 14: The Road North | 22 | 3 ■■■□□ | calm → build | Northumbria opens (Old Oaths, Ships for Silver) |
| Ch 15: The Siege of Haldwick | 35 | 5 ■■■■■ | peak | none (keeps momentum) |
| Ch 16: Blood Price | 28 | 5 ■■■■■ | peak | none (keeps momentum) |
| Epilogue: Endings | 20 | 1 ■□□□□ | calm | — |

Where the breathing room is:

| Hub | Opens after | Closes at | Critical-path minutes inside it | Optional minutes it holds (all) |
|---|---|---|---|---|
| Winter hub, steading (`hub_winter`) | Ch 1 | Ch 2 | ~2 | Act I side quests SQ1–SQ4 and activities A1–A5 |
| Spring hub, steading (`hub_spring`) | Ch 3 | Ch 4 | ~2 | SQ1, SQ3–SQ6 and the spring talks |
| Cyneburh (Act II) | Ch 6 | Ch 10 | ~2 per visit | SQ7–SQ12, B1–B4 |
| The Fens, Hartsey camp (Act III) | Ch 11 | Ch 13 | Ch 11 is the hub chapter | SQ13–SQ18, C1–C4 |
| Northumbria road (Act IV) | Ch 14 | Ch 15 | Ch 14 is the hub chapter | SQ19–SQ21, D1–D3 |

Other pacing rules:
- No cutscene longer than 5 minutes without player input, except the end-of-act summary (Ch 5)
  and the ending (Epilogue).
- Dialogue scenes offer a choice or an action at least every 90 seconds.
- Every chapter has 2–4 checkpoints and ends at a natural stopping point (a save and a chapter card).
- After each act's finale the next chapter starts calm (Ch 6, Ch 11, Ch 14).

---

## 7. How we will measure it

### 7.1 In-game telemetry (built into every playtest build)

A `PlaytimeTracker` service (one object that survives scene loads) records time per chapter and
per gameplay type. The gameplay systems tell it what the player is doing:

| System | Reports type |
|---|---|
| Free movement in a hub or level, maps, menus | E (menus also tagged `menu`) |
| Combat director (any fight, duel, boss) | C |
| Stealth director | S |
| Shield-wall director | W |
| Dialogue runner (lines and choices) | D |
| Cutscene player (Timeline) | K |
| Investigation board, puzzles, mini-games (tafl, rune-reading) | I |

What it records, per chapter, per quest and per activity:
- **Active minutes per type.** Uses unscaled time; stops while paused and while the window is not
  focused. **Idle** (logged separately and excluded) is counted only (a) in the gameplay modes
  (E, C, S, W, I; riding, punting and skating count as E) after 60 seconds without input, or (b) at
  a choice prompt left untouched for more than 60 seconds. **Cutscene (K) and dialogue (D) time
  always counts as played**, because a long cutscene or voiced scene needs no input (amended in the
  technical review, unity-technical-design 5.20 and T-13; no minute in this budget changes).
- **Deaths and retries** per checkpoint, and time lost to retries.
- **Choice dwell time** per choice.
- **Skips:** cutscenes skipped, dialogue lines skipped.
- **Travel:** each travel segment's distance and time, and the **longest stretch with no content**
  (no line, event, enemy or pickup).
- **Quests and activities** started, finished and abandoned.

Each session writes one JSON-lines file to the player's save folder
(`Application.persistentDataPath/telemetry/`). Nothing is sent over the network; external
playtesters opt in and hand the file over. A small editor tool merges files and prints the tables
in this document with **measured** numbers next to the **budget**.

Chapter, quest and activity ids in telemetry are the ids in the story bible (`ch7`, `sq_letters`,
`a3_task_2` …), so measured and budgeted rows line up.

### 7.2 Playtest protocol

| Stage | Build | Testers | What we measure |
|---|---|---|---|
| Grey-box chapter tests | one chapter, placeholder art | 5 per chapter | chapter minutes and type mix against section 3 |
| Act tests | one full act with its hub | 8 per act, new players each time | critical path and side minutes per act |
| Full-game tests | whole game | 6 players over about 3 sessions each | critical path, typical and completionist totals |

- **Tester mix:** a third action-RPG veterans, a third story-first players, a third casual players.
  All on Normal; two extra testers per act on Story difficulty to check the low end.
- **Instructions:** "Play as you would at home." Testers are not told the target times and are not
  asked to hurry or to do side content.
- **Observers** note confusion, getting lost and boredom, and ask after each session: "Where did it
  drag? Where did you want more?"
- **Reporting:** medians, not averages (one lost player should not move the number), plus the 25th
  and 75th percentiles.

**Pass criteria**

| Measure | Target | Pass if |
|---|---|---|
| Each chapter, critical path | section 2 | median within ±15% |
| Each act, critical path | section 5.1 | median within ±10% |
| Critical path, whole game | 482 min | median **465**–540 min (floor raised from 450 in audit pass 2, F4) |
| Typical playthrough | about 757 min | median ≥ 660 min, and **25th percentile ≥ 600 min (10 h)** |
| Completionist | 900–941 min (route-dependent, 4.2) | median 840–990 min |
| Padding (7.3) | 0 | ≤ 5% of measured minutes in any chapter |

The **hard requirement** (at least 10 hours of gameplay) is checked on the typical playthrough after
padding is removed: three quarters of full-game testers must reach 600 content minutes.

### 7.3 What counts as padding

A minute counts toward the budget only if the player is **deciding, performing a skill, learning
something new about the story or a character, or exploring a space where something can still be
found within about 30 seconds**. The following are padding and are **subtracted** from measured
playtime before we check the targets:

1. **Empty travel:** more than 90 seconds on the critical path (60 seconds in side content) with no
   line, event, enemy, pickup or story view.
2. **Backtracking** through a space already cleared with nothing new in it (new dialogue, enemies or a
   changed state make it content again).
3. **Grind:** being made to repeat identical content to progress (re-fighting the same encounter for
   reasons other than death, collect-N tasks, farming silver or XP to pass a gate).
4. **Unskippable waits:** timers, long lifts or doors, loading hidden behind slow walks of more
   than 20 seconds.
5. **Excess retries:** retries after the third on the same checkpoint (this signals a tuning
   problem; the time is not counted, and the encounter is rebalanced).
6. **Repeats:** the same text or cutscene seen a second time.
7. **Idle time:** no input for more than 60 seconds **in a gameplay mode (E, C, S, W, I) or at a
   choice prompt**; watching a cutscene or listening to dialogue is never idle (7.1 as amended).

If a chapter fails the padding check, the fix is to shorten distances, add walk-and-talk or fast
travel, or cut, never to add filler to keep the minutes.

### 7.4 What happens when a measurement misses

| Result | Action |
|---|---|
| Chapter more than 15% short | add the chapter's planned optional beat from section 3, or a beat from the reserve list (8.3) |
| Chapter more than 15% long | cut travel first, then dialogue words, then encounter length |
| Typical 25th percentile under 600 min | improve signposting of side content first (take-up), then add reserve content |
| Dialogue and cutscenes above **45% in an act** (act-level cap), or above **65% in a chapter** (chapter ceiling) | cut words or move them into the counted optional talks (A1, B1, C4, D1); do not add combat to dilute. **Named exceptions to the chapter ceiling:** Ch 12 (the confession) and the Epilogue (audit pass 2, F1) |
| A chapter's spoken words more than 10% over its ceiling ((D × 128) + (K × 90)) | the SagaImporter validator fails the import (unity-technical-design); move the surplus lines into an optional talk, never delete written work unread (audit pass 2, F2) |

**Act-level D+K after audit pass 2:** Prologue + Act I 44.2%, Act II 40.5%, Act III 39.5%, Act IV
(Ch 14–16) 37.6%. The Epilogue (80%) stands outside the acts and is a named exception; with it,
the last 105 minutes are 45.8%. Chapter ceiling: every
chapter is under 65% except Ch 12 (65%) and the Epilogue (80%), the two named exceptions. Ch 6 is 57%.

**Known over-runs (accepted).** Act III Ch 11 beat B-2 (the betrayal branch) runs about +0.4 weighted
minutes over its row; it stays inside the ±15% branch rule (act3 4.5).

---

## 8. Content added to reach the targets

`storyline.md` estimates "about 7 hours of main story" (its first line) and 3.5–5 hours of side
quests. As written, its chapter beats come to about **420 minutes** of critical path
in a 3D game. To reach 480 minutes (482 after audit pass 2) and keep it real content, this plan adds the beats below.
All of them are faithful to the story: they show events the storyline only mentions, or they
turn a sentence ("the hall burns") into a played sequence.

### 8.1 Added to the critical path (60 minutes)

| Where | What is added | Source | Minutes |
|---|---|---|---|
| Prologue | Playable 871 and 875 montage: sword lesson, Norse lesson, Eydis's knife, training shield-wall | already in the prototype (pro_montage_871, pro_training, pro_montage_875) | 5 |
| Ch 2 | Landing gauntlet; the grey lay-brother (Cenwulf) at the gate; the monk with the child | already in the prototype (ch2_landing, ch2_gatefield) | 4 |
| Ch 4 | Jorvik camp visits and the market (the psalter); gathering arguments for the Thing | already in the prototype (ch4_camp_menu and visits) | 5 |
| Ch 5 | March south: the burned village and the captured scout Cuthwine | already in the prototype (ch5_road, ch5_village, ch5_scout) | 5 |
| Ch 6 | Beornoth's yard test (teaches the Saxon fighting style) | new | 2 |
| Ch 7 | Night pursuit of the cupbearer and a fight with the steward's men | new (expands the "mini investigation") | 4 |
| Ch 8 | Ride to Somerset and the raider pickets on the road | new | 5 |
| Ch 9 | The Witan as an evidence puzzle: order the proof, answer Osric's rebuttals | new (expands "present your case") | 3 |
| Ch 10 | Hold the hall door; fight a route through the burning burh | new (expands "the hall burns") | 6 |
| Ch 11 | Secure the fen camp (foraging party) and three required supply tasks | new (makes the hub playable) | 8 |
| Ch 12 | Hrolf's men ambush the truce on the way back | new (shows Hrolf's plan to kill Sigtrygg) | 3 |
| Ch 14 | The Tees crossing outpost and the map-table war council | new | 6 |
| Epilogue | Playable ending vignette instead of a slideshow only | new | 4 |
| Ch 6, Ch 13 (audit pass 2) | Ch 6: the fyrd drill (W 1) and the walked baptism procession; Ch 13: the Peace of Whitestone played instead of watched | new (F1, F11) | 2 |
| | **Total added to the critical path** | | **62** |

Four of these (Prologue, Ch 2, Ch 4, Ch 5) are **already written in the prototype**, so they cost
mostly level and animation work, not writing.

### 8.2 Added side content

| What | Minutes (all) | Source |
|---|---|---|
| 3D gameplay beats inside the 21 existing side quests (last column of 4.2) | the quests total 306 min against the storyline's 210–300 min estimate | `storyline.md` quests; the 6 Act I quests are already written in the prototype |
| **Optional activities** A1–A5, B1–B4, C1–C4, D1–D3 (section 4.3) | **129** | new; A1 (the hub talks) is already written in the prototype (`hub_w_*`, `hub_s_*`); audit pass 2 added 15 minutes of talks carrying lines moved off the critical path |
| **Scheduled companion content** (section 4.4; side-content 11) | **24** | moved from the reserve list in audit pass 2 (F4): SQ-R1 The Changed Watch (the one new side quest, Cenwulf's), Leofrun's memory, Sigtrygg's flashback |

Apart from SQ-R1, no new side quests are invented. The activities give each region repeat visits a purpose
(hunting, tafl, defending villages, building the fen camp, memorials) and every one feeds a story
system.

### 8.3 Reserve list (only if playtests come in short)

Audit pass 2 (F4) moved three items to the schedule (section 4.4; built in M6 as planned content,
not contingency): **Leofrun's memory** (6), **Sigtrygg's flashback** (6) and **SQ-R1 The Changed
Watch** (12). Placements follow this list and world-and-hubs 12.3. What remains in reserve, in order
of preference:

| Reserve item | Where | Minutes | Why it fits |
|---|---|---|---|
| Holmgang circuit at the Jorvik Thing-field: three bouts against named Danes | Ch 4 / Act IV Jorvik visit | 10 | holmgang is a core system; raises Great Army standing |
| Eydis's raid on a Wessex burh, played from her side (if `a2_eydis_freed`) | Act III thaw hub (H4), before SQ15 | 8 | shows her doubts about Hrolf's war |
| A second Fen camp defence wave if Folk is low | Ch 11 / thaw (H4, Sedgeholt) | 5 | makes the Folk consequence bigger |
| **Total in reserve** | | **23** | |

| Scheduled (no longer reserve) | Where | Minutes (all / typical) |
|---|---|---|
| Leofrun's own short playable memory of the night Haldwick fell | Act II, after SQ10 meeting 3 (H3) | 6 / 4 |
| Sigtrygg's tale of the night he found you, playable as a flashback (forgive path only) | Act III thaw, the Hartsey hearth (H4) | 6 / 2 |
| SQ-R1 The Changed Watch (Cenwulf) | Act II, after Ch 7 (H3) | 12 / 7 |

---

## 9. Final verification (fresh-eyes pass)

A last independent pass re-added every beat table in the act documents and side-content.md with a
script, instead of reading the totals written under them. Branching tables (Ch 3 routes, Ch 8 and
Ch 10 branches, the six Ch 15 routes, SQ2, SQ3, SQ11, SQ14, SQ17, SQ18, SQ19, D1) were checked
route by route: shared beats plus one route's beats.

| Measure | Re-measured | Brief's floor | Margin | How it was measured |
|---|---|---|---|---|
| Critical path | **482 min (8.0 h)** | 450 | +32 (+7%) | 18 beat sheets (Prologue, Ch 1–16, Epilogue) in act1–act4; all six Ch 15 routes are 35, so the route average is exact |
| Typical | **756–757 min (12.6 h)** | 660 | +96 (+15%) | 482 + Σ(completionist × take-up) over 21 quests and 16 activities (sections 4.2, 4.3) + 13 scheduled companion minutes; 756.1 unrounded, 757 with each row rounded half-up |
| Completionist | **900–941 min (15.0–15.7 h)** | 840 | +60 to +101 | 482 + 306 quest + 129 activity + 24 scheduled minutes = 941; 900 for a run that cannot open SQ3, SQ15, SQ18 or the flashback |

Results:
- Every chapter beat sheet adds up to its row in section 2, by minutes and by type; the act
  documents' own act totals (act1 165 / 242 / 293, act2 198 / 245, act3 151 / 200, act4 105 / 153 /
  179) agree with section 5.1.
- Every side-content heading's minutes equal the completionist column of 4.2 and 4.3.
- No content had to be added: all three floors are met with the margins above. The reserve list
  (8.3, 23 minutes) stays in reserve.
- Fixed in this pass: a duplicated header row in 4.4, and the "Act I subtotal" labels in sections 2
  and 5, which now say that the Prologue is counted on its own row (the subtotal is Ch 1–5).
- The faction model v2 (story bible 7.5) was re-run against the current documents: all six endings
  and both uneasy variants are reached (random play: Red Ground 3.4%, Kinslayer 1.2%, Hall 8.6%,
  Wolf Alone 3.8%, Lord 19.8% + uneasy 20.5%, Jarl 29.9% + uneasy 12.8%; each ending is reached by
  65–100% of runs that aim for it).

