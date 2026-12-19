# The Wolf of Two Bloods: Prologue and Act I Mission Design

**Status:** mission design, version 1 (Unity planning). **Owner:** design.
**Covers:** the Prologue "The Night of Wolves" (Haldwick 867, plus the playable montage years 871
and 875) and Act I, Chapters 1 to 5, as levels for a third-person 3D action RPG built in
**Unity 6 (URP)**, planned so it can be upgraded to Unity 7 later.

**Binding sources.** Names, ids, dates, flags and canon come from
[`story-bible.md`](story-bible.md). Minutes come from [`playtime-budget.md`](playtime-budget.md)
(sections 1 to 3). If this file disagrees with either of them, those files win, except for the
deliberate changes listed in [section 11](#11-canon-and-budget-changes-made-in-this-document),
which need sign-off.

**Story and dialogue sources** (all are ported, not rewritten):

| Short name | File | What it gives this document |
|---|---|---|
| prototype | `game/js/content/prologue.js`, `ch1.js` to `ch5.js`, `hubs.js`, `sidequests_act1.js` | every scene, line, choice and flag of the Prologue and Act I |
| scripts | `dialogue-scripts.md` | Scenes 1 to 5 (Prologue A to E, Yule, the Monk, the Old Man, the Boar's Head) |
| storyline | `storyline.md` | the chapter outlines and the 21 side quests |
| combat | `combat-and-skills.md` | controls, stats, holmgang, stealth, shield-wall rules |
| engine | `game/ENGINE.md` | story wiring, mission ids and the enemy roster of the prototype |

Every scene below is tagged **"ports from `<file>:<scene id>`"** or **"new"**. "Ports" means the
lines, choices, flags and effects are kept; narration (`[N]`) becomes staging, camera and
gameplay; the line count may be trimmed to the target given (see [section 2.3](#23-voiced-word-budget-and-the-trim-rule)).

---

## Contents

1. [The answer in one table](#1-the-answer-in-one-table)
2. [Shared rules for every Act I mission](#2-shared-rules-for-every-act-i-mission)
3. [Adapting combat-and-skills.md to real-time third person](#3-adapting-combat-and-skillsmd-to-real-time-third-person)
4. [Prologue: The Night of Wolves](#4-prologue-the-night-of-wolves)
5. [Chapter 1: Ulfr Sigtryggsson](#5-chapter-1-ulfr-sigtryggsson)
6. [Chapter 2: The Monastery Raid](#6-chapter-2-the-monastery-raid)
7. [Chapter 3: The Old Man in Chains](#7-chapter-3-the-old-man-in-chains)
8. [Chapter 4: The Spear-Thing](#8-chapter-4-the-spear-thing)
9. [Chapter 5: The Ford at Ashby Ridge](#9-chapter-5-the-ford-at-ashby-ridge)
10. [The winter and spring hubs: where Act I side content sits](#10-the-winter-and-spring-hubs-where-act-i-side-content-sits)
11. [Canon and budget changes made in this document](#11-canon-and-budget-changes-made-in-this-document)
12. [Open questions](#12-open-questions)
13. [New flags](#13-new-flags)

---

## 1. The answer in one table

Every chapter's beats add up exactly to its row in `playtime-budget.md` section 2. Type codes:
**E** explore / travel (menus and hub transit are reported separately, not counted), **C** combat, **S** stealth, **W** shield-wall, **D** dialogue and
choices, **K** cutscenes, **I** puzzles and investigation.

| Chapter | Year, season | E | C | S | W | D | K | I | **Critical path (min)** | Intensity (1–5) |
|---|---|---|---|---|---|---|---|---|---|---|
| Prologue: The Night of Wolves | Oct 867; spring 871; summer 875 | 7 | 5 | 6 | 3 | 6 | 7 | 1 | **35** | 4 |
| Ch 1: Ulfr Sigtryggsson | Yule 882 | 5 | 4 | 0 | 0 | 9 | 5 | 1 | **24** | 3 |
| Ch 2: The Monastery Raid | early spring 883 (Lent) | 4 | 9 | 0 | 0 | 7 | 5 | 5 | **30** | 4 |
| Ch 3: The Old Man in Chains | spring 883 | 3 | 1 | 6 | 0 | 7 | 4 | 1 | **22** | 3 |
| Ch 4: The Spear-Thing | Midsummer 883 | 6 | 1 | 7 | 0 | 8 | 4 | 2 | **28** | 3 |
| Ch 5: The Ford at Ashby Ridge | mid-August 883 | 4 | 3 | 0 | 8 | 6 | 5 | 0 | **26** | 5 |
| **Prologue + Act I** | | **29** | **23** | **19** | **11** | **43** | **30** | **10** | **165** | |

Side content placed by this document (minutes and take-up are the budget's, section 4):

| Content | Where it unlocks | Completionist | Typical |
|---|---|---|---|
| SQ1 `sq_thrall` | winter and spring hubs | 16 | 12 |
| SQ2 `sq_odin` | winter hub | 14 | 8 |
| SQ3 `sq_feud` (only if `bjarki_dead`) | winter and spring hubs | 12 | 3 |
| SQ4 `sq_boar` | winter and spring hubs | 18 | 15 |
| SQ5 `sq_cliffs` (needs `met_cenwulf`) | spring hub | 16 | 11 |
| SQ6 `sq_hoard` | spring hub | 12 | 7 |
| A1 hearth talks (`hub_w_*`, `hub_s_*`; 9 per player incl. W5 `hub_w_hallbjorn` and S4 `hub_s_asgeir`, audit pass 2) | both hubs | 20 | 12 |
| A2 Pictish fort flashback (879) | winter hub (Hallbjorn) | 6 | 3 |
| A3 hnefatafl with Sigtrygg (3 games) | both hubs | 5 | 2 |
| A4 Hagwood hunts (3) | both hubs | 5 | 2 |
| A5 Yule games | Ch 1 and winter hub | 4 | 2 |
| **Act I side content** | | **128** | **77** |

**Prologue + Act I totals:** critical path **165 min**; typical **242 min** (165 + 77);
completionist **293 min** (165 + 128). These match the budget (Act I typical 207 and
completionist 258, plus the 35-minute Prologue).

Hub transit (about 2 minutes per hub visit) and time spent in menus are **not** counted in any
chapter's E minutes. They are not designed content, so the budget reports them separately
(`playtime-budget.md` 1.6, audit F7): `PlaytimeTracker` logs them on their own lines, and every E
minute in this document is walking, riding or looking at something placed there for the player.

---

## 2. Shared rules for every Act I mission

### 2.1 Units, speeds and how minutes are worked out

All minute estimates use the budget's average-player rates (`playtime-budget.md` section 1):

| Item | Rate used here |
|---|---|
| Walk / crouch / jog / sprint | 1.5 / 1.0 / 3.5 / 6 m/s (sprint 8 s at a time) |
| Child Aldric (Prologue, age 8) | walk 1.2, crouch 0.9, run 4.0 m/s, no sprint limit, cannot fight |
| Riding (Kolfaxi, Grani) | trot 5 m/s, canter 9 m/s |
| Voiced dialogue | 150 words per minute; acting adds +10% |
| Reading (letters, charter, journal) | 200 words per minute |
| Choices | ordinary 10 s, key 30 s, timed 6–8 s (Prologue child choices 10–15 s, see 2.6) |
| Skirmish (3–5 enemies) | 1.2–1.6 min first attempt, x1.25 for retries |
| Duel / holmgang | 1.2–1.5 / 2.7 min, x1.4 |
| Stealth | short 1–2.5, medium 3.3–5 min, x1.2 |
| Shield-wall | small 2.5, large 6–7 min, x1.2 |
| Travel without content | never more than 90 s on the critical path |
| Checkpoints | at least one every 3 minutes of action; 2–4 per chapter |

Where a beat lists "assumptions", the number is: *distance / speed*, *words / 150*, or *first
attempt x retry factor*, rounded to the nearest half minute so the beats add up to the budget.

### 2.2 Systems named in the beat sheets

Every beat names the Unity systems it uses. All of them report seconds to the `PlaytimeTracker`
under the type code in brackets.

| System | Type | What it does in Act I |
|---|---|---|
| `TraversalController` | E | walk, jog, sprint, crouch, climb low walls, vault, squeeze, swim (shallow), ride |
| `InteractionSystem` | E | hotspots, pick-ups, doors, examine (rotating object view) |
| `DialogueRunner` (+ dialogue camera) | D | ported scenes, choices, timed choices, walk-and-talk, language tags |
| `TimelineDirector` | K | in-engine cutscenes (Unity Timeline + Cinemachine) |
| `CombatDirector` | C | real-time fights, attacker tokens, waves, duels, the holmgang ruleset |
| `StealthDirector` | S | visibility, noise, guard states, listen zones, tailing, escort |
| `ShieldWallDirector` | W | line strength, morale, push bar, Heave beat, commands, betrayal script |
| `InvestigationSystem` | I | clue search, examine-and-deduce, memory board, rune casting, tracking |
| `CompanionAI` | C/S/E | Eydis, Wynstan, Kolbeinn, Cenwulf as followers |
| `StoryState` + `Flags.cs` | — | every flag below; `FactionService`, `NameMeter`, bonds, trust, Oath-Tokens |
| `CheckpointService` | — | saves on entry to each checkpoint volume and before every key choice |
| `JournalService` | — | quest log, codex and the "thoughts" page (see 2.3) |

### 2.3 Voiced word budget and the trim rule

The budget converts dialogue and cutscene minutes into spoken words: a D minute is about 85%
speech (about **128 words**), a K minute about 60% (about **90 words**). Walk-and-talk adds
about **50 words per E minute**, and combat, stealth and shield-wall barks add about **20 words per
action minute**, without adding time.

I measured the prototype per scene (all branches added together) and estimated one average path
by weighting each scene by how much of it one player hears (0.4 to 0.8). Interior "think" lines
are about 25–32% of the prototype's spoken text.

| Chapter | Prototype spoken words, all branches (of which "think") | One path, estimated, without "think" | Ceiling from the budget | Action |
|---|---|---|---|---|
| Prologue | 2,989 (657) | ~1,630 | ~2,030 | ports whole |
| Ch 1 | 5,260 (1,317) | ~2,120 | ~1,930 | trim ~10% |
| Ch 2 | 6,369 (1,546) | ~2,170 | ~1,830 | trim ~15% |
| Ch 3 | 5,486 (1,752) | ~1,780 | ~1,470 | trim ~15%; 2 of Cenwulf's 6 questions optional |
| Ch 4 | 9,279 (2,368) | ~3,110 | ~1,950 | trim ~25%; 2 of 4 "tell" scenes move to Ch 5's march |
| Ch 5 | 5,604 (1,555) | ~2,050 | ~1,640 | trim ~10%; half of Beornoth's scene moves to Ch 6 |

These are estimates, not counts of a real path. They are higher than the budget's figure of
"about 6,600 spoken words" for Prologue and Act I (see [open question 1](#12-open-questions)).
So the rule for porting is:

1. **"Think" lines** are voiced (as Ulfr's inner voice, close-mic, no lip movement) only at
   turning points: at most **two per scene**. The rest go to the Journal's *Thoughts* page, which
   is optional reading and does not count toward the critical path.
2. **Narration** never becomes voice-over. It becomes staging, camera, animation or a gameplay
   moment (each scene below says which).
3. **Spoken lines** are cut to each scene's line target (given in each chapter's dialogue table).
   Cut repetition first, then jokes that repeat a joke already made, never a line that sets or
   reads a flag, and never a canon line (bible section 8.3 list).
4. The 45% limit on **dialogue + cutscenes** applies to each **act** (budget 7.4, audit F1). A single
   chapter may go up to **65%** (a talk-heavy chapter between two action chapters is good pacing);
   the named exceptions above 65% are Ch 12 (Sigtrygg's confession) and the Epilogue. If an act's
   playtest is above 45%, or a chapter above its ceiling, cut words; never add combat to dilute.
   Prologue + Act I is 44.2% (D 43 + K 30 = 73 of 165); the highest Act I chapter is Ch 1 at 58% (14 of 24).

### 2.4 Language on screen: "Two Tongues"

Ulfr understands Norse and English; most characters understand one. Subtitles show the language
with a small tag and a shape, not only a colour: **[N]** square bracket and a rune-like border
for Norse, **(E)** rounded bracket for English, *italic* for Latin. When Ulfr translates, the
dialogue wheel shows the original line above the choices so the player can see what is being
changed (the translate choices in Ch 2 and Ch 5 depend on this).

### 2.5 Difficulty

| Setting | Enemies per wave | Max attackers at once | Parry window | Stealth detection speed | Shield-wall Heave window |
|---|---|---|---|---|---|
| Skald (story) | −1 (min 1) | 1 | 0.30 s | x0.6 | 0.6 s |
| **Warrior (Normal; all minutes assume this)** | as listed | 2 | 0.20 s | x1.0 | 0.4 s |
| Berserker | +1 | 3 | 0.15 s | x1.25 | 0.3 s |
| Valhalla | +1, elites | 3 | 0.12 s | x1.4 | 0.25 s, no HUD |

### 2.6 Accessibility rules that apply to every chapter

- **Timed choices** can be set to untimed in Options. When timed, a timer ring and a tick sound
  both show it. Running out picks the silent option, which is always a valid story outcome.
- **Hold-to-parry** (parry becomes a held block with a forgiving window) and **Heave timing
  assist** (the Heave lands on any press within the beat) are separate toggles.
- **Stealth assist:** detection meters show shape (an eye that opens) as well as colour; a
  directional audio cue and a screen-edge marker show which guard is noticing you.
- **Colour-blind modes** (three presets) re-tint faction colours and the shield-wall meters; the
  meters also use patterns (stripes for Line Strength, dots for Morale).
- **Fire and flicker:** the Prologue and Ch 2 fires have a *reduce flicker* option and a camera
  shake slider (0–100%).
- **No button-mashing anywhere.** Every "struggle" is a hold.
- **Subtitles** are on by default, with speaker names, language tags, size and background options.
- **Fail-safe outcomes:** any fight whose loss is a story branch (holmgang, Grim) offers
  *Accept the outcome* or *Retry from checkpoint* after a defeat, so a player who loses is never
  forced into a branch they did not choose, and a player who wants the branch can take it.

### 2.7 ASCII map legend

```
#  wall / cliff / building edge     .  open ground        ~  water
=  road or path                     +  door / gate        C  checkpoint
P  player start                     X  objective          ?  optional content
S  secret route                     A  alternate route    E  enemy group
!  key choice point                 h  hiding spot        L  landmark (named below the map)
```

---

## 3. Adapting combat-and-skills.md to real-time third person

`combat-and-skills.md` is mostly written for real time already. These are the changes made so
the rules work with a free third-person camera, and the reasons.

| Rule in combat-and-skills.md | Change for the 3D game | Why |
|---|---|---|
| Light / heavy attack, block, timed parry, shield bash, kick, dodge-step | kept. Dodge-step is a short (1.5 m) step, not a roll; heavy attacks can be held to charge; a perfect parry opens a **riposte** prompt for 1 s | a free camera needs a clear "your turn" window; rolling would break the shield-wall and holmgang rules |
| Lock-on | kept, with **soft lock** by default (camera frames the nearest threat, the stick can switch) and hard lock on a button | groups of 3–5 enemies need the camera to show who is about to attack |
| At most 2 attackers at once on Normal | kept as an **attacker-token** system in `CombatDirector`: only token holders may start an attack; others circle, throw, or shout | makes the rule visible: circling enemies show "waiting" body language |
| Health 100, stamina 100, shield integrity, Valour | kept. Shield integrity shows on the shield model itself (cracks, missing planks) as well as the HUD | lets the HUD be hidden (Valhalla) |
| Wounds | kept, as a limp or a lowered guard arm on the character model; healed at checkpoints or by a companion | |
| Weapons: sword, bearded axe, Dane axe, spear, seax, bow, throwing axes | kept. The **bearded axe's hook** works in normal combat (pull a shield down) as well as in the wall | gives the axe a reason to exist outside the wall |
| Armour: mail is noisy | kept; in stealth, mail adds a noise ring each step at walk speed and above; wool does not | Ch 3 and Ch 4 ask *wool or mail?* |
| Holmgang: cloak ~3x3 m, 3 shields, first blood, one foot off = retreat (Kin −5), both feet = flee | kept, but the cloak sits **inside a 9x9 m hazel-rod square**; the camera is a fixed-height orbit that never leaves the square. Stepping off with one foot is a **warning** the first time in each holmgang, then Kin −5 (once per fight). Both feet off = flee (counts as a loss; Kin −10, Army −5) | a free camera makes it easy to step off by accident; a warning keeps the rule fair |
| First blood decides it | "first blood" = the first **heavy hit** or **riposte** that lands on the body (light hits that land are "scratches" and do not end it); this keeps the duel near 2.7 min | in real time, a light hit lands too easily |
| Kill, spare or ransom (3 marks) | kept as a dialogue-camera key choice after the fight | |
| Stealth: visibility meter, noise, seax takedowns, non-lethal choke (Folk +1 on Saxons), Suspicious / Searching / Alert, language bluff | kept. Added: **listen zones** (stay inside, hidden, to hear a scene; leaving pauses it), **tailing** (keep a target within 8–25 m, out of their sight cone), **escort** (Cenwulf follows your stance). The language bluff is a dialogue-camera choice when a guard is in Suspicious | Prologue, Ch 3 and Ch 4 need these three verbs |
| Shield-wall: Brace, Heave on the beat, stab high / low, Hook, fill / exploit gaps; Line Strength, Morale, Push Bar; Lock Shields / Heave Together / Hold! | kept. Camera is **over the shoulder, locked in the line**, with the beat shown as a drum pulse on the shield rim and in the controller. Ulfr moves only one slot left or right to fill a gap | the wall must feel tight; free movement would turn it into a brawl |
| Ashby betrayal: at 60% Hrolf's section steps back; survival time gives Crown +5 to +15; Eydis sees it if bond ≥ 2 | kept. After the step-back the director switches to a **last-stand mode**: the line is gone on your right, Saxons arrive from three sides, Hold! no longer works. Thresholds: under 30 s = `ch5_held_short`, 30–59 s = `ch5_held_mid`, 60 s or more = `ch5_held_long` (cap 90 s) | the old mode had no clear end; a cap keeps it to about 0.7 min on average |
| Difficulties Skald, Warrior, Berserker, Valhalla | kept; see 2.5 | |
| Accessibility: hold-to-parry, Heave timing assist, subtitles, colour-blind modes | kept and extended; see 2.6 | |

**New rules this document adds** (they are small and reuse the systems above):

- **Child stealth (Prologue only):** Aldric cannot fight. Being seen does not end the game: an
  adult picks him up and carries him back to the last hiding spot (about 8 s, counted as retry
  time). This is the budget's "cannot fail".
- **Hide-and-run:** a stealth variant with a moving threat (fire, falling beams, raiders); the
  stealth director spawns threats on the route behind the player and opens "safe pockets" ahead.
- **Chase:** the target (Cuthwine) runs a fixed spline with 3 branch points; the player closes
  by sprinting, vaulting and cutting corners; a tackle prompt appears within 2 m.
- **Wave skirmish:** the prototype's "gauntlet" mode (Ch 2 landing) becomes waves of real-time
  skirmish with a checkpoint between waves.

---
## 4. Prologue: The Night of Wolves

### 4.1 Header

| Item | Value |
|---|---|
| Chapter | Prologue: **The Night of Wolves** |
| Year and season | Winterfylleth feast, about 6 October 867 (Aldric is 8); montage: spring 871 (Ulfr 12), summer 875 (Ulfr 16) |
| Location ids | `haldwick`, `haldwick_hall`, `haldwick_yard`, `haldwick_postern`, `sigtrygg_steading`, `first_raid_farmstead` |
| Unity scenes | `L_haldwick_867` (hall, yard, postern, ravine path), `L_sigtrygg_steading_871`, `L_sigtrygg_steading_875` (training yard only), `L_first_raid_farmstead` |
| Critical-path target | **35 min** (E 7, C 5, S 6, W 3, D 6, K 7, I 1) |
| Optional target | 0 min inside the Prologue (the three hall visits are on the critical path budget as E time; skipping them shortens the chapter by up to 2.5 min) |
| Intensity | 4 (a warm, slow first 10 minutes, then the fall, then the montage) |
| Playable character | `aldric_child` (867), `ulfr_teen` (871 and 875) |

### 4.2 Goals

| | |
|---|---|
| **Player goals** | 867: enjoy the feast, find Leofrun, Osric and the bishop; find the missing dog Hwita; reach the postern; get back to Father. 871: learn the sword from Sigtrygg. 875: hold the training wall; survive the first raid; decide the Saxon boy's fate. |
| **Story purpose** | Show the home that is lost and the people in it (Eadwulf, Leofrun, Cenwulf, Osric, Hwita); plant the three things the whole game pays off: **the boar's-head ring** on the hooded man's hand, **the open postern**, and **the scar** from Cenwulf's lesson; show Sigtrygg saving and naming the boy; show the boy becoming a Dane. |
| **What the player learns** | Movement (walk, jog, crouch, climb onto benches, squeeze under tables), interacting and examining, dialogue choices and timed choices, the Name meter (first shift), child stealth (hiding, being seen, sight cones), tracking (I), hide-and-run, then in 871 lock-on, light / heavy attack, block, parry, dodge-step, stamina; in 875 the shield-wall (Brace, Heave, stab low, Lock Shields), kick and shield bash in a real skirmish, and the first key moral choice with faction changes. |

### 4.3 Level layout

**L_haldwick_867.** The headland is about 260 x 180 m; only the burh interior is playable.
The hall must keep the same layout as in Ch 15 and Ch 16 (bible 3.1): same high table, same
pillars. Haldwick is an original design: a long timber hall with blue cloth and golden boars,
inside a palisade on a stone footing, on a black headland; it must not follow the outline of any
real or televised fortress.

| # | Area | Size | Landmarks | Notes |
|---|---|---|---|---|
| 1 | The hall (`haldwick_hall`) | 40 x 15 m, roof ridge 9 m | central hearth 8 m long; 2 rows of 6 carved pillars; the high table on a dais (15 x 4 m) at the north end; the blue boar tapestry behind the dais; benches and trestles along both walls | free roam at the feast; listen zone behind the tapestry; the fight in beat 8 |
| 2 | Behind the tapestry | 15 x 1.5 m passage | a gap behind the dais; the solar stair (to `haldwick_solar`, locked tonight) at the east end; the kitchen passage at the west end | hiding place; alternate route in beat 7 |
| 3 | Kitchen passage and bakehouse | 25 x 3 m passage + 10 x 8 m bakehouse | barrels, the bread oven, a ladder to the loft | alternate route in beat 7 |
| 4 | The yard (`haldwick_yard`) | 70 x 45 m | the well (centre), stables, bakehouse, the chapel (12 x 6 m, `haldwick_chapel`), weaving shed, woodpile, the kennels | stealth in beat 6; hide-and-run in beat 7 |
| 5 | The postern (`haldwick_postern`) | gate 2 m wide in the west wall; ravine path 60 m long, 3 m wide, down to the beck | the bar on the inside; a torch bracket; Hwita's paw-prints in the mud | the postern cutscene |
| 6 | The dog-run (secret) | 1 m gap between the palisade and the stables, 50 m long | Hwita's scratched boards | only open if the player found all three tracks in beat 5 |

```
                         N (sea cliffs)
   #################################################################
   #  [solar stair]==== behind tapestry ====[kitchen passage]      #
   #   ##########################################  |               #
   #   #            HIGH TABLE (dais)  L1       #  |  bakehouse ?  #
   #   #   o    o    o    o    o    o           #  +---+######     #
   #   #          ===== HEARTH =====            #      #  oven #   #
   #   #   o    o    o    o    o    o     ?bishop      ########     #
   #   #  ?Leofrun          ?Osric & Radbod     #                  #
   #   #############+ great door ################   h woodpile     #
   #               C1                                              #
   #  kennels h        h well L2         stables  h                #
 S ===dog-run===================================== (secret)        #
   #  chapel ##           weaving shed h       h  cart             #
   #  ########        C2                                           #
   #   A (chapel porch)          h barrels                         #
   ####+ POSTERN  X C3 ###############################################
       =
       =  ravine path (60 m) down to the beck, Danes come up here
       ~~~~~~~ beck ~~~~~~~
 L1 = the high table and the boar tapestry. L2 = the well (the yard's hub; always visible).
```

**Routes.** Main route in beat 6: hall door, woodpile, well, weaving shed, barrels, postern.
Alternate: along the chapel wall and through the chapel porch (darker, slower). Secret: the
dog-run (opened by `pro_found_all_tracks`), which skips the two yard guards. Beat 7 reverses the
direction: postern to hall, with fire and raiders behind; main route through the great door;
alternate through the bakehouse and the kitchen passage (enters behind the tapestry, beside the
high table); secret: the dog-run to the bakehouse.

**L_sigtrygg_steading_871.** The Act I hub (section 10) in spring, smaller: the pen, the yard,
the smithy, the longhall door and the training yard (30 x 20 m, fenced, straw targets, a water
trough). The walk teaches the hub layout the player will use in Ch 1, 3 and the hubs.

**L_first_raid_farmstead (875).** 90 x 70 m: the river landing where the ship is beached, a
barley field (wave 1), the longhouse yard (wave 2), the byre with a hayloft (the Saxon boy),
pigsty, orchard.

```
   ~~~~~~~~~~~ river ~~~~~~~~~~~~~~~~
   ~~ [ship beached] P ~~~~~~~~~~~~~~
   ......=========....................
   .  barley field  E1 (3 fyrdmen)   .
   .   (tall grass: crouch to flank)  .
   ..........C......................  .
   .  orchard ?     ####longhouse#### .
   .                #      +        # .
   .   pigsty      E2 yard (4)      # .
   .               ###byre/hayloft!## .
   ...................................
```

### 4.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions | Source |
|---|---|---|---|---|---|---|---|
| 1 | Opening shot | K 1 | 1 | `cs_pro_opening`: Haldwick at dusk, "a torch on a black rock"; into the hall; control given at child height | Timeline | 60 s | ports from prototype:pro_start (11 shots cut to 7) |
| 2 | The feast and hall free roam | E 4, D 1 | 5 | Godric's song; Aldric asks Father one question (3 options); free roam with movement prompts; three optional visits: Leofrun and Hwita, Osric and Radbod (the penny), Bishop Wigmund (the honey cake) | Traversal, Interaction, DialogueRunner | hall 40 x 15 m; feast scene ~120 words + 1 choice = 1 min D; 3 visits x ~45 s (~90 words each, walk-and-talk counted as E) + ~1.75 min of moving, climbing benches and stealing cakes | ports from prototype:pro_feast, pro_hall, pro_hall_leofrun, pro_hall_osric, pro_hall_bishop; scripts:Prologue A |
| 3 | Cenwulf's first lesson: the scar | D 1, K 1 | 2 | Cenwulf at the hearth with a stick-sword; "feet apart... standing like a heron"; the blade slips; the scar; 3 replies | DialogueRunner, Timeline | ~170 words + 1 choice; `cs_pro_scar` 40 s | ports from prototype:pro_scar; scripts:Prologue B |
| 4 | Behind the tapestry | S 1, D 1 | 2 | Aldric and Hwita hide; Osric and Eadwulf quarrel; hold Hwita still (hold button, a small meter) or peek | StealthDirector (listen zone), DialogueRunner | listen zone 60 s; ~140 words of quarrel | ports from prototype:pro_tapestry; scripts:Prologue C |
| 5 | Night: track Hwita | I 1 | 1 | Hwita is missing from the foot of the bed; follow 3 clues: paw-prints in spilled flour at the bakehouse, a gnawed bone by the kennels, barking from the postern | InvestigationSystem (tracking) | 3 clue points x 20 s | ports from prototype:pro_night (narration staged as clues) |
| 6 | The yard and the postern | S 3, K 1 | 4 | Cross the yard past 2 (or 3) watchmen; reach the postern; `cs_pro_postern`: the hooded man lifts the bar, the ring catches the torch; 10 s timed choice | StealthDirector (child stealth), Timeline | short stealth 2.5 min x 1.2 = 3; cutscene 60 s with the timed choice inside it | ports from prototype:pro_night (stealth `pro_yard`), pro_postern |
| 7 | Escape through the burning yard and hall | S 2 | 2 | Danes pour through the postern; Cenwulf: "TO THE HALL!"; Aldric runs back across the yard (fire, raiders, falling thatch); main door or kitchen passage; Godric hides him for a moment | StealthDirector (hide-and-run), Timeline inserts | chase 1.7 min x 1.2 | ports from prototype:pro_attack (10 shots staged as in-game events) + **new** kitchen-passage moment |
| 8 | Under the high table | K 2, D 1 | 3 | `cs_pro_table`: Eadwulf kills three Danes; Hrolf; Eadwulf falls; "Our friend paid for the whole litter"; Sigtrygg lifts the cloth: "Name, boy?" (15 s timed); `cs_pro_carried`: the ship, Leofrun crying across the water; scream her name or go still | Timeline, DialogueRunner | cinematics 70 s + 50 s; 2 choices + reactions ~60 words | ports from prototype:pro_table, pro_carried; scripts:Prologue D |
| 9 | Montage 871: the sword lesson | E 2, C 2, D 1 | 5 | Walk the steading with Sigtrygg (Norse lesson as walk-and-talk; little Eydis gives a knife); wooden-sword duel; the trough talk; "What is your name?" | Traversal, DialogueRunner, CombatDirector (tutorial duel) | walk ~170 m at 1.5 m/s = 1.9 min (the Norse lesson is spoken over it; v1 said 250 m, which is 2.8 min, audit F6); duel 1.5 x 1.25 = ~2; trough talk ~120 words + 2 choices | ports from prototype:pro_montage_871, pro_training |
| 10 | Montage 875: the wall and the first raid | E 1, W 3, C 3, D 1 | 8 | Training wall 8 v 8; row to the farmstead and back (walk-and-talk with Sigtrygg on the way home); two waves; the Saxon boy in the byre | ShieldWallDirector (`training`), CombatDirector (waves), DialogueRunner | small wall 2.5 x 1.2 = 3; 2 waves x 1.2 x 1.25 = 3; key choice 30 s + ~60 words; ship walk 1 min with Sigtrygg's "Mercy is a luxury" talk | ports from prototype:pro_montage_875, pro_farmstead, pro_ships; scripts:Prologue E |
| 11 | Transitions; "Fifteen winters" | K 2 | 2 | `cs_pro_871` (into the steading), `cs_pro_875` (into the training yard), `cs_pro_seven_winters`, title card | Timeline | 35 + 35 + 40 + 10 s | ports from prototype:pro_montage_871, pro_montage_875, pro_ships (closing shots) |
| | **Total** | E 7, C 5, S 6, W 3, D 6, K 7, I 1 | **35** | | | | |

### 4.5 Encounters

| Encounter | Enemies / threats | Arena | Normal tuning | Scaling | Faction / choice effects |
|---|---|---|---|---|---|
| Yard stealth `pro_yard` | 2 watchmen with lanterns (Haldwick men, not enemies; they carry him back to bed if they see him), 1 extra if `pro_osric_saw_you` (Radbod, warming his hands at a brazier by the well) | yard 70 x 45 m, 9 hiding spots | sight cone 12 m, 70°; child crouch is quiet | Skald: cones 9 m; Berserker: 3 watchmen; Valhalla: no meter | `pro_osric_saw_you` adds Radbod; `pro_found_all_tracks` opens the dog-run |
| Hide-and-run (beat 7) | 6 raider silhouettes (non-combat), 3 fire events, 2 falling beams | yard and hall | threats spawn 10–15 m behind; safe pockets every 12–18 m | Skald: threats slower; Berserker: one extra beam | `pro_promised_leofrun`: Leofrun's wolf-queen call from the solar stair (a 3 s look-at moment) |
| Tutorial duel (871) | `sigtrygg_training` with a wooden sword | training yard 30 x 20 m | first to 3 clean touches; Sigtrygg shows each move once, then uses it | Skald: 2 touches; Valhalla: 5 | `name_said`: Sigtrygg calls him "little Saxon" once; `stayed_silent` / `spat_at_sigtrygg`: "wolf-eyes" |
| Training wall `training` | 8 v 8, Sigtrygg's household split in two | training yard | small wall 2.5 min; Heave every 4 beats | assist toggles | result sets `pro_wall_held` / `pro_wall_broke` |
| Farmstead wave 1 | 3 `fyrdman` (pitchfork, wood-axe, spear) | barley field | 1.2 min; at most 2 attackers | Skald 2 enemies; Berserker 4 | `pro_wall_held`: you start in the front rank with Asgeir; `pro_wall_broke`: you start behind, and one fyrdman flees (a free kill or let go) |
| Farmstead wave 2 | 2 `fyrdman`, 1 `saxon_spearman`, 1 fyrdman with a sling on the byre roof | longhouse yard | 1.2 min | as above | none |

### 4.6 Choices

| Where | Options (flags) | Immediate effect | Long-term |
|---|---|---|---|
| Feast: ask Father | about the Danes (`pro_asked_danes`), the sword (`pro_asked_sword`), Grandfather (`pro_asked_grandfather`) | 1 line of Eadwulf's answer | `pro_asked_grandfather` gives Aldric a voiced thought at the open postern (beat 6); all three are callbacks for Ch 15–16 |
| Leofrun and Hwita | promise to play wolf-queen tomorrow (`pro_promised_leofrun`), the Hwita trick (`pro_hwita_trick`), tease her (`pro_teased_leofrun`) | none | Ch 1, Ch 3 and SQ5 read `pro_promised_leofrun`; beat 7 plays her call |
| Osric's penny | take it (`pro_took_osric_penny`, +1 silver) or refuse (`pro_refused_osric_penny`) | silver | Act II callback (Ch 7) |
| Bishop's cake | confess (`pro_confessed_cake`, Church +2) or lie (`pro_lied_cake`) | Church | Ch 1 reads it |
| The scar | "It doesn't even hurt" / "Will Father be angry?" / "Teach me the second lesson" | `scar_given` always | the scar is the recognition key in Ch 3 |
| Tapestry | hold Hwita still, or peek (`pro_osric_saw_you`) | peek: Osric's "Little pitchers have big ears... wolves are about" | adds Radbod to the yard |
| Postern (timed 10 s) | scream (`pro_postern_screamed`), run (`pro_postern_ran`), go to Hwita (`pro_postern_hwita`) | staging of the last postern shot | Ch 3 reads `pro_postern_hwita` |
| "Name, boy?" (timed 15 s) | say "Aldric" (`name_said`, Name +1), stay silent (`stayed_silent`, Name −1), spit (`spat_at_sigtrygg`, Name −1) | Sigtrygg's line; "This one has wolf's eyes... Ulfr, then." | Act I summary; 871 duel bark |
| The ship | scream Leofrun's name (`pro_called_for_leofrun`, Name +1) or go still (Name −1) | | callback |
| 871 Norse lesson | answer in Norse (`pro_norse_answer`), in English (`pro_english_answer`), "A stick" | Sigtrygg's reply | callbacks |
| 871 Eydis's knife | accept (`pro_eydis_friend`) or not | the knife is a trinket | Ch 1 knife-throwing line (new read) |
| 871 trough talk | tell Sigtrygg about the gate (`pro_told_sigtrygg_gate`: "Children dream, Ulfr... Let the dead sleep"), ask why he saved you ("I'd done enough that night"), silence | `playerName` = Ulfr, `playerAge` = teen | Ch 4 dawn echoes "Children dream" |
| 875 training wall | result, not a choice: `pro_wall_held` / `pro_wall_broke` | | farmstead start position |
| **875 the Saxon boy (key, 30 s)** | spare him (`spared_saxon_boy`: Folk +5, Kin −5, Name +1) or kill him (`killed_saxon_boy`: Army +10, Kin +5, Name −1) | Sigtrygg's "Mercy is a luxury. Be sure you can afford it." | Ch 1 insult variant; Ch 5 Hrolf's "a farm" line; SQ13 (Wulfmaer leads the outlaws if spared) |

### 4.7 Cutscenes

| Id | Length | Type | Shot outline (camera; characters; action; key line) |
|---|---|---|---|
| `cs_pro_opening` | 60 s | Timeline | 1. Extreme wide from the sea at dusk, slow push: the headland, the hall's torches (title over). 2. Crane over the palisade into the yard: thralls carry a roast boar; Hwita chases a goose. 3. Dolly down the hall at table height: blue cloth, golden boars, Godric tuning his harp. 4. Medium, high table: Eadwulf laughing, Osric beside him (his hand on the cup; the ring is visible but not framed). 5. Cenwulf at the door, arms folded. 6. Low tracking shot through legs and benches: Aldric's eye level. 7. Over the shoulder on Aldric: control is handed over with no cut. |
| `cs_pro_scar` | 40 s | dialogue camera + 1 Timeline insert | Two-shot at the hearth; close on the stick-sword in a small hand; Cenwulf's real blade for "this is what the sharp end looks like"; the slip (insert, 2 s, no gore: a line of red, the boy's face); Cenwulf binding the palm. Key line: "The sharp end belongs to the other fellow." |
| `cs_pro_postern` | 60 s | Timeline | 1. Aldric's POV from behind the barrels: Hwita at the postern, hackles up. 2. A hooded figure crosses the torchlight. 3. Close: a hand on the bar; the boar's-head ring catches the torch. 4. The bar lifts; the gate swings. 5. Down the ravine: helmets, many. 6. Hwita barks; the hooded man looks toward the barrels (face in shadow: **never shown**). 7. Freeze on Aldric: timed choice (10 s). |
| `cs_pro_table` | 70 s | Timeline, then dialogue camera | 1. Under-table POV: boots, the cloth edge, firelight. 2. Eadwulf on the dais kills three Danes (wide, practical choreography). 3. Hrolf enters through smoke (low angle). 4. The fight; Eadwulf falls (cut away to Aldric's hand on the scarred palm). 5. Hrolf: "Our friend paid for the whole litter." 6. The cloth lifts: Sigtrygg, crouched. Key line: "Name, boy?" Timed choice. Then: "A boy forgets, if he's raised right." / "This one has wolf's eyes... Ulfr, then." |
| `cs_pro_carried` | 50 s | Timeline | 1. Over Sigtrygg's shoulder: the burning hall from the yard. 2. The beach, ships. 3. On the ship: Aldric wrapped in a cloak. 4. Across the water, a small figure crying on the shore, carried away by an adult in silhouette (**who carries her is never shown**: spoiler rule). 5. Choice: scream her name or go still. |
| `cs_pro_871` | 35 s | Timeline | Seasons pass over the steading (snow melts, ice breaks on the Ouse); a boy grows; ends on the training yard gate. |
| `cs_pro_875` | 35 s | Timeline | A 16-year-old's hands on a shield rim; Sigtrygg's household forming up; Eydis (14) on the fence. |
| `cs_pro_seven_winters` | 40 s + 10 s card | Timeline | The ship rows home from the farmstead; the steading at Yule, seven winters on; card: "Yule, 882. Fifteen winters after Haldwick." Leads to `ch1_start`. |

### 4.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Source |
|---|---|---|---|---|
| `dlg_pro_feast` | Eadwulf, Aldric, Godric (song) | 10 + song | 1 (ask Father) | ports from prototype:pro_feast |
| `dlg_pro_hall_leofrun` | Leofrun (child), Aldric, Hwita | 8 | 1 | ports from prototype:pro_hall_leofrun |
| `dlg_pro_hall_osric` | Osric, Radbod, Aldric | 9 | 1 | ports from prototype:pro_hall_osric |
| `dlg_pro_hall_bishop` | Bishop Wigmund, Aldric | 8 | 1 | ports from prototype:pro_hall_bishop |
| `dlg_pro_scar` | Cenwulf, Aldric, Leofrun (1 line) | 14 | 1 | ports from prototype:pro_scar; scripts:Prologue B |
| `dlg_pro_tapestry` | Osric, Eadwulf (overheard), Aldric | 12 | 1 | ports from prototype:pro_tapestry; scripts:Prologue C |
| `bark_pro_yard` | watchmen, Radbod | 8 barks | 0 | ports from prototype:pro_night (narration turned into barks) |
| `bark_pro_attack` | Cenwulf, Eadwulf, raiders | 6 barks | 0 | ports from prototype:pro_attack |
| `dlg_pro_kitchen` | Godric, Aldric | 5 | 0 | **new** (lines below) |
| `dlg_pro_table` | Hrolf, Sigtrygg, Aldric | 8 | 1 timed | ports from prototype:pro_table; scripts:Prologue D |
| `dlg_pro_training` | Sigtrygg, Eydis (child), Ulfr | 18 (walk-and-talk + trough) | 4 | ports from prototype:pro_training |
| `dlg_pro_farmstead` | Saxon boy (Wulfmaer), Hrolf, Sigtrygg, Ulfr | 9 | 1 key | ports from prototype:pro_farmstead; scripts:Prologue E |
| `dlg_pro_ships` | Sigtrygg, Ulfr | 8 (walk-and-talk on deck) | 1 | ports from prototype:pro_ships |

**New key scene, `dlg_pro_kitchen`** (beat 7, alternate route only; about 20 s). Godric the Scop
pulls Aldric behind the barrels in the kitchen passage.

> **GODRIC (E):** Little lord! Down. Down behind the barrels, and not a squeak.
> **GODRIC (E):** The passage comes out behind the tapestry, beside your father's chair. You know
> the way. I saw your feet sticking out from under it all evening.
> **ALDRIC (E):** Come with me.
> **GODRIC (E):** Someone has to sing this hall when it's gone, and I can't sing with an axe in my
> back. Go. Under the table, your father said. Go!
> *(He turns toward the bakehouse door with his harp held like a club. We do not see what happens
> to him.)*

### 4.9 Side content and companion moments

- No side quests unlock in the Prologue. The hall visits are the Prologue's optional content.
- **Companion moments:** Hwita (the whole of 867: tricks, tracking, the postern); little Eydis
  gives Ulfr a knife (871); Eydis (14) bangs her shield on the fence during the 875 wall and
  shouts the beat if `pro_eydis_friend`.
- Walking the steading in 871 shows the places of A3 (Sigtrygg's tafl board by the hearth) and
  A4 (Hagwood on the skyline), so the hubs feel familiar later.

### 4.10 Failure states, retries and accessibility

| Beat | Can fail? | What happens |
|---|---|---|
| 2–5 | no | |
| 6 yard stealth | no (child stealth) | seen: a watchman carries Aldric back to the last hiding spot (~8 s) and says a kind line; after 3 catches the route's lanterns dim (silent assist) |
| 7 hide-and-run | no | caught by fire or raider: cut to black, restart from the last safe pocket (~5 s) |
| 9 tutorial duel | no | at 0 health Sigtrygg knocks you down: "Again." Counts as a retry |
| 10 training wall | no | `pro_wall_broke` is a valid result |
| 10 farmstead | yes | death returns to the start of the current wave (checkpoint) |

Checkpoints: `L_haldwick_867` has 4 (C1 night start, C2 yard midpoint, C3 after the postern,
C4 the kitchen passage / great door); each montage level saves on load, and the farmstead has one
between waves. **Accessibility:** the fire sequence obeys *reduce flicker*; the timed choices can
be untimed; Hwita-holding in beat 4 is a hold, not a mash; the child's camera sits higher than
his eye-line on the "Comfortable camera" setting to reduce motion sickness in crowded spaces.

### 4.11 Reactivity (inside the Prologue)

1. `pro_osric_saw_you` adds Radbod to the yard stealth, by the well, and plays Osric's
   "wolves are about" line.
2. `pro_found_all_tracks` (new) opens the dog-run secret route in beats 6 and 7.
3. `pro_promised_leofrun` plays Leofrun's wolf-queen call from the solar stair during the run;
   the player can stop (a look-at moment) but cannot reach her (stair door barred).
4. `pro_asked_grandfather` plays Aldric's voiced thought at the open postern: "Grandfather held
   this gate a whole night with six men."
5. `name_said` / `stayed_silent` / `spat_at_sigtrygg` change Sigtrygg's first bark in the 871
   duel.
6. `pro_wall_held` / `pro_wall_broke` change where Ulfr starts the farmstead fight and whether a
   fleeing fyrdman appears.

### 4.12 3D gameplay added to reach the 35 minutes

| Added | Minutes | Replaces in the prototype |
|---|---|---|
| Hall free roam with movement tutorial (climb, crouch, squeeze under trestles) | 1.75 E | a menu of three visits |
| Tracking Hwita (3 clues) | 1 I | one paragraph of narration |
| Child stealth in the yard with 9 hiding spots and the secret dog-run | 3 S | a stealth mini-game screen |
| Hide-and-run back through the burning yard and hall, with the kitchen route | 2 S | a 10-shot cutscene (`pro_attack`) |
| Walking the steading in 871 | 2 E | a 6-shot montage |
| Farmstead as two real-time waves | 3 C | one combat screen |
| Training wall in 3D | 3 W | a shield-wall mini-game screen |

---
## 5. Chapter 1: Ulfr Sigtryggsson

### 5.1 Header

| Item | Value |
|---|---|
| Chapter | 1: **Ulfr Sigtryggsson** |
| Year and season | Yule 882 (midwinter; Ulfr is 23, Eydis 21, Sigtrygg 50) |
| Location ids | `sigtrygg_steading` (longhall, yard, smithy, frozen river and holmgang field), `sacred_grove` |
| Unity scenes | `L_sigtrygg_steading` (winter variant; also the winter hub), `L_sacred_grove` |
| Critical-path target | **24 min** (E 5, C 4, D 9, K 5, I 1) |
| Optional target | A5 Yule games are open during the free roam: up to 4 min (counted in the activity budget, not here) |
| Intensity | 3 (warm feast, a sharp insult, a quiet night, one hard duel) |
| Playable character | `ulfr` |

### 5.2 Goals

| | |
|---|---|
| **Player goals** | Ride home for Yule; talk to the household; receive Sigtrygg's hammer; answer Bjarki's insult; prepare for the holmgang (weapon, prayer, runes); win it, or lose it well. |
| **Story purpose** | Show that Ulfr is loved here: a Danish father, a sister, a hall. Then show the cost: Hrolf's open hatred and his nephew Bjarki. Plant Gytha's "two others" (SQ1), the skald's Haldwick song (a daughter lived), and the St Cuthred's raid. |
| **What the player learns** | The hub hotspot pattern used in every hub; faction changes and the Name meter in practice; weapon choice changes the moveset; the holmgang ruleset (the cloak, three shields, first blood, yield); kill / spare / ransom; rune casting (an I-puzzle used again in SQ2). |

### 5.3 Level layout

**L_sigtrygg_steading** (220 x 160 m). This map is reused for Ch 3, both hubs, SQ1–SQ4 and
A3–A5. Every area is reachable within 60 s at a jog from the longhall door (hub rule: median of
60 s or less to the next objective).

| # | Area | Size | Landmarks | Used in Ch 1 for |
|---|---|---|---|---|
| 1 | Road from the Ouse and the gate | 120 m road, gate 4 m | carved gate-posts with wolf heads (Sigtrygg's sign: a grey wolf) | arrival on Kolfaxi |
| 2 | The yard | 60 x 40 m | the Yule bonfire (L2); knife-throwing post; practice ring; the Hagwood track going west | Eydis's knife-throwing; A5 games |
| 3 | The longhall | 45 x 12 m | the long hearth; Sigtrygg's high seat (L1) under the shields of eleven walls; Thorvald's god-post alcove; the skald's stool; the thrall corner by the door; the tafl board (A3) | the feast, the toast, the insult |
| 4 | The smithy | 12 x 8 m | the forge, the grinding wheel, a weapons rack | the night with Eydis; weapon choice |
| 5 | Pen and byre | pen 8 x 6 m inside a 20 x 15 m byre-yard | iron ring-bolts, a water trough | empty now; Ch 3 |
| 6 | Stables | 25 x 10 m | Kolfaxi's stall | |
| 7 | Hill path to the grove | 150 m, 2–4 m wide, icy | Thorvald's lantern posts every 30 m; a raven on a stump | the night walk |
| 8 | The sacred grove (`sacred_grove`) | 60 x 50 m clearing | nine god-posts; the blot stone; Odin's ash | prayer and the rune casting |
| 9 | Holmgang field | 40 x 30 m on the frozen riverbank | the hazel-rod square (9 x 9 m) with the cloak (3 x 3 m) in the middle; a bank for spectators | the duel |

```
                    N   hill path (150 m) to the SACRED GROVE ->  [grove 60x50: posts, blot stone, ash]
                              =
   ###########################=###################################
   #  byre ## [PEN 8x6]       =           stables ####  Kolfaxi  #
   #  ######                  =           #############          #
   #  <= Hagwood track (?A4)                                     #
   #   smithy ##          YARD 60 x 40       ?A5 knife post      #
   #   #forge #     ?A5 practice ring    L2 bonfire              #
   #   ########  C2 (night)                                      #
   #        ######################## LONGHALL 45 x 12 ######### #
   #        # +door  thrall corner   ===hearth===   L1 high seat# #
   #        #  ?skald   ?Thorvald god-post   ?A3 tafl   C1      # #
   #        ##################################################### #
   #  gate +========= road from the Ouse  P                      #
   ###################################################### jetty ~#
   ~~~~~~~~ frozen Ouse ~~~~~~~~~~~ HOLMGANG FIELD 40x30  X C3 ~~~~
```

**Holmgang arena.** The fighters must keep their feet on the cloak (3 x 3 m). The hazel square
(9 x 9 m) is where each second stands with the two spare shields. Spectators line the bank:
Sigtrygg's household on the west side, Hrolf's ravens on the east. The cloak's edges are rendered
with a pale fringe and a rumble in the controller when a heel nears it.

```
        Hrolf's ravens (east bank)
   + - - - - - - - - - - - +
   |  hazel square 9 x 9    |
   |      +---------+       |
   |      |  CLOAK  |       |
   |      |  3 x 3  |       |
   |      +---------+       |
   | your second     Bjarki's second (his brother)
   + - - - - - - - - - - - +
        Sigtrygg's household (west bank)
```

**Routes.** The feast is a free roam through areas 2 and 3; the night route is smithy, then the
hill path, then the grove (no branches; the grove has a **secret**: a hollow under Odin's ash with
a raven feather, `raven_feather`, which SQ2 also places, so finding it here starts SQ2 early as a
hint only). Checkpoints: C1 the toast, C2 the forge at night, C3 the cloak.

### 5.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions | Source |
|---|---|---|---|---|---|---|---|
| 1 | Arrival | K 1, E 1 | 2 | `cs_ch01_arrival`; ride Kolfaxi from the gate to the hall with Asgeir alongside (walk-and-talk; 1 ordinary choice) | Timeline, Traversal (riding), DialogueRunner | 60 s cutscene; 120 m road at a trot plus dismount = ~60 s; ~90 words of Asgeir | ports from prototype:ch1_start, ch1_arrive |
| 2 | Yule free roam | E 3, D 3 | 6 | Eydis at the door (the cow speech); 5 hotspots, player picks 4 (Eydis's knife-throwing in the yard, Sigtrygg, Hallbjorn the skald, Gytha and Orm, Thorvald); after the 2nd hotspot Hrolf arrives (dialogue-camera event with a 3-way choice) | DialogueRunner, Interaction, A5 mini-game (knife post) | ~300 words (trimmed from ~380: the cow speech and the Hrolf event keep every flag line; the skald and Thorvald hotspots lose one exchange each) ÷ 150 x 1.1 = 2.2 + 5 ordinary choices x 10 s = 0.8 → 3.0 min D (v1's 380 words came to 3.6, audit F6); walking hall and yard, the knife-throwing (5 throws), looking around = 3 min E | ports from prototype:ch1_hall_entry, ch1_hall, ch1_hall_eydis, ch1_hall_sigtrygg, ch1_hall_skald, ch1_hall_thrall, ch1_hall_godi (invitation part), ch1_hall_hrolf |
| 3 | The toast and the hammer | K 2, D 1 | 3 | `cs_ch01_toast`: Sigtrygg's toast (variants by Prologue flags), the hammer around Ulfr's neck; choice: wear it, kiss it, close a fist on it | Timeline, DialogueRunner | toast ~180 words acted with crowd = 2 min; choice + reactions ~60 words | ports from prototype:ch1_toast; scripts:Yule |
| 4 | Bjarki's insult | D 1 | 1 | Bjarki's jab (variants by the Saxon boy and the hammer); key choice; Thorvald states the holmgang law | DialogueRunner | ~100 words + key choice 30 s | ports from prototype:ch1_insult; scripts:Yule |
| 5 | The night before | E 1, D 2, I 1 | 4 | The forge with Eydis ("Are you afraid?"); weapon choice (sword, bearded axe, Dane axe); walk the icy hill path; the grove: a prayer (Thor, Christ, none); Thorvald casts the staves: pick 3 of 9 and read them | DialogueRunner, Traversal, InvestigationSystem (rune casting) | forge + weapon ~220 words + 2 choices = 2 min D (vigil prayer inside); hill path 150 m at 1.5–3.5 m/s with a raven and a lantern-post bark = 1 min E; rune casting 60 s | ports from prototype:ch1_night, ch1_weapon, ch1_vigil; rune casting ports from prototype:ch1_hall_godi (restaged in the grove) |
| 6 | Holmgang at dawn | K 0.5, C 4 | 4.5 | `cs_ch01_holmgang` (Thorvald hallows the cloak); the duel against Bjarki | Timeline, CombatDirector (holmgang ruleset) | 30 s; duel 2.7 min x 1.4 = 3.8, rounded to 4 | ports from prototype:ch1_holmgang |
| 7 | Aftermath | D 2, K 1.5 | 3.5 | Win: kill / spare / ransom; or yield / loss. Hrolf over the outcome; the fireside with Sigtrygg (the St Cuthred's plan; "Haldwick?" "No."); `cs_ch01_end`: Hrolf rides out | DialogueRunner, Timeline | key choice 30 s + ~200 words = 2 min D; `cs_ch01_aftermath` 50 s + `cs_ch01_end` 40 s | ports from prototype:ch1_win, ch1_kill, ch1_after_kill, ch1_after_spare, ch1_after_ransom, ch1_after_yield, ch1_after_loss, ch1_fireside, ch1_end |
| | **Total** | E 5, C 4, D 9, K 5, I 1 | **24** | | | | |

### 5.5 Encounters

**The holmgang against `bjarki`** (2.7 min first attempt on Warrior).

| Item | Design |
|---|---|
| Rules | First blood wins (a heavy hit or a riposte that lands on the body). Three shields each; a broken shield is replaced by your second at the cloak's edge (a 2 s exchange; the opponent must step back). One foot off the cloak: warning the first time, then retreat (Kin −5, once). Both feet off: flee (counts as a loss; Kin −10, Army −5). Yield: hold *lower weapon* for 2 s. |
| Bjarki's pattern | Aggressive. Opens with shield-shoves to push you to the edge. Three-hit combos; after the **third** blow he overcommits (1.2 s opening): Sigtrygg's advice "he overcommits after three" (ch1_night) is literally the tell. Below one shield, he switches to wild overhead swings. |
| Your weapon (from beat 5) | **Sword:** fastest riposte, best parry window (+0.05 s). **Bearded axe:** the hook pulls Bjarki's shield down (opens a heavy hit); breaks shields 30% faster. **Dane axe:** two-handed, no shield of your own; Eydis (or Asgeir, if Eydis is not your second) steps in with a shield when you call "Shield!" (3 uses, one per shield); heaviest hits. |
| Arena | 3 x 3 m cloak; the camera stays at a fixed-height orbit inside the 9 x 9 square |
| Scaling | Skald: Bjarki's opening lasts 2 s and he never shoves. Berserker: 2-hit tells mixed with 3-hit; he feints. Valhalla: no HUD; the cloak fringe is the only warning. |
| Choice and faction effects | `ch1_answer_goat`: Bjarki is enraged (+15% attack speed, but his opening lasts 1.5 s). `ch1_answer_ignored`: he is calm and blocks more (+1 shield shove per minute). `ch1_answer_sword`: standard. Kin Trusted or higher: the household's cheering adds Valour on each clean parry. `ch1_told_eydis_afraid`: Eydis, as your second, calls "Three!" just before his third blow (an audio tell; it is also an accessibility aid and can be forced on in Options). |

A5 knife-throwing (inside beat 2) is a 5-throw aim-and-release mini-game against Eydis
(`ch1_beat_eydis_knives` or, if the player throws the last knife wide on purpose,
`ch1_let_eydis_win`).

### 5.6 Choices

| Where | Options (flags) | Immediate effect | Long-term |
|---|---|---|---|
| Arrival | the liver, who's here, silence | Asgeir's reply (flavour; no flag in the prototype) | |
| Eydis, knife-throwing | beat her (`ch1_beat_eydis_knives`) or let her win (`ch1_let_eydis_win`); ask about her mother (`ch1_asked_eydis_mother`) | bond effects as in the prototype | SQ4 (Ragnhild's rune-stone) reads `ch1_asked_eydis_mother` |
| Sigtrygg | (talk) "That's war. It isn't murder." | | |
| Hallbjorn the skald | hear the Haldwick song (`ch1_skald_haldwick`); toss him silver for another (`ch1_paid_skald`); ask for the rest ("men say a daughter lived") | silver | A2 offered by Hallbjorn in the winter hub |
| Gytha and Orm | defend Gytha (`ch1_defended_gytha`), speak English to her (`ch1_spoke_english_gytha`), laugh (`ch1_laughed_at_gytha`) | Folk / Kin as in the prototype; Gytha's "two others" hook | SQ1 `sq_thrall` |
| Hrolf arrives | "And I remember who kicked it over." (`ch1_defied_hrolf`), welcome him (`ch1_welcomed_hrolf`), stare (`ch1_stared_hrolf`) | Bjarki's baggage-cart jab | Ch 2 Hrolf line (new read, see 6.11) |
| The hammer | wear it (`ch1_hammer_worn`), kiss it (`ch1_hammer_kissed`), close your fist on it | `thor_hammer_given`, item `thor_hammer` | Ch 3 buy (hammer trade), Ch 5 battle cry |
| **Bjarki's insult (key)** | "Say that with a sword in your hand, Bjarki." (`ch1_answer_sword`), "I don't speak goat." (`ch1_answer_goat`, Kin +5), ignore him (`ch1_answer_ignored`, Kin −5, Army −5) | the holmgang is set for dawn in every case (Bjarki challenges if you ignore him) | Bjarki's AI (5.5) |
| The forge | tell Eydis you are afraid (`ch1_told_eydis_afraid`) or not | bond | Eydis's "Three!" call |
| Weapon | sword, bearded axe, Dane axe | holmgang moveset (equipment; no flag) | kept as the starting weapon for Ch 2 |
| The vigil | Thor (`ch1_prayed_thor`), Christ (`ch1_prayed_christ`), none (`ch1_prayed_none`) | dream flash | Name callbacks (Act II baptism may read) |
| Rune casting | the three staves read (`ch1_rune_reading`) | Thorvald's reading (Thurs, Raido, Othala: thorn, journey, home) | |
| **The holmgang result (key)** | kill (`bjarki_dead`, Army +10), spare (`bjarki_spared`, Kin +10, Army −5), ransom (`ch1_bjarki_ransomed`, Kin +5, Army −5, +30 silver); yield (`lost_to_bjarki` + `yielded_to_bjarki`, Army +5, Kin −10); lose (`lost_to_bjarki`, Army +5, Kin −5) | Hrolf's reaction; after a kill, take Bjarki's axe (`ch1_took_bjarki_axe`, item `bjarki_axe`) | SQ3 needs `bjarki_dead`; Ch 4 Thing variants; Act I summary |
| Fireside | ask about Haldwick (`ch1_asked_haldwick`) | Sigtrygg: "No." | Ch 5 almost-confession |

### 5.7 Cutscenes

| Id | Length | Type | Shot outline |
|---|---|---|---|
| `cs_ch01_arrival` | 60 s | Timeline | 1. Wide: a rider on a black horse on the frozen Ouse road at dusk; title "Chapter 1: Ulfr Sigtryggsson". 2. The steading below, Yule fires. 3. Close: Ulfr's face under a wolf-fur hood; the scar on his palm as he takes off a glove. 4. Asgeir at the gate raises a horn. 5. Control: Ulfr on Kolfaxi at the gate. |
| `cs_ch01_hrolf_entry` | 25 s | dialogue camera (counted in D) | The doors bang open; snow; Hrolf in his bearskin with his ravens; one eye scanning the hall; it lands on Ulfr. |
| `cs_ch01_toast` | 120 s | Timeline | 1. Sigtrygg stands; the hall quietens (wide). 2. His toast, acted, with cut-aways to Eydis, Thorvald, Hrolf (not drinking), Bjarki (smirking). 3. Variant line by Prologue flag (Saxon boy, name). 4. He lifts the hammer from his own neck. 5. Close: the iron hammer settles on Ulfr's chest. 6. The hall roars. Hand-off to the dialogue camera for the hammer choice. |
| `cs_ch01_holmgang` | 30 s | Timeline | Grey dawn; breath steam; Thorvald pegs the cloak and speaks the law; the seconds take the spare shields; Bjarki rolls his shoulders; low angle on Ulfr's boots stepping onto the cloak. |
| `cs_ch01_aftermath` | 50 s | Timeline (4 variants) | Kill: Hrolf kneels by the body: "He was my sister's son..." / "So do I." Spare: Bjarki dragged off; Hrolf's single look. Ransom: three marks of silver dropped on the cloak. Loss / yield: Sigtrygg hauls Ulfr up. |
| `cs_ch01_end` | 40 s | Timeline | Hrolf and his ravens ride out over the ice at night; Hrolf turns in the saddle. Key line (variant by outcome): "Long summers are full of accidents." Cut to black; the winter hub opens. |

### 5.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Source |
|---|---|---|---|---|
| `dlg_ch1_arrive` | Asgeir, Ulfr | 6 | 1 | ports from prototype:ch1_arrive |
| `dlg_ch1_hall_entry` | Eydis, Ulfr | 6 | 0 | ports from prototype:ch1_hall_entry |
| `dlg_ch1_eydis_knives` | Eydis, Ulfr | 8 (+1 new line if `pro_eydis_friend`) | 2 | ports from prototype:ch1_hall_eydis |
| `dlg_ch1_sigtrygg` | Sigtrygg, Ulfr | 6 | 1 | ports from prototype:ch1_hall_sigtrygg |
| `dlg_ch1_skald` | Hallbjorn, Ulfr | 7 | 2 | ports from prototype:ch1_hall_skald |
| `dlg_ch1_thrall` | Orm, Gytha, Ulfr | 7 | 1 | ports from prototype:ch1_hall_thrall |
| `dlg_ch1_godi_invite` | Thorvald, Ulfr | 4 | 0 | ports from prototype:ch1_hall_godi (first part only) |
| `dlg_ch1_hrolf` | Hrolf, Bjarki, Ulfr | 7 | 1 | ports from prototype:ch1_hall_hrolf |
| `dlg_ch1_hammer` | Sigtrygg, Ulfr | 3 | 1 | ports from prototype:ch1_toast |
| `dlg_ch1_insult` | Bjarki, Ulfr, Thorvald | 9 | 1 key | ports from prototype:ch1_insult; scripts:Yule |
| `dlg_ch1_forge` | Eydis, Ulfr, Sigtrygg (1 line) | 12 | 2 | ports from prototype:ch1_night, ch1_weapon |
| `dlg_ch1_grove` | Ulfr (prayer), Thorvald | 8 | 2 (prayer; staves) | ports from prototype:ch1_vigil + ch1_hall_godi (rune part) |
| `bark_ch1_holmgang` | Bjarki, Eydis, crowd | 10 barks | 0 | ports from prototype:ch1_holmgang combat lines |
| `dlg_ch1_after_*` | Hrolf, Bjarki, Sigtrygg, Eydis | 6–8 per variant | 1 (take the axe) | ports from prototype:ch1_win, ch1_after_kill / spare / ransom / yield / loss |
| `dlg_ch1_fireside` | Sigtrygg, Ulfr | 12 | 1 | ports from prototype:ch1_fireside |

**New line** (`dlg_ch1_eydis_knives`, only if `pro_eydis_friend`): as she pulls her knives from
the post, Eydis nods at Ulfr's belt.

> **EYDIS (N):** You still carry it. My little knife. You were a skinny thing who cried in Saxon,
> and I gave you my best knife, and you never once gave it back.
> **ULFR (N):** You never asked.
> **EYDIS (N):** I'll ask when the world ends. Keep it till then.

### 5.9 Side content and companion moments

- **Unlocks for the winter hub** (section 10): SQ1 `sq_thrall` (Gytha's "two others"), SQ2
  `sq_odin` (Thorvald, after the grove), SQ3 `sq_feud` (only if `bjarki_dead`), SQ4 `sq_boar`
  (Eydis), A1 `hub_w_*` talks, A2 the Pictish fort (Hallbjorn offers it if the player listened
  to him in beat 2, else Sigtrygg mentions it at the hearth), A3 tafl (Sigtrygg's board), A4
  hunts (Hagwood track), A5 Yule games (stone-skimming on the ice, practice bouts).
- **Companion moments:** Eydis's knife-throwing and her forge scene; Eydis as your second at the
  holmgang; Sigtrygg's hand on your neck after the toast; Kolbeinn (15) asks to carry your spare
  shield (one line) and is told to stand back, which sets up his Ch 2 role.

### 5.10 Failure states, retries and accessibility

| Beat | Can fail? | What happens |
|---|---|---|
| 1–5 | no | |
| 6 holmgang | no game over | Losing (health 0, or Bjarki lands first blood, or both feet off) is a story outcome. The game offers **Accept the outcome** (plays the loss branch) or **Retry from the cloak** (checkpoint C3). Yield is always a deliberate hold. Average retries are in the x1.4 factor. |

**Accessibility:** "Three!" audio tell; hold-to-parry; the cloak edge rumble and fringe can be
made louder and brighter; the knife-throwing post has an aim-assist toggle; the rune casting can
be played with a list view of the 9 staves (no fine pointing).

### 5.11 Reactivity

1. **Toast variants** read `spared_saxon_boy` / `killed_saxon_boy` and `name_said` /
   `stayed_silent` / `spat_at_sigtrygg` (prototype).
2. **Bjarki's insult** varies by the Saxon boy and by `ch1_hammer_*` (prototype).
3. **Eydis's knife line** reads `pro_eydis_friend` (new read; the flag was *not read yet*).
4. **Bjarki's AI** reads `ch1_answer_goat` / `ch1_answer_ignored` (new; 5.5).
5. **Thorvald's reading** gives a fourth stave line if `pro_confessed_cake`: "You tell the
   truth even to priests. The staves like that." (new read; one line).
6. **Hallbjorn's "a daughter lived"** gets Ulfr's voiced thought if `pro_promised_leofrun`:
   "Wolf-queen. I promised her a game." (new read).

### 5.12 3D gameplay added

| Added | Minutes | Replaces in the prototype |
|---|---|---|
| Riding into the steading with Asgeir | 1 E | a narration paragraph |
| The feast as a walkable hall and yard with A5 knife-throwing | 3 E | a hotspot menu |
| The night walk up the hill path to the grove | 1 E | a scene change |
| Rune casting as an interactive puzzle | 1 I | a choice inside a hall conversation |
| The holmgang as a real-time duel on a 3 x 3 m cloak with ring-out pressure | 4 C | a combat screen |

---
## 6. Chapter 2: The Monastery Raid

### 6.1 Header

| Item | Value |
|---|---|
| Chapter | 2: **The Monastery Raid** |
| Year and season | early spring 883, in Lent (about March); Kolbeinn has just turned 15 |
| Location ids | `st_cuthreds` (beach, gate-field village, chapel, cloister, archive, sacristy); at sea: the `sea_wolf` and Hrolf's `corpse_gull` |
| Unity scenes | `L_sea_wolf_voyage` (deck at sea; reused for the voyage home), `L_st_cuthreds` |
| Critical-path target | **30 min** (E 4, C 9, D 7, K 5, I 5) |
| Optional target | 0 inside the chapter; the full charter text (about 200 words) can be read in the Journal (1 min, optional) |
| Intensity | 4 |
| Playable character | `ulfr`; companions: Eydis, Kolbeinn, Asgeir (AI allies in the fights), Wynstan (from beat 4) |

### 6.2 Goals

| | |
|---|---|
| **Player goals** | Row to St Cuthred's; win the beach and the gate-field; find what the monks hid; decide what happens to the monks; get back to the ships through the fire. |
| **Story purpose** | Brother Wynstan meets Ulfr and hears Northumbria in his voice: "A Saxon wearing a Dane's skin." The **Haldwick Charter** is found: Haldwick granted to Osric "should Eadwulf die without heir", dated 29 September 867, one week before the fall. Cenwulf, a grey lay-brother here, is taken captive without either man knowing the other. Hrolf's suspicion of Ulfr grows. |
| **What the player learns** | Wave combat with AI allies and simple companion commands (*With me*, *Hold*); the rowing beat (the same rhythm as the Heave in a shield-wall); examine-and-deduce; a timed search under smoke (crouch to breathe); a running fight through fire; the translation choice. |

### 6.3 Level layout

**L_sea_wolf_voyage.** The Sea-Wolf is a 24 m longship (16 oar benches, a mast step, a steering
oar). The deck is walkable at sea; Hrolf's Corpse-Gull rows 30 m off the steerboard side. The
level starts at the steading jetty (boarding, about 30 s), so the hub exit is part of the walk.

**L_st_cuthreds** (about 300 x 200 m; the playable part is a corridor up from the sea):

| # | Area | Size | Landmarks | Use |
|---|---|---|---|---|
| 1 | The beach | 120 x 40 m | the ships' landing; stake-line in the surf; a burning fish-shed | wave 1 |
| 2 | The dune path | 60 m long, 6 m wide | a wrecked boat (cover); a dune crest with an archer | wave 2 |
| 3 | The gate-field village | 80 x 60 m | eleven cottages; the gatehouse; the mill race; a pound with goats | wave 3; the grey lay-brother; the monk with the child |
| 4 | The precinct | 70 x 50 m inside a bank and fence | the chapel porch (the altar-cross); the bell-cote | the fake gilding |
| 5 | The chapel | 24 x 10 m | painted rood; the altar; the sacristy door (11 old monks hide inside) | Wynstan |
| 6 | The cloister | 20 x 20 m | covered walk; a well; the infirmary door | running fight |
| 7 | The archive | 14 x 8 m, two floors (ground + gallery) | 12 book-presses numbered I–XII; the scriptorium desk; a ladder; the seal chest | the search |
| 8 | The beach camp (evening) | 100 x 40 m along the shore | four fires: Sigtrygg's, Hrolf's, the captives', Eydis's | camp walk |

```
                          (inland: the fyrd comes from here in beat 6)
             ############ PRECINCT ##############
             #  bell-cote   CLOISTER 20x20  #    #
             #  ARCHIVE 14x8 [I..XII] X C2  #    #
             #  ###### ######   well   infirmary  #
             #  CHAPEL 24x10  +sacristy      #    #
             #   ! altar     porch(cross) ?  #    #
             ###########+ gate ###############    #
     cottages  .  .  ! monk & child  .  mill-race ~~~~
     .  goats  .   GATE-FIELD 80x60  E3 C1  .      ~~
     . . . . .  grey lay-brother ! . . . . .       ~~
                    = dune path (60 m)  E2  (archer on crest)
                    =   wrecked boat h
    ~~~~~~~~~~~~ BEACH 120x40  E1 ~~~~~~ fish-shed (burning)
    ~~~~ Sea-Wolf P ~~~~~~ Corpse-Gull ~~~~~~~~~~~~~~~~~~~~
```

**Routes.** Main route: beach, dune path, gate-field, precinct gate, chapel, archive, cloister
and back down to the beach. Alternate route in wave 2: along the mill race (wading, slower, but
flanks the archer). Alternate route out in beat 6: through the infirmary garden (fewer enemies,
more fire). Secret: a drain under the precinct fence beside the bell-cote (crouch) that reaches
the archive's back door, used on the "archive late" branch. Checkpoints: C1 the gate-field (after
wave 3), C2 the archive door, C3 the cloister (start of the running fight).

### 6.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions | Source |
|---|---|---|---|---|---|---|---|
| 1 | The voyage | E 2, D 1, K 1 | 4 | `cs_ch02_open`; board at the jetty; walk the deck; take an oar (row on the drum beat); talk to Eydis, Kolbeinn, Asgeir; Hrolf shouts his orders from the Corpse-Gull ("Monks are cattle"); answer or mock him | Timeline, Traversal, rowing beat (ShieldWallDirector's beat clock), DialogueRunner | 60 s cutscene; boarding 30 s + deck 90 s = 2 min E with ~100 words of walk-and-talk; ~128 words + 2 choices = 1 min D | ports from prototype:ch2_start, ch2_oars |
| 2 | Landing: beach, dune path, gate-field | C 5 | 5 | Three waves with Eydis, Kolbeinn and Asgeir | CombatDirector (waves), CompanionAI | 3 waves x 1.3 min = 3.9 x 1.25 = 4.9 | ports from prototype:ch2_landing (gauntlet staged as 3 waves) |
| 3 | The gate-field and the porch | D 1, C 1, I 1 | 3 | Asgeir and the grey lay-brother (save him or leave him); Brother Eanbald and the miller's daughter (15 s timed); a 1-minute scuffle; then at the chapel porch Grim and two ravens prise up the great altar-cross: examine it, find the copper under the gilt, decide what to tell Grim | DialogueRunner, CombatDirector, InvestigationSystem (examine) | ~128 words + 2 choices; scuffle 0.8 x 1.25; examine 60 s | ports from prototype:ch2_gatefield; the porch scene is **new** |
| 4 | The chapel: Wynstan | D 2, K 1 | 3 | Wynstan blocks the sacristy door; "A Saxon wearing a Dane's skin."; 11 old monks inside; "Why didn't you run?" | DialogueRunner, Timeline | ~250 words + 1 choice; `cs_ch02_chapel` 60 s | ports from prototype:ch2_chapel; scripts:the Monk |
| 5 | The archive under rising smoke | I 4, D 1 | 5 | Choose: with Wynstan, alone, or skip. Search 12 presses for 3 clues inside a 4-minute smoke timer; find the charter; Wynstan (or Ulfr, slowly) reads it; seal flash: "A boar on a ship" | InvestigationSystem (timed search), DialogueRunner | ~12 presses x ~15 s + travel between floors = ~4 min; reading ~120 words | ports from prototype:ch2_archive_with, ch2_archive_alone (and ch2_archive_late on the skip branch) |
| 6 | The monks, then out through the fire | K 1, C 3 | 4 | Key choice: free the monks, burn the monastery, or take Wynstan as a thrall; `cs_ch02_decision` (variant); the fyrd arrives: fight out through the cloister and the burning precinct to the beach | DialogueRunner, Timeline, CombatDirector (running fight), fire hazards | key choice 30 s inside the cutscene minute; running fight 2.4 x 1.25 = 3 | ports from prototype:ch2_decision, ch2_freed, ch2_thrall, ch2_burned |
| 7 | Beach camp and the voyage home | E 2, D 2, K 2 | 6 | `cs_ch02_departure`; walk the beach camp between four fires; Hrolf's suspicion (lie / truth / defy); Sigtrygg: "Don't ever talk to that man alone"; Wynstan's offer to teach letters; at sea: translate between Eydis and Wynstan; night: tell Eydis about the charter or not; `cs_ch02_end` | Traversal, DialogueRunner, Timeline | camp walk 2 min (fires 25–30 m apart); ~256 words + 3 choices = 2 min D; 50 + 30 + 40 s of cutscene | ports from prototype:ch2_departure, ch2_voyage, ch2_letters, ch2_camp, ch2_night, ch2_end |
| | **Total** | E 4, C 9, D 7, K 5, I 5 | **30** | | | | |

**Branch check (±15% rule).** With Wynstan: 30 min. Alone: 30 min (reading is slower, the
search has no hints). Skip, then the late dash (`ch2_archive_late`, 2-minute search of 3
burning chests): about 27 min (−10%). Skip and leave the archive to burn (`ch2_archive_left`,
`ch2_charter_burned`): the burning-archive shot (30 s) and Wynstan's anger (40 s) replace the
search, then the **scriptorium dash** (I 1, E 1): as the roof goes, Wynstan (or Ulfr alone) runs
the burning scriptorium for 60 s and pulls out the charter's **seal half** only (the grant text burns:
`ch2_charter_burned` still holds; card *Half a seal* for the Ch 9 tablet). About 28 min (−7%; audit F12).
All branches are inside ±15%.

### 6.5 Encounters

| Encounter | Enemies | Arena notes | Warrior tuning | Scaling | Faction / choice effects |
|---|---|---|---|---|---|
| Wave 1, the surf line | 2 `fyrdman`, 2 `saxon_spearman` (the monastery's coast-watch) | knee-deep surf slows everyone by 30%; stakes break line of sight | 1.3 min; 2 attacker tokens | Skald −1; Berserker +1 | Kin Trusted or higher: Sigtrygg's men land first and you face only 3 |
| Wave 2, the dune path | 3 `fyrdman`, 1 `fyrdman` with a bow on the crest | narrow path; the wrecked boat is cover; the mill-race flank reaches the archer | 1.3 min | as above | Army Distrusted or lower: Hrolf's crew lands late and wave 2 has +1 fyrdman |
| Wave 3, the gate-field | 4 `fyrdman`, 1 `saxon_thegn` (the reeve, shield and sword) | open ground between cottages; goats scatter (they block for a moment) | 1.3 min; the reeve uses shield-bash | as above | `bjarki_spared`: Bjarki fights on the far side and kills the reeve if you are slow (one bark) |
| The scuffle | Kolbeinn (non-lethal, fists) if you stop him; otherwise 2 `fyrdman` from the gatehouse | gate-field corner | 0.8 min | | `ch2_stopped_kolbeinn` picks the scuffle |
| Running fight | group A: 3 `fyrdman` in the cloister; group B: 2 `saxon_spearman` + 1 `saxon_thegn` (riders, dismounted) at the precinct gate; fire hazards (falling thatch every 20–30 s on the burning paths) | the infirmary garden route has 1 fewer enemy and 2 more fire hazards | 2.4 min | as above | `monks_freed`: the fleeing monks lead the fyrd away (group B −1). `monastery_burned`: the smoke brings them sooner (group B +1). `wynstan_thrall`: Wynstan must be kept within 10 m (he follows; he cannot die; if left behind he waits at the last cover) |

Allies: Eydis (spear and shield; aggressive), Asgeir (old, defensive, calls out flankers),
Kolbeinn (nervous; on Warrior he needs saving once in wave 3, a scripted moment: help him within
8 s and he survives with a cut; otherwise he is knocked down and Asgeir drags him up; nobody dies).

### 6.6 Choices

| Where | Options (flags) | Immediate effect | Long-term |
|---|---|---|---|
| Hrolf's orders | answer (`ch2_hrolf_answered`) or mock (`ch2_hrolf_mocked`); an Eydis prayer joke (`ch2_eydis_prayer_joke`) | Army / Kin as in the prototype | callbacks |
| The grey lay-brother | save him from Asgeir (`ch2_saved_old_man`) or leave him (`ch2_old_man_left`) | he is taken captive either way | Ch 3: Cenwulf remembers the Dane who stopped the axe |
| The monk and the child (timed 15 s) | let them go (`ch2_let_child_go`), stop Kolbeinn (`ch2_stopped_kolbeinn`), the child is taken (`ch2_child_taken`) | Folk / Army as in the prototype | the miller's daughter is in the pen in Ch 3 if taken (`ch3_fed_girl`) |
| **The altar-cross (new)** | tell Grim where monks hide plate (`ch2_told_grim_plate`, Army +3, Church −3), lie that it is buried in the hills (`ch2_hid_the_plate`, Church +3, Army −2), or say nothing (neither flag) | Grim's reaction | Ch 2 camp: Hrolf's suspicion line changes; Ch 4: Grim's line when he catches you |
| Wynstan | dead mother (`ch2_wynstan_dead_mother`), "I don't remember" (`ch2_wynstan_dont_remember`), disarm him (`ch2_wynstan_disarmed`); the cross's secret (`ch2_cross_secret`) | trust.wynstan | |
| The archive | with Wynstan, alone, skip; outcome `searched_archive`, item `charter`, `ch2_charter_read`, `ch2_charter_hidden_wynstan`; on the late branch `ch2_archive_left` leads to `ch2_charter_burned` | the charter | Act II proof (Ch 6, Ch 9, Ch 12) |
| **The monks (key)** | free them (`monks_freed`: Church +15, Folk +5, Army −10, trust.wynstan +2), burn the monastery (`monastery_burned`: Army +15, Church −25, trust.wynstan −2), take Wynstan as a thrall (`wynstan_thrall`) | variant scenes: freed path, Hrolf finds a wooden cross (lie / defy / Eydis covers if bond.eydis ≥ 2); thrall path: buy the old monks for 5 silver (`ch2_bought_old_monks`), plead bad luck (`ch2_begged_for_monks`), say nothing (`ch2_old_monks_died`) | SQ18 needs `monastery_burned`; Wynstan's whole arc |
| Hrolf's suspicion at camp | lie, truth, defy (`ch2_hrolf_suspicion_defy` and siblings) | Army / Kin as in the prototype | Ch 4 `ch4_hrolf_suspects` |
| Translate on the voyage | true, kind, wicked (`ch2_translated_*`) | bond / trust | Ch 5 reads `ch2_translated_wicked` |
| Letters | yes (`ch2_letters_yes`), curses only (`ch2_letters_curses`), no (`ch2_letters_no`) | | the spring hub letters talk (`hub_s_wynstan_letters`) |
| Night with Eydis | tell her about the charter (`ch2_told_eydis_charter`) or not | bond | Ch 4 river scene |

### 6.7 Cutscenes

| Id | Length | Type | Shot outline |
|---|---|---|---|
| `cs_ch02_open` | 60 s | Timeline | 1. Grey sea, two dragon-ships; title "Chapter 2: The Monastery Raid". 2. Under the Sea-Wolf's prow: Ulfr at the steering oar. 3. The Corpse-Gull alongside, Hrolf standing on the strakes. 4. A headland, a bell-cote, smoke from a cooking fire. 5. Control on deck. |
| `cs_ch02_chapel` | 60 s | Timeline into dialogue camera | 1. Ulfr kicks the chapel door; light through smoke. 2. A young monk with a candlestick in front of the sacristy door. 3. Ulfr speaks; Wynstan's face changes. Key line: "A Saxon wearing a Dane's skin." 4. Behind the door, eleven old faces. |
| `cs_ch02_decision` | 60 s (3 variants) | Timeline | Freed: the old monks file up the hill path in the smoke; Hrolf arrives and finds a wooden cross in the mud. Burned: Ulfr carries the torch; the thatch catches; Wynstan watches. Thrall: the collar; the old monks left kneeling. Each ends with the bell falling and a horn: "The fyrd!" |
| `cs_ch02_departure` | 50 s | Timeline | The ships pushed off the beach at dusk; captives in the bilge; the grey lay-brother's back (face hidden by a hood of sacking). |
| `cs_ch02_voyage_home` | 30 s | Timeline | Night sea, a lantern, Eydis and Wynstan on opposite benches; hand-off to the translate choice. |
| `cs_ch02_end` | 40 s | Timeline | The steading jetty at dawn; captives led to the pen; the old lay-brother lifts his head and looks at Ulfr's back for a long moment (Cenwulf; the audience may guess). |

### 6.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Source |
|---|---|---|---|---|
| `dlg_ch2_oars` | Eydis, Kolbeinn, Asgeir, Hrolf (shouted), Ulfr | 16 (trimmed from the prototype's longest scene) | 2 | ports from prototype:ch2_oars |
| `bark_ch2_landing` | allies, fyrd | 15 barks | 0 | ports from prototype:ch2_landing; **new** wave barks |
| `dlg_ch2_gatefield` | Asgeir, the grey lay-brother, Eanbald, Kolbeinn, the miller's daughter, Ulfr | 12 | 2 (one timed) | ports from prototype:ch2_gatefield |
| `dlg_ch2_porch` | Grim, 2 ravens, Ulfr | 9 | 1 | **new** (lines below) |
| `dlg_ch2_chapel` | Wynstan, Ulfr, old monks | 16 | 2 | ports from prototype:ch2_chapel; scripts:the Monk |
| `dlg_ch2_archive` | Wynstan, Ulfr | 10 (with) / 6 (alone) | 1 | ports from prototype:ch2_archive_with, ch2_archive_alone, ch2_archive_late |
| `dlg_ch2_decision` | Ulfr, Wynstan, Hrolf, Eydis | 8 per variant | 1 key + 1 | ports from prototype:ch2_decision, ch2_freed, ch2_thrall, ch2_burned |
| `dlg_ch2_camp` | Hrolf, Sigtrygg, Wynstan, Ulfr | 14 | 2 | ports from prototype:ch2_departure, ch2_camp, ch2_letters |
| `dlg_ch2_voyage` | Eydis, Wynstan, Ulfr | 7 | 1 | ports from prototype:ch2_voyage |
| `dlg_ch2_night` | Eydis, Ulfr | 8 | 1 | ports from prototype:ch2_night |

**New key scene, `dlg_ch2_porch` (the fake gilding).** Grim and two of Hrolf's ravens are prising
the great altar-cross out of its socket in the chapel porch. The player can examine it (rotate it
in the examine view: the weight, a knife-scratch at the foot, the colour under the scratch).

> **GRIM (N):** Gold. A cross of gold as long as my arm. Hrolf will give me a ship for this.
> *(Ulfr examines the cross. The scratch shows red metal under a skin of yellow.)*
> **ULFR (N):** It's copper. Look where your knife went in. Red underneath. The gold's thinner
> than a fish's skin.
> **GRIM (N):** ...Copper.
> **ULFR (N):** Monks know when raiders come. Lent, before the sea calms. They put the copper on
> the altar and the silver somewhere else.
> **GRIM (N):** Then where's the silver, Sigtrygg's son? You seem to know how monks think.
> **CHOICE (10 s):**
> 1. "Under the floor. Sacristies have floors." → `ch2_told_grim_plate` (Army +3, Church −3)
>    **GRIM (N):** Ha. A nose for silver. Hrolf will like that. *(He looks at you a moment too long.)*
> 2. "Buried in the hills by now, with the abbot's mule." → `ch2_hid_the_plate` (Church +3, Army −2)
>    **GRIM (N):** Then we'll take the copper and burn the mule.
> 3. *(Shrug and walk into the chapel.)* → no flag
>    **GRIM (N):** Saxon churches. All wrapping and no meat.

### 6.9 Side content and companion moments

- **No new side quests** unlock in Ch 2; Ch 3 follows on the same night, then the spring hub.
- **Companion moments:** Eydis at the oar and in every wave; saving Kolbeinn in wave 3; Asgeir
  and the grey lay-brother; Wynstan's first scene; the translate choice on the voyage; Eydis at
  night (the charter).
- **Journal:** the charter's full text (optional reading, about 1 min); the *Thoughts* page gets
  Ulfr's cut inner lines for the chapter.

### 6.10 Failure states, retries and accessibility

| Beat | Can fail? | What happens |
|---|---|---|
| 2 waves | yes | death returns to the start of the current wave; allies reset |
| 3 scuffle | yes (non-lethal) | knocked down by Kolbeinn: he laughs, helps you up, and the scene plays as if you had stopped him (the flag is still set) |
| 5 smoke timer | soft | when the timer runs out, Wynstan or Eydis drags Ulfr out coughing; the game offers **Retry the search** (checkpoint C2) or **Go on** (the charter burns: `ch2_archive_left`, `ch2_charter_burned`) |
| 6 running fight | yes | death returns to C3, the cloister |

**Accessibility:** crouch-to-breathe can be turned into an automatic "low stance" in smoke; the
smoke timer can run at x1.5 in assist mode; the examine view highlights the scratch after 30 s;
fire flicker obeys *reduce flicker*; rowing accepts any press within the beat window.

### 6.11 Reactivity

1. Hrolf's shouted orders add a jab by Ch 1 answer: `ch1_defied_hrolf` ("Still remembering
   things, Ulfr?"), `ch1_welcomed_hrolf` ("Sigtrygg's son pours good ale, I'll give him that"),
   `ch1_stared_hrolf` (silence, then a laugh) (new reads).
2. The Corpse-Gull's crew reflects the holmgang: `bjarki_dead` puts Bjarki's brother at the
   Corpse-Gull's bow, staring; `bjarki_spared` / `ch1_bjarki_ransomed` puts Bjarki at an oar,
   rowing badly (new reads).
3. Kolbeinn asks on deck, if `spared_saxon_boy`: "Is it true you let a Saxon boy run, on your
   first raid?" (new read; one exchange).
4. Wave 1 and wave 2 sizes read Kin and Army tiers (6.5).
5. Hrolf's suspicion at camp reads the new `ch2_told_grim_plate` / `ch2_hid_the_plate`: told:
   "Grim says you've a nose for church silver. A Saxon nose, he says."; hid: "Grim found the
   silver under the sacristy floor. Funny. You said the hills." (new).
6. Eydis covers for you with the wooden cross only if bond.eydis ≥ 2 (prototype).

### 6.12 3D gameplay added

| Added | Minutes | Replaces in the prototype |
|---|---|---|
| Walkable deck with the rowing beat | 2 E | a dialogue screen |
| Beach, dune path and gate-field as three real-time waves with allies | 5 C | a gauntlet screen |
| The fake gilding: examine-and-deduce | 1 I | (new) |
| The archive as a two-floor timed search | 4 I | a choice and a reading screen |
| Running fight through the burning precinct | 3 C | a narration paragraph |
| Walkable beach camp | 2 E | a scene change |

---
## 7. Chapter 3: The Old Man in Chains

### 7.1 Header

| Item | Value |
|---|---|
| Chapter | 3: **The Old Man in Chains** |
| Year and season | spring 883 (the ships come home from St Cuthred's; rain, mud, lambing) |
| Location ids | `sigtrygg_steading` (jetty, storehouse, longhall, pen and byre-yard, watch hut, brewhouse, the river treeline) |
| Unity scenes | `L_sigtrygg_steading` (spring night variant), with Folkmar's ship moored at the jetty |
| Critical-path target | **22 min** (E 3, C 1, S 6, D 7, K 4, I 1), route-weighted (see 7.4) |
| Optional target | questions 5 and 6 to Cenwulf, +1.5 min (optional) |
| Intensity | 3 (quiet, then the most personal scene in Act I, then a tense night) |
| Playable character | `ulfr`; Cenwulf (`cenwulf_old`, 68) follows on the free route |

### 7.2 Goals

| | |
|---|---|
| **Player goals** | Bring the captives home; find out who the old man in the pen is; ask him about the night Haldwick fell; decide what to do with him: free him, buy him, or leave him to the Frisian slaver. |
| **Story purpose** | Cenwulf recognises the scar ("The sharp end belongs to the other fellow"). Aldric's past stops being a dream: Leofrun is alive (`knows_leofrun_alive`), the postern was barred from the inside, Osric wept and paid for a mass. The first Oath-Token is possible (`cenwulf_freed` or `cenwulf_bought`). Sigtrygg sees more than he says. |
| **What the player learns** | The memory board (an I-system used again in Act II); medium stealth with **escort** (Cenwulf is slow and coughs); the language bluff; that every route through a key choice is a full piece of gameplay. |

### 7.3 Level layout

Same map as Ch 1 (section 5.3), at night in spring rain. Changes: the pen holds the St Cuthred's
captives (Cenwulf, the old monks if any were kept, the miller's daughter if `ch2_child_taken`);
Folkmar's broad Frisian trading ship is moored at the jetty; the watch hut by the gate is lit;
the brewhouse (12 x 8 m, behind the longhall) is open for the buy route.

```
                         N   (the rise where Sigtrygg watches: L3)
                                    L3
   ######################################################################
   #  byre-yard ####################           stables ##### dogs (kennel) #
   #  # PEN 8x6  X  Cenwulf  #  ? miller's girl                         #
   #  ###########+##########    h haystack     h cart                     #
   #      h  water trough     YARD (rain)            h woodpile            #
   #   smithy ## (Eydis)                                                  #
   #   ########      ####### LONGHALL ########  brewhouse ## (Orm)       #
   #                 #  hearth (Thorvald)    #  ##########               #
   #  watch hut [key] ##########################                         #
   #  + gate (Geir)  C1                                                  #
   ####=######################################## jetty ~ FOLKMAR'S SHIP ~#
   ~~~~~ river ~~~~~~~ treeline (A: the alder path) ~~~ ford ~~~ S: reed bed ~~
 L3 = the rise above the steading. C1 = the pen at night. C2 = the treeline (free route).
```

**Routes on the free route (`ch3_free_cenwulf`).** Main: pen, behind the haystack, along the
woodpile, past the gate while Geir walks his round, to the treeline (about 140 m of escort).
Alternate: through the smithy (Eydis looks up, says nothing if bond.eydis ≥ 2, else she asks one
question; the bluff choice) and along the alder path. Secret: the reed bed at the river's edge,
reached by wading (Cenwulf's cough is masked by the weir; slow, 0.7 m/s). Checkpoints: C1 the
pen at night, C2 halfway (the woodpile), C3 the treeline.

### 7.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions | Source |
|---|---|---|---|---|---|---|---|
| 1 | Homecoming | K 1, E 1, D 1 | 3 | `cs_ch03_homecoming`; walk with Wynstan from the jetty to the storehouse; on the thrall path, the collar choice; the tally-stick count of the plunder (cut a notch per sack) | Timeline, Traversal, Interaction, DialogueRunner | 60 s; 80 m walk + 6 notches = 60 s; ~128 words + 1 choice | ports from prototype:ch3_start, ch3_homecoming |
| 2 | The pen at night | K 2, D 2 | 4 | Thorvald at the hearth ("two wolves"); take bread to the pen (feed the girl, optional); the old man sees the scar; `cs_ch03_recognition`, `cs_ch03_flash`; "Aldric. Christ have mercy." | DialogueRunner, Timeline | ~250 words + 1 ordinary choice = 2 min; 2 cutscenes x 60 s | ports from prototype:ch3_evening, ch3_pen; scripts:the Old Man |
| 3 | Questions and the memory board | D 2, I 1 | 3 | Ask 4 of 6 questions (the monastery, Leofrun, Father's men, who searched, the postern, Hwita); place memory cards on the night's timeline | DialogueRunner, InvestigationSystem (memory board) | ~250 words = 2 min; board 60 s | ports from prototype:ch3_cenwulf_talk; the board is **new** |
| 4 | Night talk | E 1, D 1 | 2 | Geir sends Ulfr away from the pen; Ulfr's reckoning (2 voiced lines); walk to Wynstan (byre loft) or Eydis (smithy, if bond.eydis ≥ 2) | Traversal, DialogueRunner | 60 s walk; ~128 words | ports from prototype:ch3_pen_leave, ch3_reckoning, ch3_wynstan_talk, ch3_eydis_talk |
| 5 | The decision and its route | see below | 10 | Key choice (30 s): free him, buy him, leave him; then the route | | route-weighted | ports from prototype:ch3_decide, ch3_free_*, ch3_buy, ch3_leave, ch3_end |
| | **Total (free route)** | E 3, C 1, S 6, D 7, K 4, I 1 | **22** | | | | |

**Beat 5 by route** (every route lands within ±15% of 22 minutes):

| Route | Steps | Types | Min | Chapter total | vs 22 |
|---|---|---|---|---|---|
| **Free** (expected ~55% of players) | prepare (wool or mail; bread, rope; take the key from the watch hut or Geir's belt); escort stealth from the pen to the treeline; if the alarm is raised, a non-lethal brawl with Geir, then Sigtrygg at the treeline (`ch3_free_caught`); if Geir only grew suspicious, the bluff (`ch3_free_partial`); farewell and gift (`ch3_free_success`); `cs_ch03_release` | E 1, S 6, C 1, D 1, K 1 | 10 (clean run 9; caught 10.5) | 21–22.5 | −5% to +2% |
| **Buy** (~30%) | bargain with Sigtrygg (15 silver, the hammer, or a promise); go to the jetty: Folkmar has already paid earnest for the old ones and wants **his price**: collect Orm Ale-Belly's debt (search the brewhouse or face Orm) **or** win a wager (two falls of three against Folkmar's steersman on the jetty); Cenwulf's "Stories. Hm."; `cs_ch03_release` | debt: E 2, D 4, I 2, K 1; wager: E 2, D 4, C 2, K 1 | 9 (walk to the jetty E 1; Sigtrygg and Folkmar D 2; task 4 [debt: E 1, I 2, D 1; wager: E 1, C 2, D 1]; Cenwulf's oath D 1; cutscene K 1) | 21 | −5% |
| **Leave** (~15%) | tell no one; walk the riverbank beside Folkmar's ship as it pulls out (Cenwulf's last words across the water); `cs_ch03_frisian_ship`; then, on entering the spring hub, the **empty pen** scene with Wynstan (or Eydis if bond.eydis ≥ 3): find the mark Cenwulf scratched in the post, then read the **tally beside it** on the memory board (three scratched words: a name, a ship, a port; place them to get *Folkmar – Frisa-wic*, read later by SQ20) | D 1, E 2, K 1, D 2, I 2.5 | 8.5 | 20.5 | −7% |

The free route's mix (S 6, C 1) is the budget's row. The buy route replaces stealth with a
bargain and a task; the leave route replaces it with a walk, a parting and a hub reaction scene,
so no route is a short cut.

### 7.5 Encounters

**`ch3_free_cenwulf` (escort stealth, medium: 5 min first attempt x 1.2).**

| Item | Design |
|---|---|
| Watchers | Geir the Watchman (patrol: gate, byre-yard, yard, 90 s loop, lantern); 2 household men at the longhall door (static, drinking; look out every 20 s); the kennel dogs (bark at noise rings within 10 m: Suspicious); Thorvald at the god-post (sees you; never raises the alarm; one quiet line: "Two wolves, Ulfr. Feed the right one.") |
| Weather | spring rain: rain masks walking noise in wool; mail still clinks (noise ring 4 m at walk) |
| Cenwulf (escort) | follows your stance; walk 1.0 m/s, cannot sprint; coughs every 40–60 s (noise ring 6 m) unless he drinks from the water skin (2 uses); hold *Halt* to make him stop in cover |
| The key | on a hook in the watch hut (sneak in while Geir is on the far side of his loop) or on Geir's belt (pickpocket when he leans on the pen fence) |
| Takedowns | household men may only be choked (non-lethal); each costs Kin −2 (they wake sore; nobody names you, but Sigtrygg knows); drawing a blade on them is blocked by an Ulfr line ("Not my own house.") |
| States | Suspicious (Geir): the bluff choice (`ch3_bluffed_geir`): auto-succeeds at Kin Trusted or higher. Alert: Geir grapples you (non-lethal brawl, 0.8 min); then Sigtrygg arrives at the treeline (`ch3_free_caught`, `ch3_caught_by_sigtrygg`, Kin −10) |
| Scaling | Skald: Cenwulf never coughs, Geir's loop is 120 s; Berserker: a third man on the wall walk; Valhalla: no meter, dogs bark at 14 m |
| Choice effects | `ch3_mail_on`: noisier, but the brawl with Geir is easier; `ch3_mail_off`: quiet, the brawl hurts; `ch2_saved_old_man`: Cenwulf keeps up (+10% speed: "I owe you two now"); Kin Honoured: the household men at the door "don't see" you (they turn their backs) |

**Buy route tasks.**

| Task | Design | Time |
|---|---|---|
| Orm's debt | Orm Ale-Belly is drunk in the brewhouse and pleads poverty. Either search the brewhouse (3 hiding places: the malt bin, a loose hearth stone, a cask with a false bottom; one holds his purse) or press him (a dialogue check: succeeds at Kin Trusted or higher, otherwise he laughs and you must search) | E 1, I 2, D 1 = 4 |
| Folkmar's wager | glima wrestling on the jetty against Folkmar's steersman: best of three falls; grips (block), trips (kick), throws (heavy attack after a grip); falling in the river counts as a fall | E 1, C 2 (1.6 x 1.25), D 1 = 4 |

### 7.6 Choices

| Where | Options (flags) | Immediate effect | Long-term |
|---|---|---|---|
| Collar (thrall path) | collar Wynstan (`ch3_wynstan_collared`) or not (`ch3_wynstan_no_collar`) | trust.wynstan | Ch 4, hubs |
| The girl in the pen | give her bread (`ch3_fed_girl`) | Folk +1 | callback |
| Questions (4 of 6) | `ch3_asked_monastery`, `ch3_asked_leofrun` (sets `knows_leofrun_alive`), `ch3_asked_men` (Wulfgar, Ecca and Ebba, Beorhtel), `ch3_asked_search` (Osric wept, paid for a mass), `ch3_asked_postern` (barred from the inside; Wilfrith on the wall had his throat cut; tell him about the ring: `ch3_told_ring`), `ch3_asked_hwita` (needs `ch3_asked_search`) | memories | SQ19 (the men), Ch 4 |
| Memory board (new) | complete it (`ch3_memory_board_complete`, memories +1) | | Ch 4: the ring flash in the bathhouse plays 1 s sooner (more time to see) |
| Night talk | Wynstan: "three things: a document, a witness, a king" (`ch3_wynstan_three_things`; wooden cross if trust.wynstan ≥ 3; `ch3_told_wynstan`); or Eydis (`ch3_told_eydis`) | trust / bond | Ch 4 |
| **The decision (key)** | free (`cenwulf_freed`), buy (`cenwulf_bought`), leave (`cenwulf_sold`) | Oath-Token #1 on free or buy | Ch 4 (Cenwulf in Jorvik), Ch 9 witness, Ch 14 / Ch 15 |
| Free: armour | `ch3_mail_on` / `ch3_mail_off` | stealth noise | Ch 4 reads it (Sigtrygg notices) |
| Free: parting gift | seax (`ch3_gave_seax`), silver (`ch3_gave_silver`), cloak (`ch3_gave_cloak`) | item | Act II / IV callback |
| Buy: payment to Sigtrygg | 15 silver, the hammer (`ch3_hammer_traded`), a promise of your next share (`ch3_owes_sigtrygg`) | silver / item | Ch 5 hammer returned |
| Buy: Folkmar's price (new) | collect Orm's debt (`ch3_folkmar_debt`) or win the wager (`ch3_folkmar_wager`) | | SQ20 (Folkmar in Act IV) may read |
| Leave | watch the ship go (`ch3_left_cenwulf_watched`) | | spring hub empty-pen scene; SQ20 hook |

### 7.7 Cutscenes

| Id | Length | Type | Shot outline |
|---|---|---|---|
| `cs_ch03_homecoming` | 60 s | Timeline | 1. Wide: the ships come up the Ouse in rain; title "Chapter 3: The Old Man in Chains". 2. Women and children on the jetty. 3. Captives roped in a line; the grey lay-brother last, stumbling. 4. Sigtrygg on the jetty, counting heads. |
| `cs_ch03_recognition` | 60 s | Timeline into dialogue camera | 1. Lantern light through the pen bars. 2. Ulfr passes bread; the old man's hand closes on his wrist, turns the palm up. 3. Close on the scar. 4. The old man's eyes. Key line: "The sharp end belongs to the other fellow." 5. Ulfr pulls back. "Aldric. Christ have mercy." |
| `cs_ch03_flash` | 60 s | Timeline (memory style: desaturated, edges burned) | The hearth at Haldwick; Cenwulf young; the stick-sword; the slip; Father laughing from the high table; Leofrun's voice; cut back to rain on the pen roof. |
| `cs_ch03_release` | 60 s (variants) | Timeline | Free, success: the treeline; Cenwulf grips Ulfr's arm: "When you come home, Aldric... we'll be waiting." Free, caught: Sigtrygg steps out of the trees: "Go, old man. Before I remember who I am." / "Some debts you pay when you can." Buy: Cenwulf walks south on the Roman road with a staff. All variants end on the rise: Sigtrygg watching (ported from ch3_end): "Let the wolves have him." |
| `cs_ch03_frisian_ship` | 60 s | Timeline (leave route) | The Frisian ship pulls into the current; Cenwulf at the rail; the ship grows small; Ulfr alone on the bank; Sigtrygg on the rise. |

### 7.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Source |
|---|---|---|---|---|
| `dlg_ch3_homecoming` | Wynstan, Sigtrygg, Ulfr | 8 | 1 | ports from prototype:ch3_homecoming |
| `dlg_ch3_evening` | Thorvald, Ulfr | 5 | 0 | ports from prototype:ch3_evening |
| `dlg_ch3_pen` | Cenwulf, the miller's daughter, Ulfr | 12 | 1 | ports from prototype:ch3_pen; scripts:the Old Man |
| `dlg_ch3_questions` | Cenwulf, Ulfr | 6 per question (4 asked; 2 optional) | 6 | ports from prototype:ch3_cenwulf_talk |
| `dlg_ch3_board` | Ulfr (2 voiced thoughts), Cenwulf (1 line) | 3 | 0 | **new** |
| `dlg_ch3_pen_leave` | Geir, Ulfr | 3 | 0 | ports from prototype:ch3_pen_leave |
| `dlg_ch3_reckoning` | Ulfr (inner voice) | 2 voiced, rest to the Journal | 0 | ports from prototype:ch3_reckoning |
| `dlg_ch3_wynstan` / `dlg_ch3_eydis` | Wynstan or Eydis, Ulfr | 10 / 7 | 1–2 | ports from prototype:ch3_wynstan_talk, ch3_eydis_talk |
| `dlg_ch3_decide` | Ulfr | 1 | 1 key | ports from prototype:ch3_decide |
| `bark_ch3_free` | Geir, household men, Thorvald, Cenwulf | 12 barks | 1 (bluff) | ports from prototype:ch3_free_prep, ch3_free_partial |
| `dlg_ch3_free_end` | Cenwulf, Sigtrygg, Ulfr | 8 | 1 (gift) | ports from prototype:ch3_free_success, ch3_free_caught |
| `dlg_ch3_buy` | Sigtrygg, Ulfr | 8 | 1 | ports from prototype:ch3_buy |
| `dlg_ch3_folkmar` | Folkmar, Orm or the steersman, Cenwulf, Ulfr | 12 | 1 | **new** (lines below) |
| `dlg_ch3_leave` | Cenwulf (across the water), Ulfr | 5 | 0 | ports from prototype:ch3_leave |
| `dlg_hub_s_empty_pen` | Wynstan (or Eydis), Ulfr | 8 | 0 | **new** (lines below) |

**New key scene, `dlg_ch3_folkmar` (buy route).** Folkmar the Frisian is loading his ship at the
jetty. Sigtrygg has already taken his earnest for the old captives.

> **FOLKMAR (N):** The old one? Sold. I gave your father earnest for him and the other grey-beards.
> Honest Frisian silver, honest weight. A thing sold is sold, my friend.
> **ULFR (N):** Then unsell it.
> **FOLKMAR (N):** Ha! Everything can be unsold. For a price. Your Orm Ale-Belly owes me two marks
> since the Jorvik fair, and every time I ask, he is too drunk to remember my face. Bring me Orm's
> silver and the old man is yours.
> **FOLKMAR (N):** Or. *(He nods at his steersman, who is as wide as a door.)* My steersman has
> thrown every Dane between Dorestad and Dublin. Throw him twice before he throws you twice, and
> I will call the debt a gift. I like a gift. It makes a good story at home.
> **CHOICE (key, 30 s):** "I'll get Orm's silver." (`ch3_folkmar_debt`) / "Fetch your steersman."
> (`ch3_folkmar_wager`)
>
> *After the task, at the jetty:*
>
> **FOLKMAR (N):** A man who pays another man's debts for an old slave with no teeth. In Frisia
> we would call that a bad merchant. Take him.
> **CENWULF (E):** You bought me. Like a sack of meal.
> **ULFR (E):** Would you rather go to Dublin?
> **CENWULF (E):** ...No, lad. No. *(He gets down, slowly, on one knee in the mud of the jetty.)*
> I was your father's man. I swore it to him in his hall when I was younger than you are. I'll
> swear it again now, to his son, and the Frisian can watch. *(Oath-Token #1.)*
> **ULFR (E):** Get up. People are looking.
> **CENWULF (E):** Let them look. Stories, Aldric. Hm. Everybody needs one.

**New key scene, `dlg_hub_s_empty_pen` (leave route; plays the first time the player enters the
spring hub).** The pen is empty. On the corner post, scratched with a collar-pin, is a small boar
standing on a ship (`hub_s_pen_mark`).

> **WYNSTAN (E):** He scratched it with the pin of his collar, I think. It must have taken him all
> night.
> **ULFR (E):** My father's seal.
> **WYNSTAN (E):** He wanted somebody to know he'd been here. That's what men want at the end.
> Not to be saved, even. To be known.
> **ULFR (E):** I knew. I stood on the bank and watched the ship go.
> **WYNSTAN (E):** Then you'll carry it. That's the trouble with marks. Once you've seen one, you
> carry it about with you. *(He touches the post.)* I'll pray for him. You don't have to.
> **ULFR (E):** ...Pray for him.

(Eydis's version, if bond.eydis ≥ 3: "You let the Frisian have him. I'm not saying you were wrong.
I'm saying you've looked at this post every morning for a week.")

### 7.9 Side content and companion moments

- After Ch 3 the **spring hub** opens (section 10): SQ1 (if not done), SQ3 (if `bjarki_dead`),
  SQ4, SQ5 `sq_cliffs` (needs `met_cenwulf`), SQ6 `sq_hoard`, A1 `hub_s_*` talks
  (`hub_s_cenwulf` if he is still nearby on the buy route's first morning; `hub_s_pen` on every
  route), A3, A4.
- **Companion moments:** Wynstan at the tally stick and the night talk ("a document, a witness, a
  king"); Eydis at the smithy (silence or a question); Thorvald's "two wolves"; Sigtrygg on the
  rise.

### 7.10 Failure states, retries and accessibility

| Beat | Can fail? | What happens |
|---|---|---|
| Free route stealth | soft | Alert leads to the caught branch (a story outcome). The game offers **Accept** or **Retry from checkpoint** (C1–C3), so a player who wanted a clean rescue is not forced into the caught branch |
| Brawl with Geir | no | non-lethal; whatever happens, Sigtrygg arrives |
| Wager | no | a lost bout can be retried at once ("Again? The price is the same."); after 3 losses Folkmar offers the debt instead |
| Debt search | no | after 90 s Orm's eyes flick to the right hiding place (a silent hint) |

**Accessibility:** Cenwulf's cough has a visual cue (breath puff and an icon) and can be turned
off in stealth assist; the memory board has a list mode; the wrestling bout accepts holds instead
of timing.

### 7.11 Reactivity

1. `ch2_saved_old_man`: Cenwulf says "You stopped the old Dane's axe at the gate. I wondered why
   a Dane would." and keeps up better in the escort (prototype read + new effect).
2. `pro_postern_hwita` and `pro_promised_leofrun` colour the Hwita and Leofrun answers
   (prototype).
3. `ch2_child_taken` puts the miller's daughter in the pen (and the bread choice).
4. `pro_osric_saw_you` (new read): the quarrel card on the memory board shows Osric looking at
   the tapestry; Ulfr's thought: "He saw me. He knew I'd heard."
5. `searched_archive` / item `charter`: the memory board gets a seventh card (the charter's date),
   and Wynstan's "a document" line points at it.
6. `thor_hammer_given` and the item `thor_hammer`: the hammer is a payment option on the buy route.
7. Kin tier: the bluff auto-succeeds at Trusted; at Honoured the door guards turn their backs.

### 7.12 3D gameplay added

| Added | Minutes | Replaces in the prototype |
|---|---|---|
| Tally-stick count and the walk home | 1 E | narration |
| Memory board | 1 I | (new) |
| Escort stealth across the steading in rain, with three routes | 6 S | a stealth mini-game screen |
| Brawl with Geir (caught branch) | 1 C | narration |
| Folkmar's price: Orm's debt or the wrestling wager (buy route) | 4 | a dialogue-only bargain |
| The riverbank walk and the empty-pen scene (leave route) | 4 | one narration paragraph |

---
## 8. Chapter 4: The Spear-Thing

### 8.1 Header

| Item | Value |
|---|---|
| Chapter | 4: **The Spear-Thing** |
| Year and season | Midsummer 883 (late June; short nights, the light never quite goes) |
| Location ids | `jorvik` (the Great Army camp on the Ouse, the river-market strand, the Thing field, the night ruins and the Roman bathhouse, the water-gate) |
| Unity scenes | `L_jorvik` (camp hub by day; ruins by night as a streamed sub-scene) |
| Critical-path target | **28 min** (E 6, C 1, S 7, D 8, K 4, I 2) |
| Optional target | the 4th camp visit (+3 min) and further "tell" scenes at dawn (+1 min each), optional; SQ1's Jorvik step if SQ1 is active (its minutes belong to SQ1) |
| Intensity | 3 (talk, politics, then a long held breath in the ruins) |
| Playable character | `ulfr`; Eydis can come to the ruins (`ch4_eydis_came`) |

### 8.2 Goals

| | |
|---|---|
| **Player goals** | Walk the camp before the Thing and learn what the jarls care about; speak at the Spear-Thing for war, against it, or not at all; follow Hrolf into the ruins at night; hear and see who he meets; choose whom to tell. |
| **Story purpose** | The Great Army votes for war on Wessex. **Twist 1**: the hooded man is Osric, Aldric's uncle, paying Hrolf "to finish what we began" (`knows_osric_traitor`, `heard_finish_it`). Sigtrygg votes for war after Hrolf looks at him (deniable hint). Hrolf places the pieces for Ashby. |
| **What the player learns** | Gathering arguments that change a debate; the four-round debate; **tailing**; a moving listen zone; that the game's biggest secrets are learned by playing, not told. |

### 8.3 Level layout

**L_jorvik.** The camp lies south of the old Roman walls on the Ouse; the ruins are inside them.

| # | Area | Size | Landmarks | Use |
|---|---|---|---|---|
| 1 | The camp | 200 x 150 m | tents grouped by jarl under banners: Sigtrygg's grey wolf, Arnbjorn's white horse, Hrolf's ravens by the strand; the war-arrow post at the crossroads (L1) | arrival, visits |
| 2 | The river-market strand | 120 x 30 m along the Ouse | booths: Wigbert's books, a grain-seller, a slave pen under an awning | the market visit |
| 3 | Hrolf's ships | 4 ships at the strand's end, 60 m of jetty | the Corpse-Gull; a baker's boy with a basket | the ships visit |
| 4 | Eydis's willows | 30 x 20 m on the riverbank | an upturned boat; her shield drying on a rack | the river visit |
| 5 | The Thing field | 80 x 60 m | the law-stone (L2); a ring of standing men; Ottar's speaking place | the Thing |
| 6 | The water-gate and the tannery | 40 x 30 m | drinkers at a tavern-hut; Orm's shed (SQ1) | the tail (crowd blend) |
| 7 | The ruins | 150 x 100 m of broken Roman streets | colonnade stumps; a collapsed basilica; a fallen statue's head (L3) | the tail |
| 8 | The bathhouse | 30 x 20 m | caldarium on hypocaust pillars (crawlspace under the floor); the cold plunge pool; a broken gallery above; moonlight through a hole in the vault (L4) | the listen zone, the reveal |

```
   ROMAN WALL ##########################################################
   #  RUINS 150x100   colonnade o o o o o   basilica (fallen)   L3 head #
   #     A: gallery route ^        ====tail route====                  #
   #   BATHHOUSE 30x20  L4 X   caldarium [hypocaust crawl S]   C2       #
   #   [plunge pool]  ravens+door                                       #
   ################+ WATER-GATE (drinkers, tannery, ?SQ1 Orm's shed) C1 ##
                   =
   ~~~~~~~ Ouse ~~~~~~ strand: books | grain | slave pen ~~~ Hrolf's ships (Corpse-Gull) ~~
        Eydis's willows ?              CAMP 200x150                Thing field 80x60
                                 Sigtrygg's tent  L1 war-arrow     L2 law-stone
                                 Arnbjorn's tent     Hrolf's tents (ravens)   P (arrival)
```

**Routes.** By day the camp is a small hub: every visit is within 80 s at a walk from the
war-arrow post. At night, main route: Hrolf's tent, the strand, the water-gate crowd, the
colonnade street, the bathhouse door. Alternate: along the top of the broken wall (A), which
reaches the bathhouse gallery (better view, worse hearing). Secret: the hypocaust crawlspace (S)
under the caldarium floor, entered from a collapsed furnace mouth behind the basilica (closest
listening position; only reachable in wool, since mail scrapes). Checkpoints: C1 the water-gate,
C2 the bathhouse wall, C3 dawn at the camp.

### 8.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions | Source |
|---|---|---|---|---|---|---|---|
| 1 | Arrival | K 1, E 1, D 1 | 3 | `cs_ch04_open`; walk from the ships into the camp with Eydis and Wynstan; the war-arrow passes; if Cenwulf was freed or bought, a pilgrim beggar at the bridge is Cenwulf: Hrolf walked into the city alone, without his bearskin | Timeline, Traversal, DialogueRunner | 60 s; 90 m walk; ~128 words | ports from prototype:ch4_start, ch4_arrival, ch4_cenwulf_jorvik |
| 2 | Camp visits (3 of 4) | E 4, D 3, I 2 | 9 | Market (the psalter; the grain prices; the slave pen), Sigtrygg's tent ("Learning to count"; his household tally), Eydis by the river (painting her shield; who in the Thing is wavering), Hrolf's ships (the baker's boy messenger; the loading). Each visit gives one **argument** | Traversal, DialogueRunner, InvestigationSystem (observe / overhear / compare) | 3 visits x (80 s walk + ~128 words + 40 s of observing) | ports from prototype:ch4_camp_menu, ch4_market, ch4_sigtrygg_tent, ch4_eydis_river, ch4_hrolf_ships; the arguments are **new** |
| 3 | The Spear-Thing | K 1, D 3 | 4 | `cs_ch04_thing` (Ottar hallows the Thing; Arnbjorn; Hrolf: "Wessex is fat and its king is a priest"; Hauk; Sigtrygg); debate in 4 rounds; the vote; Arnbjorn's notice | Timeline, DialogueRunner (debate mode) | 60 s; 4 rounds x 40 s choice + ~200 words | ports from prototype:ch4_thing, ch4_debate, ch4_silent, ch4_vote, ch4_after_thing |
| 4 | Night: the tail and the bathhouse | S 7, C 1 | 8 | Hrolf leaves camp in a brown cloak; take Eydis or not; wool or mail; tail him through the strand, the water-gate crowd and the ruins; then the moving listen zone around the plunge pool (7 lines); caught branch: Grim (Eydis's distraction, or a duel) | StealthDirector (tail, listen zone), CombatDirector (duel) | tail 2.5 + listen 3.3 = 5.8 x 1.2 = 7; Grim duel 1.2 x 1.4 = 1.7, weighted for the ~50% who are caught or choose to fight = ~1 | ports from prototype:ch4_night, ch4_follow, ch4_partial, ch4_caught (stealth `ch4_bathhouse`) |
| 5 | Osric's face; dawn; who do you tell? | K 2, D 1, E 1 | 4 | `cs_ch04_reveal` (or the partial / ring-only variant); walk back to camp in the grey dawn; Hrolf at Sigtrygg's tent: "Children dream, Sigtrygg"; Sigtrygg lies for you; tell one person (more are optional); `cs_ch04_end`: the march south | Timeline, Traversal, DialogueRunner | reveal 90 s + end 30 s; walk 60 s; ~128 words + 1 choice | ports from prototype:ch4_reveal, ch4_dawn, ch4_tell, ch4_tell_eydis, ch4_tell_wynstan, ch4_tell_cenwulf, ch4_tell_sigtrygg, ch4_end |
| | **Total** | E 6, C 1, S 7, D 8, K 4, I 2 | **28** | | | | |

**Branch check.** Clean tail and listen: ~27 min. Partial (the hood catches; you hear part):
~27 min. Caught with Grim's duel: ~29.5 min. Caught with Eydis's distraction: ~28 min. All
within ±15%.

### 8.5 Encounters

**The arguments (beat 2, I).** Each visit ends with one thing the player can notice. Each
argument adds a debate option that can be used **for or against** war.

| Visit | How it is found (40 s) | Argument (flag) | Used in the debate |
|---|---|---|---|
| Market | compare the bread price at three booths and ask the grain-seller | Mercia's harvest failed; bread is twice last year's price (`ch4_arg_harvest`) | against war: "We'll be eating our horses by Michaelmas"; for war: "Wessex barns are full" |
| Sigtrygg's tent | read his household tally with him (men, horses, silver) | a winter campaign would empty the steading (`ch4_arg_tally`) | against: "Ask any jarl to show his tally"; for: "Then we must win before winter" |
| Eydis's willows | she names who is wavering (Hauk Barley-Beard, the Humber jarls) | who can be moved (`ch4_arg_jarls`) | unlocks speaking to Hauk directly in round 3 |
| Hrolf's ships | count oars and barrels; watch the baker's boy hand a token to Grim | Hrolf is provisioned for a long war (`ch4_arg_ships`); `ch4_saw_messenger` | against: "Hrolf has already decided; ask him why"; for: "Hrolf is ready; are you?" |

**The debate (beat 3).** Round 1 opening (war / peace / facts / silent). Round 2 one argument
(only the ones found; if none, a weaker generic option). Round 3 Hrolf's challenge ("Which side
of the shields will he be standing on?") with the Bjarki variants; or Hauk, if `ch4_arg_jarls`.
Round 4 the final stand (`argued_for_war` / `argued_against_war` / `ch4_thing_silent`). The vote
always goes to war (canon); the arguments change how the Army and the Kin see you (+2 to the
faction that matches each argument used) and Arnbjorn's notice.

**The tail (S, 2.5 min x 1.2).**

| Item | Design |
|---|---|
| Target | Hrolf, in a brown cloak, walking 1.4 m/s; he checks behind at 4 fixed corners and 1 random place; +1 check if `ch4_hrolf_suspects` |
| Rules | keep him within 8–25 m and out of his sight cone; lost for 10 s beyond 40 m = restart from the last tail point; seen within 15 m = Suspicious (he doubles back once) |
| Cover | the water-gate drinkers (blend by standing among them), colonnade stumps, carts |
| Watchers | Grim follows 30 m behind Hrolf as a rear-guard (a moving watcher); 2 ravens at the bathhouse door |
| Faction effects | Army Trusted or higher: camp sentries ignore you at the camp edge; Army Distrusted or lower: 2 extra ravens on the strand |

**The bathhouse listen zone (S, 3.3 min x 1.2).** Osric and Hrolf walk slowly round the cold
plunge pool, so the zone moves. Hearing a line needs you inside the zone and hidden for its full
length; leaving pauses the scene. The 7 lines are ported from prototype:ch4_follow / ch4_reveal
(including "I weep beautifully... the girl lights it every year" and "Battles are so
convenient"). Best spot: the hypocaust crawl (wool only). The gallery hears 5 of 7. Hearing all 7
sets `heard_finish_it`. Fewer leads to the partial branch (`ch4_heard_about_boy` /
`ch4_heard_wessex`).

**Grim (caught branch, duel 1.2 min x 1.4).** `grim`: bearded axe and shield; hooks your shield
down, then kicks. Ulfr fights with what he carried into the ruins: in wool, a seax and no shield (harder); in mail, sword and shield (easier, but mail is what made the noise).
Choice: if `ch4_eydis_came`, Eydis can start a drunken brawl at the water-gate to draw Grim off
(`ch4_eydis_distraction`), or you fight (`ch4_fought_grim`: a headbutt finisher that breaks his
nose, read in Ch 5). Either way you see only the ring (`ch4_saw_ring_only`).

### 8.6 Choices

| Where | Options (flags) | Immediate effect | Long-term |
|---|---|---|---|
| Market | buy the psalter for 12 (`ch4_psalter_bought`), trick Wigbert down to 3 (`ch4_psalter_tricked`), leave it | silver; trust.wynstan | Ch 5 Wynstan's camp scene |
| Eydis at the river | tell her about Leofrun (`ch4_eydis_told_leofrun`); a kiss if `eydis_romance` (`ch4_eydis_kissed`) | bond | Ch 5 |
| Hrolf's ships | greet him (`ch4_hrolf_greeted`) or be cold (`ch4_hrolf_cold`); see the messenger (`ch4_saw_messenger`) | | |
| Visits done | `ch4_did_market`, `ch4_did_sigtrygg`, `ch4_did_eydis`, `ch4_did_hrolf` | | |
| Arguments (new) | `ch4_arg_harvest`, `ch4_arg_tally`, `ch4_arg_jarls`, `ch4_arg_ships` | debate options | Act II: the king's council may ask what the Army lacks |
| Debate | hint at traitors among the Saxon lords (`ch4_hinted_traitors`); Hrolf's challenge: Sigtrygg's side (`ch4_stood_with_sigtrygg`), the Army's (`ch4_stood_with_army`), turn on Hrolf (`ch4_turned_on_hrolf`) | Army / Kin | Ch 5 Hrolf's camp lines |
| **Final stand (key)** | for war (`argued_for_war`, Army +10), against (`argued_against_war`, Army −10, Kin +5), silent (`ch4_thing_silent`) | | Act I summary; Act II |
| Arnbjorn | take his ring (`ch4_arnbjorn_ring`) or earn his respect (`ch4_arnbjorn_respect`) | | Ch 5: "If the right of the line looks wrong tomorrow, shout." |
| Night | take Eydis (`ch4_eydis_came`); wool or mail | | the caught branch |
| The reveal | reach for the seax (`ch4_reached_for_seax`) or stay still (`ch4_stayed_still`) | `knows_osric_traitor`; `heard_finish_it` if all 7 lines | Act II |
| **Who do you tell (key)** | Eydis (`ch4_told_eydis`), Wynstan (`ch4_told_wynstan`), Cenwulf (`ch4_told_cenwulf`; then "Tell them Aldric of Haldwick is alive. And that he knows." `ch4_cenwulf_tells_wessex`, Name +2), Sigtrygg (`ch4_told_sigtrygg`, `ch4_sigtrygg_pressed`), no one (`ch4_kept_secret`) | | Ch 5 Eydis and Sigtrygg lines; Ch 5 Beornoth ("an old Northumbrian lunatic"); Act II |

### 8.7 Cutscenes

| Id | Length | Type | Shot outline |
|---|---|---|---|
| `cs_ch04_open` | 60 s | Timeline | 1. Midsummer evening light on the Roman walls of Jorvik; title "Chapter 4: The Spear-Thing". 2. The camp: smoke, horses, banners. 3. A war-arrow, split and painted red, carried from tent to tent. 4. The Sea-Wolf ties up at the strand; Ulfr steps onto the planks. |
| `cs_ch04_thing` | 60 s | Timeline into debate mode | 1. Wide: the Thing field, a thousand men standing. 2. Ottar the Law-Speaker on the stone hallows the Thing. 3. Arnbjorn, old, on a stool. 4. Hrolf steps up: "Wessex is fat and its king is a priest." 5. Hauk Barley-Beard scratching his beard. 6. Sigtrygg, arms folded, not looking at Hrolf. |
| `cs_ch04_reveal` | 90 s | Timeline | 1. From Ulfr's hiding place: moonlight through the vault hole on the plunge pool. 2. A purse changes hands. 3. The hooded man lowers his hood (**Osric's face, the first time it is ever shown**). 4. Close: the boar's-head ring. 5. Memory flash (2 s): the ring on the postern bar, 867. 6. Hrolf: "'Finish it.' As if I hadn't meant to fifteen years ago." 7. Back on Ulfr's face: the seax choice (dialogue camera). |
| `cs_ch04_partial` | 90 s | Timeline (partial branch) | as above, but the hood only slips for a heartbeat as Osric turns; the face is half-seen, then gone; the ring is clear |
| `cs_ch04_ring_only` | 60 s | Timeline (caught branch, after the fight or the distraction) | from the street: a hooded man leaves by the water-gate; his hand on the gate-post; the ring |
| `cs_ch04_end` | 30 s | Timeline | Dawn; the Army breaks camp; a column of eight thousand starts south; Ulfr shoulders his shield. |

### 8.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Source |
|---|---|---|---|---|
| `dlg_ch4_arrival` | Eydis, Wynstan, Ulfr | 6 | 0 | ports from prototype:ch4_arrival |
| `dlg_ch4_cenwulf_jorvik` | Cenwulf (as a pilgrim), Ulfr | 8 | 1 | ports from prototype:ch4_cenwulf_jorvik |
| `dlg_ch4_market` | Wigbert, the grain-seller, Wynstan, Ulfr | 9 | 2 | ports from prototype:ch4_market (+ 2 new grain-seller lines) |
| `dlg_ch4_sigtrygg_tent` | Sigtrygg, Ulfr | 8 | 1 | ports from prototype:ch4_sigtrygg_tent |
| `dlg_ch4_eydis_river` | Eydis, Ulfr | 9 | 2 | ports from prototype:ch4_eydis_river |
| `dlg_ch4_hrolf_ships` | Hrolf, Grim, the baker's boy, Ulfr | 8 | 1 | ports from prototype:ch4_hrolf_ships |
| `dlg_ch4_debate` | Ottar, Arnbjorn, Hrolf, Hauk, Sigtrygg, Bjarki (if alive), Ulfr | 18 (heavily trimmed: the prototype's debate is its longest scene) | 4 rounds | ports from prototype:ch4_thing, ch4_debate, ch4_silent, ch4_vote; **new** argument lines (below) |
| `dlg_ch4_after_thing` | Arnbjorn, Ulfr | 6 | 1 | ports from prototype:ch4_after_thing |
| `dlg_ch4_night` | Eydis, Ulfr | 5 | 2 | ports from prototype:ch4_night |
| `bark_ch4_bathhouse` | Osric, Hrolf (7 overheard lines), Grim, ravens | 7 + 6 barks | 0 | ports from prototype:ch4_follow, ch4_reveal, ch4_partial |
| `dlg_ch4_caught` | Grim, Eydis, Ulfr | 6 | 1 | ports from prototype:ch4_caught |
| `dlg_ch4_dawn` | Hrolf, Sigtrygg, Ulfr | 8 | 0 | ports from prototype:ch4_dawn |
| `dlg_ch4_tell_*` | Eydis / Wynstan / Cenwulf / Sigtrygg, Ulfr | 8 each (1 on the critical path) | 1 | ports from prototype:ch4_tell_eydis, ch4_tell_wynstan, ch4_tell_cenwulf, ch4_tell_sigtrygg |

**New lines (`dlg_ch4_debate`, round 3, only with `ch4_arg_jarls` and `ch4_arg_harvest`).** Ulfr
turns from Hrolf to Hauk Barley-Beard.

> **ULFR (N):** Hauk Barley-Beard. What did your barley fetch at the Jorvik strand this spring?
> **HAUK (N):** ...Twice last year's. What's that to you?
> **ULFR (N) (against war):** Mercia's fields are bare, and Wessex knows it. They'll burn their own
> barns before we reach them, and you'll be eating your horses by Michaelmas.
> **ULFR (N) (for war):** Twice last year's, because Mercia starved. Wessex didn't. Their barns are
> full, and they're a month's march away.
> **HAUK (N):** *(to the Thing)* The boy can count. That's more than I can say for some jarls.
> *(Laughter. Hrolf does not laugh.)*

### 8.9 Side content and companion moments

- No hub follows Ch 4; Ch 5 begins with the march. The **4th camp visit** stays open as optional
  content until the Thing starts (+3 min, optional), and further "tell" scenes stay open at dawn
  until the player walks to the camp gate (+1 min each, optional).
- **SQ1**: if `sq_thrall` is active, its Jorvik step (Orm's shed by the water-gate) is reachable
  in the day camp; the night tail passes the shed (a nod, no interaction).
- **Companion moments:** Eydis painting her shield; Eydis at the ruins (lookout or distraction);
  Wynstan at the book booth; Cenwulf as a pilgrim (if freed or bought); Sigtrygg's lie at dawn.

### 8.10 Failure states, retries and accessibility

| Beat | Can fail? | What happens |
|---|---|---|
| Tail | yes (soft) | losing Hrolf restarts from the last tail point (4 per route); Alert leads to the caught branch (Accept or Retry) |
| Listen zone | no | leaving the zone pauses the scene; noise draws Grim, which can lead to the caught branch |
| Grim duel | yes | at 0 health Grim drags you out of the ruins and throws you in the river: the caught outcome still applies (ring only); or Retry |

**Accessibility:** the tail distance shows as a ring around Hrolf (green / amber / red plus a
pattern); the listen zone has an edge glow and a "line progress" bar; debate choices have no
timer; the overheard lines are subtitled with the speaker's name even when the speaker is
off-screen.

### 8.11 Reactivity

1. `cenwulf_freed` / `cenwulf_bought`: Cenwulf appears as the pilgrim at the bridge and can be
   told; `cenwulf_sold`: Wynstan comes back from the minster alone and says he lit a candle "for
   an old man on a Frisian ship" (new read of `cenwulf_sold`; one line).
2. `ch3_wynstan_collared`: Wynstan wears the collar in the market; the slave pen scene plays its
   harder variant (prototype).
3. `bjarki_dead` / `bjarki_spared` / ransom: Hrolf's and Bjarki's lines in round 3 (prototype).
4. `ch3_hammer_traded`: Sigtrygg wears the hammer again in his tent (prototype).
5. `ch2_told_grim_plate` (new): Grim, catching you: "A nose for silver, and now a nose for
   secrets."
6. `ch4_hrolf_suspects` (from Ch 2's camp): one more check-behind on the tail.
7. `ch3_memory_board_complete` (new): the ring flash in the reveal is held 1 s longer.
8. `ch3_mail_on` / `ch3_mail_off`: Sigtrygg at dawn notices how you are dressed (prototype).

### 8.12 3D gameplay added

| Added | Minutes | Replaces in the prototype |
|---|---|---|
| The camp as a walkable small hub | 4 E | a visit menu |
| Arguments found by observing | 2 I | (new) |
| Tailing Hrolf through the strand, the water-gate crowd and the ruins | 3 S | narration |
| The moving listen zone with three listening positions | 4 S | a stealth mini-game screen |
| Grim duel in the ruins | 1 C | a combat screen |
| The dawn walk back | 1 E | a scene change |

---
## 9. Chapter 5: The Ford at Ashby Ridge

### 9.1 Header

| Item | Value |
|---|---|
| Chapter | 5: **The Ford at Ashby Ridge** |
| Year and season | mid-August 883 (canon change C13: Ashby is in August); the ninth to the eleventh day of the march |
| Location ids | `ashby_road`, the burned village (part of `ashby_ford`), `ashby_ford` (the camp slope, the ford, the ridge) |
| Unity scenes | `L_ashby_road` (the march road, the burned village, the hazel wood, the camp slope), `L_ashby_ford` (the battle; the aftermath at evening) |
| Critical-path target | **26 min** (E 4, C 3, W 8, D 6, K 5) |
| Optional target | camp talks 3 and 4 (+1 min each, optional) |
| Intensity | 5 (the act's climax) |
| Playable character | `ulfr`; Eydis fights two shields down on his left |

### 9.2 Goals

| | |
|---|---|
| **Player goals** | March south with Eydis and Wynstan; deal with the burned village and the captured scout; spend the last night with the people you love; hold the wall at Ashby; survive. |
| **Story purpose** | Ulfr stands between two peoples who both claim him. Hrolf places him at the end of his own line and, at the height of the battle, his ravens step back without an order. Ulfr holds the gap alone, falls in the river, and wakes a prisoner of Beornoth of Wessex because he swore in English. Sigtrygg almost confesses. Eydis may see the betrayal (`eydis_saw_betrayal`). |
| **What the player learns** | The large shield-wall with real stakes; that a fight can be "lost" by design and still be won in the way that matters (how long you held changes Act II); that small mercies come back (Cuthwine, the river sentry). |

### 9.3 Level layout

**L_ashby_road.**

| # | Area | Size | Landmarks | Use |
|---|---|---|---|---|
| 1 | The march road | 400 m of old Roman road, 12 m wide with the column on it | carts, horses, the baggage tail; burning farms on the skyline; the ravens over the column | the march (walk-and-talk) |
| 2 | The burned village | 90 x 80 m | eleven burned houses round a green; the well (L1); a child's wooden horse on its back in the middle of the green; the wooden church with its roof fallen in (L2) | the looters; the old woman and the girl |
| 3 | The hazel wood | 120 x 80 m | a beck, a fallen oak, a sheep-fold | the scout chase |
| 4 | The camp slope (eve of battle) | 150 x 100 m of wooded slope above the ford | Hrolf's fire (largest; L3), Sigtrygg's fire, Eydis at the edge of the light, Wynstan behind the baggage carts, the path down to the river | the camp night |

```
   L_ashby_road (not to scale; the road bends twice)

   P ===== the column (walk-and-talk) ===== bend ===== bridge of boats (vista only) =====
                                              |
                     BURNED VILLAGE 90x80     |
              . . houses . . . . . . . . .    |
              .   L1 well     toy horse   .   |
              .  E looters (4)  -> L2 CHURCH ! (old woman, girl)  C1
              . . . . . . . . . . . . . . .   |
                                              |
            HAZEL WOOD 120x80  (chase spline: 3 branch points) beck ~ fallen oak X
                                              |
            CAMP SLOPE 150x100   L3 Hrolf's fire !   Sigtrygg's fire ?   Eydis ?  C2
                                 Wynstan (carts) ?     path down to the river ? (sentry)
```

**L_ashby_ford.** The ford is a gravel bar about 150 m long and 40 m wide, knee-deep, crossing
the Ashby on a slant. The ridge on the far side rises 60 m. The Danish near bank is wooded.

| Element | Placement |
|---|---|
| Danish line (near bank) | Sigtrygg's household on the **left** by the willows; Arnbjorn's centre (white horse); Hrolf's ravens on the **right**, and Ulfr at the hinge between Hrolf's men and the rest of the line, with Eydis two shields down on his left and Grim on his right |
| Saxon line (ridge, then the water's edge) | five deep, half a mile of shields; the golden dragon of Wessex in the centre; Beornoth's red bull banner on their left (facing Ulfr) |
| Hazards | arrows from the ridge during the crossing; sliding gravel (stamina drain when you Heave on loose ground); deep channel on the right edge (falling in = a wound) |

```
                         RIDGE (60 m)   priests, the Saxon wall five deep
          golden dragon (centre)                   red bull (Beornoth)  L4
   ============ Saxon shields come down to meet the Danes at the water's edge ============
   ~~~~~~~~~~~~~~~~~~~~~~ gravel bar 150 x 40 (knee-deep) ~~~~~~~~~~~~~~~~~~~~~~~~~~~~
   ~~ willows    Sigtrygg (L)     Arnbjorn (C, white horse)     Eydis . U  Grim ravens (R) ~~
   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~ deep channel ~~~~~~~~~~~~~~~~~~~~~~~~~~ X (last stand) ~~
                     near bank (wooded slope; the Danish fires)        C3 C4
   U = Ulfr's slot. X = where the line opens. L4 = Beornoth's banner.
```

**Routes.** The road is linear by design (the column). The village has a main approach across the
green and an alternate behind the houses (flank the looters). The chase has three branch points
(over the beck, round the fold, under the oak) where the player can cut a corner. The battle is a
locked slot. Checkpoints: C1 the village green, C2 the camp at night, C3 the start of the wall,
C4 the moment the walls meet (after the crossing).

### 9.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions | Source |
|---|---|---|---|---|---|---|---|
| 1 | The march south | E 2, D 1 | 3 | Title card; the opening shots become a **playable** march: the camera pulls out over the column while Ulfr walks; Eydis and Wynstan walk-and-talk; the translate choice (true / kind / wicked) | Traversal, DialogueRunner (walk-and-talk), camera rails | ~200 m at 1.5 m/s with three set-piece views = 2 min; ~128 words + 1 choice | ports from prototype:ch5_start (9 shots staged as a playable march), ch5_road |
| 2 | The burned village | E 1, C 2, D 1 | 4 | Water the horses at the well; a child crying in the church; 4 looters from the baggage tail (camp-followers, no jarl) are prying at the church door and turn on Ulfr; then Grim and two of Hrolf's outriders arrive for the old woman and the girl: save, claim or leave | Traversal, CombatDirector, DialogueRunner | explore the green 60 s; skirmish 1.6 x 1.25 = 2; ~128 words + key choice | ports from prototype:ch5_village; the looters are **new** |
| 3 | The scout | D 1, C 1 | 2 | Hrolf's outriders bring in Cuthwine at dusk; he grabs a knife and bolts into the hazel wood: chase and tackle; then Hrolf: "You're our tongue in Wessex"; translate true or soft; hang him, spare him, or a clean death | Chase (StealthDirector spline), CombatDirector (tackle), DialogueRunner | chase 0.8 x 1.25 = 1; ~90 words + 1 ordinary + 1 key choice = 1 | ports from prototype:ch5_scout; the chase is **new** |
| 4 | The camp the night before | E 1, D 3 | 4 | Hrolf's fire: "Sigtrygg's son stands on the right. At the end of my line."; 3 answers; then 2 of 4 talks on the critical path (Eydis, Wynstan, Sigtrygg, the river sentry); the others optional | Traversal, DialogueRunner | walking between fires ~30 m apart = 1 min; Hrolf's fire ~100 words + key choice = 1; 2 talks x ~128 words = 2 | ports from prototype:ch5_camp, ch5_camp_menu, ch5_camp_eydis, ch5_camp_wynstan, ch5_camp_sigtrygg, ch5_camp_river |
| 5 | Dawn and the wall at Ashby | K 0.5, W 8 | 8.5 | `cs_ch05_dawn` (the battle-cry choice inside it); the crossing under arrows; the walls meet; the push; Beornoth's bull; at 60% the ravens step back; the last stand | Timeline, ShieldWallDirector (`ashby_ridge`) | 30 s; large battle 6 min + last stand ~0.7 min = 6.7 x 1.2 = 8 | ports from prototype:ch5_battle_morning (shield-wall `ashby_ridge`) |
| 6 | Betrayal, the river, Beornoth; End of Act I | K 4.5 | 4.5 | `cs_ch05_betrayal` (Eydis sees it, or does not); `cs_ch05_struck_down`; `cs_ch05_aftermath` (dialogue camera: "This one's breathing, lord"; "Who are you?"; the right of the line); `cs_ch05_cart`; **`cs_ch05_hrolf_tally`**: across the river at dusk, Hrolf and Grim count the Ashby dead on a tally-stick by the fires; Grim: "The ravens? All alive, lord. Every one." Hrolf snaps the stick; on the far bank Sigtrygg stands alone looking at the water | Timeline, DialogueRunner (inside the cutscene) | 50 + 25 + 105 + 20 + 70 s = 270 s = 4.5. The v1 Act I summary (70 s of reading) is now an optional, skippable journal screen after the act card, **not counted** (audit F8); the tally scene that replaces it is new story, not a recap | ports from prototype:ch5_collapse, ch5_aftermath (trimmed; see 9.8), ch5_cart, act1_end |
| | **Total** | E 4, C 3, W 8, D 6, K 5 | **26** | | | | |

### 9.5 Encounters

| Encounter | Enemies | Arena notes | Warrior tuning | Scaling | Faction / choice effects |
|---|---|---|---|---|---|
| Looters | 4 `raider` (camp-followers: seax, club, wood-axe, one with a stolen church candlestick) | the green and the churchyard; the fallen church roof is a climbable vantage | 1.6 min; 2 attacker tokens; they can be beaten down (non-lethal finishers) or killed, with no faction cost either way (they belong to no jarl) | Skald 3; Berserker 5 | Folk Trusted or higher: a villager hiding in a well-house throws stones at the looters (one is stunned at the start) |
| The scout chase | `cuthwine` | hazel wood spline with 3 branch points | catch within 60 s; tackle prompt at 2 m | Skald: Cuthwine stumbles at the beck; Berserker: he doubles back once | if you do not catch him in 60 s, a rider of Hrolf's rides him down (`ch5_scout_outran`, new) |
| **Ashby Ridge** (`ashby_ridge`) | the Saxon line facing your slot: 3 front-rank `fyrdman`, `saxon_spearman` stabbing over from the second rank, a `saxon_thegn` every 60 s at the gaps; Beornoth's banner (not fought) | locked slot; the camera over Ulfr's shoulder; Eydis two slots left; Grim on the right | see phases below | Heave window and enemy count per 2.5 | below |

**Ashby Ridge phases (the shield-wall director's script).**

| Phase | Time (first try) | What the player does | Meters |
|---|---|---|---|
| P1 The crossing | 60 s | wade (the line advances by itself); on the drum, **Lock Shields** when the arrows come (every 6–8 s); keep your feet on the gravel | Line Strength drops for each late lock |
| P2 The walls meet | 90 s | **Brace** on impact; stab low (Sigtrygg's advice: "the Saxons guard high"); Heave on the beat | Push Bar starts at 40% |
| P3 The push | 120 s | Heave Together; **Hook** shields down; fill a gap when a man falls; once in this phase Eydis is pressed by a big fyrdman: help her (move one slot left for 5 s) or hold your own slot | Morale; Push Bar rises toward 60% if you do well (it is clamped: it cannot pass 60% before P4) |
| P4 The bull | 60 s | Beornoth's red bull banner comes down the line toward you; a thegn breaks through two slots away: **Hold!** | Push Bar reaches 60% |
| Betrayal (scripted) | at Push Bar 60% | the ravens on your right lower shields and walk backwards up the ford, in good order; Grim is last; the camera holds on Ulfr's head turning | the line on your right is gone |
| P5 The last stand | until you fall, cap 90 s (average ~42 s) | Saxons from three sides; Hold! no longer works; parry, shove, kill; at any time, **Shout** (one use; see below) | survival time: under 30 s `ch5_held_short`; 30–59 s `ch5_held_mid`; 60 s or more `ch5_held_long` (Crown +5 / +10 / +15, as in the prototype); at 90 s the spear-shaft blow ends it |

Effects of earlier choices on the wall:

- **"Shout to Eydis" (explicit choice, canon change 21).** As the ravens step back, a 6 s timed
  choice (pausable in Accessibility): **"EYDIS! LOOK RIGHT!"** (she turns her head in the press and
  sees the ravens walking backwards: `eydis_saw_betrayal`) / **keep your eyes on the Saxon in front of
  you** (she does not see it; nothing set). The 6 s sit inside the wall's rounding (6.7 x 1.2 = 8.04).
  v1 set the flag whenever `bond.eydis` ≥ 2, which held in 99.9% of runs, so the player never
  decided it. Helping Eydis in P3 still gives bond.eydis +1 (`ch5_covered_eydis`) and, if taken, adds
  her line before the shout: "I owe you a shield." It no longer feeds the witness flag.
- **Kin Honoured or higher:** in P5 two of Sigtrygg's household men fight their way toward you for
  10 s before they are driven back (counts toward survival time).
- **`ch5_spared_scout`:** in P2 a young fyrdman with a bandaged nose recognises Ulfr and turns his
  spear aside (one fewer attacker for 10 s); he is Cuthwine (the player may notice).
- **`ch5_warned_hrolf`:** Grim says, as he steps back: "We're facing the Saxons, Ulfr. Like he
  said." (new read).
- **`ch4_fought_grim`:** Grim's nose is still crooked; he looks at you before the battle (prototype).
- **`ch5_eydis_close`:** Eydis shouts "Two shields down, brother. On your left. Like always."
  (prototype).

**The shout (new, P5).** A one-use prompt.

> **ULFR (N, roaring):** ARNBJORN! THE RIGHT IS OPEN! HROLF'S RAVENS STEPPED BACK! THE RIGHT IS OPEN!
> *(If `ch4_arnbjorn_respect`: a 3-second cut-in. On the white horse, old Arnbjorn's head turns.
> He sees the gap, and the ravens walking backwards.)*
> **ARNBJORN (N):** ...Horn. Sound the horn! Pull the centre back before they roll us up!
> *(If not: the shout is lost in the noise. Walking backwards up the ford, Grim smiles.)*

Sets `ch5_shouted_warning` (new). Arnbjorn's notice is `ch4_arnbjorn_respect` +
`ch5_shouted_warning`; later acts may read it (an extra witness; see open questions).

### 9.6 Choices

| Where | Options (flags) | Immediate effect | Long-term |
|---|---|---|---|
| Translate | honestly (`ch5_translate_true`: bond.eydis +1, trust.wynstan +1), kindly (`ch5_translate_kind`: trust.wynstan +1), wickedly (`ch5_translate_wicked`) | | callback to `ch2_translated_wicked` |
| **The village (key)** | coughing sickness bluff (`ch5_village_saved`: Folk +8, Army −2), claim them for Sigtrygg (`ch5_village_claimed`: Folk +4, Kin +2, Army −3; needs Kin ≥ 10), look away (`ch5_village_left`: Army +3, Folk −5, Name −1) | Wynstan's reaction (trust ±1) | Act II: the old woman of Ashby (`old_woman_ashby`) |
| The scout: translate | tell Hrolf exactly (`ch5_scout_true`: Army +5), leave out the king (`ch5_scout_soft`: Crown +3) | Hrolf's reaction | Act II |
| **The scout: his fate (key)** | spare him as a guide, then loosen the knot (`ch5_spared_scout`: Folk +3, Army −2), say nothing (`ch5_scout_died`: Army +2), a clean death (`ch5_scout_died`: Army +1, Folk +1; Hrolf: "On a farm, once") | | Ch 5 wall (P2); Ch 6 (moved scene); Cyneburh greeting |
| Hrolf's placement | "I'll stand where the war-leader puts me." (Army +3), "...And I'll watch which way your men face." (`ch5_warned_hrolf`: Kin +2, Army −2), ask Arnbjorn to overrule him (`ch5_asked_sigtrygg_wall`: Kin +3) | Arnbjorn's whisper if `ch4_arnbjorn_respect` | the wall |
| Eydis | "After the battle" / tell her your fear (`ch5_eydis_night`), stand with Sigtrygg (bond +1), stay close (`ch5_eydis_close`), sing the giantess (bond +1) | bond.eydis +1 (clamped 0–5, canon change 21) | the wall |
| Wynstan | pray for me (Church +3, trust +1); write my name: Aldric (`ch5_wynstan_name_aldric`, Name +2), Ulfr (`ch5_wynstan_name_ulfr`, Name −2), both (`ch5_wynstan_name_both`); run tonight (trust +2, Folk +2) | | the chronicle (endings) |
| Sigtrygg | "Tell me now" (Name +1) or "After" (bond.sigtrygg +1, Kin +2); `ch5_sigtrygg_almost`; the hammer returned if traded (`ch5_hammer_returned`) | | Ch 12 |
| The river sentry | answer in English (`ch5_spoke_across_river`, Name +1; "Someone sold them", Name +1), in Norse (Name −1), say nothing | | Ch 6 (moved scene) |
| Battle cry | Odin (`ch5_battle_odin`: Army +2, Name −1), the Paternoster (`ch5_battle_prayer`: Church +2, Name +1), hammer and cross (`ch5_battle_both`; needs both items), silence | | |
| The wall | `ch5_held_short` / `_mid` / `_long` (Crown +5 / +10 / +15, paid here only; Act II does not pay it again); **"Shout to Eydis" (timed 6 s): `eydis_saw_betrayal`** or eyes front; `ch5_covered_eydis`; `ch5_shouted_warning` | | Act II `a2_ashby_held` (lines only), `a2_eydis_witness` |
| **Beornoth: who are you? (key)** | Aldric (`ch5_told_beornoth_aldric`, Name +2; Crown +3 if `ch4_cenwulf_tells_wessex`), Ulfr (`ch5_told_beornoth_ulfr`, Name −2), silence (`ch5_told_beornoth_silent`) | | Ch 6 |
| Beornoth: the right of the line | name Hrolf (`ch5_named_hrolf`: Name +1, Crown +2), "Lines break." (Name −1), silence | `captured_by_beornoth` always | Act II |

### 9.7 Cutscenes

| Id | Length | Type | Shot outline |
|---|---|---|---|
| (march opening) | 0 (playable) | camera rails during play | the prototype's 9 opening shots become set-piece views the camera swings to while the player walks: the column four miles long; Hrolf's ravens at the head; a farm burning; the bridge of boats on the Trent; the scouts galloping back. Title card "Chapter 5: The Ford at Ashby Ridge" over the first view |
| `cs_ch05_dawn` | 30 s | Timeline | 1. Mist on the river, the sun a white coin. 2. Saxon horns; the mist lifts; the Saxon wall on the ridge. 3. Beornoth walking the front of his men under the red bull. 4. A thousand Saxons kneel for the priests. 5. Eydis two shields down; Grim on Ulfr's right. Hrolf: "RAVENS! Today we drink from the Saxon river!" The battle-cry choice (10 s) is on the last shot. |
| `cs_ch05_betrayal` | 50 s | Timeline (2 variants) | Witness: Eydis turns her head "at the wrong moment, or the right one"; close on her eyes; "HROLF! That was no rout! You STEPPED BACK! I SAW YOU!" / Not witness: Eydis locked blade to blade with a Saxon twice her weight. Then: the ravens walking backwards in good order; Ulfr alone at the end of the line (this cutscene plays **after** P5 ends, as a replay from her side, so it never interrupts the last stand) |
| `cs_ch05_struck_down` | 25 s | Timeline | A spear-shaft across the back of the helmet; knees in red water; the shield gone; the sky full of ravens; the scar on the open palm under running water; memory voice: "The sharp end belongs to the other fellow."; black |
| `cs_ch05_aftermath` | 105 s | dialogue camera inside a Timeline | Evening; Saxons stripping the dead. Saebald: "This one's breathing, lord." Ulfr, aloud, in English: "Christ. Christ and all His saints, that hurts." Beornoth leans in: "Swearing in English, is he." "Who are you?" (key choice). Beornoth on what he saw from the ridge (variant by `ch5_held_*`). The right of the line (choice). Ulfr asks after the shield-woman; Saebald: no women among the dead on this bank. Beornoth: "The king will want to see that. He collects odd things." |
| `cs_ch05_cart` | 20 s | Timeline | Night; a cart of wounded men, Saxon and Dane together, going south; Beornoth singing a hymn badly beside it; Ulfr in the straw, looking at the stars. One voiced thought: "I know who I'm going to find out." |
| `cs_ch05_hrolf_tally` | 70 s | Timeline | 1. Dusk, the Danish fires across the ford (10 s). 2. Hrolf on a stool, Grim notching a tally-stick, one notch per name read out (25 s). 3. Grim: "The ravens? All alive, lord. Every one." Hrolf takes the stick, looks at it, snaps it (15 s). 4. The far bank: Sigtrygg alone at the water's edge, looking at the river where Ulfr fell (15 s). 5. Card: "End of Act I: The Wolf" (5 s) |
| Act I summary | optional, not counted | UI screen over a slow pan of the ford, after the card; skippable | the applicable lines from prototype:act1_end (about 12 of 50) |

### 9.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Source |
|---|---|---|---|---|
| `dlg_ch5_road` | Wynstan, Eydis, Ulfr | 8 | 1 | ports from prototype:ch5_road |
| `bark_ch5_looters` | looters, Ulfr | 8 barks | 0 | **new** |
| `dlg_ch5_village` | Grim, the old woman, Ulfr, Wynstan (after) | 9 | 1 key | ports from prototype:ch5_village |
| `bark_ch5_chase` | Cuthwine, Ulfr | 4 | 0 | **new** (lines below) |
| `dlg_ch5_scout` | Hrolf, Cuthwine, Ulfr | 10 (trimmed) | 2 | ports from prototype:ch5_scout |
| `dlg_ch5_camp` | Grim, Hrolf, Sigtrygg, Arnbjorn, Ulfr | 10 | 1 | ports from prototype:ch5_camp |
| `dlg_ch5_camp_eydis` | Eydis, Ulfr | 8 | 1 | ports from prototype:ch5_camp_eydis |
| `dlg_ch5_camp_wynstan` | Wynstan, Ulfr | 8 | 1–2 | ports from prototype:ch5_camp_wynstan |
| `dlg_ch5_camp_sigtrygg` | Sigtrygg, Ulfr | 9 | 2 | ports from prototype:ch5_camp_sigtrygg |
| `dlg_ch5_camp_river` | the Saxon sentry (`saxon_sentry`), Ulfr | 7 | 1–2 | ports from prototype:ch5_camp_river |
| `bark_ch5_wall` | Eydis, Grim, Hrolf, Saxons, Ulfr | 20 barks | 1 (the shout) | ports from prototype:ch5_battle_morning; **new** shout (9.5) |
| `dlg_ch5_aftermath` | Saebald, Beornoth, Ulfr | 12 (trimmed from ~30) | 2 key | ports from prototype:ch5_aftermath (first half and the shield-woman exchange) |

**Moved to Ch 6.** The rest of prototype:ch5_aftermath (Cuthwine arriving at midnight to
identify "the Dane who cut my rope", Crown +5 if `ch5_spared_scout`; Saebald recognising the
voice from the river, if `ch5_spoke_across_river`) moves to the start of Ch 6's escorted walk
(Ch 6 beat 1, E 2), as walk-and-talk beside the cart. The flags and effects are unchanged; only
the place where they play moves. See [canon change 6](#11-canon-and-budget-changes-made-in-this-document).

**New lines, `bark_ch5_chase`.**

> **CUTHWINE (E, running):** You'll all drown in the Ashby! Every heathen one of you!
> *(Tackle. They roll in the beck.)*
> **CUTHWINE (E):** Get off me, you dog, get off...
> **ULFR (E, low, holding him down):** Stop fighting and you might see the morning.
> **CUTHWINE (E):** ...You speak English. *(Grim's riders crash through the hazel.)*

### 9.9 Side content and companion moments

- Act I side content closes after Ch 5 (any unfinished Act I side quests stay in the Journal as
  *Lost to the war*, except SQ5, whose hook returns in Act IV).
- **Companion moments:** walk-and-talk on the march (Eydis and Wynstan, translated); the camp
  talks (Eydis's cloak, Wynstan's book, Sigtrygg's almost-confession, the hymn across the river);
  Eydis two shields down; her scream across the ford.

### 9.10 Failure states, retries and accessibility

| Beat | Can fail? | What happens |
|---|---|---|
| Looters | yes | death returns to C1 |
| Chase | no | not catching him sets `ch5_scout_outran`; the story goes on |
| The wall, P1–P4 | yes | if Line Strength or Morale breaks **before** the betrayal, the line is pushed back into the river: retry from C3 (P1) or C4 (P2–P4). Nobody is told it is a "fail"; Sigtrygg's voice: "Again. Lock shields." |
| P5 the last stand | **cannot fail** | it always ends with the spear-shaft blow (at 0 health or at 90 s); the time held is the result |

**Accessibility:** Heave timing assist; hold-to-parry; the arrow volleys have an audio count-in
(three drum beats) and a screen-edge flash with a pattern; the betrayal is shown again from
Eydis's side in `cs_ch05_betrayal`, so a player who missed it in the chaos still sees it; motion
blur and camera shake follow the sliders.

### 9.11 Reactivity

1. `horse_sacrificed` (SQ2): Ulfr walks the march on foot (prototype).
2. `wynstan_thrall` vs `wynstan_joined`: Wynstan carries barley on a yoke or walks free; his
   reactions at the village (prototype).
3. `knows_leofrun_alive`: Ulfr's thought at the church ("Leofrun was four...") (prototype).
4. `killed_saxon_boy` / `spared_saxon_boy`: Hrolf's "a farm, once" line after a clean death
   (prototype).
5. `ch4_stood_with_army` / `ch4_stood_with_sigtrygg` / `ch4_hrolf_suspects` / `heard_finish_it` /
   `knows_osric_traitor`: Hrolf's and Ulfr's lines at the fire (prototype).
6. `ch4_psalter_bought` / `_tricked`, `ch3_hammer_traded`, `ch4_told_eydis`, `ch4_told_sigtrygg`,
   `eydis_romance`, bond.eydis ≥ 4: the camp talks (prototype).
7. `ch4_arnbjorn_respect`: Arnbjorn's whisper ("If the right of the line looks wrong tomorrow,
   shout.") and whether the shout is heard (prototype + new).
8. `ch4_cenwulf_tells_wessex`: Beornoth has heard of "an old Northumbrian lunatic" (prototype).
9. `ch5_spared_scout` and Kin tier change the wall (9.5; new).

### 9.12 3D gameplay added

| Added | Minutes | Replaces in the prototype |
|---|---|---|
| The playable march with set-piece views | 2 E | a 9-shot cutscene |
| The burned village as a space, with the looters | 1 E, 2 C | a 3-shot cutscene and narration |
| The scout chase | 1 C | narration |
| The camp slope as a walkable space | 1 E | a talk menu |
| Ashby Ridge as a five-phase shield-wall with the step-back and a capped last stand | 8 W | a shield-wall mini-game screen |

---
## 10. The winter and spring hubs: where Act I side content sits

Both hubs use `L_sigtrygg_steading` (map in 5.3) plus the side-quest levels. The hubs are not
part of the critical path. Their minutes are the budget's side-content minutes (section 1). The
2-minute hub exit is counted in the next chapter's E (Ch 2 beat 1 boards at the jetty; Ch 4
beat 1 is the walk in from the ships).

### 10.1 Winter hub (`hub_winter`, after Ch 1; exit to Ch 2 at the Sea-Wolf on the jetty)

| Content | Where it starts in the hub | The 3D gameplay beat | Minutes (all / typical) | Source |
|---|---|---|---|---|
| SQ1 `sq_thrall`: The Thrall's Bargain | Gytha by the thrall corner of the longhall | trace the two children to Orm's shed by the Jorvik water-gate | 16 / 12 | ports from prototype:sidequests_act1 (sq_thrall) |
| SQ2 `sq_odin`: Odin's Due | Thorvald at the god-post, after the grove night | night theft of the captive and the pig's blood for the fake offering in the sacred grove | 14 / 8 | ports from prototype:sidequests_act1 (sq_odin) |
| SQ3 `sq_feud`: Bjarki's Blood-Feud (only if `bjarki_dead`) | Bjarki's brother at the gate | the ford ambush, the district Thing | 12 / 3 | ports from prototype:sidequests_act1 (sq_feud) |
| SQ4 `sq_boar`: The Boar of Hagwood | Eydis at the smithy | tracking (spoor, wind, bait); the boar fight; carving Ragnhild's stone | 18 / 15 | ports from prototype:sidequests_act1 (sq_boar) |
| A1 winter hearth talks | `hub_w_eydis`, `hub_w_sigtrygg`, `hub_w_thorvald`, `hub_w_walk` (the dusk walk; Kolbeinn), **`hub_w_hallbjorn`** (NEW, audit pass 2: the Yule-hall lines Ch 1 beat 2 trimmed; side-content 4.1 W5) | walk-and-talk | part of 20 / 12 | ports from prototype:hubs; W5 new |
| A2 the Pictish fort (879) | Hallbjorn at the hearth | uphill wall fight as a told flashback (W 3, C 2, K 1) | 6 / 3 | new (budget A2) |
| A3 hnefatafl | Sigtrygg's board | 3 games; each win unlocks one deniable memory | 5 / 2 (both hubs) | new (budget A3) |
| A4 Hagwood hunts | the Hagwood track | 3 authored hunts (wolves threatening Wealdham's sheep) | 5 / 2 (both hubs) | new (budget A4) |
| A5 Yule games | the yard and the frozen river | stone-skimming, knife-throwing, practice bouts | 4 / 2 | new (budget A5) |

### 10.2 Spring hub (`hub_spring`, after Ch 3; exit to Ch 4: the Thing summons)

| Content | Where it starts | The 3D gameplay beat | Minutes (all / typical) | Source |
|---|---|---|---|---|
| SQ1 (if not done) | as above | as above | (above) | |
| SQ3 (if `bjarki_dead`, not done) | as above | as above | (above) | |
| SQ4 (if not done) | as above | as above | (above) | |
| SQ5 `sq_cliffs`: Haldwick's Shadow (needs `met_cenwulf`) | the jetty (a fishing boat) | sail-and-climb approach past Osric's patrols; look down on the hall (Leofrun described, never shown) | 16 / 11 | ports from prototype:sidequests_act1 (sq_cliffs) |
| SQ6 `sq_hoard`: The Silver Hoard | a Wealdham man at the gate | read the bounds, the church plate and the layers of the hoard pit | 12 / 7 | ports from prototype:sidequests_act1 (sq_hoard) |
| A1 spring talks | `hub_s_wynstan`, `hub_s_wynstan_letters`, `hub_s_wynstan_anger`, `hub_s_cenwulf`, `hub_s_pen`, `hub_s_eydis` (conditions as in the prototype), **`hub_s_asgeir`** (NEW, audit pass 2: the St Cuthred's raid lines Ch 2 trimmed; side-content 4.1 S4) | walk-and-talk | rest of 20 / 12 | ports from prototype:hubs; S4 new |
| Empty-pen scene (leave route only) | the pen, on first entry | `dlg_hub_s_empty_pen` (7.8); find the mark (`hub_s_pen_mark`) | about 3.5 with the tally card (counted in Ch 3's leave route) | new |
| A3, A4 | as above | | (above) | |

Hub rule checks: every hotspot is within 60 s at a jog of the longhall door; the war-arrow board
in the longhall lists open side content (signposting raises take-up, budget 7.4).

---

## 11. Canon and budget changes made in this document

Each change needs design sign-off. None renames a flag or changes an ending condition.

| # | Change | Why |
|---|---|---|
| 1 | **Rune casting** moves from the Yule hall (prototype:ch1_hall_godi) to the sacred grove on the night before the holmgang. Thorvald's hall hotspot becomes a short invitation. `ch1_rune_reading` is unchanged. | the budget puts the rune reading in beat 5 (the night), and it gives the night walk a purpose |
| 2 | Ch 1 feast: **5 hotspots, pick 4, plus Hrolf's forced arrival** after the 2nd hotspot (the prototype had 6 hotspots including Hrolf's). | budget beat 2 (5 hotspots, pick 4) |
| 3 | **Holmgang adaptations:** the first step off the cloak is a warning; "first blood" means a heavy hit or riposte that lands; both feet off = flee = a loss (Kin −10, Army −5). | real-time camera and light hits (section 3) |
| 4 | **Grim appears in Ch 2** (the porch scene, the fake gilding). The bible lists Grim in Ch 4 and Ch 5 only. New flags `ch2_told_grim_plate` / `ch2_hid_the_plate` change Hrolf's suspicion line at the Ch 2 camp. | plants Grim before he matters; the budget's "spot the fake gilding" beat needed a scene |
| 5 | **Ch 3 buy route:** Folkmar the Frisian has already paid Sigtrygg earnest for the old captives; to buy Cenwulf, Ulfr pays Sigtrygg (as in the prototype) **and** pays Folkmar's price: collect Orm Ale-Belly's two-mark debt, or win two falls of three against Folkmar's steersman. New fact: Orm owes Folkmar money. Cenwulf swears his oath (Oath-Token #1) on the jetty. | the budget's branch rule requires a ~4-minute task on the buy route |
| 6 | **Ch 5 aftermath is split.** Beornoth's "Who are you?" and "the right of the line" choices, and the shield-woman exchange, stay in Ch 5. Cuthwine's arrival (Crown +5 if `ch5_spared_scout`) and Saebald recognising the river voice (if `ch5_spoke_across_river`) move to the start of Ch 6 (beat 1, the escorted walk). | the prototype scene is about 1,240 spoken words; Ch 5 has K 5 minutes in total |
| 7 | **Ch 5 camp: 2 of the 4 talks are on the critical path** (the budget says 3 of 4); talks 3 and 4 stay available as optional (+1 min each). | Hrolf's fire scene uses 1 of the 3 D minutes |
| 8 | **The Act I summary is optional and not counted** (audit pass 2, F8; v1 counted it as 70 s). Its 70 s go to a new scene, `cs_ch05_hrolf_tally` (Hrolf and Grim counting the dead; Sigtrygg on the far bank). The 9 opening shots of Ch 5 become a playable march (E) instead of a cutscene. K stays at 5 minutes because `cs_ch05_dawn` (30 s) now sits before the wall. | keeps the chapter at 26 minutes with every counted minute holding new story |
| 9 | **New Ch 5 gameplay:** camp-follower looters at the village (no faction cost); Cuthwine tries to escape (chase; `ch5_scout_outran` if he is ridden down by Hrolf's men instead); the **shout** to Arnbjorn in the last stand (`ch5_shouted_warning`); helping Eydis in the wall can raise bond.eydis by 1 (`ch5_covered_eydis`); `eydis_saw_betrayal` is now the explicit "Shout to Eydis" choice (change 21). | budget C 3 for the road; gives the player a hand in who witnesses the betrayal |
| 10 | **Ashby thresholds** are defined in seconds of the last stand: under 30 s short, 30–59 s mid, 60 s or more long; capped at 90 s. | the prototype's thresholds are hidden in functions |
| 11 | **Prologue:** the 10-shot `pro_attack` cutscene becomes in-game events during the hide-and-run; Godric the Scop briefly hides Aldric in the kitchen passage (his fate is not shown). | budget beat 7 (S 2) |
| 12 | **Prologue child choices** keep the prototype's timers (10 s at the postern, 15 s for "Name, boy?") instead of the budget's 6–8 s timed-choice rate. | an 8-year-old's choice under a burning table should not be a reflex test |
| 13 | **The first raid farmstead:** prototype:ch5_scout has Hrolf say "On a farm in Mercia, once." The bible places `first_raid_farmstead` in Northumbria. Proposed line: "On a farm, once." (the bible wins). | consistency |
| 14 | **Ch 4 arguments:** four new observation clues (`ch4_arg_*`) feed new debate options; the vote still goes to war. | budget I 2 ("gather arguments the jarls care about") |
| 15 | **Ch 4 "tell" scenes:** one on the critical path; the others are optional at dawn. | Ch 4's dialogue load (2.3) |
| 16 | **"Think" lines** are voiced only at turning points (at most 2 per scene); the rest go to the Journal's *Thoughts* page. | the voiced-word budget (2.3) |
| 17 | **Prologue 875:** Eydis (14) appears at the training wall (on the fence); Kolbeinn's scripted rescue in Ch 2 wave 3 (nobody dies). | companion presence; teaching the "help an ally" prompt used at Ashby |
| 18 | **Ch 2 hub exit:** the boarding at the steading jetty is inside Ch 2 beat 1's E 2 (the budget's Ch 2 beat sheet has no separate transit row). | budget consistency |
| 19 | **Ch 3 leave route:** a new spring-hub scene in the empty pen (`dlg_hub_s_empty_pen`) uses the existing flag `hub_s_pen_mark`; Cenwulf scratched Eadwulf's seal (a boar on a ship) into the post. | the budget's branch rule ("a spring-hub reaction scene") |
| 20 | **Grim appears in Ch 2** (change 4) and leads the Ch 12 truce ambush (act3 A3-11); the bible's cast table now lists Ch 2, Ch 4, Ch 5 and Ch 12 for him. | closes open question 5 |
| 21 | **Bonds are clamped and scarcer** (story bible C17, audit F06). Every bond change is clamped on apply (0–5). In Act I a companion's bond rises by +1 only on about five key beats (Eydis: the Yule knife game won or lost gracefully, the forge talk, the holmgang aftermath, the Ch 5 camp talk, helping her in the wall; Sigtrygg, Leofrun and Wynstan likewise); the prototype's other `+1`s become memory flags (`mem_*`) that change lines but not bonds. `eydis_saw_betrayal` is set by the **explicit Ch 5 choice "Shout to Eydis"** (9.5), not by `bond.eydis` ≥ 2. The browser prototype (`state.js`, outside this folder) still uses the old rules; the Unity build follows this document. | unclamped prototype bonds were above 5 in 90% of runs, so the bond gates and the witness flag no longer depended on the player |
| 22 | **Ch 2 and Ch 3 short routes get real content** (audit F12). Ch 2 skip-and-leave: a 2-minute **scriptorium dash** (I 1, E 1) saves the seal half of the charter only, so `ch2_charter_burned` still holds but Wynstan has the seal-half card for Ch 9. Ch 3 leave: the empty-pen scene adds a **memory-board card** (I 1.5): Cenwulf's scratched tally beside the boar reads "Folkmar – Frisa-wic", which SQ20 (act4 9.2) reads to find him. | v1 short routes were −13% and −14% of their chapters; both are now −7% |

---

## 12. Open questions

1. **Spoken words.** The budget says one path through the Prologue and Act I has about 6,600
   spoken words in the prototype. My per-scene estimate (all-branch counts weighted by how much
   of each scene one player hears, "think" lines removed) is about **12,900**, against a budget
   ceiling of about 10,900 including walk-and-talk and barks. Section 2.3 trims to fit. Should
   someone count a real path through the prototype before the voice script is locked? If the
   higher number is right, the alternative to trimming is to give Ch 4 and Ch 5 more D minutes,
   which would lengthen the critical path (good for the 10-hour target) but push Ch 4 over the
   45% dialogue-and-cutscene rule.
2. **Ch 6 hand-off (closed, audit pass 2).** Accepted: act2 Ch 6 beat 2 plays Cuthwine's vouching with
   `Crown +5` and `a2_cuthwine_vouched` (act2 A2-20, audit F11).
3. **Arnbjorn as a witness (closed, audit pass 2).** Act III reads it: in the Whitestone parley
   (act3 6.9, round 2) "At Ashby I shouted a warning to Danes" is a **strong** argument with
   Arnbjorn. It is not a fourth Ch 9 witness (Arnbjorn is not at the Witan).
4. **Orm's debt and SQ1.** If SQ1 (`sq_thrall`) can end with Orm dead or gone before Ch 3, the
   buy route's debt task needs a fallback (the wager only). Which SQ1 outcome flags should it
   check?
5. **Grim in Ch 2 (closed, audit pass 2).** Yes: the bible's cast table now lists Ch 2, Ch 4, Ch 5
   and Ch 12 (change 20).
6. **The farmstead line** (change 13): confirm "On a farm, once."
7. **Checkpoints.** The Prologue spans four Unity scenes; is the "2–4 checkpoints per chapter" rule
   meant per scene (as used here) or per chapter?
8. **Voicing "think" lines** with placeholder TTS: one inner-voice preset for Ulfr, or none
   until real voice acting?
9. **Ch 5 camp talks:** accept 2 of 4 on the critical path (change 7), or move 1 D minute into
   Ch 5 from elsewhere in Act I?
10. **Unbudgeted optional minutes inside chapters** (Ch 3 questions 5–6, Ch 4's 4th visit and
    extra tells, Ch 5's 3rd and 4th talks: up to about 9.5 minutes in total). Should the budget
    count them toward "typical" playtime?
11. **Holmgang camera.** A fixed orbit inside a 9 x 9 m square with spectators close by needs a
    prototype test for clipping and readability before the arena is final.

---

## 13. New flags

New flags follow the prototype prefixes (`pro_`, `ch1_`–`ch5_`, `hub_`, `sq_`). Every flag that
the prototype already sets keeps its name; this table lists only flags this document adds.

| Flag | Type | Set where | Read where |
|---|---|---|---|
| `pro_found_all_tracks` | bool | Prologue beat 5 (all three Hwita clues found) | Prologue beats 6–7 (opens the dog-run secret route) |
| `ch2_told_grim_plate` | bool | Ch 2 beat 3, the porch (tell Grim where the plate is) | Ch 2 beat 7 (Hrolf's suspicion line); Ch 4 caught branch (Grim's line) |
| `ch2_hid_the_plate` | bool | Ch 2 beat 3, the porch (lie: buried in the hills) | Ch 2 beat 7 (Hrolf: "Grim found the silver under the sacristy floor") |
| `ch3_memory_board_complete` | bool | Ch 3 beat 3 (all cards placed; memories +1) | Ch 4 beat 5 (the ring flash held 1 s longer) |
| `ch3_folkmar_debt` | bool | Ch 3 buy route (collected Orm's debt) | Act IV SQ20 (callback candidate) |
| `ch3_folkmar_wager` | bool | Ch 3 buy route (won the wrestling wager) | Ch 4 beat 1 (one Eydis line: "I heard you threw a Frisian into the Ouse"); Act IV SQ20 (callback candidate) |
| `hub_s_empty_pen_done` | bool | spring hub, `dlg_hub_s_empty_pen` (leave route) | spring hub (plays once) |
| `ch4_arg_harvest` | bool | Ch 4 beat 2, market visit | Ch 4 beat 3 (debate round 2 / round 3 with Hauk) |
| `ch4_arg_tally` | bool | Ch 4 beat 2, Sigtrygg's tent | Ch 4 beat 3 (debate round 2) |
| `ch4_arg_jarls` | bool | Ch 4 beat 2, Eydis's willows | Ch 4 beat 3 (round 3: speak to Hauk) |
| `ch4_arg_ships` | bool | Ch 4 beat 2, Hrolf's ships | Ch 4 beat 3 (debate round 2) |
| `ch5_scout_outran` | bool | Ch 5 beat 3 (did not catch Cuthwine within 60 s) | Act II, Cuthwine's greeting in Cyneburh (callback candidate) |
| `ch5_covered_eydis` | bool | Ch 5 beat 5, wall phase P3 (helped Eydis; bond.eydis +1) | Ch 5 (her "I owe you a shield" line; no longer feeds `eydis_saw_betrayal`, change 21); Act III SQ15 `sq_eydis` (callback candidate) |
| `ch5_shouted_warning` | bool | Ch 5 beat 5, last stand (the shout) | Ch 5 (Arnbjorn's cut-in if `ch4_arnbjorn_respect`); Acts II–III (open question 3) |

**Existing flags given a new read by this document** (no renames): `pro_osric_saw_you` (Ch 3
memory board), `pro_asked_grandfather` (Prologue postern thought), `pro_eydis_friend` (Ch 1
knife-throwing), `pro_confessed_cake` (Ch 1 rune reading), `pro_promised_leofrun` (Prologue run;
Ch 1 skald), `ch1_defied_hrolf` / `ch1_welcomed_hrolf` / `ch1_stared_hrolf` (Ch 2 orders),
`ch1_answer_goat` / `ch1_answer_ignored` (Ch 1 Bjarki AI), `spared_saxon_boy` (Ch 2 Kolbeinn),
`cenwulf_sold` (Ch 4 Wynstan's candle), `ch5_warned_hrolf` (Ch 5 Grim's line in the wall),
`ch5_spared_scout` (Ch 5 wall, P2), `hub_s_pen_mark` (spring hub empty-pen scene).
