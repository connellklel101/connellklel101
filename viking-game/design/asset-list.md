# The Wolf of Two Bloods: Asset List

**Status:** asset list, version 1 (Unity planning). **Owner:** production and art.
**Covers:** every asset the design documents need: characters (by age and act), enemies, animals,
environments per scene and hub, props, weapons and armour, animations (by set), VFX, audio (music,
ambience, SFX, voice) and UI (screens, HUD, icons, cards). For each: how the placeholder is made,
what the final art needs, the milestone that first needs it, and a rough count. The last sections
are the proposals that touch canon, open questions, the summary table of counts and new flags.

**Binding sources.** Ids for characters, places, items and flags come from
[`story-bible.md`](story-bible.md). Minutes come from [`playtime-budget.md`](playtime-budget.md).
Scene ids come from [`world-and-hubs.md`](world-and-hubs.md) section 13. Milestones, visual keys,
sockets, the placeholder-to-final swap and the performance budgets come from
[`unity-technical-design.md`](unity-technical-design.md) sections 8.7, 9 and 10. Content comes from
[`act1-missions.md`](act1-missions.md), [`act2-missions.md`](act2-missions.md),
[`act3-missions.md`](act3-missions.md), [`act4-missions-and-endings.md`](act4-missions-and-endings.md),
[`side-content.md`](side-content.md), `combat-and-skills.md`, `dialogue-scripts.md`, the prototype's
`game/ENGINE.md` and `game/js/content/*.js`. This document invents no story; where it proposes a
naming or production rule, section 14 lists it.

**Unity skill references read for this document:** `craft-game-floors` (`craft-game-floors.md`,
`references/placeholder-assets.md`, `references/game-audio.md`): "primitive but proud" placeholders,
no `Default-Material`, no default font, synthesized placeholder sound, the mixer handshake
(`MusicVol`, `SFXVol`); `audio-setup-mixers` and `urp-postprocessing` as summarized in
unity-technical-design 5.14 and 9.6.

---

## Contents

