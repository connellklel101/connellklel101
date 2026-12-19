# The Wolf of Two Bloods: Production Roadmap

**Status:** production plan, version 1 (Unity planning). **Owner:** production.
**Covers:** how the game is built in Unity, milestone by milestone: M0 project set-up, M1 the
vertical slice, M2–M5 the four acts and the endings, M6 side content, M7 polish and M8 playtime
verification. For each milestone: scope, deliverables, the playable minutes it adds (cumulative
toward the 10+ hours), acceptance tests (the bots and measured playtime) and what needs the user.
It also covers the dependencies between systems, an honest statement of what an AI-built
placeholder-art game can and cannot reach next to a studio "triple-A" game, what upgrading to
real art and voice would take, and a risk register.

**Binding sources.** Story, names, ids and flags: [`story-bible.md`](story-bible.md). Minutes and
how they are measured: [`playtime-budget.md`](playtime-budget.md). Technical decisions (engine,
packages, architecture, tests, the story bot, the art swap): [`unity-technical-design.md`](unity-technical-design.md)
(called "tech" below). Content per milestone: [`act1-missions.md`](act1-missions.md),
[`act2-missions.md`](act2-missions.md), [`act3-missions.md`](act3-missions.md),
[`act4-missions-and-endings.md`](act4-missions-and-endings.md), [`side-content.md`](side-content.md),
[`world-and-hubs.md`](world-and-hubs.md), [`cutscenes-and-dialogue-master-list.md`](cutscenes-and-dialogue-master-list.md)
("cutscene list") and [`asset-list.md`](asset-list.md). This document adds **no story content, no
minutes and no flags**. It decides **order, gates and tests**. Where it changes a source, the change
is listed in [section 13](#13-changes-to-the-source-documents).

**Unity skill references read for this document:** `new-unity-project/new-unity-project.md`
(creation flow, human gates for sign-in, licence and the Editor terms, background create,
`--no-initial-commit`, `PROJECT_UPGRADE_REQUIRED` on 6.7+), `unity-cli` (command list, exit
codes, worktrees), and, through tech sections 1–2 and 8, `unity-package-management`,
`craft-game-floors`, `initialize-ai-navigation`, `ui-uitk`, `urp-postprocessing`,
`localize-unity-project` and `unity-pipeline` (`build-gtk` was read and is not used: tech T-18). The roadmap follows tech wherever the
two overlap.

---

## The answer in one table

Minutes are the budget's (playtime-budget.md sections 2, 4 and 5); "cumulative" adds every
milestone before it. Calendar weeks are planning estimates for an AI-built, one-user production
(assumptions in [0.3](#03-calendar-and-effort-assumptions)); they are not commitments.

| Milestone | Scope in one line | Critical-path minutes added | Cumulative critical | Cumulative typical | Cumulative completionist | Calendar (weeks) | User time (hours) |
|---|---|---|---|---|---|---|---|
| **M0 Foundation** | Unity 6 URP project on the user's PC via Remote Control; git + LFS; code skeleton; Saga Script toolchain; whole prototype converted; story bot | 0 (the bot "plays" Act I as text) | 0 | 0 | 0 | 2–3 | 4–6 |
| **M1 Vertical slice** | Prologue + Ch 1 fully playable in greybox with every core system | **59** | 59 (1.0 h) | 59 | 59 | 8–12 | 20–33 |
| **M2 Act I** | Ch 2–5, the steading and Jorvik hubs, SQ1–SQ6 | 106 | 165 (2.75 h) | 221 (3.7 h) | 253 (4.2 h) | 10–14 | 25–40 |
| **M3 Act II** | Ch 6–10, Cyneburh and its satellites, SQ7–SQ12 | 126 | 291 (4.85 h) | 404 (6.7 h) | 466 (7.8 h) | 8–12 | 20–35 |
| **M4 Act III** | Ch 11–13, the Fens, Whitestone Hill, SQ13–SQ18 | 86 | 377 (6.3 h) | 538 (9.0 h) | 632 (10.5 h) | 8–12 | 20–35 |
| **M5 Act IV + endings** | Ch 14–16, the road, Haldwick 884 (six routes), the Epilogue and all 8 ending results, SQ19–SQ21 | 105 | **482 (8.0 h)** | **679 (11.3 h)** | 788 (13.1 h) | 10–14 | 25–40 |
| **M6 Side content** | all 16 activities (A1–D3), companion conversation sets, the three scheduled companion pieces (SQ-R1, Leofrun's memory, Sigtrygg's flashback; planned, not contingency), cross-act payoffs | 0 (side only) | 482 | **757 (12.6 h)** | **941 (15.7 h)** | 4–6 | 10–15 |
| **M7 Polish** | balance, accessibility, performance, bugs, signposting, release builds, art-swap proof | 0 | 482 | 757 | 941 | 6–10 | 15–25 |
| **M8 Playtime verification** | full-game playtests against the budget's pass criteria; the "10 hours" sign-off | 0 | 482 | 757 | 941 | 3–5 (overlaps M7) | 15–25 |
| **Total** | | **482** | | | | **about 57–85 weeks (13–20 months)** | **about 155–255 h** |

**When the 10 hours become real:** the completionist path passes 600 minutes at **M4** (632); the
typical path passes 600 minutes at **M5** (679, before any activity is built) and reaches the
757-minute budget at **M6**. Completionist is a range, 900–941, by which conditional content a run
can open (budget 4.2). The hard requirement is signed off at **M8** by measured human
playtime, never by bot estimates (section 2.3).

**Final art and real voice** are a separate, optional **Track F** (section 11) that can start after
M2 and runs on its own budget. The placeholder game is complete without it.

---

## Contents

0. [How to read this document](#0-how-to-read-this-document)
1. [How the game gets built: the working model](#1-how-the-game-gets-built-the-working-model)
2. [Minutes per milestone and how they are proven](#2-minutes-per-milestone-and-how-they-are-proven)
3. [System dependencies](#3-system-dependencies)
4. [M0 Foundation](#4-m0-foundation)
5. [M1 Vertical slice: Prologue and Chapter 1](#5-m1-vertical-slice-prologue-and-chapter-1)
6. [M2 Act I](#6-m2-act-i)
7. [M3 Act II](#7-m3-act-ii)
8. [M4 Act III](#8-m4-act-iii)
9. [M5 Act IV and the endings](#9-m5-act-iv-and-the-endings)
10. [M6 Side content, M7 Polish, M8 Playtime verification](#10-m6-side-content-m7-polish-m8-playtime-verification)
11. [Track F: upgrading to real art and voice](#11-track-f-upgrading-to-real-art-and-voice)
12. [What an AI-built placeholder game can and cannot reach](#12-what-an-ai-built-placeholder-game-can-and-cannot-reach)
13. [Changes to the source documents](#13-changes-to-the-source-documents)
14. [Risk register](#14-risk-register)
15. [Open questions](#15-open-questions)
16. [New flags](#16-new-flags)

---

## 0. How to read this document

### 0.1 Minutes and their assumptions

Every minute in this document is a **budget minute** from `playtime-budget.md`, which rests on its
section 1 assumptions: an average first-time player on **Warrior (Normal)**, voiced dialogue at
**150 words a minute** plus 10% acting, combat and stealth at the first-attempt lengths of budget 1.4
times the retry factors of budget 1.5 (skirmish ×1.25, duel and boss ×1.4, stealth ×1.2,
shield-wall ×1.2), jogging at 3.5 m/s, modest exploration, cutscenes watched. "Typical" is
completionist minutes × the budget's take-up for each quest and activity (budget 4.1). This
document never re-estimates a chapter; it adds the budget's rows in the order they get built.

Type codes, as everywhere: **E** explore / travel / menus, **C** combat, **S** stealth, **W**
shield-wall, **D** dialogue and choices, **K** cutscenes, **I** puzzles and investigation.

### 0.2 Three kinds of "minutes"

| Kind | Where it comes from | What it is good for | Counts toward the 10 hours? |
|---|---|---|---|
| **Budget minutes** | the beat sheets in the act documents (`beat … minutes=` in the Saga files, tech 7.2) | planning; checking that content was not lost | no |
| **Bot minutes** | the story bot adds the beat minutes of every path it plays (tech 8.4.6); the route runner times traversal in the real levels (2.2) | catching lost or bloated content on every commit, long before a human plays | no |
| **Measured minutes** | `PlaytimeTracker` telemetry from human playtesters, padding removed (budget 7.1–7.3) | the only proof of playtime | **yes** |

### 0.3 Calendar and effort assumptions

The tech document's milestone lengths (tech 10) assume a small human team (2–3 engineers, 1–2
designers). This roadmap re-estimates for the actual set-up: **Claude builds; the user decides,
plays and opens doors.**

| Assumption | Value used |
|---|---|
| Who writes code, Saga content, data assets, editor tools, tests and greybox levels | Claude, in work sessions, mostly through the Unity CLI and scripted Editor commands on the user's PC (section 1) |
| User's time | about **6–10 hours a week**: approvals, Editor gates, a feel review every two weeks, playtesting, finding playtesters, decisions |
| Where Unity runs | only on the user's PC (Windows; Unity 6.7.1f1, 6.6.7f1 and 7.0.0b2 installed; Unity CLI 1.0.1, per `HANDOFF.md`). The cloud session has no Editor and no GPU |
| PC availability | on and connected during working sessions; nothing runs there while it is off |
| Parallel work | at most **two** Unity worktrees at once on the PC (the PC has 24 cores and 32 GB, enough for two Editors); pure C# work (story core, rules, bot) runs in the cloud container in parallel |
| Playtesters | found by the user (friends, a small community); they play a build at home and send back their telemetry file (budget 7.1) |
| Art | placeholder only (tech 9, asset-list 13.1). Track F is not on this calendar |
| Confidence | **low to medium.** The two biggest unknowns are (1) how many feel-tuning loops real-time combat needs in M1, and (2) how fast playtesters can be found. Each milestone's range covers both |

User-hour estimates per milestone are broken down in each milestone's "What needs the user"
table.

### 0.4 Milestone numbering

M0–M5 keep tech section 10's names and content. Tech's "M6 Final art and polish" is split: **M6**
is now side content, **M7** polish, **M8** playtime verification, and final art becomes the
separate **Track F** (change PR-1). The asset list's priority codes map unchanged: **VS** = M1,
**A1** = M2, **L2** = M3, **L3** = M4, **L4** = M5; activity assets move to M6 (change PR-2).

---

## 1. How the game gets built: the working model

### 1.1 Two machines, one project

| Machine | What it holds | What runs there |
|---|---|---|
| **The user's PC** (Windows; attached to Claude sessions through **Remote Control**) | the git clone with the Unity project at `viking-game/unity/WolfOfTwoBloods/` (tech 1.2), its `Library/` cache, the Unity Editor and CLI, the user's git and GitHub credentials | everything that needs Unity: creating and opening the project, compiling, importing, `unity test`, `unity build`, scripted Editor commands (`unity command`, `script eval`), screenshots of scenes, profiling, playing the game |
| **The cloud session** (Linux container, this repository) | its own git checkout; the design documents | design documents; the pure C# story core and rules (`Wolf.Story`, `Wolf.Rules`) compiled and tested with plain .NET; the story bot's console runner (tech 8.4: it needs no Unity); the Node export of the prototype (tech 6.2); text-only edits to `.saga` files |

The two copies are **not synced**. Work moves through git: commit and push a branch from one side,
fetch it on the other, and the user reviews the commit before it is merged by its commit id. In
practice most Unity work is done by a session **attached to the PC folder**, so the edits land in
the PC copy directly and are committed and pushed from there with the user's own credentials.

### 1.2 Remote Control in practice

| Step | Who | Detail |
|---|---|---|
| 1 | user | In the Claude desktop app on the PC: Settings → Claude Code → Remote Control. Add the folder that holds the game's clone. `HANDOFF.md` names `C:\Users\conne\Documents\WolfOfTwoBloods`; the folder attached to the planning session today is `C:\Users\conne\Documents\BumperParty`. **Confirm which folder is the game's clone** (open question O-1). The folder must not be the home folder itself |
| 2 | Claude | A session asks for that folder; the user approves on the PC. From then on, commands and file edits in that session run on the PC, under the PC's own permission rules (the user may be asked to approve individual commands) |
| 3 | user | Keep the Claude app (or `claude remote-control` in a terminal in that folder) running while work happens. A session stays tied to the first computer it attaches to |
| 4 | both | Long jobs (a full PlayMode suite, a Windows build) run in the foreground on the PC within its time limit, or are split; scheduled jobs (per-commit and nightly) run from **Windows Task Scheduler** in a dedicated **CI worktree** (`../wolf-ci`, its own `Library/`, never opened in an Editor), because `unity test` refuses a project that an Editor already has open (exit 6). While the user's Editor is open, Claude runs tests inside it with the Pipeline's `run_tests`, only when `editor_status` shows `playMode: stopped` (tech 8.6) |

### 1.3 What Claude can and cannot check by itself

| Claude can | Claude cannot |
|---|---|
| compile, run EditMode and PlayMode tests, run validators, run the story bot and the route runner, build the game | feel the controls: input latency, weight, the "crunch" of a hit, camera comfort |
| open a scene by command, render screenshots and look at them; read profiler captures and logs | judge whether a moment is moving, funny or tense in play |
| read telemetry files and compare them with the budget | play the game for hours like a player; recruit or interview playtesters |
| write and re-time TTS voice by line id | sign in to Unity, accept the Editor terms or licences, spend money |

So every milestone has **human gates**: the feel review (every two weeks in M1, monthly after),
the user's own play-through of new content, and the playtests that produce measured minutes.

### 1.4 The rhythm inside a milestone

| Week pattern | What happens |
|---|---|
| Start | a milestone plan file (`viking-game/unity/MILESTONES.md`, kept in git) lists the chapters, beats, systems and tests in scope, copied from this document |
| Each working session | Claude picks the next item, builds it in a sandbox (`S_combat_arena`, `S_stealth_yard`, `S_shieldwall`: tech 5.21) or in its level, runs the tests, commits |
| Every two weeks | a Windows development build; the user plays it for about an hour and gives notes (feel, confusion, bugs) |
| Content complete | the chapter's bot checks are green; the route runner completes every branch; then **grey-box playtests** with telemetry (budget 7.2) |
| Milestone end | the acceptance table below is run in full; the user plays the whole milestone; **go / no-go** recorded in `MILESTONES.md`; a git tag `m<N>` |

---

## 2. Minutes per milestone and how they are proven

### 2.1 Cumulative minutes

Critical-path rows are budget section 2; side rows are budget 4.4. Activities are counted at M6
(change PR-2).

| Milestone | Critical path added (chapters) | Side quests added (typical / all) | Activities added (typical / all) | Cumulative critical | Cumulative typical | Cumulative completionist |
|---|---|---|---|---|---|---|
| M0 | 0 | 0 | 0 | 0 | 0 | 0 |
| M1 | 59 (Prologue 35, Ch 1 24) | 0 | 0 | 59 | 59 | 59 |
| M2 | 106 (Ch 2 30, Ch 3 22, Ch 4 28, Ch 5 26) | SQ1–SQ6: 56 / 88 | 0 | 165 | 221 | 253 |
| M3 | 126 (Ch 6 21, Ch 7 25, Ch 8 24, Ch 9 30, Ch 10 26) | SQ7–SQ12: 57 / 87 | 0 | 291 | 404 | 466 |
| M4 | 86 (Ch 11 30, Ch 12 20, Ch 13 36) | SQ13–SQ18: 48 / 80 | 0 | 377 | 538 | 632 |
| M5 | 105 (Ch 14 22, Ch 15 35, Ch 16 28, Epilogue 20) | SQ19–SQ21: 36 / 51 | 0 | **482** | **679** | 788 |
| M6 | 0 | scheduled companion content 13 / 24 (budget 4.4) | A 21 / 40, B 15 / 32, C 17 / 34, D 12 / 23 = 65 / 129 | 482 | **757** | **941** |
| **Check** | **482** = budget 2 | **197 / 306** = budget 4.2; + 13 / 24 scheduled | **65 / 129** = budget 4.3 | 482 | 757 | 941 |

The same as a picture (typical minutes, each `█` = 25 min; the `|` marks 600 min = 10 h, which M5 and M6 pass):

```
M1   59  ██                      |
M2  221  █████████               |
M3  404  ████████████████        |
M4  538  █████████████████████   |
M5  679  ███████████████████████████
M6  757  ██████████████████████████████
```

### 2.2 The two bots

| Bot | What it is | Runs | What it proves | What it cannot prove |
|---|---|---|---|---|
| **Story bot** (tech 8.4) | plays the whole compiled story graph (every Saga file, hub, quest and ending) headless in pure C#, with random, goal-seeking, critical-only, typical and completionist policies | every commit (200 random runs + all goal policies), nightly (5,000 runs + directed hub runs) | no dead ends; every sequence, hub option, quest route and key-choice option reachable; all 8 ending values (`red_ground`, `kinslayer`, `hall`, `wolf_alone`, `lord`, `jarl`, `lord_uneasy`, `jarl_uneasy`) and all 6 Ch 15 routes reachable; flags registered; **bot minutes** per path within ±10% of the cumulative budget and every chapter within ±15% on every branch | anything about the 3D levels |
| **Route runner** (in-engine auto-play; NEW, change PR-6, rewritten in review change T03) | a PlayMode bot in `Wolf.DevTools` that loads a chapter or quest from a `DevStartDef` and **plays it through the real game systems**: it drives the player by **simulated input into the `CharacterController` motor** (never teleporting, never a `NavMeshAgent` on the player), follows NavMesh paths that include auto-generated **`Traversal` links** for every climb, vault and squeeze, rides **spline adapters** for the Ride, Punt and Skate segments, and fights in a **"play combat" mode** (god mode, auto-target, auto-attack) so encounter scripts really run; choices come from a story-bot policy (details in 2.2.1) | per chapter **shard** nightly for finished chapters; on demand per level; plus the nightly **ending job** (2.2.1) | every branch of every level can be completed in the real scene (no soft-locks, no blocked paths, no missing triggers, no encounter that never ends); checkpoint spacing ≤ 3 min of beat time; **longest content-free stretch** ≤ 90 s (critical path) and ≤ 60 s (side content); chapter load ≤ 15 s, cell load ≤ 4 s, checkpoint retry ≤ 5 s (tech 8.7); a frame-time trace along the route; **each of the 8 endings plays through Ch 15, Ch 16 and the Epilogue in-engine and sets the expected `a4_ending`** | how long a human takes; whether it is fun |

#### 2.2.1 The route runner in four parts, and the nightly ending job

The first draft "walked the player along the NavMesh … and won or lost encounters through the debug
console", so it never really ran combat or encounter logic, and it could not cross climbs, vaults,
squeezes or the punt, skate and ride segments, which are off the NavMesh. Rewritten:

| Part | What it does |
|---|---|
| (a) Traversal links | at bake time an editor step generates a `NavMeshLink` with the custom area **`Traversal`** for every `TraversalVolume` (climb, vault, squeeze, ledge drop: tech 5.4). The runner paths with `NavMesh.CalculatePath` over the walkable areas **and** `Traversal`; when it reaches a link it triggers the matching traversal action through input (the same prompt a player presses) and waits for the action to finish |
| (b) Spline adapters | `RideAdapter`, `PuntAdapter` and `SkateAdapter` follow the segment's authored spline (the road, the channel, the ice route: tech 5.22.7, 5.22.8) by feeding steering and throttle input to `RideController`, `PuntController` and `SkateController`, so momentum, ice and gait rules run as in play |
| (c) Simulated input | the runner writes to the Input System's actions through an `InputTestFixture`-style virtual device into the **`CharacterController` motor**; no teleporting, no `NavMeshAgent` on the player, so speeds, collisions, triggers and the measured traversal times are real |
| (d) "Play combat" mode | god mode (no damage to the player), auto-target (lock on to the nearest threat) and auto-attack (lights and heavies on a cadence, blocks on telegraphs), so `CombatDirector`, waves, tokens, morale, surrenders, the shield-wall beat (Heave on every beat), stealth takedowns and the encounter's **declared effects** (tech 8.4.7) all run for real. The debug console's `encounter win\|lose` is allowed **only to force a lose branch** (a holmgang loss, Grim, the Ch 9 trial) that god mode cannot reach |

**Nightly ending job.** The story bot writes one fixture save per ending at the Ch 15 start (tech
8.4.5). Each night the job loads **each of the 8 ending fixtures** (`red_ground`, `kinslayer`,
`hall`, `wolf_alone`, `lord`, `jarl`, `lord_uneasy`, `jarl_uneasy`), plays **Ch 15, Ch 16 and the
Epilogue** with the route runner at **`Time.timeScale` 4–8** (4 in combat and shield-wall, 8 in
traversal) with **instant dialogue advance** and the fixture's scripted choices, and **asserts that
`SagaState`'s `a4_ending` equals the expected value** at the end card. It runs in a **development
Player build** (the `Windows Dev` profile, launched with a `-wolfRunner ending=<key>` argument) or in
batch mode in the `../wolf-ci` worktree (tech 8.6).

*Time estimate and assumptions:* Ch 15 + Ch 16 + Epilogue = 35 + 28 + 20 = **83 budget minutes** per
ending. With dialogue and cutscenes advanced instantly, about 45–50% of those minutes (the D and K
share: Ch 14–16 have D 17 + K 15 of 85 minutes and the Epilogue D 5 + K 11 of 20, budget 3) shrink
to near zero, leaving about 43–46 minutes of play; at an average time scale of
about 5 that is about **9–10 minutes** per ending, plus about 1 minute of loading. **8 endings ≈ 80–90
minutes** of wall time. The job is **sharded by chapter** (Ch 15 route shards from the route fixtures,
Ch 16 + Epilogue shards from the ending fixtures) so a failure points at one chapter and the shards
can be spread over the night (02:00–06:00) beside the other nightly jobs. The chapter shards of the
whole-game route runner use the same sharding: one shard per chapter per branch, at most about 4
hours a night in total; chapters whose content did not change since the last green run are skipped.

### 2.3 Measured playtime: when and how many testers

The budget's playtest protocol (budget 7.2) is the target. The roadmap places it:

| Test | Budget's sample | Where in the roadmap | Minimum if testers are short (change PR-7, needs sign-off) |
|---|---|---|---|
| Grey-box chapter test | 5 testers per chapter | at the end of each chapter's build, every milestone M1–M5 | 3 testers per chapter, with the gap filled at the act test |
| Act test | 8 new players per act | end of M2, M3, M4, M5 (M1 runs the Prologue + Ch 1 as its "act") | 5 new players |
| Full-game test | 6 players, about 3 sessions each | an **early read** at M5 (3 players) and the **formal test** at M8 (6 players) | none: the M8 gate keeps 6 |

**Pass rules** (budget 7.2, used at every milestone for the content in scope): each chapter's median
within ±15% of its budget; each act's median within ±10%; padding ≤ 5% of measured minutes in any
chapter; dialogue + cutscenes ≤ 45% of each **act's** measured minutes and ≤ 65% of any chapter's,
except the named exceptions Ch 12 and the Epilogue (budget 7.4; audit pass 2, F1). At M8 also:
critical path median **465**–540 min, typical median ≥ 660 min with the **25th percentile ≥ 600 min
(10 h)**, completionist median 840–990 min.

**When a measurement misses** (budget 7.4): a chapter more than 15% short gets its planned optional
beat or a reserve item; more than 15% long is cut (travel first, then words, then encounter
length); never padded.

---

## 3. System dependencies

### 3.1 The dependency chains

Each arrow means "must exist before". Systems marked `*` are on the longest chain; a slip there
slips the whole roadmap.

```
STORY CHAIN (M0, mostly pure C#; the bot hangs off it)
  StoryState + condition/effect grammar ──► Saga parser/compiler ──► Saga runner ──► story bot
        │                                          │
        │                                   SagaImporter + validators ──► prototype converted (184 scenes)
        ▼                                          ▼
  Save v1 ──► CheckpointService (M1)       DialogueRunner + choice UI (M1) ──► MissionDirector + beats (M1)
                                                   │                              │
                                   Timeline CutscenePlayer (M1)          Quest/Journal (M1 basic, M2 full)
                                                                                  │
                                                         HubService, schedules, shops (M2) ──► crowds (M3)
                                                                                  │
                                                                   CellStreamer (M4 Fens, M5 road)

ACTION CHAIN (M1 → M5)
  *PlayerController/Traversal ──► *Cinemachine rigs ──► *Melee combat + hit-stop ──► *Enemy HFSM + attack tokens
        │                                                  │                                │
        ├─► RideController (M1 basic, M2 full)             ├─► Holmgang rules (M1)          ├─► CompanionAI (M1 basic)
        ├─► ShipDeck (M2) ──► Shield-Roof (M5)             ├─► BossDirector (M3 Waldric)    │
        └─► Punt, Skate, Ice, Warmth (M4)                  │     └─► 3-phase Hrolf (M5)     │
                                                           ▼                                ▼
                                    *ShieldWallDirector (M1 small) ──► *BattleDirector + formation rendering (M2 Ashby)
                                                                   ──► huge battle, ally events, champion duel (M4 Whitestone)
                                                                   ──► SiegeKit, route director, support events (M5 Ch 15)

STEALTH AND INVESTIGATION
  AI perception (M1) ──► child stealth + listen zone (M1) ──► full stealth: tailing, escort, bluff (M2)
                                                        ──► TailController crowd blend (M3) ──► snow tracks, reeds (M4) ──► hounds (M5)
  InteractionSystem (M1) ──► tracking clues, rune casting (M1) ──► clue search, memory board (M2)
                         ──► InvestigationBoard tablet, Press, deductions, Witan favour (M3)
  ParleyDuel (M2 Ch 4 Thing, pure C#: tech 5.22.1) ──► M4 Whitestone parley ──► M5 Ch 15 Parley route
  MiniGameHost (M1 knife post) ──► Horn and Hold, the Pax, translation (M3) ──► tafl, hunts, Yule games (M6)

ENDINGS
  FactionService + EndingResolver maths (M0, pure C#) ──► MusterService snapshot (M5) ──► Standoff, hall fire, epilogue vignettes, fate cards (M5)
```

### 3.2 Dependency table

| System (tech names) | Needs first | First milestone | First content that needs it | Later growth |
|---|---|---|---|---|
| `StoryState`, grammar, `FactionService` maths, `NameMeter`, `EndingResolver` (pure) | — | M0 | the converted prototype | Act II–IV flags each milestone |
| Saga parser, compiler, runner, importer, validators | `StoryState` | M0 | all dialogue | Yarn Spinner fallback decided at end of M1 month 2 (tech 2.4) |
| Story bot | Saga runner | M0 | Act I as text | goal policies per ending (M5), directed hub runs (M2 on) |
| Boot/Core, services, event bus, `GameModeService` | — | M0 | everything in Unity | — |
| Save v1, `CheckpointService` | `StoryState`, `SceneService` | M0 / M1 | Prologue checkpoints | migrations per schema change |
| `PlaytimeTracker` | mode stack, mission director events | M1 | M1 acceptance | per-quest and activity events (M2, M6) |
| `TraversalController` (child and adult) | Input System, Cinemachine | M1 | Prologue hall | climb, vault, swim (M2) |
| `RideController` | Traversal, Splines | **M1 (basic trot)**, M2 full | Ch 1 beat 1 rides Kolfaxi to the hall | gallop, mounted walk-and-talk (M3 Ch 8, M5 road) |
| Melee combat, `IHitStopService`, Valour, wounds | Traversal, camera, `Wolf.Rules` | M1 | Prologue 871 duel, 875 raid | Thegn style (M3), Chilled/Frostbitten (M4) |
| Enemy HFSM, attack tokens, perception | combat, AI Navigation | M1 | 875 farmstead waves | archetypes per act |
| Holmgang rules | combat | M1 | Ch 1 holmgang | champion duel (M4), Thing-field reserve circuit |
| `ShieldWallDirector` | combat, AI, Splines (rail cam), drum `BeatClock` | M1 (small) | Prologue training wall | Ashby large wall + betrayal (M2); Whitestone (M4); siege (M5) |
| `BattleDirector`, `CrowdDirector`, formation soldiers (one `MeshRenderer` each with a procedural Shader Graph sway, no `MaterialPropertyBlock`s, so the GPU Resident Drawer batches them; `FormationRenderer` with `Graphics.RenderMeshInstanced` above ~300 per block: tech 5.5) | shield-wall, GPU Resident Drawer | M2 | Ch 5 Ashby | Cyneburh crowds and `CrowdFlowSpline` fleeing townsfolk (M3), Whitestone ~400 with `FormationRenderer` (M4), moor army (M5). The vertex-animation (VAT) baker is **optional Track F polish** (11), not M2 work |
| `StealthDirector` (child stealth, listen zone) | perception | M1 | Prologue yard and tapestry | tailing, escort, bluff (M2); snow tracks, reeds (M4); hounds (M5) |
| `TailController` | stealth, Splines | M2 | Ch 4 tail Hrolf | crowd blend in Cyneburh (M3 Ch 7, SQ7) |
| `InteractionSystem`, `InvestigationSystem` (tracking, rune casting) | UI Toolkit | M1 | Prologue Hwita trail; Ch 1 rune casting | archive search with smoke timer (M2 Ch 2); memory board (M2 Ch 3) |
| `InvestigationBoard` (tablet, Press, deductions, accusations), Witan favour | dialogue, UI | M3 | Ch 6 tutorial, Ch 7 poison, Ch 9 Witan | SQ7, SQ12; parley cards (M4, M5) |
| `MiniGameHost` | UI, input | M1 (knife post) | Ch 1 beat 2 knife-throwing | Horn and Hold, the Pax, translation (M3); tafl, hunts (M6) |
| `TimelineDirector` / `CutscenePlayer`, cutscenes split into parts at each choice (a Saga `choice` between parts, no branching inside a Timeline: tech 5.8), skip parity | Timeline, Cinemachine, dialogue | M1 | 14 VS Timelines | 134 + 12 memory Timelines by M6 (counted by cutscene id; a split cutscene is still one id) |
| `HubService`, `ScheduleRunner`, shops, `HubStateService` | quests, scenes | M2 | winter hub after Ch 1 | Cyneburh 4 states (M3); Fens frozen/thaw (M4); road (M5) |
| Progression, skill trees, inventory, trinkets | `Wolf.Rules`, UI | M1 (weapon choice only), M2 full | Ch 1 weapon choice | respec, Valhalla (M7) |
| `ShipDeck` | traversal | M2 | Ch 2 voyage | sea assault Shield-Roof (M5) |
| `PuntController`, `SkateController`, `IceSurfaceSystem`, `WarmthSystem`, fog zones | traversal, NavMesh area costs, Decals | M4 | Ch 11 | — |
| `CellStreamer` | `SceneService`, per-cell NavMesh | M4 | Fens islands | 12 road cells (M5) |
| `CampService`, `AmbushPlanner` | quests | M4 | Ch 11 camp | — |
| `MusterService`, `RouteDef` director, `SiegeKit`, `TideClock`, `StandoffController`, mounted enemies that dismount (tech 5.22.7) | battle, stealth, factions | M5 | Ch 14–16 | — |
| `HallFireController` (staged fire, carving volumes: tech 5.22.10) | Timeline, AI Navigation | M3 (Ch 10 burning burh) | Ch 10 | Ch 16 burning hall (M5) |
| `TimeOfDayService`, `WeatherService` (tech 5.22.2) | — | M1 | Prologue night and fire | Fens fog (M4), Midsummer dusk (M5) |
| `ParleyDuel` (tech 5.22.1) | `Wolf.Rules`, UI | M2 | Ch 4 Thing debate | Ch 15 Parley route (M5) |
| `TrackSystem`, `ScentSense`, `PlayerAvatarService.Swap`, `RowingStation`, Fens movers on splines (tech 5.22) | perception, traversal | M2 (rowing), M3 (kennel lure, horse race), M4 (tracks, Eydis duel, skaters and punts) | Ch 2 voyage | hounds (M5) |
| Epilogue vignettes, fate cards, saga montage | `EndingResolver`, Timeline | M5 | Epilogue | — |
| Localization (English UI string tables; dialogue keeps `#ln:` ids but its per-chapter String Tables wait for a second locale: tech 5.16), TTS VO render script (VO is a gitignored build product: tech 5.14) | Saga line ids | M1 | every line | pseudo-locale (M7), dialogue tables and more locales (only if approved) |
| Accessibility baseline (subtitles, remapping, reduce flicker, camera shake, assisted mini-games) | UI, settings | M1 | Prologue fire | full pass M7 |
| Difficulty: Story and Normal / Hard / Valhalla | `Wolf.Rules` | M1 / M2 / M7 | — | — |

### 3.3 What this means for the order

1. **The story chain comes first and is cheap to test.** Every later milestone stands on the
   Saga toolchain; it is in M0 so content can be checked by the bot before any level exists.
2. **The vertical slice must contain the start of every chain.** The Prologue and Ch 1 already use
   traversal, riding, dialogue and choices, timed choices, cutscenes, child stealth, a listen zone,
   tracking clues, rune casting, a tutorial duel, wave skirmishes, the holmgang, a small shield-wall,
   a mini-game, factions, saves and checkpoints. If any of these fails in M1, it fails cheaply.
3. **Shield-wall grows in four steps** (small M1 → large M2 → huge M4 → siege M5). Formation
   rendering (procedural Shader Graph sway, no `MaterialPropertyBlock`s: tech 5.5) must exist in M2
   because Ashby needs it; `FormationRenderer` for blocks over ~300 is needed by M4 (Whitestone).
   No vertex-animation baker is needed for either (it is optional Track F polish).
4. **Act III has the most new traversal** (punt, skates, ice, warmth); it is late enough that the
   core is stable, and nothing before it depends on it.
5. **Act IV is mostly re-use** (one Haldwick, built in M1 for 867 and re-dressed), plus the route
   director and endings. It is the integration milestone, so it carries the first full-game read.

---

## 4. M0 Foundation

**Goal:** a Unity project that builds, a code skeleton that obeys the Unity 7 avoid-list
(tech 1.4), and the whole prototype story running as data under a bot, before any level exists.

### 4.1 Scope

| Area | Items | Source |
|---|---|---|
| Machine set-up | Remote Control on the PC (1.2); Git LFS installed on the PC; the clone on the right branch; the PC's GPU recorded (`nvidia-smi`) for performance notes | `HANDOFF.md`, 1.2 |
| Unity sign-in and terms | `unity auth status --format json` and `unity license status --format json` (the sign-in reads "stale"); re-sign-in and `unity terms accept` **only after the user says yes** | tech 1.1, new-unity-project |
| Project creation | the user first runs `unity terms accept 6000.7.1f1` (human gate); then `unity projects create "WolfOfTwoBloods" --output-dir viking-game/unity --editor-version 6000.7.1f1 --template 3d --no-cloud --format json` (**`--no-cloud` is required**: without it the create links to Unity Cloud by default and adds sign-in, Remote Config and Cloud Save, against tech Q8), with `--no-initial-commit` if linked to version control by the CLI; `UNITY_NO_CLOUD=1` set for every scheduled job; Unity `.gitignore` entries plus the generated-VO folder; LFS patterns from tech 1.2 | tech 1.2 |
| Settings | Force Text serialization, visible meta files, UnityYAMLMerge (`unity vcs merge-setup`), Input System only, domain and scene reload off, Linear + HDR, Forward+, the visual baseline (global Volume, camera post-processing on) | tech 1.1–1.2 |
| Packages | the create's default scaffolding already installs the Pipeline package, Cinemachine and Run In Background: **verify and pin** those; add every other package of tech 2.1's M1 list with `unity command package add <name>@<version>` at an exact version (Timeline, AI Navigation 2.x, Animation Rigging, Addressables, Localization, Splines, ProBuilder, Newtonsoft JSON, Code Coverage), Cinemachine pinned to an exact 3.1.x; never by hand-editing `manifest.json` | tech 2.1 |
| Code skeleton | the folder layout and the **8 assembly definitions** of tech 3.1–3.2 (`Wolf.Rules` holds the story core, the rules maths and the XP curve with no engine references, built as netstandard2.1 / `LangVersion` 9 so it also compiles in the cloud); `Boot`, `Core`, `Frontend` scenes; service registry; event bus; `GameModeService`; `SceneService` stub; the play-from-any-scene hook and `DevStartDef` | tech 3 |
| Story core | `StoryState`, the condition and effect grammar (tech 4.3), generated `Flags.cs` and `Ids.cs` from the bible's flag tables and every act document's "New flags" table, faction tiers, `NameMeter`, Oath, bonds and trust, the `EndingResolver` with one test per row of bible 7.2 | tech 4, bible 4, 6, 7 |
| Saves | save v1: versioned JSON, atomic write, `.bak`, a round-trip test | tech 4.5 |
| Saga toolchain | parser, compiler, runner, `SagaImporter` (`ScriptedImporter`), line-id assignment, the validator with the prototype's 19 broken fixtures, Graphviz/Mermaid graph output from the compiler (no Graph Toolkit, no VS Code grammar: tech T-18) | tech 6–7 |
| Prototype port | `Tools/saga-export/export.mjs` (Node, `vm`, stubbed `Game`), `convert.mjs` with `PortMap.csv`, `SpeakerMap.csv`, `StageMap.csv`; **all 184 prototype scenes (5,849 nodes) converted** into `.saga` files and imported | tech 6.1–6.4 |
| Beat metadata | `beat` statements for the Prologue and Ch 1–5 copied from act1's beat sheets, so the bot can estimate Act I minutes | act1 4.4–9.4 |
| Story bot (short) | random, critical-only and Act I goal policies, the Act I part of the interval analysis, and the declared-effects rule for Act I encounters (`EffectDeclarationValidator`), in EditMode and as a .NET console runner | tech 8.4, 8.4.7 |
| Automation | the CI worktree `../wolf-ci` (own `Library/`, never opened in an Editor); a test-and-build script for it (`unity test` EditMode and PlayMode smoke, a `Windows Dev` build with Addressables content built on player build); the per-commit and nightly jobs on **Windows Task Scheduler** (the only CI route); exit-code gate: 0 pass, 8 tests failed, 14 timeout, 6 / 15 infrastructure | tech 8.6 |
| Unity 7 rehearsal set-up | the monthly rehearsal script on its own worktree `../wolf-u7` with no Editor open on it: `unity projects upgrade <worktree> --to <7.x> --no-cloud --yes` (without `--no-cloud` an unlinked project exits 2 with `CLOUD_CHOICE_REQUIRED`); before each new 7.x Editor the user runs `unity terms accept <version>`; the user opens Project Auditor with `unity projects audit --workflow upgrade` and `--workflow coreclr` and clicks *Analyze* (those commands only open the window) until a batch report method is proven; results in `UPGRADE_LOG.md` (API Updater count, CoreCLR blockers, test results). First run on the installed 7.0.0b2, logged only | tech 1.5 |
| Camera evaluation | `S_camera_eval`: the outdoor Cinemachine rig on 6.7 for 10 minutes (a `CinemachineDeoccluder` stack overflow was seen on 6000.4–6000.6); fall back to `CinemachineDecollider` plus a short raycast if it fails | tech 5.2 |
| Housekeeping | `MILESTONES.md`; the licence sheet (`Licences.csv`, asset-list P5); resolve the `Assets/_Wolf/` vs `Assets/_Game/` folder-name clash (change PR-9) | — |

### 4.2 Deliverables

1. The Unity project in git (first commit with every `.meta` file), opening cleanly on the PC.
2. The full Act I + Prologue story as `.saga` files under `Content/Saga/act1/`, imported with zero
   validator errors.
3. EditMode test suite: grammar, tiers (every boundary), endings (every row and overlap note),
   saves, Saga statements, the 19 broken fixtures.
4. Story bot report for Act I: coverage, dead ends, flags, **bot minutes**.
5. A Windows development build that boots to an empty Frontend menu.
6. A first Unity 7 rehearsal report (informational).

### 4.3 Minutes added

**0 playable minutes.** The bot's critical-only estimate for the Prologue and Act I must come out
at **165 ± 10% (149–182)** bot minutes, which shows that no beat was lost in conversion.
*Assumption:* bot minutes = the sum of the `beat … minutes=` values on a path, which are act1's
beat-sheet minutes (already including retry factors).

### 4.4 Acceptance tests

| # | Test | Pass |
|---|---|---|
| M0-1 | `unity test <project> --mode EditMode` | exit code 0 |
| M0-2 | Saga import of the converted prototype | 0 errors; every `#ln:` id unique; every speaker mapped to a bible id |
| M0-3 | Validator parity | all 19 broken fixtures reported (tech 6.5) |
| M0-4 | Story bot, 200 random Act I runs + critical-only + Act I goal policies | no failures; 100% of the 184 converted scenes entered across the runs; every Act I key choice option taken |
| M0-5 | Bot minutes, Prologue + Act I critical-only | 149–182 on every branch |
| M0-6 | Code scans | no legacy `Input.`, no `Resources/`, no `Find*` in runtime code, `Wolf.Rules` with `noEngineReferences` and compiling as netstandard2.1 in the cloud, no `com.unity.services.*` package or `Assets/PlayerAuthentication/` (the create was `--no-cloud`), every package pinned (tech 1.4, 8.5) |
| M0-9 | Scheduled jobs | one per-commit and one nightly run complete in `../wolf-ci` while the user's Editor is open on the working copy, with no exit 6 |
| M0-10 | Camera evaluation | 10 minutes of `S_camera_eval` with no exception, or the fallback rig chosen and recorded |
| M0-7 | Windows development build | `unity build` exit code 0; boots to Frontend |
| M0-8 | Boot from any scene | pressing Play in an empty level scene runs the bootstrap |

### 4.5 What needs the user

| Need | When | Estimate |
|---|---|---|
| Turn on Remote Control on the PC and add the game's folder; confirm which folder (O-1) | day 1 | 0.5 h |
| Say yes (or no) to the Unity sign-in refresh, the licence check and the **Unity Editor terms**; be at the PC for the first `unity open` in case a dialog appears | day 1–2 | 0.5–1 h |
| Install Git LFS if missing; approve the first push | day 1–3 | 0.5 h |
| Approve commands on the PC during set-up, including the Task Scheduler jobs | first week | 1–2 h |
| Decide: Unity project in this repository (`viking-game/unity/`, tech 1.2) or a new repository (O-2) | first week | 0.5 h |
| Run the first Project Auditor analysis on the 7.0.0b2 rehearsal worktree (accept its terms first) | end | 0.25 h |
| Look at the empty build and the bot report | end | 0.5 h |
| **Total** | | **about 4–6 h** |

**Duration:** 2–3 weeks. *Assumptions:* the Saga toolchain is about 5 engineer-weeks of work for a
human (tech 2.4); Claude writes it faster, but the importer, the converter tables and the fixtures
need several compile-and-fix loops on the PC.

---

## 5. M1 Vertical slice: Prologue and Chapter 1

**Goal:** about an hour of the real game, start to finish, in greybox with placeholder art, that
proves every core system feels right and that the minutes hold. If the slice is not fun, nothing
after it is built until it is.

### 5.1 Scope: content

| Content | Budget minutes | Prototype scenes that port directly (act1 4.4, 5.4) | New in 3D |
|---|---|---|---|
| **Prologue: The Night of Wolves** | **35** (E 7, C 5, S 6, W 3, D 6, K 7, I 1) | `pro_start`, `pro_feast`, `pro_hall`, `pro_hall_leofrun`, `pro_hall_osric`, `pro_hall_bishop`, `pro_scar`, `pro_tapestry`, `pro_night`, `pro_postern`, `pro_attack`, `pro_table`, `pro_carried`, `pro_montage_871`, `pro_training`, `pro_montage_875`, `pro_farmstead`, `pro_ships` (all 18) | hall free roam with movement tutorial; Hwita tracking trail; child stealth yard; hide-and-run through the burning hall (kitchen passage); playable 871 sword lesson; training wall 8 v 8; farmstead waves |
| **Ch 1: Ulfr Sigtryggsson** | **24** (E 5, C 4, D 9, K 5, I 1) | `ch1_start`, `ch1_arrive`, `ch1_hall_entry`, `ch1_hall`, `ch1_hall_eydis`, `ch1_hall_sigtrygg`, `ch1_hall_skald`, `ch1_hall_thrall`, `ch1_hall_godi`, `ch1_hall_hrolf`, `ch1_toast`, `ch1_insult`, `ch1_night`, `ch1_weapon`, `ch1_vigil`, `ch1_holmgang`, `ch1_win`, `ch1_kill`, `ch1_after_*` (kill, spare, ransom, yield, loss), `ch1_fireside`, `ch1_end` (25 scenes) | the ride to the hall on Kolfaxi; Yule free roam with 5 hotspots and the knife post; the grove walk; rune casting (pick 3 of 9 staves); the holmgang (3 shields, the cloak) |
| Voiced lines | about **5,600 words** of TTS (asset-list 14); about 880 lines (cutscene list 13) | trimmed per act1 2.3 (Prologue whole, Ch 1 −10%) | — |
| Cutscenes | **14 Timelines** (asset-list 12) | from the prototype's `cutscene` shot lists (as stubs) | staging and cameras |
| Scenes | **15** (asset-list 12): 4 system, 2 development gyms, the montage stage, `L_haldwick_867`, `L_sigtrygg_steading` + `_871`, `_875`, `_yule`, `_ch01`, `L_sacred_grove`, `L_first_raid_farmstead` | — | greybox on the 0.5 m grid, landmarks first |
| Placeholder assets | 23 named characters, 28 generic recipes, 4 enemy classes, ~300 clips (CC0 libraries first, GEN poses, Mixamo only for gaps: tech 9.7; asset-list 13.1), ~50 VFX, 4 area music sets, ~280 SFX events (asset-list 13.1, 14) | — | built with the recipe builder (asset-list 13.1 step 2) |

The slice ends at the Ch 1 chapter-end card. The winter hub is **not** in M1 (it is M2); the slice
build drops the player into a "to be continued" card instead.

### 5.2 Scope: systems

Tech 10's M1 list, plus three items the Prologue and Ch 1 need that tech placed in M2 (change PR-3):

| Group | Systems |
|---|---|
| Moving | `TraversalController` (child: walk 1.2, crouch 0.9, run 4.0 m/s; adult: walk, jog, sprint, crouch, vault low walls), **basic `RideController`** (trot and canter on a spline road, for the Ch 1 arrival), Cinemachine 3.x exploration and lock-on rigs, impulse |
| Talking | `DialogueRunner` with the shot selector, choice UI, timed choices with defaults, walk-and-talk, "Two Tongues" language tags, think lines to the Journal (at most 2 voiced per scene), barks |
| Watching | `CutscenePlayer` (Timeline + Cinemachine), choices **between cutscene parts** (one `cs_` id split into parts; the Saga choice runs between them; no branching inside a Timeline: tech 5.8), skip with effect parity, chapter cards |
| Fighting | melee (light, heavy, block, parry, riposte, dodge with 0.25 s i-frames vs light attacks, stamina, Valour, wounds, telegraphs, hit-stop), attack tokens, enemy HFSM, 4 enemy archetypes, tutorial duel, wave skirmish, **holmgang rules**, basic `CompanionAI` (follow, fight beside) |
| Sneaking | perception (vision cones, hearing), child stealth (being seen resets to the last hiding spot), **listen zone** (the tapestry), hide-and-run chase |
| Thinking | `InteractionSystem` (hotspots, examine view), tracking clues, rune casting, **knife-post mini-game** (Ch 1 beat 2) |
| Fighting in line | small `ShieldWallDirector` (training wall 8 v 8: line strength, morale, push, Heave on the drum beat, Lock Shields / Heave Together / Hold!) and the `BeatClock` |
| State | factions with toasts, Name, Oath, bonds; weapon choice (sword, bearded axe, Dane axe) with its animation sets; checkpoints (2–4 per chapter, health restored to at least 60%); saves |
| Shell | Frontend, pause, settings (audio, controls with remapping, subtitles, camera, accessibility baseline: reduce flicker, camera-shake scale, subtitle size, assisted mini-games), HUD, a basic Journal, difficulty Story and Normal |
| Audio | mixer (made once by hand: tech 5.14), `MusicDirector` with stems, ambience beds, `VoicePlayer` with TTS lines by id |
| Measurement | `PlaytimeTracker` (all of tech 5.20), the telemetry merge tool, the **route runner** (2.2) |
| Production | localization set-up (English **UI** string tables; dialogue keeps its `#ln:` ids and gets per-chapter tables only if a second locale is approved: tech 5.16), Addressables groups with *Build Addressables on Player Build* (tech 9.4, 8.6), the `VisualDef` art swap (tech 9.3) with placeholders only and `VisualTier = Placeholder`, the TTS render script with VO as a gitignored build product (tech 5.14), the animation import profiles including the Generic horse (tech 9.7), debug console and overlays |

### 5.3 Deliverables

1. A Windows development build: Frontend → Prologue → Ch 1 → end card, with saves and settings.
2. The four sandboxes (`S_combat_arena`, `S_stealth_yard`, `S_shieldwall`, a traversal gym).
3. Telemetry reports from the slice playtests with measured vs budget minutes per beat.
4. A feel-review log (one entry every two weeks) and the tuning values it changed (all in `*Def`
   assets, never in code).
5. The Saga go / no-go decision at the end of the second month (tech 2.4).
6. Performance captures of the burning hall and the steading.

### 5.4 Minutes added

**59 budget minutes** (Prologue 35 + Ch 1 24): E 12, C 9, S 6, W 3, D 15, K 12, I 2. *Assumptions:*
budget 3 beat sheets for the two chapters; average Normal player; all cutscenes watched. The brief
for this document said "about 50 minutes"; the binding budget gives 59, and 50 is the bottom of its
±15% band (change PR-4). The A5 Yule games are reachable in Ch 1 free roam but are counted at M6.

### 5.5 Acceptance tests

| # | Test | Pass |
|---|---|---|
| M1-1 | All EditMode tests, validators, the short story bot | green |
| M1-2 | PlayMode smoke (every VS scene loads and unloads cleanly), navigation path tests, combat feel tests (parry window edges at 30/60/144 fps), token test, stealth detection timing, shield-wall beat-clock drift < 5 ms over 10 min, cutscene skip parity, save-and-load mid-chapter (tech 8.3) | green |
| M1-3 | Route runner: Prologue and Ch 1 on every branch (the answers to Sigtrygg, the Saxon boy spared or killed; holmgang kill, spare, ransom, yield, lose) | completes; no content-free stretch over 90 s; checkpoint spacing ≤ 3 min; loads ≤ 15 s |
| M1-4 | Story bot minutes, critical-only | Prologue 30–40, Ch 1 20–28 on every branch |
| M1-5 | **Measured playtime**, 5 grey-box testers (budget 7.2) | median **Prologue 30–40 min, Ch 1 20–28 min, together 50–68 min** (59 ± 15%); padding ≤ 5%; dialogue + cutscenes ≤ 45% for the Prologue + Ch 1 together (act-level cap) and ≤ 65% per chapter (Ch 1 is 58% by design; budget 7.4) |
| M1-6 | Performance (the PR-8 proxy until a reference-class PC is available): the burning hall and the Yule steading | proxy pass (below); managed allocation ≤ 1 KB per frame in gameplay and no GC spike over 1 ms in a 10-minute soak (tech 8.7); RAM ≤ 4 GB (placeholders) |
| M1-7 | Feel gate | the user signs off movement, camera, combat (light, heavy, parry, holmgang) and the training wall after at least four feel reviews |
| M1-8 | Tester survey (one line each) | at least 4 of 5 testers say they would keep playing; every "lost" moment the observers note has a fix logged |

*Performance note (rewritten in review change T20):* the user's PC (24 cores, an NVIDIA GPU) is
faster than the reference class, so a GPU time measured there at native 1080p says little about a
mid-range or minimum PC. The proxy therefore **loads the GPU harder and scales the budget by a
measured ratio**:

| Step | Rule |
|---|---|
| Load | captures on the user's PC run at **render scale 1.5× of 1080p** (or at native 4K if the monitor allows), High settings, the fixed camera paths of tech 8.7 |
| Ratio | once, at M1, the same capture path is run on a **reference-class GPU** (a tester's RTX 3060 / RX 6600 class PC, or a rented cloud machine with a comparable GPU for an hour) and on the user's PC at 1.5×; `ratio = reference GPU ms ÷ user-PC GPU ms (1.5×)`, recorded in `MILESTONES.md`. *Assumption until measured:* ratio ≈ 1.5 (a high-end card at 2.25× the pixels is still faster than a 3060 at 1×) |
| Budget | proxy GPU budget = **14 ms ÷ ratio** (tech 8.7's reference GPU budget); with the assumed ratio 1.5 that is **≤ 9.3 ms** at 1.5× scale. Main thread: ≤ 8 ms on the user's PC (about half of 16.7 ms, for the slower CPU) |
| Minimum spec | the minimum-class target (30 fps Low) gets its own check **monthly from M3**, on a borrowed or rented minimum-class machine (GTX 1060 / RX 580 class), not inferred from the proxy |
| Re-check | the ratio is re-measured at M5 and M7 with the real reference-class captures that replace the proxy |

### 5.6 What needs the user

| Need | Estimate |
|---|---|
| Feel reviews every two weeks (play the latest build, give notes) | 4–6 × 1 h |
| Play the whole slice at the end and at the midpoint | 2 × 1.5 h |
| Find 5 playtesters; send them the build; collect telemetry files and short answers | 3–5 h |
| Approvals on the PC, Editor gates (the audio mixer groups are made by hand once: tech 5.14), the Saga go / no-go | 3–5 h |
| Decisions: TTS engine (tech Q9), gamepad glyphs (tech Q6), whether TTS can go in external builds (asset-list OQ2) | 1–2 h |
| **User animation download** (review change T12): Claude fetches the CC0 libraries by script and builds a **gap list** of clips they and GEN poses cannot cover; the user downloads those from **Mixamo with their own Adobe login**, capped at about **80 clips** for the slice, into a folder outside the repository (tech 9.7). *Estimate:* 80 clips × 4–6 min each (search, set in-place and skin options, download, name by the gap list) ≈ 5.5–8 h, rounded to **5–8 h**. If the CC0 libraries prove thin and the gap list grows toward the full ~300 clips, this becomes **8–12 h** after batching and must be agreed before it starts | 5–8 h |
| Optional purchase: a gamepad if there is none; nothing else is required (CC0 animation libraries and audio, an offline TTS engine; Mixamo is free with an Adobe account) | — |
| **Total** | **about 20–33 h** |

**Duration:** 8–12 weeks. *Assumptions:* combat feel takes 3–6 review loops; the ~300 clips are
fetched (CC0) or downloaded by the user (the Mixamo gap list), then imported and retargeted by
script; levels are built from data by editor tools and checked by
screenshot; two worktrees in parallel (systems and levels).

---

## 6. M2 Act I

**Goal:** the whole first act playable with its two hubs and its six side quests: about 3.7 hours
for a typical player from the start of the game.

### 6.1 Scope

| Content | Budget (critical / side all / side typical) | Prototype scenes that port directly | New in 3D (act1 6–10, side-content 3) |
|---|---|---|---|
| Ch 2 The Monastery Raid | 30 / – / – | `ch2_*` (18 scenes), including `ch2_landing`, `ch2_gatefield` | walkable deck of the *Sea-Wolf*; beach and gate-field waves; the archive search under a 4-min smoke timer; running fight through the fire |
| Ch 3 The Old Man in Chains | 22 | `ch3_*` (19) | memory board; free (stealth 5 min), buy (Orm's debt or a wager), leave (the Frisian ship) routes, each 22 ± 15% |
| Ch 4 The Spear-Thing | 28 | `ch4_*` (25), including `ch4_camp_menu` and the visits | the Jorvik camp and market; the Thing debate (4 rounds); tail Hrolf through the ruins; the bathhouse listen zone; Grim duel on the caught branch |
| Ch 5 The Ford at Ashby Ridge | 26 | `ch5_*` (14), `ch5_road`, `ch5_village`, `ch5_scout`, `act1_end` | march with walk-and-talk; the burned village; scout chase; the large shield-wall and Hrolf's betrayal; the Act I summary |
| Winter hub and spring hub (`hub_winter`, `hub_spring`) | ~2 per visit (inside Ch 2 and Ch 4 E) | `hub_winter`, `hub_spring` (12 hub scenes; talks port, the menu becomes the 3D steading) | the steading at 250 × 250 m core; the war-arrow board; shops |
| Jorvik | (inside Ch 4) | — | `L_jorvik` + layers (world-and-hubs 5) |
| SQ1–SQ6 | – / 88 / 56 | `sidequests_act1.js` (52 scenes) | the gameplay beats of side-content 3 (Orm's shed, SQ2's three nights, the boar hunt, the cliff climb, the hoard pit) |
| Satellites | — | — | `L_hagwood`, `L_wealdham`, `L_haldwick_cliffs`; night Jorvik reuses `L_jorvik` |
| Assets | 39 named characters, 4 more enemy classes, ~250 clips, 9 area music sets, ~24,000 VO words, 22 Timelines + 6 memories, 15 scenes (asset-list 12) | | |

Not in M2: the A1–A5 activities (M6), including `L_pictish_fort` (A2). Act I memories #1–#4 that
live inside Ch 3 and SQ1, SQ5, SQ6 (side-content SC-7) **are** in M2 because their quests are.

### 6.2 Systems added

Full stealth (listen zones, tailing, escort, bluff), clue search, memory board, the Thing debate
(`ParleyDuel`, a pure C# state machine with a UI Toolkit screen, reused in M5: tech 5.22.1),
`RowingStation` on the drum beat (Ch 2), chase, Ashby's large shield-wall with the betrayal script
(the hold timer written as a declared encounter effect: tech 8.4.7), the `BattleDirector` layer and
**formation rendering** (procedural Shader Graph sway, no `MaterialPropertyBlock`s, so the GPU
Resident Drawer batches it: tech 5.5; the vertex-animation baker of asset-list OQ10 is optional
Track F polish, not M2 work),
hubs (`HubService`, `ScheduleRunner`, ambient life, shops, the war-arrow board, time slots),
full riding, `ShipDeck`, progression (skill trees, XP at 2 × side minutes: side-content SC-1),
inventory and trinkets, full Quest and Journal, Hard difficulty, the Memory and Profile Analyzer
packages (tech 2.1). macOS stays at M3 (tech 1.3).

### 6.3 Deliverables

Windows build from the start to the end of Act I with both hubs and all six side quests; telemetry
reports per chapter, per quest and for the act; a story-bot report with directed hub runs; an
Ashby performance capture; the first measured take-up of side quests.

### 6.4 Minutes added

| Part | Budget minutes | Assumptions |
|---|---|---|
| Ch 2–5 critical path | **106** (E 17, C 14, S 13, W 8, D 28, K 18, I 8) | budget 3 beat sheets; Ch 3 route-weighted |
| SQ1–SQ6 | **88 all / 56 typical** | budget 4.2 take-up: 75, 60, 28 (only if `bjarki_dead`), 85, 70, 55% |
| **Cumulative** | **critical 165 (2.75 h), typical 221 (3.7 h), completionist 253 (4.2 h)** | |

### 6.5 Acceptance tests

| # | Test | Pass |
|---|---|---|
| M2-1 | All automated suites; story bot nightly with directed hub runs for both hubs | green; every hub option and quest route taken |
| M2-2 | Route runner: every Ch 2–5 branch (Ch 2 free / burn / claim; Ch 3 free / buy / leave; Ch 4 caught or not); every SQ1–SQ6 route | completes; every quest route reaches `sq_<quest>_done` and writes only registered flags (side-content 15.4) |
| M2-3 | Bot minutes | Prologue + Act I critical 149–182; each chapter within ±15% on every branch; each quest route within ±15% of its minutes |
| M2-4 | **Measured, grey-box chapter tests** (5 per chapter) | Ch 2 25.5–34.5, Ch 3 18.7–25.3, Ch 4 23.8–32.2, Ch 5 22.1–29.9 min (median, ±15%) |
| M2-5 | **Measured, Act I test** (8 new players, Prologue to end of Act I, side content as they like) | Act I critical (Ch 1–5) median **117–143 min** (130 ± 10%); each side quest's measured median within ±15% of its minutes for the players who did it; side take-up recorded against budget 4.2 |
| M2-6 | Padding | ≤ 5% per chapter; no hub objective more than 60 s of jogging from the last (median) |
| M2-7 | Performance | Ashby at 60 fps on the reference class with the full crowd; the steading hub < 2,000 SRP batches |
| M2-8 | User play-through | the user plays Act I start to end and signs off |

### 6.6 What needs the user

| Need | Estimate |
|---|---|
| Monthly feel and content reviews; play the new chapters as they land | 8–12 h |
| Run 4 grey-box chapter tests (up to 20 tester sessions of ~30 min) and the Act I test (8 new players, ~4 h each, in sessions); collect files | 8–15 h |
| Approvals, Editor gates, decisions (XP curve: side-content OQ2; bonus skill points: OQ3; act1's open questions) | 4–8 h |
| Play Act I start to end | 4 h |
| Unity 7 gate (section 10.4) if Unity 7 has shipped and two rehearsals are green | 0.5 h |
| **Total** | **about 25–40 h** |

**Duration:** 10–14 weeks. *Assumptions:* four chapters, two hubs, six quests and three satellites;
Ashby's crowd and betrayal are the riskiest single piece.

---

## 7. M3 Act II

**Goal:** Wessex: the talk-and-intrigue act, with investigation that plays, two finales (a boss and
a burning burh) and Cyneburh's four seasons.

### 7.1 Scope

| Content | Budget (critical / side all / side typical) | Notes (act2, side-content 5) |
|---|---|---|
| Ch 6 Heathen in a Christian Hall | 20 | arrival in chains; the King's questions; Beornoth's yard test (Thegn style); baptism (accept, refuse, fake); Hereswith's infirmary teaches healing (Cracked ribs) |
| Ch 7 The Ealdorman's Welcome | 25 | Osric's arrival (~120 NPCs); the poisoned cup (`Poisoned` status); the tablet investigation; tail Bassa (`TailController`); Tette and the steward |
| Ch 8 The King's Errand | 24 | ride with Beornoth; raider pickets; the rearguard wall; Eydis at the river: capture, free or bargain (translation mini-game); every branch 24 ± 15% |
| Ch 9 Proof | 30 | evidence routes (chest theft, Horn and Hold, the Pax); the Witan (cards, rebuttals, favour); trial by combat: **Waldric the Frank** (2 phases, mid-boss checkpoint) |
| Ch 10 Twelfth Night | 26 | the feast; hold the hall door; the burning burh (carving fire); save the King, Leofrun or Wynstan (`RouteDef` first use) |
| Cyneburh hub + `_summer`, `_autumn`, `_christmas`, `_burning` | ~2 per visit | 400 × 300 m; the window card; crowds |
| Satellites | — | `L_somerset_road`, `L_brueford`, `L_selwood`, `L_thornford`, `L_ch09_lists`, `L_ch09_witan` |
| SQ7–SQ12 | – / 87 / 57 | including SQ10 Letters for Leofrun (memory questions; the memories the player lacks fall back to the "not found" answers until M6 adds B4) |
| Writing | Acts II–IV are **not** in the prototype; Act II is written straight into `.saga` from act2 (about 12,800 words across all branches: cutscene list 1.3) | |
| Assets | 13 scenes, 25 Timelines + 6 memories, the Waldric boss, crowds (asset-list 12) | |

### 7.2 Systems added

`InvestigationBoard` (cards, examine mode, Press, deductions, accusations, hints), `TailController`
with crowd blending, `MiniGameHost` games (Horn and Hold, the Pax, the bargain translation), the
`Poisoned` status, Witan favour, `BossDirector` (2 phases), the `RouteDef` director (Ch 10), fire as
carving NavMesh obstacles, crowd LODs for ~120 NPCs, the faith multipliers from baptism, the
**macOS build** (if O-6 keeps macOS), VFX Graph only if particle systems cannot do the burning burh
(tech 2.1).

### 7.3 Minutes added

| Part | Budget minutes | Assumptions |
|---|---|---|
| Ch 6–10 | **125** (E 17, C 28, S 7, W 6, D 30, K 22, I 15) | budget 3; Ch 8 and Ch 10 branch-weighted, each branch within ±15% |
| SQ7–SQ12 | **87 all / 57 typical** | budget 4.2 take-up: 55, 70, 50, 85, 65, 50% |
| **Cumulative** | **critical 291 (4.85 h), typical 404 (6.7 h), completionist 466 (7.8 h)** | |

### 7.4 Acceptance tests

| # | Test | Pass |
|---|---|---|
| M3-1 | Automated suites; story bot with Act I → Act II carry-over (every Act I ending state of Act I enters Act II correctly) | green |
| M3-2 | Route runner: every Ch 8 (capture / free / bargain) and Ch 10 (King / Leofrun / Wynstan) branch; every Ch 9 evidence route; every SQ7–SQ12 route | completes; no soft-lock in the tablet (an accusation can be wrong and the story moves on) |
| M3-3 | Bot minutes | cumulative critical 291 ± 10% (262–320); each Act II chapter within ±15% on every branch |
| M3-4 | **Measured, grey-box chapter tests** | Ch 6 17.9–24.2, Ch 7 21.3–28.8, Ch 8 20.4–27.6, Ch 9 25.5–34.5, Ch 10 22.1–29.9 min |
| M3-5 | **Measured, Act II test** (8 new players, from a fixture save at the start of Ch 6) | Act II critical median **113.4–138.6 min**; investigation (I) time recorded per beat; side quests within ±15% |
| M3-6 | Dialogue share | Act II is the talk act (D + K 40.5% by budget); Act II measured ≤ 45%; no chapter over 65% measured (Ch 6 is 57% by design) |
| M3-7 | Performance | Ch 7 arrival and Ch 10 burning at 60 fps on the reference class; fire particle cap holds |
| M3-8 | macOS | a `macOS Release` build boots and plays Ch 6 (if macOS is kept) |

### 7.5 What needs the user

| Need | Estimate |
|---|---|
| Reviews and play-throughs of each chapter | 8–12 h |
| Grey-box tests (5 chapters) and the Act II test | 8–15 h |
| Decisions: Osric's household colour (tech Q3, asset-list P4), act2's open questions | 1–2 h |
| A Mac for the macOS check, or drop macOS for now (O-6) | 1–2 h if a Mac is available |
| Approvals and gates | 3–4 h |
| **Total** | **about 20–35 h** |

**Duration:** 8–12 weeks. *Assumptions:* systems from M1–M2 carry most of the act; the tablet and
the Witan are the new risks; all text is new writing.

---

## 8. M4 Act III

**Goal:** the frozen Fens and the great battle: new traversal, guerrilla play and the biggest
shield-wall.

### 8.1 Scope

| Content | Budget (critical / side all / side typical) | Notes (act3, side-content 7) |
|---|---|---|
| Ch 11 The Fen Kingdom | 30 | punt flight; Hartsey council; learn the fen; the foraging party; three supply tasks; scouts or ambush |
| Ch 12 Sigtrygg's Truth | 20 | across the ice to Swanholm; the fire on the island (Scene 9); forgive, reject, kill or bind; Hrolf's ambush on the truce |
| Ch 13 The Whitestone Hill | 36 | deploy; three 4.2-min wall segments with checkpoints; four ally-event slots (Timeline inserts between segments); the parley; the champion duel (as Ulfr or as Eydis); rout or rally |
| The Fens hub, `L_fens_frozen` / `L_fens_thaw` | (Ch 11 is the hub chapter) | 1.5 × 1.2 km; 4 landing stages; streamed island cells |
| Mission scenes | — | `L_swanholm`, `L_holm_island`, `L_danish_winter_camp`, `L_deep_fens`, `L_whitestone_hill` |
| SQ13–SQ18 | – / 80 / 48 | SQ18 only if `monastery_burned` |
| Writing | about 8,000 words across all branches (cutscene list 1.3) | |
| Assets | 8 scenes, 17 Timelines, ice and punts, Whitestone crowds, Eydis as a playable fighter (20 clips; act3 fallback if too costly) | |

### 8.2 Systems added

`PuntController`, `SkateController`, `IceSurfaceSystem` (tile grid, thin ice, carving holes,
Decal cracks), `WarmthSystem` and the cold Volume, fog zones, snow tracks and reed beds, Chilled and
Frostbitten, the ice-kick, `CampService`, `AmbushPlanner`, `CellStreamer` (Fens islands), the huge
`BattleDirector` (segments, ally events, the godi, berserker charges), the `ParleyDuel` first use,
the champion duel on holmgang rules, **GPU-instanced formation blocks for ~400 soldiers** with a
crowd density setting (100 / 60 / 30%).

### 8.3 Minutes added

| Part | Budget minutes | Assumptions |
|---|---|---|
| Ch 11–13 | **85** (E 13, C 17, W 15, D 18, K 15, I 7) | budget 3; Ch 11 ambush weighted at ~40% of players |
| SQ13–SQ18 | **80 all / 48 typical** | budget 4.2 take-up: 70, 80, 54 (needs Kin Trusted), 55, 50, 32% (needs `monastery_burned`) |
| **Cumulative** | **critical 377 (6.3 h), typical 538 (9.0 h), completionist 632 (10.5 h)** | the completionist path passes 10 hours here |

### 8.4 Acceptance tests

| # | Test | Pass |
|---|---|---|
| M4-1 | Automated suites; story bot: each Ch 12 choice (forgive, reject, kill, captive) carries into Ch 13's ally events | green |
| M4-2 | Route runner: Ch 11 scouts and ambush branches; Ch 12 all four choices; Ch 13 rout and rally, parley success and failure, champion as Ulfr and as Eydis; every SQ13–SQ18 route; the frozen → thaw swap (NavMesh surfaces switch) | completes; punt and skates never strand the player; thin-ice holes re-carve the NavMesh |
| M4-3 | Bot minutes | cumulative critical 377 ± 10% (339–415) |
| M4-4 | **Measured, grey-box tests** | Ch 11 25.5–34.5, Ch 12 17–23, Ch 13 30.6–41.4 min |
| M4-5 | **Measured, Act III test** (8 new players, from a fixture save at Ch 11) | Act III critical median **77.4–94.6 min**; Fens travel: no stretch over 90 s without content (punt rides have talk) |
| M4-6 | Performance | Whitestone at 60 fps on the reference class at 100% crowd; Fens < 1,500 draw calls; cell load ≤ 4 s |
| M4-7 | User play-through of Act III | signed off |

### 8.5 What needs the user

| Need | Estimate |
|---|---|
| Reviews, play-throughs, feel of punt, skates and the huge battle | 8–12 h |
| Grey-box tests and the Act III test | 8–15 h |
| Decision: build Eydis's playable champion moveset or use act3's fallback (asset-list OQ5) | 0.5 h |
| Approvals and gates | 3–5 h |
| **Total** | **about 20–35 h** |

**Duration:** 8–12 weeks. *Assumptions:* the ice and the 400-soldier battle are the two hard
pieces; Whitestone performance work is scheduled early in the milestone (tech R5).

---

## 9. M5 Act IV and the endings

**Goal:** the road north, the six ways into Haldwick, Hrolf, Osric, "Who are you now?" and all six
endings with their eight results. The game can be finished; the first full-game read happens.

### 9.1 Scope

| Content | Budget (critical / side all / side typical) | Notes (act4, side-content 9) |
|---|---|---|
| Ch 14 The Road North | 22 | the muster at the Jorvik Thing-field; ride through Northumbria; the Tees outpost; the map-table council (`MusterService` snapshot, route choice); the night before |
| Ch 15 The Siege of Haldwick | 35 on **each** of six routes | Postern, Sea-cave, Sea assault, Full siege, Parley, Frontal; every route 35 ± 2 min (budget 3) |
| Ch 16 Blood Price | 28 | the burning hall (memory echo); **Hrolf**, 3 phases; the solar standoff with Osric; Osric's fate; dawn: "Who are you now?" |
| Epilogue | 20 | ending cinematic; a playable vignette (~6 talks); the saga montage of fate cards; the final image |
| The Northumbria road hub | (Ch 14 is the hub chapter) | `L_northumbria_road`, 12 streamed cells of 250 × 333 m; muster points |
| Haldwick 884 | — | `L_haldwick_884` (the 867 hall re-dressed: world-and-hubs 9), `_night`, `_burning`, `_dawn`; six route layers; `L_h884_finale`; `L_haldwick_ravine`, `_sea_cave`, `_harbour` |
| Endings | — | six `L_epi_<ending>` scenes; uneasy variants reuse their parent; `L_cs_hall_coda_900` |
| SQ19–SQ21 | – / 51 / 36 | SQ19 The Old Oaths (three retainers and the reunion) is the longest side quest (28 min) |
| Writing | about 10,800 words (Ch 14–16) + 12,300 (Epilogue, all endings) across all branches (cutscene list 1.3) | |
| Assets | 38 scenes, 56 Timelines, the Hrolf boss, six epilogues (asset-list 12) | |

### 9.2 Systems added

`MusterService` and the order of battle, the Ch 15 route director with support events, `SiegeKit`
(ram, ladders as pushable `NavMeshLink`s), `ShipDeck` Shield-Roof, `TideClock`, hound scent cones,
`ParleyDuel` with sway meters, `StandoffController`, `HallFireController` stages, the 3-phase
`BossDirector` for Hrolf with "Retry from checkpoint" or "Let the saga end here", the runtime
`EndingResolver` hook, epilogue vignettes and fate cards, the named "Eve of Midsummer" save,
credits, road streaming.

### 9.3 Minutes added

| Part | Budget minutes | Assumptions |
|---|---|---|
| Ch 14–16 | **85** (E 13, C 24, S 6, W 6, D 17, K 15, I 4) | budget 3; Ch 15 is the share-weighted average of six routes, each 35 |
| Epilogue | **20** (E 4, D 5, K 11) | any ending |
| SQ19–SQ21 | **51 all / 36 typical** | take-up 80, 60, 60% |
| **Cumulative** | **critical 482 (8.0 h), typical 679 (11.3 h), completionist 788 (13.1 h)** | typical passes 10 hours **before** any activity is built |
| Replay content (not counted) | 5 more Ch 15 routes × 35 = 175 min; 5 more endings × 20 = 100 min (act4 11.3) | from the "Eve of Midsummer" save |

### 9.4 Acceptance tests

| # | Test | Pass |
|---|---|---|
| M5-1 | Story bot, goal-seeking: one policy per ending value (8) and per Ch 15 route (6); faction extremes nightly | **all 8 `a4_ending` values and all 6 `a4_route` values reached**; the overlap cases of bible 7.2 (Kinslayer + Wolf Alone; Hall blocked by Folk 39) resolve as written; fixture saves written per route and per ending |
| M5-2 | Story bot, whole game: critical-only, typical, completionist policies | bot minutes: critical 434–530 on every path and **no path under 434**; typical median ≥ 600 and within 679 ± 10% (activities not built yet); completionist within 788 ± 10% (tech 8.4.6, adjusted for M6) |
| M5-3 | Route runner: all six Ch 15 routes; Ch 16 with and without Eydis; every Osric fate; every epilogue vignette | completes; Ch 15 → Ch 16 has no load (the route layer unloads behind the hall door) |
| M5-4 | **Measured, grey-box tests** | Ch 14 18.7–25.3; **each Ch 15 route 33–37** (budget's ±2 rule); Ch 16 23.8–32.2; Epilogue 17–23 min |
| M5-5 | **Measured, Act IV test** (8 new players from the Ch 14 fixture save) | Act IV (Ch 14–16) median **76.5–93.5 min** |
| M5-6 | Endings in-engine and by humans | the **nightly ending job** (2.2.1) green for all 8 ending fixtures (each plays Ch 15, Ch 16 and the Epilogue in a development Player build and asserts `a4_ending`); and every ending reached at least once by a human tester or the user, using the fixture saves where needed (tech 10) |
| M5-7 | **Early full-game read** (3 players, ~3 sessions each, whole game, side content as they like) | critical path median **465–540 min**; typical median **≥ 600 min** and a **25th-percentile estimate** reported beside it (from the 3 players and the bot's low-take-up policy); the formal 25th-percentile test is at M8 (audit pass 2, F4) |
| M5-8 | Performance on a **real reference-class PC** (a tester's or a borrowed machine) | Haldwick finale, the moor army and the road at 60 fps; road cells ≤ 4 s |

### 9.5 What needs the user

| Need | Estimate |
|---|---|
| Reviews and play-throughs; at least two endings played personally | 10–14 h |
| Grey-box tests, the Act IV test, the early full-game read (3 players × ~12 h, in sessions) | 10–18 h |
| Find one reference-class PC for a performance pass | 1–2 h |
| Approvals, gates, act4's open questions | 4–6 h |
| **Total** | **about 25–40 h** |

**Duration:** 10–14 weeks. *Assumptions:* six route layers on one scene; most systems re-used; the
endings are mainly Timeline and dialogue work.

---

## 10. M6 Side content, M7 Polish, M8 Playtime verification

### 10.1 M6 Side content

**Goal:** the 16 authored activities, the companions' conversation sets and the three scheduled
companion pieces, which add 78 typical and 153 completionist minutes (activities 65 / 129,
scheduled 13 / 24), and a full check that side content pays off later.

| Content | Minutes (all / typical) | Systems and scenes |
|---|---|---|
| A1 hearth talks (ported from `hub_w_*`, `hub_s_*`), A2 Pictish fort flashback, A3 hnefatafl ×3, A4 Hagwood hunts ×3, A5 Yule games | 40 / 21 | `L_pictish_fort`; tafl board (`MiniGameHost`); hunting (spoor, wind, bait); stone-skimming, knife-throwing (built in M1), practice bouts |
| B1 court conversations, B2 tafl at the King's table ×2, B3 Somerset farm raids ×2, B4 reading lessons and Haldwick memories #7–#12 | 32 / 15 | B4's memory objects feed SQ10's answers (built in M3 with "not found" fallbacks) |
| C1 build the Fen Kingdom (5 tasks), C2 supply-boat raids ×3, C3 fowling and eel-traps, C4 fen campfire talks | 34 / 17 | C1 raises Whitestone troops; C2 weakens the Danish reserve (read in M4 content) |
| D1 road campfire talks + the night song, D2 two more Hrolf outposts, D3 Eadwulf's rune-stone | 23 / 12 | D2 thins Ch 15's wall archers; D3 writes the stone in the Lord and Hall endings |
| Companion conversation sets | inside A1, B1, C4, D1 | side-content 12 |
| Cross-act payoff audit | — | every row of side-content 13 checked in play: set in one milestone, read in a later one |
| **Scheduled companion content** (planned, not contingency; audit pass 2, F4): SQ-R1 The Changed Watch, Leofrun's memory, Sigtrygg's flashback | 24 / 13 | side-content 11; the two memories reuse `L_haldwick_867`; SQ-R1 uses the Cyneburh west meadow |
| Reserve content, **only if** M5's read is short | up to 23 min (budget 8.3: holmgang circuit, Eydis's raid, second fen wave) | built in order of the budget's preference list |

*Why activities wait until M6:* every activity is optional, so every later scene that reads an
activity flag already has a "not done" branch that is built and tested with its act. M6 adds the
"done" side and re-tests those reads. This keeps the acts focused on the critical path and the 21
side quests, which carry 197 of the 275 typical side minutes.

**Minutes added:** 78 typical / 153 all (budget 4.3 and 4.4, take-up 35–64% per item). Cumulative:
**typical 757 (12.6 h), completionist 941 (15.7 h)**; a merciful completionist who cannot open SQ3,
SQ15, SQ18 or the flashback plays 900 (15.0 h).

| # | Acceptance test | Pass |
|---|---|---|
| M6-1 | Story bot directed runs over every activity instance; every activity flag read where side-content 18 says | green; no flag set but never read outside Act I |
| M6-2 | Route runner on every activity instance | completes; no instance repeats; nothing after the last instance is counted (budget 4.3) |
| M6-3 | **Measured**: each activity instance's median within ±15% of its minutes; take-up per activity recorded | pass, or signposting fixed (budget 7.4) |
| M6-4 | Bot minutes, whole game | typical within 757 ± 10% and median ≥ 660; completionist within 941 ± 10% on the all-content policy |
| M6-5 | No grind | no collect-N task; the 12 memories each have a scene and a payoff (budget 4.3) |

**What needs the user:** reviews of the mini-games (tafl, hunts) and a play of each hub's
activities (6–8 h); a small activity playtest (3–5 players dropped into hubs from fixture saves,
3–5 h); approvals (1–2 h). **About 10–15 h. Duration:** 4–6 weeks.

### 10.2 M7 Polish

**Goal:** a release-quality placeholder game: stable, fair, accessible, fast, and clear about where
to go.

| Area | Work |
|---|---|
| Balance | all three difficulties plus Valhalla (its own slot, kept as a record on death: tech T-1); retry factors measured against budget 1.5 (×1.25 / ×1.4 / ×1.2); any checkpoint with more than three retries by a median tester is rebalanced |
| Signposting and take-up | the four hub boards (war-arrow board, window card, war-board, map table); quest barks; if any act's measured take-up is under its budget, fix signposting first (budget 7.4) |
| Accessibility | the full tech 5.17 list; photosensitivity pass on every fire scene (flicker cap); subtitles and speaker names; one-handed and assisted options |
| Performance | tech 8.7 on the reference and **minimum** PCs (30 fps Low); memory ≤ 4 GB with placeholders; ≤ 1 KB managed allocation per frame in gameplay and no GC spike over 1 ms in a 10-minute soak; release IL2CPP builds |
| Robustness | save migrations, `.bak` fallback, a 12-hour soak (the route runner chaining every chapter) with no leak or crash |
| Localization readiness | pseudo-locale in CI; completeness gate (English only unless O-8 says otherwise) |
| Look and sound ("primitive but proud") | real-time sun and moon per time slot (no lightmaps in greybox; APV Day/Night scenarios only with final art: tech 9.6), post-processing per hub state, VFX and decals, the music stem mix, ambience; no `Default-Material`, no default font anywhere |
| Art-swap proof | swap **one** family end to end to final-tier assets (for example the hero's adult visual from a purchased or donated model) to prove tech 9.9 works with no code or scene change; remove it again if it does not fit the placeholder look |
| Release checks | no `VisualDef` without a `final` in a build set to `VisualTier = Final` where finals exist (tech R13); `com.unity.pipeline` stripped (tech Q7); licence sheet complete for every free import; no Mixamo-derived files in any public repository |
| Unity version | if not done at M2–M4: the Unity 7 move decision (10.4) |

| # | Acceptance test | Pass |
|---|---|---|
| M7-1 | Bug count | 0 crash or progress-blocking bugs; 0 known soft-locks; all bots green for two weeks |
| M7-2 | Performance | budgets of tech 8.7 met on a reference-class PC (60 fps High) and a minimum-class PC (30 fps Low) |
| M7-3 | Accessibility checklist | every tech 5.17 item works; a photosensitivity scan of the fire scenes passes |
| M7-4 | Soak | 12 hours of chained route-runner play: no crash, memory flat |
| M7-5 | Release build | `Windows Release` (IL2CPP) builds and plays the whole game; macOS if kept |

**What needs the user:** play the polished build (8–12 h, partly overlapping M8), decisions on
difficulty feel and accessibility defaults (2–3 h), a minimum-class PC for one test (1–2 h),
approvals (3–5 h). **About 15–25 h. Duration:** 6–10 weeks.

### 10.3 M8 Playtime verification

**Goal:** prove with measured human playtime that the game holds at least 10 hours of real
content, and sign it off.

| Step | Detail |
|---|---|
| Testers | **6 full-game players**, about 3 sessions each (budget 7.2): a third action-RPG veterans, a third story-first players, a third casual players; all on Normal; plus 2 testers on Story difficulty for the low end |
| Instructions | "Play as you would at home." Testers are not told the targets |
| Data | each tester's telemetry files merged by `Tools/telemetry-merge` into the budget's tables with measured next to budget |
| Padding audit | the 7 padding rules of budget 7.3 subtracted before any total is checked |
| Branch audit | per-branch medians for Ch 3, Ch 8, Ch 10 and the six Ch 15 routes against the ±15% (and ±2 for Ch 15) rules, using bot fixtures to fill branches nobody chose |
| If short | budget 7.4: signposting first, then the reserve list (budget 8.3, side-content 11), re-test the affected act |
| Sign-off | a short "playtime certificate" in `MILESTONES.md`: measured critical, typical, completionist medians and percentiles, padding share, and the list of changes made |

| # | Acceptance test (budget 7.2, unchanged) | Pass |
|---|---|---|
| M8-1 | Each chapter, critical path | median within ±15% of budget 2 |
| M8-2 | Each act, critical path | median within ±10% of budget 5.1 |
| M8-3 | Critical path, whole game | median **465–540 min** (raised from 450 in audit pass 2) |
| M8-4 | **Typical playthrough** | median **≥ 660 min** and **25th percentile ≥ 600 min (10 h)** |
| M8-5 | Completionist | median **840–990 min** (the target is the 900–941 range) (one tester asked to do everything is enough to read this; the bot covers the rest) |
| M8-6 | Padding | ≤ 5% of measured minutes in any chapter |
| M8-7 | **Hard requirement** | three quarters of the full-game testers reach **600 content minutes** after padding is removed |

**What needs the user:** recruit and support 6–8 testers through about 36–50 hours of total
tester play (the testers' time, not the user's); the user's own time is about **15–25 h** (setting
up sessions, collecting files, reading the report, deciding on any reserve content).
**Duration:** 3–5 weeks, partly overlapping M7.

### 10.4 The Unity version gates

| Gate | When | Rule |
|---|---|---|
| Start version | M0 | the newest Unity 6 installed (6.7.1f1) or a newer 6.x patch if one exists on the day; URP; never Built-in |
| Monthly rehearsal | from M0 | the user accepts the new Editor's terms once (`unity terms accept <version>`); upgrade the throw-away worktree `../wolf-u7` with no Editor open on it (`unity projects upgrade … --to <7.x> --no-cloud --yes`); run EditMode, PlayMode smoke, a short bot run and a Windows build; run Project Auditor (a user click, or the `Wolf.Editor.UpgradeAudit.Run` command once it exists: tech Q14); write `UPGRADE_LOG.md` (API Updater changes, CoreCLR blockers); log failures as `unity7` issues (tech 1.5) |
| Unity 7 move | at the **first milestone boundary after Unity 7's full release (planned Q1 2027) with two green monthly rehearsals in a row**: most likely the end of M2 or M3 | on a branch, then a full playtest of one act; never inside a milestone |
| 6.x LTS lock | re-check at M2 (tech Q1) | stay on 6.7 patches unless an LTS release is clearly better |

### 10.5 Calendar sketch

Assuming a start in the first week of January 2027 and the ranges above (every date is a range,
not a promise):

| Milestone | Earliest end | Later end |
|---|---|---|
| M0 | mid-January 2027 | late January 2027 |
| M1 | mid-March 2027 | late April 2027 |
| M2 | late May 2027 | late July 2027 |
| M3 | late July 2027 | mid-October 2027 |
| M4 | mid-September 2027 | early January 2028 |
| M5 | late November 2027 | mid-April 2028 |
| M6 | late December 2027 | late May 2028 |
| M7 + M8 | early February 2028 | late August 2028 |

*How to go faster:* more user hours a week (reviews and playtests are the main wait), more
playtesters in parallel, two Claude sessions on two worktrees (systems and content) for the whole
project, and accepting a little less polish in M7. *What does not make it faster:* skipping the
M1 feel gate, which only moves the cost to every later act.

---

## 11. Track F: upgrading to real art and voice

The game is built so that final art and voice replace placeholders **by key**, with no code or scene
change (tech 9): gameplay prefabs hold no meshes, every visual has a `VisualDef` with a placeholder
and a final `AssetReference` and one global `VisualTier` switch picks which loads, every voice file
is named by its Saga line id. So Track F
can start any time after M2 and run in parallel, act by act, in asset-list 13.2's order (the hero
and main cast first, then the character kit, core motion, Haldwick and the steading, UI, music,
then by act; cutscene performances only after a chapter's dialogue is locked).

### 11.1 What would have to be made (from asset-list 14)

| Area | Quantity (rough, ±25%) | Who makes it in a real production |
|---|---|---|
| Characters | 130 named characters (hero 3 ages, main cast 13, secondary 27, minor 87), 108 modular kit parts, 66 generic recipes, ~40 face rigs | character artists, a rigger, a technical artist |
| Enemies and bosses | 18 classes (41 skins), 22 named fighters and bosses | the same team |
| Environments | 89 scenes; 12 building and nature kits (~630 pieces); ~136 unique set pieces; skies, ~50 lighting scenarios | environment artists, a lighting artist |
| Props, weapons, armour | ~420 props, ~45 story items, ships and siege kit, ~70 weapon and armour items | prop artists |
| Animation | 828 gameplay clips; ~165 minutes of cutscene animation in 146 Timelines | motion capture (performers, a studio day rate, clean-up animators) or keyframe animators |
| VFX and UI | 96 effects, 56 Volume profiles; ~330 icons, 60 clue illustrations, 22 cards, maps, 130 portraits | VFX artist, UI artist, illustrator |
| Voice | ~8,000 lines, ~104,000 words authored (~690–770 VO minutes, all branches), about 60 actors, ~146 voice presets today | a casting director, actors, a voice director, a studio, an editor |
| Music and sound | ~278 composed minutes (or a lean 180), ~588 SFX events (~3,000 files), 62 ambience beds | a composer, a sound designer |

### 11.2 Three ways to upgrade, with rough costs

These are **order-of-magnitude** planning numbers, not quotes. *Assumptions:* 2026 freelance and
outsourcing rates for indie and mid-size projects, English only, one platform; get three quotes
before committing to any of them.

| Tier | What it means | What it would need from the user | Rough cost | Result |
|---|---|---|---|---|
| **F1 Marketplace upgrade** | buy coherent asset packs (a Viking-era or early-medieval environment kit, a modular character pack, an animation pack) and adapt them; better neural TTS for all voices (a commercial service; the user has an ElevenLabs connection available, which spends its credits); library music | choose the style (asset-list OQ1), approve purchases, check every licence, accept that some characters look generic | roughly **$1,000–$10,000** in licences and subscriptions, plus Claude's integration time (2–4 months) | a coherent indie look; no facial animation beyond lip-flap; voices clearer but still synthetic |
| **F2 Outsourced custom (small studio scale)** | custom main and secondary cast, a custom modular kit, mocap for combat and cutscenes, a professional voice cast for main and secondary characters (TTS for minor and barks), a composer for themes and area sets | a producer's role: briefs, reviews, contracts, payments | roughly **$300,000–$1.5 million** | a good-looking AA-style indie release; still far below triple-A density and polish |
| **F3 Triple-A** | everything bespoke at triple-A density: photoreal or stylised hero assets, full facial performance capture, a large voice cast with directors, an orchestral score, hundreds of people | a studio | typically **tens to hundreds of millions of dollars and 3–5 years with 100+ people** | not reachable by this project; listed only for comparison |

### 11.3 How a final asset goes in (tech 9.9)

1. The asset is made to the `CharacterDef` or module size and the socket names (`hand_r`,
   `shield`, `belt_seax`, …; asset-list P3 adds `neck` and `back_weapon`).
2. Imported under `Art/Final/…`, made Addressable, and set as the `final` reference of the **same
   `VisualDef`** that holds the placeholder.
3. The visual validator checks sockets, scale, material count, triangle and texture budgets
   (asset-list 0.3).
4. A sandbox shows placeholder and final side by side.
5. PlayMode smoke and navigation tests run; nothing else changes. Real voice files replace TTS by
   line id; subtitles and timing follow the file length.

**Optional Track F polish (review change T10):** a small vertex-animation-texture (VAT) baker for
crowds and formations, only if final crowd art needs motion the procedural Shader Graph sway cannot
give. It is not in M2 or any milestone's exit criteria (tech 5.5, T-19; asset-list OQ10).

Track F does **not** change the playtime: the minutes are in the content, not in the art. It can
change the **measured** minutes slightly (players skip fewer real voices than robotic ones), which
the M8 test would catch.

---

## 12. What an AI-built placeholder game can and cannot reach

The user first asked for "triple-A in Unity 7" (`HANDOFF.md`). This is the honest picture.

### 12.1 What it can reach

| Area | What the finished placeholder game (after M8) will have |
|---|---|
| Story and choice | the whole story: Prologue, 16 chapters, 21 side quests, 16 activities, 6 endings with 8 results, five factions, Oath-Tokens, the Name meter, bonds; every choice tracked and paid off; proven reachable by the story bot |
| Length | **10+ hours of measured, padding-free play for a typical player** (budget: 12.6 h typical, 8.0 h critical path, 15.0–15.7 h completionist), plus replay routes and endings |
| Gameplay | real-time third-person melee with blocks, parries, ripostes, stamina and readable telegraphs; holmgang duels; three sizes of shield-wall battle and a siege; stealth with vision, sound, tailing, bluffing and hounds; investigation with clue cards and accusations; riding, punting, skating on ice; mini-games |
| Presentation | greybox levels with real lighting, post-processing, weather and fire; capsule-and-primitive characters in faction colours with free humanoid animation, look-at and IK; Timeline cutscenes with Cinemachine cameras; dynamic music from stems; **every line voiced by TTS** with subtitles |
| Quality of the build | stable saves, accessibility options, 60 fps on a mid-range PC, Windows (and possibly macOS) builds, telemetry |
| Upgradability | final art and voice can replace placeholders by key (Track F), and the project stays on supported Unity 6 APIs so it can move to Unity 7 |

### 12.2 What it cannot reach

| Area | Triple-A studio | This project | Why the gap exists |
|---|---|---|---|
| Visual fidelity | bespoke characters, faces, materials, dense hand-dressed worlds | primitives and greybox in a "primitive but proud" style | needs artists and years of art time (Track F) |
| Animation | motion capture, facial performance, bespoke combat sets, hand-polished transitions | free humanoid clips, lip-flap from audio volume, posed capsules in cutscenes | mocap and facial capture need performers, studios and animators |
| Voice | a large cast of actors and directors | TTS (clearer with a paid neural service, still not acted) | acting is a human craft; licensing and union terms apply |
| Music | an original score, often orchestral | temporary stems and library or generated pieces | needs a composer |
| Feel | months of tuning by dedicated combat designers with daily play | tuning driven by the user's feel reviews every two weeks and by testers | Claude cannot feel the controller; feel improves only as fast as humans play |
| Scale | thousands of soldiers, physics-rich destruction, crowds with individual behaviour | ~16 full combatants plus instanced formation blocks (~400 at Whitestone) | budget and performance |
| QA and platforms | large QA teams, many hardware set-ups, consoles, certification | the user, a handful of testers, one or two PCs; no consoles | people and devkits |
| Team and money | 100–500+ people, 3–5 years, tens to hundreds of millions | one user and Claude, about 13–20 months, near-zero required spend | — |

### 12.3 What that means

The placeholder game can be a **complete, long, choice-driven game that is fun to play** if the
combat feel and the writing land, which the M1 gate tests early. It will look like a polished
prototype, not like a commercial release. If the user later wants it to look and sound like a
commercial game, Track F is the route, and its cost depends on the tier chosen. Calling the
placeholder build "triple-A" would set the wrong expectation; "a complete triple-A-scale story
and system design, built with placeholder presentation" is accurate.

---

## 13. Changes to the source documents

None of these changes a story beat, a flag, an ending condition or a minute target.

| # | Change | Source it differs from | Why |
|---|---|---|---|
| PR-1 | **Milestones M6–M8 renamed and final art split off.** M6 = side content (activities), M7 = polish, M8 = playtime verification; final art and voice become **Track F**. M0–M5 unchanged | tech 10 ("M6 Final art and polish, ongoing from M2") | the brief asks for separate side-content, polish and verification milestones; final art is optional and has its own budget |
| PR-2 | **The 16 activities are built in M6**, not with their act. Their minutes count at M6. Exceptions: the knife post (Ch 1) and the Act I memories inside quests are built with their content | asset-list 0.1 and 12 (activities in each act's code); budget 4.4 (per-act side tables) | every activity is optional, so later reads already need a "not done" branch; acts focus on the critical path and the 21 quests; the typical player still passes 10 h at M5 (677 min) |
| PR-3 | **Basic riding, the listen zone and the knife-post mini-game move into M1** | tech 10 (riding and listen zones in M2) | Ch 1 beat 1 rides Kolfaxi (act1 5.4), Prologue beat 4 is a listen zone (act1 4.4), Ch 1 beat 2 uses the knife post |
| PR-4 | **The vertical slice is 59 budget minutes**, with an acceptance band of 50–68 | the brief for this document ("about 50 minutes") | the binding budget gives Prologue 35 + Ch 1 24; 50 is the bottom of its ±15% band |
| PR-5 | **Milestone lengths re-estimated** for an AI-built, one-user production (13–20 months in all) | tech 10 (small human team; lengths "not commitments") | the real constraints are the user's hours, playtesters and Editor-bound iteration on one PC |
| PR-6 | **NEW: the route runner**, an in-engine auto-play bot (2.2), in four parts: generated `Traversal` links, spline adapters for ride / punt / skate, simulated input into the `CharacterController` motor, and a "play combat" mode; plus a **nightly ending job** that plays each of the 8 ending fixtures through Ch 15, Ch 16 and the Epilogue and asserts `a4_ending` (2.2.1; rewritten in review change T03) | tech 8 (story bot headless only; PlayMode tests per scene); act4 12 and side-content 15.4 mention automated route runs without a design | proves every level branch completes with real traversal and real encounter logic, that every ending plays through in the engine (not only in the headless bot), and measures content-free stretches, checkpoint spacing and load times in the real scenes |
| PR-7 | **Minimum playtest sample sizes** if testers are short: 3 per chapter, 5 per act; the M8 gate keeps 6 full-game players | budget 7.2 (5 per chapter, 8 per act) | a single user may not find 85 chapter sessions and 32 new act players; the formal 10-hour gate is unchanged. Needs sign-off |
| PR-8 | **Performance proxy on the user's PC** until a reference-class PC is available: captures at **1.5× render scale** (or 4K), GPU budget = 14 ms ÷ a **measured ratio** to a reference-class GPU (≈ 9.3 ms at the assumed ratio 1.5), main thread ≤ 8 ms; a **minimum-class check monthly from M3** on a borrowed or rented machine; real reference-class captures at M5 and M7 (5.5; rewritten in review change T20) | tech 8.7 (measured on a reference PC) | the development PC (24 cores, an NVIDIA GPU) at native 1080p would pass scenes that fail on the reference and minimum PCs |
| PR-9 | **Project folder name `Assets/_Wolf/`** everywhere | world-and-hubs 13.1 (`Assets/_Game/Scenes/…`), asset-list P5 (`Assets/_Game/Art/Licences.csv`) | tech 3.1 owns technical details and uses `_Wolf`; one folder name for one project |
| PR-10 | **The early full-game read moves to M5** (3 players), the formal full-game test to M8 (6 players) | tech 10 (M5 exit: full-game typical playtest ≥ 600 min) | the formal test needs the activities (M6) and polish (M7) to be meaningful; M5 still gets a first measured read |
| PR-11 | **NEW (review change T12): the user downloads the Mixamo gap animations** in M1 (5–8 h; about 80 clips at 4–6 minutes each), because Mixamo needs the user's own sign-in; CC0 packs come first and need no user time | tech 9.7 | the plan assumed Claude could fetch every placeholder animation |
| PR-12 | **NEW (review change T14): nightly automation on Windows Task Scheduler only**, in the `../wolf-ci` worktree with its own `Library/`; no self-hosted runner | tech 8.6, Q12 | removes open question O-4 |

---

## 14. Risk register

Likelihood and impact: **H** high, **M** medium, **L** low. Tech section 11 risks R1–R16 still
apply; the ones that drive the schedule are repeated here with their production side.

| # | Risk | L | I | Early warning | Mitigation | Owner |
|---|---|---|---|---|---|---|
| P1 | **Measured playtime falls short of 10 hours** (tech R1) | M | H | M1–M5 chapter medians in the bottom half of their bands; M5 early read typical median under 640 | per-chapter tests from M1; activities and the reserve list (budget 8.3, side-content 11) are ready to build in M6; signposting before content (budget 7.4) | Claude, user |
| P2 | **Players skip TTS dialogue and cutscenes**, shrinking D and K minutes (43% of the critical path) | H | H | telemetry skip counts above ~20% of lines in a chapter | a clearer neural TTS for main characters (an F1-tier option, needs the user's approval and credits); tighter lines (act1 2.3 trim rule); subtitles with good timing; report minutes with and without skips | Claude, user |
| P3 | **Padding creeps in** to hit the minutes (tech R2) | M | H | route runner flags stretches over 90 s / 60 s; padding share over 5% | the padding rules are acceptance tests at every milestone; cut, never pad (budget 7.3) | Claude |
| P4 | **Combat feels poor with placeholders** (tech R4) | M | H | feel reviews stall; testers mention "floaty", "unfair" | telegraphs readable without art, hit-stop and impulse from day one, `S_combat_arena`, four or more feel reviews before M1 exit; no act work starts until the M1 feel gate passes | user, Claude |
| P5 | **The user's time is the bottleneck** (reviews, playtests, approvals) | H | M | gates waiting more than a week | batch approvals; fixture saves so reviews take 30 min, not hours; asynchronous playtests with telemetry files; the calendar ranges assume 6–10 h a week | user |
| P6 | **Not enough playtesters** | H | M | fewer than 3 testers per chapter test | PR-7 minimums; recruit early (from M1); short, focused builds from fixture saves; a thank-you budget (optional) | user |
| P7 | **The PC is offline or Remote Control drops** during long jobs | M | M | sessions blocked on "computer not connected" | cloud-side pure C# work continues (story core, bot, Saga text, the bounded ending search: `Wolf.Rules` compiles there as netstandard2.1); long jobs split into steps; nightly jobs on Task Scheduler in the CI worktree | user, Claude |
| P8 | **Unity sign-in, licence or terms block the Editor** (the sign-in is "stale") | M | M | `unity auth status` shows signed out | handled at M0 with the user present; re-check before each milestone build; Unity Personal's eligibility checked against Unity's current terms (O-7) | user |
| P9 | **Claude's blind spots**: things only visible in motion (clipping, camera snags, odd animation blends) | M | M | testers report issues the screenshots did not show | short screen recordings from the user (Recorder package, M3); the route runner's frame traces; the user's play-throughs every two weeks | user, Claude |
| P10 | **Saga Script takes longer than planned** (tech R3) | M | M | parser or importer not green by M1 month 2 | the go / no-go and Yarn Spinner fallback of tech 2.4 | Claude |
| P11 | **Story combinations break** (tech R8) | M | H | bot failures, unreachable ending | the story bot on every commit from M0; goal policies per ending and route from M5; fixture saves | Claude |
| P12 | **Shield-wall crowds cost too much** (tech R5) | M | M | Ashby (M2) or Whitestone (M4) under 60 fps | formation rendering that the GPU Resident Drawer batches (M2) and `FormationRenderer` instancing above ~300 per block (M4: tech 5.5); performance work early in M4; crowd density setting; the VAT baker only as Track F polish | Claude |
| P13 | **Unity 7 arrives mid-milestone or breaks things** (tech R6) | M | M | rehearsal failures | monthly rehearsals; move only at a milestone boundary after two green months (10.4) | Claude, user |
| P14 | **Scope creep**: new quests, systems or features added during production | M | H | items in `MILESTONES.md` not in this roadmap | the design documents are the scope; additions go to the reserve list with minutes and need the user's yes | user |
| P15 | **Licences**: free animation clips, CC0 assets or TTS voices not cleared for external builds | M | M | an import without a licence-sheet row | the licence sheet and its validator (asset-list P5); internal-only builds until OQ2 is answered; read each source's terms before import | Claude, user |
| P16 | **Repository and LFS limits**: the Unity project in a repository that also holds another game, and LFS storage quotas once art grows | M | L | slow clones, LFS quota warnings | decide at M0 (O-2): keep `viking-game/unity/` here or move to its own repository; placeholders are small; plan LFS storage before Track F | user |
| P17 | **Continuity across many sessions**: decisions lost between Claude sessions over 13–20 months | H | M | repeated questions, re-done work | `MILESTONES.md`, the design documents and the tests as the source of truth; each session ends by updating the status file and committing | Claude |
| P18 | **Design documents disagree on details** (tech R16) | H | L | validator or reviewer finds two names for one thing | the binding order (bible, budget, world-and-hubs for scenes, tech for technical details); this roadmap's PR-9 resolves the folder clash | Claude |
| P19 | **Performance measured only on a fast PC** | M | M | no reference-class capture before M5; the proxy ratio never measured | PR-8 proxy at 1.5× render scale with a measured GPU ratio (5.5); a minimum-class check monthly from M3; reference-class captures at M5 and M7 | user |
| P20 | **Photosensitivity and motion comfort** in the many fire scenes (tech R15) | M | H | flicker in captures | the flicker cap and options from M1; a scan in M7 | Claude |
| P21 | **Expectations: "triple-A"** versus a placeholder game | M | M | disappointment at the M1 look | section 12 is agreed before M1; Track F explains the route to real art | user, Claude |
| P22 | **Branch lengths drift** (a short route makes a chapter too short for some players) | M | M | bot per-branch minutes outside ±15% | the bot's per-branch check on every commit; the planned gameplay beat for short branches (budget 3 route rule) | Claude |

---

## 15. Open questions

| # | Question | Default if no answer |
|---|---|---|
| O-1 | Which folder on the PC is the game's clone (`HANDOFF.md` names `…\Documents\WolfOfTwoBloods`; the planning session is attached to `…\Documents\BumperParty`)? | ask at M0 before anything is created |
| O-2 | Keep the Unity project in this repository (`viking-game/unity/`, tech 1.2) or create a separate repository for the game? | keep it here (tech 1.2); revisit before Track F |
| O-3 | How many hours a week can the user give, and on which days is the PC on? | 6–10 h a week (0.3) |
| O-4 | ~~Nightly automation: Task Scheduler or a self-hosted runner?~~ **Decided** (review change T14): Windows Task Scheduler only, in the `../wolf-ci` worktree (tech 8.6) | — |
| O-5 | Who are the playtesters, and may builds with free clips and TTS be shared with them (asset-list OQ2, tech Q9)? | friends and family under an informal agreement; internal-only licences checked first |
| O-6 | Is macOS a target (tech Q2)? Is a Mac available? | Windows first; macOS only if a Mac is available at M3 |
| O-7 | Does Unity Personal still fit the project under Unity's current terms, now and at release? | yes for development; re-check before any public release |
| O-8 | Which languages ship (tech Q11, asset-list OQ8)? | English only for the placeholder game |
| O-9 | Is there a budget for Track F, and which tier (11.2)? | none; F1 can be decided after M5 |
| O-10 | Should the vertical slice be shown to anyone outside the playtest group (for feedback or funding)? | no until M1 passes its feel gate |

---

## 16. New flags

**None.** This document adds no story flags and reads none of its own. Milestone status, build
tags and test results live in `MILESTONES.md`, git tags and test reports, not in the story state.

| Flag | Set where | Read where |
|---|---|---|
| — | — | — |
