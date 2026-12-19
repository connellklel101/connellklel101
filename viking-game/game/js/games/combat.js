/* The Wolf of Two Bloods — Game.Combat
 *
 * A turn-based "telegraph" duel. Every exchange the enemy shows what he is about to
 * do (in words and an icon). Some enemies lie with their bodies (feints) and most liars
 * have a tell. The player answers with one action; the exchange resolves; repeat.
 *
 *   Game.Combat.start(config) -> Promise<{ result: 'win'|'lose'|'yield', hp }>
 *
 * Config (ENGINE.md section 10):
 *   { mode: 'duel'|'holmgang'|'gauntlet', enemies: ['bjarki'] | [{ id, name }], title, bg,
 *     firstBlood, shields, allowYield, loseMode: 'branch'|'retry', tutorial, allies: ['eydis'] }
 *
 * The file has three parts:
 *   1. DATA    weapons, enemy roster (stats, AI weights, telegraphs, tells, barks), allies
 *   2. ENGINE  a pure rules engine (no DOM) so fights can also be simulated headless
 *   3. VIEW    the overlay: cards, intent telegraph, holmgang cloak, log, actions,
 *              parry timing ring, how-to-play panel, intro and result screens
 *
 * Optional modules used when present: Game.UI (overlay), Game.Art (background and
 * portraits), Game.Audio (sfx), Game.State (Kin -5 on a holmgang retreat), Game.Debug
 * (autoResolve), Game.util (seeded rng).
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;

  /* ======================================================================== helpers */
  function rnd() {
    try { if (Game.util && typeof Game.util.rng === 'function') return Game.util.rng(); } catch (e) { /* ignore */ }
    return Math.random();
  }
  function chance(p) { return rnd() < p; }
  function pick(a) { return a && a.length ? a[Math.floor(rnd() * a.length)] : ''; }
  function clamp(v, lo, hi) { return v < lo ? lo : v > hi ? hi : v; }
  function randInt(lo, hi) { return lo + Math.floor(rnd() * (hi - lo + 1)); }
  function own(o, k) { return Object.prototype.hasOwnProperty.call(o, k); }
  function assign(t) {
    for (var i = 1; i < arguments.length; i++) {
      var s = arguments[i];
      if (s) for (var k in s) if (own(s, k)) t[k] = s[k];
    }
    return t;
  }
  function fill(s, map) {
    return String(s == null ? '' : s).replace(/\{(\w+)\}/g, function (m, k) { return map && map[k] != null ? map[k] : m; });
  }
  function cap(s) { s = String(s || ''); return s.charAt(0).toUpperCase() + s.slice(1); }
  /* Capitalise the first letter of each sentence ("the boar charges. the wolf\u2026"). */
  function capSent(s) {
    return String(s == null ? '' : s).replace(/(^|[.!?]\s+|[.!?]\*\*\s+|\u201C|^\*)([a-z])/g, function (m, a, b) { return a + b.toUpperCase(); });
  }
  function esc(s) {
    return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
      return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
    });
  }
  /* escape, then **bold** and *italic* */
  function rich(s) {
    return esc(s).replace(/\*\*([^*]+)\*\*/g, '<b>$1</b>').replace(/\*([^*]+)\*/g, '<i>$1</i>');
  }
  function settings() { return (Game.state && Game.state.settings) || {}; }
  function reduceMotion() { return !!settings().reduceMotion; }
  function sfx(name) {
    try { if (Game.Audio && typeof Game.Audio.sfx === 'function') Game.Audio.sfx(name); } catch (e) { /* ignore */ }
  }
  function flags() {
    if (!Game.state) return {};
    if (!Game.state.flags || typeof Game.state.flags !== 'object') Game.state.flags = {};
    return Game.state.flags;
  }
  function interp(text) {
    try { if (Game.State && typeof Game.State.interpolate === 'function') return Game.State.interpolate(text); } catch (e) { /* ignore */ }
    return text;
  }

  /* ======================================================================== 1. DATA */

  /* Difficulty multipliers. Game.state.settings.difficulty: 'story' | 'normal' | 'hard'. */
  var DIFF = {
    story:  { label: 'Story',  eDmg: 0.6,  pDmg: 1.25, win: 1.45, feint: 0.45, eHp: 0.85 },
    normal: { label: 'Normal', eDmg: 1,    pDmg: 1,    win: 1,    feint: 1,    eHp: 1 },
    hard:   { label: 'Hard',   eDmg: 1.25, pDmg: 0.95, win: 0.8,  feint: 1.35, eHp: 1.1 }
  };
  function difficultyKey() { var d = settings().difficulty; return DIFF[d] ? d : 'normal'; }

  var HEAVY_WOUND = 18;     // a single hit this big (or a bleeding heavy blow) is a "heavy wound"
  var BLEED_TICK = 3;       // hp lost per exchange while bleeding
  var EDGE = 3;             // holmgang: |pos| >= 3 is one foot off the cloak
  var OUT = 4;              // |pos| >= 4 is both feet off: the duel is lost

  var WEAPONS = {
    sword: {
      name: 'Sword', noun: 'sword', light: 11, heavy: 22, lightCost: 10, heavyCost: 24, parry: 1.3,
      shield: true, riposte: 8,
      perk: 'Best parry window, and a perfect parry earns a free riposte.'
    },
    bearded_axe: {
      name: 'Bearded Axe', noun: 'axe', light: 12, heavy: 26, lightCost: 11, heavyCost: 26, parry: 1.0,
      shield: true, hook: true,
      perk: 'A heavy blow against a raised shield hooks it down and leaves him open.'
    },
    dane_axe: {
      name: 'Dane Axe', noun: 'Dane axe', light: 15, heavy: 34, lightCost: 14, heavyCost: 30, parry: 0.8,
      shield: false, hook: true, twoHanded: true,
      perk: 'Two hands, no shield: enormous blows that hook guards, but your blocks are made with the haft and leak.'
    },
    spear: {
      name: 'Spear', noun: 'spear', light: 11, heavy: 21, lightCost: 10, heavyCost: 24, parry: 0.9,
      shield: true, reach: true,
      perk: 'Reach: you strike first when blows are traded, and a set spear punishes a charge.'
    },
    seax: {
      name: 'Seax', noun: 'seax', light: 6, heavy: 16, lightCost: 6, heavyCost: 18, parry: 1.1,
      shield: true, fast: true, flurry: 2,
      perk: 'Very fast: light attacks stab twice and land first. Little damage, a lot of bleeding.'
    }
  };

  /* What the enemy is about to do. `atk` = it is an attack on you. */
  var INTENTS = {
    high:       { label: 'High strike',        atk: true,  kind: 'light' },
    low:        { label: 'Low strike',         atk: true,  kind: 'light' },
    heavy:      { label: 'Heavy blow',         atk: true,  kind: 'heavy' },
    bash:       { label: 'Shield rush',        atk: true,  kind: 'bash' },
    charge:     { label: 'Charge (unblockable)', atk: true, kind: 'charge' },
    guard_high: { label: 'Guarding high',      atk: false },
    guard_low:  { label: 'Guarding low',       atk: false },
    parry:      { label: 'Waiting to counter', atk: false },
    circle:     { label: 'Circling',           atk: false },
    recover:    { label: 'Off-balance',        atk: false },
    drawn:      { label: 'Turned away',        atk: false }
  };
  var BEAST_LABELS = {
    boar: { low: 'Tusk sweep', heavy: 'Rearing slam', charge: 'Charge (unblockable)', circle: 'Circling' },
    wolf: { high: 'Leap for the throat', low: 'Low lunge', circle: 'Circling' }
  };

  /* Good answers to each (true) enemy action: used for tutorial highlights, the help
   * panel, and to tell when a feint fooled you or when you read it. */
  var ANSWERS = {
    high: ['block_high', 'parry', 'dodge'],
    low: ['block_low', 'parry'],
    heavy: ['dodge', 'bash', 'parry'],
    bash: ['dodge'],
    charge: ['dodge'],
    guard_high: ['light_low', 'heavy', 'bash', 'kick'],
    guard_low: ['light_high', 'heavy', 'bash', 'kick'],
    parry: ['heavy', 'bash', 'kick'],
    circle: ['light_high', 'light_low'],
    recover: ['heavy', 'light_high', 'light_low', 'berserk'],
    drawn: ['heavy', 'light_high', 'light_low', 'berserk']
  };

  /* What a lying body can pretend to be, by true action. Filtered by what the enemy can do. */
  var LIES = {
    high: ['low', 'heavy', 'guard_low'],
    low: ['high', 'guard_high'],
    heavy: ['bash', 'high', 'low'],
    bash: ['heavy', 'guard_high'],
    charge: ['circle', 'heavy'],
    guard_high: ['high', 'heavy'],
    guard_low: ['low', 'heavy'],
    parry: ['guard_high', 'guard_low'],
    circle: ['charge', 'low', 'high']
  };

  /* ------------------------------------------------------------------ telegraph text
   * {n} name, {w} his weapon, {ally} the ally he turns on.
   */
  var TELE = {
    warrior: {
      high: [
        '{n} shifts his weight onto his back foot and lifts his {w}. An overhead blow is coming.',
        '{n} cocks his {w} up beside his ear. He is aiming at your helm.',
        '{n}\u2019s eyes go to your face and his shoulder rolls up and back. It will come high.'
      ],
      low: [
        '{n} drops his shoulder and bends his knees. He means to cut at your legs.',
        '{n}\u2019s {w} dips below his shield rim, hunting for your shins.',
        '{n} sinks low and stares at your front foot.'
      ],
      heavy: [
        '{n} plants his back foot and drags his {w} up with both hands. A great blow is coming.',
        '{n} draws the {w} all the way back, chest open, teeth bared. Whatever it hits, it will break.',
        '{n} lets his guard drift wide and winds up for a killing stroke.'
      ],
      bash: [
        '{n} turns his shield boss toward you and lowers his head. He means to ram you.',
        '{n} sets his shoulder behind his shield and digs in his toes to rush you.'
      ],
      guard_high: [
        '{n} hunkers behind his shield, rim at eye height. His shins are bare.',
        '{n} lifts his shield to his nose and waits. Everything below his belt is open.'
      ],
      guard_low: [
        '{n} crouches with his shield low and angled. His head and shoulders sit above the rim.',
        '{n} drops his shield to cover his legs. His neck and shoulders are open.'
      ],
      guard_high_ns: ['{n} holds his {w} high across his face. His legs are open.'],
      guard_low_ns: ['{n} holds his {w} low across his thighs. His head is open.'],
      parry: [
        '{n} holds his {w} forward, point at your eyes, and waits for you to commit.',
        '{n} stands very still, blade angled across his body. He wants you to swing first.'
      ],
      charge: ['{n} lowers his head and rushes you with everything he has.'],
      circle: ['{n} circles to your left, weighing you up.', '{n} steps wide, testing your footwork.'],
      recover: [
        '{n} stumbles, off-balance and gasping. An opening!',
        '{n}\u2019s guard is down and his feet are tangled. Hit him!'
      ],
      drawn: ['{n} turns on {ally}, his side half-turned to you!']
    },
    trainer: {
      high: [
        'Sigtrygg raises his practice sword above his shoulder, slow enough to read. It will come high.',
        'The old man\u2019s elbow lifts and his eyes go to your helm.'
      ],
      low: [
        'Sigtrygg bends his knees and lets the wooden blade drop toward your shins.',
        'Sigtrygg\u2019s gaze falls to your feet. He is going low.'
      ],
      heavy: [
        'Sigtrygg heaves the practice sword back with both hands, bellowing like a bull. A great blow.',
        'Sigtrygg plants his feet and swings the wooden blade back as far as it will go.'
      ],
      bash: [
        'Sigtrygg sets his great shield before him and lowers his grey head. He will run you over.',
        'Sigtrygg hunches behind his shield like a bull about to charge a fence.'
      ],
      guard_high: ['Sigtrygg settles behind his shield, rim at his beard. His knees are open.'],
      guard_low: ['Sigtrygg lowers his shield to guard his legs. His shoulders are open.'],
      guard_high_ns: ['Sigtrygg holds the practice sword across his face. His legs are open.'],
      guard_low_ns: ['Sigtrygg holds the practice sword low. His head is open.'],
      recover: ['Sigtrygg puffs and stumbles. \u201cNow, boy! Now!\u201d', 'The old man is off his feet for a heartbeat. An opening!'],
      circle: ['Sigtrygg circles you, grinning.'],
      drawn: ['Sigtrygg turns toward {ally}.']
    },
    berserk: {
      charge: [
        '{n} bites his shield rim and howls. He is coming for you with everything he has; nothing you hold will stop that.',
        'Foam in his beard, {n} lowers his head and gathers himself to charge.'
      ],
      circle: ['{n} prowls from side to side, laughing at nothing.', '{n} beats his chest and spits, circling.'],
      recover: ['{n} has overrun himself and is turning, slow and heavy. An opening!'],
      drawn: ['{n} roars and goes for {ally}!']
    },
    boar: {
      low: ['The boar lowers its head and swings its tusks at your knees.', 'The boar\u2019s snout drops. The tusks hook toward your legs.'],
      heavy: [
        'The boar rears up on its hind legs, forefeet high. It will slam down on you with all its weight.',
        'The boar heaves its front half off the ground, squealing. It means to crush you.'
      ],
      charge: [
        'The boar paws the frozen earth, head down, breath smoking. It is going to charge.',
        'The boar backs off two steps and lowers its tusks. Here it comes.'
      ],
      circle: ['The boar trots sideways through the bracken, watching you with one small red eye.', 'The boar grunts and circles, churning up snow.'],
      recover: ['The boar has skidded past you and is struggling to turn. Its flank is open!', 'The boar staggers, blowing hard. Its side is bare.'],
      drawn: ['The boar wheels toward {ally}, tusks low. Its flank is turned to you!']
    },
    wolf: {
      high: ['The wolf gathers its haunches. It will leap for your throat.', 'The wolf\u2019s eyes fix on your neck; its back legs bunch.'],
      low: ['The wolf slinks low, ears flat. It is going for your legs.', 'The wolf darts in low, snapping at your ankles.'],
      circle: ['The wolf circles, low and quick: too quick for a heavy swing.', 'The wolf trots a wide ring around you, tongue lolling.'],
      recover: ['The wolf yelps and scrambles. It is off its feet!'],
      drawn: ['The wolf darts at {ally}!']
    }
  };

  /* ------------------------------------------------------------------ outcome text pools */
  var PARTS_MAN = ['forearm', 'thigh', 'shoulder', 'side', 'cheek', 'hip'];
  var PARTS_BEAST = ['flank', 'shoulder', 'haunch', 'neck'];

  /* ------------------------------------------------------------------ the enemy roster
   * dmg: base damage by attack kind (light = high/low strikes).
   * weights: how often each action is chosen (situational modifiers apply).
   * honesty: chance the telegraph tells the truth. tellChance: chance a lie shows a tell.
   * weak: chance Wolf's Howl makes him flinch. flee: chance per exchange to run when low.
   */
  var ENEMIES = {
    sigtrygg_training: {
      name: 'Sigtrygg', title: 'Your foster father \u00B7 practice blades', portrait: 'sigtrygg', style: 'trainer',
      lang: 'norse', w: 'practice sword', training: true, coach: true,
      hp: 110, dmg: { light: 5, heavy: 9, bash: 3 }, shield: 200, honesty: 0.8, tellChance: 1, weak: 0,
      weights: { high: 3, low: 3, heavy: 1.4, bash: 1, guard_high: 1.6, guard_low: 1.6 },
      script: ['high', 'low', 'guard_low', 'heavy', 'guard_high', 'bash', 'high', 'low'],
      tells: [' But the old man is smiling into his beard.', ' But his eyes are laughing at you.', ' He winks.'],
      barks: {
        intro: ['Feet apart, boy. Wider. You stand like a heron waiting for a fish.'],
        hit: ['Dead. Well, a little dead.', 'That one would have cost you an ear.', 'And that is why we wear helmets.'],
        miss: ['Good!', 'Better.', 'Hm. Not bad.'],
        hurt: ['Ha! Again, if you can.', 'Thor\u2019s beard, that stung.', 'Oho! The pup bites.'],
        low: 'My old bones. Finish it, then.',
        defeat: 'Enough! Enough. You\u2019ll do, boy. You\u2019ll do.',
        victory: 'Dead. Twice over. Up. Again.'
      }
    },
    bjarki: {
      name: 'Bjarki', title: 'Nephew of Hrolf', portrait: 'bjarki', style: 'warrior', lang: 'norse', w: 'axe',
      hp: 135, dmg: { light: 13, heavy: 25, bash: 7 }, shield: 100, honesty: 0.66, tellChance: 0.75, weak: 0,
      weights: { high: 3, low: 2.2, heavy: 2.2, bash: 1.6, guard_high: 0.9, guard_low: 0.7 },
      overcommit: 3,
      overcommitText: 'Bjarki\u2019s face goes red with fury. He abandons all caution and heaves his axe up for one enormous blow: honest, wild and slow.',
      tells: [' But a grin tugs at the corner of his mouth.', ' But he glances at the crowd first.', ' His front foot is oddly light.'],
      barks: {
        intro: ['I\u2019ll send you back to your Christ in pieces, thrall.', 'Look at him, all of you! The Saxon dog stands on two legs!'],
        hit: ['Did that hurt, thrall?', 'Bleed, Saxon!', 'Ha! Like cutting cheese.'],
        miss: ['Stand still and fight!', 'Lucky. Lucky dog.', 'Hide behind your shield, then. Hide!'],
        hurt: ['Gah! You\u2019ll pay for that!', 'A scratch!', 'Dog!'],
        low: 'Not like this. Not to a Saxon.',
        defeat: 'Enough\u2026 enough. The gods have\u2026 the gods\u2026',
        victory: 'Kneel, dog. Kneel in front of them all.'
      }
    },
    bjarki_brother: {
      name: 'Bjarki\u2019s Brother', title: 'Kin of Hrolf \u00B7 blood-feud', portrait: 'bjarki_brother', style: 'warrior', lang: 'norse', w: 'axe',
      hp: 160, dmg: { light: 15, heavy: 28, bash: 9 }, shield: 120, honesty: 0.8, tellChance: 0.7, weak: 0,
      weights: { high: 2, low: 1.4, heavy: 3, bash: 2.4, guard_high: 1.2, guard_low: 1 },
      combos: { bash: { next: 'heavy', p: 0.5 } }, desperate: true,
      tells: [' His jaw clenches a moment too early.', ' He grunts before he moves, and he never grunts before a real blow.'],
      barks: {
        intro: ['My brother\u2019s blood is still on your hands, Saxon. I\u2019ve come to wash it off.'],
        hit: ['That\u2019s for Bjarki.', 'Feel that? He felt worse.', 'Bleed for him.'],
        miss: ['Stand and die!', 'You can\u2019t run forever.'],
        hurt: ['Ngh. Again, then.', 'You\u2019ll have to do better.'],
        low: 'Brother\u2026 I\u2019m sorry\u2026',
        defeat: '\u2026Bjarki\u2026',
        victory: 'Now it\u2019s even.'
      }
    },
    fyrdman: {
      name: 'Saxon Fyrdman', tn: 'the fyrdman',  title: 'Farmer with a spear', portrait: 'saxon_warrior', style: 'warrior', lang: 'english', w: 'spear',
      hp: 50, dmg: { light: 8, heavy: 14, bash: 5 }, shield: 50, honesty: 0.92, tellChance: 0.9, weak: 0.85, flee: 0.3,
      weights: { high: 2.2, low: 2.2, heavy: 0.6, bash: 0.6, guard_high: 2, guard_low: 1.6 },
      tells: [' He looks away from where he is aiming.', ' His lips are moving: praying, not aiming.'],
      barks: {
        intro: ['Stay back! Stay back, heathen, I\u2019ll do it, I swear I will!', 'God help me. God help me.'],
        hit: ['I got him! I got him!', 'Christ forgive me!'],
        miss: ['Mother of God\u2014', 'Stay away from me!'],
        hurt: ['Ahh! Please\u2014', 'My arm!'],
        low: 'Please\u2026 I\u2019ve got children\u2026 please.',
        flee: '*He throws down his spear and runs for the hedgerow, sobbing.*',
        defeat: '*He folds over his spear and does not get up.*',
        victory: 'Is he\u2026 is he down? Lord be praised.'
      }
    },
    saxon_spearman: {
      name: 'Saxon Spearman', tn: 'the spearman',  title: 'Shield-wall veteran', portrait: 'saxon_warrior', style: 'warrior', lang: 'english', w: 'spear',
      hp: 85, dmg: { light: 12, heavy: 20, bash: 5 }, shield: 70, honesty: 0.85, tellChance: 0.8, weak: 0.25,
      reach: true, dodgeOpens: true,
      weights: { high: 3, low: 2.6, heavy: 1, bash: 0.3, guard_high: 1, guard_low: 1 },
      tells: [' His back hand slides down the shaft: he is shortening his grip for something else.', ' The spear-point wavers, as if inviting you in.'],
      barks: {
        intro: ['Keep your distance, Dane. My spear\u2019s longer than your arm.'],
        hit: ['Too close, heathen.', 'That\u2019s the sharp end. Want the rest?'],
        miss: ['Hold still!', 'Slippery bastard.'],
        hurt: ['Get off me!', 'Too close, too close!'],
        low: 'Brothers! To me!',
        defeat: '*He sinks to his knees, still gripping the shaft.*',
        victory: 'Back to the sea with you.'
      }
    },
    saxon_thegn: {
      name: 'Saxon Thegn', tn: 'the thegn',  title: 'Sworn man of his lord', portrait: 'saxon_warrior', style: 'warrior', lang: 'english', w: 'sword',
      hp: 150, dmg: { light: 14, heavy: 27, bash: 8 }, shield: 150, honesty: 0.7, tellChance: 0.6, weak: 0,
      parryStance: true,
      weights: { high: 2, low: 2, heavy: 1.4, bash: 1.2, guard_high: 1.4, guard_low: 1.2, parry: 1.6 },
      tells: [' His shield edges a finger\u2019s breadth out of line, deliberately.', ' He breathes out slowly, the way a man does before a trick.'],
      barks: {
        intro: ['I have killed better Danes than you before breakfast. Come, then.'],
        hit: ['Discipline, heathen. You have none.', 'You swing like a ploughboy.'],
        miss: ['Patience.', 'Hm. Not entirely untaught.'],
        hurt: ['\u2026A fair blow.', 'You will pay for that in blood.'],
        low: 'God, give me strength for one more.',
        defeat: 'Tell my lord\u2026 I held.',
        victory: 'Kneel, and I\u2019ll make it quick.'
      }
    },
    raider: {
      name: 'Raider', tn: 'the raider',  title: 'Sea-wolf of the Great Army', portrait: 'dane_warrior', style: 'warrior', lang: 'norse', w: 'axe',
      hp: 90, dmg: { light: 12, heavy: 23, bash: 6 }, shield: 70, honesty: 0.8, tellChance: 0.8, weak: 0.35,
      weights: { high: 2.4, low: 1.6, heavy: 3, bash: 1, guard_high: 0.6, guard_low: 0.4 },
      combos: { high: { next: 'heavy', p: 0.35 } },
      tells: [' He shouts before he moves, and raiders who shout first are bluffing.', ' He licks his lips.'],
      barks: {
        intro: ['Silver or blood, friend. I\u2019m not fussy which.'],
        hit: ['Ha! Another for the ravens!', 'Down you go!'],
        miss: ['Damn your shield!', 'Stand still!'],
        hurt: ['Odin\u2019s eye!', 'Bastard!'],
        low: 'Not here. Not in the mud\u2026',
        defeat: '*He goes down, still cursing.*',
        victory: 'Your silver, then.'
      }
    },
    berserker: {
      name: 'Berserker', tn: 'the berserker',  title: 'Bear-shirt, red-eyed', portrait: 'dane_warrior', tint: 'berserk', style: 'warrior', lang: 'norse', w: 'axe',
      hp: 160, dmg: { light: 14, heavy: 28, charge: 32 }, shield: 0, honesty: 0.85, tellChance: 0.7, weak: 0,
      noStagger: true,
      weights: { high: 2, low: 1.4, heavy: 2.4, charge: 2.4, circle: 0.6 },
      tells: [' His eyes are clear for a heartbeat: not yet the red madness.', ' He is watching your feet, not your face.'],
      barks: {
        intro: ['*He gnaws his shield rim and laughs at nothing. His eyes are red.*'],
        hit: ['*He howls with delight.*', 'MORE!'],
        miss: ['*He snarls and spits foam.*', 'Stand! STAND!'],
        hurt: ['*He laughs at the wound.*', 'Is that all?'],
        low: '*Blood in his beard, he grins wider.*',
        defeat: '*He falls like a tree, still laughing.*',
        victory: '*He roars over you at the sky.*'
      }
    },
    boar: {
      name: 'Hagwood Boar', tn: 'the boar',  title: 'Beast of the Hagwood', portrait: 'boar', style: 'boar', beast: true,
      hp: 220, dmg: { light: 14, heavy: 22, charge: 30 }, shield: 0, hide: 0.85, honesty: 0.82, tellChance: 0.85, weak: 0,
      bleedy: true,
      weights: { low: 3, heavy: 1.3, charge: 2.2, circle: 1.4 },
      tells: [' But its ears are pricked forward, not pinned back. It is bluffing.', ' But its tail is still swinging lazily.'],
      barks: {
        intro: ['*The boar erupts from the thicket: shoulders as high as a man\u2019s waist, tusks yellow and curved like seax blades.*'],
        hit: ['*It squeals in triumph.*', '*Hot breath and blood on the snow.*'],
        miss: ['*It grunts and wheels.*', '*It churns the snow, furious.*'],
        hurt: ['*It shrieks: a terrible, almost human sound.*', '*It shakes the blow off like rain.*'],
        low: '*It is bleeding hard now, but it does not slow.*',
        defeat: '*The great boar staggers, kneels, and rolls onto its side. Its breath smokes once, twice, and stops.*',
        victory: '*It stands over you, snorting.*'
      }
    },
    wolf: {
      name: 'Wolf', tn: 'the wolf',  title: 'Grey hunter', portrait: 'wolf', style: 'wolf', beast: true,
      hp: 38, dmg: { light: 8, heavy: 12 }, shield: 0, honesty: 0.75, tellChance: 0.8, weak: 0.7, flee: 0.3,
      weights: { high: 2, low: 3, circle: 2 },
      tells: [' But its tail is high: it is only testing you.', ' But it is watching the others, not you.'],
      barks: {
        intro: ['*Grey shapes slip between the trees. Then one comes forward, head low.*'],
        hit: ['*Teeth close and tear.*'],
        miss: ['*It snaps on empty air.*'],
        hurt: ['*It yelps and dances back.*'],
        low: '*It limps, but it will not give up.*',
        flee: '*The wolf breaks away and vanishes into the trees.*',
        defeat: '*The wolf shudders and lies still.*',
        victory: '*The wolves close in.*'
      }
    },
    pict_warrior: {
      name: 'Pictish Warrior', tn: 'the Pict',  title: 'Painted spearman of the north', portrait: 'saxon_warrior', tint: 'pict', style: 'warrior', w: 'spear',
      hp: 95, dmg: { light: 12, heavy: 21, bash: 6 }, shield: 60, honesty: 0.55, tellChance: 0.8, weak: 0.2,
      weights: { high: 2.6, low: 2.6, heavy: 1.2, bash: 1.2, guard_high: 0.8, guard_low: 0.8 },
      tells: [' The blue paint around his eyes crinkles: he is smiling.', ' He is humming under his breath.'],
      barks: {
        intro: ['*His face is painted blue to the hairline. He screams something in a tongue you do not know.*'],
        hit: ['*He whoops and slaps his chest.*'],
        miss: ['*He hisses through his teeth.*'],
        hurt: ['*He spits blood and grins.*'],
        low: '*He chants under his breath, slow and steady.*',
        defeat: '*He falls with his spear still raised.*',
        victory: '*He shrieks over you.*'
      }
    }
  };

  /* Sigtrygg's coaching, keyed by outcome tag. */
  var COACH = {
    cleanBlock: ['Good. The shield is a wall, not a hat.', 'That\u2019s it. Let the wood take it, not your arm.'],
    wrongHeight: ['Watch my shoulders, not my blade. The shoulders tell you where it\u2019s going.', 'Your shield was guarding the wrong half of you, boy.'],
    trade: ['You traded. Trade blows with a better man and you\u2019ll trade your life.', 'Hitting me while I hit you is how brave men die young.'],
    tradeHeavy: ['You hit me, I hit you harder. Bad bargain.'],
    heavyCaught: ['Too slow! The big swing is for when I\u2019m open, not when I\u2019m swinging.'],
    smothered: ['Never swing into a man who\u2019s rushing you. Step aside!'],
    parryPerfect: ['Ha! There! Did you feel that? Again!', 'Like a door slamming. Good!'],
    parryGood: ['Close. Sharper next time.'],
    parryMiss: ['Late. A parry is a heartbeat, not a prayer.'],
    parryBash: ['You can\u2019t parry a shield, boy. Step aside.'],
    dodgeOpen: ['Yes! Let the big ones pass, and make them pay.'],
    dodgeLow: ['A low sweep follows your feet. Block it low instead.'],
    hitOpen: ['Good! When a man stumbles, you don\u2019t wait for him to apologise.'],
    hitOpenSide: ['Yes! Hit where the shield isn\u2019t.'],
    breakGuard: ['That\u2019s how you open a shut door.'],
    intoGuard: ['You hit my shield. My shield thanks you. Look for the open side!'],
    fooled: ['My eyes said one thing and my feet another. Watch the feet, boy.', 'Did you see me smile? I always smile when I lie. Most men have a tell. Learn it.'],
    read: ['Ha! You saw it. Good. Most men have a tell.'],
    wasted: ['I was wide open and you hid behind your shield. Hit me!'],
    bashedBlock: ['A shield can\u2019t stop a shield. Step aside when a man rushes you.'],
    standoff: ['Breathe while you can. Watch me.'],
    lowStam: ['Breathe! A winded man can\u2019t lift his shield.'],
    bleed: ['Bind that cut. Blood on the ground is strength you don\u2019t get back.']
  };
  var COACH_TIPS = {
    high: '\u201cHigh, boy! Shield up!\u201d Block \u25B2, or Parry if you\u2019re brave.',
    low: '\u201cLow! Mind your shins!\u201d Block \u25BC, or Parry.',
    heavy: '\u201cDon\u2019t stand there and take it!\u201d Dodge, or Shield Bash me before it falls.',
    bash: '\u201cA shield can\u2019t stop a shield!\u201d Dodge.',
    guard_high: '\u201cI\u2019m hiding high. Where am I open?\u201d Light \u25BC, or a Heavy to break my guard.',
    guard_low: '\u201cI\u2019m hiding low. Where am I open?\u201d Light \u25B2, or a Heavy.',
    recover: '\u201cNow! Hit me now!\u201d Heavy attack!',
    circle: '\u201cI\u2019m only looking.\u201d Strike first.',
    parry: 'He is waiting to counter. Heavy, Bash or Kick break a counter-stance.',
    charge: 'Nothing blocks a charge. Dodge!',
    drawn: 'He has turned away. Heavy attack!'
  };

  /* ------------------------------------------------------------------ allies */
  var ALLIES = {
    eydis: {
      name: 'Eydis', portrait: 'eydis', hp: 90, strike: 0.4, draw: 0.16, dmg: [7, 11], lang: 'norse',
      strikeText: ['Eydis darts in and opens a cut across {n}\u2019s {part}.', 'Eydis\u2019s spear flicks out and bites {n}\u2019s {part}.', 'Eydis slams her painted shield into {n}\u2019s {part}.'],
      blockText: ['Eydis takes the blow on her painted shield and skids back a pace, cursing.'],
      lines: { strike: ['Ha! Did you see that?', 'Your turn, little brother!', 'Keep it busy!'], draw: ['Over here, pig!', 'Here! Look at me!'], hurt: ['Hel take you!'], down: 'I\u2019m fine, I\u2019m fine, just kill it!' }
    },
    sigtrygg: {
      name: 'Sigtrygg', portrait: 'sigtrygg', hp: 120, strike: 0.38, draw: 0.14, dmg: [9, 13], lang: 'norse',
      strikeText: ['Sigtrygg\u2019s axe comes down on {n}\u2019s {part} like a falling oak.', 'Sigtrygg barges into {n} and hacks at the {part}.'],
      blockText: ['Sigtrygg takes it on his great shield without moving his feet.'],
      lines: { strike: ['There! Now finish him!', 'Old, not dead!'], draw: ['Here, pup! Try an old man!'], hurt: ['Ha! Is that all?'], down: 'Go on\u2026 I\u2019m only resting.' }
    },
    cenwulf: {
      name: 'Cenwulf', portrait: 'cenwulf_old', hp: 60, strike: 0.3, draw: 0.12, dmg: [6, 9], lang: 'english',
      strikeText: ['Cenwulf jabs his spear into {n}\u2019s {part}: an old man\u2019s blow, but a skilled one.'],
      blockText: ['Cenwulf catches it on the shaft of his spear and grunts.'],
      lines: { strike: ['Your father taught me that one.'], draw: ['Here, heathen. Try me.'], hurt: ['Oof. Getting old.'], down: 'Leave me. Fight!' }
    },
    beornoth: {
      name: 'Beornoth', portrait: 'beornoth', hp: 110, strike: 0.38, draw: 0.14, dmg: [9, 12], lang: 'english',
      strikeText: ['Beornoth\u2019s sword licks out and cuts {n}\u2019s {part}.'],
      blockText: ['Beornoth takes it on his shield and doesn\u2019t give an inch.'],
      lines: { strike: ['Wessex sends its regards.'], draw: ['To me, you dog!'], hurt: ['Christ\u2019s bones!'], down: 'Finish it. I\u2019ll live.' }
    },
    wynstan: {
      name: 'Brother Wynstan', portrait: 'wynstan', hp: 40, strike: 0.25, draw: 0.08, dmg: [3, 5], lang: 'english',
      strikeText: ['Wynstan hurls a stone that cracks against {n}\u2019s {part}. He looks as surprised as anyone.'],
      blockText: ['Wynstan dives behind a tree with remarkable speed.'],
      lines: { strike: ['The Lord guides my hand! Mostly.'], draw: ['Not me! Not me!'], hurt: ['Ow!'], down: 'I\u2019ll just\u2026 pray from down here.' }
    },
    dane_warrior: {
      name: 'Dane', portrait: 'dane_warrior', hp: 80, strike: 0.35, draw: 0.14, dmg: [7, 10], lang: 'norse',
      strikeText: ['Your shield-brother hacks at {n}\u2019s {part}.'],
      blockText: ['Your shield-brother takes the blow on his shield.'],
      lines: { strike: ['For Odin!'], draw: ['Here! Me!'], hurt: ['Gah!'], down: 'Keep going\u2026' }
    },
    saxon_warrior: {
      name: 'Saxon', portrait: 'saxon_warrior', hp: 70, strike: 0.33, draw: 0.14, dmg: [6, 9], lang: 'english',
      strikeText: ['The Saxon jabs his spear into {n}\u2019s {part}.'],
      blockText: ['The Saxon catches it on his shield.'],
      lines: { strike: ['Got him!'], draw: ['Here, here!'], hurt: ['Christ!'], down: 'I\u2019m down\u2026' }
    }
  };

  /* ------------------------------------------------------------------ actions */
  var ACTIONS = {
    light_high: { label: 'Light \u25B2', name: 'Light attack, high', key: 'q', icon: 'light_high' },
    light_low:  { label: 'Light \u25BC', name: 'Light attack, low',  key: 'a', icon: 'light_low' },
    heavy:      { label: 'Heavy',        name: 'Heavy attack',       key: 'w', icon: 'heavy' },
    block_high: { label: 'Block \u25B2', name: 'Block high',         key: 'e', icon: 'block_high' },
    block_low:  { label: 'Block \u25BC', name: 'Block low',          key: 'd', icon: 'block_low' },
    parry:      { label: 'Parry',        name: 'Parry (timed)',      key: 'r', icon: 'parry' },
    bash:       { label: 'Shield Bash',  name: 'Shield bash',        key: 'f', icon: 'bash' },
    dodge:      { label: 'Dodge',        name: 'Dodge',              key: 's', icon: 'dodge' },
    kick:       { label: 'Kick',         name: 'Kick',               key: 'g', icon: 'kick' },
    bandage:    { label: 'Bandage',      name: 'Bandage a bleeding wound', key: 'b', icon: 'bandage' },
    breathe:    { label: 'Catch Breath', name: 'Catch your breath',  key: 'c', icon: 'breathe' },
    yield:      { label: 'Yield',        name: 'Yield the fight',    key: 'y', icon: 'yield' },
    howl:       { label: 'Wolf\u2019s Howl', name: 'Wolf\u2019s Howl: +20% damage for 3 exchanges', key: '1', icon: 'howl', valour: 25 },
    holdfast:   { label: 'Hold Fast',    name: 'Hold Fast: blocks cost no stamina for 3 exchanges', key: '2', icon: 'holdfast', valour: 25 },
    berserk:    { label: 'Berserk Strike', name: 'Berserk Strike: a huge, unstoppable blow', key: '3', icon: 'berserk', valour: 100 }
  };
  var MAIN_ACTIONS = ['light_high', 'light_low', 'heavy', 'block_high', 'block_low', 'parry', 'bash', 'dodge', 'kick', 'bandage', 'breathe', 'yield'];
  var ABILITY_ACTIONS = ['howl', 'holdfast', 'berserk'];

  /* ======================================================================== 2. ENGINE */

  function enemyDef(id) {
    if (own(ENEMIES, id)) return ENEMIES[id];
    // Unknown id: a generic raider wearing that character's name.
    var ch = Game.Characters && Game.Characters[id];
    return assign({}, ENEMIES.raider, {
      name: (ch && ch.name) || cap(String(id || 'Warrior').replace(/_/g, ' ')),
      title: (ch && ch.title) || 'Warrior',
      portrait: (ch && ch.portrait) || 'dane_warrior',
      generic: true
    });
  }

  function makeEnemy(spec, F) {
    if (typeof spec === 'string') spec = { id: spec };
    spec = spec || { id: 'raider' };
    var def = enemyDef(spec.id);
    var hp = Math.max(1, Math.round((spec.hp || def.hp) * F.D.eHp));
    var hasShield = def.shield > 0;
    return {
      side: 'enemy', id: spec.id, def: def,
      name: spec.name || def.name,
      tn: spec.name && spec.name !== def.name ? spec.name : (def.tn || spec.name || def.name),
      title: spec.title || def.title,
      portrait: spec.portrait || def.portrait,
      hp: hp, maxHp: hp, stam: 100, maxStam: 100,
      hasShield: hasShield, shield: hasShield ? def.shield : 0, shieldMax: def.shield || 0,
      spares: hasShield ? F.shieldsTotal - 1 : 0,
      bleed: false, forceOpen: false, openReason: '', missStreak: 0, overcommitting: false,
      lastAct: null, prevAct: null, saidLow: false, heavyWound: false
    };
  }

  function makeAlly(spec) {
    if (typeof spec === 'string') spec = { id: spec };
    var def = ALLIES[spec.id];
    if (!def) {
      var ch = Game.Characters && Game.Characters[spec.id];
      def = assign({}, ALLIES.dane_warrior, { name: (ch && ch.name) || cap(String(spec.id).replace(/_/g, ' ')), portrait: (ch && ch.portrait) || spec.id });
    }
    return { id: spec.id, def: def, name: spec.name || def.name, portrait: def.portrait, hp: def.hp, maxHp: def.hp, down: false };
  }

  function normalizeConfig(cfg) {
    cfg = assign({}, cfg || {});
    if (['duel', 'holmgang', 'gauntlet'].indexOf(cfg.mode) < 0) cfg.mode = 'duel';
    var en = cfg.enemies;
    if (!Array.isArray(en) || !en.length) en = en ? [en] : ['raider'];
    cfg.enemies = en;
    cfg.allies = Array.isArray(cfg.allies) ? cfg.allies : (cfg.allies ? [cfg.allies] : []);
    cfg.loseMode = cfg.loseMode === 'retry' ? 'retry' : 'branch';
    return cfg;
  }

  function validResults(cfg) {
    var r = ['win'];
    if (cfg.loseMode !== 'retry') r.push('lose');
    if (cfg.allowYield) r.push('yield');
    return r;
  }

  function playerPortrait() {
    var age = Game.state && Game.state.playerAge;
    return age === 'child' ? 'aldric_child' : age === 'teen' ? 'ulfr_teen' : 'ulfr';
  }

  /* Create a fight. opts: { hp, assist, difficulty } */
  function createFight(cfg, opts) {
    cfg = normalizeConfig(cfg);
    opts = opts || {};
    var st = Game.state || {};
    var dkey = opts.difficulty && DIFF[opts.difficulty] ? opts.difficulty : difficultyKey();
    var D = assign({}, DIFF[dkey]);
    var assist = opts.assist || 0;
    if (assist) {
      D.eDmg *= Math.pow(0.8, assist);
      D.win *= Math.pow(1.2, assist);
      D.feint *= Math.pow(0.7, assist);
    }
    var wid = own(WEAPONS, st.weapon) ? st.weapon : 'bearded_axe';
    var W = WEAPONS[wid];
    var holm = cfg.mode === 'holmgang';
    var maxHp = st.maxHp > 0 ? st.maxHp : 100;
    var hp = typeof opts.hp === 'number' ? opts.hp : (typeof st.hp === 'number' ? st.hp : maxHp);
    hp = clamp(Math.round(hp), 1, maxHp);

    var F = {
      cfg: cfg, D: D, dkey: dkey, assist: assist, holm: holm, wid: wid, W: W,
      shieldsTotal: holm ? Math.max(1, Math.round(Number(cfg.shields) || 1)) : 1,
      pos: 0, exchange: 0, over: null, overReason: '', intent: null, allyPlan: null,
      idx: 0, lastP: [], firstBloodSide: null, retreats: 0, edgeWarned: false,
      stats: { exchanges: 0, dealt: 0, taken: 0, perfect: 0, read: 0, fooled: 0, kills: 0 }
    };
    F.P = {
      side: 'player', name: st.playerName || 'Ulfr', portrait: playerPortrait(),
      hp: hp, maxHp: maxHp, stam: 100, maxStam: 100,
      hasShield: !!W.shield, shield: W.shield ? 100 : 0, shieldMax: 100,
      spares: W.shield ? F.shieldsTotal - 1 : 0,
      valour: 0, bleed: false, ribs: false, arm: false, winded: false, howl: 0, holdfast: 0, heavyWound: false
    };
    F.queue = cfg.enemies.slice();
    F.E = makeEnemy(F.queue[0], F);
    F.allies = cfg.allies.map(makeAlly);
    F.training = !!F.E.def.training;
    return F;
  }

  function vars(F, extra) {
    var E = F.E, beast = !!E.def.beast;
    var ally = activeAlly(F);
    return assign({
      n: E.tn, w: E.def.w || 'blade', pw: F.W.noun,
      he: beast ? 'it' : 'he', him: beast ? 'it' : 'him', his: beast ? 'its' : 'his',
      He: beast ? 'It' : 'He', His: beast ? 'Its' : 'His',
      ally: ally ? ally.name : 'your ally',
      ground: F.holm ? 'cloak' : (E.def.beast ? 'snow' : 'earth'),
      part: pick(beast ? PARTS_BEAST : PARTS_MAN)
    }, extra || {});
  }

  function activeAlly(F) {
    for (var i = 0; i < F.allies.length; i++) if (!F.allies[i].down) return F.allies[i];
    return null;
  }

  function intentLabel(E, act) {
    var b = E.def.style && BEAST_LABELS[E.def.style];
    if (b && b[act]) return b[act];
    return INTENTS[act] ? INTENTS[act].label : act;
  }

  function teleText(F, act) {
    var E = F.E, st = E.def.style || 'warrior';
    var pool = TELE[st] || TELE.warrior;
    var key = act;
    if ((act === 'guard_high' || act === 'guard_low') && !E.hasShield) key = act + '_ns';
    var arr = pool[key] || TELE.warrior[key] || TELE.warrior[act] || ['{n} moves.'];
    return fill(pick(arr), vars(F));
  }

  function canDo(E, act) {
    var w = E.def.weights;
    if (act === 'recover' || act === 'drawn') return true;
    if (!w[act]) return false;
    if (act === 'bash' && !E.hasShield) return false;
    return true;
  }

  function weightedPick(weights) {
    var total = 0, k;
    for (k in weights) if (own(weights, k) && weights[k] > 0) total += weights[k];
    if (total <= 0) return null;
    var r = rnd() * total;
    for (k in weights) {
      if (!own(weights, k) || weights[k] <= 0) continue;
      r -= weights[k];
      if (r <= 0) return k;
    }
    return k;
  }

  var E_COST = { high: 7, low: 7, heavy: 16, bash: 10, charge: 22, guard_high: 0, guard_low: 0, parry: 0, circle: 0, recover: 0, drawn: 7 };

  function chooseAction(F) {
    var E = F.E, d = E.def, P = F.P;
    if (d.script && F.cfg.tutorial !== false && F.exchange <= d.script.length) {
      var s = d.script[F.exchange - 1];
      if (canDo(E, s)) return s;
    }
    // Tired: rest behind the shield (or circle, for beasts).
    if (E.stam < 16) {
      var rest = {};
      if (canDo(E, 'guard_high')) rest.guard_high = 1;
      if (canDo(E, 'guard_low')) rest.guard_low = 1;
      if (canDo(E, 'circle')) rest.circle = 1;
      if (canDo(E, 'parry')) rest.parry = 1;
      var r0 = weightedPick(rest);
      if (r0) return r0;
    }
    if (d.overcommit && E.missStreak >= d.overcommit && E.stam >= E_COST.heavy) {
      E.missStreak = 0;
      E.overcommitting = true;
      return 'heavy';
    }
    if (d.combos && E.lastAct && d.combos[E.lastAct] && chance(d.combos[E.lastAct].p) && canDo(E, d.combos[E.lastAct].next)) {
      return d.combos[E.lastAct].next;
    }
    var w = assign({}, d.weights);
    if (!E.hasShield) { delete w.bash; }
    var last = F.lastP.slice(-3);
    var count = function (a) { return last.filter(function (x) { return x === a; }).length; };
    // Adapt to a predictable player.
    if (count('block_high') >= 2 && w.low) w.low *= 2.2;
    if (count('block_low') >= 2 && w.high) w.high *= 2.2;
    if (count('dodge') >= 2) { if (w.low) w.low *= 1.6; }
    if ((count('light_high') + count('light_low')) >= 2) {
      if (w.parry) w.parry *= 2.2;
      if (w.guard_high) w.guard_high *= 1.4;
      if (w.guard_low) w.guard_low *= 1.4;
    }
    if (d.parryStance && F.lastP.length && /^light_/.test(F.lastP[F.lastP.length - 1]) && w.parry) w.parry *= 2;
    // Press a tired or shieldless player.
    if (P.winded || P.stam < 20) { if (w.heavy) w.heavy *= 2.5; if (w.charge) w.charge *= 2; }
    if (!P.hasShield && w.heavy) w.heavy *= 1.4;
    if (d.desperate && E.hp < E.maxHp * 0.3) { if (w.heavy) w.heavy *= 1.6; }
    // Holmgang: shove a man near his edge; be careful near your own.
    if (F.holm) {
      if (F.pos <= -2 && w.bash) w.bash *= 2.4;
      if (F.pos >= 2) { if (w.bash) w.bash *= 2; if (w.heavy) w.heavy *= 1.3; if (w.guard_high) w.guard_high *= 0.6; if (w.guard_low) w.guard_low *= 0.6; }
    }
    // Never guard three times running.
    var isG = function (a) { return a === 'guard_high' || a === 'guard_low' || a === 'parry' || a === 'circle'; };
    if (isG(E.lastAct) && isG(E.prevAct)) { delete w.guard_high; delete w.guard_low; delete w.parry; delete w.circle; }
    // Can he afford it?
    Object.keys(w).forEach(function (k) { if ((E_COST[k] || 0) > E.stam) delete w[k]; });
    var a = weightedPick(w);
    if (!a) a = canDo(E, 'guard_high') ? 'guard_high' : (canDo(E, 'circle') ? 'circle' : 'recover');
    return a;
  }

  /* Choose the enemy's real action and what his body shows (the telegraph). */
  function prepare(F) {
    var E = F.E, d = E.def, ev = [];
    F.exchange++;
    F.stats.exchanges++;
    F.allyPlan = null;
    var ally = activeAlly(F);
    var act, honest = true, tell = false, reason = '';
    if (E.forceOpen) {
      act = 'recover';
      reason = E.openReason;
      E.forceOpen = false;
      E.openReason = '';
    } else {
      if (ally) {
        var r = rnd();
        if (r < ally.def.draw) F.allyPlan = 'draw';
        else if (r < ally.def.draw + ally.def.strike) F.allyPlan = 'strike';
      }
      act = F.allyPlan === 'draw' ? 'drawn' : chooseAction(F);
    }
    var display = act;
    var scripted = d.script && F.cfg.tutorial !== false && F.exchange <= d.script.length;
    var mayLie = act !== 'recover' && act !== 'drawn' && !E.overcommitting && !scripted && F.exchange > 2;
    if (mayLie && chance((1 - d.honesty) * F.D.feint)) {
      var lies = (LIES[act] || []).filter(function (x) { return canDo(E, x) && x !== act; });
      if (lies.length) {
        display = pick(lies);
        honest = false;
        tell = chance(d.tellChance);
      }
    }
    var text;
    if (E.overcommitting && d.overcommitText) text = d.overcommitText;
    else if (act === 'recover' && reason) text = reason;
    else text = teleText(F, display);
    if (!honest && tell) text += pick(d.tells || ['']);
    F.intent = {
      actual: act, display: display, honest: honest, tell: tell, text: text,
      label: intentLabel(E, display), overcommit: E.overcommitting
    };
    return { intent: F.intent, events: ev };
  }

  /* --------------------------------------------------------------- availability */
  function costOf(F, act) {
    var W = F.W;
    switch (act) {
      case 'light_high': case 'light_low': return W.lightCost;
      case 'heavy': return W.heavyCost;
      case 'bash': return 15;
      case 'dodge': return 18;
      case 'kick': return 12;
      default: return 0;
    }
  }

  function availability(F, act) {
    var P = F.P;
    if (F.over) return { ok: false, why: 'The fight is over' };
    var cost = costOf(F, act);
    switch (act) {
      case 'light_high': case 'light_low': case 'heavy': case 'kick':
        if (P.stam < cost) return { ok: false, why: 'Not enough stamina (' + cost + ')' };
        return { ok: true };
      case 'block_high': case 'block_low': case 'parry':
        if (P.winded) return { ok: false, why: 'Winded: you can\u2019t lift your guard' };
        return { ok: true };
      case 'bash':
        if (!P.hasShield) return { ok: false, why: F.W.twoHanded ? 'The Dane axe needs both hands: no shield' : 'Your shield is gone' };
        if (P.winded) return { ok: false, why: 'Winded' };
        if (P.stam < cost) return { ok: false, why: 'Not enough stamina (' + cost + ')' };
        return { ok: true };
      case 'dodge':
        if (P.winded) return { ok: false, why: 'Winded: your legs are lead' };
        if (F.holm && F.pos <= -EDGE) return { ok: false, why: 'No room: you are at the edge of the cloak' };
        if (P.stam < cost) return { ok: false, why: 'Not enough stamina (' + cost + ')' };
        return { ok: true };
      case 'bandage':
        if (!P.bleed) return { ok: false, why: 'You are not bleeding' };
        return { ok: true };
      case 'breathe':
        if (P.stam >= 85 && !P.winded) return { ok: false, why: 'You have breath enough' };
        return { ok: true };
      case 'yield':
        if (!F.cfg.allowYield) return { ok: false, why: 'There is no yielding here' };
        return { ok: true };
      case 'howl':
        if (P.howl > 0) return { ok: false, why: 'Already howling' };
        if (P.valour < 25) return { ok: false, why: 'Needs 25 Valour' };
        return { ok: true };
      case 'holdfast':
        if (P.holdfast > 0) return { ok: false, why: 'Already holding fast' };
        if (P.valour < 25) return { ok: false, why: 'Needs 25 Valour' };
        return { ok: true };
      case 'berserk':
        if (P.valour < 100) return { ok: false, why: 'Needs 100 Valour' };
        return { ok: true };
    }
    return { ok: false, why: 'Unknown action' };
  }

  /* --------------------------------------------------------------- the outcome matrix
   * Returns an outcome `o` describing what happens when the player does `act` and the
   * enemy really does `a`. Multipliers: pDmg (player's blow), eDmg (enemy's blow).
   */
  function outcome(F, act, q) {
    var E = F.E, P = F.P, W = F.W, a = F.intent.actual, d = E.def;
    var o = { pDmg: 0, pKind: 'light', eDmg: 0, pushE: 0, pushP: 0, eOpen: false, openWhy: '', eStam: 0, pStam: 0,
      pChip: 0, eChip: 0, standoff: false, failed: false, pFirst: false, tag: '', text: '', valour: 0 };
    var info = INTENTS[a] || {};
    var eAtk = !!info.atk;
    var eKind = info.kind || 'light';
    var eLight = (a === 'high' || a === 'low');
    var guard = (a === 'guard_high' || a === 'guard_low');
    var noStag = !!d.noStagger;
    var OPEN = '{n} is off-balance and still finding {his} feet. An opening!';

    function T(s) { o.text = s; }

    switch (act) {
      /* ----------------------------------------------------------- LIGHT ATTACK */
      case 'light_high':
      case 'light_low': {
        var h = act === 'light_high' ? 'high' : 'low';
        o.pKind = 'light';
        if (eLight) {
          o.pDmg = 1; o.eDmg = 1; o.tag = 'trade';
          if (W.reach && !d.reach) { o.eDmg = 0.5; o.pFirst = true; T('Your spear finds {n} first and keeps {him} off. {His} blow lands, but weakly.'); }
          else if (W.fast) { o.eDmg = 0.7; o.pFirst = true; T('You stab twice before {his} blow arrives, and it lands half-spent.'); }
          else if (d.reach && !W.reach) { o.pDmg = 0.6; T('{n}\u2019s reach tells: {his} point finds you first, and your answering cut only grazes {him}.'); }
          else if (E.hasShield) { o.pDmg = 0.75; T('You trade blows with {n}. {His} shield takes the worst of yours; yours does not take {his}.'); }
          else T('You trade blows with {n}. Steel bites both ways.');
        } else if (a === 'heavy') {
          o.pDmg = 1; o.pFirst = true; o.tag = 'tradeHeavy';
          o.eDmg = W.reach ? 0.6 : W.fast ? 0.7 : 0.85;
          T('Your {pw} bites first, but {n}\u2019s great blow crashes down anyway.');
        } else if (a === 'bash') {
          o.eDmg = 1; o.pushP = 1; o.pStam = -6; o.tag = 'smothered';
          T('Your swing skids off {n}\u2019s rushing shield and the boss slams into your chest.');
        } else if (a === 'charge') {
          o.tag = 'trade';
          if (W.reach) { o.pDmg = 1.8; o.eDmg = 0.6; o.pFirst = true; T('You set your spear and {n} runs onto the point!'); }
          else { o.pDmg = 1; o.eDmg = 1; T('You cut at {n} as {he} comes. It does not slow {him} at all.'); }
        } else if (guard) {
          var openSide = (a === 'guard_high' && h === 'low') || (a === 'guard_low' && h === 'high');
          if (openSide) {
            o.pDmg = 1.15; o.tag = 'hitOpenSide';
            T(h === 'low' ? 'You cut under {n}\u2019s raised guard and open {his} {part}.' : 'You strike over {n}\u2019s lowered guard and catch {his} {part}.');
          } else if (E.hasShield) {
            o.eChip = W.light * 0.9; o.eStam = -6; o.tag = 'intoGuard';
            T('Your blow thuds into {n}\u2019s shield, exactly where {he} was guarding.');
          } else {
            o.pDmg = 0.35; o.tag = 'intoGuard';
            T('{n} turns your blow on {his} {w}; it barely nicks {him}.');
          }
        } else if (a === 'parry') {
          o.eDmg = 0.8; o.tag = 'intoParry';
          T('{n} was waiting for it. {He} turns your blade aside and cuts back along it.');
        } else if (a === 'circle') {
          o.pDmg = 1; o.tag = 'hit';
          T(d.beast ? 'You catch {n} as {he} circles.' : 'You catch {n} while {he} is still weighing you up.');
        } else if (a === 'recover') {
          o.pDmg = 1.3; o.tag = 'hitOpen';
          T('{n} is wide open. Your {pw} bites deep.');
        } else if (a === 'drawn') {
          o.pDmg = 1.25; o.tag = 'hitOpen';
          T('While {n} is busy with {ally}, you strike {his} exposed {part}.');
        }
        break;
      }
      /* ----------------------------------------------------------- HEAVY ATTACK */
      case 'heavy': {
        o.pKind = 'heavy';
        if (eLight) {
          o.eDmg = 1; o.pDmg = 0.4; o.tag = 'heavyCaught';
          T('{n} is quicker. {His} blow lands while you are still winding up, and your swing only clips {him}.');
        } else if (a === 'heavy') {
          o.eDmg = 1; o.pDmg = 1; o.tag = 'tradeHeavy2';
          T(F.holm ? 'Two great blows land at once. The crowd gasps.' : 'Both great blows land at once.');
        } else if (a === 'bash') {
          o.eDmg = 1; o.pushP = 1; o.pStam = -8; o.tag = 'smothered';
          T('{n} rams you mid-swing. Your blow goes nowhere and you are driven back.');
        } else if (a === 'charge') {
          o.eDmg = 1; o.pDmg = 1; o.tag = 'tradeHeavy2';
          T('You meet the charge with everything you have, and so does {n}.');
        } else if (guard) {
          o.tag = 'breakGuard';
          if (E.hasShield) {
            o.pDmg = 0.65; o.eChip = W.heavy * (W.hook ? 1.5 : 1.1); o.eStam = -16; o.pushE = 1;
            if (W.hook) { o.eOpen = true; o.openWhy = '{n} is still dragging {his} shield back into line. An opening!'; T('Your {pw} bites the rim of {n}\u2019s shield and you wrench it down. {He} is wide open!'); }
            else T('Your heavy blow smashes through {n}\u2019s guard and staggers {him}.');
          } else {
            o.pDmg = 0.8; o.pushE = 1;
            T('Your heavy blow batters {n}\u2019s {w} aside and lands.');
          }
        } else if (a === 'parry') {
          o.pDmg = 0.85; o.eOpen = true; o.openWhy = OPEN; o.tag = 'breakGuard'; o.pushE = 1;
          T('{n}\u2019s counter-stance cannot hold a blow that heavy. You crash straight through it.');
        } else if (a === 'circle') {
          o.tag = 'heavyWhiff';
          T('Too slow. {n} slides away from the great swing.');
        } else if (a === 'recover' || a === 'drawn') {
          o.pDmg = 1.45; o.tag = 'hitOpen'; o.pushE = 1;
          T('You put your whole body behind it. {n} takes the full weight of your {pw}.');
        }
        break;
      }
      /* ----------------------------------------------------------- BLOCK */
      case 'block_high':
      case 'block_low': {
        var bh = act === 'block_high' ? 'high' : 'low';
        var hf = P.holdfast > 0;
        if (eLight) {
          if (a === bh) {
            o.failed = true; o.tag = 'cleanBlock';
            if (P.hasShield) {
              o.pChip = d.dmg.light * 0.6; o.pStam = hf ? 0 : -8; o.valour = 3;
              T(pick(['You catch {n}\u2019s blow squarely on your shield.', 'Wood and iron take the blow. Your arm holds.', 'Your shield is exactly where the blow comes.']));
            } else {
              o.eDmg = 0.35; o.pStam = hf ? 0 : -10;
              T('You catch {n}\u2019s blow on your {pw}. Without a shield it still bites a little.');
            }
          } else {
            o.eDmg = 0.5; o.pStam = hf ? 0 : -4; o.tag = 'wrongHeight';
            T('Wrong guard. {n}\u2019s blow comes ' + a + ' and glances past your ' + (P.hasShield ? 'shield' : 'guard') + '.');
          }
        } else if (a === 'heavy') {
          if (bh === 'high') {
            var cost = hf ? 0 : 20;
            if (P.stam < cost) {
              o.eDmg = 0.55; o.pStam = -P.stam; o.tag = 'guardCrushed';
              if (P.hasShield) o.pChip = d.dmg.heavy * 0.9;
              o.armRisk = true;
              T('You get your guard up but there is no strength left behind it. The great blow smashes it down.');
            } else if (P.hasShield) {
              o.failed = true; o.pChip = d.dmg.heavy * 0.9; o.pStam = -cost; o.pushP = 1; o.tag = 'cleanBlockHeavy'; o.valour = 4;
              T('Your shield takes the great blow. Your arm goes numb and your heels skid back.');
            } else {
              o.eDmg = 0.6; o.pStam = -cost; o.pushP = 1; o.tag = 'cleanBlockHeavy';
              T('You catch the great blow on your haft. It drives you down onto one knee.');
            }
          } else {
            o.eDmg = 1; o.tag = 'wrongHeight';
            T('You guarded low. The great blow comes down from above.');
          }
        } else if (a === 'bash') {
          o.tag = 'bashedBlock'; o.pushP = 1;
          if (P.hasShield) {
            o.pStam = hf ? 0 : -15; o.pChip = 10; o.eDmg = 0.3;
            T('{n}\u2019s shield slams into yours. You are battered back a step.');
          } else {
            o.eDmg = 1;
            T('{n}\u2019s shield boss hammers into you over your guard.');
          }
        } else if (a === 'charge') {
          o.eDmg = 0.8; o.pChip = P.hasShield ? d.dmg.charge : 0; o.pushP = 2; o.pStam = hf ? 0 : -15; o.tag = 'chargeBlocked';
          o.armRisk = true;
          T('Nothing stops that. {n} goes through your guard like a falling tree.');
        } else if (a === 'recover') {
          o.standoff = true; o.tag = 'wasted';
          T('{n} was wide open, and you stood behind your guard. The moment passes.');
        } else if (a === 'drawn') {
          o.standoff = true; o.tag = 'wasted';
          T('You hold your guard while {n} goes for {ally}.');
        } else {
          o.standoff = true; o.tag = 'standoff';
          T(d.beast ? 'You keep your guard up while {n} circles, and catch your breath.' : 'You face each other behind raised guards, catching your breath.');
        }
        break;
      }
      /* ----------------------------------------------------------- PARRY (timed) */
      case 'parry': {
        if (eAtk && (eLight || a === 'heavy')) {
          if (q === 'perfect') {
            o.failed = true; o.pStam = 10; o.valour = 15; o.tag = 'parryPerfect';
            if (noStag) {
              T('Perfect parry! You turn {n}\u2019s blow cleanly, but {he} does not even stagger.');
            } else {
              o.eOpen = true; o.openWhy = '{n} stumbles past you, thrown off by your parry. An opening!';
              if (W.riposte) { o.pDmg = 1; o.pKind = 'riposte'; T('Perfect parry! Your {pw} turns {n}\u2019s blow, and your riposte opens a cut as {he} stumbles past.'); }
              else T('Perfect parry! You turn {n}\u2019s blow and {he} stumbles past you, wide open.');
            }
          } else if (q === 'good') {
            o.pStam = -6; o.tag = 'parryGood';
            if (a === 'heavy') { o.eDmg = 0.4; T('You deflect most of the great blow, but it still jars through you.'); }
            else { o.failed = true; T('You turn the blade aside. Not cleanly, but enough.'); }
          } else {
            o.eDmg = 1; o.tag = 'parryMiss';
            T('Your parry is a heartbeat off, and {n}\u2019s blow lands.');
          }
        } else if (a === 'bash') {
          o.eDmg = 1; o.pushP = 1; o.pStam = -12; o.tag = 'parryBash';
          T('You cannot parry a shield. {n} rams straight through your blade.');
        } else if (a === 'charge') {
          o.eDmg = 1; o.tag = 'parryBash';
          T('There is no parrying that. {n} bowls straight through you.');
        } else {
          o.pStam = -4; o.tag = a === 'recover' || a === 'drawn' ? 'wasted' : 'standoff';
          T(a === 'recover' ? '{n} was wide open, and you waited for a blow that never came.' : 'Your parry meets nothing. {n} was not attacking.');
        }
        break;
      }
      /* ----------------------------------------------------------- SHIELD BASH */
      case 'bash': {
        o.pKind = 'bash';
        if (eLight) {
          o.eDmg = 0.5; o.pushE = 1; o.eStam = -10; o.tag = 'bashTrade';
          T('You meet {n}\u2019s blow with your shield boss and drive into {him}. It still clips you.');
        } else if (a === 'heavy') {
          o.eDmg = 0.25; o.pushE = 1; o.tag = 'bashHeavy'; o.valour = 5;
          if (!noStag) { o.eOpen = true; o.openWhy = OPEN; T('You crash into {n} before the great blow can fall. {He} reels, wide open!'); }
          else T('You crash into {n} before the great blow can fall. {He} barely notices.');
          if (E.overcommitting) o.eOpen = true;
        } else if (a === 'bash') {
          o.tag = 'clash'; o.pStam = -8; o.eStam = -8;
          if (P.stam >= E.stam) { o.pushE = 1; T('Shield boss meets shield boss with a crack like thunder, and {n} gives ground.'); }
          else { o.pushP = 1; T('Shield boss meets shield boss with a crack like thunder, and you give ground.'); }
        } else if (guard || a === 'parry') {
          o.pushE = 1; o.eStam = -15; o.tag = 'bashGuard'; o.valour = 3;
          if (E.hasShield) o.eChip = 12;
          if (!noStag) { o.eOpen = true; o.openWhy = '{n}\u2019s guard is knocked wide. An opening!'; }
          T('Your shield crashes into {n}\u2019s guard and knocks it aside!');
        } else if (a === 'charge') {
          o.eDmg = 0.6; o.pushP = 2; o.tag = 'bashCharge';
          T(d.beast ? 'You brace your shield against the charge and the beast carries you backwards through the snow.' : 'You brace your shield against the charge and it carries you backwards.');
        } else if (a === 'circle') {
          o.pDmg = 1; o.tag = 'hit';
          T('Your shield rim cracks across {n}\u2019s ' + (d.beast ? 'muzzle' : 'jaw') + '.');
        } else {
          o.pDmg = 1; o.pushE = 1; o.tag = 'hitOpen';
          T('You shove {n} further off balance with your shield.');
        }
        break;
      }
      /* ----------------------------------------------------------- DODGE */
      case 'dodge': {
        if (a === 'high') {
          o.failed = true; o.tag = 'dodge';
          if (d.dodgeOpens) { o.eOpen = true; o.openWhy = 'You are inside {n}\u2019s spear-point. Too close for {him} to use it!'; T('You slip inside {n}\u2019s thrust. Now you are too close for the spear!'); }
          else T('You sway back and {n}\u2019s blow whistles past your face.');
        } else if (a === 'low') {
          o.tag = 'dodgeLow';
          if (d.dodgeOpens) { o.failed = true; o.eOpen = true; o.openWhy = 'You are inside {n}\u2019s spear-point. Too close for {him} to use it!'; T('You skip over the low thrust and inside {n}\u2019s reach!'); }
          else { o.eDmg = 0.5; T('You step aside, but the low sweep follows your feet and clips you.'); }
        } else if (a === 'heavy' || a === 'bash' || a === 'charge') {
          o.failed = true; o.tag = 'dodgeOpen'; o.valour = 5;
          o.eOpen = true;
          if (a === 'heavy') { o.openWhy = '{n} is still dragging {his} weapon out of the ' + (F.holm ? 'cloak' : 'ground') + '. An opening!'; T('You step aside and the great blow buries itself in the {ground}. {n} is overextended!'); }
          else if (a === 'bash') { o.openWhy = '{n} has stumbled past you, shield first. An opening!'; T('You sidestep and {n} stumbles past you, shield first!'); }
          else { o.openWhy = '{n} has thundered past you and is skidding round. An opening!'; T('You throw yourself aside at the last moment. {n} thunders past and skids, wide open!'); }
        } else {
          o.tag = a === 'recover' || a === 'drawn' ? 'wasted' : 'standoff';
          T(a === 'recover' ? 'You dance away from {n}, who was in no state to attack. The opening passes.' : 'You dance aside from nothing. {n} watches you.');
        }
        break;
      }
      /* ----------------------------------------------------------- KICK */
      case 'kick': {
        o.pKind = 'kick';
        if (eLight) {
          o.eDmg = 1; o.pushE = 1; o.pDmg = 1; o.tag = 'kickTrade';
          T('You plant your boot in {n}\u2019s ' + (d.beast ? 'ribs' : 'belly') + ' as {his} blow lands. You both reel.');
        } else if (a === 'heavy') {
          o.eDmg = 0.6; o.pushE = 1; o.pDmg = 1; o.tag = 'kickHeavy';
          T('You kick {n} mid-swing. The blow still lands, but without its full weight.');
        } else if (a === 'bash') {
          o.pushP = 1; o.eDmg = 0.5; o.tag = 'kickBash';
          T('Your boot meets {n}\u2019s shield boss. It does not move. You do.');
        } else if (guard) {
          o.pushE = 1; o.eStam = -12; o.tag = 'kickGuard';
          T(E.hasShield ? 'You kick {n}\u2019s shield square in the boss and drive {him} back a pace.' : 'You kick {n} square in the chest and drive {him} back a pace.');
        } else if (a === 'parry') {
          o.pushE = 1; o.eOpen = !noStag; o.openWhy = OPEN; o.tag = 'kickGuard';
          T('You kick {n}\u2019s legs out from under {his} counter-stance.');
        } else if (a === 'charge') {
          o.eDmg = 1.1; o.pushP = 1; o.tag = 'kickCharge';
          T('Kicking at a charge is a fool\u2019s game. It tramples you.');
        } else if (a === 'circle') {
          o.pDmg = 1.5; o.tag = 'hit';
          T('Your boot catches {n} in the ribs.');
        } else {
          o.pDmg = 1.5; o.pushE = 2; o.tag = 'hitOpen';
          T('You boot {n} backwards while {he} is off balance.');
        }
        break;
      }
      /* ----------------------------------------------------------- BANDAGE / BREATHE */
      case 'bandage':
      case 'breathe': {
        o.tag = act;
        var what = act === 'bandage' ? 'You yank a strip of linen tight around the wound. The bleeding stops.' : 'You step back and drag air into your lungs.';
        if (eAtk && a !== 'drawn') {
          o.eDmg = 1;
          T(what + ' But {n}\u2019s blow lands while your guard is down.');
        } else {
          o.standoff = true;
          T(what);
        }
        break;
      }
      /* ----------------------------------------------------------- BERSERK STRIKE */
      case 'berserk': {
        o.pKind = 'berserk'; o.pDmg = 1; o.tag = 'berserk'; o.pFirst = true; o.pushE = 2;
        if (eAtk && a !== 'drawn') o.eDmg = 0.5;
        if (!noStag) { o.eOpen = true; o.openWhy = '{n} is reeling from the blow. An opening!'; }
        T('A red mist rises. You hurl yourself at {n} with a scream that is not quite yours, and the blow lands like Thor\u2019s hammer.');
        break;
      }
    }
    o.text = fill(o.text, vars(F));
    o.openWhy = o.openWhy ? fill(o.openWhy, vars(F)) : '';
    return o;
  }

  /* --------------------------------------------------------------- damage */
  function playerBase(F, kind) {
    var W = F.W;
    switch (kind) {
      case 'heavy': return W.heavy;
      case 'berserk': return W.heavy * 2.4;
      case 'riposte': return W.riposte || 0;
      case 'bash': return 6;
      case 'kick': return 4;
      default: return W.light;
    }
  }

  function bleedChance(kind, attackerSide, F) {
    if (attackerSide === 'player') {
      if (kind === 'light') return F.W.fast ? 0.3 : 0.15;
      if (kind === 'heavy') return 0.45;
      if (kind === 'berserk') return 1;
      if (kind === 'riposte') return 0.2;
      return 0;
    }
    var d = F.E.def;
    if (kind === 'light') return d.bleedy ? 0.3 : d.beast ? 0.25 : 0.15;
    if (kind === 'heavy') return d.bleedy ? 0.5 : 0.4;
    if (kind === 'charge') return d.bleedy ? 0.6 : 0.15;
    return 0;
  }

  function dealDamage(F, target, amount, kind, attackerSide, ev) {
    var n = Math.max(1, Math.round(amount * (0.9 + rnd() * 0.2)));
    target.hp = Math.max(0, target.hp - n);
    var heavyClass = kind === 'heavy' || kind === 'berserk' || kind === 'charge';
    ev.push({ t: 'dmg', who: target.side, n: n, heavy: heavyClass || n >= HEAVY_WOUND });
    if (attackerSide === 'player') F.stats.dealt += n; else if (target.side === 'player') F.stats.taken += n;
    var newBleed = false;
    if (!target.bleed && chance(bleedChance(kind, attackerSide, F))) {
      target.bleed = true; newBleed = true;
      ev.push({ t: 'log', kind: target.side === 'player' ? 'bad' : 'good',
        text: target.side === 'player' ? 'You are **bleeding**. Bandage it (B) or it will keep costing you.' : target.name + ' is **bleeding**.' });
      ev.push({ t: 'sfx', name: 'hit' });
    }
    if (n >= Math.max(HEAVY_WOUND, target.maxHp * 0.2) || (newBleed && heavyClass)) {
      target.heavyWound = true;
      if (F.cfg.firstBlood && !F.firstBloodSide) F.firstBloodSide = target.side;
    }
    if (target.side === 'player' && (kind === 'bash' || kind === 'charge' || kind === 'kick') && !target.ribs && chance(0.2)) {
      target.ribs = true;
      ev.push({ t: 'log', kind: 'bad', text: 'Something cracks in your side. **Cracked ribs**: you recover stamina more slowly.' });
    }
    return n;
  }

  function chipShield(F, who, amount, ev) {
    if (!who.hasShield || amount <= 0) return;
    if (who.side === 'player' && who.arm) amount *= 2;
    who.shield = Math.max(0, who.shield - Math.round(amount));
    if (who.shield <= 0) {
      ev.push({ t: 'sfx', name: 'shield_break' });
      if (who.spares > 0) {
        who.spares--;
        who.shield = who.shieldMax;
        var second = who.side === 'player' ? 'Your second' : who.tn + '\u2019s second';
        ev.push({ t: 'banner', text: 'Shield shattered', kind: who.side === 'player' ? 'bad' : 'good' });
        ev.push({ t: 'log', kind: 'warn', text: (who.side === 'player' ? 'Your shield bursts apart. ' : who.tn + '\u2019s shield bursts apart. ') + second + ' steps onto the cloak with a fresh one. (' + who.spares + ' left)' });
      } else {
        who.hasShield = false;
        ev.push({ t: 'banner', text: who.side === 'player' ? 'Your shield is gone' : 'His shield is gone', kind: who.side === 'player' ? 'bad' : 'good' });
        ev.push({ t: 'log', kind: 'warn', text: who.side === 'player' ? 'Your shield splinters into kindling. You fight on without it: your blocks will leak.' : who.tn + '\u2019s shield splinters apart. ' + (who.def.beast ? '' : 'He fights on without it.') });
      }
      if (who.side === 'enemy') F.P.valour = Math.min(100, F.P.valour + 10);
    }
  }

  function push(F, delta, ev) {
    if (!F.holm || !delta) return;
    var before = F.pos;
    F.pos = clamp(F.pos + delta, -OUT, OUT);
    if (F.pos === before) return;
    ev.push({ t: 'pos', from: before, to: F.pos });
    if (F.pos <= -EDGE && before > -EDGE && F.pos > -OUT) {
      F.retreats++;
      ev.push({ t: 'banner', text: 'One foot off the cloak!', kind: 'bad' });
      ev.push({ t: 'log', kind: 'bad', text: 'Your heel comes down off the cloak. The crowd jeers: a **retreat**, and a shameful one. One more step and you have fled. (Kin \u22125)' });
      ev.push({ t: 'kin', delta: -5 });
      ev.push({ t: 'sfx', name: 'crowd' });
    }
    if (F.pos >= EDGE && before < EDGE && F.pos < OUT) {
      ev.push({ t: 'log', kind: 'good', text: F.E.tn + '\u2019s heel is off the cloak! The crowd hoots at him. One more push and he has fled.' });
      ev.push({ t: 'sfx', name: 'crowd' });
    }
  }

  function bark(F, ev, key, who) {
    var E = F.E, b = E.def.barks || {};
    var line = b[key];
    if (Array.isArray(line)) line = pick(line);
    if (!line) return;
    ev.push({ t: 'bark', who: who || 'enemy', name: E.name, text: line, lang: E.def.lang || null });
  }

  /* Wolf's Howl / Hold Fast: instant, do not use up the exchange. */
  function useAbility(F, act) {
    var ev = [], P = F.P, E = F.E;
    var av = availability(F, act);
    if (!av.ok) return { events: ev, changed: false };
    if (act === 'howl') {
      P.valour -= 25; P.howl = 3;
      ev.push({ t: 'sfx', name: 'howl' });
      ev.push({ t: 'banner', text: 'Wolf\u2019s Howl', kind: 'valour' });
      ev.push({ t: 'log', kind: 'big', text: 'You throw back your head and howl like the wolf they named you for. **+20% damage** for 3 exchanges.' });
      var changed = false;
      if (E.def.weak && F.intent && F.intent.actual !== 'recover' && chance(E.def.weak)) {
        F.intent = { actual: 'recover', display: 'recover', honest: true, tell: false, label: intentLabel(E, 'recover'),
          text: fill(E.def.beast ? '{n} flinches from your howl, ears flat, and scrabbles backwards. An opening!' : '{n} flinches from your howl. The {w} wavers in his hands. An opening!', vars(F)) };
        ev.push({ t: 'log', kind: 'good', text: E.tn + ' flinches!' });
        changed = true;
      } else if (E.id === 'berserker') {
        ev.push({ t: 'bark', who: 'enemy', name: E.name, text: '*He howls back at you, delighted.*' });
      }
      return { events: ev, changed: changed };
    }
    if (act === 'holdfast') {
      P.valour -= 25; P.holdfast = 3;
      ev.push({ t: 'sfx', name: 'shield_hit' });
      ev.push({ t: 'banner', text: 'Hold Fast', kind: 'valour' });
      ev.push({ t: 'log', kind: 'big', text: 'You set your feet like a Saxon in the shield-wall. **Blocks cost no stamina** for 3 exchanges.' });
      return { events: ev, changed: false };
    }
    return { events: ev, changed: false };
  }

  /* Resolve one exchange. act: action id; q: parry quality 'perfect'|'good'|'miss'. */
  function resolve(F, act, q) {
    var ev = [], P = F.P, E = F.E, W = F.W, I = F.intent, a = I.actual, d = E.def;
    var defeatedName = E.name;
    if (act === 'yield') {
      F.over = 'yield'; F.overReason = 'yield';
      ev.push({ t: 'log', kind: 'warn', text: 'You lower your ' + W.noun + ' and step back. "Enough. I yield."' });
      ev.push({ t: 'end', result: 'yield' });
      return ev;
    }
    var av = availability(F, act);
    if (!av.ok) return ev;
    P.stam = Math.max(0, P.stam - costOf(F, act));
    if (act === 'berserk') P.valour -= 100;
    if (act === 'bandage') P.bleed = false;

    var o = outcome(F, act, q);

    // Reveal a feint.
    var good = ANSWERS;
    if (!I.honest) {
      var fooled = good[I.display] && good[I.display].indexOf(act) >= 0 && !(good[a] && good[a].indexOf(act) >= 0);
      var read = good[a] && good[a].indexOf(act) >= 0;
      if (fooled) F.stats.fooled++;
      if (read) F.stats.read++;
      ev.push({ t: 'reveal', lie: true, actual: a, label: intentLabel(E, a), fooled: fooled, read: read });
      ev.push({ t: 'log', kind: 'feint', text: 'Feint! ' + E.tn + ' showed ' + intentLabel(E, I.display).toLowerCase() + ', but it was a **' + intentLabel(E, a).toLowerCase() + '**.' + (read ? ' You read it.' : '') });
      if (fooled) o.tag = 'fooled';
      else if (read && d.coach) o.tag = 'read';
    } else {
      ev.push({ t: 'reveal', lie: false, actual: a, label: intentLabel(E, a) });
    }
    if (act === 'parry') ev.push({ t: 'parry', q: q });

    // The main text of the exchange.
    var kindTone = (o.eDmg > 0 && o.pDmg <= 0) ? 'bad' : (o.pDmg > 0 && o.eDmg <= 0) ? 'good' : (o.pDmg > 0 && o.eDmg > 0) ? 'mixed' : 'info';
    ev.push({ t: 'log', kind: kindTone, text: o.text });

    // Sound.
    if (o.tag === 'parryPerfect') ev.push({ t: 'sfx', name: 'parry' });
    else if (o.tag === 'cleanBlock' || o.tag === 'cleanBlockHeavy' || o.tag === 'bashedBlock' || o.tag === 'intoGuard') ev.push({ t: 'sfx', name: 'shield_hit' });
    else if (o.tag === 'dodge' || o.tag === 'dodgeOpen' || o.tag === 'heavyWhiff') ev.push({ t: 'sfx', name: 'whoosh' });
    else if (act === 'kick' || act === 'bash') ev.push({ t: 'sfx', name: 'thud' });
    if (o.pDmg > 0) ev.push({ t: 'sfx', name: 'sword' });

    // Player's blow.
    var pDealt = 0;
    if (o.pDmg > 0) {
      var mult = F.D.pDmg * (P.howl > 0 ? 1.2 : 1) * (d.hide || 1);
      if (o.pKind === 'light' && W.flurry) {
        for (var s = 0; s < W.flurry; s++) pDealt += dealDamage(F, E, playerBase(F, 'light') * o.pDmg * mult, 'light', 'player', ev);
      } else {
        pDealt = dealDamage(F, E, playerBase(F, o.pKind) * o.pDmg * mult, o.pKind, 'player', ev);
      }
      P.valour = Math.min(100, P.valour + (o.pKind === 'heavy' || o.pKind === 'berserk' ? 8 : 5));
      ev.push({ t: 'mood', who: 'enemy', mood: 'hurt' });
    }
    if (o.eChip) chipShield(F, E, o.eChip, ev);

    // Enemy's blow (skipped if a first strike already dropped him).
    var eDealt = 0;
    var enemyDropped = E.hp <= 0 && o.pFirst;
    if (o.eDmg > 0 && !enemyDropped) {
      var kind = (INTENTS[a] && INTENTS[a].kind) || 'light';
      var base = (d.dmg[kind] || d.dmg.light) * (act === 'parry' && a === 'parry' ? 1 : 1);
      if (a === 'parry') { kind = 'light'; base = d.dmg.light; }
      eDealt = dealDamage(F, P, base * o.eDmg * F.D.eDmg, kind, 'enemy', ev);
      if (P.hp <= 0 && E.hp <= 0) P.hp = 1; // both fall: you are the one still standing
      ev.push({ t: 'sfx', name: kind === 'bash' ? 'thud' : 'hit' });
      ev.push({ t: 'mood', who: 'enemy', mood: 'angry' });
    }
    if (o.pChip) chipShield(F, P, o.pChip, ev);
    if (o.armRisk && P.hasShield && !P.arm && chance(0.5)) {
      P.arm = true;
      ev.push({ t: 'log', kind: 'bad', text: 'Pain shoots up your shield arm. **Broken arm**: your shield takes double damage.' });
    }

    // Pushes (holmgang).
    var pushE = o.pushE;
    if (pushE) push(F, pushE, ev);
    if (o.pushP) push(F, -o.pushP, ev);
    if (o.standoff && F.holm && F.pos !== 0) push(F, F.pos > 0 ? -1 : 1, ev);

    // Stamina, opening, streaks.
    P.stam = clamp(P.stam + o.pStam, 0, P.maxStam);
    E.stam = clamp(E.stam - (E_COST[a] || 0) + o.eStam, 0, E.maxStam);
    if (o.valour) P.valour = Math.min(100, P.valour + o.valour);
    if (o.tag === 'parryPerfect') { F.stats.perfect++; ev.push({ t: 'banner', text: 'Perfect parry', kind: 'gold' }); ev.push({ t: 'flash', who: 'player', color: 'gold' }); }
    if (E.overcommitting) {
      E.overcommitting = false;
      if (!o.eOpen) { o.eOpen = true; o.openWhy = fill('{n} has thrown everything into that blow and is badly overextended. An opening!', vars(F)); }
    }
    if (o.eOpen) { E.forceOpen = true; E.openReason = o.openWhy || fill('{n} is off-balance. An opening!', vars(F)); }
    if (INTENTS[a] && INTENTS[a].atk && a !== 'drawn') {
      if (o.failed && eDealt === 0) E.missStreak++;
      else if (eDealt > 0) E.missStreak = 0;
    }
    E.prevAct = E.lastAct; E.lastAct = a;
    F.lastP.push(act); if (F.lastP.length > 6) F.lastP.shift();

    // Ally.
    var ally = activeAlly(F);
    if (ally && a === 'drawn') {
      var dk = d.dmg.heavy ? 'heavy' : 'light';
      var hurt = Math.max(1, Math.round((d.dmg[dk] || 8) * 0.45 * F.D.eDmg));
      ally.hp = Math.max(0, ally.hp - hurt);
      ev.push({ t: 'dmg', who: 'ally', n: hurt });
      ev.push({ t: 'log', kind: 'info', text: fill(pick(ally.def.blockText), vars(F)) });
      if (chance(0.5)) ev.push({ t: 'bark', who: 'ally', name: ally.name, text: pick(ally.def.lines.draw), lang: ally.def.lang });
    } else if (ally && F.allyPlan === 'strike' && E.hp > 0) {
      var ad = randInt(ally.def.dmg[0], ally.def.dmg[1]) * (a === 'guard_high' || a === 'guard_low' ? 0.5 : 1);
      var dealt = dealDamage(F, E, ad, 'ally', 'ally', ev);
      ev.push({ t: 'log', kind: 'ally', text: fill(pick(ally.def.strikeText), vars(F)) + ' (' + dealt + ')' });
      if (chance(0.35)) ev.push({ t: 'bark', who: 'ally', name: ally.name, text: pick(ally.def.lines.strike), lang: ally.def.lang });
    }
    if (ally && ally.hp <= 0 && !ally.down) {
      ally.down = true;
      ev.push({ t: 'log', kind: 'bad', text: ally.name + ' is down. Breathing, but out of the fight.' });
      ev.push({ t: 'bark', who: 'ally', name: ally.name, text: ally.def.lines.down, lang: ally.def.lang });
    }

    // Bleeding, buffs, regeneration (no bleeding out after the deciding blow).
    var decided = E.hp <= 0 || P.hp <= 0;
    if (P.bleed && !decided) {
      P.hp = Math.max(0, P.hp - BLEED_TICK);
      ev.push({ t: 'dmg', who: 'player', n: BLEED_TICK, bleed: true });
      F.stats.taken += BLEED_TICK;
    }
    if (E.bleed && !decided) {
      E.hp = Math.max(0, E.hp - BLEED_TICK);
      ev.push({ t: 'dmg', who: 'enemy', n: BLEED_TICK, bleed: true });
    }
    if (P.howl > 0) { P.howl--; if (!P.howl) ev.push({ t: 'log', kind: 'info', text: 'Your howl fades.' }); }
    if (P.holdfast > 0) { P.holdfast--; if (!P.holdfast) ev.push({ t: 'log', kind: 'info', text: 'Hold Fast ends.' }); }

    var wasWinded = P.winded;
    var regen = 12 + (o.standoff ? 10 : 0);
    if (act === 'breathe') regen = 38;
    if (P.stam <= 0) {
      P.stam = 0;
      if (!wasWinded) {
        P.winded = true;
        ev.push({ t: 'log', kind: 'bad', text: 'You are **winded**: chest heaving, arms like lead. You cannot block, parry or dodge next exchange.' });
        ev.push({ t: 'banner', text: 'Winded', kind: 'bad' });
      }
      regen = 18;
    } else {
      P.winded = false;
    }
    if (P.ribs) regen = Math.round(regen * 0.7);
    P.stam = clamp(P.stam + regen, 0, P.maxStam);
    if (P.winded && wasWinded) P.winded = false;

    var eRegen = 10 + ((a === 'guard_high' || a === 'guard_low' || a === 'circle' || a === 'parry') ? 14 : 0) + (a === 'recover' ? 30 : 0);
    if (E.stam <= 0 && !E.forceOpen && E.hp > 0) {
      E.forceOpen = true;
      E.openReason = fill(d.beast ? '{n} is blown, flanks heaving. An opening!' : '{n} is blown, sucking air, guard sagging. An opening!', vars(F));
    }
    E.stam = clamp(E.stam + eRegen, 0, E.maxStam);

    // Coaching and barks.
    if (d.coach) {
      var key = o.tag;
      if (key === 'tradeHeavy2') key = 'tradeHeavy';
      if (key === 'cleanBlockHeavy') key = 'cleanBlock';
      if (key === 'guardCrushed') key = 'lowStam';
      if (key === 'chargeBlocked') key = 'bashedBlock';
      if (P.bleed && act !== 'bandage' && chance(0.4)) key = 'bleed';
      var lines = COACH[key];
      if (lines && (F.exchange <= 10 || chance(0.6))) ev.push({ t: 'bark', who: 'enemy', coach: true, name: E.name, text: pick(lines), lang: d.lang });
    } else if (E.hp > 0 && P.hp > 0) {
      if (!E.saidLow && E.hp < E.maxHp * 0.3) { E.saidLow = true; bark(F, ev, 'low'); }
      else if (eDealt > 0 && chance(0.4)) bark(F, ev, 'hit');
      else if (pDealt > 0 && chance(0.35)) bark(F, ev, 'hurt');
      else if (o.failed && chance(0.3)) bark(F, ev, 'miss');
    }
    if (E.hp > 0 && pDealt > 0) ev.push({ t: 'mood', who: 'enemy', mood: 'hurt' });

    // Flight of the faint-hearted.
    if (E.hp > 0 && d.flee && E.hp < E.maxHp * 0.35 && chance(d.flee) && !(F.cfg.firstBlood && F.firstBloodSide)) {
      enemyDown(F, ev, 'fled');
    }
    checkEnd(F, ev, defeatedName);
    return ev;
  }

  function enemyDown(F, ev, how) {
    var E = F.E, P = F.P;
    if (E.down) return;
    E.down = true;
    F.stats.kills++;
    P.valour = Math.min(100, P.valour + 20);
    if (how === 'fled') {
      bark(F, ev, 'flee');
      if (!(E.def.barks && E.def.barks.flee)) ev.push({ t: 'log', kind: 'good', text: E.tn + ' breaks and runs.' });
      ev.push({ t: 'log', kind: 'good', text: E.tn + ' flees the fight.' });
    } else if (how === 'ring') {
      ev.push({ t: 'banner', text: 'Driven off the cloak', kind: 'gold' });
      ev.push({ t: 'log', kind: 'big', text: E.tn + ' stumbles backwards off the cloak with both feet. By holmgang law, he has **fled**. The duel is yours.' });
      ev.push({ t: 'sfx', name: 'crowd' });
    } else if (how === 'firstblood') {
      ev.push({ t: 'banner', text: 'First blood', kind: 'gold' });
      ev.push({ t: 'log', kind: 'big', text: 'First blood! ' + E.tn + ' is badly wounded. By the rules of the duel, the gods have judged.' });
      ev.push({ t: 'sfx', name: 'crowd' });
    } else if (how === 'yielded') {
      ev.push({ t: 'log', kind: 'big', text: E.tn + ' lowers his weapon.' });
    } else {
      ev.push({ t: 'banner', text: F.training ? 'Well fought' : E.def.beast ? 'The beast falls' : cap(E.tn) + ' falls', kind: 'gold' });
    }
    if (how !== 'fled') bark(F, ev, 'defeat');
    ev.push({ t: 'mood', who: 'enemy', mood: 'hurt' });
    ev.push({ t: 'down', who: 'enemy', how: how });
    if (F.idx + 1 < F.queue.length) {
      F.idx++;
      F.pos = 0;
      var prev = E;
      F.E = makeEnemy(F.queue[F.idx], F);
      var breath = F.cfg.mode === 'gauntlet' ? 35 : 15;
      P.stam = clamp(P.stam + breath, 0, P.maxStam);
      P.winded = false;
      ev.push({ t: 'next', enemy: F.E, prev: prev, breath: breath, remaining: F.queue.length - F.idx });
    } else {
      F.over = 'win';
      F.overReason = how;
      ev.push({ t: 'end', result: 'win', reason: how });
    }
  }

  function checkEnd(F, ev, defeatedName) {
    var P = F.P, E = F.E;
    if (F.over || E.down) return;
    if (F.cfg.firstBlood && F.firstBloodSide) {
      if (F.firstBloodSide === 'enemy') { enemyDown(F, ev, 'firstblood'); return; }
      F.over = 'lose'; F.overReason = 'firstblood';
      ev.push({ t: 'banner', text: 'First blood', kind: 'bad' });
      ev.push({ t: 'log', kind: 'big', text: 'First blood to ' + E.tn + '. Your wound is deep enough that the duel is judged against you.' });
      bark(F, ev, 'victory');
      ev.push({ t: 'end', result: 'lose', reason: 'firstblood' });
      return;
    }
    if (F.holm && F.pos >= OUT) { enemyDown(F, ev, 'ring'); return; }
    if (E.hp <= 0) { enemyDown(F, ev, 'killed'); return; }
    if (F.holm && F.pos <= -OUT) {
      F.over = 'lose'; F.overReason = 'ring';
      ev.push({ t: 'banner', text: 'Off the cloak', kind: 'bad' });
      ev.push({ t: 'log', kind: 'big', text: 'Both your feet are off the cloak. By holmgang law you have **fled**. The duel is lost.' });
      bark(F, ev, 'victory');
      ev.push({ t: 'end', result: 'lose', reason: 'ring' });
      return;
    }
    if (P.hp <= 0) {
      F.over = 'lose'; F.overReason = 'killed';
      ev.push({ t: 'banner', text: F.training ? 'Dead, twice over' : 'You fall', kind: 'bad' });
      bark(F, ev, 'victory');
      ev.push({ t: 'end', result: 'lose', reason: 'killed' });
      return;
    }
    if (F.training && F.exchange >= 24) {
      ev.push({ t: 'log', kind: 'big', text: 'Sigtrygg steps back and lowers his practice sword, blowing like a horse.' });
      enemyDown(F, ev, 'yielded');
    }
    if (!F.over && !E.down && P.stam < 25 && E.def.coach && chance(0.5)) {
      ev.push({ t: 'bark', who: 'enemy', coach: true, name: E.name, text: pick(COACH.lowStam), lang: E.def.lang });
    }
    void defeatedName;
  }

  /* Headless simulation (balance tests). strategy(F, intent) -> { act, q } */
  function simulate(cfg, strategy, opts) {
    var F = createFight(cfg, opts);
    var guard = 0;
    while (!F.over && guard++ < 400) {
      prepare(F);
      var choice = strategy(F, F.intent) || {};
      if (choice.ability) useAbility(F, choice.ability);
      var act = choice.act;
      if (!availability(F, act).ok) act = availability(F, 'block_high').ok ? 'block_high' : 'light_high';
      if (!availability(F, act).ok) act = 'breathe';
      resolve(F, act, choice.q || 'miss');
    }
    return { result: F.over || 'timeout', hp: F.P.hp, exchanges: F.exchange, stats: F.stats, pos: F.pos, fight: F };
  }

  /* ======================================================================== ICONS */
  var ICON_PATHS = {
    high: '<path d="M24 5 38 21h-9v22h-10V21h-9z" fill="currentColor"/>',
    low: '<path d="M24 43 38 27h-9V5h-10v22h-9z" fill="currentColor"/>',
    heavy: '<path d="M14 44 30 12" stroke="currentColor" stroke-width="4" stroke-linecap="round" fill="none"/><path d="M27 6c8 0 15 5 16 13-5-3-10-3-14 0z" fill="currentColor"/><path d="M27 6c-3 4-4 9-2 13 2-2 3-1 4 0z" fill="currentColor" opacity=".7"/>',
    bash: '<circle cx="28" cy="24" r="14" fill="none" stroke="currentColor" stroke-width="4"/><circle cx="28" cy="24" r="4.5" fill="currentColor"/><path d="M4 16h7M2 24h9M4 32h7" stroke="currentColor" stroke-width="3" stroke-linecap="round"/>',
    charge: '<path d="M6 10l14 14-14 14M22 10l14 14-14 14" fill="none" stroke="currentColor" stroke-width="5" stroke-linejoin="round" stroke-linecap="round"/><path d="M40 12v24" stroke="currentColor" stroke-width="4" stroke-linecap="round"/>',
    guard_high: '<path d="M12 6h24v14c0 6-5 10-12 12-7-2-12-6-12-12z" fill="currentColor"/><path d="M14 38h20" stroke="currentColor" stroke-width="3" stroke-dasharray="3 4" stroke-linecap="round"/>',
    guard_low: '<path d="M14 10h20" stroke="currentColor" stroke-width="3" stroke-dasharray="3 4" stroke-linecap="round"/><path d="M12 18h24v12c0 7-5 11-12 13-7-2-12-6-12-13z" fill="currentColor"/>',
    parry: '<path d="M8 40 36 10M40 40 12 10" stroke="currentColor" stroke-width="4" stroke-linecap="round"/><path d="M6 34l8 8M42 34l-8 8" stroke="currentColor" stroke-width="4" stroke-linecap="round"/>',
    circle: '<path d="M38 24a14 14 0 1 1-6-11.5" fill="none" stroke="currentColor" stroke-width="4" stroke-linecap="round"/><path d="M28 6l7 6-8 4z" fill="currentColor"/>',
    recover: '<path d="M24 24m-3 0a3 3 0 1 0 6 0a6 6 0 1 0-12 0a9 9 0 1 0 18 0a12 12 0 1 0-24 0" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round"/><path d="M37 8l2 4 4 1-4 2-1 4-2-4-4-1 4-2z" fill="currentColor"/>',
    drawn: '<circle cx="34" cy="13" r="5" fill="currentColor"/><path d="M28 22h12v18H28z" fill="currentColor" opacity=".8"/><path d="M4 26h16m-6-6 6 6-6 6" fill="none" stroke="currentColor" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>',
    light_high: '<path d="M10 38 34 14" stroke="currentColor" stroke-width="4" stroke-linecap="round"/><path d="M30 6h12v12" fill="none" stroke="currentColor" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>',
    light_low: '<path d="M10 10 34 34" stroke="currentColor" stroke-width="4" stroke-linecap="round"/><path d="M30 42h12V30" fill="none" stroke="currentColor" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/>',
    block_high: '<path d="M10 14h28v11c0 8-6 13-14 16-8-3-14-8-14-16z" fill="none" stroke="currentColor" stroke-width="4"/><path d="M18 6h12" stroke="currentColor" stroke-width="4" stroke-linecap="round"/>',
    block_low: '<path d="M10 6h28v11c0 8-6 13-14 16-8-3-14-8-14-16z" fill="none" stroke="currentColor" stroke-width="4"/><path d="M18 42h12" stroke="currentColor" stroke-width="4" stroke-linecap="round"/>',
    dodge: '<path d="M10 38c0-14 10-24 26-24" fill="none" stroke="currentColor" stroke-width="4" stroke-linecap="round"/><path d="M32 7l8 7-8 7" fill="none" stroke="currentColor" stroke-width="4" stroke-linecap="round" stroke-linejoin="round"/><circle cx="12" cy="40" r="3" fill="currentColor"/>',
    kick: '<path d="M16 4v22l-6 12h14l4-4h14v-6c0-3-2-4-5-4h-9l-2-20z" fill="currentColor"/>',
    bandage: '<rect x="7" y="17" width="34" height="14" rx="7" transform="rotate(-35 24 24)" fill="none" stroke="currentColor" stroke-width="4"/><circle cx="21" cy="22" r="1.8" fill="currentColor"/><circle cx="27" cy="26" r="1.8" fill="currentColor"/>',
    breathe: '<path d="M6 16h22a6 6 0 1 0-6-6M6 26h32a6 6 0 1 1-6 6M6 36h14" fill="none" stroke="currentColor" stroke-width="4" stroke-linecap="round"/>',
    yield: '<path d="M12 44V6" stroke="currentColor" stroke-width="4" stroke-linecap="round"/><path d="M14 8h24l-6 8 6 8H14z" fill="currentColor"/>',
    howl: '<path d="M30 8a16 16 0 1 0 10 26A13 13 0 1 1 30 8z" fill="currentColor"/><path d="M8 14c-3 4-3 10 0 14M3 10c-5 7-5 16 0 22" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round"/>',
    holdfast: '<path d="M10 6h28v14c0 10-7 17-14 22-7-5-14-12-14-22z" fill="currentColor"/><path d="M24 12v20M16 20h16" stroke="#121014" stroke-width="4" stroke-linecap="round"/>',
    berserk: '<path d="M27 2 11 27h11l-4 19 19-28H25z" fill="currentColor"/>',
    shield: '<circle cx="24" cy="24" r="18" fill="none" stroke="currentColor" stroke-width="4"/><circle cx="24" cy="24" r="5" fill="currentColor"/>',
    help: '<path d="M17 17a7 7 0 1 1 10 6c-2 1-3 3-3 5v2" fill="none" stroke="currentColor" stroke-width="4" stroke-linecap="round"/><circle cx="24" cy="38" r="2.6" fill="currentColor"/>'
  };
  function icon(name, cls) {
    return '<svg class="cb-ico ' + (cls || '') + '" viewBox="0 0 48 48" aria-hidden="true" focusable="false">' + (ICON_PATHS[name] || ICON_PATHS.shield) + '</svg>';
  }
  var INTENT_TONE = { high: 'atk', low: 'atk', heavy: 'big', bash: 'big', charge: 'big', guard_high: 'def', guard_low: 'def', parry: 'def', circle: 'def', recover: 'open', drawn: 'open' };

  function portraitSVG(id, mood) {
    try {
      if (Game.Art && typeof Game.Art.portrait === 'function') {
        var s = Game.Art.portrait(id, mood || 'neutral');
        if (s) return s;
      }
    } catch (e) { /* fall through */ }
    return '<svg viewBox="0 0 200 240" aria-hidden="true"><rect width="200" height="240" fill="#1c1820"/>' +
      '<circle cx="100" cy="92" r="42" fill="#3a3340"/><path d="M28 240c6-60 38-92 72-92s66 32 72 92z" fill="#3a3340"/></svg>';
  }

  /* ======================================================================== 3. VIEW */
  var CSS = [
    '.combat-overlay{background:#070609;}',
    '.cb-root{position:absolute;inset:0;overflow:hidden;color:#e8dcc0;font-family:Georgia,"Times New Roman",serif;-webkit-tap-highlight-color:transparent;}',
    '.cb-root *{box-sizing:border-box;}',
    '.cb-bg{position:absolute;inset:0;opacity:.55;}',
    '.cb-shade{position:absolute;inset:0;pointer-events:none;background:radial-gradient(ellipse 120% 80% at 50% 25%,rgba(18,16,20,.25),rgba(8,7,10,.88) 70%),linear-gradient(180deg,rgba(10,8,12,.55),rgba(10,8,12,.2) 30%,rgba(10,8,12,.85));}',
    '.cb-wrap{position:absolute;inset:0;overflow-y:auto;overflow-x:hidden;overscroll-behavior:contain;}',
    '.cb-inner{max-width:1180px;margin:0 auto;min-height:100%;display:flex;flex-direction:column;gap:8px;padding:max(8px,env(safe-area-inset-top)) max(10px,env(safe-area-inset-right)) max(10px,env(safe-area-inset-bottom)) max(10px,env(safe-area-inset-left));}',
    '.cb-top{display:flex;align-items:center;gap:10px;min-height:40px;}',
    '.cb-title{flex:1;min-width:0;font-family:"Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;font-size:19px;letter-spacing:.04em;color:#e8dcc0;text-shadow:0 2px 8px #000;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}',
    '.cb-title small{display:block;font-family:system-ui,sans-serif;font-size:11px;letter-spacing:.12em;text-transform:uppercase;color:#c9a24a;opacity:.9;}',
    '.cb-meta{font-family:system-ui,sans-serif;font-size:12px;color:#b8ab90;white-space:nowrap;}',
    '.cb-iconbtn{width:40px;height:40px;border-radius:50%;border:1px solid rgba(201,162,74,.55);background:rgba(18,16,20,.75);color:#c9a24a;display:flex;align-items:center;justify-content:center;cursor:pointer;padding:0;flex:none;}',
    '.cb-iconbtn:hover,.cb-iconbtn:focus-visible{background:rgba(201,162,74,.18);outline:none;box-shadow:0 0 0 2px rgba(201,162,74,.5);}',
    '.cb-iconbtn .cb-ico{width:22px;height:22px;}',
    '.cb-cols{display:flex;flex-direction:column;gap:8px;flex:1;}',
    '.cb-col{display:flex;flex-direction:column;gap:8px;min-width:0;}',
    '.cb-panel{background:linear-gradient(180deg,rgba(42,37,48,.86),rgba(22,19,25,.9));border:1px solid rgba(232,220,192,.14);border-radius:10px;box-shadow:0 6px 18px rgba(0,0,0,.45);position:relative;}',
    /* cards */
    '.cb-card{display:flex;gap:10px;padding:8px 10px;align-items:stretch;}',
    '.cb-portrait{width:74px;height:89px;flex:none;border-radius:8px;overflow:hidden;background:#15121a;border:1px solid rgba(232,220,192,.2);position:relative;}',
    '.cb-portrait svg{width:100%;height:100%;display:block;}',
    '.cb-foe .cb-portrait{border-color:rgba(155,28,28,.6);}',
    '.cb-tint-berserk svg{filter:sepia(.4) saturate(2.2) hue-rotate(-25deg);}',
    '.cb-tint-pict svg{filter:hue-rotate(170deg) saturate(1.3);}',
    '.cb-info{flex:1;min-width:0;display:flex;flex-direction:column;gap:4px;justify-content:center;}',
    '.cb-name{font-family:"Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;font-size:17px;line-height:1.1;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}',
    '.cb-name small{font-family:system-ui,sans-serif;font-size:11px;color:#a89c84;margin-left:6px;letter-spacing:.03em;}',
    '.cb-bar{position:relative;height:16px;border-radius:4px;background:rgba(0,0,0,.55);border:1px solid rgba(232,220,192,.15);overflow:hidden;}',
    '.cb-bar>i{position:absolute;left:0;top:0;bottom:0;width:100%;transition:width .45s cubic-bezier(.3,.7,.3,1);}',
    '.cb-bar>b{position:absolute;left:0;top:0;bottom:0;width:100%;background:rgba(255,230,200,.5);transition:width 1.1s .35s ease;}',
    '.cb-bar>span{position:relative;z-index:1;display:block;font:600 11px/14px system-ui,sans-serif;padding:0 6px;color:#fff;text-shadow:0 1px 2px #000;white-space:nowrap;}',
    '.cb-hp>i{background:linear-gradient(180deg,#d0473a,#8f1d18);}',
    '.cb-st>i{background:linear-gradient(180deg,#9cc0dc,#4f7697);}',
    '.cb-sh>i{background:linear-gradient(180deg,#b88f58,#6c4a26);}',
    '.cb-va>i{background:linear-gradient(90deg,#e0702a,#c9a24a);}',
    '.cb-ally-hp>i{background:linear-gradient(180deg,#e8784a,#9b3d1c);}',
    '.cb-bars2{display:grid;grid-template-columns:1fr 1fr;gap:4px;}',
    '.cb-bars2 .cb-bar{height:13px;}',
    '.cb-bars2 .cb-bar>span{font-size:10px;line-height:11px;}',
    '.cb-chips{display:flex;flex-wrap:wrap;gap:4px;min-height:0;}',
    '.cb-chip{font:600 10px/1 system-ui,sans-serif;letter-spacing:.04em;text-transform:uppercase;padding:3px 6px;border-radius:999px;background:rgba(232,220,192,.1);border:1px solid rgba(232,220,192,.2);color:#d8ccb0;}',
    '.cb-chip.bad{background:rgba(155,28,28,.35);border-color:rgba(220,70,60,.6);color:#ffd2c8;}',
    '.cb-chip.bleed{animation:cbPulse 1s infinite;}',
    '.cb-chip.good{background:rgba(201,162,74,.22);border-color:rgba(201,162,74,.6);color:#f3dca0;}',
    '.cb-chip.ice{background:rgba(127,167,201,.2);border-color:rgba(127,167,201,.6);color:#d4e6f5;}',
    '@keyframes cbPulse{50%{opacity:.55}}',
    /* intent */
    '.cb-intent{display:flex;gap:12px;padding:10px 12px;align-items:flex-start;min-height:92px;border-color:rgba(224,112,42,.45);}',
    '.cb-intent-ico{width:58px;height:58px;flex:none;border-radius:50%;display:flex;align-items:center;justify-content:center;background:rgba(0,0,0,.45);border:2px solid currentColor;color:#e0702a;}',
    '.cb-intent-ico .cb-ico{width:32px;height:32px;}',
    '.cb-tone-atk{color:#e0702a;}.cb-tone-big{color:#e0483a;}.cb-tone-def{color:#7fa7c9;}.cb-tone-open{color:#c9a24a;}',
    '.cb-intent-body{flex:1;min-width:0;}',
    '.cb-intent-label{font:700 12px/1.2 system-ui,sans-serif;letter-spacing:.14em;text-transform:uppercase;margin-bottom:3px;}',
    '.cb-intent-text{font-size:16px;line-height:1.4;color:#f1e7cf;}',
    '.cb-intent-tip{margin-top:6px;font:13px/1.35 system-ui,sans-serif;color:#e9cf8a;background:rgba(201,162,74,.12);border-left:3px solid #c9a24a;padding:4px 8px;border-radius:0 6px 6px 0;}',
    '.cb-intent-tip:empty{display:none;}',
    '.cb-reveal{margin-top:6px;font:700 13px/1.3 system-ui,sans-serif;letter-spacing:.03em;}',
    '.cb-reveal:empty{display:none;}',
    '.cb-reveal.lie{color:#c69cf0;}.cb-reveal.truth{color:#a6b59a;}',
    '.cb-intent.cb-new .cb-intent-body,.cb-intent.cb-new .cb-intent-ico{animation:cbIn .35s ease;}',
    '@keyframes cbIn{from{opacity:0;transform:translateY(6px)}to{opacity:1;transform:none}}',
    /* arena */
    '.cb-arena{padding:6px 10px 8px;}',
    '.cb-arena-head{display:flex;justify-content:space-between;font:600 11px/1.2 system-ui,sans-serif;letter-spacing:.08em;text-transform:uppercase;color:#b8ab90;margin-bottom:4px;gap:8px;}',
    '.cb-arena-head .warn{color:#ff9a86;}.cb-arena-head .good{color:#e9cf8a;}',
    '.cb-arena svg{display:block;width:100%;height:64px;}',
    '.cb-arena .cb-tok{transition:transform .45s cubic-bezier(.3,.7,.3,1);}',
    /* allies */
    '.cb-allies{display:flex;gap:8px;flex-wrap:wrap;}',
    '.cb-ally{flex:1;min-width:150px;display:flex;gap:8px;align-items:center;padding:6px 8px;}',
    '.cb-ally .cb-portrait{width:40px;height:48px;border-color:rgba(232,120,74,.5);}',
    '.cb-ally .cb-name{font-size:14px;}',
    '.cb-ally.down{opacity:.5;filter:grayscale(.8);}',
    '.cb-ally .cb-bar{height:12px;}',
    /* me */
    '.cb-me .cb-portrait{width:64px;height:77px;border-color:rgba(127,167,201,.55);}',
    '.cb-valour-row{display:flex;align-items:center;gap:6px;}',
    '.cb-valour-row .cb-bar{flex:1;height:13px;}',
    '.cb-valour-row label{font:700 10px/1 system-ui,sans-serif;letter-spacing:.12em;text-transform:uppercase;color:#e9b46a;}',
    /* log */
    '.cb-log{padding:6px 10px;overflow-y:auto;max-height:96px;min-height:64px;font-size:14px;line-height:1.38;scroll-behavior:smooth;}',
    '.cb-log p{margin:0 0 4px;padding-left:9px;border-left:2px solid rgba(232,220,192,.15);color:#cfc3a8;}',
    '.cb-log p.good{border-color:#c9a24a;color:#efe2bf;}.cb-log p.bad{border-color:#c0392b;color:#f0c6bb;}',
    '.cb-log p.mixed{border-color:#e0702a;}.cb-log p.feint{border-color:#9a6fd0;color:#dcc6f5;}',
    '.cb-log p.warn{border-color:#e0702a;color:#f6c79e;}.cb-log p.big{border-color:#c9a24a;color:#fff1c8;font-weight:bold;}',
    '.cb-log p.ally{border-color:#e8784a;color:#f3cdb5;}',
    '.cb-log p.say{border-color:transparent;color:#d9c28a;font-style:italic;}',
    '.cb-log p.say b{font-style:normal;color:#e9cf8a;}',
    '.cb-log p.old{opacity:.6;}',
    /* actions */
    '.cb-actions{display:grid;grid-template-columns:repeat(3,1fr);gap:6px;}',
    '.cb-act{position:relative;min-height:50px;border-radius:8px;border:1px solid rgba(232,220,192,.22);background:linear-gradient(180deg,rgba(58,50,64,.95),rgba(32,28,36,.95));color:#efe4c8;font:600 13px/1.1 system-ui,sans-serif;display:flex;align-items:center;gap:6px;padding:6px 8px;cursor:pointer;text-align:left;touch-action:manipulation;user-select:none;-webkit-user-select:none;}',
    '.cb-act .cb-ico{width:22px;height:22px;flex:none;}',
    '.cb-act .lbl{flex:1;min-width:0;display:flex;flex-direction:column;gap:2px;}',
    '.cb-act .sub{font-weight:400;font-size:10px;color:#b3a78e;letter-spacing:.02em;}',
    '.cb-act kbd{position:absolute;top:3px;right:4px;font:600 9px/1 system-ui,sans-serif;color:#8d8270;border:1px solid rgba(232,220,192,.2);border-radius:3px;padding:2px 3px;background:rgba(0,0,0,.3);}',
    '.cb-touch .cb-act kbd{display:none;}',
    '.cb-act:hover:not([aria-disabled="true"]){border-color:rgba(232,220,192,.55);background:linear-gradient(180deg,rgba(76,64,80,.98),rgba(40,34,44,.98));}',
    '.cb-act:focus{outline:none;}.cb-act:focus-visible{outline:2px solid #7fa7c9;outline-offset:2px;}',
    '.cb-act:active:not([aria-disabled="true"]){transform:translateY(1px);}',
    '.cb-act[aria-disabled="true"]{opacity:.38;cursor:not-allowed;}',
    '.cb-act.atk .cb-ico{color:#e0702a;}.cb-act.def .cb-ico{color:#7fa7c9;}.cb-act.util .cb-ico{color:#a6b59a;}',
    '.cb-act.abil{border-color:rgba(224,112,42,.45);}.cb-act.abil .cb-ico{color:#e9b46a;}',
    '.cb-act.abil.ready{box-shadow:0 0 0 1px rgba(224,112,42,.6),0 0 14px rgba(224,112,42,.35);}',
    '.cb-act.yield .cb-ico{color:#e8dcc0;}',
    '.cb-act.suggest{border-color:#c9a24a;box-shadow:0 0 0 2px rgba(201,162,74,.55);animation:cbGlow 1.4s infinite;}',
    '@keyframes cbGlow{50%{box-shadow:0 0 0 2px rgba(201,162,74,.2),0 0 14px rgba(201,162,74,.45)}}',
    '.cb-act.confirm{background:linear-gradient(180deg,#6b2a22,#3d1612);border-color:#e0702a;}',
    '.cb-act.nope{animation:cbNope .3s;}',
    '@keyframes cbNope{25%{transform:translateX(-4px)}75%{transform:translateX(4px)}}',
    '.cb-actions>.cb-act:last-child:nth-child(3n+2){grid-column:span 2;}',
    '.cb-abil{display:grid;grid-template-columns:repeat(3,1fr);gap:6px;}',
    '.cb-why{min-height:16px;font:12px/1.3 system-ui,sans-serif;color:#d9a48a;text-align:center;}',
    '.cb-busy .cb-act{pointer-events:none;}',
    '.cb-busy .cb-actions,.cb-busy .cb-abil{opacity:.55;transition:opacity .2s;}',
    /* hit feedback */
    '.cb-shake{animation:cbShake .38s;}',
    '@keyframes cbShake{20%{transform:translate(-6px,1px)}40%{transform:translate(5px,-1px)}60%{transform:translate(-3px,0)}80%{transform:translate(2px,0)}}',
    '.cb-flash::after{content:"";position:absolute;inset:0;border-radius:inherit;pointer-events:none;animation:cbFlash .5s ease-out forwards;}',
    '.cb-flash.red::after{background:rgba(220,40,30,.45);}.cb-flash.gold::after{background:rgba(240,200,90,.45);}.cb-flash.blue::after{background:rgba(127,167,201,.4);}',
    '@keyframes cbFlash{from{opacity:1}to{opacity:0}}',
    '.cb-float{position:absolute;z-index:5;font:800 22px/1 system-ui,sans-serif;color:#ff6a55;text-shadow:0 2px 0 #000,0 0 10px rgba(0,0,0,.8);pointer-events:none;animation:cbFloat 1.15s ease-out forwards;}',
    '.cb-float.big{font-size:30px;color:#ff3b2b;}.cb-float.bleed{font-size:15px;color:#e05a5a;}.cb-float.mine{color:#ffd98a;}.cb-float.ally{color:#f0a070;font-size:17px;}',
    '@keyframes cbFloat{0%{opacity:0;transform:translateY(6px) scale(.7)}15%{opacity:1;transform:translateY(0) scale(1.1)}100%{opacity:0;transform:translateY(-40px) scale(1)}}',
    '.cb-rm .cb-float{animation:cbFloatRM 1.15s linear forwards;}',
    '@keyframes cbFloatRM{0%,70%{opacity:1}100%{opacity:0}}',
    '.cb-bubble{position:absolute;z-index:4;right:8px;bottom:-14px;max-width:min(70%,420px);background:rgba(15,12,16,.96);border:1px solid rgba(201,162,74,.6);border-radius:10px;padding:6px 10px;font-size:14px;line-height:1.3;color:#f3e6c4;box-shadow:0 6px 16px rgba(0,0,0,.6);opacity:0;transform:translateY(4px);transition:opacity .25s,transform .25s;pointer-events:none;}',
    '.cb-bubble.on{opacity:1;transform:none;}',
    '.cb-bubble .lang{display:block;font:600 9px/1.2 system-ui,sans-serif;letter-spacing:.1em;text-transform:uppercase;color:#a89c84;margin-bottom:2px;}',
    '.cb-me .cb-bubble{border-color:rgba(232,120,74,.7);}',
    '.cb-banner{position:absolute;left:50%;top:38%;z-index:20;transform:translate(-50%,-50%);pointer-events:none;font-family:"Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;font-size:clamp(26px,6vw,46px);letter-spacing:.08em;text-transform:uppercase;text-align:center;white-space:nowrap;text-shadow:0 3px 0 #000,0 0 24px rgba(0,0,0,.9);opacity:0;}',
    '.cb-banner.on{animation:cbBanner 1.3s ease-out forwards;}',
    '.cb-banner.gold{color:#f0cf7a;}.cb-banner.bad{color:#ff7a66;}.cb-banner.good{color:#e9cf8a;}.cb-banner.valour{color:#ffb070;}',
    '@keyframes cbBanner{0%{opacity:0;transform:translate(-50%,-50%) scale(.8)}15%{opacity:1;transform:translate(-50%,-50%) scale(1.04)}75%{opacity:1;transform:translate(-50%,-50%) scale(1)}100%{opacity:0;transform:translate(-50%,-60%) scale(1)}}',
    /* modal layer (help, intro, result, breather, parry) */
    '.cb-modal{position:absolute;inset:0;z-index:30;display:flex;align-items:center;justify-content:center;padding:14px;background:rgba(6,5,8,.78);}',
    '.cb-modal[hidden]{display:none;}',
    '.cb-box{width:min(640px,100%);max-height:100%;overflow-y:auto;overscroll-behavior:contain;background:linear-gradient(180deg,#26212b,#17141a);border:1px solid rgba(201,162,74,.45);border-radius:12px;box-shadow:0 20px 60px rgba(0,0,0,.7);padding:18px 18px 16px;}',
    '.cb-box h2{margin:0 0 4px;font-family:"Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;font-weight:normal;font-size:26px;color:#f0dfb2;letter-spacing:.04em;}',
    '.cb-box h3{margin:14px 0 6px;font:700 12px/1.2 system-ui,sans-serif;letter-spacing:.14em;text-transform:uppercase;color:#c9a24a;}',
    '.cb-box p{margin:0 0 8px;line-height:1.45;color:#ddd1b6;font-size:15px;}',
    '.cb-box .kicker{font:600 11px/1.2 system-ui,sans-serif;letter-spacing:.16em;text-transform:uppercase;color:#e0702a;margin-bottom:6px;}',
    '.cb-rune{color:#c9a24a;opacity:.6;letter-spacing:.5em;text-align:center;font-size:14px;margin:6px 0;}',
    '.cb-table{width:100%;border-collapse:collapse;font:13px/1.35 system-ui,sans-serif;}',
    '.cb-table td{padding:5px 6px;border-bottom:1px solid rgba(232,220,192,.1);vertical-align:top;color:#ddd1b6;}',
    '.cb-table td:first-child{white-space:nowrap;color:#f0dfb2;font-weight:600;}',
    '.cb-table .cb-ico{width:16px;height:16px;vertical-align:-3px;margin-right:4px;}',
    '.cb-keys{display:grid;grid-template-columns:repeat(auto-fill,minmax(150px,1fr));gap:4px 12px;font:13px/1.4 system-ui,sans-serif;color:#cfc3a8;}',
    '.cb-keys kbd{display:inline-block;min-width:20px;text-align:center;font:600 11px/1 system-ui,sans-serif;border:1px solid rgba(232,220,192,.3);border-radius:4px;padding:3px 5px;margin-right:6px;background:rgba(0,0,0,.35);color:#f0dfb2;}',
    '.cb-btns{display:flex;flex-wrap:wrap;gap:8px;justify-content:flex-end;margin-top:14px;position:sticky;bottom:-16px;padding:10px 0 2px;background:linear-gradient(180deg,rgba(23,20,26,0),#17141a 35%);}',
    '.cb-touch .cb-key{display:none;}',
    '.cb-btn{min-height:46px;padding:10px 18px;border-radius:8px;border:1px solid rgba(232,220,192,.3);background:rgba(58,50,64,.9);color:#efe4c8;font:600 15px/1 system-ui,sans-serif;cursor:pointer;touch-action:manipulation;}',
    '.cb-btn.primary{background:linear-gradient(180deg,#b5571f,#7c3512);border-color:#e0702a;color:#fff3df;}',
    '.cb-btn:hover,.cb-btn:focus-visible{outline:none;box-shadow:0 0 0 2px rgba(201,162,74,.7);}',
    '.cb-vs{display:flex;align-items:center;justify-content:center;gap:clamp(10px,4vw,34px);margin:10px 0 8px;}',
    '.cb-vs .cb-portrait{width:clamp(92px,24vw,150px);height:clamp(110px,29vw,180px);}',
    '.cb-vs-word{font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:clamp(28px,7vw,48px);color:#e0702a;text-shadow:0 0 18px rgba(224,112,42,.5);}',
    '.cb-vs-names{display:flex;justify-content:space-between;gap:12px;font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:17px;}',
    '.cb-vs-names span:last-child{text-align:right;}',
    '.cb-vs-names small{display:block;font:11px/1.3 system-ui,sans-serif;color:#a89c84;letter-spacing:.06em;}',
    '.cb-quote{font-style:italic;color:#e9d7a8;border-left:3px solid #9b1c1c;padding:4px 10px;margin:10px 0;}',
    '.cb-quote .lang{display:block;font:600 9px/1.2 system-ui,sans-serif;font-style:normal;letter-spacing:.1em;text-transform:uppercase;color:#a89c84;}',
    '.cb-rules{list-style:none;margin:6px 0 0;padding:0;font:13px/1.45 system-ui,sans-serif;color:#d6c9ac;}',
    '.cb-rules li{padding-left:16px;position:relative;margin-bottom:3px;}',
    '.cb-rules li::before{content:"\\16B1";position:absolute;left:0;color:#c9a24a;}',
    '.cb-stats{display:grid;grid-template-columns:repeat(auto-fill,minmax(130px,1fr));gap:6px;margin:10px 0;}',
    '.cb-stat{background:rgba(0,0,0,.3);border:1px solid rgba(232,220,192,.12);border-radius:8px;padding:8px;text-align:center;}',
    '.cb-stat b{display:block;font:700 20px/1.1 system-ui,sans-serif;color:#f0dfb2;}',
    '.cb-stat span{font:11px/1.2 system-ui,sans-serif;color:#a89c84;letter-spacing:.06em;text-transform:uppercase;}',
    '.cb-result-win h2{color:#f0cf7a;}.cb-result-lose h2{color:#ff8a76;}',
    '.cb-tap{font:12px/1.2 system-ui,sans-serif;color:#a89c84;text-align:center;margin-top:10px;letter-spacing:.08em;}',
    /* parry ring */
    '.cb-parry{position:absolute;inset:0;z-index:25;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:10px;background:rgba(6,5,8,.55);cursor:pointer;touch-action:manipulation;user-select:none;-webkit-user-select:none;}',
    '.cb-parry svg{width:min(62vw,240px);height:min(62vw,240px);}',
    '.cb-parry-txt{font:700 15px/1.3 system-ui,sans-serif;letter-spacing:.1em;text-transform:uppercase;color:#f0dfb2;text-shadow:0 2px 6px #000;text-align:center;}',
    '.cb-parry-res{font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:30px;min-height:36px;text-shadow:0 2px 6px #000;}',
    '.cb-parry-res.perfect{color:#f0cf7a;}.cb-parry-res.good{color:#cfe0f0;}.cb-parry-res.miss{color:#ff7a66;}',
    /* desktop / landscape */
    '@media (min-width:860px){.cb-cols{flex-direction:row;align-items:stretch;}.cb-col.a{flex:1.08;}.cb-col.b{flex:1;}.cb-col.a .cb-me{margin-top:auto;}.cb-log{flex:1;max-height:none;min-height:110px;}.cb-portrait{width:92px;height:110px;}.cb-me .cb-portrait{width:72px;height:86px;}.cb-intent-text{font-size:17px;}.cb-act{min-height:54px;font-size:14px;}.cb-title{font-size:22px;}}',
    '@media (min-width:860px) and (max-height:760px){.cb-portrait{width:76px;height:91px;}.cb-act{min-height:48px;}.cb-intent{min-height:84px;}}',
    '@media (max-width:600px){.cb-bubble{font-size:13px;left:84px;right:6px;max-width:none;bottom:-12px;padding:5px 8px;}}',
    '@media (max-width:400px){.cb-act{font-size:12px;padding:5px 6px;gap:4px;min-height:48px;}.cb-act .cb-ico{width:18px;height:18px;}.cb-intent-text{font-size:15px;}.cb-intent-ico{width:48px;height:48px;}.cb-intent-ico .cb-ico{width:26px;height:26px;}.cb-portrait{width:62px;height:74px;}.cb-me .cb-portrait{width:52px;height:62px;}.cb-name{font-size:15px;}.cb-title{font-size:16px;}}',
    '@media (max-height:500px) and (min-width:600px){.cb-cols{flex-direction:row;}.cb-col.a,.cb-col.b{flex:1;}.cb-log{max-height:70px;}.cb-act{min-height:40px;}.cb-portrait{width:54px;height:65px;}.cb-me .cb-portrait{width:46px;height:55px;}.cb-intent{min-height:0;}.cb-intent-text{font-size:14px;}}',
    '@media (max-width:600px) and (max-height:720px){.cb-inner{gap:6px;padding-top:4px;}.cb-top{min-height:34px;}.cb-iconbtn{width:34px;height:34px;}.cb-col{gap:6px;}.cb-cols{gap:6px;}.cb-card{padding:6px 8px;}.cb-portrait{width:50px;height:60px;}.cb-me .cb-portrait{width:44px;height:53px;}.cb-intent{min-height:0;padding:8px 10px;gap:10px;}.cb-intent-ico{width:40px;height:40px;}.cb-intent-ico .cb-ico{width:22px;height:22px;}.cb-intent-text{font-size:14px;line-height:1.35;}.cb-log{max-height:50px;min-height:40px;font-size:13px;}.cb-act{min-height:40px;}.cb-act .sub{display:none;}.cb-ally{padding:4px 8px;}.cb-ally .cb-portrait{width:30px;height:36px;}.cb-arena svg{height:52px;}.cb-actions,.cb-abil{gap:5px;}}',
    '.cb-rm .cb-shake{animation:none;}.cb-rm .cb-banner.on{animation-duration:1.6s;}.cb-rm .cb-act.suggest{animation:none;}'
  ].join('\n');

  function injectStyle() {
    if (document.getElementById('combat-style')) return;
    var s = document.createElement('style');
    s.id = 'combat-style';
    s.textContent = CSS;
    (document.head || document.documentElement).appendChild(s);
  }

  function h(tag, cls, html) {
    var e = document.createElement(tag);
    if (cls) e.className = cls;
    if (html != null) e.innerHTML = html;
    return e;
  }
  function isTouch() {
    try { return ('ontouchstart' in window) || (window.matchMedia && window.matchMedia('(pointer: coarse)').matches); } catch (e) { return false; }
  }

  var ACT_CLASS = { light_high: 'atk', light_low: 'atk', heavy: 'atk', block_high: 'def', block_low: 'def', parry: 'def', bash: 'atk', dodge: 'def', kick: 'atk', bandage: 'util', breathe: 'util', yield: 'yield', howl: 'abil', holdfast: 'abil', berserk: 'abil' };

  function View(cfg, resolve) {
    this.cfg = normalizeConfig(cfg);
    this.done = resolve;
    this.tries = 0;
    this.assist = 0;
    this.busy = true;
    this.modal = null;
    this.timers = [];
    var st = Game.state || {};
    var maxHp = st.maxHp > 0 ? st.maxHp : 100;
    var hp = typeof st.hp === 'number' ? st.hp : maxHp;
    // A fight never starts with a man already at death's door.
    this.hp0 = clamp(Math.max(Math.round(hp), Math.round(maxHp * 0.35)), 1, maxHp);
    this.stateHp = hp;
    injectStyle();
    this.open();
    this.newFight(true);
  }

  View.prototype.later = function (fn, ms) {
    var self = this;
    var id = setTimeout(function () {
      self.timers = self.timers.filter(function (x) { return x !== id; });
      if (!self.closed) fn();
    }, ms);
    this.timers.push(id);
    return id;
  };
  View.prototype.wait = function (ms) {
    var self = this;
    return new Promise(function (res) { self.later(res, ms); });
  };
  View.prototype.speed = function (ms) {
    if (Combat.fast || (Game.Debug && Game.Debug.instant)) return Math.min(ms, 30);
    return ms;
  };

  View.prototype.open = function () {
    var self = this;
    var ov;
    if (Game.UI && typeof Game.UI.openOverlay === 'function') ov = Game.UI.openOverlay('combat-overlay');
    else {
      ov = h('div', 'overlay combat-overlay');
      ov.style.cssText = 'position:fixed;inset:0;z-index:70;';
      (document.getElementById('game') || document.body).appendChild(ov);
    }
    this.ov = ov;
    var root = h('div', 'cb-root' + (isTouch() ? ' cb-touch' : '') + (reduceMotion() ? ' cb-rm' : '') + (this.cfg.mode === 'holmgang' ? ' cb-holm' : ''));
    root.setAttribute('role', 'application');
    root.setAttribute('aria-label', 'Combat');
    this.root = root;
    ov.appendChild(root);

    this.bgEl = h('div', 'cb-bg');
    root.appendChild(this.bgEl);
    root.appendChild(h('div', 'cb-shade'));
    try {
      if (Game.Art && typeof Game.Art.mount === 'function') {
        this.art = Game.Art.mount(this.bgEl, { bg: this.bgKey(), fx: this.fxKey(), camera: 'drift' });
      }
    } catch (e) { this.art = null; }

    var wrap = h('div', 'cb-wrap');
    var inner = h('div', 'cb-inner');
    wrap.appendChild(inner);
    root.appendChild(wrap);
    this.wrap = wrap;

    // Header
    var top = h('div', 'cb-top');
    this.titleEl = h('div', 'cb-title');
    this.metaEl = h('div', 'cb-meta');
    var help = h('button', 'cb-iconbtn', icon('help'));
    help.type = 'button';
    help.setAttribute('aria-label', 'How to fight (H)');
    help.title = 'How to fight (H or ?)';
    help.addEventListener('click', function () { if (!self.modal || self.modal === 'help') self.showHelp(); });
    top.appendChild(this.titleEl);
    top.appendChild(this.metaEl);
    top.appendChild(help);
    inner.appendChild(top);

    var cols = h('div', 'cb-cols');
    var A = h('div', 'cb-col a');
    var B = h('div', 'cb-col b');
    cols.appendChild(A); cols.appendChild(B);
    inner.appendChild(cols);

    // Enemy card
    this.foe = h('section', 'cb-panel cb-card cb-foe');
    this.foe.setAttribute('aria-label', 'Your opponent');
    this.foe.innerHTML = '<div class="cb-portrait"></div><div class="cb-info"><div class="cb-name"></div>' +
      '<div class="cb-bar cb-hp"><b></b><i></i><span></span></div>' +
      '<div class="cb-bars2"><div class="cb-bar cb-st"><i></i><span></span></div><div class="cb-bar cb-sh"><i></i><span></span></div></div>' +
      '<div class="cb-chips"></div></div><div class="cb-bubble" aria-live="polite"></div>';
    A.appendChild(this.foe);

    // Intent
    this.intentEl = h('section', 'cb-panel cb-intent');
    this.intentEl.setAttribute('aria-live', 'polite');
    this.intentEl.innerHTML = '<div class="cb-intent-ico"></div><div class="cb-intent-body"><div class="cb-intent-label"></div>' +
      '<div class="cb-intent-text"></div><div class="cb-reveal"></div><div class="cb-intent-tip"></div></div>';
    A.appendChild(this.intentEl);

    // Holmgang cloak
    this.arena = h('section', 'cb-panel cb-arena');
    this.arena.setAttribute('aria-label', 'The holmgang cloak');
    if (this.cfg.mode === 'holmgang') A.appendChild(this.arena);

    // Allies
    this.alliesEl = h('section', 'cb-allies');
    if (this.cfg.allies.length) A.appendChild(this.alliesEl);

    // Player card
    this.me = h('section', 'cb-panel cb-card cb-me');
    this.me.setAttribute('aria-label', 'You');
    this.me.innerHTML = '<div class="cb-portrait"></div><div class="cb-info"><div class="cb-name"></div>' +
      '<div class="cb-bar cb-hp"><b></b><i></i><span></span></div>' +
      '<div class="cb-bars2"><div class="cb-bar cb-st"><i></i><span></span></div><div class="cb-bar cb-sh"><i></i><span></span></div></div>' +
      '<div class="cb-valour-row"><label>Valour</label><div class="cb-bar cb-va"><i></i><span></span></div></div>' +
      '<div class="cb-chips"></div></div><div class="cb-bubble" aria-live="polite"></div>';
    A.appendChild(this.me);

    // Log
    this.logEl = h('section', 'cb-panel cb-log');
    this.logEl.setAttribute('aria-label', 'Combat log');
    this.logEl.setAttribute('aria-live', 'polite');
    B.appendChild(this.logEl);

    // Actions
    this.actsEl = h('div', 'cb-actions');
    this.actsEl.setAttribute('role', 'group');
    this.actsEl.setAttribute('aria-label', 'Actions');
    this.abilEl = h('div', 'cb-abil');
    this.abilEl.setAttribute('role', 'group');
    this.abilEl.setAttribute('aria-label', 'Valour abilities');
    this.whyEl = h('div', 'cb-why');
    this.whyEl.setAttribute('aria-live', 'polite');
    this.btns = {};
    var mk = function (id, parent) {
      var A2 = ACTIONS[id];
      var b = h('button', 'cb-act ' + (ACT_CLASS[id] || ''));
      b.type = 'button';
      b.setAttribute('data-act', id);
      b.innerHTML = icon(A2.icon) + '<span class="lbl"><span class="nm">' + esc(A2.label) + '</span><span class="sub"></span></span><kbd>' + A2.key.toUpperCase() + '</kbd>';
      b.title = A2.name + ' (' + A2.key.toUpperCase() + ')';
      b.addEventListener('click', function (e) { e.preventDefault(); self.onAction(id); });
      parent.appendChild(b);
      self.btns[id] = b;
    };
    MAIN_ACTIONS.forEach(function (id) { if (id !== 'yield' || self.cfg.allowYield) mk(id, self.actsEl); });
    ABILITY_ACTIONS.forEach(function (id) { mk(id, self.abilEl); });
    B.appendChild(this.actsEl);
    B.appendChild(this.abilEl);
    B.appendChild(this.whyEl);

    this.banner = h('div', 'cb-banner');
    root.appendChild(this.banner);
    this.modalEl = h('div', 'cb-modal');
    this.modalEl.hidden = true;
    root.appendChild(this.modalEl);

    this.onKey = function (e) { self.key(e); };
    window.addEventListener('keydown', this.onKey, true);
    this.onResize = function () { if (self.F && !self.closed) self.renderArena(); };
    window.addEventListener('resize', this.onResize);
  };

  View.prototype.bgKey = function () {
    if (this.cfg.bg) return this.cfg.bg;
    if (this.cfg.mode === 'holmgang') return 'holmgang_dawn';
    var first = this.cfg.enemies[0];
    var id = typeof first === 'string' ? first : (first && first.id);
    if (id === 'boar' || id === 'wolf') return 'forest_winter_hunt';
    if (id === 'sigtrygg_training') return 'training_yard';
    if (id === 'fyrdman' || id === 'saxon_spearman' || id === 'saxon_thegn') return 'burning_farmstead';
    return 'battlefield_aftermath';
  };
  View.prototype.fxKey = function () {
    var b = this.bgKey();
    if (b === 'forest_winter_hunt' || b === 'steading_winter') return 'snow';
    if (b === 'burning_farmstead') return 'embers';
    if (b === 'holmgang_dawn') return 'fog';
    if (b === 'battlefield_aftermath') return 'smoke';
    return undefined;
  };

  View.prototype.newFight = function (first) {
    this.F = createFight(this.cfg, { hp: this.hp0, assist: this.assist });
    this.lastHp = { player: this.F.P.hp, enemy: this.F.E.hp };
    this.logEl.innerHTML = '';
    this.setTitle();
    this.renderAll();
    this.intentEl.querySelector('.cb-intent-label').textContent = '';
    this.intentEl.querySelector('.cb-intent-text').textContent = '';
    this.intentEl.querySelector('.cb-intent-ico').innerHTML = '';
    this.setBusy(true);
    var self = this;
    var mode = this.cfg.mode;
    var intro = mode === 'holmgang' ? 'The cloak is pegged out. The crowd presses against the ropes.' :
      mode === 'gauntlet' ? 'They come at you one after another.' : '';
    if (intro) this.log('info', intro);
    var go = function () {
      var b = self.F.E.def.barks && self.F.E.def.barks.intro;
      if (b) self.say('enemy', self.F.E.name, pick(b), self.F.E.def.lang);
      self.startExchange();
    };
    var seen = flags().combat_tutorial_seen;
    var needHelp = !seen || (this.cfg.tutorial && first);
    var needHolm = mode === 'holmgang' && !flags().combat_holmgang_seen;
    if (Combat.skipIntro) { go(); return; }
    this.showIntro(!first).then(function () {
      if (needHelp || needHolm) return self.showHelp(true);
    }).then(go);
  };

  View.prototype.setTitle = function () {
    var F = this.F;
    var t = this.cfg.title ? interp(this.cfg.title) : (this.cfg.mode === 'holmgang' ? 'Holmgang: ' + F.P.name + ' vs ' + F.E.name : F.P.name + ' vs ' + F.E.name);
    var kick = this.cfg.mode === 'holmgang' ? 'Holmgang' + (this.cfg.firstBlood ? ' \u00B7 to first blood' : '') :
      this.cfg.mode === 'gauntlet' ? 'Gauntlet' : (F.training ? 'Training' : 'Duel');
    this.titleEl.innerHTML = '<small>' + esc(kick) + '</small>' + esc(t);
  };

  /* ------------------------------------------------------------------ rendering */
  function setBar(bar, v, max, text) {
    var pct = max > 0 ? clamp(v / max, 0, 1) * 100 : 0;
    var i = bar.querySelector('i'), b = bar.querySelector('b'), s = bar.querySelector('span');
    if (i) i.style.width = pct + '%';
    if (b) b.style.width = pct + '%';
    if (s) s.textContent = text;
    bar.setAttribute('aria-label', text);
  }
  function shieldPips(who) {
    var s = '';
    for (var i = 0; i < who.spares; i++) s += ' \u25CF';
    return s;
  }

  View.prototype.renderCard = function (el, who, isPlayer) {
    var F = this.F;
    var por = el.querySelector('.cb-portrait');
    var key = who.portrait + ':' + (who.mood || 'neutral');
    if (por.getAttribute('data-k') !== key) {
      por.innerHTML = portraitSVG(who.portrait, who.mood || 'neutral');
      por.setAttribute('data-k', key);
      por.className = 'cb-portrait' + (who.def && who.def.tint ? ' cb-tint-' + who.def.tint : '');
    }
    var nm = isPlayer ? esc(who.name) + '<small>' + esc(F.W.name) + '</small>' : esc(who.name) + '<small>' + esc(who.title || '') + '</small>';
    el.querySelector('.cb-name').innerHTML = nm;
    setBar(el.querySelector('.cb-hp'), who.hp, who.maxHp, 'Health ' + who.hp + ' / ' + who.maxHp);
    setBar(el.querySelector('.cb-st'), who.stam, who.maxStam, 'Stamina ' + Math.round(who.stam));
    var sh = el.querySelector('.cb-sh');
    if (who.hasShield) {
      sh.style.visibility = '';
      setBar(sh, who.shield, who.shieldMax, 'Shield ' + Math.round(who.shield) + shieldPips(who));
    } else {
      sh.style.visibility = '';
      setBar(sh, 0, 1, isPlayer && F.W.twoHanded ? 'Two-handed' : (who.def && who.def.beast ? 'Hide & tusk' : 'No shield'));
    }
    if (isPlayer) setBar(el.querySelector('.cb-va'), who.valour, 100, Math.round(who.valour) + ' / 100' + (who.valour >= 100 ? '  \u2014 Berserk ready' : who.valour >= 25 ? '  \u2014 ability ready' : ''));
    var chips = [];
    if (who.bleed) chips.push('<span class="cb-chip bad bleed">Bleeding</span>');
    if (isPlayer) {
      if (who.winded) chips.push('<span class="cb-chip ice">Winded</span>');
      if (who.ribs) chips.push('<span class="cb-chip bad">Cracked ribs</span>');
      if (who.arm) chips.push('<span class="cb-chip bad">Broken arm</span>');
      if (who.howl) chips.push('<span class="cb-chip good">Howl \u00D7' + who.howl + '</span>');
      if (who.holdfast) chips.push('<span class="cb-chip good">Hold Fast \u00D7' + who.holdfast + '</span>');
      if (who.heavyWound && !who.bleed) chips.push('<span class="cb-chip bad">Wounded</span>');
    } else {
      if (who.forceOpen) chips.push('<span class="cb-chip good">Off-balance</span>');
      if (who.stam < 25) chips.push('<span class="cb-chip ice">Tiring</span>');
      if (who.def.noStagger) chips.push('<span class="cb-chip">Feels no pain</span>');
      if (who.heavyWound && !who.bleed) chips.push('<span class="cb-chip bad">Wounded</span>');
    }
    el.querySelector('.cb-chips').innerHTML = chips.join('');
  };

  View.prototype.renderArena = function () {
    if (this.cfg.mode !== 'holmgang') return;
    var F = this.F;
    var W = Math.max(280, Math.round((this.arena.clientWidth || 600) - 20)), H = 64;
    var slot = W / 10;               // positions -5..5 across the width
    var X = function (p) { return W / 2 + p * slot; };
    var cl = X(-EDGE), cr = X(EDGE);
    var px = X(F.pos - 0.5), ex = X(F.pos + 0.5);
    var svg = '<svg viewBox="0 0 ' + W + ' ' + H + '" role="img" aria-label="Position on the cloak">' +
      '<defs><pattern id="cbWeave" width="8" height="8" patternUnits="userSpaceOnUse"><path d="M0 8L8 0" stroke="rgba(0,0,0,.25)" stroke-width="2"/></pattern>' +
      '<linearGradient id="cbCloak" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#7c2a22"/><stop offset="1" stop-color="#4a1612"/></linearGradient></defs>' +
      '<rect x="0" y="16" width="' + W + '" height="40" fill="#2c2a24"/>' +
      '<rect x="' + X(-OUT - 1) + '" y="16" width="' + slot * 1.5 + '" height="40" fill="rgba(155,28,28,.25)"/>' +
      '<rect x="' + X(OUT - 0.5) + '" y="16" width="' + slot * 1.5 + '" height="40" fill="rgba(155,28,28,.25)"/>' +
      '<rect x="' + cl + '" y="18" width="' + (cr - cl) + '" height="36" fill="url(#cbCloak)" stroke="#c9a24a" stroke-width="1.5"/>' +
      '<rect x="' + cl + '" y="18" width="' + (cr - cl) + '" height="36" fill="url(#cbWeave)"/>' +
      '<rect x="' + (cl + 6) + '" y="22" width="' + (cr - cl - 12) + '" height="28" fill="none" stroke="rgba(232,220,192,.35)" stroke-dasharray="6 5"/>' +
      '<path d="M' + (cl - 10) + ' 13H' + (cr + 10) + 'M' + (cl - 10) + ' 59H' + (cr + 10) + '" stroke="#a88a5a" stroke-width="2" stroke-dasharray="2 3"/>' +
      [cl, cr].map(function (x) { return '<rect x="' + (x - 2) + '" y="10" width="4" height="10" fill="#d8c8a0"/><rect x="' + (x - 2) + '" y="52" width="4" height="10" fill="#d8c8a0"/>'; }).join('');
    for (var p = -EDGE + 1; p < EDGE; p++) svg += '<line x1="' + X(p) + '" y1="20" x2="' + X(p) + '" y2="52" stroke="rgba(232,220,192,.08)"/>';
    var tok = function (x, fill, ring, letter, label) {
      return '<g class="cb-tok" transform="translate(' + x + ',36)"><circle r="15" fill="' + fill + '" stroke="' + ring + '" stroke-width="3"/>' +
        '<circle r="5" fill="' + ring + '"/><text y="-19" text-anchor="middle" font-family="system-ui,sans-serif" font-size="10" font-weight="700" fill="#efe4c8">' + esc(label) + '</text></g>';
    };
    var short = F.E.name.length <= 16 ? F.E.name : F.E.name.split(' ')[0];
    svg += tok(px, '#2f4a63', '#9cc0dc', 'U', 'You') + tok(ex, '#5a1c18', '#e0702a', 'E', short);
    svg += '</svg>';
    var status, cls = '';
    if (F.pos <= -EDGE) { status = 'One foot off! One more step and you have fled'; cls = 'warn'; }
    else if (F.pos <= -2) { status = 'You are being driven toward the edge'; cls = 'warn'; }
    else if (F.pos >= EDGE) { status = F.E.tn + ' has a foot off the cloak!'; cls = 'good'; }
    else if (F.pos >= 2) { status = F.E.tn + ' is near the edge'; cls = 'good'; }
    else if (F.pos === 0) status = 'Even ground';
    else status = F.pos > 0 ? 'You are pressing him back' : 'You have given a step';
    var shields = function (who) { return who.hasShield ? (who.spares + 1) : 0; };
    this.arena.innerHTML = '<div class="cb-arena-head"><span>Shields: you ' + shields(F.P) + ' \u00B7 ' + esc(short) + ' ' + shields(F.E) + '</span><span class="' + cls + '">' + esc(capSent(status)) + '</span></div>' + svg;
  };

  View.prototype.renderAllies = function () {
    var F = this.F;
    if (!F.allies.length) return;
    var html = F.allies.map(function (a) {
      return '<div class="cb-panel cb-ally' + (a.down ? ' down' : '') + '" data-ally="' + esc(a.id) + '"><div class="cb-portrait">' + portraitSVG(a.portrait, a.down ? 'hurt' : 'neutral') + '</div>' +
        '<div class="cb-info"><div class="cb-name">' + esc(a.name) + '<small>' + (a.down ? 'Down' : 'Fighting beside you') + '</small></div>' +
        '<div class="cb-bar cb-ally-hp"><i style="width:' + (a.hp / a.maxHp * 100) + '%"></i><span>' + a.hp + ' / ' + a.maxHp + '</span></div></div>' +
        '<div class="cb-bubble"></div></div>';
    }).join('');
    this.alliesEl.innerHTML = html;
  };

  View.prototype.renderButtons = function () {
    var F = this.F, self = this;
    Object.keys(this.btns).forEach(function (id) {
      var b = self.btns[id];
      var av = availability(F, id);
      b.setAttribute('aria-disabled', av.ok ? 'false' : 'true');
      b.setAttribute('data-why', av.ok ? '' : av.why);
      var sub = b.querySelector('.sub');
      var c = costOf(F, id);
      var txt = '';
      if (ACTIONS[id].valour) txt = ACTIONS[id].valour + ' valour';
      else if (c) txt = c + ' stamina';
      else if (id === 'block_high' || id === 'block_low') txt = F.P.holdfast ? 'free (Hold Fast)' : F.P.hasShield ? 'shield' : 'with haft';
      else if (id === 'parry') txt = 'timed';
      else if (id === 'bandage') txt = F.P.bleed ? 'stop bleeding' : 'not bleeding';
      else if (id === 'breathe') txt = '+stamina';
      else if (id === 'yield') txt = 'give up';
      if (id === 'bash' && !F.P.hasShield) txt = F.W.twoHanded ? 'no shield' : 'shield gone';
      if (id === 'dodge' && F.holm && F.pos <= -EDGE) txt = 'no room';
      sub.textContent = txt;
      b.classList.toggle('ready', !!ACTIONS[id].valour && av.ok);
    });
  };

  View.prototype.renderAll = function () {
    var F = this.F;
    this.renderCard(this.foe, F.E, false);
    this.renderCard(this.me, F.P, true);
    this.renderArena();
    this.renderAllies();
    this.renderButtons();
    var d = DIFF[F.dkey];
    var meta = 'Exchange ' + Math.max(1, F.exchange);
    if (F.queue.length > 1) meta += ' \u00B7 Foe ' + (F.idx + 1) + '/' + F.queue.length;
    if (F.dkey !== 'normal') meta += ' \u00B7 ' + d.label;
    if (this.assist) meta += ' \u00B7 Eased';
    this.metaEl.textContent = meta;
  };

  View.prototype.renderIntent = function () {
    var F = this.F, I = F.intent;
    if (!I) return;
    var tone = INTENT_TONE[I.display] || 'atk';
    var ico = this.intentEl.querySelector('.cb-intent-ico');
    ico.className = 'cb-intent-ico cb-tone-' + tone;
    ico.innerHTML = icon(I.display);
    var lab = this.intentEl.querySelector('.cb-intent-label');
    lab.className = 'cb-intent-label cb-tone-' + tone;
    lab.textContent = (I.overcommit ? 'All-out ' : '') + I.label;
    this.intentEl.querySelector('.cb-intent-text').innerHTML = rich(capSent(I.text));
    var rv = this.intentEl.querySelector('.cb-reveal');
    rv.textContent = ''; rv.className = 'cb-reveal';
    var tip = this.intentEl.querySelector('.cb-intent-tip');
    var showTips = this.cfg.tutorial || (F.training && F.exchange <= 8);
    tip.textContent = showTips ? (F.E.def.coach ? 'Sigtrygg: ' : 'Tip: ') + (COACH_TIPS[I.display] || '') : '';
    var self = this;
    Object.keys(this.btns).forEach(function (id) { self.btns[id].classList.remove('suggest'); });
    if (showTips && I.honest) {
      (ANSWERS[I.display] || []).slice(0, 2).forEach(function (id) {
        if (self.btns[id] && availability(F, id).ok) self.btns[id].classList.add('suggest');
      });
    }
    this.intentEl.classList.remove('cb-new');
    void this.intentEl.offsetWidth;
    this.intentEl.classList.add('cb-new');
  };

  /* ------------------------------------------------------------------ feedback */
  View.prototype.log = function (kind, text) {
    var p = h('p', kind || 'info', rich(capSent(text)));
    var old = this.logEl.querySelectorAll('p:not(.old)');
    if (old.length > 14) old[0].classList.add('old');
    this.logEl.appendChild(p);
    while (this.logEl.children.length > 60) this.logEl.removeChild(this.logEl.firstChild);
    this.logEl.scrollTop = this.logEl.scrollHeight;
  };
  View.prototype.say = function (who, name, text, lang) {
    var narr = /^\*.*\*$/.test(text);
    var langTag = lang === 'english' ? 'in English' : lang === 'norse' ? 'in Norse' : '';
    var el = who === 'ally' ? this.alliesEl.querySelector('.cb-ally:not(.down) .cb-bubble') || this.alliesEl.querySelector('.cb-bubble') : this.foe.querySelector('.cb-bubble');
    if (el) {
      el.innerHTML = (langTag && !narr ? '<span class="lang">' + esc(name) + ' \u00B7 ' + langTag + '</span>' : '<span class="lang">' + esc(name) + '</span>') +
        (narr ? rich(text) : '\u201C' + rich(text) + '\u201D');
      el.classList.add('on');
      clearTimeout(el._t);
      el._t = setTimeout(function () { el.classList.remove('on'); }, 3200);
    }
    this.log('say', narr ? text : '**' + name + ':** \u201C' + text + '\u201D');
  };
  View.prototype.float = function (cardEl, n, cls) {
    if (!cardEl) return;
    var f = h('span', 'cb-float ' + (cls || ''), '\u2212' + n);
    f.style.left = (35 + Math.random() * 40) + '%';
    f.style.top = (10 + Math.random() * 30) + '%';
    cardEl.appendChild(f);
    setTimeout(function () { if (f.parentNode) f.parentNode.removeChild(f); }, 1250);
  };
  View.prototype.hitFx = function (cardEl, color, shake) {
    if (!cardEl) return;
    cardEl.classList.remove('cb-flash', 'red', 'gold', 'blue', 'cb-shake');
    void cardEl.offsetWidth;
    cardEl.classList.add('cb-flash', color || 'red');
    if (shake && !reduceMotion()) cardEl.classList.add('cb-shake');
    setTimeout(function () { cardEl.classList.remove('cb-flash', 'red', 'gold', 'blue', 'cb-shake'); }, 600);
  };
  View.prototype.showBanner = function (text, kind) {
    var b = this.banner;
    b.className = 'cb-banner';
    b.textContent = text;
    void b.offsetWidth;
    b.className = 'cb-banner on ' + (kind || 'gold');
  };
  View.prototype.setBusy = function (v) {
    this.busy = v;
    this.root.classList.toggle('cb-busy', !!v);
  };

  /* Play a list of engine events. */
  View.prototype.play = function (events) {
    var self = this, F = this.F;
    var delay = 0, bannerAt = 0;
    events.forEach(function (e) {
      switch (e.t) {
        case 'log': self.log(e.kind, e.text); break;
        case 'reveal': {
          var rv = self.intentEl.querySelector('.cb-reveal');
          if (e.lie) {
            rv.className = 'cb-reveal lie';
            rv.textContent = 'Feint! It was a ' + e.label.toLowerCase() + '.' + (e.read ? ' You read it.' : e.fooled ? ' He fooled you.' : '');
            var ico = self.intentEl.querySelector('.cb-intent-ico');
            ico.innerHTML = icon(e.actual);
            ico.className = 'cb-intent-ico cb-tone-' + (INTENT_TONE[e.actual] || 'atk');
          } else {
            rv.className = 'cb-reveal truth';
            rv.textContent = '';
          }
          break;
        }
        case 'dmg': {
          var card = e.who === 'player' ? self.me : e.who === 'enemy' ? self.foe : self.alliesEl.querySelector('.cb-ally');
          (function (card, e, d) {
            self.later(function () {
              self.float(card, e.n, (e.bleed ? 'bleed' : e.heavy ? 'big' : '') + (e.who === 'enemy' ? ' mine' : e.who === 'ally' ? ' ally' : ''));
              if (!e.bleed) self.hitFx(card, e.who === 'enemy' ? 'gold' : 'red', e.heavy || e.who === 'player');
            }, self.speed(d));
          })(card, e, delay);
          delay += e.bleed ? 0 : 140;
          break;
        }
        case 'flash': self.hitFx(e.who === 'player' ? self.me : self.foe, e.color, false); break;
        case 'bark': self.say(e.who, e.name, e.text, e.lang); break;
        case 'sfx': sfx(e.name); break;
        case 'banner':
          (function (e, d) { self.later(function () { self.showBanner(e.text, e.kind); }, self.speed(d)); })(e, bannerAt);
          bannerAt += 900;
          break;
        case 'mood': F[e.who === 'enemy' ? 'E' : 'P'].mood = e.mood; break;
        case 'kin':
          try { if (Game.State && typeof Game.State.apply === 'function') Game.State.apply({ kin: e.delta }); } catch (err) { /* ignore */ }
          break;
        case 'next': self.pendingNext = e; break;
        case 'down': self.hitFx(self.foe, 'red', true); break;
        case 'end': break;
      }
    });
    this.renderAll();
    // Moods relax after a moment.
    this.later(function () { if (F.E) F.E.mood = 'neutral'; if (!self.closed) self.renderCard(self.foe, F.E, false); }, this.speed(1400));
    return this.wait(this.speed(Math.max(delay, 120) + 520 + (bannerAt ? 300 : 0)));
  };

  /* ------------------------------------------------------------------ flow */
  View.prototype.startExchange = function () {
    if (this.closed) return;
    var F = this.F;
    var res = prepare(F);
    if (res.events.length) this.play(res.events);
    this.F.P.mood = F.P.hp < F.P.maxHp * 0.3 ? 'hurt' : 'neutral';
    if (F.E.mood !== 'hurt') F.E.mood = (F.intent.actual === 'recover') ? 'shock' : (INTENTS[F.intent.display] && INTENTS[F.intent.display].atk ? 'angry' : 'neutral');
    this.renderAll();
    this.renderIntent();
    this.setBusy(false);
    if (F.P.hp < F.P.maxHp * 0.25) sfx('heartbeat');
    var focusOn = this.root.querySelector('.cb-act.suggest') || null;
    if (focusOn && !isTouch()) try { focusOn.focus({ preventScroll: true }); } catch (e) { /* ignore */ }
  };

  View.prototype.onAction = function (id) {
    if (this.closed || this.busy || this.modal) return;
    var F = this.F, self = this;
    var av = availability(F, id);
    var b = this.btns[id];
    if (!av.ok) {
      this.whyEl.textContent = av.why;
      if (b) { b.classList.remove('nope'); void b.offsetWidth; b.classList.add('nope'); }
      clearTimeout(this._whyT);
      this._whyT = setTimeout(function () { self.whyEl.textContent = ''; }, 2400);
      return;
    }
    this.whyEl.textContent = '';
    if (id === 'yield') {
      if (!this.yieldArmed) {
        this.yieldArmed = true;
        b.classList.add('confirm');
        b.querySelector('.nm').textContent = 'Yield? Again';
        this.whyEl.textContent = 'Press Yield again to give up the fight.';
        this.later(function () { self.yieldArmed = false; b.classList.remove('confirm'); b.querySelector('.nm').textContent = ACTIONS.yield.label; }, 3000);
        return;
      }
      this.yieldArmed = false;
      this.setBusy(true);
      this.play(resolve(F, 'yield')).then(function () { self.finish(); });
      return;
    }
    if (id === 'howl' || id === 'holdfast') {
      var r = useAbility(F, id);
      this.play(r.events);
      if (r.changed) this.renderIntent();
      return;
    }
    this.setBusy(true);
    sfx(id === 'heavy' || id === 'berserk' ? 'whoosh' : 'click');
    if (id === 'parry') {
      this.runParry().then(function (q) { self.doResolve('parry', q); });
    } else {
      this.doResolve(id);
    }
  };

  View.prototype.doResolve = function (id, q) {
    var self = this, F = this.F;
    var ev = resolve(F, id, q);
    this.pendingNext = null;
    this.play(ev).then(function () {
      if (self.closed) return;
      if (F.over) return self.finish();
      if (self.pendingNext) {
        var n = self.pendingNext;
        self.pendingNext = null;
        return self.showBreather(n).then(function () { self.startExchange(); });
      }
      return self.wait(self.speed(260)).then(function () { self.startExchange(); });
    });
  };

  /* ------------------------------------------------------------------ parry timing */
  View.prototype.runParry = function () {
    var self = this, F = this.F;
    var a = F.intent.actual;
    var dur = a === 'heavy' ? 1350 : (a === 'bash' || a === 'charge') ? 900 : 1050;
    var tt = dur * 0.72;
    var mult = F.W.parry * F.D.win;
    var perfect = 75 * mult, good = 175 * mult;
    if (Combat.parryOverride) return Promise.resolve(Combat.parryOverride);
    return new Promise(function (res) {
      var R0 = 92, RT = 40;
      var v = (R0 - RT) / tt;
      var el = h('div', 'cb-parry');
      el.setAttribute('role', 'button');
      el.setAttribute('aria-label', 'Parry: tap when the rings meet');
      var pb = Math.max(2, v * perfect * 2), gb = Math.max(4, v * good * 2);
      el.innerHTML = '<svg viewBox="0 0 200 200" aria-hidden="true">' +
        '<circle cx="100" cy="100" r="' + RT + '" fill="none" stroke="rgba(127,167,201,.35)" stroke-width="' + gb + '"/>' +
        '<circle cx="100" cy="100" r="' + RT + '" fill="none" stroke="rgba(240,207,122,.85)" stroke-width="' + pb + '"/>' +
        '<circle class="mv" cx="100" cy="100" r="' + R0 + '" fill="none" stroke="#f3e6c4" stroke-width="4"/>' +
        '<g transform="translate(76 76)" color="#e8dcc0">' + ICON_PATHS.parry + '</g></svg>' +
        '<div class="cb-parry-txt">Tap when the rings meet<br><small style="font-weight:400;letter-spacing:.05em;opacity:.8">Space \u00B7 Enter \u00B7 R \u00B7 or tap</small></div><div class="cb-parry-res"></div>';
      self.root.appendChild(el);
      var mv = el.querySelector('.mv');
      var resEl = el.querySelector('.cb-parry-res');
      var t0 = performance.now();
      var doneQ = null;
      var raf;
      self.parryEl = el;
      var finish = function (q) {
        if (doneQ) return;
        doneQ = q;
        cancelAnimationFrame(raf);
        resEl.className = 'cb-parry-res ' + q;
        resEl.textContent = q === 'perfect' ? 'Perfect!' : q === 'good' ? 'Good' : 'Missed';
        el.setAttribute('data-phase', 'done');
        self.parryTap = null;
        self.later(function () { if (el.parentNode) el.parentNode.removeChild(el); self.parryEl = null; res(q); }, self.speed(q === 'perfect' ? 480 : 380));
      };
      var tap = function () {
        var t = performance.now() - t0;
        var dt = Math.abs(t - tt);
        finish(dt <= perfect ? 'perfect' : dt <= good ? 'good' : 'miss');
      };
      self.parryTap = tap;
      el.addEventListener('pointerdown', function (e) { e.preventDefault(); tap(); });
      var frame = function () {
        var t = performance.now() - t0;
        var r = Math.max(0, R0 - v * t);
        mv.setAttribute('r', r.toFixed(1));
        var dt = t - tt;
        el.setAttribute('data-phase', Math.abs(dt) <= perfect ? 'perfect' : Math.abs(dt) <= good ? 'good' : dt < 0 ? 'early' : 'late');
        if (t >= dur) { finish('miss'); return; }
        raf = requestAnimationFrame(frame);
      };
      raf = requestAnimationFrame(frame);
    });
  };

  /* ------------------------------------------------------------------ modals */
  View.prototype.openModal = function (name, html, cls) {
    this.modal = name;
    this.modalEl.hidden = false;
    this.modalEl.innerHTML = '<div class="cb-box ' + (cls || '') + '" role="dialog" aria-modal="true">' + html + '</div>';
    return this.modalEl.querySelector('.cb-box');
  };
  View.prototype.closeModal = function () {
    this.modal = null;
    this.modalEl.hidden = true;
    this.modalEl.innerHTML = '';
  };

  View.prototype.showIntro = function (retry) {
    var self = this, F = this.F, cfg = this.cfg;
    if (Combat.fast) return Promise.resolve();
    return new Promise(function (res) {
      var E = F.E;
      var rules = [];
      if (cfg.mode === 'holmgang') {
        rules.push(F.shieldsTotal > 1 ? 'Each fighter has ' + F.shieldsTotal + ' shields.' : 'Each fighter has one shield.');
        rules.push('One foot off the cloak is a retreat (Kin \u22125). Both feet is flight: the duel is lost.');
        rules.push(cfg.firstBlood ? 'The duel ends at first blood: the first heavy wound.' : 'The duel ends when a man falls' + (cfg.allowYield ? ' or yields.' : '.'));
      } else if (cfg.mode === 'gauntlet' || F.queue.length > 1) {
        rules.push(F.queue.length + ' foes, one after another.' + (cfg.mode === 'gauntlet' ? ' You get a breath between them.' : ''));
      }
      if (F.allies.length) rules.push(F.allies.map(function (a) { return a.name; }).join(' and ') + ' fight' + (F.allies.length === 1 ? 's' : '') + ' beside you.');
      if (F.training) rules.push('Practice blades. Sigtrygg will tell you what you are doing wrong.');
      var foes = F.queue.length > 1 ? ' <small>and ' + (F.queue.length - 1) + ' more</small>' : '';
      var html = '<div class="kicker">' + esc(retry ? 'Again' : (cfg.mode === 'holmgang' ? 'Holmgang' : cfg.mode === 'gauntlet' ? 'Gauntlet' : F.training ? 'Training' : 'Fight')) + '</div>' +
        '<h2>' + esc(cfg.title ? interp(cfg.title) : F.P.name + ' vs ' + E.name) + '</h2>' +
        '<div class="cb-vs"><div class="cb-portrait">' + portraitSVG(F.P.portrait, 'neutral') + '</div><div class="cb-vs-word">vs</div>' +
        '<div class="cb-portrait' + (E.def.tint ? ' cb-tint-' + E.def.tint : '') + '">' + portraitSVG(E.portrait, 'angry') + '</div></div>' +
        '<div class="cb-vs-names"><span>' + esc(F.P.name) + '<small>' + esc(F.W.name) + '</small></span><span>' + esc(E.name) + foes + '<small>' + esc(E.title || '') + '</small></span></div>' +
        (rules.length ? '<ul class="cb-rules">' + rules.map(function (r) { return '<li>' + esc(r) + '</li>'; }).join('') + '</ul>' : '') +
        '<div class="cb-btns"><button type="button" class="cb-btn primary" data-go>Fight! <small class="cb-key" style="opacity:.7">(Enter)</small></button></div>';
      var box = self.openModal('intro', html);
      var btn = box.querySelector('[data-go]');
      var go = function () { self.closeModal(); res(); };
      btn.addEventListener('click', go);
      self.modalAccept = go;
      try { btn.focus({ preventScroll: true }); } catch (e) { /* ignore */ }
    });
  };

  View.prototype.helpHTML = function () {
    var F = this.F, W = F.W, holm = this.cfg.mode === 'holmgang';
    var row = function (ic, name, ans) { return '<tr><td>' + icon(ic) + esc(name) + '</td><td>' + esc(ans) + '</td></tr>'; };
    var keys = MAIN_ACTIONS.concat(ABILITY_ACTIONS).filter(function (id) { return id !== 'yield' || this.cfg.allowYield; }, this)
      .map(function (id) { return '<span><kbd>' + ACTIONS[id].key.toUpperCase() + '</kbd>' + esc(ACTIONS[id].label) + '</span>'; }).join('');
    return '<div class="kicker">How to fight</div><h2>Read him. Answer him.</h2>' +
      '<p>Fights are a series of <b>exchanges</b>. Each exchange your foe shows what he is about to do: a line describing his body, and an icon. You answer with <b>one action</b>, and both happen at once.</p>' +
      '<h3>What he shows, and good answers</h3><table class="cb-table">' +
      row('high', 'High strike', 'Block \u25B2, Parry, or Dodge.') +
      row('low', 'Low strike', 'Block \u25BC or Parry. A dodge only half-escapes a low sweep.') +
      row('heavy', 'Heavy blow', 'Dodge or Shield Bash to leave him wide open. A perfect Parry also works. Blocking it high holds, but costs a lot.') +
      row('bash', 'Shield rush', 'Dodge. A shield beats a block and a parry.') +
      row('charge', 'Charge', 'Dodge! Nothing blocks a charge.') +
      row('guard_high', 'Guarding high', 'Light \u25BC under it, or Heavy / Bash / Kick to break it.') +
      row('guard_low', 'Guarding low', 'Light \u25B2 over it, or Heavy / Bash / Kick.') +
      row('parry', 'Waiting to counter', 'Do not swing light into it. Heavy, Bash or Kick break it.') +
      row('recover', 'Off-balance', 'An opening: hit him hard. A Heavy lands for much more.') +
      '</table>' +
      '<p style="margin-top:8px">Attacking while he attacks is a <b>trade</b>: both blows land. Heavy attacks are slow; he will hit you first if he is swinging.</p>' +
      '<h3>Liars and tells</h3><p>Some fighters <b>feint</b>: the body says one thing and the blow does another. Most liars have a <b>tell</b> (a grin, a glance at the crowd, a foot too light) that only shows when they lie. Learn each man\u2019s tells.</p>' +
      '<h3>Parry</h3><p>Choose Parry and a ring closes on a target. Tap (or press Space) when they meet. <b>Perfect</b> leaves him staggered and gives you breath; <b>good</b> turns the blow; late or early, it lands. Your ' + esc(W.name.toLowerCase()) + ' ' + (W.parry > 1 ? 'gives a wider window.' : W.parry < 1 ? 'gives a narrower window.' : 'gives an ordinary window.') + '</p>' +
      '<h3>Stamina, shields and wounds</h3><p>Attacks, dodges, bashes and blocks cost <b>stamina</b>. At zero you are <b>Winded</b> and cannot block, parry or dodge for an exchange; Catch Breath to recover. Blocks chip your <b>shield</b> until it shatters. Hard blows can make you <b>bleed</b> each exchange until you Bandage, or crack ribs and break your shield arm.</p>' +
      '<h3>Valour</h3><p>Landing blows, parrying and breaking shields build Valour. <b>Wolf\u2019s Howl</b> (25): +20% damage for 3 exchanges, and weak foes may flinch. <b>Hold Fast</b> (25): blocks cost no stamina for 3 exchanges. <b>Berserk Strike</b> (100): one huge, unstoppable blow. Abilities 1 and 2 do not use up your turn.</p>' +
      '<h3>Your weapon: ' + esc(W.name) + '</h3><p>' + esc(W.perk) + '</p>' +
      (holm ? '<h3>Holmgang law</h3><p>The duel is fought on a cloak pegged to the ground. Bashes, kicks and heavy blows <b>push</b> a man toward his edge. <b>One foot off</b> is a retreat and shames you (Kin \u22125); with no room behind you, you cannot dodge. <b>Both feet off</b> is flight, and the duel is lost. Drive him off his edge and it is yours.' + (this.cfg.firstBlood ? ' This duel ends at <b>first blood</b>: the first heavy wound decides it.' : '') + (F.shieldsTotal > 1 ? ' Each man has ' + F.shieldsTotal + ' shields; when one breaks his second hands him the next.' : '') + '</p>' : '') +
      '<h3>Keys</h3><div class="cb-keys">' + keys + '<span><kbd>H</kbd>This help</span></div>' +
      '<div class="cb-rune">\u16A0 \u16A2 \u16A6 \u16A8 \u16B1 \u16B2</div>' +
      '<div class="cb-btns"><button type="button" class="cb-btn primary" data-go>Fight! <small class="cb-key" style="opacity:.7">(Enter)</small></button></div>';
  };

  View.prototype.showHelp = function (auto) {
    var self = this;
    if (this.modal === 'help') { if (this.modalAccept) this.modalAccept(); return Promise.resolve(); }
    var wasBusy = this.busy;
    this.setBusy(true);
    return new Promise(function (res) {
      var box = self.openModal('help', self.helpHTML());
      var btn = box.querySelector('[data-go]');
      var go = function () {
        var f = flags();
        f.combat_tutorial_seen = true;
        if (self.cfg.mode === 'holmgang') f.combat_holmgang_seen = true;
        self.closeModal();
        if (!auto) self.setBusy(wasBusy);
        res();
      };
      btn.addEventListener('click', go);
      self.modalAccept = go;
      box.scrollTop = 0;
      try { btn.focus({ preventScroll: true }); } catch (e) { /* ignore */ }
    });
  };

  View.prototype.showBreather = function (n) {
    var self = this, F = this.F;
    if (Combat.fast) return Promise.resolve();
    return new Promise(function (res) {
      var E = n.enemy;
      var line = E.def.barks && E.def.barks.intro ? pick(E.def.barks.intro) : '';
      var html = '<div class="kicker">' + esc(n.prev.name) + ' is down \u00B7 ' + n.remaining + ' to go</div>' +
        '<h2>Catch your breath</h2>' +
        '<p>' + (self.cfg.mode === 'gauntlet' ? 'You get a few heartbeats. Your lungs burn; your stamina comes back (+' + n.breath + ').' : 'No time to rest: the next is already on you (+' + n.breath + ' stamina).') +
        (F.P.bleed ? ' You are still <b>bleeding</b>.' : '') + '</p>' +
        '<div class="cb-vs"><div class="cb-portrait' + (E.def.tint ? ' cb-tint-' + E.def.tint : '') + '">' + portraitSVG(E.portrait, 'angry') + '</div></div>' +
        '<div class="cb-vs-names" style="justify-content:center;text-align:center"><span>' + esc(E.name) + '<small>' + esc(E.title || '') + '</small></span></div>' +
        (line ? '<div class="cb-quote">' + (/^\*/.test(line) ? rich(line) : '\u201C' + rich(line) + '\u201D') + '</div>' : '') +
        '<div class="cb-btns"><button type="button" class="cb-btn primary" data-go>Fight on <small class="cb-key" style="opacity:.7">(Enter)</small></button></div>';
      var box = self.openModal('breather', html);
      self.setTitle();
      self.renderAll();
      self.log('big', E.tn + ' steps forward.');
      var btn = box.querySelector('[data-go]');
      var go = function () { self.closeModal(); res(); };
      btn.addEventListener('click', go);
      self.modalAccept = go;
      try { btn.focus({ preventScroll: true }); } catch (e) { /* ignore */ }
    });
  };

  View.prototype.finish = function () {
    var self = this, F = this.F, cfg = this.cfg;
    var result = F.over;
    this.setBusy(true);
    this.lastStats = F.stats;
    var retry = result === 'lose' && cfg.loseMode === 'retry';
    if (retry) this.tries++;
    var title, sub;
    if (result === 'win') {
      title = F.overReason === 'firstblood' ? 'First blood' : F.overReason === 'ring' ? 'He has fled the cloak' : F.overReason === 'fled' ? 'They break and run' : F.training ? 'Well fought' : 'Victory';
      sub = F.training ? '\u201CEnough! Enough. You\u2019ll do, boy.\u201D' : F.queue.length > 1 ? 'The last of them is down. You are still standing.' : F.E.tn + ' is beaten.';
    } else if (result === 'yield') {
      title = 'You yield'; sub = 'You lower your weapon. It is over.';
    } else {
      title = F.overReason === 'ring' ? 'Off the cloak' : F.overReason === 'firstblood' ? 'First blood to ' + F.E.tn : F.training ? 'Dead, twice over' : 'Defeat';
      sub = F.overReason === 'ring' ? 'Both feet off the cloak. By holmgang law, you fled.' : F.overReason === 'firstblood' ? 'The wound is deep. The duel is judged against you.' : F.training ? 'Sigtrygg offers you a hand up.' : 'Your legs go out from under you.';
    }
    var tips = [];
    if (result === 'lose') {
      if (F.stats.fooled >= 2) tips.push('You were fooled by ' + F.stats.fooled + ' feints. Look for this fighter\u2019s tell: it only appears when he lies.');
      if (F.overReason === 'ring') tips.push('Kick or Shield Bash to win back ground, and Dodge rush attacks instead of blocking them.');
      if (F.E.def.overcommit) tips.push(F.E.tn + ' gets reckless when his blows keep failing. Block and parry until he loses his temper, then Dodge the wild blow and punish him.');
      if (F.E.id === 'boar') tips.push('Never block the boar\u2019s charge: Dodge it, then hit its open flank with a Heavy.');
      if (F.E.id === 'berserker') tips.push('A berserker does not stagger. Dodge his charges and heavy blows; only then is he open.');
      if (!tips.length) tips.push('Answer what he shows; hit hard when he is off-balance; keep some stamina in reserve.');
    }
    var st = F.stats;
    var stats = '<div class="cb-stats"><div class="cb-stat"><b>' + st.exchanges + '</b><span>Exchanges</span></div>' +
      '<div class="cb-stat"><b>' + st.dealt + '</b><span>Damage dealt</span></div>' +
      '<div class="cb-stat"><b>' + st.taken + '</b><span>Damage taken</span></div>' +
      '<div class="cb-stat"><b>' + st.perfect + '</b><span>Perfect parries</span></div>' +
      '<div class="cb-stat"><b>' + st.read + '/' + (st.read + st.fooled) + '</b><span>Feints read</span></div></div>';
    var btns = '';
    if (retry) {
      btns += '<button type="button" class="cb-btn primary" data-act="retry">Try again <small class="cb-key" style="opacity:.7">(Enter)</small></button>';
      if (this.tries >= 2) btns += '<button type="button" class="cb-btn" data-act="easier">Try again, eased</button>';
    } else {
      btns += '<button type="button" class="cb-btn primary" data-act="continue">Continue <small class="cb-key" style="opacity:.7">(Enter)</small></button>';
    }
    var html = '<div class="kicker">' + esc(result === 'win' ? 'The fight is won' : result === 'yield' ? 'Yielded' : retry ? 'Defeated \u00B7 attempt ' + this.tries : 'The fight is lost') + '</div>' +
      '<h2>' + esc(capSent(title)) + '</h2><p>' + rich(capSent(sub)) + '</p>' + stats +
      (tips.length ? '<h3>For next time</h3>' + tips.map(function (t) { return '<p>' + esc(capSent(t)) + '</p>'; }).join('') : '') +
      (retry && this.tries >= 2 ? '<p style="font-size:13px;opacity:.8">\u201CEased\u201D softens enemy blows and widens parry timing for this fight.</p>' : '') +
      '<div class="cb-btns">' + btns + '</div>';
    this.later(function () {
      var box = self.openModal('result', html, 'cb-result-' + (result === 'win' ? 'win' : 'lose'));
      sfx(result === 'win' ? 'victory' : 'defeat');
      var bRetry = box.querySelector('[data-act="retry"]');
      var bEasy = box.querySelector('[data-act="easier"]');
      var bCont = box.querySelector('[data-act="continue"]');
      var doRetry = function (ease) {
        if (ease) self.assist = Math.min(3, self.assist + 1);
        self.closeModal();
        self.newFight(false);
      };
      if (bRetry) bRetry.addEventListener('click', function () { doRetry(false); });
      if (bEasy) bEasy.addEventListener('click', function () { doRetry(true); });
      if (bCont) bCont.addEventListener('click', function () { self.close(result); });
      self.modalAccept = bRetry ? function () { doRetry(false); } : function () { self.close(result); };
      var f = bRetry || bCont;
      try { f.focus({ preventScroll: true }); } catch (e) { /* ignore */ }
    }, this.speed(900));
  };

  View.prototype.close = function (result) {
    if (this.closed) return;
    this.closed = true;
    var F = this.F;
    window.removeEventListener('keydown', this.onKey, true);
    window.removeEventListener('resize', this.onResize);
    this.timers.forEach(clearTimeout);
    this.timers = [];
    try { if (this.art && this.art.destroy) this.art.destroy(); } catch (e) { /* ignore */ }
    if (Game.UI && typeof Game.UI.closeOverlay === 'function' && this.ov.parentNode) Game.UI.closeOverlay(this.ov);
    else if (this.ov.parentNode) this.ov.parentNode.removeChild(this.ov);
    var hp;
    if (F.training) hp = this.stateHp;
    else if (result === 'win') hp = Math.max(1, F.P.hp);
    else hp = Math.max(F.P.hp, Math.round(F.P.maxHp * 0.25));
    hp = clamp(Math.round(hp), 1, F.P.maxHp);
    var out = { result: result, hp: hp };
    Combat.lastResult = { result: result, hp: hp, stats: F.stats, tries: this.tries, reason: F.overReason };
    if (Combat.active === this) Combat.active = null;
    this.done(out);
  };

  /* ------------------------------------------------------------------ keyboard */
  var KEYMAP = {};
  Object.keys(ACTIONS).forEach(function (id) { KEYMAP[ACTIONS[id].key] = id; });

  View.prototype.key = function (e) {
    if (this.closed) return;
    var k = (e.key || '').toLowerCase();
    var tag = e.target && e.target.tagName;
    if (tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT') return;
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    // Parry timing
    if (this.parryTap && (k === ' ' || k === 'enter' || k === 'r' || k === 'spacebar')) {
      e.preventDefault(); e.stopPropagation();
      if (!e.repeat) this.parryTap();
      return;
    }
    if (this.modal) {
      if (k === 'enter' || k === ' ' || (k === 'escape' && (this.modal === 'help' || this.modal === 'intro'))) {
        if (tag === 'BUTTON' && (k === 'enter' || k === ' ') && e.target !== this.modalEl.querySelector('[data-go],[data-act]')) return; // let the focused button click itself
        e.preventDefault(); e.stopPropagation();
        if (!e.repeat && this.modalAccept) this.modalAccept();
      } else if ((k === 'h' || k === '?') && this.modal === 'help') {
        e.preventDefault(); this.modalAccept();
      }
      e.stopPropagation();
      return;
    }
    if (k === 'h' || k === '?' || k === 'escape') {
      e.preventDefault(); e.stopPropagation();
      this.showHelp();
      return;
    }
    var id = KEYMAP[k];
    if (id && this.btns[id]) {
      e.preventDefault(); e.stopPropagation();
      if (e.repeat) return;
      this.onAction(id);
    }
  };

  /* ======================================================================== API */
  var Combat = {
    ENEMIES: ENEMIES,
    WEAPONS: WEAPONS,
    ALLIES: ALLIES,
    ACTIONS: ACTIONS,
    active: null,
    lastResult: null,
    fast: false,          // tests: shorten all animation delays
    skipIntro: false,     // tests: skip intro/help panels
    parryOverride: null,  // tests: 'perfect'|'good'|'miss' resolves parries without the ring

    start: function (config) {
      var cfg = normalizeConfig(config);
      var auto = Game.Debug && Game.Debug.autoResolve;
      if (auto) {
        var valid = validResults(cfg);
        var r = valid.indexOf(auto) >= 0 ? auto : valid[0];
        var hp = Game.state && typeof Game.state.hp === 'number' ? Game.state.hp : 100;
        Combat.lastResult = { result: r, hp: hp, auto: true };
        return Promise.resolve({ result: r, hp: hp });
      }
      if (Combat.active) {
        try { Combat.active.close('lose'); } catch (e) { /* ignore */ }
      }
      return new Promise(function (res) {
        try {
          Combat.active = new View(cfg, res);
        } catch (e) {
          if (Game.Debug && Game.Debug.errors) Game.Debug.errors.push('Combat.start: ' + (e && e.message));
          if (typeof console !== 'undefined') console.error(e);
          res({ result: validResults(cfg)[0], hp: Game.state && Game.state.hp });
        }
      });
    },

    /* Test hooks (no UI): a pure rules engine. */
    _engine: {
      createFight: createFight, prepare: prepare, resolve: resolve, useAbility: useAbility,
      availability: availability, outcome: outcome, simulate: simulate, ANSWERS: ANSWERS, INTENTS: INTENTS
    }
  };

  Game.Combat = Combat;
})();
