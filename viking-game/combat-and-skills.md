# The Wolf of Two Bloods: Combat, Shield-Wall and Skill Tree Design

This document covers three systems:
1. **Combat:** one-on-one and small-group melee, duels and stealth
2. **The Shield-Wall:** large set-piece battles
3. **Skill Trees:** how the hero grows, and how that ties into the Dane and Saxon
   identity and the faction standings

All numbers are **starting values for testing**. They will change during balancing.

---

## Design pillars

1. **Weighty, not flashy.** Every swing should feel heavy. Fights are short and brutal,
   and a few good hits decide them, not long combos.
2. **The shield is your life.** Shields block, bash, break and form walls. Losing your
   shield should feel like losing your armour.
3. **Two ways to fight.** Danish style is aggressive, about breaking the enemy's guard.
   Saxon style is disciplined, about patience and counters. The player mixes them, and
   that mix *is* the character.
4. **Your choices show up in combat.** Faction standing changes who fights for you, who
   ambushes you, and which skills you can learn.

---

# PART 1: COMBAT

## 1.1 Controls

| Action | Controller | Keyboard and mouse | Notes |
|---|---|---|---|
| Light attack | R1 / RB | Left click | Fast and cheap on stamina |
| Heavy attack | R2 / RT (hold to charge) | Hold left click | Slow. Breaks guards and chips shields. |
| Block (raise shield) | L1 / LB (hold) | Hold right click | Drains stamina when hit |
| Parry | L1 / LB (tap, timed) | Tap right click | A small timing window. A perfect parry staggers the enemy. |
| Shield bash | L1 + R1 | Right click + left click | Pushes back, interrupts, opens guards |
| Kick | Circle / B | F | Knocks back enemies who aren't blocking. Can push them off ledges. |
| Dodge / sidestep | X / A | Space | A short step rather than a roll, because you're in mail |
| Valour ability | L2 + face button | Q / E / R | Spends the Valour meter (see 1.4) |
| Lock on | R3 | Middle click | |
| Throw | L2 + R2 | G | Throwing axe or spear, if you're carrying one |

## 1.2 Core stats

| Stat | Start | What it does |
|---|---|---|
| **Health** | 100 | You die at 0. Food or a rest at camp restores it, and healing doesn't happen in combat by default. |
| **Stamina** | 100 | Every attack, block and dodge costs stamina. At 0 you're **Winded**: slow and unable to block for 2 seconds. |
| **Shield Integrity** | 100 (wooden round shield) | Each blocked hit chips it, and heavy hits chip it more. At 0 the **shield shatters**. |
| **Valour** | 0 → 100 | Builds when you land hits, parry, or kill. Spent on special abilities. |

### Stamina costs (starting values)
| Action | Cost |
|---|---|
| Light attack | 10 |
| Heavy attack | 25 |
| Block a light hit | 8 |
| Block a heavy hit | 20 |
| Perfect parry | 0, and you get +10 back |
| Dodge | 15 |
| Shield bash | 15 |

Stamina regenerates at 20 per second when you're not attacking or blocking, and at
half speed while your shield is raised.

## 1.3 Shields

Shields are one of the most important parts of the game.

- **Shields break.** A wooden round shield takes about 6–8 heavy axe hits before it
  shatters.
- **You can carry 1 spare shield** on your back. Swapping takes 2 seconds and leaves you
  exposed.
- If your shield breaks and you have no spare, you fight one-handed, or pick up a
  shield from the ground or take one from a fallen enemy.
- **Dane axes can hook shields.** A heavy attack with a Dane axe pulls the target's
  shield down for 1 second, leaving them open.
- **Shield types:**

| Shield | Integrity | Weight | Special |
|---|---|---|---|
| Linden round shield | 100 | Light | The standard shield |
| Hide-covered round shield | 140 | Medium | Resists arrows better |
| Iron-rimmed shield | 180 | Heavy | Bashes do +50% stagger |
| Painted war shield (unique) | 160 | Medium | +10% morale to nearby allies in the shield-wall |
| Sigtrygg's shield (story reward) | 200 | Heavy | Perfect parries restore +5 integrity |

## 1.4 Valour (the special meter)

Valour fills through good play: +5 per hit landed, +15 per perfect parry, +20 per kill,
and +10 when you break an enemy shield. Abilities cost **25, 50 or 100** Valour
depending on how strong they are. **Which abilities you have depends on your skill
trees** (see Part 3).

