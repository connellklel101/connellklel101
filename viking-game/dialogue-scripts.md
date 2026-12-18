# The Wolf of Two Bloods: Key Scene Dialogue Scripts

These are full scripts for the 10 most important scenes in the game, in story order.
They follow the storyline in `README.md` (Prologue to Chapter 16).

## How to read these scripts

| Notation | Meaning |
|---|---|
| **NAME:** line | Spoken dialogue |
| *(italics)* | Stage direction: action, camera, tone |
| `▶ CHOICE` | The player picks one option. Each option lists its effects. |
| `{IF ...}` | This line or block only plays if the condition is true |
| `[FLAG: name]` | Sets a story flag that later scenes check |
| `Kin +10` | Changes standing with a faction (Kin, Great Army, Crown, Church, Folk) |
| `Name → Ulfr / Aldric` | Moves the **Name** meter, which decides what people call you |

**Language note:** Danes speak bluntly, with old sayings and gods' names. Saxons are
more formal and swear by saints. When a scene is "in Norse" or "in English", the game
shows subtitles. Characters who speak only one language can't understand the other,
and the player can use that.

---

## SCENE 1: "The Night of Wolves" (Prologue)

### Part A: The scar

*Haldwick, the great hall. Torchlight, music, dogs under the tables. Young ALDRIC (8)
swings a wooden sword at old CENWULF, his father's shield-man, in a quiet corner.*

**CENWULF:** Again. Feet apart. No, lad, you're standing like a heron. Again.

**ALDRIC:** Wooden swords are for babies. Let me hold yours.

**CENWULF:** When you've a beard.

