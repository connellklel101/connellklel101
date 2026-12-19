/* The Wolf of Two Bloods: CHAPTER 1 "Ulfr Sigtryggsson"
 * Sigtrygg's steading near Jorvik, Yule 882. Ulfr is 23.
 * The Yule feast, Sigtrygg's toast and the Thor's hammer, Hrolf and Bjarki, the insult,
 * the night before the holmgang, the duel at dawn and its aftermath.
 * Scenes: ch1_*  ·  Ends with goto 'hub_winter'.
 * New flags used here (all prefixed ch1_):
 *   ch1_talked_eydis, ch1_talked_sigtrygg, ch1_heard_skald, ch1_met_gytha, ch1_met_godi, ch1_greeted_hrolf
 *   ch1_beat_eydis_knives, ch1_let_eydis_win, ch1_asked_eydis_mother
 *   ch1_paid_skald, ch1_skald_haldwick
 *   ch1_defended_gytha, ch1_spoke_english_gytha, ch1_laughed_at_gytha
 *   ch1_rune_reading
 *   ch1_defied_hrolf, ch1_welcomed_hrolf, ch1_stared_hrolf
 *   ch1_hammer_worn, ch1_hammer_kissed
 *   ch1_answer_sword, ch1_answer_goat, ch1_answer_ignored
 *   ch1_told_eydis_afraid, ch1_prayed_thor, ch1_prayed_christ, ch1_prayed_none
 *   ch1_bjarki_ransomed, ch1_took_bjarki_axe
 *   ch1_asked_haldwick (Sigtrygg went quiet by the fire)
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
  var ASGEIR = 'Asgeir';
  var SKALD = 'Hallbjorn the Skald';
  var ORM = 'Orm Ale-Belly';
  var BROTHER = 'Bjarki\u2019s Brother';

  Game.registerScenes({

    /* =================================================================== OPENING */
    ch1_start: [
      { t: 'chapter', act: 'Act I: The Wolf', title: 'Ulfr Sigtryggsson', subtitle: 'Fifteen winters later',
        place: 'Sigtrygg\u2019s steading, near Jorvik', year: '882' },
      E({ playerName: 'Ulfr', playerAge: 'adult', codex: 'ulfr' }),
      M('title'),
      A('wind'),
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', fade: 'in',
          caption: 'Northumbria. Deep winter, in the Year of Our Lord 882, though nobody on this steading counts the years that way.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'panRight',
          caption: 'Fifteen winters since Haldwick burned. The Danes no longer raid this country. They plough it, and marry into it, and argue about its boundary-stones like any Saxon.' },
        { bg: 'army_march', fx: 'snow', camera: 'panLeft', ambient: 'wind',
          caption: 'Six miles off, the smoke of Jorvik hangs over the river, a Danish city now, with a Danish king who answers to the Great Army.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'zoomIn',
          caption: 'Here, in the fields beside the frozen river, Jarl Sigtrygg the Grey has built a hall that fifty men can feast in, with three longships drawn up beside it under turf for the winter.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', sfx: 'drum',
          caption: 'Tonight is Yule. Thralls drag the great log across the snow on ropes. The god-posts by the door have been painted fresh, red and white. Every fire on the steading is lit.' },
        { bg: 'forest_winter_hunt', fx: 'snow', camera: 'panRight', sfx: 'footstep',
          caption: 'Out of the white woods to the north, a rider comes home at a slow walk with a stag across the saddle-bow.' },
        { closeup: { id: 'ulfr', mood: 'neutral' },
          caption: 'Ulfr Sigtryggsson. Twenty-three winters. Mail under a wolf-pelt mantle, dark-blond hair tied back, frost in his short beard.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' },
          caption: 'Eleven shield-walls. One Pictish chief. One white scar across the palm of his right hand, older than all of them.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'zoomIn', sfx: 'horn', music: 'feast',
          caption: 'From the hall door a horn blows for the feast. Light spills across the snow like spilled mead.' },
        { closeup: { id: 'ulfr', mood: 'smile' }, fade: 'out',
          caption: 'Born Aldric of Haldwick. Raised Ulfr of the Danes. Tonight, he is only late for supper.' }
      ]),
      G('ch1_arrive')
    ],

    /* =================================================================== ARRIVAL */
    ch1_arrive: [
      B('steading_winter', 'snow', 'drift'),
      A('wind'),
      M('feast'),
      N('The snow in the yard is trampled to brown slush by a hundred boots. Sleighs and horses crowd the fence; half the Danes between here and the river have come to Sigtrygg\'s Yule, and some of them have brought their whole households and all their dogs.'),
      N('Kolfaxi, your black warhorse, snorts at the smell of so many strangers and tries to bite a sleigh-pony. You let him. It is Yule.'),
      X('footstep'),
      N('Old Asgeir, Sigtrygg\'s hirdman since before you were born, limps across the yard with a torch. He looks at the stag. He looks at you.'),
      AS('dane_warrior', ASGEIR, 'One stag. All day in the woods and you bring back *one* stag. When I was your age I\'d have brought back three and a bear.', 'smile'),
      S('player', 'When you were my age the bears were afraid of your breath.', 'smile'),
      AS('dane_warrior', ASGEIR, 'Ha! They still are. Get inside, Saxon. The jarl\'s been asking for you since noon, and your sister\'s been asking for you since breakfast, and *she* has a knife.', 'smile'),
      T('Saxon. Asgeir has called me that since I was eight. From him it\'s a pet name, like calling a big dog “Tiny”. From other men it isn\'t.'),
      C('Asgeir takes Kolfaxi\'s bridle.', [
        { text: '“Give the stag to the cooks. Tell them the liver\'s for you.”',
          effects: { kin: 2 },
          then: [
            AS('dane_warrior', ASGEIR, 'The *liver*? Odin\'s eye, boy, you\'ll make an old man weep. May your shield never split.', 'smile')
          ] },
        { text: '“Who\'s here tonight?”',
          then: [
            AS('dane_warrior', ASGEIR, 'Everyone who owes the jarl a favour, and everyone he owes one to. Thorvald the godi came down from the grove at noon, smelling like a goat. The skald Hallbjorn\'s drunk already.', 'neutral'),
            AS('dane_warrior', ASGEIR, 'And Hrolf came. With his whole crew. And that nephew of his.', 'angry'),
            N('He spits into the snow.'),
            AS('dane_warrior', ASGEIR, 'Guest-right. The jarl says guest-right. So we smile, and we pour, and we count the spoons after.', 'neutral'),
            T('Hrolf. Here. Under this roof. Every Yule I hope he won\'t come, and every Yule he comes.')
          ] },
        { text: '(Say nothing. Look up at the hall.)',
          then: [
            N('You look up at the hall. Its roof is a long black ridge against the stars, its gable-ends carved into dragon heads. Its walls are built on the stones of an older Saxon house that stood here once and burned.'),
            T('Danish roof, Saxon stones. Somebody should carve that on my grave.')
          ] }
      ]),
      N('You stamp the snow from your boots. The doors swing open on a wall of heat, smoke and noise.'),
      G('ch1_hall_entry')
    ],

    /* =================================================================== THE HALL */
    ch1_hall_entry: [
      B('sigtrygg_hall_yule', 'embers', 'zoomIn'),
      A('crowd'),
      M('feast'),
      X('door'),
      N('Sigtrygg\'s hall at Yule is a world. Fifty men and women at the long tables, a hundred more crammed on the benches along the walls. The long-fire down the middle roars under a whole roasting boar. Shields hang on every post: red, white, black, the painted beasts of a dozen crews.'),
      N('Over the high seat hang Sigtrygg\'s own shield and the antlers of a stag he killed the year Eydis was born. Somebody has hung mistletoe on the antlers. Somebody else has hung a sock.'),
      N('You take your place at the high table, to the right of the empty high seat. A horn of ale is already waiting there. You don\'t get to drink it.'),
      N('Eydis drops onto the bench beside you like a falling tree and takes your drinking horn out of your hand.'),
      E({ codex: 'eydis' }),
      S('eydis', 'You\'re brooding again. You brood like a Christian.', 'smile'),
      S('player', 'I\'m thinking.'),
      S('eydis', 'Same thing, with you.', 'smile'),
      N('She drinks. Deeply. Your ale. Twenty-one winters old, red-gold braids wound with silver wire, a shieldmaiden\'s arms and a grin like a drawn knife. She is wearing her good dress tonight, and her seax over it.'),
      S('eydis', 'Father\'s going to make a speech. Look proud. He\'s been practising.', 'smile'),
      S('player', 'Practising?'),
      S('eydis', 'In the byre. To the cows. I heard him. He does a voice.', 'smile'),
      S('eydis', 'He got to the end and the brindle cow mooed and he said “thank you” to her. *Thank you.* To a cow, Ulfr.', 'smile'),
      T('Fifteen winters at this table. She\'s been stealing my ale for all of them.'),
      X('door'),
      A('wind'),
      CS([
        { bg: 'sigtrygg_hall_yule', fx: 'snow', camera: 'zoomIn', sfx: 'door', ambient: 'wind', music: 'tension',
          caption: 'The great doors bang open. Snow whirls in across the floor and the long-fire flattens and roars.' },
        { bg: 'sigtrygg_hall_yule', fx: 'snow', camera: 'static',
          caption: 'All down the hall, the noise drops. Not to silence. To the kind of murmur men make when a big dog walks into a room.' },
        { closeup: { id: 'hrolf', mood: 'neutral' }, sfx: 'footstep',
          caption: 'Hrolf Bone-Breaker. Fifteen years heavier, the black beard shot with iron now, the scar through his eye gone white. Gold on his arms. A bearskin on his shoulders, the same or another just like it.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' }, sfx: 'heartbeat',
          caption: 'The most powerful war-leader in the Great Army. He does not shout. He does not hurry. He looks down the hall as if he were pricing horses.' },
        { closeup: { id: 'bjarki', mood: 'smile' },
          caption: 'Behind him, his crew, thirty men in snow-crusted furs. At their head, his sister\'s son Bjarki: shaved sides, blue lines tattooed up his neck, swaggering like a man who has never once been told no.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' }, who: 'sigtrygg', text: 'Hrolf. You\'re welcome under my roof. Sit. Eat. Yule\'s peace on you and yours.', mood: 'neutral' },
        { closeup: { id: 'hrolf', mood: 'smile' }, who: 'hrolf', text: 'Yule\'s peace, Sigtrygg. On you. And all of yours.', mood: 'smile' },
        { bg: 'sigtrygg_hall_yule', fx: 'embers', camera: 'drift', ambient: 'crowd', music: 'feast',
          caption: 'His eyes pass across the high table, and stop on you for exactly one heartbeat, and move on.' }
      ]),
      E({ codex: ['hrolf', 'bjarki'] }),
      B('sigtrygg_hall_yule', 'embers', 'drift'),
      T('The hand that held the axe. Fifteen Yules he\'s drunk in this hall, and every Yule I\'ve smiled at him, because Sigtrygg asked me to.'),
      T('Sigtrygg made me swear it when I was twelve. Never under his roof. Never at his table. The Army is our bread, he said. Hrolf is the Army.'),
      S('eydis', 'Breathe, brother. You\'re crushing my wrist.', 'neutral'),
      N('You look down. Your hand is on her wrist, under the table, and it is white at the knuckles. You let go.'),
      S('eydis', 'Hrolf\'s a pig in a bearskin. Ignore him. It\'s Yule. Nobody kills anybody at Yule; it\'s bad luck for the harvest.', 'smile'),
      S('eydis', 'Father won\'t stand for a while yet. He\'s waiting until they\'ve all had enough ale to laugh at his jokes. Go on, make the rounds. Be charming. Try, anyway.', 'smile'),
      E({ quest: { id: 'ch1_yule', title: 'Yule at Sigtrygg\u2019s Hall', status: 'active', text: 'It is Yule at the steading. Sigtrygg is going to make a speech. Hrolf Bone-Breaker, who killed your father, has come with his crew and his nephew Bjarki. Keep the peace.' } }),
      G('ch1_hall')
    ],

    /* Free-roam loop: each conversation once, then the toast */
    ch1_hall: [
      B('sigtrygg_hall_yule', 'embers', 'drift'),
      A('crowd'),
      M('feast'),
      IF({ flag: 'ch1_hall_seen' }, [
        N('The feast roars on. The boar is down to its ribs. At the high seat, Sigtrygg is mouthing words to himself and pretending to be interested in his cup.')
      ], [
        E({ flag: 'ch1_hall_seen' }),
        N('Smoke, song, the smell of pork fat and wet fur. A dog steals a rib. Two of Hrolf\'s men are arm-wrestling across a trestle with a pile of hack-silver between them. The skald is tuning his harp, badly.')
      ]),
      C('The hall is yours, for a little while.', [
        { text: 'Stay with Eydis a while.', if: { notFlag: 'ch1_talked_eydis' }, goto: 'ch1_hall_eydis' },
        { text: 'Go up to Sigtrygg at the high seat.', if: { notFlag: 'ch1_talked_sigtrygg' }, goto: 'ch1_hall_sigtrygg' },
        { text: 'Listen to Hallbjorn the skald.', if: { notFlag: 'ch1_heard_skald' }, goto: 'ch1_hall_skald' },
        { text: 'Follow the thrall woman carrying the ale.', if: { notFlag: 'ch1_met_gytha' }, goto: 'ch1_hall_thrall' },
        { text: 'Pay your respects to Thorvald the Godi.', if: { notFlag: 'ch1_met_godi' }, goto: 'ch1_hall_godi' },
        { text: 'Cross the hall to Hrolf\'s table. Guest-right demands a greeting.', if: { notFlag: 'ch1_greeted_hrolf' }, goto: 'ch1_hall_hrolf' },
        { text: 'Take your seat. Sigtrygg is getting to his feet.', goto: 'ch1_toast' }
      ])
    ],

    ch1_hall_eydis: [
      B('sigtrygg_hall_yule', 'embers', 'zoomIn'),
      E({ flag: 'ch1_talked_eydis' }),
      S('eydis', 'You\'re staying? With me? Not off to brood in a corner with the dogs?', 'smile'),
      S('player', 'The dogs don\'t steal my ale.'),
      S('eydis', 'The dogs don\'t *love* you like I do.', 'smile'),
      N('She pulls her seax from its sheath and spins it once on the table, point down, so it stands quivering in the board.'),
      S('eydis', 'Father\'s going to tell the knife-throwing story. He always tells the knife-throwing story. I want a rematch first, so that when he tells it, it\'s *out of date*.', 'smile'),
      S('eydis', 'The knot on the third roof-post. One throw each. Loser drinks Asgeir\'s home-brewed mead.', 'smile'),
      T('Asgeir\'s mead could strip tar off a ship. She\'s serious.'),
      N('She throws first. The seax turns twice in the smoky air and thunks into the post a finger\'s width from the knot. A few people at the nearest table cheer.'),
      S('eydis', 'Beat that, Saxon.', 'smile'),
      C('You weigh her seax in your hand.', [
        { text: 'Take your time. Breathe out. Throw.',
          effects: { flags: { ch1_beat_eydis_knives: true }, bond: { eydis: 1 } },
          then: [
            X('arrow'),
            N('You let the breath out of your chest until the hall goes quiet inside your head. The knife leaves your hand without you deciding it should.'),
            N('*Thunk.* Dead centre of the knot. The handle hums.'),
            S('eydis', '...Lucky.', 'angry'),
            N('She glares at the post for a long moment. Then she laughs, and punches you hard in the shoulder, and takes the cup of Asgeir\'s mead and drinks the whole thing in one long swallow without blinking.'),
            S('eydis', '*Gods.* Oh, gods. That\'s not mead, that\'s a *curse*. Fine. Fine! Twice. You\'ve beaten me twice. I\'m going to have to kill you in your sleep.', 'smile')
          ] },
        { text: 'Throw hard and fast, the way you would in a fight.',
          then: [
            X('arrow'),
            N('You throw it like you mean it. The seax slams into the post so hard the beam shivers, a hand\'s breadth below the knot.'),
            S('eydis', 'Ha! Below the knot! You\'d have hit him in the belly instead of the heart. Drink, Saxon, drink!', 'smile'),
            N('Asgeir\'s mead tastes like burning pine-pitch and regret. Eydis laughs so hard she has to hold onto the table.'),
            S('eydis', 'Though to be fair, a man stabbed in the belly is still having a very bad Yule.', 'smile')
          ] },
        { text: 'Miss on purpose. Let her have it.',
          effects: { flags: { ch1_let_eydis_win: true }, bond: { eydis: -1 } },
          hint: 'Eydis hates being handed anything.',
          then: [
            N('You throw it wide. Deliberately wide. It clatters off the post and skids under a bench.'),
            N('Eydis does not cheer. She looks at the knife. She looks at you. Her eyes go narrow.'),
            S('eydis', 'Don\'t you *ever* do that to me again.', 'angry'),
            S('player', 'Do what? I missed.'),
            S('eydis', 'You hit a raven off a branch at forty paces last summer. You didn\'t miss. You *gave*. I don\'t want anything you give me because you feel sorry for me.', 'angry'),
            N('She drinks Asgeir\'s mead herself, the whole cup, out of pure spite, and coughs until her eyes stream.')
          ] }
      ]),
      N('She retrieves the seax and sheathes it, then sits back down, close, her shoulder against yours. For a while she just watches the hall.'),
      S('eydis', 'Mother would have liked this Yule. She liked it loud.', 'sad'),
      N('At the high seat, beside Sigtrygg\'s cup, there is a second cup, full, that nobody touches. There has been one every Yule for five winters.'),
      C('Eydis is looking at the cup.', [
        { text: '“Tell me about her. Tell me something I don\'t know.”',
          effects: { bond: { eydis: 1 }, flag: 'ch1_asked_eydis_mother' },
          then: [
            S('eydis', 'Something you don\'t know? You were *there*, Ulfr. You knew her as long as I did, almost.', 'neutral'),
            S('eydis', '...She was afraid of geese. Did you know that? Ragnhild Sharp-Tongue, who once broke a man\'s nose with a ladle, was afraid of *geese*. She made me promise never to tell Father.', 'smile'),
            S('eydis', 'Five winters dead and there\'s still no stone for her. Father keeps saying next year. A good rune-stone costs more silver than we\'ve got after the harvest we had.', 'sad'),
            S('eydis', 'One day I\'m going to carve it myself. With my own hands. And it\'s going to have a goose on it, just to annoy her.', 'smile'),
            T('Ragnhild used to slap my ears for talking English in her kitchen, and then slip me honey when Sigtrygg wasn\'t looking. I miss her too.')
          ] },
        { text: '“She\'d have liked seeing you beaten at knives, too.”',
          then: [
            S('eydis', 'She\'d have liked seeing you *try*.', 'smile'),
            N('But she bumps your shoulder with hers, and some of the sadness goes out of her face.')
          ] },
        { text: '(Say nothing. Just sit with her.)',
          effects: { bond: { eydis: 1 } },
          then: [
            N('You say nothing. After a while, she leans her head on your shoulder, just for a moment, and then sits up straight as though it never happened.'),
            S('eydis', 'If you tell anyone I did that, I\'ll tell everyone you cried at your first blot.', 'smile'),
            S('player', 'I didn\'t cry at my first blot.'),
            S('eydis', 'You did. A *goat*, Ulfr. You cried over a goat.', 'smile')
          ] }
      ]),
      G('ch1_hall')
    ],

    ch1_hall_sigtrygg: [
      B('sigtrygg_hall_yule', 'embers', 'zoomIn'),
      E({ flag: 'ch1_talked_sigtrygg' }),
      N('Jarl Sigtrygg the Grey sits in his high seat like an old oak someone has thrown a cloak over. The two braids of his beard are white now, not grey. He is turning his cup round and round in his big scarred hands and moving his lips.'),
      S('sigtrygg', 'Don\'t. Whatever you\'re going to say, don\'t. I\'m remembering.', 'neutral'),
      S('player', 'Eydis says you practised. To the cows.'),
      S('sigtrygg', 'Eydis is a liar and a sneak and the gods\' own punishment for my youth.', 'angry'),
      S('sigtrygg', '...The brindle cow liked it.', 'smile'),
      N('He sets down the cup. His eyes go past you, down the hall, to where Hrolf has taken the best bench nearest the fire as though it were his own.'),
      S('sigtrygg', 'You saw who came.', 'neutral'),
      C('Sigtrygg is watching your face.', [
        { text: '“The man who killed my father is drinking your ale.”',
          effects: { name: 1 },
          then: [
            N('Sigtrygg doesn\'t flinch. He never flinches.'),
            S('sigtrygg', 'Aye. And the man who burned your father\'s hall is pouring it.', 'neutral'),
            S('sigtrygg', 'I was there too, Ulfr. You know that. I\'ve never hidden it. Hrolf killed a lot of fathers in his time. So have I. So, by now, have you.', 'sad'),
            S('sigtrygg', 'That\'s war. It isn\'t murder. If it were, we\'d all hang, and there\'d be nobody left to cut the rope.', 'neutral'),
            T('He says it like a lesson he learned so long ago it\'s worn smooth. I\'ve heard it a hundred times. Tonight it doesn\'t fit in my ear right.')
          ] },
        { text: '“I\'ll keep the peace. For you.”',
          effects: { kin: 3, bond: { sigtrygg: 1 } },
          then: [
            S('sigtrygg', 'For me. Hm.', 'neutral'),
            N('He reaches out and grips your forearm, warrior to warrior, and holds it a moment longer than he needs to.'),
            S('sigtrygg', 'You\'re a better son than I deserve. Don\'t tell Eydis I said that; she\'ll want it carved on something.', 'smile')
          ] },
        { text: '“Why do you still drink with him?”',
          then: [
            S('sigtrygg', 'Because the Army is our bread, and Hrolf is the Army now.', 'neutral'),
            S('sigtrygg', 'Old Arnbjorn speaks at the Thing, but Arnbjorn is seventy winters old and walks with two sticks. Hrolf has eight ships and a thousand spears who\'d follow him into Hel if he promised them silver on the other side.', 'neutral'),
            S('sigtrygg', 'You don\'t refuse a man like that a seat at Yule. Not unless you want to see what he does with a refusal.', 'sad')
          ] }
      ]),
      S('sigtrygg', 'Now go away. I have a speech, and you\'re in it, and if you stand there looking at me like that I\'ll forget all the good parts and only remember the part about the bite.', 'smile'),
      S('player', 'What bite?'),
      S('sigtrygg', 'Go *away*, boy.', 'smile'),
      G('ch1_hall')
    ],

    ch1_hall_skald: [
      B('sigtrygg_hall_yule', 'embers', 'panRight'),
      E({ flag: 'ch1_heard_skald' }),
      N('Hallbjorn the skald has taken the stool by the long-fire, where the heat makes his red face redder. He is a small round man with a voice three times his size and a harp with a cracked frame that he refuses to replace, because, he says, it has *character*.'),
      N('Hrolf\'s men are throwing him hack-silver and shouting for the old songs. He gives them one.'),
      X('drum'),
      AS('dane_warrior', SKALD, '*Hear how the Bone-Breaker came to the rock-hall, where the Saxon sat swollen on silver and pride...*', 'smile'),
      AS('dane_warrior', SKALD, '*The sea-steeds were stabled at moon-dark beneath it; the wall that had stood for three hundred winters opened, as if the gods themselves lifted the bar.*', 'smile'),
      AS('dane_warrior', SKALD, '*Then the wound-wand was red and the ring-giver fell, and the raven was fed on the meat of the hall-lord, and the fire-wolf ate the roof!*', 'smile'),
      X('cheer'),
      N('Hrolf\'s crew bellow and drum the tables with their fists. Hrolf himself doesn\'t cheer. He only lifts his cup, slowly, towards the skald.'),
      T('*As if the gods themselves lifted the bar.* Not the gods. A man with a ring. I saw him.'),
      T('...I was eight. Sigtrygg says children dream.'),
      E({ flag: 'ch1_skald_haldwick' }),
      C('The skald bows to the applause and his eye falls on you.', [
        { text: 'Toss him silver. “Something else. Something with a woman in it.”',
          effects: { silver: -5, kin: 2, flag: 'ch1_paid_skald' },
          then: [
            AS('dane_warrior', SKALD, 'Ah! Sigtrygg\'s son has taste! The Lay of Thrym, then, where mighty Thor wears a wedding-veil and eats a whole ox!', 'smile'),
            N('The hall howls with laughter before he has sung three lines. Even some of Hrolf\'s men are grinning. The rock-hall is forgotten.'),
            AS('dane_warrior', SKALD, '*(aside, low, as you pass)* For a generous man, I\'ll put you in a verse one day, Ulfr. A good one. With *no* goats in it.', 'smile'),
            T('Five silver to make a song go away. I\'d have paid fifty.')
          ] },
        { text: 'Ask him for the rest of it. All of it.',
          effects: { name: 1 },
          then: [
            S('player', 'Sing the rest. What happened to the hall-lord\'s children?'),
            N('The skald blinks. He is drunk, but not so drunk that he doesn\'t know whose foster son is asking.'),
            AS('dane_warrior', SKALD, 'The... the song doesn\'t say, lord. Songs don\'t bother with children. Children don\'t swing swords.', 'sad'),
            AS('dane_warrior', SKALD, 'Though men say a daughter lived. Raised by kin, in the rebuilt hall. Men say a great many things in Jorvik market.', 'neutral'),
            T('A daughter. Leofrun. *Men say.* They say a great many things. I\'ve heard that twice in fifteen years, and both times from drunks.'),
            T('I promised myself, the second time, that I\'d stop listening for it.')
          ] },
        { text: 'Laugh along. Raise your cup to the Bone-Breaker\'s verse.',
          effects: { name: -1, army: 2 },
          then: [
            N('You lift your cup. Across the hall, Hrolf sees it and lifts his, a sliver of a smile in that black beard.'),
            N('The ale tastes of nothing at all.'),
            T('Ulfr laughs at the song. Ulfr always laughs at the song. That\'s how you know he\'s Ulfr.')
          ] }
      ]),
      G('ch1_hall')
    ],

    ch1_hall_thrall: [
      B('sigtrygg_hall_yule', 'embers', 'panLeft'),
      E({ flag: 'ch1_met_gytha', codex: 'gytha' }),
      N('A thrall woman is working her way down the long tables with a heavy jug of ale: a Saxon by her look, thirty-odd winters, headscarf, iron collar, eyes kept down. Gytha. She came to the steading with the autumn tribute from somewhere up the coast.'),
      N('At the end of the table where Hrolf\'s crew sit, a huge drunk with a belly like a barrel grabs her wrist as she pours. Orm, they call him. Orm Ale-Belly. The jug tips. Ale soaks his lap.'),
      AS('dane_warrior', ORM, 'Clumsy Saxon *bitch*. Look what you\'ve done. Look at it!', 'angry', NOR),
      S('gytha', 'Forgive me, lord. Forgive me. I didn\'t understand, I...', 'shock', ENG),
      N('Orm hauls back his fist. The men around him grin and lean in to watch.'),
      C('Nobody else is moving.', [
        { text: '(In Norse, loud and flat:) “Not under my father\'s roof, Orm.”',
          effects: { folk: 3, army: -3, flag: 'ch1_defended_gytha' },
          then: [
            S('player', 'Not under my father\'s roof, Orm. It\'s Yule. Hit a thrall in Sigtrygg\'s hall and you\'re hitting Sigtrygg\'s silver.', 'angry', NOR),
            N('Orm turns his head. He is drunk, but not drunk enough to forget who he is speaking to, or how many of Sigtrygg\'s men are within a sword\'s reach.'),
            AS('dane_warrior', ORM, 'Saxons stick together, eh? Like flies on dung.', 'angry', NOR),
            S('player', 'Saxons pour your ale, Orm. I\'d be nice to them. They know where you sleep.', 'smile', NOR),
            N('Laughter, along the table. Not with Orm. At him. He lets go of her wrist with a shove and wipes at his lap, muttering.'),
            T('Hrolf\'s men will remember that. Good. Let them.')
          ] },
        { text: 'Say nothing now. Help her afterwards, quietly.',
          effects: { folk: 2, flag: 'ch1_spoke_english_gytha' },
          then: [
            N('You say nothing. Orm\'s fist comes down; not hard, by his standards. She staggers against the bench and doesn\'t cry out. The men laugh and turn back to their ale.'),
            N('When she crouches to gather the spilled cups, you crouch beside her as though you\'ve dropped something yourself.'),
            S('player', 'Are you hurt?', 'neutral', ENG)
          ] },
        { text: 'Laugh with Hrolf\'s men. It isn\'t your business.',
          effects: { folk: -3, army: 2, flag: 'ch1_laughed_at_gytha' },
          then: [
            N('You laugh. It is easy; everyone else is laughing. Orm\'s blow knocks her against the bench. She does not cry out. She gathers the cups and moves on down the table.'),
            N('As she passes you, she lifts her eyes for one moment. There is nothing in them at all.'),
            T('She heard me laugh. She doesn\'t know I understood every word she said. Better that way. ...Isn\'t it?')
          ] }
      ]),
      IF({ any: [{ flag: 'ch1_defended_gytha' }, { flag: 'ch1_spoke_english_gytha' }] }, [
        N('Later, by the ale-barrels in the shadows at the back of the hall, she finds you. She keeps her eyes down. Her voice is so low you almost miss it.'),
        S('gytha', 'You speak like home, lord.', 'sad', ENG),
        S('gytha', 'I heard it before. In the yard, when the horse kicked you in the autumn. You swore at it in English. Good Northumbrian English, like a fisherman\'s son.', 'neutral', ENG),
        S('player', 'Fishermen swear better than Danes.', 'smile', ENG),
        N('Something like a smile, there and gone.'),
        S('gytha', 'Thank you. I won\'t forget it.', 'sad', ENG),
        S('gytha', 'Lord... if a Saxon were to ask a Saxon for help. Not for herself. For... for two others. Would he listen?', 'sad', ENG),
        N('Before you can answer, a steward bellows for ale at the far end of the hall. She flinches, and is gone.'),
        T('Two others. She didn\'t say who. Thralls don\'t have much, but most of them had someone, once.'),
        T('In this hall I\'m a jarl\'s son. In her eyes I\'m something else. I don\'t know which of us is right.')
      ]),
      G('ch1_hall')
    ],

    ch1_hall_godi: [
      B('sigtrygg_hall_yule', 'smoke', 'zoomIn'),
      E({ flag: 'ch1_met_godi', codex: 'thorvald' }),
      N('Thorvald the Godi sits alone, as he always does, in the darkest corner of the hall, where the smoke gathers under the roof. He wears his antlered hood even indoors. His white beard is braided with small bones, and his rune-staff leans against the wall beside him like a second, quieter old man.'),
      N('People leave a space around him at every feast. Nobody says why.'),
      S('thorvald', 'Sigtrygg\'s wolf. Sit. You smell of the forest. Good. Better than smelling of the Christ-god\'s incense.', 'neutral'),
      S('thorvald', 'Midwinter comes in nine nights. We go up to the grove for the great blot. Odin has given this steading a good year: fat harvest, no sickness, ships home whole. He will want his due.', 'neutral'),
      S('player', 'He always wants his due.'),
      S('thorvald', 'He always *gets* his due. The wanting is ours. Remember that, when you are standing in the grove.', 'neutral'),
      N('His old eyes go to your right hand, to the white line across your palm.'),
      S('thorvald', 'Odin marks his own. Some with a lost eye, some with a hanging-scar. Some with a cut across the hand where a man holds his sword.', 'neutral'),
      S('thorvald', 'Do you want to know what the runes say of you, Saxon-born? Yule is a thin night. They speak clearly when the year turns.', 'neutral'),
      C('Thorvald is already reaching for the bag at his belt.', [
        { text: '“Cast them.”',
          effects: { flag: 'ch1_rune_reading' },
          then: [
            X('drum'),
            N('He spills the little bone tiles onto a square of white linen and stirs them with one long finger, murmuring in a Norse so old you only catch one word in three. Then he draws three, without looking, and lays them in a row.'),
            S('thorvald', 'ᚦ. *Thurs.* The thorn. The giant at the gate. Danger, and a thing that must be broken through.', 'neutral'),
            S('thorvald', 'ᚱ. *Raido.* The road. A long riding. A journey further than you think.', 'neutral'),
            S('thorvald', 'And... ᛟ. *Othala.* Inheritance. Land. The hall of the fathers.', 'neutral'),
            N('He looks at the three runes for a long time. He does not look pleased.'),
            S('thorvald', 'A thorn, a road, and a home. You will go a very long way, wolf, to come back to where you started. And something waits at the gate.', 'neutral'),
            T('The hall of the fathers. Whose fathers? I have two. One\'s ash and one\'s drunk.')
          ] },
        { text: '“I\'d rather not know.”',
          then: [
            S('thorvald', 'Ha. Wise. Most men who hear their runes spend the rest of their lives running towards them, or away. Both roads end in the same place.', 'smile'),
            N('He ties the bag shut again, but you notice he keeps his hand on it.')
          ] },
        { text: '“The Christ-priests say fortune-telling is a sin.” (Bait him.)',
          effects: { name: 1 },
          then: [
            N('Thorvald\'s face does not change. Only the bones in his beard click, very softly, as he turns his head to look at you properly.'),
            S('thorvald', 'Do they. And which Christ-priest taught you that, Sigtrygg\'s son? Some fat bishop in a hall that burned?', 'angry'),
            S('thorvald', 'Careful. The gods hear what you say at Yule. They are patient, but they keep count.', 'neutral'),
            T('I don\'t know why I said that. It came out of somewhere very old.')
          ] }
      ]),
      G('ch1_hall')
    ],

    ch1_hall_hrolf: [
      B('sigtrygg_hall_yule', 'smoke', 'zoomIn'),
      M('tension'),
      E({ flag: 'ch1_greeted_hrolf' }),
      N('Every step down the hall to Hrolf\'s table feels like walking out onto thin ice. His crew watch you come. Some grin. Some put their hands on the table, near their knives, not quite touching.'),
      N('Hrolf does not get up. He sits with his back to a post, the bearskin open, a bone in one hand. He finishes chewing before he looks at you.'),
      S('hrolf', 'Sigtrygg\'s pup.', 'neutral'),
      S('hrolf', 'You\'ve grown. I remember when you fit under a table.', 'smile'),
      N('A couple of his older men laugh. Bjarki, beside him, laughs loudest, without knowing what the joke is.'),
      T('He remembers. Of course he remembers. He wants me to know he remembers.'),
      C('Hrolf waits, chewing.', [
        { text: '“And I remember who kicked it over.”',
          effects: { army: -5, name: 1, flag: 'ch1_defied_hrolf' },
          then: [
            N('The laughter at the table stops. Hrolf puts down the bone. He wipes his fingers on his beard, very carefully, one at a time.'),
            S('hrolf', 'Good.', 'neutral'),
            S('hrolf', 'A man should remember the things that happen to him. It keeps him careful.', 'smile'),
            S('hrolf', 'I remember things too, pup. I remember every man who ever looked at me the way you\'re looking at me now. I could tell you where every one of them is buried.', 'neutral'),
            T('My hand is on my knife. I don\'t remember putting it there. Under Sigtrygg\'s roof. Never under Sigtrygg\'s roof.')
          ] },
        { text: '“Welcome to my father\'s hall, Hrolf. Drink deep.”',
          effects: { army: 5, name: -1, flag: 'ch1_welcomed_hrolf' },
          then: [
            N('You pour for him yourself, from the jug on his table, the way a host\'s son should. Your hand does not shake. You are proud of that and ashamed of it at the same time.'),
            S('hrolf', 'Guest-right from Sigtrygg\'s pup. Well, well. He\'s taught you manners.', 'smile'),
            S('hrolf', 'Some Saxons are wiser than others, you know. Some of them pay us to stay away. Silver every spring, and we leave their fields alone. A sensible arrangement.', 'smile'),
            S('hrolf', 'You should meet one or two, pup. You\'d have a lot to talk about.', 'smile'),
            T('I don\'t know what he means. I know he means something.')
          ] },
        { text: '(Say nothing. Hold his eye until he looks away.)',
          effects: { flag: 'ch1_stared_hrolf' },
          then: [
            N('You say nothing. You look at him. The way you looked at a grey-bearded Dane once, on your back in the rushes, a long time ago.'),
            N('Hrolf looks back. The noise of the hall seems to fall away around the two of you. A heartbeat. Two. Five.'),
            N('Hrolf does not look away. Hrolf never looks away. But at the end of it he smiles, slowly, and that is somehow worse.'),
            S('hrolf', 'Wolf\'s eyes. Sigtrygg always said so.', 'smile'),
            S('hrolf', 'I\'ve killed a lot of wolves.', 'neutral')
          ] }
      ]),
      N('Bjarki leans across the table. Up close he is younger than you thought, a year or two younger than you, with a fresh blue line tattooed up the side of his throat that is still scabbed at the edges.'),
      S('bjarki', 'Is it true you still pray to the nailed god when you think no one\'s looking? My cousin says he saw you cross yourself before the Pictish fight.', 'smile'),
      S('player', 'Your cousin was hiding behind the baggage carts during the Pictish fight. I\'m surprised he saw anything.'),
      N('Hrolf\'s men roar. Bjarki goes red to the roots of his shaved scalp. Hrolf doesn\'t laugh. He watches his nephew\'s face, then yours, like a man watching two dogs circle.'),
      S('bjarki', 'Laugh now, Saxon. It\'s a long winter.', 'angry'),
      T('There it is. He\'s been wanting this all night. He wants it more than he wants his supper.'),
      G('ch1_hall')
    ],

    /* =================================================================== THE TOAST */
    ch1_toast: [
      B('sigtrygg_hall_yule', 'embers', 'zoomIn'),
      A('crowd'),
      M('feast'),
      N('You take your place at the high table. Eydis slides your drinking horn back to you, empty, with enormous dignity.'),
      X('toast'),
      N('Sigtrygg stands, and bangs his cup three times on the table. The hall goes quiet in waves, from the high seat back to the doors, until even Hrolf\'s men have stopped talking.'),
      S('sigtrygg', 'Fifteen winters ago I sailed home with a gift nobody wanted.', 'smile'),
      S('sigtrygg', 'A Saxon whelp who bit me on the hand the first night.', 'smile'),
      X('cheer'),
      N('Laughter rolls down the hall. Sigtrygg holds up his left hand and shows them the little white crescent of teeth-marks at the base of his thumb, and the laughter doubles.'),
      IF({ flag: 'spat_at_sigtrygg' }, [
        S('sigtrygg', 'And that was *after* he spat in my beard. Odin\'s ravens, I said, he has teeth. I didn\'t know he meant to prove it.', 'smile')
      ]),
      IF({ flag: 'stayed_silent' }, [
        S('sigtrygg', 'Not a word out of him for a whole winter. Not one. I thought I\'d brought home a mute. Then he learned Norse, and now I can\'t shut him up.', 'smile')
      ]),
      IF({ flag: 'name_said' }, [
        S('sigtrygg', 'He told me his name like a jarl\'s son, with the roof burning over his head. I knew then I\'d have trouble with him.', 'smile')
      ]),
      T('He tells it like a saga. Like it happened to somebody else. Maybe, for him, it did.'),
      S('sigtrygg', 'That whelp has stood in eleven shield-walls, killed a Pictish chief, and beaten my daughter at knife-throwing.', 'smile'),
      S('sigtrygg', 'Once.', 'smile'),
      IF({ flag: 'ch1_beat_eydis_knives' }, [
        S('eydis', 'TWICE! *Twice*, now, as of tonight, and I let him both times!', 'angry'),
        S('sigtrygg', 'Twice? Ha! She did not. She did not, either time. Look at her face!', 'smile')
      ], [
        S('eydis', 'I let him!', 'smile'),
        S('sigtrygg', 'She did not.', 'smile')
      ]),
      X('cheer'),
      N('The whole hall is laughing now. Even Hrolf\'s men. Sigtrygg waits for it to settle, and when he speaks again his voice has changed. Not loud. It doesn\'t need to be.'),
      S('sigtrygg', 'The gods gave me one child of my body, and she is a great trial to me.', 'smile'),
      S('sigtrygg', 'Then they gave me another, out of the fire. I didn\'t ask for him. I wasn\'t sure I wanted him. I\'ve been sure every day since.', 'neutral'),
      N('He raises his cup to you.'),
      S('sigtrygg', 'Ulfr Sigtryggsson. My son.', 'smile'),
      X('cheer'),
      N('The hall roars. Fists on tables, cups raised, a hundred voices shouting your name. Eydis is shouting loudest of all, standing on the bench.'),
      N('Sigtrygg reaches up and lifts something from around his own neck: a small iron hammer on a thong, black with age and smooth with handling. Thor\'s hammer. You have never once seen him without it.'),
      S('sigtrygg', 'This was my father\'s. It\'s stood in every shield-wall I ever stood in. Eleven of them, I\'d have said, until you passed me.', 'neutral'),
      S('sigtrygg', 'It\'s warm. Don\'t let it get cold.', 'smile'),
      CS([
        { closeup: { id: 'sigtrygg', mood: 'smile' }, sfx: 'heartbeat', music: 'sorrow',
          caption: 'He puts it into your scarred palm and closes your fingers over it with both his hands.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' },
          caption: 'Iron, still warm from his skin. The weight of it is nothing. The weight of it is everything.' }
      ]),
      E({ item: 'thor_hammer', flag: 'thor_hammer_given', bond: { sigtrygg: 1 } }),
      C('The hammer is warm in your hand.', [
        { text: 'Put it on. Let them see it.',
          effects: { kin: 5, name: -1, flag: 'ch1_hammer_worn' },
          then: [
            N('You hang it around your neck, outside your mail, where every man in the hall can see it. A fresh roar goes up. Sigtrygg\'s eyes are suspiciously bright.'),
            T('Sigtrygg\'s hammer. Sigtrygg\'s son. It fits. Why does it fit so easily?')
          ] },
        { text: 'Without thinking, touch it to your lips.',
          effects: { name: 1, flag: 'ch1_hammer_kissed' },
          then: [
            N('You lift it to your mouth and kiss it, quickly, before you hang it round your neck. It is only afterwards that you realise where that gesture came from.'),
            N('Bishop Wigmund, in Haldwick chapel, kissing the gold cross before the Mass. Every man in the hall in a line behind him, doing the same.'),
            N('Thorvald, in his dark corner, is watching you. So is Eydis, with an odd look on her face. Nobody else seems to have noticed.'),
            T('Some things go deeper than names.')
          ] },
        { text: 'Close your scarred fist around it. Say nothing.',
          effects: { bond: { sigtrygg: 1 } },
          then: [
            N('You close your fist around the hammer and say nothing at all, because you do not trust your voice. Sigtrygg sees. He nods once, gruffly, and sits down very fast.'),
            T('Cenwulf gave me this scar. Sigtrygg gave me this hammer. Two fathers\' gifts in one hand. Neither of them asked me first.')
          ] }
      ]),
      G('ch1_insult')
    ],

    /* =================================================================== THE INSULT */
    ch1_insult: [
      B('sigtrygg_hall_yule', 'embers', 'drift'),
      M('tension'),
      N('The cheering is still dying away when a bench scrapes, loudly, at the table by the fire.'),
      CS([
        { bg: 'sigtrygg_hall_yule', fx: 'embers', camera: 'zoomIn', sfx: 'footstep', music: 'tension',
          caption: 'Bjarki is on his feet. Swaying a little. A drinking horn in one hand, and the other hand on the head of the axe in his belt.' },
        { closeup: { id: 'bjarki', mood: 'smile' }, who: 'bjarki', text: 'Your son?', mood: 'smile' },
        { closeup: { id: 'bjarki', mood: 'angry' }, who: 'bjarki', text: 'Your *thrall*, you mean. Dress a Saxon dog in mail and it still lifts its leg on the church door.', mood: 'angry' },
        { bg: 'sigtrygg_hall_yule', fx: 'embers', camera: 'static', sfx: 'heartbeat',
          caption: 'Silence. Real silence, this time. A dog under a table whines and goes quiet.' },
        { closeup: { id: 'hrolf', mood: 'smile' },
          caption: 'Hrolf sits back against his post, and smiles. He doesn\'t stop his nephew. He doesn\'t say a single word.' }
      ]),
      IF({ flag: 'spared_saxon_boy' }, [
        S('bjarki', 'I heard about you, Saxon. Your first raid. You let a pig-boy run squealing back to his sty because he cried at you in your mother\'s tongue.', 'smile')
      ]),
      IF({ flag: 'killed_saxon_boy' }, [
        S('bjarki', 'Oh, I know, I know, my uncle says you killed a farm boy once. A farm boy with a *fork*. The skalds are still singing about it.', 'smile')
      ]),
      IF({ flag: 'ch1_hammer_kissed' }, [
        S('bjarki', 'And did you all see him kiss Thor\'s hammer like a Christ-priest kissing his little cross? I saw it. *Everyone* saw it.', 'smile')
      ]),
      S('eydis', '*(under her breath)* Oh, he\'s dead.', 'angry'),
      T('Every man in this hall is looking at me. Danes and Saxon thralls. Sigtrygg. Hrolf. They\'re all waiting to see whose son I am.'),
      T('Same question as the farmstead. Different man asking.'),
      C('Your answer:', [
        { text: '“Say that with a sword in your hand, Bjarki.”',
          effects: { flag: 'ch1_answer_sword' },
          then: [
            N('You don\'t stand up. You don\'t raise your voice. You don\'t need to; the hall is so quiet that a whisper would carry.'),
            S('player', 'Say that with a sword in your hand, Bjarki.'),
            S('bjarki', 'Gladly, Saxon. *Gladly.* Name the ground.', 'smile'),
            X('cheer'),
            N('The hall erupts. Half of it is cheering you. Half of it is cheering him. All of it is cheering the fight.')
          ] },
        { text: '“I\'d answer you, but I don\'t speak goat.”',
          effects: { kin: 5, flag: 'ch1_answer_goat' },
          then: [
            S('player', 'I\'d answer you, Bjarki, but I don\'t speak goat.'),
            X('cheer'),
            N('For one heartbeat nothing happens. Then Asgeir, of all people, makes a long, mournful bleat, and the hall explodes.'),
            N('Men are laughing so hard they fall off benches. Eydis has her face in her hands and her shoulders are shaking. Even some of Hrolf\'s crew are grinning into their beards.'),
            N('Bjarki\'s face goes through red, to white, to something worse. He throws down his horn so hard it splits.'),
            S('bjarki', 'Then I\'ll teach you to speak iron. *Holmgang*, Saxon! I call you to the cloak! Before the gods and all these witnesses, I call you!', 'angry')
          ] },
        { text: 'Ignore him. Drink your ale.',
          effects: { kin: -5, army: -5, flag: 'ch1_answer_ignored' },
          then: [
            N('You pick up your horn, and find it empty, and pretend to drink anyway. You do not look at Bjarki. You do not look at anyone.'),
            N('Some of Hrolf\'s men start to laugh. It is not a nice sound.'),
            N('Then Sigtrygg sets down his cup. Very gently. Every man in the hall hears it.'),
            S('sigtrygg', 'My son does not sit while he is called a dog.', 'angry'),
            N('He does not look at you when he says it. He does not need to. You feel it like a slap.'),
            T('He\'s right. Gods, he\'s right. If I let it pass, every man in the Army will be saying it by the thaw.'),
            S('player', 'Holmgang, then, Bjarki. Since you want it so badly.', 'angry'),
            S('bjarki', 'Ha! Took the old man to make you stand up, Saxon. I\'ll remember that, when I\'m wiping your blood off my boots.', 'smile')
          ] }
      ]),
      N('Thorvald the Godi rises from his dark corner. He is so seldom seen standing that the hall falls quiet again just to watch him do it. He strikes his rune-staff once on the floor.'),
      X('drum'),
      S('thorvald', 'A challenge is made under this roof at Yule, before the god-posts and the fire. The gods have heard it. It cannot be unsaid.', 'neutral'),
      S('thorvald', 'Holmgang, at dawn, on the river-meadow. One cloak, five ells square, pegged at its corners with hazel. Three shields each. The fight ends at first blood, at yielding, or at death.', 'neutral'),
      S('thorvald', 'A man who steps off the cloak with one foot gives ground, and his honour with it. A man who steps off with both feet has fled. The victor chooses what becomes of the loser. That is the law.', 'neutral'),
      N('Hrolf stands at last. He stretches, slowly, like a bear coming out of a winter\'s sleep, and looks at Sigtrygg across the length of the hall.'),
      S('hrolf', 'Let the gods judge, then. It\'s what they\'re for.', 'smile'),
      S('sigtrygg', 'Aye. Let them.', 'neutral'),
      N('Hrolf\'s eyes come to you. Then to his nephew. Then back to you. His smile doesn\'t move at all.'),
      E({ quest: { id: 'ch1_holmgang', title: 'The Holmgang', status: 'active', text: 'Bjarki, nephew of Hrolf, called you a Saxon dog at Sigtrygg\'s Yule feast. You meet him on the cloak at dawn: three shields each, first blood, yielding or death.' } }),
      M('feast'),
      N('The feast goes on, after a fashion. It is louder than before, and much less merry. Men keep looking at you sidelong, the way you look at a horse you are thinking of betting on.'),
      G('ch1_night')
    ],

    /* =================================================================== THE NIGHT BEFORE */
    ch1_night: [
      B('steading_winter', 'snow', 'drift'),
      A('night'),
      M('sorrow'),
      N('Long after midnight, you sit on the edge of the smithy forge in the yard, where the coals still give out a little heat. The snow has stopped. The stars are hard and white over the river. Behind you, the hall is a long hump of sleep and snoring.'),
      N('Your weapons are laid out on the anvil in front of you. You have been looking at them for an hour without seeing them.'),
      T('Bjarki is fast. Faster than me, probably. Reckless. He fights like he wants everyone to watch him do it.'),
      T('If I kill him, Hrolf will want my blood. If I spare him, Hrolf will say I\'m soft, and every man in his crew will believe it. If I lose...'),
      T('If I lose, at least it\'s over. That\'s a coward\'s thought. I\'m thinking it anyway.'),
      X('footstep'),
      N('Crunching snow. Eydis, wrapped in her father\'s spare cloak, which drags behind her like a bridal train. She has a jug in one hand and two cups in the other.'),
      S('eydis', 'Not Asgeir\'s. I swear by Freyja. Real mead. I stole it from Father\'s own barrel.', 'smile'),
      N('She sits down beside you on the forge, pours, and hands you a cup. For a while neither of you says anything.'),
      S('eydis', 'You know why he did it, don\'t you? Bjarki. It isn\'t about you being Saxon. Not really.', 'neutral'),
      S('eydis', 'Hrolf\'s been in the south all autumn. Came back with more silver than he left with, and nobody knows where it came from. He\'s building something. He needs men who aren\'t Father\'s men.', 'neutral'),
      S('eydis', 'Everybody in the Army knows you\'re the best fighter in Father\'s house. If Bjarki beats you, then Father\'s house is weak, and Hrolf\'s is strong. That\'s the real holmgang. You\'re just standing on the cloak for it.', 'angry'),
      T('She\'s right. She\'s usually right about things like this. She just usually says them while punching somebody.'),
      S('eydis', 'So. Are you afraid?', 'neutral'),
      C('Eydis is watching your face in the forge-glow.', [
        { text: '“Yes.”',
          effects: { bond: { eydis: 1 }, flag: 'ch1_told_eydis_afraid' },
          then: [
            S('player', 'Yes.'),
            N('She doesn\'t laugh. She doesn\'t tease. She just nods, slowly, as if you\'ve told her something she already knew and was glad to hear anyway.'),
            S('eydis', 'Good. The ones who aren\'t afraid are the ones who die stupid. Father says that.', 'neutral'),
            S('eydis', 'I\'m afraid too, if you want to know. Not of Bjarki. Of having to be nice to Father all winter if you get yourself killed.', 'smile'),
            S('eydis', 'So don\'t.', 'sad')
          ] },
        { text: '“Of Bjarki? He fights like a drunk dancing.”',
          then: [
            S('eydis', 'Ha! He does, a bit. With that little hop before he swings. Did you see? Like a goat on a roof.', 'smile'),
            S('eydis', '...But drunks dancing still break things, Ulfr. Don\'t get cocky. That\'s *my* job.', 'neutral')
          ] },
        { text: '“I\'m afraid of what I\'ll do if I win.”',
          effects: { bond: { eydis: 1 } },
          then: [
            S('eydis', 'Kill him, you mean.', 'neutral'),
            S('player', 'Or not kill him. Either way, it\'s a choice. Either way, Hrolf\'s watching.'),
            N('Eydis is quiet a long while. She turns her cup in her hands, a gesture so like her father\'s it makes your chest ache.'),
            S('eydis', 'Then choose what you can live with. Not what Hrolf can live with. Not even what Father can. You\'re the one who has to sleep after.', 'neutral'),
            S('eydis', 'That\'s the trouble with you, you know. You *think*. Most men just swing.', 'smile')
          ] }
      ]),
      S('eydis', 'I\'m holding your shields tomorrow, by the way. Don\'t argue. Asgeir\'s hands shake and anyone else would drop them on purpose for a share of Hrolf\'s silver.', 'neutral'),
      S('player', 'I wasn\'t going to argue.'),
      S('eydis', 'You were going to argue. You had the arguing face.', 'smile'),
      N('She reaches past you and picks up each of your weapons in turn, weighing them the way she weighs everything: sceptically.'),
      G('ch1_weapon')
    ],

    ch1_weapon: [
      B('steading_winter', 'snow', 'zoomIn'),
      S('eydis', 'So. What are you taking onto the cloak?', 'neutral'),
      N('Three weapons on the anvil. Your sword, a gift from Sigtrygg when you came of age, with a plain iron hilt and a good Frankish blade. Your bearded axe, the one you carried against the Picts. And the long Dane axe, the two-hander, its haft as tall as your chin.'),
      S('eydis', 'I say the big axe. Three shields don\'t last long against a Dane axe. Split them like kindling, one, two, three, and then he\'s got nothing between you and him but his pretty face.', 'smile'),
      X('footstep'),
      N('Another set of boots in the snow, heavier. Sigtrygg, a cloak thrown over his nightshirt, his beard-braids undone for once. He looks older with them loose.'),
      S('sigtrygg', 'The big axe. Ha. That\'s your mother speaking, girl. She\'d have taken the big axe to a wedding.', 'smile'),
      S('sigtrygg', 'Take the sword, Ulfr. I\'ve watched Bjarki fight since he was in swaddling. He\'s fast, but he\'s reckless. He overcommits after three missed blows: he swings, he misses, he swings harder, he misses, and the third time he throws his whole weight in.', 'neutral'),
      S('sigtrygg', 'That third swing is your door. A sword finds a door better than an axe does. Parry, wait, parry, and *then*.', 'neutral'),
      S('eydis', 'Or, *or*, he hooks Bjarki\'s shield down with the bearded axe and bashes his teeth in. That\'s what you did to the Pict, isn\'t it? Hook and bash. Everyone talks about it.', 'smile'),
      S('sigtrygg', 'That too. Gods help me, I\'ve raised two of you who think a fight is a debate.', 'smile'),
      S('sigtrygg', 'It\'s your cloak, son. Your fight. Pick what your hand trusts.', 'neutral'),
      C('What do you take onto the cloak?', [
        { text: 'The sword. Parry, wait, and find the door.',
          effects: { weapon: 'sword' },
          then: [
            N('You pick up the sword. It settles into your hand like it was waiting for you.'),
            S('sigtrygg', 'Good. Watch his shoulders, not his blade. Count his misses. *Three*, Ulfr.', 'smile'),
            S('eydis', 'Boring. Sensible and boring. You\'ll probably win.', 'smile')
          ] },
        { text: 'The bearded axe. Hook his shield, and break him.',
          effects: { weapon: 'bearded_axe' },
          then: [
            N('You pick up the bearded axe. The hooked edge of the blade, the beard, gleams in the forge-light.'),
            S('eydis', 'Ha! Hook and bash. He\'ll never see it coming. He never sees anything coming.', 'smile'),
            S('sigtrygg', 'Keep your own shield close. He\'ll try to hook yours back, and he\'s quicker than you on the pull.', 'neutral')
          ] },
        { text: 'The Dane axe. Split his shields like kindling.',
          effects: { weapon: 'dane_axe' },
          then: [
            N('You heft the Dane axe in both hands. Heavy. Slow. And when it lands, nothing on the cloak will stand in front of it.'),
            S('eydis', 'YES. That\'s my brother. Split him to the saddle!', 'smile'),
            S('sigtrygg', 'Two hands on the haft means Eydis holds your shield in front of you, the old way, the way holmgangs were fought when I was young. Trust her arm. And every swing you miss, he gets a free one. Don\'t miss.', 'neutral'),
            S('eydis', 'He won\'t miss. And if he does, I\'ll hit Bjarki with the shield. Nobody said I couldn\'t.', 'smile')
          ] }
      ]),
      S('sigtrygg', 'Now. Bed, the both of you. You\'ll want to have slept, Ulfr, even if you don\'t sleep.', 'neutral'),
      N('Eydis goes. At the door of the hall she turns and looks back at you, and opens her mouth as if she means to say something more, and doesn\'t. Then she\'s gone.'),
      N('Sigtrygg lingers a moment. He looks down at the hammer around your neck, and something passes over his face too quickly to name.'),
      S('sigtrygg', 'Whatever happens on that cloak, you\'re my son. Hrolf doesn\'t get to decide that. Nor Bjarki. Nor any god.', 'neutral'),
      S('sigtrygg', '...Get some sleep.', 'smile'),
      N('He goes in. You stay by the forge until the coals are grey.'),
      G('ch1_vigil')
    ],

    ch1_vigil: [
      B('steading_winter', 'snow', 'drift'),
      A('night'),
      M('sorrow'),
      N('The cold comes up through the stone of the forge. Somewhere out on the river, ice cracks with a sound like a far-off sword-blow.'),
      T('*A Saxon dog in mail.* Bjarki isn\'t clever. He doesn\'t need to be. He only said what half the Army thinks.'),
      T('I don\'t remember my mother\'s face. I remember my father\'s hands. I remember a hall with blue cloth and golden boars, and a dog called Hwita, and a little girl who said she was the wolf-queen.'),
      IF({ flag: 'pro_promised_leofrun' }, [
        T('I promised her for ever and ever. I was eight. Eight-year-olds promise everything.')
      ]),
      T('I remember all of it in English. Everything after that, I remember in Norse.'),
      T('Which one of me is going onto that cloak tomorrow?'),
      N('Without quite deciding to, you close your hand around the hammer at your throat. The iron is cold now. You think of the gods, and find that more than one answers.'),
      C('Before dawn, a man prays, or doesn\'t.', [
        { text: 'Pray to Thor. Strength for the arm, and a straight eye.',
          effects: { name: -1, flag: 'ch1_prayed_thor' },
          then: [
            N('You pray to Thor the way Sigtrygg taught you: not on your knees, but standing, with your face to the north and the hammer in your fist. Red-beard, thunder-driver, giant-killer. Make my arm strong. Make my eye straight.'),
            X('thunder'),
            N('Far off, over the hills to the west, something rumbles. Thunder, in winter. Or the ice on the river. Or nothing at all.'),
            T('Thor doesn\'t care where I was born. Thor cares whether I can swing. That\'s simpler. I like simpler.')
          ] },
        { text: 'The old words come back without asking. *Pater noster, qui es in caelis...*',
          effects: { name: 1, flag: 'ch1_prayed_christ' },
          then: [
            N('You don\'t mean to. It is like a tune heard in childhood, coming back all at once. *Pater noster, qui es in caelis, sanctificetur nomen tuum...*'),
            IF({ flag: 'pro_confessed_cake' }, [
              N('One Pater Noster, before you sleep, said *properly*. Bishop Wigmund\'s penance, fifteen years late. You say it properly.')
            ], [
              N('You get as far as *panem nostrum* and lose the rest. Fifteen years. You say the bit you remember twice.')
            ]),
            T('I\'m wearing Thor\'s hammer and saying the Christ-prayer. If Thorvald saw me, he\'d cut my throat himself. If Bishop Wigmund saw me, he\'d faint.'),
            T('Neither of them is here. Just me. Just both of me.')
          ] },
        { text: 'No prayer. Gods didn\'t help Haldwick. Sharpen the blade instead.',
          effects: { flag: 'ch1_prayed_none' },
          then: [
            X('sword'),
            N('You take the whetstone from your belt and draw it along the edge, long and slow, the way Cenwulf did once, and Sigtrygg did after him. The sound is very loud in the frozen yard.'),
            T('Haldwick had a bishop and a chapel and a gold cross. Danes came anyway. Thor\'s men burned it, and Thor didn\'t save the Danes I watched die at the stream either.'),
            T('The sharp end belongs to the other fellow. That\'s the only prayer I trust.')
          ] }
      ]),
      N('Near dawn, you sleep a little, sitting up against the cold stone. You dream.'),
      CS([
        { bg: 'memory_flash', fx: 'fog', camera: 'zoomIn', fade: 'white', sfx: 'heartbeat', music: 'tension',
          caption: 'A low black door in a wall above the sea.' },
        { closeup: { id: 'hooded_man', mood: 'neutral', detail: 'ring' }, sfx: 'door',
          caption: 'A hand on the bar. A gleam of silver. A boar\'s head.' },
        { bg: 'memory_flash', fx: 'embers', camera: 'shake', sfx: 'fire_whoosh',
          caption: 'Then the hall is burning, and a scarred man is laughing, and someone small is crying your name across the water, and you can\'t—' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'drift', sfx: 'horn', fade: 'white', ambient: 'wind',
          caption: 'A horn. Grey light. Someone is shaking your shoulder. It\'s dawn.' }
      ]),
      G('ch1_holmgang')
    ],

    /* =================================================================== THE HOLMGANG */
    ch1_holmgang: [
      CS([
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'zoomOut', ambient: 'wind', music: 'ritual', fade: 'in',
          caption: 'The river-meadow at dawn. Frost on every blade of grass. The sun a cold coin behind the mist.' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'panRight', ambient: 'crowd', sfx: 'drum',
          caption: 'Half the Army has walked out from Jorvik to watch. They stand ten deep around the ropes, stamping their feet, passing flasks, laying bets in hack-silver.' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'zoomIn',
          caption: 'In the middle, an oxhide cloak five ells square, pegged at its corners with hazel. Around it, three furrows cut in the frozen earth, and hazel poles strung with rope.' },
        { closeup: { id: 'thorvald', mood: 'neutral' }, who: 'thorvald', text: 'Odin, Thor, and all the gods who watch the ways of men: see this ground. Two men come to it with a quarrel. Let the iron say which of them the gods favour.', mood: 'neutral', sfx: 'drum' },
        { closeup: { id: 'eydis', mood: 'neutral' },
          caption: 'Eydis at the edge of the cloak, three linden shields stacked against her knees, her jaw set like a trap.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' },
          caption: 'Sigtrygg by the rope, arms folded, his beard braided tight again. He looks at you once, and nods, and then looks at nothing.' },
        { closeup: { id: 'hrolf', mood: 'smile', detail: 'eyes' },
          caption: 'Hrolf across the cloak, wrapped in his bearskin, not cold at all. He is not watching his nephew. He is watching you.' },
        { closeup: { id: 'bjarki', mood: 'smile' }, who: 'bjarki', text: 'Morning, Saxon! Did you say your prayers? Which god did you pray to? I\'ve been wondering all night.', mood: 'smile' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'zoomIn', sfx: 'horn', music: 'battle',
          caption: 'Thorvald raises his rune-staff. The crowd goes still. Breath smokes from a thousand mouths.' }
      ]),
      E({ codex: 'bjarki_brother' }),
      B('holmgang_dawn', 'snow', 'zoomIn'),
      AS('bjarki_brother', BROTHER, 'Three shields, Bjarki. Make them count. Uncle\'s watching.', 'neutral'),
      N('Behind Bjarki, holding his spare shields, stands one of his brothers: heavier, older, quieter, with the same blue lines on his arms. Two more just like him stand at the rope. They have the look of men who never forget a debt.'),
      S('eydis', '*(low, handing you the first shield)* His left shoulder drops before he swings. Watch the shoulder. And don\'t you dare die, or I\'ll never forgive you.', 'neutral'),
      IF({ flag: 'ch1_told_eydis_afraid' }, [
        S('eydis', '*(even lower)* Be afraid. Just be afraid *after*.', 'smile')
      ]),
      IF(function (st) { return st.weapon === 'dane_axe'; }, [
        T('Cloak under my boots. The Dane axe in both hands. Eydis at my shoulder with the shield, the old way. Bjarki in front of me.')
      ], [
        IF(function (st) { return st.weapon === 'sword'; }, [
          T('Cloak under my boots. Shield on my arm. Sigtrygg\'s sword in my hand. Bjarki in front of me.')
        ], [
          T('Cloak under my boots. Shield on my arm. The bearded axe in my hand, the one that hooked the Pict. Bjarki in front of me.')
        ])
      ]),
      T('Fifteen winters of Ulfr, and eight of Aldric, and none of it matters now except my feet.'),
      S('thorvald', 'Begin.', 'neutral'),
      { t: 'combat',
        config: { mode: 'holmgang', enemies: ['bjarki'], title: 'Holmgang: Ulfr vs Bjarki', bg: 'holmgang_dawn',
          firstBlood: true, shields: 3, allowYield: true, loseMode: 'branch' },
        branches: {
          win: [G('ch1_win')],
          yield: [
            E({ army: 5, kin: -10, flags: { lost_to_bjarki: true, yielded_to_bjarki: true } }),
            G('ch1_after_yield')
          ],
          lose: [
            E({ army: 5, kin: -5, flag: 'lost_to_bjarki' }),
            G('ch1_after_loss')
          ]
        } },
      G('ch1_win')
    ],

    ch1_win: [
      B('holmgang_dawn', 'snow', 'zoomIn'),
      A('crowd'),
      M('tension'),
      CS([
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'shake', sfx: 'shield_hit', fade: 'white',
          caption: 'He misses once. Twice. The third time he throws his whole weight behind the swing, wide, far too wide, and the door opens.' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'zoomIn', sfx: 'sword', fade: 'red',
          caption: 'Your blow lands. Bjarki spins and goes down on the oxhide, and the frost around him blooms red.' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'static', sfx: 'heartbeat',
          caption: 'A thousand men are shouting. You can\'t hear any of them. Only your own heart, and his breathing.' }
      ]),
      S('thorvald', 'First blood! The gods have spoken. Bjarki Hrolf\'s-kin is beaten on the cloak.', 'neutral'),
      N('Bjarki is on his knees. His shield-arm hangs useless, blood running from a deep cut across his shoulder and down his tattooed arm. His axe lies an arm\'s length away. He doesn\'t reach for it.'),
      S('thorvald', 'By the law of the holmgang, the victor chooses. His life is yours, Ulfr Sigtryggsson. Take it, give it, or sell it.', 'neutral'),
      S('bjarki', 'Finish it.', 'hurt'),
      N('He spits blood into the frost and looks up at you, and for the first time he looks his age. Twenty winters, maybe. Younger than you.'),
      N('Across the cloak, Hrolf has not moved. His face shows nothing at all. Behind him, Bjarki\'s brothers have their hands on their axes.'),
      T('Kill him, and every Dane in Northumbria says Sigtrygg\'s son has teeth. Hrolf will never forgive it. Never.'),
      T('Spare him, and Hrolf\'s men will call it Saxon softness. Sigtrygg will call it wisdom. Which of them do I want to be right?'),
      C('Bjarki kneels on the bloody cloak. The choice is yours.', [
        { text: 'Kill him. He called the duel. He knew the rules.',
          effects: { army: 10, flag: 'bjarki_dead' },
          hint: 'Hrolf will never forgive this.',
          goto: 'ch1_kill' },
        { text: 'Spare him. Lower your blade.',
          effects: { kin: 10, army: -5, flag: 'bjarki_spared' },
          goto: 'ch1_after_spare' },
        { text: 'Spare him, for a ransom. Three marks of silver, paid by his uncle.',
          effects: { kin: 5, army: -5, silver: 30, flags: { bjarki_spared: true, ch1_bjarki_ransomed: true } },
          hint: 'The holmgang law allows it. Hrolf will have to pay in front of everyone.',
          goto: 'ch1_after_ransom' }
      ])
    ],

    /* ---------------------------------------------------------------- KILL */
    ch1_kill: [
      CS([
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'zoomIn', sfx: 'heartbeat', music: 'sorrow',
          caption: 'Bjarki doesn\'t beg. Give him that. He lifts his chin and looks you in the eye.' },
        { closeup: { id: 'bjarki', mood: 'hurt' }, who: 'bjarki', text: 'Valhalla, Saxon. Save me a seat. Oh— you won\'t be going, will you?', mood: 'hurt' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'shake', sfx: 'sword', fade: 'red', duration: 2600,
          caption: 'One blow.' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'static', ambient: 'wind', duration: 4500,
          caption: 'For a long moment the whole river-meadow is silent. Then the roar, from a thousand throats, half triumph and half something else.' }
      ]),
      E({ quest: { id: 'ch1_holmgang', title: 'The Holmgang', status: 'done', text: 'You beat Bjarki on the cloak and killed him, as the law allowed. Hrolf watched his sister\'s son die, and said nothing. Yet.' } }),
      G('ch1_after_kill')
    ],

    ch1_after_kill: [
      B('holmgang_dawn', 'snow', 'drift'),
      A('wind'),
      M('tension'),
      N('Hrolf ducks under the rope and walks out onto the cloak. Nobody stops him. Nobody would dare. He stands over his nephew\'s body and looks down at it for a long time.'),
      S('hrolf', 'He was my sister\'s son.', 'neutral'),
      N('Very calm. That is the worst part. Very, very calm.'),
      S('player', 'He called the duel. He knew the rules.'),
      S('hrolf', 'Yes.', 'neutral'),
      N('He looks at you for a long moment. The scar through his eye is white in the cold.'),
      S('hrolf', 'So do I.', 'neutral'),
      N('He turns and walks away across the frost. His crew part for him and close behind him. Bjarki\'s three brothers stay a moment longer, staring at you, before they lift their brother\'s body between them and follow.'),
      X('footstep'),
      N('Eydis lets out a breath you didn\'t know she had been holding. It smokes in the air between you.'),
      S('eydis', 'You just made the most dangerous man in Northumbria into your enemy.', 'neutral'),
      S('player', 'He was my enemy already. Now he knows that I know it.'),
      S('eydis', 'Hm.', 'neutral'),
      S('eydis', 'He had three brothers, you know. Three. You just saw them. They looked at you like they were measuring you for a grave-mound.', 'neutral'),
      N('Bjarki\'s axe still lies on the cloak where it fell: a fine thing, its blade inlaid with silver wire in the shape of a running beast. By the law of the holmgang, the loser\'s weapons belong to the victor.'),
      C('Bjarki\'s axe lies in the frost.', [
        { text: 'Take it. By holmgang-right, it\'s yours.',
          effects: { item: 'bjarki_axe', army: 2, flag: 'ch1_took_bjarki_axe' },
          then: [
            N('You pick it up. It\'s lighter than it looks, beautifully balanced. Some of Hrolf\'s men see you do it, and you see them see you.'),
            S('eydis', 'Well. That won\'t help.', 'neutral'),
            S('player', 'It\'s the law.'),
            S('eydis', 'So is blood-feud.', 'neutral')
          ] },
        { text: 'Leave it. Send it after him, for his pyre.',
          effects: { kin: 3 },
          then: [
            N('You pick up the axe and walk it to the rope, and hand it, haft-first, to the last of Bjarki\'s brothers before he can follow the others.'),
            S('player', 'For his pyre. He should have it with him.', 'neutral'),
            N('The brother looks at the axe, and at you. Something moves in his heavy face. Not forgiveness. But not nothing, either.'),
            AS('bjarki_brother', BROTHER, 'That changes nothing, Saxon.', 'angry'),
            AS('bjarki_brother', BROTHER, '...But I\'ll remember you did it.', 'neutral'),
            S('eydis', '*(quietly)* That was well done. Father will be proud.', 'smile')
          ] }
      ]),
      N('Sigtrygg comes last. He looks at the red patch of frost on the cloak, and at you, and his face is very still.'),
      S('sigtrygg', 'You did what the law allowed. No man can say otherwise.', 'neutral'),
      S('sigtrygg', 'But you\'ve opened a door, son. I\'ve seen what comes through doors Hrolf\'s standing behind.', 'sad'),
      T('I wanted to see his face. Hrolf\'s. When it happened. I wanted to see something in it.'),
      T('There was nothing there. Nothing at all. That\'s what frightens me.'),
      G('ch1_fireside')
    ],

    /* ---------------------------------------------------------------- SPARE */
    ch1_after_spare: [
      B('holmgang_dawn', 'snow', 'drift'),
      A('crowd'),
      M('tension'),
      E({ quest: { id: 'ch1_holmgang', title: 'The Holmgang', status: 'done', text: 'You beat Bjarki on the cloak and spared his life. “Your uncle needs you alive to carry his excuses.” Sigtrygg\'s house honoured you for it. Hrolf\'s men called it a Saxon habit.' } }),
      N('You lower your blade. Bjarki stares at it. Then at you.'),
      S('bjarki', 'Finish it.', 'hurt'),
      S('player', 'Your uncle needs you alive to carry his excuses.'),
      X('cheer'),
      N('A great shout goes up from Sigtrygg\'s men by the rope. From Hrolf\'s side of the meadow comes something else: a low, angry muttering, like surf on stones.'),
      N('Sigtrygg steps over the rope and raises one hand, and the whole meadow quiets.'),
      S('sigtrygg', 'First blood. The gods have judged. It is done.', 'neutral'),
      S('sigtrygg', 'Bjarki Hrolf\'s-kin lives by my son\'s gift. Let no man say there\'s a debt of blood between our houses this Yule. Let it end on the cloak, where the law ends it.', 'neutral'),
      N('Bjarki\'s brothers duck under the rope and haul him to his feet. He shakes them off, sways, and stands on his own, his good hand pressed to his shoulder. He will not look at you.'),
      N('Hrolf walks across the cloak to collect his nephew. As he passes you he does not stop or turn his head. He only speaks, quietly, so that only you can hear it.'),
      S('hrolf', 'Mercy.', 'neutral'),
      S('hrolf', 'That\'s a very Saxon habit.', 'smile'),
      T('He wanted me to kill him. I see it now. He wanted me to kill his own nephew, so he\'d have a reason.'),
      T('I didn\'t give him one. I don\'t know if that makes me Aldric, or just clever.'),
      X('footstep'),
      N('Eydis throws herself at you so hard you nearly go over backwards off the cloak, and hugs you, and then punches you in the chest.'),
      S('eydis', 'You idiot. You *beautiful* idiot. You had him and you let him go.', 'smile'),
      C('Eydis is grinning at you with tears freezing on her lashes.', [
        { text: '“Disappointed?”',
          then: [
            S('eydis', 'Gods, no. Do you know how much worse it is for him this way? He has to *live* with it. He has to walk around Jorvik for the rest of his life as the man Sigtrygg\'s Saxon didn\'t bother to kill.', 'smile'),
            S('eydis', 'That\'s worse than dying. For Bjarki, that\'s *much* worse than dying.', 'smile')
          ] },
        { text: '“I didn\'t want to start a blood-feud at Yule.”',
          effects: { bond: { eydis: 1 } },
          then: [
            S('eydis', 'No. You wanted to finish one. With *Hrolf*. I saw how you were looking at him.', 'neutral'),
            S('eydis', 'Not today, brother. Not on a cloak, in front of the whole Army, with the law against you. When you do it, do it properly.', 'neutral'),
            T('She\'s my sister. She knows me better than I like.')
          ] }
      ]),
      N('Sigtrygg says nothing at all. He only takes your face between his two big hands, the way he did when you were twelve, and holds it a moment, and lets go.'),
      E({ bond: { sigtrygg: 1 } }),
      G('ch1_fireside')
    ],

    /* ---------------------------------------------------------------- RANSOM */
    ch1_after_ransom: [
      B('holmgang_dawn', 'snow', 'drift'),
      A('crowd'),
      M('tension'),
      E({ quest: { id: 'ch1_holmgang', title: 'The Holmgang', status: 'done', text: 'You beat Bjarki on the cloak and spared him for a ransom of three marks of silver, which his uncle Hrolf had to pay out of his own purse in front of the whole Army.' } }),
      N('You lower your blade, and raise your voice so the whole meadow can hear.'),
      S('player', 'I\'ll take his life\'s price, not his life. Three marks of silver, by holmgang-law. His uncle can pay it.'),
      N('A ripple goes round the crowd: shock, then laughter, then a great deal of excited muttering. A ransom on the cloak is legal. It is also, for a man like Hrolf, a public humiliation of the most exquisite kind.'),
      S('thorvald', 'It is the law. Three marks. Who pays for Bjarki Hrolf\'s-kin?', 'neutral'),
      N('Every eye in the meadow turns to Hrolf.'),
      N('For one long moment he doesn\'t move. Then he unfastens a fat leather purse from his belt and tosses it underhand across the cloak. It lands at your feet with a heavy chink.'),
      S('hrolf', 'Count it, pup. I\'d hate for you to be cheated.', 'smile'),
      S('player', 'I trust you, Hrolf.', 'smile'),
      S('hrolf', 'No. You don\'t.', 'neutral'),
      N('He walks onto the cloak and hauls his nephew up by the collar, one-handed, like a puppy. Bjarki stumbles against him, white-faced. Hrolf pauses beside you.'),
      S('hrolf', 'Mercy, and a price. You\'ve learned the Saxon habits *and* the Frisian ones. Sigtrygg must be very proud.', 'smile'),
      S('sigtrygg', 'I am, as it happens.', 'neutral'),
      N('Hrolf and Sigtrygg look at each other across the cloak. Neither of them blinks. Then Hrolf walks away, and his crew go with him, and the meadow breathes again.'),
      S('eydis', 'Three *marks*. Ulfr. Three marks of Hrolf\'s silver!', 'smile'),
      S('eydis', 'That\'s half a rune-stone, you know. Just saying. Just *saying*.', 'smile'),
      IF({ flag: 'ch1_asked_eydis_mother' }, [
        T('Half a rune-stone. She said it like a joke. It wasn\'t.')
      ]),
      G('ch1_fireside')
    ],

    /* ---------------------------------------------------------------- YIELD (let him win) */
    ch1_after_yield: [
      B('holmgang_dawn', 'snow', 'drift'),
      A('crowd'),
      M('sorrow'),
      E({ quest: { id: 'ch1_holmgang', title: 'The Holmgang', status: 'done', text: 'You yielded to Bjarki on the cloak. Hrolf\'s men cheered. Eydis knew at once that you had let him win.' } }),
      CS([
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'zoomIn', sfx: 'shield_hit',
          caption: 'You lower your shield. You kneel on the oxhide. You say the word.' },
        { closeup: { id: 'bjarki', mood: 'smile' }, who: 'bjarki', text: 'He YIELDS! You heard him! The Saxon dog yields!', mood: 'smile', sfx: 'cheer' },
        { closeup: { id: 'hrolf', mood: 'smile' },
          caption: 'Hrolf\'s men roar. Hrolf himself only smiles, and nods, very slightly, as though a sum has come out the way he expected.' },
        { closeup: { id: 'sigtrygg', mood: 'sad' },
          caption: 'Sigtrygg turns his back on the cloak and walks away through the crowd. He does not say a word.' }
      ]),
      S('thorvald', 'He has yielded. The gods have judged. Bjarki Hrolf\'s-kin is the victor on the cloak.', 'neutral'),
      N('Bjarki struts once round the cloak with his arms raised. He spits on the oxhide beside your knee. You let him.'),
      S('bjarki', 'Remember this, Saxon. Every time you see me. Remember who knelt.', 'smile'),
      T('He was overcommitting. Three wild swings, and then the fourth. I saw the door. I saw it, and I didn\'t walk through.'),
      T('Kill him, and Hrolf has his blood-feud. Shame him, and Hrolf has his grudge. Let him win, and Hrolf has... nothing. A happy nephew. Nothing to hold against Sigtrygg\'s house.'),
      T('It was the right thing. It felt like swallowing a stone.'),
      X('footstep'),
      N('Eydis is suddenly in front of you, hauling you to your feet by the front of your mail.'),
      S('eydis', 'You let him win.', 'angry'),
      S('eydis', 'Don\'t lie to me, Ulfr, I\'ve watched you fight since we were children. *Why?*', 'angry'),
      IF({ flag: 'ch1_let_eydis_win' }, [
        S('eydis', 'Twice in one day. First the knives and now this. Is that who you are now? The man who *gives* things away?', 'angry')
      ]),
      C('Eydis is shaking with fury.', [
        { text: '“It wasn\'t worth starting a blood-feud with Hrolf.”',
          effects: { kin: 5 },
          then: [
            N('Eydis stares at you. Her jaw works. You watch her turn it over, the way she turns over everything: furious first, then thoughtful, then furious again that she had to think.'),
            S('eydis', '...Clever.', 'angry'),
            S('eydis', 'I hate it, but it\'s clever.', 'neutral'),
            S('eydis', 'Hrolf wanted a feud. You can see it on him. He\'s got nothing now. Just a nephew strutting round a cloak like a cockerel.', 'neutral'),
            S('eydis', 'Don\'t you *ever* do it again, though. Not in front of me. I nearly died of shame for you.', 'angry')
          ] },
        { text: '“He was better today.”',
          then: [
            S('eydis', 'Then train harder. You\'re embarrassing me.', 'angry'),
            N('She lets go of your mail so suddenly you stagger, and stalks away through the crowd with her three shields under one arm.'),
            T('She doesn\'t believe me. She\'s right not to.')
          ] }
      ]),
      N('Later, at the hall, the story is already spreading: Sigtrygg\'s Saxon knelt to Hrolf\'s nephew. Hrolf\'s men buy you ale, mockingly, and drink to your health. Sigtrygg\'s men don\'t meet your eye.'),
      E({ bond: { sigtrygg: -1 } }),
      G('ch1_fireside')
    ],

    /* ---------------------------------------------------------------- HONEST LOSS */
    ch1_after_loss: [
      B('holmgang_dawn', 'snow', 'drift'),
      A('crowd'),
      M('sorrow'),
      E({ hp: -15, quest: { id: 'ch1_holmgang', title: 'The Holmgang', status: 'done', text: 'Bjarki beat you on the cloak, fairly, at first blood. Hrolf\'s men cheered. Sigtrygg hauled you to your feet himself.' } }),
      CS([
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'shake', sfx: 'sword', fade: 'red',
          caption: 'You never see it coming. His axe-beard catches the rim of your shield and drags it down, and the blade comes over the top.' },
        { bg: 'holmgang_dawn', fx: 'snow', camera: 'static', sfx: 'heartbeat',
          caption: 'Then you are on your back on the oxhide, staring at a white sky, with blood running hot down your arm and into the frost.' },
        { closeup: { id: 'bjarki', mood: 'smile' }, who: 'bjarki', text: 'First blood! FIRST BLOOD! Did you see it? Did you all see it?', mood: 'smile', sfx: 'cheer' }
      ]),
      S('thorvald', 'First blood. The gods have judged. Bjarki Hrolf\'s-kin is the victor on the cloak.', 'neutral'),
      S('bjarki', 'Saxon blood. Look at it. Thin as whey.', 'smile'),
      N('He stands over you, grinning, his axe dripping. By the law, your life is his to take, give or sell. For a moment, looking up at him, you are not sure which he will choose.'),
      S('hrolf', 'Leave it, nephew. You\'ve won. Don\'t be greedy.', 'neutral'),
      N('Hrolf does not raise his voice. Bjarki steps back at once, still grinning.'),
      S('hrolf', 'The gods have spoken, Sigtrygg. They seem to know a Dane from a Saxon, even if some men don\'t.', 'smile'),
      N('Sigtrygg doesn\'t answer him. He ducks under the rope, crosses the cloak in three strides, and hauls you up himself by your good arm.'),
      S('sigtrygg', 'Up. Stand up. Every man who ever held a sword has been put on his back once. Stand up, so they see you stand.', 'neutral'),
      N('You stand. The meadow sways. Eydis is there on your other side, her shoulder under your arm, her face like thunder.'),
      S('eydis', 'He hooked you. That cheating little goat hooked your shield on the third swing, exactly like Father said he would, and you *watched it happen*.', 'angry'),
      C('Eydis is half-carrying you off the cloak.', [
        { text: '“He was better today. Next time he won\'t be.”',
          effects: { bond: { eydis: 1 } },
          then: [
            S('eydis', 'Next time I\'m going to train you so hard you\'ll forget your own name. Both of them.', 'neutral'),
            S('eydis', '...You fought well, you know. Until the end. You fought well. He just fought dirty.', 'sad')
          ] },
        { text: '“Say it. I shamed the house.”',
          then: [
            S('eydis', 'You lost a fight. That\'s not shame. Shame is running. Shame is kneeling. You did neither.', 'angry'),
            S('eydis', 'Anyone who says different can say it to me. I\'m in a mood to hit someone, and you\'re too bloody to enjoy it.', 'angry')
          ] }
      ]),
      T('First blood. Mine. On a cloak, in front of the whole Army, in front of Hrolf.'),
      T('Saxon blood, Bjarki said. Thin as whey. It looked just like his, on the frost.'),
      G('ch1_fireside')
    ],

    /* =================================================================== BY THE FIRE */
    ch1_fireside: [
      B('sigtrygg_hall_yule', 'embers', 'drift'),
      A('fire'),
      M('sorrow'),
      N('That night the hall is quiet. The Yule guests have gone back to Jorvik, or to their own steadings, or into the straw to sleep it off. Only the long-fire is still awake, burned low to a bed of red coals.'),
      N('Sigtrygg sits beside it on a low stool, alone, as he does most nights when the hall is asleep. He has a cup in his hands that he isn\'t drinking from.'),
      N('You sit down on the floor beside him with your back against the bench, the way you used to sit when you were twelve.'),
      IF({ flag: 'bjarki_dead' }, [
        S('sigtrygg', 'Hrolf\'s men are building a pyre on the river-bank. They\'ll burn him at moonrise. Three of his brothers will stand by it all night.', 'neutral'),
        S('sigtrygg', 'You\'ll not go near it. Not tonight. Not any night. Promise me.', 'neutral')
      ]),
      IF({ flag: 'bjarki_spared' }, [
        S('sigtrygg', 'Bjarki\'s been stitched. He\'ll keep the arm, Thorvald says. Bad luck for whoever he hits with it next.', 'smile')
      ]),
      IF({ flag: 'yielded_to_bjarki' }, [
        S('sigtrygg', 'I know what you did on the cloak today.', 'neutral'),
        S('sigtrygg', 'I\'ll not say I liked it. I\'ll say I understand it. That\'s harder for me, and you should know that.', 'sad')
      ]),
      IF({ all: [{ flag: 'lost_to_bjarki' }, { notFlag: 'yielded_to_bjarki' }] }, [
        S('sigtrygg', 'How\'s the arm?', 'neutral'),
        S('player', 'Thorvald says I\'ll keep it.'),
        S('sigtrygg', 'Thorvald says that about everything. He said it about Asgeir\'s leg.', 'smile')
      ]),
      N('He reaches down, without looking, and touches the hammer at your throat with one finger, as if to make sure it is still there.'),
      C('The fire ticks and settles. Sigtrygg is in a talking mood, for once.', [
        { text: '“Tell me about the hammer. Eleven shield-walls.”',
          effects: { bond: { sigtrygg: 1 } },
          then: [
            S('sigtrygg', 'Eleven? Ha. More like twenty. I stopped counting after Eydis was born; it seemed bad luck.', 'smile'),
            S('sigtrygg', 'My father wore it at the Danevirke, when the Franks came north. I wore it in Frisia, in Ireland, in Northumbria. Hrolf\'s father and I stood shoulder to shoulder with it in the wall at a place I won\'t name, and I was the only one of us who walked away.', 'neutral'),
            S('sigtrygg', 'It\'s seen a great deal. More than I\'d want you to see.', 'sad')
          ] },
        { text: '“Do you ever think about Haldwick?”',
          effects: { flag: 'ch1_asked_haldwick' },
          then: [
            N('Sigtrygg does not answer.'),
            N('He leans forward and takes up the poker and stirs the coals. Slowly. Carefully. Far more carefully than coals have ever needed stirring.'),
            N('A log collapses into sparks. He watches them go up into the dark of the roof until every one is out.'),
            S('sigtrygg', 'No.', 'neutral'),
            N('It is a long time before he says anything else. When he does, his voice is ordinary again, and he is talking about something different.'),
            T('He didn\'t look at me. Fifteen years, and that\'s the first question I\'ve ever asked him that he wouldn\'t look at me to answer.'),
            IF({ flag: 'pro_told_sigtrygg_gate' }, [
              T('*Children dream, Ulfr.* He said that too, when I told him about the gate. He wouldn\'t look at me then either.')
            ])
          ] },
        { text: '“Hrolf won\'t forget today.”',
          then: [
            S('sigtrygg', 'Hrolf forgets nothing. It\'s his great gift, and his curse. He remembers every slight from the cradle up.', 'neutral'),
            S('sigtrygg', 'But Hrolf needs ships in the spring, and I have three, and the best crews on the river. As long as he needs me, he\'ll smile at you.', 'neutral'),
            S('player', 'And when he doesn\'t need you?'),
            N('Sigtrygg drinks, finally. A long swallow.'),
            S('sigtrygg', 'Then we\'ll see which of us is the old wolf, and which is the old dog.', 'neutral')
          ] }
      ]),
      S('sigtrygg', 'The ice will be out of the river by the time the geese come north, if the winter breaks early. We sail then.', 'neutral'),
      S('sigtrygg', 'There\'s a monastery on the coast north of here. St. Cuthred\'s. Monks, and a church roof covered in lead, and a gold altar-cross that men say is as tall as a boy. Fat as a goose at Yule, and as well defended.', 'neutral'),
      IF({ flag: 'pro_saw_bishop' }, [
        T('*St. Cuthred\'s.* “In two winters you\'re to go to the brothers at St. Cuthred\'s to learn your letters.” The bishop said that, at the last feast in my father\'s hall. Fifteen years ago.'),
        T('I\'m going to St. Cuthred\'s after all. Just not the way anyone planned.')
      ], [
        T('St. Cuthred\'s. I\'ve heard the name before. Long ago. In English.')
      ]),
      S('sigtrygg', 'Hrolf has asked for my ships for it. I\'ve said yes. You\'ll steer the *Sea-Wolf*.', 'neutral'),
      C('Sigtrygg watches you sidelong.', [
        { text: '“I\'ll be ready.”',
          effects: { kin: 3, name: -1 },
          then: [
            S('sigtrygg', 'I know you will. You always are. That\'s what worries me.', 'smile')
          ] },
        { text: '“Monks don\'t fight back.”',
          effects: { name: 1 },
          then: [
            S('sigtrygg', 'No. That\'s why Hrolf likes them.', 'neutral'),
            N('He looks at you a long moment, as if trying to see something at the bottom of a well.'),
            S('sigtrygg', 'You don\'t have to like it, son. You only have to do it. Most of life is like that.', 'sad')
          ] }
      ]),
      N('He stands, and his knees crack like kindling, and he swears at them by Thor\'s goats. He rests one hand on your head, briefly, the way your father used to. The way he did once in a training yard. Then he takes it away.'),
      S('sigtrygg', 'Go to bed, Ulfr. Long winter yet.', 'smile'),
      N('He goes. You stay by the fire.'),
      G('ch1_end')
    ],

    /* =================================================================== CLOSE */
    ch1_end: [
      IF({ flag: 'bjarki_dead' }, [
        CS([
          { bg: 'steading_winter', fx: 'embers', camera: 'zoomOut', ambient: 'wind', music: 'tension', fade: 'black',
            caption: 'Down on the river-bank, a pyre burns against the frozen dark. Three men stand beside it, unmoving.' },
          { closeup: { id: 'bjarki_brother', mood: 'angry' },
            caption: 'Bjarki\'s brothers. They do not speak. They do not drink. They watch the hall on the rise above them, where one window still shows a light.' },
          { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' },
            caption: 'And behind them, a fourth figure in a bearskin, the firelight red in the scar across his eye.' },
          { closeup: { id: 'hrolf', mood: 'neutral' }, who: 'hrolf', text: 'Not yet. Not on Sigtrygg\'s land. Not while I need his ships.', mood: 'neutral' },
          { closeup: { id: 'hrolf', mood: 'smile' }, who: 'hrolf', text: 'There\'s a long summer coming. Long summers are full of accidents.', mood: 'smile' }
        ])
      ], [
        IF({ flag: 'bjarki_spared' }, [
          CS([
            { bg: 'steading_winter', fx: 'snow', camera: 'zoomOut', ambient: 'wind', music: 'tension', fade: 'black',
              caption: 'At the edge of the steading, by the frozen ford, Hrolf\'s crew saddle their horses for the ride back to Jorvik.' },
            { closeup: { id: 'bjarki', mood: 'hurt' },
              caption: 'Bjarki sits his horse badly, one arm strapped across his chest, staring back at the hall.' },
            { closeup: { id: 'bjarki', mood: 'angry' }, who: 'bjarki', text: 'He made me *nothing*, Uncle. In front of everyone. I want him dead.', mood: 'angry' },
            { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' }, who: 'hrolf', text: 'Wanting is for children. Waiting is for men. Learn the difference, or I\'ll let him finish the job next time.', mood: 'neutral' },
            { closeup: { id: 'hrolf', mood: 'smile' },
              caption: 'Hrolf looks up at the one lit window of Sigtrygg\'s hall for a long moment. Then he turns his horse, and rides into the snow.' }
          ])
        ], [
          CS([
            { bg: 'steading_winter', fx: 'snow', camera: 'zoomOut', ambient: 'wind', music: 'tension', fade: 'black',
              caption: 'At the edge of the steading, Hrolf\'s crew ride out for Jorvik, singing. Bjarki rides at their head with a stolen Yule-wreath on his helmet.' },
            { closeup: { id: 'bjarki', mood: 'smile' }, who: 'bjarki', text: 'Did you see his face, Uncle? Did you see it? The Saxon on his knees!', mood: 'smile' },
            { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' }, who: 'hrolf', text: 'I saw. I saw more than you did, nephew.', mood: 'neutral' },
            { closeup: { id: 'hrolf', mood: 'neutral' },
              caption: 'Hrolf looks back once at Sigtrygg\'s hall. He is not smiling.' }
          ])
        ])
      ]),
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', ambient: 'wind', music: 'title',
          caption: 'Snow falls on Sigtrygg\'s steading through the long dark of midwinter.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'panLeft',
          caption: 'There are nine nights until the blot in Thorvald\'s grove. The ice is thick on the river. The ships sleep under their turf.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, fade: 'out',
          caption: 'And Ulfr Sigtryggsson, who was once Aldric of Haldwick, waits for the spring with a Saxon scar in one hand and a Danish hammer at his throat.' }
      ]),
      E({ quest: { id: 'ch1_yule', title: 'Yule at Sigtrygg\u2019s Hall', status: 'done', text: 'Sigtrygg named you his son before the whole hall and gave you his father\'s Thor\'s hammer. Bjarki called you a Saxon dog, and the holmgang followed. In the spring, the ships sail for St. Cuthred\'s.' } }),
      T('Winter at the steading. Time to put my house in order before the ice breaks.'),
      G('hub_winter')
    ]
  });

  Game.registerChapter({ id: 'ch1', act: 'Act I: The Wolf', number: 1, title: 'Ulfr Sigtryggsson', start: 'ch1_start' });
})();