Examples:
- **Wolf's Howl** (Danish, 25): nearby weak enemies flinch, and you get +20% damage for
  5 seconds.
- **Hold Fast** (Saxon, 25): for 5 seconds, blocking costs no stamina.
- **Blood-Eagle Strike** (Danish, 100): a brutal finisher that instantly kills a
  non-boss enemy at low health. Nearby enemies may flee.
- **Saint's Shield** (Saxon, 100): for 6 seconds you can't be staggered and every block
  is a perfect parry.

## 1.5 Wounds

Heavy hits have a chance to cause a **Wound**. Wounds stay until you treat them. They
make injuries feel real and give healing and rest a purpose.

| Wound | Cause | Effect | Treatment |
|---|---|---|---|
| **Bleeding** | Blade hits | Lose 1 HP per second until bandaged | A bandage, which takes 3 seconds and works in combat |
| **Cracked ribs** | Bashes, falls, blunt weapons | Stamina regen −30% | Rest at camp |
| **Broken shield arm** | Blocking a heavy hit with less than 20 stamina | Shield Integrity effectively halved | A healer (monk, völva or village healer) |
| **Lame leg** | Low sweeps, falls | Dodge costs double | A healer |
| **Head blow** | Heavy hits to an unhelmeted head | Screen blurs and the lock-on breaks briefly | Rest at camp |

**Faction link:** Church healers (monks) are free if Church standing is Trusted or
higher. A völva (Danish seeress) heals for free if Kin is Trusted or higher. Folk
healers in villages charge less if Folk is high.

## 1.6 Weapons

Each weapon type plays differently, and some are linked to a skill tree.

| Weapon | Hands | Speed | Damage | Reach | Special | Linked tree |
|---|---|---|---|---|---|---|
| **Sword** | 1 + shield | Fast | Medium | Medium | Best parry window (+20%) | Thegn |
| **Bearded axe** | 1 + shield | Medium | Medium-High | Short | Heavy attack hooks shields | Wolf |
| **Dane axe** | 2 (no shield) | Slow | Very High | Long | Hooks shields, can cleave 2 enemies | Wolf |
| **Spear** | 1 + shield, or 2 | Medium | Medium | Very Long | Keeps enemies at range; best weapon in the shield-wall | Thegn |
| **Seax** (long knife) | 1 (off-hand) | Very Fast | Low | Very Short | Silent stealth takedowns; fast stabs in close fights | Two-Tongued |
| **Hunting bow** | 2 | Slow | Medium | Ranged | Draw and hold to aim; arrows can be picked up again | Two-Tongued |
| **Throwing axe / javelin** | Thrown | — | High | Ranged | You carry 2–4. Good for opening a fight or hitting a gap in a wall. | Any |

**Quality tiers:** Rusty → Common → Fine → Masterwork → Legendary (named, unique).

Some **legendary weapons** are tied to the story:
- **"Haldwick"**, your father's sword: found in Act IV. +25% damage against Osric's men.
- **"Grey Wolf"**, Sigtrygg's axe: given to you if you forgive him, or taken if you kill
  him.
- **"Bone-Breaker"**, Hrolf's axe: taken after the final duel.

## 1.7 Armour

Armour reduces damage but increases stamina costs, so heavier armour is a trade-off.

| Armour | Protection | Stamina cost modifier | Notes |
|---|---|---|---|
| Wool tunic | 5% | ×1.0 | Best for stealth, quiet |
| Padded gambeson | 15% | ×1.05 | Standard armour for the fyrd and raiders |
| Mail shirt | 30% | ×1.15 | Noisy. Guards hear you more easily. |
| Long mail (knee-length) | 40% | ×1.25 | Thegn and jarl armour |
| Lord's mail (unique) | 45% | ×1.2 | Act IV reward |

**Helmets:** an open-faced helmet gives +10% protection. A spectacle helmet gives +15%
and prevents head-blow wounds, but narrows your view slightly.

## 1.8 Group combat rules

- On Normal difficulty, **at most 2 enemies attack at once**. The others circle,
  shout or throw things. On Hard this goes up to 3.
- Enemies **flank**. Keeping your back to a wall or a tree is a real tactic.
- **Morale in small fights:** if you kill the leader or 50% of a group, the weaker
  members may flee or surrender. Sparing the ones who surrender: `Folk +2`. Killing
  them: `Great Army +1` (it impresses the Danes).
