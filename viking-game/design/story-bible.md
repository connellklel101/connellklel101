# The Wolf of Two Bloods: Story Bible

**Status:** canon, version 1 (Unity planning). **Owner:** narrative design.
**This file is the single source of truth** for names, ids, dates, places, factions, flags
and ending rules. Every other planning document follows it. If this file and an older
document disagree, this file wins, and the difference is listed in section 0.

| Read this with | What it adds |
|---|---|
| [`playtime-budget.md`](playtime-budget.md) | Minutes per chapter, side quest and activity; how the 10+ hours are measured |
| [`../storyline.md`](../storyline.md) | The full plot in prose, the 21 side quests, the 6 endings |
| [`../dialogue-scripts.md`](../dialogue-scripts.md) | Full scripts of the 10 key scenes |
| [`../combat-and-skills.md`](../combat-and-skills.md) | Combat, shield-wall, stealth, skills, trinkets, difficulty |
| [`../game/ENGINE.md`](../game/ENGINE.md) and `../game/js/content/*.js` | The paused browser prototype: canonical flag names, ids and the written Prologue and Act I scenes |

**Premise in one paragraph.** In 867 the Northumbrian fortress of Haldwick falls in one night
because someone opens its postern gate. The Danish warlord Hrolf kills Ealdorman Eadwulf,
and the jarl Sigtrygg the Grey stops him killing Eadwulf's eight-year-old son, Aldric, and
raises him as his own son, Ulfr. Fifteen years later Ulfr learns that his uncle Osric paid for
the raid, that his little sister Leofrun was raised at Osric's table, and finally that his
foster father took a share of the same silver. The game asks one question, and the player
answers it at the end: **"Who are you now?"**

---

## Contents

