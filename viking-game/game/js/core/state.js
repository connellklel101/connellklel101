/* The Wolf of Two Bloods — Game.State and Game.state
 * The single live state object, effects, conditions, tiers, saving and loading.
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;
  var U = Game.util;

  var SAVE_PREFIX = 'wotb_save_';
  var SETTINGS_KEY = 'wotb_settings';

  var FACTIONS = ['kin', 'army', 'crown', 'church', 'folk'];
  var FACTION_NAMES = { kin: 'Kin', army: 'Great Army', crown: 'Crown', church: 'Church', folk: 'Folk' };
  var FACTION_COLORS = {
    kin: '#d8913f',    // hearth amber: Sigtrygg's household
    army: '#c2412d',   // raider red: the Great Army
    crown: '#5d86d6',  // royal blue: Wessex
    church: '#e4d39a', // candle gold: bishops and monks
    folk: '#79b26a'    // field green: common people
  };
  var FACTION_DESC = {
    kin: "Sigtrygg's household: your foster father, Eydis, the hall that raised you.",
    army: 'The wider Danish host and its war-leaders, Hrolf first among them.',
    crown: 'King Eadric of Wessex and those who serve him.',
    church: 'Bishops, monks and monasteries; the Christ-god\u2019s people.',
    folk: 'Common people, Saxon and Dane alike: farmers, fishers, thralls.'
  };

  var DEFAULT_SETTINGS = { textSpeed: 'normal', hints: 'arrows', volume: 0.7, muted: false, reduceMotion: false, difficulty: 'normal' };

  var ITEMS = {
    charter: { name: 'Haldwick Charter', desc: 'A parchment under the Haldwick seal granting your father\u2019s hall to Osric "should Eadwulf die without heir". Dated one week before Haldwick fell.' },
    boar_ring: { name: "Boar's-Head Ring", desc: 'A silver ring worked into the shape of a boar\u2019s head. You have seen it twice before: once on a cup-hand, once on a gate-bar.' },
    thor_hammer: { name: "Thor's Hammer Amulet", desc: 'A small iron hammer on a thong, warm from Sigtrygg\u2019s own neck. He wore it in eleven shield-walls.' },
    raven_feather: { name: 'Raven Feather', desc: 'A glossy black feather taken from the sacred grove. Odin\u2019s birds see far.' },
    wooden_cross: { name: 'Wooden Cross', desc: 'A plain cross of carved ash wood, worn smooth by some monk\u2019s thumb.' },
    boar_tusk: { name: 'Hagwood Boar Tusk', desc: 'A curved yellow tusk as long as a seax, cut from the beast that terrorised Hagwood.' },
    mother_brooch: { name: "Mother's Brooch", desc: 'A small bronze brooch with a garnet eye. You remember it pinned at your mother\u2019s shoulder.' },
    hoard_arm_ring: { name: 'Silver Arm-Ring', desc: 'A heavy twisted arm-ring from a buried hoard. Worth a good horse, or a man\u2019s silence.' },
    bjarki_axe: { name: "Bjarki's Axe", desc: 'A fine bearded axe with blue-stained runes on the haft. It belonged to a man who called you a dog.' },
    brothers_axe: { name: 'The Brothers\u2019 Axe', desc: 'Kolr\u2019s bearded axe, yielded to you on the holmgang ground by Bjarki\u2019s brothers to end the blood-feud.' },
    wergild_receipt: { name: 'Wergild Tally-Stick', desc: 'A notched stick split down the middle: proof that blood-price was paid and the feud is ended.' }
  };

  var EFFECT_KEYS = ['kin', 'army', 'crown', 'church', 'folk', 'name', 'oath', 'silver', 'hp', 'xp', 'flag',
    'flags', 'unflag', 'item', 'removeItem', 'bond', 'trust', 'codex', 'quest', 'playerName', 'playerAge',
    'weapon', 'maxHp'];
  var COND_KEYS = ['flag', 'notFlag', 'item', 'notItem', 'min', 'max', 'any', 'all', 'not'];
  var WEAPONS = ['sword', 'bearded_axe', 'dane_axe', 'spear', 'seax'];
  var WEAPON_NAMES = { sword: 'Sword', bearded_axe: 'Bearded Axe', dane_axe: 'Dane Axe', spear: 'Spear', seax: 'Seax' };

  function loadSettings() {
    var s = U.storage.getJSON(SETTINGS_KEY, null);
    var out = U.clone(DEFAULT_SETTINGS);
    if (U.isObj(s)) {
      Object.keys(DEFAULT_SETTINGS).forEach(function (k) {
        if (s[k] !== undefined) out[k] = s[k];
      });
    }
    return out;
  }

  function fresh() {
    return {
      version: 1,
      scene: null,
      lastHub: null,
      playerName: 'Aldric',
      playerAge: 'child',
      factions: { kin: 0, army: 0, crown: 0, church: 0, folk: 0 },
      name: 0,
      oath: 0,
      silver: 20,
      hp: 100, maxHp: 100,
      weapon: 'bearded_axe',
      xp: 0,
      flags: {},
      items: [],
      bond: { eydis: 0, leofrun: 0, sigtrygg: 0 },
      trust: { wynstan: 0, cenwulf: 0 },
      codex: [],
      quests: {},
      choicesLog: [],
      settings: loadSettings()
    };
  }

  /* Fill missing keys of a loaded state from a fresh one (older saves stay valid). */
  function normalise(st) {
    var base = fresh();
    if (!U.isObj(st)) return base;
    Object.keys(base).forEach(function (k) {
      if (st[k] === undefined || st[k] === null && base[k] !== null) st[k] = base[k];
    });
    ['factions', 'bond', 'trust'].forEach(function (k) {
      if (!U.isObj(st[k])) st[k] = base[k];
      Object.keys(base[k]).forEach(function (kk) {
        if (typeof st[k][kk] !== 'number') st[k][kk] = base[k][kk];
      });
    });
    if (!U.isObj(st.flags)) st.flags = {};
    if (!Array.isArray(st.items)) st.items = [];
    if (!Array.isArray(st.codex)) st.codex = [];
    if (!U.isObj(st.quests)) st.quests = {};
    if (!Array.isArray(st.choicesLog)) st.choicesLog = [];
    return st;
  }

  function tierOf(v) {
    if (v >= 75) return 'Sworn';
    if (v >= 40) return 'Honoured';
    if (v >= 10) return 'Trusted';
    if (v > -10) return 'Neutral';
    if (v > -40) return 'Distrusted';
    if (v > -75) return 'Hostile';
    return 'Blood-Enemy';
  }

  function itemName(id) {
    if (ITEMS[id]) return ITEMS[id].name;
    return String(id).replace(/_/g, ' ');
  }

  function toast(text, kind, opts) {
    if (Game.UI && typeof Game.UI.toast === 'function') {
      try { Game.UI.toast(text, kind, opts); } catch (e) { /* ignore */ }
    }
  }

  function sign(n) {
    return n > 0 ? '+' + n : '\u2212' + Math.abs(n);
  }

  /* Value lookup for min/max condition keys. */
  function valueOf(st, key) {
    if (FACTIONS.indexOf(key) >= 0) return st.factions[key];
    if (key === 'silver' || key === 'oath' || key === 'name' || key === 'hp' || key === 'xp' || key === 'maxHp') return st[key];
    var m = /^(bond|trust)_(.+)$/.exec(key);
    if (m) return (st[m[1]] && typeof st[m[1]][m[2]] === 'number') ? st[m[1]][m[2]] : 0;
    var f = /^flag_(.+)$/.exec(key);
    if (f) return Number(st.flags[f[1]]) || 0;
    return undefined;
  }

  var State = {
    FACTIONS: FACTIONS,
    FACTION_NAMES: FACTION_NAMES,
    FACTION_COLORS: FACTION_COLORS,
    FACTION_DESC: FACTION_DESC,
    ITEMS: ITEMS,
    WEAPONS: WEAPONS,
    WEAPON_NAMES: WEAPON_NAMES,
    EFFECT_KEYS: EFFECT_KEYS,
    COND_KEYS: COND_KEYS,
    DEFAULT_SETTINGS: DEFAULT_SETTINGS,
    SAVE_SLOTS: ['auto', '1', '2', '3'],

    fresh: fresh,
    normalise: normalise,
    itemName: itemName,
    valueOf: valueOf,
    tierOf: tierOf,

    reset: function () {
      var keep = Game.state && Game.state.settings ? U.clone(Game.state.settings) : null;
      Game.state = fresh();
      if (keep) Game.state.settings = keep;
      return Game.state;
    },

    tier: function (faction) {
      var v = Game.state.factions[faction];
      return tierOf(typeof v === 'number' ? v : 0);
    },

    /* True if a min/max key is recognised (used by Debug.validate). */
    isValueKey: function (key) {
      if (FACTIONS.indexOf(key) >= 0) return true;
      if (['silver', 'oath', 'name', 'hp', 'xp', 'maxHp'].indexOf(key) >= 0) return true;
      return /^(bond|trust|flag)_.+$/.test(key);
    },

    check: function (cond, st) {
      st = st || Game.state;
      if (cond === undefined || cond === null || cond === true) return true;
      if (cond === false) return false;
      if (typeof cond === 'function') {
        try { return !!cond(st); } catch (e) {
          if (Game.Debug) Game.Debug.error('Condition function threw: ' + (e && e.message));
          return false;
        }
      }
      if (typeof cond === 'string') return !!st.flags[cond];
      if (!U.isObj(cond)) return true;
      if (cond.flag !== undefined) {
        var fl = Array.isArray(cond.flag) ? cond.flag : [cond.flag];
        for (var i = 0; i < fl.length; i++) if (!st.flags[fl[i]]) return false;
      }
      if (cond.notFlag !== undefined) {
        var nf = Array.isArray(cond.notFlag) ? cond.notFlag : [cond.notFlag];
        for (var j = 0; j < nf.length; j++) if (st.flags[nf[j]]) return false;
      }
      if (cond.item !== undefined && st.items.indexOf(cond.item) < 0) return false;
      if (cond.notItem !== undefined && st.items.indexOf(cond.notItem) >= 0) return false;
      if (U.isObj(cond.min)) {
        var mk = Object.keys(cond.min);
        for (var a = 0; a < mk.length; a++) {
          var v = valueOf(st, mk[a]);
          if (v === undefined || v < cond.min[mk[a]]) return false;
        }
      }
      if (U.isObj(cond.max)) {
        var xk = Object.keys(cond.max);
        for (var b = 0; b < xk.length; b++) {
          var w = valueOf(st, xk[b]);
          if (w === undefined || w > cond.max[xk[b]]) return false;
        }
      }
      if (Array.isArray(cond.any) && cond.any.length) {
        var ok = false;
        for (var c = 0; c < cond.any.length; c++) if (State.check(cond.any[c], st)) { ok = true; break; }
        if (!ok) return false;
      }
      if (Array.isArray(cond.all)) {
        for (var d = 0; d < cond.all.length; d++) if (!State.check(cond.all[d], st)) return false;
      }
      if (cond.not !== undefined && State.check(cond.not, st)) return false;
      return true;
    },

    /* [{faction, delta, label, kind}] — factions, Name, Oath, silver, hp. Never flags/items. */
    describeEffects: function (fx) {
      var out = [];
      if (!U.isObj(fx)) return out;
      FACTIONS.forEach(function (f) {
        if (typeof fx[f] === 'number' && fx[f] !== 0) {
          out.push({ faction: f, delta: fx[f], label: FACTION_NAMES[f] + ' ' + sign(fx[f]),
            name: FACTION_NAMES[f], color: FACTION_COLORS[f], kind: 'faction' });
        }
      });
      if (typeof fx.name === 'number' && fx.name !== 0) {
        var who = fx.name > 0 ? 'Aldric' : 'Ulfr';
        out.push({ faction: 'name', delta: fx.name, label: 'Name \u2192 ' + who, name: 'Name \u2192 ' + who,
          color: fx.name > 0 ? '#8fb3d9' : '#d9a066', kind: 'name' });
      }
      if (typeof fx.oath === 'number' && fx.oath !== 0) {
        out.push({ faction: 'oath', delta: fx.oath, label: 'Oath-Token ' + sign(fx.oath), name: 'Oath-Token',
          color: '#c9a24a', kind: 'oath' });
      }
      if (typeof fx.silver === 'number' && fx.silver !== 0) {
        out.push({ faction: 'silver', delta: fx.silver, label: 'Silver ' + sign(fx.silver), name: 'Silver',
          color: '#cfd6dc', kind: 'silver' });
      }
      if (typeof fx.hp === 'number' && fx.hp !== 0) {
        out.push({ faction: 'hp', delta: fx.hp, label: 'Health ' + sign(fx.hp), name: 'Health',
          color: '#c84a4a', kind: 'hp' });
      }
      return out;
    },

    apply: function (fx, opts) {
      opts = opts || {};
      var st = Game.state;
      var silent = !!opts.silent;
      if (!U.isObj(fx)) return;

      FACTIONS.forEach(function (f) {
        if (typeof fx[f] !== 'number' || fx[f] === 0) return;
        var before = st.factions[f];
        var beforeTier = tierOf(before);
        st.factions[f] = U.clamp(before + fx[f], -100, 100);
        var after = st.factions[f];
        var d = after - before;
        if (!silent) {
          var t = FACTION_NAMES[f] + ' ' + sign(fx[f]);
          var newTier = tierOf(after);
          toast(t, fx[f] > 0 ? 'up' : 'down', {
            color: FACTION_COLORS[f],
            sub: newTier !== beforeTier ? 'Now ' + newTier : (d === 0 ? 'Already at the limit' : newTier)
          });
        }
      });

      if (typeof fx.name === 'number' && fx.name !== 0) {
        st.name = U.clamp(st.name + fx.name, -10, 10);
        if (!silent) {
          toast(fx.name > 0 ? 'The name Aldric stirs' : 'The name Ulfr takes hold', 'name', {
            color: fx.name > 0 ? '#8fb3d9' : '#d9a066',
            sub: fx.name > 0 ? 'Name \u25B6 Aldric' : 'Name \u25C0 Ulfr'
          });
        }
      }
      if (typeof fx.oath === 'number' && fx.oath !== 0) {
        var ob = st.oath;
        st.oath = U.clamp(st.oath + fx.oath, 0, 5);
        if (!silent && st.oath !== ob) {
          toast(fx.oath > 0 ? 'Oath-Token gained (' + st.oath + '/5)' : 'Oath-Token lost (' + st.oath + '/5)', 'oath');
        }
      }
      if (typeof fx.silver === 'number' && fx.silver !== 0) {
        var sb = st.silver;
        st.silver = Math.max(0, Math.round(st.silver + fx.silver));
        if (!silent && st.silver !== sb) {
          toast((fx.silver > 0 ? '+' : '\u2212') + Math.abs(st.silver - sb) + ' silver', fx.silver > 0 ? 'item' : 'info',
            { sub: st.silver + ' silver in your purse', color: '#cfd6dc' });
        }
      }
      if (typeof fx.maxHp === 'number') {
        st.maxHp = Math.max(1, Math.round(fx.maxHp));
        st.hp = Math.min(st.hp, st.maxHp);
      }
      if (typeof fx.hp === 'number' && fx.hp !== 0) {
        var inCombat = !!(Game.UI && Game.UI.inputLocked);
        st.hp = U.clamp(Math.round(st.hp + fx.hp), inCombat ? 0 : 1, st.maxHp);
        if (!silent) {
          toast(fx.hp > 0 ? 'Wounds tended (+' + fx.hp + ' HP)' : 'Wounded (\u2212' + Math.abs(fx.hp) + ' HP)',
            fx.hp > 0 ? 'up' : 'down', { color: '#c84a4a', sub: st.hp + ' / ' + st.maxHp });
        }
      }
      if (typeof fx.xp === 'number' && fx.xp !== 0) {
        st.xp = Math.max(0, st.xp + fx.xp);
      }
      if (typeof fx.flag === 'string') st.flags[fx.flag] = true;
      if (Array.isArray(fx.flag)) fx.flag.forEach(function (f) { st.flags[f] = true; });
      if (U.isObj(fx.flags)) {
        Object.keys(fx.flags).forEach(function (k) { st.flags[k] = fx.flags[k]; });
      }
      if (typeof fx.unflag === 'string') st.flags[fx.unflag] = false;
      if (Array.isArray(fx.unflag)) fx.unflag.forEach(function (f) { st.flags[f] = false; });

      var addItems = fx.item === undefined ? [] : (Array.isArray(fx.item) ? fx.item : [fx.item]);
      addItems.forEach(function (id) {
        if (st.items.indexOf(id) < 0) {
          st.items.push(id);
          if (!silent) toast('Gained: ' + itemName(id), 'item', { sub: ITEMS[id] ? 'See Journal \u203A Items' : '' });
        }
      });
      var remItems = fx.removeItem === undefined ? [] : (Array.isArray(fx.removeItem) ? fx.removeItem : [fx.removeItem]);
      remItems.forEach(function (id) {
        var ix = st.items.indexOf(id);
        if (ix >= 0) {
          st.items.splice(ix, 1);
          if (!silent) toast('Lost: ' + itemName(id), 'info');
        }
      });

      if (U.isObj(fx.bond)) {
        Object.keys(fx.bond).forEach(function (k) { st.bond[k] = (st.bond[k] || 0) + Number(fx.bond[k] || 0); });
      }
      if (U.isObj(fx.trust)) {
        Object.keys(fx.trust).forEach(function (k) { st.trust[k] = (st.trust[k] || 0) + Number(fx.trust[k] || 0); });
      }
      var codex = fx.codex === undefined ? [] : (Array.isArray(fx.codex) ? fx.codex : [fx.codex]);
      codex.forEach(function (id) {
        if (st.codex.indexOf(id) < 0) {
          st.codex.push(id);
          var ch = Game.Characters && Game.Characters[id];
          if (!silent) toast('Journal updated', 'journal', { sub: ch ? ch.name + (ch.title ? ', ' + ch.title : '') : '' });
        }
      });
      if (U.isObj(fx.quest) && fx.quest.id) {
        var q = fx.quest;
        var prev = st.quests[q.id];
        var nq = {
          title: q.title || (prev && prev.title) || q.id,
          status: q.status || (prev && prev.status) || 'active',
          text: q.text !== undefined ? q.text : (prev ? prev.text : '')
        };
        nq.updated = Date.now();
        st.quests[q.id] = nq;
        if (!silent) {
          var label = !prev ? 'New quest' : nq.status === 'done' ? 'Quest complete' :
            nq.status === 'failed' ? 'Quest failed' : 'Quest updated';
          toast(label + ': ' + nq.title, nq.status === 'failed' ? 'down' : 'quest', { sub: U.plain(nq.text || '').slice(0, 90) });
        }
      }
      if (typeof fx.playerName === 'string') st.playerName = fx.playerName;
      if (typeof fx.playerAge === 'string') st.playerAge = fx.playerAge;
      if (typeof fx.weapon === 'string') {
        st.weapon = fx.weapon;
        if (!silent && opts.announceWeapon !== false) toast('Equipped: ' + (WEAPON_NAMES[fx.weapon] || fx.weapon), 'item');
      }

      if (Game.UI && typeof Game.UI.refreshHUD === 'function') {
        try { Game.UI.refreshHUD(); } catch (e) { /* ignore */ }
      }
    },

    interpolate: function (text) {
      var st = Game.state;
      if (text === undefined || text === null) return '';
      return String(text).replace(/\{([a-zA-Z_]+)(?::([a-zA-Z0-9_]+))?\}/g, function (m, key, arg) {
        switch (key) {
          case 'player': return st.playerName;
          case 'Player': return st.playerName;
          case 'silver': return String(st.silver);
          case 'oath': return String(st.oath);
          case 'hp': return String(st.hp);
          case 'weapon': return (WEAPON_NAMES[st.weapon] || st.weapon).toLowerCase();
          case 'eydis_or_sister':
            // Eydis is your foster sister. Characters who know her call her by name once your
            // bond is real; otherwise strangers just hear "my sister".
            return (st.flags.eydis_romance || (st.bond.eydis || 0) >= 2) ? 'Eydis' : 'my sister';
          case 'other_name': return st.playerName === 'Ulfr' ? 'Aldric' : 'Ulfr';
          case 'true_name': return st.name >= 3 ? 'Aldric' : st.name <= -3 ? 'Ulfr' : st.playerName;
          case 'tier': return arg && FACTIONS.indexOf(arg) >= 0 ? tierOf(st.factions[arg]) : m;
          case 'flag': return arg ? String(st.flags[arg] === undefined ? '' : st.flags[arg]) : m;
          default: return m;
        }
      });
    },

    /* ---------------------------------------------------------- settings */
    saveSettings: function () {
      U.storage.setJSON(SETTINGS_KEY, Game.state.settings);
    },
    setSetting: function (key, value) {
      Game.state.settings[key] = value;
      State.saveSettings();
      U.syncAudioSettings();
    },

    /* ---------------------------------------------------------- saves
     * A save holds a snapshot of the state as it was at a resume point:
     * the start of the current scene, or the last `save` checkpoint inside it.
     * Loading restarts from that point, so effects are never applied twice.
     */
    save: function (slot) {
      slot = slot || 'auto';
      var rp = Game.Runner && Game.Runner.resumePoint;
      var snap, index = 0;
      if (rp && rp.snapshot && rp.scene === Game.state.scene) {
        snap = U.clone(rp.snapshot);
        index = rp.index || 0;
        // settings are global: always save the current ones
        snap.settings = U.clone(Game.state.settings);
      } else {
        snap = U.clone(Game.state);
      }
      var chap = Game.Runner && Game.Runner.chapterFor ? Game.Runner.chapterFor(snap.scene) : null;
      var data = {
        v: 1,
        time: Date.now(),
        index: index,
        meta: {
          scene: snap.scene,
          chapter: chap ? (chap.act ? chap.act + (chap.number ? ' \u00B7 Chapter ' + chap.number : '') : '') : '',
          chapterTitle: chap ? chap.title : '',
          playerName: snap.playerName,
          silver: snap.silver,
          oath: snap.oath
        },
        state: snap
      };
      U.storage.setJSON(SAVE_PREFIX + slot, data);
      return true;
    },
    load: function (slot) {
      slot = slot || 'auto';
      var data = U.storage.getJSON(SAVE_PREFIX + slot, null);
      if (!data || !data.state || !data.state.scene) return false;
      var settings = Game.state && Game.state.settings ? U.clone(Game.state.settings) : null;
      Game.state = normalise(U.clone(data.state));
      if (settings) Game.state.settings = settings;
      State.loadedIndex = data.index || 0;
      return true;
    },
    hasSave: function (slot) {
      var data = U.storage.getJSON(SAVE_PREFIX + (slot || 'auto'), null);
      return !!(data && data.state && data.state.scene);
    },
    saveInfo: function (slot) {
      var data = U.storage.getJSON(SAVE_PREFIX + (slot || 'auto'), null);
      if (!data || !data.state) return null;
      return { time: data.time, meta: data.meta || {}, index: data.index || 0 };
    },
    deleteSave: function (slot) {
      U.storage.remove(SAVE_PREFIX + (slot || 'auto'));
    },
    loadedIndex: 0
  };

  Game.State = State;
  Game.state = fresh();
})();
