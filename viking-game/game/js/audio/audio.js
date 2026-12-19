/* The Wolf of Two Bloods — synthesized sound (Game.Audio)
 *
 * Everything here is generated live with the Web Audio API: no sound files.
 *
 *   Game.Audio.init()          create / resume the AudioContext (safe to call many times)
 *   Game.Audio.ambient(name)   crossfade to a looping bed: fire wind sea rain crowd battle night none
 *   Game.Audio.music(name)     crossfade to a generative score: title tension sorrow battle feast ritual none
 *   Game.Audio.sfx(name)       one-shot effect (see sfxList)
 *   Game.Audio.setVolume(0..1) master volume
 *   Game.Audio.mute(bool)      master mute
 *
 * Browsers only allow sound after a user gesture, so the module listens once for the first
 * pointer / key / touch and resumes then. Requests made before that are remembered and start
 * as soon as the context is running. Unknown names are silent no-ops; nothing here throws.
 *
 * Signal graph:
 *   voices -> music bus ----\
 *   beds   -> ambient bus ---+--> master gain -> compressor -> destination
 *   one-shots -> sfx bus ---/          ^
 *   (music + sfx also feed a shared generated-impulse reverb that returns into master)
 */
(function () {
  'use strict';
  window.Game = window.Game || {};
  var G = window.Game;

  var AC = window.AudioContext || window.webkitAudioContext || null;

  var MUSIC = ['title', 'tension', 'sorrow', 'battle', 'feast', 'ritual', 'none'];
  var AMBIENT = ['fire', 'wind', 'sea', 'rain', 'crowd', 'battle', 'night', 'none'];
  var SFX = ['horn', 'sword', 'shield_hit', 'bell', 'door', 'scream', 'heartbeat', 'drum', 'choice', 'toast',
    'boar', 'splash', 'cheer', 'fire_whoosh', 'thunder', 'arrow', 'footstep', 'chain', 'page',
    // interface and combat extras used by other modules
    'ui_click', 'chapter', 'standing_up', 'standing_down', 'quest', 'item', 'oath', 'hit', 'block', 'miss',
    // used by the combat module
    'whoosh', 'parry', 'thud', 'shield_break', 'crowd', 'howl', 'click', 'victory', 'defeat'];

  var ctx = null;
  var nodes = {};            // master, comp, music, amb, sfx, verb, verbIn
  var noise = {};            // white, pink, brown buffers
  var want = { ambient: 'none', music: 'none' };
  var cur = { ambient: null, music: null }; // running beds / tracks
  var vol = 0.7, muted = false, volSet = false, muteSet = false;
  var gestureHooked = false, gestureDone = false;
  var activeVoices = 0;
  var MAX_VOICES = 40;

  function settings() {
    try { return (G.state && G.state.settings) || {}; } catch (e) { return {}; }
  }
  function clamp(v, a, b) { return v < a ? a : (v > b ? b : v); }
  function mtof(m) { return 440 * Math.pow(2, (m - 69) / 12); }
  function rnd(a, b) { return a + Math.random() * (b - a); }
  function chance(p) { return Math.random() < p; }
  function pickOne(arr) { return arr[Math.floor(Math.random() * arr.length)]; }
  function running() { return !!ctx && ctx.state === 'running'; }
  function warn(msg, e) { try { if (window.console) console.warn('[Audio] ' + msg, e || ''); } catch (x) { /* ignore */ } }

  // ------------------------------------------------------------------------ setup
  function makeNoise(kind, secs) {
    var sr = ctx.sampleRate, n = Math.floor(sr * secs);
    var buf = ctx.createBuffer(1, n, sr), d = buf.getChannelData(0), i;
    if (kind === 'white') {
      for (i = 0; i < n; i++) d[i] = Math.random() * 2 - 1;
    } else if (kind === 'pink') {
      var b0 = 0, b1 = 0, b2 = 0, b3 = 0, b4 = 0, b5 = 0, b6 = 0;
      for (i = 0; i < n; i++) {
        var w = Math.random() * 2 - 1;
        b0 = 0.99886 * b0 + w * 0.0555179; b1 = 0.99332 * b1 + w * 0.0750759; b2 = 0.96900 * b2 + w * 0.1538520;
        b3 = 0.86650 * b3 + w * 0.3104856; b4 = 0.55000 * b4 + w * 0.5329522; b5 = -0.7616 * b5 - w * 0.0168980;
        d[i] = (b0 + b1 + b2 + b3 + b4 + b5 + b6 + w * 0.5362) * 0.11; b6 = w * 0.115926;
      }
    } else {
      var last = 0;
      for (i = 0; i < n; i++) { last = (last + 0.02 * (Math.random() * 2 - 1)) / 1.02; d[i] = last * 3.5; }
    }
    // crossfade the loop seam
    var fade = Math.floor(sr * 0.05);
    for (i = 0; i < fade; i++) { var k = i / fade; d[n - fade + i] = d[n - fade + i] * (1 - k) + d[i] * k; }
    return buf;
  }

  function makeImpulse(secs, decay) {
    var sr = ctx.sampleRate, n = Math.floor(sr * secs);
    var buf = ctx.createBuffer(2, n, sr);
    for (var ch = 0; ch < 2; ch++) {
      var d = buf.getChannelData(ch);
      for (var i = 0; i < n; i++) {
        var t = i / n;
        // early reflections thin out into a dark tail
        d[i] = (Math.random() * 2 - 1) * Math.pow(1 - t, decay) * (i < sr * 0.02 ? 0.4 : 1);
      }
    }
    return buf;
  }

  function build() {
    ctx = new AC();
    nodes.comp = ctx.createDynamicsCompressor();
    try {
      nodes.comp.threshold.value = -16; nodes.comp.knee.value = 18; nodes.comp.ratio.value = 4;
      nodes.comp.attack.value = 0.006; nodes.comp.release.value = 0.25;
    } catch (e) { /* older engines */ }
    nodes.master = ctx.createGain();
    nodes.master.gain.value = muted ? 0 : vol;
    nodes.master.connect(nodes.comp);
    nodes.comp.connect(ctx.destination);
    try { nodes.meter = ctx.createAnalyser(); nodes.meter.fftSize = 1024; nodes.comp.connect(nodes.meter); } catch (e) { nodes.meter = null; }

    nodes.music = ctx.createGain(); nodes.music.gain.value = 0.5; nodes.music.connect(nodes.master);
    nodes.amb = ctx.createGain(); nodes.amb.gain.value = 0.55; nodes.amb.connect(nodes.master);
    nodes.sfx = ctx.createGain(); nodes.sfx.gain.value = 0.8; nodes.sfx.connect(nodes.master);

    noise.white = makeNoise('white', 2.5);
    noise.pink = makeNoise('pink', 3);
    noise.brown = makeNoise('brown', 4);

    try {
      nodes.verb = ctx.createConvolver();
      nodes.verb.buffer = makeImpulse(2.8, 2.6);
      nodes.verbIn = ctx.createGain(); nodes.verbIn.gain.value = 1;
      var verbOut = ctx.createGain(); verbOut.gain.value = 0.32;
      nodes.verbIn.connect(nodes.verb); nodes.verb.connect(verbOut); verbOut.connect(nodes.master);
    } catch (e) {
      nodes.verbIn = ctx.createGain(); nodes.verbIn.gain.value = 0; nodes.verbIn.connect(nodes.master);
    }

    if (typeof ctx.onstatechange !== 'undefined') {
      ctx.onstatechange = function () { if (running()) applyWanted(); };
    }
    document.addEventListener('visibilitychange', function () {
      if (!ctx) return;
      try {
        if (document.hidden) { if (ctx.state === 'running') { ctx.suspend(); nodes.hiddenSuspend = true; } }
        else if (nodes.hiddenSuspend) { nodes.hiddenSuspend = false; ctx.resume(); }
      } catch (e) { /* ignore */ }
    });
  }

  function hookGesture() {
    if (gestureHooked) return;
    gestureHooked = true;
    var evs = ['pointerdown', 'keydown', 'touchstart', 'mousedown'];
    var once = function () {
      gestureDone = true;
      for (var i = 0; i < evs.length; i++) window.removeEventListener(evs[i], once, true);
      init();
    };
    for (var i = 0; i < evs.length; i++) window.addEventListener(evs[i], once, true);
  }

  function init() {
    if (!AC) return false;
    try {
      if (!ctx) {
        // Creating the context before any gesture only earns a browser warning and a
        // suspended context, so wait for the first pointer / key press.
        var active = gestureDone || (navigator.userActivation && navigator.userActivation.hasBeenActive);
        if (!active) { hookGesture(); return false; }
        var s = settings();
        if (!volSet && typeof s.volume === 'number') vol = clamp(s.volume, 0, 1);
        if (!muteSet && typeof s.muted !== 'undefined') muted = !!s.muted;
        build();
      }
      if (ctx.state === 'suspended' && (gestureDone || navigator.userActivation && navigator.userActivation.hasBeenActive)) {
        var p = ctx.resume();
        if (p && p.then) p.then(applyWanted, function () { /* ignore */ });
      }
      applyWanted();
      return true;
    } catch (e) {
      warn('init failed', e);
      return false;
    }
  }

  function applyWanted() {
    if (!running()) return;
    if ((cur.ambient ? cur.ambient.name : 'none') !== want.ambient) startAmbient(want.ambient);
    if ((cur.music ? cur.music.name : 'none') !== want.music) startMusic(want.music);
  }

  // ------------------------------------------------------------------------ small building blocks
  function gainNode(v, dest) { var g = ctx.createGain(); g.gain.value = v; if (dest) g.connect(dest); return g; }
  function filt(type, f, q, dest) {
    var b = ctx.createBiquadFilter(); b.type = type; b.frequency.value = f; if (q != null) b.Q.value = q;
    if (dest) b.connect(dest); return b;
  }
  function osc(type, f, dest) { var o = ctx.createOscillator(); o.type = type; o.frequency.value = f; if (dest) o.connect(dest); return o; }
  function noiseSrc(kind, dest, rate) {
    var s = ctx.createBufferSource(); s.buffer = noise[kind] || noise.white; s.loop = true;
    if (rate) s.playbackRate.value = rate;
    s.loopStart = 0; if (dest) s.connect(dest);
    return s;
  }
  // attack / decay envelope on a gain param
  function env(param, t, a, peak, d, end) {
    param.cancelScheduledValues(t);
    param.setValueAtTime(0.0001, t);
    param.linearRampToValueAtTime(peak, t + a);
    param.exponentialRampToValueAtTime(Math.max(0.0001, end || 0.0001), t + a + d);
  }
  function lfo(freq, depth, param, type) {
    var o = osc(type || 'sine', freq), g = gainNode(depth);
    o.connect(g); g.connect(param); o.start();
    return o;
  }
  function voiceCount(n, life) {
    activeVoices += n;
    setTimeout(function () { activeVoices = Math.max(0, activeVoices - n); }, life * 1000 + 50);
  }

  // Karplus-Strong plucked string, rendered once per pitch and cached
  var pluckCache = {};
  function pluckBuffer(freq, bright) {
    var key = Math.round(freq * 10) + ':' + bright;
    if (pluckCache[key]) return pluckCache[key];
    var sr = ctx.sampleRate, dur = clamp(3.2 - freq / 400, 1.2, 3.2), n = Math.floor(sr * dur);
    var N = Math.max(2, Math.round(sr / freq));
    var buf = ctx.createBuffer(1, n, sr), d = buf.getChannelData(0);
    var ring = new Float32Array(N), i, prev = 0;
    for (i = 0; i < N; i++) { var w = Math.random() * 2 - 1; prev = prev * (1 - bright) + w * bright; ring[i] = prev; }
    var decay = clamp(0.9985 - freq / 90000, 0.990, 0.9993), idx = 0, peak = 0.0001;
    for (i = 0; i < n; i++) {
      var a = ring[idx], b = ring[(idx + 1) % N];
      ring[idx] = (a + b) * 0.5 * decay;
      d[i] = a; if (Math.abs(a) > peak) peak = Math.abs(a);
      idx = (idx + 1) % N;
    }
    var fadeN = Math.floor(sr * 0.2), norm = 0.9 / peak;
    for (i = 0; i < n; i++) { d[i] *= norm; if (i > n - fadeN) d[i] *= (n - i) / fadeN; }
    pluckCache[key] = buf;
    return buf;
  }

  // ------------------------------------------------------------------------ instrument voices
  // All voices take (time, dest, ...) and clean themselves up.
  function vPluck(t, dest, midi, vel, opts) {
    opts = opts || {};
    var f = mtof(midi);
    var src = ctx.createBufferSource(); src.buffer = pluckBuffer(f, opts.bright || 0.55);
    var body = filt('lowpass', opts.tone || 3200, 0.7);
    var g = gainNode(vel);
    src.connect(body); body.connect(g); g.connect(dest);
    if (opts.verb && nodes.verbIn) { var s = gainNode(opts.verb); g.connect(s); s.connect(nodes.verbIn); }
    src.start(t);
    var len = opts.len || src.buffer.duration;
    if (len < src.buffer.duration) { g.gain.setValueAtTime(vel, t + len); g.gain.exponentialRampToValueAtTime(0.0001, t + len + 0.25); src.stop(t + len + 0.3); }
    else src.stop(t + src.buffer.duration);
  }
  function vHorn(t, dest, midi, dur, vel, opts) {
    opts = opts || {};
    var f = mtof(midi), out = gainNode(0), lp = filt('lowpass', 300, 2.2, out);
    var o1 = osc('sawtooth', f, lp), o2 = osc('sawtooth', f * 1.004, lp), o3 = osc('triangle', f / 2, lp);
    o2.detune.value = -6;
    // breath: a little noise through the same filter at the attack
    var br = noiseSrc('pink', null), bg = gainNode(0); br.connect(bg); bg.connect(lp);
    bg.gain.setValueAtTime(0, t); bg.gain.linearRampToValueAtTime(0.25, t + 0.08); bg.gain.linearRampToValueAtTime(0.03, t + 0.4);
    // the player scoops up into the note
    var scoop = opts.scoop == null ? 0.97 : opts.scoop;
    [o1, o2].forEach(function (o) { o.frequency.setValueAtTime(f * scoop, t); o.frequency.exponentialRampToValueAtTime(f, t + 0.18); });
    var a = opts.attack || 0.22, rel = opts.release || 0.6;
    lp.frequency.setValueAtTime(260, t); lp.frequency.linearRampToValueAtTime(opts.bright || 1100, t + a + 0.15);
    lp.frequency.linearRampToValueAtTime((opts.bright || 1100) * 0.7, t + dur);
    out.gain.setValueAtTime(0.0001, t); out.gain.linearRampToValueAtTime(vel, t + a);
    out.gain.setValueAtTime(vel * 0.9, t + dur); out.gain.exponentialRampToValueAtTime(0.0001, t + dur + rel);
    // gentle vibrato once the note has settled
    var vib = osc('sine', 4.8), vg = gainNode(0); vib.connect(vg); vg.connect(o1.frequency); vg.connect(o2.frequency);
    vg.gain.setValueAtTime(0, t); vg.gain.linearRampToValueAtTime(f * 0.006, t + 0.7);
    out.connect(dest);
    if (nodes.verbIn) { var s = gainNode(opts.verb == null ? 0.5 : opts.verb); out.connect(s); s.connect(nodes.verbIn); }
    var end = t + dur + rel + 0.05;
    [o1, o2, o3, br, vib].forEach(function (o) { o.start(t); o.stop(end); });
  }
  function vPad(t, dest, midis, dur, vel, opts) {
    opts = opts || {};
    var out = gainNode(0), lp = filt('lowpass', opts.tone || 900, 0.5, out), list = [];
    for (var i = 0; i < midis.length; i++) {
      var f = mtof(midis[i]);
      list.push(osc(opts.wave || 'triangle', f, lp));
      var o = osc('sawtooth', f, null), og = gainNode(0.18); o.detune.value = (i % 2 ? 7 : -7); o.connect(og); og.connect(lp); list.push(o);
    }
    var a = opts.attack || dur * 0.35, r = opts.release || dur * 0.4;
    out.gain.setValueAtTime(0.0001, t); out.gain.linearRampToValueAtTime(vel / Math.sqrt(midis.length), t + a);
    out.gain.setValueAtTime(vel / Math.sqrt(midis.length), t + dur); out.gain.linearRampToValueAtTime(0.0001, t + dur + r);
    out.connect(dest);
    if (nodes.verbIn) { var s = gainNode(opts.verb == null ? 0.6 : opts.verb); out.connect(s); s.connect(nodes.verbIn); }
    list.forEach(function (o) { o.start(t); o.stop(t + dur + r + 0.05); });
  }
  // frame drum: pitched skin thump plus a short slap of noise
  function vDrum(t, dest, vel, opts) {
    opts = opts || {};
    var base = opts.pitch || 92, decay = opts.decay || 0.45;
    var o = osc('sine', base * 2.2), g = gainNode(0);
    o.frequency.setValueAtTime(base * 2.2, t); o.frequency.exponentialRampToValueAtTime(base, t + 0.06);
    o.frequency.exponentialRampToValueAtTime(base * 0.8, t + decay);
    g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(vel, t + 0.004); g.gain.exponentialRampToValueAtTime(0.0001, t + decay);
    o.connect(g); g.connect(dest);
    var n = noiseSrc('white', null), bp = filt('bandpass', opts.skin || 900, 0.9), ng = gainNode(0);
    n.connect(bp); bp.connect(ng); ng.connect(dest);
    ng.gain.setValueAtTime(0.0001, t); ng.gain.linearRampToValueAtTime(vel * (opts.slap || 0.35), t + 0.002); ng.gain.exponentialRampToValueAtTime(0.0001, t + 0.09);
    if (nodes.verbIn && opts.verb) { var s = gainNode(opts.verb); g.connect(s); s.connect(nodes.verbIn); }
    o.start(t); o.stop(t + decay + 0.05); n.start(t, Math.random() * 1.5); n.stop(t + 0.12);
  }
  // rim / hand tap
  function vTak(t, dest, vel, hp) {
    var n = noiseSrc('white', null), f = filt('highpass', hp || 2200, 0.7), g = gainNode(0);
    n.connect(f); f.connect(g); g.connect(dest);
    g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(vel, t + 0.002); g.gain.exponentialRampToValueAtTime(0.0001, t + 0.05);
    n.start(t, Math.random() * 1.5); n.stop(t + 0.07);
  }
  // struck metal / bell: inharmonic partials
  function vBell(t, dest, f, vel, len, partials, verb) {
    var p = partials || [[0.5, 0.6], [1, 1], [1.19, 0.5], [1.56, 0.35], [2, 0.5], [2.74, 0.25], [3.0, 0.2], [4.07, 0.12]];
    var out = gainNode(vel); out.connect(dest);
    if (nodes.verbIn) { var s = gainNode(verb == null ? 0.7 : verb); out.connect(s); s.connect(nodes.verbIn); }
    var nyq = ctx.sampleRate * 0.45;
    for (var i = 0; i < p.length; i++) {
      if (f * p[i][0] > nyq) continue;
      var o = osc('sine', f * p[i][0]), g = gainNode(0);
      var dl = len * (1 - i / (p.length + 2));
      g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(p[i][1], t + 0.004); g.gain.exponentialRampToValueAtTime(0.0001, t + dl);
      o.connect(g); g.connect(out); o.start(t); o.stop(t + dl + 0.05);
    }
  }
  // a short burst of filtered noise with an envelope; returns the filter for sweeps
  function vNoise(t, dest, kind, type, f, q, vel, a, d, offset) {
    var n = noiseSrc(kind, null), fl = filt(type, f, q), g = gainNode(0);
    n.connect(fl); fl.connect(g); g.connect(dest);
    g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(vel, t + a); g.gain.exponentialRampToValueAtTime(0.0001, t + a + d);
    n.start(t, offset == null ? Math.random() * 1.5 : offset); n.stop(t + a + d + 0.05);
    return { f: fl, g: g };
  }
  // a voice-like tone through vowel formants (shouts, chant, screams)
  var VOWELS = { a: [800, 1150, 2900], o: [450, 800, 2830], e: [400, 1700, 2600], u: [325, 700, 2530], ah: [700, 1220, 2600] };
  function vVoice(t, dest, f0, dur, vel, vowel, opts) {
    opts = opts || {};
    var src = osc('sawtooth', f0), sub = osc('triangle', f0, null);
    var fm = VOWELS[vowel] || VOWELS.a, out = gainNode(0);
    var mix = gainNode(1); src.connect(mix); sub.connect(mix);
    for (var i = 0; i < 3; i++) {
      var bp = filt('bandpass', fm[i], [8, 10, 14][i]), bg = gainNode([1, 0.55, 0.22][i]);
      mix.connect(bp); bp.connect(bg); bg.connect(out);
    }
    if (opts.glide) { src.frequency.setValueAtTime(f0, t); src.frequency.linearRampToValueAtTime(f0 * opts.glide, t + dur * 0.4); src.frequency.linearRampToValueAtTime(f0 * (opts.end || 0.85), t + dur); sub.frequency.setValueAtTime(f0, t); sub.frequency.linearRampToValueAtTime(f0 * opts.glide, t + dur * 0.4); sub.frequency.linearRampToValueAtTime(f0 * (opts.end || 0.85), t + dur); }
    var vb = osc('sine', opts.vibRate || 5.5), vg = gainNode(f0 * (opts.vib || 0.02)); vb.connect(vg); vg.connect(src.frequency); vg.connect(sub.frequency);
    var a = opts.attack || 0.05;
    out.gain.setValueAtTime(0.0001, t); out.gain.linearRampToValueAtTime(vel, t + a);
    out.gain.setValueAtTime(vel * 0.8, t + dur * 0.7); out.gain.exponentialRampToValueAtTime(0.0001, t + dur);
    out.connect(dest);
    if (nodes.verbIn && opts.verb) { var s = gainNode(opts.verb); out.connect(s); s.connect(nodes.verbIn); }
    [src, sub, vb].forEach(function (o) { o.start(t); o.stop(t + dur + 0.05); });
  }

  // ------------------------------------------------------------------------ ambient beds
  // Each bed returns { out, stop(fade) }. Sources run continuously; timed events use a
  // look-ahead scheduler so they keep time even when the page is busy.
  function scheduler(fn, every) {
    var next = ctx.currentTime + 0.1, alive = true;
    var id = setInterval(function () {
      if (!alive || !ctx) return;
      var now = ctx.currentTime;
      if (next < now) next = now + 0.05;
      while (next < now + 0.35) { var gap = fn(next); next += (gap || every); }
    }, 90);
    return function () { alive = false; clearInterval(id); };
  }

  var BEDS = {
    fire: function (out) {
      var srcs = [], stops = [];
      // the deep roar of the hearth
      var r = noiseSrc('brown', null), lp = filt('lowpass', 380, 0.6), rg = gainNode(0.9);
      r.connect(lp); lp.connect(rg); rg.connect(out); srcs.push(r);
      srcs.push(lfo(0.23, 0.25, rg.gain));
      // soft hiss of burning wood
      var h = noiseSrc('pink', null), bp = filt('bandpass', 2600, 0.5), hg = gainNode(0.05);
      h.connect(bp); bp.connect(hg); hg.connect(out); srcs.push(h);
      srcs.push(lfo(0.6, 0.025, hg.gain));
      // crackles and pops
      stops.push(scheduler(function (t) {
        var n = chance(0.25) ? 3 : 1;
        for (var i = 0; i < n; i++) {
          var tt = t + i * rnd(0.01, 0.05);
          vNoise(tt, out, 'white', 'bandpass', rnd(1800, 5200), rnd(1, 4), rnd(0.12, 0.45), 0.001, rnd(0.006, 0.03));
        }
        if (chance(0.06)) vNoise(t, out, 'white', 'lowpass', 900, 1, 0.5, 0.002, 0.08); // a log settling
        return rnd(0.04, 0.38);
      }, 0.2));
      return { srcs: srcs, stops: stops };
    },
    wind: function (out) {
      var srcs = [], stops = [];
      for (var i = 0; i < 2; i++) {
        var n = noiseSrc('pink', null, i ? 0.8 : 1), bp = filt('bandpass', i ? 380 : 700, i ? 1.6 : 2.4), g = gainNode(i ? 0.45 : 0.3);
        n.connect(bp); bp.connect(g); g.connect(out); srcs.push(n);
        srcs.push(lfo(i ? 0.071 : 0.113, i ? 220 : 360, bp.frequency));
        srcs.push(lfo(i ? 0.09 : 0.13, i ? 0.25 : 0.2, g.gain));
      }
      // low body
      var b = noiseSrc('brown', null), lp = filt('lowpass', 160, 0.5), bg = gainNode(0.5);
      b.connect(lp); lp.connect(bg); bg.connect(out); srcs.push(b);
      // occasional whistle through timbers
      stops.push(scheduler(function (t) {
        if (chance(0.5)) {
          var v = vNoise(t, out, 'white', 'bandpass', rnd(900, 1500), 22, 0.16, 1.4, 2.2);
          v.f.frequency.setValueAtTime(v.f.frequency.value, t); v.f.frequency.linearRampToValueAtTime(v.f.frequency.value * rnd(1.15, 1.4), t + 1.6);
        }
        return rnd(4, 9);
      }, 6));
      return { srcs: srcs, stops: stops };
    },
    sea: function (out) {
      var srcs = [], stops = [];
      var b = noiseSrc('brown', null), lp = filt('lowpass', 500, 0.5), bg = gainNode(0.5);
      b.connect(lp); lp.connect(bg); bg.connect(out); srcs.push(b);
      srcs.push(lfo(0.06, 0.2, bg.gain));
      // waves: swelling, breaking, drawing back over the shingle
      stops.push(scheduler(function (t) {
        var len = rnd(4.5, 7.5), peak = rnd(0.25, 0.45);
        var w = noiseSrc('pink', null), f = filt('lowpass', 300, 0.7), g = gainNode(0);
        w.connect(f); f.connect(g); g.connect(out);
        g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(peak, t + len * 0.45);
        g.gain.linearRampToValueAtTime(peak * 0.5, t + len * 0.6); g.gain.linearRampToValueAtTime(0.0001, t + len);
        f.frequency.setValueAtTime(300, t); f.frequency.linearRampToValueAtTime(2600, t + len * 0.45); f.frequency.exponentialRampToValueAtTime(500, t + len);
        w.start(t, Math.random() * 2); w.stop(t + len + 0.1);
        // hiss of the backwash
        var h = vNoise(t + len * 0.5, out, 'white', 'highpass', 3000, 0.5, 0.045, len * 0.15, len * 0.4);
        void h;
        return len * rnd(0.55, 0.75);
      }, 5));
      // gulls, now and then
      stops.push(scheduler(function (t) {
        if (chance(0.5)) for (var i = 0; i < 3; i++) {
          var tt = t + i * 0.28, o = osc('triangle', 1500), g = gainNode(0);
          o.frequency.setValueAtTime(1700, tt); o.frequency.exponentialRampToValueAtTime(1100, tt + 0.22);
          g.gain.setValueAtTime(0.0001, tt); g.gain.linearRampToValueAtTime(0.025, tt + 0.03); g.gain.exponentialRampToValueAtTime(0.0001, tt + 0.24);
          o.connect(g); g.connect(out); o.start(tt); o.stop(tt + 0.26);
        }
        return rnd(7, 15);
      }, 10));
      return { srcs: srcs, stops: stops };
    },
    rain: function (out) {
      var srcs = [], stops = [];
      var n = noiseSrc('white', null), hp = filt('highpass', 900, 0.4), lp = filt('lowpass', 7000, 0.4), g = gainNode(0.12);
      n.connect(hp); hp.connect(lp); lp.connect(g); g.connect(out); srcs.push(n);
      srcs.push(lfo(0.05, 0.03, g.gain));
      var p = noiseSrc('pink', null), plp = filt('lowpass', 1400, 0.5), pg = gainNode(0.22);
      p.connect(plp); plp.connect(pg); pg.connect(out); srcs.push(p);
      // heavy drops on thatch and puddles
      stops.push(scheduler(function (t) {
        for (var i = 0; i < 3; i++) {
          var tt = t + rnd(0, 0.08), o = osc('sine', rnd(1800, 4200)), og = gainNode(0);
          o.frequency.setValueAtTime(o.frequency.value, tt); o.frequency.exponentialRampToValueAtTime(o.frequency.value * 0.6, tt + 0.03);
          og.gain.setValueAtTime(0.0001, tt); og.gain.linearRampToValueAtTime(rnd(0.01, 0.035), tt + 0.002); og.gain.exponentialRampToValueAtTime(0.0001, tt + 0.04);
          o.connect(og); og.connect(out); o.start(tt); o.stop(tt + 0.05);
        }
        return rnd(0.05, 0.16);
      }, 0.1));
      // far thunder roll, rare
      stops.push(scheduler(function (t) {
        if (chance(0.35)) { var v = vNoise(t, out, 'brown', 'lowpass', 140, 0.7, 0.5, 0.8, 3.5); void v; }
        return rnd(18, 35);
      }, 25));
      return { srcs: srcs, stops: stops };
    },
    crowd: function (out) {
      var srcs = [], stops = [];
      // murmur: babble shaped by vowel formants that wander
      var formants = [[520, 3], [1100, 4], [2400, 6]];
      var n = noiseSrc('pink', null), mix = gainNode(1);
      n.connect(mix); srcs.push(n);
      for (var i = 0; i < 3; i++) {
        var bp = filt('bandpass', formants[i][0], formants[i][1]), g = gainNode([1.0, 0.5, 0.16][i]);
        mix.connect(bp); bp.connect(g); g.connect(out);
        srcs.push(lfo(0.3 + i * 0.17, formants[i][0] * 0.15, bp.frequency));
        srcs.push(lfo(1.3 + i * 0.7, [0.25, 0.16, 0.06][i], g.gain));
      }
      // individual voices rising out of the noise, laughter, a cup on a board
      stops.push(scheduler(function (t) {
        var r = Math.random();
        if (r < 0.55) vVoice(t, out, rnd(110, 210), rnd(0.25, 0.6), rnd(0.04, 0.08), pickOne(['a', 'o', 'e', 'ah']), { glide: rnd(0.9, 1.15), vib: 0.01 });
        else if (r < 0.75) { for (var k = 0; k < 4; k++) vVoice(t + k * 0.12, out, rnd(200, 280), 0.1, 0.035, 'ah', { vib: 0.01 }); }
        else if (r < 0.9) vNoise(t, out, 'white', 'bandpass', 900, 3, 0.12, 0.001, 0.05);
        else vBell(t, out, rnd(2400, 3200), 0.04, 0.4, [[1, 1], [1.5, 0.4], [2.3, 0.2]], 0.2);
        return rnd(0.2, 0.9);
      }, 0.5));
      return { srcs: srcs, stops: stops };
    },
    battle: function (out) {
      var srcs = [], stops = [];
      var r = noiseSrc('brown', null), lp = filt('lowpass', 260, 0.6), rg = gainNode(0.7);
      r.connect(lp); lp.connect(rg); rg.connect(out); srcs.push(r);
      srcs.push(lfo(0.17, 0.25, rg.gain));
      var m = noiseSrc('pink', null), bp = filt('bandpass', 700, 1.2), mg = gainNode(0.12);
      m.connect(bp); bp.connect(mg); mg.connect(out); srcs.push(m);
      srcs.push(lfo(0.4, 0.05, mg.gain));
      // distant clashes, shield knocks, shouts, horn
      stops.push(scheduler(function (t) {
        var x = Math.random();
        if (x < 0.45) vBell(t, out, rnd(1400, 2600), rnd(0.03, 0.07), rnd(0.3, 0.7), [[1, 1], [2.76, 0.5], [5.4, 0.25], [8.9, 0.1]], 0.6);
        else if (x < 0.7) vDrum(t, out, rnd(0.08, 0.16), { pitch: 70, decay: 0.2, skin: 600, verb: 0.4 });
        else if (x < 0.95) vVoice(t, out, rnd(140, 240), rnd(0.4, 0.9), rnd(0.03, 0.06), pickOne(['a', 'ah', 'o']), { glide: rnd(1.1, 1.4), end: 0.8, verb: 0.6, vib: 0.03 });
        else vHorn(t, out, 45, 1.6, 0.05, { verb: 0.9, bright: 700 });
        return rnd(0.15, 0.7);
      }, 0.4));
      return { srcs: srcs, stops: stops };
    },
    night: function (out) {
      var srcs = [], stops = [];
      var n = noiseSrc('pink', null), bp = filt('bandpass', 420, 0.9), g = gainNode(0.3);
      n.connect(bp); bp.connect(g); g.connect(out); srcs.push(n);
      srcs.push(lfo(0.07, 0.12, g.gain));
      var lo = noiseSrc('brown', null), llp = filt('lowpass', 180, 0.5), lg = gainNode(0.25);
      lo.connect(llp); llp.connect(lg); lg.connect(out); srcs.push(lo);
      srcs.push(lfo(0.05, 120, bp.frequency));
      // crickets: chirp trains at slightly different pitches
      stops.push(scheduler(function (t) {
        var f = pickOne([4300, 4700, 5100]), reps = 3 + Math.floor(Math.random() * 3);
        for (var i = 0; i < reps; i++) {
          var tt = t + i * 0.055, o = osc('sine', f), og = gainNode(0);
          og.gain.setValueAtTime(0.0001, tt); og.gain.linearRampToValueAtTime(0.022, tt + 0.008); og.gain.exponentialRampToValueAtTime(0.0001, tt + 0.04);
          o.connect(og); og.connect(out); o.start(tt); o.stop(tt + 0.05);
        }
        return rnd(0.35, 1.1);
      }, 0.6));
      // an owl, far off
      stops.push(scheduler(function (t) {
        if (chance(0.6)) {
          var hoots = [[0, 0.32], [0.55, 0.16], [0.78, 0.5]];
          for (var i = 0; i < hoots.length; i++) {
            var tt = t + hoots[i][0], o = osc('sine', 390), og = gainNode(0);
            o.frequency.setValueAtTime(400, tt); o.frequency.linearRampToValueAtTime(370, tt + hoots[i][1]);
            og.gain.setValueAtTime(0.0001, tt); og.gain.linearRampToValueAtTime(0.08, tt + 0.05); og.gain.exponentialRampToValueAtTime(0.0001, tt + hoots[i][1]);
            o.connect(og); og.connect(out);
            if (nodes.verbIn) { var s = gainNode(0.6); og.connect(s); s.connect(nodes.verbIn); }
            o.start(tt); o.stop(tt + hoots[i][1] + 0.05);
          }
        }
        return rnd(9, 18);
      }, 12));
      return { srcs: srcs, stops: stops };
    }
  };

  function startAmbient(name) {
    var old = cur.ambient, now = ctx.currentTime;
    if (old) stopBed(old, 2.2);
    cur.ambient = null;
    if (!BEDS[name]) return;
    var out = gainNode(0, nodes.amb);
    var bed;
    try { bed = BEDS[name](out); } catch (e) { warn('ambient ' + name + ' failed', e); return; }
    for (var i = 0; i < bed.srcs.length; i++) { try { bed.srcs[i].start(now); } catch (e) { /* lfo already started */ } }
    out.gain.setValueAtTime(0.0001, now); out.gain.linearRampToValueAtTime(1, now + 2.5);
    cur.ambient = { name: name, out: out, srcs: bed.srcs, stops: bed.stops };
  }
  function stopBed(b, fade) {
    var now = ctx.currentTime;
    try {
      b.out.gain.cancelScheduledValues(now);
      b.out.gain.setValueAtTime(b.out.gain.value, now);
      b.out.gain.linearRampToValueAtTime(0.0001, now + fade);
    } catch (e) { /* ignore */ }
    setTimeout(function () {
      (b.stops || []).forEach(function (s) { try { s(); } catch (e) { /* ignore */ } });
      (b.srcs || []).forEach(function (s) { try { s.stop(); } catch (e) { /* ignore */ } });
      try { b.out.disconnect(); } catch (e) { /* ignore */ }
    }, fade * 1000 + 120);
  }

  // ------------------------------------------------------------------------ music
  // Generative pieces. Each track: tempo (bpm), steps per bar, a start(T) that sets up drones,
  // and a step(T, n, time) called for every eighth note with look-ahead scheduling.
  var SCALES = {
    dorian: [0, 2, 3, 5, 7, 9, 10], aeolian: [0, 2, 3, 5, 7, 8, 10], phrygian: [0, 1, 3, 5, 7, 8, 10],
    mixolydian: [0, 2, 4, 5, 7, 9, 10]
  };
  function deg(root, scale, d) {
    var s = SCALES[scale], o = Math.floor(d / 7), i = ((d % 7) + 7) % 7;
    return root + o * 12 + s[i];
  }
  // a wandering melody that favours steps, leans toward chord tones and rests on phrase ends
  function Melody(lo, hi) { this.d = lo + 2; this.lo = lo; this.hi = hi; }
  Melody.prototype.next = function (chordDegs) {
    var r = Math.random(), step = r < 0.5 ? (chance(0.5) ? 1 : -1) : (r < 0.8 ? (chance(0.5) ? 2 : -2) : (chance(0.5) ? 3 : -4));
    var d = this.d + step;
    if (chordDegs && chance(0.45)) {
      var best = d, bd = 99;
      for (var i = 0; i < chordDegs.length; i++) for (var o = -14; o <= 14; o += 7) {
        var c = chordDegs[i] + o; if (Math.abs(c - d) < bd && c >= this.lo && c <= this.hi) { bd = Math.abs(c - d); best = c; }
      }
      d = best;
    }
    if (d < this.lo) d = this.lo + 1; if (d > this.hi) d = this.hi - 1;
    this.d = d; return d;
  };

  function droneVoice(T, midi, wave, tone, vel, q) {
    var out = gainNode(0), lp = filt('lowpass', tone, q || 1, out);
    var o1 = osc(wave, mtof(midi), lp), o2 = osc(wave, mtof(midi), lp);
    o2.detune.value = 8; o1.detune.value = -5;
    T.srcs.push(o1, o2, lfo(0.05 + Math.random() * 0.05, tone * 0.35, lp.frequency));
    out.connect(T.out);
    T.at(function (t) { out.gain.setValueAtTime(0.0001, t); out.gain.linearRampToValueAtTime(vel, t + 4); });
    return { out: out, lp: lp };
  }

  var TRACKS = {
    // Opening: D dorian, slow, a horn over a drone, lyre answering. The tune of the title screen.
    title: {
      bpm: 68, bar: 8,
      start: function (T) {
        droneVoice(T, 38, 'sawtooth', 260, 0.09);
        droneVoice(T, 45, 'sawtooth', 320, 0.05);
        T.mel = new Melody(7, 18);
        T.prog = [[0, 2, 4], [-1, 1, 3], [0, 2, 4], [3, 5, 7]]; // Dm  C  Dm  G
      },
      step: function (T, n, t) {
        var R = 50, sc = 'dorian', bar = Math.floor(n / 8), s = n % 8, ch = T.prog[bar % 4], beat = T.beat;
        if (s === 0) vPad(t, T.out, ch.map(function (d) { return deg(R, sc, d); }), beat * 8, 0.08, { tone: 800 });
        if (s === 0 || s === 3 || s === 6) vPluck(t, T.out, deg(R - 12, sc, ch[s === 0 ? 0 : (s === 3 ? 1 : 2)]), 0.16, { tone: 1800, verb: 0.3 });
        var phraseBar = bar % 8;
        if (bar % 8 === 0 && s === 0 && bar > 0) vHorn(t, T.out, deg(R - 12, sc, 0), beat * 6, 0.11, { bright: 900 });
        if (bar % 8 === 4 && s === 0) vHorn(t, T.out, deg(R - 12, sc, 4), beat * 4, 0.09, { bright: 900 });
        if (phraseBar >= 1 && phraseBar !== 3 && phraseBar !== 7 && (s % 2 === 0) && chance(s === 0 ? 0.9 : 0.55)) {
          vPluck(t, T.out, deg(R, sc, T.mel.next(ch)), s === 0 ? 0.24 : 0.17, { tone: 3400, verb: 0.45 });
        }
        if ((phraseBar === 3 || phraseBar === 7) && s === 0) vPluck(t, T.out, deg(R, sc, ch[0] + 7), 0.22, { tone: 3000, verb: 0.5 });
        if (s === 0 && bar % 2 === 1) vDrum(t, T.out, 0.12, { pitch: 70, decay: 0.7, verb: 0.4 });
      }
    },
    // Unease: low E phrygian pulse like a slow heartbeat, a rubbing semitone above, very sparse.
    tension: {
      bpm: 62, bar: 8,
      start: function (T) {
        droneVoice(T, 28, 'sawtooth', 150, 0.12);
        droneVoice(T, 40, 'triangle', 400, 0.05);
      },
      step: function (T, n, t) {
        var bar = Math.floor(n / 8), s = n % 8, beat = T.beat;
        if (s === 0) vDrum(t, T.out, 0.2, { pitch: 52, decay: 0.6, slap: 0.15 });
        if (s === 1) vDrum(t, T.out, 0.12, { pitch: 50, decay: 0.5, slap: 0.1 });
        if (s === 4 && bar % 2 === 1) vDrum(t, T.out, 0.07, { pitch: 48, decay: 0.4, slap: 0.1 });
        if (s === 0 && bar % 4 === 2) vPad(t, T.out, [52, 53], beat * 12, 0.06, { tone: 700, attack: beat * 6 }); // E F rub
        if (s === 0 && bar % 4 === 0) vPad(t, T.out, [40, 47], beat * 8, 0.05, { tone: 500 });
        if (chance(0.09)) vPluck(t, T.out, pickOne([64, 65, 67, 70, 71, 76, 77]), 0.12, { tone: 2600, verb: 0.8, bright: 0.4 });
        if (s === 6 && bar % 8 === 7) vHorn(t, T.out, 40, beat * 3, 0.05, { bright: 500, verb: 0.8 });
      }
    },
    // Grief: A aeolian, very slow, pads moving i VI III VII, a falling lyre line, no drums.
    sorrow: {
      bpm: 52, bar: 8,
      start: function (T) {
        droneVoice(T, 33, 'triangle', 300, 0.1);
        T.mel = new Melody(4, 12);
        T.prog = [[0, 2, 4], [-2, 0, 2], [2, 4, 6], [-1, 1, 3]]; // Am F C G
      },
      step: function (T, n, t) {
        var R = 57, sc = 'aeolian', bar = Math.floor(n / 8), s = n % 8, ch = T.prog[bar % 4], beat = T.beat;
        if (s === 0) vPad(t, T.out, ch.map(function (d) { return deg(R - 12, sc, d); }), beat * 8.5, 0.1, { tone: 700, attack: beat * 2.5 });
        if (s === 0) vPluck(t, T.out, deg(R - 24, sc, ch[0]), 0.14, { tone: 900 });
        if (s === 0 || s === 3 || s === 5) {
          if (chance(s === 0 ? 0.95 : 0.6)) {
            var d = T.mel.next(ch);
            if (chance(0.35)) T.mel.d = Math.max(T.mel.lo, T.mel.d - 1); // keep sinking
            vPluck(t, T.out, deg(R, sc, d), 0.2, { tone: 2600, verb: 0.7, bright: 0.45 });
          }
        }
        if (bar % 8 === 6 && s === 0) vHorn(t, T.out, deg(R - 24, sc, 4), beat * 6, 0.05, { bright: 600, verb: 0.9 });
      }
    },
    // War: E aeolian, driving frame drums, a low lyre ostinato and horn calls.
    battle: {
      bpm: 104, bar: 8,
      start: function (T) {
        var d = droneVoice(T, 28, 'sawtooth', 220, 0.13);
        droneVoice(T, 35, 'sawtooth', 300, 0.07);
        T.prog = [0, 0, -2, -1]; // E E C D
        void d;
      },
      step: function (T, n, t) {
        var R = 40, sc = 'aeolian', bar = Math.floor(n / 8), s = n % 8, beat = T.beat;
        var root = T.prog[bar % 4];
        var kick = [1, 0, 0, 1, 1, 0, 1, 0][s], tak = [0, 1, 1, 0, 0, 1, 0, 1][s];
        if (kick) vDrum(t, T.out, s === 0 ? 0.42 : 0.28, { pitch: s === 0 ? 62 : 78, decay: 0.42, verb: 0.15 });
        if (tak) vTak(t, T.out, s % 2 ? 0.06 : 0.04, 1800);
        if (bar % 4 === 3 && s >= 4) vDrum(t, T.out, 0.22, { pitch: 96, decay: 0.2 });
        var ost = [0, 0, 2, 0, 3, 0, 2, 1][s];
        vPluck(t, T.out, deg(R, sc, root + ost), s === 0 ? 0.2 : 0.12, { tone: 1500, bright: 0.7, len: beat * 0.45 });
        if (s === 0 && bar % 4 === 0) vPad(t, T.out, [deg(R, sc, root), deg(R, sc, root + 4), deg(R + 12, sc, root)], beat * 16, 0.07, { tone: 1000, wave: 'sawtooth', attack: beat });
        if (bar % 4 === 1 && s === 0) vHorn(t, T.out, deg(R, sc, 0), beat * 1.6, 0.12, { bright: 1300 });
        if (bar % 4 === 1 && s === 4) vHorn(t, T.out, deg(R, sc, 2), beat * 1.6, 0.12, { bright: 1300 });
        if (bar % 4 === 2 && s === 0) vHorn(t, T.out, deg(R, sc, 4), beat * 3.6, 0.13, { bright: 1500 });
        if (bar % 8 === 7 && s === 0) vHorn(t, T.out, deg(R, sc, 3), beat * 3.6, 0.11, { bright: 1200 });
      }
    },
    // Feasting: G mixolydian in a rolling 6/8, a dancing lyre, bodhran-like drum and a bass string.
    feast: {
      bpm: 118, bar: 6,
      start: function (T) {
        droneVoice(T, 43, 'sawtooth', 380, 0.05);
        droneVoice(T, 50, 'triangle', 600, 0.04);
        T.mel = new Melody(7, 16);
        T.prog = [[0, 2, 4], [-1, 1, 3], [3, 5, 7], [0, 2, 4]]; // G F C G
        T.riff = null;
      },
      step: function (T, n, t) {
        var R = 55, sc = 'mixolydian', bar = Math.floor(n / 6), s = n % 6, ch = T.prog[bar % 4], beat = T.beat;
        if (s === 0) vDrum(t, T.out, 0.3, { pitch: 82, decay: 0.32 });
        if (s === 3) vDrum(t, T.out, 0.2, { pitch: 96, decay: 0.25 });
        if (s === 2 || s === 5) vTak(t, T.out, 0.05, 2400);
        if (s === 0 || s === 3) vPluck(t, T.out, deg(R - 24, sc, s === 0 ? ch[0] : ch[2]), 0.18, { tone: 1100, len: beat * 1.2 });
        // the tune: a two-bar riff that repeats with variations
        if (bar % 2 === 0 && s === 0) {
          T.riff = []; for (var i = 0; i < 12; i++) T.riff.push(chance(0.85) ? T.mel.next(T.prog[(bar + (i >= 6 ? 1 : 0)) % 4]) : null);
          if (bar % 8 === 6) T.riff[11] = 7;
        }
        var idx = (bar % 2) * 6 + s, note = T.riff ? T.riff[idx] : null;
        if (bar % 16 >= 8 && chance(0.2)) note = note == null ? null : note + (chance(0.5) ? 1 : -1);
        if (note != null) vPluck(t, T.out, deg(R, sc, note), s === 0 || s === 3 ? 0.22 : 0.15, { tone: 3600, verb: 0.25, len: beat * 0.6 });
        if (bar % 8 === 4 && s === 0) vPad(t, T.out, ch.map(function (d) { return deg(R, sc, d); }), beat * 6, 0.05, { tone: 1200 });
      }
    },
    // Rite: a throat-sung drone on low C#, heavy slow drum, rattles and a far bell.
    ritual: {
      bpm: 46, bar: 8,
      start: function (T) {
        var chant = droneVoice(T, 25, 'sawtooth', 600, 0.16, 6);
        // formant sweep between "oo" and "ah" for an overtone-singing colour
        var bp = filt('bandpass', 700, 9), bg = gainNode(0.6);
        chant.lp.disconnect(); chant.lp.connect(bp); bp.connect(bg); bg.connect(chant.out);
        var dry = gainNode(0.3); chant.lp.connect(dry); dry.connect(chant.out);
        T.srcs.push(lfo(0.045, 450, bp.frequency));
        droneVoice(T, 37, 'triangle', 500, 0.05);
        droneVoice(T, 44, 'triangle', 500, 0.03);
      },
      step: function (T, n, t) {
        var bar = Math.floor(n / 8), s = n % 8, beat = T.beat;
        if (s === 0) vDrum(t, T.out, 0.45, { pitch: 46, decay: 1.4, slap: 0.2, verb: 0.6 });
        if (s === 4) vDrum(t, T.out, 0.25, { pitch: 50, decay: 1.0, slap: 0.15, verb: 0.6 });
        if (s === 2 || s === 6 || (s === 7 && chance(0.5))) vNoise(t, T.out, 'white', 'highpass', 5000, 0.6, 0.05, 0.01, 0.12);
        if (s === 0 && bar % 2 === 0) vVoice(t, T.out, mtof(49), beat * 7, 0.08, 'o', { attack: beat * 2, vib: 0.008, vibRate: 4, verb: 0.8 });
        if (s === 0 && bar % 4 === 2) vVoice(t, T.out, mtof(56), beat * 6, 0.035, 'u', { attack: beat * 2, vib: 0.008, vibRate: 3.6, verb: 0.9 });
        if (s === 3 && bar % 4 === 3) vBell(t, T.out, mtof(73), 0.05, 5, null, 0.9);
      }
    }
  };

  function startMusic(name) {
    var old = cur.music;
    if (old) stopTrack(old, 2.8);
    cur.music = null;
    var def = TRACKS[name];
    if (!def) return;
    var now = ctx.currentTime;
    var T = { name: name, out: gainNode(0, nodes.music), srcs: [], beat: 60 / def.bpm, timers: [] };
    T.at = function (fn) { fn(now + 0.05); };
    try { def.start(T); } catch (e) { warn('music ' + name + ' failed', e); }
    T.srcs.forEach(function (s) { try { s.start(now + 0.05); } catch (e) { /* already started */ } });
    T.out.gain.setValueAtTime(0.0001, now); T.out.gain.linearRampToValueAtTime(1, now + 3);
    var stepDur = T.beat / 2, n = 0, next = now + 0.15;
    var id = setInterval(function () {
      if (!ctx || T.dead) return;
      var cnow = ctx.currentTime;
      if (next < cnow - 0.5) { next = cnow + 0.05; }  // we were frozen (tab hidden): skip ahead
      while (next < cnow + 0.3) {
        try { def.step(T, n, next); } catch (e) { warn('music step', e); }
        n++; next += stepDur;
      }
    }, 60);
    T.stops = [function () { clearInterval(id); }];
    cur.music = T;
  }
  function stopTrack(T, fade) {
    T.dead = true;
    stopBed(T, fade);
  }

  // ------------------------------------------------------------------------ one-shot effects
  var FX = {
    horn: function (t, o) {
      // a great war horn: two blasts, the second longer, scooping up from below
      vHorn(t, o, 45, 0.9, 0.32, { scoop: 0.9, bright: 1400, verb: 1, release: 0.5 });
      vHorn(t + 1.2, o, 45, 2.2, 0.36, { scoop: 0.88, bright: 1600, verb: 1, release: 1.2 });
      vHorn(t + 1.2, o, 33, 2.2, 0.14, { scoop: 0.9, bright: 600, verb: 0.6, release: 1.2 });
      return 4.5;
    },
    sword: function (t, o) {
      // the hiss of the draw and a ringing edge
      var w = vNoise(t, o, 'white', 'bandpass', 3000, 2, 0.25, 0.04, 0.35);
      w.f.frequency.setValueAtTime(1800, t); w.f.frequency.exponentialRampToValueAtTime(6500, t + 0.3);
      vBell(t + 0.32, o, 1960, 0.14, 1.4, [[1, 1], [1.73, 0.6], [2.64, 0.45], [3.9, 0.3], [5.1, 0.15]], 0.5);
      vNoise(t + 0.32, o, 'white', 'highpass', 4000, 0.7, 0.2, 0.001, 0.05);
      return 2;
    },
    shield_hit: function (t, o) {
      vDrum(t, o, 0.8, { pitch: 70, decay: 0.35, skin: 450, slap: 0.9, verb: 0.3 });
      vNoise(t, o, 'white', 'bandpass', 320, 1.2, 0.6, 0.001, 0.16);
      vNoise(t, o, 'white', 'bandpass', 1800, 2, 0.2, 0.001, 0.05);
      vBell(t, o, 520, 0.05, 0.4, [[1, 1], [2.3, 0.5], [3.7, 0.2]], 0.2); // the iron boss
      return 1;
    },
    bell: function (t, o) {
      vBell(t, o, 196, 0.32, 6, null, 1);
      vBell(t + 2.6, o, 196, 0.26, 5.5, null, 1);
      return 8.5;
    },
    door: function (t, o) {
      // creak of a heavy timber door, then it bangs shut
      var c = osc('sawtooth', 70), bp = filt('bandpass', 900, 6), g = gainNode(0);
      c.frequency.setValueAtTime(55, t); c.frequency.linearRampToValueAtTime(95, t + 0.5); c.frequency.linearRampToValueAtTime(62, t + 0.9); c.frequency.linearRampToValueAtTime(110, t + 1.2);
      var j = osc('square', 31), jg = gainNode(22); j.connect(jg); jg.connect(c.frequency);
      g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(0.16, t + 0.1); g.gain.setValueAtTime(0.16, t + 1.1); g.gain.exponentialRampToValueAtTime(0.0001, t + 1.25);
      c.connect(bp); bp.connect(g); g.connect(o);
      c.start(t); c.stop(t + 1.3); j.start(t); j.stop(t + 1.3);
      vDrum(t + 1.3, o, 0.7, { pitch: 55, decay: 0.5, skin: 300, slap: 0.6, verb: 0.6 });
      vNoise(t + 1.3, o, 'brown', 'lowpass', 500, 0.7, 0.6, 0.002, 0.3);
      vBell(t + 1.32, o, 340, 0.03, 0.5, [[1, 1], [2.5, 0.4]], 0.3); // latch
      return 2.4;
    },
    scream: function (t, o) {
      // a distant cry, softened by distance and reverb
      vVoice(t, o, 520, 1.3, 0.12, 'a', { glide: 1.35, end: 0.7, vib: 0.04, vibRate: 7, verb: 1.2, attack: 0.08 });
      vVoice(t + 0.05, o, 780, 1.1, 0.04, 'e', { glide: 1.25, end: 0.75, vib: 0.05, vibRate: 7.5, verb: 1.2 });
      return 2.2;
    },
    heartbeat: function (t, o) {
      for (var k = 0; k < 2; k++) {
        var tt = t + k * 0.82;
        vDrum(tt, o, 0.7, { pitch: 46, decay: 0.22, skin: 120, slap: 0.1 });
        vDrum(tt + 0.24, o, 0.5, { pitch: 42, decay: 0.25, skin: 120, slap: 0.1 });
      }
      return 1.9;
    },
    drum: function (t, o) { vDrum(t, o, 0.8, { pitch: 64, decay: 0.7, slap: 0.5, verb: 0.6 }); return 1.2; },
    choice: function (t, o) {
      vPluck(t, o, 62, 0.28, { tone: 3000, verb: 0.4 });
      vPluck(t + 0.09, o, 69, 0.24, { tone: 3200, verb: 0.4 });
      return 1.5;
    },
    toast: function (t, o) {
      // horn cups knocking, mead sloshing, a hearty shout
      vBell(t, o, 2650, 0.09, 0.35, [[1, 1], [1.48, 0.5], [2.4, 0.3]], 0.3);
      vBell(t + 0.07, o, 2380, 0.07, 0.3, [[1, 1], [1.52, 0.5], [2.3, 0.3]], 0.3);
      vNoise(t + 0.05, o, 'pink', 'bandpass', 700, 1.5, 0.12, 0.05, 0.3);
      for (var k = 0; k < 6; k++) vVoice(t + 0.25 + Math.random() * 0.1, o, rnd(110, 200), 0.5, 0.05, 'o', { glide: 1.1, end: 0.9, verb: 0.5 });
      return 1.6;
    },
    boar: function (t, o) {
      // rough grunts, then a squeal
      for (var k = 0; k < 3; k++) {
        var tt = t + k * 0.28, g = osc('sawtooth', 85), am = osc('square', 28), amg = gainNode(0.5), out = gainNode(0), lp = filt('lowpass', 600, 2);
        am.connect(amg); amg.connect(out.gain);
        g.frequency.setValueAtTime(95, tt); g.frequency.linearRampToValueAtTime(70, tt + 0.2);
        out.gain.setValueAtTime(0.0001, tt); out.gain.linearRampToValueAtTime(0.4, tt + 0.03); out.gain.exponentialRampToValueAtTime(0.0001, tt + 0.22);
        g.connect(lp); lp.connect(out); out.connect(o);
        g.start(tt); g.stop(tt + 0.25); am.start(tt); am.stop(tt + 0.25);
      }
      vVoice(t + 0.9, o, 700, 0.6, 0.12, 'e', { glide: 1.5, end: 1.1, vib: 0.06, vibRate: 12, verb: 0.4 });
      vNoise(t + 0.9, o, 'white', 'bandpass', 2500, 3, 0.06, 0.05, 0.5);
      return 1.8;
    },
    splash: function (t, o) {
      var a = vNoise(t, o, 'white', 'lowpass', 3500, 0.8, 0.55, 0.005, 0.7);
      a.f.frequency.setValueAtTime(5000, t); a.f.frequency.exponentialRampToValueAtTime(400, t + 0.7);
      vNoise(t, o, 'brown', 'lowpass', 300, 0.8, 0.5, 0.01, 0.35);
      for (var k = 0; k < 7; k++) {
        var tt = t + 0.15 + Math.random() * 0.5, d = osc('sine', rnd(900, 2200)), dg = gainNode(0);
        d.frequency.setValueAtTime(d.frequency.value, tt); d.frequency.exponentialRampToValueAtTime(d.frequency.value * 1.6, tt + 0.05);
        dg.gain.setValueAtTime(0.0001, tt); dg.gain.linearRampToValueAtTime(0.05, tt + 0.003); dg.gain.exponentialRampToValueAtTime(0.0001, tt + 0.06);
        d.connect(dg); dg.connect(o); d.start(tt); d.stop(tt + 0.07);
      }
      return 1.2;
    },
    cheer: function (t, o) {
      var n = vNoise(t, o, 'pink', 'bandpass', 900, 0.8, 0.35, 0.2, 1.6);
      n.f.frequency.setValueAtTime(700, t); n.f.frequency.linearRampToValueAtTime(1200, t + 0.5);
      for (var k = 0; k < 12; k++) {
        vVoice(t + Math.random() * 0.25, o, rnd(120, 320), rnd(0.8, 1.5), rnd(0.03, 0.06), pickOne(['a', 'ah', 'e', 'o']), { glide: rnd(1.1, 1.4), end: rnd(0.8, 1), vib: 0.03, verb: 0.5 });
      }
      for (k = 0; k < 6; k++) vDrum(t + 0.3 + k * 0.18 + Math.random() * 0.05, o, 0.18, { pitch: 80, decay: 0.15, skin: 700 });
      return 2.2;
    },
    fire_whoosh: function (t, o) {
      var a = vNoise(t, o, 'pink', 'bandpass', 300, 1.2, 0.7, 0.35, 1.3);
      a.f.frequency.setValueAtTime(200, t); a.f.frequency.exponentialRampToValueAtTime(2200, t + 0.4); a.f.frequency.exponentialRampToValueAtTime(500, t + 1.6);
      vNoise(t, o, 'brown', 'lowpass', 200, 0.7, 0.6, 0.3, 1.4);
      for (var k = 0; k < 10; k++) vNoise(t + 0.3 + Math.random() * 1.2, o, 'white', 'bandpass', rnd(2000, 5000), 3, rnd(0.1, 0.3), 0.001, 0.02);
      return 2;
    },
    thunder: function (t, o) {
      vNoise(t, o, 'white', 'highpass', 1500, 0.5, 0.35, 0.002, 0.25);       // the crack
      var r = vNoise(t + 0.08, o, 'brown', 'lowpass', 400, 0.8, 1.0, 0.15, 3.8); // the roll
      r.f.frequency.setValueAtTime(600, t + 0.08); r.f.frequency.exponentialRampToValueAtTime(90, t + 3.5);
      var r2 = vNoise(t + 0.9, o, 'brown', 'lowpass', 160, 0.7, 0.7, 0.4, 2.8);
      void r2;
      return 4.5;
    },
    arrow: function (t, o) {
      var w = vNoise(t, o, 'white', 'bandpass', 4000, 4, 0.3, 0.03, 0.28);
      w.f.frequency.setValueAtTime(5200, t); w.f.frequency.exponentialRampToValueAtTime(1400, t + 0.3);
      vDrum(t + 0.32, o, 0.5, { pitch: 140, decay: 0.12, skin: 1200, slap: 0.8 });
      vNoise(t + 0.32, o, 'white', 'bandpass', 600, 2, 0.25, 0.001, 0.08);
      return 0.8;
    },
    footstep: function (t, o) {
      vDrum(t, o, 0.35, { pitch: rnd(60, 75), decay: 0.12, skin: 300, slap: 0.6 });
      vNoise(t, o, 'brown', 'lowpass', 400, 0.8, 0.9, 0.004, 0.1);
      vNoise(t + 0.005, o, 'white', 'bandpass', rnd(2500, 4000), 1, 0.12, 0.002, 0.06);
      return 0.25;
    },
    chain: function (t, o) {
      for (var k = 0; k < 7; k++) {
        var tt = t + k * rnd(0.04, 0.09);
        vBell(tt, o, rnd(2600, 4200), rnd(0.04, 0.08), rnd(0.12, 0.25), [[1, 1], [1.41, 0.6], [2.13, 0.4], [3.3, 0.2]], 0.25);
        vNoise(tt, o, 'white', 'highpass', 5000, 0.7, 0.05, 0.001, 0.02);
      }
      return 1;
    },
    page: function (t, o) {
      for (var k = 0; k < 5; k++) vNoise(t + k * rnd(0.04, 0.09), o, 'white', 'bandpass', rnd(2500, 4500), 1.2, rnd(0.06, 0.14), 0.01, rnd(0.04, 0.1));
      vNoise(t + 0.3, o, 'pink', 'bandpass', 1800, 0.8, 0.06, 0.02, 0.15);
      return 0.8;
    },
    ui_click: function (t, o) {
      vNoise(t, o, 'white', 'bandpass', 1800, 3, 0.25, 0.001, 0.03);
      vPluck(t, o, 81, 0.12, { tone: 4000, len: 0.1 });
      return 0.3;
    },
    chapter: function (t, o) {
      vDrum(t, o, 0.6, { pitch: 50, decay: 1.5, slap: 0.3, verb: 0.8 });
      vHorn(t + 0.05, o, 38, 2.6, 0.2, { scoop: 0.94, bright: 900, verb: 1, release: 1.5 });
      vBell(t + 0.05, o, 147, 0.08, 4, null, 1);
      return 4.5;
    },
    standing_up: function (t, o) {
      vPluck(t, o, 67, 0.24, { tone: 3600, verb: 0.4 });
      vPluck(t + 0.1, o, 71, 0.22, { tone: 3600, verb: 0.4 });
      vPluck(t + 0.2, o, 74, 0.26, { tone: 3800, verb: 0.5 });
      return 1.6;
    },
    standing_down: function (t, o) {
      vPluck(t, o, 64, 0.22, { tone: 2400, verb: 0.5 });
      vPluck(t + 0.14, o, 60, 0.2, { tone: 2000, verb: 0.5 });
      vPluck(t + 0.28, o, 57, 0.18, { tone: 1600, verb: 0.6 });
      return 1.8;
    },
    quest: function (t, o) {
      vPluck(t, o, 62, 0.2, { tone: 3000, verb: 0.5 });
      vPluck(t + 0.12, o, 69, 0.2, { tone: 3000, verb: 0.5 });
      vPluck(t + 0.24, o, 74, 0.24, { tone: 3400, verb: 0.6 });
      vHorn(t + 0.05, o, 50, 1.0, 0.06, { bright: 900, verb: 0.8 });
      return 2;
    },
    item: function (t, o) {
      vBell(t, o, 1320, 0.12, 0.7, [[1, 1], [2.01, 0.4], [3.0, 0.2]], 0.5);
      vBell(t + 0.09, o, 1760, 0.1, 0.8, [[1, 1], [2.01, 0.4], [3.0, 0.2]], 0.5);
      return 1.2;
    },
    oath: function (t, o) {
      vDrum(t, o, 0.5, { pitch: 48, decay: 1.2, slap: 0.2, verb: 0.8 });
      vPad(t, o, [38, 45, 50], 2.4, 0.18, { tone: 700, attack: 0.4, release: 1.4, verb: 0.9 });
      vBell(t + 0.2, o, 294, 0.06, 3, null, 1);
      return 4;
    },
    hit: function (t, o) {
      vNoise(t, o, 'brown', 'lowpass', 600, 0.8, 0.8, 0.002, 0.15);
      vDrum(t, o, 0.6, { pitch: 75, decay: 0.18, skin: 700, slap: 0.7 });
      return 0.5;
    },
    block: function (t, o) {
      vDrum(t, o, 0.7, { pitch: 90, decay: 0.2, skin: 500, slap: 0.8 });
      vBell(t, o, 880, 0.08, 0.35, [[1, 1], [2.4, 0.5], [3.9, 0.3]], 0.3);
      return 0.6;
    },
    miss: function (t, o) {
      var w = vNoise(t, o, 'white', 'bandpass', 1500, 2, 0.25, 0.05, 0.2);
      w.f.frequency.setValueAtTime(800, t); w.f.frequency.exponentialRampToValueAtTime(3200, t + 0.22);
      return 0.5;
    },
    whoosh: function (t, o) {
      // a heavy swing cutting the air, low and long
      var w = vNoise(t, o, 'pink', 'bandpass', 500, 1.4, 0.75, 0.08, 0.32);
      w.f.frequency.setValueAtTime(260, t); w.f.frequency.exponentialRampToValueAtTime(1900, t + 0.3);
      return 0.6;
    },
    parry: function (t, o) {
      // steel meets steel and slides: a bright ring and a short scrape
      vBell(t, o, 2350, 0.16, 0.9, [[1, 1], [1.52, 0.7], [2.41, 0.5], [3.7, 0.25]], 0.5);
      var sc = vNoise(t + 0.01, o, 'white', 'bandpass', 5000, 3, 0.18, 0.002, 0.18);
      sc.f.frequency.setValueAtTime(6000, t); sc.f.frequency.exponentialRampToValueAtTime(2500, t + 0.18);
      return 1.2;
    },
    thud: function (t, o) {
      // a body or a heavy boot hitting packed earth
      vDrum(t, o, 0.8, { pitch: 48, decay: 0.3, skin: 220, slap: 0.4 });
      vNoise(t, o, 'brown', 'lowpass', 260, 0.7, 0.9, 0.003, 0.22);
      return 0.6;
    },
    shield_break: function (t, o) {
      // the boards split: a crack, a splintering crackle and the boss ringing as it drops
      vDrum(t, o, 0.9, { pitch: 65, decay: 0.3, skin: 600, slap: 1, verb: 0.3 });
      vNoise(t, o, 'white', 'highpass', 1800, 0.6, 0.5, 0.001, 0.09);
      for (var k = 0; k < 9; k++) vNoise(t + 0.03 + k * rnd(0.02, 0.05), o, 'white', 'bandpass', rnd(900, 2600), 2.5, rnd(0.15, 0.3), 0.001, rnd(0.02, 0.05));
      vBell(t + 0.35, o, 470, 0.07, 0.7, [[1, 1], [2.3, 0.5], [3.7, 0.2]], 0.3);
      return 1.4;
    },
    crowd: function (t, o) {
      // a ring of onlookers: a rising murmur that swells into a roar
      var n = vNoise(t, o, 'pink', 'bandpass', 600, 0.7, 0.3, 0.25, 1.4);
      n.f.frequency.setValueAtTime(450, t); n.f.frequency.linearRampToValueAtTime(950, t + 0.6);
      for (var k = 0; k < 8; k++) {
        vVoice(t + Math.random() * 0.4, o, rnd(110, 260), rnd(0.6, 1.2), rnd(0.025, 0.05), pickOne(['a', 'ah', 'o', 'e']), { glide: rnd(1.05, 1.3), end: rnd(0.85, 1), vib: 0.03, verb: 0.5 });
      }
      return 1.8;
    },
    howl: function (t, o) {
      // the Wolf's Howl: one rough voice climbing and falling, with the hall answering
      vVoice(t, o, 196, 1.6, 0.11, 'o', { glide: 1.5, end: 0.8, vib: 0.05, verb: 0.9 });
      vVoice(t + 0.05, o, 98, 1.5, 0.06, 'ah', { glide: 1.4, end: 0.85, vib: 0.04, verb: 0.9 });
      for (var k = 0; k < 4; k++) vDrum(t + 0.9 + k * 0.16, o, 0.2, { pitch: 70, decay: 0.15, skin: 500 });
      return 2.4;
    },
    click: function (t, o) {
      vNoise(t, o, 'white', 'bandpass', 2400, 3, 0.18, 0.001, 0.025);
      vDrum(t, o, 0.15, { pitch: 180, decay: 0.05, skin: 1500, slap: 0.4 });
      return 0.2;
    },
    victory: function (t, o) {
      // a horn call and a rising lyre run
      vHorn(t, o, 50, 1.0, 0.22, { scoop: 0.92, bright: 1300, verb: 0.9, release: 0.5 });
      vHorn(t + 0.9, o, 57, 1.6, 0.24, { scoop: 0.94, bright: 1500, verb: 1, release: 1 });
      [62, 66, 69, 74].forEach(function (m, i) { vPluck(t + 0.2 + i * 0.12, o, m, 0.18, { tone: 3600, verb: 0.6 }); });
      vDrum(t, o, 0.5, { pitch: 55, decay: 0.9, slap: 0.3, verb: 0.7 });
      return 3.5;
    },
    defeat: function (t, o) {
      // a low falling horn over a single heavy drum
      vDrum(t, o, 0.6, { pitch: 44, decay: 1.4, slap: 0.2, verb: 0.9 });
      vHorn(t + 0.1, o, 45, 2.4, 0.2, { scoop: 1.04, bright: 700, verb: 1, release: 1.4 });
      [57, 53, 50].forEach(function (m, i) { vPluck(t + 0.4 + i * 0.3, o, m, 0.16, { tone: 1600, verb: 0.7 }); });
      return 4;
    }
  };
  var SFX_COST = { cheer: 14, toast: 9, chain: 8, splash: 9, fire_whoosh: 12, boar: 5, crowd: 10, shield_break: 12, howl: 6, victory: 8 };

  // ------------------------------------------------------------------------ public API
  var Audio = {
    musicList: MUSIC.slice(),
    ambientList: AMBIENT.slice(),
    sfxList: SFX.slice(),

    init: function () { hookGesture(); return init(); },
    unlock: function () { gestureDone = true; return init(); },
    resume: function () { gestureDone = true; return init(); },

    ambient: function (name) {
      try {
        name = AMBIENT.indexOf(name) >= 0 ? name : (name == null ? 'none' : null);
        if (name == null) return;          // unknown: ignore and keep what is playing
        want.ambient = name;
        if (!ctx) { hookGesture(); return; }
        if (running() && (cur.ambient ? cur.ambient.name : 'none') !== name) startAmbient(name);
      } catch (e) { warn('ambient', e); }
    },

    music: function (name) {
      try {
        name = MUSIC.indexOf(name) >= 0 ? name : (name == null ? 'none' : null);
        if (name == null) return;
        want.music = name;
        if (!ctx) { hookGesture(); return; }
        if (running() && (cur.music ? cur.music.name : 'none') !== name) startMusic(name);
      } catch (e) { warn('music', e); }
    },

    sfx: function (name) {
      try {
        if (!FX[name] || !running()) return;
        var cost = SFX_COST[name] || 4;
        if (activeVoices + cost > MAX_VOICES) return;
        var t = ctx.currentTime + 0.01;
        var out = gainNode(1, nodes.sfx);
        var life = FX[name](t, out) || 2;
        voiceCount(cost, life);
        setTimeout(function () { try { out.disconnect(); } catch (e) { /* ignore */ } }, (life + 1) * 1000);
      } catch (e) { warn('sfx ' + name, e); }
    },

    setVolume: function (v) {
      try {
        v = Number(v); if (!isFinite(v)) return;
        vol = clamp(v, 0, 1); volSet = true;
        if (ctx && nodes.master) {
          var now = ctx.currentTime;
          nodes.master.gain.cancelScheduledValues(now);
          nodes.master.gain.setTargetAtTime(muted ? 0 : vol, now, 0.05);
        }
      } catch (e) { warn('setVolume', e); }
    },

    mute: function (m) {
      try {
        muted = m == null ? true : !!m; muteSet = true;
        if (ctx && nodes.master) {
          var now = ctx.currentTime;
          nodes.master.gain.cancelScheduledValues(now);
          nodes.master.gain.setTargetAtTime(muted ? 0 : vol, now, 0.05);
        }
      } catch (e) { warn('mute', e); }
    },
    setMuted: function (m) { Audio.mute(m); },

    applySettings: function (s) {
      if (!s) return;
      if (typeof s.volume === 'number') Audio.setVolume(s.volume);
      if (typeof s.muted !== 'undefined') Audio.mute(!!s.muted);
    },

    // what is wanted / playing, for debug overlays
    status: function () {
      return {
        available: !!AC, context: ctx ? ctx.state : 'none', volume: vol, muted: muted,
        ambient: want.ambient, music: want.music,
        playingAmbient: cur.ambient ? cur.ambient.name : 'none', playingMusic: cur.music ? cur.music.name : 'none'
      };
    },
    // current output loudness (RMS, 0..1) for debug meters
    level: function () {
      try {
        if (!nodes.meter) return 0;
        var a = new Float32Array(nodes.meter.fftSize); nodes.meter.getFloatTimeDomainData(a);
        var s = 0; for (var i = 0; i < a.length; i++) s += a[i] * a[i];
        return Math.sqrt(s / a.length);
      } catch (e) { return 0; }
    },
    stopAll: function () {
      try { Audio.ambient('none'); Audio.music('none'); } catch (e) { /* ignore */ }
    }
  };

  G.Audio = Audio;
  if (AC) hookGesture();
})();
