# Handoff: The Wolf of Two Bloods (cloud session → PC)

**Repo:** https://github.com/connellklel101/connellklel101 · **Branch:** `claude/great-babbage-pjzwu4`
**On the PC:** `C:\Users\conne\Documents\WolfOfTwoBloods` is already a clone on this branch. Run `git pull` to get the latest.

## What the game is
*The Wolf of Two Bloods* is an original, story-driven Viking action RPG set in 9th-century England. It is inspired by *The Last Kingdom* but takes no names, lines or characters from it.

Aldric, son of a Northumbrian ealdorman, is taken in a raid at age 8 and raised as "Ulfr" by the Danish jarl Sigtrygg. His uncle Osric paid for the raid. Later he learns that Sigtrygg shared in the blood-silver too.

Your choices are tracked in three ways:
- **Five factions**, each scored from −100 to +100: Kin, Great Army, Crown, Church and Folk. Tiers run from Blood-Enemy to Sworn.
- **Oath-Tokens**, from 0 to 5.
- **The Name meter**, which leans toward Aldric or Ulfr.

The story has a Prologue, 4 acts, 16 chapters, 21 side quests and 6 endings.

## Decisions made
- **Engine:** Unity, third-person 3D, URP.
  - The user asked for "triple-A in Unity 7". On 19 Dec 2026 the user chose the installed Unity 7 alpha, **7000.0.0a22** (`A:\Unity\7000.0.0a22`), over Unity 6.
  - Installed Editors: 6.6.7f1 and 7.0.0a22. The Unity CLI also lists 6.7.1f1 and 7.0.0b2, but they are not installed. Every Unity run goes through the PC's gate, `A:\HearthvaleRemake\Tools\Dev\unity_gate.py` (memory limits; keeps SteamVR from starting).
  - The Unity CLI is at `C:\Users\conne\AppData\Local\Unity\bin\unity.exe` (version 1.0.1). It is signed in, but its sign-in reads "stale". The Unity Personal license is active.
- **Distribution:** the game ships and updates through **Box Hub**, the user's launcher (`A:\Hearthvale\Launcher`), as Dead Air does. Box Hub needs an update when the Wolf is released (tech design 1.3.1, roadmap M7-6). Every build writes `version.txt` (proposed `3.0.<build>`).
- **Art:** placeholders first (simple shapes and free animations), chosen by the user. Every system is built so real art can be swapped in later.
- **Playtime:** the user's hard requirement is **10+ hours**. Targets are about 8 h on the critical path, 11+ h for a typical playthrough and about 15 h for completionists. The hours must come from real content, not padding.
- **Browser version abandoned:** the user said "don't make it a browser game". `game/` is kept only for its Prologue and Act I scene scripts, which should be ported into Unity data.
- **Originality rule:** never use Uhtred, Bebbanburg, Ragnar, Brida, Alfred, Ravn, Leofric, Finan, Sihtric, Aethelflaed, "Destiny is all" or "wyrd bið ful āræd".

## What's in `viking-game/`
| File | Contents |
|---|---|
| `README.md` | Premise, cast, factions, chapter list |
| `storyline.md` | The full 10-hour storyline: all 16 chapters, 21 side quests, 6 endings, playtime table, twists |
| `dialogue-scripts.md` | 10 key scenes scripted in full, with choices and faction effects |
| `combat-and-skills.md` | Combat, shield-wall, stealth, skill trees, trinkets, difficulty |
| `game/` | The paused browser prototype. `game/ENGINE.md` has the canonical flag, character and location ids. `game/js/content/*.js` has the Prologue and Act I scripts |
| `design/` | The 10-hour production plan (see below) |

`design/` is **finished**. Start with `design/README.md`, the index and reading order. It contains:
- `story-bible.md` and `playtime-budget.md`
- `act1-missions.md` to `act4-missions-and-endings.md`
- `side-content.md`
- `world-and-hubs.md`
- `unity-technical-design.md`
- `cutscenes-and-dialogue-master-list.md`
- `asset-list.md`
- `production-roadmap.md`

**Measured playtime:** 482 min (8.0 h) on the critical path, about 757 min (12.6 h) for a typical playthrough, and 900–941 min (15–15.7 h) for completionists. A 24,000-run faction simulation reached all 6 endings.

**Nothing has been built in Unity yet.**

## Next steps
1. `git pull`, then read `design/README.md` and `design/production-roadmap.md`.
2. ~~Create the Unity project~~ **done (19 Dec 2026):** `viking-game/unity/` is a Unity 7.0.0a22 URP 3D project with Cinemachine, Timeline, Input System and the test framework (tech 1.2).
3. **Milestone 1, the vertical slice:** the Prologue and Chapter 1 playable with placeholder art. It needs:
   - a third-person controller with Cinemachine
   - melee combat
   - dialogue and choices
   - faction state and saves
   - Timeline cutscenes
   - the prototype's Prologue and Chapter 1 dialogue, ported into Unity
4. Then the rest of Act I, then Acts II–IV, following the milestones in `design/production-roadmap.md`.
5. Repo conventions: commit messages end with the Co-Authored-By and Claude-Session trailer lines. Don't open a PR unless the user asks.
