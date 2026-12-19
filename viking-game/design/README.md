# The Wolf of Two Bloods: Design Folder Index

**What this folder is.** The full plan for building *The Wolf of Two Bloods* as a third-person 3D
action RPG in **Unity 6** (6000.7.1f1, URP), built so it can be upgraded to Unity 7 when that is
released. The first build uses placeholder art (simple shapes, free and CC0 animations), and every
system is built so real art can be swapped in later. The hard requirement is **at least 10 hours of
real gameplay**, and the numbers below show it is met with room to spare.

The source documents one folder up (`../storyline.md`, `../dialogue-scripts.md`,
`../combat-and-skills.md`, the paused browser prototype in `../game/`) are canon unless a design
document lists a change. When two design documents disagree, **`story-bible.md` wins** on names,
ids, flags and ending rules, and **`playtime-budget.md` wins** on minutes.

---

## Headline numbers

All minutes are for an average first-time player on Normal (Warrior) difficulty. They are budget
minutes built from beat tables, and every beat states its assumptions (playtime-budget section 1:
voiced dialogue at 150 words a minute plus 10% for acting, jogging at 3.5 m/s, fights and stealth
at first-attempt length times a retry factor, all cutscenes watched). The final check is measured
playtime with real testers at milestone M8.

| Measure | Minutes | Hours | Brief's floor | How it is built |
|---|---|---|---|---|
| **Critical path** (main story only) | **482** | **8.0 h** | 450 | Prologue + 16 chapters + Epilogue, re-added from the 18 beat sheets in the act documents |
| **Typical** (main + about 60% of side content) | **about 757** (756.1 before rounding) | **12.6 h** | 660 | 482 + 275 of the 459 side minutes (each piece × its expected take-up) |
| **Completionist** (one run, everything it can open) | **900–941** | **15.0–15.7 h** | 840 | 482 + 306 side-quest + 129 activity + 24 scheduled companion minutes = 941; 900 for a run that cannot open the four conditional pieces |

**The 10-hour requirement:** a typical player gets about 757 minutes, **157 minutes more than 10
hours**. Main story alone is 8.0 hours. A player reaches 10 hours after about 118 side minutes,
under half of what a typical player does.

