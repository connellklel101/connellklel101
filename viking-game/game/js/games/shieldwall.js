/* The Wolf of Two Bloods — Game.ShieldWall
 *
 * The shield-wall battle screen. Two lines of locked shields grind into each other; the
 * player stands in the front rank (highlighted in gold) and fights to a drum:
 *   - HEAVE on the beat (Space / tap / the big button). Perfect timing shoves harder and
 *     lifts the line's morale.
 *   - Stab HIGH or LOW when the man in front shows his guard (pick the other one).
 *   - FILL THE GAP when a man beside you falls; STRIKE THE GAP when one of theirs does.
 *   - Commands with cooldowns: Lock Shields, Hold!, Heave Together, and an ally's
 *     once-per-battle ability (Eydis: Shield-Breaker).
 *
 *   Game.ShieldWall.start(config) -> Promise<{ result: 'win'|'lose'|'betrayed', survivedSec }>
 *   config: { mission: 'training'|'ashby_ridge', title, bg, tutorial, allies: { eydis: true } }
 *
 * 'training' is Ulfr's first wall against a Mercian fyrd, with Sigtrygg coaching at his
 * shoulder (gentle lessons, then a real bout; can be won or lost).
 * 'ashby_ridge' is the scripted betrayal: the line does well until Hrolf's section steps
 * back without orders, the wall collapses, and the player fights to survive. It always
 * resolves 'betrayed'; survivedSec counts from the collapse.
 *
 * Parts: 1. DATA (missions, lines)  2. ENGINE (pure, time-stepped; can be simulated
 * headless: Game.ShieldWall._engine)  3. VIEW (canvas battlefield, meters, prompts,
 * commands, coaching, callouts, endings)  4. API.
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var Game = window.Game;

  /* ======================================================================== helpers */
  function own(o, k) { return Object.prototype.hasOwnProperty.call(o, k); }
  function clamp(v, lo, hi) { return v < lo ? lo : v > hi ? hi : v; }
  function rnd() {
    try { if (Game.util && typeof Game.util.rng === 'function') return Game.util.rng(); } catch (e) { /* ignore */ }
    return Math.random();
  }
  function esc(s) {
    return String(s == null ? '' : s).replace(/[&<>"']/g, function (c) {
      return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c];
    });
  }
  function rich(s) { return esc(s).replace(/\*\*([^*]+)\*\*/g, '<b>$1</b>').replace(/\*([^*]+)\*/g, '<i>$1</i>'); }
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
    var n = (Game.state && Game.state.playerName) || 'Ulfr';
    return String(text == null ? '' : text).replace(/\{player\}/g, n);
  }
  function isTouch() {
    try { if (Game.util && Game.util.isTouch) return !!Game.util.isTouch(); } catch (e) { /* ignore */ }
    return ('ontouchstart' in window) || (navigator.maxTouchPoints > 0);
  }
  function charInfo(who, nameOverride) {
    var C = Game.Characters || {};
    if (who === 'player') return { name: (Game.state && Game.state.playerName) || 'Ulfr', color: '#e0a35a' };
    var c = C[who];
    return { name: nameOverride || (c && c.name) || String(who || '').replace(/_/g, ' '), color: (c && c.color) || '#e8dcc0' };
  }
  function portraitSvg(id, mood) {
    try { if (Game.Art && typeof Game.Art.portrait === 'function') return Game.Art.portrait(id, mood) || ''; } catch (e) { /* ignore */ }
    return '';
  }
  function fmtTime(sec) {
    sec = Math.max(0, Math.floor(sec));
    return Math.floor(sec / 60) + ':' + (sec % 60 < 10 ? '0' : '') + (sec % 60);
  }

  /* ======================================================================== 1. DATA */

  var MISSIONS = {
    training: {
      title: 'First Shield-Wall: The Mercian Stream',
      place: 'A stream on the Mercian border \u00B7 Spring, 875',
      bg: 'army_march',
      slots: 9,
      beat: 1.4,
      window: { perfect: 0.12, good: 0.28 },
      our: { str: 100, mor: 60 },
      foe: { str: 100, mor: 55 },
      ourForce: 3.0, foeForce: 4.2,
      ourAttr: 0.55, foeAttr: 1.0,
      gaps: [5.0, 7.0],
      dur: { stab: 3.4, fill: 3.6, exploit: 3.0, shove: 3.4 },
      weights: { stab: 44, fill: 18, exploit: 22, shove: 16 },
      heave: { good: 5, perfect: 8 },
      dmg: { stab: 6, exploit: 9, eydis: 14, fillMiss: 8, stabMiss: 2.5, shove: 5 },
      cap: 150,
      ourSide: 'trainee', foeSide: 'fyrd',
      coach: 'sigtrygg'
    },
    ashby_ridge: {
      title: 'The Ford at Ashby Ridge',
      place: 'The Mercian border \u00B7 Late summer, 883',
      bg: 'ashby_ford',
      slots: 11,
      beat: 1.15,
      window: { perfect: 0.09, good: 0.2 },
      our: { str: 100, mor: 62 },
      foe: { str: 100, mor: 60 },
      ourForce: 3.6, foeForce: 5.0,
      ourAttr: 0.8, foeAttr: 1.0,
      gaps: [4.0, 5.6],
      dur: { stab: 2.4, fill: 2.5, exploit: 2.2, shove: 3.0 },
      weights: { stab: 44, fill: 20, exploit: 20, shove: 16 },
      heave: { good: 5, perfect: 8 },
      dmg: { stab: 5, exploit: 8, eydis: 12, fillMiss: 10, stabMiss: 3, shove: 6 },
      betrayAt: 70, betrayEarliest: 46, betrayFoeStr: 44,
      floors: { foeStr: 32, ourStr: 45, ourMor: 35 },
      collapse: {
        startStr: 30, startMor: 22, drain: 0.85, drainGrow: 0.018, cap: 105,
        gaps: [2.6, 3.6], dur: { stab: 1.9, fill: 2.0, exploit: 1.9, shove: 2.4 },
        gain: { perfect: 0.9, good: 0.5, stab: 3, fill: 3, fillMiss: 6, exploit: 2.5, eydis: 8 }
      },
      hrolfSlots: 3,
      ourSide: 'dane', foeSide: 'saxon'
    }
  };

  /* Training: Sigtrygg's lessons. wait = the battle pauses until the player taps on. */
  var TUTORIAL = [
    { id: 'intro', lines: [
      'Eyes front, {player}. A shield-wall is a house, and every man in it is a plank. One plank rots, and the roof comes down on all of us.',
      'That is the fyrd. Farmers with their fathers\u2019 spears. They will be braver than you think and worse at this than they think. They want to shove us back into that stream. Do not let them.',
      'Hear our drum? When it strikes, you shove with your whole weight. Not before. Not after. ON the beat. Watch the ring close, and HEAVE.'
    ] },
    { id: 'heave', objective: 'Heave on the beat: {n} of 4 good shoves.' },
    { id: 'stab', lines: [
      'Good. Your feet remember what your head forgets.',
      'Now the man in front of you. Where is his shield? If he guards HIGH, go LOW: under the rim, at his shins. If he guards LOW, go HIGH, over it. Go where the shield is NOT.'
    ], objective: 'Read his guard, and stab where it is not.' },
    { id: 'fill', say: 'Asgeir\u2019s down! A gap beside you! Step into his place, NOW, before they pour through!', objective: 'Fill the gap!' },
    { id: 'exploit', say: 'There! A hole in THEIR wall! Put your spear in it!', objective: 'Strike the gap!' },
    { id: 'shove', lines: [
      'Feel that? Their thegn is screaming them into one great shove. You do not shove back. You LOCK SHIELDS. Rim over rim. Let it break on you like a wave on rocks.'
    ], objective: 'They are gathering for a great shove: Lock Shields!' },
    { id: 'together', lines: [
      'Ha! Like a wave on rocks. But mind: with shields locked you cannot heave. Drop them once it passes.',
      'Two more words you will shout one day. HOLD! and the men will not lose heart for a while, whatever they see. HEAVE TOGETHER! and the whole line shoves as one, four beats. Try it now. Every beat, mind.'
    ], objective: 'Call Heave Together, then heave on all four beats.' },
    { id: 'eydis', lines: [
      'And my daughter has been itching to break something since sunrise. Let her loose.'
    ], objective: 'Call on Eydis: Shield-Breaker.' },
    { id: 'fight', lines: [
      'Enough teaching. Their second rank is coming up, fresh men, and I am done holding your hand. Now BREAK them!'
    ] }
  ];
  var COACH_FEEDBACK = {
    early: ['Too early! Wait for the drum.', 'Early! Let the ring close first.'],
    late: ['Too late, boy. The drum does not wait for you.', 'Late! Shove WHEN it strikes.'],
    perfect: ['That\u2019s it! Like that!', 'Ha! Feel that? That is a shove.'],
    stabWrong: 'He had it covered. Look at his SHIELD, not his face. Go where it isn\u2019t.',
    stabOk: 'Ha! He\u2019ll limp home to his plough.',
    fillOk: 'Good. You fill a gap, you save a dozen men. Asgeir will live, if he stops bleeding on my boots.',
    exploitOk: 'That is how walls die: one hole at a time.',
    lockPressed: 'Hold\u2026 hold\u2026 here it comes\u2026',
    togetherGood: 'Now THAT is a wall.',
    togetherRagged: 'Ragged. The drum is your friend, not your enemy.',
    eydisDone: 'Gods help the man who marries that girl.',
    win: 'There it goes! Feel it? That is a wall breaking. Theirs, not ours!',
    lose: '{player}! Your SHIELD! Get your shield UP\u2014',
    remind: {
      heave: 'Watch the ring above your shield. When it closes on the gold, HEAVE. Again. Again.',
      stab: 'His SHIELD, boy. Where is it? Stab where it is not.',
      fill: 'The gap! Step into it before they do!',
      exploit: 'Their hole will not stay open all day. Strike it!',
      shove: 'LOCK SHIELDS! Now, before it lands!',
      together: 'Shout it! Heave Together, and then four heaves on the drum.',
      eydis: 'Call your sister. She is not going to wait much longer.'
    },
    cap: 'Horns on both sides! The walls stagger apart, gasping. Look at them. Look who gave more ground.'
  };

  var SHOUTS = {
    dane: ['ODIN!', 'Heave!', 'Hold!', 'Shields!', 'Thor!', 'Push!'],
    trainee: ['Heave!', 'Hold!', 'Push!', 'Shields!'],
    fyrd: ['Out! Out!', 'Hold, lads!', 'Push them in the water!', 'For the shire!'],
    saxon: ['Out! Out!', 'For Christ!', 'Hold them!', 'Shields!', 'Push!']
  };

  var ASHBY_LINES = {
    start: 'The Ford at Ashby Ridge. The Saxon fyrd holds the slope above the ford, and the river is at your backs. Hrolf\u2019s crew holds the right flank.',
    eydisStart: 'Shoulder to shoulder, little brother. Like Father taught us.',
    gaining: 'They\u2019re giving ground! PUSH!',
    reserves: 'Fresh Saxon spears push into their line from the slope behind.',
    betray1: 'Hrolf\u2019s men are pulling back!',
    betrayEydis: '{player}! They\u2019re leaving us! Hrolf is LEAVING us!',
    betrayThink: 'No horn. No order. They just\u2026 stepped back.',
    betray2: 'No order was given. Hrolf\u2019s banner goes back up the ford, and his shields go with it.',
    betray3: 'The Saxons see the gap.',
    collapse: 'The wall is broken. Fight for your life!',
    collapseEydis: 'Back to back, {player}! BACK TO BACK!',
    cries: ['Where is Hrolf?!', 'Shields! To me! To me!', 'They\u2019re behind us!', 'Hold! HOLD, damn you!'],
    struck: 'A Saxon spear finds the gap beneath your shield.',
    down: 'You are struck down.',
    downSub: 'The last thing you see is a Saxon banner against the sky, and far back across the ford, Hrolf\u2019s black shields. Watching.'
  };

  /* ======================================================================== 2. ENGINE */

  function hasEydis(cfg) {
    var a = cfg && cfg.allies;
    if (!a) return false;
    if (Array.isArray(a)) return a.indexOf('eydis') >= 0;
    return !!a.eydis;
  }

  function createBattle(cfg) {
    cfg = cfg || {};
    var M = MISSIONS[cfg.mission] || MISSIONS.training;
    var id = MISSIONS[cfg.mission] ? cfg.mission : 'training';
    var N = M.slots;
    var mid = Math.floor(N / 2);
    var B = {
      id: id, M: M, cfg: cfg, eydis: hasEydis(cfg),
      t: 0, phase: 'fight', paused: false,
      our: { str: M.our.str, mor: M.our.mor }, foe: { str: M.foe.str, mor: M.foe.mor },
      push: 0,
      clock: 0, beatIdx: 0, lastTapIdx: -99, streak: 0,
      lock: { until: -1, cd: -1 }, hold: { until: -1, cd: -1 }, tog: null, togCd: -1, eydisUsed: false,
      prompt: null, nextEventAt: 3.5, shoveAt: -1,
      ourSlots: [], foeSlots: [], playerSlot: mid, eydisSlot: -1,
      stats: { perfect: 0, good: 0, off: 0, stabOk: 0, stabMiss: 0, fills: 0, fillsMissed: 0, exploits: 0, commands: 0, shovesBlocked: 0, shovesTaken: 0 },
      events: [], result: null, over: false,
      collapseT: -1, survived: 0, betrayT: -1, betrayStage: 0,
      tut: null, said: {}, reservesTold: false, gainingTold: 0, crySeq: 0
    };
    for (var i = 0; i < N; i++) {
      var kind = i === mid ? 'player' : 'man';
      if (id === 'ashby_ridge' && i >= N - M.hrolfSlots) kind = 'hrolf';
      B.ourSlots.push({ alive: true, kind: kind, design: (i * 7 + 3) % 8, dead: false });
      B.foeSlots.push({ alive: true, kind: 'foe', design: (i * 5 + 1) % 8, dead: false });
    }
    if (B.eydis) { B.eydisSlot = mid - 1; B.ourSlots[mid - 1].kind = 'eydis'; }
    if (id === 'training') {
      B.tut = { step: 0, heaves: 0, waiting: false, sub: 0 };
      B.nextEventAt = 1e9;
    }
    return B;
  }

  function ev(B, e) { B.events.push(e); return e; }
  function nextBeatTime(B) { var P = B.M.beat; return (Math.floor(B.clock / P) + 1) * P; }
  function inCollapse(B) { return B.phase === 'collapse'; }
  function locked(B) { return B.t < B.lock.until; }
  function holding(B) { return B.t < B.hold.until; }

  function addMor(B, side, d) {
    if (d < 0 && side === 'our' && holding(B)) return;
    B[side].mor = clamp(B[side].mor + d, 0, 100);
  }
  function addStr(B, side, d) { B[side].str = clamp(B[side].str + d, 0, 100); }

  function curDur(B, kind) {
    if (inCollapse(B)) return B.M.collapse.dur[kind];
    return B.M.dur[kind];
  }

  /* ---- prompts ---- */
  function openPrompt(B, kind, opts) {
    opts = opts || {};
    var p = { kind: kind, t0: B.t, dur: opts.noTimeout ? Infinity : (opts.dur || curDur(B, kind)), forced: !!opts.noTimeout };
    if (kind === 'stab') p.guard = opts.guard || (rnd() < 0.5 ? 'high' : 'low');
    if (kind === 'fill') {
      var cand = [];
      var mid = B.playerSlot;
      [mid - 1, mid + 1, mid - 2, mid + 2].forEach(function (i) {
        var s = B.ourSlots[i];
        if (s && s.alive && s.kind === 'man') cand.push(i);
      });
      if (!cand.length) return null;
      // Prefer the neighbour nearer the middle of the line, so the player stays central.
      var centre = Math.floor(B.M.slots / 2);
      cand.sort(function (a, b) { return Math.abs(a - centre) - Math.abs(b - centre); });
      p.slot = Math.abs(cand[0] - mid) === 1 ? cand[0] : (cand.filter(function (c) { return Math.abs(c - mid) === 1; })[0] || cand[0]);
      B.ourSlots[p.slot].alive = false;
      ev(B, { type: 'fall', side: 'our', slot: p.slot });
      ev(B, { type: 'sfx', name: 'scream' });
    }
    if (kind === 'exploit') {
      var fs = opts.slot !== undefined ? opts.slot : B.playerSlot + (rnd() < 0.5 ? 0 : (rnd() < 0.5 ? -1 : 1));
      fs = clamp(fs, 0, B.M.slots - 1);
      p.slot = fs;
      p.width = opts.width || 1;
      for (var w = 0; w < p.width; w++) {
        var k = clamp(fs - Math.floor(p.width / 2) + w, 0, B.M.slots - 1);
        if (B.foeSlots[k].alive) { B.foeSlots[k].alive = false; ev(B, { type: 'fall', side: 'foe', slot: k }); }
      }
    }
    if (kind === 'shove') {
      ev(B, { type: 'callout', text: 'They gather for a great shove! LOCK SHIELDS!', style: 'warn' });
      ev(B, { type: 'sfx', name: 'drum' });
    }
    B.prompt = p;
    ev(B, { type: 'prompt', prompt: p });
    return p;
  }

  function closePrompt(B, ok, extra) {
    var p = B.prompt;
    if (!p) return;
    B.prompt = null;
    var r = { type: 'promptResult', kind: p.kind, ok: ok, slot: p.slot, guard: p.guard };
    if (extra) for (var k in extra) if (own(extra, k)) r[k] = extra[k];
    ev(B, r);
    var M = B.M, C = M.collapse;
    var col = inCollapse(B);
    if (p.kind === 'stab') {
      if (ok) {
        B.stats.stabOk++;
        addStr(B, 'foe', -M.dmg.stab); addMor(B, 'foe', -3); addMor(B, 'our', 1);
        if (col) addStr(B, 'our', C.gain.stab);
        var fslot = B.playerSlot;
        if (B.foeSlots[fslot] && B.foeSlots[fslot].alive) { B.foeSlots[fslot].alive = false; ev(B, { type: 'fall', side: 'foe', slot: fslot }); scheduleRefill(B, 'foe', fslot, 1.6); }
        ev(B, { type: 'sfx', name: 'scream' });
        if (!B.tut && rnd() < 0.35) B.chainExploit = B.t + 0.5;
      } else {
        B.stats.stabMiss++;
        addStr(B, 'our', -M.dmg.stabMiss * (col ? 1.2 : 1)); addMor(B, 'our', -2);
        ev(B, { type: 'sfx', name: 'shield_hit' });
        if (!B.tut && rnd() < 0.3) B.chainFill = B.t + 0.6;
      }
    } else if (p.kind === 'fill') {
      if (ok) {
        B.stats.fills++;
        addMor(B, 'our', 3); B.push = clamp(B.push + 3, -100, 100);
        if (col) addStr(B, 'our', C.gain.fill);
        // The player steps into the gap; a man from the second rank takes the old place.
        var old = B.playerSlot;
        B.ourSlots[p.slot].alive = true; B.ourSlots[p.slot].kind = 'player';
        B.ourSlots[old].kind = 'man'; B.ourSlots[old].alive = true;
        B.playerSlot = p.slot;
        ev(B, { type: 'fill', from: old, to: p.slot });
      } else {
        B.stats.fillsMissed++;
        addStr(B, 'our', -(col ? C.gain.fillMiss : M.dmg.fillMiss)); addMor(B, 'our', -5);
        B.push = clamp(B.push - 15, -100, 100);
        ev(B, { type: 'callout', text: 'They\u2019re through the gap!', style: 'bad' });
        ev(B, { type: 'shake', amount: 0.7 });
        scheduleRefill(B, 'our', p.slot, 2.2);
      }
    } else if (p.kind === 'exploit') {
      if (ok) {
        B.stats.exploits++;
        addStr(B, 'foe', -M.dmg.exploit); addMor(B, 'foe', -5); B.push = clamp(B.push + 8, -100, 100);
        if (col) addStr(B, 'our', C.gain.exploit);
        ev(B, { type: 'sfx', name: 'scream' });
      }
      for (var w = 0; w < (p.width || 1); w++) {
        var kk = clamp(p.slot - Math.floor((p.width || 1) / 2) + w, 0, M.slots - 1);
        scheduleRefill(B, 'foe', kk, ok ? 2.4 : 0.9);
      }
    } else if (p.kind === 'shove') {
      if (ok) {
        B.stats.shovesBlocked++;
        addMor(B, 'our', 3); addMor(B, 'foe', -2);
        B.push = clamp(B.push - 3, -100, 100);
        ev(B, { type: 'callout', text: 'The shields hold!', style: 'good' });
        ev(B, { type: 'sfx', name: 'shield_hit' });
      } else {
        B.stats.shovesTaken++;
        B.push = clamp(B.push - 22, -100, 100);
        addStr(B, 'our', -M.dmg.shove); addMor(B, 'our', -4);
        ev(B, { type: 'callout', text: 'The great shove hits you like a falling wall!', style: 'bad' });
        ev(B, { type: 'shake', amount: 1 });
        ev(B, { type: 'sfx', name: 'shield_hit' });
      }
    }
  }

  function scheduleRefill(B, side, slot, delay) {
    B.refills = B.refills || [];
    B.refills.push({ side: side, slot: slot, at: B.t + delay });
  }

  /* ---- player actions (all return true if they did something) ---- */
  function heave(B) {
    if (B.over || B.paused || B.phase === 'betrayal' || B.phase === 'end') return false;
    var M = B.M, P = M.beat;
    if (locked(B)) { ev(B, { type: 'heave', quality: 'locked' }); return false; }
    var k = Math.round(B.clock / P);
    if (k < 1) k = 1;
    var off = B.clock - k * P;
    var ao = Math.abs(off);
    if (k === B.lastTapIdx && ao <= M.window.good) { return false; }
    var q;
    if (ao <= M.window.perfect) q = 'perfect';
    else if (ao <= M.window.good) q = 'good';
    else q = off < 0 ? 'early' : 'late';
    if (q === 'perfect' || q === 'good') {
      B.lastTapIdx = k;
      B.streak++;
      var mult = 1 + Math.min(B.streak, 6) * 0.06;
      var tog = B.tog && k >= B.tog.start && k < B.tog.start + 4;
      if (tog) { mult *= 2; B.tog.hits++; }
      var amt = (q === 'perfect' ? M.heave.perfect : M.heave.good) * mult;
      B.push = clamp(B.push + amt, -100, 100);
      addMor(B, 'our', q === 'perfect' ? 2 : 0.6);
      addMor(B, 'foe', q === 'perfect' ? -1 : -0.3);
      if (inCollapse(B)) addStr(B, 'our', M.collapse.gain[q]);
      B.stats[q]++;
      ev(B, { type: 'heave', quality: q, push: amt, together: !!tog, streak: B.streak });
      if (B.tut && B.tut.step === 1) B.tut.heaves++;
    } else {
      B.streak = 0;
      B.stats.off++;
      B.push = clamp(B.push - 0.6, -100, 100);
      ev(B, { type: 'heave', quality: q, offset: off });
    }
    return true;
  }

  function stab(B, where) {
    if (B.over || B.paused) return false;
    var p = B.prompt;
    if (!p || p.kind !== 'stab') return false;
    var ok = where !== p.guard;
    if (p.forced && !ok) {
      // Training: a wrong stab is explained and the prompt stays open.
      ev(B, { type: 'promptResult', kind: 'stab', ok: false, retry: true, guard: p.guard });
      ev(B, { type: 'coach', text: COACH_FEEDBACK.stabWrong });
      ev(B, { type: 'sfx', name: 'shield_hit' });
      B.stats.stabMiss++;
      return true;
    }
    closePrompt(B, ok, { where: where });
    if (B.tut && B.tut.step === 2 && ok) { ev(B, { type: 'coach', text: COACH_FEEDBACK.stabOk }); tutAdvance(B); }
    return true;
  }

  function react(B) {
    if (B.over || B.paused) return false;
    var p = B.prompt;
    if (!p || (p.kind !== 'fill' && p.kind !== 'exploit')) return false;
    var kind = p.kind;
    closePrompt(B, true);
    if (B.tut && ((B.tut.step === 3 && kind === 'fill') || (B.tut.step === 4 && kind === 'exploit'))) {
      ev(B, { type: 'coach', text: kind === 'fill' ? COACH_FEEDBACK.fillOk : COACH_FEEDBACK.exploitOk });
      tutAdvance(B);
    }
    return true;
  }

  var COMMANDS = {
    lock: { label: 'Lock Shields', key: '1', dur: 6, cd: 20 },
    hold: { label: 'Hold!', key: '2', dur: 10, cd: 45 },
    together: { label: 'Heave Together', key: '3', dur: 0, cd: 15 },
    eydis: { label: 'Eydis: Shield-Breaker', key: '4', dur: 0, cd: 0 }
  };

  function commandState(B, id) {
    if (id === 'eydis') return { ready: B.eydis && !B.eydisUsed, active: false, cdLeft: 0, cdFrac: B.eydisUsed ? 1 : 0, available: B.eydis };
    var c = COMMANDS[id];
    var cdUntil = id === 'together' ? B.togCd : B[id].cd;
    var active = id === 'together' ? !!B.tog : B.t < B[id].until;
    var cdLeft = Math.max(0, cdUntil - B.t);
    return { ready: cdLeft <= 0 && !active, active: active, cdLeft: cdLeft, cdFrac: cdLeft / c.cd, available: true };
  }

  function command(B, id) {
    if (B.over || B.paused || B.phase === 'betrayal' || B.phase === 'end') return false;
    var st = commandState(B, id);
    if (!st.available || !st.ready) { ev(B, { type: 'cmdDenied', id: id, cdLeft: st.cdLeft }); return false; }
    var c = COMMANDS[id];
    B.stats.commands++;
    if (id === 'lock') {
      B.lock.until = B.t + c.dur; B.lock.cd = B.t + c.cd;
      ev(B, { type: 'command', id: id, text: 'LOCK SHIELDS!' });
      ev(B, { type: 'sfx', name: 'shield_hit' });
      if (B.tut && B.tut.step === 5 && B.prompt && B.prompt.kind === 'shove') {
        // In the lesson the shove waits for the lock; now let it come.
        B.prompt.t0 = B.t; B.prompt.dur = 1.6;
        ev(B, { type: 'coach', text: COACH_FEEDBACK.lockPressed });
      }
    } else if (id === 'hold') {
      B.hold.until = B.t + c.dur; B.hold.cd = B.t + c.cd;
      addMor(B, 'our', 4);
      ev(B, { type: 'command', id: id, text: 'HOLD!' });
      ev(B, { type: 'sfx', name: 'horn' });
    } else if (id === 'together') {
      var P = B.M.beat;
      var next = Math.floor(B.clock / P) + 1;
      // If we are already inside the "good" window of the next beat, count from it.
      B.tog = { start: next, hits: 0 };
      B.togCd = B.t + c.cd;
      ev(B, { type: 'command', id: id, text: 'HEAVE TOGETHER!' });
      ev(B, { type: 'sfx', name: 'drum' });
    } else if (id === 'eydis') {
      B.eydisUsed = true;
      addStr(B, 'foe', -B.M.dmg.eydis); addMor(B, 'foe', -8); addMor(B, 'our', 6);
      B.push = clamp(B.push + 10, -100, 100);
      if (inCollapse(B)) addStr(B, 'our', B.M.collapse.gain.eydis);
      ev(B, { type: 'command', id: id, text: 'Eydis: \u201CMake way!\u201D' });
      ev(B, { type: 'eydis' });
      ev(B, { type: 'sfx', name: 'shield_hit' });
      if (B.prompt && B.prompt.kind !== 'shove') closePrompt(B, false, { superseded: true });
      if (!B.prompt) openPrompt(B, 'exploit', { slot: B.eydisSlot >= 0 ? B.eydisSlot : B.playerSlot, width: 3, dur: Math.max(2.6, curDur(B, 'exploit')) });
      if (B.tut && B.tut.step === 7) B.tut.eydisDone = true;
    }
    return true;
  }

  /* ---- the training script ---- */
  function tutStepDef(B) { return TUTORIAL[B.tut.step]; }
  function tutAdvance(B) {
    B.tut.step++;
    if (B.tut.step === 7 && !B.eydis) B.tut.step++;
    B.tut.started = false;
    // Give Sigtrygg's last remark a moment on screen before the next lesson.
    B.tut.delayUntil = B.t + 1.8;
  }
  function tutorialTick(B) {
    var T = B.tut;
    if (!T || T.step >= TUTORIAL.length) return;
    var d = tutStepDef(B);
    if (!T.started && T.delayUntil && B.t < T.delayUntil) return;
    if (!T.started) {
      T.started = true;
      if (d.lines && d.lines.length) { ev(B, { type: 'coachWait', lines: d.lines.slice() }); B.paused = true; }
      if (d.say) ev(B, { type: 'coach', text: d.say });
      if (d.objective) ev(B, { type: 'objective', text: d.objective.replace('{n}', String(T.heaves)) });
      if (d.id === 'stab') T.pendingPrompt = 'stab';
      if (d.id === 'fill') T.pendingPrompt = 'fill';
      if (d.id === 'exploit') T.pendingPrompt = 'exploit';
      if (d.id === 'shove') T.pendingPrompt = 'shove';
      if (d.id === 'fight') {
        B.nextEventAt = B.t + 3;
        T.fightStart = B.t;
        // The fyrd brings its second rank forward for the real bout.
        B.foe.str = Math.max(B.foe.str, 80); B.foe.mor = Math.max(B.foe.mor, 55);
        B.our.str = Math.max(B.our.str, 90); B.our.mor = Math.max(B.our.mor, 60);
        B.push = 0;
        B.foeSlots.forEach(function (sl, i) { if (!sl.alive) { sl.alive = true; ev(B, { type: 'refill', side: 'foe', slot: i }); } });
        ev(B, { type: 'objective', text: 'Break their wall!' });
      }
      return;
    }
    if (B.paused) return;
    // A nudge from Sigtrygg if a lesson stalls.
    if (T.stepStart === undefined || T.stepFor !== T.step) { T.stepFor = T.step; T.stepStart = B.t; T.reminded = 0; }
    var rm = COACH_FEEDBACK.remind[d.id];
    if (rm && B.t - T.stepStart > 12 + T.reminded * 14 && T.reminded < 3) { T.reminded++; ev(B, { type: 'coach', text: rm }); }
    if (T.pendingPrompt && !B.prompt) {
      var k = T.pendingPrompt;
      T.pendingPrompt = null;
      openPrompt(B, k, { noTimeout: true, guard: k === 'stab' ? 'high' : undefined });
    }
    if (d.id === 'intro') { tutAdvance(B); T.delayUntil = 0; return; }
    if (d.id === 'heave') {
      if (T.lastShown !== T.heaves) { T.lastShown = T.heaves; ev(B, { type: 'objective', text: d.objective.replace('{n}', String(Math.min(4, T.heaves))) }); }
      if (T.heaves >= 4) tutAdvance(B);
    } else if (d.id === 'shove') {
      if (T.shoveDone) tutAdvance(B);
    } else if (d.id === 'together') {
      if (T.togDone) tutAdvance(B);
    } else if (d.id === 'eydis') {
      if (T.eydisDone && !B.prompt) { ev(B, { type: 'coach', text: COACH_FEEDBACK.eydisDone }); tutAdvance(B); }
    }
  }

  /* ---- the director: picks the next event ---- */
  function director(B) {
    if (B.prompt || B.phase === 'betrayal' || B.phase === 'end') return;
    if (B.chainExploit && B.t >= B.chainExploit) { B.chainExploit = 0; openPrompt(B, 'exploit'); B.nextEventAt = B.t + gapTime(B); return; }
    if (B.chainFill && B.t >= B.chainFill) { B.chainFill = 0; if (openPrompt(B, 'fill')) { B.nextEventAt = B.t + gapTime(B); return; } }
    if (B.t < B.nextEventAt) return;
    var W = B.M.weights;
    var pool = [['stab', W.stab], ['fill', W.fill], ['exploit', W.exploit]];
    if (!locked(B)) pool.push(['shove', W.shove]);
    if (inCollapse(B)) { pool[0][1] *= 1.2; pool[1][1] *= 1.4; }
    var tot = 0;
    pool.forEach(function (p) { tot += p[1]; });
    var r = rnd() * tot, kind = 'stab';
    for (var i = 0; i < pool.length; i++) { r -= pool[i][1]; if (r <= 0) { kind = pool[i][0]; break; } }
    var opened = openPrompt(B, kind);
    if (!opened) openPrompt(B, 'stab');
    B.nextEventAt = B.t + (B.prompt ? Math.min(B.prompt.dur, 4) : 0) + gapTime(B);
  }
  function gapTime(B) {
    var g = inCollapse(B) ? B.M.collapse.gaps : B.M.gaps;
    return g[0] + rnd() * (g[1] - g[0]);
  }

  /* ---- Ashby Ridge: the betrayal ---- */
  function betrayalTick(B) {
    var M = B.M;
    if (B.phase === 'fight') {
      // The line does well, but Saxon reserves keep feeding in and our line never quite breaks.
      if (B.foe.str < M.floors.foeStr + 8 && !B.reservesTold) {
        B.reservesTold = true;
        ev(B, { type: 'callout', text: ASHBY_LINES.reserves, style: 'info' });
      }
      B.foe.str = Math.max(B.foe.str, M.floors.foeStr);
      B.foe.mor = Math.max(B.foe.mor, 30);
      B.our.str = Math.max(B.our.str, M.floors.ourStr);
      B.our.mor = Math.max(B.our.mor, M.floors.ourMor);
      if (B.push > 55 && B.t - B.gainingTold > 20) { B.gainingTold = B.t; ev(B, { type: 'shout', side: 'our', text: ASHBY_LINES.gaining, big: true }); }
      if (B.t >= M.betrayAt || (B.t >= M.betrayEarliest && B.foe.str <= M.betrayFoeStr)) {
        B.phase = 'betrayal';
        B.betrayT = B.t;
        B.betrayStage = 0;
        if (B.prompt) closePrompt(B, false, { superseded: true, silent: true });
        B.lock.until = -1;
        B.tog = null;
        ev(B, { type: 'betray', stage: 0 });
      }
      return;
    }
    if (B.phase === 'betrayal') {
      var s = B.t - B.betrayT;
      var stages = [
        [0.01, function () {
          ev(B, { type: 'callout', text: ASHBY_LINES.betray1, style: 'bad', big: true, hold: 3.2 });
          ev(B, { type: 'camera', target: 'flank' });
          ev(B, { type: 'hrolfStep', step: 1 });
        }],
        [1.6, function () {
          if (B.eydis) ev(B, { type: 'say', who: 'eydis', text: ASHBY_LINES.betrayEydis });
          else ev(B, { type: 'think', text: ASHBY_LINES.betrayThink });
          ev(B, { type: 'hrolfStep', step: 2 });
        }],
        [3.4, function () {
          ev(B, { type: 'callout', text: ASHBY_LINES.betray2, style: 'info', hold: 2.6 });
          ev(B, { type: 'hrolfStep', step: 3 });
          for (var i = B.M.slots - B.M.hrolfSlots; i < B.M.slots; i++) { B.ourSlots[i].alive = false; B.ourSlots[i].dead = true; B.ourSlots[i].left = true; }
        }],
        [5.4, function () {
          ev(B, { type: 'sfx', name: 'horn' });
          ev(B, { type: 'callout', text: ASHBY_LINES.betray3, style: 'bad', big: true, hold: 2 });
          ev(B, { type: 'flood', on: true });
        }],
        [7.0, function () {
          ev(B, { type: 'camera', target: 'centre' });
          ev(B, { type: 'shake', amount: 1.2 });
          ev(B, { type: 'sfx', name: 'scream' });
          ev(B, { type: 'crash' });
        }],
        [8.6, function () {
          B.phase = 'collapse';
          B.collapseT = B.t;
          B.our.str = M.collapse.startStr;
          B.our.mor = M.collapse.startMor;
          B.push = Math.min(B.push, -55);
          B.nextEventAt = B.t + 1.2;
          ev(B, { type: 'collapse' });
          ev(B, { type: 'callout', text: ASHBY_LINES.collapse, style: 'bad', big: true, hold: 2.2 });
          if (B.eydis) ev(B, { type: 'say', who: 'eydis', text: ASHBY_LINES.collapseEydis, delay: 2.4 });
        }]
      ];
      while (B.betrayStage < stages.length && s >= stages[B.betrayStage][0]) {
        stages[B.betrayStage][1]();
        B.betrayStage++;
      }
      // Line strength crashes during the last seconds of the sequence.
      if (s > 7.0 && s < 8.6) {
        var f = (s - 7.0) / 1.6;
        B.our.str = Math.min(B.our.str, 70 - (70 - M.collapse.startStr) * f);
        B.our.mor = Math.min(B.our.mor, 60 - (60 - M.collapse.startMor) * f);
      }
      return;
    }
  }

  function collapseTick(B, dt) {
    var C = B.M.collapse;
    var s = B.t - B.collapseT;
    B.survived = s;
    // The fyrd has men to spare now; their wall never runs dry while ours dies.
    B.foe.str = Math.max(B.foe.str, 45);
    B.foe.mor = Math.max(B.foe.mor, 55);
    var drain = (C.drain + C.drainGrow * s) * (1.3 - B.our.mor / 200);
    if (locked(B)) drain *= 0.6;
    addStr(B, 'our', -drain * dt);
    B.our.mor = clamp(B.our.mor - (holding(B) ? 0 : 0.6 * dt), 0, 100);
    // Men fall from the broken right flank inward as the line dies.
    var N = B.M.slots;
    var aliveWanted = Math.ceil(B.our.str / 100 * (N - B.M.hrolfSlots) * 1.25);
    var alive = [];
    for (var i = 0; i < N; i++) if (B.ourSlots[i].alive && !B.ourSlots[i].dead) alive.push(i);
    if (alive.length > Math.max(2, aliveWanted)) {
      // drop the right-most man who is not the player or Eydis
      for (var j = alive.length - 1; j >= 0; j--) {
        var sl = B.ourSlots[alive[j]];
        if (sl.kind === 'man' && !(B.prompt && B.prompt.slot === alive[j])) {
          sl.alive = false; sl.dead = true;
          ev(B, { type: 'fall', side: 'our', slot: alive[j], dead: true });
          if (rnd() < 0.5) ev(B, { type: 'sfx', name: 'scream' });
          break;
        }
      }
    }
    if (s > 4 && Math.floor(s / 9) > B.crySeq) {
      B.crySeq = Math.floor(s / 9);
      ev(B, { type: 'shout', side: 'our', text: ASHBY_LINES.cries[(B.crySeq - 1) % ASHBY_LINES.cries.length], big: true });
    }
    if (B.our.str <= 0 || s >= C.cap) {
      B.phase = 'end';
      B.survived = s;
      if (B.prompt) closePrompt(B, false, { superseded: true, silent: true });
      ev(B, { type: 'struck' });
      B.result = 'betrayed';
      B.over = true;
      ev(B, { type: 'end', result: 'betrayed', survivedSec: Math.floor(s) });
    }
  }

  /* ---- the main tick ---- */
  function update(B, dt) {
    if (B.over || B.paused) return B.events;
    dt = Math.min(dt, 0.1);
    var M = B.M;
    B.t += dt;
    if (B.phase !== 'betrayal' && B.phase !== 'end') {
      // Drum.
      var P = M.beat;
      var prevIdx = Math.floor(B.clock / P);
      B.clock += dt;
      var idx = Math.floor(B.clock / P);
      if (idx > prevIdx) {
        B.beatIdx = idx;
        ev(B, { type: 'beat', idx: idx, together: !!(B.tog && idx >= B.tog.start && idx < B.tog.start + 4) });
      }
      // A beat that passed without a good shove breaks the streak.
      var closedIdx = Math.floor((B.clock - M.window.good) / P);
      if (closedIdx >= 1 && closedIdx > (B._lastClosed || 0)) {
        B._lastClosed = closedIdx;
        if (B.lastTapIdx !== closedIdx) B.streak = 0;
      }
      if (B.tog && B.clock > (B.tog.start + 3) * P + M.window.good) {
        var hits = B.tog.hits;
        B.tog = null;
        if (hits >= 4) { addMor(B, 'foe', -8); B.push = clamp(B.push + 10, -100, 100); ev(B, { type: 'callout', text: 'The whole line heaves as one!', style: 'good' }); ev(B, { type: 'sfx', name: 'cheer' }); }
        else if (hits >= 2) ev(B, { type: 'callout', text: 'A ragged heave, but they felt it.', style: 'info' });
        else ev(B, { type: 'callout', text: 'The heave falls apart. Keep to the drum!', style: 'warn' });
        ev(B, { type: 'togetherDone', hits: hits });
        if (B.tut && B.tut.step === 6) { B.tut.togDone = true; ev(B, { type: 'coach', text: hits >= 4 ? COACH_FEEDBACK.togetherGood : COACH_FEEDBACK.togetherRagged }); }
      }
    }

    if (B.tut) tutorialTick(B);
    if (B.paused) return B.events;

    // Pressure and attrition.
    var col = inCollapse(B);
    var tutQuiet = B.tut && B.tut.step < 8;
    if (B.phase === 'fight' || col) {
      var ourF = M.ourForce * (B.our.str / 100) * (0.6 + B.our.mor / 250);
      var foeF = M.foeForce * (B.foe.str / 100) * (0.6 + B.foe.mor / 250);
      if (col) foeF = M.foeForce * 1.2;
      if (locked(B)) { ourF = 0; foeF *= 0.4; }
      if (tutQuiet) B.push *= (1 - 0.25 * dt);   // during the lessons the wall just sways
      else B.push = clamp(B.push + (ourF - foeF) * dt, -100, 100);
      if (!col) {
        var fa = (0.22 + Math.max(0, B.push) / 100 * 0.9) * M.foeAttr * (tutQuiet ? 0.3 : 1);
        var oa = (0.18 + Math.max(0, -B.push) / 100 * 0.9) * M.ourAttr * (locked(B) ? 0.6 : 1) * (tutQuiet ? 0.2 : 1);
        addStr(B, 'foe', -fa * dt);
        addStr(B, 'our', -oa * dt);
        // Morale drifts toward how the fight looks.
        var tgt = clamp(50 + B.push * 0.25 + (B.our.str - B.foe.str) * 0.25, 5, 95);
        var dm = (tgt - B.our.mor) * 0.05 * dt;
        addMor(B, 'our', dm);
        var tgtF = clamp(50 - B.push * 0.25 + (B.foe.str - B.our.str) * 0.25, 5, 95);
        addMor(B, 'foe', (tgtF - B.foe.mor) * 0.05 * dt);
        if (B.our.mor < 25) addStr(B, 'our', -0.6 * dt);
        if (B.foe.mor < 25) addStr(B, 'foe', -0.6 * dt);
      }
      if (B.push >= 100) {
        B.push = 30;
        addStr(B, 'foe', -12); addMor(B, 'foe', -10); addMor(B, 'our', 5);
        ev(B, { type: 'callout', text: 'They stagger back into their own rear rank!', style: 'good' });
        ev(B, { type: 'shake', amount: 0.6 }); ev(B, { type: 'sfx', name: 'cheer' });
      } else if (B.push <= -100) {
        B.push = col ? -75 : -30;
        addStr(B, 'our', col ? -2 : -12); addMor(B, 'our', col ? -3 : -8);
        ev(B, { type: 'callout', text: 'We\u2019re driven back!', style: 'bad' });
        ev(B, { type: 'shake', amount: 0.8 }); ev(B, { type: 'sfx', name: 'shield_hit' });
      }
    }

    // Refills of fallen men.
    if (B.refills && B.refills.length) {
      for (var r = B.refills.length - 1; r >= 0; r--) {
        var rf = B.refills[r];
        if (B.t >= rf.at) {
          B.refills.splice(r, 1);
          var arr = rf.side === 'our' ? B.ourSlots : B.foeSlots;
          var sl = arr[rf.slot];
          if (sl && !sl.alive && !sl.dead && !(B.prompt && B.prompt.slot === rf.slot && ((B.prompt.kind === 'fill' && rf.side === 'our') || (B.prompt.kind === 'exploit' && rf.side === 'foe')))) {
            sl.alive = true;
            ev(B, { type: 'refill', side: rf.side, slot: rf.slot });
          }
        }
      }
    }

    // Prompt timeouts.
    if (B.prompt && B.t - B.prompt.t0 >= B.prompt.dur) {
      var p = B.prompt;
      if (p.kind === 'shove') {
        closePrompt(B, locked(B));
        if (B.tut && B.tut.step === 5) {
          B.tut.shoveDone = true;
        }
      } else closePrompt(B, false, { timeout: true });
    }

    if (B.id === 'ashby_ridge') {
      betrayalTick(B);
      if (inCollapse(B)) collapseTick(B, dt);
    }
    if (!B.tut || B.tut.step >= 8) director(B);

    // Endings (training).
    if (B.id === 'training' && !B.over) {
      var res = null;
      if (B.foe.str <= 0 || B.foe.mor <= 0) res = 'win';
      else if (B.our.str <= 0 || B.our.mor <= 0) res = 'lose';
      else if (B.tut && B.tut.fightStart !== undefined && B.t - B.tut.fightStart > M.cap) {
        res = B.foe.str <= B.our.str ? 'win' : 'lose';
        ev(B, { type: 'coach', text: COACH_FEEDBACK.cap });
      }
      if (res) {
        B.over = true; B.result = res; B.phase = 'end';
        if (B.prompt) closePrompt(B, false, { superseded: true, silent: true });
        ev(B, { type: 'end', result: res });
      }
    }
    return B.events;
  }

  function resume(B) { B.paused = false; }
  function takeEvents(B) { var e = B.events; B.events = []; return e; }

  var ENGINE = {
    MISSIONS: MISSIONS, COMMANDS: COMMANDS, TUTORIAL: TUTORIAL,
    createBattle: createBattle, update: update, heave: heave, stab: stab, react: react, command: command,
    commandState: commandState, resume: resume, takeEvents: takeEvents, locked: locked, holding: holding
  };

  /* ======================================================================== 3. VIEW */

  var SW_CSS = [
    '.sw-root{position:absolute;inset:0;overflow:hidden;color:#e8dcc0;font-family:Georgia,"Times New Roman",serif;-webkit-tap-highlight-color:transparent;user-select:none;-webkit-user-select:none;background:#0b0a0d;}',
    '.sw-root *{box-sizing:border-box;}',
    '.sw-bg{position:absolute;inset:0;opacity:.35;}',
    '.sw-shade{position:absolute;inset:0;background:radial-gradient(ellipse at 50% 35%,rgba(10,9,14,.35),rgba(6,5,8,.9) 80%);}',
    '.sw-wrap{position:absolute;inset:0;display:flex;flex-direction:column;gap:6px;padding:calc(6px + env(safe-area-inset-top,0px)) calc(10px + env(safe-area-inset-right,0px)) calc(8px + env(safe-area-inset-bottom,0px)) calc(10px + env(safe-area-inset-left,0px));}',
    '.sw-top{display:flex;align-items:center;gap:10px;min-height:40px;}',
    '.sw-titles{flex:1;min-width:0;}',
    '.sw-kicker{font-family:system-ui,sans-serif;font-size:.68rem;letter-spacing:.16em;text-transform:uppercase;color:#e0702a;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;}',
    '.sw-title{font-family:"Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;font-size:1.2rem;color:#f4e9cf;white-space:nowrap;overflow:hidden;text-overflow:ellipsis;line-height:1.2;}',
    '.sw-timer{font-family:system-ui,sans-serif;font-size:.78rem;padding:4px 10px;border-radius:999px;background:rgba(18,16,20,.8);border:1px solid rgba(232,220,192,.2);white-space:nowrap;font-variant-numeric:tabular-nums;}',
    '.sw-timer.bad{border-color:#9b1c1c;color:#ffd0c0;background:rgba(70,14,14,.85);}',
    '.sw-iconbtn{min-width:40px;min-height:40px;border-radius:50%;border:1px solid rgba(201,162,74,.5);background:rgba(18,16,20,.8);color:#e8dcc0;font:600 1.05rem system-ui,sans-serif;cursor:pointer;}',
    '.sw-iconbtn:hover,.sw-iconbtn:focus-visible{border-color:#c9a24a;outline:none;}',
    /* meters */
    '.sw-meters{display:grid;grid-template-columns:1fr 1.25fr 1fr;gap:12px;align-items:end;font-family:system-ui,sans-serif;}',
    '.sw-side .hd{display:flex;justify-content:space-between;align-items:baseline;font-size:.72rem;letter-spacing:.08em;text-transform:uppercase;color:#bfb39a;margin-bottom:3px;}',
    '.sw-side .hd b{font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:.95rem;letter-spacing:.02em;text-transform:none;color:#f4e9cf;font-weight:normal;}',
    '.sw-side.foe .hd{flex-direction:row-reverse;}',
    '.sw-row{display:flex;align-items:center;gap:6px;margin-top:3px;}',
    '.sw-row .l{width:52px;font-size:.66rem;color:#a89c84;text-transform:uppercase;letter-spacing:.06em;flex:none;}',
    '.sw-side.foe .sw-row{flex-direction:row-reverse;}',
    '.sw-side.foe .sw-row .l{text-align:right;}',
    '.sw-bar{flex:1;height:12px;border-radius:3px;background:rgba(0,0,0,.55);border:1px solid rgba(232,220,192,.18);position:relative;overflow:hidden;}',
    '.sw-bar i{position:absolute;top:0;bottom:0;left:0;width:50%;transition:width .25s;}',
    '.sw-side.foe .sw-bar i{left:auto;right:0;}',
    '.sw-bar.str i{background:linear-gradient(180deg,#d4b264,#8a6a28);}',
    '.sw-bar.mor i{background:linear-gradient(180deg,#8fb6d8,#3f6a8e);}',
    '.sw-side.foe .sw-bar.str i{background:linear-gradient(180deg,#c85a3a,#7a2a1a);}',
    '.sw-side.foe .sw-bar.mor i{background:linear-gradient(180deg,#b8a0c8,#5e4a72);}',
    '.sw-bar.low i{animation:swLow .7s ease-in-out infinite alternate;}',
    '@keyframes swLow{from{filter:brightness(1)}to{filter:brightness(1.6) saturate(1.4)}}',
    '.sw-bar .tag{position:absolute;right:4px;top:-1px;font-size:.62rem;color:#fff;text-shadow:0 1px 2px #000;}',
    '.sw-side.foe .sw-bar .tag{right:auto;left:4px;}',
    '.sw-bar.held{box-shadow:0 0 8px rgba(127,167,201,.8);border-color:#7fa7c9;}',
    '.sw-bar.locked{box-shadow:0 0 8px rgba(201,162,74,.8);border-color:#c9a24a;}',
    '.sw-push .hd{display:flex;justify-content:space-between;align-items:baseline;font-size:.66rem;color:#a89c84;margin-bottom:3px;text-transform:uppercase;letter-spacing:.06em;}',
    '.sw-push .hd b{font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:.95rem;color:#f4e9cf;font-weight:normal;letter-spacing:.12em;}',
    '.sw-pbar{height:20px;border-radius:4px;position:relative;overflow:hidden;background:linear-gradient(90deg,rgba(155,28,28,.45),rgba(0,0,0,.5) 45%,rgba(0,0,0,.5) 55%,rgba(201,162,74,.4));border:1px solid rgba(232,220,192,.22);}',
    '.sw-pbar .mid{position:absolute;left:50%;top:0;bottom:0;width:2px;margin-left:-1px;background:rgba(232,220,192,.5);}',
    '.sw-pbar .fill{position:absolute;top:3px;bottom:3px;border-radius:2px;}',
    '.sw-pbar .fill.pos{background:linear-gradient(90deg,#8a6a28,#e8c36a);}',
    '.sw-pbar .fill.neg{background:linear-gradient(270deg,#7a1d1d,#e05a4a);}',
    '.sw-pbar .mark{position:absolute;top:-2px;bottom:-2px;width:4px;margin-left:-2px;background:#f4e9cf;box-shadow:0 0 6px #000;border-radius:2px;}',
    '.sw-pcap{text-align:center;font-size:.72rem;color:#cfc3a6;margin-top:3px;min-height:1em;}',
    /* stage */
    '.sw-stage{flex:1;min-height:0;position:relative;border-radius:6px;overflow:hidden;box-shadow:0 0 0 1px rgba(201,162,74,.3),0 10px 40px rgba(0,0,0,.6);touch-action:manipulation;cursor:pointer;}',
    '.sw-stage canvas{display:block;position:absolute;left:0;top:0;width:100%;height:100%;}',
    '.sw-obj{position:absolute;right:8px;top:8px;max-width:min(46%,360px);font-size:.84rem;line-height:1.3;padding:5px 10px;border-left:3px solid #c9a24a;background:linear-gradient(90deg,rgba(18,16,20,.88),rgba(18,16,20,.6));color:#efe4c8;pointer-events:none;}',
    '.sw-obj:empty{display:none;}',
    '.sw-obj.pulse{animation:swPop .5s ease-out;}',
    '.sw-msg{position:absolute;left:8px;top:8px;max-width:min(52%,440px);display:flex;gap:8px;align-items:flex-start;padding:8px 10px;border-radius:6px;background:rgba(14,12,16,.9);border:1px solid rgba(232,220,192,.18);font-size:.92rem;line-height:1.35;transition:opacity .35s;cursor:default;}',
    '.sw-msg.off{opacity:0;pointer-events:none;}',
    '.sw-msg .pt{width:44px;height:52px;flex:none;border-radius:4px;overflow:hidden;background:#1c191f;display:none;}',
    '.sw-msg .pt svg{width:100%;height:100%;display:block;}',
    '.sw-msg.has-pt .pt{display:block;}',
    '.sw-msg .nm{font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:.85rem;letter-spacing:.04em;}',
    '.sw-msg .tx{color:#efe4c8;}',
    '.sw-msg.think .tx{font-style:italic;color:#cfe2f3;}',
    '.sw-msg.narr .tx{font-style:italic;color:#d8cba8;}',
    '.sw-msg .more{display:none;margin-top:4px;font-family:system-ui,sans-serif;font-size:.72rem;color:#c9a24a;letter-spacing:.05em;}',
    '.sw-msg.wait{border-color:rgba(201,162,74,.75);box-shadow:0 0 0 1px rgba(201,162,74,.25),0 8px 30px rgba(0,0,0,.6);cursor:pointer;}',
    '.sw-msg.wait .more{display:block;animation:swBlink 1.2s ease-in-out infinite;}',
    '@keyframes swBlink{50%{opacity:.45}}',
    '.sw-msg.pulse{animation:swPop .45s ease-out;}',
    '@keyframes swPop{0%{transform:translateY(4px);opacity:.3}100%{transform:none;opacity:1}}',
    '.sw-callout{position:absolute;left:50%;top:34%;transform:translate(-50%,-50%);max-width:92%;text-align:center;pointer-events:none;font-family:"Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;font-size:1.25rem;line-height:1.25;color:#f4e9cf;text-shadow:0 2px 6px #000,0 0 20px rgba(0,0,0,.8);opacity:0;transition:opacity .3s;background:rgba(10,8,12,.62);padding:.25em .7em;border-radius:8px;}',
    '.sw-callout.on{opacity:1;animation:swCall .4s ease-out;}',
    '.sw-callout.big{font-size:2rem;letter-spacing:.02em;}',
    '.sw-callout.good{color:#f4d58a;}',
    '.sw-callout.bad{color:#ff8a70;}',
    '.sw-callout.warn{color:#ffbf6a;}',
    '.sw-callout.info{color:#dfe8f0;font-style:italic;font-size:1.05rem;}',
    '@keyframes swCall{0%{transform:translate(-50%,-50%) scale(1.25);opacity:0}100%{transform:translate(-50%,-50%) scale(1);opacity:1}}',
    '.sw-flash{position:absolute;inset:0;pointer-events:none;opacity:0;transition:opacity .35s;}',
    '.sw-flash.red{background:radial-gradient(ellipse at center,rgba(155,28,28,0) 25%,rgba(155,28,28,.75));opacity:1;}',
    '.sw-flash.gold{background:radial-gradient(ellipse at center,rgba(201,162,74,0) 35%,rgba(201,162,74,.35));opacity:1;transition:opacity .15s;}',
    /* prompt */
    '.sw-prompt{position:absolute;left:50%;bottom:10px;transform:translateX(-50%);width:min(560px,calc(100% - 16px));display:none;flex-direction:column;gap:6px;padding:8px 10px 10px;border-radius:8px;background:rgba(14,12,16,.88);border:1px solid rgba(232,220,192,.25);box-shadow:0 10px 30px rgba(0,0,0,.6);cursor:default;}',
    '.sw-prompt.on{display:flex;animation:swPop .25s ease-out;}',
    '.sw-prompt.k-stab{border-color:rgba(224,112,42,.8);}',
    '.sw-prompt.k-fill{border-color:rgba(224,90,74,.95);background:rgba(50,12,12,.92);}',
    '.sw-prompt.k-exploit{border-color:rgba(201,162,74,.95);}',
    '.sw-prompt.k-shove{border-color:rgba(255,191,106,.95);background:rgba(50,30,8,.92);}',
    '.sw-prompt .ttl{text-align:center;font-family:"Palatino Linotype",Palatino,Georgia,serif;font-size:1.1rem;color:#f4e9cf;letter-spacing:.04em;}',
    '.sw-prompt .ttl small{display:block;font-family:system-ui,sans-serif;font-size:.72rem;color:#bfb39a;letter-spacing:.02em;}',
    '.sw-prompt .row{display:flex;gap:8px;align-items:stretch;}',
    '.sw-prompt .pic{flex:none;width:64px;display:flex;align-items:center;justify-content:center;}',
    '.sw-prompt .pic svg{width:58px;height:70px;}',
    '.sw-pbtn{flex:1;min-height:56px;border-radius:8px;border:1px solid rgba(232,220,192,.35);background:linear-gradient(180deg,#3a3240,#201c24);color:#f4e9cf;font:700 1.15rem system-ui,sans-serif;letter-spacing:.06em;cursor:pointer;touch-action:manipulation;display:flex;flex-direction:column;align-items:center;justify-content:center;gap:1px;}',
    '.sw-pbtn small{font-weight:400;font-size:.68rem;color:#bfb39a;letter-spacing:.02em;}',
    '.sw-pbtn:hover,.sw-pbtn:focus-visible{border-color:#c9a24a;outline:none;}',
    '.sw-pbtn:active{transform:translateY(1px);}',
    '.sw-pbtn.go{background:linear-gradient(180deg,#8a3a18,#4e1c0c);border-color:rgba(255,160,110,.85);font-size:1.3rem;}',
    '.sw-pbtn.gold{background:linear-gradient(180deg,#8a6a20,#4a360c);border-color:#e8c36a;}',
    '.sw-pbtn.wrong{animation:swShake .35s;}',
    '@keyframes swShake{20%{transform:translateX(-6px)}40%{transform:translateX(6px)}60%{transform:translateX(-4px)}80%{transform:translateX(3px)}}',
    '.sw-ptime{height:6px;border-radius:3px;background:rgba(0,0,0,.6);overflow:hidden;}',
    '.sw-ptime i{display:block;height:100%;width:100%;background:linear-gradient(90deg,#e05a4a,#e8c36a);}',
    '.sw-ptime.inf i{background:rgba(232,220,192,.25);}',
    /* controls */
    '.sw-ctl{display:flex;gap:12px;align-items:center;}',
    '.sw-cmds{flex:1;display:grid;grid-template-columns:repeat(4,1fr);gap:8px;min-width:0;}',
    '.sw-cmd{position:relative;overflow:hidden;min-height:54px;border-radius:8px;border:1px solid rgba(232,220,192,.28);background:linear-gradient(180deg,#332c38,#1c1820);color:#efe4c8;cursor:pointer;font:600 .86rem system-ui,sans-serif;padding:4px 6px 4px 30px;text-align:left;touch-action:manipulation;line-height:1.15;}',
    '.sw-cmd .k{position:absolute;left:7px;top:50%;margin-top:-10px;width:18px;height:20px;border-radius:3px;border:1px solid rgba(232,220,192,.35);font-size:.72rem;display:flex;align-items:center;justify-content:center;color:#c9a24a;}',
    '.sw-cmd small{display:block;font-weight:400;font-size:.66rem;color:#a89c84;margin-top:1px;}',
    '.sw-cmd .cd{position:absolute;left:0;right:0;bottom:0;height:0;background:rgba(0,0,0,.6);pointer-events:none;}',
    '.sw-cmd .ct{position:absolute;right:6px;top:4px;font-size:.7rem;color:#e8dcc0;font-variant-numeric:tabular-nums;}',
    '.sw-cmd:hover,.sw-cmd:focus-visible{border-color:#c9a24a;outline:none;}',
    '.sw-cmd.cool{color:#8f846f;}',
    '.sw-cmd.active{border-color:#e8c36a;box-shadow:0 0 12px rgba(232,195,106,.55) inset;}',
    '.sw-cmd.hint{border-color:#ffbf6a;animation:swHint .8s ease-in-out infinite alternate;}',
    '@keyframes swHint{from{box-shadow:0 0 0 rgba(255,191,106,0)}to{box-shadow:0 0 16px rgba(255,191,106,.85)}}',
    '.sw-cmd.used{opacity:.45;}',
    '.sw-cmd.deny{animation:swShake .35s;}',
    '.sw-cmd.eydis{background:linear-gradient(180deg,#4a2a22,#241410);border-color:rgba(232,120,74,.6);}',
    '.sw-cmd[hidden]{display:none;}',
    '.sw-heave{position:relative;flex:none;width:150px;height:96px;border-radius:14px;border:2px solid rgba(224,112,42,.9);background:radial-gradient(ellipse at 50% 40%,#9a4420,#4e1c0c 75%);color:#fff3dc;cursor:pointer;font:800 1.5rem "Palatino Linotype",Palatino,Georgia,serif;letter-spacing:.12em;touch-action:manipulation;overflow:visible;}',
    '.sw-heave small{display:block;font:400 .66rem system-ui,sans-serif;letter-spacing:.04em;color:#f0d0b0;}',
    '.sw-heave .ring,.sw-heave .tgt{position:absolute;left:50%;top:50%;width:70px;height:70px;margin:-35px 0 0 -35px;border-radius:50%;pointer-events:none;}',
    '.sw-heave .tgt{border:2px solid rgba(232,195,106,.45);}',
    '.sw-heave .ring{border:3px solid #f4d58a;opacity:.85;}',
    '.sw-heave .lbl{position:relative;}',
    '.sw-heave.beat{box-shadow:0 0 24px rgba(244,213,138,.8);}',
    '.sw-heave.locked{filter:grayscale(.7) brightness(.7);}',
    '.sw-heave.tog{border-color:#f4d58a;}',
    '.sw-heave:active{transform:translateY(2px);}',
    '.sw-heave:focus-visible{outline:2px solid #c9a24a;outline-offset:2px;}',
    /* modal + cards */
    '.sw-modal{position:absolute;inset:0;z-index:10;display:flex;align-items:center;justify-content:center;padding:16px;background:rgba(6,5,8,.74);}',
    '.sw-modal[hidden]{display:none;}',
    '.sw-modal.black{background:#000;}',
    '.sw-card{width:min(620px,100%);max-height:100%;overflow-y:auto;padding:20px 22px;border-radius:8px;border:1px solid rgba(201,162,74,.5);background:linear-gradient(180deg,#241e28,#141116);box-shadow:0 20px 60px rgba(0,0,0,.7);}',
    '.sw-card .k{font-family:system-ui,sans-serif;font-size:.7rem;letter-spacing:.16em;text-transform:uppercase;color:#e0702a;}',
    '.sw-card h2{font:normal 1.6rem "Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;color:#f4e9cf;margin:.2rem 0 .6rem;}',
    '.sw-card h2 .runes{color:#c9a24a;font-size:1rem;letter-spacing:.3em;margin-left:8px;}',
    '.sw-card p{line-height:1.5;margin:.5rem 0;color:#e2d6b8;}',
    '.sw-card .obj{border-left:3px solid #c9a24a;padding:6px 10px;background:rgba(201,162,74,.1);}',
    '.sw-card .sm{font-family:system-ui,sans-serif;font-size:.85rem;color:#cfc3a6;}',
    '.sw-card ul{padding-left:0;list-style:none;margin:.4rem 0;}',
    '.sw-card li{display:flex;gap:10px;align-items:flex-start;margin:.5rem 0;line-height:1.4;color:#e2d6b8;font-size:.93rem;}',
    '.sw-card li svg{flex:none;width:38px;height:38px;border-radius:4px;}',
    '.sw-card .keys{font-family:system-ui,sans-serif;font-size:.8rem;color:#bfb39a;line-height:1.7;}',
    '.sw-card kbd{font-family:system-ui,sans-serif;font-size:.75rem;padding:1px 5px;border-radius:3px;border:1px solid rgba(232,220,192,.35);background:#1c1820;}',
    '.sw-card .stats{display:flex;gap:16px;flex-wrap:wrap;font-family:system-ui,sans-serif;font-size:.8rem;color:#cfc3a6;margin:.7rem 0;}',
    '.sw-card .stats b{color:#f4e9cf;font-size:1.05rem;display:block;}',
    '.sw-btns{display:flex;gap:10px;flex-wrap:wrap;justify-content:flex-end;margin-top:14px;}',
    '.sw-btn{min-height:44px;padding:.45em 1.2em;border-radius:4px;border:1px solid rgba(201,162,74,.45);background:linear-gradient(180deg,rgba(52,46,58,.95),rgba(30,26,34,.96));color:#e8dcc0;font:1rem "Palatino Linotype",Palatino,Georgia,serif;cursor:pointer;}',
    '.sw-btn:hover,.sw-btn:focus-visible{border-color:#c9a24a;outline:none;}',
    '.sw-btn.primary{border-color:rgba(224,112,42,.85);background:linear-gradient(180deg,rgba(122,52,22,.95),rgba(70,26,14,.96));}',
    '.sw-down{width:min(620px,100%);text-align:center;}',
    '.sw-down h2{font:normal 2.3rem "Palatino Linotype",Palatino,"Book Antiqua",Georgia,serif;color:#e8dcc0;margin:0 0 .8rem;opacity:0;transition:opacity 1.6s;}',
    '.sw-down p{font-style:italic;color:#bfb39a;line-height:1.6;opacity:0;transition:opacity 1.6s;margin:.4rem auto;max-width:520px;}',
    '.sw-down .held{font-style:normal;font-family:system-ui,sans-serif;font-size:.9rem;color:#e8dcc0;}',
    '.sw-down .held b{color:#ff9c84;font-size:1.1rem;}',
    '.sw-down .stats{display:flex;gap:16px;flex-wrap:wrap;justify-content:center;font-family:system-ui,sans-serif;font-size:.8rem;color:#a89c84;margin:1rem 0;opacity:0;transition:opacity 1.2s;}',
    '.sw-down .stats b{color:#e8dcc0;font-size:1.05rem;display:block;}',
    '.sw-down .sw-btns{justify-content:center;opacity:0;transition:opacity 1s;}',
    '.sw-down .on{opacity:1 !important;}',
    '.sw-skip{position:absolute;right:12px;bottom:12px;z-index:6;}',
    /* responsive */
    '.sw-root.sw-narrow .sw-meters{grid-template-columns:1fr 1fr;grid-template-areas:"our foe" "push push";gap:4px 12px;}',
    '.sw-root.sw-narrow .sw-side.our{grid-area:our;}',
    '.sw-root.sw-narrow .sw-side.foe{grid-area:foe;}',
    '.sw-root.sw-narrow .sw-push{grid-area:push;}',
    '.sw-root.sw-narrow .sw-row .l{width:44px;font-size:.6rem;}',
    '.sw-root.sw-narrow .sw-pcap{display:none;}',
    '.sw-root.sw-narrow .sw-pbar{height:16px;}',
    '.sw-root.sw-narrow .sw-title{font-size:1rem;}',
    '.sw-root.sw-narrow .sw-ctl{align-items:stretch;}',
    '.sw-root.sw-narrow .sw-cmds{grid-template-columns:1fr 1fr;gap:6px;}',
    '.sw-root.sw-narrow .sw-cmd{min-height:46px;font-size:.8rem;}',
    '.sw-root.sw-narrow .sw-heave{width:128px;height:auto;min-height:100px;}',
    '.sw-msgrow{display:none;position:relative;flex:none;height:104px;}',
    '.sw-root.sw-narrow .sw-msgrow{display:block;}',
    '.sw-root.sw-narrow .sw-msg{position:absolute;inset:0;max-width:none;overflow:hidden;font-size:.86rem;}',
    '.sw-root.sw-narrow.sw-short .sw-msgrow{height:86px;}',
    '.sw-root.sw-narrow.sw-short .sw-msg{font-size:.8rem;padding:6px 8px;}',
    '.sw-root.sw-narrow .sw-obj{top:6px;right:6px;left:6px;max-width:none;font-size:.8rem;}',
    '.sw-root.sw-narrow .sw-prompt{bottom:6px;padding:6px 8px 8px;gap:5px;}',
    '.sw-root.sw-narrow .sw-prompt .ttl{font-size:1rem;}',
    '.sw-root.sw-narrow .sw-pbtn{min-height:50px;font-size:1.05rem;}',
    '.sw-root.sw-narrow .sw-callout{font-size:1.05rem;top:40%;}',
    '.sw-root.sw-narrow .sw-callout.big{font-size:1.45rem;}',
    '.sw-root.sw-narrow .sw-prompt .pic{width:50px;}',
    '.sw-root.sw-narrow .sw-prompt .pic svg{width:46px;height:58px;}',
    '.sw-root.sw-short .sw-cmd small{display:none;}',
    '.sw-root.sw-short .sw-heave{height:78px;}',
    '.sw-root.sw-rm .sw-callout.on,.sw-root.sw-rm .sw-msg.pulse,.sw-root.sw-rm .sw-obj.pulse,.sw-root.sw-rm .sw-prompt.on{animation:none;}',
    '.sw-root.sw-rm .sw-cmd.hint{animation:none;box-shadow:0 0 12px rgba(255,191,106,.85);}',
    '.sw-root.sw-rm .sw-bar.low i{animation:none;}'
  ].join('\n');

  function injectCss() {
    if (document.getElementById('shieldwall-style')) return;
    var st = document.createElement('style');
    st.id = 'shieldwall-style';
    st.textContent = SW_CSS;
    (document.head || document.documentElement).appendChild(st);
  }
  function h(tag, cls, html) {
    var e = document.createElement(tag);
    if (cls) e.className = cls;
    if (html !== undefined) e.innerHTML = html;
    return e;
  }
  function pick(a) { return a[Math.floor(Math.random() * a.length)]; }
  function lerp(a, b, t) { return a + (b - a) * t; }
  function ease(t) { return t < 0.5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2; }

  /* ---------------------------------------------------------------- palettes */
  var PAL = {
    fyrd: {   // Mercian farmers: bare wood, lime-wash, whatever paint was in the barn
      shields: [['#8a6a48', '#5a4026', 'plain'], ['#a33a2a', '#e0c890', 'cross'], ['#d8cba0', '#7a3a22', 'halves'], ['#5a6e3a', '#d8cba0', 'ring'],
        ['#7a5a38', '#b8862e', 'stripe'], ['#3d4d6a', '#d8cba0', 'quarter'], ['#b8862e', '#5a2a1a', 'rays'], ['#6b3a2a', '#d8b070', 'chevron']],
      tunic: ['#6e5a3c', '#5a4a3a', '#7a6a4a', '#4e5a44', '#8a7458', '#5c4c3e', '#6a4e36', '#4a4436'],
      helm: [0, 0, 1, 0, 2, 0, 1, 0]     // 0 cap / bare, 1 iron cap, 2 straw hat
    },
    saxon: {  // the Mercian fyrd and its thegns at Ashby: better kit, Christian marks
      shields: [['#b02a22', '#e8dcc0', 'cross'], ['#e8dcc0', '#2f4f7a', 'quarter'], ['#2f4f7a', '#c9a24a', 'ring'], ['#c9a24a', '#7a1d1d', 'cross'],
        ['#7a1d1d', '#e0d6b8', 'halves'], ['#e0d6b8', '#b02a22', 'chevron'], ['#2a5a3a', '#e8dcc0', 'rays'], ['#9a6a2a', '#2a1a10', 'stripe']],
      tunic: ['#7a6a52', '#4a5a6a', '#6a4a3a', '#5a5a44', '#8a7a5a', '#3e4a58', '#6e5440', '#5a4a3c'],
      helm: [1, 1, 0, 1, 3, 1, 0, 1]     // 3 = thegn's helm with cheek-guards
    },
    hrolf: { // Hrolf's crew, seen from the front when they turn and walk away
      shields: [['#141214', '#5a1a14', 'ring'], ['#141214', '#2a2426', 'plain'], ['#1a1618', '#d0503c', 'ring'], ['#141214', '#3a3236', 'halves'],
        ['#141214', '#5a1a14', 'ring'], ['#1a1618', '#2a2426', 'plain'], ['#141214', '#d0503c', 'ring'], ['#141214', '#3a3236', 'halves']],
      tunic: ['#1f1c1e', '#2a2426', '#1a1618', '#262022', '#1f1c1e', '#2a2426', '#1a1618', '#262022'],
      helm: [1, 1, 0, 1, 1, 0, 1, 1]
    },
    dane: {
      rims: ['#9b1c1c', '#c9a24a', '#2a4a6a', '#e8dcc0', '#1c4a2a', '#b04a1a', '#4a4a4a', '#7a1d4a'],
      tunic: ['#4a5a3a', '#6a3a2a', '#3a4a5a', '#5a4a32', '#704a28', '#40384a', '#5c5a48', '#3a2a22'],
      hair: ['#3a2a1a', '#8a6a3a', '#5a3a20', '#c8a060', '#2a1e16', '#a07040', '#6a4a2a', '#d0b070'],
      helm: [1, 0, 1, 1, 0, 1, 1, 0]
    }
  };
  var SKIN = ['#e0b08a', '#d8a07a', '#c89070', '#e8c09a', '#d0987a'];
  var BEARD = ['#5a3a20', '#8a6a3a', '#3a2a1a', '#a07040', '#c8b090', '#6a4a2a'];

  function roundRect(ctx, x, y, w, hh, r) {
    ctx.beginPath();
    ctx.moveTo(x + r, y); ctx.lineTo(x + w - r, y); ctx.quadraticCurveTo(x + w, y, x + w, y + r);
    ctx.lineTo(x + w, y + hh - r); ctx.quadraticCurveTo(x + w, y + hh, x + w - r, y + hh);
    ctx.lineTo(x + r, y + hh); ctx.quadraticCurveTo(x, y + hh, x, y + hh - r);
    ctx.lineTo(x, y + r); ctx.quadraticCurveTo(x, y, x + r, y); ctx.closePath();
  }

  /* A painted round shield seen from the front, centre (0,0), radius r, in local units. */
  function shieldFront(ctx, r, sh, dmg) {
    var base = sh[0], acc = sh[1], pat = sh[2];
    ctx.save();
    ctx.beginPath(); ctx.arc(0, 0, r, 0, Math.PI * 2); ctx.fillStyle = base; ctx.fill();
    ctx.clip();
    ctx.fillStyle = acc;
    if (pat === 'cross') { ctx.fillRect(-r * 0.16, -r, r * 0.32, r * 2); ctx.fillRect(-r, -r * 0.16, r * 2, r * 0.32); }
    else if (pat === 'quarter') { ctx.fillRect(0, -r, r, r); ctx.fillRect(-r, 0, r, r); }
    else if (pat === 'halves') { ctx.fillRect(0, -r, r, r * 2); }
    else if (pat === 'ring') { ctx.lineWidth = r * 0.22; ctx.strokeStyle = acc; ctx.beginPath(); ctx.arc(0, 0, r * 0.62, 0, Math.PI * 2); ctx.stroke(); }
    else if (pat === 'stripe') { ctx.fillRect(-r, -r * 0.5, r * 2, r * 0.3); ctx.fillRect(-r, r * 0.2, r * 2, r * 0.3); }
    else if (pat === 'rays') { for (var i = 0; i < 8; i++) { ctx.save(); ctx.rotate(i * Math.PI / 4); ctx.beginPath(); ctx.moveTo(0, 0); ctx.lineTo(r * 0.2, -r); ctx.lineTo(-r * 0.2, -r); ctx.closePath(); ctx.fill(); ctx.restore(); } }
    else if (pat === 'chevron') { ctx.beginPath(); ctx.moveTo(-r, -r * 0.1); ctx.lineTo(0, -r * 0.6); ctx.lineTo(r, -r * 0.1); ctx.lineTo(r, r * 0.25); ctx.lineTo(0, -r * 0.25); ctx.lineTo(-r, r * 0.25); ctx.closePath(); ctx.fill(); }
    else { // bare planks
      ctx.strokeStyle = 'rgba(0,0,0,.25)'; ctx.lineWidth = 1.5;
      for (var p = -r; p < r; p += r / 3.2) { ctx.beginPath(); ctx.moveTo(p, -r); ctx.lineTo(p, r); ctx.stroke(); }
    }
    // shading
    var g = ctx.createRadialGradient(-r * 0.35, -r * 0.4, r * 0.1, 0, 0, r * 1.05);
    g.addColorStop(0, 'rgba(255,240,210,.18)'); g.addColorStop(0.7, 'rgba(0,0,0,0)'); g.addColorStop(1, 'rgba(0,0,0,.35)');
    ctx.fillStyle = g; ctx.fillRect(-r, -r, r * 2, r * 2);
    if (dmg) { // hacked rim
      ctx.fillStyle = 'rgba(30,20,10,.9)';
      ctx.beginPath(); ctx.moveTo(r * 0.55, -r * 0.85); ctx.lineTo(r * 0.75, -r * 0.45); ctx.lineTo(r, -r * 0.5); ctx.lineTo(r, -r); ctx.closePath(); ctx.fill();
    }
    ctx.restore();
    // rim + boss
    ctx.lineWidth = r * 0.08; ctx.strokeStyle = '#3a2c20';
    ctx.beginPath(); ctx.arc(0, 0, r - r * 0.04, 0, Math.PI * 2); ctx.stroke();
    var bg = ctx.createRadialGradient(-r * 0.06, -r * 0.08, 1, 0, 0, r * 0.2);
    bg.addColorStop(0, '#e8e4dc'); bg.addColorStop(0.5, '#8a8c90'); bg.addColorStop(1, '#3a3c40');
    ctx.fillStyle = bg; ctx.beginPath(); ctx.arc(0, 0, r * 0.18, 0, Math.PI * 2); ctx.fill();
  }

  /* A man in the enemy wall, facing us. Origin = feet, 100 units = one place in the wall. */
  function drawFoeMan(ctx, o) {
    var P = PAL[o.pal] || PAL.saxon;
    var d = o.d % 8;
    ctx.save();
    ctx.translate(o.x, o.y);
    ctx.scale(o.s, o.s);
    if (o.fall > 0) {
      ctx.translate(0, o.fall * 30);
      ctx.rotate((o.dir || 1) * ease(Math.min(1, o.fall)) * 1.3);
      ctx.globalAlpha *= 1 - Math.max(0, o.fall - 1);
    }
    if (o.lean) ctx.rotate(o.lean);
    var gy = o.guard === 'high' ? -42 * (o.gt || 1) : o.guard === 'low' ? 34 * (o.gt || 1) : 0;
    var skin = SKIN[(d + 2) % SKIN.length];
    // legs
    ctx.fillStyle = '#3a3026';
    ctx.fillRect(-20, -62, 15, 60); ctx.fillRect(5, -62, 15, 60);
    ctx.strokeStyle = 'rgba(200,180,140,.35)'; ctx.lineWidth = 2;
    for (var w = -52; w < -8; w += 9) { ctx.beginPath(); ctx.moveTo(-20, w); ctx.lineTo(-5, w + 6); ctx.moveTo(5, w); ctx.lineTo(20, w + 6); ctx.stroke(); }
    ctx.fillStyle = '#21180f'; ctx.fillRect(-23, -6, 20, 7); ctx.fillRect(3, -6, 20, 7);
    // tunic + arms
    ctx.fillStyle = P.tunic[d];
    ctx.beginPath(); ctx.moveTo(-28, -128); ctx.lineTo(28, -128); ctx.lineTo(34, -58); ctx.lineTo(-34, -58); ctx.closePath(); ctx.fill();
    ctx.fillStyle = 'rgba(0,0,0,.25)'; ctx.fillRect(-30, -82, 60, 6);
    // spear arm raised (their right = our left)
    ctx.strokeStyle = P.tunic[d]; ctx.lineWidth = 13; ctx.lineCap = 'round';
    ctx.beginPath(); ctx.moveTo(-24, -122); ctx.lineTo(-38, -150); ctx.stroke();
    // head
    ctx.fillStyle = skin;
    ctx.beginPath(); ctx.arc(0, -150, 17, 0, Math.PI * 2); ctx.fill();
    ctx.fillStyle = BEARD[d % BEARD.length];
    ctx.beginPath(); ctx.moveTo(-15, -148); ctx.quadraticCurveTo(0, -112, 15, -148); ctx.lineTo(10, -142); ctx.quadraticCurveTo(0, -136, -10, -142); ctx.closePath(); ctx.fill();
    ctx.fillStyle = '#1a1410';
    ctx.fillRect(-8, -154, 5, 3); ctx.fillRect(3, -154, 5, 3);
    var hm = P.helm ? P.helm[d] : 0;
    if (hm === 1 || hm === 3) {
      var hg = ctx.createLinearGradient(-18, -175, 18, -150);
      hg.addColorStop(0, '#c8ccd2'); hg.addColorStop(1, '#5a5e66');
      ctx.fillStyle = hg;
      ctx.beginPath(); ctx.moveTo(-19, -152); ctx.quadraticCurveTo(-18, -178, 0, -182); ctx.quadraticCurveTo(18, -178, 19, -152); ctx.closePath(); ctx.fill();
      ctx.fillRect(-2.5, -156, 5, 16); // nasal
      if (hm === 3) { ctx.fillRect(-19, -154, 6, 18); ctx.fillRect(13, -154, 6, 18); ctx.fillStyle = '#c9a24a'; ctx.fillRect(-19, -158, 38, 3); }
    } else if (hm === 2) {
      ctx.fillStyle = '#c8a860';
      ctx.beginPath(); ctx.ellipse(0, -160, 28, 7, 0, 0, Math.PI * 2); ctx.fill();
      ctx.beginPath(); ctx.ellipse(0, -168, 14, 11, 0, Math.PI, 0); ctx.fill();
    } else {
      ctx.fillStyle = BEARD[(d + 3) % BEARD.length];
      ctx.beginPath(); ctx.arc(0, -156, 17, Math.PI, 0); ctx.fill();
      if (o.pal !== 'hrolf') { ctx.fillStyle = '#5a4a3a'; ctx.beginPath(); ctx.arc(0, -158, 16, Math.PI * 1.05, -0.05); ctx.fill(); }
    }
    // spear over the shield, pointing at us
    var thr = o.thrust || 0;
    ctx.strokeStyle = '#6a4e30'; ctx.lineWidth = 5;
    ctx.beginPath(); ctx.moveTo(-46, -190); ctx.lineTo(-30 + thr * 8, -110 + thr * 50); ctx.stroke();
    ctx.fillStyle = '#c8ccd2';
    ctx.beginPath(); ctx.moveTo(-34 + thr * 8, -118 + thr * 50); ctx.lineTo(-24 + thr * 8, -116 + thr * 50); ctx.lineTo(-27 + thr * 9, -94 + thr * 52); ctx.closePath(); ctx.fill();
    // shield
    ctx.save();
    ctx.translate(4, -96 + gy);
    shieldFront(ctx, 52, P.shields[d], o.dmg);
    ctx.restore();
    if (o.hl) {
      ctx.strokeStyle = o.hl; ctx.lineWidth = 5;
      ctx.beginPath(); ctx.arc(4, -96 + gy, 57, 0, Math.PI * 2); ctx.stroke();
    }
    ctx.restore();
  }

  /* One of ours, seen from behind. Origin = shoulder line, centre of the back. */
  function drawOurMan(ctx, o) {
    var P = PAL.dane;
    var d = o.d % 8;
    ctx.save();
    ctx.translate(o.x, o.y);
    ctx.scale(o.s, o.s);
    if (o.fall > 0) {
      var f = Math.min(1, o.fall);
      ctx.translate((o.dir || 1) * f * 26, f * 70);
      ctx.rotate((o.dir || 1) * ease(f) * 0.9);
      ctx.globalAlpha *= 1 - Math.max(0, o.fall - 1);
    }
    if (o.bob) ctx.translate(0, o.bob);
    var kind = o.kind;
    var tunic = kind === 'hrolf' ? '#1f1c1e' : kind === 'eydis' ? '#5a2a22' : kind === 'player' ? '#3e4a3a' : P.tunic[d];
    var rim = kind === 'hrolf' ? '#0e0d0e' : kind === 'eydis' ? '#e8784a' : kind === 'player' ? '#c9a24a' : P.rims[d];
    var lockUp = o.lock ? -14 : 0;
    // shield (its back, held out in front of him: the wall)
    var sr = o.lock ? 58 : 54;
    ctx.save();
    ctx.translate(-20, 40 + lockUp);
    ctx.fillStyle = '#4e3a28';
    ctx.beginPath(); ctx.arc(0, 0, sr, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = 'rgba(0,0,0,.3)'; ctx.lineWidth = 2;
    for (var p = -sr + 14; p < sr; p += 16) { var hh = Math.sqrt(Math.max(0, sr * sr - p * p)); ctx.beginPath(); ctx.moveTo(p, -hh); ctx.lineTo(p, hh); ctx.stroke(); }
    ctx.lineWidth = 9; ctx.strokeStyle = rim;
    ctx.beginPath(); ctx.arc(0, 0, sr - 4, 0, Math.PI * 2); ctx.stroke();
    if (o.lock) { ctx.lineWidth = 3; ctx.strokeStyle = 'rgba(255,240,200,.55)'; ctx.beginPath(); ctx.arc(0, 0, sr - 1, Math.PI * 1.1, Math.PI * 1.9); ctx.stroke(); }
    ctx.restore();
    // body
    var tg = ctx.createLinearGradient(0, -10, 0, 150);
    tg.addColorStop(0, tunic); tg.addColorStop(1, '#141014');
    ctx.fillStyle = tg;
    ctx.beginPath(); ctx.moveTo(-36, 4); ctx.quadraticCurveTo(0, -10, 36, 4); ctx.lineTo(42, 160); ctx.lineTo(-42, 160); ctx.closePath(); ctx.fill();
    ctx.strokeStyle = 'rgba(0,0,0,.28)'; ctx.lineWidth = 2;
    ctx.beginPath(); ctx.moveTo(-12, 20); ctx.lineTo(-16, 150); ctx.moveTo(14, 22); ctx.lineTo(18, 150); ctx.stroke();
    if (kind !== 'hrolf' && d % 3 === 0) { // mail shirt
      ctx.fillStyle = 'rgba(160,165,170,.35)';
      ctx.beginPath(); ctx.moveTo(-36, 6); ctx.quadraticCurveTo(0, -8, 36, 6); ctx.lineTo(38, 70); ctx.lineTo(-38, 70); ctx.closePath(); ctx.fill();
    }
    ctx.fillStyle = '#2a1e14'; ctx.fillRect(-40, 88, 80, 9);   // belt
    ctx.fillStyle = '#b89a5a'; ctx.fillRect(-4, 88, 8, 9);
    if (kind === 'hrolf') { // Hrolf's crew: black cloaks, a red raven-claw sewn on the back
      ctx.strokeStyle = '#d0503c'; ctx.lineWidth = 3;
      ctx.beginPath(); ctx.moveTo(0, 30); ctx.lineTo(0, 62); ctx.moveTo(0, 62); ctx.lineTo(-10, 76); ctx.moveTo(0, 62); ctx.lineTo(10, 76); ctx.moveTo(0, 62); ctx.lineTo(0, 78); ctx.stroke();
    }
    // spear arm and spear, raised over the wall
    var th = o.thrust ? o.thrust.k : 0;
    var hi = o.thrust && o.thrust.where === 'low' ? 1 : -1;
    ctx.strokeStyle = tunic; ctx.lineWidth = 16; ctx.lineCap = 'round';
    ctx.beginPath(); ctx.moveTo(30, 8); ctx.lineTo(40 - th * 6, -24 - th * 24); ctx.stroke();
    ctx.strokeStyle = '#6a4e30'; ctx.lineWidth = 6;
    var sx0 = 44, sy0 = 50, sx1 = 64 - th * 30, sy1 = -170 - th * (hi < 0 ? 90 : 40);
    ctx.beginPath(); ctx.moveTo(sx0 - th * 10, sy0 - th * 60); ctx.lineTo(sx1, sy1); ctx.stroke();
    ctx.fillStyle = '#d0d4da';
    var ang = Math.atan2(sy1 - sy0, sx1 - sx0);
    ctx.save(); ctx.translate(sx1, sy1); ctx.rotate(ang);
    ctx.beginPath(); ctx.moveTo(0, -5); ctx.lineTo(24, 0); ctx.lineTo(0, 5); ctx.closePath(); ctx.fill();
    ctx.restore();
    // head from behind
    ctx.fillStyle = '#b08a6a'; ctx.fillRect(-9, -18, 18, 16);
    var hair = kind === 'eydis' ? '#d0743a' : kind === 'hrolf' ? '#1a1414' : kind === 'player' ? '#4a3220' : P.hair[d];
    ctx.fillStyle = hair;
    ctx.beginPath(); ctx.arc(0, -36, 21, 0, Math.PI * 2); ctx.fill();
    if (kind === 'eydis') { // two red-gold braids down her back
      ctx.strokeStyle = '#d0743a'; ctx.lineWidth = 7;
      ctx.beginPath(); ctx.moveTo(-10, -26); ctx.quadraticCurveTo(-16, 10, -10, 44); ctx.moveTo(10, -26); ctx.quadraticCurveTo(16, 10, 10, 44); ctx.stroke();
      ctx.fillStyle = '#c9a24a'; ctx.fillRect(-14, 40, 8, 5); ctx.fillRect(6, 40, 8, 5);
    } else if (kind === 'player') { // braided sides, a plain iron cap
      ctx.strokeStyle = '#4a3220'; ctx.lineWidth = 5;
      ctx.beginPath(); ctx.moveTo(-17, -30); ctx.lineTo(-18, -6); ctx.moveTo(17, -30); ctx.lineTo(18, -6); ctx.stroke();
    }
    var helm = kind === 'eydis' ? 0 : kind === 'player' || kind === 'hrolf' ? 1 : P.helm[d];
    if (helm) {
      var hg = ctx.createLinearGradient(-20, -60, 20, -36);
      hg.addColorStop(0, kind === 'hrolf' ? '#4a4a50' : '#c8ccd2'); hg.addColorStop(1, kind === 'hrolf' ? '#16161a' : '#585c64');
      ctx.fillStyle = hg;
      ctx.beginPath(); ctx.moveTo(-22, -34); ctx.quadraticCurveTo(-21, -62, 0, -64); ctx.quadraticCurveTo(21, -62, 22, -34); ctx.closePath(); ctx.fill();
      ctx.fillStyle = 'rgba(0,0,0,.3)'; ctx.fillRect(-1.5, -63, 3, 29);
    }
    ctx.restore();
  }

  function guardSvg(guard) {
    // A small picture of the man in front: where his shield is.
    var sy = guard === 'high' ? 24 : 52;
    return '<svg viewBox="0 0 58 70" aria-hidden="true"><rect width="58" height="70" rx="4" fill="#2a2420"/>' +
      '<rect x="20" y="52" width="7" height="16" fill="#3a3026"/><rect x="31" y="52" width="7" height="16" fill="#3a3026"/>' +
      '<path d="M16 26h26l3 28H13z" fill="#6e5a3c"/><circle cx="29" cy="16" r="8" fill="#d8a07a"/>' +
      '<circle cx="29" cy="' + sy + '" r="15" fill="#b02a22" stroke="#3a2c20" stroke-width="2"/><circle cx="29" cy="' + sy + '" r="3.5" fill="#9a9ca2"/>' +
      '<text x="29" y="' + (guard === 'high' ? 66 : 10) + '" text-anchor="middle" font-size="8" font-family="system-ui" font-weight="700" fill="#f4d58a">OPEN</text></svg>';
  }

  function helpIcon(kind) {
    var s = '<svg viewBox="0 0 38 38" aria-hidden="true"><rect width="38" height="38" fill="#2a2420"/>';
    if (kind === 'ring') s += '<circle cx="19" cy="19" r="15" fill="none" stroke="#f4d58a" stroke-width="2.5"/><circle cx="19" cy="19" r="8" fill="none" stroke="rgba(232,195,106,.6)" stroke-width="2"/><circle cx="19" cy="19" r="3" fill="#e0702a"/>';
    else if (kind === 'stab') s += '<circle cx="19" cy="14" r="9" fill="#b02a22" stroke="#3a2c20" stroke-width="1.5"/><path d="M6 32 L27 27" stroke="#d0d4da" stroke-width="2.4"/><path d="M27 27l6-3-3 6z" fill="#d0d4da"/><text x="19" y="17" text-anchor="middle" font-size="7" fill="#fff" font-family="system-ui">HI</text>';
    else if (kind === 'gap') s += '<circle cx="8" cy="20" r="7" fill="#4e3a28" stroke="#c9a24a" stroke-width="2"/><circle cx="30" cy="20" r="7" fill="#4e3a28" stroke="#c9a24a" stroke-width="2"/><rect x="15" y="10" width="8" height="20" fill="none" stroke="#e05a4a" stroke-width="2" stroke-dasharray="3 2"/>';
    else if (kind === 'lock') s += '<circle cx="11" cy="19" r="9" fill="#4e3a28" stroke="#9b1c1c" stroke-width="2.5"/><circle cx="20" cy="19" r="9" fill="#4e3a28" stroke="#2a4a6a" stroke-width="2.5"/><circle cx="29" cy="19" r="9" fill="#4e3a28" stroke="#c9a24a" stroke-width="2.5"/>';
    else if (kind === 'cmd') s += '<path d="M8 26l12-12 4 4-12 12z" fill="#c9a24a"/><path d="M22 8c6 0 10 4 10 10" fill="none" stroke="#e8dcc0" stroke-width="2"/><path d="M22 13c3 0 5 2 5 5" fill="none" stroke="#e8dcc0" stroke-width="2"/>';
    else if (kind === 'meters') s += '<rect x="5" y="9" width="28" height="5" fill="#c9a24a"/><rect x="5" y="17" width="20" height="5" fill="#7fa7c9"/><rect x="5" y="25" width="28" height="6" fill="#222"/><rect x="19" y="25" width="10" height="6" fill="#e8c36a"/>';
    return s + '</svg>';
  }

  var END_TEXT = {
    win: { title: 'The Wall Breaks', text: 'It happens all at once, the way river ice breaks: one man in their wall looks over his shoulder, and then the whole wall is looking. Then running. You are still standing in the front rank, and your feet never moved.' },
    lose: { title: 'Down in the Water', text: 'Your shield is hooked down and the world tips over into cold water. The wall bends around the place where you stood. It does not break, but it was not you who held it.' }
  };

  /* ---------------------------------------------------------------- the view */
  function View(cfg, done) {
    this.cfg = cfg;
    this.done = done;
    this.M = MISSIONS[cfg.mission];
    this.timers = [];
    this.fx = [];
    this.shouts = [];
    this.runners = [];
    this.closed = false;
    this.modal = null;
    this.coachQ = null;
    this.tries = 1;
    this.shake = 0;
    this.cam = { x: 0, zoom: 1, target: 'centre' };
    this.pushV = 0;
    this.thrust = null;
    this.beatGlow = 0;
    this.hrolfBack = 0; this.hrolfTarget = 0;
    this.flood = false; this.crashed = false;
    this.struck = null;
    this.started = false;
    injectCss();
    this.newBattle();
    this.open();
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
    }, ShieldWall.fast ? Math.min(ms, 30) : ms);
    this.timers.push(id);
    return id;
  };

  View.prototype.newBattle = function () {
    this.B = createBattle(this.cfg);
    var B = this.B;
    this.anim = { our: [], foe: [] };
    for (var i = 0; i < B.M.slots; i++) { this.anim.our.push({ fall: 0, dir: 1, refill: 1, dead: false }); this.anim.foe.push({ fall: 0, dir: 1, refill: 1 }); }
    this.cam.x = B.playerSlot; this.cam.target = 'centre';
    this.playerX = B.playerSlot;
    this.pushV = 0;
    this.fx = []; this.shouts = []; this.runners = []; this.flank = [];
    this.hrolfBack = 0; this.hrolfTarget = 0; this.flood = false; this.crashed = false; this.struck = null;
    this.ending = false;
    this.lastCoachFb = -99;
    this.guardT = 0;
  };

  View.prototype.open = function () {
    var self = this;
    var ov;
    if (Game.UI && typeof Game.UI.openOverlay === 'function') ov = Game.UI.openOverlay('shieldwall-overlay');
    else {
      ov = h('div', 'overlay shieldwall-overlay');
      ov.style.cssText = 'position:fixed;inset:0;z-index:70;background:#070608;';
      (document.getElementById('game') || document.body).appendChild(ov);
    }
    this.ov = ov;
    var root = h('div', 'sw-root' + (reduceMotion() ? ' sw-rm' : ''));
    root.setAttribute('role', 'application');
    root.setAttribute('aria-label', 'Shield-wall battle: ' + interp(this.cfg.title || this.M.title));
    this.root = root;
    ov.appendChild(root);
    this.bgEl = h('div', 'sw-bg');
    root.appendChild(this.bgEl);
    root.appendChild(h('div', 'sw-shade'));
    try {
      if (Game.Art && typeof Game.Art.mount === 'function') this.art = Game.Art.mount(this.bgEl, { bg: this.cfg.bg || this.M.bg, fx: 'dust', camera: 'static' });
    } catch (e) { this.art = null; }

    var wrap = h('div', 'sw-wrap');
    root.appendChild(wrap);
    var top = h('div', 'sw-top');
    var titles = h('div', 'sw-titles');
    titles.appendChild(h('div', 'sw-kicker', esc(this.M.place)));
    titles.appendChild(h('div', 'sw-title', esc(interp(this.cfg.title || this.M.title))));
    top.appendChild(titles);
    this.timerEl = h('div', 'sw-timer', '0:00');
    this.timerEl.setAttribute('aria-label', 'Time');
    top.appendChild(this.timerEl);
    var help = h('button', 'sw-iconbtn', '?');
    help.type = 'button';
    help.title = 'How to fight in the wall (H)';
    help.setAttribute('aria-label', 'How to fight in the wall (H)');
    help.addEventListener('click', function () { if (!self.modal && !self.ending) self.showHelp(false); });
    top.appendChild(help);
    wrap.appendChild(top);

    // meters
    var met = h('div', 'sw-meters');
    var mk = function (side, name) {
      var el = h('div', 'sw-side ' + side);
      el.innerHTML = '<div class="hd"><b>' + esc(name) + '</b><span class="st"></span></div>' +
        '<div class="sw-row"><span class="l">Line</span><div class="sw-bar str"><i></i><span class="tag"></span></div></div>' +
        '<div class="sw-row"><span class="l">Morale</span><div class="sw-bar mor"><i></i><span class="tag"></span></div></div>';
      return el;
    };
    this.mOur = mk('our', 'Our wall');
    this.mFoe = mk('foe', this.cfg.mission === 'ashby_ridge' ? 'The fyrd' : 'Their wall');
    this.mPush = h('div', 'sw-push', '<div class="hd"><span>\u25C0 Giving ground</span><b>PUSH</b><span>Gaining \u25B6</span></div><div class="sw-pbar"><span class="mid"></span><i class="fill"></i><i class="mark"></i></div><div class="sw-pcap"></div>');
    met.appendChild(this.mOur); met.appendChild(this.mPush); met.appendChild(this.mFoe);
    this.bars = {
      ourStr: this.mOur.querySelector('.str'), ourMor: this.mOur.querySelector('.mor'),
      foeStr: this.mFoe.querySelector('.str'), foeMor: this.mFoe.querySelector('.mor'),
      pFill: this.mPush.querySelector('.fill'), pMark: this.mPush.querySelector('.mark'), pCap: this.mPush.querySelector('.sw-pcap')
    };
    wrap.appendChild(met);

    // stage
    var stage = h('div', 'sw-stage');
    this.stage = stage;
    this.canvas = document.createElement('canvas');
    this.canvas.setAttribute('aria-label', 'The battle. Tap or press Space to heave on the drum beat.');
    stage.appendChild(this.canvas);
    this.flashEl = h('div', 'sw-flash'); stage.appendChild(this.flashEl);
    this.calloutEl = h('div', 'sw-callout'); this.calloutEl.setAttribute('aria-live', 'assertive'); stage.appendChild(this.calloutEl);
    this.objEl = h('div', 'sw-obj'); this.objEl.setAttribute('aria-live', 'polite'); stage.appendChild(this.objEl);
    this.msgEl = h('div', 'sw-msg off', '<div class="pt"></div><div class="bd"><div class="nm"></div><div class="tx"></div><div class="more">\u25B8 Tap or press Space to go on</div></div>');
    this.msgEl.setAttribute('aria-live', 'polite');
    stage.appendChild(this.msgEl);
    this.promptEl = h('div', 'sw-prompt');
    this.promptEl.addEventListener('pointerdown', function (e) { e.stopPropagation(); });
    stage.appendChild(this.promptEl);
    this.msgRow = h('div', 'sw-msgrow');
    wrap.appendChild(this.msgRow);
    wrap.appendChild(stage);

    // controls
    var ctl = h('div', 'sw-ctl');
    var cmds = h('div', 'sw-cmds');
    this.cmdBtns = {};
    var descs = { lock: 'Take a great shove', hold: 'Morale cannot fall', together: '4 beats, double push', eydis: 'Once per battle' };
    ['lock', 'hold', 'together', 'eydis'].forEach(function (id) {
      var c = COMMANDS[id];
      var b = h('button', 'sw-cmd' + (id === 'eydis' ? ' eydis' : ''), '<span class="k">' + c.key + '</span>' + esc(c.label) + '<small>' + esc(descs[id]) + '</small><span class="cd"></span><span class="ct"></span>');
      b.type = 'button';
      b.title = c.label + ' (' + c.key + ')';
      b.addEventListener('click', function (e) { e.preventDefault(); e.stopPropagation(); self.input(id); });
      if (id === 'eydis' && !self.B.eydis) b.hidden = true;
      cmds.appendChild(b);
      self.cmdBtns[id] = b;
    });
    ctl.appendChild(cmds);
    this.heaveBtn = h('button', 'sw-heave', '<span class="tgt"></span><span class="ring"></span><span class="lbl">HEAVE<small>' + (isTouch() ? 'tap on the drum' : 'Space \u00B7 on the drum') + '</small></span>');
    this.heaveBtn.type = 'button';
    this.heaveBtn.setAttribute('aria-label', 'Heave (Space)');
    this.heaveRing = this.heaveBtn.querySelector('.ring');
    this.heaveBtn.addEventListener('pointerdown', function (e) { e.preventDefault(); self.input('heave'); });
    this.heaveBtn.addEventListener('click', function (e) { e.preventDefault(); if (e.detail === 0) self.input('heave'); });
    ctl.appendChild(this.heaveBtn);
    wrap.appendChild(ctl);

    this.modalEl = h('div', 'sw-modal');
    this.modalEl.hidden = true;
    root.appendChild(this.modalEl);

    // input
    this.onKey = function (e) { self.key(e); };
    window.addEventListener('keydown', this.onKey, true);
    this.onResize = function () { self.layout(); };
    window.addEventListener('resize', this.onResize);
    this.onVis = function () {
      if (document.hidden && !self.modal && !self.ending && self.started) self.showPause();
    };
    document.addEventListener('visibilitychange', this.onVis);
    this.canvas.addEventListener('pointerdown', function (e) { e.preventDefault(); self.onStageTap(e); });
    this.msgEl.addEventListener('pointerdown', function (e) { if (self.coachQ) { e.preventDefault(); e.stopPropagation(); self.advanceCoach(); } });
  };

  View.prototype.layout = function () {
    if (this.closed) return;
    var W = this.root.clientWidth || window.innerWidth;
    var H = this.root.clientHeight || window.innerHeight;
    var narrow = W < 700;
    this.root.classList.toggle('sw-narrow', narrow);
    this.root.classList.toggle('sw-short', H < 620 || (narrow && H < 740));
    var host = narrow ? this.msgRow : this.stage;
    if (this.msgEl.parentNode !== host) host.appendChild(this.msgEl);
    var r = this.stage.getBoundingClientRect();
    var cw = Math.max(200, Math.round(r.width)), ch = Math.max(160, Math.round(r.height));
    var dpr = Math.min(2, window.devicePixelRatio || 1);
    if (cw !== this.cw || ch !== this.ch || dpr !== this.dpr) {
      this.cw = cw; this.ch = ch; this.dpr = dpr;
      this.canvas.width = Math.round(cw * dpr);
      this.canvas.height = Math.round(ch * dpr);
      this.ctx = this.canvas.getContext('2d');
      this.backdrop = null;
    }
  };

  /* ---------------------------------------------------------------- flow */
  View.prototype.intro = function () {
    var self = this;
    var first = !flags().shieldwall_tutorial_seen;
    var go = function () {
      self.started = true;
      self.layout();
      if (self.cfg.mission === 'ashby_ridge') {
        self.setMsg('narr', '', '', ASHBY_LINES.start, 5200);
        if (self.B.eydis) self.later(function () { self.setMsg('say', 'eydis', '', ASHBY_LINES.eydisStart, 4200); }, 5400);
        self.setObjective('Heave on the drum. Answer every prompt. Hold the ford.');
        sfx('horn');
      } else {
        sfx('drum');
      }
    };
    if (ShieldWall.skipIntro) { flags().shieldwall_tutorial_seen = true; go(); return; }
    var chain = first ? this.showHelp(true) : Promise.resolve();
    chain.then(function () { return self.showBriefing(); }).then(go);
  };

  View.prototype.openModal = function (name, html, black) {
    this.modal = name;
    this.modalEl.innerHTML = html;
    this.modalEl.hidden = false;
    this.modalEl.classList.toggle('black', !!black);
    var b = this.modalEl.querySelector('[data-go]') || this.modalEl.querySelector('button');
    if (b) { try { b.focus({ preventScroll: true }); } catch (e) { /* ignore */ } }
  };
  View.prototype.closeModal = function () {
    this.modal = null;
    this.modalAccept = null;
    this.modalEl.hidden = true;
    this.modalEl.classList.remove('black');
    this.modalEl.innerHTML = '';
  };

  View.prototype.showHelp = function (first) {
    var self = this;
    var touch = isTouch();
    var html = '<div class="sw-card" role="dialog" aria-modal="true" aria-label="How to fight in the shield-wall">' +
      '<div class="k">How to fight</div><h2>The Shield-Wall<span class="runes">\u16CF\u16D2\u16A2</span></h2>' +
      '<p>You stand in the front rank, marked in <b style="color:#e8c36a">gold</b>. Two walls of shields grind into each other. Whoever gives ground first, breaks.</p><ul>' +
      '<li>' + helpIcon('ring') + '<span><b>HEAVE on the drum.</b> A ring closes on your place; shove when it meets the gold circle. <b>Perfect</b> timing shoves hardest and lifts the line\u2019s heart. Too early or too late breaks your rhythm.</span></li>' +
      '<li>' + helpIcon('stab') + '<span><b>STAB</b> when the man in front shows his guard: stab where his shield is <b>not</b>. Guard HIGH? Stab <b>LOW</b>. Guard LOW? Stab <b>HIGH</b>.</span></li>' +
      '<li>' + helpIcon('gap') + '<span><b>FILL THE GAP</b> when a man beside you falls, before they pour through it. <b>STRIKE THE GAP</b> when one of theirs falls.</span></li>' +
      '<li>' + helpIcon('lock') + '<span>When they gather for a great shove, <b>LOCK SHIELDS</b>. Locked, the wall takes the blow, but nobody can heave until the shields come apart.</span></li>' +
      '<li>' + helpIcon('cmd') + '<span><b>HOLD!</b> keeps the line\u2019s morale from falling for a while. <b>HEAVE TOGETHER!</b> doubles your next four heaves, if you keep to the drum. Each call needs time before you can shout it again.' + (this.B.eydis ? ' <b>Eydis</b> will break a hole in their wall once per battle.' : '') + '</span></li>' +
      '<li>' + helpIcon('meters') + '<span><b>Line</b> is how many shields still stand; <b>Morale</b> is the will to keep them up. <b>Push</b> shows which wall is giving ground. Empty their bars to break them; if ours empty, we break.</span></li>' +
      '</ul><p class="keys">' + (touch ? 'Tap the <b>HEAVE</b> button (or the battlefield) on the beat. Prompts bring up their own big buttons. Commands sit beside the HEAVE button.' :
        '<kbd>Space</kbd> or click: heave \u00B7 <kbd>\u2191</kbd>/<kbd>W</kbd> stab high \u00B7 <kbd>\u2193</kbd>/<kbd>S</kbd> stab low \u00B7 <kbd>F</kbd> fill or strike the gap \u00B7 <kbd>1</kbd> Lock Shields \u00B7 <kbd>2</kbd> Hold! \u00B7 <kbd>3</kbd> Heave Together' + (this.B.eydis ? ' \u00B7 <kbd>4</kbd> Eydis' : '') + ' \u00B7 <kbd>H</kbd> this help (the battle waits)') +
      '</p><div class="sw-btns"><button type="button" class="sw-btn primary" data-go>' + (first ? 'Shields up' : 'Back to the wall') + '</button></div></div>';
    return new Promise(function (res) {
      self.openModal('help', html);
      var fin = function () { flags().shieldwall_tutorial_seen = true; self.closeModal(); self.lastNow = 0; res(); };
      self.modalAccept = fin;
      self.modalEl.querySelector('[data-go]').addEventListener('click', fin);
    });
  };

  View.prototype.showBriefing = function () {
    var self = this;
    var ash = this.cfg.mission === 'ashby_ridge';
    var paras = ash ? [
      'Late summer. The Great Army\u2019s crews have caught a Mercian fyrd at the ford below Ashby Ridge, and the Saxons have taken the high ground: the slope above the water, shields locked, singing.',
      'You stand in the front rank of the centre with the river at your backs. Hrolf\u2019s crew, black shields under his black banner, holds the right flank where the bank is steep.',
      this.B.eydis ? 'Eydis is at your left shoulder, where she has been since you were children.' : 'The man at your left shoulder is a stranger. He smells of fear and fish-oil, and he is all you have.'
    ] : [
      'Spring, and the ships went up a Mercian river. Now the local fyrd has come out to meet you at a stream: farmers with spears, a thegn on a horse, a wall of mismatched shields.',
      'Sigtrygg stands at your shoulder. He will teach you as you go. Listen to him: he has stood in more walls than you have years.'
    ];
    var html = '<div class="sw-card" role="dialog" aria-modal="true" aria-label="Briefing">' +
      '<div class="k">' + esc(this.M.place) + '</div><h2>' + esc(interp(this.cfg.title || this.M.title)) + '</h2>' +
      paras.map(function (p) { return '<p>' + rich(interp(p)) + '</p>'; }).join('') +
      '<p class="obj"><b>Goal:</b> ' + (ash ? 'Hold the wall at the ford. Heave on the drum, answer every prompt, and keep our line standing.' : 'Learn the wall from Sigtrygg, then break the fyrd before it breaks you.') + '</p>' +
      '<div class="sw-btns"><button type="button" class="sw-btn primary" data-go>Take your place</button></div></div>';
    return new Promise(function (res) {
      self.openModal('brief', html);
      var go = function () { self.closeModal(); self.lastNow = 0; res(); };
      self.modalAccept = go;
      self.modalEl.querySelector('[data-go]').addEventListener('click', go);
    });
  };

  View.prototype.showPause = function () {
    var self = this;
    this.openModal('pause', '<div class="sw-card" role="dialog" aria-modal="true" aria-label="Paused"><div class="k">Paused</div><h2>The drum waits</h2><p>The battle stopped while you were away.</p><div class="sw-btns"><button type="button" class="sw-btn primary" data-go>Back to the wall</button></div></div>');
    var go = function () { self.closeModal(); self.lastNow = 0; };
    this.modalAccept = go;
    this.modalEl.querySelector('[data-go]').addEventListener('click', go);
  };

  /* ---------------------------------------------------------------- messages */
  View.prototype.setMsg = function (kind, who, name, text, ms, wait) {
    var el = this.msgEl;
    var info = who ? charInfo(who, name) : null;
    el.className = 'sw-msg ' + kind + (who && kind !== 'think' ? ' has-pt' : '') + (wait ? ' wait' : '') + (reduceMotion() ? '' : ' pulse');
    var pt = el.querySelector('.pt');
    pt.innerHTML = who && kind !== 'think' ? portraitSvg(who, kind === 'say' && /!/.test(text) ? 'angry' : 'neutral') : '';
    var nm = el.querySelector('.nm');
    nm.textContent = kind === 'think' ? 'You think' : info ? info.name : '';
    nm.style.color = info ? info.color : '#bfb39a';
    nm.style.display = (kind === 'narr') ? 'none' : '';
    el.querySelector('.tx').innerHTML = rich(interp(text));
    clearTimeout(this.msgTimer);
    var self = this;
    if (!wait) {
      var dur = ms || Math.max(3200, String(text).length * 60);
      this.msgTimer = setTimeout(function () { if (!self.closed && !self.coachQ) self.msgEl.classList.add('off'); }, ShieldWall.fast ? 50 : dur);
    }
  };

  View.prototype.coach = function (text, wait) {
    var who = this.M.coach || 'sigtrygg';
    this.setMsg('say', who, '', text, 0, wait);
  };

  View.prototype.startCoachWait = function (lines) {
    this.coachQ = { lines: lines.slice(), i: 0, at: performance.now() };
    this.coach(lines[0], true);
    var self = this;
    if (ShieldWall.fast) this.later(function () { self.autoCoach(); }, 40);
  };
  View.prototype.autoCoach = function () {
    var self = this;
    if (!this.coachQ) return;
    this.coachQ.at = 0;
    this.advanceCoach();
    if (this.coachQ) this.later(function () { self.autoCoach(); }, 40);
  };
  View.prototype.advanceCoach = function () {
    var q = this.coachQ;
    if (!q) return;
    var now = performance.now();
    if (now - q.at < 350) return;   // stop a held key from skipping the whole speech
    q.i++;
    q.at = now;
    sfx('ui_click');
    if (q.i >= q.lines.length) {
      this.coachQ = null;
      this.msgEl.classList.remove('wait');
      var self = this;
      clearTimeout(this.msgTimer);
      this.msgTimer = setTimeout(function () { if (!self.closed && !self.coachQ) self.msgEl.classList.add('off'); }, ShieldWall.fast ? 50 : 2600);
      resume(this.B);
      this.lastNow = 0;
      return;
    }
    this.coach(q.lines[q.i], true);
  };

  View.prototype.setObjective = function (text) {
    this.objEl.innerHTML = text ? '<span style="color:#c9a24a">\u16DF</span> ' + rich(interp(text)) : '';
    if (!reduceMotion()) { this.objEl.classList.remove('pulse'); void this.objEl.offsetWidth; this.objEl.classList.add('pulse'); }
  };

  View.prototype.callout = function (text, style, big, hold) {
    var el = this.calloutEl;
    el.className = 'sw-callout ' + (style || '') + (big ? ' big' : '');
    el.textContent = interp(text);
    void el.offsetWidth;
    el.classList.add('on');
    clearTimeout(this.calloutTimer);
    var self = this;
    this.calloutTimer = setTimeout(function () { if (!self.closed) el.classList.remove('on'); }, ShieldWall.fast ? 60 : (hold || 1.8) * 1000);
  };

  View.prototype.flash = function (kind) {
    var el = this.flashEl;
    el.className = 'sw-flash' + (kind ? ' ' + kind : '');
    if (kind === 'gold') { var self = this; setTimeout(function () { if (!self.closed && el.classList.contains('gold')) el.className = 'sw-flash'; }, 160); }
  };

  /* ---------------------------------------------------------------- prompts */
  View.prototype.showPrompt = function (p) {
    var self = this;
    var el = this.promptEl;
    var touch = isTouch();
    var tut = !!this.B.tut && this.B.tut.step < 8;
    var html = '';
    if (p.kind === 'stab') {
      var hint = tut ? '<small>His shield is ' + (p.guard === 'high' ? 'HIGH. Go under it.' : 'LOW. Go over it.') + '</small>' : '<small>Read his guard. Stab where the shield is not.</small>';
      html = '<div class="ttl">STAB!' + hint + '</div><div class="row">' +
        '<button type="button" class="sw-pbtn" data-stab="high">\u25B2 HIGH<small>' + (touch ? 'over the rim' : 'W / \u2191') + '</small></button>' +
        '<div class="pic">' + guardSvg(p.guard) + '</div>' +
        '<button type="button" class="sw-pbtn" data-stab="low">\u25BC LOW<small>' + (touch ? 'under the rim' : 'S / \u2193') + '</small></button></div>';
    } else if (p.kind === 'fill') {
      html = '<div class="ttl" style="color:#ff9c84">A MAN IS DOWN BESIDE YOU!</div><div class="row"><button type="button" class="sw-pbtn go" data-react>FILL THE GAP!<small>' + (touch ? 'tap' : 'F') + '</small></button></div>';
    } else if (p.kind === 'exploit') {
      html = '<div class="ttl" style="color:#f4d58a">A HOLE IN THEIR WALL!</div><div class="row"><button type="button" class="sw-pbtn gold" data-react>STRIKE THE GAP!<small>' + (touch ? 'tap' : 'F') + '</small></button></div>';
    } else if (p.kind === 'shove') {
      html = '<div class="ttl" style="color:#ffbf6a">THEY GATHER FOR A GREAT SHOVE<small>Lock shields before it lands.</small></div><div class="row"><button type="button" class="sw-pbtn gold" data-lock>LOCK SHIELDS!<small>' + (touch ? 'tap' : '1') + '</small></button></div>';
    }
    html += '<div class="sw-ptime' + (p.dur === Infinity ? ' inf' : '') + '"><i></i></div>';
    el.innerHTML = html;
    el.className = 'sw-prompt on k-' + p.kind;
    this.ptimeEl = el.querySelector('.sw-ptime i');
    var stop = function (e) { e.preventDefault(); e.stopPropagation(); };
    Array.prototype.forEach.call(el.querySelectorAll('[data-stab]'), function (b) {
      b.addEventListener('pointerdown', function (e) { stop(e); self.input(b.getAttribute('data-stab')); });
      b.addEventListener('click', function (e) { stop(e); if (e.detail === 0) self.input(b.getAttribute('data-stab')); });
    });
    var r = el.querySelector('[data-react]');
    if (r) { r.addEventListener('pointerdown', function (e) { stop(e); self.input('react'); }); r.addEventListener('click', function (e) { stop(e); if (e.detail === 0) self.input('react'); }); }
    var l = el.querySelector('[data-lock]');
    if (l) { l.addEventListener('pointerdown', function (e) { stop(e); self.input('lock'); }); l.addEventListener('click', function (e) { stop(e); if (e.detail === 0) self.input('lock'); }); }
  };
  View.prototype.hidePrompt = function () {
    this.promptEl.className = 'sw-prompt';
    this.promptEl.innerHTML = '';
    this.ptimeEl = null;
  };

  /* ---------------------------------------------------------------- input */
  View.prototype.key = function (e) {
    if (this.closed) return;
    var k = e.key;
    var mine = true;
    if (this.modal) {
      if ((k === 'Enter' || k === ' ' || k === 'Spacebar') && this.modalAccept && !e.repeat) { var t = e.target; if (!(t && t.tagName === 'BUTTON' && this.modalEl.contains(t))) this.modalAccept(); else mine = false; }
      else if ((k === 'Escape' || k === 'h' || k === 'H') && this.modal === 'help' && this.modalAccept) this.modalAccept();
      else if (k === 'Tab') mine = false;
      if (mine) { e.preventDefault(); e.stopPropagation(); }
      return;
    }
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    if (e.repeat && k !== 'Tab') { e.preventDefault(); e.stopPropagation(); return; }
    if (k === ' ' || k === 'Spacebar' || k === 'Enter' || k === 'j' || k === 'J') this.input('heave');
    else if (k === 'ArrowUp' || k === 'w' || k === 'W') this.input('high');
    else if (k === 'ArrowDown' || k === 's' || k === 'S') this.input('low');
    else if (k === 'f' || k === 'F' || k === 'e' || k === 'E') this.input('react');
    else if (k === '1' || k === 'l' || k === 'L') this.input('lock');
    else if (k === '2') this.input('hold');
    else if (k === '3' || k === 't' || k === 'T') this.input('together');
    else if (k === '4' || k === 'y' || k === 'Y') this.input('eydis');
    else if (k === 'h' || k === 'H' || k === '?' || k === 'Escape') { if (!this.ending && this.started) this.showHelp(false); }
    else mine = false;
    if (mine) { e.preventDefault(); e.stopPropagation(); }
  };

  View.prototype.onStageTap = function (e) {
    if (this.modal || this.closed) return;
    if (this.coachQ) { this.advanceCoach(); return; }
    var p = this.B.prompt;
    if (p && (p.kind === 'fill' || p.kind === 'exploit') && this.gapScreen) {
      var r = this.canvas.getBoundingClientRect();
      var x = e.clientX - r.left, y = e.clientY - r.top;
      var g = this.gapScreen;
      if (Math.abs(x - g.x) < g.w && Math.abs(y - g.y) < g.h) { this.input('react'); return; }
    }
    this.input('heave');
  };

  View.prototype.input = function (a) {
    if (this.closed || this.modal || !this.started) return false;
    if (this.coachQ) { if (a === 'heave' || a === 'continue' || a === 'react') this.advanceCoach(); return true; }
    var B = this.B;
    if (B.over) return false;
    var ok = false;
    if (a === 'heave') ok = heave(B);
    else if (a === 'high' || a === 'low') {
      ok = stab(B, a);
      if (ok) this.thrust = { t: 0, where: a };
    } else if (a === 'react') ok = react(B);
    else if (COMMANDS[a]) ok = command(B, a);
    this.handleEvents(takeEvents(B));
    return ok;
  };

  /* ---------------------------------------------------------------- engine events */
  View.prototype.addText = function (text, color, side, big) {
    this.fx.push({ type: 'text', text: text, color: color, side: side || 'our', t: 0, life: 900, big: !!big, slot: this.B.playerSlot });
  };
  View.prototype.burst = function (kind, side, slot, n) {
    for (var i = 0; i < n; i++) {
      this.fx.push({ type: kind, side: side, slot: slot + (Math.random() - 0.5) * 0.8, ox: 0, oy: 0,
        vx: (Math.random() - 0.5) * (kind === 'spark' ? 2.2 : 0.8), vy: kind === 'spark' ? -Math.random() * 2 : -Math.random() * 0.5,
        t: 0, life: kind === 'spark' ? 380 + Math.random() * 200 : 700 + Math.random() * 500, r: kind === 'dust' ? 0.1 + Math.random() * 0.14 : 0.02 });
    }
  };

  View.prototype.handleEvents = function (list) {
    var self = this;
    var B = this.B;
    list.forEach(function (e) {
      switch (e.type) {
        case 'beat':
          self.beatGlow = 1;
          if (!locked(B)) sfx('drum');
          break;
        case 'heave':
          if (e.quality === 'perfect') {
            self.addText(e.together ? 'PERFECT \u00D72' : 'PERFECT!', '#f4d58a', 'our', true);
            self.burst('dust', 'mid', B.playerSlot, 6); self.burst('spark', 'mid', B.playerSlot, 5);
            self.heaveKick = 1; self.flash('gold'); sfx('shield_hit');
            if (B.tut && B.tut.step <= 1 && B.t - self.lastCoachFb > 5) { self.lastCoachFb = B.t; self.coach(pick(COACH_FEEDBACK.perfect)); }
          } else if (e.quality === 'good') {
            self.addText(e.together ? 'GOOD \u00D72' : 'GOOD', '#e8dcc0', 'our');
            self.burst('dust', 'mid', B.playerSlot, 4);
            self.heaveKick = 0.7; sfx('block');
          } else if (e.quality === 'early' || e.quality === 'late') {
            self.addText(e.quality === 'early' ? 'EARLY' : 'LATE', '#a8a090', 'our');
            sfx('miss');
            if (B.tut && B.tut.step <= 1 && B.t - self.lastCoachFb > 4) { self.lastCoachFb = B.t; self.coach(pick(COACH_FEEDBACK[e.quality])); }
          } else if (e.quality === 'locked') {
            self.addText('Shields locked: no heaving!', '#c9a24a', 'our');
          }
          break;
        case 'prompt':
          self.showPrompt(e.prompt);
          if (e.prompt.kind === 'stab') { self.guardT = 0; sfx('sword'); }
          if (e.prompt.kind === 'exploit') sfx('hit');
          break;
        case 'promptResult':
          if (e.retry) {
            var bs = self.promptEl.querySelectorAll('[data-stab]');
            Array.prototype.forEach.call(bs, function (b) { b.classList.remove('wrong'); void b.offsetWidth; b.classList.add('wrong'); });
            self.addText('BLOCKED', '#c8ccd2', 'foe');
            self.burst('spark', 'foe', B.playerSlot, 6);
            break;
          }
          self.hidePrompt();
          if (e.silent) break;
          if (e.kind === 'stab') {
            if (e.ok) { self.addText('Stab ' + String(e.where || '').toUpperCase() + ': he drops!', '#f4d58a', 'foe', true); self.burst('spark', 'foe', B.playerSlot, 4); }
            else if (e.timeout) self.addText('Too slow!', '#ff9c84', 'foe');
            else { self.addText('BLOCKED', '#c8ccd2', 'foe'); self.burst('spark', 'foe', B.playerSlot, 8); self.shake = Math.max(self.shake, 0.3); }
          } else if (e.kind === 'fill') {
            if (e.ok) self.addText('Gap filled!', '#f4d58a', 'our', true);
          } else if (e.kind === 'exploit') {
            if (e.ok) { self.addText('Into the gap!', '#f4d58a', 'foe', true); self.burst('spark', 'foe', e.slot, 6); }
            else if (!e.superseded) self.addText('They close the gap', '#a8a090', 'foe');
          }
          break;
        case 'fall':
          var A = e.side === 'our' ? self.anim.our[e.slot] : self.anim.foe[e.slot];
          if (A) { A.fall = 0.001; A.dir = Math.random() < 0.5 ? -1 : 1; A.dead = !!e.dead; A.refill = 1; }
          self.burst('dust', e.side, e.slot, 5);
          break;
        case 'refill':
          var R = e.side === 'our' ? self.anim.our[e.slot] : self.anim.foe[e.slot];
          if (R) { R.fall = 0; R.refill = 0; }
          break;
        case 'fill':
          self.playerFrom = e.from; self.playerMove = 0;
          self.anim.our[e.from].fall = 0; self.anim.our[e.from].refill = 0;
          self.anim.our[e.to].fall = 0; self.anim.our[e.to].refill = 1;
          sfx('shield_hit');
          break;
        case 'callout': self.callout(e.text, e.style, e.big, e.hold); break;
        case 'coach': self.coach(e.text); break;
        case 'coachWait': self.startCoachWait(e.lines); break;
        case 'objective': self.setObjective(e.text); break;
        case 'shout': self.shouts.push({ side: e.side, slot: B.playerSlot + (Math.random() < 0.5 ? -2 : 2), text: e.text, t: 0, life: 2200, big: !!e.big }); break;
        case 'command':
          self.shouts.push({ side: 'our', slot: B.playerSlot, text: e.text, t: 0, life: 1500, big: true, player: true });
          if (e.id === 'together') self.callout('HEAVE TOGETHER! Four beats!', 'good', false, 1.4);
          if (e.id === 'hold') self.callout('HOLD! The line steadies.', 'good', false, 1.4);
          break;
        case 'cmdDenied':
          var b = self.cmdBtns[e.id];
          if (b) { b.classList.remove('deny'); void b.offsetWidth; b.classList.add('deny'); }
          sfx('miss');
          break;
        case 'eydis':
          self.eydisCharge = { t: 0 };
          self.shouts.push({ side: 'our', slot: B.eydisSlot, text: 'MAKE WAY!', t: 0, life: 1800, big: true });
          self.shake = Math.max(self.shake, 0.6);
          break;
        case 'togetherDone': break;
        case 'sfx': sfx(e.name); break;
        case 'shake': if (!reduceMotion()) self.shake = Math.max(self.shake, e.amount || 0.5); break;
        case 'camera': self.cam.target = e.target; break;
        case 'betray':
          self.hidePrompt();
          self.setObjective('');
          break;
        case 'hrolfStep':
          self.hrolfTarget = e.step === 1 ? 0.3 : e.step === 2 ? 0.75 : 1.6;
          if (e.step === 1) sfx('footstep');
          break;
        case 'say': if (e.delay) self.later(function () { self.setMsg('say', e.who, '', e.text, 3200); }, e.delay * 1000); else self.setMsg('say', e.who, '', e.text, 3200); break;
        case 'think': self.setMsg('think', 'player', '', e.text, 3400); break;
        case 'flood': self.flood = true; self.floodT = 0; break;
        case 'crash': self.crashed = true; self.flash('red'); self.later(function () { self.flash(null); }, 600); break;
        case 'collapse':
          self.setObjective('Survive. Heave, stab, fill every gap. Hold as long as you can.');
          self.cam.target = 'collapse';
          break;
        case 'struck': self.startStruck(); break;
        case 'end': self.onEnd(e); break;
      }
    });
  };

  View.prototype.onEnd = function (e) {
    var self = this;
    this.ending = true;
    this.hidePrompt();
    if (e.result === 'betrayed') return;    // the struck-down sequence takes over
    var B = this.B;
    this.coachQ = null;
    if (e.result === 'win') {
      sfx('cheer');
      this.callout('THE FYRD BREAKS!', 'good', true, 2.6);
      this.coach(COACH_FEEDBACK.win, false);
      this.routT = 0;
    } else {
      sfx('shield_hit');
      this.callout('Your shield is torn down!', 'bad', true, 2.4);
      this.coach(COACH_FEEDBACK.lose, false);
      this.flash('red');
      this.shake = reduceMotion() ? 0 : 1;
      this.downT = 0;
    }
    this.later(function () { self.flash(null); self.showResult(e.result); }, 3000);
  };

  View.prototype.statsHtml = function () {
    var S = this.B.stats;
    var cells = [['Perfect heaves', S.perfect], ['Good heaves', S.good], ['Stabs landed', S.stabOk], ['Gaps filled', S.fills], ['Gaps struck', S.exploits], ['Shoves blocked', S.shovesBlocked]];
    return '<div class="stats">' + cells.map(function (c) { return '<span><b>' + c[1] + '</b>' + c[0] + '</span>'; }).join('') + '</div>';
  };

  View.prototype.showResult = function (result) {
    var self = this;
    var T = END_TEXT[result];
    var html = '<div class="sw-card" role="dialog" aria-modal="true" aria-label="' + esc(T.title) + '">' +
      '<div class="k">' + esc(interp(this.cfg.title || this.M.title)) + '</div><h2>' + esc(T.title) + '<span class="runes">' + (result === 'win' ? '\u16CF\u16A0' : '\u16BE') + '</span></h2>' +
      '<p>' + rich(interp(T.text)) + '</p>' + this.statsHtml() +
      '<p class="sm">Time in the wall: ' + fmtTime(this.B.t) + (this.tries > 1 ? ' \u00B7 attempt ' + this.tries : '') + '</p>' +
      '<div class="sw-btns">' + (result === 'lose' ? '<button type="button" class="sw-btn" data-retry>Try again</button>' : '') +
      '<button type="button" class="sw-btn primary" data-go>' + (result === 'lose' ? 'Get up and go on' : 'Continue') + '</button></div></div>';
    this.openModal('result', html);
    var go = function () { self.close(result); };
    this.modalAccept = go;
    this.modalEl.querySelector('[data-go]').addEventListener('click', go);
    var rb = this.modalEl.querySelector('[data-retry]');
    if (rb) rb.addEventListener('click', function () { self.retry(); });
  };

  View.prototype.retry = function () {
    this.closeModal();
    this.tries++;
    this.newBattle();
    var B = this.B;
    if (B.tut) { B.tut.step = TUTORIAL.length - 1; B.tut.started = false; B.tut.delayUntil = 0; }
    this.hidePrompt();
    this.flash(null);
    this.setObjective('');
    this.msgEl.classList.add('off');
    this.lastNow = 0;
  };

  /* Ashby: the spear finds you. */
  View.prototype.startStruck = function () {
    var self = this;
    this.struck = { t: 0 };
    // Clear the stage for the last moment: the press thins, and there is only the one spear.
    this.runners = [];
    this.flood = false;
    this.flank = this.flank.slice(0, 2);
    this.hidePrompt();
    this.setObjective('');
    this.msgEl.classList.add('off');
    sfx('scream');
    this.later(function () { self.callout(ASHBY_LINES.struck, 'bad', false, 2); self.flash('red'); sfx('hit'); if (!reduceMotion()) self.shake = 1.2; sfx('heartbeat'); }, 900);
    this.later(function () { self.showDown(); }, 3200);
  };

  View.prototype.showDown = function () {
    var self = this;
    var B = this.B;
    var surv = Math.floor(B.survived);
    this.flash(null);
    var html = '<div class="sw-down" role="dialog" aria-modal="true" aria-label="' + esc(ASHBY_LINES.down) + '">' +
      '<h2 data-s="0">' + esc(ASHBY_LINES.down) + '</h2>' +
      '<p data-s="1">' + rich(interp(ASHBY_LINES.downSub)) + '</p>' +
      '<p class="held" data-s="2">You held for <b>' + fmtTime(surv) + '</b> after the line broke.</p>' +
      this.statsHtml().replace('<div class="stats">', '<div class="stats" data-s="3">') +
      '<div class="sw-btns" data-s="4"><button type="button" class="sw-btn primary" data-go>Continue</button></div></div>';
    this.openModal('down', html, true);
    var steps = this.modalEl.querySelectorAll('[data-s]');
    var delays = [300, 1700, 3200, 3900, 4500];
    Array.prototype.forEach.call(steps, function (el, i) { self.later(function () { el.classList.add('on'); }, delays[i]); });
    var go = function () { self.close('betrayed'); };
    this.modalAccept = go;
    this.modalEl.querySelector('[data-go]').addEventListener('click', go);
  };

  View.prototype.close = function (result) {
    if (this.closed) return;
    this.closed = true;
    cancelAnimationFrame(this.raf);
    window.removeEventListener('keydown', this.onKey, true);
    window.removeEventListener('resize', this.onResize);
    document.removeEventListener('visibilitychange', this.onVis);
    this.timers.forEach(clearTimeout);
    this.timers = [];
    clearTimeout(this.msgTimer); clearTimeout(this.calloutTimer);
    try { if (this.art && this.art.destroy) this.art.destroy(); } catch (e) { /* ignore */ }
    if (Game.UI && typeof Game.UI.closeOverlay === 'function' && this.ov.parentNode) Game.UI.closeOverlay(this.ov);
    else if (this.ov.parentNode) this.ov.parentNode.removeChild(this.ov);
    var B = this.B;
    var surv = result === 'betrayed' ? Math.floor(B.survived || 0) : 0;
    var out = { result: result, survivedSec: surv };
    ShieldWall.lastResult = { result: result, survivedSec: surv, time: B.t, stats: B.stats, tries: this.tries };
    if (ShieldWall.active === this) ShieldWall.active = null;
    this.done(out);
  };

  /* ---------------------------------------------------------------- HUD */
  View.prototype.updateHud = function () {
    var B = this.B;
    var bars = this.bars;
    var setBar = function (el, v, low) {
      el.firstChild.style.width = clamp(v, 0, 100).toFixed(1) + '%';
      el.querySelector('.tag').textContent = Math.round(v);
      el.classList.toggle('low', v < low);
    };
    setBar(bars.ourStr, B.our.str, 30); setBar(bars.ourMor, B.our.mor, 25);
    setBar(bars.foeStr, B.foe.str, -1); setBar(bars.foeMor, B.foe.mor, -1);
    bars.ourMor.classList.toggle('held', holding(B));
    bars.ourStr.classList.toggle('locked', locked(B));
    var st = this.mOur.querySelector('.st');
    st.textContent = locked(B) ? 'Shields locked' : holding(B) ? 'Holding' : B.phase === 'collapse' ? 'Broken' : '';
    var p = this.pushV;
    var f = bars.pFill;
    if (p >= 0) { f.className = 'fill pos'; f.style.left = '50%'; f.style.width = (p / 2).toFixed(1) + '%'; }
    else { f.className = 'fill neg'; f.style.left = (50 + p / 2).toFixed(1) + '%'; f.style.width = (-p / 2).toFixed(1) + '%'; }
    bars.pMark.style.left = (50 + p / 2).toFixed(1) + '%';
    bars.pCap.textContent = B.phase === 'collapse' ? 'Surrounded' : p > 60 ? 'They are giving ground!' : p > 20 ? 'We are gaining' : p < -60 ? 'We are being driven back!' : p < -20 ? 'They are gaining' : 'The walls are locked';
    // timer
    if (B.phase === 'collapse' || (B.over && B.result === 'betrayed')) { this.timerEl.textContent = 'Holding ' + fmtTime(B.survived); this.timerEl.classList.add('bad'); }
    else { this.timerEl.textContent = fmtTime(B.t); this.timerEl.classList.remove('bad'); }
    // commands
    var tutStep = B.tut ? B.tut.step : -1;
    for (var id in this.cmdBtns) {
      if (!own(this.cmdBtns, id)) continue;
      var b = this.cmdBtns[id];
      var cs = commandState(B, id);
      var cd = b.querySelector('.cd'), ct = b.querySelector('.ct');
      cd.style.height = (cs.active ? 0 : clamp(cs.cdFrac, 0, 1) * 100).toFixed(1) + '%';
      ct.textContent = cs.cdLeft > 0 && id !== 'eydis' ? Math.ceil(cs.cdLeft) + 's' : '';
      b.classList.toggle('cool', !cs.ready && !cs.active);
      b.classList.toggle('active', cs.active);
      b.classList.toggle('used', id === 'eydis' && B.eydisUsed);
      var hint = (id === 'lock' && B.prompt && B.prompt.kind === 'shove' && !locked(B)) ||
        (id === 'together' && tutStep === 6 && !B.tog && cs.ready) || (id === 'eydis' && tutStep === 7 && cs.ready);
      b.classList.toggle('hint', !!hint && !this.coachQ);
    }
    // heave button ring
    var P = B.M.beat;
    var toNext = P - (B.clock % P);
    var since = B.clock % P;
    var canHeave = (B.phase === 'fight' || B.phase === 'collapse') && !B.over;
    var sc = canHeave ? 1 + 0.75 * (toNext / P) : 1;
    this.heaveRing.style.transform = 'scale(' + sc.toFixed(3) + ')';
    this.heaveRing.style.opacity = canHeave && !locked(B) ? '0.9' : '0.15';
    this.heaveBtn.classList.toggle('beat', canHeave && since < 0.12);
    this.heaveBtn.classList.toggle('locked', locked(B));
    this.heaveBtn.classList.toggle('tog', !!B.tog);
    if (this.ptimeEl && B.prompt) {
      var pr = B.prompt;
      this.ptimeEl.style.width = pr.dur === Infinity ? '100%' : (clamp(1 - (B.t - pr.t0) / pr.dur, 0, 1) * 100).toFixed(1) + '%';
    }
  };

  /* ---------------------------------------------------------------- main loop */
  View.prototype.loop = function (now) {
    if (this.closed) return;
    if (!this.ov.isConnected) { this.close(validResults(this.cfg)[0]); return; }
    if (this.cw !== Math.round(this.stage.clientWidth) || this.ch !== Math.round(this.stage.clientHeight)) this.layout();
    var dtMs = this.lastNow ? Math.min(100, now - this.lastNow) : 16;
    this.lastNow = now;
    this.now = now;
    var B = this.B;
    var running = this.started && !this.modal && !B.over;
    if (running) {
      var step = dtMs / 1000 * (ShieldWall.timeScale || 1);
      var guard = 0;
      while (step > 1e-6 && guard++ < 60) {
        var d = Math.min(step, 1 / 60);
        update(B, d);
        step -= d;
        this.handleEvents(takeEvents(B));
        if (typeof ShieldWall.testTick === 'function') { try { ShieldWall.testTick(this, B); } catch (e) { /* test hook */ } }
        if (B.over || this.modal) break;
      }
    } else this.handleEvents(takeEvents(B));
    var dt = dtMs / 1000;
    var rm = reduceMotion();
    // view animation state
    this.pushV += (B.push - this.pushV) * Math.min(1, dt * 6);
    this.beatGlow = Math.max(0, this.beatGlow - dt * 3);
    if (this.heaveKick) this.heaveKick = Math.max(0, this.heaveKick - dt * 4);
    if (this.shake > 0) this.shake = Math.max(0, this.shake - dt * 1.6);
    if (this.thrust) { this.thrust.t += dt; if (this.thrust.t > 0.45) this.thrust = null; }
    this.guardT = Math.min(1, this.guardT + dt * 4);
    if (this.playerMove !== undefined && this.playerMove < 1) this.playerMove = Math.min(1, this.playerMove + dt * 3);
    this.hrolfBack += (this.hrolfTarget - this.hrolfBack) * Math.min(1, dt * (rm ? 20 : 1.4));
    if (this.eydisCharge) { this.eydisCharge.t += dt; if (this.eydisCharge.t > 1.2) this.eydisCharge = null; }
    if (this.struck) this.struck.t += dt;
    if (this.routT !== undefined) this.routT += dt;
    if (this.downT !== undefined) this.downT += dt;
    var sides = ['our', 'foe'];
    for (var s = 0; s < 2; s++) {
      var arr = this.anim[sides[s]];
      for (var i = 0; i < arr.length; i++) {
        var A = arr[i];
        if (A.fall > 0) A.fall = Math.min(A.dead ? 1 : 2, A.fall + dt * 1.6);
        if (A.refill < 1) A.refill = Math.min(1, A.refill + dt * 2.5);
      }
    }
    // camera
    var N = B.M.slots;
    var tx = B.playerSlot, tz = 1;
    if (this.cam.target === 'flank') { tx = N - 2.2; tz = 1.08; }
    else if (this.cam.target === 'collapse') { tx = B.playerSlot + 0.8; tz = 1.05; }
    if (this.struck) tz = 1 + Math.min(0.25, this.struck.t * 0.12);
    var ck = rm ? 1 : Math.min(1, dt * 2.2);
    this.cam.x += (tx - this.cam.x) * ck;
    this.cam.zoom += (tz - this.cam.zoom) * ck;
    // effects
    for (var k = this.fx.length - 1; k >= 0; k--) { var f = this.fx[k]; f.t += dtMs; if (f.t > f.life) this.fx.splice(k, 1); }
    for (var q = this.shouts.length - 1; q >= 0; q--) { this.shouts[q].t += dtMs; if (this.shouts[q].t > this.shouts[q].life) this.shouts.splice(q, 1); }
    if (running && Math.random() < dt * (this.cw < 640 ? 0.14 : 0.25) && !B.over && (B.phase === 'fight') && !this.coachQ && this.shouts.length < 2) {
      var side = Math.random() < 0.5 ? 'our' : 'foe';
      var pool = SHOUTS[side === 'our' ? B.M.ourSide : B.M.foeSide] || SHOUTS.dane;
      var ss = Math.floor(Math.random() * N);
      if (Math.abs(ss - B.playerSlot) < 2) ss = ss < B.playerSlot ? B.playerSlot - 2 - (ss % 2) : B.playerSlot + 2 + (ss % 2);
      this.shouts.push({ side: side, slot: ss, text: pick(pool), t: 0, life: 1600 });
    }
    if (this.flood) this.updateRunners(dt);
    try { this.draw(); } catch (e) {
      if (!this.drawErr) { this.drawErr = true; if (Game.Debug && Game.Debug.errors) Game.Debug.errors.push('ShieldWall.draw: ' + e.message); if (window.console) console.error(e); }
    }
    this.updateHud();
    this.raf = requestAnimationFrame(this.loop);
  };

  /* Saxons pouring through the gap Hrolf left: from their line, through, and round behind us. */
  View.prototype.updateRunners = function (dt) {
    var B = this.B, N = B.M.slots;
    this.floodT += dt;
    var collapse = B.phase === 'collapse' || B.over;
    var rate = collapse ? 1.1 : 4.5;
    if (this.runners.length < 26 && Math.random() < dt * rate) {
      this.runners.push({ x: N - 3 + Math.random() * 3, p: 0, sp: 0.35 + Math.random() * 0.25, d: Math.floor(Math.random() * 8), dir: Math.random() < 0.7 ? -1 : 1, bob: Math.random() * 6 });
    }
    for (var i = this.runners.length - 1; i >= 0; i--) {
      var r = this.runners[i];
      r.p += dt * r.sp;
      if (r.p > 1.6) this.runners.splice(i, 1);
    }
    if (B.phase === 'collapse' && this.flank.length < 4 && Math.random() < dt * 0.8) {
      this.flank.push({ i: this.flank.length, d: Math.floor(Math.random() * 8), ph: Math.random() * 6 });
    }
  };

  /* ---------------------------------------------------------------- drawing */
  View.prototype.geo = function () {
    var W = this.cw, H = this.ch, B = this.B, N = B.M.slots;
    var narrow = W < 640;
    var vis = narrow ? 5.4 : Math.min(N + 1.4, 12.5);
    var slot = Math.min(W / vis, H * 0.2);
    var sp = slot * this.cam.zoom;
    var off = (this.pushV / 100) * sp * 0.32;
    var kick = (this.heaveKick || 0) * sp * 0.05;
    var yOur = H * (narrow ? 0.72 : 0.75);
    var yFoe = yOur - slot * (narrow ? 1.6 : 1.4);
    return {
      W: W, H: H, N: N, sp: sp, cx: this.cam.x,
      yFoe: yFoe - off - kick * 0.4,
      yOur: yOur - off * 0.55 - kick,
      sF: sp / 100 * 0.86, sO: sp / 100 * 1.16,
      fx: function (i) { return W / 2 + (i - this.cx) * sp * 0.88; },
      ox: function (i) { return W / 2 + (i - this.cx) * sp * 1.04; }
    };
  };

  View.prototype.renderBackdrop = function (G) {
    var c = document.createElement('canvas');
    c.width = this.canvas.width; c.height = this.canvas.height;
    var ctx = c.getContext('2d');
    ctx.setTransform(this.dpr, 0, 0, this.dpr, 0, 0);
    var W = G.W, H = G.H;
    var ash = this.cfg.mission === 'ashby_ridge';
    var horizon = G.yFoe - 175 * G.sF;
    // sky
    var sky = ctx.createLinearGradient(0, 0, 0, H * 0.6);
    if (ash) { sky.addColorStop(0, '#4e5a6c'); sky.addColorStop(0.55, '#a8a49a'); sky.addColorStop(1, '#d8c8a0'); }
    else { sky.addColorStop(0, '#59606c'); sky.addColorStop(0.6, '#9aa0a0'); sky.addColorStop(1, '#c8c8b8'); }
    ctx.fillStyle = sky; ctx.fillRect(0, 0, W, H);
    // clouds
    var rr = 7;
    var rand = function () { rr = (rr * 9301 + 49297) % 233280; return rr / 233280; };
    ctx.fillStyle = ash ? 'rgba(255,240,215,.22)' : 'rgba(240,240,235,.2)';
    for (var i = 0; i < 9; i++) {
      var cx = rand() * W, cy = rand() * horizon * 0.7, cr = 30 + rand() * 60;
      ctx.beginPath(); ctx.ellipse(cx, cy, cr * 2.2, cr * 0.45, 0, 0, Math.PI * 2); ctx.fill();
    }
    if (ash) {
      // the ridge rising behind the Saxons, trees along its crest
      ctx.fillStyle = '#5e6a42';
      ctx.beginPath(); ctx.moveTo(0, horizon + 30);
      for (var x = 0; x <= W; x += W / 12) ctx.lineTo(x, horizon - 50 - Math.sin(x / W * 3.1) * 40 - rand() * 10);
      ctx.lineTo(W, H); ctx.lineTo(0, H); ctx.closePath(); ctx.fill();
      ctx.fillStyle = '#34402a';
      for (var t = 0; t < 22; t++) {
        var tx = rand() * W, ty = horizon - 60 - Math.sin(tx / W * 3.1) * 40;
        ctx.beginPath(); ctx.ellipse(tx, ty, 10 + rand() * 14, 18 + rand() * 12, 0, 0, Math.PI * 2); ctx.fill();
      }
      var slope = ctx.createLinearGradient(0, horizon - 40, 0, G.yFoe + 30);
      slope.addColorStop(0, '#6e7448'); slope.addColorStop(1, '#7a6a48');
      ctx.fillStyle = slope;
      ctx.beginPath(); ctx.moveTo(0, horizon + 10); ctx.quadraticCurveTo(W / 2, horizon - 30, W, horizon + 10); ctx.lineTo(W, H); ctx.lineTo(0, H); ctx.closePath(); ctx.fill();
    } else {
      // far woods and a farmstead on the Mercian side of the stream
      ctx.fillStyle = '#4c5640';
      ctx.beginPath(); ctx.moveTo(0, horizon + 8);
      for (var x2 = 0; x2 <= W; x2 += 18) ctx.lineTo(x2, horizon - 14 - Math.abs(Math.sin(x2 * 0.05)) * 18 - rand() * 8);
      ctx.lineTo(W, horizon + 30); ctx.lineTo(0, horizon + 30); ctx.closePath(); ctx.fill();
      ctx.fillStyle = '#3a3226';
      ctx.beginPath(); ctx.moveTo(W * 0.72, horizon + 4); ctx.lineTo(W * 0.77, horizon - 26); ctx.lineTo(W * 0.84, horizon + 4); ctx.closePath(); ctx.fill();
      ctx.fillStyle = '#2a241c'; ctx.fillRect(W * 0.73, horizon + 2, W * 0.1, 10);
      var fld = ctx.createLinearGradient(0, horizon, 0, G.yFoe + 30);
      fld.addColorStop(0, '#6a7048'); fld.addColorStop(1, '#6a5a3e');
      ctx.fillStyle = fld; ctx.fillRect(0, horizon + 10, W, H);
    }
    // the trampled ground between and under the walls
    var gr = ctx.createLinearGradient(0, G.yFoe - 20, 0, H);
    gr.addColorStop(0, ash ? '#6e5a3e' : '#5e5038'); gr.addColorStop(0.5, '#4a3c2a'); gr.addColorStop(1, '#2a2218');
    ctx.fillStyle = gr; ctx.fillRect(0, G.yFoe - 24, W, H);
    ctx.strokeStyle = 'rgba(20,14,8,.35)'; ctx.lineWidth = 2;
    for (var m = 0; m < 40; m++) {
      var mx = rand() * W, my = G.yFoe - 10 + rand() * (H - G.yFoe);
      ctx.beginPath(); ctx.moveTo(mx, my); ctx.quadraticCurveTo(mx + 8, my - 3, mx + 16 + rand() * 10, my + 1); ctx.stroke();
    }
    if (!ash) {
      // the stream, behind our wall, glinting at the bottom
      var wy = H - Math.max(18, H * 0.06);
      var wg = ctx.createLinearGradient(0, wy, 0, H);
      wg.addColorStop(0, '#4a6070'); wg.addColorStop(1, '#2a3a46');
      ctx.fillStyle = wg; ctx.fillRect(0, wy, W, H - wy);
    } else {
      var wy2 = H - Math.max(26, H * 0.09);
      var wg2 = ctx.createLinearGradient(0, wy2, 0, H);
      wg2.addColorStop(0, '#5a7484'); wg2.addColorStop(1, '#2a3a46');
      ctx.fillStyle = wg2; ctx.fillRect(0, wy2, W, H - wy2);
    }
    // vignette
    var vg = ctx.createRadialGradient(W / 2, H * 0.55, Math.min(W, H) * 0.3, W / 2, H * 0.55, Math.max(W, H) * 0.8);
    vg.addColorStop(0, 'rgba(0,0,0,0)'); vg.addColorStop(1, 'rgba(0,0,0,.55)');
    ctx.fillStyle = vg; ctx.fillRect(0, 0, W, H);
    this.backdrop = c;
    this.backdropKey = W + 'x' + H + ':' + Math.round(G.yFoe / 8);
  };

  View.prototype.draw = function () {
    var ctx = this.ctx;
    if (!ctx) return;
    var B = this.B;
    var G = this.geo();
    var W = G.W, H = G.H, N = G.N;
    var now = this.now || 0;
    var rm = reduceMotion();
    var ash = this.cfg.mission === 'ashby_ridge';
    ctx.setTransform(this.dpr, 0, 0, this.dpr, 0, 0);
    // backdrop (re-rendered when the size changes, or when the walls move far)
    var key = W + 'x' + H + ':' + Math.round(G.yFoe / 8);
    if (!this.backdrop || this.backdropKey !== key) this.renderBackdrop(G);
    ctx.save();
    if (this.shake > 0 && !rm) {
      var a = this.shake * 7;
      ctx.translate((Math.random() - 0.5) * a, (Math.random() - 0.5) * a);
    }
    ctx.drawImage(this.backdrop, 0, 0, W, H);
    // water shimmer
    var wy = H - Math.max(ash ? 26 : 18, H * (ash ? 0.09 : 0.06));
    ctx.strokeStyle = 'rgba(220,235,245,.25)'; ctx.lineWidth = 1.5;
    for (var wv = 0; wv < 7; wv++) {
      var wx = ((wv * 137 + now * 0.02) % (W + 80)) - 40;
      ctx.beginPath(); ctx.moveTo(wx, wy + 6 + (wv % 3) * 6); ctx.lineTo(wx + 26, wy + 6 + (wv % 3) * 6); ctx.stroke();
    }
    this.drawDistant(ctx, G, now);
    this.drawFoeLine(ctx, G, now);
    this.drawMarkers(ctx, G, now);
    this.drawFx(ctx, G, false);
    this.drawBeatRing(ctx, G);
    this.drawOurLine(ctx, G, now);
    this.drawRunners(ctx, G, now);
    this.drawFx(ctx, G, true);
    this.drawShouts(ctx, G);
    if (this.struck) this.drawStruck(ctx, G);
    ctx.restore();
    if (this.struck) {
      var k = clamp((this.struck.t - 1.6) / 1.6, 0, 1);
      ctx.fillStyle = 'rgba(0,0,0,' + k.toFixed(3) + ')';
      ctx.fillRect(0, 0, W, H);
    }
  };

  /* Behind the enemy wall: banners, a mounted thegn, reserves on the ridge. */
  View.prototype.drawDistant = function (ctx, G, now) {
    var ash = this.cfg.mission === 'ashby_ridge';
    var W = G.W;
    var t = now / 1000;
    var bx = G.fx(G.N / 2 + 1.5), by = G.yFoe - 230 * G.sF;
    // enemy banner
    ctx.strokeStyle = '#4a3420'; ctx.lineWidth = Math.max(2, 4 * G.sF);
    ctx.beginPath(); ctx.moveTo(bx, by + 150 * G.sF); ctx.lineTo(bx, by - 40 * G.sF); ctx.stroke();
    ctx.fillStyle = ash ? '#b8962e' : '#7a2a1a';
    ctx.beginPath(); ctx.moveTo(bx, by - 38 * G.sF);
    var bw = 70 * G.sF, bh = 46 * G.sF;
    for (var i = 0; i <= 8; i++) ctx.lineTo(bx + bw * i / 8, by - 38 * G.sF + Math.sin(t * 3 + i * 0.7) * 4 * G.sF * (i / 8));
    for (var j = 8; j >= 0; j--) ctx.lineTo(bx + bw * j / 8, by - 38 * G.sF + bh + Math.sin(t * 3 + j * 0.7) * 4 * G.sF * (j / 8));
    ctx.closePath(); ctx.fill();
    ctx.fillStyle = ash ? '#7a1d1d' : '#d8c090';
    ctx.fillRect(bx + bw * 0.42, by - 32 * G.sF, bw * 0.12, bh * 0.85);
    ctx.fillRect(bx + bw * 0.22, by - 38 * G.sF + bh * 0.35, bw * 0.52, bh * 0.14);
    if (ash) {
      // reserves on the slope behind them: a forest of spears, and more coming
      ctx.fillStyle = 'rgba(40,36,30,.7)';
      ctx.strokeStyle = 'rgba(40,36,30,.7)'; ctx.lineWidth = 1.5;
      for (var r = 0; r < 26; r++) {
        var rx = (r / 26) * W + Math.sin(r * 3.3) * 12, ry = G.yFoe - 215 * G.sF - (r % 3) * 9;
        ctx.beginPath(); ctx.arc(rx, ry, 4.5 * G.sF + 1.5, 0, Math.PI * 2); ctx.fill();
        ctx.beginPath(); ctx.moveTo(rx + 3, ry + 6); ctx.lineTo(rx + 5, ry - 28 * G.sF - 8); ctx.stroke();
      }
    } else {
      // the thegn on his horse, behind the fyrd, shouting them on
      var hx = G.fx(-0.6) + Math.sin(t * 0.6) * 10, hy = G.yFoe - 168 * G.sF;
      var s = G.sF * 0.75;
      ctx.save(); ctx.translate(hx, hy); ctx.scale(s, s);
      ctx.fillStyle = '#3a2a1e';
      ctx.beginPath(); ctx.ellipse(0, 0, 60, 22, 0, 0, Math.PI * 2); ctx.fill();
      ctx.fillRect(-48, 8, 9, 46); ctx.fillRect(38, 8, 9, 46); ctx.fillRect(-30, 10, 9, 44); ctx.fillRect(22, 10, 9, 44);
      ctx.beginPath(); ctx.moveTo(48, -10); ctx.lineTo(78, -44); ctx.lineTo(90, -36); ctx.lineTo(62, 4); ctx.closePath(); ctx.fill();
      ctx.fillStyle = '#5a4a6a'; ctx.fillRect(-12, -62, 24, 46);
      ctx.fillStyle = '#d8a07a'; ctx.beginPath(); ctx.arc(0, -74, 11, 0, Math.PI * 2); ctx.fill();
      ctx.fillStyle = '#9a9ca2'; ctx.beginPath(); ctx.arc(0, -78, 11, Math.PI, 0); ctx.fill();
      ctx.strokeStyle = '#c8ccd2'; ctx.lineWidth = 4; ctx.beginPath(); ctx.moveTo(10, -50); ctx.lineTo(30 + Math.sin(t * 4) * 6, -96); ctx.stroke();
      ctx.restore();
    }
  };

  View.prototype.drawFoeLine = function (ctx, G, now) {
    var B = this.B, N = G.N;
    var pal = this.cfg.mission === 'ashby_ridge' ? 'saxon' : 'fyrd';
    var t = now / 1000;
    var rm = reduceMotion();
    var sway = function (i) { return rm ? 0 : Math.sin(t * 2.2 + i * 1.7) * 2; };
    // third rank: helmets and spear points
    ctx.strokeStyle = 'rgba(60,48,34,.8)'; ctx.lineWidth = Math.max(1, 2.2 * G.sF);
    for (var r3 = -4; r3 < N + 4; r3++) {
      var x3 = G.fx(r3 + 0.25), y3 = G.yFoe - 150 * G.sF;
      ctx.beginPath(); ctx.moveTo(x3 + 10 * G.sF, y3 + 10 * G.sF); ctx.lineTo(x3 + 14 * G.sF, y3 - 90 * G.sF); ctx.stroke();
      ctx.fillStyle = 'rgba(200,204,210,.8)';
      ctx.beginPath(); ctx.moveTo(x3 + 12 * G.sF, y3 - 104 * G.sF); ctx.lineTo(x3 + 17 * G.sF, y3 - 88 * G.sF); ctx.lineTo(x3 + 11 * G.sF, y3 - 88 * G.sF); ctx.closePath(); ctx.fill();
      ctx.fillStyle = 'rgba(70,64,60,.9)';
      ctx.beginPath(); ctx.arc(x3, y3 - 30 * G.sF, 14 * G.sF, Math.PI, 0); ctx.fill();
    }
    // second rank
    ctx.save();
    ctx.filter = 'none';
    for (var r2 = -3; r2 < N + 3; r2++) {
      drawFoeMan(ctx, { x: G.fx(r2 + 0.5), y: G.yFoe - 26 * G.sF + sway(r2 + 9), s: G.sF * 0.92, d: (r2 + 13) * 3, pal: pal });
    }
    ctx.fillStyle = 'rgba(20,16,12,.28)';
    ctx.fillRect(0, G.yFoe - 230 * G.sF, G.W, 230 * G.sF);
    ctx.restore();
    // front rank (and men beyond both ends of the fight)
    var stabbing = B.prompt && B.prompt.kind === 'stab';
    var rout = this.routT !== undefined ? this.routT : -1;
    for (var i = -3; i < N + 3; i++) {
      var inside = i >= 0 && i < N;
      var sl = inside ? B.foeSlots[i] : null;
      var A = inside ? this.anim.foe[i] : null;
      var o = { x: G.fx(i), y: G.yFoe + sway(i), s: G.sF, d: (i + 9) * 5 + 1, pal: pal, dmg: (i * 7) % 5 === 0 };
      if (inside) {
        if (!sl.alive) {
          if (!A || A.fall <= 0 || A.fall >= 2) continue;
          o.fall = A.fall; o.dir = A.dir;
        } else if (A && A.refill < 1) {
          o.y -= (1 - A.refill) * 30 * G.sF; o.s *= 0.92 + 0.08 * A.refill;
        }
        if (i === B.playerSlot && stabbing && sl.alive) {
          o.guard = B.prompt.guard; o.gt = ease(this.guardT);
          o.hl = 'rgba(255,191,106,' + (0.55 + 0.45 * Math.sin(t * 10)).toFixed(2) + ')';
        }
        if (i === B.playerSlot && this.thrust && sl.alive) o.lean = -0.05;
      }
      if (rout >= 0) { // the fyrd breaks: they turn and run up the field
        var k = clamp(rout * 0.9 - Math.abs(i - B.playerSlot) * 0.05, 0, 1.5);
        o.y -= k * 90 * G.sF; o.s *= 1 - k * 0.25;
        if (k > 0.2) ctx.globalAlpha = clamp(1.4 - k, 0, 1);
      }
      if (!inside) ctx.globalAlpha *= 0.85;
      drawFoeMan(ctx, o);
      ctx.globalAlpha = 1;
    }
  };

  /* Gaps to fill, holes to strike, and the player's mark on the ground. */
  View.prototype.drawMarkers = function (ctx, G, now) {
    var B = this.B;
    var p = B.prompt;
    var t = now / 1000;
    this.gapScreen = null;
    if (!p) return;
    var pulse = 0.5 + 0.5 * Math.sin(t * 9);
    if (p.kind === 'fill') {
      var x = G.ox(p.slot), y = G.yOur + 10 * G.sO;
      ctx.fillStyle = 'rgba(224,90,74,' + (0.18 + 0.22 * pulse).toFixed(3) + ')';
      ctx.strokeStyle = 'rgba(255,140,110,.95)'; ctx.lineWidth = 3; ctx.setLineDash([8, 6]);
      roundRect(ctx, x - 48 * G.sO, y - 140 * G.sO, 96 * G.sO, 200 * G.sO, 10);
      ctx.fill(); ctx.stroke(); ctx.setLineDash([]);
      this.textTag(ctx, 'FILL!', x, y - 150 * G.sO, '#ffb09a', 15);
      this.gapScreen = { x: x, y: y - 40 * G.sO, w: 60 * G.sO, h: 110 * G.sO };
    } else if (p.kind === 'exploit') {
      var w = p.width || 1;
      var x2 = G.fx(p.slot), y2 = G.yFoe - 90 * G.sF;
      ctx.fillStyle = 'rgba(232,195,106,' + (0.15 + 0.2 * pulse).toFixed(3) + ')';
      ctx.strokeStyle = 'rgba(244,213,138,.95)'; ctx.lineWidth = 3; ctx.setLineDash([8, 6]);
      roundRect(ctx, x2 - 50 * G.sF * w, y2 - 90 * G.sF, 100 * G.sF * w, 180 * G.sF, 10);
      ctx.fill(); ctx.stroke(); ctx.setLineDash([]);
      this.textTag(ctx, 'STRIKE!', x2, y2 - 100 * G.sF, '#f4d58a', 15);
      this.gapScreen = { x: x2, y: y2, w: 60 * G.sF * w, h: 110 * G.sF };
    } else if (p.kind === 'shove') {
      ctx.fillStyle = 'rgba(255,191,106,' + (0.08 + 0.12 * pulse).toFixed(3) + ')';
      ctx.fillRect(0, G.yFoe - 220 * G.sF, G.W, 230 * G.sF);
    }
  };

  View.prototype.textTag = function (ctx, text, x, y, color, size) {
    ctx.font = '700 ' + size + 'px system-ui, sans-serif';
    ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
    var w = ctx.measureText(text).width + 14;
    x = clamp(x, w / 2 + 4, this.cw - w / 2 - 4);
    ctx.fillStyle = 'rgba(14,12,16,.85)';
    roundRect(ctx, x - w / 2, y - size * 0.8, w, size * 1.6, 5); ctx.fill();
    ctx.fillStyle = color; ctx.fillText(text, x, y + 1);
  };

  /* The drum ring: it closes on the gold circle above your shield on every beat. */
  View.prototype.drawBeatRing = function (ctx, G) {
    var B = this.B;
    if (B.over || !(B.phase === 'fight' || B.phase === 'collapse')) return;
    if (this.coachQ && !(B.tut && B.tut.step <= 1)) return;
    var P = B.M.beat;
    var toNext = P - (B.clock % P);
    var x = G.ox(this.playerXDraw !== undefined ? this.playerXDraw : B.playerSlot), y = G.yOur - 95 * G.sO;
    var R = Math.max(20, 30 * G.sO);
    var lk = locked(B);
    ctx.save();
    ctx.lineWidth = 3;
    ctx.strokeStyle = lk ? 'rgba(160,150,130,.35)' : 'rgba(232,195,106,' + (0.45 + 0.5 * this.beatGlow).toFixed(3) + ')';
    ctx.beginPath(); ctx.arc(x, y, R, 0, Math.PI * 2); ctx.stroke();
    if (!lk) {
      var rr = R * (1 + 1.6 * (toNext / P));
      ctx.lineWidth = 3.5;
      ctx.strokeStyle = B.tog ? 'rgba(255,220,120,.95)' : 'rgba(244,233,207,.85)';
      ctx.beginPath(); ctx.arc(x, y, rr, 0, Math.PI * 2); ctx.stroke();
      if (this.beatGlow > 0) {
        ctx.fillStyle = 'rgba(244,213,138,' + (this.beatGlow * 0.35).toFixed(3) + ')';
        ctx.beginPath(); ctx.arc(x, y, R, 0, Math.PI * 2); ctx.fill();
      }
      // the drum itself, in the centre of the ring
      ctx.fillStyle = 'rgba(90,60,36,.9)';
      ctx.beginPath(); ctx.ellipse(x, y, R * 0.42, R * 0.28, 0, 0, Math.PI * 2); ctx.fill();
      ctx.strokeStyle = 'rgba(232,220,192,.8)'; ctx.lineWidth = 1.5; ctx.stroke();
    } else {
      ctx.font = '600 11px system-ui, sans-serif'; ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
      ctx.fillStyle = 'rgba(232,220,192,.8)'; ctx.fillText('LOCKED', x, y);
    }
    ctx.restore();
  };

  View.prototype.drawOurLine = function (ctx, G, now) {
    var B = this.B, N = G.N;
    var t = now / 1000;
    var rm = reduceMotion();
    var ash = this.cfg.mission === 'ashby_ridge';
    var lk = locked(B);
    var hb = this.hrolfBack;
    var px = B.playerSlot;
    if (this.playerMove !== undefined && this.playerMove < 1) px = lerp(this.playerFrom, B.playerSlot, ease(this.playerMove));
    this.playerXDraw = px;
    // Hrolf's banner behind his men, going back across the ford
    if (ash) {
      var bx = G.ox(N - 1.6), by = G.yOur - 170 * G.sO + hb * 60 * G.sO;
      ctx.save();
      ctx.globalAlpha = clamp(1.6 - hb * 0.6, 0.25, 1);
      ctx.strokeStyle = '#2a2018'; ctx.lineWidth = Math.max(2, 5 * G.sO);
      ctx.beginPath(); ctx.moveTo(bx, by + 160 * G.sO); ctx.lineTo(bx, by - 60 * G.sO); ctx.stroke();
      ctx.fillStyle = '#0e0d0e';
      ctx.beginPath(); ctx.moveTo(bx, by - 58 * G.sO);
      for (var i = 0; i <= 8; i++) ctx.lineTo(bx - 80 * G.sO * i / 8, by - 58 * G.sO + Math.sin(t * 3 + i) * 4 * G.sO * i / 8);
      ctx.lineTo(bx - 80 * G.sO, by - 6 * G.sO); ctx.lineTo(bx - 66 * G.sO, by - 14 * G.sO); ctx.lineTo(bx - 52 * G.sO, by - 2 * G.sO); ctx.lineTo(bx, by - 8 * G.sO);
      ctx.closePath(); ctx.fill();
      ctx.strokeStyle = '#d0503c'; ctx.lineWidth = Math.max(1.5, 3 * G.sO);
      ctx.beginPath(); ctx.moveTo(bx - 40 * G.sO, by - 50 * G.sO); ctx.lineTo(bx - 40 * G.sO, by - 26 * G.sO); ctx.lineTo(bx - 50 * G.sO, by - 16 * G.sO);
      ctx.moveTo(bx - 40 * G.sO, by - 26 * G.sO); ctx.lineTo(bx - 30 * G.sO, by - 16 * G.sO); ctx.stroke();
      ctx.restore();
    }
    var lo = -3, hi = ash ? N : N + 3;
    var playerO = null;
    for (var i2 = lo; i2 < hi; i2++) {
      var inside = i2 >= 0 && i2 < N;
      var sl = inside ? B.ourSlots[i2] : null;
      var A = inside ? this.anim.our[i2] : null;
      var o = { x: G.ox(i2), y: G.yOur, s: G.sO, d: (i2 + 11) * 7 + 3, kind: sl ? sl.kind : 'man', lock: lk };
      if (!rm) o.bob = Math.sin(t * 2 + i2 * 1.3) * 2;
      if (inside) {
        if (sl.kind === 'hrolf') {
          if (hb > 0.02) {
            if (hb > 0.4) {
              // turned round, walking back toward the river: we see their faces
              var k = hb - 0.4;
              ctx.save();
              ctx.globalAlpha = clamp(1.25 - k, 0, 1);
              if (ctx.globalAlpha > 0.02) drawFoeMan(ctx, { x: G.ox(i2) + k * 12 * G.sO, y: G.yOur + (130 + k * 120) * G.sO, s: G.sO * (0.95 + k * 0.2), d: i2 * 3, pal: 'hrolf', guard: 'low', gt: 1 });
              ctx.restore();
              continue;
            }
            o.y += hb * 70 * G.sO; o.s *= 1 + hb * 0.15;
          }
        } else if (!sl.alive) {
          if (A && A.fall > 0 && (A.fall < 2 || A.dead)) { o.fall = A.dead ? Math.min(1, A.fall) : A.fall; o.dir = A.dir; }
          else continue;
        } else if (A && A.refill < 1) {
          o.y += (1 - A.refill) * 40 * G.sO;
        }
        if (sl.kind === 'player') {
          o.x = G.ox(px);
          if (this.thrust) o.thrust = { k: Math.sin(Math.min(1, this.thrust.t / 0.45) * Math.PI), where: this.thrust.where };
          o.y -= (this.heaveKick || 0) * 8 * G.sO;
          if (this.downT !== undefined) { o.fall = Math.min(1, this.downT * 1.2); o.dir = 1; }
          if (this.struck) { o.fall = clamp((this.struck.t - 0.9) * 1.4, 0, 1); o.dir = -1; }
          playerO = o;
          continue;
        }
        if (sl.kind === 'eydis' && this.eydisCharge) {
          var ek = Math.sin(Math.min(1, this.eydisCharge.t / 0.7) * Math.PI);
          o.y -= ek * 60 * G.sO; o.s *= 1 - ek * 0.08;
        }
      } else {
        ctx.globalAlpha = 0.9;
      }
      drawOurMan(ctx, o);
      ctx.globalAlpha = 1;
    }
    if (playerO) {
      // gold mark on the player: glow, then the man, then the tag
      ctx.save();
      var gl = ctx.createRadialGradient(playerO.x, playerO.y - 10 * G.sO, 4, playerO.x, playerO.y - 10 * G.sO, 80 * G.sO);
      gl.addColorStop(0, 'rgba(232,195,106,.45)'); gl.addColorStop(1, 'rgba(232,195,106,0)');
      ctx.fillStyle = gl;
      ctx.fillRect(playerO.x - 90 * G.sO, playerO.y - 100 * G.sO, 180 * G.sO, 200 * G.sO);
      ctx.restore();
      drawOurMan(ctx, playerO);
      ctx.save();
      ctx.strokeStyle = 'rgba(244,213,138,.95)'; ctx.lineWidth = 2.5;
      ctx.beginPath(); ctx.arc(playerO.x - 20 * G.sO, playerO.y + 40 * G.sO + (lk ? -14 * G.sO : 0) + (playerO.bob || 0) * G.sO, (lk ? 58 : 54) * G.sO, Math.PI * 0.75, Math.PI * 1.45); ctx.stroke();
      ctx.restore();
      if (!this.struck) {
        var tagY = Math.min(G.H - 12, playerO.y + 44 * G.sO);
        if (this.promptEl.classList.contains('on') && tagY > this.promptEl.offsetTop - 12) tagY = playerO.y - 95 * G.sO - Math.max(20, 30 * G.sO) - 14;
        this.textTag(ctx, 'YOU', playerO.x, tagY, '#f4d58a', 12);
      }
    }
    // in the collapse, Saxons hack at our broken right end
    if (this.flank && this.flank.length) {
      for (var f = 0; f < this.flank.length; f++) {
        var fl = this.flank[f];
        var fx = G.ox(N - 2.2 - f * 0.9 + (this.B.over ? 0 : Math.sin(t * 1.3 + fl.ph) * 0.15));
        drawFoeMan(ctx, { x: fx, y: G.yOur + 95 * G.sO + (f % 2) * 20 * G.sO, s: G.sO * 0.95, d: fl.d, pal: 'saxon', thrust: Math.max(0, Math.sin(t * 3 + fl.ph)) });
      }
    }
  };

  View.prototype.drawRunners = function (ctx, G, now) {
    if (!this.runners.length) return;
    var t = now / 1000;
    for (var i = 0; i < this.runners.length; i++) {
      var r = this.runners[i];
      var p = r.p;
      var y = lerp(G.yFoe, G.H + 140 * G.sO, Math.min(1, p * 0.85));
      var x = G.fx(r.x) + (p > 0.6 ? (p - 0.6) * r.dir * G.sp * 2.4 : 0);
      var s = lerp(G.sF, G.sO * 1.1, Math.min(1, p));
      ctx.save();
      ctx.globalAlpha = clamp(1.6 - p, 0, 1);
      drawFoeMan(ctx, { x: x, y: y + Math.abs(Math.sin(t * 9 + r.bob)) * -6, s: s, d: r.d, pal: 'saxon', lean: r.dir * 0.12 });
      ctx.restore();
    }
  };

  View.prototype.drawFx = function (ctx, G, texts) {
    for (var i = 0; i < this.fx.length; i++) {
      var f = this.fx[i];
      var k = f.t / f.life;
      if ((f.type === 'text') !== !!texts) continue;
      if (f.type === 'text') {
        var x = f.side === 'foe' ? G.fx(f.slot) : G.ox(this.playerXDraw !== undefined ? this.playerXDraw : f.slot);
        var y = (f.side === 'foe' ? G.yFoe - 205 * G.sF : G.yOur - 95 * G.sO - Math.max(20, 30 * G.sO) - 16) - k * 26;
        ctx.save();
        ctx.globalAlpha = clamp(1.3 - k * 1.3, 0, 1);
        var size = f.big ? 20 : 15;
        ctx.font = '800 ' + size + 'px "Palatino Linotype", Palatino, Georgia, serif';
        ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
        var w = ctx.measureText(f.text).width;
        x = clamp(x, w / 2 + 6, G.W - w / 2 - 6);
        y = Math.max(size, y);
        ctx.lineWidth = 4; ctx.strokeStyle = 'rgba(0,0,0,.75)'; ctx.strokeText(f.text, x, y);
        ctx.fillStyle = f.color; ctx.fillText(f.text, x, y);
        ctx.restore();
        continue;
      }
      var bx = f.side === 'foe' ? G.fx(f.slot) : f.side === 'our' ? G.ox(f.slot) : (G.fx(f.slot) + G.ox(f.slot)) / 2;
      var by = f.side === 'foe' ? G.yFoe - 60 * G.sF : f.side === 'our' ? G.yOur - 70 * G.sO : (G.yFoe + G.yOur) / 2 - 40 * G.sO;
      var px = bx + f.vx * k * G.sp * 0.6, py = by + f.vy * k * G.sp * 0.6;
      if (f.type === 'dust') {
        ctx.fillStyle = 'rgba(150,130,100,' + (0.35 * (1 - k)).toFixed(3) + ')';
        ctx.beginPath(); ctx.arc(px, py, (f.r + k * 0.25) * G.sp, 0, Math.PI * 2); ctx.fill();
      } else if (f.type === 'spark') {
        ctx.fillStyle = 'rgba(255,220,140,' + (1 - k).toFixed(3) + ')';
        ctx.fillRect(px - 1.5, py - 1.5, 3, 3);
      }
    }
  };

  View.prototype.drawShouts = function (ctx, G) {
    for (var i = 0; i < this.shouts.length; i++) {
      var s = this.shouts[i];
      var k = s.t / s.life;
      var x, y;
      if (s.side === 'foe') { x = G.fx(s.slot); y = G.yFoe - 215 * G.sF; }
      else if (s.player) { x = G.ox(this.playerXDraw !== undefined ? this.playerXDraw : s.slot); y = G.yOur - 190 * G.sO; }
      else { x = G.ox(s.slot); y = G.yOur - 160 * G.sO; }
      ctx.save();
      ctx.globalAlpha = clamp(Math.min(k * 6, (1 - k) * 4), 0, 1);
      var size = s.big ? 15 : 12;
      ctx.font = (s.big ? '700 ' : 'italic 600 ') + size + 'px Georgia, serif';
      ctx.textAlign = 'center'; ctx.textBaseline = 'middle';
      var w = ctx.measureText(s.text).width + 14;
      x = clamp(x, w / 2 + 4, G.W - w / 2 - 4);
      y = clamp(y - k * 10, size + 4, G.H - size - 4);
      ctx.fillStyle = s.side === 'foe' ? 'rgba(60,20,16,.82)' : 'rgba(18,16,20,.82)';
      roundRect(ctx, x - w / 2, y - size * 0.85, w, size * 1.7, 6); ctx.fill();
      ctx.fillStyle = s.side === 'foe' ? '#ffc8b0' : s.player ? '#f4d58a' : '#efe4c8';
      ctx.fillText(s.text, x, y + 1);
      ctx.restore();
    }
  };

  /* The Saxon who ends it: he steps out of the press at your right, under your shield. */
  View.prototype.drawStruck = function (ctx, G) {
    var k = clamp((this.struck.t - 0.3) / 0.8, 0, 1);
    var e = ease(k);
    var px = G.ox(this.playerXDraw !== undefined ? this.playerXDraw : this.B.playerSlot);
    var x = px + (1.5 - e * 0.55) * G.sp;
    var y = G.yOur + 175 * G.sO;
    drawFoeMan(ctx, { x: x, y: y, s: G.sO * 1.02, d: 3, pal: 'saxon', lean: -0.18 * e, guard: 'low', gt: 1 });
    // the spear, low, under the rim
    var hx = x - 30 * G.sO, hy = y - 120 * G.sO;
    var tx = lerp(hx - 40 * G.sO, px + 8 * G.sO, e), ty = lerp(hy + 10 * G.sO, G.yOur + 55 * G.sO, e);
    ctx.save();
    ctx.strokeStyle = '#5a4026'; ctx.lineWidth = Math.max(3, 7 * G.sO); ctx.lineCap = 'round';
    ctx.beginPath(); ctx.moveTo(hx + 60 * G.sO, hy - 20 * G.sO); ctx.lineTo(tx, ty); ctx.stroke();
    var ang = Math.atan2(ty - (hy - 20 * G.sO), tx - (hx + 60 * G.sO));
    ctx.translate(tx, ty); ctx.rotate(ang);
    ctx.fillStyle = '#d0d4da';
    ctx.beginPath(); ctx.moveTo(0, -6 * G.sO); ctx.lineTo(26 * G.sO, 0); ctx.lineTo(0, 6 * G.sO); ctx.closePath(); ctx.fill();
    ctx.restore();
    var r = clamp(this.struck.t / 1.4, 0, 1);
    var g = ctx.createRadialGradient(G.W / 2, G.H / 2, Math.min(G.W, G.H) * 0.2, G.W / 2, G.H / 2, Math.max(G.W, G.H) * 0.75);
    g.addColorStop(0, 'rgba(120,10,10,0)'); g.addColorStop(1, 'rgba(120,10,10,' + (0.7 * r).toFixed(3) + ')');
    ctx.fillStyle = g; ctx.fillRect(-20, -20, G.W + 40, G.H + 40);
  };

  /* ======================================================================== 4. API */
  function validResults(cfg) {
    return cfg && cfg.mission === 'ashby_ridge' ? ['betrayed'] : ['win', 'lose'];
  }

  var ShieldWall = {
    MISSIONS: MISSIONS,
    _engine: ENGINE,
    active: null,
    lastResult: null,
    fast: false,        // tests: shorten the view's delays and speeches
    skipIntro: false,   // tests: skip the how-to-play and briefing panels
    timeScale: 1,       // tests: run the battle clock faster
    testTick: null,     // tests: function(view, battle) called after every simulation step

    start: function (config) {
      var cfg = {};
      config = config || {};
      for (var k in config) if (own(config, k)) cfg[k] = config[k];
      if (!MISSIONS[cfg.mission]) {
        if (Game.Debug && Game.Debug.errors) Game.Debug.errors.push('ShieldWall.start: unknown mission "' + cfg.mission + '", using training');
        cfg.mission = 'training';
      }
      var valid = validResults(cfg);
      var auto = Game.Debug && Game.Debug.autoResolve;
      if (auto) {
        var r = valid.indexOf(auto) >= 0 ? auto : valid[0];
        var surv = r === 'betrayed' ? 45 : 0;
        ShieldWall.lastResult = { result: r, survivedSec: surv, auto: true };
        return Promise.resolve({ result: r, survivedSec: surv });
      }
      if (ShieldWall.active) { try { ShieldWall.active.close(validResults(ShieldWall.active.cfg)[0]); } catch (e) { /* ignore */ } }
      return new Promise(function (res) {
        try {
          ShieldWall.active = new View(cfg, res);
        } catch (e) {
          if (Game.Debug && Game.Debug.errors) Game.Debug.errors.push('ShieldWall.start: ' + (e && e.message));
          if (window.console) console.error(e);
          res({ result: valid[0], survivedSec: valid[0] === 'betrayed' ? 30 : 0 });
        }
      });
    },

    /* Test hook: 'heave', 'high', 'low', 'react', 'lock', 'hold', 'together', 'eydis', 'continue'. */
    act: function (name) {
      var v = ShieldWall.active;
      if (!v) return false;
      if (name === 'continue') {
        if (v.coachQ) { v.coachQ.at = 0; v.advanceCoach(); return true; }
        if (v.modal && v.modalAccept) { v.modalAccept(); return true; }
        return false;
      }
      return v.input(name);
    },

    /* Test hook: a snapshot of the running battle. */
    peek: function () {
      var v = ShieldWall.active;
      if (!v) return null;
      var B = v.B;
      var P = B.M.beat;
      return {
        mission: B.id, t: B.t, clock: B.clock, beat: P, toNext: P - (B.clock % P), phase: B.phase, over: B.over, result: B.result,
        prompt: B.prompt ? { kind: B.prompt.kind, guard: B.prompt.guard } : null, waiting: !!v.coachQ, modal: v.modal,
        our: { str: B.our.str, mor: B.our.mor }, foe: { str: B.foe.str, mor: B.foe.mor }, push: B.push, survived: B.survived,
        tutStep: B.tut ? B.tut.step : -1, locked: locked(B), stats: B.stats
      };
    }
  };

  Game.ShieldWall = ShieldWall;
})();
