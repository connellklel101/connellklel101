/*
 * The Wolf of Two Bloods: procedural art (Game.Art)
 * ---------------------------------------------------------------
 * Every background is painted in code with the canvas 2D API. Each scene is
 * a stack of layers: static layers are pre-rendered once per size into
 * offscreen canvases, animated layers (fire, water, torches, clouds, smoke)
 * are drawn every frame. Layers carry a depth so camera moves give parallax.
 *
 * Scene coordinates ("units"): origin at the scene's ground/horizon line in
 * the horizontal centre of the screen, y grows downward. On a landscape
 * screen 900 units always fit vertically; on a tall phone 760 units fit
 * horizontally. Painters receive a view object V with the visible extents
 * (V.L, V.R, V.top, V.bot) and must fill all of it, so any aspect ratio works.
 *
 * Portraits and detail callouts are SVG strings (see the end of the file).
 */
(function () {
  'use strict';

  var G = window.Game = window.Game || {};
  var Art = G.Art = G.Art || {};

  var TAU = Math.PI * 2;
  var PAL = {
    charcoal: '#121014', smoke: '#2a2530', parchment: '#e8dcc0', ember: '#e0702a',
    blood: '#9b1c1c', ice: '#7fa7c9', gold: '#c9a24a'
  };

  // ------------------------------------------------------------------
  // Maths, randomness, noise
  // ------------------------------------------------------------------
  function mulberry(seed) {
    var a = (seed >>> 0) || 1;
    return function () {
      a = (a + 0x6D2B79F5) | 0;
      var t = Math.imul(a ^ (a >>> 15), 1 | a);
      t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
      return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
    };
  }
  function hashStr(s) {
    var h = 2166136261;
    for (var i = 0; i < s.length; i++) { h ^= s.charCodeAt(i); h = Math.imul(h, 16777619); }
    return h >>> 0;
  }
  function clamp(v, a, b) { return v < a ? a : (v > b ? b : v); }
  function lerp(a, b, t) { return a + (b - a) * t; }
  function smooth(t) { return t * t * (3 - 2 * t); }
  function easeInOut(t) { t = clamp(t, 0, 1); return t < 0.5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2; }
  function easeOut(t) { t = clamp(t, 0, 1); return 1 - Math.pow(1 - t, 3); }
  function rr(rnd, a, b) { return a + (b - a) * rnd(); }
  function pick(rnd, arr) { return arr[Math.floor(rnd() * arr.length) % arr.length]; }

  // 1D value noise with smooth interpolation, wraps every 512 units of input.
  function makeNoise(seed) {
    var r = mulberry(seed), tbl = new Float32Array(512);
    for (var i = 0; i < 512; i++) tbl[i] = r();
    return function (x) {
      var xi = Math.floor(x), f = x - xi;
      var a = tbl[((xi % 512) + 512) % 512], b = tbl[(((xi + 1) % 512) + 512) % 512];
      return lerp(a, b, smooth(f));
    };
  }
  function fbm(n, x, oct) {
    var s = 0, amp = 0.5, tot = 0, f = 1;
    oct = oct || 4;
    for (var i = 0; i < oct; i++) { s += n(x * f + i * 37.1) * amp; tot += amp; amp *= 0.5; f *= 2.03; }
    return s / tot;
  }
  // cheap time-varying flicker in 0..1 from a few sines
  function flick(t, ph) {
    return 0.5 + 0.22 * Math.sin(t * 7.3 + ph) + 0.16 * Math.sin(t * 13.1 + ph * 2.1) + 0.12 * Math.sin(t * 23.7 + ph * 3.7);
  }

  // ------------------------------------------------------------------
  // Colour helpers
  // ------------------------------------------------------------------
  var colCache = {};
  function rgbOf(c) {
    if (colCache[c]) return colCache[c];
    var r = 0, g = 0, b = 0;
    if (c.charAt(0) === '#') {
      var h = c.slice(1);
      if (h.length === 3) h = h[0] + h[0] + h[1] + h[1] + h[2] + h[2];
      r = parseInt(h.slice(0, 2), 16); g = parseInt(h.slice(2, 4), 16); b = parseInt(h.slice(4, 6), 16);
    } else {
      var m = c.match(/[\d.]+/g);
      if (m) { r = +m[0]; g = +m[1]; b = +m[2]; }
    }
    return (colCache[c] = [r, g, b]);
  }
  function rgba(c, a) { var v = rgbOf(c); return 'rgba(' + v[0] + ',' + v[1] + ',' + v[2] + ',' + (+a).toFixed(3) + ')'; }
  function mix(c1, c2, t) {
    var a = rgbOf(c1), b = rgbOf(c2);
    return 'rgb(' + Math.round(lerp(a[0], b[0], t)) + ',' + Math.round(lerp(a[1], b[1], t)) + ',' + Math.round(lerp(a[2], b[2], t)) + ')';
  }
  function hexMix(c1, c2, t) {
    var a = rgbOf(c1), b = rgbOf(c2);
    function h(v) { v = Math.round(v); return (v < 16 ? '0' : '') + v.toString(16); }
    return '#' + h(lerp(a[0], b[0], t)) + h(lerp(a[1], b[1], t)) + h(lerp(a[2], b[2], t));
  }

  // ------------------------------------------------------------------
  // Canvas helpers
  // ------------------------------------------------------------------
  function makeCanvas(w, h) {
    var c = document.createElement('canvas');
    c.width = Math.max(1, Math.round(w)); c.height = Math.max(1, Math.round(h));
    return c;
  }
  function lg(ctx, x0, y0, x1, y1, stops) {
    var g = ctx.createLinearGradient(x0, y0, x1, y1);
    for (var i = 0; i < stops.length; i++) g.addColorStop(stops[i][0], stops[i][1]);
    return g;
  }
  function rg(ctx, x, y, r0, r1, stops, x1, y1) {
    var g = ctx.createRadialGradient(x, y, r0, x1 == null ? x : x1, y1 == null ? y : y1, r1);
    for (var i = 0; i < stops.length; i++) g.addColorStop(stops[i][0], stops[i][1]);
    return g;
  }
  function fullRect(ctx, V, fill) {
    ctx.fillStyle = fill;
    ctx.fillRect(V.L - 60, V.top - 60, (V.R - V.L) + 120, (V.bot - V.top) + 120);
  }
  function vGrad(ctx, V, y0, y1, stops) {
    fullRect(ctx, V, lg(ctx, 0, y0, 0, y1, stops));
  }
  function poly(ctx, pts) {
    ctx.beginPath(); ctx.moveTo(pts[0], pts[1]);
    for (var i = 2; i < pts.length; i += 2) ctx.lineTo(pts[i], pts[i + 1]);
    ctx.closePath();
  }
  function ellipse(ctx, x, y, rx, ry, rot) {
    ctx.beginPath(); ctx.ellipse(x, y, Math.abs(rx), Math.abs(ry), rot || 0, 0, TAU);
  }
  function circle(ctx, x, y, r) { ctx.beginPath(); ctx.arc(x, y, Math.abs(r), 0, TAU); }
  function line(ctx, x0, y0, x1, y1) { ctx.beginPath(); ctx.moveTo(x0, y0); ctx.lineTo(x1, y1); ctx.stroke(); }

  function glow(ctx, x, y, r, col, a, additive) {
    if (r <= 0 || a <= 0) return;
    var prev = ctx.globalCompositeOperation;
    if (additive) ctx.globalCompositeOperation = 'lighter';
    ctx.fillStyle = rg(ctx, x, y, 0, r, [[0, rgba(col, a)], [0.35, rgba(col, a * 0.45)], [1, rgba(col, 0)]]);
    ctx.fillRect(x - r, y - r, r * 2, r * 2);
    ctx.globalCompositeOperation = prev;
  }

  // Cached soft sprites (independent of view size)
  var spriteCache = {};
  function dotSprite(col) {
    var k = 'dot' + col;
    if (spriteCache[k]) return spriteCache[k];
    var c = makeCanvas(64, 64), x = c.getContext('2d');
    x.fillStyle = rg(x, 32, 32, 0, 32, [[0, rgba(col, 1)], [0.18, rgba(col, 0.85)], [0.45, rgba(col, 0.25)], [1, rgba(col, 0)]]);
    x.fillRect(0, 0, 64, 64);
    return (spriteCache[k] = c);
  }
  function puffSprite(col, seed) {
    var k = 'puff' + col + seed;
    if (spriteCache[k]) return spriteCache[k];
    var c = makeCanvas(128, 128), x = c.getContext('2d'), r = mulberry(seed);
    for (var i = 0; i < 9; i++) {
      var px = 64 + rr(r, -22, 22), py = 64 + rr(r, -18, 18), pr = rr(r, 22, 40);
      x.fillStyle = rg(x, px, py, 0, pr, [[0, rgba(col, 0.32)], [0.6, rgba(col, 0.14)], [1, rgba(col, 0)]]);
      x.fillRect(0, 0, 128, 128);
    }
    return (spriteCache[k] = c);
  }
  // A flame tongue: teardrop with a hot core. kind: 'outer' | 'mid' | 'core'
  function flameSprite(kind) {
    var k = 'flame' + kind;
    if (spriteCache[k]) return spriteCache[k];
    var c = makeCanvas(64, 160), x = c.getContext('2d');
    var cols = kind === 'core' ? ['#fffbe0', '#ffe27a', '#ffb43a'] :
      kind === 'mid' ? ['#ffe08a', '#ff9a2a', '#e0501a'] : ['#ffb040', '#e0501a', '#8a1a08'];
    x.beginPath();
    x.moveTo(32, 2);
    x.bezierCurveTo(40, 40, 62, 82, 60, 118);
    x.bezierCurveTo(58, 146, 44, 158, 32, 158);
    x.bezierCurveTo(20, 158, 6, 146, 4, 118);
    x.bezierCurveTo(2, 82, 24, 40, 32, 2);
    x.closePath();
    x.fillStyle = lg(x, 0, 158, 0, 0, [[0, cols[0]], [0.35, cols[1]], [0.75, rgba(cols[2], 0.75)], [1, rgba(cols[2], 0)]]);
    x.fill();
    // soften with an inner glow
    x.globalCompositeOperation = 'source-atop';
    x.fillStyle = rg(x, 32, 128, 0, 60, [[0, 'rgba(255,255,220,0.35)'], [1, 'rgba(255,255,220,0)']]);
    x.fillRect(0, 0, 64, 160);
    return (spriteCache[k] = c);
  }
  // Wide soft ellipse used for fog banks and mist.
  function fogSprite(col) {
    var k = 'fog' + col;
    if (spriteCache[k]) return spriteCache[k];
    var c = makeCanvas(256, 96), x = c.getContext('2d');
    x.save(); x.translate(128, 48); x.scale(1, 0.36);
    x.fillStyle = rg(x, 0, 0, 0, 128, [[0, rgba(col, 0.9)], [0.5, rgba(col, 0.45)], [1, rgba(col, 0)]]);
    x.fillRect(-128, -134, 256, 268);
    x.restore();
    return (spriteCache[k] = c);
  }
  var grainTile = null;
  function getGrain() {
    if (grainTile) return grainTile;
    var c = makeCanvas(160, 160), x = c.getContext('2d');
    var img = x.createImageData(160, 160), d = img.data, r = mulberry(99);
    for (var i = 0; i < d.length; i += 4) {
      var v = Math.floor(r() * 255);
      d[i] = d[i + 1] = d[i + 2] = v; d[i + 3] = Math.floor(r() * 40);
    }
    x.putImageData(img, 0, 0);
    return (grainTile = c);
  }

  // Draws a sprite centred at (x,y) with size (w,h) in current units.
  function spr(ctx, img, x, y, w, h) { ctx.drawImage(img, x - w / 2, y - h / 2, w, h); }

  // ------------------------------------------------------------------
  // Painting primitives (all in scene units)
  // ------------------------------------------------------------------
  function stars(ctx, V, rnd, n, yMax, o) {
    o = o || {};
    var count = Math.round(n * (V.R - V.L) / 1600 * Math.max(1, (yMax - V.top) / 600));
    var col = o.col || '#e4ecff';
    for (var i = 0; i < count; i++) {
      var x = rr(rnd, V.L, V.R);
      var y = V.top + (yMax - V.top) * Math.pow(rnd(), o.bias || 1.3);
      var s = Math.pow(rnd(), 3) * 1.9 + 0.45;
      var fade = 1 - clamp((y - V.top) / (yMax - V.top), 0, 1) * 0.75;
      var a = rr(rnd, 0.35, 1) * fade * (o.a || 1);
      ctx.fillStyle = rgba(col, a);
      ctx.beginPath(); ctx.arc(x, y, s * 0.6, 0, TAU); ctx.fill();
      if (s > 1.7 && rnd() < 0.5) glow(ctx, x, y, s * 6, col, a * 0.35);
    }
  }
  // returns an array of twinkling stars for an animated layer
  function makeTwinkles(rnd, V, n, yMax) {
    var arr = [];
    for (var i = 0; i < n; i++) arr.push({ x: rr(rnd, V.L, V.R), y: V.top + (yMax - V.top) * Math.pow(rnd(), 1.5), s: rr(rnd, 0.8, 1.9), ph: rnd() * TAU, sp: rr(rnd, 0.8, 2.6) });
    return arr;
  }
  function drawTwinkles(ctx, arr, t, col) {
    var sp = dotSprite(col || '#eef3ff');
    for (var i = 0; i < arr.length; i++) {
      var s = arr[i], a = 0.5 + 0.5 * Math.sin(t * s.sp + s.ph);
      ctx.globalAlpha = a * 0.9;
      spr(ctx, sp, s.x, s.y, s.s * 7, s.s * 7);
    }
    ctx.globalAlpha = 1;
  }

  function moon(ctx, x, y, r, o) {
    o = o || {};
    var halo = o.halo || '#8fb0d8';
    glow(ctx, x, y, r * 10, halo, 0.16 * (o.haloA || 1));
    glow(ctx, x, y, r * 3.4, '#d6e4ff', 0.32 * (o.haloA || 1));
    ctx.fillStyle = rg(ctx, x - r * 0.3, y - r * 0.3, r * 0.1, r * 1.05, [[0, '#fffdf0'], [0.7, '#ece7d2'], [1, '#c9c6b8']]);
    circle(ctx, x, y, r); ctx.fill();
    ctx.save(); circle(ctx, x, y, r); ctx.clip();
    var mr = mulberry(7);
    for (var i = 0; i < 7; i++) {
      ctx.fillStyle = 'rgba(140,140,128,' + rr(mr, 0.10, 0.22).toFixed(2) + ')';
      ellipse(ctx, x + rr(mr, -0.6, 0.5) * r, y + rr(mr, -0.5, 0.6) * r, rr(mr, 0.12, 0.32) * r, rr(mr, 0.1, 0.25) * r, mr() * 3); ctx.fill();
    }
    if (o.phase) { // crescent shadow
      ctx.fillStyle = 'rgba(10,14,30,0.85)';
      circle(ctx, x + r * o.phase, y - r * 0.1, r * 1.02); ctx.fill();
    }
    ctx.restore();
  }

  function sun(ctx, x, y, r, col, a) {
    glow(ctx, x, y, r * 14, col, 0.22 * (a || 1), true);
    glow(ctx, x, y, r * 4, '#fff1c8', 0.5 * (a || 1), true);
    ctx.fillStyle = rgba('#fff8e4', 0.95 * (a || 1)); circle(ctx, x, y, r); ctx.fill();
  }

  // Soft cloud made of overlapping radial puffs. lit: colour of the light edge, ldy: light offset
  function cloud(ctx, rnd, cx, cy, w, h, col, a, lit, litA, ldx, ldy) {
    var n = Math.round(8 + w / 26);
    var puffs = [];
    for (var i = 0; i < n; i++) {
      var u = rr(rnd, -0.5, 0.5);
      var hump = 1 - Math.abs(u) * 1.5;
      puffs.push({ x: cx + u * w, y: cy + rr(rnd, -0.35, 0.25) * h * hump - hump * h * 0.15, r: rr(rnd, 0.35, 0.65) * h * (0.6 + hump * 0.6) });
    }
    for (i = 0; i < puffs.length; i++) {
      var p = puffs[i];
      ctx.fillStyle = rg(ctx, p.x, p.y, 0, p.r, [[0, rgba(col, a)], [0.55, rgba(col, a * 0.7)], [1, rgba(col, 0)]]);
      ctx.fillRect(p.x - p.r, p.y - p.r, p.r * 2, p.r * 2);
    }
    if (lit) {
      for (i = 0; i < puffs.length; i++) {
        p = puffs[i];
        var lx = p.x + (ldx || 0) * p.r * 0.35, ly = p.y + (ldy == null ? -0.35 : ldy) * p.r;
        ctx.fillStyle = rg(ctx, lx, ly, 0, p.r * 0.75, [[0, rgba(lit, litA || 0.25)], [1, rgba(lit, 0)]]);
        ctx.fillRect(lx - p.r, ly - p.r, p.r * 2, p.r * 2);
      }
    }
  }
  // Cloud rendered into a sprite for drifting animation
  function cloudSprite(V, pr, w, h, seed, col, a, lit, litA, ldx, ldy) {
    var sc = V.S * pr;
    var c = makeCanvas(w * 1.3 * sc, h * 2.2 * sc), x = c.getContext('2d');
    x.setTransform(sc, 0, 0, sc, c.width / 2, c.height / 2);
    cloud(x, mulberry(seed), 0, 0, w, h, col, a, lit, litA, ldx, ldy);
    return { c: c, w: w * 1.3, h: h * 2.2 };
  }

  function makeRidge(seed, y, amp, scale, oct) {
    var n = makeNoise(seed);
    return function (x) { return y - amp * fbm(n, x / scale + 50, oct || 4); };
  }
  function ridgeFill(ctx, V, f, fill, step) {
    step = step || 6;
    ctx.beginPath(); ctx.moveTo(V.L - 60, V.bot + 60);
    for (var x = V.L - 60; x <= V.R + 60; x += step) ctx.lineTo(x, f(x));
    ctx.lineTo(V.R + 60, V.bot + 60); ctx.closePath();
    ctx.fillStyle = fill; ctx.fill();
  }
  // rim light along a ridge
  function ridgeRim(ctx, V, f, col, a, wdt) {
    ctx.beginPath();
    for (var x = V.L - 60; x <= V.R + 60; x += 6) { if (x === V.L - 60) ctx.moveTo(x, f(x)); else ctx.lineTo(x, f(x)); }
    ctx.strokeStyle = rgba(col, a); ctx.lineWidth = wdt || 1.5; ctx.stroke();
  }

  // --- Trees -------------------------------------------------------
  function pinePath(ctx, x, y, h, rnd) {
    var w = h * 0.3, tiers = 7, pts = [];
    var trunkW = h * 0.03;
    pts.push(x - trunkW, y, x - trunkW, y - h * 0.1);
    var left = [], right = [];
    for (var i = 0; i < tiers; i++) {
      var f = i / tiers;
      var ty = y - h * 0.1 - (h * 0.86) * f;
      var tw = w * (1 - f * 0.88) * rr(rnd, 0.82, 1.12);
      var inner = tw * 0.35;
      left.push([x - tw, ty + h * 0.02], [x - inner, ty - h * 0.07]);
      right.push([x + tw * rr(rnd, 0.85, 1.1), ty + h * 0.02], [x + inner, ty - h * 0.07]);
    }
    ctx.beginPath(); ctx.moveTo(x - trunkW, y); ctx.lineTo(x - trunkW, y - h * 0.1);
    for (i = 0; i < left.length; i++) ctx.lineTo(left[i][0], left[i][1]);
    ctx.lineTo(x, y - h);
    for (i = right.length - 1; i >= 0; i--) { ctx.lineTo(right[i][0], right[i][1] + (i % 2 ? 0 : 0)); }
    ctx.lineTo(x + trunkW, y - h * 0.1); ctx.lineTo(x + trunkW, y); ctx.closePath();
  }
  function pine(ctx, x, y, h, col, rnd, snow, snowCol) {
    var seed = rnd();
    if (snow) {
      var r1 = mulberry(Math.floor(seed * 1e9));
      ctx.fillStyle = snowCol || '#dfe7f2'; pinePath(ctx, x, y - h * 0.025, h, r1); ctx.fill();
    }
    var r2 = mulberry(Math.floor(seed * 1e9));
    ctx.fillStyle = col; pinePath(ctx, x, y + (snow ? h * 0.012 : 0), h, r2); ctx.fill();
  }
  function pineRow(ctx, V, rnd, y, hMin, hMax, gap, col, snow, snowCol, yJit) {
    for (var x = V.L - 40; x < V.R + 40; x += gap * rr(rnd, 0.5, 1.2)) {
      pine(ctx, x, y + rr(rnd, 0, yJit || 0), rr(rnd, hMin, hMax), col, rnd, snow, snowCol);
    }
  }
  function branch(ctx, rnd, x, y, len, ang, w, depth, col, snow) {
    var x2 = x + Math.cos(ang) * len, y2 = y + Math.sin(ang) * len;
    var mx = (x + x2) / 2 + rr(rnd, -0.12, 0.12) * len, my = (y + y2) / 2 + rr(rnd, -0.12, 0.12) * len;
    ctx.strokeStyle = col; ctx.lineWidth = w; ctx.lineCap = 'round';
    ctx.beginPath(); ctx.moveTo(x, y); ctx.quadraticCurveTo(mx, my, x2, y2); ctx.stroke();
    if (snow && w > 0.8) {
      var horiz = Math.abs(Math.cos(ang));
      if (horiz > 0.35) {
        ctx.strokeStyle = snow; ctx.lineWidth = Math.min(w * 0.4, 5) * horiz;
        ctx.beginPath(); ctx.moveTo(x, y - w * 0.45); ctx.quadraticCurveTo(mx, my - w * 0.5, x2, y2 - w * 0.35); ctx.stroke();
      }
    }
    if (depth <= 0 || len < 3) return;
    var kids = rnd() < 0.35 ? 3 : 2;
    for (var i = 0; i < kids; i++) {
      var na = ang + (i - (kids - 1) / 2) * rr(rnd, 0.35, 0.7) + rr(rnd, -0.18, 0.18);
      na = na * 0.88 + (-Math.PI / 2) * 0.12; // tend upward
      branch(ctx, rnd, x2, y2, len * rr(rnd, 0.62, 0.8), na, w * 0.66, depth - 1, col, snow);
    }
  }
  function bareTree(ctx, rnd, x, y, h, col, snow, depth) {
    branch(ctx, rnd, x, y, h * 0.32, -Math.PI / 2 + rr(rnd, -0.12, 0.12), h * 0.05, depth || 7, col, snow);
  }
  function leafyTree(ctx, rnd, x, y, h, dark, light, trunk) {
    ctx.fillStyle = trunk || '#2b2018';
    poly(ctx, [x - h * 0.035, y, x + h * 0.035, y, x + h * 0.02, y - h * 0.55, x - h * 0.02, y - h * 0.55]); ctx.fill();
    var n = 14;
    for (var i = 0; i < n; i++) {
      var a = rnd() * TAU, d = Math.sqrt(rnd()) * h * 0.26;
      var px = x + Math.cos(a) * d * 1.15, py = y - h * 0.62 + Math.sin(a) * d * 0.85, pr = rr(rnd, 0.12, 0.2) * h;
      ctx.fillStyle = rg(ctx, px - pr * 0.4, py - pr * 0.4, pr * 0.1, pr, [[0, light], [1, dark]]);
      circle(ctx, px, py, pr); ctx.fill();
    }
  }
  // massive gnarled tree trunk with thick limbs (sacred grove)
  function ancientTree(ctx, rnd, x, y, h, col, snow, lit, litA) {
    var tw = h * 0.16;
    ctx.fillStyle = col;
    ctx.beginPath();
    ctx.moveTo(x - tw * 1.6, y + 4);
    ctx.bezierCurveTo(x - tw * 0.9, y - h * 0.05, x - tw * 0.6, y - h * 0.2, x - tw * 0.55, y - h * 0.45);
    ctx.lineTo(x + tw * 0.5, y - h * 0.45);
    ctx.bezierCurveTo(x + tw * 0.6, y - h * 0.2, x + tw * 0.9, y - h * 0.05, x + tw * 1.7, y + 4);
    ctx.closePath(); ctx.fill();
    // bark ridges
    ctx.strokeStyle = 'rgba(0,0,0,0.35)'; ctx.lineWidth = 2;
    for (var i = 0; i < 7; i++) {
      var bx = x + rr(rnd, -0.45, 0.45) * tw;
      ctx.beginPath(); ctx.moveTo(bx, y); ctx.bezierCurveTo(bx + rr(rnd, -8, 8), y - h * 0.15, bx + rr(rnd, -10, 10), y - h * 0.3, bx + rr(rnd, -6, 6), y - h * 0.44); ctx.stroke();
    }
    if (lit) {
      ctx.fillStyle = lg(ctx, x - tw, 0, x + tw, 0, [[0, rgba(lit, 0)], [0.6, rgba(lit, 0)], [1, rgba(lit, litA || 0.25)]]);
      ctx.beginPath(); ctx.moveTo(x, y); ctx.lineTo(x + tw * 1.7, y + 4); ctx.bezierCurveTo(x + tw * 0.9, y - h * 0.05, x + tw * 0.6, y - h * 0.2, x + tw * 0.5, y - h * 0.45); ctx.lineTo(x, y - h * 0.45); ctx.fill();
    }
    // limbs
    var limbs = 5;
    for (i = 0; i < limbs; i++) {
      var ang = -Math.PI / 2 + (i - (limbs - 1) / 2) * 0.42 + rr(rnd, -0.1, 0.1);
      branch(ctx, rnd, x + (i - 2) * tw * 0.18, y - h * 0.42, h * rr(rnd, 0.22, 0.3), ang, tw * 0.5, 5, col, snow);
    }
  }

  // --- Ground details ------------------------------------------------
  function grass(ctx, rnd, x0, x1, y, h, col, n) {
    ctx.strokeStyle = col; ctx.lineWidth = 1.2; ctx.lineCap = 'round';
    ctx.beginPath();
    for (var i = 0; i < n; i++) {
      var x = rr(rnd, x0, x1), hh = rr(rnd, 0.4, 1) * h, lean = rr(rnd, -0.4, 0.4) * hh;
      var yy = y + rr(rnd, -2, 2);
      ctx.moveTo(x, yy); ctx.quadraticCurveTo(x + lean * 0.3, yy - hh * 0.6, x + lean, yy - hh);
    }
    ctx.stroke();
  }
  function rock(ctx, rnd, x, y, w, h, col, lit) {
    var n = 7, pts = [];
    for (var i = 0; i < n; i++) {
      var a = Math.PI + (i / (n - 1)) * Math.PI;
      pts.push(x + Math.cos(a) * w * rr(rnd, 0.8, 1.05), y + Math.sin(a) * h * rr(rnd, 0.75, 1.05));
    }
    ctx.fillStyle = col; poly(ctx, pts); ctx.fill();
    if (lit) {
      ctx.fillStyle = rgba(lit, 0.25);
      ctx.beginPath(); ctx.moveTo(pts[0], pts[1]);
      for (i = 2; i < pts.length / 2 + 1; i += 2) ctx.lineTo(pts[i], pts[i + 1]);
      ctx.lineTo(x - w * 0.2, y); ctx.closePath(); ctx.fill();
    }
  }

  // --- Shields -------------------------------------------------------
  var SHIELD_DANE = [['#a3241c', '#e3d2ad'], ['#e0b43a', '#2b2a3a'], ['#203a5c', '#e3d2ad'], ['#1d1b1a', '#c9a24a'], ['#6b2f1c', '#e0b43a'], ['#e3d2ad', '#a3241c'], ['#2e5a3a', '#e3d2ad']];
  var SHIELD_SAXON = [['#2f4f7a', '#e8dcc0'], ['#8c1d1d', '#e0c060'], ['#e8dcc0', '#2f4f7a'], ['#5b3b22', '#e8dcc0'], ['#2f6a4a', '#d9c99a']];
  function shield(ctx, x, y, r, cols, pat, shade) {
    var a = cols[0], b = cols[1];
    ctx.fillStyle = a; circle(ctx, x, y, r); ctx.fill();
    ctx.save(); circle(ctx, x, y, r); ctx.clip();
    ctx.fillStyle = b;
    if (pat === 0) { ctx.fillRect(x, y - r, r, r * 2); }
    else if (pat === 1) { ctx.fillRect(x - r, y - r, r, r); ctx.fillRect(x, y, r, r); }
    else if (pat === 2) { ctx.fillRect(x - r * 0.18, y - r, r * 0.36, r * 2); ctx.fillRect(x - r, y - r * 0.18, r * 2, r * 0.36); }
    else if (pat === 3) { ctx.lineWidth = r * 0.22; ctx.strokeStyle = b; circle(ctx, x, y, r * 0.62); ctx.stroke(); }
    else if (pat === 4) { // swirl / sun wheel
      for (var i = 0; i < 4; i++) {
        ctx.beginPath(); ctx.moveTo(x, y);
        ctx.arc(x, y, r, i * Math.PI / 2, i * Math.PI / 2 + Math.PI / 4); ctx.closePath(); ctx.fill();
      }
    } else if (pat === 5) { // diagonal band
      ctx.beginPath(); ctx.moveTo(x - r, y + r * 0.4); ctx.lineTo(x + r * 0.4, y - r); ctx.lineTo(x + r, y - r * 0.4); ctx.lineTo(x - r * 0.4, y + r); ctx.fill();
    }
    // shading
    ctx.fillStyle = rg(ctx, x - r * 0.35, y - r * 0.35, r * 0.1, r * 1.1, [[0, 'rgba(255,255,255,0.10)'], [1, 'rgba(0,0,0,' + (shade == null ? 0.38 : shade) + ')']]);
    ctx.fillRect(x - r, y - r, r * 2, r * 2);
    ctx.restore();
    ctx.lineWidth = Math.max(0.8, r * 0.09); ctx.strokeStyle = '#3a2c22'; circle(ctx, x, y, r * 0.96); ctx.stroke();
    ctx.fillStyle = '#5d5a58'; circle(ctx, x, y, r * 0.2); ctx.fill();
    ctx.fillStyle = 'rgba(255,255,255,0.35)'; circle(ctx, x - r * 0.06, y - r * 0.06, r * 0.07); ctx.fill();
  }

  // --- People ----------------------------------------------------------
  function extend(a, b) { var o = {}, k; for (k in a) o[k] = a[k]; for (k in b) o[k] = b[k]; return o; }
  // y = feet. h = full height. o: col, helmet, hood, spear, shield (true|cols), pat, axe, sword, cloak,
  // dress, flip, arms:'down'|'up'|'raise'|'fwd'|'hug', sit, kneel, beard, hair, rim (colour), rimA, rimDx, bulk, stride
  function person(ctx, x, y, h, o) {
    o = o || {};
    if (o.rim) {
      ctx.save(); ctx.globalAlpha *= (o.rimA || 0.5);
      person(ctx, x + (o.rimDx == null ? -1 : o.rimDx) * h * 0.014, y - h * 0.006, h, extend(o, { col: o.rim, rim: null, shield: o.shield ? true : false }));
      ctx.restore();
    }
    var col = o.col || '#120e10', s = h, b = o.bulk || 1;
    ctx.save(); ctx.translate(x, y); if (o.flip) ctx.scale(-1, 1);
    ctx.fillStyle = col; ctx.strokeStyle = col; ctx.lineCap = 'round'; ctx.lineJoin = 'round';
    var low = (o.sit || o.kneel) ? 0.26 * s : 0;
    var shY = -0.8 * s + low, shW = 0.125 * s * b, wY = -0.56 * s + low, wW = 0.092 * s * b;
    var hemY = o.dress ? -0.015 * s : (o.sit || o.kneel ? -0.3 * s + low * 0.7 : -0.31 * s), hemW = (o.dress ? 0.17 : 0.13) * s * b;
    var hy = -0.895 * s + low, hr = 0.06 * s;
    // cloak behind the body
    if (o.cloak) {
      ctx.beginPath(); ctx.moveTo(-shW * 0.8, shY);
      ctx.quadraticCurveTo(-shW * 1.6, (shY + hemY) / 2, -shW * 1.5, (o.sit ? hemY : -0.16 * s));
      ctx.lineTo(shW * 1.5, (o.sit ? hemY : -0.18 * s));
      ctx.quadraticCurveTo(shW * 1.6, (shY + hemY) / 2, shW * 0.8, shY); ctx.closePath(); ctx.fill();
    }
    // legs
    var st = o.stride == null ? 0.04 : o.stride;
    if (o.sit) {
      ctx.beginPath(); ctx.moveTo(-0.09 * s, hemY); ctx.lineTo(0.2 * s, hemY - 0.01 * s); ctx.lineTo(0.22 * s, -0.01 * s); ctx.lineTo(0.15 * s, 0); ctx.lineTo(0.14 * s, hemY + 0.05 * s); ctx.lineTo(-0.08 * s, hemY + 0.07 * s); ctx.closePath(); ctx.fill();
    } else if (o.kneel) {
      ctx.beginPath(); ctx.moveTo(-0.1 * s, hemY); ctx.lineTo(0.1 * s, hemY); ctx.lineTo(0.2 * s, -0.12 * s); ctx.lineTo(0.22 * s, 0); ctx.lineTo(-0.2 * s, 0); ctx.lineTo(-0.16 * s, -0.06 * s); ctx.closePath(); ctx.fill();
    } else if (!o.dress) {
      ctx.beginPath(); ctx.moveTo(-0.085 * s * b, hemY); ctx.lineTo(-0.012 * s, hemY); ctx.lineTo(-0.03 * s + st * s * 0.2, -0.03 * s); ctx.lineTo(-0.03 * s + st * s * 0.2, 0); ctx.lineTo(-0.1 * s - st * s, 0); ctx.lineTo(-0.075 * s - st * s * 0.8, -0.04 * s); ctx.closePath(); ctx.fill();
      ctx.beginPath(); ctx.moveTo(0.012 * s, hemY); ctx.lineTo(0.085 * s * b, hemY); ctx.lineTo(0.075 * s + st * s * 0.8, -0.04 * s); ctx.lineTo(0.1 * s + st * s, 0); ctx.lineTo(0.03 * s - st * s * 0.2, 0); ctx.lineTo(0.03 * s - st * s * 0.2, -0.03 * s); ctx.closePath(); ctx.fill();
    }
    // body: shoulders, waist, flared tunic
    ctx.beginPath();
    ctx.moveTo(-0.03 * s, hy + hr * 0.9);
    ctx.quadraticCurveTo(-shW * 0.85, shY - 0.02 * s, -shW, shY + 0.035 * s);
    ctx.quadraticCurveTo(-shW * 1.02, wY - 0.06 * s, -wW, wY);
    ctx.quadraticCurveTo(-wW * 1.05, (wY + hemY) / 2, -hemW, hemY);
    ctx.lineTo(hemW, hemY);
    ctx.quadraticCurveTo(wW * 1.05, (wY + hemY) / 2, wW, wY);
    ctx.quadraticCurveTo(shW * 1.02, wY - 0.06 * s, shW, shY + 0.035 * s);
    ctx.quadraticCurveTo(shW * 0.85, shY - 0.02 * s, 0.03 * s, hy + hr * 0.9);
    ctx.closePath(); ctx.fill();
    // head
    ctx.beginPath(); ctx.ellipse(0, hy, hr * 0.92, hr, 0, 0, TAU); ctx.fill();
    if (o.beard) { ctx.beginPath(); ctx.moveTo(-hr * 0.85, hy + hr * 0.1); ctx.quadraticCurveTo(-hr * 0.7, hy + hr * 1.9, 0, hy + hr * 2.1); ctx.quadraticCurveTo(hr * 0.7, hy + hr * 1.9, hr * 0.85, hy + hr * 0.1); ctx.fill(); }
    if (o.helmet) {
      ctx.beginPath(); ctx.moveTo(-hr * 1.05, hy + hr * 0.05); ctx.quadraticCurveTo(-hr * 1.0, hy - hr * 1.3, 0, hy - hr * 1.7);
      ctx.quadraticCurveTo(hr * 1.0, hy - hr * 1.3, hr * 1.05, hy + hr * 0.05); ctx.closePath(); ctx.fill();
    }
    if (o.hood) {
      ctx.beginPath(); ctx.moveTo(-shW * 0.9, shY + 0.03 * s); ctx.quadraticCurveTo(-hr * 1.7, hy - hr * 1.1, hr * 0.1, hy - hr * 1.8);
      ctx.quadraticCurveTo(hr * 1.7, hy - hr * 0.9, shW * 0.9, shY + 0.03 * s); ctx.closePath(); ctx.fill();
    }
    if (o.hair) { ctx.beginPath(); ctx.moveTo(-hr, hy); ctx.quadraticCurveTo(-hr * 1.4, hy + hr * 2.4, -hr * 0.6, hy + hr * 3.2); ctx.lineTo(hr * 0.6, hy + hr * 3.2); ctx.quadraticCurveTo(hr * 1.4, hy + hr * 2.4, hr, hy); ctx.fill(); }
    // arms
    var arms = o.arms || 'down', aw = 0.048 * s * b;
    var L0 = [-shW * 0.9, shY + 0.045 * s], R0 = [shW * 0.9, shY + 0.045 * s], Le, Lh, Re, Rh;
    if (arms === 'up') { Le = [-0.2 * s, shY - 0.08 * s]; Lh = [-0.22 * s, shY - 0.25 * s]; Re = [0.2 * s, shY - 0.08 * s]; Rh = [0.22 * s, shY - 0.25 * s]; }
    else if (arms === 'raise') { Le = [-0.16 * s, wY + 0.02 * s]; Lh = [-0.13 * s, wY + 0.13 * s]; Re = [0.21 * s, shY - 0.05 * s]; Rh = [0.21 * s, shY - 0.22 * s]; }
    else if (arms === 'fwd') { Le = [-0.16 * s, wY]; Lh = [-0.14 * s, wY + 0.12 * s]; Re = [0.2 * s, wY + 0.04 * s]; Rh = [0.29 * s, wY - 0.04 * s]; }
    else if (arms === 'hug') { Le = [-0.13 * s, wY + 0.02 * s]; Lh = [0.03 * s, wY - 0.02 * s]; Re = [0.13 * s, wY + 0.02 * s]; Rh = [-0.02 * s, wY - 0.05 * s]; }
    else { Le = [-0.165 * s, wY + 0.01 * s]; Lh = [-0.155 * s, wY + 0.13 * s]; Re = [0.165 * s, wY + 0.01 * s]; Rh = [0.155 * s, wY + 0.13 * s]; }
    if (o.spear && arms === 'down') { Re = [0.17 * s, wY]; Rh = [0.17 * s, wY - 0.03 * s]; }
    ctx.lineWidth = aw;
    ctx.beginPath(); ctx.moveTo(L0[0], L0[1]); ctx.quadraticCurveTo(Le[0], Le[1], Lh[0], Lh[1]); ctx.stroke();
    ctx.beginPath(); ctx.moveTo(R0[0], R0[1]); ctx.quadraticCurveTo(Re[0], Re[1], Rh[0], Rh[1]); ctx.stroke();
    circle(ctx, Lh[0], Lh[1], aw * 0.55); ctx.fill(); circle(ctx, Rh[0], Rh[1], aw * 0.55); ctx.fill();
    if (o.spear) {
      var sx = Rh[0], top = -1.32 * s + low;
      ctx.lineWidth = Math.max(0.9, 0.013 * s);
      line(ctx, sx, top + 0.08 * s, sx, (o.sit || o.kneel) ? -0.01 * s : -0.005 * s);
      poly(ctx, [sx, top - 0.03 * s, sx + 0.022 * s, top + 0.05 * s, sx, top + 0.1 * s, sx - 0.022 * s, top + 0.05 * s]); ctx.fill();
    }
    if (o.axe) {
      ctx.lineWidth = Math.max(0.9, 0.02 * s);
      line(ctx, Rh[0], Rh[1] + 0.06 * s, Rh[0] + 0.12 * s, shY - 0.2 * s);
      var ax = Rh[0] + 0.12 * s, ay = shY - 0.2 * s;
      ctx.beginPath(); ctx.moveTo(ax - 0.01 * s, ay + 0.02 * s); ctx.lineTo(ax + 0.06 * s, ay - 0.06 * s); ctx.quadraticCurveTo(ax + 0.1 * s, ay + 0.02 * s, ax + 0.07 * s, ay + 0.1 * s); ctx.lineTo(ax + 0.01 * s, ay + 0.05 * s); ctx.closePath(); ctx.fill();
    }
    if (o.sword) { ctx.lineWidth = Math.max(0.9, 0.017 * s); line(ctx, Rh[0], Rh[1], Rh[0] + 0.14 * s, Rh[1] - 0.36 * s); }
    if (o.shield) {
      var cols = o.shield === true ? null : o.shield;
      var sx2 = -0.06 * s, sy2 = (shY + wY) / 2 + 0.07 * s, sr = 0.165 * s;
      if (cols) shield(ctx, sx2, sy2, sr, cols, o.pat == null ? 0 : o.pat, 0.6);
      else { ctx.fillStyle = col; circle(ctx, sx2, sy2, sr); ctx.fill(); }
    }
    ctx.restore();
  }
  // A seated crowd seen from behind/side at a table (heads + shoulders)
  function bust(ctx, x, y, s, col, o) {
    o = o || {};
    if (o.rim) { ctx.save(); ctx.globalAlpha *= (o.rimA || 0.45); bust(ctx, x + (o.rimDx || 1) * s * 0.06, y - s * 0.03, s, o.rim, extend(o, { rim: null })); ctx.restore(); }
    ctx.fillStyle = col;
    ctx.beginPath(); ctx.moveTo(x - s * 0.55, y); ctx.quadraticCurveTo(x - s * 0.55, y - s * 0.62, x, y - s * 0.66);
    ctx.quadraticCurveTo(x + s * 0.55, y - s * 0.62, x + s * 0.55, y); ctx.closePath(); ctx.fill();
    circle(ctx, x + (o.lean || 0) * s, y - s * 0.95, s * 0.28); ctx.fill();
    if (o.helmet) { ctx.beginPath(); ctx.moveTo(x - s * 0.3, y - s * 0.95); ctx.quadraticCurveTo(x, y - s * 1.55, x + s * 0.3, y - s * 0.95); ctx.fill(); }
    if (o.cup) { ctx.fillRect(x + s * 0.35, y - s * (o.cupUp ? 1.25 : 0.7), s * 0.14, s * 0.3); }
  }

  // --- Ships -------------------------------------------------------------
  // x,y = waterline centre, L = length. o: hull, light, lightA, sail:[c1,c2], furled, noSail,
  // shields, oars, dir (1 prow right, -1 left), sil (single colour)
  function longship(ctx, x, y, L, o) {
    o = o || {};
    var h = L * 0.1, sil = o.sil;
    var hull = sil || o.hull || '#2a1d16';
    ctx.save(); ctx.translate(x, y); if (o.dir === -1) ctx.scale(-1, 1);
    // oars (behind hull)
    if (o.oars) {
      ctx.strokeStyle = sil || '#3a2a1e'; ctx.lineWidth = Math.max(0.8, L * 0.006);
      for (var i = 0; i < 12; i++) {
        var ox = -0.3 * L + i * 0.055 * L;
        line(ctx, ox, -0.8 * h, ox - 0.06 * L, 0.9 * h);
      }
    }
    // mast + sail
    var mx = -0.03 * L, top = -0.68 * L;
    if (!o.noSail) {
      ctx.strokeStyle = sil || '#1e1510'; ctx.lineWidth = Math.max(1, L * 0.012);
      line(ctx, mx, -h, mx, top);
      ctx.lineWidth = Math.max(0.6, L * 0.003); ctx.strokeStyle = sil || 'rgba(30,22,16,0.8)';
      line(ctx, mx, top, 0.44 * L, -1.9 * h); line(ctx, mx, top, -0.44 * L, -1.9 * h);
      if (o.furled) {
        ctx.lineWidth = Math.max(1.4, L * 0.02); ctx.strokeStyle = sil || '#6b5844';
        line(ctx, mx - 0.24 * L, top + 0.03 * L, mx + 0.24 * L, top + 0.03 * L);
      } else {
        var yt = top + 0.02 * L, yb = -1.5 * h, sw = 0.27 * L, bul = (o.billow == null ? 0.07 : o.billow) * L;
        ctx.save();
        ctx.beginPath(); ctx.moveTo(mx - sw, yt);
        ctx.lineTo(mx + sw, yt);
        ctx.quadraticCurveTo(mx + sw + bul * 0.6, (yt + yb) / 2, mx + sw * 0.95, yb);
        ctx.quadraticCurveTo(mx, yb + bul * 0.5, mx - sw * 0.95, yb);
        ctx.quadraticCurveTo(mx - sw - bul * 0.6, (yt + yb) / 2, mx - sw, yt);
        ctx.closePath();
        var sc = o.sail || ['#8e2219', '#dccdb0'];
        ctx.fillStyle = sil || sc[0]; ctx.fill();
        if (!sil) {
          ctx.clip();
          ctx.fillStyle = sc[1];
          var stripes = 7;
          for (var k = 0; k < stripes; k++) if (k % 2) ctx.fillRect(mx - sw * 1.3 + k * (sw * 2.6 / stripes), yt - 5, sw * 2.6 / stripes, yb - yt + 20);
          ctx.fillStyle = lg(ctx, mx - sw, 0, mx + sw, 0, [[0, 'rgba(0,0,0,0.45)'], [0.45, 'rgba(0,0,0,0.05)'], [1, 'rgba(0,0,0,0.35)']]);
          ctx.fillRect(mx - sw * 1.5, yt - 5, sw * 3, yb - yt + 30);
          if (o.light) { ctx.fillStyle = rgba(o.light, o.lightA || 0.18); ctx.fillRect(mx - sw * 1.5, yt - 5, sw * 3, yb - yt + 30); }
        }
        ctx.restore();
        ctx.strokeStyle = sil || '#2a1d14'; ctx.lineWidth = Math.max(1.2, L * 0.012);
        line(ctx, mx - sw * 1.05, yt, mx + sw * 1.05, yt);
      }
    }
    // hull
    ctx.beginPath();
    ctx.moveTo(-0.5 * L, -2.3 * h);
    ctx.quadraticCurveTo(-0.47 * L, -0.1 * h, -0.34 * L, 0.3 * h);
    ctx.quadraticCurveTo(0, 0.55 * h, 0.34 * L, 0.3 * h);
    ctx.quadraticCurveTo(0.47 * L, -0.1 * h, 0.5 * L, -2.3 * h);
    ctx.lineTo(0.485 * L, -2.25 * h);
    ctx.quadraticCurveTo(0.43 * L, -0.95 * h, 0.3 * L, -1.0 * h);
    ctx.lineTo(-0.3 * L, -1.0 * h);
    ctx.quadraticCurveTo(-0.43 * L, -0.95 * h, -0.485 * L, -2.25 * h);
    ctx.closePath();
    ctx.fillStyle = sil ? sil : lg(ctx, 0, -h, 0, 0.5 * h, [[0, hexMix(hull, '#ffffff', 0.12)], [1, hexMix(hull, '#000000', 0.45)]]);
    ctx.fill();
    if (!sil) {
      ctx.strokeStyle = 'rgba(0,0,0,0.45)'; ctx.lineWidth = Math.max(0.6, L * 0.003);
      for (k = 1; k < 4; k++) {
        var f = k / 4;
        ctx.beginPath(); ctx.moveTo(-0.47 * L + f * 0.04 * L, (-2.1 + f * 1.9) * h);
        ctx.quadraticCurveTo(0, (-0.9 + f * 1.3) * h, 0.47 * L - f * 0.04 * L, (-2.1 + f * 1.9) * h); ctx.stroke();
      }
      if (o.light) {
        ctx.strokeStyle = rgba(o.light, (o.lightA || 0.3) * 1.6); ctx.lineWidth = Math.max(0.8, L * 0.005);
        ctx.beginPath(); ctx.moveTo(-0.485 * L, -2.25 * h); ctx.quadraticCurveTo(-0.43 * L, -0.95 * h, -0.3 * L, -1.0 * h);
        ctx.lineTo(0.3 * L, -1.0 * h); ctx.quadraticCurveTo(0.43 * L, -0.95 * h, 0.485 * L, -2.25 * h); ctx.stroke();
      }
    }
    // dragon head at prow, curl at stern
    ctx.fillStyle = sil || hexMix(hull, '#000000', 0.2);
    ctx.beginPath();
    ctx.moveTo(0.485 * L, -2.25 * h);
    ctx.quadraticCurveTo(0.52 * L, -2.9 * h, 0.55 * L, -3.0 * h);
    ctx.lineTo(0.59 * L, -2.85 * h); ctx.lineTo(0.565 * L, -2.75 * h); ctx.lineTo(0.585 * L, -2.6 * h);
    ctx.quadraticCurveTo(0.54 * L, -2.7 * h, 0.51 * L, -2.2 * h); ctx.closePath(); ctx.fill();
    ctx.strokeStyle = sil || hexMix(hull, '#000000', 0.2); ctx.lineWidth = Math.max(1, L * 0.012);
    ctx.beginPath(); ctx.moveTo(-0.49 * L, -2.25 * h); ctx.quadraticCurveTo(-0.52 * L, -3.1 * h, -0.46 * L, -3.0 * h); ctx.quadraticCurveTo(-0.43 * L, -2.8 * h, -0.47 * L, -2.65 * h); ctx.stroke();
    // shields along the gunwale
    if (o.shields !== false) {
      var n = 11, r = h * 0.42;
      for (i = 0; i < n; i++) {
        var sx = -0.28 * L + i * (0.56 * L / (n - 1));
        if (sil) { ctx.fillStyle = sil; circle(ctx, sx, -0.95 * h, r); ctx.fill(); }
        else shield(ctx, sx, -0.95 * h, r, SHIELD_DANE[i % SHIELD_DANE.length], i % 3 === 0 ? 0 : (i % 3 === 1 ? 3 : 2), 0.5);
      }
    }
    if (o.crew) {
      ctx.fillStyle = sil || '#16100c'; ctx.strokeStyle = sil || '#16100c';
      var cr = mulberry(o.crew * 31 + Math.round(L));
      for (i = 0; i < o.crew; i++) {
        var cx = -0.25 * L + i * (0.5 * L / Math.max(1, o.crew - 1)) + rr(cr, -0.01, 0.01) * L, hh = h * rr(cr, 0.85, 1.15);
        ctx.beginPath(); ctx.moveTo(cx - hh * 0.32, -1.05 * h); ctx.quadraticCurveTo(cx - hh * 0.3, -1.38 * hh - 0.1 * h, cx, -1.42 * hh - 0.1 * h); ctx.quadraticCurveTo(cx + hh * 0.3, -1.38 * hh - 0.1 * h, cx + hh * 0.32, -1.05 * h); ctx.fill();
        circle(ctx, cx, -1.62 * hh - 0.1 * h, hh * 0.16); ctx.fill();
        if (cr() < 0.5) { ctx.beginPath(); ctx.moveTo(cx - hh * 0.17, -1.6 * hh - 0.1 * h); ctx.quadraticCurveTo(cx, -1.98 * hh - 0.1 * h, cx + hh * 0.17, -1.6 * hh - 0.1 * h); ctx.fill(); }
        if (cr() < 0.3) { ctx.lineWidth = Math.max(0.6, L * 0.003); line(ctx, cx + hh * 0.2, -1.1 * h, cx + hh * 0.35, -3.4 * h); }
      }
    }
    ctx.restore();
  }

  // --- Water -------------------------------------------------------------
  function makeGlints(rnd, n, cx, y0, y1, w0, w1, seg) {
    var arr = [];
    for (var i = 0; i < n; i++) {
      var f = Math.pow(rnd(), 1.4), y = lerp(y0, y1, f), spread = lerp(w0, w1, f);
      arr.push({ x: cx + rr(rnd, -1, 1) * spread * (0.4 + 0.6 * rnd()), y: y, w: (seg || 12) * lerp(0.5, 2.2, f) * rr(rnd, 0.5, 1.4), h: lerp(0.8, 2.6, f), ph: rnd() * TAU, sp: rr(rnd, 1, 3.2) });
    }
    return arr;
  }
  function drawGlints(ctx, arr, t, col, a) {
    ctx.fillStyle = col;
    for (var i = 0; i < arr.length; i++) {
      var g = arr[i], v = Math.sin(t * g.sp + g.ph);
      if (v <= 0) continue;
      ctx.globalAlpha = a * v;
      ctx.fillRect(g.x + Math.sin(t * 0.6 + g.ph) * g.w * 0.5 - g.w / 2, g.y, g.w, g.h);
    }
    ctx.globalAlpha = 1;
  }
  function makeWaves(rnd, V, n, y0, y1) {
    var arr = [];
    for (var i = 0; i < n; i++) {
      var f = Math.pow(rnd(), 1.3);
      arr.push({ x: rr(rnd, V.L, V.R), y: lerp(y0, y1, f), w: lerp(10, 90, f) * rr(rnd, 0.5, 1.5), sp: lerp(3, 18, f) * (rnd() < 0.5 ? 1 : 0.6), ph: rnd() * TAU, f: f });
    }
    return arr;
  }
  function drawWaves(ctx, V, arr, t, light, dark, a) {
    var span = V.R - V.L + 200;
    ctx.lineCap = 'round';
    for (var i = 0; i < arr.length; i++) {
      var w = arr[i];
      var x = V.L - 100 + ((((w.x - V.L + 100) + t * w.sp) % span) + span) % span;
      var bob = Math.sin(t * 1.3 + w.ph) * (1 + w.f * 2);
      var al = a * (0.45 + 0.55 * Math.sin(t * 0.9 + w.ph * 2)) ;
      ctx.lineWidth = lerp(0.6, 2.6, w.f);
      ctx.strokeStyle = rgba(light, al);
      ctx.beginPath(); ctx.moveTo(x - w.w / 2, w.y + bob); ctx.quadraticCurveTo(x, w.y + bob - lerp(0.5, 3, w.f), x + w.w / 2, w.y + bob); ctx.stroke();
      if (dark) {
        ctx.strokeStyle = rgba(dark, al * 0.8);
        ctx.beginPath(); ctx.moveTo(x - w.w / 2, w.y + bob + lerp(1, 4, w.f)); ctx.quadraticCurveTo(x, w.y + bob + lerp(2, 7, w.f), x + w.w / 2, w.y + bob + lerp(1, 4, w.f)); ctx.stroke();
      }
    }
  }

  // --- Fire, torches, smoke -------------------------------------------------
  // s: flame height in units. o: n tongues, w spread, wind, a alpha, glow multiplier, sparks
  function fire(ctx, x, y, s, t, ph, o) {
    o = o || {};
    var n = o.n || 6, w = o.w == null ? s * 0.55 : o.w, wind = o.wind || 0, A = o.a == null ? 1 : o.a;
    var prev = ctx.globalCompositeOperation;
    ctx.globalCompositeOperation = 'lighter';
    var fl = flick(t, ph);
    if (o.glow !== 0) {
      ctx.globalAlpha = A * (0.32 + 0.18 * fl) * (o.glow || 1);
      spr(ctx, dotSprite('#ff7424'), x, y - s * 0.3, s * 3.4 + w * 2, s * 2.6 + w);
    }
    var layers = [['outer', 1.0, 0.85, 1.0], ['mid', 0.78, 0.8, 0.7], ['core', 0.5, 0.9, 0.45]];
    for (var L = 0; L < 3; L++) {
      var sp = flameSprite(layers[L][0]), hs = layers[L][1], aa = layers[L][2], ws = layers[L][3];
      var cnt = L === 2 ? Math.max(1, Math.ceil(n / 2)) : n;
      for (var i = 0; i < cnt; i++) {
        var u = cnt === 1 ? 0 : (i / (cnt - 1) - 0.5);
        var k = i * 1.93 + L * 4.1 + ph;
        var hh = s * hs * (0.55 + 0.45 * (0.5 + 0.5 * Math.sin(t * (3.1 + (i % 3) * 0.9) + k))) * (1 - Math.abs(u) * 0.7);
        var ww = hh * 0.42 * (o.thin || 1);
        var sway = Math.sin(t * 2.6 + k * 1.3) * 0.22 + Math.sin(t * 5.3 + k) * 0.08 + wind;
        ctx.globalAlpha = A * aa;
        ctx.save();
        ctx.translate(x + u * w * ws, y);
        ctx.transform(1, 0, -sway, 1, 0, 0);
        ctx.drawImage(sp, -ww / 2, -hh * 0.94, ww, hh);
        ctx.restore();
      }
    }
    if (o.sparks !== 0) {
      var ds = dotSprite('#ffc060'), ns = o.sparks || 4;
      for (i = 0; i < ns; i++) {
        var age = ((t * 0.55 + i / ns + ph * 0.13) % 1 + 1) % 1;
        var px = x + Math.sin(i * 12.9 + ph) * w * 0.45 + Math.sin(t * 2 + i) * s * 0.08 + wind * age * s;
        var py = y - s * 0.4 - age * s * 1.7;
        ctx.globalAlpha = A * (1 - age) * 0.9;
        spr(ctx, ds, px, py, s * 0.09, s * 0.09);
      }
    }
    ctx.globalAlpha = 1;
    ctx.globalCompositeOperation = prev;
  }
  // Light pool cast by a fire on surroundings (call in animated layer)
  function firelight(ctx, x, y, r, t, ph, a, col) {
    var fl = flick(t, ph);
    ctx.globalCompositeOperation = 'lighter';
    ctx.globalAlpha = (a || 0.25) * (0.75 + 0.35 * fl);
    spr(ctx, dotSprite(col || '#ff8a3a'), x, y, r * 2, r * 2);
    ctx.globalAlpha = 1;
    ctx.globalCompositeOperation = 'source-over';
  }
  function torchStatic(ctx, x, y, s, wall) {
    // y = flame base; handle below
    ctx.strokeStyle = '#2a1c12'; ctx.lineWidth = s * 0.09; ctx.lineCap = 'round';
    line(ctx, x, y + s * 0.05, x - (wall ? s * 0.12 : 0), y + s * 0.8);
    ctx.fillStyle = '#1a1412';
    poly(ctx, [x - s * 0.1, y - s * 0.02, x + s * 0.1, y - s * 0.02, x + s * 0.06, y + s * 0.14, x - s * 0.06, y + s * 0.14]); ctx.fill();
    if (wall) { ctx.fillStyle = '#1d1714'; ctx.fillRect(x - s * 0.2, y + s * 0.6, s * 0.12, s * 0.3); }
  }
  function torchFlame(ctx, x, y, s, t, ph, wind) {
    firelight(ctx, x, y - s * 0.2, s * 5.5, t, ph, 0.22);
    fire(ctx, x, y, s, t, ph, { n: 3, w: s * 0.28, glow: 0.8, sparks: 2, wind: wind || 0 });
  }
  function smokeColumn(ctx, x, y, s, t, ph, o) {
    o = o || {};
    var n = o.n || 9, col = o.col || '#2c2628', sp = o.speed || 0.045, drift = o.drift == null ? 0.35 : o.drift;
    var A = o.a == null ? 0.55 : o.a;
    for (var i = 0; i < n; i++) {
      var age = ((t * sp + i / n + ph) % 1 + 1) % 1;
      var px = x + drift * s * age * age + Math.sin(t * 0.4 + i * 1.3 + ph) * s * 0.04 * (0.3 + age);
      var py = y - age * s;
      var size = s * ((o.w || 0.14) + age * (o.grow || 0.5));
      ctx.globalAlpha = A * Math.sin(Math.min(1, age * 1.15) * Math.PI) * (age < 0.08 ? age / 0.08 : 1);
      spr(ctx, puffSprite(col, i % 3), px, py, size, size);
      if (o.lit && age < 0.45) {
        ctx.globalCompositeOperation = 'lighter';
        ctx.globalAlpha = A * 0.55 * (1 - age / 0.45) * (o.litA || 1);
        spr(ctx, puffSprite(o.lit, 7 + i % 2), px, py, size, size);
        ctx.globalCompositeOperation = 'source-over';
      }
    }
    ctx.globalAlpha = 1;
  }
  // Light shafts (god rays) from a source towards a direction
  function rays(ctx, x, y, len, ang, spread, n, col, a, rnd) {
    ctx.save(); ctx.globalCompositeOperation = 'lighter';
    for (var i = 0; i < n; i++) {
      var aa = ang + (i / Math.max(1, n - 1) - 0.5) * spread + (rnd ? rr(rnd, -0.02, 0.02) : 0);
      var w = (rnd ? rr(rnd, 0.015, 0.05) : 0.03);
      var ex = x + Math.cos(aa) * len, ey = y + Math.sin(aa) * len;
      var px = -Math.sin(aa), py = Math.cos(aa);
      ctx.fillStyle = lg(ctx, x, y, ex, ey, [[0, rgba(col, a)], [0.6, rgba(col, a * 0.35)], [1, rgba(col, 0)]]);
      ctx.beginPath(); ctx.moveTo(x, y); ctx.lineTo(ex + px * len * w, ey + py * len * w); ctx.lineTo(ex - px * len * w, ey - py * len * w); ctx.closePath(); ctx.fill();
    }
    ctx.restore();
  }

  // --- Buildings -----------------------------------------------------------
  // Timber hall seen side-on. x = centre, y = ground, w = length, h = height to ridge.
  // o: style 'norse'|'saxon', roof 'turf'|'thatch'|'shingle', wall colour, light (rim colour),
  // lightA, lightSide (-1 left, 1 right), snow, door (0..1 glow), windows (glow 0..1), smoke hole
  function hall(ctx, rnd, x, y, w, h, o) {
    o = o || {};
    var saxon = o.style === 'saxon';
    var wallH = h * (saxon ? 0.4 : 0.3), x0 = x - w / 2, x1 = x + w / 2;
    var wall = o.wall || (saxon ? '#3d2c1f' : '#33261c');
    var ls = o.lightSide || -1;
    // walls
    ctx.fillStyle = lg(ctx, 0, y - wallH, 0, y, [[0, hexMix(wall, '#000', 0.35)], [1, wall]]);
    ctx.fillRect(x0, y - wallH, w, wallH);
    ctx.strokeStyle = 'rgba(0,0,0,0.45)'; ctx.lineWidth = 1.2;
    for (var px = x0 + 6; px < x1; px += rr(rnd, 9, 14)) line(ctx, px, y - wallH + 2, px, y);
    if (saxon) { // timber frame posts
      ctx.fillStyle = hexMix(wall, '#000', 0.4);
      for (px = x0; px <= x1; px += w / 6) ctx.fillRect(px - 3, y - wallH, 6, wallH);
    }
    if (o.light) {
      ctx.fillStyle = lg(ctx, x0, 0, x1, 0, ls < 0 ? [[0, rgba(o.light, o.lightA || 0.25)], [0.5, rgba(o.light, 0.03)], [1, rgba(o.light, 0)]] : [[0, rgba(o.light, 0)], [0.5, rgba(o.light, 0.03)], [1, rgba(o.light, o.lightA || 0.25)]]);
      ctx.fillRect(x0, y - wallH, w, wallH);
    }
    // door
    var dw = w * 0.07, dh = wallH * 0.82, dx = x + (o.doorX || 0) * w;
    if (saxon) {
      ctx.fillStyle = '#120b07';
      ctx.beginPath(); ctx.moveTo(dx - dw / 2, y); ctx.lineTo(dx - dw / 2, y - dh * 0.8); ctx.quadraticCurveTo(dx, y - dh * 1.12, dx + dw / 2, y - dh * 0.8); ctx.lineTo(dx + dw / 2, y); ctx.fill();
    } else { ctx.fillStyle = '#120b07'; ctx.fillRect(dx - dw / 2, y - dh, dw, dh); }
    if (o.door) {
      ctx.fillStyle = lg(ctx, 0, y - dh, 0, y, [[0, rgba('#ffb35a', 0.75 * o.door)], [1, rgba('#ff8a2a', 0.95 * o.door)]]);
      ctx.fillRect(dx - dw * 0.38, y - dh * (saxon ? 0.86 : 0.94), dw * 0.76, dh * (saxon ? 0.86 : 0.94));
    }
    ctx.fillStyle = '#1a120c'; ctx.fillRect(dx - dw * 0.62, y - dh - 4, dw * 1.24, 5);
    if (o.windows) {
      for (var wi = -2; wi <= 2; wi++) {
        if (wi === 0) continue;
        var wx = x + wi * w * 0.18;
        ctx.fillStyle = '#0c0806'; ctx.fillRect(wx - 6, y - wallH * 0.7, 12, wallH * 0.28);
        ctx.fillStyle = rgba('#ffa84a', 0.85 * o.windows); ctx.fillRect(wx - 4, y - wallH * 0.68, 8, wallH * 0.24);
      }
    }
    // roof
    var oh = w * 0.035, ey = y - wallH + 3, ry = y - h;
    var sag = saxon ? 0 : h * 0.06, inset = saxon ? w * 0.12 : w * 0.06;
    ctx.beginPath();
    ctx.moveTo(x0 - oh, ey);
    ctx.lineTo(x0 + inset, ry - sag);
    ctx.quadraticCurveTo(x, ry + sag, x1 - inset, ry - sag);
    ctx.lineTo(x1 + oh, ey);
    ctx.quadraticCurveTo(x, ey + h * 0.03, x0 - oh, ey);
    ctx.closePath();
    var roof = o.roof || (saxon ? 'thatch' : 'turf');
    var rc = roof === 'turf' ? ['#3a4029', '#1f2216'] : roof === 'thatch' ? ['#6b5634', '#2f2416'] : ['#3a3533', '#1a1817'];
    if (o.roofCol) rc = o.roofCol;
    ctx.fillStyle = lg(ctx, 0, ry, 0, ey, [[0, rc[0]], [1, rc[1]]]);
    ctx.fill();
    ctx.save(); ctx.clip();
    // texture strokes
    ctx.lineWidth = 1;
    for (var i = 0; i < w * h / 160; i++) {
      var tx = rr(rnd, x0, x1), ty = rr(rnd, ry - sag, ey);
      ctx.strokeStyle = rnd() < 0.5 ? 'rgba(0,0,0,0.25)' : (roof === 'thatch' ? 'rgba(200,170,110,0.13)' : 'rgba(150,170,120,0.1)');
      var dir = tx < x0 + inset ? -1 : (tx > x1 - inset ? 1 : 0);
      line(ctx, tx, ty, tx + dir * 4, ty + rr(rnd, 5, 10));
    }
    if (roof === 'shingle') {
      ctx.strokeStyle = 'rgba(0,0,0,0.35)';
      for (var sy = ry; sy < ey; sy += 7) line(ctx, x0 - oh, sy, x1 + oh, sy);
    }
    if (o.light) {
      ctx.fillStyle = lg(ctx, 0, ry - sag, 0, ey, [[0, rgba(o.light, (o.lightA || 0.25) * 1.3)], [0.4, rgba(o.light, 0.02)], [1, rgba(o.light, 0)]]);
      ctx.fillRect(x0 - oh, ry - sag - 5, w + oh * 2, ey - ry + sag + 10);
    }
    if (o.snow) {
      ctx.fillStyle = o.snow === true ? '#dde6f0' : o.snow;
      ctx.beginPath(); ctx.moveTo(x0 - oh - 5, ry - sag - 20);
      ctx.lineTo(x1 + oh + 5, ry - sag - 20);
      for (var sx = x1 + oh; sx >= x0 - oh; sx -= 12) ctx.lineTo(sx, ey - (h - wallH) * rr(rnd, 0.25, 0.4));
      ctx.closePath(); ctx.fill();
      ctx.fillStyle = 'rgba(120,140,170,0.25)';
      ctx.fillRect(x0 - oh, ey - (h - wallH) * 0.3, w + oh * 2, (h - wallH) * 0.12);
    }
    ctx.restore();
    if (o.snow) { // snow along eave + icicles
      ctx.fillStyle = o.snow === true ? '#e6edf5' : o.snow;
      ctx.beginPath(); ctx.moveTo(x0 - oh, ey); ctx.quadraticCurveTo(x, ey + h * 0.03, x1 + oh, ey); ctx.lineTo(x1 + oh, ey - 6); ctx.quadraticCurveTo(x, ey + h * 0.03 - 6, x0 - oh, ey - 6); ctx.fill();
      ctx.fillStyle = 'rgba(220,235,250,0.8)';
      for (sx = x0; sx < x1; sx += rr(rnd, 8, 20)) { poly(ctx, [sx - 1.5, ey + 1 + h * 0.02, sx + 1.5, ey + 1 + h * 0.02, sx, ey + h * 0.02 + rr(rnd, 5, 14)]); ctx.fill(); }
    }
    // ridge ends: carved crossed bargeboards (norse dragons) or cross finial (saxon)
    var ends = [[x0 + inset, ry - sag, -1], [x1 - inset, ry - sag, 1]];
    ctx.strokeStyle = '#1c140e'; ctx.lineWidth = Math.max(1.5, w * 0.008); ctx.lineCap = 'round';
    for (i = 0; i < 2; i++) {
      var ex = ends[i][0], eyy = ends[i][1], d = ends[i][2];
      if (saxon) {
        line(ctx, ex, eyy, ex, eyy - h * 0.12); line(ctx, ex - h * 0.04, eyy - h * 0.085, ex + h * 0.04, eyy - h * 0.085);
      } else {
        ctx.beginPath(); ctx.moveTo(ex - d * w * 0.03, eyy + h * 0.06); ctx.quadraticCurveTo(ex + d * w * 0.02, eyy - h * 0.12, ex + d * w * 0.045, eyy - h * 0.1);
        ctx.quadraticCurveTo(ex + d * w * 0.055, eyy - h * 0.06, ex + d * w * 0.035, eyy - h * 0.065); ctx.stroke();
        ctx.beginPath(); ctx.moveTo(ex + d * w * 0.03, eyy + h * 0.06); ctx.quadraticCurveTo(ex - d * w * 0.01, eyy - h * 0.1, ex - d * w * 0.03, eyy - h * 0.14); ctx.stroke();
      }
    }
    if (o.smokeHole !== false) { ctx.fillStyle = '#0d0907'; ctx.fillRect(x - 7, ry - 2, 14, 6); }
    return { ridgeY: ry, eaveY: ey, wallH: wallH, x0: x0, x1: x1, doorX: dx, doorH: dh };
  }

  // Small cottage with thatch, gable facing the viewer. x centre, y ground, w width.
  function cottage(ctx, rnd, x, y, w, o) {
    o = o || {};
    var wallH = w * 0.45, roofH = w * 0.62;
    var wc = o.wall || '#6b5a44';
    ctx.fillStyle = lg(ctx, x - w / 2, 0, x + w / 2, 0, [[0, hexMix(wc, '#fff', 0.08)], [1, hexMix(wc, '#000', 0.35)]]);
    ctx.fillRect(x - w / 2, y - wallH, w, wallH);
    // wattle/daub patches
    ctx.strokeStyle = 'rgba(40,28,18,0.35)'; ctx.lineWidth = 1;
    for (var i = 0; i < 10; i++) { var px = rr(rnd, x - w / 2 + 4, x + w / 2 - 4), py = rr(rnd, y - wallH + 4, y - 4); line(ctx, px, py, px + rr(rnd, 3, 8), py + rr(rnd, -1, 1)); }
    ctx.fillStyle = '#3b2a1c';
    ctx.fillRect(x - w / 2, y - wallH, 4, wallH); ctx.fillRect(x + w / 2 - 4, y - wallH, 4, wallH);
    // door
    ctx.fillStyle = '#1b120c'; ctx.fillRect(x - w * 0.12 + (o.doorOff || 0) * w, y - wallH * 0.75, w * 0.24, wallH * 0.75);
    if (o.door) { ctx.fillStyle = rgba('#ff9a3a', o.door); ctx.fillRect(x - w * 0.09 + (o.doorOff || 0) * w, y - wallH * 0.7, w * 0.18, wallH * 0.7); }
    if (o.window) { ctx.fillStyle = rgba('#ffa040', o.window); ctx.fillRect(x + w * 0.22, y - wallH * 0.7, w * 0.12, wallH * 0.2); }
    // roof
    ctx.beginPath(); ctx.moveTo(x - w * 0.62, y - wallH + w * 0.05); ctx.lineTo(x, y - wallH - roofH); ctx.lineTo(x + w * 0.62, y - wallH + w * 0.05);
    ctx.quadraticCurveTo(x, y - wallH + w * 0.1, x - w * 0.62, y - wallH + w * 0.05); ctx.closePath();
    var rc = o.roofCol || ['#7a6238', '#33271a'];
    ctx.fillStyle = lg(ctx, x - w * 0.6, 0, x + w * 0.6, 0, [[0, rc[0]], [1, rc[1]]]); ctx.fill();
    ctx.save(); ctx.clip();
    ctx.strokeStyle = 'rgba(0,0,0,0.25)'; ctx.lineWidth = 1;
    for (i = 0; i < w * 1.2; i++) { px = rr(rnd, x - w * 0.6, x + w * 0.6); py = rr(rnd, y - wallH - roofH, y - wallH + 6); line(ctx, px, py, px + (px - x) * 0.05, py + 6); }
    if (o.snow) { ctx.fillStyle = '#dfe7f1'; ctx.beginPath(); ctx.moveTo(x - w, y - wallH - roofH - 10); ctx.lineTo(x + w, y - wallH - roofH - 10); for (var sx = x + w * 0.62; sx >= x - w * 0.62; sx -= 8) ctx.lineTo(sx, y - wallH - roofH * rr(rnd, 0.0, 0.35) + Math.abs(sx - x) * roofH / (w * 0.62)); ctx.closePath(); ctx.fill(); }
    ctx.restore();
    if (o.light) { ctx.fillStyle = rgba(o.light, o.lightA || 0.2); poly(ctx, [x - w * 0.62, y - wallH + w * 0.05, x, y - wallH - roofH, x - w * 0.1, y - wallH - roofH * 0.8, x - w * 0.5, y - wallH + w * 0.04]); ctx.fill(); }
    return { top: y - wallH - roofH, wallH: wallH };
  }

  // Stone church with a bell tower. x centre of nave, y ground, s scale (nave length ~ 300*s)
  function church(ctx, rnd, x, y, s, o) {
    o = o || {};
    var stone = o.stone || '#6e6a66', dark = hexMix(stone, '#000', 0.55);
    var lit = o.light || '#ffc890', la = o.lightA == null ? 0.35 : o.lightA;
    var nw = 300 * s, nh = 120 * s, tw = 78 * s, th = 290 * s;
    var nx0 = x - nw / 2, nx1 = x + nw / 2, tx = nx0 - tw * 0.55;
    function stones(x0, y0, w, h) {
      ctx.save(); ctx.beginPath(); ctx.rect(x0, y0, w, h); ctx.clip();
      for (var yy = y0; yy < y0 + h; yy += 9 * s) {
        var off = rr(rnd, 0, 14) * s;
        for (var xx = x0 - off; xx < x0 + w; xx += rr(rnd, 13, 22) * s) {
          ctx.fillStyle = rgba(rnd() < 0.5 ? '#000000' : '#ffffff', rr(rnd, 0.02, 0.1));
          ctx.fillRect(xx + 0.6, yy + 0.6, rr(rnd, 12, 20) * s, 8 * s - 1.2);
        }
        ctx.fillStyle = 'rgba(0,0,0,0.25)'; ctx.fillRect(x0, yy, w, 0.8);
      }
      ctx.restore();
    }
    // nave
    ctx.fillStyle = lg(ctx, nx0, 0, nx1, 0, [[0, dark], [1, stone]]);
    ctx.fillRect(nx0, y - nh, nw, nh); stones(nx0, y - nh, nw, nh);
    // apse at east end (right)
    ctx.fillStyle = stone; ctx.beginPath(); ctx.moveTo(nx1, y - nh * 0.85); ctx.quadraticCurveTo(nx1 + 55 * s, y - nh * 0.85, nx1 + 55 * s, y - nh * 0.3); ctx.lineTo(nx1 + 55 * s, y); ctx.lineTo(nx1, y); ctx.fill();
    // nave roof
    ctx.fillStyle = lg(ctx, 0, y - nh - 70 * s, 0, y - nh, [[0, '#3a3a40'], [1, '#1f1f24']]);
    poly(ctx, [nx0 - 6 * s, y - nh + 2, nx0 + 20 * s, y - nh - 70 * s, nx1 - 20 * s, y - nh - 70 * s, nx1 + 8 * s, y - nh + 2]); ctx.fill();
    ctx.strokeStyle = 'rgba(0,0,0,0.4)'; ctx.lineWidth = 1;
    for (var r = 0; r < 8; r++) line(ctx, nx0 + 10 * s, y - nh - r * 9 * s, nx1 - 6 * s, y - nh - r * 9 * s);
    // round-arched windows
    for (var i = 0; i < 4; i++) {
      var wx = nx0 + nw * (0.22 + i * 0.19), wy = y - nh * 0.72;
      ctx.fillStyle = '#121014';
      ctx.beginPath(); ctx.moveTo(wx - 7 * s, wy + 34 * s); ctx.lineTo(wx - 7 * s, wy); ctx.arc(wx, wy, 7 * s, Math.PI, 0); ctx.lineTo(wx + 7 * s, wy + 34 * s); ctx.fill();
      if (o.windows) { ctx.fillStyle = rgba('#ffb060', o.windows); ctx.fillRect(wx - 5 * s, wy - 2 * s, 10 * s, 34 * s); }
    }
    // tower
    ctx.fillStyle = lg(ctx, tx - tw / 2, 0, tx + tw / 2, 0, [[0, dark], [1, stone]]);
    ctx.fillRect(tx - tw / 2, y - th, tw, th); stones(tx - tw / 2, y - th, tw, th);
    // string courses
    ctx.fillStyle = 'rgba(0,0,0,0.35)';
    ctx.fillRect(tx - tw / 2 - 3 * s, y - th * 0.45, tw + 6 * s, 5 * s); ctx.fillRect(tx - tw / 2 - 3 * s, y - th * 0.75, tw + 6 * s, 5 * s);
    // belfry openings (twin round arches)
    for (i = -1; i <= 1; i += 2) {
      var bx = tx + i * 14 * s, by = y - th * 0.92;
      ctx.fillStyle = '#0c0a0c';
      ctx.beginPath(); ctx.moveTo(bx - 9 * s, by + 40 * s); ctx.lineTo(bx - 9 * s, by + 10 * s); ctx.arc(bx, by + 10 * s, 9 * s, Math.PI, 0); ctx.lineTo(bx + 9 * s, by + 40 * s); ctx.fill();
    }
    o.bellPos = [tx, y - th * 0.92 + 26 * s];
    // door
    ctx.fillStyle = '#1b130d'; ctx.beginPath(); ctx.moveTo(tx - 14 * s, y); ctx.lineTo(tx - 14 * s, y - 40 * s); ctx.arc(tx, y - 40 * s, 14 * s, Math.PI, 0); ctx.lineTo(tx + 14 * s, y); ctx.fill();
    // pyramid cap + cross
    ctx.fillStyle = lg(ctx, tx - tw / 2, 0, tx + tw / 2, 0, [[0, '#2a2a30'], [1, '#45454c']]);
    poly(ctx, [tx - tw / 2 - 6 * s, y - th + 2, tx, y - th - 70 * s, tx + tw / 2 + 6 * s, y - th + 2]); ctx.fill();
    ctx.strokeStyle = '#1a1716'; ctx.lineWidth = 3.5 * s;
    line(ctx, tx, y - th - 66 * s, tx, y - th - 100 * s); line(ctx, tx - 10 * s, y - th - 88 * s, tx + 10 * s, y - th - 88 * s);
    // directional light (dawn) washes the right faces
    if (la > 0) {
      ctx.globalCompositeOperation = 'lighter';
      ctx.fillStyle = lg(ctx, tx - tw / 2, 0, nx1 + 55 * s, 0, [[0, rgba(lit, 0)], [0.5, rgba(lit, la * 0.3)], [1, rgba(lit, la)]]);
      ctx.fillRect(nx0, y - nh, nw + 55 * s, nh);
      ctx.fillStyle = lg(ctx, tx - tw / 2, 0, tx + tw / 2, 0, [[0, rgba(lit, 0)], [1, rgba(lit, la * 0.8)]]);
      ctx.fillRect(tx - tw / 2, y - th, tw, th);
      ctx.globalCompositeOperation = 'source-over';
    }
    return { towerX: tx, towerTop: y - th, bell: o.bellPos };
  }

  // Palisade of pointed logs between x0..x1 standing on y, height h.
  function palisade(ctx, rnd, x0, x1, y, h, o) {
    o = o || {};
    var base = o.col || '#3a2b1f', lit = o.light, la = o.lightA || 0.35;
    for (var x = x0; x < x1; x += 0) {
      var lw = rr(rnd, 12, 18) * (o.scale || 1), lh = h * rr(rnd, 0.93, 1.06);
      var c = hexMix(base, rnd() < 0.5 ? '#000' : '#6b5440', rr(rnd, 0, 0.25));
      ctx.fillStyle = c;
      poly(ctx, [x, y, x, y - lh + lw * 0.6, x + lw / 2, y - lh - lw * 0.4, x + lw, y - lh + lw * 0.6, x + lw, y]); ctx.fill();
      ctx.fillStyle = 'rgba(0,0,0,0.4)'; ctx.fillRect(x + lw - 2, y - lh + lw * 0.6, 2, lh - lw * 0.6);
      if (lit) { ctx.fillStyle = rgba(lit, la); poly(ctx, [x, y, x, y - lh + lw * 0.6, x + lw / 2, y - lh - lw * 0.4, x + lw * 0.3, y - lh + lw * 0.4, x + lw * 0.3, y]); ctx.fill(); }
      if (o.snow) { ctx.fillStyle = '#e1e9f3'; poly(ctx, [x + 1, y - lh + lw * 0.55, x + lw / 2, y - lh - lw * 0.35, x + lw - 1, y - lh + lw * 0.55, x + lw / 2, y - lh + lw * 0.2]); ctx.fill(); }
      x += lw;
    }
    // binding rails
    ctx.fillStyle = o.rail || 'rgba(20,14,10,0.85)';
    ctx.fillRect(x0, y - h * 0.72, x1 - x0, h * 0.045);
    ctx.fillRect(x0, y - h * 0.3, x1 - x0, h * 0.045);
  }

  // Wooden watchtower on four legs. x centre, y ground, h height
  function watchtower(ctx, x, y, h, col, lit, la) {
    ctx.strokeStyle = col; ctx.lineWidth = h * 0.04; ctx.lineCap = 'butt';
    var w = h * 0.36;
    line(ctx, x - w * 0.6, y, x - w * 0.42, y - h * 0.72); line(ctx, x + w * 0.6, y, x + w * 0.42, y - h * 0.72);
    ctx.lineWidth = h * 0.02; line(ctx, x - w * 0.55, y - h * 0.1, x + w * 0.45, y - h * 0.6); line(ctx, x + w * 0.55, y - h * 0.1, x - w * 0.45, y - h * 0.6);
    ctx.fillStyle = col;
    ctx.fillRect(x - w * 0.6, y - h * 0.86, w * 1.2, h * 0.16);
    poly(ctx, [x - w * 0.72, y - h * 0.84, x, y - h * 1.08, x + w * 0.72, y - h * 0.84]); ctx.fill();
    if (lit) { ctx.fillStyle = rgba(lit, la || 0.3); ctx.fillRect(x - w * 0.6, y - h * 0.86, w * 0.25, h * 0.16); }
  }

  // Roman column. x centre, y base, h height, broken (0..1 how much is missing, jagged top)
  function column(ctx, rnd, x, y, h, w, o) {
    o = o || {};
    var col = o.col || '#5d5a63', lit = o.light || '#b8c8e8', la = o.lightA == null ? 0.35 : o.lightA;
    var top = y - h;
    ctx.fillStyle = hexMix(col, '#000', 0.2);
    ctx.fillRect(x - w * 0.75, y - w * 0.3, w * 1.5, w * 0.3); // base
    ctx.fillRect(x - w * 0.62, y - w * 0.5, w * 1.24, w * 0.22);
    ctx.beginPath();
    ctx.moveTo(x - w / 2, y - w * 0.5);
    if (o.broken) {
      ctx.lineTo(x - w / 2, top + w * 0.3);
      var n = 6; for (var i = 0; i <= n; i++) ctx.lineTo(x - w / 2 + w * i / n, top + rr(rnd, -0.25, 0.6) * w);
    } else {
      ctx.lineTo(x - w * 0.45, top + w * 0.5); ctx.lineTo(x + w * 0.45, top + w * 0.5);
    }
    ctx.lineTo(x + w / 2, y - w * 0.5); ctx.closePath();
    ctx.fillStyle = lg(ctx, x - w / 2, 0, x + w / 2, 0, [[0, hexMix(col, '#fff', 0.12)], [0.4, col], [1, hexMix(col, '#000', 0.6)]]);
    ctx.fill();
    ctx.save(); ctx.clip();
    ctx.strokeStyle = 'rgba(0,0,0,0.28)'; ctx.lineWidth = Math.max(0.8, w * 0.04);
    for (i = 1; i < 6; i++) line(ctx, x - w / 2 + w * i / 6, top - 10, x - w / 2 + w * i / 6, y);
    ctx.fillStyle = 'rgba(0,0,0,0.3)';
    for (i = 0; i < 4; i++) ctx.fillRect(x - w / 2, y - w * 0.5 - (h - w * 0.5) * (i + 1) / 4.6, w, 1.2);
    if (la > 0) { ctx.fillStyle = lg(ctx, x - w / 2, 0, x + w / 2, 0, [[0, rgba(lit, la)], [0.35, rgba(lit, 0)], [1, rgba(lit, 0)]]); ctx.fillRect(x - w / 2, top - 20, w, h + 20); }
    ctx.restore();
    if (!o.broken) { // capital + slab
      ctx.fillStyle = hexMix(col, '#000', 0.1);
      poly(ctx, [x - w * 0.5, top + w * 0.5, x + w * 0.5, top + w * 0.5, x + w * 0.85, top + w * 0.1, x - w * 0.85, top + w * 0.1]); ctx.fill();
      ctx.fillRect(x - w * 0.95, top - w * 0.12, w * 1.9, w * 0.24);
      if (la > 0) { ctx.fillStyle = rgba(lit, la * 0.8); ctx.fillRect(x - w * 0.95, top - w * 0.12, w * 1.9, w * 0.06); }
    }
    // ivy / weeds
    if (o.weeds) grass(ctx, rnd, x - w, x + w, y, w * 0.9, o.weeds, 14);
  }
  // Roman arch: two piers and a semicircular arch. x centre, y ground, w span, h height of piers
  function romanArch(ctx, rnd, x, y, w, h, o) {
    o = o || {};
    var col = o.col || '#55525b', lit = o.light || '#b8c8e8', la = o.lightA == null ? 0.3 : o.lightA;
    var pw = w * 0.22, r = w / 2 - pw / 2, th = w * 0.16;
    ctx.fillStyle = col;
    ctx.beginPath();
    ctx.moveTo(x - w / 2 - pw / 2, y);
    ctx.lineTo(x - w / 2 - pw / 2, y - h - r - th);
    if (o.broken) {
      ctx.lineTo(x - w * 0.1, y - h - r - th);
      ctx.lineTo(x - w * 0.02, y - h - r - th * 0.2);
      ctx.lineTo(x - w * 0.12, y - h - r * 0.7);
      ctx.lineTo(x - r + pw * 0.2, y - h - r * 0.3);
      ctx.arc(x, y - h, r, Math.PI + 0.3, Math.PI, true);
      ctx.lineTo(x - r, y);
    } else {
      ctx.lineTo(x + w / 2 + pw / 2, y - h - r - th);
      ctx.lineTo(x + w / 2 + pw / 2, y);
      ctx.lineTo(x + r, y);
      ctx.lineTo(x + r, y - h);
      ctx.arc(x, y - h, r, 0, Math.PI, true);
      ctx.lineTo(x - r, y);
    }
    ctx.closePath();
    ctx.fill();
    ctx.save(); ctx.clip();
    // brick courses (Roman tile bands)
    for (var yy = y; yy > y - h - r - th - 10; yy -= 11) {
      ctx.fillStyle = 'rgba(0,0,0,0.2)'; ctx.fillRect(x - w, yy, w * 2, 1);
      if (Math.round((y - yy) / 11) % 6 === 0) { ctx.fillStyle = 'rgba(120,60,40,0.25)'; ctx.fillRect(x - w, yy - 4, w * 2, 4); }
    }
    // voussoirs
    ctx.strokeStyle = 'rgba(0,0,0,0.35)'; ctx.lineWidth = 1.2;
    for (var a = 0; a <= 12; a++) { var an = Math.PI + a * Math.PI / 12; line(ctx, x + Math.cos(an) * r, y - h + Math.sin(an) * r, x + Math.cos(an) * (r + th * 0.9), y - h + Math.sin(an) * (r + th * 0.9)); }
    if (la > 0) {
      ctx.fillStyle = lg(ctx, x - w / 2 - pw / 2, 0, x + w / 2 + pw / 2, 0, [[0, rgba(lit, la)], [0.15, rgba(lit, la * 0.3)], [0.5, rgba(lit, 0)], [1, rgba(lit, 0)]]);
      ctx.fillRect(x - w, y - h - r - th - 20, w * 2, h + r + th + 30);
      ctx.fillStyle = 'rgba(0,0,0,0.35)'; ctx.fillRect(x + r - 2, y - h - r - th, pw + 10, h + r + th + 5);
    }
    ctx.restore();
    if (o.weeds) grass(ctx, rnd, x - w * 0.7, x + w * 0.7, y, w * 0.12, o.weeds, 30);
  }

  // ------------------------------------------------------------------
  // Scene registry and view geometry
  // ------------------------------------------------------------------
  var SCENES = {};
  var BG_KEYS = ['title', 'black', 'memory_flash', 'haldwick_hall_feast', 'haldwick_yard_night',
    'haldwick_hall_burning', 'haldwick_exterior_burning', 'longship_sea_night', 'longship_sea_day',
    'training_yard', 'burning_farmstead', 'sigtrygg_hall_yule', 'holmgang_dawn', 'steading_winter',
    'steading_spring', 'monastery_dawn', 'monastery_chapel', 'monastery_archive', 'slave_pen_night',
    'forest_night', 'jorvik_thing', 'jorvik_night_ruins', 'army_march', 'ashby_ford',
    'battlefield_aftermath', 'sacred_grove', 'forest_winter_hunt', 'haldwick_cliffs',
    'fishing_hut', 'border_village'];
  var FX_KEYS = ['none', 'embers', 'snow', 'rain', 'smoke', 'ash', 'fog', 'sparks', 'dust'];
  var CAMERA_KEYS = ['static', 'zoomIn', 'zoomOut', 'panLeft', 'panRight', 'shake', 'drift'];

  // def: { ground, groundTall, focus:[x,y], vignette, still, prep(V,R), layers:[{d, paint}|{d, frame}] }
  function defScene(key, def) { SCENES[key] = def; }

  function makeView(w, h, sc) {
    var tall = h > w * 1.08;
    var g = tall ? (sc.groundTall != null ? sc.groundTall : sc.ground - 0.06) : sc.ground;
    var S = Math.min(h / 900, w / 760);
    var V = { w: w, h: h, S: S, g: g, tall: tall };
    V.hw = w / 2 / S; V.L = -V.hw; V.R = V.hw;
    V.top = -h * g / S; V.bot = h * (1 - g) / S;
    return V;
  }

  function reduceMotion() {
    try { return !!(G.state && G.state.settings && G.state.settings.reduceMotion); } catch (e) { return false; }
  }
  function now() { return (window.performance && performance.now) ? performance.now() / 1000 : Date.now() / 1000; }

  // Builds the static layer canvases of a scene for a given size.
  function buildScene(key, w, h, pr) {
    var sc = SCENES[key] || SCENES.black;
    var V = makeView(w, h, sc);
    var R = { rnd: mulberry(hashStr(key) ^ 0x5eed), key: key, pr: pr };
    if (sc.prep) sc.prep(V, R, pr);
    var groups = [], cur = null;
    for (var i = 0; i < sc.layers.length; i++) {
      var L = sc.layers[i], d = L.d == null ? 1 : L.d;
      if (L.paint) {
        if (!cur || cur.d !== d) {
          cur = { d: d, canvas: makeCanvas(w * pr, h * pr) };
          cur.ctx = cur.canvas.getContext('2d');
          groups.push(cur);
        }
        var c = cur.ctx;
        c.setTransform(pr * V.S, 0, 0, pr * V.S, pr * w / 2, pr * h * V.g);
        c.save();
        // each static layer gets its own deterministic random stream
        R.rnd = mulberry((hashStr(key) + i * 7919) >>> 0);
        try { L.paint(c, V, R); } catch (e) { if (window.console) console.error('Art paint error', key, i, e); }
        c.restore();
      } else if (L.frame) {
        cur = null;
        groups.push({ d: d, frame: L.frame });
      }
    }
    return { key: key, sc: sc, V: V, R: R, groups: groups, w: w, h: h, pr: pr };
  }

  // ------------------------------------------------------------------
  // Camera
  // ------------------------------------------------------------------
  function camState(kind, t, w, h) {
    var c = { z: 1, px: 0, py: 0, sx: 0, sy: 0, zs: 0, center: true };
    var p;
    switch (kind) {
      case 'zoomIn': p = easeInOut(t / 24); c.z = 1 + 0.15 * p; c.center = false; break;
      case 'zoomOut': p = easeOut(t / 20); c.z = 1.17 - 0.17 * p; c.center = false; break;
      case 'panLeft': p = easeInOut(t / 30); c.z = 1.1; c.px = w * 0.044 * (-1 + 2 * p); break;
      case 'panRight': p = easeInOut(t / 30); c.z = 1.1; c.px = w * 0.044 * (1 - 2 * p); break;
      case 'drift':
        c.z = 1.065 + 0.012 * Math.sin(t * 0.13);
        c.px = w * 0.02 * Math.sin(t * 0.11); c.py = h * 0.012 * Math.sin(t * 0.17 + 1); break;
      case 'shake':
        var A = Math.min(w, h) * (0.022 * Math.exp(-t * 1.7) + 0.0035);
        c.sx = A * (Math.sin(t * 41) * 0.55 + Math.sin(t * 23.3 + 1) * 0.45);
        c.sy = A * (Math.sin(t * 37 + 2) * 0.55 + Math.sin(t * 19.1) * 0.45);
        c.zs = 2.3 * (Math.min(w, h) * 0.0255) / Math.min(w, h); break;
    }
    return c;
  }

  // ------------------------------------------------------------------
  // Screen-space particle effects
  // ------------------------------------------------------------------
  function FX(kind) { this.kind = kind; this.p = []; this.extra = []; this.w = 0; this.h = 0; this.timer = 0; this.rnd = Math.random; }
  FX.prototype.resize = function (w, h) {
    if (w === this.w && h === this.h) return;
    this.w = w; this.h = h; this.sc = clamp(Math.min(w, h) / 720, 0.55, 1.6);
    var k = clamp(w * h / (1280 * 720), 0.4, 1.7);
    var n = { embers: 70, snow: 170, rain: 260, smoke: 12, ash: 110, fog: 9, sparks: 26, dust: 80, none: 0 }[this.kind] || 0;
    if (this.kind === 'smoke' || this.kind === 'fog') k = 1;
    this.p = [];
    for (var i = 0; i < Math.round(n * k); i++) this.p.push(this.spawn(true));
    if (this.kind === 'dust') {
      this.extra = [];
      for (i = 0; i < 4; i++) this.extra.push({ x: w * (0.1 + i * 0.26 + Math.random() * 0.1), wd: w * (0.05 + Math.random() * 0.08), ph: Math.random() * TAU });
    }
  };
  FX.prototype.spawn = function (init) {
    var r = this.rnd, w = this.w, h = this.h, s = this.sc, p;
    switch (this.kind) {
      case 'embers':
        p = { x: r() * w, y: init ? r() * h : h + 10 + r() * 30, vx: (r() - 0.5) * 18 * s, vy: -(22 + r() * 60) * s, life: 3 + r() * 5, s: (1 + r() * 2.4) * s, ph: r() * TAU };
        p.age = init ? r() * p.life : 0; return p;
      case 'sparks':
        p = { x: r() * w, y: init ? r() * h : h + 5, vx: (r() - 0.5) * 30 * s, vy: -(40 + r() * 90) * s, life: 1.5 + r() * 2.5, s: (0.8 + r() * 1.6) * s, ph: r() * TAU, kind: 0 };
        p.age = init ? r() * p.life : 0; return p;
      case 'snow':
        var z = r(); z = z < 0.6 ? z * 0.5 : (z < 0.9 ? 0.3 + (z - 0.6) * 1.5 : 0.75 + (z - 0.9) * 2.5);
        return { x: r() * w, y: init ? r() * h : -20, z: z, s: (0.9 + z * 4.2) * s, vy: (16 + z * 70) * s, sw: (5 + z * 22) * s, ph: r() * TAU, fr: 0.4 + r() * 1.2 };
      case 'rain':
        return { x: r() * w * 1.2 - w * 0.1, y: init ? r() * h : -40 - r() * 60, vy: (950 + r() * 500) * s, len: (14 + r() * 20) * s, a: 0.12 + r() * 0.25 };
      case 'smoke':
        p = { x: r() * w, y: init ? h * (0.15 + r() * 0.95) : h + h * 0.3, sz: (0.4 + r() * 0.5) * Math.max(w, h), vx: (5 + r() * 14) * s, vy: -(7 + r() * 16) * s, rot: r() * TAU, vr: (r() - 0.5) * 0.06, a: 0.09 + r() * 0.13, seed: Math.floor(r() * 3) };
        return p;
      case 'ash':
        return { x: r() * w, y: init ? r() * h : -10, vx: (6 + r() * 14) * s, vy: (14 + r() * 32) * s, s: (1.4 + r() * 3) * s, rot: r() * TAU, vr: (r() - 0.5) * 3, fl: r() * TAU, vf: 1 + r() * 3, glow: r() < 0.16, ph: r() * TAU };
      case 'fog':
        return { x: r() * w * 1.4 - w * 0.2, y: h * (0.38 + r() * 0.62), fw: w * (0.8 + r() * 1.0), fh: h * (0.16 + r() * 0.2), vx: (r() < 0.5 ? -1 : 1) * (5 + r() * 14) * s, a: 0.12 + r() * 0.14 };
      case 'dust':
        return { x: r() * w, y: r() * h, vx: (r() - 0.5) * 6 * s, vy: (r() - 0.5) * 4 * s, s: (0.7 + r() * 1.8) * s, ph: r() * TAU, sp: 0.5 + r() * 1.5 };
    }
    return {};
  };
  FX.prototype.update = function (dt, t) {
    var w = this.w, h = this.h, s = this.sc, P = this.p, i, p;
    switch (this.kind) {
      case 'embers': case 'sparks':
        for (i = 0; i < P.length; i++) {
          p = P[i]; p.age += dt;
          p.x += (p.vx + Math.sin(t * 1.3 + p.ph) * 14 * s) * dt; p.y += p.vy * dt;
          if (p.age > p.life || p.y < -20) P[i] = this.spawn(false);
        }
        if (this.kind === 'sparks') {
          this.timer -= dt;
          if (this.timer <= 0) {
            this.timer = 0.5 + Math.random() * 1.3;
            var bx = Math.random() * w, by = h * (0.55 + Math.random() * 0.4), n = 10 + Math.floor(Math.random() * 16);
            for (var k = 0; k < n; k++) {
              var an = -Math.PI / 2 + (Math.random() - 0.5) * 1.9, sp = (140 + Math.random() * 330) * s;
              this.extra.push({ x: bx, y: by, vx: Math.cos(an) * sp, vy: Math.sin(an) * sp, age: 0, life: 0.35 + Math.random() * 0.8 });
            }
          }
          for (i = this.extra.length - 1; i >= 0; i--) {
            p = this.extra[i]; p.age += dt; p.vy += 420 * s * dt; p.x += p.vx * dt; p.y += p.vy * dt;
            if (p.age > p.life) this.extra.splice(i, 1);
          }
        }
        break;
      case 'snow':
        for (i = 0; i < P.length; i++) {
          p = P[i]; p.y += p.vy * dt; p.x += (10 * s + Math.cos(t * p.fr + p.ph) * p.sw) * dt;
          if (p.y > h + 20) { P[i] = this.spawn(false); }
          if (p.x > w + 20) p.x -= w + 40;
        }
        break;
      case 'rain':
        for (i = 0; i < P.length; i++) {
          p = P[i]; p.y += p.vy * dt; p.x += p.vy * 0.13 * dt;
          if (p.y > h + 30) {
            if (Math.random() < 0.5) this.extra.push({ x: p.x, y: h * (0.72 + Math.random() * 0.28), age: 0 });
            P[i] = this.spawn(false);
          }
        }
        for (i = this.extra.length - 1; i >= 0; i--) { this.extra[i].age += dt; if (this.extra[i].age > 0.28) this.extra.splice(i, 1); }
        break;
      case 'smoke':
        for (i = 0; i < P.length; i++) {
          p = P[i]; p.x += p.vx * dt; p.y += p.vy * dt; p.rot += p.vr * dt;
          if (p.y < -p.sz * 0.6 || p.x > w + p.sz * 0.6) P[i] = this.spawn(false), P[i].x = Math.random() * w * 0.9 - p.sz * 0.2;
        }
        break;
      case 'ash':
        for (i = 0; i < P.length; i++) {
          p = P[i]; p.y += p.vy * dt; p.x += (p.vx + Math.sin(t * 0.8 + p.ph) * 10 * s) * dt; p.rot += p.vr * dt; p.fl += p.vf * dt;
          if (p.y > h + 10 || p.x > w + 20) { P[i] = this.spawn(false); P[i].x = Math.random() * w * 1.1 - w * 0.1; }
        }
        break;
      case 'fog':
        for (i = 0; i < P.length; i++) {
          p = P[i]; p.x += p.vx * dt;
          if (p.vx > 0 && p.x - p.fw / 2 > w) p.x = -p.fw / 2;
          if (p.vx < 0 && p.x + p.fw / 2 < 0) p.x = w + p.fw / 2;
        }
        break;
      case 'dust':
        for (i = 0; i < P.length; i++) {
          p = P[i];
          p.vx += (Math.random() - 0.5) * 6 * s * dt; p.vy += (Math.random() - 0.5) * 6 * s * dt;
          p.vx = clamp(p.vx, -8 * s, 8 * s); p.vy = clamp(p.vy, -6 * s, 5 * s);
          p.x += p.vx * dt; p.y += p.vy * dt;
          if (p.x < -10) p.x = w + 10; if (p.x > w + 10) p.x = -10; if (p.y < -10) p.y = h + 10; if (p.y > h + 10) p.y = -10;
        }
        break;
    }
  };
  FX.prototype.draw = function (ctx, t) {
    var w = this.w, h = this.h, s = this.sc, P = this.p, i, p, a, sp;
    switch (this.kind) {
      case 'embers': case 'sparks':
        ctx.globalCompositeOperation = 'lighter';
        sp = dotSprite('#ff8a2e'); var core = dotSprite('#ffe2a8');
        for (i = 0; i < P.length; i++) {
          p = P[i]; a = Math.sin(Math.PI * clamp(p.age / p.life, 0, 1)) * (0.6 + 0.4 * Math.sin(t * 9 + p.ph));
          ctx.globalAlpha = clamp(a, 0, 1) * 0.85;
          ctx.drawImage(sp, p.x - p.s * 4, p.y - p.s * 4, p.s * 8, p.s * 8);
          ctx.drawImage(core, p.x - p.s, p.y - p.s, p.s * 2, p.s * 2);
        }
        if (this.kind === 'sparks') {
          ctx.lineCap = 'round'; ctx.lineWidth = 1.4 * s;
          for (i = 0; i < this.extra.length; i++) {
            p = this.extra[i]; a = 1 - p.age / p.life;
            ctx.strokeStyle = 'rgba(255,' + Math.round(200 + 50 * a) + ',' + Math.round(120 + 100 * a) + ',' + a.toFixed(3) + ')';
            ctx.globalAlpha = 1;
            ctx.beginPath(); ctx.moveTo(p.x, p.y); ctx.lineTo(p.x - p.vx * 0.035, p.y - p.vy * 0.035); ctx.stroke();
          }
        }
        ctx.globalAlpha = 1; ctx.globalCompositeOperation = 'source-over';
        break;
      case 'snow':
        sp = dotSprite('#ffffff');
        for (i = 0; i < P.length; i++) {
          p = P[i];
          ctx.globalAlpha = p.z > 0.8 ? 0.55 : 0.35 + p.z * 0.6;
          var d = p.s * (p.z > 0.8 ? 3.2 : 2.4);
          ctx.drawImage(sp, p.x - d / 2, p.y - d / 2, d, d);
        }
        ctx.globalAlpha = 1;
        break;
      case 'rain':
        ctx.fillStyle = 'rgba(14,22,34,0.16)'; ctx.fillRect(0, 0, w, h);
        ctx.lineCap = 'round';
        for (var band = 0; band < 3; band++) {
          ctx.strokeStyle = 'rgba(175,195,220,' + (0.12 + band * 0.1).toFixed(2) + ')';
          ctx.lineWidth = (0.8 + band * 0.45) * s;
          ctx.beginPath();
          for (i = band; i < P.length; i += 3) { p = P[i]; ctx.moveTo(p.x, p.y); ctx.lineTo(p.x - p.len * 0.13, p.y - p.len); }
          ctx.stroke();
        }
        ctx.strokeStyle = 'rgba(190,210,235,0.35)'; ctx.lineWidth = 1 * s;
        for (i = 0; i < this.extra.length; i++) {
          p = this.extra[i]; var rr2 = (2 + p.age * 40) * s;
          ctx.globalAlpha = 1 - p.age / 0.28;
          ctx.beginPath(); ctx.ellipse(p.x, p.y, rr2, rr2 * 0.3, 0, Math.PI, TAU); ctx.stroke();
        }
        ctx.globalAlpha = 1;
        ctx.fillStyle = lg(ctx, 0, h * 0.6, 0, h, [[0, 'rgba(120,140,165,0)'], [1, 'rgba(120,140,165,0.12)']]);
        ctx.fillRect(0, h * 0.6, w, h * 0.4);
        break;
      case 'smoke':
        // soft and huge, so it is painted into a quarter-size buffer and scaled up:
        // a fraction of the fill cost with no visible loss
        var q = 0.25, lw = Math.max(8, Math.ceil(w * q)), lh = Math.max(8, Math.ceil(h * q));
        if (!this.low || this.low.width !== lw || this.low.height !== lh) { this.low = makeCanvas(lw, lh); this.lowX = this.low.getContext('2d'); }
        var lx = this.lowX; lx.setTransform(1, 0, 0, 1, 0, 0); lx.clearRect(0, 0, lw, lh);
        lx.setTransform(q, 0, 0, q, 0, 0);
        var puff = [puffSprite('#1c1819', 0), puffSprite('#1c1819', 1), puffSprite('#1c1819', 2)];
        for (i = 0; i < P.length; i++) {
          p = P[i];
          var fade = clamp((h + p.sz * 0.3 - p.y) / (h * 0.4), 0, 1);
          lx.globalAlpha = p.a * fade;
          var cr = Math.cos(p.rot), sr = Math.sin(p.rot);
          lx.setTransform(q * cr, q * sr, -q * sr, q * cr, q * p.x, q * p.y);
          lx.drawImage(puff[p.seed] || puff[0], -p.sz / 2, -p.sz / 2, p.sz, p.sz);
        }
        lx.globalAlpha = 1;
        ctx.drawImage(this.low, 0, 0, w, h);
        break;
      case 'ash':
        ctx.fillStyle = 'rgba(70,45,30,0.07)'; ctx.fillRect(0, 0, w, h);
        for (i = 0; i < P.length; i++) {
          p = P[i];
          if (p.glow) {
            ctx.globalCompositeOperation = 'lighter';
            ctx.globalAlpha = 0.45 + 0.35 * Math.sin(t * 5 + p.ph);
            ctx.drawImage(dotSprite('#ff7a30'), p.x - p.s * 2.5, p.y - p.s * 2.5, p.s * 5, p.s * 5);
            ctx.globalCompositeOperation = 'source-over';
          } else {
            ctx.globalAlpha = 0.6;
            ctx.fillStyle = '#a69d95';
            ctx.save(); ctx.translate(p.x, p.y); ctx.rotate(p.rot); ctx.scale(1, Math.max(0.15, Math.abs(Math.cos(p.fl))));
            ctx.fillRect(-p.s / 2, -p.s * 0.35, p.s, p.s * 0.7);
            ctx.restore();
          }
        }
        ctx.globalAlpha = 1;
        break;
      case 'fog':
        sp = fogSprite('#c6d2de');
        for (i = 0; i < P.length; i++) {
          p = P[i]; ctx.globalAlpha = p.a * (0.85 + 0.15 * Math.sin(t * 0.2 + i));
          ctx.drawImage(sp, p.x - p.fw / 2, p.y - p.fh / 2, p.fw, p.fh);
        }
        ctx.globalAlpha = 1;
        ctx.fillStyle = lg(ctx, 0, h * 0.45, 0, h, [[0, 'rgba(170,185,200,0)'], [1, 'rgba(170,185,200,0.16)']]);
        ctx.fillRect(0, h * 0.45, w, h * 0.55);
        break;
      case 'dust':
        ctx.globalCompositeOperation = 'lighter';
        for (i = 0; i < this.extra.length; i++) {
          var e = this.extra[i], ea = 0.045 + 0.03 * Math.sin(t * 0.3 + e.ph);
          ctx.fillStyle = lg(ctx, e.x, 0, e.x - h * 0.35, h, [[0, 'rgba(255,225,170,' + ea.toFixed(3) + ')'], [1, 'rgba(255,225,170,0)']]);
          ctx.beginPath(); ctx.moveTo(e.x - e.wd / 2, -5); ctx.lineTo(e.x + e.wd / 2, -5); ctx.lineTo(e.x - h * 0.35 + e.wd, h); ctx.lineTo(e.x - h * 0.35 - e.wd * 0.2, h); ctx.closePath(); ctx.fill();
        }
        sp = dotSprite('#ffe4b0');
        for (i = 0; i < P.length; i++) {
          p = P[i]; ctx.globalAlpha = 0.3 + 0.35 * (0.5 + 0.5 * Math.sin(t * p.sp + p.ph));
          ctx.drawImage(sp, p.x - p.s * 2.5, p.y - p.s * 2.5, p.s * 5, p.s * 5);
        }
        ctx.globalAlpha = 1; ctx.globalCompositeOperation = 'source-over';
        break;
    }
  };

  // ------------------------------------------------------------------
  // Mount: a living, animated background inside a container
  // ------------------------------------------------------------------
  var PIX_CAP = 2400000;
  function mount(container, opts) {
    opts = opts || {};
    var cv = document.createElement('canvas');
    cv.className = 'art-canvas';
    cv.setAttribute('aria-hidden', 'true');
    cv.style.cssText = 'position:absolute;left:0;top:0;width:100%;height:100%;display:block;pointer-events:none;';
    try { if (window.getComputedStyle(container).position === 'static') container.style.position = 'relative'; } catch (e) { /* ignore */ }
    container.appendChild(cv);
    var ctx = cv.getContext('2d');
    var M = {
      bg: null, fxKey: 'none', camera: 'static', built: null, cache: [], fx: null,
      w: 0, h: 0, pr: 1, t0: now(), camT0: now(), last: now(), alive: true,
      prev: null, prevA: 0, fadeIn: 1, dirty: true, pendingSize: null, sizeT: 0,
      vig: null, vigKey: '', grainOff: [0, 0], frameN: 0, raf: 0, frozenT: 2.2
    };

    function measure() {
      var w = container.clientWidth || window.innerWidth || 800, h = container.clientHeight || window.innerHeight || 450;
      return [Math.max(1, Math.round(w)), Math.max(1, Math.round(h))];
    }
    function applySize(w, h) {
      var pr = Math.min(window.devicePixelRatio || 1, 2);
      if (w * h * pr * pr > PIX_CAP) pr = Math.sqrt(PIX_CAP / (w * h));
      M.w = w; M.h = h; M.pr = pr;
      cv.width = Math.round(w * pr); cv.height = Math.round(h * pr);
      M.cache = []; M.built = null; M.vig = null;
      if (M.fx) M.fx.resize(w, h);
      M.dirty = true;
    }
    function getBuilt() {
      if (!M.bg) return null;
      if (M.built && M.built.key === M.bg && M.built.w === M.w && M.built.h === M.h) return M.built;
      for (var i = 0; i < M.cache.length; i++) {
        var b = M.cache[i];
        if (b.key === M.bg && b.w === M.w && b.h === M.h) { M.built = b; return b; }
      }
      var nb = buildScene(M.bg, M.w, M.h, M.pr);
      M.cache.unshift(nb); if (M.cache.length > 2) M.cache.length = 2;
      M.built = nb;
      return nb;
    }
    function vignette() {
      var key = M.w + 'x' + M.h + ':' + (M.built ? M.built.sc.vignette : '');
      if (M.vig && M.vigKey === key) return M.vig;
      var c = makeCanvas(M.w * M.pr, M.h * M.pr), x = c.getContext('2d');
      var vs = M.built && M.built.sc.vignette != null ? M.built.sc.vignette : 0.55;
      var r = Math.sqrt(c.width * c.width + c.height * c.height) / 2;
      x.fillStyle = rg(x, c.width / 2, c.height * 0.45, r * 0.35, r, [[0, 'rgba(0,0,0,0)'], [0.65, 'rgba(0,0,0,' + (vs * 0.45).toFixed(3) + ')'], [1, 'rgba(0,0,0,' + vs.toFixed(3) + ')']]);
      x.fillRect(0, 0, c.width, c.height);
      M.vig = c; M.vigKey = key;
      return c;
    }

    function render(t, dt, rm) {
      var B = getBuilt(), w = M.w, h = M.h, pr = M.pr;
      ctx.setTransform(1, 0, 0, 1, 0, 0);
      ctx.globalAlpha = 1; ctx.globalCompositeOperation = 'source-over';
      ctx.fillStyle = '#060507'; ctx.fillRect(0, 0, cv.width, cv.height);
      if (!B) return;
      var V = B.V, sc = B.sc;
      var cam = rm ? camState('static', 0, w, h) : camState(M.camera, t - (M.camT0 - M.t0), w, h);
      var foc = sc.focus || [0, -120];
      var fxp = cam.center ? w / 2 : clamp(w / 2 + foc[0] * V.S, w * 0.2, w * 0.8);
      var fyp = cam.center ? h / 2 : clamp(h * V.g + foc[1] * V.S, h * 0.2, h * 0.8);
      for (var i = 0; i < B.groups.length; i++) {
        var gp = B.groups[i], d = gp.d;
        var z = 1 + (cam.z - 1) * d + cam.zs;
        var ox = cam.px * d + cam.sx, oy = cam.py * d + cam.sy;
        var e = fxp - z * fxp + ox, f = fyp - z * fyp + oy;
        ctx.setTransform(pr * z, 0, 0, pr * z, pr * e, pr * f);
        if (gp.canvas) {
          ctx.drawImage(gp.canvas, 0, 0, w, h);
        } else {
          ctx.transform(V.S, 0, 0, V.S, w / 2, h * V.g);
          ctx.save();
          try { gp.frame(ctx, V, B.R, t); } catch (err) { if (window.console) console.error('Art frame error', M.bg, err); }
          ctx.restore();
          ctx.globalAlpha = 1; ctx.globalCompositeOperation = 'source-over';
        }
      }
      // particle overlay
      if (M.fx && M.fx.kind !== 'none') {
        if (!rm) M.fx.update(dt, t);
        ctx.setTransform(pr, 0, 0, pr, pr * cam.sx, pr * cam.sy);
        M.fx.draw(ctx, t);
      }
      ctx.setTransform(1, 0, 0, 1, 0, 0);
      ctx.globalAlpha = 1; ctx.globalCompositeOperation = 'source-over';
      if (sc.vignette !== 0) ctx.drawImage(vignette(), 0, 0);
      // film grain
      if (!rm && (M.frameN % 3 === 0)) M.grainOff = [Math.random() * 160, Math.random() * 160];
      var pat = ctx.createPattern(getGrain(), 'repeat');
      if (pat) {
        ctx.save(); ctx.globalAlpha = sc.grain == null ? 0.55 : sc.grain;
        ctx.translate(-M.grainOff[0], -M.grainOff[1]);
        ctx.fillStyle = pat; ctx.fillRect(0, 0, cv.width + 160, cv.height + 160);
        ctx.restore();
      }
      // crossfade from previous background
      if (M.prev && M.prevA > 0) {
        ctx.globalAlpha = M.prevA; ctx.drawImage(M.prev, 0, 0, cv.width, cv.height); ctx.globalAlpha = 1;
      } else if (M.fadeIn > 0) {
        ctx.fillStyle = 'rgba(0,0,0,' + M.fadeIn.toFixed(3) + ')'; ctx.fillRect(0, 0, cv.width, cv.height);
      }
    }

    function tick() {
      if (!M.alive) return;
      M.raf = window.requestAnimationFrame(tick);
      var tn = now(), dt = Math.min(0.1, tn - M.last); M.last = tn;
      if (document.hidden) return;
      var sz = measure();
      if (sz[0] !== M.w || sz[1] !== M.h) {
        if (!M.w) applySize(sz[0], sz[1]);
        else if (!M.pendingSize || M.pendingSize[0] !== sz[0] || M.pendingSize[1] !== sz[1]) { M.pendingSize = sz; M.sizeT = tn; }
        else if (tn - M.sizeT > 0.12) { applySize(sz[0], sz[1]); M.pendingSize = null; }
      } else M.pendingSize = null;
      var rm = reduceMotion();
      var fading = (M.prev && M.prevA > 0) || M.fadeIn > 0;
      if (M.prevA > 0) { M.prevA = Math.max(0, M.prevA - dt / 0.75); }
      else if (M.fadeIn > 0) { M.fadeIn = Math.max(0, M.fadeIn - dt / 0.6); }
      if (rm && !M.dirty && !fading) return;
      M.frameN++;
      render(rm ? M.frozenT : tn - M.t0, dt, rm);
      M.dirty = false;
    }

    function set(o) {
      o = o || {};
      var bgChanged = false;
      if (o.bg != null && o.bg !== M.bg) {
        var key = SCENES[o.bg] ? o.bg : (window.console && console.warn && console.warn('Game.Art: unknown background', o.bg), 'black');
        if (key !== M.bg) {
          if (M.bg && M.w) {
            if (!M.prev || M.prev.width !== cv.width || M.prev.height !== cv.height) M.prev = makeCanvas(cv.width, cv.height);
            var pc = M.prev.getContext('2d'); pc.setTransform(1, 0, 0, 1, 0, 0); pc.clearRect(0, 0, M.prev.width, M.prev.height); pc.drawImage(cv, 0, 0);
            M.prevA = 1;
          }
          M.bg = key; bgChanged = true;
        }
      }
      var fxKey = o.fx != null ? o.fx : (bgChanged || o.bg != null ? 'none' : M.fxKey);
      if (FX_KEYS.indexOf(fxKey) < 0) fxKey = 'none';
      if (fxKey !== M.fxKey || !M.fx) {
        M.fxKey = fxKey; M.fx = new FX(fxKey); if (M.w) M.fx.resize(M.w, M.h);
      }
      var cam = o.camera != null ? o.camera : (bgChanged || o.bg != null ? 'static' : M.camera);
      if (CAMERA_KEYS.indexOf(cam) < 0) cam = 'static';
      if (cam !== M.camera || bgChanged || (o.camera != null && o.bg != null)) {
        if (cam !== M.camera || bgChanged) M.camT0 = now();
        M.camera = cam;
      }
      M.dirty = true;
    }

    var sz0 = measure(); applySize(sz0[0], sz0[1]);
    set({ bg: opts.bg || 'black', fx: opts.fx, camera: opts.camera });
    M.raf = window.requestAnimationFrame(tick);

    return {
      set: set,
      destroy: function () {
        M.alive = false;
        if (M.raf) window.cancelAnimationFrame(M.raf);
        if (cv.parentNode) cv.parentNode.removeChild(cv);
        M.cache = []; M.built = null; M.prev = null;
      },
      canvas: cv,
      // forces an immediate re-render (used by tests / screenshots)
      redraw: function () { M.dirty = true; M.prevA = 0; M.fadeIn = 0; render(reduceMotion() ? M.frozenT : now() - M.t0, 0, reduceMotion()); },
      get state() { return { bg: M.bg, fx: M.fxKey, camera: M.camera }; }
    };
  }

  // Renders a still frame of a background into a new canvas (thumbnails, chapter select).
  function still(bg, w, h, t) {
    var c = makeCanvas(w, h), x = c.getContext('2d');
    var B = buildScene(SCENES[bg] ? bg : 'black', w, h, 1);
    x.fillStyle = '#060507'; x.fillRect(0, 0, w, h);
    for (var i = 0; i < B.groups.length; i++) {
      var gp = B.groups[i];
      x.setTransform(1, 0, 0, 1, 0, 0);
      if (gp.canvas) x.drawImage(gp.canvas, 0, 0);
      else { x.transform(B.V.S, 0, 0, B.V.S, w / 2, h * B.V.g); x.save(); try { gp.frame(x, B.V, B.R, t == null ? 2.2 : t); } catch (e) { /* ignore */ } x.restore(); }
      x.globalAlpha = 1; x.globalCompositeOperation = 'source-over';
    }
    return c;
  }

  // ------------------------------------------------------------------
  // Scene helpers
  // ------------------------------------------------------------------
  // Pre-renders a drawing into a sprite (units). anchor (ax, ay) in units from the sprite's top-left.
  function unitSprite(V, pr, w, h, ax, ay, draw) {
    var sc = V.S * pr, c = makeCanvas(w * sc, h * sc), x = c.getContext('2d');
    x.setTransform(sc, 0, 0, sc, ax * sc, ay * sc);
    draw(x);
    return { c: c, w: w, h: h, ax: ax, ay: ay };
  }
  function drawSprite(ctx, s, x, y, rot, scale) {
    if (!s) return;
    ctx.save(); ctx.translate(x, y); if (rot) ctx.rotate(rot); if (scale) ctx.scale(scale, scale);
    ctx.drawImage(s.c, -s.ax, -s.ay, s.w, s.h);
    ctx.restore();
  }
  // drifting cloud field, built in prep(): R.clouds = makeCloudField(...)
  function makeCloudField(V, pr, seed, n, y0, y1, col, a, lit, litA, sizeK) {
    var r = mulberry(seed), arr = [];
    for (var i = 0; i < n; i++) {
      var w = rr(r, 220, 480) * (sizeK || 1), h = w * rr(r, 0.22, 0.34);
      arr.push({ s: cloudSprite(V, pr, w, h, Math.floor(r() * 1e6), col, a * rr(r, 0.7, 1.1), lit, litA), x: rr(r, V.L - 200, V.R + 200), y: rr(r, y0, y1), sp: rr(r, 2, 7) });
    }
    return arr;
  }
  function drawCloudField(ctx, V, arr, t) {
    var span = V.R - V.L + 800;
    for (var i = 0; i < arr.length; i++) {
      var c = arr[i], x = V.L - 400 + ((((c.x - V.L + 400) + t * c.sp) % span) + span) % span;
      ctx.drawImage(c.s.c, x - c.s.w / 2, c.y - c.s.h / 2, c.s.w, c.s.h);
    }
  }
  function warmFlicker(ctx, V, t, col, a, ph) {
    ctx.globalCompositeOperation = 'lighter';
    ctx.fillStyle = rgba(col, a * (0.6 + 0.4 * flick(t * 0.8, ph || 0)));
    ctx.fillRect(V.L - 60, V.top - 60, V.R - V.L + 120, V.bot - V.top + 120);
    ctx.globalCompositeOperation = 'source-over';
  }

  // ==================================================================
  // TITLE: moonlit sea, a longship, a burning hall on a cliff, the wolf in the stars
  // ==================================================================
  var WOLF_STARS = [[-72, -112], [-48, -96], [-31, -124], [-22, -93], [-8, -70], [40, -46], [98, -42], [138, -66], [166, -52], [108, -8], [118, 30], [52, -6], [-8, -8], [-14, 32], [-30, -40], [-50, -76], [-63, -99]];
  var WOLF_LINES = [[0, 1], [1, 2], [2, 3], [3, 4], [4, 5], [5, 6], [6, 7], [7, 8], [6, 9], [9, 10], [9, 11], [11, 12], [12, 13], [12, 14], [14, 15], [15, 16], [16, 0], [4, 14]];
  function wolfAnchor(V) { return [clamp(V.R * 0.1, -40, 110), V.tall ? -600 : -330]; }

  defScene('title', {
    ground: 0.6, groundTall: 0.58, focus: [0, -120], vignette: 0.6,
    prep: function (V, R, pr) {
      var r = mulberry(11);
      R.tw = makeTwinkles(r, V, 40, -120);
      R.clouds = makeCloudField(V, pr, 21, 4, V.tall ? -420 : -250, -140, '#1b2440', 0.5, '#a9bde0', 0.22, 0.8);
      R.moon = [-Math.min(V.R * 0.56, 440), V.tall ? -470 : -330];
      R.glints = makeGlints(r, 140, R.moon[0], 4, V.bot, 20, 140, 10);
      R.fireGlints = makeGlints(r, 50, V.R * 0.62, 8, V.bot * 0.8, 20, 90, 8);
      R.waves = makeWaves(r, V, 90, 6, V.bot);
      R.cliffX = Math.max(120, V.R * 0.34);
      R.hallX = Math.min(R.cliffX + 190, V.R - 120);
      R.ship = unitSprite(V, pr, 420, 300, 210, 250, function (x) {
        longship(x, 0, 0, 300, { hull: '#16110f', sail: ['#3a1512', '#4f4840'], light: '#a9c2ea', lightA: 0.16, oars: true, crew: 7 });
      });
      R.shipX = V.tall ? -80 : -Math.min(V.R * 0.3, 240);
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 10, [[0, '#03040b'], [0.45, '#0a1230'], [0.8, '#1a2448'], [1, '#2e2a48']]);
        // warm glow from the burning hall on the horizon
        glow(c, R.hallX, -80, 520, '#c2502a', 0.28);
        stars(c, V, R.rnd, 380, -40);
        var m = R.moon; moon(c, m[0], m[1], 40, { haloA: 1.2 });
        // the wolf constellation
        var a = wolfAnchor(V);
        c.strokeStyle = rgba('#a9c8f0', 0.32); c.lineWidth = 1.3; c.setLineDash([5, 4]);
        for (var i = 0; i < WOLF_LINES.length; i++) {
          var p = WOLF_STARS[WOLF_LINES[i][0]], q = WOLF_STARS[WOLF_LINES[i][1]];
          line(c, a[0] + p[0] * 1.25, a[1] + p[1] * 1.25, a[0] + q[0] * 1.25, a[1] + q[1] * 1.25);
        }
        c.setLineDash([]);
        for (i = 0; i < WOLF_STARS.length; i++) {
          var s = WOLF_STARS[i], big = (i === 1 || i === 6 || i === 10 || i === 0);
          glow(c, a[0] + s[0] * 1.25, a[1] + s[1] * 1.25, big ? 16 : 9, '#cfe2ff', big ? 0.55 : 0.4);
          c.fillStyle = '#f2f7ff'; circle(c, a[0] + s[0] * 1.25, a[1] + s[1] * 1.25, big ? 2.2 : 1.5); c.fill();
        }
      } },
      { d: 0.04, frame: function (c, V, R, t) {
        drawTwinkles(c, R.tw, t);
        var a = wolfAnchor(V), eye = WOLF_STARS[1];
        glow(c, a[0] + eye[0] * 1.25, a[1] + eye[1] * 1.25, 22, '#d9ecff', 0.25 + 0.2 * Math.sin(t * 1.7), true);
      } },
      { d: 0.1, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t); } },
      { d: 0.25, paint: function (c, V, R) {
        // far headlands on the horizon
        var f = makeRidge(31, 0, 46, 260, 4);
        c.save(); c.beginPath(); c.rect(V.L - 60, -200, R.cliffX - 40 - (V.L - 60), 210); c.clip();
        ridgeFill(c, V, function (x) { return Math.min(0, f(x) + Math.max(0, (x + 100) * 0.2)) + 2; }, '#0d1326');
        c.restore();
      } },
      { d: 0.4, paint: function (c, V, R) {
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#1d2a4e'], [0.25, '#111a33'], [1, '#04060c']]);
        c.fillRect(V.L - 60, 0, V.R - V.L + 120, V.bot + 60);
        // moon path on the water
        var m = R.moon;
        c.globalCompositeOperation = 'lighter';
        // soft vertical glows (an ellipse stretched down the water) instead of hard-edged wedges
        var softColumn = function (x, ry, rx, col, a) {
          c.save(); c.translate(x, 0); c.scale(rx / ry, 1);
          var gg = c.createRadialGradient(0, 0, 0, 0, 0, ry);
          gg.addColorStop(0, rgba(col, a)); gg.addColorStop(0.45, rgba(col, a * 0.45)); gg.addColorStop(1, rgba(col, 0));
          c.fillStyle = gg; c.fillRect(-ry, 0, ry * 2, ry); c.restore();
        };
        softColumn(m[0], Math.max(200, V.bot + 40), 150, '#aac3eb', 0.34);
        // fire reflection
        softColumn(R.hallX + 10, Math.max(160, V.bot * 0.85), 140, '#e66e28', 0.3);
        c.globalCompositeOperation = 'source-over';
        c.fillStyle = 'rgba(200,210,240,0.25)'; c.fillRect(V.L - 60, -0.5, V.R - V.L + 120, 1.2);
      } },
      { d: 0.45, frame: function (c, V, R, t) {
        drawWaves(c, V, R.waves, t, '#5e79ad', '#02040a', 0.35);
        drawGlints(c, R.glints, t, '#dfe9ff', 0.85);
        c.globalCompositeOperation = 'lighter';
        drawGlints(c, R.fireGlints, t * 1.3, '#ff9a4a', 0.55);
        c.globalCompositeOperation = 'source-over';
      } },
      { d: 0.6, paint: function (c, V, R) {
        // the cliff of Haldwick
        var x0 = R.cliffX, topY = -170;
        c.beginPath(); c.moveTo(x0 - 70, 40);
        c.lineTo(x0 - 40, -10); c.lineTo(x0 - 18, -60); c.lineTo(x0 - 26, -95); c.lineTo(x0 + 6, -140); c.lineTo(x0 + 18, topY + 6);
        c.lineTo(x0 + 60, topY); c.lineTo(V.R + 80, topY - 14); c.lineTo(V.R + 80, 60); c.closePath();
        c.fillStyle = lg(c, x0 - 60, 0, x0 + 260, 0, [[0, '#121624'], [0.4, '#0a0c14'], [1, '#07080d']]); c.fill();
        // rock strata and moonlit edges
        c.strokeStyle = 'rgba(130,150,200,0.22)'; c.lineWidth = 1.5;
        c.beginPath(); c.moveTo(x0 - 40, -10); c.lineTo(x0 - 18, -60); c.lineTo(x0 - 26, -95); c.lineTo(x0 + 6, -140); c.lineTo(x0 + 18, topY + 6); c.stroke();
        c.save(); c.clip();
        for (var i = 0; i < 70; i++) {
          var rx = rr(R.rnd, x0 - 60, V.R + 40), ry = rr(R.rnd, topY, 40);
          c.fillStyle = rgba(R.rnd() < 0.5 ? '#000000' : '#5a6890', rr(R.rnd, 0.05, 0.16));
          poly(c, [rx, ry, rx + rr(R.rnd, 20, 70), ry + rr(R.rnd, -6, 6), rx + rr(R.rnd, 10, 60), ry + rr(R.rnd, 10, 40), rx - rr(R.rnd, 0, 20), ry + rr(R.rnd, 8, 30)]); c.fill();
        }
        c.fillStyle = lg(c, 0, topY - 10, 0, topY + 70, [[0, 'rgba(255,110,50,0.35)'], [1, 'rgba(255,110,50,0)']]);
        c.fillRect(x0, topY - 20, V.R - x0 + 80, 90);
        c.restore();
        // surf at the cliff foot
        c.fillStyle = 'rgba(180,200,235,0.18)'; ellipse(c, x0 - 40, 34, 60, 5); c.fill();
        // palisade and the hall
        palisade(c, R.rnd, x0 + 40, V.R + 60, topY - 8, 46, { col: '#100c0c', light: '#ff7a3a', lightA: 0.18, scale: 0.7 });
        hall(c, R.rnd, R.hallX, topY - 6, 200, 110, { style: 'saxon', wall: '#1a120e', roofCol: ['#2a1a12', '#140d09'], light: '#ff6a2a', lightA: 0.35, lightSide: 1, door: 0.9, windows: 1 });
        watchtower(c, x0 + 52, topY - 4, 90, '#0e0b0b', '#ff7a3a', 0.25);
      } },
      { d: 0.6, frame: function (c, V, R, t) {
        var hx = R.hallX, ty = -176;
        smokeColumn(c, hx + 20, ty - 90, 560, t, 0.1, { n: 13, col: '#3a2c2c', speed: 0.035, drift: -0.6, a: 0.55, w: 0.2, grow: 0.75, lit: '#ff5a1a', litA: 0.9 });
        fire(c, hx - 55, ty - 70, 70, t, 0.3, { n: 5, w: 60, wind: -0.12 });
        fire(c, hx + 10, ty - 105, 100, t, 1.7, { n: 7, w: 80, wind: -0.15 });
        fire(c, hx + 70, ty - 75, 64, t, 2.9, { n: 4, w: 50, wind: -0.1 });
        fire(c, R.cliffX + 52, ty - 95, 34, t, 4.1, { n: 3, w: 20, wind: -0.1, glow: 0.6 });
      } },
      { d: 0.8, frame: function (c, V, R, t) {
        var bob = Math.sin(t * 0.9) * 4, roll = Math.sin(t * 0.7 + 1) * 0.018;
        drawSprite(c, R.ship, R.shipX + Math.sin(t * 0.05) * 8, 70 + bob, roll, 1);
        // wake and hull reflection
        c.fillStyle = 'rgba(160,185,230,0.12)';
        ellipse(c, R.shipX - 20, 76 + bob, 180, 6); c.fill();
      } }
    ]
  });

  // ==================================================================
  // BLACK
  // ==================================================================
  defScene('black', {
    ground: 0.5, vignette: 0, grain: 0.35,
    layers: [{ d: 0, paint: function (c, V) { fullRect(c, V, '#050405'); } }]
  });

  // ==================================================================
  // MEMORY FLASH: an over-exposed, golden remembrance of the hall
  // ==================================================================
  defScene('memory_flash', {
    ground: 0.62, vignette: 0.2, grain: 0.8,
    layers: [
      { d: 0.1, paint: function (c, V, R) {
        fullRect(c, V, rg(c, 0, -160, 40, Math.max(V.hw, -V.top) * 1.6, [[0, '#fff8e8'], [0.35, '#f1dcb4'], [0.75, '#c89f6a'], [1, '#7a5a3a']]));
        // ghostly pillars and rafters, softly doubled to read as a blur
        for (var pass = 0; pass < 4; pass++) {
          var off = (pass - 1.5) * 3;
          c.globalAlpha = 0.09;
          c.fillStyle = '#6b4a2a';
          for (var i = -3; i <= 3; i++) {
            if (i === 0) continue;
            var px = i * 150 + off, w = 26 + Math.abs(i) * 10;
            c.fillRect(px - w / 2, V.top - 20, w, -V.top + 40 + Math.abs(i) * 30);
          }
          c.fillRect(V.L, -330 + off, V.R - V.L, 14);
          c.fillRect(V.L, -470 + off, V.R - V.L, 10);
        }
        c.globalAlpha = 1;
      } },
      { d: 0.3, paint: function (c, V, R) {
        // kneeling old warrior binding a boy's hand: soft sepia silhouettes
        for (var pass = 0; pass < 5; pass++) {
          var o = (pass - 2) * 2.5;
          c.globalAlpha = 0.16;
          person(c, -30 + o, 10, 210, { col: '#5a3d25', kneel: true, cloak: true, beard: true, arms: 'fwd' });
          person(c, 58 + o, 10, 150, { col: '#5a3d25', arms: 'fwd', flip: true });
        }
        c.globalAlpha = 1;
        glow(c, 22, -70, 120, '#fffaf0', 0.55);
      } },
      { d: 0.5, frame: function (c, V, R, t) {
        // breathing bloom and light leaks
        var p = 0.5 + 0.5 * Math.sin(t * 1.1);
        c.globalCompositeOperation = 'lighter';
        glow(c, 0, -140, 600 + p * 80, '#fff4dc', 0.25 + 0.15 * p);
        c.fillStyle = lg(c, V.L, 0, V.L + 260, 0, [[0, 'rgba(255,170,90,' + (0.25 + 0.15 * p).toFixed(3) + ')'], [1, 'rgba(255,170,90,0)']]);
        c.fillRect(V.L - 60, V.top - 60, 320, V.bot - V.top + 120);
        c.fillStyle = lg(c, V.R, 0, V.R - 200, 0, [[0, 'rgba(255,230,200,' + (0.2 + 0.1 * (1 - p)).toFixed(3) + ')'], [1, 'rgba(255,230,200,0)']]);
        c.fillRect(V.R - 260, V.top - 60, 320, V.bot - V.top + 120);
        var ds = dotSprite('#fff1d0');
        for (var i = 0; i < 40; i++) {
          var x = Math.sin(i * 91.7) * V.hw, y = V.top + ((i * 53.3 + t * 18) % (V.bot - V.top));
          c.globalAlpha = 0.35 + 0.3 * Math.sin(t * 2 + i);
          spr(c, ds, x + Math.sin(t * 0.5 + i) * 20, y, 10, 10);
        }
        c.globalAlpha = 1; c.globalCompositeOperation = 'source-over';
      } }
    ]
  });

  // ==================================================================
  // HALDWICK GREAT HALL (shared by the feast and the burning)
  // ==================================================================
  var HVP = -170, HW = 330, HCE = -330, HPK = -470;
  function hp(x, y, k) { return [x * k, HVP + (y - HVP) * k]; }
  function hallKMax(V) {
    return Math.max(4, (V.bot - HVP) / -HVP + 0.3, V.hw / HW + 0.5, (V.top - HVP) / (HCE - HVP) + 0.3);
  }
  function quad(c, a, b, d, e) { c.beginPath(); c.moveTo(a[0], a[1]); c.lineTo(b[0], b[1]); c.lineTo(d[0], d[1]); c.lineTo(e[0], e[1]); c.closePath(); }
  var HALL_PILLARS = [1.32, 1.75, 2.45, 3.5];

  function haldwickHall(c, V, R, burning) {
    var km = hallKMax(V), i, k, p;
    fullRect(c, V, '#090605');
    // roof slopes and rafters
    var roofL = burning ? '#1c0f0a' : '#140d09';
    quad(c, hp(-HW, HCE, 1), hp(0, HPK, 1), hp(0, HPK, km), hp(-HW, HCE, km)); c.fillStyle = roofL; c.fill();
    quad(c, hp(HW, HCE, 1), hp(0, HPK, 1), hp(0, HPK, km), hp(HW, HCE, km)); c.fillStyle = '#0f0907'; c.fill();
    c.strokeStyle = '#24170f'; c.lineWidth = 3;
    for (k = 1; k < km; k *= 1.16) {
      p = hp(-HW, HCE, k); var q = hp(0, HPK, k), r2 = hp(HW, HCE, k);
      c.lineWidth = 2.2 * k; c.beginPath(); c.moveTo(p[0], p[1]); c.lineTo(q[0], q[1]); c.lineTo(r2[0], r2[1]); c.stroke();
    }
    // side walls
    var wallCol = burning ? '#2a1610' : '#2e1f14';
    quad(c, hp(-HW, 0, 1), hp(-HW, HCE, 1), hp(-HW, HCE, km), hp(-HW, 0, km));
    c.fillStyle = lg(c, -HW, 0, -HW * 3, 0, [[0, '#3a2718'], [1, '#160e09']]); c.fill();
    quad(c, hp(HW, 0, 1), hp(HW, HCE, 1), hp(HW, HCE, km), hp(HW, 0, km));
    c.fillStyle = lg(c, HW, 0, HW * 3, 0, [[0, '#3a2718'], [1, '#160e09']]); c.fill();
    c.strokeStyle = 'rgba(0,0,0,0.45)';
    for (k = 1.04; k < km; k *= 1.05) {
      c.lineWidth = 0.8 * k;
      p = hp(-HW, 0, k); q = hp(-HW, HCE, k); line(c, p[0], p[1], q[0], q[1]);
      p = hp(HW, 0, k); q = hp(HW, HCE, k); line(c, p[0], p[1], q[0], q[1]);
    }
    // back wall (gable)
    c.beginPath(); c.moveTo(-HW, 0); c.lineTo(-HW, HCE); c.lineTo(0, HPK); c.lineTo(HW, HCE); c.lineTo(HW, 0); c.closePath();
    c.fillStyle = rg(c, 0, -60, 20, 420, [[0, burning ? '#6a3018' : '#5b3d24'], [1, '#22160e']]); c.fill();
    c.save(); c.clip();
    c.strokeStyle = 'rgba(0,0,0,0.35)'; c.lineWidth = 1;
    for (var x = -HW + 9; x < HW; x += 13) line(c, x, HPK, x, 0);
    c.restore();
    // tie beams
    c.fillStyle = '#1b120b';
    for (i = 0; i < HALL_PILLARS.length; i++) {
      k = HALL_PILLARS[i]; p = hp(-HW, HCE + 12, k); q = hp(HW, HCE + 12, k);
      c.fillRect(p[0], p[1] - 7 * k, q[0] - p[0], 14 * k);
    }
    c.fillRect(-HW, HCE + 4, HW * 2, 12);
    // back wall decoration: banner, shields, cross
    if (!burning) {
      // great blue banner with a golden sea-eagle
      c.fillStyle = '#1f3a66';
      c.beginPath(); c.moveTo(-70, -300); c.lineTo(70, -300); c.lineTo(70, -140); c.lineTo(35, -115); c.lineTo(0, -140); c.lineTo(-35, -115); c.lineTo(-70, -140); c.closePath(); c.fill();
      c.fillStyle = 'rgba(0,0,0,0.25)'; c.fillRect(40, -300, 30, 165);
      c.strokeStyle = PAL.gold; c.lineWidth = 3; c.strokeRect(-62, -292, 124, 140);
      c.fillStyle = PAL.gold;
      c.beginPath(); c.moveTo(0, -270); c.lineTo(8, -250); c.lineTo(48, -262); c.lineTo(20, -230); c.lineTo(10, -228); c.lineTo(14, -196); c.lineTo(0, -184); c.lineTo(-14, -196); c.lineTo(-10, -228); c.lineTo(-20, -230); c.lineTo(-48, -262); c.lineTo(-8, -250); c.closePath(); c.fill();
      c.fillStyle = '#2a1a10'; c.fillRect(-80, -306, 160, 8);
    } else {
      // the banner, half burned away
      c.fillStyle = '#1f3a66';
      c.beginPath(); c.moveTo(-70, -300); c.lineTo(70, -300); c.lineTo(66, -240); c.lineTo(40, -220); c.lineTo(22, -250); c.lineTo(0, -205); c.lineTo(-30, -235); c.lineTo(-52, -210); c.lineTo(-70, -238); c.closePath(); c.fill();
      c.strokeStyle = '#ff7a2a'; c.lineWidth = 2.5; c.stroke();
    }
    for (i = -1; i <= 1; i += 2) {
      shield(c, i * 150, -230, 34, SHIELD_SAXON[i < 0 ? 0 : 1], i < 0 ? 2 : 3, 0.45);
      shield(c, i * 245, -210, 30, SHIELD_SAXON[i < 0 ? 3 : 4], 0, 0.45);
      // crossed spears behind
      c.strokeStyle = '#1a120c'; c.lineWidth = 3;
      line(c, i * 150 - 50, -170, i * 150 + 50, -290); line(c, i * 150 + 50, -170, i * 150 - 50, -290);
    }
    // side-wall shields (foreshortened) and pennants
    for (i = 0; i < 5; i++) {
      k = 1.15 + i * 0.42;
      for (var s = -1; s <= 1; s += 2) {
        p = hp(s * HW, -205, k);
        c.save(); c.translate(p[0] - s * 3 * k, p[1]); c.scale(0.42, 1);
        shield(c, 0, 0, 26 * k, (s < 0 ? SHIELD_SAXON : SHIELD_SAXON.slice().reverse())[i % 5], i % 4, 0.5);
        c.restore();
      }
    }
    for (i = 0; i < 2; i++) {
      k = HALL_PILLARS[i + 1];
      for (s = -1; s <= 1; s += 2) {
        p = hp(s * 120, HCE + 20, k);
        var bw = 26 * k, bh = 120 * k;
        c.fillStyle = s < 0 ? '#7a1c1c' : '#1f3a66';
        if (burning && s > 0) { c.beginPath(); c.moveTo(p[0] - bw / 2, p[1]); c.lineTo(p[0] + bw / 2, p[1]); c.lineTo(p[0] + bw * 0.1, p[1] + bh * 0.4); c.lineTo(p[0] - bw * 0.4, p[1] + bh * 0.3); c.fill(); continue; }
        c.beginPath(); c.moveTo(p[0] - bw / 2, p[1]); c.lineTo(p[0] + bw / 2, p[1]); c.lineTo(p[0] + bw / 2, p[1] + bh); c.lineTo(p[0], p[1] + bh * 0.85); c.lineTo(p[0] - bw / 2, p[1] + bh); c.closePath(); c.fill();
        c.fillStyle = PAL.gold; c.fillRect(p[0] - bw / 2, p[1] + bh * 0.08, bw, 2.5 * k); c.fillRect(p[0] - bw / 2, p[1] + bh * 0.7, bw, 2.5 * k);
        c.beginPath(); c.arc(p[0], p[1] + bh * 0.38, bw * 0.22, 0, TAU); c.fill();
      }
    }
    // floor: rushes lit by the hearth
    var f0 = hp(-HW, 0, 1), f1 = hp(HW, 0, 1), f2 = hp(HW, 0, km), f3 = hp(-HW, 0, km);
    quad(c, f0, f1, f2, f3);
    c.fillStyle = rg(c, 0, 110, 20, 520, [[0, burning ? '#5a2a14' : '#4a3220'], [0.6, '#22160d'], [1, '#100a06']]); c.fill();
    c.strokeStyle = 'rgba(200,160,90,0.07)'; c.lineWidth = 1;
    for (i = 0; i < 260; i++) {
      k = 1 + Math.pow(R.rnd(), 1.4) * (km - 1); var fx2 = rr(R.rnd, -HW, HW);
      p = hp(fx2, 0, k); var ln = rr(R.rnd, 3, 7) * k, an = rr(R.rnd, 0, Math.PI);
      line(c, p[0], p[1], p[0] + Math.cos(an) * ln, p[1] + Math.sin(an) * ln * 0.3);
    }
    // high table at the back
    var ht = hp(0, -48, 1.06);
    if (!burning) {
      // carved high seat
      c.fillStyle = '#1f140c'; c.fillRect(-34, -150, 68, 104);
      c.fillStyle = '#3a2616'; c.fillRect(-28, -140, 56, 70);
      c.fillStyle = PAL.gold; c.fillRect(-36, -156, 72, 6);
      for (i = -4; i <= 4; i++) {
        if (i === 0) continue;
        bust(c, i * 44, -52, 42, '#120c09', { cup: i % 2 === 0, lean: i * 0.02 });
      }
      c.fillStyle = '#d8ccb0'; c.fillRect(-230 * 1.06, ht[1] - 4, 460 * 1.06, 10);
      c.fillStyle = '#3a2717'; c.fillRect(-230 * 1.06, ht[1] + 6, 460 * 1.06, 40);
      c.fillStyle = 'rgba(0,0,0,0.35)'; c.fillRect(-230 * 1.06, ht[1] + 6, 460 * 1.06, 6);
      // silver and bread on the high table
      for (i = -9; i <= 9; i++) { c.fillStyle = i % 3 === 0 ? '#b9b2a2' : '#8a6a3a'; c.fillRect(i * 24 - 4, ht[1] - 10, 8, 6); }
    } else {
      // overturned high table
      // the high table thrown onto its side, legs toward the hearth
      c.save(); c.translate(-30, -26); c.rotate(-0.08);
      c.fillStyle = '#24160d'; c.fillRect(-210, -60, 420, 64);
      c.fillStyle = 'rgba(255,140,60,0.18)'; c.fillRect(-210, -60, 420, 6);
      c.fillStyle = '#1a100a';
      for (var lg2 = -1; lg2 <= 1; lg2 += 2) { poly(c, [lg2 * 180 - 8, -50, lg2 * 180 + 8, -50, lg2 * 170 + 10, -10, lg2 * 170 - 6, -12]); c.fill(); }
      c.fillStyle = '#cfc2a4'; poly(c, [-210, 4, 120, 4, 90, 30, -160, 40]); c.fill();
      c.restore();
      c.fillStyle = '#1f140c'; c.save(); c.translate(150, -40); c.rotate(0.5); c.fillRect(-30, -90, 60, 90); c.restore();
    }
    // hearth: long stone-lined fire pit in the aisle
    var hk0 = 1.38, hk1 = 2.05;
    quad(c, hp(-48, 0, hk0), hp(48, 0, hk0), hp(48, 0, hk1), hp(-48, 0, hk1));
    c.fillStyle = '#1c120c'; c.fill();
    for (i = 0; i < 14; i++) {
      k = hk0 + (hk1 - hk0) * (i / 13);
      for (s = -1; s <= 1; s += 2) { p = hp(s * 50, 0, k); c.fillStyle = i % 2 ? '#5b534e' : '#4a4440'; ellipse(c, p[0], p[1], 7 * k, 3.5 * k); c.fill(); }
    }
    p = hp(0, 0, 1.72);
    c.fillStyle = rg(c, p[0], p[1], 0, 90, [[0, '#ffcf7a'], [0.4, '#c2501c'], [1, 'rgba(60,20,10,0)']]);
    ellipse(c, p[0], p[1], 90, 20); c.fill();
    c.fillStyle = '#20130b';
    for (i = 0; i < 5; i++) { c.save(); c.translate(p[0] + (i - 2) * 22, p[1] + 2); c.rotate((i - 2) * 0.4); c.fillRect(-28, -4, 56, 8); c.restore(); }
    // long tables along both sides with diners
    for (s = -1; s <= 1; s += 2) {
      var tk0 = 1.16, tk1 = Math.min(km, 3.4);
      var xi = s * 100, xo = s * 175, th = -52;
      var t0 = hp(xi, th, tk0), t1 = hp(xo, th, tk0), t2 = hp(xo, th, tk1), t3 = hp(xi, th, tk1);
      // far diners (outer side, behind the table)
      for (k = tk0 + 0.05; k < tk1; k += 0.16) {
        p = hp(s * 205, -20, k);
        if (burning) continue;
        bust(c, p[0], p[1], 34 * k, '#140d09', { cup: R.rnd() < 0.4, cupUp: R.rnd() < 0.3, lean: -s * 0.1, rim: '#ffa060', rimA: 0.35, rimDx: -s });
      }
      if (burning) {
        // the tables are overturned and broken
        c.save(); var mid = hp(s * 140, -20, 2.1); c.translate(mid[0], mid[1]); c.rotate(s * 0.35);
        c.fillStyle = '#2a1a10'; c.fillRect(-120, -18, 240, 26); c.fillStyle = '#1a100a'; c.fillRect(-110, 8, 14, 40); c.fillRect(90, 8, 14, 40);
        c.restore();
        continue;
      }
      quad(c, t0, t1, t2, t3); c.fillStyle = lg(c, 0, t0[1], 0, t3[1], [[0, '#4a3220'], [1, '#6b4a2e']]); c.fill();
      // table front (inner) face
      var b0 = hp(xi, 0, tk0), b3 = hp(xi, 0, tk1);
      quad(c, t0, t3, [t3[0], t3[1] + 10 * tk1], [t0[0], t0[1] + 10 * tk0]); c.fillStyle = '#24170e'; c.fill();
      // food and cups
      for (k = tk0 + 0.08; k < tk1; k += 0.11) {
        p = hp(s * (120 + R.rnd() * 40), th, k);
        var it = R.rnd();
        if (it < 0.35) { c.fillStyle = '#b5ad9c'; ellipse(c, p[0], p[1] - 1.5 * k, 7 * k, 2.2 * k); c.fill(); c.fillStyle = '#7a4a22'; ellipse(c, p[0], p[1] - 3 * k, 4.5 * k, 2 * k); c.fill(); }
        else if (it < 0.7) { c.fillStyle = '#5a3a1e'; c.fillRect(p[0] - 2 * k, p[1] - 9 * k, 4 * k, 9 * k); c.fillStyle = 'rgba(255,220,150,0.25)'; c.fillRect(p[0] - 2 * k, p[1] - 9 * k, 1.2 * k, 9 * k); }
        else { c.fillStyle = '#a07a40'; ellipse(c, p[0], p[1] - 2 * k, 6 * k, 3.5 * k); c.fill(); }
      }
      // near diners on the aisle side, seen from behind
      for (k = tk0 + 0.2; k < tk1; k += 0.42) {
        p = hp(s * 80, -10, k);
        bust(c, p[0], p[1] + 4 * k, 31 * k, '#0d0806', { lean: s * 0.08, rim: '#ff9a50', rimA: 0.5, rimDx: -s, cup: R.rnd() < 0.5, cupUp: R.rnd() < 0.4 });
      }
      void b0; void b3;
    }
    // pillars (two rows), drawn last so they stand in front
    for (i = 0; i < HALL_PILLARS.length; i++) {
      k = HALL_PILLARS[i];
      if (k > km) continue;
      for (s = -1; s <= 1; s += 2) {
        var pb = hp(s * 228, 0, k), pt = hp(s * 228, HCE + 6, k), pw = 15 * k;
        c.fillStyle = lg(c, pb[0] - pw, 0, pb[0] + pw, 0, s < 0 ? [[0, '#120b07'], [0.7, '#3a2616'], [1, '#6a4527']] : [[0, '#6a4527'], [0.3, '#3a2616'], [1, '#120b07']]);
        c.fillRect(pb[0] - pw, pt[1], pw * 2, pb[1] - pt[1]);
        c.fillStyle = 'rgba(0,0,0,0.4)';
        for (var bnd = 0; bnd < 3; bnd++) c.fillRect(pb[0] - pw, pt[1] + (pb[1] - pt[1]) * (0.18 + bnd * 0.03), pw * 2, 2 * k);
        if (!burning || i % 2) {
          var tp = hp(s * 212, -165, k);
          torchStatic(c, tp[0], tp[1], 13 * k, true);
        }
      }
    }
    if (burning) {
      // a fallen burning rafter across the hall
      p = hp(-250, -10, 2.3); q = hp(-40, -230, 1.5);
      c.strokeStyle = '#140b07'; c.lineWidth = 30; c.lineCap = 'butt'; line(c, p[0], p[1], q[0], q[1]);
      c.strokeStyle = 'rgba(255,110,30,0.75)'; c.lineWidth = 3; line(c, p[0] + 4, p[1] - 13, q[0] + 4, q[1] - 13);
      c.strokeStyle = 'rgba(255,80,20,0.35)'; c.lineWidth = 1.5;
      for (i = 0; i < 9; i++) { var f1 = i / 9; line(c, lerp(p[0], q[0], f1) - 6, lerp(p[1], q[1], f1) - 8, lerp(p[0], q[0], f1) + 6, lerp(p[1], q[1], f1) + 8); }
      // fallen shields, a broken spear
      shield(c, hp(60, 0, 2.6)[0], hp(60, 0, 2.6)[1] - 10, 30, SHIELD_SAXON[1], 3, 0.6);
      c.strokeStyle = '#1a120c'; c.lineWidth = 4; p = hp(-120, 0, 2.9); line(c, p[0], p[1], p[0] + 160, p[1] - 30);
    }
  }
  function haldwickHallFrame(c, V, R, t, burning) {
    var p, k, s, i;
    var hpos = hp(0, 0, 1.72);
    // hearth fire
    firelight(c, hpos[0], hpos[1] - 60, burning ? 520 : 420, t, 0, burning ? 0.35 : 0.3, '#ff8030');
    fire(c, hpos[0] - 30, hpos[1] + 2, burning ? 90 : 70, t, 0.4, { n: 5, w: 50 });
    fire(c, hpos[0] + 28, hpos[1] + 4, burning ? 80 : 60, t, 2.1, { n: 4, w: 40 });
    // torches on the pillars
    for (i = 0; i < HALL_PILLARS.length; i++) {
      k = HALL_PILLARS[i];
      if (burning && i % 2 === 0) continue;
      for (s = -1; s <= 1; s += 2) {
        p = hp(s * 212, -165, k);
        torchFlame(c, p[0], p[1], 13 * k, t, i * 1.7 + s);
      }
    }
    if (!burning) {
      // candles on the high table
      for (i = -3; i <= 3; i++) {
        var cx = i * 66, cy = -60;
        c.fillStyle = '#e8dcc0'; c.fillRect(cx - 2, cy, 4, 10);
        fire(c, cx, cy, 9, t, i * 2.3, { n: 1, w: 0, glow: 1.4, sparks: 0 });
      }
      // smoke haze gathering in the rafters
      smokeColumn(c, hpos[0], hpos[1] - 80, 380, t, 0.2, { n: 8, col: '#3a2a22', speed: 0.03, drift: 0.2, a: 0.28, w: 0.3, grow: 0.9 });
      warmFlicker(c, V, t, '#ff9040', 0.05);
    } else {
      // fire everywhere: rafters, walls, the back of the hall
      var spots = R.burnSpots;
      for (i = 0; i < spots.length; i++) {
        var sp = spots[i];
        fire(c, sp[0], sp[1], sp[2], t, i * 1.37, { n: sp[3], w: sp[2] * 0.7, wind: 0.05 * Math.sin(i), sparks: 3 });
      }
      smokeColumn(c, -200, -260, 500, t, 0.0, { n: 9, col: '#1c1414', speed: 0.05, drift: 0.6, a: 0.65, w: 0.4, grow: 0.8, lit: '#ff5a1a', litA: 0.6 });
      smokeColumn(c, 220, -300, 500, t, 0.5, { n: 9, col: '#1c1414', speed: 0.045, drift: -0.5, a: 0.65, w: 0.4, grow: 0.8, lit: '#ff5a1a', litA: 0.6 });
      // heavy smoke ceiling
      c.fillStyle = lg(c, 0, V.top, 0, -150, [[0, 'rgba(18,10,8,0.95)'], [1, 'rgba(30,16,10,0)']]);
      c.fillRect(V.L - 60, V.top - 60, V.R - V.L + 120, -150 - V.top + 60);
      warmFlicker(c, V, t, '#ff4a10', 0.1, 1.3);
    }
  }
  function burnSpots(V) {
    var km = hallKMax(V), arr = [];
    var defs = [[-HW, -260, 1.2], [HW, -250, 1.3], [-HW, -120, 2.0], [HW, -160, 1.8], [-120, HCE + 6, 1.32], [150, HCE + 6, 1.75], [0, HPK + 40, 1.3],
      [-HW, -60, 2.8], [HW, -80, 2.7], [-60, HCE + 6, 2.45], [-200, -300, 1.0], [200, -310, 1.0], [-250, -10, 2.3], [-120, -130, 1.85], [170, -20, 1.25], [-150, -20, 1.2]];
    for (var i = 0; i < defs.length; i++) {
      if (defs[i][2] > km) continue;
      var p = hp(defs[i][0], defs[i][1], defs[i][2]);
      arr.push([p[0], p[1], 58 * defs[i][2], 5]);
    }
    return arr;
  }
  defScene('haldwick_hall_feast', {
    ground: 0.5, groundTall: 0.42, focus: [0, -60], vignette: 0.65,
    layers: [
      { d: 0.6, paint: function (c, V, R) { haldwickHall(c, V, R, false); } },
      { d: 0.6, frame: function (c, V, R, t) { haldwickHallFrame(c, V, R, t, false); } }
    ]
  });
  defScene('haldwick_hall_burning', {
    ground: 0.5, groundTall: 0.42, focus: [0, -60], vignette: 0.7,
    prep: function (V, R) { R.burnSpots = burnSpots(V); },
    layers: [
      { d: 0.6, paint: function (c, V, R) {
        haldwickHall(c, V, R, true);
        // red smoke-filled air
        c.globalCompositeOperation = 'lighter';
        fullRect(c, V, 'rgba(120,30,10,0.18)');
        c.globalCompositeOperation = 'source-over';
      } },
      { d: 0.6, frame: function (c, V, R, t) { haldwickHallFrame(c, V, R, t, true); } }
    ]
  });

  // ==================================================================
  // HALDWICK YARD AT NIGHT: palisade, moon, the postern, torches
  // ==================================================================
  defScene('haldwick_yard_night', {
    ground: 0.66, groundTall: 0.6, focus: [60, -80], vignette: 0.62,
    prep: function (V, R, pr) {
      var r = mulberry(5);
      R.moon = [Math.min(V.R * 0.45, 380), V.tall ? -560 : -420];
      R.tw = makeTwinkles(r, V, 30, -180);
      R.clouds = makeCloudField(V, pr, 8, 5, V.tall ? -760 : -520, -300, '#1c2338', 0.6, '#b8c8e8', 0.3);
      R.gateX = V.tall ? 70 : 110;
      R.hallX = V.tall ? -330 : Math.max(-560, V.L + 260);
      R.puddles = makeGlints(r, 40, R.moon[0] * 0.4, 30, V.bot, 60, 200, 8);
      R.torches = [[R.gateX - 66, -150], [R.gateX + 66, -150], [R.gateX - 420, -150], [Math.min(V.R - 60, R.gateX + 330) - 40, -150]];
    },
    layers: [
      { d: 0.05, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#04060e'], [0.55, '#0d1630'], [1, '#22304f']]);
        stars(c, V, R.rnd, 300, -120);
        moon(c, R.moon[0], R.moon[1], 40, {});
      } },
      { d: 0.05, frame: function (c, V, R, t) { drawTwinkles(c, R.tw, t); } },
      { d: 0.12, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.4); } },
      { d: 0.3, paint: function (c, V, R) {
        // distant hill and roofs beyond the wall
        var f = makeRidge(77, -150, 60, 300, 3);
        ridgeFill(c, V, f, '#0c1222');
        ridgeRim(c, V, f, '#7f9ccc', 0.25, 1.2);
      } },
      { d: 0.55, paint: function (c, V, R) {
        var wallY = -30, wh = 170, gx = R.gateX;
        // walkway behind the palisade
        c.fillStyle = '#0d0a0a'; c.fillRect(V.L - 60, wallY - wh * 0.62, V.R - V.L + 120, 8);
        palisade(c, R.rnd, V.L - 60, V.R + 60, wallY, wh, { col: '#2a2019', light: '#9fb6dc', lightA: 0.16 });
        // the postern gate: small timber door with a heavy bar
        c.fillStyle = '#0d0907'; c.fillRect(gx - 36, wallY - 112, 72, 112);
        c.fillStyle = lg(c, gx - 30, 0, gx + 30, 0, [[0, '#3b2a1c'], [1, '#1d140d']]); c.fillRect(gx - 30, wallY - 104, 60, 104);
        c.strokeStyle = 'rgba(0,0,0,0.6)'; c.lineWidth = 1.5;
        for (var i = 1; i < 5; i++) line(c, gx - 30 + i * 12, wallY - 104, gx - 30 + i * 12, wallY);
        c.fillStyle = '#4a4440'; c.fillRect(gx - 30, wallY - 80, 60, 5); c.fillRect(gx - 30, wallY - 30, 60, 5);
        c.fillStyle = '#20160e'; c.fillRect(gx - 46, wallY - 58, 92, 11); // the bar
        c.fillStyle = '#5a5250'; c.fillRect(gx - 42, wallY - 62, 6, 19); c.fillRect(gx + 36, wallY - 62, 6, 19);
        c.fillStyle = '#140e0a'; c.fillRect(gx - 44, wallY - 122, 88, 12);
        c.fillStyle = rgba('#9fb6dc', 0.2); c.fillRect(gx - 30, wallY - 104, 8, 104);
        // gate tower on the right
        watchtower(c, Math.min(V.R - 60, gx + 330), wallY + 6, 260, '#17120f', '#9fb6dc', 0.18);
        // torch brackets
        for (i = 0; i < R.torches.length; i++) torchStatic(c, R.torches[i][0], R.torches[i][1], 17, true);
      } },
      { d: 0.55, frame: function (c, V, R, t) {
        for (var i = 0; i < R.torches.length; i++) torchFlame(c, R.torches[i][0], R.torches[i][1], 17, t, i * 2.1, 0.08);
      } },
      { d: 0.7, paint: function (c, V, R) {
        // the yard: trodden mud with moonlight
        c.fillStyle = lg(c, 0, -30, 0, V.bot, [[0, '#1b1a22'], [0.4, '#121117'], [1, '#07070a']]);
        c.fillRect(V.L - 60, -32, V.R - V.L + 120, V.bot + 100);
        // the palisade's moon shadow and ruts in the mud
        c.fillStyle = 'rgba(0,0,0,0.35)'; c.fillRect(V.L - 60, -32, V.R - V.L + 120, 40);
        c.strokeStyle = 'rgba(120,140,180,0.08)'; c.lineWidth = 3;
        for (var i = 0; i < 8; i++) { var ry2 = 20 + i * 34; c.beginPath(); c.moveTo(V.L - 60, ry2); c.quadraticCurveTo(0, ry2 + rr(R.rnd, -20, 20), V.R + 60, ry2 + rr(R.rnd, -30, 30)); c.stroke(); }
        var px, py;
        // puddles catching the moon
        for (i = 0; i < 4; i++) {
          px = R.moon[0] * 0.3 + rr(R.rnd, -260, 260); py = rr(R.rnd, 40, V.bot * 0.8);
          c.fillStyle = 'rgba(30,45,75,0.9)'; ellipse(c, px, py, rr(R.rnd, 40, 90), rr(R.rnd, 6, 10)); c.fill();
          c.fillStyle = 'rgba(170,195,235,0.25)'; ellipse(c, px + 6, py - 1, 14, 2); c.fill();
        }
        // cart, barrels and a hay heap by the wall
        var cx = R.gateX + 180;
        c.fillStyle = '#130e0b';
        c.fillRect(cx - 60, -60, 120, 14); c.fillRect(cx - 56, -76, 4, 18); c.fillRect(cx + 52, -76, 4, 18);
        c.lineWidth = 3; c.strokeStyle = '#130e0b'; circle(c, cx - 30, -36, 20); c.stroke(); line(c, cx + 60, -54, cx + 120, -20);
        c.lineWidth = 1.2; for (i = 0; i < 6; i++) line(c, cx - 30, -36, cx - 30 + Math.cos(i) * 20, -36 + Math.sin(i) * 20);
        for (i = 0; i < 3; i++) { var bx = R.gateX - 140 + i * 34; c.fillStyle = '#17110c'; ellipse(c, bx, -40, 15, 22); c.fill(); c.fillStyle = 'rgba(159,182,220,0.15)'; c.fillRect(bx - 13, -54, 6, 28); }
        c.fillStyle = '#231b10'; c.beginPath(); c.moveTo(R.gateX - 260, -28); c.quadraticCurveTo(R.gateX - 220, -90, R.gateX - 170, -28); c.fill();
      } },
      { d: 0.7, paint: function (c, V, R) {
        // the great hall, alive with the feast
        hall(c, R.rnd, R.hallX, 10, 460, 300, { style: 'saxon', wall: '#2a1e16', roofCol: ['#4a4038', '#16120f'], light: '#9fb6dc', lightA: 0.3, lightSide: 1, door: 1, windows: 1, doorX: 0.18 });
      } },
      { d: 0.7, frame: function (c, V, R, t) {
        var dx = R.hallX + 0.18 * 440;
        firelight(c, dx, -10, 170, t, 0.5, 0.35, '#ff9a40');
        c.fillStyle = 'rgba(255,170,80,' + (0.1 + 0.06 * flick(t, 2)).toFixed(3) + ')';
        c.beginPath(); c.moveTo(dx - 12, 10); c.lineTo(dx + 12, 10); c.lineTo(dx + 70, 90); c.lineTo(dx - 40, 90); c.closePath(); c.fill();
        smokeColumn(c, R.hallX, -240, 300, t, 0.3, { n: 7, col: '#2a2a33', speed: 0.03, drift: 0.4, a: 0.4, w: 0.12, grow: 0.5 });
        drawGlints(c, R.puddles, t, '#cfe0ff', 0.25);
      } },
      { d: 1, paint: function (c, V, R) {
        // foreground: a wood pile and a chopping block in shadow
        var fx0 = V.R - 170;
        c.fillStyle = '#080607';
        for (var i = 0; i < 4; i++) for (var j = 0; j < 4 - i; j++) { ellipse(c, fx0 + j * 34 + i * 17, V.bot - 30 - i * 26, 17, 13); c.fill(); }
        c.fillStyle = 'rgba(159,182,220,0.12)';
        for (i = 0; i < 4; i++) for (j = 0; j < 4 - i; j++) { ellipse(c, fx0 + j * 34 + i * 17 - 4, V.bot - 34 - i * 26, 8, 6); c.fill(); }
        c.fillStyle = '#080607'; c.fillRect(V.L + 60, V.bot - 70, 60, 70);
        c.strokeStyle = '#080607'; c.lineWidth = 6; line(c, V.L + 90, V.bot - 70, V.L + 130, V.bot - 130);
        poly(c, [V.L + 122, V.bot - 140, V.L + 150, V.bot - 150, V.L + 146, V.bot - 120, V.L + 130, V.bot - 124]); c.fill();
        grass(c, R.rnd, V.L - 20, V.R + 20, V.bot - 4, 16, '#0a0909', 140);
      } }
    ]
  });

  // ==================================================================
  // HALDWICK EXTERIOR BURNING
  // ==================================================================
  defScene('haldwick_exterior_burning', {
    ground: 0.7, groundTall: 0.62, focus: [0, -160], vignette: 0.65,
    prep: function (V, R) {
      R.hill = makeRidge(4, -60, 70, 380, 3);
      R.wallY = function (x) { return R.hill(x) - 4; };
      R.fires = [];
      var xs = [-260, -120, 20, 150, 290];
      for (var i = 0; i < xs.length; i++) R.fires.push([xs[i], R.hill(xs[i]) - (i === 2 ? 200 : 90), i === 2 ? 190 : 80 + (i % 2) * 30]);
    },
    layers: [
      { d: 0.05, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#050306'], [0.45, '#1e0a0c'], [0.8, '#5a1e12'], [1, '#9a3c18']]);
        stars(c, V, R.rnd, 80, -350, { a: 0.5 });
        glow(c, 0, -150, 700, '#ff5a1a', 0.3);
      } },
      { d: 0.2, paint: function (c, V, R) {
        // sea on the left, the beach with the raiders' ships
        c.fillStyle = lg(c, 0, -40, 0, 60, [[0, '#2a1416'], [1, '#120a0c']]);
        c.fillRect(V.L - 60, -40, V.R - V.L + 120, 120);
        for (var i = 0; i < 3; i++) longship(c, V.L * 0.7 + i * 120, -26 + i * 6, 170, { sil: '#0e0809', furled: true, shields: true });
      } },
      { d: 0.45, paint: function (c, V, R) {
        // headland with the burning fortress
        ridgeFill(c, V, R.hill, lg(c, 0, -160, 0, 60, [[0, '#0e0606'], [1, '#060304']]));
        ridgeRim(c, V, R.hill, '#ff6a2a', 0.35, 2);
        // buildings behind the wall
        hall(c, R.rnd, 20, R.hill(20) - 10, 380, 210, { style: 'saxon', wall: '#140b08', roofCol: ['#2a140c', '#120906'], light: '#ff6a2a', lightA: 0.45, lightSide: 1, door: 0.8, windows: 1, smokeHole: false });
        cottage(c, R.rnd, -230, R.hill(-230) - 10, 80, { wall: '#1a0e0a', roofCol: ['#2a160c', '#120906'], window: 0.9 });
        cottage(c, R.rnd, 260, R.hill(260) - 10, 90, { wall: '#1a0e0a', roofCol: ['#2a160c', '#120906'], window: 0.9 });
        // palisade following the hill
        for (var x = V.L - 40; x < V.R + 40; x += 15) {
          var y = R.hill(x) + 6, lh = 70 + (Math.sin(x * 0.7) + 1) * 4;
          c.fillStyle = '#0c0707'; poly(c, [x, y, x, y - lh, x + 7.5, y - lh - 9, x + 15, y - lh, x + 15, y]); c.fill();
          c.fillStyle = 'rgba(255,110,40,0.18)'; c.fillRect(x + 1, y - lh, 3, lh);
        }
        watchtower(c, -380, R.hill(-380) + 10, 170, '#0c0707', '#ff6a2a', 0.3);
        watchtower(c, 380, R.hill(380) + 10, 160, '#0c0707', '#ff6a2a', 0.3);
      } },
      { d: 0.45, frame: function (c, V, R, t) {
        for (var i = 0; i < R.fires.length; i++) {
          var f = R.fires[i];
          smokeColumn(c, f[0], f[1] - f[2] * 0.6, 520 + f[2], t, i * 0.21, { n: 9, col: '#160e0e', speed: 0.03, drift: 0.5, a: 0.6, w: 0.2, grow: 0.8, lit: '#ff4a10', litA: 0.9 });
        }
        for (i = 0; i < R.fires.length; i++) {
          var g = R.fires[i];
          fire(c, g[0], g[1] + g[2] * 0.4, g[2], t, i * 1.9, { n: 7, w: g[2] * 0.9, wind: 0.12, sparks: 6 });
        }
        fire(c, -380, R.hill(-380) - 160, 60, t, 7.1, { n: 4, w: 40, wind: 0.1 });
        fire(c, 380, R.hill(380) - 150, 55, t, 3.3, { n: 4, w: 40, wind: 0.1 });
        warmFlicker(c, V, t, '#ff4010', 0.06, 2);
      } },
      { d: 1, paint: function (c, V, R) {
        // foreground: the Danes on the slope watching it burn
        var gy = V.bot * 0.55 + 30;
        c.fillStyle = lg(c, 0, gy - 60, 0, V.bot, [[0, '#120908'], [1, '#050303']]);
        c.beginPath(); c.moveTo(V.L - 60, gy - 30); c.quadraticCurveTo(0, gy - 70, V.R + 60, gy - 20); c.lineTo(V.R + 60, V.bot + 60); c.lineTo(V.L - 60, V.bot + 60); c.fill();
        var xs = [V.L * 0.75, V.L * 0.5, V.R * 0.55, V.R * 0.8];
        var opts = [{ axe: true, helmet: true, cloak: true }, { spear: true, shield: true, helmet: true }, { spear: true, helmet: true, shield: true }, { axe: true, cloak: true, beard: true }];
        for (var i = 0; i < xs.length; i++) {
          var o = opts[i]; o.col = '#070404'; o.rim = '#ff6a2a'; o.rimA = 0.55; o.flip = xs[i] > 0;
          person(c, xs[i], gy - 30 + (i % 2) * 14, 260 + (i % 2) * 30, o);
        }
      } }
    ]
  });

  // --- Animals ----------------------------------------------------------
  // Horse in profile facing right. y = hooves, h = height to the top of the head.
  function horse(ctx, x, y, h, o) {
    o = o || {};
    var col = o.col || '#100b09';
    ctx.save(); ctx.translate(x, y); if (o.flip) ctx.scale(-1, 1);
    ctx.fillStyle = col; ctx.strokeStyle = col; ctx.lineCap = 'round';
    var st = o.stride || 0.08;
    // legs
    ctx.lineWidth = h * 0.045;
    line(ctx, 0.28 * h, -0.5 * h, 0.3 * h + st * h, -0.02 * h);
    line(ctx, 0.2 * h, -0.5 * h, 0.16 * h - st * h, -0.02 * h);
    line(ctx, -0.26 * h, -0.5 * h, -0.22 * h + st * h, -0.02 * h);
    line(ctx, -0.34 * h, -0.5 * h, -0.4 * h - st * h * 0.6, -0.02 * h);
    // body
    ellipse(ctx, -0.03 * h, -0.56 * h, 0.4 * h, 0.15 * h); ctx.fill();
    // neck + head
    ctx.beginPath(); ctx.moveTo(0.22 * h, -0.66 * h); ctx.quadraticCurveTo(0.36 * h, -0.9 * h, 0.44 * h, -0.98 * h);
    ctx.lineTo(0.62 * h, -0.84 * h); ctx.lineTo(0.6 * h, -0.78 * h); ctx.lineTo(0.47 * h, -0.84 * h); ctx.quadraticCurveTo(0.4 * h, -0.7 * h, 0.34 * h, -0.52 * h); ctx.closePath(); ctx.fill();
    poly(ctx, [0.43 * h, -0.98 * h, 0.45 * h, -1.06 * h, 0.48 * h, -0.97 * h]); ctx.fill();
    // mane and tail
    ctx.lineWidth = h * 0.03;
    ctx.beginPath(); ctx.moveTo(-0.42 * h, -0.6 * h); ctx.quadraticCurveTo(-0.55 * h, -0.45 * h, -0.5 * h, -0.28 * h); ctx.stroke();
    if (o.rider) person(ctx, -0.02 * h, -0.52 * h, h * 0.78, extend(o.rider, { sit: true }));
    ctx.restore();
  }
  function makeBirds(rnd, V, n, y0, y1) {
    var a = [];
    for (var i = 0; i < n; i++) a.push({ x: rr(rnd, V.L, V.R), y: rr(rnd, y0, y1), s: rr(rnd, 5, 11), sp: rr(rnd, 12, 30) * (rnd() < 0.5 ? 1 : -1), ph: rnd() * TAU, f: rr(rnd, 5, 8) });
    return a;
  }
  function drawBirds(ctx, V, arr, t, col) {
    var span = V.R - V.L + 200;
    ctx.strokeStyle = col; ctx.lineCap = 'round';
    for (var i = 0; i < arr.length; i++) {
      var b = arr[i];
      var x = V.L - 100 + ((((b.x - V.L + 100) + t * b.sp) % span) + span) % span;
      var y = b.y + Math.sin(t * 0.7 + b.ph) * 10;
      var w = Math.sin(t * b.f + b.ph) * 0.6;
      ctx.lineWidth = Math.max(1, b.s * 0.18);
      ctx.beginPath(); ctx.moveTo(x - b.s, y - b.s * w); ctx.quadraticCurveTo(x - b.s * 0.4, y - b.s * 0.3, x, y); ctx.quadraticCurveTo(x + b.s * 0.4, y - b.s * 0.3, x + b.s, y - b.s * w); ctx.stroke();
    }
  }

  // ==================================================================
  // LONGSHIP AT SEA, NIGHT: the boy carried away, Haldwick burning on the horizon
  // ==================================================================
  defScene('longship_sea_night', {
    ground: 0.56, groundTall: 0.52, focus: [0, -80], vignette: 0.65,
    prep: function (V, R, pr) {
      var r = mulberry(41);
      R.moon = [Math.min(V.R * 0.5, 420), V.tall ? -640 : -390];
      R.tw = makeTwinkles(r, V, 30, -150);
      R.clouds = makeCloudField(V, pr, 42, 6, V.tall ? -800 : -500, -160, '#141b30', 0.7, '#c0d0f0', 0.35);
      R.glints = makeGlints(r, 160, R.moon[0], 3, V.bot, 30, 260, 12);
      R.waves = makeWaves(r, V, 120, 4, V.bot);
      R.ship = unitSprite(V, pr, 760, 520, 380, 420, function (x) {
        longship(x, 0, 0, 560, { hull: '#1d1612', sail: ['#2e1210', '#4d4842'], light: '#b9cff2', lightA: 0.12, oars: true, crew: 10, billow: 0.1 });
      });
      R.burnX = V.tall ? V.L + 60 : V.L + Math.min(240, V.hw * 0.35);
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 4, [[0, '#02030a'], [0.5, '#0b1328'], [0.85, '#1a2440'], [1, '#282c44']]);
        glow(c, R.burnX, -10, 260, '#d0502a', 0.35);
        stars(c, V, R.rnd, 320, -60);
        moon(c, R.moon[0], R.moon[1], 36, {});
      } },
      { d: 0.04, frame: function (c, V, R, t) { drawTwinkles(c, R.tw, t); } },
      { d: 0.1, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 2.2); } },
      { d: 0.2, paint: function (c, V, R) {
        // the coast of Haldwick, low on the horizon
        c.fillStyle = '#0a0d18';
        c.beginPath(); c.moveTo(R.burnX - 220, 2); c.lineTo(R.burnX - 120, -12); c.lineTo(R.burnX - 40, -20); c.lineTo(R.burnX - 10, -30); c.lineTo(R.burnX + 40, -28); c.lineTo(R.burnX + 70, -14); c.lineTo(R.burnX + 200, 2); c.closePath(); c.fill();
      } },
      { d: 0.2, frame: function (c, V, R, t) {
        smokeColumn(c, R.burnX + 10, -40, 260, t, 0.4, { n: 8, col: '#2a2228', speed: 0.03, drift: 0.9, a: 0.45, w: 0.15, grow: 0.6, lit: '#ff5a1a', litA: 0.7 });
        fire(c, R.burnX + 10, -26, 16, t, 1, { n: 4, w: 24, glow: 2, sparks: 0 });
      } },
      { d: 0.35, paint: function (c, V, R) {
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#1b2644'], [0.2, '#0f1830'], [1, '#03050a']]);
        c.fillRect(V.L - 60, 0, V.R - V.L + 120, V.bot + 60);
        c.globalCompositeOperation = 'lighter';
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, 'rgba(160,190,235,0.28)'], [1, 'rgba(160,190,235,0.03)']]);
        c.beginPath(); c.moveTo(R.moon[0] - 20, 0); c.lineTo(R.moon[0] + 20, 0); c.lineTo(R.moon[0] + 260, V.bot); c.lineTo(R.moon[0] - 260, V.bot); c.closePath(); c.fill();
        c.globalCompositeOperation = 'source-over';
      } },
      { d: 0.45, frame: function (c, V, R, t) {
        drawWaves(c, V, R.waves, t * 1.6, '#6a86bb', '#020308', 0.4);
        drawGlints(c, R.glints, t, '#e4edff', 0.9);
      } },
      { d: 0.75, frame: function (c, V, R, t) {
        var bob = Math.sin(t * 1.1) * 7, roll = Math.sin(t * 0.8 + 1) * 0.03;
        var sx = V.tall ? 20 : -40;
        drawSprite(c, R.ship, sx, 110 + bob, roll, V.tall ? 0.72 : 1);
        // bow spray and wake
        c.fillStyle = 'rgba(190,210,245,0.22)';
        ellipse(c, sx + (V.tall ? 190 : 270), 112 + bob, 30 + Math.sin(t * 3) * 6, 7); c.fill();
        c.fillStyle = 'rgba(150,180,230,0.12)'; ellipse(c, sx - 60, 120 + bob, 300, 9); c.fill();
      } },
      { d: 1, frame: function (c, V, R, t) {
        // dark foreground swell
        c.fillStyle = '#020306';
        c.beginPath(); c.moveTo(V.L - 60, V.bot + 60);
        for (var x = V.L - 60; x <= V.R + 60; x += 20) c.lineTo(x, V.bot - 40 - 18 * Math.sin(x * 0.012 + t * 0.9) - 10 * Math.sin(x * 0.031 - t * 1.4));
        c.lineTo(V.R + 60, V.bot + 60); c.closePath(); c.fill();
      } }
    ]
  });

  // ==================================================================
  // LONGSHIP AT SEA, DAY: grey North Sea, striped sails, gulls
  // ==================================================================
  defScene('longship_sea_day', {
    ground: 0.58, groundTall: 0.52, focus: [0, -80], vignette: 0.4, grain: 0.4,
    prep: function (V, R, pr) {
      var r = mulberry(55);
      R.sun = [-Math.min(V.R * 0.35, 300), V.tall ? -620 : -380];
      R.clouds = makeCloudField(V, pr, 56, 7, V.tall ? -800 : -520, -120, '#8d97a6', 0.75, '#fff7e6', 0.35, 1.3);
      R.glints = makeGlints(r, 120, R.sun[0], 3, V.bot, 40, 280, 14);
      R.waves = makeWaves(r, V, 140, 4, V.bot);
      R.birds = makeBirds(r, V, 7, V.tall ? -500 : -330, -120);
      function mk(L, sail) { return unitSprite(V, pr, L * 1.36, L * 0.95, L * 0.68, L * 0.76, function (x) { longship(x, 0, 0, L, { hull: '#3a2a1f', sail: sail, light: '#fff4dc', lightA: 0.12, oars: true, crew: 8 }); }); }
      R.ships = [mk(480, ['#9b2a1e', '#e6dcc4']), mk(250, ['#24406a', '#e6dcc4']), mk(170, ['#9b2a1e', '#e6dcc4'])];
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 4, [[0, '#4f5a6b'], [0.5, '#8a96a6'], [1, '#c7c8c4']]);
        sun(c, R.sun[0], R.sun[1], 26, '#fff0c8', 0.8);
      } },
      { d: 0.06, paint: function (c, V, R) {
        rays(c, R.sun[0], R.sun[1], 900, Math.PI / 2 + 0.2, 1.2, 7, '#fff3d6', 0.1, R.rnd);
      } },
      { d: 0.1, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 2.5); } },
      { d: 0.2, paint: function (c, V, R) {
        // a grey-green coast with cliffs on the right
        var f = makeRidge(57, -4, 70, 220, 4);
        c.save(); c.beginPath(); c.rect(V.R * 0.1, -200, V.R, 210); c.clip();
        ridgeFill(c, V, function (x) { return f(x) - Math.max(0, (x - V.R * 0.1)) * 0.12; }, '#6c7a7c');
        ridgeFill(c, V, function (x) { return f(x) * 0.6 + 2 - Math.max(0, (x - V.R * 0.15)) * 0.06; }, '#5b6a6c');
        c.restore();
      } },
      { d: 0.35, paint: function (c, V, R) {
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#7d8f98'], [0.25, '#4f6670'], [1, '#1d2b33']]);
        c.fillRect(V.L - 60, 0, V.R - V.L + 120, V.bot + 60);
        c.globalCompositeOperation = 'lighter';
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, 'rgba(255,240,210,0.25)'], [1, 'rgba(255,240,210,0.02)']]);
        c.beginPath(); c.moveTo(R.sun[0] - 40, 0); c.lineTo(R.sun[0] + 40, 0); c.lineTo(R.sun[0] + 300, V.bot); c.lineTo(R.sun[0] - 300, V.bot); c.closePath(); c.fill();
        c.globalCompositeOperation = 'source-over';
      } },
      { d: 0.4, frame: function (c, V, R, t) {
        drawSprite(c, R.ships[2], V.tall ? -150 : -360 + t * 1.5 % 40, 14 + Math.sin(t * 1.2 + 2) * 1.5, Math.sin(t + 1) * 0.02, V.tall ? 0.8 : 1);
        drawSprite(c, R.ships[1], V.tall ? 150 : 290, 26 + Math.sin(t * 1.1 + 1) * 2.5, Math.sin(t * 0.9) * 0.025, V.tall ? 0.8 : 1);
        drawWaves(c, V, R.waves, t * 1.8, '#e9eef0', '#1a2a33', 0.45);
        drawGlints(c, R.glints, t, '#fff6e2', 0.8);
      } },
      { d: 0.8, frame: function (c, V, R, t) {
        var bob = Math.sin(t * 1.0) * 6;
        drawSprite(c, R.ships[0], V.tall ? -10 : -60, 120 + bob, Math.sin(t * 0.75 + 1) * 0.03, V.tall ? 0.7 : 1);
        c.fillStyle = 'rgba(240,245,248,0.35)'; ellipse(c, (V.tall ? 150 : 170), 120 + bob, 26 + Math.sin(t * 3) * 5, 6); c.fill();
        drawBirds(c, V, R.birds, t, '#2a2f36');
      } }
    ]
  });

  // ==================================================================
  // TRAINING YARD at Sigtrygg's steading
  // ==================================================================
  defScene('training_yard', {
    ground: 0.64, groundTall: 0.58, focus: [0, -90], vignette: 0.45,
    prep: function (V, R, pr) {
      R.clouds = makeCloudField(V, pr, 61, 6, V.tall ? -760 : -500, -220, '#9aa0a6', 0.7, '#fffaf0', 0.3, 1.2);
      R.birds = makeBirds(mulberry(3), V, 4, V.tall ? -500 : -380, -260);
      R.hallX = V.tall ? -120 : -Math.min(V.R * 0.45, 360);
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#5d6874'], [0.6, '#a2a9ad'], [1, '#d6d0c2']]);
        glow(c, V.R * 0.3, -260, 500, '#fff4d8', 0.35);
      } },
      { d: 0.1, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.5); drawBirds(c, V, R.birds, t, '#3a3a40'); } },
      { d: 0.2, paint: function (c, V, R) {
        var f1 = makeRidge(62, -110, 110, 420, 4), f2 = makeRidge(63, -50, 70, 300, 4);
        ridgeFill(c, V, f1, '#7d8a8c');
        ridgeFill(c, V, f2, '#5f6e62');
        c.fillStyle = 'rgba(40,52,40,0.8)';
        pineRow(c, V, R.rnd, -48, 30, 60, 22, '#3a4a3c', false, null, 20);
      } },
      { d: 0.45, paint: function (c, V, R) {
        // fields and the steading
        c.fillStyle = lg(c, 0, -40, 0, 40, [[0, '#6f6a48'], [1, '#5a5236']]);
        c.fillRect(V.L - 60, -40, V.R - V.L + 120, 100);
        var hl = hall(c, R.rnd, R.hallX, -30, 380, 170, { style: 'norse', roof: 'turf', light: '#fff2d0', lightA: 0.2, lightSide: -1, door: 0.4 });
        R.smoke = [R.hallX, hl.ridgeY];
        cottage(c, R.rnd, R.hallX + 290, -24, 90, { roofCol: ['#5a6a3a', '#2a3020'], light: '#fff2d0', lightA: 0.2 });
        // fence around the practice ground
        c.strokeStyle = '#3a2a1c'; c.lineWidth = 4;
        for (var x = V.L - 40; x < V.R + 40; x += 46) { line(c, x, -10, x, -46); }
        c.lineWidth = 3; line(c, V.L - 40, -38, V.R + 40, -38); line(c, V.L - 40, -22, V.R + 40, -22);
      } },
      { d: 0.45, frame: function (c, V, R, t) {
        if (R.smoke) smokeColumn(c, R.smoke[0], R.smoke[1], 220, t, 0.2, { n: 7, col: '#c8c8c8', speed: 0.035, drift: 0.6, a: 0.35, w: 0.1, grow: 0.45 });
      } },
      { d: 0.7, paint: function (c, V, R) {
        // packed earth, footprints, trampled grass at the edges
        c.fillStyle = lg(c, 0, -10, 0, V.bot, [[0, '#7a6a52'], [0.5, '#5d4e3b'], [1, '#3a3026']]);
        c.fillRect(V.L - 60, -10, V.R - V.L + 120, V.bot + 70);
        for (var i = 0; i < 160; i++) {
          var px = rr(R.rnd, V.L, V.R), py = rr(R.rnd, 0, V.bot);
          c.fillStyle = rgba(R.rnd() < 0.6 ? '#2a2018' : '#a89270', rr(R.rnd, 0.08, 0.2));
          ellipse(c, px, py, rr(R.rnd, 2, 6) * (1 + py / 200), rr(R.rnd, 1, 2.5) * (1 + py / 200), rr(R.rnd, -0.5, 0.5)); c.fill();
        }
        grass(c, R.rnd, V.L - 20, V.R + 20, -6, 14, '#5d6640', 160);
        // pell posts with hack marks
        var posts = [-260, -110, 60];
        for (i = 0; i < posts.length; i++) {
          var x = posts[i] * (V.tall ? 0.8 : 1), y = 30 + i * 18, h = 150;
          c.fillStyle = lg(c, x - 14, 0, x + 14, 0, [[0, '#6b5238'], [0.4, '#58432d'], [1, '#2c2016']]);
          c.fillRect(x - 14, y - h, 28, h);
          c.fillStyle = '#2b2016'; ellipse(c, x, y - h, 14, 4); c.fill();
          c.strokeStyle = 'rgba(230,210,170,0.55)'; c.lineWidth = 1.5;
          for (var k = 0; k < 9; k++) { var hy = y - h + 20 + rr(R.rnd, 0, h - 40); line(c, x - 12, hy, x + 10, hy + rr(R.rnd, -10, 10)); }
          c.fillStyle = 'rgba(0,0,0,0.3)'; ellipse(c, x + 30, y + 2, 40, 6); c.fill();
        }
        // weapon rack with spears and shields
        var rx = V.tall ? 230 : 300, ry = 60;
        c.fillStyle = '#3a2a1c'; c.fillRect(rx - 90, ry - 110, 8, 110); c.fillRect(rx + 82, ry - 110, 8, 110); c.fillRect(rx - 92, ry - 100, 184, 7); c.fillRect(rx - 92, ry - 40, 184, 6);
        c.strokeStyle = '#4a3624'; c.lineWidth = 4;
        for (i = 0; i < 6; i++) { var sx = rx - 70 + i * 27; line(c, sx, ry - 4, sx + 6, ry - 190); c.fillStyle = '#9aa0a6'; poly(c, [sx + 6, ry - 210, sx + 11, ry - 192, sx + 6, ry - 182, sx + 1, ry - 192]); c.fill(); }
        shield(c, rx - 40, ry - 10, 40, SHIELD_DANE[0], 0, 0.45);
        shield(c, rx + 40, ry - 8, 40, SHIELD_DANE[1], 3, 0.45);
        shield(c, rx + 0, ry + 6, 40, SHIELD_DANE[4], 2, 0.45);
        // straw target with arrows
        var tx = V.tall ? -230 : -470, ty = 70;
        c.fillStyle = '#b89a5a'; circle(c, tx, ty - 60, 46); c.fill();
        c.strokeStyle = '#8a6e3a'; c.lineWidth = 3; circle(c, tx, ty - 60, 32); c.stroke(); circle(c, tx, ty - 60, 16); c.stroke();
        c.fillStyle = '#9b2a1e'; circle(c, tx, ty - 60, 7); c.fill();
        c.strokeStyle = '#3a2a1c'; c.lineWidth = 6; line(c, tx - 30, ty, tx - 10, ty - 50); line(c, tx + 30, ty, tx + 10, ty - 50);
        c.strokeStyle = '#2a2018'; c.lineWidth = 2;
        for (i = 0; i < 4; i++) { var ax = tx + rr(R.rnd, -20, 20), ay = ty - 60 + rr(R.rnd, -20, 20); line(c, ax, ay, ax + 26, ay - 8); c.fillStyle = '#e8dcc0'; poly(c, [ax + 22, ay - 7, ax + 30, ay - 14, ax + 28, ay - 4]); c.fill(); }
        // a log bench and a water barrel
        c.fillStyle = '#4a3624'; c.fillRect(-40, 110, 200, 20); c.fillStyle = '#3a2a1c'; c.fillRect(-30, 128, 12, 20); c.fillRect(130, 128, 12, 20);
        c.fillStyle = '#4a3624'; ellipse(c, V.tall ? -60 : -560, 150, 30, 40); c.fill();
      } },
      { d: 1, paint: function (c, V, R) {
        // two young warriors sparring in the yard
        var bx = V.tall ? 40 : 120;
        person(c, bx - 60, 190, 230, { col: '#2a221c', shield: SHIELD_DANE[2], pat: 3, sword: true, arms: 'raise', stride: 0.12, rim: '#fff2d0', rimA: 0.35 });
        person(c, bx + 70, 196, 240, { col: '#241c17', shield: SHIELD_DANE[0], pat: 0, axe: true, flip: true, stride: 0.14, beard: true, rim: '#fff2d0', rimA: 0.35 });
      } }
    ]
  });

  // ==================================================================
  // BURNING FARMSTEAD (the first raid)
  // ==================================================================
  defScene('burning_farmstead', {
    ground: 0.64, groundTall: 0.58, focus: [-60, -100], vignette: 0.6,
    prep: function (V, R) {
      R.cotX = V.tall ? -80 : -180;
      R.barnX = V.tall ? 230 : 300;
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#120a14'], [0.4, '#3a1a20'], [0.75, '#8a3a22'], [1, '#c8682a']]);
        sun(c, V.R * 0.15, -30, 30, '#ff8a3a', 0.6);
      } },
      { d: 0.15, paint: function (c, V, R) {
        var f = makeRidge(71, -30, 60, 360, 4);
        ridgeFill(c, V, f, '#2a1418');
        bareTree(c, R.rnd, V.L * 0.6, f(V.L * 0.6) + 4, 120, '#1a0c10');
        bareTree(c, R.rnd, V.R * 0.7, f(V.R * 0.7) + 4, 100, '#1a0c10');
      } },
      { d: 0.4, paint: function (c, V, R) {
        // stubble field and the farm
        c.fillStyle = lg(c, 0, -14, 0, 80, [[0, '#3a2016'], [1, '#22140e']]);
        c.fillRect(V.L - 60, -14, V.R - V.L + 120, 120);
        c.strokeStyle = 'rgba(255,140,60,0.12)'; c.lineWidth = 1;
        for (var y = -10; y < 80; y += 6) line(c, V.L - 60, y, V.R + 60, y + 4);
        cottage(c, R.rnd, R.cotX, 10, 190, { wall: '#3a2418', roofCol: ['#4a2414', '#1a0c08'], door: 0.9, window: 0.9 });
        cottage(c, R.rnd, R.barnX, 0, 150, { wall: '#2e1c14', roofCol: ['#3a1c10', '#150a06'], door: 0.6 });
        // hay rick
        c.fillStyle = '#4a2a14'; c.beginPath(); c.moveTo(R.cotX - 200, 10); c.quadraticCurveTo(R.cotX - 160, -110, R.cotX - 120, 10); c.fill();
        // wattle fence
        c.strokeStyle = '#1e100a'; c.lineWidth = 3;
        for (var x = V.L - 20; x < V.R + 20; x += 26) line(c, x, 40, x + 2, 12);
        c.lineWidth = 2; for (var k = 0; k < 4; k++) line(c, V.L - 20, 18 + k * 6, V.R + 20, 18 + k * 6);
      } },
      { d: 0.4, frame: function (c, V, R, t) {
        smokeColumn(c, R.cotX, -170, 560, t, 0.1, { n: 11, col: '#1c1214', speed: 0.035, drift: 0.7, a: 0.7, w: 0.22, grow: 0.8, lit: '#ff5a1a', litA: 1 });
        smokeColumn(c, R.barnX, -110, 440, t, 0.6, { n: 9, col: '#1c1214', speed: 0.04, drift: 0.6, a: 0.6, w: 0.2, grow: 0.7, lit: '#ff5a1a', litA: 0.8 });
        fire(c, R.cotX - 40, -90, 120, t, 0.2, { n: 7, w: 120, wind: 0.15, sparks: 6 });
        fire(c, R.cotX + 50, -60, 90, t, 1.9, { n: 5, w: 80, wind: 0.15 });
        fire(c, R.barnX, -60, 80, t, 3.1, { n: 6, w: 100, wind: 0.15 });
        fire(c, R.cotX - 160, -20, 70, t, 4.4, { n: 5, w: 50, wind: 0.15 });
        warmFlicker(c, V, t, '#ff5a1a', 0.05, 1);
      } },
      { d: 0.8, paint: function (c, V, R) {
        c.fillStyle = lg(c, 0, 60, 0, V.bot, [[0, '#1a0e0a'], [1, '#070404']]);
        c.beginPath(); c.moveTo(V.L - 60, 70); c.quadraticCurveTo(0, 50, V.R + 60, 80); c.lineTo(V.R + 60, V.bot + 60); c.lineTo(V.L - 60, V.bot + 60); c.fill();
        grass(c, R.rnd, V.L - 20, V.R + 20, 72, 20, '#120806', 200);
        // a pitchfork left in the earth, a fallen bucket
        var px = V.tall ? 150 : 260;
        c.strokeStyle = '#140a06'; c.lineWidth = 4; line(c, px, 150, px + 40, 0);
        c.lineWidth = 2.5; line(c, px + 36, 4, px + 34, -30); line(c, px + 42, 6, px + 44, -28); line(c, px + 48, 8, px + 52, -24);
      } },
      { d: 1, paint: function (c, V, R) {
        // raiders: a rider and men with torches
        var hx = V.tall ? -170 : -440;
        horse(c, hx, 200, 260, { col: '#0a0606', rider: { col: '#0a0606', helmet: true, cloak: true, beard: true, spear: true } });
        person(c, V.tall ? 120 : 420, 230, 280, { col: '#0a0606', helmet: true, shield: true, arms: 'raise', axe: false, rim: '#ff6a2a', rimA: 0.6, rimDx: -1 });
      } },
      { d: 1, frame: function (c, V, R, t) {
        var tx = (V.tall ? 120 : 420) + 0.21 * 280, ty = 230 - 0.8 * 280 - 0.22 * 280;
        torchFlame(c, tx, ty, 22, t, 2.2, 0.15);
      } }
    ]
  });

  // ==================================================================
  // SIGTRYGG'S HALL AT YULE: a Norse longhall interior
  // ==================================================================
  var NVP = -190, NW = 300, NCE = -260, NPK = -430;
  function np(x, y, k) { return [x * k, NVP + (y - NVP) * k]; }
  function yuleKMax(V) { return Math.max(4, (V.bot - NVP) / -NVP + 0.3, V.hw / NW + 0.5, (V.top - NVP) / (NCE - NVP) + 0.3); }
  var YULE_POSTS = [1.25, 1.6, 2.1, 2.9, 4.2];
  defScene('sigtrygg_hall_yule', {
    ground: 0.5, groundTall: 0.42, focus: [0, -80], vignette: 0.65,
    prep: function (V, R) { R.km = yuleKMax(V); },
    layers: [
      { d: 0.6, paint: function (c, V, R) {
        var km = R.km, i, k, p, q, s;
        fullRect(c, V, '#0a0605');
        // roof
        quad(c, np(-NW, NCE, 1), np(0, NPK, 1), np(0, NPK, km), np(-NW, NCE, km)); c.fillStyle = '#150d08'; c.fill();
        quad(c, np(NW, NCE, 1), np(0, NPK, 1), np(0, NPK, km), np(NW, NCE, km)); c.fillStyle = '#100a06'; c.fill();
        c.strokeStyle = '#26180e';
        for (k = 1; k < km; k *= 1.12) { p = np(-NW, NCE, k); q = np(0, NPK, k); var r2 = np(NW, NCE, k); c.lineWidth = 2 * k; c.beginPath(); c.moveTo(p[0], p[1]); c.lineTo(q[0], q[1]); c.lineTo(r2[0], r2[1]); c.stroke(); }
        // walls (dark timber with woven hangings)
        for (s = -1; s <= 1; s += 2) {
          quad(c, np(s * NW, 0, 1), np(s * NW, NCE, 1), np(s * NW, NCE, km), np(s * NW, 0, km));
          c.fillStyle = lg(c, s * NW, 0, s * NW * 3, 0, [[0, '#3a2414'], [1, '#170d07']]); c.fill();
          // knotwork tapestry band along the wall
          quad(c, np(s * NW, -180, 1), np(s * NW, -120, 1), np(s * NW, -120, km), np(s * NW, -180, km));
          c.fillStyle = s < 0 ? '#5a1e16' : '#1e3a4a'; c.fill();
          c.strokeStyle = 'rgba(201,162,74,0.55)';
          for (k = 1.05; k < km; k *= 1.09) { p = np(s * NW, -170, k); q = np(s * NW, -130, k * 1.045); c.lineWidth = 1.2 * k; line(c, p[0], p[1], q[0], q[1]); p = np(s * NW, -130, k); q = np(s * NW, -170, k * 1.045); line(c, p[0], p[1], q[0], q[1]); }
        }
        // back wall with the high seat
        c.beginPath(); c.moveTo(-NW, 0); c.lineTo(-NW, NCE); c.lineTo(0, NPK); c.lineTo(NW, NCE); c.lineTo(NW, 0); c.closePath();
        c.fillStyle = rg(c, 0, -60, 20, 380, [[0, '#6a4220'], [1, '#26160b']]); c.fill();
        c.save(); c.clip(); c.strokeStyle = 'rgba(0,0,0,0.35)'; c.lineWidth = 1; for (var x = -NW + 8; x < NW; x += 12) line(c, x, NPK, x, 0); c.restore();
        // great antlers and crossed axes above the high seat
        c.strokeStyle = '#d9c9a4'; c.lineWidth = 4; c.lineCap = 'round';
        for (s = -1; s <= 1; s += 2) {
          c.beginPath(); c.moveTo(s * 8, -250); c.quadraticCurveTo(s * 60, -260, s * 90, -320); c.stroke();
          c.lineWidth = 3; line(c, s * 40, -258, s * 50, -300); line(c, s * 66, -276, s * 92, -290); line(c, s * 80, -300, s * 70, -336); c.lineWidth = 4;
        }
        c.fillStyle = '#d9c9a4'; ellipse(c, 0, -248, 14, 10); c.fill();
        // high-seat pillars carved with serpents
        for (s = -1; s <= 1; s += 2) {
          c.fillStyle = lg(c, s * 70 - 12, 0, s * 70 + 12, 0, [[0, '#2a180c'], [0.5, '#7a4e26'], [1, '#2a180c']]);
          c.fillRect(s * 70 - 12, -230, 24, 230);
          c.strokeStyle = 'rgba(20,10,4,0.7)'; c.lineWidth = 2;
          for (var j = 0; j < 7; j++) { c.beginPath(); c.arc(s * 70, -210 + j * 30, 9, 0.3, Math.PI * 1.3); c.stroke(); }
          c.fillStyle = PAL.gold; c.beginPath(); c.arc(s * 70, -236, 13, Math.PI, 0); c.fill();
        }
        c.fillStyle = '#2a1a0e'; c.fillRect(-46, -150, 92, 150);
        c.fillStyle = '#5a1e16'; c.fillRect(-38, -140, 76, 90);
        c.fillStyle = '#3a2614'; c.fillRect(-50, -60, 100, 14);
        c.fillStyle = '#c9c0b0'; ellipse(c, 0, -52, 40, 8); c.fill(); // fur on the seat
        // shields along the walls, above the benches
        for (i = 0; i < 9; i++) {
          k = 1.1 + i * 0.36; if (k > km) break;
          for (s = -1; s <= 1; s += 2) {
            p = np(s * NW, -210, k);
            c.save(); c.translate(p[0] - s * 2 * k, p[1]); c.scale(0.45, 1);
            shield(c, 0, 0, 24 * k, SHIELD_DANE[(i + (s > 0 ? 3 : 0)) % SHIELD_DANE.length], i % 6, 0.4);
            c.restore();
          }
        }
        // tie beams with evergreen garlands
        for (i = 0; i < YULE_POSTS.length; i++) {
          k = YULE_POSTS[i]; if (k > km) continue;
          p = np(-NW, NCE + 10, k); q = np(NW, NCE + 10, k);
          c.fillStyle = '#1e1209'; c.fillRect(p[0], p[1] - 6 * k, q[0] - p[0], 12 * k);
          // carved dragon heads at the beam ends
          c.fillStyle = '#3a2412';
          for (s = -1; s <= 1; s += 2) { var e = s < 0 ? p : q; poly(c, [e[0] - s * 4 * k, e[1] - 6 * k, e[0] - s * 30 * k, e[1] - 4 * k, e[0] - s * 36 * k, e[1] + 6 * k, e[0] - s * 4 * k, e[1] + 6 * k]); c.fill(); }
          // garland swag
          c.strokeStyle = '#1f3a1e'; c.lineWidth = 7 * k;
          c.beginPath(); c.moveTo(p[0] + 40 * k, p[1] + 4 * k); c.quadraticCurveTo(0, p[1] + 60 * k, q[0] - 40 * k, q[1] + 4 * k); c.stroke();
          c.strokeStyle = '#2e5a2a'; c.lineWidth = 2 * k; c.setLineDash([3 * k, 4 * k]);
          c.beginPath(); c.moveTo(p[0] + 40 * k, p[1] + 2 * k); c.quadraticCurveTo(0, p[1] + 57 * k, q[0] - 40 * k, q[1] + 2 * k); c.stroke(); c.setLineDash([]);
          c.fillStyle = '#b8261c';
          for (j = 1; j < 8; j++) { var u = j / 8, bx = lerp(p[0] + 40 * k, q[0] - 40 * k, u), by = p[1] + 4 * k + 56 * k * 4 * u * (1 - u) * 0.95; circle(c, bx, by + 3 * k, 2.4 * k); c.fill(); }
        }
        // floor of beaten earth
        quad(c, np(-NW, 0, 1), np(NW, 0, 1), np(NW, 0, km), np(-NW, 0, km));
        c.fillStyle = rg(c, 0, 130, 20, 520, [[0, '#5a3a1e'], [0.6, '#2a1a0e'], [1, '#120a05']]); c.fill();
        // raised side platforms (benches) with feasting warriors facing the fire
        for (s = -1; s <= 1; s += 2) {
          quad(c, np(s * NW, -50, 1), np(s * 200, -50, 1), np(s * 200, -50, km), np(s * NW, -50, km)); c.fillStyle = '#4a2e18'; c.fill();
          quad(c, np(s * 200, -50, 1), np(s * 200, 0, 1), np(s * 200, 0, km), np(s * 200, -50, km)); c.fillStyle = '#26170c'; c.fill();
          for (k = 1.12; k < km; k += 0.17) {
            p = np(s * 240, -50, k);
            bust(c, p[0], p[1], 40 * k, '#120b07', { lean: -s * 0.12, cup: R.rnd() < 0.5, cupUp: R.rnd() < 0.35, helmet: R.rnd() < 0.12, rim: '#ffb060', rimA: 0.55, rimDx: -s });
          }
        }
        // the long hearth down the centre
        var hk0 = 1.3, hk1 = 2.5;
        quad(c, np(-55, 0, hk0), np(55, 0, hk0), np(55, 0, hk1), np(-55, 0, hk1)); c.fillStyle = '#1a100a'; c.fill();
        for (i = 0; i < 18; i++) { k = hk0 + (hk1 - hk0) * i / 17; for (s = -1; s <= 1; s += 2) { p = np(s * 58, 0, k); c.fillStyle = i % 2 ? '#5a524c' : '#47403c'; ellipse(c, p[0], p[1], 7 * k, 3.5 * k); c.fill(); } }
        p = np(0, 0, 1.75); c.fillStyle = rg(c, p[0], p[1], 0, 120, [[0, '#ffd890'], [0.4, '#c8561c'], [1, 'rgba(60,20,10,0)']]); ellipse(c, p[0], p[1], 120, 26); c.fill();
        // cauldron on a tripod
        p = np(0, 0, 1.45);
        c.strokeStyle = '#120a06'; c.lineWidth = 3; line(c, p[0] - 40, p[1] + 6, p[0], p[1] - 90); line(c, p[0] + 40, p[1] + 6, p[0], p[1] - 90);
        c.lineWidth = 1.5; line(c, p[0], p[1] - 90, p[0], p[1] - 52);
        c.fillStyle = '#1a1614'; c.beginPath(); c.arc(p[0], p[1] - 40, 22, 0, Math.PI); c.fill(); c.fillRect(p[0] - 24, p[1] - 44, 48, 6);
        // straw Yule goat
        p = np(-110, 0, 2.3);
        c.fillStyle = '#c9a25a'; c.strokeStyle = '#c9a25a'; c.lineWidth = 5; c.lineCap = 'round';
        ellipse(c, p[0], p[1] - 60, 42, 16); c.fill();
        line(c, p[0] - 26, p[1] - 50, p[0] - 30, p[1]); line(c, p[0] + 26, p[1] - 50, p[0] + 30, p[1]); line(c, p[0] - 12, p[1] - 50, p[0] - 10, p[1]); line(c, p[0] + 12, p[1] - 50, p[0] + 14, p[1]);
        line(c, p[0] + 34, p[1] - 66, p[0] + 50, p[1] - 100); ellipse(c, p[0] + 56, p[1] - 104, 12, 8, 0.3); c.fill();
        c.lineWidth = 3; c.beginPath(); c.moveTo(p[0] + 52, p[1] - 110); c.quadraticCurveTo(p[0] + 40, p[1] - 140, p[0] + 26, p[1] - 128); c.stroke();
        c.strokeStyle = '#b8261c'; c.lineWidth = 3; line(c, p[0] - 10, p[1] - 74, p[0] - 10, p[1] - 46); line(c, p[0] + 10, p[1] - 74, p[0] + 10, p[1] - 46);
        // roof posts
        for (i = 0; i < YULE_POSTS.length; i++) {
          k = YULE_POSTS[i]; if (k > km) continue;
          for (s = -1; s <= 1; s += 2) {
            var pb = np(s * 175, 0, k), pt = np(s * 175, NCE + 10, k), pw = 13 * k;
            c.fillStyle = lg(c, pb[0] - pw, 0, pb[0] + pw, 0, s < 0 ? [[0, '#140b06'], [0.7, '#4a2c16'], [1, '#8a5a2e']] : [[0, '#8a5a2e'], [0.3, '#4a2c16'], [1, '#140b06']]);
            c.fillRect(pb[0] - pw, pt[1], pw * 2, pb[1] - pt[1]);
            c.strokeStyle = 'rgba(20,10,4,0.55)'; c.lineWidth = 1.5 * k;
            for (j = 0; j < 4; j++) { var yy = pt[1] + (pb[1] - pt[1]) * (0.2 + j * 0.05); c.beginPath(); c.moveTo(pb[0] - pw, yy); c.quadraticCurveTo(pb[0], yy + 6 * k, pb[0] + pw, yy); c.stroke(); }
            if (i < 3) { var lp = np(s * 160, -150, k); c.fillStyle = '#1a120c'; c.fillRect(lp[0] - 3 * k, lp[1], 6 * k, 8 * k); }
          }
        }
      } },
      { d: 0.6, frame: function (c, V, R, t) {
        var p = np(0, 0, 1.75), i, k, s;
        firelight(c, p[0], p[1] - 80, 520, t, 0, 0.34, '#ff9040');
        fire(c, p[0] - 60, p[1] + 2, 70, t, 0.1, { n: 5, w: 60 });
        fire(c, p[0] + 10, p[1] + 6, 90, t, 1.3, { n: 6, w: 70 });
        fire(c, p[0] + 75, p[1] + 4, 60, t, 2.7, { n: 4, w: 50 });
        // oil lamps on the posts
        for (i = 0; i < 3; i++) { k = YULE_POSTS[i]; for (s = -1; s <= 1; s += 2) { var lp = np(s * 160, -150, k); fire(c, lp[0], lp[1], 9 * k, t, i * 1.3 + s, { n: 2, w: 3 * k, glow: 1.6, sparks: 0 }); } }
        // candles beside the high seat
        for (s = -1; s <= 1; s += 2) for (i = 0; i < 3; i++) { var cx = s * (100 + i * 22), cy = -70 - i * 8; c.fillStyle = '#e8dcc0'; c.fillRect(cx - 2, cy, 4, 14); fire(c, cx, cy, 10, t, i + s * 2, { n: 1, w: 0, glow: 1.4, sparks: 0 }); }
        smokeColumn(c, p[0], p[1] - 100, 360, t, 0.3, { n: 8, col: '#3a2a20', speed: 0.03, drift: 0.15, a: 0.26, w: 0.3, grow: 0.9 });
        warmFlicker(c, V, t, '#ffa050', 0.05);
      } }
    ]
  });

  // ==================================================================
  // HOLMGANG AT DAWN: a cloak pegged on frosted ground, hazel poles, watchers
  // ==================================================================
  defScene('holmgang_dawn', {
    ground: 0.6, groundTall: 0.55, focus: [0, -40], vignette: 0.5,
    prep: function (V, R, pr) {
      R.sun = [V.tall ? -60 : -180, -40];
      R.clouds = makeCloudField(V, pr, 81, 5, V.tall ? -700 : -440, -160, '#8a6a7a', 0.6, '#ffd2a0', 0.5);
      R.birds = makeBirds(mulberry(8), V, 5, V.tall ? -520 : -360, -200);
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#2a2a4a'], [0.45, '#6a5070'], [0.75, '#d08a7a'], [0.92, '#f4b880'], [1, '#ffe0a8']]);
        sun(c, R.sun[0], R.sun[1], 34, '#ffc070', 1);
      } },
      { d: 0.08, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.2); drawBirds(c, V, R.birds, t, '#3a2a3a'); } },
      { d: 0.2, paint: function (c, V, R) {
        var f1 = makeRidge(82, -26, 70, 360, 4), f2 = makeRidge(83, -4, 40, 240, 4);
        ridgeFill(c, V, f1, '#7a6080');
        ridgeFill(c, V, f2, '#5a4a62');
        pineRow(c, V, R.rnd, -2, 26, 50, 18, '#3e3450', false, null, 10);
        c.fillStyle = lg(c, 0, -60, 0, 20, [[0, 'rgba(255,220,200,0)'], [1, 'rgba(255,220,200,0.45)']]);
        c.fillRect(V.L - 60, -60, V.R - V.L + 120, 80);
      } },
      { d: 0.5, paint: function (c, V, R) {
        // frosted meadow
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#a8a0b0'], [0.3, '#6e6878'], [1, '#2a2632']]);
        c.fillRect(V.L - 60, 0, V.R - V.L + 120, V.bot + 60);
        c.globalCompositeOperation = 'lighter';
        // low sun glancing across the snow: a soft, wide sheen rather than a hard path
        c.save(); c.translate(R.sun[0], 0); c.scale(1, 0.32);
        var sg = c.createRadialGradient(0, 0, 10, 0, 0, 900);
        sg.addColorStop(0, 'rgba(255,200,140,0.42)'); sg.addColorStop(0.35, 'rgba(255,190,140,0.16)'); sg.addColorStop(1, 'rgba(255,190,140,0)');
        c.fillStyle = sg; c.fillRect(-1600, 0, 3200, (V.bot + 60) / 0.32);
        c.restore();
        c.globalCompositeOperation = 'source-over';
        for (var i = 0; i < 300; i++) { var fx = rr(R.rnd, V.L, V.R), fy = rr(R.rnd, 2, V.bot); c.fillStyle = rgba('#ffffff', rr(R.rnd, 0.1, 0.5)); c.fillRect(fx, fy, 1.4, 1.4); }
        // the holm: a cloak pegged to the ground (perspective), ringed by hazel poles and rope
        var cx = 0, cy = 90, w0 = 150, w1 = 230, d = 70;
        c.fillStyle = 'rgba(0,0,0,0.25)'; poly(c, [cx - w0 - 10, cy - d + 6, cx + w0 + 10, cy - d + 6, cx + w1 + 14, cy + d + 8, cx - w1 - 14, cy + d + 8]); c.fill();
        c.fillStyle = '#6a2a24'; poly(c, [cx - w0, cy - d, cx + w0, cy - d, cx + w1, cy + d, cx - w1, cy + d]); c.fill();
        c.strokeStyle = '#c9a24a'; c.lineWidth = 3; poly(c, [cx - w0 + 10, cy - d + 6, cx + w0 - 10, cy - d + 6, cx + w1 - 14, cy + d - 6, cx - w1 + 14, cy + d - 6]); c.stroke();
        c.fillStyle = 'rgba(255,210,160,0.18)'; poly(c, [cx - w0, cy - d, cx - 40, cy - d, cx - 120, cy + d, cx - w1, cy + d]); c.fill();
        // pegs at the corners
        c.fillStyle = '#2a1a10'; [[-w0, -d], [w0, -d], [w1, d], [-w1, d]].forEach(function (pt) { c.fillRect(cx + pt[0] - 3, cy + pt[1] - 10, 6, 12); });
        // hazel poles in a wider square
        var poles = [];
        for (var j = 0; j <= 6; j++) { var u = j / 6; poles.push([lerp(-290, 290, u), cy - 120, 0.75]); poles.push([lerp(-420, 420, u), cy + 130, 1.15]); }
        for (j = 1; j < 3; j++) { var v = j / 3; poles.push([lerp(-290, -420, v), lerp(cy - 120, cy + 130, v), lerp(0.75, 1.15, v)]); poles.push([lerp(290, 420, v), lerp(cy - 120, cy + 130, v), lerp(0.75, 1.15, v)]); }
        poles.sort(function (a, b) { return a[1] - b[1]; });
        R.poles = poles;
        c.strokeStyle = 'rgba(60,40,30,0.8)'; c.lineWidth = 1.2;
        c.beginPath(); c.moveTo(-290, cy - 120 - 48 * 0.75); c.lineTo(290, cy - 120 - 48 * 0.75); c.stroke();
        for (j = 0; j < poles.length; j++) {
          var pp = poles[j], ph = 70 * pp[2];
          c.strokeStyle = '#3a2618'; c.lineWidth = 4 * pp[2]; line(c, pp[0], pp[1], pp[0] + 2, pp[1] - ph);
          c.fillStyle = '#5a7a3a'; circle(c, pp[0] + 2, pp[1] - ph - 2, 4 * pp[2]); c.fill();
        }
        c.strokeStyle = 'rgba(60,40,30,0.8)'; c.lineWidth = 1.5;
        c.beginPath(); c.moveTo(-420, cy + 130 - 48 * 1.15); c.lineTo(420, cy + 130 - 48 * 1.15); c.stroke();
      } },
      { d: 0.7, paint: function (c, V, R) {
        // watchers on both sides
        var rnd = R.rnd;
        for (var s = -1; s <= 1; s += 2) {
          for (var i = 0; i < 9; i++) {
            var x = s * (330 + i * 46 + rr(rnd, -10, 10)), y = 20 + (i % 3) * 30 + rr(rnd, -6, 6), h = 150 + (i % 3) * 30;
            person(c, x, y, h, { col: '#1e1822', helmet: rnd() < 0.5, spear: rnd() < 0.4, shield: rnd() < 0.3, cloak: rnd() < 0.6, beard: rnd() < 0.5, flip: s > 0, rim: '#ffc890', rimA: 0.45, rimDx: s < 0 ? 1 : -1, dress: rnd() < 0.15 });
          }
        }
      } },
      { d: 0.7, frame: function (c, V, R, t) {
        // breath steam rising from the crowd
        for (var s = -1; s <= 1; s += 2) for (var i = 0; i < 4; i++) {
          var x = s * (340 + i * 92), age = ((t * 0.25 + i * 0.27 + (s > 0 ? 0.5 : 0)) % 1);
          c.globalAlpha = 0.25 * Math.sin(age * Math.PI);
          spr(c, puffSprite('#ffffff', i % 3), x + s * -20 - age * 20 * s, -130 - age * 40, 30 + age * 40, 30 + age * 40);
        }
        c.globalAlpha = 1;
      } }
    ]
  });

  // ==================================================================
  // SIGTRYGG'S STEADING (winter dusk / spring morning)
  // ==================================================================
  function steadingPaint(c, V, R, winter) {
    var rnd = R.rnd, i;
    var snow = winter ? '#dfe7f1' : null;
    var hx = R.hallX;
    // valley floor
    c.fillStyle = winter ? lg(c, 0, -20, 0, V.bot, [[0, '#9eacc4'], [0.4, '#8090a8'], [1, '#4a5468']]) : lg(c, 0, -20, 0, V.bot, [[0, '#8aa058'], [0.4, '#6a8a40'], [1, '#3a5228']]);
    c.fillRect(V.L - 60, -24, V.R - V.L + 120, V.bot + 90);
    // a river winding through the valley
    c.fillStyle = winter ? '#6f8098' : '#7fa0b8';
    c.beginPath(); c.moveTo(V.L - 60, 8); c.bezierCurveTo(V.L * 0.4, 0, V.L * 0.1, 30, 120, 22); c.bezierCurveTo(V.R * 0.5, 14, V.R * 0.8, 40, V.R + 60, 30);
    c.lineTo(V.R + 60, 44); c.bezierCurveTo(V.R * 0.8, 56, V.R * 0.5, 30, 120, 38); c.bezierCurveTo(V.L * 0.1, 46, V.L * 0.4, 16, V.L - 60, 22); c.closePath(); c.fill();
    if (winter) { c.fillStyle = 'rgba(230,240,250,0.5)'; ellipse(c, 20, 30, 120, 4); c.fill(); }
    // plough field or snowy furrows
    c.strokeStyle = winter ? 'rgba(80,95,125,0.35)' : 'rgba(70,52,30,0.55)'; c.lineWidth = 2;
    for (i = 0; i < 12; i++) { var fy = 60 + i * 9; line(c, V.R * 0.1, fy, V.R + 60, fy + 18); }
    if (!winter) { c.fillStyle = 'rgba(90,62,36,0.45)'; poly(c, [V.R * 0.1, 56, V.R + 60, 70, V.R + 60, 190, V.R * 0.1, 166]); c.fill(); }
    // outbuildings and the longhouse
    cottage(c, rnd, hx + 330, -8, 100, { wall: '#5a4634', roofCol: winter ? ['#cfd9e6', '#8a96aa'] : ['#5a6a3a', '#2a3020'], snow: winter, window: winter ? 0.8 : 0 });
    cottage(c, rnd, hx - 290, -14, 80, { wall: '#4a3a2a', roofCol: winter ? ['#cfd9e6', '#8a96aa'] : ['#6a5a34', '#2f2416'], snow: winter });
    var hl = hall(c, rnd, hx, 10, 460, 200, { style: 'norse', roof: 'turf', roofCol: winter ? ['#4a5040', '#1e2018'] : ['#4f6a2e', '#26341a'], snow: snow, door: winter ? 1 : 0.15, windows: winter ? 0.9 : 0, light: winter ? '#b8c8e8' : '#fff4d8', lightA: 0.25, lightSide: 1 });
    R.smoke = [hx, hl.ridgeY - 4]; R.door = [hl.doorX, 10];
    // fences
    c.strokeStyle = '#2a1e14'; c.lineWidth = 3;
    for (var x = V.L - 20; x < hx - 120; x += 34) { line(c, x, 70, x, 40); if (winter) { c.fillStyle = snow; c.fillRect(x - 3, 38, 6, 3); } }
    line(c, V.L - 20, 50, hx - 120, 50); line(c, V.L - 20, 60, hx - 120, 60);
    if (winter) { c.strokeStyle = snow; c.lineWidth = 2; line(c, V.L - 20, 48, hx - 120, 48); }
    // woodpile, cart, sheep or snowdrifts
    c.fillStyle = '#3a2a1c';
    for (i = 0; i < 6; i++) { ellipse(c, hx + 160 + (i % 3) * 16 + (i > 2 ? 8 : 0), -2 - (i > 2 ? 14 : 0), 8, 7); c.fill(); }
    if (winter) { c.fillStyle = snow; ellipse(c, hx + 176, -22, 30, 6); c.fill(); }
    if (!winter) {
      for (i = 0; i < 9; i++) {
        var sx = rr(rnd, V.L + 40, hx - 140), sy = rr(rnd, 80, 160);
        c.fillStyle = '#e8e2d2'; ellipse(c, sx, sy, 12, 7); c.fill();
        c.fillStyle = '#2a2420'; ellipse(c, sx + 11, sy - 3, 4, 3.5); c.fill(); c.fillRect(sx - 7, sy + 4, 2, 6); c.fillRect(sx + 5, sy + 4, 2, 6);
      }
      // spring blossoms
      for (i = 0; i < 4; i++) leafyTree(c, rnd, hx + 220 + i * 90 * (V.tall ? 0.5 : 1), -6 + (i % 2) * 10, 110 + (i % 2) * 30, '#7aa04a', '#f2d6e2', '#3a2a1c');
      grass(c, rnd, V.L - 20, V.R + 20, 200, 14, '#4a6a2a', 260);
    } else {
      for (i = 0; i < 3; i++) bareTree(c, rnd, hx + 240 + i * 110 * (V.tall ? 0.5 : 1), -2 + i * 6, 120 + i * 20, '#2a2a34', snow, 6);
      c.fillStyle = 'rgba(255,255,255,0.35)';
      for (i = 0; i < 160; i++) { c.fillRect(rr(rnd, V.L, V.R), rr(rnd, -20, V.bot), 1.5, 1.5); }
    }
  }
  function steadingScene(winter) {
    return {
      ground: 0.62, groundTall: 0.56, focus: [-80, -80], vignette: winter ? 0.6 : 0.4,
      prep: function (V, R, pr) {
        R.hallX = V.tall ? -110 : -Math.min(V.R * 0.25, 200);
        R.clouds = winter ? makeCloudField(V, pr, 91, 6, V.tall ? -760 : -480, -200, '#4a5470', 0.6, '#f0a890', 0.25, 1.4)
          : makeCloudField(V, pr, 92, 7, V.tall ? -760 : -480, -200, '#ffffff', 0.85, '#ffffff', 0.4, 1.2);
        R.birds = makeBirds(mulberry(winter ? 4 : 5), V, winter ? 3 : 6, V.tall ? -560 : -400, -200);
      },
      layers: [
        { d: 0.04, paint: function (c, V, R) {
          if (winter) {
            vGrad(c, V, V.top, 0, [[0, '#1a2240'], [0.5, '#4a5478'], [0.85, '#c08090'], [1, '#f0b090']]);
            stars(c, V, R.rnd, 70, -300, { a: 0.6 });
          } else {
            vGrad(c, V, V.top, 0, [[0, '#4a7ab0'], [0.6, '#8ab4d8'], [1, '#dbe8ec']]);
            sun(c, V.R * 0.5, V.tall ? -700 : -420, 28, '#fff6d8', 0.9);
          }
        } },
        { d: 0.08, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.6); drawBirds(c, V, R.birds, t, winter ? '#1a1e2a' : '#2a3440'); } },
        { d: 0.2, paint: function (c, V, R) {
          var f1 = makeRidge(winter ? 93 : 94, -90, 130, 420, 4), f2 = makeRidge(95, -40, 70, 300, 4);
          ridgeFill(c, V, f1, winter ? '#7a86a6' : '#7896a2');
          if (winter) { c.save(); ridgeFill(c, V, function (x) { return f1(x) + 6; }, 'rgba(230,236,246,0.5)'); c.restore(); }
          ridgeFill(c, V, f2, winter ? '#5a6688' : '#5a7a4a');
          pineRow(c, V, R.rnd, -24, 40, 80, 18, winter ? '#2a3448' : '#2e4a30', winter, '#dfe7f1', 24);
        } },
        { d: 0.5, paint: function (c, V, R) { steadingPaint(c, V, R, winter); } },
        { d: 0.5, frame: function (c, V, R, t) {
          if (R.smoke) smokeColumn(c, R.smoke[0], R.smoke[1], 300, t, 0.15, { n: 8, col: winter ? '#8a8a9a' : '#d8d8d8', speed: 0.03, drift: 0.5, a: winter ? 0.4 : 0.3, w: 0.1, grow: 0.5 });
          if (winter && R.door) {
            firelight(c, R.door[0], R.door[1] - 30, 120, t, 1, 0.4, '#ffa040');
            c.fillStyle = 'rgba(255,170,80,' + (0.12 + 0.05 * flick(t, 3)).toFixed(3) + ')';
            poly(c, [R.door[0] - 16, R.door[1], R.door[0] + 16, R.door[1], R.door[0] + 60, R.door[1] + 70, R.door[0] - 50, R.door[1] + 70]); c.fill();
          }
        } }
      ]
    };
  }
  defScene('steading_winter', steadingScene(true));
  defScene('steading_spring', steadingScene(false));

  // --- Banners -----------------------------------------------------------
  // Waving banner on a pole. x,y = pole foot; ph = phase. kind: 'raven' | 'dragon' | 'cross' | 'plain'
  function banner(ctx, x, y, poleH, w, h, t, ph, cols, kind, flip) {
    ctx.save(); ctx.translate(x, y); if (flip) ctx.scale(-1, 1);
    ctx.strokeStyle = '#1e140c'; ctx.lineWidth = Math.max(1.5, poleH * 0.012);
    line(ctx, 0, 0, 0, -poleH);
    ctx.fillStyle = '#3a2a1c'; circle(ctx, 0, -poleH, poleH * 0.012 + 1); ctx.fill();
    var top = -poleH + 4, n = 10;
    function wave(u, v) { return [u * w, top + v * h + Math.sin(t * 3.2 + ph - u * 4.5) * u * h * 0.12 + u * h * 0.06]; }
    ctx.beginPath();
    var p0 = wave(0, 0); ctx.moveTo(p0[0], p0[1]);
    for (var i = 1; i <= n; i++) { var p = wave(i / n, 0); ctx.lineTo(p[0], p[1]); }
    if (kind === 'raven') { var tip = wave(1, 0.5); ctx.lineTo(tip[0] + w * 0.08, tip[1]); }
    for (i = n; i >= 0; i--) { p = wave(i / n, 1); ctx.lineTo(p[0], p[1]); }
    ctx.closePath();
    ctx.fillStyle = cols[0]; ctx.fill();
    ctx.save(); ctx.clip();
    // shading along the folds
    for (i = 0; i < n; i++) {
      var sh = Math.sin(t * 3.2 + ph - (i / n) * 4.5);
      ctx.fillStyle = sh > 0 ? 'rgba(255,255,255,' + (sh * 0.12).toFixed(3) + ')' : 'rgba(0,0,0,' + (-sh * 0.3).toFixed(3) + ')';
      var a = wave(i / n, 0); ctx.fillRect(a[0], a[1] - h, w / n + 1, h * 3);
    }
    var c = wave(0.45, 0.5);
    ctx.fillStyle = cols[1];
    if (kind === 'raven') {
      ctx.beginPath(); ctx.moveTo(c[0] - w * 0.22, c[1] + h * 0.05); ctx.quadraticCurveTo(c[0] - w * 0.05, c[1] - h * 0.3, c[0] + w * 0.08, c[1] - h * 0.1);
      ctx.lineTo(c[0] + w * 0.2, c[1] - h * 0.18); ctx.lineTo(c[0] + w * 0.12, c[1] - h * 0.04); ctx.quadraticCurveTo(c[0] + w * 0.1, c[1] + h * 0.25, c[0] - w * 0.08, c[1] + h * 0.22); ctx.closePath(); ctx.fill();
    } else if (kind === 'dragon') {
      ctx.lineWidth = h * 0.09; ctx.strokeStyle = cols[1];
      ctx.beginPath(); ctx.moveTo(c[0] - w * 0.25, c[1] + h * 0.2); ctx.quadraticCurveTo(c[0] - w * 0.1, c[1] - h * 0.3, c[0] + w * 0.05, c[1]); ctx.quadraticCurveTo(c[0] + w * 0.15, c[1] + h * 0.25, c[0] + w * 0.25, c[1] - h * 0.15); ctx.stroke();
      circle(ctx, c[0] + w * 0.25, c[1] - h * 0.18, h * 0.08); ctx.fill();
    } else if (kind === 'cross') {
      ctx.fillRect(c[0] - w * 0.04, c[1] - h * 0.35, w * 0.08, h * 0.7); ctx.fillRect(c[0] - w * 0.16, c[1] - h * 0.12, w * 0.32, h * 0.1);
    }
    ctx.restore();
    ctx.restore();
  }

  // ==================================================================
  // ST. CUTHRED'S AT DAWN: the church on the sea cliff, longships beaching
  // ==================================================================
  defScene('monastery_dawn', {
    ground: 0.55, groundTall: 0.5, focus: [-80, -120], vignette: 0.5,
    prep: function (V, R, pr) {
      var r = mulberry(101);
      R.sun = [Math.min(V.R * 0.62, 520), -6];
      R.clouds = makeCloudField(V, pr, 102, 6, V.tall ? -760 : -480, -120, '#6a5a78', 0.7, '#ffb080', 0.55);
      R.glints = makeGlints(r, 120, R.sun[0], 2, V.bot, 30, 220, 12);
      R.waves = makeWaves(r, V, 90, 4, V.bot);
      R.birds = makeBirds(r, V, 6, V.tall ? -560 : -360, -160);
      R.cliffEdge = V.tall ? -60 : -Math.min(120, V.R * 0.15);
      R.churchX = V.tall ? -150 : -Math.min(360, V.R * 0.45);
      R.ships = [];
      var xs = V.tall ? [90, 230] : [120, 290, 450];
      for (var i = 0; i < xs.length; i++) {
        R.ships.push({ x: xs[i], y: 92 + i * 12, s: unitSprite(V, pr, 340, 240, 170, 200, function (x) { longship(x, 0, 0, 230, { hull: '#2a1d16', furled: true, light: '#ffb070', lightA: 0.25, crew: 0 }); }) });
      }
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 2, [[0, '#1c2244'], [0.4, '#4a4878'], [0.7, '#c07a8a'], [0.9, '#f4a070'], [1, '#ffd09a']]);
        sun(c, R.sun[0], R.sun[1], 30, '#ffb060', 1.1);
      } },
      { d: 0.06, paint: function (c, V, R) { rays(c, R.sun[0], R.sun[1], 900, -Math.PI / 2 - 0.5, 1.4, 6, '#ffd0a0', 0.08, R.rnd); } },
      { d: 0.1, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.4); drawBirds(c, V, R.birds, t, '#2a2030'); } },
      { d: 0.3, paint: function (c, V, R) {
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#b07a7a'], [0.15, '#5a5070'], [1, '#141828']]);
        c.fillRect(V.L - 60, 0, V.R - V.L + 120, V.bot + 60);
        c.globalCompositeOperation = 'lighter';
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, 'rgba(255,190,120,0.5)'], [1, 'rgba(255,190,120,0.04)']]);
        c.beginPath(); c.moveTo(R.sun[0] - 30, 0); c.lineTo(R.sun[0] + 30, 0); c.lineTo(R.sun[0] + 240, V.bot); c.lineTo(R.sun[0] - 240, V.bot); c.closePath(); c.fill();
        c.globalCompositeOperation = 'source-over';
      } },
      { d: 0.35, frame: function (c, V, R, t) { drawWaves(c, V, R.waves, t * 1.2, '#ffd0a8', '#1a1a2a', 0.35); drawGlints(c, R.glints, t, '#fff0d0', 0.85); } },
      { d: 0.55, paint: function (c, V, R) {
        // beach curving below the headland
        var e = R.cliffEdge, i;
        c.fillStyle = lg(c, 0, 70, 0, 200, [[0, '#8a7062'], [1, '#4a3a3e']]);
        c.beginPath(); c.moveTo(e - 20, 64); c.quadraticCurveTo(e + 220, 84, V.R + 60, 70); c.lineTo(V.R + 60, V.bot + 60); c.lineTo(e - 20, V.bot + 60); c.fill();
        c.strokeStyle = 'rgba(255,236,220,0.55)'; c.lineWidth = 2.5;
        c.beginPath(); c.moveTo(e - 20, 64); c.quadraticCurveTo(e + 220, 84, V.R + 60, 70); c.stroke();
        // dune grass in the foreground
        c.fillStyle = lg(c, 0, 170, 0, V.bot, [[0, '#5a4a4a'], [1, '#2a2228']]); c.beginPath(); c.moveTo(e - 20, V.bot + 60); c.lineTo(e - 20, 200); c.quadraticCurveTo(e + 200, 180, V.R + 60, 210); c.lineTo(V.R + 60, V.bot + 60); c.fill();
        grass(c, R.rnd, e - 20, V.R + 60, 198, 26, '#4a4440', 120);
        // the headland: grassy top, layered rock face lit by the rising sun
        var top = -96;
        c.beginPath(); c.moveTo(V.L - 60, V.bot + 60); c.lineTo(V.L - 60, top);
        c.lineTo(e - 90, top - 4); c.lineTo(e - 60, top + 10); c.lineTo(e - 66, top + 40); c.lineTo(e - 40, top + 62); c.lineTo(e - 48, top + 96); c.lineTo(e - 18, top + 130); c.lineTo(e - 24, top + 160); c.lineTo(e, 70); c.lineTo(e - 10, V.bot + 60); c.closePath();
        c.fillStyle = lg(c, 0, top, 0, V.bot, [[0, '#3a3040'], [0.5, '#2a2432'], [1, '#16121a']]); c.fill();
        c.strokeStyle = 'rgba(255,170,130,0.55)'; c.lineWidth = 3; c.beginPath(); c.moveTo(e - 90, top - 4); c.lineTo(e - 60, top + 10); c.lineTo(e - 66, top + 40); c.lineTo(e - 40, top + 62); c.lineTo(e - 48, top + 96); c.lineTo(e - 18, top + 130); c.lineTo(e - 24, top + 160); c.lineTo(e, 70); c.stroke();
        c.beginPath(); c.moveTo(V.L - 60, V.bot + 60); c.lineTo(V.L - 60, top);
        c.lineTo(e - 90, top - 4); c.lineTo(e - 60, top + 10); c.lineTo(e - 66, top + 40); c.lineTo(e - 40, top + 62); c.lineTo(e - 48, top + 96); c.lineTo(e - 18, top + 130); c.lineTo(e - 24, top + 160); c.lineTo(e, 70); c.lineTo(e - 10, V.bot + 60); c.closePath();
        c.save(); c.clip();
        // dawn light warms the seaward face; strata, cracks and fallen blocks give it bulk
        c.fillStyle = lg(c, e - 420, 0, e, 0, [[0, 'rgba(200,120,110,0)'], [0.7, 'rgba(200,120,110,0.16)'], [1, 'rgba(255,170,130,0.38)']]);
        c.fillRect(V.L - 60, top - 10, e - V.L + 80, V.bot - top + 80);
        for (i = 0; i < 14; i++) {
          var sy = top + 18 + i * 15 + (i % 3) * 3;
          c.strokeStyle = rgba(i % 2 ? '#0a080c' : '#c09080', i % 2 ? 0.35 : 0.16); c.lineWidth = 2 + (i % 3);
          c.beginPath(); c.moveTo(V.L - 60, sy);
          for (var xx = V.L - 60; xx <= e + 20; xx += 40) c.lineTo(xx, sy + Math.sin(xx * 0.013 + i) * 5 + (xx - V.L) * 0.012);
          c.stroke();
        }
        for (i = 0; i < 18; i++) {
          var kx = rr(R.rnd, V.L, e - 30), ky = rr(R.rnd, top + 20, V.bot * 0.6);
          c.strokeStyle = 'rgba(8,6,10,0.5)'; c.lineWidth = rr(R.rnd, 1.5, 3);
          c.beginPath(); c.moveTo(kx, ky); c.lineTo(kx + rr(R.rnd, -10, 10), ky + rr(R.rnd, 20, 50)); c.lineTo(kx + rr(R.rnd, -14, 14), ky + rr(R.rnd, 50, 90)); c.stroke();
        }
        for (i = 0; i < 30; i++) { var rx = rr(R.rnd, e - 90, e), ry = rr(R.rnd, top + 10, 70); c.fillStyle = rgba('#ffb090', rr(R.rnd, 0.08, 0.22)); poly(c, [rx, ry, rx + rr(R.rnd, 6, 20), ry + rr(R.rnd, -3, 3), rx + rr(R.rnd, 4, 14), ry + rr(R.rnd, 6, 16)]); c.fill(); }
        c.restore();
        // fallen blocks and wet rocks at the foot of the cliff
        for (i = 0; i < 9; i++) { var bx = e - 30 + i * 22 + rr(R.rnd, -6, 6), by = 70 + (i % 3) * 14 + i * 3; var bw = rr(R.rnd, 12, 26); rock(c, R.rnd, bx, by, bw, bw * 0.7, '#241e28', '#7a5a58'); }
        c.fillStyle = '#3e4a34'; c.beginPath(); c.moveTo(V.L - 60, top - 2); c.lineTo(e - 90, top - 6); c.lineTo(e - 62, top + 8); c.lineTo(V.L - 60, top + 10); c.fill();
        c.strokeStyle = 'rgba(220,190,160,0.4)'; c.lineWidth = 3; c.beginPath(); c.moveTo(e - 120, top - 2); c.quadraticCurveTo(e - 40, top + 60, e - 20, 66); c.stroke();
        // the monastery: church with its bell tower, cells and a low wall
        var cs = V.tall ? 0.78 : 0.95;
        var ch = church(c, R.rnd, R.churchX, top - 2, cs, { stone: '#7a6e6a', light: '#ffb070', lightA: 0.5, windows: 0.55 });
        R.bell = ch.bell; R.bellS = cs;
        for (i = 0; i < 3; i++) cottage(c, R.rnd, R.churchX + 210 * cs + i * 52, top - 2, 40, { wall: '#6a5e56', roofCol: ['#4a4038', '#2a2420'], light: '#ffb070', lightA: 0.3 });
        c.fillStyle = '#5a504c'; c.fillRect(V.L - 60, top - 18, R.churchX - 170 * cs - V.L + 60, 16);
        // stone cross on the headland
        c.fillStyle = '#4a4248'; var cx = e - 100; c.fillRect(cx - 4, top - 70, 8, 70); c.fillRect(cx - 18, top - 52, 36, 8); c.beginPath(); c.arc(cx, top - 48, 13, 0, TAU); c.lineWidth = 3; c.strokeStyle = '#4a4248'; c.stroke();
      } },
      { d: 0.55, frame: function (c, V, R, t) {
        if (!R.bell) return;
        var s = R.bellS, sw = Math.sin(t * 2.4) * 0.45;
        c.save(); c.translate(R.bell[0], R.bell[1] - 16 * s); c.rotate(sw);
        c.fillStyle = '#8a6a3a'; c.beginPath(); c.moveTo(-6 * s, 4 * s); c.quadraticCurveTo(-7 * s, 18 * s, -11 * s, 22 * s); c.lineTo(11 * s, 22 * s); c.quadraticCurveTo(7 * s, 18 * s, 6 * s, 4 * s); c.closePath(); c.fill();
        c.restore();
      } },
      { d: 0.7, frame: function (c, V, R, t) {
        for (var i = 0; i < R.ships.length; i++) {
          var sh = R.ships[i];
          drawSprite(c, sh.s, sh.x, sh.y + Math.sin(t * 1.1 + i) * 1.5, -0.04 + Math.sin(t * 0.9 + i) * 0.01, V.tall ? 0.8 : 1);
          c.fillStyle = 'rgba(255,240,230,0.35)'; ellipse(c, sh.x + 60, sh.y + 4, 50 + Math.sin(t * 2 + i) * 8, 4); c.fill();
        }
        // raiders running up the beach
        for (i = 0; i < 6; i++) {
          var px = R.cliffEdge + 40 + i * 30 - ((t * 14 + i * 13) % 30), py = 118 + (i % 2) * 14;
          person(c, px, py, 46 + (i % 3) * 4, { col: '#120c10', helmet: true, shield: true, spear: i % 2 === 0, flip: true, stride: 0.1 * Math.sin(t * 8 + i) });
        }
      } }
    ]
  });

  // ==================================================================
  // MONASTERY CHAPEL: round arches, the altar, dawn light through a narrow window
  // ==================================================================
  var CVP = -170;
  function cp(x, y, k) { return [x * k, CVP + (y - CVP) * k]; }
  defScene('monastery_chapel', {
    ground: 0.5, groundTall: 0.42, focus: [0, -120], vignette: 0.7,
    prep: function (V, R) { R.km = Math.max(4, (V.bot - CVP) / -CVP + 0.3, V.hw / 260 + 0.5, (V.top - CVP) / (-360 - CVP) + 0.3); },
    layers: [
      { d: 0.6, paint: function (c, V, R) {
        var km = R.km, W = 260, H = -330, k, s, p, q, i;
        fullRect(c, V, '#0d0b0e');
        // barrel vault ceiling
        for (k = km; k >= 1; k /= 1.08) {
          p = cp(0, H, k);
          c.strokeStyle = k > 1.5 ? '#1e1a20' : '#2a242a'; c.lineWidth = 3 * k;
          c.beginPath(); c.ellipse(p[0], p[1], W * k, 120 * k, 0, Math.PI, TAU); c.stroke();
        }
        // side walls of rough stone
        for (s = -1; s <= 1; s += 2) {
          quad(c, cp(s * W, 0, 1), cp(s * W, H, 1), cp(s * W, H, km), cp(s * W, 0, km));
          c.fillStyle = lg(c, s * W, 0, s * W * 3, 0, [[0, '#4a4248'], [1, '#18151a']]); c.fill();
          for (i = 0; i < 160; i++) {
            k = 1 + Math.pow(R.rnd(), 1.2) * (km - 1); var yy = rr(R.rnd, H, 0);
            p = cp(s * W, yy, k);
            c.fillStyle = rgba(R.rnd() < 0.5 ? '#000000' : '#8a8090', rr(R.rnd, 0.05, 0.15));
            c.fillRect(p[0] - s * 2 * k, p[1], 3 * k * 0.4, 12 * k);
          }
        }
        // apse: the back wall with a round arch and painted saints
        c.fillStyle = rg(c, 0, -150, 10, 360, [[0, '#6a5e60'], [1, '#2a2428']]);
        c.fillRect(-W, -460, W * 2, 460);
        c.fillStyle = '#1c181c'; c.beginPath(); c.moveTo(-170, 0); c.lineTo(-170, -200); c.arc(0, -200, 170, Math.PI, 0); c.lineTo(170, 0); c.closePath(); c.fill();
        c.fillStyle = rg(c, 0, -160, 10, 240, [[0, '#8a6e58'], [1, '#3a2e2a']]);
        c.beginPath(); c.moveTo(-150, 0); c.lineTo(-150, -200); c.arc(0, -200, 150, Math.PI, 0); c.lineTo(150, 0); c.closePath(); c.fill();
        // faded fresco: Christ in majesty and two saints
        c.globalAlpha = 0.5;
        c.fillStyle = '#c9a24a'; c.beginPath(); c.ellipse(0, -255, 44, 60, 0, 0, TAU); c.fill();
        c.fillStyle = '#7a2a20'; c.beginPath(); c.moveTo(-26, -210); c.lineTo(26, -210); c.lineTo(34, -150); c.lineTo(-34, -150); c.closePath(); c.fill();
        c.fillStyle = '#e8d4b0'; circle(c, 0, -262, 14); c.fill();
        c.strokeStyle = '#e0c060'; c.lineWidth = 3; circle(c, 0, -262, 20); c.stroke();
        for (s = -1; s <= 1; s += 2) {
          c.fillStyle = s < 0 ? '#3a5a7a' : '#5a6a3a'; c.fillRect(s * 95 - 18, -230, 36, 90);
          c.fillStyle = '#e8d4b0'; circle(c, s * 95, -245, 11); c.fill();
          c.strokeStyle = '#e0c060'; circle(c, s * 95, -245, 16); c.stroke();
        }
        c.globalAlpha = 1;
        // the narrow round-headed window, blazing with dawn
        c.fillStyle = '#ffe6b0';
        c.beginPath(); c.moveTo(-12, -330); c.lineTo(-12, -380); c.arc(0, -380, 12, Math.PI, 0); c.lineTo(12, -330); c.closePath(); c.fill();
        glow(c, 0, -360, 90, '#ffd890', 0.6);
        // transverse arches on piers, stepping toward us
        for (k = km; k >= 1.2; k /= 1.32) {
          var pl = cp(-W, 0, k), pr2 = cp(W, 0, k), spring = cp(0, H + 40, k);
          var pw = 34 * k;
          for (s = -1; s <= 1; s += 2) {
            var px = s < 0 ? pl[0] : pr2[0];
            c.fillStyle = lg(c, px - pw, 0, px + pw, 0, s < 0 ? [[0, '#141116'], [0.8, '#4a4248'], [1, '#6a6068']] : [[0, '#6a6068'], [0.2, '#4a4248'], [1, '#141116']]);
            c.fillRect(px - pw, spring[1], pw * 2, pl[1] - spring[1]);
            c.fillStyle = 'rgba(0,0,0,0.35)'; c.fillRect(px - pw, spring[1] - 6 * k, pw * 2, 8 * k);
          }
          c.strokeStyle = '#3a3238'; c.lineWidth = 34 * k;
          c.beginPath(); c.ellipse(0, spring[1], pr2[0], 130 * k, 0, Math.PI, TAU); c.stroke();
          c.strokeStyle = 'rgba(160,140,150,0.22)'; c.lineWidth = 2 * k;
          c.beginPath(); c.ellipse(0, spring[1], pr2[0] - 17 * k, 130 * k - 17 * k, 0, Math.PI, TAU); c.stroke();
          c.strokeStyle = 'rgba(0,0,0,0.35)'; c.lineWidth = 1.2 * k;
          for (i = 1; i < 12; i++) { var an = Math.PI + i * Math.PI / 12; line(c, Math.cos(an) * (pr2[0] - 17 * k), spring[1] + Math.sin(an) * (113 * k), Math.cos(an) * (pr2[0] + 17 * k), spring[1] + Math.sin(an) * (147 * k)); }
        }
        // flagstone floor
        quad(c, cp(-W, 0, 1), cp(W, 0, 1), cp(W, 0, km), cp(-W, 0, km));
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#4a4246'], [1, '#141114']]); c.fill();
        c.strokeStyle = 'rgba(0,0,0,0.4)'; c.lineWidth = 1.5;
        for (k = 1; k < km; k *= 1.12) { p = cp(-W, 0, k); q = cp(W, 0, k); line(c, p[0], p[1], q[0], q[1]); }
        for (i = -5; i <= 5; i++) { p = cp(i * 48, 0, 1); q = cp(i * 48, 0, km); line(c, p[0], p[1], q[0], q[1]); }
        // altar with cloth, gold cross and candles
        c.fillStyle = '#5a5054'; c.fillRect(-80, -70, 160, 70);
        c.fillStyle = '#e8e0cc'; c.fillRect(-86, -76, 172, 14); c.fillRect(-60, -62, 120, 40);
        c.fillStyle = '#9b1c1c'; c.fillRect(-60, -50, 120, 6);
        c.fillStyle = '#c9a24a'; c.fillRect(-4, -150, 8, 74); c.fillRect(-24, -132, 48, 8);
        c.fillStyle = '#ffe9a0'; circle(c, 0, -128, 6); c.fill();
        c.fillStyle = '#c9a24a'; c.fillRect(-64, -90, 4, 14); c.fillRect(60, -90, 4, 14);
        c.fillStyle = '#efe6d2'; c.fillRect(-64, -112, 4, 22); c.fillRect(60, -112, 4, 22);
        // a book of the gospels on a stand, an overturned stool
        c.fillStyle = '#6a2a1e'; poly(c, [-130, -40, -96, -46, -96, -30, -130, -24]); c.fill();
        c.fillStyle = '#2a2026'; c.save(); c.translate(150, 60); c.rotate(1.2); c.fillRect(-30, -6, 60, 12); c.fillRect(-24, 6, 8, 30); c.fillRect(16, 6, 8, 30); c.restore();
      } },
      { d: 0.6, frame: function (c, V, R, t) {
        // dawn light falling from the window across the altar and floor
        var a = 0.12 + 0.03 * Math.sin(t * 0.4);
        c.globalCompositeOperation = 'lighter';
        c.fillStyle = lg(c, 0, -360, -120, 200, [[0, 'rgba(255,220,160,' + (a * 2).toFixed(3) + ')'], [1, 'rgba(255,220,160,0)']]);
        c.beginPath(); c.moveTo(-12, -360); c.lineTo(12, -360); c.lineTo(-30, 220); c.lineTo(-260, 220); c.closePath(); c.fill();
        c.globalCompositeOperation = 'source-over';
        fire(c, -62, -112, 12, t, 0.5, { n: 1, w: 0, glow: 1.6, sparks: 0 });
        fire(c, 62, -112, 12, t, 2.5, { n: 1, w: 0, glow: 1.6, sparks: 0 });
        // a hanging lamp swaying on its chain
        var sw = Math.sin(t * 0.9) * 0.05, lx = Math.sin(sw) * 160, ly = -340 + 160;
        c.strokeStyle = '#2a2420'; c.lineWidth = 1.5; line(c, 0, -470, lx, ly - 10);
        c.fillStyle = '#4a3a2a'; c.beginPath(); c.moveTo(lx - 14, ly - 10); c.lineTo(lx + 14, ly - 10); c.lineTo(lx, ly + 6); c.fill();
        fire(c, lx, ly - 10, 10, t, 4, { n: 1, w: 0, glow: 2, sparks: 0 });
      } }
    ]
  });

  // ==================================================================
  // MONASTERY ARCHIVE: shelves of codices, a scribe's desk, one candle
  // ==================================================================
  defScene('monastery_archive', {
    ground: 0.55, groundTall: 0.46, focus: [0, -110], vignette: 0.75,
    prep: function (V, R) { R.km = Math.max(3.5, (V.bot - CVP) / -CVP + 0.3, V.hw / 300 + 0.5, (V.top - CVP) / (-360 - CVP) + 0.3); },
    layers: [
      { d: 0.6, paint: function (c, V, R) {
        var km = R.km, W = 300, H = -360, k, s, p, q, i, j;
        fullRect(c, V, '#0c0a0c');
        // low timber ceiling with beams
        quad(c, cp(-W, H, 1), cp(W, H, 1), cp(W, H, km), cp(-W, H, km)); c.fillStyle = '#1a120c'; c.fill();
        c.strokeStyle = '#0e0906';
        for (k = 1.1; k < km; k *= 1.25) { p = cp(-W, H, k); q = cp(W, H, k); c.lineWidth = 9 * k; line(c, p[0], p[1], q[0], q[1]); }
        // back wall: whitewashed stone with a narrow window
        c.fillStyle = rg(c, 0, -160, 10, 360, [[0, '#7a6e64'], [1, '#2e2824']]); c.fillRect(-W, H, W * 2, -H);
        c.fillStyle = '#ffe8c0'; c.beginPath(); c.moveTo(150, -200); c.lineTo(150, -280); c.arc(170, -280, 20, Math.PI, 0); c.lineTo(190, -200); c.closePath(); c.fill();
        c.strokeStyle = '#3a3230'; c.lineWidth = 3; line(c, 170, -300, 170, -200); line(c, 150, -250, 190, -250);
        glow(c, 170, -250, 100, '#ffd8a0', 0.4);
        // wooden crucifix
        c.fillStyle = '#3a2618'; c.fillRect(-36, -300, 8, 70); c.fillRect(-54, -284, 44, 7);
        // side walls: tall cupboards (armaria) full of codices
        for (s = -1; s <= 1; s += 2) {
          quad(c, cp(s * W, 0, 1), cp(s * W, H, 1), cp(s * W, H, km), cp(s * W, 0, km));
          c.fillStyle = lg(c, s * W, 0, s * W * 3, 0, [[0, '#3a3028'], [1, '#141010']]); c.fill();
          var k0 = 1.1, k1 = Math.min(km, 2.6);
          quad(c, cp(s * W, -10, k0), cp(s * W, -300, k0), cp(s * W, -300, k1), cp(s * W, -10, k1)); c.fillStyle = '#2a1a10'; c.fill();
          for (j = 0; j < 5; j++) {
            var sy = -40 - j * 56;
            // shelf board
            quad(c, cp(s * W, sy, k0), cp(s * (W - 30), sy, k0), cp(s * (W - 30), sy, k1), cp(s * W, sy, k1)); c.fillStyle = '#4a3020'; c.fill();
            // books: spines facing the room
            for (k = k0 + 0.02; k < k1 - 0.04;) {
              var bw = rr(R.rnd, 0.03, 0.07), bh = rr(R.rnd, 34, 48);
              p = cp(s * (W - 4), sy, k); q = cp(s * (W - 4), sy - bh, k + bw);
              var colr = pick(R.rnd, ['#6a2a1e', '#3a4a2a', '#5a4020', '#2a3a5a', '#7a5a30', '#4a2030', '#8a7050']);
              c.fillStyle = colr;
              quad(c, p, cp(s * (W - 4), sy, k + bw), q, cp(s * (W - 4), sy - bh, k));
              c.fill();
              if (R.rnd() < 0.4) { c.fillStyle = 'rgba(201,162,74,0.6)'; var m = cp(s * (W - 4), sy - bh * 0.6, k + bw / 2); c.fillRect(m[0] - 1.5 * k, m[1], 3 * k, 2 * k); }
              k += bw + 0.004;
            }
          }
        }
        // floor
        quad(c, cp(-W, 0, 1), cp(W, 0, 1), cp(W, 0, km), cp(-W, 0, km));
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#3a322c'], [1, '#100c0a']]); c.fill();
        c.strokeStyle = 'rgba(0,0,0,0.35)'; c.lineWidth = 1.2;
        for (k = 1; k < km; k *= 1.1) { p = cp(-W, 0, k); q = cp(W, 0, k); line(c, p[0], p[1], q[0], q[1]); }
        // iron-bound chest and stacked scrolls
        c.fillStyle = '#3a2416'; c.fillRect(-230, -60, 120, 60); c.fillStyle = '#4a2e1c'; c.beginPath(); c.moveTo(-232, -60); c.quadraticCurveTo(-170, -88, -108, -60); c.fill();
        c.fillStyle = '#5a5654'; c.fillRect(-200, -80, 8, 80); c.fillRect(-148, -80, 8, 80); c.fillRect(-176, -50, 12, 14);
        for (i = 0; i < 6; i++) { c.fillStyle = '#d8c8a0'; ellipse(c, -60 + (i % 3) * 22, -12 - Math.floor(i / 3) * 18, 11, 9); c.fill(); c.fillStyle = '#a08860'; circle(c, -60 + (i % 3) * 22, -12 - Math.floor(i / 3) * 18, 3.5); c.fill(); }
        // the scribe's sloped desk with an open book, inkhorn and quill
        c.fillStyle = '#3a2414'; c.fillRect(40, -20, 10, 90); c.fillRect(200, -20, 10, 90);
        c.fillStyle = '#5a3820'; poly(c, [20, -40, 230, -40, 240, -6, 10, -6]); c.fill();
        c.fillStyle = '#f0e6cc'; poly(c, [50, -44, 124, -48, 126, -18, 48, -14]); c.fill(); poly(c, [124, -48, 200, -44, 202, -14, 126, -18]); c.fill();
        c.strokeStyle = 'rgba(60,40,30,0.55)'; c.lineWidth = 1;
        for (i = 0; i < 7; i++) { line(c, 56, -40 + i * 3.6, 118, -43 + i * 3.6); line(c, 132, -43 + i * 3.6, 194, -40 + i * 3.6); }
        c.fillStyle = '#9b1c1c'; c.fillRect(56, -42, 8, 8); c.fillStyle = '#2a5a8a'; c.fillRect(132, -44, 6, 6);
        c.fillStyle = '#1a1410'; c.fillRect(210, -56, 10, 18);
        c.strokeStyle = '#efe6d8'; c.lineWidth = 2; line(c, 214, -56, 236, -96);
        c.fillStyle = '#e8dcc0'; c.fillRect(-6, -30, 8, 26); // candle stub on the floor stool
        c.fillStyle = '#2a1a10'; c.fillRect(-20, -4, 36, 8); c.fillRect(-16, 4, 6, 30); c.fillRect(6, 4, 6, 30);
      } },
      { d: 0.6, frame: function (c, V, R, t) {
        firelight(c, -2, -40, 260, t, 0.7, 0.35, '#ffb050');
        fire(c, -2, -30, 18, t, 0.7, { n: 1, w: 0, glow: 2.2, sparks: 0 });
        c.globalCompositeOperation = 'lighter';
        c.fillStyle = lg(c, 170, -250, 40, 40, [[0, 'rgba(255,225,170,0.22)'], [1, 'rgba(255,225,170,0)']]);
        c.beginPath(); c.moveTo(150, -280); c.lineTo(190, -280); c.lineTo(120, 60); c.lineTo(-40, 60); c.closePath(); c.fill();
        c.globalCompositeOperation = 'source-over';
      } }
    ]
  });

  // ==================================================================
  // SLAVE PEN AT NIGHT
  // ==================================================================
  defScene('slave_pen_night', {
    ground: 0.62, groundTall: 0.56, focus: [0, -60], vignette: 0.7,
    prep: function (V, R, pr) {
      R.moon = [-Math.min(V.R * 0.45, 360), V.tall ? -620 : -420];
      R.tw = makeTwinkles(mulberry(9), V, 25, -200);
      R.clouds = makeCloudField(V, pr, 111, 5, V.tall ? -760 : -500, -250, '#1a2030', 0.65, '#b0c0e0', 0.3);
      R.torch = [V.tall ? 150 : 230, -150];
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#04050c'], [0.6, '#0e1528'], [1, '#1e2638']]);
        stars(c, V, R.rnd, 260, -120);
        moon(c, R.moon[0], R.moon[1], 26, { phase: 0.45 });
      } },
      { d: 0.04, frame: function (c, V, R, t) { drawTwinkles(c, R.tw, t); } },
      { d: 0.1, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.3); } },
      { d: 0.3, paint: function (c, V, R) {
        var f = makeRidge(112, -60, 50, 300, 3); ridgeFill(c, V, f, '#0e1220');
        pineRow(c, V, R.rnd, -40, 40, 90, 20, '#0a0d16', false, null, 30);
        // the steading's dark buildings with one lit window
        hall(c, R.rnd, V.tall ? -200 : -380, -20, 360, 150, { style: 'norse', wall: '#141010', roofCol: ['#1e2018', '#0e0f0c'], light: '#8aa0c8', lightA: 0.15, lightSide: -1, windows: 0.8, door: 0 });
      } },
      { d: 0.55, paint: function (c, V, R) {
        // frozen mud
        c.fillStyle = lg(c, 0, -20, 0, V.bot, [[0, '#1e2230'], [1, '#08090e']]);
        c.fillRect(V.L - 60, -22, V.R - V.L + 120, V.bot + 80);
        for (var i = 0; i < 220; i++) { c.fillStyle = rgba('#c8d8f0', rr(R.rnd, 0.05, 0.3)); c.fillRect(rr(R.rnd, V.L, V.R), rr(R.rnd, -15, V.bot), 1.3, 1.3); }
        // the pen: a ring of sharpened stakes, back row first
        var cx = 0, cy = 40, w0 = 230, w1 = 300, d = 60;
        function stakes(x0, y0, x1, y1, h0, h1) {
          var n = Math.round(Math.abs(x1 - x0) / 13) + 1;
          for (var j = 0; j <= n; j++) {
            var u = j / n, x = lerp(x0, x1, u), y = lerp(y0, y1, u), h = lerp(h0, h1, u) * rr(R.rnd, 0.92, 1.06), w = h * 0.08;
            c.fillStyle = hexMix('#2a2018', '#000000', rr(R.rnd, 0, 0.4));
            poly(c, [x - w / 2, y, x - w / 2, y - h, x, y - h - w * 1.2, x + w / 2, y - h, x + w / 2, y]); c.fill();
            c.fillStyle = 'rgba(150,170,210,0.18)'; c.fillRect(x - w / 2, y - h, w * 0.3, h);
          }
        }
        stakes(cx - w0, cy - d, cx + w0, cy - d, 120, 120);
        // captives huddled inside
        var spots = [[-150, -20, 1], [-95, -30, 0.9], [-40, -15, 1.05], [20, -28, 0.95], [80, -18, 1], [140, -26, 0.9], [-120, 10, 1.1], [110, 12, 1.1], [-10, 16, 1.15]];
        for (i = 0; i < spots.length; i++) {
          var sp = spots[i], h = 150 * sp[2];
          person(c, cx + sp[0], cy + sp[1], h, { col: '#100e14', sit: true, arms: 'hug', flip: i % 2 === 0, hair: i % 3 === 0, beard: i % 4 === 1, rim: '#8aa0d0', rimA: 0.35 });
        }
        // the old man, apart, looking up
        person(c, cx + 190, cy + 6, 132, { col: '#141218', sit: true, beard: true, rim: '#ffb070', rimA: 0.5, rimDx: 1 });
        // chains on the ground
        c.strokeStyle = 'rgba(150,160,180,0.55)'; c.lineWidth = 2;
        for (i = 0; i < 18; i++) { var chx = cx - 140 + i * 16; c.beginPath(); c.ellipse(chx, cy + 30 + Math.sin(i) * 4, 5, 3, 0.3, 0, TAU); c.stroke(); }
        stakes(cx - w0, cy - d, cx - w1, cy + d, 120, 80);
        stakes(cx + w0, cy - d, cx + w1, cy + d, 120, 80);
        stakes(cx - w1, cy + d, cx - 40, cy + d, 70, 70);
        stakes(cx + 40, cy + d, cx + w1, cy + d, 70, 70);
        // the gate (lashed frame) and the torch post
        c.strokeStyle = '#1e160e'; c.lineWidth = 6;
        line(c, cx - 40, cy + d, cx - 40, cy + d - 90); line(c, cx + 40, cy + d, cx + 40, cy + d - 90);
        c.lineWidth = 5; for (i = 0; i < 3; i++) line(c, cx - 40, cy + d - 16 - i * 28, cx + 40, cy + d - 16 - i * 28);
        line(c, cx - 40, cy + d - 16, cx + 40, cy + d - 72);
        c.fillStyle = '#5a5a60'; c.fillRect(cx + 28, cy + d - 50, 18, 14);
        c.fillStyle = '#1a120c'; c.fillRect(R.torch[0] - 5, R.torch[1], 10, cy + d + 40 - R.torch[1]);
        torchStatic(c, R.torch[0], R.torch[1], 20, false);
        // the guard leaning on his spear
        person(c, R.torch[0] + 70, cy + d + 50, 230, { col: '#0c0a0c', helmet: true, cloak: true, spear: true, beard: true, rim: '#ff9a4a', rimA: 0.55, rimDx: -1, flip: true });
      } },
      { d: 0.55, frame: function (c, V, R, t) {
        torchFlame(c, R.torch[0], R.torch[1], 20, t, 1.2, 0.1);
        firelight(c, R.torch[0], R.torch[1], 320, t, 1.2, 0.18, '#ff8a3a');
      } }
    ]
  });

  // ==================================================================
  // FOREST AT NIGHT
  // ==================================================================
  defScene('forest_night', {
    ground: 0.62, groundTall: 0.58, focus: [0, -100], vignette: 0.8,
    prep: function (V, R) {
      R.moon = [Math.min(V.R * 0.3, 220), V.tall ? -700 : -440];
      R.owl = [V.tall ? -150 : -300, -300];
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#03050a'], [0.6, '#0c1426'], [1, '#1a2438']]);
        stars(c, V, R.rnd, 120, -200, { a: 0.6 });
        moon(c, R.moon[0], R.moon[1], 30, {});
      } },
      { d: 0.15, paint: function (c, V, R) {
        pineRow(c, V, R.rnd, -30, 160, 300, 22, '#1c2842', false, null, 10);
        c.fillStyle = lg(c, 0, -220, 0, -10, [[0, 'rgba(90,110,150,0)'], [1, 'rgba(100,120,160,0.5)']]); c.fillRect(V.L - 60, -220, V.R - V.L + 120, 220);
        pineRow(c, V, R.rnd, -10, 220, 380, 34, '#152038', false, null, 14);
        c.fillStyle = lg(c, 0, -160, 0, 10, [[0, 'rgba(90,110,150,0)'], [1, 'rgba(90,110,150,0.45)']]); c.fillRect(V.L - 60, -160, V.R - V.L + 120, 180);
      } },
      { d: 0.3, paint: function (c, V, R) {
        for (var x = V.L - 40; x < V.R + 40; x += rr(R.rnd, 70, 130)) {
          var h = rr(R.rnd, 380, 560), y = rr(R.rnd, 10, 30);
          pine(c, x, y, h, '#0d1424', R.rnd);
          c.fillStyle = 'rgba(140,165,210,0.12)'; c.fillRect(x - h * 0.03, y - h * 0.1, h * 0.012, h * 0.1);
        }
        c.fillStyle = lg(c, 0, -80, 0, 40, [[0, 'rgba(80,100,140,0)'], [1, 'rgba(80,100,140,0.35)']]); c.fillRect(V.L - 60, -80, V.R - V.L + 120, 120);
      } },
      { d: 0.4, frame: function (c, V, R, t) {
        // moonbeams between the trunks
        var a = 0.07 + 0.025 * Math.sin(t * 0.3);
        c.globalCompositeOperation = 'lighter';
        for (var i = 0; i < 4; i++) {
          var x = R.moon[0] - 200 + i * 130;
          c.fillStyle = lg(c, x, V.top, x - 180, 200, [[0, 'rgba(150,180,230,' + (a * (i % 2 ? 0.7 : 1)).toFixed(3) + ')'], [1, 'rgba(150,180,230,0)']]);
          c.beginPath(); c.moveTo(x - 10, V.top); c.lineTo(x + 30, V.top); c.lineTo(x - 150, 200); c.lineTo(x - 230, 200); c.closePath(); c.fill();
        }
        c.globalCompositeOperation = 'source-over';
      } },
      { d: 0.6, paint: function (c, V, R) {
        // forest floor and a winding path
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#141a26'], [1, '#05070a']]); c.fillRect(V.L - 60, 0, V.R - V.L + 120, V.bot + 60);
        c.fillStyle = lg(c, 0, -14, 0, 30, [[0, 'rgba(20,26,38,0)'], [1, '#141a26']]); c.fillRect(V.L - 60, -14, V.R - V.L + 120, 44);
        c.globalCompositeOperation = 'lighter';
        for (var mi = 0; mi < 4; mi++) { c.fillStyle = 'rgba(120,150,200,0.07)'; ellipse(c, R.moon[0] - 330 + mi * 130, 90 + mi * 6, 90, 14); c.fill(); }
        c.globalCompositeOperation = 'source-over';
        // big trunks in the midground
        var xs = [V.L + 40, -260, 260, V.R - 50];
        for (var i = 0; i < xs.length; i++) {
          var x = xs[i], w = 26 + (i % 2) * 10;
          c.fillStyle = lg(c, x - w, 0, x + w, 0, [[0, 'rgba(130,160,210,0.25)'], [0.3, '#0c111c'], [1, '#05070c']]);
          c.beginPath(); c.moveTo(x - w * 1.6, 40); c.quadraticCurveTo(x - w, 10, x - w * 0.8, -200); c.lineTo(x - w * 0.7, V.top - 60); c.lineTo(x + w * 0.7, V.top - 60); c.lineTo(x + w * 0.8, -200); c.quadraticCurveTo(x + w, 10, x + w * 1.6, 40); c.closePath(); c.fill();
        }
        // a bough with the owl
        c.strokeStyle = '#06080c'; c.lineWidth = 10; c.lineCap = 'round';
        line(c, -260, -280, R.owl[0] - 60, R.owl[1] + 14);
        c.fillStyle = '#06080c'; ellipse(c, R.owl[0], R.owl[1], 16, 24); c.fill();
        poly(c, [R.owl[0] - 14, R.owl[1] - 18, R.owl[0] - 10, R.owl[1] - 32, R.owl[0] - 4, R.owl[1] - 20]); c.fill();
        poly(c, [R.owl[0] + 14, R.owl[1] - 18, R.owl[0] + 10, R.owl[1] - 32, R.owl[0] + 4, R.owl[1] - 20]); c.fill();
        // ferns
        c.strokeStyle = '#0a0f14'; c.lineWidth = 2;
        for (i = 0; i < 40; i++) {
          var fx = rr(R.rnd, V.L, V.R), fy = rr(R.rnd, 20, V.bot), fs = rr(R.rnd, 20, 50) * (1 + fy / 300);
          for (var j = -2; j <= 2; j++) { c.beginPath(); c.moveTo(fx, fy); c.quadraticCurveTo(fx + j * fs * 0.3, fy - fs, fx + j * fs * 0.6, fy - fs * 0.6); c.stroke(); }
        }
      } },
      { d: 0.6, frame: function (c, V, R, t) {
        // the owl blinks
        var blink = (t % 6) < 0.15;
        if (!blink) { c.fillStyle = '#ffd860'; circle(c, R.owl[0] - 6, R.owl[1] - 6, 3.2); c.fill(); circle(c, R.owl[0] + 6, R.owl[1] - 6, 3.2); c.fill(); glow(c, R.owl[0], R.owl[1] - 6, 18, '#ffd860', 0.25, true); }
      } },
      { d: 1, paint: function (c, V, R) {
        // black foreground trunks and undergrowth
        c.fillStyle = '#020305';
        c.fillRect(V.L - 60, V.top - 60, 90, V.bot - V.top + 120);
        c.fillRect(V.R - 50, V.top - 60, 110, V.bot - V.top + 120);
        for (var i = 0; i < 30; i++) { var x = rr(R.rnd, V.L, V.R); c.beginPath(); c.ellipse(x, V.bot - 10, rr(R.rnd, 30, 70), rr(R.rnd, 30, 60), 0, Math.PI, TAU); c.fill(); }
      } }
    ]
  });

  // ==================================================================
  // THE SPEAR-THING AT JORVIK
  // ==================================================================
  defScene('jorvik_thing', {
    ground: 0.62, groundTall: 0.56, focus: [0, -120], vignette: 0.45,
    prep: function (V, R, pr) {
      R.clouds = makeCloudField(V, pr, 121, 8, V.tall ? -780 : -500, -180, '#7a808a', 0.8, '#f0ece0', 0.35, 1.4);
      R.birds = makeBirds(mulberry(12), V, 5, V.tall ? -560 : -380, -220);
      R.banners = [[-170, -84, 'raven', ['#e8dcc0', '#141014']], [170, -84, 'raven', ['#9b1c1c', '#141014']], [V.tall ? -300 : -470, -10, 'plain', ['#203a5c', '#c9a24a']], [V.tall ? 300 : 470, -10, 'dragon', ['#c9a24a', '#5a1a12']]];
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) { vGrad(c, V, V.top, 0, [[0, '#4a5260'], [0.6, '#8a9098'], [1, '#c8c2b4']]); } },
      { d: 0.08, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 4); drawBirds(c, V, R.birds, t, '#202028'); } },
      { d: 0.25, paint: function (c, V, R) {
        // the Roman walls of Jorvik with towers and a gate, roofs beyond
        var wy = -40, wh = 90;
        for (var i = 0; i < 40; i++) { var hx = rr(R.rnd, V.L, V.R); cottage(c, R.rnd, hx, wy - wh + 30, rr(R.rnd, 40, 70), { wall: '#5a5048', roofCol: ['#5a4a34', '#3a3024'] }); }
        c.fillStyle = '#7a7470'; c.fillRect(V.L - 60, wy - wh, V.R - V.L + 120, wh);
        c.fillStyle = 'rgba(0,0,0,0.2)'; for (var y = wy - wh; y < wy; y += 9) c.fillRect(V.L - 60, y, V.R - V.L + 120, 1);
        c.fillStyle = 'rgba(140,70,50,0.25)'; c.fillRect(V.L - 60, wy - wh * 0.55, V.R - V.L + 120, 5);
        for (var x = V.L - 40; x < V.R + 40; x += 16) { c.fillStyle = '#7a7470'; c.fillRect(x, wy - wh - 10, 10, 10); }
        var towers = [-360, -120, 120, 360];
        for (i = 0; i < towers.length; i++) {
          var tx = towers[i];
          c.fillStyle = '#857e78'; c.fillRect(tx - 34, wy - wh - 50, 68, wh + 50);
          for (var b = 0; b < 4; b++) c.fillRect(tx - 34 + b * 20, wy - wh - 62, 12, 12);
          c.fillStyle = 'rgba(0,0,0,0.25)'; c.fillRect(tx + 14, wy - wh - 50, 20, wh + 50);
          c.fillStyle = '#2a2624'; c.fillRect(tx - 5, wy - wh - 30, 10, 18);
          // timber hoardings added by the Danes
          c.fillStyle = '#4a3624'; c.fillRect(tx - 38, wy - wh - 70, 76, 10);
        }
        // the gate arch in the middle
        c.fillStyle = '#857e78'; c.fillRect(-60, wy - wh - 30, 120, wh + 30);
        c.fillStyle = '#1e1a18'; c.beginPath(); c.moveTo(-30, wy); c.lineTo(-30, wy - 40); c.arc(0, wy - 40, 30, Math.PI, 0); c.lineTo(30, wy); c.fill();
        c.fillStyle = 'rgba(0,0,0,0.15)'; c.fillRect(V.L - 60, wy - 4, V.R - V.L + 120, 6);
      } },
      { d: 0.45, paint: function (c, V, R) {
        // the Thing-field and its mound with a standing stone
        c.fillStyle = lg(c, 0, -40, 0, V.bot, [[0, '#7a8050'], [0.4, '#5a6a38'], [1, '#2a3420']]);
        c.fillRect(V.L - 60, -44, V.R - V.L + 120, V.bot + 100);
        grass(c, R.rnd, V.L, V.R, -30, 8, '#6a7040', 200);
        c.fillStyle = lg(c, 0, -110, 0, 0, [[0, '#7a8a48'], [1, '#4a5a30']]);
        c.beginPath(); c.moveTo(-260, 30); c.quadraticCurveTo(0, -150, 260, 30); c.closePath(); c.fill();
        c.fillStyle = 'rgba(255,250,230,0.12)'; c.beginPath(); c.moveTo(-260, 30); c.quadraticCurveTo(-120, -100, 0, -60); c.quadraticCurveTo(-120, -70, -200, 30); c.fill();
        c.fillStyle = '#6a6460'; poly(c, [-14, -64, -18, -150, -4, -168, 14, -156, 16, -66]); c.fill();
        c.fillStyle = 'rgba(0,0,0,0.25)'; poly(c, [4, -66, 8, -160, 14, -156, 16, -66]); c.fill();
        c.strokeStyle = 'rgba(200,190,160,0.55)'; c.lineWidth = 1.5;
        for (var i = 0; i < 5; i++) line(c, -10, -140 + i * 14, 6, -140 + i * 14 + (i % 2 ? 4 : -4));
        // jarls on the mound
        person(c, -70, -66, 120, { col: '#2a2224', cloak: true, beard: true, arms: 'raise', rim: '#f0e8d0', rimA: 0.3 });
        person(c, 60, -66, 116, { col: '#241e22', cloak: true, beard: true, helmet: true, rim: '#f0e8d0', rimA: 0.3 });
      } },
      { d: 0.45, frame: function (c, V, R, t) {
        for (var i = 0; i < 2; i++) { var b = R.banners[i]; banner(c, b[0], b[1], 150, 64, 40, t, i * 2, b[3], b[2], b[0] > 0); }
      } },
      { d: 0.75, paint: function (c, V, R) {
        // the ring of warriors, spears raised
        var rnd = R.rnd;
        for (var row = 0; row < 3; row++) {
          var y = 120 + row * 70, h = 150 + row * 50, gap = 40 + row * 16;
          for (var x = V.L - 20 + (row % 2) * gap / 2; x < V.R + 20; x += gap * rr(rnd, 0.8, 1.15)) {
            if (row < 2 && Math.abs(x) < 210 + row * 30) continue;
            var up = rnd() < 0.45;
            person(c, x, y + rr(rnd, -8, 8), h * rr(rnd, 0.9, 1.08), { col: hexMix('#2a262a', '#0c0a0c', row / 2), helmet: rnd() < 0.6, spear: true, arms: up ? 'raise' : 'down', shield: rnd() < 0.55 ? SHIELD_DANE[Math.floor(rnd() * 7)] : false, pat: Math.floor(rnd() * 6), cloak: rnd() < 0.4, beard: rnd() < 0.5, flip: rnd() < 0.5 });
          }
        }
      } },
      { d: 0.75, frame: function (c, V, R, t) {
        for (var i = 2; i < 4; i++) { var b = R.banners[i]; banner(c, b[0], b[1] + 60, 240, 90, 56, t, i * 1.7, b[3], b[2], b[0] > 0); }
      } }
    ]
  });

  // ==================================================================
  // JORVIK AT NIGHT: the ruined Roman bathhouse
  // ==================================================================
  defScene('jorvik_night_ruins', {
    ground: 0.64, groundTall: 0.58, focus: [40, -120], vignette: 0.7,
    prep: function (V, R, pr) {
      R.moon = [-Math.min(V.R * 0.4, 330), V.tall ? -640 : -420];
      R.tw = makeTwinkles(mulberry(13), V, 30, -200);
      R.clouds = makeCloudField(V, pr, 131, 4, V.tall ? -760 : -500, -280, '#161c2c', 0.6, '#a8b8d8', 0.3);
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#04050b'], [0.6, '#0d1426'], [1, '#1e2234']]);
        glow(c, V.R * 0.7, -20, 400, '#c05a2a', 0.18);
        stars(c, V, R.rnd, 280, -100);
        moon(c, R.moon[0], R.moon[1], 34, {});
      } },
      { d: 0.04, frame: function (c, V, R, t) { drawTwinkles(c, R.tw, t); } },
      { d: 0.1, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.2); } },
      { d: 0.25, paint: function (c, V, R) {
        // the army camp beyond the old wall: tents and campfires
        c.fillStyle = '#0c0e18'; c.fillRect(V.L - 60, -60, V.R - V.L + 120, 70);
        for (var i = 0; i < 26; i++) { var tx = rr(R.rnd, V.L, V.R), ts = rr(R.rnd, 14, 26); c.fillStyle = '#0a0b12'; poly(c, [tx - ts, -50, tx, -50 - ts * 1.1, tx + ts, -50]); c.fill(); }
        c.fillStyle = '#16151c'; c.fillRect(V.L - 60, -56, V.R - V.L + 120, 50);
        c.fillStyle = 'rgba(0,0,0,0.3)'; for (var y = -56; y < -6; y += 8) c.fillRect(V.L - 60, y, V.R - V.L + 120, 1);
        for (var x = V.L; x < V.R; x += rr(R.rnd, 40, 160)) { c.fillStyle = '#16151c'; c.fillRect(x, -70 - rr(R.rnd, 0, 20), rr(R.rnd, 20, 60), 30); }
      } },
      { d: 0.25, frame: function (c, V, R, t) {
        for (var i = 0; i < 4; i++) { var x = V.L * 0.2 + i * (V.R - V.L * 0.2) / 4 + 40; firelight(c, x, -70, 90, t, i, 0.25, '#ff7a30'); }
      } },
      { d: 0.55, paint: function (c, V, R) {
        // ground of rubble and weeds
        c.fillStyle = lg(c, 0, -10, 0, V.bot, [[0, '#1a1c26'], [1, '#07080c']]); c.fillRect(V.L - 60, -10, V.R - V.L + 120, V.bot + 70);
        var lit = '#a8bce0';
        // a row of broken columns
        var cols = [-420, -300, -180, 300, 420];
        for (var i = 0; i < cols.length; i++) column(c, R.rnd, cols[i] * (V.tall ? 0.7 : 1), 0, [260, 160, 220, 200, 120][i], 34, { col: '#45434e', light: lit, lightA: 0.35, broken: i % 2 === 1 || i === 4, weeds: '#1a2018' });
        // the bathhouse: arches and a half-collapsed vault
        romanArch(c, R.rnd, 40, 20, 220, 170, { col: '#3e3c46', light: lit, lightA: 0.3, weeds: '#1a2018' });
        c.fillStyle = '#0a0a10'; c.fillRect(-50, -150, 180, 170);
        romanArch(c, R.rnd, 40, 20, 220, 170, { col: '#3e3c46', light: lit, lightA: 0.3, broken: true });
        // tumbled blocks
        for (i = 0; i < 14; i++) { var bx = rr(R.rnd, V.L + 40, V.R - 40), by = rr(R.rnd, 10, 120), bw = rr(R.rnd, 20, 50); c.fillStyle = '#34323c'; c.save(); c.translate(bx, by); c.rotate(rr(R.rnd, -0.3, 0.3)); c.fillRect(-bw / 2, -bw * 0.35, bw, bw * 0.6); c.fillStyle = rgba(lit, 0.2); c.fillRect(-bw / 2, -bw * 0.35, bw, 3); c.restore(); }
        // a fallen column drum
        c.fillStyle = '#3e3c46'; c.save(); c.translate(-140, 90); c.rotate(-0.1); c.fillRect(-90, -22, 180, 44); c.fillStyle = '#2a2830'; ellipse(c, 90, 0, 10, 22); c.fill(); c.restore();
        grass(c, R.rnd, V.L, V.R, 20, 22, '#141a14', 160);
      } },
      { d: 1, paint: function (c, V, R) {
        // foreground broken wall
        c.fillStyle = '#05060a';
        c.beginPath(); c.moveTo(V.L - 60, V.bot + 60); c.lineTo(V.L - 60, 40); c.lineTo(V.L + 80, 60); c.lineTo(V.L + 110, 30); c.lineTo(V.L + 160, 80); c.lineTo(V.L + 220, V.bot + 60); c.fill();
        c.beginPath(); c.moveTo(V.R + 60, V.bot + 60); c.lineTo(V.R + 60, 90); c.lineTo(V.R - 90, 120); c.lineTo(V.R - 140, V.bot + 60); c.fill();
      } }
    ]
  });

  // ==================================================================
  // THE GREAT ARMY ON THE MARCH
  // ==================================================================
  defScene('army_march', {
    ground: 0.58, groundTall: 0.52, focus: [0, -40], vignette: 0.45,
    prep: function (V, R, pr) {
      R.clouds = makeCloudField(V, pr, 141, 8, V.tall ? -800 : -520, -140, '#6a6e78', 0.85, '#e8e0d0', 0.3, 1.5);
      R.birds = makeBirds(mulberry(14), V, 8, V.tall ? -600 : -400, -160);
      // the column follows a winding road from the near left to the far right
      R.road = function (u) { // u 0 near .. 1 far
        var x = lerp(V.L * 0.55, V.R * 0.45, u) + Math.sin(u * 6 + 0.5) * 160 * (1 - u), y = lerp(V.bot + 80, -6, Math.pow(u, 0.5));
        return [x, y, lerp(1.4, 0.08, Math.pow(u, 0.5))];
      };
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#3a404c'], [0.6, '#7a7e84'], [1, '#c0b8a8']]);
        glow(c, V.R * 0.25, -200, 500, '#fff2d8', 0.25);
      } },
      { d: 0.08, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 3); drawBirds(c, V, R.birds, t, '#1e1e24'); } },
      { d: 0.2, paint: function (c, V, R) {
        var f1 = makeRidge(142, -50, 110, 380, 4), f2 = makeRidge(143, -10, 60, 260, 4);
        ridgeFill(c, V, f1, '#6a6a70'); ridgeFill(c, V, f2, '#585848');
      } },
      { d: 0.5, paint: function (c, V, R) {
        // moorland with heather and the road
        c.fillStyle = lg(c, 0, -10, 0, V.bot, [[0, '#6a5a48'], [0.5, '#4a3e30'], [1, '#2a221a']]);
        c.fillRect(V.L - 60, -12, V.R - V.L + 120, V.bot + 80);
        for (var i = 0; i < 900; i++) { var hy = Math.pow(R.rnd(), 1.5) * V.bot, hx = rr(R.rnd, V.L, V.R), hs = 1 + hy / 120; c.fillStyle = rgba(pick(R.rnd, ['#7a4a6a', '#4a5a34', '#6a5a3a', '#5a3a4a']), 0.45); c.fillRect(hx, hy, rr(R.rnd, 3, 9) * hs, 1.4 * hs); }
        c.strokeStyle = 'rgba(110,92,70,0.7)'; c.lineCap = 'butt';
        for (var u = 0; u < 1; u += 0.01) { var a = R.road(u), b = R.road(u + 0.012); c.lineWidth = 150 * a[2]; line(c, a[0], a[1], b[0], b[1]); }
        c.strokeStyle = 'rgba(150,130,100,0.3)';
        for (u = 0; u < 1; u += 0.01) { a = R.road(u); b = R.road(u + 0.012); c.lineWidth = 60 * a[2]; line(c, a[0] + 10 * a[2], a[1], b[0] + 10 * b[2], b[1]); }
        // the marching host, far to near
        var rnd = R.rnd;
        for (u = 0.98; u > 0.02; u -= 0.0125 + (u < 0.4 ? 0.012 : 0)) {
          var p = R.road(u), s = p[2], h = 150 * s;
          for (var j = -1; j <= 1; j++) {
            if (rnd() < 0.15) continue;
            var px = p[0] + j * 26 * s + rr(rnd, -6, 6) * s, py = p[1] + j * 8 * s;
            if (rnd() < 0.07) { horse(c, px, py, h * 1.1, { col: '#18141a', flip: false, rider: { col: '#18141a', helmet: true, cloak: true, spear: true } }); continue; }
            person(c, px, py, h * rr(rnd, 0.92, 1.05), { col: hexMix('#2a2228', '#141014', u), helmet: rnd() < 0.6, spear: rnd() < 0.7, shield: s > 0.4 && rnd() < 0.6 ? SHIELD_DANE[Math.floor(rnd() * 7)] : (rnd() < 0.5), pat: Math.floor(rnd() * 6), cloak: rnd() < 0.5, stride: 0.08, beard: s > 0.4 && rnd() < 0.5 });
          }
        }
        // dust hanging over the column
        for (u = 0; u < 1; u += 0.05) { var d = R.road(u); c.globalAlpha = 0.18; spr(c, puffSprite('#b8a888', 1), d[0], d[1] - 30 * d[2], 260 * d[2], 160 * d[2]); }
        c.globalAlpha = 1;
      } },
      { d: 0.5, frame: function (c, V, R, t) {
        var a = R.road(0.18), b = R.road(0.42), d = R.road(0.7);
        banner(c, a[0] + 30, a[1], 330 * a[2], 110 * a[2], 70 * a[2], t, 0, ['#e8dcc0', '#141014'], 'raven');
        banner(c, b[0], b[1], 330 * b[2], 110 * b[2], 70 * b[2], t, 1.5, ['#9b1c1c', '#141014'], 'raven');
        banner(c, d[0], d[1], 330 * d[2], 110 * d[2], 70 * d[2], t, 3, ['#203a5c', '#e8dcc0'], 'dragon');
      } }
    ]
  });

  // ==================================================================
  // THE FORD AT ASHBY RIDGE: two shield-walls across a river
  // ==================================================================
  defScene('ashby_ford', {
    ground: 0.52, groundTall: 0.46, focus: [0, -20], vignette: 0.5,
    prep: function (V, R, pr) {
      var r = mulberry(151);
      R.clouds = makeCloudField(V, pr, 152, 7, V.tall ? -760 : -440, -150, '#8a8a90', 0.8, '#fff4dc', 0.4, 1.3);
      R.ripples = makeWaves(r, V, 120, 40, 120);
      R.glints = makeGlints(r, 80, V.R * 0.2, 44, 118, 300, 500, 10);
      R.birds = makeBirds(r, V, 6, V.tall ? -560 : -360, -180);
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#4e5a6c'], [0.6, '#94a0aa'], [1, '#d8d4c4']]);
        sun(c, V.R * 0.35, V.tall ? -560 : -330, 24, '#fff2d0', 0.7);
      } },
      { d: 0.08, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 2); drawBirds(c, V, R.birds, t, '#24242c'); } },
      { d: 0.2, paint: function (c, V, R) {
        // Ashby Ridge rising behind the Saxon line
        var f = function (x) { return -60 - 130 * Math.exp(-Math.pow((x - V.R * 0.35) / 520, 2)) - 30 * fbm(makeNoise(153), x / 200 + 9, 3); };
        ridgeFill(c, V, f, '#6a7464');
        c.fillStyle = 'rgba(40,52,40,0.85)';
        for (var x = V.L; x < V.R; x += 14) { var y = f(x); if (R.rnd() < 0.6) leafyTree(c, R.rnd, x, y + 14, rr(R.rnd, 30, 60), '#3a4a30', '#5a6a44', '#2a2a20'); }
        var f2 = makeRidge(154, -10, 40, 260, 3); ridgeFill(c, V, f2, '#5c6a48');
      } },
      { d: 0.4, paint: function (c, V, R) {
        // far bank meadow
        c.fillStyle = lg(c, 0, -12, 0, 42, [[0, '#6a7a44'], [1, '#4a5a30']]); c.fillRect(V.L - 60, -12, V.R - V.L + 120, 56);
        // the Saxon shield-wall facing us
        var rnd = R.rnd, y = 14, i = 0;
        for (var x = V.L - 10; x < V.R + 10; x += 15, i++) {
          var hh = 62 + rr(rnd, -4, 4);
          person(c, x, y, hh, { col: '#2a2a30', helmet: rnd() < 0.7, spear: rnd() < 0.8 });
        }
        i = 0;
        for (x = V.L - 4; x < V.R + 10; x += 14, i++) shield(c, x, y - 22, 9, SHIELD_SAXON[i % 5], i % 4, 0.45);
        // a second rank of spears bristling
        c.strokeStyle = '#2a2420'; c.lineWidth = 1;
        for (x = V.L; x < V.R; x += 9) line(c, x, y - 40, x + rr(rnd, -4, 4), y - 96);
      } },
      { d: 0.4, frame: function (c, V, R, t) {
        banner(c, -120, 10, 150, 54, 32, t, 0, ['#8c1d1d', '#e0c060'], 'dragon');
        banner(c, 160, 10, 140, 50, 30, t, 1.4, ['#e8dcc0', '#8c1d1d'], 'cross');
        if (!V.tall) banner(c, 420, 10, 130, 46, 28, t, 2.4, ['#2f4f7a', '#e0c060'], 'cross');
      } },
      { d: 0.5, paint: function (c, V, R) {
        // the river and its ford
        c.fillStyle = lg(c, 0, 36, 0, 130, [[0, '#7c8c96'], [0.5, '#5a6e7a'], [1, '#3e5260']]);
        c.beginPath(); c.moveTo(V.L - 60, 34); c.quadraticCurveTo(0, 46, V.R + 60, 30); c.lineTo(V.R + 60, 128); c.quadraticCurveTo(0, 116, V.L - 60, 132); c.closePath(); c.fill();
        // shallows and stepping stones
        c.fillStyle = 'rgba(200,190,160,0.28)'; ellipse(c, 20, 80, 190, 22); c.fill();
        for (var i = 0; i < 16; i++) { var sx = rr(R.rnd, -150, 180), sy = rr(R.rnd, 58, 104); c.fillStyle = '#6a6458'; ellipse(c, sx, sy, rr(R.rnd, 6, 14), rr(R.rnd, 3, 5)); c.fill(); c.fillStyle = 'rgba(255,255,240,0.3)'; ellipse(c, sx - 2, sy - 1.5, 4, 1.2); c.fill(); }
        // near bank
        c.fillStyle = lg(c, 0, 120, 0, V.bot, [[0, '#5a5a38'], [1, '#2a2a1c']]);
        c.beginPath(); c.moveTo(V.L - 60, 132); c.quadraticCurveTo(0, 116, V.R + 60, 128); c.lineTo(V.R + 60, V.bot + 60); c.lineTo(V.L - 60, V.bot + 60); c.fill();
        grass(c, R.rnd, V.L, V.R, 128, 14, '#6a6a40', 200);
        // reeds
        c.strokeStyle = '#3a4024'; c.lineWidth = 1.5;
        for (i = 0; i < 60; i++) { var rx = rr(R.rnd, V.L, V.R); if (Math.abs(rx) < 200) continue; var ry = rr(R.rnd, 120, 134); line(c, rx, ry, rx + rr(R.rnd, -6, 6), ry - rr(R.rnd, 20, 46)); }
      } },
      { d: 0.5, frame: function (c, V, R, t) {
        drawWaves(c, V, R.ripples, t * 2.2, '#dfe8ee', '#2e3e4a', 0.4);
        drawGlints(c, R.glints, t, '#fff8e8', 0.6);
        // foam around the ford stones
        c.fillStyle = 'rgba(240,245,250,0.35)';
        for (var i = 0; i < 8; i++) { var fx = -140 + i * 40 + Math.sin(t * 2 + i) * 4; ellipse(c, fx, 80 + Math.sin(i * 3) * 18, 10 + Math.sin(t * 3 + i) * 3, 2); c.fill(); }
      } },
      { d: 1, paint: function (c, V, R) {
        // the Danish shield-wall, seen from behind
        var rnd = R.rnd, y = V.bot * 0.62 + 120;
        for (var x = V.L - 30; x < V.R + 40; x += 62) {
          var h = 300 + rr(rnd, -14, 14), helm = rnd() < 0.75;
          person(c, x + rr(rnd, -6, 6), y + rr(rnd, -8, 8), h, { col: '#14100e', helmet: helm, spear: rnd() < 0.6, cloak: rnd() < 0.35, rim: '#fff0d0', rimA: 0.3, rimDx: -1 });
          // the back of the shield: rim and grip bar
          var sx = x - h * 0.15, sy = y - h * 0.58;
          c.fillStyle = '#2a1d14'; circle(c, sx, sy, h * 0.17); c.fill();
          c.strokeStyle = '#4a3624'; c.lineWidth = 3; circle(c, sx, sy, h * 0.165); c.stroke();
          c.strokeStyle = '#1a120c'; c.lineWidth = 6; line(c, sx - h * 0.12, sy, sx + h * 0.12, sy);
        }
      } },
      { d: 1, frame: function (c, V, R, t) {
        var y = V.bot * 0.62 + 120;
        banner(c, V.tall ? -120 : -280, y - 40, 420, 120, 76, t, 0.7, ['#e8dcc0', '#141014'], 'raven');
      } }
    ]
  });

  // ==================================================================
  // BATTLEFIELD AFTERMATH
  // ==================================================================
  defScene('battlefield_aftermath', {
    ground: 0.6, groundTall: 0.55, focus: [0, -60], vignette: 0.65,
    prep: function (V, R, pr) {
      R.clouds = makeCloudField(V, pr, 161, 6, V.tall ? -760 : -480, -150, '#3a2a30', 0.75, '#ff8a5a', 0.35, 1.4);
      R.crows = makeBirds(mulberry(16), V, 9, V.tall ? -600 : -400, -120);
      R.sun = [V.tall ? 60 : 140, -50];
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#1a1420'], [0.5, '#4a2a2e'], [0.85, '#a04a2e'], [1, '#d87a3a']]);
        sun(c, R.sun[0], R.sun[1], 46, '#ff6a2a', 0.8);
      } },
      { d: 0.08, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.2); drawBirds(c, V, R.crows, t * 0.8, '#0a0608'); } },
      { d: 0.2, paint: function (c, V, R) {
        var f = makeRidge(162, -20, 70, 320, 4); ridgeFill(c, V, f, '#3a2228');
        c.fillStyle = lg(c, 0, -60, 0, 10, [[0, 'rgba(255,140,90,0)'], [1, 'rgba(255,140,90,0.35)']]); c.fillRect(V.L - 60, -60, V.R - V.L + 120, 70);
      } },
      { d: 0.2, frame: function (c, V, R, t) {
        smokeColumn(c, V.L * 0.5, -40, 360, t, 0.2, { n: 8, col: '#2a2024', speed: 0.025, drift: 0.8, a: 0.5, w: 0.15, grow: 0.6 });
        smokeColumn(c, V.R * 0.6, -30, 300, t, 0.7, { n: 8, col: '#2a2024', speed: 0.03, drift: 0.7, a: 0.45, w: 0.15, grow: 0.6, lit: '#ff5a1a', litA: 0.5 });
        fire(c, V.R * 0.6, -26, 20, t, 3, { n: 3, w: 20, glow: 1.2, sparks: 2 });
      } },
      { d: 0.55, paint: function (c, V, R) {
        var rnd = R.rnd, i;
        c.fillStyle = lg(c, 0, -10, 0, V.bot, [[0, '#4a3026'], [0.4, '#2e1e18'], [1, '#120c0a']]);
        c.fillRect(V.L - 60, -12, V.R - V.L + 120, V.bot + 80);
        c.globalCompositeOperation = 'lighter';
        c.fillStyle = rg(c, R.sun[0], -10, 10, 520, [[0, 'rgba(255,120,60,0.35)'], [1, 'rgba(255,120,60,0)']]);
        c.save(); c.scale(1, 0.4); c.fillRect(R.sun[0] - 600, -40, 1200, 1400); c.restore();
        c.globalCompositeOperation = 'source-over';
        // the fallen: dark shapes, shields and spears, far to near
        for (i = 0; i < 70; i++) {
          var f = Math.pow(rnd(), 1.4), y = lerp(-4, V.bot * 0.9, f), s = lerp(0.25, 1.6, f), x = rr(rnd, V.L, V.R);
          var kind = rnd();
          if (kind < 0.35) { // a fallen body
            c.fillStyle = '#120a0a'; ellipse(c, x, y, 40 * s, 9 * s, rr(rnd, -0.2, 0.2)); c.fill(); circle(c, x - 40 * s, y - 3 * s, 8 * s); c.fill();
          } else if (kind < 0.6) { // a shield on the ground
            c.save(); c.translate(x, y); c.scale(1, 0.4); shield(c, 0, 0, 22 * s, pick(rnd, SHIELD_DANE.concat(SHIELD_SAXON)), Math.floor(rnd() * 6), 0.7); c.restore();
          } else if (kind < 0.85) { // a spear stuck in the earth
            c.strokeStyle = '#1a120c'; c.lineWidth = 2.5 * s; var lean = rr(rnd, -0.5, 0.5);
            line(c, x, y, x + lean * 80 * s, y - 120 * s);
            c.fillStyle = '#3a3634'; poly(c, [x + lean * 80 * s, y - 120 * s, x + lean * 88 * s + 3 * s, y - 136 * s, x + lean * 80 * s - 3 * s, y - 128 * s]); c.fill();
          } else { // a broken sword or axe haft
            c.strokeStyle = '#2a2420'; c.lineWidth = 2 * s; line(c, x, y, x + 30 * s, y - 20 * s);
          }
        }
        // a leaning standard with a torn banner
        var bx = V.tall ? -140 : -330, by = 60;
        c.strokeStyle = '#140c08'; c.lineWidth = 6; line(c, bx, by, bx + 60, by - 330);
        c.fillStyle = '#6a1a14';
        c.beginPath(); c.moveTo(bx + 58, by - 320); c.lineTo(bx + 160, by - 300); c.lineTo(bx + 140, by - 270); c.lineTo(bx + 150, by - 250); c.lineTo(bx + 110, by - 255); c.lineTo(bx + 120, by - 228); c.lineTo(bx + 74, by - 240); c.lineTo(bx + 52, by - 260); c.closePath(); c.fill();
        c.fillStyle = '#c9a24a'; c.beginPath(); c.arc(bx + 100, by - 280, 10, 0, TAU); c.fill();
        // crows on the ground
        for (i = 0; i < 6; i++) {
          var cx = rr(rnd, V.L * 0.6, V.R * 0.6), cy = rr(rnd, 40, 140), cs = 1 + cy / 120;
          c.fillStyle = '#060406'; ellipse(c, cx, cy - 8 * cs, 10 * cs, 6 * cs, -0.3); c.fill(); circle(c, cx + 9 * cs, cy - 13 * cs, 4 * cs); c.fill();
          poly(c, [cx + 12 * cs, cy - 14 * cs, cx + 18 * cs, cy - 12 * cs, cx + 12 * cs, cy - 11 * cs]); c.fill();
          c.lineWidth = 1; c.strokeStyle = '#060406'; line(c, cx, cy - 4 * cs, cx - 1, cy); line(c, cx + 3 * cs, cy - 4 * cs, cx + 4 * cs, cy);
        }
      } },
      { d: 1, paint: function (c, V, R) {
        // a lone survivor kneeling, leaning on his sword
        var x = V.tall ? 110 : 330, y = V.bot * 0.55 + 70;
        person(c, x, y, 300, { col: '#0c0808', kneel: true, cloak: true, helmet: false, beard: true, rim: '#ff8a4a', rimA: 0.6, rimDx: -1, flip: true });
        c.strokeStyle = '#0c0808'; c.lineWidth = 6; line(c, x - 70, y, x - 76, y - 140);
        c.lineWidth = 10; line(c, x - 92, y - 130, x - 60, y - 132);
        c.fillStyle = '#0a0606'; c.beginPath(); c.moveTo(V.L - 60, V.bot + 60); c.lineTo(V.L - 60, V.bot - 40); c.quadraticCurveTo(0, V.bot - 70, V.R + 60, V.bot - 30); c.lineTo(V.R + 60, V.bot + 60); c.fill();
      } }
    ]
  });

  // ==================================================================
  // THE SACRED GROVE: ancient snowy trees, the bonfire, carved idols
  // ==================================================================
  function idol(c, x, y, h, kind, lit) {
    var w = h * 0.13;
    c.fillStyle = lg(c, x - w, 0, x + w, 0, [[0, '#1a120c'], [0.5, '#4a3220'], [1, '#1a120c']]);
    c.beginPath(); c.moveTo(x - w, y); c.lineTo(x - w * 0.9, y - h * 0.8); c.quadraticCurveTo(x - w, y - h, x, y - h * 1.02); c.quadraticCurveTo(x + w, y - h, x + w * 0.9, y - h * 0.8); c.lineTo(x + w, y); c.closePath(); c.fill();
    // carved face
    var fy = y - h * 0.82;
    c.fillStyle = '#0c0806';
    c.fillRect(x - w * 0.7, fy - h * 0.05, w * 1.4, h * 0.02); // brow
    if (kind === 'odin') { c.fillRect(x - w * 0.55, fy, w * 0.35, h * 0.03); circle(c, x + w * 0.38, fy + h * 0.015, w * 0.16); c.fill(); }
    else { circle(c, x - w * 0.38, fy + h * 0.015, w * 0.16); c.fill(); circle(c, x + w * 0.38, fy + h * 0.015, w * 0.16); c.fill(); }
    c.fillRect(x - w * 0.08, fy + h * 0.02, w * 0.16, h * 0.07);
    c.fillRect(x - w * 0.45, fy + h * 0.12, w * 0.9, h * 0.02);
    // beard lines
    c.strokeStyle = '#0c0806'; c.lineWidth = Math.max(1, w * 0.08);
    for (var i = -2; i <= 2; i++) line(c, x + i * w * 0.18, fy + h * 0.16, x + i * w * 0.22, fy + h * 0.3);
    // carved bands
    for (i = 0; i < 4; i++) c.fillRect(x - w * 0.9, y - h * (0.5 - i * 0.1), w * 1.8, h * 0.015);
    if (kind === 'thor') { c.fillStyle = '#2a1a10'; c.fillRect(x + w * 0.9, y - h * 0.55, w * 0.25, h * 0.2); c.fillRect(x + w * 0.7, y - h * 0.6, w * 0.7, h * 0.08); }
    if (kind === 'frey') { c.strokeStyle = '#2a1a10'; c.lineWidth = w * 0.2; c.beginPath(); c.arc(x, y - h * 1.02, w * 0.9, Math.PI * 1.1, Math.PI * 1.9); c.stroke(); }
    if (lit) { c.globalCompositeOperation = 'lighter'; c.fillStyle = lg(c, x - w, 0, x + w, 0, [[0, rgba(lit, 0)], [0.6, rgba(lit, 0.05)], [1, rgba(lit, 0.3)]]); c.fillRect(x - w, y - h * 1.05, w * 2, h * 1.05); c.globalCompositeOperation = 'source-over'; }
    // snow cap
    c.fillStyle = '#dfe6f0'; c.beginPath(); c.moveTo(x - w * 0.8, y - h * 0.96); c.quadraticCurveTo(x, y - h * 1.1, x + w * 0.8, y - h * 0.96); c.quadraticCurveTo(x, y - h * 1.0, x - w * 0.8, y - h * 0.96); c.fill();
  }
  defScene('sacred_grove', {
    ground: 0.62, groundTall: 0.55, focus: [0, -80], vignette: 0.75,
    prep: function (V, R) { R.fireX = 0; R.fireY = 70; },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#04050a'], [0.6, '#0e1222'], [1, '#1e2232']]);
        stars(c, V, R.rnd, 200, -150, { a: 0.7 });
      } },
      { d: 0.15, paint: function (c, V, R) {
        pineRow(c, V, R.rnd, -10, 200, 340, 30, '#121628', false, null, 10);
        c.fillStyle = lg(c, 0, -120, 0, 10, [[0, 'rgba(40,40,60,0)'], [1, 'rgba(60,60,80,0.5)']]); c.fillRect(V.L - 60, -120, V.R - V.L + 120, 130);
      } },
      { d: 0.35, paint: function (c, V, R) {
        // ancient trees ringing the grove
        var xs = [V.L + 30, -360, 380, V.R - 20];
        if (V.tall) xs = [V.L + 10, V.R - 10];
        for (var i = 0; i < xs.length; i++) ancientTree(c, R.rnd, xs[i], 20 + (i % 2) * 10, 560, '#0e0b0c', '#9aa4b8', '#ff8a40', 0.25);
        // snow on the ground
        c.fillStyle = lg(c, 0, -10, 0, V.bot, [[0, '#4a5068'], [0.5, '#2e3246'], [1, '#14161e']]);
        c.beginPath(); c.moveTo(V.L - 60, 0); c.quadraticCurveTo(0, -16, V.R + 60, 4); c.lineTo(V.R + 60, V.bot + 60); c.lineTo(V.L - 60, V.bot + 60); c.fill();
        // idols in a half-ring behind the fire
        var idols = [[-230, 30, 230, 'frey'], [-110, 10, 270, 'odin'], [120, 10, 260, 'thor'], [240, 30, 220, 'odin']];
        for (i = 0; i < idols.length; i++) idol(c, idols[i][0] * (V.tall ? 0.75 : 1), idols[i][1], idols[i][2], idols[i][3], '#ff8a40');
        // an antlered skull on a pole and hanging offerings
        var px = V.tall ? 200 : 340;
        c.strokeStyle = '#140c08'; c.lineWidth = 6; line(c, px, 60, px, -200);
        c.fillStyle = '#d8cfba'; ellipse(c, px, -210, 14, 18); c.fill();
        c.fillStyle = '#140c08'; circle(c, px - 5, -214, 3); c.fill(); circle(c, px + 5, -214, 3); c.fill();
        c.strokeStyle = '#d8cfba'; c.lineWidth = 3;
        for (var s = -1; s <= 1; s += 2) { c.beginPath(); c.moveTo(px + s * 8, -224); c.quadraticCurveTo(px + s * 40, -250, px + s * 50, -290); c.stroke(); line(c, px + s * 30, -244, px + s * 44, -256); line(c, px + s * 44, -270, px + s * 60, -276); }
        // ribbons on a low branch
        // a gnarled bough reaching in from the left, hung with ribbons and a bone charm
        var bx0 = V.tall ? V.L + 10 : -360, by0 = -300, bx1 = V.tall ? 60 : 120, by1 = -330;
        var bq = function (u) { var mu = 1 - u; return [mu * mu * bx0 + 2 * mu * u * ((bx0 + bx1) / 2) + u * u * bx1, mu * mu * by0 + 2 * mu * u * (by0 - 70) + u * u * by1]; };
        c.strokeStyle = '#0e0b0c'; c.lineCap = 'round';
        for (var k = 0; k < 12; k++) { var p0 = bq(k / 12), p1 = bq((k + 1) / 12); c.lineWidth = 14 - k; line(c, p0[0], p0[1], p1[0], p1[1]); }
        c.strokeStyle = 'rgba(190,200,220,0.55)'; c.lineWidth = 2;
        c.beginPath(); for (k = 0; k <= 8; k++) { var ps = bq(k / 12); if (k === 0) c.moveTo(ps[0], ps[1] - 6); else c.lineTo(ps[0], ps[1] - 6 + k * 0.4); } c.stroke();
        for (i = 0; i < 6; i++) {
          var hp = bq(0.35 + i * 0.1), len = 36 + R.rnd() * 30;
          c.strokeStyle = pick(R.rnd, ['#9b1c1c', '#c9a24a', '#2f4f7a', '#9b1c1c']); c.lineWidth = 3;
          c.beginPath(); c.moveTo(hp[0], hp[1]); c.quadraticCurveTo(hp[0] + 4, hp[1] + len * 0.5, hp[0] - 2, hp[1] + len); c.stroke();
        }
        var cp = bq(0.62); c.strokeStyle = '#3a2a1a'; c.lineWidth = 1.5; line(c, cp[0], cp[1], cp[0], cp[1] + 44);
        c.fillStyle = '#d8cfba'; ellipse(c, cp[0], cp[1] + 52, 7, 9); c.fill();
        c.lineCap = 'butt';
        // stone ring of the hearth
        for (i = 0; i < 16; i++) { var a = i / 16 * TAU; c.fillStyle = i % 2 ? '#4a4648' : '#3a3638'; ellipse(c, R.fireX + Math.cos(a) * 70, R.fireY + Math.sin(a) * 18, 12, 7); c.fill(); }
        c.fillStyle = '#1a0e08'; ellipse(c, R.fireX, R.fireY, 60, 14); c.fill();
      } },
      { d: 0.35, frame: function (c, V, R, t) {
        firelight(c, R.fireX, R.fireY - 80, 560, t, 0, 0.3, '#ff7a30');
        c.globalCompositeOperation = 'lighter';
        c.fillStyle = rgba('#ff9a50', 0.12 + 0.05 * flick(t, 1)); ellipse(c, R.fireX, R.fireY + 30, 420, 90); c.fill();
        c.globalCompositeOperation = 'source-over';
        fire(c, R.fireX - 22, R.fireY + 4, 120, t, 0.2, { n: 6, w: 60, sparks: 8 });
        fire(c, R.fireX + 24, R.fireY + 6, 100, t, 1.9, { n: 5, w: 50 });
        smokeColumn(c, R.fireX, R.fireY - 140, 520, t, 0.5, { n: 9, col: '#2a2228', speed: 0.035, drift: 0.2, a: 0.4, w: 0.2, grow: 0.7, lit: '#ff6a2a', litA: 0.6 });
      } },
      { d: 1, paint: function (c, V, R) {
        // worshippers in the foreground, cloaked, facing the fire
        var xs = V.tall ? [-150, 150] : [-420, -250, 260, 440];
        for (var i = 0; i < xs.length; i++) person(c, xs[i], V.bot * 0.5 + 80 + (i % 2) * 20, 300, { col: '#08070a', hood: i % 2 === 0, cloak: true, rim: '#ff8a40', rimA: 0.55, rimDx: xs[i] < 0 ? 1 : -1, flip: xs[i] > 0 });
      } }
    ]
  });

  // ==================================================================
  // WINTER FOREST HUNT: bright cold day, birch and pine, tracks in the snow
  // ==================================================================
  defScene('forest_winter_hunt', {
    ground: 0.6, groundTall: 0.55, focus: [0, -80], vignette: 0.4, grain: 0.4,
    prep: function (V, R) { R.sun = [V.R * 0.3, V.tall ? -560 : -360]; },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#7ea4cc'], [0.6, '#b8d0e4'], [1, '#eef2f4']]);
        sun(c, R.sun[0], R.sun[1], 26, '#fffbe8', 0.9);
      } },
      { d: 0.15, paint: function (c, V, R) {
        pineRow(c, V, R.rnd, -10, 180, 300, 24, '#8a9cb4', true, '#c4d2e2', 10);
        c.fillStyle = lg(c, 0, -160, 0, 0, [[0, 'rgba(230,240,248,0)'], [1, 'rgba(230,240,248,0.6)']]); c.fillRect(V.L - 60, -160, V.R - V.L + 120, 170);
        pineRow(c, V, R.rnd, 6, 240, 380, 40, '#4e6278', true, '#d6e2ee', 14);
      } },
      { d: 0.15, paint: function (c, V, R) { rays(c, R.sun[0], R.sun[1], 1000, Math.PI / 2 + 0.35, 0.9, 7, '#fffbe8', 0.1, R.rnd); } },
      { d: 0.45, paint: function (c, V, R) {
        // deep snow with blue shadows
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#e8eff6'], [0.5, '#d4e0ec'], [1, '#a8bcd2']]);
        c.beginPath(); c.moveTo(V.L - 60, 10); c.quadraticCurveTo(0, -6, V.R + 60, 12); c.lineTo(V.R + 60, V.bot + 60); c.lineTo(V.L - 60, V.bot + 60); c.fill();
        // birches and pines in the midground, with long shadows toward the viewer
        var trees = [];
        for (var x = V.L - 20; x < V.R + 20; x += rr(R.rnd, 70, 140)) trees.push([x, rr(R.rnd, 10, 60), R.rnd() < 0.55]);
        for (var i = 0; i < trees.length; i++) {
          var tx = trees[i][0], ty = trees[i][1];
          c.fillStyle = 'rgba(110,140,190,0.25)'; poly(c, [tx - 6, ty, tx + 6, ty, tx - 120, V.bot + 60, tx - 160, V.bot + 60]); c.fill();
        }
        for (i = 0; i < trees.length; i++) {
          tx = trees[i][0]; ty = trees[i][1];
          if (trees[i][2]) { // birch: white trunk with black marks
            var h = rr(R.rnd, 380, 560), w = rr(R.rnd, 9, 14);
            c.fillStyle = lg(c, tx - w, 0, tx + w, 0, [[0, '#f4f2ea'], [0.6, '#d8d6ce'], [1, '#9a9a98']]);
            poly(c, [tx - w, ty, tx + w, ty, tx + w * 0.5, ty - h, tx - w * 0.5, ty - h]); c.fill();
            c.fillStyle = '#2a2a2a';
            for (var k = 0; k < 9; k++) { var my = ty - rr(R.rnd, 10, h - 20); c.fillRect(tx - w * 0.9, my, rr(R.rnd, w * 0.4, w * 1.4), 2.5); }
            c.strokeStyle = '#6a5a4a'; c.lineWidth = 2;
            for (k = 0; k < 4; k++) { var by = ty - h * rr(R.rnd, 0.5, 0.95); var d2 = R.rnd() < 0.5 ? -1 : 1; line(c, tx, by, tx + d2 * rr(R.rnd, 30, 70), by - rr(R.rnd, 20, 50)); }
          } else {
            pine(c, tx, ty, rr(R.rnd, 340, 500), '#2a3c3a', R.rnd, true, '#f6f9fb');
          }
        }
        // the boar's tracks leading into the trees, a fallen log
        c.fillStyle = 'rgba(90,110,150,0.45)';
        for (i = 0; i < 18; i++) { var u = i / 18, px = lerp(-60, 60, u) + Math.sin(u * 9) * 30, py = lerp(V.bot * 0.85, 30, Math.pow(u, 0.7)), ps = lerp(1.6, 0.4, u); ellipse(c, px - 6 * ps, py, 3 * ps, 2 * ps); c.fill(); ellipse(c, px + 6 * ps, py + 4 * ps, 3 * ps, 2 * ps); c.fill(); }
        c.fillStyle = '#4a3828'; c.save(); c.translate(V.tall ? 120 : 300, 110); c.rotate(-0.06); c.fillRect(-160, -22, 320, 44); c.fillStyle = '#6a5240'; ellipse(c, 160, 0, 12, 22); c.fill(); c.fillStyle = '#f4f8fa'; c.beginPath(); c.moveTo(-162, -22); c.quadraticCurveTo(0, -40, 162, -22); c.lineTo(162, -16); c.lineTo(-162, -16); c.fill(); c.restore();
        for (i = 0; i < 200; i++) { c.fillStyle = 'rgba(255,255,255,0.8)'; c.fillRect(rr(R.rnd, V.L, V.R), rr(R.rnd, 10, V.bot), 1.5, 1.5); }
      } },
      { d: 1, paint: function (c, V, R) {
        // a hunter crouched with a boar spear, foreground pine bough
        var x = V.tall ? -120 : -380, y = V.bot * 0.55 + 110;
        person(c, x, y, 280, { col: '#2a2420', kneel: true, cloak: true, spear: true, hood: true, rim: '#ffffff', rimA: 0.4, rimDx: 1 });
        // a snow-laden pine at the right edge
        pine(c, V.R + 10, V.bot + 40, V.bot - V.top + 80, '#1a2826', mulberry(7), true, '#f2f6fa');
      } }
    ]
  });

  // ==================================================================
  // HALDWICK FROM THE CLIFFS: the lost home under Osric, seen at night
  // ==================================================================
  defScene('haldwick_cliffs', {
    ground: 0.55, groundTall: 0.5, focus: [80, -40], vignette: 0.65,
    prep: function (V, R, pr) {
      var r = mulberry(171);
      R.moon = [-Math.min(V.R * 0.5, 400), V.tall ? -620 : -380];
      R.tw = makeTwinkles(r, V, 30, -100);
      R.clouds = makeCloudField(V, pr, 172, 5, V.tall ? -760 : -460, -200, '#1a2034', 0.65, '#b8c8e8', 0.35);
      R.glints = makeGlints(r, 140, R.moon[0], 3, V.bot, 30, 220, 12);
      R.waves = makeWaves(r, V, 90, 4, V.bot);
      R.fortX = V.tall ? 120 : Math.min(260, V.R * 0.33);
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#03050c'], [0.6, '#0d1630'], [1, '#26304e']]);
        stars(c, V, R.rnd, 300, -60);
        moon(c, R.moon[0], R.moon[1], 32, {});
      } },
      { d: 0.04, frame: function (c, V, R, t) { drawTwinkles(c, R.tw, t); } },
      { d: 0.1, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.5); } },
      { d: 0.3, paint: function (c, V, R) {
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, '#1c2848'], [0.3, '#101a32'], [1, '#04060c']]);
        c.fillRect(V.L - 60, 0, V.R - V.L + 120, V.bot + 60);
        c.globalCompositeOperation = 'lighter';
        c.fillStyle = lg(c, 0, 0, 0, V.bot, [[0, 'rgba(160,190,235,0.25)'], [1, 'rgba(160,190,235,0.03)']]);
        c.beginPath(); c.moveTo(R.moon[0] - 20, 0); c.lineTo(R.moon[0] + 20, 0); c.lineTo(R.moon[0] + 220, V.bot); c.lineTo(R.moon[0] - 220, V.bot); c.closePath(); c.fill();
        c.globalCompositeOperation = 'source-over';
      } },
      { d: 0.32, frame: function (c, V, R, t) { drawWaves(c, V, R.waves, t * 1.4, '#6a86bb', '#020308', 0.35); drawGlints(c, R.glints, t, '#e4edff', 0.85); } },
      { d: 0.45, paint: function (c, V, R) {
        // the headland of Haldwick across the bay
        var fx = R.fortX;
        c.fillStyle = '#0b0e18';
        c.beginPath(); c.moveTo(fx - 300, 40); c.lineTo(fx - 240, -20); c.lineTo(fx - 200, -70); c.lineTo(fx - 120, -90); c.lineTo(fx + 160, -96); c.lineTo(fx + 260, -70); c.lineTo(fx + 330, -20); c.lineTo(fx + 420, 40); c.closePath(); c.fill();
        c.strokeStyle = 'rgba(140,165,215,0.3)'; c.lineWidth = 1.5; c.beginPath(); c.moveTo(fx - 300, 40); c.lineTo(fx - 240, -20); c.lineTo(fx - 200, -70); c.lineTo(fx - 120, -90); c.stroke();
        // walls, hall, towers
        for (var x = fx - 190; x < fx + 260; x += 8) { var y = -92 + (x > fx + 160 ? (x - fx - 160) * 0.2 : 0); c.fillStyle = '#0a0c14'; poly(c, [x, y, x, y - 30, x + 4, y - 35, x + 8, y - 30, x + 8, y]); c.fill(); }
        hall(c, R.rnd, fx, -110, 190, 100, { style: 'saxon', wall: '#0c0c12', roofCol: ['#1c2030', '#0a0c12'], light: '#8aa0d0', lightA: 0.25, lightSide: -1, windows: 1, door: 0.7 });
        watchtower(c, fx - 180, -88, 90, '#0a0c14', '#8aa0d0', 0.2);
        watchtower(c, fx + 220, -84, 84, '#0a0c14', '#8aa0d0', 0.2);
        // Osric's boar banner on the hall
        c.strokeStyle = '#0a0c14'; c.lineWidth = 2; line(c, fx, -210, fx, -260);
        c.fillStyle = '#2e4a2a'; c.fillRect(fx, -260, 34, 22);
        c.fillStyle = '#c9c0a8'; ellipse(c, fx + 17, -249, 8, 5); c.fill(); poly(c, [fx + 9, -252, fx + 4, -256, fx + 10, -248]); c.fill();
      } },
      { d: 0.45, frame: function (c, V, R, t) {
        var fx = R.fortX;
        // patrol torches walking the walls
        for (var i = 0; i < 3; i++) {
          var u = (Math.sin(t * 0.12 + i * 2.1) + 1) / 2, x = lerp(fx - 180, fx + 160, u);
          fire(c, x, -126, 7, t, i, { n: 2, w: 2, glow: 2.2, sparks: 0 });
        }
        fire(c, fx - 180, -186, 8, t, 4, { n: 2, w: 3, glow: 2.4, sparks: 0 });
        fire(c, fx + 220, -176, 8, t, 5, { n: 2, w: 3, glow: 2.4, sparks: 0 });
        smokeColumn(c, fx, -214, 200, t, 0.3, { n: 6, col: '#2a2e3a', speed: 0.03, drift: 0.5, a: 0.4, w: 0.12, grow: 0.5 });
        // surf at the foot of the headland
        c.fillStyle = 'rgba(200,215,240,' + (0.25 + 0.15 * Math.sin(t * 1.3)).toFixed(3) + ')';
        ellipse(c, fx - 260, 38, 60 + Math.sin(t * 1.3) * 12, 4); c.fill(); ellipse(c, fx + 400, 38, 50 + Math.sin(t * 1.1) * 10, 4); c.fill();
      } },
      { d: 1, paint: function (c, V, R) {
        // our cliff top: grass and rock in the foreground
        c.fillStyle = '#05060a';
        c.beginPath(); c.moveTo(V.L - 60, V.bot + 60); c.lineTo(V.L - 60, 120); c.quadraticCurveTo(V.L * 0.3, 100, -40, 170); c.quadraticCurveTo(V.R * 0.3, 230, V.R + 60, 220); c.lineTo(V.R + 60, V.bot + 60); c.fill();
        c.strokeStyle = 'rgba(140,165,215,0.25)'; c.lineWidth = 2; c.beginPath(); c.moveTo(V.L - 60, 120); c.quadraticCurveTo(V.L * 0.3, 100, -40, 170); c.quadraticCurveTo(V.R * 0.3, 230, V.R + 60, 220); c.stroke();
        grass(c, R.rnd, V.L - 40, -20, 130, 40, '#070a0e', 160);
        rock(c, R.rnd, V.L + 120, 140, 70, 40, '#0a0c12', '#8aa0d0');
      } },
      { d: 1, frame: function (c, V, R, t) {
        // wind in the cliff-top grass
        c.strokeStyle = '#0a0d12'; c.lineWidth = 2; c.lineCap = 'round';
        for (var i = 0; i < 40; i++) { var x = V.L + i * 14, y = 128 + Math.sin(i) * 6 + i * 1.2; var bend = Math.sin(t * 1.6 + i * 0.4) * 10 + 8; c.beginPath(); c.moveTo(x, y + 20); c.quadraticCurveTo(x + bend * 0.3, y - 10, x + bend, y - 36); c.stroke(); }
      } }
    ]
  });

  // ==================================================================
  // FISHING HUT on a grey shore
  // ==================================================================
  defScene('fishing_hut', {
    ground: 0.56, groundTall: 0.5, focus: [-60, -60], vignette: 0.5,
    prep: function (V, R, pr) {
      var r = mulberry(181);
      R.clouds = makeCloudField(V, pr, 182, 8, V.tall ? -760 : -460, -120, '#5a626e', 0.85, '#d8c8b8', 0.25, 1.4);
      R.waves = makeWaves(r, V, 110, 4, 90);
      R.birds = makeBirds(r, V, 5, V.tall ? -560 : -340, -140);
      R.hutX = V.tall ? -110 : -240;
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#3a404c'], [0.6, '#6a6e76'], [1, '#b0a498']]);
        glow(c, V.R * 0.4, -40, 400, '#e8a878', 0.3);
      } },
      { d: 0.08, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 2.4); drawBirds(c, V, R.birds, t, '#1e2026'); } },
      { d: 0.3, paint: function (c, V, R) {
        c.fillStyle = lg(c, 0, 0, 0, 110, [[0, '#5a6670'], [1, '#2e3a44']]); c.fillRect(V.L - 60, 0, V.R - V.L + 120, 120);
        c.fillStyle = 'rgba(232,168,120,0.18)'; c.fillRect(V.L - 60, 0, V.R - V.L + 120, 3);
      } },
      { d: 0.35, frame: function (c, V, R, t) {
        drawWaves(c, V, R.waves, t * 1.3, '#dfe4e8', '#1e2830', 0.45);
        // waves running up the shingle
        for (var i = 0; i < 3; i++) {
          var ph = ((t * 0.18 + i / 3) % 1), y = 84 + ph * 30, a = Math.sin(ph * Math.PI);
          c.strokeStyle = 'rgba(240,244,246,' + (0.55 * a).toFixed(3) + ')'; c.lineWidth = 3;
          c.beginPath(); c.moveTo(V.L - 60, y); for (var x = V.L - 60; x <= V.R + 60; x += 30) c.lineTo(x, y + Math.sin(x * 0.02 + i) * 4); c.stroke();
        }
      } },
      { d: 0.5, paint: function (c, V, R) {
        // pebble shore
        c.fillStyle = lg(c, 0, 90, 0, V.bot, [[0, '#6a625a'], [1, '#2a2622']]);
        c.beginPath(); c.moveTo(V.L - 60, 96); c.quadraticCurveTo(0, 86, V.R + 60, 100); c.lineTo(V.R + 60, V.bot + 60); c.lineTo(V.L - 60, V.bot + 60); c.fill();
        for (var i = 0; i < 420; i++) { var px = rr(R.rnd, V.L, V.R), py = 96 + Math.pow(R.rnd(), 1.3) * (V.bot - 96), ps = 0.7 + (py - 96) / 140; c.fillStyle = rgba(pick(R.rnd, ['#7a7268', '#4a443e', '#8a847a', '#3a3632']), 0.45); ellipse(c, px, py, rr(R.rnd, 2, 5) * ps, rr(R.rnd, 1.2, 3) * ps); c.fill(); }
        var hx = R.hutX;
        // drying racks with nets
        for (var k = 0; k < 2; k++) {
          var nx = hx + 230 + k * 150;
          c.strokeStyle = '#2a2018'; c.lineWidth = 5; line(c, nx, 120, nx, -20); line(c, nx + 120, 120, nx + 120, -20); c.lineWidth = 4; line(c, nx - 6, -14, nx + 126, -14);
          c.strokeStyle = 'rgba(40,36,30,0.75)'; c.lineWidth = 1;
          for (var j = 0; j <= 12; j++) { c.beginPath(); c.moveTo(nx + j * 10, -14); c.quadraticCurveTo(nx + j * 10 + 3, 40, nx + j * 10 - 2, 90 - Math.abs(j - 6) * 5); c.stroke(); }
          for (j = 0; j < 9; j++) { c.beginPath(); c.moveTo(nx, -4 + j * 10); c.quadraticCurveTo(nx + 60, 4 + j * 11, nx + 120, -4 + j * 10); c.stroke(); }
        }
        // fish drying on a line
        c.strokeStyle = '#2a2018'; c.lineWidth = 1.5; line(c, hx - 230, -10, hx - 110, -2);
        for (i = 0; i < 6; i++) { var fx = hx - 220 + i * 20; c.fillStyle = '#8a8070'; ellipse(c, fx, -2 + i * 1.3 + 12, 3, 12); c.fill(); }
        // upturned boat
        c.fillStyle = '#3a2a1e'; c.beginPath(); c.moveTo(hx + 160, 170); c.quadraticCurveTo(hx + 290, 100, hx + 420, 170); c.closePath(); c.fill();
        c.strokeStyle = 'rgba(0,0,0,0.4)'; c.lineWidth = 1.5; for (j = 1; j < 4; j++) { c.beginPath(); c.moveTo(hx + 170 + j * 6, 170 - j * 2); c.quadraticCurveTo(hx + 290, 104 + j * 14, hx + 410 - j * 6, 170 - j * 2); c.stroke(); }
        // the hut: driftwood walls, turf roof, smoke
        c.fillStyle = lg(c, hx - 110, 0, hx + 110, 0, [[0, '#5a4c3e'], [1, '#2e261e']]); c.fillRect(hx - 110, 0, 220, 110);
        c.strokeStyle = 'rgba(0,0,0,0.35)'; c.lineWidth = 2; for (j = 0; j < 9; j++) line(c, hx - 110, 8 + j * 12, hx + 110, 6 + j * 12 + (j % 2 ? 2 : -2));
        c.fillStyle = lg(c, 0, -110, 0, 10, [[0, '#4a5236'], [1, '#2a3020']]); poly(c, [hx - 140, 10, hx - 40, -104, hx + 40, -104, hx + 140, 10]); c.fill();
        c.fillStyle = 'rgba(160,170,120,0.2)'; poly(c, [hx - 140, 10, hx - 40, -104, hx - 20, -104, hx - 110, 10]); c.fill();
        c.strokeStyle = 'rgba(20,24,14,0.5)'; c.lineWidth = 1; for (j = 0; j < 40; j++) { var gx = rr(R.rnd, hx - 120, hx + 120), gy = rr(R.rnd, -100, 6); line(c, gx, gy, gx + rr(R.rnd, -3, 3), gy + 6); }
        c.fillStyle = '#2a2018'; poly(c, [hx - 146, 12, hx - 40, -108, hx - 34, -102, hx - 136, 14]); c.fill(); poly(c, [hx + 146, 12, hx + 40, -108, hx + 34, -102, hx + 136, 14]); c.fill();
        grass(c, R.rnd, hx - 130, hx + 130, -2, 14, '#4a5638', 70);
        c.fillStyle = '#140e0a'; c.fillRect(hx + 20, 30, 44, 80);
        c.fillStyle = 'rgba(255,170,90,0.85)'; c.fillRect(hx + 26, 36, 32, 74);
        c.fillStyle = '#2a2018'; c.fillRect(hx + 4, 30, 6, 80); c.fillRect(hx - 20, -118, 14, 22);
        // oars and a lobster creel
        c.strokeStyle = '#4a3a2a'; c.lineWidth = 4; line(c, hx - 130, 110, hx - 100, -30); line(c, hx - 116, 112, hx - 80, -24);
        c.fillStyle = '#5a4a36'; c.beginPath(); c.arc(hx - 60, 110, 20, Math.PI, 0); c.fill();
      } },
      { d: 0.5, frame: function (c, V, R, t) {
        var hx = R.hutX;
        smokeColumn(c, hx - 13, -120, 300, t, 0.2, { n: 8, col: '#8a8a8e', speed: 0.04, drift: 0.9, a: 0.4, w: 0.1, grow: 0.5 });
        firelight(c, hx + 42, 80, 110, t, 0.5, 0.3, '#ffa050');
      } }
    ]
  });

  // ==================================================================
  // BORDER VILLAGE between the Saxon and Danish lands
  // ==================================================================
  defScene('border_village', {
    ground: 0.6, groundTall: 0.55, focus: [0, -60], vignette: 0.45,
    prep: function (V, R, pr) {
      R.clouds = makeCloudField(V, pr, 191, 7, V.tall ? -760 : -480, -160, '#e8e8ec', 0.85, '#ffffff', 0.4, 1.3);
      R.birds = makeBirds(mulberry(19), V, 5, V.tall ? -560 : -360, -180);
      R.houses = V.tall ? [[-220, 10, 110], [-60, -14, 84], [170, 20, 120]] : [[-460, 20, 120], [-300, -10, 90], [-130, 6, 110], [200, -6, 96], [380, 18, 124]];
    },
    layers: [
      { d: 0.04, paint: function (c, V, R) {
        vGrad(c, V, V.top, 0, [[0, '#5a86b4'], [0.6, '#9cbcd8'], [1, '#e4e8e0']]);
        sun(c, -V.R * 0.4, V.tall ? -640 : -400, 24, '#fff8e0', 0.8);
      } },
      { d: 0.08, frame: function (c, V, R, t) { drawCloudField(c, V, R.clouds, t * 1.8); drawBirds(c, V, R.birds, t, '#2a3038'); } },
      { d: 0.2, paint: function (c, V, R) {
        var f1 = makeRidge(192, -60, 90, 380, 4), f2 = makeRidge(193, -20, 50, 260, 4);
        ridgeFill(c, V, f1, '#7a96a0'); ridgeFill(c, V, f2, '#6a8a58');
        // the boundary dyke running over the hill
        c.strokeStyle = '#4a6040'; c.lineWidth = 4; c.beginPath();
        for (var x = V.L; x < V.R; x += 10) { var y = f2(x) + 10 + (x - V.L) * 0.01; if (x === V.L) c.moveTo(x, y); else c.lineTo(x, y); } c.stroke();
        for (x = V.L; x < V.R; x += 16) if (R.rnd() < 0.6) leafyTree(c, R.rnd, x, f2(x) + 14, rr(R.rnd, 30, 60), '#3a5a30', '#6a8a48', '#2a2a20');
      } },
      { d: 0.45, paint: function (c, V, R) {
        var rnd = R.rnd, i;
        c.fillStyle = lg(c, 0, -10, 0, V.bot, [[0, '#8aa05a'], [0.5, '#6a8a44'], [1, '#3a5228']]);
        c.fillRect(V.L - 60, -12, V.R - V.L + 120, V.bot + 80);
        // strip fields
        for (i = 0; i < 6; i++) { c.fillStyle = rgba(i % 2 ? '#b8a860' : '#7a9a4a', 0.5); poly(c, [V.L - 60 + i * 80, -8, V.L + 20 + i * 80, -8, V.L - 200 + i * 140, 60, V.L - 280 + i * 140, 60]); c.fill(); }
        // the road through the village
        c.fillStyle = '#a89470'; c.beginPath(); c.moveTo(-30, -10); c.quadraticCurveTo(60, 60, -60, V.bot + 60); c.lineTo(160, V.bot + 60); c.quadraticCurveTo(140, 60, 20, -10); c.fill();
        // small timber church with a cross
        var cx = V.tall ? 60 : 60, cy = -16;
        c.fillStyle = '#5a4634'; c.fillRect(cx - 50, cy - 60, 100, 60);
        c.fillStyle = '#6a5438'; poly(c, [cx - 60, cy - 58, cx, cy - 120, cx + 60, cy - 58]); c.fill();
        c.fillStyle = '#2a2018'; c.fillRect(cx - 12, cy - 36, 24, 36);
        c.strokeStyle = '#2a2018'; c.lineWidth = 4; line(c, cx, cy - 120, cx, cy - 154); line(c, cx - 11, cy - 142, cx + 11, cy - 142);
        // cottages
        for (i = 0; i < R.houses.length; i++) { var hh = R.houses[i]; cottage(c, rnd, hh[0], hh[1], hh[2], { wall: pick(rnd, ['#8a7658', '#7a6a50', '#9a8664']), roofCol: ['#9a8050', '#4a3a24'], light: '#fff8e0', lightA: 0.2, door: 0 }); }
        // well and fences
        c.fillStyle = '#6a6460'; c.fillRect(-200, 60, 50, 30); c.fillStyle = '#3a2a1c'; c.fillRect(-200, 20, 5, 40); c.fillRect(-155, 20, 5, 40); poly(c, [-210, 22, -175, 4, -140, 22]); c.fill();
        c.strokeStyle = '#4a3624'; c.lineWidth = 2.5;
        for (var x = V.L; x < V.R; x += 28) { if (Math.abs(x - 40) < 110) continue; line(c, x, 110, x, 84); }
        line(c, V.L, 92, -70, 92); line(c, 150, 92, V.R, 92); line(c, V.L, 102, -70, 102); line(c, 150, 102, V.R, 102);
        // villagers and chickens
        person(c, -100, 80, 70, { col: '#3a3028', dress: true, hair: true, arms: 'fwd' });
        person(c, 230, 120, 80, { col: '#2e2a24', spear: false, beard: true });
        for (i = 0; i < 5; i++) { var hx = rr(rnd, -60, 120), hy = rr(rnd, 120, 170); c.fillStyle = pick(rnd, ['#f0e8d8', '#8a5a2a', '#3a2a1a']); ellipse(c, hx, hy, 7, 5); c.fill(); circle(c, hx + 6, hy - 5, 3); c.fill(); c.fillStyle = '#c03020'; c.fillRect(hx + 5, hy - 9, 2, 3); }
        // a cart by the road
        c.fillStyle = '#4a3624'; c.fillRect(220, 160, 120, 16); c.strokeStyle = '#3a2a1c'; c.lineWidth = 4; circle(c, 250, 186, 18); c.stroke(); line(c, 340, 166, 400, 196);
        grass(c, rnd, V.L, V.R, V.bot - 10, 20, '#3a5a24', 200);
      } },
      { d: 0.45, frame: function (c, V, R, t) {
        for (var i = 0; i < R.houses.length; i += 2) { var hh = R.houses[i]; smokeColumn(c, hh[0], hh[1] - hh[2] * 1.05, 200, t, i * 0.3, { n: 6, col: '#e0e0e0', speed: 0.035, drift: 0.6, a: 0.3, w: 0.1, grow: 0.45 }); }
      } }
    ]
  });

  // ==================================================================
  // PORTRAITS (SVG, viewBox 0 0 200 240)
  // ------------------------------------------------------------------
  // Busts are built from layered, shaded shapes: backdrop, shoulders and
  // clothing, neck, head with skin shading, ears, eyes, brows, nose, mouth,
  // beard, hair, headwear and accessories, then mood overlays (tears, cuts,
  // flush, pallor). Every id in ENGINE.md section 4 has its own recipe.
  // ==================================================================
  var SKIN = { fair: '#ecc8a4', ruddy: '#e0b08c', tan: '#d4a07c', weathered: '#c4926e', pale: '#f0d4b8', child: '#f4d0b0', grey: '#d8b898' };
  var OUT = '#1d1310';
  var uidN = 0;
  var PSCALE = 1.16;
  function f1(n) { return Math.round(n * 10) / 10; }
  function P() { var s = ''; for (var i = 0; i < arguments.length; i++) s += (typeof arguments[i] === 'number' ? f1(arguments[i]) : arguments[i]) + ' '; return s; }
  function shade(c, t) { return t >= 0 ? hexMix(c, '#ffffff', t) : hexMix(c, '#000000', -t); }

  // Character recipes ------------------------------------------------
  var CH = {
    aldric_child: { skin: 'child', age: 'child', hair: 'short', hairCol: '#8a6238', eyes: '#4f7fb0', cloth: 'tunic', clothCol: '#2f5a8e', trim: '#c9a24a', bg: '#1d2a40' },
    ulfr_teen: { skin: 'fair', age: 'teen', hair: 'sidebraids', hairCol: '#a07a42', eyes: '#5a86a8', cloth: 'jerkin', clothCol: '#5a3a22', bg: '#2a2430', lean: true },
    ulfr: { skin: 'fair', age: 'man', hair: 'tiedback', hairCol: '#9a7a40', beard: 'short', beardCol: '#8a6a3a', eyes: '#5a86a8', cloth: 'mail', mantle: 'wolf', bg: '#202838' },
    eadwulf: { skin: 'ruddy', age: 'mid', hair: 'long', hairCol: '#5a3a22', beard: 'full', beardCol: '#5a3a22', eyes: '#4a6a8a', cloth: 'tunic', clothCol: '#7a2a20', cloak: '#24467a', torc: true, brooch: '#c9a24a', bg: '#1e2840', lines: 1 },
    osric: { skin: 'fair', age: 'mid', hair: 'neat', hairCol: '#7a6a5a', beard: 'neat', beardCol: '#8a7c70', eyes: '#6a7a5a', cloth: 'robe', clothCol: '#2e5a34', trim: '#c9a24a', brooch: '#c9a24a', ringHand: true, bg: '#1e2a22', lines: 1, handsome: true },
    hooded_man: { special: 'hooded', bg: '#14141a' },
    leofrun_child: { skin: 'child', age: 'small', hair: 'girlbraids', hairCol: '#d8b870', eyes: '#5a8ab8', cloth: 'dress', clothCol: '#8aa070', trim: '#e8dcc0', bg: '#2a3428', female: true },
    cenwulf: { skin: 'weathered', age: 'old', hair: 'short', hairCol: '#6a6258', beard: 'full', beardCol: '#7a7268', grey: true, eyes: '#5a7a8a', cloth: 'mail', cloak: '#5a3a24', brooch: '#9a9a9a', bg: '#28241e', lines: 2, scars: [[118, 92, 128, 104]] },
    cenwulf_old: { skin: 'grey', age: 'old', hair: 'longwild', hairCol: '#9a948a', beard: 'longgrey', beardCol: '#a8a298', eyes: '#5a7a8a', cloth: 'rags', clothCol: '#4a4238', collar: true, bg: '#1c1c22', lines: 3, gaunt: true, scars: [[118, 92, 128, 104]] },
    hrolf: { skin: 'tan', age: 'man', hair: 'longwild', hairCol: '#16110e', beard: 'big', beardCol: '#16110e', eyes: '#3a2a1a', cloth: 'mail', mantle: 'bear', broad: 1.25, bg: '#2a1614', scarEye: true, lines: 1, heavyBrow: true },
    sigtrygg: { skin: 'ruddy', age: 'old', hair: 'long', hairCol: '#9a948c', beard: 'twobraids', beardCol: '#a8a29a', eyes: '#6a8aa0', cloth: 'mail', mantle: 'fur', broad: 1.15, bg: '#23262e', lines: 2, scars: [[70, 90, 80, 100], [124, 124, 134, 130], [80, 70, 92, 66]], warm: true },
    eydis: { skin: 'fair', age: 'young', hair: 'warbraids', hairCol: '#c0602a', eyes: '#4a8a6a', cloth: 'tunic', clothCol: '#4a3a5a', trim: '#c9a24a', brooch: '#c9a24a', shieldBack: true, freckles: true, bg: '#2e2028', female: true, grin: true },
    bjarki: { skin: 'fair', age: 'young', hair: 'shavedsides', hairCol: '#c8a060', beard: 'sparse', beardCol: '#b89050', eyes: '#6a9ac0', cloth: 'jerkin', clothCol: '#3a2e26', tattoo: true, bg: '#1e2630', smirk: true },
    bjarki_brother: { skin: 'ruddy', age: 'man', hair: 'shavedsides', hairCol: '#b08a50', beard: 'full', beardCol: '#a07a40', eyes: '#5a7a98', cloth: 'mail', mantle: 'fur', broad: 1.2, tattoo: true, bg: '#262428', heavyBrow: true, lines: 1 },
    wynstan: { skin: 'pale', age: 'young', hair: 'tonsure', hairCol: '#5a3e26', eyes: '#6a5a3a', cloth: 'habit', clothCol: '#5a3e28', bg: '#24201c', wry: true },
    saxon_boy: { skin: 'fair', age: 'teen', hair: 'messy', hairCol: '#6a5032', eyes: '#5a7a90', cloth: 'tunic', clothCol: '#6a6250', dirty: true, bg: '#2a2622', scared: true },
    gytha: { skin: 'weathered', age: 'mid', hair: 'scarf', hairCol: '#5a4030', eyes: '#5a6a5a', cloth: 'rags', clothCol: '#5a5248', scarfCol: '#a89a80', collar: true, bg: '#22201e', female: true, lines: 1, tired: true },
    thorvald: { skin: 'weathered', age: 'old', hair: 'none', hairCol: '#e8e4dc', beard: 'longwhite', beardCol: '#ece8e0', eyes: '#7a9ab0', cloth: 'robe', clothCol: '#3a3028', trim: '#8a6a3a', special: 'antlers', staff: true, bg: '#1a1e1a', lines: 3 },
    arnbjorn: { skin: 'ruddy', age: 'old', hair: 'long', hairCol: '#c8c4bc', beard: 'full', beardCol: '#d0ccc4', eyes: '#6a8090', cloth: 'tunic', clothCol: '#6a1e1a', cloak: '#2a3a5a', torc: true, armRings: true, brooch: '#c9a24a', broad: 1.1, bg: '#2a2218', lines: 3 },
    wulfstan: { skin: 'weathered', age: 'old', hair: 'cap', hairCol: '#9a948c', capCol: '#2e3e5a', beard: 'scruffy', beardCol: '#a8a298', eyes: '#6a8aa0', cloth: 'tunic', clothCol: '#5a5a4a', bg: '#1e2830', lines: 3 },
    beornoth: { skin: 'ruddy', age: 'mid', hair: 'short', hairCol: '#4a3220', helm: 'spangen', beard: 'thick', beardCol: '#4a3220', eyes: '#4a5a6a', cloth: 'mail', cloak: '#7a2420', brooch: '#9a9a9a', broad: 1.15, bg: '#241e1c', lines: 1, heavyBrow: true },
    dane_warrior: { skin: 'fair', age: 'man', hair: 'long', hairCol: '#b89458', helm: 'conical', beard: 'braided', beardCol: '#b08a50', eyes: '#5a86a8', cloth: 'mail', mantle: 'fur', bg: '#222630' },
    dane_woman: { skin: 'fair', age: 'young', hair: 'bun', hairCol: '#c8a868', eyes: '#5a8aa8', cloth: 'apron', clothCol: '#4a5a7a', apronCol: '#8a3a2a', bg: '#26242c', female: true },
    saxon_warrior: { skin: 'ruddy', age: 'man', hair: 'short', hairCol: '#5a4028', helm: 'leather', beard: 'short', beardCol: '#5a4028', eyes: '#5a6a7a', cloth: 'padded', clothCol: '#6a5a40', spear: true, bg: '#24261e' },
    saxon_monk: { skin: 'fair', age: 'old', hair: 'tonsure', hairCol: '#8a847c', eyes: '#6a7a8a', cloth: 'habit', clothCol: '#3a3632', bg: '#1e1c1c', lines: 2 },
    saxon_villager: { skin: 'tan', age: 'mid', hair: 'hooddown', hairCol: '#6a5034', hoodCol: '#5a6a3a', beard: 'stubble', beardCol: '#5a4430', eyes: '#5a6a5a', cloth: 'tunic', clothCol: '#7a6a4a', bg: '#22261e', lines: 1 },
    dane_settler: { skin: 'ruddy', age: 'mid', hair: 'cap', hairCol: '#a0582a', capCol: '#6a5a3a', beard: 'full', beardCol: '#a0582a', eyes: '#5a86a8', cloth: 'tunic', clothCol: '#4a5a4a', bg: '#242822', lines: 1 },
    thrall: { skin: 'tan', age: 'man', hair: 'cropped', hairCol: '#3a2a1e', beard: 'stubble', beardCol: '#3a2a1e', eyes: '#4a4a3a', cloth: 'rags', clothCol: '#5a5246', collar: true, bg: '#1e1c1a', gaunt: true, tired: true },
    boar: { special: 'boar', bg: '#1e1a14' },
    wolf: { special: 'wolf', bg: '#1a1e24' }
  };
  var PORTRAIT_IDS = ['aldric_child', 'ulfr_teen', 'ulfr', 'eadwulf', 'osric', 'hooded_man', 'leofrun_child', 'cenwulf', 'cenwulf_old', 'hrolf', 'sigtrygg', 'eydis', 'bjarki', 'bjarki_brother', 'wynstan', 'saxon_boy', 'gytha', 'thorvald', 'arnbjorn', 'wulfstan', 'beornoth', 'dane_warrior', 'dane_woman', 'saxon_warrior', 'saxon_monk', 'saxon_villager', 'dane_settler', 'thrall', 'boar', 'wolf'];

  // Mood shapes: brow inner/outer offsets, eye lids, mouth
  var MOOD = {
    neutral: { bi: 0, bo: 0, ti: 1, to: 1, lb: 1, mouth: 'neutral' },
    angry: { bi: 5.5, bo: -3, ti: 0.45, to: 0.95, lb: 0.9, mouth: 'angry', flush: 0.16 },
    smile: { bi: -1.5, bo: -1, ti: 1, to: 1, lb: 0.35, mouth: 'smile', blush: 0.12 },
    sad: { bi: -4.5, bo: 3, ti: 1, to: 0.55, lb: 0.95, mouth: 'sad', tear: true },
    hurt: { bi: -3.5, bo: 3.5, ti: 0.55, to: 0.6, lb: 0.6, mouth: 'hurt', wound: true, asym: true },
    shock: { bi: -6.5, bo: -6, ti: 1.45, to: 1.45, lb: 1.25, mouth: 'shock', pale: 0.12, smallPupil: true }
  };

  function geom(c) {
    var g = { cx: 100, eyeY: 108, crown: 60, chin: 160, fw: 33, jw: 27, eyeIn: 6, eyeOut: 19, eyeH: 3.8, iris: 3.4, mouthY: 141, mouthW: 9, noseLen: 20, neckW: 15 };
    if (c.age === 'child') { g.crown = 66; g.chin = 152; g.fw = 34; g.jw = 27; g.eyeY = 112; g.eyeOut = 20; g.eyeH = 4.8; g.iris = 4; g.mouthY = 139; g.mouthW = 7; g.noseLen = 14; g.neckW = 12; }
    if (c.age === 'small') { g.crown = 72; g.chin = 150; g.fw = 35; g.jw = 29; g.eyeY = 116; g.eyeOut = 20; g.eyeH = 5.2; g.iris = 4.3; g.mouthY = 139; g.mouthW = 6; g.noseLen = 11; g.neckW = 11; }
    if (c.age === 'teen') { g.fw = 31; g.jw = 23; g.chin = 158; g.eyeH = 4; }
    if (c.female) { g.fw = 31; g.jw = 21; g.chin = c.age === 'small' ? 150 : 156; g.eyeH = Math.max(g.eyeH, 4.2); g.mouthW = Math.min(g.mouthW, 8); }
    if (c.broad) { g.fw *= Math.min(1.1, c.broad); g.jw *= c.broad; g.neckW *= c.broad; }
    if (c.gaunt) { g.jw -= 3; }
    return g;
  }

  function headPath(g) {
    var x = g.cx, fw = g.fw, jw = g.jw;
    return 'M' + P(x - fw, 104) + 'C' + P(x - fw, 74, x - fw * 0.62, g.crown, x, g.crown) + 'C' + P(x + fw * 0.62, g.crown, x + fw, 74, x + fw, 104) +
      'C' + P(x + fw, 128, x + jw + 2, 148, x, g.chin) + 'C' + P(x - jw - 2, 148, x - fw, 128, x - fw, 104) + 'Z';
  }

  function bodySVG(c, g, id, skin) {
    var s = '', b = c.broad || 1, cx = 100;
    var shY = c.age === 'small' ? 194 : (c.age === 'child' ? 186 : 176);
    var sw = (c.age === 'small' ? 62 : c.age === 'child' ? 70 : 84) * b;
    var body = 'M' + P(cx - sw - 30, 240) + 'C' + P(cx - sw - 24, shY + 18, cx - sw, shY, cx - sw * 0.55, shY - 6) + 'L' + P(cx - g.neckW, shY - 14) +
      'L' + P(cx + g.neckW, shY - 14) + 'L' + P(cx + sw * 0.55, shY - 6) + 'C' + P(cx + sw, shY, cx + sw + 24, shY + 18, cx + sw + 30, 240) + 'Z';
    var col = c.clothCol || '#5a4a3a';
    if (c.cloth === 'mail') col = '#6e7276';
    if (c.cloth === 'habit') col = c.clothCol;
    s += '<path d="' + body + '" fill="url(#' + id + 'cl)" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<linearGradient id="' + id + 'cl" x1="0" y1="0" x2="1" y2="0.3"><stop offset="0" stop-color="' + shade(col, 0.12) + '"/><stop offset="0.55" stop-color="' + col + '"/><stop offset="1" stop-color="' + shade(col, -0.45) + '"/></linearGradient>';
    if (c.cloth === 'mail') {
      s += '<pattern id="' + id + 'ml" width="6" height="5" patternUnits="userSpaceOnUse"><path d="M0 2.5 Q1.5 0 3 2.5 Q4.5 5 6 2.5" fill="none" stroke="#3a3e42" stroke-width="1"/><path d="M-3 5 Q-1.5 2.5 0 5 M3 0 Q4.5 -2.5 6 0" fill="none" stroke="#9aa0a4" stroke-width="0.5" opacity="0.6"/></pattern>';
      s += '<path d="' + body + '" fill="url(#' + id + 'ml)" opacity="0.85"/>';
      s += '<path d="M' + P(cx - 40 * b, 240) + 'L' + P(cx - 52 * b, shY + 6) + '" stroke="#3a2a1c" stroke-width="7"/>';
    }
    if (c.cloth === 'jerkin') {
      s += '<path d="M' + P(cx, shY - 12) + 'L' + P(cx, 240) + '" stroke="' + shade(col, -0.4) + '" stroke-width="2.5"/>';
      for (var i = 0; i < 5; i++) s += '<path d="M' + P(cx - 5, shY + i * 11) + 'L' + P(cx + 5, shY + 6 + i * 11) + 'M' + P(cx + 5, shY + i * 11) + 'L' + P(cx - 5, shY + 6 + i * 11) + '" stroke="#c8b088" stroke-width="1.2"/>';
      s += '<path d="M' + P(cx - sw * 0.9, shY + 20) + 'Q' + P(cx - sw * 0.6, shY + 4, cx - sw * 0.3, shY + 2) + '" stroke="' + shade(col, 0.25) + '" stroke-width="2" fill="none"/>';
    }
    if (c.cloth === 'padded') {
      for (i = 0; i < 6; i++) s += '<path d="M' + P(cx - sw + i * sw * 0.36, shY + 4) + 'L' + P(cx - sw - 6 + i * sw * 0.36, 240) + '" stroke="' + shade(col, -0.3) + '" stroke-width="1.5"/>';
    }
    if (c.cloth === 'robe' || c.cloth === 'tunic' || c.cloth === 'dress') {
      var tr = c.trim || shade(col, 0.3);
      s += '<path d="M' + P(cx - g.neckW - 6, shY - 12) + 'Q' + P(cx, shY + 14, cx + g.neckW + 6, shY - 12) + '" stroke="' + tr + '" stroke-width="5" fill="none"/>';
      s += '<path d="M' + P(cx - g.neckW - 6, shY - 12) + 'Q' + P(cx, shY + 14, cx + g.neckW + 6, shY - 12) + '" stroke="' + shade(tr, -0.35) + '" stroke-width="1" stroke-dasharray="2 2" fill="none"/>';
      if (c.cloth === 'robe') {
        s += '<path d="M' + P(cx - 6, shY) + 'L' + P(cx - 10, 240) + 'M' + P(cx + 6, shY) + 'L' + P(cx + 10, 240) + '" stroke="' + tr + '" stroke-width="4"/>';
        s += '<path d="M' + P(cx - 50, 220) + 'Q' + P(cx - 40, 200, cx - 30, 240) + 'M' + P(cx + 50, 220) + 'Q' + P(cx + 40, 200, cx + 30, 240) + '" stroke="' + shade(col, -0.35) + '" stroke-width="2" fill="none"/>';
      }
    }
    if (c.hoodCol) {
      s += '<path d="M' + P(cx - sw * 0.7, shY + 4) + 'Q' + P(cx - 30, shY - 22, cx, shY - 18) + 'Q' + P(cx + 30, shY - 22, cx + sw * 0.7, shY + 4) + 'Q' + P(cx, shY + 30, cx - sw * 0.7, shY + 4) + 'Z" fill="' + c.hoodCol + '" stroke="' + OUT + '" stroke-width="1.6"/>';
      s += '<path d="M' + P(cx - sw * 0.45, shY + 6) + 'Q' + P(cx, shY + 22, cx + sw * 0.45, shY + 6) + '" stroke="' + shade(c.hoodCol, -0.4) + '" stroke-width="1.5" fill="none"/>';
      s += '<path d="M' + P(cx - sw * 0.6, shY) + 'Q' + P(cx - 20, shY - 16, cx, shY - 14) + '" stroke="' + shade(c.hoodCol, 0.25) + '" stroke-width="1.4" fill="none" opacity="0.7"/>';
    }
    if (c.cloth === 'habit') {
      // the cowl lying around the shoulders
      s += '<path d="M' + P(cx - sw * 0.75, shY + 2) + 'Q' + P(cx, shY + 36, cx + sw * 0.75, shY + 2) + 'Q' + P(cx + 30, shY - 18, cx, shY - 16) + 'Q' + P(cx - 30, shY - 18, cx - sw * 0.75, shY + 2) + 'Z" fill="' + shade(col, -0.15) + '" stroke="' + OUT + '" stroke-width="1.6"/>';
      s += '<path d="M' + P(cx - sw * 0.5, shY + 8) + 'Q' + P(cx, shY + 30, cx + sw * 0.5, shY + 8) + '" stroke="' + shade(col, -0.45) + '" stroke-width="1.5" fill="none"/>';
      s += '<path d="M' + P(cx - 6, shY + 26) + 'L' + P(cx - 7, 240) + 'M' + P(cx + 6, shY + 26) + 'L' + P(cx + 7, 240) + '" stroke="#c8b088" stroke-width="1.6"/>';
    }
    if (c.cloth === 'rags') {
      s += '<path d="M' + P(cx - sw * 0.75, shY + 26) + 'l' + P(22, -3) + 'l' + P(3, 20) + 'l' + P(-21, 4) + 'Z" fill="' + shade(col, -0.18) + '" stroke="' + shade(col, -0.5) + '" stroke-width="1.2"/>';
      s += '<path d="M' + P(cx - sw * 0.75 + 2, shY + 28) + 'l' + P(18, -2.5) + 'M' + P(cx - sw * 0.75 + 3, shY + 45) + 'l' + P(18, -3) + '" stroke="#c8b898" stroke-width="0.9" stroke-dasharray="2 2"/>';
      s += '<path d="M' + P(cx + sw * 0.35, shY + 22) + 'q' + P(6, 12, 2, 26) + 'M' + P(cx + sw * 0.45, shY + 20) + 'q' + P(4, 10, 8, 18) + 'M' + P(cx - sw * 0.2, shY + 40) + 'q' + P(-4, 12, 0, 22) + '" stroke="' + shade(col, -0.4) + '" stroke-width="1.3" fill="none"/>';
      s += '<path d="M' + P(cx + sw * 0.62, shY + 30) + 'l' + P(5, 8) + 'l' + P(-6, 4) + 'l' + P(4, 6) + '" stroke="' + shade(col, -0.55) + '" stroke-width="1.4" fill="' + shade(col, -0.45) + '"/>';
      s += '<path d="M' + P(cx - g.neckW - 4, shY - 12) + 'L' + P(cx - 4, shY + 16) + 'L' + P(cx + g.neckW + 4, shY - 12) + '" stroke="' + shade(col, -0.5) + '" stroke-width="2" fill="' + shade(skin, -0.25) + '"/>';
    }
    if (c.cloth === 'apron') {
      var ap = c.apronCol;
      s += '<path d="M' + P(cx - 46, 240) + 'L' + P(cx - 42, shY + 10) + 'Q' + P(cx, shY + 2, cx + 42, shY + 10) + 'L' + P(cx + 46, 240) + 'Z" fill="' + ap + '" stroke="' + OUT + '" stroke-width="1.6"/>';
      s += '<path d="M' + P(cx - 42, shY + 10) + 'L' + P(cx - 52, shY - 6) + 'M' + P(cx + 42, shY + 10) + 'L' + P(cx + 52, shY - 6) + '" stroke="' + ap + '" stroke-width="5"/>';
      // oval tortoise brooches with a string of beads
      s += '<ellipse cx="' + (cx - 36) + '" cy="' + (shY + 14) + '" rx="9" ry="12" fill="#c9a24a" stroke="' + OUT + '" stroke-width="1.4"/><ellipse cx="' + (cx + 36) + '" cy="' + (shY + 14) + '" rx="9" ry="12" fill="#c9a24a" stroke="' + OUT + '" stroke-width="1.4"/>';
      s += '<path d="M' + P(cx - 36, shY + 16) + 'Q' + P(cx - 30, shY + 14, cx - 32, shY + 15) + '" stroke="#8a6a2a" fill="none"/>';
      for (i = 0; i < 11; i++) { var u = i / 10; s += '<circle cx="' + f1(lerp(cx - 30, cx + 30, u)) + '" cy="' + f1(shY + 20 + Math.sin(u * Math.PI) * 14) + '" r="2.4" fill="' + ['#2a6a8a', '#c9a24a', '#8a2a1a', '#e8dcc0'][i % 4] + '" stroke="' + OUT + '" stroke-width="0.6"/>'; }
    }
    // cloak with brooch over one shoulder
    if (c.cloak) {
      var ck = c.cloak;
      s += '<path d="M' + P(cx - sw - 30, 240) + 'C' + P(cx - sw - 24, shY + 18, cx - sw, shY - 2, cx - sw * 0.45, shY - 8) + 'L' + P(cx - g.neckW - 2, shY - 12) + 'Q' + P(cx - 20, shY + 20, cx - 44, 240) + 'Z" fill="' + ck + '" stroke="' + OUT + '" stroke-width="1.8"/>';
      s += '<path d="M' + P(cx + sw + 30, 240) + 'C' + P(cx + sw + 24, shY + 18, cx + sw, shY - 2, cx + sw * 0.45, shY - 8) + 'L' + P(cx + g.neckW + 6, shY - 10) + 'Q' + P(cx + 34, shY + 10, cx + 52, 240) + 'Z" fill="' + shade(ck, -0.25) + '" stroke="' + OUT + '" stroke-width="1.8"/>';
      s += '<path d="M' + P(cx - sw - 10, 236) + 'Q' + P(cx - sw + 6, shY + 30, cx - sw * 0.6, shY + 4) + '" stroke="' + shade(ck, 0.2) + '" stroke-width="2" fill="none" opacity="0.6"/>';
      if (c.brooch) s += '<circle cx="' + (cx + sw * 0.45 + 4) + '" cy="' + (shY + 2) + '" r="8" fill="' + c.brooch + '" stroke="' + OUT + '" stroke-width="1.5"/><circle cx="' + (cx + sw * 0.45 + 4) + '" cy="' + (shY + 2) + '" r="3.5" fill="' + shade(c.brooch, -0.35) + '"/><path d="M' + P(cx + sw * 0.45 - 8, shY + 12) + 'L' + P(cx + sw * 0.45 + 18, shY - 8) + '" stroke="' + c.brooch + '" stroke-width="2"/>';
    } else if (c.brooch && c.cloth !== 'robe') {
      s += '<circle cx="' + (cx + 30) + '" cy="' + (shY + 6) + '" r="6" fill="' + c.brooch + '" stroke="' + OUT + '" stroke-width="1.3"/>';
    } else if (c.brooch) {
      s += '<circle cx="' + cx + '" cy="' + (shY + 4) + '" r="7" fill="' + c.brooch + '" stroke="' + OUT + '" stroke-width="1.3"/><circle cx="' + cx + '" cy="' + (shY + 4) + '" r="2.5" fill="#7a1c1c"/>';
    }
    // fur mantles: two shaggy pelts over the shoulders joined behind the neck, chest left open
    if (c.mantle) {
      var fc = c.mantle === 'bear' ? '#3e2a1c' : (c.mantle === 'wolf' ? '#8a8680' : '#6a5a48');
      var fs = c.mantle === 'bear' ? 1.25 : 1;
      var tuft = function (p0, p1, p2, p3, n, amp, flipN) {
        var o = '';
        for (var k = 1; k <= n; k++) {
          var t = k / n, mt = 1 - t;
          var px = mt * mt * mt * p0[0] + 3 * mt * mt * t * p1[0] + 3 * mt * t * t * p2[0] + t * t * t * p3[0];
          var py = mt * mt * mt * p0[1] + 3 * mt * mt * t * p1[1] + 3 * mt * t * t * p2[1] + t * t * t * p3[1];
          var dx = 3 * mt * mt * (p1[0] - p0[0]) + 6 * mt * t * (p2[0] - p1[0]) + 3 * t * t * (p3[0] - p2[0]);
          var dy = 3 * mt * mt * (p1[1] - p0[1]) + 6 * mt * t * (p2[1] - p1[1]) + 3 * t * t * (p3[1] - p2[1]);
          var dl = Math.sqrt(dx * dx + dy * dy) || 1, nx = dy / dl * flipN, ny = -dx / dl * flipN;
          var a = (k % 2 ? amp : -amp * 0.3) * (0.7 + 0.3 * Math.sin(k * 2.7));
          o += 'L' + P(px + nx * a, py + ny * a);
        }
        return o;
      };
      var topY = shY - 18 * fs;
      var m = 'M' + P(cx - sw - 34, 240) + tuft([cx - sw - 34, 240], [cx - sw - 30, shY + 10 * fs], [cx - sw * 0.9, shY - 14 * fs], [cx - g.neckW - 4, topY], 16, 4 * fs, 1);
      m += 'Q' + P(cx, topY - 6, cx + g.neckW + 4, topY);
      m += tuft([cx + g.neckW + 4, topY], [cx + sw * 0.9, shY - 14 * fs], [cx + sw + 30, shY + 10 * fs], [cx + sw + 34, 240], 16, 4 * fs, 1);
      m += 'L' + P(cx + sw * 0.5, 240) + tuft([cx + sw * 0.5, 240], [cx + sw * 0.4, shY + 30], [cx + g.neckW + 14, shY + 10], [cx + g.neckW + 6, shY - 4], 9, 3, 1);
      m += 'Q' + P(cx, shY + 2, cx - g.neckW - 6, shY - 4) + tuft([cx - g.neckW - 6, shY - 4], [cx - g.neckW - 14, shY + 10], [cx - sw * 0.4, shY + 30], [cx - sw * 0.5, 240], 9, 3, 1) + 'Z';
      s += '<radialGradient id="' + id + 'mt" cx="0.32" cy="0.2" r="0.9"><stop offset="0" stop-color="' + shade(fc, 0.22) + '"/><stop offset="0.55" stop-color="' + fc + '"/><stop offset="1" stop-color="' + shade(fc, -0.5) + '"/></radialGradient>';
      s += '<path d="' + m + '" fill="url(#' + id + 'mt)" stroke="' + OUT + '" stroke-width="1.8" stroke-linejoin="round"/>';
      for (i = 0; i < 30; i++) {
        var side = i < 15 ? -1 : 1, k2 = i % 15, ang = (k2 / 14) * 1.2 + 0.2;
        var fx = cx + side * (g.neckW + 16 + Math.sin(ang) * sw * 0.85), fy = shY - 10 * fs + (1 - Math.cos(ang)) * 50 + (k2 % 3) * 5;
        s += '<path d="M' + P(fx, fy) + 'q' + P(side * 2, 5, side * (1 + (k2 % 2)), 10) + '" stroke="' + shade(fc, k2 % 2 ? 0.35 : -0.4) + '" stroke-width="1.3" fill="none" opacity="0.8"/>';
      }
      if (c.mantle === 'bear') s += '<path d="M' + P(cx - sw - 6, shY - 4) + 'q' + P(-4, -16, 8, -14) + 'q' + P(8, 4, 2, 12) + 'Z M' + P(cx + sw - 2, shY - 4) + 'q' + P(4, -16, -8, -14) + 'q' + P(-8, 4, -2, 12) + 'Z" fill="' + shade(fc, -0.2) + '" stroke="' + OUT + '" stroke-width="1.4"/>';
      if (c.mantle === 'wolf') s += '<path d="M' + P(cx - sw * 0.78, shY - 6) + 'l' + P(-7, -15) + 'l' + P(10, 7) + 'Z M' + P(cx - sw * 0.62, shY - 9) + 'l' + P(-2, -15) + 'l' + P(8, 11) + 'Z" fill="' + shade(fc, -0.15) + '" stroke="' + OUT + '" stroke-width="1.3"/><path d="M' + P(cx - sw * 0.72, shY + 2) + 'q' + P(4, -3, 8, 0) + '" stroke="#1a1410" stroke-width="1.6" fill="none"/><circle cx="' + f1(cx - sw * 0.68) + '" cy="' + f1(shY + 1) + '" r="1.4" fill="#e8c060"/>';
      // cloak pin at the throat
      s += '<circle cx="' + cx + '" cy="' + f1(shY - 2) + '" r="4.5" fill="#9aa0a6" stroke="' + OUT + '" stroke-width="1.2"/><circle cx="' + cx + '" cy="' + f1(shY - 2) + '" r="1.6" fill="#5a6066"/>';
    }
    if (c.armRings) for (i = 0; i < 3; i++) { var ay = 212 + i * 8; s += '<path d="M' + P(cx - sw - 6, ay + 4) + 'q' + P(12, -6, 24, 2) + 'M' + P(cx + sw + 6, ay + 4) + 'q' + P(-12, -6, -24, 2) + '" stroke="#5a3a10" stroke-width="5.5" fill="none" stroke-linecap="round"/><path d="M' + P(cx - sw - 6, ay + 4) + 'q' + P(12, -6, 24, 2) + 'M' + P(cx + sw + 6, ay + 4) + 'q' + P(-12, -6, -24, 2) + '" stroke="#f0c850" stroke-width="3.2" fill="none" stroke-linecap="round"/>'; }
    if (c.spear) s += '<path d="M' + P(170, 240) + 'L' + P(184, 20) + '" stroke="#4a3624" stroke-width="5"/><path d="M' + P(184, 4) + 'L' + P(190, 28) + 'L' + P(184, 36) + 'L' + P(178, 26) + 'Z" fill="#9aa0a6" stroke="' + OUT + '" stroke-width="1.2"/>';
    return { svg: s, shY: shY, sw: sw };
  }

  function hairBack(c, g) {
    var x = g.cx, fw = g.fw, col = c.hairCol, s = '';
    var d = 'stroke="' + OUT + '" stroke-width="1.8"';
    switch (c.hair) {
      case 'long': case 'longwild':
        var wild = c.hair === 'longwild';
        s += '<path d="M' + P(x - fw - 6, 100) + 'C' + P(x - fw - 10, 60, x - 20, g.crown - 10, x, g.crown - 8) + 'C' + P(x + 20, g.crown - 10, x + fw + 10, 60, x + fw + 6, 100) + 'L' + P(x + fw + (wild ? 16 : 10), 190) + (wild ? 'l-6 -8 l-4 10 l-6 -6' : '') + 'L' + P(x + fw - 6, 150) + 'L' + P(x - fw + 6, 150) + 'L' + P(x - fw - (wild ? 16 : 10), 190) + (wild ? 'l6 -6 l4 8 l5 -10' : '') + 'Z" fill="' + shade(col, -0.2) + '" ' + d + '/>';
        break;
      case 'tiedback':
        s += '<path d="M' + P(x - fw - 3, 104) + 'C' + P(x - fw - 6, 66, x - 20, g.crown - 6, x, g.crown - 5) + 'C' + P(x + 20, g.crown - 6, x + fw + 6, 66, x + fw + 3, 104) + 'L' + P(x + fw - 2, 130) + 'L' + P(x - fw + 2, 130) + 'Z" fill="' + shade(col, -0.25) + '" ' + d + '/>';
        s += '<path d="M' + P(x + 18, 150) + 'q' + P(16, 10, 10, 40) + 'q' + P(-4, -16, -16, -30) + 'Z" fill="' + shade(col, -0.15) + '" ' + d + '/>';
        break;
      case 'girlbraids': case 'warbraids':
        s += '<path d="M' + P(x - fw - 5, 104) + 'C' + P(x - fw - 8, 64, x - 20, g.crown - 8, x, g.crown - 7) + 'C' + P(x + 20, g.crown - 8, x + fw + 8, 64, x + fw + 5, 104) + 'L' + P(x + fw, 134) + 'L' + P(x - fw, 134) + 'Z" fill="' + shade(col, -0.25) + '" ' + d + '/>';
        break;
      case 'bun':
        s += '<circle cx="' + x + '" cy="' + (g.crown + 2) + '" r="16" fill="' + shade(col, -0.15) + '" ' + d + '/>';
        s += '<path d="M' + P(x - fw - 4, 104) + 'C' + P(x - fw - 6, 66, x - 20, g.crown - 6, x, g.crown - 5) + 'C' + P(x + 20, g.crown - 6, x + fw + 6, 66, x + fw + 4, 104) + 'L' + P(x + fw, 122) + 'L' + P(x - fw, 122) + 'Z" fill="' + shade(col, -0.25) + '" ' + d + '/>';
        break;
      case 'hooddown':
        s += '<path d="M' + P(x - 46, 186) + 'C' + P(x - 50, 150, x - fw - 6, 126, x, 124) + 'C' + P(x + fw + 6, 126, x + 50, 150, x + 46, 186) + 'Z" fill="' + shade(c.hoodCol, -0.3) + '" ' + d + '/>';
        break;
      case 'scarf':
        s += '<path d="M' + P(x - fw - 9, 150) + 'C' + P(x - fw - 14, 70, x - 22, g.crown - 14, x, g.crown - 12) + 'C' + P(x + 22, g.crown - 14, x + fw + 14, 70, x + fw + 9, 150) + 'L' + P(x + fw + 16, 196) + 'L' + P(x - fw - 16, 196) + 'Z" fill="' + shade(c.scarfCol, -0.25) + '" ' + d + '/>';
        break;
    }
    return s;
  }

  function hairFront(c, g, id) {
    var x = g.cx, fw = g.fw, col = c.hairCol, s = '', i;
    var d = 'stroke="' + OUT + '" stroke-width="1.8"';
    var hi = shade(col, 0.25), lo = shade(col, -0.3);
    var capTop = 'M' + P(x - fw - 2, 100) + 'C' + P(x - fw - 4, 66, x - 22, g.crown - 6, x, g.crown - 5) + 'C' + P(x + 22, g.crown - 6, x + fw + 4, 66, x + fw + 2, 100);
    switch (c.hair) {
      case 'short': case 'messy':
        s += '<path d="' + capTop + 'L' + P(x + fw - 4, 86) + 'L' + P(x + 20, 84) + 'L' + P(x + 14, 92) + 'L' + P(x + 6, 82) + 'L' + P(x - 2, 90) + 'L' + P(x - 8, 82) + 'L' + P(x - 16, 91) + 'L' + P(x - 22, 83) + 'L' + P(x - fw + 4, 88) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        if (c.hair === 'messy') s += '<path d="M' + P(x - 12, g.crown - 3) + 'l' + P(-6, -8) + 'M' + P(x + 4, g.crown - 4) + 'l' + P(3, -9) + 'M' + P(x + 16, g.crown) + 'l' + P(8, -6) + '" stroke="' + col + '" stroke-width="3" stroke-linecap="round"/>';
        break;
      case 'sidebraids':
        s += '<path d="' + capTop + 'Q' + P(x + 20, 76, x, 76) + 'Q' + P(x - 20, 76, x - fw - 2, 100) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        for (var sd = -1; sd <= 1; sd += 2) {
          var bx = x + sd * (fw + 1);
          s += '<path d="M' + P(bx, 98) + 'L' + P(bx + sd * 3, 168) + '" stroke="' + OUT + '" stroke-width="9" stroke-linecap="round"/><path d="M' + P(bx, 98) + 'L' + P(bx + sd * 3, 168) + '" stroke="' + col + '" stroke-width="6.5" stroke-linecap="round"/>';
          for (i = 0; i < 7; i++) s += '<path d="M' + P(bx - 3 + sd * i * 0.4, 104 + i * 9) + 'l' + P(6, 5) + '" stroke="' + lo + '" stroke-width="1.2"/>';
          s += '<rect x="' + f1(bx + sd * 3 - 4) + '" y="166" width="8" height="4" fill="#c9a24a" stroke="' + OUT + '" stroke-width="0.8"/>';
        }
        break;
      case 'tiedback':
        s += '<path d="' + capTop + 'Q' + P(x + 24, 78, x + 4, 74) + 'Q' + P(x - 22, 76, x - fw - 2, 100) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        for (i = -3; i <= 3; i++) s += '<path d="M' + P(x + i * 8, g.crown + 2) + 'Q' + P(x + i * 10, 70, x + i * 12 + 2, 84) + '" stroke="' + lo + '" stroke-width="1.1" fill="none"/>';
        s += '<path d="M' + P(x - fw + 1, 96) + 'q' + P(-3, 14, 2, 24) + '" stroke="' + col + '" stroke-width="2.2" fill="none"/>';
        break;
      case 'long': case 'longwild':
        s += '<path d="' + capTop + 'Q' + P(x + 18, 74, x + 2, 76) + 'Q' + P(x - 20, 74, x - fw - 2, 100) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        s += '<path d="M' + P(x - fw - 2, 98) + 'Q' + P(x - fw - 6, 130, x - fw - 4, 160) + 'L' + P(x - fw + 4, 130) + 'Z M' + P(x + fw + 2, 98) + 'Q' + P(x + fw + 6, 130, x + fw + 4, 160) + 'L' + P(x + fw - 4, 130) + 'Z" fill="' + col + '" ' + d + '/>';
        for (i = -3; i <= 3; i++) s += '<path d="M' + P(x + i * 7, g.crown + 2) + 'Q' + P(x + i * 9, 72, x + i * 11, 80) + '" stroke="' + (i % 2 ? hi : lo) + '" stroke-width="1.1" fill="none"/>';
        break;
      case 'neat':
        s += '<path d="' + capTop + 'Q' + P(x + 10, 72, x - 6, 80) + 'Q' + P(x - 24, 82, x - fw - 2, 100) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        for (i = 0; i < 6; i++) s += '<path d="M' + P(x - 20 + i * 8, g.crown + 1) + 'Q' + P(x - 10 + i * 8, 70, x - 22 + i * 9, 84) + '" stroke="' + hi + '" stroke-width="0.9" fill="none" opacity="0.8"/>';
        s += '<path d="M' + P(x - fw - 1, 96) + 'L' + P(x - fw + 1, 112) + 'M' + P(x + fw + 1, 96) + 'L' + P(x + fw - 1, 112) + '" stroke="' + shade(col, 0.35) + '" stroke-width="3"/>';
        break;
      case 'girlbraids': case 'warbraids':
        s += '<path d="' + capTop + 'Q' + P(x + 16, 76, x, 72) + 'Q' + P(x - 16, 76, x - fw - 2, 100) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        s += '<path d="M' + P(x, g.crown - 4) + 'L' + P(x, 74) + '" stroke="' + lo + '" stroke-width="1.4"/>';
        var len = c.hair === 'warbraids' ? 222 : 196;
        for (sd = -1; sd <= 1; sd += 2) {
          bx = x + sd * (fw + 3);
          s += '<path d="M' + P(bx, 104) + 'Q' + P(bx + sd * 8, 160, bx + sd * 2, len) + '" stroke="' + OUT + '" stroke-width="13" fill="none" stroke-linecap="round"/><path d="M' + P(bx, 104) + 'Q' + P(bx + sd * 8, 160, bx + sd * 2, len) + '" stroke="' + col + '" stroke-width="10" fill="none" stroke-linecap="round"/>';
          for (i = 0; i < 11; i++) { var t = i / 11, yy = lerp(108, len - 6, t), xx = bx + sd * 8 * 2 * t * (1 - t) * 1.6 + sd * 2 * t * t; s += '<path d="M' + P(xx - 4, yy) + 'q' + P(4, 5, 8, 0) + '" stroke="' + lo + '" stroke-width="1.3" fill="none"/>'; }
          s += '<circle cx="' + f1(bx + sd * 2) + '" cy="' + (len + 2) + '" r="4" fill="' + (c.hair === 'warbraids' ? '#c9a24a' : '#7a9ab8') + '" stroke="' + OUT + '" stroke-width="1"/>';
        }
        break;
      case 'shavedsides':
        // stubbled sides and a braided crest
        s += '<path d="M' + P(x - 10, 84) + 'L' + P(x - 13, g.crown + 1) + 'Q' + P(x, g.crown - 9, x + 13, g.crown + 1) + 'L' + P(x + 10, 84) + 'Q' + P(x, 80, x - 10, 84) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        for (i = 0; i < 4; i++) s += '<path d="M' + P(x - 8, g.crown + 4 + i * 5.5) + 'q' + P(8, 4, 16, 0) + '" stroke="' + lo + '" stroke-width="1.2" fill="none"/>';
        s += '<path d="M' + P(x - 9, g.crown + 2) + 'L' + P(x - 8, 82) + 'M' + P(x + 9, g.crown + 2) + 'L' + P(x + 8, 82) + '" stroke="' + hi + '" stroke-width="0.9" opacity="0.7"/>';
        break;
      case 'tonsure':
        s += '<path d="M' + P(x - fw - 2, 104) + 'C' + P(x - fw - 4, 84, x - fw + 2, 72, x - fw + 8, 70) + 'Q' + P(x, 80, x + fw - 8, 70) + 'C' + P(x + fw - 2, 72, x + fw + 4, 84, x + fw + 2, 104) + 'L' + P(x + fw - 3, 92) + 'Q' + P(x, 86, x - fw + 3, 92) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        for (i = -4; i <= 4; i++) s += '<path d="M' + P(x + i * 6, 80) + 'l' + P(i * 0.5, 8) + '" stroke="' + lo + '" stroke-width="1"/>';
        break;
      case 'cropped':
        s += '<path d="' + capTop + 'Q' + P(x, 78, x - fw - 2, 100) + 'Z" fill="' + col + '" opacity="0.75" ' + d + '/>';
        break;
      case 'bun':
        s += '<path d="' + capTop + 'Q' + P(x + 14, 72, x, 70) + 'Q' + P(x - 14, 72, x - fw - 2, 100) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        s += '<path d="M' + P(x - 14, g.crown + 2) + 'Q' + P(x, g.crown - 2, x + 14, g.crown + 2) + '" stroke="#8a2a1a" stroke-width="4" fill="none"/>';
        break;
      case 'hooddown':
        s += '<path d="' + capTop + 'Q' + P(x + 10, 76, x - 4, 78) + 'Q' + P(x - 22, 80, x - fw - 2, 100) + 'Z" fill="url(#' + id + 'hr)" ' + d + '/>';
        break;
    }
    if (c.hair === 'cap') {
      s += '<path d="M' + P(x - fw - 3, 92) + 'C' + P(x - fw - 4, 60, x - 20, g.crown - 10, x, g.crown - 9) + 'C' + P(x + 20, g.crown - 10, x + fw + 4, 60, x + fw + 3, 92) + 'Q' + P(x, 84, x - fw - 3, 92) + 'Z" fill="' + c.capCol + '" ' + d + '/>';
      s += '<path d="M' + P(x - fw - 3, 92) + 'Q' + P(x, 84, x + fw + 3, 92) + 'L' + P(x + fw + 3, 84) + 'Q' + P(x, 76, x - fw - 3, 84) + 'Z" fill="' + shade(c.capCol, 0.15) + '" ' + d + '/>';
      for (i = 0; i < 8; i++) s += '<path d="M' + P(x - 24 + i * 7, g.crown) + 'L' + P(x - 26 + i * 7.4, 82) + '" stroke="' + shade(c.capCol, -0.3) + '" stroke-width="1"/>';
      s += '<path d="M' + P(x - fw - 1, 94) + 'l' + P(-2, 10) + 'M' + P(x + fw + 1, 94) + 'l' + P(2, 10) + '" stroke="' + col + '" stroke-width="3"/>';
    }
    if (c.hair === 'scarf') {
      s += '<path d="M' + P(x - fw - 7, 120) + 'C' + P(x - fw - 10, 64, x - 22, g.crown - 12, x, g.crown - 11) + 'C' + P(x + 22, g.crown - 12, x + fw + 10, 64, x + fw + 7, 120) + 'L' + P(x + fw + 1, 118) + 'C' + P(x + fw, 86, x + 20, 76, x, 76) + 'C' + P(x - 20, 76, x - fw, 86, x - fw - 1, 118) + 'Z" fill="' + c.scarfCol + '" ' + d + '/>';
      s += '<path d="M' + P(x - fw + 2, 84) + 'Q' + P(x, 70, x + fw - 2, 84) + '" stroke="' + shade(c.scarfCol, -0.3) + '" stroke-width="1.3" fill="none"/>';
      s += '<path d="M' + P(x - 6, 77) + 'q' + P(6, -3, 12, 0) + '" stroke="' + col + '" stroke-width="3" fill="none"/>';
    }
    return s;
  }

  function helmetSVG(c, g, id) {
    var x = g.cx, fw = g.fw, s = '', d = 'stroke="' + OUT + '" stroke-width="2"';
    if (c.helm === 'spangen' || c.helm === 'conical') {
      var tip = c.helm === 'conical' ? g.crown - 22 : g.crown - 14;
      s += '<path d="M' + P(x - fw - 4, 100) + 'C' + P(x - fw - 4, 74, x - 18, tip + 4, x, tip) + 'C' + P(x + 18, tip + 4, x + fw + 4, 74, x + fw + 4, 100) + 'Q' + P(x, 90, x - fw - 4, 100) + 'Z" fill="url(#' + id + 'hm)" ' + d + '/>';
      s += '<linearGradient id="' + id + 'hm" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#9aa2aa"/><stop offset="0.45" stop-color="#6a7078"/><stop offset="1" stop-color="#2e3236"/></linearGradient>';
      s += '<path d="M' + P(x - fw - 4, 100) + 'Q' + P(x, 90, x + fw + 4, 100) + '" stroke="#b08a3a" stroke-width="5" fill="none"/>';
      if (c.helm === 'spangen') { s += '<path d="M' + P(x, tip) + 'L' + P(x, 94) + 'M' + P(x - fw * 0.7, 76) + 'Q' + P(x, tip + 10, x + fw * 0.7, 76) + '" stroke="#b08a3a" stroke-width="3.5" fill="none"/>'; for (var i = 0; i < 6; i++) s += '<circle cx="' + f1(x - fw + 4 + i * (fw * 2 - 8) / 5) + '" cy="' + f1(96 - Math.sin(i / 5 * Math.PI) * 5) + '" r="1.4" fill="#e0c070"/>'; }
      s += '<path d="M' + P(x - 4, 94) + 'L' + P(x + 4, 94) + 'L' + P(x + 3, 126) + 'L' + P(x - 3, 126) + 'Z" fill="#6a7078" stroke="' + OUT + '" stroke-width="1.5"/>';
      s += '<path d="M' + P(x - fw + 4, 84) + 'Q' + P(x - 10, 70, x - 4, tip + 8) + '" stroke="#d8dee4" stroke-width="2" fill="none" opacity="0.55"/>';
    } else if (c.helm === 'leather') {
      s += '<path d="M' + P(x - fw - 3, 96) + 'C' + P(x - fw - 4, 68, x - 18, g.crown - 8, x, g.crown - 8) + 'C' + P(x + 18, g.crown - 8, x + fw + 4, 68, x + fw + 3, 96) + 'Q' + P(x, 88, x - fw - 3, 96) + 'Z" fill="#6a4a2a" ' + d + '/>';
      s += '<path d="M' + P(x, g.crown - 8) + 'L' + P(x, 90) + 'M' + P(x - fw, 80) + 'Q' + P(x, 66, x + fw, 80) + '" stroke="#3a2614" stroke-width="2.5" fill="none"/>';
    }
    return s;
  }

  function beardSVG(c, g, id, mood) {
    if (!c.beard || !c.beardCol) return '';
    var x = g.cx, s = '', col = c.beardCol, lo = shade(col, -0.35), hi = shade(col, 0.3), i;
    var d = 'stroke="' + OUT + '" stroke-width="1.6"';
    var fw = g.fw, top = 118, my = g.mouthY;
    var open = mood.mouth === 'shock' || mood.mouth === 'angry' || mood.mouth === 'hurt';
    function jawBeard(len, width, extra) {
      var w = width || 1;
      return 'M' + P(x - fw + 1, 104) + 'C' + P(x - fw - 1 * w, 130, x - 26 * w, g.chin + len * 0.6, x, g.chin + len) + 'C' + P(x + 26 * w, g.chin + len * 0.6, x + fw + 1 * w, 130, x + fw - 1, 104) + 'L' + P(x + fw - 6, 116) + 'Q' + P(x + 18, my - 6, x + 9, my - 6) + 'Q' + P(x, my - 9, x - 9, my - 6) + 'Q' + P(x - 18, my - 6, x - fw + 6, 116) + 'Z' + (extra || '');
    }
    var moust = 'M' + P(x - 15, my + 2) + 'Q' + P(x - 12, my - 9, x, my - 7) + 'Q' + P(x + 12, my - 9, x + 15, my + 2) + 'Q' + P(x + 8, my - 3, x, my - 3.5) + 'Q' + P(x - 8, my - 3, x - 15, my + 2) + 'Z';
    switch (c.beard) {
      case 'stubble':
        s += '<path d="' + jawBeard(2, 1) + '" fill="' + col + '" opacity="0.3"/>';
        return s;
      case 'sparse':
        s += '<path d="M' + P(x - 6, g.chin - 6) + 'Q' + P(x, g.chin + 10, x + 6, g.chin - 6) + 'Z" fill="' + col + '" ' + d + '/>';
        s += '<path d="M' + P(x - 13, my + 1) + 'Q' + P(x - 8, my - 6, x, my - 5) + 'Q' + P(x + 8, my - 6, x + 13, my + 1) + 'Q' + P(x, my - 2, x - 13, my + 1) + 'Z" fill="' + col + '" ' + d + '/>';
        return s;
      case 'short': s += '<path d="' + jawBeard(8, 1) + '" fill="url(#' + id + 'bd)" ' + d + '/>'; break;
      case 'neat': s += '<path d="' + jawBeard(10, 0.9) + '" fill="url(#' + id + 'bd)" ' + d + '/>'; break;
      case 'full': case 'thick': s += '<path d="' + jawBeard(c.beard === 'thick' ? 24 : 20, 1.1) + '" fill="url(#' + id + 'bd)" ' + d + '/>'; break;
      case 'big': s += '<path d="' + jawBeard(36, 1.3) + '" fill="url(#' + id + 'bd)" ' + d + '/>'; break;
      case 'scruffy': s += '<path d="' + jawBeard(14, 1.05) + 'M' + P(x - 20, g.chin + 4) + 'l' + P(-3, 8) + 'l' + P(6, -3) + 'Z" fill="url(#' + id + 'bd)" ' + d + '/>'; break;
      case 'longgrey': case 'longwhite':
        s += '<path d="' + jawBeard(62, 1.05) + '" fill="url(#' + id + 'bd)" ' + d + '/>'; break;
      case 'twobraids':
        s += '<path d="' + jawBeard(18, 1.1) + '" fill="url(#' + id + 'bd)" ' + d + '/>';
        for (var sd = -1; sd <= 1; sd += 2) {
          s += '<path d="M' + P(x + sd * 9, g.chin + 10) + 'L' + P(x + sd * 11, g.chin + 54) + '" stroke="' + OUT + '" stroke-width="10" stroke-linecap="round"/><path d="M' + P(x + sd * 9, g.chin + 10) + 'L' + P(x + sd * 11, g.chin + 54) + '" stroke="' + col + '" stroke-width="7.5" stroke-linecap="round"/>';
          for (i = 0; i < 5; i++) s += '<path d="M' + P(x + sd * 9 - 3.5, g.chin + 14 + i * 8) + 'q' + P(3.5, 4, 7, 0) + '" stroke="' + lo + '" stroke-width="1.2" fill="none"/>';
          s += '<rect x="' + f1(x + sd * 11 - 4.5) + '" y="' + f1(g.chin + 50) + '" width="9" height="5" rx="1" fill="#9aa0a6" stroke="' + OUT + '" stroke-width="0.8"/>';
        }
        break;
      case 'braided':
        s += '<path d="' + jawBeard(14, 1) + '" fill="url(#' + id + 'bd)" ' + d + '/>';
        s += '<path d="M' + P(x, g.chin + 8) + 'L' + P(x, g.chin + 46) + '" stroke="' + OUT + '" stroke-width="10" stroke-linecap="round"/><path d="M' + P(x, g.chin + 8) + 'L' + P(x, g.chin + 46) + '" stroke="' + col + '" stroke-width="7.5" stroke-linecap="round"/>';
        for (i = 0; i < 4; i++) s += '<path d="M' + P(x - 3.5, g.chin + 12 + i * 8) + 'q' + P(3.5, 4, 7, 0) + '" stroke="' + lo + '" stroke-width="1.2" fill="none"/>';
        s += '<circle cx="' + x + '" cy="' + (g.chin + 47) + '" r="3.5" fill="#c9a24a" stroke="' + OUT + '"/>';
        break;
      default: return '';
    }
    // texture strands
    for (i = 0; i < 12; i++) {
      var sx = x - 24 + i * 4.4, sy = 128 + (i % 3) * 6;
      s += '<path d="M' + P(sx, sy) + 'q' + P((i - 6) * 0.6, 10, (i - 6) * 0.9, 18) + '" stroke="' + (i % 2 ? lo : hi) + '" stroke-width="1" fill="none" opacity="0.7"/>';
    }
    s += '<path d="' + moust + '" fill="' + shade(col, 0.08) + '" ' + d + '/>';
    if (c.grey || c.beard === 'longgrey' || c.beard === 'twobraids') s += '<path d="M' + P(x - 16, 136) + 'q' + P(-3, 12, -1, 22) + 'M' + P(x + 14, 138) + 'q' + P(3, 12, 1, 20) + '" stroke="#e8e4dc" stroke-width="1.6" fill="none" opacity="0.7"/>';
    void open;
    return s;
  }

  function eyeSVG(c, g, id, mood, side) {
    var x = g.cx, y = g.eyeY, eh = g.eyeH, s = '';
    var xin = x + side * g.eyeIn, xout = x + side * g.eyeOut, dx = xout - xin;
    var ti = mood.ti, to = mood.to, lb = mood.lb;
    if (mood.asym && side > 0) { ti *= 0.35; to *= 0.35; lb *= 0.4; }
    if (c.tired) { to *= 0.85; ti *= 0.9; }
    if (c.scared && mood === MOOD.neutral) { ti = 1.25; to = 1.2; }
    var t1 = eh * 1.9 * ti, t2 = eh * 1.9 * to, b1 = eh * 1.2 * lb, b2 = eh * 1.2 * lb;
    var path = 'M' + P(xin, y) + 'C' + P(xin + dx * 0.3, y - t1, xout - dx * 0.3, y - t2, xout, y - 0.6) + 'C' + P(xout - dx * 0.3, y + b2, xin + dx * 0.3, y + b1, xin, y) + 'Z';
    var cid = id + 'e' + (side > 0 ? 'r' : 'l');
    s += '<clipPath id="' + cid + '"><path d="' + path + '"/></clipPath>';
    s += '<path d="' + path + '" fill="#f4efe6"/>';
    var ix = x + side * (g.eyeIn + g.eyeOut) / 2 + (c.lean ? side * -0.6 : 0), iy = y + 0.3;
    s += '<g clip-path="url(#' + cid + ')"><circle cx="' + f1(ix) + '" cy="' + f1(iy) + '" r="' + f1(g.iris) + '" fill="' + c.eyes + '"/><circle cx="' + f1(ix) + '" cy="' + f1(iy) + '" r="' + f1(g.iris) + '" fill="none" stroke="' + shade(c.eyes, -0.5) + '" stroke-width="0.8"/>' +
      '<circle cx="' + f1(ix) + '" cy="' + f1(iy) + '" r="' + f1(g.iris * (mood.smallPupil ? 0.3 : 0.48)) + '" fill="#0c0806"/>' +
      '<path d="' + path + '" fill="none" stroke="rgba(0,0,0,0.25)" stroke-width="3" transform="translate(0,-1.2)"/></g>';
    s += '<circle cx="' + f1(ix - 1.1) + '" cy="' + f1(iy - 1.3) + '" r="' + f1(Math.max(0.6, g.iris * 0.26)) + '" fill="#fff" opacity="' + (ti < 0.4 ? 0 : 0.9) + '"/>';
    s += '<path d="M' + P(xin, y) + 'C' + P(xin + dx * 0.3, y - t1, xout - dx * 0.3, y - t2, xout, y - 0.6) + '" fill="none" stroke="' + OUT + '" stroke-width="' + (c.female ? 2.2 : 1.8) + '" stroke-linecap="round"/>';
    if (c.female && c.age !== 'small') s += '<path d="M' + P(xout, y - 0.6) + 'l' + P(side * 2.5, -1.8) + '" stroke="' + OUT + '" stroke-width="1.4"/>';
    // lower lid crease (smile pushes it up)
    s += '<path d="M' + P(xin + dx * 0.15, y + b1 * 0.8 + 1.5) + 'Q' + P((xin + xout) / 2, y + (b1 + b2) / 2 + 2.6, xout - dx * 0.1, y + b2 * 0.6 + 1) + '" fill="none" stroke="rgba(80,40,30,0.35)" stroke-width="1"/>';
    return s;
  }

  function browSVG(c, g, mood, side) {
    var x = g.cx, y = g.eyeY - 10, col = shade(c.hairCol === '#e8e4dc' ? '#c8c4bc' : (c.beardCol || c.hairCol || '#4a3020'), -0.15);
    var bi = mood.bi, bo = mood.bo;
    if (c.wry && mood === MOOD.neutral && side > 0) { bi = -3; bo = -4; }
    if (c.scared && mood === MOOD.neutral) { bi = -4; bo = 1; }
    if (c.heavyBrow) { bi += 1; }
    if (mood.asym && side > 0) { bi -= 1.5; bo += 1; }
    var xi = x + side * 5.5, xm = x + side * 14, xo = x + side * 23;
    var w = c.heavyBrow ? 4.6 : (c.female || c.age === 'child' || c.age === 'small' ? 2.6 : 3.6);
    return '<path d="M' + P(xi, y + 1 + bi) + 'Q' + P(xm, y - 3 + (bi + bo) / 2, xo, y + 1 + bo) + '" fill="none" stroke="' + col + '" stroke-width="' + w + '" stroke-linecap="round"/>';
  }

  function mouthSVG(c, g, mood, skin) {
    var x = g.cx, y = g.mouthY, w = g.mouthW, s = '';
    var lip = shade(skin, -0.32), dark = '#3a1410';
    var m = mood.mouth;
    if (m === 'neutral' && c.grin) m = 'grin';
    if (m === 'neutral' && c.smirk) m = 'smirk';
    if (m === 'neutral' && c.wry) m = 'smirk';
    if (m === 'neutral' && c.scared) m = 'sad';
    switch (m) {
      case 'neutral':
        s += '<path d="M' + P(x - w, y) + 'Q' + P(x, y + 1.6, x + w, y) + '" stroke="' + dark + '" stroke-width="1.8" fill="none" stroke-linecap="round"/>';
        s += '<path d="M' + P(x - w * 0.6, y + 4) + 'Q' + P(x, y + 6, x + w * 0.6, y + 4) + '" stroke="' + lip + '" stroke-width="1.6" fill="none" opacity="0.7"/>';
        break;
      case 'smirk':
        s += '<path d="M' + P(x - w, y + 0.5) + 'Q' + P(x, y + 1.5, x + w + 1, y - 2.5) + '" stroke="' + dark + '" stroke-width="1.9" fill="none" stroke-linecap="round"/>';
        s += '<path d="M' + P(x + w + 1, y - 2.5) + 'l' + P(2, -1) + '" stroke="' + dark + '" stroke-width="1.2"/>';
        break;
      case 'grin':
        s += '<path d="M' + P(x - w - 1, y - 1) + 'Q' + P(x, y + 6, x + w + 2, y - 3) + 'Q' + P(x, y + 1.5, x - w - 1, y - 1) + 'Z" fill="' + dark + '"/><path d="M' + P(x - w + 1, y - 0.3) + 'Q' + P(x, y + 2.6, x + w, y - 1.8) + '" stroke="#f4efe6" stroke-width="1.8" fill="none"/>';
        break;
      case 'smile':
        s += '<path d="M' + P(x - w - 2, y - 2) + 'Q' + P(x, y + 9, x + w + 2, y - 2) + 'Q' + P(x, y + 2, x - w - 2, y - 2) + 'Z" fill="' + dark + '" stroke="' + dark + '" stroke-width="1"/>';
        s += '<path d="M' + P(x - w, y - 0.8) + 'Q' + P(x, y + 3.5, x + w, y - 0.8) + 'L' + P(x + w - 1, y + 1) + 'Q' + P(x, y + 4.5, x - w + 1, y + 1) + 'Z" fill="#f4efe6"/>';
        s += '<path d="M' + P(x - w - 6, y - 8) + 'Q' + P(x - w - 7, y - 2, x - w - 3, y + 2) + 'M' + P(x + w + 6, y - 8) + 'Q' + P(x + w + 7, y - 2, x + w + 3, y + 2) + '" stroke="rgba(90,40,30,0.35)" stroke-width="1.2" fill="none"/>';
        break;
      case 'sad':
        s += '<path d="M' + P(x - w, y + 2.5) + 'Q' + P(x, y - 2.5, x + w, y + 2.5) + '" stroke="' + dark + '" stroke-width="1.8" fill="none" stroke-linecap="round"/>';
        s += '<path d="M' + P(x - w * 0.5, y + 5.5) + 'Q' + P(x, y + 6.5, x + w * 0.5, y + 5.5) + '" stroke="' + lip + '" stroke-width="1.5" fill="none" opacity="0.7"/>';
        break;
      case 'angry':
        s += '<path d="M' + P(x - w - 1, y + 2) + 'Q' + P(x, y - 4, x + w + 1, y + 2) + 'Q' + P(x, y + 7, x - w - 1, y + 2) + 'Z" fill="' + dark + '" stroke="' + dark + '" stroke-width="1"/>';
        s += '<path d="M' + P(x - w + 1, y) + 'Q' + P(x, y - 2.6, x + w - 1, y) + 'L' + P(x + w - 2, y + 1.6) + 'Q' + P(x, y - 0.8, x - w + 2, y + 1.6) + 'Z" fill="#f0eadc"/>';
        s += '<path d="M' + P(x - w * 0.7, y + 4.6) + 'Q' + P(x, y + 2.6, x + w * 0.7, y + 4.6) + 'L' + P(x + w * 0.6, y + 3.2) + 'Q' + P(x, y + 1.6, x - w * 0.6, y + 3.2) + 'Z" fill="#e8e0d0"/>';
        break;
      case 'hurt':
        s += '<path d="M' + P(x - w - 1, y + 1) + 'L' + P(x + w + 2, y - 1.5) + 'L' + P(x + w, y + 3.5) + 'L' + P(x - w + 1, y + 4.5) + 'Z" fill="' + dark + '" stroke="' + dark + '" stroke-width="1.4" stroke-linejoin="round"/>';
        s += '<path d="M' + P(x - w + 0.5, y + 1.6) + 'L' + P(x + w + 0.5, y + 0.2) + 'L' + P(x + w, y + 2.8) + 'L' + P(x - w + 1, y + 3.8) + 'Z" fill="#f0eadc"/>';
        for (var i = -2; i <= 2; i++) s += '<path d="M' + P(x + i * 3.2, y + 0.9 - i * 0.3) + 'l0 2.8" stroke="#b8a890" stroke-width="0.6"/>';
        break;
      case 'shock':
        s += '<ellipse cx="' + x + '" cy="' + (y + 2) + '" rx="' + f1(w * 0.55) + '" ry="' + f1(w * 0.75) + '" fill="' + dark + '" stroke="' + OUT + '" stroke-width="1.2"/>';
        s += '<path d="M' + P(x - w * 0.4, y - 1.5) + 'Q' + P(x, y - 3, x + w * 0.4, y - 1.5) + '" stroke="#f0eadc" stroke-width="1.4" fill="none"/>';
        break;
    }
    return s;
  }

  function faceSVG(c, g, id, mood, skin) {
    var x = g.cx, s = '', hp = headPath(g);
    // ears
    var ey = g.eyeY + 4;
    s += '<ellipse cx="' + f1(x - g.fw - 1) + '" cy="' + ey + '" rx="5.5" ry="9.5" fill="' + shade(skin, -0.08) + '" stroke="' + OUT + '" stroke-width="1.6"/><ellipse cx="' + f1(x + g.fw + 1) + '" cy="' + ey + '" rx="5.5" ry="9.5" fill="' + shade(skin, -0.25) + '" stroke="' + OUT + '" stroke-width="1.6"/>';
    s += '<path d="M' + P(x - g.fw - 2, ey - 4) + 'q' + P(-2, 4, 0, 8) + 'M' + P(x + g.fw + 2, ey - 4) + 'q' + P(2, 4, 0, 8) + '" stroke="' + shade(skin, -0.4) + '" stroke-width="1.1" fill="none"/>';
    // head with shading
    s += '<radialGradient id="' + id + 'sk" cx="0.38" cy="0.36" r="0.75"><stop offset="0" stop-color="' + shade(skin, 0.14) + '"/><stop offset="0.6" stop-color="' + skin + '"/><stop offset="1" stop-color="' + shade(skin, -0.3) + '"/></radialGradient>';
    s += '<clipPath id="' + id + 'hc"><path d="' + hp + '"/></clipPath>';
    s += '<path d="' + hp + '" fill="url(#' + id + 'sk)"/>';
    s += '<g clip-path="url(#' + id + 'hc)">';
    // form shadow on the far side and under the brow
    s += '<path d="M' + P(x + g.fw * 0.35, g.crown) + 'C' + P(x + g.fw * 0.75, 100, x + g.fw * 0.45, 140, x + 8, g.chin + 4) + 'L' + P(x + g.fw + 10, g.chin) + 'L' + P(x + g.fw + 10, g.crown) + 'Z" fill="' + shade(skin, -0.45) + '" opacity="0.32"/>';
    s += '<ellipse cx="' + x + '" cy="' + (g.eyeY - 3) + '" rx="' + f1(g.fw * 0.9) + '" ry="7" fill="' + shade(skin, -0.4) + '" opacity="0.14"/>';
    if (c.gaunt) s += '<path d="M' + P(x - g.fw + 4, 122) + 'q' + P(6, 10, 4, 20) + 'M' + P(x + g.fw - 4, 122) + 'q' + P(-6, 10, -4, 20) + '" stroke="' + shade(skin, -0.45) + '" stroke-width="5" fill="none" opacity="0.4"/>';
    if (mood.flush) s += '<ellipse cx="' + x + '" cy="122" rx="' + g.fw + '" ry="20" fill="#c02010" opacity="' + mood.flush + '"/>';
    if (mood.blush || c.age === 'child' || c.age === 'small' || c.female) s += '<ellipse cx="' + (x - 20) + '" cy="' + (g.eyeY + 15) + '" rx="8" ry="5" fill="#e06a5a" opacity="' + ((mood.blush || 0) + 0.12) + '"/><ellipse cx="' + (x + 20) + '" cy="' + (g.eyeY + 15) + '" rx="8" ry="5" fill="#e06a5a" opacity="' + ((mood.blush || 0) + 0.1) + '"/>';
    if (c.freckles) for (var i = 0; i < 16; i++) s += '<circle cx="' + f1(x - 24 + (i % 8) * 6.5 + (i > 7 ? 3 : 0)) + '" cy="' + f1(g.eyeY + 10 + (i > 7 ? 4 : 0) + Math.sin(i * 2.3) * 2) + '" r="0.9" fill="#a05a32" opacity="0.6"/>';
    if (c.dirty) s += '<path d="M' + P(x - 26, 124) + 'q' + P(8, -4, 14, 4) + 'q' + P(-6, 6, -14, -4) + 'Z M' + P(x + 12, 84) + 'q' + P(10, 2, 14, 8) + 'l' + P(-12, 0) + 'Z" fill="#5a4030" opacity="0.4"/>';
    if (c.hair === 'shavedsides') s += '<path d="M' + P(x - g.fw - 4, 98) + 'C' + P(x - g.fw - 4, 66, x - 22, g.crown - 6, x, g.crown - 5) + 'C' + P(x + 22, g.crown - 6, x + g.fw + 4, 66, x + g.fw + 4, 98) + 'L' + P(x + g.fw - 4, 90) + 'Q' + P(x, 76, x - g.fw + 4, 90) + 'Z" fill="' + c.hairCol + '" opacity="0.3"/>';
    if (c.tattoo) s += '<path d="M' + P(x - g.fw + 2, 72) + 'q' + P(6, 8, 2, 16) + 'q' + P(-4, 8, 2, 14) + 'M' + P(x - g.fw + 8, 70) + 'l' + P(4, 10) + 'M' + P(x + g.fw - 2, 72) + 'q' + P(-6, 8, -2, 16) + 'q' + P(4, 8, -2, 14) + 'M' + P(x + g.fw - 8, 70) + 'l' + P(-4, 10) + '" stroke="#2a4a8a" stroke-width="2" fill="none" opacity="0.85"/>';
    if (mood.pale) s += '<rect x="0" y="0" width="200" height="240" fill="#e8f0f4" opacity="' + mood.pale + '"/>';
    s += '</g>';
    s += '<path d="' + hp + '" fill="none" stroke="' + OUT + '" stroke-width="2"/>';
    // rim light on the lit side
    s += '<path d="M' + P(x - g.fw + 1.5, 96) + 'C' + P(x - g.fw + 1, 80, x - g.fw * 0.6, g.crown + 4, x - 6, g.crown + 2) + '" stroke="#fff4e0" stroke-width="1.4" fill="none" opacity="0.4"/>';
    // age lines
    var L = c.lines || 0;
    if (L > 0) {
      s += '<path d="M' + P(x - 14, 84) + 'q' + P(14, -3, 28, 0) + (L > 1 ? 'M' + P(x - 12, 78) + 'q' + P(12, -3, 24, 0) : '') + '" stroke="' + shade(skin, -0.35) + '" stroke-width="1" fill="none" opacity="' + (0.25 + L * 0.12) + '"/>';
      s += '<path d="M' + P(x - g.eyeOut - 2, g.eyeY + 1) + 'l' + P(-5, -2) + 'M' + P(x - g.eyeOut - 2, g.eyeY + 3) + 'l' + P(-5, 2) + 'M' + P(x + g.eyeOut + 2, g.eyeY + 1) + 'l' + P(5, -2) + 'M' + P(x + g.eyeOut + 2, g.eyeY + 3) + 'l' + P(5, 2) + '" stroke="' + shade(skin, -0.4) + '" stroke-width="0.9" opacity="' + (0.2 + L * 0.15) + '"/>';
      if (L > 2) s += '<path d="M' + P(x - 13, g.eyeY + 9) + 'q' + P(-4, 12, -2, 22) + 'M' + P(x + 13, g.eyeY + 9) + 'q' + P(4, 12, 2, 22) + '" stroke="' + shade(skin, -0.35) + '" stroke-width="1" fill="none" opacity="0.4"/>';
    }
    // nose
    var nt = g.eyeY + g.noseLen;
    s += '<path d="M' + P(x - 2, g.eyeY + 2) + 'Q' + P(x - 4, nt - 6, x - 6, nt - 1) + 'Q' + P(x - 3, nt + 3, x, nt + 1.5) + 'Q' + P(x + 3, nt + 3, x + 6, nt - 1) + '" stroke="' + shade(skin, -0.45) + '" stroke-width="1.5" fill="none" stroke-linecap="round"/>';
    s += '<path d="M' + P(x + 2, g.eyeY + 4) + 'Q' + P(x + 5, nt - 6, x + 6, nt - 1) + 'L' + P(x + 1, nt + 1.5) + 'Z" fill="' + shade(skin, -0.35) + '" opacity="0.35"/>';
    s += '<ellipse cx="' + f1(x - 1.5) + '" cy="' + f1(nt - 7) + '" rx="1.5" ry="4" fill="#ffffff" opacity="0.2"/>';
    // scars
    if (c.scars) for (i = 0; i < c.scars.length; i++) { var sc = c.scars[i]; s += '<path d="M' + P(sc[0], sc[1]) + 'L' + P(sc[2], sc[3]) + '" stroke="#e8b8a8" stroke-width="2.2" stroke-linecap="round" opacity="0.85"/><path d="M' + P(sc[0], sc[1]) + 'L' + P(sc[2], sc[3]) + '" stroke="#8a4a3a" stroke-width="0.7" opacity="0.6"/>'; }
    // eyes, brows, mouth
    s += eyeSVG(c, g, id, mood, -1) + eyeSVG(c, g, id, mood, 1);
    if (c.scarEye) s += '<path d="M' + P(x - 20, g.eyeY - 20) + 'L' + P(x - 9, g.eyeY + 20) + '" stroke="#d89a8a" stroke-width="3.4" stroke-linecap="round"/><path d="M' + P(x - 20, g.eyeY - 20) + 'L' + P(x - 9, g.eyeY + 20) + '" stroke="#7a3a2e" stroke-width="1" opacity="0.7"/><path d="M' + P(x - 18, g.eyeY - 14) + 'l' + P(-3, 2) + 'M' + P(x - 15, g.eyeY - 4) + 'l' + P(-3, 2) + 'M' + P(x - 12, g.eyeY + 8) + 'l' + P(-3, 2) + 'M' + P(x - 10, g.eyeY + 15) + 'l' + P(-3, 2) + '" stroke="#b07a6a" stroke-width="1"/>';
    s += browSVG(c, g, mood, -1) + browSVG(c, g, mood, 1);
    if (mood.mouth === 'angry' || mood.mouth === 'hurt') s += '<path d="M' + P(x - 3, g.eyeY - 12) + 'l' + P(1, 6) + 'M' + P(x + 3, g.eyeY - 12) + 'l' + P(-1, 6) + '" stroke="' + shade(skin, -0.45) + '" stroke-width="1.2" opacity="0.6"/>';
    s += mouthSVG(c, g, mood, skin);
    return s;
  }

  function moodOverlay(c, g, mood) {
    var s = '', x = g.cx;
    if (mood.tear) s += '<path d="M' + P(x - 15, g.eyeY + 5) + 'q' + P(-1, 10, -2, 18) + '" stroke="#bcd8f0" stroke-width="1.6" fill="none" opacity="0.8"/><path d="M' + P(x - 17, g.eyeY + 22) + 'q' + P(-3, 4, 0, 6) + 'q' + P(3, -2, 0, -6) + 'Z" fill="#cfe4f6" stroke="#6a8aa8" stroke-width="0.6"/>';
    if (mood.wound) {
      s += '<ellipse cx="' + (x + 18) + '" cy="' + (g.eyeY + 15) + '" rx="9" ry="6" fill="#6a3a5a" opacity="0.28"/>';
      s += '<path d="M' + P(x + 6, 76) + 'Q' + P(x + 14, 82, x + 24, 92) + '" stroke="#6a0e0e" stroke-width="3.2" stroke-linecap="round" fill="none"/><path d="M' + P(x + 7, 76.5) + 'Q' + P(x + 14, 82, x + 23, 91) + '" stroke="#c83a2a" stroke-width="1.2" stroke-linecap="round" fill="none"/>';
      s += '<path d="M' + P(x + 22, 91) + 'q' + P(1.5, 6, 0.5, 12) + '" stroke="#9b1c1c" stroke-width="1.8" fill="none" stroke-linecap="round"/><circle cx="' + (x + 22.5) + '" cy="' + (g.eyeY + 0) + '" r="1.5" fill="#9b1c1c"/>';
      s += '<path d="M' + P(x - 22, 140) + 'l' + P(5, -3) + '" stroke="#9b1c1c" stroke-width="1.6" opacity="0.7"/>';
    }
    if (mood.mouth === 'shock') s += '<path d="M' + P(x - 30, 80) + 'l' + P(-4, -4) + 'M' + P(x + 30, 80) + 'l' + P(4, -4) + '" stroke="#ffffff" stroke-width="1.4" opacity="0.3"/>';
    return s;
  }

  // ---- special portraits ----------------------------------------------
  function hoodedSVG(c, id, mood) {
    var s = '';
    s += '<path d="M10 240 C 16 200, 40 182, 70 176 L 130 176 C 160 182, 184 200, 190 240 Z" fill="url(#' + id + 'cl)" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<linearGradient id="' + id + 'cl" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#4a4a52"/><stop offset="0.6" stop-color="#2e2e36"/><stop offset="1" stop-color="#16161c"/></linearGradient>';
    // the deep hood
    s += '<path d="M44 196 C 36 130, 52 62, 100 52 C 148 62, 164 130, 156 196 Q 130 176, 100 178 Q 70 176, 44 196 Z" fill="url(#' + id + 'hd)" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<linearGradient id="' + id + 'hd" x1="0" y1="0" x2="1" y2="0.2"><stop offset="0" stop-color="#5a5a62"/><stop offset="0.5" stop-color="#3a3a42"/><stop offset="1" stop-color="#1c1c22"/></linearGradient>';
    s += '<path d="M66 176 C 62 130, 72 92, 100 86 C 128 92, 138 130, 134 176 Q 100 168, 66 176 Z" fill="url(#' + id + 'vd)"/>';
    s += '<radialGradient id="' + id + 'vd" cx="0.5" cy="0.75" r="0.7"><stop offset="0" stop-color="#2a221e"/><stop offset="0.6" stop-color="#0c0a0a"/><stop offset="1" stop-color="#050404"/></radialGradient>';
    // a hint of jaw and neat beard in the dark
    s += '<path d="M80 150 Q 100 176, 120 150 Q 112 168, 100 170 Q 88 168, 80 150 Z" fill="#3a3430" opacity="0.8"/>';
    var mouthD = mood.mouth === 'smile' || mood.mouth === 'neutral' ? 'M90 148 Q 102 152, 112 144' : (mood.mouth === 'angry' ? 'M90 149 Q 100 144, 110 149' : (mood.mouth === 'shock' ? 'M95 146 Q 100 154, 105 146' : 'M91 149 Q 100 146, 109 149'));
    s += '<path d="' + mouthD + '" stroke="#7a6a5a" stroke-width="1.6" fill="none" stroke-linecap="round"/>';
    // eyes catching the light
    var eh = mood.mouth === 'angry' ? 0.8 : (mood.mouth === 'shock' ? 2.6 : (mood.mouth === 'sad' ? 1.2 : 1.6));
    var ec = mood.mouth === 'angry' ? '#e0905a' : '#d8d0c0';
    s += '<ellipse cx="86" cy="122" rx="3.4" ry="' + eh + '" fill="' + ec + '" opacity="0.85"/><ellipse cx="114" cy="122" rx="3.4" ry="' + eh + '" fill="' + ec + '" opacity="0.85"/>';
    if (mood.mouth === 'hurt') s += '<path d="M106 108 L 118 116" stroke="#9b1c1c" stroke-width="2" opacity="0.8"/>';
    // the hand clasping the cloak, with the silver boar's-head ring
    s += '<path d="M118 240 L 122 214 Q 124 200, 138 200 L 150 202 Q 158 206, 154 216 L 150 240 Z" fill="#d8b090" stroke="' + OUT + '" stroke-width="1.8"/>';
    s += '<path d="M126 210 Q 140 204, 152 210 M128 218 Q 140 212, 152 218 M128 226 Q 140 220, 151 226" stroke="#8a6a50" stroke-width="1.2" fill="none"/>';
    s += '<rect x="136" y="210" width="12" height="7" rx="2" fill="#c8ccd4" stroke="' + OUT + '" stroke-width="1"/><circle cx="142" cy="213" r="2.2" fill="#eef2f8"/>';
    s += '<path d="M134 208 l -5 -5 M150 208 l 5 -5 M142 205 l 0 -7" stroke="#ffffff" stroke-width="1.2" opacity="0.8"/>';
    return s;
  }
  function antlerSVG(id) {
    var s = '';
    // hood of hide with antlers
    s += '<path d="M48 200 C 40 136, 56 56, 100 50 C 144 56, 160 136, 152 200 L 140 200 C 140 140, 130 84, 100 82 C 70 84, 60 140, 60 200 Z" fill="url(#' + id + 'hd)" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<linearGradient id="' + id + 'hd" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#8a7a5a"/><stop offset="0.5" stop-color="#6a5a40"/><stop offset="1" stop-color="#3a3024"/></linearGradient>';
    for (var i = 0; i < 9; i++) s += '<path d="M' + P(56 + i * 11, 70 + Math.abs(i - 4) * 6) + 'l' + P(2, 10) + '" stroke="#4a3e2a" stroke-width="1.2"/>';
    for (var sd = -1; sd <= 1; sd += 2) {
      var bx = 100 + sd * 26;
      s += '<path d="M' + P(bx, 60) + 'C' + P(bx + sd * 10, 40, bx + sd * 30, 20, bx + sd * 44, 6) + 'M' + P(bx + sd * 14, 38) + 'L' + P(bx + sd * 6, 14) + 'M' + P(bx + sd * 26, 24) + 'L' + P(bx + sd * 26, 2) + 'M' + P(bx + sd * 34, 16) + 'L' + P(bx + sd * 52, 18) + '" stroke="' + OUT + '" stroke-width="8" fill="none" stroke-linecap="round"/>';
      s += '<path d="M' + P(bx, 60) + 'C' + P(bx + sd * 10, 40, bx + sd * 30, 20, bx + sd * 44, 6) + 'M' + P(bx + sd * 14, 38) + 'L' + P(bx + sd * 6, 14) + 'M' + P(bx + sd * 26, 24) + 'L' + P(bx + sd * 26, 2) + 'M' + P(bx + sd * 34, 16) + 'L' + P(bx + sd * 52, 18) + '" stroke="#d8ccb0" stroke-width="5" fill="none" stroke-linecap="round"/>';
    }
    return s;
  }
  function staffSVG() {
    var s = '<path d="M22 240 L 30 30" stroke="' + OUT + '" stroke-width="9" stroke-linecap="round"/><path d="M22 240 L 30 30" stroke="#6a4a2a" stroke-width="6" stroke-linecap="round"/>';
    s += '<path d="M30 30 q -12 -10, -4 -22 q 12 -4, 12 10" stroke="#6a4a2a" stroke-width="5" fill="none"/>';
    // carved runes as strokes
    s += '<path d="M26 70 l0 12 M26 72 l5 4 M26 76 l5 4 M25 98 l0 12 M25 98 l5 6 l-5 6 M24 126 l0 12 M24 126 l5 4 M24 132 l5 4" stroke="#e0c070" stroke-width="1.4"/>';
    s += '<path d="M30 40 l-6 14 l8 -4" stroke="#9b1c1c" stroke-width="2" fill="none"/>';
    return s;
  }
  function shieldBackSVG() {
    var s = '<circle cx="40" cy="196" r="56" fill="#e8dcc0" stroke="' + OUT + '" stroke-width="2.4"/>';
    s += '<path d="M40 140 A 56 56 0 0 1 96 196 L 40 196 Z M40 252 A 56 56 0 0 1 -16 196 L 40 196 Z" fill="#9b1c1c"/>';
    s += '<circle cx="40" cy="196" r="56" fill="none" stroke="#5a3a22" stroke-width="5"/>';
    s += '<path d="M10 160 Q 30 170, 26 196 Q 24 220, 50 232" stroke="#1d1310" stroke-width="3" fill="none" opacity="0.6"/>';
    return s;
  }
  function boarSVG(id, mood) {
    var s = '', angry = mood.mouth === 'angry', hurt = mood.mouth === 'hurt', shock = mood.mouth === 'shock';
    s += '<radialGradient id="' + id + 'bf" cx="0.4" cy="0.35" r="0.8"><stop offset="0" stop-color="#6a5040"/><stop offset="0.6" stop-color="#3e2c20"/><stop offset="1" stop-color="#1a120c"/></radialGradient>';
    // bristled back and shoulders
    s += '<path d="M-10 240 L -6 150 Q 10 90, 60 66 L 70 50 L 78 64 L 90 44 L 98 62 L 110 44 L 116 62 L 130 48 L 134 66 Q 180 90, 206 150 L 210 240 Z" fill="url(#' + id + 'bf)" stroke="' + OUT + '" stroke-width="2"/>';
    for (var i = 0; i < 26; i++) s += '<path d="M' + P(20 + i * 6.4, 92 + Math.abs(i - 13) * 3) + 'l' + P(-1 + (i % 3), -10) + '" stroke="#1a120c" stroke-width="1.4"/>';
    // head
    s += '<path d="M48 120 Q 52 84, 100 80 Q 148 84, 152 120 Q 156 160, 132 190 L 68 190 Q 44 160, 48 120 Z" fill="url(#' + id + 'bf)" stroke="' + OUT + '" stroke-width="2"/>';
    // ears
    var ea = angry ? -10 : (mood.mouth === 'sad' ? 12 : 0);
    s += '<path d="M' + P(56, 96) + 'L' + P(34, 70 + ea) + 'L' + P(70, 86) + 'Z M' + P(144, 96) + 'L' + P(166, 70 + ea) + 'L' + P(130, 86) + 'Z" fill="#4a3426" stroke="' + OUT + '" stroke-width="1.8"/>';
    // snout
    s += '<path d="M70 150 Q 100 140, 130 150 L 128 196 Q 100 206, 72 196 Z" fill="#5a4234" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<ellipse cx="100" cy="196" rx="28" ry="14" fill="#7a5a4a" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<ellipse cx="91" cy="196" rx="5" ry="6" fill="#1a0e0a"/><ellipse cx="109" cy="196" rx="5" ry="6" fill="#1a0e0a"/>';
    // tusks
    var tl = angry ? 10 : 0;
    s += '<path d="M' + P(74, 196) + 'Q' + P(56, 190 - tl, 58, 166 - tl) + 'Q' + P(66, 184, 80, 200) + 'Z M' + P(126, 196) + 'Q' + P(144, 190 - tl, 142, 166 - tl) + 'Q' + P(134, 184, 120, 200) + 'Z" fill="#efe6d0" stroke="' + OUT + '" stroke-width="1.6"/>';
    if (angry) s += '<path d="M76 212 Q 100 226, 124 212 Q 100 218, 76 212 Z" fill="#3a0e0a" stroke="' + OUT + '"/>';
    // eyes
    var ec = angry ? '#e0401a' : (hurt ? '#8a3a2a' : '#1a0e0a'), er = shock ? 6 : 4.5;
    s += '<ellipse cx="76" cy="122" rx="' + er + '" ry="' + (angry ? 3 : er) + '" fill="' + ec + '" stroke="' + OUT + '"/><ellipse cx="124" cy="122" rx="' + er + '" ry="' + (angry ? 3 : er) + '" fill="' + ec + '" stroke="' + OUT + '"/>';
    s += '<circle cx="74.5" cy="120.5" r="1.3" fill="#fff" opacity="0.8"/><circle cx="122.5" cy="120.5" r="1.3" fill="#fff" opacity="0.8"/>';
    s += '<path d="M' + P(62, angry ? 108 : 112) + 'L' + P(88, angry ? 118 : 112) + 'M' + P(138, angry ? 108 : 112) + 'L' + P(112, angry ? 118 : 112) + '" stroke="#1a0e0a" stroke-width="3.4" stroke-linecap="round"/>';
    if (hurt) s += '<path d="M120 96 L 140 130" stroke="#9b1c1c" stroke-width="3"/><path d="M132 118 q 2 10, 0 18" stroke="#9b1c1c" stroke-width="2.4" fill="none"/>';
    if (mood.mouth === 'smile') s += '<path d="M84 212 Q 100 218, 116 212" stroke="#1a0e0a" stroke-width="2" fill="none"/>';
    if (angry) s += '<path d="M90 84 q 10 -6, 20 0" stroke="#1a0e0a" stroke-width="2" fill="none"/><path d="M70 236 q 4 -10, 10 -2 M124 234 q 4 -8, 8 0" stroke="#d8d0c8" stroke-width="1.5" fill="none" opacity="0.6"/>';
    return s;
  }
  function wolfSVG(id, mood) {
    var s = '', m = mood.mouth;
    s += '<radialGradient id="' + id + 'wf" cx="0.4" cy="0.35" r="0.8"><stop offset="0" stop-color="#b8b4ac"/><stop offset="0.55" stop-color="#8a8680"/><stop offset="1" stop-color="#3a3836"/></radialGradient>';
    s += '<path d="M-10 240 L 0 170 Q 30 130, 66 122 L 134 122 Q 170 130, 200 170 L 210 240 Z" fill="url(#' + id + 'wf)" stroke="' + OUT + '" stroke-width="2"/>';
    for (var i = 0; i < 20; i++) s += '<path d="M' + P(10 + i * 9.5, 160 + Math.abs(i - 10) * 2) + 'l' + P(-2 + (i % 3), 12) + '" stroke="' + (i % 2 ? '#5a5650' : '#d8d4cc') + '" stroke-width="1.4"/>';
    // ears
    var back = m === 'angry' || m === 'sad' || m === 'hurt';
    var et = back ? 56 : 30, ex = back ? 22 : 34;
    s += '<path d="M' + P(62, 92) + 'L' + P(ex + 22, et) + 'L' + P(92, 74) + 'Z M' + P(138, 92) + 'L' + P(178 - ex, et) + 'L' + P(108, 74) + 'Z" fill="#7a7670" stroke="' + OUT + '" stroke-width="1.8"/>';
    s += '<path d="M' + P(68, 88) + 'L' + P(ex + 26, et + 10) + 'L' + P(86, 78) + 'Z M' + P(132, 88) + 'L' + P(174 - ex, et + 10) + 'L' + P(114, 78) + 'Z" fill="#d8b8a8" opacity="0.7"/>';
    // head and muzzle
    s += '<path d="M50 128 Q 50 82, 100 72 Q 150 82, 150 128 Q 150 150, 130 160 L 70 160 Q 50 150, 50 128 Z" fill="url(#' + id + 'wf)" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<path d="M60 136 Q 80 128, 100 130 Q 120 128, 140 136 L 132 170 Q 100 186, 68 170 Z" fill="#e8e4dc" stroke="' + OUT + '" stroke-width="1.8"/>';
    s += '<path d="M78 134 Q 100 120, 122 134 L 116 160 Q 100 166, 84 160 Z" fill="#9a968e" stroke="' + OUT + '" stroke-width="1.5"/>';
    s += '<path d="M90 154 Q 100 148, 110 154 Q 108 162, 100 164 Q 92 162, 90 154 Z" fill="#1a1414"/>';
    // mouth by mood
    if (m === 'angry') {
      s += '<path d="M72 168 Q 100 196, 128 168 Q 120 186, 100 190 Q 80 186, 72 168 Z" fill="#5a1a1a" stroke="' + OUT + '" stroke-width="1.6"/>';
      s += '<path d="M78 170 l 4 10 l 4 -9 M114 171 l 4 9 l 4 -10 M90 172 l 2 5 l 2 -5 M106 172 l 2 5 l 2 -5" fill="#f4efe6" stroke="#f4efe6" stroke-width="1"/>';
      s += '<path d="M84 128 q 6 -6, 12 0 M104 128 q 6 -6, 12 0" stroke="#3a3836" stroke-width="1.5" fill="none"/>';
    } else if (m === 'smile') {
      s += '<path d="M80 170 Q 100 184, 120 170 Q 112 180, 100 182 Q 88 180, 80 170 Z" fill="#5a1a1a"/><path d="M94 180 q 6 14, 12 0" fill="#d06a6a" stroke="' + OUT + '" stroke-width="1"/>';
    } else if (m === 'shock') {
      s += '<ellipse cx="100" cy="176" rx="8" ry="6" fill="#3a1010"/>';
    } else {
      s += '<path d="M84 172 Q 100 ' + (m === 'sad' ? 168 : 176) + ', 116 172" stroke="#1a1414" stroke-width="1.6" fill="none"/>';
    }
    // eyes
    var eh = m === 'angry' ? 2.4 : (m === 'shock' ? 5 : (m === 'hurt' ? 1.6 : 3.6));
    s += '<path d="M66 110 L 88 106" stroke="#3a3836" stroke-width="2.6" stroke-linecap="round"/><path d="M134 110 L 112 106" stroke="#3a3836" stroke-width="2.6" stroke-linecap="round"/>';
    s += '<ellipse cx="80" cy="114" rx="6.4" ry="' + eh + '" fill="#e0b040" stroke="' + OUT + '" stroke-width="1.4"/><ellipse cx="120" cy="114" rx="6.4" ry="' + eh + '" fill="#e0b040" stroke="' + OUT + '" stroke-width="1.4"/>';
    s += '<ellipse cx="80" cy="114" rx="1.6" ry="' + f1(Math.min(eh, 3.2)) + '" fill="#120a06"/><ellipse cx="120" cy="114" rx="1.6" ry="' + f1(Math.min(eh, 3.2)) + '" fill="#120a06"/>';
    if (m === 'hurt') s += '<path d="M120 90 L 134 108" stroke="#9b1c1c" stroke-width="2.6"/><path d="M130 104 q 1 8, 0 14" stroke="#9b1c1c" stroke-width="2" fill="none"/>';
    if (m === 'sad') s += '<path d="M76 120 q -1 8, -3 12" stroke="#bcd8f0" stroke-width="1.4" fill="none" opacity="0.8"/>';
    return s;
  }
  function genericSVG(id) {
    var s = '<path d="M14 240 C 20 196, 44 180, 70 174 L 130 174 C 156 180, 180 196, 186 240 Z" fill="#2a2830" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<path d="M48 196 C 40 130, 56 62, 100 54 C 144 62, 160 130, 152 196 Q 100 172, 48 196 Z" fill="url(#' + id + 'g)" stroke="' + OUT + '" stroke-width="2"/>';
    s += '<linearGradient id="' + id + 'g" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#4a4650"/><stop offset="1" stop-color="#1e1c22"/></linearGradient>';
    s += '<path d="M68 172 C 64 130, 74 94, 100 88 C 126 94, 136 130, 132 172 Q 100 164, 68 172 Z" fill="#0a090b"/>';
    s += '<ellipse cx="87" cy="128" rx="2.6" ry="1.2" fill="#8a8494" opacity="0.55"/><ellipse cx="113" cy="128" rx="2.6" ry="1.2" fill="#8a8494" opacity="0.55"/>';
    s += '<path d="M60 186 Q 100 172, 140 186" stroke="#4a4650" stroke-width="2" fill="none"/><path d="M84 176 L 92 240 M116 176 L 108 240" stroke="#1a181e" stroke-width="2"/>';
    return s;
  }

  // ---- main entry -------------------------------------------------------
  function portrait(id, mood) {
    try { return portraitInner(id, mood); } catch (e) { if (window.console) console.warn('[Art] portrait failed for', id, e); return portraitInner('__none__', 'neutral'); }
  }
  function portraitInner(id, mood) {
    var c = Object.prototype.hasOwnProperty.call(CH, id) ? CH[id] : null, M = MOOD[mood] || MOOD.neutral;
    var uid = 'wp' + (++uidN) + '_';
    var bgc = c ? c.bg : '#1c1a20';
    var out = '<svg viewBox="0 0 200 240" xmlns="http://www.w3.org/2000/svg" class="art-portrait" preserveAspectRatio="xMidYMid meet" role="img" aria-label="' + (id || 'unknown') + ' portrait">';
    out += '<defs><radialGradient id="' + uid + 'bg" cx="0.45" cy="0.38" r="0.8"><stop offset="0" stop-color="' + shade(bgc, 0.16) + '"/><stop offset="0.65" stop-color="' + bgc + '"/><stop offset="1" stop-color="' + shade(bgc, -0.55) + '"/></radialGradient></defs>';
    out += '<rect width="200" height="240" fill="url(#' + uid + 'bg)"/>';
    out += '<circle cx="64" cy="70" r="70" fill="#fff2d8" opacity="0.05"/>';
    if (!c) { out += genericSVG(uid) + '</svg>'; return out; }
    if (c.special === 'hooded') { out += hoodedSVG(c, uid, M) + '</svg>'; return out; }
    if (c.special === 'boar') { out += boarSVG(uid, M) + '</svg>'; return out; }
    if (c.special === 'wolf') { out += wolfSVG(uid, M) + '</svg>'; return out; }
    var g = geom(c), skin = SKIN[c.skin] || SKIN.fair, s = '';
    s += '<linearGradient id="' + uid + 'hr" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="' + shade(c.hairCol || '#5a4030', 0.2) + '"/><stop offset="1" stop-color="' + shade(c.hairCol || '#5a4030', -0.3) + '"/></linearGradient>';
    if (c.beardCol) s += '<linearGradient id="' + uid + 'bd" x1="0" y1="0" x2="0.4" y2="1"><stop offset="0" stop-color="' + shade(c.beardCol, 0.1) + '"/><stop offset="1" stop-color="' + shade(c.beardCol, -0.3) + '"/></linearGradient>';
    if (c.staff) s += staffSVG();
    if (c.shieldBack) s += shieldBackSVG();
    if (c.special === 'antlers') s += antlerSVG(uid);
    s += hairBack(c, g);
    var body = bodySVG(c, g, uid, skin);
    // neck
    var nk = 'M' + P(g.cx - g.neckW, 140) + 'L' + P(g.cx - g.neckW - 2, body.shY - 8) + 'Q' + P(g.cx, body.shY + 2, g.cx + g.neckW + 2, body.shY - 8) + 'L' + P(g.cx + g.neckW, 140) + 'Z';
    s += '<path d="' + nk + '" fill="' + shade(skin, -0.12) + '" stroke="' + OUT + '" stroke-width="1.8"/>';
    s += '<path d="M' + P(g.cx - g.neckW, 150) + 'Q' + P(g.cx, g.chin + 10, g.cx + g.neckW, 150) + 'L' + P(g.cx + g.neckW, 140) + 'L' + P(g.cx - g.neckW, 140) + 'Z" fill="' + shade(skin, -0.45) + '" opacity="0.5"/>';
    s += body.svg;
    if (c.collar) s += '<path d="M' + P(g.cx - g.neckW - 3, body.shY - 22) + 'Q' + P(g.cx, body.shY - 12, g.cx + g.neckW + 3, body.shY - 22) + 'L' + P(g.cx + g.neckW + 3, body.shY - 12) + 'Q' + P(g.cx, body.shY - 2, g.cx - g.neckW - 3, body.shY - 12) + 'Z" fill="#4a4a50" stroke="' + OUT + '" stroke-width="1.6"/><circle cx="' + g.cx + '" cy="' + (body.shY - 9) + '" r="3" fill="#2a2a2e" stroke="' + OUT + '"/><path d="M' + P(g.cx - g.neckW, body.shY - 19) + 'Q' + P(g.cx, body.shY - 11, g.cx + g.neckW, body.shY - 19) + '" stroke="#9a9aa4" stroke-width="1" fill="none"/>';
    if (c.torc) s += '<path d="M' + P(g.cx - g.neckW - 6, body.shY - 14) + 'Q' + P(g.cx, body.shY + 12, g.cx + g.neckW + 6, body.shY - 14) + '" stroke="#7a5a1a" stroke-width="7" fill="none" stroke-linecap="round"/><path d="M' + P(g.cx - g.neckW - 6, body.shY - 14) + 'Q' + P(g.cx, body.shY + 12, g.cx + g.neckW + 6, body.shY - 14) + '" stroke="#e8c050" stroke-width="4.5" fill="none" stroke-linecap="round"/><circle cx="' + f1(g.cx - g.neckW - 6) + '" cy="' + (body.shY - 14) + '" r="4" fill="#e8c050" stroke="' + OUT + '"/><circle cx="' + f1(g.cx + g.neckW + 6) + '" cy="' + (body.shY - 14) + '" r="4" fill="#e8c050" stroke="' + OUT + '"/>';
    s += faceSVG(c, g, uid, M, skin);
    s += beardSVG(c, g, uid, M);
    if (c.beard && c.beard !== 'stubble' && c.beard !== 'sparse') s += mouthSVG(c, g, M, skin);
    s += hairFront(c, g, uid);
    if (c.helm) s += helmetSVG(c, g, uid);
    s += moodOverlay(c, g, M);
    if (c.ringHand) {
      // a hand at the breast with the silver boar's-head ring
      s += '<path d="M126 240 L 128 216 Q 130 204, 144 204 L 158 206 Q 166 210, 162 220 L 158 240 Z" fill="' + skin + '" stroke="' + OUT + '" stroke-width="1.8"/>';
      s += '<path d="M132 214 Q 146 208, 160 214 M134 222 Q 146 216, 160 222 M134 230 Q 146 224, 159 230" stroke="' + shade(skin, -0.4) + '" stroke-width="1.2" fill="none"/>';
      s += '<rect x="143" y="214" width="12" height="7" rx="2" fill="#c8ccd4" stroke="' + OUT + '" stroke-width="1"/><circle cx="149" cy="217" r="2" fill="#f0f4fa"/>';
    }
    return out + '<g transform="translate(100 240) scale(' + PSCALE + ') translate(-100 -240)">' + s + '</g></svg>';
  }

  // ---- detail callouts ----------------------------------------------------
  function detail(name, who, mood) {
    var uid = 'wd' + (++uidN) + '_', s;
    var open = '<svg viewBox="0 0 240 240" xmlns="http://www.w3.org/2000/svg" class="art-detail" preserveAspectRatio="xMidYMid meet" role="img" aria-label="' + name + '">';
    var bg = '<defs><radialGradient id="' + uid + 'bg" cx="0.5" cy="0.5" r="0.7"><stop offset="0" stop-color="#3a3038"/><stop offset="1" stop-color="#0c0a0c"/></radialGradient></defs><rect width="240" height="240" fill="url(#' + uid + 'bg)"/>';
    switch (name) {
      case 'ring':
        s = open + bg;
        s += '<radialGradient id="' + uid + 'sk" cx="0.4" cy="0.3" r="0.9"><stop offset="0" stop-color="#f0cca8"/><stop offset="1" stop-color="#a87a5a"/></radialGradient>';
        s += '<linearGradient id="' + uid + 'ag" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#ffffff"/><stop offset="0.4" stop-color="#c8ccd4"/><stop offset="1" stop-color="#6a7078"/></linearGradient>';
        // a finger crossing the frame, the ring on it
        s += '<path d="M-10 168 C 40 150, 120 128, 200 112 Q 238 104, 240 132 Q 236 156, 204 160 C 130 170, 50 196, -10 214 Z" fill="url(#' + uid + 'sk)" stroke="#1d1310" stroke-width="2.4"/>';
        s += '<path d="M60 176 q 6 10, 0 20 M150 146 q 5 9, 0 18" stroke="#8a5a44" stroke-width="1.6" fill="none"/>';
        s += '<path d="M206 116 Q 226 116, 228 130 Q 226 146, 210 150 Z" fill="#f4dcc4" stroke="#8a5a44" stroke-width="1.4"/>';
        s += '<path d="M96 158 L 128 150 L 132 186 L 102 194 Z" fill="#9aa0aa" stroke="#1d1310" stroke-width="2"/>';
        // the boar's head bezel
        s += '<g transform="translate(112,138)"><path d="M-30 4 Q -32 -26, 0 -32 Q 32 -26, 30 4 Q 26 24, 0 28 Q -26 24, -30 4 Z" fill="url(#' + uid + 'ag)" stroke="#1d1310" stroke-width="2.2"/>';
        s += '<path d="M-26 -18 L -38 -36 L -14 -26 Z M26 -18 L 38 -36 L 14 -26 Z" fill="url(#' + uid + 'ag)" stroke="#1d1310" stroke-width="1.8"/>';
        s += '<path d="M-12 8 Q 0 2, 12 8 L 10 24 Q 0 28, -10 24 Z" fill="#b8bcc4" stroke="#1d1310" stroke-width="1.6"/><ellipse cx="-4" cy="18" rx="2.4" ry="3" fill="#3a3e44"/><ellipse cx="4" cy="18" rx="2.4" ry="3" fill="#3a3e44"/>';
        s += '<path d="M-12 14 Q -24 10, -22 -2 Q -18 8, -10 18 Z M12 14 Q 24 10, 22 -2 Q 18 8, 10 18 Z" fill="#ffffff" stroke="#1d1310" stroke-width="1.2"/>';
        s += '<circle cx="-12" cy="-6" r="3" fill="#9b1c1c" stroke="#1d1310"/><circle cx="12" cy="-6" r="3" fill="#9b1c1c" stroke="#1d1310"/>';
        s += '<path d="M-18 -22 Q 0 -30, 18 -22" stroke="#ffffff" stroke-width="2" fill="none" opacity="0.7"/></g>';
        // glint
        s += '<g transform="translate(92,112)"><path d="M0 -26 L 4 -4 L 26 0 L 4 4 L 0 26 L -4 4 L -26 0 L -4 -4 Z" fill="#ffffff" opacity="0.95"/><circle r="6" fill="#ffffff"/></g>';
        s += '<circle cx="92" cy="112" r="34" fill="#ffffff" opacity="0.12"/>';
        return s + '</svg>';
      case 'scar':
        s = open + bg;
        s += '<radialGradient id="' + uid + 'sk" cx="0.45" cy="0.45" r="0.8"><stop offset="0" stop-color="#f0cca8"/><stop offset="1" stop-color="#b08262"/></radialGradient>';
        // an open palm with fingers
        var fingers = [[66, 92, -0.35, 58], [96, 70, -0.1, 70], [128, 72, 0.08, 66], [156, 92, 0.28, 54]];
        for (var i = 0; i < fingers.length; i++) {
          var fx = fingers[i];
          s += '<g transform="translate(' + fx[0] + ',' + fx[1] + ') rotate(' + f1(fx[2] * 57.3) + ')"><rect x="-13" y="' + (-fx[3]) + '" width="26" height="' + (fx[3] + 20) + '" rx="13" fill="url(#' + uid + 'sk)" stroke="#1d1310" stroke-width="2.2"/><path d="M-8 ' + f1(-fx[3] * 0.35) + ' q 8 4, 16 0 M-8 ' + f1(-fx[3] * 0.68) + ' q 8 4, 16 0" stroke="#9a6a4c" stroke-width="1.2" fill="none"/></g>';
        }
        s += '<path d="M44 130 Q 30 110, 20 120 Q 8 136, 40 170 Q 56 190, 70 196 Z" fill="url(#' + uid + 'sk)" stroke="#1d1310" stroke-width="2.2"/>';
        s += '<path d="M48 104 Q 110 86, 176 104 Q 186 160, 160 214 Q 110 236, 70 214 Q 40 170, 48 104 Z" fill="url(#' + uid + 'sk)" stroke="#1d1310" stroke-width="2.4"/>';
        s += '<path d="M64 128 Q 110 150, 168 122 M70 170 Q 96 150, 130 196 M100 112 Q 120 130, 160 140" stroke="#9a6a4c" stroke-width="1.6" fill="none" opacity="0.7"/>';
        // the pale scar across the palm
        s += '<path d="M56 150 Q 110 132, 170 112" stroke="#f8e8e0" stroke-width="7" stroke-linecap="round" fill="none"/><path d="M56 150 Q 110 132, 170 112" stroke="#d8a8a0" stroke-width="2" stroke-linecap="round" fill="none"/>';
        for (i = 0; i < 9; i++) { var tx = 64 + i * 12.5, ty = 147 - i * 4.2; s += '<path d="M' + P(tx - 2, ty - 6) + 'l' + P(4, 12) + '" stroke="#e8c8c0" stroke-width="1.6"/>'; }
        s += '<circle cx="110" cy="134" r="60" fill="#ffffff" opacity="0.05"/>';
        return s + '</svg>';
      case 'charter':
        s = open + bg;
        s += '<linearGradient id="' + uid + 'pc" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="#f2e6c8"/><stop offset="0.6" stop-color="#e0cfa4"/><stop offset="1" stop-color="#b8a278"/></linearGradient>';
        s += '<g transform="rotate(-4 120 120)">';
        s += '<path d="M34 30 Q 120 22, 206 30 L 210 200 Q 120 210, 30 202 Z" fill="url(#' + uid + 'pc)" stroke="#5a4428" stroke-width="2.4"/>';
        s += '<path d="M34 30 Q 26 26, 24 36 Q 26 44, 34 42 M206 30 Q 214 26, 216 36 Q 214 44, 206 42" fill="#d8c498" stroke="#5a4428" stroke-width="1.6"/>';
        // an illuminated initial
        s += '<rect x="46" y="44" width="30" height="34" fill="#2a4a7a" stroke="#c9a24a" stroke-width="2"/><path d="M54 72 L 61 50 L 68 72 M57 64 L 66 64" stroke="#e8c050" stroke-width="3" fill="none"/>';
        // lines of Latin-looking script
        var words = 0;
        for (var ln = 0; ln < 11; ln++) {
          var ly = 52 + ln * 12, lx = ln < 3 ? 84 : 46, end = ln === 10 ? 120 : 196;
          while (lx < end) {
            var ww = 8 + ((words * 37) % 23);
            s += '<path d="M' + P(lx, ly) + 'q' + P(ww * 0.25, -3, ww * 0.5, 0) + 't' + P(ww * 0.5, 0) + '" stroke="#3a2818" stroke-width="1.4" fill="none"/>';
            s += '<path d="M' + P(lx + 1, ly - 4) + 'l0 5 M' + P(lx + ww * 0.6, ly - 5) + 'l0 6" stroke="#3a2818" stroke-width="1"/>';
            lx += ww + 4; words++;
          }
        }
        s += '<path d="M48 64 l 0 0" stroke="#9b1c1c"/>';
        // signatures and crosses
        s += '<path d="M60 186 l8 0 M64 182 l0 8 M90 186 l8 0 M94 182 l0 8" stroke="#3a2818" stroke-width="1.6"/>';
        // red wax seal on a cord
        s += '<path d="M160 196 Q 156 214, 164 226 M170 196 Q 176 214, 172 228" stroke="#c9a24a" stroke-width="2.2" fill="none"/>';
        s += '<path d="M150 186 Q 146 166, 168 162 Q 192 164, 190 186 Q 192 206, 170 210 Q 148 208, 150 186 Z" fill="#9b1c1c" stroke="#4a0a0a" stroke-width="2"/>';
        s += '<circle cx="170" cy="186" r="13" fill="#7a1010" stroke="#c04040" stroke-width="1.2"/><path d="M162 190 Q 170 176, 178 190 M166 184 l0 -6 M174 184 l0 -6" stroke="#d05050" stroke-width="1.6" fill="none"/>';
        s += '<path d="M156 176 q 6 -6, 14 -6" stroke="#ff9a9a" stroke-width="2" fill="none" opacity="0.6"/>';
        s += '</g>';
        return s + '</svg>';
      case 'eyes':
        if (who && CH[who] && !CH[who].special) {
          // crop the character's own portrait to a tight strip across the eyes (nested svg clips)
          var c = CH[who], g = geom(c);
          var ey = 240 + (g.eyeY - 2 - 240) * PSCALE, hw = 44 * PSCALE, hh = 15 * PSCALE;
          var inner = portrait(who, mood || 'angry').replace(/^<svg[^>]*>/, '').replace(/<\/svg>$/, '');
          return '<svg viewBox="0 0 320 110" xmlns="http://www.w3.org/2000/svg" class="art-detail art-eyes" preserveAspectRatio="xMidYMid meet" role="img" aria-label="eyes">' +
            '<svg x="0" y="0" width="320" height="110" viewBox="' + f1(100 - hw) + ' ' + f1(ey - hh) + ' ' + f1(hw * 2) + ' ' + f1(hh * 2) + '" preserveAspectRatio="xMidYMid slice">' + inner + '</svg>' +
            '<rect x="1" y="1" width="318" height="108" fill="none" stroke="#000" stroke-opacity="0.5" stroke-width="2"/></svg>';
        }
        s = '<svg viewBox="0 0 320 110" xmlns="http://www.w3.org/2000/svg" class="art-detail art-eyes" preserveAspectRatio="xMidYMid meet" role="img" aria-label="eyes">';
        s += '<defs><linearGradient id="' + uid + 'sk" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#7a5a48"/><stop offset="0.45" stop-color="#d8aa88"/><stop offset="1" stop-color="#8a6450"/></linearGradient>';
        s += '<radialGradient id="' + uid + 'ir" cx="0.5" cy="0.5" r="0.5"><stop offset="0" stop-color="#2a4a5a"/><stop offset="0.5" stop-color="#5a8aa0"/><stop offset="1" stop-color="#1a2a34"/></radialGradient></defs>';
        s += '<rect width="320" height="110" fill="url(#' + uid + 'sk)"/>';
        for (var sd = -1; sd <= 1; sd += 2) {
          var cx = 160 + sd * 72;
          s += '<path d="M' + P(cx - 50 * sd, 24) + 'Q' + P(cx, 6, cx + 46 * sd, 18) + '" stroke="#3a2418" stroke-width="12" stroke-linecap="round" fill="none"/>';
          s += '<path d="M' + P(cx - 44, 60) + 'Q' + P(cx, 34, cx + 44, 60) + 'Q' + P(cx, 78, cx - 44, 60) + 'Z" fill="#f2ece2" stroke="#1d1310" stroke-width="2.6"/>';
          s += '<clipPath id="' + uid + 'c' + sd + '"><path d="M' + P(cx - 44, 60) + 'Q' + P(cx, 34, cx + 44, 60) + 'Q' + P(cx, 78, cx - 44, 60) + 'Z"/></clipPath>';
          s += '<g clip-path="url(#' + uid + 'c' + sd + ')"><circle cx="' + cx + '" cy="58" r="17" fill="url(#' + uid + 'ir)"/><circle cx="' + cx + '" cy="58" r="7" fill="#050404"/><path d="M' + P(cx - 50, 46) + 'Q' + P(cx, 30, cx + 50, 46) + '" stroke="rgba(0,0,0,0.35)" stroke-width="10" fill="none"/></g>';
          s += '<circle cx="' + (cx - 5) + '" cy="52" r="3.4" fill="#ffffff" opacity="0.95"/>';
          s += '<path d="M' + P(cx - 44, 60) + 'Q' + P(cx, 34, cx + 44, 60) + '" stroke="#1d1310" stroke-width="3.4" fill="none"/>';
        }
        s += '<path d="M152 30 l2 18 M168 30 l-2 18" stroke="#6a4434" stroke-width="2"/>';
        s += '<path d="M156 70 q 4 22, 4 40 M164 70 q -4 22, -4 40" stroke="#8a5e48" stroke-width="2" fill="none" opacity="0.6"/>';
        return s + '</svg>';
    }
    return '';
  }

  // ------------------------------------------------------------------
  // Public API
  // ------------------------------------------------------------------
  Art.mount = mount;
  Art.has = function (k) { return !!SCENES[k] && BG_KEYS.indexOf(k) >= 0; };
  Art.backgrounds = BG_KEYS.slice();
  Art.fxList = FX_KEYS.slice();
  Art.cameraList = CAMERA_KEYS.slice();
  Art.still = still;
  Art.portrait = typeof portrait === 'function' ? portrait : function () { return ''; };
  Art.detail = typeof detail === 'function' ? detail : function () { return ''; };
  Art.portraitIds = typeof PORTRAIT_IDS !== 'undefined' ? PORTRAIT_IDS.slice() : [];
  Art.moods = ['neutral', 'angry', 'smile', 'sad', 'hurt', 'shock'];
  Art.palette = PAL;
})();