- **Companions** fight alongside you. Each has a combat role (see 2.6) and can be
  given simple orders: Attack my target, Hold position, Fall back.

## 1.9 Enemy types

### Saxon enemies
| Enemy | Behaviour | How to beat them |
|---|---|---|
| **Fyrdman** (farmer-soldier) | Weak, nervous. Flees easily. | Intimidate with Wolf's Howl, or break their morale |
| **Saxon spearman** | Keeps distance and pokes | Close the gap with a dodge, or hook the spear aside |
| **Thegn** | Sword and shield, disciplined, parries | Heavy attacks to break the guard, or bait his parry |
| **Huscarl** (royal guard) | Long mail and a Dane axe | Dodge, then punish his slow recovery |
| **Saxon archer** | Stays at the back | Throwing axe, or flank behind cover |
| **Priest with a relic** | Buffs nearby Saxons | Kill or silence him first, though killing priests costs `Church -5` |

### Danish enemies
| Enemy | Behaviour | How to beat them |
|---|---|---|
| **Raider** | Aggressive, wild swings | Parry and counter |
| **Shieldmaiden** | Fast, uses lots of feints | Watch for the real attack and don't block too early |
| **Berserker** | Ignores pain, unblockable charge attacks | Dodge the charge, then hit him while he recovers. He doesn't stagger. |
| **Hirdman** (jarl's guard) | Heavy, uses shield hooks | Keep stamina high and use your own bashes to keep space |
| **Danish bowman** | Fires in volleys with others | Shield up and advance in cover |
| **Godi** (pagan priest) | Chants to buff berserkers | Interrupt the chant with a throw or a bash |

### Other enemies
| Enemy | Where | Notes |
|---|---|---|
| **Fen outlaw** | Act III | Fights dirty: throws mud to blind you, sets traps |
| **Frankish mercenary** | Act II | Heavy armour, very skilled, uses a long sword |
| **Wolves** | Wilderness | Packs of 3–5 that circle and attack from behind |

## 1.10 Boss fights

| Boss | Chapter | Arena | Mechanics |
|---|---|---|---|
| **Bjarki** | Ch 1 (holmgang) | A cloak pegged to the ground | Holmgang rules (see 1.11). Bjarki is fast but reckless. He overcommits after 3 missed attacks. |
| **The Frankish Champion** | Ch 9 (trial by combat) | Royal courtyard, crowd all around | Phase 1: sword and shield, near-perfect parries. Phase 2 (shield broken): two-handed sword, huge reach. **Weakness:** he tires, and stamina drain attacks work well. |
| **The Raven-Feeder** | Side quest, Act III | A foggy marsh with deep mud | A berserker who vanishes in the fog and attacks from behind. Listen for his chanting to find him. Can be talked down in Norse instead of fought (see side quests). |
| **Hrolf Bone-Breaker** | Ch 16 (finale) | Haldwick's burning hall | **Phase 1:** axe and shield, hooks your shield constantly. **Phase 2 (half health):** throws his shield away and uses the Dane axe two-handed; burning beams fall. **Phase 3 (low health):** berserk, with unblockable attacks only. If Eydis fights with you, she draws his attention. |
| **Osric** (optional) | Ch 16 | The solar | Osric isn't a real warrior. If it comes to a fight, he goes down in a few hits, but he holds a hostage, so this is a **timing and positioning challenge**, not a fight. |

## 1.11 Holmgang (formal duels)

Holmgang is a special Danish duel mode. It's used in Chapter 1 and some side quests.

**Rules:**
- The arena is a **cloak** (about 3 × 3 metres) pegged to the ground, with a boundary
  rope around it.
- Each fighter has **3 shields**. When one breaks, a second steps in and hands over the
  next one, and the fight pauses for 3 seconds.
- **Stepping off the cloak with one foot** = "retreat" (you lose honour, `Kin -5`).
  **Both feet** = "fleeing" (you lose the duel and suffer major dishonour).
- The duel ends at **first blood** (one heavy wound), at death, or when one fighter
  **yields**.
- Once the duel is won, the player chooses: **kill, spare, or make them pay a ransom**
  (silver, 3 marks).

**Why it's fun:** the small space and limited shields mean you have to manage your
position and your shields, not just your health.

## 1.12 Stealth

Stealth is used in missions like the Chapter 3 rescue, the Chapter 4 eavesdropping and
the Haldwick infiltration.

- **Visibility meter:** shadows, crouching and light armour lower it. Torches, mail and
  running raise it.
- **Noise:** mail is loud. Wool is quiet. You can **take off your mail** before stealth
  missions, which is a real trade-off if the mission goes wrong.
- **Seax takedown:** a silent kill from behind. Grabbing an enemy and choking them out
  instead is a non-lethal takedown: slower, but `Folk +1` when used on Saxon guards.
- **Detection:** guards first get Suspicious (yellow), then Searching (orange), then
  Alert (red). At Alert, reinforcements may come.

### The language bluff (a unique mechanic)
Because the hero speaks both Norse and English, he can **talk his way past guards**.
- Danish guards: bluff in Norse ("Hrolf sent me").
- Saxon guards: bluff in English ("The ealdorman wants me").
- Success depends on the **Speech skill**, your **standing** with the guards' faction,
  and **what you're wearing** (Danish mail in a Saxon hall is a bad idea).
- Failing a bluff raises the alarm to Searching straight away.

---

# PART 2: THE SHIELD-WALL

## 2.1 Overview

The shield-wall is the signature battle mode: huge set-piece battles where two lines of
locked shields grind into each other. The player is **inside the line**, fighting while
also giving commands.

**Battles that use this system:**

| Battle | Chapter | Size | Special |
|---|---|---|---|
| Training wall (tutorial) | Prologue (age 16) | Small | Teaches the basics |
| Raid on a Pictish fort | Ch 1 (flashback) | Small | Uphill fight |
| **Ford at Ashby Ridge** | Ch 5 | Large | **Scripted betrayal**: your flank collapses on purpose |
| Somerset river skirmish | Ch 8 | Small | Eydis's band; can be resolved without a full fight |
| **The Whitestone Hill** | Ch 13 | Huge | Biggest battle. Faction allies arrive as events. |
| **Siege of Haldwick** | Ch 15 | Large | A siege variant (see 2.8) |

## 2.2 Battle phases

1. **Deploy (before the battle):** choose the formation, where your companions stand
   and what tactic to open with. You see the enemy line and the terrain.
2. **Clash:** the walls meet. This is the main shield-wall gameplay (see 2.3–2.5).
3. **Break:** one wall breaks. The battle turns into open melee using normal combat.
4. **Rout or Rally:** the losing side flees or rallies. The player can **chase** them
   (more kills, `Great Army +`) or **let them go** (`Folk +`, `Church +`).

## 2.3 The meters

| Meter | Shows | When it reaches 0 |
|---|---|---|
| **Line Strength** (yours) | How solid your wall is: men alive and shields up | Your wall **breaks**. Chaotic melee, at a disadvantage. |
| **Enemy Line Strength** | The same for the enemy | Their wall breaks, and you surge forward |
| **Morale** (both sides) | Courage | At 25%, men start to drop out of the line. At 0, **rout**. |
| **Push Bar** | Which wall is being shoved back | When pushed far enough, the losing wall is pushed off a ridge, into a river or into its own rear ranks, and takes big damage |

## 2.4 What the player does in the wall

The camera moves in tight: you're shoulder to shoulder with your men, with the enemy
shields an arm's length away.

| Action | Control | Effect |
|---|---|---|
| **Brace** | Hold block | Absorb the enemy's push. Costs stamina. |
| **Heave** | Tap attack **on the beat** | Your line shouts "HEAVE!" in rhythm. Pressing on the beat pushes the Push Bar your way. A perfect beat gives a bigger push and +Morale. |
| **Stab high / Stab low** | Light attack + up / down | Stab over the shields at faces or under them at legs. Enemies guard high or low, so read them and pick the other. |
| **Hook** | Heavy attack (axe) | Pull down an enemy shield and open a **gap** |
| **Fill the gap** | Prompt when an ally falls | Step into the hole in your own line before the enemy pushes through. If you miss it: Line Strength −10. |
| **Exploit the gap** | Prompt when an enemy falls | Strike into the hole. A few seconds of free kills, and Enemy Line Strength −10. |
| **Command** | Command wheel | Give orders to the line (see 2.5) |

**Weak spots:** some enemies in their wall glow faintly to show weakness: a wounded
man, a scared young fyrdman, a broken shield. Attacking them opens gaps faster. Skills
in the Two-Tongued tree help you see them.

## 2.5 Commands

Commands are unlocked through the **Thegn tree's Command branch** and some story
moments. Each command has a cooldown.

| Command | Unlocked | Effect | Cooldown |
|---|---|---|---|
| **Lock Shields** | Default | Line takes −40% damage but can't push | 20s |
| **Heave Together** | Default | Starts a Heave rhythm sequence | 15s |
| **Hold!** | Default | Morale can't drop for 10 seconds | 45s |
| **Throw!** | Command 1 | The second rank throws javelins. Enemy Line Strength −10. | 60s |
| **Shield-Roof** | Command 1 | Shields up against arrow volleys. Blocks all arrow damage, but the line can't fight. | 30s |
| **Swine-Head** (wedge charge) | Command 2 / Wolf tree | Your best warriors form a wedge and smash into the enemy wall. Huge damage to Enemy Line Strength, but risky: if it fails, your line loses 20. | 90s |
| **Step Back** | Command 2 | A controlled retreat of one pace. Resets the Push Bar to the middle. | 60s |
| **Open Ranks** | Command 3 | Archers shoot through gaps in your line. Big damage, but you're briefly vulnerable. | 75s |
| **Rally to Me** | Command 3 | Restores 30 Morale. Only usable once per battle. | Once |
| **Battle Cry of Two Peoples** | Capstone (see Part 3) | Saxon and Danish troops in your line get +25% to everything. Only available in the "Both" path. | Once |

## 2.6 Companions in the wall

Each companion has a passive bonus in the line and an active ability you can call on
once per battle.

| Companion | Passive (in the wall) | Active ability |
|---|---|---|
| **Eydis** | +10% damage to the 3 men around her | **Shield-Breaker:** destroys the enemy shields in front of her and opens a 3-man gap |
| **Brother Wynstan** | +5 Morale while he's near the line. He doesn't fight; he stands behind and prays loudly. | **Psalm of War:** +25 Morale and cures fear effects |
| **Beornoth** | +15% Line Strength in his section | **Thegn's Stand:** his section can't be pushed back for 15 seconds |
| **Cenwulf** | Your Hold! command lasts twice as long | **Old Man's Trick:** points out the enemy commander, who is shown in battle |
| **Leofrun** (Act IV only, behind the line) | Reduces wound chance for your men by 20% | **Healer's Hands:** revives 5 fallen men in the line |
| **The Raven-Feeder** (if recruited) | Enemies near him lose Morale 2× faster | **Berserk Charge:** breaks the line on his own; may die |

## 2.7 Morale events

Morale changes because of events, not only through fighting.

| Event | Effect |
|---|---|
| Enemy leader killed | Enemy Morale −30 |
| Your banner falls | Your Morale −20. You can pick it up yourself: a slower walk, but you restore +15. |
| Flank attack (by either side) | That side's Morale −25 |
| Uphill position | +10% Push for the side above |
| Fighting with a river behind you | Your Morale can't drop below 20 (they *can't* run), but your rout becomes a disaster |
| **Faction allies arrive** (see below) | Your Morale +20 to +40 |

