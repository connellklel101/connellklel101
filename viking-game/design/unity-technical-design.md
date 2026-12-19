# The Wolf of Two Bloods: Unity Technical Design

**Status:** technical design, version 2 (Unity planning; revised after the technical review: changes marked "review change T<nn>"). **Owner:** engineering.
**Covers:** the engine version and the Unity 7 upgrade path, packages, the dialogue tool, the code
architecture, the data model and save format, every gameplay system the mission documents name,
the port of the browser prototype, testing (including the auto-play story bot), performance
budgets, the placeholder-art pipeline, and risks.

**Binding sources.** Names, ids, flags and ending rules come from [`story-bible.md`](story-bible.md).
Minutes and the measurement rules come from [`playtime-budget.md`](playtime-budget.md). The system
names (`DialogueRunner`, `CombatDirector`, `ShieldWallDirector`, `RouteDef` and so on) are the ones
the mission documents already use ([`act1-missions.md`](act1-missions.md) section 2.2,
[`act2-missions.md`](act2-missions.md) section 13, [`act3-missions.md`](act3-missions.md) section 11,
[`act4-missions-and-endings.md`](act4-missions-and-endings.md) section 12,
[`side-content.md`](side-content.md) section 15). This document gives each of them a home, a class
list and a data format. Where a mission document and this document disagree on a technical detail,
this document wins; where they disagree on story, design or minutes, they win.

**Unity skill references read for this document** (they are more current than general Unity
knowledge for Unity 6, and this document follows them where they apply):

| Skill reference | File(s) read | What it decided here |
|---|---|---|
| `new-unity-project` | `new-unity-project.md`, `references/packages-and-identity.md`, `references/visual-baseline.md` | creation flow, URP template, "Built-in deprecated from 6.5 and removed in 6.7", `PROJECT_UPGRADE_REQUIRED` when moving to 6.7+, terms gate, visual baseline items |
| `unity-package-management` | `unity-package-management.md`, `references/select-packages.md` | packages are added with `unity command package add` (never by hand-editing `manifest.json`); RPG package set |
| `craft-game-floors` | `craft-game-floors.md`, `references/camera-rigs.md`, `references/character-motion.md`, `references/game-feel.md`, `references/placeholder-assets.md`, plus the floor index | Cinemachine 3.x only, Deoccluder off indoors, impulse for shake, one hit-stop manager, "primitive but proud" placeholders, no Default-Material anywhere |
| `initialize-ai-navigation` | `initialize-ai-navigation.md`, `references/navigation-system.md` | AI Navigation 2.x components, `NavMeshLink` not `OffMeshLink`, carving rules, kinematic Rigidbody on agents, validation checks |
| `ui` | `ui.md` | framework routing (UI Toolkit chosen, see 5.15) |
| `ui-uitk` | `ui-uitk.md`, `references/ui-runtime-binding.md` | UXML/USS rules (no inline styles, no `gap`, no `z-index`), `PanelSettings` required, `[CreateProperty]` binding, TextCore `FontAsset` not TMP |
| `localize-unity-project` | `localize-unity-project.md`, `references/api-notes.md` | String/Asset Table collections, `LocalizationSettings.SelectedLocale` only, no `Resources/` assets in tables, the table completeness check |
| `urp-postprocessing` | `urp-postprocessing.md` | Volume framework, `overrideState`, `volume.profile` vs `sharedProfile`, camera `renderPostProcessing`, HDR |
| `audio-setup-mixers` | `audio-setup-mixers.md` | mixer groups cannot be created by script: they are made once by hand, then routing is scripted |
| `build-gtk` | `build-gtk.md`, `references/state-machine-api.md` | Graph Toolkit is editor-only and its API moved a lot between 6000.4, 6.6 and 6.7, so it is **not used** (review change T14: the Saga viewer is a generated Graphviz/Mermaid file instead, 5.21); runtime assets via `ScriptedImporter` still apply to the Saga importer |
| `unity-cli` | `unity-cli.md`, `references/build-run-test.md`, `references/version-control.md`, `references/projects-templates.md` (create, open, upgrade, audit), `references/exit-codes.md` | `projects create --no-cloud` and what the default scaffolding installs, `projects upgrade --no-cloud` into 6.7+ (`CLOUD_CHOICE_REQUIRED` otherwise), `unity test` refusing a project open in an Editor (exit 6), `unity build --profile` name lookup in `Assets/Settings/Build Profiles`, `projects audit` (opens Project Auditor, does not run it), exit codes 0 / 6 / 8 / 14 / 15, one `MonoBehaviour` per file |
| `unity-pipeline` | `unity-pipeline.md` (first section) | the `com.unity.pipeline` package for driving the Editor from the command line in development |

---

## The answer in one table

| Decision | Choice | Section |
|---|---|---|
| Engine | **Unity 6.7** (`6000.7.1f1`, the newest 6.x installed on the development PC), URP, Forward+ renderer, Render Graph only | 1 |
| Platforms | Windows x64 first, macOS (Apple silicon and Intel) second; keyboard and mouse plus gamepad | 1.3 |
| Unity 7 | no Built-in pipeline, no legacy Input Manager, no Cinemachine 2.x, no legacy render passes, no internal or reflected Unity APIs, domain-reload-off safe code; a monthly upgrade rehearsal on a copy | 1.4–1.5 |
| Dialogue tool | **custom "Saga Script"**: a small text format that the prototype's scene DSL converts into one-to-one, imported into ScriptableObjects and run by a pure C# interpreter. Yarn Spinner is the fallback; Ink is rejected | 2.4, 7 |
| Code shape | **8 assembly definitions** (review change T14); one pure C# assembly, `Wolf.Rules`, holding the story core, the rules maths and the XP curve with no `UnityEngine` reference (so the story bot runs fast and headless, in Unity and in the cloud as a netstandard2.1 library); a small service registry; a typed event bus; a game-mode stack that drives input, camera, music and telemetry from one place | 3 |
| Scenes | `Boot` + `Core` (always loaded) + one base level scene `L_<place id>` + additive state, route and dressing scenes + streamed cells for the two large hubs, all loaded through Addressables | 3.7 |
| Data | ScriptableObjects for every definition (characters, factions, items, skills, quests, encounters, cutscenes, routes, endings); generated `Flags.cs` and `Ids.cs`; one condition-and-effect language shared by every asset | 4 |
| Saves | versioned JSON, atomic writes, checkpoint snapshots (an effect is never applied twice), playtime per chapter and per type inside the save | 4.5 |
| UI | UI Toolkit for all menus and the HUD; world-space prompts drawn by UI Toolkit | 5.15 |
| Prototype port | a Node export script (already proven on the real content: 184 scenes, 5,849 nodes) writes JSON; a converter writes `.saga` files; an importer builds the assets | 6 |
| Tests | EditMode unit tests on the pure story core, PlayMode smoke and feel tests, content validators that fail the build, and a **story bot** that plays the whole story graph thousands of times with random and goal-seeking choices, plus 8 authored ending scripts, an interval analysis and a bounded search over the key choices, so that all 8 ending results are shown reachable and no path dead-ends (8.4.7 lists what the bot can and cannot see) | 8 |
| Performance | 60 fps at 1080p High on a mid-range PC (RTX 3060 / RX 6600 class, 6-core CPU, 16 GB); 30 fps Low on the minimum PC | 8.7 |
| Art swap | gameplay prefabs never contain meshes; each character, prop and level module has a `VisualDef` holding a placeholder and a final `AssetReference`, and one global `VisualTier` switch picks which loads, so any one asset can switch from placeholder to final with no code or scene change | 9 |

This document adds **no gameplay minutes** and moves none. The totals stay as in
`playtime-budget.md`: **482** minutes critical path, **about 757** typical, **900–941** completionist (budget section 5, after audit pass 2). What
this document does for the minutes is make them measurable (5.20), protect them from padding the
engine can cause (loading, unskippable waits, lost progress: 5.19, 8.7) and let a bot estimate
them for every path before anyone plays (8.4.6).

---

## Contents