0. [Canon changes in this version](#0-canon-changes-in-this-version)
1. [Cast](#1-cast)
2. [Timeline](#2-timeline)
3. [Places](#3-places)
4. [Factions, Oath-Tokens, the Name meter and bonds](#4-factions-oath-tokens-the-name-meter-and-bonds)
5. [Chapter map](#5-chapter-map)
6. [Master flag list](#6-master-flag-list)
7. [Endings](#7-endings)
8. [Twists and the order the player learns them](#8-twists-and-the-order-the-player-learns-them)
9. [Naming and originality rules](#9-naming-and-originality-rules)

---

## 0. Canon changes in this version

These are deliberate changes from the source documents. Everything else in the sources
stays canon.

| # | Change | Was | Why |
|---|---|---|---|
| C1 | Act II–IV take place in late 883 and 884. Lines in Act II–IV that say "fifteen years" since the fall of Haldwick now say **"sixteen years"** (Ch 7 Osric's embrace, Ch 12 Sigtrygg's confession, Ch 15–16 Osric's speech and the postern). Act I keeps "fifteen winters". | "fifteen years" everywhere | October 867 to Midsummer 884 is 16 years 8 months. Players notice wrong numbers. |
| C2 | Flags first defined in `dialogue-scripts.md` for Acts II–IV get act prefixes, e.g. `baptized_true` becomes `a2_baptized_true`. Full alias list in section 6.9. | unprefixed | ENGINE rule: any flag not in ENGINE §13 needs a prefix, so the validator can catch typos. |
| C3 | Side quest 18 becomes **"The Heron Gospel"**: the book is the illuminated Gospel of St Cuthred's (painted by Brother Eadfrith), not a psalter. Its trinket becomes the **Heron Gospel leaf** (same effect as the old Psalter page). | "The Lost Psalter" | The prototype's Chapter 4 already has Wynstan find Brother Aelfwine's psalter in the Jorvik market (`ch4_psalter_*`). Two "lost psalter" stories would repeat. |
| C4 | Hrolf's dead father is **Steinar Bone-Breaker**. | "Hrafn" in `hubs.js` | "Hrafn" is the Old Norse form of a name on the banned list (section 9). |
| C5 | Gytha's daughter is **Wilgyth**. | "Hild" in `sidequests_act1.js` | Hild is the name of a major character in the drama that inspired the game. Saxon mothers and daughters often shared a name element (Gytha, Wilgyth). |
| C6 | The settler in The Boar of Hagwood is **Oddi of Hagwood**. | "Ottar of Hagwood" | The prototype also has Ottar the Law-Speaker in Ch 4. One name, one person. |
| C7 | The combat document's "raid on a Pictish fort" (Ch 1 flashback) becomes an **optional** playable saga flashback in the Act I hub (activity A2). | critical path | Keeps Ch 1 tight; the flashback still exists and pays off Sigtrygg's toast. |
| C8 | "Both" in the final choice is available if Kin **and** Crown are Trusted or higher, **or** the player owns the Wolf of Two Bloods capstone **and** at least one of Kin or Crown is Trusted. | storyline: standings only; combat doc: capstone "even if the Name meter is in the middle" | Merges the two rules into one. The capstone itself needs Kin and Crown Trusted when it is bought, so "capstone OR both Trusted" added nothing; now the capstone keeps "Both" open for a player whose Kin **or** Crown has since slipped below Trusted (audit F12, v2). |
| C9 | Endings are checked in a fixed order, and two **"uneasy" variants** (of Lord and of Jarl) catch every state that matches no ending (section 7). | some states matched no ending | Every playthrough must reach an ending. |
| C10 | The Red Ground's "frontal assault with no allies" means: frontal assault **and, at the Ch 14 map-table snapshot (`a4_muster_*`), no faction Sworn (≥ 75) and at least three factions below Trusted (< 10)**. Losing the final duel leads to the Red Ground only if the player chooses "Let the saga end here" on the death screen (default is Retry). | v1 of this bible: frontal **and all five factions below 10 on the final values** | In a real-time action game a single lost fight must not silently end the story. The v1 rule could not be reached: several Act III–IV choices have no neutral option, so no tested playthrough (8,000 targeted searches) ever had all five factions below 10 at the end. Measured on the snapshot, the v2 rule is reached by 65% of runs that aim for it and by 3.4% of random runs (audit F03). |
| C14 | **Crown rebalance** (audit F02). The King's Ch 10 thanks is **Crown +15** (was +30); Witan case strength gives Crown +0/+3/+6/+10 (was +0/+5/+10/+15); capturing Eydis (Ch 8) **+15** (was +20); SQ8 won **+10** (was +15); Ch 12 *bind* **+10** (was +25) and *kill* **Crown −10** (was +15: the King wanted a living jarl to bargain with, and a truce broken in his name shames him). New Crown costs: shield Tette the herb-wife (Ch 7, −15), defy the reeve's levy (Ch 8, −20), hide the Ottersey refugees (Ch 11, −20), tear up the King's writ (Ch 13, −25). | storyline and Scene 9 numbers | With v1 numbers Crown ended Sworn in 79% of 24,000 random playthroughs, was Trusted or better at the map table in 99.3%, and was Hostile once; all Crown Hostile and Blood-Enemy content was dead. After the change (faction model v2): Sworn 17%, Crown ≤ −10 in 10%, Hostile or worse 2%, the siege route opens in 45% of runs (was 96%). |
| C15 | **Folk rebalance** (audit F05). Large side-quest Folk rewards are +10 (SQ7 pray, SQ12 split, SQ13 recruit, SQ14 steal, SQ17 kill; were +15 or +20); small repeated grants are smaller (B3 +2 a raid, SQ19 +2 a retainer, Ch 8 bargain +5, Ch 15 surrenders +1 each to +5 and freed thralls up to +5). Brutal options cost more: seizing eels or boats in Ch 11 −15 (−10 if Crown ≥ 10), taking food in Ch 14 −20, firing the harbour village in Ch 15 −30, using Cola as bait (SQ21) −20; new costs: enforcing the reeve's levy (Ch 8, −15), turning the Ottersey refugees away (Ch 11, −5), and killing Sigtrygg under the truce the fen-folk carried (Ch 12, −20). | storyline numbers | v1 Folk ended at a median of 73 and was ≤ −40 in 0.05% of runs, so Folk-Hostile content and the Kinslayer were dead. v2: median 46, ≤ −10 in 10% of runs. |
| C16 | **Ending thresholds** (audit F04, F05, F12). The Kinslayer needs **Folk ≤ −10** (was ≤ −40). The Wolf Alone is **Kin ≤ −10 AND Crown ≤ 9 AND the final answer is not Both** (was Kin ≤ −10 AND Crown ≤ −10). The Hall needs **Folk ≥ 40 AND (Church ≥ 10 OR Army ≥ 10)** as well as "Both", Kin ≥ 10 and Crown ≥ 10. | section 7 v1 | Random play reached the Kinslayer in 0.01% and the Wolf Alone in 0.00% of runs; the Hall was nearly "chose Both" (Folk ≥ 40 held in 83%). v2 random shares: Kinslayer 1.2%, Wolf Alone 3.8%, Hall 8.6%, Red Ground 3.4%; every ending is reached by every targeted strategy (section 7.5). |
| C17 | **Bonds are clamped and scarcer** (audit F06, F07). Every bond and trust change is clamped on apply (bonds and `trust.wynstan` 0–5, `trust.cenwulf` 0–3), in the Unity `StoryState.Apply` and in the prototype's `state.js`. Act I keeps `+1` only on about five key beats per companion (act1 11, canon change 21); the other prototype `+1`s become memory flags. `eydis_saw_betrayal` is set by one explicit Ch 5 choice, not by `bond.eydis` ≥ 2. At the start of Act II `bond.leofrun` is set to min(`bond.leofrun`, 2). | prototype: no clamp; five Act I Leofrun sources | Unclamped, `bond.eydis` was above 5 in 90% of prototype runs (median 10) and `eydis_saw_betrayal` was set in 99.9%; later bond gates no longer depended on the player. |
| C18 | **Oath-Tokens are only Eadwulf's sworn men** (audit F09). No personal vow spends a token. The Ch 13 vow to Eydis costs Kin −5 and sets `a3_sworn_to_eydis` instead. | act3 v1: "one Oath-Token spent" | A token is a retainer's oath (4.4); spending one on a private vow broke that meaning and silently closed the postern route. |
| C11 | Leofrun's birthday is 20 September 863: she is four at the fall of Haldwick, 19 when Aldric meets her in Ch 7, and 20 from Ch 8 on. | "19" only | Makes every age in the sources true at once. |
| C12 | Sigtrygg was born in 832 and went grey before thirty (hence "the Grey"). He is 35 at the fall of Haldwick and 51 in 883. | unstated; Prologue calls him grey-bearded | Matches the prototype line "I'm fifty-one years old" (Ch 4, 883). |
| C13 | The Ford at Ashby Ridge is in August 883; Act II starts at the end of that month. | "late summer" | Needed for the dated timeline. |

---

## 1. Cast

### 1.1 Rules for character ids

- Ids are `snake_case`. **ENGINE §4 ids are kept exactly** (`aldric_child`, `ulfr_teen`, `ulfr`,
  `eadwulf`, `osric`, `hooded_man`, `leofrun_child`, `cenwulf`, `cenwulf_old`, `hrolf`,
  `sigtrygg`, `eydis`, `bjarki`, `bjarki_brother`, `wynstan`, `saxon_boy`, `gytha`, `thorvald`,
  `arnbjorn`, `wulfstan`, `beornoth`, generic ids, `boar`, `wolf`).
- A character who appears at different ages has one id per age (`leofrun_child` / `leofrun`).
  In Unity each id is one character asset (`char_<id>`): name, portrait, placeholder prefab,
  TTS voice preset and codex entry.
- The player is speaker `player`; the shown name follows `state.playerName` ("Aldric" or "Ulfr")
  and the model follows `playerAge` (`aldric_child`, `ulfr_teen`, `ulfr`).
- `hooded_man` is **Osric in disguise** (Prologue postern, Ch 4 bathhouse). Never give the hooded
  man a different voice preset from Osric's whispering voice.

### 1.2 Placeholder art conventions

The first build uses primitive shapes and free humanoid rigs. Every look note below gives
**height, build, main colours and one signature prop**, because that is what a capsule or a
generic rig can show. Faction colour codes keep crowds readable until real art arrives:

| Faction | Placeholder colour | Signature shape |
|---|---|---|
| Kin (Sigtrygg's household) | ember red-brown `#8a3b1e` | round shield with a grey wolf mark |
| Great Army (Hrolf) | charcoal black `#1e1b1f` | raven on shield, bearskins |
| Crown (Wessex) | royal blue `#2c4f86` | spangenhelm, round shield with a cross |
| Church | undyed brown habit `#6b5136` with white collar | tonsure, wax tablet |
| Folk | moss green and undyed wool `#5d6b3a` | hoods, tools instead of weapons |
| Haldwick (Eadwulf's house) | blue and gold | the golden boar |

The **boar** is the sign of Eadwulf's family. Osric's silver boar's-head ring is a family ring,
which is why he can claim at the Witan (Ch 9) that "any kinsman might wear a boar".

### 1.3 Ages by year

Ages are counted at five fixed moments: the fall of Haldwick (Oct 867), the first raid
(Aug 875), Ch 1 (Dec 882), Ashby Ridge (Aug 883) and the Siege of Haldwick (Jun 884).
"c." means only the year is fixed (assume a July birthday). "Jun 884" means **23 June 884**, Midsummer
Eve, the night of the siege; the two June birthdays are fixed before it (Eadric 2 June, Cenwulf 2 June).

| id | Name | Born | Oct 867 | Aug 875 | Dec 882 | Aug 883 | Jun 884 |
|---|---|---|---|---|---|---|---|
| `aldric / ulfr` | Aldric (Ulfr) | Apr 859 | 8 | 16 | 23 | 24 | 25 |
| `sigtrygg` | Sigtrygg the Grey | Mar 832 | 35 | 43 | 50 | 51 | 52 |
| `eydis` | Eydis Sigtryggsdottir | c. 861 | 6 | 14 | 21 | 22 | 22 |
| `hrolf` | Hrolf Bone-Breaker | Jan 838 | 29 | 37 | 44 | 45 | 46 |
| `osric` | Osric of Haldwick | May 830 | 37 | 45 | 52 | 53 | 54 |
| `leofrun` | Leofrun | Sep 863 | 4 | 11 | 19 | 19 | 20 |
| `wynstan` | Brother Wynstan | Feb 858 | 9 | 17 | 24 | 25 | 26 |
| `eadric` | King Eadric of Wessex | 2 Jun 840 | 27 | 35 | 42 | 43 | 44 |
| `beornoth` | Beornoth the thegn | Mar 845 | 22 | 30 | 37 | 38 | 39 |
| `cenwulf` | Cenwulf | 2 Jun 815 | 52 | 60 | 67 | 68 | 69 |
| `eadwulf` | Ealdorman Eadwulf | Aug 826 | 41 | dead | dead | dead | dead |
| `bjarki` | Bjarki Hallgerdsson | May 862 | 5 | 13 | 20 | 21 | 22 |
| `aethelhard` | Bishop Aethelhard | Apr 822 | 45 | 53 | 60 | 61 | 62 |
| `ealhstan` | Father Ealhstan | Sep 832 | 35 | 42 | 50 | 50 | 51 |
| `gytha` | Gytha | Jun 850 | 17 | 25 | 32 | 33 | 34 |
| `thorvald` | Thorvald the Godi | c. 812 | 55 | 63 | 70 | 71 | 71 |
| `arnbjorn` | Jarl Arnbjorn | c. 813 | 54 | 62 | 69 | 70 | 70 |
| `wulfstan` | Wulfstan the fisherman | c. 816 | 51 | 59 | 66 | 67 | 67 |
| `asgeir` | Asgeir | c. 818 | 49 | 57 | 64 | 65 | 65 |
| `kolbeinn` | Kolbeinn | Mar 868 | — | 7 | 14 | 15 | 16 |
| `saxon_boy / wulfmaer` | Wulfmaer (the Saxon boy) | Jan 859 | 8 | 16 | 23 | 24 | 25 |
| `saewine` | Saewine (Gytha's son) | c. 870 | — | 5 | 12 | 13 | 13 |
| `wilgyth` | Wilgyth (Gytha's daughter) | c. 874 | — | 1 | 8 | 9 | 9 |
| `wilfrith_aetheling` | Wilfrith the Aetheling | c. 862 | 5 | 13 | 20 | 21 | 21 |
| `radbod` | Radbod the Frisian | c. 835 | 32 | 40 | 47 | 48 | 48 |
| `wulfgar_ox` | Wulfgar the Ox | c. 828 | 39 | 47 | 54 | 55 | 55 |
| `beorhtel` | Beorhtel the ferryman | c. 812 | 55 | 63 | 70 | 71 | 71 |
| `ecca / ebba` | Ecca and Ebba (twins) | c. 836 | 31 | 39 | 46 | 47 | 47 |
| `thrand` | Thrand the Raven-Feeder | c. 846 | 21 | 29 | 36 | 37 | 37 |
| `mildgyth` | Mildgyth of the fen-folk | c. 838 | 29 | 37 | 44 | 45 | 45 |

### 1.4 Main cast

#### Aldric / Ulfr (the hero)
- **Ids:** `aldric_child` (867), `ulfr_teen` (871–875), `ulfr` (882–884); speaker `player`.
- **Role:** protagonist. Born Saxon (son of Eadwulf and Lady Eadgyth), raised Dane (foster son of Sigtrygg).
- **Faction:** none. He stands between all five.
- **Look (placeholder):** child 1.25 m, light-brown hair, blue Saxon tunic, bandaged right palm.
  Teen 1.75 m, lean, side braids, leather jerkin. Adult 1.83 m, dark-blond hair tied back, short
  beard, mail shirt, grey-brown wolf-pelt mantle, **white scar across the right palm** (must read
  in close-ups: ENGINE close-up detail `scar`). Wears the Thor's hammer or the wooden cross only
  if the player equips it.
- **Voice:** adult: low baritone, controlled, Northumbrian English vowels in English, flatter
  and blunter in Norse. Child: quick and bright. Teen: wary, cracking.
- **Acts:** all.
- **Arc:** from a boy who hides under a table to a man who decides what to be called.
- **Fate:** see the fate matrix (1.8).

#### Sigtrygg the Grey
- **Id:** `sigtrygg`. **Role:** Danish jarl, foster father, leader of the Kin.
- **Faction:** Kin (leader); allied with the Great Army until Act III.
- **Look:** 1.88 m, broad, grey beard in two braids, old scars, warm hard eyes, heavy grey cloak
  over mail. Carries the axe **Grey Wolf** and **Sigtrygg's shield** (iron-rimmed, grey wolf).
- **Voice:** deep bass, slow and amused, chooses words with care. Broken English; full Norse.
- **Acts:** Prologue, I, III (Ch 12–13), IV if alive and not hostile, Epilogue.
- **Secret:** he sailed with Hrolf to Haldwick and took 30 pieces of the blood-silver (twist 4).
- **Key flags:** `a3_sigtrygg_forgiven` / `_rejected` / `_killed` / `_captive`; `bond.sigtrygg`.

#### Eydis Sigtryggsdottir
- **Ids:** `eydis` (adult); `eydis_young` (Prologue montage, ages 10 and 14).
- **Role:** shieldmaiden, Sigtrygg's daughter, Ulfr's closest friend; romance path.
- **Faction:** Kin.
- **Look:** 1.72 m, athletic, red-gold braids wound with silver wire, sharp grin, leather and
  mail, the **painted war shield**. Rides Grani, a grey mare.
- **Voice:** quick, mocking, warm under it; native Norse, little English (understands more than she admits).
- **Acts:** Prologue (montage), I, II (Ch 8), III (SQ15, Ch 13), IV, Epilogue.
- **Key flags:** `bond.eydis` (0–5), `eydis_romance`, `eydis_saw_betrayal`, `a2_eydis_captured` /
  `_freed` / `_bargain`, `a2_eydis_witness`, `sq_eydis_deserted` / `sq_eydis_spy`.

#### Hrolf Bone-Breaker
- **Id:** `hrolf`. **Role:** Danish warlord who killed Eadwulf; main Danish villain.
- **Faction:** Great Army (its leader in practice).
- **Look:** 1.95 m, huge, black beard, scar across the left eye, bearskin over mail, two-handed
  Dane axe **Bone-Breaker**. His ship is the **Corpse-Gull** (black hull, raven sail).
- **Voice:** rough, cheerful menace, short sentences; rough English.
- **Acts:** Prologue, I, II (Ch 10, mostly off-screen), III (Ch 12 ambush, Ch 13), IV (Ch 16 boss).
- **Family:** son of Steinar Bone-Breaker (dead), brother of Hallgerd, uncle of Bjarki and his three brothers.

#### Osric of Haldwick
- **Ids:** `osric`; `hooded_man` when disguised.
- **Role:** Aldric's uncle, Eadwulf's younger brother; paid for the raid; Ealdorman of Haldwick
  from 867; main Saxon villain.
- **Faction:** none directly. Ally of the Crown until Ch 10, then an outlaw.
- **Look:** 1.85 m, handsome, neat greying beard, rich green robe, **silver boar's-head ring**
  on the right hand (close-up detail `ring`).
- **Voice:** smooth, warm and theatrical in public; a still, quiet whisper in private.
- **Acts:** Prologue, I (Ch 4 reveal; SQ5 at a distance), II, III (flees), IV.

#### Leofrun
- **Ids:** `leofrun_child` (867), `leofrun` (883–884).
- **Role:** Aldric's sister, raised as Osric's ward; betrothed by Osric to Wilfrith the Aetheling.
- **Faction:** none; her trust is `bond.leofrun` (0–5).
- **Look:** child 1.0 m, fair braids, plays with Hwita. Adult 1.65 m, fair hair under a light
  veil, blue-green court dress, a small carved wooden dog on a cord.
- **Voice:** gentle, precise, court manners; steel shows when she learns the truth.
- **Acts:** Prologue, II, III (in Haldwick or with Aldric), IV, Epilogue.
- **Key flags:** `knows_leofrun_alive`, `a2_met_leofrun`, `sq_letters_agent`, `a2_saved_leofrun`,
  `a4_leofrun_knows_truth`.

#### Brother Wynstan
- **Id:** `wynstan`. **Role:** monk of St Cuthred's, companion, teacher of letters and, in the best
  ending, the author of the chronicle that the game turns out to be.
- **Faction:** Church.
- **Look:** 1.70 m, thin, tonsure, brown habit, ink-stained fingers, wax tablet and satchel.
  Never carries a weapon (the candlestick is a joke).
- **Voice:** fast, dry and sardonic; educated Northumbrian; mutters Latin.
- **Acts:** I (from Ch 2), II, III, IV, Epilogue.
- **Key flags:** `wynstan_joined`, `monks_freed` / `monastery_burned` / `wynstan_thrall`,
  `trust.wynstan` (0–5), `a3_wynstan_left`, `a3_wynstan_faith_broken`.

#### King Eadric of Wessex
- **Id:** `eadric`. **Role:** king of Wessex; clever, calm, impossible to read.
- **Faction:** Crown (leader).
- **Look:** 1.78 m, forties, ink-stained fingers, plain dark-blue tunic, thin gold circlet in
  court only. Squints at letters.
- **Voice:** calm, dry, quiet; never raises it. Precise West Saxon English.
- **Acts:** II, III, IV (envoys or absent), Epilogue.
- **Habit:** plays tafl, learned from a Danish hostage in his youth (activity B2).

#### Beornoth
- **Id:** `beornoth`. **Role:** Wessex thegn who captures Ulfr at Ashby Ridge and becomes his ally.
- **Faction:** Crown.
- **Look:** 1.90 m, bull-necked, spangenhelm, thick brown beard, long mail, spear and blue round shield.
- **Voice:** gruff, loud, blunt humour, West Country English.
- **Acts:** I (end of Ch 5), II, III, IV, Epilogue.
- **Key flags:** `sq_wager_won` (fights beside you in every later battle), `a2_beornoth_covered`.

#### Cenwulf
- **Ids:** `cenwulf` (867), `cenwulf_old` (883–884).
- **Role:** Eadwulf's old shield-man. Gave Aldric the scar. After 867 he wandered and became a
  lay-brother at St Cuthred's, where he is taken captive in Ch 2.
- **Faction:** Haldwick loyalist; counts with Folk.
- **Look:** 867: 1.80 m, weathered, grey-streaked beard, mail. 883: gaunt, stooped, long grey beard,
  iron collar until freed.
- **Voice:** hoarse, warm, teasing; Northumbrian.
- **Acts:** Prologue, I, II (witness), IV (the postern), Epilogue.
- **Key flags:** `scar_given`, `met_cenwulf`, `cenwulf_freed` / `_bought` / `_sold`,
  `sq_ships_cenwulf_found`, `trust.cenwulf`.

### 1.5 Secondary cast

| Id | Name | Role | Faction | Born | Look (placeholder) | Voice | Acts | Fate |
|---|---|---|---|---|---|---|---|---|
| `eadwulf` | Ealdorman Eadwulf | Aldric's father, lord of Haldwick | Haldwick | 826 | 1.85 m, brown beard, gold torc, blue cloak | warm, proud, tired | Prologue; memory flashes | Killed by Hrolf, Oct 867 |
| `bjarki` | Bjarki Hallgerdsson | Hrolf's nephew; the first duel | Great Army | 862 | 1.80 m, cocky, shaved sides, blue tattoo lines | loud, sneering, young | I; III–IV if alive | Dies in Ch 1 if killed. If `lost_to_bjarki`: Hrolf's champion at Whitestone. If `bjarki_spared`: refuses to fight you at Haldwick and helps the Parley |
| `aethelhard` | Bishop Aethelhard | Bishop at Eadric's court | Church | 822 | 1.75 m, white hair, purple-trimmed robe, crozier | sonorous, sincere | II, III, IV (envoy) | Lives; blesses or condemns your cause by Church tier |
| `ealhstan` | Father Ealhstan | Priest-scribe at Haldwick in 867 who wrote Osric's charter; now a drunk hermit in Selwood | Church | 832 | 1.72 m, filthy habit, shaking hands, wine-skin | slurred, educated, ashamed | II (SQ11, Ch 9) | Sobered: testifies, Oath-Token. Threatened: testifies, then drinks himself to death in 884 |
| `gytha` | Gytha | Saxon thrall at the steading; a fisher-widow from Osric's coast, handed to the Danes in his tribute | Folk | 850 | 1.62 m, iron collar, grey headscarf, red-raw hands | low, steady, never begs twice | I (SQ1); IV mention | Free or sold per SQ1; if helped she lives at Haldwick harbour in the good endings |
| `saewine` | Saewine | Gytha's son | Folk | 870 | 1.45 m (13 in 884), fisher-boy | eager, Northumbrian | I (SQ1), IV (sea-cave guide) | If `sq_thrall_helped`: shows you the sea-cave |
| `wilgyth` | Wilgyth | Gytha's daughter | Folk | 874 | 1.25 m child | shy | I (SQ1) | Lives with Gytha if freed |
| `thorvald` | Thorvald the Godi | Pagan priest of the sacred grove | Great Army (faith) | 812 | 1.70 m, white beard, hood with antlers, rune staff | creaking, ominous, sly | I | Lives; reads your runes at Yule |
| `arnbjorn` | Jarl Arnbjorn | Oldest jarl; speaks for the Army at the Thing | Great Army | 813 | 1.70 m, two sticks, gold arm-rings | thin, formal, respected | I (Ch 4), III (Ch 13 parley) | Leads half the Danes off the field if the Parley succeeds |
| `wulfstan` | Wulfstan | Old fisherman below Haldwick | Folk | 816 | 1.68 m, woollen cap, weathered | slow, salty, Northumbrian | I (SQ5), IV | Oath-Token #2 if you tell him who you are |
| `asgeir` | Asgeir | Sigtrygg's old hirdman, limps | Kin | 818 | 1.78 m, limp, grey beard, old mail | grumbling, fond | Prologue, I, IV | Lives; at your side in Jarl ending |
| `kolbeinn` | Kolbeinn | Asgeir's grand-nephew, first raid at 15 | Kin | 868 | 1.70 m, gangly | nervous bravado | I, III–IV (Kin troops) | Lives unless the frontal assault |
| `hallbjorn` | Hallbjorn the Skald | Sigtrygg's skald | Kin | c. 830 | 1.75 m, harp, drunk | sing-song | I (A2 narrator), Epilogue (Jarl saga) | Sings your saga in Jorvik (Jarl ending) |
| `wulfmaer` | Wulfmaer | The Saxon boy of 875 (if spared), grown into a fen outlaw | Folk | 859 | adult 1.78 m, reed-cloak, scarred hands | wary, bitter humour | Prologue (`saxon_boy`), III (SQ13) | If spared: leads the outlaws, recruits automatically |
| `wilfrith_aetheling` | Wilfrith the Aetheling | King Eadric's nephew, Leofrun's intended | Crown | 862 | 1.80 m, fine blue cloak, soft hands | polite, nervous | II, Epilogue | Married to Leofrun only in endings where she chooses him |
| `hereswith` | Abbess Hereswith | Abbess at Cyneburh, healer, skill respec | Church | c. 834 | 1.65 m, black veil, keys | brisk, kind | II, III | Lives |
| `thordis_volva` | Thordis the Volva | Danish seeress in Jorvik, healer, skill respec | Kin (faith) | c. 828 | 1.60 m, blue cloak, iron staff, glass beads | whispering, amused | I (Ch 4 optional), IV | Lives |
| `waldric_frank` | Waldric the Frank | Osric's Frankish champion | none (mercenary) | c. 848 | 2.0 m, heavy mail, long sword, later two-handed | clipped, Frankish accent | II (Ch 9 boss) | Dies or yields in Ch 9 |
| `cynewald_steward` | Cynewald | Osric's steward; arranged the poison | Osric | c. 835 | 1.75 m, keys, neat grey tunic | oily, polite | II (Ch 7, Ch 9) | Hanged if exposed, or flees with Osric |
| `radbod` | Radbod the Frisian | Merchant at Haldwick in 867; ship-captain in 884 | none (trade) | c. 835 | 1.75 m, fur hat, forked beard, fine cloak | wheedling, sly | Prologue, IV (SQ20) | Sells you ships or betrays you (blackmail route) |
| `mildgyth` | Mildgyth | Headwoman of the fen-folk | Folk | c. 838 | 1.63 m, eel-skin cloak, punt-pole | flat, unimpressed | III | Her people scout for you or betray the camp |
| `thrand` | Thrand the Raven-Feeder | A Dane gone mad in the deep fens | Great Army (lapsed) | c. 846 | 1.95 m, bare chest, bear-claw necklace, mud | chanting, broken | III (SQ17), IV if recruited | Killed, or recruited; may die in his Berserk Charge |
| `wulfgar_ox` | Wulfgar the Ox | Eadwulf's retainer; now smith in Haldwick village; hid Eadwulf's sword | Haldwick | c. 828 | 1.90 m, huge, leather apron, hammer | deep, slow | IV (SQ19, Ch 15) | Opens the postern with Cenwulf; gives you the sword **Haldwick** |
| `beorhtel` | Beorhtel | Eadwulf's retainer; ferryman at the Wear-mouth | Haldwick | c. 812 | 1.65 m, very old, bent | quavering, weeps easily | IV (SQ19) | Oath-Token; ferries your army |
| `ecca`, `ebba` | Ecca and Ebba | Eadwulf's retainers; twin farmers and shepherds on the Tees | Haldwick | c. 836 | 1.78 m each, identical, one bald | finish each other's sentences | IV (SQ19, Ch 14) | One Oath-Token for both |

### 1.6 Minor cast

Prototype names (Act I) are kept. Act II–IV names are new and may be extended by act planners
(add a row; keep the rules in section 9).

| Id | Name | Role | Faction | Acts | Note |
|---|---|---|---|---|---|
| `orm_ale_belly` | Orm Ale-Belly | Hrolf's drunk crewman; abuses Gytha; hides her children | Great Army | I | Ch 1, Ch 2, SQ1 |
| `grim` | Grim | Hrolf's man who catches you at the bathhouse | Great Army | I, III | Ch 2 (the porch, the fake gilding; act1 change 4), Ch 4 (caught branch), Ch 5, Ch 12 (leads the truce ambush and dies; act3 A3-11) |
| `kolr`, `geirr`, `solvi` | Kolr, Geirr, Solvi | Bjarki's three brothers (`bjarki_brother` model) | Great Army | I | SQ3; Kolr is the eldest |
| `svein_red_shield` | Svein Red-Shield | Danish warrior at the Thing | Great Army | I | Ch 4 |
| `ottar_lawspeaker` | Ottar the Law-Speaker | Speaks the law at the Jorvik Thing | Great Army | I, IV | Ch 4 |
| `grimkell_lawspeaker` | Grimkell the Lawspeaker | Lawspeaker of the district Thing near the steading | Kin | I | SQ3 Thing route |
| `hallvard_carver` | Hallvard the Carver | Rune-stone carver | Kin | I, IV | SQ4, activity D3 |
| `toki_half_hand` | Toki Half-Hand | Danish settler claiming the Wealdham hoard | Great Army | I | SQ6 |
| `hauk_barley_beard` | Hauk Barley-Beard | Danish farmer and baker | Folk | I | Ch 4, SQ6 |
| `oddi_hagwood` | Oddi of Hagwood | Settler who pays for the boar's head | Folk | I | SQ4 (renamed, C6) |
| `geir_watchman` | Geir the Watchman | Night watch at the steading | Kin | I | Ch 3 bluff |
| `folkmar_frisian` | Folkmar the Frisian | Slaver who buys Cenwulf if left | none | I, IV | Ch 3; SQ20 hook |
| `wigbert_frisian` | Wigbert the Frisian | Trader selling looted books | none | I, III | Ch 4 psalter; SQ18 seller |
| `slave_dealers_boy` | the slave-dealer's boy | Tells where Gytha's children are | Folk | I | SQ1 |
| `dudda_tinker` | Dudda the Tinker | Carries Cenwulf's token-message | Folk | I | spring hub |
| `godric_scop` | Godric the Scop | Haldwick's poet | Haldwick | Prologue | feast |
| `bishop_wigmund` | Bishop Wigmund | Bishop at the Haldwick feast | Church | Prologue | honey cake |
| `tidhelm` | Tidhelm Eadsige's son | Saxon captive offered at the blot; betrothed to Aelfled | Folk | I | SQ2 |
| `cuthwine` | Cuthwine son of Wigmund | Saxon scout captured before Ashby | Crown | I, II | Ch 5; if spared, greets you in Cyneburh |
| `saebald` | Saebald | Beornoth's man | Crown | I, II | Ch 5 end |
| `eadgifu` | Old Eadgifu | Priest's housekeeper at Wealdham | Folk | I | SQ6 |
| `wigheard_reeve` | Wigheard the Reeve | Reeve of Wealdham | Folk | I | SQ6 |
| `eanbald`, `hereric`, `tidfrith` | Brothers Eanbald, Hereric, Tidfrith | Monks of St Cuthred's | Church | I | Ch 2 |
| `millers_daughter` | the miller's daughter | Child captive in the pen | Folk | I | Ch 2–3 |
| `old_woman_ashby` | the old woman | Survivor in the burned village | Folk | I | Ch 5 |
| `saxon_sentry` | Saxon sentry | Across the river the night before Ashby | Crown | I | Ch 5 |
| `bassa_cupbearer` | Bassa | Cupbearer who poisons your cup | Osric | II | Ch 7 |
| `tette_herbwife` | Tette | Herb-wife who sold the poison | Folk | II | Ch 7 |
| `heahmund_reeve` | Heahmund | Cruel steward of the hostages' house | Crown | II | SQ9 |
| `ketil_convert`, `asa` | Ketil the Christian and his daughter Asa | Converted Danish trader; dying daughter | Church | II | SQ7 |
| `tosti`, `bersi` | Tosti and Bersi | Danish boy hostages | Great Army | II, III | SQ9; Bersi becomes Hrolf's spy if ignored |
| `ceolmund`, `gunnar_settler` | Ceolmund and Gunnar | Saxon farmer and Danish settler in a land dispute | Folk | II | SQ12 |
| `ceadda_black` | Black Ceadda | Leads the fen outlaws if the Saxon boy died in 875 | Folk | III | SQ13 |
| `bard_of_holm` | Bard of Holm | Danish steward of the herb island | Great Army | III | SQ14 |
| `wermund_moneyer` | Wermund the Moneyer | Osric's agent minting false coin | Osric | III | SQ16 |
| `thorkel_long_arm` | Thorkel Long-Arm | Hrolf's champion if Bjarki is dead or spared | Great Army | III–IV | Ch 13 champion; Ch 15 door-ward at Haldwick's great door (if he lived through Ch 13); Kinslayer Epilogue: your hired captain (act4 8.6) |
| `ealdhun_captain` | Ealdhun | Captain of Osric's guard at Haldwick | Osric | IV | Ch 15 |
| `cola_runaway` | Cola | Thrall who escapes Haldwick | Folk | IV | SQ21 |
| `herald_cyneburh` | the herald | Announces Osric | Crown | II | Ch 7 |

**Generic and enemy ids** (ENGINE plus the combat roster): `dane_warrior`, `dane_woman`,
`dane_settler`, `saxon_warrior`, `saxon_monk`, `saxon_villager`, `thrall`, `fyrdman`,
`saxon_spearman`, `saxon_thegn`, `huscarl`, `saxon_archer`, `relic_priest`, `raider`,
`shieldmaiden`, `berserker`, `hirdman`, `danish_bowman`, `godi_enemy`, `fen_outlaw`,
`frankish_mercenary`, `pict_warrior`, `sigtrygg_training`, `boar`, `wolf`.

### 1.7 Mentioned only, animals, ships and saga figures

| Id | Name | What | Note |
|---|---|---|---|
| `eadgyth` | Lady Eadgyth | Aldric and Leofrun's mother | Died of a winter fever in 865; never on screen (new name) |
| `eadbald` | Eadbald of Haldwick | Aldric's grandfather | Held the postern a whole night with six men (prototype) |
| `ragnhild` | Ragnhild Sharp-Tongue | Eydis's mother, Sigtrygg's wife | Died c. 878; afraid of geese; her rune-stone is SQ4 |
| `hallgerd` | Hallgerd | Hrolf's sister, mother of Bjarki and his brothers | |
| `steinar` | Steinar Bone-Breaker | Hrolf's father, Sigtrygg's shield-brother for 20 years | Renamed (C4) |
| `aelfwine` | Brother Aelfwine | Copied the psalter Wynstan finds in Ch 4 | Died of the flux |
| `eadfrith` | Brother Eadfrith | Painted the Heron Gospel of St Cuthred's | Painted a camel that looks like a dog in a hat |
| `aelfled` | Aelfled | Tidhelm's betrothed | |
| `hwita` | Hwita | Leofrun's white hall dog | Died on Eadgyth's grave a year after the fall; Leofrun dreams of a white dog |
| `kolfaxi` | Kolfaxi | Ulfr's black warhorse | Lost "until Act II" if `horse_sacrificed`; returned by Beornoth in Ch 6 |
| `grani` | Grani | Eydis's grey mare | |
| `sea_wolf` | the *Sea-Wolf* | Sigtrygg's ship that Ulfr steers | Ch 2; the Kin fleet in Act IV |
| `corpse_gull` | the *Corpse-Gull* | Hrolf's ship | |
| — | Thorgeir Gold-Beard, Vemund of the Fjords, Arnor Foster-Son | Figures in Sigtrygg's saga (winter hub) | In-world story, not characters; mirrors Aldric's fate |

### 1.8 Fate matrix by ending

"If alive" means the character survived earlier choices (for example Sigtrygg is dead in every
ending if `a3_sigtrygg_killed`). Endings are defined in section 7.

| Character | Lord of Haldwick | Jarl of Haldwick | Hall of Two Peoples | The Wolf Alone | The Kinslayer | The Red Ground |
|---|---|---|---|---|---|---|
| Aldric / Ulfr | Rules as a Saxon ealdorman; "the Dane" is whispered behind him for life | Rules Haldwick as a Danish jarldom; the king calls it treason; his saga is sung in Jorvik | Rules a hall shared by Danes and Saxons | Gives Haldwick to Leofrun and sails west with his loyal misfits | Rules by fear, alone at the high table, like Osric | Dies in his father's hall |
| Sigtrygg (if alive) | Goes home to the Ouse; visits once, an old Dane at a Saxon gate | Sits at your right hand; dies at your hearth the next winter | Grows old by your fire | Stays on the Ouse; you never see him again | Dead (required) | Sits by your grave a day and a night, then sails home |
| Eydis | Returns north "a little sad"; if romance, visits each summer and refuses to be a Saxon lord's wife | At your side; marries you if `eydis_romance` | Leads the Danish half of the hall; rune-stone with both names if SQ4 done; marries you if romance | Sails west with you if bond 3+, else stays with the Kin | Swears vengeance | Carves your rune-stone |
| Leofrun | Marries for love | Stays as voice of the Saxon folk if bond 3+, else goes south to Wessex | Lady of the hall beside you; marries for love | Rules Haldwick as its lady | Leaves for a nunnery (bond 3+) or curses you | Buries you under the name she chooses (7.4) |
| Wynstan (if still with you) | Becomes abbot of a new minster at Haldwick | Writes your saga "in Latin, out of spite" | Writes the chronicle: the game is his book | Sails west as your chronicler | Leaves and writes a damning chronicle | Writes your epitaph |
| Eadric | Grants Haldwick by charter | Declares it treason; war will come again | Recognises the hall grudgingly in a new treaty | Rejects your claim | Outlaws you | Grants Haldwick to Leofrun |
| Beornoth (if loyal) | Stays as the king's man and your friend | Leaves, swearing to meet you next across a shield-wall | Stays and teaches Danish boys to ride | You send him home; he goes, cursing | Refuses you and returns to Wessex | Carries your body out of the hall |
| Cenwulf (if alive) | Dies old at Haldwick, buried beside Eadwulf | Serves you, grumbling | Dies old at Haldwick, buried beside Eadwulf | Stays to serve Leofrun | Walks out of the gate and does not come back | Dies in the hall beside you |
| Hrolf | Dies in Ch 16 | Dies in Ch 16 | Dies in Ch 16 | Dies in Ch 16 | Dies in Ch 16 | Dies in Ch 16 (if you fell, Eydis or your father's men kill him moments later) |
| Thorkel Long-Arm (if alive after Ch 13) | Beaten at the great door in Ch 15 and left alive on the steps; goes home to the Danelaw, not seen again | same | same | same | Sells his axe to you: your hired captain at the high table | Beaten at the great door; not seen again |
| Osric | By the Ch 16 choice: killed, the king's justice (hanged), lifelong penance, exile or death by Leofrun's hand, or killed by Sigtrygg | same | same | same | Killed by you (required) | The highest-standing ally takes him: Crown hangs him, otherwise Leofrun exiles him |

---

## 2. Timeline

### 2.1 Background and the Prologue

| Date | Event | Where it is shown |
|---|---|---|
| 826–832 | Eadwulf (826), Osric (830) and Sigtrygg (832) are born | — |
| 838 | Hrolf born, son of Steinar Bone-Breaker | — |
| Apr 859 | **Aldric born** at Haldwick | — |
| 861, 862 | Eydis born (861); Bjarki born (862) | — |
| 20 Sep 863 | **Leofrun born** | — |
| 865 | Lady Eadgyth dies of a fever | Eadwulf mentions "your mother's ghost" |
| 865–866 | The Great Heathen Army lands in East Anglia and takes Jorvik (historical background) | Osric: "The Danes hold Jorvik, brother" |
| Summer 867 | Osric pays Hrolf to kill Eadwulf and leave the hall open; Hrolf brings Sigtrygg in for his ships. Father Ealhstan writes the charter | revealed in Ch 4 and Ch 12 |
| 29 Sep 867 | The charter is dated, the feast of St Michael | Ch 2 archive |
| ~6 Oct 867 | **The Night of Wolves** (Prologue). Osric opens the postern; Hrolf kills Eadwulf; Sigtrygg takes Aldric and names him Ulfr | Prologue |
| ~9 Oct 867 | Eadwulf buried; Osric takes his chair three days later | Ch 3 (Cenwulf) |
| Late 867 | Ealhstan flees south; by 870 he is a hermit in Selwood. Cenwulf searches the ash for three days, then wanders; he later becomes a lay-brother at St Cuthred's | SQ11; Ch 2–3 |
| 868 | Hwita dies on Eadgyth's grave | Ch 3 |
| Summer 871 | **Montage, age 12:** sword lessons with Sigtrygg, Norse lessons, little Eydis's knife; Aldric tells Sigtrygg about the man at the gate | Prologue montage |
| Aug 875 | **Montage, age 16:** first shield-wall; first raid; the Saxon boy | Prologue montage |
| c. 878 | Ragnhild, Eydis's mother, dies | SQ4 |
| 879 | Raid on a Pictish fort: Ulfr kills a Pictish chief | optional flashback A2 |
| 880 | The fight at the Trent. That autumn Osric's reeve makes up his tribute to the Danes with debtors, and Gytha and her children are handed over | Ch 4, SQ1 |

### 2.2 The story (Acts I–IV)

| Act | Chapter | Date | Season | Aldric's age |
|---|---|---|---|---|
| Prologue | The Night of Wolves | Oct 867; montage 871 and 875 | autumn; summers | 8; 12; 16 |
| **Act I: The Wolf** (Northumbria) | Ch 1 Ulfr Sigtryggsson | Yule 882 | midwinter | 23 |
| | winter hub (`hub_winter`) | Yule-tide 882–883 | winter | 23 |
| | Ch 2 The Monastery Raid | early spring 883 | Lent | 23 |
| | Ch 3 The Old Man in Chains | spring 883 | spring | 24 (birthday in April) |
| | spring hub (`hub_spring`) | spring 883 | spring | 24 |
| | Ch 4 The Spear-Thing | Midsummer 883 | summer | 24 |
| | Ch 5 The Ford at Ashby Ridge | mid-August 883 | late summer | 24 |
| **Act II: The Saxon Court** (Wessex) | Ch 6 Heathen in a Christian Hall | late August 883 | late summer | 24 |
| | Ch 7 The Ealdorman's Welcome | early September 883 (Leofrun turns 20 on 20 Sep) | autumn | 24 |
| | Ch 8 The King's Errand | October 883 | autumn | 24 |
| | Ch 9 Proof | Christmas 883 (the Witan meets at the Christmas court) | winter | 24 |
| | Ch 10 Twelfth Night | night of 5–6 January 884 | midwinter | 24 |
| **Act III: The Broken Winter** (the Fens) | Ch 11 The Fen Kingdom | January–February 884 | deep winter, frozen | 24 |
| | Ch 12 Sigtrygg's Truth | late February 884 | winter, snow | 24 |
| | Ch 13 The Whitestone Hill | April 884, the week after Easter | early spring | 25 |
| **Act IV: Haldwick** (Northumbria) | Ch 14 The Road North | May 884 | spring | 25 |
| | Ch 15 The Siege of Haldwick | Midsummer Eve, 23 June 884 | summer night | 25 |
| | Ch 16 Blood Price | the same night and dawn, 24 June 884 | summer | 25 |
| **Epilogue** | ending vignettes | Midsummer 884 to Yule 884 | — | 25 |
| | Wynstan's chronicle coda (Hall of Two Peoples) | 900 | — | (41) |

The **Peace of Whitestone** (April 884) divides England between the Danes and Wessex. Osric is
declared an outlaw at the same council. The date matters for Act IV: from April 884 Hrolf and
Osric hold Haldwick as outlaws, so neither the king nor the Danish host is bound to help them.

---

## 3. Places

Ids are `snake_case` and are also the Unity scene or region names (`L_<id>` for scenes).
"Hub" means a free-roam area the player returns to between missions; "mission" means a
level built for one chapter or quest; "both" means it is used both ways.

### 3.1 Northumbria (Prologue, Act I, Act IV)

| Id | Place | Region | Description | Used in | Type |
|---|---|---|---|---|---|
| `haldwick` | Haldwick | Northumbrian coast | Timber hall (blue cloth, golden boars) inside stone-and-timber walls on a black headland. Postern on the landward side opening on a ravine path; solar above the hall; chapel; harbour village below; a sea-cave under the headland. Do **not** copy any real or televised coastal fortress silhouette. | Prologue, SQ5 (from the cliffs), SQ19 (village smithy), SQ21 (outside), Ch 15, Ch 16, Epilogue | mission (and the Epilogue's small hub) |
| `haldwick_hall`, `haldwick_yard`, `haldwick_postern`, `haldwick_solar`, `haldwick_chapel`, `haldwick_walls`, `haldwick_harbour`, `haldwick_sea_cave` | sub-areas of Haldwick | | The hall must be the same layout in 867 and 884: same high table, same pillars | Prologue, Ch 15–16 | |
| `haldwick_cliffs` | the cliffs and Wulfstan's fishing hut | north of Haldwick | Sheep-cropped clifftop with a view down into the burh | SQ5, SQ21 | mission |
| `sigtrygg_steading` | Sigtrygg's steading | on the Ouse, near Jorvik | Longhall, training yard, slave pen, stables, smithy, byre, the frozen river, the holmgang field | Prologue montage, Ch 1, Ch 3, winter and spring hubs, SQ1–SQ4, activities A1–A5 | both |
| `sacred_grove` | the sacred grove | above the steading | Oak grove with god-posts; Thorvald's blot site | Ch 1 (night), SQ2 | mission |
| `hagwood` | Hagwood | west of the steading | Old forest edged with settler farms | SQ4, activity A4 | mission and activity area |
| `wealdham` | Wealdham | border of Sigtrygg's lands | Saxon village of thirty roofs and the wooden church of St Cynebald | SQ6, activity A4 | mission |
| `jorvik` | Jorvik | Northumbria | Roman walls; river market along the Ouse; the Great Army camp; the Thing field; night ruins with the Roman bathhouse; the water-gate and a tannery; the volva's house | Ch 4, SQ1, Act IV optional visit | both (Ch 4 camp is a small hub) |
| `st_cuthreds` | St Cuthred's | Northumbrian coast | Monastery with beach, gate-field village, chapel, cloister, archive and sacristy | Ch 2 | mission |
| `first_raid_farmstead` | the farmstead | Northumbria | Saxon farm burned in the 875 raid | Prologue montage | mission |
| `pictish_fort` | the Pictish fort | far north | Hill fort, uphill wall fight | activity A2 (flashback) | mission |
| `ashby_ford` | the Ford at Ashby Ridge, with `ashby_road` and the burned village | the Mercian border | River ford below a ridge; the march road | Ch 5 | mission |
| `northumbria_road` | the road north | Northumbria | Ride-able region map linking the muster points | Ch 14, SQ19, SQ20, activities D1–D3 | hub (Act IV) |
| `wearmouth_ferry` | the Wear-mouth ferry | mouth of the Wear | Beorhtel's ferry | SQ19, Ch 14 | mission inside the region |
| `tees_crossing` | the Tees crossing | the Tees | Ford with Hrolf's outpost; Ecca and Ebba's farm upstream | Ch 14, SQ19 | mission inside the region |
| `frisa_wic` | Frisa-wic | mouth of the Tyne | Frisian trading strand of booths and ships | SQ20 | mission inside the region |
| `haldwick_siege_camp` | the camp on the moor | above Haldwick | Your army's camp the night before | Ch 14 end, Ch 15 start | mission |

### 3.2 Wessex and the Mercian border (Act II)

| Id | Place | Region | Description | Used in | Type |
|---|---|---|---|---|---|
| `cyneburh` | Cyneburh | Wessex | King Eadric's royal fortress: king's hall, Witan hall, chapel and abbey, courtyard (trial by combat), market, stables, guest-hall (Osric's lodging), buttery, hostages' house, walls and gates | Ch 6–10, SQ7–SQ10, activities B1, B2, B4 | both (Act II hub) |
| `brueford` | Brueford on the Parrett | Somerset | River village raided by Eydis's band; farms around it | Ch 8, activity B3 | mission and activity area |
| `selwood_forest` | Selwood | Wessex | Deep forest; Ealhstan's hermitage | SQ11 | mission |
| `thornford` | Thornford | Wessex–Danish Mercia border | Mixed Saxon–Danish village | SQ12 | mission |

### 3.3 The Fens (Act III)

| Id | Place | Description | Used in | Type |
|---|---|---|---|---|
| `fens` | the Fens | Frozen marsh region, reed channels and islands, travelled by punt and on the ice | Ch 11–13, SQ13–SQ18, activities C1–C4 | hub (Act III) |
| `hartsey_camp` | Hartsey | King Eadric's hidden island camp | Ch 11–13 | hub centre |
| `fen_crossings` | the crossings | Ferry points held by outlaws | SQ13 | mission |
| `holm_island` | Holm | Danish-held island where the fever herbs grow | SQ14 | mission |
| `swanholm` | Swanholm | Small frozen island; the truce fire | Ch 12 | mission |
| `stowmere_market` | Stowmere market | Fen market where both armies buy | SQ16, SQ18 | mission |
| `deep_fens` | the deep fens | Fog and mud; the Raven-Feeder's ground | SQ17 | mission |
| `danish_winter_camp` | Hrolf's winter camp | At the fen edge | SQ15 | mission |
| `whitestone_hill` | the Whitestone Hill | Chalk hill crowned by a white standing stone | Ch 13 | mission |

---

## 4. Factions, Oath-Tokens, the Name meter and bonds

### 4.1 The five factions

Keys are exactly ENGINE's: `kin`, `army`, `crown`, `church`, `folk`. Every faction starts at **0**
and is clamped to −100..+100.

| Faction (key) | Who | Values | Hates | Leader / face |
|---|---|---|---|---|
| **Kin** (`kin`) | Sigtrygg's household and warriors | family loyalty, courage, keeping your word | betrayal, cowardice, choosing Saxons over family | Sigtrygg, Eydis |
| **Great Army** (`army`) | the wider Danish host | strength, plunder, the old gods | mercy to enemies, Christianity, weakness | Hrolf (Arnbjorn speaks at the Thing) |
| **Crown** (`crown`) | King Eadric and his thegns | obedience, proof, usefulness | heathens, oath-breakers, surprises | Eadric, Beornoth |
| **Church** (`church`) | bishops, monks, monasteries | faith, mercy, protecting the weak | raiding churches, pagan rites, blasphemy | Bishop Aethelhard, Wynstan |
| **Folk** (`folk`) | common people, Saxon and Danish | fairness, protection, being treated as human | burning villages, slavery, cruel lords | nobody (the hidden faction) |

**Tensions:** Crown and Great Army are natural enemies (most choices that raise one lower the
other). Kin and Great Army start aligned and split in Act III. Church and Kin are opposed but
not locked. Folk decides how easy the final siege is.

**Size of changes (guide for writers):** small ±2–5 (barks, small mercies), medium ±10–15 (a
side quest outcome), large ±20–30 (a chapter's key choice), catastrophic ±40–60 (Ch 12 only).

### 4.2 Tiers and thresholds

ENGINE thresholds, used by `Game.State.tier()` and the Unity `FactionService.Tier()`:

| Tier | Value | Short code |
|---|---|---|
| **Sworn** | ≥ 75 | S |
| **Honoured** | 40 to 74 | H |
| **Trusted** | 10 to 39 | T |
| **Neutral** | −9 to 9 | N |
| **Distrusted** | −39 to −10 | D |
| **Hostile** | −74 to −40 | X |
| **Blood-Enemy** | ≤ −75 | B |

### 4.3 What each tier unlocks

Each tier includes everything from the tiers between it and Neutral (Sworn also has the Honoured
and Trusted effects). "Act IV" effects are checked once, at the Ch 14 muster.

| Faction | Trusted (10+) | Honoured (40+) | Sworn (75+) | Distrusted (−10 or lower) | Hostile (−40 or lower) | Blood-Enemy (−75 or lower) |
|---|---|---|---|---|---|---|
| **Kin** | Safe passage on Kin land; extra dialogue; free volva healing; counts for "Both" and the Hall ending; Eydis's bargain option (Ch 8); Eydis's Choice (SQ15) unlocks | Sigtrygg's smiths sell Masterwork axes; Eydis's active ability is stronger; **Act IV: Sigtrygg's longships (sea assault route)**; counts for the Jarl ending; Odin's Chosen capstone | Kin warriors fight in the final battle in full; Kin faction ending support | Higher prices on Kin land; guards watch you | Danish raiders attack your camp; Eydis can become a boss; **Act IV: Eydis's ships fight for Hrolf** | Kin assassins; the Kin fight against you at Haldwick |
| **Great Army** | Danish guards accept bluffs more easily; **Ch 13: Parley option** | Danish guards accept bluffs automatically; hirdmen hire on as mercenaries; **Act IV: half of Hrolf's men desert; Parley route at Haldwick**; counts for the Jarl ending | The Army sends a war-band to the final battle | Higher prices in Danish markets | Berserker ambushes in the wild; **Act IV: extra berserkers on the walls** | Army assassins; the Army fights against you at Haldwick |
| **Crown** | Beornoth keeps quiet in Ch 8; bargain option (Ch 8); counts for "Both" and the Hall ending | Royal armoury (long mail, Fine swords); Beornoth joins every battle; **Ch 13: royal huscarls hold the centre (+20 Line Strength)**; **Act IV: royal thegns, Beornoth and siege equipment (full siege route)**; Lord ending; Shield of the Kingdom capstone | The king names you heir to Haldwick before the siege (extra troops) | Saxon guards watch you | Saxon patrols try to arrest you in Wessex; **Act IV: no royal troops; the king will not recognise your claim** | Crown assassins; royal troops oppose you |
| **Church** | Free healing from monks; extra dialogue | Relics +25%; Abbess Hereswith respecs free; **Ch 13: monks carry relics (+20 Morale, fyrdmen stop fleeing)**; **Act IV: sanctuary banners; Osric's priests refuse to bless his men** | The bishop blesses the army in person | Monks charge for healing | Monks refuse to heal you; Wynstan may leave; fyrdmen take a morale penalty; **Act IV: the bishop calls your cause sinful; Saxon troops waver** | Church calls you excommunicate; the abbess will not respec you |
| **Folk** | Villages share food (free healing on the road) | Scouts reveal enemy camps; **Ch 11: fen-folk bring food and scouts**; **Ch 13: fen archers ambush the Danish reserve**; **Act IV: fishermen show the sea-cave route** (guided by Saewine if `sq_thrall_helped`, otherwise by Wulfstan); counts for the Hall ending | Villages rise with you; the Haldwick harbour village opens a gate | Higher prices in villages; counts for the Kinslayer ending (C16) | Villagers report you (ambushes); **Ch 11: the camp is betrayed once**; **Act IV: villagers warn Osric; sea-cave closed** | Nobody will sell to you; villagers attack on sight |

Respec: the volva in Jorvik (Acts I and IV) needs Kin Neutral or higher, 200 silver; Abbess
Hereswith (Acts II and III) needs Church Neutral or higher, 200 silver, free at Church Honoured.

### 4.4 Oath-Tokens (0–5)

`state.oath`, clamped 0..5. Each token is one of Eadwulf's sworn men giving his oath again to
Eadwulf's son. There are **six possible sources**, so the cap of 5 leaves one spare.

| # | Source | Where | Flag that records it | Condition |
|---|---|---|---|---|
| 1 | Cenwulf | Ch 3 (free or buy him) | `cenwulf_freed` / `cenwulf_bought` | — |
| 1 (late) | Cenwulf, found again | SQ20 Ships for Silver (Act IV) | `sq_ships_cenwulf_found` | only if `cenwulf_sold`; he never fully trusts you |
| 2 | Wulfstan the fisherman | SQ5 Haldwick's Shadow | `sq_cliffs_revealed` | tell him who you are |
| 3 | Father Ealhstan | SQ11 The Hermit Priest | `sq_hermit_sobered` | sober him up (not threats) |
| 4 | Beorhtel the ferryman | SQ19 The Old Oaths | `sq_oaths_beorhtel` | show the scar; do his favour |
| 5 | Ecca and Ebba | SQ19 The Old Oaths | `sq_oaths_twins` | win back their flock |
| 6 | Wulfgar the Ox | SQ19 The Old Oaths | `sq_oaths_wulfgar` | get a message to him inside Haldwick village; he gives you the sword **Haldwick** |

| Tokens | Effect |
|---|---|
| 1–3 | Epilogue lines; each retainer found fights in Ch 15–16 |
| **4+** | **The Postern route** opens in Ch 15: your father's men open the gate from inside. The opener is Cenwulf if he is inside Haldwick (freed in Act I, or bought and sent ahead in Ch 14); otherwise Wulfgar |
| 5 | Postern route with no friendly losses; "the Oath of Haldwick" scene in Ch 16 (your father's men stand in the hall) |

A token could only be lost by breaking an oath **to one of these men** (no v2 scene does this).
Personal vows to anyone else (Eydis, Leofrun, the King) never spend or
grant a token (C18).

### 4.5 The Name meter

`state.name`, an integer clamped −10..+10. **Positive leans Aldric, negative leans Ulfr.**
Act I moves it by ±1 (sometimes ±2) dozens of times; later acts use ±1 to ±3.

| Value | Band | What it changes |
|---|---|---|
| +3 or more | **Aldric** | Saxons who know you call you Aldric; Danes start to; the Thegn capstone (needs +3); the default highlight on the final answer; the gravestone if Leofrun buries you |
| −2 to +2 | **Between** | Danes call you Ulfr, Saxons who know you call you Aldric; no capstone bonus |
| −3 or less | **Ulfr** | Everyone calls you Ulfr except Leofrun at bond 3+; the Wolf capstone (needs −3) |

- `state.playerName` (the name shown in dialogue) is **Ulfr** from Ch 1 to Ch 5. From Ch 6 it
  follows the Ch 6 identity claim, then the Name band at the start of each chapter.
- The **final answer** in Ch 16 ("Who are you now?") is a choice, not a meter reading:
  **Aldric** and **Ulfr** are always available; **Both** needs Kin ≥ 10 and Crown ≥ 10, or the
  Wolf of Two Bloods capstone with Kin ≥ 10 **or** Crown ≥ 10 (C8). The answer is stored as `a4_final_aldric` / `a4_final_ulfr` /
  `a4_final_both`.

### 4.6 Bonds and trust

ENGINE keys are kept; one counter state field is added. **Every change is clamped to the range
below when it is applied** (`StoryState.Apply` in Unity; the prototype's `state.js` `apply()` must do
the same when it is next touched), and Act I grants `+1` on about five key beats per companion only
(C17).

| Key | Range | Meaning | Main thresholds |
|---|---|---|---|
| `bond.eydis` | 0–5 | friendship with Eydis | 2: she comes with you in Act IV (act4 2.1); 3: sails with you in the Wolf Alone ending. `eydis_saw_betrayal` is **not** a bond threshold: it is set by one explicit choice at Ashby (act1 9.6, C17) |
| `bond.leofrun` | 0–5 | Leofrun's trust | set to min(value, 2) at the start of Act II (act2 1.4); 3: "Let Leofrun decide" (Ch 16) and her secret-agent role (SQ10); 5 and `a4_leofrun_knows_truth`: she kills Osric herself |
| `bond.sigtrygg` | 0–5 | love between foster father and son | 3+: Sigtrygg's survival roll in Ch 16 gets a bonus |
| `trust.wynstan` | 0–5 | Wynstan's trust | 2: "high" for the baptism question (Ch 6); 0 and Church Hostile: he leaves |
| `trust.cenwulf` | 0–3 | Cenwulf's trust | 1: he will open the postern |
| `memories` (new state field) | 0–12 | Haldwick memories found (activity B4 and scattered in Acts I–II) | each one adds a dialogue option in SQ10 Letters for Leofrun |

---

## 5. Chapter map

The fixed order of play. Prototype scene ids are listed so Act I planners can port them; most
Prologue and Act I scenes port directly as dialogue scripts, with their narration lines turned
into staging and camera directions.

| Act | Ch | Title | Main locations | Key choice (flags) | Prototype scenes |
|---|---|---|---|---|---|
| Prologue | — | The Night of Wolves | `haldwick`, `sigtrygg_steading`, `first_raid_farmstead` | Answer to Sigtrygg (`name_said` / `stayed_silent` / `spat_at_sigtrygg`); the Saxon boy (`spared_saxon_boy` / `killed_saxon_boy`) | `pro_*` (18 scenes) |
| I | 1 | Ulfr Sigtryggsson | `sigtrygg_steading` | Holmgang: `bjarki_dead` / `bjarki_spared` / `lost_to_bjarki` | `ch1_*` (25) |
| I | hub | winter hub | `sigtrygg_steading` | SQ1–SQ4 | `hub_winter`, `hub_w_*` |
| I | 2 | The Monastery Raid | `st_cuthreds` | `monks_freed` / `monastery_burned` / `wynstan_thrall`; `searched_archive` | `ch2_*` (18) |
| I | 3 | The Old Man in Chains | `sigtrygg_steading` | `cenwulf_freed` / `_bought` / `_sold` | `ch3_*` (19) |
| I | hub | spring hub | `sigtrygg_steading`, `wealdham`, `haldwick_cliffs` | SQ1, SQ3–SQ6 | `hub_spring`, `hub_s_*` |
| I | 4 | The Spear-Thing | `jorvik` | `argued_for_war` / `argued_against_war`; `knows_osric_traitor` | `ch4_*` (25) |
| I | 5 | The Ford at Ashby Ridge | `ashby_ford` | scripted betrayal; `eydis_saw_betrayal`; `captured_by_beornoth` | `ch5_*` (14), `act1_end` |
| II | 6 | Heathen in a Christian Hall | `cyneburh` | identity (`a2_claimed_*`); baptism (`a2_baptized_*`) | — |
| II | 7 | The Ealdorman's Welcome | `cyneburh` | answer to Osric (`a2_played_along` / `a2_pushed_osric` / `a2_osric_warned`) | — |
| II | 8 | The King's Errand | `brueford` | Eydis: `a2_eydis_captured` / `_freed` / `_bargain` | — |
| II | 9 | Proof | `cyneburh` | evidence routes; trial by combat | — |
| II | 10 | Twelfth Night | `cyneburh` | save `a2_saved_king` / `_leofrun` / `_wynstan` | — |
| III | 11 | The Fen Kingdom | `fens`, `hartsey_camp` | camp building; Folk test | — |
| III | 12 | Sigtrygg's Truth | `swanholm` | `a3_sigtrygg_forgiven` / `_rejected` / `_killed` / `_captive` | — |
| III | 13 | The Whitestone Hill | `whitestone_hill` | ally events; parley | — |
| IV | 14 | The Road North | `northumbria_road` | the muster; route choice | — |
| IV | 15 | The Siege of Haldwick | `haldwick` | route (`a4_route_*`) | — |
| IV | 16 | Blood Price | `haldwick_hall`, `haldwick_solar`, `haldwick_walls` | Osric's fate; "Who are you now?" | — |
| Epilogue | — | Endings | `haldwick` and ending-specific | — | — |

**Side quests by act** (21, unchanged in number): Act I SQ1–SQ6 (`sq_thrall`, `sq_odin`,
`sq_feud`, `sq_boar`, `sq_cliffs`, `sq_hoard`); Act II SQ7–SQ12 (`sq_relic`, `sq_wager`,
`sq_hostages`, `sq_letters`, `sq_hermit`, `sq_border`); Act III SQ13–SQ18 (`sq_ferry`,
`sq_fever`, `sq_eydis`, `sq_coin`, `sq_raven`, `sq_gospel`); Act IV SQ19–SQ21 (`sq_oaths`,
`sq_ships`, `sq_runaway`). Minutes for each are in `playtime-budget.md`.

---

## 6. Master flag list

### 6.1 Rules

1. **Keep ENGINE names.** The 29 canonical flags of ENGINE §13 keep their names (6.2).
2. **Prefixes.** Prologue and Act I keep the prototype prefixes (`pro_`, `ch1_` … `ch5_`, `hub_`,
   `sq_`). New flags use **`a2_`, `a3_`, `a4_`** (by the act where the flag is first set) or
   **`sq_<quest>_`** for side quests. Each quest sets `sq_<quest>_done` when finished.
3. **Values.** Flags are `true` / `false` unless marked *(number)* or *(string)*.
4. **Counters are state fields, not flags:** `oath`, `name`, `silver`, `bond.*`, `trust.*`,
   `memories`.
5. **Adding flags.** Act planners add rows to their act's section below and must fill in *Set in*
   and *Read in*. A flag that is set but never read is allowed only for Act I (as a callback
   candidate) and must be justified elsewhere.
6. **Unity.** Flags live in one `StoryState` dictionary saved with the game. Every flag id in this
   list becomes a constant in a generated `Flags.cs`, and the validator reports any flag used in
   content that is not in this list.

### 6.2 Canonical flags (ENGINE §13), with planned reads in later acts

| Flag | Set in | Read in (prototype) | Read in (planned, Acts II–IV) | Meaning |
|---|---|---|---|---|
| `scar_given` | Prologue | — | Ch 3 recognition; SQ19 (retainers ask to see the scar) | Cenwulf gave Aldric the scar |
| `name_said` | Prologue | Act I end summary | Ch 12 Sigtrygg remembers; Epilogue | Told Sigtrygg your Saxon name |
| `stayed_silent` | Prologue | Act I end summary | Ch 12; Epilogue | Said nothing to Sigtrygg |
| `spat_at_sigtrygg` | Prologue | Ch 1, Act I end | Ch 12 ("You spat in my beard") | Spat at Sigtrygg |
| `spared_saxon_boy` | Prologue (875) | Ch 1, hubs | SQ13: Wulfmaer leads the outlaws and joins automatically | Spared the Saxon boy |
| `killed_saxon_boy` | Prologue (875) | Ch 1 | SQ13: Black Ceadda leads the outlaws instead | Killed the Saxon boy |
| `bjarki_dead` | Ch 1 | SQ3 unlock, Ch 2, Ch 4, Ch 5 | Ch 13 (Thorkel is Hrolf's champion); Ch 16 Hrolf's taunt | Killed Bjarki in the holmgang |
| `bjarki_spared` | Ch 1 | Ch 2, Ch 4, Ch 5 | Ch 13 (Thorkel is champion; Bjarki stays back); Ch 15 Parley bonus | Won and spared Bjarki |
| `lost_to_bjarki` | Ch 1 | Ch 1, Ch 2, Ch 4, Ch 5, hubs | Ch 13 (Bjarki is Hrolf's champion) | Lost the holmgang |
| `yielded_to_bjarki` | Ch 1 | Ch 1 | Ch 8 (Eydis teases) | Lost on purpose |
| `monks_freed` | Ch 2 | Ch 3, hubs | Ch 6 (Wynstan swears for you); Ch 10 (the monks pray for you) | Let the monks flee |
| `monastery_burned` | Ch 2 | Ch 3, Ch 4, hubs | SQ18 unlock; Ch 6 (Church starts wary); Epilogue | Burned St Cuthred's |
| `wynstan_thrall` | Ch 2 | Ch 3, hubs | Ch 6 (Eadric frees him; trust check) | Claimed Wynstan as thrall |
| `wynstan_joined` | Ch 2 | Ch 3–5, hubs | everywhere Wynstan is present | Wynstan travels with you |
| `searched_archive` | Ch 2 | Ch 2 | Ch 6 (identity backed); Ch 9 (the Charter) | Searched the archive (item `charter`) |
| `met_cenwulf` | Ch 3 | hubs, SQ5 unlock | — | Cenwulf recognised you |
| `cenwulf_freed` | Ch 3 | Ch 4, Ch 5, hubs | Ch 9 witness; Ch 15 opener (inside Haldwick) | Freed him (Oath-Token) |
| `cenwulf_bought` | Ch 3 | Ch 4, Ch 5, hubs | Ch 9 witness; Ch 14 he goes ahead into Haldwick | Bought him (Oath-Token) |
| `cenwulf_sold` | Ch 3 | Ch 5, hubs | SQ20 (found among the Frisians) | Left him to the slavers |
| `knows_leofrun_alive` | Ch 3 | Ch 4, Ch 5, SQ1, SQ5 | Ch 7 reaction variant | Heard Leofrun may live |
| `argued_for_war` | Ch 4 | Ch 4, Ch 5 | Ch 6 (Eadric knows); Ch 13 (Arnbjorn) | Argued for invading Wessex |
| `argued_against_war` | Ch 4 | Ch 4, Ch 5 | Ch 6; Ch 13 parley bonus | Argued against |
| `knows_osric_traitor` | Ch 4 | Ch 4, Ch 5 | Ch 7 ("I saw the ring" option); Ch 9 | Saw Osric's face |
| `heard_finish_it` | Ch 4 | Ch 4, Ch 5 | Ch 9 (your testimony) | Heard "finish what we began" |
| `eydis_saw_betrayal` | Ch 5 | Ch 5 | Ch 8 → `a2_eydis_witness` | Eydis saw Hrolf's men step back (needs `bond.eydis` ≥ 2) |
| `captured_by_beornoth` | Ch 5 | Ch 5 | Ch 6 opening | End of Act I |
| `thor_hammer_given` | Ch 1 | Ch 3–5 | Ch 6 baptism; Ch 12 Sigtrygg | Sigtrygg gave you the amulet (item `thor_hammer`) |
| `horse_sacrificed` | SQ2 | Ch 3–5, hubs, SQ1 | Ch 6 (Beornoth gives you a Saxon horse; Kolfaxi is gone) | Gave your warhorse at the blot |
| `eydis_romance` | SQ4 | Ch 2, Ch 4, Ch 5, hubs | Ch 8, SQ15, Ch 16, Epilogue | Romance path open |

### 6.3 Prologue and Act I prototype flags (every flag in `game/js/content/*.js`)

Generated from the prototype content: **290 flags** besides the 29 above (319 in total).
"Set in" and "Read in" name the chapter, hub or side quest. Flags marked *not read yet* are
**callback candidates**: Act II–IV writers should read them for small reactions (for example
`pro_took_osric_penny` when Osric arrives in Ch 7). Do not rename these flags.

**Prologue (`pro_`)** (25 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `pro_asked_danes` | Pro | *not read yet* | what Aldric asked his father |
| `pro_asked_grandfather` | Pro | *not read yet* | what Aldric asked his father |
| `pro_asked_sword` | Pro | *not read yet* | what Aldric asked his father |
| `pro_called_for_leofrun` | Pro | *not read yet* | screamed her name from the ship |
| `pro_confessed_cake` | Pro | Ch1 | the bishop's honey cake |
| `pro_english_answer` | Pro | *not read yet* | the language lesson |
| `pro_eydis_friend` | Pro | *not read yet* | accepted little Eydis's knife |
| `pro_hall_seen` | Pro | Pro | hall free-roam intro played |
| `pro_hwita_trick` | Pro | *not read yet* | little sister |
| `pro_lied_cake` | Pro | *not read yet* | the bishop's honey cake |
| `pro_norse_answer` | Pro | *not read yet* | the language lesson |
| `pro_osric_saw_you` | Pro | Pro | peeked during the quarrel |
| `pro_postern_hwita` | Pro | Ch3 | reaction at the gate |
| `pro_postern_ran` | Pro | *not read yet* | reaction at the gate |
| `pro_postern_screamed` | Pro | *not read yet* | reaction at the gate |
| `pro_promised_leofrun` | Pro | Ch1, Ch3, Pro | little sister |
| `pro_refused_osric_penny` | Pro | *not read yet* | Osric's coin |
| `pro_saw_bishop` | Pro | Ch1, Ch2, Pro | hall visits done |
| `pro_saw_leofrun` | Pro | Pro | hall visits done |
| `pro_saw_osric` | Pro | Pro | hall visits done |
| `pro_teased_leofrun` | Pro | *not read yet* | little sister |
| `pro_told_sigtrygg_gate` | Pro | Ch1, Ch3, Ch4 | told Sigtrygg about the man at the gate (871) |
| `pro_took_osric_penny` | Pro | *not read yet* | Osric's coin |
| `pro_wall_broke` | Pro | *not read yet* | result of the first shield-wall |
| `pro_wall_held` | Pro | *not read yet* | result of the first shield-wall |

**Chapter 1 (`ch1_`)** (31 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `ch1_answer_goat` | Ch1 | *not read yet* | choice: "I'd answer you, but I don't speak goat." |
| `ch1_answer_ignored` | Ch1 | *not read yet* | choice: Ignore him. Drink your ale. |
| `ch1_answer_sword` | Ch1 | *not read yet* | choice: "Say that with a sword in your hand, Bjarki." |
| `ch1_asked_eydis_mother` | Ch1 | Ch1, SQ:boar | choice: "Tell me about her. Tell me something I don't know." |
| `ch1_asked_haldwick` | Ch1 | Ch3, Hub | choice: "Do you ever think about Haldwick?" |
| `ch1_beat_eydis_knives` | Ch1 | Ch1 | choice: Take your time. Breathe out. Throw. |
| `ch1_bjarki_ransomed` | Ch1 | *not read yet* | choice: Spare him, for a ransom. Three marks of silver, paid by his uncle. |
| `ch1_defended_gytha` | Ch1 | Ch1, Ch2, Hub, SQ:thrall, SQ:odin | choice: (In Norse, loud and flat:) "Not under my father's roof, Orm." |
| `ch1_defied_hrolf` | Ch1 | *not read yet* | choice: "And I remember who kicked it over." |
| `ch1_greeted_hrolf` | Ch1 | Ch1 | met Hrolf in the hall (conversation done) |
| `ch1_hall_seen` | Ch1 | Ch1 | hall free-roam intro played |
| `ch1_hammer_kissed` | Ch1 | Ch1 | choice: Without thinking, touch it to your lips. |
| `ch1_hammer_worn` | Ch1 | *not read yet* | choice: Put it on. Let them see it. |
| `ch1_heard_skald` | Ch1 | Ch1 | listened to Hallbjorn the skald |
| `ch1_laughed_at_gytha` | Ch1 | SQ:thrall | choice: Laugh with Hrolf's men. It isn't your business. |
| `ch1_let_eydis_win` | Ch1 | Ch1, Hub | choice: Miss on purpose. Let her have it. |
| `ch1_met_godi` | Ch1 | Ch1 | spoke with Thorvald in the hall |
| `ch1_met_gytha` | Ch1 | Ch1 | met Gytha in the hall |
| `ch1_paid_skald` | Ch1 | *not read yet* | choice: Toss him silver. "Something else. Something with a woman in it." |
| `ch1_prayed_christ` | Ch1 | *not read yet* | choice: The old words come back without asking. Pater noster, qui es in caelis |
| `ch1_prayed_none` | Ch1 | *not read yet* | choice: No prayer. Gods didn't help Haldwick. Sharpen the blade instead. |
| `ch1_prayed_thor` | Ch1 | *not read yet* | choice: Pray to Thor. Strength for the arm, and a straight eye. |
| `ch1_rune_reading` | Ch1 | Hub | choice: "Cast them." |
| `ch1_skald_haldwick` | Ch1 | *not read yet* | heard the skald's song of the burning of Haldwick |
| `ch1_spoke_english_gytha` | Ch1 | Ch1, Hub, SQ:thrall, SQ:odin | choice: Say nothing now. Help her afterwards, quietly. |
| `ch1_stared_hrolf` | Ch1 | *not read yet* | choice: (Say nothing. Hold his eye until he looks away.) |
| `ch1_talked_eydis` | Ch1 | Ch1 | Yule talk with Eydis done |
| `ch1_talked_sigtrygg` | Ch1 | Ch1 | Yule talk with Sigtrygg done |
| `ch1_told_eydis_afraid` | Ch1 | Ch1 | choice: "Yes." |
| `ch1_took_bjarki_axe` | Ch1 | SQ:feud | choice: Take it. By holmgang-right, it's yours. |
| `ch1_welcomed_hrolf` | Ch1 | *not read yet* | choice: "Welcome to my father's hall, Hrolf. Drink deep." |

**Chapter 2 (`ch2_`)** (32 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `ch2_archive_left` | Ch2 | *not read yet* | refused to save the archive (charter burned) |
| `ch2_begged_for_monks` | Ch2 | *not read yet* | the old monks (thrall path) |
| `ch2_bought_old_monks` | Ch2 | *not read yet* | the old monks (thrall path) |
| `ch2_charter_burned` | Ch2 | Ch2, Ch3, Ch4, Ch5 | burned with the archive, lost forever |
| `ch2_charter_hidden_wynstan` | Ch2 | Ch2 | Wynstan hid it in his habit from Hrolf |
| `ch2_charter_read` | Ch2, Ch3 | Ch2, Ch3 | Wynstan has read the charter aloud |
| `ch2_child_taken` | Ch2 | Ch2, Ch3 | the monk with the child |
| `ch2_cross_secret` | Ch2 | Ch2 | learned the altar-cross is gilded wood |
| `ch2_defied_hrolf` | Ch2 | *not read yet* | after the monks fled |
| `ch2_eydis_covered` | Ch2 | Ch2, Ch3 | after the monks fled |
| `ch2_eydis_prayer_joke` | Ch2 | *not read yet* | at the oars |
| `ch2_hrolf_answered` | Ch2 | *not read yet* | at the oars |
| `ch2_hrolf_mocked` | Ch2 | *not read yet* | at the oars |
| `ch2_hrolf_suspicion_defy` | Ch2 | *not read yet* | at the beach camp |
| `ch2_hrolf_suspicion_lie` | Ch2 | *not read yet* | at the beach camp |
| `ch2_hrolf_suspicion_truth` | Ch2 | *not read yet* | at the beach camp |
| `ch2_let_child_go` | Ch2 | Ch2 | the monk with the child |
| `ch2_letters_curses` | Ch2 | Hub | Wynstan's offer to teach letters |
| `ch2_letters_no` | Ch2 | Hub | Wynstan's offer to teach letters |
| `ch2_letters_yes` | Ch2 | *not read yet* | Wynstan's offer to teach letters |
| `ch2_lied_to_hrolf` | Ch2 | *not read yet* | after the monks fled |
| `ch2_old_man_left` | Ch2 | *not read yet* | the grey lay-brother at the gate (Cenwulf) |
| `ch2_old_monks_died` | Ch2 | *not read yet* | the old monks (thrall path) |
| `ch2_saved_old_man` | Ch2 | Ch3 | the grey lay-brother at the gate (Cenwulf) |
| `ch2_stopped_kolbeinn` | Ch2 | *not read yet* | the monk with the child |
| `ch2_told_eydis_charter` | Ch2 | Ch3 | shared the charter with Eydis |
| `ch2_translated_kind` | Ch2 | *not read yet* | Eydis and the monk |
| `ch2_translated_true` | Ch2 | *not read yet* | Eydis and the monk |
| `ch2_translated_wicked` | Ch2 | Ch5 | Eydis and the monk |
| `ch2_wynstan_dead_mother` | Ch2 | *not read yet* | the chapel answer |
| `ch2_wynstan_disarmed` | Ch2 | *not read yet* | the chapel answer |
| `ch2_wynstan_dont_remember` | Ch2 | *not read yet* | the chapel answer |

**Chapter 3 (`ch3_`)** (23 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `ch3_asked_hwita` | Ch3 | Ch3 | questions to Cenwulf in the pen |
| `ch3_asked_leofrun` | Ch3 | Ch3 | choice: "Tell me about Leofrun." |
| `ch3_asked_men` | Ch3 | Ch3 | choice: "The others. Father's men. Are any of them still alive?" |
| `ch3_asked_monastery` | Ch3 | Ch3 | choice: "How did you end up at St. Cuthred's?" |
| `ch3_asked_postern` | Ch3 | Ch3 | choice: "Who opened the postern, Cenwulf?" |
| `ch3_asked_search` | Ch3 | Ch3 | choice: "Did anyone come looking for me?" |
| `ch3_bluffed_geir` | Ch3 | *not read yet* | talked past the watchman (partial) |
| `ch3_caught_by_sigtrygg` | Ch3 | *not read yet* | Sigtrygg found you at the treeline |
| `ch3_fed_girl` | Ch3 | *not read yet* | gave bread to the miller's daughter in the pen |
| `ch3_gave_cloak` | Ch3 | *not read yet* | parting gift to Cenwulf |
| `ch3_gave_seax` | Ch3 | *not read yet* | parting gift to Cenwulf |
| `ch3_gave_silver` | Ch3 | *not read yet* | parting gift to Cenwulf |
| `ch3_hammer_traded` | Ch3 | Ch4, Ch5 | how you paid for Cenwulf without silver |
| `ch3_left_cenwulf_watched` | Ch3 | *not read yet* | watched the Frisian ship take him |
| `ch3_mail_off` | Ch3 | Ch4 | armour for the rescue |
| `ch3_mail_on` | Ch3 | Ch4 | armour for the rescue |
| `ch3_owes_sigtrygg` | Ch3 | *not read yet* | how you paid for Cenwulf without silver |
| `ch3_told_eydis` | Ch3 | *not read yet* | told Eydis about Cenwulf |
| `ch3_told_ring` | Ch3 | *not read yet* | questions to Cenwulf in the pen |
| `ch3_told_wynstan` | Ch3 | *not read yet* | the night talk with Wynstan |
| `ch3_wynstan_collared` | Ch3 | Ch4, Hub | the monk at the steading (thrall path) |
| `ch3_wynstan_no_collar` | Ch3 | *not read yet* | the monk at the steading (thrall path) |
| `ch3_wynstan_three_things` | Ch3 | Ch4 | the night talk with Wynstan |

**Chapter 4 (`ch4_`)** (47 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `ch4_arnbjorn_respect` | Ch4 | Ch5 | the jarl's notice afterwards |
| `ch4_arnbjorn_ring` | Ch4 | *not read yet* | the jarl's notice afterwards |
| `ch4_cenwulf_tells_wessex` | Ch4 | Ch5 | choice: "Tell them Aldric of Haldwick is alive. And that he knows." |
| `ch4_did_eydis` | Ch4 | Ch4 | camp visits before the Thing |
| `ch4_did_hrolf` | Ch4 | Ch4 | camp visits before the Thing |
| `ch4_did_market` | Ch4 | Ch4 | camp visits before the Thing |
| `ch4_did_sigtrygg` | Ch4 | Ch4 | camp visits before the Thing |
| `ch4_eydis_came` | Ch4 | Ch4 | Eydis kept watch at the ruins |
| `ch4_eydis_distraction` | Ch4 | *not read yet* | how you escaped when caught |
| `ch4_eydis_kissed` | Ch4 | *not read yet* | camp conversations |
| `ch4_eydis_told_leofrun` | Ch4 | *not read yet* | camp conversations |
| `ch4_fought_grim` | Ch4 | Ch4, Ch5 | how you escaped when caught |
| `ch4_heard_about_boy` | Ch4 | Ch4 | partial: heard "the boy" / heard the Wessex bargain |
| `ch4_heard_wessex` | Ch4 | Ch4 | partial: heard "the boy" / heard the Wessex bargain |
| `ch4_hinted_traitors` | Ch4 | Ch4 | choice: Their lords quarrel. Some would sell their own king for silver. |
| `ch4_hrolf_cold` | Ch4 | *not read yet* | Hrolf's ships |
| `ch4_hrolf_greeted` | Ch4 | *not read yet* | Hrolf's ships |
| `ch4_hrolf_suspects` | Ch4 | Ch4, Ch5 | Hrolf suspects you were listening |
| `ch4_kept_secret` | Ch4 | *not read yet* | choice: Tell no one. Not yet. |
| `ch4_met_cenwulf_jorvik` | Ch4 | Ch4 | Cenwulf found you in Jorvik (freed/bought only) |
| `ch4_open_facts` | Ch4 | Ch4 | your opening at the Thing |
| `ch4_open_peace` | Ch4 | Ch4 | your opening at the Thing |
| `ch4_open_war` | Ch4 | Ch4 | your opening at the Thing |
| `ch4_promised_gold` | Ch4 | *not read yet* | choice: Their churches are stuffed with gold. I've seen inside them. |
| `ch4_psalter_bought` | Ch4 | Ch4, Ch5 | the stolen psalter in the market |
| `ch4_psalter_left` | Ch4 | *not read yet* | the stolen psalter in the market |
| `ch4_psalter_tricked` | Ch4 | Ch5 | the stolen psalter in the market |
| `ch4_reached_for_seax` | Ch4 | *not read yet* | what you did when you saw Osric's face |
| `ch4_saw_messenger` | Ch4 | Ch4 | Hrolf's ships |
| `ch4_saw_ring_only` | Ch4 | Ch5 | caught: saw only the ring, not the face |
| `ch4_sigtrygg_asked_war` | Ch4 | *not read yet* | camp conversations |
| `ch4_sigtrygg_pressed` | Ch4 | *not read yet* | pressed Sigtrygg about the name |
| `ch4_spoke_burhs` | Ch4 | *not read yet* | choice: Their king has built burhs. Every wall is a summer lost. |
| `ch4_spoke_harvest` | Ch4 | *not read yet* | arguments you made |
| `ch4_spoke_hearth` | Ch4 | *not read yet* | arguments you made |
| `ch4_spoke_neighbours` | Ch4 | *not read yet* | choice: We have land here. The Saxons here are becoming our neighbours. |
| `ch4_stayed_still` | Ch4 | *not read yet* | what you did when you saw Osric's face |
| `ch4_stood_with_army` | Ch4 | Ch5 | your answer to Hrolf's challenge |
| `ch4_stood_with_sigtrygg` | Ch4 | Ch5 | your answer to Hrolf's challenge |
| `ch4_thing_silent` | Ch4 | Ch4, Ch5 | said nothing at the Thing |
| `ch4_told_cenwulf` | Ch4 | Ch4 | told Cenwulf what you saw at the bathhouse |
| `ch4_told_eydis` | Ch4 | Ch4, Ch5 | told Eydis what you saw at the bathhouse |
| `ch4_told_sigtrygg` | Ch4 | Ch4, Ch5 | told Sigtrygg what you saw at the bathhouse |
| `ch4_told_wynstan` | Ch4 | Ch4 | told Wynstan what you saw at the bathhouse |
| `ch4_turned_on_hrolf` | Ch4 | Ch4 | your answer to Hrolf's challenge |
| `ch4_wore_mail` | Ch4 | Ch4 | armour for the bathhouse |
| `ch4_wore_wool` | Ch4 | Ch4 | armour for the bathhouse |

**Chapter 5 (`ch5_`)** (34 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `ch5_asked_sigtrygg_wall` | Ch5 | *not read yet* | your answer to Hrolf's orders |
| `ch5_battle_both` | Ch5 | *not read yet* | the cry before the wall |
| `ch5_battle_odin` | Ch5 | *not read yet* | the cry before the wall |
| `ch5_battle_prayer` | Ch5 | *not read yet* | the cry before the wall |
| `ch5_did_eydis` | Ch5 | Ch5 | camp conversations |
| `ch5_did_river` | Ch5 | Ch5 | camp conversations |
| `ch5_did_sigtrygg` | Ch5 | Ch5 | camp conversations |
| `ch5_did_wynstan` | Ch5 | Ch5 | camp conversations |
| `ch5_eydis_close` | Ch5 | Ch5 | the night with Eydis |
| `ch5_eydis_night` | Ch5 | *not read yet* | the night with Eydis |
| `ch5_hammer_returned` | Ch5 | *not read yet* | Sigtrygg's almost-confession |
| `ch5_held_long` | Ch5 | Ch5 | how long you held after the collapse |
| `ch5_held_mid` | Ch5 | Ch5 | how long you held after the collapse |
| `ch5_held_short` | Ch5 | Ch5 | how long you held after the collapse |
| `ch5_named_hrolf` | Ch5 | *not read yet* | told Beornoth that Hrolf betrayed you |
| `ch5_scout_died` | Ch5 | *not read yet* | the scout Cuthwine's fate |
| `ch5_scout_soft` | Ch5 | *not read yet* | how you translated the scout |
| `ch5_scout_true` | Ch5 | *not read yet* | how you translated the scout |
| `ch5_sigtrygg_almost` | Ch5 | Ch5 | Sigtrygg's almost-confession |
| `ch5_spared_scout` | Ch5 | Ch5 | the scout Cuthwine's fate |
| `ch5_spoke_across_river` | Ch5 | Ch5 | talked to the Saxon sentry |
| `ch5_told_beornoth_aldric` | Ch5 | Ch5 | your name to Beornoth |
| `ch5_told_beornoth_silent` | Ch5 | Ch5 | your name to Beornoth |
| `ch5_told_beornoth_ulfr` | Ch5 | Ch5 | your name to Beornoth |
| `ch5_translate_kind` | Ch5 | *not read yet* | Eydis and Wynstan on the road |
| `ch5_translate_true` | Ch5 | *not read yet* | Eydis and Wynstan on the road |
| `ch5_translate_wicked` | Ch5 | *not read yet* | Eydis and Wynstan on the road |
| `ch5_village_claimed` | Ch5 | *not read yet* | the burned village |
| `ch5_village_left` | Ch5 | Ch5 | the burned village |
| `ch5_village_saved` | Ch5 | Ch5 | the burned village |
| `ch5_warned_hrolf` | Ch5 | *not read yet* | your answer to Hrolf's orders |
| `ch5_wynstan_name_aldric` | Ch5 | *not read yet* | the name for Wynstan's book |
| `ch5_wynstan_name_both` | Ch5 | *not read yet* | the name for Wynstan's book |
| `ch5_wynstan_name_ulfr` | Ch5 | *not read yet* | the name for Wynstan's book |

**Act I hubs (`hub_w_` winter, `hub_s_` spring)** (36 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `hub_s_books_remembered` | Hub | *not read yet* | Wynstan's anger (monastery burned) |
| `hub_s_books_sorry` | Hub | *not read yet* | Wynstan's anger (monastery burned) |
| `hub_s_books_war` | Hub | *not read yet* | Wynstan's anger (monastery burned) |
| `hub_s_cenwulf_done` | Hub | Hub | spring talks |
| `hub_s_eydis_done` | Hub | Hub | spring talks |
| `hub_s_message_aldric` | Hub | *not read yet* | reply to Cenwulf's token |
| `hub_s_message_none` | Hub | *not read yet* | reply to Cenwulf's token |
| `hub_s_message_wolf` | Hub | *not read yet* | reply to Cenwulf's token |
| `hub_s_pen_done` | Hub | Hub | spring talks |
| `hub_s_pen_mark` | Hub | *not read yet* | found Cenwulf's mark in the empty pen |
| `hub_s_promised_collar` | Hub | *not read yet* | promised to strike off Wynstan's collar |
| `hub_s_war_beside` | Hub | *not read yet* | what you told Eydis about the war |
| `hub_s_war_doubt` | Hub | *not read yet* | what you told Eydis about the war |
| `hub_s_war_peace` | Hub | *not read yet* | what you told Eydis about the war |
| `hub_s_wrote_aldric` | Hub | *not read yet* | the name Wynstan wrote for you |
| `hub_s_wrote_both` | Hub | *not read yet* | the name Wynstan wrote for you |
| `hub_s_wrote_ulfr` | Hub | *not read yet* | the name Wynstan wrote for you |
| `hub_s_wynstan_done` | Hub | Hub | spring talks |
| `hub_w_asked_finding` | Hub | *not read yet* | asked Sigtrygg about the night he found you |
| `hub_w_eydis_done` | Hub | Hub | winter talks |
| `hub_w_ice_lost` | Hub | *not read yet* | the stone-skimming on the ice |
| `hub_w_ice_watched` | Hub | *not read yet* | the stone-skimming on the ice |
| `hub_w_ice_won` | Hub | *not read yet* | the stone-skimming on the ice |
| `hub_w_kolfaxi_apple` | Hub | *not read yet* | the dusk walk |
| `hub_w_norns_change` | Hub | *not read yet* | Thorvald on fate |
| `hub_w_norns_christ` | Hub | *not read yet* | Thorvald on fate |
| `hub_w_norns_runes` | Hub | *not read yet* | Thorvald on fate |
| `hub_w_remembered_dog` | Hub | *not read yet* | what you remember |
| `hub_w_remembered_nothing` | Hub | *not read yet* | what you remember |
| `hub_w_remembered_ragnhild` | Hub | *not read yet* | what you remember |
| `hub_w_saga_corrected` | Hub | *not read yet* | Sigtrygg's saga of Arnor Foster-Son |
| `hub_w_saga_kept` | Hub | *not read yet* | Sigtrygg's saga of Arnor Foster-Son |
| `hub_w_sigtrygg_done` | Hub | Hub | winter talks |
| `hub_w_taught_kolbeinn` | Hub | *not read yet* | the dusk walk |
| `hub_w_thorvald_done` | Hub | Hub | winter talks |
| `hub_w_walk_done` | Hub | Hub | winter talks |

**SQ1 The Thrall's Bargain (`sq_thrall_`)** (10 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `sq_thrall_bought` | SQ:thrall | *not read yet* | choice: Buy her freedom from Sigtrygg, honestly, with your own silver. (15 sil |
| `sq_thrall_confessed` | SQ:thrall | *not read yet* | choice: "I did it. I freed her. Take the price from my share." |
| `sq_thrall_done` | SQ:thrall | Ch5, Hub, SQ:odin, SQ:cliffs | quest finished |
| `sq_thrall_freed` | SQ:thrall | SQ:thrall | choice: Free her tonight. Cut the collar, and take her to Jorvik yourself. |
| `sq_thrall_heard_osric` | SQ:thrall | *not read yet* | learned that Osric's reeve pays the Danes in silver and, when silver runs short, in people (Gytha came that way) |
| `sq_thrall_helped` | SQ:thrall | Hub, SQ:cliffs | helped Gytha (Act IV hook: Saewine knows the Haldwick sea-cave) |
| `sq_thrall_knows_dice` | SQ:thrall | SQ:thrall | choice: Pay the slave-dealer's boy at the bridge for what he knows. (2 silver) |
| `sq_thrall_knows_sick` | SQ:thrall | SQ:thrall | choice: Ask among the thralls at the well too, in English. |
| `sq_thrall_sold` | SQ:thrall | Hub, SQ:cliffs | choice: Sell her to Orm. A family sells better together, and they'll stay toge |
| `sq_thrall_told_children` | SQ:thrall | *not read yet* | choice: "I want to see them first. Before I talk price." |

**SQ2 Odin's Due (`sq_odin_`)** (11 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `sq_odin_blood` | SQ:odin | SQ:odin | choice: Wake Gytha. She works in the kitchen; there's a pig hung for the feast |
| `sq_odin_calm` | SQ:odin | *not read yet* | choice: (Say nothing. Let Thorvald read the signs.) |
| `sq_odin_captive_given` | SQ:odin | Hub | the captive Tidhelm was sacrificed |
| `sq_odin_caught` | SQ:odin | Hub | caught faking the sacrifice (Great Army -25) |
| `sq_odin_done` | SQ:odin | Ch3, Ch5, Hub | quest finished |
| `sq_odin_faked` | SQ:odin | Hub | faked the sacrifice and freed Tidhelm |
| `sq_odin_overeager` | SQ:odin | SQ:odin | choice: "Wolves! Odin sent his wolves in the night!" |
| `sq_odin_pointed` | SQ:odin | SQ:odin | choice: Point to the tracks in the snow. |
| `sq_odin_spoke_english` | SQ:odin | SQ:odin | choice: Speak to him in English. |
| `sq_odin_tracks_good` | SQ:odin | SQ:odin | choice: Do it properly: forepaws and hindpaws, the way a wolf really walks, al |
| `sq_odin_tracks_poor` | SQ:odin | SQ:odin | choice: Press a few forepaw marks by the byre door. Quickly, before anyone wak |

**SQ3 Bjarki's Blood-Feud (`sq_feud_`)** (11 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `sq_feud_arg_axe` | SQ:feud | SQ:feud | choice: Return his axe to his brothers, here, before the Thing. |
| `sq_feud_arg_law` | SQ:feud | SQ:feud | choice: "Bjarki made the challenge, under a roof at Yule, before the god-posts |
| `sq_feud_arg_witness` | SQ:feud | SQ:feud | choice: Call Thorvald the Godi, who spoke the holmgang law on the cloak. |
| `sq_feud_cleared` | SQ:feud | *not read yet* | the Thing cleared you of the feud |
| `sq_feud_done` | SQ:feud | Ch4, Ch5, Hub | quest finished |
| `sq_feud_fought` | SQ:feud | *not read yet* | choice: Meet all three brothers with iron at the ford. |
| `sq_feud_full` | SQ:feud | *not read yet* | the Thing ruled full wergild |
| `sq_feud_half` | SQ:feud | *not read yet* | the Thing ruled half wergild |
| `sq_feud_hrolf_witness` | SQ:feud | SQ:feud | choice: Call Hrolf Bone-Breaker himself, who watched from the rope. |
| `sq_feud_paid` | SQ:feud | *not read yet* | choice: Pay the wergild: 30 silver, before witnesses. |
| `sq_feud_thing` | SQ:feud | *not read yet* | choice: Take the feud to the Thing, and let the lawspeaker judge. |

**SQ4 The Boar of Hagwood (`sq_boar_`)** (7 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `sq_boar_bait` | SQ:boar | *not read yet* | choice: "I'll go in first and draw him. You take him on the spear." |
| `sq_boar_done` | SQ:boar | Ch2, Ch4, Ch5, Hub | quest finished |
| `sq_boar_rune_goose` | SQ:boar | *not read yet* | choice: Scratch the outline of a goose at the bottom, for Hallvard to cut. |
| `sq_boar_rune_name` | SQ:boar | *not read yet* | choice: Cut your own name under hers: "and Ulfr, her foster-son." |
| `sq_boar_siblings` | SQ:boar | *not read yet* | choice: "You're my sister, Eydis. That's the best thing I have. I won't risk i |
| `sq_boar_tracks` | SQ:boar | *not read yet* | choice: The deep slots by the stream. The edges are crisp and sharp: fresh. |
| `sq_boar_wind` | SQ:boar | *not read yet* | choice: Circle wide, and come at the thicket from downwind. |

**SQ5 Haldwick's Shadow (`sq_cliffs_`)** (12 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `sq_cliffs_ask_lord` | SQ:cliffs | SQ:cliffs | choice: Ask him about the old lord. The one before Osric. |
| `sq_cliffs_ask_night` | SQ:cliffs | SQ:cliffs | choice: Ask him about the night the hall burned. |
| `sq_cliffs_ask_now` | SQ:cliffs | SQ:cliffs | choice: Ask him about Haldwick now. About Osric. |
| `sq_cliffs_betrayed` | SQ:cliffs | *not read yet* | Wulfstan reported you (low Folk); Osric's riders came |
| `sq_cliffs_done` | SQ:cliffs | Ch5, Hub | quest finished |
| `sq_cliffs_fought` | SQ:cliffs | *not read yet* | fought Osric's men at the cliffs |
| `sq_cliffs_lantern` | SQ:cliffs | *not read yet* | heard Wulfstan: a lantern swung three times at the postern that night, a signal to the ships |
| `sq_cliffs_mail` | SQ:cliffs | SQ:cliffs | choice: Keep the mail on. If they catch you, you'll want it. |
| `sq_cliffs_met_wulfstan` | SQ:cliffs | SQ:thrall | met Wulfstan the fisherman |
| `sq_cliffs_patrols_learned` | SQ:cliffs | *not read yet* | choice: Stay silent. Thank him for the fish, and ask about the patrols on the  |
| `sq_cliffs_revealed` | SQ:cliffs | *not read yet* | told Wulfstan who you are (Oath-Token +1) |
| `sq_cliffs_told_gytha` | SQ:cliffs | *not read yet* | choice: "She lives. I've seen her. She grinds corn at a jarl's steading near J |

**SQ6 The Silver Hoard (`sq_hoard_`)** (11 flags)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `sq_hoard_dane` | SQ:hoard | SQ:hoard | choice: For the Dane: "The stones make the field Toki's. What is in his field  |
| `sq_hoard_done` | SQ:hoard | Ch5, Hub | quest finished |
| `sq_hoard_kept` | SQ:hoard | *not read yet* | choice: Keep it: "Buried silver with no clear owner belongs to the jarl. I tak |
| `sq_hoard_layers` | SQ:hoard | SQ:hoard | choice: Lift the cloak off the hurdle. Look at the hoard itself. |
| `sq_hoard_soft_words` | SQ:hoard | *not read yet* | choice: Soften it: "He says he fears you'll take what is his." |
| `sq_hoard_split` | SQ:hoard | SQ:hoard | choice: Split it: "The church's plate to the church. Hauk's silver to Hauk's b |
| `sq_hoard_stones` | SQ:hoard | SQ:hoard | choice: Walk the field's boundary, and look at the stones. |
| `sq_hoard_toki` | SQ:hoard | SQ:hoard | choice: Speak to Toki alone, away from the others. |
| `sq_hoard_true_words` | SQ:hoard | *not read yet* | choice: Translate it exactly: "He calls you pig-thieves." |
| `sq_hoard_village` | SQ:hoard | SQ:hoard | choice: For the village: "The silver was taken from Wealdham, and goes back to |
| `sq_hoard_widow` | SQ:hoard | SQ:hoard | choice: An old woman by the church door hasn't taken her eyes off you. |

### 6.4 Act II flags (to be extended by the Act II planner)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `a2_ashby_held` *(number 0–3)* | Ch 6 start, from `ch5_held_short/mid/long` | Ch 6: Aldric's salute line and the Ashby-reeve barks only; **no faction change** (the Crown reward was granted once, in Ch 5: prototype `ch5.js` afterWall, act1 P5) | How bravely you held the wall at Ashby |
| `a2_claimed_aldric` | Ch 6 | Ch 7, Ch 9, name | Said "I am Aldric, son of Eadwulf" |
| `a2_claimed_ulfr` | Ch 6 | Ch 7, Ch 8 | Said "I am Ulfr Sigtryggsson" |
| `a2_honest_with_eadric` | Ch 6 | Ch 9, Ch 10 | "I don't know any more, lord" (was `honest_with_eadric`) |
| `a2_identity_backed` | Ch 6 | Ch 7 | Wynstan or the charter backed your Saxon claim |
| `a2_baptized_true` | Ch 6 | trinkets, Ch 8, Ch 12, Ch 16 | Accepted baptism sincerely (was `baptized_true`) |
| `a2_baptized_false` | Ch 6 | trinkets, Ch 8, Ch 9 (Mass pickpocket), Act III | Faked baptism (was `baptized_false`) |
| `a2_baptism_refused` | Ch 6 | trinkets, Ch 8 | Refused baptism |
| `a2_lied_to_wynstan` | Ch 6 | Act III exposure check | Told Wynstan "Of course I meant it" |
| `a2_played_along` | Ch 7 | Ch 9 | Embraced Osric back (was `played_along`) |
| `a2_pushed_osric` | Ch 7 | Ch 9 | "Don't touch me" |
| `a2_osric_warned` | Ch 7 | Ch 7 poison timing, Ch 9 | Whispered "I saw the ring" (was `osric_warned`) |
| `a2_met_leofrun` | Ch 7 | SQ10 unlock | Met adult Leofrun |
| `a2_poison_trail` *(string: `steward` / `cold`)* | Ch 7 | Ch 9 | How far the poison trail went |
| `a2_eydis_captured` | Ch 8 | Ch 9, SQ15, Ch 13, Act IV | Took Eydis prisoner (was `eydis_captured`) |
| `a2_eydis_freed` | Ch 8 | Ch 9, SQ15, Ch 13 | Let her escape (was `eydis_freed`) |
| `a2_eydis_bargain` | Ch 8 | Ch 9, SQ15, Ch 13 | Traded captives for her retreat (was `eydis_bargain`) |
| `a2_beornoth_covered` | Ch 8 | Ch 9, SQ8 | Beornoth said "she slipped away" |
| `a2_eydis_witness` | Ch 8 | Ch 9 | Eydis will testify about Ashby (was `eydis_witness`) |
| `a2_stole_osric_charter` | Ch 9 | Ch 9 | Charter evidence from Osric's chests |
| `a2_witness` *(string: `cenwulf` / `ealhstan` / `eydis`)* | Ch 9 | Ch 9, Epilogue | Who testified |
| `a2_ring_how` *(string: `bribe` / `drinking` / `pickpocket`)* | Ch 9 | Ch 12 (you show the ring) | How you got the boar ring (item `boar_ring`) |
| `a2_champion_beaten` | Ch 9 | Ch 10 | Beat Waldric the Frank |
| `a2_saved_king` | Ch 10 | Act III, Act IV muster | Reached the King (Crown +15; was +30, C14) |
| `a2_saved_leofrun` | Ch 10 | Act III (she is with you), Ch 16 | Reached Leofrun |
| `a2_saved_wynstan` | Ch 10 | Act III, Ch 13 relics | Reached Wynstan and the monks (Church +25, Folk +10) |
| `a2_monks_died` | Ch 10 | Epilogue | Some monks died because you went elsewhere |
| `a2_knows_gate_leak` | Ch 10 | Ch 12 | Learned Osric sold the gate watch |
| `a2_horse_returned` | Ch 6 | — | Beornoth gives you a horse (Kolfaxi if not sacrificed) |
| `a2_cuthwine_vouched` | Ch 6 walk (if `ch5_spared_scout`; Crown +5) | Ch 7 witnesses, Ch 9 R3 | Cuthwine greeted you and vouched for you (the Crown +5 moved from Ch 5, act1 canon change 6) |
| `a2_tette_shielded` / `a2_tette_given_up` | Ch 7 (C7.5) | Ch 9 last word; Ch 10 Wynstan route | Shielded the herb-wife from the reeve (Crown −15, Folk +5) or gave her up (Crown +3, Folk −5) |
| `a2_hild_spared` | Ch 8 beat 3 (picket 2) | Ch 8 Scene 8; D1 talk 10 | Spared Eydis's shieldmaiden Hild (audit pass 2) |
| `a2_levy_enforced` / `a2_levy_defied` | Ch 8 beat 2, on the ride (C8.0) | Ch 8 ride back; B3; Ch 11 (Mildgyth has heard) | Backed the reeve's levy at Brueford (Crown +5, Folk −15) or sent the men home to the harvest (Crown −20, Folk +10) |
| `a2_memory_7` … `a2_memory_12` | B4 (Cyneburh memories #7–#12) | SQ10 questions 1–4; `a2_memory_9` opens the minster drain (Ch 10 Wynstan route) | Haldwick memories found in Act II (side-content 6.4); each also adds 1 to `memories` |
| `a2_leofrun_wants_marriage` *(proposed)* | Act II herb-garth talk | Ch 16 Leofrun's choice (act4 A4-27) | Proposed in act4 open question 8; delete this row if Q8 is rejected |
| `sq_relic_done`, `sq_relic_returned`, `sq_relic_prayed`, `sq_relic_danes` | SQ7 | trinket; Epilogue | The Bishop's Relic outcome |
| `sq_wager_done`, `sq_wager_won` | SQ8 | every later battle (Beornoth joins) | The Thegn's Wager |
| `sq_hostages_done`, `sq_hostages_protected`, `sq_hostages_reported`, `sq_hostages_ignored` | SQ9 | Act III (`sq_hostages_ignored` → Bersi spies for Hrolf in Ch 11) | The Danish Hostages |
| `sq_letters_done`, `sq_letters_told_truth`, `sq_letters_agent`, `sq_letters_betrayed` | SQ10 | Ch 9 evidence help, Ch 16 | Letters for Leofrun |
| `sq_hermit_done`, `sq_hermit_sobered`, `sq_hermit_threatened` | SQ11 | Ch 9 witness, Oath-Token | The Hermit Priest |
| `sq_border_done`, `sq_border_saxon`, `sq_border_dane`, `sq_border_split` | SQ12 | Epilogue | The Border Court |
| `sq_watch_done`, `sq_watch_protected`, `sq_watch_fled`, `sq_watch_left` | SQ-R1 (scheduled companion quest, audit pass 2; side-content 11.1) | Ch 9 Witan R2 (*The changed watch*), Ch 15 postern ravine patrol | The Changed Watch (Cenwulf's quest): Leodred protected (Crown +5), frightened off (Folk −2) or left |
| `sq_memleofrun_done`, `sq_memleofrun_ring` | Leofrun's memory (scheduled, side-content 11.2) | Ch 16 standoff (one extra line from Leofrun to Osric if `_ring`; no change to `a4_leofrun_knows_truth`) | Played Leofrun's memory of 867; `_ring`: she remembers the boar ring at the postern |

### 6.5 Act III flags (to be extended by the Act III planner)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `a3_camp_strength` *(number 0–8)* | Ch 11, activity C1 | Ch 13 (troop count) | Recruits and supplies gathered |
| `a3_fen_scouts` | Ch 11 | Ch 12, Ch 13 | Folk Honoured: fen-folk scout for you |
| `a3_camp_betrayed` | Ch 11 | Ch 13 | Folk low: the camp was betrayed once |
| `a3_baptism_exposed` | Act III (if `a2_baptized_false` and found out) | Church −30; Wynstan | Your fake baptism was discovered |
| `a3_knows_sigtrygg_truth` | Ch 12 | Ch 13–16 | Heard Sigtrygg's confession |
| `a3_sigtrygg_forgiven` | Ch 12 | Ch 13 (the Grey Ships), Ch 14, Ch 16 | Forgave him (was `sigtrygg_forgiven`) |
| `a3_sigtrygg_rejected` | Ch 12 | Ch 13, Ch 14 | Rejected but spared him (was `sigtrygg_rejected`) |
| `a3_sigtrygg_killed` | Ch 12 | Kinslayer ending; Eydis an enemy for good | Killed him (was `sigtrygg_killed`): Kin −60, Crown −10, Army +10, Folk −20 (C14, C15) |
| `a3_sigtrygg_captive` | Ch 12 | Ch 13 plea | Handed him to Eadric (was `sigtrygg_captive`): Crown +10, Kin −40 (C14) |
| `a3_flashback_seen` | Sigtrygg's flashback (thaw, forgive path only; scheduled, side-content 11.3) | Ch 14 last talk with Sigtrygg (one line); D1 talk 3 | Played the night he found you from his side (`bond.sigtrygg +1`) |
| `a3_pleaded_for_sigtrygg` | Ch 13 | Ch 14, Epilogue | Spoke for Sigtrygg when Eydis pleaded |
| `a3_sworn_to_eydis` | Ch 13 eve (plea option 3) | Ch 14 muster line, Ch 16 Eydis | Swore to Eydis to speak for Sigtrygg after the battle (bond.eydis +1, Kin −5; no Oath-Token, C18) |
| `a3_refugees_hidden` / `a3_refugees_turned_away` | Ch 11 beat 1 | C4 talk (Mildgyth), Ch 11 beat 10 (Folk) | Hid the Ottersey families at Sedgeholt against the King's order (Crown −20, Folk +10) or let Beornoth's men turn them back (Folk −5) |
| `a3_writ_torn` | Ch 13 speech (fourth register) | Ch 13 victory (Eadric's line), Ch 14 muster, Epilogue Eadric card | Tore up the King's writ to hang every Dane taken on the hill (Crown −25, Army +5) |
| `a3_told_leofrun_truth` / `a3_told_leofrun_disbelieved` | Ch 11 (key choice) or Ch 13 eve | A3-13 (Leofrun goes north), `a4_leofrun_knows_truth` | Told Leofrun about Osric and **she believed it** / told her and she did not believe it yet |
| `a3_truce_ambushed` | Ch 12 | Ch 13 | Hrolf's men attacked the truce |
| `a3_grey_ships_turned` | Ch 13 | Ch 14 | Sigtrygg's ships attacked Hrolf's flank |
| `a3_eydis_dueled_champion` | Ch 13 | Ch 16 | Eydis fought the champion for you |
| `a3_relics_carried`, `a3_fen_archers`, `a3_parley_success`, `a3_huscarls_held` | Ch 13 | Ch 14, Epilogue | Which ally events happened |
| `a3_leofrun_taken` / `a3_leofrun_went` | Ch 13 | Ch 15–16 | Why Leofrun is in Haldwick. She **went** (to confront Osric) only if `a2_saved_leofrun` **and** (`a3_told_leofrun_truth` **or** (`sq_letters_told_truth` **and** `bond.leofrun` ≥ 3)); otherwise she was **taken** (act3 A3-13) |
| `a3_wynstan_faith_broken` | SQ14 (failed or refused) | Ch 16, Epilogue | Wynstan's faith broke |
| `a3_wynstan_left` | Act III | Act IV, Epilogue | Wynstan left you |
| `sq_ferry_done`, `sq_ferry_recruited`, `sq_ferry_destroyed`, `sq_ferry_wulfmaer` | SQ13 | Ch 13 archers | The Ferryman's Toll |
| `sq_fever_done`, `sq_fever_stolen`, `sq_fever_traded`, `sq_fever_failed` | SQ14 | Wynstan | Fever in the Fens |
| `sq_eydis_done`, `sq_eydis_deserted`, `sq_eydis_spy` | SQ15 | Ch 13, Act IV | Eydis's Choice |
| `sq_coin_done`, `sq_coin_exposed`, `sq_coin_took_over`, `sq_coin_found_out` | SQ16 | Crown −30 if found out | The Coin of Two Kings |
| `sq_raven_done`, `sq_raven_killed`, `sq_raven_recruited` | SQ17 | shield-wall companion | The Raven-Feeder |
| `sq_gospel_done`, `sq_gospel_bought`, `sq_gospel_stolen` | SQ18 | Wynstan, trinket | The Heron Gospel |

### 6.6 Act IV and ending flags (to be extended by the Act IV planner)

| Flag | Set in | Read in | Meaning |
|---|---|---|---|
| `a4_allies_kin`, `a4_allies_army`, `a4_allies_crown`, `a4_allies_church`, `a4_allies_folk` | Ch 14 muster (faction Honoured+) | Ch 15 routes | Which factions sent help |
| `a4_muster_kin`, `a4_muster_army`, `a4_muster_crown`, `a4_muster_church`, `a4_muster_folk` *(numbers)* | Ch 14 map table (`MusterService.TakeSnapshot`, act4 2.1) | Ch 15–16 allies and routes; **Red Ground check (7.2 rule 1)** | The faction values when the route was chosen |
| `a4_fire_eydis`, `a4_fire_wynstan`, `a4_fire_beornoth`, `a4_fire_cenwulf`, `a4_fire_sigtrygg`, `a4_fire_asgeir`, `a4_fire_misfits` | D1 (act4 9.4) | D1 once-only; `a4_fire_misfits`: Morale +5 in Ch 15's first wall | Which campfire talks on the road north were heard |
| `a4_enemy_kin`, `a4_enemy_army`, `a4_enemy_crown`, `a4_enemy_church`, `a4_enemy_folk` | Ch 14 (faction Hostile or worse) | Ch 15 | Which factions work against you |
| `a4_haldwick_sword` | SQ19 (Wulfgar) | Ch 16 | You carry your father's sword |
| `a4_cenwulf_inside` | Ch 14 | Ch 15 postern opener | Cenwulf is inside the walls |
| `a4_route` *(string: `postern` / `seacave` / `sea` / `siege` / `parley` / `frontal`)* | Ch 14 map table | Ch 15, ending check | How you take Haldwick |
| `a4_leofrun_knows_truth` | Ch 15 start (derived) | Ch 16 | (`sq_letters_told_truth` **and** `bond.leofrun` ≥ 3) **or** `a3_told_leofrun_truth` (set only when she believed). Always true if `a3_leofrun_went` |
| `a4_eydis_together` | Ch 16 | Ch 16 | Fought Hrolf with Eydis |
| `a4_hrolf_dead` | Ch 16 | Epilogue | Hrolf is dead |
| `a4_osric_fate` *(string: `killed_by_you` / `king` / `church` / `exile` / `leofrun_killed` / `sigtrygg`)* | Ch 16 | ending check, Epilogue | Osric's fate |
| `a4_sigtrygg_died` | Ch 16 (Sigtrygg duel roll) | Epilogue | Sigtrygg died settling his debt |
| `a4_sigtrygg_roll` *(saved RNG stream, not a flag)* | the save's `rng` block (unity-technical-design 3.x) | Ch 16 Sigtrygg duel roll | The seed of the named random stream that decides `a4_sigtrygg_died`; listed here so the id is reserved |
| `a4_fell_in_duel` | Ch 16 death screen ("Let the saga end here") | ending check | Chose to fall to Hrolf |
| `a4_final_aldric` / `a4_final_ulfr` / `a4_final_both` | Ch 16 | ending check | "Who are you now?" |
| `a4_ending` *(string)* | after Ch 16 | Epilogue | Which ending (section 7) |
| `sq_oaths_done`, `sq_oaths_beorhtel`, `sq_oaths_twins`, `sq_oaths_wulfgar` | SQ19 | Oath-Tokens, Ch 15 | The Old Oaths |
| `sq_ships_done`, `sq_ships_outbid`, `sq_ships_blackmail`, `sq_ships_cenwulf_found`, `sq_ships_betrayed` | SQ20 | Ch 15 sea routes | Ships for Silver |
| `sq_runaway_done`, `sq_runaway_protected`, `sq_runaway_bait` | SQ21 | Ch 15 (easier siege) | Hrolf's Thrall |

### 6.7 Activity flags

Activities record completion per authored instance so the budget can be measured, e.g.
`hub_tafl_1` … `hub_tafl_3`, `hub_hunt_1` … `hub_hunt_3`, `hub_pictish_fort_done` (Act I);
`a2_tafl_1`, `a2_tafl_2`, `a2_farm_raid_1`, `a2_farm_raid_2` (Act II); `a3_task_1` … `a3_task_5`,
`a3_boat_raid_1` … `a3_boat_raid_3` (Act III); `a4_outpost_1`, `a4_outpost_2`, `a4_runestone_done`
(Act IV). Activity planners extend this list. Audit pass 2 adds two A1 talk flags with story
reads: `hub_w_verse_corrected` (W5 Hallbjorn; read in the Jarl ending) and `hub_s_raid_regret` (S4
Asgeir; Kin −1, Wynstan's trust +1); side-content 4.1 and 18.

### 6.8 Key items

| Item id | Name | Got in | Used in |
|---|---|---|---|
| `charter` | Haldwick Charter | Ch 2 archive | Ch 6, Ch 9, Ch 12 |
| `boar_ring` | Boar's-Head Ring | Ch 9 | Ch 9, Ch 12 |
| `thor_hammer` | Thor's Hammer Amulet | Ch 1 | trinket |
| `wooden_cross` | Wooden Cross | Wynstan (trust high) | trinket |
| `raven_feather` | Raven Feather | SQ2 | trinket |
| `boar_tusk` | Hagwood Boar Tusk | SQ4 | — |
| `mother_brooch` | Mother's Brooch | SQ10 (Leofrun gives it to you; defined in ENGINE but not yet used) | SQ10 memory puzzle, Epilogue |
| `hoard_arm_ring`, `bjarki_axe`, `wergild_receipt`, `brothers_axe` | (prototype items) | Act I | — |
| `saint_finger_bone` | Saint's finger-bone | SQ7 (returned) | trinket |
| `pilgrim_badge` | Pilgrim's badge | Bishop Aethelhard | trinket |
| `heron_gospel_leaf` | Heron Gospel leaf | SQ18 | trinket (was Psalter page, C3) |
| `freyja_boar_charm` | Freyja's boar charm | Eydis (romance or bond 4+) | trinket |
| `rune_bone` | Rune-carved bone | Thordis the volva | trinket |
| `grey_wolf_axe` | Grey Wolf | Sigtrygg (forgiven) or taken (killed) | weapon |
| `haldwick_sword` | Haldwick | Wulfgar (SQ19) | weapon |
| `bone_breaker_axe` | Bone-Breaker | after Ch 16 | weapon |

### 6.9 Aliases (old names that must not be used)

| Old name (source) | Canonical name |
|---|---|
| `has_charter` (dialogue-scripts) | `searched_archive` + item `charter` |
| `killed_bjarki` / `spared_bjarki` (dialogue-scripts) | `bjarki_dead` / `bjarki_spared` |
| `knows_leofrun_alive_rumour` (dialogue-scripts) | `knows_leofrun_alive` |
| `leofrun_bond` (dialogue-scripts) | `bond.leofrun` |
| `honest_with_eadric`, `baptized_true`, `baptized_false`, `played_along`, `osric_warned`, `eydis_captured`, `eydis_freed`, `eydis_bargain`, `eydis_witness` | the same with `a2_` |
| `sigtrygg_forgiven`, `sigtrygg_rejected`, `sigtrygg_killed`, `sigtrygg_captive` | the same with `a3_` |
| `leofrun_knows_truth` | `a4_leofrun_knows_truth` |

---

## 7. Endings

### 7.1 Inputs

| Input | Where it comes from |
|---|---|
| Faction values | `kin`, `army`, `crown`, `church`, `folk` after the Ch 16 Osric choice (its standing changes apply first) |
| Final answer | `a4_final_aldric` / `a4_final_ulfr` / `a4_final_both` |
| Route | `a4_route`; for the Red Ground also the map-table snapshot `a4_muster_*` (act4 2.1) |
| Key flags | `a3_sigtrygg_killed`, `a4_osric_fate`, `a4_fell_in_duel` |

Shorthand: Trusted = value ≥ 10; Honoured = value ≥ 40; Distrusted or worse = value ≤ −10;
Hostile or worse = value ≤ −40.

### 7.2 Exact unlock conditions (checked in this order; the first match wins)

| Order | Ending | Exact condition | Outcome |
|---|---|---|---|
| 1 | **The Red Ground** (tragic) | `a4_fell_in_duel` **OR** (`a4_route` = `frontal` **AND**, at the map-table snapshot, every `a4_muster_<faction>` < 75 **AND** at least three `a4_muster_<faction>` < 10) | You die in your father's hall (on the frontal route you kill Hrolf and die of your wounds at dawn). Leofrun buries you under the name she chooses. |
| 2 | **The Kinslayer** (dark) | `a3_sigtrygg_killed` **AND** `a4_osric_fate` = `killed_by_you` **AND** folk ≤ −10 | You rule Haldwick by fear. Eydis swears vengeance. Final shot: you alone at the high table, like Osric. |
| 3 | **The Hall of Two Peoples** (best) | `a4_final_both` **AND** kin ≥ 10 **AND** crown ≥ 10 **AND** folk ≥ 40 **AND** (church ≥ 10 **OR** army ≥ 10) | Danes and Saxons live together at Haldwick. Sigtrygg (if alive) grows old by your fire. Wynstan writes your story: the game is his chronicle. |
| 4 | **The Wolf Alone** | kin ≤ −10 **AND** crown ≤ 9 **AND NOT** `a4_final_both` | Both peoples reject you. You give Haldwick to Leofrun and sail west with your loyal misfits. |
| 5 | **Lord of Haldwick** | `a4_final_aldric` **AND** crown ≥ 40 | You rule as a Saxon ealdorman; whispers of "the Dane" follow you. Leofrun marries for love. |
| 6 | **Jarl of Haldwick** | `a4_final_ulfr` **AND** (kin ≥ 40 **OR** army ≥ 40) | Haldwick becomes a Danish jarldom; the king calls it treason and war will come again; your saga is sung in Jorvik. |
| 7a | **Lord of Haldwick (uneasy)** — fallback | none of 1–6 matched **AND** (`a4_final_aldric` **OR** (`a4_final_both` **AND** crown ≥ max(kin, army))) | As Lord, but the king grants Haldwick only under a royal reeve who watches you. |
| 7b | **Jarl of Haldwick (uneasy)** — fallback | none of 1–6 or 7a matched | As Jarl, but held by your own sword alone, with no Danish host behind you. |

Notes:
- The Hall (3) cannot overlap the Kinslayer (2) or the Wolf Alone (4): it needs opposite standings.
  The Kinslayer and the Wolf Alone **can** both be true (a player who killed Sigtrygg often has Kin
  and Crown low too); the Kinslayer is checked first, so the darker ending wins. Lord (5) and
  Jarl (6) cannot overlap because they need different final answers.
- The uneasy variants are epilogue variations of their parent ending, not new endings; they count
  as that ending for achievements.
- The Kinslayer needs a state that is reachable: killing Sigtrygg (Kin −60, Folk −20) and killing
  Osric, with Folk Distrusted or worse. The Act III and IV planners must keep at least one Folk −10
  route open (C15 lists the Folk costs).
- Rule 1 uses the **snapshot** (`a4_muster_*`, act4 2.1), not the final values: the frontal route is
  chosen at the map table, so "nobody behind you" is judged there. Rule 4 now means "neither side
  trusts you" (Kin Distrusted, Crown not Trusted) and excludes a player who answered "Both".

### 7.3 When the check runs

After the Ch 16 final answer (or, on the Red Ground paths, after Osric's fate on the frontal
route, or immediately when the player chooses "Let the saga end here" after dying to Hrolf).
The result is stored in `a4_ending` with one of: `lord`, `lord_uneasy`, `jarl`, `jarl_uneasy`,
`hall`, `wolf_alone`, `kinslayer`, `red_ground`.

### 7.4 The name on the stone (Red Ground)

Leofrun chooses: Name meter ≥ +3 → "Aldric, son of Eadwulf"; ≤ −3 → "Ulfr Sigtryggsson";
between, with `bond.leofrun` ≥ 3 → "Aldric, whom the Danes called Ulfr"; otherwise "Ulfr".

### 7.5 Reachability check (faction model v2, audit pass 2)

A headless model plays the prototype's Act I (24,000 random walks) and continues each state through
Acts II–IV with every choice, effect and condition in the design documents, then runs this resolver.
Random policy: every offered option equally likely; side quests taken with a per-run probability
between 20% and 95%. Act I bonds are clamped and halved to approximate C17.

| Ending | Random play (24,000 runs) | Reached by a strategy that aims at it |
|---|---|---|
| Red Ground | 3.4% (1.0% of it from the death screen) | 65% of 8,000 targeted searches; 69% of strict greedy runs |
| Kinslayer | 1.2% | 89% of targeted searches; 100% of strict greedy runs |
| Hall of Two Peoples | 8.6% | 100% of strict greedy runs |
| Wolf Alone | 3.8% | 81% of targeted searches; 100% of strict greedy runs |
| Lord / Lord (uneasy) | 19.8% / 20.5% | 100% / 100% |
| Jarl / Jarl (uneasy) | 29.9% / 12.8% | 100% / 84% |

Faction spread at the end of the game (random play): Crown Sworn 17%, Crown ≤ −10 10%; Folk median
46, Folk ≤ −10 10%; Kin ≤ −40 10%. Routes open at the map table: postern 40%, sea-cave 56%, sea 62%,
full siege 45%, parley 51%, frontal 100%. Re-run the model after any change to a faction number.

---

## 8. Twists and the order the player learns them

### 8.1 The secrets

| # | Secret | Truth | Hints (in order) | Confirmed | Flag when learned |
|---|---|---|---|---|---|
| 1 | Osric paid for the raid | Osric paid Hrolf and opened the postern himself | Prologue: boar ring close-up in the hall; ring at the postern; Hrolf: "Our friend paid for the whole litter". Ch 2: the charter dated a week before. Ch 3: "barred from the inside"; Osric took the chair in three days. SQ1: Osric pays tribute to the Danes. SQ5: a lantern swung three times at the postern | **Ch 4** bathhouse (seen); proven to the Witan in **Ch 9** | `knows_osric_traitor` |
| 2 | Leofrun is alive, and loves Osric | Raised as Osric's ward; remembers only a white dog | Ch 3 Cenwulf's rumour; SQ5 Wulfstan describes her | **Ch 7** | `knows_leofrun_alive` (rumour), `a2_met_leofrun` |
| 3 | Hrolf wants Ulfr dead | Osric told him to "finish what we began" | Ch 1 Hrolf: "So do I"; Ch 4 overheard | **Ch 5** the wall steps back | `heard_finish_it`, `captured_by_beornoth` |
| 4 | Osric sold the Cyneburh gate watch | The same trick as Haldwick | Ch 7 the steward near the gate captain; Ch 9 Osric too calm | **Ch 10** | `a2_knows_gate_leak` |
| 5 | **Sigtrygg was there and took the silver** | He sailed with Hrolf, took 30 pieces, and then could not let the boy die | Prologue: "Your friend paid for the father" (he knew of the payment); 871 montage: he tells the boy "children dream"; Ch 1 fireside: he goes quiet about Haldwick; Ch 3 buy route: "Stories. Hm."; winter hub: the night he found you; activity A3 tafl memories; Ch 5 the almost-confession | **Ch 12** | `a3_knows_sigtrygg_truth` |
| 6 | The postern | The way your family was destroyed becomes the way you take it back | Ch 3 Cenwulf: "When you come home, we'll be waiting"; SQ19 Wulfgar | **Ch 14** (map table, Oath-Tokens 4+), played **Ch 15** | `a4_route` = `postern` |
| 7 | Wynstan's chronicle | The whole game is the book Wynstan writes | Ch 2 letters offer; spring hub "the name Wynstan wrote for you"; Ch 5 "the name for Wynstan's book" | **Epilogue**, Hall of Two Peoples (other endings show only his saga or epitaph) | — |

### 8.2 Order of discovery on the critical path

1. Prologue: the ring (seen twice), Hrolf's "our friend paid" line, Sigtrygg's reply.
2. Ch 2: the charter.
3. Ch 3: the postern was opened from inside; Leofrun may live.
4. Ch 4: **Osric is the traitor** (twist 1).
5. Ch 5: **Hrolf wants you dead** (twist 3).
6. Ch 7: **Leofrun is alive and loves Osric** (twist 2).
7. Ch 9: the Witan hears the proof; Osric escapes judgment by demanding combat.
8. Ch 10: **Osric sold the gate watch** (twist 4).
9. Ch 12: **Sigtrygg's truth** (twist 5), the heart of the game.
10. Ch 14–15: **the postern** (twist 6).
11. Epilogue: **Wynstan's chronicle** (twist 7, best ending).

### 8.3 Spoiler rules

- Osric's face is never shown under the hood before Ch 4. His voice as the hooded man is a whisper.
- No character states Sigtrygg's part before Ch 12 on any branch. Hints must be deniable.
  Journal and codex entries must not spoil it (Sigtrygg's codex text changes only after Ch 12).
- Side quests may deepen a secret but never confirm it early. SQ5 may describe Leofrun but not
  show her, and Wulfstan's lantern signal stays a mystery until Ch 4; SQ1 may reveal that Osric
  pays the Danes in silver and people, but not that he paid for the raid.
- Loading screens and tips must not mention later twists.

---

## 9. Naming and originality rules

The game is inspired by Viking-age dramas but is fully original.

1. **Never use** these names or lines, in any spelling: Uhtred, Bebbanburg, Ragnar, Brida, Alfred,
   Ravn (and not its Old Norse form "Hrafn" as a person's name), Leofric, Finan, Sihtric, Aethelflaed,
   "Destiny is all", "wyrd bid ful araed" (in any spelling or translation).
2. **Also avoid** the names of other principal characters from the drama that inspired the game,
   even where they are real historical names: Aethelwold, Hild, Beocca, Steapa, Skade, Gisela,
   Haesten, Kjartan, Sven One-Eye, Odda. Real kings of Wessex do not appear as characters; Wessex
   is ruled by the invented King Eadric. Historical people may be mentioned only as background.
3. **Allowed:** historical places and peoples (Wessex, Northumbria, Mercia, Jorvik, the Great
   Heathen Army, Frisians, Picts), Norse gods, Christian saints in general, real rivers.
4. **Invented places stay invented:** Haldwick, Cyneburh, St Cuthred's, Ashby Ridge, Wealdham,
   Hagwood, Brueford, Thornford, Hartsey, Swanholm, Holm, Stowmere, Whitestone Hill, Frisa-wic.
   Do not model Haldwick on any real or televised coastal fortress, and do not recreate a specific
   existing game's levels, characters or look.
5. **How to make new names.** Saxon names are two Old English elements (Ead-, Wulf-, Cyne-, Ceol-,
   Beorht-, Wil-, Mild-, -ric, -wine, -stan, -mund, -gyth, -burh). Norse names are single Old Norse
   names with an epithet where useful (Toki Half-Hand, Hauk Barley-Beard). Check every new name
   against rules 1–2 and against this cast list (one name, one person).
6. **Canon lines that are ours** and may recur: "The sharp end belongs to the other fellow." /
   "This one has wolf's eyes." / "Mercy is a luxury. Be sure you can afford it." / "A Saxon
   wearing a Dane's skin." / "Smile, nephew. Everyone's watching." / "Who are you now?" No
   signature motto about fate or destiny; characters talk about the Norns, God and luck in their
   own words.
7. **Ids** follow section 1.1 and section 3; flags follow section 6.1.
