/* The Wolf of Two Bloods — Game.UI
 * Builds and drives every on-screen layer: background, dialogue box with typewriter,
 * choices, chapter cards, hubs, end screen, HUD, journal, history, menu, settings,
 * toasts, confirm dialogs, error banner and the overlay layer used by mini-games.
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;
  var U = Game.util;
  var el = U.el;

  var UI = {
    inputLocked: false,
    mode: 'boot',
    auto: false,
    skip: false,
    history: [],
    toastLog: [],
    layers: {}
  };
  var L = UI.layers;

  var RUNES = '\u16A0 \u16A2 \u16A6 \u16A8 \u16B1 \u16B2';
  var CHAR_DELAY = { slow: 44, normal: 24, fast: 10, instant: 0 };

  /* ===================================================================== helpers */
  function S() { return Game.State; }
  function settings() { return (Game.state && Game.state.settings) || {}; }
  function dbg() { return Game.Debug || {}; }
  function instant() { return !!dbg().instant; }
  function reduce() { return !!settings().reduceMotion; }
  function interp(t) { return S() ? S().interpolate(t) : String(t || ''); }

  function charDelay() {
    var sp = settings().textSpeed || 'normal';
    return CHAR_DELAY[sp] !== undefined ? CHAR_DELAY[sp] : 24;
  }

  /* Fallback silhouette portrait (used when Game.Art is missing or throws). */
  function silhouette(id, mood) {
    var c = Game.Characters && Game.Characters[id];
    var col = (c && c.color) || '#8a8170';
    var beast = id === 'boar' || id === 'wolf';
    var body;
    if (beast) {
      body = '<ellipse cx="100" cy="150" rx="78" ry="48" fill="' + col + '" opacity=".55"/>' +
        '<ellipse cx="60" cy="128" rx="40" ry="32" fill="' + col + '" opacity=".75"/>' +
        '<circle cx="48" cy="120" r="4" fill="#e0702a"/>';
    } else {
      body = '<path d="M30 240 C34 186 62 166 100 164 C138 166 166 186 170 240 Z" fill="' + col + '" opacity=".55"/>' +
        '<ellipse cx="100" cy="104" rx="38" ry="46" fill="' + col + '" opacity=".8"/>' +
        '<path d="M62 96 C64 60 136 60 138 96 C130 74 70 74 62 96Z" fill="#000" opacity=".25"/>';
      if (mood === 'angry') body += '<path d="M78 98 L94 104 M122 98 L106 104" stroke="#120f0f" stroke-width="4"/>';
      if (mood === 'sad') body += '<path d="M80 104 L94 99 M120 104 L106 99" stroke="#120f0f" stroke-width="4"/>';
    }
    return '<svg viewBox="0 0 200 240" xmlns="http://www.w3.org/2000/svg" class="portrait-fallback">' +
      '<defs><radialGradient id="pfg" cx="50%" cy="40%" r="70%"><stop offset="0" stop-color="#3a3240"/>' +
      '<stop offset="1" stop-color="#121014"/></radialGradient></defs>' +
      '<rect width="200" height="240" fill="url(#pfg)"/>' + body + '</svg>';
  }

  UI.portraitHTML = function (id, mood) {
    if (!id) return '';
    if (Game.Art && typeof Game.Art.portrait === 'function') {
      try {
        var svg = Game.Art.portrait(id, mood || 'neutral');
        if (svg && typeof svg === 'string') return svg;
      } catch (e) {
        if (Game.Debug && Game.Debug.error) Game.Debug.error('Art.portrait(' + id + '): ' + (e && e.message), true);
      }
    }
    return silhouette(id, mood);
  };

  /* CSS gradient stand-in for a background key (when Game.Art is unavailable). */
  UI.fallbackGradient = function (bg) {
    bg = String(bg || 'black');
    var g;
    if (bg === 'black') return '#000';
    if (bg === 'title') g = ['#2a1a14', '#121014', '#3b1d10'];
    else if (bg === 'memory_flash') g = ['#f3ead4', '#bba987', '#6d5a44'];
    else if (/burn|fire|ember/.test(bg)) g = ['#5a1a0c', '#1b0d0a', '#9b3d12'];
    else if (/sea|cliff|fishing/.test(bg)) g = ['#0f2233', '#0a1119', '#2c4a63'];
    else if (/winter|snow|hunt/.test(bg)) g = ['#4b5866', '#1c2229', '#8a9aa8'];
    else if (/forest|grove|wood/.test(bg)) g = ['#16261a', '#0b120d', '#2e4a2c'];
    else if (/night|ruins|pen/.test(bg)) g = ['#10162a', '#07080f', '#252c48'];
    else if (/hall|yule|feast|chapel|archive/.test(bg)) g = ['#3a2412', '#140d08', '#6a3c18'];
    else if (/dawn|spring|monastery|march|ford|thing|village/.test(bg)) g = ['#4a3a2c', '#1a1612', '#8a6a46'];
    else if (/battle|aftermath|ash/.test(bg)) g = ['#3a2a24', '#141010', '#5a2a22'];
    else {
      var h = U.hash(bg) % 360;
      g = ['hsl(' + h + ',25%,18%)', '#121014', 'hsl(' + ((h + 40) % 360) + ',30%,26%)'];
    }
    return 'radial-gradient(120% 90% at 50% 110%, ' + g[2] + ' 0%, transparent 60%),' +
      'linear-gradient(180deg, ' + g[0] + ' 0%, ' + g[1] + ' 100%)';
  };

  /* ===================================================================== typewriter
   * UI.typewriter(el, text, { speed, onDone }) -> { done, finish(), cancel(), promise }
   * Splits text into per-character spans (so wrapping never jumps) and reveals them,
   * pausing briefly after punctuation. speed = ms per character (0 = instant).
   */
  UI.typewriter = function (target, text, opts) {
    opts = opts || {};
    var toks = U.formatTokens(text);
    U.clear(target);
    target.classList.add('tw');
    var spans = [];
    var parent = target, curI = false, curB = false;
    toks.forEach(function (t) {
      if (t.i !== curI || t.b !== curB) {
        parent = target;
        if (t.b) { var s = el('strong'); parent.appendChild(s); parent = s; }
        if (t.i) { var e = el('em'); parent.appendChild(e); parent = e; }
        curI = t.i; curB = t.b;
      }
      if (t.ch === '\n') { parent.appendChild(el('br')); spans.push(null); return; }
      var sp = el('span', { class: 'tw-c', text: t.ch });
      parent.appendChild(sp);
      spans.push(sp);
    });
    var speed = opts.speed !== undefined ? opts.speed : charDelay();
    var ctl = { done: false, timer: null };
    var resolveP;
    ctl.promise = new Promise(function (r) { resolveP = r; });
    var i = 0;
    function complete() {
      if (ctl.done) return;
      ctl.done = true;
      clearTimeout(ctl.timer);
      for (; i < spans.length; i++) if (spans[i]) spans[i].className = 'tw-c on';
      target.classList.add('tw-done');
      if (opts.onDone) opts.onDone();
      resolveP();
    }
    function step() {
      if (ctl.done) return;
      if (i >= spans.length) { complete(); return; }
      var t = toks[i];
      if (spans[i]) spans[i].className = 'tw-c on';
      i++;
      var next = toks[i] ? toks[i].ch : ' ';
      var d = speed;
      var c = t.ch;
      var endish = /[\s"'\u201D\u2019)]/.test(next) || i >= toks.length;
      if ((c === '.' || c === '!' || c === '?' || c === '\u2026') && endish) d = speed * 7 + 40;
      else if ((c === ',' || c === ';' || c === ':') && endish) d = speed * 3 + 20;
      else if (c === '\u2014' || c === '\u2013') d = speed * 4 + 20;
      if (opts.tick && t.ch !== ' ' && i % 3 === 0) opts.tick();
      ctl.timer = setTimeout(step, d);
    }
    ctl.finish = complete;
    ctl.cancel = function () { ctl.done = true; clearTimeout(ctl.timer); };
    if (!speed || instant() || !spans.length) complete();
    else ctl.timer = setTimeout(step, 30);
    return ctl;
  };

  /* ===================================================================== init */
  UI.init = function () {
    if (L.root) return;
    var root = document.getElementById('game');
    if (!root) {
      root = el('div', { id: 'game' });
      document.body.appendChild(root);
    }
    L.root = root;
    root.classList.add('wotb');
    if (U.isTouch()) root.classList.add('touch');

    // Background
    L.bg = el('div', { class: 'layer bg-layer' }, [
      L.bgFallback = el('div', { class: 'bg-fallback' }),
      L.bgArt = el('div', { class: 'bg-art' }),
      el('div', { class: 'bg-vignette' }),
      L.bgVeil = el('div', { class: 'bg-veil' })
    ]);

    // Dialogue + choices
    L.portrait = el('div', { class: 'dlg-portrait', 'aria-hidden': 'true' }, [el('div', { class: 'portrait-frame' })]);
    L.name = el('div', { class: 'dlg-name' });
    L.lang = el('div', { class: 'dlg-lang' });
    L.text = el('div', { class: 'dlg-text', 'aria-live': 'polite' });
    L.next = el('div', { class: 'dlg-next', 'aria-hidden': 'true', text: '\u25BC' });
    L.dlg = el('div', { class: 'dlg hidden', role: 'region', 'aria-label': 'Dialogue' }, [
      el('div', { class: 'dlg-rune dlg-rune-l', text: '\u16A0', 'aria-hidden': 'true' }),
      el('div', { class: 'dlg-rune dlg-rune-r', text: '\u16B1', 'aria-hidden': 'true' }),
      L.portrait,
      el('div', { class: 'dlg-body' }, [
        el('div', { class: 'dlg-head' }, [L.name, L.lang]),
        L.text
      ]),
      L.next
    ]);
    L.choicePrompt = el('div', { class: 'choice-prompt' });
    L.choiceTimer = el('div', { class: 'choice-timer hidden' }, [el('div', { class: 'choice-timer-fill' }), el('span', { class: 'choice-timer-label' })]);
    L.choiceList = el('div', { class: 'choice-list', role: 'listbox' });
    L.choices = el('div', { class: 'choices hidden', role: 'dialog', 'aria-label': 'Choose' }, [L.choicePrompt, L.choiceTimer, L.choiceList]);
    L.play = el('div', { class: 'layer play-layer' }, [L.choices, L.dlg]);

    // Hub, end, title, card, cutscene, overlays, dialog, toasts, errors
    L.hub = el('div', { class: 'layer hub-layer hidden' });
    L.end = el('div', { class: 'layer end-layer hidden' });
    L.title = el('div', { class: 'layer title-layer hidden' });
    L.card = el('div', { class: 'layer card-layer hidden' });
    L.cutscene = el('div', { class: 'layer cutscene-layer hidden' });
    L.overlays = el('div', { class: 'layer overlay-layer' });
    L.panels = el('div', { class: 'layer panel-layer hidden' });
    L.dialog = el('div', { class: 'layer dialog-layer hidden' });
    L.toasts = el('div', { class: 'toast-layer', 'aria-live': 'polite' });
    L.errors = el('div', { class: 'error-layer' });

    // Top bar
    var tb = function (label, key, fn, cls, title) {
      return U.button(label, fn, { noFocus: true, class: 'tb-btn ' + (cls || ''), title: title + ' (' + key + ')', sound: false });
    };
    L.autoBtn = tb('Auto', 'A', function () { UI.setAuto(!UI.auto); }, 'tb-auto', 'Auto-advance lines');
    L.skipBtn = tb('Skip', 'S', function () { UI.setSkip(!UI.skip); }, 'tb-skip', 'Fast-forward until the next choice');
    L.logBtn = tb('Log', 'L', function () { UI.openPanel('history'); }, 'tb-log', 'History');
    L.hudBtn = tb('Standing', 'H', function () { UI.toggleHUD(); }, 'tb-hud', 'Standing and status');
    L.journalBtn = tb('Journal', 'J', function () { UI.openPanel('journal'); }, 'tb-journal', 'Journal');
    L.menuBtn = tb('Menu', 'Esc', function () { UI.openPanel('menu'); }, 'tb-menu', 'Menu');
    L.hudBtn.innerHTML = '<span class="tb-ico">\u16DF</span><span class="tb-lbl">Standing</span>';
    L.journalBtn.innerHTML = '<span class="tb-ico">\u16A8</span><span class="tb-lbl">Journal</span>';
    L.menuBtn.innerHTML = '<span class="tb-ico">\u2261</span><span class="tb-lbl">Menu</span>';
    L.topbar = el('div', { class: 'topbar' }, [
      el('div', { class: 'tb-group tb-left' }, [L.autoBtn, L.skipBtn, L.logBtn]),
      L.chapterLabel = el('div', { class: 'tb-chapter', 'aria-hidden': 'true' }),
      el('div', { class: 'tb-group tb-right' }, [L.hudBtn, L.journalBtn, L.menuBtn])
    ]);

    L.hud = buildHUD();

    [L.bg, L.play, L.hub, L.end, L.title, L.topbar, L.hud, L.card, L.panels, L.cutscene,
      L.overlays, L.dialog, L.toasts, L.errors].forEach(function (n) { root.appendChild(n); });

    root.addEventListener('click', onRootClick);
    // Focus changes must never scroll the fixed stage sideways.
    root.addEventListener('scroll', function () { if (root.scrollLeft || root.scrollTop) { root.scrollLeft = 0; root.scrollTop = 0; } });
    document.addEventListener('keydown', onKey);
    document.addEventListener('keyup', onKeyUp);
    window.addEventListener('blur', function () { holdSkip = false; });
    UI.setMode('boot');
    UI.refreshHUD();
  };

  /* ===================================================================== modes */
  UI.setMode = function (mode) {
    UI.mode = mode;
    var r = L.root;
    if (!r) return;
    ['boot', 'title', 'play', 'hub', 'end'].forEach(function (m) { r.classList.toggle('mode-' + m, m === mode); });
    L.title.classList.toggle('hidden', mode !== 'title');
    L.hub.classList.toggle('hidden', mode !== 'hub');
    L.end.classList.toggle('hidden', mode !== 'end');
    if (mode !== 'play') {
      L.choices.classList.add('hidden');
    }
    if (mode === 'title' || mode === 'boot') {
      UI.toggleHUD(false);
      L.dlg.classList.add('hidden');
    }
  };

  UI.setChapterLabel = function (text) {
    if (L.chapterLabel) L.chapterLabel.textContent = text || '';
  };

  /* Clear everything transient (used when returning to the title or loading). */
  UI.reset = function () {
    stopLine();
    if (curChoice) { curChoice.cleanup(); curChoice = null; }
    if (curCard) { curCard.finish(true); curCard = null; }
    L.choices.classList.add('hidden');
    L.dlg.classList.add('hidden');
    U.clear(L.hub); U.clear(L.end);
    UI.closePanel(true);
    UI.closeDialog(false);
    UI.setAuto(false); UI.setSkip(false);
    if (Game.Cutscene && Game.Cutscene.abort) { try { Game.Cutscene.abort(); } catch (e) { /* ignore */ } }
    Array.prototype.slice.call(L.overlays.children).forEach(function (o) { UI.closeOverlay(o); });
    UI.inputLocked = false;
    UI.setChapterLabel('');
  };

  /* ===================================================================== background */
  var artMount = null, lastBg = null;
  UI.currentBackground = function () { return lastBg ? U.clone(lastBg) : null; };
  UI.setBackground = function (o) {
    o = o || {};
    var bg = o.bg || 'black';
    var spec = { bg: bg, fx: o.fx || 'none', camera: reduce() ? 'static' : (o.camera || 'static') };
    var changed = !lastBg || lastBg.bg !== bg;
    lastBg = { bg: bg, fx: spec.fx, camera: o.camera || 'static' };
    if (changed && !reduce() && !instant() && UI.mode !== 'boot') {
      L.bgVeil.classList.remove('dip');
      void L.bgVeil.offsetWidth;
      L.bgVeil.classList.add('dip');
    }
    var useArt = false;
    if (Game.Art && typeof Game.Art.mount === 'function') {
      var has = typeof Game.Art.has === 'function' ? Game.Art.has(bg) : true;
      if (has) {
        try {
          if (!artMount) artMount = Game.Art.mount(L.bgArt, spec);
          else artMount.set(spec);
          useArt = true;
        } catch (e) {
          if (Game.Debug && Game.Debug.error) Game.Debug.error('Art.mount/set(' + bg + '): ' + (e && e.message), true);
          useArt = false;
        }
      }
    }
    L.bg.classList.toggle('has-art', useArt);
    L.bgFallback.style.background = UI.fallbackGradient(bg);
    L.bg.dataset.bg = bg;
    L.bg.dataset.fx = spec.fx;
  };

  /* ===================================================================== dialogue */
  var curLine = null, holdSkip = false, lastPortraitKey = '';

  function stopLine() {
    if (!curLine) return;
    if (curLine.tw) curLine.tw.cancel();
    clearTimeout(curLine.autoTimer);
    curLine = null;
  }

  function pushHistory(entry) {
    UI.history.push(entry);
    if (UI.history.length > 100) UI.history.splice(0, UI.history.length - 100);
  }
  UI.pushHistory = pushHistory;

  function speakerInfo(line) {
    var kind = line.kind || 'say';
    if (kind === 'narrate') return { id: 'narrator', name: '', color: '#e8dcc0', portrait: null };
    if (kind === 'think') return Game.Characters.resolve('player');
    return Game.Characters.resolve(line.who, line.name);
  }

  function skipping() { return UI.skip || holdSkip; }

  UI.showLine = function (line) {
    line = line || {};
    var kind = line.kind || 'say';
    var text = interp(line.text);
    var sp = speakerInfo(line);
    var langLabel = line.lang === 'norse' ? '(in Norse)' : line.lang === 'english' ? '(in English)' : '';
    pushHistory({ kind: kind, name: kind === 'think' ? sp.name + ' (thinking)' : sp.name, color: sp.color, text: text, lang: langLabel });
    if (UI.mode !== 'play') UI.setMode('play');
    stopLine();
    L.choices.classList.add('hidden');
    L.root.classList.remove('choosing');

    if (instant()) {
      L.text.innerHTML = U.format(text);
      return Promise.resolve();
    }

    L.dlg.classList.remove('hidden', 'k-say', 'k-narrate', 'k-think', 'no-portrait');
    L.dlg.classList.add('k-' + kind);
    L.dlg.style.setProperty('--sc', sp.color || '#e8dcc0');
    // Portrait
    var frame = L.portrait.firstChild;
    if (sp.portrait && kind !== 'narrate') {
      var key = sp.portrait + '|' + (line.mood || 'neutral');
      if (key !== lastPortraitKey) {
        frame.innerHTML = UI.portraitHTML(sp.portrait, line.mood || 'neutral');
        lastPortraitKey = key;
        if (!reduce()) {
          frame.classList.remove('pop');
          void frame.offsetWidth;
          frame.classList.add('pop');
        }
      }
    } else {
      L.dlg.classList.add('no-portrait');
      frame.innerHTML = '';
      lastPortraitKey = '';
    }
    L.name.textContent = kind === 'narrate' ? '' : sp.name;
    L.name.classList.toggle('hidden', kind === 'narrate');
    L.lang.textContent = kind === 'think' ? '(thinking)' : langLabel;
    L.lang.classList.toggle('hidden', !L.lang.textContent);
    L.dlg.classList.remove('ready');

    return new Promise(function (resolve) {
      var line_ = { resolve: resolve, tw: null, autoTimer: null };
      curLine = line_;
      function onDone() {
        if (curLine !== line_) return;
        L.dlg.classList.add('ready');
        scheduleAuto();
      }
      line_.tw = UI.typewriter(L.text, text, { speed: skipping() ? 0 : charDelay(), onDone: onDone });
    });
  };

  function scheduleAuto() {
    if (!curLine || !curLine.tw || !curLine.tw.done) return;
    clearTimeout(curLine.autoTimer);
    var ln = curLine;
    if (skipping()) {
      ln.autoTimer = setTimeout(function () { if (curLine === ln && !UI.modalOpen()) UI.advance(); else scheduleAuto(); }, 70);
    } else if (UI.auto) {
      var chars = U.plain(L.text.textContent).length;
      ln.autoTimer = setTimeout(function () {
        if (curLine !== ln) return;
        if (UI.modalOpen()) { scheduleAuto(); return; }
        UI.advance();
      }, Math.max(1500, 900 + chars * 34));
    }
  }

  /* Complete the current line, or advance past it if it is already complete. */
  UI.advance = function () {
    if (curCard) { curCard.finish(); return true; }
    if (!curLine) return false;
    if (curLine.tw && !curLine.tw.done) { curLine.tw.finish(); return true; }
    var ln = curLine;
    clearTimeout(ln.autoTimer);
    curLine = null;
    L.dlg.classList.remove('ready');
    ln.resolve();
    return true;
  };

  UI.setAuto = function (on) {
    UI.auto = !!on;
    if (L.autoBtn) { L.autoBtn.classList.toggle('on', UI.auto); L.autoBtn.setAttribute('aria-pressed', UI.auto ? 'true' : 'false'); }
    if (UI.auto && UI.skip) UI.setSkip(false);
    scheduleAuto();
  };
  UI.setSkip = function (on) {
    UI.skip = !!on;
    if (L.skipBtn) { L.skipBtn.classList.toggle('on', UI.skip); L.skipBtn.setAttribute('aria-pressed', UI.skip ? 'true' : 'false'); }
    if (UI.skip) {
      if (UI.auto) UI.setAuto(false);
      if (curLine && curLine.tw && !curLine.tw.done) curLine.tw.finish();
      scheduleAuto();
    }
  };
  UI.isSkipping = skipping;

  /* ===================================================================== choices */
  var curChoice = null;

  /* -> [{ opt, index, visible, locked }] */
  UI.optionStates = function (options) {
    return (options || []).map(function (opt, index) {
      var visible = opt.if === undefined ? true : S().check(opt.if);
      var locked = opt.requires === undefined ? false : !S().check(opt.requires);
      return { opt: opt, index: index, visible: visible, locked: locked };
    });
  };

  /* Pick an option for Debug.autoChoose among [{index, opt}] -> original index */
  UI.autoPick = function (mode, avail, options) {
    if (!avail.length) return -1;
    if (typeof mode === 'function') {
      var r;
      try { r = mode(options, avail.map(function (a) { return a.index; })); } catch (e) { r = undefined; }
      if (typeof r === 'number' && avail.some(function (a) { return a.index === r; })) return r;
      return avail[0].index;
    }
    if (mode === 'last') return avail[avail.length - 1].index;
    if (mode === 'random') return avail[Math.floor(U.rng() * avail.length)].index;
    return avail[0].index;
  };

  UI.hintText = function (opt) {
    var mode = settings().hints || 'arrows';
    if (mode === 'off') return '';
    var parts = S().describeEffects(opt.effects).map(function (d) {
      if (mode === 'full') return '<span class="hint-part" style="--hc:' + d.color + '">' + U.escapeHtml(d.label) + '</span>';
      var arrow = d.kind === 'name' ? '' : (d.delta > 0 ? ' \u25B2' : ' \u25BC');
      var nm = d.kind === 'name' ? d.name : d.name;
      return '<span class="hint-part ' + (d.kind === 'name' ? '' : d.delta > 0 ? 'up' : 'down') + '" style="--hc:' + d.color + '">' + U.escapeHtml(nm + arrow) + '</span>';
    });
    var html = parts.join('<span class="hint-sep"> \u00B7 </span>');
    if (opt.hint) html += (html ? '<span class="hint-sep"> \u00B7 </span>' : '') + '<span class="hint-extra">' + U.format(interp(opt.hint)) + '</span>';
    return html;
  };

  UI.showChoices = function (node) {
    node = node || {};
    var options = node.options || [];
    var states = UI.optionStates(options);
    var visible = states.filter(function (s) { return s.visible; });
    var avail = visible.filter(function (s) { return !s.locked; });
    if (!avail.length) return Promise.resolve(-1);

    var ad = dbg().autoChoose;
    if (ad) return Promise.resolve(UI.autoPick(ad, avail, options));

    if (UI.skip) UI.setSkip(false);
    holdSkip = false;
    if (UI.mode !== 'play') UI.setMode('play');
    stopLine();
    L.dlg.classList.remove('ready');
    L.root.classList.add('choosing');
    L.choicePrompt.innerHTML = node.prompt ? U.format(interp(node.prompt)) : '';
    L.choicePrompt.classList.toggle('hidden', !node.prompt);
    U.clear(L.choiceList);
    var buttons = [];
    var born = Date.now();

    return new Promise(function (resolve) {
      var finished = false;
      var timerRAF = null;
      function pick(s, how) {
        if (finished || s.locked) return;
        if (how !== 'timer' && Date.now() - born < 280) return; // guard against double taps
        finished = true;
        cleanup();
        var b = buttons[visible.indexOf(s)];
        if (b) b.classList.add('picked');
        pushHistory({ kind: 'choice', name: '', color: '#c9a24a', text: interp(s.opt.text) });
        U.audio('sfx', 'choice');
        var delay = instant() || reduce() ? 0 : 180;
        setTimeout(function () {
          L.choices.classList.add('hidden');
          L.root.classList.remove('choosing');
          curChoice = null;
          resolve(s.index);
        }, delay);
      }
      function cleanup() {
        if (timerRAF) cancelAnimationFrame(timerRAF);
        timerRAF = null;
      }
      visible.forEach(function (s, vi) {
        var hint = s.locked ? '' : UI.hintText(s.opt);
        var b = el('button', {
          type: 'button', class: 'choice' + (s.locked ? ' locked' : ''), role: 'option',
          'aria-disabled': s.locked ? 'true' : 'false'
        }, [
          el('span', { class: 'choice-num', text: String(vi + 1), 'aria-hidden': 'true' }),
          el('span', { class: 'choice-body' }, [
            el('span', { class: 'choice-text', html: U.format(interp(s.opt.text)) }),
            s.locked ? el('span', { class: 'choice-lock', html: '<span class="lock-badge">Locked</span> ' + U.escapeHtml(interp(s.opt.requiresText || 'Requirements not met')) }) : null,
            hint ? el('span', { class: 'choice-hint', html: hint }) : null
          ])
        ]);
        b.addEventListener('click', function (e) { e.stopPropagation(); pick(s, 'click'); });
        L.choiceList.appendChild(b);
        buttons.push(b);
      });

      // Timer
      var timer = Number(node.timer) || 0;
      L.choiceTimer.classList.toggle('hidden', !timer);
      if (timer) {
        var fill = L.choiceTimer.firstChild, label = L.choiceTimer.lastChild;
        var elapsed = 0, last = performance.now();
        var defS = avail.filter(function (s) { return s.opt.default; })[0] || avail[0];
        var tickT = function (now) {
          if (finished) return;
          var dt = now - last; last = now;
          if (!UI.modalOpen()) elapsed += dt;
          var left = Math.max(0, timer * 1000 - elapsed);
          var frac = left / (timer * 1000);
          fill.style.transform = 'scaleX(' + frac.toFixed(4) + ')';
          L.choiceTimer.classList.toggle('urgent', frac < 0.3);
          label.textContent = Math.ceil(left / 1000) + 's';
          if (left <= 0) { pick(defS, 'timer'); return; }
          timerRAF = requestAnimationFrame(tickT);
        };
        fill.style.transform = 'scaleX(1)';
        timerRAF = requestAnimationFrame(tickT);
      }

      L.choices.classList.remove('hidden');
      L.choices.scrollTop = 0;
      curChoice = {
        pickNumber: function (n) { var s = visible[n - 1]; if (s) pick(s, 'key'); },
        buttons: buttons,
        cleanup: function () { finished = true; cleanup(); L.choices.classList.add('hidden'); L.root.classList.remove('choosing'); }
      };
      if (!reduce()) {
        L.choices.classList.remove('enter');
        void L.choices.offsetWidth;
        L.choices.classList.add('enter');
      }
    });
  };

  function moveChoiceFocus(dir) {
    if (!curChoice) return;
    var bs = curChoice.buttons.filter(function (b) { return !b.classList.contains('locked'); });
    if (!bs.length) return;
    var i = bs.indexOf(document.activeElement);
    i = i < 0 ? (dir > 0 ? 0 : bs.length - 1) : (i + dir + bs.length) % bs.length;
    bs[i].focus({ preventScroll: true });
  }

  /* ===================================================================== chapter card */
  var curCard = null;
  UI.chapterCard = function (c) {
    c = c || {};
    if (instant()) return Promise.resolve();
    stopLine();
    L.dlg.classList.add('hidden');
    U.clear(L.card);
    var placeYear = [c.place, c.year].filter(Boolean).join(' \u00B7 ');
    var inner = el('div', { class: 'card-inner' }, [
      el('div', { class: 'card-runes', text: RUNES, 'aria-hidden': 'true' }),
      c.act ? el('div', { class: 'card-act', text: interp(c.act) }) : null,
      el('h1', { class: 'card-title', html: U.format(interp(c.title || '')) }),
      el('div', { class: 'rune-divider', 'aria-hidden': 'true' }, [el('span', { text: '\u16DF' })]),
      c.subtitle ? el('div', { class: 'card-sub', html: U.format(interp(c.subtitle)) }) : null,
      placeYear ? el('div', { class: 'card-place', text: placeYear }) : null
    ]);
    L.card.appendChild(inner);
    L.card.appendChild(el('div', { class: 'card-hint', text: U.isTouch() ? 'Tap to continue' : 'Click or press Space' }));
    L.card.classList.remove('hidden', 'out');
    L.card.classList.toggle('rm', reduce());
    void L.card.offsetWidth;
    L.card.classList.add('in');
    U.audio('sfx', 'chapter');
    UI.setChapterLabel([c.act, c.title].filter(Boolean).join(' \u00B7 '));

    return new Promise(function (resolve) {
      var done = false, t1;
      var hold = skipping() ? 1100 : 4000;
      var card = {
        finish: function (silent) {
          if (done) return;
          done = true;
          clearTimeout(t1);
          L.card.classList.remove('in');
          L.card.classList.add('out');
          var ms = reduce() || silent ? 0 : 650;
          setTimeout(function () {
            L.card.classList.add('hidden');
            L.card.classList.remove('out');
            if (curCard === card) curCard = null;
            resolve();
          }, ms);
        }
      };
      curCard = card;
      var born = Date.now();
      L.card.onclick = function (e) { e.stopPropagation(); if (Date.now() - born > 400) card.finish(); };
      t1 = setTimeout(function () { card.finish(); }, hold + (reduce() ? 0 : 900));
    });
  };

  /* ===================================================================== hub */
  var curHub = null;
  UI.showHub = function (node) {
    node = node || {};
    stopLine();
    var st = Game.state;
    var opts = (node.options || []).filter(function (o) {
      if (o.done && st.flags[o.done]) return false;
      return o.if === undefined ? true : S().check(o.if);
    });
    var cont = node.continue || null;

    var ad = dbg().autoChoose;
    if (ad) {
      var visited = Game.Debug.autoVisited || (Game.Debug.autoVisited = {});
      var key = (node.id || st.scene) + '>';
      var fresh_ = opts.filter(function (o) { return !visited[key + o.scene]; });
      var list = fresh_.map(function (o, i) { return { index: i, opt: o }; });
      if (cont) list.push({ index: list.length, opt: cont, isContinue: true });
      var all = list.map(function (x) { return x.opt; });
      var pickI = UI.autoPick(ad, list, all);
      var chosen = list[pickI] || list[list.length - 1];
      if (!chosen) return Promise.resolve({ scene: null });
      if (!chosen.isContinue) visited[key + chosen.opt.scene] = true;
      return Promise.resolve({ scene: chosen.opt.scene, isContinue: !!chosen.isContinue });
    }

    if (node.bg) UI.setBackground({ bg: node.bg, fx: node.fx, camera: node.camera });
    U.clear(L.hub);
    var cards = [];
    return new Promise(function (resolve) {
      var finished = false;
      function go(scene, isContinue) {
        if (finished) return;
        finished = true;
        curHub = null;
        U.audio('sfx', 'choice');
        pushHistory({ kind: 'choice', name: '', color: '#c9a24a', text: isContinue ? (cont.text || 'Continue') : (opts.filter(function (o) { return o.scene === scene; })[0] || {}).text });
        resolve({ scene: scene, isContinue: !!isContinue });
      }
      var list = el('div', { class: 'hub-options' });
      opts.forEach(function (o, i) {
        var c = el('button', { type: 'button', class: 'hub-card' }, [
          el('span', { class: 'hub-num', text: String(i + 1), 'aria-hidden': 'true' }),
          el('span', { class: 'hub-card-body' }, [
            o.tag ? el('span', { class: 'hub-tag tag-' + String(o.tag).toLowerCase().replace(/[^a-z]+/g, '-'), text: o.tag }) : null,
            el('span', { class: 'hub-card-text', html: U.format(interp(o.text)) }),
            o.desc ? el('span', { class: 'hub-card-desc', html: U.format(interp(o.desc)) }) : null
          ]),
          el('span', { class: 'hub-arrow', text: '\u203A', 'aria-hidden': 'true' })
        ]);
        c.addEventListener('click', function (e) { e.stopPropagation(); go(o.scene, false); });
        list.appendChild(c);
        cards.push({ el: c, scene: o.scene });
      });
      if (!opts.length) list.appendChild(el('div', { class: 'hub-empty', text: 'Nothing else calls for you here. The road goes on.' }));
      var contBtn = cont ? U.button(interp(cont.text || 'Continue the story'), function () {
        if (finished) return;
        if (cont.confirm) {
          UI.confirm('Continue the story? Unfinished side quests in this hub may be lost.', { yes: 'Continue', no: 'Stay a while' })
            .then(function (ok) { if (ok) go(cont.scene, true); });
        } else go(cont.scene, true);
      }, { class: 'hub-continue primary' }) : null;
      if (contBtn) contBtn.innerHTML = '<span class="hub-cont-ico" aria-hidden="true">\u16B1</span> ' + U.escapeHtml(interp(cont.text || 'Continue the story')) + ' <span class="hub-arrow" aria-hidden="true">\u00BB</span>';
      var panel = el('div', { class: 'hub-panel' }, [
        el('div', { class: 'hub-runes', text: RUNES, 'aria-hidden': 'true' }),
        el('h2', { class: 'hub-title', html: U.format(interp(node.title || '')) }),
        node.text ? el('div', { class: 'hub-text', html: U.format(interp(node.text)) }) : null,
        el('div', { class: 'hub-sub', text: opts.length ? 'Where will you go?' : '' }),
        list,
        contBtn ? el('div', { class: 'hub-foot' }, [contBtn]) : null
      ]);
      L.hub.appendChild(panel);
      UI.setMode('hub');
      L.dlg.classList.add('hidden');
      panel.scrollTop = 0;
      curHub = {
        pickNumber: function (n) { var c = cards[n - 1]; if (c) go(c.scene, false); },
        cont: contBtn
      };
    });
  };

  /* ===================================================================== end screen */
  UI.nameVerdict = function (v) {
    if (v === undefined) v = Game.state.name;
    if (v <= -3) return { who: 'Ulfr', text: 'They call you Ulfr' };
    if (v >= 3) return { who: 'Aldric', text: 'They call you Aldric' };
    return { who: 'Both', text: 'Both names fit you' };
  };

  function factionRows(st) {
    return S().FACTIONS.map(function (f) {
      var v = st.factions[f];
      var tier = S().tierOf(v);
      var left = v >= 0 ? 50 : 50 + v / 2;
      var width = Math.abs(v) / 2;
      return el('div', { class: 'fac', style: { '--fc': S().FACTION_COLORS[f] } }, [
        el('div', { class: 'fac-top' }, [
          el('span', { class: 'fac-name', text: S().FACTION_NAMES[f] }),
          el('span', { class: 'fac-tier tier-' + tier.toLowerCase().replace(/[^a-z]/g, ''), text: tier }),
          el('span', { class: 'fac-val', text: (v > 0 ? '+' : '') + v })
        ]),
        el('div', { class: 'fac-bar' }, [
          el('div', { class: 'fac-ticks' }),
          el('div', { class: 'fac-zero' }),
          el('div', { class: 'fac-fill' + (v < 0 ? ' neg' : ''), style: { left: left + '%', width: width + '%' } })
        ])
      ]);
    });
  }

  function nameMeter(v) {
    var pos = (U.clamp(v, -10, 10) + 10) / 20 * 100;
    return el('div', { class: 'name-meter' }, [
      el('span', { class: 'nm-end nm-ulfr', text: 'Ulfr' }),
      el('div', { class: 'nm-track', role: 'img', 'aria-label': 'Name meter ' + v }, [
        el('div', { class: 'nm-arrow nm-al', text: '\u25C4' }),
        el('div', { class: 'nm-line' }),
        el('div', { class: 'nm-dot', style: { left: pos + '%' } }),
        el('div', { class: 'nm-arrow nm-ar', text: '\u25BA' })
      ]),
      el('span', { class: 'nm-end nm-aldric', text: 'Aldric' })
    ]);
  }

  function oathPips(n) {
    var w = el('div', { class: 'oath-pips', role: 'img', 'aria-label': n + ' of 5 Oath-Tokens' });
    for (var i = 0; i < 5; i++) w.appendChild(el('span', { class: 'pip' + (i < n ? ' on' : ''), text: '\u16DF' }));
    return w;
  }

  UI.showEnd = function (node) {
    node = node || {};
    stopLine();
    // The summary says it all: clear pending standing toasts so they do not cover it
    // (they stay in the toast log).
    toastQueue.length = 0;
    U.clear(L.toasts);
    var st = Game.state;
    U.clear(L.end);
    var verdict = UI.nameVerdict(st.name);
    var lines = (node.summary || []).filter(function (s) { return S().check(s.if); });
    var next = node.next;
    var nextTitle = '', nextText = '';
    if (typeof next === 'string') nextText = next;
    else if (next && typeof next === 'object') { nextTitle = next.title || ''; nextText = next.text || ''; }

    return new Promise(function (resolve) {
      var replayBtn = U.button('Replay Act', function () {
        UI.confirm('Replay this act from its beginning? Your current progress stays in your saves.', { yes: 'Replay', no: 'Cancel' })
          .then(function (ok) { if (ok) resolve('replay'); });
      }, { class: 'end-btn' });
      var titleBtn = U.button('Return to Title', function () { resolve('title'); }, { class: 'end-btn primary' });
      var inner = el('div', { class: 'end-inner' }, [
        el('div', { class: 'end-runes', text: RUNES, 'aria-hidden': 'true' }),
        el('h1', { class: 'end-title', html: U.format(interp(node.title || 'The End')) }),
        node.text ? el('div', { class: 'end-text', html: U.format(interp(node.text)) }) : null,
        el('div', { class: 'end-grid' }, [
          el('section', { class: 'end-box end-standing' }, [el('h3', { text: 'Standing' })].concat(factionRows(st))),
          el('section', { class: 'end-box end-self' }, [
            el('h3', { text: 'The Name' }),
            el('div', { class: 'end-verdict v-' + verdict.who.toLowerCase(), text: verdict.text }),
            nameMeter(st.name),
            el('h3', { text: 'Oath-Tokens' }),
            oathPips(st.oath),
            el('div', { class: 'end-oath-note', text: st.oath + ' of 5 of your father\u2019s sworn men' }),
            el('div', { class: 'end-stats' }, [
              el('div', { class: 'stat' }, [el('span', { class: 'stat-k', text: 'Silver' }), el('span', { class: 'stat-v', text: String(st.silver) })]),
              el('div', { class: 'stat' }, [el('span', { class: 'stat-k', text: 'Choices made' }), el('span', { class: 'stat-v', text: String(st.choicesLog.length) })]),
              el('div', { class: 'stat' }, [el('span', { class: 'stat-k', text: 'Quests done' }), el('span', { class: 'stat-v', text: String(Object.keys(st.quests).filter(function (k) { return st.quests[k].status === 'done'; }).length) })])
            ])
          ])
        ]),
        lines.length ? el('section', { class: 'end-box end-summary' }, [
          el('h3', { text: 'Your Story So Far' }),
          el('ul', {}, lines.map(function (s) { return el('li', { html: U.format(interp(s.text)) }); }))
        ]) : null,
        nextText ? el('section', { class: 'end-next' }, [
          el('div', { class: 'end-next-kicker', text: nextTitle ? interp(nextTitle) : 'Coming next' }),
          el('div', { class: 'end-next-text', html: U.format(interp(nextText)) })
        ]) : null,
        el('div', { class: 'end-buttons' }, [titleBtn, replayBtn])
      ]);
      L.end.appendChild(inner);
      UI.setMode('end');
      L.dlg.classList.add('hidden');
      L.end.scrollTop = 0;
      U.audio('sfx', 'chapter');
    });
  };

  /* ===================================================================== toasts */
  var TOAST_ICON = { up: '\u25B2', down: '\u25BC', item: '\u2726', oath: '\u16DF', quest: '\u16B1', journal: '\u16A8', name: '\u16B9', info: '\u2022' };
  /* Toasts are queued and revealed one after another (a choice that changes five things
   * produces five toasts in a short cascade rather than a single unreadable pile). */
  var toastQueue = [], toastPumping = false;
  UI.toast = function (text, kind, opts) {
    opts = opts || {};
    kind = kind || 'info';
    UI.toastLog.push({ text: text, kind: kind, t: Date.now() });
    if (UI.toastLog.length > 200) UI.toastLog.shift();
    if (!L.toasts) return;
    toastQueue.push({ text: text, kind: kind, opts: opts });
    if (toastQueue.length > 12) toastQueue.splice(0, toastQueue.length - 12);
    pumpToasts();
  };
  function pumpToasts() {
    if (toastPumping) return;
    var next = toastQueue.shift();
    if (!next) return;
    showToast(next.text, next.kind, next.opts);
    toastPumping = true;
    setTimeout(function () { toastPumping = false; pumpToasts(); }, instant() || reduce() ? 40 : 230);
  }
  function showToast(text, kind, opts) {
    var t = el('div', { class: 'toast t-' + kind, role: 'status', style: opts.color ? { '--tc': opts.color } : null }, [
      el('span', { class: 'toast-ico', text: TOAST_ICON[kind] || '\u2022', 'aria-hidden': 'true' }),
      el('span', { class: 'toast-body' }, [
        el('span', { class: 'toast-text', text: text }),
        opts.sub ? el('span', { class: 'toast-sub', text: opts.sub }) : null
      ])
    ]);
    L.toasts.appendChild(t);
    var maxToasts = window.innerWidth < 600 || window.innerHeight < 500 ? 3 : 5;
    while (L.toasts.children.length > maxToasts) L.toasts.removeChild(L.toasts.firstChild);
    if (kind === 'down') U.audio('sfx', 'standing_down');
    else if (kind === 'up' || kind === 'oath' || kind === 'item' || kind === 'quest') U.audio('sfx', 'standing_up');
    var life = instant() ? 1200 : kind === 'quest' || kind === 'oath' ? 4800 : 3800;
    t.addEventListener('click', function (e) { e.stopPropagation(); dismiss(); });
    var gone = false;
    function dismiss() {
      if (gone) return;
      gone = true;
      t.classList.add('out');
      setTimeout(function () { if (t.parentNode) t.parentNode.removeChild(t); }, reduce() ? 0 : 320);
    }
    setTimeout(dismiss, life);
    return t;
  }

  /* ===================================================================== HUD */
  function buildHUD() {
    var h = el('aside', { class: 'hud-panel', 'aria-label': 'Standing', 'aria-hidden': 'true' });
    h.addEventListener('click', function (e) { e.stopPropagation(); });
    return h;
  }
  UI.hudOpen = false;
  UI.toggleHUD = function (force) {
    UI.hudOpen = force === undefined ? !UI.hudOpen : !!force;
    if (!L.hud) return;
    L.hud.classList.toggle('open', UI.hudOpen);
    L.hud.setAttribute('aria-hidden', UI.hudOpen ? 'false' : 'true');
    if (L.hudBtn) L.hudBtn.classList.toggle('on', UI.hudOpen);
    if (UI.hudOpen) UI.refreshHUD();
    L.root.classList.toggle('hud-open', UI.hudOpen);
  };
  UI.refreshHUD = function () {
    if (!L.hud || !Game.state) return;
    var st = Game.state;
    U.clear(L.hud);
    var verdict = UI.nameVerdict(st.name);
    var hpPct = Math.round(st.hp / Math.max(1, st.maxHp) * 100);
    var closeB = U.button('\u00D7', function () { UI.toggleHUD(false); }, { class: 'icon-btn hud-close', title: 'Close (H)', aria: 'Close standing panel', noFocus: true });
    L.hud.appendChild(el('div', { class: 'hud-head' }, [el('h2', { text: 'Standing' }), closeB]));
    L.hud.appendChild(el('div', { class: 'hud-who' }, [
      el('span', { class: 'hud-pname', text: st.playerName }),
      el('span', { class: 'hud-weapon', text: (S().WEAPON_NAMES[st.weapon] || st.weapon) })
    ]));
    var facs = el('div', { class: 'hud-factions' }, factionRows(st));
    L.hud.appendChild(facs);
    L.hud.appendChild(el('div', { class: 'hud-sec' }, [
      el('div', { class: 'hud-k', text: 'Name' }),
      nameMeter(st.name),
      el('div', { class: 'hud-verdict v-' + verdict.who.toLowerCase(), text: verdict.text })
    ]));
    L.hud.appendChild(el('div', { class: 'hud-sec hud-oath' }, [
      el('div', { class: 'hud-k', text: 'Oath-Tokens' }),
      oathPips(st.oath)
    ]));
    L.hud.appendChild(el('div', { class: 'hud-sec hud-stats' }, [
      el('div', { class: 'stat' }, [el('span', { class: 'stat-k', text: 'Silver' }), el('span', { class: 'stat-v silver', text: String(st.silver) })]),
      el('div', { class: 'stat stat-hp' }, [
        el('span', { class: 'stat-k', text: 'Health' }),
        el('div', { class: 'hp-bar', role: 'img', 'aria-label': 'Health ' + st.hp + ' of ' + st.maxHp }, [
          el('div', { class: 'hp-fill', style: { width: hpPct + '%' } })
        ]),
        el('span', { class: 'stat-v', text: st.hp + '/' + st.maxHp })
      ])
    ]));
  };

  /* ===================================================================== panels */
  var curPanel = null;
  UI.modalOpen = function () {
    return !!curPanel || !!curDialog;
  };
  UI.panelOpen = function () { return curPanel ? curPanel.name : null; };

  UI.closePanel = function (silent) {
    if (!curPanel) return;
    var p = curPanel;
    curPanel = null;
    L.panels.classList.add('hidden');
    L.root.classList.remove('panel-open');
    U.clear(L.panels);
    if (p.onClose) p.onClose();
    if (!silent) scheduleAuto();
  };

  /* Open a modal panel. name: 'journal' | 'history' | 'menu' | 'settings' | 'credits' | 'custom'
   * For 'custom', opts = { title, build(body) } */
  UI.openPanel = function (name, opts) {
    opts = opts || {};
    if (curPanel) UI.closePanel(true);
    var body = el('div', { class: 'panel-body' });
    var titleText = { journal: 'Journal', history: 'History', menu: 'Menu', settings: 'Settings', credits: 'Credits' }[name] || opts.title || '';
    var closeB = U.button('\u00D7', function () { UI.closePanel(); }, { class: 'icon-btn panel-close', title: 'Close (Esc)', aria: 'Close' });
    var panel = el('div', { class: 'panel panel-' + name, role: 'dialog', 'aria-modal': 'true', 'aria-label': titleText }, [
      el('div', { class: 'panel-head' }, [
        el('span', { class: 'panel-rune', text: '\u16A0', 'aria-hidden': 'true' }),
        el('h2', { text: titleText }),
        closeB
      ]),
      body
    ]);
    L.panels.appendChild(panel);
    L.panels.classList.remove('hidden');
    L.root.classList.add('panel-open');
    L.panels.onclick = function (e) { if (e.target === L.panels) UI.closePanel(); e.stopPropagation(); };
    curPanel = { name: name, el: panel, onClose: opts.onClose };
    if (name === 'journal') buildJournal(body, opts.tab);
    else if (name === 'history') buildHistory(body);
    else if (name === 'menu') buildMenu(body, opts.view);
    else if (name === 'settings') UI.buildSettings(body);
    else if (name === 'credits') buildCredits(body);
    else if (opts.build) opts.build(body, panel);
    closeB.focus({ preventScroll: true });
    return panel;
  };

  /* ------------------------------------------------------------- journal */
  function buildJournal(body, tab) {
    var st = Game.state;
    var tabs = [
      { id: 'chars', label: 'Characters' },
      { id: 'quests', label: 'Quests' },
      { id: 'items', label: 'Items' },
      { id: 'choices', label: 'Choices Made' }
    ];
    var bar = el('div', { class: 'tabs', role: 'tablist' });
    var content = el('div', { class: 'tab-content' });
    function show(id) {
      Array.prototype.forEach.call(bar.children, function (b) {
        var on = b.dataset.tab === id;
        b.classList.toggle('on', on);
        b.setAttribute('aria-selected', on ? 'true' : 'false');
      });
      U.clear(content);
      content.scrollTop = 0;
      if (id === 'chars') journalChars(content, st);
      else if (id === 'quests') journalQuests(content, st);
      else if (id === 'items') journalItems(content, st);
      else journalChoices(content, st);
    }
    tabs.forEach(function (t) {
      var b = U.button(t.label, function () { show(t.id); }, { class: 'tab', sound: false });
      b.dataset.tab = t.id;
      b.setAttribute('role', 'tab');
      bar.appendChild(b);
    });
    body.appendChild(bar);
    body.appendChild(content);
    show(tab || 'chars');
  }

  function journalChars(c, st) {
    var ids = st.codex.filter(function (id) { return Game.Characters[id]; });
    var total = Object.keys(Game.Characters).length;
    c.appendChild(el('div', { class: 'tab-note', text: ids.length + ' of ' + total + ' people known' }));
    if (!ids.length) {
      c.appendChild(el('div', { class: 'empty', text: 'No one has made a mark on you yet. People you meet will be written here.' }));
      return;
    }
    ids.forEach(function (id) {
      var ch = Game.Characters[id];
      c.appendChild(el('div', { class: 'codex', style: { '--sc': ch.color } }, [
        el('div', { class: 'codex-portrait', html: UI.portraitHTML(ch.portrait || id, 'neutral') }),
        el('div', { class: 'codex-body' }, [
          el('div', { class: 'codex-name', text: ch.name }),
          ch.title ? el('div', { class: 'codex-title', text: ch.title }) : null,
          el('p', { class: 'codex-bio', html: U.format(ch.bio || '') })
        ])
      ]));
    });
  }

  function journalQuests(c, st) {
    var ids = Object.keys(st.quests);
    if (!ids.length) {
      c.appendChild(el('div', { class: 'empty', text: 'No quests yet. People in need will find you soon enough.' }));
      return;
    }
    var order = { active: 0, done: 1, failed: 2 };
    ids.sort(function (a, b) {
      var qa = st.quests[a], qb = st.quests[b];
      return (order[qa.status] || 0) - (order[qb.status] || 0) || (qb.updated || 0) - (qa.updated || 0);
    });
    ids.forEach(function (id) {
      var q = st.quests[id];
      var label = q.status === 'done' ? 'Complete' : q.status === 'failed' ? 'Failed' : 'Active';
      c.appendChild(el('div', { class: 'quest q-' + q.status }, [
        el('div', { class: 'quest-head' }, [
          el('span', { class: 'quest-title', text: q.title }),
          el('span', { class: 'quest-status', text: label })
        ]),
        q.text ? el('p', { class: 'quest-text', html: U.format(interp(q.text)) }) : null
      ]));
    });
  }

  function journalItems(c, st) {
    if (!st.items.length) {
      c.appendChild(el('div', { class: 'empty', text: 'You carry nothing of note but your ' + (S().WEAPON_NAMES[st.weapon] || 'weapon').toLowerCase() + ' and ' + st.silver + ' silver.' }));
    }
    c.appendChild(el('div', { class: 'item item-weapon' }, [
      el('span', { class: 'item-ico', text: '\u16CF', 'aria-hidden': 'true' }),
      el('span', { class: 'item-body' }, [
        el('span', { class: 'item-name', text: 'Weapon: ' + (S().WEAPON_NAMES[st.weapon] || st.weapon) }),
        el('span', { class: 'item-desc', text: st.silver + ' silver in your purse.' })
      ])
    ]));
    st.items.forEach(function (id) {
      var it = S().ITEMS[id];
      c.appendChild(el('div', { class: 'item' }, [
        el('span', { class: 'item-ico', text: '\u2726', 'aria-hidden': 'true' }),
        el('span', { class: 'item-body' }, [
          el('span', { class: 'item-name', text: S().itemName(id) }),
          it ? el('span', { class: 'item-desc', text: it.desc }) : null
        ])
      ]));
    });
  }

  function sceneLabel(scene) {
    var ch = Game.Runner && Game.Runner.chapterFor ? Game.Runner.chapterFor(scene) : null;
    if (/^sq_/.test(scene || '')) return 'Side quest';
    if (/^hub_/.test(scene || '')) return 'Between chapters';
    if (ch) return ch.number ? 'Chapter ' + ch.number : (ch.act || ch.title);
    return '';
  }

  function journalChoices(c, st) {
    if (!st.choicesLog.length) {
      c.appendChild(el('div', { class: 'empty', text: 'You have not yet made a choice that mattered. You will.' }));
      return;
    }
    var ol = el('ol', { class: 'choice-log' });
    var lastLabel = null;
    st.choicesLog.forEach(function (ch) {
      var lab = sceneLabel(ch.scene);
      if (lab !== lastLabel) {
        ol.appendChild(el('li', { class: 'cl-sep', text: lab || '\u2014' }));
        lastLabel = lab;
      }
      ol.appendChild(el('li', { class: 'cl-item', html: U.format(ch.text) }));
    });
    c.appendChild(ol);
  }

  /* ------------------------------------------------------------- history */
  function buildHistory(body) {
    var list = el('div', { class: 'history' });
    if (!UI.history.length) list.appendChild(el('div', { class: 'empty', text: 'Nothing has been said yet.' }));
    UI.history.forEach(function (h) {
      if (h.kind === 'choice') {
        list.appendChild(el('div', { class: 'h-row h-choice', html: '<span class="h-arrow">\u25B8</span> ' + U.format(h.text || '') }));
        return;
      }
      list.appendChild(el('div', { class: 'h-row h-' + h.kind, style: { '--sc': h.color || '#e8dcc0' } }, [
        h.name ? el('div', { class: 'h-name' }, [h.name, h.lang ? el('span', { class: 'h-lang', text: ' ' + h.lang }) : null]) : null,
        el('div', { class: 'h-text', html: U.format(h.text) })
      ]));
    });
    body.appendChild(list);
    setTimeout(function () { body.scrollTop = body.scrollHeight; list.scrollTop = list.scrollHeight; }, 0);
  }

  /* ------------------------------------------------------------- menu */
  function fmtTime(t) {
    try {
      var d = new Date(t);
      return d.toLocaleDateString(undefined, { month: 'short', day: 'numeric' }) + ' ' +
        d.toLocaleTimeString(undefined, { hour: '2-digit', minute: '2-digit' });
    } catch (e) { return ''; }
  }

  function slotRow(slot, mode, after) {
    var info = S().saveInfo(slot);
    var label = slot === 'auto' ? 'Autosave' : 'Slot ' + slot;
    var desc = info ? [info.meta.chapterTitle || info.meta.scene, info.meta.chapter].filter(Boolean).join(' \u00B7 ') : 'Empty';
    var sub = info ? fmtTime(info.time) + ' \u00B7 ' + (info.meta.playerName || '') + ' \u00B7 ' + (info.meta.silver || 0) + ' silver' : '';
    var b = el('button', { type: 'button', class: 'slot' + (info ? '' : ' empty-slot') }, [
      el('span', { class: 'slot-label', text: label }),
      el('span', { class: 'slot-desc', text: desc }),
      sub ? el('span', { class: 'slot-sub', text: sub }) : null
    ]);
    if (mode === 'load' && !info) b.disabled = true;
    b.addEventListener('click', function (e) {
      e.stopPropagation();
      if (mode === 'save') {
        var doSave = function () {
          S().save(slot);
          UI.toast('Saved to ' + label, 'info');
          after();
        };
        if (info) UI.confirm('Overwrite ' + label + '?', { yes: 'Overwrite', no: 'Cancel' }).then(function (ok) { if (ok) doSave(); });
        else doSave();
      } else {
        UI.confirm('Load ' + label + '? Unsaved progress since then will be lost.', { yes: 'Load', no: 'Cancel' }).then(function (ok) {
          if (!ok) return;
          UI.closePanel(true);
          if (Game.Runner && Game.Runner.loadSlot) Game.Runner.loadSlot(slot);
        });
      }
    });
    return b;
  }

  function buildMenu(body, view) {
    U.clear(body);
    var inGame = UI.mode === 'play' || UI.mode === 'hub' || UI.mode === 'end';
    if (view === 'save' || view === 'load') {
      body.appendChild(el('div', { class: 'menu-sub' }, [
        U.button('\u2039 Back', function () { buildMenu(body); }, { class: 'back-btn' }),
        el('h3', { text: view === 'save' ? 'Save Game' : 'Load Game' })
      ]));
      if (view === 'save') body.appendChild(el('p', { class: 'menu-note', text: 'Saves remember the start of the current scene (or its last checkpoint). Loading replays the scene from there.' }));
      var slots = view === 'save' ? ['1', '2', '3'] : ['auto', '1', '2', '3'];
      var wrap = el('div', { class: 'slots' });
      slots.forEach(function (s) { wrap.appendChild(slotRow(s, view, function () { buildMenu(body, view); })); });
      body.appendChild(wrap);
      return;
    }
    if (view === 'settings') {
      body.appendChild(el('div', { class: 'menu-sub' }, [
        U.button('\u2039 Back', function () { buildMenu(body); }, { class: 'back-btn' }),
        el('h3', { text: 'Settings' })
      ]));
      UI.buildSettings(body);
      return;
    }
    var items = el('div', { class: 'menu-list' });
    items.appendChild(U.button('Resume', function () { UI.closePanel(); }, { class: 'menu-btn primary' }));
    if (inGame) items.appendChild(U.button('Save', function () { buildMenu(body, 'save'); }, { class: 'menu-btn' }));
    items.appendChild(U.button('Load', function () { buildMenu(body, 'load'); }, { class: 'menu-btn' }));
    items.appendChild(U.button('Settings', function () { buildMenu(body, 'settings'); }, { class: 'menu-btn' }));
    items.appendChild(U.button('Journal', function () { UI.openPanel('journal'); }, { class: 'menu-btn' }));
    items.appendChild(U.button('History', function () { UI.openPanel('history'); }, { class: 'menu-btn' }));
    if (inGame) {
      items.appendChild(U.button('Return to Title', function () {
        UI.confirm('Return to the title screen? Progress since the last autosave (the start of this scene) will be lost.', { yes: 'Return to Title', no: 'Keep Playing' })
          .then(function (ok) {
            if (!ok) return;
            UI.closePanel(true);
            if (Game.Main && Game.Main.showTitle) Game.Main.showTitle();
          });
      }, { class: 'menu-btn danger' }));
    }
    body.appendChild(items);
    body.appendChild(el('div', { class: 'menu-keys', html: U.isTouch() ? '' :
      'Keys: <b>Space/Enter</b> advance \u00B7 <b>1\u20139</b> choose \u00B7 <b>A</b> auto \u00B7 <b>S</b> skip \u00B7 <b>Ctrl</b> hold to skip \u00B7 <b>L</b> history \u00B7 <b>H</b> standing \u00B7 <b>J</b> journal \u00B7 <b>Esc</b> menu' }));
  }

  /* ------------------------------------------------------------- settings */
  function seg(label, key, values, labels, onChange) {
    var row = el('div', { class: 'set-row' });
    row.appendChild(el('div', { class: 'set-label', text: label }));
    var g = el('div', { class: 'seg', role: 'radiogroup', 'aria-label': label });
    values.forEach(function (v, i) {
      var b = U.button(labels[i], function () {
        S().setSetting(key, v);
        Array.prototype.forEach.call(g.children, function (c) { c.classList.toggle('on', c.dataset.v === String(v)); c.setAttribute('aria-checked', c.dataset.v === String(v) ? 'true' : 'false'); });
        if (onChange) onChange(v);
      }, { class: 'seg-btn' + (settings()[key] === v ? ' on' : ''), sound: false });
      b.dataset.v = String(v);
      b.setAttribute('role', 'radio');
      b.setAttribute('aria-checked', settings()[key] === v ? 'true' : 'false');
      g.appendChild(b);
    });
    row.appendChild(g);
    return row;
  }
  function toggle(label, key, desc, onChange) {
    var row = el('div', { class: 'set-row' });
    var b = U.button(settings()[key] ? 'On' : 'Off', function () {
      var v = !settings()[key];
      S().setSetting(key, v);
      b.textContent = v ? 'On' : 'Off';
      b.classList.toggle('on', v);
      b.setAttribute('aria-pressed', v ? 'true' : 'false');
      if (onChange) onChange(v);
    }, { class: 'toggle' + (settings()[key] ? ' on' : ''), sound: false });
    b.setAttribute('aria-pressed', settings()[key] ? 'true' : 'false');
    row.appendChild(el('div', { class: 'set-label' }, [label, desc ? el('span', { class: 'set-desc', text: desc }) : null]));
    row.appendChild(b);
    return row;
  }

  UI.buildSettings = function (body) {
    var preview = el('div', { class: 'set-preview' });
    var runPreview = function () {
      UI.typewriter(preview, '\u201CThe sharp end belongs to the *other* fellow.\u201D Wooden swords are for babies.', { speed: charDelay() });
    };
    body.appendChild(seg('Text speed', 'textSpeed', ['slow', 'normal', 'fast', 'instant'], ['Slow', 'Normal', 'Fast', 'Instant'], runPreview));
    body.appendChild(preview);
    var hintEx = el('div', { class: 'set-preview hint-preview' });
    var showHint = function () {
      var h = UI.hintText({ effects: { kin: 10, army: -5, name: 1 } });
      hintEx.innerHTML = '<span class="hint-ex-label">Example:</span> ' + (h || '<span class="hint-extra">No hints shown.</span>');
    };
    body.appendChild(seg('Consequence hints', 'hints', ['full', 'arrows', 'off'], ['Full', 'Arrows', 'Off'], showHint));
    body.appendChild(hintEx);
    var diffNote = el('div', { class: 'set-preview hint-preview' });
    var showDiff = function (v) {
      v = v || settings().difficulty || 'normal';
      diffNote.textContent = v === 'story' ? 'Story: foes hit softer and feint less. For those who are here for the tale.'
        : v === 'hard' ? 'Hard: foes hit harder, carry more blood and feint far more often.'
        : 'Normal: the fights as they were meant to be. Read your foe, answer him.';
    };
    body.appendChild(seg('Combat difficulty', 'difficulty', ['story', 'normal', 'hard'], ['Story', 'Normal', 'Hard'], showDiff));
    body.appendChild(diffNote);
    // Volume
    var vrow = el('div', { class: 'set-row' });
    var vval = el('span', { class: 'set-val', text: Math.round((settings().volume || 0) * 100) + '%' });
    var range = el('input', { type: 'range', min: '0', max: '100', step: '5', value: String(Math.round((settings().volume || 0) * 100)), 'aria-label': 'Volume', class: 'range' });
    range.addEventListener('input', function () {
      var v = Number(range.value) / 100;
      S().setSetting('volume', v);
      vval.textContent = range.value + '%';
    });
    range.addEventListener('change', function () { U.audio('sfx', 'ui_click'); });
    vrow.appendChild(el('div', { class: 'set-label', text: 'Volume' }));
    vrow.appendChild(el('div', { class: 'set-range' }, [range, vval]));
    body.appendChild(vrow);
    body.appendChild(toggle('Mute', 'muted', 'Silence all music and sound'));
    body.appendChild(toggle('Reduce motion', 'reduceMotion', 'Still backgrounds, no camera moves, no shake or slides', function () {
      if (lastBg) UI.setBackground(lastBg);
      L.root.classList.toggle('reduce-motion', reduce());
    }));
    body.appendChild(el('p', { class: 'set-note', text: 'Settings are kept on this device and apply to every save.' }));
    runPreview();
    showHint();
    showDiff();
  };

  function buildCredits(body) {
    body.appendChild(el('div', { class: 'credits' }, [
      el('h3', { class: 'credits-title', text: 'The Wolf of Two Bloods' }),
      el('p', { class: 'credits-tag', text: 'Born Saxon. Raised Dane. Trusted by neither.' }),
      el('div', { class: 'rune-divider', 'aria-hidden': 'true' }, [el('span', { text: '\u16DF' })]),
      el('dl', {}, [
        el('dt', { text: 'Story, characters and dialogue' }), el('dd', { text: 'An original tale of Northumbria, the Danelaw and Wessex, 867\u2013883.' }),
        el('dt', { text: 'Pictures' }), el('dd', { text: 'Every hall, shore and face is painted live in code on a canvas. No image files.' }),
        el('dt', { text: 'Sound' }), el('dd', { text: 'All music, wind, fire and steel is synthesized in your browser with the Web Audio API.' }),
        el('dt', { text: 'Engine' }), el('dd', { text: 'Plain HTML, CSS and JavaScript. No frameworks, no downloads, no tracking.' }),
        el('dt', { text: 'History' }), el('dd', { text: 'Jorvik, the Great Army, Wessex and Mercia are history. Haldwick, Cyneburh, Ashby Ridge, St. Cuthred\u2019s and everyone you meet are invented.' })
      ]),
      el('p', { class: 'credits-thanks', text: 'Thank you for playing. Skål, and God keep you.' })
    ]));
  }

  /* ===================================================================== confirm dialog */
  var curDialog = null;
  UI.confirm = function (text, opts) {
    opts = opts || {};
    if (curDialog) UI.closeDialog(false);
    return new Promise(function (resolve) {
      U.clear(L.dialog);
      var yes = U.button(opts.yes || 'Yes', function () { UI.closeDialog(true); }, { class: 'dlg-yes primary' });
      var no = opts.no === null ? null : U.button(opts.no || 'Cancel', function () { UI.closeDialog(false); }, { class: 'dlg-no' });
      var box = el('div', { class: 'confirm', role: 'alertdialog', 'aria-modal': 'true' }, [
        opts.title ? el('h3', { text: opts.title }) : null,
        el('p', { html: U.format(text) }),
        el('div', { class: 'confirm-btns' }, [no, yes])
      ]);
      L.dialog.appendChild(box);
      L.dialog.classList.remove('hidden');
      L.dialog.onclick = function (e) { e.stopPropagation(); if (e.target === L.dialog && no) UI.closeDialog(false); };
      curDialog = { resolve: resolve };
      (no || yes).focus({ preventScroll: true });
    });
  };
  UI.closeDialog = function (val) {
    if (!curDialog) return;
    var d = curDialog;
    curDialog = null;
    L.dialog.classList.add('hidden');
    U.clear(L.dialog);
    d.resolve(!!val);
  };

  /* ===================================================================== overlays (mini-games) */
  UI.openOverlay = function (className) {
    var o = el('div', { class: 'overlay ' + (className || '') });
    o.addEventListener('click', function (e) { e.stopPropagation(); });
    L.overlays.appendChild(o);
    UI.inputLocked = true;
    stopLine();
    holdSkip = false;
    L.root.classList.add('overlay-open');
    return o;
  };
  UI.closeOverlay = function (o) {
    if (o && o.parentNode) o.parentNode.removeChild(o);
    UI.inputLocked = L.overlays.children.length > 0;
    L.root.classList.toggle('overlay-open', UI.inputLocked);
    UI.refreshHUD();
  };

  /* Shown by the runner when a mini-game module is missing. -> Promise<result> */
  UI.miniGameFallback = function (kind, config, results) {
    config = config || {};
    return new Promise(function (resolve) {
      var o = UI.openOverlay('mg-fallback');
      var names = { combat: 'Combat', shieldwall: 'Shield-wall', stealth: 'Stealth' };
      var labels = { win: 'Win', lose: 'Lose', yield: 'Yield', betrayed: 'Hold after the betrayal', success: 'Succeed unseen', partial: 'Partly seen', caught: 'Get caught' };
      var btns = el('div', { class: 'mgf-btns' });
      results.forEach(function (r, i) {
        var b = U.button(labels[r] || r, function () { UI.closeOverlay(o); resolve(r); }, { class: i === 0 ? 'primary' : '' });
        btns.appendChild(b);
      });
      o.appendChild(el('div', { class: 'mgf-box' }, [
        el('div', { class: 'mgf-kicker', text: (names[kind] || kind) + ' \u00B7 mini-game unavailable' }),
        el('h2', { text: interp(config.title || names[kind] || kind) }),
        el('p', { text: 'This part of the game could not be loaded. Choose how it turns out and the story will continue from there.' }),
        btns
      ]));
      var first = btns.querySelector('button');
      if (first) first.focus({ preventScroll: true });
    });
  };

  /* ===================================================================== error banner */
  UI.errorBanner = function (msg) {
    if (!L.errors) return;
    var row = el('div', { class: 'err' }, [
      el('span', { class: 'err-ico', text: '\u26A0', 'aria-hidden': 'true' }),
      el('span', { class: 'err-msg', text: String(msg).slice(0, 300) }),
      U.button('\u00D7', function () { if (row.parentNode) row.parentNode.removeChild(row); }, { class: 'icon-btn err-x', aria: 'Dismiss error', sound: false })
    ]);
    L.errors.appendChild(row);
    while (L.errors.children.length > 3) L.errors.removeChild(L.errors.firstChild);
    setTimeout(function () { if (row.parentNode) row.parentNode.removeChild(row); }, 15000);
  };

  /* ===================================================================== input */
  function onRootClick(e) {
    if (UI.inputLocked || UI.modalOpen()) return;
    if (Game.Cutscene && Game.Cutscene.active) return;
    var t = e.target;
    if (t.closest && t.closest('button, a, input, select, .hud-panel, .choices, .topbar, .toast-layer, .debug-panel, .hub-layer, .end-layer, .title-layer')) return;
    if (UI.mode === 'play') UI.advance();
  }

  function onKeyUp(e) {
    if (e.key === 'Control') { holdSkip = false; }
  }

  function onKey(e) {
    if (e.defaultPrevented) return;
    if (UI.inputLocked) return;
    if (Game.Cutscene && Game.Cutscene.active) return;
    var tag = e.target && e.target.tagName;
    var typing = tag === 'INPUT' || tag === 'TEXTAREA' || tag === 'SELECT';
    var onButton = tag === 'BUTTON';
    var k = e.key;

    if (curDialog) {
      if (k === 'Escape') { e.preventDefault(); UI.closeDialog(false); }
      return;
    }
    if (curPanel) {
      if (k === 'Escape') { e.preventDefault(); UI.closePanel(); return; }
      if (!typing && (k === 'j' || k === 'J') && curPanel.name === 'journal') { UI.closePanel(); return; }
      if (!typing && (k === 'l' || k === 'L') && curPanel.name === 'history') { UI.closePanel(); return; }
      return;
    }
    if (typing) return;
    if (e.target && e.target.closest && e.target.closest('.debug-panel')) return;
    if (curCard) {
      if (k === ' ' || k === 'Enter' || k === 'Escape') { e.preventDefault(); curCard.finish(); }
      return;
    }
    if (UI.mode === 'title' || UI.mode === 'boot') return;
    if (e.ctrlKey || e.metaKey || e.altKey) {
      if (k === 'Control' && UI.mode === 'play' && !e.repeat) {
        holdSkip = true;
        if (curLine && curLine.tw && !curLine.tw.done) curLine.tw.finish();
        scheduleAuto();
      }
      return;
    }

    if (k === 'Escape') { e.preventDefault(); UI.openPanel('menu'); return; }
    if (k === 'h' || k === 'H') { UI.toggleHUD(); return; }
    if (k === 'j' || k === 'J') { UI.openPanel('journal'); return; }
    if (k === 'l' || k === 'L') { UI.openPanel('history'); return; }
    if (UI.mode === 'play') {
      if (k === 'a' || k === 'A') { UI.setAuto(!UI.auto); return; }
      if (k === 's' || k === 'S') { UI.setSkip(!UI.skip); return; }
    }

    if (curChoice && !L.choices.classList.contains('hidden')) {
      if (/^[1-9]$/.test(k)) { e.preventDefault(); curChoice.pickNumber(Number(k)); return; }
      if (k === 'ArrowDown' || k === 'ArrowRight') { e.preventDefault(); moveChoiceFocus(1); return; }
      if (k === 'ArrowUp' || k === 'ArrowLeft') { e.preventDefault(); moveChoiceFocus(-1); return; }
      return;
    }
    if (UI.mode === 'hub' && curHub) {
      if (/^[1-9]$/.test(k)) { e.preventDefault(); curHub.pickNumber(Number(k)); return; }
      if ((k === 'ArrowDown' || k === 'ArrowUp') && !onButton) {
        var first = L.hub.querySelector('button');
        if (first) { e.preventDefault(); first.focus({ preventScroll: true }); }
      } else if (k === 'ArrowDown' || k === 'ArrowUp') {
        var bs = Array.prototype.slice.call(L.hub.querySelectorAll('button'));
        var i = bs.indexOf(document.activeElement);
        if (i >= 0) { e.preventDefault(); bs[(i + (k === 'ArrowDown' ? 1 : -1) + bs.length) % bs.length].focus({ preventScroll: true }); }
      }
      return;
    }
    if (UI.mode === 'play' && (k === ' ' || k === 'Enter' || k === 'ArrowRight' || k === 'PageDown')) {
      if (onButton && (k === ' ' || k === 'Enter')) return; // let the focused button act
      e.preventDefault();
      UI.advance();
    }
  }

  Game.UI = UI;
})();
