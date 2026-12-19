/* The Wolf of Two Bloods — boot and title screen (Game.Main)
 * Title, New Game, Continue, Chapter Select, Settings, Credits; first-gesture audio unlock.
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;
  var U = Game.util;
  var el = U.el;

  var audioUnlocked = false;
  var titleShown = false;

  function unlockAudio() {
    if (audioUnlocked) return;
    audioUnlocked = true;
    var A = Game.Audio;
    if (A) {
      try {
        if (typeof A.unlock === 'function') A.unlock();
        else if (typeof A.resume === 'function') A.resume();
        else if (typeof A.init === 'function') A.init();
      } catch (e) { /* ignore */ }
      U.syncAudioSettings();
      if (titleShown && Game.UI.mode === 'title') U.audio('music', 'title');
    }
    var hint = document.querySelector('.title-sound-hint');
    if (hint) hint.classList.add('gone');
  }

  function menuButton(label, sub, fn, cls) {
    var b = U.button('', fn, { class: 'title-btn ' + (cls || '') });
    b.appendChild(el('span', { class: 'tbn-label', text: label }));
    if (sub) b.appendChild(el('span', { class: 'tbn-sub', text: sub }));
    return b;
  }

  function startNew() {
    var go = function () {
      fadeOutTitle(function () { Game.Runner.newGame(); });
    };
    if (Game.State.hasSave('auto')) {
      Game.UI.confirm('Begin a new game? Your autosave will be replaced when the story starts. Manual save slots are kept.', { yes: 'Begin', no: 'Cancel' })
        .then(function (ok) { if (ok) go(); });
    } else go();
  }

  function fadeOutTitle(then) {
    var t = Game.UI.layers.title;
    if (U.reduceMotion()) { then(); return; }
    t.classList.add('leaving');
    setTimeout(function () { t.classList.remove('leaving'); then(); }, 600);
  }

  function chapterSelect() {
    Game.UI.openPanel('custom', {
      title: 'Chapter Select',
      build: function (body) {
        body.appendChild(el('p', { class: 'cs-note', html: 'Chapters unlock when you reach their title card. <b>Begin</b> starts with a typical path through the earlier chapters (no side quests done). <b>Your choices</b> uses the state you had when you last reached that chapter.' }));
        var list = el('div', { class: 'chap-list' });
        Game.Chapters.forEach(function (c) {
          var open = Game.Runner.isUnlocked(c.id);
          var row = el('div', { class: 'chap' + (open ? '' : ' locked') }, [
            el('div', { class: 'chap-num', text: c.number ? String(c.number) : '\u16A0', 'aria-hidden': 'true' }),
            el('div', { class: 'chap-body' }, [
              el('div', { class: 'chap-act', text: c.act || '' }),
              el('div', { class: 'chap-title', text: open ? c.title : 'Locked' }),
              el('div', { class: 'chap-sub', text: open ? (c.subtitle || '') : 'Reach this chapter in the story to unlock it.' })
            ])
          ]);
          if (open) {
            var btns = el('div', { class: 'chap-btns' });
            btns.appendChild(U.button('Begin', function () {
              Game.UI.closePanel(true);
              fadeOutTitle(function () { Game.Runner.startChapter(c.id); });
            }, { class: 'primary small' }));
            if (Game.Runner.hasSnapshot(c.id) && c.number) {
              btns.appendChild(U.button('Your choices', function () {
                Game.UI.closePanel(true);
                fadeOutTitle(function () { Game.Runner.startChapter(c.id, { useSnapshot: true }); });
              }, { class: 'small' }));
            }
            row.appendChild(btns);
          }
          list.appendChild(row);
        });
        if (!Game.Chapters.length) list.appendChild(el('div', { class: 'empty', text: 'No chapters are installed.' }));
        body.appendChild(list);
      }
    });
  }

  var Main = {
    showTitle: function () {
      Game.Runner.stop();
      Game.UI.reset();
      Game.UI.setMode('title');
      Game.UI.setBackground({ bg: 'title', fx: 'embers', camera: 'drift' });
      titleShown = true;
      buildTitle();
      U.audio('ambient', 'none');
      if (audioUnlocked) U.audio('music', 'title');
      var first = Game.UI.layers.title.querySelector('.title-btn');
      if (first && !U.isTouch()) first.focus({ preventScroll: true });
    }
  };

  function buildTitle() {
    var t = Game.UI.layers.title;
    U.clear(t);
    var hasSave = Game.State.hasSave('auto');
    var info = hasSave ? Game.State.saveInfo('auto') : null;
    var contSub = info ? [info.meta.chapterTitle, info.meta.playerName].filter(Boolean).join(' \u00B7 ') : '';
    var nav = el('nav', { class: 'title-menu', 'aria-label': 'Main menu' });
    if (hasSave) nav.appendChild(menuButton('Continue', contSub, function () {
      fadeOutTitle(function () { Game.Runner.continueGame(); });
    }, 'primary'));
    nav.appendChild(menuButton('New Game', '', startNew, hasSave ? '' : 'primary'));
    nav.appendChild(menuButton('Chapter Select', '', chapterSelect));
    nav.appendChild(menuButton('Settings', '', function () { Game.UI.openPanel('settings'); }));
    nav.appendChild(menuButton('Credits', '', function () { Game.UI.openPanel('credits'); }));
    nav.addEventListener('keydown', function (e) {
      if (e.key !== 'ArrowDown' && e.key !== 'ArrowUp') return;
      var bs = Array.prototype.slice.call(nav.querySelectorAll('button'));
      var i = bs.indexOf(document.activeElement);
      e.preventDefault();
      i = i < 0 ? 0 : (i + (e.key === 'ArrowDown' ? 1 : -1) + bs.length) % bs.length;
      bs[i].focus({ preventScroll: true });
    });

    t.appendChild(el('div', { class: 'title-wrap' }, [
      el('div', { class: 'title-runes', text: '\u16A0 \u16A2 \u16A6 \u16A8 \u16B1 \u16B2', 'aria-hidden': 'true' }),
      el('h1', { class: 'title-main' }, [
        el('span', { class: 'tm-small', text: 'The' }),
        el('span', { class: 'tm-big', text: 'Wolf of Two Bloods' })
      ]),
      el('div', { class: 'rune-divider title-divider', 'aria-hidden': 'true' }, [el('span', { text: '\u16DF' })]),
      el('p', { class: 'tagline', text: 'Born Saxon. Raised Dane. Trusted by neither.' }),
      nav,
      el('div', { class: 'title-foot' }, [
        el('span', { class: 'title-sound-hint' + (audioUnlocked ? ' gone' : ''), text: (U.isTouch() ? 'Tap' : 'Click or press a key') + ' to wake the music' }),
        el('span', { class: 'title-ver', text: 'Prologue & Act I \u00B7 Northumbria, 867\u2013883' })
      ])
    ]));
  }

  function boot() {
    Game.UI.init();
    if (Game.state.settings.reduceMotion) Game.UI.layers.root.classList.add('reduce-motion');
    if (Game.Debug && Game.Debug.initPanel) Game.Debug.initPanel();
    ['pointerdown', 'keydown', 'touchstart'].forEach(function (ev) {
      window.addEventListener(ev, unlockAudio, { once: false, passive: true, capture: true });
    });
    // Optional autostart for tests and the debug panel: ?scene=<id> or ?chapter=<id>
    var scene = U.queryParam('scene');
    var chap = U.queryParam('chapter');
    if (scene && Game.Scenes[scene]) { Game.Runner.start(scene); return; }
    if (chap) { if (Game.Runner.startChapter(chap)) return; }
    Main.showTitle();
  }

  Game.Main = Main;
  Main.boot = boot;
  Main.unlockAudio = unlockAudio;

  if (!window.WOTB_NO_AUTOBOOT) {
    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', boot);
    else boot();
  }
})();
