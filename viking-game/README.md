# The Wolf of Two Bloods

A story-driven Viking action game set in 9th-century England. The hero is born Saxon
and raised Dane. Inspired by Viking-age dramas, with an original story and characters.

> This folder is separate from the Bumper Party! Roblox game in the rest of this repo.

## Documents

| File | What's in it |
|---|---|
| `README.md` (this file) | Premise, characters, factions, chapter list, endings |
| [`storyline.md`](storyline.md) | The full 10-hour storyline: factions and tiers, Oath-Tokens, the Name meter, the Prologue, Acts I–IV (16 chapters), 21 side quests, 6 endings, playtime table, twists |
| [`dialogue-scripts.md`](dialogue-scripts.md) | Full scripts for the 10 key scenes, with choices and faction effects |
| [`combat-and-skills.md`](combat-and-skills.md) | Combat, shield-wall battles, skill trees, faith trinkets, difficulty |
| [`design/`](design/README.md) | The Unity (third-person 3D) build plan: story bible, playtime budget (482 min critical path, about 757 typical, 900–941 completionist), world and hubs, mission designs for all four acts and the endings, side content, cutscene and dialogue master list, Unity technical design, asset list and production roadmap. Start with [`design/README.md`](design/README.md); where it differs from the files above, the design folder is the current plan |

## Premise

**Aldric** is the 8-year-old son of Ealdorman Eadwulf of **Haldwick**, a fortress on the
Northumbrian coast. One night someone opens the postern gate and Danes pour in. The
warlord **Hrolf** kills Eadwulf, but the jarl **Sigtrygg the Grey** stops Hrolf killing
the boy and raises him as his own son, **Ulfr**.

Fifteen years later Ulfr learns that his uncle **Osric** paid for the raid to take
Haldwick, and that Osric raised Aldric's little sister **Leofrun** as his own ward. To get
revenge and win back his home, Aldric has to move between the Danish world that raised him
and the Saxon kingdom he was born into. Along the way he finds out that his foster father
also had a hand in his father's death.

**Playtime:** about 7.5 hours of main story, 3.5–5 hours of side quests (about 11–13 hours
in total).

## Characters

| Character | Who they are |
|---|---|
| **Aldric / Ulfr** | The hero. Born Saxon, raised Dane. |
| **Sigtrygg the Grey** | Danish jarl and foster father. Loving, and complicit in the murder. |
| **Eydis** | Sigtrygg's daughter: shieldmaiden, foster sister, possible romance |
| **Hrolf Bone-Breaker** | Danish warlord who killed Eadwulf. Main Danish villain. |
| **Bjarki** | Hrolf's nephew. The first duel. |
| **Osric** | Uncle and usurper of Haldwick. Main Saxon villain. |
| **Leofrun** | Aldric's sister, raised by Osric |
| **King Eadric** | King of Wessex. Clever and hard to read. |
| **Brother Wynstan** | Sharp-tongued monk, companion and chronicler |
| **Beornoth** | Gruff Wessex thegn who becomes an ally |
| **Cenwulf** | Eadwulf's old shield-man. Recognizes Aldric by his scar. |
| **Bishop Aethelhard** | Bishop at Eadric's court |
| **Father Ealhstan** | Hermit priest who wrote Osric's forged charter |

## Factions (standing −100 to +100)

| Faction | Who |
|---|---|
| **Kin** | Sigtrygg's household |
| **Great Army** | The wider Danish host, led by Hrolf |
| **Crown** | King Eadric and Wessex |
| **Church** | Bishops, monks, monasteries |
| **Folk** | Common people, Saxon and Danish |

Tiers: Blood-Enemy (≤−75) · Hostile · Distrusted · Neutral · Trusted (+10) ·
Honoured (+40) · Sworn (+75).

**Extra trackers:** Oath-Tokens (0–5; your father's surviving retainers) and the **Name**
meter (Aldric ↔ Ulfr).

## Chapter list

| Act | Ch | Title | Key choice |
|---|---|---|---|
| Prologue | — | The Night of Wolves | What the boy says to Sigtrygg; at age 16, spare or kill the Saxon boy |
| I: The Wolf | 1 | Ulfr Sigtryggsson | Holmgang with Bjarki: kill, spare or lose |
| | 2 | The Monastery Raid | Free the monks, burn the monastery, or take Wynstan as a thrall. Find the charter. |
| | 3 | The Old Man in Chains | Free, buy or abandon Cenwulf |
| | 4 | The Spear-Thing | Overhear Hrolf and Osric (stealth) |
| | 5 | The Ford at Ashby Ridge | Scripted betrayal; captured by the Saxons |
| II: The Saxon Court | 6 | Heathen in a Christian Hall | Claim Saxon or Danish identity; accept, refuse or fake baptism |
| | 7 | The Ealdorman's Welcome | How to answer Osric in public; meet Leofrun; poisoning plot |
| | 8 | The King's Errand | Capture Eydis, free her, or bargain with her |
| | 9 | Proof | Gather charter, witness and ring; trial by combat |
| | 10 | Twelfth Night | Save the King, Leofrun, or Wynstan and the monks |
| III: The Broken Winter | 11 | The Fen Kingdom | Hub: rebuild, side quests |
| | 12 | Sigtrygg's Truth | Forgive, reject, kill or hand over Sigtrygg |
| | 13 | The Whitestone Hill | Huge battle; allies arrive depending on standing |
| IV: Haldwick | 14 | The Road North | Who joins your army |
| | 15 | The Siege of Haldwick | Postern, sea-cave, sea assault, full siege, parley or frontal assault |
| | 16 | Blood Price | Duel Hrolf; decide Osric's fate; "Who are you now?" |

## Endings

| Ending | Main requirement |
|---|---|
| **Lord of Haldwick** | Crown Honoured or higher, Name = Aldric |
| **Jarl of Haldwick** | Kin or Great Army Honoured or higher, Name = Ulfr |
| **The Hall of Two Peoples** (best) | Kin AND Crown Trusted or higher, Folk Honoured or higher, Name = Both |
| **The Wolf Alone** | Kin and Crown both Distrusted or worse |
| **The Kinslayer** (dark) | Killed Sigtrygg and Osric, Folk Hostile |
| **The Red Ground** (tragic) | Frontal assault with no allies, or losing the final duel |
