/* The Wolf of Two Bloods: PROLOGUE "The Night of Wolves"
 * Haldwick, Northumbria, Year of Our Lord 867. Aldric is eight.
 * Then the montage: Sigtrygg's steading 871 (age 12) and the first raid 875 (age 16).
 * Scenes: pro_*  ·  Ends with goto 'ch1_start'.
 * Content only: this file registers scenes and the chapter, nothing else runs at load.
 * New flags used here (all prefixed pro_):
 *   pro_asked_danes, pro_asked_sword, pro_asked_grandfather   what Aldric asked his father
 *   pro_saw_leofrun, pro_saw_osric, pro_saw_bishop            hall visits done
 *   pro_promised_leofrun, pro_hwita_trick, pro_teased_leofrun  little sister
 *   pro_took_osric_penny, pro_refused_osric_penny              Osric's coin
 *   pro_confessed_cake, pro_lied_cake                           the bishop's honey cake
 *   pro_osric_saw_you                                           peeked during the quarrel
 *   pro_postern_screamed, pro_postern_ran, pro_postern_hwita    reaction at the gate
 *   pro_called_for_leofrun                                      screamed her name from the ship
 *   pro_told_sigtrygg_gate                                      told Sigtrygg about the man at the gate (871)
 *   pro_eydis_friend                                            accepted little Eydis's knife
 *   pro_norse_answer, pro_english_answer                        the language lesson
 *   pro_wall_held, pro_wall_broke                               result of the first shield-wall
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;

  /* ---------------------------------------------------------------- tiny node helpers */
  function S(who, text, mood, lang) {
    var n = { t: 'say', who: who, text: text };
    if (mood) n.mood = mood;
    if (lang) n.lang = lang;
    return n;
  }
  function AS(who, name, text, mood, lang) {
    var n = S(who, text, mood, lang);
    n.name = name;
    return n;
  }
  function N(text) { return { t: 'narrate', text: text }; }
  function T(text) { return { t: 'think', text: text }; }
  function B(bg, fx, camera) {
    var n = { t: 'bg', bg: bg };
    if (fx) n.fx = fx;
    if (camera) n.camera = camera;
    return n;
  }
  function A(name) { return { t: 'ambient', name: name }; }
  function M(name) { return { t: 'music', name: name }; }
  function X(name) { return { t: 'sfx', name: name }; }
  function W(ms) { return { t: 'wait', ms: ms }; }
  function E(effects) { return { t: 'effects', effects: effects }; }
  function G(scene) { return { t: 'goto', scene: scene }; }
  function IF(cond, then, els) {
    var n = { t: 'if', cond: cond, then: then };
    if (els) n.else = els;
    return n;
  }
  function C(prompt, options, timer) {
    var n = { t: 'choice', options: options };
    if (prompt) n.prompt = prompt;
    if (timer) n.timer = timer;
    return n;
  }
  function CS(shots) { return { t: 'cutscene', shots: shots }; }

  var NOR = 'norse', ENG = 'english';
  var SCOP = 'Godric the Scop';
  var BISHOP = 'Bishop Wigmund';
  var MERCHANT = 'Radbod the Frisian';

  Game.registerScenes({

    /* =================================================================== OPENING */
    pro_start: [
      { t: 'chapter', act: 'Prologue', title: 'The Night of Wolves', subtitle: 'Born Saxon',
        place: 'Haldwick, Northumbria', year: 'Year of Our Lord 867' },
      M('title'),
      A('sea'),
      CS([
        { bg: 'title', fx: 'fog', camera: 'drift', fade: 'in',
          caption: 'Northumbria. The Year of Our Lord 867.' },
        { bg: 'title', fx: 'fog', camera: 'panRight',
          caption: 'Two summers ago a Great Army of Danes came over the whale-road. Last winter they took Jorvik, and set a frightened Saxon on its throne to collect their silver.' },
        { bg: 'longship_sea_night', fx: 'fog', camera: 'panLeft', sfx: 'horn', ambient: 'sea',
          caption: 'Their ships go wherever the rivers go. Men say the Danes do not sleep in winter. Men say a great many things, and lock their doors.' },
        { bg: 'haldwick_yard_night', fx: 'fog', camera: 'zoomIn', fade: 'black', ambient: 'wind',
          caption: 'Haldwick stands on a fist of black rock above the sea. Its walls have never fallen. Not to Picts. Not to Mercians. Not to anyone.' },
        { bg: 'haldwick_yard_night', fx: 'fog', camera: 'panLeft',
          caption: 'On the seaward side there is a small gate, the postern, barred with oak. At dusk each night an old shield-man named Cenwulf tests the bar with both hands.' },
        { bg: 'haldwick_yard_night', camera: 'drift',
          caption: 'He has done it for twenty years. Tonight he did it too. The bar was sound.' },
        { bg: 'haldwick_hall_feast', fx: 'embers', camera: 'zoomIn', fade: 'black', ambient: 'crowd', music: 'feast', sfx: 'cheer',
          caption: 'Tonight is the Winterfylleth feast, the first full moon of winter. Ealdorman Eadwulf has opened his hall to every thegn, priest and fisherman in his lands.' },
        { closeup: { id: 'eadwulf', mood: 'smile' }, who: 'eadwulf',
          text: 'Eat! Drink! The harvest is in, the walls are high, and the Danes are a long way south. Haldwick toasts its own!' },
        { closeup: { id: 'osric', mood: 'smile' },
          caption: 'At his right hand sits his younger brother Osric, who smiles at every guest and remembers every name.' },
        { closeup: { id: 'leofrun_child', mood: 'smile' },
          caption: 'Under the high table, his daughter Leofrun, four years old, is feeding the hall dog things she should not.' },
        { closeup: { id: 'aldric_child', mood: 'neutral' }, fade: 'out',
          caption: 'And his son Aldric, eight winters old, is about to learn the first lesson of the sword.' }
      ]),
      G('pro_feast')
    ],

    /* =================================================================== THE FEAST */
    pro_feast: [
      B('haldwick_hall_feast', 'embers', 'drift'),
      A('crowd'),
      M('feast'),
      E({ codex: ['aldric_child', 'eadwulf'] }),
      N('The great hall of Haldwick is thick with smoke and noise. Rushes on the floor, ale on the rushes, dogs under every table. Forty torches burn along the carved posts, and the long fire down the middle of the hall spits fat from a whole roasting ox.'),
      N('At the far end, beneath a hanging of blue cloth stitched with gold boars and ships, stands the high seat of Haldwick: oak black with age, its arms carved into two wolves biting their own tails.'),
      N('A scop with a six-stringed harp stands by the fire and waits, patient as a heron, until the hall gives him its silence.'),
      X('drum'),
      AS('saxon_villager', SCOP, '*Hear of the rock that the sea cannot swallow, hear of the hall where the hearth never dies...*', 'smile'),
      AS('saxon_villager', SCOP, '*Three hundred winters the waves have come hungry, three hundred winters they broke on the stone...*', 'smile'),
      AS('saxon_villager', SCOP, '*Gold for the giver and ale for the shield-men, and woe to the stranger who knocks with a blade.*', 'smile'),
      X('cheer'),
      N('The hall roars and pounds the tables. Someone throws the scop a silver penny; he catches it without missing a note.'),
      S('eadwulf', 'Aldric! There you are. Come here, before some drunk thegn mistakes you for a footstool.', 'smile'),
      N('Your father sits in the wolf-armed chair like he grew out of it: broad, brown-bearded, a gold torc at his throat and a blue cloak pinned with a garnet brooch the size of an egg. His hand is warm and heavy on your head.'),
      S('eadwulf', 'Look at them, son. Every man in this hall eats because Haldwick stands. That is what a lord is. Not the chair. The *wall*.', 'neutral'),
      S('eadwulf', 'One day this will all be your trouble. Tonight, though, it\'s mine, and you may ask me one question before your mother\'s ghost tells me to send you to bed.', 'smile'),
      C('Ask your father:', [
        { text: '“Will the Danes come here?”',
          effects: { flag: 'pro_asked_danes' },
          then: [
            N('The table nearest the high seat goes a little quieter. Your father does not.'),
            S('eadwulf', 'They might. They\'ve taken Jorvik, and a wolf that\'s eaten once comes back hungry.', 'neutral'),
            S('eadwulf', 'But Haldwick has a wall, a gate, forty good spears, and a lord who does not frighten. Let them come. The sea will be glad of the company.', 'smile'),
            T('Father isn\'t afraid of anything. So I won\'t be either.')
          ] },
        { text: '“When can I have a real sword?”',
          effects: { flag: 'pro_asked_sword' },
          then: [
            S('eadwulf', 'Ha! When Cenwulf says so, and not a day before. He taught *me*, you know. I wanted a real sword at eight as well.', 'smile'),
            S('eadwulf', 'I got one at twelve, and a scar to go with it the same afternoon. A sword is a promise, Aldric. You don\'t make promises you can\'t keep.', 'neutral'),
            T('Twelve. That\'s forever away.')
          ] },
        { text: '“Tell me about Grandfather again. The one who fought the Picts.”',
          effects: { flag: 'pro_asked_grandfather' },
          then: [
            S('eadwulf', 'Again? Saints, you\'ll know it better than the scop soon.', 'smile'),
            S('eadwulf', 'Eadbald of Haldwick held the postern for a whole night with six men while the Picts burned the boats on the strand. In the morning there were six men and forty dead Picts, and he said only one thing.', 'neutral'),
            S('player', '“Somebody bar the gate. I\'m tired.”', 'smile'),
            S('eadwulf', 'That\'s my boy. Never forget it: a gate is only as strong as the man who holds the bar.', 'smile')
          ] }
      ]),
      N('A thegn leans over to whisper in your father\'s ear. Eadwulf\'s smile thins. He nods and pats your shoulder.'),
      S('eadwulf', 'Go on, then. Eat something that isn\'t honey. Find Cenwulf; he\'s been threatening to teach you all evening.', 'neutral'),
      G('pro_hall')
    ],

    /* The hall: a small free-roam loop before the lesson */
    pro_hall: [
      B('haldwick_hall_feast', 'embers', 'drift'),
      IF({ notFlag: 'pro_hall_seen' }, [
        N('The feast swirls around you: harp and laughter, the smell of roast fat and wet wool, Hwita barking somewhere under the tables, the sea-wind thumping on the shutters like a drunk who wants to come in.'),
        E({ flag: 'pro_hall_seen' })
      ], [
        N('The feast roars on. Somebody has started a song about a goat and the scop has given up trying to stop them.')
      ]),
      C('Where do you go?', [
        { text: 'Crawl under the high table to Leofrun and the dog.', if: { notFlag: 'pro_saw_leofrun' }, goto: 'pro_hall_leofrun' },
        { text: 'Watch Uncle Osric charming the guests.', if: { notFlag: 'pro_saw_osric' }, goto: 'pro_hall_osric' },
        { text: 'Steal a honey cake from the bishop\'s end of the table.', if: { notFlag: 'pro_saw_bishop' }, goto: 'pro_hall_bishop' },
        { text: 'Find Cenwulf. He promised you a lesson.', goto: 'pro_scar' }
      ])
    ],

    pro_hall_leofrun: [
      B('haldwick_hall_feast', 'embers', 'zoomIn'),
      E({ flag: 'pro_saw_leofrun', codex: 'leofrun_child' }),
      N('Under the high table it is a different country: a forest of legs, a carpet of dropped bread, and in the middle of it your sister Leofrun, four years old, cross-legged, with the hall dog\'s great white head in her lap.'),
      N('Hwita is a hound bred for wolves and raised as a pillow. She thumps her tail when she sees you and does not get up.'),
      S('leofrun_child', 'Aldric! This is my castle. You have to say the password.', 'smile'),
      S('player', 'What\'s the password?'),
      S('leofrun_child', 'It\'s “Leofrun is the wolf-queen and Hwita is her wolf.”', 'smile'),
      S('player', 'That\'s not a password, that\'s a whole song.'),
      S('leofrun_child', 'Say it or you can\'t come in.', 'angry'),
      C('Your little sister waits, very serious.', [
        { text: '“Leofrun is the wolf-queen, and I\'ll guard her castle for ever. I promise.”',
          effects: { flag: 'pro_promised_leofrun', bond: { leofrun: 1 } },
          hint: 'A promise. Leofrun will remember the white dog, if nothing else.',
          then: [
            N('She considers this with tremendous gravity, then throws both arms around your neck. She smells of honey and dog.'),
            S('leofrun_child', 'For ever and ever? Even when you\'re old and smelly like Cenwulf?', 'smile'),
            S('player', 'For ever and ever.'),
            T('It was easy to say. It was the easiest thing in the world.')
          ] },
        { text: '(Teach Hwita to “speak” for a crust of bread.)',
          effects: { flag: 'pro_hwita_trick', bond: { leofrun: 1 } },
          then: [
            N('You hold up a crust. Hwita\'s ears lift. “Speak,” you whisper, and she gives one deep, solemn *woof* that makes three thegns above you spill their ale.'),
            S('leofrun_child', 'Again! Make her do it again! Hwita, *speak*!', 'smile'),
            N('Hwita speaks. Hwita speaks eleven more times. Leofrun laughs until she gets hiccups, and you laugh at her hiccups, and for a little while the world is exactly the size of the space beneath a table.')
          ] },
        { text: '“Wolf-queens don\'t have hiccups.” (Tease her.)',
          effects: { flag: 'pro_teased_leofrun' },
          then: [
            S('leofrun_child', 'I DON\'T have hiccups! *Hic.* That one was Hwita!', 'angry'),
            N('She pelts you with bread until you surrender. Hwita eats the ammunition.')
          ] }
      ]),
      S('leofrun_child', 'Hwita\'s been looking at the bishop\'s fish all night. Like this.', 'smile'),
      N('She makes a face of such pure, devoted greed that you have to bite your sleeve not to laugh out loud.'),
      T('If Hwita steals that fish, Father will have to pretend to be angry. That\'ll be worth seeing.'),
      G('pro_hall')
    ],

    pro_hall_osric: [
      B('haldwick_hall_feast', 'embers', 'panRight'),
      E({ flag: 'pro_saw_osric', codex: 'osric' }),
      N('Your uncle Osric never sits still at a feast. He moves down the tables like a man walking through his own orchard, touching a shoulder here, filling a cup there, laughing at jokes before they are finished.'),
      N('He is handsomer than your father, people say. His beard is neat and greying, his robe is a green so deep it looks wet, and his voice could talk a cat out of a tree.'),
      N('Tonight he has his arm around a fat Frisian merchant with ink on his fingers.'),
      AS('dane_settler', MERCHANT, 'The roads south are closed, lord. Closed! Every cart from Jorvik pays the heathens twice before it pays the king once.', 'sad'),
      S('osric', 'And yet here you are, Radbod, with a new cloak and a full belly. The Danes are terrible for trade, I hear, and wonderful for traders.', 'smile'),
      AS('dane_settler', MERCHANT, 'Ha! Well. A man has to eat.', 'smile'),
      S('osric', 'He does. And a sensible man pays for his supper instead of arguing with the cook. Silver is cheaper than blood, my friend. I keep telling my brother so.', 'smile'),
      N('He sees you. His face lights up as if you were the guest he had been waiting for all night.'),
      S('osric', 'Nephew! Come here, let me look at you. Radbod, this is the heir of Haldwick. Bow, man, he\'ll be your lord one day.', 'smile'),
      AS('dane_settler', MERCHANT, 'My lord.', 'smile'),
      S('osric', 'You\'ve grown a hand\'s breadth since harvest. You\'ll be taller than your father. Taller than me, certainly, which is no great feat.', 'smile'),
      N('He presses something cold into your palm: a new silver penny, bright as a fish-scale.'),
      S('osric', 'For you. Don\'t tell your father. He thinks silver spoils boys. I think boys who have never held silver grow into men who can\'t count it.', 'smile'),
      C('The penny is warm from his hand.', [
        { text: 'Take it. “Thank you, Uncle.”',
          effects: { silver: 1, flag: 'pro_took_osric_penny' },
          then: [
            S('osric', 'There. Our secret. Uncles and nephews must have secrets, or what are uncles for?', 'smile'),
            T('Uncle Osric always gives the best presents. Father only gives lessons.')
          ] },
        { text: 'Give it back. “Father says I\'m not to take gifts at table.”',
          effects: { flag: 'pro_refused_osric_penny' },
          then: [
            N('For a moment, only a moment, something goes still behind Osric\'s smile, like a fish turning deep under water.'),
            S('osric', 'Does he. Your father says a great many things, Aldric.', 'neutral'),
            S('osric', '...And he is quite right, of course. Quite right. You\'re his son through and through.', 'smile'),
            N('He laughs and ruffles your hair, and turns back to the merchant. The penny vanishes into his sleeve.')
          ] }
      ]),
      N('As he raises his cup to the next table, his rings click against the silver rim. He wears a great many rings.'),
      G('pro_hall')
    ],

    pro_hall_bishop: [
      B('haldwick_hall_feast', 'embers', 'panLeft'),
      E({ flag: 'pro_saw_bishop' }),
      N('Bishop Wigmund of Haldwick is round and pink and smells of beeswax. He sits at the end of the high table with a platter in front of him that holds a whole baked sea-trout, glistening with butter and decorated with leeks, which he is saving for after the blessing.'),
      N('Next to the trout, unguarded, sits a pyramid of honey cakes.'),
      N('You go low. You go slow. You are a wolf in the reeds. Your hand closes on the top cake...'),
      AS('saxon_monk', BISHOP, 'Thou shalt not steal, young Aldric. Exodus, twenty, verse fifteen.', 'neutral'),
      N('He has not even turned his head.'),
      C('Caught.', [
        { text: '“I\'m sorry, Father Bishop. It was me.” (Confess.)',
          effects: { church: 2, flag: 'pro_confessed_cake' },
          then: [
            AS('saxon_monk', BISHOP, 'Hm. An honest thief. That\'s rarer than an honest bishop, though don\'t repeat that.', 'smile'),
            AS('saxon_monk', BISHOP, 'Take the cake. Penance: you will say one Pater Noster before you sleep, and you will say it *properly*, not in that gabble your nurse taught you.', 'smile')
          ] },
        { text: '“It was Hwita, Father Bishop. She\'s very clever.” (Lie.)',
          effects: { flag: 'pro_lied_cake' },
          then: [
            AS('saxon_monk', BISHOP, 'Hwita. Hwita has learned to use her paws as hands, has she, and to wear a blue tunic?', 'neutral'),
            AS('saxon_monk', BISHOP, 'Take the cake, little liar. God sees everything, but He is also, mercifully, very patient. I am only moderately patient.', 'smile')
          ] }
      ]),
      AS('saxon_monk', BISHOP, 'In two winters, your father tells me, you\'re to go to the brothers at St. Cuthred\'s to learn your letters. They will make a scholar of you yet.', 'smile'),
      S('player', 'I don\'t want to be a scholar. I want to be a shield-man like Cenwulf.'),
      AS('saxon_monk', BISHOP, 'Cenwulf cannot write his own name. He signs with a little drawing of a sword. Badly.', 'smile'),
      AS('saxon_monk', BISHOP, 'A man who can read, Aldric, can find out what other men have hidden. Never forget that.', 'neutral'),
      N('You escape with your cake. Behind you, the bishop returns to his blessing with one eye on the trout.'),
      T('St. Cuthred\'s is far up the coast. Two winters is ages. Anything could happen in two winters.'),
      G('pro_hall')
    ],

    /* =================================================================== PART A: THE SCAR */
    pro_scar: [
      B('haldwick_hall_feast', 'embers', 'zoomIn'),
      M('feast'),
      E({ codex: 'cenwulf' }),
      N('Cenwulf has claimed a quiet corner by the doors, away from the fire, where the rushes are dry and there is room to swing. He is your father\'s oldest shield-man: grey-streaked beard, a face like a split log, and two wooden practice swords across his knees.'),
      S('cenwulf', 'There he is. The terror of the honey cakes. Pick it up, lord. Show me what you remember.', 'smile'),
      N('You take the wooden sword. You swing. He taps it aside without looking.'),
      S('cenwulf', 'Again. Feet apart. No, lad, you\'re standing like a heron. Again.', 'neutral'),
      X('shield_hit'),
      N('Swing. Tap. Swing. Tap. Your arms burn. He hasn\'t even stood up.'),
      S('cenwulf', 'Better. Now your elbow\'s flapping like washing. A sword-arm is a gate: you keep it shut till you want something through it.', 'neutral'),
      S('player', 'Wooden swords are for babies. Let me hold yours.'),
      S('cenwulf', 'When you\'ve a beard.', 'smile'),
      T('He always says that. Father had a real sword at twelve. I\'m nearly nine. That\'s nearly twelve.'),
      N('His real sword hangs at his belt in a scabbard of worn red leather. The hilt is bound in silver wire. It is the most beautiful thing you have ever seen.'),
      CS([
        { bg: 'haldwick_hall_feast', fx: 'embers', camera: 'zoomIn', sfx: 'sword',
          caption: 'You lunge for it. Not the hilt: the blade, where it shows bright above the scabbard\'s mouth.' },
        { closeup: { id: 'aldric_child', mood: 'hurt', detail: 'scar' }, sfx: 'heartbeat', fade: 'red',
          caption: 'The edge opens your palm like a letter. For a moment there is no pain at all. Then there is a great deal of it.' },
        { closeup: { id: 'aldric_child', mood: 'hurt' },
          caption: 'Blood runs down your wrist. You gasp. You do not cry. You will not cry, not in front of Cenwulf, not in your father\'s hall.' },
        { closeup: { id: 'cenwulf', mood: 'shock' }, who: 'cenwulf', text: 'Christ\'s bones, boy! Give it here. Give it *here*.', mood: 'shock' }
      ]),
      N('Cenwulf is on his knees in an instant. He tears a strip from his own sleeve with his teeth and binds your hand, tight and quick, the way he must have bound a hundred wounds on a hundred battlefields.'),
      S('cenwulf', 'There.', 'neutral'),
      S('cenwulf', 'First lesson of the sword, and the only one that matters: the sharp end belongs to the other fellow.', 'smile'),
      N('He grins at you, gap-toothed, and squeezes your bound fist.'),
      S('cenwulf', 'You\'ll carry that mark all your life. Every time you see it, think of old Cenwulf telling you so.', 'smile'),
      E({ flag: 'scar_given', quest: { id: 'pro_scar', title: 'The First Lesson', status: 'done', text: 'You grabbed Cenwulf\'s sword by the blade and opened your palm. “The sharp end belongs to the other fellow.” You will carry the scar all your life.' } }),
      C('Your hand throbs under the bandage.', [
        { text: '“It doesn\'t even hurt.”',
          then: [
            S('cenwulf', 'Liar. It hurts like the devil\'s kiss. But you said it with a straight face, and that\'s half of being a shield-man.', 'smile')
          ] },
        { text: '“Will Father be angry?”',
          then: [
            S('cenwulf', 'With you? No. With me? Oh, aye. He\'ll make me muck out the stables till Easter.', 'smile'),
            S('cenwulf', 'Worth it. Every lord of Haldwick has a scar from old Cenwulf. You\'re in good company now.', 'neutral')
          ] },
        { text: '“Teach me the second lesson.”',
          then: [
            S('cenwulf', 'Ha! Bleeding on my boots and asking for more. You\'re your grandfather all over.', 'smile'),
            S('cenwulf', 'Second lesson: always know where the door is. In a hall, on a ship, in a fight. Always know your way out, and who\'s standing in it.', 'neutral'),
            T('I\'ll remember that. I\'ll remember everything.')
          ] }
      ]),
      W(400),
      X('footstep'),
      N('Small feet slap across the rushes. Leofrun arrives at full gallop, braids flying, face scarlet with joy and outrage.'),
      S('leofrun_child', 'Aldric! Hwita stole a whole fish off the bishop\'s plate!', 'smile'),
      S('player', 'Good dog.', 'smile'),
      IF({ flag: 'pro_saw_bishop' }, [
        T('The *trout*. The whole buttered trout, before the blessing. Hwita, you hero.')
      ]),
      S('cenwulf', 'Ha! The bishop\'s fish? That dog has more courage than half the fyrd.', 'smile'),
      N('Across the hall, Bishop Wigmund is standing, purple, holding an empty platter. A white shape streaks between the benches with something silver and dripping in its jaws, and vanishes behind the great blue hanging at the back of the hall.'),
      S('leofrun_child', 'She went behind the tapestry! Get her, Aldric, get her before the bishop excommunicates her!', 'smile'),
      S('cenwulf', 'Go on. Keep that hand up. And Aldric?', 'neutral'),
      S('cenwulf', 'Not a word to your father about the sword. I\'ll tell him myself. Tomorrow. When he\'s sober and I\'m not.', 'smile'),
      G('pro_tapestry')
    ],

    /* =================================================================== PART B: TWO BROTHERS */
    pro_tapestry: [
      B('haldwick_hall_feast', 'smoke', 'zoomIn'),
      M('tension'),
      A('fire'),
      N('Behind the great hanging there is a narrow gap and a door to the side chamber where your father keeps his tally-sticks and his strongbox. It is dark back here, and it smells of dust and fish.'),
      N('Hwita is under a bench, working on the trout with tremendous concentration. You crouch to grab her collar.'),
      N('Then voices, close, on the other side of the half-open door. Low and angry. Your father, and your uncle.'),
      T('If they find me back here, I\'ll be sent to bed. Or worse, they\'ll stop talking.'),
      C('Hwita\'s tail is thumping against the bench.', [
        { text: 'Hold Hwita\'s muzzle and keep perfectly still.', then: [
          N('You wrap both arms around the dog. She sighs fishily into your ear and goes quiet. You make yourself small. You make yourself into a shadow.')
        ] },
        { text: 'Creep closer and peek through the gap in the door.', effects: { flag: 'pro_osric_saw_you' }, then: [
          N('You leave Hwita to her fish and inch forward until you can see through the crack: your father with his back to the wall, your uncle with his back to you, a single lamp between them.')
        ] }
      ]),
      S('osric', 'The Danes hold Jorvik, brother. *Jorvik!* They\'ll be at our walls by harvest. Pay them. Silver is cheaper than blood.', 'angry'),
      S('eadwulf', 'You feed a wolf once and it comes back every winter, hungrier.', 'angry'),
      S('eadwulf', 'Haldwick has never paid tribute. Not to Picts, not to Mercians, and not to heathens.', 'angry'),
      S('osric', 'Then Haldwick will burn, and you can have your principles carved on your gravestone.', 'angry'),
      S('osric', 'Half the lords of Northumbria have already paid. The king himself pays! Do you think you\'re holier than the king? Braver than Jorvik?', 'angry'),
      S('eadwulf', 'I think Jorvik paid and Jorvik fell anyway. I think every penny we send south buys an axe that comes back north.', 'neutral'),
      N('A long silence. The lamp gutters. When your father speaks again, his voice is tired, and gentler.'),
      S('eadwulf', 'Osric. You are my brother. There\'ll always be a place for you at my table.', 'sad'),
      N('A pause.'),
      S('eadwulf', 'But never in my seat.', 'neutral'),
      CS([
        { bg: 'haldwick_hall_feast', fx: 'smoke', camera: 'zoomIn', sfx: 'heartbeat',
          caption: 'Your uncle does not answer. He only lifts his cup.' },
        { closeup: { id: 'osric', mood: 'neutral', detail: 'ring' }, sfx: 'heartbeat', duration: 4200,
          caption: 'His hand tightens on the silver until the knuckles whiten. On his finger, a ring worked into the shape of a boar\'s head catches the lamplight.' },
        { closeup: { id: 'osric', mood: 'smile' }, who: 'osric', text: 'Of course, brother. Of course. I only want what\'s best for Haldwick.', mood: 'smile' }
      ]),
      E({ quest: { id: 'pro_ring', title: 'The Boar\'s-Head Ring', status: 'active', text: 'A silver ring shaped like a boar\'s head, on your uncle Osric\'s hand while he begged your father to pay the Danes. You did not know then why you remembered it.' } }),
      N('Your father pushes past him and back into the noise of the hall. Your uncle stays a moment longer, alone with the lamp. Then he follows.'),
      IF({ flag: 'pro_osric_saw_you' }, [
        N('At the door he stops. He turns his head, very slowly, and looks straight through the gap at you.'),
        S('osric', 'Well, well. Little pitchers have big ears.', 'smile'),
        N('He crouches. He is smiling, the warm, crinkled smile he wears for guests, and his voice is soft as fleece.'),
        S('osric', 'Grown men say foolish things when they\'ve drunk, Aldric. Your father and I love each other very much. Brothers quarrel. You and Leofrun quarrel, don\'t you?', 'smile'),
        S('player', 'Yes, Uncle.'),
        S('osric', 'There. So this is nothing. And nothing is not worth repeating, is it? Not to your father. Not to Cenwulf. Not to anyone.', 'smile'),
        N('He taps your nose with one finger. The boar\'s-head ring is very cold.'),
        S('osric', 'Good boy. Off to bed with you. It\'s a long night, and wolves are about.', 'smile'),
        T('I didn\'t know why my stomach felt like ice. He was smiling. Uncle Osric is always smiling.')
      ], [
        N('He does not see you. He passes so close that the hem of the green robe brushes Hwita\'s nose, and is gone.'),
        T('*Never in my seat.* I thought it was about the chair. Uncle Osric always wants to sit in Father\'s chair when Father is out hunting. I thought that was all.')
      ]),
      G('pro_night')
    ],

    /* =================================================================== NIGHT */
    pro_night: [
      B('haldwick_yard_night', 'fog', 'drift'),
      A('night'),
      M('tension'),
      N('The feast ends the way feasts end: a slow collapse of songs into snores. Thegns sleep where they fall, on benches, under tables, in the straw by the doors.'),
      N('Your nurse puts you to bed in the bower beside the hall, with Leofrun curled against your back like a hot little loaf. Your bandaged hand throbs with every heartbeat.'),
      N('From the bower\'s shutter you watched Cenwulf walk the wall at dusk, as he does every night, and test the postern bar with both hands. Strong as the rock itself.'),
      W(500),
      N('You wake in the dead of the night. Something is wrong. It takes you a moment to know what.'),
      N('Hwita always sleeps across the bower door. The door is open a crack, and Hwita is not there.'),
      S('leofrun_child', '*(mumbling, asleep)* ...wolf-queen... Hwita...', 'sad'),
      IF({ flag: 'pro_promised_leofrun' }, [
        T('I promised to guard her castle. Hwita is part of the castle. I\'ll find her and bring her back before Leofrun wakes up.')
      ], [
        T('If Hwita\'s out in the yard, the bishop\'s men will catch her and beat her for the fish. I have to find her first.')
      ]),
      N('You slip out of the blankets. The floor is freezing. You take your cloak and nothing else and ease the door open.'),
      N('The yard is a lake of fog and moonlight. Torches gutter on the wall-walk. A few guards drowse by the brazier at the main gate; a few drunks are still singing in the stables. You must cross the yard without being seen and sent back to bed.'),
      { t: 'stealth', config: { mission: 'pro_yard', title: 'The Night Yard', bg: 'haldwick_yard_night', armour: 'wool' },
        branches: {
          success: [
            N('You reach the seaward corner of the yard, where the wall runs down to the postern. No one saw you. You are a wolf in the reeds.')
          ]
        } },
      G('pro_postern')
    ],

    /* =================================================================== PART C: THE POSTERN */
    pro_postern: [
      B('haldwick_yard_night', 'fog', 'zoomIn'),
      A('night'),
      M('tension'),
      N('The postern is a low, black door in the seaward wall, sunk deep in the stone and barred with a beam of oak as thick as your body. Beyond it is a steep path down to the strand. You have never once seen it open.'),
      N('You hear a sound. It is very small and very clear in the fog: the scrape of wood on iron. A bolt sliding.'),
      CS([
        { bg: 'haldwick_yard_night', fx: 'fog', camera: 'zoomIn', sfx: 'heartbeat', ambient: 'night',
          caption: 'There is a man at the postern.' },
        { closeup: { id: 'hooded_man', mood: 'neutral' }, sfx: 'footstep',
          caption: 'He wears a Saxon cloak, deep-hooded. His face is a hole of shadow. He moves like someone who knows exactly where every guard is standing.' },
        { bg: 'haldwick_yard_night', fx: 'fog', camera: 'static', sfx: 'door',
          caption: 'He sets his shoulder under the oak bar and lifts. It comes up out of its brackets as if it weighed nothing at all.' },
        { closeup: { id: 'hooded_man', mood: 'neutral', detail: 'ring' }, duration: 4500, sfx: 'heartbeat',
          caption: 'A gleam of moonlight on his hand. Silver. A ring, shaped like a boar\'s head.' },
        { bg: 'haldwick_yard_night', fx: 'fog', camera: 'shake', sfx: 'door',
          caption: 'The postern swings open. Cold air off the sea rolls in, and with it the sound of the surf, and of oars.' },
        { bg: 'haldwick_yard_night', fx: 'fog', camera: 'zoomOut', music: 'battle',
          caption: 'Shadows pour through the gate. Many shadows. Helmeted, silent, with shields on their backs and axes in their hands.' },
        { closeup: { id: 'hooded_man', mood: 'neutral' },
          caption: 'The hooded man steps aside to let them pass, like a host at his own door. Then he is gone into the fog, and you never see his face.' }
      ]),
      E({ codex: 'hooded_man' }),
      T('The ring. I know that ring. I *know* that ring.'),
      C('The Danes are in the yard. They have not seen you yet.', [
        { text: 'Scream for the guards!', effects: { flag: 'pro_postern_screamed' }, then: [
          X('scream'),
          N('You scream until your throat tears. “DANES! DANES AT THE POSTERN!” A guard by the brazier lurches to his feet, fumbles for his spear, turns towards your voice—'),
          N('An axe takes him in the chest before he can shout. Another guard runs for the horn. You scream again. You scream until someone, somewhere on the wall, finally blows it.'),
          T('I warned them. I did. It was already too late.')
        ] },
        { text: 'Run for the hall. Run for Father.', default: true, effects: { flag: 'pro_postern_ran' }, then: [
          N('You run. You run as you have never run in your life, bare feet slapping the frozen mud, your bandaged hand clutched to your chest. Behind you, a Dane shouts something in a language you don\'t know, and laughs.'),
          N('A horn finally blows on the wall. Too late. Far too late.')
        ] },
        { text: '“Hwita!” Call the dog.', effects: { flag: 'pro_postern_hwita' }, then: [
          N('“Hwita!” From somewhere in the fog comes a deep, furious bark, and a great white shape hurls itself at the first Dane through the gate and bears him to the ground.'),
          N('The man howls. You hear the dog snarl, and then you are running, because Cenwulf told you, always know where the door is, and the door is full of axes.'),
          N('You do not see what happens to Hwita. You never find out.')
        ] }
      ], 10),
      G('pro_attack')
    ],

    /* =================================================================== THE ATTACK */
    pro_attack: [
      CS([
        { bg: 'haldwick_yard_night', fx: 'smoke', camera: 'shake', sfx: 'horn', ambient: 'battle', music: 'battle', fade: 'red',
          caption: 'The horn of Haldwick sounds over the sea for the last time.' },
        { bg: 'haldwick_yard_night', fx: 'embers', camera: 'panRight', sfx: 'fire_whoosh',
          caption: 'A torch arcs through the fog and lands on the stable thatch. For a heartbeat nothing happens. Then the whole roof goes up with a roar like a wave.' },
        { bg: 'haldwick_yard_night', fx: 'embers', camera: 'shake', sfx: 'scream',
          caption: 'Men stumble out of the stables, half-dressed, drunk, unarmed. The Danes are waiting for them.' },
        { closeup: { id: 'cenwulf', mood: 'angry' }, who: 'cenwulf', text: 'TO THE HALL! Shields to the hall! Guard the ealdorman! *Shields!*', mood: 'angry', sfx: 'shield_hit' },
        { bg: 'haldwick_yard_night', fx: 'sparks', camera: 'shake', sfx: 'sword',
          caption: 'Cenwulf with a half-buckled helmet, holding the hall steps with four men. Iron on iron. The sound fills your teeth.' },
        { bg: 'haldwick_hall_burning', fx: 'embers', camera: 'zoomIn', sfx: 'door', fade: 'black',
          caption: 'You get inside. You don\'t know how. Somebody\'s legs, a gap, the great doors, smoke.' },
        { closeup: { id: 'eadwulf', mood: 'angry' }, who: 'eadwulf', text: 'Aldric! Here! *Here*, boy!', mood: 'angry' },
        { bg: 'haldwick_hall_burning', fx: 'embers', camera: 'shake', sfx: 'fire_whoosh',
          caption: 'Your father in shirt and mail-coat, his sword bare, his gold torc gleaming red in the firelight. The roof-beams are catching. Burning thatch drips from the rafters like rain.' },
        { closeup: { id: 'eadwulf', mood: 'neutral' }, who: 'eadwulf', text: 'Under the table. Under the high table, now. Don\'t come out. Don\'t come out for anything.', mood: 'neutral' },
        { bg: 'haldwick_hall_burning', fx: 'smoke', camera: 'zoomIn', sfx: 'heartbeat', fade: 'black',
          caption: 'He shoves you down into the dark beneath the high table, among the bones and the spilled ale and the rushes, and turns to face the doors.' }
      ]),
      G('pro_table')
    ],

    /* =================================================================== PART D: THE WOLF'S EYES */
    pro_table: [
      B('haldwick_hall_burning', 'embers', 'shake'),
      A('fire'),
      M('battle'),
      N('Through the gap between the table and the floor you can see the hall: a red cave full of smoke and running shapes. You can see your father\'s legs, planted wide. You can see his sword.'),
      X('sword'),
      N('The first Dane who comes at him falls across the hearth. The second loses his hand. The third gets inside his guard and your father kills him with the pommel, the way Cenwulf taught you never to do because it\'s a trick for old men.'),
      N('Three Danes dead at his feet. The rest hang back, shouting to each other, waiting.'),
      T('He\'s winning. Father\'s winning. Nobody can beat Father.'),
      N('Then the shouting stops. Through the smoke, through the burning doorway, a man steps into the hall.'),
      CS([
        { bg: 'haldwick_hall_burning', fx: 'smoke', camera: 'zoomIn', sfx: 'drum', music: 'tension',
          caption: 'He is huge. He has to stoop under the burning lintel. A black beard, a bearskin on his shoulders, and a scar running down through one eye like a crack in a pot.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' }, sfx: 'heartbeat',
          caption: 'He does not shout. He does not hurry. He looks at the three dead men, and then at your father, as if he were pricing a horse.' },
        { closeup: { id: 'eadwulf', mood: 'angry' }, who: 'eadwulf', text: 'Aldric. Don\'t move. Whatever you hear, don\'t—', mood: 'angry' },
        { bg: 'haldwick_hall_burning', fx: 'embers', camera: 'shake', sfx: 'sword', fade: 'red', duration: 2600,
          caption: 'The axe falls.' },
        { bg: 'haldwick_hall_burning', fx: 'ash', camera: 'static', sfx: 'heartbeat', duration: 4200,
          caption: 'Your father drops to his knees in front of the table. Then forward, onto his face, an arm\'s length from you. His eyes are open. His torc is in the rushes.' },
        { closeup: { id: 'aldric_child', mood: 'hurt', detail: 'scar' }, sfx: 'heartbeat',
          caption: 'You bite down on your bandaged hand until the cut opens again and you taste your own blood. You do not make a sound. Not one.' }
      ]),
      E({ codex: 'hrolf' }),
      T('Don\'t move. Whatever you hear. Don\'t move. Don\'t move. Don\'t move.'),
      X('fire_whoosh'),
      N('The huge man wipes his axe on your father\'s cloak. Then he turns, and puts his boot against the high table, and kicks it over.'),
      B('haldwick_hall_burning', 'embers', 'zoomIn'),
      N('Light and heat crash down on you. You are on your back in the rushes with your bloody hand in your mouth, and the scarred man is looking down at you.'),
      S('hrolf', 'There\'s the whelp. Our friend paid for the whole litter.', 'smile', NOR),
      T('I didn\'t understand the words. I understood the axe. He lifted it the way you\'d lift a stick to kill a rat.'),
      X('heartbeat'),
      N('A huge hand closes on his wrist and stops the axe at the top of its arc.'),
      CS([
        { closeup: { id: 'sigtrygg', mood: 'angry' }, sfx: 'shield_hit',
          caption: 'A second man. Broad as a door, grey-bearded, the grey beard twisted into two braids. Blood on his mail. Old scars on his hands. His grip does not move.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' }, who: 'sigtrygg', text: 'Your friend paid for the father. He said nothing about pups.', mood: 'neutral', lang: 'norse' }
      ]),
      E({ codex: 'sigtrygg' }),
      S('hrolf', 'He doesn\'t need to say it. A boy grows. A boy remembers.', 'angry', NOR),
      S('sigtrygg', 'A boy forgets, if he\'s raised right. Look at him, Hrolf. Look. He\'s chewing his own hand to keep quiet.', 'neutral', NOR),
      N('The grey-bearded man lets go of the axe and crouches in front of you, close, so close you can smell the smoke and sweat on him. His eyes are pale and hard and, somehow, not unkind.'),
      S('sigtrygg', 'Name, boy?', 'neutral', ENG),
      T('He speaks English. Badly, like a Frisian. He killed my father. No. The other one killed my father. They\'re the same. They\'re all the same.'),
      C('The grey Dane waits for your answer. The hall burns around you.', [
        { text: '“Aldric. Son of Eadwulf.”',
          effects: { name: 1, flag: 'name_said' },
          then: [
            N('Your voice comes out cracked and small, but it comes out. You say it the way your father would have said it.'),
            S('sigtrygg', 'Brave. A brave fool, like his father.', 'smile', NOR),
            S('hrolf', 'Brave fools grow into brave men with long memories.', 'angry', NOR)
          ] },
        { text: '(Say nothing. Stare at him.)', default: true,
          effects: { name: -1, flag: 'stayed_silent' },
          then: [
            N('You say nothing. You look at him. You look at him with everything you have, and you do not blink, and you do not cry.'),
            S('sigtrygg', 'Not a word. Not a tear. Look at those eyes, Hrolf.', 'smile', NOR),
            S('hrolf', 'I see them. I\'ve seen them on wolves, right before I killed them.', 'angry', NOR)
          ] },
        { text: '(Spit in his face.)',
          effects: { name: -1, flag: 'spat_at_sigtrygg' },
          then: [
            N('You spit. It is mostly blood from your hand. It hits him square in the beard.'),
            N('For a moment the whole hall seems to hold its breath. Then the grey Dane throws back his head and laughs, a great bark of a laugh, and wipes his beard with the back of his fist.'),
            S('sigtrygg', 'Ha! Odin\'s ravens, he has teeth.', 'smile', NOR),
            S('hrolf', 'Then pull them.', 'angry', NOR)
          ] }
      ], 15),
      S('sigtrygg', 'This one has wolf\'s eyes.', 'neutral', NOR),
      N('He stands and lifts you under one arm like a sack of meal. You kick. It makes no difference at all.'),
      S('sigtrygg', 'Ulfr, then. That\'s your name now.', 'smile', NOR),
      S('hrolf', 'Sigtrygg—', 'angry', NOR),
      S('sigtrygg', 'Touch him, Hrolf, and you\'ll answer to me.', 'angry', NOR),
      T('“Ulfr.” I didn\'t know it was a word. I didn\'t know it was going to be my name for the next fifteen years.'),
      E({ quest: { id: 'pro_night', title: 'The Night of Wolves', status: 'done', text: 'Haldwick fell in a single night. A hooded man opened the postern. A scarred Dane killed your father in front of the high table. A grey-bearded jarl carried you out of the fire and called you Ulfr.' } }),
      G('pro_carried')
    ],

    /* =================================================================== CARRIED OUT */
    pro_carried: [
      CS([
        { bg: 'haldwick_hall_burning', fx: 'embers', camera: 'panLeft', ambient: 'fire', music: 'sorrow', fade: 'black',
          caption: 'Over the grey Dane\'s shoulder, upside down, you watch your father\'s hall burn.' },
        { bg: 'haldwick_hall_burning', fx: 'embers', camera: 'drift', sfx: 'fire_whoosh',
          caption: 'The blue hanging with its golden boars and ships goes up in one sheet of flame. The wolf-armed chair stands alone in the smoke, empty.' },
        { bg: 'haldwick_yard_night', fx: 'smoke', camera: 'panRight', sfx: 'scream',
          caption: 'The yard is full of the dead. Danes are carrying out chests, cloaks, the bishop\'s silver. Nobody is fighting any more.' },
        { bg: 'haldwick_yard_night', fx: 'embers', camera: 'zoomIn', sfx: 'door',
          caption: 'The postern stands wide open. Somebody has propped it with a rock so it won\'t swing shut.' },
        { bg: 'longship_sea_night', fx: 'fog', camera: 'drift', ambient: 'sea', sfx: 'splash',
          caption: 'Down the steep path. The strand. A long black ship with a carved head, men wading out to her, throwing plunder over the side.' },
        { bg: 'haldwick_exterior_burning', fx: 'embers', camera: 'zoomOut', fade: 'black', duration: 5000,
          caption: 'From the sea, Haldwick is a torch on a black rock. Three hundred winters, and it burns in one night.' },
        { bg: 'haldwick_exterior_burning', fx: 'ash', camera: 'drift', duration: 5200,
          caption: 'And over the water, over the oars and the roar of the fire, very small and very far away, you hear a child crying. Crying your name.' },
        { closeup: { id: 'aldric_child', mood: 'sad', detail: 'eyes' }, sfx: 'heartbeat',
          caption: 'Leofrun.' }
      ]),
      B('longship_sea_night', 'ash', 'drift'),
      A('sea'),
      M('sorrow'),
      IF({ flag: 'pro_promised_leofrun' }, [
        T('I promised her. For ever and ever. I promised.')
      ], [
        T('She\'s alone in there. She\'s four. She\'s alone in there.')
      ]),
      C('The ship is pulling away from the strand.', [
        { text: 'Scream her name across the water.',
          effects: { name: 1, flag: 'pro_called_for_leofrun' },
          then: [
            S('player', 'LEOFRUN! *LEOFRUN!*', 'hurt'),
            N('You scream it until your voice is gone. The Danes at the oars glance at you and then away, the way men look away from a dog howling over a dead master.'),
            N('The grey Dane says nothing. He sits down beside you on the sea-chest and puts his cloak over your shoulders, and you hate him, and you are too cold to throw it off.')
          ] },
        { text: 'Go still. Stare at the fire until there is nothing left to see.',
          effects: { name: -1 },
          then: [
            N('You do not scream. You sit on the sea-chest where they dropped you and you watch Haldwick burn until it is only a red star on the edge of the world, and then not even that.'),
            S('sigtrygg', 'Wolf\'s eyes. Ha. Not one tear.', 'neutral', NOR),
            N('He puts his cloak over your shoulders. You hate him. You are too cold to throw it off.')
          ] }
      ]),
      N('Haldwick sinks into the dark behind you. Ahead there is only the sea.'),
      W(700),
      G('pro_montage_871')
    ],

    /* =================================================================== MONTAGE I: 871, AGE 12 */
    pro_montage_871: [
      CS([
        { bg: 'longship_sea_day', fx: 'none', camera: 'panRight', fade: 'black', ambient: 'sea', music: 'sorrow',
          caption: 'The ship brings you south, and then up a wide brown river, to a steading in the fields outside Jorvik.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', ambient: 'wind',
          caption: 'The first winter, you do not speak at all. Not English, not Norse. You bite the hand of the first man who tries to cut your hair.' },
        { bg: 'sigtrygg_hall_yule', fx: 'embers', camera: 'zoomIn', ambient: 'fire',
          caption: 'Every night you dream of the postern. The bolt sliding. The silver glint. Every night you wake screaming in a language nobody in the hall understands.' },
        { bg: 'sigtrygg_hall_yule', fx: 'embers', camera: 'drift',
          caption: 'Every night, the jarl\'s small daughter creeps across the sleeping-platform and sits by you in the dark, and sings until you sleep. You don\'t understand the songs. You learn them anyway.' },
        { bg: 'steading_spring', fx: 'none', camera: 'panLeft', fade: 'black',
          caption: 'Spring comes. Then another winter. Then another. The words come back to you, but they come back in Norse.' },
        { bg: 'training_yard', fx: 'dust', camera: 'zoomIn', fade: 'white', music: 'title',
          caption: 'Sigtrygg\'s steading. The Year of Our Lord 871, though nobody here counts years that way. You are twelve.' }
      ]),
      G('pro_training')
    ],

    pro_training: [
      B('training_yard', 'dust', 'drift'),
      A('wind'),
      M('title'),
      N('The training yard is a square of beaten earth between the longhall and the byre, fenced with wattle and littered with broken practice-shields. In the summer it is dust. In the winter it is mud. Today it is both.'),
      N('Jarl Sigtrygg the Grey stands in the middle of it with a wooden sword in one hand and a linden shield on his arm, and he is grinning the way he only grins at a fight.'),
      S('sigtrygg', 'Four winters you\'ve been watching my men in this yard. Four winters with your nose on that fence like a calf at a gate. Today you come in.', 'smile'),
      S('sigtrygg', 'Pick it up. No, the *small* shield. You\'re not Thor.', 'smile'),
      N('He tosses you a practice sword. It is heavier than Cenwulf\'s wooden swords were. Everything here is heavier.'),
      T('Cenwulf used to say feet apart. Sigtrygg says the same thing in a different language. I hate that they\'re the same.'),
      S('sigtrygg', 'First, words. A man who can\'t name his tools can\'t use them. What do we call this?', 'neutral'),
      N('He raps his sword against your shield.'),
      C('What do you call the sword?', [
        { text: '“*Sverð.*” (Answer in Norse.)',
          effects: { name: -1, bond: { sigtrygg: 1 }, flag: 'pro_norse_answer' },
          then: [
            S('sigtrygg', '*Sverð.* Good. And when a skald sings of it?', 'smile'),
            S('player', 'The wound-wand. The blood-snake. Odin\'s flame.'),
            S('sigtrygg', 'Ha! Listen to him. You\'ve been sneaking into the skald\'s corner, haven\'t you? Good. A man should know what he\'ll be called when he\'s dead.', 'smile')
          ] },
        { text: '“Sword.” (Answer in English.)',
          effects: { name: 1, flag: 'pro_english_answer' },
          then: [
            N('Sigtrygg\'s grin goes away. Not angry. Just gone, like a lamp turned down.'),
            S('sigtrygg', 'In this yard we speak the tongue the gods understand, boy.', 'neutral'),
            S('sigtrygg', '...Your Saxon word is fine. Keep it. Keep it somewhere safe. But when you fight beside my men, you\'ll shout in Norse, or they\'ll take you for the enemy in the dark.', 'sad'),
            T('He didn\'t take the word from me. He told me to keep it. I don\'t understand him at all.')
          ] },
        { text: '“A stick.” (He\'s holding a wooden sword.)',
          effects: { bond: { sigtrygg: 1 } },
          then: [
            N('Sigtrygg looks at the wooden sword in his hand. He looks at you. Then he laughs so loud that the goats in the byre start bleating.'),
            S('sigtrygg', 'A stick! He\'s right, the little bastard. A stick! Hah!', 'smile'),
            S('sigtrygg', 'Fine. When I hit you with this *stick*, you\'ll call it whatever you like.', 'smile')
          ] }
      ]),
      X('footstep'),
      N('Someone vaults the wattle fence. A girl of ten with red-gold hair in two lopsided braids, a scraped chin, and a knife in her belt that is far too big for her.'),
      E({ codex: 'eydis' }),
      AS('eydis', 'Eydis (age 10)', 'Father! You said *I* could fight him first! You promised!', 'angry'),
      S('sigtrygg', 'I said you could fight him when he was ready. He\'s not ready. Look at him. He holds a sword like a spoon.', 'smile'),
      AS('eydis', 'Eydis (age 10)', 'Then I\'ll win quicker.', 'smile'),
      N('She turns that grin on you: sharp, gap-toothed, fearless. It is the same girl who sang to you in the dark. She has never once mentioned it, in daylight.'),
      AS('eydis', 'Eydis (age 10)', 'Saxon. Here. You can borrow it.', 'smile'),
      N('She holds out the too-big knife, hilt first.'),
      C('Eydis holds out her knife.', [
        { text: 'Take it. “I\'ll give it back when I beat you.”',
          effects: { bond: { eydis: 1 }, flag: 'pro_eydis_friend' },
          then: [
            AS('eydis', 'Eydis (age 10)', 'Then you\'ll be keeping it for ever. Ha!', 'smile'),
            N('She punches your arm, hard, and climbs the fence to watch, swinging her legs.'),
            T('Nobody here has ever given me anything they didn\'t have to. Except her. And the songs.')
          ] },
        { text: '“I\'m not a Saxon.” (Don\'t take it.)',
          effects: { name: -1 },
          then: [
            AS('eydis', 'Eydis (age 10)', 'Ha. Then why do you talk Saxon in your sleep?', 'smile'),
            N('Before you can answer she is back on top of the fence, swinging her legs and humming one of the night-songs, loudly, just to annoy you.'),
            T('I don\'t. I don\'t talk Saxon in my sleep. ...Do I?')
          ] }
      ]),
      S('sigtrygg', 'Enough. Shield up, Ulfr. Show me your feet.', 'neutral'),
      S('sigtrygg', 'I\'ll go slow. Watch my shoulders, not my sword; the shoulder moves first. Block when I strike. Strike when I\'ve struck. Don\'t be a hero.', 'neutral'),
      M('battle'),
      { t: 'combat',
        config: { mode: 'duel', enemies: ['sigtrygg_training'], title: 'The First Lesson: Sigtrygg', bg: 'training_yard',
          tutorial: true, loseMode: 'retry' },
        branches: {
          win: [
            X('cheer'),
            N('Your wooden sword gets past his shield and raps him on the knuckles. Not hard. But it gets there.'),
            N('Sigtrygg looks at his hand for a long moment. Eydis, on the fence, has stopped humming.'),
            S('sigtrygg', '...Well. Well, well.', 'smile'),
            AS('eydis', 'Eydis (age 10)', 'He was going *slow*, Father said so!', 'angry'),
            S('sigtrygg', 'I was. Not that slow.', 'smile'),
            E({ xp: 10, bond: { sigtrygg: 1 } })
          ]
        } },
      M('title'),
      N('Afterwards you sit together on the edge of the horse-trough, the jarl and the boy, while Eydis practises throwing her knife at the byre door and misses with tremendous enthusiasm.'),
      S('sigtrygg', 'You fight like someone taught you before. Someone who knew his trade. The feet. The way you keep your elbow in.', 'neutral'),
      S('player', 'Cenwulf. My father\'s shield-man.'),
      S('sigtrygg', 'Hm. Then he taught you well. I hope I didn\'t kill him.', 'neutral'),
      N('He says it simply, the way he says everything. Not cruel. Not sorry. Just a thing that might have happened.'),
      C('Something has been sitting on your chest for four years.', [
        { text: 'Tell him about the man at the postern.',
          effects: { flag: 'pro_told_sigtrygg_gate' },
          then: [
            S('player', 'That night. Before you came. I saw a man open the little gate. A Saxon, in a hood. He had a silver ring. Like a boar.'),
            N('Sigtrygg does not move. He is looking at the byre door, where Eydis\'s knife has finally stuck, quivering.'),
            N('He is quiet for a long time. Long enough that you think he hasn\'t heard. Long enough that you start to wish you hadn\'t said it.'),
            S('sigtrygg', 'Children dream, Ulfr.', 'neutral'),
            S('player', 'It wasn\'t a dream. I saw him. I saw his ring.'),
            S('sigtrygg', 'You were eight, and it was dark, and the world was burning. Children dream.', 'sad'),
            N('He gets up. He puts his big scarred hand on your head, the way your father used to, and then takes it away quickly, as if the hair were hot.'),
            S('sigtrygg', 'Let the dead sleep, boy. They\'ve earned it.', 'sad'),
            T('He didn\'t say I was lying. He never said I was lying. He just said children dream.')
          ] },
        { text: 'Ask him why he saved you.',
          then: [
            S('player', 'Why did you stop him? The one with the scar. Why didn\'t you let him kill me?'),
            S('sigtrygg', 'Hrolf.', 'neutral'),
            N('He says the name like a man spitting out a bone.'),
            S('sigtrygg', 'Because you had wolf\'s eyes. Because I had a daughter and no son. Because I\'d done enough that night that I wanted to carry one thing out of the fire instead of into it.', 'sad'),
            S('sigtrygg', 'Pick whichever reason you like. They\'re all true.', 'neutral'),
            T('He said “enough that night”. I didn\'t ask what he meant. I was twelve. I didn\'t want to know.')
          ] },
        { text: 'Say nothing. Watch Eydis miss.',
          then: [
            N('You say nothing. Sigtrygg says nothing. Eydis misses the door eleven times in a row and invents a new curse for every miss.'),
            N('It is the most comfortable silence you have had in four years.')
          ] }
      ]),
      S('sigtrygg', 'Listen to me now, because I\'ll say this once and then I\'ll deny it to anyone who asks.', 'neutral'),
      S('sigtrygg', 'Four winters you\'ve answered to Ulfr like a dog answers to a whistle: slow, and looking over its shoulder. No more of that.', 'neutral'),
      S('sigtrygg', 'The boy from that hall is ash. I watched it burn. The one standing in my yard with a stick in his hand and my daughter\'s knife in his belt is Ulfr, and he eats at my table, and any man who calls him anything else answers to me.', 'smile'),
      C('“What is your name?”', [
        { text: '“Ulfr.”',
          effects: { name: -1, bond: { sigtrygg: 1 } },
          then: [
            S('sigtrygg', 'Ulfr. Good. Say it like that every time.', 'smile'),
            T('It\'s easier. That\'s the terrible thing. It\'s so much easier.')
          ] },
        { text: '“...Ulfr. Here.”',
          then: [
            S('sigtrygg', 'Here. Hm. That\'s a Saxon answer, boy, but it\'s an honest one. It\'ll do.', 'neutral'),
            T('Here, I\'m Ulfr. Somewhere else, there might still be someone called Aldric. Somewhere very far away.')
          ] },
        { text: '(Look him in the eye and say nothing.)',
          effects: { name: 1 },
          then: [
            N('Sigtrygg waits. You say nothing. He snorts, half annoyed and half proud.'),
            S('sigtrygg', 'Stubborn. Fine. I\'ll call you Ulfr, and you\'ll answer when you\'re hungry. Which will be about supper.', 'smile'),
            N('He is right. When the horn blows for supper and he bellows “ULFR!”, you come.'),
            T('I came. Every time. That\'s how it happens. Not all at once. One supper at a time.')
          ] }
      ]),
      E({ playerName: 'Ulfr', playerAge: 'teen' }),
      W(300),
      G('pro_montage_875')
    ],

    /* =================================================================== MONTAGE II: 875, AGE 16 */
    pro_montage_875: [
      CS([
        { bg: 'training_yard', fx: 'dust', camera: 'drift', fade: 'black', music: 'title',
          caption: 'Four more winters. Wooden swords become iron. You grow a hand\'s breadth every summer and eat like a famine.' },
        { bg: 'training_yard', fx: 'dust', camera: 'panRight', sfx: 'shield_hit',
          caption: 'You learn the shield-wall: shoulder to shoulder, rim over rim, the stink of the man beside you. You learn to stab low over a shield-rim and pull back before the axe comes.' },
        { bg: 'steading_spring', fx: 'none', camera: 'drift',
          caption: 'You learn to braid your hair at the sides like any Danish lad, and to swear by Thor\'s goats, and to dream in Norse. Most nights.' },
        { bg: 'steading_spring', fx: 'none', camera: 'zoomIn', who: 'eydis', name: 'Eydis (age 14)', mood: 'angry',
          text: 'It\'s not *fair*. I\'m better with a spear than he is, and he gets to go raiding because he\'s got a— because he\'s a *boy*?' },
        { bg: 'longship_sea_day', fx: 'none', camera: 'panLeft', ambient: 'sea', sfx: 'horn', fade: 'white',
          caption: 'The Year of Our Lord 875. You are sixteen. Spring, and the ships go out.' },
        { bg: 'longship_sea_day', fx: 'none', camera: 'drift',
          caption: 'Three ships of Sigtrygg\'s, five of Hrolf\'s, down the coast and up a Mercian river to where the farms are fat and the fyrd is slow.' },
        { closeup: { id: 'hrolf', mood: 'smile' }, who: 'hrolf', mood: 'smile',
          text: 'So. Sigtrygg\'s Saxon pup goes raiding Saxons. The gods do love a joke.' },
        { bg: 'army_march', fx: 'dust', camera: 'zoomIn', ambient: 'battle', music: 'battle', sfx: 'drum', fade: 'black',
          caption: 'The local fyrd comes out to meet you at a stream: farmers with spears, a thegn on a horse, a wall of mismatched shields. Your first shield-wall.' }
      ]),
      E({ codex: 'ulfr_teen' }),
      B('army_march', 'dust', 'shake'),
      S('sigtrygg', 'Shoulder to my shoulder, Ulfr. Shield over Asgeir\'s. When they push, you lean. When I say stab, you stab. When I say nothing, you do nothing and you *stay alive*.', 'angry'),
      T('There are Saxons on the other side of that stream. Farmers. They look like the men who used to sing in my father\'s hall.'),
      T('They look like they want to kill me. That makes it simpler. A little.'),
      { t: 'shieldwall',
        config: { mission: 'training', title: 'First Shield-Wall: The Mercian Stream', bg: 'army_march', tutorial: true },
        branches: {
          win: [
            X('cheer'),
            E({ flag: 'pro_wall_held', xp: 15 }),
            N('The fyrd breaks. It happens all at once, the way ice breaks: one man runs, and then the whole wall is running, throwing down shields, splashing back across the stream.'),
            S('sigtrygg', 'HOLD! Hold the wall! Let them run! You don\'t chase a broken fyrd into a wood, not unless you want to learn what a Saxon billhook does to your knees!', 'angry'),
            S('sigtrygg', '...You held. First wall, and you held. Your feet never moved.', 'smile')
          ],
          lose: [
            X('shield_hit'),
            E({ flag: 'pro_wall_broke', hp: -10 }),
            N('Your shield gets hooked down. A spear-butt takes you in the mouth and you are on your back in the stream with the water closing over your face.'),
            N('A fist grabs your mail and hauls you up and backwards. Sigtrygg, roaring, swinging his axe one-handed over you while the line closes up again.'),
            S('sigtrygg', 'Up! UP! The wall bent, it didn\'t break! Get back in it!', 'angry'),
            N('The fyrd breaks a little after that. Not because of you. You stand in the second rank, spitting blood and stream-water, and you do not move your feet again.'),
            S('sigtrygg', 'Everyone falls in the first wall, boy. The ones worth anything get up.', 'neutral')
          ]
        } },
      G('pro_farmstead')
    ],

    pro_farmstead: [
      B('burning_farmstead', 'embers', 'drift'),
      A('fire'),
      M('tension'),
      N('Afterwards, the farms. That is what the fyrd was for: to stand between the Danes and the farms. Now nothing does.'),
      N('The steading by the stream is burning when you reach it. Hrolf\'s men are already in the byre, dragging out a squealing pig. Somebody has fired the thatch for no reason except that thatch burns.'),
      N('You go round the back of the longhouse, because there might be silver buried by the back door, because Asgeir says Saxons always bury silver by the back door.'),
      N('There is no silver. There is a boy.'),
      E({ codex: 'saxon_boy' }),
      N('He is about your age. Filthy, barefoot, in a tunic that was once blue. He has backed himself into the angle of the wall and the woodpile, and he is holding a pitchfork at you with both hands, and the pitchfork is shaking.'),
      S('saxon_boy', 'Please. Please, I\'ve a mother, I\'ve two sisters, please...', 'shock', ENG),
      T('English. Northumbrian English, almost. The way the fishermen spoke at Haldwick.'),
      T('I understand every word. None of the others do.'),
      X('footstep'),
      N('Hooves behind you. Hrolf, on a captured horse much too small for him, his bearskin over the saddle, his axe resting across his thighs. Two of his men walk beside him, grinning.'),
      S('hrolf', 'Well, pup? Show us whose son you are.', 'smile', NOR),
      S('saxon_boy', 'Please. *Please.* I didn\'t fight, I never fought, I only stayed for the pigs. Please, for the love of Christ...', 'shock', ENG),
      T('Whose son. He knows exactly what he\'s asking. They all do. They\'re waiting to see which one I am.'),
      C('The boy\'s pitchfork is shaking. Hrolf is watching.', [
        { text: 'Spare him. (In English, quietly: “Run. Now.”)',
          effects: { folk: 5, kin: -5, name: 1, flag: 'spared_saxon_boy' },
          then: [
            N('You step aside. Just one step, enough to leave a gap between you and the woodpile.'),
            S('player', 'Run. Now.', 'neutral', ENG),
            N('He stares at you. He understands. You see him understand: a Dane, in Danish mail, speaking to him in his own tongue.'),
            N('Then he drops the pitchfork and runs, past the woodpile, over the ditch, into the trees by the stream, and is gone.'),
            S('hrolf', 'Ha! He *slipped* you, pup! Thor\'s balls, did you see that? Too slow. Too slow, or too soft.', 'smile', NOR),
            N('His men laugh. Hrolf doesn\'t, quite. He looks at you a moment longer than the joke needs, then wheels the little horse away.'),
            T('He knows. He didn\'t hear the words, but he knows.')
          ] },
        { text: 'Kill him.',
          effects: { army: 10, kin: 5, name: -1, flag: 'killed_saxon_boy' },
          then: [
            N('You step in. He jabs with the pitchfork, wild and too late. You take it on your shield the way Sigtrygg taught you, and you step through, and it is over very quickly.'),
            X('sword'),
            N('He makes a small sound. Then nothing. He was about your age. He had a mother and two sisters.'),
            S('hrolf', 'Maybe the Saxon pup has teeth after all.', 'smile', NOR),
            N('Hrolf sounds almost surprised. He nods to you, once, the way one warrior nods to another, and rides on. His men slap your back as they pass.'),
            T('It was easy. I keep waiting for it to have been hard. It was easy.')
          ] }
      ]),
      G('pro_ships')
    ],

    pro_ships: [
      B('longship_sea_night', 'fog', 'drift'),
      A('sea'),
      M('sorrow'),
      N('That night the ships lie on a Mercian mud-bank with fires burning along the shore. The men drink the farm\'s ale and sing about the fyrd running. You sit by yourself on a sea-chest and clean blood out of the rings of your mail with a stick.'),
      N('Sigtrygg finds you there. He sits down beside you, heavily, the way he always sits, as if the ground had personally offended him.'),
      IF({ flag: 'spared_saxon_boy' }, [
        S('sigtrygg', 'Hrolf\'s telling the story of the pig-boy who slipped past you. He tells it well. Everyone\'s laughing.', 'neutral'),
        S('sigtrygg', 'I heard you, Ulfr. I was by the byre. I heard what you said to him.', 'neutral'),
        N('Your hands go still on the mail.'),
        S('sigtrygg', 'Mercy is a luxury, boy. Be sure you can afford it.', 'sad'),
        C('Sigtrygg waits for your answer.', [
          { text: '“He was no threat to anyone.”', then: [
            S('sigtrygg', 'Today. Boys grow. Boys remember. Hrolf said that to me once, about another boy.', 'neutral'),
            N('He looks at you sidelong. Then away, out at the dark water.'),
            S('sigtrygg', 'I didn\'t listen to him either.', 'smile')
          ] },
          { text: '“It won\'t happen again.”', effects: { name: -1 }, then: [
            S('sigtrygg', 'Hm. Don\'t make promises to me. Make them to yourself, and see which ones you keep.', 'neutral')
          ] },
          { text: '“I couldn\'t. He spoke like home.”', effects: { name: 1, bond: { sigtrygg: 1 } }, then: [
            N('Sigtrygg is quiet for a long time.'),
            S('sigtrygg', 'Aye. I thought it might be that.', 'sad'),
            S('sigtrygg', 'Don\'t say that to anyone else, Ulfr. Not to Eydis. Not to Hrolf. *Especially* not to Hrolf.', 'neutral')
          ] }
        ])
      ], [
        S('sigtrygg', 'Hrolf\'s singing your praises. Did you know? Sigtrygg\'s pup has teeth. He\'s made it into a verse. It\'s a bad verse.', 'neutral'),
        N('He doesn\'t sound proud. He doesn\'t sound anything.'),
        S('sigtrygg', 'First kill that wasn\'t in a wall?', 'neutral'),
        C('Sigtrygg waits.', [
          { text: '“He had a pitchfork. It was him or me.”', effects: { name: -1 }, then: [
            S('sigtrygg', 'Aye. That\'s what you tell yourself. It\'s even true, mostly.', 'neutral'),
            S('sigtrygg', 'Keep telling it. It gets easier to believe each time. That\'s the trouble with it.', 'sad')
          ] },
          { text: '“He begged. In English. I understood all of it.”', effects: { name: 1, bond: { sigtrygg: 1 } }, then: [
            N('Sigtrygg puts one hand on the back of your neck and squeezes, once, hard. He doesn\'t say anything for a long while.'),
            S('sigtrygg', 'Then you\'ll carry him. That\'s fair. Every man should carry one or two.', 'sad'),
            S('sigtrygg', 'Just don\'t carry so many you can\'t stand up.', 'neutral')
          ] },
          { text: '(Say nothing. Keep scrubbing.)', then: [
            N('You scrub at the rings. The blood has dried into them. It does not come out.'),
            S('sigtrygg', 'Hm.', 'neutral'),
            N('He sits with you until the fires burn down, and then he goes to sleep, and you don\'t.')
          ] }
        ])
      ]),
      T('Sixteen winters. Eight of them Saxon, eight of them Dane. I\'m exactly half of each. I don\'t know which half is holding the sword.'),
      CS([
        { bg: 'longship_sea_day', fx: 'none', camera: 'panRight', fade: 'black', music: 'title',
          caption: 'Seven more winters.' },
        { bg: 'army_march', fx: 'dust', camera: 'zoomIn', sfx: 'shield_hit',
          caption: 'Eleven shield-walls. A Pictish chief on a hill in the north who thought a Danish boy would run.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', ambient: 'wind',
          caption: 'The Great Army stops raiding Northumbria and starts farming it. Sigtrygg builds a bigger hall. Eydis grows a temper the size of the hall.' },
        { closeup: { id: 'player', mood: 'neutral', detail: 'scar' }, fade: 'white',
          caption: 'And you grow into a name that was never yours, until it is the only one anybody uses.' }
      ]),
      G('ch1_start')
    ]
  });

  Game.registerChapter({ id: 'prologue', act: 'Prologue', number: 0, title: 'The Night of Wolves', start: 'pro_start' });
})();
