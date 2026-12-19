/* The Wolf of Two Bloods: CHAPTER 4 "The Spear-Thing"
 * Midsummer 883, Jorvik. The Great Army gathers to decide whether to take the war-arrow
 * south into Wessex. Ulfr is called to speak at the Thing because he knows the Saxons.
 * That night he follows Hrolf to a ruined Roman bathhouse and overhears him with a hooded
 * Saxon who pays him: Osric, wearing the boar's-head ring.
 * Scenes: ch4_*  ·  Ends with goto 'ch5_start'.
 * Content only: this file registers scenes and the chapter, nothing else runs at load.
 * Canonical flags set here: argued_for_war / argued_against_war, knows_osric_traitor, heard_finish_it.
 * New flags used here (all prefixed ch4_):
 *   ch4_met_cenwulf_jorvik                                Cenwulf found you in Jorvik (freed/bought only)
 *   ch4_did_market, ch4_did_sigtrygg, ch4_did_eydis, ch4_did_hrolf      camp visits before the Thing
 *   ch4_psalter_bought, ch4_psalter_tricked, ch4_psalter_left           the stolen psalter in the market
 *   ch4_sigtrygg_asked_war, ch4_eydis_told_leofrun, ch4_eydis_kissed    camp conversations
 *   ch4_hrolf_greeted, ch4_hrolf_cold, ch4_saw_messenger                Hrolf's ships
 *   ch4_open_war, ch4_open_peace, ch4_open_facts                        your opening at the Thing
 *   ch4_hinted_traitors, ch4_promised_gold, ch4_spoke_neighbours, ch4_spoke_burhs,
 *   ch4_spoke_harvest, ch4_spoke_hearth                                 arguments you made
 *   ch4_stood_with_sigtrygg, ch4_stood_with_army, ch4_turned_on_hrolf   your answer to Hrolf's challenge
 *   ch4_thing_silent                                                    said nothing at the Thing
 *   ch4_arnbjorn_ring, ch4_arnbjorn_respect                             the jarl's notice afterwards
 *   ch4_eydis_came                                                      Eydis kept watch at the ruins
 *   ch4_wore_mail, ch4_wore_wool                                        armour for the bathhouse
 *   ch4_heard_about_boy, ch4_heard_wessex                               partial: heard "the boy" / heard the Wessex bargain
 *   ch4_saw_ring_only                                                   caught: saw only the ring, not the face
 *   ch4_hrolf_suspects                                                  Hrolf suspects you were listening
 *   ch4_reached_for_seax, ch4_stayed_still                              what you did when you saw Osric's face
 *   ch4_fought_grim, ch4_eydis_distraction                              how you escaped when caught
 *   ch4_told_eydis, ch4_told_wynstan, ch4_told_cenwulf, ch4_told_sigtrygg, ch4_kept_secret
 *   ch4_sigtrygg_pressed                                                pressed Sigtrygg about the name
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
  var SVEIN = 'Svein Red-Shield';
  var HAUK = 'Hauk Barley-Beard';
  var OTTAR = 'Ottar the Law-Speaker';
  var GRIM = 'Grim';
  var FRISIAN = 'Wigbert the Frisian';
  var BROTHER = 'Bjarki\u2019s Brother';

  /* How many lines of the bathhouse conversation the player heard (from the stealth result). */
  function heard(n) {
    return function () {
      var r = Game.Runner && Game.Runner.lastMiniResult;
      return !!(r && r.data && typeof r.data.linesHeard === 'number' && r.data.linesHeard >= n);
    };
  }

  /* The overheard conversation, from dialogue-scripts.md SCENE 5, in order. */
  var BATHHOUSE_LINES = [
    { who: 'hooded_man', text: 'You\u2019re late.', lang: ENG },
    { who: 'hrolf', text: 'You\u2019re paying. I\u2019m never late for the man paying.', lang: ENG },
    { who: 'hooded_man', text: 'Keep your raiders away from my lands this summer. Take Wessex if you can. I\u2019ll send word of the king\u2019s movements when I have them.', lang: ENG },
    { who: 'hrolf', text: 'And the other thing?', lang: ENG },
    { who: 'hooded_man', text: 'The boy. Sigtrygg\u2019s pet. Does he remember?', lang: ENG },
    { who: 'hrolf', text: 'He was eight. He remembers nothing.', lang: ENG },
    { who: 'hooded_man', text: 'He was at Haldwick, Hrolf. If he ever remembers, you and I both hang. Finish what we began.', lang: ENG }
  ];

  function bathhouse(armour) {
    return {
      t: 'stealth',
      config: { mission: 'ch4_bathhouse', title: 'The Boar\u2019s Head', bg: 'jorvik_night_ruins',
        armour: armour, lines: BATHHOUSE_LINES },
      branches: {
        success: [G('ch4_reveal')],
        partial: [
          IF(heard(5), [E({ flag: 'ch4_heard_about_boy' })]),
          IF(heard(3), [E({ flag: 'ch4_heard_wessex' })]),
          G('ch4_partial')
        ],
        caught: [G('ch4_caught')]
      }
    };
  }

  function ringQuest(status, text) {
    return { id: 'pro_ring', title: 'The Boar\u2019s-Head Ring', status: status, text: text };
  }
  function posternQuest(status, text) {
    return { id: 'ch3_postern', title: 'The Postern Gate', status: status, text: text };
  }
  var WAR_QUEST = { id: 'ch4_thing', title: 'The Spear-Thing', status: 'active',
    text: 'The jarls of the Great Army have sent out the war-arrow. At midsummer the host gathers at Jorvik to decide whether to march on Wessex. Sigtrygg\u2019s household has come to be counted.' };

  Game.registerScenes({

    /* =================================================================== OPENING */
    ch4_start: [
      { t: 'chapter', act: 'Act I: The Wolf', title: 'The Spear-Thing', subtitle: 'Midsummer, and the war-arrow',
        place: 'Jorvik, Northumbria', year: '883' },
      E({ playerName: 'Ulfr', playerAge: 'adult' }),
      M('title'),
      A('wind'),
      CS([
        { bg: 'steading_spring', fx: 'none', camera: 'drift', fade: 'in',
          caption: 'Midsummer, 883. A rider comes up the river-path at a gallop with a split arrow in his fist: a war-arrow, its shaft notched with the marks of every jarl who has already said yes.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' },
          caption: 'Sigtrygg takes the arrow, and turns it over in his scarred hands, and is quiet for longer than a jarl should be. Then he cuts his own mark into the shaft and sends it on.' },
        { bg: 'longship_sea_day', fx: 'none', camera: 'panRight', sfx: 'horn', ambient: 'sea',
          caption: 'Three days later, three ships go down the river to the Ouse: the *Grey Mare*, the *Sea-Wolf*, the *Hound*. Every free man of Sigtrygg\u2019s household who can pull an oar is aboard.' },
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'zoomOut', sfx: 'drum', ambient: 'crowd', music: 'ritual',
          caption: 'Jorvik. The old Roman city of the Saxons, the new city of the Danes. Longships crowd the river three and four deep, so close that men walk from hull to hull across the water.' },
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'panLeft',
          caption: 'The smoke of a thousand cook-fires hangs over the walls. Tents and turf-huts and lean-tos spill out of every gate and down to the water-meadows. Horses. Dogs. Smiths. Whores. Priests of three gods.' },
        { bg: 'jorvik_night_ruins', fx: 'dust', camera: 'drift',
          caption: 'Behind the camp the Romans left their bones: broken walls of fitted stone, a bathhouse with no roof, columns lying in the nettles like felled giants. The Danes do not go there after dark. Ghosts.' },
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'zoomIn', sfx: 'horn',
          caption: 'On the Thing-field below the walls, the banners of the jarls go up one by one. A white horse. A black ship. Two crossed axes. Sigtrygg\u2019s grey wolf on its pole.' },
        { closeup: { id: 'hrolf', mood: 'neutral' }, sfx: 'drum',
          caption: 'And the biggest of them, planted in the very centre of the field, where every man must walk past it: Hrolf Bone-Breaker\u2019s raven, black on blood-red.' },
        { closeup: { id: 'arnbjorn', mood: 'neutral' },
          caption: 'Old Jarl Arnbjorn rides in last, heavy with gold arm-rings, on a horse older than half the army. He has outlived three kings of Northumbria. He will speak for the Great Army at the Thing.' },
        { bg: 'jorvik_thing', fx: 'embers', camera: 'drift', fade: 'out', music: 'tension',
          caption: 'Tomorrow, at the Spear-Thing, eight thousand free men will clash their spears on their shields, and decide whether this is the summer they take Wessex.' }
      ]),
      E({ quest: WAR_QUEST }),
      G('ch4_arrival')
    ],

    /* =================================================================== ARRIVAL */
    ch4_arrival: [
      B('jorvik_thing', 'smoke', 'drift'),
      A('crowd'),
      M('feast'),
      N('Sigtrygg\u2019s crews make camp on the water-meadow below the old west gate, between a Hedeby trader\u2019s stall and a jarl from the Humber who has brought sixty men and, by the sound of it, nine hundred geese.'),
      N('The tents go up. The fires go in. Somebody finds a barrel. By noon the whole meadow smells of woodsmoke, horse-dung, frying fish and four thousand unwashed men who have been at sea.'),
      IF({ flag: 'horse_sacrificed' }, [
        N('You walked the last mile from the landing. Your horse is in the sacred grove, under the oaks, an offering to the One-Eyed. Your legs remind you of it at every step.')
      ]),
      S('eydis', 'Look at it, Ulfr. Look at it! Every sword in the Danelaw in one field. If the Saxon king could see this he\u2019d wet his holy robes.', 'smile', NOR),
      IF({ flag: 'eydis_romance' }, [
        N('She bumps your shoulder with hers. Since the hunt in Hagwood she does that a great deal, and pretends each time that it is an accident.'),
        S('eydis', 'Stop looking at me and look at the army. The army is the impressive thing here. Allegedly.', 'smile', NOR)
      ], [
        S('eydis', 'I want to remember this. When I\u2019m old and fat and toothless, I\u2019ll tell my grandchildren I stood on this field.', 'smile', NOR)
      ]),
      C('Eydis is grinning at the whole Great Army as if it were a feast laid out for her.', [
        { text: '“You? Old and fat? You\u2019ll die in a shield-wall with a song in your mouth.”',
          effects: { bond: { eydis: 1 } },
          then: [
            S('eydis', 'Ha! That\u2019s the kindest thing anyone\u2019s ever said to me. Say it again at my funeral.', 'smile', NOR),
            S('player', 'Only if you say something nice at mine.', 'smile', NOR),
            S('eydis', 'I will. I\u2019ll say “He was nearly as good as his sister.” They\u2019ll weep.', 'smile', NOR)
          ] },
        { text: '“Eight thousand men, and they all have to be fed. Somebody’s fields are going to burn for this.”',
          effects: { name: 1, folk: 2 },
          then: [
            S('eydis', 'Somebody\u2019s fields always burn, brother. Better theirs than ours.', 'neutral', NOR),
            N('She says it lightly. Then she gives you a sideways look, the one she has been giving you more and more often since the spring.'),
            S('eydis', 'You never used to say things like that.', 'neutral', NOR),
            T('I never used to know there was a sister on the other side of those fields.')
          ] },
        { text: '“If the Saxon king could see this, he’d be counting how many of us are drunk.”',
          then: [
            S('eydis', '...All of us. By tonight, all of us.', 'smile', NOR),
            S('player', 'That\u2019s what I mean.', 'smile', NOR),
            S('eydis', 'Gods, you\u2019re grim. Have some ale. Be grim tomorrow.', 'smile', NOR)
          ] }
      ]),
      IF({ flag: 'wynstan_joined' }, [
        N('Behind you, Wynstan stands at the edge of the meadow with his hands folded in his sleeves, looking up at the walls of Jorvik with an expression you have not seen on him before.'),
        IF({ flag: 'ch3_wynstan_collared' }, [
          N('The iron collar at his throat has rubbed the skin raw in the summer heat. He has stopped touching it. He has not stopped noticing it.')
        ]),
        S('wynstan', 'Eoforwic. My mother brought me here when I was seven, to see the minster. The bells rang for the Assumption and I thought it was the sound God made when He was pleased.', 'sad', ENG),
        N('He nods up at the city. Over the wall, the old stone minster stands above the rooftops. A Danish horse-trader has tethered a string of ponies to its door.'),
        S('wynstan', 'It\u2019s still standing. I\u2019ll give your people that. They burn everything else and leave the one building that might actually anger God.', 'neutral', ENG),
        C('Wynstan is looking at the minster.', [
          { text: '“The archbishop still says mass there. The jarls let him. It keeps the Saxons quiet.”',
            effects: { trust: { wynstan: 1 } },
            then: [
              S('wynstan', 'Do they. Well. Christ preached under Roman occupation; I suppose an archbishop can manage under Danish. Though I imagine the Romans smelled better.', 'smile', ENG),
              T('Jorvik is half Saxon still. Under the Danish jarls there are Saxon smiths, Saxon priests, Saxon whores and Saxon beggars. My two peoples, living in one city like a married couple who don\u2019t speak.')
            ] },
          { text: '“Don’t get any ideas about sanctuary, monk.”',
            effects: { army: 2, trust: { wynstan: -1 } },
            then: [
              S('wynstan', 'Sanctuary. In a church with a pony tied to the door. I wouldn\u2019t dream of it.', 'neutral', ENG),
              N('He says it pleasantly. He does not look at you for some time afterwards.')
            ] },
          { text: '(Say nothing. Let him look.)',
            then: [
              N('You let him look. After a while he crosses himself, small and quick, and turns back to the camp, and starts helping Asgeir with the cooking-pot as if nothing had happened.')
            ] }
        ])
      ]),
      IF({ any: [{ flag: 'cenwulf_freed' }, { flag: 'cenwulf_bought' }] }, [
        G('ch4_cenwulf_jorvik')
      ]),
      G('ch4_camp_menu')
    ],

    /* Cenwulf has come to Jorvik to hear what the Danes decide (freed or bought paths only). */
    ch4_cenwulf_jorvik: [
      B('jorvik_thing', 'smoke', 'panLeft'),
      A('crowd'),
      M('sorrow'),
      N('In the afternoon you go up into the city for nails and pitch. The streets inside the Roman walls are a roaring trench of mud and people: Danish and Saxon, Frisian and Irish, all shouting prices at each other in four languages.'),
      N('At the corner by the old gate, where the beggars sit with their bowls, a hand catches your sleeve. Thin fingers. Iron-hard.'),
      S('cenwulf_old', 'Alms for a poor pilgrim, lord? A penny for the road to Rome?', 'neutral', ENG),
      N('You look down. Under a pilgrim\u2019s hood, a long grey beard, a gaunt face, a pair of eyes as sharp as a blade-edge. One of them winks.'),
      CS([
        { closeup: { id: 'cenwulf_old', mood: 'smile' }, sfx: 'heartbeat',
          caption: 'Cenwulf. Thinner than in the spring, and browner, and with a pilgrim\u2019s scallop-shell sewn to his hood. Very much alive.' },
        { closeup: { id: 'cenwulf_old', mood: 'smile' }, who: 'cenwulf_old', mood: 'smile', lang: 'english',
          text: 'Don\u2019t gape, lad. You\u2019ll give me away. Drop a penny in the bowl and crouch down like you\u2019re asking me to pray for your sins.' }
      ]),
      B('jorvik_thing', 'smoke', 'drift'),
      C('Cenwulf holds up his bowl.', [
        { text: 'Drop in a silver penny.',
          if: { min: { silver: 1 } },
          effects: { silver: -1, trust: { cenwulf: 1 } },
          then: [
            N('You drop a penny in the bowl. It rings like a bell. Cenwulf bites it, out of long habit, and tucks it away.'),
            S('cenwulf_old', 'Danish silver. Stamped with a sword on one side and a cross on the other. They don\u2019t know what they believe either.', 'smile', ENG)
          ] },
        { text: 'Crouch down beside him without paying.',
          then: [
            N('You crouch. Cenwulf sighs, theatrically, like any beggar cheated of his due.'),
            S('cenwulf_old', 'Your father always paid. Even the beggars at Haldwick got bread on feast days. I\u2019m only saying.', 'smile', ENG)
          ] }
      ]),
      S('player', 'You were going south. To find Father\u2019s men.', 'neutral', ENG),
      S('cenwulf_old', 'And I did. Some of them. Ecca and Ebba on the Tees. Beorhtel at the Wear-mouth ferry, who sat down in the mud and wept when I told him. I\u2019ve a list in my head of eleven names, and every one of them pours out a cup for Eadwulf at Winterfylleth.', 'neutral', ENG),
      S('cenwulf_old', 'Then I heard the war-arrow was going round. Every Dane north of the Humber coming to Jorvik for a Thing at midsummer.', 'neutral', ENG),
      S('cenwulf_old', 'Your Danes are deciding where to burn next, lad. Somebody in Wessex ought to know before the burning starts. So here I am, an old pilgrim with his bowl, listening.', 'angry', ENG),
      C('Cenwulf is watching the street over the rim of his bowl.', [
        { text: '“You’d warn Wessex? Against my own crew?”',
          effects: { name: -1 },
          then: [
            S('cenwulf_old', 'Your crew. Hm.', 'neutral', ENG),
            S('cenwulf_old', 'I\u2019d warn a Saxon farmer that the Danes are coming to take his cows and his daughters. Same as I\u2019d warn a Danish farmer, if the Saxons were coming for his. I\u2019m too old for flags, Aldric. I count farms.', 'neutral', ENG),
            T('He\u2019s not wrong. That\u2019s the worst thing about Cenwulf. He\u2019s hardly ever wrong.')
          ] },
        { text: '“Good. Someone should.”',
          effects: { name: 1, folk: 3, trust: { cenwulf: 1 } },
          then: [
            S('cenwulf_old', 'Spoken like your father. He used to send riders up the coast to every village when he saw a dragon-ship. Said a lord who doesn\u2019t warn his people is just a man with a big chair.', 'smile', ENG),
            T('*Just a man with a big chair.* I wonder what Osric would say to that.')
          ] },
        { text: '“If Hrolf’s men see you, they’ll hang you from the gate.”',
          then: [
            S('cenwulf_old', 'Hrolf\u2019s men don\u2019t look at beggars. Nobody looks at beggars. That\u2019s the beauty of it. I\u2019ve stood three feet from your scarred friend twice this week, and he\u2019s never once looked down.', 'smile', ENG),
            S('cenwulf_old', 'He went into the city yesterday without his bearskin. Plain cloak, no rings, no men. Hrolf Bone-Breaker, walking alone like a farmer come to market. Now that\u2019s a thing I\u2019d like to understand.', 'neutral', ENG),
            T('Hrolf, alone, without his men. Hrolf doesn\u2019t go to the latrine without six men.')
          ] }
      ]),
      S('cenwulf_old', 'If you\u2019ve need of me, I sleep under the arch of the old Roman gate, with the beggars. Ask for the pilgrim with the bad knee. They\u2019ll know.', 'neutral', ENG),
      N('He holds up the bowl again, and in a high, cracked beggar\u2019s whine, so that half the street can hear:'),
      S('cenwulf_old', 'God bless you, lord! God bless your generous heart! May your Danish gods be very slightly kinder to you than you deserve!', 'smile', ENG),
      N('A Danish carter passing by laughs, and throws the old man a crust. Cenwulf catches it in mid-air without looking.'),
      E({ flag: 'ch4_met_cenwulf_jorvik' }),
      T('A shield-man of Haldwick, begging at the gate of a Danish city, to spy on the Danes for the Saxons, and calling a Dane by a Saxon name. And the Dane is me.'),
      G('ch4_camp_menu')
    ],

    /* =================================================================== CAMP: BEFORE THE THING */
    ch4_camp_menu: [
      B('jorvik_thing', 'smoke', 'drift'),
      A('crowd'),
      M('feast'),
      C('The afternoon before the Thing. The camp roars around you. The horn for the Thing will not blow until the sun touches the walls.', [
        { text: 'Walk the market with Wynstan.',
          if: { all: [{ flag: 'wynstan_joined' }, { notFlag: 'ch4_did_market' }] },
          goto: 'ch4_market' },
        { text: 'Find Sigtrygg among the jarls’ tents.',
          if: { notFlag: 'ch4_did_sigtrygg' },
          goto: 'ch4_sigtrygg_tent' },
        { text: 'Look for Eydis down by the river.',
          if: { notFlag: 'ch4_did_eydis' },
          goto: 'ch4_eydis_river' },
        { text: 'Walk past Hrolf’s ships.',
          if: { notFlag: 'ch4_did_hrolf' },
          goto: 'ch4_hrolf_ships' },
        { text: 'The sun is on the walls. Go up to the Thing-field.',
          goto: 'ch4_thing' }
      ]),
      G('ch4_thing')
    ],

    /* ------------------------------------------------------------- the market */
    ch4_market: [
      B('jorvik_thing', 'smoke', 'panRight'),
      A('crowd'),
      E({ flag: 'ch4_did_market' }),
      N('The market runs along the river below the city wall: a quarter-mile of stalls and booths and blankets spread on the ground. Amber from the Baltic. Walrus ivory. Wine from the Rhine in sealed jars. Furs. Swords. Salt. People.'),
      N('Wynstan walks beside you with the expression of a man touring the inside of a whale. Every few steps he stops to stare at something, and you have to go back for him.'),
      S('wynstan', 'Is that... is that a *chalice?* On a blanket? Next to a basket of eels?', 'shock', ENG),
      S('player', 'Probably from St. Aidan\u2019s. Or Lindisfarne. Somebody\u2019s always selling bits of Lindisfarne.', 'neutral', ENG),
      S('wynstan', 'There can\u2019t possibly be any of Lindisfarne left to sell.', 'neutral', ENG),
      S('player', 'There isn\u2019t. That\u2019s a cooking-cup with a cross scratched on it. The real ones went to Denmark years ago.', 'smile', ENG),
      S('wynstan', 'You people have *forgers?*', 'shock', ENG),
      S('player', 'We have Frisians.', 'smile', ENG),
      N('At the end of the row, under a striped awning, a Frisian trader with a forked beard and a fur hat in the middle of summer is laying out books on a board: two Gospels with their gold covers torn off, a broken reliquary, and a small, thick, battered psalter in a plain leather binding.'),
      N('Wynstan stops dead. He makes a sound like a man who has stepped on a nail.'),
      S('wynstan', 'That\u2019s Brother Aelfwine\u2019s psalter. From the cloister at St. Cuthred\u2019s. He copied it himself, every letter, over eleven winters. His hands shook so badly at the end that the last psalm goes downhill.', 'sad', ENG),
      N('He reaches out, and stops, and does not touch it. As if it were hot. As if it were a body.'),
      AS('dane_settler', FRISIAN, 'Ah! The monk knows quality! Very holy book, friend. Very old. Kills fleas. Cures the flux. Twelve pennies, and I am robbing myself.', 'smile', NOR),
      S('wynstan', 'What did he say?', 'neutral', ENG),
      S('player', 'He says it cures the flux.', 'neutral', ENG),
      S('wynstan', 'It does not cure the flux. I can personally attest that it does not cure the flux. Brother Aelfwine died of the flux holding it.', 'angry', ENG),
      C('Wynstan is staring at the psalter. The Frisian is staring at your purse.', [
        { text: 'Pay the twelve pennies. (Buy it for Wynstan.)',
          requires: { min: { silver: 12 } }, requiresText: 'Requires 12 silver',
          effects: { silver: -12, trust: { wynstan: 2 }, church: 5, flag: 'ch4_psalter_bought' },
          then: [
            N('You count twelve pennies onto the board. The Frisian sweeps them into his hat with the speed of long practice, and pushes the psalter across.'),
            N('You put it in Wynstan\u2019s hands. He holds it against his chest with both arms, the way a man holds a child that has been lost in a crowd.'),
            S('wynstan', 'I... thank you. That\u2019s... I\u2019d have to pray for a year to work off that kind of debt. And I don\u2019t even know which god to address it to.', 'sad', ENG),
            S('player', 'Try both. One of them\u2019s bound to be listening.', 'smile', ENG),
            T('Twelve pennies for a book I can\u2019t read, for a monk I took off a burning beach. Sigtrygg would call it bad trading. Father would have called it... I don\u2019t know what Father would have called it. That\u2019s the trouble.')
          ] },
        { text: 'Tell the Frisian in Norse that the book is cursed. (Haggle.)',
          requires: { min: { silver: 3 } }, requiresText: 'Requires 3 silver',
          effects: { silver: -3, trust: { wynstan: 1 }, flag: 'ch4_psalter_tricked' },
          then: [
            N('You lean in close over the board and lower your voice, in Norse, like a man passing on a confidence.'),
            S('player', 'You know where that came from, friend? St. Cuthred\u2019s. The monk who wrote it died cursing every hand that would ever touch it. That one there\u2019s his brother. He\u2019s been muttering the curse at you since we walked up.', 'neutral', NOR),
            AS('dane_settler', FRISIAN, '...He has?', 'shock', NOR),
            S('player', 'Look at him. Look at his lips moving.', 'neutral', NOR),
            N('Wynstan, who has not understood one word, is in fact muttering under his breath. It is the Paternoster. It does not matter.'),
            AS('dane_settler', FRISIAN, 'Three pennies. Three! Take it. Take it away. And tell him to stop!', 'shock', NOR),
            N('You pay three pennies, and put the psalter in Wynstan\u2019s hands, and walk him away before the Frisian can change his mind.'),
            S('wynstan', 'What did you say to him? He went white as a fish.', 'neutral', ENG),
            S('player', 'I told him you were a holy man.', 'smile', ENG),
            S('wynstan', 'You lied, then. Thank God.', 'smile', ENG),
            T('That\u2019s the thing about two tongues. In one of them I can tell the truth, and in the other I can tell a Frisian anything I like.')
          ] },
        { text: 'Walk on. You can’t buy back everything you burned.',
          effects: { trust: { wynstan: -1 }, flag: 'ch4_psalter_left' },
          then: [
            N('You walk on. After a moment, Wynstan follows you. He does not look back at the board. That is the worst of it.'),
            IF({ flag: 'monastery_burned' }, [
              S('wynstan', 'No. You can\u2019t. You\u2019re quite right. There isn\u2019t enough silver in Jorvik.', 'sad', ENG),
              T('I burned the cloister where that book was written. I don\u2019t get to be generous about it now.')
            ], [
              S('wynstan', 'It\u2019s only a book. It\u2019s only a book. That\u2019s what I\u2019ll tell myself, and in about ten years I\u2019ll believe it.', 'sad', ENG)
            ])
          ] }
      ]),
      N('Further along the river, past the fishwives, the market turns into the other market: the one with the ropes and the wooden platform. Saxon women from Mercia. Irish boys. A Pictish man with blue lines on his face, standing very straight.'),
      N('Wynstan stops walking. You stop with him.'),
      S('wynstan', 'Tell me honestly. When you walk past that, what do you feel? I\u2019m not preaching. I genuinely want to know what it feels like from inside a Dane.', 'neutral', ENG),
      C('Wynstan is waiting for an honest answer.', [
        { text: '“Nothing. I’ve walked past it all my life.”',
          effects: { name: -1 },
          then: [
            S('wynstan', 'Nothing. Hm.', 'neutral', ENG),
            S('player', 'That\u2019s what I tell myself. Then a Saxon woman cries in English, and I understand every word, and it\u2019s not nothing any more.', 'sad', ENG),
            S('wynstan', 'Ah. There it is. The trouble with being bilingual: you lose the right to say you didn\u2019t understand.', 'neutral', ENG)
          ] },
        { text: '“Shame. And then I walk past it anyway.”',
          effects: { name: 1, trust: { wynstan: 1 } },
          then: [
            S('wynstan', 'Well. Shame is the beginning of most of the useful things in the world. Penance. Reform. Very good poetry.', 'neutral', ENG),
            S('wynstan', 'Walking past it anyway is the beginning of all the rest.', 'sad', ENG)
          ] },
        { text: '“That every one of them was somebody’s Leofrun.”',
          if: { flag: 'knows_leofrun_alive' },
          effects: { name: 1, folk: 3, bond: { leofrun: 1 } },
          then: [
            N('Wynstan looks at you. For once he has nothing clever to say.'),
            S('wynstan', 'Then you\u2019re a better man than most of the abbots I\u2019ve known. Don\u2019t let it go to your head. The bar was very low.', 'neutral', ENG)
          ] }
      ]),
      T('Two peoples in one city. The Saxons sell the Danes their bread. The Danes sell the Saxons their daughters. And I stand in the middle of the street understanding both of them.'),
      G('ch4_camp_menu')
    ],

    /* ------------------------------------------------------------- Sigtrygg's tent */
    ch4_sigtrygg_tent: [
      B('jorvik_thing', 'embers', 'zoomIn'),
      A('fire'),
      M('sorrow'),
      E({ flag: 'ch4_did_sigtrygg' }),
      N('Sigtrygg\u2019s tent is the plainest on the jarls\u2019 row: grey wadmal on ash poles, a fire in front, a chest to sit on. He is sitting on it, sharpening his old axe with long, slow strokes, the way he does when he is thinking and does not want to be asked what about.'),
      IF({ item: 'thor_hammer' }, [
        N('He glances at the hammer at your throat, and the corner of his mouth moves.'),
        S('sigtrygg', 'You still wear it. Good. It\u2019s seen eleven shield-walls. It\u2019ll want a twelfth.', 'smile', NOR)
      ]),
      IF({ flag: 'ch3_hammer_traded' }, [
        N('His father\u2019s Thor\u2019s hammer hangs at his own throat again. Neither of you looks at it. Both of you know exactly where it is.')
      ]),
      S('sigtrygg', 'Sit. You\u2019re blocking my light.', 'neutral', NOR),
      N('You sit on the grass. For a while there is only the scrape of the whetstone and the noise of the camp.'),
      S('sigtrygg', 'Hrolf has been going round the tents since dawn. A cask of ale here. A gold ring there. A word about how fat the West Saxon cows are, and how thin the West Saxon king.', 'neutral', NOR),
      S('player', 'And you?', 'neutral', NOR),
      S('sigtrygg', 'I\u2019ve been sitting on this chest sharpening an axe that was sharp yesterday.', 'neutral', NOR),
      C('Sigtrygg tests the edge with his thumb.', [
        { text: '“You don’t want this war.”',
          effects: { bond: { sigtrygg: 1 }, flag: 'ch4_sigtrygg_asked_war' },
          then: [
            S('sigtrygg', 'I\u2019m fifty-one years old. I\u2019ve got land on the Ouse that grows the best barley in Northumbria and a hall that doesn\u2019t leak. I\u2019ve got a daughter who\u2019ll be a jarl\u2019s wife if she ever stops hitting men long enough to marry one.', 'neutral', NOR),
            S('sigtrygg', 'And I\u2019ve got a son.', 'neutral', NOR),
            N('He does not look up from the axe.'),
            S('sigtrygg', 'When I was young, I wanted every war. Now I count what I\u2019d lose. That\u2019s all getting old is, Ulfr. Learning to count.', 'sad', NOR)
          ] },
        { text: '“Hrolf says Wessex is ripe.”',
          then: [
            S('sigtrygg', 'Hrolf says a great many things. He said Mercia was ripe, and it was. He said East Anglia was ripe, and it was.', 'neutral', NOR),
            S('sigtrygg', 'He said Wessex was ripe five years ago. I was there. We left half the army in the marshes, and the other half came home thin.', 'neutral', NOR),
            S('sigtrygg', 'The West Saxons have a king who doesn\u2019t run. That\u2019s rarer than you\u2019d think. Most kings run.', 'neutral', NOR)
          ] },
        { text: '“Whatever the Thing decides, I’ll be beside you.”',
          effects: { kin: 3, bond: { sigtrygg: 1 } },
          then: [
            N('The whetstone stops.'),
            S('sigtrygg', 'I know you will. That\u2019s what frightens me.', 'sad', NOR),
            N('He starts sharpening again before you can ask him what he means.')
          ] }
      ]),
      S('sigtrygg', 'Listen. Arnbjorn is a careful old fox. He\u2019ll want to hear from men who\u2019ve seen the Saxons up close. He may ask for you.', 'neutral', NOR),
      S('player', 'For me?', 'shock', NOR),
      S('sigtrygg', 'You speak their tongue. You\u2019ve walked their churches. Every jarl on that field knows whose son you are and where you came from. Half of them think it makes you a spy. The other half think it makes you useful.', 'neutral', NOR),
      S('sigtrygg', 'If he asks, speak true. Don\u2019t speak for me, and don\u2019t speak for Hrolf. Speak for what you know.', 'neutral', NOR),
      C('Sigtrygg looks at you over the axe.', [
        { text: '“What if what I know is that we’ll lose?”',
          then: [
            S('sigtrygg', 'Then say so, and let them call you a coward. Cowards are the only men who ever come back from bad wars.', 'neutral', NOR),
            S('sigtrygg', 'But say it well. A Thing doesn\u2019t listen to truth. It listens to a good voice.', 'neutral', NOR)
          ] },
        { text: '“What if they don’t trust a Saxon to speak about Saxons?”',
          effects: { name: 1 },
          then: [
            S('sigtrygg', 'You\u2019re not a Saxon. You\u2019re my son.', 'angry', NOR),
            N('He says it quickly. Too quickly. Then, more quietly:'),
            S('sigtrygg', 'You were a Saxon. Once. That\u2019s a thing I gave you... or a thing I couldn\u2019t take away. I\u2019ve never been sure which.', 'sad', NOR),
            T('Fifteen years and he\u2019s never once said it like that. As if it were a wound he\u2019d given me. Or one I\u2019d given him.')
          ] },
        { text: '“I’ll speak for my father. Whichever one is asking.”',
          then: [
            N('Sigtrygg barks a laugh, and points the axe at you.'),
            S('sigtrygg', 'That\u2019s a skald\u2019s answer. Keep it for the Thing. They\u2019ll love it, and none of them will understand it.', 'smile', NOR)
          ] }
      ]),
      N('As you get up to go, he speaks again, to the axe rather than to you.'),
      S('sigtrygg', 'And Ulfr. Stay away from Hrolf tonight. Whatever the Thing decides. Men get drunk after a Thing, and old quarrels come up out of the ale like eels.', 'neutral', NOR),
      T('Stay away from Hrolf. He\u2019s been telling me that since I was eight years old. He\u2019s never once told me why.'),
      G('ch4_camp_menu')
    ],

    /* ------------------------------------------------------------- Eydis by the river */
    ch4_eydis_river: [
      B('jorvik_thing', 'none', 'panRight'),
      A('sea'),
      M('feast'),
      E({ flag: 'ch4_did_eydis' }),
      N('You find Eydis down on the shingle below the boats, with her painted shield face-up across her knees and a pot of paint beside her. Red, white and black: a great coiled serpent eating its own tail, that she has painted and repainted every spring since she was fifteen.'),
      N('She has a smear of red across her cheekbone. She does not know. You are not going to tell her.'),
      S('eydis', 'Don\u2019t step on my brushes. I\u2019ve only got two and one of them is a horse.', 'smile', NOR),
      S('player', 'One of them is a horse?', 'neutral', NOR),
      S('eydis', 'Horse-hair. Off Grani\u2019s tail. She didn\u2019t want to give it. I have the bruise.', 'smile', NOR),
      IF({ flag: 'sq_boar_done' }, [
        N('Beside her on the stones, wrapped in an oiled cloth, is the curved yellow tusk of the Hagwood boar. She has been using it to hold down the corner of a calf-skin with runes scratched on it in charcoal.'),
        S('eydis', 'Mother\u2019s stone. Ragnhild Sharp-Tongue\u2019s. I\u2019ve been drawing the runes for it. The carver says I can have a goose on it if I pay for the goose separately. Geese are expensive, apparently. Runes are cheap.', 'smile', NOR),
        S('eydis', 'She\u2019d have hated it. She\u2019d have hated it so much. It\u2019s perfect.', 'smile', NOR),
        T('She went into Hagwood for her mother. She came out with a tusk and a rune-stone, and something else she hasn\u2019t got a word for yet. Nor have I.')
      ]),
      IF({ flag: 'eydis_romance' }, [
        N('She shifts along the shingle to make room. Not much room. Precisely enough room that you have to sit with your shoulder against hers.'),
        S('eydis', 'There. Now you can watch me work. That\u2019s what men do, isn\u2019t it? Sit very close and watch women work.', 'smile', NOR),
        S('player', 'I could help.', 'smile', NOR),
        S('eydis', 'You painted a wolf on your shield when you were fourteen and everyone thought it was a sheep. A drowned sheep. Sit. Watch. Admire.', 'smile', NOR)
      ], [
        N('You sit down beside her on the shingle. She goes on painting. The river slaps against the hulls.')
      ]),
      C('Eydis paints a careful white tooth on the serpent\u2019s jaw.', [
        { text: '“If we go into Wessex, stay close to me in the wall.”',
          effects: { bond: { eydis: 1 } },
          then: [
            S('eydis', 'Close to *you?* You mean you\u2019ll stay close to me. I\u2019m the one with the good shield.', 'smile', NOR),
            S('player', 'I mean it, Eydis.', 'neutral', NOR),
            N('The brush stops. She looks at you properly, and sees that you do.'),
            S('eydis', 'I know you do. You\u2019ve been strange since the spring, brother. Since the old man in the pen. You look at everything like you\u2019re trying to remember where you put it down.', 'neutral', NOR),
            S('eydis', 'Fine. I\u2019ll stay close. Somebody has to drag you out when you stop to think in the middle of a battle.', 'smile', NOR)
          ] },
        { text: 'Tell her about Leofrun. All of it.',
          if: { flag: 'knows_leofrun_alive' },
          effects: { bond: { eydis: 1 }, flag: 'ch4_eydis_told_leofrun' },
          then: [
            S('player', 'My sister. Leofrun. She\u2019s nineteen this year. She lives in my father\u2019s hall, at my uncle\u2019s table, in green silk. Everyone says how good he\u2019s been to her.', 'neutral', NOR),
            S('player', 'I keep thinking: if she saw me now, in mail, with a Danish axe, in a Danish camp, deciding whether to burn Saxon farms... what would she see?', 'sad', NOR),
            N('Eydis puts down her brush. She wipes her hands on her trousers, slowly, and thinks about it properly, which is one of the things you have always loved about her.'),
            S('eydis', 'She\u2019d see her brother. Taller. Uglier. And she\u2019d run at you and hit you for being dead for fifteen years without sending word.', 'smile', NOR),
            S('eydis', 'That\u2019s what I\u2019d do. Sisters are all the same.', 'smile', NOR),
            T('Two sisters. One who knows my name, one who knows my face. Neither of them knows both.')
          ] },
        { text: '“You’ve got paint on your face.”',
          then: [
            S('eydis', 'I have not.', 'neutral', NOR),
            S('player', 'Right across your cheek. Red. Like a wound.', 'smile', NOR),
            N('She scrubs at the wrong cheek. Then the right one. She makes it much, much worse.'),
            S('eydis', 'Better?', 'neutral', NOR),
            S('player', 'You look like you\u2019ve eaten a Saxon.', 'smile', NOR),
            S('eydis', 'Good. I\u2019ll leave it. It\u2019ll frighten Hrolf\u2019s boys at the Thing.', 'smile', NOR)
          ] }
      ]),
      IF({ flag: 'eydis_romance' }, [
        N('When you get up to go, she catches your wrist. She looks round once, quickly, at the boats, at the crews, at all the eyes of the Great Army. Then she pulls you down and kisses you, hard and quick, and lets you go.'),
        E({ flag: 'ch4_eydis_kissed' }),
        S('eydis', 'For luck. At the Thing. Don\u2019t say anything stupid.', 'smile', NOR),
        T('She tastes of river-water and paint. Gods help me. Odin and Christ and all the saints help me.')
      ], [
        S('eydis', 'Go on, then. Go and be thoughtful somewhere else. You\u2019re putting me off my teeth.', 'smile', NOR)
      ]),
      G('ch4_camp_menu')
    ],

    /* ------------------------------------------------------------- Hrolf's ships */
    ch4_hrolf_ships: [
      B('jorvik_thing', 'smoke', 'panLeft'),
      A('crowd'),
      M('tension'),
      E({ flag: 'ch4_did_hrolf' }),
      N('Hrolf\u2019s ships lie along the best stretch of the river, below the old bridge, where the water is deep and the bank is firm: nine of them, black-hulled, with raven-heads on the stems. Nobody else was allowed to moor there. Nobody argued.'),
      N('His men are everywhere: hard, quiet men with good mail and bad eyes, who look at Sigtrygg\u2019s wolf-pelt mantle on your shoulders and then at your face and then, always, at your hands.'),
      IF({ flag: 'bjarki_dead' }, [
        N('Three big men sitting on a sea-chest by the third ship stop talking when you pass. Bjarki\u2019s brothers. They have his jaw. They have his shaved temples.'),
        IF({ flag: 'sq_feud_done' }, [
          N('The feud is settled by law. They know it and you know it. The eldest gives you one short nod, stiff as a board. The law says that is all he owes you, and he pays it exactly.')
        ], [
          AS('bjarki_brother', BROTHER, 'Walk carefully, Saxon. The river\u2019s deep here. Men fall in.', 'angry', NOR),
          T('Bjarki\u2019s blood is still on the ground between us. The law hasn\u2019t settled it, and neither have they.')
        ])
      ]),
      IF({ flag: 'bjarki_spared' }, [
        N('Bjarki sits on the gunwale of his uncle\u2019s ship, mending a sail. A thin white line runs from his ear to his jaw, where your blade kissed him on the holmgang cloak. When he sees you, he stands up, and does not know what to do with his hands.'),
        S('bjarki', 'Ulfr.', 'neutral', NOR),
        S('player', 'Bjarki.', 'neutral', NOR),
        S('bjarki', '...My uncle says I owe you my life. He says it every day, at every meal, in front of everyone. I\u2019d like to say that I\u2019m grateful.', 'angry', NOR),
        S('bjarki', 'I\u2019m going to sit down now.', 'angry', NOR),
        N('He sits down.')
      ]),
      IF({ flag: 'lost_to_bjarki' }, [
        N('Bjarki is holding court on the bank with a cup in his hand, telling a ring of young warriors how he beat Sigtrygg\u2019s Saxon on the cloak at Yule. He sees you, and raises the cup.'),
        S('bjarki', 'Here he is! Lads, here he is! The only man I ever beat who thanked me for it afterwards!', 'smile', NOR),
        IF({ flag: 'yielded_to_bjarki' }, [
          T('I let him win to keep the peace between Sigtrygg and Hrolf. Some days it seems like the cleverest thing I ever did. Today isn\u2019t one of those days.')
        ], [
          T('He beat me fairly. I hate that more than if he\u2019d cheated.')
        ])
      ]),
      N('Hrolf himself is sitting on a barrel at the foot of his own gangplank, in his bearskin, in the full heat of midsummer, watching a thrall caulk the seam of his ship. He sees you before you see him. He always does.'),
      S('hrolf', 'Sigtrygg\u2019s son. Come to count my ships? There are nine. There were ten. The tenth sank off Frisia with forty men. I think about them every day.', 'neutral', NOR),
      N('He does not look as if he thinks about them every day. He looks as if he thinks about nothing at all, very carefully.'),
      C('Hrolf Bone-Breaker is waiting for you to say something.', [
        { text: '“Good ships. The Army is lucky to have them.” (Respectful.)',
          effects: { army: 3, flag: 'ch4_hrolf_greeted' },
          then: [
            S('hrolf', 'Lucky. Yes. The Army is lucky in a great many things. Lucky to have me. Lucky to have Sigtrygg. Lucky to have a Saxon who speaks such good Norse.', 'smile', NOR),
            S('hrolf', 'You\u2019ll speak tonight, they say. If Arnbjorn asks. I look forward to it. I like to hear what the Saxons think of us. It\u2019s like hearing what the sheep think of the wolf.', 'smile', NOR)
          ] },
        { text: '“I came to look at the river, not at you.” (Cold.)',
          effects: { kin: 2, army: -2, flag: 'ch4_hrolf_cold' },
          then: [
            N('Hrolf\u2019s men go quiet. Hrolf does not. He smiles, very slowly, with the side of his face that the scar has not pulled tight.'),
            S('hrolf', 'Of course. The river. Rivers are beautiful. Rivers go everywhere. North to Haldwick, even, if you follow them far enough.', 'smile', NOR),
            N('He lets that hang in the air between you like a smell.'),
            T('*Haldwick.* He said it on purpose. He wanted to see my face when he said it.')
          ] },
        { text: '(Say nothing. Meet his eye and hold it.)',
          then: [
            N('You hold his eye. One good eye, black and flat as a river stone; one ruined one, milky, crossed by the old scar. You have looked at that face in nightmares every year of your life.'),
            N('He holds yours. For a long time. Then he laughs, softly, through his nose.'),
            S('hrolf', 'Wolf\u2019s eyes. Sigtrygg always said so. I always thought they looked more like a dog\u2019s.', 'smile', NOR)
          ] }
      ]),
      N('As you turn to go, a Saxon boy of ten or so comes trotting along the bank with a basket of bread on his head: a baker\u2019s boy from the city, nothing more. He sets the basket down at Hrolf\u2019s feet.'),
      N('Hrolf reaches into the basket without looking and takes out not a loaf, but a fold of something, small and pale, like a scrap of parchment. It is in his sleeve before you can be sure you saw it. The boy is gone with a silver penny in his fist.'),
      C('A baker\u2019s boy. A scrap of parchment. A silver penny.', [
        { text: 'Pretend you saw nothing.',
          effects: { flag: 'ch4_saw_messenger' },
          then: [
            T('Hrolf can\u2019t read. Nobody on these ships can read. So who\u2019s sending Hrolf Bone-Breaker letters? And who reads them to him?')
          ] },
        { text: 'Follow the baker’s boy into the city.',
          effects: { flag: 'ch4_saw_messenger' },
          then: [
            N('You follow the boy up through the water-gate and into the stinking lanes. He is quick, and he knows the city, and in the crush of the fish-market you lose him altogether.'),
            N('But not before you see him duck into an alley behind the old minster, where a man in a good blue Saxon cloak is waiting. The man gives the boy a second penny, and turns away. You catch nothing of him but a well-cut cloak and a Northumbrian accent.'),
            S('saxon_villager', '...and tell nobody, or the Danes will eat you. Go on.', 'neutral', ENG),
            T('A Saxon lord\u2019s servant, in Jorvik, sending notes to Hrolf in a bread-basket. Which Saxon lord sends notes to the man who killed my father?')
          ] }
      ]),
      G('ch4_camp_menu')
    ],

    /* =================================================================== THE SPEAR-THING */
    ch4_thing: [
      B('jorvik_thing', 'smoke', 'zoomOut'),
      A('crowd'),
      M('ritual'),
      CS([
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'zoomOut', sfx: 'horn', fade: 'black',
          caption: 'Sunset. The horn for the Thing sounds three times from the old west gate, and the whole meadow rises and walks up the slope toward the Thing-field, eight thousand men with their spears on their shoulders.' },
        { bg: 'jorvik_thing', fx: 'dust', camera: 'panRight',
          caption: 'The field is ringed with hazel poles and a rope of twisted hide: the peace-bands. Inside the ring no man may draw a blade. Outside it, a man may do as he likes.' },
        { bg: 'jorvik_thing', fx: 'embers', camera: 'zoomIn', sfx: 'drum',
          caption: 'At the centre stands a single grey stone, as tall as a man, older than the Romans. The speaking-stone. Every free man of the Army has the right to stand beside it, once, and be heard.' },
        { bg: 'jorvik_thing', fx: 'embers', camera: 'drift', who: 'dane_warrior', name: OTTAR, mood: 'neutral', lang: 'norse',
          text: 'I hallow this Thing in the name of Thor who keeps the law, and of Tyr who gave his hand for an oath. Let no man break the peace of the bands. Let no man speak false at the stone.' },
        { closeup: { id: 'dane_warrior', mood: 'neutral' }, sfx: 'drum',
          caption: 'Ottar the Law-Speaker, who carries every law of the Danelaw in his head because none of it is written down, dips a bundle of twigs in an ox\u2019s blood and shakes it over the stone, and over the front ranks.' },
        { closeup: { id: 'arnbjorn', mood: 'neutral' },
          caption: 'Then Jarl Arnbjorn climbs onto the step beside the stone, slowly, one hand on a thrall\u2019s shoulder. His arms clink with gold to the elbow. He waits until there is no sound at all on the field but the wind.' },
        { closeup: { id: 'arnbjorn', mood: 'neutral' }, who: 'arnbjorn', mood: 'neutral', lang: 'norse',
          text: 'Free men of the Army. The war-arrow has gone round. You have come. Now we decide what it was for.' }
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      E({ codex: 'arnbjorn' }),
      S('arnbjorn', 'Here is the question. You know it already, but the law says I must say it, and Ottar is watching me like a hawk watches a vole.', 'smile', NOR),
      N('A ripple of laughter. Ottar the Law-Speaker does not laugh.'),
      S('arnbjorn', 'Shall the Great Army take the war-arrow south this summer, across the Thames, into the land of the West Saxons? Or shall we sow, and reap, and sit fat in Northumbria, and wait another year?', 'neutral', NOR),
      S('arnbjorn', 'Speak, those who would speak. And be short. I am old, and I may die before you finish.', 'smile', NOR),
      N('Before the laughter has died, a huge figure in a bearskin is already walking to the stone. Men step out of his way without being asked.'),
      X('drum'),
      S('hrolf', 'I\u2019ll be short, Arnbjorn. I\u2019m always short. Long speeches are for men who aren\u2019t sure.', 'neutral', NOR),
      S('hrolf', 'Wessex is fat and its king is a priest.', 'neutral', NOR),
      N('He lets that sit. A few men laugh. Most of them wait. Hrolf knows how to make men wait.'),
      S('hrolf', 'He prays three times a day. He fasts on Fridays. He has monks in his hall writing books about how God loves him. While he prays, his thegns get fat, and his fields get fat, and his churches get fat with silver from the whole of the south.', 'neutral', NOR),
      S('hrolf', 'Every summer we wait, he builds another wall. Another burh. Another place for his priests to hide behind. Wait five years and there will be a wall at every ford from the Thames to the sea, and our sons will ask us why we were too fat to take it when it was open.', 'angry', NOR),
      S('hrolf', 'Mercia knelt. East Anglia knelt. Northumbria knelt.', 'neutral', NOR),
      N('He does not look at you when he says *Northumbria*. Everyone else does.'),
      S('hrolf', 'Wessex is the last. Take it, and the whole island is ours from the Picts to the sea. Leave it, and one day it comes north and takes back everything you own. I\u2019m done.', 'neutral', NOR),
      CS([
        { bg: 'jorvik_thing', fx: 'dust', camera: 'shake', sfx: 'cheer',
          caption: 'The roar comes up off the field like a wave breaking. Spears hammer on shield-rims. Hrolf\u2019s raven-men howl like dogs.' },
        { bg: 'jorvik_thing', fx: 'dust', camera: 'panLeft', who: 'dane_warrior', name: SVEIN, mood: 'angry', lang: 'norse',
          text: 'WESSEX! I\u2019ve got three sons and one farm! I want two more farms before I die! WESSEX!' }
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      IF({ flag: 'bjarki_spared' }, [
        N('Behind Hrolf, at his shoulder, Bjarki stands with his arms folded and the white scar from your blade showing pale on his jaw. He does not cheer. He looks at the ground. Every man on the field knows why.')
      ]),
      IF({ flag: 'lost_to_bjarki' }, [
        N('Behind Hrolf, Bjarki is cheering louder than anyone, banging his axe on his shield. When he catches your eye across the field, he grins and mimes a man kneeling on a cloak.')
      ]),
      IF({ flag: 'bjarki_dead' }, [
        N('Behind Hrolf stand Bjarki\u2019s three brothers, big and silent. There is a space between them, at Hrolf\u2019s right shoulder, where a fourth man should be standing. Nobody fills it.'),
        S('hrolf', 'My sister\u2019s son would have stood here today. He was killed on a cloak by a man who should never have been allowed to hold a sword in a Danish hall. But that\u2019s a quarrel for another day.', 'neutral', NOR),
        T('He said it to the whole Thing, and he never once looked at me. He didn\u2019t need to. Eight thousand men did it for him.')
      ]),
      N('When the noise has died down, a thick-set greybeard in a farmer\u2019s smock over his mail pushes forward to the stone. His beard is the colour of ripe straw.'),
      AS('dane_settler', HAUK, 'I\u2019m Hauk. They call me Barley-Beard. Some of you have eaten my bread.', 'neutral', NOR),
      AS('dane_settler', HAUK, 'Seven years ago I came over with the Army and I took three hundred acres on the Derwent. My sons were born on it. My wife is buried in it. My Saxon neighbours sell me their wool and buy my barley, and twice now they have helped me get the harvest in, and I them.', 'neutral', NOR),
      AS('dane_settler', HAUK, 'I don\u2019t want Wessex. I want rain in May and sun in August. That\u2019s all.', 'neutral', NOR),
      N('He is jeered back into the crowd. Somebody throws a crust of bread at him. It bounces off his helmet. He picks it up and eats it, with great dignity.'),
      N('Then Sigtrygg walks to the stone.'),
      N('He does not hurry. He never does. The noise does not stop for him the way it stopped for Hrolf; it fades, slowly, unevenly, the way a fire dies down. Men listen to Sigtrygg the Grey because they have stood next to him in a wall. That is a different kind of listening.'),
      S('sigtrygg', 'I was in Wessex five years ago. Some of you were with me. Some of you are still there, in the marshes, under the reeds.', 'neutral', NOR),
      S('sigtrygg', 'Hrolf says the West Saxon king is a priest. Maybe he is. I fought his fyrd at a river with no name, and they did not fight like priests. They stood. We came at them three times and three times they stood, and the third time it was us that ran.', 'neutral', NOR),
      S('sigtrygg', 'We have land now. Barley. Sheep. Halls. Sons. I\u2019m not saying no. I\u2019m saying count the cost before you pay it. A man who buys a horse without looking at its teeth deserves the horse he gets.', 'neutral', NOR),
      N('A murmur, not a roar. Some heads nod. More of them shake.'),
      S('hrolf', 'The Grey has grown careful in his old age. It happens. Too much barley. Too many Saxons in his house.', 'smile', NOR),
      N('Laughter, and this time it is loud, and this time eight thousand heads turn to look at one man standing behind Sigtrygg\u2019s banner, in a wolf-pelt mantle, with a scar on his palm. You.'),
      T('*Too many Saxons in his house.* He means me. Every man on this field knows he means me.'),
      N('Arnbjorn raises one gold-heavy arm. The laughter stops.'),
      S('arnbjorn', 'Hrolf is right about one thing. There is a Saxon in Sigtrygg\u2019s house. Ulfr Sigtryggsson. Come here, boy.', 'neutral', NOR),
      N('The crowd opens in front of you like water round a ship\u2019s stem.'),
      S('arnbjorn', 'You speak their tongue. You\u2019ve walked in their churches with an axe and come out again. You know their farmers and their monks better than any man on this field. I don\u2019t want a skald\u2019s song. I want to know what the Saxons are.', 'neutral', NOR),
      S('arnbjorn', 'Come to the stone and tell us.', 'neutral', NOR),
      G('ch4_debate')
    ],

    /* =================================================================== THE DEBATE */
    ch4_debate: [
      B('jorvik_thing', 'embers', 'zoomIn'),
      M('tension'),
      CS([
        { bg: 'jorvik_thing', fx: 'embers', camera: 'zoomIn', sfx: 'footstep',
          caption: 'Thirty paces from Sigtrygg\u2019s banner to the speaking-stone. It feels like a mile. Every step, eight thousand pairs of eyes.' },
        { closeup: { id: 'hrolf', mood: 'smile' },
          caption: 'Hrolf has stepped back to the edge of the ring with his arms folded, the way a man stands to watch a dog-fight he has money on.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral', detail: 'eyes' },
          caption: 'Sigtrygg, behind his banner, says nothing. His face says: speak true.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, sfx: 'heartbeat',
          caption: 'Ulfr puts his scarred hand on the cold grey stone. It is older than the Danes, and older than the Saxons, and it does not care who wins.' }
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      IF({ all: [{ item: 'thor_hammer' }, { item: 'wooden_cross' }] }, [
        T('Thor\u2019s hammer and a monk\u2019s cross, both under my shirt, knocking together every time I breathe. If anyone here saw the cross they\u2019d have me off this field on the end of a spear.')
      ]),
      T('What are the Saxons? I\u2019m one of them. I\u2019m the thing they\u2019ve asked me to describe.'),
      C('Arnbjorn waits. The whole Thing waits. How do you begin?', [
        { text: '“Wessex can be taken. I’ll tell you how.”',
          effects: { flag: 'ch4_open_war' },
          then: [
            S('player', 'Wessex can be taken. I\u2019ve fought Saxons since I was sixteen. I\u2019ve stood in their churches and their halls. I know how they fight and I know how they think. And I\u2019ll tell you how it can be done.', 'neutral', NOR),
            N('A roar of approval from Hrolf\u2019s side of the field. Hrolf himself does not move. But his good eye narrows, very slightly, as if a dog he had been sure of had done something unexpected.')
          ] },
        { text: '“Wessex will cost more than it pays.”',
          effects: { flag: 'ch4_open_peace' },
          then: [
            S('player', 'Wessex will cost more than it pays. I don\u2019t say that because I\u2019m afraid. I say it because I\u2019ve counted.', 'neutral', NOR),
            N('Jeers from Hrolf\u2019s ships. Somebody shouts *Saxon!* and somebody else shouts *Let him speak!*, and the two shouts tangle together and die.'),
            S('arnbjorn', 'Peace in the bands. He has the stone. Go on, boy.', 'neutral', NOR)
          ] },
        { text: '“I’ll tell you what I know. You weigh it.”',
          effects: { flag: 'ch4_open_facts' },
          then: [
            S('player', 'Arnbjorn asked what the Saxons are. I\u2019ll tell you what I know, and nothing more. You\u2019re the Thing. You weigh it.', 'neutral', NOR),
            S('arnbjorn', 'Ha. A man who doesn\u2019t tell me what to think. I\u2019d almost forgotten what one looked like. Go on.', 'smile', NOR)
          ] },
        { text: '“My father has spoken for our house. I have nothing to add.”',
          goto: 'ch4_silent' }
      ]),

      /* ---- the arguments, by opening ---- */
      IF({ flag: 'ch4_open_war' }, [
        C('What do you tell them? (Build your argument for war.)', [
          { text: 'Strike before the harvest. The fyrd are farmers.',
            effects: { army: 3, flag: 'ch4_spoke_harvest' },
            then: [
              S('player', 'The West Saxon fyrd is not an army. It\u2019s farmers with spears. Good farmers, and brave. But when the barley turns gold, every one of them goes home, because if he doesn\u2019t, his children starve in the winter.', 'neutral', NOR),
              S('player', 'Strike in late summer, before the harvest is in, and the king has to choose: hold his fyrd in the field and let the crops rot, or send them home and fight us with his thegns alone. Either way, he loses something.', 'neutral', NOR),
              N('There is a pause. Then Arnbjorn nods, slowly, the way a man nods at a fair price.'),
              S('arnbjorn', 'That\u2019s true. I\u2019d forgotten that. I\u2019ve been a farmer too long.', 'neutral', NOR),
              T('Every word of that is true. And every word of it is a way to make Saxon children go hungry. I said it well.')
            ] },
          { text: 'Their lords quarrel. Some would sell their own king for silver.',
            effects: { army: 2, flag: 'ch4_hinted_traitors' },
            then: [
              S('player', 'The Saxons have one king in Wessex, but under him there are a hundred lords, and they hate each other more than they hate us. Every Saxon lord wants his neighbour\u2019s land.', 'neutral', NOR),
              S('player', 'I\u2019ve seen it. There are Saxon lords who\u2019d open a gate to the Danes for the right price, if it meant their brother\u2019s hall came to them after.', 'angry', NOR),
              N('Something goes across the field like a breath of cold air. Men laugh, and nod; they have all bought a Saxon or two in their time.'),
              N('But at the edge of the ring, Hrolf has gone very still. He is not laughing. He is looking at you the way a man looks at a stone in the road he has not noticed before, and wonders how long it has been there.'),
              T('Why did I say that? *Their brother\u2019s hall.* It came out of my mouth before I knew it was there. And Hrolf heard it.')
            ] },
          { text: 'Their churches are stuffed with gold. I’ve seen inside them.',
            effects: { army: 5, church: -5, flag: 'ch4_promised_gold' },
            then: [
              S('player', 'Their churches. St. Cuthred\u2019s was a poor house on a poor coast, and we took enough silver out of it to fill a ship. In Wessex the churches are rich. Gold on the altars. Gold on the books. Gold on the bones of their dead saints.', 'neutral', NOR),
              N('That gets the loudest cheer you have ever had in your life. Men bang their shields. Somebody starts a chant.'),
              IF({ flag: 'wynstan_joined' }, [
                N('At the very back of the crowd, outside the peace-bands, a small figure in a brown habit turns and walks away, and does not look back.'),
                T('Wynstan didn\u2019t understand a word. He didn\u2019t need to. He heard the cheer, and he heard *St. Cuthred\u2019s* in the middle of it.')
              ])
            ] }
        ])
      ]),
      IF({ flag: 'ch4_open_peace' }, [
        C('What do you tell them? (Build your argument against war.)', [
          { text: 'A Saxon defending his own hearth fights like three men.',
            effects: { kin: 2, flag: 'ch4_spoke_hearth' },
            then: [
              S('player', 'In a raid, a Saxon runs. He\u2019s a farmer and he\u2019s surprised and he runs, and you think: these people are sheep. I thought it too.', 'neutral', NOR),
              S('player', 'But stand in front of a Saxon with his own wife and children behind him, in his own field, and he won\u2019t run. He\u2019ll die. He\u2019ll die slowly and badly with your axe in him, and he\u2019ll take your foot off on the way down.', 'angry', NOR),
              IF({ flag: 'killed_saxon_boy' }, [
                T('I killed a boy on a farm in Mercia when I was sixteen. He begged in English and I killed him. He wasn\u2019t defending anything. He just wanted to live. I don\u2019t say that part.')
              ]),
              IF({ flag: 'spared_saxon_boy' }, [
                T('I let a boy go on a farm in Mercia when I was sixteen. He ran. If he\u2019s alive, he\u2019s twenty-four now, with a spear and a field. He\u2019ll be in that fyrd.')
              ]),
              S('player', 'In Wessex, every field is his field. Sigtrygg told you. They stood three times.', 'neutral', NOR),
              N('Sigtrygg\u2019s crews bang their shields. They are not many. They are very loud.')
            ] },
          { text: 'Their king has built burhs. Every wall is a summer lost.',
            effects: { army: -2, kin: 2, flag: 'ch4_spoke_burhs' },
            then: [
              S('player', 'Hrolf\u2019s right about one thing. The West Saxon king builds walls. A burh at every river, a day\u2019s march apart. Earth banks, timber, ditches. Every man in the shire owes days to dig them.', 'neutral', NOR),
              S('player', 'We are good at many things. We are not good at walls. You can\u2019t row a ship up a rampart. Every burh is a siege, and every siege is a summer, and while you sit in the mud outside it, his fyrd comes and burns your camp.', 'neutral', NOR),
              S('player', 'Hrolf says take Wessex before the walls are built. I\u2019m telling you they\u2019re already built.', 'neutral', NOR),
              S('arnbjorn', 'How do you know that?', 'neutral', NOR),
              S('player', 'Because the Saxons talk. And I listen.', 'neutral', NOR),
              N('Arnbjorn looks at you for a long moment. Then he looks at Hrolf. Then he says nothing at all, which from Arnbjorn is a whole speech.')
            ] },
          { text: 'We have land here. The Saxons here are becoming our neighbours.',
            effects: { folk: 5, army: -3, flag: 'ch4_spoke_neighbours' },
            then: [
              S('player', 'Hauk Barley-Beard got a crust thrown at his head. But Hauk is right. We came here to take land. We have taken it. Every man who dies in Wessex is a farm in Northumbria with no one to plough it.', 'neutral', NOR),
              S('player', 'The Saxons in Jorvik sell us bread. The Saxons on the Derwent help Hauk get his harvest in. In twenty years their children and ours will be the same people, speaking a tongue that\u2019s half of each. I\u2019ve heard it starting already.', 'neutral', NOR),
              N('Jeers. Laughter. But under it, here and there, an old warrior with a farm and a Saxon wife looks down at his boots and does not jeer.'),
              AS('dane_settler', HAUK, 'Hear him! HEAR him! That\u2019s what I said, but with more words!', 'smile', NOR),
              T('Half of each. Like me. That\u2019s what I really said. I wonder if anyone heard it.')
            ] }
        ])
      ]),
      IF({ flag: 'ch4_open_facts' }, [
        C('What do you tell them? (Tell them what you know.)', [
          { text: 'The fyrd is slow to gather. But it always gathers.',
            effects: { flag: 'ch4_spoke_harvest' },
            then: [
              S('player', 'The West Saxon fyrd is farmers. When the king calls, it takes them ten days to come. That\u2019s ten days in which we can do anything we like.', 'neutral', NOR),
              S('player', 'But they always come. In my whole life I have never seen a Saxon shire refuse its king. Strike fast, and you\u2019ll win the first month. After that, you\u2019re fighting all of them.', 'neutral', NOR),
              S('arnbjorn', 'Good. That\u2019s two answers in one. Hrolf will hear the first half and Sigtrygg will hear the second.', 'smile', NOR)
            ] },
          { text: 'Their king doesn’t run. Their lords might.',
            effects: { flag: 'ch4_hinted_traitors' },
            then: [
              S('player', 'The West Saxon king doesn\u2019t run. Every man who\u2019s fought him says so. But his lords are men like any lords: they want land, and they want their brothers\u2019 land more.', 'neutral', NOR),
              S('player', 'A Saxon lord will sell you a gate if you pay him in the right coin. I\u2019ve seen it happen. Wessex won\u2019t fall to an army. It will fall to a Saxon.', 'angry', NOR),
              N('A thoughtful silence. And at the edge of the ring, Hrolf has stopped smiling.'),
              T('*I\u2019ve seen it happen.* Why did I say that? I was eight. I was under a table. And Hrolf is looking at me now like he\u2019s just remembered the table.')
            ] },
          { text: 'They pray. Then they fight. Don’t mistake one for the other.',
            effects: { church: 3, flag: 'ch4_spoke_hearth' },
            then: [
              S('player', 'Hrolf says the king is a priest. The Saxons pray before battle, every one of them, on their knees in the mud. I\u2019ve watched them through the fog across a river and laughed.', 'neutral', NOR),
              S('player', 'And then they got up off their knees, and came across the river, and I stopped laughing. A man who thinks God is standing behind him doesn\u2019t step back. Don\u2019t mistake their praying for weakness. It\u2019s the opposite.', 'neutral', NOR),
              N('Some of the old men nod. Some of them were at the river. The young ones laugh, because the young ones always laugh.')
            ] }
        ])
      ]),

      /* ---- Hrolf's challenge ---- */
      N('Before you can go on, a voice cuts across the field. Not loud. It does not need to be loud.'),
      S('hrolf', 'A question for the Saxon, Arnbjorn. The law lets me ask it.', 'neutral', NOR),
      S('arnbjorn', '...Ask.', 'neutral', NOR),
      S('hrolf', 'He tells us what the Saxons are. Good. Very useful. But when the walls meet in Wessex, and the Saxons are singing their hymns across the shields, in his mother\u2019s tongue...', 'smile', NOR),
      S('hrolf', 'Which side of the shields will he be standing on?', 'neutral', NOR),
      CS([
        { bg: 'jorvik_thing', fx: 'embers', camera: 'zoomIn', sfx: 'heartbeat',
          caption: 'Silence. The kind of silence a field of eight thousand men makes only once or twice in a life.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' },
          caption: 'Hrolf waits. One good eye, one milky. Both of them on you.' }
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      C('Which side of the shields will you be standing on?', [
        { text: '“Beside Sigtrygg the Grey. Where I have stood since I was sixteen.”',
          effects: { kin: 5, flag: 'ch4_stood_with_sigtrygg' },
          then: [
            S('player', 'Beside Sigtrygg the Grey, who took me out of the fire and put a sword in my hand. Where I\u2019ve stood since I was sixteen. Where I\u2019ll stand until one of us is in the ground.', 'neutral', NOR),
            N('Sigtrygg\u2019s crews roar. Behind his banner, Sigtrygg does not move at all. But you see his hand close on the shaft of the banner-pole until his knuckles go white.'),
            S('hrolf', 'Beside Sigtrygg. Hm. Not in the Army\u2019s wall. In Sigtrygg\u2019s.', 'smile', NOR),
            S('hrolf', 'I\u2019ll remember that.', 'neutral', NOR)
          ] },
        { text: '“In the Army’s wall. Ask any man who’s stood beside me.”',
          effects: { army: 5, flag: 'ch4_stood_with_army' },
          then: [
            S('player', 'In the Army\u2019s wall. Where I have always stood. I\u2019ve been in eleven walls since I was sixteen, Hrolf. Ask any man who stood beside me in them which way I was facing.', 'angry', NOR),
            N('A few voices from the crowd. Then more. Men you have rowed with. Men you have dragged out of rivers.'),
            AS('dane_warrior', SVEIN, 'He was beside me at the Trent! He faced the right way! I checked!', 'smile', NOR),
            N('Laughter. Even some of Hrolf\u2019s men laugh. Hrolf does not.'),
            S('hrolf', 'Good. Then he won\u2019t mind standing in the Army\u2019s wall in Wessex. Next to my men. Where we can all see which way he faces.', 'smile', NOR),
            T('That was a trap, and I walked straight into it with both feet.')
          ] },
        { text: '“Why so eager to know, Hrolf? A man worried about who’s behind him usually has a reason.”',
          effects: { kin: 3, army: -5, flag: 'ch4_turned_on_hrolf' },
          then: [
            S('player', 'Why so eager to know, Hrolf? In my experience, a man who keeps asking who\u2019s standing behind him has usually done something to deserve a knife there.', 'angry', NOR),
            CS([
              { bg: 'jorvik_thing', fx: 'embers', camera: 'shake', sfx: 'cheer',
                caption: 'For a heartbeat nobody breathes. Then the field explodes: half of it in laughter, half in fury. Hrolf\u2019s men surge toward the peace-bands.' },
              { closeup: { id: 'arnbjorn', mood: 'angry' }, who: 'arnbjorn', mood: 'angry', lang: 'norse',
                text: 'PEACE IN THE BANDS! The first man to cross that rope with a blade drawn, I hang from the old gate myself!' },
              { closeup: { id: 'hrolf', mood: 'smile' },
                caption: 'Hrolf raises one hand, and his men stop as if on a chain. He is smiling. It is the worst smile you have ever seen.' }
            ]),
            B('jorvik_thing', 'embers', 'drift'),
            S('hrolf', 'The Saxon has a tongue. Sigtrygg taught him to use it. I wonder what else Sigtrygg taught him.', 'smile', NOR),
            T('That was stupid. That was so stupid. And it felt like drinking cold water after a long march.')
          ] },
        { text: '“Ask Bjarki where I stand. Oh. You can’t.”',
          if: { flag: 'bjarki_dead' },
          effects: { army: 3, kin: -2, flag: 'ch4_turned_on_hrolf' },
          then: [
            S('player', 'You want to know where I stand? Ask your sister\u2019s son. He found out on the holmgang cloak at Yule.', 'angry', NOR),
            S('player', 'Oh. That\u2019s right. You can\u2019t.', 'angry', NOR),
            CS([
              { bg: 'jorvik_thing', fx: 'embers', camera: 'shake', sfx: 'shield_hit',
                caption: 'Bjarki\u2019s brothers come for the rope with their hands on their axes. It takes six of Arnbjorn\u2019s hearth-men to hold them back.' },
              { closeup: { id: 'bjarki_brother', mood: 'angry' }, who: 'bjarki_brother', name: BROTHER, mood: 'angry', lang: 'norse',
                text: 'Outside the bands, Saxon! OUTSIDE THE BANDS!' },
              { closeup: { id: 'hrolf', mood: 'neutral' },
                caption: 'Hrolf does not move. He does not need to. He has the look of a man who has just been handed a gift.' }
            ]),
            B('jorvik_thing', 'embers', 'drift'),
            N('The hard men of the Army bang their shields for you, because it was a cruel thing and a brave thing, and the Army loves both. Sigtrygg\u2019s crews do not bang their shields at all.'),
            T('Eydis isn\u2019t cheering. She\u2019s looking at me like she doesn\u2019t know who I am. Neither do I, right now.')
          ] },
        { text: '“Ask Bjarki. I stood over him with a blade, and let him walk away.”',
          if: { flag: 'bjarki_spared' },
          effects: { kin: 3, flag: 'ch4_stood_with_sigtrygg' },
          then: [
            S('player', 'Ask Bjarki. He\u2019s standing right behind you. I stood over him at Yule with a blade at his throat, and the law gave him to me, and I let him walk away.', 'neutral', NOR),
            S('player', 'That\u2019s where I stand, Hrolf. Over your nephew. Being merciful.', 'neutral', NOR),
            N('Every head turns to Bjarki. Bjarki goes the colour of a boiled crab. Hrolf\u2019s face does not change at all, which is how you know you have hurt him.'),
            S('hrolf', 'Merciful. Yes. That\u2019s a Saxon word. We don\u2019t have one for it.', 'neutral', NOR)
          ] }
      ]),

      /* ---- conclusion ---- */
      S('arnbjorn', 'Enough. You have the stone, Ulfr Sigtryggsson. Finish it. What do you say to the Thing?', 'neutral', NOR),
      C('This is the last thing you will say at the stone. What does Sigtrygg\u2019s son tell the Great Army?', [
        { text: '“Send the war-arrow south.” (Argue for war.)',
          effects: { army: 10, flag: 'argued_for_war' },
          then: [
            S('player', 'So I say: send the war-arrow south. If Wessex has to be fought, fight it now, while it\u2019s still learning to build walls, and fight it hard, and fight it before the harvest.', 'neutral', NOR),
            IF({ flag: 'ch4_open_peace' }, [
              N('A confused roar. You began by counting the cost and ended by paying it. Hrolf throws back his head and laughs.'),
              S('hrolf', 'He changes sides in the middle of a speech! A true Saxon!', 'smile', NOR),
              T('I started out saying what I believed, and ended up saying what they wanted. I felt the field pulling at me like a tide, and I let it.')
            ], [
              N('The roar comes up off the field and hits you like a wave. Men you do not know are shouting your name. *Ulfr! Ulfr!* The Danish name. Your name.'),
              T('They\u2019re cheering. For me. For the Saxon who told them how to beat the Saxons. It feels like mead and it feels like poison, both at once.')
            ]),
            E({ name: -1 })
          ] },
        { text: '“Keep the arrow in its quiver this summer.” (Argue against war.)',
          effects: { army: -10, kin: 5, flag: 'argued_against_war' },
          then: [
            S('player', 'So I say: keep the arrow in its quiver this summer. Get the harvest in. Build halls, not graves. Wessex will still be there next year, and so will we, which is more than I can promise if we go.', 'neutral', NOR),
            IF({ flag: 'ch4_open_war' }, [
              N('A stunned silence. You began by telling them how to win and ended by telling them not to try. Somebody laughs uncertainly, and stops.'),
              S('hrolf', 'He sharpens the axe and then won\u2019t swing it. Is that how Saxons fight? It explains a great deal.', 'smile', NOR),
              T('I told them how it could be done. Then I looked at their faces while they listened, and I saw farms burning in every one of them.')
            ], [
              N('Jeers, mostly. Hrolf\u2019s side of the field howls. But under the howling there is another sound: Sigtrygg\u2019s crews, and Hauk\u2019s settlers, and old men with Saxon wives, banging their shields. More of them than you expected.'),
              T('Not enough. It\u2019s never going to be enough. But they heard it. Somebody had to say it out loud.')
            ]),
            E({ name: 1 })
          ] },
        { text: '“I’ve said what I know. The rest is for jarls to weigh.” (Take no side.)',
          effects: { flag: 'ch4_thing_silent' },
          then: [
            S('player', 'I\u2019ve told you what I know. I\u2019m not a jarl. I\u2019m a man who speaks two tongues. The rest is for you to weigh.', 'neutral', NOR),
            S('arnbjorn', 'Hm. A careful answer. Your father\u2019s son.', 'neutral', NOR),
            S('hrolf', 'Which father?', 'smile', NOR),
            N('A few men laugh. Most do not understand the joke. You do. So does Sigtrygg.'),
            T('*Which father.* He\u2019s never said it out loud before. In front of everyone. Like he\u2019s testing whether the ice will hold.')
          ] }
      ]),
      N('You walk back to Sigtrygg\u2019s banner. Thirty paces. It feels like a mile again, but in the other direction.'),
      G('ch4_vote')
    ],

    /* Staying silent at the stone. */
    ch4_silent: [
      B('jorvik_thing', 'embers', 'drift'),
      E({ flag: 'ch4_thing_silent' }),
      S('player', 'My father has spoken for our house. I have nothing to add to what Sigtrygg the Grey has said.', 'neutral', NOR),
      N('A murmur goes round the field: half surprise, half contempt. Arnbjorn raises his white eyebrows.'),
      S('arnbjorn', 'A man who won\u2019t speak at a Thing either has nothing to say, or too much. I wonder which you are.', 'neutral', NOR),
      S('hrolf', 'The pup\u2019s lost his tongue. Perhaps he left it at Haldwick.', 'smile', NOR),
      N('Laughter, from Hrolf\u2019s ships. And from no one else. Most of the field does not know what Haldwick is. The ones who do have gone quiet.'),
      CS([
        { closeup: { id: 'hrolf', mood: 'smile', detail: 'eyes' }, sfx: 'heartbeat',
          caption: '*Haldwick.* Said out loud, at the Spear-Thing, in front of the whole Great Army. As if it were a joke.' },
        { bg: 'memory_flash', fade: 'white',
          caption: 'Rushes on a hall floor. Boots. Blood running in the cracks between the flagstones. A voice saying *Our friend paid for the whole litter.*' }
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      T('He\u2019s testing me. He wants to see if I flinch when he says it. Fifteen years, and he still wants to know if the boy under the table remembers.'),
      C('Hrolf is waiting to see what you do.', [
        { text: '(Say nothing. Walk back to the banner.)',
          then: [
            N('You turn your back on the stone and on Hrolf, and walk back to Sigtrygg\u2019s banner without a word. Sigtrygg puts a hand on your shoulder as you pass, and leaves it there.'),
            S('sigtrygg', 'Good. That was well done. A man who doesn\u2019t answer Hrolf gives him nothing to hold.', 'neutral', NOR),
            E({ bond: { sigtrygg: 1 } })
          ] },
        { text: '“I left a great many things at Haldwick, Hrolf. So did you.”',
          effects: { name: 1, flag: 'ch4_turned_on_hrolf' },
          then: [
            S('player', 'I left a great many things at Haldwick, Hrolf. So did you.', 'neutral', NOR),
            N('It is very quiet. Hrolf looks at you for a long time. Then he smiles, and nods, as if you had answered a question he had been asking for years.'),
            T('I shouldn\u2019t have said that. I don\u2019t even know what I meant by it. But he did. He knew exactly what I meant.')
          ] }
      ]),
      G('ch4_vote')
    ],

    /* =================================================================== THE VOTE */
    ch4_vote: [
      B('jorvik_thing', 'embers', 'zoomOut'),
      M('ritual'),
      N('Two more men speak at the stone: a jarl from the Humber who wants Wessex, and a jarl from the Tees who wants Wessex more. Nobody else wants to follow you. Then Arnbjorn raises his gold-heavy arms.'),
      S('arnbjorn', 'The stone has spoken. Now the spears. Ottar, the words.', 'neutral', NOR),
      AS('dane_warrior', OTTAR, 'Let all free men who would carry the war-arrow south, into Wessex, this summer, make the weapon-sound!', 'neutral', NOR),
      CS([
        { bg: 'jorvik_thing', fx: 'dust', camera: 'shake', sfx: 'shield_hit',
          caption: 'It starts with Hrolf\u2019s ships: spear-shafts slammed against shield-rims, once, together.' },
        { bg: 'jorvik_thing', fx: 'dust', camera: 'shake', sfx: 'shield_hit',
          caption: 'Then twice. Then the whole field takes it up, thousands of shafts on thousands of shields, and the sound of it is like the sky being beaten with a hammer.' },
        { bg: 'jorvik_thing', fx: 'dust', camera: 'zoomOut', sfx: 'drum',
          caption: 'Crows go up off the walls of Jorvik in a black cloud. Horses scream in the water-meadow. The ground shakes under your feet.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral' },
          caption: 'Sigtrygg stands with his spear grounded, its butt in the grass, and does not move.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' },
          caption: 'Across the field, Hrolf turns his head and looks at him. Just looks. For a long moment.' },
        { closeup: { id: 'sigtrygg', mood: 'sad' }, sfx: 'shield_hit',
          caption: 'And Sigtrygg the Grey lifts his spear, and brings it down on his shield with the rest. Once. Hard. Without looking at anyone.' }
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      T('He spoke against it. He stood at the stone and told them to count the cost. And then Hrolf looked at him, and he voted for it.'),
      T('What does Hrolf have that can make Sigtrygg the Grey do anything?'),
      AS('dane_warrior', OTTAR, 'Let all free men who would keep the arrow in its quiver, and stay in Northumbria this summer, make the weapon-sound!', 'neutral', NOR),
      IF({ flag: 'argued_against_war' }, [
        CS([
          { bg: 'jorvik_thing', fx: 'dust', camera: 'panLeft', sfx: 'shield_hit',
            caption: 'A clash. Thinner. Ragged. But longer and louder than anyone on the field expected: Hauk\u2019s settlers, the old men with Saxon wives, the farmers from the Derwent. Your words, in their spears.' },
          { closeup: { id: 'arnbjorn', mood: 'neutral' },
            caption: 'Arnbjorn listens to it with his head on one side, like a man listening to rain on a roof and wondering whether it will hold. Then he looks across the field at you.' }
        ])
      ], [
        CS([
          { bg: 'jorvik_thing', fx: 'dust', camera: 'panLeft', sfx: 'shield_hit',
            caption: 'A clash. Thin. Scattered. Hauk Barley-Beard bangs his shield as if he means to break it, and a few hundred men with him. It dies away into jeers.' }
        ])
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      S('arnbjorn', 'The Thing has spoken. The war-arrow goes south.', 'neutral', NOR),
      S('arnbjorn', 'We march at the new moon. Every jarl brings every man. We go down the old road to the Trent, and over it, and into Wessex by the Mercian border, and we find the West Saxon king, and we see how well he prays.', 'neutral', NOR),
      CS([
        { bg: 'jorvik_thing', fx: 'embers', camera: 'shake', sfx: 'cheer', music: 'battle',
          caption: 'The roar that follows does not stop for a long time. Men are lifting Hrolf onto their shoulders. Hrolf allows it, the way a mountain allows snow.' },
        { bg: 'jorvik_thing', fx: 'embers', camera: 'drift', fade: 'out',
          caption: 'And above the field, as the sun goes down behind the walls, the smoke of a thousand fires turns red.' }
      ]),
      E({ quest: { id: 'ch4_thing', title: 'The Spear-Thing', status: 'done',
        text: 'The Great Army voted at the Spear-Thing in Jorvik to take the war-arrow south into Wessex. Hrolf spoke for war, Sigtrygg for caution. Then Hrolf looked at Sigtrygg, and Sigtrygg voted for war.' } }),
      G('ch4_after_thing')
    ],

    /* =================================================================== AFTER THE THING */
    ch4_after_thing: [
      B('jorvik_thing', 'embers', 'drift'),
      A('crowd'),
      M('feast'),
      N('The Thing breaks up into the night, and the night turns into a feast. Barrels are broached on every tongue of the river. Hrolf has roasted three oxen and is giving the meat away to anyone who comes to his fires.'),
      N('Sigtrygg finds you at the edge of the meadow.'),
      IF({ flag: 'argued_against_war' }, [
        S('sigtrygg', 'You said what I couldn\u2019t say without sounding old.', 'neutral', NOR),
        S('sigtrygg', 'It was well spoken. It was a stupid thing to do. Hrolf will remember every word. I\u2019m proud of you.', 'sad', NOR),
        E({ bond: { sigtrygg: 1 } })
      ]),
      IF({ flag: 'argued_for_war' }, [
        S('sigtrygg', 'You gave them what they wanted. You gave it to them well. They\u2019ll be singing your name at the fires tonight.', 'neutral', NOR),
        S('sigtrygg', 'Hrolf will remember that you helped him. I\u2019d rather he didn\u2019t remember you at all.', 'sad', NOR)
      ]),
      IF({ flag: 'ch4_thing_silent' }, [
        S('sigtrygg', 'Wise. Or frightened. At a Thing, the two look the same from the outside.', 'neutral', NOR),
        S('sigtrygg', 'Don\u2019t tell me which it was. I\u2019d rather not know.', 'smile', NOR)
      ]),
      C('Sigtrygg is looking at the fires of Hrolf\u2019s camp.', [
        { text: '“You spoke against the war. Then you voted for it. Why?”',
          then: [
            N('His face closes like a door.'),
            S('sigtrygg', 'A jarl who votes alone against the whole Army doesn\u2019t stay a jarl long. You\u2019ll learn that.', 'neutral', NOR),
            S('player', 'Hrolf looked at you.', 'neutral', NOR),
            S('sigtrygg', 'Hrolf looks at everyone. It\u2019s what he does with his one eye.', 'angry', NOR),
            N('He turns away. Then he turns back.'),
            S('sigtrygg', 'There are debts between men like Hrolf and me, Ulfr, that are older than you are. Leave them be. They\u2019re not yours to pay.', 'sad', NOR),
            T('Older than me. I\u2019m twenty-three. What happened twenty-three years ago? Or fifteen?')
          ] },
        { text: '“Will you fight in Wessex?”',
          then: [
            S('sigtrygg', 'I\u2019ll fight wherever the Army goes. That\u2019s what the arrow means. A man who cuts his mark on it and then stays home is a man with no mark at all.', 'neutral', NOR),
            S('sigtrygg', 'Stay near me in the wall. Near me, or near your sister. Not near Hrolf\u2019s men.', 'neutral', NOR),
            S('player', 'Why not near Hrolf\u2019s men?', 'neutral', NOR),
            S('sigtrygg', 'Because they smell.', 'smile', NOR),
            N('It is a joke. He does not smile when he makes it.')
          ] },
        { text: '(Say nothing. Stand beside him.)',
          effects: { bond: { sigtrygg: 1 } },
          then: [
            N('You stand beside him in the dark and say nothing, the way you used to stand beside him on the steading\u2019s jetty when you were twelve, watching the boats come in.'),
            N('After a while he puts his big scarred hand on the back of your neck and squeezes it, once, and lets go.')
          ] }
      ]),
      N('On your way back through the camp, a thrall in Arnbjorn\u2019s colours finds you and touches your arm. The jarl wants a word.'),
      B('jorvik_thing', 'embers', 'zoomIn'),
      N('Arnbjorn sits in front of his tent on a carved chair that his thralls carry everywhere for him, with a cup of Rhenish wine and a fur over his knees in the middle of summer. He waves you to the grass.'),
      IF({ flag: 'argued_for_war' }, [
        S('arnbjorn', 'You speak well for a young man. Most young men think speaking is shouting. You spoke like a man selling a horse he knew was sound.', 'neutral', NOR),
        S('arnbjorn', 'A man who speaks both tongues is worth a ship in a war like this. Here.', 'neutral', NOR),
        N('He slides a gold-and-silver arm-ring off his wrist, one of twenty, and tosses it to you. It is heavy, and warm from his skin.'),
        E({ silver: 10, army: 3, flag: 'ch4_arnbjorn_ring' }),
        S('arnbjorn', 'When we\u2019re in Wessex I\u2019ll want you near me, to tell me what the Saxons are shouting. Don\u2019t get killed before then.', 'smile', NOR)
      ]),
      IF({ flag: 'argued_against_war' }, [
        S('arnbjorn', 'You spoke against the Thing. At the stone. With Hrolf Bone-Breaker watching. That\u2019s either brave or mad, and at your age I couldn\u2019t tell the difference either.', 'neutral', NOR),
        S('arnbjorn', 'I\u2019ll tell you a secret. I agreed with half of it. But an old jarl doesn\u2019t stand against the whole Army. An old jarl waits, and when the young men have bled enough, he says, “Perhaps we should talk now.”', 'neutral', NOR),
        S('arnbjorn', 'If we both live through Wessex, come and find me. I\u2019ll have need of men who can count the cost.', 'neutral', NOR),
        E({ flag: 'ch4_arnbjorn_respect', kin: 2 })
      ]),
      IF({ flag: 'ch4_thing_silent' }, [
        S('arnbjorn', 'I called you to the stone to hear what the Saxons are, and you gave me nothing. I\u2019m old. I don\u2019t like being given nothing.', 'neutral', NOR),
        S('arnbjorn', 'But I\u2019ve watched you tonight. You\u2019re not a fool. A man who isn\u2019t a fool and won\u2019t speak usually knows something he\u2019s afraid to say.', 'neutral', NOR),
        S('arnbjorn', 'When you\u2019re ready to say it, I\u2019m not hard to find. I\u2019m the one with all the gold.', 'smile', NOR)
      ]),
      IF({ any: [{ flag: 'ch4_hinted_traitors' }, { flag: 'ch4_turned_on_hrolf' }] }, [
        S('arnbjorn', 'And Ulfr. You made Hrolf go quiet tonight. I\u2019ve known him twenty years. I\u2019ve seen him go quiet four times. Two of those men are dead.', 'neutral', NOR),
        S('arnbjorn', 'Sleep with your back to a wall.', 'neutral', NOR)
      ]),
      T('The Saxon who speaks at the Danish Thing. The Dane who knows what Saxons are. Every man here wants to use me for something. Not one of them knows what I\u2019m for.'),
      G('ch4_night')
    ],

    /* =================================================================== NIGHT: HROLF SLIPS AWAY */
    ch4_night: [
      B('jorvik_thing', 'embers', 'drift'),
      A('fire'),
      M('feast'),
      N('Late. The feast has reached the stage where men are wrestling in the ashes and losing their boots and swearing eternal brotherhood to strangers. Somebody is singing about a giantess. Somebody else is being sick into the river with great feeling.'),
      IF({ flag: 'argued_for_war' }, [
        N('Twice, men you do not know come up and slap you on the back and push cups into your hand. *The Saxon who told us how to beat the Saxons!* You drink what you have to and pour the rest into the grass.')
      ]),
      IF({ flag: 'argued_against_war' }, [
        N('Twice, men you do not know walk past Sigtrygg\u2019s fire and spit into it. Once, an old warrior with a Saxon wife sits down beside you without a word, drinks a cup of ale in silence, grips your shoulder, and goes away again.')
      ]),
      N('Eydis is at the next fire, arm-wrestling a Humber man twice her size for a silver ring. She is winning. She is also cheating. Nobody has noticed.'),
      N('You are watching her when you see it. Across the meadow, in the red light of Hrolf\u2019s ox-fires.'),
      CS([
        { bg: 'jorvik_thing', fx: 'embers', camera: 'zoomIn', sfx: 'heartbeat', music: 'tension',
          caption: 'Hrolf rises from his place at the fire. He hands his cup to one of his men, and says something, and the man laughs.' },
        { closeup: { id: 'hrolf', mood: 'neutral' },
          caption: 'Then he does something you have never once seen him do in fifteen years. He takes off the bearskin.' },
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'panLeft',
          caption: 'Under it, a plain brown cloak, the kind any farmer wears to market. He pulls the hood up. He walks out of the firelight, alone, with no rings on his arms, toward the black shapes of the Roman ruins behind the camp.' },
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'drift',
          caption: 'A few heartbeats later, two of his hearth-men get up from the fire, one after the other, casually, and wander off in the same direction. Not with him. After him. Watching his back.' }
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      IF({ flag: 'ch4_met_cenwulf_jorvik' }, [
        T('*He went into the city yesterday without his bearskin. Plain cloak, no rings, no men.* Cenwulf saw it too. And now again. Hrolf Bone-Breaker, going to meet someone he doesn\u2019t want the Army to see.')
      ]),
      IF({ flag: 'ch4_saw_messenger' }, [
        T('The baker\u2019s boy. The scrap of parchment in the bread. Somebody sent for him, and he\u2019s going.')
      ]),
      T('Sigtrygg told me to stay away from Hrolf tonight. He\u2019s told me to stay away from Hrolf all my life.'),
      C('Hrolf\u2019s brown cloak is disappearing into the dark between the ruins.', [
        { text: 'Follow him.',
          goto: 'ch4_follow' },
        { text: 'Let him go. It isn’t your business.',
          then: [
            N('You sit back down. You pick up your cup. You look at the fire.'),
            T('A Saxon in a hood at the postern. A ring on a gate-bar. Hrolf\u2019s boots on the rushes. *Our friend paid for the whole litter.*'),
            T('Fifteen years I\u2019ve let it go. Every night I\u2019ve let it go, and every night it comes back.'),
            N('The cup goes down in the grass. You are on your feet before you know you have decided.'),
            T('...No. Not this time.')
          ],
          goto: 'ch4_follow' }
      ]),
      G('ch4_follow')
    ],

    ch4_follow: [
      B('jorvik_thing', 'embers', 'drift'),
      A('night'),
      M('tension'),
      N('You stand at the edge of the firelight with your heart going like a war-drum. Behind you, at the next fire, Eydis slams a Humber man\u2019s hand down on a barrel-head and howls in triumph.'),
      C('Eydis is right there. She would come if you asked. She would also ask why.', [
        { text: 'Take Eydis. She can keep watch at the edge of the ruins.',
          hint: 'Eydis will keep watch, and she will know',
          effects: { bond: { eydis: 1 }, flag: 'ch4_eydis_came' },
          then: [
            N('You catch her eye across the fire and tip your head toward the dark. She is beside you before her opponent has finished swearing, with the silver ring on her thumb and her seax already loose in its sheath.'),
            S('eydis', 'Where are we going? Tell me it\u2019s somewhere stupid.', 'smile', NOR),
            S('player', 'Hrolf just walked into the ruins alone, in a farmer\u2019s cloak, with two of his men trailing him. I want to know why.', 'neutral', NOR),
            N('The grin goes off her face like a candle snuffed.'),
            S('eydis', 'That\u2019s very stupid. I love it. What do I do?', 'neutral', NOR),
            S('player', 'Stay at the edge, by the fallen columns. If his men come back this way, or anyone else does, make a noise. Any noise.', 'neutral', NOR),
            S('eydis', 'And if you don\u2019t come out?', 'neutral', NOR),
            S('player', 'Then come in and get me.', 'neutral', NOR),
            S('eydis', 'Gods. You\u2019re worse than me.', 'smile', NOR),
            T('Two of us are louder than one. But if I\u2019m caught in there, there\u2019s nobody I\u2019d rather have outside.')
          ] },
        { text: 'Go alone. One man in the dark is quieter than two.',
          hint: 'Quieter',
          then: [
            N('You leave her to her arm-wrestling. She does not see you go. Nobody does.'),
            T('Alone, then. The way I\u2019ve always been, in this. The only one at Haldwick who saw the gate. The only one in Jorvik who\u2019d understand what Hrolf says to a Saxon.')
          ] }
      ]),
      N('Behind the camp, the ground climbs into nettles and broken stone. The Romans built here, and the Romans left, and four hundred years have pulled their walls down to the height of a man\u2019s chest. Nobody comes here at night. The Danes say the dead legions still march in the ruins when the moon is up.'),
      N('You are wearing your mail. It is good mail, Sigtrygg\u2019s gift on your eighteenth birthday, and it is the best thing you own, and it whispers when you walk. Every ring against every ring. In the silence of the ruins, it will sound like a waterfall.'),
      IF({ flag: 'ch3_mail_off' }, [
        T('At the pen, the night I went for Cenwulf, I left it off. I was cold, and I was quiet, and I was glad of both.')
      ]),
      IF({ flag: 'ch3_mail_on' }, [
        T('At the pen, the night I went for Cenwulf, I kept it on. Every step sang. I swore I\u2019d never do that again.')
      ]),
      C('Your mail, or the plain wool tunic underneath it?', [
        { text: 'Strip to wool. Quiet as a shadow.',
          hint: 'Wool is quieter; guards hear you less',
          effects: { flag: 'ch4_wore_wool' },
          then: [
            N('You drag the mail over your head in the shadow of a broken wall and roll it up in your cloak and push it under a fallen column. The night air goes straight through your tunic. You feel naked, and very light.'),
            T('If Hrolf\u2019s men find me now, it\u2019ll be a seax against two axes in a wool shirt. Better they don\u2019t find me.')
          ] },
        { text: 'Keep the mail. If it comes to blades, you’ll want it.',
          hint: 'Mail is louder; guards hear you more',
          effects: { flag: 'ch4_wore_mail' },
          then: [
            N('You keep it on. You tuck the skirt of it into your belt and hold your sword-arm still against your side to quiet the rings, and it helps, a little.'),
            T('If they find me, at least they\u2019ll have to work for it.')
          ] }
      ]),
      CS([
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'drift', fade: 'black', ambient: 'night',
          caption: 'The ruins. Moonlight on old stone. Nettles to the waist. Somewhere an owl.' },
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'zoomIn',
          caption: 'Ahead, the old bathhouse: four walls and no roof, and a lantern burning inside, throwing a yellow square of light onto the broken plaster. Two voices. Low.' },
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'panRight', sfx: 'footstep',
          caption: 'And between you and the light, moving slowly among the columns: the two hearth-men, with their hands on their axes, walking the ruins like dogs walking a fence.' }
      ]),
      IF({ flag: 'ch4_wore_mail' }, [bathhouse('mail')], [bathhouse('wool')]),
      G('ch4_dawn')
    ],

    /* =================================================================== SUCCESS: THE FULL REVEAL */
    ch4_reveal: [
      B('jorvik_night_ruins', 'fog', 'zoomIn'),
      A('night'),
      M('tension'),
      E({ flags: { knows_osric_traitor: true, heard_finish_it: true, ch4_heard_about_boy: true, ch4_heard_wessex: true } }),
      N('*Finish what we began.*'),
      N('The words hang in the ruined room like smoke. You are pressed against the cracked plaster on the outside of the bathhouse wall, so close you can hear the lantern\u2019s flame fluttering on the other side.'),
      N('Through the crack, a hand\u2019s breadth wide, you can see a slice of the room: Hrolf\u2019s shoulder in the brown cloak; the lantern on a broken column; and the hooded man, tall, with his back half to you, a heavy purse no longer in his hand.'),
      N('He is sweating. It is a close night, and the hood is thick wool, and he is a man used to silk. He puts up both hands, and pushes the hood back off his head, and wipes his face with his sleeve.'),
      CS([
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'zoomIn', sfx: 'heartbeat', music: 'none',
          caption: 'Lantern light. A tall man in his fifties. Handsome. Grey at the temples. A neat, greying beard, trimmed by somebody who is paid to do nothing else.' },
        { closeup: { id: 'osric', mood: 'neutral' }, sfx: 'heartbeat', duration: 4200,
          caption: 'Fifteen years older. A little heavier. The same face that smiled at every guest at the feast in Haldwick, and remembered every name.' },
        { closeup: { id: 'ulfr', mood: 'shock', detail: 'eyes' }, sfx: 'heartbeat',
          caption: 'Osric.' },
        { closeup: { id: 'osric', mood: 'neutral', detail: 'ring' }, sfx: 'heartbeat', duration: 4500,
          caption: 'He lowers his hand from his face. On his finger, in the lantern light: a silver ring, worked into the shape of a boar\u2019s head.' },
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: 'The postern. Moonlight. A hooded man\u2019s hand on the oak bar. A glint of silver. The bar lifting out of its brackets, slow, with all the time in the world.' },
        { bg: 'memory_flash', fade: 'white',
          caption: 'The feast. The same hand tightening on a silver cup while Father said *never in my seat*. The same ring, cold against your nose. *Grow tall, little nephew.*' },
        { bg: 'haldwick_hall_burning', fx: 'embers', camera: 'shake', fade: 'red', sfx: 'scream',
          caption: 'The hall burning. Father on the rushes. Hrolf\u2019s boots. *Our friend paid for the whole litter.*' },
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'zoomIn', fade: 'black', sfx: 'heartbeat',
          caption: 'Our friend.' }
      ]),
      B('jorvik_night_ruins', 'fog', 'drift'),
      E({ codex: 'osric' }),
      T('It was him. It was always him. I knew it. I\u2019ve known it since I was eight years old, under the table, and I let a grey-bearded Dane tell me children dream.'),
      N('Inside, Osric is still talking. You cannot stop listening. You cannot breathe.'),
      S('osric', 'Fifteen years I have been the grieving brother, Hrolf. Do you know how *tiring* that is? To weep on cue at every Winterfylleth mass, in front of the bishop, in front of the whole shire?', 'neutral', ENG),
      S('hrolf', 'You weep well. I\u2019ve heard.', 'neutral', ENG),
      S('osric', 'I weep beautifully. I had a candle made for the boy the size of a ship\u2019s mast. The girl lights it every year on the anniversary. She cries. I hold her hand. It\u2019s very moving.', 'smile', ENG),
      IF({ flag: 'knows_leofrun_alive' }, [
        T('Leofrun. He means Leofrun. My sister lights a candle for me every year, and the man who paid for my death holds her hand while she does it.')
      ], [
        T('The girl. What girl? A girl who lights a candle for *the boy*. For me?')
      ]),
      S('hrolf', 'And if the pup comes south with the Army? He will. Sigtrygg takes him everywhere, like a dog.', 'neutral', ENG),
      S('osric', 'Then the pup dies in Wessex, in a shield-wall, a Dane among Danes. Nobody will ask why. Nobody will even know his name. Battles are so... *convenient*.', 'smile', ENG),
      S('hrolf', 'Battles are.', 'neutral', ENG),
      N('Osric pulls the hood back up over his face. He is a shape again. A hooded man in a ruined room.'),
      S('osric', 'God keep you, Hrolf.', 'neutral', ENG),
      S('hrolf', 'Keep your god.', 'neutral', ENG),
      N('He comes out of the bathhouse door on the far side, three paces from the end of your wall, and stops to let his eyes get used to the dark. He is close enough that you could reach out and touch the hem of his cloak.'),
      N('Your seax is on your hip. Your hand is on your seax. You do not remember putting it there.'),
      C('Osric is three paces away, alone, in the dark, with his back to you.', [
        { text: 'Go for him. Now.',
          effects: { name: 1, flag: 'ch4_reached_for_seax' },
          then: [
            N('The seax comes out of its sheath without a sound. You come up off the wall.'),
            CS([
              { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'shake', sfx: 'footstep',
                caption: 'A torch swings round the corner of the ruin. One of Hrolf\u2019s hearth-men, walking his round. The light passes over the wall where you were crouching a heartbeat ago.' },
              { closeup: { id: 'ulfr', mood: 'angry', detail: 'eyes' }, sfx: 'heartbeat',
                caption: 'You drop flat into the nettles. The torchlight slides over your back, and on, and away.' }
            ]),
            B('jorvik_night_ruins', 'fog', 'drift'),
            N('When you lift your head, Osric is gone. Just a brown shape far off between the columns, going toward the city gate with two Saxon servants who have come out of the dark to meet him.'),
            T('One more step and I\u2019d have had him. One more step and Hrolf\u2019s man would have had me, and I\u2019d be in the river by morning, and nobody would ever know why.'),
            T('Not like this. Not in the dark, with a knife, like him. When I kill Osric, he\u2019s going to see my face, and know my name. My real one.')
          ] },
        { text: 'Stay still. Watch. Remember.',
          effects: { flag: 'ch4_stayed_still' },
          then: [
            N('You do not move. You do not breathe. You watch him the way you would watch a snake on a path.'),
            N('Osric shakes out his cloak, and settles his hood, and walks away between the columns toward the city gate, where two Saxon servants come out of the dark to meet him with a horse. He does not hurry. He has never needed to hurry.'),
            T('I watched him go. The way I watched him at the postern. Eight years old and twenty-three, and both times I let him walk away into the dark.'),
            T('But this time I know his name. And he doesn\u2019t know I\u2019m alive. Not really. Not *awake*.')
          ] }
      ]),
      N('Inside the bathhouse, Hrolf is alone. He weighs the purse in his hand. Then he picks up the lantern, and blows it out, and in the sudden dark you hear him speak, to nobody, in Norse.'),
      CS([
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'zoomIn', fade: 'black', sfx: 'heartbeat',
          caption: 'Darkness. The smell of a snuffed wick. One heavy footstep on old Roman stone.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' }, who: 'hrolf', mood: 'neutral', lang: 'norse',
          text: '\u201CFinish it.\u201D As if I hadn\u2019t meant to fifteen years ago.' },
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'drift', sfx: 'footstep',
          caption: 'He spits on the floor of the bathhouse, and walks out into the ruins, and his two hearth-men fall in behind him out of the dark, and they are gone.' }
      ]),
      B('jorvik_night_ruins', 'fog', 'drift'),
      T('*As if I hadn\u2019t meant to.* He meant to kill me under the table. Sigtrygg stopped him. Fifteen years he\u2019s been waiting for another chance.'),
      T('And Osric just paid him for it.'),
      N('You stay in the nettles a long time after the footsteps have gone. Your hands will not stop shaking. You look down at the left one, at the white scar across the palm, and make a fist over it until the shaking stops.'),
      IF({ flag: 'ch4_eydis_came' }, [
        N('At the fallen columns, Eydis is crouched in the shadow with her seax drawn. She sees your face as you come out of the dark, and stands up slowly.'),
        S('eydis', 'Hrolf came out. I didn\u2019t make a noise; he didn\u2019t see me. Then a Saxon went past with two servants and a horse. A tall one. Rich boots.', 'neutral', NOR),
        S('eydis', 'Ulfr. What is it? You look like you\u2019ve seen a draugr.', 'shock', NOR),
        S('player', 'I have.', 'neutral', NOR),
        N('She waits. You cannot say it. Not yet. Not here.'),
        S('eydis', '...Tell me at dawn. Tonight you look like you\u2019re going to be sick on my boots.', 'neutral', NOR),
        N('She puts her arm through yours, the way she did when you were children and you had the nightmares, and walks you back to the fires.')
      ], [
        N('You find your way back to the camp the long way round, through the horse-lines, where nobody will see your face. Behind you, the ruins are silent. Ahead, the fires are burning low and men are singing.'),
        N('You sit down by Sigtrygg\u2019s fire, where everyone is asleep, and look into the embers, and do not sleep at all.')
      ]),
      G('ch4_dawn')
    ],

    /* =================================================================== PARTIAL: SEEN, BUT HE SAW THE FACE */
    ch4_partial: [
      B('jorvik_night_ruins', 'fog', 'shake'),
      A('night'),
      M('tension'),
      E({ flag: 'knows_osric_traitor' }),
      N('A shout. *There! By the wall!* A torch swings round the end of the ruin and the light falls full on you.'),
      CS([
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'shake', sfx: 'scream',
          caption: 'Inside the bathhouse, the hooded man whirls toward the noise, and his hood catches on the corner of the broken column and is dragged back off his head.' },
        { closeup: { id: 'osric', mood: 'shock' }, sfx: 'heartbeat', duration: 3600,
          caption: 'One heartbeat. Lantern light, through the crack, on a face you have not seen in fifteen years. Handsome. Grey at the temples. Frightened.' },
        { closeup: { id: 'osric', mood: 'shock', detail: 'ring' }, sfx: 'heartbeat',
          caption: 'His hand flies up to drag the hood back. On it, a silver ring. A boar\u2019s head.' },
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: 'The postern. Moonlight on the same hand. The bar lifting.' },
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'shake', fade: 'black', sfx: 'footstep',
          caption: 'Then you are running.' }
      ]),
      B('jorvik_night_ruins', 'fog', 'shake'),
      N('Over the low wall. Through the nettles. A spear-butt cracks against the stone where your head was. You go down a slope of rubble on your back, and come up running, and the dark swallows you.'),
      S('hrolf', 'FIND HIM! Whoever it is, I want him in the river before the sun\u2019s up!', 'angry', NOR),
      N('Torches behind you, spreading out through the ruins. But the ruins are a maze, and Hrolf\u2019s men have been drinking since noon, and you are not.'),
      IF({ flag: 'ch4_eydis_came' }, [
        N('At the fallen columns a hand shoots out of the shadow and drags you down behind the stone. Eydis. She claps her other hand over your mouth, and the two of you lie flat in the nettles while three torches go crashing past a spear\u2019s length away.'),
        S('eydis', '...You said make a noise if anyone came. Everyone came, Ulfr. *Everyone.*', 'angry', NOR),
        N('She waits until the torches have gone off toward the river. Then she hauls you up by your belt and you run, bent double, back to the fires.')
      ], [
        N('You come out of the ruins at the back of the horse-lines, and walk the last hundred paces to Sigtrygg\u2019s fire slowly, like a man coming back from a piss, with your heart trying to climb out through your teeth.')
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      A('fire'),
      T('I saw his face. One heartbeat. It was enough. It was enough.'),
      T('Osric. My uncle. My father\u2019s brother. Here in Jorvik, in a hood, in the dark, paying Hrolf Bone-Breaker in silver.'),
      IF({ flag: 'ch4_heard_about_boy' }, [
        T('*The boy. Sigtrygg\u2019s pet. Does he remember?* He asked about me. He paid Hrolf, and then he asked about me.'),
        T('*He remembers nothing,* Hrolf said. He was wrong.')
      ], [
        IF({ flag: 'ch4_heard_wessex' }, [
          T('*Keep your raiders away from my lands. Take Wessex if you can. I\u2019ll send word of the king\u2019s movements.* He\u2019s selling Wessex to the Army. And Hrolf asked about *the other thing*, and I never heard what it was.')
        ], [
          T('*You\u2019re paying. I\u2019m never late for the man paying.* Paying for what? I didn\u2019t hear the rest. I\u2019ll never know what the rest was.')
        ])
      ]),
      T('But I know who opened the postern. I know whose silver bought Haldwick. I know it the way I know my own scar.'),
      N('Far off, in the ruins, the torches go on searching for a long time.'),
      G('ch4_dawn')
    ],

    /* =================================================================== CAUGHT: ONLY THE RING */
    ch4_caught: [
      B('jorvik_night_ruins', 'fog', 'shake'),
      A('night'),
      M('battle'),
      E({ flags: { ch4_hrolf_suspects: true, ch4_saw_ring_only: true } }),
      N('A hand closes on the back of your collar like a trap. Hrolf\u2019s man has come round the wall behind you without a sound, and he has you.'),
      AS('dane_warrior', GRIM, 'Got you, rat. Let\u2019s see your face.', 'angry', NOR),
      CS([
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'shake', sfx: 'shield_hit',
          caption: 'You twist. The collar tears. For a heartbeat you are free and turned the wrong way, facing the crack in the bathhouse wall.' },
        { closeup: { id: 'hooded_man', mood: 'neutral', detail: 'ring' }, sfx: 'heartbeat', duration: 4000,
          caption: 'Through the crack: the hooded man, snatching up the lantern by its handle. On his hand, in the swinging light, a silver ring shaped like a boar\u2019s head.' },
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: 'The postern. Moonlight. The same glint on the same hand.' },
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'shake', fade: 'black',
          caption: 'The lantern goes out. The face stays hidden. And Grim is coming at you again.' }
      ]),
      B('jorvik_night_ruins', 'fog', 'drift'),
      IF({ flag: 'ch4_eydis_came' }, [
        N('Grim gets one hand in your hair. And then, from the far end of the ruins, the most terrible noise you have ever heard comes rolling through the dark.'),
        N('It is Eydis. She is singing. She is singing the song about the giantess and the fisherman, the long version, the one that has a verse for every part of the giantess, at the top of her voice, and staggering out from between the columns like the drunkest woman in Jorvik.'),
        S('eydis', 'GRIM! Grim, is that you? Grim Thorkelsson! You owe me a silver ring and a dance, you troll\u2019s backside, and I\u2019ve come to collect them BOTH!', 'smile', NOR),
        AS('dane_warrior', GRIM, 'What... who in Hel\u2019s name...', 'shock', NOR),
        N('She falls on him. She actually falls on him, all her weight, arms round his neck, and the two of them go down in the nettles in a heap, and his hand comes out of your hair.'),
        N('You run. Behind you, Eydis is shrieking with laughter and Grim is shouting, and somewhere further off, Hrolf\u2019s voice is roaring for torches.'),
        E({ flag: 'ch4_eydis_distraction', bond: { eydis: 1 } }),
        T('She doesn\u2019t know what I was doing. She didn\u2019t ask. She just threw herself on one of Hrolf\u2019s men in the dark because I needed her to.')
      ], [
        N('Grim comes at you with his hands, not his axe. He wants you alive. He wants your face. You cannot let him have either.'),
        {
          t: 'combat',
          config: { mode: 'duel', enemies: [{ id: 'raider', name: 'Grim, Hrolf\u2019s Man' }], title: 'In the Ruins: Break Free',
            bg: 'jorvik_night_ruins', firstBlood: true, loseMode: 'retry', allowYield: false, tutorial: false, allies: [] },
          branches: {
            win: [
              N('Your forehead meets the bridge of his nose with a sound like a dropped pot. Grim sits down hard among the stones, holding his face, with blood running between his fingers.'),
              E({ flag: 'ch4_fought_grim', hp: -10 })
            ]
          }
        },
        N('You go over the wall and down the rubble slope in the dark, and Grim does not follow. Behind you, Hrolf is roaring for torches.')
      ]),
      CS([
        { bg: 'jorvik_night_ruins', fx: 'fog', camera: 'zoomOut', sfx: 'footstep',
          caption: 'Torches spill out of the ruins in every direction. But the night is dark, and the camp is drunk, and a man in the shadows between eight thousand men is very hard to find.' },
        { closeup: { id: 'hrolf', mood: 'angry' }, who: 'hrolf', mood: 'angry', lang: 'norse',
          text: 'Let him run. A rat in the ruins always goes home to its nest. And I know every nest in this camp.' }
      ]),
      B('jorvik_thing', 'embers', 'drift'),
      A('fire'),
      IF({ flag: 'ch4_wore_wool' }, [
        N('You come back for your mail hours later, when the torches have gone, and it is still there under the fallen column. You carry it back to the camp rolled up in your cloak like a stolen thing.')
      ]),
      T('I didn\u2019t see his face. I didn\u2019t hear what they said. I saw his hand.'),
      T('A silver ring shaped like a boar\u2019s head. The same ring as the postern. The same ring as the cup-hand at the feast.'),
      T('Not proof. Cenwulf would say: not in the dark, not without proof. But I don\u2019t need a face. I know whose hand that is.'),
      T('And Hrolf knows someone was listening.'),
      G('ch4_dawn')
    ],

    /* =================================================================== DAWN */
    ch4_dawn: [
      CS([
        { bg: 'jorvik_thing', fx: 'fog', camera: 'drift', fade: 'black', ambient: 'wind', music: 'sorrow',
          caption: 'Dawn over Jorvik. Mist on the river. The fires of the Great Army burned down to grey ash, and eight thousand men asleep where they fell.' },
        { bg: 'jorvik_thing', fx: 'fog', camera: 'zoomIn',
          caption: 'Ulfr sits by Sigtrygg\u2019s dead fire with his seax across his knees, and has not slept, and is not tired.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' },
          caption: 'He keeps opening and closing his left hand, and looking at the scar.' }
      ]),
      B('jorvik_thing', 'fog', 'drift'),
      A('wind'),
      IF({ flag: 'ch4_hrolf_suspects' }, [
        N('The first man awake on the meadow is not one of Sigtrygg\u2019s. It is Hrolf, in his bearskin again, walking slowly between the sleeping crews with Grim at his heel.'),
        IF({ flag: 'ch4_fought_grim' }, [
          N('Grim\u2019s nose is broken and stuffed with linen, and both his eyes are going purple. He looks at every man he passes as if he were trying to match a forehead to a nose.')
        ]),
        N('They stop at Sigtrygg\u2019s fire. Sigtrygg is already awake, sitting on his chest with a cup of ale. He does not get up.'),
        S('hrolf', 'Grey. One of my men chased a rat through the Roman ruins last night. A big rat. Bigger than a Saxon. Smaller than a Dane.', 'neutral', NOR),
        S('sigtrygg', 'The ruins are full of rats. Full of ghosts, too. Your men should stay out of them.', 'neutral', NOR),
        S('hrolf', 'They should. They should.', 'smile', NOR),
        N('His good eye drifts to you. To your face. To your hands. To your torn collar.'),
        S('hrolf', 'And you, Ulfr? Where were you last night, while the Army drank to Wessex?', 'neutral', NOR),
        C('Hrolf is waiting. Sigtrygg is watching.', [
          { text: '“Drinking. Same as everyone.”',
            then: [
              S('player', 'Drinking. Same as everyone. Then sleeping it off. Same as everyone.', 'neutral', NOR),
              S('hrolf', 'Your collar\u2019s torn.', 'neutral', NOR),
              S('player', 'Humber man. Arm-wrestling. Ask Eydis.', 'neutral', NOR)
            ] },
          { text: '“That’s my business.”',
            effects: { army: -2 },
            then: [
              S('player', 'That\u2019s my business, Hrolf.', 'angry', NOR),
              S('hrolf', 'Everything in this Army is my business now. The Thing made it so.', 'smile', NOR)
            ] }
        ]),
        N('Sigtrygg sets down his cup.'),
        S('sigtrygg', 'He was here. All night. With me. I couldn\u2019t sleep for his snoring.', 'neutral', NOR),
        N('He says it flatly, without looking up, the way he would tell a man the price of a horse. It is a lie. You were not here. He knows you were not here. He was awake.'),
        S('hrolf', 'With you. All night.', 'neutral', NOR),
        S('sigtrygg', 'Are you calling me a liar at my own fire, Hrolf?', 'angry', NOR),
        N('For a long moment the two old men look at each other across the ash. Something passes between them that you do not understand at all.'),
        S('hrolf', 'No. Of course not. My man was dreaming. Children dream, Sigtrygg. Isn\u2019t that what you always say?', 'smile', NOR),
        CS([
          { closeup: { id: 'sigtrygg', mood: 'shock', detail: 'eyes' }, sfx: 'heartbeat',
            caption: 'Sigtrygg\u2019s face does not move. But his hand, on his knee, closes into a fist.' }
        ]),
        B('jorvik_thing', 'fog', 'drift'),
        IF({ flag: 'pro_told_sigtrygg_gate' }, [
          T('*Children dream.* That\u2019s what Sigtrygg told me, the day I was twelve, the day I told him about the hooded man at the postern. *Children dream, Ulfr.*'),
          T('How does Hrolf know he says that?')
        ], [
          T('*Children dream.* Sigtrygg used to say it to me when I woke up screaming. How does Hrolf know he says that?')
        ]),
        S('hrolf', 'We march at the new moon. When we get to Wessex, Ulfr, stand near my men in the wall. I want to keep an eye on you.', 'smile', NOR),
        S('hrolf', 'I only have the one.', 'smile', NOR),
        N('He goes. Grim follows him, looking back twice.'),
        S('sigtrygg', 'Don\u2019t. Don\u2019t tell me where you were. I said you were here. You were here.', 'neutral', NOR),
        N('He gets up, and goes down to the river, and stands there with his back to the camp for a long time.'),
        E({ bond: { sigtrygg: 1 } }),
        T('He lied for me. Without asking. Without wanting to know. Fifteen years he\u2019s never once wanted to know.')
      ], [
        N('Later, when the camp is stirring, Hrolf comes along the riverbank in his bearskin with three of his hearth-men, going down to his ships. He nods to Sigtrygg as he passes.'),
        N('Then he stops, and looks at you, the way he always looks at you: the way a man looks at a dog he never wanted, that has somehow lived to be old.'),
        S('hrolf', 'You look tired, Sigtrygg\u2019s son. Bad dreams?', 'neutral', NOR),
        C('Hrolf Bone-Breaker is asking about your dreams.', [
          { text: '“No.”',
            then: [
              S('player', 'No.', 'neutral', NOR),
              S('hrolf', 'Good. Dreams are bad for a man before a war. They make him slow.', 'neutral', NOR)
            ] },
          { text: '“Always. Ever since I was eight.”',
            effects: { name: 1 },
            then: [
              S('player', 'Always. Ever since I was eight.', 'neutral', NOR),
              N('Something moves behind Hrolf\u2019s good eye. Then it is gone.'),
              S('hrolf', 'Eight. Yes. A bad age for dreams. They stay with a man.', 'neutral', NOR),
              T('*He remembers nothing,* he told Osric. He just stood there and wondered if he was wrong.')
            ] }
        ]),
        N('He walks on down to his ships. You watch his back all the way to the river.'),
        T('Last night that man took Osric\u2019s silver to finish me. This morning he asks about my dreams. And I answered him like a son of the house.')
      ]),
      T('What do I do with this? Who do I tell? Who can I tell?'),
      T('There\u2019s nobody in this whole camp who\u2019s on my side in this. Nobody who\u2019s only on my side. Everyone I trust belongs to someone else.'),
      G('ch4_tell')
    ],

    /* =================================================================== WHOM TO TELL */
    ch4_tell: [
      B('jorvik_thing', 'fog', 'drift'),
      A('wind'),
      M('sorrow'),
      C('The camp is waking. What you saw is burning a hole in you. Who do you tell?', [
        { text: 'Tell Eydis.',
          if: { notFlag: 'ch4_told_eydis' },
          goto: 'ch4_tell_eydis' },
        { text: 'Tell Wynstan.',
          if: { all: [{ flag: 'wynstan_joined' }, { notFlag: 'ch4_told_wynstan' }] },
          goto: 'ch4_tell_wynstan' },
        { text: 'Go to the old Roman gate and find Cenwulf.',
          if: { all: [{ flag: 'ch4_met_cenwulf_jorvik' }, { notFlag: 'ch4_told_cenwulf' }] },
          goto: 'ch4_tell_cenwulf' },
        { text: 'Tell Sigtrygg.',
          if: { notFlag: 'ch4_told_sigtrygg' },
          goto: 'ch4_tell_sigtrygg' },
        { text: 'Tell no one. Not yet.',
          if: { all: [{ notFlag: 'ch4_told_eydis' }, { notFlag: 'ch4_told_wynstan' }, { notFlag: 'ch4_told_cenwulf' }, { notFlag: 'ch4_told_sigtrygg' }] },
          effects: { flag: 'ch4_kept_secret' },
          then: [
            T('No. Not yet. Every person I tell is a person Hrolf can find out from. Every person I tell is a person who can get killed for knowing.'),
            T('I\u2019ve carried the postern alone for fifteen years. I can carry this as far as Wessex.')
          ],
          goto: 'ch4_end' },
        { text: 'That’s enough. The camp is waking. (Go on.)',
          if: { any: [{ flag: 'ch4_told_eydis' }, { flag: 'ch4_told_wynstan' }, { flag: 'ch4_told_cenwulf' }, { flag: 'ch4_told_sigtrygg' }] },
          goto: 'ch4_end' }
      ]),
      G('ch4_end')
    ],

    ch4_tell_eydis: [
      B('jorvik_thing', 'fog', 'panRight'),
      A('sea'),
      E({ flag: 'ch4_told_eydis', bond: { eydis: 1 } }),
      N('You find her down at the boats, washing the night off her face in the river. She looks up as you come down the shingle and reads you at once, the way she always has.'),
      IF({ flag: 'ch4_eydis_came' }, [
        S('eydis', 'Dawn. You said dawn. It\u2019s dawn. Tell me.', 'neutral', NOR)
      ], [
        S('eydis', 'Where were you last night? I won a silver ring and you weren\u2019t there to be jealous.', 'smile', NOR),
        N('She sees your face. The ring goes into her pouch and the smile goes with it.'),
        S('eydis', '...What happened?', 'neutral', NOR)
      ]),
      IF({ flag: 'knows_osric_traitor' }, [
        S('player', 'Hrolf went into the Roman ruins last night to meet a Saxon. A Saxon lord. He paid Hrolf a purse of silver, in English, to keep the Army off his lands and to take Wessex.', 'neutral', NOR),
        S('player', 'It was my uncle, Eydis. Osric. The one who sits in my father\u2019s chair. He\u2019s the one who opened the postern at Haldwick. He paid Hrolf to kill my father. He paid him to kill me.', 'angry', NOR),
        IF({ flag: 'heard_finish_it' }, [
          S('player', 'And last night he paid him again. *Finish what we began.* That\u2019s what he said. He meant me.', 'angry', NOR)
        ])
      ], [
        S('player', 'Hrolf went into the Roman ruins last night to meet a Saxon in a hood. I never saw his face. I saw his hand. He wears a silver ring shaped like a boar\u2019s head.', 'neutral', NOR),
        S('player', 'The man who opened the postern at Haldwick wore that ring, Eydis. I saw it in the moonlight when I was eight. I\u2019ve seen it every night since.', 'angry', NOR)
      ]),
      N('Eydis stands up out of the river. Water runs off her chin. For a moment she says nothing at all. Then she goes very pale and very calm, which is the most frightening thing Eydis can do.'),
      S('eydis', 'Hrolf.', 'angry', NOR),
      S('eydis', 'Hrolf took silver from a Saxon to kill your father. And now to kill you. And he sat at our Yule fire and drank Father\u2019s mead.', 'angry', NOR),
      S('eydis', 'Then we kill him. Tonight. I\u2019ll hold his arms, you cut.', 'angry', NOR),
      C('Eydis means it. She would do it tonight.', [
        { text: '“Not yet. I need proof, and a king who’ll listen.”',
          effects: { name: 1 },
          then: [
            S('player', 'Not yet. Hrolf is the Army. Kill him in the night and his men burn us all in our tents, and the Thing hangs whoever\u2019s left. I need proof. A witness. Somebody who\u2019ll listen.', 'neutral', NOR),
            S('eydis', 'Somebody who\u2019ll listen. A *king*, you mean. A Saxon king.', 'neutral', NOR),
            N('She looks at you, a long, odd look, as if you had just told her you were going on a voyage and not said where.'),
            S('eydis', 'You\u2019re talking like one of them, brother.', 'neutral', NOR),
            S('player', 'I am one of them.', 'neutral', NOR),
            S('eydis', 'You\u2019re one of us too. Don\u2019t forget that half. I\u2019m in it.', 'sad', NOR)
          ] },
        { text: '“In Wessex. When the walls meet, nobody counts who falls.”',
          effects: { name: -1, army: -2 },
          then: [
            S('player', 'Not here. In Wessex. When the walls meet and the blood is up, nobody counts how a man falls, or who was standing behind him.', 'angry', NOR),
            N('Eydis looks at you. Then, slowly, she grins: a wolf\u2019s grin, her father\u2019s grin.'),
            S('eydis', 'Now that sounds like a Dane.', 'smile', NOR),
            T('That\u2019s exactly what Osric said. *Battles are so convenient.* I\u2019ve been his nephew a long time.')
          ] },
        { text: '“If you touch him, he’ll kill you. I can’t lose you too.”',
          effects: { bond: { eydis: 1 } },
          then: [
            S('player', 'If you go near him, he\u2019ll kill you. He\u2019s Hrolf. I\u2019ve lost a father and a sister and a name to that man. I won\u2019t lose you to him too.', 'sad', NOR),
            N('She opens her mouth to argue. Then she closes it. She puts a wet hand on your face, just for a moment.'),
            S('eydis', 'You haven\u2019t lost your sister. You\u2019ve got two. And the one standing here is very hard to kill.', 'smile', NOR)
          ] }
      ]),
      S('eydis', 'Does Father know?', 'neutral', NOR),
      S('player', 'I don\u2019t know.', 'neutral', NOR),
      N('Something flickers across her face. She pushes it away hard.'),
      S('eydis', 'He doesn\u2019t. He couldn\u2019t. He loves you, Ulfr. He\u2019d have killed Hrolf himself.', 'angry', NOR),
      T('She said it too fast. Like Sigtrygg says things too fast. She heard the same question in her own head, and she slammed the door on it.'),
      G('ch4_tell')
    ],

    ch4_tell_wynstan: [
      B('jorvik_thing', 'fog', 'drift'),
      A('wind'),
      E({ flag: 'ch4_told_wynstan', trust: { wynstan: 1 } }),
      N('Wynstan is sitting on an upturned bucket behind the cooking-fire, mending the hem of his habit with a needle made of fishbone, and muttering a psalm to keep time.'),
      IF({ flag: 'ch4_psalter_bought' }, [
        N('Brother Aelfwine\u2019s psalter is on his knee, open, held down against the wind with his thumb.')
      ]),
      S('wynstan', 'You\u2019ve the face of a man who\u2019s seen the Last Judgement and found his name on the wrong list. Sit. Tell me. I\u2019m very discreet. I\u2019m a monk among heathens; who would I tell?', 'neutral', ENG),
      N('You sit. You tell him, in English, low, with your back to the camp.'),
      IF({ flag: 'knows_osric_traitor' }, [
        S('player', 'Osric. My uncle. In the ruins, last night, paying Hrolf in silver. With the boar\u2019s-head ring on his hand.', 'angry', ENG),
        IF({ flag: 'heard_finish_it' }, [
          S('player', 'He told Hrolf to finish what they began. And he laughed about Leofrun lighting candles for me.', 'angry', ENG)
        ])
      ], [
        S('player', 'A Saxon in a hood, paying Hrolf in silver in the ruins. I never saw his face. I saw a silver boar\u2019s-head ring on his hand. The same ring as the postern.', 'angry', ENG)
      ]),
      N('Wynstan puts down the needle. He is quiet for a long moment.'),
      IF({ item: 'charter' }, [
        S('wynstan', 'Show me the charter.', 'neutral', ENG),
        N('You take it out of your pack, wrapped in oiled cloth. He unfolds it on his knee with the care of a man handling a saint\u2019s finger-bone, and runs one ink-stained fingertip down to the last lines.'),
        CS([
          { closeup: { id: 'wynstan', mood: 'neutral', detail: 'charter' }, sfx: 'page',
            caption: '*...should Ealdorman Eadwulf die without heir, the hall and lands of Haldwick to pass entire to his brother Osric...* And the date. One week before the Night of Wolves.' }
        ]),
        B('jorvik_thing', 'fog', 'drift'),
        S('wynstan', 'One week before. A man doesn\u2019t draw up his brother\u2019s will a week before his brother dies, unless he\u2019s already paid for the funeral.', 'neutral', ENG),
        S('wynstan', 'This parchment says *what* he wanted. Last night says *how* he got it. Put them side by side in front of the right man, and they don\u2019t say *perhaps* any more. They say *murder*.', 'angry', ENG),
        IF({ flag: 'ch3_wynstan_three_things' }, [
          S('wynstan', 'Do you remember what I told you by the river? Three things. A document. A witness. A king.', 'neutral', ENG),
          S('wynstan', 'You have the document. You\u2019re the witness, God help us all. Now all you need is a king. I\u2019m told there\u2019s one in Wessex. Isn\u2019t that convenient. You\u2019re going there anyway.', 'smile', ENG)
        ], [
          S('wynstan', 'You know what you need now? A king. Somebody whose word is law, who\u2019ll look at this parchment and at your face and believe the pair of them. I\u2019m told there\u2019s one in Wessex. You\u2019re going there anyway.', 'smile', ENG)
        ]),
        T('Wessex. I\u2019m marching to Wessex to kill Saxons for Hrolf. And the only man in England who could hang Osric is the Saxon king I\u2019m marching to kill.')
      ], [
        IF({ flag: 'ch2_charter_burned' }, [
          S('wynstan', 'There was a parchment. In the archive at St. Cuthred\u2019s. A charter, under the Haldwick seal. It would have hanged him. It would have hanged him from his own gate.', 'sad', ENG),
          S('wynstan', 'I watched it curl up and go black in the fire. I think about that more than I think about the abbey roof, God forgive me.', 'sad', ENG),
          S('wynstan', 'So. No document. One witness, who\u2019s a Dane by every law in England. And a king, somewhere, who has never heard of either of us. Well. Abraham started with less.', 'neutral', ENG)
        ], [
          S('wynstan', 'Then you need proof. Words in a ruin at night are smoke. A king won\u2019t hang a lord on a Dane\u2019s say-so.', 'neutral', ENG),
          S('wynstan', 'But Osric is a careful man. Careful men write things down. They can\u2019t help it. Somewhere there\u2019s a parchment with his name on it that he\u2019d very much like to burn. Find that, and you won\u2019t need to be believed.', 'neutral', ENG)
        ])
      ]),
      C('Wynstan folds his hands in his sleeves and looks at you.', [
        { text: '“What would you do, monk? Honestly.”',
          then: [
            S('wynstan', 'Honestly? I\u2019d pray. And then I\u2019d remember that God gave us legs as well as knees, and run very fast in the direction of the nearest Saxon bishop.', 'neutral', ENG),
            S('wynstan', 'You can\u2019t fight Osric with an axe, Aldric. He\u2019s too clever, and you\u2019re too Danish. You fight Osric with ink and witnesses and the king\u2019s law. It\u2019s slower. It\u2019s much more painful. He\u2019ll hate it.', 'smile', ENG)
          ] },
        { text: '“Pray for me. Whatever god answers.”',
          effects: { church: 2, trust: { wynstan: 1 } },
          then: [
            S('wynstan', 'I already do. Every night. You\u2019re quite a large item on the list. Somewhere between the abbot\u2019s gout and the conversion of the Danes.', 'smile', ENG),
            S('wynstan', 'I\u2019ll move you up. You\u2019ve earned it.', 'smile', ENG)
          ] },
        { text: '“Not a word of this to anyone. Swear it.”',
          then: [
            S('wynstan', 'I\u2019m a monk among heathens with a collar of opinions and no friends but you. Who would I tell? The goats?', 'neutral', ENG),
            S('wynstan', '...But yes. I swear it. On the psalter of a man who died of the flux. You won\u2019t find a holier oath in Jorvik.', 'smile', ENG)
          ] }
      ]),
      G('ch4_tell')
    ],

    ch4_tell_cenwulf: [
      B('jorvik_thing', 'smoke', 'panLeft'),
      A('crowd'),
      E({ flag: 'ch4_told_cenwulf', trust: { cenwulf: 1 } }),
      N('The old Roman gate is a black arch of fitted stone that the Danes have patched with timber. Under it, out of the rain that is not falling, the beggars of Jorvik sleep in a heap of rags like a litter of dogs.'),
      N('You ask for the pilgrim with the bad knee. A one-legged man points with his crutch. Cenwulf is already sitting up, as if he had been expecting you since before dawn.'),
      S('cenwulf_old', 'You\u2019ve seen something. Sit. Talk low. The man on my left is deaf, but the one on my right is a Dane\u2019s spy and very bad at it.', 'neutral', ENG),
      IF({ flag: 'knows_osric_traitor' }, [
        S('player', 'Hrolf. In the Roman ruins last night. With a Saxon in a hood, who paid him silver. I saw his face, Cenwulf. In the lantern light.', 'neutral', ENG),
        S('player', 'It was Osric. With the ring on his finger.', 'angry', ENG),
        N('The old man closes his eyes. When he opens them, there is water in them, and fire behind the water.'),
        S('cenwulf_old', 'I said I\u2019d not put a name to a ring in the dark. Not without proof. Well, you\u2019ve seen his face by lantern-light, and you\u2019ve heard him buy a Dane. That\u2019s enough daylight for me.', 'angry', ENG),
        S('cenwulf_old', 'Osric.', 'angry', ENG),
        N('He says it like a man pulling a splinter out of his own flesh after fifteen years.'),
        S('cenwulf_old', 'God forgive me. I stood at his side at your father\u2019s grave. I sang at the mass he paid for. I took his bread for a month before he turned me out.', 'sad', ENG)
      ], [
        S('player', 'Hrolf. In the Roman ruins. With a Saxon in a hood, who paid him silver. I never saw his face. But I saw the ring, Cenwulf. A boar\u2019s head. In the lantern light.', 'angry', ENG),
        N('Cenwulf goes very still.'),
        S('cenwulf_old', 'A boar\u2019s head again. I told you I\u2019d not put a name to a ring in the dark.', 'neutral', ENG),
        S('cenwulf_old', 'It\u2019s still dark, lad. But it\u2019s getting lighter. By God, it\u2019s getting lighter.', 'angry', ENG)
      ]),
      S('cenwulf_old', 'Listen. Your Danes march at the new moon. An old pilgrim with a bad knee walks slower than an army, but he starts sooner. I\u2019ll be over the Thames before your first ship is off the mud.', 'neutral', ENG),
      S('cenwulf_old', 'I\u2019ll carry word to Wessex that the Army is coming, and by which road. And I can carry another word, if you want it carried.', 'neutral', ENG),
      C('Cenwulf is waiting. What word do you want carried into Wessex?', [
        { text: '“Tell them Aldric of Haldwick is alive. And that he knows.”',
          effects: { name: 2, flag: 'ch4_cenwulf_tells_wessex' },
          then: [
            S('player', 'Tell them Aldric, son of Eadwulf of Haldwick, is alive. Tell them he knows who opened the gate. Tell anyone who\u2019ll listen.', 'neutral', ENG),
            N('Cenwulf grins. It is a terrible grin, all gums and old scars, and it is the happiest thing you have ever seen.'),
            S('cenwulf_old', 'Oh, I\u2019ll tell them, lad. I\u2019ll tell the king\u2019s doorkeeper and the king\u2019s cook and the king\u2019s own confessor. I\u2019ll tell every alehouse from the Thames to the sea. They\u2019ll be sick of your name by Lammas.', 'smile', ENG),
            T('Aldric. Alive. Out loud, in Wessex, in an old man\u2019s mouth. There\u2019s no taking it back now.')
          ] },
        { text: '“Tell them nothing of me. Not yet. Just warn them.”',
          then: [
            S('player', 'Tell them nothing of me. Not yet. If Osric hears that Aldric is alive and remembers, I\u2019m dead before we reach the Thames. Just warn the farms. Let them get their children and their cattle into the burhs.', 'neutral', ENG),
            S('cenwulf_old', 'Wise. Your father was wise like that. Too wise, maybe. It didn\u2019t save him.', 'sad', ENG),
            S('cenwulf_old', 'I\u2019ll warn the farms. And I\u2019ll keep your name in my mouth like a coin under the tongue, until you tell me to spend it.', 'neutral', ENG)
          ] }
      ]),
      N('He gets up, with a grunt, on his bad knee, and shoulders his bundle and his pilgrim\u2019s staff. Then he grips your forearm, warrior to warrior, the old way.'),
      S('cenwulf_old', 'Stay alive in Wessex, Aldric. Whatever wall they put you in. Keep your shield up and your eyes open, and watch the men on your own side as close as the ones in front.', 'neutral', ENG),
      S('cenwulf_old', 'That\u2019s what your father forgot. Don\u2019t you forget it.', 'sad', ENG),
      N('And he limps off through the waking city toward the south gate, an old pilgrim among a hundred, and you lose him in the crowd before he has gone fifty paces.'),
      G('ch4_tell')
    ],

    ch4_tell_sigtrygg: [
      B('jorvik_thing', 'fog', 'zoomIn'),
      A('wind'),
      M('sorrow'),
      E({ flag: 'ch4_told_sigtrygg' }),
      N('Sigtrygg is down at the water\u2019s edge below the *Grey Mare*, alone, washing his face and his beard in the river, the way he has done every morning of your life.'),
      N('You stand beside him. He does not look up.'),
      IF({ flag: 'knows_osric_traitor' }, [
        S('player', 'I followed Hrolf last night. Into the Roman ruins. He met a Saxon lord there, who paid him silver to keep the Army off his lands, and to take Wessex.', 'neutral', NOR),
        S('player', 'It was Osric, Father. My uncle. The lord of Haldwick.', 'neutral', NOR)
      ], [
        S('player', 'I followed Hrolf last night. Into the Roman ruins. He met a Saxon in a hood there, who paid him silver. I didn\u2019t see his face. He wore a silver ring. A boar\u2019s head. The same ring I saw at the postern, the night you took me.', 'neutral', NOR)
      ]),
      CS([
        { closeup: { id: 'sigtrygg', mood: 'neutral' }, sfx: 'splash',
          caption: 'Sigtrygg\u2019s hands are in the river. They stop moving.' },
        { closeup: { id: 'sigtrygg', mood: 'neutral', detail: 'eyes' }, sfx: 'heartbeat', duration: 4200,
          caption: 'For a long time he looks at the water running over his fingers. He does not look at you.' }
      ]),
      B('jorvik_thing', 'fog', 'drift'),
      IF({ flag: 'knows_osric_traitor' }, [
        S('sigtrygg', 'Osric.', 'neutral', NOR),
        N('He says the name the way a man says the name of a village he has been to. Not the way a man says a name he is hearing for the first time.'),
        S('sigtrygg', 'Men pay Hrolf for many things. Saxon lords most of all. Half the lords in Northumbria pay the Army to look the other way. It\u2019s cheaper than a wall.', 'neutral', NOR)
      ], [
        S('sigtrygg', 'A boar\u2019s head. Saxon lords wear boars the way our jarls wear ravens. Half the halls in Northumbria have a boar over the door.', 'neutral', NOR),
        S('sigtrygg', 'Men pay Hrolf for many things, Ulfr. Saxon lords most of all.', 'neutral', NOR)
      ]),
      N('He dries his hands on his tunic, slowly, finger by finger. His hands are shaking. Sigtrygg the Grey\u2019s hands do not shake. You have seen them hold a shield-wall together in a river with blood to the elbow, and they did not shake.'),
      S('sigtrygg', 'You\u2019ll say nothing of this. Not to Arnbjorn. Not to the Thing. Not to anyone. Not before the march.', 'neutral', NOR),
      S('player', 'Why?', 'neutral', NOR),
      S('sigtrygg', 'Because a man who accuses Hrolf Bone-Breaker of taking Saxon silver, without proof, in front of the Army he\u2019s leading to war, is a man who doesn\u2019t see the end of the summer. And I\u2019ve buried enough.', 'angry', NOR),
      C('Sigtrygg will not look at you.', [
        { text: '“You didn’t ask who Osric is.”',
          if: { flag: 'knows_osric_traitor' },
          effects: { flag: 'ch4_sigtrygg_pressed', bond: { sigtrygg: -1 } },
          then: [
            S('player', 'You didn\u2019t ask who Osric is. You didn\u2019t ask what Haldwick has to do with Hrolf. You just... knew.', 'neutral', NOR),
            N('A pause. A little too long.'),
            S('sigtrygg', 'Every jarl in Northumbria knows the name of the lord of Haldwick, boy. He pays tribute to the Army every Lammas. I\u2019ve eaten his silver. So have you.', 'angry', NOR),
            S('player', 'That\u2019s not what I asked.', 'neutral', NOR),
            S('sigtrygg', 'Then don\u2019t ask it. Let it lie, son. For me. Let it lie until we\u2019re home again.', 'sad', NOR),
            T('*Let it lie.* He said that when I was twelve, too. *Let the dead sleep, boy.* He\u2019s been asking me to let it lie for fifteen years. I\u2019m only now starting to wonder what he\u2019s asking me to let lie *on*.')
          ] },
        { text: '“Did you know? About the postern? About any of it?”',
          effects: { flag: 'ch4_sigtrygg_pressed', bond: { sigtrygg: -1 } },
          then: [
            S('player', 'Did you know? About the gate? About the silver? Any of it?', 'neutral', NOR),
            N('He turns, at last, and looks at you. His eyes are wet. It might be the river.'),
            S('sigtrygg', 'I knew Hrolf had a Saxon friend. Every warlord has a Saxon friend. That\u2019s all I knew. That\u2019s all I\u2019m going to say.', 'neutral', NOR),
            N('He walks away up the shingle, too fast for an old man, and does not look back.'),
            T('*That\u2019s all I\u2019m going to say.* Not *that\u2019s all there is.*')
          ] },
        { text: '“I’ll say nothing. For you.”',
          effects: { kin: 3, bond: { sigtrygg: 1 } },
          then: [
            S('player', 'I\u2019ll say nothing. For you.', 'neutral', NOR),
            N('Something goes out of his shoulders. He puts his hand on the back of your neck, and pulls your forehead against his, hard, the way he did when you were twelve and had won your first fight.'),
            S('sigtrygg', 'Good. Good lad. Stay alive. Stay near me. When we\u2019re home, we\u2019ll talk. I swear it. We\u2019ll talk about all of it.', 'sad', NOR),
            T('*All of it.* There\u2019s an *all of it*. I knew there was. I\u2019ve always known there was.')
          ] }
      ]),
      G('ch4_tell')
    ],

    /* =================================================================== CLOSE */
    ch4_end: [
      B('jorvik_thing', 'smoke', 'drift'),
      A('crowd'),
      M('tension'),
      IF({ flag: 'heard_finish_it' }, [
        E({ quest: ringQuest('active', 'In a ruined Roman bathhouse in Jorvik you watched the hooded man push back his hood: your uncle Osric, wearing the boar\u2019s-head ring, paying Hrolf to keep raiders off his lands and take Wessex. Then: \u201CFinish what we began.\u201D He opened the postern. He bought your father\u2019s death. Now he has paid for yours.') })
      ], [
        IF({ flag: 'knows_osric_traitor' }, [
          E({ quest: ringQuest('active', 'In a ruined Roman bathhouse in Jorvik, a hooded Saxon paid Hrolf in silver. When you were seen, his hood fell back for a heartbeat: your uncle Osric, with the boar\u2019s-head ring on his hand. You did not hear everything they said. You heard enough.') })
        ], [
          E({ quest: ringQuest('active', 'In a ruined Roman bathhouse in Jorvik, a hooded Saxon paid Hrolf in silver. You never saw his face. As you fled, you saw his hand: a silver ring shaped like a boar\u2019s head. The same ring as the postern. Hrolf knows someone was listening.') })
        ])
      ]),
      IF({ flag: 'knows_osric_traitor' }, [
        E({ quest: posternQuest('done', 'Who opened the postern at Haldwick? Osric. Your father\u2019s own brother, with a boar\u2019s-head ring on his hand, who wept in the ashes and paid for your mass. You saw his face in Jorvik, by lantern-light, while he paid Hrolf Bone-Breaker.') })
      ], [
        E({ quest: posternQuest('active', 'Who opened the postern at Haldwick? A man with a boar\u2019s-head ring on his hand. In Jorvik you saw that ring again, on a hooded Saxon paying Hrolf in silver. You know whose hand it is. You cannot yet prove it.') })
      ]),
      CS([
        { bg: 'jorvik_thing', fx: 'smoke', camera: 'zoomOut', sfx: 'drum',
          caption: 'The days until the new moon go by in a roar of preparation. Smiths beat out spear-heads from dawn to dark. Carts creak up from every farm in Northumbria with flour, salt fish, ale.' },
        { bg: 'jorvik_thing', fx: 'dust', camera: 'panRight', sfx: 'horn',
          caption: 'Horses are bought and stolen and bought again. Shields are painted. Boys who have never been in a wall boast about the walls they will break.' },
        { closeup: { id: 'hrolf', mood: 'smile' },
          caption: 'Hrolf is everywhere: at every fire, at every forge, with a word and a ring for everyone. The Army loves him the way a fire loves wind.' },
        { closeup: { id: 'sigtrygg', mood: 'sad' },
          caption: 'Sigtrygg checks the rivets on his shield-boss every night, one by one, the way some men tell their beads.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'eyes' },
          caption: 'And Ulfr watches Hrolf, all the time, from the corner of his eye. And sometimes, when he turns, he finds Hrolf watching him.' },
        { bg: 'army_march', fx: 'dust', camera: 'drift', fade: 'out', music: 'battle',
          caption: 'On the night of the new moon, the horns blow from every jarl\u2019s tent at once, and the Great Army goes south.' }
      ]),
      B('jorvik_thing', 'smoke', 'drift'),
      IF({ flag: 'knows_osric_traitor' }, [
        T('Osric. I have his face now. I have his name. I\u2019ve had them both since I was eight, and now I\u2019m allowed to know it.')
      ], [
        T('A boar\u2019s head on a hooded man\u2019s hand. Not a face. Not proof. But I know. In my bones, I know.')
      ]),
      IF({ flag: 'heard_finish_it' }, [
        T('*If he ever remembers, you and I both hang.* So that\u2019s my worth to them. A rope. I\u2019m the rope around both their necks, and they mean to cut it in Wessex.')
      ]),
      T('I\u2019m marching south to kill Saxons in a Danish army led by the man who killed my father, who was paid by the Saxon who stole my father\u2019s hall.'),
      T('If there\u2019s a god who arranges these things, Wynstan\u2019s or Thorvald\u2019s, he has a filthy sense of humour.'),
      T('Ulfr marches. Aldric watches. And somewhere between them, the two of us are going to have to decide which one comes home.'),
      G('ch5_start')
    ]
  });

  Game.registerChapter({ id: 'ch4', act: 'Act I: The Wolf', number: 4, title: 'The Spear-Thing', start: 'ch4_start' });
})();
