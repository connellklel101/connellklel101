/* The Wolf of Two Bloods: CHAPTER 2 "The Monastery Raid"
 * Early spring 883. Sigtrygg's and Hrolf's ships raid St. Cuthred's on the Northumbrian coast.
 * The landing fight, the monk who wouldn't run, the archive and the Haldwick charter,
 * the fate of the monks, and the voyage home with a monk aboard.
 * Scenes: ch2_*  ·  Ends with goto 'ch3_start'.
 * Content only: this file registers scenes and the chapter, nothing else runs at load.
 * Canonical flags set here: monks_freed / monastery_burned / wynstan_thrall, wynstan_joined,
 *   searched_archive (item 'charter').
 * New flags used here (all prefixed ch2_):
 *   ch2_eydis_prayer_joke, ch2_eydis_promise, ch2_hrolf_answered, ch2_hrolf_mocked     at the oars
 *   ch2_saved_old_man, ch2_old_man_left                    the grey lay-brother at the gate (Cenwulf)
 *   ch2_let_child_go, ch2_stopped_kolbeinn, ch2_child_taken  the monk with the child
 *   ch2_wynstan_dead_mother, ch2_wynstan_dont_remember, ch2_wynstan_disarmed   the chapel answer
 *   ch2_cross_secret                                        learned the altar-cross is gilded wood
 *   ch2_charter_read                                        Wynstan has read the charter aloud
 *   ch2_charter_hidden_wynstan                              Wynstan hid it in his habit from Hrolf
 *   ch2_charter_burned                                      burned with the archive, lost forever
 *   ch2_archive_left                                        refused to save the archive (charter burned)
 *   ch2_bought_old_monks, ch2_begged_for_monks, ch2_old_monks_died   the old monks (thrall path)
 *   ch2_lied_to_hrolf, ch2_defied_hrolf, ch2_eydis_covered   after the monks fled
 *   ch2_letters_yes, ch2_letters_no, ch2_letters_curses     Wynstan's offer to teach letters
 *   ch2_translated_true, ch2_translated_kind, ch2_translated_wicked   Eydis and the monk
 *   ch2_hrolf_suspicion_lie, ch2_hrolf_suspicion_truth, ch2_hrolf_suspicion_defy   at the beach camp
 *   ch2_told_eydis_charter                                  shared the charter with Eydis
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
  var ORM = 'Orm Ale-Belly';
  var EANBALD = 'Brother Eanbald';
  var OLDMAN = 'Grey Lay-Brother';

  var Q_RAID = { id: 'ch2_raid', title: 'The Monastery Raid' };
  var Q_CHARTER = { id: 'ch2_charter', title: 'The Haldwick Charter' };

  function questRaid(status, text) { return { id: Q_RAID.id, title: Q_RAID.title, status: status, text: text }; }
  function questCharter(status, text) { return { id: Q_CHARTER.id, title: Q_CHARTER.title, status: status, text: text }; }

  Game.registerScenes({

    /* =================================================================== OPENING */
    ch2_start: [
      { t: 'chapter', act: 'Act I: The Wolf', title: 'The Monastery Raid', subtitle: 'The monk who wouldn\u2019t run',
        place: 'St. Cuthred\u2019s, on the Northumbrian coast', year: '883' },
      E({ playerName: 'Ulfr', playerAge: 'adult' }),
      M('tension'),
      A('sea'),
      CS([
        { bg: 'longship_sea_day', fx: 'fog', camera: 'drift', fade: 'in',
          caption: 'Early spring, in the Year of Our Lord 883. The ice has gone out of the river. The geese have come north. And the ships have come out from under their turf.' },
        { bg: 'longship_sea_day', fx: 'fog', camera: 'panRight', sfx: 'horn',
          caption: 'Eleven hulls on the grey sea, running north along the coast with the dawn wind behind them. Three are Sigtrygg\u2019s. Eight are Hrolf\u2019s.' },
        { bg: 'longship_sea_day', camera: 'zoomIn',
          caption: 'The *Sea-Wolf* runs at the head of Sigtrygg\u2019s three: twenty oars a side, a wolf\u2019s head on the prow, a striped sail she has not needed since the wind dropped.' },
        { closeup: { id: 'ulfr', mood: 'neutral' },
          caption: 'Ulfr Sigtryggsson has the steering-oar in his fist and the whole crew\u2019s lives in the other hand. It is the first time Sigtrygg has given him a ship.' },
        { closeup: { id: 'eydis', mood: 'smile' }, who: 'eydis', mood: 'smile',
          text: 'Pull, you lazy goats! Pull, or I\u2019ll tell your mothers you rowed like Christians!' },
        { bg: 'longship_sea_day', camera: 'panLeft',
          caption: 'Off the steerboard side, close enough to throw a stone, runs the *Corpse-Gull*: Hrolf\u2019s own ship, black-hulled, with a raven painted on a sail the colour of an old bruise.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' },
          caption: 'Hrolf Bone-Breaker stands at her prow in his bearskin and does not hold on to anything. He has not looked at the coast once. He has been looking at the *Sea-Wolf*.' },
        { bg: 'longship_sea_day', fx: 'fog', camera: 'zoomIn', sfx: 'bell',
          caption: 'Then, faint across the water, a sound none of the Danes has a word for. A bell.' },
        { bg: 'monastery_dawn', fx: 'fog', camera: 'zoomIn', sfx: 'bell',
          caption: 'On a green headland above a shingle beach: a stone church, a cluster of thatched cells, a wall built to keep out sheep. The monastery of St. Cuthred.' },
        { bg: 'monastery_dawn', fx: 'fog', camera: 'drift', sfx: 'bell',
          caption: 'Somebody up there has seen the sails. The bell rings and rings, faster and faster, the way a heart does.' },
        { closeup: { id: 'ulfr', mood: 'neutral', detail: 'scar' }, fade: 'out',
          caption: 'Ulfr flexes his left hand on the oar. The old scar across his palm is aching in the cold. It always aches before a fight.' }
      ]),
      E({ quest: questRaid('active', 'Sigtrygg\u2019s three ships sail with Hrolf\u2019s eight to raid the monastery of St. Cuthred\u2019s. Hrolf leads the raid. His word is the word.') }),
      G('ch2_oars')
    ],

    /* =================================================================== AT THE OARS */
    ch2_oars: [
      B('longship_sea_day', 'fog', 'drift'),
      A('sea'),
      M('tension'),
      N('The *Sea-Wolf* creaks and talks to herself the way a good ship does. Forty oars bite the water together. Salt spray comes over the side in sheets, and the crew curse it in time with the stroke.'),
      N('Eydis has the forward oar on the steerboard side, where the work is hardest, because somebody told her once that it was no place for a girl. She has rowed it every season since.'),
      S('eydis', 'You\u2019re doing the thing with your jaw.', 'smile'),
      S('player', 'What thing?'),
      S('eydis', 'The thing where you clench it like you\u2019re chewing a bone. You did it before the holmgang. You did it the first time Father let you hold a real sword. You\u2019re doing it now.', 'smile'),
      IF({ flag: 'bjarki_dead' }, [
        N('She jerks her chin at the *Corpse-Gull*. At the steering-oar of Hrolf\u2019s ship stand three big men with blue lines tattooed down their arms. They have not taken their eyes off you since the river-mouth.'),
        S('eydis', 'Bjarki\u2019s brothers are on the *Gull*. All three. If one of them so much as sneezes in your direction today, I\u2019m putting a spear through him and saying it was the wind.', 'angry'),
        S('player', 'Hrolf would love that.'),
        S('eydis', 'Hrolf can kiss a troll\u2019s backside.', 'angry')
      ]),
      IF({ flag: 'bjarki_spared' }, [
        N('She jerks her chin at the *Corpse-Gull*. Bjarki sits at an oar on Hrolf\u2019s ship, one arm still stiff in its strapping, rowing badly. Every few strokes he looks across at you and his lip curls.'),
        S('eydis', 'Look at Bjarki, rowing with one arm like a crab. He\u2019s going to spend all day trying to find a way to make you sorry you let him live.', 'smile'),
        S('player', 'Let him try.'),
        S('eydis', 'Oh, he will. That\u2019s the trouble with mercy, brother. The man you give it to never forgives you for it.', 'neutral')
      ]),
      IF({ flag: 'lost_to_bjarki' }, [
        N('She jerks her chin at the *Corpse-Gull*. Bjarki is standing on the rowing-bench of Hrolf\u2019s ship, waving at you with both arms and shouting something the wind mostly steals.'),
        AS('bjarki', 'Bjarki', 'Saxon! Hoy, Saxon! Try not to *trip* today! Your sister might not be there to pick you up!', 'smile', NOR),
        S('eydis', 'I am going to drown him. Not today. But one day, when nobody is looking, I am going to drown him in a bucket.', 'angry'),
        IF({ flag: 'yielded_to_bjarki' }, [
          S('eydis', 'You could stop him, you know. One word. You could tell everyone what you did on that cloak, and why.', 'neutral'),
          S('player', 'And start the blood-feud I gave up my pride to avoid?'),
          S('eydis', '...I still hate it. I\u2019m just saying. I hate it.', 'neutral')
        ])
      ]),
      C('Eydis pulls her oar and waits for an answer.', [
        { text: '“I\u2019m thinking about the monks.”',
          effects: { name: 1 },
          then: [
            S('eydis', 'The monks. Of course you are.', 'neutral'),
            S('eydis', 'Listen. Father says they don\u2019t fight. They don\u2019t carry swords. They live behind a wall built for sheep and they sing to a god who died on a tree and didn\u2019t even take anybody with him.', 'neutral'),
            S('eydis', 'Nobody\u2019s asking you to like it. Take the silver. Don\u2019t look at their faces. That\u2019s what I do.', 'sad'),
            T('*Don\u2019t look at their faces.* Fifteen years among Danes and nobody ever told me how to do that. I always look. I can\u2019t help it.')
          ] },
        { text: '“I\u2019m thinking about the silver.”',
          effects: { name: -1 },
          then: [
            S('eydis', 'Ha! Now *that* is a Dane talking. Sigtrygg\u2019s son, steering Sigtrygg\u2019s ship, thinking about Sigtrygg\u2019s cut.', 'smile'),
            S('eydis', 'They say the altar-cross is as tall as a boy and made of solid gold. If it is, I\u2019m having one arm of it made into a brooch.', 'smile')
          ] },
        { text: '“Do you know any of their prayers? In case I need one.”',
          effects: { bond: { eydis: 1 }, flag: 'ch2_eydis_prayer_joke' },
          then: [
            S('eydis', 'Their prayers? Thor\u2019s *goats*, Ulfr, you know more of their prayers than any man on this ship. You mutter them in your sleep.', 'smile'),
            S('player', 'I do not.'),
            S('eydis', '\u201cPater noster, kwee ess in sheelis...\u201d Every winter. When you have the bad dreams. I used to sit up and listen.', 'smile'),
            N('She says it lightly. But she does not look at you while she says it, and her stroke goes a little out of time.'),
            T('I didn\u2019t know that. Fifteen winters, and I never knew that.')
          ] }
      ]),
      IF({ flag: 'eydis_romance' }, [
        N('Between strokes, when the crew are busy cursing a wave, she reaches back without looking and squeezes your knee, once, hard enough to hurt.'),
        S('eydis', 'Come back from this one. I haven\u2019t finished being annoyed with you.', 'smile')
      ], [
        IF({ flag: 'sq_boar_done' }, [
          S('eydis', 'And stay alive. I\u2019m not hunting another boar with anybody else. You\u2019re the only one who doesn\u2019t scream.', 'smile')
        ])
      ]),
      N('Behind you, old Asgeir sits by the mast with his bad leg stretched out on a sea-chest and a whetstone in his hand. He has been sharpening the same axe since the river-mouth. It could shave a mouse by now.'),
      AS('dane_warrior', ASGEIR, 'Saxon. A word from an old man who\u2019s done this twenty times.', 'neutral'),
      AS('dane_warrior', ASGEIR, 'Monks run. Let them run. The village men won\u2019t. They\u2019ll come at you with hay-forks and their fathers\u2019 spears and they\u2019ll die well, because they\u2019re standing in front of their own houses. Kill those quick. It\u2019s a kindness.', 'neutral'),
      AS('dane_warrior', ASGEIR, 'And watch the old ones. An old man with a spear is an old man who\u2019s already lived through every fight he ever had.', 'neutral'),
      N('On the bench in front of Asgeir sits Kolbeinn, fifteen winters old, Asgeir\u2019s sister\u2019s grandson. It is his first raid. He has been sick over the side three times and he is pretending he hasn\u2019t.'),
      AS('dane_warrior', KOLBEINN, 'I\u2019m not afraid. I\u2019m *not*. I just ate a bad herring.', 'hurt'),
      C('Kolbeinn is gripping his spear so hard his knuckles are white.', [
        { text: '“Stay behind me and Eydis. Do what we do.”',
          effects: { kin: 2 },
          then: [
            AS('dane_warrior', KOLBEINN, 'Behind *you*? I\u2019m a man, I should be in front, I\u2019m...', 'angry'),
            S('eydis', 'You\u2019re a boy with a bad herring. Stay behind him, Kolbeinn, or I\u2019ll sit on you.', 'smile'),
            N('Kolbeinn subsides. But his grip on the spear loosens, a little, and Asgeir looks at you over the boy\u2019s head and nods, once.')
          ] },
        { text: '“Everyone\u2019s afraid on their first raid. I was.”',
          effects: { bond: { eydis: 1 } },
          then: [
            AS('dane_warrior', KOLBEINN, 'You were? *You?*', 'shock'),
            S('player', 'I was sixteen. A farm boy pointed a pitchfork at me and I nearly wet my breeches.'),
            IF({ flag: 'spared_saxon_boy' }, [
              T('And then he begged me in English, and I let him live, and Sigtrygg told me mercy was a luxury. I still don\u2019t know if he was right.')
            ], [
              T('And then he begged me in English, and I killed him, and Hrolf said the Saxon pup had teeth. I still see his face some nights.')
            ]),
            S('eydis', '*Nearly?*', 'smile'),
            S('player', 'Nearly. Row, sister.')
          ] },
        { text: '“Then be afraid quietly. Row.”',
          effects: { army: 2 },
          then: [
            AS('dane_warrior', KOLBEINN, 'Yes, steersman.', 'sad'),
            AS('dane_warrior', ASGEIR, 'Good. Hard. That\u2019s how my father did it to me. Hated him for it till I was thirty.', 'neutral')
          ] }
      ]),
      X('horn'),
      N('A horn blares from the *Corpse-Gull*. Hrolf\u2019s ship heels toward you until the oars almost clash, and the big man at her prow raises his voice, without seeming to shout, across the narrowing water.'),
      E({ codex: 'hrolf' }),
      S('hrolf', 'Sigtrygg\u2019s son. You have the *Sea-Wolf* today. A fine ship. I hope you don\u2019t scratch her.', 'smile', NOR),
      S('hrolf', 'Hear me, all of you. When we land, the White Christ\u2019s house burns. The monks are cattle. Take the young ones for the Frisians, put the old ones to the sword. Nothing in that place stands by noon. That\u2019s the word.', 'neutral', NOR),
      S('hrolf', 'Ulfr. You speak their tongue. If any of them beg, you can tell them what I said.', 'smile', NOR),
      N('Some of Hrolf\u2019s crew laugh. On the *Corpse-Gull*\u2019s rowing benches you see Orm Ale-Belly, grinning with all his teeth.'),
      IF({ flag: 'ch1_defended_gytha' }, [
        AS('dane_warrior', ORM, 'Oy! Thrall-lover! Maybe you can find another Saxon girl to cry over!', 'smile', NOR)
      ]),
      C('Hrolf is waiting. Every oar on both ships is listening.', [
        { text: '“The *Sea-Wolf* will be first on the beach, Hrolf. Try to keep up.”',
          effects: { army: 3, flag: 'ch2_hrolf_answered' },
          then: [
            N('A roar goes up from your own benches. Even a few of Hrolf\u2019s crew bang their oar-looms. Hrolf smiles, slow and wide, the way a man smiles at a dog that has learned a new trick.'),
            S('hrolf', 'First on the beach. Good. The first man on the beach catches the first spear.', 'smile', NOR)
          ] },
        { text: '“I\u2019ll tell them. In my own words.”',
          effects: { name: 1, flag: 'ch2_hrolf_mocked' },
          then: [
            N('The smile stays on Hrolf\u2019s face. Nothing else in it moves at all.'),
            S('hrolf', 'Your own words. Yes. I\u2019d expect nothing less from you.', 'neutral', NOR),
            N('The *Corpse-Gull* sheers off. Eydis lets out a long breath through her teeth.'),
            S('eydis', 'One day you\u2019re going to say something clever to that man and he\u2019s going to take your tongue out to keep it.', 'neutral')
          ] },
        { text: '(Say nothing. Hold his eye until he looks away.)',
          effects: { kin: 2 },
          then: [
            N('You hold his gaze across the water. One stroke. Two. Five.'),
            N('Hrolf does not look away. He never looks away. But at last he laughs, as if at a joke only he heard, and turns to face the shore.'),
            T('Fifteen years and I still can\u2019t look at him without seeing the high table. The rushes. Father\u2019s boots.')
          ] }
      ]),
      N('Across the water, on the deck of the *Grey Mare*, Jarl Sigtrygg stands at his own steering-oar with his grey braids lifting in the wind. He saw all of that. He says nothing. He only raises a hand to you: *steady*.'),
      E({ codex: 'sigtrygg' }),
      X('bell'),
      N('The bell again. Nearer now. You can see the headland clearly: the stone church with its grey lead roof, the little huts of the brothers, a tower of a gatehouse, smoke rising from somebody\u2019s breakfast fire.'),
      IF({ flag: 'pro_saw_bishop' }, [
        T('*In two winters you\u2019re to go to the brothers at St. Cuthred\u2019s to learn your letters.* Bishop Wigmund said that, with honey on his fingers, at the last feast in my father\u2019s hall.'),
        T('Fifteen years late, Aldric of Haldwick is coming to St. Cuthred\u2019s. Only he\u2019s coming by sea, with forty Danes and an axe.')
      ], [
        T('St. Cuthred\u2019s. I heard the name in English, when I was small. I can\u2019t remember who said it. It feels like the name of a place I was supposed to go.')
      ]),
      T('In an hour I\u2019m going to walk into a church. Aldric would have knelt in it. Ulfr is going to rob it. I wonder which of them will be doing the looking.'),
      S('eydis', 'Shields up! Beach in a hundred strokes! Ulfr, if you run her onto a rock I am *never* letting you forget it!', 'smile'),
      G('ch2_landing')
    ],

    /* =================================================================== THE LANDING */
    ch2_landing: [
      M('battle'),
      A('battle'),
      CS([
        { bg: 'monastery_dawn', fx: 'fog', camera: 'zoomIn', fade: 'black', sfx: 'horn',
          caption: 'The *Sea-Wolf* hits the shingle at the run. Her keel screams on the stones, and before she has stopped moving the first Danes are over the side, up to their thighs in the freezing surf.' },
        { bg: 'monastery_dawn', fx: 'fog', camera: 'shake', sfx: 'splash',
          caption: 'Ulfr is over the side with them. The sea takes his breath. Then the shingle is under his boots, and the shield is on his arm, and there is no more time for thinking.' },
        { bg: 'monastery_dawn', fx: 'smoke', camera: 'panRight', sfx: 'bell',
          caption: 'Up the path from the beach, the monks are running. Brown habits scattering across the green like startled hens, toward the woods, toward the church, toward anywhere.' },
        { bg: 'monastery_dawn', fx: 'smoke', camera: 'panLeft', sfx: 'drum',
          caption: 'But not everyone runs. At the gate-field below the wall, a handful of the village men have come out with spears and hay-forks to stand in front of their houses.' },
        { closeup: { id: 'saxon_warrior', mood: 'angry' }, who: 'saxon_warrior', name: 'Fyrdman', lang: 'english', mood: 'angry',
          text: 'Stand! Stand, in God\u2019s name! For St. Cuthred and the brothers! Let them come!' },
        { closeup: { id: 'eydis', mood: 'angry' }, who: 'eydis', mood: 'angry',
          text: 'With me, Ulfr! Shield to shield! Let\u2019s show Hrolf whose ship hit the beach first!' }
      ]),
      { t: 'combat',
        config: { mode: 'gauntlet', title: 'St. Cuthred\u2019s: the Gate-Field', bg: 'monastery_dawn',
          enemies: [{ id: 'fyrdman', name: 'Village Fyrdman' }, { id: 'fyrdman', name: 'Shepherd with a Spear' }, { id: 'saxon_spearman', name: 'The Reeve\u2019s Spearman' }],
          loseMode: 'retry', allies: ['eydis'] },
        branches: {
          win: [
            X('cheer'),
            E({ xp: 25 })
          ]
        } },
      G('ch2_gatefield')
    ],

    ch2_gatefield: [
      B('monastery_dawn', 'smoke', 'drift'),
      A('battle'),
      M('tension'),
      N('The last of the village men goes down. It was not a fight, not really. Farmers with farm tools against men who have done nothing but this for half their lives. The gate-field is churned to red mud.'),
      N('Eydis stands beside you, breathing hard, a cut on her cheek she hasn\u2019t noticed yet. She wipes her blade on the grass and spits.'),
      S('eydis', 'Brave. Stupid, but brave. Their skalds should sing about them. They won\u2019t, but they should.', 'sad'),
      N('Off to your left, a last knot of fighting. An old man in the plain grey tunic of a lay-brother, bald on top and long-bearded, has put his back to the gatepost with a hay-fork in his hands. Three of Sigtrygg\u2019s men are trying to get at him. They are not managing it.'),
      N('He fights like no farmer. Short jabs. Feet planted. His elbow tucked tight to his side. When Asgeir comes at him with a shield, the old man catches the rim on his fork-tines and turns it, and Asgeir stumbles on his bad leg and goes down on one knee in the mud.'),
      AS('dane_warrior', ASGEIR, 'Odin\u2019s *eye*! That\u2019s no monk! He fights like a hearth-man!', 'shock', NOR),
      T('Elbow in. *A sword-arm is a gate: you keep it shut till you want something through it.* Somebody said that to me once. A long time ago. Somebody who stood exactly like that.'),
      N('The old man\u2019s face is a mask of blood from a scalp-cut. You cannot see it. Then one of the Danes gets behind him with a spear-butt, and he goes down hard, and Asgeir is up again with his axe raised high.'),
      C('Asgeir\u2019s axe is in the air over the old man\u2019s head.', [
        { text: '“Asgeir, hold! Take him alive. A fighting thrall is worth three monks.”',
          effects: { flag: 'ch2_saved_old_man', folk: 2 },
          then: [
            S('player', 'Hold! Alive, Asgeir! Look at him. The Frisians will pay double for a thrall who can fight.', 'neutral', NOR),
            N('The axe hangs. Asgeir glares at you, then down at the old man, then laughs and lowers it.'),
            AS('dane_warrior', ASGEIR, 'Double. Ha! Fine. He nearly broke my other leg; he can row for it. Bind him. Jarl\u2019s share.', 'smile', NOR),
            N('They drag the old man down toward the *Grey Mare* with his wrists roped behind him. He does not struggle. He turns his bloody head once, as he goes, and looks back at the field.'),
            T('Why did I do that? Because he stood like someone I knew. That\u2019s not a reason. That\u2019s a ghost.')
          ] },
        { text: '(Say nothing. It\u2019s Asgeir\u2019s fight.)',
          effects: { flag: 'ch2_old_man_left' },
          then: [
            N('You say nothing. But Sigtrygg says something: you hear his voice bellow across the field from the *Grey Mare*\u2019s landing.'),
            S('sigtrygg', 'Asgeir! Don\u2019t waste him! Rope him, he\u2019s worth silver!', 'angry', NOR),
            N('Asgeir swears and drops the axe to his side. They drag the old man down toward the *Grey Mare* with his wrists roped behind him. He does not struggle.'),
            T('He stood like someone I knew. That\u2019s all. Half the old fighters in Northumbria stand like that.')
          ] }
      ]),
      X('fire_whoosh'),
      B('monastery_dawn', 'embers', 'panRight'),
      N('Hrolf\u2019s crews are over the wall now. Smoke is already rising from the first thatched roofs: the bakehouse, the brewhouse, a long low building with a cross over the door that must be where the brothers keep their sick.'),
      N('You see a Dane from the *Corpse-Gull* standing at the door of that building with a torch, laughing, while someone inside screams in English for him to stop, for the love of God, there are men in here who cannot walk.'),
      N('He throws the torch onto the thatch anyway. Then he walks away to look for silver.'),
      T('*Don\u2019t look at their faces.* Eydis can do it. I wish to every god in both worlds that I could.'),
      N('And then, through the smoke, running straight toward you down the path from the cells: a monk. A fat, middle-aged monk, red-faced, his habit hitched up to his knees. In his arms he is carrying a little girl of five or six, wrapped in a blanket. She is not crying. She is too frightened to cry.'),
      N('He sees you. He sees your axe. He stops dead.'),
      AS('saxon_monk', EANBALD, 'Please. Please. She is the miller\u2019s daughter. She is nobody\u2019s. She has nothing. In Christ\u2019s name, let her go...', 'shock', ENG),
      N('Kolbeinn has seen him too. The boy comes running up behind you with his spear, eyes huge, flushed with his first fight and looking for a second.'),
      AS('dane_warrior', KOLBEINN, 'A monk! I\u2019ll take him! Steersman, I\u2019ll take him, he\u2019s mine!', 'angry', NOR),
      C('The monk clutches the child. Kolbeinn levels his spear. You have a heartbeat.', [
        { text: '(In English:) “The path by the well, into the trees. Go. *Now.*”',
          effects: { folk: 5, name: 1, flag: 'ch2_let_child_go' },
          then: [
            S('player', 'Behind the well. The path into the trees. Go now, and don\u2019t stop till you can\u2019t hear the bell.', 'neutral', ENG),
            N('The monk stares at you, at your Danish mail and your Danish axe and your Northumbrian voice. His mouth opens. Nothing comes out. Then he runs, with the little girl bouncing on his hip, toward the well and the green dark of the trees.'),
            N('You step into Kolbeinn\u2019s path with your shield.'),
            AS('dane_warrior', KOLBEINN, 'He\u2019s getting away! Steersman, he...', 'angry', NOR),
            S('player', 'He\u2019s fat and slow and carrying a child, Kolbeinn. There\u2019s no glory in it. The silver\u2019s in the church. Come on.', 'neutral', NOR),
            N('Kolbeinn looks after the running monk, then at you, then back. Something in his face settles. It might be relief.'),
            T('He\u2019ll tell Asgeir. Asgeir will tell Sigtrygg. Sigtrygg will say nothing, and look at me a long time. Let him.')
          ] },
        { text: '“Leave him, Kolbeinn. A fat monk and a little girl? Your first kill should be a man.”',
          effects: { kin: 2, folk: 2, flag: 'ch2_stopped_kolbeinn' },
          then: [
            S('player', 'Leave him. A fat monk with a baby? Is that what you want them singing about at the Thing, that Kolbeinn\u2019s first kill was somebody\u2019s nursemaid?', 'smile', NOR),
            N('Kolbeinn goes red to his ears. Asgeir, limping up behind him, barks a laugh.'),
            AS('dane_warrior', ASGEIR, 'Listen to the steersman, boy. Glory or silver. That monk\u2019s got neither.', 'smile', NOR),
            N('The monk does not understand a word of it. He only sees the spear drop. He runs. You watch him all the way to the trees.')
          ] },
        { text: '“Take them both. The girl will fetch something in Jorvik.”',
          effects: { army: 5, folk: -10, name: -1, flag: 'ch2_child_taken' },
          then: [
            S('player', 'Take them. Both. Rope them with the others.', 'neutral', NOR),
            N('Kolbeinn whoops and runs. The monk does not fight. He goes down on his knees and wraps himself around the little girl like a shell around a nut, and Kolbeinn and another man from the *Sea-Wolf* have to pry his arms apart to get her.'),
            N('She cries now. She cries all the way to the ships. You can hear her over the bell.'),
            T('That is what Ulfr does. That is what we all do. That is the trade, and I\u2019ve been in it for eight summers.'),
            T('So why does my hand hurt.')
          ] },
        { text: '(Hesitate.)',
          effects: { folk: -5, flag: 'ch2_child_taken' },
          default: true,
          then: [
            N('You hesitate. One heartbeat too long. Kolbeinn does not.'),
            N('He is past you before you can move, whooping, spear levelled. The monk does not fight. He goes down on his knees and wraps himself around the little girl like a shell around a nut, and it takes Kolbeinn and another man from the *Sea-Wolf* to pry his arms apart.'),
            AS('dane_warrior', KOLBEINN, 'Mine! Steersman, did you see? My first captives! Two of them!', 'smile', NOR),
            N('The girl cries now. She cries all the way to the ships. You can hear her over the bell.'),
            T('I didn\u2019t choose that. I didn\u2019t choose anything. Somehow that\u2019s worse.')
          ] }
      ], 15),
      X('door'),
      N('Ahead of you rises the church of St. Cuthred: grey stone, older than anything on Sigtrygg\u2019s land, its lead roof dull in the early light. The great door is shut. Through it, faintly, you can hear someone moving about inside.'),
      S('eydis', 'The gold\u2019s in there. You take the church, I\u2019ll clear the cells before Hrolf\u2019s pigs get to them. Shout if you need me.', 'smile'),
      S('eydis', 'And Ulfr? Whatever\u2019s in there, don\u2019t stand around praying at it.', 'smile'),
      G('ch2_chapel')
    ],

    /* =================================================================== THE CHAPEL (SCENE 3) */
    ch2_chapel: [
      A('fire'),
      M('none'),
      CS([
        { bg: 'monastery_chapel', fx: 'dust', camera: 'zoomIn', fade: 'black', sfx: 'door',
          caption: 'Ulfr puts his boot to the church door. The bar inside was never meant for this. It splits with a crack like a bone, and the door swings in.' },
        { bg: 'monastery_chapel', fx: 'dust', camera: 'drift', ambient: 'fire',
          caption: 'Cold. Quiet. The smell of beeswax and old stone. Light falls through three narrow windows in long grey bars, full of turning dust.' },
        { bg: 'monastery_chapel', fx: 'dust', camera: 'panRight',
          caption: 'Painted saints look down from the walls with flat gold eyes. The bell has stopped. The only sound is the fire outside, and the crows.' },
        { closeup: { id: 'wynstan', mood: 'angry' }, sfx: 'sword',
          caption: 'And at the altar, alone, stands a young monk with a fresh tonsure and a brown habit, holding a great bronze candlestick the way a man holds a club.' },
        { closeup: { id: 'wynstan', mood: 'angry' }, who: 'wynstan', lang: 'english', mood: 'angry',
          text: 'Come on, then. I warn you, I\u2019ve been fasting. I\u2019m very irritable.' }
      ]),
      B('monastery_chapel', 'dust', 'drift'),
      E({ codex: 'wynstan' }),
      N('He is perhaps twenty-five. Thin as a rake, with ink on his fingers and a face built for sarcasm. The candlestick is nearly as tall as he is. He holds it in both hands, and it does not shake. Much.'),
      S('player', 'Put it down, monk.', 'neutral', ENG),
      N('He freezes. He squints at you through the dusty light, head tilted, like a man trying to place a tune.'),
      S('wynstan', 'That\u2019s not a Danish accent. That\u2019s *Northumbrian*.', 'shock', ENG),
      N('He looks at your face. Really looks: at the cut of your jaw, the colour of your eyes, the way you are standing.'),
      S('wynstan', 'Saints preserve us. You\u2019re a *Saxon*. A Saxon wearing a Dane\u2019s skin.', 'shock', ENG),
      S('player', 'I\u2019m a Dane.', 'angry', ENG),
      S('wynstan', 'You\u2019re a Dane the way I\u2019m a bishop. Who taught you English? Your mother?', 'neutral', ENG),
      C('The monk waits, candlestick raised.', [
        { text: '“My mother is dead. My people are Danes.”',
          effects: { name: -1, flag: 'ch2_wynstan_dead_mother' },
          then: [
            S('player', 'My mother is dead. My people are Danes.', 'angry', ENG),
            S('wynstan', 'Your people are whoever you decide to bleed for. That\u2019s free advice. The candlestick isn\u2019t.', 'neutral', ENG),
            T('My mother died when Leofrun was born. I was four. I remember her hands and a song about a swan. I said it like it was nothing. I said it in English.')
          ] },
        { text: '“...I don\u2019t remember.”',
          effects: { name: 1, flag: 'ch2_wynstan_dont_remember' },
          then: [
            S('player', '...I don\u2019t remember.', 'sad', ENG),
            S('wynstan', 'No. I don\u2019t suppose they let you.', 'sad', ENG),
            N('He says it softly, and for the first time the candlestick dips an inch.'),
            T('That isn\u2019t true. I remember. I remember all of it. I\u2019ve just spent fifteen years making sure nobody ever asked.')
          ] },
        { text: '(Knock the candlestick out of his hand.)',
          effects: { flag: 'ch2_wynstan_disarmed' },
          then: [
            X('shield_hit'),
            N('Two steps and a flick of the axe-haft. The candlestick rings off the altar-step and rolls away under a bench, clanging like a second bell.'),
            S('wynstan', 'Yes. Fair. That was always going to happen.', 'hurt', ENG),
            N('He clutches his wrist and glares at you with enormous dignity, as if you had committed a grammatical error.')
          ] }
      ]),
      N('Behind the altar, through a low arched doorway, you hear something: a cough, quickly smothered. A whisper. The shuffle of a lot of feet trying very hard not to shuffle.'),
      C('The monk sees you look at the doorway.', [
        { text: '“Who\u2019s back there?”',
          then: [
            S('wynstan', 'Nobody. Mice. Very devout mice. We\u2019ve been meaning to get a cat.', 'neutral', ENG),
            N('You look at him. He looks at you. He sighs, like a man setting down something heavy.'),
            S('wynstan', 'Eleven brothers. In the sacristy. The old ones, the ones who couldn\u2019t run for the woods. Brother Hereric is eighty-one and can\u2019t see his own feet. Brother Tidfrith has the falling sickness.', 'sad', ENG),
            S('wynstan', 'Somebody had to stand in front of the door. I\u2019m the youngest, and I\u2019m the worst at singing. It seemed like the obvious choice.', 'neutral', ENG)
          ] },
        { text: '“Where\u2019s the gold cross? The one as tall as a boy.”',
          effects: { flag: 'ch2_cross_secret' },
          then: [
            S('wynstan', 'Ah. The famous cross. Yes.', 'neutral', ENG),
            N('He points with his chin. Above the altar hangs a great cross, as tall as a boy, its arms flaring, gleaming dully in the grey light.'),
            S('wynstan', 'Gilded ash wood. Brother Cellarer sold the real one in Lent to pay for the roof. The lead roof. The one your friends are about to steal.', 'neutral', ENG),
            S('wynstan', 'So, you see, in a sense, you\u2019re robbing us twice. I hope you\u2019re enjoying it, because the brothers who are hiding behind that door really aren\u2019t.', 'neutral', ENG),
            T('Behind that door. He told me without meaning to. Or he meant to. I can\u2019t tell with this one.'),
            T('Hrolf\u2019s going to find out the cross is wood. And when he does, someone is going to pay for his disappointment.')
          ] },
        { text: '“Why didn\u2019t you run?”',
          effects: { trust: { wynstan: 1 } },
          then: [
            S('wynstan', 'I did consider it. I\u2019m very fast. I was the fastest novice in the house; it\u2019s how I avoided most of my chores.', 'neutral', ENG),
            S('wynstan', 'But there are eleven old men in the sacristy behind me who can\u2019t run, and somebody had to stand in front of the door with a candlestick and look fierce.', 'neutral', ENG),
            S('wynstan', 'How am I doing? Be honest. Am I fierce?', 'smile', ENG),
            S('player', 'You\u2019re terrifying.', 'smile', ENG),
            S('wynstan', 'I knew it. Fasting.', 'smile', ENG)
          ] }
      ]),
      X('fire_whoosh'),
      N('Outside, a roar of fire, and men cheering it on. Then a voice you would know anywhere, in any dark, in any dream: huge and unhurried and carrying easily over everything else.'),
      S('hrolf', 'Burn it! Burn it all!', 'angry', NOR),
      S('wynstan', 'I don\u2019t speak Danish. But I think I caught the gist.', 'neutral', ENG),
      N('He looks past you, at the north wall of the church. There is a second, smaller door there, iron-bound, half-hidden behind a hanging.'),
      S('wynstan', 'Whatever you\u2019re going to do with us, will you at least let me carry out the books? The armarium is through there. Two hundred years of charters. Land-grants, wills, writs, every hall from the Tees to the Tweed sends its parchments to St. Cuthred\u2019s for safekeeping.', 'sad', ENG),
      S('wynstan', 'It\u2019s all just *paper* to your friends. It burns beautifully, I\u2019m told.', 'neutral', ENG),
      T('*Every hall from the Tees to the Tweed.* Haldwick is between the Tees and the Tweed. Father had a chest of parchments in the hall, under the wolf-chair. Some of them went away to the monks. I remember the bishop\u2019s man taking them.'),
      T('Hrolf is outside. Maybe a hundred heartbeats before his men come through that door. Maybe less.'),
      C('The north door. The sacristy. Hrolf\u2019s voice outside. What do you do with the time you have?', [
        { text: 'Search the archive, and bring the monk. He can read.',
          hint: 'Takes time. Hrolf is coming.',
          goto: 'ch2_archive_with' },
        { text: 'Search the archive yourself. Leave the monk where he is.',
          hint: 'Faster. But you never learned your letters.',
          goto: 'ch2_archive_alone' },
        { text: 'No time for parchment. Decide what happens to the monks.',
          goto: 'ch2_decision' }
      ])
    ],

    /* =================================================================== THE ARCHIVE */
    ch2_archive_with: [
      S('player', 'Show me. Quickly.', 'neutral', ENG),
      S('wynstan', '...You want to see the *archive*? Now? With the building on fire?', 'shock', ENG),
      S('wynstan', 'You are the strangest Dane I have ever met, and I\u2019ve met three. This way.', 'neutral', ENG),
      CS([
        { bg: 'monastery_archive', fx: 'dust', camera: 'zoomIn', fade: 'black', sfx: 'door',
          caption: 'The armarium is a stone cell no bigger than a byre-stall. Shelves to the ceiling. Iron-bound chests along every wall. A slit window. Dust as thick as wool.' },
        { bg: 'monastery_archive', fx: 'dust', camera: 'panRight', sfx: 'page',
          caption: 'Rolls of parchment tied with cord. Wax seals hanging from them on threads, brown and red and green, like strange fruit.' },
        { bg: 'monastery_archive', fx: 'dust', camera: 'drift', who: 'wynstan', mood: 'neutral', lang: 'english',
          text: 'Mind the Gospels. Those covers are worth more than your ship. Please don\u2019t tell your friends I said so.' }
      ]),
      B('monastery_archive', 'dust', 'drift'),
      N('You throw open the first chest. Deeds. Lists. Names of fields and the men who own them. You cannot read any of it. The letters swim like minnows.'),
      N('Second chest. Third. Wynstan hovers behind you, wincing every time you drop a roll on the floor.'),
      S('wynstan', 'If you told me what you\u2019re looking for, I could probably find it in half the time and with a great deal less *violence*.', 'neutral', ENG),
      N('And then, in the fourth chest, near the top, as if it had not been there long: a roll of good white calfskin, tied with blue cord. And hanging from the cord, a disc of red wax.'),
      CS([
        { closeup: { id: 'ulfr', mood: 'shock', detail: 'charter' }, sfx: 'heartbeat', music: 'tension',
          caption: 'A ship, with a boar standing above it, tusks lowered. The seal of Haldwick.' },
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: 'Father\u2019s hall. Father\u2019s table. Father\u2019s big hand pressing a silver seal-matrix into a puddle of hot red wax...' },
        { bg: 'memory_flash', closeup: { id: 'eadwulf', mood: 'smile' }, who: 'eadwulf', mood: 'smile', lang: 'english',
          text: 'There. That\u2019s Haldwick\u2019s word, Aldric. A boar on a ship. When you see that, you know the lord of Haldwick has promised something.' },
        { bg: 'monastery_archive', fx: 'dust', fade: 'white', camera: 'zoomIn',
          caption: 'The archive comes back. The dust. The smoke drifting in through the slit window. The seal in Ulfr\u2019s hand.' }
      ]),
      S('player', 'This. What does it say?', 'neutral', ENG),
      N('Wynstan takes it. He unrolls it carefully, the way a man handles a sleeping animal, and tilts it to the light from the window. His lips move. Then they stop moving.'),
      S('wynstan', '\u201c...grant to Osric, brother of Eadwulf, the lands and hall of Haldwick, should Ealdorman Eadwulf die without heir...\u201d', 'neutral', ENG),
      S('wynstan', 'It\u2019s dated the feast of St. Michael, in the year...', 'neutral', ENG),
      N('He stops.'),
      S('wynstan', 'A week. One week before Haldwick fell. Whoever wrote this knew Haldwick would fall.', 'shock', ENG),
      N('He looks up from the parchment. He looks at your face.'),
      S('wynstan', 'That\u2019s your family, isn\u2019t it.', 'sad', ENG),
      E({ flags: { searched_archive: true, ch2_charter_read: true }, item: 'charter' }),
      T('*Should Ealdorman Eadwulf die without heir.* I was the heir. I was eight years old and asleep upstairs with a dog on my feet. Whoever wrote this expected me to burn.'),
      T('*Our friend paid for the whole litter.* Hrolf said that, standing over Father\u2019s body. I was under the table. I heard him. I have heard him every night for fifteen years.'),
      C('The monk is waiting. He is holding your father\u2019s seal.', [
        { text: '“Yes. My father was Eadwulf of Haldwick.”',
          effects: { name: 1, trust: { wynstan: 1 } },
          then: [
            S('player', 'Yes. Eadwulf of Haldwick was my father. Osric is my uncle.', 'sad', ENG),
            N('It is the first time you have said it aloud in fifteen years. The words are rusty in your mouth, and too big, like a borrowed helmet.'),
            S('wynstan', 'Then you\u2019re Eadwulf\u2019s boy. The one who burned with the hall. We sang a mass for you, you know. Every Winterfylleth. I sang it myself, the last seven years.', 'sad', ENG),
            S('wynstan', 'I\u2019m going to want that mass back.', 'neutral', ENG)
          ] },
        { text: '“It\u2019s nothing. Give it here.”',
          then: [
            S('player', 'It\u2019s nothing. Give it to me.', 'neutral', ENG),
            N('He gives it. He does not argue. But the look on his face says very clearly that he has never in his life seen anyone hold *nothing* that tightly.'),
            S('wynstan', 'Of course. Nothing. I\u2019ll forget all about it. Monks are famous for their forgetting.', 'neutral', ENG)
          ] },
        { text: '“Say one word about this to anyone and I\u2019ll cut out your tongue.”',
          effects: { name: -1, trust: { wynstan: -1 } },
          then: [
            S('player', 'Say one word about this to anyone, monk, and I\u2019ll cut out your tongue.', 'angry', ENG),
            S('wynstan', 'Ah. Threats. I wondered when we\u2019d get to the threats. I was starting to think you\u2019d forgotten your lines.', 'neutral', ENG),
            N('But his eyes go to your hand. To the white scar across your palm, where you are gripping the charter. He says nothing more.')
          ] }
      ]),
      X('door'),
      N('Boots in the church. Voices in Norse. Hrolf\u2019s voice, very close now, and the scrape of something heavy being dragged.'),
      S('hrolf', 'Ulfr! Where has the Saxon whelp got to? Sigtrygg\u2019s son, are you saying your prayers in there?', 'neutral', NOR),
      S('wynstan', 'Is that him? The one who wants to burn everything? He sounds like a bear that\u2019s learned to talk and regrets it.', 'neutral', ENG),
      C('The charter is in your hand. Hrolf is a dozen steps away.', [
        { text: 'Shove it inside your mail, against your chest.',
          then: [
            N('You fold the parchment twice and push it down inside your mail-shirt, against the padded jerkin underneath. The seal presses into your ribs like a cold coin.'),
            T('Hrolf can\u2019t read either. But Hrolf knows what the Haldwick seal looks like. He sat at Father\u2019s table under it. He watched it burn.')
          ] },
        { text: 'Hand it back to the monk. “Hide it.”',
          effects: { trust: { wynstan: 1 }, flag: 'ch2_charter_hidden_wynstan' },
          then: [
            N('You push the parchment back at him. He understands at once. It vanishes into the front of his habit as smoothly as a fox into a hedge.'),
            S('wynstan', 'Monks have very roomy sleeves. It\u2019s one of the great secrets of the religious life.', 'neutral', ENG),
            T('I\u2019ve just trusted a monk I met a quarter of an hour ago with the only proof I have ever had. Either I\u2019m a good judge of men, or I\u2019m a fool. We\u2019ll see.')
          ] }
      ]),
      E({ quest: questCharter('active', 'In the archive at St. Cuthred\u2019s you found a charter under the Haldwick seal, granting Haldwick to your uncle Osric \u201cshould Ealdorman Eadwulf die without heir\u201d. It is dated one week before Haldwick fell.') }),
      G('ch2_decision')
    ],

    ch2_archive_alone: [
      S('player', 'Stay here. Don\u2019t move.', 'neutral', ENG),
      S('wynstan', 'Where would I go? Your friends are outside with torches. I\u2019m a monk, not a salamander.', 'neutral', ENG),
      CS([
        { bg: 'monastery_archive', fx: 'dust', camera: 'zoomIn', fade: 'black', sfx: 'door',
          caption: 'The armarium is a stone cell no bigger than a byre-stall. Shelves to the ceiling. Iron-bound chests along every wall. A slit window. Dust as thick as wool.' },
        { bg: 'monastery_archive', fx: 'dust', camera: 'panRight', sfx: 'page',
          caption: 'Rolls of parchment tied with cord. Wax seals hanging from them on threads, brown and red and green, like strange fruit.' }
      ]),
      B('monastery_archive', 'dust', 'drift'),
      N('You throw open the chests one after another. Deeds. Lists. Rolls and rolls of black marks marching across the calfskin in rows like an army. You cannot read a single one. The letters swim like minnows.'),
      T('Bishop Wigmund\u2019s men were going to teach me this. Two winters more and I\u2019d have been sitting in a room like this with a wax tablet and a stylus. Instead, I learned to read runes on a dead man\u2019s axe-haft.'),
      N('You are about to give up when, in the fourth chest, near the top, you see a roll of good white calfskin tied with blue cord. And hanging from it, a disc of red wax.'),
      CS([
        { closeup: { id: 'ulfr', mood: 'shock', detail: 'charter' }, sfx: 'heartbeat', music: 'tension',
          caption: 'A ship, with a boar standing above it, tusks lowered. The seal of Haldwick.' },
        { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
          caption: 'Father\u2019s hall. Father\u2019s table. Father\u2019s big hand pressing a silver seal-matrix into a puddle of hot red wax...' },
        { bg: 'memory_flash', closeup: { id: 'eadwulf', mood: 'smile' }, who: 'eadwulf', mood: 'smile', lang: 'english',
          text: 'There. That\u2019s Haldwick\u2019s word, Aldric. A boar on a ship. When you see that, you know the lord of Haldwick has promised something.' },
        { bg: 'monastery_archive', fx: 'dust', fade: 'white', camera: 'zoomIn',
          caption: 'The archive comes back. The dust. The smoke drifting in through the slit window. The seal in Ulfr\u2019s hand.' }
      ]),
      N('You unroll it. Lines of neat, small, black writing. Some of the letters you almost know: the shapes that look like runes, the ones that do not. A word near the top, written larger, with a capital like a coiled snake. Another, further down, that might be a name.'),
      N('It means nothing. It is a locked door, and you are standing outside it with your father\u2019s seal in your hand.'),
      T('My father promised something. Somebody kept the promise here, safe, with the monks. And I can\u2019t read a word of it.'),
      T('The monk can. The monk in the next room with the candlestick and the clever mouth. Whatever this says, he\u2019ll know it before I do. That\u2019s a strange thing to owe a Christian.'),
      E({ flag: 'searched_archive', item: 'charter' }),
      X('door'),
      N('Boots in the church. Hrolf\u2019s voice, very close now, in Norse.'),
      S('hrolf', 'Ulfr! Where has the Saxon whelp got to? Sigtrygg\u2019s son, are you saying your prayers in there?', 'neutral', NOR),
      N('You fold the parchment twice and shove it down inside your mail, against the padded jerkin underneath. The seal presses into your ribs like a cold coin. Then you walk back out into the church.'),
      E({ quest: questCharter('active', 'In the archive at St. Cuthred\u2019s you found a parchment hanging with the Haldwick seal, your father\u2019s seal. You cannot read it. Somebody who can read Latin could tell you what it says.') }),
      G('ch2_decision')
    ],

    /* =================================================================== THE MAIN CHOICE */
    ch2_decision: [
      B('monastery_chapel', 'smoke', 'zoomIn'),
      A('fire'),
      M('tension'),
      N('Smoke is coming in under the great door now, low and grey along the flagstones. Outside, men are laughing. Someone is hammering at the lead on the roof. Somewhere a cow is bellowing in a burning byre.'),
      N('In the sacristy behind the altar, eleven old men are praying very quietly in Latin. You can hear them. You could count their voices.'),
      IF({ flag: 'ch2_charter_read' }, [
        S('wynstan', 'Whatever you\u2019re going to do, Eadwulf\u2019s son, do it quickly. There are eleven men back there who would very much like to live, and one standing here who\u2019d settle for it.', 'neutral', ENG)
      ], [
        S('wynstan', 'Whatever you\u2019re going to do, Dane, do it quickly. There are eleven men back there who would very much like to live, and one standing here who\u2019d settle for it.', 'neutral', ENG)
      ]),
      N('Beyond the sacristy, Wynstan told you, there is a back door into the cloister garth, and beyond the garth a gap in the sheep-wall, and beyond the wall, the woods. Two hundred paces of open ground. Old men are slow.'),
      N('And outside the great door, Hrolf Bone-Breaker is waiting for his fire.'),
      T('Ulfr Sigtryggsson does what the war-leader says. He always has. That\u2019s how he\u2019s still alive.'),
      T('Aldric of Haldwick would have learned his letters in this church. Would have sung in it. Would have been one of the boys hiding in that sacristy right now.'),
      T('I can\u2019t be both of them. Not in the next hundred heartbeats.'),
      C('The monks of St. Cuthred\u2019s.', [
        { text: 'Open the back door and let the monks flee into the woods.',
          effects: { church: 15, folk: 5, army: -10, flags: { monks_freed: true, wynstan_joined: true }, trust: { wynstan: 2 } },
          goto: 'ch2_freed' },
        { text: 'Burn it as ordered.',
          effects: { army: 15, church: -25, flags: { monastery_burned: true, wynstan_joined: true }, trust: { wynstan: -2 } },
          goto: 'ch2_burned' },
        { text: 'Claim the monk as your thrall, to keep him away from Hrolf.',
          effects: { flags: { wynstan_thrall: true, wynstan_joined: true } },
          goto: 'ch2_thrall' }
      ])
    ],

    /* =================================================================== PATH: THE MONKS FREED */
    ch2_freed: [
      B('monastery_chapel', 'smoke', 'drift'),
      N('You cross the church in five strides and haul open the sacristy door.'),
      N('Eleven old men in brown habits look up at you from the floor of a room full of vestments and candle-ends. One of them is so old that he is being held upright by two others. One has wet himself. All of them are holding wooden crosses, and every cross is shaking.'),
      S('player', 'The back door. Into the garth, through the gap in the wall, into the woods. Don\u2019t stop. Don\u2019t look back. Go.', 'neutral', ENG),
      N('Nobody moves. They are staring at your mail, your axe, your Danish braids. They cannot make the voice fit the man.'),
      S('wynstan', 'You heard him, brothers! Up! Up, Hereric, there\u2019s a good fellow, lean on Tidfrith. God has sent us a very confusing angel and I don\u2019t think He\u2019ll send another.', 'neutral', ENG),
      CS([
        { bg: 'monastery_dawn', fx: 'smoke', camera: 'panLeft', fade: 'black', sfx: 'door', music: 'sorrow',
          caption: 'The back door of St. Cuthred\u2019s opens on a little square garden of herbs and gravestones, still wet with dew.' },
        { bg: 'monastery_dawn', fx: 'smoke', camera: 'drift',
          caption: 'Eleven old men come out of it into the smoke. Slowly. Too slowly. Holding each other\u2019s sleeves like children crossing a river.' },
        { bg: 'monastery_dawn', fx: 'smoke', camera: 'zoomIn', sfx: 'footstep',
          caption: 'Two hundred paces of open grass to the gap in the wall. Ulfr stands at the corner of the church with his shield up and watches the yard, where Hrolf\u2019s men are busy with the lead.' },
        { bg: 'monastery_dawn', fx: 'smoke', camera: 'panRight',
          caption: 'Nobody looks round. Nobody sees. One by one, the brown habits reach the wall, and climb through the gap, and are gone into the green dark of the trees.' },
        { closeup: { id: 'saxon_monk', mood: 'sad' },
          caption: 'The last of them, the ancient one they call Hereric, stops at the gap. He turns his blind white eyes toward the church. He makes the sign of the cross, slowly, in the direction of the stranger at the corner.' }
      ]),
      B('monastery_chapel', 'smoke', 'drift'),
      N('Wynstan has not gone. He is standing in the back doorway with one hand on the frame, watching his brothers disappear. Then he looks at you.'),
      S('wynstan', 'Why?', 'neutral', ENG),
      S('player', 'Go, before I change my mind.', 'neutral', ENG),
      S('wynstan', 'I\u2019ll pray for you, Saxon.', 'smile', ENG),
      N('He does not go.'),
      S('wynstan', 'Actually, no. I\u2019m staying. Someone has to teach you to read, and I think it might be God\u2019s idea of a joke.', 'smile', ENG),
      C('The monk is standing in the doorway with his arms folded, as if daring you to throw him out.', [
        { text: '“You\u2019re mad. They\u2019ll sell you to the Frisians.”',
          then: [
            S('wynstan', 'Not if I\u2019m with you, I suspect. You have the look of a man people don\u2019t sell things out from under.', 'neutral', ENG),
            S('wynstan', 'Besides, look at it from my side. I\u2019ve spent eight years copying the deeds of saints. Here\u2019s one walking about in a mail-shirt. A man would be a fool not to take notes.', 'smile', ENG)
          ] },
        { text: '“Then stay close, and keep your mouth shut.”',
          effects: { trust: { wynstan: 1 } },
          then: [
            S('wynstan', 'Close, yes. Mouth shut, I can promise nothing. It\u2019s a known weakness. The Abbot wrote to the bishop about it twice.', 'smile', ENG)
          ] },
        { text: '“I don\u2019t want a monk. Go with your brothers.”',
          effects: { trust: { wynstan: -1 } },
          then: [
            S('wynstan', 'Nobody ever wants a monk. That\u2019s rather the point of us. We turn up anyway, like rain.', 'neutral', ENG),
            N('He plants himself more firmly in the doorway. You realise that short of carrying him to the woods yourself, he is not going anywhere.')
          ] }
      ]),
      X('door'),
      CS([
        { bg: 'monastery_chapel', fx: 'smoke', camera: 'shake', sfx: 'door', fade: 'black', music: 'tension',
          caption: 'The great door bangs open against the wall. Smoke and daylight pour in together. And in the middle of them, filling the doorway, a bearskin.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' },
          caption: 'Hrolf Bone-Breaker walks up the nave of St. Cuthred\u2019s with six of his crew behind him, and looks at everything, and says nothing at all.' },
        { closeup: { id: 'hrolf', mood: 'angry' }, sfx: 'sword',
          caption: 'He reaches up with his axe and hooks down the great cross from above the altar. It hits the flagstones and the gold cracks off one arm in a long curl, like bark. Wood. Pale ash wood underneath.' }
      ]),
      B('monastery_chapel', 'smoke', 'zoomIn'),
      S('hrolf', 'Wood.', 'neutral', NOR),
      N('He says it very quietly. His men go quiet too. Then he walks past you, close enough that his bearskin brushes your arm, and looks into the empty sacristy. At the candle-ends. At the open back door. At the gap in the wall, and the trees beyond.'),
      S('hrolf', 'And where are my monks, Sigtrygg\u2019s son?', 'neutral', NOR),
      C('Hrolf turns. He is smiling. It is the worst thing you have ever seen him do.', [
        { text: '“Gone before I got here. They must have run when they heard the bell.”',
          effects: { flag: 'ch2_lied_to_hrolf' },
          then: [
            S('player', 'Gone when I got here. They must have run at the first bell. Ask your own men; they were busy with the roof.', 'neutral', NOR),
            S('hrolf', 'Must they.', 'neutral', NOR),
            N('He looks at the floor of the sacristy, where the dust shows the marks of a great many feet, all of them very recent. He looks back at you.'),
            S('hrolf', 'Old men are fast this morning. It must be the sea air.', 'smile', NOR),
            T('He knows. He doesn\u2019t care whether I lie, as long as I know he knows.')
          ] },
        { text: '“I let them go. Old men aren\u2019t worth the rope.”',
          effects: { flag: 'ch2_defied_hrolf', kin: 3 },
          then: [
            S('player', 'I let them go. Eleven old men who can\u2019t walk without holding hands. The Frisians wouldn\u2019t give you a sack of nails for the lot.', 'neutral', NOR),
            N('One of Hrolf\u2019s men laughs, and stops laughing very quickly.'),
            S('hrolf', 'You let them go.', 'neutral', NOR),
            S('hrolf', 'I gave a word on the ship. You heard it. Every man on eleven ships heard it. And you *let them go*.', 'neutral', NOR),
            N('He steps closer. You can smell him: smoke and wet bear-fur and old blood. You do not step back.'),
            S('hrolf', 'Your father will hear of this. Your *Danish* father.', 'smile', NOR),
            IF({ flag: 'bjarki_dead' }, [
              S('hrolf', 'I am keeping a tally, Ulfr. On a stick, like a farmer. My nephew\u2019s blood. My monks. It is getting to be a long stick.', 'neutral', NOR)
            ])
          ] },
        { text: '(Let Eydis speak.)',
          requires: { min: { bond_eydis: 2 } },
          requiresText: 'Needs a strong bond with Eydis',
          effects: { flag: 'ch2_eydis_covered', bond: { eydis: 1 } },
          then: [
            N('Before you can open your mouth, Eydis shoulders through Hrolf\u2019s crew with a dead man\u2019s purse in one hand and her spear in the other.'),
            S('eydis', 'Gone! All gone. I chased four of them into the trees myself, and they ran like hares. You should have seen them, Hrolf, holding up their skirts. The cells are empty too. Some *bell*.', 'angry', NOR),
            S('eydis', 'If your crews had come over the wall instead of stopping to piss on the bakehouse, we\u2019d have had them all.', 'angry', NOR),
            N('Hrolf looks at her for a long moment. Then at you. Then he laughs, short and ugly.'),
            S('hrolf', 'Sigtrygg\u2019s children. Always standing in front of each other. It\u2019s very sweet.', 'smile', NOR),
            T('She didn\u2019t chase anybody. She\u2019d have been in the cells the whole time. She walked in here and lied to Hrolf\u2019s face without blinking, for me.')
          ] }
      ]),
      N('Hrolf\u2019s eyes slide past you to Wynstan, who is standing by the altar with his hands folded in his sleeves, trying very hard to look like a piece of furniture.'),
      S('hrolf', 'And this one? He didn\u2019t run.', 'neutral', NOR),
      S('player', 'He\u2019s mine. He followed me. He reads.', 'neutral', NOR),
      S('hrolf', 'A monk that follows Sigtrygg\u2019s son like a dog. Interesting. Very interesting.', 'neutral', NOR),
      S('wynstan', '(I have no idea what he just said about me, but I didn\u2019t care for his tone.)', 'neutral', ENG),
      N('Hrolf takes a torch from the nearest of his men and turns it over in his hand. Then, without any change of expression, he tosses it onto the altar cloth.'),
      X('fire_whoosh'),
      S('hrolf', 'The word was: nothing stands by noon. The church burns, at least. Take your monk and get out, before I forget whose son you are.', 'neutral', NOR),
      CS([
        { bg: 'monastery_chapel', fx: 'embers', camera: 'zoomOut', sfx: 'fire_whoosh', ambient: 'fire',
          caption: 'The altar cloth goes up in a sheet of flame. The fire races up the hangings, into the old dry rafters, into the dark under the lead.' },
        { closeup: { id: 'wynstan', mood: 'sad' },
          caption: 'Wynstan watches the painted saints blister and blacken on the walls. His lips are moving. He does not seem to know they are.' }
      ]),
      IF({ flag: 'searched_archive' }, [
        G('ch2_departure')
      ], [
        G('ch2_archive_late')
      ])
    ],

    /* =================================================================== PATH: THE THRALL */
    ch2_thrall: [
      B('monastery_chapel', 'smoke', 'drift'),
      N('You take the monk by the front of his habit and drag him down the altar-steps. He yelps. You take a length of rope from your belt and loop it round his wrists, not tight, and keep hold of the end.'),
      S('wynstan', 'What are you...? Oh. *Oh.* I see. Yes. How very Danish of you.', 'angry', ENG),
      S('player', 'Be quiet. If you\u2019re mine, Hrolf can\u2019t have you. Do you understand?', 'neutral', ENG),
      N('He stops pulling. He looks at the rope. At you. Something changes in his face; he understands.'),
      S('wynstan', 'I understand that this is the strangest kindness anybody has ever done me. Fine. Lead on, master. I shall try to look owned.', 'neutral', ENG),
      X('door'),
      CS([
        { bg: 'monastery_chapel', fx: 'smoke', camera: 'shake', sfx: 'door', fade: 'black', music: 'tension',
          caption: 'The great door bangs open against the wall. Smoke and daylight pour in together. And in the middle of them, filling the doorway, a bearskin.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' },
          caption: 'Hrolf Bone-Breaker walks up the nave of St. Cuthred\u2019s with six of his crew behind him. He looks at the altar. At the cross. At the monk on the end of Ulfr\u2019s rope.' }
      ]),
      B('monastery_chapel', 'smoke', 'zoomIn'),
      S('hrolf', 'A monk? What will you do with him, learn to pray?', 'smile', NOR),
      N('His crew laugh. Hrolf\u2019s smile stays exactly where it is.'),
      S('player', 'He reads. A man who reads can tell us which churches are rich.', 'neutral', NOR),
      S('wynstan', 'Oh, *wonderful*. I\u2019m a treasure map.', 'neutral', ENG),
      N('He says it under his breath, in English. Nobody else in the church understands a word of it. You have to bite the inside of your cheek.'),
      S('hrolf', 'Which churches are rich.', 'neutral', NOR),
      N('Hrolf reaches up with his axe and hooks down the great cross from above the altar. It hits the flagstones, and the gold cracks off one arm in a long curl like bark. Pale ash wood underneath.'),
      S('hrolf', 'Ask your monk why *this* one isn\u2019t.', 'angry', NOR),
      IF({ flag: 'ch2_cross_secret' }, [
        S('player', 'The cellarer sold the real one. In the spring. To pay for the roof.', 'neutral', NOR),
        S('hrolf', 'Then we\u2019ll take the roof.', 'neutral', NOR)
      ], [
        S('player', 'Why is the cross wood, monk?', 'neutral', ENG),
        S('wynstan', 'Brother Cellarer sold the gold one in Lent. For the roof. Please tell him gently; he looks like the kind of man who breaks things when he\u2019s sad.', 'neutral', ENG),
        S('player', 'They sold it. For the lead on the roof.', 'neutral', NOR),
        S('hrolf', 'Then we\u2019ll take the roof.', 'neutral', NOR)
      ]),
      N('His men find the sacristy. You hear the old monks cry out as they are dragged into the church: eleven of them, blinking in the smoke, holding each other\u2019s sleeves. One is so old he has to be carried.'),
      S('hrolf', 'Old. Useless. The Frisians won\u2019t pay a bent penny for them.', 'neutral', NOR),
      S('hrolf', 'Put them to the sword in the yard. Quick, now. I want the roof off by noon.', 'neutral', NOR),
      N('Wynstan does not understand the words. He understands the tone. You feel the rope go rigid in your hand.'),
      S('wynstan', 'What did he say? What did he say to them? *Tell me.*', 'shock', ENG),
      C('Hrolf\u2019s men are pushing the old monks toward the door.', [
        { text: '“I\u2019ll buy them. A penny a head. Call it my share of the bad luck.”',
          requires: { min: { silver: 5 } },
          requiresText: 'Needs 5 silver',
          effects: { silver: -5, church: 5, folk: 5, trust: { wynstan: 2 }, flag: 'ch2_bought_old_monks' },
          then: [
            S('player', 'Wait. I\u2019ll buy them.', 'neutral', NOR),
            N('Hrolf turns his head slowly.'),
            S('player', 'A penny a head. Here. Killing old priests is bad luck at sea; ask any steersman. I\u2019ll take the bad luck off your hands for eleven pennies.', 'neutral', NOR),
            N('You hold out a fistful of hack-silver. For a long moment Hrolf only looks at it, as if it were something a dog had brought him.'),
            S('hrolf', 'You buy old monks like a farmwife buys hens. Sigtrygg raised you very strangely.', 'smile', NOR),
            N('But he takes the silver. He weighs it in his palm, and laughs, and tosses it to Orm Ale-Belly.'),
            S('hrolf', 'Done. They\u2019re yours. You can carry them to the woods yourself, and when the next church we come to is poorer than your monk promised, I\u2019ll know who to blame.', 'neutral', NOR),
            N('You walk the old men to the gap in the wall and let them go. Wynstan walks beside you on his rope, saying nothing, which you are beginning to understand is the most remarkable thing he could do.'),
            S('wynstan', 'Thank you.', 'sad', ENG),
            S('wynstan', 'I\u2019ll deny I said that, of course. To anyone who asks.', 'neutral', ENG)
          ] },
        { text: '“Hrolf. Old priests are bad luck to kill. Let them walk into the woods and starve.”',
          effects: { army: -3, church: 3, flag: 'ch2_begged_for_monks' },
          then: [
            S('player', 'Leave them, Hrolf. Old priests are bad luck to kill; every steersman knows it. Let them walk into the woods and starve there. Let it be their god\u2019s problem.', 'neutral', NOR),
            N('Hrolf considers it. You watch him consider it. It is like watching weather.'),
            S('hrolf', 'Bad luck. Hm.', 'neutral', NOR),
            S('hrolf', 'You\u2019ve gone very soft on luck, Sigtrygg\u2019s son. Fine. Kick them out of the gate. If they\u2019re still in sight when we sail, my archers can practise.', 'smile', NOR),
            N('The old men are pushed out into the yard and herded toward the gate, stumbling, holding each other up. You watch until they reach the trees. Nobody shoots. Today.'),
            S('wynstan', 'Did you... did you just talk them out of it? What did you *say?*', 'shock', ENG),
            S('player', 'That killing priests is bad luck.', 'neutral', ENG),
            S('wynstan', '...Well. For once, I find myself in total agreement with the pagans.', 'neutral', ENG)
          ] },
        { text: '(Say nothing.)',
          effects: { church: -5, folk: -5, trust: { wynstan: -2 }, flag: 'ch2_old_monks_died' },
          then: [
            N('You say nothing. You stand with the rope in your hand and look at the wall, at the painted saints, at anything else.'),
            N('Hrolf\u2019s men push the old monks out through the great door into the yard. The door swings shut behind them.'),
            N('It is not long. It is not loud. Old men do not shout much.'),
            N('Wynstan makes a sound you will remember for a long time. Then he makes no sound at all.'),
            T('Eleven. I counted their voices through the door. I could have... I don\u2019t know what I could have done. Something. Anything. I didn\u2019t.'),
            T('Ulfr didn\u2019t. Ulfr kept his head down and his mouth shut, and Ulfr is still alive. That\u2019s how Ulfr has always done it.')
          ] }
      ]),
      X('fire_whoosh'),
      N('Hrolf takes a torch from the nearest of his men and tosses it onto the altar cloth as he goes, the way another man might drop a coin to a beggar.'),
      CS([
        { bg: 'monastery_chapel', fx: 'embers', camera: 'zoomOut', sfx: 'fire_whoosh', ambient: 'fire',
          caption: 'The altar cloth goes up in a sheet of flame. The fire races up the hangings, into the old dry rafters, into the dark under the lead.' },
        { closeup: { id: 'wynstan', mood: 'sad' },
          caption: 'Wynstan stands on the end of his rope and watches the painted saints blister and blacken on the walls. His lips are moving. He does not seem to know they are.' }
      ]),
      IF({ flag: 'searched_archive' }, [
        G('ch2_departure')
      ], [
        G('ch2_archive_late')
      ])
    ],

    /* =================================================================== THE ARCHIVE, LATE (freed or thrall, not yet searched) */
    ch2_archive_late: [
      B('monastery_chapel', 'embers', 'drift'),
      A('fire'),
      N('You are halfway to the great door when Wynstan stops dead and plants his feet. You nearly pull him over.'),
      IF({ flag: 'wynstan_thrall' }, [
        S('wynstan', 'Master. *Master.* Since I\u2019m a treasure map now, may your map make a suggestion? The armarium. The book-room. Through the north door.', 'neutral', ENG)
      ], [
        S('wynstan', 'Wait. Wait! The armarium. The book-room, through the north door. If the whole church is going to burn, at least let me save something.', 'neutral', ENG)
      ]),
      S('wynstan', 'Two hundred years of charters. Every hall between the Tees and the Tweed sends its parchments here. The roof over it is stone, but the shelves aren\u2019t, and it\u2019ll go up like a hayrick once the church does.', 'sad', ENG),
      T('*Every hall between the Tees and the Tweed.* Haldwick is between the Tees and the Tweed. Father had a chest of parchments under the wolf-chair. Some of them went away to the monks.'),
      C('Smoke is rolling along the ceiling. You have a little time. Not much.', [
        { text: '“Show me. Quickly.”',
          then: [
            CS([
              { bg: 'monastery_archive', fx: 'smoke', camera: 'zoomIn', fade: 'black', sfx: 'door',
                caption: 'The armarium is a stone cell no bigger than a byre-stall, shelves to the ceiling, chests along every wall. Smoke is already curling in through the slit window.' },
              { bg: 'monastery_archive', fx: 'smoke', camera: 'panRight', sfx: 'page',
                caption: 'Wynstan goes along the shelves like a man rescuing children from a flood, sweeping rolls into his arms, muttering their names. Ulfr goes for the chests.' }
            ]),
            B('monastery_archive', 'smoke', 'drift'),
            N('Deeds. Lists. Lines of black marks that swim like minnows. And then, in the fourth chest, near the top, as if it had not been there long: a roll of good white calfskin tied with blue cord, and hanging from the cord, a disc of red wax.'),
            CS([
              { closeup: { id: 'ulfr', mood: 'shock', detail: 'charter' }, sfx: 'heartbeat', music: 'tension',
                caption: 'A ship, with a boar standing above it, tusks lowered. The seal of Haldwick.' },
              { bg: 'memory_flash', fade: 'white', sfx: 'heartbeat',
                caption: 'Father\u2019s hall. Father\u2019s table. Father\u2019s big hand pressing a silver seal-matrix into a puddle of hot red wax...' },
              { bg: 'memory_flash', closeup: { id: 'eadwulf', mood: 'smile' }, who: 'eadwulf', mood: 'smile', lang: 'english',
                text: 'There. That\u2019s Haldwick\u2019s word, Aldric. A boar on a ship. When you see that, you know the lord of Haldwick has promised something.' },
              { bg: 'monastery_archive', fx: 'smoke', fade: 'white', camera: 'zoomIn',
                caption: 'The archive comes back. The smoke. The roar of the fire through the wall. The seal in Ulfr\u2019s hand.' }
            ]),
            S('player', 'This. What does it say?', 'neutral', ENG),
            N('Wynstan dumps his armful of rolls into a chest, takes the parchment, and tilts it to the light from the window. His lips move. Then they stop moving.'),
            S('wynstan', '\u201c...grant to Osric, brother of Eadwulf, the lands and hall of Haldwick, should Ealdorman Eadwulf die without heir...\u201d', 'neutral', ENG),
            S('wynstan', 'It\u2019s dated the feast of St. Michael, in the year...', 'neutral', ENG),
            N('He stops.'),
            S('wynstan', 'A week. One week before Haldwick fell. Whoever wrote this knew Haldwick would fall.', 'shock', ENG),
            N('He looks up from the parchment. He looks at your face, lit red by the fire through the doorway.'),
            S('wynstan', 'That\u2019s your family, isn\u2019t it.', 'sad', ENG),
            E({ flags: { searched_archive: true, ch2_charter_read: true }, item: 'charter' }),
            T('*Should Ealdorman Eadwulf die without heir.* I was the heir. I was eight years old and asleep with a dog on my feet. Whoever wrote this expected me to burn.'),
            T('*Our friend paid for the whole litter.* Hrolf said that, standing over Father\u2019s body. I was under the table. I heard him.'),
            C('The monk is waiting, the parchment in his ink-stained hands.', [
              { text: '“Yes. My father was Eadwulf of Haldwick.”',
                effects: { name: 1, trust: { wynstan: 1 } },
                then: [
                  S('player', 'Yes. Eadwulf of Haldwick was my father. Osric is my uncle.', 'sad', ENG),
                  N('It is the first time you have said it aloud in fifteen years. The words are rusty in your mouth, and too big, like a borrowed helmet.'),
                  S('wynstan', 'Eadwulf\u2019s boy. The one who burned with the hall. We sang a mass for you every Winterfylleth, you know. I sang it myself, these seven years.', 'sad', ENG),
                  S('wynstan', 'I\u2019m going to want that mass back.', 'neutral', ENG)
                ] },
              { text: '“It\u2019s nothing. Give it here.”',
                then: [
                  N('He gives it. He does not argue. But the look on his face says very clearly that he has never in his life seen anyone hold *nothing* that tightly.')
                ] }
            ]),
            N('You fold the charter into your mail. Wynstan grabs as many rolls as he can carry, and you drag him out of the armarium as the first rafter in the church comes down in a storm of sparks.'),
            E({ quest: questCharter('active', 'In the archive at St. Cuthred\u2019s you found a charter under the Haldwick seal, granting Haldwick to your uncle Osric \u201cshould Ealdorman Eadwulf die without heir\u201d. It is dated one week before Haldwick fell.') })
          ] },
        { text: '“Leave it. Parchment isn\u2019t worth burning for.”',
          effects: { trust: { wynstan: -1 }, flag: 'ch2_archive_left' },
          then: [
            S('player', 'Leave it. Nothing in there is worth burning for.', 'neutral', ENG),
            S('wynstan', 'Two hundred years. Two hundred years of men\u2019s names, and what they owned, and who they gave it to...', 'sad', ENG),
            N('But he lets you pull him out of the church. Behind you, the fire finds the north door.'),
            CS([
              { bg: 'monastery_archive', fx: 'embers', camera: 'zoomIn', sfx: 'fire_whoosh', music: 'sorrow',
                caption: 'In the empty armarium the smoke thickens. The first shelf catches. The rolls curl and blacken, one by one, like leaves in autumn.' },
              { bg: 'monastery_archive', fx: 'embers', camera: 'drift',
                caption: 'Somewhere in the fourth chest a disc of red wax softens, and slumps, and runs. For one moment, before it goes, a shape shows in it: a ship, with a boar above it.' },
              { bg: 'black', fade: 'black',
                caption: 'Nobody sees. There is nobody left to see.' }
            ]),
            E({ flag: 'ch2_charter_burned' })
          ] }
      ]),
      G('ch2_departure')
    ],

    /* =================================================================== PATH: BURNED AS ORDERED */
    ch2_burned: [
      B('monastery_chapel', 'smoke', 'drift'),
      N('You take a candle from the altar. You hold it to the altar cloth.'),
      N('For a moment the linen only browns and smokes, as if it did not believe you. Then it catches.'),
      X('fire_whoosh'),
      S('wynstan', 'No...', 'shock', ENG),
      N('He comes at you with his bare hands. You knock him down without thinking about it; fifteen years of Sigtrygg\u2019s training do the thinking for you. He lies on the altar-step and does not get up.'),
      X('door'),
      CS([
        { bg: 'monastery_chapel', fx: 'embers', camera: 'shake', sfx: 'door', fade: 'black', music: 'battle',
          caption: 'The great door bangs open. Hrolf\u2019s crew pour into the church with torches in their fists, whooping, and see the altar already burning, and cheer.' },
        { closeup: { id: 'hrolf', mood: 'smile' },
          caption: 'Hrolf Bone-Breaker walks up the nave behind them, and looks at the fire, and looks at Ulfr standing beside it with the candle still in his hand.' },
        { closeup: { id: 'hrolf', mood: 'smile' }, who: 'hrolf', mood: 'smile', lang: 'norse',
          text: 'Well. Sigtrygg\u2019s son does what he\u2019s told. I\u2019d heard otherwise.' }
      ]),
      B('monastery_chapel', 'embers', 'zoomIn'),
      A('fire'),
      N('Hrolf\u2019s men find the sacristy. You hear the old monks cry out as they are dragged out into the church: eleven of them, blinking in the smoke, holding each other\u2019s sleeves. One of them is so old he has to be carried.'),
      S('hrolf', 'Old. Useless. The Frisians won\u2019t pay a bent penny for them. You know the word. Yard.', 'neutral', NOR),
      N('Hrolf\u2019s men push them out through the great door into the yard. It is not long. It is not loud. Old men do not shout much.'),
      N('Wynstan, on the altar-step, has put both hands over his face.'),
      IF({ flag: 'killed_saxon_boy' }, [
        S('hrolf', 'I said it on the day you killed your first Saxon, and I\u2019ll say it again: the pup has teeth.', 'smile', NOR)
      ], [
        S('hrolf', 'I always said Sigtrygg kept you on too short a leash. Look at you, off it.', 'smile', NOR)
      ]),
      N('Hrolf reaches up with his axe and hooks the great cross down from above the altar. It hits the flagstones and the gold cracks off one arm in a long curl. Wood. Pale ash wood underneath. He laughs, actually laughs, and kicks it into the fire.'),
      S('hrolf', 'Christ-men. Liars even in their gold. Burn the rest. All of it. The north room too.', 'neutral', NOR),
      N('He looks down at Wynstan on the step.'),
      S('hrolf', 'This one\u2019s young. Frisians pay for young.', 'neutral', NOR),
      S('player', 'He\u2019s mine. My share.', 'neutral', NOR),
      S('hrolf', 'Yours? Hm. Take him. You\u2019ve earned a monk today. Have him teach you to pray; you\u2019ll need it in the end.', 'smile', NOR),
      IF({ flag: 'searched_archive' }, [
        IF({ flag: 'ch2_charter_hidden_wynstan' }, [
          N('You walk to the north door with a torch. The armarium is a stone cell, shelves to the ceiling, chests along the walls: everything you have already turned over and thrown on the floor. The charter is not here. It is in a monk\u2019s sleeve, and the monk is lying on the altar-step with his hands over his face.')
        ], [
          N('You walk to the north door with a torch. The armarium is a stone cell, shelves to the ceiling, chests along the walls: everything you have already turned over and thrown on the floor. The charter is folded inside your mail, its seal pressing into your ribs.')
        ]),
        N('You touch the torch to the nearest pile of rolls. The parchment curls and blackens. Two hundred years of men\u2019s names go up the chimney of the sky.'),
        T('Whatever else burned in there, I have the one that mattered. I hope.'),
        X('fire_whoosh')
      ], [
        N('You walk to the north door with a torch. Behind it, a stone cell, shelves to the ceiling, chests along the walls, parchment everywhere. Just parchment. Just marks you cannot read.'),
        N('You touch the torch to the nearest shelf and walk away.'),
        X('fire_whoosh'),
        CS([
          { bg: 'monastery_archive', fx: 'embers', camera: 'zoomIn', fade: 'black', sfx: 'fire_whoosh', music: 'sorrow',
            caption: 'In the empty armarium, the fire climbs the shelves. The rolls curl and blacken, one by one, like leaves in autumn.' },
          { bg: 'monastery_archive', fx: 'embers', camera: 'panRight',
            caption: 'It reaches the iron-bound chests. It finds the gaps under the lids. It goes inside.' },
          { closeup: { id: 'ulfr', mood: 'neutral', detail: 'charter' }, sfx: 'heartbeat',
            caption: 'In the fourth chest, near the top, lies a roll of good white calfskin tied with blue cord. A disc of red wax hangs from it: a ship, with a boar standing above it.' },
          { bg: 'monastery_archive', fx: 'embers', camera: 'zoomIn',
            caption: 'The wax softens. The boar\u2019s head slumps. The ship runs, red, like blood, into the ash.' },
          { bg: 'monastery_archive', fx: 'ash', camera: 'drift',
            caption: 'Fifteen years it waited in the dark for someone to come and read it. Someone came. He could not read.' },
          { bg: 'black', fade: 'black',
            caption: 'Whatever it said is gone forever.' }
        ]),
        E({ flag: 'ch2_charter_burned' })
      ]),
      CS([
        { bg: 'monastery_dawn', fx: 'embers', camera: 'zoomOut', fade: 'black', ambient: 'fire', music: 'sorrow',
          caption: 'By noon, the church of St. Cuthred is a roaring tower of flame. The lead roof sags and melts and runs down the walls in silver rivers.' },
        { bg: 'monastery_dawn', fx: 'ash', camera: 'panLeft',
          caption: 'The cells burn. The bakehouse burns. The infirmary burned an hour ago. The bell-rope burns through, and the bell falls, and rings one last time as it hits the ground.' },
        { closeup: { id: 'wynstan', mood: 'sad' },
          caption: 'Wynstan stands on the shingle with his hands roped behind him and watches his home burn. He does not weep. He does not pray. He does not say a single word.' },
        { closeup: { id: 'ulfr', mood: 'neutral' },
          caption: 'Ulfr stands beside him. It is a long time before either of them moves.' }
      ]),
      B('monastery_dawn', 'ash', 'drift'),
      N('At last, without turning his head, the monk speaks. His voice is perfectly calm.'),
      S('wynstan', 'I\u2019ll remember this, you know. Monks are terrible at forgetting. It\u2019s most of the job.', 'neutral', ENG),
      C('He still does not look at you.', [
        { text: '“Remember it, then. You\u2019re alive to remember.”',
          then: [
            S('wynstan', 'Yes. I noticed that. I\u2019m trying to work out whether to thank you for it. Give me a year or two.', 'neutral', ENG)
          ] },
        { text: '“I had my orders.”',
          effects: { trust: { wynstan: -1 } },
          then: [
            S('wynstan', 'Ah. Orders. The great comfort of soldiers and the great excuse of everyone else.', 'neutral', ENG),
            S('wynstan', 'I\u2019m sure Brother Hereric is resting much easier knowing you had your orders.', 'angry', ENG)
          ] },
        { text: '(Say nothing.)',
          then: [
            N('You say nothing. He says nothing. Behind you the church burns, and the crows come down out of the sky to see what has been left for them.'),
            T('I could tell him it was this or Hrolf. I could tell him I\u2019m sorry. I don\u2019t think either of us would believe it.')
          ] }
      ]),
      IF({ flag: 'ch2_charter_hidden_wynstan' }, [
        N('Then, without looking at you, he shifts his bound hands behind his back. Something stiff rustles in the sleeve of his habit.'),
        T('He still has it. My father\u2019s charter. I burned his home and he kept it for me anyway.'),
        T('Or he kept it for himself. For the truth. A monk with a secret is still a monk with a secret.')
      ]),
      G('ch2_departure')
    ],

    /* =================================================================== DEPARTURE */
    ch2_departure: [
      B('monastery_dawn', 'smoke', 'zoomOut'),
      A('sea'),
      M('sorrow'),
      IF({ flag: 'monastery_burned' }, [
        CS([
          { bg: 'monastery_dawn', fx: 'ash', camera: 'zoomOut', fade: 'black',
            caption: 'Noon. The tide is turning. Behind the beach, where St. Cuthred\u2019s stood this morning, a black pillar of smoke climbs a mile into the clean spring sky.' },
          { bg: 'monastery_dawn', fx: 'ash', camera: 'panRight', sfx: 'chain',
            caption: 'The captives go down to the ships in a long roped line: young monks, village women, two boys from the mill. Hrolf\u2019s crews take the most. Sigtrygg\u2019s take the rest.' },
          { closeup: { id: 'hrolf', mood: 'smile' },
            caption: 'Hrolf stands on the shingle with a cup of the brothers\u2019 own wine, watching the smoke the way other men watch a sunset.' }
        ])
      ], [
        CS([
          { bg: 'monastery_dawn', fx: 'smoke', camera: 'zoomOut', fade: 'black',
            caption: 'Noon. The tide is turning. Behind the beach, the church of St. Cuthred burns from the roof down, its lead stripped and loaded, its rafters falling in.' },
          { bg: 'monastery_dawn', fx: 'smoke', camera: 'panRight', sfx: 'chain',
            caption: 'The captives go down to the ships in a roped line: village women, two boys from the mill, a few young monks caught in the fields. Fewer than Hrolf wanted. Hrolf has noticed.' },
          { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' },
            caption: 'He stands on the shingle with a cup of the brothers\u2019 own wine, and he does not watch the fire. He watches Sigtrygg\u2019s son.' }
        ])
      ]),
      CS([
        { bg: 'monastery_dawn', fx: 'smoke', camera: 'drift',
          caption: 'Among the captives roped on the deck of the *Grey Mare* sits the old lay-brother from the gate-field, his scalp crusted with dried blood. He has not said a word since they took him.' },
        { closeup: { id: 'cenwulf_old', mood: 'sad' },
          caption: 'His eyes follow the young steersman of the *Sea-Wolf* up and down the beach. Something about the way that Dane stands. Something about the way he holds his left hand.' }
      ]),
      B('monastery_dawn', 'smoke', 'drift'),
      N('Sigtrygg finds you at the *Sea-Wolf*\u2019s bow, where Asgeir is cursing the crew into loading the lead without dropping it on anybody\u2019s foot. The jarl looks old in daylight. He has blood on his sleeve that is not his.'),
      N('He looks at Wynstan. Wynstan looks back at him with the polite interest of a man inspecting a slightly unusual cow.'),
      IF({ flag: 'monks_freed' }, [
        S('sigtrygg', 'Hrolf says you lost him eleven monks.', 'neutral', NOR),
        S('player', 'Hrolf can count, then. I wondered.', 'neutral', NOR),
        N('Something moves in Sigtrygg\u2019s beard that in a younger man might have been a smile.'),
        S('sigtrygg', 'You\u2019ll pay for it. Not to me; to him. He\u2019s docked your crew\u2019s share, and he\u2019ll take the rest out of you some other way, some other day. Hrolf never forgets a debt, even one he\u2019s made up.', 'neutral', NOR),
        S('sigtrygg', 'As for me, my eyes are old. I didn\u2019t see a thing. I was busy with the cows.', 'smile', NOR),
        S('sigtrygg', '...Mercy is a luxury, boy. I told you that once. I\u2019d have liked to be wrong about it. Maybe I was.', 'sad', NOR)
      ]),
      IF({ flag: 'monastery_burned' }, [
        S('sigtrygg', 'Hrolf is singing your praises to every crew on the beach.', 'neutral', NOR),
        S('player', 'I did what he ordered.', 'neutral', NOR),
        S('sigtrygg', 'Aye. You did.', 'neutral', NOR),
        IF({ flag: 'thor_hammer_given' }, [
          N('He looks at the black pillar of smoke for a long time. His face does not change. But his hand goes to his chest, to where his father\u2019s hammer hung for forty years before he gave it to you, and finds nothing there, and stays.')
        ], [
          N('He looks at the black pillar of smoke for a long time. His face does not change. But his hand goes to the hammer at his chest and closes round it, and stays.')
        ]),
        S('sigtrygg', 'I\u2019ve never liked the tune Hrolf sings. Not when it\u2019s about me, and less when it\u2019s about you.', 'sad', NOR),
        S('sigtrygg', 'Go on. Get your ship off the beach. You did well. I\u2019m proud of you.', 'neutral', NOR),
        T('He said proud. He didn\u2019t sound it. I\u2019ve known that man fifteen years and I have never once heard him lie that badly.')
      ]),
      IF({ flag: 'wynstan_thrall' }, [
        S('sigtrygg', 'Another Saxon stray on a rope. My house is turning into a monastery.', 'neutral', NOR),
        S('player', 'He reads. Hrolf wanted him for the Frisians.', 'neutral', NOR),
        S('sigtrygg', 'Hrolf wants everything for the Frisians. One day he\u2019ll sell the Frisians to the Frisians.', 'smile', NOR),
        S('sigtrygg', 'Ragnhild would have laughed herself sick. A monk. In *my* house. Keep him out of the mead and away from Thorvald; the godi will want to see if his blood\u2019s any holier than ours.', 'smile', NOR)
      ]),
      IF({ flag: 'ch2_let_child_go' }, [
        S('sigtrygg', 'Kolbeinn says you let a fat monk run off with a child.', 'neutral', NOR),
        S('sigtrygg', 'Kolbeinn also says he killed a Saxon twice his size this morning. I\u2019ve decided not to believe either of them.', 'smile', NOR)
      ]),
      IF({ flag: 'ch2_child_taken' }, [
        N('Down the beach, Kolbeinn is showing off his captives to the crew of the *Grey Mare*. The little girl has stopped crying. She sits on the shingle beside the fat monk and stares at nothing at all.'),
        T('Sigtrygg sees me looking. He doesn\u2019t say anything. He doesn\u2019t have to.')
      ]),
      E({ codex: 'wynstan' }),
      IF({ flag: 'monastery_burned' }, [
        E({ silver: 15, quest: questRaid('done', 'St. Cuthred\u2019s is ash. You burned it as Hrolf ordered, and Hrolf praised you for it before every crew. The young monk Wynstan is your captive and your share of the plunder.') }),
        N('Hrolf\u2019s steward counts your crew\u2019s share into your hands himself, in hack-silver and a broken chalice. It is a generous share. It is meant to be seen.')
      ]),
      IF({ flag: 'monks_freed' }, [
        E({ silver: 6, quest: questRaid('done', 'At St. Cuthred\u2019s you opened the back door and let the old monks escape into the woods. Hrolf found the sacristy empty and the gold cross made of wood. Brother Wynstan, who would not run, has chosen to follow you.') }),
        N('Hrolf\u2019s steward counts your crew\u2019s share into your hands. It is thin. The men of the *Sea-Wolf* look at the silver, and look at you, and say nothing very loudly.')
      ]),
      IF({ flag: 'wynstan_thrall' }, [
        E({ silver: 10, quest: questRaid('done', 'At St. Cuthred\u2019s you claimed the young monk Wynstan as your thrall to keep him out of Hrolf\u2019s hands. He reads, you told Hrolf. Hrolf laughed. Wynstan called himself a treasure map.') }),
        N('Hrolf\u2019s steward counts your crew\u2019s share into your hands. A fair share, no more. Hrolf is not a man to be generous to anyone who amuses him.')
      ]),
      X('horn'),
      S('eydis', 'Off the beach! Push! Push, you sons of trolls, the tide won\u2019t wait for your mothers!', 'smile', NOR),
      G('ch2_voyage')
    ],

    /* =================================================================== THE VOYAGE HOME */
    ch2_voyage: [
      B('longship_sea_day', 'none', 'drift'),
      A('sea'),
      M('title'),
      CS([
        { bg: 'longship_sea_day', camera: 'panLeft', fade: 'in',
          caption: 'The wind comes round to the north in the afternoon. The striped sail goes up, and fills, and the *Sea-Wolf* leans into the swell and begins to run for home.' },
        { bg: 'longship_sea_day', camera: 'zoomOut',
          caption: 'Behind her, low on the horizon, a smudge of smoke. Then a thread. Then nothing.' },
        { closeup: { id: 'wynstan', mood: 'hurt' },
          caption: 'In the middle of the ship, wedged between two sea-chests and a roll of stripped lead, a monk of St. Cuthred\u2019s is discovering what the sea does to men who were born in flat country.' }
      ]),
      B('longship_sea_day', 'none', 'drift'),
      IF({ flag: 'monastery_burned' }, [
        N('Wynstan sits where you put him, his wrists still roped, staring at the planks between his feet. He has not spoken since the beach. When the ship rolls, he is quietly sick over the side, and wipes his mouth with his sleeve, and goes back to staring.'),
        N('The crew leave him alone. Even Kolbeinn. There is something about the monk\u2019s silence that makes men walk around it, the way they walk around a grave.')
      ], [
        N('Wynstan has been sick over the side four times. Between bouts, he has been talking. To you, to the mast, to the sea, to God, and once, at length, to a gull.'),
        S('wynstan', 'I was born in Lindsey. Do you know Lindsey? It\u2019s flat. It\u2019s dry. It\u2019s *wonderful*. It does not *move*.', 'hurt', ENG),
        S('wynstan', 'If God had meant men to sail, He\u2019d have given us... I don\u2019t know. Fins. Some sort of stomach.', 'hurt', ENG)
      ]),
      N('Eydis comes aft along the rowing benches, stepping over oars and sleeping men. She stops in front of the monk and looks down at him, hands on hips, the way she looks at a horse she is thinking of buying and does not think much of.'),
      E({ codex: 'eydis' }),
      S('eydis', 'Ulfr. Why is there a monk on my bench?', 'neutral', NOR),
      S('player', 'He\u2019s not on your bench. He\u2019s on a sea-chest.', 'neutral', NOR),
      S('eydis', 'It\u2019s my sea-chest. He\u2019s been sick on it. That makes it my bench.', 'angry', NOR),
      N('Wynstan looks up at her. Then at you.'),
      S('wynstan', 'Who\u2019s the terrifying woman? Is she yours? She\u2019s looking at me like I\u2019m a pudding she didn\u2019t order.', 'neutral', ENG),
      S('eydis', 'What did the monk say? He said something about me. I heard my name in his face.', 'neutral', NOR),
      C('Eydis wants to know what the monk said. The monk wants to know what Eydis said. You are the only man on the ship who speaks both.', [
        { text: 'Translate it honestly.',
          effects: { bond: { eydis: 1 }, flag: 'ch2_translated_true' },
          then: [
            S('player', 'He asked who the terrifying woman is. He says you\u2019re looking at him like a pudding you didn\u2019t order.', 'smile', NOR),
            N('Eydis stares at the monk. The monk stares at Eydis. Then she throws back her head and laughs so loudly that half the rowers turn round.'),
            S('eydis', 'A pudding! Ha! Tell him he\u2019s right. Tell him I\u2019ve had better puddings out of a pig\u2019s trough.', 'smile', NOR),
            S('player', 'She says you\u2019re right, and that she\u2019s had better puddings out of a pig\u2019s trough.', 'smile', ENG),
            S('wynstan', 'Oh, I *like* her. Tell her I said so. No, don\u2019t. She\u2019ll take it as a challenge.', 'smile', ENG)
          ] },
        { text: 'Translate it kindly.',
          effects: { trust: { wynstan: 1 }, flag: 'ch2_translated_kind' },
          then: [
            S('player', 'He says thank you for the use of your chest, and he\u2019s sorry about the mess.', 'neutral', NOR),
            S('eydis', 'Hm. Manners. Well. Tell him if he\u2019s sick on it again, I\u2019ll throw him in after it.', 'neutral', NOR),
            S('player', 'She says you\u2019re welcome, and to aim for the sea next time.', 'neutral', ENG),
            S('wynstan', 'That was a great deal shorter than what she said. I can count syllables, you know. I\u2019m a monk. It\u2019s all we do.', 'neutral', ENG),
            S('wynstan', '...But thank you.', 'smile', ENG)
          ] },
        { text: 'Translate it... creatively.',
          effects: { bond: { eydis: 1 }, trust: { wynstan: -1 }, flag: 'ch2_translated_wicked' },
          then: [
            S('player', 'He says you have the face of a valkyrie and the arms of an ox, and he would like to know if you are married.', 'smile', NOR),
            N('Eydis\u2019s eyebrows climb into her hair. She looks at the monk, green-faced and tonsured and wedged between two sea-chests, for a long, long moment.'),
            S('eydis', 'Tell him I\u2019m flattered. Tell him the last man who asked me that is still looking for three of his teeth.', 'smile', NOR),
            S('player', 'She says she\u2019s flattered, and would you like to see her collection of teeth.', 'smile', ENG),
            S('wynstan', 'Her *what?* What did you tell her? Why is she smiling at me like that? *Saxon*, what did you *say?*', 'shock', ENG),
            N('You keep your face very still. Eydis keeps smiling at the monk, all the way back to her oar.'),
            S('wynstan', 'I\u2019m going to learn Danish. As fast as humanly possible. And then you and I are going to have a very long conversation.', 'angry', ENG)
          ] }
      ]),
      IF({ flag: 'monastery_burned' }, [
        N('Eydis looks at the monk a moment longer. Then she unhooks the waterskin from her belt and drops it in his lap, and goes back to her oar without another word.'),
        S('eydis', 'He watched his house burn. I know the look. Give him water. Leave him be.', 'sad', NOR)
      ]),
      IF({ flag: 'ch2_eydis_covered' }, [
        N('As she goes, she leans close enough to speak into your ear.'),
        S('eydis', 'You owe me for the cells. I lied to Hrolf\u2019s face for you. I want something for it, and I haven\u2019t decided what. Something expensive.', 'smile', NOR)
      ]),
      G('ch2_letters')
    ],

    ch2_letters: [
      B('longship_sea_day', 'none', 'drift'),
      N('The afternoon wears on. The coast slides by on your left hand: cliffs, then dunes, then the long flat mouth of a river. Asgeir has the steering-oar. You sit on the thwart beside the monk with nothing to do but watch the sea.'),
      IF({ flag: 'monastery_burned' }, [
        N('It is nearly dusk before Wynstan speaks. When he does, he is looking at the sea, not at you.'),
        S('wynstan', 'You can\u2019t read. Can you.', 'neutral', ENG),
        S('player', 'Runes. A little.', 'neutral', ENG),
        S('wynstan', 'Runes. \u201cThorkel cut this.\u201d \u201cHere lies Gunni.\u201d Charming, I\u2019m sure.', 'neutral', ENG),
        S('wynstan', 'You burned two hundred years of words this morning without knowing what any of them said. Doesn\u2019t that bother you? Not the sin. The *waste*.', 'angry', ENG),
        S('wynstan', 'Here is the only revenge I can think of that God would approve of. I am going to teach you to read. Every word you learn, you\u2019ll know what you burned. That seems fair to me.', 'neutral', ENG)
      ], [
        IF({ flag: 'wynstan_thrall' }, [
          S('wynstan', 'So. Master. What exactly does a treasure map *do* in Denmark? Do I have duties? Do I sit in a chest? Should I be rolled up at night?', 'neutral', ENG),
          S('player', 'It isn\u2019t Denmark. It\u2019s a steading near Jorvik.', 'neutral', ENG),
          S('wynstan', 'Ah, well, that\u2019s a great comfort. Danish Northumbria. Like regular Northumbria, but with more axes.', 'neutral', ENG),
          S('wynstan', 'I\u2019ve been thinking. If I\u2019m going to be useful to you, and I gather that being useful is how a thrall stays out of the slave market, you should know that I\u2019m a very good teacher. Of letters, I mean.', 'neutral', ENG)
        ], [
          S('wynstan', 'So. Saxon. Dane. Whatever you are. I\u2019ve been thinking.', 'neutral', ENG),
          S('wynstan', 'I told you I was staying to teach you to read. I meant it. It wasn\u2019t just a clever thing to say in a doorway. Though it was also that.', 'smile', ENG),
          S('wynstan', 'I taught the novices at St. Cuthred\u2019s for three years. Little boys with jam on their fingers and no attention at all. You can\u2019t possibly be worse. Probably.', 'smile', ENG)
        ])
      ]),
      C('The monk is offering to teach you your letters.', [
        { text: '“Teach me.”',
          effects: { trust: { wynstan: 1 }, name: 1, flag: 'ch2_letters_yes' },
          then: [
            S('player', 'Teach me.', 'neutral', ENG),
            IF({ flag: 'monastery_burned' }, [
              N('He looks at you sidelong, as though he had expected a sneer and does not quite know what to do without one.'),
              S('wynstan', 'Well. Good. That\u2019s... good. We\u2019ll start tomorrow. You\u2019ll hate it.', 'neutral', ENG)
            ], [
              S('wynstan', 'Excellent! We\u2019ll start with your name. Every boy starts with his own name; it\u2019s the only word they\u2019re all interested in.', 'smile', ENG),
              S('wynstan', 'Which brings us to an awkward question, which I\u2019ve been too polite to ask. Which name?', 'neutral', ENG)
            ]),
            N('He wets his finger, and on the salt-white planking of the thwart between you, he draws a shape. A tall stroke, a crossbar, a peak like a roof.'),
            S('wynstan', 'A. That\u2019s the first letter of everything worth saying. *Abbot. Angel. Alleluia.*', 'neutral', ENG),
            IF({ flag: 'ch2_charter_read' }, [
              S('wynstan', 'And, I suspect, *Aldric*.', 'smile', ENG),
              T('Aldric. Starts with A. He drew my name before I\u2019d even told him I wanted it.')
            ], [
              T('A. Like a little hall with a roof-beam across it. I like it. I don\u2019t know why I like it.')
            ])
          ] },
        { text: '“Teach me the Latin curses first.”',
          effects: { trust: { wynstan: 1 }, flag: 'ch2_letters_curses' },
          then: [
            S('wynstan', 'The *curses?* Do you think the Church has curses? We\u2019re a house of God!', 'shock', ENG),
            S('wynstan', '...We have *excellent* curses. Anathema, maranatha. Three pages of them at the end of every charter, for anybody who steals the land. \u201cMay he be cast into the outer darkness with Judas the betrayer\u201d and so on. I\u2019ll write you some.', 'smile', ENG),
            S('wynstan', 'Mind you, half the men who signed those charters stole the land themselves. God has a long list of people to get round to.', 'neutral', ENG)
          ] },
        { text: '“Danes don\u2019t need letters.”',
          effects: { trust: { wynstan: -1 }, name: -1, flag: 'ch2_letters_no' },
          then: [
            S('player', 'Danes don\u2019t need letters. We have skalds. A man\u2019s deeds live in a song, not on a calf\u2019s skin.', 'neutral', ENG),
            S('wynstan', 'Mm. And when the skald dies, or gets drunk, or is paid by someone else to sing it differently?', 'neutral', ENG),
            S('wynstan', 'Songs are lovely. Songs change. Parchment is stubborn. That\u2019s rather the point. But as you like. The offer stands. Monks are patient. It\u2019s the other half of the job.', 'neutral', ENG)
          ] }
      ]),
      IF({ all: [{ item: 'charter' }, { notFlag: 'ch2_charter_read' }] }, [
        N('Your hand goes to your chest, where the parchment from the archive is still folded inside your mail. The seal has pressed a round red mark into your skin through the jerkin.'),
        IF({ flag: 'ch2_charter_hidden_wynstan' }, [
          N('Or rather: the monk\u2019s hand goes to his sleeve. He draws out the folded parchment and holds it out to you without a word.'),
          S('wynstan', 'Yours, I think. I didn\u2019t read it. I wanted to. That\u2019s a sin, but not one of the big ones.', 'neutral', ENG)
        ]),
        C('The charter. The monk can read it.', [
          { text: 'Give it to him. “What does it say?”',
            effects: { flag: 'ch2_charter_read' },
            then: [
              N('You draw out the parchment and hand it to him. He takes it carefully, the way a man handles a sleeping animal, and unrolls it across his knees. He sees the seal. His eyebrows go up.'),
              S('player', 'This. What does it say?', 'neutral', ENG),
              N('His lips move. Then they stop moving.'),
              S('wynstan', '\u201c...grant to Osric, brother of Eadwulf, the lands and hall of Haldwick, should Ealdorman Eadwulf die without heir...\u201d', 'neutral', ENG),
              S('wynstan', 'It\u2019s dated the feast of St. Michael, in the year...', 'neutral', ENG),
              N('He stops.'),
              S('wynstan', 'A week. One week before Haldwick fell. Whoever wrote this knew Haldwick would fall.', 'shock', ENG),
              N('He looks up from the parchment. He looks at your face, and something in his own changes, as though a door he had been leaning on has swung open.'),
              S('wynstan', 'That\u2019s your family, isn\u2019t it.', 'sad', ENG),
              T('*Should Ealdorman Eadwulf die without heir.* I was the heir. Whoever wrote this expected me to burn too.'),
              T('*Our friend paid for the whole litter.* Hrolf said that, over Father\u2019s body. Our friend. Osric. My uncle. Who gave me a silver penny at the feast and told me to grow tall.'),
              C('The monk is holding your father\u2019s charter, and waiting.', [
                { text: '“Yes. My father was Eadwulf of Haldwick.”',
                  effects: { name: 1, trust: { wynstan: 1 } },
                  then: [
                    S('player', 'Yes. Eadwulf of Haldwick was my father. Osric is my uncle.', 'sad', ENG),
                    N('It is the first time you have said it aloud in fifteen years. The words are rusty in your mouth.'),
                    IF({ flag: 'monastery_burned' }, [
                      S('wynstan', 'Eadwulf\u2019s son. We sang a mass for you every year. And this morning you burned the church we sang it in.', 'sad', ENG),
                      S('wynstan', 'God has a very strange sense of humour. I\u2019ve always said so. Nobody ever believes me.', 'neutral', ENG)
                    ], [
                      S('wynstan', 'Eadwulf\u2019s boy. The one who burned with the hall. We sang a mass for you every Winterfylleth. I\u2019m going to want that mass back.', 'smile', ENG)
                    ])
                  ] },
                { text: '“Keep your voice down. Not here.”',
                  then: [
                    N('He rolls it up at once and hands it back, and glances along the rowing benches. None of the Danes are listening; none of them could understand if they were. But he lowers his voice anyway.'),
                    S('wynstan', 'Not here. Of course. Somewhere with fewer axes.', 'neutral', ENG)
                  ] }
              ]),
              E({ quest: questCharter('active', 'Wynstan read you the charter from St. Cuthred\u2019s archive. Under the Haldwick seal it grants Haldwick to your uncle Osric \u201cshould Ealdorman Eadwulf die without heir\u201d. It is dated one week before Haldwick fell.') })
            ] },
          { text: 'Not yet. Keep it hidden.',
            then: [
              N('You leave it where it is. The seal presses into your ribs like a cold coin.'),
              T('Not here, with forty Danes in earshot and Hrolf\u2019s ship on the horizon. Not yet. It\u2019s waited fifteen years. It can wait a little longer.')
            ] }
        ])
      ]),
      IF({ flag: 'ch2_charter_burned' }, [
        T('A stone room full of parchment. Two hundred years of halls between the Tees and the Tweed. I put a torch to it and walked away.'),
        T('Father sent his parchments to the monks. Some of them must have been in there. I\u2019ll never know what they said. I\u2019ll never even know if it mattered.')
      ]),
      G('ch2_camp')
    ],

    /* =================================================================== THE BEACH CAMP */
    ch2_camp: [
      CS([
        { bg: 'longship_sea_night', fx: 'embers', camera: 'drift', fade: 'black', ambient: 'fire', music: 'tension',
          caption: 'Night. The eleven ships lie drawn up on a sandy beach at a river-mouth, a day\u2019s sail from home. Fires dot the dunes. Men sing, and drink the brothers\u2019 wine, and argue about shares.' },
        { bg: 'longship_sea_night', fx: 'embers', camera: 'panRight',
          caption: 'Sigtrygg\u2019s crews have their fires at the north end of the beach. Hrolf\u2019s have the south. Nobody decided it. Nobody had to.' },
        { closeup: { id: 'hrolf', mood: 'neutral', detail: 'eyes' }, sfx: 'footstep',
          caption: 'A big shape comes along the tide-line from the south, alone, into the light of the *Sea-Wolf*\u2019s fire, and sits down on a driftwood log as if he had been invited.' }
      ]),
      B('longship_sea_night', 'embers', 'zoomIn'),
      A('fire'),
      N('Hrolf takes a cup from the nearest of your crew without asking and drinks it. Around the fire, the men of the *Sea-Wolf* go quiet in the way that men go quiet when a bear walks into a hall. Wynstan, by the boat, has gone very still.'),
      S('hrolf', 'Good day\u2019s work. Lead. Wine. A few heads for the Frisians. And a monk for Sigtrygg\u2019s son.', 'neutral', NOR),
      N('He looks past you at Wynstan. Not for long. Just long enough.'),
      S('hrolf', 'You talked with that one a long time in the church. In their tongue. Longer than it takes to ask where the silver is.', 'neutral', NOR),
      S('hrolf', 'What did he tell you, Ulfr?', 'neutral', NOR),
      T('He\u2019s not asking about silver. He\u2019s asking what I *know*. Fifteen years, and he\u2019s still watching me for it. The boy under the table.'),
      C('Hrolf waits, turning the cup in his huge scarred hands.', [
        { text: '“Which churches are rich. That\u2019s what monks are for.”',
          effects: { army: 3, flag: 'ch2_hrolf_suspicion_lie' },
          then: [
            S('player', 'Which churches are rich. Which ones have their gold hidden in the walls. That\u2019s what a monk who reads is for.', 'neutral', NOR),
            S('hrolf', 'Is it. Good. Then next spring he\u2019ll lead us to one that isn\u2019t made of wood.', 'smile', NOR),
            S('hrolf', 'And if he can\u2019t, I\u2019ll have him. A man should get the full price for a treasure map.', 'neutral', NOR),
            IF({ flag: 'wynstan_thrall' }, [
              T('Wynstan didn\u2019t understand a word of that. I\u2019m glad. He\u2019d have made a joke about it, and Hrolf doesn\u2019t like jokes he can\u2019t understand.')
            ])
          ] },
        { text: '“He asked who taught me English. I told him nobody. I was born with it.”',
          effects: { name: 1, flag: 'ch2_hrolf_suspicion_truth' },
          then: [
            S('player', 'He asked who taught me English. I told him nobody did. I was born speaking it. You know that better than anyone, Hrolf.', 'neutral', NOR),
            N('Silence. Somewhere down the beach, a man is singing badly about a girl in Hedeby.'),
            S('hrolf', 'Born speaking it. Yes.', 'neutral', NOR),
            S('hrolf', 'I was there when you stopped speaking it, too. Do you remember that? No. You were very small.', 'smile', NOR),
            N('He says it lightly. Pleasantly. As if discussing the weather. And all around the fire, nobody breathes.'),
            T('*I remember, Hrolf. I remember the rushes. I remember your boots. I remember everything you said.*'),
            T('And now he\u2019s wondering whether I do.')
          ] },
        { text: '“Ask him yourself.”',
          effects: { kin: 3, army: -3, flag: 'ch2_hrolf_suspicion_defy' },
          then: [
            S('player', 'Ask him yourself.', 'neutral', NOR),
            N('Hrolf looks at you. Slowly, he smiles.'),
            S('hrolf', 'I don\u2019t speak to monks. Monks are cattle. And I don\u2019t speak English, Ulfr. Not well. Not like you.', 'neutral', NOR),
            S('hrolf', 'That\u2019s why I keep you close. Every army needs a Saxon. To tell us what the Saxons are saying.', 'smile', NOR),
            T('*Not well.* He said he doesn\u2019t speak it well. Which means he speaks it. A little. Enough. I never knew that.')
          ] }
      ]),
      S('sigtrygg', 'Hrolf.', 'neutral', NOR),
      N('Sigtrygg has come out of the dark from the *Grey Mare*\u2019s fire. He does not raise his voice. He does not have a weapon in his hand. He simply stands at the edge of the light.'),
      S('sigtrygg', 'My fire. My crews. My son. If you\u2019re thirsty, there\u2019s wine at your end of the beach.', 'neutral', NOR),
      N('For three heartbeats, the two old wolves look at each other across the flames. Then Hrolf drains the cup and sets it down, very gently, on the sand.'),
      S('hrolf', 'Your son is a credit to you, Sigtrygg. Everyone says so. I hear it everywhere.', 'smile', NOR),
      S('hrolf', 'Sleep well, Ulfr. A man who remembers too much sleeps badly. I\u2019d hate that for you.', 'neutral', NOR),
      N('He walks back along the tide-line into the dark. Nobody speaks until his shape has gone.'),
      S('sigtrygg', 'Don\u2019t ever talk to that man alone. Not at night. Not by the sea. Promise me.', 'neutral', NOR),
      C('Sigtrygg is still looking down the beach where Hrolf went.', [
        { text: '“I promise.”',
          effects: { kin: 3, bond: { sigtrygg: 1 } },
          then: [
            S('sigtrygg', 'Good. Good lad.', 'neutral', NOR),
            N('He puts his hand on your shoulder for a moment, and squeezes, and you feel that the big scarred hand is not quite steady.')
          ] },
        { text: '“What does he mean, a man who remembers too much?”',
          effects: { name: 1 },
          then: [
            N('Sigtrygg does not answer at once. He bends, picks up the cup Hrolf left on the sand, and throws it into the fire.'),
            S('sigtrygg', 'Hrolf means a great many things, and most of them are wind.', 'neutral', NOR),
            S('sigtrygg', 'Go to sleep, Ulfr. Long day tomorrow.', 'neutral', NOR),
            T('Children dream. Let the dead sleep. Go to sleep, Ulfr. Every time I get near it, he tells me to sleep.')
          ] },
        { text: '“I don\u2019t need you to stand in front of me, Father.”',
          effects: { kin: -2 },
          then: [
            S('sigtrygg', 'No. You don\u2019t. You\u2019re a man grown, and a better fighter than I ever was at your age.', 'neutral', NOR),
            S('sigtrygg', 'I\u2019ll do it anyway. It\u2019s what fathers are for. Ask your monk; I\u2019m sure their god says something about it.', 'smile', NOR)
          ] }
      ]),
      N('Sigtrygg goes back to his own fire. After a while the men of the *Sea-Wolf* start talking again, and then singing, and then snoring.'),
      G('ch2_night')
    ],

    ch2_night: [
      B('longship_sea_night', 'none', 'drift'),
      A('sea'),
      M('sorrow'),
      N('Late. The fire has burned down to embers. You sit with your back against the *Sea-Wolf*\u2019s hull, listening to the sea come in and go out across the sand, the way it has done every night of your life, wherever you were.'),
      N('Eydis drops down onto the sand beside you with a blanket round her shoulders and a skin of wine she has certainly stolen from Hrolf\u2019s end of the beach.'),
      S('eydis', 'You\u2019re not asleep. You never sleep after a raid. You lie there with your eyes open like a dead fish.', 'smile', NOR),
      IF({ flag: 'monastery_burned' }, [
        S('eydis', 'Hrolf\u2019s crews are toasting you down the beach. \u201cUlfr Fire-Bringer.\u201d Somebody\u2019s making up a verse. It\u2019s terrible. It rhymes \u201cchurch\u201d with \u201clurch\u201d.', 'neutral', NOR),
        S('eydis', 'You don\u2019t look like a man being toasted.', 'sad', NOR)
      ]),
      IF({ flag: 'monks_freed' }, [
        S('eydis', 'Hrolf\u2019s crews are calling you \u201cthe Monk-Herder\u201d down the beach. They think it\u2019s very funny.', 'smile', NOR),
        S('eydis', 'I hit one of them. It was also very funny.', 'smile', NOR)
      ]),
      IF({ flag: 'wynstan_thrall' }, [
        S('eydis', 'Your monk\u2019s asleep in the bilge with his mouth open. He snores in Latin. I didn\u2019t know you could do that.', 'smile', NOR)
      ]),
      IF({ flag: 'eydis_romance' }, [
        N('She leans against you, not pretending to do anything else, and pulls half the blanket across your shoulders. Her hair smells of smoke and salt.'),
        S('eydis', 'I was frightened today. Not of the fyrd. Of you. In the church. You were in there so long, and when you came out you had a face like I\u2019d never seen.', 'sad', NOR)
      ], [
        S('eydis', 'You were in that church a long time. When you came out, you had a face like I\u2019d never seen. Like someone had shown you a ghost.', 'neutral', NOR)
      ]),
      IF({ item: 'charter' }, [
        C('Eydis is watching you. The charter is a stiff square against your chest.', [
          { text: 'Tell her what you found.',
            effects: { bond: { eydis: 1 }, flag: 'ch2_told_eydis_charter' },
            then: [
              S('player', 'I found something. In the church. A parchment with my father\u2019s seal on it.', 'neutral', NOR),
              IF({ flag: 'ch2_charter_read' }, [
                S('player', 'It gives Haldwick to my uncle Osric if my father dies without an heir. It was written a week before the raid. A *week*, Eydis.', 'angry', NOR)
              ], [
                S('player', 'I can\u2019t read it. But it\u2019s Haldwick\u2019s seal. My father\u2019s. In a chest in a monastery on the other side of Northumbria, waiting for someone. I don\u2019t know who.', 'neutral', NOR)
              ]),
              N('Eydis is quiet for a long time. She takes a long pull of the stolen wine and passes it to you.'),
              IF({ flag: 'ch2_charter_read' }, [
                S('eydis', 'A week before. So somebody knew. Your uncle knew.', 'neutral', NOR),
                S('eydis', 'Then if it\u2019s true, brother, I\u2019ll hold him down while you cut his throat. That\u2019s what sisters are for.', 'angry', NOR)
              ], [
                S('eydis', 'Then get your monk to read it. And if it says what your face says it says, I\u2019ll hold whoever it is down while you cut his throat. That\u2019s what sisters are for.', 'angry', NOR)
              ]),
              S('eydis', '...Does Father know?', 'neutral', NOR),
              S('player', 'No.', 'neutral', NOR),
              N('She looks up the beach at the *Grey Mare*\u2019s fire, where Sigtrygg sits alone, as he always does, with a cup he is not drinking.'),
              S('eydis', 'Maybe don\u2019t tell him yet. He gets... strange. About that night. He always has.', 'sad', NOR),
              T('She\u2019s noticed it too. All these years I thought it was only me.')
            ] },
          { text: 'Keep it to yourself.',
            then: [
              S('player', 'It was a church. Everything in there looks like a ghost.', 'neutral', NOR),
              S('eydis', 'Liar.', 'smile', NOR),
              N('But she does not push. She never pushes, with this. She just sits beside you, shoulder to shoulder, as she has sat beside you since you were both too small to hold a spear.'),
              T('One day I\u2019ll tell her. When I know what it means. When I know what I\u2019m going to do about it.')
            ] }
        ])
      ], [
        S('player', 'Maybe they did. Old churches are full of ghosts.', 'neutral', NOR),
        S('eydis', 'Hm. Christian ghosts. They must be very boring. All that singing.', 'smile', NOR),
        N('She sits beside you, shoulder to shoulder, as she has sat beside you since you were both too small to hold a spear.')
      ]),
      N('After a while her head drops onto your shoulder, and her breathing slows. You don\u2019t move. You watch the sea.'),
      T('Fifteen years I\u2019ve been Ulfr. Sigtrygg\u2019s son. Eydis\u2019s brother. The Saxon in the Danish ship. I thought that was a thing I\u2019d settled.'),
      T('Today a monk heard Northumbria in my voice in three words. And Hrolf sat by my fire and asked me what I remember.'),
      IF({ item: 'charter' }, [
        T('And there is a piece of calfskin against my heart with my father\u2019s seal on it, saying something somebody wanted kept safe. Something somebody planned.')
      ]),
      T('I don\u2019t know what I am any more. Maybe I never did. Maybe I was just never asked.'),
      G('ch2_end')
    ],

    /* =================================================================== CLOSE */
    ch2_end: [
      CS([
        { bg: 'longship_sea_night', fx: 'none', camera: 'zoomOut', ambient: 'sea', music: 'sorrow', fade: 'black',
          caption: 'The fires on the beach burn down, one by one, until only the stars are left, and the sea, and the black shapes of the ships.' },
        { bg: 'longship_sea_night', camera: 'panLeft', sfx: 'chain',
          caption: 'On the deck of the *Grey Mare*, among the roped captives, one man is still awake. An old man in a lay-brother\u2019s grey tunic, with a scalp-cut crusted black.' },
        { closeup: { id: 'cenwulf_old', mood: 'sad' },
          caption: 'He has not slept. He has been watching the *Sea-Wolf*\u2019s fire all night, and the young steersman sitting beside it.' },
        { closeup: { id: 'cenwulf_old', mood: 'neutral', detail: 'eyes' },
          caption: 'Something about the way that Dane stands. Something about the way he holds his left hand, curled, as though it still hurts him.' },
        { bg: 'longship_sea_night', camera: 'drift', fade: 'out',
          caption: 'Tomorrow, the ships come home.' }
      ]),
      IF({ flag: 'wynstan_joined' }, [
        E({ quest: { id: 'ch2_wynstan', title: 'The Monk Who Wouldn\u2019t Run', status: 'active', text: 'Brother Wynstan of St. Cuthred\u2019s is travelling with you. He reads, he writes, he has opinions about everything, and he heard Northumbria in your voice in three words.' } })
      ]),
      G('ch3_start')
    ]
  });

  Game.registerChapter({ id: 'ch2', act: 'Act I: The Wolf', number: 2, title: 'The Monastery Raid', start: 'ch2_start' });
})();