| Content | Count | Minutes (all / typical) | Where |
|---|---|---|---|
| Chapters | **Prologue + 16 chapters in 4 acts + Epilogue** (18 playable sections) | 482 critical path | act1–act4 |
| Routes and branches | Ch 15 has **6 assault routes** (all 35 min); key branches in Ch 3, 8, 10 and 12 | every branch within ±15% of its chapter | act docs |
| Endings | **6 endings** (Lord, Jarl, Hall of Two Peoples, Wolf Alone, Kinslayer, Red Ground) + **2 uneasy variants** = 8 ending results | 20 min Epilogue each | bible 7, act4 8 |
| Side quests | **21** (SQ1–SQ21) | 306 / 197 | side-content 3, 5, 7, 9 |
| Scheduled companion content | **3** (SQ-R1 The Changed Watch, Leofrun's memory, Sigtrygg's flashback) | 24 / 13 | side-content 11 |
| Optional activities | **16** (A1–A5, B1–B4, C1–C4, D1–D3), all authored and finite | 129 / 65 | side-content 4, 6, 8, 10 |
| Hub regions | **5** semi-open hubs + Haldwick as the bookend level; no open world | — | world-and-hubs |
| Unity scenes | **89** (87 in the build) | — | world-and-hubs 13 |
| Cutscenes | **191** `CutsceneDef`s authored (~254 authored minutes); **~87 played on one critical path (90 min)**, ~112 typical, ~134 completionist | 90 min on the critical path | cutscenes master list |
| Dialogue scenes | **395** dialogue sequences authored; ~146 on one critical path, ~235 typical, ~290 completionist | 116 min of dialogue and choices on the critical path | cutscenes master list |
| Bark sets | **66** | — | cutscenes master list |
| Spoken lines | **~8,000** authored by the word model (~6,800 by the act documents' line targets: ~5,150 dialogue and narration + ~1,585 barks); ~1,875 on one critical path | — | cutscenes master list 1 |
| Spoken words | **~120,000** authored (range 110,000–130,000); **~28,100** on one critical path, ~45,300 typical, ~59,800 completionist | VO ~800 min authored, ~187 min on one path | cutscenes master list 1.3 |
| Production items | about **4,500** assets (characters, kits, props, ~974 animation clips and Timelines, ~194 music pieces, 588 SFX events, ~676 UI items) + ~8,000 voice lines | — | asset-list 16 |

**Where the critical path goes** (playtime-budget section 2): explore and travel 77 min (16%),
combat 92 (19%), stealth 32 (7%), shield-wall 39 (8%), dialogue and choices 116 (24%), cutscenes
90 (19%), puzzles and investigation 36 (7%). About 57% is hands-on play.

**Faction balance** (faction model v2, re-run in the final pass; story bible 7.5): all six endings
and both uneasy variants are reachable. In 24,000 random playthroughs: Red Ground 3.4%, Kinslayer
1.2%, Hall 8.6%, Wolf Alone 3.8%, Lord 19.8% (+ uneasy 20.5%), Jarl 29.9% (+ uneasy 12.8%). A
player who aims at an ending reaches it in 65–100% of runs.

---

## Reading order

| # | Document | What it is | Read it when |
|---|---|---|---|
| 1 | `README.md` (this file) | Index, headline numbers, next step | first |
| 2 | [`story-bible.md`](story-bible.md) | **Canon.** Cast and ids, timeline (867–900), places, the five factions and their tiers, Oath-Tokens, the Name meter, bonds, the chapter map, the master flag list, the exact ending rules (7.2) and the faction-model check (7.5), the twists, the naming and originality rules | before anything else; it wins every disagreement on names, ids, flags and endings |
| 3 | [`playtime-budget.md`](playtime-budget.md) | **The minutes.** Assumptions, the critical path by chapter and gameplay type, every chapter's beats, side content with take-up, the master table, the pacing curve, how playtime is measured, what counts as padding, and the final verification (section 9) | to see how the 10+ hours are built and proven |
| 4 | [`world-and-hubs.md`](world-and-hubs.md) | **The world.** Linear missions plus 5 hub regions; each hub's layout, people, services and seasonal states; travel rules; day, night and weather; the full list of 89 Unity scenes | before level work |
| 5 | [`act1-missions.md`](act1-missions.md) | **Prologue and Act I (Ch 1–5)** as 3D levels: beat sheets, fights, stealth, choices, cutscenes, flags; how combat-and-skills.md was adapted to real-time third person (section 3); which prototype scenes port directly | before M1 and M2 |
| 6 | [`act2-missions.md`](act2-missions.md) | **Act II, "The Saxon Court" (Ch 6–10)**: Cyneburh, the trial, Twelfth Night; all new scenes (the prototype stopped at Act I) | before M3 |
| 7 | [`act3-missions.md`](act3-missions.md) | **Act III, "The Broken Winter" (Ch 11–13)**: the frozen Fens hub, Sigtrygg's truth, the Whitestone Hill battle; Act III activities C1–C4 | before M4 |
| 8 | [`act4-missions-and-endings.md`](act4-missions-and-endings.md) | **Act IV, "Haldwick" (Ch 14–16) and the Epilogue**: the muster, the six siege routes, the Hrolf duel, Osric's fate, the ending resolver (2.8) and all eight ending results | before M5 |
| 9 | [`side-content.md`](side-content.md) | **All 21 side quests, 16 activities and 3 scheduled companion pieces**: steps with minutes, choices and effects, rewards, windows | before M2–M6 side work |
| 10 | [`cutscenes-and-dialogue-master-list.md`](cutscenes-and-dialogue-master-list.md) | **Every cutscene, dialogue scene and bark set** in one place, with counts, words, VO minutes, the voice cast and the id audit | before writing, staging and voice work |
| 11 | [`unity-technical-design.md`](unity-technical-design.md) | **Engineering.** Unity version and the Unity 7 upgrade path, packages, the Saga Script dialogue format, architecture (8 assemblies), data and saves, every gameplay system, the prototype port, the story bot, performance budgets, the placeholder-to-final art swap | before any code |
| 12 | [`asset-list.md`](asset-list.md) | **Every asset**: characters, enemies, animals, environments, props, weapons, animations, VFX, audio, UI; placeholder source, final-art needs, milestone and count | before art and audio work |
| 13 | [`production-roadmap.md`](production-roadmap.md) | **The build plan.** Milestones M0–M8 with scope, deliverables, cumulative minutes, acceptance tests and what needs the user; the art-upgrade track; risks | to plan the work |

Source documents one level up: [`../storyline.md`](../storyline.md) (the full story in prose),
[`../dialogue-scripts.md`](../dialogue-scripts.md) (10 key scenes),
[`../combat-and-skills.md`](../combat-and-skills.md), [`../HANDOFF.md`](../HANDOFF.md) (state of
the project and the PC set-up) and `../game/ENGINE.md` (prototype flag names, character ids and
location keys).

---

## Minutes by act

| Act | Critical path | Typical | Completionist |
|---|---|---|---|
| Prologue | 35 | 35 | 35 |
| Act I (Ch 1–5) | 130 | 207 | 258 |
| Act II (Ch 6–10) | 126 | 209 | 263 |
| Act III (Ch 11–13) | 86 | 153 | 206 |
| Act IV (Ch 14–16) | 85 | 133 | 159 |
| Epilogue | 20 | 20 | 20 |
| **Total** | **482 (8.0 h)** | **757 (12.6 h)** | **941 (15.7 h)**; 900 (15.0 h) on a merciful route |

---

## Final verification (this pass)

- **Playtime re-measured independently.** A script re-added every beat table in the act documents
  and side-content.md, route by route where a chapter or quest branches, and recomputed typical from
  take-up. Critical path 482, typical 756–757, completionist 900–941: all three floors are met, so
  no content was added. Details: playtime-budget section 9.
- **Faction model re-run.** All 6 endings and both uneasy variants reachable (numbers above).
- **Consistency fixes made:**
  - act4-missions-and-endings.md: the ending cards for the Hall, the Kinslayer, the Red Ground and
    the Wolf Alone, and three Red Ground route notes, still used the pre-audit conditions. They now
    match story bible 7.2 and act4 2.8 (Hall also needs Church or Army ≥ 10; Kinslayer Folk ≤ −10;
    Red Ground judged on the map-table snapshot; Wolf Alone Crown ≤ 9 and not "Both").
  - unity-technical-design.md, asset-list.md, production-roadmap.md and the cutscenes master list
    quoted the old totals (480 / 734 / 900 minutes, 12.2 h, D 113 and K 93). They now quote 482 /
    about 757 / 900–941 and D 116, K 90.
  - playtime-budget.md: removed a duplicated header row in 4.4 and made the "Act I subtotal" labels
    say that the Prologue is counted on its own row.
- **Checked and consistent:** every act document's own act totals against the budget; every side
  quest and activity heading against the budget's columns; world-and-hubs' minutes by place (258.5
  + 103 + 120.5 = 482) and by hub (459 / 275); the roadmap's cumulative minutes; the flag registry
  (no real unregistered flags); no banned names in the design folder.

---

## Next step: build M0 and M1 in Unity on the user's computer

Unity runs only on the user's Windows PC (Unity 6.7.1f1, 6.6.7f1 and 7.0.0b2 installed, the Unity
CLI, 24 cores, 32 GB, an NVIDIA GPU; see `../HANDOFF.md`). The cloud session has no Editor and no
GPU, so the work is done through Remote Control on that PC, with pure C# work (the story core and
the story bot) also running in the cloud.

