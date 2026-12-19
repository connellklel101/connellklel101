/* Engine test fixture: a tiny self-contained story that exercises EVERY node type,
 * choice option features (if / requires / then / goto / timer / default), a hub with
 * side quests and a confirm continue, all three mini-games and an end screen.
 * Loaded only by tests/engine-sample.html, never by the real game.
 */
(function () {
  'use strict';
  var Game = window.Game;

  Game.registerScenes({
    smp_start: [
      { t: 'chapter', act: 'Test Prologue', title: 'The Sample Night', subtitle: 'Every engine feature, in order', place: 'Haldwick, Northumbria', year: '867' },
      { t: 'bg', bg: 'haldwick_hall_feast', fx: 'embers', camera: 'drift' },
      { t: 'ambient', name: 'fire' },
      { t: 'music', name: 'feast' },
      { t: 'sfx', name: 'horn' },
      { t: 'narrate', text: 'Torchlight, music, dogs under the tables. The great hall of Haldwick is loud with *feasting*.' },
      { t: 'say', who: 'cenwulf', text: 'Again. Feet apart. No, lad, you\u2019re standing like a heron. Again.', mood: 'smile' },
      { t: 'say', who: 'player', text: 'Wooden swords are for babies. Let me hold yours.' },
      { t: 'think', text: 'One day I\u2019ll have a real sword. One day **everyone** will listen to me.' },
      { t: 'effects', effects: { codex: 'cenwulf', quest: { id: 'smp_q', title: 'Learn the Sword', status: 'active', text: 'Cenwulf has promised you a lesson.' } } },
      { t: 'cutscene', shots: [
        { bg: 'haldwick_yard_night', fx: 'fog', camera: 'zoomIn', fade: 'in', caption: 'Moonlight on the palisade. Somewhere a bolt slides back.', ambient: 'night' },
        { closeup: { id: 'hooded_man', mood: 'neutral', detail: 'ring' }, caption: 'A hand on the bar of the postern gate.', fade: 'white' },
        { closeup: { id: 'hrolf', mood: 'angry', detail: 'eyes' }, who: 'hrolf', text: 'There\u2019s the whelp. Our friend paid for the whole litter.', lang: 'norse', fade: 'red', sfx: 'sword' },
        { bg: 'haldwick_hall_burning', fx: 'embers', camera: 'shake', who: 'sigtrygg', text: 'Touch him, Hrolf, and you\u2019ll answer to me.', lang: 'norse', mood: 'angry', fade: 'out' }
      ] },
      { t: 'say', who: 'sigtrygg', text: 'Name, boy?', lang: 'english', mood: 'neutral' },
      { t: 'choice', prompt: 'What do you say?', options: [
        { text: '\u201CAldric. Son of Eadwulf.\u201D', effects: { name: 1, kin: 5, flag: 'name_said' },
          then: [{ t: 'say', who: 'sigtrygg', text: 'Brave. A brave fool, like his father.', lang: 'norse' }] },
        { text: '*(Say nothing. Stare.)*', effects: { name: -1, flag: 'stayed_silent' }, hint: 'Sigtrygg will remember this',
          then: [{ t: 'say', who: 'sigtrygg', text: 'Not a word. Not a tear. Look at those eyes.', lang: 'norse', mood: 'smile' }] },
        { text: '*(Spit at him.)*', effects: { name: -1, army: 5, flag: 'spat_at_sigtrygg' },
          requires: { min: { kin: 50 } }, requiresText: 'Requires Kin: Honoured' },
        { text: 'This option is hidden by its if-condition.', if: { min: { silver: 1000000 } } }
      ] },
      { t: 'effects', effects: { playerName: 'Ulfr', playerAge: 'adult', silver: 15, oath: 1, item: 'thor_hammer', church: -12, folk: 8, codex: ['sigtrygg', 'hrolf'] } },
      { t: 'wait', ms: 300 },
      { t: 'save' },
      { t: 'if', cond: { any: [{ flag: 'name_said' }, { flag: 'stayed_silent' }] },
        then: [{ t: 'say', who: 'eydis', text: 'You\u2019re brooding again, {player}. You brood like a Christian. You have {silver} silver and {oath} Oath-Token.', mood: 'smile' }],
        else: [{ t: 'say', who: 'eydis', text: 'This line should never play in the sample.' }] },
      { t: 'if', cond: { not: { item: 'thor_hammer' } }, then: [{ t: 'narrate', text: 'Never shown.' }] },
      { t: 'say', who: 'dane_warrior', name: 'Ketil', text: 'Name override test: I am Ketil, not just \u201CDane\u201D.' },
      { t: 'goto', scene: 'smp_hub' }
    ],

    smp_hub: [
      { t: 'hub', id: 'smp_hub', title: 'Winter at the Steading', bg: 'steading_winter', fx: 'snow',
        text: 'Snow lies deep around Sigtrygg\u2019s steading. The ships are drawn up for the winter. There is time, for now, to help people.',
        options: [
          { text: 'Help the thrall Gytha', scene: 'smp_sq_a', done: 'sq_smp_a_done', tag: 'Side quest', desc: 'She has asked to speak with you alone.' },
          { text: 'Hunt the Hagwood Boar', scene: 'smp_sq_b', done: 'sq_smp_b_done', tag: 'Side quest', if: { min: { silver: 0 } } },
          { text: 'Never visible option', scene: 'smp_sq_a', if: { min: { silver: 1000000 } }, tag: 'Hidden' }
        ],
        continue: { text: 'Sail for St. Cuthred\u2019s', scene: 'smp_fight', confirm: true } }
    ],

    smp_sq_a: [
      { t: 'bg', bg: 'steading_winter', fx: 'snow' },
      { t: 'say', who: 'gytha', text: 'You speak English. I heard you in your sleep. Will you help me, Saxon?', lang: 'english', mood: 'sad' },
      { t: 'choice', options: [
        { text: 'Help her.', effects: { folk: 10, kin: -5, codex: 'gytha' } },
        { text: 'Walk away.', effects: { kin: 3 } }
      ] },
      { t: 'effects', effects: { flag: 'sq_smp_a_done', quest: { id: 'smp_thrall', title: 'The Thrall\u2019s Bargain', status: 'done', text: 'You heard Gytha out.' } } },
      { t: 'goto', scene: '@hub' }
    ],

    smp_sq_b: [
      { t: 'bg', bg: 'forest_winter_hunt', fx: 'snow' },
      { t: 'combat', config: { mode: 'duel', enemies: ['boar'], title: 'The Boar of Hagwood', bg: 'forest_winter_hunt', loseMode: 'retry', allies: ['eydis'] },
        branches: { win: [{ t: 'effects', effects: { item: 'boar_tusk', bond: { eydis: 1 } } }] } },
      { t: 'effects', effects: { flag: 'sq_smp_b_done' } },
      { t: 'goto', scene: '@hub' }
    ],

    smp_fight: [
      { t: 'chapter', act: 'Test Act I', title: 'Steel and Silence', place: 'Jorvik', year: '882' },
      { t: 'bg', bg: 'holmgang_dawn', fx: 'dust' },
      { t: 'say', who: 'bjarki', text: 'Your son? Your *thrall*, you mean.', mood: 'angry' },
      { t: 'combat', config: { mode: 'holmgang', enemies: ['bjarki'], title: 'Holmgang: Ulfr vs Bjarki', bg: 'holmgang_dawn', shields: 3, firstBlood: true, allowYield: true, loseMode: 'branch' },
        branches: {
          win: [{ t: 'effects', effects: { army: 10, flag: 'bjarki_dead' } }],
          lose: [{ t: 'effects', effects: { kin: -10, flag: 'lost_to_bjarki' } }],
          yield: [{ t: 'effects', effects: { kin: -10, flags: { lost_to_bjarki: true, yielded_to_bjarki: true } } }]
        } },
      { t: 'shieldwall', config: { mission: 'ashby_ridge', title: 'The Ford at Ashby Ridge', bg: 'ashby_ford', allies: { eydis: true } },
        branches: { betrayed: [{ t: 'narrate', text: 'Hrolf\u2019s men step back. The wall breaks.' }] } },
      { t: 'stealth', config: { mission: 'ch4_bathhouse', title: 'The Boar\u2019s Head', bg: 'jorvik_night_ruins', armour: 'wool',
        lines: [{ who: 'hooded_man', text: 'You\u2019re late.', lang: 'english' }, { who: 'hrolf', text: 'You\u2019re paying.', lang: 'english' }] },
        branches: {
          success: [{ t: 'effects', effects: { flags: { knows_osric_traitor: true, heard_finish_it: true } } }],
          partial: [{ t: 'effects', effects: { flag: 'knows_osric_traitor' } }],
          caught: [{ t: 'effects', effects: { army: -10 } }]
        } },
      { t: 'say', who: 'beornoth', text: 'The Danes are breaking! Take that one alive!', mood: 'angry' },
      { t: 'choice', prompt: 'Spears close in. Decide!', timer: 8, options: [
        { text: 'Surrender.', default: true, effects: { crown: 5, flag: 'captured_by_beornoth' }, goto: 'smp_end' },
        { text: 'Fight on.', effects: { army: 5, hp: -30 }, then: [{ t: 'narrate', text: 'A shield rim catches your temple.' }], goto: 'smp_end' }
      ] }
    ],

    smp_end: [
      { t: 'end', title: 'End of the Sample', text: 'The engine ran every node type. Here is how the world sees you now.',
        summary: [
          { text: 'You told Sigtrygg your true name.', if: { flag: 'name_said' } },
          { text: 'You said nothing, and Sigtrygg named you Ulfr.', if: { flag: 'stayed_silent' } },
          { text: 'You know who opened the postern.', if: { flag: 'knows_osric_traitor' } },
          { text: 'Beornoth\u2019s men took you alive.', if: { flag: 'captured_by_beornoth' } },
          { text: 'This line never shows.', if: { min: { silver: 1000000 } } }
        ],
        next: { title: 'Act II: The Saxon Court', text: 'In chains before a Saxon king, you will have to decide who you are. Your uncle is coming to dinner.' } }
    ]
  });

  Game.registerChapter({ id: 'smp_prologue', act: 'Test Prologue', number: 0, title: 'The Sample Night', start: 'smp_start' });
  Game.registerChapter({ id: 'smp_ch1', act: 'Test Act I', number: 1, title: 'Steel and Silence', subtitle: 'A holmgang, a betrayal, a whisper in the dark', start: 'smp_fight' });
})();
