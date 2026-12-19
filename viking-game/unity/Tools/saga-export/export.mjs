// Step (1) of tech design 6.2: run the prototype's content files in one node:vm context with a stub
// window.Game and write every scene as plain JSON (sorted keys) to out/prototype.json.
// Function-valued conditions are replaced by their serialisable form; an unknown function fails the export.
import fs from 'node:fs';
import path from 'node:path';
import vm from 'node:vm';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const gameDir = path.resolve(here, '../../../game');
const outDir = path.join(here, 'out');

// The content files in index.html's order.
const html = fs.readFileSync(path.join(gameDir, 'index.html'), 'utf8');
const files = [...html.matchAll(/<script src="(js\/content\/[^"]+)"/g)].map(m => m[1]);
if (files.length === 0) throw new Error('no content scripts found in index.html');

const scenes = {};
const sceneFile = {};
const chapters = [];
const Game = {
  State: { ITEMS: {} },
  Runner: {},
  registerScenes(obj) {
    for (const [id, nodes] of Object.entries(obj)) {
      if (id in scenes) throw new Error('duplicate scene id ' + id);
      scenes[id] = nodes;
      sceneFile[id] = current;
    }
  },
  registerChapter(meta) { chapters.push(meta); },
};
let current = null;
const ctx = vm.createContext({ window: { Game }, console });
for (const f of files) {
  current = path.basename(f);
  vm.runInContext(fs.readFileSync(path.join(gameDir, f), 'utf8'), ctx, { filename: f });
}

// Known function shapes (tech 6.2). Threshold closures (heard(n), held(s)) keep n in the closure,
// so after the source matches, the threshold is found by probing the function with a stub result.
const squash = fn => fn.toString().replace(/\s+/g, '');
function probe(fn, key) {
  for (let k = 0; k <= 1000; k++) {
    Game.Runner.lastMiniResult = { data: { [key]: k } };
    if (fn({})) { Game.Runner.lastMiniResult = undefined; return k; }
  }
  Game.Runner.lastMiniResult = undefined;
  return null;
}
function known(fn) {
  const src = squash(fn);
  let m = src.match(/^function\((\w+)\)\{return\1\.lastHub==='hub_spring';\}$/);
  if (m) return { hubstate: ['sigtrygg_steading', 'spring'] };
  m = src.match(/^function\((\w+)\)\{return\1\.weapon==='(\w+)';\}$/);
  if (m) return { weapon: m[2] };
  // ch4.js heard(n) and ch5.js held(sec): the mini-game result's number compared with a closure threshold.
  const shapes = {
    linesHeard: "function(){varr=Game.Runner&&Game.Runner.lastMiniResult;return!!(r&&r.data&&typeofr.data.linesHeard==='number'&&r.data.linesHeard>=n);}",
    survivedSec: "function(){varr=Game.Runner&&Game.Runner.lastMiniResult;vars=(r&&r.data&&typeofr.data.survivedSec==='number')?r.data.survivedSec:0;returns>=sec;}",
  };
  for (const [key, shape] of Object.entries(shapes)) {
    if (src !== shape) continue;
    const n = probe(fn, key);
    if (n !== null) return { mini: { [key]: n } };
  }
  return null;
}

let functionsReplaced = 0;
function plain(v, where) {
  if (typeof v === 'function') {
    const k = known(v);
    if (!k) throw new Error('unknown function condition at ' + where + ':\n' + v.toString());
    functionsReplaced++;
    return k;
  }
  if (Array.isArray(v)) return v.map((x, i) => plain(x, where + '.' + i));
  if (v && typeof v === 'object') {
    const o = {};
    for (const key of Object.keys(v).sort()) if (v[key] !== undefined) o[key] = plain(v[key], where + '.' + key);
    return o;
  }
  return v;
}

// order: the scenes as registered (file order), since the scene map itself is written with sorted keys.
const out = { chapters: [], files: {}, order: Object.keys(scenes), scenes: {} };
for (const id of Object.keys(scenes).sort()) {
  out.scenes[id] = scenes[id].map((n, i) => plain(n, id + ':' + i));
  out.files[id] = sceneFile[id];
}
out.chapters = chapters.map((c, i) => plain(c, 'chapter#' + i));

fs.mkdirSync(outDir, { recursive: true });
fs.writeFileSync(path.join(outDir, 'prototype.json'), JSON.stringify(out, null, 1) + '\n');
console.log(`export: ${files.length} files, ${Object.keys(scenes).length} scenes, ${chapters.length} chapters, ` +
  `${functionsReplaced} function conditions replaced -> out/prototype.json`);
