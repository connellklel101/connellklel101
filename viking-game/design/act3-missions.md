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
| 11 | The Fen Kingdom | 30 | **30** | 62 / 40 (SQ13, SQ14, SQ16, C1, C2 #1, C3 #1, C4 talks 1–2 and 7) | 2 calm |
| 12 | Sigtrygg's Truth | 20 | **20** | 52 / 25 (SQ15, SQ17, SQ18, C2 #2–3, C3 #2, C4 talks 3–6 and 8–10) | 3 emotional peak |
| 13 | The Whitestone Hill | 36 | **36** | 0 (act finale) | 5 peak |
| **Act III** | | **86** | **86** | **114 / 65** (SQ13–SQ18 80 / 48 + C1–C4 34 / 17) | |

**Act III totals:** critical path **86 min**; typical **151 min** (86 + 65); completionist
**200 min** (86 + 114). Audit pass 2 added 1 minute to Ch 13 (the playable Peace, 6.4 beat 8). These are exactly the budget's Act III row (`playtime-budget.md` 5.1).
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
| 11 | The Fen Kingdom | 14 Jan – 1 Feb 884 (Candlemas Eve) | `fens`, `hartsey_camp`, `fens_sedgeholt`, `fens_black_mere`, `fens_withy_lode`, `fens_gull_reach` | 30 (8 6 0 0 7 3 6) | how to fight the winter (`a3_war_way`); the three tasks (`a3_eel_payment`, `a3_bell_*`, `a3_forge`, `a3_boats_how`); the Folk test (`a3_fen_scouts` / `a3_informer_caught` / `a3_camp_betrayed`); telling Leofrun (`a3_told_leofrun_truth` / `a3_told_leofrun_disbelieved`); the Ottersey refugees (`a3_refugees_hidden` / `_turned_away`) | Osric's new pennies are in Danish purses; the fens can be won |
| 12 | Sigtrygg's Truth | 26 Feb 884 | `hartsey_camp`, `fens_wide_mere`, `swanholm` | 20 (3 3 0 0 8 5 1) | **forgive / reject / kill / bind** (`a3_sigtrygg_*`) | **twist 5: Sigtrygg sailed to Haldwick and took 30 pieces of the silver** (`a3_knows_sigtrygg_truth`); Hrolf breaks the truce (`a3_truce_ambushed`) |
| 13 | The Whitestone Hill | 27–28 Apr 884 (the week after Easter; Easter was 19 April) | `whitestone_hill` and its sub-areas | 36 (2 8 0 15 5 6 0) | Eydis's plea (`a3_pleaded_for_sigtrygg`, `a3_sworn_to_eydis`); the speech (`a3_writ_torn`); parley; champion; chase or let go; the peace translation | the Peace of Whitestone; Hrolf and Osric outlawed; Leofrun in Haldwick |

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
| A3-23 | **SQ14 has a deadline**: the fever must be treated before Ch 12 starts (the war-board warns). | no clock | "If you fail or refuse, many die" needs a moment when failure happens. |
| A3-24 | **Thrand's madness has a cause**: Hrolf left his crew in the deep fens in the autumn and they died there; his bone-runes name them. | unstated | Gives the Norse talk-down route something true to say, and ties SQ17 to Hrolf. |
| A3-25 | **Wermund the Moneyer also strikes Osric's new pennies**, the coins found in Danish purses in Ch 11 and Ch 12. | Osric's agent minting false coin | Links SQ16 to the main plot; the player can recognise the die flaw. |
| A3-26 | SQ13 recruit route has its own fight ("show us": a Danish patrol at the ferry); SQ18 buy route adds lifting a missing leaf from a Danish tent. | recruit / buy were dialogue only | Keeps both routes of each quest the same length and type mix as the budget (C 3; S 2). |
| A3-27 | **Whitestone is always won.** The battle's results set `a3_whitestone_margin` (crushing / clear / narrow), which sets Act IV's starting troops. | win implied | The story needs the Peace; the player's work still shows in numbers and lines. |
| A3-28 | **The speech has four registers** (Norse, English, both, and tearing up the King's writ); the parley needs Army ≥ 10 (Trusted), as the bible's tier table says. | "the speech" | The two-tongued hero chooses whom he speaks to; the writ gives a high-Crown player a costly way to side with the Danes in his army (story bible C14, audit F04). |
| A3-29 | **Crown and Folk rebalance** (story bible C14, C15): Ch 12 kill is `Crown −10`, `Folk −20` and bind `Crown +10`; eel and boat seizures cost `Folk −15` (−10 if Crown ≥ 10); new choices: the Ottersey refugees (Ch 11 beat 1) and the King's writ (Ch 13 speech). SQ13 recruit, SQ14 steal and SQ17 kill give `Folk +10`. | v1 values | v1 left Crown Sworn in 79% of random runs and Folk almost never negative (faction model, bible 7.5). |
| A3-30 | **The Ch 13 vow to Eydis spends no Oath-Token** (bible C18): it sets `a3_sworn_to_eydis`, `bond.eydis +1`, `Kin −5`. | "one Oath-Token spent" | Tokens are Eadwulf's old men (bible 4.4). |
| A3-31 | **`a3_told_leofrun_truth` is set only when she believes it**; telling her without belief sets `a3_told_leofrun_disbelieved` (A3-13 and Act IV read only the first). | set on telling | v1 let a disbelieved telling count as "knows the truth" in Act IV (audit F08). |
| A3-32 | **New landing stages** at Holm Reach, the deep-fen edge and the Crossings reach, revealed from the watch-willow in Ch 11 beat 6; every Act III side quest's travel leg is now a fast-travel cut plus the last ~300 m with one story beat, and every quest returns by fast travel (2.4). | 600 m–1 km punt legs per quest | Audit F3: the old legs were 2 minutes of empty travel each; the minutes now hold real content. |
| A3-33 | **Ch 13 ends with a playable Peace** (`dlg_ch13_peace`, D 2.5) after a 90 s cutscene; the act summary is optional and uncounted. Ch 13 is 36 minutes. | 180 s cutscene with the summary | Audit F1/F8. |

---

## 2. The Fens: the Act III hub

### 2.1 Overview

| Item | Value |
|---|---|
| Scene | `L_fens` (hub, base terrain and islands), additive state layers `L_fens_frozen` and `L_fens_thaw`; mission scenes `L_swanholm` (Ch 12 lighting and ambush), `L_holm_island` (SQ14), `L_danish_winter_camp` (SQ15), `L_deep_fens` (SQ17 fog boss). Ch 13 is `L_whitestone_hill`. |
| Size | **1.5 × 1.2 km** playable (budget 1.2); a frozen horizon of reed-sea beyond it that the player cannot leave (reeds thicken, the ice turns grey, Cudda calls you back) |
| Crossing time | ~10 min by punt corner to corner (budget 1.2), ~5 min on skates over the meres, much less by fast travel |
| Fast travel | **7 landing stages** once found: Hartsey landing, Sedgeholt, Stowmere, the Crossings (the Crossings only after SQ13), and the three reach stages revealed in Ch 11 beat 6: Holm Reach, the deep-fen edge, the Crossings reach (2.4, A3-32). Fast travel is a punt ride cut: 3-second fade, no load screen beyond the streaming budget |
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

- **Landing stages (audit pass 2, A3-32).** Besides Hartsey, Sedgeholt, Stowmere and (after SQ13) the
  Crossings ferry, three **reach stages** are revealed from the watch-willow in Ch 11 beat 6 and lit by
  the fen-folk at once: **Holm Reach** (300 m south of the Holm priory wall; SQ14), **the deep-fen edge**
  (300 m from the burned church and from the eel-man's punt; SQ15, SQ17) and **the Crossings reach**
  (300 m short of the toll fire; SQ13). Each has a brazier (warm, save, fast travel). Rule: **no side
  quest in Act III asks the player to travel more than ~300 m from a fast-travel point, and every one
  of those 300 m holds a story beat**; every quest returns home by fast travel (0 minutes). The punt
  and skate routes between stages stay open for players who want them, with their fen moments, but no
  quest step requires them and no budget minute is spent on them.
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

**The Kinslayer stays reachable.** The ending needs Folk ≤ −10 (story bible 7.2, C16). Act III offers
enough Folk losses for a player who chooses them: turning the Ottersey refugees away (−5), seizing
eels (−15) and boats (−15) in Ch 11 (−10 each if Crown ≥ 10), a wrong accusation (−10), killing
surrendered foragers (−3), **killing Sigtrygg under the truce the fen-folk carried (−20)**, destroying
the outlaws (SQ13 −15), taking over the false coin (SQ16 −10), recruiting the Raven-Feeder (−5) and
chasing the rout at Whitestone (−3). In faction model v2 (bible 7.5) a player who kills Sigtrygg and
aims for the Kinslayer reaches Folk ≤ −10 in 89% of searches.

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
beat 2; budget 3 = beats 3 and 6; budget 4 = beat 4; budget 5 = beats 5, 7, 9; budget 6 = beat 10.

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | Flight into the frozen fens | K 1, E 2 | 3 | `cs_ch11_reeds`; then the player takes the punt-pole for the last leg to Hartsey: skim-ice cracking at the bow; walk-and-talk (`dlg_ch11_punt`); three fen moments (the frozen horse, a heron, Cudda in the reeds). Halfway, three punts of **Ottersey families** (Saxon and Danish settlers together, burned out by Hrolf's foragers) pull alongside; Beornoth: "King's order. No more mouths in the fens." **Ordinary choice** (10 s, while poling): hide them at Sedgeholt against the order (`a3_refugees_hidden`: `Crown −20`, `Folk +10`; Mildgyth has heard by beat 2: "You hid my cousins from your own King. Sit down.") / let Beornoth's men turn them back (`a3_refugees_turned_away`: `Folk −5`) | CutscenePlayer, PuntController, DialogueRunner (walk-and-talk) | cutscene 60 s; 300 m at 2.5 m/s = 2 min; ~140 words of talk (100 + ~40 for the refugees) ≈ 1 min, spoken while poling, inside the E minutes; the choice is answered without stopping the punt |
| 2 | Hartsey and the council | K 1, D 3 | 4 | `cs_ch11_hartsey` (the camp; the King steps ashore); `dlg_ch11_council` in the fowler's hut: Eadric's "kingdom", Mildgyth walks in, the **key choice "How do we fight this winter?"** (`a3_war_way`); then one companion scene by priority (`dlg_ch11_leofrun` with the **key choice** to tell her about Osric, or another; 4.8) | CutscenePlayer, DialogueRunner | cutscene 60 s; ~240 spoken words = 1.8 min with acting; 1 ordinary (10 s) + 2 key choices (60 s) = 1.2 min; total 3 |
| 3 | To Sedgeholt: skates and the ice | E 2 | 2 | pole 150 m to the ice edge; Mildgyth gives bone skates ("Shin-bones of a horse. Don't ask whose.") and a fire-kit; the ice rule; a thin-ice patch sings under you | PuntController, SkateController, IceSurfaceSystem, WarmthSystem (tutorial prompt), walk-and-talk | 150 m punt at 2.5 m/s = 1 min; 250 m of first skating at the 4 m/s average (3.1) = 1.05 min, the lesson stop (put the skates on, 15 s) inside it ≈ 2.1 → 2; ~75 words of Mildgyth inside the E minutes (v1 counted the 250 m skate as 30 s, which is 8.3 m/s; audit F6) |
| 4 | The foragers at the eel-stores | C 4 | 4 | Danish foragers (Hogni Salt-Eye and 8 men) come across the ice for Sedgeholt's eel-stores. Mildgyth's reed map: **place 2 tricks** (ice-cut, snare-line, decoy fire); fight 2 waves; the survivors yield; ordinary choice: their fate (`a3_foragers_fate`) | AmbushPlanner (tutorial), CombatDirector, IceSurfaceSystem | planning ~30 s; large skirmish 3.2 min first try (incl. planning) × 1.25 = 4.0; the fate choice (10 s) falls inside the rounding |
| 5 | Task 1: eels under the ice | I 2, D 0.5 | 2.5 | with Mildgyth: read the ice for where eels lie (steam over springs, eel-holes in the mud seen through black ice), cut 3 holes, set the traps; then pay for the eel-rights (choice, `a3_eel_payment`) | InvestigationBoard (place cards: steam, current, depth), InteractionSystem | 3 reading puzzles × 40 s = 2 min; ~40 words + 1 ordinary choice = 0.5 |
| 6 | Across Black Mere; the watch-willow at Withy Lode | E 2 | 2 | skate 400 m across Black Mere, Cudda racing you and showing the safe line over the white ice; at the lode mouth, climb the watch-willow: the whole fen and the Danish smoke at the north edge (map reveal; the hub's landing stages appear as "unfound"). From the top: a **Danish sledge track** running north along the shore (seed for beat 10 and C2), and three fen-folk braziers being lit in answer to Mildgyth's horn at **Holm Reach**, **the deep-fen edge** and **the Crossings reach**: these are the new landing stages that put SQ13, SQ14, SQ15 and SQ17 within ~300 m of fast travel (2.4) | SkateController, TraversalController (climb), JournalService (map) | 400 m at the 4 m/s skating average (3.1) = 1.7 min + climb and view 20 s = 2.0 (v1 said 450 m and computed 400 m at 5 m/s; audit F6). The v1 beat 8 (a 300 m shore race) is merged here: the race and the sledge track are kept, the separate stretch of ice is cut |
| 7 | Task 2: the drowned wain | I 2, D 0.5 | 2.5 | a Danish loot-wain went through the ice in the autumn. Sound the ice with the pole (hollow / solid) to find it; cut where the ice is thick enough to stand on; rig Ecgbald's tripod and rope at the right anchor. In it: Danish weapons and a church bell. Choice: melt the bell or return it; spears or axes (`a3_bell_*`, `a3_forge`) | IceSurfaceSystem (sounding), InteractionSystem, InvestigationBoard | 3 steps × 40 s = 2 min; ~40 words + 1 ordinary choice = 0.5 |
| 8 | *(merged into beat 6)* | — | 0 | the watch-willow now stands at the lode mouth, so the boats of beat 9 are below it | — | — |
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
| **Weighted (exact)** | | 100% | 1.78 | 2.30 | 1.93 | 1.00 | 7.00 (+0.41 I on branch B) |
| **Budget row (rounded)** | | | **2** | **2** | **2** | **1** | **7** |

**Known over-run (audit F6).** Branch B (B1 and B2, 55% of players) is 7.75 minutes, not 7: the 0.75 min of
board work in B-2 is now counted. Weighted over the branches this is 0.55 × 0.75 ≈ **+0.4 min** for the
chapter. It is inside the ±10% chapter tolerance (budget 7.2) and is recorded in playtime-budget.md as a known
over-run rather than hidden; the critical-path total keeps Ch 11 at 30.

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
| B-2 | D 1, I 0.75 | 1.75 | Question three people (each ~25 s, one Ask or Press): **Beonna** (or Bersi), **Wilburh the reed-cutter** (sharp-tongued, hates Danes, out at night cutting reeds: looks guilty, is not), **Ceolwine** (a deserter from the Cyneburh fyrd, owes money: looks guilty, is not). Cards: the penny, a fresh skate-track heading north at dusk, Beonna's eel-tally (he sold more eels than he caught), Wilburh's reed-bundles (cut at night because the ice is safest then), Ceolwine's debt. **Accusation** (key, 30 s): name the informer and back it with up to two cards | talks 3 × 25 s + accusation 30 s = 1.75 min, counted honestly: ~1 min of spoken lines (D) and ~0.75 min of placing cards on the board (I). v1 counted this as D 1 and hid 0.75 min in rounding (audit F6) |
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
| **Beat 2: tell Leofrun (key; only if `a2_saved_leofrun`)** | "He opened the gate at Haldwick, sixteen years ago, for silver. He did it again at Cyneburh." / "Not here. When we're warm, I'll tell you everything." / "He saved himself. It's all he's ever done." | truth: if `bond.leofrun` ≥ 3 or `sq_letters_told_truth` she believes at once (`a3_told_leofrun_truth`, `bond.leofrun +1`), else she does not yet (`a3_told_leofrun_disbelieved`, `bond.leofrun −1`; only `a3_told_leofrun_truth` counts for A3-13 and Act IV) / later: nothing now; C4 offers the truth again / half-truth: `bond.leofrun −1` | `a3_leofrun_went` vs `a3_leofrun_taken` at Whitestone (A3-13); Ch 15 derives `a4_leofrun_knows_truth` |
| Beat 4: the foragers' fate (ordinary) | "Go home. Tell Hrolf the fens bite." / "Keep Hogni. He knows their camp." / kill them | `spared`: `Folk +2`, `Army −2` / `kept`: `Crown +3`; Hogni to the prisoner pen / `killed`: `Army +3`, `Folk −3` (Mildgyth sees) | Ch 11 truce messenger (a spared forager can carry it); C4 talk with Hogni; Whitestone: if spared, one of them in the Danish wall lowers his spear once ("You let me walk home") |
| Beat 5: the eel-rights (ordinary) | pay from your own purse (20 silver) / promise in the King's name that no fen-man will be pressed into the fyrd / take them by the King's right | `a3_eel_payment` = `silver`: `Folk +5` / `promise`: `Folk +10`, `Crown −5` / `seized`: `Crown +5`, `Folk −15` (−10 if Crown ≥ 10: Beornoth's men are polite about it; bible C15) | `promise`: Whitestone, fen-men fight as volunteers (+5 Morale); C3 Mildgyth's stories open only if not `seized` |
| Beat 7: the bell of St Botwine (ordinary) | melt it with the iron / return it to Sedgeholt's empty bell-cote; then spears or axes (if returned) | `melted`: `Church −10`, `Army +2`, `a3_forge` = `both` / `returned`: `Church +10`, `Folk +3`, `a3_forge` = `spears` (Thegn) or `axes` (Wolf) | Whitestone: spears = the Stakes trick and +15% Brace in segment 1; axes = Hook lasts +0.5 s in segment 3 and the break; both = both. If returned, the bell rings from Sedgeholt as the army marches out (`cs_ch13_march`, +5 Morale) |
| **Beat 9: the boats (key)** | pay the owners (40 silver) / borrow them on your oath to bring every boat back / seize them for the King | `a3_boats_how` = `paid`: `Folk +5` / `oath`: `Folk +10`, the oath is remembered / `seized`: `Crown +5`, `Folk −15` (−10 if Crown ≥ 10; bible C15) | `oath`: after Whitestone, the boats return (a line in `dlg_ch13_peace`) and Folk +5 then; `seized`: Whitestone night march, fen-men refuse to pole for you (the march takes the long way; a bark) |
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
| C4 talks 1–2 and 7 | now | campfires | 3 of 10 |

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

---

## 5. Chapter 12: Sigtrygg's Truth

### 5.1 Header

| Item | Value |
|---|---|
| Chapter | 12: **Sigtrygg's Truth** |
| Year and season | 26 February 884; deep winter, the last hard frost; light snow from noon |
| Location ids | `hartsey_camp`, `fens_hartsey_landing` (north landing), `fens_wide_mere`, `swanholm` |
| Unity scenes | `L_fens` + `L_fens_frozen` (beat 1), `L_swanholm` additive (beats 2–4: lighting, the fire, the ambush NavMesh), then the thaw swap behind the chapter card (beat 5) |
| Critical-path target | **20 min** (E 3, C 3, D 8, K 5, I 1) |
| Optional content opened | thaw hub: SQ15, SQ17, SQ18, C2 #2–3, C3 #2, C4 talks 3–6 and 8–10 (52 min all / 25 typical) |
| Intensity | 3 (the emotional peak; one sharp fight) |
| Playable character | `ulfr`; Wynstan with him (non-combatant in the ambush; he hides behind the dead alder) |
| Starts | from the war-board ("Wait for Sigtrygg's answer") or the bed ("Rest until the answer comes"); the board warns that Ch 12 changes the hub (the ice goes out) and lists which open content will still be there (all of it: SQ13, SQ14, SQ16 and C1 work in both states) and which frozen-only activities will close (C2 #1, C3 #1) |
| Checkpoints | CP12.1 north landing; CP12.2 the fire (an autosave **after** the major choice; the choice itself cannot be reloaded from a checkpoint, only from a manual save); CP12.3 the ambush |

### 5.2 Player goals and story purpose

| | |
|---|---|
| **Player goals** | Meet Sigtrygg under the truce; ask the one question; decide what he deserves; get home alive when Hrolf breaks the truce. |
| **Story purpose** | **Twist 5** (story bible 9): Sigtrygg sailed to Haldwick, took thirty pieces of Osric's silver, and then could not let Hrolf touch the boy. The heart of the game: the man who raised you is also one of the men who killed your father. Everything the player has done with Sigtrygg since the Prologue is paid back here, line by line (5.8). Then Hrolf answers the question for everyone by trying to kill both of them on the ice. |
| **What the player learns** | `a3_knows_sigtrygg_truth`; Hrolf means to be rid of Sigtrygg after the next battle, or sooner; Osric's silver paid the ambushers too (`osric_penny`); Hrolf's oath-men wear a raven arm-ring (`raven_arm_ring`), proof the Army can see. |

### 5.3 Level layout

| # | Area | Size | Landmarks | Routes | Use |
|---|---|---|---|---|---|
| 1 | Hartsey north landing | 40 × 15 m | the brazier; Beornoth with the arrow; the punts drawn up and frozen in | — | beat 1 |
| 2 | Wide Mere, Hartsey to Swanholm | 360 m of black ice, then 40 m of white ice round the island | Swanholm's dead alder dead ahead the whole way (the compass); a line of swans frozen into the reed edge; a Danish sledge-track crossing diagonally (seed for the ambush) | **main**: straight across (Wynstan: "Truce means you walk where they can see you."); **alternate**: the west reed edge, 520 m, out of the wind (Warmth drain ×0.5) and past the frozen swans; **no secret route** (the truce forbids it) | beat 1 |
| 3 | Swanholm | 40 × 30 m island | the dead alder; a fire-ring; a fallen log; swans' feathers frozen into the reeds; Sigtrygg's punt drawn up on the north side with **Kolbeinn** in it | the fire is the scene; the player cannot leave the island until the choice | beats 2–3 |
| 4 | The ambush ice | 120 × 80 m round the island | the **thin-ice ring** over springs on the east side (grey, hatched: kick enemies through); a frozen reed bank to the north-east (where the ravens come from); a pressure ridge (low cover) to the south | the ravens skate in from the north-east in two groups; the player can fight on the island (narrow, safe footing) or on the ice (fast, the thin ice as a weapon) | beat 4 |
| 5 | Return | 360 m | Hartsey's smoke | the main line only | beat 5 (in cutscene) |

```
               reed bank (frozen)  <- ravens skate in (wave 1 NE, wave 2 N)
                     \\\\\\\
                         \\\      wave 2
           wave 1 ---->    \\\   |
                             v   v
          . . . . . .  +----------------+ . . . . .   thin-ice ring (grey, hatched)
          .  black ice | SWANHOLM       |  ~~~~~~~ .  over the springs: kick them in
          .            |  T dead alder  |  ~~~~~~~ .
          .    Kolbeinn|  @ fire  = log |  ~~~~~~~ .
          .     punt > |                |          .
          .            +----------------+          .
          .     ===== pressure ridge (low cover) ===
          .                    ^
          .                    | 360 m black ice (main)        reed edge, frozen swans (alt, 520 m)
          .                    |                                 /
                         HARTSEY north landing C1  P ---------- /
```

### 5.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The answer arrow; the crossing | E 2, D 1 | 3 | at the north landing Beornoth hands over an arrow wrapped in grey wool: inside, a **half-carved wooden horse**; scratched on the shaft in runes, "Swanholm. Noon. Alone." (`dlg_ch12_arrow`). The messenger's variant line. Then skate across Wide Mere with Wynstan (`dlg_ch12_crossing`, skate-and-talk; he falls twice) | DialogueRunner, SkateController (companion pace), IceSurfaceSystem | ~130 words = 1 min; 360 m at 3 m/s (companion pace) = 2 min |
| 2 | The fire on Swanholm | K 3, D 5 | 8 | `cs_ch12_swanholm` (arrival); `dlg_ch12_truth` part 1 (the Scene 9 opening and the new memories); the ring or the charter on the log (`cs_ch12_ring`); the confession; `cs_ch12_the_hall` (the night of Haldwick from Sigtrygg's height); part 2 (the girl upstairs, the love, "This is after"); `cs_ch12_silence` | CutscenePlayer, DialogueRunner (acted slowly; the camera never cuts away during the confession) | cutscenes 45 + 30 + 75 + 30 s = 3 min; ~640 spoken words at 128 words/min = 5 min, including 2 ordinary choices (10 s each) |
| 3 | The choice | D 2, K 1 | 3 | **major choice: forgive, reject, kill, bind** (Scene 9; 60 s); the reaction lines; one 60 s outcome cutscene (`cs_ch12_forgive` / `_reject` / `_kill` / `_bind`); on the kill path, the ordinary choice of the Grey Wolf | DialogueRunner, CutscenePlayer | choice 60 s + ~60 words of reactions ≈ 1.5; outcome cutscene 60 s; Grey Wolf choice and Wynstan's line inside the rounding (D 2 = 1.5 + 0.5) |
| 4 | The truce broken | C 3, I 1 | 4 | Grim and Hrolf's "ravens" skate out of the reeds (`bark_ch12_ambush`). Fight on and around Swanholm: two groups; the thin ice; Sigtrygg fights at your side (forgive), comes back for you (reject), is gone (kill), or is bound (bind: a timed choice to cut him free). Grim dies. Then search the dead: Grim's **raven arm-ring**, **Osric's new pennies** in every purse | CombatDirector, IceSurfaceSystem, AmbushPlanner (only if warned), InteractionSystem, InvestigationBoard (2 cards) | skirmish 2.4 min first try × 1.25 = 3; search: 2 bodies and 1 deduction ≈ 1 |
| 5 | Back to Hartsey; the ice goes out | E 1, K 1 | 2 | `cs_ch12_return` (variants by outcome); the player walks Sigtrygg / Wynstan / the body up from the north landing to the war-tent through a camp that has heard (barks); card: **"March 884. The ice goes out."** over black water opening across Wide Mere; the thaw hub loads | CutscenePlayer, FenHubState (frozen → thaw) | cutscene 60 s; landing to war-tent 90 m walking with barks ≈ 1 min |
| | **Total** | **E 3, C 3, D 8, K 5, I 1** | **20** | | | |

**Branch check.** The four outcomes differ only in the 60 s outcome cutscene, the reaction lines
(±10 s), and who fights beside you in beat 4 (same encounter length; 5.6). Every outcome is
20 ± 0.5 min (section 9).

### 5.5 What changes with each outcome

| Outcome | Flag | Factions (Scene 9) | Also (this document) | At Whitestone (Ch 13) | Act IV and later |
|---|---|---|---|---|---|
| **Forgive** | `a3_sigtrygg_forgiven` | `Kin +30` | Sigtrygg gives his **horn** (`sigtrygg_horn`) and the finished **wooden horse** (`carved_horse`); he fights beside you in the ambush; `bond.sigtrygg +1`; `trust.wynstan +1` | blow the horn: **the Grey Ships turn** on Hrolf's left (`a3_grey_ships_turned`); Grey Wolf given at the victory (A3-19) | Ch 14, Ch 16 (story bible) |
| **Reject** | `a3_sigtrygg_rejected` | `Kin −10` | the horse is left on the log (the player may take it); Sigtrygg turns his boat back when the ravens come ("I said I'd stay out of the fight. I meant *Hrolf's* fight.") | the Grey Ships **stand off** (neither side) | Ch 14 |
| **Kill** | `a3_sigtrygg_killed` | `Kin −60`, `Crown −10`, `Army +10`, `Folk −20` (bible C14, C15: the fen-folk carried the truce and the King wanted a living jarl) | `trust.wynstan −2`; Kolbeinn rows off screaming (`a3_kolbeinn_saw`); take the **Grey Wolf** from his belt or leave it on his chest (`a3_grey_wolf_taken`); starts the dark-ending path | Eydis is **Hrolf's champion** (A3-7); the Grey Ships fight for Hrolf; Wynstan's leave check is stricter (A3-6) | Kinslayer ending possible; Eydis an enemy for good |
| **Bind** | `a3_sigtrygg_captive` | `Crown +10`, `Kin −40` (bible C14) | the horse: he puts it in your hand ("Hold this. My hands are about to be busy."); in the ambush he is bound and the ravens go for him first; **cut his bonds** (timed choice) → `a3_sigtrygg_unbound` | **Eydis pleads** on the eve (6.8); released before the battle or at the Peace (A3-10) | Ch 14 |

### 5.6 Encounters

| Encounter | Enemies | Arena | Warrior tuning | Scaling | Variants by outcome and faction |
|---|---|---|---|---|---|
| `enc_ch12_truce_ambush` | **Grim** (`grim`; hirdman moveset with a bearded axe and a hook: he pulls shields aside; 2 health bars on Hard) + wave 1: 4 `raider` "ravens" on skates (fast closers; they lose their speed when they step onto the island), 1 `danish_bowman` on the reed bank; wave 2 (at 50% of wave 1 down, or 60 s): 2 `raider`, 1 `hirdman` (mail: breaks thin ice when he runs) | 4 in 5.3; the island is safe footing and narrow (2 attackers at a time); the ice is fast and has the thin-ice ring | 2 attacker tokens on the island, 3 on the ice; the hirdman and Grim break thin ice; a kick near the crack drops a raider through (3.0) | Skald: wave 2 is 2 raiders only, Grim has 1 bar; Berserker: wave 2 adds a `berserker` and the bowman shoots fire-arrows at the punts | **Forgive:** Sigtrygg (AI ally; Grey Wolf; strong but slow) and Kolbeinn fight with you; +1 raider in each wave to compensate. **Reject:** you and Wynstan alone for wave 1; Sigtrygg's boat comes back and he joins for wave 2 (`Kin +5`, a 5 s insert). **Kill:** Kolbeinn has gone; you alone; −1 raider in wave 1. **Bind:** Sigtrygg sits bound on the log; the first raven goes for him; a **timed choice (6 s, pausable in Accessibility): cut his bonds / leave him bound**. Cut: he fights with a raven's spear (`a3_sigtrygg_unbound`). Leave: Wynstan drags him behind the dead alder; one raven peels off to chase them every 30 s (a protect objective with no failure: if reached, Sigtrygg takes a wound and `bark` only). **Warned** (`a3_leofrun_warning` or `a3_fen_scouts`): the player sees the skaters at 300 m and gets the AmbushPlanner on a snow sketch: 2 slots (+1 with scouts); the fight's minutes are unchanged (a planned ambush ends faster; 3.4) |
| Grim's end | — | — | Grim dies on every route: by your hand, or (forgive / reject / unbound) Sigtrygg's: "You stepped back once, at Ashby. You should have kept stepping." On `ch4_fought_grim` he touches his crooked nose before the last exchange | — | `a3_grim_dead` |

### 5.7 Choices

| Where | Options | Immediate effects | Long-term consequences |
|---|---|---|---|
| Beat 2: "Did their water take?" (ordinary; the options shown depend on Act II) | `a2_baptized_true`: "It took. I'm theirs now. And still yours." / `a2_baptized_false`: "No. I knelt and lied. The water didn't care." **or** "It took." / `a2_baptism_refused`: "I wouldn't kneel. They let me live anyway." / always: "That's between me and whatever's listening." | true: `Church +3`, `Kin +0`; false-truth: `Kin +5` and, **if `a2_lied_to_wynstan`**, `a3_baptism_confessed` (Wynstan hears; A3-4); false-lie: Sigtrygg sees through it, `bond.sigtrygg −0`, no flag; refused: `Kin +5`; private: none | `a3_baptism_confessed` → `a3_baptism_exposed` at the start of Ch 13 (`Church −30`) unless the player confesses to Aethelhard first (C4 talk 5, `a3_baptism_told_bishop`: `Church −15` instead, Wynstan `trust +1`) |
| Beat 2: the girl upstairs (ordinary) | "She lived. Osric kept her. Her name is Leofrun." / say nothing | tell: `bond.sigtrygg +0`, `a3_sigtrygg_knows_leofrun`; silence: none | Ch 14 (if he lives): Sigtrygg asks to see her; Act IV `a4_*` (Ch 15–16 design) |
| **Beat 3: the major choice** | forgive / reject / kill / bind (Scene 9) | 5.5 | 5.5; it is the single biggest branch in the game |
| Beat 3, kill only: the Grey Wolf (ordinary) | take the axe from his belt / leave it on his chest | take: `a3_grey_wolf_taken`, `Army +5`, `Kin −5`, item `grey_wolf_axe` / leave: `Kin +0`; Kolbeinn's boat comes back for the body at dusk (C4 line) | Eydis at Whitestone: "You took his axe, too." (if taken) |
| Beat 4, bind only: cut his bonds (timed) | cut / leave | cut: `a3_sigtrygg_unbound`; if Beornoth hears of it (Crown < 40) `Crown −5` | Eydis's plea succeeds automatically (6.8) |

### 5.8 Dialogue scenes

| Id | Participants | Lines (target) | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch12_arrow` | Beornoth, Wynstan, the messenger (Tosti / forager / Hogni / punt-woman), PLAYER | 7 | 0 | lines below |
| `dlg_ch12_crossing` | Wynstan, PLAYER | 6 (skate-and-talk) | 0 | lines below |
| `dlg_ch12_truth` | Sigtrygg, PLAYER (Wynstan 15 m away on the ice; Kolbeinn in the punt) | Scene 9: **26 lines** kept; **new: 19 lines** (+ conditionals) | 2 ordinary, 1 major | the heart of the game; structure below |
| `bark_ch12_ambush` | Grim, ravens, Sigtrygg, Kolbeinn, Wynstan | 16 barks | 1 timed (bind) | lines below |
| `dlg_ch12_search` | thought lines, Wynstan | 3 | 0 | the arm-ring and the pennies |
| `bark_ch12_return` | camp barks by outcome | 8 | 0 | Hartsey walk |

**`dlg_ch12_arrow`** (north landing, beat 1)

> **BEORNOTH:** Came out of the reeds an hour before light. Missed my sentry by a hand's width. On
> purpose, I'd say. Danes don't miss that badly.
> *(Grey wool; inside it a small wooden horse, the head finished, the legs still a block. Runes on
> the shaft.)*
> **PLAYER:** *(reading)* "Swanholm. Noon. Alone." *(turning the horse over)* He carved three of
> these for me when I was small. The third one never got its legs.
> `{IF a3_truce_messenger = tosti}` **TOSTI (N):** He looked at me a long time. Then he asked if
> you still bite.
> `{IF a3_truce_messenger = forager}` **FORAGER (N):** He gave me bread. Then he said if I came
> back across his ice again he'd drown me. He seemed to mean both.
> `{IF a3_truce_messenger = hogni}` **HOGNI (N):** I gave him your words. He gave me this arrow and
> told me I was free to go. I'm not going. Your eels are better than Hrolf's.
> `{IF a3_truce_messenger = fenwoman}` **PUNT-WOMAN:** Big grey Dane. Didn't say a word. Wrote on
> the arrow like it was nothing. *(she spits)* Can't trust a man who writes.
> **WYNSTAN:** "Alone," it says.
> **PLAYER:** You're not anyone. You're the monk.
> **WYNSTAN:** I'll try to take that kindly.

**`dlg_ch12_crossing`** (skate-and-talk across Wide Mere)

> **WYNSTAN:** What will you do if he says yes? If he knew?
> **PLAYER:** I don't know. That's why I'm going.
> **WYNSTAN:** My novice-master used to say the hard thing isn't forgiving your enemy. It's
> forgiving your friend. *(he falls; from the ice)* I'm fine. The ice moved.
> **PLAYER:** And did your novice-master manage it?
> **WYNSTAN:** He died owing the cellarer four pence and never spoke to him again. So no.
> *(Swanholm close now: smoke from the fire, a big grey shape on the log, a boy in a punt.)*
> **WYNSTAN:** I'll stay out here. Near enough to see. Far enough not to hear. *(beat)* I'll try not
> to hear.

`{IF a2_lied_to_wynstan}` *Design note: he will hear the baptism answer anyway (A3-4, A3-5). The
voice direction for his last line is that he means it and fails.*

**`dlg_ch12_truth`: structure.** "[S9]" marks lines ported from `dialogue-scripts.md` Scene 9
unchanged except "fifteen" → "sixteen" (A3-1). Everything else is new to this document and is
written in full here. The scene is acted slowly: the target is ~640 spoken words in 5 minutes.

| Part | Content | Words |
|---|---|---|
| 1 | [S9] "You're thinner..." to "Eydis used to sing to you." + NEW memories (the bite, the hammer, the horse) | ~120 |
| 2 | NEW: "Did their water take?" (ordinary choice) | ~60 |
| 3 | [S9] Hrolf will kill me / "You didn't call a truce to talk about Hrolf." / the ring on the log | ~90 |
| 4 | [S9] "I knew." / the silver / thirty pieces + NEW: the lantern; "children dream" | ~150 |
| 5 | `cs_ch12_the_hall`, then [S9] the boy under the table + NEW: the girl upstairs (ordinary choice) | ~90 |
| 6 | [S9] "I have loved you as my own son every day for sixteen years..." + NEW: "This is after"; the name | ~110 |
| 7 | [S9] `{IF spat_at_sigtrygg}` + the major choice (beat 3) | ~20 + reactions |

**Part 1** (after [S9]: "...Eydis used to sing to you.")

> `{IF hub_w_asked_finding}` **SIGTRYGG:** You bit me, the night I found you. *(he shows the meat of
> his thumb)* Here. Still got the mark. Eydis says I show it to everyone. *(beat)* I do.
> *(He takes out a knife and the other half of the wooden horse, and carves while he talks. The
> horse gets its legs over the course of the scene.)*
> **SIGTRYGG:** The third horse. You lost the other two in the river the spring you were nine, and
> cried, and said you hadn't. Thought I'd finish this one. Seemed a day for finishing things.
> `{IF thor_hammer_given AND NOT a2_hammer_on_altar}` **SIGTRYGG:** *(looking at the PLAYER's
> throat)* You still wear my father's hammer.
> `{IF a2_hammer_on_altar}` **SIGTRYGG:** *(looking at the PLAYER's throat, where the hammer is not)*
> Ah.

**Part 2** (new)

> **SIGTRYGG (N):** Tell me true, since it's a day for it. Did their water take?
> `▶ ordinary choice (5.7)`
> - `a2_baptized_true`: **"It took. I'm theirs now. And still yours."**
>   **SIGTRYGG:** Good. A man should mean what he kneels to.
> - `a2_baptized_false`: **"No. I knelt and lied. The water didn't care."**
>   **SIGTRYGG:** *(a short laugh)* Lying with water on your face. I taught you that.
>   `{IF a2_lied_to_wynstan}` *(Fifteen metres away, on the ice, Wynstan has stopped moving. The
>   camera holds on his back for two seconds. Sigtrygg sees; the PLAYER does not, unless he turns.)*
> - `a2_baptized_false`: **"It took."**
>   **SIGTRYGG:** *(looks at him for a long moment)* You never could lie to me. Never mind.
> - `a2_baptism_refused`: **"I wouldn't kneel. They let me live anyway."**
>   **SIGTRYGG:** Stubborn. Your mother's blood. Not mine.
> - **"That's between me and whatever's listening."**
>   **SIGTRYGG:** Fair.

**Part 4** (new lines inside the confession, after [S9] "Your priest would like that number.")

> `{IF a2_knows_gate_leak}` **SIGTRYGG:** Osric's man stood on the postern with a lantern. Three
> swings, and the bar came up. I was the fourth man through.
> `{IF sq_cliffs_lantern}` *(Thought, quiet:)* **PLAYER:** Three swings. Wulfstan's lantern.
> `{IF pro_told_sigtrygg_gate}` **SIGTRYGG:** You told me, that winter. A boy with a burned arm,
> telling me somebody opened the gate. I told you children dream. *(beat)* I've been telling myself
> that for sixteen years.

**Part 5** (after `cs_ch12_the_hall` and [S9] "...I could not let Hrolf touch that boy.")

> **SIGTRYGG:** There was a girl crying upstairs. Small. I heard her through the boards. I didn't go
> up. I took you and went out into the yard, and every winter since I've wondered whether Hrolf went
> up those stairs.
> `▶ ordinary choice`
> - **"She lived. Osric kept her. Her name is Leofrun."**
>   **SIGTRYGG:** *(he closes his eyes)* Then one thing that night went right. And it wasn't me.
> - *(say nothing)*
>   **SIGTRYGG:** *(he reads the silence)* You know something. You always look at me as if you know
>   something.

**Part 6** (after [S9] "...you deserve one true thing from me before the end.")

> `{IF ch5_sigtrygg_almost}` **SIGTRYGG:** At Ashby I swore on my father's hammer I'd tell you,
> after. *(he looks at the fire)* This is after.
> `{IF name_said}` **SIGTRYGG:** You told me your name that night. Aldric. I never once used it. I
> thought if I didn't, it would go away. *(beat)* It didn't, did it?
> `{IF stayed_silent}` **SIGTRYGG:** You wouldn't tell me your name. Not for a whole year. So I
> called you Ulfr, because you looked at me like a wolf cub through a fence.
> *(He sets the finished horse on the log, next to the ring.)*

**Part 7** ([S9] spat line if set; then the major choice with Scene 9's four options and
reactions). New lines added after the Scene 9 reactions:

> **Forgive**, after [S9] "...my son.": **SIGTRYGG:** *(pressing a horn into the PLAYER's hands)*
> When the horns blow at Whitestone, blow this one. My ships know its voice. They'll turn. *(to the
> horse)* Take him too. He's got his legs now.
> **Reject**, after [S9] "...That's all I have left to give you.": *(He leaves the horse on the log.
> He does not look back. Kolbeinn does.)*
> **Kill** (hold to draw, 2 s; the prompt reads "Draw your blade" with no other text), after [S9]
> "Tell Eydis...": **KOLBEINN (N)**, *from the punt, a boy's scream:* **No! NO!** *(He pushes off
> and rows, sobbing, north into the snow.)* After the five seconds of silence: **WYNSTAN**, *on his
> knees on the ice, not praying, just kneeling.* Then the Grey Wolf choice. No music until the
> ambush.
> **Bind**, after [S9] "...I always wondered what it looked like.": **SIGTRYGG:** *(holding out the
> horse)* Hold this. My hands are about to be busy. **KOLBEINN (N):** I'll tell Eydis. **SIGTRYGG
> (N):** Tell her I went willingly. *(beat)* It's the truth, for once.

**`bark_ch12_ambush`** (selected)

> **WYNSTAN**, *pointing*: Skaters. Lots of skaters. That's not a truce, is it.
> **GRIM (N):** Two for one! Hrolf said you'd both come.
> `{IF ch4_fought_grim}` **GRIM (N):** *(touching his crooked nose)* Remember me? I remember you.
> `{IF a3_sigtrygg_killed}` **GRIM (N):** You saved us half the work. Pity he wants you as well.
> `{IF a3_sigtrygg_captive}` **GRIM (N):** The old man first. Then the boy.
> **SIGTRYGG (N)** *(forgive / reject / unbound)*: Grim! Hrolf's dog! Did he give you silver for
> this, or just bones?
> **RAVEN (N)**: The ice! The ice is singing!
> **KOLBEINN (N)** *(forgive)*: I've got your back, Ulfr! *(beat)* Mostly!
> **GRIM (N)**, *dying*: Hrolf'll pay... my widow... he swore...
> **SIGTRYGG (N)** *(if he struck the last blow)*: You stepped back once, at Ashby. You should have
> kept stepping.

**`dlg_ch12_search`** (thought lines over the investigation)

> *(Grim's arm: a silver ring stamped with a raven, wings spread.)* **PLAYER:** Hrolf's oath-ring.
> He gives one to every man who swears to him. Any Dane in the Army would know it.
> *(A raven's purse: three silver pennies, new, sharp-edged.)* **PLAYER:** Osric's new striking.
> Uncle paid for this, too.
> **WYNSTAN:** *(very quietly)* They came to kill a man under a truce I blessed. *(beat)* Keep the
> ring. Somebody ought to see it.

### 5.9 Cutscenes

| Id | Length | Type | Shot outline |
|---|---|---|---|
| `cs_ch12_swanholm` | 45 s | Timeline | 1. Wide, from the ice: Swanholm under a white sky, one thread of smoke, snow beginning. Card: "Chapter 12: Sigtrygg's Truth. February 884." 2. Medium: Sigtrygg on the log, grey cloak, no helmet, the Grey Wolf on his belt; he looks ten years older. 3. Insert: Kolbeinn in the punt, gangly, sixteen, pretending not to watch. 4. Over Sigtrygg's shoulder: the PLAYER steps off the ice onto the island, the skates coming off. Cut to the dialogue camera. |
| `cs_ch12_ring` | 30 s | dialogue camera inside Timeline | 1. The PLAYER's hand sets the boar's-head ring (`boar_ring`; or the charter, folded small) on the log. 2. Sigtrygg looks at it for a long time. The knife stops carving. 3. Slow push in on his face. 4. Hold. "I knew." is spoken over the end of this shot. |
| `cs_ch12_the_hall` | 75 s | Timeline (memory) | Haldwick, October 867, **from Sigtrygg's eye-height** (1.9 m; the only time the player sees through his eyes). 1. The postern: a lantern swings three times; the bar comes up. 2. Sigtrygg's hands taking a leather bag from Hrolf: the coins chink. 3. The hall: fire, smoke, bodies; Hrolf's back, going up the hall. 4. Low: under the high table, a boy of eight looks up. Not crying. Just looking. 5. Above, through the boards: a little girl crying. Sigtrygg's eyes go to the stair. 6. Hrolf turns, sees the boy, comes back down the hall. Sigtrygg's arm reaches under the table. 7. Out into the yard, the boy under his cloak; a small sharp pain in his hand (the bite: only if `hub_w_asked_finding`). Back to the fire. |
| `cs_ch12_silence` | 30 s | dialogue camera | After "...one true thing from me before the end.": no lines. The fire. Sigtrygg's hands, still. Wynstan far out on the ice, small. Snow on the horse. Then the choice UI. |
| `cs_ch12_forgive` | 60 s | Timeline | the forearm grip; the horn; Sigtrygg walks to the punt; Kolbeinn grins and wipes his nose; the punt slides out into the snow; Sigtrygg raises a hand without turning |
| `cs_ch12_reject` | 60 s | Timeline | Sigtrygg nods; walks to the punt; the horse on the log behind him gathers snow; Kolbeinn looks back; the PLAYER alone with the fire |
| `cs_ch12_kill` | 60 s | Timeline | the blow (cut on the motion; no gore shot); Sigtrygg sinks against the log; "Tell Eydis..."; Kolbeinn's scream and the punt racing away; **five seconds of no music** holding on the PLAYER alone in the falling snow (Scene 9); Wynstan kneeling on the ice |
| `cs_ch12_bind` | 60 s | Timeline | Sigtrygg holds out his wrists; the PLAYER binds them with his own belt; Kolbeinn: "I'll tell Eydis"; the punt leaves; Sigtrygg sits back down on the log to wait, as if this is ordinary |
| `cs_ch12_return` | 60 s | Timeline | variants. **Forgive:** the PLAYER and Wynstan skate home; behind them, Sigtrygg's sail far off at the fen edge. **Reject:** the same, no sail. **Kill:** Sigtrygg's body on a sledge of raven spears; the camp falls silent as it comes up the landing; Beornoth takes his helmet off. **Bind:** Sigtrygg walks into Hartsey bound; men spit; Eadric comes out of the hut: "So you're the one who raised him." **SIGTRYGG:** "Someone had to." All variants end on the card "March 884. The ice goes out." over black water opening across Wide Mere. |

### 5.10 Side content and companion moments

The thaw opens SQ15 (Kin Trusted; A3-16), SQ17, SQ18 (`monastery_burned`), C2 #2–3, C3 #2 and C4
talks 3–6 (section 7). **Companions react to the truth in C4** (budget C4: "companions react to
Sigtrygg's truth"): Wynstan (always, the first night), Leofrun (if at Hartsey and told), Eydis (if
deserted), Beornoth, Eadric. On the kill path the first C4 talk with Wynstan is not optional: it
plays when the player first rests (it counts in C4's minutes).

### 5.11 Failure states and retries

| Moment | Failure | Result |
|---|---|---|
| The crossing | falling through | as 3.1 (only possible on the reed-edge route: two thin patches) |
| The choice | — | no failure; autosave after it; manual saves allowed before it (the game does not hide this) |
| Kill option | accidental selection | hold 2 s to draw; releasing early returns to the choice |
| The ambush | player dies | retry from CP12.3 with the same outcome; Sigtrygg (if present) cannot die: on 0 health he kneels and fights on one knee |
| Bind: cut his bonds | timer runs out | counts as "leave him bound" (no failure) |

### 5.12 Accessibility

- The scene can be played with **no time pressure at all**; the major choice has no timer.
- **Content note** offered (once, at the start of the chapter, if the player turned content notes
  on): "This chapter includes the killing of an unarmed man if you choose it."
- Norse lines are subtitled with a **(N)** marker and a colour stripe; the language marker is
  also shown as text for colour-blind players.
- The **timed choice** in the bind variant follows the global "timed choices: pause / slow /
  normal" setting.
- The five seconds of silence keep a subtitle "[silence]" for deaf and hard-of-hearing players, so
  the beat is not read as a bug.
- The `cs_ch12_the_hall` memory uses a vignette, not a blur, and has no flashing fire (the
  photosensitivity setting removes the flicker entirely).

### 5.13 Reactivity

1. **Prologue:** `name_said`, `stayed_silent`, `spat_at_sigtrygg`, `pro_told_sigtrygg_gate` each
   add a line Sigtrygg remembers.
2. **Act I:** `hub_w_asked_finding` (the bite and its scar), `thor_hammer_given` (the hammer at the
   throat), `ch5_sigtrygg_almost` ("This is after"), `ch4_fought_grim` (Grim's nose).
3. **Act II:** `boar_ring` or the `charter` on the log; `a2_knows_gate_leak` (the lantern);
   `a2_baptized_*` and `a2_lied_to_wynstan` (the water question and the exposure);
   `a2_hammer_on_altar` ("Ah.").
4. **Act III:** the truce messenger's line; `a3_fen_scouts` or `a3_leofrun_warning` turn the
   ambush into a planned one.
5. **Side quests:** `sq_cliffs_lantern` (Wulfstan's three swings); `sq_hostages_protected` (Tosti:
   "if you still bite").

---

## 6. Chapter 13: The Whitestone Hill

### 6.1 Header

| Item | Value |
|---|---|
| Chapter | 13: **The Whitestone Hill** |
| Year and season | 27–28 April 884 (the week after Easter; Easter was 19 April); early spring, thaw mud, fog at dawn, no Warmth (A3-22) |
| Location ids | `hartsey_camp` (departure), `whitestone_hill` and its sub-areas `whitestone_fen_foot`, `whitestone_shoulder`, `whitestone_slope`, `whitestone_crest`, `whitestone_stone`, `whitestone_river_foot`, `whitestone_hollow`, `whitestone_fen_path` |
| Unity scenes | `L_whitestone_hill` (single scene; the battle layer `BattleDirector` streams crowd LODs), Timeline inserts in the same scene |
| Critical-path target | **35 min** (E 2, C 8, W 15, D 3, K 7) |
| Optional content | none; the war-board warns before marching: "This ends Act III. Open tasks in the Fens will close." and lists them |
| Intensity | 5 (the act's peak and the biggest battle in the game) |
| Playable character | `ulfr`; `eydis` for one duel if the player lets her fight (A3-8) |
| Checkpoints | CP13.1 hill-foot camp (eve); CP13.2 deploy; CP13.3 segment 1 start; CP13.4 segment 2 start (after the ally events); CP13.5 the champion; CP13.6 the break; CP13.7 segment 3 start |

### 6.2 Player goals and story purpose

| | |
|---|---|
| **Player goals** | Bring the King's army up the Whitestone Hill and win. Hold the wall in three segments; use what you built and who you won; beat Hrolf's champion; take the raven banner; break Hrolf's last ring at the white stone. |
| **Story purpose** | Everything in the last three acts arrives on the battlefield as an ally, an enemy or an empty place in the line. The battle ends the Danish war in the south (the Peace of Whitestone), turns Hrolf and Osric into outlaws, and sends the story north to Haldwick. |
| **What the player learns** | How much his choices weighed: every number in the order of battle is shown on the deploy screen with the choice that made it ("+3 Line Strength: the eel-traps at Sedgeholt"). |

### 6.3 Level layout

The hill is a long chalk ridge running west to east, crowned at its east end by a white standing
stone. The Danes hold the crest. Wessex comes out of the fens by night and forms on the lower
shoulder (A3-20).

| # | Sub-area | Size | Landmarks | Use |
|---|---|---|---|---|
| 1 | `whitestone_fen_foot` | 200 × 120 m | the hill-foot camp in the alders where the fens end; the punts drawn up; fires (low, hidden) | eve, speech, deploy start |
| 2 | `whitestone_shoulder` | 300 × 80 m | the Saxon line's ground; a hedge-bank (the left anchor) | deploy; your wall in segments 1–2 |
| 3 | `whitestone_slope` | 300 × 150 m | the killing ground; a sunken track; chalk showing through the turf where feet have torn it | segments 1–2; the champion's ring between the walls |
| 4 | `whitestone_crest` | 300 × 60 m | the Danish line; Hrolf's raven banner; the godi's pole of horse-skulls | the break |
| 5 | `whitestone_stone` | 40 × 40 m | the white standing stone, 4 m high | the break objective (the raven banner is moved here); segment 3 shield-ring |
| 6 | `whitestone_river_foot` | 400 × 80 m (east) | the river; the Danish ships drawn up; **Sigtrygg's Grey Ships** on the Danish left | the Kin ally event; the reserve's route |
| 7 | `whitestone_hollow` | 80 × 60 m (west of the slope) | an alder hollow; dead ground | the "archers in the hollow" tactic; the fen archers' ambush of the reserve |
| 8 | `whitestone_fen_path` | 600 m long, 3 m wide (west) | a fen path through reeds to the Danish right rear | the "fen path" tactic |

```
 N                       whitestone_crest  (Danish line, raven banner R, godi pole G)
 ^      +--------------------------------------------------------------------+   whitestone_stone
 |      |  [D][D][D][D][D][D][D][D][D][D][D][D][D][D][D]   R   G              |      ( O )  white stone
        |                                                                    |      seg 3 ring
        |                   whitestone_slope (150 m, sunken track)           |
 fen    |                        x  champion's ring between the walls        |  Danish left:
 path   |                                                                    |  SIGTRYGG'S HOUSEHOLD
 ....   |  [S][S][S][S][S][S][S][S][S][S][S][S][S][S][S]                     |  ~~~ river ~~~~~~~~~
 ....   |  hedge-bank      whitestone_shoulder (Saxon line)                  |  GREY SHIPS  > > >
 ....   +--------------------------------------------------------------------+  Danish ships
 ....  whitestone_hollow (alders)                                               reserve's route
        (archers / fen archers)        whitestone_fen_foot (camp, punts, fires)   along the river foot
                                         P  start
```

### 6.4 Beat sheet

| # | Beat | Type | Min | What happens | Systems | Assumptions |
|---|---|---|---|---|---|---|
| 1 | The march; the eve; the speech | K 1, D 2 | 3 | `cs_ch13_march` (the army poles out of Hartsey at dusk; variants: the bell, the baptism exposure, Wynstan's leave); the **eve scene** at the hill-foot camp (one scene by priority, 6.8); at first light, **the speech** (`dlg_ch13_speech`, key choice of register) | CutscenePlayer, DialogueRunner | cutscene 60 s; eve ~100 words + 1 key choice (30 s) = 1; speech ~70 words + key choice (30 s) = 1 |
| 2 | Deploy | E 2 | 2 | walk the line in the half-dark with the companions at your side (barks: who is in your section); the **deploy table**: formation and opening tactic (and Thrand, if recruited); the order-of-battle screen shows every number and why | BattleDirector (deploy UI), walk-and-talk | walk 120 m at 1.5 m/s with stops ≈ 1.3 min; deploy table ≈ 40 s |
| 3 | Segment 1: the clash on the slope | W 5 | 5 | the Danes come down the hill; javelins; the clash; berserker charges; the godi | ShieldWallDirector, BattleDirector | huge wall segment 4.2 × 1.2 = 5 |
| 4 | Four ally events | K 3 | 3 | Kin, Folk, Church, Crown, each a positive, middle or negative version (6.6); the Grey Ships' horn is blown by the player | CutscenePlayer (Timeline inserts), BattleDirector (meter changes shown on screen) | 4 × 45 s = 3 |
| 5 | Segment 2: hold the centre; the parley | W 5, D 1 | 6 | fresh hirdmen push; at 2:00 the walls stand off for the **parley** with Arnbjorn (Army ≥ 10) or **Hrolf's taunt** (Army < 10) | ShieldWallDirector, DialogueRunner (parley), BattleDirector | segment 5; parley ~3 rounds × 20 s + ~50 words ≈ 1 |
| 6 | The champion and the break | C 8 | 8 | **the champion's duel** in a ring of spears between the walls (Thorkel, Bjarki or Eydis; play as Eydis if she fights for you); then **the break**: the walls dissolve into open melee; fight up to the crest and cut down the raven banner | CombatDirector (holmgang rules), BattleDirector | duel 2.5 × 1.4 = 3.5; break melee 3.6 × 1.25 = 4.5 |
| 7 | Segment 3: rout or rally | W 5 | 5 | Hrolf rallies his hirdmen into a shield-ring round the white stone; the Danish reserve comes up from the river unless the fen archers stopped it; break the ring; **chase or let go** | ShieldWallDirector, BattleDirector | 4.2 × 1.2 = 5; the choice inside the segment's last 20 s |
| 8 | Victory; the Peace of Whitestone | K 1.5, D 2.5 | 4 | `cs_ch13_victory` (90 s): the slope after the battle; Hrolf and Osric flee north; noon at the white stone; Arnbjorn's arm-ring and the outlawing. Then the **playable Peace** (`dlg_ch13_peace`): the player walks the 40 m from the stone to the King's pen and the river bank and plays the scene: the **translation choice**; the prisoners (Sigtrygg walks free, or the Grey Wolf is given); Leofrun's news brought by a messenger at a run; the borrowed boats going home; Eadric's margin line (and, if `a3_writ_torn`, his line about the writ) | CutscenePlayer, DialogueRunner (walk-and-talk + dialogue camera), PlayerController | cutscene 90 s; ~225 words ÷ 150 wpm = 1.5 min + 10% acting = 1.65 + 1 ordinary choice 10 s + the 40 m walk at 1.5 m/s (27 s, lines continue while walking) ≈ 2.3 → 2.5 D. The v1 act summary (JournalService) is now an optional, skippable screen that is **not counted** (audit F8) |
| | **Total** | **E 2, C 8, W 15, D 5.5, K 5.5** | **36** | | | |

**Why 36 (audit F1, pass 2).** v1 ended the act with a 180 s cutscene that held the Peace, the prisoners,
Leofrun's news and an act summary: 3 minutes of watching after 31 minutes of battle. The Peace is now
something the player does (walks to the pen, chooses the words, sees who comes out), and the act summary is
not counted. The chapter grows by 1 minute of real dialogue; the budget row is rounded to E 2, C 8, W 15,
D 5, K 6 = 36 (playtime-budget.md).

**Branch check.** Every route plays all eight beats. Branches swap content of equal length: the
eve scene (one of five, each ~1 min), the four ally events (always four × 45 s), parley or taunt
(~1 min either way), the champion (same duel rules). Every route is 36 ± 1 min (section 9).

### 6.5 Order of battle

All numbers are shown on the deploy screen with their source. Meters run 0–150 (Line Strength) and
0–100 (Morale).

**Your army.**

| Source | Line Strength | Morale | Flag or system |
|---|---|---|---|
| Base: the King's men and the fen-levy | 70 | 60 | — |
| Camp pegs, +3 each (3 on the critical path, up to 8) | +9 to +24 | — | `a3_camp_strength` |
| Heart peg | — | +5 | C1 `a3_task_5` |
| How we fought the winter: burh | +6 | +10 (fyrd drilled) | `a3_war_way` = `burh` |
| The camp betrayed (men lost) | −5 | — | `a3_camp_betrayed` |
| The bell of St Botwine rings as you march | — | +5 | `a3_bell_returned` |
| Fen volunteers (the King's promise) | — | +5 | `a3_eel_payment` = `promise` |
| The speech | — | +10, +5 more if the register suits your army (6.8) | `a3_speech_register` |
| Eydis's crew (deserted) | +5 | — | `sq_eydis_deserted` |
| Outlaw bows (one volley at segment 2 start) | — (Enemy −5) | — | `sq_ferry_recruited` |
| Ally events | 6.6 | 6.6 | 6.6 |
| Companions in your section | combat doc 2.6 abilities: Beornoth "Hold!" (+15 Line Strength once per segment), Eydis "Hook the shield" (Push +20% for 10 s), Cuthwine "Eyes on the reserve" (its arrival shown 30 s early), Cenwulf "Fill the gap" (auto-fills one gap per segment), Thrand "Berserk Charge" (6.5 note) | | `sq_wager_won` / Crown Honoured, `a3_eydis_at_whitestone`, `ch5_spared_scout`, `cenwulf_bought`, `sq_raven_recruited` |

**The Danish army.**

| Source | Enemy Line Strength | Enemy Morale | Flag or system |
|---|---|---|---|
| Base: Hrolf's army and its allies | 100 | 70 | — |
| How we fought the winter: raid | −6 | — | `a3_war_way` = `raid` |
| C2 raids done, −3 each | 0 to −9 | — | `a3_boat_raid_1..3` |
| Army Hostile | +1 berserker each segment | — | 3.8 |
| Army or Kin Blood-Enemy | +10 in segment 2 | — | 3.8 |
| Kin event (Grey Ships) | −15 (turned) / −8 (stand off) / +10 (fight for Hrolf) | −15 (turned) | 6.6 |
| Parley success | −40 | −30 | `a3_parley_success` |
| The godi chanting (unless interrupted) | — | +2 per second | combat doc |
| The raven banner cut down (end of the break) | — | −40 | always |
| The Danish reserve | +15 at segment 3 start (segment 2 if Folk Hostile); none if `a3_fen_archers` | +10 | 6.6 |
| Thrand's charge (if sent) | −10 in segment 3 | −10 | `sq_raven_recruited`; `a3_thrand_dead` |

**Thrand.** If recruited (SQ17), the deploy table asks: **send Thrand first at the stone** (he
breaks the ring in segment 3, Enemy Line Strength −10 and Morale −10, and dies doing it:
`a3_thrand_dead`) or **keep him at your side** (he fights as a companion and lives). The choice is
ordinary (10 s) and inside the deploy minutes.

**The margin.** At the end of segment 3: score = your Line Strength + your Morale − Enemy Line
Strength − Enemy Morale. `a3_whitestone_margin` = `crushing` (≥ 60), `clear` (0–59) or `narrow`
(< 0). The battle is always won (story); the margin sets Act IV's starting troops (section 8) and
one line in the victory cutscene. Expected spread from the faction model: ~25% crushing, ~50%
clear, ~25% narrow.

### 6.6 The battle, segment by segment

Each segment is 4.2 minutes on a first try (budget 1.5). Times are from the segment's start.
Segment results carry forward (3.6): a bad segment never fails the battle; a wall break (Line
Strength 0) becomes a 30 s open melee and the wall reforms at 25.

**Deploy (beat 2) choices.**

| Choice | Options | Effect |
|---|---|---|
| Formation (ordinary) | **Deep** (eight ranks) / **Wide** (four ranks, overlap their flank) / **Wedge** (the swine-head, you at the point) | Deep: your Line Strength loss −20%, Push −10%. Wide: Enemy Morale −10 at the start, +1 gap event per segment. Wedge: Push +20%, your Line Strength loss +15%. Sets `a3_formation` |
| Opening tactic (ordinary) | **Stakes** (needs `a3_forge` spears/both) / **Archers in the hollow** (needs the Arrows peg or SQ13 outlaws) / **The fen path** (needs `a3_war_way` = `fen` or `a3_fen_scouts`, and not Folk Blood-Enemy) / **Hold and pray** (always) | Stakes: enemy Push −20% for the first 60 s. Archers: Enemy Line Strength −5 in the first 60 s and the reserve's arrival delayed 60 s. Fen path: a flank group hits the Danish right at 2:00 of segment 1 (Enemy Line Strength −8, Morale −10). Hold: +5 Morale. Sets `a3_tactic` |
| Thrand (only if recruited) | send him first / keep him at your side | above |

**Segment 1: the clash on the slope** (W 5)

| Time | Event | Player's job |
|---|---|---|
| 0:00 | Danish horns; the Danish line comes down the slope (downhill: their Push +10% for 60 s) | Brace |
| 0:40 | the javelin call: "Throw!" | throw on the call (G); a good volley −3 Enemy Line Strength |
| 1:00 | the clash | the wall rhythm (Brace / Stab / Shove / Hook) |
| 1:45 | **berserker charge** #1 (combat doc 3.0 rule) | Fill the gap or lose 10 Line Strength |
| 2:00 | fen path tactic hits (if chosen) | — |
| 2:30 | the **godi** starts chanting behind the Danish wall | interrupt with a throw or "Throw!" |
| 3:10 | berserker charge #2 (Normal and up); the raven banner comes forward | Fill the gap |
| 3:40 | the Danish push | Shove at the Push Bar's peak |
| 4:12 | horns: both lines draw back a few paces to breathe | segment ends (CP13.4 after the ally events) |

**Ally events (beat 4).** Four Timeline inserts in this order, each 45 s, each changing the meters
on screen as it ends.

| Event | Positive version | Middle version | Negative version |
|---|---|---|---|
| **Kin: the Grey Ships** | `a3_sigtrygg_forgiven`: the player is prompted to **blow Sigtrygg's horn** (press within 5 s, else it is blown automatically); on the river, the Grey Ships' oars stop, then reverse, and they land on Hrolf's left; `a3_grey_ships_turned`; Enemy LS −15, Morale −15. If `bond.eydis` ≥ 3, Eydis comes ashore with them (`a3_eydis_at_whitestone`) | `a3_sigtrygg_rejected`, or `a3_sigtrygg_released` = `before`: the Grey Ships push off from the bank and lie out on the river, oars up. Neither side. Enemy LS −8 | `a3_sigtrygg_killed`, or captive and not released: the Grey Ships land on Hrolf's left **to fight you**. Killed path: Eydis on the prow with her father's shield. Enemy LS +10 |
| **Folk: the fen** | Folk ≥ 40: Mildgyth's archers rise out of the alder hollow and shoot the Danish reserve on the river path (`a3_fen_archers`): no reserve in segment 3 | Folk 10–39: fen-men in your line beat their eel-spears on their shields; +5 Morale. Folk −39 to 9: Mildgyth on a punt at the fen edge, watching: "We showed you the path. That's what you paid for." No change | Folk ≤ −40: a fen-man is seen leading the Danish reserve along the river path: it arrives in segment 2 (+15 Enemy LS) |
| **Church: the relics** | Church ≥ 40: monks carry the reliquary of St Botwine (or the abbey's relics) up the hill singing, Wynstan at their head if he is still with you (`a3_relics_carried`): +20 Morale; fyrdmen never flee | Church −39 to 39: Aethelhard blesses the line from horseback: +5 Morale | Church ≤ −40, or `a3_baptism_exposed`: Aethelhard blesses the line and rides past you without looking; fyrdmen waver (flee when Morale < 40) |
| **Crown: the King** | Crown ≥ 40: the royal huscarls march to the centre and lock shields with yours (`a3_huscarls_held`): +20 Line Strength | Crown −39 to 39: Eadric rides the line (+5 Morale); if `a2_saved_king`, he dismounts and takes a place in the wall himself (+10 Morale instead) | Crown ≤ −40: the King keeps his huscarls back as his own guard; Beornoth: "He's put you where he can see you." Your Line Strength loss +10% in segment 2 |

`sq_ferry_recruited` adds an outlaw volley (Enemy LS −5) at the start of segment 2 on every route
(Wulfmaer's or Black Ceadda's bark). `sq_eydis_spy` shows the berserker charges' timing 10 s early in
segments 2 and 3 (Eydis's warning).

**Segment 2: hold the centre** (W 5, D 1)

| Time | Event | Player's job |
|---|---|---|
| 0:00 | the walls close again; outlaw volley (if any) | Brace |
| 0:30 | **fresh hirdmen** in mail push at the centre (Enemy Push +15%) | Shove; Hook their shields |
| 1:20 | berserker charge | Fill the gap |
| 2:00 | **the parley** (Army ≥ 10): Arnbjorn walks out between the walls on two sticks; both lines stand; 3 rounds (6.9). **Or Hrolf's taunt** (Army < 10) from the crest; the player answers (one ordinary choice: Morale +5 / Enemy Morale −5 / nothing) | the argument |
| 2:30 | parley success: half the Danish line turns its shields round and walks off the hill behind Arnbjorn (Enemy LS −40, Morale −30) (`a3_parley_success`); otherwise the push resumes | — |
| 3:30 | the last push | Shove |
| 4:12 | Hrolf's voice from the crest: "A champion! Who will stand for Hrolf?" Segment ends | — |

**The champion and the break (beat 6)** — 6.7.

**Segment 3: rout or rally** (W 5)

| Time | Event | Player's job |
|---|---|---|
| 0:00 | Hrolf's hirdmen lock into a **shield-ring** round the white stone (a ring, not a line: the wall layer's "curved enemy wall" variant) | re-form your wall and advance |
| 1:00 | the **Danish reserve** comes up from the river foot (+15 Enemy LS), unless `a3_fen_archers` | Cuthwine shows it 30 s early if he is with you |
| 1:30 | Thrand's charge (if sent): he breaks the ring on one side and dies | — |
| 2:30 | the ring tightens; the godi's last chant | interrupt |
| 3:30 | the ring breaks; Danes run downhill toward the ships | — |
| 3:50 | **ordinary choice (10 s): chase or let them go** | chase: `a3_chased_rout`, `Army +5`, `Folk −3`, `Crown +3`; you see Hrolf and Osric reach a ship. Let go: `a3_let_them_go`, `Folk +5`, `Church +5`, `Army −2` |
| 4:12 | segment ends; `cs_ch13_victory` | — |

### 6.7 The champion and the break

**The duel** (C 3.5: 2.5 × 1.4). Holmgang rules (act1): a cloak pegged out inside a ring of
spears between the walls; three shields each; first heavy hit that draws blood on the cloak, or a
yield.

| Champion | When | Moveset | Notes |
|---|---|---|---|
| **Thorkel Long-Arm** (`thorkel_long_arm`) | `bjarki_dead` or `bjarki_spared`, and not the kill path | long-hafted bearded axe: the longest reach in the game; slow; a hooking pull that tears shields | "Ever see a man's arm reach a whole spear past his shield? Watch." |
| **Bjarki** (`bjarki`) | `lost_to_bjarki`, not the kill path | Act I Bjarki, faster, with a second feint | "Again, Sigtrygg's pup? This time there's a whole army watching." If you win and spare him: **BJARKI:** "Now we're even." |
| **Eydis** (`eydis`) | `a3_sigtrygg_killed` (A3-7) | her own: spear and small shield; fast; she never yields | cannot die: when beaten, Kin hirdmen drag her back across the line; no kill option; she says her vow (6.8) |

**Eydis fights for you** (A3-8) if `a3_eydis_at_whitestone` (`sq_eydis_deserted`, or she came
ashore with the turned Grey Ships). She steps into the ring before you: **EYDIS:** "Let me. Hrolf
sent men to kill my father under a truce. This one's mine." Ordinary choice: **let her** (the
player plays Eydis: `a3_eydis_dueled_champion`) or **"No. I'm the one he called for."** (play as
Ulfr). Production fallback: if the second controller is cut, the player fights the champion's
second (a hirdman, same 3.5 min) while Eydis's duel plays beside him as AI.

**Yield.** Thorkel and Bjarki yield when beaten: ordinary choice **spare** or **kill**
(`a3_champion_killed`: `Army +5`, `Church −3`; spare: `Army +2`, `Kin +2`). **Losing the duel**
offers retry from CP13.5 (the 1.4 factor), or **"Fight on"**: the champion wins, your Morale −20,
Enemy Morale +10, the player starts the break with a Cracked-ribs wound (`a3_duel_lost`).

**The break** (C 4.5: 3.6 × 1.25). Both walls dissolve into open melee across the slope. Objective:
reach the crest and **cut down Hrolf's raven banner** (now planted at the white stone). Three
pushes of 2–4 Danes each (raiders, one hirdman, one berserker) with companions fighting beside
you; the banner-guard (2 hirdmen) at the stone. Cutting the banner (hold 3 s) drops Enemy Morale
−40 and starts segment 3. Skald: one push fewer. Berserker: + a godi buffing the banner-guard.

### 6.8 Dialogue scenes and key lines

| Id | Participants | Lines (target) | Choice points | Notes |
|---|---|---|---|---|
| `dlg_ch13_eve_plea` | Eydis, PLAYER (Eadric arrives if the plea goes to him) | 10 | 1 key | priority 1: `a3_sigtrygg_captive` |
| `dlg_ch13_eve_vow` | Eydis, PLAYER | 6 | 1 ordinary | priority 2: `a3_sigtrygg_killed` |
| `dlg_ch13_eve_eydis` | Eydis, PLAYER | 6 | 0–1 | priority 3: `sq_eydis_deserted` |
| `dlg_ch13_eve_leofrun` | Leofrun, PLAYER | 6 | 1 ordinary | priority 4: `a2_saved_leofrun` |
| `dlg_ch13_eve_wynstan` / `_beornoth` | Wynstan (if still with you), else Beornoth | 6 | 0 | priority 5 |
| `dlg_ch13_speech` | PLAYER, the army (barks) | 3 lines per register (4 registers) | 1 key | below |
| `dlg_ch13_peace` | Eadric, Arnbjorn, PLAYER, Sigtrygg / Kolbeinn, a messenger (Leofrun's news) | ~16 (~225 words) | 1 ordinary (the translation) | beat 8; playable at the white stone; below |
| `dlg_ch13_parley` / `dlg_ch13_taunt` | Arnbjorn or Hrolf, PLAYER | 6.9 | 3 rounds / 1 ordinary | inside segment 2 |
| `bark_ch13_wall` | companions, Danes, fyrd | ~60 barks | 0 | segment callouts (who says what by who is in your section) |

**`dlg_ch13_eve_plea`** (priority 1: Sigtrygg is the King's prisoner). Eydis comes to the
hill-foot camp at dusk under a white shield, alone.

> **EYDIS (N):** I came under a white shield. My father taught me that. *(beat)* He's in your
> King's pen with his hands tied like a thrall. Whatever he did sixteen years ago, he's my father,
> and he's yours, whatever you call him now. I'm asking. I don't ask.
> `▶ KEY CHOICE`
> 1. **"Come with me. We'll ask the King together."**
>    `[FLAG: a3_pleaded_for_sigtrygg]`. Succeeds if Crown ≥ 40 **or** `a2_saved_king` **or**
>    `a3_sigtrygg_unbound`:
>    **EADRIC:** *(looking at Eydis a long time)* He untied himself on the ice and fought for my
>    man, I hear. *(or: You carried me out of a fire. I suppose I owe you a Dane.)* Take him. If
>    his ships are on that river tomorrow, they lie still. → `a3_sigtrygg_released` = `before`,
>    `Kin +15`, `Crown −5`.
>    Fails otherwise: **EADRIC:** After the battle. If we're alive, we'll talk about who owes whom.
>    → `a3_sigtrygg_released` = `peace` (A3-10), `Kin +5`.
> 2. **"The King will judge him. That's what I chose."**
>    **EYDIS:** *(nodding slowly, exactly like her father)* Then I'll see you on the hill. →
>    `Kin −10`, `a3_sigtrygg_released` = `peace`.
> 3. **"Not tonight. I'll speak for him after the battle. I swear it."**
>    `[FLAG: a3_pleaded_for_sigtrygg]` **EYDIS:** Swear on something you still believe in. *(she
>    waits)* `{IF thor_hammer_given AND NOT a2_hammer_on_altar}` *(the PLAYER touches the hammer)*
>    Good enough. `{ELSE}` *(the PLAYER holds out his sword hand, empty)* That'll do. I know where to
>    find it. `{/IF}` → `a3_sigtrygg_released` = `peace`, `a3_sworn_to_eydis`, `bond.eydis +1`,
>    `Kin −5` (the Kin wanted him freed tonight, not a promise). **No Oath-Token is spent**: tokens are
>    only the oaths of Eadwulf's old men (story bible 4.4, C18). The vow is kept or broken at the Peace
>    (`dlg_ch13_peace`, Sigtrygg walks free there) and Eydis names it at the Ch 14 muster.

**`dlg_ch13_eve_vow`** (priority 2: the kill path)

> **EYDIS (N):** *(at the edge of the firelight, under the white shield, not coming closer)*
> Kolbeinn told me. He cried telling it, and I hit him for crying. *(beat)* Two shields down,
> brother. That's what we used to say in the yard, remember? Two shields down and the third one is
> your skin.
> `▶ ordinary choice`: "I'm sorry." / "He told me to be quick." / *(say nothing)*
> **EYDIS (N):** *(to any)* I'm going to kill you for it. *(she turns away)* Not tomorrow. Tomorrow
> Hrolf wants me to stand in a ring of spears and lose to you, so his men see I'm still his. I
> won't lose on purpose. *(beat)* But not tomorrow.
> `{IF a3_grey_wolf_taken}` **EYDIS (N):** And you took his axe, too.
> Sets `a3_eydis_champion_foe`; `bond.eydis` → 0.

**`dlg_ch13_eve_leofrun`** (priority 4). Decides `a3_leofrun_went` / `a3_leofrun_taken` (A3-13).

> `{IF sq_letters_told_truth OR a3_told_leofrun_truth}` **LEOFRUN:** When this is over, I'm going
> home. To Haldwick. I want him to look at me while I ask him why. *(the PLAYER's choice:)*
> "Wait for me. We'll go together." / "Don't. He'll use you." / "I'll be right behind you."
> **LEOFRUN:** *(to any)* You'll be busy dying on a hill. I won't. *(she does not wait: during the
> battle she takes a punt north; `a3_leofrun_went`; her letter is read in `dlg_ch13_peace`)*
> `{ELSE}` **LEOFRUN:** You've been looking at me like that again. As if you know something.
> *(the PLAYER's choice:)* tell her now (she does not believe it in time: `a3_told_leofrun_disbelieved`, still
> `a3_leofrun_taken`; A3-31. She learns it for herself in Ch 15–16) / "After the battle. I swear." **LEOFRUN:** After,
> then. *(Osric's men take her from the infirmary during the battle: `a3_leofrun_taken`.)*

Not saved in Ch 10: she is in Osric's tent already and flees north with him (`a3_leofrun_taken`);
on that route the eve slot falls through to priority 5.

**`dlg_ch13_speech`** (first light; the player stands on a cart at the hill foot). Key choice of
register (`a3_speech_register`), 30 s. Each register is three lines. **The King's writ** is nailed to
the cart (shown in `cs_ch13_march`, 6.10): every Dane taken on the hill is to be hanged. The fourth
register answers it.

> **In Norse, to the Danes in your army** (`dane`; +5 more Morale if Kin ≥ 10 or `sq_eydis_deserted`
> or `sq_raven_recruited`):
> "Look up the hill. Those are the men who broke a truce on the ice. Hrolf's oath is worth what his
> silver is worth, and his silver is Osric's. *(beat)* Today we find out what a Saxon penny buys."
>
> **In English, to the King's men** (`saxon`; +5 more Morale if Crown ≥ 10):
> "Six months ago they burned Cyneburh with your King asleep in it. He is standing at the bottom of
> this hill with you this morning. *(beat)* Let's show him why he was right to wake up."
>
> **Plain, to everyone, both tongues in turn** (`both`; +5 more Morale if Folk ≥ 10):
> "I don't care what tongue you pray in or who your grandfather was. You've eaten the same eels and
> frozen on the same ice as me all winter. *(beat)* Walk up the hill with me, and we'll all be
> warm by noon."
>
> **Tear up the writ, in both tongues** (`writ`; `a3_writ_torn`, `Crown −25`, `Army +5`; +10 Danish
> Morale, −5 fyrd Morale unless Folk ≥ 40):
> *(He pulls the King's writ off the cart and holds it up.)* "This says every Dane we take today
> hangs. *(he tears it once, then again)* Half of you were Danes last spring. *(beat, in Norse)* A man
> who throws down his shield on this hill walks home. My word, not the King's."
> **BEORNOTH:** *(quietly, below the cart)* He'll hear of that by noon. **PLAYER:** Good.

**Army barks after the speech** confirm the register (Danes bang shields for Norse, fyrdmen cheer
for English, fen-men laugh at "warm by noon").

### 6.9 The parley, line by line

Arnbjorn walks out between the walls on his two sticks. **ARNBJORN (N):** "Sigtrygg's foster-son.
I remember you at the Thing. Talk, then. Both armies are listening, and my legs are old."

| Round | Arnbjorn asks | Arguments (strength) |
|---|---|---|
| 1 | "Why should the Army leave the field?" | **Show the raven arm-ring.** "Hrolf's oath-man broke a truce on the ice and died wearing this." (**strong**: always held after Ch 12) / **Osric's pennies.** "This war is paid in Osric's coin. You're fighting a Saxon's grudge." (**fair**; **strong** if `knows_osric_traitor` and the `charter`) / "Danes and Saxons both die here for nothing." (**weak**) |
| 2 | "Why should the Army trust a man of two peoples?" | `ch5_shouted_warning`: "At Ashby I shouted a warning to Danes when I could have let them die." (**strong**) / `argued_against_war`: "At the Thing I told you what this war would cost. Count the dead." (**strong**); `argued_for_war`: "I argued for this war. I was wrong. A man who says so is worth hearing." (**fair**) / translation: "I've never twisted a word between your tongue and theirs." (**strong** if `a2_translated_straight` and (`ch2_translated_true` or `ch5_translate_true`); **fair** otherwise) / **Honeyed Words** (skill): "Because I'm the only man on this hill both kings will listen to." (**strong**) |
| 3 | "And what does the Army get?" | "Land north of the old road, under a peace this King will swear." (**strong** if Crown ≥ 40 or `a2_saved_king`; **fair** otherwise) / `bjarki_spared`: "Ask Bjarki what my word is worth." **BJARKI (N),** *from the Danish line:* "He let me live with a whole field watching. His word's good." (**strong**) / "Your lives." (**weak**) |

**Success** (two strong, or one strong with Army ≥ 40):

> **ARNBJORN (N):** *(a long look along both walls)* Hrolf broke a truce. Osric pays for his war.
> And this one has never lied to me in either tongue. *(louder, to the Danes)* I'm an old man, and
> I'm going home to plant barley. Who's coming? *(Half the Danish line turns its shields round.)*

**Failure:**

> **ARNBJORN (N):** You talk well, Sigtrygg's boy. Not well enough. *(he goes back up the hill)*

**Hrolf's taunt** (Army < 10), from the crest:

> `{IF a3_sigtrygg_killed}`
> **HROLF (N):** Sigtrygg's pup! I'd have sent you a better champion, but you've already killed
> the only Dane who ever loved you. Come up and get me!
> `{ELSE}`
> **HROLF (N):** Sigtrygg's pup! I'd have sent you a better champion, but the old man's still
> hiding in his ships, so you'll have to settle for me. Come up and get me!
> `{/IF}`
> `▶ ordinary choice`: answer in Norse ("Come down, then. Bring Osric's silver; you'll need it for
> your pyre.") → Enemy Morale −5 / answer in English for your men ("He's frightened. Listen to him
> shouting.") → Morale +5 / say nothing → none.

(Two complete lines, one per branch; voice records both. v1 joined a "killed" line and a "not killed" ending into one sentence that made no sense on either path; audit F16.)

### 6.10 Cutscenes

| Id | Length | Type | Shot outline |
|---|---|---|---|
| `cs_ch13_march` | 60 s | Timeline | 1. Hartsey at dusk; the whole camp poling out in a long line of punts; card: "Chapter 13: The Whitestone Hill. April 884." 1b. (8 s; shots 1 and 5 are each 4 s shorter to make room) At the hill-foot camp Beornoth nails a sealed parchment to the speech cart: "The King's writ. Every Dane taken on that hill hangs." A Danish spearman of your own army reads the faces around him (sets up the fourth speech register, 6.8). 2. `{IF a3_bell_returned}` from Sedgeholt the bell of St Botwine rings, and fen-women stand on the stilts to watch (+5 Morale shown). 3. `{IF a3_baptism_confessed AND NOT a3_baptism_told_bishop}` Aethelhard, blessing the punts, stops at yours: "Brother Wynstan does not lie to me. I asked him." He blesses the next punt and not yours. (`a3_baptism_exposed`, `Church −30`.) 4. `{IF a3_wynstan_left}` the PLAYER's bedroll; Wynstan's corner of the bishop's tent empty; a letter on wax: "I followed you for a year because I thought God had a use for you. I still think He has. I don't think it's me. Go with God, whichever one is listening." 5. Night: the punts ground in the alders at the hill foot; above, the Danish fires along the crest like a necklace. |
| `cs_ch13_ally_*` (×4, each with 3 versions) | 45 s each | Timeline | as 6.6; each ends on the meters moving, labelled ("+20 Line Strength: the King's huscarls") |
| `cs_ch13_champion` | inside the duel's minutes (15 s intro) | Timeline | the walls open a space; spears are driven into the turf in a ring; the cloak is pegged out; the champion steps in |
| `cs_ch13_victory` | 90 s | Timeline | 1. The slope, after: the white stone splashed, the raven banner in the mud (15 s). 2. On the river: a ship pulling away north; in its stern Hrolf, his arm round a mast, and Osric in green, not looking back (`{IF a3_chased_rout}` the PLAYER on the bank, too late, a spear's throw short) (25 s). 3. Noon: at the white stone, Eadric and Arnbjorn (or, if the parley failed, Arnbjorn brought down from the crest under a white shield); both armies drawn up either side (20 s). 4. Arnbjorn holds up Grim's raven arm-ring: "The man who broke a truce is no Dane of ours." Hrolf and Osric are declared outlaws by both kings' men (A3-12) (30 s). Hands off to `dlg_ch13_peace` on the same spot. |

**`dlg_ch13_peace`** (beat 8, D 2.5; playable). The camera stays at shoulder height; the player can walk
the 40 m between the white stone, the King's pen and the river bank, and each part plays where he stands.
Lines in order; the bracketed counts are spoken words.

| Part | Where | What is said and done | Words |
|---|---|---|---|
| 1. The terms | the white stone | **EADRIC:** "Tell him: the old road is the line. North of it, his law. South of it, mine. Any man who crosses it with a spear is outlaw to us both." The PLAYER translates: **ordinary choice** (`a3_peace_translation`): say it straight (`Army +5`, `Crown +5`) / soften the King's words for the Danes ("...any man who crosses it *to make war*...": `Army +10`, `Crown −5`) / sharpen them ("...and the King will come north to hang him himself": `Crown +10`, `Army −10`). **ARNBJORN (N)** answers each in one line ("Plain. Good." / "You've made that kinder than he said it. I'll pretend I didn't notice." / "Then he'd better bring a long rope.") | ~70 |
| 2. The prisoners | the King's pen | `{IF a3_sigtrygg_released = peace}` the gate opens; Sigtrygg walks out to his ships; he and the PLAYER look at each other across the field. `{IF a3_pleaded_for_sigtrygg OR a3_sworn_to_eydis}` he nods; `{IF a3_sworn_to_eydis}` **EYDIS (N)**, from the boats: "You kept it. I'll remember that longer than I'd like." `{IF a3_sigtrygg_forgiven}` instead Sigtrygg comes up from the boats with Kolbeinn and holds out the **Grey Wolf**: "The axe is tired of me." (`a3_grey_wolf_given`). `{IF a3_writ_torn}` **EADRIC**, watching Danish prisoners file out unhanged: "You tore up my writ in front of my army. *(beat)* Nobody has hanged. I haven't decided yet whether to thank you." | ~60 |
| 3. Leofrun's news | walking to the river bank | a fen-boy (or Cudda) at a run with news: `{IF a3_leofrun_went}` her letter, which the PLAYER reads aloud in her words: "I've gone to ask him why. Don't follow me. You will anyway." `{IF a3_leofrun_taken}` **BEORNOTH**, out of breath: "The infirmary. Osric's men. They took the girl." (not saved in Ch 10: the PLAYER sees the cloaked girl beside Osric in the ship's stern from the bank; one line: "Leofrun.") | ~40 |
| 4. The boats and the margin | the river bank | `{IF a3_boats_how = oath}` fen-men pole the borrowed boats home, every one (`Folk +5`); Mildgyth: "Every one. I counted." Then Eadric's margin line: crushing: "They'll sing this one." / clear: "We won. Count the dead later." / narrow: "Another day like this and there'll be nobody left to sign anything." The PLAYER's last line looks north: "He's going home. So am I." Fade; card: "Act III ends." | ~55 |
| | | **Total** (one branch of each part) | **~225** |

After the card, the **act summary** (camp strength, the Sigtrygg outcome, ally events, the margin) is offered
as an optional journal screen (skip with one button; not counted in the budget: audit F8).

### 6.11 Side content and companion moments

No side content opens (act finale). **Companion moments inside the battle** are barks by who is
in your section: Beornoth roaring the drill; Eydis (if with you) counting shields in Norse;
Cuthwine calling the reserve; Cenwulf praying in the wall; Thrand singing to the ravens; Wynstan
(if present and Church ≥ 40) carrying the reliquary, terrified, not stopping. After the victory,
before the card, each living companion has one line (5 s each, spoken as the player walks to the river bank in `dlg_ch13_peace` part 4; inside its walking time).

### 6.12 Failure states and retries

| Moment | Failure | Result |
|---|---|---|
| Any segment | player dies | retry from the segment checkpoint; meters restored to the segment start |
| Any segment | Line Strength 0 | 30 s open melee; survive it and the wall reforms at 25 (no failure) |
| The parley | lost | not a failure; the battle continues |
| The champion | lost | retry from CP13.5, or "Fight on" (6.7) |
| The break | player dies | retry from CP13.6 |
| Segment 3 | the reserve arrives | not a failure; harder ring |
| Ally events | — | none; they always play |

### 6.13 Accessibility

- **Wall assist** (act1): Brace and Stab timing windows widened; auto-Brace option; the Push Bar
  can show a text cue ("NOW") as well as colour.
- **Battle readability:** Danish shields charcoal with a raven shape, yours blue with a cross or
  wolf shape (shape as well as colour); berserkers marked with a red outline **and** an icon.
- **Ally events** are skippable after the first viewing but their meter changes still show as a
  text summary.
- **Camera shake** and **crowd noise** have their own sliders; the horn prompt and timed choices
  follow the global timed-choice setting.
- **Playing as Eydis:** a 10 s control card before the duel; the same button layout as Ulfr; the
  fallback (fight the second) is selectable in Accessibility as "play as Ulfr in all duels".
- **Subtitles** for barks show speaker names and a (N) marker; the speech register choice is
  shown in both languages.

### 6.14 Reactivity

1. **Every faction** has its own ally event with three versions (6.6), and tiers add the reserve,
   the fyrd's wavering and the huscarls.
2. **The Sigtrygg outcome** changes the eve (plea or vow), the Kin event, the champion (Eydis on
   the kill path), and the victory (the Grey Wolf or the released prisoner).
3. **Ch 11 choices** set numbers: `a3_war_way`, the bell, the eel promise, the boats oath, the camp
   betrayal, the fen scouts (tactics), `a3_camp_strength`.
4. **Act I** reaches the hill: `lost_to_bjarki` (champion), `bjarki_spared` (parley), `argued_*`,
   `ch5_shouted_warning`, translations (parley), `thor_hammer_given` (Eydis's oath).
5. **Act II:** `a2_saved_king` (Eadric in the wall; the plea), `a2_saved_leofrun` and the truth
   (Leofrun went or was taken), `a2_baptized_false` + `a2_lied_to_wynstan` (exposure).
6. **Side quests:** SQ13 outlaws (volley), SQ15 Eydis deserted or spy, SQ17 Thrand, SQ14 and SQ18
   (Wynstan's state), `sq_wager_won` (Beornoth in your section).

---

## 7. Act III side content and companion moments

Side quests SQ13–SQ18 total **80 min** (typical 48) and activities C1–C4 total **34 min**
(typical 17; C4 grew from 6 to 10 min in audit pass 2), exactly the budget (4.2, 4.3). Each table below sums to the quest's budget
minutes; where a quest has two routes, both are shown and both stay within ±15%.

### 7.1 SQ13 The Ferryman's Toll (`sq_ferry`) — 13 min (E 3, C 3, D 5, K 1, I 1)

| Item | Value |
|---|---|
| Opens | after Ch 11 (both hub states) |
| Giver | Beornoth at the war-tent: "Three of the King's messengers turned back at the Crossings this week. One came back without his boots." |
| Where | `fen_crossings` (the old causeway and ferry ropes, west) |
| Leader | **Wulfmaer** if `spared_saxon_boy` (`sq_ferry_wulfmaer`); **Black Ceadda** if `killed_saxon_boy` |
| Take-up | 70% (budget) |

| # | Beat | Type | Min | Notes |
|---|---|---|---|---|
| 1 | Beornoth's ask | D 1 | 1 | ~100 words |
| 2 | The toll-rope at the Crossings reach | E 2 | 2 | fast travel to the **Crossings reach** landing stage (0 min; A3-32), then the last ~300 m along the broken causeway on foot. Halfway, the **toll-rope** across the channel, hung with cattle skulls; one skull has a carved tally of notches and a name ("Eanred, fined two cows"), the first hint of beat 4; a lookout boy drops from a willow and runs ahead (chase him or let him go: either way he warns the toll fire; a bark changes). 300 m at jog 3.5 m/s ≈ 1.4 min + the rope and the skull ≈ 0.5 min ≈ 2 |
| 3 | The leader at the toll fire | D 2 | 2 | Wulfmaer: "You had a sword at my throat once, nine years ago, and put it down. I've wondered ever since what you wanted in return." Ceadda: "The King's reeve hanged my brother for not coming to his fyrd. Now the King wants to come through my ferry." |
| 4 | The outlaws' tally-stick: the names of men hanged or fined by the King's reeves | I 1 | 1 | the clue that makes pardons a real offer |
| 5 | The choice | D 2 | 2 | **Recruit** (promise pardons in the King's name): `Folk +10` (bible C15), `Crown −5` (`Crown +0` with Wulfmaer, who asks only for your word), `sq_ferry_recruited`; you gain archers (the Hidden bows trick; the outlaw volley at Whitestone). **Destroy**: `Crown +10`, `Folk −15`, `sq_ferry_destroyed` |
| 6 | The fight | C 3 | 3 | Recruit: "Show us": a Danish sledge patrol (frozen) or boat (thaw) comes to take the toll; fight it with the outlaws (skirmish 2.4 × 1.25). Destroy: fight the outlaws in the reeds (mud throws, snares; 3.0) |
| 7 | Outcome cutscene; the walk back across the causeway; the Crossings ferry stage unlocks | K 1, E 1 | 2 | cutscene 60 s: recruit: outlaws pole the King's messenger across; destroy: the skulls cut down. Then E 1: walk the 150 m of causeway back to the reach with the leader (recruit: he names the hanged men as you pass the skulls, ~60 words) or with Beornoth's sergeant counting the skulls into a sack (destroy, ~60 words); 150 m at walk 1.5 m/s = 1.7 min, shortened by a fade at the stage to 1. Home by fast travel (0) |
| | **Total** | **E 3, C 3, D 5, K 1, I 1** | **13** | both routes identical in length; `sq_ferry_done` |

### 7.2 SQ14 Fever in the Fens (`sq_fever`, companion quest: Wynstan) — 16 min (E 3, C 2, S 5, D 4, K 1, I 1)

| Item | Value |
|---|---|
| Opens | two days after Ch 11 (the fever breaks out in the camp); **deadline: Ch 12 starts** (the war-board warns: "The fever will not wait for Sigtrygg.") |
| Giver | Wynstan and Abbess Hereswith at the infirmary |
| Where | `holm_island`, the walled herb garden of a ruined priory cell, held by **Bard of Holm** (`bard_of_holm`) |
| Take-up | 80% |

| # | Beat | Type | Min | Notes |
|---|---|---|---|---|
| 1 | The infirmary: eleven men shaking | D 1 | 1 | Hereswith: "Feverfew and horehound. The monks of Holm grew both before the Danes came." |
| 2 | Which herbs? read the symptoms (sweat, shaking, the cough) against Hereswith's herbal | I 1 | 1 | 3 cards; wrong herbs are not possible to bring back, only slower to find |
| 3 | Holm Reach to the priory wall | E 2 | 2 | fast travel to the **Holm Reach** landing stage (0 min; A3-32), then the last ~300 m through the reed-bed to the priory wall. The **thrall-woman's signal**: a rushlight in the garden wall's drain-hole that is covered each time the guards pass; watch it twice and the steal route's timing is learned (trade route: she is the woman carrying water to the gate, and she looks at you a moment too long). 300 m at ~3 m/s (skates on the frozen reed-bed, wading in the thaw) ≈ 1.7 min + watching the light ≈ 0.3 ≈ 2 |
| 4a | **Steal** (night): over the garden wall; snow tracks or mud prints; a Saxon thrall-woman in the garden shows where the horehound grows (free her: `Folk +5`); if seen, fight two guards | S 5, D 1, C 2 | 8 | stealth 5 (budget "night infiltration"); combat only if detected on Normal; otherwise the guards catch you at the boat (always 2 min of C on the route, as budgeted) |
| 4b | **Trade** (day): pass as Ulfr with Bard of Holm (3 bluff checks; Army ≥ 10: +20%); walk the island under watch without being recognised (social stealth); Bard's price: a wrestling bout with his best man | D 3, S 2, C 2 | 7 | trade route = 15 min total (−6%) |
| 5 | Back at the infirmary; Wynstan makes the draught | D 2 | 2 | if `trust.wynstan` ≥ 4 he gives you the **wooden cross** (`wooden_cross`) |
| 6 | The camp recovers | K 1, E 1 | 2 | cutscene 60 s (the first man sits up and asks for ale); then E 1: walk the infirmary's two rows with Hereswith (~20 m); three men you stood beside in the wall thank you (barks), and Hereswith's tally of the living, ~60 words. Home is where you are (Hartsey) |
| | **Total (steal)** | **E 3, C 2, S 5, D 4, K 1, I 1** | **16** | trade route 15 |

Outcomes: **steal** `Church +15`, `Folk +10` (bible C15; +5 more if the thrall-woman is freed), `sq_fever_stolen`; **trade** `Church +10`,
`Army +5`, `sq_fever_traded`; **fail or refuse** (deadline passes, or the player says "Let them
pray"): many die, `sq_fever_failed`, `a3_wynstan_faith_broken`, `trust.wynstan −2`. All but fail
set `sq_fever_done`.

### 7.3 SQ15 Eydis's Choice (`sq_eydis`) — 14 min (E 2, C 3, S 3, D 5, K 1)

| Item | Value |
|---|---|
| Opens | after Ch 12, in the thaw, if Kin ≥ 10 (A3-16); not on the kill path (Kin cannot be Trusted there) |
| Giver | a message tied with a strip of red cloth from Eydis's shield-strap, brought by Kolbeinn (or a fen-boy if Kolbeinn is not free) |
| Where | a burned church at the fen edge, 300 m from the `danish_winter_camp` pickets |
| Take-up | 54% |

| # | Beat | Type | Min | Notes |
|---|---|---|---|---|
| 1 | The message: "The burned church. Moonrise. Come alone, little brother." | D 1 | 1 | — |
| 2 | Fog at the deep-fen edge | E 2 | 2 | fast travel to the **deep-fen edge** landing stage (0 min; A3-32): the travel north is a cut. Then the last ~300 m in fog on foot along a drowned hedge-line: Kolbeinn (or the fen-boy) leads by a bone whistle; a sunk Danish picket-boat with Hrolf's raven painted on the bow, and a fresh red strip of shield-cloth tied to its oar (Eydis came this way). 300 m at ~2.5 m/s (walk in the shallows, jog on the hedge-bank) = 2 min |
| 3 | Past the Danish pickets | S 3 | 3 | Army ≥ 10: one picket can be bluffed |
| 4 | The burned church: Eydis | D 3 | 3 | "Hrolf sent Grim to kill my father under a truce, and he wore that raven ring when he did it. I've stood in Hrolf's wall for six years. I'm done." The choice: **help her desert** (`Kin +20`, `Army −20`, `sq_eydis_deserted`; she and 30 of her crew join your camp) / **ask her to stay as your spy** (`Kin +10`, `sq_eydis_spy`; she feeds you Hrolf's plan) |
| 5 | The way out | C 3 | 3 | desert: Hrolf's men followed her; fight at the church door together. Spy: the pickets catch you; fight your way out while she pretends to chase you (she "misses" twice) |
| 6 | Epilogue | D 1, K 1 | 2 | desert: she walks into Hartsey, Beornoth's hand on his sword, Leofrun staring; spy: her first message, scratched on a strip of bark. Home by fast travel (0) |
| | **Total** | **E 2, C 3, S 3, D 5, K 1** | **14** | `sq_eydis_done` |

### 7.4 SQ16 The Coin of Two Kings (`sq_coin`) — 15 min (E 3, C 2, D 4, K 1, I 5)

| Item | Value |
|---|---|
| Opens | after Ch 11 |
| Giver | a fyrdman at Hartsey whose pay-penny bends in his fingers |
| Where | `stowmere_market`, then the mint hidden in an eel-house on the causeway |
| Antagonist | **Wermund the Moneyer** (`wermund_moneyer`), Osric's agent: he strikes false Danish and Saxon pennies, **and Osric's new pennies** (the ones in the Danish purses in Ch 11–12) |
| Take-up | 55% |

| # | Beat | Type | Min | Notes |
|---|---|---|---|---|
| 1 | The bent penny | D 1 | 1 | — |
| 2 | The market cross | E 2 | 2 | fast travel to Stowmere (0 min). At the market cross the player **overhears** the moneyer's man warning a trader ("Weigh them on Ricola's balance and you're a dead man"); follow him at a distance through the stalls (he leads you to Ricola, whose balance you need). ~120 m at walk 1.5 m/s with two stops ≈ 1.5 + ~40 words ≈ 2 |
| 3 | Weigh and compare coins on a trader's balance: weight, ring, edge, the die flaw (a cracked letter) | I 2 | 2 | 4 coins; the `osric_penny` from Ch 12 has the same flaw (a thought line) |
| 4 | Ask the traders who pays in that coin | D 1 | 1 | — |
| 5 | Trace the flaw to the mint; find the dies hidden in an eel-trap | I 3 | 3 | route puzzle on the causeway + a hidden-object search |
| 6 | Wermund | D 2 | 2 | "Both kings pay me to make their silver go further. I'm the only honest man in the fens: I cheat everyone equally." Choice: **expose** (`Crown +15`, `Army +10`, `sq_coin_exposed`) / **take over** (120 silver now; world-and-hubs 3.4 economy, `Folk −10`, `sq_coin_took_over`; A3-17 decides `sq_coin_found_out` at the Peace) |
| 7 | The fight | C 2 | 2 | expose: Wermund's Danish guards; take over: Wermund's Danish partner, who will not share |
| 8 | Outcome; Wermund's ledger | K 1, E 1 | 2 | cutscene 60 s; then E 1: search the eel-house for **Wermund's ledger** (three hiding places; the ledger lists "O. of H." paying for 2,000 pennies a month: a thought line and a journal entry read in Act IV). Home by fast travel (0) |
| | **Total** | **E 3, C 2, D 4, K 1, I 5** | **15** | `sq_coin_done` |

### 7.5 SQ17 The Raven-Feeder (`sq_raven`) — 13 min (E 2, C 5, D 4, K 1, I 1)

| Item | Value |
|---|---|
| Opens | after Ch 12, in the thaw (the deep fens are fog and open water) |
| Giver | Mildgyth: an eel-man found dead in the deep fens, his mouth full of black feathers |
| Where | `deep_fens` (fog volume; peat-mud; drowned trees); the Raven-Feeder's mound |
| Antagonist | **Thrand the Raven-Feeder** (`thrand`): a Dane whose crew Hrolf abandoned in the fens in the autumn; the rest of them died |
| Take-up | 50% |

| # | Beat | Type | Min | Notes |
|---|---|---|---|---|
| 1 | Mildgyth's ask | D 1 | 1 | — |
| 2 | The eel-man's punt | E 2 | 2 | fast travel to the **deep-fen edge** landing stage (0 min; A3-32), then the last ~300 m by punt in fog to where the eel-man was found: his punt still tied to a drowned alder, black feathers on the thwart, a raven skull nailed to the prow; Mildgyth's cousin keeps watch over the body and points the way the feathers drift. 300 m at 2.5 m/s = 2 min, the body and the watcher inside it |
| 3 | The bones laid out as runes: "HROLF LEFT US" and eleven names | I 1 | 1 | the clue that opens the Norse talk |
| 4a | **Kill him** (fog boss: he vanishes in the fog and comes from a new side; ravens give him away) | C 5, D 2 | 7 | boss 3.6 × 1.4 = 5; his last words and Mildgyth after: `Folk +10` (bible C15), `Crown +5`, `sq_raven_killed` |
| 4b | **Talk him down in Norse** (needs beat 3): fight the first phase until he is wounded (C 3.5), then three exchanges in Norse naming his crew (D 3.5) | C 3.5, D 3.5 | 7 | recruited: `Army +10`, `Folk −5`, `sq_raven_recruited`; he joins Hartsey (fen-folk hide from him) and the Whitestone wall |
| 5 | Outcome cutscene and Mildgyth's word (both routes) | K 1, D 1 | 2 | home by fast travel (0) |
| | **Total** | **E 2, C 5, D 4, K 1, I 1** (kill) | **13** | talk route E 2, C 3.5, D 5.5, K 1, I 1 = 13; `sq_raven_done` |

### 7.6 SQ18 The Heron Gospel (`sq_gospel`, Wynstan) — 9 min (E 2, S 2, D 4, K 1)

| Item | Value |
|---|---|
| Opens | after Ch 12, in the thaw, only if `monastery_burned` (story bible C3) |
| Giver | Wynstan, white-faced, back from Stowmere: "It's there. On a Frisian's table. Between a cooking pot and a pair of boots." |
| Where | `stowmere_market` (Frisian traders return in the thaw); seller **Wigbert the Frisian** (`wigbert_frisian`) |
| Take-up | 32% |

| # | Beat | Type | Min | Notes |
|---|---|---|---|---|
| 1 | Wynstan's news | D 1 | 1 | — |
| 2 | Through the market with Wynstan | E 2 | 2 | fast travel to Stowmere (0 min); a **walk-and-talk** with Wynstan through the thaw market to Wigbert's table: the night St Cuthred's library burned, the books he can still name ("Bede. Two psalters. A herbal with a mistake on every page; I loved it."), the brothers who carried them. ~200 words ≈ 1.5 min with acting, spoken over ~180 m at walk 1.5 m/s = 2 min |
| 3 | Wigbert | D 2 | 2 | Wynstan proves it is the Gospel of St Cuthred's by Brother Eadfrith's camel ("It looks like a dog in a hat. That's how you know it's his.") |
| 4a | **Buy** (90 silver; world-and-hubs 3.4 economy): but one leaf is missing, sold to a Danish jarl's wife; lift it from her tent at night | D 0, S 2 | 2 | `Church +20`, Wynstan fully forgives the raid (`trust.wynstan` = 5), `sq_gospel_bought` |
| 4b | **Steal** (S 2) and slip away | S 2 | 2 | `Church +10`, `Army −10` (the market is under Danish peace), `sq_gospel_stolen` |
| 5 | Wynstan with the book | D 1, K 1 | 2 | the **Heron Gospel leaf** (`heron_gospel_leaf`) is yours on both routes; home by fast travel (0) |
| | **Total** | **E 2, S 2, D 4, K 1** | **9** | `sq_gospel_done` |

### 7.7 C1 Build the Fen Kingdom — 10 min (E 3, I 4, D 2, C 1)

Five tasks, each 2 minutes, each a peg on the camp board (3.5). All on the war-board after Ch 11;
both hub states.

| Task | Flag | Peg | What the player does | E | I | D | C | Min |
|---|---|---|---|---|---|---|---|---|
| The deserters | `a3_task_1` | Men | find 20 fyrd deserters hiding on an eyot (the smoke gives them away) and talk them back: amnesty, threat, or Eadric's name | 0.5 | 0.5 | 1 | | 2 |
| Tidburh's arrows | `a3_task_2` | Arrows | **Tidburh the fletcher** (`tidburh_fletcher`) needs goose feathers and straight reed: choose the right reeds and find the moult-ground | 0.5 | 1.5 | | | 2 |
| The infirmary roof | `a3_task_3` | Healing | thatch the infirmary with the fen-women: a pattern puzzle laying reed bundles | | 1.5 | 0.5 | | 2 |
| The beacon willows | `a3_task_4` | Scouts | climb three pollard willows on outlying islands and set beacon baskets; aim each so Hartsey can see it | 1.5 | 0.5 | | | 2 |
| The ice-fair bout | `a3_task_5` | Heart | (frozen: the ice-fair on Wide Mere; thaw: the spring fair on Sedgeholt green) a wrestling bout with **Big Sigewulf** (`big_sigewulf`); win or lose, the camp sings that night | 0.5 | | 0.5 | 1 | 2 |
| **Total** | | | | **3** | **4** | **2** | **1** | **10** |

### 7.8 C2 Danish supply-boat raids and village defence — 10 min (E 2, C 6, S 2)

| Raid | Flag | State | What happens | E | C | S | Min | Effects |
|---|---|---|---|---|---|---|---|---|
| #1 The sledge train | `a3_boat_raid_1` | frozen only | ambush (3 tricks) a Danish sledge train on Gull Reach's ice; burn the sledges; fade | 0.5 | 2 | 0.5 | 3 | Enemy LS −3 at Whitestone; `Folk +3`, `Crown +2` |
| #2 The Gull Reach boat | `a3_boat_raid_2` | thaw | slip aboard a moored supply boat at night (stealth), cut the cable, fight the crew as it drifts into the reeds | 0.5 | 2 | 1 | 3.5 | Enemy LS −3; `Crown +3` |
| #3 Ottersey | `a3_boat_raid_3` | thaw | defend Ottersey, a village of Saxon and Danish settler families, from Hrolf's foragers; ordinary choice at the end: protect the Danish families' boat-shed too (`Kin +3`) or only the Saxons (`Crown +2`) | 1 | 2 | 0.5 | 3.5 | Enemy LS −3; `Folk +5`. If Kin Hostile, replaced by the Hartsey defence (3.8), same minutes |
| **Total** | | | | **2** | **6** | **2** | **10** | |

### 7.9 C3 Fowling and eel-traps with the fen-folk — 4 min (E 2, I 2)

| # | Flag | State | What happens | E | I | Min | Reward |
|---|---|---|---|---|---|---|---|
| 1 Eels under the ice | `a3_eel_traps_done` | frozen | with Mildgyth: read the ice for eels, check the traps at three holes | 1 | 1 | 2 | eel stew (Warmth full, drain halved 5 min); `Folk +2`; Mildgyth's story of the winter the Danes first came |
| 2 Fowling | `a3_fowling_done` | thaw | with Cudda: set a clap-net on a flight line and pull at the right moment | 1 | 1 | 2 | `Folk +2`; Mildgyth's story of her husband, taken by the King's reeve for the fyrd 9 years ago |

Not offered if `a3_eel_payment` = `seized` until Folk returns to Trusted.

### 7.10 C4 Fen campfire conversations — 10 min (D 10)

Ten talks of ~1 minute (~110–125 words each, inside the 128-word D minute) at Hartsey's campfires,
in order of availability. Talks 1, 2 and 7 are frozen-hub; 3–6 and 8–10 are thaw. Each companion
has a version for each Sigtrygg outcome (the budget's "companions react to Sigtrygg's truth").
Talks 7–10 were added in audit pass 2 (F2) to give the thaw hub, the act's longest stretch of
free time, enough conversation to carry it; typical take-up stays 60% (6 of 10 min).

| # | When | With (first available) | Subject | Choice and flags |
|---|---|---|---|---|
| 1 | frozen | Hogni (if kept) / Cuthwine / Beornoth | the Danes are freezing too; what Hrolf promised them | — |
| 2 | frozen | Mildgyth (Folk ≥ 10) / Leofrun | what kings take from the fens; or Leofrun's truth (if deferred in Ch 11: a second chance at `a3_told_leofrun_truth`) | the truth, again |
| 3 | thaw (first rest after Ch 12; forced on the kill path) | Wynstan | what happened on the ice | kill path: "I blessed that truce." `trust.wynstan` may fall to its leave threshold; forgive: "Seventy times seven, the Gospel says. I always thought that was an exaggeration." |
| 4 | thaw | Eydis (if deserted) / Leofrun / Kolbeinn (if forgiven) | Sigtrygg | — |
| 5 | thaw | Bishop Aethelhard | only if `a3_baptism_confessed`: confess first → `a3_baptism_told_bishop`, `Church −15` (instead of −30 at Ch 13), `trust.wynstan +1`; otherwise the Easter Mass (Aldric turns 25 in April: Wynstan or Leofrun marks it) | confess / say nothing |
| 6 | thaw, the night before the march | Eadric | "Tell me about the man who raised you." | tell him everything (`a3_told_eadric_truth`, `Crown +3`) / only what matters for the battle |
| 7 (**NEW**, F2) | frozen | Beornoth, mending the bone skate | why an ealdorman follows a king into a marsh: his oath at Eadric's crowning, his brother's grave at Cyneburh, "A king with no hall is still a king if one man stays." Beats: he asks you to hold the skate while the glue sets (no input, 10 s); the question; his answer | "Would you stay if he lost?" (`Crown +2`) / "I'd have gone." (`Crown −1`; Beornoth: "Then don't stand next to me at Whitestone.") |
| 8 (**NEW**, F2) | thaw | Cudda, with the Ch 12 arrow | Cudda "reads" the arrow's runes aloud, wrongly, to impress Mildgyth. Beats: his reading (it says *kill the king*); you can read it (it says *Kolbeinn made me*); Mildgyth watches you | tell him the truth in front of her (`Folk −1`, Cudda sulks one day; Mildgyth: "Good. He'll learn.") / let him keep it and read it to him later in private (`Folk +2`) |
| 9 (**NEW**, F2) | thaw | Hogni (if kept) / Bersi (if under guard) / else Tosti across the pen fence | the prisoner's view of what you did on the ice: kill version, "In the camp they call you *Frændbani* now."; forgive/bind version, "They say you let him live. Half of them think that's weakness. The other half are thinking about coming over." | let him go home before the march (`Kin +3`, `Crown −2`; he does not fight at Whitestone) / keep him for the exchange after the battle (none) |
| 10 (**NEW**, F2) | thaw, the night before the march, after talk 6 | the companion with the highest bond or trust present (Eydis, Leofrun, Wynstan or Beornoth; ties go in that order) | "After tomorrow, what are you?" The camp is quiet; the fyrd is sharpening; Sigtrygg's outcome sets the first line (kill: the speaker will not sit close) | "Both." / "Whatever's left standing." / "His son." (bond or trust +1 with that speaker for the answer they hoped for: Eydis "His son.", Leofrun and Wynstan "Both.", Beornoth "Whatever's left standing."; no faction change) |

### 7.11 Companion moments across the act (summary)

| Companion | Ch 11 | Ch 12 | Thaw | Ch 13 |
|---|---|---|---|---|
| Wynstan | skating; the council's scribe | the crossing; overhears the water; kneels or blesses | SQ14, SQ18, C4 3 and 10 | relics or leaves (A3-6) |
| Leofrun | the question (Ch 11) | — | C4 2 and 4 | goes or is taken (A3-13) |
| Eydis | — | — (Kolbeinn speaks for her) | SQ15 | plea, vow, champion for you, or enemy champion |
| Beornoth | the bone skate; C4 7 | the arrow | C4 10 | "Hold!" |
| Mildgyth / Cudda | everything | the arrow's runes (Mildgyth cannot read them; Cudda pretends to) | C3, SQ17, C4 8 | fen archers or the empty punt |
| Eadric | the council | the return (bind: "So you're the one who raised him.") | C4 6 | the wall, the Peace |

---

## 8. What Act III hands to Act IV

Act IV (Ch 14 "The Road North", May 884) starts from these states. Ch 14 designers read this table
rather than the flags one by one.

| Thread | States at the end of Act III | Flags |
|---|---|---|
| Sigtrygg | **ally** (forgiven; gave the Grey Wolf); **neutral, alive** (rejected; or captive and released before the battle or at the Peace); **dead** (killed) | `a3_sigtrygg_*`, `a3_sigtrygg_released`, `a3_pleaded_for_sigtrygg`, `a3_grey_wolf_given` / `a3_grey_wolf_taken` |
| Eydis | **with you** (`sq_eydis_deserted`, or came ashore with the Grey Ships); **your spy in Hrolf's camp** (`sq_eydis_spy`); **neutral** (no SQ15); **sworn enemy** (kill path; `a3_eydis_champion_foe`) | `a3_eydis_at_whitestone`, `a3_eydis_dueled_champion` |
| Leofrun | in Haldwick: **went** (to confront Osric) or **taken** | `a3_leofrun_went` / `a3_leofrun_taken`, `a3_told_leofrun_truth`, `a3_sigtrygg_knows_leofrun` |
| Wynstan | with you (trust 0–5), **left**, or **faith broken** | `a3_wynstan_left`, `a3_wynstan_faith_broken`, `sq_fever_*`, `sq_gospel_*` |
| Hrolf and Osric | outlaws holding Haldwick (A3-12); Grim dead; Hrolf's champion dead or alive | `a3_grim_dead`, `a3_champion`, `a3_champion_killed`, `a3_chased_rout` |
| The Army | at peace with Wessex; how it remembers you | `a3_parley_success`, `a3_peace_translation`, `raven_arm_ring` (Ch 15 parley evidence) |
| Your force | Act IV starting troops by margin: crushing 600, clear 450, narrow 300 men (Ch 14 tunes); plus recruited outlaws, Thrand (if alive), Eydis's crew | `a3_whitestone_margin`, `sq_ferry_recruited`, `sq_raven_recruited`, `a3_thrand_dead` |
| Church and the bishop | exposure, relics | `a3_baptism_exposed`, `a3_baptism_told_bishop`, `a3_relics_carried` |
| Items | `grey_wolf_axe` (forgive, or taken on the kill path), `sigtrygg_horn`, `carved_horse`, `raven_arm_ring`, `osric_penny`, `wooden_cross`, `heron_gospel_leaf`, `bone_skates` (kept, no use outside the Fens) | — |

---

## 9. Branch timing check

Budget rule: every branch within ±15% of its chapter or quest.

| Chapter / quest | Branch | Minutes | vs target | OK |
|---|---|---|---|---|
| Ch 11 (30) | A scouts / B1 informer caught / B2 wrong man / C betrayed | 30 / 30.75 / 30.75 / 30 | 0% / +2.5% / +2.5% / 0% (B-2 board time now counted; 4.5) | yes |
| Ch 11 | Leofrun scene vs other companion slot | same 1 min slot | 0% | yes |
| Ch 12 (20) | forgive / reject / kill / bind | 20.0 / 19.8 / 20.2 / 20.3 | −1% to +2% | yes |
| Ch 12 | warned (planned ambush) vs unwarned | same | 0% | yes |
| Ch 13 (36) | eve: plea / vow / Eydis / Leofrun / Wynstan-Beornoth | 1.0 / 0.9 / 0.8 / 1.0 / 0.8 | within the 3 min beat | yes |
| Ch 13 | parley (~1.2) vs taunt (~0.7) | 36.2 / 35.7 | +1% / −1% | yes |
| Ch 13 | Peace: Sigtrygg walks free / Grey Wolf given / neither (kill path) | 2.5 / 2.5 / 2.3 | 0% / 0% / −1% | yes |
| Ch 13 | duel won / lost and "Fight on" | 36 / ~35 | −3% | yes |
| Ch 13 | play as Eydis vs as Ulfr | same duel rules | 0% | yes |
| SQ13 (13) | recruit / destroy | 13 / 13 | 0% | yes |
| SQ14 (16) | steal / trade / fail | 16 / 15 / 3 (fail = refuse at the start) | 0% / −6% / fail not a branch of play | yes |
| SQ15 (14) | desert / spy | 14 / 14 | 0% | yes |
| SQ16 (15) | expose / take over | 15 / 15 | 0% | yes |
| SQ17 (13) | kill / talk down | 13 / 13 | 0% | yes |
| SQ18 (9) | buy / steal | 9 / 9 | 0% | yes |

---

## 10. Minute summary against the budget

**Critical path by type** (budget Act III row: E 13, C 17, S 0, W 15, D 20, K 14, I 7 = 86).

| Chapter | E | C | S | W | D | K | I | Total | Budget | Match |
|---|---|---|---|---|---|---|---|---|---|---|
| Ch 11 | 8 | 6 | 0 | 0 | 7 | 3 | 6 | 30 | 30 | yes |
| Ch 12 | 3 | 3 | 0 | 0 | 8 | 5 | 1 | 20 | 20 | yes |
| Ch 13 | 2 | 8 | 0 | 15 | 5 | 6 | 0 | 36 | 36 | yes (exact D 5.5, K 5.5; rounded as the budget row) |
| **Act III** | **13** | **17** | **0** | **15** | **20** | **14** | **7** | **86** | **86** | **yes** |

**Optional content.**

| Content | All (min) | Take-up | Typical (min) | Types |
|---|---|---|---|---|
| SQ13 The Ferryman's Toll | 13 | 70% | 9 | E 3, C 3, D 5, K 1, I 1 |
| SQ14 Fever in the Fens | 16 | 80% | 13 | E 3, C 2, S 5, D 4, K 1, I 1 |
| SQ15 Eydis's Choice | 14 | 54% | 8 | E 2, C 3, S 3, D 5, K 1 |
| SQ16 The Coin of Two Kings | 15 | 55% | 8 | E 3, C 2, D 4, K 1, I 5 |
| SQ17 The Raven-Feeder | 13 | 50% | 7 | E 2, C 5, D 4, K 1, I 1 |
| SQ18 The Heron Gospel | 9 | 32% | 3 | E 2, S 2, D 4, K 1 |
| **Side quests** | **80** | | **48** | E 15, C 15, S 10, D 26, K 6, I 8 |
| C1 Build the Fen Kingdom | 10 | 50% | 5 | E 3, I 4, D 2, C 1 |
| C2 Raids and defence | 10 | 40% | 4 | E 2, C 6, S 2 |
| C3 Fowling and eel-traps | 4 | 40% (rounded) | 2 | E 2, I 2 |
| C4 Campfire talks | 10 | 60% | 6 | D 10 |
| **Activities** | **34** | | **17** | |
| **Optional total** | **114** | | **65** | |

**Act III totals:** critical **86**; typical **151** (86 + 48 + 17); completionist **200**
(86 + 80 + 34). All equal `playtime-budget.md` 5.1. Typical by chapter of unlock: Ch 11 opens 62
(40 typical), Ch 12 opens 52 (25 typical). Sigtrygg's flashback (6 min, ~2 typical; side-content
11.3) is scheduled companion content and is counted in the budget's separate scheduled row (4.4),
not in these totals.

**How the act feeds the 10-hour goal.** Act III is 2.52 h typical and 3.33 h completionist (budget
5.2), the largest act after Act II. Nothing in this document adds minutes outside the budget; the
reserve items for Act III (budget 8.3) after audit pass 2: **Sigtrygg's flashback** (6 min, the
forgive path, at the Hartsey hearth in the thaw) is now **scheduled** as optional content (budget 4.4);
Eydis's raid (8 min) and a second Fen defence wave (5 min) stay in reserve, and their hooks exist
(SQ15's message, branch C).

---

## 11. Build notes for Unity

Target: Unity 6 (6000.x LTS), URP, Forward+ renderer, placeholder art. These notes are for the
Act III scenes only; the project-wide set-up is in the Act I document.

**Scenes and streaming**

| Scene | Contents | Notes |
|---|---|---|
| `L_fens` | terrain, islands, Hartsey, landing stages, lighting rig | always loaded in Act III |
| `L_fens_frozen` / `L_fens_thaw` | ice planes and snow (frozen) or water planes and mud (thaw); state props; **each with its own `NavMeshSurface` set** | loaded additively; swap behind the Ch 12 chapter card (`FenHubState`) |
| `L_swanholm` | Ch 12 island lighting, fire, ambush spawns | additive in Ch 12 |
| `L_holm_island`, `L_danish_winter_camp`, `L_deep_fens` | SQ14, SQ15, SQ17 | additive mission scenes |
| `L_whitestone_hill` | the battle | single scene; Timeline inserts in-scene |

**Navigation (AI Navigation package 2.x).**

- Use `NavMeshSurface` components (one per state layer, per agent type), baked in the editor; the
  baked data is added to the NavMesh when the component is enabled, so enabling the thaw layer and
  disabling the frozen layer swaps the walkable world.
- **Areas:** `Walkable`, `Ice` (cost 1), `ThinIce` (cost 20: AI avoids it unless chasing; set with
  `NavMeshModifierVolume` boxes over the spring patches), `Reeds` (cost 3), `Mud` (cost 4, thaw).
  Chasing AI temporarily lowers its own `ThinIce` cost with `NavMeshAgent.SetAreaCost`.
- **Agent types:** `Humanoid` (default), `Punt` (radius 1.2 m, for fen-folk and Danish boats in the
  thaw: a separate surface baked on water planes), `Horse` not used in Act III.
- **Holes in the ice** created at runtime (broken thin ice, ice-cut trick): spawn a
  `NavMeshObstacle` with **Carve** and **Carve Only Stationary** on, so the hole cuts the mesh once
  it stops changing.
- **Landings and punt boarding:** `NavMeshLink` between the water surface and the island
  surfaces (and from bank to punt). Do not use the old Off-Mesh Link component.
- Skating enemies are ordinary `Humanoid` agents with higher speed and acceleration on `Ice` (a
  speed multiplier read from the area under them); they stop skating when they step on land.

**Ice (`IceSurfaceSystem`).** Ice is authored as a grid of tiles (2 × 2 m) in a ScriptableObject per
mere (black / white / thin / hole). Load on a tile = weight class × speed; thin tiles "sing" for
2 s then break into a hole (swap the tile, spawn the carving obstacle, spawn a water plane and the
crack decal). Crack visuals use URP **Decal Projectors** (needs the Decal renderer feature on the
URP renderer asset). Audio: a looping ice-groan whose pitch follows the overload.

**Cold and look (URP Volumes).**

- A global Volume per hub state (frozen: cool White Balance, lower saturation in Color
  Adjustments; thaw: warmer, greener).
- A separate **cold Volume** (Vignette + White Balance overrides, override state on) whose
  `Volume.weight` is driven every frame by Warmth (0 at full warmth, 1 at 0). At runtime change
  `volume.weight` or the instanced `volume.profile`, never the shared profile asset.
- Fog: URP has no fog Volume override; use scene fog (`RenderSettings.fog`, exponential) lerped by
  a `FenFogZone` trigger script for the deep fens, plus particle mist cards near the water.

**Cutscenes.** Timeline with the Cinemachine track (Cinemachine 3: `CinemachineCamera` objects and a
`CinemachineBrain` on the main camera). Choices inside cutscenes (the horn prompt; the Peace translation is now a dialogue choice in `dlg_ch13_peace`) use a Signal Emitter that pauses the `PlayableDirector`, shows the choice UI
(UI Toolkit), then resumes. The dialogue camera is a small set of `CinemachineCamera`s around the
speakers, switched by the `DialogueRunner`.

**Whitestone crowds.** About 400 soldiers on screen. Only the ~16 soldiers nearest the player (and
the champion) are full `NavMeshAgent` combatants; the rest are **formation blocks** moved by the
`BattleDirector` (each soldier a placeholder capsule with a shield quad, animated by a simple
vertex-shader sway and three canned animation states). Render the blocks with GPU instancing (URP's
**GPU Resident Drawer** works with Forward+; otherwise `Graphics.RenderMeshInstanced`). Meters live
in a `BattleState` ScriptableObject that the UI and the ally events read.

**Data.** Encounters (`EncounterDef`), ambush tricks (`TrickDef`), ally events (`AllyEventDef`, three
versions each), the order of battle (`BattleOrderDef`: base values and the flag → modifier list in
6.5) and the camp pegs (`CampPegDef`) are ScriptableObjects so designers can tune numbers without
code. Flags go through the project's `FlagStore` (story bible 6) and are saved with the game.

**Performance budget (placeholder art).** Fens hub: under 1,500 draw calls after instancing reeds;
Whitestone: 60 fps target at 1080p on a mid-range PC with the crowd at full size; a "crowd density"
setting (100% / 60% / 30%) for weaker machines.

---

## 12. New ids: characters, places, items, enemies

**Characters (minor, new in this document).**

| Id | Name | Role | Where |
|---|---|---|---|
| `hogni_salt_eye` | Hogni Salt-Eye | leader of the Danish foragers | Ch 11; Hartsey pen if kept; Ch 12 messenger |
| `beonna_eelman` | Beonna the eel-man | the informer (if Bersi is not) | Ch 11 branch B |
| `wilburh_reedcutter` | Wilburh the reed-cutter | suspect (innocent) | Ch 11 branch B |
| `ceolwine_deserter` | Ceolwine | deserter from the Cyneburh fyrd; suspect (innocent) | Ch 11 branch B |
| `ecgbald_smith` | Ecgbald the smith | runs the forge after task 2 | Ch 11, Hartsey |
| `cudda_fenboy` | Cudda | fen-boy, Mildgyth's grandson; scout, racer | Ch 11–13, C3 |
| `tidburh_fletcher` | Tidburh the fletcher | C1 task 2 | Hartsey |
| `big_sigewulf` | Big Sigewulf | the fair wrestler | C1 task 5 |

**Places (sub-areas).** `fens_hartsey_landing`, `fens_sedgeholt`, `fens_watch_willow`,
`fens_black_mere`, `fens_withy_lode`, `fens_wide_mere`, `fens_gull_reach`, `fens_ottersey`;
`whitestone_fen_foot`, `whitestone_shoulder`, `whitestone_slope`, `whitestone_crest`,
`whitestone_stone`, `whitestone_river_foot`, `whitestone_hollow`, `whitestone_fen_path`. **St
Botwine** is an invented local saint (Sedgeholt's chapel and bell).

**Items.**

| Id | Name | From | Use |
|---|---|---|---|
| `bone_skates` | Bone skates | Ch 11 beat 3 | skating |
| `fire_kit` | Fire-kit | Ch 11 beat 3 | light a fire anywhere on solid ground (frozen state) |
| `ice_axe` | Ice-axe | Ch 11 beat 3 | cut ice (tasks, ice-cut trick) |
| `carved_horse` | The third wooden horse | Ch 12 | trinket (no stats); kept on every route except kill (left in the snow; can be picked up) |
| `sigtrygg_horn` | Sigtrygg's horn | Ch 12 forgive | turns the Grey Ships |
| `raven_arm_ring` | Grim's raven arm-ring | Ch 12 | parley evidence (Ch 13, Ch 15) |
| `osric_penny` | Osric's new penny | Ch 12 | parley evidence; SQ16 die flaw |

**Enemies and variants.** `raider` (Chilled), `raider_skater` ("raven": fast closer on ice; slow
on land), `hirdman` (breaks thin ice), `danish_bowman` (fire-arrows on Berserker), `berserker`,
`godi`; bosses and named: `grim` (hook-axe), `thorkel_long_arm` (long reach), `bjarki` (Act I,
improved), `eydis` (champion moveset, cannot die), `thrand` (fog boss).

**Encounters, cutscenes and dialogues** are listed in their chapters (4.6, 4.8, 4.9, 5.6, 5.8, 5.9,
6.8, 6.10).

---

## 13. Open questions

1. **Act II Ch 9–10 are not yet written.** This document assumes `a2_saved_king` /
   `a2_saved_leofrun` / `a2_saved_wynstan` (one of three), `a2_cenwulf_north`, `a2_lied_to_wynstan`
   and `a2_knows_gate_leak` as the story bible and act2 canon describe. If Ch 10 changes, the Ch 11
   opening and the Ch 13 eve must be checked.
2. **Playing as Eydis** (A3-8) needs a second playable moveset and rig. Is it in scope for the first
   Unity version? The fallback is designed and costs the same minutes.
3. **The Folk test** now lands the camp attack on ~30% of players instead of the budget's ~40%. Is
   that acceptable, or should branch B2's wrong accusation be easier to make?
4. **Warmth default.** Survival Full on Normal and Light on Skald is proposed. Playtest whether Full
   feels like padding.
5. **Should the speech register move the Name meter** (Norse toward Ulfr, English toward Aldric)?
   Proposed ±1, not yet applied.
6. **Wynstan's leave check** (A3-6) is stricter on the kill path. Confirm with the Act IV and
   Epilogue writers, who need him present or absent.
7. **Crowd scale** at Whitestone: 400 placeholder soldiers is the target; confirm on the user's PC
   once the battle prototype runs.
8. **The Peace line** ("the old road") is left vague on purpose. The Act IV writer should confirm
   the border before the map art is made.
9. **SQ14 deadline** (A3-23) closes the quest at Ch 12. Is a clock acceptable in a game that
   otherwise has none in hubs?
10. **The Sigtrygg flashback (closed, audit pass 2).** Scheduled: the Hartsey hearth in the thaw,
    forgive path only, 6 min (side-content 11.3; budget 4.4).
11. **Act IV troop numbers** for `a3_whitestone_margin` (600 / 450 / 300) are placeholders for the
    Ch 14 designer.

---

## 14. New flags

Flags already defined in the story bible (6.5) are listed with "(bible)" and say where this
document sets and reads them. All other flags are new and use the `a3_` prefix.

| Flag | Type | Set where | Read where |
|---|---|---|---|
| `a3_hub_open` | bool | Ch 11, end of `dlg_ch11_truce_request` | war-board; hub content gating |
| `a3_war_way` | string `raid` / `burh` / `fen` | Ch 11 beat 2 (council) | Hartsey look; C2 order; Ch 13 order of battle (6.5) and the fen path tactic; C4 |
| `a3_told_leofrun_truth` | bool | Ch 11 beat 2; C4 talk 2; Ch 13 eve — **only when she believes it** (A3-31) | A3-13 (Ch 13); Ch 15 `a4_leofrun_knows_truth` |
| `a3_told_leofrun_disbelieved` (bible) | bool | Ch 11 beat 2 or C4 talk 2, told without belief | C4 (she asks again); not read by Act IV |
| `a3_refugees_hidden` / `a3_refugees_turned_away` (bible) | bool | Ch 11 beat 1 | Mildgyth's beat 2 line; C4; Folk |
| `a3_foragers_fate` | string `spared` / `kept` / `killed` | Ch 11 beat 4 | truce messenger; Hogni in the pen; C4 1; Whitestone bark |
| `a3_eel_payment` | string `silver` / `promise` / `seized` | Ch 11 beat 5 | C3 availability; Ch 13 Morale |
| `a3_bell_returned` / `a3_bell_melted` | bool | Ch 11 beat 7 | `cs_ch13_march`; Ch 13 Morale |
| `a3_forge` | string `spears` / `axes` / `both` | Ch 11 beat 7 | Stakes trick; Ch 13 tactic and wall bonuses |
| `a3_boats_how` | string `paid` / `oath` / `seized` | Ch 11 beat 9 | night-march bark; `dlg_ch13_peace` (boats returned) |
| `a3_boats_returned` | bool | `dlg_ch13_peace` (if `oath`) | Ch 14 fen-men |
| `a3_fen_scouts` (bible) | bool | Ch 11 beat 10 branch A | +1 ambush slot; Ch 12 warned ambush; Ch 13 fen path tactic |
| `a3_informer` | string `beonna` / `bersi` | Ch 11 beat 10 branch B | B1, B2 scenes; C4 |
| `a3_informer_caught` | bool | Ch 11 branch B1 | C4; Ch 13 Folk event line |
| `a3_informer_fate` | string `king` / `mildgyth` / `killed` | Ch 11 branch B1 | C4 |
| `a3_wrong_accused` | string `wilburh` / `ceolwine` | Ch 11 branch B2 | C4 grudge |
| `a3_camp_betrayed` (bible) | bool | Ch 11 branches B2 and C | boats peg (3.5); Ch 13 Line Strength −5; fen path tactic |
| `a3_bersi_fate` | string `sent_back` / `guarded` / `flogged` | Ch 11 branch A (if `sq_hostages_ignored`) | Whitestone; C4; Tosti's lines |
| `a3_truce_requested` | bool | Ch 11 end | Ch 12 start |
| `a3_truce_messenger` | string `tosti` / `forager` / `hogni` / `fenwoman` | Ch 11 end | `dlg_ch12_arrow`; C4 |
| `a3_camp_strength` (bible) | number 0–8 | Ch 11 tasks (pegs 1–3); C1 (pegs 4–8); −1 on betrayal | Ch 13 order of battle |
| `a3_task_1` … `a3_task_5` (bible) | bool | C1 | camp pegs |
| `a3_boat_raid_1` … `a3_boat_raid_3` (bible) | bool | C2 | Enemy Line Strength −3 each |
| `a3_ottersey_choice` | string `both` / `saxons` | C2 #3 | C4; Ch 14 settler lines |
| `a3_eel_traps_done`, `a3_fowling_done` | bool | C3 | Mildgyth's stories |
| `a3_leofrun_warning` | bool | Ch 12 start (if not `a2_saved_leofrun` and `sq_letters_agent`) | Ch 12 ambush is planned |
| `a3_baptism_confessed` | bool | Ch 12 beat 2 (false baptism, truthful answer, `a2_lied_to_wynstan`) | `cs_ch13_march`; C4 talk 5 |
| `a3_baptism_told_bishop` | bool | C4 talk 5 | `cs_ch13_march` (−15 instead of −30) |
| `a3_baptism_exposed` (bible) | bool | `cs_ch13_march` | Church −30; Wynstan leave check; Ch 13 Church event |
| `a3_knows_sigtrygg_truth` (bible) | bool | Ch 12 beat 2 | Ch 13–16; codex |
| `a3_sigtrygg_knows_leofrun` | bool | Ch 12 beat 2 | Ch 14; Act IV |
| `a3_sigtrygg_forgiven` / `_rejected` / `_killed` / `_captive` (bible) | bool | Ch 12 beat 3 | Ch 12 ambush; Ch 13 eve, Kin event, champion, victory; Act IV; endings |
| `a3_kolbeinn_saw` | bool | Ch 12 kill | Ch 13 vow; Act IV Kin |
| `a3_grey_wolf_taken` | bool | Ch 12 kill (take the axe) | Ch 13 vow; item |
| `a3_sigtrygg_unbound` | bool | Ch 12 beat 4 (bind; cut his bonds) | Ch 13 plea succeeds |
| `a3_grim_dead` | bool | Ch 12 beat 4 | Ch 13 Peace (the ring); Act IV |
| `a3_truce_ambushed` (bible) | bool | Ch 12 beat 4 | Ch 13 parley round 1; Peace (A3-12) |
| `a3_pleaded_for_sigtrygg` (bible) | bool | Ch 13 eve (plea options 1 and 3) | Ch 14; Epilogue; victory nod |
| `a3_sworn_to_eydis` (bible) | bool | Ch 13 eve (plea option 3) | `dlg_ch13_peace` (Eydis's line); Ch 14 muster; Ch 16 Eydis |
| `a3_sigtrygg_released` | string `before` / `peace` | Ch 13 eve | Kin event; `dlg_ch13_peace`; Act IV |
| `a3_eydis_champion_foe` | bool | Ch 13 eve (kill path) | champion; Act IV |
| `a3_eydis_at_whitestone` | bool | Ch 13 Kin event (forgive + `bond.eydis` ≥ 3) or `sq_eydis_deserted` | champion choice |
| `a3_eydis_dueled_champion` (bible) | bool | Ch 13 beat 6 | Ch 16 |
| `a3_speech_register` | string `dane` / `saxon` / `both` / `writ` | Ch 13 beat 1 | Morale; Act IV callbacks |
| `a3_writ_torn` (bible) | bool | Ch 13 speech (`writ` register) | `dlg_ch13_peace` (Eadric's line); Ch 14 muster; Epilogue Eadric card |
| `a3_formation` | string `deep` / `wide` / `wedge` | Ch 13 deploy | battle |
| `a3_tactic` | string `stakes` / `archers` / `fen_path` / `hold` | Ch 13 deploy | battle |
| `a3_thrand_dead` | bool | Ch 13 deploy (send Thrand first) | Act IV companions |
| `a3_grey_ships_turned` (bible) | bool | Ch 13 Kin event (forgive) | Ch 14 |
| `a3_fen_archers` (bible) | bool | Ch 13 Folk event (Folk ≥ 40) | segment 3 reserve; Ch 14; Epilogue |
| `a3_relics_carried` (bible) | bool | Ch 13 Church event (Church ≥ 40) | Ch 14; Epilogue |
| `a3_huscarls_held` (bible) | bool | Ch 13 Crown event (Crown ≥ 40) | Ch 14; Epilogue |
| `a3_parley_success` (bible) | bool | Ch 13 segment 2 | Ch 14; Ch 15 parley; Epilogue |
| `a3_champion` | string `thorkel` / `bjarki` / `eydis` | Ch 13 beat 6 | Act IV taunts |
| `a3_champion_killed` | bool | Ch 13 beat 6 | Act IV (champion absent from Haldwick) |
| `a3_duel_lost` | bool | Ch 13 beat 6 ("Fight on") | victory line |
| `a3_chased_rout` / `a3_let_them_go` | bool | Ch 13 segment 3 | Ch 14; Epilogue |
| `a3_peace_translation` | string `straight` / `softened` / `sharpened` | `dlg_ch13_peace` | Ch 14 Danish jarls; Ch 15 |
| `a3_grey_wolf_given` | bool | `dlg_ch13_peace` (forgive) | item `grey_wolf_axe`; Act IV |
| `a3_leofrun_went` / `a3_leofrun_taken` (bible) | bool | Ch 13 (A3-13) | Ch 15–16 |
| `a3_whitestone_margin` | string `crushing` / `clear` / `narrow` | end of Ch 13 segment 3 | Ch 14 starting troops |
| `a3_told_eadric_truth` | bool | C4 talk 6 | Ch 14 (the King's trust in Sigtrygg) |
| `a3_wynstan_left` (bible) | bool | start of Ch 13 (A3-6) | Act IV; Epilogue |
| `a3_wynstan_faith_broken` (bible) | bool | SQ14 failed or refused | Ch 13 leave check; Ch 16; Epilogue |
| `a3_holm_thrall_freed` | bool | SQ14 steal route | C4; Folk line |
| `sq_ferry_*`, `sq_fever_*`, `sq_eydis_*`, `sq_coin_*`, `sq_raven_*`, `sq_gospel_*` (bible) | bool | SQ13–SQ18 (7.1–7.6) | Ch 13 order of battle; Wynstan; Act IV |