0. [How to read this document](#0-how-to-read-this-document)
1. [Rules every asset follows](#1-rules-every-asset-follows)
2. [Characters](#2-characters)
3. [Enemy types, named fighters and bosses](#3-enemy-types-named-fighters-and-bosses)
4. [Animals](#4-animals)
5. [Environments](#5-environments)
6. [Props](#6-props)
7. [Weapons, shields, armour and worn items](#7-weapons-shields-armour-and-worn-items)
8. [Animations](#8-animations)
9. [VFX, decals and screen effects](#9-vfx-decals-and-screen-effects)
10. [Audio](#10-audio)
11. [UI: screens, HUD, overlays, icons and cards](#11-ui-screens-hud-overlays-icons-and-cards)
12. [How the asset volume maps to the playtime](#12-how-the-asset-volume-maps-to-the-playtime)
13. [Placeholder sourcing plan and final-art order](#13-placeholder-sourcing-plan-and-final-art-order)
14. [Proposals and canon notes](#14-proposals-and-canon-notes)
15. [Open questions](#15-open-questions)
16. [Summary table of counts per category](#16-summary-table-of-counts-per-category)
17. [New flags](#17-new-flags)

---

## 0. How to read this document

### 0.1 Priority codes

Priority is the **first milestone that needs the asset in placeholder form** (unity-technical-design
section 10). Final art is a separate, later pass (M6, "ongoing from M2"); section 13.2 proposes its
order.

| Code | Milestone | Content it covers |
|---|---|---|
| **VS** | M1 vertical slice (12 weeks) | Prologue (35 min) and Ch 1 (24 min): `L_haldwick_867`, the steading in 871, 875 and Yule, `L_first_raid_farmstead`, `L_sacred_grove`, the holmgang |
| **A1** | M2 Act I (16 weeks) | Ch 2–5, the Ouse lands and Jorvik hubs, SQ1–SQ6, A1–A5 |
| **L2** | M3 Act II (later) | Ch 6–10, Cyneburh and its satellites, SQ7–SQ12, B1–B4 |
| **L3** | M4 Act III (later) | Ch 11–13, the Fens, Whitestone, SQ13–SQ18, C1–C4 |
| **L4** | M5 Act IV and endings (later) | Ch 14–16, the road, Haldwick 884, the Epilogue, SQ19–SQ21, D1–D3 |

"Later" in the brief means L2, L3 and L4.

### 0.2 Placeholder methods

| Code | Method | Examples |
|---|---|---|
| **PRIM** | compound primitives and ProBuilder meshes in the `PaletteDef` colours (bible 1.2), lit and post-processed; "primitive but proud": never `Default-Material`, never a default font | capsule characters with a signature prop; greybox halls on the 0.5 m grid |
| **FREE** | free third-party content whose licence allows use in our builds: CC0 humanoid animation libraries first, Mixamo clips only for the gaps (downloaded by the user: unity-technical-design 9.7), CC0 textures, sounds and low-poly models. Every import is logged in a licence sheet (proposal: `Assets/_Wolf/Art/Licences.csv`, section 14) | locomotion and sword clips; CC0 footsteps; a CC0 low-poly horse |
| **GEN** | generated inside the project: procedural `Texture2D` patterns, code-synthesized `AudioClip`s (the `game-audio` floor recipes), offline text-to-speech VO (`Tools/tts`, unity-technical-design 5.14), Unity Terrain, particle systems, posed-capsule Timeline tracks, portraits rendered in-engine from the character visual | breath-steam particles; the UI click; every placeholder voice line |
| **REUSE** | an asset already on this list with a new material, scale, dressing or tint | Osric's spearmen are `saxon_spearman` in Osric's colour |

### 0.3 Final-art notes

The final art style is **not decided yet** (open question 1). The notes assume a grounded,
semi-realistic look with a restrained palette, readable silhouettes and the bible's faction colours
kept as accents, because that is what the story's tone and the faction-colour readability rule
need. Triangle and texture figures are **proposals** that fit the performance budget in
unity-technical-design 8.7 (≤ 3 M triangles in view, ≤ 5 GB VRAM on High).

| Asset class | LOD0 triangles (proposal) | Textures (proposal) | LODs |
|---|---|---|---|
| Hero (`ulfr`) and the main cast | 50–70 k | 4 K body, 2 K head, 2 K gear | 4 |
| Secondary cast | 30–45 k | 2 K | 3 |
| Minor cast and generic NPCs (modular kit) | 15–25 k | 2 K atlas per kit | 3 |
| Formation soldier or crowd figure (one merged mesh, procedural Shader Graph sway; no vertex-animation texture) | 1–2 k | 512 atlas | 2 |
| Weapon or shield | 2–6 k | 1 K | 2 |
| Small prop | 0.3–3 k | 512–1 K or atlas | 1–2 |
| Hero landmark (the Haldwick hall, the minster bell tower, the white stone) | 20–80 k | 2–4 K, trim sheets | 3 |
| Modular building piece | 1–8 k | trim sheets | 2–3 |

### 0.4 Counts

Counts are **rough (±25%)**. "Unique" means one asset to make (a mesh, a clip, a sound event, a
screen). "Variants" means versions of one asset made by material, dressing, scale or a small mesh
change. Sound counts give **events** (what the game triggers) and, where it matters, **files**
(events × variations).

---

## 1. Rules every asset follows

From unity-technical-design section 9, repeated here because they decide how every asset below is
built.

| Rule | What it means for the asset |
|---|---|
| Gameplay prefabs never contain meshes | a character, prop or level module is a gameplay prefab (colliders, hurtboxes, sockets, scripts) plus a **visual** loaded by key: `vis_char_<id>`, `vis_prop_<id>`, `vis_mod_<id>`, `vis_wpn_<id>` |
| One `VisualDef` per visual | each `VisualDef` holds a **placeholder** and a **final** `AssetReference`; one global `VisualTier` switch (per build profile) picks which loads, and `VisualLoader` falls back to the placeholder when the final is empty, so a final can be added or pulled without code or scene changes (unity-technical-design 9.3) |
| Sizes come from data | `CharacterDef` height and build, `PlaceDef` dimensions; final art is made to fit them |
| Sockets | `hand_r`, `hand_l`, `shield`, `back_shield`, `belt_seax`, `head`, `weapon_tip`, `weapon_base`, `look_target` on every humanoid visual; a validator checks them |
| Collision is separate | `Col_*` meshes on a collision layer; the NavMesh is baked from physics colliders, so a final mesh swap never changes the walkable area |
| Palette | shared URP Lit materials per palette colour (`PaletteDef`); no `MaterialPropertyBlock`s on placeholder characters (they break SRP Batcher batching) |
| Animation | one humanoid Animator Controller (`AC_Humanoid`) with `AnimatorOverrideController`s from an `AnimationSetDef` per weapon or character type; attack timing lives in `AttackDef` as normalized clip times, so a final clip only needs its asset re-timed |
| Audio | every source routes to a mixer group (`Music`, `SFX/Combat`, `SFX/Foley`, `SFX/Ambience`, `VO`, `UI`); VO files are named by Saga line id |
| Localized art | text painted into a texture only where the design needs it (the charter, the war-board), through Asset Tables |
| Originality | no asset copies a real or televised fortress, a film or series set, or another game's characters, levels or look (bible section 9; world-and-hubs 9.2) |

---

## 2. Characters

### 2.1 Body bases (shared skeleton)

Every human uses one Humanoid skeleton so every clip retargets. Six body bases cover the cast; the
`CharacterDef` scales height and build inside each base.

| Base | Range | Used by (examples) | Placeholder | Final | Priority |
|---|---|---|---|---|---|
| B1 adult, medium | 1.65–1.85 m | `ulfr`, `osric`, `eadric`, `wynstan`, most men | PRIM capsule body, sphere head, box hands, scaled per `CharacterDef`; FREE humanoid mannequin for animation preview | base mesh with modular outfit slots | VS |
| B2 adult, large | 1.88–2.00 m | `sigtrygg`, `hrolf`, `beornoth`, `waldric_frank`, `thrand`, `wulfgar_ox` | as B1 | heavier proportions; shoulder and neck rework so mail and bearskins sit right | VS |
| B3 adult, female | 1.60–1.72 m | `eydis`, `leofrun`, `gytha`, `mildgyth`, `thordis_volva`, `hereswith` | as B1 | separate base (not a scaled male base) | VS |
| B4 youth | 1.45–1.75 m | `ulfr_teen`, `saewine` (13), `kolbeinn` (14–16), `eydis_young` at 14 | as B1 | longer limbs, narrower shoulders | VS |
| B5 child | 1.00–1.30 m | `aldric_child`, `leofrun_child`, `eydis_young` at 10, `wilgyth`, the miller's daughter | as B1 with child head ratio | child proportions; the clips need child-specific locomotion (8.2) | VS |
| B6 elderly, stooped | 1.62–1.78 m | `cenwulf_old`, `beorhtel`, `thorvald`, `arnbjorn`, `aethelhard` | as B1, spine bent by the rig | stooped spine and slower gait set | VS |

**Count:** 6 bases.

### 2.2 The hero by age and act

The player model follows `playerAge` (bible 1.1). Each age is its own id and visual. Within the
adult id, outfits are equipment and story dressings, not new ids.

| Visual | When | Look and gear (bible 1.4 plus the mission documents) | Placeholder | Final notes | Priority |
|---|---|---|---|---|---|
| `aldric_child` | Prologue, 867 (age 8) | 1.25 m, light-brown hair, blue Saxon tunic; **after the scar**: bandaged right palm; soot state for the escape | PRIM B5 capsule, blue tunic material, a white box on the right palm after `scar_given` | readable child face for close-ups; the bandage as a separate mesh | VS |
| `ulfr_teen` | Prologue montage, 871 (age 12) and 875 (age 16) | 1.75 m at 16 (lean, side braids, leather jerkin, raid gambeson); shown at about 1.50 m in 871 by `CharacterDef` scale (proposal P1, section 14) | PRIM B4 capsule, Kin red-brown; two outfits (training tunic; gambeson and small shield) | one mesh, two outfits, two scales | VS |
| `ulfr` base | Ch 1–16 (age 23–25) | 1.83 m, dark-blond hair tied back, short beard, mail shirt, grey-brown **wolf-pelt mantle**, **white scar across the right palm** (close-up detail `scar`) | PRIM B1 capsule, grey-brown mantle as a box cape, pale stripe decal on the palm | hero quality; the palm scar must read at dialogue-camera distance | VS |
| `ulfr` outfit: wool (stealth) | Ch 3, Ch 4, any stealth by choice | wool tunic, no mail (quiet) | REUSE base, mail mesh hidden | armour is modular (7.5), so this is the base without the mail layer | A1 |
| `ulfr` outfit: chained | Ch 5 end, Ch 6 walk (`dlg_ch06_walk`) | wrists chained, no weapons | REUSE + chain prop on `hand_l`/`hand_r` | chain physics or a baked chain | A1 |
| `ulfr` outfit: baptism | Ch 6 (`cs_ch06_baptism_accept` / `_pretend` / `_refuse`) | white linen robe; wet state | REUSE, white robe material | cloth with a wet shader state | L2 |
| `ulfr` outfit: Saxon court | Act II hub, Witan, Twelfth Night | Saxon tunic and cloak; the hammer or cross only if equipped | REUSE, Crown-blue trim | the bluff rules read clothing ("Danish mail in a Saxon hall"), so court clothes must read Saxon at a glance | L2 |
| `ulfr` outfit: fen winter | Act III | furs over mail; frost state | REUSE + fur cloak (Warmth ×0.5) | frost and breath states | L3 |
| `ulfr` outfit: 879 flashback | A2 Pictish fort (age 20) | shorter beard, no wolf-pelt, older Kin kit | REUSE, beard hidden | head variant | A1 |
| `ulfr` outfit: lord's mail | Act IV, after SQ19 B | `lords_mail` (Eadwulf's mail), the sword **Haldwick** | REUSE + gold-trim mail material | unique mail with a boar motif | L4 |
| `ulfr` epilogue dressings | Epilogue vignettes | Lord (ealdorman's cloak), Jarl (arm-rings, Danish cloak), Hall (mixed), Wolf Alone (sea cloak), Kinslayer (dark, alone), Red Ground (the body) | REUSE, cloak and trim swaps | 6 dressings; Red Ground needs a laid-out body pose | L4 |
| Condition overlays (all hero visuals) | any time | blood, soot (burning hall), wet (Soaked), frost (Warmth), mud, poison pallor (Ch 7), bandages for wounds | GEN shader parameters on the shared material (no property blocks: one material per state) | a layered "grime" shader with masks | VS (blood, soot), A1 (mud, bandage), L2 (poison), L3 (wet, frost) |
| Neck trinkets | when equipped | Thor's hammer (`thor_hammer`), wooden cross (`wooden_cross`) | PRIM small meshes on a neck socket (proposal: add `neck` to the socket list, section 14) | other trinkets show only in the UI | VS (hammer), A1 (cross) |

**Count:** 3 hero visuals (child, teen, adult), 7 adult outfits, 6 epilogue dressings, 7 condition
overlays, 2 worn trinkets.

### 2.3 Main cast

| Id | Variants needed (age, act, state) | Signature prop (bible) | Placeholder | Final notes | Priority |
|---|---|---|---|---|---|
| `sigtrygg` | 867 raid (35, already grey); 871/875 trainer with a wooden sword (`sigtrygg_training`); 882–883 jarl (50–51); Ch 12 Swanholm (truce, then forgiven / rejected / killed / bound: a captive state and a body); 884 if alive; Epilogue (old Dane at your fire) | the axe **Grey Wolf**; iron-rimmed grey-wolf shield; grey beard in two braids | PRIM B2, Kin red-brown, grey cloak box, wolf decal on the shield | 3 age dressings (beard length, wear) on one mesh; captive and body poses | VS |
| `eydis` | Act I (21); Ch 8 with Hrolf's ravens (Skuli's band); Act III ally or **Hrolf's champion** (A3-7) and **playable** for the champion duel (A3-8); Act IV ally or duel opponent (Kin ≤ −40); Epilogue (romance, rune-stone, vengeance) | the **painted war shield**; red-gold braids with silver wire (`eydis_wire`); rides Grani | PRIM B3, Kin colour, painted shield decal | must work as a player character (same sockets, full moveset: 8.5); 4 outfits (Kin, raven band, winter, epilogue) | VS |
| `eydis_young` | Prologue montage at 10 (871) and 14 (875) | wooden practice spear | PRIM B5/B4 by scale | one mesh, two scales | VS |
| `hrolf` | 867 raid (29); 875 raid (37); 882–883 (44–45); Ch 12 ambush and Ch 13 (45–46, outlaw); Ch 16 boss in 3 phases (shield thrown away in phase 2; berserk in phase 3; falls against the high table) | Dane axe **Bone-Breaker**; bearskin over mail; scar across the left eye; black beard | PRIM B2, charcoal, black box bearskin, long axe | 2 age dressings; boss states (burns, soot, berserk); death pose | VS |
| `osric` | 867 (37, darker beard, green robe); 883 Cyneburh court (53); Ch 10 under guard and fleeing; Act III flight (seen in a ship's stern); 884 in the solar (knife standoff) and his fates (hanged, penance, exile, killed) | **silver boar's-head ring** on the right hand (close-up detail `ring`); rich green robe | PRIM B1, deep green (proposal P4), ring as a small bright sphere on `hand_r` | ring readable in close-ups; 2 age dressings; fate poses | VS |
| `hooded_man` | Prologue postern (867), Ch 4 bathhouse (883) | hooded cloak over Osric | REUSE `osric` + hood mesh, face in shadow | same body and voice preset as Osric (bible 1.1) | VS |
| `leofrun_child` | Prologue (age 4) | plays with Hwita | PRIM B5 at 1.0 m | | VS |
| `leofrun` | Act II court (19–20; blue-green court dress, light veil); Christmas; Act III (with Aldric or in Haldwick); Ch 16 solar (held at knife point, or standing beside Osric); Epilogue (lady, nun, bride) | small carved wooden dog on a cord | PRIM B3, blue-green, wooden dog on a neck socket | 4 outfits; hostage pose set | L2 |
| `wynstan` | Ch 2 monk; thrall state (`wynstan_thrall`: iron collar); Act II scribe; Act III winter (falls on skates); Act IV; Epilogue; **900 coda** (age 42, grey early, ink to the elbow) | wax tablet and satchel; ink-stained fingers; tonsure | PRIM B1 thin, Church brown with a white collar, tablet box | 3 dressings plus the 900 head variant (proposal P2) | A1 |
| `eadric` | court (thin gold circlet, plain dark-blue tunic); Act III hidden-camp field kit; envoys (absent in Act IV); Epilogue | ink-stained fingers; tafl board (B2) | PRIM B1, royal blue | 2 dressings | L2 |
| `beornoth` | Ch 5 end (captor), Act II thegn, Act III trainer, Act IV armoury wagon | spangenhelm, long mail, spear, blue round shield, red bull banner (Ch 5) | PRIM B2, royal blue, cross shield | 2 dressings (court, war) | A1 |
| `cenwulf` | Prologue (867, 52, mail) | gives Aldric the scar | PRIM B1, Haldwick blue and gold | | VS |
| `cenwulf_old` | Ch 2–3 captive (iron collar, chains); freed lay-brother; Act II witness; Act IV postern | iron collar until freed | PRIM B6, undyed brown, collar ring | 3 states (captive, freed, armed for the postern) | A1 |

**Count:** 13 ids, about 34 variant dressings.

### 2.4 Secondary cast (bible 1.5)

All are made from the body bases plus a bespoke head and one signature prop. "Variants" counts
dressings beyond the first.

| Id | Look and signature prop (bible) | Variants | Priority |
|---|---|---|---|
| `eadwulf` | 1.85 m, brown beard, gold torc, blue cloak; also in memory echoes | 1 (memory-echo desaturated material is a shader) | VS |
| `bjarki` | 1.80 m, shaved sides, blue tattoo lines | holmgang kit; war kit (Ch 13 champion, improved); Ch 15 parley (if spared) | VS |
| `aethelhard` | white hair, purple-trimmed robe, **crozier** | court; envoy | L2 |
| `ealhstan` | filthy habit, shaking hands, wine-skin | sobered (cleaner habit) | L2 |
| `gytha` | iron collar, grey headscarf, red-raw hands | freed (no collar); Haldwick harbour (Epilogue) | VS (Ch 1 hotspot) |
| `saewine` | fisher-boy, 1.45 m at 13 | Act I (12) and Act IV guide (13) by scale | A1 |
| `wilgyth` | child 1.25 m, shy | — | A1 |
| `thorvald` | white beard, **hood with antlers**, rune staff | — | VS |
| `arnbjorn` | two sticks, gold arm-rings | white horse (Ch 5 cut-in); parley with the **green branch** (Ch 15) | A1 |
| `wulfstan` | woollen cap, weathered | — | A1 |
| `asgeir` | limp, grey beard, old mail | — | VS |
| `kolbeinn` | gangly, nervous | 15 (Act I) and 16 (Act IV) by scale | A1 |
| `hallbjorn` | harp, drunk | — | VS |
| `saxon_boy` / `wulfmaer` | 875 boy in the hayloft (`saxon_boy`, 16); adult fen outlaw in a reed-cloak with scarred hands | 2 visuals (two ages, as bible 1.1) | VS (boy), L3 (adult) |
| `wilfrith_aetheling` | fine blue cloak, soft hands | Epilogue groom | L2 |
| `hereswith` | black veil, keys | — | L2 |
| `thordis_volva` | blue cloak, iron staff, glass beads; bone wind-chimes at her house | — | A1 |
| `waldric_frank` | 2.0 m, heavy mail, long sword; kite shield (phase 1), two-handed sword (phase 2) | boss states (shield broken; tired) | L2 |
| `cynewald_steward` | keys, neat grey tunic | hanged (body) or fled | L2 |
| `radbod` | fur hat, forked beard, fine cloak | 867 merchant; 884 ship-captain | VS |
| `mildgyth` | eel-skin cloak, punt-pole | — | L3 |
| `thrand` | bare chest, bear-claw necklace, mud | recruited (cleaner) | L3 |
| `wulfgar_ox` | huge, leather apron, hammer | — | L4 |
| `beorhtel` | very old, bent | — | L4 |
| `ecca`, `ebba` | identical twins, one bald | one mesh, two heads | L4 |

**Count:** 27 ids (26 rows; `saxon_boy` and `wulfmaer` are two ids), about 18 extra variants.

### 2.5 Minor cast (named, built from the modular kit)

87 named minor characters are built from the **modular kit** (2.6) as recipes: body base + head +
hair and beard + outfit + one signature prop + colour. Each recipe is a `CharacterDef` visual entry.

| Group | Ids (sources) | Count | Priority |
|---|---|---|---|
| Vertical slice | `orm_ale_belly`, `godric_scop`, `bishop_wigmund`, `kolr` (Bjarki's second at the holmgang) | 4 | VS |
| Act I (bible 1.6, world-and-hubs 15.1) | `grim`, `geirr`, `solvi`, `svein_red_shield`, `ottar_lawspeaker`, `grimkell_lawspeaker`, `hallvard_carver`, `toki_half_hand`, `hauk_barley_beard`, `oddi_hagwood`, `geir_watchman`, `folkmar_frisian`, `wigbert_frisian`, `slave_dealers_boy`, `dudda_tinker`, `tidhelm`, `cuthwine`, `saebald`, `eadgifu`, `wigheard_reeve`, `eanbald`, `hereric`, `tidfrith`, `millers_daughter`, `old_woman_ashby`, `saxon_sentry`, `ozur_smith`, `gunnvor_herbwife`, `ingunn_keys`, `vigfus_armring` | 30 | A1 |
| Act II (bible 1.6, act2 14, world-and-hubs 15.1, side-content SC-23) | `bassa_cupbearer`, `tette_herbwife`, `heahmund_reeve`, `ketil_convert`, `asa`, `tosti`, `bersi`, `ceolmund`, `gunnar_settler`, `herald_cyneburh`, `skuli_crow`, `ceolberht_gatewarden`, `tidwine_groom`, `saethryth_alewife`, `ecgi_spitboy`, `alfdis_thrall`, `mother_hunig`, `breguswith_herbwife`, `wighelm_ealdorman`, `sigeweard_ealdorman`, Brother Oswig (`saxon_monk` named), `eadnoth_smith`, `leofgifu_chandler`, Brother Aelfhere, Wulfhild, Herewulf, Hroald, Eanred | 28 | L2 |
| Act III (bible 1.6, act3 12, world-and-hubs 15.1) | `ceadda_black`, `bard_of_holm`, `wermund_moneyer`, `thorkel_long_arm`, `hogni_salt_eye`, `beonna_eelman`, `wilburh_reedcutter`, `ceolwine_deserter`, `ecgbald_smith`, `cudda_fenboy`, `tidburh_fletcher`, `big_sigewulf`, `aelfwaru_stowmere` | 13 | L3 |
| Act IV (bible 1.6, act4 13.1, side-content SC-23) | `ealdhun_captain`, `cola_runaway`, `tidburh_baker`, `father_ceolred`, `sigeric_reeve`, `hallkel_houndsman`, `bolli_tees`, `thorgils_quartermaster`, `beorn_guide`, `ceadwalla_guide`, `halli_seawolf`, Osgar | 12 | L4 |
| Reserve (not built unless the reserve quest is) | Leodred (SQ-R1) | (1) | — |

Kolr, Geirr and Solvi share the `bjarki_brother` model with three heads. Thorkel Long-Arm and Grim
are fighters too (3.2).

**Count:** 87 recipes (plus 1 reserve).

### 2.6 Modular character kit and generic NPC classes

The kit builds the minor cast, generic NPCs and enemy skins. Final art makes it once per culture.

| Kit part | Contents (final) | Count | Placeholder |
|---|---|---|---|
| Heads | Saxon and Danish men and women, young, middle-aged and old; 2 child heads; 1 Frankish; 1 Pictish | 24 | PRIM sphere heads with a coloured hood or cap box; GEN face decal (two eyes, brow line) |
| Hair and beards | braids, side braids, shaved sides, tonsure, veiled hair, long and short beards, forked beard | 30 | PRIM boxes and capsules in hair colours |
| Outfits | Saxon tunic and hose (3 classes), Danish tunic and trousers (3), thrall wool with collar, monk habit, nun habit, Frisian trader, fen-folk eel-skin and reed-cloak, court dress, apron (smith, baker), Pict | 18 | PRIM body colour bands by faction |
| Headgear and cloaks | hoods, caps, fur hats, veils, cloaks by faction | 16 | PRIM |
| Accessories | belts with pouches, keys, arm-rings, torcs, iron collars, crosses, hammer amulets | 20 | PRIM |

| Generic class (non-combat) | Variants (recipes) | Where | Priority |
|---|---|---|---|
| Haldwick household 867 (feast guests, servants, watchmen with lanterns) | 8 | Prologue | VS |
| Kin household (men, women, thralls, children) | 8 | steading, Act IV fires | VS |
| `dane_woman`, `dane_settler` | 6 | steading, Jorvik, farms | A1 |
| `saxon_villager` (men, women, old, children) | 8 | farmstead, Wealdham, Ashby, Brueford, Thornford, Haldwick village | VS |
| `thrall` (Saxon and Danish) | 4 | steading, Jorvik pens, Haldwick 884 byre | VS |
| `saxon_monk` and nuns | 6 | St Cuthred's, Cyneburh minster and abbey | A1 |
| Jorvik townsfolk and Frisian traders | 6 | Jorvik, Frisa-wic, Stowmere | A1 |
| Wessex court (thegns, wives, clerks, servants, guards off duty) | 8 | Cyneburh | L2 |
| Fen-folk | 6 | Fens | L3 |
| Haldwick 884 villagers and Osric's servants | 6 | Ch 15–16, Epilogue | L4 |

**Count:** 108 kit parts; 66 generic recipes.

### 2.7 Crowds

| Asset | Use | Placeholder | Final | Priority |
|---|---|---|---|---|
| Formation soldier (shield + spear or axe) in 6 faction colours | Whitestone (~400), Ashby, Brueford, the Act IV moor army, Ch 15 parley (~120 Danes on the walls) | GEN: capsule and shield quad merged into **one mesh**, one shared material per faction colour, a **procedural Shader Graph sway** with a phase taken from a hash of the world position (no `MaterialPropertyBlock`s, so the GPU Resident Drawer batches it); blocks over ~300 drawn by `FormationRenderer` with `Graphics.RenderMeshInstanced` (unity-technical-design 5.5) | 2 LODs; the same shader with 3 motion modes (idle sway, advance, clash) set by material keyword or a global value per block | A1 (Ashby) |
| Civilian crowd figure (men, women, children) | Jorvik market, Ch 7 arrival (~120), Christmas court, Hartsey, Thing camp | as above (`CrowdDirector`, 30–80 figures; the 8–12 nearest are full agents) | 3 motion modes (idle, cheer, flee; fleeing figures move along a `CrowdFlowSpline`) | A1 |
| Feast crowd (seated) | Haldwick 867 feast, Yule, Twelfth Night | REUSE full agents seated (8–12 near the player are full agents) | far diners: the same shader with 3 seated modes (eat, drink, toast) | VS |

**Count:** 3 crowd families, 9 procedural motion modes. *Why not vertex-animation textures (VAT):*
the procedural sway needs no baker and no baked textures, and batches under the GPU Resident Drawer;
a VAT baker is optional Track F polish only (OQ10, unity-technical-design T-19).

### 2.8 Faces, close-ups and portraits

| Asset | Need | Placeholder | Final | Priority |
|---|---|---|---|---|
| Close-up details (ENGINE `closeup.detail`) | `scar` (palm), `ring` (boar's-head ring), `charter` (wax seal), `eyes` (tight crop) | PRIM inserts on a close-up stage | 4 high-detail insert models | VS |
| Facial rig | dialogue camera close-ups for every speaking character | GEN additive "lip-flap" driven by VO amplitude (unity-technical-design 9.7); 8 mood poses on a simple jaw and brow | blendshape or bone face rig on the main and secondary cast (40 faces); the modular kit heads share one rig | VS |
| Mood set | the prototype's moods (neutral, smile, angry, sad, afraid, sly, pain, surprised) | 8 poses | 8 expressions per face rig | VS |
| Codex portraits | journal Characters page, dialogue name plates | GEN rendered in-engine from the visual (portrait camera, palette background), so they update when final art lands | same pipeline, lit portrait set | VS |

---

## 3. Enemy types, named fighters and bosses

### 3.1 Regular enemy classes

Classes come from combat-and-skills 1.9, bible 1.6 (generic ids) and the act documents. Skins are
REUSE of the class mesh with faction colours and kit swaps.

| Class (id) | Kit and behaviour that the art must show | Skins and variants | First used | Placeholder | Final notes | Priority |
|---|---|---|---|---|---|---|
| `fyrdman` | farmer-soldier: pitchfork, wood-axe, spear, sling, short bow; nervous, flees | 6 (by weapon; one "flees" variant) | Prologue farmstead | PRIM B1 in undyed wool and a Crown-blue armband | ragged, mismatched gear; reads "not a soldier" | VS |
| `saxon_spearman` | keeps distance, pokes | 3: Crown blue; Osric green (`osric_spearman`, act2 14); Haldwick 884 garrison | Prologue wave 2 | PRIM + spear | | VS |
| `saxon_thegn` | sword and shield, disciplined, parries | 3: reeve (Ch 2), dismounted rider, royal thegn | Ch 2 | PRIM + cross shield | helmet and long mail read "elite" | A1 |
| `saxon_archer` | stays at the back | 2: Crown, Osric | Ch 2 crest archer (a fyrdman with a bow), Ch 10 | PRIM + bow | | A1 |
| `huscarl` | long mail, Dane axe, slow recovery | 1 | Ch 10, Ch 13 (allies) | PRIM B2 royal blue | | L2 |
| `relic_priest` | buffs nearby Saxons (a visible aura is NOT magic: a raised reliquary and a chant) | 1 | Act II–III battles | PRIM Church brown + reliquary box | | L2 |
| `hired_knife` | seax and club, padded tunic, weak to kicks (act2 14) | 1 | Ch 7 tannery | REUSE `saxon_spearman` body | | L2 |
| `raider` | aggressive wild swings | 4: camp-follower looter (Ch 5, one carries a stolen church candlestick); Hrolf's raven; Chilled (Act III); outlaw (Act IV) | Ch 5; silhouettes in the Prologue (non-combat) | PRIM charcoal + raven shield decal | bearskins and raven motifs for Hrolf's men | VS (silhouettes), A1 |
| `raider_skater` | fast closer on ice, slow on land | 1 | Ch 11 | REUSE raider + bone skates and pole | | L3 |
| `shieldmaiden` | fast, many feints | 2: Hrolf's band, Eydis's band (Ch 8) | Ch 8 | PRIM B3 | | L2 |
| `berserker` | ignores pain, unblockable charge, no stagger | 2: Act III, Act IV walls | Ch 11–13 | PRIM B2 bare-chested, bear-pelt | no supernatural effects; fury shown by animation and sound | L3 |
| `hirdman` | heavy, shield hooks, breaks thin ice | 3: Hrolf's, Kin household (Ch 3 non-lethal guards; Act IV allies or enemies), `bolli_tees` leader | Ch 3 (Kin guards) | PRIM B2 | | A1 |
| `danish_bowman` | volleys; fire-arrows on Berserker | 2 | Ch 8 | PRIM + bow | | L2 |
| `godi_enemy` | chants to buff berserkers; interrupt with a throw or bash | 1 | Act III | REUSE Thorvald's look kit (antler hood) | | L3 |
| `fen_outlaw` | throws mud to blind, sets traps | 2: Wulfmaer's or Black Ceadda's band | SQ13 | PRIM Folk green, reed-cloak | | L3 |
| `frankish_mercenary` | heavy armour, long sword | 2 | Ch 9–10 | PRIM steel grey | Frankish kit distinct from Saxon and Danish | L2 |
| `pict_warrior` | uphill wall defenders; chief variant | 3: warrior, spearman, chief | A2 flashback | PRIM, blue-painted skin bands | an original Pictish look (no film or game reference) | A1 |
| Non-hostile watchers | Haldwick watchmen with lanterns (Prologue: carry the boy back); Kin household at the longhall door (Ch 3); Cyneburh guards | 3 | Prologue | REUSE generic classes | | VS |

**Count:** 18 classes, about 41 skins and variants.

### 3.2 Named fighters and bosses

| Fighter | Fight | Visual and kit needs | Placeholder | Priority |
|---|---|---|---|---|
| `sigtrygg_training` | Prologue 871 tutorial duel (wooden sword) | REUSE `sigtrygg` + wooden sword | REUSE | VS |
| `bjarki` | Ch 1 holmgang (3 shields); Ch 13 champion if `lost_to_bjarki` (improved kit) | holmgang shields; war kit | PRIM | VS |
| `kolr`, `geirr`, `solvi` | SQ3 (Solvi's bare-handed bout, Geirr's ambush) | `bjarki_brother` model | REUSE | A1 |
| `geir_watchman` | Ch 3 grapple (non-lethal brawl) | lantern, watch kit | REUSE | A1 |
| Folkmar's steersman | Ch 3 buy route: glima on the jetty (new unnamed fighter, a recipe) | wrestler kit | REUSE | A1 |
| `kolbeinn` | Ch 2 scuffle (fists), A5 practice bouts | — | REUSE | A1 |
| `grim` | Ch 4 caught branch duel (bearded axe, hook, kick; nose broken by the headbutt finisher, read in Ch 5); Ch 12 ambush | crooked-nose head variant after `ch4_fought_grim` | PRIM | A1 |
| `cuthwine` | Ch 5 chase and tackle | scout kit; bandaged nose in Ch 5 P2 | REUSE | A1 |
| Boar of Hagwood | SQ4 boss animal (section 4) | | | A1 |
| `beornoth` | Ch 6 yard test ("third touch", `a2_yard_test_won`) | practice weapons | REUSE | L2 |
| `skuli_crow` | Ch 8 (crow feathers in his beard) | raven band kit | REUSE | L2 |
| `waldric_frank` | Ch 9 boss in the lists: phase 1 sword and kite shield (integrity 240), phase 2 two-handed sword; yields | 2 weapon kits, shield break, tired state | PRIM B2 | L2 |
| `big_sigewulf` | C1 task 5 ice-fair wrestling bout | wrestler | REUSE | L3 |
| `thorkel_long_arm` | Ch 13 champion (if Bjarki dead or spared); Ch 15 door-ward | long-reach weapon | PRIM B2 | L3 |
| `eydis` (as champion or duel) | Ch 13 champion if Sigtrygg was killed (cannot die); **playable** in her champion duel for you (A3-8); Ch 15 duel if Kin ≤ −40 | full player moveset (spear, painted shield) | REUSE `eydis` | L3 |
| `thrand` | SQ17 fog boss (vanishes, attacks from behind, chants); can be talked down | mud, bear-claw necklace | PRIM B2 | L3 |
| `hrolf` | Ch 16 boss, 3 phases (hook, trestle kick, shield charge; Dane axe two-handed, cleave through a pillar, hurls a burning bench; berserk, unblockable chain, winded kneel, grab) | shield thrown away (prop), burning bench, falling beams | PRIM B2 | L4 |
| `osric` | Ch 16 standoff (not a fight: gaze timing with a knife at Leofrun's throat) | knife prop | REUSE | L4 |
| `thorgils_quartermaster`, `bolli_tees`, `hallkel_houndsman` | Ch 15 sea-cave (tally-staff, throws casks); Ch 14 Tees outpost leader; SQ21 huntsman with hounds | recipes with props | REUSE | L4 |

**Count:** 22 named fighters (VS 2, A1 8, later 12; the Boar of Hagwood is counted in section 4).
Six have boss-grade kits (Bjarki, Grim, Waldric, Thrand, Thorkel, Hrolf); Eydis needs a second
playable moveset.

---

## 4. Animals

Ambient life is required by world-and-hubs 3.7 ("dogs, chickens, ravens, gulls, eels in the trap,
the herd"). Four quadruped rigs cover the mammals; birds and eels are procedural.

| Animal | Ids and roles | Variants | Placeholder | Final notes | Priority |
|---|---|---|---|---|---|
| Horse (rig 1) | `kolfaxi` (black warhorse; dies on the horse route, SC-17), `grani` (Eydis's grey mare), the Saxon grey (if `horse_sacrificed`), riding horses for companions, Arnbjorn's white horse, pack and cart horses | 6 coats + tack sets (Danish, Saxon, cart) | PRIM compound primitives (box body, cylinder legs) with a procedural gait; FREE CC0 low-poly horse for animation tests, on a **Generic** rig (`Generic_Horse` import profile) | one horse mesh, coat materials, saddle and bridle meshes | VS (Kolfaxi, Ch 1 arrival) |
| Dog family (rig 2) | `hwita` (Leofrun's white hall dog, Prologue: Aldric must hold her still), steading and Haldwick kennel dogs, `war_hound` (Hrolf's and Osric's dogs: scent cone, knock-down lunge, scared off by a bash) | 4 (Hwita, hall dog, kennel dog, war hound) | PRIM | war hound heavier with a spiked collar | VS (Hwita, kennels) |
| Wolf (rig 2) | packs of 3–5 (combat 1.9); A4 hunts (the she-wolf, cubs in the den) | 3 (grey, dark, she-wolf) + cub | PRIM | | A1 |
| Wild boar (rig 3) | the Boar of Hagwood (SQ4, oversized boss) and ordinary boar; also pigs (pigsty) | 3 (giant boar, boar, domestic pig) | PRIM | the giant boar needs tusks that read from 20 m | A1 |
| Deer (rig 4) | the feast stag (A4 hunt #3) | 2 (stag, hind) | PRIM | | A1 |
| Cattle and oxen (rig 4) | byre, the ox wain (Ch 11 task 2), Ashby burned farms | 2 | PRIM | | A1 |
| Sheep and goats (rig 4) | Wealdham fold (A4 #1), Ecca and Ebba's flock (SQ19, herding verb `HerdController`), goats that scatter in the Ch 2 gate-field | 3 (sheep, ram, goat) | PRIM | flock behaviour needs cheap LODs | A1 |
| Poultry | chickens, geese (Ragnhild "afraid of geese"), ducks in the Fens | 3 | PRIM | | VS (chickens) |
| Wild birds | ravens (the raven on a stump, the bathhouse door, Hrolf's emblem), crows, gulls (Gull Reach, the coast), heron (Ch 11 fen moment), swans (Swanholm), owl (night) | 6 | GEN flock impostors and simple flap animation | flocks as GPU-instanced sprites far away, meshes near | VS (ravens, gulls) |
| Fish and eels | eels in traps and on smoke racks (C3, Ch 11 task 1), fish on the fishing boat | 2 | PRIM | procedural wiggle | L3 (eels), A1 (fish) |
| Dead animals | the frozen horse in the ice (Ch 11), horse skull on a pole (`barrow_watch`), carcass (the stag), pelts | 4 | PRIM | | L3 / L4 |

**Count:** 4 quadruped rigs; 39 animal variants (35 living, 4 dead or partial).

---
## 5. Environments

The world is 5 hubs, satellites and mission levels: **89 scenes, 87 in the build** (world-and-hubs
13.2). Environments are built from shared **kits** (5.1) on Unity Terrain (5.2) and dressed per
scene and per state layer (5.4). Greybox rules (unity-technical-design 9.5): ProBuilder walls,
floors, stairs and ramps on a 0.5 m grid (wall 4 m, door 1.2 × 2.2 m, hall bays 4 m), landmarks
modelled roughly first so players can navigate by them, `Col_*` collision kept when the visual
swaps.

### 5.1 Building and nature kits

| Kit | Contents | Pieces (final, rough) | Placeholder | Final notes | Priority |
|---|---|---|---|---|---|
| K1 Northumbrian timber hall and burh | the Haldwick hall as **one prefab** `PF_haldwick_hall` with two dressing sets (867 and 884: world-and-hubs 9.2): 40 × 15 m, ridge 9 m, 2 rows of 6 carved pillars, 8 m hearth, dais 15 × 4 m, great door; solar; kitchen passage and bakehouse; chapel 12 × 6 m; palisade on a stone footing (low in 867, higher with a stone gate in 884); Saxon houses, byres, stables, weaving shed, kennels | 70 | PRIM ProBuilder on the grid; boar tapestry as a blue quad with a gold boar decal | carved pillars and the boar tapestry are hero pieces; the 884 set adds Osric's green hangings and a second hearth-chain; burnt and collapsing versions of roof bays for Ch 16 (4 stages) | VS |
| K2 Danish steading | longhall 45 × 12 m (high seat under the shields of eleven walls, Thorvald's god-post alcove, the skald's stool, the thrall corner), smithy, pen and byre with ring-bolts, stables, kitchen and weaving house, storehouse with tally-sticks, brewhouse, boat-shed and 40 m jetty, gate with **wolf-head gate-posts**, watch hut with a horn, turf and shingle roofs | 60 | PRIM | season dressings (871 spring, 875, Yule snow, spring thaw and mud); Act IV reuse for Kin tents | VS |
| K3 Jorvik: Roman ruins and the river town | Roman walls, colonnade stumps, the fallen basilica, the statue's head, the **bathhouse vault** with the cold plunge pool, gallery and hypocaust crawl; timber bridge on stone piers; strand booths; quay and jetties; water-gate quarter (tavern-hut, tannery vats, Orm's shed, the well square); slave pens under a stained awning; Thordis's turf house with bone wind-chimes; the law-stone | 75 | PRIM; Roman stone as pale grey ProBuilder blocks with a GEN masonry pattern | the Roman layer must look ruined and reused, never like a specific real site | A1 |
| K4 Monastery | St Cuthred's: stone chapel, cloister, archive and sacristy, infirmary garden, gatehouse, precinct wall, gate-field cottages, mill-race, beach stakes, a wrecked boat; burning states | 45 | PRIM | stone-and-timber Northumbrian monastery; burnt variant if `monastery_burned` | A1 |
| K5 Wessex royal burh | Cyneburh: the King's hall on its mound with the **gold dragon**, the Witan hall, the minster with its **14 m wooden bell tower**, the abbey, the guest-hall, the bower and its stair, the buttery, stables, thegns' halls, the hostages' house, walls, the **South Gate's twin towers**, East Gate, west wicket, water gate, Tanners' Lane, Market Street, the lists (24 × 16 m inside hazel rods) | 90 | PRIM; the three landmarks (bell tower, hall on the mound, twin towers) modelled roughly first | 4 season dressings (summer, autumn, Christmas, burning); fire-damaged pieces for Ch 10 | L2 |
| K6 Fens | reed beds (instanced), low islands, landing stages, fowler's huts, eel-smoke racks, Hartsey tents and the war-tent, the thatched infirmary, Ecgbald's forge, Sedgeholt's chapel of St Botwine (no bell), Stowmere market cross (ring-knot on one side, cross on the other), the outlaws' causeway, wattle hurdle road (Gull Reach), the watch-willow, the dead alder on Swanholm; **ice tiles 2 × 2 m** (black, white, thin with a diagonal hatch, hole) and water planes | 55 | PRIM; ice tiles as flat planes with GEN patterns (act3 3.1 table) | frozen and thaw versions of every waterline piece; reeds must instance well (< 1,500 draw calls in the hub) | L3 |
| K7 Camps and field works | tents in 4 faction styles (Kin, Army, Crown, Osric), Hrolf's winter camp, the Thing camp tents by jarl, palisade stakes, the Tees stockade and tower, gallows (Osric's at the bend; `gallow_law`), the beacon cage, barrow lookout with a horse skull, the war-council tent | 40 | PRIM | | A1 (Ch 4 Thing camp) |
| K8 Coast, cliffs and caves | black basalt headland and cliffs, shingle and sand beaches, surf rocks (the Mare's Teeth), the **sea stair** (90 steps, 80 m), the **sea-cave** (tide hall 40 × 12 m, Osric's store 25 × 15 m, chimney and cut stair 30 m), harbour jetty and 20 village houses, Wulfstan's fishing hut and whalebone cross, the Frisa-wic strand | 45 | PRIM; GEN terrain for the headland | wet rock and tide-line materials; the headland silhouette must be original (world-and-hubs 9.2) | VS (headland seen from the burh), A1 (cliffs, beaches) |
| K9 Pictish hill fort | earth rampart, uphill timber wall, round houses, the chief's rampart, carts | 15 | PRIM | rain-soaked | A1 |
| K10 Village and farm | Saxon and Anglo-Danish farmsteads (barley field, longhouse, byre with hayloft, pigsty, orchard), Wealdham (thirty roofs, the wooden church of St Cynebald), Ashby's burned village and church, Brueford farmstead and mill on the Parrett, Thornford, Twin Oaks farm (two oaks grown together over the gate), the burnt mill at Burnt Mill ford | 50 | PRIM | burned and intact states | VS (farmstead) |
| K11 Nature | trees (oak, ash with the hero **Odin's ash**, hazel, willow, alder, birch, yew, thorn), shrubs (gorse, bramble, heather), grasses and barley, reeds, rocks and boulders, the chalk **white standing stone**, rune-stones in the landscape, snow-laden and bare variants | 70 | FREE CC0 low-poly trees recoloured, or PRIM cones and cylinders | SpeedTree-free approach: authored meshes with wind vertex animation; seasonal material swaps (summer, autumn, winter, spring) | VS |
| K12 Terrain layers | grass, meadow, mud, snow (fresh and packed), ice, dirt road, Roman street paving, gravel and shingle, sand, chalk, heather moor, forest floor, marsh, ploughed field | 15 layers | GEN Terrain layers with procedural palette textures (10–15% value variation) | final terrain textures swap by layer (unity-technical-design 9.5) | VS |

**Count:** 12 kits, about 630 final kit pieces.

### 5.2 Skies, lighting scenarios and weather sets

| Asset | Contents | Count | Placeholder | Final | Priority |
|---|---|---|---|---|---|
| Sky presets | winter dawn (holmgang), Yule night, spring rain, summer day, autumn overcast, Christmas snow, Midsummer dusk that is never fully black (Ch 15), burning-night red (Prologue, Ch 10, Ch 16), dawn after the fire (Ch 16), sea night, fen fog, chalk-hill April day (Whitestone) | 12 | GEN gradient skybox materials with a cloud layer | painted or procedural skies with matching lighting | VS (4: feast night, burning night, spring day, winter dawn) |
| Lighting presets and APV bakes | **real-time sun and moon** everywhere, driven by `TimeOfDayService`: one **lighting preset** per hub time slot (4 slots per hub: world-and-hubs 3.3 and 11.2) and per mission (sun or moon angle and colour, gradient ambient, a Volume): about 50 presets, data only, no bake. **Final art only:** Adaptive Probe Volumes with **2 scenarios (Day, Night)** blended for dawn and dusk, **one Baking Set per base scene with its state scenes**. *Assumption:* about 40 Baking Sets (89 scenes minus 41 state, mission, route and epilogue layers and 6 system and development scenes ≈ 42), so about 80 bakes in all, not one per slot (unity-technical-design 9.6, T-20) | about 50 presets; ~40 Baking Sets (final) | GEN real-time presets; **no lightmaps and no baked GI in greybox** (M0–M3) | APV Day/Night per Baking Set with final meshes | VS (presets) |
| Weather sets | snow, blizzard, rain, fog (scene fog lerped by `FenFogZone`), sea spray; each a particle set + Volume + ambience | 5 | GEN particles | final particle sets and sounds | VS (snow, rain) |

### 5.3 Per scene and hub

"Unique" counts the set pieces that only this scene needs (beyond the kits).

| Scene ids (world-and-hubs 13.2) | Region and use | What must be built | Size | Unique set pieces | Priority |
|---|---|---|---|---|---|
| `S_boot`, `S_main_menu`, `S_ui`, `S_travel` | system scenes | title backdrop (a small 3D stage: the Haldwick headland at night), travel-cut stage, chapter-card stage | — | 3 | VS |
| `S_dev_gym_combat`, `S_dev_gym_traversal` | development only | test arenas: holmgang square, shield-wall lane, ice, punt water, horse ring, NavMesh link course | 60 × 60 m; 200 × 200 m | 0 (greybox only) | VS |
| `L_cs_saga_montage` | cutscene stage | parchment-lit stage for posed tableaux: "seven winters", act cards, fate cards | 10 × 10 m | 2 | VS |
| `L_haldwick_867` | Prologue | the hall (K1) dressed for the feast (blue cloth, golden boars, bright shields), behind-the-tapestry passage, kitchen passage and bakehouse, the yard (well, stables, chapel, weaving shed, woodpile, kennels), the postern and 60 m ravine path, the **dog-run** with Hwita's scratched boards; fire states for the hide-and-run | ~260 × 180 m (burh playable) | 8 (tapestry, high table, well, postern door and bar, torch bracket, Hwita's paw-prints, dog-run boards, feast tables) | VS |
| `L_sigtrygg_steading` + `_871`, `_875`, `_yule`, `_spring`, `_ch01`, `_ch03` | Act I hub H1 (base and 6 layers) | K2 core 250 × 250 m in a 1.2 × 0.6 km ring (the ford and Thing-mound, lookout rise, Ragnhild's stone, the fold); training yard 30 × 20 m with straw targets (871/875); Yule bonfire, knife-throwing post, frozen Ouse; holmgang field with the hazel square and cloak; Ch 3 dressing (captives in the pen, Folkmar's Frisian ship at the jetty, brewhouse hiding places: the malt bin, a loose hearth stone, a false-bottomed cask); spring mud and the maypole stump | 1.2 × 0.6 km | 14 (gate-posts, high seat, war-arrow board, tafl board, knife post, holmgang square, rune-stone Eydis cannot afford, Yule post, Ragnhild's stone, watch-hut horn, Kolfaxi's stall, the tally-sticks, hiding places, the Thing-mound) | VS (base, 871, 875, yule, ch01), A1 (spring, ch03, the ring) |
| `L_sacred_grove` | H1 satellite: Ch 1, SQ2 | 60 × 50 m clearing: **nine god-posts**, the blót stone, Odin's ash with the hollow (raven feather), 150 m hill path with Thorvald's lantern posts and a raven on a stump | 60 × 50 m + path | 4 | VS |
| `L_first_raid_farmstead` | Prologue 875 | river landing with the beached ship, barley field (tall grass to flank), longhouse yard, byre with hayloft (the Saxon boy), pigsty, orchard | 90 × 70 m | 3 | VS |
| `L_sea_wolf_voyage` | Ch 2 | the **Sea-Wolf** deck (24 m, a moving platform) on a sea plane; the Corpse-Gull alongside | ship + sea | 2 (the ships: 6.3) | A1 |
| `L_st_cuthreds` | Ch 2 | K4 monastery, beach with surf line and stakes, dune path with a wrecked boat, gate-field, cloister, archive (the charter), sacristy, chapel | ~300 × 200 m | 5 | A1 |
| `L_jorvik` + `_town_winter`, `_town_spring`, `_thing`, `_ruins_night`, `_thingfield` | H2 (Act I and Act IV) | K3; the meadow (winter sledge-ground; spring horse fair; Ch 4 tents by jarl and the war-arrow post; Act IV host), the Thing field and law-stone, the night ruins and bathhouse listen zone | 500 × 350 m | 10 (law-stone, war-arrow post, bathhouse pool, hypocaust crawl, statue head, Corpse-Gull prow, booths of Wigbert, Hauk, the grain-seller and Vigfus) | A1 (L4 for `_thingfield`) |
| `L_hagwood`, `L_wealdham`, `L_haldwick_cliffs`, `L_pictish_fort` | H1 satellites | old forest with settler farms and the boar's ground; Wealdham (K10) with the church of St Cynebald; clifftop with a view down into the burh and Wulfstan's hut; K9 hill fort in rain | 600 × 400; 250 × 200; 500 × 250; 120 × 80 m | 8 | A1 |
| `L_ashby_road`, `L_ashby_ford` | Ch 5 | 400 m road, the burned village (90 × 80 m, fallen church roof as a vantage), hazel wood with the chase spline and a beck, camp slope; the ford 150 × 40 m below a 60 m ridge, gravel bars | as listed | 5 (burned church, ford gravel, ridge, Beornoth's red bull banner, camp) | A1 |
| `L_cyneburh` + `_summer`, `_autumn`, `_christmas`, `_burning`; `L_ch09_lists`, `L_ch09_witan` | H3 (Act II hub) | K5 burh 400 × 300 m in a 700 × 550 m area; Osric's camp (autumn); the Christmas fair; fire volumes and blockers (Ch 10); the lists with the crowd on three sides, the marshal's staff and two braziers; the Witan (a row of thegns whose heads nod or look away) | 700 × 550 m | 12 | L2 |
| `L_somerset_road`, `L_brueford` (+ `_raids`), `L_selwood`, `L_thornford`, `L_eorlsdun_downs` | Act II missions and satellites | 1.2 km linear road (ride); Brueford causeway, farmstead, lane and landing, Wulfhild's farm and the mill on the Parrett; Selwood deep forest and Ealhstan's hermitage; Thornford's mixed village and boundary stones (SQ12); the chalk downs race course, low detail | as listed | 9 | L2 |
| `L_fens` + `_frozen`, `_thaw`; `L_swanholm`, `L_holm_island`, `L_deep_fens`, `L_danish_winter_camp` | H4 (Act III hub) and satellites | K6 over 1.5 × 1.2 km: Hartsey, Sedgeholt, Stowmere, the Crossings, Wide Mere, Gull Reach, Holm's herb garden, the deep fens' fog and mud, Hrolf's winter camp at the fen edge; Swanholm's truce fire and the dead alder | 1.5 × 1.2 km | 12 (war-board with 8 pegs, market cross, St Botwine's chapel, watch-willow, herb garden, truce fire, Raven-Feeder's ground, frozen horse, hurdle road, Hartsey pen, the forge, the infirmary) | L3 |
| `L_whitestone_hill` | Ch 13 | chalk hill about 1 × 0.4 km: fen foot, shoulder, slope, crest, **the white stone**, river foot, hollow, fen path; space for ~400 formation soldiers | ~1 × 0.4 km | 3 (white stone, raven banner at the stone, the ships on the river) | L3 |
| `L_northumbria_road` + 12 cells + `_day`, `_dusk`, `_eve` | H5 (Act IV hub) | 3 × 4 km region in 12 streamed cells: the Roman Street with milestones every 1,000 paces, the Tees, Wear and Tyne, Barrow Watch, Tees crossing stockade, Twin Oaks farm, the Wending Stone on rollers, Burnt Mill ford, Gallow Law's beacon, the Wear-mouth ferry and Beorhtel's hut on stilts, Frisa-wic, the camp on the moor | 3 × 4 km | 12 | L4 |
| `L_haldwick_884` + `_night`, `_burning`, `_dawn`; `L_haldwick_ravine`, `L_haldwick_sea_cave`, `L_haldwick_harbour`; `L_h884_postern`, `_seacave`, `_sea`, `_siege`, `_parley`, `_frontal`; `L_h884_finale` | Ch 15–16 | the 867 burh rebuilt (K1 884 set) on the 600 × 450 m headland: the neck road (350 m, ditches, Osric's gallows), the main gate (10 m passage, 8 m tower with murder holes, windlass and double bar), walls (5 m, wall-walk 2 m, 4 towers, Midsummer fire baskets), the beck ravine (140 m) and the iron-bound postern, the yard with Hrolf's tents and a siege forge, the solar (Osric's bed, chest, loom, brazier, the window over the ravine), the harbour village, sea stair and harbour gate (iron grille), the sea-cave with the drowning bell and Osric's silver; six route dressings; the burning hall in 4 fire stages | 600 × 450 m | 16 | L4 |
| `L_epi_lord`, `_hall`, `_jarl`, `_kinslayer`, `_red`, `_wolf`; `L_cs_hall_coda_900` | Epilogue | 6 vignette dressings of about 120 × 80 m on `L_haldwick_884` (rebuilt hall at Yule; a grave by the chapel under a boar-stone; the harbour with a ship for the west); the minster room in 900 (desk, candle, the chronicle) | per vignette | 8 | L4 |

**Count:** 89 scenes (87 shipped); about 140 unique set pieces on top of the kits.

### 5.4 State and dressing layers

Every hub state layer carries its own dressing, NPC schedules, lighting Volume, weather and NavMesh
(world-and-hubs 13.1). The dressing sets are REUSE of kit and prop assets, so they cost layout
time, not new art: **17 hub state layers, 12 mission layers, 6 route layers, 6 epilogue vignettes**.

---

## 6. Props

### 6.1 Props by category

| Category | Examples (from the design documents) | Unique (rough) | Placeholder | Priority |
|---|---|---|---|---|
| Hall and house furniture | trestle tables, benches, high seat, high table and dais, Eadwulf's chair, beds and sleeping benches, chests, looms, the boar tapestry, shields on walls, wall hangings (blue cloth; Osric's green), doors and bars | 35 | PRIM | VS |
| Tableware and food | drinking horns (incl. the watered horn in Ch 9), cups, platters, cauldrons, bread, honey cakes (`honey_cake`), the bean-cake (Twelfth Night), eel stew, meat on the spit | 30 | PRIM | VS |
| Domestic and storage | barrels, casks (incl. a false-bottomed cask), sacks, baskets, pots, buckets, querns, malt bin, tally-sticks, keys | 35 | PRIM | VS |
| Craft and work stations | forge, anvil, grinding wheel, bellows, weapons rack, loom, quern, woodpile and axe, net rack, tanning vats, brewing vats, bread oven, smoke racks, fletcher's bench, carver's stone on rollers and chisels, mill wheel (Brueford; burnt at Burnt Mill ford) | 25 | PRIM | VS (forge, loom, quern, woodpile) |
| Farm and animal | fences and wattle hurdles, sheepfold, troughs, ring-bolts, hay, carts, wains, sledges, pens, the slave pen awning, beehives | 30 | PRIM | VS |
| Pagan sacred | nine god-posts (3 meshes × 3 carvings), the blót stone, rune staves (9, for the casting), Thorvald's rune staff and antler hood, Thor's hammer, rune-stones (Ragnhild's stone; the stone Eydis cannot afford; the Wending Stone; Eadwulf's rune-stone D3), Thorvald's lantern posts, horse-skull pole | 15 | PRIM | VS |
| Christian | altars, crosses (wooden, stone, the Stowmere market cross, the whalebone cross), reliquary (SQ7), crozier, candlesticks, chalice, minster bell, gospel books, the psalter (Ch 4), the Heron Gospel (SQ18), lectern, scriptorium desk, baptismal font or river-side baptism set, boar-stone grave | 25 | PRIM | A1 |
| Documents and examine items | see 6.2 | 45 | PRIM with GEN text textures | VS |
| Market and trade | booths and awnings, scales, coin piles, amber, furs, books on a trader's table, bread trays, grain sacks, weapons for sale | 25 | PRIM | A1 |
| Lights and fire | torches and wall brackets, lanterns, braziers, candles and rushlights, the Yule bonfire, Midsummer fire baskets, beacon cage, cook-fires, campfires, fire-pots | 15 | PRIM + GEN fire VFX | VS |
| Military camp and war | tents (in K7), the **war-board** with eight carved pegs (Hartsey), the **driftwood model of Haldwick** and route tokens (Ch 14 map table), training targets, weapon racks, practice ring, the holmgang cloak, hazel rods and pegs, Ceolberht's tally-board | 25 | PRIM | VS (holmgang set) |
| Banners and heraldry | 6.5 | 14 | PRIM quads with GEN emblems | VS |
| Fens kit | punts (in 6.3), eel traps, fowling nets and decoys, hurdles, reed bundles, fish weirs, bone skates (`bone_skates`), ice-axe (`ice_axe`), fire-kit (`fire_kit`), snare-line, decoy fire, stakes (ambush tricks: act3 3.4) | 20 | PRIM | L3 |
| Games and mini-games | tafl board and pieces (9 × 9), throwing knives, the knife-throwing post and Yule post, skimming stones, drinking horns for Horn and Hold, race markers for the SQ8 downs race, the glima ring on the jetty | 12 | PRIM | VS (knives, tafl) |
| Death and aftermath | posed corpses by faction (6), burned timbers, scattered weapons and shields, graves and cairns, gallows with a hanged figure, the burned church roof, blood pools (decals, 9.4) | 15 | PRIM | VS |
| Small clutter | tools, ropes, nets, hides, antlers, skulls, buckets, brooms, firewood, bones, straw piles | 50 | PRIM or FREE CC0 low-poly clutter recoloured | VS |

**Count:** about 420 unique props (plus the 45 examine items in 6.2, the ships in 6.3, the siege
props in 6.4 and the banners in 6.5, which are counted separately in section 16).

### 6.2 Story items, clue items and examine models

Items the player examines (`ExamineView`, Investigation mode) or that appear in close-ups need a
higher-detail model and, where text is painted, a localized texture.

| Item id | What | Where | Detail needed | Priority |
|---|---|---|---|---|
| `charter` | Haldwick Charter with the nicked boar seal | Ch 2 archive; Ch 6, 9, 12 | painted text (localized), the seal close-up (`charter` detail) | A1 (VS for the close-up insert) |
| `boar_ring` | Osric's silver boar's-head ring; inscription *OSRIC MEC AH* | Ch 4 (seen), Ch 9 (taken) | ring close-up (`ring` detail) | VS |
| `brass_boar_ring` | brass decoy | Ch 9 | REUSE ring, brass material | L2 |
| 864 Haldwick grant | Eadwulf's true seal (a whole boar) | Ch 9 | painted text | L2 |
| `thor_hammer`, `wooden_cross`, `raven_feather`, `boar_tusk`, `freyja_boar_charm`, `rune_bone`, `saint_finger_bone`, `pilgrim_badge`, `heron_gospel_leaf` | trinkets and keepsakes | Act I–III | small models; icons in 11.4 | VS–L3 |
| `mother_brooch` | Mother's Brooch | SQ10, Ch 16, Epilogue | close-up | L2 |
| `hoard_arm_ring`, `bjarki_axe`, `wergild_receipt`, `brothers_axe` | prototype items | Act I | small models | A1 |
| `wolfsbane_twist`, `watch_tally`, `eydis_wire` | poison evidence; the sold watch; Eydis's silver wire | Ch 7, Ch 10, Ch 8 | small models | L2 |
| Ch 7 and Ch 9 clue objects | the rune-tally, Cynewald's lantern, Danish silver, the greased bar, watered ale and others behind the clue cards | Act II | examine models for about 12 objects | L2 |
| `carved_horse` | the third wooden horse (Sigtrygg); the half-carved horse in the arrow | Ch 12 | 2 states | L3 |
| `sigtrygg_horn`, `raven_arm_ring`, `osric_penny` | Sigtrygg's horn; Grim's raven arm-ring; Osric's new penny with the die flaw | Ch 12–15, SQ16 | close-up for the penny's flaw | L3 |
| `radbod_manifest`, `cola_map`, `honey_cake`, `lords_mail` (as a held item) | Radbod's tally; Cola's charcoal map; Tidburh's cake | Act IV | painted text for the map and manifest | L4 |
| Wynstan's wax tablet | the investigation board in the world | Act II (Ch 7, Ch 9) | stylus, wax states | L2 |
| Letters | SQ10 herb-code letters; Leofrun's letter (Ch 13) | Act II–III | painted text | L2 |
| The chronicle | Wynstan's book in 900 (Hall ending) | Epilogue | the first page in his hand: the opening caption (twist 7) | L4 |

**Count:** about 45 examine and story-item models.

### 6.3 Ships, boats and vehicles

| Asset | Use | Variants | Placeholder | Final notes | Priority |
|---|---|---|---|---|---|
| The *Sea-Wolf* (24 m longship) | Ch 2 playable deck (rowing on the drum beat, steering oar), Ch 2 return, the Kin fleet in Act IV, the "Grey Ships" (Act III) | sail variants (grey wolf; plain grey for the Grey Ships); beached; at sea; on fire (sea route, fire-arrows in the sail) | PRIM hull from lofted boxes, sail quad | the one ship built to hero quality; oars, shields along the rail, sail rigging | A1 (VS: the beached ship at the 875 farmstead, REUSE) |
| The *Corpse-Gull* | Hrolf's ship: black hull, raven sail; at anchor (Haldwick), escaping (Ch 13) | 2 | REUSE longship hull, black material | | A1 |
| Generic Danish longships | Hrolf's four ships at Jorvik (Ch 4); supply boats in the Fens | 3 sails | REUSE | | A1 |
| Frisian cog | Folkmar's ship (Ch 3); Radbod's *Golden Hen* (SQ20, sea route) | 2 dressings | PRIM | a distinct round-hulled trader | A1 |
| Fishing boat | Halli's boat (SQ5, spring); Haldwick harbour boats | 2 | PRIM | | A1 |
| River boat | the steading's boat to Jorvik (travel) | 1 | PRIM | | A1 |
| Punts | fen-folk punts, the player's punt (Act III), Danish boats in the thaw | 3 | PRIM | | L3 |
| Ferry raft | the Wear-mouth ferry with its rope | 1 | PRIM | | L4 |
| Carts, wains and sledges | Ch 5 cart (`cs_ch05_cart`), Ch 6 cart, the ox wain (Ch 11 task 2), sledges on the ice, the quartermaster's cart (Act IV) | 4 | PRIM | | A1 |

**Count:** 9 vessel or vehicle families, about 19 variants.

### 6.4 Siege and battle props

| Asset | Use | Placeholder | Priority |
|---|---|---|---|
| Ram **"Old Mother"** (roofed, `old_mother_ram`) | Ch 15 siege route | PRIM | L4 |
| Mast ram (no roof) | Ch 15 frontal route | PRIM | L4 |
| Siege ladders (6 points) | Ch 15 siege | PRIM | L4 |
| Fire-pots and their trail | siege, frontal, sea | PRIM + VFX | L4 |
| Murder-hole stones | gate passage wall | PRIM | L4 |
| Rolling barrels | sea stair wall | PRIM | L4 |
| Gate windlass, double bar, harbour grille, winch (gate hold) | Haldwick gates | PRIM | L4 |
| Stakes and caltrops | the stakes ambush trick, ditches | PRIM | L3 |
| Formation shields (shield quads merged into the formation soldier mesh) | every shield-wall crowd | GEN | A1 |
| Battle debris | broken shields, spears in the ground, dead horses, banners in the mud | PRIM | A1 |

**Count:** 10 families, about 14 unique props.

### 6.5 Banners and heraldry

| Emblem | Owner | Where | Priority |
|---|---|---|---|
| Golden boar on blue | Haldwick (Eadwulf's house) | Prologue hall, tapestry, Act IV allies, the boar-stone | VS |
| Grey wolf | the Kin (Sigtrygg) | gate-posts, shields, the *Sea-Wolf*'s sail | VS |
| Raven | the Great Army (Hrolf) | shields, the Corpse-Gull's sail, the raven banner at Whitestone | VS |
| Red bull | Beornoth | Ashby (Ch 5 P4) | A1 |
| Gold dragon | Wessex (Eadric's hall) | Cyneburh, Crown troops | L2 |
| Cross banners | the Church | Act II–IV battles; `evt_banners` (Ch 15) | L2 |
| Osric's green | Osric's household | Cyneburh guest-hall, Haldwick 884 hangings | L2 |
| Green branch | parley (Arnbjorn) | Ch 15 parley route | L4 |
| White shield (truce) | parley, Swanholm | Ch 12–13 | L3 |
| Ring-knot and cross | Stowmere market cross | Fens | L3 |
| Faction shield paints (6) | shield decal set | every combatant | VS |

**Count:** 10 emblems in about 14 banner, sail and decal assets.

---

## 7. Weapons, shields, armour and worn items

### 7.1 Player weapons

Weapon types come from combat-and-skills 1.6. Quality tiers (Rusty, Common, Fine, Masterwork) are
material and small-mesh variants; Legendary weapons are unique (7.2).

| Type | Unique meshes | Tier variants | Animation set (8.4) | Placeholder | Final notes | Priority |
|---|---|---|---|---|---|---|
| Sword (one hand + shield) | 3 (Saxon, Danish, Frankish-style long sword for Waldric is NPC-only: 7.3) | 4 per mesh | sword and shield | PRIM grey box blade, cylinder grip | pattern-welded look for Fine and above | VS |
| Bearded axe (one hand + shield) | 2 | 4 | axe and shield (hook) | PRIM | | VS |
| Dane axe (two hands) | 2 | 4 | Dane axe | PRIM | long haft; reach readable at a glance | VS |
| Spear (one hand + shield, or two hands) | 3 (Saxon leaf blade, Danish winged, boar spear) | 4 | spear and shield; spear two-handed | PRIM | | A1 |
| Seax (off-hand) | 2 | 4 | seax and takedowns | PRIM | | A1 |
| Hunting bow and arrows | 2 bows, arrows (normal, fire), quiver | 3 | bow | PRIM | arrows can be picked up again: a world arrow model | A1 |
| Throwing axe | 1 | 2 | throw | PRIM | | A1 |
| Javelin | 1 | 2 | throw | PRIM | | A1 |
| Wooden training sword | 1 | — | sword and shield | PRIM | | VS |

**Count:** 17 meshes, about 55 tier variants.

### 7.2 Legendary and story weapons

| Weapon | Story | Priority |
|---|---|---|
| **Haldwick** (`haldwick_sword`) | Eadwulf's sword; Wulfgar hid it; SQ19; +25% against Osric's men | L4 |
| **Grey Wolf** (`grey_wolf_axe`) | Sigtrygg's axe; given (forgiven) or taken (killed); a parley card | VS (carried by Sigtrygg), L3 (player) |
| **Bone-Breaker** (`bone_breaker_axe`) | Hrolf's Dane axe; taken after Ch 16 | VS (carried by Hrolf) |
| `bjarki_axe`, `brothers_axe` | prototype items (Bjarki and his brothers) | A1 |

**Count:** 5 unique weapons.

### 7.3 NPC-only weapons and held props

pitchfork, wood-axe, sling and stones, club, the stolen church candlestick (Ch 5 looter), short
bow, long sword and kite shield (Waldric phase 1), two-handed sword (Waldric phase 2), hook-axe
(Grim: a bearded-axe variant), tally-staff (Thorgils), Osric's knife (Ch 16), rune staff (Thorvald
and the godi), crozier (Aethelhard), iron-shod skating pole, punt pole, torches as weapons, Pictish
spear and shield, the reliquary (relic priest). **Count: about 18.**

### 7.4 Shields

| Shield (combat 1.3) | Integrity | Variants | Placeholder | Priority |
|---|---|---|---|---|
| Linden round shield | 100 | 6 faction paints (decals: Kin wolf, Army raven, Crown cross, Haldwick boar, Osric green, plain) | PRIM flattened cylinder + boss sphere | VS |
| Hide-covered round shield | 140 | 2 | PRIM | A1 |
| Iron-rimmed shield | 180 | 2 (Hrolf's in the Ch 16 boss phase 1) | PRIM | VS |
| Painted war shield (unique) | 160 | Eydis's | PRIM + GEN painted pattern | VS |
| Sigtrygg's shield (story reward) | 200 | grey wolf | PRIM | VS |
| Frankish kite shield | 240 (act2 boss) | Waldric | PRIM | L2 |
| Saxon cross shield (Beornoth's blue round shield) | — | 1 | REUSE linden + paint | A1 |
| Pictish shield | — | 1 | PRIM | A1 |
| Holmgang shields (3 per fighter) | — | plain | REUSE linden | VS |
| **Damage states** (all shields) | — | intact, cracked, missing planks, shattered pieces (integrity shown on the model: act1 section 3) | GEN decals + a broken-plank mesh swap | VS |

**Count:** 9 shield meshes, about 18 paint or material variants, a 4-stage damage set.

### 7.5 Armour, helmets, cloaks and worn trinkets

| Item (combat 1.7) | Variants | Notes | Placeholder | Priority |
|---|---|---|---|---|
| Wool tunic | Danish and Saxon cut | quietest in stealth | REUSE body colour | VS |
| Padded gambeson | Danish and Saxon | fyrd and raider standard | PRIM layer | VS |
| Mail shirt | Danish and Saxon trim | noisy; what you wear changes bluffs (combat 1.12), so the two trims must read differently | PRIM grey layer with GEN ring pattern | VS |
| Long mail | Danish and Saxon | thegn and jarl armour | PRIM | A1 |
| Lord's mail (`lords_mail`) | unique | Act IV reward | PRIM gold trim | L4 |
| Open-faced helmet | Danish, Saxon spangenhelm | +10% protection | PRIM | VS |
| Spectacle helmet | 1 | prevents head-blow wounds; narrows the view | PRIM | A1 |
| Cloaks and mantles | wolf-pelt mantle (hero), fur cloak (Warmth ×0.5), bearskin (Army), Saxon court cloak, plain wool cloak, sea cloak | 6 | PRIM boxes; cloth later | VS |
| Worn trinkets | Thor's hammer, wooden cross (neck); the other trinkets show only in the UI | 2 | PRIM | VS |

**Count:** 9 armour sets (with cultural trims), 3 helmets, 6 cloaks, 2 worn trinkets.

---
## 8. Animations

### 8.1 Rig, controller and sources

| Item | Rule (unity-technical-design 5.1, 5.3, 9.7) |
|---|---|
| Rig | one Humanoid skeleton for every human; four animal rigs (section 4) |
| Controller | `AC_Humanoid` with layers: base locomotion (blend tree), upper-body actions (shield raise, torch, carry), full-body actions (attacks, hit reactions, interactions), additive breathing and wounds; per-weapon and per-character `AnimatorOverrideController`s from `AnimationSetDef` |
| Root motion | **off** for locomotion (in-place clips; the controller moves the character at the budget's exact speeds), **on** for attacks and finishers (clamped by a sweep) |
| Timing | attack windup, active and recovery are normalized clip times in `AttackDef`, so a final clip only needs its asset re-timed |
| IK | Animation Rigging for head look-at, hand IK (shield, punt pole, oar, reins, ladder) and carry poses |
| Placeholder sources (in order: unity-technical-design 9.7) | 1. **FREE CC0 libraries** that download without an account (for example the Quaternius Universal Animation Library), fetched by `Tools/anim-import/fetch`: in-place locomotion, sword and shield, axe, spear, bow, deaths, hit reactions, interactions, talking gestures; 2. **GEN** keyed poses and short clips authored in the Animation window for rare actions, procedural lip-flap and IK; 3. **FREE Mixamo** clips only for the gap list left after 1 and 2, **downloaded by the user** with their own Adobe login (production-roadmap M1: about 80 clips, 5–8 h); **REUSE** retargeted adult clips for the teen |
| Raw files | raw downloaded FBX files stay **outside the repository** (`%USERPROFILE%\WolfAnimRaw\` or a private LFS remote); only processed `.anim` clips and prefabs are committed, and only where the licence allows; Mixamo-derived files never go into a public repository (OQ2) |
| Import profiles | `Humanoid_InPlace` (locomotion, root motion off), `Humanoid_Attack` (root motion on), **`Generic_Horse`** (Generic rig with its own Avatar; humanoid retargeting cannot drive a horse; the horse is spline-driven), `Generic_Animal` (wolf, boar, hound, birds) |
| Final | motion capture for humans (body), hand-keyed animals and facial; cinematic performance capture for cutscenes; bespoke boss sets |

### 8.2 Locomotion and traversal (humans)

| Set | Clips | Count | Placeholder | Priority |
|---|---|---|---|---|
| Adult player locomotion | idle ×3 (relaxed, combat-ready, cold shiver); walk, jog, sprint with starts and stops; turn in place 90° and 180° both ways; 8-way strafe at walk and jog (lock-on); crouch idle and 8-way crouch walk; vault (low wall, fence); climb (1 m, 2 m ledge; ladder up, down, top-out); squeeze (enter, loop, exit); wade and shallow swim; ledge drop; fall and land (soft, hard) | 58 | FREE | VS |
| Adult additive and state layers | limp (lame leg), lowered shield arm (broken shield arm), breathing, poisoned stagger walk (Ch 7), drunk sway (Horn and Hold), chained walk (Ch 6), carry (child or sack) idle and walk | 8 | GEN additive layers | VS (limp, breathing), L2 (poison, chains, drunk) |
| Child Aldric | idle, walk, run, crouch idle and walk, hide enter and exit (under the table, behind barrels, in a hayloft or kennel), peek left and right, small climb, "caught" (picked up by an adult: pair clip), carried (pair), holding Hwita still (struggle loop and calm) | 22 | FREE (child proportions need cleanup) + GEN pair poses | VS |
| Teen Ulfr | retargeted adult set; training stance and practice swings with the wooden sword | 2 new | REUSE | VS |
| NPC locomotion | shared humanoid set; old and stooped walk set; female walk set; child NPC set; lantern patrol walk; panic run; feast and crowd idles | 28 | FREE | VS |

### 8.3 Riding, boats, ice and ships

| Set | Clips | Count | Placeholder | Priority |
|---|---|---|---|---|
| Rider | mount and dismount left and right; walk, trot, canter, gallop poses; rear stop; horse call (whistle); mounted talk idle | 11 | FREE + GEN poses | VS (Ch 1 arrival on Kolfaxi) |
| Horse | idle ×2, walk, trot, canter, gallop, turn, rear stop, startle, graze, arrive at the call | 11 | FREE CC0 horse clips or a procedural gait, imported with the **`Generic_Horse`** profile (Generic rig, never Humanoid); the horse moves on a spline, so clips are in place | VS |
| Punt | pole stroke, idle, steer; step on and off; companion poling | 5 | GEN with hand IK on the pole | L3 |
| Skates | push, glide, stop, turn, fall over (Wynstan falls twice in Ch 12); skates on and off | 7 | GEN | L3 |
| Ice | fall through, cling to the edge, haul out (a 4 s hold) | 3 | GEN | L3 |
| Ship | row on the drum beat (stroke, idle, ship oars), steering oar, deck-sway balance (additive) | 6 | GEN with IK on the oar | A1 |

### 8.4 Combat (the player and humans)

One set per weapon type (combat-and-skills 1.6), on the shared action states of
unity-technical-design 5.3 (`Windup`, `Active`, `Recovery`, `Blocking`, `Parrying`, `Riposte`,
`Dodging`, `Staggered`, `Winded`, `KnockedDown`, `Dead`).

| Set | Clips | Count | Placeholder | Priority |
|---|---|---|---|---|
| Sword and shield | 3-hit light combo, charged heavy (windup, release), block idle and block hits (light, heavy), parry, riposte ×2, shield bash, kick, guard-break, combat idle and strafe overrides, draw and sheathe | 30 | FREE | VS |
| Bearded axe and shield | as sword, plus **hook** (pull the shield down) and the hook follow-up | 30 | FREE + GEN hook | VS |
| Dane axe (two hands) | 3-hit light, heavy, **cleave** (2 targets), hook, two-handed guard, parry, riposte, "Shield!" call to the second (holmgang), draw and sheathe | 26 | FREE | VS |
| Spear and shield | thrusts (high, low), heavy lunge, keep-away jab, block and parry | 24 | FREE | A1 |
| Spear two-handed | thrust combo, sweep, heavy, parry | 18 | FREE | A1 |
| Seax and unarmed | fast stabs, off-hand combo, fists (Ch 2 scuffle, brawls), headbutt | 18 | FREE | A1 |
| Bow | nock, draw, hold (aim up, mid, down), release, quiver reach, crouched aim | 10 | FREE | A1 |
| Throwing | throwing axe and javelin: aim and throw, pick up | 4 | FREE | A1 |
| Shared reactions | dodge-step (4 directions); hit reactions (front, back, left, right × light, heavy); stagger ×2; winded ×2; knockdown and get-up ×3; deaths ×4 (by direction and weapon); shield swap (2 s); shield break; bandage (3 s); yield (hold "lower weapon"); surrender kneel; riposte victim ×3 | 36 | FREE | VS |
| Finishers | lethal finishers ×3; stealth seax takedown ×2; non-lethal choke ×2; Blood-Eagle Strike; Ch 4 headbutt finisher (Grim); non-lethal beat-down (Ch 5 looters) ×2 | 11 | FREE + GEN pair poses | VS (2), A1 (rest) |
| Valour abilities | Wolf's Howl, Hold Fast, Berserkergang (enter), Saint's Shield, plus about 6 more from the skill trees (combat 3.3–3.5) | 10 | GEN short poses with VFX | A1 |

**Combat subtotal:** 217 clips.

### 8.5 Enemy-specific, companion and boss sets

| Set | Clips | Count | Priority |
|---|---|---|---|
| Enemy behaviour | circling "waiting for a token" body language ×4; taunts ×4; flee ×2; surrender ×2; archer volley ×3; sling ×2; throw from the crowd ×2 (raise arm, throw); godi chant ×2; relic priest buff ×2; berserker charge ×3; fen outlaw mud throw and trap ×3; skater charge ×3; hirdman hook ×2; unblockable held pose with a foot stamp ×2; grab ×2; generic heavy telegraph ×2 | 41 | VS (circle, taunt, flee: 10), A1–L3 (rest) |
| Companion orders | point (Attack my target), hold, fall back; help-up (Asgeir drags Kolbeinn up, Ch 2) | 5 | A1 |
| Bjarki | shield-shove, two 3-hit combos, overcommit recovery (the 1.2 s tell), wild overhead swings, taunt, yield, death | 10 | VS |
| Grim | hook, kick, broken-nose reaction, bearded-axe overrides | 6 | A1 |
| Waldric the Frank | phase 1 sword and kite shield (parry ~70%, riposte, overhead), shield break, the marshal's pause (drink), phase 2 two-handed long sword reach set ×6, tired, yield | 14 | L2 |
| Thrand | vanish into fog, strike from behind, chant, berserk charge, talked-down kneel, recruited idle | 8 | L3 |
| Thorkel Long-Arm | long-reach sweeps and thrusts | 8 | L3 |
| Eydis (enemy and **playable**) | enemy champion set ×12; playable set: the spear and shield set plus 8 unique moves (her feints, Shield-Breaker, her ability) | 20 | L3 |
| Hrolf | phase 1: hook, trestle kick (sends a bench), shield charge; phase 2: throw the shield away, cleave through a pillar, hurl a burning bench, two-handed set; phase 3: berserk enter, three-swing chain, winded kneel (4 s), grab (Berserker and up), fall against the high table, death; the Eydis final-blow pair | 24 | L4 |
| Osric (standoff) | knife-at-throat hostage idle (pair with Leofrun), gaze to 3 targets, press the knife, cut, shove Leofrun and run, stamped foot (Leofrun twists free), confession kneel, fate poses | 12 | L4 |

**Subtotal:** 148 clips.

### 8.6 Holmgang, wrestling and brawls

| Set | Clips | Count | Priority |
|---|---|---|---|
| Holmgang | the second hands over a shield (pair, 2 s), step back for the exchange, edge-warning stumble, Thorvald hallows the cloak (cutscene, 8.12) | 4 | VS |
| Glima wrestling | ready stance, grip, break grip, trip, throw, fall, get up, fall into the river (Ch 3 jetty); used again for Big Sigewulf (C1) and Solvi's bare-handed bout (SQ3) | 10 | A1 |
| Brawls | Geir's grapple (pair ×3), drunken water-gate brawl extras (Ch 4 distraction) ×2 | 5 | A1 |

**Subtotal:** 19 clips.

### 8.7 Shield-wall, battle and siege

| Set | Clips | Count | Priority |
|---|---|---|---|
| Player in the wall | brace, heave (on the beat), stab high, stab low, hook, lock shields (overhead roof), step back, shuffle one slot left or right, Hold! command, Lock Shields and Heave Together command gestures, the one-use Shout (Ch 5 P5), brace-and-smother a fire-pot, take an arrow, fall in the line, pushed back ×2 | 18 | VS (training wall: brace, heave, stab: 6), A1 (rest) |
| Neighbours | canned brace, heave and stab loops (unity-technical-design 9.7), die in line ×2, fill a gap | 6 | VS |
| Crowd motion modes (Shader Graph presets, not clips; counted as 6 work items so the totals stay comparable) | soldier: idle sway, advance, clash; civilian: idle, cheer, flee | 6 | A1 |
| Siege | carry the ram (walk), swing the ram, climb a ladder, top-out, push a ladder off, kick a defender's ladder, wind the gate winch, roll a barrel (defender) | 8 | L4 |
| Battle extras | banner carry, horn blow, rout run, rally gesture | 4 | A1 |

**Subtotal:** 42 clips.

### 8.8 Stealth

| Set | Clips | Count | Priority |
|---|---|---|---|
| Player (adult) | hide spot enter, idle and exit for 4 spot types (barrel, hay, behind a hanging, under a bench); peek around a corner left and right; listen lean (listen zones); pickpocket ×2 (Geir's belt; reused by the Pax); tail blending idles among drinkers ×3; hypocaust crawl (enter, loop, exit) | 21 | A1 (VS covers the child set in 8.2) |
| Escort | Cenwulf follows the stance; halt in cover; cough; drink from the water skin | 4 | A1 |
| Guards | look around ×2, investigate ×2, search ×2, alert shout and point ×2, drink at the door, lean on the pen fence, sleep, warm hands at a brazier, track footprints in snow (stooping) | 13 | VS (look, investigate, alert: 6), A1–L3 (rest) |

**Subtotal:** 38 clips.

### 8.9 Interactions and work loops

| Set | Clips | Count | Priority |
|---|---|---|---|
| Everyday | sit on a bench and stand; eat; drink (cup, horn); sleep in a bed and rest; warm hands at a fire; pick up (low, mid, high); give and receive an item; carry a child or a sack (in 8.2) | 13 | VS |
| Doors and objects | open a door (push, pull); open the heavy hall door; open a chest; lift a gate bar (the postern) | 5 | VS |
| Reading and writing | examine a held object ×2; read a letter or tablet ×2; write with a stylus (Wynstan) | 5 | VS (examine), A1 (rest) |
| Faith | kneel and pray; cross oneself; kiss the hammer; the blót gesture; baptism (pair, Ch 6) | 5 | VS (3), L2 (baptism) |
| Oaths and ceremony | oath with a hand on a sword; toast raise; embrace (pair: the Pax, reunions); bow; kneel before a lord | 5 | VS |
| Tools and tasks | light a fire with the fire-kit; cut ice with the ice-axe; set a snare or trick (ambush planning) ×2; check an eel trap; throw a fowling net; carve a rune-stone (D3); herd sheep (gesture and whistle); push a cart; ring a bell | 10 | L3 (fire, ice, snare, eel, net), L4 (carve, herd), A1 (cart, bell) |
| Mini-game actions | throw a knife; skim a stone; move a tafl piece; cast and pick rune staves ×2; drink in Horn and Hold (lift, sway, finish) ×3 | 9 | VS (knife, staves), A1 (skim, tafl), L2 (horn) |
| NPC work loops (20–40 s, world-and-hubs 3.7) | forge hammer, grinding wheel, loom, quern, chop wood, mend nets, punt-pole idle, eel trap, spear drill (pair), sweep, carry sacks, stir a cauldron, dig, fletch arrows, carve, monks praying and singing, scribe writing, merchant haggling, guard leaning, children playing chase, harp playing (skald), feasting ×3, dancing at Yule ×2, mourning ×2 | 30 | VS (8: forge, loom, quern, chop, carry, feasting ×3), A1–L4 (rest) |

**Subtotal:** 82 clips.

### 8.10 Dialogue and faces

| Set | Clips | Count | Placeholder | Priority |
|---|---|---|---|---|
| Talking gestures | 24 adult gestures (neutral, emphatic, dismissive, plead, point, shrug, arms crossed, hand on heart, nod, head shake, laugh, anger, sorrow, whisper lean, toast, bow, beckon, counting, threaten, comfort, shove away, turn away, look down, listen), 8 female-specific, 6 child | 38 | FREE | VS |
| Conversation stances | standing ×3, seated ×2, mounted ×1 | 6 | FREE | VS |
| Faces | lip-flap additive (placeholder); 8 moods (neutral, smile, angry, sad, afraid, sly, pain, surprised) | 9 | GEN | VS |
| Inner voice | no lip movement for voiced "think" lines (act1 2.3), so no clips | 0 | — | — |

**Subtotal:** 53 clips.

### 8.11 Animals

| Animal | Clips | Count | Priority |
|---|---|---|---|
| Wolf | idle, walk, trot, run, circle, lunge, bite, howl, hit, death, flee, eat, sniff, den lie | 14 | A1 |
| Boar (and the giant Boar of Hagwood) | idle, walk, run, charge, gore, stun, rage, hit, death, root; pig idle and run | 12 | A1 |
| War hound and dogs | scent-sniff, track, bark, lunge knockdown, bite, scared off by a bash (yelp), death; Hwita: lie, wag, run, struggle when held | 12 | VS (Hwita, kennel barks), L4 (war hound) |
| Deer | idle, graze, walk, run, startle, death | 6 | A1 |
| Sheep, goats, cattle, oxen | idle, graze, walk, run (flock flee), lie; ox pulling a wain | 14 | A1 |
| Poultry and birds | peck, walk, flap; flock take-off, glide, land (procedural for crowds of birds); heron stalk; swans swim | 10 | VS |
| Eels and fish | procedural wiggle | 0 (GEN) | L3 |

**Subtotal:** 68 clips (horse clips are in 8.3).

### 8.12 Cutscene-specific animation

**134 cutscene Timelines** are named in the mission documents (Prologue and Act I 36, Act II 25,
Act III 17, Act IV and the Epilogue 49, side content 7), plus **12 Haldwick memory Timelines**
(`MemoryDef`, unity-technical-design 4.1) and the saga-montage tableaux.

| Item | Estimate and assumptions | Placeholder | Final |
|---|---|---|---|
| Cinematic body animation | **about 165 min across all branches.** Assumptions: 122 Timelines at about 60 s (the mission documents' standard length) = 122 min; 6 ending cinematics at about 300 s (`cs_epi_<ending>`, act4 8.1) = 30 min; about 6 longer cutscenes (`cs_ch13_victory` 180 s, `cs_ch15_hall_fire` 90 s, `cs_ch15_postern` 90 s and others) add about 7 min; 12 memory Timelines at about 30 s = 6 min. One average path sees about 93 min of cutscenes (the budget's critical-path K minutes) | GEN posed capsules and simple Timeline animation tracks reusing the library (unity-technical-design 9.7); the prototype's 739 shots arrive as shot lists in each `CutsceneDef` stub | performance capture replaces tracks inside the same Timeline assets |
| Key bespoke performances (examples) | the scar (Cenwulf cuts Aldric's palm, `cs_pro_scar`); Aldric carried through the postern; the toast and the hammer (`cs_ch01_toast`); Thorvald hallows the cloak; Ulfr's head turning at the Ashby betrayal; the three baptisms; the poisoned cup; the Witan horns and the judgment of God; the three fires and three rescues (Ch 10); the Swanholm confession and its four outcomes; the Whitestone victory; the Ch 15 postern (the mirror of the Prologue's); the burning hall; Hrolf falls; Osric's six fates; the dawn and the answer; the six ending cinematics | | about 60 hero performances inside the 165 min |
| Saga montage and fate cards | posed tableaux under a parchment overlay (act4 12) | GEN posed capsules | final characters posed; rendered to stills or played live |

### 8.13 Animation totals

| Set | Clips |
|---|---|
| 8.2 Locomotion and traversal (humans) | 118 |
| 8.3 Riding, boats, ice, ships | 43 |
| 8.4 Combat | 217 |
| 8.5 Enemy, companion and boss | 148 |
| 8.6 Holmgang, wrestling, brawls | 19 |
| 8.7 Shield-wall, battle, siege | 42 |
| 8.8 Stealth | 38 |
| 8.9 Interactions and work loops | 82 |
| 8.10 Dialogue and faces | 53 |
| 8.11 Animals | 68 |
| **Total gameplay clips** | **828** |
| 8.12 Cutscenes | 146 Timelines (134 cutscenes + 12 memories), about 165 min |

Of the 828 clips, about **300 are needed for the vertical slice** (child set, adult locomotion,
sword, bearded axe and Dane axe sets, shared reactions, Bjarki, training wall, child stealth guards,
core interactions, dialogue gestures, Hwita, Kolfaxi). FREE libraries are expected to cover about
60% of gameplay clips in placeholder form; the rest are GEN poses. For the slice that is about 180
FREE clips: *assumption:* CC0 libraries cover about 100 of them (locomotion, sword, axe, deaths and
reactions are well covered), and the **gap list of about 80 comes from Mixamo, downloaded by the
user** (production-roadmap M1, 5–8 h at 4–6 minutes a clip).

---

## 9. VFX, decals and screen effects

Particle systems first; VFX Graph only where a particle system cannot do it (unity-technical-design
9.6). Every flickering effect obeys the *reduce flicker* setting (caps flicker frequency and
amplitude: unity-technical-design 5.17). Fire particles are capped per camera frustum.

### 9.1 Fire and smoke

| Effect | Where | Placeholder | Priority |
|---|---|---|---|
| Torch, candle, rushlight, lantern | everywhere | GEN particles + flicker light | VS |
| Hearth, brazier, campfire, cook-fire | halls, camps | GEN | VS |
| Bonfire (Yule; Midsummer fire baskets; truce fire on Swanholm; beacon on Gallow Law) | Ch 1, Ch 12, Ch 15, D2 | GEN | VS |
| Building fire, small and large; roof fire; burning thatch falling (Ch 2 every 20–30 s) | Prologue, Ch 2, Ch 5, Ch 10 | GEN | VS |
| Burning hall, 4 stages (`HallFireController.Stage0–3`), falling burning beams with embers and a creak telegraph (2 s), fire lines on the floor after a pillar falls | Prologue escape, Ch 15–16 | GEN; VFX Graph optional at M5 | VS (Prologue fire), L4 (finale) |
| Fire-pot trail and splash, fire-arrows, burning sail, reed-fire | siege, sea route, Act III ambush | GEN | L3/L4 |
| Smoke: chimney and smoke-hole wisps, smoke columns from burning farms and the hall, interior smoke haze, the fade of a burned-out fire | everywhere | GEN | VS |
| Forge sparks, grinding sparks | smithies | GEN | VS |

### 9.2 Weather, water and ice

| Effect | Where | Placeholder | Priority |
|---|---|---|---|
| Snowfall, blizzard, snow off eaves | Yule, Act III, Christmas | GEN | VS |
| Rain, rain on water, drips | spring, Pictish fort, sea-cave | GEN | A1 |
| Fog and mist cards (with scene fog by `FenFogZone`) | deep fens, sea, dawns | GEN | A1 |
| Breath steam (thickens with low Warmth) | winter scenes | GEN | VS |
| Water: splashes, footsteps in shallow water, surf foam, wake for ships and punts, ripples, waterfall on the beck | coasts, rivers, fens | GEN | VS |
| Ice: crack spread, thin ice "singing" frost puffs, break into a hole, water surge, haul-out drips | Act III | GEN + decals | L3 |
| Tide (sea-cave water volume, one float driven by `TideClock`) | Ch 15 sea-cave | GEN | L4 |
| Dust, falling leaves, ash fall, embers on the wind, floating motes in shafts of light | ambient | GEN | VS |

### 9.3 Combat

| Effect | Placeholder | Priority |
|---|---|---|
| Blood hits (light, heavy), blood spray on a finisher (a gore setting is proposed: open question 7) | GEN | VS |
| Metal sparks on parries and mail hits; perfect-parry flash; riposte glint | GEN | VS |
| Wood splinters on shield hits; shield crack and shatter burst | GEN | VS |
| Dust puffs on knockdowns, falls and stamps | GEN | VS |
| Telegraphs: heavy-attack edge glint; **unblockable red-orange weapon glow plus a ground ring** (shape for colour-blind players); throw-from-crowd marker | GEN | VS |
| Arrow trails (subtle), fire-arrow trail, thrown-axe spin blur | GEN | A1 |
| Mud thrown to blind (fen outlaw) | GEN | L3 |
| Valour ability accents (Wolf's Howl shock-ring of dust, Hold Fast, Saint's Shield, Berserkergang): no supernatural light; dust, breath and screen accents | GEN | A1 |
| Murder-hole dust telegraph (1.5 s) and stone impact | GEN | L4 |

### 9.4 Decals (URP Decal Projectors)

blood pools and splatter (3), scorch marks (2), ice cracks (3 stages), footprints and tracks in snow
(player, guard, sledge ruts), mud splash, ash, soot on walls, wet patches, Hwita's paw-prints (the
Prologue tracks), faction shield paints (6, 6.5), hatch pattern for thin ice, cloak fringe on the
holmgang cloak. **Count: about 24.**

### 9.5 Post-processing profiles and screen effects

| Asset | Use | Count | Priority |
|---|---|---|---|
| Global Volume profiles per hub state and time slot | one per hub state × slot, plus missions | about 30 | VS (4) |
| Local interior Volumes | halls, chapel, bathhouse, sea-cave, solar | about 10 | VS (hall) |
| Act IV night chain | `Vol_MidsummerDusk` → `Vol_Night` → `Vol_FireInterior` → `Vol_Dawn`, blended by Timeline weight tracks | 4 | L4 |
| Cold Volume (vignette + white balance, weight driven by Warmth) | Act III | 1 | L3 |
| Status effects | poisoned (vision vignette, dulled colour: Ch 7), head blow (blur, lock breaks), drunk sway (Horn and Hold), soaked, low health | 5 | VS (low health, head blow), L2 (poison, drunk), L3 (soaked) |
| Memory echo | desaturated overlay for Haldwick memories and the Ch 16 echoes | 1 | VS |
| Underwater (falling through the ice) | mixer snapshot plus a Volume | 1 | L3 |
| Menu blur, death screen, chapter card, fate cards (parchment overlay) | UI-adjacent | 4 | VS |

### 9.6 VFX totals

| Group | Effects |
|---|---|
| Fire and smoke (counting each listed effect: torch, candle, lantern, hearth, brazier, campfire, bonfire, beacon, building fires, falling thatch, the 4-stage hall system, beams, fire lines, fire-pot, fire-arrow, sail, reed-fire, 4 smokes, 2 sparks) | 24 |
| Weather, water, ice, ambient | 26 |
| Combat | 22 |
| Decals | 24 |
| Volume profiles and screen effects | 56 |
| **Total** | **152** (96 particle or decal effects, 56 profiles) |

---
## 10. Audio

Mixer layout (unity-technical-design 5.14): `Master` → `Music` (`MusicVol`), `SFX` (`SFXVol`) with
`Combat`, `Foley` and `Ambience` (`AmbVol`), `VO` (`VOVol`, side-chain source for ducking), `UI`
(`UIVol`). Snapshots: `Default`, `Dialogue`, `Menu`, `Underwater`, `Stealth`, `Loading`. Ducking
uses side-chain compression, never the slider parameters (`game-audio` floor). Proposed id
prefixes: `mus_`, `amb_`, `sfx_`, `vo_` (section 14).

### 10.1 Music

The `MusicDirector` plays **stems** per game mode and area (explore, tension, stealth layers by
alert level, combat, duel, boss, shield-wall drums on the `BeatClock`, cutscene). Placeholders must
use the **final stem layout** from day one so the director and the beat clock work (unity-technical-design
9.8).

**Themes (leitmotifs).** Ten themes are written first and quoted in every cue: *Two Bloods* (main
theme), *Haldwick* (the boar; the hall), *the Grey Wolf* (Sigtrygg and the Kin), *Eydis*, *Hrolf*,
*Osric* (warm in public, still in private), *Leofrun* (the wolf-queen game), *Wynstan* (chant
fragments), *Wessex* (Eadric's court), *the Fens* (the Folk).

| Cue group | Cues | Composed minutes (assumption) | Placeholder | Priority |
|---|---|---|---|---|
| Area sets (4 stems each: explore, tension, combat or a percussion layer, stealth layer) | 24 sets: (1) Haldwick 867 feast, (2) Haldwick 867 night, stealth and fire, (3) steading 871/875 training, (4) steading Yule, (5) steading spring, (6) sea voyage (rowing drum, oar-song bed), (7) St Cuthred's raid, (8) steading night stealth (Ch 3), (9) Jorvik town, (10) Jorvik Thing camp and the night ruins, (11) Ashby march and ford, (12) Hagwood, Wealdham and the wilds, (13) the Pictish fort flashback, (14) Cyneburh court, (15) Cyneburh intrigue (investigation, tailing), (16) Cyneburh Christmas and Twelfth Night burning, (17) the Wessex countryside (road, Brueford, Selwood, Thornford, the downs), (18) the Fens frozen, (19) the Fens thaw, (20) Fen guerrilla (ambush, hit-and-fade), (21) Whitestone, (22) the Northumbria road, (23) Haldwick 884 siege night, (24) the burning hall | 24 × about 5 min (explore 2.5 + tension 1.5 + combat 1, where a set has combat) = **120 min**; 96 stem files | GEN: the prototype's 6 synthesized drones (`title`, `sorrow`, `tension`, `battle`, `ritual`, `feast`: `game/js/audio`) re-rendered as stems; FREE CC0 library tracks cut into the stem layout | VS: 1–4; A1: 5–13; later: 14–24 |
| Duel and boss cues | 10: Bjarki's holmgang, Grim, the Pict chief, the Boar of Hagwood, the wolf hunts, Waldric (2 phases), the champion duel (Bjarki, Thorkel or Eydis), Thrand in the fog (chant-driven), the Eydis duel (Ch 15), Hrolf (3 phases) | 10 × about 3.5 min = **35 min** | FREE | VS: holmgang; A1: 4; later: 5 |
| Shield-wall drum kit | 3 tempos × 4 intensity stems, locked to the `BeatClock` (Heave on the beat) | **8 min** (12 stems × ~40 s loops) | GEN synthesized drums | VS |
| Diegetic music (sung or played in the world) | 14: Godric the Scop's song (Prologue feast; Ch 16 memory echo), Hallbjorn's saga (Ch 1; A2; the true and the bigger versions in the Jarl epilogue), Yule songs ×2, the oar-song, the monks' office (Ch 2, the Cyneburh minster), the Christmas Mass and the Pax (Ch 9), a Danish drinking song (Horn and Hold), Leofrun's wolf-queen call, the fen campfire song, the Act IV campfire song (`cs_ch14_campfire_song`) and the D1 night-song, Thing horn calls | 14 × about 1.5 min = **21 min** | FREE public-domain melodies recorded simply, or GEN hummed TTS placeholders | VS: 3 (Godric, Hallbjorn, Yule); A1: 3; later: 8 |
| Cutscene scoring | 134 cutscenes + 12 memories ≈ 165 min of picture (8.12); about half is scored to picture, the rest uses area stems or ambience only | **about 80 min** | temp from area stems and themes | VS: 7 min; A1: 11 min; later: 62 min |
| Title, credits | title loop; credits suite (2 min over the ending's last image, act4 8.9) | **7 min** | FREE | VS (title) |
| Stingers | about 50: discovery, Oath-Token, faction tier up and down, Name meter shift, key and major choice made, checkpoint, quest start and complete, chapter card, death, the seven twist reveals, detection (3), boss phase changes | about 50 × 8 s ≈ **7 min** | GEN synthesized (the `game-audio` milestone-sting recipe, palette of the themes) | VS: 20 |
| **Total** | 10 themes, 24 area sets, 10 boss cues, 1 drum kit, 14 diegetic pieces, ~80 min of cutscene score, 2 frontend cues, ~50 stingers | **about 278 min (4.6 h)** of composed music | | VS ≈ 49 min, A1 ≈ 76 min, later ≈ 153 min |

**Why this much, and the lean option.** The typical playthrough is about 757 minutes and the
completionist 900–941 (playtime-budget). 278 composed minutes is about one composed minute per 3.2–3.4
minutes of completionist play, so loops are not over-exposed. If the budget is tight, merging the season sets
(5 into 4, 19 into 18, 16 into 14) and scoring only the 40 most important cutscenes brings it to
about **180 min**; nothing in the design breaks, because every cue is a stem in a set the
`MusicDirector` already handles.

### 10.2 Ambience

The `AmbienceDirector` plays beds per `AmbienceDef` (hub state and time slot) plus point emitters
(unity-technical-design 5.14). The prototype's ambient names (`wind`, `sea`, `fire`, `night`,
`crowd`, `battle`) map onto the beds below.

| Type | List | Count | Placeholder | Priority |
|---|---|---|---|---|
| Exterior beds | Haldwick 867 yard (night wind, sea below), burning Haldwick; steading spring, Yule night, Yule day, spring rain; frozen river at dawn (holmgang); the grove at night; the 875 farmstead (summer fields, river); open sea day and night; St Cuthred's beach, cloister, burning; Jorvik town winter and spring, market, Thing camp, night ruins; Hagwood; Wealdham; the cliffs; the Pictish fort in rain; Ashby road; the ford battle; Cyneburh summer, autumn, Christmas, burning; Somerset road; Brueford river; Selwood deep forest; Thornford; the downs; Fens frozen day and night; Fens thaw; the deep fens in fog; Hartsey camp; Stowmere market; the Danish winter camp; Swanholm; Whitestone battle; the road by day, dusk and the eve; the camp on the moor; Frisa-wic; the Wear-mouth ferry; the Tees crossing; Haldwick 884 night siege; the harbour; dawn after the fire; 6 epilogue vignettes | 54 | GEN low-passed noise beds (the `game-audio` recipe) layered with FREE CC0 field recordings | VS: 9 |
| Interior beds | longhall, Saxon hall, chapel, bathhouse vault, sea-cave with the tide, solar, tent, hut | 8 | as above | VS: 2 |
| Point emitters | forge, grinding wheel, river, beck, waterfall, sea on rocks, surf, gulls, rooks and ravens, reeds in the wind, hearth fire, bonfire, torches, braziers, loom, quern, pens (sheep, goats, pigs), stable horses, kennel dogs, chickens, crowd murmur, the minster bell tower (rings the hours), the monks' chant, the water-gate tavern, the tannery, the mill wheel, ice groan, eel trap splashes, heron, Thordis's bone wind-chimes, ship creak, sail flap and rigging, rain on thatch, cave drips, the drowning bell, the beacon fire, cart wheels, owls at night, frogs (thaw), summer insects, clifftop wind, blacksmith quench, children playing, a harp | 45 | FREE CC0 | VS: 15 |

**Count:** 62 beds, 45 emitter types.

### 10.3 Sound effects

| Category | Events (what the game triggers) | Events | Files (× variations) | Placeholder | Priority |
|---|---|---|---|---|---|
| Footsteps and movement foley | 14 surfaces (dirt, grass, mud, fresh snow, packed snow, ice, thin ice, wood floor, wooden deck, stone, gravel and shingle, shallow water, straw and rushes, reeds) × walk, run, crouch, land; boots and the child's soft shoes; cloth layers for wool, gambeson and **mail** (mail is louder in stealth) | 70 | ~600 | FREE CC0; `AudioRandomContainer` for variation | VS |
| Combat | swings per weapon (sword, bearded axe, Dane axe, spear, seax, club and tools, long sword, fists, wooden sword) light and heavy; impacts on flesh, mail, gambeson, wooden shield, iron rim, hide shield; parry, perfect parry ring, riposte; bash, kick, hook (shield pulled down); shield crack (3 stages) and shatter; body falls by surface; draw and sheathe per weapon; bow draw, release, arrow flight, arrow impacts (wood, flesh, shield, ground, water); throwing axe spin and impact; javelin; sling; fire-arrow; Valour abilities (Wolf's Howl and others); bandage; telegraph cues (breath, grunt, edge glint, war cry plus a drum hit, hiss, whistle); hit-stop accent | 110 | ~700 | FREE CC0 + GEN layers | VS (70), A1 (rest) |
| Voice efforts (non-dialogue) | 16 voice sets (hero ×3 ages, Saxon man, Saxon woman, Dane man, Dane woman, old man, child, monk, Frank, Pict, berserker, boss ×3) × effort, light hurt, heavy hurt, death, exertion, breath, shout, laugh | 128 | ~510 | GEN TTS vocalizations or FREE CC0 grunts | VS (6 sets) |
| Shield-wall, battle and siege | the drum beat, heave shout, Lock Shields clatter, brace impact, arrow volley whoosh and rain of hits, mass clash bed, horn calls (Danish, Saxon, Arnbjorn's horn, Sigtrygg's horn), banner flap, crowd cheer scaled by troop count, morale break, rout; ram swing, impact and gate crack; fire-pot hiss and shatter; murder-hole stone drop; ladder thud and push-off; barrels rolling down the sea stair; gate windlass and the harbour grille | 45 | ~200 | FREE CC0 + GEN drums | VS (10: training wall) |
| Stealth | Suspicious, Searching and Alert cues; tracking cue; takedown lethal and non-lethal; pickpocket; listen-zone pause cue; dog sniff and bark at noise; lantern creak; quiet door; hiding foley (hay, cloth); snow crunch for tracks | 20 | ~90 | GEN cues + FREE foley | VS (child stealth: 10) |
| Traversal and vehicles | horse hooves by surface and gait, snorts, whinny, tack jingle, mount; punt pole stroke and water; skates glide, push, stop; ice groan (pitch follows overload), ice singing, crack, break, splash, haul-out; ship creak, oars on the drum beat, sail, wave slap; cart, wain and sledge; climb, vault, squeeze; wading | 55 | ~300 | FREE CC0 | VS (horse, climb, vault: 15) |
| Environment and fire | fire small, large and roaring; ignite whoosh; beam crack and fall; collapse; thunder; wind gusts; rain; doors (wood, the heavy hall door, gates, the postern bar); chests; bells (the minster bell, the drowning bell); chains and collars; water drips; mill wheel | 45 | ~220 | FREE CC0 | VS (20) |
| Interactions and mini-games | pick up (cloth, metal, coin, parchment, wax tablet); page turn; stylus on wax; coin pouch; tafl pieces; knife-throw thud; stone skim (the stone "sings" on the ice); horn gulp and cough; glima grunts and falls; the Pax heartbeat (the prototype's `heartbeat`); rune staves clatter; seal press; eel trap; fowling net; chisel on stone; smith hammer | 40 | ~160 | FREE CC0 | VS (12) |
| Animals | wolves (howl, growl, attack, yelp), boar (squeal, charge, grunt), war hound, dogs (Hwita), sheep, goats, cattle and oxen, pigs, chickens, geese, ravens and crows, gulls, heron, swans, owl | 40 | ~160 | FREE CC0 | VS (dogs, chickens, ravens, gulls, horse: 12) |
| UI | move, confirm, back, error; choice appears, choice selected, timer tick, timer expired; faction up and down (per tier); Oath-Token gained; Name meter shift; item, quest start, update, complete; journal open and page; skill unlock; level up; save; checkpoint; the 5 toast kinds (up, down, info, item, oath); chapter card; death screen | 35 | ~60 | GEN (the `game-audio` click and blip recipes) | VS |
| **Total** | | **588** | **~3,000** | | VS ≈ 280 events |

### 10.4 Voice (VO)

| Item | Estimate and assumptions | Placeholder | Final | Priority |
|---|---|---|---|---|
| Spoken words on **one path** | about **22,950** (playtime-budget 1.3: D 116 min × 128 words + K 90 min × 90 words, after audit pass 2; walk-and-talk on top) = **about 153 min of VO at 150 wpm** | GEN offline TTS per line id: `Tools/tts/render` writes `Assets/_Wolf/Audio/VO_Generated/<locale>/<line id>.ogg`, a **build product that is gitignored and never committed** (cached by a hash of text, voice and settings; `.meta` GUIDs derived from the line id: unity-technical-design 5.14); missing VO falls back to reading time | actors record by line id; nothing else changes | — |
| Spoken words, **all branches** | **about 104,000 words ≈ 690 min recorded**. Assumptions: Prologue and Act I ≈ 21,000 (the prototype's 34,987 spoken words across all branches, minus "think" lines moved to the journal (25–32%), minus the act1 2.3 trims of 10–25%); Act II ≈ 16,700 and Act III ≈ 11,300 (Act IV's stated rate of ~133 all-branch words per critical minute, act4 12, × 125 and 85 critical minutes); Act IV and the Epilogue ≈ 14,000 (act4 12); side content ≈ 28,000 (152 D min × 128 + 32 K min × 90 + 78 E min × 50 walk-and-talk words, plus ~10% for branches); barks ≈ 13,000 (below) | GEN TTS | | VS ≈ 5,600 words; A1 ≈ 24,000; later ≈ 74,000 |
| Lines | about **8,000 lines** per locale (≈ 104,000 words at ~13 words a line, barks included) | | | |
| Barks | about **1,650 lines**: hub barks 30–60 per hub state (world-and-hubs 3.7) × 17 states ≈ 765; combat and stealth bark sets for 18 enemy classes in Norse and English ≈ 540; companions (Eydis, Wynstan, Asgeir, Kolbeinn, Beornoth, Cenwulf) ≈ 360 | GEN TTS | | VS ≈ 250 |
| Voice presets and cast | about **146 TTS presets** (130 named characters + 16 generic voice sets); final: about **45 actors** (the hero at three ages, the 12 other main-cast adults and children, the secondary cast with doubling) plus a pool of about 15 for the minor cast, generics and barks. The hooded man uses Osric's actor (bible 1.1) | GEN | | VS: 30 presets |
| Two Tongues | Norse and English lines are both voiced in-world; the language tag on screen keeps the meaning (unity-technical-design 5.7.4). Actors for Danish characters need convincing Old Norse delivery; a language coach is a production need | | | |
| Inner voice | voiced "think" lines only at turning points (at most 2 per scene), close-mic, no lip movement | | | |
| Narration | ending narrators (about 450 words per ending cinematic, act4 8.1), the chronicle reading (Hall), Hallbjorn's saga (Jarl) | | | L4 |
| Storage and import | *Assumption:* 690 min as mono 16-bit 44.1 kHz WAV ≈ 5.3 MB a minute ≈ **3.65 GB per full render**, which is why generated VO is not committed. In the build every VO clip is imported by `AudioImportRules` as **Streaming, Vorbis quality 0.5, mono, preload off** (≈ 0.4–0.6 MB a minute), so 690 min ≈ **280–410 MB** on disk and only the playing line in memory | | final VO becomes source and moves to LFS or a separate store (Track F) | — |

---

## 11. UI: screens, HUD, overlays, icons and cards

All UI is **UI Toolkit** (UXML layout, USS style, no inline styles, TextCore `FontAsset`s,
`[CreateProperty]` view-models), with one `PanelSettings` per layer (HUD, menus, world prompts) at
1920 × 1080 reference (unity-technical-design 5.15). The `craft-game-floors` rule applies from the
first build: **no default font, no grey default buttons**; a starter USS theme (parchment, iron,
ember) ships with M1.

### 11.1 Screens and menus

| Screen | Contents | Priority |
|---|---|---|
| Title | continue, load, new game, settings, credits, extras | VS |
| New game | difficulty (Skald, Warrior, Berserker, Valhalla) with descriptions; then the Prologue | VS |
| Load and save | slots with chapter, place, year, playtime, the shown name; the named save "Eve of Midsummer" (act4) | VS |
| Settings | graphics; audio (Music, SFX, Ambience, VO, UI); controls and full rebinding (keyboard, mouse, gamepad); accessibility (5.17: hold or toggle, hold-to-parry, parry and damage sliders, Heave assist, stealth assist, untimed choices, consequence hints, subtitles in 4 sizes and background opacity, dyslexia-friendly font, 3 colour-blind presets with patterns, camera shake 0–100%, reduce flicker, motion blur, FOV 50–80, mono audio, visual cues for sounds, signposting, auto-pole, auto-ride, Survival Full / Light / Off, crowd density, gore (proposal)); language | VS (core tabs), A1 (all accessibility options) |
| Credits | rolling credits | L4 |
| Extras | the saga map of endings seen (after a first finish); achievements | L4 |
| Pause | resume, journal, skills, inventory, settings, save (hubs) or reload checkpoint (missions), quit | VS |
| Journal | Quests; Characters (codex with rendered portraits and bios); Choices Made; Thoughts (the unvoiced "think" lines); Memories (12 Haldwick memories); Evidence (clue cards) | VS (quests, characters, choices, thoughts), A1 (memories), L2 (evidence) |
| Character and standing | the five factions with tier names and colours, the Name meter (Ulfr ◄──●──► Aldric), Oath-Tokens (0–5), bonds and trust, silver, level and XP, a stats page (Warmth numbers live here only) | VS |
| Skills | three trees (the Wolf, the Thegn, the Two-Tongued) × 3 branches × 3 tiers, 43 skills and 3 capstones with their faction and Name requirements | A1 |
| Inventory and equipment | weapon, shield, spare shield, armour, helmet, cloak, 2 trinket slots (faith effects shown by the baptism choice), throwables, bandages, consumables, key items, examine | VS (equipment and key items), A1 (full) |
| Maps | 5 hub maps (the Ouse lands, Jorvik, Cyneburh, the Fens, the Northumbria road), the riding and travel maps, the world map with the progression, discoveries and markers | VS (steading map), A1 (Jorvik, travel) |
| Shop, smith, healer, respec, godi, stash | buy and sell, Masterwork and armoury tiers by faction, wound treatment, respec cost (200 silver; free at Church Honoured) | A1 |
| Death screen | Retry (default), *Accept the outcome* in branching fights, and **"Let the saga end here"** after the final duel (bible C10) | VS (Retry, Accept), L4 (saga end) |
| Chapter card | act, title, subtitle, place, year (the prototype's `chapterCard`) | VS |
| Act summary | end-of-act summary (e.g. camp strength, the Sigtrygg outcome, ally events and the margin at the end of Act III) | A1 |
| Point-of-no-return warning | lists unfinished content before the Ch 14 map table and other points of no return | A1 |
| Travel cut and loading cover | a short card for travel cuts (≤ 20 s) and chapter loads | VS |
| Fate cards | the Epilogue's per-character fate cards over posed tableaux | L4 |
| Tutorial and hint cards | first-time prompts (holmgang rules, stealth, the shield-wall beat, the ice rule) | VS |

**Count:** 24 screens.

### 11.2 Dialogue and choice UI

subtitle bar with speaker name and **language tag** (Norse, English, Latin); choice list (number
shortcuts, locked and requirement-marked options, consequence hints: full, arrows or off); timer
ring for timed choices; back-log (last 100 lines); walk-and-talk subtitles that pause at sentence
breaks; the examine view (rotate an object, read its text). **Count: 6 elements.** Priority VS.

### 11.3 HUD elements

| Element | Priority |
|---|---|
| health, stamina, Valour; shield integrity (also shown on the shield model); wound icons; status icons (poisoned, soaked, chilled, frostbitten, drunk, winded) | VS (status icons A1–L3) |
| lock-on mark (soft and hard); off-screen attack marker (attacks from behind: an accessibility cue); bow crosshair; throwables and arrows count; bandage count | VS |
| stealth eye (hidden, Suspicious, Searching, Alert, plus "tracking" in snow); detection arrows; listen-zone indicator; tail distance band (8–25 m); escort "Halt" prompt | VS (eye), A1 (rest) |
| compass ribbon with objective and discovery markers; objective text and re-display on a button | VS |
| toasts (up, down, info, item, oath); checkpoint and save indicator | VS |
| interaction prompt (projected world-space, at most 8 at once); development name tags | VS |
| companion order wheel (Attack my target, Hold, Fall back) | A1 |
| boss health bar with phase marks | VS (Bjarki) |
| holmgang shields (3/3 each) and the cloak-edge warning | VS |
| Warmth frost rim and breath (no number) | L3 |

**Count:** 24 HUD elements. Every element can be hidden; Valhalla hides the HUD by default.

### 11.4 Mini-game and system overlays

| Overlay | Where | Priority |
|---|---|---|
| Rune casting (pick 3 of 9 staves and read them) | Ch 1, SQ2 | VS |
| Knife throwing (aim and release, 5 throws) | Ch 1, A5 | VS |
| Shield-wall HUD: Line Strength (stripes), Morale (dots), Push Bar, the beat ring on the shield rim, command wheel | Prologue training wall, Ashby, Brueford, Whitestone, Haldwick | VS |
| Investigation board (Wynstan's wax tablet: clue cards, deductions, the three proof slots in Ch 9, rebuttals) | Ch 3 board, Ch 7, Ch 9, SQ6, SQ12, SQ16 | A1 |
| Tafl board (9 × 9) | A3, B2 | A1 |
| Stone skimming | A5 | A1 |
| Glima wrestling (grip, trip, throw) | Ch 3, SQ3, C1 | A1 |
| Thing debate (four rounds, arguments found) | Ch 4 | A1 |
| Rowing beat | Ch 2 | A1 |
| Battle layer (enemy line, segments, ally events) | Ashby P5 timer, Whitestone | A1 |
| Horn and Hold (sway marker in a shrinking zone) | Ch 9, SQ8 | L2 |
| The Pax (three timing beats on the target's hand) | Ch 9 | L2 |
| Bargain translation (True, Kind, Hard) | Ch 8 | L2 |
| Witan favour (a row of thegns' heads who nod or look away) | Ch 9 | L2 |
| Race HUD (the downs race) | SQ8 | L2 |
| Punt stroke pulse; skate glide | Act III | L3 |
| Ambush planner diorama (trick slots, Mildgyth's reed map) | Ch 11, C2 | L3 |
| Camp board (the eight pegs on the war-board) | Act III | L3 |
| Parley speech duel (3 rounds, strong, fair and weak arguments, Arnbjorn's face) | Ch 13 | L3 |
| Muster and map table (captains, route tokens on the driftwood model, the village decision) | Ch 14 | L4 |
| Parley duel (four listening groups with sway meters, cards aimed at a group) | Ch 15 parley | L4 |
| Siege objectives (ram health, gate-hold horn bar, ladder prompts) | Ch 15 | L4 |
| Standoff (the gaze eye icon, the distance ring in four steps, proof picker for variant B) | Ch 16 | L4 |

**Count:** 23 overlays.

### 11.5 Icons

| Set | Count | Priority |
|---|---|---|
| Factions (Kin, Great Army, Crown, Church, Folk) plus Haldwick and Osric's household | 7 | VS |
| Tiers (Sworn, Honoured, Trusted, Neutral, Distrusted, Hostile, Blood-Enemy) | 7 | VS |
| Oath-Token, Name meter ends (Aldric, Ulfr), bonds and trust (Eydis, Leofrun, Sigtrygg, Wynstan, Cenwulf) | 8 | VS |
| Status effects and wounds (bleeding, cracked ribs, broken shield arm, lame leg, head blow, poisoned, soaked, chilled, frostbitten, drunk, winded, low Warmth) | 12 | VS (wounds), L2–L3 (rest) |
| Weapon types (7), legendary weapons (3), shields (6), armour (5), helmets (3), cloaks (2) | 26 | VS |
| Trinkets (8) and key and story items (about 40) | 48 | VS–L4 |
| Consumables (bandage, honey cake, eel stew, food, throwables, arrows) | 6 | VS |
| Skills (43), capstones (3) | 46 | A1 |
| Map and service markers (smith, trader, healer, respec, godi, riding map, boat, bed or save, the board, discovery, talk spot, side quest, main objective, companion) | 14 | VS |
| Quest markers and compass (main, side, activity, companion, investigation, point of no return) | 6 | VS |
| Input glyphs (keyboard and mouse, two gamepad families) | ~90 | VS |
| Language tags (Norse, English, Latin) and consequence hint arrows (3) | 6 | VS |
| Difficulty (4) | 4 | VS |
| Achievements (act4 8.9) | 13 | L4 |
| Camp pegs (8), ambush tricks (6), parley cards (9), route tokens (6) | 29 | L3–L4 |
| Detection and telegraph markers | 6 | VS |
| **Total** | **about 330** | |

### 11.6 Cards, illustrations, portraits and fonts

| Asset | Count | Placeholder | Final | Priority |
|---|---|---|---|---|
| Clue-card illustrations (Ch 4 arguments, Ch 7 and Ch 9 cards, SQ6, SQ12, SQ16 evidence, the Ch 16 proofs) | about 60 | GEN icon by card type (person, object, document, place, deduction) | small ink-wash illustrations | A1 |
| Chapter and act cards | 18 chapter cards (Prologue, Ch 1–16, Epilogue) + 4 act cards | GEN parchment card with the display font | illustrated title cards | VS (2) |
| Saga montage and fate-card tableaux | about 24 (the Prologue "seven winters" frames, the fate cards per character and outcome) | GEN posed capsules on the montage stage | posed final characters | VS (montage), L4 (fates) |
| Map artwork | 10 (5 hub maps, the world map, the road map, the riding maps, Mildgyth's reed map, the war-board face) | GEN top-down render of the greybox with a parchment shader | hand-drawn maps | VS (steading) |
| Codex portraits | about 130 | GEN rendered in-engine from the character visual | same pipeline with final models | VS |
| Key art and logo | 2 | GEN typographic logo | commissioned | VS (logo) |
| Loading and travel illustrations | about 10 | GEN | painted | A1 |
| Fonts | 3: a body face, a display face (both Latin Extended for æ, þ, ð), a dyslexia-friendly option | FREE open-licence (OFL) fonts, styled (never the default font) | licensed or commissioned | VS |
| USS theme and 9-slice frames | 1 theme, about 20 frame and button images | GEN | final frames (parchment, iron, ember) | VS |

---

## 12. How the asset volume maps to the playtime

The asset list exists to deliver the minutes in playtime-budget.md, and nothing on it is padding
(no filler roads, no grind spawns, no unskippable waits: budget 7.3). The table shows what each
milestone's assets carry.

| Milestone | Critical minutes it delivers | Side minutes (typical / all) | Scenes (of 89) | Cutscene Timelines | Main new asset load |
|---|---|---|---|---|---|
| VS (M1) | 59 (Prologue 35 + Ch 1 24) | the A5 Yule games are playable in Ch 1's free roam (up to 4 min, counted in Act I's activities) | 15 | 14 | 23 named characters, 4 enemy classes, ~300 clips, 4 area music sets, ~5,600 VO words |
| A1 (M2) | 106 (Ch 2–5) | 77 / 128 (Act I side content) | 15 | 22 + 6 memories | 39 named characters, 4 more enemy classes, ~250 clips, 9 area sets, ~24,000 VO words |
| L2 (M3) | 126 (Ch 6–10) | 83 / 137 (incl. SQ-R1 and Leofrun's memory) | 13 | 25 + 6 memories | Cyneburh, crowds, the Waldric boss |
| L3 (M4) | 86 (Ch 11–13) | 67 / 120 (incl. Sigtrygg's flashback) | 8 | 17 | the Fens (ice, punts), Whitestone crowds, Eydis as a playable fighter |
| L4 (M5) | 105 (Ch 14–16 85 + Epilogue 20) | 48 / 74 | 38 | 56 | the road, Haldwick 884 and its six routes, the Hrolf boss, six epilogues |
| **Total** | **482** | **275 / 459** (budget 4.4; activities are built in M6 but listed here by act) | **89** | **134 + 12** | |

Scene counts by milestone use world-and-hubs 13.2: VS = the 4 system scenes, 2 development gyms, the
montage stage, `L_haldwick_867`, the steading base with `_871`, `_875`, `_yule` and `_ch01`, the
grove and the farmstead (15); A1 = `_spring`, `_ch03`, four Act I satellites, `L_jorvik` with four
layers, the voyage, St Cuthred's and the two Ashby scenes (15); L2 = scenes 27–39 (13); L3 =
scenes 40–47 (8); L4 = `L_cs_hall_coda_900`, `L_jorvik_thingfield` and scenes 48–64 and 66–84
(38). A scene is counted once, at the milestone that first needs it.

**Assumption check.** One path hears about 153 min of VO (10.4) inside about 757 typical minutes (20%),
consistent with the budget's dialogue and cutscene share (≤ 45% per chapter including silence,
acting and choices: act1 2.3). Music: 278 composed minutes for 757–941 minutes of play (10.1).
Cutscenes: one path sees about 90 min (budget K, after audit pass 2) of the 165 min built (8.12), because branches and the six
endings are exclusive.

---
## 13. Placeholder sourcing plan and final-art order

### 13.1 Getting the vertical slice's placeholders (M1)

| Step | What | Method | Output |
|---|---|---|---|
| 1 | `PaletteDef` and shared URP Lit materials for the bible's faction colours and the world colours (thatch, timber, stone, snow, mud, water) | GEN | about 40 materials; no `Default-Material` anywhere (the `craft-game-floors` scan) |
| 2 | Humanoid base and a **recipe builder** (an Editor tool that assembles a capsule visual from a `CharacterDef`: base, height, build, colour bands, signature prop) | PRIM + GEN | the 23 VS named characters and 28 generic recipes in a day of data entry rather than a week of modelling |
| 3 | About 300 animation clips: CC0 libraries fetched by script first, GEN poses second, the **Mixamo gap list (~80 clips) downloaded by the user** last (8.1, 8.13); raw FBX kept outside the repository; imported by profile (`Humanoid_InPlace`, `Humanoid_Attack`, `Generic_Horse`), retargeted to the Humanoid avatar, in-place versions for locomotion | FREE + GEN poses | the VS clip list (8.13) |
| 4 | Greybox of `L_haldwick_867`, the steading (base, `_871`, `_875`, `_yule`, `_ch01`), the grove and the farmstead on the 0.5 m grid, landmarks first | PRIM (ProBuilder), GEN Terrain | 15 scenes |
| 5 | Audio: the prototype's 6 drones re-rendered as stems in the final layout; the drum kit; synthesized UI sounds and stingers; CC0 foley and ambience | GEN + FREE | 4 area sets, ~280 SFX events, 11 beds |
| 6 | TTS for every VS line id (about 5,600 words), rendered by `Tools/tts/render` from `lines.tsv` and `voices.json` into the **gitignored** `Assets/_Wolf/Audio/VO_Generated/` (a build product, never committed: 10.4) | GEN | VO clips by line id and the `VoiceLineIndex` |
| 7 | Icons drawn in code; the starter USS theme; two OFL fonts styled | GEN + FREE | ~200 icons, the theme |
| 8 | A licence sheet row for every FREE import (source, licence, author, where used) | — | `Licences.csv` (P5) |

### 13.2 Proposed order for final art (M6, ongoing from M2)

Ordered by how long the player sees an asset and how much other content it unlocks.

| # | Final-art package | Why first |
|---|---|---|
| 1 | `ulfr` adult, Eydis, Sigtrygg, Wynstan; the face rig | on screen for most of the ~757 typical minutes |
| 2 | The modular character kit (2.6) | feeds 87 minor recipes, 66 generic recipes and every enemy skin |
| 3 | Core combat and locomotion motion capture (sword, axes, spear, shield-wall, reactions) | every combat minute; final clips re-time `AttackDef` assets only |
| 4 | K1 Haldwick hall and burh (built once, used in the Prologue, Ch 15–16 and the Epilogue) and K2 the steading | the opening, the ending and the Act I hub |
| 5 | UI theme, fonts, icons, chapter cards | seen everywhere |
| 6 | Music themes and the VS and Act I area sets | the stem layout is already in place |
| 7 | Then by act, in milestone order: Act I (K3 Jorvik, K4 monastery, ships), Act II (K5 Cyneburh, crowds), Act III (K6 Fens, Whitestone), Act IV (road, Haldwick 884 routes, epilogues) | each act's art follows its playable greybox by about one milestone |
| 8 | Cutscene performance capture, chapter by chapter, after that chapter's dialogue is locked | avoids re-shooting when lines are trimmed (act1 2.3) |

---

## 14. Proposals and canon notes

None of these changes the story, a flag, an ending or a minute target. Each needs sign-off.

| # | Proposal | Source it touches | Why |
|---|---|---|---|
| P1 | `ulfr_teen` is shown at about 1.50 m in 871 (age 12) and 1.75 m in 875 (age 16) by `CharacterDef` scale, under the one id | bible 1.1 and 1.4 (teen look given only at 1.75 m) | the id covers 871–875 and a 12-year-old cannot be 1.75 m; no new id needed |
| P2 | A look change **without** a body-base change is a visual variant, keyed `vis_char_<id>@<variant>` (for example `vis_char_wynstan@900`, `vis_char_sigtrygg@867`, `vis_char_ulfr@879`); a new id is used only when the body base changes (child, teen, adult) | bible 1.1 ("one id per age"); unity-technical-design 9.3 (keys) | the bible already keeps one id for Sigtrygg from 867 to 884; this makes the rule explicit and keeps saves, dialogue and codex ids stable |
| P3 | Add `neck` (hammer or cross) and `back_weapon` (a Dane axe or spear carried on the back) to the socket list | unity-technical-design 9.2 | worn trinkets and two-handed weapons need a place when sheathed |
| P4 | Osric's household placeholder colour: **bottle green `#2f4f3a` with silver trim** | unity-technical-design Q3; act2 13 | distinct from the Folk's moss green `#5d6b3a`; matches Osric's "rich green robe" (bible 1.4) |
| P5 | A licence sheet (`Assets/_Wolf/Art/Licences.csv`) logs every FREE import: source, licence, author, where used; a validator fails the build if a FREE asset has no row | unity-technical-design 8.5 (validators) | placeholders ship in playtest builds; licences must be traceable |
| P6 | Id prefixes for non-visual assets: `mus_`, `amb_`, `sfx_`, `vo_` (by Saga line id), `vfx_`, `ui_`, `ico_`, `anim_` (an `AnimationSetDef`) | unity-technical-design 4.2 (prefix per definition type) | one naming scheme for search, validators and Addressables |
| P7 | A **gore** setting (off, low, full) for blood VFX and decals | unity-technical-design 5.17 (accessibility) | comfort and age ratings; costs only VFX variants |
| P8 | Folkmar's steersman (Ch 3 glima) is an unnamed recipe, not a new character id | act1 7.5 | no dialogue of his own is written |

**Canon notes (no change, followed as written):**

- **Kolfaxi** dies on the horse route (side-content SC-17); the Saxon grey is in the horse list
  (section 4), and Kolfaxi's visual stays for the other route.
- The **palette** is the bible's (unity-technical-design T-7), not act2's placeholder list.
- The **steading** follows world-and-hubs (a 250 × 250 m core in a 1.2 × 0.6 km ring), not the
  smaller 220 × 160 m of act1 5.3, because world-and-hubs is the later, binding world document for
  hubs; the core areas and their sizes are the same in both.
- **Eydis as a playable fighter** for the champion duel is act3 canon (A3-8); this document budgets
  20 clips for it (8.5), with act3's fallback if production cannot support it.
- Originality: every environment brief here repeats the bible's rule that Haldwick, Cyneburh and
  Jorvik are original designs, not copies of any real or televised place.

---

## 15. Open questions

| # | Question | Default until answered |
|---|---|---|
| 1 | What is the final art style (grounded semi-realistic, or stylized)? It decides triangle and texture budgets, outsourcing and the facial pipeline | grounded semi-realistic (0.3) |
| 2 | May the free animation library clips and the TTS voice appear in **external** playtest builds (unity-technical-design Q9)? | internal builds only; external builds use subtitles with reading-time timing |
| 3 | Osric's household colour (unity-technical-design Q3) | P4 bottle green |
| 4 | Final animation: performance capture for the ~165 cinematic minutes and the combat sets, or keyframe? The answer sets the largest single cost on this list | capture for humans, keyframe for animals and faces |
| 5 | Is Eydis's playable champion moveset built, or act3's fallback used? | build it (20 clips) |
| 6 | Music scope: about 278 composed minutes or the lean 180 (10.1)? | 278, with the lean plan as the cut line |
| 7 | Gore level and the target age rating (P7) | setting with three levels; default "low" |
| 8 | Which locales ship (unity-technical-design Q11)? Each voiced locale multiplies about 8,000 lines and the localized textures (charter, war-board, maps) | English voiced; others subtitled |
| 9 | Are animal deaths shown on screen where the story implies them (Kolfaxi on the horse route, the she-wolf in A4 #2, the stag)? | yes in play (hunts), cut away in cutscenes (Kolfaxi) |
| 10 | ~~Crowd vertex-animation tooling: build in-house or use an existing tool?~~ **Answered** (unity-technical-design T-19): formations and crowds use a procedural Shader Graph sway, so M2 needs no baker; a VAT baker is optional Track F polish only | no baker in the main plan |
| 11 | Are the 12 Haldwick memory Timelines full cutscenes or short echoes like Ch 16's (voices plus a desaturated overlay)? | short echoes of about 30 s (8.12 assumes 30 s each) |

---

## 16. Summary table of counts per category

Counts are rough (±25%). "VS", "A1" and "Later" give the number first needed at each milestone
(section 0.1). Where a split is not meaningful, the cell shows "—".

| Category | Item | Total | VS | A1 | Later | Main placeholder method |
|---|---|---|---|---|---|---|
| **Characters** | body bases | 6 | 6 | — | — | PRIM |
| | named characters (hero 3 visuals, main cast 13, secondary 27, minor 87) | 130 | 23 | 39 | 68 | PRIM via recipes |
| | hero outfits, epilogue dressings and condition overlays | 20 | 2 | 5 | 13 | REUSE, GEN shader |
| | main and secondary cast extra dressings | 52 | 12 | 10 | 30 | REUSE |
| | modular kit parts | 108 | 40 | 30 | 38 | PRIM |
| | generic NPC recipes | 66 | 28 | 18 | 20 | PRIM via recipes |
| | crowd families (procedural sway modes, no VAT) | 3 (9) | 1 (3) | 2 (6) | — | GEN |
| | close-up inserts; face rigs (final) | 4; ~40 | 4; — | — | — | PRIM; GEN lip-flap |
| **Enemies** | regular classes (skins) | 18 (41) | 4 | 4 | 10 | PRIM, REUSE |
| | named fighters and bosses | 22 | 2 | 8 | 12 | PRIM, REUSE |
| **Animals** | rigs; variants | 4; 39 | 2; 8 | 2; 22 | —; 9 | PRIM, FREE |
| **Environments** | scenes (shipped) | 89 (87) | 15 | 15 | 59 | PRIM, GEN Terrain |
| | building and nature kits (pieces) | 12 (~630) | 6 | 4 | 2 | PRIM, FREE trees |
| | unique set pieces | ~136 | 30 | 34 | 72 | PRIM |
| | sky presets; real-time lighting presets (APV Baking Sets in final art only: 5.2); weather sets | 12; ~50; 5 | 4; 8; 2 | 3; 12; 3 | 5; 30; — | GEN |
| **Props** | general props | ~420 | ~260 | ~80 | ~80 | PRIM, FREE clutter |
| | examine and story items | ~45 | 3 | 10 | 32 | PRIM + GEN text |
| | ships, boats, vehicles (variants) | 9 (19) | 1 | 11 | 7 | PRIM |
| | siege and battle props | 14 | — | 2 | 12 | PRIM |
| | banners and emblem assets | 14 | 5 | 1 | 8 | PRIM + GEN emblems |
| **Weapons and armour** | player weapon meshes (tier variants) | 17 (~55) | 8 | 9 | — | PRIM |
| | legendary and story weapons | 5 | 2 | 2 | 1 | PRIM |
| | NPC-only weapons and held props | ~18 | 5 | 6 | 7 | PRIM |
| | shield types (meshes); damage states | 9 (7); 4 | 5; 4 | 3 | 1 | PRIM + GEN decals |
| | armour sets; helmets; cloaks; worn trinkets | 9; 3; 6; 2 | 6; 2; 3; 1 | 2; 1; —; 1 | 1; —; 3; — | PRIM |
| **Animations** | gameplay clips | 828 | ~300 | ~250 | ~278 | FREE, GEN |
| | cutscene and memory Timelines (minutes) | 146 (~165 min) | 14 | 28 | 104 | GEN posed capsules |
| **VFX** | particle and decal effects | 96 | ~50 | ~15 | ~31 | GEN |
| | Volume profiles and screen effects | 56 | ~15 | ~15 | ~26 | GEN |
| **Audio** | composed music (minutes) | ~278 min | ~49 | ~76 | ~153 | GEN drones, FREE |
| | music pieces: themes 10, area sets 24 (96 stems), boss cues 10, drum stems 12, diegetic 14, stingers ~50, frontend 2 | ~194 pieces | ~63 | ~58 | ~73 | GEN, FREE |
| | ambience beds; point emitters | 62; 45 | 11; 15 | 20; 15 | 31; 15 | GEN noise, FREE CC0 |
| | SFX events (files) | 588 (~3,000) | ~280 | ~150 | ~158 | FREE CC0, GEN |
| | VO words (lines; minutes) | ~104,000 (~8,000; ~690) | ~5,600 | ~24,000 | ~74,000 | GEN TTS |
| | voice presets; final actors | ~146; ~60 | 30 | 40 | 76 | GEN TTS |
| **UI** | screens; dialogue elements; HUD elements; overlays | 24; 6; 24; 23 | 15; 6; 18; 3 | 6; —; 4; 7 | 3; —; 2; 13 | GEN USS theme |
| | icons | ~330 | ~200 | ~60 | ~70 | GEN code-drawn |
| | clue illustrations; chapter and act cards; tableaux; maps | 60; 22; 24; 10 | —; 2; 7; 1 | 25; 8; —; 3 | 35; 12; 17; 6 | GEN |
| | codex portraits; fonts; theme frames | ~130; 3; ~20 | 23; 3; 20 | 39; —; — | 68; —; — | GEN, FREE fonts |

**Bottom line.** About **4,500 discrete production items** (characters and recipes 313, enemies
and fighters 81, animals 39, environment kit pieces, set pieces and skies 778, props 512, weapons
and armour 69, animation clips and Timelines 974, VFX and profiles 152, music pieces 194,
ambience 107, SFX events 588, UI items 676), plus **about 8,000 voice lines** per locale. About
**40% of the items** are needed for the vertical slice, because it uses every core system (unity-technical-design
10): most of the shared kits, the core animation sets, the UI and the SFX base land in M1, while
later milestones add mostly region kits, characters, cutscenes and voice.

---

## 17. New flags

This document adds **no flags**. Asset ids and visual keys are not story flags.

| id | set where | read where |
|---|---|---|
| (none) | — | — |
