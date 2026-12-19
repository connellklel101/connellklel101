# The Wolf of Two Bloods: Act III Mission Design, "The Broken Winter" (Chapters 11–13)

**Status:** build design, version 1 (Unity planning). **Owner:** mission design, Act III.
**Binding sources:** [`story-bible.md`](story-bible.md) (names, ids, flags, dates; it wins every
disagreement) and [`playtime-budget.md`](playtime-budget.md) (minute targets). Canon sources:
[`../storyline.md`](../storyline.md), [`../dialogue-scripts.md`](../dialogue-scripts.md) (Scene 9 is
used here), [`../combat-and-skills.md`](../combat-and-skills.md). Neighbours:
[`act1-missions.md`](act1-missions.md) and [`act2-missions.md`](act2-missions.md) (their systems and
flags are reused; where Act II was still being written when this was drafted, this document names
its assumption).

This document is what Act III is built from: the frozen Fens as a semi-open hub travelled by punt,
bone skates and on foot; Hartsey, the King's hidden island camp that the player builds into "the
Fen Kingdom"; the truce fire on Swanholm where Sigtrygg confesses; and the Whitestone Hill, the
biggest battle in the game. Every beat, fight, choice, cutscene and key line is listed with
minute estimates that add up to the budget. There are no prototype scenes for Act III (the browser
prototype stopped at the end of Act I); Act I and Act II lines, flags and people are called back
wherever they belong.