*(Aldric grabs for Cenwulf's real sword at his belt. He catches the blade and cuts his
palm. He gasps but doesn't cry.)*

**CENWULF:** *(kneeling, binding the hand with a strip of his own sleeve)* There.
First lesson of the sword, and the only one that matters: the sharp end belongs to the
other fellow. *(He grins.)* You'll carry that mark all your life. Every time you see it,
think of old Cenwulf telling you so.

`[FLAG: scar_given]`. *This is how Cenwulf recognizes Aldric in Chapter 3.*

*LEOFRUN (4) runs up and tugs Aldric's tunic.*

**LEOFRUN:** Aldric! Hwita stole a whole fish off the bishop's plate!

**ALDRIC:** Good dog.

### Part B: Two brothers

*Aldric chases the dog behind a tapestry and overhears his father, EALDORMAN EADWULF,
and UNCLE OSRIC talking in low, angry voices. Player control: stay hidden and listen.*

**OSRIC:** The Danes hold Jorvik, brother. Jorvik! They'll be at our walls by harvest.
Pay them. Silver is cheaper than blood.

**EADWULF:** You feed a wolf once and it comes back every winter, hungrier. Haldwick
has never paid tribute. Not to Picts, not to Mercians, and not to heathens.

**OSRIC:** Then Haldwick will burn, and you can have your principles carved on your
gravestone.

**EADWULF:** *(tired, gentler)* Osric. You are my brother. There'll always be a place
for you at my table.

*(A pause.)*

**EADWULF:** But never in my seat.

*Close-up: Osric's hand tightens on his cup. On his finger is a **silver ring shaped
like a boar's head**. It holds on screen for just a moment.*

### Part C: The postern

*Night. Aldric creeps through the dark yard looking for Hwita. He hears a bolt slide.
A hooded man in a Saxon cloak lifts the bar on the postern gate. Moonlight catches the
boar's-head ring. Aldric does not see his face.*

*The gate swings open. Shadows pour through.*

### Part D: The wolf's eyes

*The hall is burning. Aldric hides under the high table. EADWULF fights in front of it
with three Danes dead at his feet. HROLF, younger but already scarred, steps through
the smoke.*

**EADWULF:** *(without looking down)* Aldric. Don't move. Whatever you hear, don't—

*(Hrolf's axe falls. Eadwulf drops. Aldric bites his own bandaged hand to stay
silent.)*

*Hrolf flips the table over. The boy stares up at him.*

**HROLF:** *(in Norse)* There's the whelp. Our friend paid for the whole litter.

*(He raises his axe. A huge hand grips his wrist. SIGTRYGG THE GREY, grey-bearded,
blood on his mail.)*

**SIGTRYGG:** *(in Norse)* Your friend paid for the father. He said nothing about pups.

**HROLF:** He doesn't need to say it. A boy grows. A boy remembers.

**SIGTRYGG:** *(crouching to look Aldric in the eye; in broken English)* Name, boy?

`▶ CHOICE`
1. **"Aldric. Son of Eadwulf."** → `Name → Aldric (+1)`
   **SIGTRYGG:** *(in Norse, to Hrolf)* Brave. A brave fool, like his father.
2. *(Say nothing. Stare.)* → `Name → Ulfr (+1)`
   **SIGTRYGG:** *(in Norse)* Not a word. Not a tear. Look at those eyes, Hrolf.
3. *(Spit at him.)* → `Name → Ulfr (+1)`, `[FLAG: spat_at_sigtrygg]`
   **SIGTRYGG:** *(laughing, wiping his beard)* Ha! Odin's ravens, he has teeth.

**SIGTRYGG:** This one has wolf's eyes. *(He stands and lifts the boy under one arm.)*
Ulfr, then. That's your name now.

**HROLF:** Sigtrygg—

**SIGTRYGG:** *(not turning around)* Touch him, Hrolf, and you'll answer to me.

*Aldric is carried out through the burning hall. Over Sigtrygg's shoulder he sees
Haldwick in flames and hears Leofrun crying somewhere in the dark. Fade to black.*

### Part E: Montage, age 16 (the first raid)

*A burning Saxon farmstead. ULFR (16) corners a SAXON BOY the same age, who has a
pitchfork.*

**SAXON BOY:** *(in English, terrified)* Please. Please, I've a mother, I've two
sisters, please...

*(Ulfr understands every word. The other Danes don't.)*

**HROLF:** *(from horseback, in Norse)* Well, pup? Show us whose son you are.

`▶ CHOICE`
1. **Spare him.** *(In English, quietly: "Run. Now.")* → `Folk +5`, `Kin -5`,
   `[FLAG: spared_saxon_boy]`
   **SIGTRYGG:** *(later, at the ships)* Mercy is a luxury, boy. Be sure you can afford
   it.
2. **Kill him.** → `Great Army +10`, `Kin +5`
   **HROLF:** *(surprised, approving)* Maybe the Saxon pup has teeth after all.

`{IF spared_saxon_boy}` *This boy, now grown, is one of the fen outlaws in Act III
(side quest "The Ferryman's Toll"). He remembers you, and recruiting him is automatic.*

---

## SCENE 2: "Yule at Sigtrygg's Hall" (Chapter 1)

*Sigtrygg's longhall near Jorvik, seven years later. Feasting, skalds, a roaring fire.
ULFR (23) sits at the high table. EYDIS drops onto the bench beside him and steals his
drinking horn.*

**EYDIS:** You're brooding again. You brood like a Christian.

**ULFR:** I'm thinking.

**EYDIS:** Same thing, with you. *(She drinks.)* Father's going to make a speech. Look
proud. He's been practising.

*SIGTRYGG stands and bangs his cup on the table. The hall goes quiet.*

**SIGTRYGG:** Fifteen winters ago I sailed home with a gift nobody wanted. A Saxon
whelp who bit me on the hand the first night.

*(Laughter.)*

**SIGTRYGG:** That whelp has stood in eleven shield-walls, killed a Pictish chief and
beaten my daughter at knife-throwing. Once.

**EYDIS:** *(loudly)* I let him.

**SIGTRYGG:** She did not. *(He raises his cup to Ulfr.)* Ulfr Sigtryggsson. My son.

*(The hall roars. Then a voice cuts through, from HROLF's table.)*

**BJARKI:** *(drunk, standing)* Your son? Your *thrall*, you mean. Dress a Saxon dog in
mail and it still lifts its leg on the church door.

*(Silence. Hrolf sits back, smiling. He doesn't stop his nephew.)*

**EYDIS:** *(under her breath)* Oh, he's dead.

`▶ CHOICE: Your answer`
1. **"Say that with a sword in your hand, Bjarki."** *(This leads straight to the
   holmgang.)*
2. **"I'd answer you, but I don't speak goat."** → `Kin +5`. The hall laughs. Bjarki
   is shamed and challenges you himself.
3. **Ignore him.** → `Kin -5`, `Great Army -5`.
   **SIGTRYGG:** *(quietly, hard)* My son does not sit while he is called a dog.
   *(This still leads to the holmgang.)*

*The holmgang is set for dawn. Holmgang rules are covered in the systems document.*

### After the duel (depends on how it ended)

`{IF killed_bjarki}` → `Great Army +10`, `[FLAG: bjarki_dead]`
**HROLF:** *(standing over the body; very calm)* He was my sister's son.
**ULFR:** He called the duel. He knew the rules.
**HROLF:** Yes. *(He looks at Ulfr for a long moment.)* So do I.
*(He walks away. Eydis exhales.)*
**EYDIS:** You just made the most dangerous man in Northumbria into your enemy.
**ULFR:** He was my enemy already. Now he knows that I know it.

`{IF spared_bjarki}` → `Kin +10`, `Great Army -5`
**BJARKI:** *(on his knees, bleeding)* Finish it.
**ULFR:** Your uncle needs you alive to carry his excuses.
**SIGTRYGG:** *(to the crowd)* First blood. The gods have judged. It is done.
**HROLF:** *(quietly, passing Ulfr)* Mercy. That's a very Saxon habit.

`{IF lost_to_bjarki}` → `Great Army +5`, `Kin -10`
**EYDIS:** *(helping you up; furious)* You let him win. Don't lie to me, Ulfr, I've
watched you fight since we were children. *Why?*
`▶ CHOICE`
1. **"It wasn't worth starting a blood-feud with Hrolf."** → `Kin +5`
   **EYDIS:** ...Clever. I hate it, but it's clever.
2. **"He was better today."** → no change
   **EYDIS:** Then train harder. You're embarrassing me.

---

## SCENE 3: "The Monk Who Wouldn't Run" (Chapter 2)

*St. Cuthred's monastery, dawn. Bells ringing, monks fleeing. Ulfr kicks open the
chapel door. Inside, one young monk, BROTHER WYNSTAN, stands at the altar holding a
candlestick like a club.*

**WYNSTAN:** *(in English)* Come on, then. I warn you, I've been fasting. I'm very
irritable.

**ULFR:** *(in English)* Put it down, monk.

*(Wynstan freezes. He squints.)*

**WYNSTAN:** That's not a Danish accent. That's Northumbrian. *(He looks at Ulfr's
face.)* Saints preserve us. You're a *Saxon*. A Saxon wearing a Dane's skin.

**ULFR:** I'm a Dane.

**WYNSTAN:** You're a Dane the way I'm a bishop. Who taught you English? Your mother?

`▶ CHOICE`
1. **"My mother is dead. My people are Danes."** → `Name → Ulfr (+1)`
   **WYNSTAN:** Your people are whoever you decide to bleed for. That's free advice.
   The candlestick isn't.
2. **"...I don't remember."** → `Name → Aldric (+1)`
   **WYNSTAN:** *(softer)* No. I don't suppose they let you.
3. *(Knock the candlestick out of his hand.)*
   **WYNSTAN:** *(clutching his wrist)* Yes. Fair. That was always going to happen.

*Outside, Hrolf shouts in Norse: "Burn it! Burn it all!"*

### Main choice: The monks

`▶ CHOICE`
1. **Open the back door and let the monks flee into the woods.** → `Church +15`,
   `Folk +5`, `Great Army -10`, `[FLAG: monks_freed]`
   **WYNSTAN:** *(stopping at the door)* Why?
   **ULFR:** Go, before I change my mind.
   **WYNSTAN:** I'll pray for you, Saxon. *(He doesn't go.)* Actually, no. I'm staying.
   Someone has to teach you to read, and I think it might be God's idea of a joke.
   *(Wynstan becomes your companion with high trust.)*
2. **Burn it as ordered.** → `Great Army +15`, `Church -25`, `[FLAG: monastery_burned]`
   *(Wynstan is captured. He watches the chapel burn without a word. His first line as
   a captive:)*
   **WYNSTAN:** I'll remember this, you know. Monks are terrible at forgetting. It's
   most of the job.
3. **Claim him as your thrall to keep him away from Hrolf.** → no change,
   `[FLAG: wynstan_thrall]`
   **HROLF:** *(sneering)* A monk? What will you do with him, learn to pray?
   **ULFR:** He reads. A man who reads can tell us which churches are rich.
   **WYNSTAN:** *(under his breath, in English)* Oh, *wonderful*. I'm a treasure map.

### The charter

`{IF NOT monastery_burned OR player searched the archive before the fire}`

*In the archive, Ulfr finds a wax seal he knows from childhood: the Haldwick seal.*

**ULFR:** This. What does it say?

**WYNSTAN:** *(reading; his voice slows)* "...grant to Osric, brother of Eadwulf, the
lands and hall of Haldwick, should Ealdorman Eadwulf die without heir..." It's dated
the feast of St. Michael, in the year... *(He stops.)* A week. One week before Haldwick
fell. Whoever wrote this knew Haldwick would fall.

*(He looks up at Ulfr's face.)*

**WYNSTAN:** That's your family, isn't it.

`[FLAG: has_charter]`

---

## SCENE 4: "The Old Man in Chains" (Chapter 3)

*Sigtrygg's slave pen. Night. Ulfr walks past the captives from the raid. An OLD MAN
with a grey beard looks up and stares at Ulfr's hand, at the white scar across the
palm.*

**CENWULF:** *(hoarse, in English)* Where did you get that scar, Dane?

**ULFR:** A sword.

**CENWULF:** Whose sword?

*(Ulfr stops.)*

**CENWULF:** *(slowly, his voice cracking)* "The sharp end belongs to the other
fellow."

*(Long silence. A memory flash: the hall, the strip of sleeve, the laugh.)*

**ULFR:** ...Cenwulf.

**CENWULF:** *(tears in his eyes)* Aldric. Christ have mercy. Aldric. They told us you
burned with the hall. I dug through the ash for three days looking for your bones.

`Name → Aldric (+1)`

**ULFR:** You were there that night. Tell me what happened.

**CENWULF:** We were betrayed, boy. The postern was barred from the inside. I checked
it myself at dusk. Someone opened it, someone inside the walls. And three days after
we buried your father, your uncle Osric was sitting in his chair.

**ULFR:** Osric...

**CENWULF:** He took your sister in. Raised her like his own. He always was good at
looking like a good man.

`[FLAG: knows_leofrun_alive_rumour]`

`▶ CHOICE`
1. **Free him tonight.** *(Starts a stealth mission. If you're caught: `Kin -10`.)* →
   `Folk +10`, `Oath-Token +1`, `[FLAG: cenwulf_freed]`
   **CENWULF:** *(at the treeline)* I'll find the others. Your father's men. Some of us
   are still alive. When you come home, Aldric, and you will, we'll be waiting.
2. **Buy him from Sigtrygg.** → `Oath-Token +1`, costs silver,
   `[FLAG: cenwulf_bought]`
   **SIGTRYGG:** *(handing over the chain)* An old man with no teeth. What do you want
   with him?
   **ULFR:** He tells good stories.
   **SIGTRYGG:** *(a pause that's a little too long)* ...Stories. Hm.
   *(Sigtrygg looks uneasy. This is a quiet hint at Act III.)*
3. **Leave him.** → `[FLAG: cenwulf_sold]`
   **CENWULF:** *(as you walk away)* Your father would've— *(He stops himself.)* No. Go
   on, then, Dane.
   *(He is sold to Frisian slavers. You can find him again in Act IV.)*

---

## SCENE 5: "The Boar's Head" (Chapter 4: the stealth mission)

*Jorvik, night, behind the Great Army's camp. Ulfr follows Hrolf to a ruined Roman
bathhouse. A HOODED SAXON waits. They speak English. Hrolf's English is rough, and he
doesn't know Ulfr can understand.*

*Player control: stay in cover. If the detection meter fills, the scene ends early and
you only hear part of the conversation.*

**HOODED MAN:** You're late.

**HROLF:** You're paying. I'm never late for the man paying. *(He holds out a hand.)*

*(A heavy purse changes hands.)*

**HOODED MAN:** Keep your raiders away from my lands this summer. Take Wessex if you
can. I'll send word of the king's movements when I have them.

**HROLF:** And the other thing?

**HOODED MAN:** The boy. Sigtrygg's pet. Does he remember?

**HROLF:** He was eight. He remembers nothing.

**HOODED MAN:** He was at Haldwick, Hrolf. If he ever remembers, you and I both hang.
Finish what we began.

*(The hooded man pushes back his hood to wipe his face. Lantern light. A tall,
handsome man in his fifties, with grey at the temples. It is **OSRIC**. On his finger
is the boar's-head ring.)*

*Close on Ulfr's face. A memory flash: the postern, the moonlight, the ring.*

`[FLAG: knows_osric_traitor]`

**HROLF:** *(walking away; to himself, in Norse)* "Finish it." As if I hadn't meant to
fifteen years ago.

---

## SCENE 6: "Before the King" (Chapter 6)

*Cyneburh, King Eadric's hall. Ulfr, bruised and chained, is pushed to his knees before
KING EADRIC, who is in his forties with ink-stained fingers. BISHOP AETHELHARD sits
beside him. BEORNOTH guards the prisoner.*

**EADRIC:** *(not looking up from a letter)* Beornoth tells me you fought like a devil
and cursed like a Northumbrian. Which is it?

**ULFR:** Both, lord.

**EADRIC:** *(looking up now, interested)* "Lord." Not "Saxon swine". Not "Christ-
worshipper". Danes don't usually manage manners. Who are you?

`▶ CHOICE`
1. **"I am Aldric, son of Ealdorman Eadwulf of Haldwick."** → `Name → Aldric (+1)`
   - `{IF has_charter OR wynstan present}` → `Crown +5`
     **WYNSTAN:** *(stepping forward)* Lord King, I can swear to it. He carries a
     charter with the Haldwick seal. And he speaks English like a man who learned it at
     his mother's knee.
     **EADRIC:** *(after a pause)* The lost heir of Haldwick, in Danish mail. God has a
     sense of theatre.
   - `{ELSE}` → `Crown -5`
     **BEORNOTH:** *(laughing)* And I'm the Queen of the Franks.
     **EADRIC:** Every Dane who loses a battle suddenly finds a Saxon grandmother.
2. **"I am Ulfr Sigtryggsson, son of Jarl Sigtrygg the Grey."** →
   `Name → Ulfr (+1)`, `Great Army +5`, `Crown -10`
   **EADRIC:** Sigtrygg's son. *(He smiles thinly.)* Then you're worth more alive than
   dead, which is good news for you.
3. **"I don't know any more, lord."** → `Crown +5`, `[FLAG: honest_with_eadric]`
   **EADRIC:** *(putting down the letter)* That's the first honest thing a prisoner has
   said to me in a year. I'll think about it.

### The baptism

**AETHELHARD:** There is one way to make a heathen into a free Saxon, my king. The
water and the word.

**EADRIC:** *(to Ulfr)* The bishop wants your soul. I only want your sword. Being
baptized would make it easier for me to trust you with it.

`▶ CHOICE`
1. **Accept, and mean it.** → `Church +20`, `Crown +10`, `Kin -15`, `Great Army -15`,
   `[FLAG: baptized_true]`
   **ULFR:** My father was a Christian. Maybe it's time I found out why.
   **AETHELHARD:** *(moved)* The prodigal returns.
2. **Refuse.** → `Church -15`, `Crown -10`, `Kin +10`, `Great Army +10`
   **ULFR:** I'll fight for you, maybe. But I'll pray to whoever I please.
   **EADRIC:** *(dry)* Honest, again. It's becoming a bad habit.
3. **Pretend.** → `Church +20`, `Crown +10`, `[FLAG: baptized_false]`
   *(During the ceremony a private thought appears on screen: "Forgive me, Odin. It's
   only water.")*
   `{IF wynstan_trust high}` **WYNSTAN:** *(afterwards, quietly)* You didn't mean a word
   of that, did you?
   `▶` "No." → Wynstan trust −, but he keeps your secret.
   `▶` "Of course I did." → If he later finds out you lied (Act III), `Church -30`.

---

## SCENE 7: "The Loving Uncle" (Chapter 7)

*Cyneburh, a feast to welcome an important ally. Trumpets. OSRIC enters in rich robes
with chests of silver and a young woman on his arm: LEOFRUN (19).*

**HERALD:** Osric, Ealdorman of Haldwick, friend of the King!

*(Osric bows to Eadric. Then he turns and sees Ulfr. For one heartbeat his face goes
completely blank. Then it lights up with what looks like joy.)*

**OSRIC:** *(arms wide, voice breaking beautifully)* No. No, it can't be. Aldric? My
brother's boy? *(He pulls Ulfr into a crushing embrace in front of the whole court.)*
God be praised. Fifteen years I've prayed for this.

*(Into Ulfr's ear, quietly enough that only he can hear:)*

**OSRIC:** Smile, nephew. Everyone's watching.

`▶ CHOICE: In front of the whole court`
1. **Embrace him back. Play along.** → `Crown +5`. Osric relaxes and underestimates
   you. `[FLAG: played_along]`
2. **Push him away: "Don't touch me."** → `Crown -10`. The court gasps. Osric is now on
   guard.
   **OSRIC:** *(to the court, sadly)* The Danes have taken more than his name, I fear.
3. **Whisper back: "I saw the ring."** → Osric's smile doesn't move, but his eyes do.
   `[FLAG: osric_warned]`. The poisoning attempt comes sooner and is harder to survive.
   **OSRIC:** *(still smiling, still whispering)* Then you saw a great many things a
   child couldn't possibly understand.

### Leofrun

*Osric turns to the young woman.*

**OSRIC:** Leofrun, my dear. Your brother. Your brother, who we thought was dead.

**LEOFRUN:** *(staring; polite, unsure)* I... I'm sorry. I don't remember you. I was so
small. Uncle Osric says I had nightmares for years.

**ULFR:** You had a dog called Hwita. She stole a fish from the bishop's plate the
night—

*(He stops. Leofrun's face changes. Something stirs.)*

**LEOFRUN:** ...A white dog. I dream about a white dog. I thought it was just a dream.

**OSRIC:** *(a hand on her shoulder; firm)* Come, dear. The King's nephew is waiting
to meet you. You'll have all the time in the world with your brother.

*(As she's led away, Leofrun looks back at Ulfr once.)*

`[FLAG: leofrun_bond +1]`. *This starts the side quest "Letters for Leofrun".*

---

## SCENE 8: "Eydis at the River" (Chapter 8)

*Somerset. A burning village, Danish raiders loading cattle onto boats. Ulfr and
BEORNOTH's thegns arrive. The raiders' leader turns around: EYDIS, in a helmet with a
painted shield.*

**EYDIS:** *(in Norse, delighted and furious at once)* There you are! We heard you were
dead. Then we heard you were *baptized*, which is worse.

**BEORNOTH:** *(in English)* What's she saying?

**ULFR:** *(in English)* She's... surrendering terms.

`{IF baptized_true OR baptized_false}`
**EYDIS:** Did they really dunk you in a barrel and make you eat their god's bread?
*(She notices the small cross at his neck.)* Oh, Ulfr. Oh, Father's going to cry.

`{IF NOT baptized}`
**EYDIS:** Still no cross on you. Good. Father kept saying, "Not my son. Never."

**EYDIS:** *(serious now, lowering her voice)* Come back with me. Right now. Get on the
boat. Hrolf told the Army you ran from the shield-wall. Father didn't believe it. Come
home and prove him right.

**ULFR:** Hrolf left me there to die, Eydis. On purpose. He's working with a Saxon:
Osric, the man who took my father's hall.

**EYDIS:** *(a beat)* ...Hrolf is a pig. But that's a big accusation to make from the
other side of the river.

`▶ CHOICE: The main choice in Act II`
1. **Fight her and take her prisoner.** → `Crown +20`, `Kin -25`,
   `[FLAG: eydis_captured]`
   **EYDIS:** *(disarmed, on her knees)* Look at me, Ulfr. *Look at me.* I'll remember
   your face like this.
2. **Let her escape and tell Beornoth she slipped away.** → `Kin +20`,
   `[FLAG: eydis_freed]`
   `{IF Crown < Trusted}` → Beornoth saw. `Crown -15`.
   `{IF Crown >= Trusted}` → **BEORNOTH:** *(long look)* ...She slipped away. Aye. Damn
   slippery, these Danes.
   **EYDIS:** *(from the boat)* This makes us even for the knife-throwing!
3. **Negotiate: the Saxon captives for her safe retreat.** *(Needs Kin or Crown at
   Trusted or higher.)* → `Crown +5`, `Kin +10`, `Folk +10`, `[FLAG: eydis_bargain]`
   **ULFR:** *(in Norse)* Leave the people. Take the cattle. Go home and tell your
   father I'm alive.
   **EYDIS:** *(in Norse)* And tell him what? That you're one of them now?
   **ULFR:** Tell him I haven't decided.
   **EYDIS:** *(after a beat, she whistles; her raiders release the captives)* Decide
   quickly, brother. Hrolf won't wait for you.

`{IF eydis witnessed Ashby Ridge AND (eydis_freed OR eydis_bargain)}`
**EYDIS:** *(last line, before leaving)* Ulfr, at Ashby Ridge. I saw Hrolf's men pull
back. I thought it was cowardice. *(She looks at him.)* It wasn't, was it.
`[FLAG: eydis_witness]`. *She can now be a witness in Chapter 9.*

---

## SCENE 9: "Sigtrygg's Truth" (Chapter 12)

*A small frozen island in the fens, under a flag of truce. Snow falling, a fire between
them. SIGTRYGG THE GREY sits on a log. He looks ten years older. He came alone.*

**SIGTRYGG:** You're thinner. The Saxons don't feed you.

**ULFR:** They feed me fine. It's the sleeping I'm bad at.

**SIGTRYGG:** *(a ghost of a smile)* You always were. Nightmares, every night, for two
whole years. Eydis used to sing to you.

*(Silence. The fire crackles.)*

**SIGTRYGG:** Hrolf's going to kill me after the next battle, you know. I've grown
soft, he says. Too old. Too many Saxon-lovers in my house.

**ULFR:** Then fight with us.

**SIGTRYGG:** Maybe. *(He looks at Ulfr.)* You didn't call a truce to talk about Hrolf.

*(Ulfr takes out the boar's-head ring, or the charter if he doesn't have the ring, and
puts it on the log between them.)*

**ULFR:** Osric paid Hrolf to kill my father. I know it. I can prove it. What I don't
know is how much *you* knew.

*(Sigtrygg looks at the ring for a long time. When he speaks, he speaks slowly, like a
man walking into deep water.)*

**SIGTRYGG:** I knew.

*(Ulfr doesn't move.)*

**SIGTRYGG:** A Saxon lord wanted his brother dead and the hall left open. Hrolf brought
it to me. Good silver for one night's work, and a gate left open for us. I said yes.
I'd done worse for less. I took my share. Thirty pieces. *(A bitter laugh.)* Your
priest would like that number.

**SIGTRYGG:** And then I walked into that hall and a boy looked up at me from under a
table. Not crying. Just *looking*. And I couldn't. Odin forgive me, I'd killed a
hundred men, and I could not let Hrolf touch that boy.

*(His voice breaks for the first time in the game.)*

**SIGTRYGG:** I have loved you as my own son every day for fifteen years. I'm not
saying that so you'll forgive me. That love doesn't wash off the blood. Nothing does.
I'm saying it because it's true, and you deserve one true thing from me before the end.

`{IF spat_at_sigtrygg}`
**SIGTRYGG:** *(a cracked laugh)* You spat in my beard. Do you remember? The first
honest thing anyone in Haldwick did that night.

`▶ CHOICE: The emotional heart of the game`
1. **"You took me out of the fire. I can't forget that, either. I forgive you."** →
   `Kin +30`, `[FLAG: sigtrygg_forgiven]`
   **SIGTRYGG:** *(he can't speak for a moment)* Then when the horns blow at
   Whitestone, watch Hrolf's left flank. My ships will be the ones turning around.
   *(He stands, then grips Ulfr's forearm the Norse way.)* Ulfr. Aldric. Whatever your
   name is, my son.
2. **"I won't kill you. But you're nothing to me now."** → `Kin -10`,
   `[FLAG: sigtrygg_rejected]`
   **SIGTRYGG:** *(nodding slowly)* That's fair. That's more than fair. *(He walks to
   his boat.)* I'll stay out of the fight. That's all I have left to give you.
3. **Draw your blade. Kill him.** → `Kin -60`, `Crown +15`, `Great Army +10`,
   `[FLAG: sigtrygg_killed]`, *starts the dark-ending path*
   *(Sigtrygg sees it coming. He doesn't reach for his own sword.)*
   **SIGTRYGG:** *(quietly)* Good. Quick, now. You were always quick.
   *(After the blow, with his last breath:)* Tell Eydis... *(He doesn't finish.)*
   *(The snow keeps falling. The screen holds on Ulfr alone for five full seconds with
   no music.)*
4. **Bind him and take him to King Eadric.** → `Crown +25`, `Kin -40`,
   `[FLAG: sigtrygg_captive]`
   **SIGTRYGG:** *(holding out his wrists)* A Saxon king's justice. Well. I always
   wondered what it looked like.
   *(In Chapter 13, Eydis comes under a truce flag to plead for his life. That leads to
   another choice.)*

---

## SCENE 10: "Blood Price" (Chapter 16: the finale)

### Part A: Hrolf

*Haldwick's great hall, burning again, the same hall as the Prologue. The high table
is in the same place. HROLF waits in front of it with his axe.*

**HROLF:** Look at this. Same hall. Same fire. Same whelp. *(He kicks the high table.)*
You were under there. Did you know I could hear you breathing? I nearly left you. It
would have been kinder.

**ULFR:** You killed my father here.

**HROLF:** I killed a hundred fathers. Yours was the only one who made me work for it.
*(He grins.)* I'll give you the same courtesy.

`{IF eydis is with you}`
**EYDIS:** *(stepping forward)* You left my brother to die in the shield-wall, and you
were going to cut my father's throat. *(She draws her sword.)* I want a piece of this.
`▶ CHOICE`
1. **"Together."** → Two-on-one boss fight. Eydis can land the final blow.
2. **"No. This one's mine."** → Solo boss fight.
   **EYDIS:** *(stepping back, furious and proud)* Then win, damn you.

*After Hrolf falls:*

**HROLF:** *(dying, almost laughing)* Osric's upstairs. He's been praying for an hour.
*(Blood on his teeth.)* Never trust a man who pays someone else to do his killing,
pup. They never pay enough.

### Part B: Osric

*The solar above the hall. OSRIC stands by the window with a knife. LEOFRUN is with
him. Where she stands depends on your choices.*

`{IF leofrun_knows_truth}` *Osric holds the knife to her throat.*
`{ELSE}` *She stands beside him, confused, between the two of them.*

**OSRIC:** Aldric. Nephew. *(He's calm, almost friendly.)* Do you want to know why?

**ULFR:** I know why. You wanted his chair.

**OSRIC:** I wanted *Haldwick to live*. Your father would have fought the Danes to the
last man, and the last man would have been you, and the last woman would have been
her. I paid for one death, *one*, to save a thousand. *(He laughs.)* And what did your
Danes give you? A new name, and a war that never ends. I gave your sister a home. I
gave her a future. Fifteen years of peace on this coast, bought with one man's blood.
Tell me honestly, Aldric. Tell me you're certain I was wrong.

`{IF leofrun_knows_truth}`
**LEOFRUN:** *(shaking)* You told me it was the Danes. Every night, when I woke up
screaming, you held me, and you told me it was the Danes.
**OSRIC:** *(without looking at her)* It *was* the Danes, my dear. I simply paid them.

`▶ CHOICE: Osric's fate`
1. **Kill him yourself.** → `Kin +10`, `Great Army +10`
   **ULFR:** You're right about one thing. The Danes taught me something. A debt of
   blood is paid in blood.
2. **Take him to the king for judgment.** → `Crown +20`
   **ULFR:** You'll stand before the Witan, uncle. In chains. With everyone watching.
   **OSRIC:** *(for the first time, real fear)* ...You'd do that? Shame me in front of
   all of them?
   **ULFR:** Smile, uncle. Everyone's watching.
3. **Give him to the Church for a life of penance.** → `Church +20`
   **WYNSTAN:** *(from the doorway)* There's a monastery on a rock in the sea, with no
   wine, no fire, and monks who don't talk. He'll have forty years to think.
4. **Let Leofrun decide.** *(Needs Leofrun bond 3 or higher.)*
   **LEOFRUN:** *(after a long silence)* Let him go. Over the sea, with nothing. Let
   him live long enough to understand what he took.
   `{IF leofrun bond is maximum}` *Instead, she takes the knife and does it herself.
   This version only happens if she knows everything.*
5. **Let Sigtrygg settle it.** *(Needs sigtrygg_forgiven and Sigtrygg alive.)*
   **SIGTRYGG:** *(stepping in from the stair)* No. This debt is mine. I took his
   silver. I'll return it. *(He draws.)* You never told me, Saxon. Was it worth it?
   *(Sigtrygg and Osric fight. A hidden roll based on your Kin standing decides whether
   Sigtrygg survives his wounds.)*

### Part C: Who are you now?

*Dawn. Haldwick's walls. The fires are out. Smoke drifts over the sea. WYNSTAN and
EYDIS stand on either side of Ulfr. (Either of them is absent if you lost them along
the way. They might be dead, gone, or enemies.)*

**WYNSTAN:** The men are asking what to put on the banner. Saxon boar? Danish raven?
They're getting restless, and frankly so am I.

**EYDIS:** They're asking something simpler than that.

**WYNSTAN:** *(nods)* They want to know what to call you.

**EYDIS:** So. Who are you now?

`▶ CHOICE: The final choice`
1. **"Aldric. Son of Eadwulf. Lord of Haldwick."**
   **WYNSTAN:** *(quietly)* Welcome home.
   **EYDIS:** *(a little sad; she grips his arm anyway)* Aldric, then. I'll get used to
   it. Eventually.
2. **"Ulfr. Son of Sigtrygg."**
   **EYDIS:** *(fierce grin)* Ha! I told Father. *Never* a Saxon.
   **WYNSTAN:** *(sighing)* I'll start writing the saga, then. In Latin. Out of spite.
3. **"Both."** *(Needs Kin AND Crown at Trusted or higher.)*
   **ULFR:** I was born Aldric. I was raised Ulfr. I've spent my whole life being told
   to pick one. *(He looks out over Saxon farms and Danish longships in the harbour.)*
   I'm done picking. Haldwick will be a hall for both.
   **WYNSTAN:** *(after a long pause)* That's either the wisest thing I've ever heard or
   the stupidest.
   **EYDIS:** Same thing, with him.

*Camera pulls back over Haldwick. Cut to the epilogue that matches your faction
standings.*
