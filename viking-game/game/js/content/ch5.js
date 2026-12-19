/* The Wolf of Two Bloods: CHAPTER 5 "The Ford at Ashby Ridge" and the END OF ACT I
 * Late summer 883. The Great Army marches south to the Mercian border. A burned village,
 * a captured Saxon scout, Hrolf's orders, and a long night in camp before the battle.
 * At the ford, Hrolf's men step back and leave Ulfr alone in the shield-wall.
 * He wakes as a prisoner of Beornoth, a gruff thegn of Wessex. END OF ACT I.
 * Scenes: ch5_* and act1_end  ·  act1_end is the 'end' node for Act I.
 * Content only: this file registers scenes and the chapter, nothing else runs at load.
 * Canonical flags set here: eydis_saw_betrayal (needs bond.eydis >= 2), captured_by_beornoth.
 * New flags used here (all prefixed ch5_):
 *   ch5_translate_true, ch5_translate_kind, ch5_translate_wicked       Eydis and Wynstan on the road
 *   ch5_village_saved, ch5_village_claimed, ch5_village_left           the burned village
 *   ch5_scout_true, ch5_scout_soft                                     how you translated the scout
 *   ch5_spared_scout, ch5_scout_died                                 the scout Cuthwine's fate
 *   ch5_warned_hrolf, ch5_asked_sigtrygg_wall                          your answer to Hrolf's orders
 *   ch5_did_eydis, ch5_did_wynstan, ch5_did_sigtrygg, ch5_did_river     camp conversations
 *   ch5_eydis_night, ch5_eydis_close                                   the night with Eydis
 *   ch5_wynstan_name_aldric, ch5_wynstan_name_ulfr, ch5_wynstan_name_both   the name for Wynstan's book
 *   ch5_sigtrygg_almost, ch5_hammer_returned                           Sigtrygg's almost-confession
 *   ch5_spoke_across_river                                             talked to the Saxon sentry
 *   ch5_battle_odin, ch5_battle_prayer, ch5_battle_both                the cry before the wall
 *   ch5_held_long (>= 40s), ch5_held_mid (>= 20s), ch5_held_short       how long you held after the collapse
 *   ch5_told_beornoth_aldric, ch5_told_beornoth_ulfr, ch5_told_beornoth_silent   your name to Beornoth
 *   ch5_named_hrolf                                                    told Beornoth that Hrolf betrayed you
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
  var GRIM = 'Grim';
  var CUTHWINE = 'Cuthwine';
  var SENTRY = 'Saxon Sentry';
  var SAEBALD = 'Saebald';
  var OLDWOMAN = 'Old Woman';

  /* How long the player held the line after Hrolf's men stepped back (from the shield-wall result). */
  function held(sec) {
    return function () {
      var r = Game.Runner && Game.Runner.lastMiniResult;
      var s = (r && r.data && typeof r.data.survivedSec === 'number') ? r.data.survivedSec : 0;
      return s >= sec;
    };
  }

  /* Everything after the shield-wall: the same for every result ('betrayed' is the scripted one;
   * 'win' and 'lose' are handled the same way defensively). */
  function afterWall() {
    return [
      IF(held(40), [
        E({ crown: 15, flag: 'ch5_held_long' })
      ], [
        IF(held(20), [
          E({ crown: 10, flag: 'ch5_held_mid' })
        ], [
          E({ crown: 5, flag: 'ch5_held_short' })
        ])
      ]),
      IF({ min: { bond_eydis: 2 } }, [
        E({ flag: 'eydis_saw_betrayal' }),
        CS([
          { bg: 'ashby_ford', fx: 'dust', camera: 'panRight', sfx: 'heartbeat', fade: 'red',
            caption: 'Two shields down the line, Eydis turns her head at the wrong moment. Or the right one.' },
          { closeup: { id: 'eydis', mood: 'shock', detail: 'eyes' }, sfx: 'heartbeat', duration: 4200,
            caption: 'She sees it. Hrolf\u2019s ravens lowering their shields. Stepping back up the ford, in good order, together, without a horn. Grim looking straight at her brother\u2019s back as he goes.' },
          { closeup: { id: 'eydis', mood: 'angry' }, who: 'eydis', mood: 'angry', lang: 'norse',
            text: 'HROLF! That was no rout! You bastards, you STEPPED BACK! I SAW YOU!' }
        ])
      ], [
        CS([
          { bg: 'ashby_ford', fx: 'dust', camera: 'panLeft', sfx: 'shield_hit',
            caption: 'Two shields down the line, Eydis is locked blade to blade with a Saxon twice her weight, her painted serpent hammered half to splinters. She never turns her head.' },
          { closeup: { id: 'eydis', mood: 'angry' },
            caption: 'All she will ever know is that the right of the line broke. Lines break. That is what she will be told, and she will have no reason not to believe it.' }
        ])
      ]),
      G('ch5_collapse')
    ];
  }

  Game.registerScenes({

    /* =================================================================== OPENING: THE MARCH */
    ch5_start: [
      { t: 'chapter', act: 'Act I: The Wolf', title: 'The Ford at Ashby Ridge', subtitle: 'The wall',
        place: 'The Mercian border', year: '883' },
      E({ playerName: 'Ulfr', playerAge: 'adult' }),
      M('battle'),
      A('wind'),
      CS([
        { bg: 'army_march', fx: 'dust', camera: 'panRight', fade: 'in', sfx: 'horn',
          caption: 'The Great Army goes south down the old Roman road: a river of men and horses and carts four miles long, under a cloud of its own dust.' },
        { bg: 'army_march', fx: 'dust', camera: 'drift', sfx: 'drum',
          caption: 'Eight thousand spears. Banners of every jarl in Northumbria. Behind the fighting men, the tail: wives, children, thralls, smiths, cattle, priests of Odin with their sacred wagons, and the merchants who follow every army like gulls.' },
        { closeup: { id: 'hrolf', mood: 'neutral' },
          caption: 'Hrolf\u2019s ravens ride at the head. They always do. Where the road forks, they are the ones who choose.' },
        { bg: 'burning_farmstead', fx: 'smoke', camera: 'zoomIn', ambient: 'fire', sfx: 'fire_whoosh',
          caption: 'Behind the outriders, the farms burn. A barn. A mill. A wooden church with its bell still ringing as the roof goes in.' },
        { bg: 'burning_farmstead', fx: 'ash', camera: 'panLeft',
          caption: 'Every day the smoke goes up ahead of the Army like a signal: *we are coming*. Every night the sky to the south is red with somebody\u2019s harvest.' },
        { bg: 'army_march', fx: 'dust', camera: 'zoomOut', sfx: 'arrow',
          caption: 'And over the column, every day, from the Humber to the Trent, the ravens. A black cloud of them, following the Army south, patient as priests. They know what armies are for.' },
        { bg: 'longship_sea_day', fx: 'fog', camera: 'panRight', sfx: 'splash', ambient: 'sea',
          caption: 'They cross the Trent on a bridge of boats lashed together, a thousand men at a time, and on the far bank the land is Mercian, and the Mercians have fled.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'eyes' },
          caption: 'Ulfr marches in Sigtrygg\u2019s column, with his shield on his back and a war-arrow\u2019s worth of thoughts in his head, and watches the smoke, and watches Hrolf.' },
        { bg: 'army_march', fx: 'dust', camera: 'zoomIn', sfx: 'horn', fade: 'out',
          caption: 'On the ninth day the scouts come back at a gallop. The West Saxon fyrd is waiting at a ford on the Mercian border, on a ridge above the river. A place called Ashby.' }
      ]),
      G('ch5_road')
    ],

    /* ------------------------------------------------------------- on the road */
    ch5_road: [
      B('army_march', 'dust', 'drift'),
      A('wind'),
      M('feast'),
      IF({ flag: 'horse_sacrificed' }, [
        N('You march on foot. Your warhorse is bones in the sacred grove, and Sigtrygg has no horse to spare, so you walk with the spearmen and the thralls and eat their dust. Your feet have opinions about Odin.')
      ], [
        N('You lead your horse more than you ride it. The road is choked, and the horse is tired, and it is easier to walk beside your crew than to sit above them in the dust.')
      ]),
      N('Eydis walks on your left, with her painted shield slung on her back and a sprig of meadowsweet stuck in her braid that she picked from a burning farm. Wynstan walks on your right, with his habit hitched up to his knees and his sandals in his hand.'),
      IF({ flag: 'wynstan_thrall' }, [
        N('He carries two sacks of barley on a yoke across his shoulders, as a baggage-thrall should. He has been composing a psalm about the yoke for three days. It is up to forty verses. It does not rhyme in any language.')
      ]),
      S('wynstan', 'Nine days. My feet have become a relic. Somebody should build a shrine to them. *Here lie the feet of Brother Wynstan, martyred on the Roman road by heathen marching.*', 'neutral', ENG),
      S('eydis', 'What\u2019s the monk whining about now?', 'neutral', NOR),
      S('player', 'His feet.', 'neutral', NOR),
      S('eydis', 'Tell him to put his shoes on, then. He\u2019s been carrying them for nine days like a pair of dead rabbits.', 'neutral', NOR),
      S('wynstan', 'What did she say? She said something about me. She always says something about me. She does a sort of sneer at the end.', 'neutral', ENG),
      C('Eydis and Wynstan are both looking at you, waiting for you to translate.', [
        { text: 'Translate it honestly.',
          effects: { flag: 'ch5_translate_true' },
          then: [
            S('player', 'She says put your shoes on. You\u2019ve been carrying them for nine days like a pair of dead rabbits.', 'neutral', ENG),
            S('wynstan', 'They\u2019re *sandals*. They\u2019re my *good* sandals. The abbot gave them to me at my profession. I\u2019m not wearing them on a road full of Danish horse-dung.', 'angry', ENG),
            S('player', 'He says they\u2019re his good shoes and he won\u2019t get dung on them.', 'neutral', NOR),
            N('Eydis looks at the monk, and at the sandals, and at the monk\u2019s black, bleeding, dung-caked feet. She laughs so hard she has to stop walking.'),
            S('eydis', 'Oh, I like him. Gods help me. I actually like him.', 'smile', NOR),
            E({ bond: { eydis: 1 }, trust: { wynstan: 1 } })
          ] },
        { text: 'Translate it kindly.',
          effects: { flag: 'ch5_translate_kind' },
          then: [
            S('player', 'She says she\u2019s worried about your feet and you should look after them.', 'neutral', ENG),
            S('wynstan', '...Does she? Really? That\u2019s rather sweet of her. I misjudged her. Tell her thank you. Tell her God sees her kindness.', 'smile', ENG),
            S('player', 'He says thank you, and his god can see you.', 'neutral', NOR),
            S('eydis', 'His god can *what?* Tell him to tell his god to stop looking at me.', 'shock', NOR),
            S('player', 'She says you\u2019re welcome.', 'smile', ENG),
            T('Two tongues. Two people. And somewhere in the gap between them, I can make them like each other. I wish it worked on armies.'),
            E({ trust: { wynstan: 1 } })
          ] },
        { text: 'Translate it wickedly.',
          effects: { flag: 'ch5_translate_wicked' },
          then: [
            S('player', 'She says she\u2019s never seen such beautiful feet on a man, and when the war\u2019s over she wants to marry them.', 'smile', ENG),
            S('wynstan', '...I\u2019m a monk.', 'shock', ENG),
            S('player', 'I told her. She says the feet aren\u2019t.', 'smile', ENG),
            N('Wynstan goes red from his tonsure to his collar and walks the next mile very fast, on the far side of the road. Eydis watches him go with deep suspicion.'),
            S('eydis', 'What did you say to him?', 'neutral', NOR),
            S('player', 'That you\u2019ll kill him if he doesn\u2019t keep up.', 'neutral', NOR),
            S('eydis', 'Good. That\u2019s true.', 'smile', NOR),
            IF({ flag: 'ch2_translated_wicked' }, [
              T('I did this to them on the beach at St. Cuthred\u2019s too. One day they\u2019re going to learn each other\u2019s tongues, and on that day I\u2019m a dead man.')
            ])
          ] }
      ]),
      N('By afternoon the road comes down off the wolds into a green valley, and there is a village at the bottom of it. Or there was.'),
      G('ch5_village')
    ],

    /* ------------------------------------------------------------- the burned village */
    ch5_village: [
      B('border_village', 'smoke', 'zoomIn'),
      A('fire'),
      M('sorrow'),
      CS([
        { bg: 'border_village', fx: 'smoke', camera: 'zoomIn', sfx: 'fire_whoosh',
          caption: 'Eleven houses and a church, in a ring around a green. Hrolf\u2019s outriders came through at dawn. Now there are eleven black squares and the stump of a tower.' },
        { bg: 'border_village', fx: 'ash', camera: 'panLeft',
          caption: 'Dead pigs in the lane. A cart on its side. A child\u2019s wooden horse, on its back, in the middle of the green, as if somebody had put it down for a moment and meant to come back.' },
        { bg: 'border_village', fx: 'ash', camera: 'drift',
          caption: 'The Army flows round the village like a river round a rock, and does not look at it, and goes on.' }
      ]),
      B('border_village', 'smoke', 'drift'),
      N('Sigtrygg\u2019s column halts to water the horses at the village well. You go to the well with the buckets. And from the ruin of the church, from under the fallen roof-beams, you hear something.'),
      N('A child. Crying, very quietly, the way children cry when somebody has their hand over their mouth.'),
      N('You go to look. So, from the other side of the green, does Grim, with two of Hrolf\u2019s men and a rope.'),
      N('Under the beams, in the wreck of the chancel, there is an old woman crouched over a girl of six or seven, with her hand over the girl\u2019s mouth. Both of them are black with soot. The old woman looks up at you, at your Danish mail, at your Danish axe, and her face does not even change. She has stopped expecting anything else.'),
      AS('saxon_villager', OLDWOMAN, 'Holy Mary. Holy Mary, mother of God, pray for us sinners, now and at the hour...', 'sad', ENG),
      AS('dane_warrior', GRIM, 'Two more. An old one and a little one. The little one\u2019s worth something in Dublin. Hold the old one while I get the rope on her.', 'neutral', NOR),
      T('A girl of six, in the wreck of a church, with an old woman praying over her in my mother\u2019s tongue. I have seen this before. I was the one under the table.'),
      IF({ flag: 'knows_leofrun_alive' }, [
        T('Leofrun was four. Somebody carried her out of the fire. Nobody ever told me who.')
      ]),
      C('Grim is uncoiling his rope. The old woman is praying. The girl is staring at you.', [
        { text: 'Tell Grim in Norse they have the coughing sickness. Tell them in English to run.',
          effects: { folk: 8, army: -2, flag: 'ch5_village_saved' },
          then: [
            S('player', 'Stay back, Grim. Look at them. Look at the old one\u2019s mouth. That\u2019s the coughing sickness. Half the villages on the Trent have it. Why do you think the Mercians ran?', 'neutral', NOR),
            N('Grim stops. He looks at the old woman, who is, in fact, coughing, because she has been breathing smoke since dawn.'),
            AS('dane_warrior', GRIM, '...The coughing sickness.', 'shock', NOR),
            S('player', 'Touch them and you\u2019ll be coughing blood by the Thames. Your choice.', 'neutral', NOR),
            N('Grim takes a long step backwards. His two men take two.'),
            N('You turn to the old woman and say, low, in English, without changing your face at all:'),
            S('player', 'Don\u2019t be afraid. When we\u2019re gone, go west, into the woods, away from the road. Keep away from the ford at Ashby. There\u2019s going to be a battle. God keep you.', 'neutral', ENG),
            N('The old woman stares at you as if one of the burned beams had spoken. Then she seizes your hand and kisses it, and you pull it away before Grim can see.'),
            AS('saxon_villager', OLDWOMAN, 'God keep *you*, whoever you are. God keep you, lad.', 'sad', ENG),
            AS('dane_warrior', GRIM, 'Leave them. Leave them for the crows. Plague-cattle.', 'angry', NOR),
            T('Two tongues. In one I lie to a Dane, and in the other I tell the truth to a Saxon, and both of them believe me. Grim will tell Hrolf. Let him.')
          ] },
        { text: 'Claim them as your own captives. Sigtrygg’s, not Hrolf’s.',
          requires: { min: { kin: 10 } }, requiresText: 'Requires Kin: Trusted',
          effects: { folk: 4, kin: 2, army: -3, flag: 'ch5_village_claimed' },
          then: [
            S('player', 'I found them first. They\u2019re mine. Sigtrygg\u2019s household claims them.', 'neutral', NOR),
            AS('dane_warrior', GRIM, 'You found them first? I\u2019ve been walking toward this church since the well.', 'angry', NOR),
            S('player', 'Then you walk slowly. Take it to Hrolf if you like. Tell him Sigtrygg\u2019s son took an old woman off you in a burned church. He\u2019ll laugh at you for a week.', 'neutral', NOR),
            N('Grim weighs it. Then he spits in the ashes and coils his rope, and goes.'),
            N('You give the old woman and the girl to Sigtrygg\u2019s cook-women at the baggage-carts, with orders to feed them and let no one touch them. Three days later, on the night before the battle, the two of them are gone from the carts. Nobody saw them go. Nobody looked very hard.'),
            T('Sigtrygg\u2019s name did that. Sigtrygg\u2019s name opens doors I can\u2019t open with my own. I wonder how long that lasts, now.')
          ] },
        { text: 'Look away. It isn’t your village. It isn’t your war.',
          effects: { army: 3, folk: -5, name: -1, flag: 'ch5_village_left' },
          then: [
            N('You turn your back on the church, and go back to the well, and draw the water, and carry the buckets to the horses.'),
            N('Behind you, the old woman stops praying. You hear the rope. You hear the girl begin to scream, properly now, with nobody\u2019s hand over her mouth, in English, for her mother.'),
            N('You water the horses. Every one of them. Slowly. It takes a long time.'),
            T('It isn\u2019t my village. It isn\u2019t my war. I\u2019m a Dane. I\u2019ve walked past this all my life.'),
            T('*Every one of them was somebody\u2019s Leofrun.* Who said that? Was it me? It sounds like something a better man would say.')
          ] }
      ]),
      IF({ flag: 'wynstan_joined' }, [
        N('When the column moves on, Wynstan walks backwards for a hundred paces, looking at the church, with his lips moving.'),
        IF({ flag: 'ch5_village_saved' }, [
          S('wynstan', 'I didn\u2019t understand a word you said to the big one. But I understood what you said to her. *Keep away from the ford at Ashby.* You\u2019re warning the Saxons, now?', 'neutral', ENG),
          S('player', 'I\u2019m warning an old woman.', 'neutral', ENG),
          S('wynstan', 'Ah. Of course. That\u2019s entirely different. Do let me know when you work out what the difference is.', 'smile', ENG),
          E({ trust: { wynstan: 1 } })
        ]),
        IF({ flag: 'ch5_village_left' }, [
          S('wynstan', 'Requiem aeternam dona eis, Domine. For the ones in the ashes. And for the ones with the rope, if You can stand to.', 'sad', ENG),
          N('He does not say anything to you. He does not have to.'),
          E({ trust: { wynstan: -1 } })
        ])
      ]),
      G('ch5_scout')
    ],

    /* ------------------------------------------------------------- the captured scout */
    ch5_scout: [
      B('army_march', 'dust', 'zoomIn'),
      A('crowd'),
      M('tension'),
      N('Two days from the ford. Hrolf\u2019s outriders come in at dusk with a prisoner dragged behind a horse on a rope: a Saxon scout, caught in a hazel-wood watching the road. He is young, nineteen or twenty, with a bloody nose and a West Saxon accent and nothing in his eyes but hate.'),
      N('They throw him down in front of Hrolf\u2019s fire. And Hrolf looks round the circle of faces until he finds yours.'),
      S('hrolf', 'Sigtrygg\u2019s son. Come here. You\u2019re our tongue in Wessex. Ask the pig where the West Saxon fyrd is, and how many, and who leads it.', 'neutral', NOR),
      T('*Every army needs a Saxon. To tell us what the Saxons are saying.* He said that to me once. He meant it as a joke. It\u2019s not a joke tonight.'),
      S('player', 'What\u2019s your name?', 'neutral', ENG),
      AS('saxon_warrior', CUTHWINE, '...Cuthwine. Cuthwine son of Wigmund. And you talk like a Northumbrian, Dane. Like a man from up north. Who taught you?', 'angry', ENG),
      S('player', 'Never mind who taught me. Where\u2019s the fyrd, Cuthwine? How many?', 'neutral', ENG),
      AS('saxon_warrior', CUTHWINE, 'Where\u2019s the fyrd? On the ridge above Ashby ford, waiting for you. Three shires of it. Beornoth holds the ford, and Beornoth has never lost a ford in his life.', 'angry', ENG),
      AS('saxon_warrior', CUTHWINE, 'And the king\u2019s coming up behind him with his hearth-troop. You\u2019ll all drown in the Ashby. Every one of you heathen dogs. Tell him that. Tell him in his dog-tongue.', 'angry', ENG),
      S('hrolf', 'Well? What does the pig say?', 'neutral', NOR),
      C('Hrolf is waiting. Every man at his fire is waiting.', [
        { text: 'Tell Hrolf exactly what he said.',
          effects: { army: 5, flag: 'ch5_scout_true' },
          then: [
            S('player', 'His name is Cuthwine. The fyrd is on the ridge above Ashby ford: three shires. A thegn called Beornoth holds the ford, and he\u2019s never lost one. The king is coming up behind with his hearth-troop.', 'neutral', NOR),
            S('player', 'And he says we\u2019ll all drown in the river. In fewer words than that.', 'neutral', NOR),
            S('hrolf', 'Beornoth. I know that name. A bull of a man. He held the Thames crossing against Thorgils Sea-Hawk\u2019s ships for a whole day, and Thorgils went home with half his crews.', 'neutral', NOR),
            S('hrolf', 'Good. I wanted a bull. Bulls charge.', 'smile', NOR),
            T('Every word true. And every word will kill Saxons at that ford. I told him because it was true, and because if I lied he\u2019d have found out, and because I\u2019m a Dane. I tell myself those are three reasons. They might be one.')
          ] },
        { text: 'Tell him the truth, but leave out the king.',
          effects: { flag: 'ch5_scout_soft', crown: 3 },
          then: [
            S('player', 'His name is Cuthwine. The fyrd is on the ridge above Ashby ford. Three shires. A thegn called Beornoth holds it, and he\u2019s never lost a ford.', 'neutral', NOR),
            S('hrolf', 'And the king?', 'neutral', NOR),
            S('player', 'He doesn\u2019t know where the king is. He\u2019s a scout, not a bishop.', 'neutral', NOR),
            N('Hrolf looks at the scout. Then at you. For a long moment, the only sound is the fire.'),
            S('hrolf', 'He said a great deal for a man who doesn\u2019t know where the king is.', 'neutral', NOR),
            S('player', 'Saxons talk. Mostly about how we\u2019ll all drown.', 'neutral', NOR),
            N('Some of the men laugh. Hrolf lets them. He does not laugh himself.'),
            T('If the West Saxon king is coming up behind the fyrd, and Hrolf doesn\u2019t know it, then Hrolf walks into a trap at Ashby. I don\u2019t know if I just betrayed the Army, or saved Wessex, or neither. I just didn\u2019t want to give him everything.')
          ] }
      ]),
      S('hrolf', 'Hang him from that oak. Facing south, so his friends can see him in the morning.', 'neutral', NOR),
      N('Two of Hrolf\u2019s men haul the scout up by the arms. He understands the gesture, if not the words. He does not beg. He spits at Hrolf\u2019s boots, and misses, and the men laugh.'),
      AS('saxon_warrior', CUTHWINE, 'Christ have mercy on my soul. And the devil take every one of yours.', 'angry', ENG),
      C('They are walking him to the oak. The rope is already over the branch.', [
        { text: '“Hold. He knows the fords. Keep him alive to guide us.”',
          effects: { folk: 3, army: -2, flag: 'ch5_spared_scout' },
          then: [
            S('player', 'Hold. Hrolf, he knows every ford on this river. Every bog, every hazel-wood. A dead scout\u2019s worth nothing. A living one can walk at the front of the column and show us where the ground is soft.', 'neutral', NOR),
            S('hrolf', 'And when he walks us into a bog?', 'neutral', NOR),
            S('player', 'Then I\u2019ll cut his throat myself, in front of the whole Army.', 'neutral', NOR),
            N('Hrolf considers you, and the scout, and the oak, the way a man considers three dice before he picks one up.'),
            S('hrolf', 'Keep him, then. Your Saxon. Feed him yourself. If he runs, it\u2019s your throat instead of his.', 'smile', NOR),
            N('They throw the scout down at your feet like a sack. You take the rope from his neck and tie his wrists with it instead, and walk him back to Sigtrygg\u2019s fires.'),
            AS('saxon_warrior', CUTHWINE, 'Why? Why would a Dane do that?', 'shock', ENG),
            S('player', 'Eat. Sleep. Don\u2019t talk to anyone. And tomorrow night, when the camp\u2019s asleep, you\u2019ll find this knot is badly tied.', 'neutral', ENG),
            N('The next morning, the scout\u2019s place by the fire is empty and the rope is lying in the grass, neatly cut. You tell Hrolf\u2019s man that the Saxon must have chewed through it. Grim looks at the clean edge of the cut, and at you, and walks away to tell his master.'),
            T('Cuthwine son of Wigmund. Back over the river by now, to Beornoth on his ridge, telling him a Dane talked like a Northumbrian and cut him loose. I hope he lives. I hope he doesn\u2019t stand in front of me in the wall.')
          ] },
        { text: '(Say nothing. Let them hang him.)',
          effects: { army: 2, flag: 'ch5_scout_died' },
          then: [
            N('You say nothing. They hang him from the oak, facing south. It takes a long time, because Hrolf\u2019s men are not good at it and do not care to be.'),
            N('The Army eats its supper under him. In the morning, the ravens have found him.'),
            T('Cuthwine son of Wigmund. He asked who taught me to talk like a Northumbrian. My father did. My father would have cut him down.'),
            T('I\u2019m not my father. I\u2019m not anyone\u2019s father\u2019s son tonight. I\u2019m just tired.')
          ] },
        { text: '“Give him a clean death at least. A sword, not a rope.”',
          effects: { army: 1, folk: 1, flag: 'ch5_scout_died' },
          then: [
            S('player', 'Not the rope. He was caught with a spear in his hand, watching the road, like any of us would be. Give him a sword.', 'neutral', NOR),
            S('hrolf', 'A sword. For a Saxon pig. Sigtrygg\u2019s son wants to give a Saxon pig a warrior\u2019s death.', 'smile', NOR),
            S('hrolf', 'Do it yourself, then. Since you\u2019re so fond of them.', 'smile', NOR),
            N('He holds out his own sword, hilt first, and the whole fire watches to see what you will do.'),
            N('You take it. You tell Cuthwine in English to kneel and say his prayers. He looks at you for a long moment, then kneels, and says them, fast and clear, and at the *amen* you do it, once, cleanly, the way Sigtrygg taught you.'),
            N('You hand the sword back to Hrolf, hilt first. There is blood on the blade. He does not wipe it.'),
            S('hrolf', 'Clean. Very clean. You\u2019ve done that before, I think. On a farm in Mercia, once.', 'smile', NOR),
            IF({ flag: 'killed_saxon_boy' }, [
              T('He remembers. My first raid. The boy who begged in English. He was there, and he remembers, and he wants me to know he remembers.')
            ], [
              T('A farm in Mercia. My first raid. I let the boy go that day. Hrolf knows that. He\u2019s telling me that today I didn\u2019t.')
            ])
          ] }
      ]),
      G('ch5_camp')
    ],

    /* =================================================================== THE CAMP ABOVE THE FORD */
    ch5_camp: [
      CS([
        { bg: 'army_march', fx: 'dust', camera: 'zoomOut', fade: 'black', sfx: 'horn',
          caption: 'The evening before the battle. The Great Army comes over the last rise and sees the river below it: the Ashby, wide and brown and slow, glinting in the low sun.' },
        { bg: 'ashby_ford', fx: 'fog', camera: 'panRight', ambient: 'wind',
          caption: 'There is one ford: a long gravel bar where the water runs knee-deep for two hundred paces. On the far side, the ground climbs to a long green ridge.' },
        { bg: 'ashby_ford', fx: 'embers', camera: 'zoomIn', sfx: 'bell',
          caption: 'On the ridge, the fires of the West Saxon fyrd. Hundreds of them. And somewhere among them, faint across the water, a church bell, rung by hand, for vespers.' },
        { closeup: { id: 'arnbjorn', mood: 'neutral' },
          caption: 'Old Arnbjorn sits his horse on the rise and looks at the ridge for a long time. Then he says one word, and the word goes down the column from jarl to jarl: *camp*.' }
      ]),
      B('forest_night', 'embers', 'drift'),
      A('night'),
      M('tension'),
      N('The Army makes camp on the wooded slope above the ford. No songs tonight. No wrestling in the ashes. Men sharpen blades and check rivets and talk low, and go too often to the latrine trench, and pretend they are not doing any of it.'),
      N('You have hardly got your shield off your back when one of Hrolf\u2019s ravens comes through Sigtrygg\u2019s fires looking for you.'),
      AS('dane_warrior', GRIM, 'Hrolf wants you. Now. The war-leaders are at his fire.', 'neutral', NOR),
      IF({ flag: 'ch4_fought_grim' }, [
        N('His nose is still crooked from your forehead. He looks at you as if he is trying, very hard, to place where he has seen you before.')
      ]),
      B('forest_night', 'embers', 'zoomIn'),
      A('fire'),
      N('Hrolf\u2019s fire is the biggest on the slope. The jarls and war-leaders stand around it in a ring: Arnbjorn on his carried chair, Sigtrygg with his arms folded, a dozen others. Hrolf has drawn the ford in the ash with the butt of his spear.'),
      S('hrolf', 'Here\u2019s the river. Here\u2019s the ford. Here\u2019s the ridge, and Beornoth on it, with his bull banner and his three shires of farmers.', 'neutral', NOR),
      S('hrolf', 'At dawn we cross. Arnbjorn holds the centre, here, where the ford is shallowest. Sigtrygg takes the left, down by the willows. My ravens take the right, here, where the ridge comes down to the water. The hinge. The hardest ground.', 'neutral', NOR),
      N('He looks up. Round the ring. To you.'),
      S('hrolf', 'And Sigtrygg\u2019s son stands on the right. At the end of my line. Next to my men.', 'neutral', NOR),
      CS([
        { closeup: { id: 'sigtrygg', mood: 'angry' }, sfx: 'heartbeat',
          caption: 'Sigtrygg\u2019s head comes up like a hound\u2019s.' },
        { closeup: { id: 'hrolf', mood: 'smile' }, who: 'hrolf', mood: 'smile', lang: 'norse',
          text: 'The Saxons will shout things across the shields. Orders. Insults. Prayers. I want a man beside my ravens who understands every word.' }
      ]),
      B('forest_night', 'embers', 'drift'),
      S('sigtrygg', 'He stands in my wall. He\u2019s stood in my wall since he was sixteen.', 'angry', NOR),
      S('hrolf', 'The war-leader places men, Grey. That\u2019s the law of the Army. Ask Arnbjorn.', 'neutral', NOR),
      N('Everybody looks at Arnbjorn. Arnbjorn looks at the fire.'),
      S('arnbjorn', 'The war-leader places men. That is the law.', 'neutral', NOR),
      IF({ flag: 'ch4_hrolf_suspects' }, [
        S('hrolf', 'I told you in Jorvik, Ulfr. I like to keep an eye on you. I only have the one, and I mean to keep it on you all day tomorrow.', 'smile', NOR)
      ]),
      IF({ flag: 'ch4_stood_with_army' }, [
        S('hrolf', 'You told the whole Thing you\u2019d stand in the Army\u2019s wall. Here it is. The Army\u2019s wall. My wall.', 'smile', NOR)
      ]),
      IF({ flag: 'ch4_stood_with_sigtrygg' }, [
        S('hrolf', 'You told the whole Thing you\u2019d stand beside Sigtrygg. Tomorrow you\u2019ll stand beside me. It\u2019ll be good for you. Broaden your mind.', 'smile', NOR)
      ]),
      IF({ flag: 'heard_finish_it' }, [
        T('*Then the pup dies in Wessex, in a shield-wall, a Dane among Danes. Nobody will ask why.* Osric said it in the ruins. Hrolf agreed. And here it is, drawn in the ash with a spear-butt.'),
        T('He\u2019s putting me where he can kill me, in front of every jarl in the Army, and calling it the law.')
      ], [
        IF({ flag: 'knows_osric_traitor' }, [
          T('Osric paid him. I watched the purse change hands. And now Hrolf wants me at the end of his line, where nobody else can see. I don\u2019t need to have heard the rest to know what that means.')
        ], [
          T('Next to his men. At the end of his line. After the ruins, after the ring. He wants me close. I don\u2019t think it\u2019s because he likes my company.')
        ])
      ]),
      C('Hrolf is waiting for your answer. So is every war-leader at the fire.', [
        { text: '“I’ll stand where the war-leader puts me.”',
          effects: { army: 3 },
          then: [
            S('player', 'The war-leader places men. I\u2019ll stand where you put me, Hrolf.', 'neutral', NOR),
            S('hrolf', 'Good. Good. A Dane who knows the law. Sigtrygg raised you well.', 'smile', NOR),
            N('Sigtrygg says nothing. You can hear his teeth grinding from across the fire.')
          ] },
        { text: '“I’ll stand where you put me. And I’ll watch which way your men face.”',
          effects: { kin: 2, army: -2, flag: 'ch5_warned_hrolf' },
          then: [
            S('player', 'I\u2019ll stand where you put me, Hrolf. And all day tomorrow I\u2019ll be watching which way your men are facing.', 'neutral', NOR),
            N('A silence round the fire. One of the Humber jarls laughs, uncertainly, and stops.'),
            S('hrolf', 'You do that. Watch them. Watch them very carefully.', 'smile', NOR),
            S('hrolf', 'They\u2019ll be facing the Saxons, Ulfr. Same as you. Won\u2019t they?', 'smile', NOR),
            T('He\u2019s not even pretending. He\u2019s enjoying this.')
          ] },
        { text: '“Let me stand in Sigtrygg’s wall. Ask Arnbjorn to overrule him.”',
          effects: { kin: 3, flag: 'ch5_asked_sigtrygg_wall' },
          then: [
            S('player', 'Jarl Arnbjorn. I\u2019ve stood in Sigtrygg\u2019s wall for seven years. I know every man in it. Let me stand there tomorrow.', 'neutral', NOR),
            N('Arnbjorn looks at you. He looks at Hrolf. He looks at Sigtrygg. You can see him counting, the way he counted at the Thing.'),
            S('arnbjorn', 'The war-leader places men. If I break that law tonight, on the eve of battle, every jarl in this camp will want his men moved somewhere safer by dawn.', 'sad', NOR),
            S('arnbjorn', 'I\u2019m sorry, boy. Stand where you\u2019re put. And stand well.', 'neutral', NOR),
            IF({ flag: 'ch4_arnbjorn_respect' }, [
              N('As the ring breaks up, the old jarl catches your sleeve, very lightly, with one gold-heavy hand.'),
              S('arnbjorn', 'If the right of the line looks wrong tomorrow, shout. Shout loud. I\u2019ll be listening for a Saxon voice.', 'neutral', NOR)
            ])
          ] }
      ]),
      S('hrolf', 'Your sister may stand with you, if she likes. I\u2019d hate for you to be lonely at the end of the line.', 'smile', NOR),
      N('The ring breaks up. Sigtrygg goes off into the dark without a word to anyone, and a moment later you hear him behind the horse-lines, kicking something wooden until it breaks.'),
      E({ quest: { id: 'ch5_ford', title: 'The Ford at Ashby Ridge', status: 'active',
        text: 'The West Saxon fyrd holds the ridge above Ashby ford under a thegn called Beornoth. At dawn the Great Army crosses. Hrolf has placed you at the end of his own line, on the right, next to his ravens. Sigtrygg could not stop him.' } }),
      G('ch5_camp_menu')
    ],

    ch5_camp_menu: [
      B('forest_night', 'embers', 'drift'),
      A('night'),
      M('sorrow'),
      C('The last night before the ford. The fires burn low on the slope. Dawn is a few hours away.', [
        { text: 'Find Eydis.',
          if: { notFlag: 'ch5_did_eydis' },
          goto: 'ch5_camp_eydis' },
        { text: 'Find Wynstan.',
          if: { all: [{ flag: 'wynstan_joined' }, { notFlag: 'ch5_did_wynstan' }] },
          goto: 'ch5_camp_wynstan' },
        { text: 'Find Sigtrygg.',
          if: { notFlag: 'ch5_did_sigtrygg' },
          goto: 'ch5_camp_sigtrygg' },
        { text: 'Walk down to the river and listen to the Saxon camp.',
          if: { notFlag: 'ch5_did_river' },
          goto: 'ch5_camp_river' },
        { text: 'Lie down and try to sleep. Dawn will come whether you are ready or not.',
          goto: 'ch5_battle_morning' }
      ]),
      G('ch5_battle_morning')
    ],

    /* ------------------------------------------------------------- Eydis */
    ch5_camp_eydis: [
      B('forest_night', 'embers', 'zoomIn'),
      A('night'),
      M('sorrow'),
      E({ flag: 'ch5_did_eydis' }),
      N('Eydis is sitting at the very edge of the firelight with her painted shield across her knees, the serpent catching the glow. She is not painting it. She is just looking at it.'),
      IF({ any: [{ flag: 'eydis_romance' }, { min: { bond_eydis: 4 } }] }, [
        N('She does not look up when you come. She just lifts the edge of her cloak, and you sit down under it beside her, and she lets it fall around both of you.'),
        IF({ flag: 'eydis_romance' }, [
          N('For a long time neither of you says anything. Her head is on your shoulder. Her hand finds your scarred one under the cloak and laces its fingers through it, and holds on.'),
          S('eydis', 'I keep thinking about the boar. In Hagwood. When it came out of the bracken at you, and you didn\u2019t move. You just stood there with the spear and waited for it.', 'neutral', NOR),
          S('eydis', 'I thought, *that\u2019s it, he\u2019s dead, I\u2019ll have to carve two stones.* And then you weren\u2019t. And I knew. Right then, with the thing\u2019s blood all over both of us. I knew.', 'sad', NOR),
          S('player', 'Knew what?', 'neutral', NOR),
          S('eydis', 'Don\u2019t make me say it the night before a battle. It\u2019s bad luck. Ask me after.', 'smile', NOR)
        ], [
          N('For a long time neither of you says anything. Her shoulder is warm against yours. Under the cloak, her hand finds your scarred one, and grips it, the way it did when you were nine and the nightmares came every night.'),
          S('eydis', 'Do you remember the dreams? When you first came? Every night. You\u2019d scream in your Saxon tongue and nobody could understand it, and Mother would go mad, and Father would just sit by the door.', 'sad', NOR),
          S('eydis', 'I used to sing to you. Badly. The song about the giantess. It was the only one I knew all the words to. You\u2019d stop screaming just to tell me I had it wrong.', 'smile', NOR)
        ]),
        C('Eydis is very close. The fire is very low.', [
          { text: '“After the battle, then. Ask me then. I’ll be here.”',
            effects: { bond: { eydis: 1 }, flag: 'ch5_eydis_night' },
            then: [
              S('player', 'After the battle, then. I\u2019ll ask you, and you\u2019ll tell me, and it\u2019ll be the first thing we say on the far side of that river.', 'smile', NOR),
              S('eydis', 'Promise.', 'neutral', NOR),
              S('player', 'I promise.', 'neutral', NOR),
              N('She kisses you then, slowly, under the cloak, in the dark, with the whole Great Army sleeping around you and the Saxon fires burning on the ridge. It is not a kiss for luck. It is not quick.'),
              N('Afterwards she lies down with her head on your chest, and you lie on your back on the cold ground with your cloak over both of you and watch the stars come out over Wessex, one by one, until her breathing goes slow and even.'),
              T('A Saxon lord\u2019s son and a Danish jarl\u2019s daughter, under one cloak, the night before a battle between their peoples. If Wynstan were here he\u2019d have a joke for it. I can\u2019t think of one. I don\u2019t want one.'),
              T('Whatever happens at that ford tomorrow, I had this. Nobody gets to take this back.')
            ] },
          { text: 'Tell her what you’re afraid of.',
            effects: { bond: { eydis: 1 }, flag: 'ch5_eydis_night' },
            then: [
              S('player', 'I\u2019m afraid of tomorrow. Not of the Saxons. Of the right of the line. Of what\u2019s behind me, not what\u2019s in front.', 'sad', NOR),
              IF({ flag: 'ch4_told_eydis' }, [
                S('eydis', 'Hrolf. After what you told me in Jorvik. After the ruins.', 'angry', NOR)
              ], [
                S('eydis', 'Hrolf. You\u2019ve looked at him all summer like a man looking at a snake in his boot.', 'angry', NOR)
              ]),
              S('eydis', 'Then I\u2019ll be behind you. Two shields down, on your shield side. Every time you\u2019re afraid to look behind you, I\u2019ll be the thing that\u2019s there.', 'neutral', NOR),
              N('She takes your face in both hands and looks at you, close, the way she used to look at you when you were children and she was checking that you were not lying.'),
              S('eydis', 'Nobody is going to put you in the ground tomorrow, Ulfr Sigtryggsson. Not Saxons, and not Danes. I won\u2019t allow it.', 'neutral', NOR),
              T('She says it like she\u2019s telling the weather. And for a moment, under the cloak, in the dark, I believe her.')
            ] }
        ])
      ], [
        N('You sit down beside her. She shifts along the log to make room, and hands you a whetstone without a word, and you sharpen her seax while she sharpens yours. You have done this the night before every fight since you were sixteen.'),
        S('eydis', 'Hrolf\u2019s line. At the end of it. Next to his ravens.', 'angry', NOR),
        S('player', 'The war-leader places men.', 'neutral', NOR),
        S('eydis', 'The war-leader is a one-eyed troll who\u2019d sell his mother for a goat and then steal the goat back.', 'angry', NOR),
        IF({ flag: 'ch4_told_eydis' }, [
          S('eydis', 'After what you told me in Jorvik. After the ruins and the silver. And Father just stood there and let him.', 'angry', NOR),
          T('She\u2019s angry with Sigtrygg. She never gets angry with Sigtrygg. Something\u2019s cracking in her too.')
        ]),
        C('Eydis tests the edge of your seax on her thumb.', [
          { text: '“Stand with Sigtrygg tomorrow. Where it’s safer.”',
            effects: { bond: { eydis: 1 } },
            then: [
              S('player', 'Stand with Sigtrygg tomorrow, on the left. Not with me. Whatever Hrolf\u2019s planning, I don\u2019t want you anywhere near it.', 'neutral', NOR),
              S('eydis', 'No.', 'neutral', NOR),
              S('player', 'Eydis...', 'neutral', NOR),
              S('eydis', 'No. You heard Hrolf. Your sister may stand with you. Well. I\u2019m your sister. I\u2019ll be two shields down on your left. Argue with me and I\u2019ll stand on your *right*, in front of you, and get killed out of spite.', 'angry', NOR),
              T('There\u2019s no winning with her. There never has been. Gods, I\u2019m glad.')
            ] },
          { text: '“Then stay close. I want you where I can see you.”',
            effects: { bond: { eydis: 1 }, flag: 'ch5_eydis_close' },
            then: [
              S('player', 'Then stand close tomorrow. Close enough that I can see you. Close enough to see the whole right of the line.', 'neutral', NOR),
              S('eydis', 'Two shields down, on your left. Where I always stand.', 'neutral', NOR),
              N('She hands your seax back, sharp enough to shave with, and holds onto it a moment too long after you have taken it.'),
              S('eydis', 'I\u2019ll be watching your back, brother. You watch the Saxons. That\u2019s how it\u2019s always been.', 'smile', NOR)
            ] },
          { text: 'Ask her to sing the song about the giantess.',
            effects: { bond: { eydis: 1 } },
            then: [
              S('player', 'Sing me the giantess. Like when we were children.', 'smile', NOR),
              S('eydis', '...You\u2019re mad. The whole camp will hear.', 'shock', NOR),
              S('player', 'Let them.', 'smile', NOR),
              N('She sings it. Quietly, badly, with all the verses in the wrong order, the way she sang it to a screaming Saxon boy fifteen years ago. Halfway through, the men at the next fire start to join in. By the end, the whole of Sigtrygg\u2019s camp is singing it, low, in the dark above the ford.'),
              N('Across the river, on the ridge, the Saxons stop their hymn to listen.'),
              T('Two songs in the dark, either side of the river. Neither side understands the other\u2019s words. I understand both.')
            ] }
        ])
      ]),
      G('ch5_camp_menu')
    ],

    /* ------------------------------------------------------------- Wynstan */
    ch5_camp_wynstan: [
      B('forest_night', 'embers', 'drift'),
      A('night'),
      M('ritual'),
      E({ flag: 'ch5_did_wynstan' }),
      N('You find Wynstan behind the baggage-carts, on his knees in the bracken with his hands clasped, praying in a fierce, rapid whisper.'),
      IF({ flag: 'ch4_psalter_bought' }, [
        N('Brother Aelfwine\u2019s psalter lies open on a stone in front of him, at the last psalm, the one that goes downhill.')
      ]),
      IF({ flag: 'ch4_psalter_tricked' }, [
        N('Brother Aelfwine\u2019s psalter, the one you talked out of a Frisian with a curse, lies open on a stone in front of him.')
      ]),
      IF({ flag: 'wynstan_thrall' }, [
        N('He has spent the day digging the latrine trench for Sigtrygg\u2019s household, as a thrall should. His hands are blistered raw. He is praying through the blisters.')
      ]),
      N('He finishes, and crosses himself, and looks up at you without surprise.'),
      S('wynstan', 'Before you ask: yes, I was praying for the Saxons to win.', 'neutral', ENG),
      S('player', 'I wasn\u2019t going to ask.', 'neutral', ENG),
      S('wynstan', 'And for you to survive. Both. At the same time. On the same field. I\u2019m aware it\u2019s theologically awkward. God will have to work out the details. He\u2019s very good at details. Look at a snowflake.', 'smile', ENG),
      S('wynstan', 'I also prayed for Eydis, and for your Danish father, and for the scout, and for every poor fyrdman on that ridge who\u2019s going to wade into the river tomorrow and never wade out. It\u2019s a long list. I may be here until dawn.', 'sad', ENG),
      IF({ flag: 'ch5_spared_scout' }, [
        S('wynstan', 'The scout. Cuthwine. You let him go. I saw the rope in the grass this morning.', 'neutral', ENG),
        S('wynstan', 'If he\u2019s on that ridge tomorrow, and he sees your face... well. You\u2019ll have one friend in Wessex. That\u2019s one more than most Danes.', 'smile', ENG)
      ]),
      C('Wynstan dusts the bracken off his knees.', [
        { text: '“Pray for me, then. Whatever god is listening.”',
          effects: { church: 3, trust: { wynstan: 1 } },
          then: [
            S('wynstan', 'Already done. Every night since St. Cuthred\u2019s. Tonight I gave you a special mention. I asked Him to remember that you were baptised, whatever you\u2019ve done since, and that baptism doesn\u2019t wash off. Not even in a Danish river.', 'neutral', ENG),
            S('player', 'I don\u2019t remember being baptised.', 'neutral', ENG),
            S('wynstan', 'You were the son of a Christian ealdorman. You were baptised, believe me. Probably at a very expensive font, with a great deal of screaming. He remembers, even if you don\u2019t. That\u2019s rather the point of Him.', 'smile', ENG)
          ] },
        { text: '“If I fall tomorrow, write my name in your book.”',
          then: [
            S('player', 'If I fall tomorrow, write my name down. In your book. The one you\u2019re always scribbling in. So someone remembers.', 'neutral', ENG),
            N('Wynstan stops brushing his knees. He looks at you for a long moment, and there is no joke anywhere in his face.'),
            S('wynstan', 'I will. Of course I will.', 'sad', ENG),
            S('wynstan', 'Which name?', 'neutral', ENG),
            C('Which name should Wynstan write in his book?', [
              { text: '“Aldric, son of Eadwulf of Haldwick.”',
                effects: { name: 2, trust: { wynstan: 1 }, flag: 'ch5_wynstan_name_aldric' },
                then: [
                  S('player', 'Aldric. Son of Eadwulf of Haldwick. Ealdorman. Write that.', 'neutral', ENG),
                  S('wynstan', '*Aldric, son of Eadwulf, of Haldwick in Northumbria, who was carried off by the Danes as a child and came home to his own people in the end.* Something like that. I\u2019ll polish it.', 'neutral', ENG),
                  S('player', 'I haven\u2019t come home.', 'neutral', ENG),
                  S('wynstan', 'Then don\u2019t die tomorrow, and I won\u2019t have to lie in a chronicle. I\u2019d hate to start now.', 'smile', ENG)
                ] },
              { text: '“Ulfr Sigtryggsson. That’s who I’ve been.”',
                effects: { name: -2, flag: 'ch5_wynstan_name_ulfr' },
                then: [
                  S('player', 'Ulfr Sigtryggsson. That\u2019s who I\u2019ve been for fifteen years. That\u2019s who\u2019ll be standing in the wall.', 'neutral', ENG),
                  S('wynstan', '*Ulfr, son of Sigtrygg, a Dane, who fell at Ashby ford.* Hm. It\u2019s short. Danish names are very economical.', 'neutral', ENG),
                  S('wynstan', 'I\u2019ll write it. But I\u2019ll put a little cross beside it, very small, where nobody will notice. You can\u2019t stop me. I\u2019m the one with the ink.', 'smile', ENG)
                ] },
              { text: '“Both. Write both. Let God sort it out.”',
                effects: { trust: { wynstan: 1 }, flag: 'ch5_wynstan_name_both' },
                then: [
                  S('player', 'Both. Aldric and Ulfr. One man. Let God sort it out. You said He\u2019s good at details.', 'smile', ENG),
                  S('wynstan', '*Aldric, called Ulfr; or Ulfr, called Aldric; born of the Saxons and raised by the Danes, who belonged to both and was trusted by neither.* That\u2019s rather good. I may steal it for something.', 'smile', ENG),
                  T('Born of the Saxons, raised by the Danes. Belonging to both. Trusted by neither. He\u2019s known me one summer, and he\u2019s already written my grave.')
                ] }
            ])
          ] },
        { text: '“Run tonight. Go over the river to the Saxons. Nobody will stop you.”',
          effects: { trust: { wynstan: 2 }, folk: 2 },
          then: [
            S('player', 'Go tonight. Down to the river, across the ford, up to the Saxon fires. You\u2019re a monk. They\u2019ll take you in. Nobody here will stop you. I\u2019ll make sure of it.', 'neutral', ENG),
            N('Wynstan looks at the river. You can see him wanting it. You can see it in every line of his thin, blistered body.'),
            S('wynstan', 'And then what? I sit on a ridge and watch you wade across that river with an axe, and pray for you from the wrong side? No.', 'neutral', ENG),
            S('wynstan', 'Somebody has to write down what happens to you, Aldric. Somebody who was there. I\u2019m not leaving the story in the middle. I\u2019m a chronicler. It would be professionally embarrassing.', 'smile', ENG),
            T('He could go. He\u2019s choosing to stay. In a Danish camp, the night before a battle, for a man who burned his... no. For me.')
          ] }
      ]),
      G('ch5_camp_menu')
    ],

    /* ------------------------------------------------------------- Sigtrygg */
    ch5_camp_sigtrygg: [
      B('forest_night', 'embers', 'zoomIn'),
      A('fire'),
      M('sorrow'),
      E({ flag: 'ch5_did_sigtrygg' }),
      N('Sigtrygg has come back from the horse-lines, with splinters in the leather of his boot. He sits on his sea-chest by his fire with his shield on his knees, testing the rivets on the boss one by one with his thumb, the way he has done the night before every battle you can remember.'),
      S('sigtrygg', 'I went to Arnbjorn again. Alone. He said the same thing. The war-leader places men.', 'angry', NOR),
      S('sigtrygg', 'Arnbjorn is a careful old fox, and tonight I\u2019d like to skin him and wear him as a hat.', 'angry', NOR),
      N('He tests another rivet. His thumb is steady. His jaw is not.'),
      S('sigtrygg', 'Sit. Listen. You\u2019ve stood in a wall before. You know how. But you\u2019ve never stood in a wall at the end of a line, on the hinge, in water, on bad ground. So listen to an old man.', 'neutral', NOR),
      S('sigtrygg', 'The wall isn\u2019t courage. Every boy thinks it\u2019s courage. It isn\u2019t. It\u2019s trust. You lock your shield with the man on your left and you trust him to lock his with the man on his left, all the way down the line. That\u2019s all a wall is. A long row of men trusting each other.', 'neutral', NOR),
      S('sigtrygg', 'If the man beside you steps back, the wall isn\u2019t a wall any more. It\u2019s a door. And the Saxons will come through it.', 'neutral', NOR),
      N('He stops. He hears what he has just said, and whose men will be beside you, and he looks into the fire.'),
      T('*If the man beside you steps back.* He knows. Or he\u2019s afraid of it. Or both.'),
      S('sigtrygg', 'Keep your feet under your shoulders. On the gravel they\u2019ll want to slide. Stab low; the Saxons guard high, they\u2019re afraid for their faces. And if the wall breaks, don\u2019t run. A man who runs from a broken wall gets a spear in the back. Go *sideways*. Toward my line. Toward the willows. Find me.', 'neutral', NOR),
      C('Sigtrygg sets down the shield.', [
        { text: '“If the man beside me steps back. You mean Hrolf’s men.”',
          then: [
            S('player', 'If the man beside me steps back. You\u2019re talking about Hrolf\u2019s men.', 'neutral', NOR),
            S('sigtrygg', 'I\u2019m talking about walls.', 'neutral', NOR),
            S('player', 'Father.', 'neutral', NOR),
            N('He does not answer for a long time.'),
            S('sigtrygg', 'Hrolf has wanted you dead since the night I carried you out of that hall. I\u2019ve stood between you and him for fifteen years. Tomorrow he\u2019s put a river between us instead.', 'sad', NOR)
          ] },
        { text: '“I’ll find you. I always have.”',
          effects: { bond: { sigtrygg: 1 } },
          then: [
            S('player', 'I\u2019ll find you. Sideways, toward the willows. I always have.', 'neutral', NOR),
            S('sigtrygg', 'You have. You have. Every time.', 'sad', NOR)
          ] }
      ]),
      N('He picks up a stick and pokes at the fire, and does not look at you, and when he speaks again his voice is different. Lower. As if he were talking to the fire instead of to you.'),
      S('sigtrygg', 'Ulfr. About Haldwick. About that night.', 'sad', NOR),
      CS([
        { closeup: { id: 'sigtrygg', mood: 'sad' }, sfx: 'heartbeat', music: 'sorrow',
          caption: 'The old jarl\u2019s face in the firelight. Every scar on it. Every year.' },
        { closeup: { id: 'sigtrygg', mood: 'sad' }, who: 'sigtrygg', mood: 'sad', lang: 'norse',
          text: 'There\u2019s something I should have told you. Years ago. When you were twelve, and you told me about the gate, and I said children dream. I should have...' },
        { closeup: { id: 'sigtrygg', mood: 'sad', detail: 'eyes' }, sfx: 'heartbeat', duration: 4200,
          caption: 'He stops. His mouth is open on the next word. It does not come.' }
      ]),
      B('forest_night', 'embers', 'drift'),
      E({ flag: 'ch5_sigtrygg_almost' }),
      IF({ flag: 'ch4_told_sigtrygg' }, [
        T('In Jorvik he told me to let it lie. *When we\u2019re home, we\u2019ll talk.* He\u2019s trying to talk now. Here. The night before a battle. As if he\u2019s afraid there won\u2019t be a home to talk in.')
      ]),
      C('Sigtrygg is staring into the fire with the next word stuck in his throat.', [
        { text: '“Tell me. Whatever it is. Tell me now.”',
          effects: { name: 1 },
          then: [
            S('player', 'Tell me. Whatever it is. I\u2019m not twelve. Tell me now.', 'neutral', NOR),
            N('He looks at you. For one moment you think he will. You can see it, right there behind his eyes, like a fish under ice.'),
            N('Then down at the ford a horn blows, one short note, a sentry changing, and the moment goes under the ice again.'),
            S('sigtrygg', 'No. Not tonight. A man shouldn\u2019t carry a thing like that into a wall. It weighs too much.', 'sad', NOR),
            S('sigtrygg', 'After. When we\u2019re both alive, and drunk, and the Saxons are running. I swear it on my father\u2019s hammer. After.', 'sad', NOR),
            T('*A thing like that.* Something too heavy to carry into a wall. Fifteen years he\u2019s carried it. What is it? What could weigh more than a wall?')
          ] },
        { text: '“After. Tell me after. When we’re home.”',
          effects: { bond: { sigtrygg: 1 }, kin: 2 },
          then: [
            S('player', 'After. Whatever it is, it\u2019s waited fifteen years. It can wait one more day. Tell me when we\u2019re home.', 'neutral', NOR),
            N('Something goes out of his shoulders, all at once, like a sail when the wind drops. Relief. Or something that looks very like it.'),
            S('sigtrygg', 'After. Yes. When we\u2019re home. I swear it.', 'sad', NOR),
            T('He looked relieved. He looked like a man who\u2019s been let off a hanging. I gave him one more day. I don\u2019t know yet whether that was kind.')
          ] }
      ]),
      IF({ all: [{ flag: 'ch3_hammer_traded' }, { notItem: 'thor_hammer' }] }, [
        N('Before you go, he reaches up and lifts the thong of his father\u2019s Thor\u2019s hammer over his own head, and holds it out to you, swinging.'),
        S('sigtrygg', 'You traded this back to me in the spring for an old Saxon with no teeth. I never asked why. I\u2019m not asking now.', 'neutral', NOR),
        S('sigtrygg', 'Wear it tomorrow. It\u2019s been in eleven walls. It knows the way home. I\u2019ll want it back after.', 'sad', NOR),
        E({ item: 'thor_hammer', bond: { sigtrygg: 1 }, flag: 'ch5_hammer_returned' }),
        T('Iron, warm from his neck. The same weight it was at Yule. Heavier.')
      ]),
      N('He puts his hand on the back of your neck and pulls your forehead against his, hard, the way he did when you were twelve. He smells of woodsmoke and iron and old leather. He smells of every year of your life that you can remember.'),
      S('sigtrygg', 'Find me tomorrow, son. Sideways. Toward the willows.', 'sad', NOR),
      G('ch5_camp_menu')
    ],

    /* ------------------------------------------------------------- the river at night */
    ch5_camp_river: [
      B('ashby_ford', 'fog', 'drift'),
      A('night'),
      M('ritual'),
      E({ flag: 'ch5_did_river' }),
      N('You walk down through the trees to the water\u2019s edge, past the sentries, to where the gravel bar of the ford runs out into the dark like a pale road.'),
      N('The river is very quiet. Mist lies on it in a thin white sheet. On the far side, up on the ridge, the Saxon fires burn in their hundreds, and from among them, faint and clear across the water, men are singing.'),
      N('Not a war-song. A hymn. In English. Slow, and old, and sung by a thousand men who are going to die in the morning and know it.'),
      CS([
        { bg: 'ashby_ford', fx: 'fog', camera: 'zoomIn', sfx: 'bell',
          caption: '*I will lift up mine eyes unto the hills, from whence cometh my help...*' },
        { bg: 'memory_flash', fade: 'white',
          caption: 'A chapel of grey stone above the sea. Candles. Father\u2019s big hand on the back of your neck to keep you still. Mother singing beside you, with Leofrun asleep on her shoulder.' },
        { bg: 'memory_flash', fade: 'white',
          caption: '*My help cometh from the Lord, which made heaven and earth.* You knew every word. You sang it standing on the bench so you could see over the thegns\u2019 heads.' },
        { bg: 'ashby_ford', fx: 'fog', camera: 'drift', fade: 'black',
          caption: 'You still know every word. You did not know that, until this moment.' }
      ]),
      B('ashby_ford', 'fog', 'drift'),
      T('Fifteen years. I haven\u2019t heard it in fifteen years. And my mouth is shaping the words in the dark, by itself, like a dog that remembers the way home.'),
      T('Tomorrow I cross that river to kill the men who are singing it.'),
      N('A splash, out in the mist. A voice from the far bank, much closer than the fires. A Saxon sentry at the water\u2019s edge, as alone as you are.'),
      AS('saxon_warrior', SENTRY, 'Who\u2019s there? I can hear you breathing, Dane. Come to count us? There\u2019s enough of us. Don\u2019t you worry.', 'angry', ENG),
      C('A Saxon sentry, alone in the dark on the far side of the ford. He thinks you cannot understand him.', [
        { text: 'Answer him in English. “Just a man who can’t sleep.”',
          effects: { name: 1, flag: 'ch5_spoke_across_river' },
          then: [
            S('player', 'Just a man who can\u2019t sleep. Same as you.', 'neutral', ENG),
            N('A long silence from the far bank.'),
            AS('saxon_warrior', SENTRY, '...You speak English. You speak it like a Northumbrian. What in God\u2019s name is a Northumbrian doing over there?', 'shock', ENG),
            S('player', 'I\u2019ve been asking myself that for fifteen years.', 'neutral', ENG),
            AS('saxon_warrior', SENTRY, 'Then come across. Now, tonight. Before the morning. There\u2019s a place on our side for a man who speaks proper.', 'neutral', ENG),
            C('The sentry is waiting for an answer.', [
              { text: '“I can’t. My family’s on this side.”',
                then: [
                  S('player', 'I can\u2019t. My family\u2019s on this side.', 'sad', ENG),
                  AS('saxon_warrior', SENTRY, '...Aye. Mine\u2019s on this one. Funny old world.', 'sad', ENG)
                ] },
              { text: '“My family was on your side, once. Someone sold them.”',
                effects: { name: 1 },
                then: [
                  S('player', 'My family was on your side once. Someone on your side sold them to the Danes.', 'angry', ENG),
                  AS('saxon_warrior', SENTRY, '...God forgive whoever did that, then. Because I won\u2019t.', 'sad', ENG)
                ] }
            ]),
            AS('saxon_warrior', SENTRY, 'Well. God keep you tomorrow, Northumbrian. I hope I don\u2019t meet you.', 'neutral', ENG),
            S('player', 'And you. I hope I don\u2019t meet you either.', 'neutral', ENG),
            N('A splash, going away. Then nothing but the river, and the mist, and the hymn.'),
            T('Two men either side of a river, wishing each other luck in the same tongue, the night before they try to kill each other. If there\u2019s a god of this, he\u2019s Wynstan\u2019s kind of god. The kind with jokes.')
          ] },
        { text: 'Answer him in Norse. “Go back to your hymns, Saxon.”',
          effects: { name: -1 },
          then: [
            S('player', 'Go back to your hymns, Saxon. You\u2019ll need them in the morning.', 'neutral', NOR),
            AS('saxon_warrior', SENTRY, 'Bark all you like, heathen dog. I don\u2019t speak dog.', 'angry', ENG),
            N('A splash, going away. Then nothing but the river and the mist.'),
            T('He didn\u2019t understand a word. Nobody on that side ever will. That\u2019s the easy way. Speak Norse, and they\u2019re just noise.')
          ] },
        { text: '(Say nothing. Stand in the dark and listen to the hymn.)',
          then: [
            N('You say nothing. After a while the sentry gives up, and you hear him splash away along the bank.'),
            N('You stand at the edge of the ford until the hymn ends, and the fires on the ridge begin to go out one by one, and then a little longer.'),
            T('*From whence cometh my help.* I don\u2019t know, Mother. I don\u2019t know any more.')
          ] }
      ]),
      G('ch5_camp_menu')
    ],

    /* =================================================================== BATTLE MORNING */
    ch5_battle_morning: [
      B('forest_night', 'fog', 'drift'),
      A('wind'),
      M('none'),
      N('You do not sleep. Nobody sleeps. Some time before dawn you stop pretending, and get up, and put on your mail in the dark by feel, the way you have done a hundred times. Every ring of it is cold.'),
      IF({ item: 'thor_hammer' }, [
        N('The Thor\u2019s hammer goes on last, over the mail, where the gods can see it.')
      ]),
      IF({ item: 'wooden_cross' }, [
        N('Wynstan\u2019s ash-wood cross goes on under the mail, against your skin, where nobody can.')
      ]),
      CS([
        { bg: 'ashby_ford', fx: 'fog', camera: 'zoomOut', fade: 'in', ambient: 'wind', music: 'battle',
          caption: 'Dawn at Ashby ford. Mist on the river, thick as wool. The sun a white coin behind it.' },
        { bg: 'ashby_ford', fx: 'fog', camera: 'panRight', sfx: 'horn',
          caption: 'Horns from the ridge. Saxon horns, high and harsh. Then the mist begins to lift, and the Saxon wall is there.' },
        { bg: 'ashby_ford', fx: 'dust', camera: 'zoomIn', sfx: 'drum',
          caption: 'A line of shields along the whole crest of the ridge, rim to rim, five deep, half a mile long. Round shields, painted, bossed with iron. Spear-points above them like a hedge of thorns.' },
        { bg: 'ashby_ford', fx: 'dust', camera: 'panLeft', sfx: 'bell',
          caption: 'Banners over the wall: the golden dragon of Wessex in the centre; the saints of a dozen churches; and on the right of their line, facing the Danish right, a great red bull on a field of white.' },
        { closeup: { id: 'beornoth', mood: 'angry' }, sfx: 'horn',
          caption: 'Under the bull, a big man in a spangenhelm with a brown beard spread over his mail like a bib, walking the front of his line and slapping his men on the back of the helmet as he passes. Beornoth.' },
        { bg: 'ashby_ford', fx: 'fog', camera: 'drift', sfx: 'bell',
          caption: 'Priests walk the Saxon line with crosses and holy water. Along the whole ridge, a thousand men go down on one knee in the wet grass and pray.' },
        { bg: 'ashby_ford', fx: 'dust', camera: 'panRight', sfx: 'shield_hit', ambient: 'battle',
          caption: 'On the near bank, the Great Army forms its wall. Arnbjorn\u2019s white horse in the centre. Sigtrygg\u2019s grey wolf on the left, by the willows. Hrolf\u2019s ravens on the right, where the ridge comes down to the water.' },
        { closeup: { id: 'eydis', mood: 'smile' },
          caption: 'Two shields down the line from Ulfr, on his left: a painted serpent eating its own tail, and above it, a sharp grin under a helmet.' },
        { closeup: { id: 'hrolf', mood: 'neutral' },
          caption: 'And on Ulfr\u2019s right, at the end of the Danish line, shoulder to shoulder with him: Hrolf\u2019s ravens. Grim is the man beside him. Grim does not look at him at all.' }
      ]),
      B('ashby_ford', 'dust', 'drift'),
      A('battle'),
      S('hrolf', 'RAVENS! Today we drink from the Saxon river, and tomorrow we drink from the Saxon king\u2019s cup!', 'angry', NOR),
      N('Roars along the line. Shield-rims hammered with axe-hafts. The whole Danish wall begins to bang its shields in rhythm, slow and heavy, like a giant\u2019s heart.'),
      IF({ flag: 'ch5_eydis_close' }, [
        S('eydis', 'Two shields down, brother. On your left. Like always.', 'neutral', NOR)
      ], [
        S('eydis', 'Don\u2019t stop to think in the middle of it. I mean it. I\u2019ll kick you.', 'smile', NOR)
      ]),
      T('Across the river, a thousand Saxons on their knees, praying in my mother\u2019s tongue. On this side, eight thousand Danes banging their shields, roaring in my father\u2019s. And me in the middle of the ford, belonging to both of them and neither.'),
      C('The line is shouting. What is on your lips as the wall moves forward?', [
        { text: 'Roar Odin’s name with the rest of the Army.',
          effects: { army: 2, name: -1, flag: 'ch5_battle_odin' },
          then: [
            S('player', 'ODIN! ODIN OWNS YOU ALL!', 'angry', NOR),
            N('The ravens around you take it up, and so does the whole right of the line. *ODIN!* It rolls across the river and up the ridge, and the Saxons on their knees get up.'),
            T('It came out of me like breathing. Fifteen years of it. Odin\u2019s name in my mouth before a wall is the most natural thing in the world.')
          ] },
        { text: 'Say the Paternoster under your breath, in the old words.',
          effects: { church: 2, name: 1, flag: 'ch5_battle_prayer' },
          then: [
            N('Under the roar of the line, where nobody can hear, you find yourself saying it. *Pater noster, qui es in caelis.* The old words, the way Father said them in the chapel at Haldwick, every Sunday, with his hand on your neck.'),
            N('Grim glances at you. He sees your lips moving. He cannot hear what they say.'),
            T('I don\u2019t know if anyone is listening. I don\u2019t know which side He\u2019s on today. But I know the words. I still know all the words.')
          ] },
        { text: 'Touch the hammer and the cross. Both.',
          if: { all: [{ item: 'thor_hammer' }, { item: 'wooden_cross' }] },
          effects: { flag: 'ch5_battle_both' },
          then: [
            N('You put one hand on the iron hammer over your mail, and press the other flat over the ash-wood cross beneath it, and hold them both against your chest.'),
            T('Thor, for the man who raised me. Christ, for the man who made me. If either of you is listening, I don\u2019t much mind which. Just one of you. Today.'),
            N('Eydis sees you do it. She does not say anything. But she nods, once, the way she does when you have made a good throw.')
          ] },
        { text: 'Say nothing. Keep your breath for the wall.',
          then: [
            N('You say nothing. You keep your breath, and your eyes on the ridge, and your feet under your shoulders the way Sigtrygg told you.'),
            T('Let them shout to their gods. I\u2019ll be the quiet one. The quiet ones live longer.')
          ] }
      ]),
      CS([
        { bg: 'ashby_ford', fx: 'dust', camera: 'zoomIn', sfx: 'horn',
          caption: 'Arnbjorn\u2019s horn. One long note. The Danish wall steps off the bank and into the river.' },
        { bg: 'ashby_ford', fx: 'fog', camera: 'shake', sfx: 'splash',
          caption: 'The water is cold. Knee-deep, then thigh-deep, dragging at your mail. Gravel sliding under your boots. The banging of the shields goes on, slower now, step by step.' },
        { bg: 'ashby_ford', fx: 'dust', camera: 'shake', sfx: 'arrow',
          caption: 'Arrows from the ridge. They come down out of the mist like rain, and men go down in the river and do not get up, and the line closes over them without breaking step.' },
        { bg: 'ashby_ford', fx: 'dust', camera: 'shake', sfx: 'horn',
          caption: 'Then the Saxon wall comes down off the ridge to meet you at the water\u2019s edge, five deep, roaring, with Beornoth\u2019s red bull above it.' },
        { bg: 'ashby_ford', fx: 'sparks', camera: 'shake', sfx: 'shield_hit',
          caption: 'The walls meet.' }
      ]),
      E({ quest: { id: 'ch5_ford', title: 'The Ford at Ashby Ridge', status: 'active',
        text: 'The walls have met in the river at Ashby ford. You stand at the end of the Danish line, on the right, at the hinge, with Hrolf\u2019s ravens on your right hand and Eydis two shields down on your left. Hold the line.' } }),
      {
        t: 'shieldwall',
        config: { mission: 'ashby_ridge', title: 'The Ford at Ashby Ridge', bg: 'ashby_ford', tutorial: false, allies: { eydis: true } },
        branches: {
          betrayed: afterWall(),
          win: afterWall(),
          lose: afterWall()
        }
      },
      G('ch5_collapse')
    ],

    /* =================================================================== THE COLLAPSE */
    ch5_collapse: [
      CS([
        { bg: 'ashby_ford', fx: 'dust', camera: 'shake', fade: 'black', sfx: 'scream', ambient: 'battle', music: 'battle',
          caption: 'There is no wall on your right any more. There is a door. And the Saxons are coming through it.' },
        { bg: 'ashby_ford', fx: 'dust', camera: 'panRight', sfx: 'horn',
          caption: 'Up the ford, in good order, Hrolf\u2019s ravens are walking backwards with their shields up. Not running. Walking. Grim is the last of them. He raises his axe to you, as if in salute.' },
        { bg: 'ashby_ford', fx: 'sparks', camera: 'shake', sfx: 'shield_hit',
          caption: 'Ulfr is alone at the end of the line. A spear-point skids off his helmet. An axe takes the rim off his shield. He kills the man with the axe. Another one comes.' }
      ]),
      IF({ flag: 'ch5_held_long' }, [
        CS([
          { bg: 'ashby_ford', fx: 'sparks', camera: 'shake', sfx: 'sword',
            caption: 'He holds the gap. Alone, in the river, on the gravel, with Saxons on three sides. He holds it for longer than any man on the ridge would have believed.' },
          { closeup: { id: 'beornoth', mood: 'shock' },
            caption: 'On the ridge, under the red bull, Beornoth of Wessex stops shouting orders and simply watches.' },
          { bg: 'ashby_ford', fx: 'dust', camera: 'zoomIn', sfx: 'scream',
            caption: 'Saxon thegns see it. Fyrdmen see it. A Dane at the end of a broken line who does not run, does not yield, does not fall. They will talk about it at their fires for a long time.' }
        ])
      ], [
        IF({ flag: 'ch5_held_mid' }, [
          CS([
            { bg: 'ashby_ford', fx: 'sparks', camera: 'shake', sfx: 'sword',
              caption: 'He holds the gap for a while. Long enough that the Saxons in the river have to stop and deal with him. Long enough that the men on the ridge notice.' }
          ])
        ], [
          CS([
            { bg: 'ashby_ford', fx: 'sparks', camera: 'shake', sfx: 'sword',
              caption: 'He holds the gap for as long as one man can, which is not long. But he goes down facing them, and the men on the ridge see that too.' }
          ])
        ])
      ]),
      IF({ flag: 'eydis_saw_betrayal' }, [
        CS([
          { closeup: { id: 'eydis', mood: 'angry' }, who: 'eydis', mood: 'angry', lang: 'norse',
            text: 'ULFR! ULFR! Let go of me! Let GO, he\u2019s still out there, HROLF LEFT HIM!' },
          { bg: 'ashby_ford', fx: 'dust', camera: 'panLeft',
            caption: 'Sigtrygg\u2019s men have her by both arms, dragging her back across the ford as the Danish line gives way. She fights them every step of the way.' }
        ])
      ], [
        CS([
          { closeup: { id: 'eydis', mood: 'hurt' }, who: 'eydis', mood: 'hurt', lang: 'norse',
            text: 'ULFR! The right\u2019s broken! ULFR, come BACK!' },
          { bg: 'ashby_ford', fx: 'dust', camera: 'panLeft',
            caption: 'Sigtrygg\u2019s men drag her back across the ford as the Danish line gives way. She is still shouting your name when the mist closes over her.' }
        ])
      ]),
      CS([
        { bg: 'ashby_ford', fx: 'dust', camera: 'shake', sfx: 'shield_hit',
          caption: 'A spear-shaft takes Ulfr across the back of the helmet. The world rings like a bell.' },
        { bg: 'ashby_ford', fx: 'fog', camera: 'zoomOut', sfx: 'splash',
          caption: 'He goes down on his knees in the river. The water is red. His shield is gone. He does not remember letting go of it.' },
        { bg: 'black', camera: 'drift', sfx: 'heartbeat',
          caption: 'The sky. Grey, and very high, and full of ravens.' },
        { closeup: { id: 'ulfr', mood: 'hurt', detail: 'scar' }, sfx: 'heartbeat',
          caption: 'His left hand, open in the shallows. The white scar across the palm. The water running over it.' },
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: '*The sharp end belongs to the other fellow.*' },
        { bg: 'black', fade: 'black', sfx: 'heartbeat', music: 'none', ambient: 'none', duration: 4000,
          caption: 'Darkness.' }
      ]),
      E({ quest: { id: 'ch5_ford', title: 'The Ford at Ashby Ridge', status: 'failed',
        text: 'At Ashby ford, at the height of the fight, Hrolf\u2019s ravens stepped back without an order and left you alone at the end of the line. The Saxons came through the gap. You held as long as you could. Then the river, and the sky, and the dark.' } }),
      G('ch5_aftermath')
    ],

    /* =================================================================== AFTERMATH: BEORNOTH */
    ch5_aftermath: [
      B('black', 'none', 'static'),
      A('none'),
      M('none'),
      W(1200),
      X('heartbeat'),
      N('Cold. Something heavy on your legs. Something wet against your face. Somewhere very far away, a crow, arguing with another crow.'),
      B('battlefield_aftermath', 'smoke', 'zoomOut'),
      A('wind'),
      M('sorrow'),
      CS([
        { bg: 'battlefield_aftermath', fx: 'smoke', camera: 'zoomOut', fade: 'in',
          caption: 'Evening. The ford at Ashby, after. The river running slow and brown over the gravel, and the gravel covered in the dead.' },
        { bg: 'battlefield_aftermath', fx: 'smoke', camera: 'panRight', sfx: 'footstep',
          caption: 'Saxons moving among the bodies with spears and sacks. Stripping mail. Pulling rings off fingers. Putting a spear-point, quickly, into any Dane who moves.' },
        { bg: 'battlefield_aftermath', fx: 'smoke', camera: 'drift',
          caption: 'On the far bank, nothing. The Great Army has gone back up into the trees. The Danish fires are burning on the slope again, fewer than last night.' }
      ]),
      B('battlefield_aftermath', 'smoke', 'drift'),
      N('There is a dead Saxon lying across your legs. Your helmet is gone. Your head is full of hammers. You try to move, and something in your side tells you, very firmly, not to.'),
      N('A shadow falls over you. A spear-point comes down and rests, almost gently, in the hollow of your throat.'),
      AS('saxon_warrior', SAEBALD, 'This one\u2019s breathing, lord. Big one. Good mail. Wolf-skin. Shall I?', 'neutral', ENG),
      N('The words come out of your mouth before you know they are there. Not in Norse. In the tongue you dreamed in for two whole years, screaming, in a Danish hall.'),
      S('player', 'Christ. Christ and all His saints, that hurts.', 'hurt', ENG),
      N('The spear-point stops. It does not go away. But it stops.'),
      AS('saxon_warrior', SAEBALD, '...Lord? Lord, this one\u2019s swearing in English.', 'shock', ENG),
      N('Heavy footsteps on the gravel. A big shape against the evening sky: a spangenhelm, a brown beard spread over mail like a bib, a cloak with a red bull worked on the shoulder. He squats down beside you with a grunt, and peers into your face as if you were a horse he had been offered at a suspiciously good price.'),
      CS([
        { closeup: { id: 'beornoth', mood: 'neutral' }, sfx: 'footstep',
          caption: 'Beornoth, thegn of Wessex, who has never lost a ford in his life, and did not lose this one.' },
        { closeup: { id: 'beornoth', mood: 'neutral' }, who: 'beornoth', mood: 'neutral', lang: 'english',
          text: 'Swearing in English, is he. Danes don\u2019t swear in English. Not well, anyway. They swear like cows trying to sing.' }
      ]),
      B('battlefield_aftermath', 'smoke', 'drift'),
      E({ codex: 'beornoth' }),
      S('beornoth', 'Take the spear out of his neck, Saebald. If he dies before I\u2019ve had a look at him, I\u2019ll be annoyed, and you know what I\u2019m like when I\u2019m annoyed.', 'neutral', ENG),
      AS('saxon_warrior', SAEBALD, 'Loud, lord.', 'neutral', ENG),
      S('beornoth', 'Loud. Yes. Very loud.', 'neutral', ENG),
      N('The spear goes away. Beornoth leans in closer. He smells of horse and sweat and someone else\u2019s blood.'),
      S('beornoth', 'Right, then. You. Dane with the Saxon mouth. Who are you?', 'neutral', ENG),
      C('A thegn of Wessex is asking who you are. You are lying in a river among the dead.', [
        { text: '“Aldric. Son of Eadwulf, Ealdorman of Haldwick.”',
          effects: { name: 2, flag: 'ch5_told_beornoth_aldric' },
          then: [
            S('player', 'Aldric. My name is Aldric. Son of Eadwulf, Ealdorman of Haldwick, in Northumbria.', 'neutral', ENG),
            N('Silence. Saebald laughs, then stops, because Beornoth has not.'),
            S('beornoth', 'Haldwick. Haldwick burned fifteen years ago with every soul in it. Everybody knows that. Ealdorman Eadwulf, God rest him, and his whole house.', 'neutral', ENG),
            S('beornoth', 'So you\u2019re a dead boy, are you? You\u2019re looking very well on it. Bit bloody.', 'smile', ENG),
            IF({ flag: 'ch4_cenwulf_tells_wessex' }, [
              N('Then something changes in his face. He sits back on his heels.'),
              S('beornoth', '...Wait. Wait, now. There\u2019s an old Northumbrian lunatic turned up at the king\u2019s hall at Cyneburh at midsummer. A pilgrim with a bad knee. He\u2019s been telling everyone who\u2019ll stand still that Eadwulf of Haldwick\u2019s son is alive and marching with the Danes.', 'shock', ENG),
              S('beornoth', 'I thought he was mad. I told him so. Now I\u2019ve got two of you. Either you\u2019re both mad, or God has a very peculiar sense of humour this summer.', 'neutral', ENG),
              E({ crown: 3 }),
              T('Cenwulf. He did it. He told them. He told all of Wessex, and Wessex laughed at him, and he kept telling them anyway.')
            ], [
              S('beornoth', 'Every Dane I\u2019ve ever caught has been somebody\u2019s lost son. Last year I had one who swore he was the Archbishop of Canterbury\u2019s nephew. Spoke beautiful Latin, too. Turned out he\u2019d stolen it.', 'smile', ENG)
            ]),
            T('I said it. Out loud. To a Saxon. *Aldric.* The word didn\u2019t choke me. It felt like setting down something heavy I\u2019d been carrying so long I\u2019d forgotten it was there.')
          ] },
        { text: '“Ulfr. Sigtrygg’s son.”',
          effects: { name: -2, flag: 'ch5_told_beornoth_ulfr' },
          then: [
            S('player', 'Ulfr. Ulfr Sigtryggsson. Son of Sigtrygg the Grey.', 'neutral', ENG),
            S('beornoth', 'Ulfr. Wolf. They\u2019re all called wolves, you lot. I\u2019ve killed eleven wolves this year and not one of them had any fur.', 'smile', ENG),
            S('beornoth', 'And yet Ulfr, son of Sigtrygg, swears by Christ and all His saints when he gets hit on the head. In English. With a Northumbrian accent you could cut with a knife.', 'neutral', ENG),
            S('beornoth', 'That\u2019s a very confused wolf.', 'neutral', ENG),
            T('Ulfr. I said it in English, to a Saxon, lying in a Saxon river. It sounded strange. Like a name for someone else.')
          ] },
        { text: '(Say nothing. Stare up at him.)',
          effects: { flag: 'ch5_told_beornoth_silent' },
          then: [
            N('You say nothing. You look up at him. He looks down at you.'),
            S('beornoth', 'A quiet one. That\u2019s new. Most of them scream, or curse, or pray to that one-eyed god of theirs. You just lie there looking at me like a cat that\u2019s been thrown in a pond.', 'neutral', ENG),
            S('beornoth', 'I like it. Keep it up. I\u2019ve had a long day, and I\u2019m not in the mood for Danish poetry.', 'smile', ENG)
          ] }
      ]),
      N('Beornoth looks you over: the mail, the wolf-pelt, the blood, the scarred hand lying open in the shallows. Then he looks back across the river at the Danish fires on the far slope.'),
      S('beornoth', 'I\u2019ll tell you what I saw from my ridge today, since you\u2019re not going anywhere.', 'neutral', ENG),
      S('beornoth', 'I saw your lot\u2019s right wing doing well. Too well. Pushing my lads back into the river. Then I saw it step back. All of it, together, no horn, no rout, like a dance. And it left one man standing on his own at the end of the line like a fence-post in a flood.', 'neutral', ENG),
      S('beornoth', 'Never seen a Dane look so surprised in all my life.', 'neutral', ENG),
      IF({ flag: 'ch5_held_long' }, [
        S('beornoth', 'And then that fence-post held. God\u2019s teeth, it held. My lads came at you three and four at a time and you stood in that river like you\u2019d grown roots. I lost good men to you. My whole right wing stopped to watch.', 'shock', ENG),
        S('beornoth', 'Half of them wanted your head on a pole. The other half wanted to know who taught you to stand like a Saxon. So do I.', 'neutral', ENG)
      ], [
        IF({ flag: 'ch5_held_mid' }, [
          S('beornoth', 'And the fence-post held a while. Longer than I\u2019d have bet. Long enough that my lads had to stop and deal with you, and some of them wish they hadn\u2019t.', 'neutral', ENG)
        ], [
          S('beornoth', 'You went down fast. But you went down facing us, with your shield up, and not one step back. That counts for something with me. Not much. Something.', 'neutral', ENG)
        ])
      ]),
      C('Beornoth is waiting to hear what you will say about the right of the line.', [
        { text: '“They were Hrolf’s men. He left me there to die.”',
          effects: { name: 1, crown: 2, flag: 'ch5_named_hrolf' },
          then: [
            S('player', 'They were Hrolf Bone-Breaker\u2019s men. He put me at the end of his line last night, and this morning he took his line away. He wanted me dead.', 'angry', ENG),
            S('beornoth', 'Hrolf. *Hrolf.* The one-eyed one with the bearskin? Him?', 'shock', ENG),
            S('beornoth', 'Well, now. Hrolf Bone-Breaker wants a man dead so badly he\u2019ll break his own wall to do it. That makes you either very dangerous or very interesting. I can\u2019t decide which I\u2019d rather.', 'neutral', ENG),
            IF({ flag: 'knows_osric_traitor' }, [
              T('And I could tell him why. I could tell him a Saxon lord paid for it. A Northumbrian ealdorman, sitting in my father\u2019s chair. Not yet. Not to a thegn in a river. To a king.')
            ])
          ] },
        { text: '“Lines break. That’s what lines do.”',
          effects: { name: -1 },
          then: [
            S('player', 'Lines break. That\u2019s what lines do.', 'neutral', ENG),
            S('beornoth', 'Lines break. Aye. They do. I\u2019ve broken a fair few.', 'neutral', ENG),
            S('beornoth', 'But they don\u2019t usually step backwards in time to music. Still. Keep your secrets, Dane. You\u2019ll find we\u2019ve got ways of making a man feel chatty, down in Wessex. Mostly ale.', 'smile', ENG)
          ] },
        { text: '(Say nothing.)',
          then: [
            S('beornoth', 'Nothing. Hm. That\u2019s an answer too. A man who won\u2019t say his own side betrayed him usually either loves them or hates them too much to say it out loud.', 'neutral', ENG)
          ] }
      ]),
      IF({ flag: 'ch5_spared_scout' }, [
        N('A young man comes splashing along the shallows with a bandaged nose and a spear, and stops dead when he sees you.'),
        AS('saxon_warrior', CUTHWINE, 'Lord! Lord Beornoth! That\u2019s him! That\u2019s the Dane! The one I told you of, who talked like a Northumbrian and cut my rope!', 'shock', ENG),
        S('beornoth', 'Is it now. Cuthwine son of Wigmund, who I\u2019d given up for crow-meat, comes walking back into my camp at midnight with a story about a Dane who speaks English and ties bad knots. And here\u2019s the Dane.', 'neutral', ENG),
        S('beornoth', 'God\u2019s teeth. This ford gets stranger by the hour.', 'neutral', ENG),
        E({ crown: 5 }),
        T('Cuthwine. He lived. He got back over the river and told them. One good deed, in a whole summer of burning, and here it is, standing over me in the river.')
      ]),
      IF({ flag: 'ch5_spoke_across_river' }, [
        AS('saxon_warrior', SAEBALD, 'Lord. Lord, that voice. I had the river-watch last night. There was a Dane on the far bank talked to me in English. Said he couldn\u2019t sleep. That\u2019s the voice. I\u2019d swear to it.', 'shock', ENG),
        S('beornoth', 'Was it, now. You told me you\u2019d had a dream about a talking Dane. I told you to lay off the cider.', 'neutral', ENG),
        S('player', 'I hoped I wouldn\u2019t meet you.', 'hurt', ENG),
        AS('saxon_warrior', SAEBALD, '...Funny old world.', 'sad', ENG)
      ]),
      S('player', 'There was a woman. Beside me in the line. Red-gold braids. A painted shield, with a serpent on it.', 'hurt', ENG),
      S('beornoth', 'A shield-woman? I\u2019ve heard the Danes bring them. Never seen one.', 'neutral', ENG),
      AS('saxon_warrior', SAEBALD, 'There were no women among the dead on this bank, lord. I\u2019d have noticed. They dragged a lot of their wounded back over the ford, at the end. Kicking and screaming, some of them.', 'neutral', ENG),
      S('beornoth', 'There you are, then. Your shield-woman\u2019s probably over there on that slope right now, eating your supper.', 'neutral', ENG),
      T('Alive. She\u2019s alive. Sigtrygg\u2019s men got her back over the river. She\u2019s alive.'),
      IF({ flag: 'eydis_saw_betrayal' }, [
        T('And she saw. I heard her screaming it. *Hrolf left him.* She saw it, and she\u2019s back there now, at the fires, with Hrolf.'),
        T('Gods keep her. Christ keep her. Somebody keep her. She\u2019s going to do something stupid.')
      ]),
      S('beornoth', 'Right. Enough chatter. I\u2019ve got a ford to hold, three hundred dead to bury and a king coming up the road expecting a full account by morning.', 'neutral', ENG),
      S('beornoth', 'A Dane who swears in English, fights like a thegn and gets left to die by his own side. The king will want to see that. He collects odd things. Me, for one.', 'smile', ENG),
      S('beornoth', 'Saebald. Get the wolf-skin off him and the mail, bind up his head so his brains stay in, and put him in the cart with the wounded. Chains on his feet, not his hands. A man\u2019s got to be able to scratch.', 'neutral', ENG),
      E({ flag: 'captured_by_beornoth', quest: { id: 'ch5_beornoth', title: 'Prisoner of Wessex', status: 'active',
        text: 'Beornoth, thegn of Wessex, found you alive among the dead at Ashby ford, swearing in English. He is taking you south in chains to the king\u2019s hall at Cyneburh. The king, he says, collects odd things.' } }),
      G('ch5_cart')
    ],

    /* =================================================================== THE CART TO WESSEX */
    ch5_cart: [
      CS([
        { bg: 'battlefield_aftermath', fx: 'fog', camera: 'zoomOut', fade: 'black', sfx: 'chain', ambient: 'wind', music: 'sorrow',
          caption: 'Night. A cart full of wounded men, Saxon and Dane together, jolting south down a rutted road with chains clinking at every pothole.' },
        { bg: 'army_march', fx: 'fog', camera: 'panRight', sfx: 'footstep',
          caption: 'Behind it, over the ridge, the fires of the Great Army on the far side of the Ashby, getting smaller. Somewhere among them, Sigtrygg. Somewhere, Eydis. Somewhere, Hrolf.' },
        { closeup: { id: 'beornoth', mood: 'smile' },
          caption: 'Beornoth rides beside the cart on a horse too small for him, singing a hymn very loudly and very badly, and stopping every few verses to tell the wounded to stop moaning, it puts him off his note.' },
        { closeup: { id: 'ulfr', mood: 'hurt', detail: 'eyes' },
          caption: 'Ulfr lies in the straw with his head bound and his feet chained, and looks up at the stars over Wessex.' },
        { bg: 'army_march', fx: 'fog', camera: 'drift', fade: 'out',
          caption: 'The same stars that were over the ford last night. Over Eydis\u2019s cloak. Over the Saxon hymn. They do not care which side of the river they shine on.' }
      ]),
      B('army_march', 'fog', 'drift'),
      A('wind'),
      IF({ flag: 'ch5_sigtrygg_almost' }, [
        T('*There\u2019s something I should have told you.* Sigtrygg never finished. Now he\u2019s on the other side of a river, and I\u2019m in a Saxon cart, and whatever it was, it\u2019s still stuck in his throat.')
      ]),
      IF({ flag: 'knows_osric_traitor' }, [
        T('Osric paid. Hrolf took the silver. Somewhere in Wessex there\u2019s a king who could hang them both, and I\u2019m being carried to him in chains, as a Dane.')
      ], [
        T('A boar\u2019s-head ring in the ruins. A wall that stepped back without a horn. Somewhere in Wessex there\u2019s a king. I\u2019m being carried to him in chains, as a Dane.')
      ]),
      IF({ flag: 'knows_leofrun_alive' }, [
        T('And somewhere north of all of it, in my father\u2019s hall, a girl lights a candle every year for a brother she thinks is dead.')
      ]),
      T('The Danes left me to die because I\u2019m a Saxon. The Saxons are keeping me alive because I swear like one.'),
      T('Fifteen years I\u2019ve been Ulfr. Tonight, in a Saxon cart, with Saxon stars overhead and a Saxon thegn murdering a hymn beside me, I don\u2019t know who I am.'),
      T('But I know who I\u2019m going to find out.'),
      E({ quest: { id: 'ch5_ford', title: 'The Ford at Ashby Ridge', status: 'done',
        text: 'Hrolf\u2019s ravens stepped back and left you alone in the river at Ashby ford. You held as long as you could, and woke a prisoner of Beornoth of Wessex, who heard you swear in English and spared your life. You are going south, to the king.' } }),
      G('act1_end')
    ],

    /* =================================================================== END OF ACT I */
    act1_end: [
      {
        t: 'end',
        title: 'End of Act I: The Wolf',
        text: 'Born Aldric, son of Eadwulf, in a hall above the northern sea. Raised Ulfr, son of Sigtrygg, in a Danish steading by a brown river. Left to die in a Saxon ford by the man who killed his father, and carried south in chains by the people he was born to. The wolf has two bloods, and both of them have been spilled. Now, a king.',
        summary: [
          /* --- the Prologue --- */
          { if: { flag: 'name_said' }, text: 'At eight years old, with Haldwick burning, you told Sigtrygg the Grey your Saxon name. He gave you a Danish one anyway.' },
          { if: { flag: 'stayed_silent' }, text: 'At eight years old, with Haldwick burning, you said nothing to Sigtrygg the Grey. He named you Ulfr for your silence and your wolf\u2019s eyes.' },
          { if: { flag: 'spat_at_sigtrygg' }, text: 'At eight years old, with Haldwick burning, you spat in Sigtrygg the Grey\u2019s beard. He laughed, and named you Ulfr, and carried you out of the fire.' },
          { if: { flag: 'spared_saxon_boy' }, text: 'On your first raid, at sixteen, you spared a Saxon farm boy who begged for his life in your mother\u2019s tongue.' },
          { if: { flag: 'killed_saxon_boy' }, text: 'On your first raid, at sixteen, you killed a Saxon farm boy who begged for his life in your mother\u2019s tongue. Hrolf said the Saxon pup had teeth.' },
          /* --- Chapter 1 --- */
          { if: { flag: 'thor_hammer_given' }, text: 'At Yule, Sigtrygg named you his son before his whole hall and hung his father\u2019s Thor\u2019s hammer around your neck.' },
          { if: { flag: 'ch3_hammer_traded' }, text: 'In the spring you traded Sigtrygg\u2019s hammer back to him to free an old Saxon. He never asked why.' },
          { if: { flag: 'bjarki_dead' }, text: 'You killed Bjarki, Hrolf\u2019s nephew, on the holmgang cloak. The Army respected it. Hrolf never forgot it.' },
          { if: { flag: 'bjarki_spared' }, text: 'You beat Bjarki on the holmgang cloak and let him live. Sigtrygg\u2019s house honoured you. Hrolf\u2019s men called it a Saxon habit.' },
          { if: { all: [{ flag: 'lost_to_bjarki' }, { flag: 'yielded_to_bjarki' }] }, text: 'You let Bjarki beat you on the holmgang cloak to keep the peace. Eydis knew at once.' },
          { if: { all: [{ flag: 'lost_to_bjarki' }, { notFlag: 'yielded_to_bjarki' }] }, text: 'Bjarki beat you fairly on the holmgang cloak. Sigtrygg hauled you to your feet himself.' },
          /* --- Chapter 2 --- */
          { if: { flag: 'monks_freed' }, text: 'At St. Cuthred\u2019s you let the monks flee into the hills, against your jarl\u2019s orders.' },
          { if: { flag: 'monastery_burned' }, text: 'At St. Cuthred\u2019s you burned the monastery as you were ordered. The smoke could be seen all down the coast.' },
          { if: { flag: 'wynstan_thrall' }, text: 'At St. Cuthred\u2019s you took Brother Wynstan as your thrall. He has been insufferable about it ever since.' },
          { if: { flag: 'wynstan_joined' }, text: 'Brother Wynstan, who heard Northumbria in your voice in three words, chose to stay at your side, all the way to the ford.' },
          { if: { item: 'charter' }, text: 'You carry the Haldwick Charter: Haldwick granted to Osric \u201Cshould Eadwulf die without heir\u201D, dated one week before the Night of Wolves.' },
          { if: { flag: 'ch2_charter_burned' }, text: 'The Haldwick Charter, which might have hanged Osric, burned with the archive at St. Cuthred\u2019s.' },
          /* --- Chapter 3 --- */
          { if: { flag: 'cenwulf_freed' }, text: 'You freed Cenwulf, your father\u2019s shield-man, from Sigtrygg\u2019s pen by night. He went south to find your father\u2019s scattered men.' },
          { if: { flag: 'cenwulf_bought' }, text: 'You bought Cenwulf, your father\u2019s shield-man, from Sigtrygg. \u201CStories. Hm.\u201D' },
          { if: { flag: 'cenwulf_sold' }, text: 'You left Cenwulf, your father\u2019s shield-man, to the Frisian slavers. Somewhere across the sea, perhaps, he is still alive.' },
          { if: { flag: 'knows_leofrun_alive' }, text: 'Your sister Leofrun is alive, nineteen years old, raised at your uncle\u2019s table in your father\u2019s hall.' },
          /* --- Chapter 4 --- */
          { if: { flag: 'argued_for_war' }, text: 'At the Spear-Thing in Jorvik you told the Great Army how to beat the Saxons. They cheered your Danish name.' },
          { if: { flag: 'argued_against_war' }, text: 'At the Spear-Thing in Jorvik you stood at the stone and told the Great Army to keep the war-arrow in its quiver. They did not listen. Some of them heard.' },
          { if: { flag: 'ch4_thing_silent' }, text: 'At the Spear-Thing in Jorvik you would not take a side. Hrolf asked, in front of the whole Army, which father you meant.' },
          { if: { flag: 'heard_finish_it' }, text: 'In a ruined Roman bathhouse you watched your uncle Osric lower his hood and pay Hrolf to \u201Cfinish what we began.\u201D You saw the boar\u2019s-head ring. You know who opened the postern.' },
          { if: { all: [{ flag: 'knows_osric_traitor' }, { notFlag: 'heard_finish_it' }] }, text: 'In a ruined Roman bathhouse you saw your uncle Osric\u2019s face for one heartbeat as his hood fell, with the boar\u2019s-head ring on his hand. You did not hear everything. You heard enough.' },
          { if: { flag: 'ch4_saw_ring_only' }, text: 'In a ruined Roman bathhouse you saw only a hooded Saxon\u2019s hand, and on it the boar\u2019s-head ring. Hrolf knows someone was listening.' },
          { if: { flag: 'ch4_told_sigtrygg' }, text: 'You told Sigtrygg what you saw in the ruins. He did not ask who Osric was.' },
          { if: { flag: 'ch4_cenwulf_tells_wessex' }, text: 'Cenwulf carried your true name into Wessex ahead of the Army: Aldric of Haldwick lives, and he knows.' },
          /* --- Chapter 5 --- */
          { if: { flag: 'ch5_spared_scout' }, text: 'You cut the Saxon scout Cuthwine loose in the night. He remembered.' },
          { if: { flag: 'ch5_sigtrygg_almost' }, text: 'The night before the ford, Sigtrygg began to tell you something about the night Haldwick fell. He could not finish.' },
          { if: { flag: 'eydis_saw_betrayal' }, text: 'Eydis saw Hrolf\u2019s ravens step back and leave you to die. She was dragged back across the ford screaming his name.' },
          { if: { all: [{ notFlag: 'eydis_saw_betrayal' }, { flag: 'captured_by_beornoth' }] }, text: 'Eydis never saw Hrolf\u2019s men step back. All she knows is that the right of the line broke, and you did not come back across the ford.' },
          { if: { flag: 'ch5_held_long' }, text: 'Alone at the end of a broken line, you held the gap so long that Beornoth\u2019s whole right wing stopped to watch. Wessex will remember.' },
          { if: { flag: 'ch5_held_mid' }, text: 'Alone at the end of a broken line, you held the gap long enough for the Saxon thegns on the ridge to take notice.' },
          { if: { flag: 'ch5_held_short' }, text: 'Alone at the end of a broken line, you went down quickly, but facing the enemy.' },
          { if: { flag: 'ch5_told_beornoth_aldric' }, text: 'Lying among the dead in a Saxon river, you told a thegn of Wessex your true name: Aldric, son of Eadwulf.' },
          { if: { flag: 'ch5_told_beornoth_ulfr' }, text: 'Lying among the dead in a Saxon river, you told a thegn of Wessex you were Ulfr, son of Sigtrygg.' },
          { if: { flag: 'ch5_told_beornoth_silent' }, text: 'Lying among the dead in a Saxon river, you gave a thegn of Wessex no name at all.' },
          /* --- side quests --- */
          { if: { flag: 'sq_thrall_done' }, text: 'Side quest: The Thrall\u2019s Bargain is finished. Gytha\u2019s fate was in your hands.' },
          { if: { flag: 'sq_odin_done' }, text: 'Side quest: You paid Odin\u2019s Due at the midwinter blot.' },
          { if: { flag: 'horse_sacrificed' }, text: 'You gave your own warhorse to the One-Eyed in the sacred grove, and walked to Wessex.' },
          { if: { flag: 'sq_feud_done' }, text: 'Side quest: Bjarki\u2019s Blood-Feud is settled, one way or another.' },
          { if: { flag: 'sq_boar_done' }, text: 'Side quest: You and Eydis hunted the Boar of Hagwood for her mother\u2019s rune-stone.' },
          { if: { flag: 'eydis_romance' }, text: 'Something began between you and Eydis in Hagwood that neither of you has a word for yet.' },
          { if: { flag: 'sq_cliffs_done' }, text: 'Side quest: You stood on the cliffs above Haldwick and looked down at your father\u2019s hall.' },
          { if: { flag: 'sq_hoard_done' }, text: 'Side quest: The Silver Hoard on the Danelaw border found its owner.' },
          /* --- Oath-Tokens --- */
          { if: { max: { oath: 0 } }, text: 'None of your father\u2019s sworn men know that Aldric of Haldwick still lives.' },
          { if: { all: [{ min: { oath: 1 } }, { max: { oath: 1 } }] }, text: 'One of your father\u2019s sworn men has given his oath again, to Eadwulf\u2019s son.' },
          { if: { min: { oath: 2 } }, text: '{oath} of your father\u2019s sworn men have given their oaths again, to Eadwulf\u2019s son.' },
          /* --- the end of the act --- */
          { if: { flag: 'captured_by_beornoth' }, text: 'Beornoth of Wessex, who heard you swear in English, is carrying you south in chains to the king at Cyneburh.' }
        ],
        next: {
          title: 'Act II: The Saxon Court \u2014 coming soon',
          text: 'Cyneburh. A Christian king who is hard to read. A bishop who wants to see you baptised or burned. And at the king\u2019s Easter court, all smiles in green silk, the loving uncle, with a girl at his side who lights a candle every year for a brother she thinks is dead.'
        }
      }
    ]
  });

  Game.registerChapter({ id: 'ch5', act: 'Act I: The Wolf', number: 5, title: 'The Ford at Ashby Ridge', start: 'ch5_start' });
})();
