/* The Wolf of Two Bloods — Game.Cutscene
 * Full-screen cinematic player: letterbox bars, own animated background, typewriter
 * captions, spoken lines with portraits, big close-ups with detail callouts,
 * fade transitions, audio cues and a Skip button.
 *
 * Shot.fade (transition at the START of the shot):
 *   'in'    fade up from black
 *   'black' cut to black, hold a beat, fade up
 *   'white' white flash that fades away (memories, lightning)
 *   'red'   red flash that fades away (violence)
 *   'out'   the shot plays, then fades to black at its END
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;
  var U = Game.util;
  var el = U.el;

  var DETAIL_LABEL = {
    ring: 'A silver ring shaped like a boar\u2019s head',
    scar: 'A white scar across the palm',
    charter: 'Parchment under the Haldwick seal',
    eyes: ''
  };

  /* Built-in detail drawings, used when Game.Art.detail is not available. */
  function fallbackDetail(name) {
    if (name === 'ring') {
      return '<svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg"><defs>' +
        '<radialGradient id="cdr" cx="40%" cy="35%" r="70%"><stop offset="0" stop-color="#f4f6f8"/><stop offset=".5" stop-color="#a7b0b8"/><stop offset="1" stop-color="#4a525a"/></radialGradient></defs>' +
        '<rect width="200" height="200" fill="#1a1416"/>' +
        '<path d="M40 150 C40 110 160 110 160 150 L160 200 L40 200Z" fill="#b98c6a"/>' +
        '<ellipse cx="100" cy="128" rx="44" ry="16" fill="none" stroke="url(#cdr)" stroke-width="10"/>' +
        '<path d="M70 96 C74 74 126 74 130 96 L136 112 C120 122 80 122 64 112Z" fill="url(#cdr)" stroke="#3b4148" stroke-width="2"/>' +
        '<path d="M64 112 L52 118 L66 104Z M136 112 L148 118 L134 104Z" fill="#e8ecef"/>' +
        '<circle cx="88" cy="96" r="3.5" fill="#1a1416"/><circle cx="112" cy="96" r="3.5" fill="#1a1416"/>' +
        '<ellipse cx="100" cy="110" rx="12" ry="7" fill="#7c858d"/>' +
        '<path d="M84 80 L78 66 L92 76Z M116 80 L122 66 L108 76Z" fill="url(#cdr)"/>' +
        '<circle cx="80" cy="86" r="5" fill="#fff" opacity=".9"><animate attributeName="opacity" values=".1;1;.1" dur="1.8s" repeatCount="indefinite"/></circle></svg>';
    }
    if (name === 'scar') {
      return '<svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg"><rect width="200" height="200" fill="#1a1416"/>' +
        '<path d="M50 200 L52 120 C40 90 46 60 60 58 C66 40 80 40 84 54 C90 34 106 34 108 52 C116 38 130 42 130 58 C142 52 152 60 150 76 L148 130 C150 160 140 180 136 200Z" fill="#c69a7a"/>' +
        '<path d="M66 132 C90 116 116 110 140 96" stroke="#f3e6da" stroke-width="5" stroke-linecap="round" fill="none"/>' +
        '<path d="M66 132 C90 116 116 110 140 96" stroke="#d3a58d" stroke-width="1.5" stroke-linecap="round" fill="none" stroke-dasharray="4 5"/>' +
        '<path d="M70 160 C90 150 120 150 140 156" stroke="#a87c60" stroke-width="2" fill="none" opacity=".6"/></svg>';
    }
    if (name === 'charter') {
      return '<svg viewBox="0 0 200 200" xmlns="http://www.w3.org/2000/svg"><rect width="200" height="200" fill="#1a1416"/>' +
        '<path d="M30 30 L170 26 L174 168 L28 174Z" fill="#e6d6ae"/><path d="M30 30 L170 26 L174 168 L28 174Z" fill="none" stroke="#a88c5c" stroke-width="3"/>' +
        '<g stroke="#5a4630" stroke-width="2.4" opacity=".75">' +
        '<path d="M44 50 H150"/><path d="M44 62 H140"/><path d="M44 74 H156"/><path d="M44 86 H130"/><path d="M44 98 H150"/><path d="M44 110 H120"/></g>' +
        '<path d="M120 138 L114 172 L124 164 L130 176 L134 140Z" fill="#7a1414"/>' +
        '<circle cx="126" cy="136" r="20" fill="#9b1c1c"/><circle cx="126" cy="136" r="13" fill="none" stroke="#5e0e0e" stroke-width="2.5"/>' +
        '<path d="M118 136 L126 126 L134 136 L126 146Z" fill="#5e0e0e"/></svg>';
    }
    return '';
  }

  var Cutscene = { active: false };
  var L = null, mount = null, cur = null;

  function build() {
    var root = Game.UI && Game.UI.layers && Game.UI.layers.cutscene;
    if (!root) {
      root = el('div', { class: 'layer cutscene-layer hidden' });
      (document.getElementById('game') || document.body).appendChild(root);
    }
    U.clear(root);
    L = { root: root };
    L.fallback = el('div', { class: 'cs-fallback' });
    L.art = el('div', { class: 'cs-art' });
    L.closeup = el('div', { class: 'cs-closeup hidden' }, [
      L.closeFrame = el('div', { class: 'cs-close-frame' }),
      L.detail = el('div', { class: 'cs-detail hidden' }, [
        L.detailImg = el('div', { class: 'cs-detail-img' }),
        L.detailLbl = el('div', { class: 'cs-detail-lbl' })
      ])
    ]);
    L.caption = el('div', { class: 'cs-caption' });
    L.linePortrait = el('div', { class: 'cs-line-portrait' });
    L.lineName = el('div', { class: 'cs-line-name' });
    L.lineText = el('div', { class: 'cs-line-text' });
    L.line = el('div', { class: 'cs-line hidden' }, [L.linePortrait, el('div', { class: 'cs-line-body' }, [L.lineName, L.lineText])]);
    L.barTop = el('div', { class: 'cs-bar cs-bar-top' });
    L.barBot = el('div', { class: 'cs-bar cs-bar-bot' });
    L.fade = el('div', { class: 'cs-fade' });
    L.skip = U.button('Skip \u25B8\u25B8', function () { Cutscene.skip(); }, { class: 'cs-skip', title: 'Skip cutscene (Esc)', noFocus: true });
    L.hint = el('div', { class: 'cs-hint', text: '\u25B8', 'aria-hidden': 'true' });
    L.progress = el('div', { class: 'cs-progress' });
    [L.fallback, L.art, el('div', { class: 'cs-vignette' }), L.closeup, L.caption, L.line, L.barTop, L.barBot,
      L.fade, L.progress, L.hint, L.skip].forEach(function (n) { root.appendChild(n); });
    root.addEventListener('click', onClick);
  }

  function onClick(e) {
    if (!Cutscene.active) return;
    if (e.target.closest && e.target.closest('.cs-skip')) return;
    e.stopPropagation();
    advance();
  }
  function onKey(e) {
    if (!Cutscene.active) return;
    if (Game.UI && Game.UI.modalOpen && Game.UI.modalOpen()) return;
    var k = e.key;
    if (k === ' ' || k === 'Enter' || k === 'ArrowRight') { e.preventDefault(); advance(); }
    else if (k === 'Escape') { e.preventDefault(); Cutscene.skip(); }
  }

  function advance() {
    if (!cur) return;
    if (cur.typing.some(function (t) { return !t.done; })) {
      cur.typing.forEach(function (t) { t.finish(); });
      return;
    }
    cur.next();
  }

  function reduce() { return U.reduceMotion(); }

  function fadeTo(color, opacity, ms) {
    L.fade.style.transition = ms ? 'opacity ' + ms + 'ms ease' : 'none';
    if (color) L.fade.style.background = color;
    L.fade.style.opacity = String(opacity);
  }

  function setBackground(shot) {
    var bg = shot.bg || (cur && cur.bg) || 'black';
    var spec = { bg: bg, fx: shot.fx || 'none', camera: reduce() ? 'static' : (shot.camera || 'static') };
    var useArt = false;
    if (Game.Art && typeof Game.Art.mount === 'function' && (typeof Game.Art.has !== 'function' || Game.Art.has(bg))) {
      try {
        if (!mount) mount = Game.Art.mount(L.art, spec);
        else mount.set(spec);
        useArt = true;
      } catch (e) {
        if (Game.Debug && Game.Debug.error) Game.Debug.error('Cutscene art(' + bg + '): ' + (e && e.message), true);
      }
    }
    L.root.classList.toggle('has-art', useArt);
    L.fallback.style.background = Game.UI && Game.UI.fallbackGradient ? Game.UI.fallbackGradient(bg) : '#000';
    if (cur) cur.bg = bg;
  }

  function detailSVG(name) {
    if (Game.Art && typeof Game.Art.detail === 'function') {
      try {
        var s = Game.Art.detail(name);
        if (s) return s;
      } catch (e) { /* fall back */ }
    }
    return fallbackDetail(name);
  }

  function readTime(shot) {
    var chars = U.plain(shot.caption || '').length + U.plain(shot.text || '').length;
    return Math.max(2500, 1400 + chars * 55);
  }

  function playShot(shot, index, total) {
    return new Promise(function (resolve) {
      var finished = false;
      var timer = null, hold = null;
      cur = {
        typing: [],
        bg: cur ? cur.bg : null,
        next: function () { done(); }
      };
      var rm = reduce();

      function done() {
        if (finished) return;
        finished = true;
        clearTimeout(timer); clearTimeout(hold);
        cur.typing.forEach(function (t) { t.cancel(); });
        if (shot.fade === 'out') {
          fadeTo('#000', 1, rm ? 120 : 900);
          setTimeout(resolve, rm ? 140 : 920);
        } else resolve();
      }

      // Audio
      if (shot.music) U.audio('music', shot.music);
      if (shot.ambient) U.audio('ambient', shot.ambient);
      if (shot.sfx) U.audio('sfx', shot.sfx);

      // Background
      if (shot.bg || index === 0) setBackground(shot);
      else if (mount && (shot.fx || shot.camera)) {
        try { mount.set({ bg: cur.bg, fx: shot.fx || 'none', camera: rm ? 'static' : (shot.camera || 'static') }); } catch (e) { /* ignore */ }
      }

      // Transition in
      var f = shot.fade;
      var startDelay = 0;
      if (f === 'in') { fadeTo('#000', 1, 0); requestAnimationFrame(function () { fadeTo('#000', 0, rm ? 150 : 1200); }); startDelay = rm ? 100 : 500; }
      else if (f === 'black') { fadeTo('#000', 1, 0); startDelay = rm ? 200 : 900; setTimeout(function () { fadeTo('#000', 0, rm ? 150 : 1000); }, rm ? 100 : 700); }
      else if (f === 'white') { fadeTo('#fffaf0', rm ? 0.6 : 1, 0); requestAnimationFrame(function () { fadeTo('#fffaf0', 0, rm ? 200 : 900); }); startDelay = rm ? 50 : 250; }
      else if (f === 'red') { fadeTo('#7a0d0d', rm ? 0.5 : 0.85, 0); requestAnimationFrame(function () { fadeTo('#7a0d0d', 0, rm ? 200 : 1000); }); startDelay = rm ? 50 : 200; }
      else if (L.fade.style.opacity !== '0') { fadeTo(null, 0, rm ? 0 : 500); }

      // Close-up
      var cu = shot.closeup;
      L.root.classList.toggle('has-closeup', !!cu);
      if (cu) {
        L.closeup.classList.remove('hidden', 'eyes', 'enter');
        var pid = cu.id;
        if (pid === 'player') pid = Game.Characters.resolve('player').portrait;
        else if (Game.Characters[pid] && Game.Characters[pid].portrait) pid = Game.Characters[pid].portrait;
        L.closeFrame.innerHTML = Game.UI.portraitHTML(pid, cu.mood || 'neutral');
        var ch = Game.Characters[cu.id];
        L.closeFrame.style.setProperty('--sc', ch ? ch.color : '#e8dcc0');
        if (cu.detail === 'eyes') {
          L.closeup.classList.add('eyes');
          L.detail.classList.add('hidden');
        } else if (cu.detail) {
          L.detail.classList.remove('hidden');
          L.detailImg.innerHTML = detailSVG(cu.detail);
          L.detailLbl.textContent = DETAIL_LABEL[cu.detail] || '';
          L.detailLbl.classList.toggle('hidden', !DETAIL_LABEL[cu.detail]);
        } else {
          L.detail.classList.add('hidden');
        }
        if (!rm) { void L.closeup.offsetWidth; L.closeup.classList.add('enter'); }
      } else {
        L.closeup.classList.add('hidden');
      }

      // Text
      var caption = shot.caption ? Game.State.interpolate(shot.caption) : '';
      var spoken = shot.text ? Game.State.interpolate(shot.text) : '';
      U.clear(L.caption);
      L.caption.classList.toggle('hidden', !caption);
      L.caption.classList.toggle('with-line', !!spoken);
      L.line.classList.toggle('hidden', !spoken);
      var sp = null;
      if (spoken) {
        sp = Game.Characters.resolve(shot.who || 'narrator', shot.name);
        L.line.style.setProperty('--sc', sp.color || '#e8dcc0');
        L.line.classList.toggle('narr', !sp.portrait);
        L.linePortrait.innerHTML = sp.portrait ? Game.UI.portraitHTML(sp.portrait, shot.mood || 'neutral') : '';
        L.linePortrait.classList.toggle('hidden', !sp.portrait || !!cu);
        var lang = shot.lang === 'norse' ? ' (in Norse)' : shot.lang === 'english' ? ' (in English)' : '';
        L.lineName.innerHTML = sp.name ? U.escapeHtml(sp.name) + (lang ? '<span class="cs-lang">' + lang + '</span>' : '') : '';
        U.clear(L.lineText);
      }
      if (caption) Game.UI.pushHistory({ kind: 'narrate', name: '', color: '#e8dcc0', text: caption });
      if (spoken) Game.UI.pushHistory({ kind: 'say', name: sp.name, color: sp.color, text: spoken,
        lang: shot.lang === 'norse' ? '(in Norse)' : shot.lang === 'english' ? '(in English)' : '' });

      L.progress.style.width = ((index + 1) / total * 100) + '%';
      L.hint.classList.remove('ready');

      var speedBase = { slow: 55, normal: 34, fast: 16, instant: 0 }[(Game.state.settings || {}).textSpeed || 'normal'];
      if (speedBase === undefined) speedBase = 34;
      hold = setTimeout(function () {
        if (finished) return;
        var tws = [];
        if (caption) {
          var twc = Game.UI.typewriter(L.caption, caption, { speed: speedBase });
          tws.push(twc);
        }
        if (spoken) {
          var startLine = function () {
            if (finished) return;
            var twl = Game.UI.typewriter(L.lineText, spoken, { speed: speedBase ? Math.max(8, speedBase - 8) : 0 });
            cur.typing.push(twl);
            twl.promise.then(armTimer);
          };
          if (caption && tws[0] && !tws[0].done) {
            tws[0].promise.then(function () { setTimeout(startLine, 250); });
            // Placeholder so the first advance press completes the caption AND shows the line at once.
            var pending = { done: false, finish: function () { pending.done = true; }, cancel: function () { pending.done = true; } };
            cur.typing.push(pending);
            tws[0].promise.then(function () { pending.done = true; });
          } else startLine();
        }
        tws.forEach(function (t) { cur.typing.push(t); });
        if (!spoken) Promise.all(tws.map(function (t) { return t.promise; })).then(armTimer);
        if (!caption && !spoken) armTimer();
      }, startDelay);

      var startedAt = Date.now();
      function armTimer() {
        if (finished) return;
        if (cur.typing.some(function (t) { return !t.done; })) return;
        L.hint.classList.add('ready');
        var total_ = shot.duration ? Number(shot.duration) : readTime(shot);
        var remaining = Math.max(1200, total_ - (Date.now() - startedAt));
        clearTimeout(timer);
        timer = setTimeout(function () {
          if (Game.UI.modalOpen && Game.UI.modalOpen()) { armTimer(); return; }
          done();
        }, remaining);
      }
    });
  }

  var playing = null;

  Cutscene.play = function (shots) {
    shots = Array.isArray(shots) ? shots.filter(Boolean) : [];
    if (!shots.length) return Promise.resolve();
    if (Game.Debug && Game.Debug.instant) {
      shots.forEach(function (s) {
        if (s.caption) Game.UI.pushHistory({ kind: 'narrate', name: '', color: '#e8dcc0', text: Game.State.interpolate(s.caption) });
        if (s.text) {
          var sp = Game.Characters.resolve(s.who || 'narrator', s.name);
          Game.UI.pushHistory({ kind: 'say', name: sp.name, color: sp.color, text: Game.State.interpolate(s.text) });
        }
      });
      return Promise.resolve();
    }
    if (playing) Cutscene.abort();
    build();
    var root = L.root;
    var token = {};
    playing = token;
    Cutscene.active = true;
    cur = null;
    root.classList.remove('hidden', 'bars-in', 'closing');
    root.classList.toggle('rm', reduce());
    fadeTo('#000', 1, 0);
    document.addEventListener('keydown', onKey, true);

    return new Promise(function (resolve) {
      token.resolve = resolve;
      requestAnimationFrame(function () { root.classList.add('bars-in'); });
      var i = 0;
      function nextShot() {
        if (playing !== token) return;
        if (i >= shots.length) { finish(); return; }
        var shot = shots[i];
        playShot(shot, i, shots.length).then(function () {
          i++;
          nextShot();
        });
      }
      function finish() {
        if (playing !== token) return;
        teardown(token, false);
      }
      token.skip = function () {
        if (playing !== token) return;
        teardown(token, true);
      };
      setTimeout(nextShot, reduce() ? 0 : 350);
    });
  };

  function teardown(token, skipped) {
    var root = L.root;
    var rm = reduce();
    if (cur) { cur.typing.forEach(function (t) { t.cancel(); }); }
    cur = null;
    playing = null;
    document.removeEventListener('keydown', onKey, true);
    root.classList.add('closing');
    root.classList.remove('bars-in');
    fadeTo('#000', 1, rm ? 100 : (skipped ? 300 : 600));
    setTimeout(function () {
      if (mount) { try { mount.destroy(); } catch (e) { /* ignore */ } }
      mount = null;
      root.classList.add('hidden');
      root.classList.remove('closing');
      U.clear(root);
      Cutscene.active = false;
      if (token.resolve) token.resolve({ skipped: skipped });
    }, rm ? 120 : (skipped ? 320 : 620));
  }

  Cutscene.skip = function () {
    if (playing && playing.skip) playing.skip();
  };

  /* Stop immediately without resolving (used when returning to the title). */
  Cutscene.abort = function () {
    if (!playing || !L) { Cutscene.active = false; return; }
    if (cur) cur.typing.forEach(function (t) { t.cancel(); });
    cur = null;
    playing = null;
    document.removeEventListener('keydown', onKey, true);
    if (mount) { try { mount.destroy(); } catch (e) { /* ignore */ } }
    mount = null;
    L.root.classList.add('hidden');
    U.clear(L.root);
    Cutscene.active = false;
  };

  Game.Cutscene = Cutscene;
})();
