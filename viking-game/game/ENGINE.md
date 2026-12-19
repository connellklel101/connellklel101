# The Wolf of Two Bloods: Engine Contract (v1)

This is the **binding technical contract** for the browser build. Every module and content
file must follow it exactly so that parts written separately fit together without changes.
If something here is ambiguous, pick the simplest reading and note it in your report.

Scope of this first build: **Prologue + Act I (Chapters 1–5) + Act I side quests**, ending in an
"End of Act I" summary screen.

Design sources (read them): `viking-game/README.md`, `viking-game/dialogue-scripts.md`,
`viking-game/combat-and-skills.md`.

---

## 1. Tech rules

- Plain **HTML + CSS + vanilla JavaScript**. **No build step, no npm packages, no frameworks,
  no external network resources** (no web fonts, CDNs or images from URLs). All art is
  drawn in code (canvas / inline SVG). All audio is synthesized with the Web Audio API.
- **No ES modules.** Every file is a classic `<script>` that attaches to the single global
  `window.Game` (create it with `window.Game = window.Game || {};`). The game must work
  when `index.html` is opened directly from disk (`file://`).
- Each file is wrapped in an IIFE: `(function(){ 'use strict'; ... })();`
- Must work in current Chrome, Firefox and Safari, on **desktop and phones** (min width
  360px, portrait and landscape). Everything must be usable with **touch alone**, with
  **mouse alone**, and with **keyboard alone**.
- `localStorage` may be unavailable (sandboxed iframes). Wrap all access in try/catch and
  fall back to in-memory storage.
- Never use `alert`, `confirm` or `prompt`.
- Fonts: system stacks only. Titles: `"Palatino Linotype", Palatino, "Book Antiqua", Georgia, serif`.
  Body: `Georgia, "Times New Roman", serif`. UI numbers: `system-ui, sans-serif`.
- Visual identity: dark and cinematic. Palette: charcoal `#121014`, smoke `#2a2530`,
  parchment `#e8dcc0`, ember `#e0702a`, blood `#9b1c1c`, ice blue `#7fa7c9`, gold `#c9a24a`.
  Decorative runes (ᚠ ᚢ ᚦ ᚨ ᚱ ᚲ) are welcome in borders and dividers.

## 2. File layout (all under `viking-game/game/`)

```
index.html                 entry point; loads scripts in the order below
css/style.css              all styles
js/core/util.js            Game.util
js/core/state.js           Game.State + Game.state
js/core/characters.js      Game.Characters
js/audio/audio.js          Game.Audio
js/render/art.js           Game.Art
js/ui/ui.js                Game.UI
js/render/cutscene.js      Game.Cutscene
js/games/combat.js         Game.Combat
js/games/shieldwall.js     Game.ShieldWall
js/games/stealth.js        Game.Stealth
js/core/runner.js          Game.Runner, Game.registerScenes, Game.registerChapter
js/core/debug.js           Game.Debug
js/content/prologue.js     scenes pro_*
js/content/ch1.js          scenes ch1_*
js/content/ch2.js          scenes ch2_*
js/content/ch3.js          scenes ch3_*
js/content/ch4.js          scenes ch4_*
js/content/ch5.js          scenes ch5_* and act1_end
js/content/hubs.js         scenes hub_*
js/content/sidequests_act1.js   scenes sq_*
js/main.js                 boot: title screen, new game, continue, chapter select, settings
tools/gallery.html         dev page that shows every background, portrait and fx
tests/                     automated tests (Node + Playwright)
```

Script order in `index.html` is exactly the order of the list above (util → … → main).
Content files only call `Game.registerScenes` / `Game.registerChapter`; they must not run
anything at load time beyond registration.

## 3. Game state (`js/core/state.js`)

`Game.state` is the single live state object. `Game.State.fresh()` returns a new one:

```js
{
  version: 1,
  scene: null,            // current scene id
  lastHub: null,          // id of the last hub scene visited (for '@hub' gotos)
  playerName: 'Aldric',   // name shown for speaker 'player'
  playerAge: 'child',     // 'child' | 'teen' | 'adult' (chooses the player portrait)
  factions: { kin: 0, army: 0, crown: 0, church: 0, folk: 0 },   // each -100..100
  name: 0,                // Name meter: + toward Aldric, - toward Ulfr; clamp -10..10
  oath: 0,                // Oath-Tokens 0..5
  silver: 20,
  hp: 100, maxHp: 100,
  weapon: 'bearded_axe',  // 'sword' | 'bearded_axe' | 'dane_axe' | 'spear' | 'seax'
  xp: 0,
  flags: {},              // name -> true/false/number/string
  items: [],              // item ids, e.g. 'charter', 'boar_ring', 'thor_hammer'
  bond: { eydis: 0, leofrun: 0, sigtrygg: 0 },
  trust: { wynstan: 0, cenwulf: 0 },
  codex: [],              // character ids unlocked in the journal
  quests: {},             // id -> { title, status: 'active'|'done'|'failed', text }
  choicesLog: [],         // [{ scene, text }] every choice the player made
  settings: { textSpeed: 'normal', hints: 'arrows', volume: 0.7, muted: false, reduceMotion: false,
              difficulty: 'normal' }   // difficulty: 'story' | 'normal' | 'hard' (combat only)
}
```

Faction keys are exactly: `kin`, `army` (the Great Army), `crown`, `church`, `folk`.
Display names: Kin, Great Army, Crown, Church, Folk.

Tiers (`Game.State.tier(faction)` returns the label):
`>= 75` Sworn · `>= 40` Honoured · `>= 10` Trusted · `> -10` Neutral · `> -40` Distrusted ·
`> -75` Hostile · otherwise Blood-Enemy.

### API
```js
Game.State.fresh()                 // -> new state object
Game.State.reset()                 // Game.state = fresh()
Game.State.apply(effects, opts)    // apply an Effects object (below); opts.silent suppresses toasts
Game.State.check(cond)             // -> boolean; cond is a Condition (below) or undefined (=true)
Game.State.tier(faction)           // -> 'Trusted' etc.
Game.State.describeEffects(effects)// -> [{faction:'kin', delta:10, label:'Kin +10'}...] for hints/toasts
Game.State.save(slot='auto')       // snapshot to storage (includes scene id)
Game.State.load(slot='auto')       // -> true/false; replaces Game.state
Game.State.hasSave(slot='auto')
Game.State.interpolate(text)       // replaces {player}, {silver}, {oath}, {eydis_or_sister}… see §6
```

### Effects object (all keys optional, combinable)
| Key | Type | Meaning |
|---|---|---|
| `kin` `army` `crown` `church` `folk` | number | change standing (clamped) and toast it |
| `name` | number | Name meter: positive = toward Aldric, negative = toward Ulfr |
| `oath` | number | Oath-Tokens (clamped 0..5), toast "Oath-Token gained (n/5)" |
| `silver` | number | add/remove silver (never below 0) |
| `hp` | number | change hp (clamped 1..maxHp outside combat) |
| `xp` | number | add xp |
| `flag` | string | set that flag to `true` |
| `flags` | object | set several flags to given values |
| `unflag` | string | set flag to `false` |
| `item` / `removeItem` | string | add/remove an item id (toast "Gained: <item name>") |
| `bond` | object | e.g. `{ eydis: 1 }` adds to bond |
| `trust` | object | e.g. `{ wynstan: -1 }` adds to trust |
| `codex` | string | unlock a character's journal entry (toast "Journal updated") |
| `quest` | object | `{ id, title, status, text }` create/update a quest (toast) |
| `playerName` | string | e.g. `'Ulfr'` |
| `playerAge` | string | `'child'` \| `'teen'` \| `'adult'` |
| `weapon` | string | set equipped weapon |