### Faction ally events (mainly the Whitestone Hill)
These are the main way **faction standing** pays off in a big battle.

| Condition | Event in battle |
|---|---|
| Sigtrygg forgiven | **"The Grey Ships Turn":** halfway through, Sigtrygg's men attack Hrolf's flank. Enemy Morale −35. |
| Eydis friendly or freed | She fights beside you and her active ability recharges once |
| Church Honoured or higher | Monks carry relics up the hill. Your Morale +20, and fyrdmen stop fleeing. |
| Folk Honoured or higher | Fen archers ambush the Danish reserve. Enemy reinforcements are cancelled. |
| Great Army Trusted or higher | A **Parley** option appears mid-battle. A Speech check can make half the Danes leave the field. |
| Crown Honoured or higher | Royal huscarls hold the centre. Your Line Strength +20. |
| **Any faction Blood-Enemy** | That faction sends **extra troops against you** or assassins into your camp the night before |

## 2.8 Siege variant (Haldwick, Chapter 15)

The siege uses the shield-wall system plus extra objectives. How you take Haldwick
depends on the allies you have (see the storyline in README.md):

| Route | Gameplay |
|---|---|
| **The Postern** (4+ Oath-Tokens) | Pure stealth. Small team. No shield-wall at all. |
| **Sea-Cave** (Folk Honoured) | Stealth into a close-quarters fight in the caves, then open the main gate from inside |
| **Sea Assault** (Kin Honoured) | Longship landing under fire: Shield-Roof on the beach, then a shield-wall on the sand against the defenders |
| **Full Siege** (Crown Honoured) | Push a ram up the road behind a shield-wall (the line has to protect it), then fight over ladders on the walls |
| **Parley** (Great Army Honoured) | A speech duel instead of a fight. Win and the defenders leave, so only Hrolf's personal guard remains. |
| **Frontal Assault** (none of the above) | The worst route. A ram with no protection, heavy losses, and companions can die. |

