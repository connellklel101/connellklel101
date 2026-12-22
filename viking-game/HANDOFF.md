# Handoff: The Wolf of Two Bloods

**Repo:** https://github.com/connellklel101/connellklel101 · **Branch:** `claude/great-babbage-pjzwu4`
**On the PC:** `C:\Users\conne\Documents\WolfOfTwoBloods`, on this branch.
**Updated:** 22 Dec 2026. **3.0.96** is live on Box Hub (released 22 Dec, 23:28: everything under "After 3.0.95"; build in `A:\WolfBuilds\Wolf-96`). 3.0.95 (the evening of 22 Dec: menu, towns, cloth, eyes) is kept as the rollback.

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
- **Distribution:** the game ships and updates through **Box Hub**, the user's launcher (`A:\Hearthvale\Launcher`), as Dead Air does. It has been live there since 3.0.26. Every build writes `version.txt` (`3.0.<build>`).
- **Art:** Blender models only (22 Dec: "use blender models only dont use the tripo"), plus CC0 Poly Haven scans and textures (credited in the build's `ArtCredits.txt`).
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

## State of the game (22 Dec 2026, 3.0.96)

Claude built the foundation up to commit `66083fb` (20 Dec, 04:45). ChatGPT (Codex) carried on from there to 3.0.93. Claude built Chapter 12 on 22 Dec.

Codex's work was committed in one go on 22 Dec, so its history between 3.0.26 and 3.0.93 is only the version log below. PNG, JPG and FBX files and the three biggest `.asset` files are in **Git LFS** (`.gitattributes`): run `git lfs install` before cloning. Any new file over 50 MB needs a line there.

**Playable:** the Prologue and Chapters 1–12, in 11 levels under `Scenes/Levels/act1`.

| Level | Used for |
|---|---|
| `L_haldwick_867` | Prologue |
| `L_steading_871`, `L_stream_875`, `L_first_raid_farmstead`, `L_longship_875` | Sword lesson, shield wall, farm raid, ship at night |
| `L_sigtrygg_steading` | Ch 1, and winter free roam |
| `L_st_cuthred` | Ch 2 |
| `L_spring_883` | Ch 3, and spring free roam |
| `L_jorvik_883` | Ch 4 |
| `L_ashby_883` | Ch 5 |
| `L_cyneburh_883` | Ch 6–12 (the Fens and Swanholm too) |

**Not built:** Ch 13 "The Whitestone Hill", Ch 14 "The Road North", Ch 15 "The Siege of Haldwick", Ch 16 "Blood Price", and the Epilogue with its endings. Ch 12 ends in free roam at Hartsey after the thaw (`dlg_ch12_camp`), so Ch 13 starts from there. Designs: `design/act3-missions.md` sections 5–6 and `design/act4-missions-and-endings.md`.

**Where things are** (`unity/Assets/_Wolf/`)
- Story: `Content/Saga/act1/*.saga` (the source; every chapter, despite the folder's name) and `cutscene_stubs.json`.
- Levels are made by builders in `Code/Editor/Level` (`HaldwickBuilder`, `YuleBuilder`, `JorvikBuilder`, `AshbyBuilder`, `CourtBuilder`, and `LevelDetail.*` for scenery). Change the builder, then rebuild the scene; don't edit scenes by hand.
- **Chapter 12, "Sigtrygg's Truth"** (`ch12.saga`; `Cyneburh.Swanholm.cs` for staging and cameras, `LevelDetail.Swanholm.cs` for the isle, `SomersetRaid.cs` for the fight): Beornoth's arrow opens the truce at the isle of Swanholm on Wide Mere (around x 800, z 400), reached by the ice or by the swan road. Sigtrygg tells the truth, and the player forgives him, rejects him, kills him or binds him. Hrolf's men then attack in two waves, with thin ice as a hazard (`Cyneburh.ThinIce`); Sigtrygg fights beside you if he was forgiven or cut free. Kin moves by +30, −10, −60 or −40 for the four choices, and by a few points for smaller answers. The choice is stored for Acts 3 and 4.
- Chapter logic: `Code/Gameplay/World` (`Yule`, `WinterRoads`, `SpringStory`, `Cyneburh.*`) and `Code/Gameplay/Combat` (`AshbyRidge.*`, `ShieldWall`, `SwordLesson`, `Director/*`).
- Characters: `UlfrPose` (all body motion is procedural: no animation clips), `FingerRig`, `CastModels`, `Wardrobe`, `BackgroundBake`. The user wants **Blender models only, no Tripo**.
- Voices: `DialogueVoice`. Recordings are in `Audio/Resources/Haldwick` (Prologue only, ElevenLabs). Every later chapter is spoken by offline Windows speech (`WolfSpeech`, source in `Tools/Speech`). It drops bracketed text and fixes St, Jorvik, jarl and hm.
- **Models remade by Claude, 22 Dec** (`viking-game/Tools/Art/remake`, run headless in Blender 5.2; each script's header says how; `before.py` and `studio.py` take the before-and-after pictures):
  - The horse (`horse_*.py`): `Kolfaxi.fbx`, `KolfaxiHair.obj`, `KolfaxiBridle.obj`, `Kolfaxi*` maps. Its eyes are part of the body.
  - The hound and the Selwood wolves (`hound*.py`): `HwitaRest.fbx`, `WolfStand.fbx` and their maps. The coat is layered cards with alpha clip. The wolf runs by blending its `Gather` and `Reach` keys (`Cyneburh.Errand.cs`, `Prowl`).
  - Eydis (`eydis*.py`; importer `EydisRemake.cs`, kept out of the project: copy it into `Code/Editor/Level`, set `WOLF_CAST` to the folder with `Eydis.body`, run `EydisRemake.Run`, then take it out again). Her first 38,822 vertices must stay as they are: the winter fur is laid on them.
  - The scripts write to a temp folder (`OUT` near the top of `horse_lib.py`, `hound.py` and `eydis_io.py`): point it somewhere lasting before a rerun. `eydis_pack.py` also needs her painting from before the remake, and says how to get it from git.
  - Research on making good models: `design/blender-research-*.md`.
  - `*_Finish.png` maps in `Art/Field` hold occlusion in green and smoothness in alpha.
  - `SurfaceRelief.Apply` must run after a new material is made, but it also changes about 22 other materials (villagers' cloth, a flame): put those back with git.
  - Rebuilding `YuleBuilder` or `AshbyBuilder` moves scattered trees and changes the order of some people, and `BackgroundWardrobe` then fails. Rebuild them only with a plan to bake those people again; `CourtBuilder` is safe.
- Codex's Blender scripts and `.blend` files are outside the repo: `C:\Users\conne\Documents\Codex\2026-12-20\wolf-of-two-bloods\` (`work\Cast92`, `work\Fibre93`, `work\Portrait91`, `work\Forge90`, `outputs\*.blend`). Every local build, preview and report is in its `outputs`.

### The evening of 22 Dec: menu, ship, sky, grass, snow, UI, motion
All after 3.0.94; released as 3.0.95. Paths are under `unity/Assets/_Wolf/`.
- **Main menu:** a live scene, the Sea-Wolf under sail with Ulfr aboard (`Scenes/Frontend/S_frontend`, built by `Code/Editor/Menu/FrontendBuilder` and `TitleSea.cs`; run by `Code/Gameplay/Cinematics/TitleVoyage.cs`). `OpenSea.cs` works out nine deep-water waves the same way as the shader (`Art/Title`), `ShipFloat.cs` floats the hull on them (buoyancy, slam, roll), and a wave that breaks on the hull throws spray and plays a crash. The camera takes its own shots of the voyage. The sea sounds are synthesised, because ElevenLabs' sound generator kept failing on its side.
- **The longship:** remade in Blender (`Tools/Art/remake/ship_*.py`), in every level. `Wolf.EditorTools.ShipRefit.Batch` puts it into scenes that are already built.
- **Never change the order of objects in a built scene.** A person's face is chosen from the scene path and the sibling numbers of their parents (`UlfrPose.SceneSlot`). Add components to existing objects, or add new roots at the end.
- **Sky:** `Art/Steading/NorthSky.hlsl` and `NorthernSky.shader`: lit clouds, sun disc where the real light is, stars, moon. Rivers (`Current.shader`) reflect the same sky.
- **Grass:** `Art/Steading/Meadow.shader` makes every blade on the graphics card, in three rings of falling density; `Code/Gameplay/World/Meadow.cs` picks the tiles; people push it aside. Where it grows is baked by `Wolf.EditorTools.MeadowBaker.Batch` (menu "Wolf/Art/Sow every meadow") into `Art/Steading/Meadows`: run it again after a level's ground changes. The View distance setting thins it.
- **Snow:** `Art/Field/SnowLie.hlsl` (drifts, crust, crystals), used by `Snow.shader` and by the edge of the thawing road (`Thaw.shader`). `FieldArt.Snowfall` puts it on the snow materials.
- **UI:** every screen restyled in UI Toolkit (`UI/Shared/Art` has the frames, knotwork and icons; `UI/Theme/Controls.uss` the controls).
- **Body motion:** `UlfrPose.Motion.cs` and `Spring.cs`: planted feet, stride by speed, weight shifts, gestures that follow speech, falls. `PoseReelTests` photographs every motion when `WOLF_POSE_REEL` names a folder.
- **Pictures without playing:** `ShipLook.cs` (menu methods `Sky`, `Meadows`, `Views`), and any test run with `WOLF_COURT_SHOTS` set to a folder.
- **Working copies:** helpers work in `A:\WolfCopies\w1`, `w2` and `w3` (whole Unity projects, refreshed from here with robocopy); player builds are in `A:\WolfBuilds`.

**Tests:** 22 Dec, 21:35, at commit `8576ec9`: 326 of 326 in the editor; 150 of 154 in play, none failed, four skipped (they only take pictures, when asked). The last round after it (oath-ring banners, snow drifts), 21:48: the same counts, none failed. `NoSceneWaitsForSilentThoughts` finds scenes that wait for narration lines that no longer play; three did (Hrolf's axe, Eydis's lean on the beach, the Ashby scout) and are fixed. Frame times of the final state, measured on this PC at 2560x1440 in a developer build, standing at each level's start and looking four ways: medians 3.5 to 5.2 ms, worst 95th percentile 5.7 ms, slowest at Ashby and the king's town. 3.6 ms looks like a frame-rate cap, so the quick levels may be quicker than that. Fights and films were not measured. `CourtCameraClearance` covers every court cutscene shot, `SwanholmTruce` plays all four endings of Chapter 12. For 3.0.93 only targeted tests were run: two failed at first (`BackgroundWardrobe`, `DetailedMapsLoadTheirArt`) and both passed on the rerun. Nobody has recorded a full manual playthrough.

**Releasing to Box Hub** (only when the user says so):
1. Build: `PlayerBuild.BuildBatch -buildout A:\WolfBuilds\Wolf-N -buildnumber N` through the gate. Never ship a `-wolfdev` build.
2. Move the `..._BackUpThisFolder_ButDontShipItWithYourGame` folder out, copy `ArtCredits.txt` and `Field-guide.txt` in from the live folder (`%LOCALAPPDATA%\HearthvaleLauncher\Games\WolfOfTwoBloods`) and set the version in the guide's first line.
3. Start the game in a window for half a minute and read its log.
4. `A:\WolfBuilds\publish.ps1 -N <new> -From <live> -Notes '...' -Check`, then again without `-Check`. It makes the manifest, keeps the live version as `WolfOfTwoBloods.rollback<N>` and swaps the new one in; the running Box Hub shares it with all friends.

**The later evening** (also in 3.0.95):
- **Passes over built levels.** The scenes are no longer only what the builders make: these editor batches refit them, each safe to run again. After rebuilding a level, run them in this order (`-quit -executeMethod Wolf.EditorTools.<name>`):
  1. `MeadowBaker.Batch`: where grass and bare earth lie. `MeadowBaker.Soil` redoes only the earth materials.
  2. `TownRefit.Batch`: the king's town at Cyneburh: houses, great hall, church, walls, furniture (Blender kits in `Art/Town`, scripts in `Tools/Art/remake/town`).
  3. `CampRefit.Willow`, then `CampRefit.Fen`: campfires, the willow, sacks; the fen's fires, wood stacks and bells, Swanholm's log seats, the baptism altar, the suppers and candles, Osric's board game, the drinking horn, jug and cup, the wolf banners at the besieged hall and the oath ring, and the melting snow in the ring. The snow's old blobs are read only once: to shape the drifts anew, first restore `Hazel rods.asset` from commit `8576ec9`.
  4. `HallRefit.Batch`: Haldwick, Sigtrygg's hall (winter and spring), the 871 steading, the raided farm and St Cuthred (kits in `Art/Halls`, scripts in `Tools/Art/remake/halls`). `WOLF_HALL_LEVELS=haldwick,spring` limits it.
  5. `VfxRefit.Batch`: every flame, smoke and spark (`Resources/Fx`). After anything that adds a fire.
  6. `PuddleRefit.Batch`: standing water in the ruts and yards, which mirrors the sky and what stands near it.
  7. `SolidRefit.Batch`, always last, because the tables are made anew by 2 and 4: tables, casks, looms and hearths get box colliders named "Solid", and the snow and rain learn which roofs they must not fall under (`Roofs.cs`, `Drift.shader`; at most 16 roofs for each snowfall or shower). It leaves open anything a person already stands in or a story zone covers, and names it in its log ("left open").
  - `ReedRefit` and `ShipRefit` do the same for reeds and ships. `CampRefit.Standards` only sets the embroidery on the banner materials.
- **`KirtleBake.Batch` after any new body.** It gives the 13 full bodies and the fur mantle their cloth bones (`Code/Gameplay/Player/Kirtle.cs`: skirts swing, lift off the thighs and settle; the mantle lifts at a jolt). Without it the cloth quietly goes back to moving with the legs.
- **People:** `Art/People` has the skin, hair and eye shaders (`Wolf/Person`, `Wolf/Hair`, `Eye.shader`). `PeopleBaker` bakes the background people. Eyes move first and the head follows; blinks vary.
- **Films:** `FocusPuller` holds the lens on the speaking face, and leaves that would hide a shot dissolve. A test (`CourtCameraClearance`) keeps every court shot clear.
- **Trees:** `Wolf/Tree`, imported by `TreeImport` from `Tools/Art/remake/trees`.
- **Earth and rivers:** `Wolf/Earth` takes each field's own soil map (`Art/Steading/Meadows/*_earth`), so mud meets turf softly. `Current.shader` has clearer foam and is dark at night.
- **Banners:** the wolf is stitched thread by thread in `StandardCloth.shader` (`_Stitch`; `Tools/Art/remake/standard.py`, `standard_mesh.py`).
- **Menu sea:** heavier waves, and the ship drifts and works in them (`TitleVoyage`).
- **Re-exporting an FBX from Blender** needs `apply_scale_options='FBX_SCALE_UNITS'` and the same first-use order of materials, or Unity shrinks it or swaps its colours.
- **Frame times:** a `-wolfdev` build started with `-wolfframes <folder>` (`FrameTour`) visits every level and logs its frame times.

### After 3.0.95 (22 Dec, from 22:05; released as 3.0.96)
- **Furniture and fires are solid** in every level that has them (`SolidRefit`, above). The low kerbs of the long hearths used to be stepped over, straight through the fire. `TablesAndHearthsStopTheWalker` walks into the king's table and hearth.
- **No snow or rain under a roof** where the weather falls over open halls and sheds. The flakes that follow the camera (`Fx.Snowfall`) take the same roof list from the snow they thicken. `NoSnowFallsUnderARoof` checks it on a real particle cloud. If a copy of the project still shows flakes indoors, reimport `Drift.shader`: one copy went on using an old compiled version.
- **The whole story in one sitting:** `WholeStoryTests` starts a new game and goes on to the free roam after Chapter 12, twice: once with every first answer and first outcome, once with every last one. It answers, wins or loses, and moves to each goal by itself; it does not fight, ride or walk the way there, so it proves that the story never gets stuck, not that it plays well. Nobody has played it through by hand yet.
- **Coats already move like cloth** (`Code/Gameplay/Player/Drape.cs`, live since 3.0.95): tunics, noble coats, cloaks, dresses and habits hang from two panels at the hips, on springs. `PoseReelTests` now films them (`WOLF_POSE_ONLY=50_`).
- **Tests of this state,** 22 Dec, 22:53: 326 of 326 in the editor; 154 of 158 in play, none failed, four skipped (they only take pictures, when asked). The play tests were split over this folder and two identical copies (`w1`, `w2`), which takes about 6 minutes instead of 11.
- **Frame times** with the solid furniture, measured as before (2560x1440, developer build, each level's start, four ways): medians 3.5 to 5.3 ms, worst 95th percentile 6.9 ms (Sigtrygg's steading).
- The guard struck down in the king's hall (Chapter 10) no longer falls with his face in the hearth.

### What the user reported on 21 Dec (against 3.0.88)
"In code" means the fix was found in the source or Codex's tests; it has not been confirmed by playing.

| Report | State |
|---|---|
| Shift drains stamina but he doesn't run; stamina not draining | In code, tested (3.0.89, 3.0.91) |
| Camera goes through walls indoors; jumps back at the well | In code, tested (3.0.89, 3.0.91) |
| Farm and longhouse defenders glitch after the first kill | In code, tested (3.0.89) |
| J in Jorvik and jarl, "St", "hm", brackets read aloud | In code (`DialogueVoice.Spoken`) |
| Sword and shield in hand in the great hall; no high seat | In code (`UlfrPose` stows them; `YuleBuilder` "High seat") |
| Archive on the side of the building | Door moved to face the courtyard, tested (3.0.89) |
| Time skips show nothing | Date cards added (3.0.91) |
| Remove all narration | Done (3.0.91) |
| Voices in Old English and Old Norse | **Partly:** short phrases, Prologue recordings only |
| Good voices past the Prologue | **Open:** Ch 1–12 still use Windows speech |
| Cinematics look like freeze frames, or he just stands there | **Check by playing** |
| Unnatural hands when talking; unnatural crouch | **Check by playing** |
| Teleported outside before Hwita's trail; blocked door looks open | **Check by playing** |
| Same ship in the background when sailing; beaches look alike | **Check by playing** |

## Version log
| Version | Released | What changed |
|---|---|---|
| 3.0.26 | 20 Dec | Haldwick's fall, 871 sword lesson, 875 shield wall and farm raid, the ship at night, Ch 1, winter free roam with map and waypoints, start of Ch 2 |
| 3.0.27 | 20 Dec | Ch 2, the monastery raid |
| 3.0.28 | 20 Dec | Ch 3, spring free roam |
| 3.0.29 | 20 Dec | Ch 4, Jorvik |
| 3.0.77 | 20 Dec | Ch 5; health and stamina lines; remodelled cast; detail passes on every map (30–76 were local builds) |
| 3.0.79 | 20 Dec | New opening, spoken dialogue by distance, finger rigs, parry, dodge, sprint, blood, choice of monitor |
| 3.0.80 | 20 Dec | Mouse locked to the game |
| 3.0.81 | 21 Dec | Ch 6; new water |
| 3.0.82 | 21 Dec | Ch 7; companions remember choices |
| 3.0.86 | 21 Dec | Ch 8–11 and their side quests (83–85 were local) |
| 3.0.88 | 21 Dec | Journal, fast travel, chapter replay, quicksave, lock-on, photo mode; opening remade with ElevenLabs voices |
| 3.0.89 | 21 Dec | Fixes for the user's report; the rest of the Prologue recorded |
| 3.0.90 | 21 Dec | Blender texture pass on 363 materials; last placeholders replaced |
| 3.0.91 | 22 Dec | Hair strands, faces that blink and speak, date cards, narration removed, menus redone |
| 3.0.92 | 22 Dec | All 29 base characters remodelled in Blender |
| 3.0.93 | 22 Dec | 346 background character shapes, woven clothing, fur coats of real strands |
| 3.0.94 | 22 Dec | Ch 12; the horse, hound, wolves and Eydis remade in Blender; three stuck scenes fixed |
| 3.0.95 | 22 Dec | The live sea menu; the king's town, halls and farms rebuilt; new trees, fire, puddles, snow and banners; moving cloth and fur, livelier eyes; modelled cutscene props |
| 3.0.96 | 22 Dec | Solid furniture, hearths and campfires; no snow or rain under roofs; a guard in Chapter 10 falls clear of the fire |

## Next steps
1. Keep committing as you go: nothing should live only on this PC again.
2. Play from the start and settle the "check by playing" rows above.
3. Record Ch 1–12 with ElevenLabs. That is about 2,480 lines and 206,000 characters; on 22 Dec the plan had 5,668 characters left of 131,000 a month (it refills on 17 Jan 2027).
4. Build Ch 13–16 and the Epilogue.
5. Commit messages end with the Co-Authored-By trailer. Don't open a PR unless the user asks.
