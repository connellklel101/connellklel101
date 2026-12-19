/* The Wolf of Two Bloods — Game.Stealth
 *
 * A turn-based, top-down stealth board. Every move (or wait) is one turn; after you act,
 * every guard takes one step along a fixed, repeating patrol. Guards see in a cone in
 * front of them, light and shadow change how far that cone reaches, and every step you
 * take makes a little ring of noise (mail rings louder than wool, running louder than
 * sneaking). Hiding spots (hay, barrels, woodpiles, gorse, fallen stones) make you
 * invisible.
 *
 *   Game.Stealth.start(config) -> Promise<{ result: 'success'|'partial'|'caught', linesHeard }>
 *
 * Config (ENGINE.md section 10):
 *   { mission: 'pro_yard'|'ch3_free_cenwulf'|'ch4_bathhouse'|'sq_haldwick_cliffs',
 *     title, bg, lines: [{ who, text, lang }], armour: 'mail'|'wool' }
 *
 * The file has three parts:
 *   1. DATA    the four hand-built mission maps, guards, patrols, lines and scripted beats
 *   2. ENGINE  a pure rules engine (no DOM): Game.Stealth._engine can run whole missions
 *              headless, which the tests use to prove every map is solvable
 *   3. VIEW    the overlay: canvas board, lighting, vision cones, noise rings, D-pad,
 *              transcript panel, how-to-play panel, briefing, scripted endings, results
 *
 * Optional modules used when present: Game.UI (overlay), Game.Art (background, portraits),
 * Game.Audio (sfx), Game.Characters (speaker names), Game.Debug (autoResolve).
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;

  /* ======================================================================== helpers */
  function own(o, k) { return Object.prototype.hasOwnProperty.call(o, k); }
  function clamp(v, lo, hi) { return v < lo ? lo : v > hi ? hi : v; }
  function esc(s) {
    return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
      return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
    });
  }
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
    return String(text == null ? '' : text);
  }
  function playerName() { return (Game.state && Game.state.playerName) || 'Ulfr'; }
  function isTouch() {
    try { if (Game.util && Game.util.isTouch) return !!Game.util.isTouch(); } catch (e) { /* ignore */ }
    return ('ontouchstart' in window) || (navigator.maxTouchPoints > 0);
  }
  function charInfo(who, nameOverride) {
    var C = Game.Characters || {};
    if (who === 'player') return { name: playerName(), color: '#e0a35a' };
    if (who === 'narrator' || !who) return { name: '', color: '#bfb39a' };
    var c = C[who];
    return { name: nameOverride || (c && c.name) || String(who).replace(/_/g, ' '), color: (c && c.color) || '#e8dcc0' };
  }
  function portraitSvg(id, mood) {
    try { if (Game.Art && typeof Game.Art.portrait === 'function') return Game.Art.portrait(id, mood) || ''; } catch (e) { /* ignore */ }
    return '';
  }
  // Small deterministic hash for per-tile texture variety.
  function hash2(x, y, s) {
    var h = (x * 374761393 + y * 668265263 + (s || 0) * 2246822519) >>> 0;
    h = Math.imul(h ^ (h >>> 13), 1274126177) >>> 0;
    return ((h ^ (h >>> 16)) >>> 0) / 4294967296;
  }

  /* ======================================================================== 1. DATA */

  var DIRS = {
    up: { dx: 0, dy: -1, f: 'N' }, down: { dx: 0, dy: 1, f: 'S' },
    left: { dx: -1, dy: 0, f: 'W' }, right: { dx: 1, dy: 0, f: 'E' }
  };
  var FACE = { N: [0, -1], S: [0, 1], E: [1, 0], W: [-1, 0] };
  var LEFT_OF = { N: 'W', W: 'S', S: 'E', E: 'N' };
  var RIGHT_OF = { N: 'E', E: 'S', S: 'W', W: 'N' };
  var BACK_OF = { N: 'S', S: 'N', E: 'W', W: 'E' };
  function faceFromDelta(dx, dy) {
    if (dx > 0) return 'E';
    if (dx < 0) return 'W';
    if (dy > 0) return 'S';
    return 'N';
  }

  /* Tile legend shared by every map. Maps may override art with `legend`. */
  var BASE_LEGEND = {
    '#': { t: 'wall', solid: true, opaque: true, sound: false },
    'B': { t: 'roof', solid: true, opaque: true, sound: false },
    'T': { t: 'tree', solid: true, opaque: true },
    'r': { t: 'rock', solid: true, opaque: false },
    '~': { t: 'water', solid: true, opaque: false },
    '=': { t: 'fence', solid: true, opaque: false },
    'Y': { t: 'well', solid: true, opaque: false },
    '.': { t: 'floor' },
    ',': { t: 'floor', shadow: true },
    'h': { t: 'hide', art: 'hay', hide: true, shadow: true },
    'b': { t: 'hide', art: 'barrels', hide: true, shadow: true },
    'w': { t: 'hide', art: 'woodpile', hide: true, shadow: true },
    'u': { t: 'hide', art: 'bush', hide: true, shadow: true },
    'c': { t: 'hide', art: 'cart', hide: true, shadow: true },
    'k': { t: 'hide', art: 'column', hide: true, shadow: true },
    'n': { t: 'hide', art: 'nets', hide: true, shadow: true },
    'D': { t: 'gate', art: 'pen_gate', solid: true, opaque: false, gate: 'pen' },
    'O': { t: 'gate', art: 'postern', solid: true, opaque: true, sound: false },
    'G': { t: 'gate', art: 'main_gate', solid: true, opaque: true, sound: false },
    'X': { t: 'exit', exit: true, shadow: true },
    'L': { t: 'floor', listen: true },
    'l': { t: 'floor', listen: true, shadow: true },
    'q': { t: 'pool', solid: true, opaque: false },
    'F': { t: 'brazier', solid: true, opaque: false }
  };

  var ARMOUR_NOISE = {
    wool: { sneak: 1, run: 3, label: 'Wool' },
    mail: { sneak: 2, run: 4, label: 'Mail' },
    child: { sneak: 1, run: 2, label: 'Bare feet' }
  };

  /* ------------------------------------------------------------------ the missions
   * Coordinates are [x, y] with 0,0 at the top-left. Every map is 16 x 10.
   * Patrol routes are lists of waypoints (walked one tile per turn along the shortest
   * path), { wait: n } (stand still n turns), { face: 'N'|'E'|'S'|'W' } (turn, one turn).
   * The route loops back to its first waypoint.
   */
  var MISSIONS = {

    /* ---------------------------------------------------------------- Prologue */
    pro_yard: {
      title: 'The Yard at Night',
      place: 'Haldwick, Northumbria \u00B7 867',
      bg: 'haldwick_yard_night',
      hero: 'aldric',
      armour: 'child',
      canFail: false,
      ground: 'earth',
      wallArt: 'palisade',
      briefing: [
        'The feast is still roaring in the hall. Hwita, your father\u2019s white hound, bolted when the harpers struck up, and nobody else has noticed she is gone.',
        'Slip across the night yard and find her before the men at the gate decide a boy of eight should be in bed. Keep to the dark. Hide in the hay and behind the barrels when anyone looks your way.'
      ],
      objective: 'Find Hwita. Her paw prints lead toward the postern gate.',
      grid: [
        '################',
        '#BBBBBB,,,BBBBB#',
        '#BBBBBB,b,BBBBB#',
        '#b,.....,,,,,,,#',
        '#,,...h...BB,,,#',
        '#BB...Y...BB,w,O',
        '#BB.......BB,,,#',
        '#,,....h.....,,#',
        '#,,,,..........#',
        '#######GG#######'
      ],
      start: [1, 3],
      startFace: 'E',
      torches: [
        { x: 4, y: 2, r: 2 },
        { x: 7, y: 9, r: 2 }, { x: 8, y: 9, r: 2 }
      ],
      goal: { x: 13, y: 5, kind: 'hwita' },
      goalHint: 'Hwita',
      guards: [
        { id: 'oswy', name: 'Oswy', kind: 'reveller', who: 'saxon_villager', range: 3,
          route: [[2, 3], [8, 3], { wait: 1 }, { face: 'S' }, { wait: 1 }, [2, 3], { face: 'S' }, { wait: 1 }] },
        { id: 'eadgar', name: 'Eadgar', kind: 'reveller', who: 'saxon_villager', range: 3,
          route: [[7, 5], { face: 'E' }, { wait: 2 }, { face: 'S' }, { wait: 2 }, { face: 'N' }, { wait: 2 }] },
        { id: 'wigmund', name: 'Wigmund', kind: 'saxon_guard', who: 'saxon_warrior', range: 4,
          route: [[12, 3], [14, 3], { face: 'S' }, [14, 8], [12, 8], { face: 'N' }, [12, 3]] },
        { id: 'brand', name: 'Brand', kind: 'saxon_guard', who: 'saxon_warrior', range: 3,
          route: [[6, 8], { face: 'N' }, { wait: 2 }, [9, 8], { face: 'N' }, { wait: 2 }] }
      ],
      lines: {
        oswy: {
          sus: ['Eh? Who\u2019s that, scuttling about?', 'Hedgehog. Must be. Big hedgehog.'],
          scold: [
            'Ho! Is that a hedgehog, or the ealdorman\u2019s pup? Shoo, shoo! Back to your hidey-hole before your mother finds you.',
            'You again? I\u2019ve had six cups and even I can see you, lad. Back you go.'
          ]
        },
        wigmund: {
          sus: ['Something by the wall...', 'Who\u2019s there? Show yourself.'],
          scold: [
            'Little lord? Out of bed at this hour? Back the way you came, and I never saw a thing.',
            'Aldric. Do you want your father to skin us both? Back. Now.'
          ]
        },
        eadgar: {
          sus: ['...and the whale said unto the fisherman... hm? Who\u2019s that?', 'Is someone there? Come and sing with me.'],
          scold: [
            '\u2026and the whale swallowed the boat \u2014 Aldric! Bed! Go on, back with you. I\u2019ll not tell your father.',
            'Caught you, little mouse. Away with you, before I make you sing the whale song.'
          ]
        },
        brand: {
          sus: ['Who\u2019s creeping by the gate?', 'Rats in the yard again.'],
          scold: [
            'Who\u2019s that creeping? Oh, it\u2019s you. Get back, lad. The gate\u2019s no place for pups tonight.',
            'Back to the shadows, little lord, and pray your father\u2019s too drunk to count heads.'
          ]
        }
      },
      triggers: [
        { rect: [1, 3, 1, 1], once: true, think: 'Hwita always hides when the hall gets loud. She\u2019ll be somewhere dark, shaking like a leaf.' },
        { rect: [2, 3, 6, 2], once: true, think: 'Father\u2019s laughing in there. If he sees me out of bed, it\u2019s the stable and the muck-fork for a month.' },
        { rect: [5, 4, 3, 3], once: true, think: 'Eadgar\u2019s singing the whale song again. He only knows one song, and he only knows half of it.' },
        { rect: [8, 5, 3, 3], once: true, think: 'Paw prints in the mud. Small ones, running. She went toward the postern.' },
        { rect: [12, 3, 3, 4], once: true, think: 'The postern\u2019s up ahead. Nobody uses it at night. Nobody should.' }
      ]
    },

    /* ---------------------------------------------------------------- Chapter 3 */
    ch3_free_cenwulf: {
      title: 'The Old Man in Chains',
      place: 'Sigtrygg\u2019s steading, near Jorvik \u00B7 spring 883',
      bg: 'slave_pen_night',
      hero: 'ulfr',
      canFail: true,
      ground: 'earth',
      wallArt: 'palisade',
      briefing: [
        'Sigtrygg\u2019s watchmen pace the steading. They are your foster-father\u2019s men, and they know your face: if they see you at the thrall pen tonight, there will be no explaining it away.',
        'Take the pen key from its peg by the watch-fire, work the lock, and lead Cenwulf out to the treeline. He is old and slow and his collar clinks: he follows one step behind you, and he can be seen too.'
      ],
      objective: 'Take the pen key from the peg by the watch-fire.',
      grid: [
        'TTTTTT##########',
        'T,,u,,#BBBBBBBB#',
        'X,,,,,#BBBBBBBB#',
        'T,,,.........,.#',
        'X,u....====,,..#',
        'T,,....=,,=..b.#',
        'T,,.h..=,,D....#',
        'X,,....====....#',
        'TT,,u,,........#',
        'TTTTTTTT########'
      ],
      legend: { 'X': { t: 'exit', exit: true, shadow: true, art: 'treeline' } },
      start: [14, 3],
      startFace: 'S',
      torches: [{ x: 15, y: 7, r: 2, kind: 'fire' }, { x: 9, y: 2, r: 1 }],
      items: [{ id: 'key', x: 14, y: 7, label: 'Pen key' }],
      pen: { gate: [10, 6], inside: [9, 6], unlockTurns: 2 },
      exitNeedsCompanion: true,
      guards: [
        { id: 'orm', name: 'Orm', kind: 'dane_watch', who: 'dane_warrior', range: 3, lang: 'norse',
          route: [[12, 3], [12, 8], { face: 'E' }, { wait: 2 }, { face: 'N' }] },
        { id: 'geir', name: 'Geir', kind: 'dane_watch', who: 'dane_warrior', range: 3, lang: 'norse',
          route: [[6, 3], [11, 3], [11, 8], [6, 8]] },
        { id: 'thrand', name: 'Thrand', kind: 'dane_watch', who: 'dane_warrior', range: 4, lang: 'norse',
          route: [[3, 3], { face: 'W' }, { wait: 1 }, [3, 8], { face: 'W' }, { wait: 1 }] }
      ],
      lines: {
        geir: { sus: ['Hm. Something by the pen.', 'Who walks there? Speak up.'], alert: ['HOI! Someone at the thralls! Wake the hall!'] },
        orm: { sus: ['Thrand? Is that you, stumbling about?', 'Fox. Must be a fox.'], alert: ['Ulfr?! What are you doing with that old Saxon?'] },
        thrand: { sus: ['Who\u2019s out there in the dark?', 'Odin\u2019s eye, I heard something.'], alert: ['Thieves at the pen! To me, to me!'] }
      },
      companion: { id: 'cenwulf', name: 'Cenwulf', who: 'cenwulf_old' },
      steps: {
        key: 'Unlock the pen gate (walk into it).',
        unlocked: 'Lead Cenwulf to the treeline on the west side.'
      },
      triggers: [
        { rect: [13, 7, 2, 2], once: true, think: 'The watch-fire spits. The key ring hangs right in its light. Wait until Geir\u2019s back is turned.' },
        { rect: [8, 3, 4, 1], once: true, think: 'Thralls asleep in the straw. One old man sitting up, awake, watching the dark.' }
      ]
    },

    /* ---------------------------------------------------------------- Chapter 4 */
    ch4_bathhouse: {
      title: 'The Boar\u2019s Head',
      place: 'Jorvik, behind the Great Army\u2019s camp \u00B7 883',
      bg: 'jorvik_night_ruins',
      hero: 'ulfr',
      canFail: true,
      listening: true,
      ground: 'stone',
      wallArt: 'ruin',
      briefing: [
        'Hrolf slipped out of the camp after dark and walked into the old Roman ruins as if he had an appointment. A man in a Saxon hood was waiting for him in the broken bathhouse.',
        'Get close to the cracked wall on the bathhouse\u2019s south side and listen. Every turn you stand in the listening ground, you catch a little more of what they say. Hrolf\u2019s men are walking the ruins. Step away when they come, and come back.'
      ],
      objective: 'Reach the cracked wall of the bathhouse and listen.',
      grid: [
        '################',
        '#,,,,,k,,,,,,u,#',
        '#,,#########,,,#',
        '#,,#.......q#,,#',
        '#k,#.......q#,,#',
        '#,,###VV#####,k#',
        '#,,,,lLLl,,,,,,#',
        '#,u,,,,,,,,,,,,#',
        '#,,,,,,k,,,,c,,#',
        '################'
      ],
      legend: { 'V': { t: 'wall', solid: true, opaque: true, sound: true, art: 'cracked' } },
      start: [12, 8],
      startFace: 'N',
      torches: [{ x: 6, y: 3, r: 1, kind: 'lantern', inside: true }, { x: 13, y: 2, r: 1 }],
      talkers: [
        { id: 'hrolf', x: 5, y: 4, f: 'E', kind: 'hrolf' },
        { id: 'hooded', x: 8, y: 4, f: 'W', kind: 'hooded' }
      ],
      guards: [
        { id: 'kolbein', name: 'Kolbein', kind: 'hrolf_man', who: 'dane_warrior', range: 4, lang: 'norse',
          route: [[1, 1], [1, 6], [4, 6], { face: 'E' }, { wait: 2 }, [1, 6], [1, 1], { face: 'E' }, { wait: 2 }] },
        { id: 'grim', name: 'Grim', kind: 'hrolf_man', who: 'dane_warrior', range: 4, lang: 'norse',
          route: [[14, 1], [14, 6], [9, 6], { face: 'W' }, { wait: 2 }] }
      ],
      lines: {
        kolbein: { sus: ['Rats in the ruins. Or worse.', 'Who\u2019s skulking there?'], alert: ['A spy! HROLF! Someone\u2019s listening!'] },
        grim: { sus: ['Did a stone just fall?', 'Hm. Show yourself.'], alert: ['There! By the wall! Take him!'] }
      },
      triggers: [
        { rect: [4, 6, 4, 1], once: true, think: 'Voices through the cracked plaster. Hrolf\u2019s, rough in English. And another. A Saxon. Educated.' }
      ],
      defaultLines: [
        { who: 'hooded_man', text: 'You\u2019re late.', lang: 'english' },
        { who: 'hrolf', text: 'You\u2019re paying. I\u2019m never late for the man paying.', lang: 'english' },
        { who: 'narrator', text: 'A heavy purse changes hands. Coins clink.' },
        { who: 'hooded_man', text: 'Keep your raiders away from my lands this summer. Take Wessex if you can. I\u2019ll send word of the king\u2019s movements when I have them.', lang: 'english' },
        { who: 'hrolf', text: 'And the other thing?', lang: 'english' },
        { who: 'hooded_man', text: 'The boy. Sigtrygg\u2019s pet. Does he remember?', lang: 'english' },
        { who: 'hrolf', text: 'He was eight. He remembers nothing.', lang: 'english' },
        { who: 'hooded_man', text: 'He was at Haldwick, Hrolf. If he ever remembers, you and I both hang.', lang: 'english' },
        { who: 'hooded_man', text: 'Finish what we began.', lang: 'english' }
      ]
    },

    /* ---------------------------------------------------------------- Side quest */
    sq_haldwick_cliffs: {
      title: 'Haldwick\u2019s Shadow',
      place: 'The cliffs above Haldwick \u00B7 883',
      bg: 'haldwick_cliffs',
      hero: 'ulfr',
      canFail: true,
      wind: true,
      ground: 'grass',
      wallArt: 'stone',
      briefing: [
        'Osric keeps more men on the cliff path than any fishing hamlet needs. They carry lanterns, so you will see them coming, and they will see anything their lanterns touch.',
        'Climb from the fishermen\u2019s landing to the cliff edge above Haldwick. The sea wind comes in gusts: while it roars, it swallows the sound of your steps. Watch the wind, and run when it howls.'
      ],
      objective: 'Climb to the cliff edge above Haldwick.',
      grid: [
        '#XXX############',
        '#,,,,,,u,,,,,r~~',
        '#,r,,,,,,,,u,,~~',
        '#####r#######,~~',
        '#,,,,u,,,,,,,,,~',
        '#,,r,,,,,,u,,,,~',
        '#,,##########r#~',
        '#,,,,,,u,,,,,,,~',
        '#,,,u,,,,r,,,n,~',
        '################'
      ],
      legend: {
        'X': { t: 'exit', exit: true, shadow: true, art: 'cliff_edge' },
        '#': { t: 'wall', solid: true, opaque: true, sound: false, art: 'cliff' }
      },
      start: [13, 8],
      startFace: 'W',
      torches: [],
      guards: [
        { id: 'ceolred', name: 'Ceolred', kind: 'osric_man', who: 'saxon_warrior', range: 3, lantern: 1,
          route: [[12, 7], [3, 7], { face: 'S' }, { wait: 1 }, [12, 7], { face: 'S' }, { wait: 1 }] },
        { id: 'wulfhere', name: 'Wulfhere', kind: 'osric_man', who: 'saxon_warrior', range: 3, lantern: 1,
          route: [[2, 5], [13, 5], { face: 'N' }, { wait: 1 }, [2, 4], { face: 'S' }, { wait: 1 }] },
        { id: 'tidfrith', name: 'Tidfrith', kind: 'osric_man', who: 'saxon_warrior', range: 3, lantern: 1,
          route: [[4, 1], { face: 'N' }, { wait: 1 }, [11, 1], { face: 'S' }, { wait: 2 }] }
      ],
      lines: {
        wulfhere: { sus: ['Something in the gorse... a fox?', 'Did you hear that, over the wind?'], alert: ['Halt! You there! A Dane on the cliffs!'] },
        ceolred: { sus: ['Who\u2019s down there?', 'Ceolred here. Who goes?'], alert: ['Sound the horn! Danes on the path!'] },
        tidfrith: { sus: ['Hm. Gulls, probably.', 'Wind\u2019s playing tricks.'], alert: ['There! On the rocks! Spear him!'] }
      },
      triggers: [
        { rect: [12, 7, 3, 2], once: true, think: 'Fishermen\u2019s nets, stinking of herring. Haldwick\u2019s fishermen. My father\u2019s fishermen, once.' },
        { rect: [1, 4, 4, 3], once: true, think: 'The wind off the sea. I remember this wind. It used to rattle the shutters of my room.' }
      ],
      endThink: 'There. The hall. The postern. The yard where a boy went looking for his dog. Fifteen years, and the walls have not changed at all.'
    }
  };

  /* Wind pattern (sq_haldwick_cliffs): turn % 6 -> 0 calm, 1 rising, 2 GUST. */
  var WIND_CYCLE = [0, 0, 1, 2, 2, 1];
  var GUST_MASK = 3;

  /* ======================================================================== 2. ENGINE */

  function buildMap(def) {
    var legend = {};
    var k;
    for (k in BASE_LEGEND) if (own(BASE_LEGEND, k)) legend[k] = BASE_LEGEND[k];
    if (def.legend) for (k in def.legend) if (own(def.legend, k)) legend[k] = def.legend[k];
    var h = def.grid.length, w = def.grid[0].length;
    var tiles = [];
    for (var y = 0; y < h; y++) {
      var row = [];
      var line = def.grid[y];
      if (line.length !== w) throw new Error('Stealth map row ' + y + ' has width ' + line.length + ', expected ' + w);
      for (var x = 0; x < w; x++) {
        var ch = line.charAt(x);
        var L = legend[ch];
        if (!L) throw new Error('Stealth map: unknown tile "' + ch + '" at ' + x + ',' + y);
        var t = { ch: ch, t: L.t, art: L.art || null, solid: !!L.solid, opaque: !!L.opaque,
          shadow: !!L.shadow, hide: !!L.hide, exit: !!L.exit, listen: !!L.listen, gate: L.gate || null,
          sound: L.sound !== false };
        row.push(t);
      }
      tiles.push(row);
    }
    return { w: w, h: h, tiles: tiles };
  }

  function copyMap(M) {
    return { w: M.w, h: M.h, tiles: M.tiles.map(function (row) {
      return row.map(function (t) { var c = {}; for (var k in t) if (own(t, k)) c[k] = t[k]; return c; });
    }) };
  }

  function inB(M, x, y) { return x >= 0 && y >= 0 && x < M.w && y < M.h; }
  function tileAt(M, x, y) { return inB(M, x, y) ? M.tiles[y][x] : null; }

  /* Bresenham line of sight between tile centres. Endpoints are not tested. */
  function los(M, x0, y0, x1, y1) {
    var dx = Math.abs(x1 - x0), dy = Math.abs(y1 - y0);
    var sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
    var err = dx - dy;
    var x = x0, y = y0;
    while (!(x === x1 && y === y1)) {
      var e2 = 2 * err;
      if (e2 > -dy) { err -= dy; x += sx; }
      if (e2 < dx) { err += dx; y += sy; }
      if (x === x1 && y === y1) break;
      var t = tileAt(M, x, y);
      if (!t || t.opaque) return false;
    }
    return true;
  }

  /* Breadth-first path. opts.avoidHide, opts.blocked(x,y). Returns array of [x,y] steps
   * (excluding the start) or null. opts.adjacentOk: stopping next to the goal is enough. */
  function bfs(M, sx, sy, gx, gy, opts) {
    opts = opts || {};
    if (sx === gx && sy === gy) return [];
    var W = M.w, H = M.h;
    var prev = new Int32Array(W * H).fill(-2);
    var q = [sy * W + sx];
    prev[sy * W + sx] = -1;
    var order = [[0, -1], [1, 0], [0, 1], [-1, 0]];
    var found = -1;
    for (var qi = 0; qi < q.length; qi++) {
      var cur = q[qi];
      var cx = cur % W, cy = (cur - cx) / W;
      if (opts.adjacentOk && Math.abs(cx - gx) + Math.abs(cy - gy) === 1) { found = cur; break; }
      for (var i = 0; i < 4; i++) {
        var nx = cx + order[i][0], ny = cy + order[i][1];
        if (!inB(M, nx, ny)) continue;
        var id = ny * W + nx;
        if (prev[id] !== -2) continue;
        var t = M.tiles[ny][nx];
        var isGoal = nx === gx && ny === gy;
        if (t.solid) continue;
        if (opts.avoidHide && t.hide) continue;
        if (opts.blocked && opts.blocked(nx, ny) && !isGoal) continue;
        prev[id] = cur;
        if (isGoal) { found = id; qi = q.length; break; }
        q.push(id);
      }
    }
    if (found < 0) return null;
    var path = [];
    var c = found;
    while (prev[c] !== -1) {
      path.push([c % W, Math.floor(c / W)]);
      c = prev[c];
    }
    path.reverse();
    return path;
  }

  /* Sound spreads through everything except solid walls, roofs and closed gates. */
  function soundDistances(M, sx, sy, r) {
    var out = {};
    if (r <= 0) return out;
    var q = [[sx, sy, 0]];
    out[sx + ',' + sy] = 0;
    for (var i = 0; i < q.length; i++) {
      var c = q[i];
      if (c[2] >= r) continue;
      var nb = [[1, 0], [-1, 0], [0, 1], [0, -1]];
      for (var j = 0; j < 4; j++) {
        var nx = c[0] + nb[j][0], ny = c[1] + nb[j][1];
        if (!inB(M, nx, ny)) continue;
        var key = nx + ',' + ny;
        if (own(out, key)) continue;
        var t = M.tiles[ny][nx];
        if (!t.sound) continue;
        out[key] = c[2] + 1;
        q.push([nx, ny, c[2] + 1]);
      }
    }
    return out;
  }

  /* Expand a guard's route spec into a looping list of { x, y, f } per turn. */
  function expandRoute(M, g) {
    var spec = g.route;
    var out = [];
    var first = spec[0];
    var x = first[0], y = first[1];
    var f = g.face || 'S';
    // Initial facing: toward the next waypoint if there is one.
    for (var s = 1; s < spec.length; s++) {
      if (Array.isArray(spec[s])) {
        var p0 = bfs(M, x, y, spec[s][0], spec[s][1], { avoidHide: true });
        if (p0 && p0.length) f = faceFromDelta(p0[0][0] - x, p0[0][1] - y);
        break;
      } else if (spec[s].face) { f = spec[s].face; break; }
    }
    out.push({ x: x, y: y, f: f });
    function walkTo(tx, ty) {
      var p = bfs(M, x, y, tx, ty, { avoidHide: true });
      if (!p) throw new Error('Guard ' + g.id + ' cannot walk to ' + tx + ',' + ty);
      for (var i = 0; i < p.length; i++) {
        f = faceFromDelta(p[i][0] - x, p[i][1] - y);
        x = p[i][0]; y = p[i][1];
        out.push({ x: x, y: y, f: f });
      }
    }
    for (var i = 1; i < spec.length; i++) {
      var it = spec[i];
      if (Array.isArray(it)) walkTo(it[0], it[1]);
      else if (it.wait) for (var n = 0; n < it.wait; n++) out.push({ x: x, y: y, f: f });
      else if (it.face) { f = it.face; out.push({ x: x, y: y, f: f }); }
    }
    var before = out.length;
    walkTo(first[0], first[1]);
    // Walking home ends on the start tile, which is also route[0]: drop that last frame
    // so the loop is seamless. (A stationary guard adds no steps, so nothing is dropped.)
    if (out.length > before) out.pop();
    if (out.length < 2) out.push({ x: out[0].x, y: out[0].y, f: out[0].f });
    return out;
  }

  /* Cone tiles for a guard at x,y facing f with range r. -> [{x,y,d}] (LOS-checked) */
  function coneTiles(M, x, y, f, r) {
    var out = [];
    var fv = FACE[f];
    var pv = [-fv[1], fv[0]];
    for (var d = 1; d <= r; d++) {
      var w = Math.floor((d + 1) / 2);
      for (var l = -w; l <= w; l++) {
        var tx = x + fv[0] * d + pv[0] * l;
        var ty = y + fv[1] * d + pv[1] * l;
        if (!inB(M, tx, ty)) continue;
        var t = M.tiles[ty][tx];
        if (t.opaque) continue;
        if (!los(M, x, y, tx, ty)) continue;
        out.push({ x: tx, y: ty, d: d });
      }
    }
    return out;
  }

  /* ------------------------------------------------------------------ simulation */
  function createSim(missionId, cfg) {
    cfg = cfg || {};
    var def = MISSIONS[missionId];
    if (!def) throw new Error('Unknown stealth mission "' + missionId + '"');
    var M = buildMap(def);
    var armour = def.armour === 'child' ? 'child' : (cfg.armour === 'mail' ? 'mail' : 'wool');
    var lines = def.listening ? (Array.isArray(cfg.lines) && cfg.lines.length ? cfg.lines : def.defaultLines) : [];
    var sim = {
      id: missionId, def: def, M: M, armour: armour, run: false, turn: 0,
      player: { x: def.start[0], y: def.start[1], f: def.startFace || 'S', px: def.start[0], py: def.start[1] },
      lastHide: { x: def.start[0], y: def.start[1] },
      guards: [], items: [], hasKey: false, unlock: 0, gateOpen: false,
      companion: null, trail: [], lines: lines, linesHeard: 0, listenProgress: 0,
      over: false, result: null, stage: 'start', triggered: {},
      stats: { suspicions: 0, caughtTimes: 0, noise: 0, turns: 0, runs: 0 },
      lastNoise: null, events: []
    };
    (def.items || []).forEach(function (it) { sim.items.push({ id: it.id, x: it.x, y: it.y, label: it.label, taken: false }); });
    def.guards.forEach(function (gd) {
      var route = expandRoute(M, gd);
      var r0 = route[0];
      sim.guards.push({
        id: gd.id, name: gd.name, kind: gd.kind, who: gd.who, lang: gd.lang || null,
        range: gd.range || 4, lantern: gd.lantern || 0,
        route: route, ri: 0, x: r0.x, y: r0.y, f: r0.f, px: r0.x, py: r0.y, pf: r0.f,
        state: 'idle', sus: null, lineIdx: 0
      });
    });
    if (def.companion) {
      var ins = def.pen.inside;
      sim.companion = { id: def.companion.id, name: def.companion.name, who: def.companion.who,
        x: ins[0], y: ins[1], px: ins[0], py: ins[1], f: 'E', following: false };
    }
    sim.objective = def.objective;
    computeLight(sim);
    return sim;
  }

  /* Light: torches (static) + guard lanterns (move with the guard). -> sim.lit[y][x] */
  function computeLight(sim) {
    var M = sim.M;
    var lit = [];
    for (var y = 0; y < M.h; y++) { lit.push(new Array(M.w).fill(0)); }
    function addLight(ox, oy, r, strength) {
      for (var yy = oy - r; yy <= oy + r; yy++) {
        for (var xx = ox - r; xx <= ox + r; xx++) {
          if (!inB(M, xx, yy)) continue;
          var t = M.tiles[yy][xx];
          if (t.opaque && !(xx === ox && yy === oy)) continue;
          if (!(xx === ox && yy === oy) && !los(M, ox, oy, xx, yy)) continue;
          var d = Math.max(Math.abs(xx - ox), Math.abs(yy - oy));
          var v = strength * (d === 0 ? 1 : d < r ? 0.9 : 0.75);
          if (v > lit[yy][xx]) lit[yy][xx] = v;
        }
      }
    }
    (sim.def.torches || []).forEach(function (tc) { addLight(tc.x, tc.y, tc.r || 2, 1); });
    sim.guards.forEach(function (g) { if (g.lantern) addLight(g.x, g.y, g.lantern, 1); });
    sim.lit = lit;
  }
  function isLit(sim, x, y) { return inB(sim.M, x, y) && sim.lit[y][x] > 0; }

  /* Light level label for a tile: 'hidden' | 'lit' | 'shadow' | 'open'. */
  function lightLevel(sim, x, y) {
    var t = tileAt(sim.M, x, y);
    if (!t) return 'open';
    if (t.hide) return 'hidden';
    if (isLit(sim, x, y)) return 'lit';
    if (t.shadow) return 'shadow';
    return 'open';
  }

  function windState(sim, turn) {
    if (!sim.def.wind) return 0;
    var t = turn === undefined ? sim.turn : turn;
    return WIND_CYCLE[((t % WIND_CYCLE.length) + WIND_CYCLE.length) % WIND_CYCLE.length];
  }

  /* How a guard perceives a target. -> null | 'see' | 'alert' */
  function perceive(sim, g, tx, ty, isCompanion) {
    var M = sim.M;
    var t = tileAt(M, tx, ty);
    if (!t || t.hide) return null;
    var cone = coneTiles(M, g.x, g.y, g.f, g.range);
    var hit = null;
    for (var i = 0; i < cone.length; i++) if (cone[i].x === tx && cone[i].y === ty) { hit = cone[i]; break; }
    if (!hit) return null;
    var lit = isLit(sim, tx, ty);
    var shadow = t.shadow || isCompanion;
    if (lit) return 'alert';
    if (hit.d <= 1) return 'alert';
    if (shadow) return hit.d <= 2 ? 'see' : null;
    return 'see';
  }

  function guardSay(sim, g, kind) {
    var L = (sim.def.lines && sim.def.lines[g.id]) || {};
    var arr = L[kind] || [];
    if (!arr.length) return '';
    var line = arr[g.lineIdx % arr.length];
    if (kind !== 'alert') g.lineIdx++;
    return line;
  }

  function becomeSuspicious(sim, g, x, y, why) {
    if (g.state === 'alert') return;
    var wasSus = g.state === 'sus';
    g.state = 'sus';
    g.sus = { tx: x, ty: y, phase: 'go', look: 0, steps: 0 };
    if (!wasSus) {
      sim.stats.suspicions++;
      sim.events.push({ type: 'sus', guard: g.id, why: why, line: guardSay(sim, g, 'sus'), x: x, y: y });
    } else {
      sim.events.push({ type: 'sus_again', guard: g.id, why: why, x: x, y: y });
    }
  }

  function raiseAlert(sim, g, who, why) {
    g.state = 'alert';
    sim.events.push({ type: 'alert', guard: g.id, who: who, why: why, line: guardSay(sim, g, 'alert') });
    sim.caughtBy = g;
  }

  /* Vision pass over all guards. Returns true if anyone raised the alarm. */
  function visionPass(sim) {
    var p = sim.player;
    var C = sim.companion && sim.companion.following ? sim.companion : null;
    for (var i = 0; i < sim.guards.length; i++) {
      var g = sim.guards[i];
      if (g.state === 'alert') continue;
      var targets = [{ x: p.x, y: p.y, comp: false, who: 'player' }];
      if (C) targets.push({ x: C.x, y: C.y, comp: true, who: 'companion' });
      for (var j = 0; j < targets.length; j++) {
        var tg = targets[j];
        var v = perceive(sim, g, tg.x, tg.y, tg.comp);
        if (v === 'alert' || (v === 'see' && g.state === 'sus')) {
          raiseAlert(sim, g, tg.who, v === 'alert' ? 'seen' : 'seen_again');
          return true;
        }
        if (v === 'see') { becomeSuspicious(sim, g, tg.x, tg.y, tg.comp ? 'saw_companion' : 'saw'); g.f = faceFromDelta(tg.x - g.x, tg.y - g.y) || g.f; break; }
        // Standing right beside a guard (not hidden) is felt even outside the cone.
        var t = tileAt(sim.M, tg.x, tg.y);
        if (!t.hide && Math.abs(tg.x - g.x) + Math.abs(tg.y - g.y) === 1 && g.state === 'idle') {
          becomeSuspicious(sim, g, tg.x, tg.y, 'felt');
          break;
        }
      }
    }
    return false;
  }

  function makeNoise(sim, x, y, r, source) {
    if (sim.def.wind && windState(sim) === 2) {
      var masked = Math.max(0, r - GUST_MASK);
      if (masked < r) sim.events.push({ type: 'gust_mask', from: r, to: masked });
      r = masked;
    }
    sim.lastNoise = { x: x, y: y, r: r, source: source };
    sim.events.push({ type: 'noise', x: x, y: y, r: r, source: source });
    if (r <= 0) return;
    sim.stats.noise += r;
    var dist = soundDistances(sim.M, x, y, r);
    sim.guards.forEach(function (g) {
      if (g.state === 'alert') return;
      var d = dist[g.x + ',' + g.y];
      if (d !== undefined && d > 0) becomeSuspicious(sim, g, x, y, 'heard');
    });
  }

  function occupiedByGuard(sim, x, y) {
    for (var i = 0; i < sim.guards.length; i++) if (sim.guards[i].x === x && sim.guards[i].y === y) return sim.guards[i];
    return null;
  }

  /* One guard takes his step for this turn. */
  function moveGuard(sim, g) {
    g.px = g.x; g.py = g.y; g.pf = g.f;
    var p = sim.player, C = sim.companion && sim.companion.following ? sim.companion : null;
    function blockedBy(x, y) {
      if (x === p.x && y === p.y) return 'player';
      if (C && x === C.x && y === C.y) return 'companion';
      return null;
    }
    function stepTo(nx, ny) {
      var who = blockedBy(nx, ny);
      if (who) {
        g.f = faceFromDelta(nx - g.x, ny - g.y);
        raiseAlert(sim, g, who, 'bumped');
        return false;
      }
      g.f = faceFromDelta(nx - g.x, ny - g.y);
      g.x = nx; g.y = ny;
      return true;
    }
    if (g.state === 'idle') {
      var nri = (g.ri + 1) % g.route.length;
      var r = g.route[nri];
      if (r.x !== g.x || r.y !== g.y) {
        if (!stepTo(r.x, r.y)) return;
      }
      g.ri = nri;
      g.f = r.f;
      return;
    }
    if (g.state === 'sus') {
      var s = g.sus;
      if (s.phase === 'go') {
        s.steps++;
        var tt = tileAt(sim.M, s.tx, s.ty);
        var adjOk = !tt || tt.solid || tt.hide;
        var near = Math.abs(g.x - s.tx) + Math.abs(g.y - s.ty);
        if ((near === 0) || (adjOk && near === 1) || s.steps > 7) {
          s.phase = 'look'; s.look = 0; s.base = g.f;
        } else {
          var path = bfs(sim.M, g.x, g.y, s.tx, s.ty, { avoidHide: true, adjacentOk: adjOk });
          if (!path || !path.length) { s.phase = 'look'; s.look = 0; s.base = g.f; }
          else {
            stepTo(path[0][0], path[0][1]);
            if (g.state === 'alert') return;
            near = Math.abs(g.x - s.tx) + Math.abs(g.y - s.ty);
            if (near === 0 || (adjOk && near === 1)) { s.phase = 'look'; s.look = 0; s.base = g.f; }
            return;
          }
        }
      }
      if (s.phase === 'look') {
        s.look++;
        if (s.look === 1) g.f = LEFT_OF[s.base];
        else if (s.look === 2) g.f = RIGHT_OF[s.base];
        else if (s.look === 3) g.f = s.base;
        else {
          s.phase = 'return';
          g.state = 'return';
          sim.events.push({ type: 'calm', guard: g.id });
        }
        return;
      }
    }
    if (g.state === 'return') {
      var home = g.route[g.ri];
      if (g.x === home.x && g.y === home.y) { g.state = 'idle'; g.sus = null; g.f = home.f; return; }
      var hp = bfs(sim.M, g.x, g.y, home.x, home.y, { avoidHide: true });
      if (!hp || !hp.length) { g.x = home.x; g.y = home.y; g.f = home.f; g.state = 'idle'; g.sus = null; return; }
      stepTo(hp[0][0], hp[0][1]);
      if (g.state === 'alert') return;
      if (g.x === home.x && g.y === home.y) { g.state = 'idle'; g.sus = null; g.f = home.f; }
    }
  }

  function checkTriggers(sim) {
    var trig = sim.def.triggers || [];
    var p = sim.player;
    for (var i = 0; i < trig.length; i++) {
      var tr = trig[i];
      if (tr.once && sim.triggered[i]) continue;
      var r = tr.rect;
      if (p.x >= r[0] && p.x < r[0] + r[2] && p.y >= r[1] && p.y < r[1] + r[3]) {
        sim.triggered[i] = true;
        sim.events.push({ type: 'think', text: tr.think });
      }
    }
  }

  function moveCompanion(sim, fromX, fromY) {
    var C = sim.companion;
    if (!C || !C.following) return;
    C.px = C.x; C.py = C.y;
    if (C.x === fromX && C.y === fromY) return;
    C.f = faceFromDelta(fromX - C.x, fromY - C.y);
    C.x = fromX; C.y = fromY;
  }

  /* ---- the turn ----
   * action: { move: 'up'|'down'|'left'|'right', run: bool } | { wait: true } | { use: true }
   * -> { ok: bool, events: [...] } ; ok=false means no turn passed (bumped a wall etc.) */
  function step(sim, action) {
    sim.events = [];
    if (sim.over) return { ok: false, events: [] };
    var p = sim.player;
    var def = sim.def;
    var M = sim.M;
    var noiseR = 0, noiseSrc = null;
    var A = ARMOUR_NOISE[sim.armour] || ARMOUR_NOISE.wool;
    p.px = p.x; p.py = p.y;
    if (sim.companion) { sim.companion.px = sim.companion.x; sim.companion.py = sim.companion.y; }
    sim.guards.forEach(function (g) { g.px = g.x; g.py = g.y; g.pf = g.f; });

    if (action && action.move) {
      var D = DIRS[action.move];
      if (!D) return { ok: false, events: [] };
      var run = !!action.run;
      var maxSteps = run ? 2 : 1;
      var moved = 0;
      var spotted = false;
      for (var s = 0; s < maxSteps; s++) {
        var nx = p.x + D.dx, ny = p.y + D.dy;
        var t = tileAt(M, nx, ny);
        p.f = D.f;
        if (!t) break;
        // Interact with the pen gate by walking into it.
        if (t.gate === 'pen' && !sim.gateOpen && moved === 0) {
          return useGate(sim);
        }
        if (t.solid) break;
        if (occupiedByGuard(sim, nx, ny)) {
          if (moved === 0) { sim.events.push({ type: 'blocked', reason: 'guard' }); return { ok: false, events: sim.events }; }
          break;
        }
        var C = sim.companion;
        var fromX = p.x, fromY = p.y;
        p.x = nx; p.y = ny;
        moved++;
        if (C && C.following) {
          if (C.x === nx && C.y === ny) { C.px = C.x; C.py = C.y; C.x = fromX; C.y = fromY; }
          else moveCompanion(sim, fromX, fromY);
        }
        onEnterTile(sim);
        // Being seen while crossing a tile (against the guards' current cones).
        if (visionPass(sim)) { spotted = true; break; }
        if (sim.over) break;
      }
      if (moved === 0) {
        sim.events.push({ type: 'blocked', reason: 'wall' });
        return { ok: false, events: sim.events };
      }
      if (run && moved > 0) sim.stats.runs++;
      noiseR = run ? A.run : A.sneak;
      noiseSrc = run ? 'run' : 'sneak';
      sim.turn++;
      sim.stats.turns++;
      if (spotted) return finishCaught(sim);
      if (sim.over) return { ok: true, events: sim.events };
      makeNoise(sim, p.x, p.y, noiseR, noiseSrc);
      if (sim.companion && sim.companion.following && (sim.companion.x !== sim.companion.px || sim.companion.y !== sim.companion.py)) {
        // The old man's collar chain clinks when he moves.
        var cr = sim.def.wind && windState(sim) === 2 ? 0 : 1;
        if (cr > 0) {
          var dist = soundDistances(M, sim.companion.x, sim.companion.y, cr);
          sim.guards.forEach(function (g) {
            if (g.state === 'alert') return;
            var d = dist[g.x + ',' + g.y];
            if (d !== undefined && d > 0) becomeSuspicious(sim, g, sim.companion.x, sim.companion.y, 'chain');
          });
        }
      }
    } else if (action && action.use) {
      // Use: if standing next to the pen gate, work the lock; otherwise it is a wait.
      var gt = def.pen && def.pen.gate;
      if (gt && !sim.gateOpen && Math.abs(p.x - gt[0]) + Math.abs(p.y - gt[1]) === 1) return useGate(sim);
      sim.turn++; sim.stats.turns++;
      makeNoise(sim, p.x, p.y, 0, 'wait');
    } else {
      sim.turn++; sim.stats.turns++;
      makeNoise(sim, p.x, p.y, 0, 'wait');
    }
    return endTurn(sim);
  }

  function useGate(sim) {
    var def = sim.def;
    var p = sim.player;
    var gt = def.pen.gate;
    if (!sim.hasKey) {
      sim.events.push({ type: 'locked', text: 'The pen gate is chained and locked. The key hangs on its peg by the watch-fire.' });
      return { ok: false, events: sim.events };
    }
    p.f = faceFromDelta(gt[0] - p.x, gt[1] - p.y);
    sim.turn++; sim.stats.turns++;
    sim.unlock++;
    var need = def.pen.unlockTurns || 2;
    if (sim.unlock < need) {
      sim.events.push({ type: 'unlock', stage: sim.unlock, need: need, text: 'The lock is stiff with rust. You work the key, slowly, slowly\u2026' });
      makeNoise(sim, p.x, p.y, 2, 'lock');
    } else {
      sim.gateOpen = true;
      sim.M = copyMap(sim.M);
      var t = sim.M.tiles[gt[1]][gt[0]];
      t.solid = false; t.t = 'gate_open'; t.art = 'pen_gate_open'; t.gate = null;
      var C = sim.companion;
      C.px = C.x; C.py = C.y;
      C.x = gt[0]; C.y = gt[1]; C.following = true; C.f = faceFromDelta(p.x - C.x, p.y - C.y);
      sim.stage = 'escort';
      sim.objective = def.steps.unlocked;
      sim.events.push({ type: 'unlock', stage: sim.unlock, need: need, done: true, text: 'The bolt grates free. Inside, the old man is already on his feet.' });
      sim.events.push({ type: 'companion', text: 'Lead on, lad. I\u2019ll be your shadow. A slow, creaking shadow.', who: 'cenwulf_old' });
      makeNoise(sim, p.x, p.y, 2, 'lock');
    }
    return endTurn(sim);
  }

  function onEnterTile(sim) {
    var p = sim.player;
    var t = tileAt(sim.M, p.x, p.y);
    if (t.hide) sim.lastHide = { x: p.x, y: p.y };
    sim.items.forEach(function (it) {
      if (!it.taken && it.x === p.x && it.y === p.y) {
        it.taken = true;
        if (it.id === 'key') {
          sim.hasKey = true;
          sim.stage = 'key';
          sim.objective = sim.def.steps.key;
          sim.events.push({ type: 'pickup', id: it.id, text: 'You lift the key ring from its peg. The iron is still warm from the fire.' });
        }
      }
    });
    checkTriggers(sim);
  }

  function endTurn(sim) {
    if (sim.over) return { ok: true, events: sim.events };
    if (sim.caughtBy) return finishCaught(sim);
    // Guards act.
    for (var i = 0; i < sim.guards.length; i++) {
      moveGuard(sim, sim.guards[i]);
      if (sim.caughtBy) break;
    }
    computeLight(sim);
    if (sim.caughtBy) return finishCaught(sim);
    if (visionPass(sim)) return finishCaught(sim);
    // Listening.
    var p = sim.player;
    var t = tileAt(sim.M, p.x, p.y);
    if (sim.def.listening && t.listen && sim.linesHeard < sim.lines.length) {
      var ln = sim.lines[sim.linesHeard];
      var need = listenTurns(ln);
      sim.listenProgress++;
      if (sim.stage === 'start') { sim.stage = 'listening'; sim.objective = 'Stay in the listening ground. Step away when a guard comes near, then come back.'; }
      if (sim.listenProgress < need) {
        sim.events.push({ type: 'line_part', index: sim.linesHeard, line: ln, part: sim.listenProgress / need });
      } else {
        sim.listenProgress = 0;
        sim.linesHeard++;
        sim.events.push({ type: 'line', index: sim.linesHeard - 1, line: ln });
        if (sim.linesHeard >= sim.lines.length) {
          sim.over = true; sim.result = 'success';
          sim.events.push({ type: 'end', result: 'success' });
        }
      }
    }
    // Goals.
    if (!sim.over) checkGoal(sim);
    return { ok: true, events: sim.events };
  }

  /* Long lines take longer to catch through a wall: 1 turn per ~45 characters (1..3). */
  function listenTurns(line) {
    var n = String((line && line.text) || '').length;
    return n <= 45 ? 1 : n <= 100 ? 2 : 3;
  }

  function checkGoal(sim) {
    var p = sim.player, def = sim.def;
    if (def.goal && p.x === def.goal.x && p.y === def.goal.y) {
      sim.over = true; sim.result = 'success';
      sim.events.push({ type: 'end', result: 'success', goal: def.goal.kind });
      return;
    }
    var t = tileAt(sim.M, p.x, p.y);
    if (t.exit) {
      if (def.exitNeedsCompanion) {
        if (!sim.companion || !sim.companion.following) {
          if (!sim._exitWarned) {
            sim._exitWarned = true;
            sim.events.push({ type: 'think', text: 'Not without Cenwulf. I didn\u2019t come out here for the night air.' });
          }
          return;
        }
      }
      sim.over = true; sim.result = 'success';
      sim.events.push({ type: 'end', result: 'success' });
    }
  }

  function finishCaught(sim) {
    var g = sim.caughtBy;
    sim.stats.caughtTimes++;
    if (sim.def.canFail === false) {
      // Prologue: a scolding, and back to the last hiding place.
      var line = (sim.def.lines[g.id] && sim.def.lines[g.id].scold) || ['Back to bed, little lord.'];
      var txt = line[Math.min(sim.stats.caughtTimes - 1, line.length - 1) % line.length];
      sim.events.push({ type: 'scold', guard: g.id, who: g.who, name: g.name, line: txt });
      sim.caughtBy = null;
      var p = sim.player;
      p.px = p.x; p.py = p.y;
      p.x = sim.lastHide.x; p.y = sim.lastHide.y;
      sim.guards.forEach(function (gg) {
        var home = gg.route[gg.ri];
        gg.state = 'idle'; gg.sus = null;
        gg.x = home.x; gg.y = home.y; gg.f = home.f;
        gg.px = gg.x; gg.py = gg.y; gg.pf = gg.f;
      });
      computeLight(sim);
      sim.events.push({ type: 'reset', x: p.x, y: p.y });
      return { ok: true, events: sim.events };
    }
    sim.over = true;
    sim.result = (sim.def.listening && sim.linesHeard >= 2) ? 'partial' : 'caught';
    sim.events.push({ type: 'end', result: sim.result, guard: g.id });
    return { ok: true, events: sim.events };
  }

  /* Preview of where each idle guard will be next turn (for the little arrows). */
  function nextGuardPos(sim, g) {
    if (g.state === 'idle') {
      var r = g.route[(g.ri + 1) % g.route.length];
      return { x: r.x, y: r.y, f: r.f };
    }
    return null;
  }

  var ENGINE = {
    MISSIONS: MISSIONS, buildMap: buildMap, createSim: createSim, step: step, coneTiles: coneTiles,
    lightLevel: lightLevel, windState: windState, nextGuardPos: nextGuardPos, expandRoute: expandRoute,
    bfs: bfs, los: los, perceive: perceive, listenTurns: listenTurns, ARMOUR_NOISE: ARMOUR_NOISE, WIND_CYCLE: WIND_CYCLE
  };

  /* ======================================================================== 3. VIEW */

  /* Per-mission presentation text for the end cards. */
  var END_TEXT = {
    pro_yard: {},
    ch3_free_cenwulf: {
      success: { title: 'Into the Trees', text: 'The treeline closes around you both. Behind you the steading sleeps on, and nobody will count the thralls until dawn.' },
      caught: { title: 'Seen!', text: 'The shout goes up, and torches flare in the longhouse doorway. Sigtrygg\u2019s men will want to know why his son was at the thrall pen in the dead of night.' }
    },
    ch4_bathhouse: {
      success: { title: 'You Have Heard Enough', text: 'Every word, through a crack in a Roman wall. Your heart is hammering so loudly you are amazed they cannot hear it.' },
      partial: { title: 'Seen, But Not Empty-Handed', text: 'You heard some of it before they saw you. Enough to know this is no ordinary bargain. And in the scramble his hood fell back: you saw his face.' },
      caught: { title: 'Seen!', text: 'A hand closes on your collar before you hear anything that matters. Whatever passes between Hrolf and the hooded man tonight, you will not be the one to know it.' }
    },
    sq_haldwick_cliffs: {
      success: { title: 'Above Haldwick', text: 'The cliff edge, the sea wind, and below you the hall where you were born, lit gold in the dark.' },
      caught: { title: 'Seen!', text: 'A lantern swings toward you and a Saxon voice bellows for the horn. You run for the rocks with Osric\u2019s men crashing through the gorse behind you.' }
    }
  };

  var CALM_LINES = {
    reveller: ['Ach. Nothing.', 'Must\u2019ve been the ale talking.'],
    saxon_guard: ['Nothing. Rats.', 'Just the wind.'],
    dane_watch: ['Nothing. A fox.', 'Hm. The night is playing tricks.'],
    hrolf_man: ['Rats. This whole city is rats.', 'Nothing there.'],
    osric_man: ['Just gulls and wind.', 'Nothing. Back to it.']
  };

  var STEALTH_CSS = [
    '.st-root{position:absolute;inset:0;overflow:hidden;color:#e8dcc0;font-family:Georgia,"Times New Roman",serif;-webkit-tap-highlight-color:transparent;user-select:none;-webkit-user-select:none;}',
    '.st-root *{box-sizing:border-box;}',
    '.st-bg{position:absolute;inset:0;opacity:.55;}',
    '.st-shade{position:absolute;inset:0;background:radial-gradient(ellipse at 50% 40%,rgba(10,9,14,.55),rgba(6,5,8,.92) 75%);}',
    '.st-wrap{position:absolute;inset:0;display:flex;flex-direction:column;padding:calc(8px + env(safe-area-inset-top,0px)) calc(10px + env(safe-area-inset-right,0px)) calc(8px + env(safe-area-inset-bottom,0px)) calc(10px + env(safe-area-inset-left,0px));gap:6px;}',
    '.st-top{display:flex;align-items:center;gap:10px;min-height:40px;}',
    '.st-titles{flex:1;min-width:0;}',
    '.st-kicker{font-family:system-ui,sans-serif;font-size:.68rem;letter-spacing:.16em;text-transform:uppercase;color:#e0702a;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}',
    '.st-title{font-family:"Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;font-size:1.2rem;color:#f4e9cf;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;line-height:1.2;}',
    '.st-chips{display:flex;gap:6px;flex-wrap:wrap;justify-content:flex-end;}',
    '.st-chip{font-family:system-ui,sans-serif;font-size:.72rem;padding:3px 8px;border-radius:999px;background:rgba(18,16,20,.75);border:1px solid rgba(232,220,192,.18);white-space:nowrap;display:inline-flex;align-items:center;gap:5px;}',
    '.st-chip b{font-weight:600;color:#f4e9cf;}',
    '.st-chip .dot{width:8px;height:8px;border-radius:50%;display:inline-block;background:#888;}',
    '.st-chip.l-hidden .dot{background:#5fae6e;box-shadow:0 0 6px #5fae6e;}',
    '.st-chip.l-shadow .dot{background:#7fa7c9;}',
    '.st-chip.l-open .dot{background:#d8c690;}',
    '.st-chip.l-lit .dot{background:#e0702a;box-shadow:0 0 8px #e0702a;}',
    '.st-chip.w-2{border-color:#7fa7c9;color:#cfe2f3;box-shadow:0 0 10px rgba(127,167,201,.35);}',
    '.st-iconbtn{min-width:40px;min-height:40px;border-radius:50%;border:1px solid rgba(201,162,74,.5);background:rgba(18,16,20,.8);color:#e8dcc0;font:600 1.05rem system-ui,sans-serif;cursor:pointer;}',
    '.st-iconbtn:hover,.st-iconbtn:focus-visible{border-color:#c9a24a;outline:none;}',
    '.st-objective{font-size:.92rem;line-height:1.3;padding:6px 10px;border-left:3px solid #c9a24a;background:linear-gradient(90deg,rgba(201,162,74,.14),rgba(201,162,74,0));color:#efe4c8;}',
    '.st-objective .rune{color:#c9a24a;margin-right:6px;font-family:"Palatino Linotype",Palatino,Georgia,serif;}',
    '.st-main{flex:1;min-height:0;display:flex;gap:10px;}',
    '.st-board{flex:1;min-width:0;min-height:0;position:relative;display:flex;align-items:center;justify-content:center;}',
    '.st-canvas-wrap{position:relative;border-radius:6px;box-shadow:0 0 0 1px rgba(201,162,74,.35),0 10px 40px rgba(0,0,0,.6);overflow:hidden;touch-action:none;}',
    '.st-canvas-wrap canvas{display:block;}',
    '.st-flash{position:absolute;inset:0;pointer-events:none;opacity:0;transition:opacity .25s;}',
    '.st-flash.red{background:radial-gradient(ellipse at center,rgba(155,28,28,0) 30%,rgba(155,28,28,.65));opacity:1;}',
    '.st-flash.black{background:#000;opacity:1;transition:opacity .45s;}',
    '.st-side{width:340px;display:flex;flex-direction:column;gap:8px;min-height:0;}',
    '.st-msg{min-height:58px;padding:8px 10px;border-radius:6px;background:rgba(18,16,20,.82);border:1px solid rgba(232,220,192,.14);display:flex;gap:8px;align-items:flex-start;font-size:.92rem;line-height:1.35;}',
    '.st-msg .pt{width:42px;height:50px;flex:none;border-radius:4px;overflow:hidden;background:#1c191f;display:none;}',
    '.st-msg .pt svg{width:100%;height:100%;display:block;}',
    '.st-msg.has-pt .pt{display:block;}',
    '.st-msg .nm{font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:.85rem;letter-spacing:.04em;}',
    '.st-msg .lang{font-family:system-ui,sans-serif;font-size:.66rem;color:#a89c84;margin-left:6px;}',
    '.st-msg .tx{color:#efe4c8;}',
    '.st-msg.think .tx{font-style:italic;color:#cfe2f3;}',
    '.st-msg.narr .tx{font-style:italic;color:#d8cba8;}',
    '.st-msg.warn{border-color:rgba(224,112,42,.6);}',
    '.st-msg.bad{border-color:rgba(155,28,28,.9);background:rgba(60,14,14,.85);}',
    '.st-msg.pulse{animation:stPulse .5s ease-out;}',
    '@keyframes stPulse{0%{transform:translateY(3px);opacity:.4}100%{transform:none;opacity:1}}',
    '.st-trans{flex:1;min-height:0;display:flex;flex-direction:column;border-radius:6px;background:linear-gradient(180deg,rgba(40,34,30,.92),rgba(22,19,18,.92));border:1px solid rgba(201,162,74,.4);}',
    '.st-trans h3{margin:0;padding:7px 10px 5px;font:normal .95rem "Palatino Linotype",Palatino,Georgia,serif;color:#c9a24a;display:flex;justify-content:space-between;align-items:baseline;border-bottom:1px solid rgba(201,162,74,.25);}',
    '.st-trans h3 small{font-family:system-ui,sans-serif;font-size:.72rem;color:#bfb39a;}',
    '.st-trans-list{flex:1;overflow-y:auto;padding:6px 10px 8px;font-size:.9rem;line-height:1.4;}',
    '.st-trans-list p{margin:0 0 6px;}',
    '.st-trans-list .who{font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:.82rem;margin-right:6px;}',
    '.st-trans-list .nar{font-style:italic;color:#bfb39a;}',
    '.st-trans-list .partial{opacity:.75;}',
    '.st-trans-list .partial .t::after{content:" \u2026";color:#c9a24a;}',
    '.st-trans-list .new{animation:stPulse .6s ease-out;}',
    '.st-trans-empty{color:#8f846f;font-style:italic;}',
    '.st-legend{font-family:system-ui,sans-serif;font-size:.74rem;color:#bfb39a;padding:8px 10px;border-radius:6px;background:rgba(18,16,20,.7);border:1px solid rgba(232,220,192,.1);line-height:1.6;}',
    '.st-legend i{display:inline-block;width:11px;height:11px;border-radius:2px;margin-right:6px;vertical-align:-1px;}',
    '.st-controls{display:flex;align-items:center;justify-content:center;gap:14px;flex-wrap:nowrap;}',
    '.st-dpad{display:grid;grid-template-columns:repeat(3,54px);grid-template-rows:repeat(3,48px);gap:5px;}',
    '.st-dpad button,.st-modebtn,.st-usebtn{border-radius:8px;border:1px solid rgba(232,220,192,.25);background:linear-gradient(180deg,#3a3240,#201c24);color:#efe4c8;cursor:pointer;font:600 1.1rem system-ui,sans-serif;touch-action:manipulation;}',
    '.st-dpad button:active,.st-modebtn:active,.st-usebtn:active{transform:translateY(1px);}',
    '.st-dpad button:hover,.st-dpad button:focus-visible,.st-modebtn:hover,.st-modebtn:focus-visible,.st-usebtn:focus-visible{border-color:#c9a24a;outline:none;}',
    '.st-dpad .wait{font-size:.72rem;letter-spacing:.06em;text-transform:uppercase;}',
    '.st-dpad .e{visibility:hidden;}',
    '.st-right-ctl{display:flex;flex-direction:column;gap:8px;align-items:stretch;}',
    '.st-mode{display:flex;border-radius:999px;overflow:hidden;border:1px solid rgba(201,162,74,.5);}',
    '.st-modebtn{border:none;border-radius:0;min-width:74px;min-height:42px;font-size:.85rem;background:#1c1820;color:#bfb39a;}',
    '.st-modebtn[aria-pressed="true"]{background:linear-gradient(180deg,#7a3416,#461a0e);color:#fff3dc;}',
    '.st-modebtn.sneak[aria-pressed="true"]{background:linear-gradient(180deg,#2c4a5e,#18283a);}',
    '.st-usebtn{min-height:42px;font-size:.85rem;padding:0 12px;border-color:rgba(224,112,42,.8);background:linear-gradient(180deg,#7a3416,#461a0e);}',
    '.st-usebtn[hidden]{display:none;}',
    '.st-noise{font-family:system-ui,sans-serif;font-size:.7rem;color:#a89c84;text-align:center;}',
    '.st-skip{position:absolute;right:12px;bottom:12px;z-index:5;}',
    '.st-modal{position:absolute;inset:0;z-index:10;display:flex;align-items:center;justify-content:center;padding:16px;background:rgba(6,5,8,.72);}',
    '.st-modal[hidden]{display:none;}',
    '.st-card{width:min(600px,100%);max-height:100%;overflow-y:auto;padding:20px 22px;border-radius:8px;border:1px solid rgba(201,162,74,.5);background:linear-gradient(180deg,#241e28,#141116);box-shadow:0 20px 60px rgba(0,0,0,.7);}',
    '.st-card .k{font-family:system-ui,sans-serif;font-size:.7rem;letter-spacing:.16em;text-transform:uppercase;color:#e0702a;}',
    '.st-card h2{font:normal 1.6rem "Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;color:#f4e9cf;margin:.2rem 0 .6rem;}',
    '.st-card h2 .runes{color:#c9a24a;font-size:1rem;letter-spacing:.3em;margin-left:8px;}',
    '.st-card p{line-height:1.5;margin:.5rem 0;color:#e2d6b8;}',
    '.st-card .obj{border-left:3px solid #c9a24a;padding:6px 10px;background:rgba(201,162,74,.1);}',
    '.st-card .arm{font-family:system-ui,sans-serif;font-size:.85rem;color:#cfc3a6;}',
    '.st-card ul{padding-left:0;list-style:none;margin:.4rem 0;}',
    '.st-card li{display:flex;gap:10px;align-items:flex-start;margin:.45rem 0;line-height:1.4;color:#e2d6b8;font-size:.93rem;}',
    '.st-card li svg{flex:none;width:34px;height:34px;border-radius:4px;}',
    '.st-card .keys{font-family:system-ui,sans-serif;font-size:.8rem;color:#bfb39a;line-height:1.6;}',
    '.st-card kbd{font-family:system-ui,sans-serif;font-size:.75rem;padding:1px 5px;border-radius:3px;border:1px solid rgba(232,220,192,.35);background:#1c1820;}',
    '.st-card .stats{display:flex;gap:16px;flex-wrap:wrap;font-family:system-ui,sans-serif;font-size:.82rem;color:#cfc3a6;margin:.6rem 0;}',
    '.st-card .stats b{color:#f4e9cf;font-size:1rem;display:block;}',
    '.st-btns{display:flex;gap:10px;flex-wrap:wrap;justify-content:flex-end;margin-top:14px;}',
    '.st-btn{min-height:44px;padding:.45em 1.2em;border-radius:4px;border:1px solid rgba(201,162,74,.45);background:linear-gradient(180deg,rgba(52,46,58,.95),rgba(30,26,34,.96));color:#e8dcc0;font:1rem "Palatino Linotype",Palatino,Georgia,serif;cursor:pointer;}',
    '.st-btn:hover,.st-btn:focus-visible{border-color:#c9a24a;outline:none;}',
    '.st-btn.primary{border-color:rgba(224,112,42,.85);background:linear-gradient(180deg,rgba(122,52,22,.95),rgba(70,26,14,.96));}',
    '.st-root.st-wide .st-main{flex-direction:row;}',
    '.st-root:not(.st-wide) .st-main{flex-direction:column;}',
    '.st-root:not(.st-wide) .st-side{width:auto;flex:none;}',
    '.st-root:not(.st-wide) .st-legend{display:none;}',
    '.st-root:not(.st-wide) .st-trans{max-height:128px;min-height:92px;flex:none;}',
    '.st-root:not(.st-wide) .st-title{font-size:1.02rem;}',
    '.st-root.st-short .st-dpad{grid-template-columns:repeat(3,48px);grid-template-rows:repeat(3,40px);}',
    '.st-root.st-short .st-objective{font-size:.84rem;padding:4px 8px;}',
    '.st-root.st-short .st-msg{min-height:48px;font-size:.86rem;}',
    /* Short landscape phones: the legend gives way so the transcript and the controls fit. */
    '.st-root.st-vshort .st-legend{display:none;}',
    '.st-root.st-vshort .st-trans{min-height:72px;}',
    '.st-root.st-wide .st-side{overflow-y:auto;}',
    '.st-root.st-tiny .st-chips .st-chip.opt{display:none;}',
    '.st-root.st-rm .st-msg.pulse,.st-root.st-rm .st-trans-list .new{animation:none;}'
  ].join('\n');

  function injectCss() {
    if (document.getElementById('stealth-style')) return;
    var st = document.createElement('style');
    st.id = 'stealth-style';
    st.textContent = STEALTH_CSS;
    (document.head || document.documentElement).appendChild(st);
  }

  function h(tag, cls, html) {
    var e = document.createElement(tag);
    if (cls) e.className = cls;
    if (html !== undefined) e.innerHTML = html;
    return e;
  }

  /* ---------------------------------------------------------------- palettes */
  var GROUND = {
    earth: { base: [58, 49, 40], var: 10, speck: 'rgba(20,16,12,.35)', speck2: 'rgba(120,100,70,.18)' },
    grass: { base: [44, 56, 38], var: 9, speck: 'rgba(16,22,12,.4)', speck2: 'rgba(120,140,80,.18)' },
    stone: { base: [70, 66, 60], var: 8, speck: 'rgba(20,18,16,.3)', speck2: 'rgba(160,150,130,.14)' }
  };
  var KIND_LOOK = {
    reveller:   { cloak: '#7a5a3a', trim: '#a3825a', head: '#c9a27a', hair: '#6b4a2a', weapon: 'cup' },
    saxon_guard:{ cloak: '#3d5874', trim: '#7fa7c9', head: '#9a9ea6', hair: '#555b63', weapon: 'spear', helm: true },
    dane_watch: { cloak: '#5a4a3a', trim: '#8a7a5a', head: '#a0927a', hair: '#c9a86a', weapon: 'axe', shield: '#8a2a1e' },
    hrolf_man:  { cloak: '#2a2624', trim: '#5a4a40', head: '#8f8a84', hair: '#2a2420', weapon: 'axe', shield: '#1c1c1c', helm: true },
    osric_man:  { cloak: '#365a34', trim: '#7fbf7a', head: '#9a9ea6', hair: '#4a4a40', weapon: 'spear', helm: true },
    hrolf:      { cloak: '#1d1a18', trim: '#4a3a30', head: '#b08a6a', hair: '#141210', weapon: 'axe', big: 1.25 },
    hooded:     { cloak: '#2f3b2a', trim: '#4f5f44', head: '#2f3b2a', hair: '#2f3b2a', hood: true },
    aldric:     { cloak: '#3f6fa3', trim: '#9fc3e6', head: '#e0b48c', hair: '#8a6a44', small: 0.78 },
    ulfr:       { cloak: '#5b5148', trim: '#a8a090', head: '#d8aa82', hair: '#c9a45a', pelt: true },
    cenwulf:    { cloak: '#6a645a', trim: '#8a8476', head: '#c8a488', hair: '#c8c4bc', chain: true, small: 0.92 }
  };

  /* ---------------------------------------------------------------- the view */
  function View(cfg, done) {
    this.cfg = cfg;
    this.done = done;
    this.def = MISSIONS[cfg.mission];
    this.timers = [];
    this.anims = [];
    this.fx = [];       // floating icons, noise rings
    this.closed = false;
    this.busy = false;  // animating / modal
    this.queued = null;
    this.modal = null;
    this.msgLog = [];
    this.runMode = false;
    this.animT = 1;
    this.animDur = 1;
    this.shake = 0;
    this.hover = null;
    this.tries = 1;
    injectCss();
    this.open();
    this.newSim();
    this.layout();
    this.loop = this.loop.bind(this);
    this.raf = requestAnimationFrame(this.loop);
    this.intro();
  }

  View.prototype.later = function (fn, ms) {
    var self = this;
    var id = setTimeout(function () {
      self.timers = self.timers.filter(function (t) { return t !== id; });
      if (!self.closed) fn();
    }, Stealth.fast ? Math.min(ms, 20) : ms);
    this.timers.push(id);
    return id;
  };

  View.prototype.open = function () {
    var self = this;
    var ov;
    if (Game.UI && typeof Game.UI.openOverlay === 'function') ov = Game.UI.openOverlay('stealth-overlay');
    else {
      ov = h('div', 'overlay stealth-overlay');
      ov.style.cssText = 'position:fixed;inset:0;z-index:70;background:#070608;';
      (document.getElementById('game') || document.body).appendChild(ov);
    }
    this.ov = ov;
    var root = h('div', 'st-root' + (reduceMotion() ? ' st-rm' : ''));
    root.setAttribute('role', 'application');
    root.setAttribute('aria-label', 'Stealth: ' + (this.cfg.title || this.def.title));
    this.root = root;
    ov.appendChild(root);

    this.bgEl = h('div', 'st-bg');
    root.appendChild(this.bgEl);
    root.appendChild(h('div', 'st-shade'));
    try {
      if (Game.Art && typeof Game.Art.mount === 'function') {
        this.art = Game.Art.mount(this.bgEl, { bg: this.cfg.bg || this.def.bg, fx: this.def.wind ? 'fog' : 'none', camera: 'static' });
      }
    } catch (e) { this.art = null; }

    var wrap = h('div', 'st-wrap');
    root.appendChild(wrap);

    // Top bar
    var top = h('div', 'st-top');
    var titles = h('div', 'st-titles');
    titles.appendChild(h('div', 'st-kicker', esc(this.def.place)));
    titles.appendChild(h('div', 'st-title', esc(interp(this.cfg.title || this.def.title))));
    top.appendChild(titles);
    this.chips = h('div', 'st-chips');
    this.chipTurn = h('span', 'st-chip opt', '');
    this.chipLight = h('span', 'st-chip', '');
    this.chipNoise = h('span', 'st-chip opt', '');
    this.chipWind = h('span', 'st-chip', '');
    this.chips.appendChild(this.chipLight);
    this.chips.appendChild(this.chipNoise);
    if (this.def.wind) this.chips.appendChild(this.chipWind);
    this.chips.appendChild(this.chipTurn);
    top.appendChild(this.chips);
    var help = h('button', 'st-iconbtn', '?');
    help.type = 'button';
    help.title = 'How to sneak (H)';
    help.setAttribute('aria-label', 'How to sneak (H)');
    help.addEventListener('click', function () { if (!self.modal) self.showHelp(false); });
    top.appendChild(help);
    wrap.appendChild(top);

    this.objEl = h('div', 'st-objective');
    this.objEl.setAttribute('aria-live', 'polite');
    wrap.appendChild(this.objEl);

    var main = h('div', 'st-main');
    this.board = h('div', 'st-board');
    this.cwrap = h('div', 'st-canvas-wrap');
    this.canvas = document.createElement('canvas');
    this.canvas.setAttribute('aria-label', 'The map. Use the arrow keys, or tap a tile next to you.');
    this.cwrap.appendChild(this.canvas);
    this.flashEl = h('div', 'st-flash');
    this.cwrap.appendChild(this.flashEl);
    this.board.appendChild(this.cwrap);
    main.appendChild(this.board);

    this.side = h('div', 'st-side');
    this.msgEl = h('div', 'st-msg narr', '<div class="pt"></div><div class="bd"><div class="nm"></div><div class="tx"></div></div>');
    this.msgEl.setAttribute('aria-live', 'polite');
    this.side.appendChild(this.msgEl);
    if (this.def.listening) {
      this.trans = h('section', 'st-trans');
      this.trans.innerHTML = '<h3><span>Overheard</span><small></small></h3><div class="st-trans-list"></div>';
      this.side.appendChild(this.trans);
    }
    this.legend = h('div', 'st-legend');
    this.legend.innerHTML =
      '<div><i style="background:rgba(240,225,170,.55)"></i>Guard can see (calm)</div>' +
      '<div><i style="background:rgba(240,190,50,.75)"></i>Suspicious: one more look and he shouts</div>' +
      '<div><i style="background:rgba(224,112,42,.7)"></i>Torchlight: seen at once</div>' +
      '<div><i style="background:#1c2433;border:1px solid #445"></i>Shadow: seen only up close</div>' +
      '<div><i style="background:#5fae6e"></i>Hiding spot: unseen</div>' +
      (this.def.listening ? '<div><i style="background:rgba(127,167,201,.6);border:1px dashed #9cf"></i>Listening ground</div>' : '') +
      '<div><i style="border:2px solid rgba(232,220,192,.8);border-radius:50%;background:none"></i>Noise ring: guards inside come to look</div>';
    this.side.appendChild(this.legend);

    // Controls
    this.ctl = h('div', 'st-controls');
    var dpad = h('div', 'st-dpad');
    var cells = [['', ''], ['up', '\u25B2'], ['', ''], ['left', '\u25C0'], ['wait', 'Wait'], ['right', '\u25B6'], ['', ''], ['down', '\u25BC'], ['', '']];
    var names = { up: 'Move up', down: 'Move down', left: 'Move left', right: 'Move right', wait: 'Wait one turn' };
    cells.forEach(function (c) {
      var b = h('button', c[0] ? (c[0] === 'wait' ? 'wait' : '') : 'e', c[1]);
      b.type = 'button';
      if (!c[0]) { b.tabIndex = -1; b.setAttribute('aria-hidden', 'true'); }
      else {
        b.setAttribute('aria-label', names[c[0]]);
        b.title = names[c[0]];
        b.addEventListener('click', function (e) {
          e.preventDefault();
          if (c[0] === 'wait') self.input({ wait: true });
          else self.input({ move: c[0] });
        });
      }
      dpad.appendChild(b);
    });
    this.ctl.appendChild(dpad);
    var rc = h('div', 'st-right-ctl');
    var mode = h('div', 'st-mode');
    mode.setAttribute('role', 'group');
    mode.setAttribute('aria-label', 'Movement');
    this.bSneak = h('button', 'st-modebtn sneak', 'Sneak');
    this.bRun = h('button', 'st-modebtn run', 'Run');
    [this.bSneak, this.bRun].forEach(function (b) { b.type = 'button'; });
    this.bSneak.title = 'Sneak: one tile, quiet (R toggles)';
    this.bRun.title = 'Run: two tiles, loud (R toggles, or hold Shift)';
    this.bSneak.addEventListener('click', function () { self.setRun(false); });
    this.bRun.addEventListener('click', function () { self.setRun(true); });
    mode.appendChild(this.bSneak);
    mode.appendChild(this.bRun);
    rc.appendChild(mode);
    this.noiseEl = h('div', 'st-noise');
    rc.appendChild(this.noiseEl);
    this.useBtn = h('button', 'st-usebtn', 'Work the lock');
    this.useBtn.type = 'button';
    this.useBtn.hidden = true;
    this.useBtn.title = 'Work the lock (E)';
    this.useBtn.addEventListener('click', function () { self.input({ use: true }); });
    rc.appendChild(this.useBtn);
    this.ctl.appendChild(rc);
    this.side.appendChild(this.ctl);
    main.appendChild(this.side);
    wrap.appendChild(main);

    this.modalEl = h('div', 'st-modal');
    this.modalEl.hidden = true;
    root.appendChild(this.modalEl);

    // Input
    this.onKey = function (e) { self.key(e); };
    window.addEventListener('keydown', this.onKey, true);
    this.onResize = function () { self.layout(); };
    window.addEventListener('resize', this.onResize);
    this.onVis = function () { /* turn-based: nothing to pause */ };
    this.canvas.addEventListener('pointerdown', function (e) { self.onPointer(e); });
    this.canvas.addEventListener('pointermove', function (e) { self.onHover(e); });
    this.canvas.addEventListener('pointerleave', function () { self.hover = null; });
    this.setRun(false);
  };

  /* Arrange for wide or narrow screens and size the canvas to fit. */
  View.prototype.layout = function () {
    if (this.closed) return;
    var W = this.root.clientWidth || window.innerWidth;
    var H = this.root.clientHeight || window.innerHeight;
    var wide = W >= 820 && W / H > 1.15;
    this.root.classList.toggle('st-wide', wide);
    this.root.classList.toggle('st-short', H < 700 || (!wide && H < 760));
    this.root.classList.toggle('st-vshort', H < 560);
    this.root.classList.toggle('st-tiny', W < 420);
    if (!wide) {
      // On narrow screens the side panel (message, transcript, controls) sits below the board.
      this.side.style.width = '';
    }
    var M = this.sim.M;
    var bw = this.board.clientWidth, bh = this.board.clientHeight;
    if (!bw || !bh) { bw = W - 20; bh = H * 0.4; }
    // Portrait phones: turn the board a quarter-turn so the tiles can be much bigger.
    var tA = Math.floor(Math.min(bw / M.w, bh / M.h));
    var tB = Math.floor(Math.min(bw / M.h, bh / M.w));
    this.rot = !wide && tB > tA * 1.12;
    var tile = clamp(this.rot ? tB : tA, 14, 64);
    this.tile = tile;
    this.root.classList.toggle('st-rot', this.rot);
    var dpr = Math.min(window.devicePixelRatio || 1, 2);
    this.dpr = dpr;
    var cw = tile * (this.rot ? M.h : M.w), ch = tile * (this.rot ? M.w : M.h);
    this.canvas.width = Math.round(cw * dpr);
    this.canvas.height = Math.round(ch * dpr);
    this.canvas.style.width = cw + 'px';
    this.canvas.style.height = ch + 'px';
    this.ctx = this.canvas.getContext('2d');
    this.staticDirty = true;
  };

  View.prototype.newSim = function () {
    this.sim = createSim(this.cfg.mission, { armour: this.cfg.armour, lines: this.cfg.lines });
    this.ended = false;
    this.cine = null;
    this.fx = [];
    this.icons = {};
    this.heard = [];
    this.partial = null;
    this.animT = 1;
    this.staticDirty = true;
    this.gateAnim = 0;
    this.updateHud();
    if (this.trans) this.renderTranscript();
    this.setMsg('narr', '', '', this.def.objective);
  };

  /* ---------------------------------------------------------------- intro & modals */
  View.prototype.intro = function () {
    var self = this;
    var seen = !!flags().stealth_tutorial_seen;
    var show = function () {
      self.showBriefing().then(function () {
        self.busy = false;
        var t0 = (self.def.triggers || [])[0];
        if (t0 && t0.rect[0] === self.sim.player.x && t0.rect[1] === self.sim.player.y && t0.rect[2] === 1) {
          self.sim.triggered[0] = true;
          self.setMsg('think', 'player', '', t0.think);
        } else self.setMsg('narr', '', '', self.sim.objective);
      });
    };
    this.busy = true;
    if (Stealth.skipIntro) { this.busy = false; flags().stealth_tutorial_seen = true; return; }
    if (!seen) this.showHelp(true).then(show);
    else show();
  };

  View.prototype.openModal = function (name, html) {
    this.modal = name;
    this.modalEl.innerHTML = html;
    this.modalEl.hidden = false;
    var b = this.modalEl.querySelector('[data-go]') || this.modalEl.querySelector('button');
    if (b) { try { b.focus({ preventScroll: true }); } catch (e) { /* ignore */ } }
  };
  View.prototype.closeModal = function () {
    this.modal = null;
    this.modalAccept = null;
    this.modalEl.hidden = true;
    this.modalEl.innerHTML = '';
  };

  function swatch(kind) {
    var s = '<svg viewBox="0 0 34 34" aria-hidden="true">';
    if (kind === 'cone') {
      s += '<rect width="34" height="34" fill="#2b2620"/><polygon points="6,17 32,4 32,30" fill="rgba(240,225,170,.45)"/><circle cx="7" cy="17" r="5" fill="#3d5874"/><circle cx="8" cy="17" r="2.6" fill="#9a9ea6"/>';
    } else if (kind === 'sus') {
      s += '<rect width="34" height="34" fill="#2b2620"/><polygon points="6,17 32,4 32,30" fill="rgba(240,190,50,.6)"/><circle cx="7" cy="17" r="5" fill="#3d5874"/><text x="22" y="22" font-size="16" font-weight="700" fill="#2a1a00" font-family="system-ui">?</text>';
    } else if (kind === 'light') {
      s += '<rect width="34" height="34" fill="#151820"/><circle cx="17" cy="17" r="15" fill="rgba(224,112,42,.45)"/><circle cx="17" cy="17" r="4" fill="#ffd27a"/><rect x="2" y="2" width="9" height="9" fill="#0b0d16"/>';
    } else if (kind === 'hide') {
      s += '<rect width="34" height="34" fill="#2b2620"/><rect x="5" y="9" width="24" height="16" rx="4" fill="#b8924a"/><path d="M8 13h18M8 17h18M8 21h18" stroke="#8a6a2a" stroke-width="1.4"/>';
    } else if (kind === 'noise') {
      s += '<rect width="34" height="34" fill="#2b2620"/><circle cx="17" cy="17" r="13" fill="none" stroke="rgba(232,220,192,.8)" stroke-width="2" stroke-dasharray="3 3"/><circle cx="17" cy="17" r="5" fill="#5b5148"/>';
    } else if (kind === 'arrow') {
      s += '<rect width="34" height="34" fill="#2b2620"/><circle cx="10" cy="17" r="5" fill="#3d5874"/><path d="M19 12l6 5-6 5" fill="none" stroke="#f0e1aa" stroke-width="2.4"/>';
    } else if (kind === 'listen') {
      s += '<rect width="34" height="34" fill="#2b2620"/><rect x="3" y="3" width="28" height="28" fill="rgba(127,167,201,.35)" stroke="rgba(150,200,240,.9)" stroke-dasharray="4 3"/><path d="M13 12c0-4 8-4 8 1 0 4-4 4-4 8" fill="none" stroke="#f4e9cf" stroke-width="2"/>';
    } else if (kind === 'wind') {
      s += '<rect width="34" height="34" fill="#1b2a33"/><path d="M4 12h18c4 0 4-5 0-5M4 18h24c4 0 4 6 0 6M4 24h12" fill="none" stroke="#cfe2f3" stroke-width="2"/>';
    }
    return s + '</svg>';
  }

  View.prototype.showHelp = function (first) {
    var self = this;
    var def = this.def;
    var touch = isTouch();
    var A = ARMOUR_NOISE[this.sim.armour];
    var html = '<div class="st-card" role="dialog" aria-modal="true" aria-label="How to sneak">' +
      '<div class="k">How to sneak</div><h2>Shadows and Footsteps<span class="runes">\u16A0\u16A2\u16A6</span></h2>' +
      '<p>Every move is one <b>turn</b>. When you move or wait, every guard takes one step along his patrol. Nothing happens until you act, so take your time.</p><ul>' +
      '<li>' + swatch('cone') + '<span>The pale wedge in front of a guard is what he can see. <b>Never end a move inside it.</b></span></li>' +
      '<li>' + swatch('sus') + '<span>If he glimpses you he turns <b style="color:#f0be32">yellow</b> and comes to look. Get out of sight: if he sees you again, he raises the alarm (<b style="color:#e05a4a">red</b>).</span></li>' +
      '<li>' + swatch('light') + '<span><b>Torchlight</b> and lanterns: anyone looking your way sees you at once. <b>Open ground:</b> seen anywhere in the wedge. <b>Shadow:</b> seen only within two steps.</span></li>' +
      '<li>' + swatch('hide') + '<span><b>Hiding spots</b> (hay, barrels, woodpiles, gorse, fallen stones): nobody can see you there, even close up.</span></li>' +
      '<li>' + swatch('noise') + '<span>Each step makes a <b>ring of noise</b>. Guards inside it come to look. ' +
      (def.armour === 'child' ? 'Bare feet are quiet; running is louder.' : 'Wool is quiet, mail rings; running moves you <b>two tiles</b> but is much louder.') +
      ' Waiting is silent. Standing right beside a guard is felt, even in the dark.</span></li>' +
      '<li>' + swatch('arrow') + '<span>The small arrow beside each guard shows where he steps next.</span></li>' +
      (def.listening ? '<li>' + swatch('listen') + '<span>The <b>listening ground</b> is outlined in blue. Each turn you stand there you catch more of the conversation.</span></li>' : '') +
      (def.wind ? '<li>' + swatch('wind') + '<span>The sea <b>wind</b> rises and falls. While it gusts it swallows the sound of your steps. Watch the wind chip at the top.</span></li>' : '') +
      '</ul><p class="keys">' +
      (touch ? 'Tap a tile next to you to step there (or tap further away to take one step toward it), or use the arrow pad. <b>Wait</b> passes a turn. Switch <b>Sneak / Run</b> beside the pad.' :
        '<kbd>\u2190</kbd><kbd>\u2191</kbd><kbd>\u2192</kbd><kbd>\u2193</kbd> or <kbd>W</kbd><kbd>A</kbd><kbd>S</kbd><kbd>D</kbd> move \u00B7 <kbd>Space</kbd> wait \u00B7 <kbd>R</kbd> toggle run (or hold <kbd>Shift</kbd>) \u00B7 <kbd>E</kbd> use \u00B7 <kbd>H</kbd> this help. You can also click a tile.') +
      '</p><div class="st-btns"><button type="button" class="st-btn primary" data-go>' + (first ? 'Understood' : 'Back to it') + '</button></div></div>';
    return new Promise(function (res) {
      self.busy = true;
      self.openModal('help', html);
      var finish = function () {
        flags().stealth_tutorial_seen = true;
        self.closeModal();
        if (!first) self.busy = !!self.ended;
        res();
      };
      self.modalAccept = finish;
      self.modalEl.querySelector('[data-go]').addEventListener('click', finish);
    });
  };

  View.prototype.showBriefing = function () {
    var self = this;
    var def = this.def;
    var A = this.sim.armour;
    var arm = '';
    if (A === 'mail') arm = '<p class="arm">You are wearing <b>mail</b>. It rings with every step: noise 2 when sneaking, 4 when running.</p>';
    else if (A === 'wool') arm = '<p class="arm">You are in <b>wool</b>, no mail. Quiet: noise 1 when sneaking, 3 when running.</p>';
    else arm = '<p class="arm">You are eight, small and barefoot. Quiet: noise 1 when creeping, 2 when running.</p>';
    var html = '<div class="st-card" role="dialog" aria-modal="true" aria-label="Briefing">' +
      '<div class="k">' + esc(def.place) + '</div><h2>' + esc(interp(this.cfg.title || def.title)) + '</h2>' +
      def.briefing.map(function (p) { return '<p>' + rich(interp(p)) + '</p>'; }).join('') +
      '<p class="obj"><b>Goal:</b> ' + esc(def.objective) + '</p>' + arm +
      (def.canFail === false ? '<p class="arm">If someone spots you, they will only scold you and send you back to your last hiding place.</p>' : '') +
      '<div class="st-btns"><button type="button" class="st-btn primary" data-go>Begin</button></div></div>';
    return new Promise(function (res) {
      self.openModal('brief', html);
      var go = function () { self.closeModal(); res(); };
      self.modalAccept = go;
      self.modalEl.querySelector('[data-go]').addEventListener('click', go);
    });
  };

  /* ---------------------------------------------------------------- HUD */
  View.prototype.updateHud = function () {
    var sim = this.sim;
    var p = sim.player;
    var lv = lightLevel(sim, p.x, p.y);
    var labels = { hidden: 'Hidden', shadow: 'In shadow', open: 'In the open', lit: 'In the light' };
    this.chipLight.className = 'st-chip l-' + lv;
    this.chipLight.innerHTML = '<span class="dot"></span><b>' + labels[lv] + '</b>';
    this.chipTurn.innerHTML = 'Turn <b>' + sim.turn + '</b>';
    var A = ARMOUR_NOISE[sim.armour];
    this.chipNoise.innerHTML = esc(A.label) + ' \u00B7 noise <b>' + (this.runMode ? A.run : A.sneak) + '</b>';
    if (this.def.wind) {
      var w = windState(sim);
      var wl = ['Wind: calm', 'Wind: rising', 'Wind: GUSTING'][w];
      this.chipWind.className = 'st-chip w-' + w;
      this.chipWind.innerHTML = '<b>' + wl + '</b>';
    }
    this.noiseEl.textContent = (this.runMode ? 'Running: 2 tiles, noise ' + A.run : 'Sneaking: 1 tile, noise ' + A.sneak);
    this.objEl.innerHTML = '<span class="rune">\u16B1</span>' + esc(sim.objective);
    // Use button: next to the pen gate with the key.
    var gt = this.def.pen && this.def.pen.gate;
    var showUse = !!(gt && sim.hasKey && !sim.gateOpen && Math.abs(p.x - gt[0]) + Math.abs(p.y - gt[1]) === 1);
    this.useBtn.hidden = !showUse;
    if (showUse) this.useBtn.textContent = sim.unlock ? 'Keep working the lock' : 'Work the lock';
  };

  View.prototype.setRun = function (on) {
    this.runMode = !!on;
    this.bSneak.setAttribute('aria-pressed', String(!this.runMode));
    this.bRun.setAttribute('aria-pressed', String(this.runMode));
    if (this.sim) this.updateHud();
  };

  View.prototype.setMsg = function (kind, who, name, text, lang, cls) {
    var el = this.msgEl;
    var info = who ? charInfo(who, name) : { name: '', color: '' };
    el.className = 'st-msg ' + (kind || 'narr') + (cls ? ' ' + cls : '') + (reduceMotion() ? '' : ' pulse');
    var pt = el.querySelector('.pt');
    var portrait = '';
    if (who && who !== 'narrator') {
      var pid = who === 'player' ? (this.def.hero === 'aldric' ? 'aldric_child' : 'ulfr') : who;
      portrait = portraitSvg(pid, kind === 'bad' ? 'angry' : 'neutral');
    }
    pt.innerHTML = portrait;
    el.classList.toggle('has-pt', !!portrait);
    var nm = el.querySelector('.nm');
    if (kind === 'think') nm.innerHTML = '<span style="color:' + info.color + '">' + esc(info.name) + '</span><span class="lang">(thinking)</span>';
    else if (info.name) nm.innerHTML = '<span style="color:' + info.color + '">' + esc(info.name) + '</span>' + (lang ? '<span class="lang">(in ' + (lang === 'norse' ? 'Norse' : 'English') + ')</span>' : '');
    else nm.innerHTML = '';
    el.querySelector('.tx').innerHTML = rich(interp(text));
    void el.offsetWidth;
  };

  View.prototype.renderTranscript = function (newIdx) {
    var sim = this.sim;
    var list = this.trans.querySelector('.st-trans-list');
    var count = this.trans.querySelector('h3 small');
    count.textContent = sim.linesHeard + ' / ' + sim.lines.length + ' lines';
    var html = '';
    if (!sim.linesHeard && !this.partial) html = '<p class="st-trans-empty">Nothing yet. Get to the cracked wall and listen.</p>';
    for (var i = 0; i < sim.linesHeard; i++) html += this.lineHtml(sim.lines[i], i === newIdx ? 'new' : '', 1);
    if (this.partial && this.partial.index === sim.linesHeard) html += this.lineHtml(sim.lines[this.partial.index], 'partial new', this.partial.part);
    list.innerHTML = html;
    list.scrollTop = list.scrollHeight;
  };
  View.prototype.lineHtml = function (ln, cls, part) {
    var text = interp(ln.text || '');
    if (part < 1) {
      var words = text.split(' ');
      text = words.slice(0, Math.max(1, Math.round(words.length * part))).join(' ');
    }
    if (!ln.who || ln.who === 'narrator') return '<p class="' + cls + ' nar"><span class="t">' + esc(text) + '</span></p>';
    var info = charInfo(ln.who, ln.name);
    return '<p class="' + cls + '"><span class="who" style="color:' + info.color + '">' + esc(info.name) + ':</span><span class="t">' + rich(text) + '</span></p>';
  };

  /* ---------------------------------------------------------------- input */
  View.prototype.key = function (e) {
    if (this.closed) return;
    var k = (e.key || '').toLowerCase();
    var tag = e.target && e.target.tagName;
    if (tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT') return;
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    if (this.modal) {
      if (k === 'enter' || k === ' ' || k === 'escape' || ((k === 'h' || k === '?') && this.modal === 'help')) {
        if (tag === 'BUTTON' && (k === 'enter' || k === ' ') && !e.target.hasAttribute('data-go')) { e.stopPropagation(); return; }
        if (k === 'escape' && this.modal === 'result') { e.stopPropagation(); return; }
        e.preventDefault(); e.stopPropagation();
        if (!e.repeat && this.modalAccept) this.modalAccept();
      } else if (k === 'r' && this.modal === 'result' && this.modalRetry) {
        e.preventDefault(); e.stopPropagation(); this.modalRetry();
      } else e.stopPropagation();
      return;
    }
    if (this.cine) {
      if (k === ' ' || k === 'enter' || k === 'escape') { e.preventDefault(); e.stopPropagation(); this.skipCine(); }
      else e.stopPropagation();
      return;
    }
    var map = { arrowup: 'up', w: 'up', arrowdown: 'down', s: 'down', arrowleft: 'left', a: 'left', arrowright: 'right', d: 'right' };
    if (map[k]) {
      e.preventDefault(); e.stopPropagation();
      this.input({ move: map[k], run: e.shiftKey ? true : undefined });
      return;
    }
    if (k === ' ' || k === '.' || k === 'z' || k === 'x') { e.preventDefault(); e.stopPropagation(); this.input({ wait: true }); return; }
    if (k === 'r' || k === 'shift') { e.preventDefault(); e.stopPropagation(); if (k === 'r' && !e.repeat) this.setRun(!this.runMode); return; }
    if (k === 'e' || k === 'enter') { e.preventDefault(); e.stopPropagation(); this.input({ use: true }); return; }
    if (k === 'h' || k === '?' || k === 'escape') { e.preventDefault(); e.stopPropagation(); this.showHelp(false); return; }
    e.stopPropagation();
  };

  View.prototype.tileFromEvent = function (e) {
    var r = this.canvas.getBoundingClientRect();
    var sx = e.clientX - r.left, sy = e.clientY - r.top;
    var x, y;
    if (this.rot) { x = Math.floor((this.sim.M.w * this.tile - sy) / this.tile); y = Math.floor(sx / this.tile); }
    else { x = Math.floor(sx / this.tile); y = Math.floor(sy / this.tile); }
    if (x < 0 || y < 0 || x >= this.sim.M.w || y >= this.sim.M.h) return null;
    return { x: x, y: y };
  };
  View.prototype.onHover = function (e) {
    if (e.pointerType === 'touch') return;
    this.hover = this.tileFromEvent(e);
  };
  View.prototype.onPointer = function (e) {
    if (this.closed) return;
    e.preventDefault();
    if (this.cine) { this.skipCine(); return; }
    if (this.modal) return;
    var t = this.tileFromEvent(e);
    if (!t) return;
    var p = this.sim.player;
    var dx = t.x - p.x, dy = t.y - p.y;
    if (dx === 0 && dy === 0) { this.input({ wait: true }); return; }
    var gt = this.def.pen && this.def.pen.gate;
    if (gt && t.x === gt[0] && t.y === gt[1] && Math.abs(dx) + Math.abs(dy) === 1) { this.input({ use: true }); return; }
    if (Math.abs(dx) + Math.abs(dy) === 1) { this.input({ move: faceToMove(faceFromDelta(dx, dy)), map: true }); return; }
    // Further away: one step along the shortest walkable path.
    var M = this.sim.M;
    var tt = tileAt(M, t.x, t.y);
    var path = null;
    if (tt && !tt.solid) path = bfs(M, p.x, p.y, t.x, t.y, {});
    else path = bfs(M, p.x, p.y, t.x, t.y, { adjacentOk: true });
    if (path && path.length) {
      var s = path[0];
      this.input({ move: faceToMove(faceFromDelta(s[0] - p.x, s[1] - p.y)), map: true });
    } else {
      // Straight-line nudge as a fallback.
      if (Math.abs(dx) >= Math.abs(dy)) this.input({ move: dx > 0 ? 'right' : 'left', map: true });
      else this.input({ move: dy > 0 ? 'down' : 'up', map: true });
    }
  };
  function faceToMove(f) { return { N: 'up', S: 'down', E: 'right', W: 'left' }[f]; }

  /* Keys and the arrow pad are screen directions; on a turned board they map differently. */
  var SCREEN_TO_MAP = { up: 'right', down: 'left', right: 'down', left: 'up' };
  View.prototype.input = function (action) {
    if (this.closed || this.ended || this.modal || this.cine) return;
    if (action.move && action.run === undefined) action.run = this.runMode;
    if (action.move && this.rot && !action.map) action.move = SCREEN_TO_MAP[action.move];
    action.map = true;
    if (this.busy) { this.queued = action; return; }
    this.doStep(action);
  };

  View.prototype.doStep = function (action) {
    var self = this;
    var sim = this.sim;
    var r = step(sim, action);
    var ev = r.events;
    // Feedback for actions that did not take a turn.
    if (!r.ok) {
      for (var i = 0; i < ev.length; i++) {
        if (ev[i].type === 'locked') { this.setMsg('think', 'player', '', ev[i].text); sfx('chain'); }
        if (ev[i].type === 'blocked') {
          this.bump = { t: 0, f: sim.player.f };
          if (ev[i].reason === 'guard') this.setMsg('think', 'player', '', 'Not through him. Not like that.', null, 'warn');
        }
      }
      return;
    }
    // Animation of this turn.
    var running = action.move && action.run;
    this.animDur = (running ? 240 : 170) * (Stealth.fast ? 0.05 : 1) * (reduceMotion() ? 0.6 : 1);
    this.animT = 0;
    this.busy = true;
    if (action.move) { sfx('footstep'); if (running) this.later(function () { sfx('footstep'); }, 110); }
    this.handleEvents(ev);
    this.updateHud();
    this.later(function () {
      if (self.ended) return;
      self.busy = false;
      if (self.queued) { var q = self.queued; self.queued = null; self.input(q); }
    }, this.animDur + 20);
  };

  /* ---------------------------------------------------------------- events */
  View.prototype.guardById = function (id) {
    for (var i = 0; i < this.sim.guards.length; i++) if (this.sim.guards[i].id === id) return this.sim.guards[i];
    return null;
  };

  View.prototype.handleEvents = function (ev) {
    var self = this;
    var sim = this.sim;
    var said = false;
    var endEv = null;
    for (var i = 0; i < ev.length; i++) {
      var e = ev[i];
      var g = e.guard ? this.guardById(e.guard) : null;
      switch (e.type) {
        case 'noise':
          if (e.r > 0) this.fx.push({ kind: 'ring', x: e.x, y: e.y, r: e.r, t: 0, life: 700, color: e.source === 'run' ? '224,112,42' : e.source === 'lock' ? '201,162,74' : '232,220,192' });
          break;
        case 'gust_mask':
          if (!this.gustTold) { this.gustTold = true; this.setMsg('narr', '', '', 'The wind howls in off the sea and swallows the sound of your steps.'); said = true; }
          break;
        case 'sus':
          this.icons[g.id] = { ch: '?', t: 0 };
          sfx('heartbeat');
          if (e.line) { this.setMsg('say', g.who, g.name, e.line, g.lang, 'warn'); said = true; }
          break;
        case 'sus_again':
          this.icons[g.id] = { ch: '?', t: 0 };
          break;
        case 'calm':
          delete this.icons[g.id];
          if (!said) { var cl = CALM_LINES[g.kind] || ['Nothing.']; this.setMsg('say', g.who, g.name, cl[(sim.turn + g.id.length) % cl.length], g.lang); said = true; }
          break;
        case 'alert':
          this.icons[g.id] = { ch: '!', t: 0 };
          if (e.line) { this.setMsg('say', g.who, g.name, e.line, g.lang, 'bad'); said = true; }
          break;
        case 'think':
          if (!said) { this.setMsg('think', 'player', '', e.text); said = true; }
          break;
        case 'pickup':
          sfx('item');
          this.setMsg('narr', '', '', e.text); said = true;
          this.fx.push({ kind: 'sparkle', x: sim.player.x, y: sim.player.y, t: 0, life: 900 });
          break;
        case 'unlock':
          sfx(e.done ? 'door' : 'chain');
          this.setMsg('narr', '', '', e.text); said = true;
          if (e.done) { this.staticDirty = true; this.gateAnim = 0.001; }
          break;
        case 'companion':
          (function (txt, who) {
            self.later(function () { if (!self.ended) self.setMsg('say', who, 'Cenwulf', txt, 'english'); }, 1100);
          })(e.text, e.who);
          break;
        case 'line_part':
          this.partial = { index: e.index, part: e.part };
          this.renderTranscript();
          this.fx.push({ kind: 'talk', t: 0, life: 900 });
          break;
        case 'line':
          this.partial = null;
          this.renderTranscript(e.index);
          this.fx.push({ kind: 'talk', t: 0, life: 900 });
          if (!said) {
            var ln = e.line;
            if (ln.who && ln.who !== 'narrator') this.setMsg('say', ln.who, ln.name, ln.text, ln.lang);
            else this.setMsg('narr', '', '', ln.text);
            said = true;
          }
          break;
        case 'scold':
          endEv = e;
          break;
        case 'reset':
          break;
        case 'end':
          endEv = e;
          break;
      }
    }
    if (endEv && endEv.type === 'scold') this.doScold(endEv);
    else if (endEv) this.finish(endEv);
  };

  /* Prologue: caught -> scolded -> back to the last hiding place. */
  View.prototype.doScold = function (e) {
    var self = this;
    var g = this.guardById(e.guard);
    this.busy = true;
    this.icons[e.guard] = { ch: '!', t: 0 };
    sfx('heartbeat');
    this.setMsg('say', e.who, e.name, e.line, null, 'bad');
    this.flash('red');
    // Show the moment he was caught, then fade and put him back.
    var p = this.sim.player;
    this.scoldFrom = { x: p.px, y: p.py };
    this.later(function () {
      self.flash('black');
      self.later(function () {
        self.scoldFrom = null;
        self.icons = {};
        self.animT = 1;
        self.flash(null);
        self.busy = false;
        self.updateHud();
        self.queued = null;
      }, 520);
    }, 1500);
  };

  View.prototype.flash = function (kind) {
    var f = this.flashEl;
    f.className = 'st-flash' + (kind ? ' ' + kind : '');
  };

  /* ---------------------------------------------------------------- endings */
  View.prototype.finish = function (e) {
    var self = this;
    this.ended = true;
    this.busy = true;
    this.queued = null;
    var result = e.result;
    var sim = this.sim;
    if (result === 'success') {
      if (this.cfg.mission === 'pro_yard') { this.later(function () { self.posternScene(); }, 500); return; }
      sfx('cheer');
      var after = function () { self.showResult('success'); };
      if (this.cfg.mission === 'ch3_free_cenwulf') {
        this.setMsg('say', 'cenwulf_old', 'Cenwulf', 'Free air. God help me, I\u2019d forgotten the smell of it.', 'english');
        this.fadeHero = { t: 0 };
        this.later(after, 1800);
      } else if (this.cfg.mission === 'sq_haldwick_cliffs') {
        this.setMsg('think', 'player', '', this.def.endThink);
        this.later(after, 2600);
      } else {
        this.setMsg('narr', '', '', 'The voices fall silent. Footsteps on broken tiles. You stay very, very still.');
        this.later(after, 2000);
      }
      return;
    }
    // caught / partial
    var g = this.guardById(e.guard);
    if (g) this.icons[g.id] = { ch: '!', t: 0 };
    sfx('horn');
    this.flash('red');
    this.shake = 1;
    this.later(function () { self.showResult(result); }, 1500);
  };

  View.prototype.showResult = function (result) {
    var self = this;
    var sim = this.sim;
    var T = (END_TEXT[this.cfg.mission] || {})[result] || { title: result === 'success' ? 'Unseen' : 'Seen!', text: '' };
    var stats = '<div class="stats"><span><b>' + sim.turn + '</b>turns</span><span><b>' + sim.stats.suspicions + '</b>times suspected</span>' +
      (this.def.listening ? '<span><b>' + sim.linesHeard + ' / ' + sim.lines.length + '</b>lines heard</span>' : '') +
      (this.tries > 1 ? '<span><b>' + this.tries + '</b>attempts</span>' : '') + '</div>';
    var canRetry = result !== 'success';
    var heardList = '';
    if (this.def.listening && sim.linesHeard && result !== 'success') {
      heardList = '<p class="arm">You heard ' + sim.linesHeard + ' of ' + sim.lines.length + ' lines.</p>';
    }
    var html = '<div class="st-card" role="dialog" aria-modal="true" aria-label="' + esc(T.title) + '">' +
      '<div class="k">' + esc(this.def.title) + '</div><h2>' + esc(T.title) + '<span class="runes">' + (result === 'success' ? '\u16A0\u16B1' : '\u16BE') + '</span></h2>' +
      '<p>' + rich(interp(T.text)) + '</p>' + heardList + stats +
      '<div class="st-btns">' +
      (canRetry ? '<button type="button" class="st-btn" data-retry>Try again</button>' : '') +
      '<button type="button" class="st-btn primary" data-go>' + (canRetry ? (result === 'partial' ? 'Go with what you heard' : 'Accept it and go on') : 'Continue') + '</button>' +
      '</div></div>';
    this.flash(null);
    this.openModal('result', html);
    var go = function () { self.close(result); };
    this.modalAccept = go;
    this.modalEl.querySelector('[data-go]').addEventListener('click', go);
    var rb = this.modalEl.querySelector('[data-retry]');
    if (rb) {
      this.modalRetry = function () { self.retry(); };
      rb.addEventListener('click', this.modalRetry);
    } else this.modalRetry = null;
  };

  View.prototype.retry = function () {
    this.closeModal();
    this.tries++;
    this.newSim();
    this.busy = false;
    this.shake = 0;
    this.fadeHero = null;
    this.setMsg('narr', '', '', 'You slip back to where you started. ' + this.sim.objective);
    this.layout();
  };

  /* The prologue ending, played out on the board: the hooded man opens the postern. */
  View.prototype.posternScene = function () {
    var self = this;
    var sim = this.sim;
    var M = sim.M;
    var post = { x: 15, y: 5 };
    var steps = [];
    var hooded = { x: 9, y: 1, px: 9, py: 1, f: 'S', show: true, ring: 0 };
    var path = [[9, 2], [9, 3], [10, 3], [11, 3], [12, 3], [13, 3], [14, 3], [14, 4]];
    var shadows = [];
    this.cine = { hooded: hooded, shadows: shadows, gate: 0, t: 0, fade: 0 };
    sim.guards.forEach(function (g) { delete self.icons[g.id]; });
    // Wigmund wanders off to the gate to share a jug: the east side goes quiet.
    var wig = this.guardById('wigmund');
    var wigPath = wig ? bfs(M, wig.x, wig.y, 9, 8, { avoidHide: true }) || [] : [];
    var add = function (ms, fn) { steps.push({ ms: ms, fn: fn }); };
    add(0, function () { self.setMsg('think', 'player', '', 'Hwita! There you are, you silly\u2014'); });
    add(1900, function () { self.setMsg('narr', '', '', 'Hwita is pressed flat behind the woodpile, ears back, growling low at the postern gate.'); });
    wigPath.forEach(function (st, i) {
      add(i === 0 ? 2200 : 260, function () { wig.px = wig.x; wig.py = wig.y; wig.f = faceFromDelta(st[0] - wig.x, st[1] - wig.y); wig.x = st[0]; wig.y = st[1]; self.animT = 0; self.animDur = 240; });
    });
    add(900, function () { sfx('door'); self.setMsg('narr', '', '', 'A bolt slides somewhere in the dark.'); });
    add(1500, function () { self.setMsg('narr', '', '', 'A man in a Saxon cloak, hood pulled low, crosses the yard as if he has done it a hundred times.'); });
    path.forEach(function (st, i) {
      add(i === 0 ? 400 : 330, function () {
        hooded.px = hooded.x; hooded.py = hooded.y;
        hooded.f = faceFromDelta(st[0] - hooded.x, st[1] - hooded.y);
        hooded.x = st[0]; hooded.y = st[1]; hooded.moveT = 0;
        sfx('footstep');
      });
    });
    add(500, function () { hooded.px = hooded.x; hooded.py = hooded.y; hooded.f = 'S'; });
    add(400, function () { hooded.px = hooded.x; hooded.py = hooded.y; hooded.y = 5; hooded.moveT = 0; hooded.f = 'S'; });
    add(500, function () { hooded.f = 'E'; hooded.px = hooded.x; hooded.py = hooded.y; });
    add(600, function () {
      hooded.ring = 1;
      self.setMsg('narr', '', '', 'Moonlight catches silver on his hand: a ring, shaped like a boar\u2019s head. He does not look your way. You never see his face.');
    });
    add(3200, function () { sfx('door'); self.cine.gate = 0.01; self.setMsg('narr', '', '', 'He lifts the bar. The postern swings open.'); });
    add(1600, function () { self.setMsg('narr', '', '', 'Shadows pour through.'); });
    for (var i = 0; i < 6; i++) {
      (function (k) {
        add(k === 0 ? 200 : 380, function () { shadows.push({ born: performance.now(), lane: k % 3 }); });
      })(i);
    }
    add(1900, function () { self.cine.fade = 0.01; });
    add(1300, function () { self.cine = null; self.close('success'); });
    var idx = 0;
    var next = function () {
      if (self.closed || !self.cine) return;
      if (idx >= steps.length) return;
      var s = steps[idx++];
      self.cineTimer = self.later(function () { s.fn(); next(); }, s.ms);
    };
    this.cineSkip = function () {
      // Jump to the end: fade and resolve.
      if (!self.cine) return;
      self.cine.fade = 0.01;
      self.later(function () { self.cine = null; self.close('success'); }, 500);
      idx = steps.length;
    };
    this.showSkip();
    next();
  };
  View.prototype.showSkip = function () {
    var self = this;
    var b = h('button', 'st-btn st-skip', 'Skip \u25B8\u25B8');
    b.type = 'button';
    b.addEventListener('click', function (e) { e.stopPropagation(); self.skipCine(); });
    this.root.appendChild(b);
    this.skipBtn = b;
  };
  View.prototype.skipCine = function () {
    if (this.cineSkip) { var f = this.cineSkip; this.cineSkip = null; f(); }
  };

  View.prototype.close = function (result) {
    if (this.closed) return;
    this.closed = true;
    cancelAnimationFrame(this.raf);
    window.removeEventListener('keydown', this.onKey, true);
    window.removeEventListener('resize', this.onResize);
    this.timers.forEach(clearTimeout);
    this.timers = [];
    try { if (this.art && this.art.destroy) this.art.destroy(); } catch (e) { /* ignore */ }
    if (Game.UI && typeof Game.UI.closeOverlay === 'function' && this.ov.parentNode) Game.UI.closeOverlay(this.ov);
    else if (this.ov.parentNode) this.ov.parentNode.removeChild(this.ov);
    var out = { result: result, linesHeard: this.sim.linesHeard };
    Stealth.lastResult = { result: result, linesHeard: this.sim.linesHeard, turns: this.sim.turn, stats: this.sim.stats, tries: this.tries };
    if (Stealth.active === this) Stealth.active = null;
    this.done(out);
  };

  /* ---------------------------------------------------------------- rendering */
  View.prototype.loop = function (now) {
    if (this.closed) return;
    // If the overlay was removed from outside (return to title), shut down quietly.
    if (!this.ov.isConnected) { this.close(validResults(this.cfg)[0]); return; }
    var dt = this.lastNow ? Math.min(64, now - this.lastNow) : 16;
    this.lastNow = now;
    this.now = now;
    if (this.animT < 1) this.animT = Math.min(1, this.animT + dt / Math.max(1, this.animDur));
    if (this.gateAnim > 0 && this.gateAnim < 1) this.gateAnim = Math.min(1, this.gateAnim + dt / 500);
    if (this.cine) {
      if (this.cine.gate > 0 && this.cine.gate < 1) this.cine.gate = Math.min(1, this.cine.gate + dt / 900);
      if (this.cine.fade > 0 && this.cine.fade < 1) this.cine.fade = Math.min(1, this.cine.fade + dt / 1100);
      if (this.cine.hooded && this.cine.hooded.moveT !== undefined && this.cine.hooded.moveT < 1) this.cine.hooded.moveT = Math.min(1, this.cine.hooded.moveT + dt / 300);
    }
    if (this.fadeHero) this.fadeHero.t = Math.min(1, this.fadeHero.t + dt / 1400);
    if (this.bump) { this.bump.t += dt / 180; if (this.bump.t >= 1) this.bump = null; }
    if (this.shake > 0) this.shake = Math.max(0, this.shake - dt / 500);
    for (var i = this.fx.length - 1; i >= 0; i--) { this.fx[i].t += dt; if (this.fx[i].t > this.fx[i].life) this.fx.splice(i, 1); }
    for (var k in this.icons) if (own(this.icons, k)) this.icons[k].t += dt;
    try { this.draw(); } catch (e) {
      if (!this.drawErr) { this.drawErr = true; if (Game.Debug && Game.Debug.errors) Game.Debug.errors.push('Stealth.draw: ' + e.message); if (window.console) console.error(e); }
    }
    this.raf = requestAnimationFrame(this.loop);
  };

  var ROT = false;   // the board is drawn turned a quarter-turn (portrait phones)
  function ease(t) { return t < 0.5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2; }
  var ANG = { N: -Math.PI / 2, E: 0, S: Math.PI / 2, W: Math.PI };
  function lerpAngle(a, b, t) {
    var d = b - a;
    while (d > Math.PI) d -= Math.PI * 2;
    while (d < -Math.PI) d += Math.PI * 2;
    return a + d * t;
  }

  View.prototype.draw = function () {
    var ctx = this.ctx;
    if (!ctx) return;
    var T = this.tile, sim = this.sim, M = sim.M, dpr = this.dpr;
    var now = this.now || 0;
    var rm = reduceMotion();
    if (this.staticDirty || !this.staticCanvas || this.staticMap !== M) this.renderStatic();
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    var sx = 0, sy = 0;
    if (this.shake > 0 && !rm) { sx = (Math.random() - 0.5) * 8 * this.shake; sy = (Math.random() - 0.5) * 8 * this.shake; }
    ctx.save();
    ctx.translate(sx, sy);
    ROT = !!this.rot;
    if (this.rot) { ctx.translate(0, M.w * T); ctx.rotate(-Math.PI / 2); }
    ctx.drawImage(this.staticCanvas, 0, 0, M.w * T, M.h * T);

    var k = ease(this.animT);
    // Animated tiles: water, torches, gates.
    this.drawAnimatedTiles(ctx, now, rm);

    // Listening ground and exits under the darkness so they read as part of the ground.
    var y, x;
    if (this.def.listening) {
      for (y = 0; y < M.h; y++) for (x = 0; x < M.w; x++) {
        if (M.tiles[y][x].listen) {
          var pulse = rm ? 0.5 : 0.5 + 0.5 * Math.sin(now / 500);
          ctx.fillStyle = 'rgba(127,167,201,' + (0.16 + 0.1 * pulse) + ')';
          ctx.fillRect(x * T, y * T, T, T);
        }
      }
    }

    // Darkness map.
    this.drawLight(ctx, now, rm);

    // Listening-ground outline drawn above the darkness.
    if (this.def.listening) {
      ctx.save();
      ctx.strokeStyle = 'rgba(150,200,240,.9)';
      ctx.setLineDash([4, 3]);
      ctx.lineWidth = 2;
      for (y = 0; y < M.h; y++) for (x = 0; x < M.w; x++) {
        if (!M.tiles[y][x].listen) continue;
        var up = tileAt(M, x, y - 1), dn = tileAt(M, x, y + 1), lf = tileAt(M, x - 1, y), rt = tileAt(M, x + 1, y);
        ctx.beginPath();
        if (!up || !up.listen) { ctx.moveTo(x * T, y * T + 1); ctx.lineTo(x * T + T, y * T + 1); }
        if (!dn || !dn.listen) { ctx.moveTo(x * T, y * T + T - 1); ctx.lineTo(x * T + T, y * T + T - 1); }
        if (!lf || !lf.listen) { ctx.moveTo(x * T + 1, y * T); ctx.lineTo(x * T + 1, y * T + T); }
        if (!rt || !rt.listen) { ctx.moveTo(x * T + T - 1, y * T); ctx.lineTo(x * T + T - 1, y * T + T); }
        ctx.stroke();
      }
      ctx.restore();
    }

    if (this.def.listening && !this.ended) {
      var lz = null;
      for (y = 0; y < M.h && !lz; y++) for (x = 0; x < M.w; x++) if (M.tiles[y][x].listen) { lz = [x, y]; break; }
      if (lz) {
        var n = 0, sxz = 0;
        for (x = 0; x < M.w; x++) if (M.tiles[lz[1]][x].listen) { n++; sxz += x; }
        drawEar(ctx, (sxz / n) * T + T / 2, lz[1] * T + T / 2, T);
      }
    }
    // Goal markers.
    this.drawGoals(ctx, now, rm);

    // Vision cones.
    if (!this.cine) this.drawCones(ctx, k);

    // Adjacent move hints and hover.
    if (!this.cine && !this.ended && !this.modal) this.drawMoveHints(ctx);

    // Characters.
    this.drawActors(ctx, k, now, rm);

    // Effects.
    this.drawFx(ctx, now);

    // Wind streaks.
    if (this.def.wind && windState(sim) === 2 && !rm) this.drawGust(ctx, now);

    if (this.cine && this.cine.fade > 0) {
      ctx.fillStyle = 'rgba(0,0,0,' + this.cine.fade + ')';
      ctx.fillRect(-10, -10, M.w * T + 20, M.h * T + 20);
    }
    if (this.fadeHero && this.fadeHero.t > 0.6) {
      ctx.fillStyle = 'rgba(0,0,0,' + ((this.fadeHero.t - 0.6) * 1.2) + ')';
      ctx.fillRect(-10, -10, M.w * T + 20, M.h * T + 20);
    }
    ctx.restore();
  };

  View.prototype.drawAnimatedTiles = function (ctx, now, rm) {
    var T = this.tile, M = this.sim.M;
    var t = rm ? 0 : now / 1000;
    for (var y = 0; y < M.h; y++) for (var x = 0; x < M.w; x++) {
      var tile = M.tiles[y][x];
      if (tile.t === 'water' || tile.t === 'pool') {
        ctx.save();
        ctx.beginPath(); ctx.rect(x * T, y * T, T, T); ctx.clip();
        ctx.strokeStyle = tile.t === 'pool' ? 'rgba(150,180,170,.25)' : 'rgba(170,200,230,.28)';
        ctx.lineWidth = Math.max(1, T / 24);
        for (var i = 0; i < 3; i++) {
          var yy = y * T + (i + 0.5) * T / 3 + Math.sin(t * 1.3 + x * 0.9 + i) * T * 0.05;
          ctx.beginPath();
          var off = ((t * 9 + i * 7 + x * 3) % 12) / 12 * T;
          ctx.moveTo(x * T - T + off, yy);
          ctx.quadraticCurveTo(x * T - T / 2 + off, yy - T * 0.08, x * T + off, yy);
          ctx.quadraticCurveTo(x * T + T / 2 + off, yy + T * 0.08, x * T + T + off, yy);
          ctx.stroke();
        }
        ctx.restore();
      }
    }
    // Pen gate swinging open.
    var gt = this.def.pen && this.def.pen.gate;
    if (gt && this.sim.gateOpen) {
      var ga = this.gateAnim >= 1 || this.gateAnim === 0 ? 1 : ease(this.gateAnim);
      drawPenGate(ctx, gt[0] * T, gt[1] * T, T, ga);
    }
    // Postern opening (prologue ending).
    if (this.cine && this.cine.gate > 0) {
      var px = 15 * T, py = 5 * T;
      ctx.fillStyle = '#050405';
      ctx.fillRect(px + T * 0.1, py + T * 0.05, T * 0.8, T * 0.9);
      ctx.save();
      ctx.translate(px + T * 0.15, py + T * 0.05);
      ctx.rotate(-ease(this.cine.gate) * 1.3);
      ctx.fillStyle = '#5a4128';
      ctx.fillRect(0, 0, T * 0.16, T * 0.9);
      ctx.restore();
      ctx.fillStyle = 'rgba(30,40,70,' + (0.4 * this.cine.gate) + ')';
      ctx.fillRect(px - T * 0.4, py, T * 0.5, T);
    }
    // Torches.
    var torches = this.def.torches || [];
    for (var j = 0; j < torches.length; j++) {
      var tc = torches[j];
      var cx = tc.x * T + T / 2, cy = tc.y * T + T / 2;
      var fl = rm ? 1 : 0.85 + 0.15 * Math.sin(now / 90 + j * 2.1) + 0.08 * Math.sin(now / 37 + j);
      if (tc.kind === 'fire') drawFire(ctx, cx, cy + T * 0.1, T * 0.9, fl);
      else if (tc.kind === 'lantern') drawLantern(ctx, cx, cy, T * 0.5, fl);
      else drawTorch(ctx, cx, cy, T, fl);
    }
  };

  View.prototype.drawLight = function (ctx, now, rm) {
    var sim = this.sim, M = sim.M, T = this.tile;
    if (!this.lightCanvas || this.lightCanvas.width !== M.w || this.lightCanvas.height !== M.h) {
      this.lightCanvas = document.createElement('canvas');
      this.lightCanvas.width = M.w; this.lightCanvas.height = M.h;
      this.lightCtx = this.lightCanvas.getContext('2d');
      this.lightImg = this.lightCtx.createImageData(M.w, M.h);
    }
    var data = this.lightImg.data;
    var night = this.def.hero === 'aldric' ? 0.5 : 0.52;
    // Lanterns move with guards: blend the previous and current light while animating.
    for (var y = 0; y < M.h; y++) for (var x = 0; x < M.w; x++) {
      var t = M.tiles[y][x];
      var a = night;
      if (t.shadow || t.hide) a = 0.7;
      if (t.opaque) a = 0.42;
      if (t.t === 'water') a = 0.48;
      var L = sim.lit[y][x];
      if (L > 0) a = Math.max(0.04, a - 0.5 * L);
      var i4 = (y * M.w + x) * 4;
      data[i4] = 6; data[i4 + 1] = 8; data[i4 + 2] = 20; data[i4 + 3] = Math.round(a * 255);
    }
    this.lightCtx.putImageData(this.lightImg, 0, 0);
    ctx.save();
    ctx.imageSmoothingEnabled = true;
    try { ctx.imageSmoothingQuality = 'high'; } catch (e) { /* ignore */ }
    // Draw slightly offset so tile centres hold their own value.
    ctx.drawImage(this.lightCanvas, 0, 0, M.w, M.h, 0, 0, M.w * T, M.h * T);
    ctx.restore();
    // Warm glow around torches and lanterns.
    ctx.save();
    ctx.globalCompositeOperation = 'lighter';
    var self = this;
    var glow = function (cx, cy, r, s) {
      var g = ctx.createRadialGradient(cx, cy, 0, cx, cy, r);
      g.addColorStop(0, 'rgba(255,170,80,' + (0.32 * s) + ')');
      g.addColorStop(0.5, 'rgba(224,112,42,' + (0.12 * s) + ')');
      g.addColorStop(1, 'rgba(224,112,42,0)');
      ctx.fillStyle = g;
      ctx.beginPath(); ctx.arc(cx, cy, r, 0, Math.PI * 2); ctx.fill();
    };
    (this.def.torches || []).forEach(function (tc, j) {
      var fl = rm ? 1 : 0.9 + 0.1 * Math.sin(now / 80 + j * 3);
      glow(tc.x * T + T / 2, tc.y * T + T / 2, T * ((tc.r || 2) + 0.8) * fl, tc.inside ? 0.8 : 1);
    });
    var k = ease(this.animT);
    sim.guards.forEach(function (g) {
      if (!g.lantern) return;
      var gx = (g.px + (g.x - g.px) * k) * T + T / 2, gy = (g.py + (g.y - g.py) * k) * T + T / 2;
      var fl = rm ? 1 : 0.92 + 0.08 * Math.sin(now / 70 + g.x);
      glow(gx, gy, T * 2.0 * fl, 0.9);
    });
    ctx.restore();
    // Moonlight sheen.
    ctx.save();
    var mg = ctx.createLinearGradient(0, 0, M.w * T, M.h * T);
    mg.addColorStop(0, 'rgba(120,150,200,.07)');
    mg.addColorStop(1, 'rgba(120,150,200,0)');
    ctx.fillStyle = mg;
    ctx.fillRect(0, 0, M.w * T, M.h * T);
    ctx.restore();
  };

  View.prototype.drawGoals = function (ctx, now, rm) {
    var sim = this.sim, M = sim.M, T = this.tile, def = this.def;
    var pulse = rm ? 0.6 : 0.5 + 0.5 * Math.sin(now / 350);
    function marker(x, y, label) {
      var cx = x * T + T / 2, cy = y * T + T / 2;
      ctx.save();
      ctx.strokeStyle = 'rgba(201,162,74,' + (0.45 + 0.45 * pulse) + ')';
      ctx.lineWidth = 2;
      ctx.beginPath(); ctx.arc(cx, cy, T * (0.36 + 0.06 * pulse), 0, Math.PI * 2); ctx.stroke();
      if (label && T >= 20) {
        ctx.translate(cx, cy);
        if (ROT) ctx.rotate(Math.PI / 2);
        ctx.font = '600 ' + Math.max(10, Math.round(T * 0.3)) + 'px system-ui, sans-serif';
        ctx.textAlign = 'center';
        ctx.fillStyle = 'rgba(240,225,180,.95)';
        ctx.strokeStyle = 'rgba(0,0,0,.85)'; ctx.lineWidth = 3;
        // Keep the label on the board: nudge it sideways at the edges, below at the top.
        var tw = ctx.measureText(label).width;
        var scrX = ROT ? cy : cx, scrY = ROT ? M.w * T - cx : cy, scrW = ROT ? M.h * T : M.w * T;
        var ldx = clamp(scrX, tw / 2 + 3, scrW - tw / 2 - 3) - scrX;
        var ly = scrY < T * 0.9 ? T * 0.78 : -T * 0.55;
        ctx.strokeText(label, ldx, ly); ctx.fillText(label, ldx, ly);
      }
      ctx.restore();
    }
    // Items (the pen key).
    sim.items.forEach(function (it) {
      if (it.taken) return;
      drawKey(ctx, it.x * T + T / 2, it.y * T + T / 2, T, now, rm);
      marker(it.x, it.y, it.label);
    });
    if (def.pen && sim.hasKey && !sim.gateOpen) marker(def.pen.gate[0], def.pen.gate[1], 'Gate');
    var showExit = !def.exitNeedsCompanion || (sim.companion && sim.companion.following);
    if (showExit) {
      var labelled = false;
      for (var y = 0; y < M.h; y++) for (var x = 0; x < M.w; x++) {
        if (M.tiles[y][x].exit) {
          var cx = x * T + T / 2, cy = y * T + T / 2;
          ctx.save();
          ctx.fillStyle = 'rgba(201,162,74,' + (0.12 + 0.12 * pulse) + ')';
          ctx.fillRect(x * T + 2, y * T + 2, T - 4, T - 4);
          ctx.restore();
          if (!labelled) { marker(x, y, def.wind ? 'Cliff edge' : 'Treeline'); labelled = true; }
          else marker(x, y, '');
        }
      }
    }
    if (def.goal) {
      // Hwita, curled up and shivering behind the woodpile.
      var gx = def.goal.x * T + T / 2, gy = def.goal.y * T + T / 2;
      drawDog(ctx, gx + T * 0.18, gy + T * 0.12, T * 0.5, now, rm);
      if (!this.cine) marker(def.goal.x, def.goal.y, 'Hwita');
    }
  };

  View.prototype.drawCones = function (ctx, k) {
    var sim = this.sim, M = sim.M, T = this.tile;
    var showPrev = k < 0.5;
    for (var i = 0; i < sim.guards.length; i++) {
      var g = sim.guards[i];
      var gx = showPrev ? g.px : g.x, gy = showPrev ? g.py : g.y, gf = showPrev ? g.pf : g.f;
      var cone = coneTiles(M, gx, gy, gf, g.range);
      var col = g.state === 'alert' ? '235,60,45' : g.state === 'sus' ? '255,196,40' : '255,236,160';
      var base = g.state === 'alert' ? 0.5 : g.state === 'sus' ? 0.42 : 0.3;
      var fade = showPrev ? (1 - k * 2) : (k - 0.5) * 2;
      fade = 0.35 + 0.65 * clamp(fade, 0, 1);
      ctx.lineWidth = 1;
      for (var j = 0; j < cone.length; j++) {
        var c = cone[j];
        var a = base * (1 - (c.d - 1) / (g.range + 2)) * fade;
        ctx.fillStyle = 'rgba(' + col + ',' + a.toFixed(3) + ')';
        ctx.fillRect(c.x * T + 1, c.y * T + 1, T - 2, T - 2);
        ctx.strokeStyle = 'rgba(' + col + ',' + Math.min(0.7, a * 1.6).toFixed(3) + ')';
        ctx.strokeRect(c.x * T + 1.5, c.y * T + 1.5, T - 3, T - 3);
      }
      // Next-step arrow for calm guards.
      if (g.state === 'idle' && !this.ended && k >= 1) {
        var nx = nextGuardPos(sim, g);
        if (nx) {
          var ax = g.x * T + T / 2, ay = g.y * T + T / 2;
          var moving = nx.x !== g.x || nx.y !== g.y;
          var dir = moving ? faceFromDelta(nx.x - g.x, nx.y - g.y) : nx.f;
          var v = FACE[dir];
          var tipx = ax + v[0] * T * 0.62, tipy = ay + v[1] * T * 0.62;
          ctx.save();
          ctx.translate(tipx, tipy);
          ctx.rotate(ANG[dir]);
          ctx.fillStyle = moving ? 'rgba(240,225,170,.85)' : 'rgba(240,225,170,.5)';
          ctx.beginPath();
          var s = T * 0.13;
          ctx.moveTo(s, 0); ctx.lineTo(-s, -s * 0.9); ctx.lineTo(-s * 0.4, 0); ctx.lineTo(-s, s * 0.9);
          ctx.closePath(); ctx.fill();
          ctx.restore();
        }
      }
    }
  };

  View.prototype.drawMoveHints = function (ctx) {
    var sim = this.sim, M = sim.M, T = this.tile, p = sim.player;
    if (this.animT < 1) return;
    var dirs = [[0, -1], [1, 0], [0, 1], [-1, 0]];
    ctx.save();
    for (var i = 0; i < 4; i++) {
      var x = p.x + dirs[i][0], y = p.y + dirs[i][1];
      var t = tileAt(M, x, y);
      if (!t || t.solid) continue;
      ctx.strokeStyle = 'rgba(232,220,192,.18)';
      ctx.lineWidth = 1;
      ctx.strokeRect(x * T + 3.5, y * T + 3.5, T - 7, T - 7);
    }
    if (this.hover) {
      var hx = this.hover.x, hy = this.hover.y;
      ctx.strokeStyle = 'rgba(201,162,74,.7)';
      ctx.lineWidth = 1.5;
      ctx.strokeRect(hx * T + 1.5, hy * T + 1.5, T - 3, T - 3);
    }
    ctx.restore();
  };

  View.prototype.drawActors = function (ctx, k, now, rm) {
    var sim = this.sim, T = this.tile, def = this.def;
    var self = this;
    var bob = function (seed) { return rm ? 0 : Math.sin(now / 420 + seed) * T * 0.015; };
    // Sleeping thralls in the pen.
    if (def.pen) {
      [[8, 5], [9, 5], [8, 6]].forEach(function (s, i) {
        drawSleeper(ctx, s[0] * T + T / 2, s[1] * T + T / 2, T, i);
      });
    }
    // Talkers in the bathhouse.
    (def.talkers || []).forEach(function (tk, i) {
      var talkFx = self.fx.some(function (f) { return f.kind === 'talk'; });
      drawFigure(ctx, tk.x * T + T / 2, tk.y * T + T / 2 + bob(i), ANG[tk.f], T, KIND_LOOK[tk.kind], { talk: talkFx && !rm ? Math.sin(now / 90 + i * 2) : 0 });
    });
    // Guards.
    sim.guards.forEach(function (g, i) {
      var gx = (g.px + (g.x - g.px) * k) * T + T / 2;
      var gy = (g.py + (g.y - g.py) * k) * T + T / 2;
      var a = lerpAngle(ANG[g.pf || g.f], ANG[g.f], Math.min(1, k * 1.6));
      var look = KIND_LOOK[g.kind] || KIND_LOOK.saxon_guard;
      var wob = g.kind === 'reveller' && !rm ? Math.sin(now / 300 + i) * 0.12 : 0;
      drawFigure(ctx, gx, gy + bob(i + 3), a + wob, T, look, { lantern: g.lantern, state: g.state });
      var ic = self.icons[g.id];
      if (ic && (g.state === 'sus' || g.state === 'alert' || ic.ch === '!')) drawAlertIcon(ctx, ROT ? gx + T * 0.55 : gx, ROT ? gy : gy - T * 0.55, T, ic.ch, ic.t, rm);
    });
    // Companion.
    var C = sim.companion;
    if (C) {
      var cx = (C.px + (C.x - C.px) * k) * T + T / 2, cy = (C.py + (C.y - C.py) * k) * T + T / 2;
      var hidden = tileAt(sim.M, C.x, C.y).hide && C.following;
      ctx.save();
      if (hidden) ctx.globalAlpha = 0.55;
      if (this.fadeHero) ctx.globalAlpha *= 1 - this.fadeHero.t * 0.8;
      drawFigure(ctx, cx, cy, ANG[C.f] || 0, T, KIND_LOOK.cenwulf, { sitting: !C.following });
      ctx.restore();
    }
    // Player.
    var p = sim.player;
    var fromX = this.scoldFrom ? this.scoldFrom.x : p.px, fromY = this.scoldFrom ? this.scoldFrom.y : p.py;
    var pk = this.scoldFrom ? 0 : k;
    var px = (fromX + (p.x - fromX) * pk) * T + T / 2, py = (fromY + (p.y - fromY) * pk) * T + T / 2;
    if (this.bump && !rm) { var bv = FACE[this.bump.f]; var bs = Math.sin(this.bump.t * Math.PI) * T * 0.12; px += bv[0] * bs; py += bv[1] * bs; }
    var hid = tileAt(sim.M, p.x, p.y).hide && this.animT >= 1 && !this.scoldFrom;
    // Gold ring under the player.
    ctx.save();
    ctx.strokeStyle = hid ? 'rgba(95,174,110,.9)' : 'rgba(201,162,74,.9)';
    ctx.lineWidth = 2;
    ctx.beginPath(); ctx.ellipse(px, py + T * 0.08, T * 0.36, T * 0.3, 0, 0, Math.PI * 2); ctx.stroke();
    ctx.restore();
    ctx.save();
    if (hid) ctx.globalAlpha = 0.5;
    if (this.fadeHero) ctx.globalAlpha *= 1 - this.fadeHero.t * 0.8;
    drawFigure(ctx, px, py, ANG[p.f], T, KIND_LOOK[def.hero] || KIND_LOOK.ulfr, { player: true });
    ctx.restore();
    if (hid) drawHiddenEye(ctx, ROT ? px + T * 0.34 : px + T * 0.3, ROT ? py + T * 0.3 : py - T * 0.34, T);
    // Prologue ending actors.
    if (this.cine) {
      var hd = this.cine.hooded;
      if (hd && hd.show) {
        var mt = hd.moveT === undefined ? 1 : ease(hd.moveT);
        var hx = (hd.px + (hd.x - hd.px) * mt) * T + T / 2, hy = (hd.py + (hd.y - hd.py) * mt) * T + T / 2;
        drawFigure(ctx, hx, hy, ANG[hd.f], T, KIND_LOOK.hooded, {});
        if (hd.ring) drawGlint(ctx, hx + T * 0.28, hy - T * 0.05, T, now);
      }
      var shadows = this.cine.shadows;
      for (var s = 0; s < shadows.length; s++) {
        var sh = shadows[s];
        var age = (now - sh.born) / 1000;
        var dist = age * 3.2;
        var tx2, ty2;
        if (dist < 1) { tx2 = 15 - dist * 0.6; ty2 = 5 - dist; }
        else { tx2 = 14.4 - (dist - 1); ty2 = 4 - (sh.lane - 1) * 0.45 - Math.min(1, (dist - 1) * 0.25); }
        var sx2 = tx2 * T + T / 2;
        var sy2 = ty2 * T + T / 2;
        if (sx2 < -T) continue;
        ctx.save();
        ctx.globalAlpha = Math.min(1, age * 2) * 0.95;
        drawFigure(ctx, sx2, sy2, Math.PI, T, { cloak: '#0c0b0d', trim: '#1a181c', head: '#141216', hair: '#0a090b', weapon: 'axe', shield: '#0e0d10' }, {});
        ctx.restore();
      }
    }
  };

  View.prototype.drawFx = function (ctx, now) {
    var T = this.tile;
    for (var i = 0; i < this.fx.length; i++) {
      var f = this.fx[i];
      var t = f.t / f.life;
      if (f.kind === 'ring') {
        var r = (0.3 + t * (f.r + 0.2)) * T;
        ctx.save();
        ctx.strokeStyle = 'rgba(' + f.color + ',' + (0.85 * (1 - t)).toFixed(3) + ')';
        ctx.lineWidth = 2;
        ctx.setLineDash([5, 4]);
        ctx.beginPath(); ctx.arc(f.x * T + T / 2, f.y * T + T / 2, r, 0, Math.PI * 2); ctx.stroke();
        ctx.restore();
      } else if (f.kind === 'sparkle') {
        ctx.save();
        ctx.fillStyle = 'rgba(255,230,150,' + (1 - t) + ')';
        for (var s = 0; s < 6; s++) {
          var ang = s / 6 * Math.PI * 2 + t * 2;
          var rr = T * (0.2 + t * 0.6);
          ctx.beginPath(); ctx.arc(f.x * T + T / 2 + Math.cos(ang) * rr, f.y * T + T / 2 + Math.sin(ang) * rr, T * 0.05, 0, Math.PI * 2); ctx.fill();
        }
        ctx.restore();
      }
    }
  };

  View.prototype.drawGust = function (ctx, now) {
    var M = this.sim.M, T = this.tile;
    ctx.save();
    ctx.strokeStyle = 'rgba(200,220,240,.22)';
    ctx.lineWidth = 1.2;
    for (var i = 0; i < 14; i++) {
      var y = ((i * 53) % (M.h * T)) + Math.sin(now / 300 + i) * 4;
      var x = (M.w * T) - (((now / 2.2) + i * 97) % (M.w * T + 120));
      ctx.beginPath(); ctx.moveTo(x, y); ctx.quadraticCurveTo(x + 30, y - 4, x + 70, y); ctx.stroke();
    }
    ctx.restore();
  };

  /* ---------------------------------------------------------------- static layer */
  View.prototype.renderStatic = function () {
    var sim = this.sim, M = sim.M, T = this.tile, dpr = this.dpr;
    var c = this.staticCanvas || document.createElement('canvas');
    c.width = Math.round(M.w * T * dpr);
    c.height = Math.round(M.h * T * dpr);
    var g = c.getContext('2d');
    g.setTransform(dpr, 0, 0, dpr, 0, 0);
    var def = this.def;
    var pal = GROUND[def.ground] || GROUND.earth;
    var y, x;
    for (y = 0; y < M.h; y++) for (x = 0; x < M.w; x++) drawGround(g, x, y, T, pal, def.ground);
    // Soft mud/path variation.
    for (y = 0; y < M.h; y++) for (x = 0; x < M.w; x++) {
      var t = M.tiles[y][x];
      drawTile(g, M, x, y, T, t, def);
    }
    this.staticCanvas = c;
    this.staticMap = M;
    this.staticDirty = false;
  };

  function shade(rgb, d) { return 'rgb(' + clamp(rgb[0] + d, 0, 255) + ',' + clamp(rgb[1] + d, 0, 255) + ',' + clamp(rgb[2] + d, 0, 255) + ')'; }

  function drawGround(g, x, y, T, pal, kind) {
    var r = hash2(x, y, 1);
    g.fillStyle = shade(pal.base, Math.round((r - 0.5) * pal.var * 2));
    g.fillRect(x * T, y * T, T, T);
    var n = 3 + Math.floor(hash2(x, y, 2) * 5);
    for (var i = 0; i < n; i++) {
      var sx = x * T + hash2(x, y, 10 + i) * T, sy = y * T + hash2(x, y, 30 + i) * T;
      g.fillStyle = i % 2 ? pal.speck : pal.speck2;
      var s = Math.max(1, T * (0.03 + hash2(x, y, 50 + i) * 0.05));
      g.fillRect(sx, sy, s, s);
    }
    if (kind === 'stone') {
      g.strokeStyle = 'rgba(20,18,16,.45)';
      g.lineWidth = 1;
      g.strokeRect(x * T + 0.5, y * T + 0.5, T - 1, T - 1);
      if (hash2(x, y, 3) > 0.5) { g.beginPath(); g.moveTo(x * T, y * T + T / 2); g.lineTo(x * T + T, y * T + T / 2); g.stroke(); }
      if (hash2(x, y, 4) > 0.8) {
        g.strokeStyle = 'rgba(10,9,8,.5)';
        g.beginPath(); g.moveTo(x * T + T * 0.2, y * T + T * 0.3); g.lineTo(x * T + T * 0.5, y * T + T * 0.55); g.lineTo(x * T + T * 0.7, y * T + T * 0.5); g.stroke();
      }
    } else if (kind === 'grass') {
      g.strokeStyle = 'rgba(110,140,80,.25)';
      g.lineWidth = 1;
      for (var j = 0; j < 4; j++) {
        var gx = x * T + hash2(x, y, 70 + j) * T, gy = y * T + hash2(x, y, 90 + j) * T;
        g.beginPath(); g.moveTo(gx, gy); g.lineTo(gx + T * 0.04, gy - T * 0.14); g.stroke();
      }
    } else {
      if (hash2(x, y, 5) > 0.82) {
        g.fillStyle = 'rgba(30,24,18,.35)';
        g.beginPath(); g.ellipse(x * T + T * 0.5, y * T + T * 0.6, T * 0.3, T * 0.14, hash2(x, y, 6) * 3, 0, Math.PI * 2); g.fill();
      }
    }
  }

  function same(M, x, y, pred) { var t = tileAt(M, x, y); return !!(t && pred(t)); }

  function drawTile(g, M, x, y, T, t, def) {
    var X = x * T, Y = y * T;
    var cx = X + T / 2, cy = Y + T / 2;
    var i;
    switch (t.t) {
      case 'wall': {
        var art = t.art || def.wallArt || 'palisade';
        if (art === 'palisade') {
          g.fillStyle = '#2e241a';
          g.fillRect(X, Y, T, T);
          var horiz = same(M, x - 1, y, function (q) { return q.t === 'wall' || q.t === 'gate'; }) || same(M, x + 1, y, function (q) { return q.t === 'wall' || q.t === 'gate'; });
          var nlog = 3;
          for (i = 0; i < nlog; i++) {
            var lx = horiz ? X + (i + 0.5) * T / nlog : cx;
            var ly = horiz ? cy : Y + (i + 0.5) * T / nlog;
            var lr = T / nlog * 0.48;
            g.fillStyle = '#6b5136';
            g.beginPath(); g.arc(lx, ly, lr, 0, Math.PI * 2); g.fill();
            g.strokeStyle = '#3e2e1e'; g.lineWidth = Math.max(1, T / 30);
            g.beginPath(); g.arc(lx, ly, lr * 0.55, 0, Math.PI * 2); g.stroke();
            g.fillStyle = 'rgba(255,230,190,.12)';
            g.beginPath(); g.arc(lx - lr * 0.3, ly - lr * 0.3, lr * 0.35, 0, Math.PI * 2); g.fill();
          }
        } else if (art === 'cliff') {
          var cg = g.createLinearGradient(X, Y, X + T, Y + T);
          cg.addColorStop(0, '#6c6a70'); cg.addColorStop(1, '#3a383e');
          g.fillStyle = cg; g.fillRect(X, Y, T, T);
          g.strokeStyle = 'rgba(0,0,0,.45)'; g.lineWidth = 1;
          for (i = 0; i < 3; i++) {
            g.beginPath();
            g.moveTo(X + hash2(x, y, i) * T, Y);
            g.lineTo(X + hash2(x, y, i + 9) * T, Y + T * 0.5);
            g.lineTo(X + hash2(x, y, i + 19) * T, Y + T);
            g.stroke();
          }
          g.fillStyle = 'rgba(220,225,235,.14)';
          g.fillRect(X, Y, T, T * 0.15);
          g.fillStyle = 'rgba(0,0,0,.35)';
          if (!same(M, x, y + 1, function (q) { return q.t === 'wall'; })) g.fillRect(X, Y + T * 0.86, T, T * 0.14);
        } else {
          // stone / ruin / cracked
          g.fillStyle = art === 'stone' ? '#5a564f' : '#4f4b45';
          g.fillRect(X, Y, T, T);
          g.strokeStyle = 'rgba(20,18,16,.6)'; g.lineWidth = 1;
          var rows = 3;
          for (i = 0; i < rows; i++) {
            var by = Y + i * T / rows;
            g.strokeRect(X + ((i % 2) ? -T / 4 : 0) + 0.5, by + 0.5, T / 2, T / rows);
            g.strokeRect(X + ((i % 2) ? T / 4 : T / 2) + 0.5, by + 0.5, T / 2, T / rows);
          }
          g.fillStyle = 'rgba(90,120,70,.25)';
          if (hash2(x, y, 7) > 0.55) { g.beginPath(); g.arc(X + T * hash2(x, y, 8), Y + T * hash2(x, y, 9), T * 0.18, 0, Math.PI * 2); g.fill(); }
          if (art === 'cracked') {
            g.strokeStyle = '#120f0c'; g.lineWidth = Math.max(2, T / 10);
            g.beginPath(); g.moveTo(X + T * 0.35, Y); g.lineTo(X + T * 0.55, Y + T * 0.35); g.lineTo(X + T * 0.4, Y + T * 0.6); g.lineTo(X + T * 0.6, Y + T); g.stroke();
            g.strokeStyle = 'rgba(255,190,110,.55)'; g.lineWidth = Math.max(1, T / 30);
            g.beginPath(); g.moveTo(X + T * 0.35, Y); g.lineTo(X + T * 0.55, Y + T * 0.35); g.lineTo(X + T * 0.4, Y + T * 0.6); g.lineTo(X + T * 0.6, Y + T); g.stroke();
          }
        }
        break;
      }
      case 'roof': {
        // Thatch: golden-brown straw with darker eaves where the roof ends.
        g.fillStyle = '#5c4527';
        g.fillRect(X, Y, T, T);
        g.strokeStyle = 'rgba(150,115,60,.45)'; g.lineWidth = 1;
        for (i = 0; i < 6; i++) {
          var sx = X + hash2(x, y, 40 + i) * T;
          g.beginPath(); g.moveTo(sx, Y + T * 0.1); g.lineTo(sx + T * 0.08, Y + T * 0.9); g.stroke();
        }
        var isRoof = function (q) { return q.t === 'roof'; };
        // Ridge line: along the middle row of the building.
        var top = y, bot = y;
        while (same(M, x, top - 1, isRoof)) top--;
        while (same(M, x, bot + 1, isRoof)) bot++;
        var mid = (top + bot + 1) / 2;
        if (mid > y && mid <= y + 1) {
          var ry = (mid - y) * T + Y;
          g.strokeStyle = '#3a2a14'; g.lineWidth = Math.max(2, T / 12);
          g.beginPath(); g.moveTo(X, ry); g.lineTo(X + T, ry); g.stroke();
        }
        g.fillStyle = 'rgba(0,0,0,.28)';
        if (!same(M, x, y + 1, isRoof)) g.fillRect(X, Y + T * 0.82, T, T * 0.18);
        if (!same(M, x - 1, y, isRoof)) g.fillRect(X, Y, T * 0.12, T);
        if (!same(M, x + 1, y, isRoof)) g.fillRect(X + T * 0.88, Y, T * 0.12, T);
        if (!same(M, x, y - 1, isRoof)) { g.fillStyle = 'rgba(255,220,160,.08)'; g.fillRect(X, Y, T, T * 0.12); }
        break;
      }
      case 'tree': {
        g.fillStyle = '#141c12';
        g.fillRect(X, Y, T, T);
        for (i = 0; i < 3; i++) {
          var tx = X + T * (0.25 + hash2(x, y, i + 60) * 0.5), ty = Y + T * (0.25 + hash2(x, y, i + 70) * 0.5);
          var tr = T * (0.35 + hash2(x, y, i + 80) * 0.2);
          g.fillStyle = i === 2 ? '#2a3a22' : '#1f2c1a';
          g.beginPath(); g.arc(tx, ty, tr, 0, Math.PI * 2); g.fill();
        }
        g.fillStyle = 'rgba(160,190,140,.08)';
        g.beginPath(); g.arc(X + T * 0.4, Y + T * 0.35, T * 0.2, 0, Math.PI * 2); g.fill();
        break;
      }
      case 'rock': {
        g.fillStyle = 'rgba(0,0,0,.3)';
        g.beginPath(); g.ellipse(cx + T * 0.05, cy + T * 0.12, T * 0.42, T * 0.3, 0, 0, Math.PI * 2); g.fill();
        g.fillStyle = '#5d5c60';
        g.beginPath();
        g.moveTo(X + T * 0.12, cy + T * 0.2); g.lineTo(X + T * 0.25, Y + T * 0.2); g.lineTo(X + T * 0.6, Y + T * 0.12);
        g.lineTo(X + T * 0.88, Y + T * 0.38); g.lineTo(X + T * 0.85, Y + T * 0.8); g.lineTo(X + T * 0.4, Y + T * 0.85);
        g.closePath(); g.fill();
        g.fillStyle = 'rgba(255,255,255,.1)';
        g.beginPath(); g.moveTo(X + T * 0.25, Y + T * 0.22); g.lineTo(X + T * 0.6, Y + T * 0.14); g.lineTo(X + T * 0.55, Y + T * 0.4); g.closePath(); g.fill();
        break;
      }
      case 'water': {
        var wg = g.createLinearGradient(X, Y, X, Y + T);
        wg.addColorStop(0, '#16283a'); wg.addColorStop(1, '#0e1c2c');
        g.fillStyle = wg; g.fillRect(X, Y, T, T);
        // Foam where the sea meets land.
        g.fillStyle = 'rgba(220,235,245,.18)';
        if (same(M, x - 1, y, function (q) { return q.t !== 'water'; })) g.fillRect(X, Y, T * 0.12, T);
        if (same(M, x, y - 1, function (q) { return q.t !== 'water'; })) g.fillRect(X, Y, T, T * 0.1);
        break;
      }
      case 'pool': {
        g.fillStyle = '#6a655c'; g.fillRect(X, Y, T, T);
        g.fillStyle = '#1b2a2a'; g.fillRect(X + T * 0.15, Y + T * 0.08, T * 0.7, T * 0.84);
        break;
      }
      case 'fence': {
        var hz = same(M, x - 1, y, function (q) { return q.t === 'fence' || q.t === 'gate'; }) || same(M, x + 1, y, function (q) { return q.t === 'fence' || q.t === 'gate'; });
        var vt = same(M, x, y - 1, function (q) { return q.t === 'fence' || q.t === 'gate'; }) || same(M, x, y + 1, function (q) { return q.t === 'fence' || q.t === 'gate'; });
        g.strokeStyle = '#7a5a36'; g.lineWidth = Math.max(2, T / 9);
        g.lineCap = 'round';
        if (hz || !vt) { g.beginPath(); g.moveTo(X, cy); g.lineTo(X + T, cy); g.stroke(); }
        if (vt) { g.beginPath(); g.moveTo(cx, Y); g.lineTo(cx, Y + T); g.stroke(); }
        g.strokeStyle = 'rgba(40,28,16,.8)'; g.lineWidth = Math.max(1, T / 22);
        for (i = 0; i < 4; i++) {
          if (hz || !vt) { g.beginPath(); g.moveTo(X + i * T / 4, cy - T * 0.08); g.lineTo(X + i * T / 4 + T / 8, cy + T * 0.08); g.stroke(); }
          if (vt) { g.beginPath(); g.moveTo(cx - T * 0.08, Y + i * T / 4); g.lineTo(cx + T * 0.08, Y + i * T / 4 + T / 8); g.stroke(); }
        }
        g.fillStyle = '#4a3420';
        g.beginPath(); g.arc(cx, cy, T * 0.09, 0, Math.PI * 2); g.fill();
        g.lineCap = 'butt';
        break;
      }
      case 'well': {
        g.fillStyle = 'rgba(0,0,0,.3)'; g.beginPath(); g.arc(cx + T * 0.05, cy + T * 0.08, T * 0.44, 0, Math.PI * 2); g.fill();
        g.fillStyle = '#6e6a62'; g.beginPath(); g.arc(cx, cy, T * 0.42, 0, Math.PI * 2); g.fill();
        g.fillStyle = '#0b0d12'; g.beginPath(); g.arc(cx, cy, T * 0.26, 0, Math.PI * 2); g.fill();
        g.strokeStyle = '#5a4128'; g.lineWidth = Math.max(2, T / 12);
        g.beginPath(); g.moveTo(X + T * 0.1, cy); g.lineTo(X + T * 0.9, cy); g.stroke();
        break;
      }
      case 'brazier': {
        g.fillStyle = '#2a2624'; g.beginPath(); g.arc(cx, cy, T * 0.34, 0, Math.PI * 2); g.fill();
        break;
      }
      case 'hide':
        drawHide(g, M, x, y, T, t.art);
        break;
      case 'gate': {
        if (t.art === 'pen_gate') drawPenGate(g, X, Y, T, 0);
        else if (t.art === 'postern') {
          g.fillStyle = '#2e241a'; g.fillRect(X, Y, T, T);
          g.fillStyle = '#5a4128'; g.fillRect(X + T * 0.15, Y + T * 0.05, T * 0.7, T * 0.9);
          g.strokeStyle = '#2a1e12'; g.lineWidth = 1;
          for (i = 1; i < 4; i++) { g.beginPath(); g.moveTo(X + T * 0.15, Y + T * 0.05 + i * T * 0.22); g.lineTo(X + T * 0.85, Y + T * 0.05 + i * T * 0.22); g.stroke(); }
          g.fillStyle = '#3a3a3e'; g.fillRect(X + T * 0.05, cy - T * 0.06, T * 0.9, T * 0.12);
        } else {
          g.fillStyle = '#2e241a'; g.fillRect(X, Y, T, T);
          g.fillStyle = '#4e3820'; g.fillRect(X + T * 0.05, Y + T * 0.1, T * 0.9, T * 0.8);
          g.fillStyle = '#2a2a2e'; g.fillRect(X + T * 0.05, Y + T * 0.3, T * 0.9, T * 0.08); g.fillRect(X + T * 0.05, Y + T * 0.62, T * 0.9, T * 0.08);
        }
        break;
      }
      case 'exit': {
        if (t.art === 'treeline') {
          g.fillStyle = 'rgba(14,22,12,.9)'; g.fillRect(X, Y, T * 0.55, T);
          for (i = 0; i < 2; i++) {
            g.fillStyle = '#1c2a18';
            g.beginPath(); g.arc(X + T * 0.2, Y + T * (0.25 + i * 0.5), T * 0.3, 0, Math.PI * 2); g.fill();
          }
        } else if (t.art === 'cliff_edge') {
          var eg = g.createLinearGradient(X, Y + T, X, Y);
          eg.addColorStop(0, 'rgba(44,56,38,1)'); eg.addColorStop(0.55, 'rgba(44,56,38,1)'); eg.addColorStop(0.56, '#1a2330'); eg.addColorStop(1, '#0d1520');
          g.fillStyle = eg; g.fillRect(X, Y, T, T);
          g.strokeStyle = '#3a3a3e'; g.lineWidth = Math.max(2, T / 10);
          g.beginPath(); g.moveTo(X, Y + T * 0.45);
          for (i = 1; i <= 4; i++) g.lineTo(X + i * T / 4, Y + T * (0.4 + hash2(x, i, 3) * 0.12));
          g.stroke();
          // Distant Haldwick lights across the bay.
          g.fillStyle = 'rgba(255,190,110,.85)';
          g.fillRect(X + T * (0.3 + hash2(x, y, 4) * 0.4), Y + T * 0.15, Math.max(1.5, T * 0.05), Math.max(1.5, T * 0.05));
        }
        break;
      }
      default:
        break;
    }
  }

  function drawHide(g, M, x, y, T, art) {
    var X = x * T, Y = y * T, cx = X + T / 2, cy = Y + T / 2;
    var i;
    g.fillStyle = 'rgba(0,0,0,.35)';
    g.beginPath(); g.ellipse(cx + T * 0.06, cy + T * 0.1, T * 0.44, T * 0.36, 0, 0, Math.PI * 2); g.fill();
    if (art === 'hay') {
      g.fillStyle = '#b08a44';
      g.beginPath(); g.moveTo(X + T * 0.1, Y + T * 0.3); g.quadraticCurveTo(cx, Y + T * 0.05, X + T * 0.9, Y + T * 0.3);
      g.lineTo(X + T * 0.92, Y + T * 0.82); g.quadraticCurveTo(cx, Y + T * 0.95, X + T * 0.08, Y + T * 0.82); g.closePath(); g.fill();
      g.strokeStyle = 'rgba(110,80,30,.8)'; g.lineWidth = 1;
      for (i = 0; i < 6; i++) { g.beginPath(); g.moveTo(X + T * (0.15 + i * 0.13), Y + T * 0.25); g.lineTo(X + T * (0.12 + i * 0.13), Y + T * 0.85); g.stroke(); }
      g.strokeStyle = '#6a4a20'; g.lineWidth = Math.max(1, T / 20);
      g.beginPath(); g.moveTo(X + T * 0.1, cy + T * 0.05); g.lineTo(X + T * 0.9, cy + T * 0.05); g.stroke();
    } else if (art === 'barrels') {
      var bs = [[0.32, 0.36], [0.68, 0.38], [0.5, 0.7]];
      bs.forEach(function (b) {
        var bx = X + T * b[0], by = Y + T * b[1], br = T * 0.22;
        g.fillStyle = '#6a4a2a'; g.beginPath(); g.arc(bx, by, br, 0, Math.PI * 2); g.fill();
        g.strokeStyle = '#2e2e30'; g.lineWidth = Math.max(1, T / 22);
        g.beginPath(); g.arc(bx, by, br * 0.92, 0, Math.PI * 2); g.stroke();
        g.beginPath(); g.arc(bx, by, br * 0.55, 0, Math.PI * 2); g.stroke();
        g.fillStyle = 'rgba(255,220,170,.12)'; g.beginPath(); g.arc(bx - br * 0.3, by - br * 0.3, br * 0.3, 0, Math.PI * 2); g.fill();
      });
    } else if (art === 'woodpile') {
      for (var r = 0; r < 3; r++) for (var c = 0; c < 3; c++) {
        var lx = X + T * (0.22 + c * 0.28 + (r % 2) * 0.06), ly = Y + T * (0.25 + r * 0.25), lr = T * 0.13;
        g.fillStyle = '#7a5a36'; g.beginPath(); g.arc(lx, ly, lr, 0, Math.PI * 2); g.fill();
        g.strokeStyle = '#4a3420'; g.lineWidth = 1; g.beginPath(); g.arc(lx, ly, lr * 0.5, 0, Math.PI * 2); g.stroke();
      }
    } else if (art === 'bush') {
      for (i = 0; i < 5; i++) {
        var a = i / 5 * Math.PI * 2;
        g.fillStyle = i % 2 ? '#2c4424' : '#355230';
        g.beginPath(); g.arc(cx + Math.cos(a) * T * 0.2, cy + Math.sin(a) * T * 0.18, T * 0.24, 0, Math.PI * 2); g.fill();
      }
      g.fillStyle = '#d8b83a';
      for (i = 0; i < 6; i++) { g.fillRect(X + T * hash2(x, y, 100 + i), Y + T * hash2(x, y, 120 + i), Math.max(1.5, T * 0.05), Math.max(1.5, T * 0.05)); }
    } else if (art === 'cart') {
      g.fillStyle = '#6a4a2a'; g.fillRect(X + T * 0.15, Y + T * 0.18, T * 0.7, T * 0.6);
      g.strokeStyle = '#3a2814'; g.lineWidth = 1;
      for (i = 1; i < 4; i++) { g.beginPath(); g.moveTo(X + T * 0.15, Y + T * (0.18 + i * 0.15)); g.lineTo(X + T * 0.85, Y + T * (0.18 + i * 0.15)); g.stroke(); }
      g.fillStyle = '#2a2018'; g.fillRect(X + T * 0.05, Y + T * 0.22, T * 0.1, T * 0.22); g.fillRect(X + T * 0.85, Y + T * 0.22, T * 0.1, T * 0.22);
      g.fillRect(X + T * 0.05, Y + T * 0.55, T * 0.1, T * 0.22); g.fillRect(X + T * 0.85, Y + T * 0.55, T * 0.1, T * 0.22);
      g.strokeStyle = '#5a4128'; g.lineWidth = Math.max(1, T / 16); g.beginPath(); g.moveTo(cx, Y + T * 0.78); g.lineTo(cx, Y + T); g.stroke();
    } else if (art === 'column') {
      g.save();
      g.translate(cx, cy); g.rotate(-0.5);
      var cg = g.createLinearGradient(0, -T * 0.2, 0, T * 0.2);
      cg.addColorStop(0, '#9a948a'); cg.addColorStop(1, '#5a554e');
      g.fillStyle = cg; g.fillRect(-T * 0.45, -T * 0.2, T * 0.9, T * 0.4);
      g.strokeStyle = 'rgba(40,36,30,.6)'; g.lineWidth = 1;
      for (i = -1; i <= 1; i++) { g.beginPath(); g.moveTo(-T * 0.45, i * T * 0.1); g.lineTo(T * 0.45, i * T * 0.1); g.stroke(); }
      g.fillStyle = '#7a756c'; g.beginPath(); g.ellipse(T * 0.45, 0, T * 0.07, T * 0.2, 0, 0, Math.PI * 2); g.fill();
      g.restore();
    } else if (art === 'nets') {
      g.fillStyle = '#4a4436'; g.beginPath(); g.ellipse(cx, cy, T * 0.42, T * 0.34, 0.3, 0, Math.PI * 2); g.fill();
      g.strokeStyle = 'rgba(180,170,140,.5)'; g.lineWidth = 1;
      for (i = 0; i < 5; i++) {
        g.beginPath(); g.moveTo(X + T * (0.12 + i * 0.18), Y + T * 0.2); g.lineTo(X + T * (0.2 + i * 0.16), Y + T * 0.8); g.stroke();
        g.beginPath(); g.moveTo(X + T * 0.12, Y + T * (0.25 + i * 0.13)); g.lineTo(X + T * 0.88, Y + T * (0.3 + i * 0.12)); g.stroke();
      }
      g.fillStyle = '#b8742a';
      g.beginPath(); g.arc(X + T * 0.3, Y + T * 0.3, T * 0.05, 0, Math.PI * 2); g.arc(X + T * 0.72, Y + T * 0.62, T * 0.05, 0, Math.PI * 2); g.fill();
    }
  }

  function drawPenGate(g, X, Y, T, open) {
    g.save();
    g.fillStyle = '#3a3128';
    g.fillRect(X, Y, T, T);
    g.translate(X + T / 2, Y);
    g.rotate(open * 1.35);
    g.strokeStyle = '#8a6a40'; g.lineWidth = Math.max(2, T / 10); g.lineCap = 'round';
    for (var i = 0; i < 4; i++) { g.beginPath(); g.moveTo(-T * 0.05 + 0, i * T / 4 + T * 0.1); g.lineTo(0, i * T / 4 + T * 0.1); g.stroke(); }
    g.beginPath(); g.moveTo(0, T * 0.05); g.lineTo(0, T * 0.95); g.stroke();
    g.strokeStyle = '#7a5a36'; g.lineWidth = Math.max(2, T / 12);
    g.beginPath(); g.moveTo(-T * 0.3, T * 0.15); g.lineTo(T * 0.3, T * 0.15); g.moveTo(-T * 0.3, T * 0.85); g.lineTo(T * 0.3, T * 0.85); g.moveTo(-T * 0.3, T * 0.15); g.lineTo(T * 0.3, T * 0.85); g.stroke();
    if (!open) {
      g.strokeStyle = '#9a9aa2'; g.lineWidth = Math.max(1, T / 18);
      g.beginPath(); g.arc(T * 0.12, T * 0.5, T * 0.1, 0, Math.PI * 2); g.stroke();
      g.fillStyle = '#3a3a40'; g.fillRect(T * 0.05, T * 0.52, T * 0.16, T * 0.14);
    }
    g.restore();
  }

  function drawTorch(ctx, cx, cy, T, fl) {
    ctx.fillStyle = '#3a2a1a';
    ctx.fillRect(cx - T * 0.04, cy - T * 0.05, T * 0.08, T * 0.3);
    ctx.fillStyle = '#2a2a2e';
    ctx.fillRect(cx - T * 0.08, cy - T * 0.1, T * 0.16, T * 0.07);
    flame(ctx, cx, cy - T * 0.14, T * 0.22 * fl);
  }
  function drawLantern(ctx, cx, cy, s, fl) {
    ctx.fillStyle = 'rgba(255,200,110,' + (0.6 * fl) + ')';
    ctx.beginPath(); ctx.arc(cx, cy, s * 0.35, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#2a2420'; ctx.lineWidth = Math.max(1, s / 10);
    ctx.strokeRect(cx - s * 0.25, cy - s * 0.3, s * 0.5, s * 0.6);
  }
  function drawFire(ctx, cx, cy, s, fl) {
    ctx.fillStyle = '#2a2420';
    ctx.beginPath(); ctx.ellipse(cx, cy + s * 0.1, s * 0.42, s * 0.22, 0, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#4a3420'; ctx.lineWidth = Math.max(2, s / 10);
    ctx.beginPath(); ctx.moveTo(cx - s * 0.35, cy + s * 0.15); ctx.lineTo(cx + s * 0.3, cy - s * 0.05); ctx.moveTo(cx - s * 0.3, cy - s * 0.05); ctx.lineTo(cx + s * 0.35, cy + s * 0.15); ctx.stroke();
    flame(ctx, cx, cy - s * 0.05, s * 0.4 * fl);
  }
  function flame(ctx, x, y, s) {
    var g = ctx.createRadialGradient(x, y, 0, x, y, s);
    g.addColorStop(0, 'rgba(255,245,200,1)');
    g.addColorStop(0.35, 'rgba(255,190,80,.95)');
    g.addColorStop(1, 'rgba(224,90,30,0)');
    ctx.fillStyle = g;
    ctx.beginPath();
    ctx.moveTo(x, y - s * 1.3);
    ctx.quadraticCurveTo(x + s * 0.8, y, x, y + s * 0.6);
    ctx.quadraticCurveTo(x - s * 0.8, y, x, y - s * 1.3);
    ctx.fill();
  }
  function drawKey(ctx, cx, cy, T, now, rm) {
    var b = rm ? 0 : Math.sin(now / 300) * T * 0.03;
    ctx.save();
    ctx.translate(cx, cy + b);
    ctx.strokeStyle = '#c9a24a'; ctx.lineWidth = Math.max(1.5, T / 16);
    ctx.beginPath(); ctx.arc(-T * 0.12, 0, T * 0.1, 0, Math.PI * 2); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(-T * 0.02, 0); ctx.lineTo(T * 0.22, 0); ctx.moveTo(T * 0.15, 0); ctx.lineTo(T * 0.15, T * 0.08); ctx.moveTo(T * 0.21, 0); ctx.lineTo(T * 0.21, T * 0.07); ctx.stroke();
    ctx.restore();
  }
  function drawDog(ctx, cx, cy, s, now, rm) {
    var sh = rm ? 0 : Math.sin(now / 45) * s * 0.02;
    ctx.save();
    ctx.translate(cx + sh, cy);
    ctx.fillStyle = 'rgba(0,0,0,.35)';
    ctx.beginPath(); ctx.ellipse(s * 0.05, s * 0.08, s * 0.5, s * 0.32, 0, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#ece6da';
    ctx.beginPath(); ctx.ellipse(0, 0, s * 0.45, s * 0.28, -0.2, 0, Math.PI * 2); ctx.fill();
    ctx.beginPath(); ctx.arc(-s * 0.38, -s * 0.12, s * 0.18, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#c8c0b0';
    ctx.beginPath(); ctx.ellipse(-s * 0.48, -s * 0.24, s * 0.07, s * 0.11, -0.6, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#1a1410';
    ctx.beginPath(); ctx.arc(-s * 0.5, -s * 0.1, s * 0.03, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#ece6da'; ctx.lineWidth = Math.max(1.5, s / 8); ctx.lineCap = 'round';
    ctx.beginPath(); ctx.moveTo(s * 0.4, s * 0.05); ctx.quadraticCurveTo(s * 0.6, -s * 0.15, s * 0.5, -s * 0.3); ctx.stroke();
    ctx.restore();
  }
  function drawSleeper(ctx, cx, cy, T, i) {
    ctx.save();
    ctx.translate(cx + (i - 1) * T * 0.08, cy);
    ctx.rotate(i * 0.9 + 0.3);
    ctx.fillStyle = '#4a443a';
    ctx.beginPath(); ctx.ellipse(0, 0, T * 0.3, T * 0.15, 0, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = '#8a6e58';
    ctx.beginPath(); ctx.arc(-T * 0.28, 0, T * 0.09, 0, Math.PI * 2); ctx.fill();
    ctx.restore();
  }
  function drawEar(ctx, x, y, T) {
    ctx.save();
    ctx.translate(x, y);
    if (ROT) ctx.rotate(Math.PI / 2);
    ctx.globalAlpha = 0.75;
    ctx.strokeStyle = '#cfe6fa'; ctx.lineWidth = Math.max(1.5, T / 16); ctx.lineCap = 'round';
    ctx.beginPath();
    ctx.moveTo(-T * 0.1, -T * 0.05);
    ctx.bezierCurveTo(-T * 0.12, -T * 0.32, T * 0.2, -T * 0.32, T * 0.16, -T * 0.06);
    ctx.bezierCurveTo(T * 0.14, T * 0.08, T * 0.02, T * 0.06, T * 0.02, T * 0.2);
    ctx.stroke();
    ctx.restore();
  }
  function drawHiddenEye(ctx, x, y, T) {
    ctx.save();
    ctx.fillStyle = 'rgba(18,30,20,.85)';
    ctx.beginPath(); ctx.arc(x, y, T * 0.16, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = '#7fd08e'; ctx.lineWidth = Math.max(1.2, T / 24);
    ctx.beginPath(); ctx.moveTo(x - T * 0.1, y); ctx.quadraticCurveTo(x, y + T * 0.08, x + T * 0.1, y); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(x - T * 0.06, y + T * 0.03); ctx.lineTo(x - T * 0.08, y + T * 0.07); ctx.moveTo(x, y + T * 0.05); ctx.lineTo(x, y + T * 0.09); ctx.moveTo(x + T * 0.06, y + T * 0.03); ctx.lineTo(x + T * 0.08, y + T * 0.07); ctx.stroke();
    ctx.restore();
  }
  function drawGlint(ctx, x, y, T, now) {
    var p = 0.6 + 0.4 * Math.sin(now / 120);
    ctx.save();
    ctx.translate(x, y);
    ctx.fillStyle = 'rgba(235,240,255,' + p + ')';
    var s = T * 0.22 * p;
    ctx.beginPath(); ctx.moveTo(0, -s); ctx.lineTo(s * 0.18, -s * 0.18); ctx.lineTo(s, 0); ctx.lineTo(s * 0.18, s * 0.18);
    ctx.lineTo(0, s); ctx.lineTo(-s * 0.18, s * 0.18); ctx.lineTo(-s, 0); ctx.lineTo(-s * 0.18, -s * 0.18); ctx.closePath(); ctx.fill();
    ctx.fillStyle = '#c8ccd8';
    ctx.beginPath(); ctx.arc(0, 0, T * 0.05, 0, Math.PI * 2); ctx.fill();
    ctx.restore();
  }
  function drawAlertIcon(ctx, x, y, T, ch, t, rm) {
    var pop = rm ? 1 : Math.min(1, t / 160);
    var b = rm ? 0 : Math.sin(t / 120) * T * 0.03;
    ctx.save();
    ctx.translate(x, y + b);
    if (ROT) ctx.rotate(Math.PI / 2);
    ctx.scale(pop, pop);
    ctx.fillStyle = ch === '!' ? '#c42a1e' : '#e8b630';
    ctx.strokeStyle = 'rgba(0,0,0,.7)'; ctx.lineWidth = 2;
    ctx.beginPath(); ctx.arc(0, 0, T * 0.2, 0, Math.PI * 2); ctx.fill(); ctx.stroke();
    ctx.fillStyle = ch === '!' ? '#fff' : '#2a1a00';
    ctx.font = '800 ' + Math.round(T * 0.3) + 'px system-ui, sans-serif';
    ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
    ctx.fillText(ch, 0, T * 0.015);
    ctx.restore();
  }

  /* A top-down figure facing angle `a` (0 = east). look: palette; opts: lantern, player, sitting, talk. */
  function drawFigure(ctx, x, y, a, T, look, opts) {
    opts = opts || {};
    look = look || KIND_LOOK.saxon_guard;
    var s = T * 1.22 * (look.small || 1) * (look.big || 1);
    ctx.save();
    ctx.translate(x, y);
    // shadow
    ctx.fillStyle = 'rgba(0,0,0,.45)';
    ctx.beginPath(); ctx.ellipse(s * 0.04, s * 0.06, s * 0.3, s * 0.3, 0, 0, Math.PI * 2); ctx.fill();
    ctx.rotate(a);
    if (opts.sitting) ctx.scale(0.9, 0.9);
    // weapon behind/right side
    if (look.weapon === 'spear') {
      ctx.strokeStyle = '#6a5034'; ctx.lineWidth = Math.max(1.5, s / 22);
      ctx.beginPath(); ctx.moveTo(-s * 0.3, s * 0.22); ctx.lineTo(s * 0.52, s * 0.22); ctx.stroke();
      ctx.fillStyle = '#b8bcc4';
      ctx.beginPath(); ctx.moveTo(s * 0.62, s * 0.22); ctx.lineTo(s * 0.48, s * 0.17); ctx.lineTo(s * 0.48, s * 0.27); ctx.closePath(); ctx.fill();
    } else if (look.weapon === 'axe') {
      ctx.strokeStyle = '#5a4128'; ctx.lineWidth = Math.max(1.5, s / 20);
      ctx.beginPath(); ctx.moveTo(-s * 0.05, s * 0.26); ctx.lineTo(s * 0.34, s * 0.26); ctx.stroke();
      ctx.fillStyle = '#a8acb4';
      ctx.beginPath(); ctx.moveTo(s * 0.3, s * 0.26); ctx.lineTo(s * 0.4, s * 0.14); ctx.lineTo(s * 0.42, s * 0.36); ctx.closePath(); ctx.fill();
    } else if (look.weapon === 'cup') {
      ctx.fillStyle = '#8a6a40';
      ctx.fillRect(s * 0.12, s * 0.18, s * 0.12, s * 0.12);
    }
    // body / cloak (shoulders across the facing direction)
    ctx.fillStyle = look.cloak;
    ctx.beginPath(); ctx.ellipse(-s * 0.03, 0, s * 0.17, s * 0.29, 0, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = 'rgba(0,0,0,.7)'; ctx.lineWidth = Math.max(1.5, s / 18);
    ctx.stroke();
    ctx.strokeStyle = look.trim; ctx.lineWidth = Math.max(1, s / 32);
    ctx.stroke();
    // hands
    ctx.fillStyle = look.head;
    ctx.beginPath(); ctx.arc(s * 0.12, s * 0.24, s * 0.05, 0, Math.PI * 2); ctx.arc(s * 0.12, -s * 0.24, s * 0.05, 0, Math.PI * 2); ctx.fill();
    if (look.pelt) {
      ctx.fillStyle = '#8a8070';
      ctx.beginPath(); ctx.ellipse(-s * 0.08, 0, s * 0.12, s * 0.3, 0, 0, Math.PI * 2); ctx.fill();
      ctx.strokeStyle = 'rgba(40,36,30,.5)'; ctx.lineWidth = 1;
      for (var pi = -2; pi <= 2; pi++) { ctx.beginPath(); ctx.moveTo(-s * 0.16, pi * s * 0.1); ctx.lineTo(-s * 0.02, pi * s * 0.1 + s * 0.02); ctx.stroke(); }
    }
    // shield on the left arm
    if (look.shield) {
      ctx.fillStyle = look.shield;
      ctx.beginPath(); ctx.arc(s * 0.08, -s * 0.28, s * 0.17, 0, Math.PI * 2); ctx.fill();
      ctx.strokeStyle = '#2a2420'; ctx.lineWidth = Math.max(1, s / 26); ctx.stroke();
      ctx.fillStyle = '#9a9aa2'; ctx.beginPath(); ctx.arc(s * 0.08, -s * 0.28, s * 0.045, 0, Math.PI * 2); ctx.fill();
    }
    // lantern in the right hand
    if (opts.lantern) {
      ctx.fillStyle = '#ffd27a';
      ctx.beginPath(); ctx.arc(s * 0.2, s * 0.3, s * 0.08, 0, Math.PI * 2); ctx.fill();
      ctx.strokeStyle = '#2a2420'; ctx.lineWidth = 1; ctx.stroke();
    }
    // chain (Cenwulf)
    if (look.chain) {
      ctx.strokeStyle = '#8a8a92'; ctx.lineWidth = Math.max(1, s / 28); ctx.setLineDash([2, 2]);
      ctx.beginPath(); ctx.moveTo(s * 0.02, 0); ctx.quadraticCurveTo(-s * 0.25, s * 0.15, -s * 0.4, s * 0.05); ctx.stroke();
      ctx.setLineDash([]);
    }
    // head
    var hx = s * 0.06 + (opts.talk ? opts.talk * s * 0.02 : 0);
    if (look.hood) {
      ctx.fillStyle = look.cloak;
      ctx.beginPath(); ctx.arc(hx, 0, s * 0.15, 0, Math.PI * 2); ctx.fill();
      ctx.strokeStyle = look.trim; ctx.lineWidth = Math.max(1, s / 28); ctx.stroke();
      ctx.fillStyle = '#050405';
      ctx.beginPath(); ctx.arc(hx + s * 0.07, 0, s * 0.07, -1.2, 1.2); ctx.fill();
    } else {
      ctx.fillStyle = look.helm ? look.head : look.hair;
      ctx.beginPath(); ctx.arc(hx, 0, s * 0.14, 0, Math.PI * 2); ctx.fill();
      ctx.strokeStyle = 'rgba(0,0,0,.6)'; ctx.lineWidth = Math.max(1, s / 30); ctx.stroke();
      if (look.helm) {
        ctx.strokeStyle = 'rgba(30,30,34,.7)'; ctx.lineWidth = Math.max(1, s / 30);
        ctx.beginPath(); ctx.moveTo(hx - s * 0.12, 0); ctx.lineTo(hx + s * 0.12, 0); ctx.stroke();
        ctx.fillStyle = 'rgba(255,255,255,.25)';
        ctx.beginPath(); ctx.arc(hx - s * 0.03, -s * 0.04, s * 0.05, 0, Math.PI * 2); ctx.fill();
      } else {
        // face toward the front
        ctx.fillStyle = look.head;
        ctx.beginPath(); ctx.arc(hx + s * 0.05, 0, s * 0.09, -1.3, 1.3); ctx.fill();
      }
    }
    // player marker: a small nose-wedge to show facing clearly
    if (opts.player) {
      ctx.fillStyle = 'rgba(240,210,140,.95)';
      ctx.beginPath(); ctx.moveTo(s * 0.36, 0); ctx.lineTo(s * 0.26, -s * 0.06); ctx.lineTo(s * 0.26, s * 0.06); ctx.closePath(); ctx.fill();
    }
    ctx.restore();
  }

  /* ======================================================================== API */
  function validResults(cfg) {
    return cfg && cfg.mission === 'pro_yard' ? ['success'] : ['success', 'partial', 'caught'];
  }

  var Stealth = {
    MISSIONS: MISSIONS,
    _engine: ENGINE,
    active: null,
    lastResult: null,
    fast: false,        // tests: shorten all animation delays
    skipIntro: false,   // tests: skip the how-to-play and briefing panels

    start: function (config) {
      var cfg = {};
      config = config || {};
      for (var k in config) if (own(config, k)) cfg[k] = config[k];
      if (!MISSIONS[cfg.mission]) {
        if (Game.Debug && Game.Debug.errors) Game.Debug.errors.push('Stealth.start: unknown mission "' + cfg.mission + '", using pro_yard');
        cfg.mission = 'pro_yard';
      }
      var valid = validResults(cfg);
      var auto = Game.Debug && Game.Debug.autoResolve;
      if (auto) {
        var r = valid.indexOf(auto) >= 0 ? auto : valid[0];
        var total = MISSIONS[cfg.mission].listening ? ((Array.isArray(cfg.lines) && cfg.lines.length) || MISSIONS[cfg.mission].defaultLines.length) : 0;
        var heard = r === 'success' ? total : r === 'partial' ? Math.min(total, Math.max(2, Math.ceil(total / 2))) : 0;
        Stealth.lastResult = { result: r, linesHeard: heard, auto: true };
        return Promise.resolve({ result: r, linesHeard: heard });
      }
      if (Stealth.active) { try { Stealth.active.close(valid[0]); } catch (e) { /* ignore */ } }
      return new Promise(function (res) {
        try {
          Stealth.active = new View(cfg, res);
        } catch (e) {
          if (Game.Debug && Game.Debug.errors) Game.Debug.errors.push('Stealth.start: ' + (e && e.message));
          if (window.console) console.error(e);
          res({ result: valid[0], linesHeard: 0 });
        }
      });
    },

    /* Test hook: perform an action on the running mission ('up','down','left','right',
     * 'wait','use', or 'RUP' etc. for a running move). Returns true if a turn was taken. */
    act: function (name) {
      var v = Stealth.active;
      if (!v) return false;
      var a;
      if (name === 'wait') a = { wait: true };
      else if (name === 'use') a = { use: true };
      else if (/^R(UP|DOWN|LEFT|RIGHT)$/.test(name)) a = { move: name.slice(1).toLowerCase(), run: true };
      else a = { move: name, run: false };
      a.map = true;
      var before = v.sim.turn;
      v.input(a);
      return v.sim.turn !== before;
    }
  };

  Game.Stealth = Stealth;
})();