## 2.9 The Ashby Ridge betrayal (scripted)

At the Ford at Ashby Ridge (Chapter 5), the player is meant to lose.
- The battle starts normally and the player's wall does well.
- At 60% through, Hrolf's section **steps back without orders**. The player sees it
  happen: the camera turns to show it.
- Line Strength crashes. An unwinnable wave of Saxons pours through the gap.
- The player fights for as long as they can. **How long you survive gives a hidden
  reward:** the longer you last, the more Saxon thegns saw you fight bravely, and you
  start Act II with `Crown +5` to `Crown +15`.
- **Eydis sees the betrayal** only if her bond is high enough, which is checked here.
  This is needed for the `eydis_witness` flag.

---

# PART 3: SKILL TREES

## 3.1 How progression works

- **Level cap: 30.** You gain XP from combat, quests and discoveries.
- **1 skill point per level** (29 from levels), plus **about 8 bonus points** from
  story moments and side quests. That's about **37 points** in total.
- The three trees together have about **70 points' worth** of skills, so **you can
  only unlock about half of everything.** Every build is a choice.
- Skills cost 1, 2 or 3 points. Each tree has 3 tiers. Tier 2 needs 5 points spent in
  that tree, and Tier 3 needs 12.
- **Capstones** need points *and* faction standing *and* sometimes the Name meter.