1. [Engine version, platforms and the Unity 7 upgrade path](#1-engine-version-platforms-and-the-unity-7-upgrade-path)
2. [Packages and the dialogue tool](#2-packages-and-the-dialogue-tool)
3. [Architecture](#3-architecture)
4. [Data model and saves](#4-data-model-and-saves)
5. [Systems](#5-systems)
6. [Porting the browser prototype](#6-porting-the-browser-prototype)
7. [The Saga Script format](#7-the-saga-script-format)
8. [Testing, validation and performance](#8-testing-validation-and-performance)
9. [Placeholder art and how real art swaps in](#9-placeholder-art-and-how-real-art-swaps-in)
10. [Build order for the systems](#10-build-order-for-the-systems)
11. [Risks and mitigations](#11-risks-and-mitigations)
12. [Changes to the source documents](#12-changes-to-the-source-documents)
13. [Open questions](#13-open-questions)
14. [New flags](#14-new-flags)

---

## 1. Engine version, platforms and the Unity 7 upgrade path

### 1.1 Version

| Item | Decision | Why |
|---|---|---|
| Editor | **Unity 6.7, `6000.7.1f1`** (or the newest 6.7 patch on the day the project is created) | It is the newest Unity 6 release on the development PC (`HANDOFF.md`). 6.7 is the first stream where the Built-in render pipeline is gone, so a project born on 6.7 cannot pick up Built-in habits by accident, and it is the 6.x stream closest to Unity 7. (An earlier draft also cited Graph Toolkit's State Machine API; Graph Toolkit is no longer used, review change T14, so that reason is dropped.) |
| Render pipeline | **URP**, created from the URP 3D template (`unity projects create … --template 3d`) | The skill references: `--template 3d` resolves to the URP template; Built-in is deprecated from 6.5 and removed in 6.7. HDRP is overkill for placeholder art and harder to move. |
| Renderer | **Forward+** | Many small lights (torches, hearths, burning halls) with no per-object light limit. Act III's notes already assume it. |
| Rendering API for custom passes | **Render Graph only** (`ScriptableRenderPass.RecordRenderGraph`) | Unity 6 URP builds every frame with Render Graph. Old-style passes that only implement `Execute` are the most likely thing to break on the next major version. |
| Colour space | Linear, HDR on in the URP asset | Tonemapping and bloom need HDR (urp-postprocessing pre-flight). |
| Scripting | IL2CPP for release builds, Mono for day-to-day development builds; API compatibility .NET Standard 2.1 | IL2CPP is faster and the shipping default on desktop; Mono builds faster while iterating. |
| Enter Play Mode | **Domain reload and scene reload off** (Enter Play Mode Options) | Iteration speed; it also forces the code to reset its own static state, which keeps it ready for runtime changes in future Unity versions (1.4). |
| Long-term support | Re-check before Milestone 2 whether a newer 6.x patch or an LTS release is the right lock point (open question Q1). The project moves forward only through `unity projects upgrade` on a branch (1.5). | |

The Unity CLI on the development PC is signed in but its sign-in reads "stale" (`HANDOFF.md`).
Before the first create, run `unity auth status --format json` and `unity license status --format json`,
and ask the user before signing in again, before accepting the Unity Editor Software Terms
and before the first `unity open` (new-unity-project skill: these are human gates). **The user runs
`unity terms accept 6000.7.1f1` once, by hand, before the first create**; the same gate repeats for
every new Editor version the project touches, including each Unity 7 beta used in a rehearsal (1.5).
Because the project is created with `--no-cloud` (1.2), only an active licence is a prerequisite of
the create itself; a Unity sign-in is still needed for the licence and the Editor, not for a cloud
link.

### 1.2 Creating the project

Location: **`viking-game/unity/`** (the folder `HANDOFF.md` suggests). The steps follow the
new-unity-project skill's paved path, with this project's answers filled in:

| Step | Command or action | Notes |
|---|---|---|
| 0 | **Human gate:** the user runs `unity terms accept 6000.7.1f1` once | the CLI never accepts terms on the user's behalf |
| 1 | `unity projects create "WolfOfTwoBloods" --output-dir viking-game/unity --editor-version 6000.7.1f1 --template 3d --no-cloud --format json` | explicit version; URP 3D template; **`--no-cloud` is required**: without it, `projects create` links the project to Unity Cloud by default (even unattended), which needs a Unity sign-in and adds `com.unity.services.authentication`, Remote Config and Cloud Save plus `Assets/PlayerAuthentication/`, `Assets/LiveOps/` and `Assets/PlayerSave/`, against Q8 (no online services) and the offline single-player scope. Scripts and the nightly job also set `UNITY_NO_CLOUD=1` as a second guard (it covers `projects create` and `projects upgrade`). Read the result's `steps` list: `cloudLink` and `playerAuth` must read `skipped` / `NO_CLOUD` |
| 2 | Version control: the existing git repository; add Unity's `.gitignore` entries under `viking-game/unity/`, plus `Assets/_Wolf/Audio/VO_Generated/` (5.14); **Git LFS** for `*.fbx *.png *.tga *.psd *.wav *.ogg *.mp4 *.exr *.ttf *.otf` | the repo already exists; LFS keeps clones small once final art arrives. Generated VO is a build product and is never committed (5.14); raw downloaded animation FBX files stay outside the repository (9.7) |
| 3 | Check the create's `steps`: the default (non-`--bare`) scaffolding already installs **`com.unity.pipeline`**, **Cinemachine** and **Run In Background**. Run `unity pipeline install --project-path <path>` only if the `pipeline` step reports `failed` | the Pipeline package is needed by every `unity command` and `script eval` |
| 4 | `unity open <path>`; `unity status --until-ready` | the user is at the PC for the first open in case a dialog appears |
| 5 | Packages: verify and pin the two the create installed (2.1), then add every other package of 2.1 with `unity command package add <name>@<version>` (exact versions, recorded in 2.1 at M0) | never hand-edit `Packages/manifest.json` |
| 6 | Visual baseline (new-unity-project `visual-baseline.md`): global Volume, camera `renderPostProcessing = true`, highest quality tier for desktop, UI stack = UI Toolkit, URP Lit/Unlit materials only | checked by `script eval`, not screenshots |
| 7 | Asset Serialization: Force Text; Version Control mode: Visible Meta Files; Smart Merge (UnityYAMLMerge) set up with `unity vcs merge-setup` | scene and prefab merges |
| 8 | First commit (with every `.meta`) | restore point before any gameplay code |

### 1.3 Platforms and build targets

| Target | Priority | Build profile | Notes |
|---|---|---|---|
| Windows x64 (DirectX 12, DirectX 11 fallback) | first, every milestone | `Windows Dev` (Mono, development build, Pipeline runtime server on), `Windows Release` (IL2CPP) | the development PC is Windows; playtests run here |
| macOS, Apple silicon + Intel (Metal) | second, from Milestone 2 | `macOS Release` | built on a Mac; keep shaders and plugins Metal-safe from day one |
| Linux x64 (Vulkan) | optional, Steam Deck check after Milestone 3 | `Linux Release` | gamepad-only verification |
| Consoles, mobile, WebGL | not planned | — | the user ruled out a browser game; nothing in this design blocks a console port later |

Builds use Unity 6 **Build Profiles** and the CLI:
`unity build viking-game/unity/WolfOfTwoBloods --profile "Windows Release" --output Build/Win/WolfOfTwoBloods.exe`.
`unity build --profile <name>` looks a **name** up only in `Assets/Settings/Build Profiles/`, so the
profiles live there (`Assets/Settings/Build Profiles/Windows Dev.asset`, `Windows Release.asset`,
`macOS Release.asset`, `Linux Release.asset`), not under `Assets/_Wolf/Settings/` (3.1; review
change T15). A profile stored anywhere else must be passed as a path
(`--profile "Assets/…/WindowsRelease.asset"`). Unity's own process exit code does not decide the
result: the CLI reads the Editor log's build verdict and exits **6** on a failed build even when
Unity exited 0 (or when nothing was written to `--output`), so CI gates on the **CLI's** exit code
(0 success, 6 failed build, 14 timeout).

### 1.4 The Unity 7 upgrade path: what to avoid

Unity says Unity 6 projects upgrade to Unity 7 without rebuilding. That holds for projects that stay
on supported, public, current APIs. The rules below keep this project in that group. A content
validator (8.5) and a code check in CI enforce the ones that can be checked automatically.

| Avoid | Use instead | Checked by |
|---|---|---|
| Built-in render pipeline, `Standard` / `Unlit/Color` shaders, Post Processing Stack v2 (`PostProcessVolume`, `PostProcessLayer`) | URP; `Universal Render Pipeline/Lit` and `/Unlit` or Shader Graph; URP `Volume` overrides | material scan (no non-URP shader); package list check |
| Legacy Input Manager (`Input.GetAxis`, `Input.GetKey`); "Both" active input handling | Input System only (Active Input Handling = Input System Package) | code scan for `UnityEngine.Input.` |
| Cinemachine 2.x (`CinemachineVirtualCamera`, `CinemachineFreeLook`, `CinemachineCollider`) | Cinemachine 3.x (`CinemachineCamera`, `CinemachineOrbitalFollow`, `CinemachineDeoccluder`) | package version check |
| Render passes that only implement `Execute`, Compatibility Mode | Render Graph `RecordRenderGraph` | the `validate-urp-render-graph-renderer-feature` skill when a renderer feature is written |
| `OffMeshLink`, the old Navigation window bake, `NavMeshBuilder` editor bake | AI Navigation 2.x: `NavMeshSurface`, `NavMeshLink`, `NavMeshModifier(Volume)` | scene scan |
| `Resources/` folders and `Resources.Load` | Addressables (and direct serialized references) | folder scan (also a Localization pitfall: Addressables cannot load sub-assets from `Resources/`) |
| `FindObjectOfType`, `FindObjectsOfType`, `GameObject.Find`, `SendMessage` | serialized references, the service registry (3.4), `FindAnyObjectByType` / `FindObjectsByType` only in editor tools | code scan |
| `UnityEngine.Experimental.*`, `UnityEditor` internals, reflection into Unity types, Graph Toolkit (any of it: its API changed a lot between 6000.4, 6.6 and 6.7, so it is the editor module most likely to break on the Unity 7 upgrade) | public API only; no Graph Toolkit at all (the Saga viewer is a generated Graphviz/Mermaid file, 5.21) | code scan for namespaces (`Unity.GraphToolkit`) and `BindingFlags.NonPublic` on Unity types |
| uGUI for new screens, IMGUI (`OnGUI`) at runtime | UI Toolkit | scan for `OnGUI` in runtime assemblies |
| Static state that assumes a domain reload (`static` fields never reset) | reset in `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` | domain-reload-off Play Mode in every PlayMode test |
| `BinaryFormatter`, Mono-only behaviour, `System.Reflection.Emit` at runtime | JSON through Unity's own Newtonsoft package (`com.unity.nuget.newtonsoft-json`) for saves and the Saga intermediate (4.5); no code generation at runtime (IL2CPP cannot run it anyway) | code scan |
| Third-party packages that ship editor DLLs tied to one Unity version | source packages, or none; this design has **no third-party runtime dependencies** | package review |
| Several `MonoBehaviour` classes in one file | one `MonoBehaviour` per `.cs` file named after its class (unity-cli: a player build otherwise crashes with a misleading `level0` error) | code scan |
| Animator state machines that hold gameplay timing | timing in data (`AttackDef` windows, 5.3); the Animator only plays clips | design rule |

### 1.5 Upgrade rehearsal

Unity 7 is in beta (the PC has `7.0.0b2`; full release is planned for Q1 2027). The project is
**never** opened in a Unity 7 beta Editor in its working copy. Instead:

1. **Human gate, once per new Editor:** before the first rehearsal on any new 7.x beta, release
   candidate or release, the user installs it if needed and runs `unity terms accept <version>`.
   No script accepts terms.
2. Once a month, and on each new 7.x beta or release candidate, a **dedicated rehearsal worktree**
   of `main` is made (`unity vcs git worktree add ../wolf-u7`, or plain
   `git worktree add ../wolf-u7 main`). It has its own `Library/`, and **no Editor is open on it**:
   `unity projects upgrade` ends by opening the project and exits 6 ("already open in a running
   Editor") if an Editor already holds it. Then:
   `unity projects upgrade ../wolf-u7/viking-game/unity/WolfOfTwoBloods --to <7.x version> --no-cloud --yes --format json`.
   **`--no-cloud` is required**: into 6.7 or later, an unlinked project otherwise exits 2 with
   `CLOUD_CHOICE_REQUIRED` before anything is installed (`UNITY_NO_CLOUD=1` in the job's environment
   is the second guard). Check `data.cloud.outcome` reads `notLinked`.
3. In the upgraded worktree the job runs the EditMode tests, the PlayMode smoke tests, the story
   bot (short run) and a Windows build (8.6 commands, pointed at the worktree).
4. **Collecting the upgrade findings.** `unity projects audit --workflow upgrade` and
   `unity projects audit --workflow coreclr` only prepare Project Auditor and **open its window**
   on that page; they never run the analysis. So either the user opens the upgraded worktree once
   and clicks *Analyze* on both pages (about 10 minutes, at a session the user is present for), or
   a batch method `Wolf.Editor.UpgradeAudit.Run` (a `[CliCommand]`, run with
   `unity run --command`) calls the Project Auditor public API and writes the report to
   `<reports>/u7/<version>/projectauditor.json`. Until that method is proven on the installed
   Project Auditor version, the user-click route is the default.
5. **Upgrade log.** Each rehearsal appends one row to `viking-game/unity/UPGRADE_LOG.md`: date,
   source and target versions, the number of automatic **API Updater** changes the upgrade made
   (from the Editor log), the **CoreCLR blockers** from the `coreclr` page, the `upgrade` page's
   issue count by severity, test results (EditMode / PlayMode smoke / bot / build), and the
   `unity7` issues opened. Every failure becomes an issue tagged `unity7`. The worktree is then
   removed (`git worktree remove ../wolf-u7`).
6. When Unity 7 is released and the rehearsal is green for two months in a row, the move happens
   on a branch at a milestone boundary (never inside a milestone), with a full playtest of one act.

Moving between 6.x streams (for example 6.7 to a later 6.x patch or LTS) uses the same steps:
`unity open` refuses to move a project onto 6.7 or later and asks for
`unity projects upgrade <project> --to <version> --no-cloud --yes` (unity-cli projects reference),
again with no Editor open on the project and the terms of the new version accepted by the user.

---

## 2. Packages and the dialogue tool

### 2.1 Packages

Added with `unity command package add <name>@<version>` once the Editor is open
(unity-package-management skill), never by hand-editing `Packages/manifest.json`. **Every package is
pinned to an exact version** (review changes T01, T17): at M0 the version the Package Manager offers
for 6.7 on the day is the one added (so `manifest.json` and the committed `packages-lock.json`
hold exact versions) and is listed in `MILESTONES.md`, and a
version only moves in a deliberate upgrade commit. "Template" means the URP 3D template already
brings it; "**create**" means the default `projects create` scaffolding installed it (1.2 step 3):
those two are **verified and pinned**, not added again.

| Package id | Purpose in this game | Phase | Notes |
|---|---|---|---|
| `com.unity.render-pipelines.universal` | URP, Shader Graph, Volumes (post-processing), Decal Projectors (ice cracks, blood), GPU Resident Drawer (static props and formation soldiers, 5.5) | template | never add a second pipeline; GPU Resident Drawer is switched on in the URP asset (Forward+ is required, BatchRendererGroup variants kept: 5.5) |
| `com.unity.inputsystem` | all input: action maps per game mode, rebinding, gamepad and keyboard/mouse, device-change prompts | template | Active Input Handling = Input System only |
| `com.unity.ugui` | only for TextMesh Pro font tooling that some third-party tools expect; no runtime screens | template | TextMesh Pro lives inside it in Unity 6; never add `com.unity.textmeshpro` |
| `com.unity.test-framework` | EditMode and PlayMode tests; `unity test` | template | |
| `com.unity.cinemachine` (3.x) | every camera: exploration, combat lock-on, dialogue shots, shield-wall rail, cutscene shots, impulse shake | **create**; verify and pin | 3.x API only (camera-rigs reference); **pinned to an exact 3.1.x** with `unity command package add com.unity.cinemachine@<3.1.x>`; the Deoccluder evaluation of 5.2 runs at M0 |
| `com.unity.timeline` | cutscenes, in-level scripted moments, the epilogue montage | M1 | custom tracks in 5.8 |
| `com.unity.ai.navigation` (2.x) | NavMesh surfaces, agents, obstacles, links, modifiers | M1 | `NavMeshLink`, never `OffMeshLink` |
| `com.unity.animation.rigging` | head and eye look-at, shield-arm and weapon two-bone IK, aim at lock-on target, shield-wall hand placement | M1 | runtime rigs on the shared humanoid base (9.2) |
| `com.unity.addressables` | level scenes, streamed hub cells, character and prop visuals by art tier, VO and music per chapter, localisation tables | M1 | groups in 9.4 |
| `com.unity.localization` | UI strings from M1 (`ST_ui`, `ST_items`, `ST_codex`); Smart Strings for `{playerName}`; dialogue string tables and VO asset tables only once a second locale is approved (5.16) | M1 (UI, English only); dialogue tables later | 5.16 |
| `com.unity.splines` | Cinemachine dolly tracks, tailing routes (Ch 7), chase routes (Ch 5), punt channels, horse roads, shield-wall rail camera | M1 | Cinemachine 3 uses it for dollies |
| `com.unity.probuilder` | greybox level modules and placeholder props | M1 | kept for level blockout even after final art |
| `com.unity.nuget.newtonsoft-json` | JSON for saves, telemetry files and the Saga JSON intermediate (dictionaries, versioned fields, custom converters) | M1 | Unity-maintained package; used by the save and telemetry code in `Wolf.Core` and the editor tools; the `Wolf.Rules` assembly stays free of it |
| `com.unity.pipeline` | drive the Editor from the CLI (`unity command`, `script eval`, `run_tests` in an open Editor, 8.6); runtime server in development builds only | **create**; verify and pin | installed by the default create scaffolding (1.2 step 3); stripped from release builds by its own settings; check before shipping (Q7) |
| `com.unity.testtools.codecoverage` | coverage for `unity test --coverage` | M1, development | |
| `com.unity.memoryprofiler` | memory snapshots against the budget in 8.7 | M2, development | |
| `com.unity.performance.profile-analyzer` | frame-time comparison across builds | M2, development | |
| `com.unity.visualeffectgraph` | the burning hall (Ch 16), the Ch 10 burning burh and large fire volumes | M3, optional | particle systems (built in) are used until then; VFX Graph needs compute shaders, fine on the desktop targets |
| `com.unity.recorder` | playtest capture and trailer footage | M3, development | |

Also used, but **not packages**:

| Built-in module | Purpose |
|---|---|
| UI Toolkit (`com.unity.modules.uielements`) | all runtime UI and every editor tool window |
| ~~Graph Toolkit~~ | **not used** (review change T14). Its API changed a lot between 6000.4, 6.6 and 6.7, so it is likely to break on the Unity 7 upgrade. The Saga flow and mission-beat views are generated Graphviz (`.dot`) and Mermaid (`.md`) files written by the pure C# Saga compiler (5.21), which also runs in the cloud. **Never** add `com.unity.graphtoolkit` |
| Physics (PhysX), Audio, Animation, Particle System, Terrain | engine modules |
| Project Auditor (built into recent Unity 6 Editors, if present on 6.7) | static checks for code and settings, run before each milestone |

### 2.2 Packages considered and not used

| Package | Why not |
|---|---|
| Post Processing Stack v2 (`com.unity.postprocessing`) | Built-in pipeline only; URP has Volumes |
| `com.unity.behavior` (Unity Behavior, behaviour trees) | Combat AI needs frame-exact control of attack tokens, telegraph timing and parry windows, and must be unit-tested; a small code state machine with data tuning (5.4) is easier to test and has no package-version risk. Revisit for ambient NPC schedules if designers want a visual tool (Q5). |
| Netcode, Unity Gaming Services (Authentication, Cloud Save, Remote Config, Analytics) | single-player and offline; telemetry stays on disk and is opt-in (budget 7.1). The project is created with `--no-cloud` (1.2), so the create never adds Authentication, Remote Config or Cloud Save (Q8). A validator fails the build if any `com.unity.services.*` package or `Assets/PlayerAuthentication/`, `Assets/LiveOps/` or `Assets/PlayerSave/` appears. |
| Graph Toolkit (`com.unity.graphtoolkit` or the built-in module) | see 2.1: replaced by generated Graphviz/Mermaid files (T14) |
| Yarn Spinner, Ink, other dialogue assets | see 2.4 |
| Third-party tween, DI or async libraries | not needed: `Awaitable`, a 40-line `Ease` helper (game-feel reference) and the service registry cover it; fewer things to break on Unity 7 |
| HDRP | see 1.1 |

### 2.3 What each system uses

| System (mission documents' names) | Packages and modules |
|---|---|
| `PlayerController` / `TraversalController`, `RideController`, `PuntController`, `SkateController`, `RowingStation`, `PlayerAvatarService` | Input System, Physics (`CharacterController`), Animation Rigging, Cinemachine, Splines (roads, channels, the race course) |
| `CombatDirector`, `BossDirector`, `CompanionAI` | AI Navigation, Animation Rigging, Cinemachine (lock-on, impulse) |
| `ShieldWallDirector`, `BattleDirector`, `CrowdDirector`, `AllyEventDirector`, `FormationRenderer`, `CrowdFlowSpline` | AI Navigation (only the fighting agents near the player), GPU Resident Drawer and `Graphics.RenderMeshInstanced` (5.5), Shader Graph (formation sway), Splines (rail camera, fleeing crowds, Fens movers), Timeline (ally inserts) |
| `StealthDirector`, `TailController`, `TrackSystem`, `ScentSense` | AI Navigation, Splines (tail routes), `TimeOfDayService` and `WeatherService` (light, sight and hearing multipliers), `StealthLight` trigger volumes and one shadow raycast (visibility, 5.6), URP Decals (tracks) |
| `DialogueRunner`, `BarkSystem`, `TimelineDirector` (`CutscenePlayer`) | Timeline, Cinemachine, Localization, Addressables (VO) |
| `JournalService`, `InvestigationBoard`, `MiniGameHost`, `ParleyDuel`, `HubBoard`, UI | UI Toolkit, Localization (UI strings) |
| `HallFireController`, `TideClock`, `WorldClock` (`TimeOfDayService`, `WeatherService`) | AI Navigation (state NavMesh layers and carving volumes), URP Volumes, particle systems |
| `CheckpointService`, `PlaytimeTracker` | none beyond the engine |

### 2.4 The dialogue tool: decision

The game needs one tool for about **23,000 spoken words per path**, roughly **86,700 words of
prototype text already written** (Prologue and Act I, all branches, counted by the export script in
section 6), and several thousand lines of new Act II–IV text. It must handle faction effects,
typed conditions, timed and locked choices, the "Two Tongues" language tags, interrupting
encounters with result branches, hubs, voiced inner thoughts, barks, walk-and-talk, localisation,
VO, and a headless run by the story bot.

| Need | Custom Saga Script (ScriptableObjects + text format) | Yarn Spinner | Ink |
|---|---|---|---|
| Port of 5,849 prototype nodes | **one-to-one**: every prototype node type has a Saga statement (6.3); a converter writes it | node types map, but effects, conditions and mini-game branches become custom commands and untyped variables | conditions and effects become Ink logic; mini-game results need external functions; hubs become knots |
| Typed, validated effects and conditions (faction keys, clamps, bond/trust keys, item and flag registries) | **built in**: the importer compiles them against `Flags.cs` and the registries and fails the import on an unknown id | variables are untyped (`$kin`); a custom analyser would be needed to match the prototype validator | same as Yarn, harder: Ink variables are global script state |
| Encounter nodes with result branches (`win` / `lose` / `yield`, `success` / `partial` / `caught`) | first-class statement | command, then an `if` on a result variable | external function plus a divert |
| Localisation with stable line ids | line ids written into the file (`#ln:`) from day one; Unity Localization string tables per chapter are generated from them only once a second locale is approved (5.16) | line tags and a Unity Localization integration exist | no line ids by default; weakest of the three |
| Story bot runs headless, outside a scene, thousands of times | **yes**: the interpreter is in a pure C# assembly with no `UnityEngine` reference | yes (the Yarn VM is .NET), but the custom commands need fakes | yes, with fakes |
| Writer experience | text format close to the screenplay style the mission documents already use; plain-text editing (no editor grammar: review change T14 dropped the planned VS Code grammar) | best of the three (mature editor support) | very good |
| Dependency risk on Unity 7 | none (our code) | an external package to track | an external package to track |
| Engineering cost | about 5 engineer-weeks (parser and importer 2, runtime 1, converter 1, validator and tools 1) | about 3 weeks (integration, commands, analyser, converter) | about 4 weeks |

**Decision: build Saga Script.** The deciding reasons are the one-to-one port of the existing,
already-validated content, compile-time validation of every faction, flag and item id (the
prototype's strict validator is reused rule by rule), and a pure C# runtime that the story bot can
drive without Unity. The cost difference to Yarn Spinner is about two weeks.

**Fallback.** If the Saga parser is not working by the end of Milestone 1's second month, switch
to Yarn Spinner: the Saga JSON intermediate (6.2) maps to Yarn nodes mechanically, and the runtime
interfaces (`IDialogueRunner`, `IStoryState`) do not change.

**Viewing the flow.** The Saga compiler (pure C#, in `Wolf.Rules`) writes a Graphviz `.dot` file and
a Mermaid `.md` file per Saga file (sequences, choices, gotos, encounters with their results, flags
set and read) next to its other import products. They open in any viewer, are diffable in review and
are produced by the same code in the Editor and in the cloud container. No Graph Toolkit (review
change T14): it is editor-only, its API changed a lot between 6000.4, 6.6 and 6.7, and an editor
view is not worth an upgrade risk for one developer working with AI.

---

## 3. Architecture

### 3.1 Folder layout

All game files live under `Assets/_Wolf/` so they sort first and never mix with package samples.
Folders are by feature, not by file type. Each code folder is a **namespace** (`Wolf.Combat`,
`Wolf.Story` …); the folders compile into the **8 assemblies** of 3.2 (review change T14), shown in
the middle column.

```
viking-game/unity/WolfOfTwoBloods/
  Assets/
    Settings/
      Build Profiles/         Windows Dev, Windows Release, macOS Release, Linux Release
                              (here, not under _Wolf, so `unity build --profile <name>` finds them: 1.3)
    _Wolf/
      Code/
        Rules/                Wolf.Rules    (pure C#, no engine refs; namespaces below)
          Story/                            Wolf.Story: state, conditions, effects, Saga parser,
                                            compiler and runtime, endings, Name, Oath, factions
          Maths/                            Wolf.Rules: damage, stamina, wounds, wall meters,
                                            bluff, detection, prices, ParleyDuel, Witan favour
          Progression/                      Wolf.Progression.Rules: XP curve, level, skill points
          Bot/                              Wolf.Story.Bot: BotHost, policies, interval analysis,
                                            bounded search, ending scripts (8.4)
        Core/                 Wolf.Core     services, event bus, modes, ids, logging, RNG streams,
                                            Ease, Save (slots, JSON, migrations, CheckpointService),
                                            Telemetry (PlaytimeTracker), Audio (mixer, MusicDirector,
                                            VoicePlayer)
        Gameplay/             Wolf.Gameplay namespaces Wolf.Story.Unity (Saga assets, DialogueRunner,
                                            BarkSystem, JournalService), Wolf.Player, Wolf.Combat,
                                            Wolf.ShieldWall, Wolf.Stealth, Wolf.Investigation,
                                            Wolf.World, Wolf.Cinematics, Wolf.Progression,
                                            Wolf.DevTools (5.21; every file inside `#if WOLF_DEV`)
        AI/                   Wolf.AI       enemy brains, perception (sight, hearing, scent),
                                            tokens, companions, bosses
        UI/                   Wolf.UI       UI Toolkit screens, HUD controller, view-models
        Editor/               Wolf.Editor   importers, validators, generators, converters, menus,
                                            the upgrade audit command (1.5)
      Tests/
        EditMode/             Wolf.Tests.EditMode  pure rules, story bot, importers, validators, data
        PlayMode/             Wolf.Tests.PlayMode  scenes, feel, save/load
      Content/                data assets (ScriptableObjects), by kind
        Characters/  Factions/  Items/  Skills/  Quests/  Activities/  Encounters/
        Routes/  Endings/  Cutscenes/  Hubs/  Places/  Difficulty/  Audio/  Palettes/  Visuals/
        Saga/                 .saga source files (one per chapter, hub or side quest)
          act1/  act2/  act3/  act4/  epilogue/  barks/
        Registries/           FlagRegistry, ItemRegistry, CharacterRegistry … (generated)
      Scenes/
        Boot.unity  Core.unity  Frontend.unity
        Levels/<act>/L_<place id>.unity, L_<place id>_<state>.unity, cells/
        Sandboxes/            combat, stealth, shield-wall, traversal test arenas
      Art/
        Placeholder/          ProBuilder modules, primitive characters, palette materials
        Final/                (empty until real art; same sub-folders)
        Shared/               humanoid base, animation sets (processed .anim and prefabs only), VFX, decals
        Licences.csv          one row per FREE import (asset-list P5)
      Audio/                  Music/, SFX/, Ambience/
        VO_Generated/         gitignored: TTS output, a build product (5.14)
      UI/                     <Screen>/<Screen>.uxml, .uss, view-model .cs; Shared/ theme, icons,
                              PanelSettings, TextCore FontAssets
      Settings/               URP assets, renderer, Volume profiles, Input actions, Mixer,
                              Localization settings, Addressables settings
  Packages/
  ProjectSettings/
  Tools/                      outside Assets: saga-export (Node), telemetry-merge (C# console),
                              story-bot (net8 console host over the Wolf.Rules sources), tts
                              (VO render script, voice config), anim-import (download lists)
```

### 3.2 Assembly definitions

**Eight assemblies** (review change T14; an earlier draft had about 20). For one developer working
with AI, each extra asmdef is compile-graph upkeep with little benefit; the namespaces above keep
the code organised, and the rule that gameplay areas talk through `Wolf.Core` interfaces and the
event bus is enforced by a code-scan validator (8.5), not by assembly walls.

| Assembly | References | Engine | Notes |
|---|---|---|---|
| `Wolf.Rules` | — | **`noEngineReferences: true`** | everything that decides story and numbers: `StoryState`, conditions, effects, the Saga parser, compiler and runtime, `FactionService` maths, `EndingResolver`, `NameMeter`, damage and block resolution, stamina, Valour, wounds, attacker-token allocation, shield-wall meter maths, bluff and detection, prices, `ParleyDuel`, `WitanFavour`, **the XP and level curve** (moved here from progression so the bot can check it: review change T02), and the story bot. **Built as a netstandard2.1 library with `LangVersion` 9** (the C# version Unity 6 compiles), so the same sources compile in Unity and, unchanged, in the cloud container's `Tools/story-bot` console host |
| `Wolf.Core` | `Wolf.Rules` | yes | services, `EventBus`, `GameModeService`, ids, named RNG streams, logging, `Ease`, saves, telemetry, audio |
| `Wolf.Gameplay` | Core, Rules, Input System, Cinemachine, Animation Rigging, Splines, Timeline, AI Navigation, Addressables, Localization | yes | player, combat, shield-wall, stealth, investigation, world, cinematics, the Unity side of story (Saga assets, `DialogueRunner`, barks, journal), progression services, dev tools (`#if WOLF_DEV`, defined only in the `Windows Dev` profile and the Editor) |
| `Wolf.AI` | Core, Rules, Gameplay, AI Navigation | yes | enemy HFSM, perception, tokens plumbing, companions, bosses; gameplay reaches AI only through `Wolf.Core` interfaces (`IPerceptionSource`, `ICombatantBrain`) |
| `Wolf.UI` | Core, Rules, Gameplay, Localization | yes | screens, HUD controller, view-models |
| `Wolf.Editor` | everything, Editor only | editor | importers, validators, generators, converters, the Graphviz/Mermaid writer front-end, `UpgradeAudit` |
| `Wolf.Tests.EditMode` | Rules, Core, Gameplay, Editor | test | the pure rules and the story bot (these tests reference only `Wolf.Rules` and also run in the cloud), importers, validators |
| `Wolf.Tests.PlayMode` | as needed | test | scenes, feel, save and load |

`Wolf.Rules` must stay free of Unity types. It uses its own `IRandom` (seeded xorshift, one named
stream per use: 8.4.7), its own small JSON-free data types, and `System.Collections.Generic` only.
A validator (8.5) checks that the `Wolf.Rules` sources compile as netstandard2.1 with `LangVersion`
9 in the cloud before a merge.

### 3.3 Bootstrapping

| Piece | What it does |
|---|---|
| `Boot.unity` (build index 0) | one `GameBootstrap` object; shows nothing |
| `GameBootstrap` | creates and registers services in a fixed order (3.4), loads `Core.unity` additively, then `Frontend.unity` |
| `Core.unity` | stays loaded for the whole session: the player rig (hidden in menus), camera brain and rigs, UI documents, audio listener and mixer controller, event system, `PlaytimeTracker` |
| Play from any scene (editor) | a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]` hook checks whether `Boot` ran; if not (a designer pressed Play inside `L_jorvik`), it runs the bootstrap, loads `Core`, and starts the level from a **dev start profile** (`DevStartDef`: chapter, checkpoint, fixture save or preset state). This keeps "open a level and press Play" working for every designer |
| Static reset | every class with static state has a `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` reset method, because domain reload is off |

### 3.4 Services

A small **service registry** (`Services.Register<T>(instance)`, `Services.Get<T>()`), filled only by
`GameBootstrap` and by level-scope installers. No dependency-injection framework: the registry is
about 60 lines, it is explicit, and it has no package to upgrade. Pure C# classes take their
dependencies through constructors; `MonoBehaviour`s fetch them once in `Awake`.

| Service (interface) | Lifetime | Owns |
|---|---|---|
| `IStoryState` (`StoryState`) | session | flags, factions, Name, Oath, silver, bonds, trust, memories, items, codex, choices log (story bible 4 and 6) |
| `IFactionService` | session | tiers, change application and toasts, the muster snapshot (5.10) |
| `ISagaRunner` (`DialogueRunner` behind it) | session | running Saga sequences (5.7) |
| `IQuestService`, `IJournalService` | session | quests, codex, thoughts, map (5.9) |
| `ISaveService`, `ICheckpointService` | session | 4.5, 5.19 |
| `IGameModeService` | session | the mode stack (3.6) |
| `ISceneService` | session | loading and streaming (3.7) |
| `IInputService` | session | action maps per mode, rebinding, device prompts |
| `ICameraService` | session | active rig per mode; impulse; dialogue shots |
| `IAudioService`, `IMusicDirector`, `IVoicePlayer` | session | 5.14 |
| `ILocalizationService` | session | locale, subtitles language |
| `IProgressionService`, `IInventoryService` | session | 5.11 |
| `IDifficultyService` | session | the active `DifficultyDef` and assists (5.18) |
| `IHitStopService` | session | the one place that changes time for impacts (5.3) |
| `ITelemetryService` (`PlaytimeTracker`) | session | 5.20 |
| `ICombatDirector`, `IStealthDirector`, `IShieldWallDirector`, `IBattleDirector` | level | registered by the level's installer when an encounter starts |
| `IHubService`, `ICrowdDirector` | level | hub state, NPC schedules |
| `IMissionDirector` | level | the beats of the current chapter in this level (5.7.6) |

### 3.5 Event bus

A typed event bus (`EventBus<TEvent>.Raise(in TEvent e)`; subscribing returns an `IDisposable`).
Events are small `readonly struct`s, so raising one allocates nothing. Systems publish facts; the
UI, audio, telemetry and achievements listen. Direct calls are still used where one system clearly
commands another (the runner starting an encounter).

| Event | Raised by | Main listeners |
|---|---|---|
| `FlagChanged(id, old, new)` | `StoryState` | quests, barks, world state, UI |
| `FactionChanged(key, delta, value, oldTier, newTier)` | `FactionService` | toasts, barks, prices, telemetry |
| `NameChanged`, `OathChanged`, `BondChanged`, `TrustChanged`, `ItemChanged`, `SilverChanged` | `StoryState` | HUD, journal, toasts |
| `ChoiceMade(sequence, lineId, optionIndex, dwellSeconds)` | Saga runner | telemetry, choices log |
| `SequenceStarted/Ended(id)` | Saga runner | modes, camera, music |
| `ChapterStarted/Ended(id)` | mission director | save, telemetry, chapter card |
| `BeatStarted/Completed(id)` | mission director | telemetry (per-beat minutes), objectives UI |
| `EncounterStarted/Ended(id, kind, result)` | directors | music, telemetry, checkpoints |
| `CheckpointReached(id)` | `CheckpointService` | save, telemetry |
| `PlayerDied(cause, checkpoint)` | player health | death screen, telemetry |
| `ModeChanged(old, new)` | `GameModeService` | input, camera, music, telemetry |
| `NoiseEmitted(position, radius, source)` | player, props, combat | stealth perception |
| `AlertStateChanged(guard, state)` | stealth | music, HUD |
| `QuestUpdated(id, status, step)` | quests | journal, toasts |
| `SettingsChanged(section)` | settings | every system that reads a setting |
| `SceneReady(id)` | scene service | level installers |

### 3.6 Game modes

One `GameModeService` holds a **stack of modes**. Each mode decides the input map, the camera
rig, the music state and the telemetry type code, so these four can never disagree.

| Mode | Input map | Camera | Music state | Telemetry type (budget 7.1) |
|---|---|---|---|---|
| `Explore` | `Gameplay` | exploration rig | explore | E |
| `Ride`, `Punt`, `Skate` | `Ride`, `Boat`, `Skate` | follow rig for the mount | explore / travel | E |
| `Combat` (any fight, duel, boss) | `Gameplay` (combat actions on) | lock-on rig when locked, else exploration | combat / duel / boss | C |
| `Stealth` | `Gameplay` (crouch default) | exploration rig, closer | stealth layers by alert | S |
| `ShieldWall` | `ShieldWall` | rail rig behind the line | shield-wall drums | W |
| `Dialogue` | `Dialogue` | dialogue shot rig | scene's music, ducked | D |
| `Cutscene` | `Cutscene` (skip, advance) | Timeline-driven | Timeline-driven | K |
| `Investigation`, `MiniGame` | `Investigation` | inspect or board camera | investigation | I |
| `Menu` | `UI` | unchanged | paused, low-pass | E, tagged `menu` |
| `Loading` | none | unchanged | loading bed | **not counted** |

Modes stack: a bluff interrupt is `Dialogue` pushed on `Stealth`; when it pops, `Stealth` comes back
with its own camera and music. Telemetry always reports the top mode.

### 3.7 Scene management

**Kinds of scene** (names follow story bible section 3: `L_<place id>`).

| Kind | Naming | Example | Loaded |
|---|---|---|---|
| Boot, Core, Frontend | fixed | `Boot`, `Core`, `Frontend` | Boot and Core always; Frontend only in menus |
| Base level | `L_<place id>` | `L_haldwick`, `L_sigtrygg_steading`, `L_jorvik`, `L_cyneburh`, `L_fens` | one at a time (the "active" scene: lighting owner; it owns the NavMesh only where its walkable geometry never changes state: 5.4) |
| State, year or season dressing | `L_<place>_<state>` | `L_haldwick_867`, `L_haldwick_884`; `L_sigtrygg_steading_871`, `_875`, `_yule`, `_spring`; `L_cyneburh_summer`, `_autumn`, `_christmas`, `_burning`; `L_fens_frozen`, `_thaw` | additive, one per base at a time, swapped behind a chapter card or a fade; **a state scene owns the `NavMeshSurface` components (one per agent type) for any geometry that differs between states** (`L_fens_frozen` / `_thaw`, `L_cyneburh_burning`, the Ch 15 route layers), so swapping the state swaps the walkable world (5.4) |
| Mission add-on | `L_<place>_<mission>` | `L_ch09_lists`, `L_ch09_witan`, `L_swanholm`, the Ch 15 route scenes (one per `RouteDef`), `L_h884_finale` | additive, for one chapter or quest |
| Streamed cells | `L_<place>_cell_<x>_<y>` | `L_northumbria_road` (12 cells of 250 × 333 m, act4 section 12), `L_fens` islands | additive, loaded and unloaded by distance |
| Flashbacks and small missions | `L_<place>` | `L_pictish_fort`, `L_hagwood`, `L_selwood` | single base, or additive into a hub |
| Epilogue | `L_epi_<ending>` | six scenes; the uneasy variants reuse their parent | single |
| Sandboxes | `S_<system>` | `S_combat_arena`, `S_shieldwall`, `S_stealth_yard` | development only |

**Loading flow (chapter or hub change).**

1. `SceneService.LoadChapterAsync(chapterDef, entryPoint)` pushes `Loading` mode (telemetry stops),
   fades to the chapter card or a black frame (the card's text is readable for 2.5 s minimum).
2. Unloads the old base and its additive scenes, then calls `Resources.UnloadUnusedAssets` once and
   releases Addressables handles.
3. Loads the new base with `Addressables.LoadSceneAsync(key, LoadSceneMode.Additive)`, sets it
   active, then loads its state scene (from `HubStateService`) and mission add-ons.
4. Waits for `SceneReady` from each level installer (NavMesh surfaces enabled, spawners ready,
   VO for the chapter preloaded).
5. Places the player at the entry point or checkpoint, warms the camera rig, pops `Loading`.

**Streaming (the two big hubs).** A `CellStreamer` on `L_northumbria_road` and `L_fens` loads **by
grid index, not by distance** (review change T18): the **3 × 3 block** of cells around the player's
cell is always loaded, and a cell is unloaded only when it leaves the **5 × 5 block** around the
player's cell (hysteresis, so walking back and forth over a seam never reloads). *Why not a radius:*
with 250 × 333 m cells, a diagonal neighbour's centre is √(250² + 333²) ≈ 416 m away, so the earlier
300 m load radius dropped the four corner cells and caused pop-in when moving diagonally; a
distance rule would need load ≥ 450 m and unload ≥ 560 m, which loads the same cells less
predictably. Memory: at most 25 cells resident (5 × 5), normally 9–15. Riding at a canter (9 m/s,
budget 1.2) crosses a 250 m cell in about 28 s, and the next ring starts loading as soon as the
player enters a new cell, so a cell must load in under 28 s; the budget in 8.7 is 4 s. NavMesh:
each cell has one `NavMeshSurface` per agent type that walks there (5.4); `NavMeshLink`s join cell
edges; AI never paths beyond the loaded 3 × 3 block.

**No hidden loading walks.** Budget 7.3 counts "loading hidden behind slow walks of more than 20
seconds" as padding. The streaming radius above and the load budget make a hidden-load walk
unnecessary; level designers may not add corridors or squeezes to hide loads.

**Per-act scene list** (indicative, from the mission documents). [`world-and-hubs.md`](world-and-hubs.md)
(section 13) owns the final scene list, scene names and counts (84 scenes); where a name below differs
from it, that document wins. This document owns only the naming rule and the loading mechanics.

| Act | Base scenes | Additive and streamed |
|---|---|---|
| Prologue | `L_haldwick`, `L_sigtrygg_steading`, `L_first_raid_farmstead` | `L_haldwick_867`, `L_sigtrygg_steading_871`, `_875` |
| Act I | `L_sigtrygg_steading`, `L_sacred_grove`, `L_st_cuthreds`, `L_jorvik`, `L_ashby_ford`, `L_hagwood`, `L_wealdham`, `L_haldwick_cliffs`, `L_pictish_fort` | `_winter`, `_spring`, `L_jorvik_night` |
| Act II | `L_cyneburh`, `L_somerset_road`, `L_brueford`, `L_selwood`, `L_thornford` | `_summer`, `_autumn`, `_christmas`, `_burning`, `L_ch09_lists`, `L_ch09_witan` |
| Act III | `L_fens`, `L_whitestone_hill` | `L_fens_frozen`, `L_fens_thaw`, `L_swanholm`, `L_holm_island`, `L_danish_winter_camp`, `L_deep_fens` |
| Act IV | `L_northumbria_road`, `L_jorvik` + `L_jorvik_thingfield`, `L_haldwick` | `L_haldwick_884`; 12 road cells; route scenes; `L_h884_finale` |
| Epilogue | `L_epi_<ending>` × 6 | — |

### 3.8 Coding rules

- C# 9 features that Unity supports; nullable reference types on in `Wolf.Story` and `Wolf.Save`.
- Namespaces match assemblies (`Wolf.Combat`). One `MonoBehaviour` per file, named after its class.
- No allocations in our own `Update` paths during gameplay; the whole-frame target, which also
  covers UI Toolkit, Localization and Addressables, is **≤ 1 KB per frame in gameplay and no GC
  spike over 1 ms in a 10-minute soak, with incremental GC on** (8.7; review change T19). Pools for
  hit effects, decals, barks, projectiles.
- Async: Unity's `Awaitable` and `async` methods for loading; no coroutines in new code except
  for UI tweens (`Ease.Tween`).
- Time: gameplay uses scaled time; UI, menus, tweens and hit-stop recovery use unscaled time.
- Every tuning number lives in a ScriptableObject, never in code, so designers can tune it and the
  story bot can read it.
- Ids are strings at the edges (files, saves) and interned `Id` structs (an int index into the
  registry) inside the runtime.

---

## 4. Data model and saves

### 4.1 Definitions (ScriptableObjects)

Every definition is a ScriptableObject asset under `Content/`. Each has an `Id` field equal to its
story-bible id and an asset name `<prefix>_<id>`. Definitions never hold runtime state; runtime
state lives in `StoryState`, the save, or a level object.

| Type | Asset prefix | Key fields | Expected count | Used by |
|---|---|---|---|---|
| `CharacterDef` | `char_` | id (bible 1.1), display name (localised), title, faction, age variant of (e.g. `leofrun_child` → `leofrun`), placeholder look (height, build, colours, signature prop: bible 1.2), visual key (9.3), voice preset (TTS), portrait, codex entries (list of condition + text, so spoilers unlock only after the right flag: bible 8.3), bark set, combat archetype (if any) | ~140 (main, secondary, minor, generics) | everything that names a speaker |
| `FactionDef` | `fac_` | key (`kin`, `army`, `crown`, `church`, `folk`), display name, colour (bible 1.2), tier thresholds (shared `TierTable`), tier unlock texts (bible 4.3) | 5 | `FactionService`, UI |
| `TierTable` | `tiers_default` | thresholds: Sworn ≥ 75, Honoured ≥ 40, Trusted ≥ 10, Neutral −9..9, Distrusted ≤ −10, Hostile ≤ −40, Blood-Enemy ≤ −75 | 1 | `FactionService.Tier()` |
| `PlaceDef` | `place_` | id (bible 3), region, type (hub / mission / both), base scene key, state scenes, map icon, fast-travel points | ~45 | scene service, journal map |
| `ChapterDef` | `chap_` | id (`pro`, `ch1` … `ch16`, `epi`), act, title, year and season, entry Saga sequence, places, budget minutes by type (budget section 2), checkpoints, chapter card | 18 | mission director, telemetry, chapter select |
| `HubDef` | `hub_` | id (`hub_winter`, `hub_spring`, `hub_cyneburh`, `hub_fens`, `hub_north`, epilogue hub), place, state scene, open and close events, side-content entries (quest or activity + condition), the "continue the story" action and its point-of-no-return text | 7 | `HubService` |
| `SagaScriptAsset` | (from `.saga`) | sub-assets: one `SagaSequence` per scene id, compiled nodes, line table, dependency list (flags read/written, characters, encounters, cutscenes) | ~60 files, ~1,000 sequences | `DialogueRunner`, bot |
| `BarkSetDef` | `bark_` | lines with condition, cooldown, priority, context (combat / crowd / stealth / ambient) | ~120 | `BarkSystem` |
| `CutsceneDef` | `cs_` | id (`cs_ch12_return` style), Timeline asset key, role → character bindings, variant tracks with conditions, skippable, effects applied on skip, length (s), budget type K | ~200 (291 ids are referenced across the mission documents, some are variants) | `CutscenePlayer` |
| `EncounterDef` | `enc_` | id, kind (skirmish, waves, duel, holmgang, boss, shield-wall, stealth, chase, tail, escort), arena reference, enemy waves per difficulty, attacker tokens, allies, result set (`win`/`lose`/`yield`, `success`/`partial`/`caught`, `win`/`lose`/`betrayed`), lose rule (retry or branch), checkpoint, budget minutes and retry factor (budget 1.4–1.5), faction modifiers as rules | ~250 | directors |
| `EnemyArchetypeDef` | `arch_` | the roster ids (`fyrdman`, `saxon_spearman`, `saxon_thegn`, `huscarl`, `saxon_archer`, `relic_priest`, `raider`, `shieldmaiden`, `berserker`, `hirdman`, `dane_bowman`, `godi`, `fen_outlaw`, `frankish_merc`, `wolf`, `boar`, `pict_warrior` …), stats, weapon set, behaviour tuning (5.4), morale, telegraph set | ~25 | `Wolf.AI` |
| `BossDef` | `boss_` | id (`boss_ch16_hrolf`), phases with health thresholds, attack lists, arena events (falling beams), death-screen options | 6 | `BossDirector` |
| `WeaponDef`, `AttackDef` | `wpn_`, `atk_` | weapon class (sword, bearded axe, Dane axe, spear, seax, bow, throwing axe), attacks with timing windows, damage, stamina, shield damage, stagger, hook | ~15 weapons, ~90 attacks | combat |
| `ShieldDef`, `ArmourDef` | `shd_`, `arm_` | integrity, weight, specials (combat doc 1.3); armour noise class (wool / mail), wound resist | ~8, ~8 | combat, stealth |
| `ItemDef` | `item_` | id (bible 6.8 and the act documents), kind (key, weapon, shield, armour, trinket, consumable, trade good), name and description (localised), price, faith kind for trinkets (pagan / Christian), effect | ~120 | inventory, Saga effects |
| `SkillTreeDef`, `SkillDef` | `tree_`, `skill_` | tree (Wolf, Thegn, Two-Tongued), branch, tier, cost, prerequisites, requirements (faction tier, Name band, points in trees), effect hooks | 3 trees, ~45 skills | progression |
| `AbilityDef` | `abl_` | Valour cost (25 / 50 / 100), effect, duration, cooldown | ~12 | combat |
| `ProgressionDef` | `progression` | level cap 30, XP per level curve, bonus point sources | 1 | progression |
| `QuestDef`, `RouteDef`, `QuestStepDef`, `RewardDef` | `sq_` | as `side-content.md` 15.1 (id, code, act, budget minutes and type mix, take-up, giver, unlock condition, window, routes, steps, rewards, two-bloods note) | 21 quests | `QuestService` |
| `ActivityDef`, `ActivityInstanceDef` | `act_` | code (A1 … D3), finite instances, minutes, type mix, flags, rewards | 16 activities | `QuestService` |
| `MemoryDef` | `mem_` | number 1–12, trigger, flag, memory Timeline, SQ10 question tags | 12 | journal, SQ10 |
| `ClueCardDef`, `DeductionDef`, `RebuttalDef` | `clue_`, `ded_`, `reb_` | as act2 section 13 | ~150 | `InvestigationBoard` |
| `MiniGameDef` | `mg_` | tafl (rules, AI level), knife-throw, stone-skimming, drinking game, horse race, wrestling | ~8 | `MiniGameHost` |
| `FormationDef`, `BattleDef`, `BattleOrderDef`, `AllyEventDef`, `SupportEventDef`, `TrickDef` | `form_`, `battle_`, … | shield-wall and battle data (5.5); Act III and IV notes | ~30 | `ShieldWallDirector`, `BattleDirector` |
| `RouteDef` (Ch 15) | `route_` | id (`postern`, `seacave`, `sea`, `siege`, `parley`, `frontal`), unlock rule, route scene key, beats, encounters, support-event slots, checkpoints | 6 | `RouteDirector` |
| `EndingDef`, `FateCardDef` | `end_`, `fate_` | as act4 section 12; ending key (`lord`, `lord_uneasy`, `jarl`, `jarl_uneasy`, `hall`, `wolf_alone`, `kinslayer`, `red_ground`) | 8, ~80 | `EpilogueDirector` |
| `ScheduleDef` (the name `world-and-hubs.md` 3.7 uses) | `sched_` | entries: hub state + time slot (dawn, day, dusk, night) + story condition → anchor, activity, bark set | ~150 | `HubService` |
| `ReactionRuleDef` | `react_` | condition → effects on prices, guards, barks, ambush tables (5.10) | ~40 | `FactionService` |
| `DifficultyDef` | `diff_` | the four settings (5.18) | 4 | everything |
| `PaletteDef` | `palette_` | faction colours (bible 1.2), art-bible palette | 2 | placeholder art |
| `MusicStateDef`, `AmbienceDef` | `mus_`, `amb_` | stems, transitions, conditions | ~40 | audio |
| `DevStartDef` | `dev_` | chapter, checkpoint, preset state or fixture save | many | editor only |

### 4.2 Ids, registries and generated code

- **Flags.** The source of truth is the flag tables in `story-bible.md` section 6 plus each
  document's "New flags" table. An editor command **Wolf ▸ Registries ▸ Import flag tables** reads
  those markdown tables (columns: id, type, set where, read where) and writes
  `Content/Registries/FlagRegistry.asset` and the generated `Code/Story/Generated/Flags.cs`
  (`public const string bjarki_dead = "bjarki_dead";` plus type and default). Content uses the
  ids; the validator reports any flag in content that is not in the registry (bible 6.1 rule 6),
  any flag set but never read outside Act I callbacks, and any flag read but never set.
- **Other ids.** `Ids.cs` is generated the same way for characters, places, items, chapters,
  encounters, cutscenes, quests and endings, from the assets themselves.
- **Interned ids.** At load, every id string becomes an `Id` (an `int` index into its registry);
  `StoryState` stores flags in arrays indexed by `Id`, which makes condition checks fast for the
  story bot.

### 4.3 Conditions and effects (one language everywhere)

The prototype's Effects and Condition objects (ENGINE section 3) are the base. Act IV calls for
"the shared flag-expression parser"; this is it. Saga files, `QuestDef`, `EncounterDef`,
`ReactionRuleDef`, `ScheduleDef`, `AmbientEvent` and every other asset use the same text form, compiled once at
import into a small expression tree in `Wolf.Story`.

**Conditions** (grammar, informally):

| Form | Example | True when |
|---|---|---|
| flag | `bjarki_dead` | the flag is truthy |
| not | `!monks_freed` | |
| and / or / parentheses | `kin >= 10 && (crown >= 10 \|\| has_capstone(wolf_of_two_bloods))` | |
| counters | `kin`, `army`, `crown`, `church`, `folk`, `name`, `oath`, `silver`, `memories`, `bond.eydis`, `trust.wynstan`, `level`, `xp` | compared with `== != < <= > >=` |
| tier | `tier(crown) >= trusted` | tiers compare in order Blood-Enemy < … < Sworn |
| name band | `nameband == aldric` | `aldric` (+3 or more), `between`, `ulfr` (−3 or less) (bible 4.5) |
| string flags | `a4_route == "postern"`, `a2_witness == "eydis"` | |
| items | `has(charter)` | |
| skills | `skill(two_tongued.silver_tongue.1)`, `has_capstone(wolf_of_two_bloods)` | |
| context | `hubstate(sigtrygg_steading) == spring`, `weapon == dane_axe`, `difficulty >= berserker`, `armour == mail` | (the prototype's two function conditions become these: 6.2) |
| counts | `count(a3_task_1, a3_task_2, a3_task_3, a3_task_4, a3_task_5) >= 3` | |

**Effects** (each applied in order, clamped as in ENGINE section 3 and bible section 4):

| Form | Example |
|---|---|
| faction | `kin +10`, `army -5` (clamped −100..100; a toast and an optional hint) |
| meters | `name +1` (clamped −10..10), `oath +1` (0..5, toast "Oath-Token gained (n/5)"), `silver -15` (never below 0), `memories +1` |
| bonds | `bond.eydis +1` (0–5), `trust.wynstan -1` (0–5), `trust.cenwulf +1` (0–3). **Clamped on every write** in `StoryState.Apply` (audit pass 2, F06): `bond.*` 0..5, `trust.wynstan` 0..5, `trust.cenwulf` 0..3. The prototype's `state.js apply()` does not clamp, so its raw bond values (median `bond.eydis` 10 in 24,000 walks) are not a reference; the converter re-derives Act I grants from act1 4.6 / 5.6 |
| flags | `set spared_saxon_boy`, `clear monks_freed`, `set a2_poison_trail = "steward"`, `set a2_ashby_held = 2` |
| items | `give charter`, `take boar_ring` |
| journal | `codex sigtrygg`, `thought "…"`, `quest sq_thrall active "…"` |
| player | `playerName Ulfr`, `playerAge adult`, `weapon dane_axe`, `xp +30`, `skillpoint +1 "Hunter's patience"` |
| health | `hp -10` (clamped 1..max outside combat), `wound bleeding` |

`StoryState.Apply(Effects)` is the only way story state changes. Only the Saga host and
`EncounterEffects` (which applies the effects an `EncounterDef` declares: 8.4.7 rule 1) may call it;
gameplay systems never call it directly. It clamps every value to its range before storing it
(factions, meters, bonds and trust, as in the table above), so no gate can be passed on an
out-of-range value. It raises one event per change,
records the change in the choices log when it comes from a choice, and returns a list of
`EffectResult`s that the UI turns into toasts and consequence hints ("Kin ▲ · Great Army ▼" in the
default `arrows` hint mode, as in the prototype).

### 4.4 Runtime story state

`StoryState` (in `Wolf.Story`, no Unity types) holds exactly the prototype's state object
(ENGINE section 3), extended by the story bible:

| Field | Type | Range or values | Source |
|---|---|---|---|
| `factions` | 5 ints | −100..100 | ENGINE 3 |
| `name` | int | −10..10, + leans Aldric | bible 4.5 |
| `oath` | int | 0..5 | bible 4.4 |
| `silver` | int | ≥ 0 | ENGINE 3 |
| `bond` | `eydis`, `leofrun`, `sigtrygg` | 0..5 | bible 4.6 |
| `trust` | `wynstan` 0..5, `cenwulf` 0..3 | | bible 4.6 |
| `memories` | int | 0..12 | bible 4.6 |
| `flags` | id → bool / int / string | registry types | bible 6 |
| `items` | id → count | | ENGINE 3, bible 6.8 |
| `codex`, `thoughts` | ids | | ENGINE 3; act1 2.3 thoughts page |
| `quests` | id → status, route, step | | ENGINE 3, side-content 15.1 |
| `playerName`, `playerAge` | string | `Aldric` / `Ulfr`; `child` / `teen` / `adult` | ENGINE 3, bible 4.5 |
| `lastHub`, `hubStates` | ids | e.g. `sigtrygg_steading → spring` | ENGINE 6 |
| `choicesLog` | list | sequence, line id, option, time | ENGINE 3 |
| `rng` | seeds per named stream | e.g. `a4_sigtrygg_roll` | act4 12 (the roll's seed is saved) |

`FactionService.Tier(key)` and `EndingResolver.Resolve(state)` are pure functions over this state,
unit-tested against every row of bible 4.2 and 7.2 (8.2).

### 4.5 Save data

**Slots.**

| Slot | Written | Count |
|---|---|---|
| `auto` | at every checkpoint, chapter start, hub entry and before every key choice (act1 2.1: checkpoints at least every 3 minutes of action) | rolling 3 (`auto_1` … `auto_3`) |
| `manual_1` … `manual_10` | from the menu; **in hubs only**, anywhere; in missions the menu offers "Save at last checkpoint" | 10 |
| `named_eve_of_midsummer` | at the Ch 14 map-table confirmation (act4 12) and offered again after the credits | 1 |
| `before_<chapter>` | before a chapter prompt is confirmed (`world-and-hubs.md` 3.9), so a player can go back to the window | 1 per chapter, kept |
| `valhalla` | Valhalla difficulty only: the one slot for that run (5.18) | 1 per run |
| `profile.json` | settings, unlocks (chapter select, Valhalla), tutorial-seen markers, the endings seen, achievements | 1 |

**Where.** `Application.persistentDataPath/saves/` (on Windows `%USERPROFILE%\AppData\LocalLow\<company>\WolfOfTwoBloods\saves\`).
Each slot is one `.json` file plus a `.bak` of the previous version of that slot.

**Writing.** Serialise on the main thread into a pooled buffer (the state is small: target
< 200 KB, < 5 ms), write to `<slot>.tmp` on a background thread, flush, then replace the old file
(the old one becomes `.bak`). A crash during a save can never destroy the last good save. A
SHA-256 of the body is stored in the header; a mismatch on load offers the `.bak`.

**Resuming without doubling effects.** As in the prototype runner (ENGINE section 6), a save holds
the story state **as it was at the start of the current checkpoint or Saga sequence**, plus where
to resume. Loading restarts that checkpoint or sequence. Saga sequences commit their effects as
they run, but the save is only taken at sequence boundaries and checkpoints, so nothing is applied
twice. A manual save during dialogue is deferred to the end of the sequence.

**Schema (version 1).** Example from the middle of Chapter 4:

```json
{
  "header": {
    "schema": 1,
    "game": "wolf-of-two-bloods",
    "build": "0.3.0+4f2a9c1",
    "unity": "6000.7.1f1",
    "slot": "auto_2",
    "kind": "checkpoint",
    "savedAtUtc": "2027-03-14T20:14:03Z",
    "chapterTitleKey": "chap_ch4.title",
    "thumbnail": "auto_2.jpg",
    "checksum": "sha256:…"
  },
  "settingsAtSave": { "difficulty": "warrior", "valhalla": false, "assists": ["hold_to_parry"] },
  "story": {
    "chapter": "ch4",
    "resume": { "kind": "checkpoint", "id": "ckpt_ch4_ruins", "sequence": "ch4_bathhouse_approach", "scene": "L_jorvik", "spawn": "sp_ch4_ruins_edge" },
    "lastHub": "hub_spring",
    "hubStates": { "sigtrygg_steading": "spring" },
    "playerName": "Ulfr",
    "playerAge": "adult",
    "factions": { "kin": 22, "army": 5, "crown": -3, "church": -12, "folk": 14 },
    "name": -2,
    "oath": 1,
    "silver": 47,
    "bond": { "eydis": 3, "leofrun": 0, "sigtrygg": 2 },
    "trust": { "wynstan": 2, "cenwulf": 1 },
    "memories": 1,
    "flags": { "scar_given": true, "stayed_silent": true, "spared_saxon_boy": true, "bjarki_spared": true,
               "monks_freed": true, "wynstan_joined": true, "searched_archive": true,
               "met_cenwulf": true, "cenwulf_freed": true, "knows_leofrun_alive": true,
               "ch3_memory_board_complete": true, "pro_took_osric_penny": true },
    "items": { "charter": 1, "thor_hammer": 1, "bandage": 3 },
    "codex": ["ulfr", "sigtrygg", "eydis", "hrolf", "wynstan", "cenwulf_old"],
    "thoughts": ["ch1_arrive.007", "ch3_pen.021"],
    "quests": { "sq_thrall": { "status": "active", "route": "buy", "step": 3 },
                "sq_boar": { "status": "done", "route": "main", "step": 6 } },
    "rng": { "story": 99812, "a4_sigtrygg_roll": 5531 },
    "choicesLog": [ { "seq": "ch1_holmgang_after", "line": "ch1_holmgang_after.012", "option": 1, "t": 1520.4 } ]
  },
  "player": {
    "level": 9, "xp": 1840, "unspentPoints": 1, "bonusPoints": ["sq_boar_done"],
    "skills": ["wolf.fury.1", "thegn.shield.1", "two_tongued.shadow.1"],
    "health": 100, "wounds": [ { "type": "cracked_ribs" } ],
    "equipment": { "weapon": "bearded_axe", "shield": "linden_shield", "spareShield": "linden_shield",
                   "armour": "mail_byrnie", "helm": null, "trinket1": "thor_hammer", "trinket2": null },
    "shieldIntegrity": { "shield": 100, "spareShield": 100 },
    "stealthLoadout": "wool"
  },
  "world": {
    "collected": ["pickup_ch2_archive_04", "mem_03"],
    "uniqueDead": ["orm"],
    "activityInstances": ["hub_tafl_1", "hub_hunt_2"],
    "companions": { "eydis": "present", "wynstan": "present" }
  },
  "playtime": {
    "totalActiveSec": 9132.4,
    "byChapter": {
      "pro": { "E": 410, "C": 290, "S": 380, "W": 190, "D": 350, "K": 420, "I": 70, "menu": 60, "idle": 45, "deaths": 1, "retrySec": 48 },
      "ch1": { "E": 300, "C": 260, "D": 560, "K": 300, "I": 50, "menu": 55, "idle": 0, "deaths": 2, "retrySec": 95 }
    },
    "byQuest": { "sq_boar": { "E": 250, "C": 300, "D": 290, "K": 120, "I": 110 } },
    "byActivity": { "hub_tafl_1": { "I": 95, "D": 20 } }
  }
}
```

**Versioning and migration.** `header.schema` is an integer. Each schema change ships a
`SaveMigration_N_to_N+1` (a pure function over the JSON tree) plus a test fixture of the old
version. Renamed flags are migrated through the bible's alias table (section 6.9). A save from a
newer build than the game refuses to load with a clear message.

**What is not saved.** Enemy positions inside a mission (a checkpoint re-spawns its encounter),
camera state, transient VFX, the dialogue history panel (rebuilt from the choices log).

---

## 5. Systems

Each subsection gives: what the system does, its key classes (with the assembly), the data it
reads, the numbers it starts with, and how it reports time to the `PlaytimeTracker`. Numbers that
come from `combat-and-skills.md` or a mission document are marked with their source; numbers this
document sets are starting values for tuning and live in a `*Def` asset, never in code.

### 5.1 Player controller and traversal

**Choice.** A `CharacterController`-based kinematic controller (not a physics Rigidbody), with
root motion **off** for locomotion and **on** only for attack and finisher clips (the attack
moves the character by the clip's authored distance, clamped by a sweep so it can never push
through a wall). Kinematic control gives exact speeds (the budget's minutes depend on them) and
deterministic PlayMode tests.

| Class | Assembly | Does |
|---|---|---|
| `PlayerRoot` | `Wolf.Player` | the gameplay prefab root: health, stamina, equipment sockets, mode hooks; holds no mesh (section 9) |
| `TraversalController` | `Wolf.Player` | walk, jog, sprint, crouch, climb, vault, squeeze, swim (shallow), ledge drop; reads `LocomotionDef` |
| `LocomotionMotor` | `Wolf.Player` | the only code that calls `CharacterController.Move`; gravity, step offset, slope limit, ground snapping, moving platforms (the ship deck) |
| `TraversalVolume` | `Wolf.World` | authored markers for climb ledges, vault rails, squeezes, swim water, ledge drops; nothing is climbable unless marked |
| `InteractionSystem` | `Wolf.World` | finds the best `Interactable` in a 2 m cone (score = distance × facing), shows one prompt, runs its action (talk, pick up, open, examine, sit, rest, read) |
| `ExamineView` | `Wolf.UI` | the rotating-object view for clues and letters (Investigation mode) |
| `RideController` | `Wolf.Player` | horse: walk, trot, canter, gallop, rear stop; mount and dismount animations; horse call (8 s, `world-and-hubs.md` 3.6) |
| `PuntController`, `SkateController` | `Wolf.Player` | the Fens: punt pole strokes with momentum; skating on `IceSurfaceSystem` ice (act3 section 11) |
| `ShipDeck` | `Wolf.World` | a moving platform with sway; the motor inherits its velocity |
| `TailController`, `HerdController` | `Wolf.Player` | the tailing and herding verbs (act1 section 3, side-content) on top of traversal |
| `PlayerAnimatorBridge` | `Wolf.Player` | writes animator parameters (speed, crouch, lock-on strafe, mode) and the Animation Rigging look-at and hand IK weights |

**Speeds** (`LocomotionDef`, from act1 2.1 and the budget):

| State | Speed | Notes |
|---|---|---|
| Walk / jog / sprint / crouch | 1.5 / 3.5 / 6.0 / 1.0 m/s | sprint lasts 8 s, then a 4 s recovery at jog; sprint costs no combat stamina outside fights |
| Child Aldric (Prologue) | walk 1.2, crouch 0.9, run 4.0 m/s | no sprint limit, cannot fight (act1 2.1) |
| Mail penalty | none on speed | mail changes noise (5.6) and stamina costs (5.3), not speed, so the budget's rates hold in both |
| Horse (Kolfaxi, Grani) | walk 1.8, trot 5, canter 9, gallop 13 m/s | gallop 6 s then canter; act1 2.1 uses trot and canter for minutes |
| Punt | cruise 2.5 m/s, burst 3.5 | |
| Skate | 4–7 m/s with momentum | |
| Climb / vault / squeeze | 0.8 s vault, 1.2 m/s climb, 0.6 m/s squeeze | squeezes are short (≤ 3 m) and never hide loading (3.7) |

**Feel rules** (from `craft-game-floors` character-motion): acceleration to jog in 0.15 s,
deceleration in 0.1 s, turn-in-place under 0.2 s; camera-relative input; a 0.1 s coyote time and
0.1 s jump/vault buffer; footstep sounds and dust come from animation events with a surface
lookup (`SurfaceDef` by physics material) so wool and mail sound different.

**Animation.** One humanoid Animator Controller for all humans (`AC_Humanoid`), with layers:
base locomotion (blend tree), upper-body actions (shield raise, torch, carry), full-body actions
(attacks, hit reactions, interactions), additive breathing and wounds (limp, lowered shield arm:
act1 section 3). Each weapon and character type swaps clips with an `AnimatorOverrideController`
from its `AnimationSetDef` (section 9.2). Animation Rigging gives head look-at (dialogue and
lock-on), two-bone hand IK on the shield and spear, and foot placement on slopes.

### 5.2 Camera rigs (Cinemachine 3.x)

All cameras are `CinemachineCamera` components on one `CameraRigs` prefab in `Core`; the
`CameraService` raises the priority of the rig for the top game mode (3.6). The Main Camera has
the `CinemachineBrain`, renders post-processing and uses HDR (9.6 for the Volume set-up); its
`volumeLayerMask` (URP camera data) **includes the `PostFX` layer** that every Volume sits on, or no
post-processing applies. At runtime, Volume changes go to `volume.weight` or the instanced
`volume.profile`, **never `sharedProfile`** (which would edit the asset on disk).

**Cinemachine version and the Deoccluder (review change T17).** `com.unity.cinemachine` is pinned to
an exact 3.1.x (2.1). A stack overflow in `CinemachineDeoccluder` was seen on 6000.4–6000.6 and has
not been checked on 6.7, so: the Deoccluder is **off on every indoor rig** (already the
`craft-game-floors` rule), and **M0 includes an evaluation scene** (`S_camera_eval`) that runs the
outdoor exploration rig on a scripted orbit around greybox walls and pillars for **10 minutes** on
6.7. If it overflows or spikes, the outdoor rig falls back to `CinemachineDecollider` (terrain and
camera-radius collision) plus a short-range `Physics.SphereCast` from the target to the camera that
pulls the camera in when a wall is hit. The evaluation re-runs at each Unity 7 rehearsal (1.5).

**Follow target.** Rigs follow a **`CameraTarget` proxy**, not the player root: each `LateUpdate` it
copies the player's position (plus the shoulder height) exactly and **lerps its yaw toward the
player's yaw at about 8 per second** (`Mathf.LerpAngle(current, target, 1 - exp(-8 · dt))`), so a
sharp turn or a 180° turn-in-place no longer snaps the camera. Lock-on rigs aim at the target group
as before; the proxy only feeds the follow.

| Rig | Components | Used by | Key settings |
|---|---|---|---|
| Exploration | `CinemachineOrbitalFollow` (three rings) on the `CameraTarget` proxy + `CinemachineRotationComposer` + `CinemachineDeoccluder` (outdoors only; or the fallback above if the M0 evaluation fails) | Explore, Stealth (closer ring) | distance 4.5 m (stealth 3.2), damping 0.3, recenter after 3 s without look input |
| Interior | `CinemachineThirdPersonFollow` (shoulder offset 0.45 m) | halls, houses, the bathhouse | **no Deoccluder** (the `craft-game-floors` rule for interiors: it fights walls), FOV 50–60, camera collision via the follow's own radius |
| Lock-on | `CinemachineOrbitalFollow` + `CinemachineRotationComposer` aimed at a `CinemachineTargetGroup` (player weight 1, target weight 0.7) | Combat with a lock | soft lock picks the nearest threat in a 60° cone; hard lock on a button; switching with the stick; the group never also uses the Deoccluder (they do not compose) |
| Holmgang | `CinemachineOrbitalFollow` at fixed height, target group of the two fighters | duels | a hard boundary that keeps the camera inside the 9 × 9 m hazel square (act1 section 3) |
| Ride | `CinemachineOrbitalFollow` with velocity look-ahead | Ride, Punt, Skate | distance 6 m, FOV widens 5° at gallop |
| Shield-wall | `CinemachineSplineDolly` on a spline behind the line + `CinemachineRotationComposer` on the enemy line point | ShieldWall | over the shoulder, locked in the line (act1 section 3); slides one slot when Ulfr changes slot |
| Dialogue | a pool of 6 `CinemachineCamera`s placed by `DialogueShotSelector` | Dialogue | see 5.7.3 |
| Cutscene | cameras inside the Timeline asset; `CinemachineTrack` | Cutscene | blends of 0.3–0.8 s in and out of gameplay |
| Examine and board | fixed cameras | Investigation, MiniGame | |

**Shake** uses `CinemachineImpulseSource` on hits, shield breaks, the Heave and falling beams,
with a `CinemachineImpulseListener` on each rig; the accessibility camera-shake slider (0–100%)
scales the listener gain. Nothing moves the camera transform directly.

### 5.3 Melee combat

**What it must do.** The real-time third-person combat of `combat-and-skills.md` Part 1 with the
changes in act1 section 3 (riposte, soft and hard lock, attacker tokens, 9 × 9 m holmgang square,
"first blood" = heavy hit or riposte, wave skirmishes). It must read clearly with capsules and
grey weapons, because the vertical slice is built before real art.

**Classes.**

| Class | Assembly | Does |
|---|---|---|
| `CombatDirector` | `Wolf.Combat` | one per encounter: spawns waves from `EncounterDef`, owns the `AttackTokenService`, tracks win and loss conditions, raises `EncounterEnded(result)` |
| `Combatant` | `Wolf.Combat` | on player and enemies: health, stamina, shield integrity, Valour (player), wounds, guard state; the action state machine below |
| `ActionStateMachine` | `Wolf.Combat` | states `Idle`, `Moving`, `Windup`, `Active`, `Recovery`, `Blocking`, `Parrying`, `Riposte`, `Dodging`, `Staggered`, `Winded`, `KnockedDown`, `Dead`; one active action at a time; input buffer 0.25 s |
| `AttackDef` | `Wolf.Combat` (SO) | one attack: clip, windup / active / recovery as **normalized clip times** (not animation events, so timing survives a clip swap), damage, stamina cost, stagger, block and parry rules, hook, cleave count, hit-reaction, telegraph type, impulse |
| `WeaponDef`, `ShieldDef`, `ArmourDef` | `Wolf.Combat` (SO) | the tables in combat-and-skills 1.3, 1.6, 1.7 |
| `HitDetector` | `Wolf.Combat` | during `Active`, sweeps a capsule between the weapon's `tip` and `base` sockets from last frame to this frame (`Physics.CapsuleCastNonAlloc`, no allocation); one hit per target per swing |
| `Hurtbox` | `Wolf.Combat` | capsules on the gameplay prefab from `CharacterDef` sizes, never from the mesh (9.2); head, body, legs zones |
| `DamageResolver` | **`Wolf.Rules`** (pure) | `Resolve(AttackSnapshot, DefenceSnapshot, DifficultyDef, IRandom) → HitResult` (blocked, parried, hit, wound rolled, stagger, shield damage, Valour gained); every rule tested from tables |
| `StaminaModel`, `ValourModel`, `WoundModel` | `Wolf.Rules` | the numbers below |
| `LockOnService` | `Wolf.Combat` | target choice for soft and hard lock; feeds the lock-on rig's target group |
| `TelegraphPresenter` | `Wolf.Combat` | shape, flash and audio cues for incoming attacks |
| `HitStopService` | `Wolf.Core` | the only code that changes `Time.timeScale` for impacts |
| `HolmgangRules` | `Wolf.Combat` | cloak and square boundaries, the 3 shields per fighter, retreat and flee, first blood, the 3 s shield hand-over pause |
| `ThrowController`, `BowController` | `Wolf.Combat` | throwing axes and javelins (2–4 carried), the hunting bow (draw and hold) |

**Numbers** (`CombatTuningDef`; sources in brackets).

| Rule | Value |
|---|---|
| Health, stamina, Valour | 100, 100, 0–100 (combat 1.2) |
| Stamina costs | light 10, heavy 25, block light 8, block heavy 20, perfect parry 0 and +10 back, dodge 15, bash 15 (combat 1.2); × armour modifier (wool 1.0, gambeson 1.05, mail 1.15, long mail 1.25, lord's mail 1.2: combat 1.7) |
| Stamina regeneration | 20/s, half while blocking; delay 0.6 s after an action (this document) |
| Winded | at 0 stamina: slowed 30% and cannot block for 2 s (combat 1.2) |
| Block | a frontal arc of **120°**; hits from outside the arc land in full |
| Parry | a tap of block; window **0.30 / 0.20 / 0.15 / 0.12 s** by difficulty (act1 2.5), +20% with a sword (combat 1.6); a perfect parry staggers and opens a **riposte** prompt for 1 s (act1 section 3) |
| Shield integrity | per `ShieldDef` (linden 100 … Sigtrygg's 200); heavy hits chip more; at 0 the shield shatters; 1 spare on the back, swap 2 s (combat 1.3) |
| Hook | bearded axe and Dane axe heavy: pulls the shield down for 1 s (combat 1.3, act1 3) |
| Dodge | a 1.5 m step with 0.25 s of invulnerability to light attacks only (act1 3; this document sets the i-frames) |
| Valour | +5 hit, +15 perfect parry, +20 kill, +10 shield break; abilities cost 25, 50 or 100 (combat 1.4) |
| Wounds | bleeding (−1 HP/s until bandaged, 3 s bandage), cracked ribs (regen −30%), broken shield arm (integrity halved), lame leg (dodge ×2), head blow (blur, lock breaks); chance per heavy hit from `WoundModel` (starting value 15% on the body, 25% unhelmeted head); **off on Skald** (combat 1.5, Part 5) |
| Healing | none in combat except bandages and abilities; checkpoints restore health to at least 60% (act1 section 3: wounds healed at checkpoints or by a companion) |

**Time feel.** Each attack has a readable windup (light 0.25–0.35 s, heavy 0.6–0.9 s, unblockable
1.0–1.2 s). Hit-stop: `HitStopService.Request(strength)` freezes the two animators involved for
40–90 ms (local stop) and, for heavy hits, shield breaks, parries and kills, drops the global
time scale to 0.05 for 50–80 ms (`craft-game-floors` game-feel). Requests in the same frame
merge (the longest wins); timers run on unscaled time; UI tweens and audio pitch are not touched.
`Ease` (unscaled) drives HUD flashes.

**Telegraphs** (readable without colour and without the HUD).

| Attack kind | Shape cue | Sound cue | Light cue |
|---|---|---|---|
| Light | short weapon draw-back | breath | none |
| Heavy (blockable) | big wind-up, the weapon lifted high | a grunt | weapon edge glint |
| Unblockable (bosses, Dane-axe berserkers) | a held pose of 1 s, the foot stamped | a war cry and a drum hit | a red-orange glow on the weapon **and** a ring on the ground (shape, for colour-blind players) |
| Grab | open hands, lean forward | a hiss | none |
| Throw from the crowd | the thrower stops and raises an arm | a whistle | a small arrow marker at the screen edge if off-screen |

**Holmgang.** `HolmgangRules` keeps the act1 rules: cloak inside the 9 × 9 m hazel square, 3
shields each, one foot off = a warning the first time, then Kin −5 once; both feet = flee (loss,
Kin −10, Army −5); first blood = a heavy hit or riposte on the body; after a win, the kill, spare
or ransom choice is a Saga choice. A loss in a branching duel offers *Accept the outcome* or
*Retry from checkpoint* (5.19).

**Group rules.** Attack tokens (5.4) enforce "at most 1 / 2 / 3 / 3 attackers" by difficulty.
Morale in small fights: killing the leader or half the group makes weaker members flee or
surrender; sparing a surrender applies `folk +2`, killing it `army +1` (combat 1.8) through
`EncounterEffects.Apply`, as **declared variables** on the encounter (8.4.7 rule 1), so the story
bot applies the same effects.

**Companions** fight through `CompanionAI` (5.4) and take simple orders: *Attack my target*,
*Hold position*, *Fall back* (combat 1.8), on the d-pad or keys 1–3.

**Telemetry.** `Combat` mode is type C. Deaths, retries and time to first death go to the
`PlaytimeTracker` with the encounter id.

### 5.4 Enemy AI and companions

**Choice.** A **hierarchical finite state machine in code** (`Wolf.AI`), tuned by ScriptableObjects,
with a small utility scorer inside the `Engage` state. Not Unity Behavior (2.2, Q5): fights need
frame-exact control of tokens and windups, and plain C# states are easy to test and debug.

**States.**

| Top state | Sub-states | Leaves when |
|---|---|---|
| `Idle` / `Patrol` / `Work` | follow a patrol spline or a schedule anchor (5.13) | perception rises above Suspicious |
| `Suspicious` | stop, turn to the stimulus, bark ("Who's there?") | detection fills (→ `Search`) or decays (→ back) |
| `Search` | go to the last known position, check 2–3 nearby `SearchPoint`s, call a partner | finds the player (→ `Alert`) or times out in 20–40 s (→ `Patrol`, now more alert) |
| `Alert` | shout, call reinforcements if the encounter allows | → `Engage` |
| `Engage` | `Approach`, `Circle` (no token: strafe at 3–5 m, shout, feint), `Attack` (token held), `Recover`, `Block`, `Parry`, `Throw`, `Staggered`, `Flee`, `Surrender` | target dead, encounter ended, morale broken |
| `Downed` / `Dead` | ragdoll or death clip; loot; story reaction | — |

**Attack tokens.** `AttackTokenService` (one per target, in `Wolf.Rules` for the allocation and
`Wolf.Combat` for the plumbing) holds N melee tokens and 1 ranged token, N from `DifficultyDef`
(1 / 2 / 3 / 3). An enemy in `Engage` asks for a token with a score (distance, angle to the
player's back, time since its last attack, archetype aggression); a token is released after
`Recover` and has a 0.4 s cooldown before re-issue, so attacks never come in perfect sync.
Circling enemies show "waiting" body language (act1 section 3).

**Perception** (`PerceptionSensor`, shared with stealth in 5.6).

| Sense | Model |
|---|---|
| Sight | a vision cone (default 70° near, 35° far, 18 m by day, 10 m by night), its range × `WeatherService.SightMultiplier` (fog 0.6) and × 0.75 at twilight (`TimeOfDayService`: 5.22.2), checked by a raycast from the eyes to 3 points on the player (head, chest, feet); the visibility meter (5.6) scales how fast detection fills |
| Hearing | `NoiseEmitted` events with a radius × `WeatherService.HearingMultiplier` (rain 0.7: 5.22.2); walls halve the radius (one raycast); a guard hears noise inside the radius |
| Scent (`ScentSense`, hounds only; review change T08) | an **8 m cone (120°) pointing downwind** from the hound along `WeatherService.WindVector` (the hound smells what the wind carries to it, so a player upwind is safe); ignores light and crouching; **blocked** when the player stands in the `Water` area or inside a `WaterVolume` (act4: the beck, "water kills the scent"); scent detection fills at 0.5 per second inside the cone and decays at 0.25 per second outside. **Lure objects** (`ScentLure`: the act2 kennel bone, thrown meat) emit their own scent point for 20 s that pulls a hound off its patrol to sniff. War hounds (act4 `war_hound`) and the act2 kennel dogs use it. Tuning in `ScentDef` |
| Touch | bumping into a guard is instant Alert |
| Allies | a guard that sees a body or a shouting ally goes to `Search` |

**Navigation** (from `initialize-ai-navigation`; rewritten in review change T07). One
`NavMeshSurface` bakes exactly **one agent type**, so the number of surfaces is "places × agent types
that walk there"; keeping the agent list short keeps that small.

| Rule | Detail |
|---|---|
| Agent types | **`Humanoid`** (radius 0.4, height 1.8, step 0.4, slope 45°): every human, and also **boars and wolves** (a 0.4 m radius is close enough for a 0.3 m animal; no separate surface for them). **`Punt`** (radius 1.2): the few AI boats that must path freely in the Fens thaw (a pursuing Danish boat, SQ chases; at most 4 at once); scripted and ambient punts use splines instead (5.22.8). **`Horse`** (radius 0.8): **reserved, not baked**: horses move on splines only (5.22.7), so no surface is built for them unless a later design puts a horse on the NavMesh |
| Areas | `Walkable` (cost 1); `Ice` (cost 1, as act3 section 11 sets it; the review proposed 2: kept at act3's value, a tuning number in the project's area settings); `ThinIce` (cost 20: AI avoids it unless chasing; `NavMeshModifierVolume` boxes over the spring patches; a chasing agent lowers its own cost with `NavMeshAgent.SetAreaCost` and restores it when the chase ends); `Reeds` (cost 3); `Mud` (cost 4, thaw); `Water` (not walkable for `Humanoid`, the `Punt` surface's only area; also blocks scent: 5.4 perception); **`Traversal`** (used **only by links**: see the Links row; the route runner of `production-roadmap.md` 2.2 relies on it) |
| Who owns the surfaces | the **base scene** owns surfaces only for geometry that never changes; a **state scene** owns the surfaces (one per agent type) for anything that changes with the state: `L_fens_frozen` and `L_fens_thaw` each carry their own `Humanoid` set (and the thaw a `Punt` set); `L_cyneburh_burning`, the Ch 15 route layers and `L_haldwick_884` stages likewise. Enabling a state scene's surfaces adds its baked data; unloading removes it, so the swap behind the Ch 12 card swaps the walkable world. Streamed cells: one surface per agent type per cell (3.7) |
| Baking | in the editor, collected from **physics colliders** (greybox `Col_` meshes, 9.5); a runtime rebake (rare: a collapsed bridge) uses `NavMeshSurface.UpdateNavMesh(navMeshData)` **asynchronously** and swaps when done, never a blocking `BuildNavMesh` during play |
| Links | `NavMeshLink` (never the legacy `OffMeshLink`) for jumps, ladders, boarding planks, punt boarding, cell seams. **Every `TraversalVolume` (climb, vault, squeeze, ledge drop) gets an auto-generated `NavMeshLink` with area `Traversal` at bake time** (`TraversalLinkGenerator`, an editor step run by the bake command); an agent or the route runner that reaches a `Traversal` link triggers the matching traversal action, so AI companions and the runner cross exactly where the player can |
| Obstacles and carving | `NavMeshObstacle` with **Carve on**. **Ice holes** (broken thin ice, the ice-cut trick) and dropped beams: **Carve Only Stationary on** (they cut once and then stay). **The siege ram** pushed behind the wall: **Carve Only Stationary off** (it moves while it must still block). Carts: stationary on. The hall fire stages of `HallFireController` toggle carving volumes (5.22.10) |
| Agent set-up | `NavMeshAgent` for steering; every agent that has physics colliders gets a **kinematic** `Rigidbody` (non-kinematic bodies fight the agent); avoidance quality by importance: low for background agents, high for fighters |
| Validation | at `SceneReady`: every enabled surface has `navMeshData`; every agent's `agentTypeID` matches a baked surface **in a loaded scene**; every `TraversalVolume` has its generated link; `NavMesh.CalculatePath` from each spawn to each objective is `PathComplete` for the current state (also a PlayMode test per state scene, 8.3) |
| Limits | at most **30 active fighting `NavMeshAgent`s** and 16 full combatants in the shield-wall's melee phase (8.7). **Non-fighting movers are not NavMesh agents and are outside the cap** (review change T19): formation soldiers (5.5), fleeing townsfolk (`CrowdFlowSpline`, 5.22.9), Fens skaters and scripted punts (`SplineAnimate`, 5.22.8), horses (splines, 5.22.7), and hub crowds beyond the nearest 8–12 (5.13). A mover that must fight first stops, then is promoted to a full agent, which counts against the 30 |

**Archetypes** (`EnemyArchetypeDef`: stats, weapon, `AttackDef` list, aggression, guard style
high or low for the wall, morale, voice set). The roster follows combat-and-skills 1.9 (Saxon
fyrdman, thegn, archer; Danish raider, hirdman, berserker; others) and the bible's generic ids
(for example `frankish_mercenary`, `pict_warrior`, `boar`, `wolf`).

**Bosses.** `BossDirector` runs a `BossDef`: phases with a health or event trigger, a move set
per phase, arena events (falling beams in Haldwick's hall), and story hooks. The bosses are those
of combat-and-skills 1.10 with bible ids (`bjarki`, `waldric_frank`, the Raven-Feeder of `sq_raven`,
`hrolf`, `osric`): for example Hrolf has phase 1 (axe and shield, constant hooks), phase 2 at half
health (Dane axe, burning beams), phase 3 at low health (unblockables only), and Eydis drawing his
attention when present. Osric is a positioning and timing challenge with a hostage, run by
`StandoffController`, not a fight.

**Companions.** `CompanionAI` uses the same HFSM with ally rules: follow at 2–4 m (walk-and-talk
distance 1.5–3 m), never block the player's path (they side-step), never take a token from the
player's target unless ordered *Attack my target*, cannot die except where the story allows
(act4: companions can die on the frontal route). In stealth they copy the player's stance and are
invisible to guards unless the player is seen (escort: Cenwulf is slow and coughs, so he has his
own noise events: act1 Ch 3).

**Telemetry.** Encounter start and end, kills, spared, fled, and token waits (to tune pacing).

### 5.5 Shield-wall, battles and sieges

**What it must do.** combat-and-skills Part 2 with the act1 section 3 changes (over-the-shoulder
camera locked in the line, beat shown as a drum pulse on the shield rim and the controller, one
slot left or right) and the act3 battle layer (three 4.2-minute Whitestone segments, ally events
as Timeline inserts **between** segments, never during play). Six battles use it: the Prologue
training wall, the Pictish fort, Ashby Ridge, the Somerset skirmish, Whitestone Hill, the
Haldwick siege routes.

**Two layers.**

| Layer | Class | Owns |
|---|---|---|
| The wall | `ShieldWallDirector` (`Wolf.ShieldWall`) | formation slots, the beat clock, the four meters, the player's wall actions, gaps, commands, companion passives and actives, Break and Rout |
| The battle | `BattleDirector` (`Wolf.ShieldWall`) | segments, ally and support events, the champion duel, the parley, scripted moments (the Ashby betrayal), checkpoints per segment |
| Sieges | `SiegeKit` (`Wolf.ShieldWall`) | the ram (a carving obstacle pushed on a spline behind the wall), ladders, gate objectives; the Ch 15 route variants by `RouteDef` |
| Meters | `BattleState` (SO instance, runtime copy) | the numbers the HUD, the events and the music read |
| Maths | `WallMath` (`Wolf.Rules`, pure) | Push, Line Strength and Morale changes per tick and per event; tested from tables |

**Formation.** A `FormationDef` gives rows × columns of slots (Whitestone: 3 ranks × 40 files per
side; Ashby: 2 × 24; training: 1 × 8). Only the **player's slot ± 3** and the facing enemies are
full `Combatant`s (16 at most, 8.7); the rest are **formation soldiers** that are not agents and
not animated by an Animator. When a full combatant falls, the slot behind steps up: a formation
soldier is promoted to a full combatant on the far side of the screen.

**How formation soldiers are drawn (review change T10).** The earlier plan ("GPU instancing" of
capsules with a vertex-sway shader) would have drawn nothing instanced: standard GPU instancing is
ignored while the SRP Batcher is active, and the GPU Resident Drawer (GRD) only takes
`MeshRenderer`s **without** `MaterialPropertyBlock`s. So:

| Block size | Drawing | Why it batches |
|---|---|---|
| Up to about **300** soldiers in one block (Ashby 2 × 24 per side, Brueford, the Ch 15 parley walls, most of the moor army in segments) | each soldier is **one `MeshRenderer`** (capsule + shield quad merged into one placeholder mesh) with **one shared material per faction colour** whose **Shader Graph** applies the procedural brace sway, the march bob and the heave lean in the vertex stage. The per-soldier phase is a **hash of the object's world position**, so no `MaterialPropertyBlock` is ever set; the block's state (brace / advance / heave / clash) is one global shader value per formation side, set with `Shader.SetGlobalFloat` | the GRD takes them (it needs Forward+, GRD switched on in the URP asset, and the "BatchRendererGroup variants: keep all" shader-stripping setting so the GRD variants are not stripped from builds) |
| **More than about 300** (Whitestone: 3 ranks × 40 files per side plus reserves, about 400 in view) | a **`FormationRenderer`** per block that calls `Graphics.RenderMeshInstanced` with a cached `Matrix4x4[]`, split into chunks of **1,023** instances (the per-call limit), re-filled only when a soldier moves slot or is promoted; the same Shader Graph material with "Enable GPU Instancing" on | one draw call per chunk per LOD, no GameObjects for the far ranks |

No vertex-animation textures (VAT) and no VAT baker in the main plan: the procedural sway is
enough for placeholder art and for final art seen at formation distance. A VAT baker is **optional
Track F polish** (`production-roadmap.md` 11; asset-list open question 10), built only if final-art
soldiers need real clips at distance.

**Meters** (combat 2.3; starting values in `BattleOrderDef`).

| Meter | Range | Changes by |
|---|---|---|
| Line Strength (both) | 0–100 | men lost, shields broken, gaps exploited (−10), gaps filled; at 0 the wall **breaks** (a 30 s open melee, then the wall reforms at 25: act3) |
| Morale (both) | 0–100 | events (combat 2.7), Heave beats, commands; at 25 men drop out, at 0 rout |
| Push Bar | −100..100 | Heave on the beat vs the enemy's push; uphill +10% (combat 2.7); at the edge the losing wall takes big damage |
| Segment timer | per `BattleDef` | the 4.2-minute Whitestone segments; Ashby's scripted 60% mark |

**The beat.** `BeatClock` runs at the battle's drum tempo (default 50 beats per minute, 1.2 s a
beat), in DSP time from the music system so the drum, the controller pulse and the shield-rim
pulse never drift. A Heave counts when pressed inside the window (0.6 / 0.4 / 0.3 / 0.25 s by
difficulty: act1 2.5); "perfect" is the middle third of the window. **Heave assist** accepts any
press in the beat (act1 2.6). No mashing: holding Brace is a hold.

**Player actions** (combat 2.4): Brace (hold block), Heave (attack on the beat), Stab high / low
(light + up or down; enemies show a high or low guard by shield angle **and** a helmet nod, so it
reads without colour), Hook (axe heavy: opens a gap), Fill the gap and Exploit the gap (context
prompts with a 2 s window; a missed fill is Line Strength −10), slot step left or right, and the
**command wheel** (time slows to 0.3 while the wheel is open on Skald and Warrior, 0.6 on
Berserker, no slow on Valhalla). Commands and cooldowns are `CommandDef`s with the exact table
of combat 2.5; unlocks read `skill(...)` conditions; *Battle Cry of Two Peoples* needs the
capstone and the "Both" path.

**Companions in the wall** (combat 2.6): each companion's passive is a modifier on the slots
around them; their active is a command-wheel entry, once per battle.

**Battle flow.** `BattleDef` lists phases: Deploy (a short screen: formation, companion slots,
opening tactic; no timer), Clash (segments), Break (open melee with an objective, normal combat
mode), Rout or Rally (the chase choice: `army +` for chasing, `folk +` / `church +` for letting
them go, as effects on the choice).

**Whitestone (Ch 13).** Three segments of 4.2 minutes, each from a checkpoint; meters carry over
but cannot fail the battle (act3); exactly four ally events (Kin, Folk, Church, Crown), each with a
positive or negative version, played as ~45 s Timeline inserts between segments 1 and 2 (A3-9);
the parley inside segment 2 at 2:00 if Army ≥ 10, otherwise Hrolf's taunt; the champion duel
between segments 2 and 3 (`thorkel_long_arm` or `bjarki` by the bible's flags). `AllyEventDef`
holds the condition, the two versions and the meter changes; the `BattleDirector` reads the muster
of Act III state, not live HUD values.

**Ashby Ridge (Ch 5).** A scripted `BattleDef`: at 60% of the segment, Hrolf's section steps back
(a camera turn shows it, as a Timeline insert with the player's hands free); the director switches
to **last-stand mode** (the right flank gone, Saxons from three sides, *Hold!* disabled); the timer
from the step-back sets `ch5_held_short` (under 30 s), `ch5_held_mid` (30–59 s) or `ch5_held_long`
(60 s or more; the fight ends at 90 s), written through the encounter's declared variable
`ashby_hold_seconds` (8.4.7 rule 1). The Crown +5 to +15 reward is applied from those flags in
the Ch 6 opening. Eydis sees the betrayal if `bond.eydis >= 2` at the step-back, which sets
`eydis_witness` (act1 section 3). Death in last-stand mode is not a death: it ends the fight with
the time survived (no retry is needed or offered, since losing is the story).

**Haldwick (Ch 15).** Each `RouteDef` picks its wall content: the sea assault (Shield-Roof on the
beach, then a wall on the sand), the full siege (the ram behind the wall, then ladders), the
frontal assault (an unprotected ram, heavy losses). The Postern, Sea-Cave and Parley routes do not
use the wall (combat 2.8).

**Telemetry.** ShieldWall mode is type W. Each segment's time, the meters at its end, Heave
accuracy and commands used are logged to tune difficulty.

### 5.6 Stealth

**What it must do.** combat-and-skills 1.12 plus the act1 additions (listen zones, tailing,
escort, child stealth that cannot fail, hide-and-run, chase) and the act2–act4 stealth beats (the
bathhouse, the Postern route, the sea-cave).

| Class | Assembly | Does |
|---|---|---|
| `StealthDirector` | `Wolf.Stealth` | one per stealth encounter: guard set, alert level of the area, reinforcement rules, win and fail conditions, the child carry-back rule |
| `PerceptionSensor` | `Wolf.AI` | sight and hearing (5.4), per guard; detection value 0–1 per target |
| `VisibilityProbe` | `Wolf.Stealth` | the player's visibility 0–1: light level (below), stance, speed, armour, cover. **Rewritten in review change T09:** it never samples light probes (noisy, costs CPU, and absent until a bake exists) |
| `NoiseEmitter` | `Wolf.Stealth` | footsteps and actions raise `NoiseEmitted` with radius by surface and armour |
| `HideSpot`, `ListenZone`, `TailTarget`, `EscortFollower` | `Wolf.Stealth` | the verbs below |
| `TakedownController` | `Wolf.Stealth` | seax kill and non-lethal choke from behind or from a hide spot |
| `BluffController` | `Wolf.Stealth` | the language bluff: pushes `Dialogue` on top of `Stealth` (3.6) |
| `BluffMath`, `DetectionMath` | `Wolf.Rules` | pure numbers |

**Light level for stealth** (`VisibilityProbe`, evaluated 10 times a second, not every frame):

`LightLevel = max( TimeOfDayService.LightLevel × WeatherService.LightMultiplier × sunOrMoonShadow, strongest overlapping StealthLight )`

| Term | Source |
|---|---|
| `TimeOfDayService.LightLevel` | 0–1 from the slot or the chapter's scripted time (5.22.2): day 1.0, dusk 0.5, night with moon 0.2, moonless 0.1 |
| `WeatherService.LightMultiplier` | fog and heavy snow 0.8, rain 0.85, clear 1.0 |
| `sunOrMoonShadow` | one `Physics.Raycast` from the player's chest toward the sun or moon direction over 60 m against the `Occluder` layer: 1.0 if clear, **0.35** if blocked (in shadow) |
| `StealthLight` | authored **trigger volumes** around torches, braziers, hearths and fires (sphere or box), each with a level (torch 0.8, hearth 0.9, burning building 1.0) and a soft falloff to its edge; the strongest overlapping one counts. A torch carried by a guard has one on the guard |

It works the same in greybox and final art (no bake needed), and a designer sees and edits every
light that matters to stealth as a volume in the scene.

**Detection.** Detection fills at `rate = base × visibility × distanceFactor × difficultyMultiplier`
(x0.6 / 1.0 / 1.25 / 1.4: act1 2.5) and decays when the guard loses sight. Thresholds:
Suspicious at 0.35 (yellow, an eye half open), Searching at 0.7 (orange, eye open, a "?" shape),
Alert at 1.0 (red, eye with a stroke and a horn sound). The **stealth assist** adds a directional
audio cue and a screen-edge marker (act1 2.6). At Alert, reinforcements come if the `EncounterDef`
allows.

**Noise** (starting values, `StealthTuningDef`).

| Source | Wool | Gambeson | Mail / long mail |
|---|---|---|---|
| Crouch walk | 0 m | 0.5 m | 2 m |
| Walk | 1 m | 2 m | 5 m (a noise ring every step at walk and above: act1 section 3) |
| Jog | 4 m | 5 m | 9 m |
| Sprint | 8 m | 9 m | 14 m |
| Takedown | 2 m (choke 1 m) | | |
| Thrown pebble (lure) | 8 m at the landing point | | |

**Verbs.**

| Verb | Rule |
|---|---|
| Hide spots | reed beds, haystacks, curtains, barrels with lids, shadow pockets; inside, sight detection is 0 unless a guard searches that spot |
| Listen zones | stay inside, hidden, to hear a scene (it plays as Saga lines in the world); leaving pauses the scene, coming back resumes from the last line (act1) |
| Tailing | keep the target within 8–25 m and out of their sight cone; outside the band a meter fills over 6 s; full = target lost, back to the last checkpoint on the tail (act1) |
| Escort | the escorted character copies the player's stance; Cenwulf is slow and coughs (his own noise events) |
| Takedowns | seax kill from behind (silent, 1.2 s), choke (non-lethal, 3 s, `folk +1` on Saxon guards: combat 1.12; a declared variable on the `EncounterDef` with its cap, 8.4.7 rule 1) |
| Bodies | can be carried (walk speed) and hidden; a found body sends guards to Search |
| Child stealth (Prologue) | Aldric cannot fight; being seen does not end the game: an adult carries him back to the last hiding spot in about 8 s, counted as retry time (act1 section 3) |
| Hide-and-run | moving threats spawned behind the player, safe pockets ahead (act1) |
| Chase | the target runs a fixed spline with 3 branch points; a tackle prompt within 2 m (act1) |

**The language bluff.** Offered only when a guard is Suspicious and the player is in talking
range. It is a Saga sequence (`dlg_<chapter>_bluff_*`) shown with the dialogue camera, with options
tagged by language ([N] Norse for Danes, (E) English for Saxons; the wrong language is a choice the
player can make, and fails). `BluffMath.Chance(state, guardFaction, clothing, lines)` applies
combat 1.12: the Speech skill (`two_tongued.silver_tongue` ranks), the guards' faction standing
(+20% at Trusted; automatic at Army Honoured for Danish guards: combat Part 4; the act1 Ch 3 bluff
auto-succeeds at Kin Trusted), and clothing (Danish mail in a Saxon hall −30%). The chance is shown
as a word ("likely", "risky", "unlikely") when the hint setting is on, never as a number. Failure
raises the area to Searching at once. Where a mission document fixes the result (an
auto-success), the `BluffRuleDef` for that guard says so.

**Telemetry.** Stealth mode is type S; detections, alerts, bluffs tried and won, takedowns
(lethal or not) and restarts per encounter.

### 5.7 Dialogue, choices and the mission director

#### 5.7.1 The runner

`SagaRunner` (`Wolf.Story`, pure C#) interprets a compiled `SagaSequence` (section 7) one step
at a time and calls an `ISagaHost` interface for everything that touches the world. In the game,
`DialogueRunner` (`Wolf.Story.Unity`) is that host; in tests and in the story bot, `BotHost` is.

| Step | Runner does | Host does (game) |
|---|---|---|
| `line` | resolves the speaker and text | shows the subtitle, plays VO (or waits for reading time: words / 150 wpm, minimum 1.5 s), drives the shot selector and lip flap |
| `think` | as a line, with the `think` style | plays close-mic VO (no lip movement) only if voiced; otherwise adds it to Journal ▸ Thoughts |
| `stage` | passes the staging hint | plays an animation, a look-at, a move to a mark, a prop action, a camera hint; skipped in the bot |
| `choice` | filters options by `if` (hidden) and `requires` (shown locked), starts the timer if timed | shows the choice UI; returns the index |
| `effects` | calls `StoryState.Apply` | shows toasts and hints |
| `if` / `goto` / `call` | branches inside the graph | — |
| `encounter` | pauses; waits for a result string | starts the encounter (5.3–5.6), returns `win` / `loss` / `fled` / custom |
| `cutscene` | pauses | plays a `CutsceneDef` (5.8) |
| `beat` | pauses | asks the `MissionDirector` to run an objective (5.7.6) |
| `hub` | pauses | hands control to the hub (5.13) until the player starts the next chapter |
| `checkpoint` | records the resume point | `CheckpointService.Reach` |
| `chapter` | — | the chapter card |
| `end` | — | `EndingResolver` result, then the epilogue |

The runner never waits on time itself; the host decides. That keeps the story core pure and the
bot fast (thousands of runs per minute).

#### 5.7.2 Choice UI

| Rule | Detail |
|---|---|
| Layout | up to 4 options in a vertical list at the lower centre (a wheel was rejected: long Two-Tongues options do not fit); gamepad up/down, mouse, number keys |
| Kinds | ordinary (10 s typical), key (30 s typical; a small saga-knot icon), timed (6–8 s; Prologue child choices 10–15 s) (act1 2.1) |
| Timed choices | a timer ring **and** a tick sound; running out picks the option marked `default` (always the silent option, always a valid outcome); the **untimed** setting removes the timer (act1 2.6) |
| Locked options | shown greyed with the `requires` text ("Needs Kin: Trusted"), never hidden when the design wants the player to see what standing would open |
| Consequence hints | `full` (named factions and arrows), `arrows` (default; "Kin ▲ · Great Army ▼", as the prototype), `off` |
| Translation choices | the original line is shown above the options (act1 2.4) |
| History | a back-log of the last 50 lines (rebuilt from the choices log on load) |
| Dwell time | measured per choice for telemetry (`ChoiceMade.dwellSeconds`) |

#### 5.7.3 Dialogue camera

`DialogueShotSelector` picks from a pool of 6 cameras placed around a `ConversationAnchor`
(two-shot, over-the-shoulder A and B, close-up A and B, wide), following the 180° rule from the
anchor's axis. Rules: cut on speaker change; hold for at least 2 s; a close-up on lines marked
`(mood=…)` above a strength threshold or on key choices; the wide shot on narrate-turned-staging
lines. Lines can force a shot with `[cam: close ulfr]`. **Walk-and-talk** keeps the gameplay
camera, with subtitles and a soft look-at; the companion keeps 1.5–3 m (5.4); if the player runs
off past 12 m the line pauses and resumes from the line start when they return.

#### 5.7.4 Two Tongues on screen

Subtitles carry a language tag and a shape: **[N]** square bracket with a rune-like border for
Norse, **(E)** rounded bracket for English, *italic* for Latin (act1 2.4). The tag comes from
`lang=` on the line or the speaker's default language in `CharacterDef`. A subtitle style per
language is a USS class, so a locale can restyle it.

#### 5.7.5 Barks

`BarkSystem` (`Wolf.Story.Unity`) plays one-line `BarkSetDef` entries (combat shouts, stealth
"who's there?", hub greetings, reactive lines) with rules: priority, a condition, a cooldown per
speaker and per set, "not repeated in the same window", at most one ambient bark every 8 s in
earshot (`world-and-hubs.md` 3.7). Barks are Saga lines with ids, so they localize and voice the
same way.

#### 5.7.6 The mission director and beats

Every chapter's spine is a Saga file. Gameplay beats are `beat` statements that name an objective
and carry the budget metadata:

```
beat ch01_b04_hunt  type=E,C  minutes=6.5  systems=TraversalController,CombatDirector,InvestigationSystem
```

`MissionDirector` (`Wolf.World`, one per level) maps each beat id to a `BeatObjective` component
in the level (reach a place, win an encounter, find N clues, talk to someone, survive N seconds).
When the runner reaches a `beat`, the director activates that objective, shows its journal line,
starts the beat timer for telemetry, and returns to the runner when the objective completes. A
beat with no objective in the level is a **build error** (8.5). In the story bot, a beat completes
at once and adds its `minutes` to the run's estimate (8.4.6). This is how the budget's per-beat
minutes become measurable both by the bot and by playtests.

### 5.8 Cutscenes

**Tools.** Unity Timeline with the Cinemachine track; one `PlayableDirector` per cutscene prefab;
`CutsceneDef` (id `cs_…`) holds the Timeline asset, role bindings, the skip behaviour and the
effects to apply.

| Class or track | Does |
|---|---|
| `TimelineDirector` (`Wolf.Cinematics`) | loads a `CutsceneDef`, binds roles to the actors present (by character id, so a companion who is absent can be swapped or removed), plays, skips, raises `SequenceStarted/Ended` |
| `DialogueLineTrack` | clips that reference Saga line ids; subtitles and VO come from the same tables as dialogue, so localization and the bot treat them alike |
| Choices in cutscenes (review change T02) | **no branching inside a Timeline.** A cutscene with a choice is split at the choice into **parts**: one `CutsceneDef` (one `cs_…` id, so the cutscene list's ids and counts do not change) holds an ordered list of Timeline parts (`cs_pro_postern.a`, then `.b_lift` or `.b_silent` …), and its Saga sequence plays `cutscene cs_pro_postern part=a`, then a normal Saga `choice`, then the part for the option taken. The choice UI, timers, defaults, effects and the bot all see an ordinary Saga choice. A held last shot (act4's 10 s Bone-Breaker choice) is the last frame of the part before the choice, held by the `PlayableDirector` while the choice is open. The old `ChoiceSignal` emitter that resumed on a branch track group (act3 section 11) is **not used**; a validator fails the import if any Timeline in a `CutsceneDef` contains a Signal that is not in the allowed list (VO cues, camera impulses) |
| `VariantGroupTrack` | track groups muted or unmuted by conditions at start (`bjarki_dead`, `a3_sigtrygg_killed`, season), so one Timeline holds its variants |
| `LookAtTrack`, `PropTrack`, `VolumeWeightTrack` | look-at weights, prop attach and detach, URP Volume weights (act4: dusk to night to fire to dawn) |
| `CinemachineTrack` | shots; blends to and from gameplay of 0.3–0.8 s (act4: 0.5 s) |

**Rules.**

| Rule | Detail |
|---|---|
| Skipping | hold to skip (1 s) after the first viewing; always allowed on replays and after a death; skipping **applies every effect** in the skipped part and plays the final frame's state (tested in PlayMode, 8.3) |
| Length | no cutscene longer than 5 minutes without player input (a choice, a walk-and-talk or a gameplay moment) (budget 7.3) |
| Loading | a cutscene may hide a load, but its content must stand on its own (no "long shot of the road" added to cover a load) |
| Letterbox | none during choices; optional otherwise (setting) |
| Ported shots | the prototype's 739 cutscene shots arrive as a shot list in each `CutsceneDef` stub (6.3) for the layout artist |
| Telemetry | Cutscene mode is type K; skips are logged with the time watched |

### 5.9 Quests and the journal

| Class | Assembly | Does |
|---|---|---|
| `QuestService` | `Wolf.World` (logic in `Wolf.Story`) | quest status (`locked`, `available`, `active`, `done`, `failed`, `closed`), active route, current step; opens and closes quests on window events (`world-and-hubs.md` 3.8); resolves open quests at an act's end as `side-content.md` says |
| `JournalService` | `Wolf.World` | the Journal: Quests, Codex (people, places, factions), Thoughts (unvoiced think lines: act1 2.3), Letters (readable texts), the Saga (choices and their consequences so far), the Map |
| `ObjectiveMarker` | `Wolf.UI` | a compass ribbon at the top of the screen and optional world markers |
| `HubBoard` | `Wolf.World` | the hub board (`world-and-hubs.md` 3.8 and 14; the name `world-and-hubs.md` uses: an earlier draft of this document called it `QuestBoard`): every open quest and activity in the hub, time-gated icons, a red mark for content that closes at the next chapter; reading it marks the journal (5.22.11) |

`QuestDef`, `RouteDef`, `QuestStepDef`, `RewardDef` follow `side-content.md` 15.1 exactly. A step's
`linked asset` is a Saga sequence id, an encounter id, a puzzle id or a cutscene id; the step
completes when that asset reports done or when its `MissionDirector` beat completes (side quests
use beats too, so one telemetry path covers both).

**Signposting setting** (Gameplay ▸ Guidance): `Guided` (world markers and the compass),
`Compass only` (default), `Journal only` (no markers; directions written in the journal entry, with
landmarks). The setting changes markers only, never the content, so the minutes do not depend on it
beyond the measured spread.

**Companion nudges** (`world-and-hubs.md` 3.8): after 4 minutes with nothing new done in a hub, a
companion says one line pointing at the nearest open content; a setting turns it off.

### 5.10 Factions and reactivity

| Class | Does |
|---|---|
| `FactionService` (`Wolf.Story`) | applies changes (clamped −100..100), computes tiers from `TierTable` (bible 4.2), raises `FactionChanged` with old and new tier, queues the toast ("Kin ▲ (Trusted)") |
| `NameMeter` (`Wolf.Story`) | −10..10 and the band (`aldric` ≥ +3, `between`, `ulfr` ≤ −3: bible 4.5); exposes the shown name rules |
| `OathTokens` (`Wolf.Story`) | 0..5 with the bible 4.4 sources; the toast "Oath-Token gained (n/5)" |
| `ReactionService` (`Wolf.World`) | evaluates `ReactionRuleDef`s: each rule is a condition plus a reaction (bark set, schedule override, price modifier, guard behaviour, door state, ambient event, ambush spawn) |
| `PriceService` (`Wolf.Progression`) | price = base × hub modifier × faction modifier (`world-and-hubs.md` 3.4 proposal), computed in `Wolf.Rules` |
| `MusterService` (`Wolf.World`) | `TakeSnapshot()` at the Ch 14 map table writes `a4_muster_*` and the derived flags; Ch 15–16 read the snapshot, never live values, except the `EndingResolver` (act4 section 12) |
| `EndingResolver` (`Wolf.Story`) | bible 7.2 in order, first match wins; writes `a4_ending`; the name on the stone (bible 7.4) |

**Where standing shows** (combat Part 4, bible 4.3, `world-and-hubs.md` 3.5): prices, healers
(free at Church Trusted, völva at Kin Trusted), guards (bluffs, door guards turning their backs at
Kin Honoured: act1 Ch 3), smith stock (Masterwork axes at Kin Honoured), ambushes (Hostile), troops
at Whitestone (ally events), routes at Haldwick (`RouteDef` unlock rules), barks and reactive
moments. Each of these is a `ReactionRuleDef` or a condition on an asset, never a hard-coded `if`
in a MonoBehaviour, so a validator can list every place a faction is read (8.5).

**Toasts and hints.** One toast per effect batch, stacked, 3 s each, never over a choice; the hint
level (5.7.2) applies. The HUD never shows the raw number unless the *Show numbers* setting is on
(the Journal's Saga page always shows tiers).

### 5.11 Progression, inventory, trinkets and shops

| Class | Does |
|---|---|
| `ProgressionService` (`Wolf.Progression`) | applies XP and level-ups in play, skill points (level-ups plus bonus points from side content: side-content SC-14). **The maths** (XP curve, level from XP, cap 30 per combat 3.1, the side-content XP rule of 2 × completionist minutes from SC-1) lives in `Wolf.Progression.Rules` inside the pure `Wolf.Rules` assembly (review change T02), so the story bot computes the same levels the game does |
| `SkillTreeDef`, `SkillDef`, `AbilityDef` | the three trees (Wolf, Thegn, Two-Tongued), three branches each, capstones (3 points); tier 2 needs 5 points spent in the tree, tier 3 needs 12 (combat 3.1); abilities link to Valour costs (5.3) |
| `SkillTreeScreen` (`Wolf.UI`) | the tree UI (UI Toolkit), with locked nodes showing their requirement |
| `InventoryService` (`Wolf.Progression`) | items by id and count; equipment slots (weapon, shield, spare shield, armour, helm, two trinkets); key items cannot be sold or dropped (bible 6.8) |
| `TrinketService` | faith blessings: pagan charms and Christian relics, multipliers by baptism state (`baptized_true`, combat 3.6 faith rules) |
| `ShopService` | merchants per hub and time slot (`world-and-hubs.md` 3.3); stock by tier condition; prices from `PriceService` |
| `RespecService` | the völva or the Abbess, 200 silver (free at Church Honoured for the Abbess: combat 3.7 and Part 4) |
| `CampService` | rest (time slot +1 in 3 s: `world-and-hubs.md` 3.3), heal wounds that need rest, save, companion talks |

**Level pacing check.** The story bot (8.4) records XP and level at each chapter start for each
path; the target curve (level 30 near the Ch 16 finale on a typical run) is a test with a
tolerance, so a content change that starves or floods XP is caught.

### 5.12 Investigation and mini-games

| Class | Does | Used in |
|---|---|---|
| `InvestigationSystem` | clue search in a space: `ClueHotspot`s, examine view, "Ulfr notices" highlight (a setting) | Ch 3 board, Ch 7, Ch 9, SQ6, SQ12 |
| `InvestigationBoard` | the memory board and the Witan card play: `ClueCard`s (≤ 40 words each), `Deduction`s (two cards → result), `RebuttalDef`s (strong or weak cards, modifiers by flag) (act2 section 13) | Ch 3, Ch 9 Witan |
| `WitanFavour` (`Wolf.Rules`) | the favour arithmetic, unit-tested against act2's worked examples | Ch 9 |
| `MemoryEcho` | a 15–20 s memory Timeline triggered by a `MemoryDef` object (side-content 15.1) | B4, memories 1–12 |
| `MiniGameHost` | pushes `MiniGame` mode and loads a `MiniGameDef` prefab with its own camera and input map; returns a result string to the runner | tafl (A3), horn, the Pax hand, weighing puzzle, rune casting, dice, skating races, ice fishing |
| `AmbushPlanner`, `TrickDef` | the Act III ambush tricks | Ch 11–12 |
| `TrackingTrail` | authored footprints and blood trails as decals with a "follow" highlight (static, placed by designers); the dynamic snow tracks are `TrackSystem` (5.22.3) | hunts, SQ quests |
| `WarmthSystem`, `IceSurfaceSystem`, `FenFogZone` | Act III environment rules (act3 section 11) | Fens |
| `TideClock`, `HallFireController` | moved to 5.22.10 with their interfaces | sea-cave, Ch 16 |

Every mini-game has a **skip after two failures** option where the mission documents allow it,
and its tutorial is shown once per profile (`profile.json`, not a story flag: section 14).

### 5.13 Hubs, NPC schedules and crowds

**No running clock.** Hubs use authored **time slots** (dawn, day, dusk, night), and resting moves
to the next slot in 3 s (`world-and-hubs.md` 3.3). There is no real-time day cycle, so no player
ever waits for a shop to open: that would be padding under budget 7.3.

| Class | Does |
|---|---|
| `HubService` (`Wolf.World`) | the current hub, its state (`hubStates`, e.g. `sigtrygg_steading → spring`), the time slot, windows, the point-of-no-return prompts (`world-and-hubs.md` 2.5); loads the state scene |
| `HubStateService` | which state scene to load for the chapter, season and story flags |
| `AmbientDirector` | `world-and-hubs.md` 3.7: schedules, work loops, barks, overheard scenes, reactive moments, animals, crowds |
| `ScheduleRunner` | moves each named NPC to its `ScheduleDef` anchor for the slot and state (a NavMesh walk if the player can see it, a teleport off-screen), plays the anchor's work loop |
| `OverheardScene` | a 20–40 s two-person Saga sequence that triggers within 6 m, once |
| `CrowdDirector` | markets and feasts: 30–80 low-cost NPCs (one `MeshRenderer` each, shared faction-colour materials with the formation Shader Graph's idle sway and a position-hash phase, so the GPU Resident Drawer batches them with no `MaterialPropertyBlock`: 5.5), 3 LODs; only the 8–12 nearest are full agents (`world-and-hubs.md` 3.7), the rest idle at anchors or walk `CrowdFlowSpline`s outside the 30-agent cap; a crowd density setting (100 / 60 / 30%) |
| `TravelService` | riding maps, landing stages, waypoints, travel cuts of 15–20 s (skippable after 3 s) that hide loading (`world-and-hubs.md` 3.6) |
| `ThirtySecondRuleProbe` (DevTools) | the 30-second heat-map from `world-and-hubs.md` 3.7: samples walkable points on the NavMesh and measures the jog time to the nearest content marker |

**Schedule data.** `ScheduleDef` entries are (hub state, time slot, condition) → (anchor id,
activity, bark set). Generic NPCs use role schedules (work, eat, pray, drill, sleep). Schedules are
evaluated when the slot or state changes, not every frame.

### 5.14 Audio

**Mixer** (`audio-setup-mixers`: groups are made **once by hand** in the Editor, since they cannot
be created by script; routing and parameters are scripted).

```
Master
├── Music            (exposed: MusicVol)
├── SFX              (exposed: SFXVol)
│   ├── Combat
│   ├── Foley
│   └── Ambience     (exposed: AmbVol)
├── VO               (exposed: VOVol)   ← side-chain source for ducking
└── UI               (exposed: UIVol)
```

| Item | Rule |
|---|---|
| Snapshots | `Default`, `Dialogue` (music −8 dB, ambience −6 dB), `Menu` (low-pass 1.2 kHz on everything but UI), `Underwater`, `Stealth` (ambience up, music thin), `Loading` |
| Ducking | VO ducks Music and Ambience by side-chain compression; the hall fire's roar ducks under dialogue (act4) |
| Volumes | settings write the exposed parameters in dB (`20 × log10(slider)`, floor −80 dB) |
| Sources | pooled `AudioSource`s (64 2D/3D voices), 3D sources with logarithmic roll-off; `AudioRandomContainer` for footsteps and impacts where available |
| `MusicDirector` | music states per game mode (3.6) and per area: explore, tension, stealth layers by alert level, combat, duel, boss, shield-wall drums (the `BeatClock` reads the drum stem's DSP time), cutscene (Timeline-driven); stems cross-fade on beat boundaries |
| `AmbienceDirector` | ambience beds per `AmbienceDef` (hub state and time slot) plus point emitters (forge, river, rooks) |
| `VoicePlayer` | plays VO by line id through `VoiceLineIndex` (English; the locale's Asset Table once a second voiced locale exists, 5.16); missing VO falls back to reading time so timing still matches the 150 wpm budget |
| Crowd layers | crowd cheer volume scaled by troop count (act4) |

**Placeholder voice (TTS pipeline): VO is a build product (review change T13).** About 104,000
words (≈ 690 minutes) across all branches would be about **3.65 GB** of WAV per full render
(*assumption:* mono, 16-bit, 44.1 kHz = 5.3 MB a minute × 690), and every re-render would add that
again to Git LFS. So generated VO is **never committed**:

| Piece | Where | In git? |
|---|---|---|
| `Tools/tts/render` (a deterministic script: same input → same bytes) | `Tools/tts/` | yes |
| Voice config: one preset per `CharacterDef` voice id, engine and settings | `Tools/tts/voices.json` | yes |
| The line table (line id, speaker, text, language tag), generated by the Saga compiler | `Tools/tts/lines.tsv` | yes |
| The clips, cached by **hash(text, voice preset, engine settings)** so only changed lines re-render | `Assets/_Wolf/Audio/VO_Generated/<locale>/<line id>.ogg` (+ `.meta`) | **no** (gitignored) |

The script writes each clip's `.meta` with a **GUID derived from the line id** (a stable hash), so
references from the VO lookup survive a fresh render on another machine, and it rebuilds the VO
lookup table (`VoiceLineIndex`, line id → clip `AssetReference`) after each render; neither is
edited by hand. A clean clone runs `Tools/tts/render` once (or the build script does) before a
player build. Which TTS engine (and its licence for shipping placeholder lines in test builds) is
an open question (Q9). Real actors replace the folder's contents by the same line id, at which point
final VO becomes source and moves to LFS or a separate store (Track F).

**Audio import settings**, applied by an `AssetPostprocessor` (`AudioImportRules`, `Wolf.Editor`) by
folder, so no clip is set by hand:

| Folder | Load type | Compression | Channels | Preload |
|---|---|---|---|---|
| `Audio/VO_Generated/`, final VO | **Streaming** | Vorbis, quality **0.5** | **mono** | off |
| `Audio/SFX/`, clips under 2 s | **Decompress On Load** | Vorbis 0.7 (or ADPCM for very short, frequent sounds) | as authored | on |
| `Audio/SFX/`, clips of 2 s or more | Compressed In Memory | Vorbis 0.6 | as authored | off |
| `Audio/Ambience/`, `Audio/Music/` (stems) | **Streaming** | Vorbis 0.6 | as authored | off |

*Assumption for size:* mono Vorbis at quality 0.5 is roughly 0.4–0.6 MB a minute, so 690 VO
minutes take about 280–410 MB in a build instead of 3.65 GB, and streaming keeps them out of
memory: only the playing line is resident.

### 5.15 UI (UI Toolkit)

**Choice.** UI Toolkit for every screen and the HUD (`ui` skill routing: new runtime UI, data
binding, styling by USS, no legacy uGUI screens). uGUI stays in the project only because some
packages depend on it.

| Screen or element | Notes |
|---|---|
| Frontend | title, continue, load, new game (difficulty, then the Prologue), settings, credits, extras (the saga map of endings seen, after a first finish) |
| Pause | resume, journal, skills, inventory, settings, save (hubs) / reload checkpoint (missions), quit |
| HUD | health, stamina, Valour, shield integrity (also on the shield model), wound icons, lock-on mark, stealth eye, shield-wall meters and beat ring, compass ribbon, toasts, subtitles, interaction prompt; every element can be hidden (Valhalla hides the HUD by default) |
| Dialogue | subtitles with speaker name and language tag (5.7.4), choice list, timer ring, back-log |
| Journal, skills, inventory, map, shop, respec, investigation board, mini-game overlays, death screen, chapter card, fate cards, toasts | as their systems |

**Rules from `ui-uitk`** (tightened in review change T16).

| Rule | Detail |
|---|---|
| Panel settings | **one `PanelSettings` asset** (`UI/Shared/PanelSettings_Main.asset`): *Scale With Screen Size*, reference **1920 × 1080**, screen match **0.5**; the HUD, menus and world prompts are separate `UIDocument`s on it, ordered by sort order (a second asset only if a layer needs a different scale rule) |
| Fonts | TextCore **`FontAsset`s** made once for the Norse display face and the body face, with Latin Extended for Old English letters such as æ, þ, ð (not TextMeshPro); set in the theme USS |
| Layout and style | UXML for layout and USS for style, **no inline styles**; **no `gap`, `z-index` or `box-shadow`** (not supported): use margins, document order (hierarchy order decides what draws on top) and 9-sliced images. A **USS lint** in the content validators (8.5) fails the import on any of those three properties or an inline `style=` |
| Binding: what binds | **only static or rarely changing data** uses runtime data binding with `[CreateProperty]` view-models: names, inventory, quest and journal text, skill trees, shop lists, settings, choice options |
| Binding: what does not | values that change **every frame** (health, stamina, Valour, shield integrity, the parry and Heave timing rings, the stealth eye, the detection fill) are set **directly** by `HudController` (`Wolf.UI`), which holds cached element references: `bar.style.width = Length.Percent(x)` each frame, and `label.text` only **when the value changes** (compared first, so no string is built otherwise). Binding these would cost more than the direct set |
| Separation | systems still never touch visual elements: they raise events or expose read-only state through `Wolf.Core` interfaces, which the controller and the view-models read |
| Navigation | gamepad and keyboard navigation work on every screen; focus rings are visible |

**World-space prompts.** Interaction prompts and name tags above heads are drawn by a screen-space
UI Toolkit layer that follows world positions (projected each frame for at most 8 prompts). If the
6.7 world-space UI Toolkit panels are stable at M1, they replace the projection (Q10).

**No unstyled placeholders.** The `craft-game-floors` rule: no default font, no grey default
buttons, even in the first build. A starter USS theme (parchment, iron, ember) ships with M1.

### 5.16 Localization

**Scope until a second locale is approved (review change T14).** UI strings use Unity Localization
from M1. Dialogue keeps its stable `#ln:` line ids in the Saga files from day one, but the
**per-chapter dialogue String Tables are not built** until a second locale is approved (Q11): with
English only, they would be pure upkeep. When a second locale is approved, an editor command
generates them from the Saga line table in one pass (the ids already exist), and the VO Asset Tables
follow for any voiced locale.

| Item | Rule (from `localize-unity-project`) |
|---|---|
| Package | `com.unity.localization`; locales in Localization Settings |
| Switching locale | **only** through `LocalizationSettings.SelectedLocale` (never by loading tables by hand or by a custom "current language" field) |
| String tables now | `ST_ui`, `ST_items`, `ST_codex`, `ST_skills` (keys are asset ids, never English text) |
| String tables later (second locale approved) | one String Table Collection per chapter and per system (`ST_pro`, `ST_ch01` … `ST_ch16`, `ST_epi`, `ST_sq_act1` …, `ST_barks`), generated from the Saga `#ln:` ids |
| Smart Strings | for the player's shown name (`{playerName}`), counts, faction names; one Smart String per entry that needs it, flagged by the importer |
| Asset tables (later) | VO per locale (`AT_vo_<chapter>`), localized textures only where text is painted (the charter, the war-board) |
| Rules | **no assets from `Resources/` in any Asset Table** (Addressables cannot load them that way); tables load through Addressables (UI tables in `Core`; chapter tables with the chapter's scenes, once they exist) |
| Empty entries | an entry that exists but is **empty** shows *No translation found* in game, exactly like a missing key, so empty strings count as missing |
| Completeness check | a CI **EditMode test** (8.2, also a build gate in 8.5): every key in the source locale has a **non-empty** value in every **shipping** locale, and (once dialogue tables exist) every Saga line id has a key |
| Pseudo-locale | an `en-XA` pseudo-locale (accents and +35% length) runs in CI on the UI screens to catch clipping |
| Two Tongues | Norse and English lines are both translated into the player's locale; the language tag (5.7.4) keeps the meaning. Old English and Old Norse words kept on purpose (names, *holmgang*, *fyrd*) are in a glossary that translators must not change |
| Locales | English at M1; the list for release is an open question (Q11) |

### 5.17 Accessibility

All of act1 2.6 applies to every chapter, plus:

| Area | Options |
|---|---|
| Controls | full remapping for keyboard, mouse and gamepad (Input System rebinding, saved in `profile.json`); hold or toggle for block, crouch, sprint and lock-on; no button mashing anywhere (every struggle is a hold) |
| Combat | hold-to-parry; parry window and enemy damage on separate sliders on Skald and Warrior (a custom difficulty marks the save "Custom"); auto-bandage |
| Shield-wall | Heave timing assist; slower command wheel |
| Stealth | stealth assist (shape plus sound plus edge marker); a slower detection slider |
| Choices | untimed choices; consequence hint level |
| Text | subtitles on by default, speaker names, language tags, 4 sizes, background opacity, dyslexia-friendly font option |
| Vision | three colour-blind presets that re-tint faction colours and meters, with patterns (stripes for Line Strength, dots for Morale: act1 2.6); high-contrast prompts |
| Motion and light | camera shake slider 0–100%; *reduce flicker* (fires, lightning, the burning hall: caps flicker frequency and amplitude in the fire VFX and the Volume track); motion-blur off by default; FOV slider 50–80 |
| Audio | separate volumes; mono audio; visual cues for important sounds (an attack from behind, a guard's shout) |
| Navigation | the signposting setting (5.9); objective re-display on a button |
| Fail-safes | *Accept the outcome* or *Retry* after a defeat in a branching fight (5.19) |

### 5.18 Difficulty

`DifficultyDef` assets (one per setting) hold every number that changes by difficulty, read through
`IDifficultyService`. Values from combat Part 5 and act1 2.5:

| Value | Skald | Warrior (all minutes assume this) | Berserker | Valhalla |
|---|---|---|---|---|
| Enemy damage | × 0.5 | × 1.0 | × 1.5 | × 2.0 |
| Enemies per wave | −1 (min 1) | as listed | +1 | +1, elites |
| Max attackers (tokens) | 1 | 2 | 3 | 3 |
| Parry window | 0.30 s | 0.20 s | 0.15 s | 0.12 s |
| Stealth detection speed | × 0.6 | × 1.0 | × 1.25 | × 1.4 |
| Heave window | 0.6 s | 0.4 s | 0.3 s | 0.25 s, no HUD |
| Wounds | off | on | on; heal only at camp | on |
| Death | checkpoint | checkpoint | checkpoint | **ends the run** (below) |
| Unlocked | start | start | start | after one finish (profile) |

**Valhalla and saves (a change from combat Part 5).** combat-and-skills says the save is deleted on
death. This design keeps the rule's weight without destroying data: a Valhalla run has its **own
slot** (`valhalla`, 4.5) with no manual saves and no reloads; death ends the run, the slot is marked
*fallen* and kept read-only as a record (chapter reached, time, the saga so far) on the Extras
screen, and a new Valhalla run overwrites it only after a confirm. Other slots are never touched.
Reason: deleting files on death risks deleting the wrong file on a bug, and a record of the fall
is worth more to the player than an empty slot (listed in section 12).

Difficulty can be lowered at any time (not to and from Valhalla); it is recorded per chapter in
the save and in telemetry, because minutes are compared on Warrior only.

### 5.19 Checkpoints, death and retry

| Rule | Detail |
|---|---|
| Spacing | at least one checkpoint every **3 minutes** of action; 2–4 per chapter; one before every key choice (act1 2.1, 2.2) |
| What a checkpoint stores | a full story snapshot plus the beat and the resume point (the start of the current Saga sequence or the current beat), so an effect is never applied twice (4.5) |
| Death | a death screen (C10 in act1: a short line from the saga, the cause, two buttons); retry places the player at the checkpoint in under 5 s (a hot reload of the encounter, not a scene load, where the scene is still loaded) |
| Lost progress | at most 3 minutes (the spacing rule); retry time is logged (`retrySec`) and counts as real play under budget 7.1 only up to the budget's retry factors |
| Branching fights | after a loss in a fight whose loss is a story branch (holmgang, Grim, the Ch 9 trial), the death screen offers *Accept the outcome* or *Retry from checkpoint* (act1 2.6) |
| Unlosable fights | Ashby's last stand, child stealth (carry-back), scripted defeats: no death screen; the story continues |
| Failing objectives | lost tail, alarm in a "must not be seen" section: back to the section's checkpoint, with a one-line reason |
| Hub saves | as `world-and-hubs.md` 3.9 (arrival, bed, quest steps, "Before <chapter>") |

### 5.20 Telemetry and the playtime tracker

`PlaytimeTracker` (`Wolf.Telemetry`) measures what `playtime-budget.md` section 7 needs, on every
build (development and release, local files only; nothing leaves the PC unless the player sends a
file: Q8).

| Measured | How |
|---|---|
| Active time by type (E C S W D K I) | the top game mode (3.6) each frame, unscaled time |
| Idle (rule tightened in review change T11) | idle is counted **only** (a) while the top mode is Explore, Combat, Stealth, ShieldWall or Investigation/MiniGame (types E, C, S, W, I; Ride, Punt and Skate count as E) **and** there has been no input for more than 60 s, or (b) while a **choice prompt** has been open with no input for more than 60 s. In both cases the time after the first 60 s goes to `idle`, not to a type. **Time in `Cutscene` and `Dialogue` modes always counts as played**, because watching a 5-minute cutscene or listening to a long voiced scene needs no input (budget 7.1 as amended) |
| Played hours | reported **per chapter** as *played = session time − idle time* (menus and `Loading` are already kept apart); this is the number compared with the budget |
| Menus, hub transit and loading | `menu` is tagged and kept apart; **hub transit** (critical-path walking through a hub between missions, from the hub's entry to the next chapter's start trigger) is tagged `transit` and kept apart too; both are **reported separately** beside the content minutes and left out of the 600-minute check (budget 1.6; audit pass 2, F7); `Loading` is not counted |
| Per chapter, per beat, per quest, per activity | from `ChapterStarted/Ended`, `BeatStarted/Completed`, `QuestUpdated` |
| Deaths and retries | count, time lost (`retrySec`) |
| Skips | cutscenes skipped and seconds watched; dialogue lines skipped |
| Choices | option chosen, dwell time |
| Longest content-free stretch | the longest run of `Explore` time with no interaction, bark, overheard scene, pick-up, enemy or objective change; flagged when over 90 s on the critical path or 60 s in side content (budget 7.3, `world-and-hubs.md` travel rule) |
| Difficulty and assists | per chapter |

**Storage.** Totals live in the save (4.5 `playtime`); a detailed JSON-lines log goes to
`persistentDataPath/telemetry/<session>.jsonl` (one event per line, flushed every 10 s on a
background thread, rotated at 10 MB). `Tools/telemetry-merge` (a small C# console tool or Python
script in `Tools/`) merges playtest logs into a table per beat: median, 25th and 75th percentile,
compared with the beat's budget minutes, flagging beats more than 30% long or short
(side-content 15.4).

### 5.21 Debug and development tools

All in `Wolf.DevTools` (compiled only in development builds and the Editor).

| Tool | Does |
|---|---|
| Debug console (backquote) | `flag set\|clear\|get`, `faction kin 40`, `name -3`, `oath 4`, `give charter`, `xp 500`, `goto ch05`, `beat complete`, `encounter win\|lose`, `slot hubstate cyneburh christmas`, `difficulty`, `god`, `noclip`, `timescale` |
| `DevStartDef` | start any chapter, beat or quest from a named state preset (the story bot's fixture saves, 8.4) |
| Story inspector (Editor) | live view of `StoryState`, the current Saga sequence and line, the choices log, the ending the current state would give now |
| Saga graph files | a Graphviz `.dot` and a Mermaid `.md` per Saga file (sequences, choices, gotos, encounter results, flags set and read), **written by the pure C# Saga compiler** in `Wolf.Rules`, so the cloud container produces the same files with no Editor; `Wolf ▸ Saga ▸ Open graph` opens the current file's graph in the system viewer. No Graph Toolkit (review change T14) |
| Encounter sandbox scenes | `S_combat_arena`, `S_shieldwall`, `S_stealth_yard` with spawn menus |
| Overlays | AI states and tokens, perception cones, noise rings, NavMesh paths, beat timer, the 30-second heat-map, frame-time graph |
| Telemetry viewer | the current session's totals by chapter and type |

### 5.22 Systems the mission documents need (added in review)

Review change T08: the act documents, `side-content.md` and `world-and-hubs.md` name systems that
earlier drafts of this document did not specify. Each gets a home here. None adds or moves minutes;
each serves beats whose minutes are already in the budget.

#### 5.22.1 `ParleyDuel` (the Thing debate and the parleys)

| Item | Detail |
|---|---|
| Used by | the Ch 4 Spear-Thing debate (act1 8.4: 4 rounds, arguments gathered on the visits), the Ch 15 Parley route (act4 2.4: 4 rounds, argument cards, a sway meter per listening group), and any later parley that act4 section 12 lists |
| Logic | a pure C# state machine in `Wolf.Rules` (so the story bot plays it exactly: 8.4.7): `Setup` (cards chosen) → per round `Claim` → `PlayerCard` → `Reaction` → `Counter` → … → `Verdict`. It holds the **card hand**, the round counter and one or more **sway meters** |
| Data | `ParleyDef`: rounds, listening groups, each meter's **range and start value** (act4's four groups use 0–100 with starts from the muster snapshot; the Ch 4 Thing uses one *Thing mood* meter of **−10..+10** that drives crowd barks and the camera only, since act1 fixes the vote's outcome by flags), the card-fit rules (+30 / +10 / −10 in act4), counters, result bands (`a4_parley_result` great / good / poor); `ArgumentCardDef`: id, unlock condition (`argued_against_war`, `bjarki_spared` …), best groups, its Saga line ids |
| Presentation | a UI Toolkit `ParleyScreen` (the hand, the meters as shapes plus numbers when *Show numbers* is on) over the dialogue camera; each step's spoken lines are Saga sequences played by `DialogueRunner`; crowd barks by `CrowdDirector` |
| Effects | the verdict writes only the effects its `ParleyDef` declares (8.4.7 rule 1) |

#### 5.22.2 `WorldClock`: `TimeOfDayService` and `WeatherService`

| Service | Holds and exposes |
|---|---|
| `TimeOfDayService` | the current slot in hubs (dawn, day, dusk, night) or the chapter's **scripted** normalized time (0–1, set by the chapter's Timeline or `StoryState`); it **never advances on its own** (no running clock: 5.13). Exposes **`LightLevel`** (0–1, from a curve over normalized time, with a moon flag) for stealth (5.6) and schedules, and drives the real-time sun and moon lights (9.6) |
| `WeatherService` | the current preset (clear, fog, sea fret, rain, snow, blizzard): particle sets, wetness, wind on foliage, `RenderSettings.fog` (as `world-and-hubs.md` 11 sets it). Exposes **`SightMultiplier`** (fog and sea fret 0.6), **`HearingMultiplier`** (rain 0.7), **`LightMultiplier`** (5.6) and **`WindVector`** (direction and strength, read by `ScentSense` and foliage) |
| Readers | `PerceptionSensor` (sight range × `SightMultiplier`, × 0.75 at twilight; hearing radius × `HearingMultiplier`), `VisibilityProbe`, `TrackSystem` (rain washes tracks, falling snow fills them), `AmbienceDirector`, `ScheduleRunner` |

#### 5.22.3 `TrackSystem` (snow footprints that enemies follow)

A per-walker **ring buffer** of footprint records (position, facing, time, walker id; 256 per
tracked walker) plus pooled URP Decal Projectors for the visible prints. Prints persist on snow;
after **90 s of falling snow** a print fades out (act3 3.3, `world-and-hubs.md` 11); rain removes
them; never on a clear night. Enemies with a **`Tracker`** component, when they have no sight of
the player, move to the **newest print within 12 m** of them and repeat, so they follow a trail
in order; a false trail (act3 Ch 11 B1) is just prints laid by a scripted walker. The player sees
prints as decals and, with the *Ulfr notices* highlight on, a soft glow on the newest. Authored
static trails stay `TrackingTrail` (5.12).

#### 5.22.4 `ScentSense` (hounds)

The fourth perception sense, specified in 5.4 (8 m downwind cone, blocked by water, lure objects).
Used by Osric's postern dogs and the Ch 15 ravine `war_hound` (act4), the SQ21 hounds
(side-content), and the act2 kennel bone lure.

#### 5.22.5 `PlayerAvatarService.Swap` (playing Eydis)

`PlayerAvatarService.Swap(PlayerProfileDef profile)` swaps the controlled character for act3's
A3-8 champion duel: the **same** `LocomotionMotor`, `CharacterController`, input maps and camera
rigs, with a different `PlayerProfileDef` (visual key, `AnimationSetDef` moveset, `AttackDef` list,
health and stamina, no skill tree, her own Valour ability), and a different `CameraTarget`. Ulfr is
handed to a scripted AI that watches from the spear ring. A checkpoint is taken **before** the swap
with Ulfr as the profile, no save is allowed during it, and `Swap(ulfr)` runs when the duel's
encounter ends. act3's fallback (fight the champion's second while Eydis duels as AI) stays
possible by data if the moveset is not ready.

#### 5.22.6 `RowingStation` (rowing on the drum beat)

For act1 Ch 2 beat 1 (take an oar on the *Sea-Wolf*). A `RowingStation` on each oar bench uses the
existing **`BeatClock`** (5.5) and its drum stem: a stroke pressed inside the beat window (the
Heave window table of 5.5, by difficulty) raises the boat's speed multiplier toward **1.2**; a miss
or no input eases it back toward **1.0**; the boat follows its spline either way, so rowing can
never fail or delay the beat. Heave assist applies. The rowing animation set is asset-list 8.3's.

#### 5.22.7 Mounts

| Use | Rule |
|---|---|
| Riding (Ch 1 arrival, the road in Ch 14, travel) | `RideController` on a **`SplineContainer`** road with a lateral offset (±3 m, the stick steers within it) and gait control; free riding in open hub areas uses the same controller with the spline as a soft guide; horses are **never NavMesh agents** (5.4) |
| The horse race (act2 SQ8, Beornoth's wager) | the course is a closed spline with a ±4 m lane; gallop stamina, a lean-to-corner input and two ditch jumps (timed prompts); the rival rides the same spline with a speed curve tuned per difficulty |
| Set pieces | mounted riders in Timelines and spline-driven columns (the Ch 14 review of the army) |
| Mounted enemies (act4: Osric's riders) | when combat starts, a rider plays an **authored dismount** (about 1.5 s) and becomes a normal `Humanoid` enemy; the horse runs off along a flee spline. No mounted combat |
| The "mounted spear" drill (`world-and-hubs.md` 6, Cyneburh training) | **changed to a spear drill on foot** (no mounted combat exists): same 30–60 s, same XP. `world-and-hubs.md` should drop the word "mounted" (listed in section 12, T-14) |
| Horse rig | a **Generic** rig (humanoid retargeting cannot drive a horse): Avatar created from the model, root motion **off**, the spline drives position (9.7) |

#### 5.22.8 Fens movers: skaters and punts

Act III's Danish **skaters** ("ravens", `raider_skater`) and the **AI punts** of fen-folk and the
Danes follow `SplineAnimate` paths (speed curves from `SkaterPathDef` / `PuntPathDef`); they are not
NavMesh agents while moving and do not count against the 30-agent cap. **Combat starts only after a
mover stops**: a skater steps off onto the island or the shore (act3: "they lose their speed when
they step onto the island"), plays a 0.5 s stop, and becomes a `Humanoid` agent; a punt's crew step
off at a landing `NavMeshLink`. The few boats that must path freely use the `Punt` agent type (5.4).

#### 5.22.9 Fleeing crowds

The Ch 10 burning burh (act2: about 40 fleeing townsfolk per route) and similar panics use
**`CrowdFlowSpline`** movers, **not** `NavMeshAgent`s, outside the 30-agent fighting cap: a set of
authored splines from danger to the exits; each mover takes a lane offset (±2 m), a speed of 3–5 m/s
and a panic loop, keeps spacing by lane, and is despawned at the exit. The player can shoulder
through them (a 0.3 s slow, never a block); enemies never target them (deaths in the crowd are
staged, not simulated). Drawn like hub crowds (5.13).

#### 5.22.10 `HallFireController` and `TideClock` (moved here from the roadmap)

| System | Interface | Does |
|---|---|---|
| `HallFireController` (Ch 16 burning hall; also the Ch 10 burning buildings) | `IHallFire { int Stage { get; } void SetStage(int stage, float blendSeconds); event Action<int> StageChanged; }` | **staged** fire states 0–3, advanced by `BossDirector` phase thresholds or a Timeline; each stage enables its fire VFX, its `StealthLight` and damage volumes, its URP Volume weight, and its **carving volumes** (`NavMeshObstacle`, Carve Only Stationary on) so companions never path through fire; the arena boundary shrinks with the stage. The *reduce flicker* setting caps the stage VFX (5.17) |
| `TideClock` (Ch 15 sea-cave, the tide hall puzzle) | `ITideClock { TideState Current { get; } float Height { get; } void Play(TideScheduleDef schedule); void Set(TideState state); event Action<TideState> Changed; }` | **scheduled water-height states** (no simulation: one float per scene, act4 12): a `TideScheduleDef` lists (time or puzzle step → state, height, blend seconds); the water volume follows the height, and each state **toggles its NavMesh state layer** (pre-baked surfaces for low and high water, enabled and disabled: 5.4), so paths open and close with the tide |

#### 5.22.11 Hub pieces named by `world-and-hubs.md`

| Class or data | Does |
|---|---|
| `HubBoard` | the in-world list of open content (5.9; renamed from `QuestBoard`) |
| `StashService` | one global chest at each hub bed (`world-and-hubs.md` W14): moves non-key items between inventory and stash; saved in `world.stash` |
| `DialogueTrigger` | a companion talk spot (A1, B1, C4, D1): a trigger volume + condition + Saga sequence id + once or repeatable; counted by the density heat-map as content |
| `HubStateDef` | per hub state: the state layer scene, the Volume profile, the NPC schedules, which exits are open, which content is offered (`world-and-hubs.md` 14) |
| `ExitDef` | destination scene(s), travel-cut clip, unlock condition (flag), riding-map entry (`world-and-hubs.md` 14) |

---

## 6. Porting the browser prototype

### 6.1 What exists (measured)

I loaded every content file of `game/js/content/` in Node's `vm` module with a stub
`Game.registerScenes` (in the prototype's load order: prologue, ch1–ch5, hubs,
sidequests_act1) and counted the result. The content is written with helper functions (`S`, `AS`,
`N`, `T`, `B`, `A`, `M`, `X`, `W`, `E`, `G`, `IF`, `C`, `CS`) and a few computed conditions, so it
must be **executed**, not parsed as text; executing it in `vm` works with no browser.

| Measure | Count |
|---|---|
| Scenes | **184**: Prologue 18, Ch 1 25, Ch 2 18, Ch 3 19, Ch 4 25, Ch 5 14, act end 1, hubs 12, side quests 52 |
| Chapters (`chapter` nodes as chapter cards) | 6 chapter starts (12 `chapter` nodes in all, counting act cards and side-quest cards) |
| Nodes | **5,849** |
| Node types | `say` 2,180 · `narrate` 1,278 · `think` 612 · `if` 359 · `bg` 247 · `effects` 217 · `choice` 195 (537 options) · `goto` 192 · `cutscene` 189 (739 shots) · `ambient` 161 · `music` 110 · `sfx` 71 · `chapter` 12 · `combat` 9 · `stealth` 7 · `wait` 5 · `shieldwall` 2 · `hub` 2 · `end` 1 |
| Mini-games | stealth: `pro_yard` 1, `ch3_free_cenwulf` 2, `ch4_bathhouse` 2, `sq_cliffs` 2; combat: `duel` 3, `holmgang` 1, `gauntlet` 5; shield-wall: `training` 1, `ashby_ridge` 1 |
| Words | about **86,700** in all branches (spoken, narrated, thought, captions and options) |
| Computed conditions | 42 function conditions: 40 are the seasonal `SPRING` check (`s.lastHub === 'hub_spring'`, used by the `SCS` helper and `IF(SPRING, …)` in `sidequests_act1.js`) and 2 are weapon checks (`ch1.js` lines 839 and 842: `st.weapon === 'dane_axe'` / `'sword'`) |

The scratch script that produced these numbers is the seed of the export tool below.

### 6.2 The pipeline

```
game/js/content/*.js
   │  (1) Tools/saga-export/export.mjs     Node 18+, vm, stubbed Game; no browser
   ▼
export/prototype.json                       every scene as plain JSON; functions replaced
   │  (2) Tools/saga-export/convert.mjs     + PortMap.csv + SpeakerMap.csv + StageMap.csv
   ▼
Assets/_Wolf/Content/Saga/act1/*.saga       one file per chapter or quest; stable #ln: line ids
   │  (3) SagaImporter (ScriptedImporter, Wolf.Editor)
   ▼
SagaScriptAsset + SagaSequence SOs          compiled steps; line table entries; validation report
   │  (4) Line table sync (Wolf.Editor)
   ▼
String Table Collections ST_<chapter>       English source text keyed by line id (5.16)
```

| Step | Detail |
|---|---|
| (1) Export | Runs each content file in one shared `vm` context with a stub `window.Game` whose `registerScenes` collects scenes. Function-valued conditions are replaced by calling a **known-function table**: the export compares the function's source to the two known shapes (`lastHub === 'hub_spring'`, `weapon === '…'`) and writes the serializable form (`{ "hubstate": ["sigtrygg_steading", "spring"] }`, `{ "weapon": "dane_axe" }`). **Any unknown function fails the export** with the scene id and node path. Output is stable (sorted keys) so diffs are readable. |
| (2) Convert | Writes `.saga` text (section 7). Uses three hand-kept tables: `PortMap.csv` (prototype scene id → Saga sequence id, e.g. `ch1_holmgang` → `dlg_ch01_holmgang`; and which file it goes in), `SpeakerMap.csv` (`who` + display `name` → bible character id, e.g. `dane_warrior` + "Asgeir" → `asgeir`, `eydis` + "Eydis (age 10)" → `eydis_young`), `StageMap.csv` (prototype backgrounds, fx, camera moves, ambient, music and sfx names → level ids, `AmbienceDef`, `MusicStateDef`, `[stage]` hints). An unmapped id is an error, not a guess. |
| (3) Import | The `SagaImporter` (`.saga` is a text asset with a `ScriptedImporter`) parses, compiles conditions and effects with the shared grammar (4.3), assigns or checks `#ln:` ids, and produces the assets. Import errors appear in the Console with file and line. |
| (4) Line sync | Adds new line ids to the chapter's String Table, updates changed English text (marking translations as needing review), and **never deletes** a key automatically (removed lines are listed for a human). |

**Round-trip rule.** After the first conversion, the `.saga` files are the source of truth; the
prototype is frozen as a reference. The converter can be re-run into a scratch folder and diffed to
catch anything missed, but it never overwrites edited `.saga` files.

### 6.3 Node mapping

| Prototype node | Saga form (section 7) | Notes |
|---|---|---|
| `say` (`who`, `text`, `mood`, `lang`) | `ulfr(mood=angry, lang=norse): text #ln:…` | speaker via `SpeakerMap`; `player` stays `player` (the shown name follows `playerName`: bible 1.1); `lang` defaults to the speaker's language |
| `say` with `name` (the `AS` helper) | same, with the mapped bible id | generic speakers with a one-off name get the bible's id where one exists, otherwise `generic_<role>` with `name=` |
| `narrate` | `[stage: …]` | **narration never becomes voice-over** (act1 2.3): it becomes a staging note for layout (animation, camera, a gameplay moment). The text is kept in the note so nothing is lost |
| `think` | `think: text #ln:…` | marked `voiced` only for at most two per scene (act1 2.3); the rest go to Journal ▸ Thoughts. The converter marks none as voiced; the writer picks |
| `bg`, `fx`, `camera` | `[stage: place=…, fx=…, cam=…]` | via `StageMap`; in Unity the level is already there, so most become camera hints or are dropped |
| `ambient`, `music`, `sfx` | `[stage: amb=…]`, `[music: …]`, `[sfx: …]` | `MusicStateDef` and `AmbienceDef` ids |
| `wait` | dropped | pacing comes from staging, not from timed waits (budget 7.3: no unskippable waits) |
| `effects` | `{ kin +10; set ch1_defied_hrolf }` | the ENGINE effect schema maps one-to-one to the effect grammar (4.3) |
| `if` / `else` | `if cond:` / `else:` blocks | conditions map one-to-one; the two function conditions as in 6.2 |
| `choice` (`prompt`, `options`, `timer`) | `choice "prompt" timer=8:` with `->` options | option fields `if` (hidden), `requires` (shown locked), `effects`, `goto`, `default` (the silent option for timed choices) |
| `goto` | `goto dlg_…` | via `PortMap` |
| `cutscene` (`shots`) | `cutscene cs_…` and a `CutsceneDef` **stub** | each shot (`bg`, `fx`, `camera`, `caption`, `closeup`) becomes a row in the stub's shot list for the layout artist; captions are staging notes, not subtitles; `closeup` → a shot hint (`close ulfr`, with the `detail`) |
| `chapter` | `chapter ch01 "Ulfr Sigtryggsson" place=sigtrygg_steading year=882` | the chapter card (localized text) |
| `combat` (`mode`, `enemies`, `loseMode`, `branches`) | `encounter combat enc_…:` with `win:` / `lose:` blocks | `duel` → a duel `EncounterDef`; `holmgang` → the holmgang rules; `gauntlet` → a wave skirmish (act1 section 3); `enemies` → archetype ids; `loseMode: retry` → no lose branch, retry; `tutorial: true` → the encounter's tutorial prompts |
| `stealth` (`mission`, `armour`) | `encounter stealth enc_…:` with result blocks | `pro_yard` → `enc_pro_yard`, `ch3_free_cenwulf` → `enc_ch03_free_cenwulf`, `ch4_bathhouse` → `enc_ch04_bathhouse`, `sq_cliffs` → `enc_sq_cliffs`; results `win`, `caught`, `partial` keep their names |
| `shieldwall` (`mission`) | `encounter shieldwall enc_…:` | `training` → `enc_pro_wall_training`, `ashby_ridge` → `enc_ch05_ashby_ridge` (with the act1 last-stand thresholds) |
| `hub` | `hub sigtrygg_steading state=winter` | the hub's options become `HubDef` entries and quest givers; the prototype's hub menu is replaced by the 3D hub |
| `end` | `end act1` | the Act I end screen becomes the Act II handover |

### 6.4 What ports directly and what is new

| Content | Ports | Changes on the way |
|---|---|---|
| Prologue, Ch 1–5 spoken lines | yes | trimmed to the act1 2.3 targets (Prologue whole; Ch 1 −10%; Ch 2 −15%; Ch 3 −15%; Ch 4 −25%; Ch 5 −10%) by the writer, in the `.saga` files after conversion |
| Choices and effects | yes, one-to-one | the act1 key-choice changes (new options, new flags with the `ch*_` prefix) are added by hand |
| Think lines | yes, as Thoughts | at most two voiced per scene |
| Narration and cutscene captions | as staging notes | become level layout, animation, Timeline shots |
| Hubs (12 scenes) | partly | talk scenes and side-quest dialogue port; the menu structure becomes the 3D hubs of `world-and-hubs.md` |
| Side quests Act I (52 scenes) | yes | routes and steps from `side-content.md` (new routes such as SQ2's three nights are new gameplay around ported dialogue) |
| Mini-games | no (rules only) | rebuilt as 3D encounters (5.3–5.6) |
| Acts II–IV, Epilogue | not in the prototype | written directly as `.saga` from the act documents |

### 6.5 Validator parity

The prototype's `Game.Debug.validate()` and its 19 deliberately broken scenes (`game/tests/README.md`
part a) are ported as **EditMode tests of the Saga validator**: each broken fixture is rewritten
as a small `.saga` file under `Tests/EditMode/Fixtures/Broken/` and the test fails if the validator
does not report it. The checks: bad `goto` targets, unknown fields, unknown sounds, items,
encounters and enemies, flags read but never set (and set but never read, as a warning), sequences
that fall off the end without a `goto`, `end` or `hub`, duplicate line ids, and duplicate sequence
ids. The prototype's other test parts become the story bot (8.4): random runs (b), directed hub
runs (c), coverage (d), save round trip (e) and chapter starts (f).

---

## 7. The Saga Script format

A Saga file is UTF-8 text, indentation-based (4 spaces), one or more **sequences** per file.
It is designed to be written by hand, diffed in git, and converted from the prototype without loss.

### 7.1 Example

```
# file: Content/Saga/act1/ch01_holmgang.saga
=== dlg_ch01_holmgang_eve  place=sigtrygg_steading  checkpoint=ch01_cp3
[stage: night; the hall emptying; Eydis by the hearth]
[music: night_before]
eydis(mood=worried): You haven't slept. #ln:ch01_hg_001
player: Neither have you. #ln:ch01_hg_002
think: Bjarki is faster than me. He is not smarter. #ln:ch01_hg_003 voiced
choice "What do you tell Eydis?":
    -> "I'm afraid." { set ch1_told_eydis_afraid; bond.eydis +1 } #ln:ch01_hg_004
        eydis(mood=soft): Good. Afraid men keep their shields up. #ln:ch01_hg_005
    -> "[N] Thor will guide my axe." { set ch1_prayed_thor } if weapon == dane_axe #ln:ch01_hg_006
        goto dlg_ch01_holmgang_dawn
    -> "Leave me be." default #ln:ch01_hg_007
goto dlg_ch01_holmgang_dawn

=== dlg_ch01_holmgang_dawn
cutscene cs_ch01_cloak
beat ch01_b07_holmgang  type=C,D  minutes=4.5  systems=CombatDirector,DialogueRunner
encounter holmgang enc_ch01_holmgang:
    win:
        choice "Bjarki yields." key:
            -> "Kill him." { set bjarki_dead } #ln:ch01_hg_020
            -> "Spare him." { set bjarki_spared } #ln:ch01_hg_021
            -> "Three marks of silver." { set ch1_bjarki_ransomed } #ln:ch01_hg_022
    lose:
        { set lost_to_bjarki }
        hrolf(mood=sneer, lang=norse): The fosterling falls. #ln:ch01_hg_030
checkpoint ch01_cp4
goto dlg_ch01_aftermath
```

(The lines and numbers in the example show the format only; the real Ch 1 text and effects come from
the prototype and act1.)

### 7.2 Statements

| Statement | Form | Notes |
|---|---|---|
| Sequence header | `=== <id> [key=value …]` | id is a `dlg_`, `bark_` or `cs_` id; optional `place=`, `checkpoint=`, `music=` |
| Line | `<speaker>[(mood=…, lang=…, cam=…)]: text #ln:<id>` | speaker is a bible character id or `player`; `lang` is `norse`, `english`, `latin`; text may hold Smart String fields (`{playerName}`) |
| Think | `think: text #ln:<id> [voiced]` | Ulfr's inner voice |
| Staging | `[stage: free text]`, `[cam: …]`, `[music: id]`, `[sfx: id]`, `[amb: id]`, `[anim: speaker clip]`, `[look: a b]`, `[move: speaker mark]` | hints for the host; ignored by the bot |
| Choice | `choice ["prompt"] [timer=N] [key]:` then `-> "option" [{effects}] [if cond] [requires cond "reason"] [default] #ln:<id>` with an indented block | `if` hides, `requires` shows locked; one `default` needed when `timer` is set |
| Effects | `{ effect; effect; … }` | grammar 4.3 |
| Branch | `if cond:` / `elif cond:` / `else:` | grammar 4.3 |
| Jump | `goto <id>`, `call <id>` (returns), `return` | |
| Encounter | `encounter <combat\|holmgang\|stealth\|shieldwall\|battle\|minigame\|chase\|tail> <enc_id>:` then `<result>:` blocks | results must cover the `EncounterDef`'s declared results (validator) |
| Cutscene | `cutscene <cs_id> [part=<name>]` | `part=` plays one Timeline part of a cutscene that is split at a choice (5.8); the choice itself is an ordinary `choice` between two `cutscene … part=` statements |
| Beat | `beat <id> type=<codes> minutes=<n> systems=<list>` | 5.7.6 and 8.4.6 |
| Hub | `hub <place id> state=<state>` | hands control to the hub until the next chapter starts |
| Checkpoint | `checkpoint <id>` | |
| Chapter card | `chapter <id> "title" place=<id> year=<n>` | |
| Quest | `quest <sq_id> <status> ["journal text"]` | also available as an effect |
| End | `end <act1\|act2\|act3\|act4>`; `end game` runs the `EndingResolver` | |
| Comment | `// …` | |

### 7.3 Line ids

Every spoken line, thought and choice option has a `#ln:` id, unique in the project, stable
forever (localization keys, VO file names, telemetry and the choices log use it). The importer
adds missing ids on first import (`<file prefix>_<counter>`, written back to the file) and refuses
duplicates. Moving a line keeps its id; rewriting a line keeps its id and marks the translation
for review.

### 7.4 Why a custom format pays for itself

| Need | How the format meets it |
|---|---|
| A one-to-one port of 5,849 prototype nodes | every prototype node type has a statement (6.3) |
| Gameplay inside dialogue (encounters, beats, hubs) | first-class statements with result branches; Yarn and Ink would need commands and external state machines for each |
| One condition and effect language | the same grammar as every asset (4.3) |
| A headless story bot | the runner is pure C# with no Unity reference (3.2), so the whole game's story graph runs in a test process |
| Localization and VO by line id | `#ln:` ids map straight to String Table keys and VO file names |
| Budget minutes in the content | `beat` metadata, read by the bot and by telemetry |

---

## 8. Testing, validation and performance

### 8.1 Test layers

| Layer | Where | Runs | Gate |
|---|---|---|---|
| EditMode unit tests | `Tests/EditMode` | every commit (about 2 min) | merge |
| Content validators | Editor code, also run as EditMode tests | every commit | merge and build |
| Story bot (short) | `Tests/EditMode` (pure C#, references only `Wolf.Rules`) | every commit: 200 random runs + all goal policies + the 8 ending scripts + the interval analysis (8.4.7) | merge |
| Story bot (long) | the same, plus a .NET console runner (`Tools/story-bot`) that compiles the `Wolf.Rules` sources (netstandard2.1, `LangVersion` 9) without Unity, in the cloud container or on the PC | nightly: 5,000 random runs + directed hub runs + the bounded ending search (8.4.7) | nightly report |
| PlayMode tests | `Tests/PlayMode` | every commit (smoke, about 8 min); nightly (full, once in "Use Existing Build" mode: 8.6) | merge (smoke) |
| Performance captures | a release build on the reference PC | weekly and at milestones | milestone |
| Playtests with telemetry | humans | per milestone (budget 7.2) | milestone |

### 8.2 EditMode tests (pure logic)

| Area | Tests |
|---|---|
| Tiers | every boundary of bible 4.2 (−100, −75, −74, −40, −39, −10, −9, 9, 10, 39, 40, 74, 75, 100) for all five factions |
| Endings | one case per row of bible 7.2 and each overlap note: Kinslayer + Wolf Alone (Kinslayer wins), Hall blocked by Folk 39, Lord and Jarl exclusive, 7a with `a4_final_both` and crown ≥ max(kin, army), 7b fallback; the Red Ground by `a4_fell_in_duel` and by the frontal-route condition; the name on the stone (bible 7.4) for each band |
| Meters | Name clamp and bands; Oath 0..5 cap and the toast text; bonds and trust caps (`trust.cenwulf` ≤ 3, and the side-content SC-12 cap at 1 after `sq_ships_cenwulf_found`); silver never below 0 |
| Conditions and effects | the grammar table of 4.3 row by row; error messages for bad input; unknown flag ids fail |
| Rules maths (`Wolf.Rules`) | `DamageResolver` (block arc, parry windows by difficulty and weapon, hooks, cleave, armour, wounds off on Skald), stamina and Winded, Valour gains, token allocation fairness, `WallMath` (push, morale events of combat 2.7), `BluffMath`, `DetectionMath`, prices, the faith multipliers by baptism, `WitanFavour` against act2's worked examples |
| Saves | round trip of a full state; every `SaveMigration` against its fixture; corrupted file falls back to `.bak`; a newer-schema file is refused cleanly |
| Saga | parser and compiler on every statement form (7.2); line-id assignment and duplicate refusal; the 19 broken fixtures (6.5) |
| Localization | the completeness check (5.16) on the current tables: every key has a **non-empty** value in every shipping locale (an empty entry shows *No translation found* in game) |
| Effects | `EffectDeclarationValidator` (8.4.7 rule 1): no gameplay system writes an undeclared story effect |
| Registries | every id referenced by any asset exists (8.5) |

### 8.3 PlayMode tests (need frames)

| Test | Checks |
|---|---|
| Scene smoke | every base and additive scene loads through `SceneService` with no errors, reaches `SceneReady`, and unloads cleanly (no leaked Addressables handles) |
| Navigation | for each level, `NavMesh.CalculatePath` from every spawn and player entry point to every objective and `BeatObjective` is `PathComplete`; every agent's `agentTypeID` has a baked surface (`initialize-ai-navigation` checks) |
| Combat feel | with `InputTestFixture`: a parry pressed at the edge of the window passes on each difficulty, and 1 frame later fails; light and heavy windups match `AttackDef` timings at 30, 60 and 144 fps; hit-stop restores `timeScale` to 1 every time |
| Tokens | in `S_combat_arena`, five enemies never have more than the difficulty's token count attacking at once over a 60 s fight |
| Stealth | a guard detects a crouched wool player in shadow at the expected time ±10%; mail noise rings reach the expected radius |
| Shield-wall | the beat clock stays in sync with the drum stem for 10 minutes (drift < 5 ms) |
| Effect declarations (runtime half) | in each encounter sandbox, a spy on `StoryState.Apply` fails the test if a system applies an effect its `EncounterDef` does not declare (8.4.7 rule 1) |
| Camera | `S_camera_eval`: the outdoor rig runs 10 minutes with no exception and no frame over 2 ms in Cinemachine (5.2) |
| Allocation soak | 10 minutes in a busy hub and a fight: average managed allocation ≤ 1 KB per frame, no GC spike over 1 ms (8.7) |
| Cutscene skip | skipping each cutscene at a random point applies the same effects and final state as watching it |
| Save and load | save mid-chapter, reload, continue: same Saga position, state and checkpoint; no effect applied twice (the prototype's part e) |
| Chapter starts | each chapter starts from `DevStartDef` presets and reaches its first beat (the prototype's part f) |
| Mode stack | pushing and popping modes always restores input map, camera rig, music state and telemetry type together |

### 8.4 The story bot

The story bot plays the **whole story graph** (every compiled Saga file, all acts, hubs and side
quests) through the real `SagaRunner` with a `BotHost` instead of the game. It needs no scenes, no
rendering and no Unity runtime, so a full playthrough takes milliseconds.

#### 8.4.1 What the bot host does

| Step | Bot behaviour |
|---|---|
| Lines, thoughts, staging | counted (words per beat, for 8.4.6), otherwise skipped |
| Choice | asks the run's **policy**; options hidden by `if` are not offered; locked `requires` options are not offered |
| Encounter | picks a result **and its declared effects** from the `EncounterDef`'s result table (8.4.7 rule 1): at random, forced by the policy, weighted by the expected rates (for example the Ch 3 *Free* route: clean 55%, caught, partial), or, for a declared variable range (the Ashby hold time), a value from the range; the bot applies exactly the effects the game's systems would |
| Beat | completes at once; adds its `minutes` to the run's estimate |
| Hub | asks the policy which open quests and activities to do, in what order, then which chapter prompt to take |
| Cutscene | applies the `CutsceneDef`'s effects; choices between cutscene parts are ordinary Saga `choice` statements (5.8), so the bot sees them like any other choice |
| Seeded roll | each named RNG stream (`a4_sigtrygg_roll` …) can be forced with `BotHost.OverrideRoll(stream, value)` (8.4.7 rule 3) |
| Parley, Witan, mini-games | `ParleyDuel` and `WitanFavour` are pure `Wolf.Rules` code, so the bot plays them for real with its policy choosing cards; other mini-games return a declared result |
| End | runs the `EndingResolver`; records the ending, the path and the state |

#### 8.4.2 Policies

| Policy | Purpose | Runs |
|---|---|---|
| Random (seeded) | find crashes, dead ends and unhandled states anywhere | 200 per commit, 5,000 nightly; any failing seed is replayable alone, like the prototype (`--seed`) |
| Goal-seeking, one per ending (8) | prove that each `a4_ending` value is reachable: the policy scores each option by how it moves the state toward that ending's condition (bible 7.2) and keeps the route rules (for example the Kinslayer policy kills Sigtrygg, keeps Folk falling and kills Osric) | every commit |
| Goal-seeking, one per Ch 15 route (6) | prove each `RouteDef`'s unlock rule can be met (`a4_route` = each value) | every commit |
| Faction extremes | push each faction to Sworn and to Blood-Enemy in turn; check every Blood-Enemy consequence fires | nightly |
| Directed hub runs | from prepared states, take **every option of every hub and every quest route** (the prototype's 63 directed runs, grown to all hubs): fails if any hub option or route is never taken | nightly |
| Critical only | take no optional content: the critical path for minutes (8.4.6) | every commit |
| Typical | take side content with the budget's take-up rates (`QuestDef` take-up) | every commit |
| Completionist | take everything | every commit |

#### 8.4.3 Static checks (no play needed)

| Check | Fails when |
|---|---|
| Reachability | a sequence cannot be reached from `dlg_pro_start` by any `goto`, `call`, encounter result, hub entry or quest |
| Dead ends | a sequence can fall off its end without `goto`, `return`, `hub` or `end` |
| Choice safety | a choice has no option without an `if` (so some state could offer nothing): it must have an unconditional option or a `default` |
| Encounter coverage | an `encounter` statement lacks a block for one of the `EncounterDef`'s declared results |
| Flags | a flag is read but never set anywhere (error) or set but never read (warning, as in the prototype); any flag not in the registry (error) |
| Beats | a `beat` has no matching `BeatObjective` in its level (error, 5.7.6) |

#### 8.4.4 Dynamic checks (per run)

A run fails if: the runner throws; it reaches a state with no valid option; it uses more than
**200,000** steps (the whole game; the prototype used 40,000 for Act I); it ends anywhere but
`end game`; a counter leaves its range; an effect writes an unregistered flag; or the ending stored
in `a4_ending` is not the one the `EndingResolver` gives for the final state.

#### 8.4.5 Coverage and the ending proof

After each batch the bot writes a report: sequences entered (must be 100% over the random,
goal and directed runs together), options taken (100% for hub options and quest routes; every key
choice option at least once), encounter results taken, flags set, and **the eight ending values
reached** (`red_ground`, `kinslayer`, `hall`, `wolf_alone`, `lord`, `jarl`, `lord_uneasy`,
`jarl_uneasy`). A missing ending fails the build. The proof is not the greedy goal policies alone
(they can fail to reach an ending and give no reason): it is the four checks of 8.4.7 together (the
ending scripts, the interval analysis, the bounded search and the declared-effect rules that make the
bot's state match the game's). The bot also writes one **fixture save per route and per ending**
(act4 section 12) for PlayMode tests, for the nightly in-engine ending job
(`production-roadmap.md` 2.2) and for designers (`DevStartDef`).

#### 8.4.6 Minutes estimate

Each run adds the `minutes` of every beat it completed (the beat sheets' first-attempt × retry
numbers, so retries are already inside). The report gives, per path:

| Check | Pass |
|---|---|
| Critical-only runs (all branches) | total between **434 and 530** minutes (482 ± 10%), and **no path under 434** (so no critical path drops below 7.2 h before side content) |
| Per chapter | each chapter within ±15% of its budget minutes on every branch (the budget's branch rule) |
| Typical runs | median **≥ 600** minutes (the 10-hour floor) and within 757 ± 10% |
| Completionist runs | within the 900–941 range ± 10% (810–1,035) |
| Words per beat | spoken words / 150 within ±20% of the beat's D + K minutes (act1 2.3 conversion), so dialogue cuts or growth are caught |
| XP curve | level at each chapter start within the target band (5.11) |

These are **estimates from design data**, not measurements. They protect the totals while content
is built; playtest telemetry (5.20) replaces them per chapter once a chapter is playable.

#### 8.4.7 What the bot can and cannot see, and the rules that close the gap

**The gap (review change T02).** The bot runs the Saga graph, so it only sees story effects that
pass through Saga statements. Effects applied by **gameplay systems** were invisible to it: the
Ashby hold timer that sets `ch5_held_short` / `_mid` / `_long` (5.5), Folk +1 per choke takedown on
Saxon guards (5.6), surrender and morale effects (`folk +2` / `army +1`, 5.3), Witan cards, the C1
troop counts that feed Whitestone, the seeded `a4_sigtrygg_roll`, and branches inside Timeline
assets. And greedy goal policies can miss an ending without saying why. So "the bot proves all 8
endings reachable" was not yet a proof. Six rules close the gap:

| # | Rule | How it is enforced |
|---|---|---|
| 1 | **Every story effect a gameplay system can apply is declared** on its `EncounterDef`: either in the **result table** (result → effects, e.g. `caught → church -5`) or as a **declared variable** with a range and its mapping (e.g. `ashby_hold_seconds: 0..90 → ch5_held_short <30, ch5_held_mid 30–59, ch5_held_long ≥60`; `chokes_on_saxons: 0..N → folk +1 each, cap per EncounterDef`; `surrenders_spared: 0..N → folk +1 each, cap +5 per chapter` (act4 1.6)). Systems call `EncounterEffects.Apply(declaredId, value)`, never `StoryState.Apply` directly | **`EffectDeclarationValidator`** (EditMode, build gate): a code scan fails on any `StoryState.Apply` call outside `Wolf.Rules`, the Saga host and `EncounterEffects`; an asset scan fails on any `EncounterEffects.Apply` id not declared on that encounter; a PlayMode spy (8.3) catches a runtime write of an undeclared effect. `BotHost` **enumerates** each encounter's declared results and the boundary values of each declared range (0, each threshold − 1, each threshold, max) |
| 2 | **No branching inside Timeline.** Cutscenes are split at each choice into parts, with a Saga `choice` between them (5.8). (The alternative, a `ChoiceSignal` → Saga-choice export table validated so every signal maps to a choice, was rejected as more upkeep) | an import validator fails a `CutsceneDef` whose Timelines contain any non-whitelisted Signal |
| 3 | **Every random roll is a named, seeded stream** (`a4_sigtrygg_roll`, `ch3_free_clean`, `bluff_<guard>` …) from `Wolf.Core`'s RNG service, declared on the asset that rolls it with its outcomes | `BotHost.OverrideRoll(stream, value)` lets the bot **enumerate every outcome** (for `a4_sigtrygg_roll`: survives / dies); a code scan fails on `UnityEngine.Random` or `System.Random` in gameplay code |
| 4 | **The ending proof has four parts**, all in `Wolf.Rules` and run as EditMode tests: (a) **8 authored ending scripts**, one per ending value: a Saga choice list (plus encounter results and roll overrides) replayed from `dlg_pro_start` as a regression test that must end on its ending; (b) a **static interval analysis** that propagates min and max reachable values of every faction, the Name meter, Oath, bonds and every ending variable chapter by chapter, and reports their ranges at the Ch 15 start, failing if an ending's condition (bible 7.2) cannot be satisfied inside them; (c) a **bounded search** over the roughly **40 key choices** (bible and act documents' key and major choices, each with 2–5 options), depth-limited and memoised on the state that the ending conditions read, that reports **any ending it cannot reach together with the blocking condition** (for example "`hall` needs folk ≥ 40 at Ch 16; max reachable 37 when `a3_sigtrygg_killed`"); (d) the existing greedy goal policies, kept for speed and coverage | (a) every commit; (b) every commit (it is a single pass); (c) nightly in the cloud console runner. *Search size assumption:* key choices are mostly independent between chapters once states are merged by what the endings read, so the memoised state count stays in the tens of thousands; a time cap of 10 minutes reports "inconclusive" rather than passing |
| 5 | **XP and level maths live in `Wolf.Rules`** (`Wolf.Progression.Rules`: 5.11), not in a Unity assembly, so the bot's XP-curve check (8.4.6) uses the game's own formula | assembly references (3.2) |
| 6 | **The bot is a netstandard2.1, `LangVersion` 9 library** (the `Wolf.Rules` assembly), so the same code runs in Unity's EditMode tests and in the cloud container's `Tools/story-bot` console host | the cloud compile check (8.5) |

With these rules the bot's state after an encounter is the state the game would have, every
random outcome is enumerable, every cutscene choice is a Saga choice, and an unreachable ending
comes with a reason. The in-engine side (does each ending actually play through in the scenes?) is
the nightly ending job of the route runner (`production-roadmap.md` 2.2).

### 8.5 Content validators (build gates)

Run on import, as EditMode tests, and before every build; a failure stops the build.

| Validator | Checks |
|---|---|
| Ids | every id used in any asset exists in its registry (characters, places, items, flags, quests, encounters, cutscenes, barks); prefixes match (`dlg_`, `cs_`, `enc_`, `bark_`, `L_`, `sq_`) |
| Flags | the flag registry is generated from the bible's tables and the act documents' "New flags" tables (4.2); every flag has an act prefix rule (bible 6.1) |
| Saga | 6.5 and 8.4.3 |
| Quests | side-content 15.2 (step minutes add up within ±15%, type mix, registered flags, a two-bloods note and a closing event, registered items); XP = 2 × minutes (warning); travel cuts and fast travel carry 0 minutes (side-content 0.1) |
| **Word ceiling** (audit pass 2, F2) | `SagaImporter` counts the spoken words of every scene and sums them per chapter and per optional talk. Ceiling = (D minutes × 128) + (K minutes × 90) from the beat's budget row. **Warning** at a scene more than 10% over its beat; **import fails** when a chapter is more than 10% over its ceiling. The fix is never to delete written lines unread: move the surplus into a counted optional talk (A1, B1, C4, D1) and re-import. The report lists words, ceiling and the % over per chapter |
| Encounters | every enemy archetype exists; every result has a branch; waves fit the token and agent limits (8.7) |
| Levels | every `BeatObjective` and spawn on the NavMesh (8.3); checkpoint spacing ≤ 3 minutes of beat time; no `Default-Material` and no default font anywhere (`craft-game-floors`) |
| Localization | completeness (5.16): no missing **or empty** entry in a shipping locale |
| Effects | `EffectDeclarationValidator` (8.4.7 rule 1); every random roll uses a named stream (rule 3); no non-whitelisted Signal in a cutscene Timeline (rule 2) |
| UI | the USS lint (5.15): no `gap`, `z-index`, `box-shadow` or inline `style=` |
| Addressables | every `VisualDef` has a placeholder reference (9.3); no asset in `Resources/`; no duplicate assets across groups (Addressables Analyze rules) |
| Assemblies and packages | `Wolf.Rules` references no `UnityEngine` (it cannot: `noEngineReferences`) and its sources compile as netstandard2.1 / `LangVersion` 9 in the cloud console host; no `Wolf.DevTools` type outside `#if WOLF_DEV`; no `com.unity.services.*` package and no `Assets/PlayerAuthentication/`, `Assets/LiveOps/` or `Assets/PlayerSave/` (1.2); no Graph Toolkit reference (2.1); every package pinned to an exact version (2.1) |

### 8.6 Continuous integration

**One route: Windows Task Scheduler on the user's PC** (review change T14; the self-hosted runner
option is dropped, so there is one CI set-up to maintain and no second licence seat). Commands use
the Unity CLI (`unity-cli` reference, `build-run-test.md`); reports go to a folder outside the
repository.

**Where the jobs run (review change T05).** `unity test` starts its own batch Editor and **refuses a
project that is already open in an Editor (exit 6)**, and on the user's PC the Editor is usually
open on the working copy. So the scheduled jobs never touch the working copy:

| Context | Where | How tests run |
|---|---|---|
| Per-commit and nightly jobs | a **dedicated CI worktree**, `git worktree add ../wolf-ci` (or `unity vcs git worktree add ../wolf-ci`), checked out to the commit under test (`git -C ../wolf-ci checkout --detach <sha>`), with **its own `Library/`** kept between runs so imports stay incremental. **Nobody opens it in an Editor** | `unity test` / `unity build` against `../wolf-ci/viking-game/unity/WolfOfTwoBloods`, environment `UNITY_NO_CLOUD=1` |
| Interactive sessions (the Editor is open on the working copy) | the open Editor | the Pipeline's **`run_tests`** command, and **only when `editor_status` reports `playMode: stopped`**; if the user is playing, ask, never close their Editor |
| Unity 7 rehearsals | their own worktree `../wolf-u7` (1.5) | as the CI worktree |

The PC holds at most two Editors at once (`production-roadmap.md` 0.3); the CI worktree's batch
Editor counts as one while it runs, so the nightly job starts at a time the user is not working
(default 02:00) and per-commit runs wait if two Editors are already up.

```
unity test  <ci>  --mode EditMode  --output <reports>/editmode.xml --timeout 900
unity test  <ci>  --mode PlayMode  --output <reports>/playmode.xml --filter "Wolf.Tests.PlayMode.Smoke" --timeout 1800
unity build <ci>  --profile "Windows Release" --output <builds>/WolfOfTwoBloods.exe --timeout 3600
```

| Exit code | Meaning | CI action |
|---|---|---|
| 0 | passed (tests) or built (build) | continue |
| 8 | tests ran and some failed | **fail**; never retried on the same code (fix, then `--rerun-failed`) |
| 14 | timeout | **infrastructure-or-hang**: raise the timeout or fix the hang, then retry once |
| 6 | no verdict: compile error, licence, Editor crash, project already open (`unity test`), or a **failed build** (`unity build`: the CLI's verdict from the Editor log, even when Unity exited 0: 1.3) | **infrastructure** (or build failure): fix the cause, then retry once |
| 15 | a job the command waited on finished unsuccessfully | **infrastructure**: inspect the log, retry once |

**Addressables content (review change T06).** A player build without fresh Addressables content
ships missing or stale bundles. So `AddressableAssetSettings` has **Build Addressables on Player
Build** on (and **Build Remote Catalog** off: all content is local, 9.4); every `unity build` then
rebuilds content first. PlayMode tests normally run with the Play Mode Script *Use Asset Database*,
which cannot catch broken Addressables dependencies, so the nightly job runs the full PlayMode
suite **a second time with the Play Mode Script *Use Existing Build*** after the build's content
build. `--affected` test selection does not see Addressables dependencies, so it is **never** used
for a change that touches Addressables groups, scenes, visuals or `VisualDef`s; the nightly job
always runs the full suites.

During development, iterating uses `--filter` and `--affected --since <ref>` (code-only changes)
to run only what a change can reach, with a full run before merging (the `unity-cli` guidance).
Nightly, in order: the long story bot and the bounded ending search (cloud or PC console host), the
full EditMode and PlayMode suites (Asset Database mode), the `Windows Release` build (with its
Addressables content build), the PlayMode suite again in *Use Existing Build* mode, the route
runner's chapter shards and the ending job (`production-roadmap.md` 2.2), and a macOS build on a
Mac from M3 if one is available.

### 8.7 Performance budgets

**Reference PC (mid-range):** RTX 3060 or RX 6600 class GPU, 6-core CPU (Ryzen 5 3600 / Core
i5-10400 class), 16 GB RAM, SATA SSD; target **60 fps at 1080p, High**. **Minimum PC:** GTX 1060
6 GB / RX 580 class, 4-core CPU, 8 GB RAM; target **30 fps at 1080p, Low** (or 720p Medium).
macOS: Apple M1 at 1080p Medium, 60 fps target. All targets are for final art; placeholder builds
must beat them with margin.

**Frame budget at 60 fps (16.7 ms), main thread:**

| Area | Budget | Notes |
|---|---|---|
| Gameplay scripts (player, combat, story, UI logic) | 3.0 ms | no per-frame `Find*`, no LINQ in hot paths |
| AI and perception | 2.0 ms | perception ticks staggered (each guard every 4th frame); 30 agents max |
| Animation | 2.0 ms | Animator culling; formation soldiers and far crowds have no Animator (procedural Shader Graph sway: 5.5) |
| Physics | 1.5 ms | fixed step 50 Hz; non-alloc queries only |
| Culling and render setup on the main thread | 1.0 ms | SRP Batcher, GPU Resident Drawer, `FormationRenderer` matrix uploads |
| UI Toolkit | 0.5 ms | per-frame HUD values set directly, not bound (5.15) |
| Audio | 0.5 ms | |
| Streaming and loading work | 0.5 ms | async loading with a per-frame integration limit |
| Headroom | 5.7 ms | spikes, incremental GC slices (allocation rule below) |

The render thread runs in parallel with the main thread, so it has **its own budget** (review
change T19; an earlier draft listed it as a main-thread line):

| Render thread (CPU) | Budget | Notes |
|---|---|---|
| Command submission | **≤ 8 ms** | SRP Batcher, GPU Resident Drawer for static props, crowds and formation soldiers up to ~300 per block, `Graphics.RenderMeshInstanced` chunks above that (5.5) |

**GPU:** 14 ms at 1080p High on the reference GPU (post-processing ≤ 1.5 ms; shadows ≤ 3 ms).

| Budget | Value |
|---|---|
| SRP batches / draw calls | ≤ 2,000 typical, ≤ 3,000 peak (Whitestone, Ch 10 burning); Fens hub < 1,500 after instancing reeds (act3) |
| Triangles in view | ≤ 3 M typical, 5 M peak (final art) |
| Managed allocations | **≤ 1 KB per frame in gameplay**, and **no GC spike over 1 ms during a 10-minute soak** with incremental GC on (review change T19: 0 B per frame is not realistic with UI Toolkit, Localization and Addressables in the frame); menus ≤ 4 KB per frame; our own `Update` paths still allocate nothing (3.8) |
| RAM (process) | ≤ 6 GB on the reference PC with final art; ≤ 4 GB with placeholders |
| VRAM | ≤ 5 GB High, ≤ 3 GB Low |
| Chapter load (SSD) | ≤ 15 s, hidden behind a chapter card or travel cut (`world-and-hubs.md` 3.6: cuts ≤ 20 s) |
| Streamed cell load | ≤ 4 s (3.7) |
| Checkpoint retry | ≤ 5 s (5.19) |
| Save | ≤ 5 ms on the main thread (serialize on a worker, write atomically) |
| Active agents | ≤ 30 fighting `NavMeshAgent`s; ≤ 16 full combatants in a shield-wall clash; **non-fighting movers outside that cap** on splines or flow splines (formation soldiers, fleeing townsfolk, Fens skaters and punts, horses: 5.4, 5.22); formation soldiers and crowds drawn as in 5.5 (Whitestone ~400 soldiers; Ch 7 arrival ~120 NPCs; the Act IV moor army) |
| Particles | fire particles capped per camera frustum (act2); a quality setting halves counts |

**Settings that scale:** render scale and upscaler, shadow distance and cascades, crowd density
(100 / 60 / 30%: act3), particle density, LOD bias, post-processing quality, texture quality.

**How it is checked:** Profiler captures of fixed camera paths in each hub and in the four
heaviest scenes (Whitestone, Ch 10 burning, the Haldwick finale, the Fens), compared with the
Profile Analyzer each week; the Memory Profiler at each milestone; Project Auditor (where present)
for code and settings issues.

---

## 9. Placeholder art and how real art swaps in

### 9.1 Principles

1. **Gameplay prefabs never contain meshes.** A character, prop or level module is a gameplay
   prefab (colliders, hurtboxes, sockets, scripts) plus a **visual** loaded by key. Swapping art
   never touches gameplay data, scenes or code.
2. **Primitive but proud** (`craft-game-floors`): capsules, boxes and simple rigs in the bible's
   faction colours (bible 1.2), lit and post-processed properly, with readable silhouettes and one
   signature prop each. Never Unity's `Default-Material`, never an unstyled default font.
3. **Every size comes from data** (`CharacterDef` height and build, `PlaceDef` dimensions), so
   final art is made to fit the gameplay, not the other way round.

### 9.2 The humanoid base

| Part | Placeholder | Final |
|---|---|---|
| Rig | one shared humanoid rig (a free CC0 rig, for example the one shipped with a CC0 animation library: 9.7) retargeted through Unity's Humanoid avatar | the final rig, also Humanoid, so all clips retarget |
| Body | capsule body, sphere head, box hands, scaled to the bible's height and build (for example Waldric 2.0 m, Bjarki 1.80 m, Kolbeinn 1.70 m) | the final model |
| Colour | the faction colour code (bible 1.2): Kin ember red-brown `#8a3b1e`, Great Army charcoal `#1e1b1f`, Crown royal blue `#2c4f86`, Church undyed brown `#6b5136` with a white collar, Folk moss green `#5d6b3a`, Haldwick blue and gold | final materials |
| Signature prop | the bible's one prop per character (Sigtrygg's grey-wolf shield, Hrolf's Dane axe, Osric's silver boar's-head ring, Wynstan's wax tablet …) as primitives | final props |
| Sockets | `hand_r`, `hand_l`, `shield`, `back_shield`, `belt_seax`, `head`, `weapon_tip`, `weapon_base`, `look_target` | the same names on the final rig (a validator checks them) |
| Hurtboxes | capsules generated from `CharacterDef` sizes on the gameplay prefab | unchanged |
| Name tag | a world-space name tag in development builds (act2 placeholder note) | off in release |

**Ages.** Each age is its own character id and asset (bible 1.1: `aldric_child`, `ulfr_teen`,
`ulfr`), so the child and adult hero swap visuals separately.

### 9.3 Visual definitions and the art tier

Rewritten in review change T14: the earlier plan loaded each visual by an Addressables key **plus**
a tier label (the intersection of a key and a label), which is fragile (a mislabelled asset loads
silently wrong, and label intersection lookups are easy to get wrong). Now each visual has a
**`VisualDef`** ScriptableObject (`Content/Visuals/vis_<kind>_<id>.asset`, ids `vis_char_<id>`,
`vis_prop_<id>`, `vis_mod_<id>`, `vis_wpn_<id>` as before) holding two plain references:

| Field | Meaning |
|---|---|
| `placeholder` | `AssetReferenceGameObject`: always set (a validator fails a `VisualDef` without one) |
| `final` | `AssetReferenceGameObject`: empty until real art exists |
| `sockets`, `scale`, `notes` | checked by the visual validator (9.9) |

One **global `VisualTier` switch** (`Placeholder` or `Final`, a project setting per build profile,
overridable in the dev console) decides what `VisualLoader` loads: `Final` loads `final` when it is
set and falls back to `placeholder` when it is empty. So:

| Situation | Result |
|---|---|
| Only a placeholder exists | the placeholder loads |
| A final has been added to the `VisualDef` | the final loads in builds set to `Final` |
| A developer wants to compare | switch `VisualTier` to `Placeholder` (dev console) |
| A final asset breaks | clear its `final` field; the placeholder returns with no code change |

`CharacterVisual` and `PropVisual` components on gameplay prefabs hold only the `VisualDef`.
Animation differences come from the `AnimationSetDef` (an `AnimatorOverrideController` per weapon or
character type), so a final character with its own clips swaps those too, by data.

### 9.4 Addressables groups

| Group | Contents | Packing |
|---|---|---|
| `Core` | Boot, Core and Frontend scenes, UI, fonts, shared materials, the player, `ST_ui` and the other UI string tables | packed together, local |
| `Scenes_<act>` | base, state and mission scenes of one act | one bundle per scene |
| `Cells_<hub>` | streamed cells | one bundle per cell |
| `Vis_Placeholder` | every visual referenced by a `VisualDef.placeholder` | packed by family (characters, props, modules) |
| `Vis_Final_<act>` | every visual referenced by a `VisualDef.final`, grouped by where it first appears | packed by family |
| `VO_<locale>_<act>` | voice clips (generated or final, 5.14) | one bundle per chapter |
| `Loc_<locale>` | dialogue String Tables, only once a second locale is approved (5.16) | one bundle per table collection |

All groups are local (no remote content; **Build Remote Catalog off**). Content is rebuilt on every
player build (**Build Addressables on Player Build** on: 8.6). The Addressables Analyze rules
(duplicate dependencies, scene-to-bundle checks) run in the validators (8.5).

### 9.5 Greybox levels

| Rule | Detail |
|---|---|
| Building | ProBuilder for walls, floors, stairs and ramps; prefab modules on a 0.5 m grid (wall 4 m, door 1.2 × 2.2 m, hall bays 4 m) |
| Collision | separate simple collision meshes named `Col_*` on a collision layer; render meshes have no colliders. The NavMesh is baked from **physics colliders** so a final mesh swap cannot change the walkable area |
| Landmarks | each level's landmarks (the bell tower, hall door-posts, the bower stair: act2) are modelled roughly early so players can navigate by them; the 30-second rule is checked on greybox (5.13) |
| Swap | a module's visual swaps by key (9.3); the `Col_` mesh stays unless the designer changes it, which re-bakes the NavMesh and re-runs the path tests (8.3) |
| Terrain | Unity Terrain for the Fens, the riding rings and the road; final terrain textures swap by layer |

### 9.6 Materials, palette and look

| Item | Rule |
|---|---|
| Materials | a small set of shared URP Lit materials per palette colour (`PaletteDef`), so the SRP Batcher batches them; **no `MaterialPropertyBlock`s** on placeholder characters (they break SRP Batcher batching), colour variants are separate shared materials |
| Palette | `PaletteDef` holds the bible 1.2 colours plus world colours (thatch, timber, stone, snow, mud, water) |
| Act II colour list | act2 section 13 lists a different placeholder palette (Saxon blue, Danish red, Osric's household green, Church white, townsfolk brown). The bible's palette wins (it is binding); Osric's household needs its own entry, which the bible does not yet give (Q3) |
| Lighting (rewritten in review change T09) | **real-time sun and moon** directional lights everywhere, driven by `TimeOfDayService` (5.22.2), plus real-time local lights for fires (Forward+). **Greybox (M0–M3): no lightmaps and no baked GI at all**; ambient from a gradient per slot and SSAO. **Final art:** **Adaptive Probe Volumes** with **2 lighting scenarios, Day and Night, blended** for dawn and dusk, and **one Baking Set per base scene together with its state scenes** (so 2 bakes per Baking Set, not one per time slot). *Why not one baked lightmap scenario per slot:* it multiplies bake time and storage by the slot count for every scene, and lightmaps cannot blend between scenarios (only APV can), which is unrealistic for one developer and slows every iteration. Stealth never reads probe or lightmap data (5.6) |
| Post-processing | one global Volume per hub state and time slot, local Volumes for interiors and special areas; `overrideState` set on every override used; runtime changes go to `volume.weight` or the instanced `volume.profile`, never the shared asset (`urp-postprocessing`); HDR on; camera post-processing on |
| Decals | URP Decal Projectors (the Decal renderer feature) for ice cracks, blood, scorch, tracking trails |
| VFX | fire, smoke, snow and rain as particle systems at first; VFX Graph only where a particle system cannot do it (M3, optional) |

### 9.7 Animation placeholders

**Sources, in order of preference (review change T12).**

| Order | Source | Why |
|---|---|---|
| 1 | **CC0 animation libraries that download without an account** (for example the Quaternius Universal Animation Library), fetched by a script on the PC (`Tools/anim-import/fetch`) | no login, no manual clicking, and CC0 terms allow redistribution |
| 2 | **GEN**: poses and short clips keyed in the Animation window, procedural lip-flap and IK | rare actions (child hides, pair clips, punt and oar strokes) |
| 3 | **Mixamo**, only for the gaps left after 1 and 2 | it needs the **user's Adobe login** and manual downloads clip by clip, so it costs user hours (`production-roadmap.md` M1 lists the task) |

**Storage.** Raw downloaded FBX files are kept **outside the repository** (`%USERPROFILE%\WolfAnimRaw\`
on the PC, or a private LFS remote), because raw Mixamo files may not be redistributed in a public
repository. The import script (`Tools/anim-import/process`) retargets each clip to the shared
Humanoid avatar and commits only the **processed `.anim` clips and prefabs**, and only where the
source's licence allows it (each source has a row in `Art/Licences.csv`; Mixamo-derived clips are
kept out of any public repository until the licence question is answered: asset-list OQ2).

**Import profiles** (an `AssetPostprocessor` by folder):

| Profile | Rig | Root motion | Notes |
|---|---|---|---|
| `Humanoid_InPlace` | Humanoid, Avatar from the shared rig | off (bake into pose) | locomotion |
| `Humanoid_Attack` | Humanoid, Avatar from the shared rig | on (clamped by a sweep, 5.1) | attacks and finishers |
| **`Generic_Horse`** | **Generic, Avatar created from this model** (humanoid retargeting cannot drive a horse) | **off**: the horse is spline-driven (5.22.7) | gaits authored or CC0 horse clips; the rider's pose is a Humanoid clip on the rider |
| `Generic_Animal` | Generic, Avatar from this model | off | wolf, boar, hound, birds |

| Need | Placeholder source |
|---|---|
| Locomotion, crouch, sword and shield, axe, spear, bow, deaths, hit reactions, interactions | CC0 library clips first (Mixamo only for gaps), **in-place** versions for locomotion (the controller moves the character) |
| Attacks | CC0 or Mixamo clips with root motion; `AttackDef` timing is normalized, so final clips re-time by editing the asset, not code |
| Shield-wall | three canned loops (brace, heave, stab) for blocks; full clips for the player's neighbours |
| Talking | a lip-flap additive layer driven by VO amplitude (or reading time) until final facial animation |
| Cutscenes | posed capsules and simple Timeline animation tracks; the final cutscene animation replaces tracks inside the same Timeline asset |

### 9.8 Placeholder audio

TTS voice for every line (5.14), free or library SFX in the mixer groups, temporary music stems
with the final stem layout (explore, tension, combat, stealth layers, drums), so the
`MusicDirector` and the beat clock work from day one.

### 9.9 The swap, step by step

1. The artist makes the asset to the `CharacterDef` or module size and the socket names.
2. It is imported to `Art/Final/...`, made Addressable in its `Vis_Final_<act>` group, and set as the
   `final` reference of the same `VisualDef` that holds the placeholder.
3. The visual validator checks sockets, scale, material count, triangle and texture budgets.
4. The sandbox scene for that family shows placeholder and final side by side (tier toggle).
5. PlayMode smoke and navigation tests run; nothing else changes.

---

## 10. Build order for the systems

Milestones follow the content plan: the vertical slice is the Prologue and Chapter 1, because
together they use every core system (traversal, the dialogue camera and choices, child stealth,
melee, the holmgang, the training shield-wall, cutscenes, factions, saves) and they port directly
from the prototype.

| Milestone | Length (estimate) | Systems | Content | Exit test |
|---|---|---|---|---|
| **M0 Foundation** | 4 weeks | project creation with `--no-cloud` (1.2), packages pinned, folder layout and the 8 asmdefs, Boot/Core, services, event bus, mode stack, `StoryState`, condition and effect grammar, saves v1, Saga parser, runner and Graphviz/Mermaid output, the Node export and converter, CI on Task Scheduler in the `../wolf-ci` worktree (8.6), the Cinemachine evaluation scene (5.2), the first Unity 7 rehearsal (1.5) | the whole prototype converted to `.saga` and imported (no levels) | the story bot plays all of Act I from the converted files; all EditMode tests green |
| **M1 Vertical slice** | 12 weeks | `TraversalController`, Cinemachine rigs, `DialogueRunner` with the shot selector and choice UI, Timeline cutscenes (split at choices: 5.8), melee combat (light, heavy, block, parry, riposte, stamina, Valour, wounds, telegraphs, hit-stop), the holmgang, attack tokens, enemy HFSM, child stealth, the training shield-wall, checkpoints, HUD, journal, telemetry, `TimeOfDayService` and `WeatherService` (5.22.2), localization set-up for UI strings, the TTS render script and audio import rules (5.14), the animation import profiles (9.7) | Prologue (35 min) and Ch 1 playable in greybox with placeholder art | Prologue + Ch 1 within ±15% of budget minutes in 5 telemetry playtests; 60 fps on the reference PC |
| **M2 Act I** | 16 weeks | full stealth (listen zones, tailing, escort, bluff), investigation board, `ParleyDuel` for the Ch 4 Thing (5.22.1), `RowingStation` (5.22.6), Ashby's shield-wall and battle layer with formation rendering (5.5), hubs (schedules, ambient life, `HubBoard`, `StashService`, `DialogueTrigger`, shops), riding, the ship deck, side quests and activities, progression and skill trees | Ch 2–5, the Ouse lands and Jorvik hubs, Act I side content | Act I critical path within ±10% of its budget; the story bot green on all of Act I |
| **M3 Act II** | 14 weeks | Witan favour and card play, crowds and `CrowdFlowSpline` fleeing townsfolk (5.22.9), fire (`HallFireController` stages, 5.22.10), the SQ8 horse race (5.22.7), the kennel bone lure (`ScentSense`), the Ch 9 trial boss, Ch 10 routes; macOS build | Ch 6–10, Cyneburh, Act II side content | as M2 for Act II |
| **M4 Act III** | 14 weeks | punt, skate, ice, warmth, fog, `TrackSystem` (5.22.3), the `Punt` agent type and the frozen and thaw NavMesh state layers (5.4), Fens skaters and punts on splines (5.22.8), the Whitestone battle layer with ally events and `FormationRenderer` (5.5), the champion duel with `PlayerAvatarService.Swap` for Eydis (5.22.5), the parley | Ch 11–13, the Fens, Act III side content | as M2 for Act III; Whitestone at 60 fps with full crowd |
| **M5 Act IV and endings** | 14 weeks | road streaming (grid-index cells, 3.7), muster snapshot, siege kit, route director, `ParleyDuel` for the Parley route, hounds (`ScentSense`), `TideClock`, mounted enemies that dismount (5.22.7), standoff, hall fire, boss director, ending resolver and epilogues | Ch 14–16, the road, Haldwick 884, the epilogues | all eight endings shown reachable by the bot's ending proof (8.4.7) and played through in-engine by the nightly ending job (`production-roadmap.md` 2.2), and reached by humans; full-game typical playtest ≥ 600 min |
| **M6 Final art and polish** | ongoing from M2 | art swaps by key, final VO, accessibility pass, performance pass, Unity 7 decision (1.5) | — | performance budgets met with final art |

The lengths are rough engineering estimates for planning the order, not schedule commitments; they
assume a small team (2–3 engineers, 1–2 designers, art outsourced or later).

---

## 11. Risks and mitigations

| # | Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| R1 | Content is shorter than the budget in play (the 10-hour goal is missed) | medium | high | beat metadata and the bot's minutes check (8.4.6) on every commit; telemetry playtests per chapter (5.20); the rule is to add **content** (routes, quests, activities with story value), never padding (budget 7.3) |
| R2 | Content is padded to reach the minutes (long walks, waits, hidden loads) | medium | high | the longest content-free stretch metric (5.20), the 30-second heat-map (5.13), no waits ported (6.3), no hidden loading walks (3.7), travel cuts ≤ 20 s |
| R3 | The custom Saga tool takes longer than planned | medium | medium | it is small (parser, compiler, runner, importer ≈ 5 engineer-weeks); a go / no-go at the end of M1's second month, with Yarn Spinner as the fallback (2.4) |
| R4 | Real-time combat feels poor with placeholder art | medium | high | telegraphs designed to read without art (5.3), hit-stop and impulse from day one, the `S_combat_arena` sandbox, a feel review every two weeks in M1 |
| R5 | Shield-wall crowds cost too much (Whitestone ~400 soldiers) | medium | medium | formation soldiers without `MaterialPropertyBlock`s so the GPU Resident Drawer takes them, `FormationRenderer` with `Graphics.RenderMeshInstanced` above ~300 per block (5.5), only 16 full combatants, crowd density setting, early performance capture in M2 (Ashby) and M4 |
| R6 | Unity 7 changes break the project | medium | medium | the avoid-list (1.4, now including Graph Toolkit), monthly upgrade rehearsals on a dedicated worktree with `--no-cloud` and the Project Auditor upgrade and CoreCLR reports in an upgrade log (1.5), moving only at a milestone boundary after two green months |
| R7 | A 6.x stream change (6.7 → a later 6.x LTS) needs work | low | medium | upgrades on a branch with `unity projects upgrade`, full tests, never mid-milestone |
| R8 | Story combinations break (a flag read too early, an ending unreachable) | medium | high | static and dynamic bot checks (8.4.3, 8.4.4), declared gameplay effects, named RNG streams, ending scripts, interval analysis and bounded search (8.4.7), goal policies per ending and route, fixture saves per ending replayed in-engine nightly |
| R9 | Save corruption or migration bugs lose player progress | low | high | atomic writes and `.bak`, checksums, migration fixtures for every schema (4.5) |
| R10 | Voiced word count exceeds the budget and dialogue dominates | high | medium | act1 2.3 trim rule; think lines to the Journal; words-per-beat check (8.4.6); dialogue + cutscenes ≤ 45% per chapter in playtests |
| R11 | Localization grows late and breaks UI | medium | medium | line ids from day one, the pseudo-locale in CI, the completeness gate (5.16) |
| R12 | The Valhalla mode frustrates (a death ends a long run) | medium | low | it unlocks only after a finish; its own slot; the fallen run is kept as a record (5.18) |
| R13 | Placeholder art ships by accident | low | medium | a release-build check that lists every `VisualDef` whose `final` is empty in a build set to `VisualTier = Final` |
| R14 | AI navigation fails in streamed cells or after a state swap | medium | medium | per-cell surfaces with links at seams, the validation checks at `SceneReady`, PlayMode path tests per level (8.3) |
| R15 | Photosensitivity or motion issues in fire-heavy scenes | medium | high | reduce-flicker and camera-shake options from M1 (5.17); a flicker cap in the fire VFX and Volume tracks |
| R16 | The design documents disagree on a detail (names, palettes, scene lists) | high | low | the binding order: bible for story and ids, budget for minutes, `world-and-hubs.md` for scene lists, this document for technical details; conflicts go to section 12 or the open questions |
| R17 | A tool or package links the project to Unity Cloud or adds online services by default | medium | medium | `--no-cloud` on every create and upgrade plus `UNITY_NO_CLOUD=1` in jobs (1.2, 1.5); the package and folder validator (8.5) |
| R18 | Scheduled tests collide with the user's open Editor | high | low | the `../wolf-ci` worktree; `run_tests` in the open Editor only when it is stopped (8.6) |

---

## 12. Changes to the source documents

None of these renames a bible flag, changes an ending condition or moves minutes. T-1 to T-11 are from the first version; T-12 to T-20 come from the technical review (review changes T01–T22; most of those are technical corrections inside this document and are marked "review change T<nn>" where they appear).

| # | Change | Source | Reason |
|---|---|---|---|
| T-1 | **Valhalla does not delete the save.** A Valhalla run has its own slot; death ends the run and the slot is kept read-only as a record; other slots are never touched | combat-and-skills Part 5 ("death is permanent and the save is deleted") | the rule's weight is kept (no reload, the run is over) without risking the loss of the wrong file; the record is a reward (5.18) |
| T-2 | **Tutorial-seen markers and mini-game tutorials live in `profile.json`, not in story flags** | the prototype stored some as flags | they are per player, not per story; this keeps the flag registry to story state |
| T-3 | **The prototype's "no build step" rule ends with the port.** The browser prototype stays as a frozen reference; the `.saga` files are the source of truth after conversion | ENGINE.md (plain files, no build step) | Unity needs an import step; the round-trip rule (6.2) keeps the two from drifting |
| T-4 | **`wait` nodes are dropped** in the port | prototype content (5 `wait` nodes) | pacing comes from staging, and budget 7.3 forbids unskippable waits |
| T-5 | **Cutscene captions become staging notes, not subtitles** | prototype `cutscene` shots | act1 2.3 says narration never becomes voice-over; captions are narration |
| T-6 | **Target engine is Unity 6.7 (`6000.7.1f1`)**, not "Unity 6 LTS" | act2 section 13, act3 section 11, act4 section 12 | 6.7 is the newest 6.x on the development PC; the Built-in pipeline is gone from 6.7 anyway, and the LTS question is open (Q1) |
| T-7 | **The palette is the bible's** (bible 1.2), not act2's placeholder list | act2 section 13 | the bible is binding; Osric's household colour is an open question (Q3) |
| T-8 | **`NpcScheduleDef` is called `ScheduleDef`**, and the scene list and names follow `world-and-hubs.md` section 13 | earlier drafts of this document | one name for one thing across documents |
| T-9 | **Shield-wall command wheel slows time** (0.3 Skald and Warrior, 0.6 Berserker, none on Valhalla) | combat-and-skills 2.5 (no rule) | a real-time wheel in a tight line needs time to read; Valhalla keeps the pressure |
| T-10 | **Dodge invulnerability is set at 0.25 s against light attacks only** | act1 section 3 (a 1.5 m step, no i-frame rule) | keeps the step from replacing blocks and parries, which the shield-wall and holmgang rules depend on |
| T-11 | **Checkpoints restore health to at least 60%** | act1 section 3 (wounds healed at checkpoints) | a player who reaches a checkpoint at 5 HP must not be stuck in a loop of deaths; the 3-minute loss rule (5.19) depends on it |
| T-12 | **No branching inside Timeline**: cutscenes with a choice are split into parts under one `cs_…` id, with a Saga `choice` between parts (5.8) | act3 section 11 (`ChoiceSignal` resuming on a branch track group); act1 / act4 "choice inside the cutscene" beats | the story bot can see every choice (8.4.7). Cutscene ids, counts and minutes in the cutscene list do not change; a held last shot stays a held shot |
| T-13 | **Idle time is counted only in gameplay modes** (and at a choice prompt left untouched for 60 s); cutscene and dialogue time always counts as played (5.20) | `playtime-budget.md` 7.1 and padding rule 7 ("no input for more than 60 s") | a 5-minute cutscene needs no input; the old rule under-counted real playtime. `playtime-budget.md` is amended to match |
| T-14 | **The "mounted spear" drill at Cyneburh becomes a spear drill on foot**; horses are spline-driven and mounted enemies dismount (5.22.7) | `world-and-hubs.md` 6 (Cyneburh training: "mounted spear (after Ch 8)") | no mounted combat system exists or is planned; the drill keeps its 30–60 s and XP. `world-and-hubs.md` still says "mounted": its owner should change that one word |
| T-15 | **`QuestBoard` is called `HubBoard`** (5.9) | earlier drafts of this document | `world-and-hubs.md`'s name wins |
| T-16 | **Hound scent cone is 8 m** (120°, downwind, blocked by water) everywhere (5.4) | act4 section 1 table (6 m) vs act4 sections 7 and 12 (8 m) | act4's own encounter tables and system notes use 8 m |
| T-17 | **Navigation agent types are `Humanoid` (also boars and wolves), `Punt` and a reserved `Horse`** (5.4); the `Ice` area cost stays at act3's 1 | earlier drafts of this document (four types including `Boar` and `Wolf`) | one surface per agent type per place; fewer types, fewer surfaces |
| T-18 | **Graph Toolkit, the VS Code grammar, the self-hosted runner, tier labels and per-chapter dialogue String Tables before a second locale are dropped**; 8 asmdefs instead of about 20 (2.1, 2.4, 3.2, 5.16, 8.6, 9.3) | earlier drafts of this document; `production-roadmap.md` M0 | over-engineering for one developer working with AI (review change T14) |
| T-19 | **Formation soldiers use a procedural Shader Graph sway, not vertex-animation textures**; the VAT baker moves to optional Track F (5.5) | act3 section 11 ("vertex-sway shader and GPU instancing"), asset-list 2.7 and OQ10, `production-roadmap.md` M2 | standard instancing is ignored under the SRP Batcher; the GPU Resident Drawer needs renderers without `MaterialPropertyBlock`s |
| T-20 | **Stealth light comes from time of day, weather, a shadow ray and `StealthLight` volumes, never from light probes**; lighting is real-time sun and moon, with APV Day/Night scenarios only in final art (5.6, 9.6) | asset-list 5.2 (one baked scenario per slot), earlier drafts of this document | bake time and storage per slot; probes are noisy and absent before a bake |

---

## 13. Open questions

| # | Question | Default if no answer |
|---|---|---|
| Q1 | Lock on `6000.7.1f1` for the whole project, or move to a later 6.x LTS when one ships (before M2)? | stay on 6.7 patches; re-check at M2 |
| Q2 | Is macOS a launch platform or a later port? | second platform from M3 (1.3) |
| Q3 | Which placeholder colour does Osric's household use? The bible gives Haldwick blue and gold to Eadwulf's house only | a muted green, as act2 proposes, until the bible decides |
| Q4 | Who signs in to Unity and accepts the terms on the development PC (the sign-in shows as stale)? The creation steps (1.2) pause for the user, and every new Editor version (each Unity 7 beta in a rehearsal) needs its own `unity terms accept <version>` | the user does it before M0 starts, and before each rehearsal on a new Editor |
| Q5 | Use Unity Behavior (behaviour trees) for hub NPC schedules and ambient life, where frame-exact timing does not matter? | no: plain `ScheduleDef` data and `ScheduleRunner` (5.13); revisit if designers want a graph editor |
| Q6 | Gamepad prompts for which pads (Xbox, PlayStation, Switch Pro, Steam Deck)? | Xbox and PlayStation glyphs at M1 |
| Q7 | Does `com.unity.pipeline` strip cleanly from release builds, or must it be removed before release? | check at M1 with a release build; remove from the release profile if it does not |
| Q8 | Should the Unity project be linked to Unity Cloud services at all, and may telemetry ever leave the player's PC (opt-in upload)? | no cloud link (`--no-cloud` on create and upgrade); telemetry as local files only; playtesters send files by hand |
| Q9 | Which text-to-speech engine for placeholder VO, and may its output appear in external playtest builds? | an offline engine with a licence that allows internal use; external builds use subtitles with reading-time timing |
| Q10 | Are world-space UI Toolkit panels in 6.7 good enough for name tags and prompts? | projected screen-space prompts (5.15) |
| Q11 | Which languages ship? | English only at M1; plan for FIGS (French, Italian, German, Spanish) at release |
| Q12 | Which Unity licence and seat run the scheduled jobs? | the user's own seat on the development PC (CI runs there on Task Scheduler in the `../wolf-ci` worktree: 8.6); no second seat |
| Q13 | The prototype lists `eydis` with display name "Eydis (age 10)"; the bible has `eydis_young`. Confirm the converter maps young Eydis lines to `eydis_young` | yes, via `SpeakerMap` (6.2) |
| Q14 | May `Wolf.Editor.UpgradeAudit` call the Project Auditor API from a batch method, or is that API not public on 6.7? (1.5) | the user clicks *Analyze* on the upgrade and CoreCLR pages at each rehearsal until a batch method is proven |

---

## 14. New flags

**None.** This document adds no story flags. It reads the flags of the bible and the act
documents (for example `ch5_held_short`, `ch5_held_mid`, `ch5_held_long`, `eydis_witness`,
`a4_ending`, `a4_route`, `a4_muster_*`) and writes none of its own.

Technical markers that are not story state live outside the flag registry:

| Marker | Where it lives | Set where | Read where |
|---|---|---|---|
| tutorials seen, mini-game tutorials seen | `profile.json` | first time a tutorial prompt is shown | tutorial prompts |
| endings seen, Valhalla unlocked, chapters unlocked | `profile.json` | on reaching an ending or a chapter | Frontend, Extras, difficulty menu |
| settings and key bindings | `profile.json` | Settings | every system (`SettingsChanged`) |
| Valhalla run fallen | the `valhalla` slot header | on death in a Valhalla run | Extras |
