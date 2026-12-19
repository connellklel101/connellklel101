# saga-export

Ports the browser prototype's story (`viking-game/game/js/content/*.js`) to Saga Script
(tech design 6.2-6.3, format in section 7). Node 18+ and the .NET SDK; no Unity, no browser.

## Run

From this folder:

```
node export.mjs                                   # (1) prototype -> out/prototype.json
node convert.mjs                                  # (2) -> Assets/_Wolf/Content/Saga/act1/{prologue,ch01}.saga + cutscene_stubs.json + text_extras.json
dotnet run --project check-grammar -- out/grammar-strings.json   # (3) every emitted condition and effect parses
node convert.mjs --all                            # dry run: every file into out/all/ (later chapters, hubs, side quests)
```

`convert.mjs` writes nothing if there is any error. Each run writes `out/report.txt` (`out/report-all.txt` for `--all`):
nodes in per type against statements out (they must match; only `wait` is dropped), cross-file gotos, every
`'@hub'` goto and the hub state chosen, the `{fields}` found in text, and the choices or ifs whose last goto was moved
(below). `out/` is git-ignored.

**Round-trip rule (tech 6.2):** after the first conversion the `.saga` files are the source. Re-run into a scratch
folder (`--all` writes to `out/all/`) and diff; never overwrite edited `.saga` files.

## export.mjs

Runs the content files in `index.html`'s order in one `node:vm` context with a stub `window.Game`
(`registerScenes`, `registerChapter`, `State.ITEMS`, `Runner`). Writes every scene with sorted keys, the scene
order (`order`), each scene's file and the chapter list. Function-valued conditions are matched by source:

| Prototype function | Written as |
|---|---|
| `s.lastHub === 'hub_spring'` | `{"hubstate": ["sigtrygg_steading", "spring"]}` |
| `st.weapon === 'x'` | `{"weapon": "x"}` |
| ch4 `heard(n)` (stealth `linesHeard >= n`) | `{"mini": {"linesHeard": n}}` (n found by probing the closure) |
| ch5 `held(sec)` (shield-wall `survivedSec >= sec`) | `{"mini": {"survivedSec": sec}}` |

Any other function fails the export with the scene id and node path.

## Tables (hand-kept; an unmapped id is an error)

| File | Columns | Rule |
|---|---|---|
| `PortMap.csv` | scene, sequence, file | `dlg_` + id, `chN_` -> `ch0N_`; files `act1/prologue.saga`, `act1/chNN.saga`, `act1/hubs.saga`, `act1/sq_<quest>.saga`. Every scene must have a row. |
| `SpeakerMap.csv` | who, name, id, display | prototype `who` + `AS` display name -> story-bible id; `display` non-empty only for generic speakers with a one-off name (written as `name="..."`). |
| `StageMap.csv` | kind, name, id | `bg` -> place id (bible section 3; the original bg is kept as `look=`; an empty id is a backdrop with no bible place, written as `look=` only), `fx`, `camera`, `ambient`, `music`, `sfx`, chapter `place` text, `hub` (-> `place:state`), stealth/shield-wall `mission` -> encounter id. Every name used anywhere, cutscene shots included, must be listed. |

## Mapping

| Prototype | Saga |
|---|---|
| `say` | `speaker(mood=, lang=, name=): text #ln:` |
| `think` | `think: text #ln:` (none marked voiced) |
| `narrate` | `[stage: text]` |
| `bg` | `[stage: place=, look=, fx=, cam=]` (`place=` left out when StageMap's id is empty) |
| `ambient` / `music` / `sfx` | `[amb: id]` / `[music: id]` / `[sfx: id]` |
| `wait` | dropped |
| `effects` | `{ ... }` (grammar 4.3; a quest's title goes in a `//` line above and in `text_extras.json` `quests`) |
| `if` / `else` | `if:` / `elif:` (an else holding only an if) / `else:` |
| `choice` | `choice "prompt" timer=N:` and `-> "text" {effects} if c requires c "reason" default #ln:`; `hint` goes in a `//` line and in `text_extras.json` `hints` by the option's line id; the option's `goto` ends its block |
| `goto` | `goto dlg_...`; `'@hub'` -> `hub sigtrygg_steading state=winter` (spring in `hub_s_*` scenes and under a spring check) |
| `cutscene` | `cutscene cs_<seq>_<n>` + a stub in `cutscene_stubs.json` (shots verbatim, except that a shot with `who` and `text` gets its SpeakerMap id and a line id `<prefix>_cs_<nnnn>` in `ln`, counted apart so dialogue ids never move) |
| `chapter` | `chapter <seq without _start> "title" place= year=` (act and subtitle in a `//` line; act, title, subtitle and year text in `text_extras.json` `chapters`) |
| `combat` | `encounter combat|holmgang enc_<seq>[_n] mode= enemies= allies= lose= yield= firstblood= shields= tutorial= place= look=:` (the bg as a `[stage]` bg) with result blocks |
| `stealth` / `shieldwall` | `encounter stealth|shieldwall <StageMap mission id> mission= armour= ...:`; stealth `success` -> `win:` |
| `hub` | `hub <place> state=<state>`; its options and continue kept as `//` lines |
| `end` | `end act1`; summary lines kept as `//` lines |
| `save` | `checkpoint <seq>_cp<n>` |

Conditions: `flag` f, `notFlag` !f, `item` has(x), `notItem` !has(x), `min`/`max` `k >= n` / `k <= n`
(`bond_eydis` -> `bond.eydis`), `any` `( a || b )`, `all` `( a && b )`, `not` `!( ... )`, `hubstate(p) == s`,
`weapon == x`, `mini.linesHeard >= n` / `mini.survivedSec >= n` (the Saga host must supply these two). Keys AND together.

Effects: counters `kin +10`; `flag` `set f`; `flags` `set`/`clear`/`set a = n`/`set a = "s"`; `unflag` `clear f`;
`item` `give x`; `removeItem` `take x`; `bond`/`trust` `bond.eydis +1`; `codex x` (a list gives one each);
`quest id status "text"`; `playerName`/`playerAge`/`weapon` as is.

Text: `{player}` -> `{playerName}`; newlines as `\n`, backslashes as `\\`; quoted strings also escape `"`.
Line ids are `<prefix>_<4 digits>` in file order (`pro`, `ch01`, else the file name), the same on every run.

A scene that ends with a choice or an if/else whose every path jumps away gets its last path's goto moved after it,
since a sequence must end with goto, end, hub or return.

## check-grammar

A console app compiling `Assets/_Wolf/Code/Rules/Story/{StoryState,Factions,Value,Lexer,Condition,Effects}.cs`
(not the `Saga` subfolder) that parses and applies every string in `out/grammar-strings.json`; exit 1 on any failure.
Build output goes to `out/check-grammar/`.
