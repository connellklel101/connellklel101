/* The Wolf of Two Bloods — Game.Runner
 * Scene registry and the node interpreter. Runs scenes top to bottom, handles branching,
 * gotos, hubs, mini-games, checkpoints, autosaves and chapter unlocks.
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;
  var U = Game.util;

  Game.Scenes = Game.Scenes || {};
  Game.Chapters = Game.Chapters || [];

  var UNLOCK_KEY = 'wotb_unlocks';

  Game.registerScenes = function (obj) {
    if (!obj || typeof obj !== 'object') return;
    Object.keys(obj).forEach(function (id) {
      if (Game.Scenes[id] && Game.Debug && Game.Debug.warnings) Game.Debug.warnings.push('Scene "' + id + '" registered twice; the later one wins.');
      Game.Scenes[id] = obj[id];
    });
  };
  Game.registerChapter = function (meta) {
    if (!meta || !meta.id) return;
    for (var i = 0; i < Game.Chapters.length; i++) {
      if (Game.Chapters[i].id === meta.id) { Game.Chapters[i] = meta; sortChapters(); return; }
    }
    Game.Chapters.push(meta);
    sortChapters();
  };
  function sortChapters() {
    Game.Chapters.sort(function (a, b) { return (a.number || 0) - (b.number || 0); });
  }

  var NODE_TYPES = ['chapter', 'bg', 'ambient', 'music', 'sfx', 'cutscene', 'narrate', 'say', 'think', 'choice',
    'if', 'effects', 'goto', 'hub', 'combat', 'shieldwall', 'stealth', 'wait', 'save', 'end'];

  /* Possible results of each mini-game for a given config (used by fallback, autoResolve and validate). */
  function miniResults(type, config) {
    config = config || {};
    if (type === 'combat') {
      var r = ['win'];
      if (config.loseMode !== 'retry') r.push('lose');
      if (config.allowYield) r.push('yield');
      return r;
    }
    if (type === 'shieldwall') return config.mission === 'ashby_ridge' ? ['betrayed'] : ['win', 'lose'];
    if (type === 'stealth') return config.mission === 'pro_yard' ? ['success'] : ['success', 'partial', 'caught'];
    return [];
  }
  var MINI = { combat: 'Combat', shieldwall: 'ShieldWall', stealth: 'Stealth' };

  /* ------------------------------------------------------------------ chapter unlocks
   * Stored under a separate key so they survive new games:
   * { unlocked: { chapterId: true }, snapshots: { chapterId: stateAtCard } }
   */
  function unlocks() {
    var u = U.storage.getJSON(UNLOCK_KEY, null);
    if (!U.isObj(u)) u = {};
    if (!U.isObj(u.unlocked)) u.unlocked = {};
    if (!U.isObj(u.snapshots)) u.snapshots = {};
    return u;
  }

  /* Default state for starting a chapter from Chapter Select: the "middle path" through
   * every earlier chapter. Chapter meta may override with `preset` (an Effects object or
   * a function(state) that edits the fresh state). Keys are chapter ids, falling back to
   * chapter numbers. */
  var PRESETS = {
    0: null,
    1: {
      playerName: 'Ulfr', playerAge: 'adult', weapon: 'bearded_axe',
      kin: -5, folk: 5, name: -1, xp: 40, silver: 25,
      flags: { scar_given: true, stayed_silent: true, spared_saxon_boy: true },
      codex: ['aldric_child', 'eadwulf', 'osric', 'leofrun_child', 'cenwulf', 'hrolf', 'sigtrygg', 'ulfr_teen', 'saxon_boy', 'ulfr', 'eydis']
    },
    2: {
      kin: 10, army: -5, xp: 40, silver: 10,
      flags: { bjarki_spared: true, thor_hammer_given: true },
      item: 'thor_hammer', bond: { eydis: 1, sigtrygg: 1 },
      codex: ['bjarki', 'thorvald', 'gytha']
    },
    3: {
      church: 15, folk: 5, army: -10, name: 1, xp: 40,
      flags: { monks_freed: true, wynstan_joined: true, searched_archive: true },
      item: 'charter', trust: { wynstan: 2 },
      codex: ['wynstan']
    },
    4: {
      folk: 10, oath: 1, name: 1, xp: 40, silver: 15,
      flags: { met_cenwulf: true, cenwulf_freed: true, knows_leofrun_alive: true },
      trust: { cenwulf: 1 },
      codex: ['cenwulf_old']
    },
    5: {
      army: -5, crown: 0, xp: 40,
      flags: { argued_against_war: true, knows_osric_traitor: true, heard_finish_it: true },
      bond: { eydis: 1 },
      codex: ['arnbjorn', 'hooded_man']
    }
  };

  function presetState(meta) {
    Game.State.reset();
    var upto = typeof meta.number === 'number' ? meta.number : 0;
    // apply every earlier chapter's default effects cumulatively
    for (var n = 1; n <= upto; n++) {
      var p = PRESETS[n];
      if (p) Game.State.apply(p, { silent: true });
    }
    if (meta.preset) {
      if (typeof meta.preset === 'function') {
        try { meta.preset(Game.state); } catch (e) { Game.Debug && Game.Debug.error('Chapter preset failed: ' + e.message); }
      } else Game.State.apply(meta.preset, { silent: true });
    }
    // Every earlier hub counts as visited; no side quest is done.
    return Game.state;
  }

  /* ------------------------------------------------------------------ runner */
  var gen = 0;
  var nodesSinceYield = 0;

  var Runner = {
    current: { scene: null, index: 0 },
    resumePoint: null,
    running: false,
    finished: null,
    NODE_TYPES: NODE_TYPES,
    PRESETS: PRESETS,
    miniResults: miniResults,

    chapterFor: function (sceneId) {
      if (!sceneId) return null;
      var m = /^(pro|ch\d+|act\d+)_/.exec(sceneId);
      var best = null;
      for (var i = 0; i < Game.Chapters.length; i++) {
        var c = Game.Chapters[i];
        if (c.start === sceneId) return c;
        if (m && c.start && c.start.indexOf(m[1] + '_') === 0) best = c;
      }
      if (!best && m && m[1] === 'act1') {
        // act1_end belongs to the last chapter of Act I
        best = Game.Chapters[Game.Chapters.length - 1] || null;
      }
      return best;
    },

    isUnlocked: function (id) {
      var first = Game.Chapters[0];
      if (first && first.id === id) return true;
      return !!unlocks().unlocked[id];
    },
    unlockChapter: function (meta) {
      if (!meta) return;
      var u = unlocks();
      u.unlocked[meta.id] = true;
      var snap = U.clone(Game.state);
      delete snap.settings;
      snap.scene = meta.start || snap.scene;
      u.snapshots[meta.id] = snap;
      U.storage.setJSON(UNLOCK_KEY, u);
    },
    hasSnapshot: function (id) { return !!unlocks().snapshots[id]; },
    clearUnlocks: function () { U.storage.remove(UNLOCK_KEY); },

    /* Start a chapter from Chapter Select. opts.useSnapshot: use the state recorded the last
     * time you reached that chapter card in a real playthrough instead of the default preset. */
    startChapter: function (id, opts) {
      opts = opts || {};
      var meta = null;
      Game.Chapters.forEach(function (c) { if (c.id === id) meta = c; });
      if (!meta) return false;
      var snap = opts.useSnapshot ? unlocks().snapshots[id] : null;
      if (snap) {
        var settings = U.clone(Game.state.settings);
        Game.state = Game.State.normalise(U.clone(snap));
        Game.state.settings = settings;
      } else {
        presetState(meta);
      }
      Game.UI.history.length = 0;
      Runner.start(meta.start);
      return true;
    },

    newGame: function () {
      Game.State.reset();
      if (Game.UI) { Game.UI.history.length = 0; }
      var first = Game.Scenes.pro_start ? 'pro_start' : (Game.Chapters[0] && Game.Chapters[0].start);
      Runner.start(first || 'pro_start');
    },

    continueGame: function () {
      return Runner.loadSlot('auto');
    },

    loadSlot: function (slot) {
      if (!Game.State.load(slot)) {
        Game.UI && Game.UI.toast('No save found', 'info');
        return false;
      }
      var idx = Game.State.loadedIndex || 0;
      Game.UI.history.length = 0;
      Runner.start(Game.state.scene, { index: idx, fromLoad: true });
      Game.UI.toast(slot === 'auto' ? 'Autosave loaded' : 'Slot ' + slot + ' loaded', 'info');
      return true;
    },

    /* Stop the current run (pending UI promises are abandoned). */
    stop: function () {
      gen++;
      Runner.running = false;
      Runner.resumePoint = null;
    },

    start: function (sceneId, opts) {
      opts = opts || {};
      gen++;
      var myGen = gen;
      Runner.running = true;
      Runner.finished = null;
      if (Game.UI) {
        Game.UI.reset();
        Game.UI.setMode('play');
      }
      if (Game.Debug) Game.Debug.autoVisited = {};
      run(sceneId, myGen, opts.index || 0).catch(function (e) {
        report('Runner crashed: ' + (e && e.message), e);
      });
    }
  };

  function report(msg, err) {
    if (Game.Debug && Game.Debug.error) Game.Debug.error(msg, false, err);
    else if (window.console) console.error(msg, err);
  }

  function audio(m, n) { U.audio(m, n); }

  function chapterMetaForNode(node, sceneId) {
    for (var i = 0; i < Game.Chapters.length; i++) {
      if (Game.Chapters[i].start === sceneId) return Game.Chapters[i];
    }
    for (var j = 0; j < Game.Chapters.length; j++) {
      if (Game.Chapters[j].title === node.title) return Game.Chapters[j];
    }
    return null;
  }

  /* Re-create backdrop and audio when resuming mid-scene from a checkpoint. */
  function restoreContext(nodes, index) {
    var bg = null, amb = null, mus = null;
    for (var i = 0; i < index && i < nodes.length; i++) {
      var n = nodes[i];
      if (!n) continue;
      if (n.t === 'bg') bg = n;
      else if (n.t === 'ambient') amb = n.name;
      else if (n.t === 'music') mus = n.name;
      else if (n.t === 'hub') bg = { bg: n.bg, fx: n.fx };
    }
    if (bg) Game.UI.setBackground({ bg: bg.bg, fx: bg.fx, camera: bg.camera });
    if (amb) audio('ambient', amb);
    if (mus) audio('music', mus);
  }

  async function run(sceneId, myGen, startIndex) {
    var guard = 0;
    while (sceneId && myGen === gen) {
      if (sceneId === '@hub') sceneId = Game.state.lastHub;
      var nodes = Game.Scenes[sceneId];
      if (!nodes) {
        report('Scene not found: "' + sceneId + '"');
        returnToTitle(myGen);
        return;
      }
      if (++guard > 20000) { report('Too many scene transitions; stopping.'); return; }
      Game.state.scene = sceneId;
      if (Game.Debug && Game.Debug.visited) Game.Debug.visited[sceneId] = (Game.Debug.visited[sceneId] || 0) + 1;
      if (Game.Debug && Game.Debug.stopAt && Game.Debug.stopAt === sceneId) {
        // Debug breakpoint: hand control back to the player from this scene on.
        Game.Debug.stopAt = null;
        Game.Debug.instant = false;
        Game.Debug.autoChoose = null;
        Game.Debug.autoResolve = null;
      }
      Runner.current = { scene: sceneId, index: startIndex || 0 };
      Runner.resumePoint = { scene: sceneId, index: startIndex || 0, snapshot: U.clone(Game.state) };
      if (!startIndex) Game.State.save('auto');
      var chap = Runner.chapterFor(sceneId);
      if (chap && Game.UI) Game.UI.setChapterLabel([chap.act, chap.title].filter(Boolean).join(' \u00B7 '));
      if (startIndex) restoreContext(nodes, startIndex);
      var sig = await execNodes(nodes, sceneId, String(''), myGen, startIndex || 0, true);
      startIndex = 0;
      if (myGen !== gen) return;
      if (sig && sig.goto) { sceneId = sig.goto; continue; }
      if (sig && sig.stop) return;
      if (sig && sig.end) return;
      report('Scene "' + sceneId + '" ended without goto/hub/end. Returning to title.');
      returnToTitle(myGen);
      return;
    }
  }

  function returnToTitle(myGen) {
    if (myGen !== gen) return;
    Runner.running = false;
    if (Game.Main && Game.Main.showTitle) Game.Main.showTitle();
  }

  /* Run a node list. Returns a signal: { goto } | { end } | { stop } | null (fell through). */
  async function execNodes(nodes, sceneId, path, myGen, from, top) {
    if (!Array.isArray(nodes)) return null;
    for (var i = from || 0; i < nodes.length; i++) {
      if (myGen !== gen) return { stop: true };
      var node = nodes[i];
      var where = path ? path + '.' + i : String(i);
      if (top) Runner.current = { scene: sceneId, index: i };
      if (Game.Debug) Game.Debug.nodeCount = (Game.Debug.nodeCount || 0) + 1;
      if (Game.Debug && Game.Debug.trace) {
        Game.Debug.trace.push(sceneId + ':' + where);
        if (Game.Debug.trace.length > 5000) Game.Debug.trace.splice(0, Game.Debug.trace.length - 5000);
      }
      // Yield to the browser now and then so instant runs never freeze the page.
      if (++nodesSinceYield > 400) {
        nodesSinceYield = 0;
        await U.sleep(0);
        if (myGen !== gen) return { stop: true };
      }
      var sig = null;
      try {
        sig = await execNode(node, sceneId, where, myGen, i, top);
      } catch (e) {
        report('Error in ' + sceneId + ':' + where + ' (' + (node && node.t) + '): ' + (e && e.message), e);
        sig = null;
      }
      if (myGen !== gen) return { stop: true };
      if (sig) return sig;
    }
    return null;
  }

  async function runMini(type, node, sceneId, where, myGen) {
    var cfg = node.config || {};
    var valid = miniResults(type, cfg);
    var res, auto = Game.Debug && Game.Debug.autoResolve;
    var mod = Game[MINI[type]];
    /* autoResolve may be a function(type, config, validResults) -> result, so tests can pick a
     * different result for every mini-game. The modules only understand a string, so the
     * function's answer is put in place for the duration of this one mini-game. */
    var autoFn = null;
    if (typeof auto === 'function') {
      autoFn = auto;
      var picked;
      try { picked = auto(type, cfg, valid.slice()); } catch (e) { picked = null; }
      auto = valid.indexOf(picked) >= 0 ? picked : valid[0];
      Game.Debug.autoResolve = auto;
    }
    if (auto && (!mod || typeof mod.start !== 'function')) {
      res = { result: valid.indexOf(auto) >= 0 ? auto : valid[0] };
    } else if (mod && typeof mod.start === 'function') {
      res = await mod.start(cfg);
    } else {
      // Logged quietly: the fallback panel itself tells the player what happened.
      if (Game.Debug && Game.Debug.error) Game.Debug.error(MINI[type] + ' module missing: showing a fallback for ' + sceneId + ':' + where, true);
      var r = await Game.UI.miniGameFallback(type, cfg, valid);
      res = { result: r };
    }
    if (autoFn && Game.Debug.autoResolve === auto) Game.Debug.autoResolve = autoFn;
    if (myGen !== gen) return { stop: true };
    if (!res || typeof res !== 'object') res = { result: res };
    if (valid.indexOf(res.result) < 0) {
      report(MINI[type] + ' returned an unexpected result "' + res.result + '" at ' + sceneId + ':' + where + ' (expected ' + valid.join('/') + ')');
    }
    if (type === 'combat' && typeof res.hp === 'number') {
      Game.state.hp = U.clamp(Math.round(res.hp), 1, Game.state.maxHp);
    }
    Runner.lastMiniResult = { type: type, result: res.result, data: res };
    Game.UI.refreshHUD();
    var branch = node.branches && node.branches[res.result];
    if (branch) return execNodes(branch, sceneId, where + '.' + res.result, myGen, 0, false);
    return null;
  }

  async function execNode(node, sceneId, where, myGen, index, top) {
    if (!node || typeof node !== 'object') throw new Error('Invalid node');
    var UI = Game.UI;
    var st = Game.state;
    var instant = Game.Debug && Game.Debug.instant;
    switch (node.t) {
      case 'chapter': {
        var meta = chapterMetaForNode(node, sceneId);
        if (meta) Runner.unlockChapter(meta);
        await UI.chapterCard(node);
        return null;
      }
      case 'bg':
        UI.setBackground({ bg: node.bg, fx: node.fx, camera: node.camera });
        return null;
      case 'ambient': audio('ambient', node.name); return null;
      case 'music': audio('music', node.name); return null;
      case 'sfx': audio('sfx', node.name); return null;
      case 'cutscene':
        if (Game.Cutscene && Game.Cutscene.play) await Game.Cutscene.play(node.shots || []);
        return null;
      case 'narrate':
        await UI.showLine({ kind: 'narrate', text: node.text });
        return null;
      case 'say':
        await UI.showLine({ kind: 'say', who: node.who, name: node.name, text: node.text, mood: node.mood, lang: node.lang });
        return null;
      case 'think':
        await UI.showLine({ kind: 'think', who: 'player', text: node.text, mood: node.mood });
        return null;
      case 'choice': {
        var idx = await UI.showChoices(node);
        if (myGen !== gen) return { stop: true };
        var opt = node.options && node.options[idx];
        if (!opt) {
          report('Choice at ' + sceneId + ':' + where + ' had no selectable option.');
          return null;
        }
        st.choicesLog.push({ scene: sceneId, text: U.plain(Game.State.interpolate(opt.text)) });
        if (opt.effects) Game.State.apply(opt.effects);
        if (opt.then) {
          var s = await execNodes(opt.then, sceneId, where + '.' + idx, myGen, 0, false);
          if (s) return s;
        }
        if (opt.goto) return { goto: opt.goto };
        return null;
      }
      case 'if': {
        var ok = Game.State.check(node.cond);
        var br = ok ? node.then : node.else;
        if (br) return execNodes(br, sceneId, where + (ok ? '.then' : '.else'), myGen, 0, false);
        return null;
      }
      case 'effects':
        Game.State.apply(node.effects || {});
        return null;
      case 'goto': {
        var target = node.scene;
        if (target === '@hub') {
          target = st.lastHub;
          if (!target) throw new Error('goto @hub with no hub visited yet');
        }
        return { goto: target };
      }
      case 'hub': {
        st.lastHub = sceneId;
        if (top) {
          Runner.resumePoint = { scene: sceneId, index: index, snapshot: U.clone(st) };
          Game.State.save('auto');
        }
        var pick = await UI.showHub(node);
        if (myGen !== gen) return { stop: true };
        if (!pick || !pick.scene) throw new Error('Hub "' + (node.id || sceneId) + '" returned no scene');
        return { goto: pick.scene };
      }
      case 'combat': return runMini('combat', node, sceneId, where, myGen);
      case 'shieldwall': return runMini('shieldwall', node, sceneId, where, myGen);
      case 'stealth': return runMini('stealth', node, sceneId, where, myGen);
      case 'wait':
        if (!instant && !(UI.isSkipping && UI.isSkipping())) await U.sleep(node.ms || 0);
        return null;
      case 'save':
        if (top) {
          Runner.resumePoint = { scene: sceneId, index: index + 1, snapshot: U.clone(st) };
        }
        Game.State.save('auto');
        if (!instant) UI.toast('Checkpoint saved', 'info');
        return null;
      case 'end': {
        Runner.finished = sceneId;
        Runner.running = false;
        if (Game.Debug) Game.Debug.endReached = sceneId;
        Game.State.save('auto');
        var choice = await UI.showEnd(node);
        if (myGen !== gen) return { stop: true };
        if (choice === 'replay') {
          var target2 = node.replay;
          if (target2) {
            var m2 = null;
            Game.Chapters.forEach(function (c) { if (c.start === target2 || c.id === target2) m2 = c; });
            if (m2) { setTimeout(function () { Runner.startChapter(m2.id); }, 0); return { end: true }; }
          }
          setTimeout(function () { Runner.newGame(); }, 0);
        } else {
          setTimeout(function () { if (Game.Main && Game.Main.showTitle) Game.Main.showTitle(); }, 0);
        }
        return { end: true };
      }
      default:
        throw new Error('Unknown node type "' + node.t + '"');
    }
  }

  Game.Runner = Runner;
})();