## 3.2 The three trees

| Tree | Identity | Fighting style | Unlocks |
|---|---|---|---|
| 🐺 **The Wolf** | Ulfr: the Danish raider | Aggressive, breaking guards, fury | Axe skills, Valour abilities, raiding, intimidation |
| 🛡️ **The Thegn** | Aldric: the Saxon lord | Disciplined, counters, defence, leadership | Sword and spear skills, shield-wall commands, leadership |
| 👁️ **The Two-Tongued** | Both: the outsider | Cunning, stealth, persuasion | Stealth, language bluffs, survival, spotting weak points |

---

## 3.3 🐺 THE WOLF (Danish tree)

### Branch: Fury
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Blood-Fire** | 1 | +15% Valour gained from kills |
| 1 | **Wolf's Howl** | 2 | Unlocks the Wolf's Howl ability (Valour 25) |
| 2 | **Pain Is Nothing** | 2 | Below 30% health, take 20% less damage |
| 2 | **Fury Unbroken** | 2 | Kills restore 15 stamina |
| 3 | **Berserkergang** | 3 | Valour 100: 10 seconds of berserk. No stamina costs, can't be staggered, +30% damage, but you can't block. |

### Branch: Axe
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Bearded Hook** | 1 | Axe hooks last 0.5s longer |
| 1 | **Heavy Hands** | 2 | Heavy attacks do +25% shield damage |
| 2 | **Cleave** | 2 | Dane axe heavy attacks hit up to 3 enemies |
| 2 | **Thrown Iron** | 1 | Carry +2 throwing axes. Thrown hits stagger. |
| 3 | **Blood-Eagle Strike** | 3 | Unlocks the Valour 100 finisher. Nearby weak enemies may flee. |

### Branch: Raider
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Plunderer** | 1 | +20% silver from loot |
| 2 | **Terror** | 2 | Fyrdmen and weak enemies may surrender when you come at them. Sparing them: `Folk +2`. |
| 2 | **Shield-Breaker's Boast** | 1 | Breaking an enemy's shield gives +10 Valour and frightens nearby enemies |
| 3 | **Swine-Head** | 2 | Unlocks the Swine-Head wedge command for the shield-wall, even without the Thegn tree |

### 🐺 Capstone: **Odin's Chosen** (3 points)
**Requires:** 15 points in the Wolf tree, **Kin or Great Army at Honoured or higher**,
and the Name meter leaning **Ulfr**.
**Effect:** once per fight, when you would die, you survive at 1 HP and gain full
Valour. Allies who see it get +20 Morale. Ravens circle above.
*The skalds sing that Odin isn't done with you yet.*