1. **M0 Foundation (2–3 weeks; about 4–6 hours of the user's time).** Turn on Remote Control on the
   PC; the user accepts the Unity Editor terms; create the project with
   `unity projects create ... --editor-version 6000.7.1f1 --template 3d --no-cloud`; pin packages;
   build the code skeleton and story core (`StoryState`, factions, Name, Oath, the `EndingResolver`
   with one test per row of bible 7.2); build the Saga Script toolchain; convert all 184 prototype
   scenes; run the Act I story bot. Pass: the bot's Prologue + Act I critical path is 149–182
   minutes (165 ± 10%). Full list: production-roadmap section 4.
2. **M1 Vertical slice (8–12 weeks; about 20–33 hours of the user's time).** The Prologue and
   Chapter 1, fully playable in greybox with every core system: movement and riding, dialogue,
   cutscenes, melee and the holmgang, child stealth, the training shield-wall, saves and telemetry.
   Pass: 5 testers' median 50–68 minutes for the 59 budget minutes, padding ≤ 5%, the user signs
   off the feel. Full list: production-roadmap section 5.

The 10 hours become real one act at a time: typical play passes 10 hours at M5 (679 minutes, before
any activity is built) and reaches the 757-minute budget at M6. The requirement is signed off at M8
by measured human playtime, never by bot estimates.
