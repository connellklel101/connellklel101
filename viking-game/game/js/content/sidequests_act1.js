/* The Wolf of Two Bloods: ACT I SIDE QUESTS
 * Six side quests reached from the Act I hubs (hub_winter, hub_spring). Every quest ends with
 * goto '@hub' and sets its done flag.
 *   sq_thrall_start   The Thrall's Bargain    (winter, spring)        done: sq_thrall_done
 *   sq_odin_start     Odin's Due              (winter)                done: sq_odin_done
 *   sq_feud_start     Bjarki's Blood-Feud     (winter, spring; bjarki_dead)  done: sq_feud_done
 *   sq_boar_start     The Boar of Hagwood     (winter, spring)        done: sq_boar_done
 *   sq_cliffs_start   Haldwick's Shadow       (spring; met_cenwulf)   done: sq_cliffs_done
 *   sq_hoard_start    The Silver Hoard        (spring)                done: sq_hoard_done
 * Content only: this file registers scenes, nothing else runs at load.
 * Canonical flags set here: horse_sacrificed (Odin's Due), eydis_romance (Boar of Hagwood).
 * New flags used here (all prefixed sq_):
 *   sq_thrall_helped (Act IV hook: Gytha's son Saewine grows up a fisherman who knows the Haldwick
 *     sea-cave), sq_thrall_sold, sq_thrall_freed, sq_thrall_bought, sq_thrall_knows_dice,
 *     sq_thrall_knows_sick, sq_thrall_heard_osric, sq_thrall_told_children, sq_thrall_confessed
 *   sq_odin_captive_given, sq_odin_faked, sq_odin_caught, sq_odin_blood, sq_odin_tracks_good,
 *     sq_odin_tracks_poor, sq_odin_calm, sq_odin_overeager, sq_odin_pointed, sq_odin_spoke_english
 *   sq_feud_paid, sq_feud_fought, sq_feud_thing, sq_feud_cleared, sq_feud_half, sq_feud_full,
 *     sq_feud_arg_law, sq_feud_arg_witness, sq_feud_arg_axe, sq_feud_hrolf_witness
 *   sq_boar_siblings, sq_boar_tracks, sq_boar_wind, sq_boar_bait, sq_boar_rune_name, sq_boar_rune_goose
 *   sq_cliffs_revealed, sq_cliffs_betrayed, sq_cliffs_patrols_learned, sq_cliffs_fought,
 *     sq_cliffs_mail, sq_cliffs_lantern, sq_cliffs_met_wulfstan, sq_cliffs_told_gytha
 *   sq_hoard_dane, sq_hoard_village, sq_hoard_split, sq_hoard_kept, sq_hoard_layers,
 *     sq_hoard_stones, sq_hoard_widow, sq_hoard_toki, sq_hoard_true_words, sq_hoard_soft_words
 * New item used here: 'brothers_axe' (only if you already hold 'bjarki_axe' when you beat the
 *   three brothers). Without an entry in Game.State.ITEMS it displays as "brothers axe".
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
  /* Seasonal helpers: SPRING is a runtime condition, so seasonal art must branch with an 'if' node. */
  function SB(camera, springFx) {
    return IF(SPRING, [B('steading_spring', springFx || 'none', camera || 'drift')], [B('steading_winter', 'snow', camera || 'drift')]);
  }
  function SCS(build) {
    return IF(SPRING, [CS(build(true))], [CS(build(false))]);
  }
  function CARD(title, subtitle, place) {
    return { t: 'chapter', act: 'Side Quest', title: title, subtitle: subtitle, place: place };
  }

  var NOR = 'norse', ENG = 'english';
  var HUB = '@hub';

  /* Which hub are we visiting from? (lastHub is set by the hub node before any side quest runs.) */
  var SPRING = function (s) { return s.lastHub === 'hub_spring'; };

  /* Prices */
  var THRALL_PRICE = 15;     // Gytha's freedom
  var CHILD_PRICE = 8;       // Orm's price for the two children
  var ORM_PAYS = 10;         // what Orm pays for Gytha
  var WERGILD = 30;          // Bjarki's blood-price
  var HALF_WERGILD = 15;
  var HOARD_SILVER = 40;     // the hoard, if you keep it

  /* Named generic speakers */
  var ORM = 'Orm Ale-Belly';
  var ASGEIR = 'Asgeir';
  var KOLBEINN = 'Kolbeinn';
  var SAEWINE = 'Saewine';
  var HILD = 'Hild';
  var BOY = 'Slave-Dealer\u2019s Boy';
  var TIDHELM = 'Tidhelm';
  var KOLR = 'Kolr';
  var GEIRR = 'Geirr';
  var SVEIN = 'Solvi';
  var GRIMKELL = 'Grimkell the Lawspeaker';
  var OTTAR = 'Ottar of Hagwood';
  var HALLVARD = 'Hallvard the Carver';
  var WATCHMAN = 'Osric\u2019s Watchman';
  var TOKI = 'Toki Half-Hand';
  var WIGHEARD = 'Wigheard the Reeve';
  var EADGIFU = 'Old Eadgifu';
  var DANE_CROWD = 'Toki\u2019s Farmhand';
  var SAXON_CROWD = 'Villager';

  function thrallQuest(status, text) {
    return { quest: { id: 'sq_thrall', title: 'The Thrall\u2019s Bargain', status: status, text: text } };
  }
  function odinQuest(status, text) {
    return { quest: { id: 'sq_odin', title: 'Odin\u2019s Due', status: status, text: text } };
  }
  function feudQuest(status, text) {
    return { quest: { id: 'sq_feud', title: 'Bjarki\u2019s Blood-Feud', status: status, text: text } };
  }
  function boarQuest(status, text) {
    return { quest: { id: 'sq_boar', title: 'The Boar of Hagwood', status: status, text: text } };
  }
  function cliffsQuest(status, text) {
    return { quest: { id: 'sq_cliffs', title: 'Haldwick\u2019s Shadow', status: status, text: text } };
  }
  function hoardQuest(status, text) {
    return { quest: { id: 'sq_hoard', title: 'The Silver Hoard', status: status, text: text } };
  }

  /* ######################################################################################
   * 1. THE THRALL'S BARGAIN
   * ################################################################################### */
  Game.registerScenes({

    sq_thrall_start: [
      CARD('The Thrall\u2019s Bargain', 'A Saxon asks a Saxon for help', 'Sigtrygg\u2019s steading, near Jorvik'),
      IF(SPRING, [
        CS([
          { bg: 'steading_spring', fx: 'fog', camera: 'drift', fade: 'in', ambient: 'wind', music: 'sorrow',
            caption: 'Dusk on the steading. Mist comes up off the river and fills the yard to the height of a man\u2019s knee.' },
          { bg: 'steading_spring', fx: 'fog', camera: 'zoomIn', sfx: 'chain',
            caption: 'By the well in the lee of the byre, a woman in an iron collar draws water she does not need, and pours it back, and draws it again.' },
          { closeup: { id: 'gytha', mood: 'sad' },
            caption: 'Gytha. Thirty-odd winters, a grey headscarf, hands red-raw from the quern. She has been at the well every evening since the ships came home.' },
          { closeup: { id: 'gytha', mood: 'sad' }, who: 'gytha', mood: 'sad', lang: 'english',
            text: 'Lord. Please. Only listen. Afterwards you can have me beaten, if you like. I\u2019ve been beaten before.' }
        ])
      ], [
        CS([
          { bg: 'steading_winter', fx: 'snow', camera: 'drift', fade: 'in', ambient: 'wind', music: 'sorrow',
            caption: 'Night, a few days after Yule. The well in the lee of the byre, where the snow has been trampled to grey ice.' },
          { bg: 'steading_winter', fx: 'snow', camera: 'zoomIn', sfx: 'chain',
            caption: 'A woman in an iron collar stands by the well-head with an empty bucket. The rope is frozen stiff. She is not drawing water. She is waiting.' },
          { closeup: { id: 'gytha', mood: 'sad' },
            caption: 'Gytha. Thirty-odd winters, a grey headscarf, hands cracked and red from the quern. She came to the steading in the autumn, with the tribute from up the coast.' },
          { closeup: { id: 'gytha', mood: 'sad' }, who: 'gytha', mood: 'sad', lang: 'english',
            text: 'Lord. Please. Only listen. Afterwards you can have me beaten, if you like. I\u2019ve been beaten before.' }
        ])
      ]),
      E(Object.assign({ codex: 'gytha' }, thrallQuest('active', 'Gytha, a Saxon thrall on Sigtrygg\u2019s steading, has asked you for help. She has not yet said with what.'))),
      G('sq_thrall_plea')
    ],

    sq_thrall_plea: [
      SB('drift', 'fog'),
      A('wind'),
      IF({ any: [{ flag: 'ch1_defended_gytha' }, { flag: 'ch1_spoke_english_gytha' }] }, [
        S('gytha', 'At the Yule feast you spoke to me in English. Like home. I\u2019ve thought about nothing else since. A Saxon in a jarl\u2019s mail. God sends strange things, when He sends anything at all.', 'sad', ENG)
      ], [
        IF({ flag: 'ch1_laughed_at_gytha' }, [
          S('gytha', 'You laughed at me at Yule, when the fat Dane struck me. I heard you. I\u2019m not a fool.', 'angry', ENG),
          S('gytha', 'But I\u2019ve heard you swear at your horse in English, too. Northumbrian English, from the coast. So I\u2019m asking anyway. I\u2019ve nobody else to ask.', 'sad', ENG)
        ], [
          S('gytha', 'I\u2019ve heard you, lord. Swearing at your horse in the yard. In English. Coast English, like my own people. Nobody else on this steading talks like that.', 'sad', ENG)
        ])
      ]),
      S('player', 'Say what you need to say. Quickly. Before Asgeir comes for his ale.', 'neutral', ENG),
      N('She looks round once, at the dark doorways, and then she says it all in a rush, as if she has rehearsed it every night, which she has.'),
      S('gytha', 'I have two children, lord. Saewine, twelve winters. Hild, eight. They came with me in the tribute, in the autumn. In the same cart. Hild held my hand the whole way.', 'sad', ENG),
      S('gytha', 'At Jorvik, at the market by the bridge, the jarl\u2019s steward bought me for the steading. He didn\u2019t want children. Children eat and can\u2019t work, he said. So he left them on the block.', 'sad', ENG),
      S('gytha', 'A Dane bought them both. A fat one, with a laugh like a dog barking, and ale down his front. He said the Frisians would pay double for them in the spring.', 'sad', ENG),
      S('gytha', 'It was him at the Yule feast. The one who struck me when the jug spilled. He knew me. He *laughed*, lord. He laughed because he had my children and I was pouring his ale.', 'angry', ENG),
      T('Orm Ale-Belly. Hrolf\u2019s oarsman. He hit her at Yule knowing full well whose mother she was, and thought it the best joke of the winter. He\u2019d sell his own mother to the Frisians if they paid in mead.'),
      IF(SPRING, [
        S('gytha', 'The spring tide\u2019s come. The Frisian ships will be in the river any day now. When they sail, my children go with them, and I\u2019ll never see them again in this world.', 'sad', ENG)
      ], [
        S('gytha', 'The spring is coming, lord. When the ice goes out, the Frisian ships come in. And when they sail, my children go with them, and I\u2019ll never see them again in this world.', 'sad', ENG)
      ]),
      C('Gytha is gripping the frozen well-rope as if it were the last thing holding her up.', [
        { text: '\u201cHow did you come to be in the tribute?\u201d',
          then: [
            S('gytha', 'We\u2019re fisher-folk. From up the coast. My man drowned two winters back, owing the lord\u2019s reeve three years\u2019 rent on his boat-place.', 'sad', ENG),
            S('gytha', 'Our lord pays the Danes to keep their ships off his lands. Silver, every autumn. And when the silver runs short, the reeve makes up the weight with people. Debtors. Widows. Children.', 'angry', ENG),
            IF({ all: [SPRING, { flag: 'met_cenwulf' }] }, [
              S('player', 'Which lord?', 'neutral', ENG),
              S('gytha', 'Osric, lord. Osric of Haldwick. They call him a good lord. He gives a great deal of silver to the Church.', 'neutral', ENG),
              E({ flag: 'sq_thrall_heard_osric', name: 1 }),
              CS([
                { closeup: { id: 'osric', mood: 'smile', detail: 'ring' }, fade: 'white', sfx: 'heartbeat',
                  caption: 'A handsome man in green. A silver ring like a boar\u2019s head. *Silver is cheaper than blood, brother.*' },
                { closeup: { id: 'ulfr', mood: 'angry' },
                  caption: 'Silver is cheaper than blood. And when the silver runs short, there is always blood.' }
              ]),
              T('Osric. My uncle pays the Danes in widows and children, and the Danes call him a friend, and the Church calls him good. And he sits in my father\u2019s chair.'),
              T('This woman was in my father\u2019s lands. She was one of his people. She\u2019s one of *mine*, if I\u2019m anybody\u2019s.')
            ], [
              S('player', 'Which lord?', 'neutral', ENG),
              S('gytha', 'A great lord, up the coast. A pious man, they say. He builds churches. I won\u2019t say his name, lord. Saying it never did any of us any good.', 'neutral', ENG),
              T('A lord who builds churches with one hand and pays the Danes in widows with the other. Somewhere up the coast. Everything that\u2019s ever mattered to me is somewhere up that coast.')
            ])
          ] },
        { text: '\u201cWhy should I help you? I\u2019m a Dane.\u201d',
          effects: { name: -1 },
          then: [
            S('gytha', 'Are you, lord?', 'neutral', ENG),
            N('She does not say it to be clever. She says it as if she genuinely wants to know, and is prepared to wait for the answer.'),
            S('gytha', 'Then help me because you\u2019re a Dane. Danes have children. Danes have mothers. I\u2019ve seen the jarl\u2019s daughter weep at her mother\u2019s cup.', 'sad', ENG),
            T('*Are you, lord?* I\u2019ve been asked that by Saxons twice in my life. Both times I said yes. Both times it sounded like a lie.')
          ] },
        { text: '(Say nothing. Let her finish.)',
          effects: { folk: 1 },
          then: [
            N('You say nothing. She seems to take that as a kindness. Perhaps it is.')
          ] }
      ]),
      S('gytha', 'I can\u2019t go to Jorvik. I can\u2019t leave the steading; they\u2019d hunt me with dogs. But you can. You\u2019re the jarl\u2019s son. You can go anywhere.', 'sad', ENG),
      S('gytha', 'Find them. Only find them. Tell me they\u2019re alive. That\u2019s all I\u2019m asking. I don\u2019t ask anything more than that. God forgive me, I don\u2019t dare.', 'sad', ENG),
      IF({ flag: 'sq_cliffs_met_wulfstan' }, [
        S('gytha', 'And if... if there\u2019s any way... my father still fishes, up the coast. Under the cliffs. Wulfstan, his name is. If my children could only get to him...', 'sad', ENG),
        S('player', 'Wulfstan. An old man in a woollen cap. Mends his nets with his teeth. Hut on the strand under the black rock.', 'shock', ENG),
        N('Gytha drops the bucket. It bounces on the ice and rolls away, and neither of you go after it.'),
        S('gytha', 'You\u2019ve *seen* him. Mother of God. You\u2019ve seen my father. Is he... is he well? Does he eat?', 'shock', ENG),
        S('player', 'He\u2019s well. He\u2019s thin and he\u2019s rude and he\u2019s well.', 'smile', ENG),
        N('She puts both her hands over her mouth and bends double, as if someone had struck her. When she straightens up, she is laughing and crying at the same time.')
      ], [
        S('gytha', 'And if... if there\u2019s any way... my father still fishes, up the coast. Under the cliffs. Wulfstan, his name is. If my children could only get to him, they\u2019d be safe. He\u2019d keep them. He\u2019d teach Saewine the boats.', 'sad', ENG)
      ]),
      C('Gytha waits. She has stopped breathing.', [
        { text: '\u201cI\u2019ll find them.\u201d',
          effects: Object.assign({ folk: 2 }, thrallQuest('active', 'Gytha\u2019s children, Saewine (12) and Hild (8), were bought at the Jorvik slave market by Orm Ale-Belly, who means to sell them to the Frisians in the spring. Go to Jorvik and find them.')),
          then: [
            S('player', 'I\u2019ll find them. I\u2019ll go to Jorvik tomorrow.', 'neutral', ENG),
            N('Gytha does not thank you. She cannot. She only nods, and nods, and goes on nodding, with her hands pressed flat against her chest as if holding something in.'),
            T('Orm Ale-Belly. Hrolf\u2019s man. Of all the Danes in Jorvik, it had to be one of Hrolf\u2019s.')
          ],
          goto: 'sq_thrall_jorvik' },
        { text: '\u201cNot now. I\u2019ll think on it.\u201d',
          then: [
            S('player', 'Not now. I\u2019ll think on it. I promise you that much.', 'neutral', ENG),
            N('Something goes out of her face. Not hope, exactly. Something smaller and more stubborn than hope. She picks up her bucket.'),
            S('gytha', 'Yes, lord. Think on it. I\u2019ll be here. I\u2019m always here.', 'sad', ENG),
            T('She\u2019ll be here. Thralls are always here. That\u2019s the whole of what being a thrall is.')
          ],
          goto: HUB }
      ])
    ],

    sq_thrall_jorvik: [
      IF({ flag: 'horse_sacrificed' }, [
        CS([
          { bg: 'army_march', fx: 'dust', camera: 'panRight', fade: 'black', ambient: 'wind', music: 'tension',
            caption: 'Six miles to Jorvik on foot. Kolfaxi hangs in the grove; Sigtrygg\u2019s pack-pony is lame. You walk.' },
          { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'zoomIn', sfx: 'footstep',
            caption: 'You come in through the old Roman gate at dusk, with the lamps lighting along the river and the smell of tanneries thick enough to chew.' }
        ])
      ], [
        SCS(function (sp) { return [
          { bg: 'army_march', fx: sp ? 'dust' : 'snow', camera: 'panRight', fade: 'black', ambient: 'wind', music: 'tension',
            caption: 'Six miles to Jorvik along the river road. Kolfaxi eats the distance as though it had personally insulted him.' },
          { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'zoomIn', sfx: 'footstep',
            caption: 'You ride in through the old Roman gate at dusk, with the lamps lighting along the river and the smell of tanneries thick enough to chew.' }
        ]; })
      ]),
      B('jorvik_night_ruins', 'fog', 'drift'),
      A('night'),
      N('Jorvik. Danish Jorvik, that the Saxons still call Eoforwic in their prayers. Ten thousand souls crammed inside Roman walls that were built for giants: Danes and Saxons, Frisians and Irish, Norse from the far islands, and a Greek who sells pepper by the pinch.'),
      N('The slave market by the bridge is shut for the night. Its pens stand empty, the straw trodden flat. But Jorvik never sleeps, and everybody in Jorvik knows everybody else\u2019s business.'),
      T('Orm Ale-Belly will be drinking. Orm is always drinking. The trick is finding where, and getting to the children before he knows anyone\u2019s looking.'),
      C('Where will you start asking?', [
        { text: 'Pay the slave-dealer\u2019s boy at the bridge for what he knows. (2 silver)',
          requires: { min: { silver: 2 } }, requiresText: 'Needs 2 silver',
          effects: { silver: -2, flag: 'sq_thrall_knows_dice' },
          then: [
            N('A ragged boy is sweeping out the empty pens with a broom taller than he is. He sees the silver in your hand before he sees your face.'),
            AS('thrall', BOY, 'Orm? Ale-Belly? He\u2019s got them two Saxon brats in a shed behind his brother\u2019s tannery, down by the water-gate. Keeps \u2019em for the Frisian. Says they\u2019re worth a cow each.', 'neutral', NOR),
            AS('thrall', BOY, 'And lord, if you play him at dice, don\u2019t. He\u2019s got two pairs. One pair he plays honest with. The other pair *loves* him. Always comes up sixes for Orm. Keeps \u2019em in his left boot.', 'smile', NOR),
            T('Loaded dice in his left boot. Worth two pieces of silver. Worth more, maybe.'),
            C('The boy is already eyeing your purse for more.', [
              { text: 'Ask among the thralls at the well too, in English.',
                effects: { folk: 2, flag: 'sq_thrall_knows_sick' },
                then: [
                  N('At the public well by the old fort, three thrall women are drawing water. When you speak to them in English, they look at you as if a cow had sung.'),
                  AS('saxon_villager', 'Thrall Woman', 'The two little ones at Orm\u2019s? The girl\u2019s got a cough on her. A bad one. Barking, all night. And the boy tried to run last week. They brought him back. He can\u2019t see out of one eye now.', 'sad', ENG),
                  AS('saxon_villager', 'Thrall Woman', 'Are you... lord, are you *English?*', 'shock', ENG),
                  N('You do not answer. You are already walking.'),
                  T('A cough. A blinded eye. Winter in a tannery shed. Orm won\u2019t care if one of them dies before spring. Half price is still a price.')
                ] },
              { text: 'That\u2019s enough. Go and find Orm.' }
            ])
          ] },
        { text: 'Ask among the thralls at the public well, in English.',
          effects: { folk: 2, flag: 'sq_thrall_knows_sick' },
          then: [
            N('At the public well by the old fort, three thrall women are drawing water. When you speak to them in English, they look at you as if a cow had sung.'),
            AS('saxon_villager', 'Thrall Woman', 'The two little ones? They\u2019re at Orm\u2019s. Behind his brother\u2019s tannery, by the water-gate. In a shed with the hides.', 'sad', ENG),
            AS('saxon_villager', 'Thrall Woman', 'The girl\u2019s got a cough on her. A bad one. Barking, all night. And the boy tried to run last week. They brought him back. He can\u2019t see out of one eye now.', 'sad', ENG),
            AS('saxon_villager', 'Thrall Woman', 'Are you... lord, are you *English?*', 'shock', ENG),
            N('You do not answer. You are already walking.'),
            T('A cough. A blinded eye. Winter in a tannery shed. Orm won\u2019t care if one of them dies before spring. Half price is still a price.'),
            C('On the way to the water-gate you pass the bridge, and the slave-dealer\u2019s boy sweeping the empty pens.', [
              { text: 'Pay the boy for anything else he knows about Orm. (2 silver)',
                requires: { min: { silver: 2 } }, requiresText: 'Needs 2 silver',
                effects: { silver: -2, flag: 'sq_thrall_knows_dice' },
                then: [
                  AS('thrall', BOY, 'About Ale-Belly? If you play him at dice, lord, don\u2019t. He\u2019s got two pairs. One pair he plays honest with. The other pair *loves* him. Always sixes for Orm. Keeps \u2019em in his left boot.', 'smile', NOR),
                  T('Loaded dice in his left boot. Worth two pieces of silver. Worth more, maybe.')
                ] },
              { text: 'Walk on.' }
            ])
          ] },
        { text: 'Go straight to the alehouses and find Orm yourself.',
          effects: { army: 1 },
          then: [
            N('You do it the Danish way: you walk into the loudest alehouse in Jorvik and ask, in a loud voice, where Orm Ale-Belly is drinking tonight. Eleven men tell you. Nine of them are right.')
          ] }
      ]),
      G('sq_thrall_orm_first')
    ],

    sq_thrall_orm_first: [
      B('jorvik_night_ruins', 'smoke', 'zoomIn'),
      A('crowd'),
      M('tension'),
      N('The alehouse is built into the shell of an old Roman bathhouse: a vault of red brick, black with two hundred years of smoke, a fire in what was once a pool. Orm Ale-Belly sits in the warmest corner with his boots on the table, playing dice against himself and losing.'),
      AS('dane_warrior', ORM, 'Sigtrygg\u2019s Saxon! In my bathhouse! Sit, sit. Drink. You\u2019re buying.', 'smile', NOR),
      IF({ flag: 'ch1_defended_gytha' }, [
        AS('dane_warrior', ORM, 'Unless you\u2019ve come to say sorry for Yule, thrall-lover. *Not under my father\u2019s roof, Orm.* Ha! I wore that ale home. My wife made me sleep with the pigs.', 'smile', NOR)
      ]),
      IF({ flag: 'bjarki_dead' }, [
        AS('dane_warrior', ORM, 'Don\u2019t look so stiff. I\u2019m not going to stick you over Bjarki. Bjarki owed me nine pieces of silver. You did me a favour. Don\u2019t tell his brothers I said so.', 'smile', NOR)
      ]),
      S('player', 'You bought two Saxon children at the market in the autumn. A boy and a girl.', 'neutral', NOR),
      AS('dane_warrior', ORM, 'I buy a lot of things in the autumn. I buy ale. I buy more ale. Children, yes. Two. Good teeth. The Frisian\u2019ll give me a cow each, or near enough.', 'smile', NOR),
      AS('dane_warrior', ORM, 'Why? You want them? You want a little Saxon pair to keep you company in the long nights, so you can talk your bird-language to them? Ha!', 'smile', NOR),
      C('Orm is grinning at you across the table. He is drunk, but not stupid.', [
        { text: '\u201cI want to see them first. Before I talk price.\u201d',
          effects: { flag: 'sq_thrall_told_children' },
          then: [
            AS('dane_warrior', ORM, 'A careful buyer! Sigtrygg taught you well. Come, then. Mind the hides.', 'smile', NOR)
          ] },
        { text: '\u201cTheir mother wants to know if they\u2019re alive.\u201d',
          then: [
            AS('dane_warrior', ORM, 'The *mother!* Ha! The clumsy one with the jug, at Yule? I know. I knew her the moment I saw her. Best joke of the winter: she pours my ale and I own her pups.', 'smile', NOR),
            N('Something moves behind Orm\u2019s small eyes: a merchant\u2019s thought, quick and greedy. You see it arrive. You wish you had not said it.'),
            AS('dane_warrior', ORM, 'Come and look, then. You can tell her they\u2019re alive. For now.', 'smile', NOR)
          ] }
      ]),
      CS([
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'panLeft', fade: 'black', ambient: 'night', sfx: 'door',
          caption: 'Behind the tannery by the water-gate, a lean-to shed of wattle and old hides. The stink of the lime-pits catches in the throat.' },
        { bg: 'slave_pen_night', fx: 'fog', camera: 'zoomIn', sfx: 'chain',
          caption: 'In the straw, chained to a post by one ankle, two children sit pressed together under a single stiff hide.' },
        { closeup: { id: 'thrall', mood: 'hurt' },
          caption: 'The boy is twelve. One eye is swollen shut, purple and yellow. He has his arm round his sister and he is watching the door like a dog that has been kicked.' },
        { closeup: { id: 'thrall', mood: 'sad' }, sfx: 'heartbeat',
          caption: 'The girl is eight. She coughs, a deep barking cough that shakes her whole body, and then lies still against her brother with her eyes shut.' }
      ]),
      B('slave_pen_night', 'fog', 'drift'),
      A('night'),
      AS('dane_warrior', ORM, 'There. Alive. Fat enough. The girl\u2019s got a cough but the Frisians won\u2019t look close in the spring light.', 'neutral', NOR),
      N('Orm goes to the door to shout at somebody about a barrel. For a moment you are alone with them.'),
      C('The boy is staring at you with his one good eye. He has seen your braids and your mail. He thinks you are another Dane come to look at his teeth.', [
        { text: 'Crouch down. Say quietly, in English: \u201cYour mother sent me.\u201d',
          effects: { name: 1, flag: 'sq_thrall_told_children' },
          then: [
            S('player', 'Your mother sent me. Gytha. She\u2019s alive. She\u2019s near.', 'neutral', ENG),
            N('The boy\u2019s face does something terrible: it tries to stay hard and cannot. His mouth opens. Nothing comes out.'),
            AS('thrall', SAEWINE, 'You talk like... you talk like *us*.', 'shock', ENG),
            AS('thrall', HILD, '*(very faint, eyes still shut)* Mam?', 'sad', ENG),
            S('player', 'Soon. Keep her warm. Don\u2019t run again.', 'neutral', ENG),
            T('*You talk like us.* I wanted to tell him I\u2019m not one of them. Then I wanted to tell him I am. I didn\u2019t know which would be the lie.')
          ] },
        { text: 'Say nothing. Don\u2019t give them hope you can\u2019t keep.',
          effects: { name: -1 },
          then: [
            N('You say nothing. The boy watches you go on saying nothing, and something in his face settles, hard and old, much too old for twelve.'),
            T('If I give them hope and fail, that\u2019s crueller than Orm. Ulfr knows that. Ulfr has seen what hope does in a pen.')
          ] }
      ]),
      N('Orm comes back, wiping his hands on his belly, and leans in the doorway, and looks at you with his head on one side.'),
      AS('dane_warrior', ORM, 'Here\u2019s a thought, Saxon. A *business* thought. The Frisians pay well for one brat. They pay better for two. But a whole family? Mother and both pups? They pay *triple*. Families don\u2019t run. Families behave.', 'smile', NOR),
      AS('dane_warrior', ORM, 'Bring me the mother, and I\u2019ll give you ' + ORM_PAYS + ' silver for her, and the brats stay with her all the way to Frisia. That\u2019s a kindness, isn\u2019t it? That\u2019s practically a Saxon kindness. Ha!', 'smile', NOR),
      AS('dane_warrior', ORM, 'Or buy the brats off me yourself, if you\u2019ve gone soft. ' + CHILD_PRICE + ' silver for the pair. I\u2019m not greedy. I\u2019m only thirsty.', 'smile', NOR),
      T('Sell her to him, and they\u2019re together, and I\u2019m ten silver richer. Buy them, and then what? A thrall woman with two children on Sigtrygg\u2019s steading, and three more mouths in the jarl\u2019s hall.'),
      T('I can\u2019t settle the children without settling the mother. Whatever I do, I have to decide about Gytha first.'),
      E(thrallQuest('active', 'You found Gytha\u2019s children in a tannery shed at Jorvik, held by Orm Ale-Belly for the Frisian trade. Orm will sell them for ' + CHILD_PRICE + ' silver, or pay you ' + ORM_PAYS + ' silver to bring him their mother. First, you must decide what to do about Gytha herself.')),
      G('sq_thrall_choice')
    ],

    sq_thrall_choice: [
      SB('drift', 'fog'),
      A('wind'),
      M('sorrow'),
      N('You come home late. Gytha is at the well. She has been at the well, you think, since the moment you left.'),
      S('gytha', 'Lord?', 'sad', ENG),
      S('player', 'They\u2019re alive. Both of them. Orm Ale-Belly has them, in Jorvik, by the water-gate.', 'neutral', ENG),
      N('Her legs go from under her. She sits down in the snow, all at once, like a child. She does not cry. She says *alive* to herself, once, in a voice you have never heard anyone use before.'),
      IF({ flag: 'sq_thrall_knows_sick' }, [
        S('player', 'Hild has a cough. A bad one. And the boy tried to run. He\u2019s hurt. His eye.', 'sad', ENG),
        S('gytha', 'He would. He would run. His father would have run.', 'sad', ENG)
      ]),
      N('She looks up at you from the snow, and waits, and does not ask for anything. She has asked once. She will not ask again.'),
      T('Orm will sell me the children for ' + CHILD_PRICE + ' silver. He\u2019ll pay me ' + ORM_PAYS + ' for the mother. And the mother is sitting in the snow at my feet, waiting to hear what kind of man I am.'),
      T('She\u2019s Sigtrygg\u2019s property. If I cut her collar in the night, I\u2019ve stolen from my own father. If I buy her, it\u2019s my silver. If I sell her... nobody on this steading would say a word. Not one Dane.'),
      C('Gytha is waiting.', [
        { text: 'Free her tonight. Cut the collar, and take her to Jorvik yourself.',
          effects: { folk: 10, kin: -5, flag: 'sq_thrall_freed' },
          hint: 'Stealing from your own father\u2019s house',
          goto: 'sq_thrall_free' },
        { text: 'Buy her freedom from Sigtrygg, honestly, with your own silver. (' + THRALL_PRICE + ' silver)',
          requires: { min: { silver: THRALL_PRICE } }, requiresText: 'Needs ' + THRALL_PRICE + ' silver',
          effects: { folk: 10, silver: -THRALL_PRICE, flag: 'sq_thrall_bought' },
          goto: 'sq_thrall_buy' },
        { text: 'Sell her to Orm. A family sells better together, and they\u2019ll stay together.',
          effects: { army: 5, folk: -15, flag: 'sq_thrall_sold' },
          goto: 'sq_thrall_sell' }
      ])
    ],

    sq_thrall_free: [
      SCS(function (sp) { return [
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'fog' : 'snow', camera: 'drift', fade: 'black', ambient: 'night', music: 'tension',
          caption: 'The dead middle of the night. Even the dogs are asleep. The long hall is dark from end to end.' },
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'fog' : 'snow', camera: 'zoomIn', sfx: 'footstep',
          caption: 'In the stable, by a shuttered lantern, Ulfr Sigtryggsson kneels in the straw with a cold-chisel from the smithy and a thrall woman\u2019s head in his lap.' },
        { closeup: { id: 'gytha', mood: 'shock' }, sfx: 'chain',
          caption: 'One blow. Two. The horses shift and stamp. Three. The rivet splits.' },
        { closeup: { id: 'gytha', mood: 'sad' },
          caption: 'The collar falls open in the straw. Gytha puts her hand to her bare throat, to the pale band of skin where the iron sat, and touches it as if it were somebody else\u2019s.' }
      ]; }),
      SB('drift', 'fog'),
      A('night'),
      S('gytha', 'I\u2019d forgotten. What it felt like. Air. On my neck.', 'sad', ENG),
      S('player', 'Put this on. Pull the hood down. If anyone stops us, you\u2019re my thrall and you\u2019re mute.', 'neutral', ENG),
      N('You give her your second-best cloak. She is lost in it. She pulls the hood down so far that only her chin shows, and follows you out across the yard, past the dark hall, past the god-posts, onto the road.'),
      T('I\u2019ve just stolen from Sigtrygg. A thrall is silver. A thrall is a cow. I\u2019ve stolen my own father\u2019s cow in the night, and I don\u2019t feel like a thief. I feel like I\u2019ve put something back.'),
      G('sq_thrall_orm_children')
    ],

    sq_thrall_buy: [
      IF(SPRING, [B('steading_spring', 'none', 'drift'), A('wind')], [B('sigtrygg_hall_yule', 'embers', 'drift'), A('fire')]),
      M('title'),
      N('You find Sigtrygg in the morning with his bronze scales and a pile of hack-silver, settling the steading\u2019s accounts with the steward the way he does every few weeks, slowly, with great pleasure, arguing over every crumb.'),
      S('player', 'I want to buy a thrall from you. Gytha. The Saxon woman from the autumn tribute.', 'neutral', NOR),
      S('sigtrygg', 'The quern woman? What for? She grinds well. Better than the Irish girl. The Irish girl sings while she grinds, and it\u2019s always the same song.', 'neutral', NOR),
      S('player', 'To free her.', 'neutral', NOR),
      N('The steward stops counting. Sigtrygg sets down his scales. Very carefully, so the pans do not swing.'),
      S('sigtrygg', 'To free her.', 'neutral', NOR),
      S('player', THRALL_PRICE + ' silver. My own. She has children at Jorvik. I mean to get them back.', 'neutral', NOR),
      S('sigtrygg', 'I paid nine for her.', 'neutral', NOR),
      S('player', 'Then you\u2019ve made a good profit.', 'smile', NOR),
      N('Sigtrygg looks at you a long time. The steward looks at the ceiling, very hard, as though he has noticed something interesting in the thatch.'),
      S('sigtrygg', 'A man who frees thralls had better have a deep purse, son. There are a great many thralls in the world. More every summer.', 'neutral', NOR),
      S('player', 'I\u2019m not freeing the world. I\u2019m freeing one woman.', 'neutral', NOR),
      S('sigtrygg', 'Ha. That\u2019s how it starts. One woman.', 'smile', NOR),
      N('But he holds out his big hand, and you count the silver into it, piece by piece, and he weighs it on the scales out of pure habit, and grunts.'),
      S('sigtrygg', 'Bring her here.', 'neutral', NOR),
      SCS(function (sp) { return [
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'none' : 'snow', camera: 'zoomIn', fade: 'black', sfx: 'footstep',
          caption: 'They bring Gytha from the quern, her hands white with meal. She does not know why she has been sent for. She thinks she is going to be punished.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' }, who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'Kneel down, woman. Asgeir, your hammer.' },
        { closeup: { id: 'gytha', mood: 'shock' }, sfx: 'chain',
          caption: 'Asgeir sets a chisel to the rivet of her collar. Sigtrygg himself takes the hammer. One blow. Two. Three.' },
        { closeup: { id: 'sigtrygg', mood: 'smile' }, who: 'sigtrygg', mood: 'smile', lang: 'norse',
          text: 'There. You\u2019re nobody\u2019s now. Tell my son thank you. Not me. I\u2019d have kept you; you grind well.' },
        { closeup: { id: 'gytha', mood: 'sad' },
          caption: 'She does not understand a word of it. She understands the iron falling. She looks at you, and you nod, and she puts her face in her floury hands.' }
      ]; }),
      SB('drift'),
      A('wind'),
      T('Sigtrygg struck the collar off himself. He didn\u2019t have to. He could have left it to Asgeir. He wanted her to see a jarl do it.'),
      T('My father freed slaves at Easter. I remember that now. He\u2019d stand on the hall steps and say the words, and the priest would bless them. I\u2019d forgotten. Two fathers, and both of them, somewhere under it all, the same.'),
      G('sq_thrall_orm_children')
    ],

    sq_thrall_orm_children: [
      CS([
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'panRight', fade: 'black', ambient: 'night', music: 'tension',
          caption: 'Jorvik again, at the grey end of the night. The water-gate. The tannery. The stink of the lime-pits.' },
        { bg: 'slave_pen_night', fx: 'fog', camera: 'zoomIn', sfx: 'door',
          caption: 'Orm Ale-Belly is awake, after a fashion: sitting on a barrel outside the shed with a cup in his fist, watching the sky go pale.' }
      ]),
      B('slave_pen_night', 'fog', 'drift'),
      A('night'),
      AS('dane_warrior', ORM, 'Sigtrygg\u2019s Saxon! And look, you\u2019ve brought the mother! I knew you were a man of sense, I said so to my brother, I said, that one has a merchant\u2019s...', 'smile', NOR),
      N('He stops. He has seen her throat. The pale band of skin where a collar ought to be.'),
      AS('dane_warrior', ORM, '...She\u2019s got no iron on.', 'neutral', NOR),
      S('player', 'She\u2019s free. She\u2019s come for her children. I\u2019m here to see she gets them.', 'neutral', NOR),
      AS('dane_warrior', ORM, 'Free. Ha. Free. Well, her brats aren\u2019t. Her brats are mine. Paid for with good silver, in front of witnesses, at the bridge.', 'angry', NOR),
      S('gytha', '*(in English, low and shaking)* Tell him if he\u2019s laid one more finger on my children, I\u2019ll cut off the rest of him with a fish-knife and feed it to the gulls.', 'angry', ENG),
      AS('dane_warrior', ORM, 'What\u2019s she saying? What\u2019s the bird-woman saying?', 'neutral', NOR),
      C('Orm is waiting for a translation. Gytha is glaring at him like a cat at a dog.', [
        { text: 'Translate it exactly.',
          effects: { folk: 2 },
          then: [
            S('player', 'She says if you\u2019ve hurt her children again she\u2019ll cut off the rest of you with a fish-knife and feed it to the gulls.', 'neutral', NOR),
            N('Orm looks at Gytha. Gytha looks at Orm. Orm, very slowly, moves his barrel half a pace further away from her.'),
            AS('dane_warrior', ORM, 'Saxon women. Thor\u2019s goats. No wonder their men pray so much.', 'shock', NOR)
          ] },
        { text: '\u201cShe says she thanks you for keeping them alive.\u201d',
          then: [
            AS('dane_warrior', ORM, 'Ha! Well. Tell her she\u2019s welcome. I\u2019m a kind man, under it all. Everybody says so.', 'smile', NOR),
            N('Gytha, who has understood not one word but your tone of voice, looks at you with such ferocious disgust that you nearly laugh.')
          ] }
      ]),
      AS('dane_warrior', ORM, 'So. Business. ' + CHILD_PRICE + ' silver for the pair. Or nothing, and they go to the Frisian.', 'neutral', NOR),
      C('How will you get the children out of Orm\u2019s hands?', [
        { text: 'Pay him. Count out ' + CHILD_PRICE + ' silver on the barrel-head.',
          requires: { min: { silver: CHILD_PRICE } }, requiresText: 'Needs ' + CHILD_PRICE + ' silver',
          effects: { silver: -CHILD_PRICE },
          then: [
            N('You count it out on the barrel-head, piece by piece. Orm bites every one. Two of them he bites twice. He seems faintly disappointed that none of them are false.'),
            AS('dane_warrior', ORM, 'A pleasure. A real pleasure. Come back any time you\u2019ve gone soft. I\u2019ve always got stock.', 'smile', NOR)
          ] },
        { text: 'Challenge him to dice for them. You know his secret.',
          if: { flag: 'sq_thrall_knows_dice' },
          then: [
            S('player', 'Dice for them, Orm. One throw. If I win, they\u2019re mine. If you win, I pay you double.', 'neutral', NOR),
            AS('dane_warrior', ORM, 'Dice! Ha! You\u2019re Sigtrygg\u2019s son all right. He never could resist a throw either. Wait, wait, I\u2019ve got my lucky pair.', 'smile', NOR),
            N('He bends to his left boot. Before his hand gets there, your seax is pinning his sleeve to the barrel, an inch from his wrist.'),
            S('player', 'Not that pair. The other pair. The honest ones. Or I tell every crew on the river what you keep in your left boot.', 'neutral', NOR),
            N('Orm\u2019s face goes through several colours. A man who cheats at dice in Jorvik is a man who gets found floating by the water-gate.'),
            AS('dane_warrior', ORM, '...Take them. Take the brats. Thor\u2019s goats, just take them and go away and don\u2019t ever, *ever* talk about my boots.', 'shock', NOR),
            T('Two pieces of silver to a sweeping-boy. Best two pieces of silver I ever spent.')
          ] },
        { text: 'Challenge him to dice for them.',
          if: { notFlag: 'sq_thrall_knows_dice' },
          then: [
            S('player', 'Dice for them, Orm. One throw. If I win, they\u2019re mine. If you win, I pay you double.', 'neutral', NOR),
            AS('dane_warrior', ORM, 'Dice! Ha! You\u2019re Sigtrygg\u2019s son all right. Wait, wait, I\u2019ve got my lucky pair.', 'smile', NOR),
            X('toast'),
            N('He fishes a pair of dice out of his boot and throws. Two sixes. You throw. A three and a one. Orm roars with laughter and slaps the barrel.'),
            AS('dane_warrior', ORM, 'The gods love Orm! Double, Saxon! ' + (CHILD_PRICE * 2) + ' silver, or the brats sail!', 'smile', NOR),
            T('Two sixes. From his boot. Of course. I should have asked around before I came.'),
            C('Orm is holding out his hand for ' + (CHILD_PRICE * 2) + ' silver.', [
              { text: 'Pay what you lost. (' + (CHILD_PRICE * 2) + ' silver)',
                requires: { min: { silver: CHILD_PRICE * 2 } }, requiresText: 'Needs ' + (CHILD_PRICE * 2) + ' silver',
                effects: { silver: -(CHILD_PRICE * 2) },
                then: [
                  N('You pay. Orm counts it twice, delighted, and kisses the last coin. Gytha watches every piece go, and her face says she will remember his for the rest of her life.')
                ] },
              { text: 'Take the dice off the barrel and break one open with your axe-butt.',
                effects: { army: -5 },
                then: [
                  N('You pick up his dice before he can sweep them away, set one on the barrel, and bring the butt of your axe down on it. It splits. Inside, a bead of lead glints in the grey light.'),
                  N('Two of Orm\u2019s neighbours, come out to see the noise, look at the lead, and at Orm, and say nothing in a very loud way.'),
                  AS('dane_warrior', ORM, 'That\u2019s... that\u2019s a *Frisian* die, I won it off a Frisian, how was I to...', 'shock', NOR),
                  S('player', 'The children. Now. Or I tell Hrolf what his oarsman throws at his own crew\u2019s dice-games.', 'angry', NOR),
                  AS('dane_warrior', ORM, 'Take them. Take them! And I\u2019ll tell Hrolf something about *you*, Saxon, you see if I don\u2019t.', 'angry', NOR)
                ] }
            ])
          ] },
        { text: 'Threaten him. \u201cThey\u2019re under Sigtrygg\u2019s protection now.\u201d',
          effects: { army: -5 },
          then: [
            S('player', 'Listen to me, Orm. From this morning, these children are under the protection of Sigtrygg\u2019s house. You can take that to Hrolf. Or you can take it to the bottom of the river. Choose.', 'angry', NOR),
            N('You do not reach for your axe. You do not need to. Orm looks at your face, and at the wolf-pelt, and at the hand that holds the hilt of your seax, and does his sums.'),
            AS('dane_warrior', ORM, 'Sigtrygg\u2019s protection. Ha. You\u2019ll find out what that\u2019s worth, Saxon, when the Army sails. Hrolf will hear about this. Hrolf hears about everything.', 'angry', NOR),
            N('But he unlocks the chain.'),
            T('One more of Hrolf\u2019s men who\u2019ll be glad to see me dead. The list grows. I\u2019ll need a longer stick to notch it on.')
          ] }
      ]),
      G('sq_thrall_reunion')
    ],

    sq_thrall_reunion: [
      CS([
        { bg: 'slave_pen_night', fx: 'fog', camera: 'zoomIn', fade: 'black', music: 'sorrow', sfx: 'chain',
          caption: 'The shed door. The straw. The chain falls away from a thin ankle.' },
        { closeup: { id: 'thrall', mood: 'shock' },
          caption: 'The girl sees her first. She does not cough. She does not make any sound at all. She simply gets up and runs, three steps, straight into her mother\u2019s skirts.' },
        { closeup: { id: 'gytha', mood: 'sad' }, who: 'gytha', mood: 'sad', lang: 'english',
          text: 'Hild. Hild. Hild. Oh, my lamb. My lamb, my lamb.' },
        { closeup: { id: 'thrall', mood: 'hurt' },
          caption: 'The boy stays where he is, by the post, with his one good eye fixed on his mother. He is twelve. He has decided to be a man. He holds it for a long, long moment.' },
        { closeup: { id: 'thrall', mood: 'sad' }, who: 'thrall', name: SAEWINE, mood: 'sad', lang: 'english',
          text: 'Mam. I tried. I tried to come and get you. I tried.' },
        { bg: 'slave_pen_night', fx: 'fog', camera: 'drift', fade: 'in',
          caption: 'Then he breaks, and runs to her, and she pulls them both down into the straw with her, and the three of them hold on to each other as if the world were a sea and they were drowning in it.' },
        { closeup: { id: 'ulfr', mood: 'sad' }, sfx: 'heartbeat',
          caption: 'Ulfr stands in the doorway. He does not go in. Some rooms are too small for one more person.' }
      ]),
      B('slave_pen_night', 'fog', 'drift'),
      A('wind'),
      T('A sister. A brother. A door, and a mother on the far side of it. I had a sister once. I heard her crying in the dark, and I was carried away from her, over a Dane\u2019s shoulder.'),
      T('Nobody came through the door for Leofrun. Nobody ever came.'),
      IF({ flag: 'knows_leofrun_alive' }, [
        T('...Not yet.')
      ]),
      IF(SPRING, [
        N('By midmorning you have found them passage north with Ketil Flat-Nose, a fish-trader who sails his salt-barrels up the coast on the spring tide and asks no questions he is not paid to ask. You pay him not to ask several.')
      ], [
        N('By midmorning you have found them a place on a salt-merchant\u2019s sledge-train going north along the coast road while the ground is still hard. The merchant is a Saxon from Bernicia who crosses himself when he sees your braids, and takes your silver anyway.')
      ]),
      S('gytha', 'We\u2019re going to my father. Wulfstan. Under the cliffs. He\u2019ll keep us. He\u2019ll keep us and he\u2019ll never let any reeve near us again, not if he has to drown one.', 'smile', ENG),
      S('gytha', 'Saewine will learn the boats. He\u2019ll learn every rock on that coast. My father knows them all, every cave and current, the ones even the lord\u2019s men don\u2019t know.', 'smile', ENG),
      T('Every cave on that coast. Under the cliffs. I don\u2019t know why that catches in my head like a hook. But it does.'),
      N('Hild is asleep on her mother\u2019s shoulder already, wrapped in your second-best cloak. The cough is still there, but softer. Saewine is standing in front of you, looking up at you with his one good eye.'),
      AS('thrall', SAEWINE, 'Are you a Dane, or are you a Saxon?', 'neutral', ENG),
      C('The boy is waiting for an answer. So, you realise, is his mother.', [
        { text: '\u201cI\u2019m a Saxon. My name was Aldric.\u201d',
          effects: { name: 1 },
          then: [
            AS('thrall', SAEWINE, 'Aldric. That\u2019s a lord\u2019s name.', 'neutral', ENG),
            S('player', 'It was. Once.', 'neutral', ENG),
            AS('thrall', SAEWINE, 'I won\u2019t forget it. I don\u2019t forget things. Mam says I\u2019m like Grandad. He remembers everything, even the bad things.', 'neutral', ENG),
            T('I told a child my true name, in the middle of Jorvik, with a Dane\u2019s axe on my belt. If he says it to the wrong man, it could cost me everything. I find I don\u2019t mind.')
          ] },
        { text: '\u201cI\u2019m a Dane. Go home.\u201d',
          effects: { name: -1 },
          then: [
            AS('thrall', SAEWINE, 'Danes don\u2019t talk like you.', 'neutral', ENG),
            S('player', 'This one does. Go home, Saewine.', 'neutral', ENG),
            N('He looks at you a moment longer with that one stubborn eye. Then he nods, like a man closing a bargain, and goes to his mother.')
          ] },
        { text: '\u201cYes.\u201d',
          effects: { folk: 2 },
          then: [
            AS('thrall', SAEWINE, 'That\u2019s not an answer.', 'angry', ENG),
            S('player', 'It\u2019s the only one I\u2019ve got.', 'smile', ENG),
            N('The boy thinks about it, seriously, the way only children and very old men think about things. Then, unexpectedly, he grins.'),
            AS('thrall', SAEWINE, 'Grandad says that about the sea. Is it friend or enemy? Yes.', 'smile', ENG)
          ] }
      ]),
      N('Gytha comes to you last, with the sleeping girl in her arms. She does not kneel. She has been kneeling for two winters, and she is finished with it. She stands, and looks you in the eye, as one free person looks at another.'),
      S('gytha', 'You speak like home, lord. I said it at Yule. I\u2019ll say it again, and then I\u2019ll go. Don\u2019t forget it. Whatever they make you, don\u2019t forget how you speak.', 'sad', ENG),
      S('gytha', 'If ever you come up that coast, ask for Wulfstan\u2019s daughter. There\u2019ll be a fire. There\u2019ll be fish. There\u2019ll be a door that opens.', 'smile', ENG),
      E(Object.assign({ flags: { sq_thrall_helped: true, sq_thrall_done: true }, xp: 25 }, thrallQuest('done', 'You freed Gytha and won back her children, Saewine and Hild, from Orm Ale-Belly. They have gone north to her father Wulfstan, a fisherman under the cliffs of the coast, who knows every cave and current there. \u201cThere\u2019ll be a door that opens.\u201d'))),
      IF({ flag: 'sq_thrall_freed' }, [
        G('sq_thrall_aftermath')
      ], [
        T('Three people going north to a fire and a door that opens. It\u2019s a small thing. It\u2019s the best thing I\u2019ve done all winter.'),
        G(HUB)
      ])
    ],

    sq_thrall_aftermath: [
      SB('drift'),
      A('wind'),
      M('tension'),
      N('Sigtrygg is waiting for you in the yard when you come back from Jorvik. He is not doing anything. He is simply standing in the middle of the yard, with his arms folded, which is worse.'),
      S('sigtrygg', 'One of my thralls walked off in the night. The quern woman. Asgeir found her collar in the stable straw this morning, cut with a good chisel. My chisel. From my smithy.', 'neutral', NOR),
      S('sigtrygg', 'And my son rode out to Jorvik before light. And my son\u2019s second-best cloak is missing.', 'neutral', NOR),
      C('Sigtrygg is looking at you the way he looks at a horse he suspects of going lame.', [
        { text: '\u201cI did it. I freed her. Take the price from my share.\u201d',
          effects: { bond: { sigtrygg: 1 }, flag: 'sq_thrall_confessed' },
          then: [
            S('sigtrygg', 'Ha. Well. At least you\u2019re not a liar as well as a thief.', 'neutral', NOR),
            S('sigtrygg', 'Nine silver, she cost me. I\u2019ll have it from your summer share. And you\u2019ll grind her corn yourself till I find another woman who grinds as well. Which I won\u2019t.', 'neutral', NOR),
            N('He turns to go. Then he turns back.'),
            S('sigtrygg', 'She had children, Asgeir says. In Jorvik.', 'neutral', NOR),
            S('player', 'She has them now.', 'neutral', NOR),
            N('Sigtrygg grunts. It is not quite approval. It is not anything else, either.'),
            S('sigtrygg', 'Next time ask me first. I might have said yes. You\u2019ll never know now, will you.', 'sad', NOR)
          ] },
        { text: '\u201cI don\u2019t know anything about it.\u201d',
          then: [
            S('sigtrygg', 'No. Of course you don\u2019t.', 'neutral', NOR),
            N('He looks at you for a long time. Then he unfolds his arms and goes back into the hall, and does not mention it again, not that day, not ever.'),
            T('He knows. He knows, and he\u2019s letting it lie. I don\u2019t know whether that\u2019s mercy, or a debt he\u2019s writing down somewhere I can\u2019t see.')
          ] }
      ]),
      T('A thrall is silver. That\u2019s what I was taught. But Gytha\u2019s boy asked me what I was, and I couldn\u2019t answer. Maybe that\u2019s what I am: the kind of man who steals a cow from his father to give it back to its mother.'),
      G(HUB)
    ],

    sq_thrall_sell: [
      SCS(function (sp) { return [
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'fog' : 'snow', camera: 'drift', fade: 'black', ambient: 'wind', music: 'sorrow',
          caption: 'Before dawn, Ulfr takes Gytha from the steading on a rope. He tells the steward it is jarl\u2019s business. He tells Gytha he is taking her to see her children.' },
        { closeup: { id: 'gytha', mood: 'smile' },
          caption: 'She believes him. She walks the six miles to Jorvik in the dark with her face lifted, as if there were sun on it.' },
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'zoomIn', sfx: 'door',
          caption: 'The water-gate. The tannery. The shed. Orm Ale-Belly, waiting on his barrel, with two of his brother\u2019s men and a fresh iron collar.' },
        { closeup: { id: 'gytha', mood: 'shock' }, sfx: 'chain',
          caption: 'She understands when she sees the collar. Not before. She looks at Orm, and at the iron, and then, last of all, at you.' }
      ]; }),
      B('slave_pen_night', 'fog', 'drift'),
      A('night'),
      AS('dane_warrior', ORM, 'A man of sense! I said so! I said to my brother, that one\u2019s got a merchant\u2019s heart under all that Saxon gloom. ' + ORM_PAYS + ' silver, as agreed. Count it.', 'smile', NOR),
      N('Orm\u2019s men take her by the arms. She does not fight them. She does not take her eyes off your face.'),
      S('gytha', 'You speak like home.', 'sad', ENG),
      N('She says it exactly as she said it at the Yule feast. Word for word. The same voice. That is the worst of it.'),
      S('gytha', 'I\u2019ll be with them, at least. I\u2019ll be with them in Frisia. You gave me that. I hope God forgives you for the rest. I won\u2019t.', 'sad', ENG),
      CS([
        { bg: 'slave_pen_night', fx: 'fog', camera: 'zoomIn', sfx: 'chain',
          caption: 'They put her in the shed with her children. You hear the girl\u2019s cough stop, and a cry, and then nothing but the three of them breathing together in the dark.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, sfx: 'heartbeat',
          caption: 'Orm counts ten pieces of silver into the scarred palm of Ulfr Sigtryggsson\u2019s right hand.' }
      ]),
      E(Object.assign({ silver: ORM_PAYS, flag: 'sq_thrall_done', xp: 10 }, thrallQuest('failed', 'You sold Gytha to Orm Ale-Belly for ' + ORM_PAYS + ' silver. She is with her children again, in a tannery shed by the water-gate, waiting for the Frisian ships. \u201cYou speak like home.\u201d'))),
      AS('dane_warrior', ORM, 'Sigtrygg\u2019s Saxon. Ha! Hrolf will laugh when I tell him. He always said you\u2019d come round.', 'smile', NOR),
      T('They\u2019re together. That\u2019s what I\u2019ll tell myself. They\u2019re together, and the Frisians feed their thralls, mostly, and it\u2019s the way of the world, and every Dane on the river would have done the same.'),
      T('I\u2019ll tell myself that every night for a while. Then, one night, I\u2019ll stop believing it. I can already feel that night coming.'),
      G(HUB)
    ]
  });

  /* ######################################################################################
   * 2. ODIN'S DUE  (winter only)
   * ################################################################################### */
  var ODIN_SUCCESS = { any: [
    { min: { bond_eydis: 3 } },
    { all: [
      { not: { all: [{ flag: 'sq_odin_pointed' }, { flag: 'sq_odin_tracks_poor' }] } },
      { any: [
        { all: [{ flag: 'sq_odin_tracks_good' }, { flag: 'sq_odin_blood' }] },
        { all: [{ any: [{ flag: 'sq_odin_tracks_good' }, { flag: 'sq_odin_blood' }] }, { notFlag: 'sq_odin_overeager' }] }
      ] }
    ] }
  ] };

  Game.registerScenes({

    sq_odin_start: [
      CARD('Odin\u2019s Due', 'The midwinter blot', 'The sacred grove above the steading'),
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', fade: 'in', ambient: 'wind', music: 'tension',
          caption: 'The eve of midwinter. The shortest day of the year has come and gone in a grey blink, and the dark has come down like a lid.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'zoomIn', sfx: 'footstep',
          caption: 'A boy comes running down from the grove through the snow, and stops at the door of Ulfr\u2019s sleeping-hut, and leaves something on the step without knocking.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'static',
          caption: 'A raven\u2019s feather, long and black, stuck upright in the snow. Every Dane on the steading knows what it means when the godi sends a feather to a man\u2019s door.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'zoomIn', fade: 'black', music: 'ritual', sfx: 'drum',
          caption: 'The grove at dusk. Torches already burn between the oaks, though the blot is not until dawn. The skulls in the branches knock together in the wind.' },
        { closeup: { id: 'thorvald', mood: 'neutral' },
          caption: 'Thorvald the Godi stands under the greatest of the oaks with his antlered hood drawn up and his rune-staff planted in the snow, as if he had grown there.' },
        { closeup: { id: 'thorvald', mood: 'neutral', detail: 'eyes' }, who: 'thorvald', mood: 'neutral', lang: 'norse',
          text: 'Sigtrygg\u2019s wolf. The god has been generous this year. Come closer, and hear what he wants back.' }
      ]),
      B('sacred_grove', 'snow', 'drift'),
      A('wind'),
      M('ritual'),
      E(Object.assign({ codex: 'thorvald' }, odinQuest('active', 'Thorvald the Godi has summoned you to the grove with a raven\u2019s feather. At the midwinter blot, the god Odin will want his due from Sigtrygg\u2019s house, and you are to give it.'))),
      S('thorvald', 'A fat harvest. No sickness in the byres. Three ships out in the spring and three ships home in the autumn, every oar pulling. The gods have looked on this steading with a kind eye, Ulfr.', 'neutral', NOR),
      S('thorvald', 'At the blot the jarl gives an ox to Thor for the thunder, and a boar to Frey for the barley. That is the old way and the god-posts are glad of it.', 'neutral', NOR),
      S('thorvald', 'But the One-Eyed is a different god. The Hanged One. The Raven-God. He does not want meat. He wants a gift that breathes, and knows that it is dying.', 'neutral', NOR),
      S('thorvald', 'Sigtrygg said it to me at Yule, with his cup in his hand: this year, my son gives to Odin.', 'neutral', NOR),
      C('The torches crack and spit in the cold.', [
        { text: '\u201cWhy me?\u201d',
          then: [
            S('thorvald', 'Because you are Saxon-born, and the Army whispers. You have heard them. *Sigtrygg\u2019s Saxon. Sigtrygg\u2019s pet.*', 'neutral', NOR),
            S('thorvald', 'Let them see the god take a gift from your hand, before all the steading. Let them see whose you are. That is what your father wants. It is a gift to you as much as to the god.', 'neutral', NOR),
            T('Whose I am. As if I were a cup, or a horse, with a mark burned into the bottom to say whose hall it came from.')
          ] },
        { text: '\u201cMy father didn\u2019t tell me this.\u201d',
          then: [
            S('thorvald', 'Your father tells you very little, wolf. Have you not noticed? He keeps his words in a chest, like silver, and spends them slowly.', 'smile', NOR),
            T('Fifteen years and I\u2019m only now noticing how much Sigtrygg doesn\u2019t say. Everybody else seems to have noticed long ago.')
          ] }
      ]),
      S('thorvald', 'Two gifts would be worthy. Hear them both.', 'neutral', NOR),
      S('thorvald', 'A horse. A stallion, young and strong. Your black, Kolfaxi, that bites sleigh-ponies. The god rides a horse with eight legs; he knows a good horse when he sees one.', 'neutral', NOR),
      S('thorvald', 'Or a man. The Saxon in Sigtrygg\u2019s byre. The one taken at the Trent in the autumn, with a spear in his hand. A warrior, given to the warriors\u2019 god. That is a very old gift. The oldest.', 'neutral', NOR),
      C('Thorvald waits for your answer, his face hidden under the antlers.', [
        { text: '\u201cAnd if I give neither?\u201d',
          effects: { army: -2 },
          then: [
            S('thorvald', 'Then the god takes what he wants, when he wants, and does not ask your leave.', 'neutral', NOR),
            S('thorvald', 'A sickness in the byre. A ship that does not come home. A son who does not come back from the wall. Better to give, wolf. The god is a better friend than enemy.', 'neutral', NOR)
          ] },
        { text: '\u201cI\u2019ll go and look at the Saxon.\u201d',
          then: [
            S('thorvald', 'Look, then. Look well. A gift should be known before it is given.', 'neutral', NOR)
          ] },
        { text: '\u201cThe god will have his due. I\u2019ll decide by dawn.\u201d',
          effects: { army: 2 },
          then: [
            S('thorvald', 'Good. Spoken like Sigtrygg\u2019s son. Come at first light. The grove will be waiting.', 'neutral', NOR)
          ] }
      ]),
      G('sq_odin_byre')
    ],

    sq_odin_byre: [
      CS([
        { bg: 'slave_pen_night', fx: 'smoke', camera: 'drift', fade: 'black', ambient: 'night', music: 'sorrow',
          caption: 'The byre, at night. Thirty cows breathing in the dark, and the warm sweet stink of hay and dung, and one lantern.' },
        { bg: 'slave_pen_night', fx: 'smoke', camera: 'zoomIn', sfx: 'chain',
          caption: 'At the far end, chained by the neck to a stall-post like a bad-tempered bull, a young man kneels in the straw with his hands together.' },
        { closeup: { id: 'saxon_warrior', mood: 'sad' },
          caption: 'A Mercian, nineteen or twenty, broad in the shoulder, with a farmer\u2019s hands and a fresh scar through one eyebrow. He is praying under his breath, in English, the way men pray when they think nobody can understand.' }
      ]),
      B('slave_pen_night', 'smoke', 'drift'),
      A('night'),
      AS('saxon_warrior', TIDHELM, '*...and Saint Chad, keep my mother, she\u2019s got nobody now. And keep Aelfled. I was to marry her at Lammas. She\u2019ll think I ran. Tell her I didn\u2019t run. Tell her...*', 'sad', ENG),
      N('He hears your step and stops, and gets up off his knees as far as the chain lets him, and stands as straight as he can with his chin up. He has decided, you can see, to die like a man in front of the Danes.'),
      C('The Saxon is staring at you, waiting to see what the Dane will do.', [
        { text: 'Speak to him in English.',
          effects: { flag: 'sq_odin_spoke_english', name: 1 },
          then: [
            S('player', 'What\u2019s your name?', 'neutral', ENG),
            N('He stares at you. His mouth falls open. For a moment you think he is going to laugh, or weep, or both.'),
            AS('saxon_warrior', TIDHELM, '...Tidhelm. Tidhelm Eadsige\u2019s son. From the Trent, by Repton. You... *you speak English.*', 'shock', ENG),
            AS('saxon_warrior', TIDHELM, 'Are they going to kill me? I heard them say *blot*. I know that word. Everybody on the Trent knows that word.', 'neutral', ENG),
            C('Tidhelm is waiting for the truth. He can see it in your face already.', [
              { text: 'Tell him the truth.',
                effects: { folk: 2 },
                then: [
                  S('player', 'The priest wants a man or a horse for the god at dawn. He wants you. It\u2019s my choice which.', 'neutral', ENG),
                  N('Tidhelm takes it the way a man takes a blow he has been braced for: a small rock, and then stillness.'),
                  AS('saxon_warrior', TIDHELM, 'Your choice. A man or a horse.', 'neutral', ENG),
                  AS('saxon_warrior', TIDHELM, 'Well. I\u2019m a better man than I am a horse. Though my father would\u2019ve argued.', 'smile', ENG),
                  T('He made a joke. Chained in a byre, with his death a choice in my hand, he made a joke. That\u2019s a Saxon thing, I think. Or maybe it\u2019s just a brave thing.')
                ] },
              { text: 'Lie to him. \u201cNo. Nobody\u2019s going to kill you.\u201d',
                then: [
                  S('player', 'No. Nobody\u2019s going to kill you. Sleep.', 'neutral', ENG),
                  N('He looks at you a long time. He does not believe you. He decides, you can see, to pretend he does, for your sake rather than his.'),
                  AS('saxon_warrior', TIDHELM, 'All right. Thank you. I\u2019ll sleep, then.', 'sad', ENG),
                  T('He knew I was lying. He thanked me anyway. I don\u2019t know who that was kinder to.')
                ] }
            ]),
            AS('saxon_warrior', TIDHELM, 'Why are you with them? You\u2019re English. I can hear it. You\u2019re from the north, by the coast. Why are you with *them?*', 'neutral', ENG),
            T('Why am I with them. Because they\u2019re mine. Because they raised me. Because the only father I\u2019ve had for fifteen years is asleep in the hall across the yard, and he\u2019s asked me to give this boy to his god.')
          ] },
        { text: 'Say nothing. Listen.',
          then: [
            N('You say nothing. After a while he decides you are only a guard, or only curious, and kneels again, and goes on praying, low and fast.'),
            AS('saxon_warrior', TIDHELM, '*...and if it\u2019s to be tomorrow, Lord, let it be quick. And don\u2019t let them laugh. I don\u2019t mind the rest. Just don\u2019t let them laugh.*', 'sad', ENG),
            T('*Don\u2019t let them laugh.* He doesn\u2019t know I understand. He doesn\u2019t know that\u2019s the thing I\u2019ll remember about him, if I give him to the god. Not his face. That.')
          ] },
        { text: 'Tell him in Norse to be quiet.',
          effects: { name: -1 },
          then: [
            S('player', 'Quiet. Pray quieter, Saxon, or pray to the cows.', 'neutral', NOR),
            N('He does not understand a word. He understands the tone. He flinches, and kneels, and goes on praying under his breath, more quietly, with his eyes shut tight.'),
            T('He thinks I\u2019m a Dane. Of course he does. Every Saxon thinks so, until I open my mouth in their language. Tonight I didn\u2019t. Tonight I let him think it.')
          ] }
      ]),
      G('sq_odin_decide')
    ],

    sq_odin_decide: [
      B('steading_winter', 'snow', 'zoomIn'),
      A('night'),
      M('sorrow'),
      N('You do not sleep. You go to the stable instead, the way you always do when you cannot sleep, and lean on Kolfaxi\u2019s stall in the dark.'),
      N('He hears you and comes to the door, and puts his great warm head over your shoulder, and breathes hay-breath into your ear, the way he has since he was a colt.'),
      IF({ min: { bond_eydis: 1 } }, [
        N('A shape in the stable door. Red braids under a fur hood. Eydis comes in out of the snow and leans on the stall beside you without asking.'),
        S('eydis', 'Thorvald told Father. Father told me. Father tells me everything he can\u2019t say to you, did you know that? I\u2019m his messenger. Like a raven, but prettier.', 'neutral', NOR),
        S('eydis', 'Give him the Saxon, Ulfr. That\u2019s what captives are for. One less spear at the Trent next summer.', 'neutral', NOR),
        N('She looks at your face in the dark for a long moment.'),
        S('eydis', '...Unless you can\u2019t. Then give the horse. I\u2019ll lend you Grani till spring. And I\u2019ll never, ever let you forget it.', 'sad', NOR),
        S('eydis', 'Just don\u2019t cheat the god. Whatever you do. Thorvald can smell a cheat the way a dog smells fear.', 'neutral', NOR),
        N('She squeezes your arm once, hard, and goes back out into the snow.')
      ]),
      T('A man, or a horse. A Saxon who prays to Saint Chad and wants to marry a girl called Aelfled at Lammas. Or the horse I\u2019ve ridden since I was eighteen, who answers to English when nobody\u2019s listening.'),
      T('If I give the god the Saxon, every Dane in the Army sees whose I am. If I give him Kolfaxi, Sigtrygg\u2019s house sees what I\u2019ll pay for it. And if I give him nothing at all...'),
      T('The byre door has a bar on the outside, not the inside. The chain is old. I have a good seax and a wolf-pelt mantle with the paws still on. And it\u2019s a long, dark night.'),
      C('Dawn is coming. The god is waiting.', [
        { text: 'Give the god the Saxon captive.',
          effects: { army: 15, church: -20 },
          goto: 'sq_odin_blot_captive' },
        { text: 'Give the god Kolfaxi, your own warhorse.',
          effects: { kin: 10 },
          goto: 'sq_odin_horse' },
        { text: 'Free the Saxon tonight, and make it look as though the god took him himself.',
          effects: { church: 10, folk: 5 },
          hint: 'Risky. If the trick is discovered, the Great Army will not forgive it.',
          goto: 'sq_odin_night' }
      ])
    ],

    sq_odin_blot_captive: [
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', fade: 'black', ambient: 'wind', music: 'ritual',
          caption: 'First light. Midwinter. The whole steading climbs the hill in silence, a long line of torches in the blue snow.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'panRight', sfx: 'drum',
          caption: 'Drums. One beat for every step. Sigtrygg walks at the head with an ox on a rope. Behind him, his son leads a man on a rope.' },
        { closeup: { id: 'saxon_warrior', mood: 'neutral' },
          caption: 'Tidhelm Eadsige\u2019s son walks with his hands bound in front of him and his chin up. He is singing. Very quietly, in Latin.' },
        { closeup: { id: 'saxon_warrior', mood: 'sad' }, who: 'saxon_warrior', name: TIDHELM, mood: 'sad', lang: 'english',
          text: '*Miserere mei, Deus, secundum magnam misericordiam tuam...* Have mercy on me, O God, according to thy great mercy...' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'zoomIn', sfx: 'drum',
          caption: 'The Danes do not understand a word. Some laugh. Most do not. A man singing to his god on his way to another man\u2019s god is a thing even Danes respect.' },
        { closeup: { id: 'thorvald', mood: 'neutral' }, who: 'thorvald', mood: 'neutral', lang: 'norse',
          text: 'Odin. Hanged-God. Raven-God. Father of the slain. The house of Sigtrygg gives you this man, from the hand of Ulfr, Sigtrygg\u2019s son. See the gift. See the giver.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, sfx: 'heartbeat',
          caption: 'The rope is in Ulfr\u2019s scarred hand. Thorvald holds out his own. For one moment, neither hand moves.' },
        { closeup: { id: 'saxon_warrior', mood: 'neutral' }, who: 'saxon_warrior', name: TIDHELM, mood: 'neutral', lang: 'english',
          text: 'It\u2019s all right. Give it him. It\u2019s not you doing it. Tell Aelfled I didn\u2019t run.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'shake', fade: 'red', sfx: 'drum',
          caption: 'The oak. The rope. The spear. Odin\u2019s way, the oldest way. The singing stops.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'zoomOut', fade: 'black', sfx: 'thunder',
          caption: 'Ravens rise out of the oaks all at once, a black storm of wings, and the whole hill roars.' }
      ]),
      B('sacred_grove', 'snow', 'drift'),
      A('wind'),
      M('ritual'),
      N('Afterwards, there is the ox, and the boar, and the blood sprinkled on the god-posts with a bundle of fir twigs, and the feasting. You do not remember most of it.'),
      N('Thorvald comes to you while the meat is roasting. He has something in his fingers: a long black feather, glossy as oil.'),
      S('thorvald', 'It fell from the oak while he died. The god\u2019s own bird dropped it at your feet. I saw it. Keep it, wolf. Odin marks his own.', 'neutral', NOR),
      E(Object.assign({ item: 'raven_feather', flags: { sq_odin_captive_given: true, sq_odin_done: true }, xp: 20 }, odinQuest('done', 'At the midwinter blot you gave Odin the Saxon captive Tidhelm Eadsige\u2019s son. He went to the oak singing. Thorvald gave you a raven\u2019s feather that fell while he died. The Army saw whose you are.'))),
      AS('dane_warrior', ASGEIR, 'Well given, steersman. Well given. Let Hrolf\u2019s lot whisper now.', 'neutral', NOR),
      IF({ min: { bond_eydis: 1 } }, [
        N('Eydis is quiet all through the feast. Once she catches your eye across the fire, and looks away first, which she never does.')
      ]),
      T('*Tell Aelfled I didn\u2019t run.* I don\u2019t know who Aelfled is. I don\u2019t know where Repton is, not really. I\u2019ll never be able to tell her anything.'),
      T('He sang in Latin, on his way up the hill. The same song the monks sang at Haldwick when my mother died. I didn\u2019t know I remembered it until this morning.'),
      IF({ flag: 'sq_odin_spoke_english' }, [
        T('He said it wasn\u2019t me doing it. He said it to comfort *me*. A dead man\u2019s kindness is a very heavy thing to carry.')
      ]),
      G(HUB)
    ],

    sq_odin_horse: [
      B('steading_winter', 'snow', 'drift'),
      A('night'),
      M('sorrow'),
      N('You stay with him the rest of the night.'),
      N('You give him the last of the winter apples, all of them, a whole sack, and let him eat until he is sick of apples. You brush him until his black coat shines like a wet stone under the lantern. You comb out his mane and tail and plait them, the way the Danes plait a horse for a wedding.'),
      N('He does not understand any of it. He enjoys it enormously.'),
      S('player', 'You\u2019re a fool. You\u2019re a thief and a fool and the handsomest horse in Northumbria.', 'neutral', ENG),
      S('player', 'You\u2019re going to carry a god tomorrow. A one-eyed old god with a long grey beard. Don\u2019t bite him.', 'sad', ENG),
      N('Kolfaxi pushes his nose into your chest and blows, and stamps once, and leans his whole weight against you until you have to brace your feet in the straw.'),
      T('Sigtrygg gave him to me on my eighteenth name-day. He said, \u201cHe\u2019s too much horse for you.\u201d I said, \u201cThen I\u2019ll grow.\u201d He laughed so hard he had to sit down.'),
      T('I\u2019m giving away the best gift my father ever gave me, so I don\u2019t have to give away a boy who prays to Saint Chad. I don\u2019t know if that makes me a better Dane or a worse one.'),
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', fade: 'black', ambient: 'wind', music: 'ritual',
          caption: 'First light. Midwinter. The whole steading climbs the hill in silence, a long line of torches in the blue snow.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'panRight', sfx: 'drum',
          caption: 'Drums. One beat for every step. Sigtrygg walks at the head with an ox on a rope. Behind him, his son leads a black stallion with ribbons in its mane.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'zoomIn',
          caption: 'A murmur goes along the line of torches. Everyone knows that horse. Everyone knows whose it is.' },
        { closeup: { id: 'sigtrygg', mood: 'sad' },
          caption: 'Sigtrygg looks back once, and sees the horse, and his face does something nobody else notices. Then he faces front, and walks on.' },
        { closeup: { id: 'thorvald', mood: 'neutral' }, who: 'thorvald', mood: 'neutral', lang: 'norse',
          text: 'Odin. Rider of Sleipnir. The house of Sigtrygg gives you this horse, from the hand of Ulfr, who loved it. A gift that costs. See the gift. See the cost.' },
        { closeup: { id: 'ulfr', mood: 'sad' }, sfx: 'heartbeat',
          caption: 'Kolfaxi stands quiet under the oak, ears pricked, looking at his master to see what game this is. He trusts you. He has always trusted you.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'zoomOut', fade: 'black', sfx: 'drum',
          caption: 'Ulfr puts his hand flat on the black neck, and does not take it away until it is done.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'drift', fade: 'in', sfx: 'thunder',
          caption: 'Ravens rise out of the oaks all at once, a black storm of wings. The hill is silent. Nobody cheers a gift like that.' }
      ]),
      B('sacred_grove', 'snow', 'drift'),
      A('wind'),
      N('Afterwards, there is the ox, and the boar, and the feasting. Kolfaxi\u2019s head is set on a pole at the edge of the grove, facing the steading, the old way, so that the god may look out through his eyes and keep the place safe.'),
      N('Thorvald comes to you while the meat is roasting. He has something in his fingers: a long black feather, glossy as oil.'),
      S('thorvald', 'It fell from the oak while your horse died. The god\u2019s own bird dropped it at your feet. Keep it, wolf. The god does not forget a gift that costs.', 'neutral', NOR),
      E(Object.assign({ item: 'raven_feather', flags: { horse_sacrificed: true, sq_odin_done: true }, xp: 20 }, odinQuest('done', 'At the midwinter blot you gave Odin your own warhorse, Kolfaxi, rather than the Saxon captive Tidhelm. Thorvald gave you a raven\u2019s feather. \u201cThe god does not forget a gift that costs.\u201d'))),
      N('Sigtrygg finds you after, by the pole. He does not look at the horse\u2019s head. He looks at you.'),
      S('sigtrygg', 'That was a son\u2019s gift. Not a raider\u2019s. A son\u2019s.', 'neutral', NOR),
      S('sigtrygg', 'You gave the god something you loved, so you wouldn\u2019t have to give him something you pitied. Don\u2019t think I don\u2019t know the difference. I knew it before you were born.', 'sad', NOR),
      E({ bond: { sigtrygg: 1 } }),
      IF({ min: { bond_eydis: 1 } }, [
        S('eydis', 'Grani\u2019s yours till spring. She bites too. You\u2019ll feel right at home.', 'sad', NOR)
      ]),
      N('That night, passing the byre, you hear the Saxon praying again. He has heard, from the thralls, what went up the hill in his place.'),
      AS('saxon_warrior', TIDHELM, '*...and keep the Dane who gave his horse. I don\u2019t know his name. You do.*', 'sad', ENG),
      C('Tidhelm does not know you are outside the door.', [
        { text: '(In English, through the door:) \u201cHis name is Aldric.\u201d',
          effects: { name: 1 },
          then: [
            N('The praying stops. Silence. Then, quietly:'),
            AS('saxon_warrior', TIDHELM, 'Aldric. God keep you, Aldric. Whoever you are.', 'sad', ENG),
            T('I gave my horse to Odin, and a Saxon prays to Christ for me in a Danish byre. Thorvald would say the gods are laughing. Any monk in Northumbria would say the same, and both of them would be right.')
          ] },
        { text: 'Walk on. Let him pray.',
          then: [
            T('He\u2019ll be sold in the spring, with the rest. Frisia, or Ireland, or Dublin. I haven\u2019t saved him. I\u2019ve only given him longer.'),
            T('Longer is something. Ask anyone who hasn\u2019t got it.')
          ] }
      ]),
      G(HUB)
    ],

    sq_odin_night: [
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', fade: 'black', ambient: 'night', music: 'tension',
          caption: 'The dead middle of the night. The steading sleeps under a foot of new snow. Even the dogs have gone in.' },
        { bg: 'slave_pen_night', fx: 'smoke', camera: 'zoomIn', sfx: 'door',
          caption: 'The byre door. A bar on the outside. Ulfr lifts it the way a thief lifts a latch: slowly, an inch at a time.' },
        { closeup: { id: 'saxon_warrior', mood: 'shock' }, sfx: 'chain',
          caption: 'The Saxon wakes to a Dane crouched over him with a seax. He opens his mouth to shout. A scarred hand closes over it.' }
      ]),
      B('slave_pen_night', 'smoke', 'drift'),
      A('night'),
      S('player', 'Quiet. Quiet. I\u2019m getting you out. Don\u2019t make a sound, or we both hang from that oak.', 'neutral', ENG),
      N('The chain is old, and the staple in the post is older. Three hard twists with the seax-point and it comes away in a shower of rotten wood.'),
      IF({ flag: 'sq_odin_spoke_english' }, [
        AS('saxon_warrior', TIDHELM, 'You. The one who talks like us. I knew it. I *knew* God hadn\u2019t sent you to look at me for nothing.', 'shock', ENG)
      ], [
        AS('saxon_warrior', TIDHELM, 'You\u2019re *English*? Mother of God. A Dane who talks like a Northumbrian. Am I dreaming? Have they killed me already?', 'shock', ENG)
      ]),
      T('Now the hard part. In the morning, the whole steading will come for him. When they find an empty chain, they have to believe the god took his gift himself. Thorvald has to believe it.'),
      C('A god doesn\u2019t leave a cut rope and nothing else. You need blood.', [
        { text: 'Wake Gytha. She works in the kitchen; there\u2019s a pig hung for the feast.',
          if: { all: [{ any: [{ flag: 'ch1_defended_gytha' }, { flag: 'ch1_spoke_english_gytha' }] }, { notFlag: 'sq_thrall_done' }] },
          effects: { flag: 'sq_odin_blood' },
          then: [
            N('Gytha comes to the kitchen door in her shift with a knife already in her hand, as if she has been waiting all her life for someone to wake her in the night with a reason.'),
            N('You tell her in two sentences. She asks nothing. She fills a crock from the hanging pig, warm still, and puts it in your hands, and shuts the door, and you hear the bar go down.'),
            T('She didn\u2019t even ask who it was for. A Saxon in chains, a Saxon in the kitchen, a Saxon with a crock of pig\u2019s blood. Maybe that\u2019s all she needed to know.')
          ] },
        { text: 'Cut your own arm. Blood is blood. The god won\u2019t know the difference.',
          effects: { hp: -10, flag: 'sq_odin_blood' },
          then: [
            N('You roll up your sleeve, set your teeth, and draw the seax across the meat of your forearm, below the old scars, where your sleeve will hide it.'),
            N('It bleeds well. You let it run down your fingers onto the chain, the straw, the stall-post, the threshold, and out into the snow in fat red coins. Tidhelm watches with his mouth open.'),
            AS('saxon_warrior', TIDHELM, 'You\u2019re bleeding for me. A Dane. Bleeding for me.', 'shock', ENG),
            S('player', 'Not for you. For the god. He\u2019s owed some blood tonight. He can have mine.', 'neutral', ENG),
            T('Saxon blood, Bjarki called it. Thin as whey. Let\u2019s see if Odin can tell.')
          ] },
        { text: 'No blood. A broken chain will have to do.',
          then: [
            T('No blood. A god who takes a man and leaves no blood. Thorvald might believe it. Thorvald believes stranger things before breakfast.')
          ] }
      ]),
      C('And tracks. Something has to have come for him in the night. Your wolf-pelt mantle still has the paws on it.', [
        { text: 'Do it properly: forepaws and hindpaws, the way a wolf really walks, all the way to the trees.',
          effects: { hp: -5, flag: 'sq_odin_tracks_good' },
          then: [
            N('It takes the best part of an hour. You crouch in the snow with a stiff wolf-paw in each hand, setting them down the way you have seen wolves walk a thousand times on winter hunts: hind foot in the print of the fore, a long steady line, two wolves side by side.'),
            N('From the byre door, across the yard, up to the dark of the treeline. Then back, walking in your own boot-prints, then sweeping them out with a fir branch. Your hands are dead with cold by the end. Your fingers will not close.'),
            T('Two wolves. Geri and Freki, Odin\u2019s own hounds. If Thorvald wants a sign from the god, I\u2019ve written him one in the snow.')
          ] },
        { text: 'Press a few forepaw marks by the byre door. Quickly, before anyone wakes.',
          effects: { flag: 'sq_odin_tracks_poor' },
          then: [
            N('You press a scatter of paw-prints into the fresh snow by the byre door with the dangling forepaws of your mantle. A dozen. Twenty. It looks like something came here. Probably.'),
            T('It\u2019ll do. It\u2019s dark. It\u2019s snowing. Nobody looks hard at snow.')
          ] },
        { text: 'No tracks. The snow is falling; let it cover everything.',
          then: [
            T('Snow covers everything. Let the god have come and gone like the wind. Thorvald likes a mystery.')
          ] }
      ]),
      N('You take Tidhelm out by the back of the byre and down to the river. The ice is thick and grey and goes on for ever. On the far bank, the dark line of the wood, and beyond it the old road south.'),
      S('player', 'Cross the ice. Keep the river on your right till dawn, then go south. Find the Roman road. Walk by night. In six days you\u2019ll be on the Trent.', 'neutral', ENG),
      C('Tidhelm is shivering in his shirt. He has nothing: no cloak, no food, no weapon.', [
        { text: 'Give him your seax. He\u2019ll need it more than you.',
          effects: { folk: 2 },
          then: [
            N('You put it in his hand, hilt first. He looks at it as if you had given him a relic.'),
            AS('saxon_warrior', TIDHELM, 'A Danish seax. My father\u2019ll have it on the wall. He\u2019ll tell everyone I took it off a Dane. I\u2019ll let him.', 'smile', ENG)
          ] },
        { text: 'Give him food and a few pieces of silver. (3 silver)',
          requires: { min: { silver: 3 } }, requiresText: 'Needs 3 silver',
          effects: { silver: -3, folk: 2 },
          then: [
            N('A twist of bread and cheese from your hut, and three pieces of hack-silver. Enough for a ferry. Enough for a bed in a barn, if he finds a kind farmer.'),
            AS('saxon_warrior', TIDHELM, 'Danish silver. Stamped with a sword one side and a cross on the other. Even your money can\u2019t decide what it is.', 'smile', ENG)
          ] },
        { text: 'Give him your old cloak.',
          then: [
            N('You strip off the brown cloak from under your mantle and wrap it round him. It is too big. It smells of horse. He holds it closed at the throat with both fists.')
          ] }
      ]),
      AS('saxon_warrior', TIDHELM, 'I\u2019ll light a candle for you at St. Chad\u2019s. Every Lammas, till I die. What name shall I tell the saint?', 'neutral', ENG),
      C('The far bank is waiting. Dawn is not far off.', [
        { text: '\u201cAldric.\u201d',
          effects: { name: 1 },
          then: [
            AS('saxon_warrior', TIDHELM, 'Aldric. Aldric of the Danes. The saint will be confused. I\u2019ll explain.', 'smile', ENG)
          ] },
        { text: '\u201cUlfr.\u201d',
          effects: { name: -1 },
          then: [
            AS('saxon_warrior', TIDHELM, 'Ulfr. Wolf. All right. A candle for a wolf. Saint Chad was a kind man. He\u2019ll manage.', 'smile', ENG)
          ] },
        { text: '\u201cNo name. Just go.\u201d',
          then: [
            AS('saxon_warrior', TIDHELM, 'The Dane from the byre, then. The saint will know.', 'neutral', ENG)
          ] }
      ]),
      N('He goes out onto the ice, a small dark figure in the falling snow, sliding and stumbling and not looking back. You watch until you cannot see him. Then you watch the place where he was.'),
      E(odinQuest('active', 'You freed the Saxon captive Tidhelm in the night and sent him south across the ice. At dawn the steading will come for the god\u2019s gift and find an empty chain. Thorvald must believe the god took it himself.')),
      G('sq_odin_blot_fake')
    ],

    sq_odin_blot_fake: [
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', fade: 'black', ambient: 'wind', music: 'ritual',
          caption: 'First light. Midwinter. Drums on the hill. The whole steading gathers in the yard with torches to bring the god\u2019s gift up to the grove.' },
        { bg: 'slave_pen_night', fx: 'smoke', camera: 'zoomIn', sfx: 'door',
          caption: 'Asgeir opens the byre door. Asgeir stops. Asgeir says a word that is not fit for a holy day.' },
        { bg: 'slave_pen_night', fx: 'smoke', camera: 'panLeft', sfx: 'chain',
          caption: 'An empty chain. A staple torn out of the post. And the snow outside the door, trampled and marked.' },
        { closeup: { id: 'thorvald', mood: 'neutral', detail: 'eyes' }, sfx: 'heartbeat',
          caption: 'Thorvald the Godi pushes through the crowd, and kneels in the snow, and looks. He looks for a very long time.' }
      ]),
      B('steading_winter', 'snow', 'zoomIn'),
      A('crowd'),
      M('tension'),
      IF({ flag: 'sq_odin_blood' }, [
        N('Blood on the straw. Blood on the threshold, black in the torchlight. Blood in the snow, a trail of it, already freezing.')
      ], [
        N('No blood. Not a drop. Only the empty chain, and the torn-out staple, and the trampled snow.')
      ]),
      IF({ flag: 'sq_odin_tracks_good' }, [
        N('And tracks. Big ones. Two sets, side by side, from the byre door across the yard to the trees: the long, easy, hind-in-fore stride of hunting wolves.')
      ]),
      IF({ flag: 'sq_odin_tracks_poor' }, [
        N('And tracks by the door: a scatter of paw-prints, a dozen, twenty, pressed in the fresh snow.')
      ]),
      N('The crowd is very quiet. Thorvald runs his fingers over the snow. He touches the chain. He sniffs his fingers. He turns his antlered head, slowly, and looks up the line of faces until he finds yours.'),
      C('Thorvald\u2019s eyes are on you. Every eye on the steading is on Thorvald.', [
        { text: '(Say nothing. Let Thorvald read the signs.)',
          default: true,
          effects: { flag: 'sq_odin_calm' },
          then: [
            N('You say nothing. You keep your face as still as a carved post. You think about the river, and the ice, and a small figure walking away into the snow, and not about anything else.')
          ] },
        { text: '\u201cWolves! Odin sent his wolves in the night!\u201d',
          effects: { flag: 'sq_odin_overeager' },
          then: [
            S('player', 'Wolves! Look at it, all of you! The god sent his wolves for his gift in the night!', 'shock', NOR),
            N('A gasp goes through the crowd. Some of them make the hammer-sign. Thorvald does not. Thorvald looks at you a moment longer than he did before.')
          ] },
        { text: 'Point to the tracks in the snow.',
          effects: { flag: 'sq_odin_pointed' },
          then: [
            S('player', 'Thorvald. There. The tracks.', 'neutral', NOR),
            N('He follows your pointing finger. He gets up off his knees, and walks to the tracks, and crouches again, and looks at them very closely indeed.')
          ] }
      ], 8),
      IF({ min: { bond_eydis: 3 } }, [
        N('A voice from the crowd, clear and loud and carrying, the voice of a shieldmaiden used to shouting over a shield-wall.'),
        S('eydis', 'I heard them. In the night. I heard wolves at the byre. I swear it by Freyja, I heard them, and I was too afraid to look.', 'neutral', NOR),
        N('Eydis Sigtryggsdottir, who has never been too afraid to look at anything in her life, meets Thorvald\u2019s eye without blinking. Then she meets yours.'),
        T('She knows. She knows, and she\u2019s just sworn a false oath on a holy morning in front of the whole steading. For me.')
      ]),
      IF(ODIN_SUCCESS, [
        G('sq_odin_fake_success')
      ], [
        G('sq_odin_fake_caught')
      ])
    ],

    sq_odin_fake_success: [
      B('sacred_grove', 'snow', 'zoomIn'),
      A('wind'),
      M('ritual'),
      N('Thorvald stands. He raises his rune-staff over his head, and the whole yard goes silent, even the dogs.'),
      S('thorvald', 'The god has taken his own!', 'neutral', NOR),
      S('thorvald', 'Geri and Freki, the Greedy One and the Ravener, his own two wolves, came down from the grove in the night and took the gift from the byre before it could be given. The god did not wait. The god was *hungry*.', 'neutral', NOR),
      S('thorvald', 'This is a great sign. A very great sign. In sixty winters I have never seen the god take a gift with his own teeth. This house is watched. This house is *chosen*.', 'smile', NOR),
      X('cheer'),
      N('The yard erupts. Men bang their shields. Women weep. Asgeir kisses his hammer-amulet and then, after a moment\u2019s thought, Kolbeinn. The procession goes up the hill singing, with the ox and the boar, and the blot is the merriest anyone can remember.'),
      N('Only once, at the feast afterwards, does Thorvald look at you across the fire. He raises his horn to you, very slightly. Then he drinks.'),
      E(Object.assign({ flags: { sq_odin_faked: true, sq_odin_done: true }, xp: 25 }, odinQuest('done', 'You freed the Saxon captive Tidhelm and sent him south across the ice, then let the steading believe Odin\u2019s wolves took the god\u2019s gift in the night. Thorvald called it a great sign. If he knows better, he has not said so.'))),
      T('Somewhere south of here, a boy from the Trent is walking through the snow by night, with his eyes on the Roman road and Saint Chad in his mouth.'),
      T('And up here, a whole steading is singing to Odin for a miracle I made with a wolf-skin and a crock of blood. I should feel like a liar. I feel like a skald.'),
      IF({ flag: 'sq_odin_tracks_good' }, [
        T('Thorvald knelt over those tracks for a long time. Hind in fore. Two wolves. He\u2019s hunted wolves for sixty years. He knows how they walk. He knows how *I* walk.'),
        T('...Maybe he just liked the story better. Sigtrygg would understand that.')
      ]),
      G(HUB)
    ],

    sq_odin_fake_caught: [
      B('steading_winter', 'snow', 'shake'),
      A('crowd'),
      M('tension'),
      N('Thorvald stands. He does not raise his staff. He holds up the torn-out staple from the stall-post between finger and thumb, so that the torches catch it.'),
      IF({ all: [{ flag: 'sq_odin_pointed' }, { flag: 'sq_odin_tracks_poor' }] }, [
        S('thorvald', 'Forepaws. Only forepaws. Twenty of them, all in a heap by the door, and not one hind foot among them, and not one track going away.', 'angry', NOR),
        S('thorvald', 'What kind of wolf walks on its hands, Ulfr Sigtryggsson? What kind of wolf comes to a byre and goes home by flying?', 'angry', NOR)
      ], [
        IF({ notFlag: 'sq_odin_blood' }, [
          S('thorvald', 'Wolves came, and ate a grown man, and left not one drop of blood on the straw? Not one?', 'angry', NOR),
          S('thorvald', 'The staple was twisted out of the post. Twisted. With a blade. I can see the marks of the point. Wolves do not carry seaxes, even Odin\u2019s.', 'angry', NOR)
        ], [
          IF({ notFlag: 'sq_odin_tracks_good' }, [
            S('thorvald', 'Blood, yes. Blood on the straw, blood on the door. And no tracks. Nothing came, and nothing went, and a man vanished, bleeding, through the air.', 'angry', NOR),
            S('thorvald', 'And this blood is too thin and too fresh. This is not a man\u2019s death-blood. This is a scratch. A *gift* of blood, from someone who wanted it seen.', 'angry', NOR)
          ], [
            S('thorvald', 'And the one who shouted *wolves* the loudest, before anyone had seen a single track, was the one man here who speaks the captive\u2019s tongue.', 'angry', NOR)
          ])
        ])
      ]),
      N('A long, ugly murmur goes through the crowd, like surf on stones. You hear the words in it. *Saxon. Saxon trick. Sigtrygg\u2019s Saxon.*'),
      S('thorvald', 'Someone has cheated the god on the morning of his blot. Someone has stolen the god\u2019s gift and dressed the theft in the god\u2019s own wolves. I have never seen such a thing, in sixty winters.', 'angry', NOR),
      CS([
        { closeup: { id: 'sigtrygg', mood: 'angry' }, sfx: 'footstep',
          caption: 'Sigtrygg the Grey steps out of the crowd and stands beside his son. He does not look at Ulfr. He looks at Thorvald.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' }, who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'The god is owed a gift from my house, and my house will pay it. Take my white ox, godi. The great one, the one I was keeping for my own grave-ale.' },
        { closeup: { id: 'thorvald', mood: 'angry' }, who: 'thorvald', mood: 'angry', lang: 'norse',
          text: 'The god will take your ox, Sigtrygg. The god will also remember. So will every man who stands in this yard.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'zoomOut', fade: 'black', sfx: 'drum',
          caption: 'The procession goes up the hill in silence. Nobody sings. Nobody walks beside Ulfr Sigtryggsson.' }
      ]),
      E(Object.assign({ army: -25, flags: { sq_odin_caught: true, sq_odin_done: true }, xp: 15 }, odinQuest('done', 'You freed the Saxon captive Tidhelm and tried to make it look as though Odin\u2019s wolves took him. Thorvald saw through it before the whole steading. Sigtrygg paid the god with his own white ox. The Army will not forget.'))),
      B('steading_winter', 'snow', 'drift'),
      A('wind'),
      M('sorrow'),
      N('That night Sigtrygg finds you in the stable, sitting in Kolfaxi\u2019s straw with your back to the wall.'),
      S('sigtrygg', 'Hrolf\u2019s men will have this all over Jorvik by tomorrow noon. Sigtrygg\u2019s Saxon cheated Odin for a Christ-man. They\u2019ll be singing it by the spring.', 'neutral', NOR),
      S('sigtrygg', 'Was he worth it? The boy from the Trent. Was he worth my white ox, and your good name, and the god\u2019s eye on this house?', 'neutral', NOR),
      C('Sigtrygg is waiting. He sounds less angry than tired.', [
        { text: '\u201cYes.\u201d',
          effects: { name: 1 },
          then: [
            N('Sigtrygg looks at you for a long moment. Then, unexpectedly, he laughs: one short bark, like a dog surprised.'),
            S('sigtrygg', 'Yes. Ha. Just *yes*. Your father would have said that.', 'sad', NOR),
            N('He stops. He looks as if he has bitten his own tongue.'),
            S('sigtrygg', '...Your father. Me. I would have said that. When I was young and stupid.', 'neutral', NOR),
            T('*Your father would have said that.* He didn\u2019t mean himself. For one breath he didn\u2019t mean himself at all.')
          ] },
        { text: '\u201cI\u2019m sorry about the ox.\u201d',
          effects: { bond: { sigtrygg: 1 } },
          then: [
            S('sigtrygg', 'Ha. The ox. You cheat a god before the whole steading and you\u2019re sorry about the *ox*.', 'smile', NOR),
            S('sigtrygg', 'Good. That ox was going to be my grave-ale. Now I\u2019ll have to live longer and fatten another one. Perhaps that\u2019s what the god intended.', 'smile', NOR)
          ] }
      ]),
      T('Somewhere south of here, a boy from the Trent is walking through the snow by night. I got that much right. Everything else, I got wrong in front of everyone.'),
      G(HUB)
    ]
  });

  /* ######################################################################################
   * 3. BJARKI'S BLOOD-FEUD  (only if Bjarki died on the holmgang cloak)
   * ################################################################################### */
  var FEUD_TWO = { any: [
    { all: [{ flag: 'sq_feud_arg_law' }, { flag: 'sq_feud_arg_witness' }] },
    { all: [{ flag: 'sq_feud_arg_law' }, { flag: 'sq_feud_arg_axe' }] },
    { all: [{ flag: 'sq_feud_arg_witness' }, { flag: 'sq_feud_arg_axe' }] }
  ] };
  var FEUD_ONE = { any: [{ flag: 'sq_feud_arg_law' }, { flag: 'sq_feud_arg_witness' }, { flag: 'sq_feud_arg_axe' }] };

  Game.registerScenes({

    sq_feud_start: [
      CARD('Bjarki\u2019s Blood-Feud', 'A brother\u2019s blood calls for blood, or its price', 'Sigtrygg\u2019s steading, near Jorvik'),
      SCS(function (sp) { return [
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'fog' : 'snow', camera: 'drift', fade: 'in', ambient: 'wind', music: 'tension',
          caption: 'Dawn. Somebody is hammering on the door of Ulfr\u2019s sleeping-hut with the flat of a fist.' },
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'fog' : 'snow', camera: 'zoomIn', sfx: 'door',
          caption: 'Old Asgeir, white-faced, pointing with his chin at something just outside the door, as if he does not want to touch it even with his finger.' },
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'fog' : 'snow', camera: 'zoomIn', sfx: 'heartbeat',
          caption: 'A hazel pole, driven deep into the ground. On top of it, a horse\u2019s skull, its empty eyes turned on the door. Down the pole, runes, cut fresh and rubbed with something dark.' },
        { closeup: { id: 'thorvald', mood: 'angry' }, who: 'thorvald', mood: 'angry', lang: 'norse',
          text: 'A nithing-pole. \u201cHere I raise this pole against Ulfr Saxon-dog, kin-slayer, nithing. May the land-spirits turn from him. May his hall find no rest.\u201d' },
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'fog' : 'snow', camera: 'panLeft', sfx: 'horn',
          caption: 'Down the road from the ford, three riders come at a walk. They do not hurry. Men who have come to declare a blood-feud never hurry.' }
      ]; }),
      SB('drift', 'fog'),
      A('wind'),
      E(Object.assign({ codex: 'bjarki_brother' }, feudQuest('active', 'Bjarki\u2019s three brothers have raised a nithing-pole at your door and declared blood-feud for the death of their brother on the holmgang cloak.'))),
      N('They rein in at the edge of the yard: three big men with Bjarki\u2019s jaw and Bjarki\u2019s shaved temples and the same blue lines inked down their arms. Bjarki\u2019s brothers. Hrolf\u2019s sister\u2019s sons.'),
      N('The eldest is the heaviest, grey already in his beard, slow and careful in everything. The middle one has a broken nose and a ready sneer. The youngest is hardly more than a boy, and he has Bjarki\u2019s face. Exactly Bjarki\u2019s face. It is like seeing a dead man ride up the road.'),
      AS('bjarki_brother', KOLR, 'I am Kolr, son of Hallgerd, Hrolf\u2019s sister. These are my brothers, Geirr and Solvi. Bjarki was the fourth of us.', 'neutral', NOR),
      AS('bjarki_brother', KOLR, 'By the law of the North, a brother\u2019s blood calls for blood or for price. We are three. We will have one or the other before the cuckoo calls in the spring.', 'neutral', NOR),
      AS('bjarki_brother', GEIRR, 'Blood. I vote blood. Let\u2019s see what colour a Saxon dog bleeds when he\u2019s not standing behind a jarl\u2019s law.', 'angry', NOR),
      AS('bjarki_brother', SVEIN, 'He was my twin.', 'sad', NOR),
      N('The youngest says it quietly, as if to himself.'),
      AS('bjarki_brother', SVEIN, 'He had my face. Every morning I wake up and I go to the water-trough and he\u2019s there, looking at me, dead. You did that. Every morning, for the rest of my life.', 'sad', NOR),
      IF({ flag: 'ch1_took_bjarki_axe' }, [
        AS('bjarki_brother', KOLR, 'And you took his axe off the cloak. Like a thief takes the cloak off a corpse. The law allowed it. The law allows a great many things.', 'angry', NOR)
      ], [
        N('Across Kolr\u2019s saddle-bow lies an axe you know: blue-stained runes on the haft, silver wire running in the shape of a beast along the blade. Bjarki\u2019s axe. The one you gave back for his pyre.'),
        AS('bjarki_brother', KOLR, 'You gave us his axe, for the pyre. We did not burn it. Bjarki would not have wanted it burned while you still walk.', 'neutral', NOR)
      ]),
      C('Three brothers are waiting for your answer. Half the steading is watching from the doorways.', [
        { text: '\u201cHe called the challenge. He knew the law. So did you.\u201d',
          effects: { army: 2 },
          then: [
            S('player', 'Bjarki called the challenge under Sigtrygg\u2019s roof at Yule, before the god-posts. He chose the cloak. He chose the iron. I gave him every chance the law gives.', 'neutral', NOR),
            AS('bjarki_brother', KOLR, 'Yes. And the law also says a man\u2019s kin may ask his price. We are asking.', 'neutral', NOR)
          ] },
        { text: '\u201cI\u2019m sorry for your brother. I mean that.\u201d',
          effects: { kin: 2 },
          then: [
            S('player', 'I\u2019m sorry for him. He was a fool with his mouth, but he fought well, and he died well. I\u2019m sorry it was me.', 'sad', NOR),
            N('Geirr spits. Solvi looks away. But Kolr looks at you a long moment, and something in his heavy face shifts, a very little.'),
            AS('bjarki_brother', KOLR, 'Sorry is cheap, Sigtryggsson. But I\u2019ll remember you said it. I\u2019ll remember it was the first thing you said.', 'neutral', NOR)
          ] },
        { text: '\u201cCome and take your price, then. All three of you.\u201d',
          effects: { army: 2, kin: -2 },
          then: [
            N('Geirr is off his horse with his hand on his axe before you have finished speaking. Kolr leans down and catches him by the collar without seeming to hurry, and holds him there, kicking, like a man holding a dog.'),
            AS('bjarki_brother', KOLR, 'Not here. Not in Sigtrygg\u2019s yard. There is a law, Geirr. Even for Saxons.', 'neutral', NOR)
          ] }
      ]),
      AS('bjarki_brother', KOLR, 'Hear the three roads, then, and choose. A man should always know his roads.', 'neutral', NOR),
      AS('bjarki_brother', KOLR, 'Pay the wergild. ' + WERGILD + ' pieces of silver, the price of a free Dane of good kin. Paid before witnesses, and the feud is ended.', 'neutral', NOR),
      AS('bjarki_brother', KOLR, 'Or meet us with iron, at the ford, at first light. One after another, as the old law allows. If you stand at the end, the feud is ended.', 'neutral', NOR),
      AS('bjarki_brother', KOLR, 'Or take it to the Thing, if you think the lawspeaker loves a Saxon better than he loves Hrolf\u2019s kin. Let the law say what you owe.', 'neutral', NOR),
      AS('bjarki_brother', GEIRR, 'Choose the iron. Please. I\u2019m *begging* you. Choose the iron.', 'smile', NOR),
      N('They turn their horses and ride back down to the ford. The horse\u2019s skull watches you from its pole with its empty eyes. Nobody on the steading will touch it, not even Asgeir. It is bad luck to pull down a nithing-pole. It is worse luck to leave it up.'),
      E(feudQuest('active', 'Bjarki\u2019s brothers Kolr, Geirr and Solvi have offered you three roads: pay a wergild of ' + WERGILD + ' silver, fight all three of them at the ford, or take the feud to the Thing for judgment.')),
      G('sq_feud_counsel')
    ],

    sq_feud_counsel: [
      IF(SPRING, [B('sigtrygg_hall_yule', 'smoke', 'drift')], [B('sigtrygg_hall_yule', 'embers', 'drift')]),
      A('fire'),
      M('tension'),
      N('That evening, in the hall, the family sits round the long-fire like a council of war: Sigtrygg on his stool, Eydis cross-legged on a bench with her axe across her knees, and Thorvald in his corner, where the smoke is thickest, saying nothing yet.'),
      S('sigtrygg', 'Pay them. Silver is cheap. Sons are not. I\u2019ve buried enough men who were too proud to pay a debt.', 'neutral', NOR),
      S('sigtrygg', 'And a man who pays his wergild like a free Dane, before witnesses, gets respect from the Army. Even Hrolf\u2019s men respect a debt paid. It\u2019s the only thing they respect.', 'neutral', NOR),
      S('eydis', 'Pay them? *Pay* them? For a challenge Bjarki made himself? Fight them. Three of them, one after another. You\u2019ve beaten better. I\u2019d fight them. I\u2019d *enjoy* it.', 'angry', NOR),
      S('sigtrygg', 'And when he\u2019s beaten Hrolf\u2019s three nephews in a ditch at dawn, girl, outside any Thing, with nobody but crows to say it was fair? What will the Army say then? What will Hrolf say?', 'neutral', NOR),
      S('eydis', 'The Army will say he\u2019s the best fighter on the river. Which he is. Mostly. After me.', 'smile', NOR),
      N('Thorvald stirs in the smoke. When he speaks, they both stop.'),
      S('thorvald', 'The holmgang was lawful. I stood on that cloak and said the words myself. Bjarki chose it. The gods judged it.', 'neutral', NOR),
      S('thorvald', 'Take it to the Thing, wolf. Let Grimkell the Lawspeaker hear it. If the law is with you, the brothers walk away with nothing, and shamed. If it is not, you pay. Either way, the law has spoken, and the feud is buried.', 'neutral', NOR),
      S('sigtrygg', 'And if Grimkell is in Hrolf\u2019s purse?', 'neutral', NOR),
      S('thorvald', 'Grimkell is in nobody\u2019s purse. Grimkell is in his own purse. That is why the law trusts him.', 'smile', NOR),
      T('Pay, and the Army calls me a man who knows his debts. Fight, and the Army calls me a brawler who beats Hrolf\u2019s kin in ditches. Go to law, and Sigtrygg\u2019s house sees me trust the law that raised me.'),
      T('A Saxon would go to a priest, or a king. A Dane goes to a Thing. I\u2019ve never once thought of going to a king.'),
      C('The fire cracks. All three of them are waiting for you.', [
        { text: 'Pay the wergild: ' + WERGILD + ' silver, before witnesses.',
          requires: { min: { silver: WERGILD } }, requiresText: 'Needs ' + WERGILD + ' silver',
          effects: { army: 10, silver: -WERGILD, flag: 'sq_feud_paid' },
          goto: 'sq_feud_pay' },
        { text: 'Meet all three brothers with iron at the ford.',
          effects: { army: -10, flag: 'sq_feud_fought' },
          goto: 'sq_feud_fight' },
        { text: 'Take the feud to the Thing, and let the lawspeaker judge.',
          effects: { kin: 5, flag: 'sq_feud_thing' },
          goto: 'sq_feud_thing' }
      ])
    ],

    sq_feud_pay: [
      SCS(function (sp) { return [
        { bg: 'holmgang_dawn', fx: sp ? 'fog' : 'snow', camera: 'drift', fade: 'black', ambient: 'wind', music: 'tension',
          caption: 'First light at the ford. The same river-meadow where the holmgang cloak was pegged out at Yule. The pegs are still there.' },
        { bg: 'holmgang_dawn', fx: sp ? 'fog' : 'snow', camera: 'zoomIn', sfx: 'footstep',
          caption: 'Witnesses: Thorvald with his staff, Asgeir and two of Sigtrygg\u2019s men, a Jorvik moneyer with his scales on a folding stool. And three brothers, waiting.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, sfx: 'chain',
          caption: 'Ulfr counts the silver into the moneyer\u2019s pan. Hack-silver, coin, a cut arm-ring. Thirty pieces, weighed and weighed again.' }
      ]; }),
      B('holmgang_dawn', 'fog', 'drift'),
      A('wind'),
      AS('dane_warrior', 'Jorvik Moneyer', 'Thirty, full weight. Good silver. One Frankish piece a little clipped, but I\u2019ll let it pass for a death.', 'neutral', NOR),
      S('thorvald', 'Before the gods and these witnesses, Ulfr Sigtryggsson pays the price of Bjarki, son of Hallgerd, to his kin. Who takes it?', 'neutral', NOR),
      AS('bjarki_brother', SVEIN, 'Not me.', 'angry', NOR),
      N('Solvi has not moved. He stands with his arms folded and his jaw set, Bjarki\u2019s face, Bjarki\u2019s stubbornness, staring at the silver as if it were dung.'),
      AS('bjarki_brother', SVEIN, 'I\u2019m not taking silver for my brother. He wasn\u2019t a horse. He wasn\u2019t a thrall. You can\u2019t put him on a scale.', 'angry', NOR),
      AS('bjarki_brother', KOLR, 'Solvi.', 'neutral', NOR),
      AS('bjarki_brother', SVEIN, 'No!', 'angry', NOR),
      AS('bjarki_brother', KOLR, 'Bjarki called the challenge. We were there. We heard him. He was drunk and he was cruel and he called a man a dog in his father\u2019s hall at Yule, and he died for it on the cloak, by the law.', 'sad', NOR),
      AS('bjarki_brother', KOLR, 'This is the law too. Take it. For our mother. She has to eat. Bjarki can\u2019t eat silver, and she can.', 'sad', NOR),
      N('A long silence. Then Solvi steps forward and takes the silver out of the moneyer\u2019s pan in both hands, all of it, roughly, so that pieces fall in the frost and Geirr has to stoop for them.'),
      AS('bjarki_brother', SVEIN, 'This doesn\u2019t make you clean, Saxon.', 'angry', NOR),
      S('player', 'I know.', 'neutral', NOR),
      CS([
        { closeup: { id: 'thorvald', mood: 'neutral' }, sfx: 'shield_hit',
          caption: 'Thorvald takes a notched hazel stick, a tally of the price, and splits it down its length with one blow of a seax.' },
        { closeup: { id: 'thorvald', mood: 'neutral' }, who: 'thorvald', mood: 'neutral', lang: 'norse',
          text: 'One half to the payer, one half to the paid. Let any man who says the debt is open match the halves. The feud is ended.' }
      ]),
      B('holmgang_dawn', 'fog', 'drift'),
      AS('bjarki_brother', KOLR, 'It\u2019s done, then. By law.', 'neutral', NOR),
      AS('bjarki_brother', KOLR, 'If we stand in the same wall this summer, Sigtryggsson, I\u2019ll stand beside you, and I\u2019ll hold my shield over you, because the law says the debt is paid. I won\u2019t like it.', 'neutral', NOR),
      S('player', 'I won\u2019t ask you to.', 'neutral', NOR),
      N('The brothers ride away. Solvi looks back once. Then the river-mist takes them.'),
      E(Object.assign({ item: 'wergild_receipt', flag: 'sq_feud_done', xp: 20 }, feudQuest('done', 'You paid Bjarki\u2019s brothers a wergild of ' + WERGILD + ' silver before Thorvald and witnesses at the ford. Thorvald split the tally-stick. The feud is ended by law, and the Army has seen Ulfr Sigtryggsson pay his debts like a free Dane.'))),
      IF(SPRING, [
        T('Thirty pieces of silver for a man. Wynstan will have something to say about that number. Christ was sold for thirty, he\u2019ll tell me, as if I didn\u2019t know. As if I hadn\u2019t heard it from a bishop in my father\u2019s hall.')
      ], [
        T('Thirty pieces of silver for a man. The priests at Haldwick used to say Christ was sold for thirty. I hadn\u2019t thought of that in fifteen years. I\u2019m thinking of it now.')
      ]),
      T('Bjarki called me a dog and died for it. Now his mother eats because of me. I don\u2019t know whether to feel better or worse. Both, I think. Mostly both.'),
      G(HUB)
    ],

    sq_feud_fight: [
      SCS(function (sp) { return [
        { bg: 'holmgang_dawn', fx: sp ? 'fog' : 'snow', camera: 'drift', fade: 'black', ambient: 'wind', music: 'battle',
          caption: 'First light at the ford. The same river-meadow where the holmgang cloak was pegged out at Yule. There is no cloak today. There is no law but the old one.' },
        { bg: 'holmgang_dawn', fx: sp ? 'fog' : 'snow', camera: 'panRight', sfx: 'footstep',
          caption: 'Three brothers stand in a line on the far bank. Asgeir and Eydis stand on this one, to say afterwards how it was done. Nobody else has come. Nobody else was told.' },
        { closeup: { id: 'bjarki_brother', mood: 'angry' }, who: 'bjarki_brother', name: SVEIN, mood: 'angry', lang: 'norse',
          text: 'Me first. He was my twin. Me first, Kolr, you promised.' },
        { closeup: { id: 'eydis', mood: 'smile' }, who: 'eydis', mood: 'smile', lang: 'norse',
          text: 'Three of them, brother. One at a time. Don\u2019t get clever and don\u2019t get tired. And don\u2019t you *dare* die, I\u2019ve got plans for the spring.' },
        { closeup: { id: 'ulfr', mood: 'angry' }, sfx: 'sword',
          caption: 'Ulfr Sigtryggsson walks out into the ford, the water to his ankles, and draws.' }
      ]; }),
      B('holmgang_dawn', 'fog', 'drift'),
      A('battle'),
      M('battle'),
      { t: 'combat',
        config: { mode: 'gauntlet', title: 'Blood-Feud: Ulfr against the Sons of Hallgerd', bg: 'holmgang_dawn',
          enemies: [{ id: 'bjarki_brother', name: SVEIN }, { id: 'bjarki_brother', name: GEIRR }, { id: 'bjarki_brother', name: KOLR }],
          loseMode: 'retry', allowYield: false },
        branches: {
          win: [
            E({ xp: 30 })
          ]
        } },
      CS([
        { bg: 'holmgang_dawn', fx: 'fog', camera: 'shake', sfx: 'shield_hit',
          caption: 'Solvi goes down first, all fury and no breath, his shield split. Then Geirr, cursing, with his own axe-haft across his throat.' },
        { bg: 'holmgang_dawn', fx: 'fog', camera: 'zoomIn', sfx: 'sword',
          caption: 'Kolr last. Kolr is slow and patient and very strong. It takes a long time. It ends with Kolr on his knees in the ford, the river running red round him, and Ulfr\u2019s blade at the side of his neck.' },
        { closeup: { id: 'bjarki_brother', mood: 'hurt' }, who: 'bjarki_brother', name: KOLR, mood: 'hurt', lang: 'norse',
          text: 'Finish it, then. That\u2019s what the old law says. Three for one. Finish it.' }
      ]),
      B('holmgang_dawn', 'fog', 'drift'),
      A('wind'),
      M('tension'),
      C('Kolr is waiting for the blade. Behind him, his brothers are watching from the bank, bleeding.', [
        { text: '\u201cNo. Bjarki\u2019s dead enough for all of us.\u201d',
          effects: { kin: 3 },
          then: [
            S('player', 'No. One of you is dead. That\u2019s enough. Bjarki\u2019s dead enough for all four of you.', 'neutral', NOR),
            N('You lower the blade. Kolr stays on his knees in the water a long moment, as if he does not trust it.'),
            AS('bjarki_brother', KOLR, 'You could have had three more. No man would have blamed you. Not even Hrolf.', 'shock', NOR),
            S('player', 'Hrolf would have thanked me. That\u2019s why.', 'neutral', NOR)
          ] },
        { text: '\u201cSwear before these witnesses that the feud is ended. Then live.\u201d',
          effects: { army: 3 },
          then: [
            S('player', 'Swear it. Before Asgeir and Eydis. By the ford and by your brother\u2019s axe. The feud is ended. Then get up and live.', 'neutral', NOR),
            AS('bjarki_brother', KOLR, 'I swear it. By the ford. By Bjarki\u2019s axe. The feud is ended.', 'neutral', NOR),
            AS('bjarki_brother', SVEIN, '*(from the bank, through blood)* ...I swear it.', 'hurt', NOR),
            AS('bjarki_brother', GEIRR, 'I swear it. Thor rot you, Saxon. I swear it.', 'angry', NOR)
          ] }
      ]),
      IF({ item: 'bjarki_axe' }, [
        N('Kolr gets up slowly. He picks his own axe out of the shallows: an old, plain, heavy thing, iron gone black with age, with a haft of ash that has been replaced so many times it is like the old ship in the saga that is all new planks.'),
        AS('bjarki_brother', KOLR, 'Our father\u2019s axe. And his father\u2019s. You already have Bjarki\u2019s. You may as well have the rest of us. By the old law, the man who stands at the end takes the iron.', 'neutral', NOR),
        E({ item: 'brothers_axe' })
      ], [
        N('Kolr gets up slowly. He picks Bjarki\u2019s axe out of the shallows, blue runes on the haft, silver wire running along the blade, and holds it out to you, haft first, the way you held it out to him at Yule.'),
        AS('bjarki_brother', KOLR, 'You gave it back once, for his pyre. I kept it to kill you with. By the old law, the man who stands at the end takes the iron. So. Take it back.', 'neutral', NOR),
        E({ item: 'bjarki_axe' })
      ]),
      AS('bjarki_brother', KOLR, 'It\u2019s done. Not by the Thing. By the iron. That\u2019s older.', 'neutral', NOR),
      S('eydis', 'That was the most beautiful thing I\u2019ve ever seen. I\u2019m going to have Hallbjorn make a song of it. A *long* song.', 'smile', NOR),
      AS('dane_warrior', ASGEIR, 'Hm. Hrolf\u2019s going to hear about this by noon. Not from me. From them.', 'neutral', NOR),
      CS([
        { bg: 'jorvik_night_ruins', fx: 'smoke', camera: 'zoomIn', fade: 'black', ambient: 'fire', music: 'tension',
          caption: 'Jorvik. That night. A room above Hrolf\u2019s ship-shed, warm with a brazier, smelling of tar.' },
        { closeup: { id: 'bjarki_brother', mood: 'hurt' }, who: 'bjarki_brother', name: GEIRR, mood: 'hurt', lang: 'norse',
          text: 'All three of us, Uncle. One after another. He didn\u2019t even breathe hard. And then he let us *live*.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' }, who: 'hrolf', mood: 'neutral', lang: 'norse',
          text: 'He let you live. In front of witnesses. So that every man in Jorvik knows Hrolf\u2019s sister\u2019s sons are alive by a Saxon\u2019s mercy.' },
        { closeup: { id: 'hrolf', mood: 'smile' }, who: 'hrolf', mood: 'smile', lang: 'norse',
          text: 'He\u2019s cleverer than his father. I\u2019ll grant him that. His father never understood that mercy is a blade too. Get out, Geirr. You\u2019re bleeding on my floor.' }
      ]),
      E(Object.assign({ flag: 'sq_feud_done' }, feudQuest('done', 'You fought Bjarki\u2019s brothers Solvi, Geirr and Kolr one after another at the ford, and beat all three, and let them live. Kolr gave you the iron by the old law. The feud is ended by the sword, but Hrolf has heard, and the Great Army thinks less of a man who brawls with Hrolf\u2019s kin outside the Thing.'))),
      SB('drift', 'fog'),
      T('Three men on their knees in a river, and I let them get up. Hrolf will call it Saxon softness. Eydis will call it a song. Sigtrygg won\u2019t call it anything, but he\u2019ll look at me across the fire tonight like he\u2019s weighing me.'),
      T('*His father never understood that mercy is a blade too.* I\u2019ll never know Hrolf said that. But I can feel it, somehow. Like weather coming.'),
      G(HUB)
    ],

    sq_feud_thing: [
      CS([
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'drift', fade: 'black', ambient: 'crowd', music: 'tension',
          caption: 'The district Thing, on the mound by the Ouse below Jorvik. Not the great Spear-Thing of midsummer: the small Thing, for boundary-stones and stolen cows and blood.' },
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'panRight', sfx: 'drum',
          caption: 'Two hundred free Danes in a ring, with their spears grounded. Half of them are Hrolf\u2019s men. They have come to see a Saxon lose.' },
        { closeup: { id: 'dane_warrior', mood: 'neutral' },
          caption: 'Grimkell the Lawspeaker sits on the speaking-stone: a thin, bald old man who has every law of the Danes in his head, word for word, and recites them like a man counting silver.' },
        { closeup: { id: 'dane_warrior', mood: 'neutral' }, who: 'dane_warrior', name: GRIMKELL, mood: 'neutral', lang: 'norse',
          text: 'Kolr, son of Hallgerd, accuses Ulfr, son of Sigtrygg, of the blood of Bjarki. Let the accuser speak. Then the accused. Then the law.' }
      ]),
      B('jorvik_thing', 'smoke', 'drift'),
      A('crowd'),
      AS('bjarki_brother', KOLR, 'My brother Bjarki was twenty winters old. He was killed on Sigtrygg\u2019s land, at Yule, by Sigtrygg\u2019s Saxon fosterling, under Sigtrygg\u2019s own godi.', 'neutral', NOR),
      AS('bjarki_brother', KOLR, 'He was killed with a trick of the Saxon fighting, a low cut no Dane would use. His blood was on the frost and his life was in the Saxon\u2019s hand, and the Saxon closed his hand. We ask the price. That is all.', 'neutral', NOR),
      N('A rumble from Hrolf\u2019s men round the ring. At the edge of it, among his crew, Hrolf himself sits on a sea-chest with his hands on his knees, watching you. He has not said a word. He does not need to.'),
      AS('dane_warrior', GRIMKELL, 'The accused will answer.', 'neutral', NOR),
      C('First, the law of the thing itself. What do you say?', [
        { text: '\u201cBjarki made the challenge, under a roof at Yule, before the god-posts. The holmgang was his.\u201d',
          effects: { flag: 'sq_feud_arg_law' },
          then: [
            S('player', 'Bjarki made the challenge. At Yule, under Sigtrygg\u2019s roof, before the god-posts, with the whole hall listening. I did not seek him. He sought me.', 'neutral', NOR),
            S('player', 'He chose the holmgang. He chose the cloak, and the shields, and the iron. Every man here knows the holmgang law: the fight ends at blood, at yielding, or at death. He did not yield.', 'neutral', NOR),
            AS('dane_warrior', GRIMKELL, 'That is so. The challenger chooses the ground. The law is clear on it. The law has been clear on it since before my grandfather.', 'neutral', NOR)
          ] },
        { text: '\u201cHe called my father\u2019s house dogs. He got what an insult earns.\u201d',
          then: [
            S('player', 'He called me a dog in my father\u2019s hall. He insulted Sigtrygg\u2019s house at Yule. He got what an insult earns.', 'angry', NOR),
            AS('dane_warrior', GRIMKELL, 'Insult is not killing, son of Sigtrygg. The law has a price for insult too. It is not death. Keep to the matter.', 'neutral', NOR),
            T('Wrong. I sounded like a man defending his pride. Grimkell wants a man defending the law.')
          ] },
        { text: '\u201cBjarki was a drunk and a fool, and the Army is better without him.\u201d',
          effects: { army: -3 },
          then: [
            S('player', 'Bjarki was a drunk and a braggart and a fool. The Army is better off without him, and every man here knows it.', 'angry', NOR),
            N('A roar from the ring. Geirr is on his feet. Solvi has to be held down by two of Hrolf\u2019s men. Even some of Sigtrygg\u2019s crew look at the ground.'),
            AS('dane_warrior', GRIMKELL, 'You will not speak ill of the dead at my Thing. Once more, and I fine you for it. Keep to the matter.', 'angry', NOR),
            T('Stupid. Stupid. You don\u2019t piss on a man\u2019s grave in front of his brothers and then ask them to be reasonable.')
          ] }
      ]),
      AS('dane_warrior', GRIMKELL, 'The accused may call one witness. One. I am old, and the light is going.', 'neutral', NOR),
      C('Who will you call?', [
        { text: 'Call Thorvald the Godi, who spoke the holmgang law on the cloak.',
          effects: { flag: 'sq_feud_arg_witness' },
          then: [
            N('Thorvald comes out of the crowd and stands before the speaking-stone, leaning on his rune-staff. Even Hrolf\u2019s men go quiet for him.'),
            S('thorvald', 'I spoke the law on that cloak. I said the words. Five ells square, three shields, first blood, yielding, or death. Bjarki heard them. Bjarki said: *I know the law, old man, get on with it.*', 'neutral', NOR),
            S('thorvald', 'The gods judged that fight. I watched them do it. Any man who says the fight was unlawful says the gods cheated. I would not say that in my grove, Kolr. I would not say it anywhere.', 'neutral', NOR),
            AS('dane_warrior', GRIMKELL, 'The godi\u2019s word is heavy. It is noted.', 'neutral', NOR)
          ] },
        { text: 'Call Eydis, who stood by the rope.',
          then: [
            S('eydis', 'It was a fair fight. My brother beat him fairly, and Bjarki was a cheat who hooked shields from the first swing, and if any man here says different I\u2019ll...', 'angry', NOR),
            AS('dane_warrior', GRIMKELL, 'Your *brother*. Thank you, daughter of Sigtrygg. The Thing notes that the witness is kin to the accused, and loud.', 'neutral', NOR),
            S('eydis', '*(under her breath)* Loud. I\u2019ll show him loud.', 'angry', NOR),
            T('Wrong witness. She\u2019d swear the sky was green for me, and everyone here knows it.')
          ] },
        { text: 'Call Hrolf Bone-Breaker himself, who watched from the rope.',
          effects: { flags: { sq_feud_arg_witness: true, sq_feud_hrolf_witness: true } },
          then: [
            N('A ripple goes round the ring. Kolr turns and stares. Hrolf does not move for a long moment. Then he stands, slowly, and walks into the middle of the ring, and the crowd parts for him like water.'),
            S('hrolf', 'You call me. Me. To speak for you.', 'neutral', NOR),
            S('player', 'You were there. You saw it. You\u2019re a man of the Army. Say what you saw.', 'neutral', NOR),
            N('Hrolf looks at you. Then he looks at his three nephews. Then at Grimkell. When he speaks, it is quietly, and every man on the mound leans in to hear.'),
            S('hrolf', 'It was a fair fight. Bjarki called it. Bjarki lost it. The law is the law.', 'neutral', NOR),
            AS('bjarki_brother', KOLR, 'Uncle...', 'shock', NOR),
            S('hrolf', 'Sit down, Kolr. I don\u2019t need the Thing to settle my family\u2019s debts. I settle them myself. In my own time.', 'smile', NOR),
            N('He walks back to his sea-chest and sits. He does not look at you again. He does not need to.'),
            T('He spoke for me. Hrolf Bone-Breaker spoke for me before two hundred Danes. That\u2019s the most frightening thing anyone\u2019s ever done to me.')
          ] }
      ]),
      AS('dane_warrior', GRIMKELL, 'One more thing. The accuser says the accused took the dead man\u2019s honour as well as his life. What did you do with the dead man\u2019s iron?', 'neutral', NOR),
      IF({ flag: 'ch1_took_bjarki_axe' }, [
        C('You took Bjarki\u2019s axe from the cloak, by holmgang-right. It hangs on your wall.', [
          { text: 'Return his axe to his brothers, here, before the Thing.',
            if: { item: 'bjarki_axe' },
            effects: { removeItem: 'bjarki_axe', flag: 'sq_feud_arg_axe', kin: 2 },
            then: [
              S('player', 'I took it by right. I give it back by choice. Here. Before the Thing.', 'neutral', NOR),
              N('You unsling the axe from your back, blue runes on the haft, silver wire along the blade, and walk across the ring, and hold it out to Kolr haft-first.'),
              N('Kolr looks at it for a long time. Then he takes it. His big hands are not quite steady.'),
              AS('dane_warrior', GRIMKELL, 'That is well done. That is very well done. It is noted.', 'neutral', NOR)
            ] },
          { text: '\u201cI keep what I won. That\u2019s the law too.\u201d',
            then: [
              S('player', 'I won it on the cloak, by holmgang-right. I keep what I won. That\u2019s the law too.', 'neutral', NOR),
              AS('dane_warrior', GRIMKELL, 'It is. The law allows it. The law allows a great many things that sit badly in a man\u2019s belly.', 'neutral', NOR),
              T('Right by law. Wrong by every other measure in this ring. I can feel it in the silence.')
            ] }
        ])
      ], [
        S('player', 'I gave it to his brother at the rope, haft first, for his pyre. Kolr has it. Ask him.', 'neutral', NOR),
        N('Every eye turns to Kolr. He does not answer for a long moment. Then he nods, once, as if it costs him a tooth.'),
        AS('bjarki_brother', KOLR, 'It\u2019s true. He gave it. For the pyre.', 'neutral', NOR),
        AS('dane_warrior', GRIMKELL, 'Then he took the life by law and gave back the honour freely. That is noted. That is noted heavily.', 'neutral', NOR),
        E({ flag: 'sq_feud_arg_axe' })
      ]),
      CS([
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'zoomIn', sfx: 'drum',
          caption: 'Grimkell closes his eyes. His lips move. He is reciting the law to himself, the whole of it, from the beginning, the way lawspeakers do before a judgment.' },
        { closeup: { id: 'dane_warrior', mood: 'neutral' },
          caption: 'Two hundred Danes wait in silence. On the river, a heron lifts and flaps away. Grimkell opens his eyes.' }
      ]),
      IF(FEUD_TWO, [
        AS('dane_warrior', GRIMKELL, 'Hear the law. Bjarki, son of Hallgerd, made the challenge and chose the holmgang, and died on the cloak by the holmgang law, and his iron and his honour were not shamed.', 'neutral', NOR),
        AS('dane_warrior', GRIMKELL, 'No price is owed for a death the dead man chose. The accusation fails. The feud is void. Any man who raises it again raises it against this Thing.', 'neutral', NOR),
        X('cheer'),
        N('A roar from Sigtrygg\u2019s men. Silence from Hrolf\u2019s. Kolr stands very still, and then he nods, slowly, the nod of a man who has lost by the rules and knows it.'),
        AS('bjarki_brother', KOLR, 'The law has spoken. We hear it.', 'neutral', NOR),
        AS('bjarki_brother', SVEIN, 'I hear it. I don\u2019t have to like it.', 'angry', NOR),
        E(Object.assign({ flags: { sq_feud_cleared: true, sq_feud_done: true }, xp: 30 }, feudQuest('done', 'You took Bjarki\u2019s brothers to the district Thing below Jorvik. Grimkell the Lawspeaker ruled that Bjarki chose the holmgang and died by its law: no price is owed. The feud is void.')))
      ], [
        IF(FEUD_ONE, [
          AS('dane_warrior', GRIMKELL, 'Hear the law. The holmgang was lawful. But a man\u2019s kin lost a son, and the accused spoke ill, or held hard, where he might have spoken soft.', 'neutral', NOR),
          AS('dane_warrior', GRIMKELL, 'Half the price. ' + HALF_WERGILD + ' pieces of silver, paid today, before this Thing. Then the feud is ended, and any man who raises it again raises it against the law.', 'neutral', NOR),
          IF({ min: { silver: HALF_WERGILD } }, [
            N('You count it out on the speaking-stone, under two hundred pairs of eyes. Grimkell weighs it himself, slowly, and nods.')
          ], [
            N('You have not got it. You empty your purse on the speaking-stone, every piece. Before the laughter can start, Sigtrygg walks into the ring and drops a heavy fistful of hack-silver beside it without a word.'),
            E({ bond: { sigtrygg: 1 } })
          ]),
          E(Object.assign({ silver: -HALF_WERGILD, item: 'wergild_receipt', flags: { sq_feud_half: true, sq_feud_done: true }, xp: 20 }, feudQuest('done', 'You took Bjarki\u2019s brothers to the district Thing below Jorvik. Grimkell the Lawspeaker ruled the holmgang lawful but set half a wergild, ' + HALF_WERGILD + ' silver, for the brothers\u2019 loss. It is paid, the tally-stick is split, and the feud is ended by law.')))
        ], [
          AS('dane_warrior', GRIMKELL, 'Hear the law. The holmgang was lawful, perhaps. But the accused has spoken ill of the dead, and called no witness worth the name, and kept what he might have given.', 'neutral', NOR),
          AS('dane_warrior', GRIMKELL, 'The full price. ' + WERGILD + ' pieces of silver, paid today, before this Thing. Then the feud is ended.', 'neutral', NOR),
          IF({ min: { silver: WERGILD } }, [
            N('You count it out on the speaking-stone, under two hundred pairs of eyes, with Hrolf\u2019s men laughing softly round the ring. Grimkell weighs it himself, slowly, and nods.')
          ], [
            N('You have not got it. You empty your purse on the speaking-stone, every piece. The laughter starts at once, all round the ring. It stops when Sigtrygg walks into the middle of it and drops a heavy purse beside your silver without a word, and looks round, slowly, at every man who laughed.'),
            E({ bond: { sigtrygg: 1 }, kin: -3 })
          ]),
          E(Object.assign({ silver: -WERGILD, item: 'wergild_receipt', flags: { sq_feud_full: true, sq_feud_done: true }, xp: 15 }, feudQuest('done', 'You took Bjarki\u2019s brothers to the district Thing below Jorvik and argued badly. Grimkell the Lawspeaker set the full wergild of ' + WERGILD + ' silver. It is paid, the tally-stick is split, and the feud is ended by law.')))
        ])
      ]),
      N('The Thing breaks up. Men drift away to the alehouses to argue about it. Hrolf is gone before you can see which way he went.'),
      IF({ flag: 'sq_feud_hrolf_witness' }, [
        T('*I settle my family\u2019s debts myself. In my own time.* He didn\u2019t say it to Kolr. He said it to me.')
      ], [
        T('The law that raised me just spoke for me, or against me, in front of the whole district. Either way, it spoke. A Saxon can\u2019t say that about Danish law very often.')
      ]),
      G(HUB)
    ]
  });

  /* ######################################################################################
   * 4. THE BOAR OF HAGWOOD
   * ################################################################################### */
  function HAGWOOD(camera) {
    return IF(SPRING, [B('forest_winter_hunt', 'fog', camera || 'drift')], [B('forest_winter_hunt', 'snow', camera || 'drift')]);
  }

  Game.registerScenes({

    sq_boar_start: [
      CARD('The Boar of Hagwood', 'A hunt for a mother\u2019s stone', 'Hagwood, north of the steading'),
      SCS(function (sp) { return [
        { bg: 'forest_winter_hunt', fx: sp ? 'fog' : 'snow', camera: 'drift', fade: 'in', ambient: 'wind', music: 'tension',
          caption: sp ? 'Hagwood, in the late spring cold. The last snow lies grey in the hollows under the holly, where the sun never reaches.' : 'Hagwood. Ten miles of old oak and holly and bramble north of the steading, where nobody cuts timber because the Saxons said it was haunted, and the Danes, on reflection, agreed.' },
        { bg: 'forest_winter_hunt', fx: sp ? 'fog' : 'snow', camera: 'shake', sfx: 'boar',
          caption: 'A farmer\u2019s fence, smashed flat. Two hounds in the bracken, dead. An ox on its side in the clearing, opened from shoulder to belly as if by a plough.' },
        { closeup: { id: 'boar', mood: 'angry' }, sfx: 'boar',
          caption: 'The Hagwood Boar. Taller at the shoulder than a pony, black-bristled, with tusks like two curved seaxes. The Saxon charcoal-burners call it the Devil\u2019s Hog. The Danes call it worse.' },
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'none' : 'snow', camera: 'zoomIn', fade: 'black', sfx: 'door',
          caption: 'At Sigtrygg\u2019s hall, a farmer from the edge of Hagwood stands at the high seat, turning his hat in his hands, with a purse on the table in front of him.' },
        { closeup: { id: 'eydis', mood: 'smile' }, who: 'eydis', mood: 'smile', lang: 'norse',
          text: 'Did you hear him, Ulfr? Did you hear? That\u2019s rune-stone silver. It\u2019s rune-stone silver walking about Hagwood on four legs.' }
      ]; }),
      SB('drift'),
      A('wind'),
      M('title'),
      E(Object.assign({ codex: 'boar' }, boarQuest('active', 'A monstrous boar has killed two men and a dozen beasts in Hagwood. The Hagwood farmers have put up silver for its head. Eydis wants that silver for a rune-stone for her mother, Ragnhild, and she wants you beside her for the hunt.'))),
      AS('dane_settler', OTTAR, 'Twelve pieces, jarl\u2019s son. Twelve pieces of silver from every farm on the edge of the wood, for that devil\u2019s head. It took Arni\u2019s boy at the first snow. It took a Saxon charcoal-burner a week after, though nobody counts him.', 'sad', NOR),
      AS('dane_settler', OTTAR, 'We sent the hounds in. It killed the hounds. We sent the beaters. The beaters ran, and it caught the slowest. Now nobody will go into Hagwood at all, and the pigs are starving in their pens for want of acorns.', 'sad', NOR),
      S('eydis', 'We\u2019ll do it. Ulfr and me. Alone.', 'neutral', NOR),
      AS('dane_settler', OTTAR, '*Alone?* Lady, it killed the *hounds*.', 'shock', NOR),
      S('eydis', 'Exactly. Hounds die. Beaters scream. Two people who know what they\u2019re doing don\u2019t scream, and they don\u2019t get in each other\u2019s way.', 'smile', NOR),
      N('She turns to you. She is grinning, but there is something under the grin, something very serious and very old.'),
      S('eydis', 'Mother\u2019s stone. Five winters she\u2019s had no stone, Ulfr. Five winters lying under the grass by the river with nothing to say who she was. Father keeps saying next year.', 'neutral', NOR),
      IF({ flag: 'ch1_asked_eydis_mother' }, [
        S('eydis', 'I told you at Yule: I want to carve it myself. With a goose on it. I meant it. I\u2019ve been drawing the goose for weeks.', 'smile', NOR)
      ]),
      S('eydis', 'I don\u2019t want next year. I want it now. I want to kill that pig with my own spear and put her name on a stone with my own hands. Will you come?', 'neutral', NOR),
      C('Eydis is waiting. So is Ottar, turning his hat round and round.', [
        { text: '\u201cTry and stop me.\u201d',
          effects: { bond: { eydis: 1 } },
          then: [
            S('eydis', 'Ha! I knew it. I knew it. Get your boar-spear. Get the good one, not the one with the wobbly crossbar.', 'smile', NOR)
          ] },
        { text: '\u201cFor Ragnhild. She slapped my ears for ten years. I owe her.\u201d',
          effects: { bond: { eydis: 1 }, kin: 2 },
          then: [
            S('eydis', 'She slapped mine since the day I was born. You got off lightly. Get your spear.', 'smile', NOR),
            N('But she grips your forearm, warrior to warrior, and holds it a moment longer than she needs to.')
          ] }
      ]),
      G('sq_boar_hunt')
    ],

    sq_boar_hunt: [
      HAGWOOD('drift'),
      A('wind'),
      M('tension'),
      N('Hagwood swallows you a mile past the last farm. The oaks close overhead. The holly grows thick and dark and waist-high, and the light comes down green and grey and tired.'),
      N('Eydis walks ahead with her boar-spear on her shoulder, a short broad blade with a crossbar behind it to stop a charging boar running up the shaft and into the hunter. You carry yours, and your axe on your back, and a skin of ale she has already drunk half of.'),
      N('By midmorning you find the first of the sign: a tree as thick as your body, its bark rubbed smooth and stinking to the height of your chest where the boar has scratched himself. Bristles caught in the bark: black, coarse, long as your finger.'),
      S('eydis', 'Look at the height of that. Thor\u2019s goats. It\u2019s not a pig. It\u2019s a pig\u2019s *god*.', 'shock', NOR),
      N('Beyond the rubbing-tree the trail splits. To the left, a wide trampled path through the bracken towards a hollow full of churned black mud. To the right, a line of deep narrow slots along the edge of a stream, half hidden under the holly.'),
      C('Which trail?', [
        { text: 'The deep slots by the stream. The edges are crisp and sharp: fresh.',
          effects: { flag: 'sq_boar_tracks' },
          then: [
            N('You crouch by the slots. The cleaves are pressed deep, deeper at the toe, the way a heavy animal walks when it is in no hurry. The edges are still sharp. Nothing has softened them yet.'),
            S('player', 'This morning. An hour ago, two at most. The wallow\u2019s old. He\u2019s been and gone from there.', 'neutral', NOR),
            S('eydis', 'Hm. Since when do you read slots like a Lapp?', 'smile', NOR),
            S('player', 'Since your father made me track a hind for three days in the snow when I was thirteen, to teach me patience.', 'smile', NOR),
            S('eydis', 'Did it work?', 'smile', NOR),
            S('player', 'No. But I can read slots.', 'smile', NOR)
          ] },
        { text: 'The wide trail to the wallow. Something huge made that.',
          effects: { hp: -5 },
          then: [
            N('Something huge did make it, a long time ago. You follow it for two hours, down into the hollow and through the stinking mud of the wallow and out the other side, before you understand it is a week old.'),
            S('eydis', 'A *week*. We\u2019ve been following a week-old pig. My boots are full of a week-old pig.', 'angry', NOR),
            N('By the time you find your way back to the stream, your feet are frozen and soaked and the light is already going grey. Somewhere ahead of you, the boar has had two more hours to move.')
          ] }
      ]),
      N('You follow the stream. It is slow going. Neither of you talks for a long time. When Eydis does, it is very quietly, and without turning round.'),
      S('eydis', 'I wasn\u2019t there, you know. When she died. You know that. We were in Ireland, Father and me, that whole summer, burning monks.', 'sad', NOR),
      S('eydis', 'The coughing sickness. Half the steading had it. When we came home in the autumn, she\u2019d been under the grass a month. Father sat by the river every night for a year. I went raiding again in the spring, because I didn\u2019t know what else to do.', 'sad', NOR),
      C('Eydis walks on ahead, her back very straight.', [
        { text: '\u201cShe knew you loved her. She told me so, that summer.\u201d',
          effects: { bond: { eydis: 1 } },
          then: [
            S('player', 'She knew. She talked about you all that summer. Every ship that came up the river, she\u2019d go down to the landing and come back and say, \u201cNot her yet. Not yet.\u201d', 'sad', NOR),
            N('Eydis stops walking. She stands in the holly with her back to you, and her shoulders move once, hard. Then she wipes her face with her sleeve and walks on.'),
            S('eydis', 'You were here. You were eighteen and Father left you home with a broken arm. You were *here*.', 'sad', NOR),
            S('player', 'I was here.', 'sad', NOR),
            S('eydis', '...Thank you. For being here. When I wasn\u2019t.', 'sad', NOR),
            T('I held Ragnhild\u2019s hand the night she died. I\u2019ve never told Eydis that. I don\u2019t think I ever will. It\u2019s hers, that night, even if she wasn\u2019t in it.')
          ] },
        { text: '\u201cThat\u2019s what the stone is for. So you can stop carrying it.\u201d',
          effects: { bond: { eydis: 1 } },
          then: [
            S('eydis', 'Is it? I thought stones were for the dead.', 'neutral', NOR),
            S('player', 'Stones are for the living. The dead don\u2019t read.', 'neutral', NOR),
            N('She laughs, a short surprised laugh, wet at the edges.'),
            S('eydis', 'That\u2019s very Christian of you. Mother would have slapped your ears.', 'smile', NOR)
          ] },
        { text: '(Say nothing. Walk beside her.)',
          then: [
            N('You lengthen your stride until you are walking beside her instead of behind. She does not look at you. After a while, her shoulder bumps yours, once, and stays close.')
          ] }
      ]),
      N('The stream leads you to the heart of Hagwood: a dell full of holly so thick and dark it looks like a black cloud resting on the ground. The slots go into it. They do not come out. The smell hits you from forty paces: rank, musky, sour as old cheese.'),
      S('eydis', '*(whispering)* He\u2019s in there. Lying up. He fed in the night and now he\u2019s sleeping it off, the fat old devil.', 'neutral', NOR),
      C('The holly dell. How will you come at it?', [
        { text: 'Circle wide, and come at the thicket from downwind.',
          effects: { flag: 'sq_boar_wind' },
          then: [
            N('You lick a finger and hold it up. The air is moving, just, from the dell towards you. You signal Eydis, and the two of you circle wide through the oaks, slow, a quarter of a mile, until the breeze is in your faces and full of the stink of boar.'),
            S('eydis', '*(whispering)* Clever wolf. If he\u2019d smelled us coming he\u2019d have come out at us sideways, and that\u2019s the end of a hunter.', 'smile', NOR)
          ] },
        { text: 'Go in straight, fast, before the light goes.',
          effects: { hp: -15 },
          then: [
            SCS(function (sp) { return [
              { bg: 'forest_winter_hunt', fx: sp ? 'fog' : 'snow', camera: 'shake', sfx: 'boar',
                caption: 'You are twenty paces from the holly when the wind shifts behind you, and the dell goes very quiet.' },
              { closeup: { id: 'boar', mood: 'angry' }, sfx: 'boar',
                caption: 'Then the holly explodes sideways, and a black shape as big as a cart comes out of it at a dead run, not at the front of you but at your flank.' },
              { closeup: { id: 'eydis', mood: 'hurt' }, sfx: 'shield_hit',
                caption: 'It takes Eydis off her feet as it passes, a shoulder-blow like a swinging log, and catches your thigh with the edge of a tusk, and is gone back into the holly before either of you can lower a spear.' }
            ]; }),
            HAGWOOD('shake'),
            S('eydis', '*(on her back in the bracken, winded)* ...Ow. Owww. Thor\u2019s *teeth*. He smelled us. He smelled us from the dell and came round the side like a wolf.', 'hurt', NOR),
            N('Your thigh is bleeding through your breeches. Not deep. Deep enough. Eydis gets up slowly, swearing in a long steady stream, and picks up her spear.'),
            S('eydis', 'Well. Now he\u2019s angry. Good. So am I.', 'angry', NOR)
          ] }
      ]),
      C('One of you holds the spear when he charges. One of you finishes him.', [
        { text: '\u201cIt\u2019s your hunt. You take the spear. I\u2019ll be the axe.\u201d',
          effects: { bond: { eydis: 1 } },
          then: [
            S('eydis', 'My hunt. My spear. My stone.', 'smile', NOR),
            S('player', 'Your pig.', 'smile', NOR),
            S('eydis', 'My *pig*. Gods, I love you. Shut up. Get your axe.', 'smile', NOR),
            N('She says it the way she has said it a thousand times since you were children, carelessly, in passing. But she goes a little red, and does not look at you, and grips her spear very tight.')
          ] },
        { text: '\u201cI\u2019ll go in first and draw him. You take him on the spear.\u201d',
          effects: { flag: 'sq_boar_bait' },
          then: [
            S('eydis', 'You\u2019ll be *bait?* You\u2019ll walk into a holly-bush full of the biggest pig in the North, and say \u201cboo\u201d?', 'shock', NOR),
            S('player', 'More or less.', 'neutral', NOR),
            S('eydis', 'That\u2019s the bravest, stupidest thing I\u2019ve ever heard. Fine. Don\u2019t die. If you die, I\u2019m putting *you* on the stone, and I\u2019m spelling it wrong.', 'smile', NOR)
          ] }
      ]),
      SCS(function (sp) { return [
        { bg: 'forest_winter_hunt', fx: sp ? 'fog' : 'snow', camera: 'zoomIn', ambient: 'wind', music: 'battle', sfx: 'heartbeat',
          caption: 'The holly. The dark. Your own breath, loud as surf.' },
        { bg: 'forest_winter_hunt', fx: sp ? 'fog' : 'snow', camera: 'shake', sfx: 'boar',
          caption: 'A grunt from deep in the thicket, like a door groaning on its hinge. Then a crash of branches, and another.' },
        { closeup: { id: 'boar', mood: 'angry', detail: 'eyes' }, sfx: 'boar',
          caption: 'He comes out into the clearing slowly, the way a king comes into his own hall. Small red eyes. Breath smoking from a snout like a battering-ram. Tusks yellow and long and curved.' },
        { closeup: { id: 'eydis', mood: 'angry' }, who: 'eydis', mood: 'angry', lang: 'norse',
          text: 'There you are. There you are, you ugly old bastard. Mother, are you watching? Watch *this*.' },
        { closeup: { id: 'boar', mood: 'angry' }, sfx: 'boar',
          caption: 'The Hagwood Boar lowers his head, and paws the ground once, and charges.' }
      ]; }),
      { t: 'combat',
        config: { mode: 'duel', title: 'The Boar of Hagwood', bg: 'forest_winter_hunt', enemies: ['boar'], allies: ['eydis'], loseMode: 'retry' },
        branches: { win: [E({ xp: 30 })] } },
      SCS(function (sp) { return [
        { bg: 'forest_winter_hunt', fx: sp ? 'fog' : 'snow', camera: 'shake', sfx: 'boar',
          caption: 'The last charge. Eydis sets the butt of her spear against her boot and takes him full in the chest. The crossbar holds. The shaft bows like a bent bow.' },
        { closeup: { id: 'ulfr', mood: 'angry' }, sfx: 'sword',
          caption: 'Ulfr\u2019s axe comes down behind the great black head. Once.' },
        { bg: 'forest_winter_hunt', fx: sp ? 'fog' : 'snow', camera: 'zoomOut', sfx: 'heartbeat',
          caption: 'The Hagwood Boar takes three more steps, carrying the spear and the woman on it, and lies down in the ' + (sp ? 'grey old snow of the hollow' : 'snow') + ', slowly, like an old man going to sleep, and does not get up.' },
        { closeup: { id: 'eydis', mood: 'smile' }, music: 'title',
          caption: 'Silence. A wren, somewhere. Eydis Sigtryggsdottir sits down beside the boar, with her hands still on the spear, and starts to laugh, and cannot stop, and then it is not laughing any more.' }
      ]; }),
      HAGWOOD('drift'),
      A('wind'),
      M('sorrow'),
      N('You sit down beside her. You do not say anything. After a while she leans against you, all her weight, the way she did in the snow when you were both ten and she had broken her wrist and would not cry in front of Father.'),
      S('eydis', 'I did it. Mother, I did it. It\u2019s a stone. It\u2019s a stone now. You\u2019re going to have a *stone*.', 'sad', NOR),
      N('Later, when she can stand, she takes out her knife and kneels by the great black head and works the tusks free, one and then the other, slowly, carefully, the way her mother taught her to joint a goose.'),
      N('She holds them up in the grey light: two curved yellow blades, each as long as a seax. She keeps one. She holds out the other to you.'),
      S('eydis', 'One for each of us. A tusk is a promise. You hold one end, I hold the other, and we don\u2019t let go. That\u2019s what Mother used to say. I think she made it up.', 'smile', NOR),
      E({ item: 'boar_tusk', bond: { eydis: 1 } }),
      T('A tusk is a promise. Half a promise, each. I don\u2019t know what we\u2019re promising. I don\u2019t think she does either.'),
      G('sq_boar_stone')
    ],

    sq_boar_stone: [
      SCS(function (sp) { return [
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'none' : 'snow', camera: 'drift', fade: 'black', ambient: 'wind', music: 'title',
          caption: sp ? 'Three days later. The river runs high and brown with snowmelt below the steading. On the bank, by Ragnhild\u2019s grave-mound, there is a new stone.' : 'Three days later. Down by the frozen river, beside the low mound where Ragnhild Sharp-Tongue lies, there is a new stone.' },
        { bg: sp ? 'steading_spring' : 'steading_winter', fx: sp ? 'none' : 'snow', camera: 'zoomIn', sfx: 'footstep',
          caption: 'A great grey slab, taller than a man, dragged on rollers from the quarry by Hallvard the Carver and six of Sigtrygg\u2019s oxen and paid for, every piece, with boar-silver.' },
        { closeup: { id: 'eydis', mood: 'neutral' },
          caption: 'Hallvard has marked the lines of the runes on it in red chalk: a serpent-band running round the edge, and the words inside it. But the first cut is not his. Eydis would not let anyone else make the first cut.' }
      ]; }),
      SB('drift'),
      A('wind'),
      M('sorrow'),
      AS('dane_settler', HALLVARD, 'Gently, lady. Gently. The chisel does the work, not your arm. You\u2019re not killing it. It\u2019s already dead. It\u2019s a stone.', 'neutral', NOR),
      S('eydis', 'I know it\u2019s a stone, Hallvard. Go and drink something.', 'neutral', NOR),
      N('Hallvard goes, muttering, to drink something. Eydis kneels at the foot of the stone with a chisel in one hand and a wooden mallet in the other, and looks at the red chalk lines for a long time without moving.'),
      S('eydis', 'I can\u2019t. My hands are shaking. Look at them. I held that pig on the spear without shaking and now I can\u2019t cut one line in a stone.', 'sad', NOR),
      S('eydis', 'Hold the chisel for me. Hold it steady. I\u2019ll strike.', 'neutral', NOR),
      N('You kneel beside her and close your hand round hers on the chisel. Your scarred palm over her knuckles. She sets the point on the first red line, and you hold it there, and she strikes.'),
      X('shield_hit'),
      N('A chip of grey stone flies. Another. The first rune comes out of the stone slowly, line by line, under the two of your hands: ᛖ. Then the next. By the time the light goes, there is a whole row of them, sharp and new and pale against the grey.'),
      S('eydis', '*Eydis raised this stone for Ragnhild, her mother.* That\u2019s what it says. That\u2019s what it\u2019ll say when Hallvard\u2019s finished. A thousand years, Hallvard says. A thousand years, it\u2019ll say that.', 'sad', NOR),
      S('eydis', 'There\u2019s room at the bottom. Hallvard left room. For something else. Do you want to put something?', 'neutral', NOR),
      C('Eydis holds out the chisel to you.', [
        { text: 'Cut your own name under hers: \u201cand Ulfr, her foster-son.\u201d',
          effects: { flag: 'sq_boar_rune_name', name: -1, kin: 2 },
          then: [
            N('You mark it out in chalk first, the way Hallvard does, and she checks every rune, frowning, and then you cut it yourself while she holds the chisel steady for you this time.'),
            N('*Ok Ulfr, fóstri hennar.* And Ulfr, her foster-son. Smaller than the rest. Crooked in one place where the mallet slipped.'),
            S('eydis', 'She\u2019d like that. She\u2019d pretend not to. She\u2019d say it was crooked. It *is* crooked. She\u2019d like it anyway.', 'smile', NOR),
            T('Ulfr. Carved in stone, beside a Danish woman\u2019s name, on Danish ground. If anything I\u2019ve ever done lasts a thousand years, it\u2019ll be this. And it\u2019s in the name she knew me by.')
          ] },
        { text: 'Scratch the outline of a goose at the bottom, for Hallvard to cut.',
          effects: { flag: 'sq_boar_rune_goose', bond: { eydis: 1 } },
          then: [
            N('You take the chalk and draw, very carefully, at the foot of the stone, below the serpent-band: a goose. A fat, cross, long-necked goose with its beak open, hissing.'),
            N('Eydis looks at it. Eydis looks at you. Eydis puts her face in her hands and laughs until she has to lie down in the grass beside the stone.'),
            S('eydis', 'She\u2019d *kill* you. She\u2019d come back from Hel\u2019s hall and kill you with a ladle. It\u2019s perfect. It\u2019s *perfect*.', 'smile', NOR),
            AS('dane_settler', HALLVARD, '*(from the hut, drinking)* Geese cost extra!', 'neutral', NOR),
            S('eydis', 'Then I\u2019ll pay extra, you old thief!', 'smile', NOR)
          ] },
        { text: '\u201cIt\u2019s her stone, and yours. Leave it as it is.\u201d',
          effects: { bond: { eydis: 1 } },
          then: [
            S('player', 'It\u2019s her stone, and yours. It doesn\u2019t need me on it.', 'neutral', NOR),
            N('She looks at you for a long moment. Then she puts the chisel down very gently on the grass.'),
            S('eydis', 'You\u2019re on it already. You held the chisel. Every rune on it, you held. That\u2019s more than writing your name.', 'neutral', NOR)
          ] }
      ]),
      N('It is dark now. The river talks to itself under the bank. Hallvard has gone home. The two of you sit with your backs against the new stone, still warm from the day, with one tusk on her knee and the other on yours.'),
      S('eydis', 'Can I tell you something Mother said? The winter before she died. I\u2019ve never told anyone.', 'neutral', NOR),
      S('player', 'Tell me.', 'neutral', NOR),
      S('eydis', 'She said: \u201cThat boy isn\u2019t your brother, Eydis. Not by blood. Don\u2019t let your father make you forget it.\u201d', 'neutral', NOR),
      S('eydis', 'I was so angry with her. I thought she meant you weren\u2019t family. I didn\u2019t speak to her for a week. And then I went to Ireland, and then she was dead, and I never asked her what she meant.', 'sad', NOR),
      N('She turns her head against the stone and looks at you. Very close. Her eyes are very steady, the way they are in the shield-wall, just before the clash.'),
      S('eydis', 'I think I know now. I think I\u2019ve known for a while. I\u2019m only waiting to see if you do.', 'neutral', NOR),
      T('Fifteen winters. Sister, Sigtrygg called her, from the first night, and so she was. She is. And she isn\u2019t. Ragnhild knew. Ragnhild always knew everything first.'),
      T('Two things at once. I\u2019m good at that. I\u2019ve had practice.'),
      C('Eydis is waiting. She will not ask twice. She has never asked anything twice in her life.', [
        { text: 'Kiss her.',
          effects: { flag: 'eydis_romance', bond: { eydis: 1 } },
          then: [
            CS([
              { closeup: { id: 'eydis', mood: 'smile' }, sfx: 'heartbeat', music: 'title',
                caption: 'Under the new stone, by the dark river, Ulfr kisses Eydis Sigtryggsdottir. Or she kisses him. Afterwards, they will argue for years about which.' },
              { closeup: { id: 'ulfr', mood: 'smile' }, fade: 'in',
                caption: 'Somewhere up at the hall, somebody laughs at something. The river goes on talking. The stone says what it says.' }
            ]),
            S('eydis', '...Well. That\u2019s that, then. Mother was right. She\u2019s going to be *unbearable* about it in Valhalla.', 'smile', NOR),
            S('player', 'Women don\u2019t go to Valhalla.', 'smile', NOR),
            S('eydis', 'She\u2019ll find a way in. With a ladle.', 'smile', NOR),
            N('She is quiet for a moment, her head on your shoulder.'),
            S('eydis', 'Father can\u2019t know. Not yet. He\u2019s an old man and he\u2019s already lost a wife and a hundred friends and he doesn\u2019t need to find out his son and his daughter... Not yet. After Wessex.', 'neutral', NOR),
            S('player', 'After Wessex.', 'neutral', NOR),
            T('A Danish shieldmaiden and a Saxon lord\u2019s son, under a rune-stone, keeping a secret from a jarl. If Hallbjorn ever finds out, he\u2019ll make a saga of it, and everybody will die at the end.'),
            T('I don\u2019t care. Gods help me, Odin and Christ and all the saints help me, I don\u2019t care at all.')
          ] },
        { text: '\u201cYou\u2019re my sister, Eydis. That\u2019s the best thing I have. I won\u2019t risk it.\u201d',
          effects: { flag: 'sq_boar_siblings', bond: { eydis: 1 } },
          then: [
            N('For one moment something crosses her face, quick, like a bird crossing a window. Then it is gone, and she is grinning, and punching your arm.'),
            S('eydis', 'Good. *Good*. I was testing you. Mother would\u2019ve wanted me to test you.', 'smile', NOR),
            S('player', 'Were you?', 'neutral', NOR),
            S('eydis', '...Mostly.', 'sad', NOR),
            N('She leans her head against the stone instead of against you, and looks up at the stars.'),
            S('eydis', 'You\u2019re right, though. It *is* the best thing. Brother and sister, and a stone, and a tusk each. Nobody can take that off us. Not Father, not Hrolf, not the Saxons. Nobody.', 'neutral', NOR),
            T('She was testing me. Mostly. I chose the thing that can\u2019t break. I hope I chose right. I think I\u2019ll be wondering for a long time.')
          ] },
        { text: '(Say nothing. Let the moment pass.)',
          then: [
            N('You say nothing. The moment stands there between you like a third person, and then, very politely, it goes away.'),
            S('eydis', 'Forget I said anything. It\u2019s the stone. Stones make people strange. Hallvard says he cried at his own grandmother\u2019s, and he *hated* his grandmother.', 'smile', NOR),
            T('Forget she said anything. As if I could. As if either of us could.')
          ] }
      ]),
      E(Object.assign({ kin: 10, flag: 'sq_boar_done', xp: 20 }, boarQuest('done', 'You and Eydis killed the Boar of Hagwood together, and with the farmers\u2019 silver she has raised a rune-stone for her mother Ragnhild by the river. Hallvard the Carver will finish it. You each keep one of the boar\u2019s tusks. \u201cA tusk is a promise.\u201d'))),
      G(HUB)
    ]
  });

  /* ######################################################################################
   * 5. HALDWICK'S SHADOW  (spring; needs met_cenwulf)
   * ################################################################################### */
  function cliffsStealth(armour) {
    return { t: 'stealth',
      config: { mission: 'sq_haldwick_cliffs', title: 'Haldwick\u2019s Shadow', bg: 'haldwick_cliffs', armour: armour },
      branches: {
        success: [
          N('The last of the gorse. The last of the lanterns, swinging away behind you along the cliff path. Nobody shouted. Nobody saw.')
        ],
        partial: [
          N('A shout, far behind you, and a lantern swinging your way. Then a gust, and the shout is lost in it, and you are over the last ridge of gorse on your belly before the lantern comes. They will be talking about foxes all night.')
        ],
        caught: [
          AS('saxon_warrior', WATCHMAN, 'There! In the gorse! A Dane, by Christ, a Dane on the cliff! Sound the horn!', 'shock', ENG),
          X('horn'),
          { t: 'combat',
            config: { mode: 'gauntlet', title: 'The Cliff Path', bg: 'haldwick_cliffs',
              enemies: [{ id: 'fyrdman', name: WATCHMAN }, { id: 'saxon_spearman', name: 'Osric\u2019s Spearman' }],
              loseMode: 'retry' },
            branches: { win: [E({ xp: 15 })] } },
          E({ flag: 'sq_cliffs_fought' }),
          N('Two men down in the gorse, groaning, alive. The horn has stopped. Down on the cliff path, more lanterns are coming, running. You go up instead of down, into the dark, where no Saxon would think a fleeing Dane would go, and lie flat in a hollow of rock until the lanterns pass below you, swearing.'),
          N('When they have gone, you crawl the last forty paces to the edge.')
        ]
      } };
  }

  Game.registerScenes({

    sq_cliffs_start: [
      CARD('Haldwick\u2019s Shadow', 'The hall where you were born', 'The Northumbrian coast \u00B7 883'),
      CS([
        { bg: 'steading_spring', fx: 'fog', camera: 'drift', fade: 'in', ambient: 'wind', music: 'sorrow',
          caption: 'Night at the steading. Everyone is asleep but one man, sitting on an upturned boat at the edge of the river, looking north.' },
        { closeup: { id: 'ulfr', mood: 'sad', detail: 'scar' },
          caption: 'Ever since the old man in the pen said his name, he has looked north. He looks north when he eats. He looks north in his sleep.' },
        { bg: 'memory_flash', fx: 'embers', fade: 'white', camera: 'zoomIn',
          who: 'cenwulf_old', mood: 'sad', lang: 'english',
          text: 'Three days after we buried your father, your uncle Osric was sitting in his chair.' },
        { closeup: { id: 'ulfr', mood: 'angry' }, fade: 'out',
          caption: 'Three days\u2019 sail up the coast. A fist of black rock above the sea. He has to see it. Even once. Even from a distance.' }
      ]),
      B('steading_spring', 'none', 'drift'),
      A('wind'),
      E(cliffsQuest('active', 'Go north, three days up the coast, and look at Haldwick: the hall where you were born, and where your uncle Osric now sits in your father\u2019s chair.')),
      N('In the morning you go to Sigtrygg. He is at the boat-shed, arguing with the steward about tar.'),
      S('player', 'Let me take the *Gull* up the coast. Seal-oil and hides, for the spring fair at the Tyne-mouth. I can be back in ten days.', 'neutral', NOR),
      S('sigtrygg', 'The Tyne-mouth. On your own. In the little boat.', 'neutral', NOR),
      S('player', 'The *Sea-Wolf*\u2019s crew are all drunk on raid-silver. The *Gull* needs one man.', 'neutral', NOR),
      N('Sigtrygg looks at you for a long time. He looks north, over your shoulder, at nothing. Then back at you.'),
      S('sigtrygg', 'The Tyne. Not further.', 'neutral', NOR),
      C('Sigtrygg is waiting for your word.', [
        { text: '\u201cNot further.\u201d (Lie.)',
          effects: { name: -1 },
          then: [
            S('player', 'Not further.', 'neutral', NOR),
            S('sigtrygg', 'Good. Take the new oil, not the old. The old stinks.', 'neutral', NOR),
            T('I\u2019ve never lied to him before. Not about anything that mattered. He didn\u2019t even blink. I don\u2019t know if that\u2019s because he believed me, or because he didn\u2019t.')
          ] },
        { text: '\u201cI don\u2019t know how far, yet.\u201d',
          effects: { bond: { sigtrygg: 1 }, name: 1 },
          then: [
            S('player', 'I don\u2019t know how far yet. That\u2019s the truth.', 'neutral', NOR),
            N('Sigtrygg\u2019s jaw works under his beard. He picks up a tar-brush, and puts it down again.'),
            S('sigtrygg', 'The truth. Ha. Well. Bring the boat back. And bring yourself back in it. That\u2019s all I ask. That\u2019s all I\u2019ve ever asked.', 'sad', NOR),
            T('He knows where I\u2019m going. He\u2019s letting me go anyway. I\u2019ll never understand him. I\u2019ve stopped expecting to.')
          ] }
      ]),
      IF({ min: { trust_wynstan: 1 } }, [
        N('Down at the landing, loading the *Gull*, you find Brother Wynstan sitting on a bale of hides as if he had been waiting there all morning. He has.'),
        S('wynstan', 'You\u2019re going north. Don\u2019t argue. You\u2019ve got the face of a man walking to his own funeral, and I\u2019ve seen a great many funerals. I\u2019ve sung at most of them.', 'neutral', ENG),
        S('wynstan', 'One thing. On the headland south of Haldwick there\u2019s a stone cross. St. Cuthred\u2019s Cross, the fisher-folk call it: our Cuthred, of our house, God rest it. He was born on that strand. They leave crabs on it for luck. Leave it a crab.', 'smile', ENG),
        S('player', 'A crab.', 'neutral', ENG),
        S('wynstan', 'Saints are like jarls. They like a gift. Cuthred was a fisherman\u2019s son. He\u2019d appreciate a crab. Come back. I haven\u2019t finished teaching you the letter Q, and it\u2019s the most ridiculous letter of all.', 'smile', ENG)
      ]),
      CS([
        { bg: 'longship_sea_day', fx: 'none', camera: 'panRight', fade: 'black', ambient: 'sea', music: 'title',
          caption: 'Three days up the coast in the *Gull*: a little six-oared faering with a square brown sail, one man at the steering-oar, the coast of Northumbria sliding by on the left hand.' },
        { bg: 'longship_sea_night', fx: 'fog', camera: 'drift', sfx: 'splash',
          caption: 'Two nights hove-to in sheltered coves, sleeping under the sail. On the third morning, a headland with a stone cross on it, and three crabs drying on the cross.' },
        { bg: 'longship_sea_day', fx: 'fog', camera: 'zoomIn', fade: 'black', music: 'sorrow', sfx: 'heartbeat',
          caption: 'And then, round the headland, at dusk, out of the sea-haze: a fist of black rock, rising sheer out of the water. A wall on top of it. A roof. A thread of smoke.' },
        { closeup: { id: 'ulfr', mood: 'shock', detail: 'eyes' },
          caption: 'Haldwick.' }
      ]),
      G('sq_cliffs_landing')
    ],

    sq_cliffs_landing: [
      B('fishing_hut', 'fog', 'drift'),
      A('sea'),
      M('tension'),
      N('You bring the *Gull* in after dark, oars muffled with rags, into a little cove south of the rock where the fisher-folk draw up their boats on the shingle. A dozen boats, black and tarred. A row of huts above them, shut tight. Nets drying on poles like grey ghosts.'),
      N('Above the huts, the cliff path climbs through gorse and rock to the high ground above Haldwick. And along it, small and yellow and moving, lanterns. Osric keeps more men on the cliff path than any fishing hamlet needs.'),
      T('I could stay here. Look at it from the sea, sail home, tell myself I\u2019ve seen it. Nobody would know.'),
      T('...I would know.'),
      C('Your mail is heavy on your shoulders. It rings faintly when you move, like distant bells.', [
        { text: 'Leave the mail in the boat. Go up in wool, light and quiet.',
          then: [
            N('You strip off the mail-shirt and roll it in the sail-cloth and push it under the thwart. In your woollen tunic and dark cloak you feel naked, and cold, and very quiet.')
          ] },
        { text: 'Keep the mail on. If they catch you, you\u2019ll want it.',
          effects: { flag: 'sq_cliffs_mail' },
          then: [
            N('You keep it on. It rings, faintly, with every step. You will have to time your movements to the gusts, when the sea-wind roars over the cliff-top and swallows everything.')
          ] }
      ]),
      IF({ flag: 'sq_cliffs_mail' }, [cliffsStealth('mail')], [cliffsStealth('wool')]),
      G('sq_cliffs_view')
    ],

    sq_cliffs_view: [
      CS([
        { bg: 'haldwick_cliffs', fx: 'fog', camera: 'zoomIn', fade: 'black', ambient: 'wind', music: 'sorrow',
          caption: 'The cliff edge. The sea wind, roaring up the rock face. And below, across the narrow neck of the bay, on its fist of black stone: Haldwick.' },
        { bg: 'haldwick_cliffs', fx: 'fog', camera: 'drift',
          caption: 'The hall has been rebuilt. Bigger than before. New timber, pale in the moonlight. A new roof of oak shingles. A new palisade, with a new walk along its top and new torches burning on it.' },
        { closeup: { id: 'ulfr', mood: 'shock', detail: 'eyes' }, sfx: 'heartbeat',
          caption: 'Fifteen years. He has seen it every night of them, burning. He has never once seen it standing.' },
        { bg: 'haldwick_cliffs', fx: 'fog', camera: 'panRight',
          caption: 'On the gable-end, where the golden boars on blue used to fly, a banner stirs in the sea-wind. Green. Rich green. With a silver boar\u2019s head on it.' },
        { closeup: { id: 'osric', mood: 'smile', detail: 'ring' }, fade: 'white', sfx: 'heartbeat',
          who: 'osric', mood: 'smile', lang: 'english',
          text: 'Pay them. Silver is cheaper than blood.' },
        { bg: 'memory_flash', fx: 'embers', camera: 'zoomIn', fade: 'white', music: 'feast',
          caption: 'Torchlight. Harp music. A blue hanging with golden boars and ships. A white dog under the high table with a stolen trout in her jaws.' },
        { bg: 'haldwick_hall_feast', fx: 'embers', camera: 'drift',
          who: 'eadwulf', mood: 'smile', lang: 'english',
          text: 'One day this will all be your trouble. Tonight, though, it\u2019s mine.' },
        { bg: 'memory_flash', fx: 'embers', camera: 'zoomIn',
          who: 'leofrun_child', mood: 'smile', lang: 'english',
          text: 'Leofrun is the wolf-queen and Hwita is her wolf!' },
        { bg: 'haldwick_cliffs', fx: 'fog', camera: 'zoomIn', fade: 'white', music: 'sorrow',
          caption: 'The postern. Down there, sunk deep in the seaward wall, black as an old wound. Somebody has hung a new door in it. Iron-bound. Barred, now, from the inside, with a good new beam.' },
        { bg: 'haldwick_cliffs', fx: 'fog', camera: 'drift', sfx: 'footstep',
          caption: 'A light moves along the seaward wall-walk: a woman with a lantern, in a pale cloak, walking slowly and alone. She stops at the corner above the postern, and stands looking out at the sea for a long time.' },
        { closeup: { id: 'ulfr', mood: 'sad' },
          caption: 'Then she turns, and goes in, and the light goes with her.' }
      ]),
      B('haldwick_cliffs', 'fog', 'drift'),
      A('wind'),
      M('sorrow'),
      IF({ flag: 'knows_leofrun_alive' }, [
        T('A woman in a pale cloak, alone on the wall at night, looking at the sea. Cenwulf said he raised her. Cenwulf said she might be alive.'),
        T('It could be anyone. A servant. A steward\u2019s wife. It could be anyone in the world.'),
        T('...She stood exactly where Mother used to stand. I didn\u2019t know I remembered that until I saw it.')
      ], [
        T('A woman alone on the wall at night, looking at the sea. Somebody\u2019s waiting for a ship. Somebody always is, in Haldwick.')
      ]),
      T('Green banner. Silver boar. On Father\u2019s roof. He didn\u2019t even take down the boar. He just changed the colour of the cloth under it, and hung his own ring on it.'),
      T('I\u2019m lying in the gorse above my own home like a thief. A Dane, in Danish boots, with a Danish axe, looking at the hall I was born in. I don\u2019t know what I came to see. I think I came to see if it would feel like mine.'),
      C('The wind roars up the cliff. Down in the hall, someone lets a door bang.', [
        { text: 'Say your father\u2019s name to the wind.',
          effects: { name: 1 },
          then: [
            S('player', 'Eadwulf.', 'sad', ENG),
            N('The wind takes it at once and throws it away over your shoulder, inland, towards the hills. Nobody hears. Nobody could have.'),
            S('player', 'Eadwulf, son of Eadbald. Ealdorman of Haldwick. My father.', 'sad', ENG),
            T('Fifteen years since I said it aloud. It\u2019s still there. It was always still there. It was only waiting for me to come back here and say it.')
          ] },
        { text: 'Say nothing. Learn the walls: every gate, every torch, every guard.',
          effects: { army: 2 },
          then: [
            N('You lie still and do the thing Sigtrygg taught you on a dozen raids: you look at the place the way a man looks at a lock. The main gate, landward, with a tower. The postern, seaward, barred. Six torches on the walk. Four men, changing at the turn of the tide.'),
            T('Ulfr\u2019s eyes. Sigtrygg\u2019s training. Looking at Aldric\u2019s home like a raider. Maybe one day that\u2019ll be useful. I hate that I think so.')
          ] },
        { text: 'Close your scarred hand into a fist, and turn away.',
          then: [
            N('You look down at your right hand, at the white line across the palm in the moonlight. You close it. You roll onto your back in the gorse and look up at the stars instead, which are the same stars over Haldwick as over Jorvik, and do not care which.'),
            T('The sharp end belongs to the other fellow. Cenwulf said that, in that hall, the night before it burned. I wonder which end I am.')
          ] }
      ]),
      N('Before the sky grows grey you go down: not the cliff path, but the long way, through the gorse and the rocks to the far end of the fishers\u2019 cove, where one hut stands apart from the others with a thread of smoke already rising from its roof.'),
      G('sq_cliffs_wulfstan')
    ],

    sq_cliffs_wulfstan: [
      CS([
        { bg: 'fishing_hut', fx: 'fog', camera: 'drift', fade: 'in', ambient: 'sea', music: 'title',
          caption: 'Dawn on the strand under Haldwick. Grey sea, grey shingle, grey gulls screaming over the boats.' },
        { closeup: { id: 'wulfstan', mood: 'neutral' },
          caption: 'Outside the last hut, an old man sits on an upturned basket with a net across his knees, mending it with a wooden needle and his teeth.' },
        { closeup: { id: 'wulfstan', mood: 'neutral', detail: 'eyes' }, who: 'wulfstan', mood: 'neutral', lang: 'english',
          text: 'I can see you, you know. Behind my boat. You\u2019ve been there since the tide turned. You can come out, or you can stay there and get wet. Tide\u2019s coming.' }
      ]),
      B('fishing_hut', 'fog', 'drift'),
      A('sea'),
      E({ codex: 'wulfstan', flag: 'sq_cliffs_met_wulfstan' }),
      N('He is very old, and very weathered, brown and creased as a walnut, with a woollen cap pulled down to his white eyebrows and hands so scarred by hooks and lines that they look like old rope.'),
      S('wulfstan', 'Sit, then. You\u2019ve Danish boots and a Danish axe, and you\u2019ve been crawling in Osric\u2019s gorse all night, by the look of your knees. And you came down here instead of running for your boat. So.', 'neutral', ENG),
      S('wulfstan', 'Sit. There\u2019s fish. I\u2019m Wulfstan; every gull on this strand knows that much. Don\u2019t tell me your name. I don\u2019t want it. Names are trouble, on this strand.', 'neutral', ENG),
      N('He gives you a herring off the griddle by his fire, burnt black on one side and raw on the other, and watches you eat it. You eat it. It is the best thing you have ever tasted.'),
      S('wulfstan', 'You talk like the Wear-mouth. Or further north. You talk like *here*. Funny, for a Dane.', 'neutral', ENG),
      IF({ flag: 'sq_thrall_helped' }, [
        N('He stops mending. He looks at you, properly, for the first time: the braids, the scar, the eyes.'),
        S('wulfstan', 'My Gytha came home in the spring. Out of the Danes\u2019 country, free, with her collar off and her two little ones beside her. Walking up this strand like a ghost.', 'neutral', ENG),
        S('wulfstan', 'She said a Dane did it. A Dane who talked like a Northumbrian. A Dane who told her boy his name was a lord\u2019s name.', 'neutral', ENG),
        N('He puts the net down altogether.'),
        S('wulfstan', '...Talked like you, she said. Exactly like you.', 'shock', ENG),
        T('Gytha\u2019s father. Of course. *My father still fishes up the coast, under the cliffs.* Under these cliffs. I didn\u2019t think. I never once thought.')
      ]),
      IF({ flag: 'sq_thrall_sold' }, [
        S('wulfstan', 'I had a daughter. Gytha. The reeve took her last autumn, for the Danes\u2019 tribute, her and my two grandchildren. For rent. For *rent*.', 'sad', ENG),
        S('wulfstan', 'A pedlar came through at Easter. Said she\u2019d been sold on to the Frisians, out of Jorvik. Her and the children both. The Frisians. Over the sea. I\u2019ll never see them again in this world.', 'sad', ENG),
        N('He goes back to his net. His hands are perfectly steady. That is the worst part.'),
        T('Gytha. *You speak like home.* I sold her to Orm for ten silver, and her father just fed me a herring off his own fire.'),
        T('I can\u2019t tell him. If I tell him, he\u2019ll kill me, and he\u2019ll be right to. If I don\u2019t tell him, I\u2019ll have to carry this down the strand and into the boat and all the way home. I don\u2019t know which is worse.')
      ]),
      IF({ notFlag: 'sq_thrall_done' }, [
        S('wulfstan', 'I had a daughter. Gytha. The reeve took her last autumn, for the Danes\u2019 tribute, her and my two grandchildren. For rent. For *rent*. Down to Jorvik, in a cart. I don\u2019t know if she lives.', 'sad', ENG),
        T('Gytha. The thrall woman at the quern. *My father still fishes, up the coast, under the cliffs.* Under these cliffs. This is her father.'),
        C('The old man is looking at the sea, not at you.', [
          { text: '\u201cShe lives. I\u2019ve seen her. She grinds corn at a jarl\u2019s steading near Jorvik.\u201d',
            effects: { folk: 3, flag: 'sq_cliffs_told_gytha' },
            then: [
              N('Wulfstan does not move. Then his wooden needle falls out of his fingers onto the shingle, and he does not pick it up.'),
              S('wulfstan', 'Alive. Grinding corn. She always hated grinding corn. She\u2019d sooner gut a hundred herring.', 'sad', ENG),
              S('wulfstan', 'And the little ones? Saewine? Hild?', 'sad', ENG),
              S('player', 'Not with her. Not yet.', 'sad', ENG),
              N('He nods, slowly, and keeps nodding, and looks at the sea.'),
              T('Not yet. I just made a promise to an old man without meaning to. I\u2019ll have to keep it now.')
            ] },
          { text: 'Say nothing.',
            then: [
              T('If I tell him she lives, I have to tell him how I know. And then I\u2019m a man from a Danish jarl\u2019s steading, crawling about in Osric\u2019s gorse. Not yet.')
            ] }
        ])
      ]),
      N('The gulls scream. The tide is coming in, hissing up the shingle. The old man mends his net. After a while he starts talking again, the way old men do, to the sea as much as to you.'),
      G('sq_cliffs_talk')
    ],

    sq_cliffs_talk: [
      B('fishing_hut', 'fog', 'drift'),
      A('sea'),
      C('Wulfstan mends his net. He seems in no hurry for you to go.', [
        { text: 'Ask him about the old lord. The one before Osric.',
          if: { notFlag: 'sq_cliffs_ask_lord' },
          effects: { flag: 'sq_cliffs_ask_lord' },
          then: [
            S('wulfstan', 'Eadwulf? Ha. Eadwulf would come down to this strand at the herring-run with his sleeves rolled up and haul nets with us till his hands bled. A lord! Hauling nets!', 'smile', ENG),
            S('wulfstan', 'He gave us the strand-right. Every fisher-family on this cove, the right to draw up our boats and dry our nets, for ever, no rent. Wrote it on a parchment with his seal.', 'neutral', ENG),
            S('wulfstan', 'Osric\u2019s reeve says the parchment burned in the fire. Very convenient fire, that was. Burned a great many things that were inconvenient.', 'angry', ENG),
            S('wulfstan', 'He had a boy. Aldric. Bright little lad, always in the boats, always asking questions. Burned in the hall with his father. I paid a penny for a Mass for that boy, God rest him. A whole penny.', 'sad', ENG),
            T('A penny for a Mass for my soul. An old fisherman I don\u2019t remember, paying for my soul with his herring-money. And I\u2019m sitting at his fire, eating his fish.')
          ],
          goto: 'sq_cliffs_talk' },
        { text: 'Ask him about the night the hall burned.',
          if: { notFlag: 'sq_cliffs_ask_night' },
          effects: { flag: 'sq_cliffs_ask_night' },
          then: [
            S('wulfstan', 'I was out in my boat that night. After cod, off the point. There was fog on the water, thick as wool. I saw it all from the sea.', 'neutral', ENG),
            S('wulfstan', 'I\u2019ll tell you what I saw, because nobody else ever wanted to hear it. Before the Danish ships came round the point, there was a light at the postern. A lantern. Swung three times, slow, out over the sea.', 'neutral', ENG),
            S('wulfstan', 'Three times. Like a signal. And then the ships came out of the fog, straight to the strand under the postern, as if they\u2019d been called there by name.', 'angry', ENG),
            E({ flag: 'sq_cliffs_lantern' }),
            CS([
              { bg: 'haldwick_yard_night', fx: 'fog', fade: 'white', camera: 'zoomIn', sfx: 'heartbeat',
                caption: 'The postern. Moonlight. A hooded man in a Saxon cloak lifting the bar. A glint of silver on his hand.' },
              { closeup: { id: 'hooded_man', mood: 'neutral', detail: 'ring' },
                caption: 'A boar\u2019s-head ring. And in his other hand, though the boy under the wall never saw it until this moment, a lantern.' }
            ]),
            B('fishing_hut', 'fog', 'drift'),
            S('wulfstan', 'I told the reeve, after. Osric\u2019s reeve. He said I was drunk. Said if I told it again, I\u2019d lose my boat-place. So I stopped telling it. And I\u2019ve not had a drop of ale since that night, just to spite him.', 'angry', ENG),
            T('A lantern at the postern, swung three times. Someone inside called the ships in. Cenwulf said the gate was opened from inside. Now a fisherman says the ships were *called*.'),
            T('Someone stood on my father\u2019s wall with a lantern and invited Hrolf to dinner.')
          ],
          goto: 'sq_cliffs_talk' },
        { text: 'Ask him about Haldwick now. About Osric.',
          if: { notFlag: 'sq_cliffs_ask_now' },
          effects: { flag: 'sq_cliffs_ask_now' },
          then: [
            S('wulfstan', 'Osric. *Lord* Osric. A very good lord, everyone says. Gives silver to the Church. Built a new chapel. Has the monks pray for his brother\u2019s soul every Michaelmas, very loud, so everyone can hear.', 'neutral', ENG),
            S('wulfstan', 'And every autumn he pays the Danes to keep their ships off his coast. And when the silver runs short, his reeve fills the cart with people. Debtors. Widows. Fishermen\u2019s daughters.', 'angry', ENG),
            S('wulfstan', 'He keeps more men on the cliff than he needs, and more on the strand. He\u2019s afraid of something. Rich men always are.', 'neutral', ENG),
            IF({ flag: 'knows_leofrun_alive' }, [
              S('player', 'Is there a girl at the hall? A young woman. Fair. About nineteen.', 'neutral', ENG),
              N('Wulfstan looks at you sideways for a long moment.'),
              S('wulfstan', 'The Lady Leofrun. Eadwulf\u2019s girl. Osric\u2019s ward. She walks the strand sometimes, early, with a basket. Gives bread to the fisher-wives. Asks about the boats. Sings to herself.', 'neutral', ENG),
              S('wulfstan', 'She has her mother\u2019s walk. Sad-eyed, though. She stands on the wall at night and looks at the sea. Like she\u2019s waiting for somebody who never comes.', 'sad', ENG),
              T('The woman on the wall. In the pale cloak, alone, at night, looking at the sea. It was her. It was Leofrun.'),
              T('She\u2019s waiting for somebody who never comes. Fifteen years, Leofrun. I\u2019m sorry. I\u2019m sorry. I didn\u2019t know.')
            ])
          ],
          goto: 'sq_cliffs_talk' },
        { text: 'That\u2019s enough. It\u2019s time to decide what to tell him.',
          goto: 'sq_cliffs_decide' }
      ])
    ],

    sq_cliffs_decide: [
      B('fishing_hut', 'fog', 'zoomIn'),
      A('sea'),
      M('tension'),
      N('The sun is up now, a pale disc in the sea-haze. Up the strand, doors are opening. A woman comes out of a hut with a bucket. Somewhere a child is crying for its breakfast. You do not have long.'),
      S('wulfstan', 'So. Dane with a Wear-mouth tongue. You\u2019ve eaten my fish and heard my stories. Are you going to tell me who you are? Or are you going to get back in your little boat and go home?', 'neutral', ENG),
      T('He knew my father. He paid a penny for my soul. He saw the lantern at the postern. If I tell him, I have a friend on this strand. One of Father\u2019s people.'),
      T('If I\u2019m wrong about him, one word to Osric\u2019s reeve, and I\u2019m a dead man on a Saxon beach, and Osric knows that Aldric of Haldwick is alive.'),
      IF({ max: { folk: -1 } }, [
        IF({ notFlag: 'sq_thrall_helped' }, [
          T('And the Danes I run with have burned this coast, raided it, carted its people off for silver. Folk like this don\u2019t forget that. Why should he trust me? What have I ever done for the likes of him?')
        ])
      ]),
      C('Wulfstan is waiting. The tide hisses at your feet.', [
        { text: 'Tell him who you are.',
          hint: 'Risky: an old fisherman has no reason to trust a Dane',
          goto: 'sq_cliffs_reveal' },
        { text: 'Stay silent. Thank him for the fish, and ask about the patrols on the cliff.',
          effects: { flag: 'sq_cliffs_patrols_learned' },
          goto: 'sq_cliffs_silent' }
      ])
    ],

    sq_cliffs_reveal: [
      B('fishing_hut', 'fog', 'zoomIn'),
      A('sea'),
      S('player', 'My name is Aldric. Son of Eadwulf. You paid a penny for my soul. I\u2019ve come to say you wasted it. I didn\u2019t burn.', 'neutral', ENG),
      N('You hold up your right hand, palm out. The white scar across it.'),
      IF({ any: [{ min: { folk: 0 } }, { flag: 'sq_thrall_helped' }] }, [
        G('sq_cliffs_reveal_good')
      ], [
        G('sq_cliffs_reveal_bad')
      ])
    ],

    sq_cliffs_reveal_good: [
      CS([
        { closeup: { id: 'wulfstan', mood: 'shock' }, sfx: 'heartbeat', music: 'sorrow',
          caption: 'Wulfstan stares at the scar. Then at your face. Then at the scar again. His mouth works. No sound comes out.' },
        { closeup: { id: 'wulfstan', mood: 'sad' }, who: 'wulfstan', mood: 'sad', lang: 'english',
          text: 'Eadwulf\u2019s jaw. God help me. I said it to myself the moment you came out from behind that boat. Eadwulf\u2019s jaw, on a Dane. I thought I was going soft.' },
        { bg: 'fishing_hut', fx: 'fog', camera: 'zoomIn',
          caption: 'The old man gets up off his basket. His knees crack like kindling. And then, slowly, painfully, on the wet shingle, he kneels.' }
      ]),
      B('fishing_hut', 'fog', 'drift'),
      A('sea'),
      S('player', 'Get up. Please. You don\u2019t kneel to me. I\u2019m a Dane with a Danish axe.', 'neutral', ENG),
      S('wulfstan', 'I\u2019ll kneel to whoever I like on my own strand. I knelt to your father. I\u2019ll kneel to his son. Then I\u2019ll get up, if you help me, because my knees are terrible.', 'sad', ENG),
      N('You help him up. He holds on to your arms a moment longer than he needs to, gripping hard, as if to make sure you are solid.'),
      IF({ flag: 'sq_thrall_helped' }, [
        S('wulfstan', 'It was you. Gytha\u2019s Dane. Of course it was you. Who else would talk like that and do a thing like that? Who else in all the Danes\u2019 country?', 'sad', ENG),
        S('wulfstan', 'My grandson Saewine\u2019s in my boat every day now. Learning every rock. He says when he\u2019s grown he\u2019s going to find the Dane who talked like us and pay him back. I\u2019ll tell him he doesn\u2019t have to look far.', 'smile', ENG)
      ]),
      S('wulfstan', 'Listen to me, Aldric son of Eadwulf. Listen, because I\u2019m old and I won\u2019t say it twice.', 'neutral', ENG),
      S('wulfstan', 'You\u2019ll come back. It\u2019s in your face. It\u2019s in your father\u2019s jaw. When you do, don\u2019t come by the gate, and don\u2019t come by the cliff. Come by the sea.', 'neutral', ENG),
      S('wulfstan', 'There\u2019s a way into that rock from the water that the fisher-folk know and nobody else. Not Osric, not his reeve, not his fine new huscarls. The sea made it, before there were lords. When it\u2019s time, come to this hut, and ask for Wulfstan, or Wulfstan\u2019s kin. We\u2019ll show you.', 'neutral', ENG),
      E(Object.assign({ oath: 1, folk: 3, name: 1, flags: { sq_cliffs_revealed: true, sq_cliffs_done: true }, xp: 30 }, cliffsQuest('done', 'You looked down on Haldwick from the cliffs and saw your uncle\u2019s green banner on your father\u2019s roof. On the strand below, you told the old fisherman Wulfstan who you are. He knelt to you. When you come back, he says, come by the sea: the fisher-folk know a way into the rock.'))),
      T('One old fisherman with bad knees and no ale. An Oath-Token, Cenwulf would call him. One of Father\u2019s people, still here, still waiting, still paying pennies for Masses.'),
      T('*Come by the sea.* Sigtrygg taught me ships. My father\u2019s people know the rock. Maybe I\u2019m going to need both halves of me after all.'),
      G('sq_cliffs_home')
    ],

    sq_cliffs_reveal_bad: [
      B('fishing_hut', 'fog', 'drift'),
      A('sea'),
      N('Wulfstan looks at the scar. He looks at your face. Something moves in his creased old face, quick, like a fish turning under water. Then he smiles, wide and warm, and spreads his hands.'),
      S('wulfstan', 'Aldric! Eadwulf\u2019s boy! God be praised, God be praised! Sit, sit, lord, sit down, you\u2019ll have more fish. Ale! I\u2019ve no ale. Wait. Wait here.', 'smile', ENG),
      N('He goes to the door of his hut and shouts inside, to a boy you had not known was there.'),
      S('wulfstan', 'Cuthbert! Run up to the hall kitchens, quick, and fetch ale for our guest! The good ale! Run, boy!', 'smile', ENG),
      N('A thin boy shoots out of the hut and runs, barefoot, up the strand towards the cliff path. Very fast. Much faster than any boy has ever run for ale.'),
      T('*To the hall.* He sent the boy to the hall.'),
      CS([
        { closeup: { id: 'wulfstan', mood: 'sad' }, who: 'wulfstan', mood: 'sad', lang: 'english',
          text: 'Forgive me, lord. Osric pays a silver penny for every Dane found on his strand. A whole penny. And you\u2019re more Dane than anything, whatever your father\u2019s jaw says.' },
        { closeup: { id: 'wulfstan', mood: 'angry' }, who: 'wulfstan', mood: 'angry', lang: 'english',
          text: 'Your Danes burned this coast every summer for fifteen years. What did you ever do for the likes of us? Name me one thing. One.' },
        { bg: 'fishing_hut', fx: 'fog', camera: 'shake', sfx: 'horn', music: 'battle',
          caption: 'A horn on the cliff path. Then hooves on the shingle: riders, coming down from the hall at the gallop, with spears.' }
      ]),
      B('fishing_hut', 'fog', 'shake'),
      A('battle'),
      { t: 'combat',
        config: { mode: 'gauntlet', title: 'Osric\u2019s Riders', bg: 'fishing_hut',
          enemies: [{ id: 'fyrdman', name: 'Osric\u2019s Rider' }, { id: 'saxon_spearman', name: 'Osric\u2019s Rider' }, { id: 'saxon_thegn', name: 'Osric\u2019s Huscarl' }],
          loseMode: 'retry' },
        branches: { win: [E({ xp: 25 })] } },
      CS([
        { bg: 'fishing_hut', fx: 'fog', camera: 'shake', sfx: 'splash',
          caption: 'Three men down on the shingle. More coming down the cliff path. Ulfr runs for the *Gull* through the shallows, pushes her off, and drags himself over the gunwale as the first spear hisses into the sea beside him.' },
        { bg: 'longship_sea_day', fx: 'fog', camera: 'zoomOut', sfx: 'arrow',
          caption: 'Arrows, falling short. The sail, filling. Haldwick, shrinking into the haze, with a crowd of riders on the strand below it, shouting.' },
        { closeup: { id: 'wulfstan', mood: 'sad' },
          caption: 'And at the end of the strand, by the last hut, an old man in a woollen cap, standing quite still, watching the little boat go.' }
      ]),
      B('longship_sea_day', 'fog', 'drift'),
      A('sea'),
      M('sorrow'),
      E(Object.assign({ flags: { sq_cliffs_betrayed: true, sq_cliffs_done: true } }, cliffsQuest('done', 'You looked down on Haldwick from the cliffs and saw your uncle\u2019s green banner on your father\u2019s roof. On the strand, you told the old fisherman Wulfstan who you are. He sold you to Osric\u2019s riders for a silver penny. You escaped by sea. Osric\u2019s men now know a Dane with a Northumbrian tongue was asking questions on the strand.'))),
      T('*What did you ever do for the likes of us?* He was right. That\u2019s the worst of it. He was right, and he sold me, and I can\u2019t even hate him for it.'),
      T('Osric\u2019s men know a Dane came asking. Do they know which Dane? Did the old man say the name? I don\u2019t know. I\u2019ll be looking over my shoulder for a long time.'),
      G('sq_cliffs_home')
    ],

    sq_cliffs_silent: [
      B('fishing_hut', 'fog', 'drift'),
      A('sea'),
      S('player', 'No name. I\u2019m a trader who got lost in the fog. Thank you for the fish.', 'neutral', ENG),
      S('wulfstan', 'Lost in the fog. In Osric\u2019s gorse. All night. Very lost.', 'neutral', ENG),
      S('player', 'Very lost. If I got lost again, some night, which way should I not go?', 'neutral', ENG),
      N('Wulfstan looks at you for a long moment. Then he laughs, a short creaking laugh like a rowlock, and spits in the fire.'),
      S('wulfstan', 'Don\u2019t go up the cliff path at the turn of the tide. That\u2019s when they change the lantern-watch, and the new men are wide awake and the old men are cross. Go up in the middle of the watch, when they\u2019re cold and bored and talking about their wives.', 'neutral', ENG),
      S('wulfstan', 'Don\u2019t go near the main gate. Twelve men in the gate-tower, day and night. Osric\u2019s afraid of the land side. Always has been.', 'neutral', ENG),
      S('wulfstan', 'But the postern path, down the seaward rock... nobody watches that after midnight. The steward keeps the key, and the steward drinks. Everybody on this strand knows it. Nobody on this strand would ever tell a Dane.', 'smile', ENG),
      N('He goes back to his net.'),
      S('wulfstan', 'So I haven\u2019t. Go on. Before the reeve\u2019s boy comes down for the fish-tithe. You\u2019re a strange Dane. I\u2019ll pray for you, whoever you are. It\u2019ll confuse God, but He\u2019s used to me.', 'neutral', ENG),
      E(Object.assign({ flag: 'sq_cliffs_done', xp: 25 }, cliffsQuest('done', 'You looked down on Haldwick from the cliffs and saw your uncle\u2019s green banner on your father\u2019s roof. You kept your name from the old fisherman Wulfstan, but he told you how Osric\u2019s men watch the cliff and the gate, and that nobody watches the postern path after midnight.'))),
      T('The postern path. Unwatched after midnight, because a steward drinks. The same postern. The same door. Somebody walked through it once to let the Danes in.'),
      T('Maybe one day I\u2019ll walk through it to let them out.'),
      G('sq_cliffs_home')
    ],

    sq_cliffs_home: [
      CS([
        { bg: 'longship_sea_day', fx: 'none', camera: 'panLeft', fade: 'black', ambient: 'sea', music: 'title',
          caption: 'Three days south, alone in the *Gull*, with the wind on the quarter and the coast of Northumbria sliding by on the right hand now.' },
        { bg: 'longship_sea_night', fx: 'fog', camera: 'drift',
          caption: 'He does not sleep much. He sits at the steering-oar under the stars with his scarred hand on the tiller and a hall on a black rock behind his eyes.' },
        { bg: 'steading_spring', fx: 'fog', camera: 'zoomIn', fade: 'in', sfx: 'footstep',
          caption: 'At the steading landing, Sigtrygg is waiting. He has been waiting, the steward says later, every evening for three days.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' }, who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'Good fair at the Tyne?' }
      ]),
      B('steading_spring', 'fog', 'drift'),
      A('wind'),
      C('Sigtrygg is looking at the seal-oil jars in the *Gull*. All of them still full.', [
        { text: '\u201cThe prices were bad.\u201d',
          then: [
            S('sigtrygg', 'Hm. They always are, at the Tyne.', 'neutral', NOR),
            N('He takes one end of the boat and helps you haul her up the shingle, and does not ask anything else. Not one thing.')
          ] },
        { text: '\u201cI didn\u2019t go to the Tyne.\u201d',
          effects: { bond: { sigtrygg: 1 } },
          then: [
            S('sigtrygg', 'No.', 'neutral', NOR),
            N('He takes one end of the boat and helps you haul her up the shingle. When she is up, he stands with his hand on her stem-post a long time, breathing hard, an old man after a heavy lift.'),
            S('sigtrygg', 'You came back. That\u2019s what I asked. You came back.', 'sad', NOR),
            T('He didn\u2019t ask where. He was afraid to. I could see it. My father, who isn\u2019t afraid of Hrolf, or the Saxons, or the sea, was afraid to ask me where I\u2019d been.')
          ] }
      ]),
      G(HUB)
    ]
  });

  /* ######################################################################################
   * 6. THE SILVER HOARD  (spring)
   * ################################################################################### */
  var HOARD_PLACE = 'Wealdham, on the border of Sigtrygg\u2019s lands';

  Game.registerScenes({

    sq_hoard_start: [
      CARD('The Silver Hoard', 'Whose is the buried thing?', HOARD_PLACE),
      CS([
        { bg: 'border_village', fx: 'dust', camera: 'drift', fade: 'in', ambient: 'wind', music: 'title',
          caption: 'Wealdham. A Saxon village of thirty roofs and a little wooden church, on the very edge of the Danelaw, where Sigtrygg\u2019s lands run out and nobody\u2019s quite begin.' },
        { bg: 'border_village', fx: 'dust', camera: 'zoomIn', sfx: 'shield_hit',
          caption: 'A spring morning. A Danish settler with one hand is ploughing his strip on the hill above the village, the iron share biting through the turf. Then it bites on something that rings.' },
        { bg: 'border_village', fx: 'dust', camera: 'zoomIn', sfx: 'chain',
          caption: 'A pot. A plain clay pot, cracked by the plough. And spilling out of the crack, into the black spring earth, a flash of white metal.' },
        { bg: 'border_village', fx: 'dust', camera: 'shake', ambient: 'crowd',
          caption: 'By noon, every soul in Wealdham is standing round the hole, shouting. By evening, two riders are on the road to Sigtrygg\u2019s steading: one Saxon, one Dane, riding very carefully not to look at each other.' }
      ]),
      B('steading_spring', 'none', 'zoomIn'),
      A('fire'),
      M('tension'),
      E(hoardQuest('active', 'A Danish settler\u2019s plough has turned up a buried hoard of silver at Wealdham, on the border of Sigtrygg\u2019s lands. The Saxon village says it is theirs. The settler says it is his. Sigtrygg has sent you to judge, in his name.')),
      N('Sigtrygg hears the two riders out at the high seat. The Dane speaks first, loudly, in Norse. The Saxon speaks second, carefully, in English, through a steading thrall who translates perhaps half of it.'),
      N('When they have finished, Sigtrygg sits back and strokes his beard, and looks for a long time at the fire. Then he looks at you.'),
      S('sigtrygg', 'You go.', 'neutral', NOR),
      S('player', 'Me?', 'shock', NOR),
      S('sigtrygg', 'You speak both tongues. You know the law of the Danes, because I beat it into you, and you\u2019ve got some notion of the law of the Saxons, because you were born to it. I don\u2019t. I\u2019d have to hang somebody just to understand what they were saying.', 'neutral', NOR),
      N('He twists a heavy gold ring off his thumb, the one with the wolf\u2019s head that he wears at the Thing, and holds it out to you.'),
      S('sigtrygg', 'Wear that. Speak with my voice. Whatever you judge, I\u2019ll stand by it, so judge well, because I don\u2019t like standing by things.', 'neutral', NOR),
      S('sigtrygg', 'And take the monk. Saxon priests write everything down. If there\u2019s writing, he can read it, and if there\u2019s none, he can pray for some.', 'smile', NOR),
      C('Sigtrygg\u2019s wolf-ring lies heavy in your palm.', [
        { text: '\u201cI\u2019ll judge it as you would.\u201d',
          effects: { kin: 2 },
          then: [
            S('sigtrygg', 'No you won\u2019t. I\u2019d judge it in an afternoon and be home for supper. Judge it as *you* would. That\u2019s why I\u2019m sending you.', 'neutral', NOR)
          ] },
        { text: '\u201cI\u2019ll judge it fairly. Even if that\u2019s not in the Dane\u2019s favour.\u201d',
          effects: { folk: 2 },
          then: [
            S('sigtrygg', 'Fair. Ha. Fair is a word the losing side uses. But yes. Even then. A jarl who only judges for Danes soon has no Saxons to plough for him, and then he has no supper either.', 'neutral', NOR)
          ] }
      ]),
      CS([
        { bg: 'army_march', fx: 'dust', camera: 'panRight', fade: 'black', ambient: 'wind', music: 'title',
          caption: 'Two days\u2019 ride south and west, along the old Roman road, through country that cannot decide whose it is: a Danish farm, a Saxon farm, a burned farm, a Danish farm again.' },
        { closeup: { id: 'wynstan', mood: 'neutral' }, who: 'wynstan', mood: 'neutral', lang: 'english',
          text: 'A judge. You. With a jarl\u2019s ring. Do you know, at St. Cuthred\u2019s, the abbot used to say that the worst judges were the ones who wanted the job, and the second-worst were the ones who didn\u2019t. Which are you?' },
        { closeup: { id: 'ulfr', mood: 'neutral' },
          caption: 'Ulfr does not answer. He is turning the wolf-ring on his finger, round and round, the way the Hagwood farmer turned his hat.' }
      ]),
      G('sq_hoard_arrive')
    ],

    sq_hoard_arrive: [
      B('border_village', 'dust', 'zoomIn'),
      A('crowd'),
      M('tension'),
      N('Wealdham is waiting for you. All of it. Saxon villagers in a tight knot outside the church, with their reeve in front. Danish settlers from the hill farms in a smaller, louder knot by the ford, with a one-handed man in front. Between them, a strip of trampled mud, and nobody standing on it.'),
      N('And between the two knots, under an old cloak on a hurdle, guarded by Sigtrygg\u2019s own bailiff, something lumpy and heavy and silent.'),
      AS('dane_settler', TOKI, 'Jarl\u2019s son! Good. Good. Now we\u2019ll have law. That\u2019s my field. My plough. My pot. Granted me by the jarls at the share-out, seven winters gone, and the field-stones to prove it.', 'angry', NOR),
      AS('saxon_villager', WIGHEARD, 'My lord. Wigheard, reeve of Wealdham. That silver was ours before any Dane set foot on this hill. It is the plate of our church, St. Cynebald\u2019s, hidden in the year the heathens came. We ask only for what is God\u2019s.', 'neutral', ENG),
      AS('dane_settler', TOKI, 'What\u2019s he saying? He\u2019s saying it\u2019s theirs, isn\u2019t he? Tell him from me: Saxon pig-thieves, the lot of them. They\u2019d steal the iron off a plough if you turned your back. Tell him exactly that.', 'angry', NOR),
      T('Every eye on the strip of mud is on me. Saxons waiting to hear what the Dane said. Danes waiting to hear what I say he said. I\u2019m the only bridge across this mud. I could make it a good bridge or a true one.'),
      C('Wigheard is waiting for the Dane\u2019s words in English.', [
        { text: 'Translate it exactly: \u201cHe calls you pig-thieves.\u201d',
          effects: { name: 1, flag: 'sq_hoard_true_words' },
          then: [
            S('player', 'He says you are pig-thieves, all of you, and you would steal the iron off a plough. His words. Not mine.', 'neutral', ENG),
            N('A roar from the Saxon knot. A stone flies, and falls short. Wigheard throws his arms wide and bellows until his people quieten, red-faced, and then turns back to you, very stiff.'),
            AS('saxon_villager', WIGHEARD, 'Thank you for the truth of it, my lord. It is more than we usually get. Tell *him* this, then, word for word: we have never stolen from him. He stole from us. A whole hillside.', 'angry', ENG),
            S('player', '*(in Norse, to Toki)* He says they never stole from you. He says you stole a hillside from them.', 'neutral', NOR),
            AS('dane_settler', TOKI, '*Stole?* The jarls gave it me! Seven winters I\u2019ve broken my back on it!', 'angry', NOR),
            T('Truth goes both ways across a bridge. Now they\u2019re both angry. At least they\u2019re angry about the real thing.')
          ] },
        { text: 'Soften it: \u201cHe says he fears you\u2019ll take what is his.\u201d',
          effects: { folk: 2, army: -2, flag: 'sq_hoard_soft_words' },
          then: [
            S('player', 'He says he is afraid you will take what he believes is his. He has worked that field seven years.', 'neutral', ENG),
            N('Wigheard\u2019s shoulders come down a little. The Saxon knot mutters, but nobody picks up a stone.'),
            AS('dane_settler', DANE_CROWD, '*(to Toki, in Norse, not quietly)* That wasn\u2019t what you said. That wasn\u2019t half what you said. He\u2019s gone soft on them, the jarl\u2019s Saxon.', 'angry', NOR),
            AS('dane_settler', TOKI, 'Shut up, Bersi.', 'neutral', NOR),
            N('But Toki looks at you differently after that. Narrow-eyed. Weighing.'),
            T('A gentler bridge. The Saxons are calmer. The Danes heard what I left out. Every word I choose, somebody notices which word I didn\u2019t choose.')
          ] }
      ]),
      N('Wynstan, at your elbow, has already taken out his wax tablet and stylus, and is writing everything down in tiny furious letters.'),
      S('wynstan', 'Before you judge, my lord judge, you might consider looking at the thing being judged. It\u2019s customary. Even among the heathen, I imagine.', 'neutral', ENG),
      G('sq_hoard_inquiry')
    ],

    sq_hoard_inquiry: [
      B('border_village', 'dust', 'drift'),
      A('crowd'),
      C('The afternoon is wearing on. Where will you look?', [
        { text: 'Lift the cloak off the hurdle. Look at the hoard itself.',
          if: { notFlag: 'sq_hoard_layers' },
          effects: { flag: 'sq_hoard_layers' },
          goto: 'sq_hoard_silver' },
        { text: 'Walk the field\u2019s boundary, and look at the stones.',
          if: { notFlag: 'sq_hoard_stones' },
          effects: { flag: 'sq_hoard_stones' },
          goto: 'sq_hoard_bounds' },
        { text: 'An old woman by the church door hasn\u2019t taken her eyes off you.',
          if: { notFlag: 'sq_hoard_widow' },
          effects: { flag: 'sq_hoard_widow' },
          goto: 'sq_hoard_eadgifu' },
        { text: 'Speak to Toki alone, away from the others.',
          if: { notFlag: 'sq_hoard_toki' },
          effects: { flag: 'sq_hoard_toki' },
          goto: 'sq_hoard_toki_talk' },
        { text: 'You have seen enough. Call them together, and give judgement.',
          goto: 'sq_hoard_judge' }
      ])
    ],

    sq_hoard_silver: [
      CS([
        { bg: 'border_village', fx: 'dust', camera: 'zoomIn', sfx: 'chain',
          caption: 'The bailiff draws back the cloak. Under it, on the hurdle, the broken pot and its insides: a heap of white metal that catches the spring sun and throws it back into every face.' },
        { bg: 'border_village', fx: 'dust', camera: 'drift',
          caption: 'On top: hack-silver. Arm-rings chopped into lengths. A twisted neck-ring. Frankish pennies, Arab coins with their strange script, a brooch bent double. Raider\u2019s silver. Silver that has been weighed in a great many hands.' },
        { bg: 'border_village', fx: 'dust', camera: 'zoomIn', sfx: 'bell',
          caption: 'Underneath, wrapped in rotten linen: a chalice, dented. A paten, black with tarnish. A little silver cross with three garnets, one missing. Church plate.' }
      ]),
      B('border_village', 'dust', 'drift'),
      A('crowd'),
      N('Wynstan kneels beside the hurdle and turns the paten over in his ink-stained fingers, very gently, as if it were a sleeping child. He rubs at the tarnish with his sleeve.'),
      S('wynstan', 'There are letters. Here, round the rim. *Sancte Cynebalde, ora pro nobis.* \u201cSaint Cynebald, pray for us.\u201d And a name. *Wighelm presbyter me fieri iussit.* \u201cWighelm the priest ordered me made.\u201d', 'neutral', ENG),
      S('wynstan', 'Well. That much is theirs, then. Whatever else is in that pot, this cup and plate belonged to the church of this village. God has signed it.', 'neutral', ENG),
      N('You pick up one of the arm-rings from the top layer. Danish work, heavy, twisted. On the inside, scratched small in runes, the way a man marks a thing he means to keep: ᚺᛅᚢᚴᛦ.'),
      S('player', '*Haukr.* Hauk. Somebody called Hauk owned this.', 'neutral', NOR),
      X('heartbeat'),
      AS('dane_settler', TOKI, 'Hauk? Let me see that. Let me see it. Gods. Gods, that\u2019s my brother\u2019s ring. That\u2019s my brother\u2019s.', 'shock', NOR),
      AS('dane_settler', TOKI, 'Hauk. My brother. He came over with the first ships, years before me. He died at the fight by Thetford. I never knew what became of his share. I thought it went on his pyre, or some thief had it.', 'sad', NOR),
      AS('dane_settler', TOKI, 'He was *here*? He buried it in *my* field? He buried his silver on top of the Saxons\u2019 cup?', 'shock', NOR),
      T('Two layers. Two pots in one. A priest\u2019s cup buried in fear, and a Dane\u2019s silver buried on top of it, years later, in the same hole. As if Hauk knew exactly where to dig.'),
      T('How did Hauk know where the priest\u2019s silver was? There\u2019s only one way a raider learns where a priest has hidden things.'),
      G('sq_hoard_inquiry')
    ],

    sq_hoard_bounds: [
      B('border_village', 'dust', 'panRight'),
      A('wind'),
      M('title'),
      N('You walk the bounds of Toki\u2019s field with Wigheard on one side of you and Toki on the other, neither speaking to the other, both speaking to you, at once, in two languages.'),
      N('At each corner of the field stands a boundary stone, waist-high, grey, mossed on the north side. Toki slaps each one as he passes it, like a man slapping a good horse.'),
      AS('dane_settler', TOKI, 'There. And there. The share-out stones. Every field the jarls gave out, they set stones round it, and called witnesses, and that\u2019s the law. The stones say it\u2019s mine.', 'neutral', NOR),
      N('But at the third stone you stop. You crouch. The moss is on the *south* side of this one. And at its foot, the turf is a different green: a long rectangle of it, sunk a little, where something heavy once lay for a very long time.'),
      S('player', 'This stone\u2019s been moved. Turned round and dragged. Look. The old bed of it is still there, thirty paces down the hill.', 'neutral', NOR),
      AS('saxon_villager', WIGHEARD, '*(when you tell him in English)* Yes. Yes! The share-out. Seven winters back. The Danes came with ropes and oxen and moved our stones up the hill and called it law. That field was our common. Our pigs ran on it. My father\u2019s pigs.', 'angry', ENG),
      AS('dane_settler', TOKI, 'I didn\u2019t move any stones! I came over from Jutland two winters after. They gave me the field with the stones already round it! I paid the jarl\u2019s steward a cow for it!', 'angry', NOR),
      T('Both telling the truth. The stones were moved, and Toki never moved them. The men who did are dead or gone or sitting in Jorvik with gold on their arms.'),
      T('Danish law says the stones make it Toki\u2019s. Saxon memory says the stones are a lie. I was born to one and raised by the other, and they\u2019re both right, and they can\u2019t both be.'),
      G('sq_hoard_inquiry')
    ],

    sq_hoard_eadgifu: [
      B('monastery_chapel', 'none', 'zoomIn'),
      A('wind'),
      M('sorrow'),
      N('The old woman leads you into the church without asking. It is tiny and dark, with a beaten-earth floor, a wooden altar, and a crucifix carved by somebody with more love than skill. There is a long dark stain on the threshold that years of scrubbing have not lifted.'),
      AS('saxon_villager', EADGIFU, 'I kept house for Father Wighelm. Thirty years. I know what\u2019s in that pot better than any of them out there shouting about it.', 'neutral', ENG),
      AS('saxon_villager', EADGIFU, 'The year the heathens took York, word came down the road ahead of them. Father Wighelm took the cup and the plate and the little cross, and went up the hill in the dark with a spade, alone. He wouldn\u2019t tell even me where. \u201cWhat you don\u2019t know, they can\u2019t burn out of you,\u201d he said.', 'neutral', ENG),
      AS('saxon_villager', EADGIFU, 'They came at harvest. A crew of them, off the river. They wanted the church silver. Father Wighelm told them there was none. They didn\u2019t believe him.', 'sad', ENG),
      N('She looks down at the stain on the threshold.'),
      AS('saxon_villager', EADGIFU, 'They were at him from noon until dark. Here. At his own door. The one in charge was a young man with a hawk on his shield. Laughing. And at the end Father told him. God forgive him, at the very end he told him, and they killed him anyway.', 'sad', ENG),
      AS('saxon_villager', EADGIFU, 'The next morning the hawk-shield went up the hill with a spade. Alone. And came back down with nothing in his hands, and laughing. We thought he\u2019d dug it up and hidden it in his clothes. We thought it was gone for ever.', 'sad', ENG),
      T('A hawk on his shield. Haukr. Hawk. He took the priest\u2019s secret out of him at this door, and went up the hill and found the pot, and buried his own silver in it with the priest\u2019s, and meant to come back for both. And then Thetford. And he never came back.'),
      T('Toki\u2019s brother killed this village\u2019s priest. Toki farms the field where he hid the price of it. And Toki doesn\u2019t know.'),
      C('Old Eadgifu is watching your face.', [
        { text: '\u201cThe man with the hawk-shield is dead. He died in battle, far from here.\u201d',
          then: [
            AS('saxon_villager', EADGIFU, 'Good. God forgive me. Good.', 'angry', ENG),
            AS('saxon_villager', EADGIFU, 'Was it slow?', 'neutral', ENG),
            S('player', 'I don\u2019t know.', 'neutral', ENG),
            AS('saxon_villager', EADGIFU, 'Then I\u2019ll pray it was. And then I\u2019ll confess that I prayed it. That\u2019s the bargain, with God. You can want anything you like, as long as you\u2019re sorry after.', 'neutral', ENG)
          ] },
        { text: '(Kneel at the stain on the threshold, and cross yourself.)',
          effects: { church: 3 },
          then: [
            N('You kneel. Your hand goes to your forehead, your chest, your shoulders, without asking you first, the way it did when you were eight in Bishop Wigmund\u2019s chapel. Behind you, Eadgifu draws in a sharp breath.'),
            AS('saxon_villager', EADGIFU, 'A Dane who crosses himself. Who kneels for Father Wighelm. Well. Well. God has a strange sense of humour this spring.', 'neutral', ENG),
            T('Thor\u2019s hammer on my chest. The sign of the cross on top of it. I\u2019m a walking boundary-stone. Somebody keeps moving me.')
          ] }
      ]),
      G('sq_hoard_inquiry')
    ],

    sq_hoard_toki_talk: [
      B('border_village', 'dust', 'drift'),
      A('wind'),
      M('sorrow'),
      N('You find Toki sitting on the edge of his own furrow with his one hand hanging between his knees, looking at the hole his plough made. His other arm ends in a leather cap above the wrist.'),
      AS('dane_settler', TOKI, 'Frankish axe. Long time ago. I was a better farmer than a fighter, even then. You\u2019d think I\u2019d have learned sooner.', 'neutral', NOR),
      AS('dane_settler', TOKI, 'Five children. A wife with a cough. Two cows, one dry. This field\u2019s thin. Stones and clay. Last winter we ate the seed-corn. This spring I borrowed seed from the Saxons, from Wigheard, at a fifth again at harvest. Did he tell you that?', 'sad', NOR),
      S('player', 'No.', 'neutral', NOR),
      AS('dane_settler', TOKI, 'No. He\u2019s a decent man, for a Saxon. Decent enough not to say it in front of everyone. And now I\u2019m standing in the mud calling his people pig-thieves.', 'sad', NOR),
      AS('dane_settler', TOKI, 'Without that silver, I lose the farm by Michaelmas. And then it goes back to some jarl\u2019s steward, and some jarl\u2019s steward gives it to some other poor Jutlander, and the stones stay where they are. That\u2019s all. That\u2019s the whole saga. Not much of one.', 'neutral', NOR),
      IF({ flag: 'sq_hoard_widow' }, [
        T('He doesn\u2019t know what his brother did here. If I tell him, he\u2019ll never be able to look at Wigheard again. If I don\u2019t, I\u2019m judging him on something he doesn\u2019t know.'),
        C('Toki looks up at you, waiting.', [
          { text: 'Tell him what Hauk did at the church door.',
            then: [
              N('You tell him. All of it. The priest. The threshold. The hawk on the shield. He listens without moving, and when you have finished he sits a long time looking at his one hand.'),
              AS('dane_settler', TOKI, 'He was always laughing, Hauk. Even as a boy. He laughed when Father beat him. I thought it was brave.', 'sad', NOR),
              AS('dane_settler', TOKI, 'Judge it how you like, jarl\u2019s son. I don\u2019t want any of that cup. I wouldn\u2019t drink out of it if I was dying of thirst.', 'sad', NOR)
            ] },
          { text: 'Keep it from him. It isn\u2019t his crime.',
            then: [
              T('It isn\u2019t his crime. It\u2019s his brother\u2019s. I know a little about carrying what other people did in the dark. I won\u2019t put this on him as well.')
            ] }
        ])
      ]),
      G('sq_hoard_inquiry')
    ],

    sq_hoard_judge: [
      CS([
        { bg: 'border_village', fx: 'dust', camera: 'zoomIn', fade: 'black', ambient: 'crowd', music: 'tension',
          caption: 'Evening. The whole of Wealdham, Saxon and Dane, standing in a ring in Toki\u2019s field round the broken pot. The low sun turning the silver red.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' },
          caption: 'In the middle of the ring, a jarl\u2019s son with a jarl\u2019s ring on a scarred Saxon hand. Two tongues in his mouth. One judgement.' },
        { closeup: { id: 'wynstan', mood: 'neutral' }, who: 'wynstan', mood: 'neutral', lang: 'english',
          text: '*(quietly)* Whatever you say, say it in both tongues, and say the same thing in each. That\u2019s all the law there is, in the end.' }
      ]),
      B('border_village', 'dust', 'zoomIn'),
      A('crowd'),
      M('tension'),
      IF({ flag: 'sq_hoard_layers' }, [
        T('A priest\u2019s cup at the bottom, Hauk\u2019s silver on top. Two claims in one pot.')
      ]),
      IF({ flag: 'sq_hoard_stones' }, [
        T('The stones were moved, but Toki didn\u2019t move them. Danish law says the field is his. Saxon memory says it was stolen.')
      ]),
      IF({ flag: 'sq_hoard_widow' }, [
        T('And Hauk bought this silver with a priest\u2019s life, on that church\u2019s threshold.')
      ]),
      IF({ all: [{ notFlag: 'sq_hoard_layers' }, { notFlag: 'sq_hoard_stones' }, { notFlag: 'sq_hoard_widow' }] }, [
        T('I\u2019ve barely looked at any of it. A pot of silver and two angry men. Well. Jarls judge on less every day.')
      ]),
      C('Speak, in both tongues. Sigtrygg will stand by whatever you say.', [
        { text: 'For the Dane: \u201cThe stones make the field Toki\u2019s. What is in his field is his.\u201d',
          effects: { army: 10, folk: -5, flag: 'sq_hoard_dane' },
          goto: 'sq_hoard_end_dane' },
        { text: 'For the village: \u201cThe silver was taken from Wealdham, and goes back to Wealdham. All of it.\u201d',
          effects: { folk: 15, army: -10, flag: 'sq_hoard_village' },
          goto: 'sq_hoard_end_village' },
        { text: 'Split it: \u201cThe church\u2019s plate to the church. Hauk\u2019s silver to Hauk\u2019s brother.\u201d',
          if: { flag: 'sq_hoard_layers' },
          effects: { folk: 5, army: 5, item: 'hoard_arm_ring', flag: 'sq_hoard_split' },
          goto: 'sq_hoard_end_split' },
        { text: 'Split it: \u201cHalf to the village, half to Toki. Nobody walks home empty.\u201d',
          if: { notFlag: 'sq_hoard_layers' },
          effects: { folk: 5, army: 5, item: 'hoard_arm_ring', flag: 'sq_hoard_split' },
          goto: 'sq_hoard_end_split' },
        { text: 'Keep it: \u201cBuried silver with no clear owner belongs to the jarl. I take it in his name.\u201d',
          hint: 'You will pocket it yourself',
          effects: { silver: HOARD_SILVER, folk: -10, kin: -5, flag: 'sq_hoard_kept' },
          goto: 'sq_hoard_end_keep' }
      ])
    ],

    sq_hoard_end_dane: [
      B('border_village', 'dust', 'drift'),
      A('crowd'),
      S('player', '*(in Norse, then in English)* The jarls set the stones. The stones are the law. The field is Toki\u2019s, and what the field holds is Toki\u2019s. That is the judgement of Sigtrygg, by my mouth.', 'neutral', NOR),
      N('The Danes by the ford roar and bang their spear-butts on the ground. Somebody claps Toki on the back so hard he staggers. Toki does not cheer. He looks at the pot, and then at the church, and then at the ground.'),
      AS('saxon_villager', WIGHEARD, 'So. That is the law of the Danes. The thief keeps the purse, if he holds it long enough.', 'angry', ENG),
      AS('saxon_villager', EADGIFU, '*(spitting on the earth by your boots)* You speak our tongue like one of us. You judge like one of them. I\u2019ll know which you are, now.', 'angry', ENG),
      IF({ flag: 'sq_hoard_widow' }, [
        N('That night, though, somebody leaves a bundle at the church door, wrapped in an old cloak: a dented chalice, a black paten, a little silver cross with one garnet missing. Nobody sees who. Toki\u2019s farm has a light burning very late.'),
        T('He gave it back anyway. Quietly. In the dark. I judged by the stones and he judged by something better. Maybe that\u2019s what law is for: so that men can be better than it.')
      ], [
        T('Danish law. Clean and simple. The stones say. I said what the stones say. Why do I feel as if I\u2019ve moved one?')
      ]),
      E(Object.assign({ flag: 'sq_hoard_done', xp: 25 }, hoardQuest('done', 'You judged the Wealdham hoard by Danish law: the boundary stones make the field Toki\u2019s, and the silver with it. The Danes of the border cheered. The Saxon village will remember.'))),
      G('sq_hoard_home')
    ],

    sq_hoard_end_village: [
      B('border_village', 'dust', 'drift'),
      A('crowd'),
      S('player', '*(in English, then in Norse)* The silver was taken out of Wealdham by force, and it goes back to Wealdham. All of it. The cup and plate to the church. The rest to the village, for the priest who was killed for it. That is the judgement of Sigtrygg, by my mouth.', 'neutral', ENG),
      CS([
        { bg: 'border_village', fx: 'dust', camera: 'zoomIn', sfx: 'cheer',
          caption: 'For a moment nobody in the Saxon knot moves. They have never in their lives heard a Dane give anything back. Then Wigheard falls on his knees in the mud, and the whole village goes up in a shout.' },
        { closeup: { id: 'dane_settler', mood: 'angry' }, who: 'dane_settler', mood: 'angry', lang: 'norse',
          text: 'You\u2019ve given a Dane\u2019s field-silver to Saxons. In the jarl\u2019s name. The jarl will hear of this, Saxon. Every jarl will hear of it.' }
      ]),
      B('border_village', 'dust', 'drift'),
      A('crowd'),
      AS('dane_settler', TOKI, '*(quietly, when the others have gone)* Five children. I told you. Five children and a dry cow. I hope the Saxons\u2019 God is grateful. Somebody should be.', 'sad', NOR),
      IF({ flag: 'sq_hoard_toki' }, [
        N('Wigheard comes across the strip of mud later, alone, to where Toki sits by his furrow. You do not hear what he says. But the next morning, Toki\u2019s seed-debt is struck off the reeve\u2019s tally-stick, and Wigheard\u2019s eldest son is helping him re-dig the ditch.'),
        T('I gave the silver to the village. The village gave the man his seed. That\u2019s two judgements. I only made one of them.')
      ]),
      AS('saxon_villager', EADGIFU, 'God sent a Dane to give us justice. Father Wighelm would have laughed till he cried. Come back, judge. There\u2019ll be bread for you in Wealdham as long as I live.', 'smile', ENG),
      E(Object.assign({ flag: 'sq_hoard_done', xp: 25 }, hoardQuest('done', 'You gave the whole Wealdham hoard back to the Saxon village, the church plate and the Danish silver alike, as blood-price for their murdered priest. Wealdham will remember. So will the Danes of the border.'))),
      G('sq_hoard_home')
    ],

    sq_hoard_end_split: [
      B('border_village', 'dust', 'drift'),
      A('crowd'),
      IF({ flag: 'sq_hoard_layers' }, [
        S('player', '*(in both tongues, sentence by sentence)* There are two hoards in this pot. One was buried by a priest of this village: his cup and plate and cross, with his name on them. They go back to his church. The other was buried by Hauk, Toki\u2019s brother: his name is on his ring. It goes to his brother.', 'neutral', ENG),
        S('player', 'The field stays Toki\u2019s, as the stones say. But the cup was never his, and it never will be. That is the judgement of Sigtrygg, by my mouth.', 'neutral', NOR)
      ], [
        S('player', '*(in both tongues, sentence by sentence)* Half the silver to Wealdham. Half to Toki. The field stays as the stones say. Nobody walks home empty, and nobody walks home with everything. That is the judgement of Sigtrygg, by my mouth.', 'neutral', ENG)
      ]),
      N('A long silence in the ring. Then a grumble from the Danes, and a grumble from the Saxons, at almost exactly the same pitch. Wynstan, at your elbow, lets out a breath he seems to have been holding since noon.'),
      S('wynstan', 'Both sides unhappy. Do you know, I think that\u2019s the best judgement I\u2019ve ever seen. Solomon would have cut the pot in half and been done with it.', 'smile', ENG),
      N('When the silver has been parted out on Toki\u2019s cloak, coin by coin and ring by ring, under the eyes of both sides, Wigheard and Toki come to you together. It is the first time all day they have stood within arm\u2019s length of each other.'),
      AS('saxon_villager', WIGHEARD, 'A judge must have his fee, my lord. It is the custom, in Saxon law. We have agreed it between us.', 'neutral', ENG),
      AS('dane_settler', TOKI, 'Danish law too. It\u2019s the one thing we agree on. Take it.', 'neutral', NOR),
      N('Toki holds out, in his one hand, a heavy twisted arm-ring out of the hoard. Hauk\u2019s, or someone\u2019s. Wigheard has his hand on it too.'),
      CS([
        { closeup: { id: 'ulfr', mood: 'smile' }, sfx: 'chain',
          caption: 'A Saxon hand and a Danish hand, on one ring. They hold it out together. Ulfr takes it from both.' }
      ]),
      T('A Saxon and a Dane, holding one ring between them. If I could carve anything on a stone, it might be that.'),
      E(Object.assign({ flag: 'sq_hoard_done', xp: 30 }, hoardQuest('done', 'You split the Wealdham hoard: the church\u2019s plate to the church, the rest to the Danish settler Toki. Both sides grumbled. Both sides gave you a judge\u2019s fee together: a silver arm-ring from the hoard.'))),
      G('sq_hoard_home')
    ],

    sq_hoard_end_keep: [
      B('border_village', 'dust', 'drift'),
      A('crowd'),
      S('player', '*(in both tongues)* No clear owner. Old silver, buried in disputed ground. By the law of the jarls, what has no owner belongs to the jarl. I take it in Sigtrygg\u2019s name.', 'neutral', NOR),
      N('Silence. Both sides, for once, entirely of one mind. Toki stares at you. Wigheard stares at you. Old Eadgifu turns her back on you and walks into her church and shuts the door.'),
      AS('dane_settler', DANE_CROWD, 'In the *jarl\u2019s* name. Hah. I\u2019ll wager the jarl never sees a penny of it.', 'angry', NOR),
      AS('saxon_villager', SAXON_CROWD, 'Heathen. *Thief.* He\u2019s no different. None of them are any different.', 'angry', ENG),
      N('You load the pot on your saddle and ride out of Wealdham with Wynstan on his mule behind you. Nobody throws anything. That is somehow worse.'),
      S('wynstan', 'I want to be very clear, before God, that I was against this.', 'angry', ENG),
      S('player', 'You\u2019re a thrall. Or near enough. Nobody asked you.', 'angry', ENG),
      S('wynstan', 'God did. He asks everyone. Most people don\u2019t answer either.', 'angry', ENG),
      E({ trust: { wynstan: -1 } }),
      CS([
        { bg: 'steading_spring', fx: 'none', camera: 'zoomIn', fade: 'black', ambient: 'fire', music: 'sorrow',
          caption: 'Two days later. Sigtrygg\u2019s hall. Ulfr lays the wolf-ring on the table in front of the high seat, and a purse beside it. A small purse.' },
        { closeup: { id: 'sigtrygg', mood: 'angry' }, who: 'sigtrygg', mood: 'angry', lang: 'norse',
          text: 'The steward\u2019s boy rode in from Wealdham yesterday. I know what you said. I know how much was in that pot. I can count, boy. I can count better than you think.' }
      ]),
      B('steading_spring', 'none', 'zoomIn'),
      A('fire'),
      S('sigtrygg', 'I gave you my ring. My *ring*. I said speak with my voice. And my voice said \u201cmine,\u201d in front of Saxons and Danes both, and stuffed its own purse.', 'angry', NOR),
      S('sigtrygg', 'A judge who takes the thing judged is a thief with a chair. I\u2019ve hanged men for less. I\u2019ve hanged *Danes* for less.', 'angry', NOR),
      C('Sigtrygg is waiting.', [
        { text: '\u201cThey were all lying. Nobody deserved it.\u201d',
          effects: { bond: { sigtrygg: -1 } },
          then: [
            S('sigtrygg', 'Then you give it to the one who lies least. That\u2019s judging. Anyone can say \u201cnobody\u201d. A dog says \u201cnobody\u201d when it steals a joint off the table.', 'angry', NOR)
          ] },
        { text: '\u201cYou\u2019re right. I was greedy.\u201d',
          then: [
            N('Sigtrygg looks at you for a long moment. Some of the anger goes out of his shoulders. Not all of it.'),
            S('sigtrygg', 'Greedy I understand. Greedy I was, at your age. At my age too. But I never did it wearing someone else\u2019s ring.', 'neutral', NOR)
          ] }
      ]),
      N('He picks up the wolf-ring and puts it back on his thumb, and does not look at the purse at all.'),
      S('sigtrygg', 'Keep your silver. You\u2019ll need it. Nobody in Wealdham will sell you so much as an egg, now, and nobody on that border will ask you to judge anything again.', 'neutral', NOR),
      T('Forty pieces of silver. More than I\u2019ve ever held. It weighs more than the pot did.'),
      E(Object.assign({ flag: 'sq_hoard_done', bond: { sigtrygg: -1 } }, hoardQuest('done', 'You judged the Wealdham hoard ownerless and took it \u201cin the jarl\u2019s name\u201d, into your own purse. Both the Saxons and the Danes of the border saw it. So did Sigtrygg: \u201cA judge who takes the thing judged is a thief with a chair.\u201d'))),
      G(HUB)
    ],

    sq_hoard_home: [
      CS([
        { bg: 'steading_spring', fx: 'none', camera: 'zoomIn', fade: 'black', ambient: 'fire', music: 'title',
          caption: 'Two days later. Sigtrygg\u2019s hall. Ulfr lays the wolf-ring on the table in front of the high seat.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' }, who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'Well? Did you judge?' }
      ]),
      B('steading_spring', 'none', 'zoomIn'),
      A('fire'),
      S('player', 'I judged.', 'neutral', NOR),
      IF({ flag: 'sq_hoard_dane' }, [
        S('sigtrygg', 'For the Dane, the steward\u2019s boy says. By the stones. Good law. Easy law. The Danes on the border will drink to my name this summer.', 'neutral', NOR),
        S('sigtrygg', 'And the Saxons will plough a little slower for me. Well. A jarl can\u2019t be loved by everybody. I\u2019ve never managed it. You won\u2019t either.', 'neutral', NOR)
      ]),
      IF({ flag: 'sq_hoard_village' }, [
        S('sigtrygg', 'All of it to the Saxons. In my name. Half the Danes on that border think I\u2019ve gone soft in the head, and the other half think you have.', 'angry', NOR),
        S('sigtrygg', '...And the Saxons of Wealdham sent me a cheese. A whole cheese, with my wolf pressed on the rind. Nobody\u2019s ever sent me a cheese.', 'smile', NOR),
        T('He\u2019s angry. And he\u2019s proud. He\u2019s trying very hard to be only the first one.')
      ]),
      IF({ flag: 'sq_hoard_split' }, [
        S('sigtrygg', 'Halves. Everybody unhappy. Ha! That\u2019s judging. That\u2019s *real* judging. Kings do that, and they\u2019re called wise for it.', 'smile', NOR),
        N('He sees the arm-ring on your arm, and grins.'),
        S('sigtrygg', 'And a fee from both sides. A judge\u2019s fee freely given is worth ten times one taken. Wear it to the Thing. Let them ask where you got it.', 'smile', NOR),
        E({ bond: { sigtrygg: 1 } })
      ]),
      N('He holds out his hand for the wolf-ring. When you put it in his palm, he closes his fingers over yours for a moment, ring and all.'),
      S('sigtrygg', 'One day you\u2019ll have to judge things with your own ring. Not mine. Remember how heavy it was.', 'neutral', NOR),
      T('Two days in the mud of Wealdham, speaking with a Dane\u2019s voice to Saxons and a Saxon\u2019s voice to Danes. I thought it would make me feel like both. It made me feel like the mud between them.'),
      G(HUB)
    ]
  });
})();
