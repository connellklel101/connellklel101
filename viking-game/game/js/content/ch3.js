/* The Wolf of Two Bloods: CHAPTER 3 "The Old Man in Chains"
 * Spring 883, Sigtrygg's steading near Jorvik, the days after the raid on St. Cuthred's.
 * The ships come home, the captives go to the pen, and an old man recognizes a scar.
 * Free him, buy him, or leave him to the Frisian slavers.
 * Scenes: ch3_*  ·  Ends with goto 'hub_spring'.
 * Content only: this file registers scenes and the chapter, nothing else runs at load.
 * Canonical flags set here: met_cenwulf, knows_leofrun_alive, cenwulf_freed / cenwulf_bought / cenwulf_sold.
 * New flags used here (all prefixed ch3_):
 *   ch3_wynstan_collared, ch3_wynstan_no_collar          the monk at the steading (thrall path)
 *   ch3_fed_girl                                          gave bread to the miller's daughter in the pen
 *   ch3_asked_monastery, ch3_asked_leofrun, ch3_asked_men, ch3_asked_search, ch3_asked_postern,
 *   ch3_asked_hwita, ch3_told_ring                        questions to Cenwulf in the pen
 *   ch3_told_wynstan, ch3_wynstan_three_things            the night talk with Wynstan
 *   ch3_told_eydis                                        told Eydis about Cenwulf
 *   ch3_mail_off, ch3_mail_on                             armour for the rescue
 *   ch3_bluffed_geir                                      talked past the watchman (partial)
 *   ch3_caught_by_sigtrygg                                Sigtrygg found you at the treeline
 *   ch3_gave_seax, ch3_gave_silver, ch3_gave_cloak        parting gift to Cenwulf
 *   ch3_hammer_traded, ch3_owes_sigtrygg                  how you paid for Cenwulf without silver
 *   ch3_left_cenwulf_watched                              watched the Frisian ship take him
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
  var KOLBEINN = 'Kolbeinn';
  var GEIR = 'Geir the Watchman';
  var FOLKMAR = 'Folkmar the Frisian';
  var PRICE = 15;

  function questPostern(status, text) {
    return { id: 'ch3_postern', title: 'The Postern Gate', status: status, text: text };
  }
  var POSTERN_TEXT = 'Cenwulf swears the postern at Haldwick was barred from the inside at dusk, and opened from the inside that night. Someone within the walls let the Danes in. Three days after Eadwulf was buried, Osric sat in his chair. Who opened the gate?';

  Game.registerScenes({

    /* =================================================================== OPENING */
    ch3_start: [
      { t: 'chapter', act: 'Act I: The Wolf', title: 'The Old Man in Chains', subtitle: 'The sharp end',
        place: 'Sigtrygg\u2019s steading, near Jorvik', year: '883' },
      E({ playerName: 'Ulfr', playerAge: 'adult' }),
      M('title'),
      A('wind'),
      CS([
        { bg: 'steading_spring', fx: 'fog', camera: 'drift', fade: 'in',
          caption: 'Morning mist on the river. Somewhere in it, a horn: one long note, then two short. Sigtrygg\u2019s ships are coming home.' },
        { bg: 'longship_sea_day', fx: 'fog', camera: 'panRight', sfx: 'horn',
          caption: 'The *Grey Mare* first, then the *Sea-Wolf*, then the *Hound*, low in the water with lead and wine and the plunder of St. Cuthred\u2019s.' },
        { bg: 'steading_spring', camera: 'zoomIn', sfx: 'cheer', ambient: 'crowd',
          caption: 'The whole steading comes down to the landing to meet them: wives, children, thralls, dogs, old men on sticks. The first green of the year is on the fields. The lambs are out.' },
        { bg: 'steading_spring', camera: 'panLeft', sfx: 'chain',
          caption: 'Then the captives come ashore. A long roped line of them, blinking at the green hills of a country that looks like their own and is not.' },
        { closeup: { id: 'thrall', mood: 'sad' },
          caption: 'Village women from the coast. Two boys from the mill. Young monks with their tonsures already growing out. The children on the landing stop cheering, and stare.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' },
          caption: 'Sigtrygg stands at the end of the landing with a set of bronze scales and a tally-stick, and counts them as they pass. He does not look at their faces. He never has.' },
        { closeup: { id: 'cenwulf_old', mood: 'sad' },
          caption: 'The last in the line is an old man in a lay-brother\u2019s grey tunic, with dried blood in his beard and an iron collar new around his neck. He stumbles on the plank. Nobody helps him up.' },
        { bg: 'steading_spring', camera: 'zoomOut',
          caption: 'They are herded up the slope to the thrall pen behind the byre: a palisade of split oak, a gate with a chain, a roof of turf over one end for when it rains.' },
        { bg: 'steading_spring', fx: 'fog', camera: 'drift', fade: 'out',
          caption: 'Two days from now, on the spring tide, a Frisian slave-ship is due up the river. Whatever is in that pen when it comes will go with it.' }
      ]),
      G('ch3_homecoming')
    ],

    /* =================================================================== HOMECOMING */
    ch3_homecoming: [
      B('steading_spring', 'none', 'drift'),
      A('crowd'),
      M('title'),
      N('Home. The longhall on its rise above the river, smoke curling from the roof-hole. The byre, the smithy, the bath-house, the barns. The training yard where you learned to bleed. The fields going green. The same as every spring of your life.'),
      N('It looks smaller than when you left. It always does, after a raid.'),
      IF({ flag: 'wynstan_joined' }, [
        IF({ flag: 'monks_freed' }, [
          N('Wynstan comes ashore behind you without being told, holding the hem of his habit out of the mud with the air of a bishop arriving at a slightly disappointing cathedral. Nobody has tied him. Nobody quite knows what to do with him.'),
          S('wynstan', 'So this is the den of the wolves. It\u2019s very... *agricultural*. I imagined more skulls.', 'neutral', ENG),
          S('player', 'The skulls are in the hall. We keep them for feast days.', 'smile', ENG),
          S('wynstan', 'You\u2019re joking. You\u2019re joking? Saxon, tell me you\u2019re joking.', 'shock', ENG),
          N('Sigtrygg, passing, gives the free monk a long look, and gives you a longer one.'),
          S('sigtrygg', 'The monk who stayed. He sleeps in the byre loft. He eats with the free men. If he steals, he\u2019s yours to hang. If he preaches, he\u2019s Thorvald\u2019s.', 'neutral', NOR),
          S('wynstan', 'What did he say? He looked at me like I was a horse with an unusual number of legs.', 'neutral', ENG),
          S('player', 'He said welcome.', 'smile', ENG),
          S('wynstan', 'Liar. But thank you.', 'smile', ENG)
        ]),
        IF({ flag: 'wynstan_thrall' }, [
          N('Wynstan comes ashore on the end of your rope. Old Asgeir limps over with an iron collar in one hand and a hammer in the other, the way he would for any new thrall on the steading.'),
          AS('dane_warrior', ASGEIR, 'Your monk, Saxon. He\u2019ll want a ring round his neck like the rest, or the next man who finds him wandering will take him for a runaway.', 'neutral', NOR),
          S('wynstan', 'Is that what I think it is? It is, isn\u2019t it. It\u2019s jewellery. Danish jewellery.', 'neutral', ENG),
          C('Asgeir holds out the iron collar.', [
            { text: '“Put it on him. It\u2019s the custom. It\u2019ll keep him safe.”',
              effects: { army: 2, trust: { wynstan: -1 }, flag: 'ch3_wynstan_collared' },
              then: [
                N('You hold the monk\u2019s shoulder while Asgeir closes the collar round his neck and taps the rivet flat with three neat blows. Wynstan does not flinch. He looks straight ahead, at the river, at nothing.'),
                S('wynstan', 'Well. Now I match the others. I always did want to fit in.', 'neutral', ENG),
                T('It\u2019s the custom. A thrall without a collar gets beaten for a runaway or stolen by the first man who finds him. It\u2019s the custom. I keep saying that. It doesn\u2019t get any lighter.')
              ] },
            { text: '“No collar. He\u2019s mine. Everybody on this steading knows whose he is.”',
              effects: { trust: { wynstan: 1 }, kin: -2, flag: 'ch3_wynstan_no_collar' },
              then: [
                AS('dane_warrior', ASGEIR, 'No collar? On a thrall? Your father won\u2019t like it.', 'shock', NOR),
                S('player', 'Then my father can come and tell me so himself.', 'neutral', NOR),
                N('Asgeir shrugs, and spits, and limps away with the collar. Wynstan watches him go.'),
                S('wynstan', 'I gather I\u2019ve been spared a necklace. Is that a mark of great favour among Danes? Are we engaged?', 'smile', ENG)
              ] }
          ])
        ]),
        IF({ flag: 'monastery_burned' }, [
          N('Wynstan comes ashore on the end of your rope. He walks where he is led and stands where he is put. He has not spoken since the beach. He will not look at you.'),
          N('Asgeir closes a thrall\u2019s collar round his neck with three neat blows of a hammer. The monk does not flinch. He looks past the hammer, past Asgeir, past you, at the river.'),
          T('I could say something. I don\u2019t know what. *I\u2019m sorry I burned your home* is not a sentence a man can say with a rope in his hand.')
        ])
      ]),
      N('Eydis is already in the middle of a crowd of children, telling them the story of the landing. In her version, she killed nine Saxons, one of them with a bucket.'),
      IF({ flag: 'ch2_eydis_covered' }, [
        S('eydis', 'And then Hrolf said, \u201cWhere are my monks?\u201d, and I said, \u201cThey ran like hares!\u201d, and he believed me, because I am a *very* good liar!', 'smile', NOR),
        N('She catches your eye over the children\u2019s heads and winks.')
      ]),
      N('At the landing, Sigtrygg is still weighing silver. Kolbeinn is standing beside him trying to look as if he has been on a hundred raids.'),
      IF({ flag: 'ch2_child_taken' }, [
        N('His two captives sit at the end of the line: the fat monk from the path, and the miller\u2019s little daughter, who has her face pressed into the monk\u2019s habit and will not let go of it.'),
        AS('dane_warrior', KOLBEINN, 'Steersman! The Frisian will give me a whole cow\u2019s worth for the girl, Asgeir says. A *cow*!', 'smile', NOR),
        T('A whole cow. He\u2019s fifteen. I was proud of a cow too, once.')
      ]),
      S('sigtrygg', 'Ulfr. Come here.', 'neutral', NOR),
      N('He hands you the tally-stick: a square rod of ash, freshly notched. One notch for every head in the pen.'),
      S('sigtrygg', 'Folkmar the Frisian comes on the spring tide, the day after tomorrow. He\u2019ll take the lot. He\u2019ll also try to tell me there were fewer than there were. He always does.', 'neutral', NOR),
      S('sigtrygg', 'Go down to the pen tonight, when they\u2019re settled, and count them again. Write it on the stick. I want two counts that agree, and I want them in your hand, not Asgeir\u2019s. Asgeir counts like a drunk goat.', 'smile', NOR),
      AS('dane_warrior', ASGEIR, 'I heard that, Jarl.', 'angry', NOR),
      S('sigtrygg', 'You were meant to.', 'smile', NOR),
      C('Sigtrygg holds out the tally-stick.', [
        { text: '“I\u2019ll count them.”',
          effects: { kin: 2 },
          then: [
            S('sigtrygg', 'Good. Then come and eat. There\u2019s lamb. Real lamb, not salt cod. I\u2019ve been dreaming about it for three days.', 'smile', NOR)
          ] },
        { text: '“Why me?”',
          then: [
            S('sigtrygg', 'Because you can count. Because you don\u2019t drink on watch. Because you speak their tongue, and if one of them is sick or dying I\u2019d rather know it before Folkmar does, so I can knock it off the price.', 'neutral', NOR),
            S('sigtrygg', 'And because you\u2019ll be awake anyway. You always are, after a raid.', 'neutral', NOR),
            T('He notices everything. He always has. Except the things he decides not to.')
          ] },
        { text: '“I\u2019ve had enough of captives for one spring.”',
          effects: { name: 1, kin: -2 },
          then: [
            N('Sigtrygg looks at you. Not angry. Weighing.'),
            S('sigtrygg', 'So have I, most springs. Count them anyway. A thing doesn\u2019t get lighter for not looking at it.', 'neutral', NOR),
            T('That\u2019s the most Christian thing I\u2019ve ever heard him say. I\u2019m not going to tell him.')
          ] }
      ]),
      G('ch3_evening')
    ],

    ch3_evening: [
      B('sigtrygg_hall_yule', 'embers', 'drift'),
      A('fire'),
      M('feast'),
      N('That evening the hall is loud with homecoming. Lamb on the spit. The brothers\u2019 wine in every cup, and very little of it left by moonrise. Hallbjorn the skald has made a verse about St. Cuthred\u2019s already, and it is not a good verse, and nobody cares.'),
      IF({ flag: 'monastery_burned' }, [
        AS('dane_warrior', 'Hallbjorn the Skald', '*Ulfr the fire-bringer, Sigtrygg\u2019s grey wolf-son, fed the Christ-house to the flame, red wolf, red sky, red morning...*', 'smile', NOR),
        N('The hall roars and pounds the boards. Men you hardly know slap you on the back. Somebody puts a cup in your hand. You drink it. It tastes of nothing.')
      ]),
      IF({ flag: 'monks_freed' }, [
        AS('dane_warrior', 'Hallbjorn the Skald', '*Eleven old crows flew out of the Christ-house, and the wolf watched them go, for the wolf was not hungry...*', 'smile', NOR),
        N('There is laughter, some of it friendly. Some of it is from the men who rowed for a thin share. Asgeir glares the worst of them into silence.')
      ]),
      IF({ flag: 'wynstan_thrall' }, [
        AS('dane_warrior', 'Hallbjorn the Skald', '*...and the wolf-son took a Christ-man on a rope, to lead him to the gold, as a hound leads to the hare...*', 'smile', NOR),
        N('Laughter, and a few men crane round to look at the monk. You hope very much that nobody translates it.')
      ]),
      N('Thorvald the godi sits at Sigtrygg\u2019s left hand in his antlered hood, eating nothing, watching everything. When you pass, he turns his white old head and looks at you for longer than you like.'),
      E({ codex: 'thorvald' }),
      S('thorvald', 'You smell of their church, Ulfr. Beeswax and old stone. It\u2019s on you like a fog.', 'neutral', NOR),
      IF({ flag: 'sq_odin_done' }, [
        S('thorvald', 'Odin had his due at midwinter. He remembers who gave it, and how. He\u2019ll be watching you this spring.', 'neutral', NOR)
      ]),
      IF({ flag: 'horse_sacrificed' }, [
        S('thorvald', 'You gave the god your own horse at the blot. That was well done. The god is not ungrateful. He is also not finished.', 'neutral', NOR)
      ]),
      C('Thorvald waits, his rune-staff across his knees.', [
        { text: '“It\u2019ll wash out.”',
          effects: { name: -1 },
          then: [
            S('thorvald', 'Some things do. Some don\u2019t. A dyer will tell you: it depends what the cloth was before.', 'neutral', NOR)
          ] },
        { text: '“Maybe I like the smell.”',
          effects: { name: 1, army: -2 },
          then: [
            N('Thorvald smiles. It is not a comfortable thing to see on that face.'),
            S('thorvald', 'Two wolves fight in every man, they say in the south. I never believed it. One wolf usually eats the other before the man is ten.', 'neutral', NOR),
            S('thorvald', 'You are the first I have seen where they are still circling.', 'neutral', NOR)
          ] },
        { text: '(Walk on without a word.)',
          then: [
            N('You walk on. You can feel his eyes between your shoulder-blades all the way down the hall.')
          ] }
      ]),
      N('You eat. You drink a little. When the singing is at its loudest, and Sigtrygg is deep in an argument with Asgeir about a horse that died eleven years ago, you take the tally-stick and a lantern and slip out into the dark.'),
      G('ch3_pen')
    ],

    /* =================================================================== THE PEN (SCENE 4) */
    ch3_pen: [
      M('none'),
      A('night'),
      CS([
        { bg: 'slave_pen_night', fx: 'fog', camera: 'zoomIn', fade: 'black', sfx: 'footstep',
          caption: 'Night. The thrall pen behind the byre. Split-oak stakes black against a sky full of cold stars. The ground inside is trampled mud and old straw.' },
        { bg: 'slave_pen_night', fx: 'fog', camera: 'panRight', sfx: 'chain',
          caption: 'Thirty-odd people in a space built for twenty. They sleep sitting up, in heaps, for the warmth. A baby is coughing somewhere under the turf roof.' },
        { bg: 'slave_pen_night', fx: 'fog', camera: 'drift',
          caption: 'Ulfr walks the outside of the palisade with the lantern held high and the tally-stick in his other hand, counting heads through the gaps between the stakes.' }
      ]),
      B('slave_pen_night', 'fog', 'drift'),
      N('*One. Two. Three.* A notch with your knife for every head. *Seven. Eight.* Some of them look up into the lantern-light. Most do not. *Twelve.*'),
      IF({ flag: 'ch2_child_taken' }, [
        N('Near the gate, the miller\u2019s little daughter is curled up in Brother Eanbald\u2019s lap, asleep at last, her thumb in her mouth. The fat monk is awake. He is holding her as if the whole world might come through the stakes and try to take her.'),
        C('You have half a loaf in your pouch from the feast.', [
          { text: 'Pass the bread through the stakes.',
            effects: { folk: 3, flag: 'ch3_fed_girl' },
            then: [
              N('You crouch and push the bread through the gap between two stakes. The monk stares at it. Then at you. He recognizes you, you think: the Dane who did not stop it, on the path.'),
              N('He takes the bread without a word, and breaks it in two, and puts the bigger half in the sleeping girl\u2019s hand, where she will find it when she wakes.')
            ] },
          { text: 'Keep counting.',
            then: [
              N('*Thirteen. Fourteen.* You count her. You count him. You keep walking.')
            ] }
        ])
      ]),
      N('*Twenty-one. Twenty-two.* At the far corner of the pen, where the stakes meet the byre wall, an old man is sitting alone with his back against the timber. He is awake. His eyes catch the lantern and hold it.'),
      N('The lay-brother from the gate-field. The one with the hay-fork. Asgeir\u2019s old man, who fought like a hearth-man. His scalp-cut has been badly bound with a strip of his own tunic. There is an iron collar on his neck.'),
      N('You lift the lantern to make the notch. The light falls on your left hand, the hand with the knife, on the long white scar across the palm.'),
      N('The old man is not looking at your face any more. He is staring at your hand.'),
      CS([
        { closeup: { id: 'cenwulf_old', mood: 'shock', detail: 'eyes' }, sfx: 'heartbeat',
          caption: 'Something moves in the old man\u2019s face. Something very old, coming up from a very long way down.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, sfx: 'heartbeat',
          caption: 'The scar. White in the lantern-light. A straight line across the palm, as though someone had opened the hand like a letter.' }
      ]),
      E({ codex: 'cenwulf_old' }),
      S('cenwulf_old', 'Where did you get that scar, Dane?', 'neutral', ENG),
      N('His voice is hoarse, as if he has not used it in days. He speaks English. You answer in English, before you can stop yourself. Before you even know you are doing it.'),
      S('player', 'A sword.', 'neutral', ENG),
      S('cenwulf_old', 'Whose sword?', 'neutral', ENG),
      N('You stop.'),
      N('The old man leans forward into the lantern-light, slowly, as if every inch costs him something. And when he speaks again, his voice is cracking down the middle like old wood.'),
      S('cenwulf_old', '\u201cThe sharp end belongs to the other fellow.\u201d', 'sad', ENG),
      M('sorrow'),
      CS([
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: 'Smoke and torchlight. Rushes on the floor. A quiet corner by the doors of a great hall.' },
        { bg: 'haldwick_hall_feast', fx: 'embers', camera: 'zoomIn',
          caption: 'A boy of eight lunges for a sword in a red leather scabbard. Not the hilt: the blade.' },
        { closeup: { id: 'aldric_child', mood: 'hurt', detail: 'scar' }, sfx: 'sword', fade: 'red',
          caption: 'The edge opens his palm like a letter. For a moment there is no pain at all.' },
        { bg: 'memory_flash', camera: 'drift',
          caption: 'A grey-streaked shield-man on his knees in the rushes, tearing a strip from his own sleeve with his teeth. Binding the hand, tight and quick.' },
        { closeup: { id: 'cenwulf', mood: 'smile' }, who: 'cenwulf', mood: 'smile', lang: 'english',
          text: 'First lesson of the sword, and the only one that matters: the sharp end belongs to the other fellow.' },
        { closeup: { id: 'cenwulf', mood: 'smile' }, who: 'cenwulf', mood: 'smile', lang: 'english',
          text: 'You\u2019ll carry that mark all your life. Every time you see it, think of old Cenwulf telling you so.' },
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: 'A gap-toothed grin. A laugh like a barrel rolling. Fifteen years gone.' },
        { closeup: { id: 'cenwulf_old', mood: 'sad' }, fade: 'white',
          caption: 'The same eyes. The same grin, with fewer teeth. The beard gone grey and long, the face gone to bone. The same man.' }
      ]),
      B('slave_pen_night', 'fog', 'zoomIn'),
      N('A long silence. The baby under the turf roof has stopped coughing. Somewhere up at the hall, Hallbjorn is singing again.'),
      S('player', '...Cenwulf.', 'shock', ENG),
      N('The old man\u2019s face breaks. Tears run down into his beard, and he does not wipe them, and he does not look away.'),
      S('cenwulf_old', 'Aldric. Christ have mercy. *Aldric.*', 'sad', ENG),
      S('cenwulf_old', 'They told us you burned with the hall. I dug through the ash for three days looking for your bones.', 'sad', ENG),
      E({ name: 1, flag: 'met_cenwulf', trust: { cenwulf: 1 } }),
      T('Aldric. Nobody has called me that in fifteen years. Nobody alive. I thought nobody alive even knew it.'),
      T('I didn\u2019t know I was still waiting for someone to say it.'),
      IF({ flag: 'ch2_saved_old_man' }, [
        S('cenwulf_old', 'It was you. On the field. Some Dane shouted to take me alive, and I thought: there\u2019s God having His joke at the end. Saved by a heathen\u2019s greed.', 'sad', ENG),
        S('cenwulf_old', 'It was you. It wasn\u2019t greed at all, was it. You knew me. Some part of you knew me.', 'sad', ENG),
        T('*He stood like someone I knew.* I thought it was a ghost. It was.')
      ]),
      S('player', 'You were there that night. Tell me what happened.', 'neutral', ENG),
      S('cenwulf_old', 'We were betrayed, boy.', 'angry', ENG),
      S('cenwulf_old', 'The postern was barred from the inside. I checked it myself at dusk. Someone opened it. Someone inside the walls.', 'angry', ENG),
      S('cenwulf_old', 'And three days after we buried your father, your uncle Osric was sitting in his chair.', 'angry', ENG),
      S('player', 'Osric...', 'shock', ENG),
      CS([
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: 'The feast. A handsome man at Father\u2019s right hand, with a neat beard and a rich green robe, who smiled at every guest and remembered every name.' },
        { closeup: { id: 'osric', mood: 'smile', detail: 'ring' },
          caption: 'A silver ring on his cup-hand, worked into the shape of a boar\u2019s head. It catches the torchlight.' },
        { bg: 'haldwick_yard_night', fx: 'fog', camera: 'zoomIn', fade: 'black',
          caption: 'And later: moonlight on the postern. A hooded man\u2019s hand on the bar. A glint of silver.' }
      ]),
      B('slave_pen_night', 'fog', 'zoomIn'),
      S('cenwulf_old', 'He took your sister in. Raised her like his own.', 'neutral', ENG),
      N('The words go into you like a knife between ribs. You do not feel them at first. Then you do.'),
      S('player', 'Leofrun? Leofrun is *alive?*', 'shock', ENG),
      S('cenwulf_old', 'She was, the last I heard. Fair and tall and nineteen this year, and sitting at the high table of Haldwick in a silk gown.', 'neutral', ENG),
      S('cenwulf_old', 'He always was good at looking like a good man, your uncle.', 'angry', ENG),
      E({ flag: 'knows_leofrun_alive', bond: { leofrun: 1 } }),
      CS([
        { bg: 'memory_flash', fade: 'white',
          caption: 'A little girl with fair braids under the high table, feeding a white dog the bishop\u2019s fish.' },
        { closeup: { id: 'leofrun_child', mood: 'smile' }, who: 'leofrun_child', mood: 'smile', lang: 'english',
          text: 'Aldric! Hwita stole a whole fish off the bishop\u2019s plate!' },
        { bg: 'haldwick_exterior_burning', fx: 'embers', camera: 'zoomOut', fade: 'black', sfx: 'scream',
          caption: 'And the last thing: a burning hall falling away behind a Danish shoulder, and somewhere in the noise, a little girl crying.' }
      ]),
      B('slave_pen_night', 'fog', 'drift'),
      IF({ flag: 'pro_promised_leofrun' }, [
        T('*I\u2019ll find her.* I promised her that. I promised her a hundred things that night. I thought for fifteen years that every one of them burned.')
      ], [
        T('Fifteen years I\u2019ve thought she burned. Fifteen years I haven\u2019t let myself think about her at all. She was four.')
      ]),
      T('She\u2019s nineteen. She\u2019s alive. She\u2019s sitting at my father\u2019s table, at the right hand of the man in my father\u2019s chair.'),
      E({ quest: questPostern('active', POSTERN_TEXT) }),
      G('ch3_cenwulf_talk')
    ],

    /* Repeating question menu with Cenwulf. Each question hides itself once asked. */
    ch3_cenwulf_talk: [
      B('slave_pen_night', 'fog', 'drift'),
      C('Cenwulf grips the stakes between you with both hands. There is so much to ask.', [
        { text: '“How did you end up at St. Cuthred\u2019s?”',
          if: { notFlag: 'ch3_asked_monastery' },
          effects: { flag: 'ch3_asked_monastery' },
          then: [
            S('cenwulf_old', 'Osric turned us out. All your father\u2019s hearth-men. Within the month. Said he\u2019d no need of old dogs that bit.', 'angry', ENG),
            S('cenwulf_old', 'Some of the lads went south, to Mercia, to sell their spears. Some went home to their fathers\u2019 farms. Some just went to the alehouse and never came out.', 'sad', ENG),
            S('cenwulf_old', 'Me, I swore an oath to your father on his own sword, and I couldn\u2019t swear it again to any other man. So I gave myself to God instead. He\u2019s a poor paymaster, but He doesn\u2019t give orders like Osric.', 'neutral', ENG),
            S('cenwulf_old', 'Fifteen years I kept the gate at St. Cuthred\u2019s. Cut wood. Mended walls. Taught the novices to hold a stick so they didn\u2019t poke their own eyes out. And every Winterfylleth, a mass for your father. And for you.', 'sad', ENG),
            IF({ flag: 'wynstan_joined' }, [
              S('player', 'Brother Wynstan. Do you know him?', 'neutral', ENG),
              S('cenwulf_old', 'The clever one with the mouth? He\u2019s here? Ha! He was the worst novice I ever taught. Couldn\u2019t hold a stick to save his life. Could argue the hind leg off a donkey and make the donkey thank him for it.', 'smile', ENG)
            ]),
            IF({ flag: 'monastery_burned' }, [
              S('cenwulf_old', 'I saw the smoke from the ship. I saw it all the way down the coast. Fifteen years, that place was my home.', 'sad', ENG),
              N('He does not ask who set the fire. He does not have to. You find you cannot look at him.')
            ])
          ] },
        { text: '“Tell me about Leofrun.”',
          if: { notFlag: 'ch3_asked_leofrun' },
          effects: { flag: 'ch3_asked_leofrun', bond: { leofrun: 1 } },
          then: [
            S('cenwulf_old', 'I saw her once. Easter, four years gone. Osric brought his household to the minster at Jorvik... the Christian one, the old one, before your Danes turned half of it into a cattle-market.', 'neutral', ENG),
            S('cenwulf_old', 'Tall. Fair. She walked behind him in green silk with her head up. Laughing at something. She laughs like your mother did, with her whole face.', 'smile', ENG),
            S('player', 'Does she remember? Me? That night?', 'sad', ENG),
            S('cenwulf_old', 'I don\u2019t know, lad. I was a lay-brother in a grey sack at the back of the crowd. I couldn\u2019t get within a spear\u2019s length. And Osric\u2019s men know my face.', 'sad', ENG),
            S('cenwulf_old', 'He shows her off like a jewel. His ward. His dear dead brother\u2019s child. Everyone says how good he\u2019s been to her. Everyone.', 'angry', ENG),
            T('*Everyone says how good he\u2019s been to her.* My uncle gave me a silver penny at the feast and told me to grow tall. Everyone said how good he was to me, too.')
          ] },
        { text: '“The others. Father\u2019s men. Are any of them still alive?”',
          if: { notFlag: 'ch3_asked_men' },
          effects: { flag: 'ch3_asked_men' },
          then: [
            S('cenwulf_old', 'Some. A dozen, maybe. Scattered like seed.', 'neutral', ENG),
            S('cenwulf_old', 'Wulfgar the Ox went to Mercia; last I heard he was a thegn\u2019s shield-man at Tamworth, getting fat. Ecca and Ebba, the twins, have a farm on the Tees. Old Beorhtel keeps the ferry at the Wear-mouth.', 'neutral', ENG),
            S('cenwulf_old', 'Every Winterfylleth, wherever they are, they pour out a cup for Eadwulf. I know because they send word to me, one way or another. A man doesn\u2019t forget the lord who fed him.', 'sad', ENG),
            S('cenwulf_old', 'And if they knew Eadwulf\u2019s son was alive...', 'neutral', ENG),
            N('He does not finish. He does not need to. You can see it in his face: something that has been dead for fifteen years, sitting up in its grave.'),
            T('A dozen old men with old spears, scattered across three kingdoms. It\u2019s nothing. It\u2019s not an army. It\u2019s not even a crew.'),
            T('It\u2019s more than I had this morning.')
          ] },
        { text: '“Did anyone come looking for me?”',
          if: { notFlag: 'ch3_asked_search' },
          effects: { flag: 'ch3_asked_search' },
          then: [
            S('cenwulf_old', 'I did. God forgive me, I did, for three days, in the ash. Every little bone I found, I thought it was you. Most of them were dogs.', 'sad', ENG),
            S('cenwulf_old', 'Then Osric came. He stood in the ruins of the hall with his hand on my shoulder and wept like a woman. *The Danes don\u2019t take boys,* he said. *They took him to the fire. Let him rest.* So I let you rest.', 'sad', ENG),
            S('cenwulf_old', 'He paid for a mass for you. A big one, with the bishop. Gold candles. I stood at the back and sang.', 'angry', ENG),
            T('He wept. Of course he wept. He always was good at looking like a good man.'),
            T('*Our friend paid for the whole litter.* And then he paid for the mass.')
          ] },
        { text: '“Who opened the postern, Cenwulf?”',
          if: { notFlag: 'ch3_asked_postern' },
          effects: { flag: 'ch3_asked_postern' },
          then: [
            S('cenwulf_old', 'If I knew that, I\u2019d have killed him, or died in the trying. I\u2019ve had fifteen years to think on it, and I know only this.', 'angry', ENG),
            S('cenwulf_old', 'The bar was sound at dusk. I tested it with both hands. In the morning I found it lying in the yard, *inside* the wall, set down neat against the stones. Not broken. Not hacked. Lifted out of its brackets by a man with all the time in the world.', 'angry', ENG),
            S('cenwulf_old', 'And young Wilfrith, who had the seaward wall-walk that night, we found with his throat cut from behind. He never drew. He let someone walk right up to him in the dark. Someone he knew. Someone he\u2019d no reason to fear.', 'angry', ENG),
            S('cenwulf_old', 'A man of the hall, Aldric. Not a thrall, not a stranger. A man who knew where every guard would be standing.', 'neutral', ENG),
            IF({ flag: 'met_cenwulf' }, [
              C('You saw a man at the postern that night. A hooded man. A silver ring.', [
                { text: 'Tell him about the hooded man and the ring.',
                  effects: { flag: 'ch3_told_ring' },
                  then: [
                    S('player', 'I saw him, Cenwulf. I was in the yard looking for Hwita. A man in a hood lifted the bar. I never saw his face. I saw his hand. A silver ring, shaped like a boar\u2019s head.', 'angry', ENG),
                    N('Cenwulf goes absolutely still. In the lantern-light, his face is the colour of tallow.'),
                    S('cenwulf_old', 'A boar\u2019s head.', 'shock', ENG),
                    S('cenwulf_old', 'God help me.', 'shock', ENG),
                    N('He closes his eyes for a long moment. When he opens them, he has put something away behind them, carefully, the way a man sheathes a blade he is not ready to use.'),
                    S('cenwulf_old', 'I\u2019ll not put a name to a ring, boy. Not in the dark. Not without proof. I\u2019ve seen men hanged on less, and some of them were innocent.', 'neutral', ENG),
                    S('cenwulf_old', 'But you know what you saw. And I know what I knew. And if ever the two of those meet in daylight, in front of a king... *then* we\u2019ll say his name.', 'angry', ENG),
                    T('He knows. Or he thinks he does. The same as me. A ring on a cup-hand at the feast. A ring on a gate-bar in the moonlight. A man who wept in the ashes.'),
                    T('Not proof. Not yet. But I\u2019m not eight any more, and nobody is going to tell me that children dream.')
                  ] },
                { text: 'Keep it to yourself for now.',
                  then: [
                    T('A hood. A ring. Moonlight. He\u2019d believe me. That\u2019s the trouble: he\u2019d believe me, and he\u2019d go and get himself killed for it, collar and all.'),
                    T('Not yet. Not until I know.')
                  ] }
              ])
            ])
          ] },
        { text: '“What happened to Hwita? The white dog.”',
          if: { all: [{ notFlag: 'ch3_asked_hwita' }, { flag: 'ch3_asked_search' }] },
          effects: { flag: 'ch3_asked_hwita' },
          then: [
            N('For the first time, something like a smile comes into the old man\u2019s ruined face.'),
            S('cenwulf_old', 'Hwita. God love her. She came back.', 'smile', ENG),
            IF({ flag: 'pro_postern_hwita' }, [
              S('cenwulf_old', 'Three days after the fire she came out of the woods with an axe-cut the length of her flank, all crusted black. Some Dane had paid for it, I\u2019d wager. She went straight up to the ruin of the hall, looking for you.', 'sad', ENG)
            ], [
              S('cenwulf_old', 'Three days after the fire she came out of the woods with her coat full of burrs and half her tail burned off, and went straight up to the ruin of the hall, looking for you.', 'sad', ENG)
            ]),
            S('cenwulf_old', 'She wouldn\u2019t come away. I fed her for a year, on the hill above the ruins. Then Osric rebuilt the hall, and his men set the dogs on her, and she went to your mother\u2019s grave and lay down on it, and she didn\u2019t get up again.', 'sad', ENG),
            N('You find you have to look away, into the dark beyond the lantern. It is a long time before you can look back.'),
            T('I went into the yard that night to find her. That\u2019s why I saw the gate. That\u2019s why I\u2019m alive. She saved my life and I never even knew she lived.')
          ] },
        { text: '(That\u2019s enough. Someone is coming.)',
          goto: 'ch3_pen_leave' }
      ]),
      G('ch3_cenwulf_talk')
    ],

    ch3_pen_leave: [
      B('slave_pen_night', 'fog', 'drift'),
      X('footstep'),
      N('Footsteps on the path from the hall. A lantern bobbing. One of the night-watch, doing his round, humming a drinking song through his nose.'),
      S('cenwulf_old', 'Go. Go, lad, before they see you talking to the old Saxon in the corner.', 'neutral', ENG),
      N('His hand comes through the stakes and catches your wrist. His grip is still strong. Old, and bony, and strong.'),
      S('cenwulf_old', 'Come back, Aldric. Or don\u2019t. But don\u2019t leave me wondering. I\u2019ve done fifteen years of wondering. I\u2019ve no more room for it.', 'sad', ENG),
      N('He lets go. He sits back against the byre wall, in the dark beyond the lantern, and closes his eyes, and is only an old thrall again.'),
      AS('dane_warrior', 'Geir the Watchman', 'Ulfr? That you? What are you doing down here in the dark?', 'neutral', NOR),
      S('player', 'Counting. Father wants a tally before Folkmar comes.', 'neutral', NOR),
      N('You hold up the stick. Geir squints at it, shrugs, and walks on, humming.'),
      N('You look down at the tally-stick in your hand. Thirty-one notches. One of them is your father\u2019s shield-man.'),
      G('ch3_reckoning')
    ],

    /* =================================================================== THE RECKONING */
    ch3_reckoning: [
      B('steading_spring', 'fog', 'drift'),
      A('night'),
      M('sorrow'),
      N('You do not go back to the hall. You walk. Down past the byre and the smithy, along the river-path where the willows trail their fingers in the water, until the noise of the feast is only a glow on the hill behind you.'),
      N('The river is black and quiet. Frogs. An owl. The smell of turned earth and woodsmoke. It is a good country, this. You have loved it your whole life.'),
      T('*Aldric.* He said it like it was the most ordinary name in the world. Like he\u2019d said it every day for fifteen years and was only picking up where he left off.'),
      T('The postern was opened from the inside. Someone in my father\u2019s hall let the Danes in. Somebody Father fed, and trusted, and toasted at his table.'),
      T('Three days after the funeral, Osric was in the chair. And Leofrun... Leofrun is alive. Leofrun is *alive*, and she\u2019s been alive every day I didn\u2019t think about her.'),
      IF({ flag: 'ch2_charter_read' }, [
        T('And the charter. *Should Ealdorman Eadwulf die without heir.* Dated a week before. Granting Haldwick to Osric. Hidden with the monks at St. Cuthred\u2019s, where it would be safe, and old, and real, when it was needed.'),
        T('It isn\u2019t a coincidence. It isn\u2019t bad luck. It\u2019s a *plan*. It was always a plan. And I was the part of it that went wrong.')
      ], [
        IF({ item: 'charter' }, [
          T('And the parchment against my chest, with Father\u2019s seal on it, that I still can\u2019t read. It was waiting in a chest at St. Cuthred\u2019s. Waiting for someone. I need to know what it says.')
        ]),
        IF({ flag: 'ch2_charter_burned' }, [
          T('Every hall between the Tees and the Tweed sent its parchments to St. Cuthred\u2019s. Haldwick too. And I put a torch to them and walked away without looking.'),
          T('Whatever was in there is ash. If there was ever proof of anything, I burned it with my own hand.')
        ])
      ]),
      T('And the Danes who came through that gate. Hrolf, with his axe. Sigtrygg the Grey, who carried me out of the fire.'),
      T('Did they know? Did they know whose hand lifted the bar? Did they *care?*'),
      IF({ flag: 'pro_told_sigtrygg_gate' }, [
        T('*Children dream, Ulfr.* I told him about the hooded man when I was twelve. He wouldn\u2019t look at me. He said children dream.')
      ]),
      IF({ flag: 'ch1_asked_haldwick' }, [
        T('*Do you ever think about Haldwick?* He stirred the fire for a long time. *No.* He wouldn\u2019t look at me then either.')
      ]),
      T('I\u2019ve been Ulfr for fifteen years. Sigtrygg\u2019s son. I\u2019ve stood in eleven shield-walls with Danes on either side of me, and every one of them would have died for me, and I for them.'),
      T('And tonight an old Saxon in a collar called me by a dead boy\u2019s name, and I answered to it. In English. Without even thinking.'),
      T('Which of us is real? The one who answered, or the one who\u2019s been answering to Ulfr all this time?'),
      IF({ flag: 'wynstan_joined' }, [
        G('ch3_wynstan_talk')
      ], [
        G('ch3_eydis_talk')
      ])
    ],

    ch3_wynstan_talk: [
      B('steading_spring', 'fog', 'drift'),
      X('footstep'),
      IF({ flag: 'monks_freed' }, [
        N('Someone is sitting on the river-bank under the willows, a dark shape against the water, with a blanket round his shoulders. A brown habit. A pale tonsure catching the starlight.'),
        S('wynstan', 'Ah. The Dane who isn\u2019t. Couldn\u2019t sleep either? The byre loft is warm, but the cows have opinions, and they express them all night.', 'neutral', ENG)
      ]),
      IF({ flag: 'wynstan_thrall' }, [
        N('Someone is sitting on the river-bank under the willows, a dark shape against the water. A brown habit. A pale tonsure catching the starlight. He is supposed to be in the thrall-hut, and he is not.'),
        S('wynstan', 'Before you say anything: I haven\u2019t run away. I\u2019m sitting. There\u2019s a great difference, theologically. Running is a sin. Sitting is merely Benedictine.', 'neutral', ENG)
      ]),
      IF({ flag: 'monastery_burned' }, [
        N('Someone is sitting on the river-bank under the willows, a dark shape against the water, with an iron collar at his throat that catches the starlight. He should be in the thrall-hut. He is not. He does not turn round.'),
        S('wynstan', 'If you\u2019ve come to drag me back, I\u2019ll go. I only wanted to see water that wasn\u2019t on fire.', 'neutral', ENG)
      ]),
      N('You sit down beside him on the cold grass. For a while neither of you says anything.'),
      IF({ min: { trust_wynstan: 0 } }, [
        S('wynstan', 'You look like a man who has seen a ghost. Which, in a heathen country, I suppose is just a Tuesday.', 'neutral', ENG),
        S('wynstan', 'What happened?', 'neutral', ENG)
      ], [
        S('wynstan', 'You look terrible. I\u2019d say I\u2019m sorry, but I\u2019ve been praying very specifically for something to make you look like that, so I suppose I\u2019m just impressed.', 'neutral', ENG),
        N('But he glances at you sidelong, and something in his face changes, and he says, more quietly:'),
        S('wynstan', '...What happened?', 'neutral', ENG)
      ]),
      C('The monk is waiting.', [
        { text: 'Tell him everything. Cenwulf, the postern, Osric, Leofrun.',
          effects: { trust: { wynstan: 1 }, flag: 'ch3_told_wynstan' },
          then: [
            N('So you tell him. All of it. The old man in the corner of the pen. The scar. *The sharp end belongs to the other fellow.* The postern barred at dusk and lifted in the night. Osric in the chair three days after the funeral. Leofrun, alive, in silk.'),
            N('It comes out of you in English, in a flood, faster than you can choose the words. You have never said so many English words together in your whole adult life. Wynstan does not interrupt once. That, more than anything, tells you he is listening.'),
            S('wynstan', 'Cenwulf. *Old Cenwulf?* Who kept our gate? Who taught the novices to hold a stick? He\u2019s here?', 'shock', ENG),
            S('wynstan', 'He used to tell us a story about a little lord who grabbed his sword by the blade. To teach us not to be stupid. He told it every year. I always thought he made it up.', 'sad', ENG),
            S('wynstan', 'Show me your hand.', 'neutral', ENG),
            N('You hold it out. He looks at the scar for a long time in the starlight. He does not touch it.'),
            S('wynstan', 'Well. That\u2019s a relic, then. Saints have been made from less.', 'neutral', ENG)
          ] },
        { text: 'Tell him only part of it.',
          then: [
            S('player', 'One of the captives knew my father. Served him. He told me things.', 'neutral', ENG),
            S('wynstan', 'Things. Yes. That\u2019s very informative. I shall write it in my chronicle: \u201cThis day the Dane learned *things*.\u201d Posterity will be gripped.', 'neutral', ENG),
            N('But he lets it lie. And after a while, without either of you deciding to, you find you have told him most of it anyway.')
          ] }
      ]),
      IF({ flag: 'ch2_charter_read' }, [
        S('wynstan', 'So. Let me lay it out, the way we\u2019d lay out a case before the abbot. A charter giving Haldwick to Osric, written a week before the raid, under your father\u2019s own seal. A gate opened from inside by a man the guards knew. Osric in the chair three days after the funeral.', 'neutral', ENG),
        S('wynstan', 'In a court of law, that is what\u2019s called a *pattern*. In a monastery, we\u2019d call it a sin with a great deal of forethought.', 'neutral', ENG),
        S('wynstan', 'Your father didn\u2019t seal that charter, you know. Or if he did, somebody put it in front of him among a pile of others, and he pressed the wax without reading. Lords do. It\u2019s why they keep clerks.', 'neutral', ENG)
      ], [
        IF({ item: 'charter' }, [
          S('wynstan', 'And the parchment from the armarium. The one with the seal. You still haven\u2019t let me read it.', 'neutral', ENG),
          C('The charter is against your chest.', [
            { text: 'Give it to him. Let him read it now, by starlight.',
              effects: { flag: 'ch2_charter_read', trust: { wynstan: 1 } },
              then: [
                N('He has to hold it close to his face and tilt it to the stars. His lips move. Then they stop moving.'),
                S('wynstan', '\u201c...grant to Osric, brother of Eadwulf, the lands and hall of Haldwick, should Ealdorman Eadwulf die without heir...\u201d', 'neutral', ENG),
                S('wynstan', 'It\u2019s dated the feast of St. Michael, in the year...', 'neutral', ENG),
                N('He stops.'),
                S('wynstan', 'A week. One week before Haldwick fell. Whoever wrote this knew Haldwick would fall.', 'shock', ENG),
                N('He looks up from the parchment. He looks at your face.'),
                S('wynstan', 'That\u2019s your family, isn\u2019t it.', 'sad', ENG),
                N('You do not answer. You do not need to. A frog plops into the river. Up on the hill, the feast is still roaring.'),
                T('*Should Ealdorman Eadwulf die without heir.* I was the heir. Whoever wrote this expected me to burn.'),
                E({ quest: { id: 'ch2_charter', title: 'The Haldwick Charter', status: 'active', text: 'Wynstan read you the charter from St. Cuthred\u2019s archive. Under the Haldwick seal it grants Haldwick to your uncle Osric \u201cshould Ealdorman Eadwulf die without heir\u201d. It is dated one week before Haldwick fell.' } })
              ] },
            { text: 'Not yet.',
              then: [
                S('wynstan', 'Not yet. Of course. It\u2019s only waited fifteen years. What\u2019s another night.', 'neutral', ENG)
              ] }
          ])
        ]),
        IF({ flag: 'ch2_charter_burned' }, [
          S('wynstan', 'If there was ever anything written down about it, a grant, a will, a writ, anything at all with Haldwick\u2019s seal on it, it would have been in our armarium. Every hall from the Tees to the Tweed sent its parchments to us.', 'neutral', ENG),
          N('He stops. He does not say the rest. He does not have to. You both watched the smoke.'),
          T('I burned it. Whatever it was. If it was ever there, I burned it, and I\u2019ll never know.')
        ])
      ]),
      S('wynstan', 'Here is the thing, though. And I\u2019m going to say it plainly, because you\u2019re a Dane, apparently, and you like things plain.', 'neutral', ENG),
      S('wynstan', 'If you mean to do anything about this, anything at all except brood by rivers, you\u2019ll need three things. A document. A witness. And a king who wants to listen.', 'neutral', ENG),
      E({ flag: 'ch3_wynstan_three_things' }),
      IF({ item: 'charter' }, [
        S('wynstan', 'You have a document. Of a sort.', 'neutral', ENG)
      ], [
        S('wynstan', 'You have no document.', 'neutral', ENG)
      ]),
      S('wynstan', 'You have a witness. Of a sort. Sitting in a pen behind your father\u2019s byre with an iron ring round his neck, waiting for a Frisian slaver to take him across the sea on the day after tomorrow.', 'neutral', ENG),
      S('wynstan', 'And a king... well. One thing at a time. Even God took six days.', 'smile', ENG),
      C('Wynstan has put it plainly. Now he is looking at you.', [
        { text: '“What would you do, monk?”',
          then: [
            S('wynstan', 'Me? I\u2019m a monk. I\u2019d pray. Then I\u2019d do something very foolish and blame it on the Holy Spirit.', 'neutral', ENG),
            S('wynstan', 'But he\u2019s your father\u2019s man, not mine. He knew your name when nobody else in the world remembered it. I think that\u2019s worth more than a cow, whatever the Frisians are paying this spring.', 'neutral', ENG)
          ] },
        { text: '“I\u2019m a Dane. Danes don\u2019t steal from their own fathers.”',
          effects: { name: -1 },
          then: [
            S('wynstan', 'Then buy him. You\u2019ve got silver; I watched Hrolf\u2019s man count it into your hand. Or ask for him. Or don\u2019t, and live with it. Those are the choices of a Dane, I assume. Danish theology is refreshingly short.', 'neutral', ENG)
          ] },
        { text: '“If I do this, I can\u2019t undo it.”',
          effects: { name: 1 },
          then: [
            S('wynstan', 'No. That\u2019s the trouble with choices. They\u2019re very difficult to put back in the box.', 'neutral', ENG),
            S('wynstan', 'But you were born Aldric and raised Ulfr. You\u2019ve been one long unchosen choice since you were eight. Perhaps it\u2019s time you made one on purpose.', 'neutral', ENG),
            T('One long unchosen choice. He\u2019s known me two days. I hate how right he is.')
          ] }
      ]),
      IF({ all: [{ min: { trust_wynstan: 3 } }, { notItem: 'wooden_cross' }] }, [
        N('Before you get up, Wynstan fishes inside his habit and pulls something out on a leather cord. He holds it out to you.'),
        N('A cross. Plain, carved of ash wood, small enough to close in a fist. Worn smooth and dark by years of somebody\u2019s thumb.'),
        S('wynstan', 'Brother Hereric carved it. He was eighty-one and nearly blind, and he made one for every novice who came through the gate, by feel, in the dark. This one\u2019s mine. I\u2019ve had it since I was nine.', 'neutral', ENG),
        S('wynstan', 'Take it. Don\u2019t argue. You needn\u2019t believe in anything; it doesn\u2019t mind. It\u2019s just... a piece of the place. Something that didn\u2019t burn.', 'sad', ENG),
        C('He is holding out the wooden cross.', [
          { text: 'Take it. Hang it next to the hammer.',
            effects: { item: 'wooden_cross', trust: { wynstan: 1 }, name: 1 },
            then: [
              N('You take it. You hang it round your neck, where it knocks gently against Thor\u2019s hammer with a sound like two pieces of kindling.'),
              IF({ item: 'thor_hammer' }, [
                S('wynstan', 'Oh, that\u2019s marvellous. A hammer and a cross. Thorvald and the bishop will both want you burned. You\u2019ll be the warmest man in Northumbria.', 'smile', ENG)
              ], [
                S('wynstan', 'There. Now you\u2019ll at least frighten the godi.', 'smile', ENG)
              ]),
              T('Two gods round my neck. Two names in my mouth. Two fathers. One of them dead and one of them asleep up on that hill. I wonder if they can see each other.')
            ] },
          { text: 'Take it, but keep it hidden in your pouch.',
            effects: { item: 'wooden_cross' },
            then: [
              N('You take it and put it in your belt-pouch, out of sight. Wynstan watches it go and says nothing, which for him is practically a sermon.')
            ] }
        ])
      ]),
      N('Wynstan gets up, and brushes the grass off his habit, and looks at you for a moment longer.'),
      S('wynstan', 'Whatever you decide, Aldric, or Ulfr, or whoever is sitting on this riverbank tonight: decide it soon. The Frisians come on the tide.', 'neutral', ENG),
      N('He goes back up the path toward the steading, a brown shape vanishing into the fog.'),
      G('ch3_eydis_talk')
    ],

    ch3_eydis_talk: [
      B('steading_spring', 'fog', 'drift'),
      IF({ min: { bond_eydis: 2 } }, [
        X('footstep'),
        N('You are halfway back to the steading when Eydis falls into step beside you out of the dark. She has her spear over her shoulder and a cloak thrown on over her shift. She has been looking for you.'),
        S('eydis', 'You missed the end of the feast. Asgeir fell into the hearth. It was magnificent. He\u2019s fine. His beard isn\u2019t.', 'smile', NOR),
        S('eydis', 'Then I went to bed, and you weren\u2019t in your bench, and Geir said he\u2019d seen you down at the thrall pen talking to an old Saxon in the dark. In *English*.', 'neutral', NOR),
        S('eydis', 'So. What is it?', 'neutral', NOR),
        C('Eydis stops on the path and waits. She is not going to move until you answer.', [
          { text: 'Tell her the truth. All of it.',
            effects: { bond: { eydis: 1 }, flag: 'ch3_told_eydis' },
            then: [
              S('player', 'He was my father\u2019s shield-man, Eydis. The one who taught me the sword. The one who gave me this.', 'neutral', NOR),
              N('You hold up your left hand. She looks at the scar. She has seen it every day of her life. She has never once asked about it.'),
              S('player', 'He says someone opened the gate that night from inside. He says my uncle took my father\u2019s hall three days after. He says my sister is alive.', 'neutral', NOR),
              N('Eydis says nothing for a long time.'),
              S('eydis', 'You have a sister.', 'neutral', NOR),
              S('player', 'I had a sister. Leofrun. She was four.', 'sad', NOR),
              S('eydis', '...You never told me that. Fifteen years, and you never once told me that.', 'hurt', NOR),
              S('player', 'I thought she was dead.', 'sad', NOR),
              N('She is quiet. Then she does something she has not done since you were both children: she reaches out and takes your scarred hand, and holds it, hard.'),
              S('eydis', 'Well. Now you\u2019ve got two. Gods help you.', 'smile', NOR),
              IF({ flag: 'ch2_told_eydis_charter' }, [
                S('eydis', 'The parchment. The uncle. The gate. It\u2019s all one thing, isn\u2019t it. It\u2019s one big ugly thing.', 'angry', NOR)
              ]),
              S('eydis', 'Whatever you\u2019re going to do about the old man, and I can see in your face you\u2019re going to do *something*, I won\u2019t help you. I\u2019m Sigtrygg\u2019s daughter. That pen is his silver.', 'neutral', NOR),
              S('eydis', 'But I won\u2019t see anything, either. I\u2019m going to bed. I sleep very heavily. Everybody says so.', 'smile', NOR)
            ] },
          { text: '“Just an old Saxon. He was asking for water.”',
            then: [
              S('eydis', 'In English. For half the night.', 'neutral', NOR),
              S('eydis', 'Fine. Keep it. You always keep the Saxon things in a box with the lid nailed down. I\u2019ve never asked what\u2019s in it.', 'sad', NOR),
              S('eydis', 'But one day you\u2019re going to have to open it, brother, and I\u2019d like to be standing next to you when you do. Not finding out about it from Geir.', 'neutral', NOR),
              N('She punches your shoulder, not hard, and walks away up the hill.')
            ] }
        ])
      ], [
        N('The steading is dark when you climb back up from the river. The feast is over. Somebody has thrown a cloak over Asgeir, who is asleep beside the hall door with a singed beard. The watch-fire by the pen burns low.'),
        T('Eydis will be asleep. Sigtrygg will be asleep. I could wake him. I could tell him.'),
        IF({ flag: 'pro_told_sigtrygg_gate' }, [
          T('*Children dream, Ulfr.* No. I told him once. I\u2019m not twelve now.')
        ], [
          T('No. Not yet. Not until I know what I\u2019m going to do.')
        ])
      ]),
      G('ch3_decide')
    ],

    /* =================================================================== THE CHOICE */
    ch3_decide: [
      B('slave_pen_night', 'fog', 'zoomIn'),
      A('night'),
      M('tension'),
      N('The pen. The watch-fire. Two watchmen walking their rounds, and one sitting by the fire with his spear across his knees. The pen key hangs on its peg beside the watch-fire, where it always hangs.'),
      N('In the far corner, an old man sits with his back to the byre wall and his eyes closed. He is not asleep. He is waiting. He has been waiting for fifteen years.'),
      N('The day after tomorrow, Folkmar the Frisian comes on the spring tide.'),
      T('I could take him tonight. Out past the watch, out to the trees. If they see me, there\u2019ll be no lie in the world that explains Sigtrygg\u2019s son at the thrall pen in the dark with the key in his hand.'),
      T('I could buy him in the morning. Ask Sigtrygg plainly. Pay for him. Sigtrygg would ask why. I would have to give him an answer.'),
      T('Or I could do nothing. Let Folkmar take him. Count him onto the ship like the rest and write the notch on the stick. Ulfr Sigtryggsson has done it a hundred times.'),
      C('Cenwulf, your father\u2019s shield-man.', [
        { text: 'Free him tonight. Get him to the treeline unseen.',
          hint: 'Stealth. If you are caught, Kin will suffer.',
          goto: 'ch3_free_prep' },
        { text: 'Buy him from Sigtrygg in the morning.',
          hint: 'Costs ' + PRICE + ' silver. Sigtrygg will ask why.',
          goto: 'ch3_buy' },
        { text: 'Leave him. Let the Frisians have him.',
          hint: 'He will be sold across the sea.',
          goto: 'ch3_leave' }
      ])
    ],

    /* =================================================================== PATH: FREE HIM */
    ch3_free_prep: [
      B('steading_spring', 'fog', 'drift'),
      A('night'),
      N('You go back to the hall first, to your bench by the wall, where your sea-chest and your gear are stowed. Everyone is asleep. The long-fire has burned down to a red eye in the dark.'),
      N('You are still wearing your mail. Twenty pounds of riveted iron rings, taken off a dead Mercian thegn three summers ago. It has turned a dozen blades. It also chimes like a sack of pots every time you take a step.'),
      T('Mail rings. Wool doesn\u2019t. But if it goes wrong, if there\u2019s a fight, if somebody comes at me in the dark with a spear before they see who I am...'),
      C('Your mail-shirt. Do you take it off?', [
        { text: 'Take off the mail. Wool and leather only. Quiet.',
          hint: 'Quieter: guards hear you less.',
          effects: { flag: 'ch3_mail_off' },
          then: [
            N('You haul the mail-shirt over your head and lower it into your sea-chest, link by link, so that it does not rattle. Without it you feel naked and light, as though you might float off the floor.'),
            N('Dark wool tunic. Dark cloak. Soft boots. Your seax on your belt and nothing else.'),
            T('If they catch me now, at least I\u2019ll look like what I am. A thief.')
          ],
          goto: 'ch3_free_wool' },
        { text: 'Keep the mail on. If it goes wrong, you want iron on you.',
          hint: 'Louder: guards hear you more easily.',
          effects: { flag: 'ch3_mail_on' },
          goto: 'ch3_free_mail' }
      ])
    ],

    ch3_free_wool: [
      B('slave_pen_night', 'fog', 'drift'),
      M('tension'),
      N('Out of the hall. Down the slope, keeping to the shadow of the byre. The watch-fire is a red smudge in the fog. Somebody is snoring in the hayloft. The key hangs on its peg, ten paces from the fire.'),
      { t: 'stealth',
        config: { mission: 'ch3_free_cenwulf', title: 'The Old Man in Chains', bg: 'slave_pen_night', armour: 'wool' },
        branches: {
          success: [G('ch3_free_success')],
          partial: [G('ch3_free_partial')],
          caught: [G('ch3_free_caught')]
        } },
      G('ch3_free_success')
    ],

    ch3_free_mail: [
      B('slave_pen_night', 'fog', 'drift'),
      M('tension'),
      N('Out of the hall. Down the slope, keeping to the shadow of the byre, your mail whispering at every step. The watch-fire is a red smudge in the fog. The key hangs on its peg, ten paces from the fire.'),
      { t: 'stealth',
        config: { mission: 'ch3_free_cenwulf', title: 'The Old Man in Chains', bg: 'slave_pen_night', armour: 'mail' },
        branches: {
          success: [G('ch3_free_success')],
          partial: [G('ch3_free_partial')],
          caught: [G('ch3_free_caught')]
        } },
      G('ch3_free_success')
    ],

    ch3_free_partial: [
      B('forest_night', 'fog', 'drift'),
      A('night'),
      N('You are three steps from the treeline, with Cenwulf stumbling at your back, when a lantern swings round behind you, and a voice calls out across the field.'),
      AS('dane_warrior', GEIR, 'Hoy! Who\u2019s that? Who\u2019s out there by the trees?', 'angry', NOR),
      N('Cenwulf freezes. You push him down into the bracken with one hand and turn round into the lantern-light, alone, before you have decided to.'),
      C('Geir is coming across the field with his spear and his lantern.', [
        { text: '(In Norse, loud and slurred:) “It\u2019s Ulfr, you goat. Walking off Asgeir\u2019s mead.”',
          effects: { flag: 'ch3_bluffed_geir' },
          then: [
            S('player', 'Gods, Geir, it\u2019s me. It\u2019s Ulfr. Go back to your fire. I\u2019m walking off Asgeir\u2019s mead before it walks off with me.', 'smile', NOR),
            N('The lantern stops. Geir peers. Then he laughs.'),
            AS('dane_warrior', GEIR, 'Asgeir\u2019s mead! Thor\u2019s mercy on you. I had one cup at Yule and saw my dead grandmother.', 'smile', NOR),
            AS('dane_warrior', GEIR, 'Don\u2019t fall in the river. The jarl would have my hide.', 'smile', NOR),
            N('The lantern swings away. You stand very still until it is a speck by the watch-fire again. Then you let out a breath you have been holding for what feels like half the night.')
          ] },
        { text: '(Stay silent. Wait for him to give up.)',
          then: [
            N('You drop into the bracken beside Cenwulf and stop breathing. The lantern comes closer. Closer. Twenty paces. Ten.'),
            N('An owl goes up out of the trees in a clatter of wings, right over Geir\u2019s head. He yelps and swears and nearly drops the lantern.'),
            AS('dane_warrior', GEIR, 'Odin\u2019s *birds*. Bloody owls. Bloody fog.', 'angry', NOR),
            N('He turns back toward the fire, muttering. You lie in the bracken with your face in the wet ferns until your heart is quiet again.'),
            T('Odin\u2019s bird. Saving a Saxon. Thorvald would have a great deal to say about that.')
          ] }
      ]),
      G('ch3_free_success')
    ],

    ch3_free_success: [
      CS([
        { bg: 'forest_night', fx: 'fog', camera: 'zoomIn', fade: 'black', ambient: 'night', music: 'sorrow',
          caption: 'The treeline. Old oaks and birches, black against a sky going grey in the east. The steading behind is a few sparks of firelight in the fog.' },
        { closeup: { id: 'cenwulf_old', mood: 'sad' }, sfx: 'chain',
          caption: 'Cenwulf leans against a birch trunk, breathing hard, holding his collar with both hands so that the broken chain does not clink.' },
        { closeup: { id: 'cenwulf_old', mood: 'smile' }, who: 'cenwulf_old', mood: 'smile', lang: 'english',
          text: 'Fifteen years I\u2019ve been praying for somebody to open a gate for me. I never once thought it\u2019d be you holding the key.' }
      ]),
      B('forest_night', 'fog', 'drift'),
      E({ flag: 'cenwulf_freed', oath: 1, folk: 10, trust: { cenwulf: 1 } }),
      N('He looks at you in the grey light. He looks for a long time, as if he is trying to fit the boy he remembers inside the man in front of him, and is surprised that it fits.'),
      S('cenwulf_old', 'You\u2019ve your father\u2019s shoulders. And your mother\u2019s stubbornness; God help any woman who marries you.', 'smile', ENG),
      C('Cenwulf has nothing. No weapon, no cloak, no silver. Only a broken chain and a long road.', [
        { text: 'Give him your seax.',
          effects: { trust: { cenwulf: 1 }, flag: 'ch3_gave_seax' },
          then: [
            N('You unbuckle your seax, scabbard and all, and hold it out to him hilt-first.'),
            S('cenwulf_old', 'A Dane\u2019s knife.', 'neutral', ENG),
            N('He takes it. He weighs it. He draws it an inch, looks at the edge, and grunts with approval.'),
            S('cenwulf_old', 'Good steel. Remember now: the sharp end belongs to the other fellow.', 'smile', ENG),
            S('player', 'I remember.', 'smile', ENG)
          ] },
        { text: 'Give him silver for the road.',
          requires: { min: { silver: 5 } },
          requiresText: 'Needs 5 silver',
          effects: { silver: -5, trust: { cenwulf: 1 }, flag: 'ch3_gave_silver' },
          then: [
            N('You press a fistful of hack-silver into his hand. Danish silver, cut from a Saxon church plate.'),
            S('cenwulf_old', 'A ferryman\u2019s fee and a month of bread. More than I\u2019ve had in my hand since your father paid me last.', 'sad', ENG),
            S('cenwulf_old', 'I\u2019ll spend it well. On ale, mostly. Then on the rest.', 'smile', ENG)
          ] },
        { text: 'Give him your cloak.',
          effects: { trust: { cenwulf: 1 }, flag: 'ch3_gave_cloak' },
          then: [
            N('You unpin your cloak and swing it round his thin shoulders, and pin it again at his throat, over the collar, so that the iron does not show.'),
            S('cenwulf_old', 'Wolf-fur. Hm. I\u2019ll look like a Dane.', 'neutral', ENG),
            S('player', 'It\u2019s safer than looking like a runaway thrall.', 'neutral', ENG),
            S('cenwulf_old', 'Aye. And it\u2019s warm. Your father pinned his cloak on me like that once, at a siege in Lindsey, in the snow. I never gave it back. He never asked.', 'sad', ENG)
          ] }
      ]),
      N('He grips your forearm, warrior to warrior, the old way. His fingers are like iron roots.'),
      S('cenwulf_old', 'I\u2019ll find the others. Your father\u2019s men. Some of us are still alive.', 'neutral', ENG),
      S('cenwulf_old', 'When you come home, Aldric, and you will, we\u2019ll be waiting.', 'smile', ENG),
      CS([
        { bg: 'forest_night', fx: 'fog', camera: 'zoomOut', sfx: 'footstep',
          caption: 'He turns, and goes into the trees, an old man walking south in the grey dawn.' },
        { bg: 'forest_night', fx: 'fog', camera: 'drift',
          caption: 'Ulfr watches until the birches close behind him. Then he watches the place where he was, for a long time after.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, fade: 'out',
          caption: 'The first Oath-Token. One of Eadwulf\u2019s men, sworn again, to Eadwulf\u2019s son.' }
      ]),
      B('steading_spring', 'fog', 'drift'),
      N('You are back on your bench before the cocks crow. Nobody has seen you. In the morning, when the count is taken, there is a broken chain in the corner of the pen and one notch too many on the tally-stick.'),
      S('sigtrygg', 'One of the thralls ran in the night. The old one, from the gate. Picked the lock, or broke it.', 'neutral', NOR),
      AS('dane_warrior', ASGEIR, 'At his age? With that head? He won\u2019t get ten miles. I\u2019ll take the dogs out.', 'angry', NOR),
      S('sigtrygg', 'No.', 'neutral', NOR),
      N('Sigtrygg does not explain. He looks at the broken chain. Then, for just a moment, he looks at you.'),
      S('sigtrygg', 'An old man with no teeth. Folkmar wouldn\u2019t have paid for him anyway. Let the wolves have him.', 'neutral', NOR),
      T('He looked at me. He doesn\u2019t know. He can\u2019t know. Nobody saw.'),
      T('He looked at me the way he looked at the fire, that night I asked him about Haldwick.'),
      G('ch3_end')
    ],

    ch3_free_caught: [
      X('horn'),
      CS([
        { bg: 'slave_pen_night', fx: 'fog', camera: 'shake', fade: 'red', sfx: 'horn', music: 'tension',
          caption: 'A shout. A horn. Torches flare in the longhouse doorway. The steading wakes up all at once, like a kicked hive.' },
        { bg: 'forest_night', fx: 'fog', camera: 'zoomIn', sfx: 'footstep',
          caption: 'Ulfr drags Cenwulf the last twenty paces to the treeline and into the black under the oaks. Behind them, voices. Dogs. Torches spreading out across the field.' },
        { bg: 'forest_night', fx: 'fog', camera: 'static', sfx: 'heartbeat',
          caption: 'And then, in front of them, between two birch trunks, a shape that was not there a moment ago. Broad as a door. Grey-bearded.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral', detail: 'eyes' },
          caption: 'Jarl Sigtrygg the Grey stands in the path with no torch and no sword, as if he has been waiting there a long time.' }
      ]),
      B('forest_night', 'fog', 'drift'),
      A('night'),
      E({ flag: 'ch3_caught_by_sigtrygg' }),
      N('Nobody moves. Behind you, across the field, the torches are coming closer. Cenwulf\u2019s breath rasps in the dark.'),
      S('sigtrygg', 'Asgeir! Geir! Back to the hall, all of you! It\u2019s a fox at the hens! *Back!*', 'angry', NOR),
      N('His voice carries across the field like a horn. The torches stop. Hesitate. Turn back, one by one, toward the steading.'),
      N('Sigtrygg does not look at them go. He is looking at Cenwulf.'),
      S('sigtrygg', 'I know that face.', 'neutral', NOR),
      N('Cenwulf does not understand the Norse. He does not need to. He knows that face too. You see it go through him like a spear: the grey braids, the broad shoulders, the scarred hands.'),
      S('cenwulf_old', 'You. You were in the hall. That night. You were in my lord\u2019s hall.', 'angry', ENG),
      S('sigtrygg', 'He stood in front of the hall steps with a broken sword and four men. I remember. He fought well. I thought he was dead.', 'neutral', NOR),
      N('For a long moment, the jarl and the shield-man look at each other in the grey dark, across fifteen years and one burning hall.'),
      S('sigtrygg', 'Go, old man. Before I remember who I am.', 'neutral', ENG),
      N('He says it in English. Slow and heavy, the words of a man who has not spoken them in a long, long time. You did not know he could.'),
      N('Cenwulf stares at him. Then at you. Then he grips your forearm, once, hard, the old way.'),
      S('cenwulf_old', 'I\u2019ll find the others. When you come home, Aldric, we\u2019ll be waiting.', 'neutral', ENG),
      N('He goes into the trees. Neither of you watches him go. You are watching each other.'),
      E({ flag: 'cenwulf_freed', oath: 1, folk: 10, kin: -10, trust: { cenwulf: 1 }, bond: { sigtrygg: -1 } }),
      S('sigtrygg', 'Aldric.', 'neutral', NOR),
      N('The name, in his mouth, in Norse. You have never heard him say it. Not once in fifteen years.'),
      S('sigtrygg', 'That\u2019s what he called you. I heard him. Is that what you are now? Is that who walks out of my hall in the night and steals from my pen?', 'angry', NOR),
      C('Sigtrygg is waiting for an answer. He has never looked at you like this.', [
        { text: '“He was my father\u2019s man. I couldn\u2019t let him go to the Frisians.”',
          effects: { name: 1 },
          then: [
            S('player', 'He was my father\u2019s man. He taught me the sword before you did. I couldn\u2019t count him onto a Frisian ship like a cow.', 'neutral', NOR),
            S('sigtrygg', 'Your father\u2019s man.', 'neutral', NOR),
            S('sigtrygg', 'I am your father. I have been your father for fifteen winters. I taught you the sword. I taught you to read the wind. I sat up with you every night for two years when you woke screaming.', 'angry', NOR),
            S('sigtrygg', 'And the first time a Saxon in a collar says an old name in the dark, you go to him like a dog to a whistle.', 'sad', NOR)
          ] },
        { text: '“You let him go. Why?”',
          then: [
            S('player', 'You let him go. You sent the watch back. You could have had him dragged back to the pen. Why didn\u2019t you?', 'neutral', NOR),
            N('Sigtrygg is silent for a long time.'),
            S('sigtrygg', 'Because he fought well that night. Because I owed him a death and he didn\u2019t take it. Because...', 'neutral', NOR),
            N('He stops. He looks away, into the trees, where Cenwulf has gone.'),
            S('sigtrygg', 'Because some debts you pay when you can, boy, and not when you choose.', 'sad', NOR),
            T('*Some debts.* What debt? What does Sigtrygg the Grey owe a Saxon shield-man he left for dead?')
          ] },
        { text: '“I\u2019m sorry, Father.”',
          effects: { kin: 3, name: -1 },
          then: [
            S('player', 'I\u2019m sorry, Father. I should have come to you.', 'sad', NOR),
            S('sigtrygg', 'Aye. You should.', 'neutral', NOR),
            N('Some of the hardness goes out of his shoulders. Not all of it.'),
            S('sigtrygg', 'And if you had, I\u2019d have said no. So perhaps you were right not to. That\u2019s what I can\u2019t forgive.', 'sad', NOR)
          ] }
      ]),
      S('sigtrygg', 'Listen to me now, and hear me.', 'neutral', NOR),
      S('sigtrygg', 'Whatever that old man told you, he was there that night, and he saw what an old man sees in the dark and the smoke and the fire. Half of it. Less.', 'neutral', NOR),
      S('sigtrygg', 'Some things are better left in the ash, Ulfr. You think you want to dig. You don\u2019t. There\u2019s nothing down there but bones, and some of them will be people you love.', 'sad', NOR),
      T('*People you love.* He didn\u2019t say *people you loved*. He said *love*.'),
      S('sigtrygg', 'I\u2019ll tell Asgeir the old one broke the lock and the fox took the blame. That\u2019s the last lie I tell for you this spring. Don\u2019t make me tell another.', 'neutral', NOR),
      N('He turns and walks back toward the steading, and does not look back once. His shoulders, going away into the fog, look older than you have ever seen them.'),
      T('He knew Cenwulf\u2019s face. He spoke English. He let him go. *Some debts you pay when you can.*'),
      T('What do you know, Father? What did you see that night, that you\u2019ve never once told me?'),
      G('ch3_end')
    ],

    /* =================================================================== PATH: BUY HIM */
    ch3_buy: [
      CS([
        { bg: 'steading_spring', fx: 'fog', camera: 'drift', fade: 'black', ambient: 'wind', music: 'title',
          caption: 'Morning. Mist lifting off the river. The steading going about its business: milking, smithing, mending the nets.' },
        { bg: 'steading_spring', camera: 'zoomIn', sfx: 'chain',
          caption: 'Sigtrygg sits on a stool outside the byre with his bronze scales and a pile of hack-silver, sorting the plunder of St. Cuthred\u2019s into shares.' }
      ]),
      B('steading_spring', 'none', 'drift'),
      A('wind'),
      N('He does not look up when your shadow falls across the scales.'),
      S('sigtrygg', 'You\u2019ve not slept. You\u2019ve got the face. Sit, if you\u2019re going to stand there.', 'neutral', NOR),
      S('player', 'I want to buy one of the thralls.', 'neutral', NOR),
      N('Now he looks up.'),
      S('sigtrygg', 'Which one?', 'neutral', NOR),
      S('player', 'The old man. The one from the gate-field. Asgeir\u2019s hay-fork.', 'neutral', NOR),
      N('Sigtrygg sets down the scales. Very carefully, so the pans do not swing.'),
      S('sigtrygg', 'Folkmar would give me ' + PRICE + ' for him, maybe, if I swore he could still row. It\u2019s a poor price. I\u2019d take it from my son.', 'neutral', NOR),
      IF({ min: { silver: PRICE } }, [
        C('Sigtrygg names the price: ' + PRICE + ' silver.', [
          { text: 'Pay him. Count the silver into the scale-pan.',
            effects: { silver: -PRICE },
            then: [
              N('You count it out, piece by piece, onto the bronze pan. A cut arm-ring. Three coins from Jorvik. A twist of a church candlestick. It is a great deal of silver for one old man. Sigtrygg watches every piece.')
            ] },
          { text: 'Offer him the Thor\u2019s hammer instead, and keep your silver.',
            if: { item: 'thor_hammer' },
            effects: { removeItem: 'thor_hammer', bond: { sigtrygg: -1 }, kin: -5, flag: 'ch3_hammer_traded' },
            then: [
              N('You lift the hammer over your head on its thong and hold it out over the scales.'),
              N('Sigtrygg does not take it. He looks at it hanging there between you, turning slightly in the wind, the iron his father wore at the Danevirke.'),
              S('sigtrygg', 'You\u2019d give me back my father\u2019s hammer. For an old Saxon.', 'hurt', NOR),
              N('A long silence. Then he takes it, and closes his big fist round it, and puts it inside his tunic without looking at it.'),
              S('sigtrygg', 'Keep your silver, then. You\u2019ll need it. I won\u2019t need this.', 'sad', NOR),
              T('I had the silver. I gave him the hammer anyway. I don\u2019t know why. Maybe because a man should pay for a thing like this with something that hurts.')
            ] }
        ])
      ], [
        N('You have ' + '{silver}' + ' silver. It is not enough. Sigtrygg sees it in your face before you say anything; he has been counting other men\u2019s silver for forty years.'),
        C('You don\u2019t have ' + PRICE + ' silver.', [
          { text: 'Pay ' + PRICE + ' silver.',
            requires: { min: { silver: PRICE } },
            requiresText: 'Needs ' + PRICE + ' silver',
            effects: { silver: -PRICE } },
          { text: 'Offer him the Thor\u2019s hammer.',
            if: { item: 'thor_hammer' },
            effects: { removeItem: 'thor_hammer', bond: { sigtrygg: -1 }, kin: -5, flag: 'ch3_hammer_traded' },
            then: [
              N('You lift the hammer over your head on its thong and hold it out over the scales.'),
              N('Sigtrygg does not take it. He looks at it hanging there between you, turning slightly in the wind, the iron his father wore at the Danevirke.'),
              S('sigtrygg', 'You\u2019d give me back my father\u2019s hammer. For an old Saxon.', 'hurt', NOR),
              N('A long silence. Then he takes it, and closes his big fist round it, and puts it inside his tunic without looking at it.'),
              S('sigtrygg', 'Done, then.', 'sad', NOR),
              T('It\u2019s the most precious thing I own. It\u2019s the most precious thing he ever gave me. I just sold it back to him for a Saxon he doesn\u2019t know I know.')
            ] },
          { text: 'Promise him your share of the next raid.',
            effects: { kin: -5, flag: 'ch3_owes_sigtrygg' },
            then: [
              S('player', 'I haven\u2019t got it. Not now. Take it from my share of the summer. The whole share, if you want.', 'neutral', NOR),
              S('sigtrygg', 'Your whole summer\u2019s share. For an old man who can\u2019t row.', 'neutral', NOR),
              N('He looks at you a long time. The look of a man adding up a sum, and getting an answer he does not like.'),
              S('sigtrygg', 'A man who sells his summer before it comes is a man in a hurry. I\u2019ll take it. I\u2019ll hold you to it.', 'neutral', NOR),
              T('He will, too. Sigtrygg forgets nothing he\u2019s owed. It\u2019s one of the things I\u2019ve always loved about him. Until now.')
            ] }
        ])
      ]),
      N('Sigtrygg gets up off the stool with a grunt and walks to the pen. He unlocks the gate himself. He goes in, among the captives, and comes out leading the old man by the chain on his collar, and puts the end of it in your hand.'),
      CS([
        { closeup: { id: 'sigtrygg', mood: 'neutral' }, who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'An old man with no teeth. What do you want with him?' },
        { closeup: { id: 'ulfr', mood: 'neutral' }, who: 'player', mood: 'neutral', lang: 'norse',
          text: 'He tells good stories.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral', detail: 'eyes' }, sfx: 'heartbeat', duration: 4000,
          caption: 'A pause. A little too long.' },
        { closeup: { id: 'sigtrygg', mood: 'sad' }, who: 'sigtrygg', mood: 'sad', lang: 'norse',
          text: '...Stories. Hm.' }
      ]),
      B('steading_spring', 'none', 'drift'),
      E({ flag: 'cenwulf_bought', oath: 1, trust: { cenwulf: 1 } }),
      N('Sigtrygg looks at Cenwulf. Properly, for the first time: the long grey beard, the gaunt face, the way the old man stands with his weight on the balls of his feet even now, even in a collar.'),
      N('Something passes across the jarl\u2019s face, too quick to name. Then it is gone, and he turns his back and goes back to his scales.'),
      S('sigtrygg', 'Take him off my land before Folkmar comes. I don\u2019t want to explain to a Frisian why I\u2019m one thrall short.', 'neutral', NOR),
      T('He didn\u2019t ask what stories. He always asks. He\u2019s the most curious man I know about everything that isn\u2019t that night.'),
      CS([
        { bg: 'steading_spring', fx: 'fog', camera: 'panLeft', fade: 'black', sfx: 'chain',
          caption: 'Down at the river, where the willows hide them from the steading, Ulfr sets the collar on a flat stone and strikes the rivet out with the back of his axe.' },
        { closeup: { id: 'cenwulf_old', mood: 'sad' }, sfx: 'shield_hit',
          caption: 'Three blows. The iron splits and falls in the mud. Cenwulf puts his hand to his bare throat and stands very still.' },
        { closeup: { id: 'cenwulf_old', mood: 'smile' }, who: 'cenwulf_old', mood: 'smile', lang: 'english',
          text: 'Bought and paid for by my own lord\u2019s son. There\u2019s a story for the alehouse. They\u2019ll never believe it.' }
      ]),
      B('steading_spring', 'fog', 'drift'),
      S('cenwulf_old', 'The grey one. Your Danish father.', 'neutral', ENG),
      S('player', 'Sigtrygg.', 'neutral', ENG),
      S('cenwulf_old', 'Sigtrygg. Aye. I know him. I didn\u2019t know his name, but I know him. He was in the hall that night, lad. Standing behind the one with the scarred eye.', 'neutral', ENG),
      S('player', 'He carried me out of the fire. He saved my life.', 'neutral', ENG),
      S('cenwulf_old', 'Did he. Then God bless him for it, and I mean that.', 'neutral', ENG),
      S('cenwulf_old', 'But ask yourself one day, when you\u2019re ready, why a gate gets opened. And who it gets opened *for*.', 'sad', ENG),
      T('*Who it gets opened for.* Hrolf. The Danes. All of them. Sigtrygg too. I\u2019ve always known that. I\u2019ve always known that and not known it, both at once.'),
      N('He grips your forearm, warrior to warrior, the old way. His fingers are like iron roots.'),
      S('cenwulf_old', 'I\u2019ll find the others. Your father\u2019s men. Some of us are still alive.', 'neutral', ENG),
      S('cenwulf_old', 'When you come home, Aldric, and you will, we\u2019ll be waiting.', 'smile', ENG),
      CS([
        { bg: 'steading_spring', fx: 'fog', camera: 'zoomOut', sfx: 'footstep',
          caption: 'He walks away south along the river-path, an old man with a hay-fork stride and nothing in his hands, into the morning mist.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, fade: 'out',
          caption: 'The first Oath-Token. One of Eadwulf\u2019s men, sworn again, to Eadwulf\u2019s son.' }
      ]),
      G('ch3_end')
    ],

    /* =================================================================== PATH: LEAVE HIM */
    ch3_leave: [
      B('slave_pen_night', 'fog', 'drift'),
      A('night'),
      M('sorrow'),
      N('You go back to the pen one more time, before dawn, with the tally-stick. You tell yourself it is to finish the count.'),
      N('Cenwulf is awake in his corner. When the lantern comes round the byre, he sits up straight, and his whole ruined face lights up like a boy\u2019s, because he thinks you have come for him.'),
      N('You make the last notch on the stick. You do not open the gate. You do not look at him.'),
      N('You see him understand. You see it go out of his face, all of it, all at once, like a lamp blown out.'),
      T('Fifteen years. I\u2019m a Dane. I\u2019m Sigtrygg\u2019s son. If I start opening gates for every Saxon who knew my name, where does it end?'),
      T('That\u2019s what I tell myself. It sounds better in my head than it will ever sound out loud.'),
      N('You turn to go.'),
      S('cenwulf_old', 'Your father would\u2019ve—', 'angry', ENG),
      N('He stops himself. You hear him stop. You hear the breath go out of him.'),
      S('cenwulf_old', 'No. Go on, then, Dane.', 'sad', ENG),
      E({ flag: 'cenwulf_sold' }),
      N('You go on.'),
      C('Two days later, on the spring tide, the Frisian ship comes up the river.', [
        { text: 'Go down to the landing and watch.',
          effects: { flag: 'ch3_left_cenwulf_watched' },
          then: [
            CS([
              { bg: 'steading_spring', fx: 'fog', camera: 'zoomIn', fade: 'black', ambient: 'wind', sfx: 'horn',
                caption: 'Morning. A fat-bellied Frisian trading ship ties up at Sigtrygg\u2019s landing, low and broad, with a high stern and a red-and-white sail furled on the yard.' },
              { bg: 'steading_spring', camera: 'panRight', sfx: 'chain',
                caption: 'Folkmar the Frisian walks the line of captives with Sigtrygg beside him, pinching arms, peering at teeth, arguing every price.' },
              { closeup: { id: 'cenwulf_old', mood: 'sad' }, sfx: 'chain',
                caption: 'The old man from the gate-field is last in the line. Folkmar looks at him and laughs, and says something in Frisian, and Sigtrygg shrugs.' },
              { bg: 'longship_sea_day', camera: 'zoomOut', sfx: 'splash',
                caption: 'They take him anyway. A thrall thrown into the bargain. He walks up the plank onto the Frisian ship without being pushed.' },
              { closeup: { id: 'cenwulf_old', mood: 'neutral', detail: 'eyes' },
                caption: 'At the top of the plank he turns and looks back once, at the landing. At the Danes. At one Dane in particular.' },
              { bg: 'longship_sea_day', camera: 'panLeft', fade: 'out', ambient: 'sea',
                caption: 'Then the oars come out, and the Frisian ship swings out into the current, and goes away down the river toward the sea.' }
            ]),
            B('steading_spring', 'none', 'drift'),
            T('He didn\u2019t look angry. He looked like a man looking at a grave. My grave. The second one he\u2019s stood over.'),
            T('*They told us you burned with the hall.* Maybe I did. Maybe that\u2019s the truth of it, and the man standing on this landing is just something the Danes made out of the ash.')
          ] },
        { text: 'Stay away from the landing. Take the *Sea-Wolf* out to check her seams.',
          then: [
            N('You take the *Sea-Wolf* out onto the river with Kolbeinn and four of the crew, and spend the morning checking seams that do not need checking, as far upstream as the river goes.'),
            N('When you come back in the afternoon, the Frisian ship has gone, and the pen is empty, and the gate stands open, and somebody is already raking out the old straw.'),
            T('I didn\u2019t watch. That\u2019s not the same as not knowing. I keep waiting for it to feel like the same thing.')
          ] }
      ]),
      E({ quest: { id: 'ch3_cenwulf', title: 'The Old Man in Chains', status: 'failed', text: 'You left Cenwulf, your father\u2019s shield-man, in the pen. Folkmar the Frisian took him across the sea with the other captives from St. Cuthred\u2019s. Somewhere, perhaps, he is still alive.' } }),
      G('ch3_end')
    ],

    /* =================================================================== CLOSE */
    ch3_end: [
      CS([
        { bg: 'steading_spring', fx: 'fog', camera: 'drift', fade: 'black', ambient: 'wind', music: 'sorrow',
          caption: 'Dawn. The river shore below Sigtrygg\u2019s steading. Grey water, grey mist, the first birds.' },
        { bg: 'steading_spring', fx: 'fog', camera: 'zoomIn',
          caption: 'Ulfr sits on the upturned hull of an old boat at the water\u2019s edge, with the tally-stick across his knees, looking north.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' },
          caption: 'North, up the coast, three days\u2019 sail. A fist of black rock above the sea. A hall that has never fallen. Except once.' }
      ]),
      B('steading_spring', 'fog', 'drift'),
      A('wind'),
      T('Haldwick. I haven\u2019t let myself say it, even in my head, for years. It\u2019s like pressing on a bruise to see if it still hurts.'),
      T('It still hurts.'),
      T('Somewhere up there, in Father\u2019s hall, in Father\u2019s chair, sits the man who wept in the ashes and paid for my mass. And beside him, in green silk, a girl who laughs like Mother did.'),
      IF({ flag: 'cenwulf_sold' }, [
        T('And somewhere on the grey sea, an old man in a collar who knew my name, going east on a Frisian ship because I couldn\u2019t find it in me to open a gate.'),
        E({ name: -1 }),
        T('Ulfr, then. That\u2019s what I chose. I should be glad. It\u2019s so much easier.')
      ], [
        T('And somewhere to the south, an old man on a road, going to find the others. A dozen old spears. Scattered like seed. *We\u2019ll be waiting.*'),
        T('For what? For Aldric of Haldwick to come home? Aldric is a scar on a Dane\u2019s hand. Aldric is a name an old man says in the dark.'),
        T('...Then why did it feel like coming up for air, when he said it?')
      ]),
      T('Who opened the gate? Someone Father trusted. Someone with a silver ring on his hand.'),
      T('Fifteen years I\u2019ve been asking that in my sleep. Now I\u2019m awake, and I\u2019m asking it in daylight. And I don\u2019t think I can stop.'),
      CS([
        { bg: 'steading_spring', fx: 'fog', camera: 'zoomOut', sfx: 'footstep',
          caption: 'Up on the rise behind the shore, at the corner of the byre, a broad grey figure stands in the mist with his arms folded.' },
        { closeup: { id: 'sigtrygg', mood: 'sad' },
          caption: 'Sigtrygg the Grey. He has been standing there a long time. He does not come down. He does not call out.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral', detail: 'eyes' },
          caption: 'He watches his son look north. And there is something in his face that nobody on the steading has ever seen there. It might be fear.' },
        { bg: 'steading_spring', fx: 'fog', camera: 'drift', fade: 'out',
          caption: 'Then he turns, and goes back up to the hall, and when Ulfr looks round, there is nobody there at all.' }
      ]),
      E({ quest: questPostern('active', POSTERN_TEXT) }),
      IF({ flag: 'cenwulf_freed' }, [
        E({ quest: { id: 'ch3_cenwulf', title: 'The Old Man in Chains', status: 'done', text: 'You freed Cenwulf, your father\u2019s shield-man, from Sigtrygg\u2019s pen and set him on the road south to find the rest of Eadwulf\u2019s scattered men. \u201cWhen you come home, Aldric, we\u2019ll be waiting.\u201d' } })
      ]),
      IF({ flag: 'cenwulf_bought' }, [
        E({ quest: { id: 'ch3_cenwulf', title: 'The Old Man in Chains', status: 'done', text: 'You bought Cenwulf, your father\u2019s shield-man, from Sigtrygg, struck off his collar, and set him on the road south to find the rest of Eadwulf\u2019s scattered men. Sigtrygg did not ask why. \u201cStories. Hm.\u201d' } })
      ]),
      N('Spring comes on fast after that. The fields go green. The lambs grow fat. And in Jorvik, men say, the jarls of the Great Army are sending out the war-arrow for a Thing at midsummer, to decide whether the spring of 883 will be the spring they take Wessex.'),
      T('Spring at the steading. Time to put my house in order. Before the Thing. Before whatever comes after it.'),
      G('hub_spring')
    ]
  });

  Game.registerChapter({ id: 'ch3', act: 'Act I: The Wolf', number: 3, title: 'The Old Man in Chains', start: 'ch3_start' });
})();
