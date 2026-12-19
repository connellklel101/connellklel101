/* The Wolf of Two Bloods — Game.Debug
 * Error collection, execution trace, automation switches for tests, a static validator
 * for all registered scenes, and the ?debug=1 developer panel.
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;
  var U = Game.util;
  var el = U.el;

  var CANON_BG = ['title', 'black', 'memory_flash', 'haldwick_hall_feast', 'haldwick_yard_night',
    'haldwick_hall_burning', 'haldwick_exterior_burning', 'longship_sea_night', 'longship_sea_day',
    'training_yard', 'burning_farmstead', 'sigtrygg_hall_yule', 'holmgang_dawn', 'steading_winter',
    'steading_spring', 'monastery_dawn', 'monastery_chapel', 'monastery_archive', 'slave_pen_night',
    'forest_night', 'jorvik_thing', 'jorvik_night_ruins', 'army_march', 'ashby_ford',
    'battlefield_aftermath', 'sacred_grove', 'forest_winter_hunt', 'haldwick_cliffs',
    'fishing_hut', 'border_village'];
  var CANON_FX = ['none', 'embers', 'snow', 'rain', 'smoke', 'ash', 'fog', 'sparks', 'dust'];
  var CAMERAS = ['static', 'zoomIn', 'zoomOut', 'panLeft', 'panRight', 'shake', 'drift'];
  var MOODS = ['neutral', 'angry', 'smile', 'sad', 'hurt', 'shock'];
  var FADES = ['in', 'out', 'black', 'white', 'red'];
  var DETAILS = ['ring', 'scar', 'charter', 'eyes'];

  var Debug = {
    errors: [],
    warnings: [],
    lint: [],            // heuristic notes from the last validate() (not problems)
    visited: {},         // scene id -> times entered (never capped; tests read it for coverage)
    nodeCount: 0,        // nodes executed since the page loaded (tests use it as a budget)
    trace: [],
    autoResolve: null,
    autoChoose: null,
    instant: false,
    endReached: null,
    autoVisited: {},
    stopAt: null,        // scene id: on entering it, instant/autoChoose/autoResolve switch off
    CANON_BG: CANON_BG,

    seed: function (n) { U.seed(n); },

    /* Record an error. quiet = do not show the banner. */
    error: function (msg, quiet, err) {
      msg = String(msg);
      Debug.errors.push(msg);
      if (Debug.errors.length > 500) Debug.errors.shift();
      if (window.console && console.error) console.error('[WotB] ' + msg, err || '');
      if (!quiet && Game.UI && Game.UI.errorBanner) {
        try { Game.UI.errorBanner(msg); } catch (e) { /* ignore */ }
      }
      if (panelRefresh) panelRefresh();
    },

    /* Convenience for tests: run everything automatically. */
    autoplay: function (opts) {
      opts = opts || {};
      Debug.instant = opts.instant !== false;
      Debug.autoChoose = opts.choose || 'first';
      Debug.autoResolve = opts.resolve || 'win';
      if (opts.seed !== undefined) Debug.seed(opts.seed);
    },

    validate: function () {
      var problems = [];
      var scenes = Game.Scenes || {};
      var chars = Game.Characters || {};
      var bgs = (Game.Art && Array.isArray(Game.Art.backgrounds) && Game.Art.backgrounds.length) ? Game.Art.backgrounds : CANON_BG;
      var fxs = (Game.Art && Array.isArray(Game.Art.fxList) && Game.Art.fxList.length) ? Game.Art.fxList : CANON_FX;
      var types = Game.Runner ? Game.Runner.NODE_TYPES : [];
      var EFFECT_KEYS = Game.State.EFFECT_KEYS;
      var COND_KEYS = Game.State.COND_KEYS;

      function p(where, msg) { problems.push(where + ': ' + msg); }
      function sceneExists(id) { return id === '@hub' || Object.prototype.hasOwnProperty.call(scenes, id); }
      function charOK(id) { return id === 'player' || id === 'narrator' || Object.keys(chars).indexOf(id) >= 0; }
      function checkBg(where, bg, fx, camera) {
        if (bg !== undefined && bgs.indexOf(bg) < 0) p(where, 'unknown bg "' + bg + '"');
        if (fx !== undefined && fxs.indexOf(fx) < 0) p(where, 'unknown fx "' + fx + '"');
        if (camera !== undefined && CAMERAS.indexOf(camera) < 0) p(where, 'unknown camera "' + camera + '"');
      }
      function checkTarget(where, id) {
        if (typeof id !== 'string' || !id) p(where, 'missing scene target');
        else if (!sceneExists(id)) p(where, 'target scene "' + id + '" does not exist');
      }
      function checkCond(where, c) {
        if (c === undefined || c === null || typeof c === 'function' || typeof c === 'boolean') return;
        if (typeof c === 'string') { noteFlagRead(where, c); return; }
        if (!U.isObj(c)) { p(where, 'condition must be an object or function'); return; }
        Object.keys(c).forEach(function (k) {
          if (COND_KEYS.indexOf(k) < 0) p(where, 'unknown condition key "' + k + '"');
        });
        ['flag', 'notFlag'].forEach(function (k) {
          if (c[k] !== undefined) [].concat(c[k]).forEach(function (f) { noteFlagRead(where, f); });
        });
        ['item', 'notItem'].forEach(function (k) {
          if (c[k] !== undefined) [].concat(c[k]).forEach(function (it) { checkItem(where, it); });
        });
        ['min', 'max'].forEach(function (k) {
          if (c[k] === undefined) return;
          if (!U.isObj(c[k])) { p(where, k + ' must be an object'); return; }
          Object.keys(c[k]).forEach(function (vk) {
            if (!Game.State.isValueKey(vk)) p(where, 'unknown ' + k + ' key "' + vk + '"');
            if (/^flag_/.test(vk)) noteFlagRead(where, vk.slice(5));
            if (/^bond_/.test(vk) && BOND_KEYS.indexOf(vk.slice(5)) < 0) p(where, 'unknown bond "' + vk + '"');
            if (/^trust_/.test(vk) && TRUST_KEYS.indexOf(vk.slice(6)) < 0) p(where, 'unknown trust "' + vk + '"');
            if (typeof c[k][vk] !== 'number') p(where, k + '.' + vk + ' must be a number');
          });
        });
        if (c.any !== undefined) {
          if (!Array.isArray(c.any)) p(where, 'any must be an array');
          else c.any.forEach(function (x, i) { checkCond(where + '.any' + i, x); });
        }
        if (c.all !== undefined) {
          if (!Array.isArray(c.all)) p(where, 'all must be an array');
          else c.all.forEach(function (x, i) { checkCond(where + '.all' + i, x); });
        }
        if (c.not !== undefined) checkCond(where + '.not', c.not);
      }
      function checkEffects(where, fx) {
        if (fx === undefined) return;
        if (!U.isObj(fx)) { p(where, 'effects must be an object'); return; }
        Object.keys(fx).forEach(function (k) {
          if (EFFECT_KEYS.indexOf(k) < 0) p(where, 'unknown effects key "' + k + '"');
        });
        ['kin', 'army', 'crown', 'church', 'folk', 'name', 'oath', 'silver', 'hp', 'xp'].forEach(function (k) {
          if (fx[k] !== undefined && typeof fx[k] !== 'number') p(where, 'effects.' + k + ' must be a number');
        });
        if (fx.codex !== undefined) {
          (Array.isArray(fx.codex) ? fx.codex : [fx.codex]).forEach(function (id) {
            if (Object.keys(chars).indexOf(id) < 0) p(where, 'codex id "' + id + '" is not a character');
          });
        }
        if (fx.flag !== undefined) [].concat(fx.flag).forEach(function (f) { noteFlagSet(where, f); });
        if (fx.unflag !== undefined) [].concat(fx.unflag).forEach(function (f) { noteFlagSet(where, f); });
        if (fx.flags !== undefined) {
          if (!U.isObj(fx.flags)) p(where, 'effects.flags must be an object');
          else Object.keys(fx.flags).forEach(function (f) { noteFlagSet(where, f); });
        }
        ['item', 'removeItem'].forEach(function (k) {
          if (fx[k] !== undefined) [].concat(fx[k]).forEach(function (it) { checkItem(where, it); });
        });
        [['bond', BOND_KEYS], ['trust', TRUST_KEYS]].forEach(function (pair) {
          var v = fx[pair[0]];
          if (v === undefined) return;
          if (!U.isObj(v)) { p(where, 'effects.' + pair[0] + ' must be an object'); return; }
          Object.keys(v).forEach(function (bk) {
            if (pair[1].indexOf(bk) < 0) p(where, 'unknown ' + pair[0] + ' key "' + bk + '"');
            if (typeof v[bk] !== 'number') p(where, pair[0] + '.' + bk + ' must be a number');
          });
        });
        if (fx.playerName !== undefined && (typeof fx.playerName !== 'string' || !fx.playerName)) p(where, 'playerName must be a non-empty string');
        if (U.isObj(fx.quest)) checkKeys(where, fx.quest, QUEST_FIELDS, 'quest');
        if (fx.quest !== undefined && (!U.isObj(fx.quest) || !fx.quest.id)) p(where, 'quest needs an id');
        if (fx.quest && fx.quest.status && ['active', 'done', 'failed'].indexOf(fx.quest.status) < 0) p(where, 'quest status "' + fx.quest.status + '" is invalid');
        if (fx.playerAge !== undefined && ['child', 'teen', 'adult'].indexOf(fx.playerAge) < 0) p(where, 'invalid playerAge "' + fx.playerAge + '"');
        if (fx.weapon !== undefined && Game.State.WEAPONS.indexOf(fx.weapon) < 0) p(where, 'invalid weapon "' + fx.weapon + '"');
      }
      function checkSpeaker(where, who, mood) {
        if (who !== undefined && !charOK(who)) p(where, 'unknown speaker "' + who + '"');
        if (mood !== undefined && MOODS.indexOf(mood) < 0) p(where, 'unknown mood "' + mood + '"');
      }

      /* ---- schema: every field a node / option / shot may carry (typos are problems) ---- */
      var NODE_FIELDS = {
        chapter: ['act', 'title', 'subtitle', 'place', 'year'],
        bg: ['bg', 'fx', 'camera'],
        ambient: ['name'], music: ['name'], sfx: ['name'],
        cutscene: ['shots'],
        narrate: ['text'],
        say: ['who', 'text', 'mood', 'name', 'lang'],
        think: ['text', 'mood'],
        choice: ['prompt', 'options', 'timer'],
        'if': ['cond', 'then', 'else'],
        effects: ['effects'],
        'goto': ['scene'],
        hub: ['id', 'title', 'text', 'bg', 'fx', 'camera', 'options', 'continue'],
        combat: ['config', 'branches'], shieldwall: ['config', 'branches'], stealth: ['config', 'branches'],
        wait: ['ms'],
        save: [],
        end: ['title', 'text', 'summary', 'next', 'replay']
      };
      var OPTION_FIELDS = ['text', 'effects', 'then', 'goto', 'if', 'requires', 'requiresText', 'hint', 'default'];
      var HUBOPT_FIELDS = ['text', 'scene', 'if', 'done', 'tag', 'desc'];
      var CONTINUE_FIELDS = ['text', 'scene', 'confirm'];
      var SHOT_FIELDS = ['bg', 'fx', 'camera', 'caption', 'who', 'name', 'text', 'mood', 'lang', 'duration', 'fade', 'sfx', 'ambient', 'music', 'closeup'];
      var CLOSEUP_FIELDS = ['id', 'mood', 'detail'];
      var QUEST_FIELDS = ['id', 'title', 'status', 'text'];
      var CONFIG_FIELDS = {
        combat: ['mode', 'enemies', 'title', 'bg', 'firstBlood', 'shields', 'allowYield', 'loseMode', 'tutorial', 'allies'],
        shieldwall: ['mission', 'title', 'bg', 'tutorial', 'allies'],
        stealth: ['mission', 'title', 'bg', 'lines', 'armour']
      };
      var MISSIONS = {
        shieldwall: ['training', 'ashby_ridge'],
        stealth: ['pro_yard', 'ch3_free_cenwulf', 'ch4_bathhouse', 'sq_haldwick_cliffs']
      };
      var ROSTER = ['sigtrygg_training', 'bjarki', 'bjarki_brother', 'fyrdman', 'saxon_spearman', 'saxon_thegn',
        'raider', 'berserker', 'boar', 'wolf', 'pict_warrior'];
      if (Game.Combat && U.isObj(Game.Combat.ENEMIES)) ROSTER = Object.keys(Game.Combat.ENEMIES);
      var AU = Game.Audio || {};
      var AUDIO_LISTS = {
        sfx: Array.isArray(AU.sfxList) ? AU.sfxList : null,
        music: Array.isArray(AU.musicList) ? AU.musicList : null,
        ambient: Array.isArray(AU.ambientList) ? AU.ambientList : null
      };
      var BOND_KEYS = ['eydis', 'leofrun', 'sigtrygg'];
      var TRUST_KEYS = ['wynstan', 'cenwulf'];
      /* §13 canonical flags; any other flag set by content must carry a file prefix. */
      var CANON_FLAGS = ['scar_given', 'name_said', 'stayed_silent', 'spat_at_sigtrygg', 'spared_saxon_boy',
        'killed_saxon_boy', 'bjarki_dead', 'bjarki_spared', 'lost_to_bjarki', 'yielded_to_bjarki', 'monks_freed',
        'monastery_burned', 'wynstan_thrall', 'wynstan_joined', 'searched_archive', 'met_cenwulf', 'cenwulf_freed',
        'cenwulf_bought', 'cenwulf_sold', 'knows_leofrun_alive', 'argued_for_war', 'argued_against_war',
        'knows_osric_traitor', 'heard_finish_it', 'eydis_saw_betrayal', 'captured_by_beornoth', 'thor_hammer_given',
        'horse_sacrificed', 'eydis_romance'];
      var FLAG_PREFIX = /^(pro|ch[1-9]|hub|sq|act[1-9])_/;
      /* Flags the mini-game modules set themselves (never through Effects). */
      var MODULE_FLAGS = ['combat_tutorial_seen', 'combat_holmgang_seen', 'shieldwall_tutorial_seen', 'stealth_tutorial_seen'];
      var flagsSet = {}, flagsRead = {};
      var lint = [];
      var curScene = null;

      function checkKeys(where, obj, allowed, label) {
        if (!U.isObj(obj)) return;
        Object.keys(obj).forEach(function (k) {
          if (k === 't') return;
          if (allowed.indexOf(k) < 0) p(where, 'unknown ' + label + ' field "' + k + '"');
        });
      }
      function checkAudio(where, kind, name) {
        if (name === undefined) return;
        if (typeof name !== 'string' || !name) { p(where, kind + ' name must be a string'); return; }
        var list = AUDIO_LISTS[kind];
        if (list && list.indexOf(name) < 0) p(where, 'unknown ' + kind + ' "' + name + '"');
      }
      function checkItem(where, id) {
        if (typeof id !== 'string' || !id) { p(where, 'item id must be a string'); return; }
        if (!Object.prototype.hasOwnProperty.call(Game.State.ITEMS, id)) p(where, 'item "' + id + '" has no entry in Game.State.ITEMS');
      }
      function noteFlagSet(where, name) {
        if (typeof name !== 'string' || !name) { p(where, 'flag name must be a string'); return; }
        if (!flagsSet[name]) flagsSet[name] = where;
        if (CANON_FLAGS.indexOf(name) < 0 && !FLAG_PREFIX.test(name)) p(where, 'flag "' + name + '" is neither canonical (ENGINE §13) nor file-prefixed');
      }
      function noteFlagRead(where, name) {
        if (typeof name !== 'string' || !name) { p(where, 'flag name must be a string'); return; }
        if (!flagsRead[name]) flagsRead[name] = where;
      }

      /* Does control certainly leave this node list (goto/hub/end on every path)? */
      function terminates(nodes) {
        if (!Array.isArray(nodes)) return false;
        for (var i = 0; i < nodes.length; i++) if (nodeTerminates(nodes[i])) return true;
        return false;
      }
      function nodeTerminates(n) {
        if (!n || typeof n !== 'object') return false;
        if (n.t === 'goto' || n.t === 'hub' || n.t === 'end') return true;
        if (n.t === 'if') return terminates(n.then) && Array.isArray(n.else) && terminates(n.else);
        if (n.t === 'choice') {
          var opts = n.options || [];
          if (!opts.length) return false;
          return opts.every(function (o) { return !!o.goto || terminates(o.then); });
        }
        if (n.t === 'combat' || n.t === 'shieldwall' || n.t === 'stealth') {
          var res = Game.Runner.miniResults(n.t, n.config || {});
          return res.every(function (r) { return n.branches && terminates(n.branches[r]); });
        }
        return false;
      }

      function walk(nodes, where) {
        if (!Array.isArray(nodes)) { p(where, 'node list must be an array'); return; }
        nodes.forEach(function (n, i) {
          var w = where + ':' + i;
          if (!n || typeof n !== 'object') { p(w, 'node is not an object'); return; }
          if (types.indexOf(n.t) < 0) { p(w, 'unknown node type "' + n.t + '"'); return; }
          if (NODE_FIELDS[n.t]) checkKeys(w, n, NODE_FIELDS[n.t], n.t);
          /* Dead code after a node that always transfers control. A single trailing goto is
           * allowed as a safety net (it catches a mini-game result with no branch). */
          if (i < nodes.length - 1 && nodeTerminates(n)) {
            var rest = nodes.slice(i + 1);
            if (!(rest.length === 1 && rest[0] && rest[0].t === 'goto')) p(w, 'nodes after this ' + n.t + ' can never run (dead code)');
          }
          switch (n.t) {
            case 'chapter':
              if (!n.title) p(w, 'chapter needs a title');
              break;
            case 'bg':
              if (!n.bg) p(w, 'bg node needs bg');
              checkBg(w, n.bg, n.fx, n.camera);
              break;
            case 'ambient': case 'music': case 'sfx':
              if (!n.name) p(w, n.t + ' node needs name');
              else checkAudio(w, n.t, n.name);
              break;
            case 'cutscene':
              if (!Array.isArray(n.shots) || !n.shots.length) p(w, 'cutscene needs shots');
              else n.shots.forEach(function (s, si) {
                var sw = w + '.shot' + si;
                if (!U.isObj(s)) { p(sw, 'shot must be an object'); return; }
                checkKeys(sw, s, SHOT_FIELDS, 'shot');
                checkBg(sw, s.bg, s.fx, s.camera);
                checkAudio(sw, 'sfx', s.sfx); checkAudio(sw, 'music', s.music); checkAudio(sw, 'ambient', s.ambient);
                if (s.lang !== undefined && s.lang !== 'norse' && s.lang !== 'english') p(sw, 'lang must be norse or english');
                if (s.duration !== undefined && (typeof s.duration !== 'number' || s.duration <= 0)) p(sw, 'duration must be a positive number');
                if (!s.caption && !s.text && !s.closeup && !s.bg && !s.fade) p(sw, 'shot shows nothing (no bg, caption, text, closeup or fade)');
                if (s.closeup) checkKeys(sw + '.closeup', s.closeup, CLOSEUP_FIELDS, 'closeup');
                if (s.who !== undefined) checkSpeaker(sw, s.who, s.mood);
                if (s.fade !== undefined && FADES.indexOf(s.fade) < 0) p(sw, 'unknown fade "' + s.fade + '"');
                if (s.closeup) {
                  if (!charOK(s.closeup.id)) p(sw, 'unknown closeup id "' + s.closeup.id + '"');
                  if (s.closeup.detail !== undefined && DETAILS.indexOf(s.closeup.detail) < 0) p(sw, 'unknown closeup detail "' + s.closeup.detail + '"');
                  if (s.closeup.mood !== undefined && MOODS.indexOf(s.closeup.mood) < 0) p(sw, 'unknown closeup mood "' + s.closeup.mood + '"');
                }
                if (s.text && !s.who) p(sw, 'shot has text but no who');
              });
              break;
            case 'narrate': case 'think':
              if (typeof n.text !== 'string') p(w, n.t + ' needs text');
              break;
            case 'say':
              if (typeof n.text !== 'string') p(w, 'say needs text');
              if (!n.who) p(w, 'say needs who');
              checkSpeaker(w, n.who, n.mood);
              if (n.lang !== undefined && n.lang !== 'norse' && n.lang !== 'english') p(w, 'lang must be norse or english');
              if (typeof n.text === 'string' && n.text.length > 400) p(w, 'line longer than 400 characters; split it');
              break;
            case 'choice':
              if (!Array.isArray(n.options) || !n.options.length) { p(w, 'choice needs options'); break; }
              if (n.timer !== undefined && (typeof n.timer !== 'number' || n.timer <= 0)) p(w, 'timer must be a positive number of seconds');
              if (n.timer !== undefined && !(n.options.some(function (o) { return o.default; }))) p(w, 'timed choice has no default option');
              if (n.options.filter(function (o) { return o && o.default; }).length > 1) p(w, 'choice has more than one default option');
              if (n.timer !== undefined && n.options.some(function (o) { return o && o.default && (o.if !== undefined || o.requires !== undefined); })) p(w, 'the default option of a timed choice must not be conditional');
              /* Heuristic only (conditions may be complementary): recorded as a warning. */
              if (n.options.every(function (o) { return o && (o.if !== undefined || o.requires !== undefined); })) lint.push(w + ': every option is conditional; check that one always passes');
              n.options.forEach(function (o, oi) {
                var ow = w + '.opt' + oi;
                if (!U.isObj(o)) { p(ow, 'option must be an object'); return; }
                checkKeys(ow, o, OPTION_FIELDS, 'option');
                if (!o.text) p(ow, 'option needs text');
                if (o.requires !== undefined && !o.requiresText) p(ow, 'locked option (requires) needs requiresText');
                checkEffects(ow, o.effects);
                checkCond(ow + '.if', o.if);
                checkCond(ow + '.requires', o.requires);
                if (o.goto !== undefined) checkTarget(ow, o.goto);
                if (o.then !== undefined) walk(o.then, ow + '.then');
              });
              break;
            case 'if':
              checkCond(w + '.cond', n.cond);
              if (n.cond === undefined) p(w, 'if needs cond');
              if (!Array.isArray(n.then)) p(w, 'if needs a then array');
              else walk(n.then, w + '.then');
              if (n.else !== undefined) walk(n.else, w + '.else');
              break;
            case 'effects':
              if (n.effects === undefined) p(w, 'effects node needs effects');
              checkEffects(w, n.effects);
              break;
            case 'goto':
              checkTarget(w, n.scene);
              break;
            case 'hub':
              if (!n.id) p(w, 'hub needs id');
              else if (n.id !== curScene) p(w, 'hub id "' + n.id + '" must equal its scene id "' + curScene + '" (goto @hub returns to the scene)');
              if (!n.title) p(w, 'hub needs a title');
              if (!n.bg) p(w, 'hub needs bg');
              else checkBg(w, n.bg, n.fx, n.camera);
              if (!Array.isArray(n.options)) p(w, 'hub needs an options array');
              (n.options || []).forEach(function (o, oi) {
                var hw = w + '.opt' + oi;
                if (!U.isObj(o)) { p(hw, 'hub option must be an object'); return; }
                checkKeys(hw, o, HUBOPT_FIELDS, 'hub option');
                if (!o.text) p(hw, 'hub option needs text');
                checkTarget(hw, o.scene);
                checkCond(hw + '.if', o.if);
                if (o.done !== undefined) {
                  if (typeof o.done !== 'string') p(hw, 'done must be a flag name');
                  else noteFlagRead(hw, o.done);
                }
              });
              if (!n.continue || !n.continue.scene) p(w, 'hub needs continue.scene');
              else {
                checkKeys(w + '.continue', n.continue, CONTINUE_FIELDS, 'continue');
                checkTarget(w + '.continue', n.continue.scene);
                if (!n.continue.text) p(w + '.continue', 'continue needs text');
              }
              break;
            case 'combat': case 'shieldwall': case 'stealth':
              if (!n.config) p(w, n.t + ' needs config');
              else {
                if (n.config.bg) checkBg(w, n.config.bg);
                checkKeys(w + '.config', n.config, CONFIG_FIELDS[n.t], n.t + ' config');
                if (MISSIONS[n.t] && MISSIONS[n.t].indexOf(n.config.mission) < 0) p(w, 'unknown ' + n.t + ' mission "' + n.config.mission + '"');
                if (n.t === 'combat') {
                  var cc = n.config;
                  if (['duel', 'holmgang', 'gauntlet', undefined].indexOf(cc.mode) < 0) p(w, 'unknown combat mode "' + cc.mode + '"');
                  if (['branch', 'retry', undefined].indexOf(cc.loseMode) < 0) p(w, 'unknown loseMode "' + cc.loseMode + '"');
                  if (!Array.isArray(cc.enemies) || !cc.enemies.length) p(w, 'combat needs a non-empty enemies array');
                  else cc.enemies.forEach(function (e, ei) {
                    var eid = typeof e === 'string' ? e : (e && e.id);
                    if (ROSTER.indexOf(eid) < 0) p(w, 'enemy ' + ei + ' "' + eid + '" is not in the combat roster');
                  });
                  if (cc.allies !== undefined && !Array.isArray(cc.allies)) p(w, 'combat allies must be an array of ids');
                }
                if (n.t === 'shieldwall' && n.config.allies !== undefined) {
                  if (!U.isObj(n.config.allies)) p(w, 'shieldwall allies must be an object like { eydis: true }');
                  else Object.keys(n.config.allies).forEach(function (a) { if (!charOK(a)) p(w, 'unknown ally "' + a + '"'); });
                }
                if (n.t === 'stealth') {
                  if (n.config.armour !== undefined && ['mail', 'wool'].indexOf(n.config.armour) < 0) p(w, 'armour must be mail or wool');
                  if (n.config.lines !== undefined) {
                    if (n.config.mission !== 'ch4_bathhouse') p(w, 'lines are only used by ch4_bathhouse');
                    if (!Array.isArray(n.config.lines)) p(w, 'lines must be an array');
                    else n.config.lines.forEach(function (ln, li) {
                      if (!ln || typeof ln.text !== 'string') p(w, 'line ' + li + ' needs text');
                      else checkSpeaker(w + '.line' + li, ln.who);
                    });
                  }
                }
              }
              if (n.branches) {
                var valid = n.t === 'combat' ? ['win', 'lose', 'yield'] : n.t === 'shieldwall' ? ['win', 'lose', 'betrayed'] : ['success', 'partial', 'caught'];
                Object.keys(n.branches).forEach(function (b) {
                  if (valid.indexOf(b) < 0) p(w, 'unknown branch "' + b + '"');
                  walk(n.branches[b], w + '.' + b);
                });
              }
              if (n.t === 'combat' && n.config && Array.isArray(n.config.allies)) {
                n.config.allies.forEach(function (a) { if (!charOK(a)) p(w, 'unknown ally "' + a + '"'); });
              }
              break;
            case 'wait':
              if (typeof n.ms !== 'number') p(w, 'wait needs ms');
              break;
            case 'end':
              if (!n.title) p(w, 'end needs a title');
              if (n.summary !== undefined && !Array.isArray(n.summary)) p(w, 'summary must be an array');
              (n.summary || []).forEach(function (s, si) {
                checkKeys(w + '.summary' + si, s, ['if', 'text'], 'summary');
                if (!s || typeof s.text !== 'string') p(w + '.summary' + si, 'summary line needs text');
                checkCond(w + '.summary' + si, s && s.if);
              });
              if (n.replay !== undefined && !scenes[n.replay] && !(Game.Chapters || []).some(function (c) { return c.id === n.replay; })) p(w, 'replay target "' + n.replay + '" is not a scene or chapter');
              break;
          }
        });
      }

      Object.keys(scenes).forEach(function (id) {
        var nodes = scenes[id];
        curScene = id;
        walk(nodes, id);
        if (Array.isArray(nodes) && !nodes.length) p(id, 'scene is empty');
        if (Array.isArray(nodes) && !terminates(nodes)) p(id, 'scene can end without goto/hub/end');
      });
      curScene = null;
      (Game.Chapters || []).forEach(function (c) {
        if (!c.id) p('chapter', 'chapter without id');
        if (!c.start || !scenes[c.start]) p('chapter ' + c.id, 'start scene "' + c.start + '" does not exist');
        if (typeof c.number !== 'number') p('chapter ' + c.id, 'chapter needs a number');
        if (!c.title) p('chapter ' + c.id, 'chapter needs a title');
      });
      /* A flag that is read but never set anywhere is almost always a typo. */
      Object.keys(flagsRead).forEach(function (f) {
        if (!flagsSet[f] && MODULE_FLAGS.indexOf(f) < 0) p(flagsRead[f], 'flag "' + f + '" is tested but never set by any scene');
      });
      /* Every scene must be reachable from a chapter start (or New Game). */
      var starts = ['pro_start'].concat((Game.Chapters || []).map(function (c) { return c.start; }));
      var reach = {};
      starts.forEach(function (s0) { Debug.reachable(s0).forEach(function (r) { reach[r] = true; }); });
      Object.keys(scenes).forEach(function (id) {
        if (!reach[id]) p(id, 'scene is unreachable from New Game or any chapter start');
      });
      Debug.lint = lint;
      return problems;
    },

    /* Every scene reachable from a start scene via goto/hub/option targets. */
    reachable: function (start) {
      var seen = {};
      var stack = [start || 'pro_start'];
      var scenes = Game.Scenes;
      function collect(nodes) {
        (nodes || []).forEach(function (n) {
          if (!n) return;
          if (n.t === 'goto' && n.scene !== '@hub') stack.push(n.scene);
          if (n.t === 'hub') {
            (n.options || []).forEach(function (o) { stack.push(o.scene); });
            if (n.continue) stack.push(n.continue.scene);
          }
          if (n.t === 'choice') (n.options || []).forEach(function (o) { if (o.goto && o.goto !== '@hub') stack.push(o.goto); collect(o.then); });
          if (n.t === 'if') { collect(n.then); collect(n.else); }
          if (n.branches) Object.keys(n.branches).forEach(function (k) { collect(n.branches[k]); });
        });
      }
      while (stack.length) {
        var id = stack.pop();
        if (seen[id] || !scenes[id]) continue;
        seen[id] = true;
        collect(scenes[id]);
      }
      return Object.keys(seen);
    }
  };

  /* Capture uncaught errors too. */
  window.addEventListener('error', function (e) {
    Debug.error('Uncaught: ' + (e && e.message) + (e && e.filename ? ' @ ' + String(e.filename).split('/').pop() + ':' + e.lineno : ''), true);
  });
  window.addEventListener('unhandledrejection', function (e) {
    Debug.error('Unhandled promise rejection: ' + (e && e.reason && (e.reason.message || e.reason)), true);
  });

  /* ------------------------------------------------------------------ ?debug=1 panel */
  var panelRefresh = null;

  Debug.initPanel = function () {
    if (U.queryParam('debug') !== '1' || document.querySelector('.debug-panel')) return;
    var root = document.getElementById('game') || document.body;
    var body = el('div', { class: 'dbg-body hidden' });
    var toggleBtn = U.button('DBG', function () { body.classList.toggle('hidden'); refresh(); }, { class: 'dbg-toggle', sound: false });
    var panel = el('div', { class: 'debug-panel' }, [toggleBtn, body]);
    panel.addEventListener('click', function (e) { e.stopPropagation(); });
    panel.addEventListener('keydown', function (e) { e.stopPropagation(); });
    root.appendChild(panel);

    function section(title) {
      var s = el('div', { class: 'dbg-sec' }, [el('div', { class: 'dbg-h', text: title })]);
      body.appendChild(s);
      return s;
    }

    // Jump to scene
    var s1 = section('Jump to scene');
    var sel = el('select', { class: 'dbg-select', 'aria-label': 'Scene' });
    var jump = U.button('Go', function () { if (sel.value) Game.Runner.start(sel.value); }, { class: 'dbg-btn', sound: false });
    s1.appendChild(el('div', { class: 'dbg-row' }, [sel, jump]));
    var chapSel = el('select', { class: 'dbg-select', 'aria-label': 'Chapter' });
    var chapGo = U.button('Start chapter', function () { if (chapSel.value) Game.Runner.startChapter(chapSel.value); }, { class: 'dbg-btn', sound: false });
    s1.appendChild(el('div', { class: 'dbg-row' }, [chapSel, chapGo]));

    // Factions
    var s2 = section('Standing');
    var facInputs = {};
    Game.State.FACTIONS.concat(['name', 'oath', 'silver', 'hp']).forEach(function (f) {
      var inp = el('input', { type: 'number', class: 'dbg-num', 'aria-label': f });
      inp.addEventListener('change', function () {
        var v = Number(inp.value) || 0;
        if (Game.State.FACTIONS.indexOf(f) >= 0) Game.state.factions[f] = U.clamp(v, -100, 100);
        else if (f === 'name') Game.state.name = U.clamp(v, -10, 10);
        else if (f === 'oath') Game.state.oath = U.clamp(v, 0, 5);
        else if (f === 'hp') Game.state.hp = U.clamp(v, 1, Game.state.maxHp);
        else Game.state[f] = Math.max(0, v);
        Game.UI.refreshHUD();
        refresh();
      });
      facInputs[f] = inp;
      s2.appendChild(el('label', { class: 'dbg-field' }, [el('span', { text: (Game.State.FACTION_NAMES[f] || f) }), inp]));
    });

    // Flags
    var s3 = section('Flags');
    var flagKey = el('input', { type: 'text', class: 'dbg-text', placeholder: 'flag name', 'aria-label': 'Flag name' });
    var flagVal = el('input', { type: 'text', class: 'dbg-text dbg-short', placeholder: 'true', 'aria-label': 'Flag value' });
    var flagSet = U.button('Set', function () {
      if (!flagKey.value) return;
      var raw = flagVal.value.trim();
      var v = raw === '' || raw === 'true' ? true : raw === 'false' ? false : isNaN(Number(raw)) ? raw : Number(raw);
      Game.state.flags[flagKey.value.trim()] = v;
      refresh();
    }, { class: 'dbg-btn', sound: false });
    s3.appendChild(el('div', { class: 'dbg-row' }, [flagKey, flagVal, flagSet]));
    var flagList = el('div', { class: 'dbg-flags' });
    s3.appendChild(flagList);

    // Automation
    var s4 = section('Automation');
    var instCb = el('input', { type: 'checkbox', 'aria-label': 'Instant' });
    instCb.addEventListener('change', function () { Debug.instant = instCb.checked; });
    var resSel = el('select', { class: 'dbg-select', 'aria-label': 'autoResolve' });
    ['', 'win', 'lose', 'yield', 'betrayed', 'success', 'partial', 'caught'].forEach(function (v) {
      resSel.appendChild(el('option', { value: v, text: v ? 'autoResolve: ' + v : 'autoResolve: off' }));
    });
    resSel.addEventListener('change', function () { Debug.autoResolve = resSel.value || null; });
    var chSel = el('select', { class: 'dbg-select', 'aria-label': 'autoChoose' });
    ['', 'first', 'last', 'random'].forEach(function (v) {
      chSel.appendChild(el('option', { value: v, text: v ? 'autoChoose: ' + v : 'autoChoose: off' }));
    });
    chSel.addEventListener('change', function () { Debug.autoChoose = chSel.value || null; });
    s4.appendChild(el('label', { class: 'dbg-field' }, [el('span', { text: 'Instant text' }), instCb]));
    s4.appendChild(el('div', { class: 'dbg-row' }, [resSel]));
    s4.appendChild(el('div', { class: 'dbg-row' }, [chSel]));

    // Validate + errors + trace
    var s5 = section('Checks');
    var out = el('pre', { class: 'dbg-out' });
    s5.appendChild(el('div', { class: 'dbg-row' }, [
      U.button('Validate', function () {
        var pr = Debug.validate();
        out.textContent = pr.length ? pr.length + ' problem(s):\n' + pr.join('\n') : 'All ' + Object.keys(Game.Scenes).length + ' scenes valid.';
      }, { class: 'dbg-btn', sound: false }),
      U.button('Errors', function () { out.textContent = Debug.errors.length ? Debug.errors.join('\n') : 'No errors.'; }, { class: 'dbg-btn', sound: false }),
      U.button('Trace', function () { out.textContent = Debug.trace.slice(-60).join('  '); }, { class: 'dbg-btn', sound: false }),
      U.button('State', function () { out.textContent = JSON.stringify(Object.assign({}, Game.state, { choicesLog: Game.state.choicesLog.length + ' entries' }), null, 1); }, { class: 'dbg-btn', sound: false })
    ]));
    s5.appendChild(out);
    var status = el('div', { class: 'dbg-status' });
    body.appendChild(status);

    function refresh() {
      if (body.classList.contains('hidden')) return;
      var cur = sel.value;
      U.clear(sel);
      Object.keys(Game.Scenes).sort().forEach(function (id) { sel.appendChild(el('option', { value: id, text: id })); });
      if (cur) sel.value = cur;
      var cc = chapSel.value;
      U.clear(chapSel);
      Game.Chapters.forEach(function (c) { chapSel.appendChild(el('option', { value: c.id, text: (c.number || 0) + '. ' + c.title })); });
      if (cc) chapSel.value = cc;
      Game.State.FACTIONS.forEach(function (f) { if (document.activeElement !== facInputs[f]) facInputs[f].value = Game.state.factions[f]; });
      ['name', 'oath', 'silver', 'hp'].forEach(function (f) { if (document.activeElement !== facInputs[f]) facInputs[f].value = Game.state[f]; });
      U.clear(flagList);
      Object.keys(Game.state.flags).sort().forEach(function (k) {
        var chip = el('button', { type: 'button', class: 'dbg-flag' + (Game.state.flags[k] ? ' on' : ''), title: 'Click to toggle', text: k + '=' + Game.state.flags[k] });
        chip.addEventListener('click', function () {
          var v = Game.state.flags[k];
          Game.state.flags[k] = typeof v === 'boolean' ? !v : !v;
          refresh();
        });
        flagList.appendChild(chip);
      });
      instCb.checked = !!Debug.instant;
      resSel.value = Debug.autoResolve || '';
      chSel.value = typeof Debug.autoChoose === 'string' ? Debug.autoChoose : '';
      status.textContent = 'Scene: ' + (Game.state.scene || '\u2014') + ' @' + (Game.Runner ? Game.Runner.current.index : 0) +
        ' \u00B7 errors: ' + Debug.errors.length;
    }
    panelRefresh = refresh;
    setInterval(function () { if (!body.classList.contains('hidden') && !body.contains(document.activeElement)) refresh(); }, 1500);
  };

  Game.Debug = Debug;
})();
