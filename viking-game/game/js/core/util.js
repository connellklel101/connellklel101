/* The Wolf of Two Bloods — Game.util
 * Small shared helpers: DOM building, text formatting, seeded RNG, safe storage,
 * safe calls into optional modules (Audio, Art), timing.
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;

  var util = {};

  /* ------------------------------------------------------------------ numbers */
  util.clamp = function (v, lo, hi) {
    v = Number(v);
    if (isNaN(v)) v = 0;
    return v < lo ? lo : v > hi ? hi : v;
  };

  /* ------------------------------------------------------------------ seeded RNG
   * mulberry32. Game.util.rng() -> float in [0,1). Game.util.seed(n) re-seeds it.
   */
  var rngState = (Date.now() ^ 0x9e3779b9) >>> 0;
  util.seed = function (n) {
    rngState = (Number(n) >>> 0) || 1;
  };
  util.rng = function () {
    rngState = (rngState + 0x6d2b79f5) >>> 0;
    var t = rngState;
    t = Math.imul(t ^ (t >>> 15), t | 1);
    t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
  util.randInt = function (lo, hi) {
    return lo + Math.floor(util.rng() * (hi - lo + 1));
  };
  util.pick = function (arr) {
    return arr && arr.length ? arr[Math.floor(util.rng() * arr.length)] : undefined;
  };

  /* ------------------------------------------------------------------ objects */
  util.clone = function (o) {
    if (o === undefined) return undefined;
    try {
      return JSON.parse(JSON.stringify(o));
    } catch (e) {
      return o;
    }
  };
  util.isObj = function (o) {
    return o !== null && typeof o === 'object' && !Array.isArray(o);
  };

  /* ------------------------------------------------------------------ storage
   * localStorage may throw (sandboxed iframes, privacy modes). Fall back to memory.
   */
  var memStore = {};
  var lsOK = (function () {
    try {
      var k = '__wotb_probe__';
      window.localStorage.setItem(k, '1');
      window.localStorage.removeItem(k);
      return true;
    } catch (e) {
      return false;
    }
  })();
  util.storage = {
    available: lsOK,
    get: function (key) {
      if (lsOK) {
        try {
          var v = window.localStorage.getItem(key);
          if (v !== null) return v;
        } catch (e) { /* fall through */ }
      }
      return Object.prototype.hasOwnProperty.call(memStore, key) ? memStore[key] : null;
    },
    set: function (key, value) {
      memStore[key] = String(value);
      if (lsOK) {
        try {
          window.localStorage.setItem(key, String(value));
        } catch (e) { /* quota or disabled: memory copy is kept */ }
      }
    },
    remove: function (key) {
      delete memStore[key];
      if (lsOK) {
        try {
          window.localStorage.removeItem(key);
        } catch (e) { /* ignore */ }
      }
    },
    getJSON: function (key, fallback) {
      var raw = util.storage.get(key);
      if (raw === null || raw === undefined) return fallback;
      try {
        return JSON.parse(raw);
      } catch (e) {
        return fallback;
      }
    },
    setJSON: function (key, value) {
      try {
        util.storage.set(key, JSON.stringify(value));
      } catch (e) { /* ignore */ }
    }
  };

  /* ------------------------------------------------------------------ text */
  var ESC = { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' };
  util.escapeHtml = function (s) {
    return String(s === undefined || s === null ? '' : s).replace(/[&<>"']/g, function (c) {
      return ESC[c];
    });
  };

  /* Tokenise *italic* and **bold** markup into characters with style flags.
   * -> [{ ch, i: bool, b: bool }]
   */
  util.formatTokens = function (text) {
    var s = String(text === undefined || text === null ? '' : text);
    var out = [];
    var bold = false, ital = false;
    for (var k = 0; k < s.length; k++) {
      var c = s.charAt(k);
      if (c === '*') {
        if (s.charAt(k + 1) === '*') {
          bold = !bold;
          k++;
          continue;
        }
        ital = !ital;
        continue;
      }
      if (c === '\\' && s.charAt(k + 1) === '*') {
        out.push({ ch: '*', i: ital, b: bold });
        k++;
        continue;
      }
      out.push({ ch: c, i: ital, b: bold });
    }
    return out;
  };

  /* Turn formatted text into safe HTML (no typewriter). */
  util.format = function (text) {
    var toks = util.formatTokens(text);
    var html = '';
    var curI = false, curB = false;
    function open(i, b) {
      return (b ? '<strong>' : '') + (i ? '<em>' : '');
    }
    function close(i, b) {
      return (i ? '</em>' : '') + (b ? '</strong>' : '');
    }
    for (var k = 0; k < toks.length; k++) {
      var t = toks[k];
      if (t.i !== curI || t.b !== curB) {
        html += close(curI, curB) + open(t.i, t.b);
        curI = t.i;
        curB = t.b;
      }
      html += t.ch === '\n' ? '<br>' : util.escapeHtml(t.ch);
    }
    html += close(curI, curB);
    return html;
  };

  /* Strip markup, for plain-text uses (aria labels, logs). */
  util.plain = function (text) {
    return util.formatTokens(text).map(function (t) { return t.ch; }).join('');
  };

  /* ------------------------------------------------------------------ DOM */
  /* util.el('div', { class: 'x', text: 'hi', on: { click: fn }, attrs }, [children]) */
  util.el = function (tag, props, children) {
    var node = document.createElement(tag);
    props = props || {};
    Object.keys(props).forEach(function (key) {
      var v = props[key];
      if (v === undefined || v === null || v === false) return;
      if (key === 'class') node.className = v;
      else if (key === 'text') node.textContent = v;
      else if (key === 'html') node.innerHTML = v;
      else if (key === 'style' && typeof v === 'object') {
        Object.keys(v).forEach(function (sk) {
          if (sk.indexOf('--') === 0) node.style.setProperty(sk, v[sk]);
          else node.style[sk] = v[sk];
        });
      } else if (key === 'on') {
        Object.keys(v).forEach(function (ev) {
          node.addEventListener(ev, v[ev]);
        });
      } else if (key === 'dataset') {
        Object.keys(v).forEach(function (dk) {
          node.dataset[dk] = v[dk];
        });
      } else if (v === true) node.setAttribute(key, '');
      else node.setAttribute(key, v);
    });
    if (children !== undefined && children !== null) {
      (Array.isArray(children) ? children : [children]).forEach(function (c) {
        if (c === null || c === undefined || c === false) return;
        node.appendChild(typeof c === 'string' ? document.createTextNode(c) : c);
      });
    }
    return node;
  };
  util.clear = function (node) {
    while (node && node.firstChild) node.removeChild(node.firstChild);
    return node;
  };

  /* A button that does not steal focus on mouse click (so Space keeps advancing
   * dialogue after you click a toolbar button), but stays keyboard focusable. */
  util.button = function (label, onClick, opts) {
    opts = opts || {};
    var b = util.el('button', {
      type: 'button',
      class: 'btn' + (opts.class ? ' ' + opts.class : ''),
      title: opts.title,
      'aria-label': opts.aria || opts.title,
      html: opts.html,
      text: opts.html ? undefined : label
    });
    if (opts.noFocus) {
      b.addEventListener('mousedown', function (e) { e.preventDefault(); });
    }
    b.addEventListener('click', function (e) {
      e.stopPropagation();
      if (b.disabled) return;
      if (Game.Audio && opts.sound !== false) util.audio('sfx', 'ui_click');
      onClick(e);
    });
    return b;
  };

  /* ------------------------------------------------------------------ timing */
  util.sleep = function (ms) {
    return new Promise(function (res) {
      setTimeout(res, Math.max(0, ms || 0));
    });
  };
  util.nextFrame = function () {
    return new Promise(function (res) {
      (window.requestAnimationFrame || setTimeout)(function () { res(); });
    });
  };

  /* ------------------------------------------------------------------ environment */
  util.isTouch = function () {
    try {
      return ('ontouchstart' in window) || (navigator.maxTouchPoints > 0) ||
        window.matchMedia('(pointer: coarse)').matches;
    } catch (e) {
      return false;
    }
  };
  util.reduceMotion = function () {
    var s = Game.state && Game.state.settings;
    return !!(s && s.reduceMotion);
  };
  util.queryParam = function (name) {
    try {
      var m = new RegExp('[?&]' + name + '=([^&#]*)').exec(window.location.search);
      return m ? decodeURIComponent(m[1]) : null;
    } catch (e) {
      return null;
    }
  };

  /* ------------------------------------------------------------------ safe module calls
   * util.audio('sfx', 'horn') calls Game.Audio.sfx('horn') if it exists; never throws.
   */
  util.audio = function (method) {
    var A = Game.Audio;
    if (!A || typeof A[method] !== 'function') return undefined;
    var args = Array.prototype.slice.call(arguments, 1);
    try {
      return A[method].apply(A, args);
    } catch (e) {
      if (Game.Debug && Game.Debug.errors) Game.Debug.errors.push('Audio.' + method + ': ' + (e && e.message));
      return undefined;
    }
  };
  /* Push current volume / mute settings into the audio module, whichever API it has. */
  util.syncAudioSettings = function () {
    var A = Game.Audio;
    var s = Game.state && Game.state.settings;
    if (!A || !s) return;
    try {
      if (typeof A.applySettings === 'function') A.applySettings(s);
      if (typeof A.setVolume === 'function') A.setVolume(s.volume);
      if (typeof A.setMuted === 'function') A.setMuted(!!s.muted);
      else if (typeof A.mute === 'function') A.mute(!!s.muted);
    } catch (e) { /* ignore */ }
  };

  /* Deterministic hash for fallback colours. */
  util.hash = function (str) {
    var h = 2166136261;
    str = String(str);
    for (var i = 0; i < str.length; i++) {
      h ^= str.charCodeAt(i);
      h = Math.imul(h, 16777619);
    }
    return h >>> 0;
  };

  Game.util = util;
})();