| Chapter | Title | Critical path (budget) | Critical path (this doc) | Optional content it unlocks (all / typical) | Intensity |
|---|---|---|---|---|---|
| 11 | The Fen Kingdom | 30 | **30** | 54 / 33 (SQ13, SQ14, SQ16, C1, C2 #1, C3 #1, C4 part 1) | 2 calm |
| 12 | Sigtrygg's Truth | 20 | **20** | 56 / 30 (SQ15, SQ17, SQ18, C2 #2–3, C3 #2, C4 part 2) | 3 emotional peak |
| 13 | The Whitestone Hill | 35 | **35** | 0 (act finale) | 5 peak |
| **Act III** | | **85** | **85** | **110 / 63** (SQ13–SQ18 80 / 48 + C1–C4 30 / 15) | |

**Act III totals:** critical path **85 min**; typical **148 min** (85 + 63); completionist
**195 min** (85 + 110). These are exactly the budget's Act III row (`playtime-budget.md` 5.1).
Every chapter hits its budget, every branch lands within ±15% of its chapter (section 9), and each
chapter's type mix matches the budget row (section 10).

---

## Contents

0. [How to read this document](#0-how-to-read-this-document)
1. [Act III at a glance](#1-act-iii-at-a-glance)
2. [The Fens: the Act III hub](#2-the-fens-the-act-iii-hub)
3. [Systems new or changed in Act III](#3-systems-new-or-changed-in-act-iii)
4. [Chapter 11: The Fen Kingdom](#4-chapter-11-the-fen-kingdom)
5. [Chapter 12: Sigtrygg's Truth](#5-chapter-12-sigtryggs-truth)
6. [Chapter 13: The Whitestone Hill](#6-chapter-13-the-whitestone-hill)
7. [Act III side content and companion moments](#7-act-iii-side-content-and-companion-moments)
8. [What Act III hands to Act IV](#8-what-act-iii-hands-to-act-iv)
9. [Branch timing check](#9-branch-timing-check)
10. [Minute summary against the budget](#10-minute-summary-against-the-budget)
11. [Build notes for Unity](#11-build-notes-for-unity)
12. [New ids: characters, places, items, enemies](#12-new-ids-characters-places-items-enemies)
13. [Open questions](#13-open-questions)
14. [New flags](#14-new-flags)

---

## 0. How to read this document

### 0.1 Minutes and their assumptions

Every minute uses the assumptions in `playtime-budget.md` section 1. The ones used most:

| Assumption | Value | Source |
|---|---|---|
| Player | first playthrough, Warrior (Normal), watches cutscenes, explores modestly | budget 1.1 |
| Voiced dialogue | 150 words per minute, +10% for camera and acting; a D minute holds ~128 spoken words once choice time is taken out | budget 1.3, act1 2.3 |
| Cutscene speech | a K minute is ~60% speech, ~90 words | budget 1.3 |
| Reading (runes, tallies, letters) | 200 words per minute | budget 1.3 |
| Choices | ordinary 10 s, key 30 s, major 60 s (Ch 12 only), timed 6–8 s | budget 1.3 |
| Movement | walk 1.5 m/s, crouch 1.0, jog 3.5, sprint 6 (8 s bursts), **punt 2.5 m/s**, **bone skates 5 m/s on black ice, 3 m/s at a companion's pace** (new, 3.1) | budget 1.2; this doc 3.1 |
| Encounters (first successful try) | skirmish 1.2–1.6 min; large skirmish 3.2; duel 1.2–1.5; boss two phases 5; huge shield-wall segment 4.2; stealth medium 3.3–5 | budget 1.4 |
| Retry factors (already inside every C, S and W minute) | skirmish ×1.25, duel/boss ×1.4, stealth ×1.2, shield-wall ×1.2 | budget 1.5 |
| Investigation | examine an object 30–40 s; question a witness ~40 s; a deduction 20 s; an accusation 30 s | act2 3.1 |
| Menus | ~1 min per chapter inside the Explore column | budget 1.6 |
| Hub transit | ~2 min per visit, counted in the next chapter's E column | budget 1.6 |

A beat's **Min** column is what an average player spends; its **Assumptions** column shows the
arithmetic, rounded to the nearest half minute so beats add up to the budget's type columns.
Where a beat branches, the budget row is the **weighted average** of the branches (as the budget
does for Ch 15), and section 9 shows every branch.

### 0.2 Type codes

**E** explore / travel / menus, **C** combat, **S** stealth, **W** shield-wall, **D** dialogue and
choices, **K** cutscenes, **I** puzzles / investigation (budget section 3).

### 0.3 Notation

| Notation | Meaning |
|---|---|
| `a3_flag` | a story flag (story bible section 6); new ones are listed in section 14 |
| `{IF cond}` | the line or block plays only if the condition is true |
| `Kin +10` | faction change (clamped −100..+100); tiers from story bible 4.2 |
| `Name +1` | Name meter (positive = Aldric, negative = Ulfr) |
| `bond.eydis +1`, `trust.wynstan −1` | bond and trust counters |
| **NAME:** line | spoken line; *(italics)* are stage directions; **(N)** = spoken in Norse, subtitled; otherwise English |
| **PLAYER** | the hero; the shown name follows `state.playerName` (the Name band at the start of each chapter, story bible 4.5) |
| `cs_ch12_ring` | a cutscene id; `dlg_ch12_truth` a dialogue scene; `enc_ch11_foragers` an encounter; `wall_ch13_seg1` a shield-wall segment |
| `CP11.3` | checkpoint 3 of Chapter 11 |

### 0.4 Unity systems named in the beat sheets

Systems from Acts I and II are reused under the same names. New ones are marked **new** and
described in section 3.

| System | Type it reports | What it does in Act III |
|---|---|---|
| `TraversalController` | E | walk, jog, sprint, crouch, climb, vault, swim-scramble (out of a hole in the ice) |
| `PuntController` **new** | E | pole a punt through open channels (3.1) |
| `SkateController` **new** | E | bone skates with an iron-shod pole on black and white ice (3.1) |
| `IceSurfaceSystem` **new** | — | ice thickness per area, cracking, breaking, holes; drives NavMesh costs (3.1, 11) |
| `WarmthSystem` **new** | — | the cold layer (3.2) |
| `InteractionSystem` / `InvestigationBoard` | E / I | examine, pick up; Wynstan's wax tablet from Act II (act2 3.1) for clue cards, deductions and accusations |
| `DialogueRunner` + dialogue camera | D | voiced lines, choices, walk-and-talk and **skate-and-talk** |
| `CutscenePlayer` (Timeline + Cinemachine 3.x) | K | in-engine cutscenes, all skippable |
| `CombatDirector` | C | real-time melee with attacker tokens; morale and surrender; enemy **Chilled** state (3.2) |
| `AmbushPlanner` **new** | C | the guerrilla kit: place prepared tricks before a fight, then hit and fade (3.4) |
| `StealthDirector` | S | visibility, noise, guard states, takedowns, language bluff; **snow tracks** (3.3) |
| `ShieldWallDirector` + `BattleDirector` **new layer** | W | the wall (combat doc Part 2); the battle layer runs segments, ally events, the champion and the parley (3.6) |
| `CampService` **new** | — | the Fen Kingdom: `a3_camp_strength` 0–8, the camp board, the camp's visible growth (3.5) |
| `FenHubState` **new** | — | swaps the hub between `fens_frozen` and `fens_thaw` (2.5) |
| `CompanionAI` | C/S/E | Wynstan, Beornoth, Leofrun, Cenwulf, Eydis, Mildgyth, Cudda, Thrand as followers |
| `FactionService`, `StoryState`, `CheckpointService`, `JournalService`, `PlaytimeTracker`, `BarkSystem` | — | standings and tiers, flags, checkpoints, quest log and codex, telemetry (budget 7), ambient lines |

---

## 1. Act III at a glance

### 1.1 The act in one paragraph

Act I made the player a Dane and Act II asked whether he could be a Saxon. Act III takes both
halls away. Cyneburh has burned, the King of Wessex hides on an island of alder and eel-huts, and
the hero is a hunted man in the coldest winter in nine years. The act is about **what is left when
the halls are gone**: a few hundred cold men, a fen-woman who owes nobody anything, a monk on bone
skates, and the one man who could tell him the truth. The player **builds** a kingdom out of
eel-traps, a drowned cart of iron and a dozen frozen punts (Ch 11); **hears** the truth at a fire on
the ice and decides what his foster father deserves (Ch 12); and **leads** the men he gathered up
the Whitestone Hill, where every choice of the last three acts arrives on the battlefield as an
ally, an enemy, or an empty place in the line (Ch 13).

### 1.2 Chapter table

| Ch | Title | Dates | Location ids | Critical (E C S W D K I) | Key choices (flags) | Twist or reveal |
|---|---|---|---|---|---|---|
| 11 | The Fen Kingdom | 14 Jan – 1 Feb 884 (Candlemas Eve) | `fens`, `hartsey_camp`, `fens_sedgeholt`, `fens_black_mere`, `fens_withy_lode`, `fens_gull_reach` | 30 (8 6 0 0 7 3 6) | how to fight the winter (`a3_war_way`); the three tasks (`a3_eel_payment`, `a3_bell_*`, `a3_forge`, `a3_boats_how`); the Folk test (`a3_fen_scouts` / `a3_informer_caught` / `a3_camp_betrayed`); telling Leofrun (`a3_told_leofrun_truth`) | Osric's new pennies are in Danish purses; the fens can be won |
| 12 | Sigtrygg's Truth | 26 Feb 884 | `hartsey_camp`, `fens_wide_mere`, `swanholm` | 20 (3 3 0 0 8 5 1) | **forgive / reject / kill / bind** (`a3_sigtrygg_*`) | **twist 5: Sigtrygg sailed to Haldwick and took 30 pieces of the silver** (`a3_knows_sigtrygg_truth`); Hrolf breaks the truce (`a3_truce_ambushed`) |
| 13 | The Whitestone Hill | 27–28 Apr 884 (the week after Easter; Easter was 19 April) | `whitestone_hill` and its sub-areas | 35 (2 8 0 15 3 7 0) | Eydis's plea (`a3_pleaded_for_sigtrygg`); the speech; parley; champion; chase or let go; the peace translation | the Peace of Whitestone; Hrolf and Osric outlawed; Leofrun in Haldwick |

Aldric turns 25 in April 859 + 25 = April 884, at Hartsey in the thaw (a C4 campfire line from
Leofrun or Wynstan marks it). He is 24 in Ch 11–12 and 25 in Ch 13 (story bible 1.3).

### 1.3 How Act III must feel different from Acts I and II

The brief asks for **winter survival and a guerrilla feel**. These are the rules the level, combat
and writing teams build to:

| | Act I: The Wolf | Act II: The Saxon Court | **Act III: The Broken Winter** |
|---|---|---|---|
| The player is | a raider with a home | a prisoner, then a courtier | **a hunted man with nothing** |
| Space | the steading, open sea, a monastery | a walled burh full of people | **a white, empty, semi-open marsh**; few people, long sightlines, fog |
| How he moves | on foot, by longship | on foot, on horseback | **by punt, on bone skates, across ice that can break** |
| How he fights | attacks first, in the open | duels, a trial, a burning town | **never fair**: ambushes he prepares, hit and fade, the ice as a weapon; then one great pitched battle |
| What he gathers | silver, standing | proof (the Witan case) | **people and supplies**: the camp grows on screen |
| The enemy | the Saxons, then Hrolf | Osric's lies | **cold, hunger, and an army that is also freezing**: Danish foragers who can no longer feel their feet |
| Colour and sound | ember red, sea grey | royal blue, candle gold | **bone white, slate blue, black water**; silence, cracking ice, curlews, the HEAVE drum only at Whitestone |
| The question | Who raised you? | Can you be a Saxon? | **What do you owe the man who raised you, now that you know?** |

Concretely, Act III adds five verbs the player has not had before: **pole** (punt), **skate**,
**read the ice**, **keep warm**, and **prepare an ambush**. None of them is a timer or a grind
(section 3 shows the anti-padding rules for each).

### 1.4 Pacing across the act

```
Intensity  5 |                                              ##### Ch13 (finale)
           4 |
           3 |                         ##### Ch12 (emotional peak, short)
           2 | ##### Ch11 (calm, building)
           1 |
             +------------------------------------------------------------------
               flight, camp, tasks     frozen hub        truce   thaw hub     march
               (hub opens at end)      SQ13 SQ14 SQ16    fire    SQ15 SQ17 SQ18
```

Ch 11 is the act's calm opening after the Act II finale (budget section 6). It is the hub chapter:
the Fens are taught by playing them. Ch 12 is short and quiet with one sharp fight. Between Ch 12
and Ch 13 the **ice goes out** and the hub changes state (2.5), so side content after the truth
plays in a different-looking world. Ch 13 is the act's peak.

### 1.5 What Act III reads from earlier acts (inputs)

| Input | Where Act III reads it | What changes |
|---|---|---|
| `a2_saved_king` / `a2_saved_leofrun` / `a2_saved_wynstan`, `a2_monks_died` | Ch 11 opening and council; Ch 13 eve and ally events | Eadric's warmth ("you carried me out"); whether Leofrun is at Hartsey; how many monks are in the camp; the King's own step into the line at Whitestone |
| `sq_letters_told_truth`, `sq_letters_agent`, `bond.leofrun` | Ch 11 Leofrun scene; Ch 12 warning; Ch 13 | she already knows; or (not saved and agent) she sends a warning of the truce ambush from Osric's tent |
| `a2_eydis_captured` / `_freed` / `_bargain`, `a2_eydis_escaped`, `bond.eydis`, `eydis_romance`, `eydis_saw_betrayal` | SQ15; Ch 13 eve, champion, ally events | whether Eydis is ever on your side at Whitestone |
| `a2_baptized_true` / `_false` / `a2_baptism_refused`, `a2_lied_to_wynstan`, `a2_hammer_on_altar` | Ch 12 fire (Sigtrygg's question); Ch 13 eve | the baptism can be **exposed** (`a3_baptism_exposed`) |
| `trust.wynstan`, `a2_objected_to_release`, `monks_freed` / `monastery_burned` / `wynstan_thrall` | Ch 12 crossing; Ch 13 start (Wynstan's leave check); SQ14; SQ18 | Wynstan's lines; whether he leaves; SQ18 only if the monastery burned |
| `item boar_ring` (`a2_ring_how`), item `charter`, `a2_knows_gate_leak`, `knows_osric_traitor` | Ch 12 fire; Ch 13 parley | what is laid on the log; Sigtrygg's lantern line; parley arguments |
| `name_said` / `stayed_silent` / `spat_at_sigtrygg`, `pro_told_sigtrygg_gate`, `hub_w_asked_finding`, `ch5_sigtrygg_almost`, `ch5_hammer_returned`, `thor_hammer_given`, `bond.sigtrygg` | Ch 12 fire | Sigtrygg's own memories of the boy; "This is after" |
| `sq_cliffs_lantern` | Ch 12 fire | the player's thought: Wulfstan's lantern, three times |
| `sq_hostages_ignored` / `sq_hostages_protected` (Tosti and Bersi) | Ch 11 informer; Ch 11 truce messenger | Bersi spies for Hrolf (story bible 6.4); Tosti carries the truce message |
| `spared_saxon_boy` / `killed_saxon_boy` | SQ13 | Wulfmaer or Black Ceadda leads the outlaws |
| `bjarki_dead` / `bjarki_spared` / `lost_to_bjarki` | Ch 13 champion and parley | Bjarki is Hrolf's champion only if `lost_to_bjarki`; if spared he speaks at the parley |
| `argued_for_war` / `argued_against_war`, `ch4_arnbjorn_respect`, `ch5_shouted_warning` | Ch 13 parley | Arnbjorn's memory of you at the Thing and at Ashby |
| `ch4_fought_grim`, `ch5_warned_hrolf` | Ch 12 ambush | Grim's barks (his crooked nose; "Like he said") |
| `hub_w_taught_kolbeinn`, `ch2_stopped_kolbeinn`, `a2_kolbeinn_spared` / `a2_kolbeinn_wounded` | Ch 12 (Kolbeinn rows Sigtrygg); Ch 13 | Kolbeinn's lines; his limp |
| `cenwulf_bought` and `a2_cenwulf_north` (act2 A2-16) | Ch 11–13 | Cenwulf is at Hartsey only if bought and not sent north |
| `ch5_spared_scout` (Cuthwine) | Ch 11 camp; Ch 13 | Cuthwine is the King's scout captain and your friend |
| `sq_wager_won` | Ch 13 | Beornoth fights in your section |
| `a2_translated_straight`, `ch2_translated_true`, `ch5_translate_true` | Ch 13 parley and peace | your name as a true translator |
| Faction tiers (all five), Oath-Tokens, Name | everywhere | section 3.8 |

### 1.6 Canon changes made in this document

Everything else in the source documents is kept. Each change is deliberate.

| # | Change | Was | Why |
|---|---|---|---|
| A3-1 | Scene 9 lines that say "fifteen years" say **"sixteen years"**. The confession scene is otherwise ported whole, with new lines added before and after (5.8). | "fifteen years" | Story bible C1. |
| A3-2 | **Who calls the truce and how.** Ulfr asks Eadric's leave at the end of Ch 11 and sends word by a messenger chosen by earlier play; Sigtrygg's answer comes as an arrow wrapped in grey wool with a half-carved wooden horse (Ch 12 beat 1). | "under a flag of truce" | Scene 9 says Ulfr called the truce; the horse pays off the three horses Sigtrygg carved for the boy (prototype `hub_w_sigtrygg`). |
| A3-3 | **The Folk test has three branches by Folk tier**: Honoured or higher, the fen-folk scout for you and you lead a raid; Trusted to Distrusted, an informer is selling your fires and you must find him (a wrong accusation lets the betrayal happen); Hostile or lower, the camp is betrayed. | betrayal only "if Folk low" (bible: Folk Hostile) | The middle tiers needed content; the fail-forward keeps the betrayal reachable for about 30% of players (the budget weighted ~40%; see 4.4). |
| A3-4 | **Baptism exposure** happens at the Swanholm fire: Sigtrygg asks (in Norse) whether "their water took". A player who faked baptism and **lied to Wynstan** about it (`a2_lied_to_wynstan`), and who now tells Sigtrygg the truth, is overheard by Wynstan across the ice; Bishop Aethelhard asks Wynstan on the eve of Whitestone, and Wynstan does not lie to his bishop (`a3_baptism_exposed`, `Church −30`). | "if Wynstan or the Kin find out later" | Makes exposure the result of a choice the player makes with his eyes open, at the most honest scene in the game. |
| A3-5 | **Wynstan understands Norse** by Act III (a year among Danes). | unstated | Needed for A3-4 and for his quiet presence on the ice. |
| A3-6 | **Wynstan's leave check** runs once, at the start of Ch 13: he leaves if `trust.wynstan` = 0 and any of Church Hostile, `a3_baptism_exposed` or `a3_wynstan_faith_broken`; **or** if `a3_sigtrygg_killed` and `trust.wynstan` ≤ 2. | "0 and Church Hostile" | He watched a man killed under a truce he blessed; that must be able to break him. One check keeps SQ14 and SQ18 available all act. |
| A3-7 | **If Sigtrygg was killed, Eydis is Hrolf's champion at Whitestone** (a boss duel). She cannot die: when beaten, Kin hirdmen drag her back across the lines. | champion is Bjarki or Thorkel | "Eydis becomes your enemy for good" needs a face-to-face moment; every ending needs her alive. |
| A3-8 | When Eydis duels the champion for you, **the player plays Eydis** for that duel (her own moveset). Fallback if production cannot support a second controller: the player fights the champion's second while her duel plays beside him as AI (same minutes). | "she duels Hrolf's champion in your place" | The single most memorable way to show her choosing your side. |
| A3-9 | **Every player sees exactly four ally events** at Whitestone, each a positive or negative version (Kin, Folk, Church, Crown); the Army's event is the parley inside segment 2. | "up to 4 events" | Keeps the beat at 3 minutes on every route (budget branch rule) and makes low standings visible, not silent. |
| A3-10 | **A captive Sigtrygg** is released before the battle if Eydis's plea succeeds (his ships stand off), otherwise in the prisoner exchange at the Peace (`a3_sigtrygg_released` = `before` / `peace`). | unstated after Ch 13 | Act IV needs him "alive and not hostile" on these routes. |
| A3-11 | **Grim leads the truce ambush** and dies there. | Grim appears in Act I only | The man who stepped back at Ashby comes to finish the job on the ice. |
| A3-12 | **Hrolf is outlawed by the Army** at the Peace of Whitestone for breaking the truce (Arnbjorn holds up Grim's arm-ring) as well as fleeing the field. | "Osric is declared an outlaw" | Matches the bible's dating note ("from April 884 Hrolf and Osric hold Haldwick as outlaws"). |
| A3-13 | **Leofrun's road north:** if she was saved in Ch 10 and knows the truth (`sq_letters_told_truth` or `a3_told_leofrun_truth`), she **goes** to Haldwick to confront Osric (`a3_leofrun_went`); otherwise she is **taken** (`a3_leofrun_taken`): by Osric in Ch 10 if not saved, or snatched from Hartsey by his men during the battle if saved but never told. | "either Osric took her or she went" | Makes the bible's two flags the result of play. |
| A3-14 | **Bone skates** (5 m/s on black ice) join the punt (2.5 m/s) as Fen traversal. | punt only | Fen-folk skated on bone skates; it is new, fast, and gives the frozen hub its own feel. |
| A3-15 | **The ice goes out after Ch 12.** The hub has two states, `fens_frozen` (Ch 11 to the end of Ch 12) and `fens_thaw` (after Ch 12 to Ch 13). SQ15, SQ17, SQ18 and C2 raids 2–3 open in the thaw. | one hub state | "The Broken Winter" becomes literal; side content after the truth plays in a changed world. |
| A3-16 | **SQ15 Eydis's Choice opens only after Ch 12** (Kin Trusted still required). | after Ch 11 | Her reason to leave Hrolf is that he sent men to kill her father under a truce. |
| A3-17 | **SQ16 "found out" rule:** at the Peace of Whitestone, if `sq_coin_took_over` and Folk < 10, a fen-woman sells the story to Beornoth: `sq_coin_found_out`, `Crown −30`. | "if exposed" (unspecified) | Deterministic and readable. |
| A3-18 | `bjarki_spared` gives one parley argument at Whitestone ("Ask Bjarki"). | bible: Ch 15 parley bonus only | Small, consistent with his Ch 15 role. |
| A3-19 | **Grey Wolf** is given at the Whitestone victory if Sigtrygg was forgiven ("The axe is tired of me"), not at Swanholm; at Swanholm he gives his **horn** (`sigtrygg_horn`), which the player blows to turn the Grey Ships. | unstated | Gives the player the action that triggers the ally event. |
| A3-20 | **Whitestone geography:** the Danes hold the crest and the white stone; Wessex takes the lower shoulder by a night march along fen paths; the river and the Danish ships lie on the east foot (the Danish left, where Sigtrygg's household stands). | unstated | Makes "watch Hrolf's left flank" and "fen archers ambush the reserve" true on the map. |
| A3-21 | **The parley** (Army Trusted or higher) is a three-round argument with Arnbjorn, judged by the evidence the player holds, not a dice roll. | "a Speech check" | The game's evidence (the arm-ring, Ashby, the Thing) should decide it. |
| A3-22 | **Warmth** (a cold survival layer) is added, with an accessibility setting (off / light / full). | none | The brief asks for winter survival; section 3.2 keeps it from becoming padding. |

---

## 2. The Fens: the Act III hub

### 2.1 Overview

| Item | Value |
|---|---|
| Scene | `L_fens` (hub, base terrain and islands), additive state layers `L_fens_frozen` and `L_fens_thaw`; mission scenes `L_swanholm` (Ch 12 lighting and ambush), `L_holm_island` (SQ14), `L_danish_winter_camp` (SQ15), `L_deep_fens` (SQ17 fog boss). Ch 13 is `L_whitestone_hill`. |
| Size | **1.5 × 1.2 km** playable (budget 1.2); a frozen horizon of reed-sea beyond it that the player cannot leave (reeds thicken, the ice turns grey, Cudda calls you back) |
| Crossing time | ~10 min by punt corner to corner (budget 1.2), ~5 min on skates over the meres, much less by fast travel |
| Fast travel | **4 landing stages** once found: Hartsey landing, Sedgeholt, Stowmere, the Crossings (the Crossings only after SQ13). Fast travel is a punt ride cut: 3-second fade, no load screen beyond the streaming budget |
| Look | flat white under a low sky; black channels; islands of alder, willow and old earthworks; Hartsey's smoke as the landmark from everywhere (it is also the compass). Placeholder colours: ice planes in three tones (3.1), reeds as clusters of thin cylinders with a sway shader, Danes charcoal `#1e1b1f`, King's men blue `#2c4f86`, fen-folk moss green `#5d6b3a` with eel-skin brown cloaks `#4a3a28` |
| Who lives here | fen-folk (Saxon, with a few Danish settler families married in), outlaws at the crossings, a madman in the deep fens, Danish stewards on Holm, traders at Stowmere who sell to both armies |

### 2.2 Map

```
 N  ^          to HROLF'S WINTER CAMP (fen edge, ~1.8 km north; L_danish_winter_camp, SQ15)
    |
    +------------------------------------------------------------------------------------+
    |  DEEP FENS (fog, SQ17)    ~~~~~~~~~~~~~~ GULL REACH (river; Danish supply route) ~~~~ |
    |   ? Raven-Feeder's mound  ~~~  C2 #2 (thaw)            ? HOLM (Danish herb island,  |
    |    . . . . . . .              . . . . . . .                SQ14; old priory garden) |
    |   . . . . .           WIDE MERE (frozen in Ch 11-12)                                 |
    |  THE CROSSINGS F  ======= old causeway =====      ! SWANHOLM (truce fire, Ch 12)    |
    |   (outlaws, SQ13)         \                          (400 m north of Hartsey)       |
    |    ~~ ferry ropes ~~       \   BLACK MERE (thin ice, the drowned wain: task 2)      |
    |                             \    L watch-willow (lookout)                            |
    |   SEDGEHOLT F (fen-folk,      == WITHY LODE == (frozen boats: task 3)  STOWMERE F    |
    |   Mildgyth; eels: task 1)                                        (market, SQ16,     |
    |          ? OTTERSEY (C2 #3)            HARTSEY F (the King's camp)   SQ18; old road) |
    |                                     ^ north landing (to Swanholm)                   |
    +------------------------------------------------------------------------------------+
    F = landing stage (fast travel once found)   ! = critical-path objective   ? = optional
    L = landmark                                   ~ = open water (channels; meres in thaw)
```

### 2.3 Areas

Coordinates are metres from the south-west corner (x east, y north), so designers can block out
distances; travel times in the beat sheets are measured on these numbers.

| Sub-area id | What and where | Size | Landmark | Used in |
|---|---|---|---|---|
| `hartsey_camp` | the King's island camp (x 900, y 250) | 220 × 160 m island | the fowler's hut with the dragon banner nailed over the door; smoke | Ch 11–13, C1, C4 |
| `fens_hartsey_landing` | south landing stage and the north landing (to Swanholm) | 40 × 15 m each | punts drawn up; the brazier | fast travel; Ch 12 |
| `fens_sedgeholt` | Mildgyth's fen-folk village on stilts and hummocks (x 380, y 300) | 150 × 120 m | eel-smoke racks; the little chapel of St Botwine with no bell | Ch 11 beats 3–5, C3, C1 |
| `fens_watch_willow` | a giant pollard willow on a hummock (x 650, y 470) | 20 m tree | the only high point; climb it to see the whole hub | Ch 11 beat 6 (map reveal) |
| `fens_black_mere` | a mere of treacherous ice over springs (x 600, y 650) | 400 × 300 m | bubbles frozen white in the black ice; the wain's shadow under it | Ch 11 task 2 |
| `fens_withy_lode` | a straight dug channel lined with pollard willows (x 450→800, y 420) | 350 × 8 m | twelve punts and two barges frozen in a row | Ch 11 task 3 |
| `fens_wide_mere` | the great mere north of Hartsey | 900 × 400 m | Swanholm's dead alder in the middle distance | Ch 12, C2 #1 |
| `swanholm` | small island in Wide Mere (x 900, y 650) | 40 × 30 m | a dead alder, a fire-ring, swans' feathers frozen into the reeds | Ch 12 |
| `fens_gull_reach` | the river channel along the north edge; the Danish supply route | 1.4 km × 30 m | gulls over the Danish sledge-road on the ice; in the thaw, boats | Ch 11 branch A, C2 #1–2 |
| `fen_crossings` | causeway and ferry ropes in the west (x 150, y 620) | 200 × 120 m | the toll-rope hung with cattle skulls | SQ13 |
| `holm_island` | Danish-held island in the north-east (x 1350, y 1000) | 180 × 140 m | the walled herb garden of a ruined priory cell | SQ14 |
| `stowmere_market` | causeway village where the old road crosses the fen edge (x 1400, y 420) | 160 × 90 m | the market cross with a Danish ring-knot carved on one side and a Christian cross on the other | SQ16, SQ18 |
| `deep_fens` | the north-west: fog, peat-mud, drowned trees (x 250, y 1000) | 400 × 300 m | the Raven-Feeder's mound of bones and feathers | SQ17 |
| `fens_ottersey` | a small mixed village of Saxon and Danish settler families (x 560, y 160) | 90 × 70 m | a Danish boat-shed next to a Saxon well | C2 #3 |
| `danish_winter_camp` | Hrolf's camp at the fen edge (off the hub map, 1.8 km north) | 400 × 250 m | the Corpse-Gull drawn up on rollers; Osric's green tent | SQ15 (and seen from Gull Reach) |

### 2.4 Landing stages, fires and the anti-padding rules

- **Fires.** Every landing stage has a brazier (warm, save point, fast travel). Fen-folk fires burn
  at Sedgeholt and Ottersey. In the frozen state the player can also light a fire anywhere on solid
  ground with the **fire-kit** (Ch 11 beat 3): 10 s to light, lasts 3 minutes. The longest
  critical-path run between fires is about 3 minutes (3.2 shows why warmth never runs out on the
  critical path).
- **Content density.** Following budget 1.2 and 7.3, there is a "fen moment" at least every 60 s
  of travel on the routes between landing stages: a heron lifting, a fowler's net, a frozen Danish
  horse, a body with a letter, a Danish sledge patrol to avoid or ambush, eel-traps, reed-cutters'
  barks, Cudda racing you on skates, a fallen bell-cote, a thin-ice crossing with a choice of line.
  Designers place them on a 200 m grid and the telemetry's "longest stretch with no content" checks
  them (budget 7.1).
- **Signposting.** The war-board in Hartsey's war-tent lists every open side quest and activity
  with its landing stage (budget 7.4: signposting raises take-up). Mildgyth's reed map (the hub map
  UI) marks thin ice by hatching, not only colour.

### 2.5 Hub states: frozen and thaw

| State | When | Traversal | What changes | Content that needs it |
|---|---|---|---|---|
| `fens_frozen` | Ch 11 start to the end of Ch 12 (14 Jan – 26 Feb 884) | meres and lodes frozen: **skates** on black ice, walking on white ice, punts only in the running river channels (Gull Reach, the Crossings' ferry); thin ice over springs | snow on everything; breath steam; Danish sledges on Gull Reach; Warmth drains outdoors (3.2) | Ch 11, Ch 12, C2 #1 (sledge train), C3 #1 (eels under the ice), C4 talks 1–2 |
| `fens_thaw` | after Ch 12 to the march to Whitestone (March – 27 April 884) | ice gone: **punts** everywhere; skates useless; wading only in the shallows; mud (slow) on the islands | fog in the mornings; green shoots; geese; Danish supply **boats** on Gull Reach; Frisian traders back at Stowmere; Warmth drain only when soaked | SQ15, SQ17, SQ18, C2 #2–3, C3 #2 (fowling), C4 talks 3–6 |

SQ13, SQ14, SQ16 and C1 open after Ch 11 and work in **both** states: their arenas are on land
(islands, causeway, market) and only the approach differs (ice or water).

**The thaw transition** plays at the end of Ch 12 (`cs_ch12_return` ends on the chapter card "March
884. The ice goes out." over a shot of black water opening across Wide Mere). Implementation:
unload `L_fens_frozen`, load `L_fens_thaw` behind the card (each layer carries its own NavMesh;
section 11).

### 2.6 Hartsey camp

Hartsey is a low island with an old ring of earthwork, alder and willow, and five fowlers' huts.
In Ch 11 it holds about three hundred men; the camp **grows visibly** with `a3_camp_strength` (3.5).

```
                     north landing (to Swanholm) ^
   +-----------------------------------------------------------------+
   |   prisoner pen       palisade (built only if a3_war_way = burh)  |
   |   (Hogni / Sigtrygg)                                              |
   |        WAR-TENT (war-board, map)      FOWLER'S HUT (the King)    |
   |                                        dragon banner over door   |
   |   campfires (C4)     ~ the ring of earthwork ~      BISHOP'S      |
   |                                                     CHAPEL (tent) |
   |   FORGE (after task 2)   eel-smoke racks (after task 1)           |
   |                                          INFIRMARY (Hereswith;    |
   |   BOAT-YARD (after task 3)                SQ14; Leofrun if saved) |
   |        practice ground (fyrd drill if burh)   your bed (save)     |
   +----------------------- south landing F --------------------------+
```

| Place | Who is there (default) | Use |
|---|---|---|
| Fowler's hut | Eadric; Beornoth at the door | council (Ch 11), evening audiences (C4) |
| War-tent | the war-board (camp strength, open quests), a chalk map | starts Ch 12 ("Wait for Sigtrygg's answer") and Ch 13 ("March out"); both warn before closing content |
| Bishop's chapel (a tent with a cross) | Aethelhard; monks if `a2_saved_wynstan` | Church barks; Mass on Candlemas Eve |
| Infirmary | Abbess Hereswith (respec, healing); Leofrun if `a2_saved_leofrun` | SQ14; wounds; respec (story bible 4.3) |
| Forge, smoke racks, boat-yard | Ecgbald the smith; fen-women; boatwrights | appear after the Ch 11 tasks |
| Prisoner pen | Hogni Salt-Eye (if kept); Sigtrygg (if captive, Ch 12–13) | C4 talks with prisoners |
| Campfires | companions by state (7.10) | C4 |
| Your bed | — | save; rest heals Cracked ribs and Head blow; "Rest until the answer comes" starts Ch 12 |

### 2.7 Who is where in Act III

| Character | Where | Condition |
|---|---|---|
| Eadric | Hartsey | always (if not saved in Ch 10: left arm in a sling all act) |
| Beornoth | Hartsey | always; in your section at Whitestone if `sq_wager_won` or Crown Honoured |
| Wynstan | with you; scriptorium corner of the bishop's tent | until the Ch 13 leave check (A3-6) |
| Bishop Aethelhard, Abbess Hereswith | Hartsey | always |
| Leofrun | Hartsey infirmary | only if `a2_saved_leofrun`; otherwise in Osric's tent at the Danish winter camp (seen in SQ15) |
| Cenwulf | Hartsey | only if `cenwulf_bought` and not `a2_cenwulf_north` |
| Cuthwine | Hartsey, the King's scout captain | only if `ch5_spared_scout` |
| Tosti and Bersi | Hartsey, still the King's hostages | always; Bersi spies if `sq_hostages_ignored` |
| Mildgyth, Cudda | Sedgeholt; Mildgyth comes to Hartsey after Ch 11 if Folk ≥ 10 | always |
| Ecgbald the smith | Hartsey forge | after task 2 |
| Hogni Salt-Eye | Hartsey prisoner pen | if kept in Ch 11 (`a3_foragers_fate` = `kept`) |
| Eydis | Danish winter camp; Hartsey if `sq_eydis_deserted` | — |
| Sigtrygg | his ships at the fen edge; Hartsey pen if `a3_sigtrygg_captive` | — |
| Hrolf, Osric, Arnbjorn, Thorkel Long-Arm, Grim | Danish winter camp | Grim dies in Ch 12 |
| Wulfmaer or Black Ceadda | the Crossings; Hartsey if recruited | SQ13 |
| Thrand the Raven-Feeder | deep fens; Hartsey if recruited | SQ17 |
| Wermund the Moneyer, Wigbert the Frisian, Bard of Holm | Stowmere; Stowmere (thaw); Holm | SQ16; SQ18; SQ14 |

---

## 3. Systems new or changed in Act III

### 3.0 From the original combat document to real-time third person: what changed for Act III

`combat-and-skills.md` was written so it could also serve a 2D or turn-based build. Acts I and II
made the core changes (act1 section 3, act2 3.0). These are the changes for the systems Act III
uses most.

| Area | Original document | Unity Act III version | Why |
|---|---|---|---|
| Huge shield-wall (Whitestone) | phases Deploy, Clash, Break, Rout/Rally; ally events as a list | **three 4.2-minute segments** run by a `BattleDirector` layer over the `ShieldWallDirector`; a checkpoint at each segment start; ally events are Timeline inserts **between** segments 1 and 2 (never during play); the break is open melee with an objective | budget 1.4–1.5: "3 segments × 4.2 min"; no retry over ~3 minutes; cutscenes never interrupt the player's hands in the wall |
| Faction ally events | "up to" five conditions | exactly four event slots per player, each with a positive or negative version (A3-9); the parley is the fifth, played inside segment 2 | equal minutes on every route; low standings show on the field |
| Parley | "a Speech check can make half the Danes leave" | a three-round argument with evidence (3.7) | the player's own proof decides it |
| Champion duel | "Eydis duels Hrolf's champion in your place" | a holmgang-style duel **between the walls** (cloak inside a ring of spears, 3 shields each, first heavy hit or yield); playable as Ulfr or as Eydis (A3-8) | reuses the Act I holmgang rules the player already knows |
| Fen outlaws | "throws mud to blind you, sets traps" | mud throw = 2 s blur and lock-on break (Head-blow visual, no wound); snares are visible on Story and Normal as a disturbed patch of snow | fair in real time |
| Berserkers in a wall | "unblockable charge" | a berserker in the enemy wall **charges through** once per 60 s: Fill the gap or lose 10 Line Strength; Hard adds one | gives the huge battle readable threats |
| Godi | "chants to buff berserkers" | a chanting godi behind the Danish wall raises their morale +2/s; **interrupt** with a throw (G) or a javelin volley (Throw!) | the throw gets a purpose in the wall |
| Cold enemies | — | Danish foragers and sentries in Act III are **Chilled** (stamina regen −20%, 10% slower recovery after a swing) | the enemy suffers the winter too; tells the player the cold matters |
| The ice as a weapon | — | heavy enemies (mail, hirdmen, berserkers) break thin ice; a **kick** near a crack drops an enemy through (out of the fight for 8 s, then Chilled and Soaked) | the guerrilla's best friend; reuses the existing kick-off-a-ledge rule |
| Wounds | list | Act III adds **Frostbitten** (from Warmth 0): stamina max −25 until warmed at a fire; never in a cutscene, never lethal | survival with teeth, not a timer |
| Stealth | visibility, noise, bluff | adds **snow tracks** (3.3) and **reed beds** (crouched in tall reeds = hidden; frozen reeds crackle when you jog: noise ring 6 m) | winter stealth that only the Fens have |

### 3.1 Fen traversal: punt, skates and the ice

**Punt (`PuntController`).** A flat boat poled from the stern. Hold forward to pole (2.5 m/s
cruising, 3.2 m/s with timed strokes on the pulse shown on the pole); steer with the stick; a
companion can pole for you ("auto-pole" in Accessibility). The punt beaches at any landing or
shallow bank; stepping off is a single prompt. Punts can be **ambushed** (Danes on the bank) and can
carry two companions. In the frozen state punts run only in the river channels; in the thaw,
everywhere there is water.

**Bone skates (`SkateController`).** Horse shin-bones lashed under the boots and an iron-shod pole.
Push with the pole (hold to glide). 5 m/s on black ice, 3 m/s on white ice, cannot skate on snow,
mud or land (the skates come off automatically when you step onto ground, 1 s). **Skate-and-talk:**
when a companion skates with you the pace drops to 3 m/s and lines play; Wynstan falls over twice
on the Ch 12 crossing (no failure, one line each).

**Ice states (`IceSurfaceSystem`).**

| Ice | Placeholder look | Who it holds | Rule | NavMesh area (11) |
|---|---|---|---|---|
| **Black ice** | dark glossy plane, white bubble specks | anyone, horses, sledges | skates 5 m/s; sound carries (barks audible at 60 m) | `Ice` |
| **White ice** | matte white plane, snow drifts | men on foot; no horses | walk/jog; skates 3 m/s | `Ice` |
| **Thin ice** | grey plane **with a diagonal hatch pattern** and crack decals | a crouching man in wool; nobody in mail at a run | "sings" (rising crack sound, controller rumble, crack decals spreading, an icon at the screen edge) when overloaded; breaks after 2 s of overload | `ThinIce` (high cost; AI avoids it unless chasing) |
| **Hole** | black water | nobody | falling in: see below | carved out |

Mildgyth's rule, taught in Ch 11 beat 3 and repeated by barks: **"Black ice holds a horse. White
ice holds a man. Grey ice holds nobody. If it sings, run. If it stops singing, pray."**

**Falling through.** On Normal the player surfaces, grabs the edge, and **holds** Interact for 4 s
to haul out (no mashing). He is **Soaked** (Warmth drains six times as fast until he stands at a
fire, or for 90 s). Mail adds 2 s. On the critical path a fall never kills; in combat, enemies
ignore a hauling-out player for the 4 s (attack tokens are withheld). Story difficulty: thin ice
cracks but holds the player once per crossing.

### 3.2 Warmth (`WarmthSystem`)

A survival layer, not a timer. It exists to make fires, furs and shelter matter and to make the
Danes' suffering visible.

| Rule | Value (Normal) |
|---|---|
| Meter | 0–100, shown as the player's breath (steam thickens) and a frost rim on the HUD; numbers only in the stats screen |
| Drain outdoors, frozen state | −1 per 6 s (≈10 min from full to empty); ×2 at night; ×6 when Soaked; ×0.5 in a wolf-pelt mantle or fur cloak; 0 in the thaw unless Soaked |
| Restore | at any fire +20 per second (full in 5 s); hot eel stew at Hartsey or Sedgeholt fills it and halves the drain for 5 minutes (C3 reward) |
| Effects | below 50: stamina regen −20%; below 25: stamina max −25 and bow sway; 0: **Frostbitten** (as 3.0) until warmed |
| Never | never lethal; never runs during dialogue, cutscenes, menus or the Ch 13 battle (it is April) |
| Critical path check | longest critical-path stretch without a fire: Ch 11 beat 6 + task 2 (~3.5 min, Warmth ≈ 65 at the end); Ch 12 crossing and fire (a fire is the scene); Ch 11 night branches start from a fire. The player never needs to stop for warmth on the critical path |
| Settings | **Survival: Full / Light / Off.** Light (default on Skald): drain ×0.5, no Frostbitten. Off: the meter is hidden and has no effect; breath steam stays as atmosphere |

### 3.3 Snow tracks (stealth in the frozen state)

In fresh snow every step leaves a **track**. Guards who cross a fresh track turn Suspicious and
follow it (a "tracking" sub-state between Suspicious and Searching). Tracks fill in after 90 s of
falling snow, or never on a clear night. The player can hide his trail by walking **in existing
ruts** (sledge tracks, paths the guards use), on **wind-scoured ice** (no tracks), in **reed beds**,
or by laying a **false trail** (walk out and back on your own steps: the guard follows it to the
end and loses it). Used in SQ14 (steal path), SQ15, C2 #1 and the Ch 11 informer hunt (in reverse:
the player follows the informer's tracks). Story difficulty: guards ignore tracks older than 30 s.

### 3.4 The guerrilla kit: ambush planning and hit-and-fade (`AmbushPlanner`)

Act III's ordinary fights are never fair. Before an ambush the player sees the ground on a
diorama (Mildgyth's reed map in Ch 11; a sketch in the snow later) and places **prepared tricks**
in marked spots. Then he plays the fight where the tricks go off.

| Trick | Unlocked by | Effect when it fires |
|---|---|---|
| **Ice-cut** (score the ice with an axe) | Ch 11 beat 4 (always) | the first heavy enemy to cross falls through (out for 8 s, then Chilled and Soaked) |
| **Snare-line** | Ch 11 beat 4 (always) | the first two runners fall: 3 s of free hits |
| **Decoy fire** | Ch 11 beat 4 (always) | the group splits: half go to the fire (you fight them in two halves) |
| **Reed-fire** (a fire-arrow into dry reeds) | Ch 11 branch A; C2 | blocks one approach for 60 s and panics fyrd-grade enemies |
| **Hidden bows** | `a3_task_2` arrows, or SQ13 recruited outlaws | 2 bowmen open the fight: the first two enemies hit (−40% health) |
| **Stakes** | `a3_forge` = `spears` or `both` | an approach lane where enemies slow to a walk |

Slots: 2 in Ch 11 (tutorial), 3 later; **+1 slot** if `a3_fen_scouts`. Planning takes about 30 s
and is counted inside the encounter's C minutes (it replaces some of the fight's first-try length:
a planned ambush ends faster). A player who skips planning gets two default tricks placed for him.

**Hit and fade.** Some guerrilla objectives end with a **fade**: once the objective is done
(stores burned, the hurdle-road alight), a Danish horn sounds and the player has 60 s to reach the
reeds or the dark before reinforcements arrive. Reaching cover ends the encounter; being caught
means one more skirmish wave (Normal) and no failure. This is the act's signature rhythm: strike,
vanish, come back another night.

### 3.5 The Fen Kingdom: the camp board (`CampService`)

`a3_camp_strength` (0–8, story bible 6.5) counts what the player has built. It is shown on the
war-board in the war-tent as eight carved pegs, and on the island itself.

| Peg | Earned by | What appears in Hartsey | What it gives at Whitestone |
|---|---|---|---|
| 1 Food | Ch 11 task 1 (eels) | eel-smoke racks, a cook-fire | always earned on the critical path |
| 2 Iron | Ch 11 task 2 (the wain) | Ecgbald's forge | always earned |
| 3 Boats | Ch 11 task 3 (the punts) | the boat-yard | always earned |
| 4 Men | C1 `a3_task_1` (the deserters) | a second ring of tents | +3 Line Strength (as every peg) and +1 man filling gaps |
| 5 Arrows | C1 `a3_task_2` (the fletcher) | arrow-sheaves by the war-tent | unlocks the Hidden bows trick |
| 6 Healing | C1 `a3_task_3` (the infirmary roof) | a thatched infirmary | companions start Whitestone with no wounds |
| 7 Scouts | C1 `a3_task_4` (the beacon willows) | lookout fires on three islands | the Deploy map shows the Danish reserve |
| 8 Heart | C1 `a3_task_5` (the ice-fair bout) | singing at night | +5 Morale at Whitestone |

Every peg adds **+3** to your starting Line Strength at Whitestone (section 6.5). Events can take a
peg away: the camp betrayal burns the boat-yard (`a3_camp_betrayed`: −1, the boats peg is rebuilt
only if Folk later reaches Honoured).

### 3.6 The Whitestone battle layer (`BattleDirector`)

The huge battle runs on top of the shield-wall system already built for Ashby (act1 9.5) and
Brueford (act2 6.6).

| Element | Rule |
|---|---|
| Segments | 3 × 4.2 min first try (× 1.2 retries = 5 min each). Each starts at a checkpoint and has its own phase script (6.6) |
| Meters | Line Strength, Enemy Line Strength, Morale (both), Push Bar (combat doc 2.3). Segment results **carry** into the next segment (a bad segment 1 starts segment 2 lower) but cannot fail the battle |
| Wall breaks | if your Line Strength hits 0, a 30 s open melee follows; survive it and the wall reforms with Line Strength 25. Dying returns to the segment checkpoint |
| Ally events | 4 Timeline inserts of ~45 s between segments 1 and 2 (A3-9; 6.6). They change meters for segment 2 and 3 |
| Parley | inside segment 2 at 2:00 if Army ≥ 10 (3.7); otherwise Hrolf's taunt (D) |
| Champion | between segments 2 and 3: a duel between the walls (6.7) |
| Break | open melee with an objective (the raven banner at the white stone) |
| Rout or rally | segment 3 ends with a chase-or-let-go choice |
| Order of battle | everything the player did in the act sets the numbers (6.5) |

### 3.7 The parley (speech duel)

Three rounds. In each round the player picks one of three arguments; each argument is
**strong**, **fair** or **weak** depending on what he holds (items, flags, skills). Arnbjorn's face
and the Danish line react after each round (shields lowered a hand's width, or raised). **Success:
two strong arguments, or one strong with Army ≥ 40.** The Honeyed Words skill (Two-Tongued tree)
adds a fourth option in round 2. "Read the Room" shows which arguments are strong before choosing.
Failure is not a game state: the battle simply continues with the whole Danish army. Full lines in
6.9.

### 3.8 How faction tiers change Act III

| Tier | Effect in Act III |
|---|---|
| Kin Trusted+ | SQ15 Eydis's Choice opens (after Ch 12); Danish foragers hesitate at "Sigtrygg's son" (one surrenders at once) |
| Kin Hostile− | Danish raiders attack Hartsey once in the thaw (a C2-style defence replaces C2 #3; same minutes); Eydis is cold in every scene |
| Army Trusted+ | **Ch 13 parley**; Norse bluffs +20% (SQ14 trade path, SQ15 pickets) |
| Army Honoured+ | Norse bluffs succeed automatically; the parley needs only one strong argument |
| Army Hostile− | a berserker ambush on one hub route in the thaw (replaces a fen moment); +1 berserker in each Whitestone segment |
| Crown Trusted+ | Beornoth backs your orders in Ch 11 tasks (the "seize" options cost less Folk: −5 instead of −10) |
| Crown Honoured+ | **Ch 13: royal huscarls hold the centre (+20 Line Strength)**; Beornoth in your section; the King names you commander of the fen-levy in the council even if `a2_saved_king` is false |
| Crown Distrusted− | a royal thegn watches you in camp (barks); the King puts you "where I can see you": front rank at the centre at Whitestone (no change in minutes) |
| Church Trusted+ | free healing at the infirmary |
| Church Honoured+ | Hereswith respecs free; **Ch 13: monks carry relics up the hill (+20 Morale, fyrdmen stop fleeing)** |
| Church Distrusted− | monks charge for healing; **Ch 13: fyrdmen waver** (flee at Morale < 40) |
| Folk Trusted+ | fen-folk share stew (Warmth refill) at Sedgeholt; reed-cutters warn of Danish patrols (an icon) |
| Folk Honoured+ | **Ch 11: fen-folk bring food and scouts** (`a3_fen_scouts`, +1 ambush slot); **Ch 13: fen archers ambush the Danish reserve** |
| Folk Distrusted− | prices +20% at Stowmere; fen-folk hide when you pole past |
| Folk Hostile− | **Ch 11: the camp is betrayed once** (`a3_camp_betrayed`); Ch 13: the Danish reserve arrives in segment 3 |
| Any Blood-Enemy | that faction sends extra troops against you at Whitestone (combat doc 2.7): Army/Kin +10 Enemy Line Strength in segment 2; Church: the fyrd in your section flees at Morale < 50; Folk: the fen guides refuse the night march (no Fen path tactic) |

**The Kinslayer stays reachable.** The ending needs Folk ≤ −40 (story bible 7.2). Act III offers
enough Folk losses for a player who chooses them: seizing eels (−10) and boats (−10) in Ch 11, a
wrong accusation (−10), killing surrendered foragers (−3), destroying the outlaws (SQ13 −15),
taking over the false coin (SQ16 −10), recruiting the Raven-Feeder (−5) and chasing the rout at
Whitestone (−3).

---

## 4. Chapter 11: The Fen Kingdom

### 4.1 Header

| Item | Value |
|---|---|
| Chapter | 11: **The Fen Kingdom** |
| Year and season | 14 January – 1 February 884 (Candlemas Eve); deep winter, the meres frozen hard; days pass between tasks on short cards ("The fourth day of the Fen Kingdom") |
| Location ids | `fens`, `hartsey_camp`, `fens_hartsey_landing`, `fens_sedgeholt`, `fens_watch_willow`, `fens_black_mere`, `fens_withy_lode`, `fens_gull_reach` (branch A) |
| Unity scenes | `L_fens` + `L_fens_frozen` (whole chapter) |
| Critical-path target | **30 min** (E 8, C 6, D 7, K 3, I 6) |
| Optional target | none inside the chapter; the hub opens at its end (61 min of content, 39 typical; section 7) |
| Intensity | 2 (calm, building) |
| Playable character | `ulfr` (shown name by the Name band); companions: Wynstan always; Leofrun (if saved) and Beornoth in beat 1; Mildgyth and Cudda from beat 3 |
| Checkpoints | CP11.1 Hartsey landing (after beat 1), CP11.2 Sedgeholt (before beat 4), CP11.3 Black Mere (task 2), CP11.4 Withy Lode (task 3), CP11.5 start of beat 10 (each branch has its own internal checkpoint) |

### 4.2 Player goals and story purpose

| | |
|---|---|
| **Player goals** | Get the King's party to safety; win the fen-folk's help; feed, arm and float a few hundred men; survive the first Danish probe; find out whether the fens will hide you or sell you. Then ask the King's leave to meet Sigtrygg. |
| **Story purpose** | The low point of the war becomes a beginning. The hero is given the "kingdom" nobody wants (eels, a door and a bishop) and makes it real with his own hands, by asking and listening as much as by fighting. The Folk faction, hidden all game, is suddenly the one that matters: the fen-folk decide whether you live. Underneath, the question of Sigtrygg grows: Osric's pennies are in Danish purses, Hrolf's men are near, and Sigtrygg's ships are somewhere at the fen edge. |
| **What the player learns** | Punting, skating and reading the ice; Warmth; the ambush kit (place tricks, then fight where they fire); the camp board and how building now pays off at Whitestone; that the Folk tier has teeth. |

### 4.3 Level layout

The chapter uses the hub itself (section 2), walked in a fixed order with the rest of the hub
fenced off by story (Mildgyth: "Don't go north of the willow. Not yet. Not without me.").

| # | Area | Size | Landmarks | Routes | Use |
|---|---|---|---|---|---|
| 1 | The south channel to Hartsey | 300 m of open river channel, 8–15 m wide between reed walls | a frozen Danish horse in the ice; a fen-child (Cudda) watching from the reeds, who vanishes | main: the channel; no alternate (it is a river) | beat 1 |
| 2 | Hartsey | 220 × 160 m (2.6) | the fowler's hut with the dragon banner | — | beat 2; beat 10 |
| 3 | Hartsey to Sedgeholt | 150 m by punt, then 250 m of white ice | the first thin-ice patch (a safe lesson: it sings, it does not break) | main: the marked line of willow-wands Mildgyth's people set; alternate: the reed edge (slower, warmer: out of the wind) | beat 3 |
| 4 | Sedgeholt | 150 × 120 m | stilt-huts, the eel-stores (a hut on piles over the ice), St Botwine's chapel with an empty bell-cote | the eel-stores have three approaches across the ice (north, east, the reed bed) | beats 4–5 |
| 5 | Sedgeholt to Black Mere, via the watch-willow | 450 m on skates over Wide Mere's southern arm | the watch-willow (climbable 20 m: map reveal) | main: black ice (fast); alternate: white ice along the shore (slower, safer); secret: a spring-hole run that saves 20 s if you can read it | beat 6 |
| 6 | Black Mere | 400 × 300 m | the wain's shadow under the ice; frozen bubble-lines | the safe ice is a ring around grey ice over the springs | beat 7 |
| 7 | Withy Lode | 350 × 8 m channel + the boat-pool 60 × 40 m | twelve punts and two barges frozen in a row; pollard willows | — | beats 8–9 |
| 8 | Beat 10 branch spaces | A: Gull Reach hurdle-road (200 × 60 m); B1: the informer's meeting place at the north edge of Wide Mere (80 × 60 m); B2 and C: Hartsey at night | as in 4.5 | | beat 10 |

```
   CHAPTER 11 ROUTE (frozen)                                      Gull Reach (branch A) ->  X
                                                                         ^
        BLACK MERE   C3 (task 2: wain under the ice)  X                  |  hurdle-road
          (grey ice ring over the springs)                               |
               ^   L watch-willow (climb: map)                          (B1 meeting place) X
               |  /                                                       ^
   SEDGEHOLT C2 ----- black ice ---------- WITHY LODE  C4 (task 3: boats) X  |
    E foragers (beat 4) X   (task 1: eels) X                                 |
          ^                                                                  |
          |  willow-wand line (main)    reed edge (A)                         |
   HARTSEY  C1  ! council       <---------------------------- beat 10 returns here (B2, C: the night raid)
          ^
          |  south channel (punt), Cudda in the reeds ?
          P
```

### 4.4 Beat sheet

Beats are listed in play order. The budget's six beats map as: budget 1 = beat 1; budget 2 =
beat 2; budget 3 = beats 3, 6, 8; budget 4 = beat 4; budget 5 = beats 5, 7, 9; budget 6 = beat 10.

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | Flight into the frozen fens | K 1, E 2 | 3 | `cs_ch11_reeds`; then the player takes the punt-pole for the last leg to Hartsey: skim-ice cracking at the bow; walk-and-talk (`dlg_ch11_punt`); three fen moments (the frozen horse, a heron, Cudda in the reeds) | CutscenePlayer, PuntController, DialogueRunner (walk-and-talk) | cutscene 60 s; 300 m at 2.5 m/s = 2 min; ~100 words of talk inside the E minutes |
| 2 | Hartsey and the council | K 1, D 3 | 4 | `cs_ch11_hartsey` (the camp; the King steps ashore); `dlg_ch11_council` in the fowler's hut: Eadric's "kingdom", Mildgyth walks in, the **key choice "How do we fight this winter?"** (`a3_war_way`); then one companion scene by priority (`dlg_ch11_leofrun` with the **key choice** to tell her about Osric, or another; 4.8) | CutscenePlayer, DialogueRunner | cutscene 60 s; ~240 spoken words = 1.8 min with acting; 1 ordinary (10 s) + 2 key choices (60 s) = 1.2 min; total 3 |
| 3 | To Sedgeholt: skates and the ice | E 1.5 | 1.5 | pole 150 m to the ice edge; Mildgyth gives bone skates ("Shin-bones of a horse. Don't ask whose.") and a fire-kit; the ice rule; a thin-ice patch sings under you | PuntController, SkateController, IceSurfaceSystem, WarmthSystem (tutorial prompt), walk-and-talk | 150 m punt 1 min; 250 m skating with a lesson stop = 30 s; ~75 words of Mildgyth inside the E minutes |
| 4 | The foragers at the eel-stores | C 4 | 4 | Danish foragers (Hogni Salt-Eye and 8 men) come across the ice for Sedgeholt's eel-stores. Mildgyth's reed map: **place 2 tricks** (ice-cut, snare-line, decoy fire); fight 2 waves; the survivors yield; ordinary choice: their fate (`a3_foragers_fate`) | AmbushPlanner (tutorial), CombatDirector, IceSurfaceSystem | planning ~30 s; large skirmish 3.2 min first try (incl. planning) × 1.25 = 4.0; the fate choice (10 s) falls inside the rounding |
| 5 | Task 1: eels under the ice | I 2, D 0.5 | 2.5 | with Mildgyth: read the ice for where eels lie (steam over springs, eel-holes in the mud seen through black ice), cut 3 holes, set the traps; then pay for the eel-rights (choice, `a3_eel_payment`) | InvestigationBoard (place cards: steam, current, depth), InteractionSystem | 3 reading puzzles × 40 s = 2 min; ~40 words + 1 ordinary choice = 0.5 |
| 6 | Across the mere; the watch-willow | E 1.5 | 1.5 | skate 450 m to Black Mere; climb the watch-willow: the whole fen and the Danish smoke at the north edge (map reveal; the hub's landing stages appear as "unfound") | SkateController, TraversalController (climb), JournalService (map) | 400 m at 5 m/s ≈ 1.3 min + climb and view 20 s = 1.5 |
| 7 | Task 2: the drowned wain | I 2, D 0.5 | 2.5 | a Danish loot-wain went through the ice in the autumn. Sound the ice with the pole (hollow / solid) to find it; cut where the ice is thick enough to stand on; rig Ecgbald's tripod and rope at the right anchor. In it: Danish weapons and a church bell. Choice: melt the bell or return it; spears or axes (`a3_bell_*`, `a3_forge`) | IceSurfaceSystem (sounding), InteractionSystem, InvestigationBoard | 3 steps × 40 s = 2 min; ~40 words + 1 ordinary choice = 0.5 |
| 8 | Black Mere to Withy Lode | E 1 | 1 | 300 m on white ice along the shore; Cudda races you and shows the safe line; a Danish sledge track (seed for beat 10 and C2) | SkateController | 300 m at ~3–5 m/s with the race ≈ 1 min |
| 9 | Task 3: the frozen boats | I 2, D 1 | 3 | twelve punts and two barges are frozen in the lode. Cut a channel to the open river with the ice-axe: barges need 3 m; cutting the wrong ice strands boats or the player (a route puzzle on a 6 × 4 grid). Then decide how the King gets them (`a3_boats_how`) | InvestigationBoard (route puzzle), IceSurfaceSystem | puzzle 2 min; ~60 words + 1 key choice (30 s) = 1 |
| 10 | Candlemas Eve: the Folk decides | E 2, C 2, D 2, K 1 (weighted) | 7 | by Folk tier: **A** the fen-folk scout for you and you burn Hrolf's hurdle-road; **B** an informer is selling your fires (find him; a wrong accusation lets the attack happen); **C** the camp is betrayed and attacked at night. All branches end at Hartsey with the truce request (`dlg_ch11_truce_request`) and the hub opens | AmbushPlanner, CombatDirector, InvestigationBoard (B), CutscenePlayer, DialogueRunner | each branch is 7 min; weighted mix in 4.5 |
| | **Total** | **E 8, C 6, D 7, K 3, I 6** | **30** | | | |

### 4.5 Beat 10 in detail: the Folk decides

Mildgyth's people have been watching the King's camp for two weeks. On Candlemas Eve they decide
what it is worth. The branch is chosen by **Folk at the start of beat 10**:

| Branch | Condition | Expected share | E | C | D | K | Min |
|---|---|---|---|---|---|---|---|
| **A. The scouts** (`a3_fen_scouts`) | Folk ≥ 40 (Honoured) | 30% | 2 | 2 | 2 | 1 | 7 |
| **B1. The informer caught** (`a3_informer_caught`) | Folk −39 to 39, right accusation | 40% | 2 | 2 | 2 | 1 | 7 |
| **B2. The wrong man** (`a3_camp_betrayed`, `a3_wrong_accused`) | Folk −39 to 39, wrong accusation | 15% | 1 | 3 | 2 | 1 | 7 |
| **C. Betrayed** (`a3_camp_betrayed`) | Folk ≤ −40 (Hostile) | 15% | 1.5 | 3 | 1.5 | 1 | 7 |
| **Weighted (exact)** | | 100% | 1.78 | 2.30 | 1.93 | 1.00 | 7.00 |
| **Budget row (rounded)** | | | **2** | **2** | **2** | **1** | **7** |

The camp is attacked for **30% of players** (B2 + C). The budget assumed ~40%; the difference is
0.1 minutes of combat in the weighted row and does not change the chapter total.

**A. The scouts: burn the hurdle-road** (7 min)

| Step | Type | Min | What happens | Assumptions |
|---|---|---|---|---|
| A1 | D 0.5 | 0.5 | At the Candlemas Eve fire Mildgyth brings Cudda: the Danes are laying a road of wattle hurdles across the ice of Gull Reach to reach Hartsey in force. `a3_fen_scouts` is set; +1 ambush slot for the act | ~60 words |
| A2 | E 1.5 | 1.5 | Night skate north with Cudda and four fen-men, no torches; follow the scouts' willow-wands; the fade route is shown on the way in | 450 m at 5 m/s with two stops ≈ 1.5 |
| A3 | C 2 | 2 | Plan (3 tricks: reed-fire is offered here for the first time); hit the hurdle-road's guards (5 Danes), fire the pitch-soaked hurdles, then **fade**: 60 s to reach the reeds before the horn brings a second group | skirmish 1.6 × 1.25 = 2 (planning and fade inside) |
| A4 | K 1 | 1 | `cs_ch11_hurdle_fire`: the road burning across the ice, the Danes on the far bank watching it, Cudda laughing | 60 s |
| A5 | E 0.5, D 1.5 | 2 | skate home along the fade route; at Hartsey: **if `sq_hostages_ignored`**, the scouts have caught Bersi signalling with a lantern (ordinary choice: send him back to the Danes, keep him under guard, or have him flogged); then `dlg_ch11_truce_request` | 150 m home ≈ 0.5; ~150 words + choices |

**B. The informer** (7 min). Mildgyth, at the fire: "Somebody's selling your fires. Eel-baskets
come back from Stowmere with Danish silver in them." The informer is **Bersi** if
`sq_hostages_ignored`, otherwise **Beonna the eel-man**.

| Step | Type | Min | What happens | Assumptions |
|---|---|---|---|---|
| B-1 | D 0.5 | 0.5 | Mildgyth's warning; the clue that starts it: an eel-basket with **a silver penny of Osric's new striking** in it (Ch 7 callback: `pro_took_osric_penny` adds the thought "Uncle's pennies. He gave me one once.") | ~60 words |
| B-2 | D 1 | 1 | Question three people (each ~25 s, one Ask or Press): **Beonna** (or Bersi), **Wilburh the reed-cutter** (sharp-tongued, hates Danes, out at night cutting reeds: looks guilty, is not), **Ceolwine** (a deserter from the Cyneburh fyrd, owes money: looks guilty, is not). Cards: the penny, a fresh skate-track heading north at dusk, Beonna's eel-tally (he sold more eels than he caught), Wilburh's reed-bundles (cut at night because the ice is safest then), Ceolwine's debt. **Accusation** (key, 30 s): name the informer and back it with up to two cards | 3 × 25 s + accusation 30 s ≈ 1.75; the rest in rounding (some of it is I-board time counted as D because it happens inside the dialogue camera) |
| **B1** | E 2, C 2, K 1, D 0.5 | 5.5 | **Right accusation.** He has already gone. Follow his skate-tracks north across Wide Mere by lantern-light (snow tracks in reverse, 3.3; he laid one false trail) to the meeting place at the north shore; three Danes are waiting with a sack of barley. Fight (3 Danes + the informer, who runs: tackle him). `cs_ch11_informer`: his face in the lantern; why he did it (Beonna: "They took my boy in the autumn. They said they'd give him back." / Bersi: (N) "You left me with Heahmund. Hrolf never left me with anyone."). Ordinary choice: his fate. Back at Hartsey: `dlg_ch11_truce_request` | tracking 500 m at walking-skate pace with 2 track-reading stops = 2; skirmish 1.6 × 1.25 = 2; cutscene 60 s; ~60 words + choice |
| **B2** | E 1, C 3, K 1, D 0.5 | 5.5 | **Wrong accusation** (`a3_wrong_accused`, `Folk −10`). The accused is held; you search the wrong place (Wilburh's reed-hut / Ceolwine's bench); a horn from Hartsey's north landing. `cs_ch11_night_raid`: the real informer's lantern swinging three times on the ice (Haldwick's trick again); Danes on skates. Race back and defend the camp (as branch C, slightly smaller); afterwards the real informer is found among the dead or gone. `a3_camp_betrayed`. `dlg_ch11_truce_request` | search and run back ≈ 1; defence 2.4 × 1.25 = 3; cutscene 60 s; ~60 words |

**C. Betrayed** (7 min). Folk Hostile: nobody warns you.

| Step | Type | Min | What happens | Assumptions |
|---|---|---|---|---|
| C1 | K 1 | 1 | `cs_ch11_night_raid` (the lantern three times, the skaters, fire-arrows into the boat-yard) | 60 s |
| C2 | C 3 | 3 | **Defend Hartsey** (`enc_ch11_night_raid`): two waves come over the north landing and the reed edge; protect the boat-yard (the boats peg) and the King's hut; companions fight | large skirmish 2.4 min first try (the camp's defenders take part) × 1.25 = 3 |
| C3 | E 1.5 | 1.5 | the morning: walk the burned landing with Beornoth; what was lost; Mildgyth's people have left Sedgeholt's nearest huts | walk-and-talk ≈ 1.5 |
| C4 | D 1.5 | 1.5 | Eadric: "Someone in this marsh sold us for barley. Find out how to make them stop wanting to." (Folk advice); `dlg_ch11_truce_request` | ~150 words + 1 ordinary choice |

`a3_camp_betrayed` removes the **boats** peg (the boat-yard burned) until Folk reaches Honoured
(Mildgyth's people rebuild it); and at Whitestone the fen guides do not offer the Fen path tactic
unless Folk has since reached Trusted.

### 4.6 Encounters

| Encounter | Enemies | Arena notes | Warrior tuning | Scaling | Faction and choice effects |
|---|---|---|---|---|---|
| `enc_ch11_foragers` (beat 4) | **Hogni Salt-Eye** (`hogni_salt_eye`, raider moveset with a long-handled axe) + wave 1: 4 `raider` (Chilled foragers), 1 `danish_bowman`; wave 2: 2 `raider`, 1 `hirdman` (mail: breaks thin ice) | the eel-stores hut on piles over the ice; three approaches; a ring of thin ice round the piles (springs); Mildgyth and two fen-men with eel-spears help (one attacker each) | 2 attacker tokens; enemies Chilled (3.0); the ice-cut trick drops the hirdman if he takes the north approach (he does unless the decoy pulls him) | Skald: one wave of 5, no bowman; Berserker: +1 raider per wave, the bowman shoots fire-arrows at the hut | Kin ≥ 10: one forager yields at once ("Sigtrygg's son?"); Army ≤ −40: Hogni will not yield (fights to the death; the fate choice then covers only his men) |
| A: `enc_ch11_hurdle_road` | 4 `raider`, 1 `hirdman` on the hurdles; second group (fade) 4 `raider` on skates | the hurdle-road: a 4 m wide wattle path across 200 m of ice, braziers every 40 m; thin ice either side | skirmish 1.6 min; the reed-fire trick blocks the east bank; fade timer 60 s | Skald: fade 90 s; Berserker: fade 45 s, the second group has a bowman | `a3_war_way` = `raid`: one extra fen-man fights with you |
| B1: `enc_ch11_informer` | 3 `raider` (one with a lantern), the informer (non-combatant; runs) | 80 × 60 m of black ice and a hummock with a dead willow | skirmish 1.6 min; the informer must be tackled within 20 s or he reaches the reeds (then the three Danes are the whole fight and he is found frozen in the morning; same flags) | Skald: 2 raiders; Berserker: + 1 hirdman | if `a3_war_way` = `fen`, Cudda follows you and throws stones (stuns one Dane) |
| B2 and C: `enc_ch11_night_raid` | wave 1: 5 `raider` on skates from the north landing; wave 2: 3 `raider` + 1 `berserker` from the reed edge (C only; B2 has wave 2 without the berserker) | Hartsey's north half at night; fires; the boat-yard (protect: if 3+ boats burn the boats peg is lost; it is lost on this branch anyway, so the objective only changes a bark and the morning walk) | large skirmish 2.4 min with 6 camp defenders helping | Skald: wave 2 removed; Berserker: + 1 bowman on the ice shooting fire-arrows | `a3_war_way` = `burh`: the palisade exists; wave 1 must come through one gate (easier: 2 tokens at the gate only); Crown ≥ 40: 4 royal huscarls join |

### 4.7 Choices

| Where | Options | Immediate effects | Long-term consequences |
|---|---|---|---|
| Beat 2: answer Mildgyth (ordinary) | "Because the Danes will take the barley back. And the girls. And you." / "Because I'm asking. Not the King. Me." / (Norse, to Beornoth) "She'd sell us for less." | `Folk +3` / `Folk +5` if Folk ≥ 10, else `Folk +2` / `Folk −3` (Mildgyth: "I don't speak Danish, but I know what it sounds like when a man insults me.") | Mildgyth's first lines in beat 3 |
| **Beat 2: "How do we fight this winter?" (key)** | **Like Danes**: raid, burn, never stand still / **Like Saxons**: dig in, build a burh in the marsh, drill every man / **Like the fen-folk**: let them teach us | `a3_war_way` = `raid`: `Name −1`, `Army +2` / `burh`: `Name +1`, `Crown +5` / `fen`: `Folk +5` | Hartsey's look (raid: war-paint and drying fire-arrows; burh: a palisade and the drill ground; fen: stilt-platforms and eel-racks); which C1/C2 content the war-board lists first; Whitestone: raid = Enemy Line Strength −6; burh = your Line Strength +6 and fyrd Morale +10; fen = the Fen path tactic. C4 Eadric talk quotes it |
| **Beat 2: tell Leofrun (key; only if `a2_saved_leofrun`)** | "He opened the gate at Haldwick, sixteen years ago, for silver. He did it again at Cyneburh." / "Not here. When we're warm, I'll tell you everything." / "He saved himself. It's all he's ever done." | truth: `a3_told_leofrun_truth`; if `bond.leofrun` ≥ 3 or `sq_letters_told_truth` she believes at once (`bond.leofrun +1`), else she does not yet (`bond.leofrun −1`) / later: nothing now; C4 offers the truth again / half-truth: `bond.leofrun −1` | `a3_leofrun_went` vs `a3_leofrun_taken` at Whitestone (A3-13); Ch 15 derives `a4_leofrun_knows_truth` |
| Beat 4: the foragers' fate (ordinary) | "Go home. Tell Hrolf the fens bite." / "Keep Hogni. He knows their camp." / kill them | `spared`: `Folk +2`, `Army −2` / `kept`: `Crown +3`; Hogni to the prisoner pen / `killed`: `Army +3`, `Folk −3` (Mildgyth sees) | Ch 11 truce messenger (a spared forager can carry it); C4 talk with Hogni; Whitestone: if spared, one of them in the Danish wall lowers his spear once ("You let me walk home") |
| Beat 5: the eel-rights (ordinary) | pay from your own purse (20 silver) / promise in the King's name that no fen-man will be pressed into the fyrd / take them by the King's right | `a3_eel_payment` = `silver`: `Folk +5` / `promise`: `Folk +10`, `Crown −5` / `seized`: `Crown +5`, `Folk −10` (−5 if Crown ≥ 10: Beornoth's men are polite about it) | `promise`: Whitestone, fen-men fight as volunteers (+5 Morale); C3 Mildgyth's stories open only if not `seized` |
| Beat 7: the bell of St Botwine (ordinary) | melt it with the iron / return it to Sedgeholt's empty bell-cote; then spears or axes (if returned) | `melted`: `Church −10`, `Army +2`, `a3_forge` = `both` / `returned`: `Church +10`, `Folk +3`, `a3_forge` = `spears` (Thegn) or `axes` (Wolf) | Whitestone: spears = the Stakes trick and +15% Brace in segment 1; axes = Hook lasts +0.5 s in segment 3 and the break; both = both. If returned, the bell rings from Sedgeholt as the army marches out (`cs_ch13_march`, +5 Morale) |
| **Beat 9: the boats (key)** | pay the owners (40 silver) / borrow them on your oath to bring every boat back / seize them for the King | `a3_boats_how` = `paid`: `Folk +5` / `oath`: `Folk +10`, the oath is remembered / `seized`: `Crown +5`, `Folk −10` (−5 if Crown ≥ 10) | `oath`: after Whitestone, the boats return (a line in `cs_ch13_victory`) and Folk +5 then; `seized`: Whitestone night march, fen-men refuse to pole for you (the march takes the long way; a bark) |
| Beat 10 A: Bersi (only if `sq_hostages_ignored`) | send him back to the Danes / keep him under guard / have him flogged | back: `Kin +2`; guard: none; flogged: `Army −5`, `Church −3` | Bersi at Whitestone (back: he carries water in the Danish line and is not seen again; guard: C4 talk; flogged: Tosti will not speak to you) |
| Beat 10 B: the accusation (key) | name Beonna / Bersi (the informer), Wilburh, or Ceolwine | right: `a3_informer_caught`, `Folk +5` / wrong: `a3_wrong_accused`, `Folk −10` | wrong: the camp is attacked (B2); Wilburh or Ceolwine bears a grudge (C4) |
| Beat 10 B1: the informer's fate (ordinary) | hand him to the King / let Mildgyth judge him (fen law: he is sent out of the fens) / kill him on the ice | King: `Crown +5`; Mildgyth: `Folk +5`; kill: `Army +2`, `Folk −5` (Bersi: `Kin −5`, `Army +0`) | C4 lines |
| Beat 10: the truce request (ordinary) | "He has twenty ships. I want to know which way they'll face." / "He owes me an answer. I've waited sixteen years." / "I need to know." | none; sets `a3_truce_requested` (and the messenger, below) | Ch 12 |

**The truce messenger** (set at the truce request, `a3_truce_messenger`), first match wins:
`sq_hostages_protected` → **Tosti** (the Danes trust a hostage boy; `Kin +2`); `a3_foragers_fate` =
`spared` → **a spared forager** who comes back across the ice with a fishing line as a white flag;
`a3_foragers_fate` = `kept` → **Hogni**, released on his word (`Army +2`); otherwise a **fen
punt-woman** paid 15 silver (or free if Folk ≥ 40). The messenger appears in Ch 12 beat 1 and C4.

### 4.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch11_punt` | Wynstan, Beornoth, Leofrun (if saved) or Eadric (if saved and not Leofrun), PLAYER | 8 | 0 | walk-and-talk on the punt; lines below |
| `dlg_ch11_council` | Eadric, Aethelhard, Beornoth, Mildgyth, PLAYER | 16 | 1 ordinary, 1 key | key lines below |
| `dlg_ch11_leofrun` | Leofrun, PLAYER | 6 | 1 key | only if `a2_saved_leofrun`; lines below |
| `dlg_ch11_camp_face` | one of: Cenwulf (if present), Cuthwine (if spared), Tosti (if protected), Bersi (if ignored), Wynstan | 5 | 0–1 | replaces `dlg_ch11_leofrun` when she is not at Hartsey (same minutes); priority in that order |
| `dlg_ch11_skates` | Mildgyth, PLAYER | 6 (walk-and-talk) | 0 | beat 3; Mildgyth's grievance and the ice rule |
| `bark_ch11_foragers` | Hogni, foragers, Mildgyth, PLAYER | 12 barks | 1 ordinary | the cold Danes; lines below |
| `dlg_ch11_eels` | Mildgyth, PLAYER | 4 | 1 ordinary | task 1 |
| `dlg_ch11_wain` | Ecgbald (via Wynstan's message), Wynstan, PLAYER | 4 | 1 ordinary | task 2 |
| `dlg_ch11_boats` | Mildgyth, a boatwright, Beornoth, PLAYER | 6 | 1 key | task 3 |
| `dlg_ch11_scouts` | Mildgyth, Cudda, PLAYER | 5 | 0–1 | branch A |
| `dlg_ch11_informer` | Mildgyth, Beonna or Bersi, Wilburh, Ceolwine, PLAYER | 10 | 1 key, 1 ordinary | branch B |
| `dlg_ch11_betrayed` | Beornoth, Eadric, PLAYER | 6 | 1 ordinary | branch C |
| `dlg_ch11_truce_request` | Eadric, PLAYER (Wynstan present) | 6 | 1 ordinary | all branches; lines below |

**Key lines.** New scenes, written in full at their turning points. Lines in other scenes are
written to the line targets above by the same voice rules (Eadric dry and quiet; Mildgyth flat;
Beornoth loud; Wynstan quick).

**`dlg_ch11_punt`** (walk-and-talk, ~100 words)

> **WYNSTAN:** Twelve days of reeds. I used to think the psalmist exaggerated about the waters
> coming in unto his soul.
> **BEORNOTH:** Pole on the left, monk. The left. Your *other* left.
> `{IF a2_saved_leofrun}` **LEOFRUN:** *(very quiet, watching the reeds)* He took the boats. Uncle
> took the boats and left the gate open, and he looked at me across the yard and got into the
> boat. *(she stops)* Ask me later. Not on the water.
> `{IF a2_saved_king AND NOT a2_saved_leofrun}` **EADRIC** *(from the next punt)*: You pole like a
> Dane. Good. We may need that.
> *(Cudda in the reeds: a small face, then nothing.)* **WYNSTAN:** Did that bush just look at us?

**`dlg_ch11_council`** (the fowler's hut; a reed map scratched on a door across two trestles;
~170 words on the critical path)

> **EADRIC:** My kingdom. *(a gesture at the hut)* Eleven eels, a door, and the Bishop of... where
> are you bishop of now, Aethelhard?
> **AETHELHARD:** Of wherever God's people are, lord.
> **EADRIC:** Then you're bishop of a great many cold feet. *(to the PLAYER)* Three hundred men. Two
> hundred can fight, and another hundred think they can. Hrolf has three thousand at the fen edge,
> and Osric's silver to feed them. Every burh from here to the sea thinks I'm dead. I'd like to
> disappoint them.
> `{IF a2_saved_king}` **EADRIC:** You carried me out of a burning hall. Kings aren't supposed to
> say that aloud, so you'll have to pretend you didn't hear it.
> `{IF NOT a2_saved_king}` **EADRIC:** *(the sling)* You went elsewhere on Twelfth Night. I lived
> anyway. We'll both have to manage.
> **BEORNOTH:** The Danes can't follow us in here. Not while the ice is bad.
> **MILDGYTH:** *(in the doorway; nobody heard her come)* Ice is good. Best in nine winters. They
> can walk in any night they like. They just don't know the way.
> **EADRIC:** And you are?
> **MILDGYTH:** Mildgyth. You're on my island, burning my alder. Your men took four of my
> eel-baskets this morning, so I came to see what sort of king eats other people's eels. Tell me
> why I shouldn't sell your fires to the Danes for a sack of barley.
> `▶ ordinary choice (answer Mildgyth; 4.7)`
> **MILDGYTH:** Words. Fen-folk eat eels, not words. Come to Sedgeholt at first light. Bring
> something sharp. *(she goes)*
> **EADRIC:** I like her. I'd like her better on our side. *(to the PLAYER)* You've been a Dane. Lately
> you've been something like a Saxon. So tell me: how do we fight this winter?
> `▶ KEY CHOICE: a3_war_way`
> 1. **"Like Danes. Raid their stores, burn their boats, never stand still long enough to be hit."**
>    **EADRIC:** A Danish answer. Honest, at least.
> 2. **"Like Saxons. Dig in. A burh in the marsh, and every man drilled until he can hold a wall."**
>    **EADRIC:** Spoken like my grandfather. He built a burh on every hill he could find.
> 3. **"Like the fen-folk. They've outlived both our peoples in here. Let them teach us."**
>    **EADRIC:** Taking lessons from eel-wives. **WYNSTAN** *(writing)*: It's already in the book.
> **EADRIC:** Then it's yours. The fen-levy, the boats, the eels, the whole wet kingdom. Beornoth,
> give him what he asks for. Bishop, pray for the ice. Either way.

**`dlg_ch11_leofrun`** (outside the hut, snow; she turns the carved wooden dog on its cord)

> **LEOFRUN:** He looked straight at me. Across the yard, with the roof coming down. Then he got
> into the boat. Why would he do that? *(she looks up)* You know something. You always look at me as
> if you know something.
> `{IF sq_letters_told_truth}` **LEOFRUN:** You told me in Cyneburh, and I called you a liar. Tell
> me again. I'll listen this time. *(the flag is set; the choice below becomes how you tell her)*
> `▶ KEY CHOICE`
> 1. **"He opened the gate at Haldwick. Sixteen years ago. For silver. He did it again at
>    Cyneburh."**
>    `{IF bond.leofrun ≥ 3 OR sq_letters_told_truth}` **LEOFRUN:** *(a long breath, white in the
>    cold)* I know. I think I've known since the white dog.
>    `{ELSE}` **LEOFRUN:** You're lying. Or you're wrong. Or... *(she walks away into the snow, and
>    stops, and does not turn round)*
> 2. **"Not here. When we're warm and safe I'll tell you everything."**
>    **LEOFRUN:** Nobody is warm in here. Nobody is safe. But all right.
> 3. **"He saved himself. That's all he's ever done."**
>    **LEOFRUN:** That isn't an answer. It's a door with the bar across it.

**`dlg_ch11_skates`** (walk-and-talk, Mildgyth; ~75 words inside beat 3's E)

> **MILDGYTH:** *(holding out two shin-bones with thongs)* Horse. Don't ask whose. *(beat)* The Danes
> came through Sedgeholt in the autumn and took our grain and two girls. Your King's reeves came the
> summer before and took our grain and two boys for the fyrd. From a punt I can't tell the
> difference. *(she pushes off; she skates like breathing)* Black ice holds a horse. White ice holds
> a man. Grey ice holds nobody. If it sings, run. If it stops singing, pray.

**`bark_ch11_foragers`** (selected)

> **HOGNI (N):** Eels! Odin's teeth, they eat *snakes* here.
> **FORAGER (N):** My feet died on Tuesday. I'm only walking on them out of habit.
> **FORAGER (N), seeing the PLAYER:** That's no fen-rat. That's... `{IF Kin ≥ 10}` Sigtrygg's boy?
> *(he lowers his axe)* I'm not fighting Sigtrygg's boy for a basket of snakes.
> **HOGNI (N), yielding, holding up his hands:** I've two fingers left that can feel anything. Take
> them or leave me them.
> **MILDGYTH** *(after, to the PLAYER, flat)*: You talk to them in their own tongue. *(beat)* Useful.

**`dlg_ch11_truce_request`** (Eadric's hut, all branches; ~110 words)

> **PLAYER:** I want to speak to Sigtrygg. Under a truce.
> **EADRIC:** Your Danish father. Who is camped with the man who wants us all dead.
> `▶ ordinary choice (4.7)`
> **EADRIC:** *(he looks at the PLAYER for a long moment, the way he looks at a letter)* Go. Take the
> monk. He's the only man in this camp nobody could accuse of plotting with Danes. *(beat)* And if
> he asks you to come home, remember which of us has the eels.
> **WYNSTAN:** I'm honoured. I think.

### 4.9 Cutscenes

| Id | Length | Type | Shot outline |
|---|---|---|---|
| `cs_ch11_reeds` | 60 s | Timeline | 1. Wide, dawn: white mist over a frozen reed-sea; a line of punts threads a black channel; skim-ice breaks at the bows with a sound like glass. Card: "Act III: The Broken Winter". 2. Close: Eadric in a fowler's cloak (sling if not saved), looking at nothing. 3. Insert: the dragon banner tied to a punt pole, its gold thread stiff with frost. 4. Medium: Beornoth's punt riding low; Wynstan poling badly. Card: "Chapter 11: The Fen Kingdom. January 884." 5. Over the PLAYER's shoulder: he takes the pole from a tired thegn. Control passes to the player. |
| `cs_ch11_hartsey` | 60 s | Timeline | 1. The channel opens: Hartsey, a low island of alder and willow inside a broken ring of earthwork; five huts; three hundred men's smoke. 2. The punts ground; men in the snow kneel as the King steps ashore. **EADRIC:** "Get up. The ground's cold enough without your knees in it." 3. Aethelhard saying Mass under a willow, his breath in clouds. 4. High on a hut roof, unnoticed by everyone but the camera: Mildgyth, leaning on a punt-pole, watching. 5. The PLAYER looks up at her; she is gone. |
| `cs_ch11_hurdle_fire` (A) | 60 s | Timeline | 1. Pitch catches; fire runs along the hurdle-road across the ice like a lit fuse. 2. The ice beneath the fire groans and the road sags into black water in sections. 3. On the far bank, Danes with torches stare; one throws his torch down. 4. Cudda, in the reeds beside the PLAYER, laughs out loud and claps his own hand over his mouth. 5. Mildgyth's voice (bark): "Now they know the way. And they know it burns." |
| `cs_ch11_informer` (B1) | 60 s | dialogue camera inside Timeline | Lantern-light on a face: Beonna (thin, red-eyed) or Bersi (14, defiant). The sack of barley in the snow; Osric's penny in his fist. **BEONNA:** "They took my boy in the autumn. They said they'd give him back." / **BERSI (N):** "You left me with Heahmund. Hrolf never left me with anyone." The fate choice is on the last shot. |
| `cs_ch11_night_raid` (B2, C) | 60 s | Timeline | 1. Night; Hartsey's north landing; a sentry stamping his feet. 2. Far out on the ice: a lantern swings three times. (`{IF sq_cliffs_lantern}` a 1-second memory insert: Wulfstan's hand making the same three swings.) 3. Shapes on skates, many, fast, silent. 4. Fire-arrows arc into the boat-yard. 5. The PLAYER wakes; Beornoth bellowing; control. |

### 4.10 Side content unlocked and companion moments

The hub opens when `dlg_ch11_truce_request` ends (`a3_hub_open`). The war-board lists:

| Content | Opens | Where it starts | Minutes (all / typical) |
|---|---|---|---|
| SQ13 The Ferryman's Toll | now | Beornoth at the war-tent (the King's messengers cannot pass the Crossings) | 13 / 9 |
| SQ14 Fever in the Fens | now (it starts by itself: the fever breaks out two days later) | Wynstan and Hereswith at the infirmary | 16 / 13 |
| SQ16 The Coin of Two Kings | now | a fyrdman whose pay bends in his fingers | 15 / 8 |
| C1 Build the Fen Kingdom (5 tasks) | now | the war-board | 10 / 5 |
| C2 #1 the sledge train | now (frozen only) | Cudda at Sedgeholt | 3 of 10 |
| C3 #1 eels under the ice | now (frozen only) | Mildgyth (not if `a3_eel_payment` = `seized`) | 2 of 4 |
| C4 talks 1–2 | now | campfires | 2 of 6 |

**Companion moments in the chapter:** Wynstan learning to skate (he falls once in beat 3; he
refuses help); Leofrun's question; Mildgyth's grudging "Useful."; Cudda's race; Beornoth trying a
bone skate and breaking it ("Horse. Don't ask whose." / **BEORNOTH:** "Whose was it?" /
**MILDGYTH:** "Told you not to ask.").

### 4.11 Failure states and retries

| Moment | Failure | Result |
|---|---|---|
| Punting, skating | falling through thin ice | haul out (hold, 4 s), Soaked; no checkpoint loss |
| Foragers, branch fights | player dies | retry from the checkpoint before the fight (CP11.2 / branch checkpoint), with the same tricks placed |
| Tasks 1–3 | wrong cut, wrong anchor, stranded boat | the puzzle resets the last step only; Mildgyth or Ecgbald gives a hint after 60 s (Normal); no failure state |
| Branch A fade | caught by the second group | one more skirmish wave, then the fade succeeds (no failure) |
| Branch B accusation | wrong person | not a failure: branch B2 (fail-forward) |
| Branch B1 informer escapes | not tackled in 20 s | the fight continues; he is found frozen at dawn; same flags |
| Night raid | boats burn | the boats peg is lost on this branch anyway; only the morning lines change |

### 4.12 Accessibility

- **Ice:** thin ice is hatched as well as grey; "singing" has sound, rumble, decals **and** an
  on-screen icon; colour-blind presets re-tint the three ice tones; Story difficulty: thin ice
  holds the player once per crossing.
- **Traversal:** auto-pole and hold-to-glide options; skate-and-talk pauses lines if the player
  falls behind (as `RideController`, act2 3.5).
- **Cold:** Survival Full / Light / Off (3.2); the frost-rim HUD effect can be turned off
  separately; no screen blur from cold.
- **Puzzles:** every task has an assisted mode (the next correct step glows after 20 s) and a
  "skip puzzle" button after 3 minutes that applies the default outcome (no penalty beyond the
  lost discovery).
- **Ambush planning:** "auto-place" button; the diorama can be read by a screen reader (each slot
  and trick has a text label).
- **Night branches:** a brightness lift for the night scenes that keeps the lantern readable.

### 4.13 Reactivity (from earlier choices)

1. **Ch 10's save** changes the opening (Leofrun's punt lines or Eadric's), Eadric's council line
   (gratitude or the sling), and who is in the companion slot.
2. **Leofrun and the truth:** `sq_letters_told_truth` turns her scene from a revelation into a
   reconciliation.
3. **The hostages:** `sq_hostages_ignored` makes Bersi the informer (branch B) or the boy caught
   signalling (branch A); `sq_hostages_protected` makes Tosti the truce messenger.
4. **Kin tier** makes a forager drop his axe for "Sigtrygg's boy"; **Army Hostile** makes Hogni
   fight to the death.
5. **Crown tier** softens the "seize" options (Beornoth's men are polite) and adds huscarls to the
   night raid at Honoured.
6. **Folk tier** chooses beat 10's branch outright (A, B, C).
7. **Osric's penny** (`pro_took_osric_penny`) triggers the thought "Uncle's pennies. He gave me one
   once."; **Wulfstan's lantern** (`sq_cliffs_lantern`) adds the memory insert to the night raid.
8. **`cenwulf_bought`**, **`ch5_spared_scout`**: Cenwulf or Cuthwine take the companion slot and
   speak at the night fires.