Item display names live in `Game.State.ITEMS` (id → {name, desc}); include at least:
`charter` (Haldwick Charter), `boar_ring` (Boar's-Head Ring, not obtainable in Act I),
`thor_hammer` (Thor's Hammer Amulet), `raven_feather` (Raven Feather), `wooden_cross`
(Wooden Cross), `boar_tusk` (Hagwood Boar Tusk), `mother_brooch` (Mother's Brooch),
`hoard_arm_ring` (Silver Arm-Ring), `bjarki_axe` (Bjarki's Axe), `wergild_receipt`
(Wergild Tally-Stick), `brothers_axe` (The Brothers' Axe). Unknown ids display as the id with
underscores turned into spaces, but `validate()` reports any item id used by content that has no
entry here.

### Condition (used by `if`, choice `if`/`requires`, hub options)
Either a **function** `(state) => boolean`, or an object. All present keys must pass:
| Key | Example | Passes when |
|---|---|---|
| `flag` | `'bjarki_dead'` | flag is truthy |
| `notFlag` | `'monks_freed'` | flag is falsy |
| `item` / `notItem` | `'charter'` | item is / isn't held |
| `min` | `{ kin: 10, silver: 30, oath: 1, name: 1, bond_eydis: 2, trust_wynstan: 1 }` | each value ≥ |
| `max` | same keys | each value ≤ |
| `any` | `[cond, cond]` | at least one passes |
| `all` | `[cond, cond]` | all pass |
| `not` | `cond` | cond fails |

## 4. Characters (`js/core/characters.js`)

`Game.Characters[id] = { name, color, portrait, title }`. `color` tints the speaker name.
Speaker id `'player'` resolves to `Game.state.playerName` with portrait `aldric_child` /
`ulfr_teen` / `ulfr` by `playerAge`. Speaker `'narrator'` has no portrait and renders as
stage direction. A line may override the shown name: `{ who: 'dane_warrior', name: 'Ketil' }`.

Required ids (portrait ids are the same unless noted):
| id | Name | Look (for the art) |
|---|---|---|
| `aldric_child` | Aldric | boy of 8, light-brown hair, blue Saxon tunic |
| `ulfr_teen` | Ulfr | lean 16-year-old, side braids, leather jerkin |
| `ulfr` | Ulfr | man of 23, dark-blond hair tied back, short beard, mail, wolf-pelt mantle |
| `eadwulf` | Eadwulf | ealdorman, 40s, brown beard, gold torc, blue cloak |
| `osric` | Osric | handsome, neat greying beard, rich green robe, boar's-head ring |
| `hooded_man` | Hooded Man | deep hood, face in shadow, silver ring glint |
| `leofrun_child` | Leofrun | girl of 4, fair braids |
| `cenwulf` | Cenwulf | weathered warrior in his 50s, grey-streaked beard (Prologue) |
| `cenwulf_old` | Cenwulf | gaunt old man, long grey beard, iron collar (Act I) |
| `hrolf` | Hrolf | huge, black beard, scar across one eye, bearskin |
| `sigtrygg` | Sigtrygg | broad, grey beard in two braids, old scars, warm hard eyes |
| `eydis` | Eydis | young woman, red-gold braids, painted shield, sharp grin |
| `bjarki` | Bjarki | cocky young Dane, shaved sides, blue tattoo lines |
| `bjarki_brother` | Bjarki's Brother | heavier, older version of Bjarki |
| `wynstan` | Brother Wynstan | young monk, tonsure, brown habit, wry look |
| `saxon_boy` | Saxon Boy | farm boy of 16, dirty, terrified |
| `gytha` | Gytha | Saxon thrall woman in her 30s, iron collar, headscarf |
| `thorvald` | Thorvald the Godi | old pagan priest, white beard, hood with antlers, rune staff |
| `arnbjorn` | Jarl Arnbjorn | old jarl who speaks for the Great Army at the Thing, gold arm-rings |
| `wulfstan` | Wulfstan | old fisherman, weathered, woollen cap |
| `beornoth` | Beornoth | gruff Saxon thegn, spangenhelm, thick brown beard |
| `dane_warrior` | Dane | generic Danish warrior |
| `dane_woman` | Danish Woman | generic Danish woman |
| `saxon_warrior` | Saxon | generic fyrdman / spearman |
| `saxon_monk` | Monk | generic monk |
| `saxon_villager` | Villager | generic Saxon farmer |
| `dane_settler` | Settler | generic Danish farmer |
| `thrall` | Thrall | generic slave |
| `boar` | Hagwood Boar | huge boar (enemy portrait) |
| `wolf` | Wolf | grey wolf (enemy portrait) |

Portrait moods: `neutral` (default), `angry`, `smile`, `sad`, `hurt`, `shock`. An unknown
mood falls back to `neutral`; an unknown id falls back to a generic silhouette.

## 5. Scene DSL (content files)

Content registers **scenes**: a scene is an array of **nodes** run top to bottom.

```js
Game.registerScenes({
  pro_start: [ node, node, ... ],
  pro_yard:  [ ... ],
});
Game.registerChapter({ id: 'prologue', act: 'Prologue', number: 0,
  title: 'The Night of Wolves', start: 'pro_start' });
```

Every scene must end with a node that transfers control: `goto`, `hub` or `end`.
Falling off the end of a scene is a bug (the runner logs an error and returns to the title).

### Node types (each node is an object with a `t` field)
| `t` | Fields | Behaviour |
|---|---|---|
| `chapter` | `act`, `title`, `subtitle?`, `place?`, `year?` | Full-screen title card (fade in/out, click/tap or 4s). Also marks the chapter as unlocked in chapter select. |
| `bg` | `bg`, `fx?`, `camera?` | Sets the backdrop behind dialogue (see §7 for keys). |
| `ambient` | `name` | Background audio loop (`Game.Audio.ambient`; names in `Game.Audio.ambientList`). |
| `music` | `name` | Music drone (`Game.Audio.music`; names in `Game.Audio.musicList`). |
| `sfx` | `name` | One-shot sound (names in `Game.Audio.sfxList`). |
| `cutscene` | `shots: [Shot]` | Cinematic sequence (see §8). |
| `narrate` | `text` | Stage direction / narration (italic, no portrait). |
| `say` | `who`, `text`, `mood?`, `name?`, `lang?` | Spoken line. `lang: 'norse' \| 'english'` shows a small "(in Norse)" / "(in English)" tag. |
| `think` | `text` | The player's private thought (italic, distinct style). |
| `choice` | `prompt?`, `options: [Option]`, `timer?` | Player picks one. See Option below. `timer` (seconds) auto-picks the option marked `default: true` when time runs out (use sparingly, for tense moments). |
| `if` | `cond`, `then: [nodes]`, `else?: [nodes]` | Branch. |
| `effects` | `effects` | Apply an Effects object. |
| `goto` | `scene` | Jump to a scene. `scene: '@hub'` returns to `Game.state.lastHub`. |
| `hub` | `id`, `title`, `text`, `bg`, `fx?`, `options: [HubOption]`, `continue: {text, scene, confirm?}` | A free-roam menu (see below). Sets `lastHub` to the id of the scene that contains it, so `id` must equal that scene id. |
| `combat` | `config`, `branches: { win?, lose?, yield? }` | Runs `Game.Combat.start(config)`; runs the branch named by the result (missing branch = continue). |
| `shieldwall` | `config`, `branches: { win?, lose?, betrayed? }` | Runs `Game.ShieldWall.start(config)`. |
| `stealth` | `config`, `branches: { success?, partial?, caught? }` | Runs `Game.Stealth.start(config)`. |
| `wait` | `ms` | Pause. |
| `save` | — | Checkpoint (the runner also autosaves at the start of every scene). |
| `end` | `title`, `text`, `summary: [{ if?, text }]`, `next?` | End-of-act screen: shows faction standings with tiers, the Name meter, Oath-Tokens, silver, the `summary` lines whose `if` passes, and buttons "Return to Title" / "Replay Act". |

### Choice Option
```js
{ text: 'Spare him.',
  effects: { folk: 5, kin: -5, flag: 'spared_saxon_boy' },   // applied when picked
  then: [ ...nodes ],          // run after picking (inline), then continue after the choice
  goto: 'scene_id',            // optional: jump instead of continuing
  if: cond,                    // optional: hide the option unless it passes
  requires: cond,              // optional: show it LOCKED (greyed) unless it passes
  requiresText: 'Requires Kin: Trusted',
  hint: 'Eydis will remember this',   // optional extra hint text
  default: true }              // optional: used by a timed choice
```
Consequence hints come from `effects` automatically, filtered by the `hints` setting:
`'full'` shows "Kin +10 · Great Army −5", `'arrows'` (default) shows "Kin ▲ · Great Army ▼",
`'off'` shows nothing. Flag/item effects are never hinted.

### HubOption
```js
{ text: 'Help the thrall Gytha', scene: 'sq_thrall_start', if: cond,
  done: 'sq_thrall_done',      // hide once this flag is set
  tag: 'Side quest' }
```
`continue` is the main-story button. If `confirm` is set, ask "Continue the story? Unfinished
side quests in this hub may be lost." before leaving.

### Text formatting
- `*text*` → italics. `**text**` → bold.
- `{player}` → current player name. `{silver}` → silver. `{oath}` → oath tokens.
- Keep lines under ~320 characters; split long speeches into several `say` nodes.

## 6. Runner (`js/core/runner.js`)

```js
Game.Scenes        // id -> nodes (filled by registerScenes)
Game.Chapters      // array of chapter meta
Game.registerScenes(obj)
Game.registerChapter(meta)
Game.Runner.start(sceneId)       // autosave, then run the scene
Game.Runner.newGame()            // reset state, start 'pro_start'
Game.Runner.continueGame()       // load 'auto' save and start its scene
Game.Runner.current              // { scene, index }
```
- At the **start of every scene** the runner sets `state.scene` and autosaves. Loading a save
  restarts that scene from its beginning with the saved state, so effects are never doubled.
- `goto` replaces the current scene (no call stack). Nested `then` arrays run inline.
- Runtime errors in a node are caught, pushed to `Game.Debug.errors`, shown in a small
  dismissible error banner, and the runner skips to the next node.
- Every executed node pushes `sceneId:index` onto `Game.Debug.trace` (capped at 5000; nested
  nodes use a dotted path such as `ch1_holmgang:10.win.0`).
- Saves hold the state as it was at the start of the current scene (or at its last top-level
  `save` node) plus the index to resume at, so loading never applies an effect twice.
- A mini-game that returns a result outside its valid set (see `Game.Runner.miniResults`) is
  logged to `Game.Debug.errors`.

## 7. Art (`js/render/art.js`)

```js
Game.Art.mount(container, { bg, fx, camera }) // -> { set({bg,fx,camera}), destroy() }
Game.Art.has(bgKey)                           // -> boolean
Game.Art.backgrounds                          // array of all bg keys
Game.Art.fxList                               // array of fx keys
Game.Art.portrait(id, mood)                   // -> SVG markup string (viewBox 0 0 200 240)
```
`mount` creates a full-size `<canvas>` inside `container` (handles devicePixelRatio and resize)
and animates with `requestAnimationFrame` (fire flicker, drifting smoke, moving water, swaying
torches, parallax). It must honour `Game.state.settings.reduceMotion` (static frame, no camera moves).

**Background keys (all required):**
`title`, `black`, `memory_flash`, `haldwick_hall_feast`, `haldwick_yard_night`,
`haldwick_hall_burning`, `haldwick_exterior_burning`, `longship_sea_night`, `longship_sea_day`,
`training_yard`, `burning_farmstead`, `sigtrygg_hall_yule`, `holmgang_dawn`, `steading_winter`,
`steading_spring`, `monastery_dawn`, `monastery_chapel`, `monastery_archive`, `slave_pen_night`,
`forest_night`, `jorvik_thing`, `jorvik_night_ruins`, `army_march`, `ashby_ford`,
`battlefield_aftermath`, `sacred_grove`, `forest_winter_hunt`, `haldwick_cliffs`,
`fishing_hut`, `border_village`.

**FX keys:** `none`, `embers`, `snow`, `rain`, `smoke`, `ash`, `fog`, `sparks`, `dust`.
**Camera keys:** `static`, `zoomIn`, `zoomOut`, `panLeft`, `panRight`, `shake`, `drift`.

## 8. Cutscenes (`js/render/cutscene.js`)

`Game.Cutscene.play(shots) -> Promise` plays full-screen with letterbox bars. Each **Shot**:
```js
{ bg: 'haldwick_yard_night', fx: 'fog', camera: 'zoomIn',
  caption: 'Moonlight on the palisade.',   // large cinematic text (typewriter), optional
  who: 'sigtrygg', text: '...', mood: 'smile', lang: 'norse',  // optional spoken line with portrait
  duration: 4000,        // ms before auto-advance (default: enough to read the text, min 2500)
  fade: 'in' | 'out' | 'black' | 'white' | 'red',  // transition at the start of the shot
  sfx: 'horn', ambient: 'fire', music: 'sorrow',
  closeup: { id: 'osric', mood: 'neutral', detail: 'ring' } // big centred portrait; detail draws a callout
}
```
Tap / click / Space / Enter advances; a "Skip ▸▸" button skips the whole cutscene.
`closeup.detail` values: `'ring'` (glinting boar's-head ring), `'scar'` (scarred palm),
`'charter'` (wax-sealed parchment), `'eyes'` (tight crop on the eyes). The art module may
expose `Game.Art.detail(name)` → SVG string for these; the cutscene module uses it if present.

## 9. UI (`js/ui/ui.js`)

```js
Game.UI.init()                         // build the DOM layers once
Game.UI.setBackground({bg, fx, camera})
Game.UI.showLine({ kind, who, name, text, mood, lang }) // -> Promise resolved on advance
   // kind: 'say' | 'narrate' | 'think'
Game.UI.showChoices({ prompt, options, timer }) // -> Promise<index into options>
Game.UI.chapterCard({ act, title, subtitle, place, year }) // -> Promise
Game.UI.showHub(hubNode) // -> Promise<{scene}> chosen option or continue
Game.UI.showEnd(endNode) // -> Promise (only resolves when player picks an action)
Game.UI.toast(text, kind)  // kind: 'up' | 'down' | 'info' | 'item' | 'oath'
Game.UI.refreshHUD()
Game.UI.openOverlay(className) // -> HTMLElement full-screen layer for mini-games
Game.UI.closeOverlay(el)
Game.UI.inputLocked            // true while a mini-game overlay is open
Game.UI.errorBanner(msg)
```
Layout: full-viewport stage; background canvas behind; dialogue box at the bottom with
portrait on the left (on narrow screens the portrait shrinks above the name); typewriter text
(click/tap/Space completes the line, a second press advances); choice list with number
shortcuts 1–9; a **HUD** toggled by a button (top-right): five faction bars with tier labels,
Name meter (Ulfr ◄──●──► Aldric), Oath-Tokens, silver, HP. A **Journal** button: Characters
(codex entries with portrait + short bio, defined in characters.js as `bio`), Quests, and
Choices Made. A **Menu** button (and Esc): Save, Load, Settings (text speed slow/normal/fast/instant,
consequence hints full/arrows/off, volume, mute, reduce motion), Return to Title.
A "History" (backlog) panel shows the last 100 lines.

## 10. Mini-games

All three return Promises, open their own overlay via `Game.UI.openOverlay`, close it
when done, work with touch + mouse + keyboard, show a short **how to play** panel the first
time each one appears (remembered in `state.flags`), and must respect `Game.Debug.autoResolve`:
if it is set, resolve immediately (no UI) with that result if valid for the game, else with the
first valid result.

### Combat — `Game.Combat.start(config) -> Promise<{ result, hp }>`
`result`: `'win' | 'lose' | 'yield'`.
```js
{ mode: 'duel' | 'holmgang' | 'gauntlet',   // gauntlet = enemies one after another
  enemies: ['bjarki'] | [{ id: 'fyrdman', name: 'Saxon Fyrdman' }],
  title: 'Holmgang: Ulfr vs Bjarki',
  bg: 'holmgang_dawn',
  firstBlood: false,      // fight ends at the first heavy wound
  shields: 3,             // holmgang shield count
  allowYield: false,      // shows a Yield button
  loseMode: 'branch' | 'retry',   // retry: offer "Try again" instead of returning 'lose'
  tutorial: false,
  allies: [] }            // e.g. ['eydis'] fights beside you (helper hits)
```
Enemy roster ids the combat module must define: `sigtrygg_training`, `bjarki`,
`bjarki_brother`, `fyrdman`, `saxon_spearman`, `saxon_thegn`, `raider`, `berserker`,
`boar`, `wolf`, `pict_warrior`.

### Shield-wall — `Game.ShieldWall.start(config) -> Promise<{ result, survivedSec }>`
`result`: `'win' | 'lose' | 'betrayed'`.
```js
{ mission: 'training' | 'ashby_ridge', title, bg, tutorial: false, allies: { eydis: true } }
```
`ashby_ridge` is the scripted betrayal (Hrolf's section steps back at ~60%); it always ends
`'betrayed'`, with `survivedSec` = how long the player held after the collapse.

### Stealth — `Game.Stealth.start(config) -> Promise<{ result, linesHeard }>`
`result`: `'success' | 'partial' | 'caught'`.
```js
{ mission: 'pro_yard' | 'ch3_free_cenwulf' | 'ch4_bathhouse' | 'sq_haldwick_cliffs',
  title, bg,
  lines: [{ who, text, lang }],   // ch4_bathhouse only: overheard conversation, revealed while in the listening zone
  armour: 'mail' | 'wool' }       // mail is louder
```
Mission maps are designed inside `stealth.js`. `pro_yard`: child Aldric crosses the night yard
to the postern without being seen by revellers/guards (cannot really fail: being seen just
resets him to the last hiding spot; always resolves 'success'). `ch3_free_cenwulf`: reach the
pen, unlock it, lead Cenwulf out to the treeline. `ch4_bathhouse`: get close to the ruined
bathhouse and stay in the listening zone; `partial` if detected after hearing some lines.
`sq_haldwick_cliffs`: reach the cliff edge above Haldwick past patrols.

## 11. Debug & tests (`js/core/debug.js`)

```js
Game.Debug.errors      // array of error strings
Game.Debug.trace       // executed nodes
Game.Debug.autoResolve // null | 'win' | 'lose' | ... (mini-games resolve instantly)
                       // or function(type, config, validResults) -> result: the runner asks it
                       // before each mini-game and hands the module that one string
Game.Debug.visited     // scene id -> times entered (never capped; used for test coverage)
Game.Debug.nodeCount   // nodes executed since the page loaded (tests use it as a budget)
Game.Debug.lint        // heuristic notes from the last validate() (not problems)
Game.Debug.autoChoose  // null | 'first' | 'last' | 'random' | function(options)->index
Game.Debug.instant     // true: lines/cards/cutscenes resolve instantly
Game.Debug.seed(n)     // seeds the RNG used by 'random' (Game.util.rng)
Game.Debug.validate()  // static check of all scenes -> array of problem strings
```
`validate()` checks: every node type is known; every `goto`/hub/continue/option target exists
(except '@hub'); every `bg` key exists in `Game.Art.backgrounds`; every speaker id exists in
`Game.Characters` (or is `player`/`narrator`); every effects key and condition key is known;
every scene ends with goto/hub/end (including inside `then`/branches where control leaves).
It is deliberately strict and also reports:
- unknown fields on nodes, choice options, hub options, `continue`, cutscene shots, close-ups,
  quests, end-summary lines and mini-game configs (catches typos such as `efects`);
- fx / camera / fade / mood / closeup-detail / lang values; ambient, music and sfx names not in
  the `Game.Audio` lists; item ids with no `Game.State.ITEMS` entry; unknown bond/trust keys;
- mini-game missions, combat modes, `loseMode`, enemy ids not in the combat roster, ally shapes,
  stealth `armour`, `lines` outside `ch4_bathhouse`; branch names that the game cannot return;
- choices: timed choice without exactly one unconditional `default`; locked options without
  `requiresText`; hubs whose `id` differs from their scene id, or without title/bg/continue text;
- flags: a flag tested anywhere but set by no scene (typo guard; the mini-games' own
  `*_tutorial_seen` flags are exempt), and a newly set flag that is neither in §13 nor prefixed;
- dead code after a node that always transfers control (one trailing safety-net `goto` is allowed);
- every scene reachable from New Game or a chapter start; chapters with a number and title.
With `?debug=1` in the URL a debug panel appears: jump to any scene, edit factions/flags,
toggle autoResolve/instant.

## 12. Story wiring (fixed scene ids)

| From | Ends with `goto` to |
|---|---|
| `pro_start` … (prologue) | `ch1_start` |
| `ch1_start` … | `hub_winter` |
| `hub_winter` continue | `ch2_start` |
| `ch2_start` … | `ch3_start` |
| `ch3_start` … | `hub_spring` |
| `hub_spring` continue | `ch4_start` |
| `ch4_start` … | `ch5_start` |
| `ch5_start` … | `act1_end` (an `end` node) |
| every side quest `sq_*` | `@hub` |

Side quests and where they appear:
| Scene start id | Quest | Hub(s) | Condition |
|---|---|---|---|
| `sq_thrall_start` | The Thrall's Bargain | winter, spring | — |
| `sq_odin_start` | Odin's Due | winter | — |
| `sq_feud_start` | Bjarki's Blood-Feud | winter, spring | flag `bjarki_dead` |
| `sq_boar_start` | The Boar of Hagwood | winter, spring | — |
| `sq_cliffs_start` | Haldwick's Shadow | spring | flag `met_cenwulf` |
| `sq_hoard_start` | The Silver Hoard | spring | — |
Each sets its `sq_<name>_done` flag when finished (`sq_thrall_done`, `sq_odin_done`,
`sq_feud_done`, `sq_boar_done`, `sq_cliffs_done`, `sq_hoard_done`).

## 13. Canonical flags (shared across content files: use these exact names)

| Flag | Set in | Meaning |
|---|---|---|
| `scar_given` | Prologue | Cenwulf gave Aldric the scar |
| `name_said` / `stayed_silent` / `spat_at_sigtrygg` | Prologue | answer to Sigtrygg |
| `spared_saxon_boy` / `killed_saxon_boy` | Prologue (age 16) | first raid |
| `bjarki_dead` / `bjarki_spared` / `lost_to_bjarki` | Ch1 | holmgang outcome |
| `yielded_to_bjarki` | Ch1 | lost on purpose (with `lost_to_bjarki`) |
| `monks_freed` / `monastery_burned` / `wynstan_thrall` | Ch2 | the monks |
| `wynstan_joined` | Ch2 | Wynstan is travelling with you (true on every Ch2 path) |
| `searched_archive` | Ch2 | searched the archive (charter found → item `charter`) |
| `met_cenwulf` | Ch3 | Cenwulf recognized you |
| `cenwulf_freed` / `cenwulf_bought` / `cenwulf_sold` | Ch3 | his fate |
| `knows_leofrun_alive` | Ch3 | heard Leofrun may live |
| `argued_for_war` / `argued_against_war` | Ch4 | at the Spear-Thing |
| `knows_osric_traitor` | Ch4 | saw Osric's face (bathhouse success or partial) |
| `heard_finish_it` | Ch4 | heard "finish what we began" |
| `eydis_saw_betrayal` | Ch5 | Eydis saw Hrolf's men step back (needs `bond.eydis >= 2`) |
| `captured_by_beornoth` | Ch5 | end of Act I |
| `thor_hammer_given` | Ch1 | Sigtrygg gave you the amulet (item `thor_hammer`) |
| `horse_sacrificed` | Odin's Due | you lost your horse |
| `eydis_romance` | Boar of Hagwood | romance path opened |

Content writers may add more flags, but must prefix any new flag with their file's scene prefix
(`pro_`, `ch1_` …, `sq_`) to avoid collisions.

## 14. Dates and places

- Prologue: Haldwick, Northumbria, **Year of Our Lord 867**. Aldric is 8.
- Montage: Sigtrygg's steading near Jorvik, **871** (age 12) and **875** (age 16, first raid).
- Chapter 1: **882**, Aldric/Ulfr is 23. Act I runs winter 882 → late summer 883.
- Monastery of **St. Cuthred's** on the Northumbrian coast. The Spear-Thing at **Jorvik**.
  The **Ford at Ashby Ridge** on the Mercian border.

## 15. Originality rule

All characters, places (Haldwick, Cyneburh, Ashby Ridge, St. Cuthred's) and events are original.
Do **not** use names, characters, lines or signature phrases from any existing TV show, book
series or game (for example: no Uhtred, Bebbanburg, Ragnar, Brida, Alfred, Ravn, Leofric,
"Destiny is all", "wyrd bið ful āræd"). Historical background (Jorvik, Wessex, Mercia, the
Danish Great Army, Norse gods, Christian saints in general) is fine.