---

## 3.4 🛡️ THE THEGN (Saxon tree)

### Branch: Shield
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Steady Arm** | 1 | Blocking costs 20% less stamina |
| 1 | **Perfect Guard** | 2 | Parry window +25% |
| 2 | **Riposte** | 2 | After a perfect parry, your next attack is a guaranteed critical hit (+50% damage) |
| 2 | **Shield-Mender** | 1 | Repair your shield at camp for free. +20% shield integrity. |
| 3 | **Saint's Shield** | 3 | Unlocks the Valour 100 ability: 6 seconds of automatic perfect parries |

### Branch: Discipline (sword and spear)
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Spear Reach** | 1 | Spear attacks +15% range |
| 1 | **Hold Fast** | 2 | Unlocks the Hold Fast ability (Valour 25) |
| 2 | **Measured Strike** | 2 | Hitting an enemy who is attacking you does +30% damage (a counter-hit) |
| 2 | **Iron Lungs** | 1 | +20 max stamina |
| 3 | **The King's Edge** | 3 | Sword heavy attacks ignore 50% of armour. Duels against named enemies start with you at +25 Valour. |

### Branch: Command
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Command 1** | 1 | Unlocks Throw! and Shield-Roof |
| 2 | **Command 2** | 2 | Unlocks Swine-Head and Step Back |
| 2 | **Voice of the Hall** | 1 | Your Heave beat window is wider. +10% push. |
| 3 | **Command 3** | 2 | Unlocks Open Ranks and Rally to Me |
| 3 | **Lord's Presence** | 2 | Your line starts every battle with +15 Morale. Companions' active abilities recharge once per battle. |

### 🛡️ Capstone: **Shield of the Kingdom** (3 points)
**Requires:** 15 points in the Thegn tree, **Crown at Honoured or higher**, and the
Name meter leaning **Aldric**.
**Effect:** in the shield-wall, your section of the line can never be broken while you
stand in it. In normal combat, allies within 10 metres take 25% less damage.
*Saxon men say a line with Aldric in it doesn't bend.*

---

## 3.5 👁️ THE TWO-TONGUED (shared tree)

This tree is about being the man in between: neither fully Dane nor fully Saxon.

### Branch: Shadow (stealth)
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Light Step** | 1 | −25% noise while crouching. Mail is less noisy. |
| 1 | **Seax Work** | 1 | Stealth takedowns are 30% faster |
| 2 | **Ghost of the Fens** | 2 | Enemies take 30% longer to go from Suspicious to Alert |
| 3 | **Wolf in the Fold** | 2 | Stealth takedowns on alerted enemies are possible from behind if they're in a fight with someone else |

### Branch: Silver Tongue (speech)
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Two Tongues** | 1 | +20% success on language bluffs |
| 1 | **Read the Room** | 1 | See hints in dialogue showing which faction a choice will affect, before you choose |
| 2 | **Honeyed Words** | 2 | Unlocks extra dialogue options in key scenes, such as the Parley at Whitestone |
| 2 | **Name-Weaver** | 2 | Standing losses from dialogue choices are reduced by 25% |
| 3 | **Peace-Weaver** | 3 | Unlocks extra negotiation choices across the game (for example, more peaceful resolutions to side quests) |

### Branch: Survivor
| Tier | Skill | Cost | Effect |
|---|---|---|---|
| 1 | **Field Dressing** | 1 | Bandaging is twice as fast and also cures cracked ribs |
| 1 | **Hunter's Eye** | 1 | See enemy weak spots in the shield-wall (wounded or scared men glow) |
| 2 | **Bowman** | 2 | Bow draw speed +30%. Headshots stagger. |
| 2 | **Thick Skin** | 2 | +20 max health. Wound chance −25%. |
| 3 | **Hard to Kill** | 2 | Health regenerates slowly (1 HP every 2 seconds) out of combat |

### 👁️ Capstone: **Wolf of Two Bloods** (3 points)
**Requires:** at least **10 points in BOTH the Wolf and the Thegn trees**, and **Kin
AND Crown at Trusted or higher**.
**Effect:**
- Unlocks the **Battle Cry of Two Peoples** shield-wall command. Saxon and Danish
  troops in your line get +25% to everything.
- You can **switch fighting style** in combat (Wolf ↔ Thegn) with one button. Each
  switch gives +10 Valour.
