/* The Wolf of Two Bloods: ACT I HUBS
 * hub_winter  (after Chapter 1, Yule 882)  ->  continue 'ch2_start'
 * hub_spring  (after Chapter 3, spring 883) ->  continue 'ch4_start'
 * Each hub is its own scene whose only node is the hub node, so '@hub' returns to it.
 * The optional "talk" scenes are once-only conversations that set their own done flag and
 * return with goto '@hub'. Side quests live in sidequests_act1.js (scenes sq_*).
 * Content only: this file registers scenes, nothing else runs at load.
 *
 * New flags used here (all prefixed hub_):
 *   hub_w_eydis_done, hub_w_sigtrygg_done, hub_w_thorvald_done, hub_w_walk_done   winter talks
 *   hub_s_wynstan_done, hub_s_cenwulf_done, hub_s_pen_done, hub_s_eydis_done      spring talks
 *   hub_w_ice_won, hub_w_ice_lost, hub_w_ice_watched       the stone-skimming on the ice
 *   hub_w_remembered_dog, hub_w_remembered_nothing, hub_w_remembered_ragnhild    what you remember
 *   hub_w_saga_corrected, hub_w_saga_kept                  Sigtrygg's saga of Arnor Foster-Son
 *   hub_w_asked_finding                                    asked Sigtrygg about the night he found you
 *   hub_w_norns_change, hub_w_norns_christ, hub_w_norns_runes   Thorvald on fate
 *   hub_w_taught_kolbeinn, hub_w_kolfaxi_apple             the dusk walk
 *   hub_s_wrote_aldric, hub_s_wrote_ulfr, hub_s_wrote_both  the name Wynstan wrote for you
 *   hub_s_books_remembered, hub_s_books_war, hub_s_books_sorry   Wynstan's anger (monastery burned)
 *   hub_s_promised_collar                                  promised to strike off Wynstan's collar
 *   hub_s_message_aldric, hub_s_message_wolf, hub_s_message_none   reply to Cenwulf's token
 *   hub_s_pen_mark                                         found Cenwulf's mark in the empty pen
 *   hub_s_war_beside, hub_s_war_doubt, hub_s_war_peace     what you told Eydis about the war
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
  var DUDDA = 'Dudda the Tinker';
  var HUB = '@hub';

  Game.registerScenes({

    /* =================================================================== WINTER HUB */
    hub_winter: [
      { t: 'hub', id: 'hub_winter', title: 'Winter at the Steading',
        bg: 'steading_winter', fx: 'snow',
        text: 'Deep winter, Yule 882. The river is iron from bank to bank, the longships sleep under their turf, and the thralls light the lamps at noon. Soon Thorvald climbs to the grove for the midwinter blot; when the ice breaks, the *Sea-Wolf* sails for St. Cuthred\u2019s. Until then, the steading is yours to walk, {player}.',
        options: [
          { text: 'Walk down to the frozen shore, where Eydis is skimming stones across the ice',
            desc: 'The ice sings when a stone runs over it. She has been out there an hour.',
            scene: 'hub_w_eydis', done: 'hub_w_eydis_done', tag: 'Talk' },
          { text: 'Sit with Sigtrygg by the long-fire',
            desc: 'He is whittling something, and he is in a talking mood. That does not happen often.',
            scene: 'hub_w_sigtrygg', done: 'hub_w_sigtrygg_done', tag: 'Talk' },
          { text: 'Climb to the edge of the grove, where Thorvald the Godi feeds the ravens',
            desc: 'The old priest says the Norns spin loudest at midwinter.',
            scene: 'hub_w_thorvald', done: 'hub_w_thorvald_done', tag: 'Talk' },
          { text: 'Walk the steading at dusk',
            desc: 'The byre, the stable, the smithy, the thralls at the quern. Home, or the nearest thing to it.',
            scene: 'hub_w_walk', done: 'hub_w_walk_done', tag: 'Talk' },
          { text: 'The Thrall\u2019s Bargain: find Gytha. She asked a Saxon for help.',
            desc: 'At the Yule feast she asked you for help, for two others. She keeps looking for you from the byre door.',
            if: { any: [{ flag: 'ch1_defended_gytha' }, { flag: 'ch1_spoke_english_gytha' }] },
            scene: 'sq_thrall_start', done: 'sq_thrall_done', tag: 'Side quest' },
          { text: 'The Thrall\u2019s Bargain: the Saxon thrall woman who watches you from the byre',
            desc: 'Gytha, the thrall who came with the autumn tribute. She looks at you as if she is gathering courage.',
            if: { all: [{ notFlag: 'ch1_defended_gytha' }, { notFlag: 'ch1_spoke_english_gytha' }] },
            scene: 'sq_thrall_start', done: 'sq_thrall_done', tag: 'Side quest' },
          { text: 'Odin\u2019s Due: answer Thorvald\u2019s summons to the midwinter blot',
            desc: 'The god has given the steading a good year. Thorvald says he will want his due, and that Sigtrygg\u2019s son must give it.',
            scene: 'sq_odin_start', done: 'sq_odin_done', tag: 'Side quest' },
          { text: 'Bjarki\u2019s Blood-Feud: something has been left at your door',
            desc: 'Bjarki\u2019s three brothers stood by his pyre all night. They have not gone home.',
            if: { flag: 'bjarki_dead' },
            scene: 'sq_feud_start', done: 'sq_feud_done', tag: 'Side quest' },
          { text: 'The Boar of Hagwood: hunt the beast with Eydis',
            desc: 'A boar as big as a pony has killed two men in Hagwood. The farmers there have put up silver. Eydis wants that silver for her mother\u2019s stone.',
            scene: 'sq_boar_start', done: 'sq_boar_done', tag: 'Side quest' }
        ],
        continue: { text: 'Sail with the raiders (Chapter 2)', scene: 'ch2_start', confirm: true } }
    ],

    /* =================================================================== SPRING HUB */
    hub_spring: [
      { t: 'hub', id: 'hub_spring', title: 'Spring at the Steading',
        bg: 'steading_spring',
        text: 'Spring 883. The river runs high with snowmelt and lambs bawl in the home-field. The war-arrow is going round the Danelaw: at midsummer the jarls meet at Jorvik for the Spear-Thing, to decide whether this is the year they take Wessex. An old man\u2019s voice says *Aldric* in your sleep. Set your house in order.',
        options: [
          { text: 'Find Brother Wynstan on the upturned boat by the shore',
            desc: 'He has made himself a wax tablet out of a bread-board and a stolen candle-end.',
            if: { notFlag: 'monastery_burned' },
            scene: 'hub_s_wynstan', done: 'hub_s_wynstan_done', tag: 'Talk' },
          { text: 'Find Brother Wynstan. He has not spoken to anyone in three days.',
            desc: 'He sits on the upturned boat by the shore, looking north, towards the smoke that is not there any more.',
            if: { flag: 'monastery_burned' },
            scene: 'hub_s_wynstan', done: 'hub_s_wynstan_done', tag: 'Talk' },
          { text: 'A tinker at the gate is asking for \u201cthe Dane with the white hand\u201d',
            desc: 'He has a mule, a pack of pots, and a message he will give to nobody else.',
            if: { any: [{ flag: 'cenwulf_freed' }, { flag: 'cenwulf_bought' }] },
            scene: 'hub_s_cenwulf', done: 'hub_s_cenwulf_done', tag: 'Talk' },
          { text: 'Walk down to the empty slave pen',
            desc: 'The Frisian ship is long gone. Somebody has raked out the old straw. Nobody else goes near it.',
            if: { flag: 'cenwulf_sold' },
            scene: 'hub_s_pen', done: 'hub_s_pen_done', tag: 'Talk' },
          { text: 'Talk with Eydis about the war that is coming',
            desc: 'She is in the boat-shed with a whetstone, singing to her axe.',
            scene: 'hub_s_eydis', done: 'hub_s_eydis_done', tag: 'Talk' },
          { text: 'The Thrall\u2019s Bargain: Gytha is waiting by the well',
            desc: 'The Saxon thrall woman who came with the autumn tribute. She has asked you for help, for two others.',
            scene: 'sq_thrall_start', done: 'sq_thrall_done', tag: 'Side quest' },
          { text: 'Bjarki\u2019s Blood-Feud: the brothers have come back from Jorvik',
            desc: 'Three men with Bjarki\u2019s jaw and Bjarki\u2019s shaved temples. They have waited out the winter. They are done waiting.',
            if: { flag: 'bjarki_dead' },
            scene: 'sq_feud_start', done: 'sq_feud_done', tag: 'Side quest' },
          { text: 'The Boar of Hagwood: the beast is still loose, and Eydis is still short of silver',
            desc: 'The last snow lies in the deep hollows of Hagwood. So does the boar.',
            scene: 'sq_boar_start', done: 'sq_boar_done', tag: 'Side quest' },
          { text: 'Haldwick\u2019s Shadow: go north, and look at the hall where you were born',
            desc: 'Three days\u2019 sail up the coast. A fist of black rock above the sea. Your uncle\u2019s banner on your father\u2019s roof.',
            if: { flag: 'met_cenwulf' },
            scene: 'sq_cliffs_start', done: 'sq_cliffs_done', tag: 'Side quest' },
          { text: 'The Silver Hoard: judge a quarrel on the border of Sigtrygg\u2019s lands',
            desc: 'A Danish settler\u2019s plough has turned up a hoard of silver. A Saxon village says it is theirs. Sigtrygg wants his son to judge.',
            scene: 'sq_hoard_start', done: 'sq_hoard_done', tag: 'Side quest' }
        ],
        continue: { text: 'Answer the call to the Spear-Thing (Chapter 4)', scene: 'ch4_start', confirm: true } }
    ],

    /* =================================================================== WINTER TALK: EYDIS ON THE ICE */
    hub_w_eydis: [
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'panLeft', fade: 'in', ambient: 'wind', music: 'title',
          caption: 'Below the steading the river has frozen wide and grey, from the boat-shed to the reeds on the far bank.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'drift', sfx: 'footstep',
          caption: 'A lone figure stands at the edge of the ice in a red cloak, a pile of flat stones at her feet.' },
        { closeup: { id: 'eydis', mood: 'neutral' },
          caption: 'Eydis Sigtryggsdottir throws side-arm, low and hard. The stone hits the ice and runs.' },
        { bg: 'steading_winter', fx: 'snow', camera: 'zoomOut', sfx: 'arrow',
          caption: 'It does not skip. It *sings*: a high, whooping, whistling note, like a bird that has never existed, chirping away across the river until it is out of sight.' },
        { closeup: { id: 'eydis', mood: 'smile' }, who: 'eydis', mood: 'smile', lang: 'norse',
          text: 'Did you hear it? Did you hear that one? That one went all the way to Mercia.' }
      ]),
      B('steading_winter', 'snow', 'drift'),
      A('wind'),
      E({ flag: 'hub_w_eydis_done', codex: 'eydis' }),
      S('player', 'It went as far as the reeds.', 'smile', NOR),
      S('eydis', 'In spirit it went to Mercia. Don\u2019t be small about it.', 'smile', NOR),
      N('Her cheeks are red with cold and her braids are white with frost at the ends. She hands you a stone without asking whether you want one. It is a good stone: flat, cold, the size of your palm.'),
      S('eydis', 'Mother used to bring me down here when I was little. She said the singing was the drowned. All the sailors under the ice, whistling for their wives to come and fetch them.', 'neutral', NOR),
      S('eydis', 'I believed her until I was eleven. Then I worked out it was just the ice. I was *furious*. I\u2019d been feeling sorry for the drowned for years.', 'smile', NOR),
      IF({ flag: 'bjarki_dead' }, [
        S('eydis', 'They\u2019re still there, you know. Bjarki\u2019s brothers. They took his ashes back to Jorvik, and then two of them came back and took a room at Orm\u2019s brother\u2019s farm across the river. Across the *ice*. You can see the smoke.', 'neutral', NOR),
        N('She nods at a thin grey thread of smoke beyond the reeds. You had not noticed it. You notice it now.'),
        S('eydis', 'Father says it\u2019s nothing. Father says that about everything that worries him.', 'neutral', NOR)
      ]),
      IF({ flag: 'bjarki_spared' }, [
        S('eydis', 'Asgeir heard that Bjarki can lift his arm to his shoulder now. He\u2019s been telling everyone in Jorvik that he slipped on the frost. On the *cloak*. As if the cloak was icy.', 'smile', NOR),
        S('eydis', 'I hope he lives to be a hundred and has to tell that lie every single day.', 'smile', NOR)
      ]),
      IF({ flag: 'yielded_to_bjarki' }, [
        S('eydis', 'I\u2019m still angry with you, by the way. About the cloak. I\u2019ve decided I\u2019m going to be angry until the spring thaw, and then I\u2019ll think about it again.', 'angry', NOR),
        S('player', 'That\u2019s very precise.', 'neutral', NOR),
        S('eydis', 'I\u2019m a precise woman. Throw your stone.', 'neutral', NOR)
      ], [
        IF({ flag: 'lost_to_bjarki' }, [
          S('eydis', 'How\u2019s the arm? Can you throw? If you can\u2019t throw, I win by default, and I\u2019ll tell everyone it was a real contest.', 'smile', NOR)
        ])
      ]),
      S('eydis', 'Three stones each. Longest song wins. Loser carries the winner\u2019s shield on the march to the ships in spring.', 'smile', NOR),
      C('The stone is cold in your scarred hand. Eydis is already crouching for her throw.', [
        { text: 'Throw your best. Low, hard, side-arm, the way she taught you.',
          effects: { flag: 'hub_w_ice_won' },
          then: [
            X('arrow'),
            N('Your first stone sings and dies. Your second goes wide and clatters on a snag of reed. Your third is perfect: it hits the ice flat and runs and runs, whooping like a drunk owl, past her best and on into the grey.'),
            S('eydis', 'No. No, no, no. That was a gust. There was a gust. Did you feel a gust?', 'angry', NOR),
            S('player', 'There was no gust.', 'smile', NOR),
            S('eydis', 'There\u2019s always a gust when you win.', 'angry', NOR),
            N('She glares at you for a long moment, and then she starts laughing, and cannot stop, and has to sit down on the frozen shingle.'),
            S('eydis', 'Fine. Fine. I\u2019ll carry your stupid shield. I\u2019ll carry it so *proudly* that everyone will think it\u2019s mine.', 'smile', NOR)
          ] },
        { text: 'Throw badly. Just badly enough that she won\u2019t notice.',
          effects: { flag: 'hub_w_ice_lost' },
          then: [
            X('arrow'),
            N('Your stones go where you send them: short, clumsy, sinking into the snow at the ice\u2019s edge. Her third sings all the way to the reeds and further.'),
            IF({ flag: 'ch1_let_eydis_win' }, [
              S('eydis', 'You did it again.', 'angry', NOR),
              S('player', 'Did what?', 'neutral', NOR),
              S('eydis', 'At Yule, at the knives. And now this. You think I can\u2019t tell? I\u2019ve watched you throw since you were nine. You *aimed* that into the snow.', 'angry', NOR),
              S('eydis', 'Stop giving me things, Ulfr. I\u2019ll win on my own or not at all.', 'angry', NOR)
            ], [
              S('eydis', 'Ha! Ha! Shield-bearer! You\u2019re my shield-bearer!', 'smile', NOR),
              N('She punches the air. Then she looks at you sidelong, at your perfectly steady hands, and her grin goes a little thinner.'),
              S('eydis', '...You\u2019re not that bad. You\u2019re never that bad.', 'neutral', NOR),
              S('player', 'Cold fingers.', 'neutral', NOR),
              S('eydis', 'Hm.', 'neutral', NOR)
            ])
          ] },
        { text: 'Don\u2019t throw. Sit on the shingle and watch her.',
          effects: { flag: 'hub_w_ice_watched', bond: { eydis: 1 } },
          then: [
            N('You sit down on the frozen shingle with your arms round your knees and watch her throw. She does not ask why. She throws all six stones herself, and every one of them sings.'),
            N('When the last of them has whooped away into the grey, she sits down beside you, close, and puts her cold hands inside your mantle without asking, the way she did when you were children.'),
            S('eydis', 'You\u2019re warm. Saxons are always warm. It\u2019s the porridge.', 'smile', NOR)
          ] }
      ]),
      N('The light is going. Out on the river the ice ticks and groans as the cold tightens it. Somewhere up at the steading, someone is splitting wood.'),
      S('eydis', 'Can I ask you something? You won\u2019t laugh?', 'neutral', NOR),
      S('player', 'I might laugh.', 'smile', NOR),
      S('eydis', 'Do you remember anything? From before. Before Father brought you home. You never talk about it, and I never asked, because Mother said not to. But Mother\u2019s not here.', 'neutral', NOR),
      C('Eydis is looking at your hand. At the white scar across the palm.', [
        { text: '\u201cA dog. A big white dog, asleep across a door.\u201d',
          effects: { name: 1, bond: { eydis: 1 }, flag: 'hub_w_remembered_dog' },
          then: [
            S('player', 'A white dog. Huge. She slept across my sister\u2019s door every night, and she stole a whole fish off a bishop\u2019s plate once, and everybody cheered.', 'neutral', NOR),
            N('You hear yourself say *my sister* and stop. Eydis hears it too. She does not say anything about it.'),
            S('eydis', 'What was her name? The dog.', 'neutral', NOR),
            S('player', 'Hwita. It means white. Saxons aren\u2019t very imaginative about dogs.', 'smile', NOR),
            S('eydis', 'Hwita. Good name. Better than Father\u2019s dogs. He calls them all \u201cyou\u201d.', 'smile', NOR),
            T('Hwita. I haven\u2019t said her name aloud in fifteen years. I said it in Norse, to a Danish girl, on a Danish river, and it still sounded like home.')
          ] },
        { text: '\u201cNothing worth remembering.\u201d',
          effects: { name: -1, flag: 'hub_w_remembered_nothing' },
          then: [
            S('player', 'Smoke. Shouting. Nothing worth remembering. My life started on Father\u2019s ship.', 'neutral', NOR),
            N('Eydis looks at you for a long moment. She has known you since you were both eight, and she knows when you are closing a door.'),
            S('eydis', 'All right. Then it started on Father\u2019s ship. With you biting him.', 'smile', NOR),
            S('eydis', 'But if it ever starts earlier, you can tell me. I won\u2019t tell anyone. Not even Father.', 'neutral', NOR),
            T('Nothing worth remembering. I say it so often that some days I almost believe it.')
          ] },
        { text: '\u201cYour mother, slapping my ears for speaking English in her kitchen.\u201d',
          effects: { kin: 2, bond: { eydis: 1 }, flag: 'hub_w_remembered_ragnhild' },
          then: [
            S('player', 'Ragnhild, slapping my ears every time I spoke English in her kitchen. And then slipping me honey on bread when Father wasn\u2019t looking.', 'smile', NOR),
            S('eydis', 'She did *what?* She never gave *me* honey on bread!', 'shock', NOR),
            S('player', 'You never got your ears slapped.', 'smile', NOR),
            S('eydis', 'I got my ears slapped every day of my life! I just didn\u2019t get the *honey!*', 'angry', NOR),
            N('She is laughing, though. And then she is not laughing, and she wipes her eyes with the back of her mitten, quickly, as if it were the wind.'),
            S('eydis', 'She liked you, you know. She said you were the only one in the house with any sense. She meant it as an insult to Father.', 'sad', NOR),
            T('That\u2019s the first thing I remember of being Ulfr. Ragnhild\u2019s hand on my ear, and then the honey. Danish anger, Danish kindness, all in one hand.')
          ] }
      ]),
      S('eydis', 'Whatever you remember, you\u2019re ours. Father said so before the whole hall at Yule. *My son.* That makes it law. Thorvald would tell you so.', 'neutral', NOR),
      IF({ flag: 'sq_boar_done' }, [
        S('eydis', 'And you went into Hagwood with me after a boar the size of a cow. No brother of mine was ever more mine than that.', 'smile', NOR)
      ], [
        S('eydis', 'Speaking of which. There\u2019s a boar in Hagwood. A real one, a monster. It\u2019s killed two farmers this winter, and the Hagwood folk have put up silver for its head.', 'neutral', NOR),
        S('eydis', 'Enough silver for a rune-stone. For Mother. I want it, Ulfr. I want it more than I\u2019ve wanted anything in a long time. Come with me, when you\u2019re ready. Not today. Today my feet are frozen.', 'neutral', NOR)
      ]),
      N('She gets up, dusts the snow off her backside, and picks up one last stone that you did not see her keep back. She weighs it in her hand. She throws.'),
      X('arrow'),
      N('It sings all the way across the river. All the way to the reeds, and past them, and on into the falling dark, whistling for somebody to come and fetch it home.'),
      T('Two peoples on one river, and a sound that belongs to neither of them. I like it out here. On the ice, nobody asks which bank you came from.'),
      E({ bond: { eydis: 1 }, xp: 5 }),
      G(HUB)
    ],

    /* =================================================================== WINTER TALK: SIGTRYGG'S SAGA */
    hub_w_sigtrygg: [
      CS([
        { bg: 'sigtrygg_hall_yule', fx: 'embers', camera: 'drift', fade: 'in', ambient: 'fire', music: 'sorrow',
          caption: 'Night in the long hall. The Yule boughs are brown now and the feast-tables are back against the walls.' },
        { bg: 'sigtrygg_hall_yule', fx: 'embers', camera: 'zoomIn',
          caption: 'Sigtrygg sits on his low stool by the long-fire with a knife in one hand and a block of birch in the other. Curls of white wood gather on his knees.' },
        { closeup: { id: 'sigtrygg', mood: 'smile' }, who: 'sigtrygg', mood: 'smile', lang: 'norse',
          text: 'Sit, if you\u2019re staying. Pass me that cup. No, the other one. That one\u2019s Asgeir\u2019s; he spits in it.' }
      ]),
      B('sigtrygg_hall_yule', 'embers', 'drift'),
      A('fire'),
      E({ flag: 'hub_w_sigtrygg_done', codex: 'sigtrygg' }),
      N('You sit on the floor with your back against the bench, the way you always have. The thing in his hands is turning into a horse: four stubby legs, a curved neck, a mane cut in neat little notches.'),
      S('player', 'For Kolbeinn?', 'neutral', NOR),
      S('sigtrygg', 'For Asgeir\u2019s great-granddaughter. She\u2019s two. She asked for a horse. I said a real one would eat her. She said she\u2019d eat it first. I liked her.', 'smile', NOR),
      S('sigtrygg', 'I made one for you, the first winter. Do you remember? You threw it in the fire.', 'smile', NOR),
      S('player', 'I don\u2019t remember that.', 'neutral', NOR),
      S('sigtrygg', 'You threw it in the fire and stood there watching it burn, with your little jaw stuck out, daring me to beat you. I made you another. You threw that one in too. The third one, you kept.', 'smile', NOR),
      S('sigtrygg', 'You slept with it under your chin until you were ten. Don\u2019t tell Eydis I told you.', 'smile', NOR),
      T('Three horses. I don\u2019t remember the first two. I remember the third. It\u2019s in my sea-chest, under the spare shirts. I never told him I kept it.'),
      C('Sigtrygg blows the dust out of the horse\u2019s mane.', [
        { text: '\u201cTell me a story. A proper one. Like when I was small.\u201d',
          then: [
            S('sigtrygg', 'A story. Ha. You want old Sigtrygg to do the skald\u2019s work, and with no mead in him.', 'smile', NOR),
            N('But he is pleased. You can tell by the way he settles on the stool, the way he lays down the knife, the way his voice drops into the deep slow rhythm the old men use for sagas.')
          ] },
        { text: '\u201cTell me about the old days. Before Jorvik.\u201d',
          then: [
            S('sigtrygg', 'Before Jorvik. Before Eydis. Before this grey. I had a red beard once, you know. Red as a fox. Women threw flowers.', 'smile', NOR),
            S('player', 'Women threw flowers.', 'neutral', NOR),
            S('sigtrygg', 'They threw *something*. It may have been turnips. I\u2019ll tell you a story instead. Stories are truer than old men\u2019s memories.', 'smile', NOR)
          ] }
      ]),
      CS([
        { bg: 'longship_sea_night', fx: 'fog', camera: 'drift', fade: 'black', ambient: 'sea', music: 'sorrow',
          who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'There was a jarl in Hordaland called Thorgeir Gold-Beard: a hard man in war, an open hand at home.' },
        { bg: 'burning_farmstead', fx: 'embers', camera: 'zoomIn', sfx: 'fire_whoosh',
          who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'He made war on his neighbour, Vemund of the Fjords, over whale-rights that nobody now remembers, and he burned Vemund in his hall.' },
        { bg: 'haldwick_hall_burning', fx: 'smoke', camera: 'panRight',
          who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'In the ashes Thorgeir found Vemund\u2019s son, a boy of six winters, hiding in the meat-pit with a ladle in his fist.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral', detail: 'eyes' }, who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'His men said: kill him. A boy grows. A boy remembers. And Thorgeir said: then he will remember that I fed him.' },
        { bg: 'training_yard', fx: 'dust', camera: 'drift',
          who: 'sigtrygg', mood: 'smile', lang: 'norse',
          text: 'He named the boy Arnor. He taught him the sword and the steering-oar. He gave him a ship at fifteen. And Arnor loved him above all men living.' },
        { bg: 'sigtrygg_hall_yule', fx: 'embers', camera: 'zoomIn',
          who: 'sigtrygg', mood: 'neutral', lang: 'norse',
          text: 'When Arnor was grown, an old thrall told him who had burned his father\u2019s hall. And at Yule, Arnor came to Thorgeir\u2019s high seat with his sword in his hand.' },
        { closeup: { id: 'sigtrygg', mood: 'sad' }, who: 'sigtrygg', mood: 'sad', lang: 'norse',
          text: 'And Thorgeir said: I knew this day would come. Do what you must.' },
        { closeup: { id: 'sigtrygg', mood: 'smile' }, who: 'sigtrygg', mood: 'smile', lang: 'norse', fade: 'in',
          text: 'And Arnor threw the sword into the long-fire, and they drank together. And when Thorgeir died old in his bed, it was Arnor who carried his bier.' }
      ]),
      B('sigtrygg_hall_yule', 'embers', 'drift'),
      A('fire'),
      N('He picks up the knife again. He picks up the wooden horse. He starts work on its tail, very carefully, as if the tail were the most important thing in the hall.'),
      T('That\u2019s not how it ends. I\u2019ve heard Hallbjorn sing it a dozen times. Arnor barred the doors of Thorgeir\u2019s hall at Yule, and burned him in it, the way Thorgeir burned his father. Hallbjorn always sings the burning slow, so the drunks can join in.'),
      C('The knife whispers on the birch.', [
        { text: '\u201cThat\u2019s not how Hallbjorn tells it.\u201d',
          effects: { bond: { sigtrygg: 1 }, flag: 'hub_w_saga_corrected' },
          then: [
            N('The knife stops.'),
            S('sigtrygg', 'No. Hallbjorn burns the hall.', 'neutral', NOR),
            S('player', 'Arnor bars the doors. Thorgeir burns. Arnor sits in the high seat after.', 'neutral', NOR),
            S('sigtrygg', 'Hallbjorn is a skald. Skalds like fires. They rhyme well.', 'neutral', NOR),
            S('sigtrygg', 'I\u2019m an old man, and I\u2019ve seen enough halls burn. I like my ending better.', 'sad', NOR),
            N('He does not look at you while he says it. He looks at the fire, as if there were a sword in it.'),
            T('He told it that way on purpose. I don\u2019t know if he was telling it to me, or to himself.')
          ] },
        { text: '\u201cA good ending.\u201d',
          effects: { bond: { sigtrygg: 1 }, flag: 'hub_w_saga_kept' },
          then: [
            S('player', 'A good ending. The best one.', 'smile', NOR),
            N('Something in his shoulders lets go. You did not know it was clenched until it was not.'),
            S('sigtrygg', 'Ha. It\u2019s the only one worth telling. The other kind, the skalds can keep.', 'smile', NOR),
            T('I know the other kind. Every Dane knows the other kind. He knows I know. We\u2019re both pretending, and I don\u2019t know why.')
          ] },
        { text: '\u201cWhy that story?\u201d',
          effects: { name: 1 },
          then: [
            S('sigtrygg', 'Why that one? Ha. Because it\u2019s about a jarl and a ship and a sword. What other kind is there?', 'smile', NOR),
            S('player', 'It\u2019s about a man who raised his enemy\u2019s son.', 'neutral', NOR),
            N('He goes on carving. The knife does not slow at all. That is how you know he heard.'),
            S('sigtrygg', 'It\u2019s about a man who threw a sword in a fire. That\u2019s the part I like.', 'neutral', NOR),
            T('Every saga in the North has a foster-son in it. I\u2019ve never noticed that before. Why have I never noticed that before?')
          ] }
      ]),
      C('Sigtrygg is in a talking mood still. You could ask him one more thing.', [
        { text: '\u201cTell me about the night you found me.\u201d',
          effects: { flag: 'hub_w_asked_finding' },
          then: [
            S('sigtrygg', 'The night I found you. Ha. You bit me. Did I ever tell you that?', 'smile', NOR),
            S('player', 'You tell everyone that. You told the whole hall at Yule.', 'smile', NOR),
            S('sigtrygg', 'Because it\u2019s the best part. You bit me, here, on the meat of my thumb. Look, you can still see it.', 'smile', NOR),
            N('He holds out his hand to the firelight. There is nothing there that you can see, only old calluses and older scars. He looks at it as if there were.'),
            S('player', 'And before that? Where was I? What did you see?', 'neutral', NOR),
            N('The fire pops. A log settles.'),
            S('sigtrygg', 'Smoke. A great deal of noise. A boy with eyes like a wolf. I don\u2019t remember the rest. It was a long time ago, and I was drunk on fighting.', 'neutral', NOR),
            IF({ flag: 'ch1_asked_haldwick' }, [
              S('sigtrygg', 'You asked me about it at Yule, too. I gave you my answer then. It hasn\u2019t changed.', 'neutral', NOR)
            ]),
            T('He remembers every ship he ever sailed. Every horse he ever bought. The name of the Frisian who cheated him in the year Eydis was born. But not that night. Never that night.')
          ] },
        { text: '\u201cTell me about Hrolf\u2019s father.\u201d',
          then: [
            S('sigtrygg', 'Hrafn Bone-Breaker. The first Bone-Breaker. A big laughing man with hands like spades. We were shield-brothers twenty years.', 'neutral', NOR),
            S('sigtrygg', 'Hrafn would give you the shirt off his back and then fight you for the shirt in the morning, and laugh about it at supper. Men loved him.', 'smile', NOR),
            S('sigtrygg', 'Hrolf has his size and his hands and his name. He doesn\u2019t have the laugh. I don\u2019t know where it went. Maybe it went into the mound with his father.', 'sad', NOR),
            T('Twenty years beside Hrolf\u2019s father in the wall. That\u2019s a chain heavier than any thrall\u2019s collar. No wonder he can\u2019t throw it off.')
          ] },
        { text: '(Ask nothing. Watch him finish the horse.)',
          effects: { bond: { sigtrygg: 1 } },
          then: [
            N('You ask nothing. You sit and watch his big scarred hands bring the horse out of the wood: the neat notched mane, the ears, two tiny dots for eyes, done with the point of the knife.'),
            N('When it is finished, he looks at it a long time, and then he holds it out to you instead of putting it away.'),
            S('sigtrygg', 'Here. Give it to the little one tomorrow. Tell her it\u2019s from you. She\u2019s afraid of me. I\u2019ve got too much beard.', 'smile', NOR),
            T('He makes horses for children who are afraid of him. He made three for me. I bit him, and he made me three horses.')
          ] }
      ]),
      S('sigtrygg', 'Go to bed, Ulfr. Long winter yet. And thaw coming after, and the ships, and then we\u2019ll all be too busy for stories.', 'neutral', NOR),
      N('You leave him there by the fire, with the knife and the curls of white wood and the shape of a horse in his hands.'),
      T('Two fathers. One taught me to hold a sword by the right end. One taught me how to hold it in a shield-wall. I only ever got to say goodbye to one of them.'),
      E({ xp: 5 }),
      G(HUB)
    ],

    /* =================================================================== WINTER TALK: THORVALD ON FATE */
    hub_w_thorvald: [
      CS([
        { bg: 'sacred_grove', fx: 'snow', camera: 'drift', fade: 'in', ambient: 'wind', music: 'ritual',
          caption: 'Above the steading, where the fields end and the oaks begin, the grove stands black against the snow.' },
        { bg: 'sacred_grove', fx: 'snow', camera: 'zoomIn', sfx: 'drum',
          caption: 'Old skulls hang in the lowest branches: horse, ox, boar, bleached white by many winters. The wind knocks them together like wooden bells.' },
        { closeup: { id: 'thorvald', mood: 'neutral' },
          caption: 'Thorvald the Godi sits on a stump at the grove\u2019s edge, scattering scraps of meat on the snow from a leather bag. Three ravens walk round his feet like old men at a market.' },
        { closeup: { id: 'thorvald', mood: 'smile' }, who: 'thorvald', mood: 'smile', lang: 'norse',
          text: 'Sigtrygg\u2019s wolf. My birds saw you coming from the byre. They don\u2019t like you. They don\u2019t like anybody. Sit.' }
      ]),
      B('sacred_grove', 'snow', 'drift'),
      A('wind'),
      E({ flag: 'hub_w_thorvald_done', codex: 'thorvald' }),
      N('There is no second stump. You crouch in the snow. One of the ravens fixes you with a bright black eye and makes a noise like a stick snapping.'),
      S('thorvald', 'That one is Munin\u2019s grandson, or says he is. He has opinions. Ignore him.', 'neutral', NOR),
      S('thorvald', 'At midwinter the year stops. Did you know that? For three nights the sun stands still on the edge of the world and thinks about whether to come back. In those nights the Norns spin louder. If you listen, in the grove, you can hear the wheel.', 'neutral', NOR),
      S('player', 'What does it sound like?', 'neutral', NOR),
      S('thorvald', 'Like an old woman humming because she knows something you don\u2019t.', 'smile', NOR),
      S('thorvald', 'Three of them, at the root of the World-Tree, by the well. One spins, one measures, one cuts. Every life is a thread. Yours too, Saxon-born.', 'neutral', NOR),
      S('thorvald', 'Most threads are one wool. Yours is two, twisted together. Saxon wool, Danish wool. I could see it at Yule, when the runes fell. Two colours in one thread. Very strong, a thread like that. Very hard to cut.', 'neutral', NOR),
      C('Thorvald drops another scrap of meat. The ravens fight over it.', [
        { text: '\u201cCan a man change his thread?\u201d',
          effects: { flag: 'hub_w_norns_change', name: -1 },
          then: [
            S('thorvald', 'Change it? No. The thread is spun. You can\u2019t unspin wool, any more than you can un-eat bread.', 'neutral', NOR),
            S('thorvald', 'But hear me. The Norns spin the thread. They do not weave the cloth. Where the thread goes in the cloth, over or under, red or grey, edge or middle, that is the weaver\u2019s choice.', 'neutral', NOR),
            S('player', 'And who\u2019s the weaver?', 'neutral', NOR),
            N('Thorvald smiles, showing four teeth. He points the end of his rune-staff at your chest, at the hammer under your mantle, and taps it once.'),
            S('thorvald', 'The man who asks that question. Every time.', 'smile', NOR),
            T('A thread can\u2019t be unspun. Fine. I was born Aldric. I was raised Ulfr. I can\u2019t unspin either one. But I can choose where they go.')
          ] },
        { text: '\u201cDoes the Christ-god have Norns too?\u201d',
          effects: { flag: 'hub_w_norns_christ', name: 1 },
          then: [
            N('Thorvald\u2019s bones click in his beard as he turns his head. For a moment you think he is angry. Then he laughs, a dry, creaking sound, like a door in wind.'),
            S('thorvald', 'Ha! A question. A real one, from a jarl\u2019s son. Nobody asks me real questions any more. They ask me if it will rain at the wedding.', 'smile', NOR),
            S('thorvald', 'I asked a Christ-priest that once, in Frisia, before my lord hanged him. He said their god knows every thread before it is spun. Every one. All of it at once, from the first to the last.', 'neutral', NOR),
            S('thorvald', 'I said: then your god is a Norn who never sleeps. He did not like that. Priests never like being agreed with by the wrong people.', 'smile', NOR),
            S('thorvald', 'Gods, Norns, Christ. They all say the same thing to a man like you, wolf. *Somebody has already seen how this ends.* The question is only whether you look.', 'neutral', NOR),
            T('A pagan priest just told me the Christ-god sees everything. Wynstan\u2019s kind would burn him for saying it. His kind would hang them for listening. I\u2019m the only one who\u2019d understand both of them.')
          ] },
        { text: '\u201cTell me again what my runes meant. At Yule.\u201d',
          if: { flag: 'ch1_rune_reading' },
          effects: { flag: 'hub_w_norns_runes', army: 2 },
          then: [
            S('thorvald', 'Thurs. Raido. Othala. The thorn, the road, the hall of the fathers.', 'neutral', NOR),
            S('thorvald', 'A thorn at the gate. A long road. A home at the end of it. I told you: you will go a very long way, to come back to where you started.', 'neutral', NOR),
            S('player', 'Whose hall? Sigtrygg\u2019s?', 'neutral', NOR),
            N('Thorvald does not answer at once. He looks at you for a long time, the way he looked at you across the Yule hall.'),
            S('thorvald', 'Othala does not say whose. It says *fathers*. Plural. The runes are very exact, if you know how to read them. Most men don\u2019t.', 'neutral', NOR),
            T('Fathers. Two halls. One with golden boars on blue cloth, and one with Danish shields along the walls. The runes don\u2019t say which. Maybe they don\u2019t know either.')
          ] },
        { text: '\u201cI don\u2019t believe in fate.\u201d',
          effects: { army: -2 },
          then: [
            S('thorvald', 'Hm. And does the winter believe in you?', 'neutral', NOR),
            S('player', 'What?', 'neutral', NOR),
            S('thorvald', 'The winter comes whether you believe in it or not. So does the spring. So does your death. Belief is for things that might not happen, Ulfr. Fate is for the other kind.', 'neutral', NOR),
            N('One of the ravens hops onto his knee. He does not seem to notice.'),
            S('thorvald', 'But I like a man who argues with the Norns. They like it too. It gives them something to laugh at, through the long nights.', 'smile', NOR)
          ] }
      ]),
      IF({ flag: 'sq_odin_done' }, [
        IF({ flag: 'horse_sacrificed' }, [
          S('thorvald', 'Your horse hangs well in the grove. The god saw it. He saw that it cost you. That is the part he values, wolf. Not the horse. The cost.', 'neutral', NOR)
        ]),
        IF({ flag: 'sq_odin_captive_given' }, [
          S('thorvald', 'The Saxon you gave the god sang his Christ-songs to the end. That pleased me. A brave gift is a better gift.', 'neutral', NOR),
          T('He sang to the end. I made myself listen. I\u2019ll be hearing it for the rest of my life.')
        ]),
        IF({ flag: 'sq_odin_faked' }, [
          N('Thorvald looks at you a moment too long. Then he looks down at the snow, at the ravens\u2019 neat three-toed tracks, and up again.'),
          S('thorvald', 'The god took his own due at midwinter. Wolves in the night. Very strange. Very fitting. I have never seen the like.', 'neutral', NOR),
          S('thorvald', 'Never, in sixty winters.', 'smile', NOR),
          T('He knows. Or he doesn\u2019t. With Thorvald, there\u2019s no telling, and I think he likes it that way.')
        ]),
        IF({ flag: 'sq_odin_caught' }, [
          S('thorvald', 'You cheated the god at midwinter, and you were caught at it. The god does not forget. Neither do I.', 'angry', NOR),
          S('thorvald', 'But I will say this, Saxon-born. It was a brave cheat. Odin is a cheat himself, when it suits him. He may even have laughed.', 'neutral', NOR)
        ])
      ], [
        S('thorvald', 'The blot is soon. The god has given this steading a fat year, and the god will want his due. A life, wolf. A life given freely by the jarl\u2019s house.', 'neutral', NOR),
        S('thorvald', 'Come to me when you are ready to hear what the god wants from you. Don\u2019t come before. It\u2019s a heavy thing to carry for long.', 'neutral', NOR)
      ]),
      N('A gust comes through the grove. The skulls in the low branches knock together, horse against ox against boar, a hollow wooden music. The ravens lift, all three at once, and settle again.'),
      S('thorvald', 'Go home. Your toes are freezing. I can hear them.', 'smile', NOR),
      T('Two colours in one thread. Very strong. Very hard to cut. I don\u2019t know whether that\u2019s a blessing or a warning. With Thorvald it\u2019s usually both.'),
      E({ xp: 5 }),
      G(HUB)
    ],

    /* =================================================================== WINTER TALK: THE DUSK WALK */
    hub_w_walk: [
      CS([
        { bg: 'steading_winter', fx: 'snow', camera: 'panRight', fade: 'in', ambient: 'wind', music: 'title',
          caption: 'Dusk comes early at Yule. By mid-afternoon the light has gone the colour of weak ale and the first lamps glow in the doorways.' },
        { bg: 'steading_winter', fx: 'smoke', camera: 'drift', sfx: 'footstep',
          caption: 'The steading of Sigtrygg the Grey: the long hall, the byre, the stable, the smithy, the boat-shed, a dozen huts and a hundred souls.' }
      ]),
      B('steading_winter', 'snow', 'drift'),
      A('wind'),
      E({ flag: 'hub_w_walk_done' }),
      N('You walk it the way you have walked it a thousand times, boots crunching in the frozen ruts, your breath going up in front of you.'),
      IF({ flag: 'horse_sacrificed' }, [
        N('The stable smells of hay and warm horse. Grani, Eydis\u2019s grey mare, puts her head over the door to see if you have brought anything. Beside her, Kolfaxi\u2019s stall stands empty, the straw raked clean.'),
        N('His headstall still hangs on its peg. Nobody has had the heart to take it down.'),
        T('He was the best horse in Jorvik. He used to bite sleigh-ponies for fun. Now he hangs in Thorvald\u2019s oaks, and Odin rides him, or nobody does.')
      ], [
        N('The stable smells of hay and warm horse. Kolfaxi hears your step before he sees you and throws his black head up over the stall door, ears pricked, nostrils fluttering.'),
        C('Kolfaxi is snorting at your empty hands as if they had insulted him.', [
          { text: 'Find him a wrinkled winter apple from the store-loft.',
            effects: { flag: 'hub_w_kolfaxi_apple' },
            then: [
              N('You climb into the loft and come down with the best apple left in the barrel, wrinkled as an old man\u2019s face. Kolfaxi eats it in one crunch, slobbers on your sleeve, and shoves you with his nose for another.'),
              T('Sigtrygg gave me this horse at eighteen and said, \u201cHe\u2019s too much horse for you.\u201d He was right. He still is.')
            ] },
          { text: 'Scratch the itchy place under his jaw and tell him he\u2019s a fool.',
            then: [
              N('He leans his whole weight into your hand and groans with pleasure, like a dog. You tell him, in English, that he is a fool and a thief and the handsomest horse in Northumbria.'),
              T('He only understands English. I trained him in it when nobody was listening. A Danish warhorse that answers to Saxon. Nobody else on the steading knows.')
            ] }
        ])
      ]),
      N('Outside the smithy, old Asgeir sits on an upturned bucket with his bad leg stuck out in front of him, watching a gangly boy hack at a post with an axe.'),
      AS('dane_warrior', ASGEIR, 'Steersman. Come and look at this. My sister\u2019s grandson. Kolbeinn. Fourteen winters and he thinks an axe is a broom.', 'neutral', NOR),
      AS('dane_warrior', KOLBEINN, 'I do *not* think it\u2019s a broom!', 'angry', NOR),
      AS('dane_warrior', ASGEIR, 'Then stop sweeping the post with it.', 'neutral', NOR),
      C('Kolbeinn is red to the ears. He is holding the axe the way you held your first sword: much too tight, much too near the head.', [
        { text: 'Show him the grip. Hand over hand, loose, let the weight do the work.',
          effects: { kin: 2, flag: 'hub_w_taught_kolbeinn' },
          then: [
            N('You take the axe and slide his hands down the haft, and step behind him and swing it with him, once, twice, until he feels the weight of the head carry itself round and bite the post with a sound like a door slamming.'),
            AS('dane_warrior', KOLBEINN, 'Oh. *Oh.* It did it by itself!', 'shock', NOR),
            S('player', 'It always does. You only have to stop fighting it.', 'smile', NOR),
            AS('dane_warrior', ASGEIR, 'Hm. That\u2019s how Sigtrygg taught you. Same words. I was there.', 'neutral', NOR),
            T('Somebody showed me once with a wooden sword, in a hall with a blue hanging. Then somebody showed me again with iron, in a yard full of snow. I\u2019m only passing it on.')
          ] },
        { text: '\u201cGo home, Kolbeinn. It\u2019s too cold for this.\u201d',
          then: [
            AS('dane_warrior', KOLBEINN, 'Hrolf\u2019s boys train in the snow! Bjarki trained in the snow!', 'angry', NOR),
            IF({ flag: 'bjarki_dead' }, [
              S('player', 'And look where it got Bjarki.', 'neutral', NOR),
              N('Kolbeinn opens his mouth, and shuts it, and goes very pale. Asgeir laughs until he coughs.')
            ], [
              S('player', 'And Bjarki got beaten on a cloak in front of the whole Army. Go home. Get warm. Come back tomorrow.', 'neutral', NOR),
              N('Kolbeinn goes, dragging the axe. Asgeir watches him, and then you.')
            ]),
            AS('dane_warrior', ASGEIR, 'Hard. Good. My father did it like that to me.', 'neutral', NOR)
          ] }
      ]),
      N('Past the smithy, in the lee of the byre wall, the thralls are grinding meal for tomorrow\u2019s bread. The querns rumble like far-off thunder. Two women, a boy, an old man, all in iron collars, all with their heads bent.'),
      IF({ flag: 'sq_thrall_helped' }, [
        N('Someone else sits at Gytha\u2019s quern now: a thin Irish girl who does not look up. The place still feels empty.'),
        T('Gytha\u2019s gone north with her children. I did that. One family out of a hundred. It\u2019s not much, set against all the rest. It\u2019s not nothing, either.')
      ], [
        IF({ flag: 'sq_thrall_sold' }, [
          N('Gytha\u2019s quern stands empty. Nobody sits there. The other thralls do not look at you as you pass. They have never looked at you. Now, somehow, it is different.'),
          T('They know. Thralls always know. They know what I did, and they know they can\u2019t do anything about it. That\u2019s what being a thrall is.')
        ], [
          N('Gytha is there, grinding. She looks up as you pass, just once, and then down again at the stone.'),
          T('She looks at me as if she\u2019s still deciding whether to ask again.')
        ])
      ]),
      IF({ flag: 'spared_saxon_boy' }, [
        T('I wonder sometimes what happened to the farm boy with the pitchfork. If he ever got home to his mother and his two sisters. If he grinds his own corn now, or someone else\u2019s.')
      ], [
        T('The farm boy with the pitchfork would be twenty-three now, like me. If I hadn\u2019t. He\u2019d be grinding his own corn somewhere, under his own roof. I think about that more than I should.')
      ]),
      N('You come round the end of the long hall as the last light goes. The door stands open, spilling firelight and voices and the smell of tomorrow\u2019s bread rising in its troughs.'),
      T('A hundred souls. Danes, thralls, Irish, Saxons, a Frisian smith, a Pictish cook. Sigtrygg\u2019s steading is half the world in one muddy yard. Maybe that\u2019s why I fit here. Nobody here is only one thing.'),
      E({ xp: 5 }),
      G(HUB)
    ],

    /* =================================================================== SPRING TALK: WYNSTAN */
    hub_s_wynstan: [
      IF({ flag: 'monastery_burned' }, [
        G('hub_s_wynstan_anger')
      ], [
        G('hub_s_wynstan_letters')
      ])
    ],

    hub_s_wynstan_letters: [
      CS([
        { bg: 'steading_spring', fx: 'none', camera: 'drift', fade: 'in', ambient: 'wind', music: 'title',
          caption: 'Down on the shore, on an upturned boat with a split keel, sits a monk in a brown habit with his sleeves rolled to the elbow.' },
        { closeup: { id: 'wynstan', mood: 'neutral' },
          caption: 'Brother Wynstan has a bread-board on his knees. He has filled it with melted candle-wax, smoothed flat, and he is writing in it with a sharpened goose-bone.' },
        { closeup: { id: 'wynstan', mood: 'smile' }, who: 'wynstan', mood: 'smile', lang: 'english',
          text: 'Ah. My pupil. Or my owner. Or my captor. I\u2019ve stopped keeping track. Sit down, whatever you are.' }
      ]),
      B('steading_spring', 'none', 'drift'),
      A('wind'),
      E({ flag: 'hub_s_wynstan_done', codex: 'wynstan' }),
      IF({ all: [{ flag: 'wynstan_thrall' }, { flag: 'ch3_wynstan_collared' }] }, [
        N('The iron collar has rubbed a raw red line under his jaw. He has padded it with a strip of linen torn from somewhere. He sees you look at it and tilts his chin up, pointedly, to give you a better view.'),
        S('wynstan', 'Admiring your property? It\u2019s very good iron. Asgeir says so. Asgeir is a connoisseur of collars, apparently. One meets all sorts.', 'neutral', ENG)
      ]),
      IF({ flag: 'ch2_letters_no' }, [
        S('wynstan', 'You said you didn\u2019t want to learn. On the ship. Danes don\u2019t need letters, you said; they have skalds.', 'neutral', ENG),
        S('wynstan', 'I\u2019ve decided to ignore you. It\u2019s a monastic skill. Abbots have been ignoring young men\u2019s opinions for four hundred years.', 'smile', ENG)
      ]),
      IF({ flag: 'ch2_letters_curses' }, [
        S('wynstan', 'You wanted curses, I recall. I\u2019ve kept my word.', 'smile', ENG),
        N('He tilts the board. Along the top of the wax, in neat small letters, runs a line of Latin.'),
        S('wynstan', '*Sit anathema maranatha.* \u201cLet him be accursed when the Lord comes.\u201d It\u2019s the end of every land-charter in Northumbria. I\u2019ll teach you to spell it. Then you can curse people properly, instead of just shouting about goats.', 'smile', ENG)
      ]),
      S('wynstan', 'Today, though, we begin at the beginning. Every great work of the Church began with one letter. Even the Gospel book of St. Cuthred\u2019s began with a letter. It was a *P*, and it was eleven inches tall, and it had a heron in it.', 'neutral', ENG),
      N('He scratches a letter in the wax with the goose-bone: two strokes, like a tent.'),
      S('wynstan', 'A. *Alpha*, the Greeks say. The first letter. God says in the Apocalypse: I am Alpha and Omega, the beginning and the end. Which means God has a sense of humour, because the alphabet goes on for twenty-odd letters after Omega, in Latin.', 'smile', ENG),
      S('player', 'It looks like a rune. Like *Ansuz*, upside down.', 'neutral', ENG),
      N('Wynstan stops. He looks at the A, and then at you, and then he takes your hand and puts the goose-bone in it.'),
      S('wynstan', 'Show me.', 'neutral', ENG),
      N('You scratch it in the wax below his letter: ᚨ. *Ansuz*. The god-rune. Odin\u2019s mouth. The rune Thorvald cuts at the head of every blessing.'),
      S('wynstan', 'Hm. Your heathen letter has one leg and two little arms waving. Ours has two legs and a belt. Yours looks like a man asking for something. Ours looks like a man standing still.', 'neutral', ENG),
      S('wynstan', 'Make of that what you will. I\u2019m sure Bede would have made a great deal of it.', 'smile', ENG),
      N('For an hour he teaches you letters. The spring sun moves over the river. Gulls quarrel over the shingle. Twice Eydis comes down to see what you are doing, and twice goes away again, shaking her head, muttering about monks.'),
      S('wynstan', 'Enough for today. Now, the great moment. A man\u2019s first word should be his name. I\u2019ll write it, and you copy it, and then you can sign confessions, charters and unwise contracts like any lord in Christendom.', 'smile', ENG),
      S('wynstan', 'So. Which name shall I write?', 'neutral', ENG),
      C('Wynstan holds the goose-bone over the smooth wax, waiting.', [
        { text: '\u201cAldric.\u201d',
          effects: { name: 1, trust: { wynstan: 1 }, flag: 'hub_s_wrote_aldric' },
          then: [
            N('He writes it slowly, so you can see each stroke. ALDRIC. Six letters. You copy them underneath, badly, the R leaning drunkenly against the I.'),
            S('wynstan', '*Aldric.* Old counsel, or old ruler, depending on which grammarian you\u2019ve been drinking with. A good Northumbrian name. A lord\u2019s name.', 'neutral', ENG),
            S('wynstan', 'You\u2019ve never written it before. Have you.', 'neutral', ENG),
            S('player', 'Nobody ever wrote it down. My father couldn\u2019t write either.', 'neutral', ENG),
            S('wynstan', 'Well. Now it\u2019s written. Wax melts, of course. But you\u2019ll remember the shape of it. That doesn\u2019t melt.', 'smile', ENG),
            T('Six letters in candle-wax. I keep looking at them. They look like somebody I used to know.')
          ] },
        { text: '\u201cUlfr.\u201d',
          effects: { name: -1, trust: { wynstan: 1 }, flag: 'hub_s_wrote_ulfr' },
          then: [
            N('He writes it: VLFR. Four letters. The Latin has no proper letter for the Norse sound, so he makes do with a V and looks pained about it.'),
            S('wynstan', 'Ulfr. Wolf. Our language and yours agree on wolves, at least. *Wulf*, *ulfr*, *lupus*. Every people on earth has a word for the thing that eats the sheep.', 'neutral', ENG),
            S('wynstan', 'It\u2019s a strong name. Short. Easy to carve on a grave-stone. I say that as a compliment, you understand. Mostly.', 'smile', ENG),
            N('You copy it underneath. Your V is crooked. It looks like a wolf\u2019s tooth.'),
            T('Four letters. A name Sigtrygg gave me in a burning hall because he liked my eyes. It\u2019s mine. It\u2019s been mine longer than the other one.')
          ] },
        { text: '\u201cBoth. One above the other.\u201d',
          effects: { trust: { wynstan: 2 }, flag: 'hub_s_wrote_both' },
          then: [
            N('Wynstan raises an eyebrow almost to his tonsure. Then he writes them, one above the other, ALDRIC over VLFR, and draws a little line between them like the line between two fields.'),
            S('wynstan', 'Greedy. Two names, two alphabets, two gods. Most men can barely manage one of each.', 'smile', ENG),
            S('player', 'Is that allowed?', 'neutral', ENG),
            S('wynstan', 'Abraham was Abram first. Peter was Simon. Paul was Saul until a horse threw him on the road to Damascus. Holy Writ is full of men with two names. It usually means God is about to make their lives very difficult.', 'smile', ENG),
            T('One above the other. Like two fields with a ditch between them. I wonder which one I\u2019m standing in.')
          ] }
      ]),
      IF({ all: [{ flag: 'wynstan_thrall' }, { flag: 'ch3_wynstan_collared' }] }, [
        N('He scrapes the wax smooth again with the flat of the bone, carefully, as if it were precious. The collar shifts on his neck as he bends, and he winces.'),
        C('The iron has rubbed his neck raw.', [
          { text: '\u201cAfter the Thing, the collar comes off. I swear it.\u201d',
            effects: { trust: { wynstan: 1 }, flag: 'hub_s_promised_collar' },
            then: [
              N('He goes very still. Then he looks at you sidelong, with the expression of a man who has been promised a great many things by a great many lords.'),
              S('wynstan', 'I\u2019ll hold you to that. I\u2019ll write it down. I\u2019ll write it down in *both* your names.', 'neutral', ENG)
            ] },
          { text: 'Say nothing about it.',
            then: [
              N('You say nothing. He does not either. Monks are very good at saying nothing. It is, he told you once, most of the job.')
            ] }
        ])
      ]),
      IF({ flag: 'monks_freed' }, [
        S('wynstan', 'Do you know, I\u2019ve had a letter. Well. A message. A pedlar from the coast says the brothers who ran for the woods reached the hermitage at Cold Spring. Even old Brother Hereric, who is eighty-one and walked the whole way complaining about his feet, and Brother Tidfrith, who only fell down twice.', 'smile', ENG),
        S('wynstan', 'They pray for you, apparently. By name. *The heathen with the Northumbrian vowels.* It\u2019s the most popular intention at Vespers.', 'smile', ENG),
        T('Monks in a hermitage I\u2019ll never see, praying for a raider who let them go. I don\u2019t know what to do with that. Keep it, I suppose.')
      ]),
      S('wynstan', 'Same time tomorrow. Bring a better attitude to your R.', 'smile', ENG),
      E({ xp: 5 }),
      G(HUB)
    ],

    hub_s_wynstan_anger: [
      CS([
        { bg: 'steading_spring', fx: 'fog', camera: 'drift', fade: 'in', ambient: 'wind', music: 'sorrow',
          caption: 'Down on the shore, on an upturned boat with a split keel, a monk in a brown habit sits looking north.' },
        { bg: 'monastery_dawn', fx: 'smoke', camera: 'zoomIn', fade: 'black',
          caption: 'North, beyond the river-mouth, beyond the headlands, three days up the coast, there is a church with no roof. Its bell lies cracked in the nettles.' },
        { closeup: { id: 'wynstan', mood: 'sad' },
          caption: 'Brother Wynstan has not spoken to anyone in three days. He eats what is given him. He does what he is told. He looks north.' }
      ]),
      B('steading_spring', 'fog', 'drift'),
      A('wind'),
      E({ flag: 'hub_s_wynstan_done', codex: 'wynstan' }),
      N('He hears you come down the shingle. He does not turn round.'),
      S('wynstan', 'If you\u2019ve come to have me fetch water, Asgeir has the buckets. If you\u2019ve come to have me read something, there\u2019s nothing left to read. You burned it.', 'angry', ENG),
      N('You sit down on the other end of the boat. The hull creaks. He shifts as far away along it as it is possible to get without falling off.'),
      S('wynstan', 'Shall I tell you what you burned? Nobody else will. Your skald certainly won\u2019t. He\u2019s too busy finding rhymes for *monk*.', 'angry', ENG),
      S('wynstan', 'A Gospel book with a heron inside the P, painted by Brother Eadfrith over nine winters, with lapis that came from the far side of the world on the backs of camels. Camels. Do you know what a camel is? Neither did Eadfrith. He painted one anyway, in the margin. It looks like a dog with a hat.', 'sad', ENG),
      S('wynstan', 'A herbal with ninety plants in it, and what they cure, and when to pick them. Half the old wives\u2019 lore of Northumbria. Gone. The next time a child gets the flux on that coast, nobody will remember which root to boil.', 'angry', ENG),
      S('wynstan', 'Bede\u2019s History, copied in our own scriptorium. The annals of the house, two hundred years of them. Who was abbot. When the comet came. Which winter the sea froze. Two hundred years, written down so that nobody would ever have to forget.', 'angry', ENG),
      S('wynstan', 'And you forgot it all in a morning. All of it. In the time it takes to say a Mass.', 'sad', ENG),
      C('Wynstan is staring at the river. His hands are knotted in his lap.', [
        { text: '\u201cI\u2019m sorry.\u201d',
          effects: { trust: { wynstan: 1 }, name: 1, flag: 'hub_s_books_sorry' },
          then: [
            S('player', 'I\u2019m sorry. I\u2019m sorry for the books.', 'sad', ENG),
            N('He laughs. It is not a nice sound.'),
            S('wynstan', 'For the *books*. Not the men. Not the brothers who wouldn\u2019t leave the chapel. The books.', 'angry', ENG),
            N('And then, after a long time, quieter:'),
            S('wynstan', '...Well. At least you know what the books were worth. Most of your crew thought they were kindling. That\u2019s something. It\u2019s not very much, but it\u2019s something.', 'sad', ENG)
          ] },
        { text: '\u201cIt was war. Your king would have done the same.\u201d',
          effects: { trust: { wynstan: -1 }, name: -1, flag: 'hub_s_books_war' },
          then: [
            S('player', 'It was war. A raid. Your king burns Danish halls when he can. He\u2019d burn Jorvik tomorrow if he had the men.', 'neutral', ENG),
            S('wynstan', 'He would. He\u2019s a king. Kings are fire with a crown on.', 'angry', ENG),
            S('wynstan', 'But you speak English like my mother\u2019s brother, and you knew what was in that room, and you burned it anyway, because a man in a bearskin told you to. Don\u2019t talk to me about kings.', 'angry', ENG),
            T('He\u2019s right. That\u2019s the worst of it. A Dane could say *it was war* and mean it. I knew what I was burning. I knew what the words on those pages sounded like.')
          ] },
        { text: '\u201cThen write them down again. From memory. Whatever you remember.\u201d',
          effects: { trust: { wynstan: 2 }, church: 3, flag: 'hub_s_books_remembered' },
          then: [
            N('Wynstan turns his head. For the first time in three days he looks straight at you.'),
            S('wynstan', 'From *memory*.', 'shock', ENG),
            S('player', 'You said it yourself. Monks are terrible at forgetting. It\u2019s most of the job.', 'neutral', ENG),
            N('He opens his mouth to say something cutting. Nothing comes out. He shuts it again.'),
            S('wynstan', 'I\u2019d need parchment. Ink. Oak-galls for the ink, and iron, and gum. A knife. Calf-skins. Months. *Years.*', 'neutral', ENG),
            S('player', 'Sigtrygg has calves. Asgeir has a knife. I have the years, if you do.', 'neutral', ENG),
            N('Wynstan looks down at his hands for a long time. When he looks up, his eyes are wet, and he is furious about it.'),
            S('wynstan', 'The herbal first. Children get the flux every summer. Bede can wait. Bede\u2019s dead; he\u2019s used to waiting.', 'sad', ENG),
            T('It won\u2019t give him back what burned. Nothing will. But it gave him something to do with his hands besides knot them.')
          ] },
        { text: '(Say nothing. Sit with him.)',
          effects: { trust: { wynstan: 1 } },
          then: [
            N('You say nothing. The river goes by. A heron stands in the shallows on the far side, grey and patient, exactly like the heron that was inside the P.'),
            N('After a long time, Wynstan speaks again, quieter.'),
            S('wynstan', 'You know what\u2019s strange? I\u2019m not angry with the Danes. The Danes are a storm. One isn\u2019t angry with a storm.', 'sad', ENG),
            S('wynstan', 'I\u2019m angry with *you*. Because you\u2019re not a storm. You\u2019re a man. You could have done something else.', 'sad', ENG),
            T('He\u2019s not angry with Danes. He\u2019s angry with me, because he thinks I\u2019m a Saxon. That\u2019s almost a compliment. Almost.')
          ] }
      ]),
      IF({ flag: 'wynstan_thrall' }, [
        N('He touches the collar at his throat, absently, the way other men touch a cross.'),
        S('wynstan', 'Go away now. Please. I have to fetch water. I\u2019m very good at fetching water. It\u2019s my new vocation.', 'neutral', ENG)
      ], [
        S('wynstan', 'Go away now. Please. I\u2019m going to pray for a while, and I\u2019d rather God didn\u2019t see who I\u2019m sitting with.', 'neutral', ENG)
      ]),
      N('You leave him on the boat. When you look back from the top of the shore, he is not praying. He is writing something with a stick in the wet sand at the water\u2019s edge, carefully, line after line, and watching the river come up and take it.'),
      T('I burned two hundred years of somebody else\u2019s memory. And I can\u2019t even remember my own mother\u2019s face. Maybe that\u2019s the price. Maybe that\u2019s what Danes are: people who don\u2019t keep anything.'),
      E({ xp: 5 }),
      G(HUB)
    ],

    /* =================================================================== SPRING TALK: CENWULF'S TOKEN */
    hub_s_cenwulf: [
      CS([
        { bg: 'steading_spring', fx: 'dust', camera: 'panLeft', fade: 'in', ambient: 'wind', music: 'title',
          caption: 'A tinker comes up the river road at noon with a mule and a clanking pack of pots and a voice like a gate that needs grease.' },
        { bg: 'steading_spring', fx: 'dust', camera: 'zoomIn', sfx: 'footstep',
          caption: 'He sells two pots and a ladle at the hall door. Then he asks Asgeir, in very bad Norse, for \u201cthe Dane with the white hand\u201d.' }
      ]),
      B('steading_spring', 'none', 'drift'),
      A('wind'),
      E({ flag: 'hub_s_cenwulf_done', codex: 'cenwulf_old' }),
      AS('saxon_villager', DUDDA, 'You\u2019re him? Let\u2019s see the hand, then. No offence, lord. A man was very particular.', 'neutral', ENG),
      N('You hold up your right hand. The tinker looks at the white scar across the palm, and nods, and looks round at the yard, at Asgeir limping back towards the smithy, at the thralls by the well.'),
      AS('saxon_villager', DUDDA, 'Not here. Walk me to the ford, lord, like you\u2019re seeing off a cheat. Shout at me a bit. It looks better.', 'neutral', ENG),
      N('You walk him to the ford. You shout at him a bit, in Norse, for the benefit of the yard. He cringes very convincingly. When the willows hide you from the steading, he stops, and fumbles inside his shirt.'),
      N('He puts something in your scarred hand: a knot of faded blue thread, and tied into it, a tiny thing carved from bone. A boar. Small enough to hide in a fist. Rough, old-man\u2019s carving, done with a knife-point by firelight.'),
      CS([
        { closeup: { id: 'ulfr', mood: 'shock', detail: 'scar' }, sfx: 'heartbeat',
          caption: 'Blue thread. Haldwick blue: the blue of the great hanging, with the golden boars and the ships.' },
        { bg: 'memory_flash', fx: 'embers', fade: 'white', camera: 'zoomIn',
          caption: 'A hall full of torchlight. A grey-streaked shield-man kneeling on the rushes, tearing a strip from his own blue sleeve.' },
        { bg: 'memory_flash', fx: 'embers', camera: 'drift',
          who: 'cenwulf', mood: 'smile', lang: 'english',
          text: 'There. You\u2019ll carry that mark all your life. Every time you see it, think of old Cenwulf telling you so.' },
        { bg: 'steading_spring', fx: 'none', fade: 'white', camera: 'static',
          caption: 'The ford. The willows. A tinker with a mule, watching your face.' }
      ]),
      B('steading_spring', 'none', 'drift'),
      AS('saxon_villager', DUDDA, 'An old man on the Tees road. Bad knee, good boots. Paid me a whole penny, which I\u2019ve got to say is generous for an old man with a bad knee.', 'neutral', ENG),
      AS('saxon_villager', DUDDA, 'He said to say this, word for word. \u201cThe old dog has found the first of the pack. Eat. Sleep. Keep your hand in your sleeve.\u201d', 'neutral', ENG),
      AS('saxon_villager', DUDDA, 'I don\u2019t know what it means and I don\u2019t want to. He said you might send something back. For another penny.', 'smile', ENG),
      T('The first of the pack. He\u2019s found one. One of Father\u2019s men, alive, somewhere on the Tees, still remembering. Still waiting.'),
      T('Keep your hand in your sleeve. Of course. The scar. The only thing a Saxon would know me by.'),
      C('The tinker holds out his palm for the penny, and waits for your answer.', [
        { text: '\u201cTell him: Aldric is coming home.\u201d',
          effects: { name: 1, trust: { cenwulf: 1 }, silver: -1, flag: 'hub_s_message_aldric' },
          then: [
            S('player', 'Tell him: Aldric is coming home. Not soon. But coming.', 'neutral', ENG),
            N('The tinker\u2019s eyes go very round. He looks at you, at the Danish braids, at the wolf-pelt, at the hammer at your throat. Then he shuts his mouth and nods, and the penny disappears into his shirt.'),
            AS('saxon_villager', DUDDA, 'Aldric. Coming home. I\u2019ll say it. God help me, I\u2019ll say it.', 'shock', ENG),
            T('I said it aloud. To a stranger. In English. If that tinker sells it in Jorvik for a cup of ale, I\u2019m a dead man. I said it anyway.')
          ] },
        { text: '\u201cTell him: the wolf remembers.\u201d',
          effects: { trust: { cenwulf: 1 }, silver: -1, flag: 'hub_s_message_wolf' },
          then: [
            S('player', 'Tell him: the wolf remembers. He\u2019ll know.', 'neutral', ENG),
            N('The tinker repeats it under his breath twice, the way men do who carry messages for a living, and the penny disappears.'),
            AS('saxon_villager', DUDDA, 'The wolf remembers. Very mysterious. I\u2019ll charge him extra for the mystery.', 'smile', ENG),
            T('The wolf remembers. Ulfr\u2019s word, sent in Aldric\u2019s tongue. Cenwulf will laugh at that. He always liked a riddle.')
          ] },
        { text: 'Send nothing. Pay him to forget your face.',
          effects: { silver: -2, flag: 'hub_s_message_none' },
          then: [
            S('player', 'Here. Two pennies. One for the road, one to forget you were ever here.', 'neutral', ENG),
            AS('saxon_villager', DUDDA, 'Forgotten already, lord. Which steading was this? I\u2019ve no idea. I\u2019ve been lost for days.', 'smile', ENG),
            T('Safer. Smarter. Cenwulf would say so himself. Then why does it feel like shutting a door in an old man\u2019s face?')
          ] }
      ]),
      N('The tinker goes off across the ford, with the mule complaining and the pots clanking, and does not look back.'),
      N('You stand among the willows with the blue thread round your fingers and the little bone boar in your fist. You turn it over. On its belly, scratched with a knife-point, is a single letter you have just learned to read.'),
      IF({ flag: 'hub_s_wynstan_done' }, [
        T('An *A*. Two legs and a belt. A man standing still. Wynstan taught me that one. A week ago I wouldn\u2019t have known it was a letter at all.')
      ], [
        T('A mark like a tent. Two legs and a crossbar. It\u2019s a letter. Wynstan would know which one. I could ask him. I think I already know.')
      ]),
      N('You put the boar inside your shirt, against your skin, next to the hammer. Iron and bone. Danish and Saxon. They clink together when you walk.'),
      E({ xp: 5 }),
      G(HUB)
    ],

    /* =================================================================== SPRING TALK: THE EMPTY PEN */
    hub_s_pen: [
      CS([
        { bg: 'slave_pen_night', fx: 'fog', camera: 'drift', fade: 'in', ambient: 'wind', music: 'sorrow',
          caption: 'The pen behind the byre stands empty. The Frisian took everyone. The gate swings on one hinge and bangs in the wind.' },
        { bg: 'slave_pen_night', fx: 'fog', camera: 'zoomIn', sfx: 'door',
          caption: 'Nobody comes here. The thralls walk the long way round to the well rather than pass it. Even the dogs avoid it.' }
      ]),
      B('slave_pen_night', 'fog', 'drift'),
      A('wind'),
      E({ flag: 'hub_s_pen_done', codex: 'cenwulf_old' }),
      N('You go in. The new straw is clean and yellow. Someone has whitewashed the post where the chains were fixed. You stand where he sat, with his back against that post, looking up at your hand.'),
      T('I counted him onto the ship like a sack of grain. I wrote the notch on the stick. Ulfr Sigtryggsson has done it a hundred times.'),
      N('The whitewash is thin. In the low corner of the post, under the white, there are marks cut in the wood. You crouch and rub at them with your thumb until the lime comes away.'),
      N('Notches, one for every day, a little row of them. And beside them, cut deeper, with something sharp held in a shaking hand: a shape like a pig with tusks. A boar. And under the boar, a cross.'),
      CS([
        { closeup: { id: 'ulfr', mood: 'sad', detail: 'scar' }, sfx: 'heartbeat',
          caption: 'The boar of Haldwick, cut into a slaver\u2019s post by an old man in a collar, so that God would know where he had been.' },
        { bg: 'memory_flash', fx: 'embers', fade: 'white', camera: 'zoomIn',
          caption: 'Golden boars on blue cloth. A grey-streaked man laughing. A wooden sword. A strip of torn sleeve.' },
        { bg: 'slave_pen_night', fx: 'fog', fade: 'white', camera: 'static',
          caption: 'Straw and whitewash. The wind. The gate banging on one hinge.' }
      ]),
      B('slave_pen_night', 'fog', 'drift'),
      E({ flag: 'hub_s_pen_mark' }),
      IF({ notFlag: 'sq_thrall_done' }, [
        N('A step behind you. Gytha, with two buckets, taking the short way to the well because she did not think anyone would be here. She stops when she sees you. She looks at the post, and the mark, and your face.'),
        S('gytha', 'He sang to the children, lord. The old one. Every night in the pen, so they\u2019d sleep. Songs about a lord called Eadwulf, and a hall by the sea, and a dog that stole fish.', 'sad', ENG),
        N('She says it very quietly, and does not wait for an answer. The buckets clank away towards the well.'),
        T('A dog that stole fish. He sang about Hwita. He sang about my father\u2019s hall to Saxon children in a Danish pen, and I sold him to a Frisian.')
      ]),
      C('The boar is under your thumb.', [
        { text: 'Cut a notch of your own beside his. One more day.',
          effects: { name: 1 },
          then: [
            N('You take out your seax and cut one more notch beside his row, deep and clean. One more day. The day his lord\u2019s son came back and found the mark.'),
            T('I can\u2019t buy him back from the sea. But I can remember that I didn\u2019t. That\u2019s what a notch is for.'),
            T('Somewhere east of here, on some Frisian farm, an old man is still counting days. Maybe one day I\u2019ll find him. Maybe that\u2019s what I\u2019m counting towards.')
          ] },
        { text: 'Whitewash over it again. It\u2019s done.',
          effects: { name: -1 },
          then: [
            N('There is a pail of lime by the byre wall. You bring it, and dip the brush, and paint over the boar and the cross and the notches, three coats, until the post is white again and there is nothing there at all.'),
            T('It\u2019s done. He\u2019s gone. A Dane doesn\u2019t carve his regrets into posts. A Dane doesn\u2019t have them.'),
            T('...I painted it three times. I could still see it after two.')
          ] }
      ]),
      E({ xp: 5 }),
      G(HUB)
    ],

    /* =================================================================== SPRING TALK: EYDIS AND THE WAR */
    hub_s_eydis: [
      CS([
        { bg: 'steading_spring', fx: 'dust', camera: 'drift', fade: 'in', ambient: 'wind', music: 'title',
          caption: 'In the boat-shed it smells of tar and sawdust and spring. The *Sea-Wolf* lies on her rollers with fresh caulking in her seams.' },
        { closeup: { id: 'eydis', mood: 'smile' },
          caption: 'Eydis sits astride a sea-chest with her long-hafted axe across her knees, running a whetstone down the edge in long even strokes, and singing to it under her breath.' },
        { closeup: { id: 'eydis', mood: 'smile' }, who: 'eydis', mood: 'smile', lang: 'norse',
          text: '*...and the raven drank, and the wolf grew fat, and the Saxon king lay down in his blood...* Oh. It\u2019s you. Don\u2019t tell me it\u2019s a bad song. I know it\u2019s a bad song.' }
      ]),
      B('steading_spring', 'none', 'drift'),
      A('wind'),
      E({ flag: 'hub_s_eydis_done', codex: 'eydis' }),
      S('player', 'It\u2019s a terrible song.', 'smile', NOR),
      S('eydis', 'It\u2019s Hallbjorn\u2019s. Everything of Hallbjorn\u2019s is terrible. It still gets stuck in your head. That\u2019s the curse of the skald.', 'smile', NOR),
      S('eydis', 'Have you heard? The war-arrow came to Father this morning. A real one, split and burned at one end, carried by a boy who\u2019d ridden from Jorvik without stopping. Midsummer. The Spear-Thing. Every jarl in the Danelaw.', 'neutral', NOR),
      S('eydis', 'They\u2019re going to vote for Wessex, Ulfr. Everyone says so. Hrolf\u2019s been buying votes with Frankish silver since the snow melted. This is the year.', 'smile', NOR),
      N('She tests the edge with her thumb. A bead of red comes up. She sucks it, and grins round it.'),
      S('eydis', 'Do you know what I want? Out of Wessex? Not silver. Not slaves. Land. A farm on a river with apple trees. Wessex has apple trees like Jorvik has mud. I want to sit under my own apple tree and get fat and tell lies about the war.', 'smile', NOR),
      IF({ flag: 'eydis_romance' }, [
        S('eydis', 'With somebody. Possibly. If that somebody stops being thoughtful for long enough to plant a tree.', 'smile', NOR),
        N('She does not look at you when she says it. She very carefully does not look at you.')
      ]),
      S('eydis', 'What about you? What do you want out of it?', 'neutral', NOR),
      C('Eydis is waiting, the whetstone still in her hand.', [
        { text: '\u201cI want to stand beside you in the wall. Whatever comes.\u201d',
          effects: { kin: 3, bond: { eydis: 1 }, name: -1, flag: 'hub_s_war_beside' },
          then: [
            S('player', 'I want to stand next to you in the wall, and bring you home to your apple trees. That\u2019s all.', 'neutral', NOR),
            N('She stops sharpening.'),
            S('eydis', 'That\u2019s a very good answer. That\u2019s a suspiciously good answer. Have you been practising?', 'smile', NOR),
            S('player', 'All winter.', 'smile', NOR),
            S('eydis', 'Liar.', 'smile', NOR),
            N('But she bumps your knee with her boot, and leaves it there, against yours.')
          ] },
        { text: '\u201cI don\u2019t know who I\u2019d be fighting for.\u201d',
          effects: { name: 1, bond: { eydis: 1 }, flag: 'hub_s_war_doubt' },
          then: [
            S('player', 'Wessex is full of Saxons, Eydis. People who talk like me. People who might be my mother\u2019s cousins. I don\u2019t know who I\u2019d be fighting for.', 'sad', NOR),
            N('She is quiet a long time. The whetstone lies still on the blade.'),
            S('eydis', 'You\u2019d be fighting for me. For Father. For Asgeir\u2019s bad leg and Kolbeinn\u2019s bad herring. For the people in this shed.', 'neutral', NOR),
            S('eydis', '...But I hear you. I\u2019m not stupid, whatever Father says. You\u2019ve been looking north since the raid. Since the old man in the pen.', 'sad', NOR),
            S('eydis', 'Just promise me one thing. When you work out who you are, tell me first. Before Father. Before anyone. I\u2019d hate to hear it from Hallbjorn in a song.', 'neutral', NOR),
            T('She knows more than she says. She always has. She\u2019s my sister. Not by blood. By something stubborner.')
          ] },
        { text: '\u201cMaybe there won\u2019t be a war.\u201d',
          effects: { bond: { eydis: 1 }, flag: 'hub_s_war_peace' },
          then: [
            N('Eydis looks at you. Then she laughs so hard she nearly drops the axe.'),
            S('eydis', 'No war! Four thousand Danes in a field at midsummer, all with new axes, and no war! You should be a skald. You tell better jokes than Hallbjorn.', 'smile', NOR),
            S('player', 'Arnbjorn is careful. The old jarls might say wait.', 'neutral', NOR),
            S('eydis', 'The old jarls always say wait. And then the young ones go anyway, and the old ones follow so they don\u2019t look old.', 'neutral', NOR),
            S('eydis', 'There\u2019ll be a war, brother. There\u2019s always a war. The only question is which side of the shield you\u2019re standing on.', 'neutral', NOR),
            T('Which side of the shield. She meant it as a joke about the shield-wall. It didn\u2019t sound like one.')
          ] }
      ]),
      IF({ flag: 'sq_boar_done' }, [
        S('eydis', 'The stone\u2019s coming on, by the way. Mother\u2019s. I\u2019ve been drawing the runes on calf-skin all spring. When we come back from Wessex, rich and famous, it goes up by the river. Goose and all.', 'smile', NOR)
      ]),
      IF({ flag: 'eydis_romance' }, [
        N('When you get up to go, she catches your sleeve, quick, the way she catches a falling cup, and holds it a moment.'),
        S('eydis', 'Come back from Wessex. That\u2019s an order. I outrank you. I\u2019ve decided.', 'smile', NOR)
      ], [
        S('eydis', 'Go on. Go and brood somewhere. You brood like a Christian, you know. Mother always said so.', 'smile', NOR)
      ]),
      N('As you leave, she starts the terrible song again under her breath. By the time you reach the hall, you are humming it too.'),
      T('*The Saxon king lay down in his blood.* It\u2019s a Danish song. I\u2019m humming it. Some Saxon somewhere is humming the other kind, about the Danes. We\u2019d all have the same tune stuck in our heads, if we ever met.'),
      E({ xp: 5 }),
      G(HUB)
    ]
  });
})();
