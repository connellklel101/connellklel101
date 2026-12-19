# Tests for The Wolf of Two Bloods

All tests drive the real game in headless Chromium through Playwright. They load the game
straight from disk (`file://`), exactly as a player would open `index.html`, so no web server is
needed. They need Node.js 18 or newer and the `playwright` package with its Chromium browser
(`npm install playwright && npx playwright install chromium` if they are not installed yet).

Nothing in the game itself depends on these files.

## 1. Full-game integration test: `playthrough.cjs`

```
node viking-game/game/tests/playthrough.cjs
```

It can be run from any directory and takes about 4–6 minutes. It prints one section per part,
lists every failure with the scene and reason, and exits with code **1** if anything failed and
**0** if everything passed.

| Part | What it checks |
|---|---|
| (a) validate | `Game.Debug.validate()` must return no problems, and no scene may be registered twice. It then feeds the validator 19 deliberately broken scenes (bad targets, typos in fields, unknown sounds, items, missions, enemies, flags that are read but never set, scenes that fall off the end...) and fails if any of them slips through, so the validator cannot quietly become lax. |
| (b) random | 40 seeded random playthroughs from the title screen's **New Game** button to the `act1_end` screen. Text, cards and cutscenes are instant (`Game.Debug.instant`), every choice is random (seeded), and every mini-game is resolved with a random result chosen among the results that mini-game can really return. A run fails on any `Game.Debug.errors` entry, any console error or page error, if it uses more than 40,000 nodes, or if it does not reach the `act1_end` screen. |
| (c) directed | 63 runs that start at each hub (`hub_winter`, `hub_spring`) from prepared states (Bjarki dead or spared, Cenwulf freed/bought/sold, monastery burned, rich or poor, Folk low...), take **every option of every hub** (so every side quest and talk scene), and then play on to `act1_end`. Mini-games are resolved with forced results (win, lose, caught, partial) and at random. It fails if any hub option was never taken. |
| (d) coverage | Lists how many registered scenes were entered over all runs, names every scene that was never visited, and fails if there is one. |
| (e) save | Plays into the middle of Chapter 2, clicks through some dialogue by hand, saves into Slot 1 through the in-game menu, **reloads the page**, presses **Continue** and checks the scene and the full state (factions, flags, items, quests, codex...) are restored and no effect was applied twice; then loads Slot 1 through the menu; then checks that a reload while standing at a hub comes back to that hub. |
| (f) chapters | On a fresh profile only the Prologue is open in Chapter Select. After one playthrough every chapter is unlocked; each chapter is then started from **Chapter Select** with **Begin** and with **Your choices**, must start at its first scene, and must play through to `act1_end`. |

Options:

```
--runs=N        number of random playthroughs in part (b) (default 40)
--seed=N        first seed for part (b) (default 1001); seeds are N, N+1, ...
--only=a,b      run only some parts: validate,random,directed,coverage,save,chapters
--verbose       print a line for every playthrough (nodes, scenes, mini-game results)
```

A failing random run can be replayed alone with its seed, for example
`node viking-game/game/tests/playthrough.cjs --only=random --runs=1 --seed=1017 --verbose`.

## 2. Engine test: `engine-sample.test.js`

```
cd viking-game/game
node tests/engine-sample.test.js          # engine + UI only, with a small sample story
node tests/engine-sample.test.js --full   # the same with the real art, audio and mini-game modules
```

It runs the engine against `fixtures/sample-content.js` (a short story written to touch every
node type) and checks saving and loading, checkpoints, chapter unlocks and presets, conditions,
tiers, text interpolation, the Esc menu, skip, reduce motion, locked and hidden options, hubs,
timed choices and the fallback panels shown when a mini-game module is missing. Add
`--shots=<dir>` to save screenshots.

## 3. Mini-game benches (open in a browser)

- `combat-test.html`: every combat preset (Bjarki's holmgang, the boar, gauntlets...) with
  weapon, difficulty, HP and reduce-motion controls. `window.runFight(cfg)` runs one fight.
- `minigames-test.html`: the shield-wall missions and the four stealth missions.

These pages load the real modules and stub only what is missing. They are for playing and
looking; the automated checks of the mini-games inside the real story are in `playthrough.cjs`.

## 4. Debugging in the browser

Open `index.html?debug=1` for the developer panel: jump to any scene or chapter, edit standing,
silver, HP and flags, switch on instant text / autoChoose / autoResolve, and run Validate.
`index.html?scene=<id>` and `index.html?chapter=<id>` start straight at a scene or chapter.