- Unlocks the **"Both"** answer in the final scene, even if the Name meter is in the
  middle.

*The best ending and the most powerful build come from the same thing: refusing to
pick a side.*

---

## 3.6 Faith blessings (trinkets)

Faith works through **trinkets** you wear, not a skill tree. You can wear **2
trinkets** at once. Your **baptism choice** (Chapter 6) affects which ones work.

### Pagan charms 🔨
| Charm | Effect | Where to get it |
|---|---|---|
| Thor's hammer amulet | +10% heavy attack damage | Sigtrygg gives it to you (Ch 1) |
| Raven feather | +15% Valour from all sources | Side quest "Odin's Due" |
| Freyja's boar charm | +15% healing from food | Eydis (romance or high friendship) |
| Rune-carved bone | 10% chance an arrow misses you | The völva in Jorvik |

### Christian relics ✝️
| Relic | Effect | Where to get it |
|---|---|---|
| Wooden cross | +10 max stamina | Wynstan (if trust is high) |
| Saint's finger-bone | Wound chance −20% | Side quest "The Bishop's Relic" (if returned) |
| Pilgrim's badge | +10% Morale to your line | Bishop Aethelhard |
| Psalter page | Immune to fear effects | Side quest "The Lost Psalter" |

### Faith rules
- **Baptized sincerely:** relics give **+50%** effect. Pagan charms work at **50%**.
- **Refused baptism:** charms give **+50%** effect. Relics work at **50%**.
- **Faked baptism:** both work at **100%**. That's the reward for the lie, and the risk
  is that if it's discovered, the Church standing penalty from the story applies (−30).
- **Wearing a pagan charm in a Saxon hall**, or a cross in a Danish one, changes how
  NPCs react: a small standing loss and suspicious dialogue.

## 3.7 Respec (resetting skills)

| Where | Who | Cost | Needs |
|---|---|---|---|
| Jorvik (Acts I and IV) | **The völva** | 200 silver | Kin Neutral or higher |
| Cyneburh or the Fens (Acts II and III) | **Abbess Hereswith** | 200 silver, or free if Church is Honoured | Church Neutral or higher |

If both factions dislike you, you can't respec at all. That's another way your choices
follow you.

---

# PART 4: HOW STANDING AFFECTS THE SYSTEMS

| Faction | High standing (Honoured+) | Low standing (Hostile−) |
|---|---|---|
| **Kin** | Sigtrygg's smiths sell Masterwork axes. Eydis's ability is stronger. Free völva healing. | Danish raiders attack your camp. Eydis can become a boss fight. |
| **Great Army** | Danish guards accept bluffs automatically. Hirdmen join as mercenaries. | Berserker ambushes in the wild. Extra berserkers at Haldwick. |
| **Crown** | Royal armoury (long mail, Fine swords). Beornoth joins every battle. Free siege equipment. | Saxon patrols arrest you in Wessex (a fight or escape event). No royal troops in Act IV. |
| **Church** | Free healing. Relics at +25%. Abbess respec is free. | Monks refuse to heal you. Wynstan may leave. Fyrdmen get a morale penalty in your army. |
| **Folk** | Villages give food (free healing). Scouts reveal enemy camps. Fen archers fight for you. | Villagers report your location (ambushes). Higher shop prices. The Haldwick sea-cave route is closed. |

---

# PART 5: DIFFICULTY SETTINGS

| Setting | Enemy damage | Max attackers at once | Parry window | Wounds | Who it's for |
|---|---|---|---|---|---|
| **Skald** (Story) | ×0.5 | 1 | +50% | Off | Players who want the story |
| **Warrior** (Normal) | ×1.0 | 2 | Normal | On | The intended experience |
| **Berserker** (Hard) | ×1.5 | 3 | −25% | On; heal only at camp | Experienced players |
| **Valhalla** (Unlocked after finishing) | ×2.0 | 3 | −40% | On; death is permanent and the save is deleted | People who want punishment |

**Accessibility:** a hold-to-parry option instead of timed parries; Heave rhythm
timing assist; subtitles always on with speaker names; colour-blind settings for the
faction and morale meters.

---

## Next steps
- Balance pass: playtest the stamina costs and shield integrity numbers
- Write the remaining dialogue: side quests and Acts II–III conversations
- Prototype: holmgang first (small scope, tests the core combat), then the shield-wall
