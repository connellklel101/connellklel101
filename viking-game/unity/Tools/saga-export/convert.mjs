// Step (2) of tech design 6.2: out/prototype.json + PortMap.csv + SpeakerMap.csv + StageMap.csv -> .saga text.
//   node convert.mjs          writes act1/prologue.saga and act1/ch01.saga (and cutscene_stubs.json) into Assets/_Wolf/Content/Saga
//   node convert.mjs --all    converts every file into out/all/ instead (a dry run for the later chapters)
// Always writes out/grammar-strings.json (every condition and effect emitted) and out/report.txt.
// An unmapped id, an unknown node type or a statement count that does not match the input is an error.
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const here = path.dirname(fileURLToPath(import.meta.url));
const all = process.argv.includes('--all');
const sagaRoot = all ? path.join(here, 'out', 'all') : path.resolve(here, '../../Assets/_Wolf/Content/Saga');
const FILES = ['act1/prologue.saga', 'act1/ch01.saga']; // the default run's files
const PREFIX = { 'act1/prologue.saga': 'pro', 'act1/ch01.saga': 'ch01' };

const proto = JSON.parse(fs.readFileSync(path.join(here, 'out', 'prototype.json'), 'utf8'));
const errors = [];
const fail = msg => errors.push(msg);

// ---- tables ----

function readCsv(name) {
  const text = fs.readFileSync(path.join(here, name), 'utf8').replace(/^\uFEFF/, '');
  const rows = [];
  for (const line of text.split(/\r?\n/)) {
    if (!line.trim()) continue;
    const cells = [];
    let cur = '', q = false;
    for (let i = 0; i < line.length; i++) {
      const c = line[i];
      if (q) {
        if (c === '"' && line[i + 1] === '"') { cur += '"'; i++; } else if (c === '"') q = false; else cur += c;
      } else if (c === '"') q = true;
      else if (c === ',') { cells.push(cur); cur = ''; } else cur += c;
    }
    cells.push(cur);
    rows.push(cells);
  }
  const head = rows.shift();
  return rows.map(r => Object.fromEntries(head.map((h, i) => [h, r[i] ?? ''])));
}

const port = new Map(readCsv('PortMap.csv').map(r => [r.scene, r]));
const speakers = new Map(readCsv('SpeakerMap.csv').map(r => [r.who + '|' + r.name, r]));
const stage = new Map(readCsv('StageMap.csv').map(r => [r.kind + '|' + r.name, r.id]));

for (const id of proto.order) if (!port.has(id)) fail(`PortMap.csv: no row for scene ${id}`);
for (const id of port.keys()) if (!(id in proto.scenes)) fail(`PortMap.csv: scene ${id} is not in the prototype`);

function stageId(kind, name, where) {
  const id = stage.get(kind + '|' + name);
  if (id === undefined) fail(`StageMap.csv: no ${kind} row for "${name}" (${where})`);
  return id ?? name;
}

// Every stage name anywhere (cutscene shots included) must be listed, even where the stub copies it verbatim.
(function listed(v, where) {
  if (Array.isArray(v)) return v.forEach((x, i) => listed(x, where + '.' + i));
  if (!v || typeof v !== 'object') return;
  const kinds = v.t === 'ambient' || v.t === 'music' || v.t === 'sfx' ? { name: v.t } : { bg: 'bg', fx: 'fx', camera: 'camera' };
  if (!v.t) Object.assign(kinds, { ambient: 'ambient', music: 'music', sfx: 'sfx' }); // shots and configs
  for (const [key, kind] of Object.entries(kinds)) if (typeof v[key] === 'string') stageId(kind, v[key], where);
  for (const [k, x] of Object.entries(v)) if (k !== 'text' && k !== 'caption') listed(x, where + '.' + k);
})(proto.scenes, 'scenes');

// ---- text ----

const fields = new Map(); // {field} -> count
function interp(s) {
  s = s.replace(/\{player\}/g, '{playerName}');
  for (const m of s.matchAll(/\{(\w+)\}/g)) fields.set(m[1], (fields.get(m[1]) || 0) + 1);
  return s;
}
const escLine = s => interp(s).replace(/\\/g, '\\\\').replace(/\r?\n/g, '\\n');
const quote = s => '"' + escLine(s).replace(/"/g, '\\"') + '"';

// ---- conditions and effects (grammar 4.3) ----

const grammar = { conditions: [], effects: [] };
const counterKey = k => k.replace(/^(bond|trust)_/, '$1.');

function condText(c, where) {
  if (c === undefined || c === null) return null;
  const parts = [];
  for (const [k, v] of Object.entries(c)) {
    switch (k) {
      case 'flag': parts.push(v); break;
      case 'notFlag': parts.push('!' + v); break;
      case 'item': parts.push(`has(${v})`); break;
      case 'notItem': parts.push(`!has(${v})`); break;
      case 'min': for (const [n, x] of Object.entries(v)) parts.push(`${counterKey(n)} >= ${x}`); break;
      case 'max': for (const [n, x] of Object.entries(v)) parts.push(`${counterKey(n)} <= ${x}`); break;
      case 'any': parts.push('( ' + v.map(x => condText(x, where)).join(' || ') + ' )'); break;
      case 'all': parts.push('( ' + v.map(x => condText(x, where)).join(' && ') + ' )'); break;
      case 'not': parts.push('!( ' + condText(v, where) + ' )'); break;
      case 'hubstate': parts.push(`hubstate(${v[0]}) == ${v[1]}`); break;
      case 'weapon': parts.push(`weapon == ${v}`); break;
      // shortcut: the mini-game's own numbers (ch4 heard(n), ch5 held(sec)) read as names; the Saga host must supply them.
      case 'mini': for (const [n, x] of Object.entries(v)) parts.push(`mini.${n} >= ${x}`); break;
      default: fail(`unknown condition key "${k}" at ${where}`);
    }
  }
  if (parts.length === 0) fail(`empty condition at ${where}`);
  return parts.join(' && ');
}

function cond(c, where) {
  const t = condText(c, where);
  for (const bad of [' requires ', ' default', ' #ln:']) if (t.includes(bad)) fail(`condition text holds "${bad}" at ${where}`);
  grammar.conditions.push({ text: t, where });
  return t;
}

const signed = n => (n < 0 ? '-' : '+') + Math.abs(n);
const COUNTERS = ['kin', 'army', 'crown', 'church', 'folk', 'name', 'oath', 'silver', 'hp', 'xp'];

// Returns { text, comments }: comments (quest titles) go on lines above the statement.
function effects(e, where) {
  const ops = [], comments = [];
  for (const [k, v] of Object.entries(e)) {
    if (COUNTERS.includes(k)) { ops.push(`${k} ${signed(v)}`); continue; }
    switch (k) {
      case 'flag': for (const f of [].concat(v)) ops.push(`set ${f}`); break;
      case 'unflag': for (const f of [].concat(v)) ops.push(`clear ${f}`); break;
      case 'flags':
        for (const [f, x] of Object.entries(v)) {
          if (x === true) ops.push(`set ${f}`);
          else if (x === false) ops.push(`clear ${f}`);
          else if (typeof x === 'number') ops.push(`set ${f} = ${x}`);
          else if (typeof x === 'string') ops.push(`set ${f} = ${quote(x)}`);
          else fail(`flag ${f} has value ${JSON.stringify(x)} at ${where}`);
        }
        break;
      case 'item': for (const x of [].concat(v)) ops.push(`give ${x}`); break;
      case 'removeItem': for (const x of [].concat(v)) ops.push(`take ${x}`); break;
      case 'bond': case 'trust':
        for (const [who, n] of Object.entries(v)) ops.push(`${k}.${who} ${signed(n)}`);
        break;
      case 'codex': for (const x of [].concat(v)) ops.push(`codex ${x}`); break; // a string or a list of ids
      case 'quest':
        if (v.title) {
          comments.push(`// quest ${v.id}: ${v.title}`);
          if (extras.quests[v.id] !== undefined && extras.quests[v.id] !== v.title) fail(`quest ${v.id} has two titles at ${where}`);
          extras.quests[v.id] = v.title;
        }
        ops.push(`quest ${v.id} ${v.status}` + (v.text ? ' ' + quote(v.text) : ''));
        break;
      case 'playerName': case 'playerAge': case 'weapon': ops.push(`${k} ${v}`); break;
      default: fail(`unknown effect key "${k}" at ${where}`);
    }
  }
  const text = ops.join('; ');
  if (text.includes('}')) fail(`effect text holds "}" at ${where}`);
  grammar.effects.push({ text, where });
  return { text, comments };
}

// ---- statements ----

const countIn = {}, countOut = {};
const bump = (m, k, n = 1) => { m[k] = (m[k] || 0) + n; };

const report = { cross: [], hubs: [], dropped: [], hoisted: [] };
const stubs = [];
// Player-facing text the Saga grammar has no slot for, kept by id for the defs and String Tables (QuestDef title,
// ChapterDef card, the choice view's hint): quest id -> title, chapter id -> card text, option #ln id -> hint.
const extras = { quests: {}, chapters: {}, hints: {} };
const RESULT = { success: 'win' }; // stealth's success is the encounter's win (tech 6.3)

class FileWriter {
  constructor(file) {
    this.file = file;
    this.prefix = PREFIX[file] || path.basename(file, '.saga');
    this.n = 0;
    this.cs = 0;
    this.lines = [];
  }
  ln() { return `#ln:${this.prefix}_${String(++this.n).padStart(4, '0')}`; }
  csLn() { return `${this.prefix}_cs_${String(++this.cs).padStart(4, '0')}`; } // cutscene shots' spoken lines (tech 5.8 DialogueLineTrack)
  put(depth, text) { this.lines.push('    '.repeat(depth) + text); }
}

const TERMINAL = ['goto', 'hub', 'end'];
function terminal(nodes) {
  const n = nodes && nodes[nodes.length - 1];
  if (!n) return false;
  if (TERMINAL.includes(n.t)) return true;
  if (n.t === 'choice') return n.options.every(o => o.goto || terminal(o.then));
  if (n.t === 'if') return terminal(n.then) && terminal(n.else);
  return false;
}
// The goto on the last path of a final choice or if/else whose every path jumps away, or null.
function findHoist(n) {
  if (!n) return null;
  if (n.t === 'goto') return { scene: n.scene, skip: n, kind: 'goto' };
  if (n.t === 'choice' && terminal([n])) {
    const o = n.options[n.options.length - 1];
    return o.goto ? { scene: o.goto, skip: o, kind: 'option goto' } : findHoist(o.then[o.then.length - 1]);
  }
  if (n.t === 'if' && terminal([n])) return findHoist(n.else[n.else.length - 1]);
  return null;
}

function convertScene(w, id) {
  const seq = port.get(id).sequence;
  const base = seq.replace(/^dlg_/, '');
  const ctx = { w, id, seq, base, cutscenes: 0, saves: 0, encounters: new Map() };
  w.put(0, `=== ${seq}`);
  const nodes = proto.scenes[id];
  const last = nodes[nodes.length - 1];
  // A scene may end with a choice or an if/else whose every path jumps away. The Saga contract wants a jump last, so
  // the last path's goto is moved after it: every other path leaves first, so the meaning is the same.
  const hoist = ['goto', 'hub', 'end'].includes(last && last.t) ? null : findHoist(last);
  if (hoist) {
    ctx.hoist = hoist.skip;
    report.hoisted.push(`${id}: the final ${last.t}'s last goto ${hoist.scene} moved after it`);
  } else if (!last || !['goto', 'hub', 'end'].includes(last.t)) fail(`${id} falls off its end (last node: ${last && last.t})`);
  block(ctx, nodes, 0, id + ':', hubSeason(id));
  if (hoist) { goto(ctx, hoist.scene, 0, id + ':hoisted', hubSeason(id)); bump(countOut, hoist.kind); }
  w.put(0, '');
}

// The hub state an '@hub' goto returns to: winter unless the scene or the branch says spring (ENGINE 6, tech 6.3).
const hubSeason = id => (id.startsWith('hub_s_') || id === 'hub_spring' ? 'spring' : 'winter');
const isSpring = c => c && Object.keys(c).length === 1 && c.hubstate && c.hubstate.join(':') === 'sigtrygg_steading:spring';

function block(ctx, nodes, depth, where, season) {
  nodes.forEach((n, i) => node(ctx, n, depth, where + i, season));
}

function node(ctx, n, d, where, season) {
  const w = ctx.w;
  const out = () => bump(countOut, n.t);
  switch (n.t) {
    case 'say': {
      const sp = speakers.get(n.who + '|' + (n.name || ''));
      if (!sp) { fail(`SpeakerMap.csv: no row for who=${n.who} name="${n.name || ''}" (${where})`); return; }
      const keys = [];
      if (n.mood) keys.push(`mood=${n.mood}`);
      if (n.lang) keys.push(`lang=${n.lang}`);
      if (sp.display) keys.push(`name=${quote(sp.display)}`);
      if (n.text.includes(' #ln:') || !n.text.trim()) fail(`bad line text at ${where}`);
      w.put(d, `${sp.id}${keys.length ? '(' + keys.join(', ') + ')' : ''}: ${escLine(n.text)} ${w.ln()}`);
      return out();
    }
    case 'think': w.put(d, `think: ${escLine(n.text)} ${w.ln()}`); return out();
    case 'narrate': w.put(d, `[stage: ${escLine(n.text)}]`); return out();
    case 'bg': {
      const place = stageId('bg', n.bg, where);
      const parts = place ? [`place=${place}`] : []; // an empty StageMap id: a backdrop with no bible place (at sea, on the march)
      if (place !== n.bg) parts.push(`look=${n.bg}`);
      if (n.fx) parts.push(`fx=${stageId('fx', n.fx, where)}`);
      if (n.camera) parts.push(`cam=${stageId('camera', n.camera, where)}`);
      w.put(d, `[stage: ${parts.join(', ')}]`);
      return out();
    }
    case 'ambient': w.put(d, `[amb: ${stageId('ambient', n.name, where)}]`); return out();
    case 'music': w.put(d, `[music: ${stageId('music', n.name, where)}]`); return out();
    case 'sfx': w.put(d, `[sfx: ${stageId('sfx', n.name, where)}]`); return out();
    case 'wait': report.dropped.push(`${where} wait ${n.ms} ms`); return;
    case 'effects': {
      const e = effects(n.effects, where);
      e.comments.forEach(c => w.put(d, c));
      w.put(d, `{ ${e.text} }`);
      return out();
    }
    case 'save': w.put(d, `checkpoint ${ctx.base}_cp${++ctx.saves}`); return out();
    case 'goto': if (n === ctx.hoist) return; goto(ctx, n.scene, d, where, season); return out();
    case 'if': return branch(ctx, n, d, where, season);
    case 'choice': {
      const head = ['choice'];
      if (n.prompt) head.push(quote(n.prompt));
      if (n.timer) head.push(`timer=${n.timer}`);
      if (n.timer && n.options.filter(o => o.default).length !== 1) fail(`timed choice without exactly one default at ${where}`);
      w.put(d, head.join(' ') + ':');
      n.options.forEach((o, j) => option(ctx, o, d + 1, `${where}.options.${j}`, season));
      return out();
    }
    case 'cutscene': {
      const csId = `cs_${ctx.base}_${++ctx.cutscenes}`;
      stubs.push({ id: csId, sequence: ctx.seq, shots: n.shots.map((sh, k) => shotLine(ctx, sh, `${where}.shots.${k}`)) });
      w.put(d, `cutscene ${csId}`);
      return out();
    }
    case 'chapter': {
      const chapterId = ctx.base.replace(/_start$/, '');
      extras.chapters[chapterId] = { act: n.act, title: n.title, subtitle: n.subtitle || '', year: String(n.year || '') };
      w.put(d, `// ${n.act}${n.subtitle ? ' · ' + n.subtitle : ''}`);
      let s = `chapter ${chapterId} ${quote(n.title)}`;
      if (n.place) s += ` place=${stageId('place', n.place, where)}`;
      const year = n.year && String(n.year).match(/\d+/);
      if (year) s += ` year=${year[0]}`;
      w.put(d, s);
      return out();
    }
    case 'combat': case 'stealth': case 'shieldwall': return encounter(ctx, n, d, where, season);
    case 'hub': {
      const [place, state] = stageId('hub', n.id, where).split(':');
      for (const o of n.options) w.put(d, `// hub option: ${o.tag ? '[' + o.tag + '] ' : ''}${o.text} -> ${seqOf(o.scene, where)}` +
        (o.if ? ` if ${cond(o.if, where + '.hub.' + o.scene)}` : '') + (o.done ? ` (done: ${o.done})` : ''));
      w.put(d, `// continue: ${n.continue.text} -> ${seqOf(n.continue.scene, where)}`);
      w.put(d, `hub ${place} state=${state}`);
      return out();
    }
    case 'end': {
      const act = ctx.w.file.split('/')[0];
      w.put(d, `// end screen: ${n.title}`);
      for (const s of n.summary || []) w.put(d, `// summary${s.if ? ' if ' + cond(s.if, where + '.summary') : ''}: ${s.text}`);
      if (n.next) w.put(d, `// next: ${n.next.title}`);
      w.put(d, `end ${act}`);
      return out();
    }
    default: fail(`unknown node type "${n.t}" at ${where}`);
  }
}

// A shot that speaks gets a line id and the bible speaker (SpeakerMap), as a say node does; captions stay as they are.
function shotLine(ctx, sh, where) {
  if (typeof sh.text !== 'string' || !sh.who) return sh;
  const sp = speakers.get(sh.who + '|' + (sh.name || ''));
  if (!sp) { fail(`SpeakerMap.csv: no row for who=${sh.who} name="${sh.name || ''}" (${where})`); return sh; }
  const out = { ...sh, who: sp.id, text: interp(sh.text), ln: ctx.w.csLn() };
  if (sp.display) out.name = sp.display; else delete out.name;
  if (out.closeup && out.closeup.id === sh.who) out.closeup = { ...out.closeup, id: sp.id };
  return out;
}

function seqOf(scene, where) {
  const p = port.get(scene);
  if (!p) { fail(`goto to unknown scene ${scene} at ${where}`); return scene; }
  return p.sequence;
}

function goto(ctx, scene, d, where, season) {
  if (scene === '@hub') {
    ctx.w.put(d, `hub sigtrygg_steading state=${season}`);
    report.hubs.push(`${where} '@hub' -> hub sigtrygg_steading state=${season}`);
    return;
  }
  const seq = seqOf(scene, where);
  const target = port.get(scene);
  if (target && target.file !== ctx.w.file) report.cross.push(`${ctx.w.file} ${where} -> ${seq} (${target.file})`);
  ctx.w.put(d, `goto ${seq}`);
}

function branch(ctx, n, d, where, season) {
  let head = 'if', cur = n, at = where;
  for (;;) {
    bump(countOut, 'if');
    const spring = isSpring(cur.cond);
    if (!cur.then.length) {
      // shortcut: an empty then-block is written as the negated condition; never happens in Act I.
      ctx.w.put(d, `${head} !( ${cond(cur.cond, at)} ):`);
      block(ctx, cur.else || [], d + 1, at + '.else.', spring ? 'winter' : season);
      return;
    }
    ctx.w.put(d, `${head} ${cond(cur.cond, at)}:`);
    block(ctx, cur.then, d + 1, at + '.then.', spring ? 'spring' : season);
    const els = cur.else || [];
    if (els.length === 1 && els[0].t === 'if' && els[0].then.length) { head = 'elif'; cur = els[0]; at += '.else.0'; continue; }
    if (els.some(x => x !== ctx.hoist)) {
      ctx.w.put(d, 'else:');
      block(ctx, els, d + 1, at + '.else.', spring ? 'winter' : season);
    }
    return;
  }
}

function option(ctx, o, d, where, season) {
  const w = ctx.w;
  if (o.hint) w.put(d, `// hint: ${o.hint}`);
  const parts = [`-> ${quote(o.text)}`];
  if (o.effects && Object.keys(o.effects).length) {
    const e = effects(o.effects, where);
    e.comments.forEach(c => w.put(d, c));
    parts.push(`{ ${e.text} }`);
  }
  if (o.if) parts.push(`if ${cond(o.if, where + '.if')}`);
  if (o.requires) parts.push(`requires ${cond(o.requires, where + '.requires')} ${quote(o.requiresText || '')}`);
  if (o.default) parts.push('default');
  for (const k of Object.keys(o)) if (!['text', 'effects', 'if', 'requires', 'requiresText', 'default', 'hint', 'then', 'goto'].includes(k)) fail(`unknown option field "${k}" at ${where}`);
  const ln = w.ln();
  if (o.hint) extras.hints[ln.slice(4)] = o.hint;
  parts.push(ln);
  w.put(d, parts.join(' '));
  bump(countOut, 'option');
  if (o.then) block(ctx, o.then, d + 1, where + '.then.', season);
  if (o.goto && o !== ctx.hoist) { goto(ctx, o.goto, d + 1, where + '.goto', season); bump(countOut, 'option goto'); }
}

function encounter(ctx, n, d, where, season) {
  const c = n.config || {};
  let kind = n.t, id;
  const kv = [];
  if (n.t === 'combat') {
    if (c.mode === 'holmgang') kind = 'holmgang'; else kv.push(`mode=${c.mode}`);
    const key = c.title || '';
    if (!ctx.encounters.has(key)) ctx.encounters.set(key, `enc_${ctx.base}` + (ctx.encounters.size ? `_${ctx.encounters.size + 1}` : ''));
    id = ctx.encounters.get(key);
    if (c.enemies) kv.push(`enemies=${c.enemies.map(e => (typeof e === 'string' ? e : e.id)).join(',')}`);
  } else {
    id = stageId('mission', c.mission, where);
    kv.push(`mission=${c.mission}`);
  }
  if (c.allies) {
    const allies = Array.isArray(c.allies) ? c.allies : Object.keys(c.allies).filter(k => c.allies[k]);
    if (allies.length) kv.push(`allies=${allies.join(',')}`);
  }
  if (c.loseMode) kv.push(`lose=${c.loseMode}`);
  if (c.allowYield) kv.push('yield=true');
  if (c.firstBlood) kv.push('firstblood=true');
  if (c.shields) kv.push(`shields=${c.shields}`);
  if (c.tutorial) kv.push('tutorial=true');
  if (c.armour) kv.push(`armour=${c.armour}`);
  if (c.bg) {
    const place = stageId('bg', c.bg, where); // as a [stage] bg: the bible place, the backdrop as look=
    if (place) kv.push(`place=${place}`);
    if (place !== c.bg) kv.push(`look=${c.bg}`);
  }
  for (const k of Object.keys(c)) if (!['mode', 'enemies', 'allies', 'loseMode', 'allowYield', 'firstBlood', 'shields', 'tutorial', 'armour', 'mission', 'bg', 'title', 'lines'].includes(k)) fail(`unknown ${n.t} config "${k}" at ${where}`);
  for (const p of kv) if (/\s/.test(p)) fail(`encounter value with a space: ${p} at ${where}`);

  const w = ctx.w;
  if (c.title) w.put(d, `// ${c.title}`);
  const named = (c.enemies || []).filter(e => typeof e === 'object' && e.name);
  if (named.length) w.put(d, `// enemies: ${named.map(e => `${e.id} "${e.name}"`).join(', ')}`);
  for (const l of c.lines || []) w.put(d, `// overheard ${l.who}${l.lang ? '(' + l.lang + ')' : ''}: ${l.text}`);
  const results = Object.entries(n.branches || {}).filter(([, b]) => b.length);
  if (!results.length) fail(`encounter with no result blocks at ${where}`);
  w.put(d, `encounter ${kind} ${id}${kv.length ? ' ' + kv.join(' ') : ''}:`);
  for (const [r, nodes] of results) {
    w.put(d + 1, `${RESULT[r] || r}:`);
    block(ctx, nodes, d + 2, `${where}.branches.${r}.`, season);
  }
  for (const [r, b] of Object.entries(n.branches || {})) if (!b.length) report.dropped.push(`${where} empty ${r} branch`);
  bump(countOut, n.t);
}

// ---- run ----

const byFile = new Map();
for (const id of proto.order) {
  const f = port.get(id)?.file;
  if (!f) continue;
  if (!byFile.has(f)) byFile.set(f, []);
  byFile.get(f).push(id);
}
const files = all ? [...byFile.keys()] : FILES;
const summary = [];
const inFiles = new Set(files.flatMap(f => byFile.get(f) || []));
// Count the prototype nodes of the scenes converted in this run.
(function count(nodes) {
  for (const n of nodes) {
    bump(countIn, n.t);
    if (n.t === 'choice') { bump(countIn, 'option', n.options.length); bump(countIn, 'option goto', n.options.filter(o => o.goto).length); }
    if (n.t === 'cutscene') bump(countIn, 'shot', n.shots.length);
    for (const sub of [n.then, n.else, ...(n.options || []).map(o => o.then), ...Object.values(n.branches || {})]) if (sub) count(sub);
  }
})([...inFiles].flatMap(id => proto.scenes[id]));

const written = [];
for (const f of files) {
  const ids = byFile.get(f) || [];
  if (!ids.length) { fail(`no scenes for ${f}`); continue; }
  const w = new FileWriter(f);
  w.put(0, `// ${f}: converted from the prototype by Tools/saga-export/convert.mjs. After the first conversion this file is the source (tech 6.2).`);
  w.put(0, '');
  for (const id of ids) convertScene(w, id);
  summary.push(`${f}: ${ids.length} sequences, ${w.n} line ids, ${w.cs} cutscene line ids`);
  written.push([path.join(sagaRoot, f), w.lines.join('\n').replace(/\n+$/, '\n')]);
}
bump(countOut, 'shot', stubs.reduce((s, c) => s + c.shots.length, 0));

// Nothing silently dropped: every node type in must come out as as many statements (wait is dropped on purpose).
const counts = [];
for (const k of [...new Set([...Object.keys(countIn), ...Object.keys(countOut)])].sort()) {
  const a = countIn[k] || 0, b = countOut[k] || 0;
  counts.push(`${k.padEnd(12)} in ${String(a).padStart(5)}  out ${String(b).padStart(5)}`);
  if (k !== 'wait' && a !== b) fail(`count mismatch for ${k}: ${a} in, ${b} out`);
}

const lineIds = new Set();
const shotIds = stubs.flatMap(c => c.shots.filter(sh => sh.ln).map(sh => sh.ln));
for (const id of [...written.flatMap(([, text]) => [...text.matchAll(/#ln:(\w+)/g)].map(m => m[1])), ...shotIds]) {
  if (lineIds.has(id)) fail(`duplicate line id ${id}`);
  lineIds.add(id);
}

const outDir = path.join(here, 'out');
fs.mkdirSync(outDir, { recursive: true });
fs.writeFileSync(path.join(outDir, 'grammar-strings.json'), JSON.stringify(grammar, null, 1) + '\n');
const rep = [
  `convert ${all ? '--all' : ''} -> ${path.relative(path.join(here, '../..'), sagaRoot)}`,
  ...summary, '', 'node counts (in = prototype nodes, out = statements):', ...counts, '',
  `cutscene stubs: ${stubs.length}, spoken shot lines: ${shotIds.length}`,
  `text extras: ${Object.keys(extras.quests).length} quest titles, ${Object.keys(extras.chapters).length} chapter cards, ${Object.keys(extras.hints).length} hints`,
  `conditions: ${grammar.conditions.length}, effects: ${grammar.effects.length}`, '',
  `text fields: ${[...fields].map(([f, n]) => `{${f}} x${n}`).join(', ') || 'none'}`, '',
  `cross-file gotos (${report.cross.length}):`, ...report.cross, '',
  `'@hub' gotos (${report.hubs.length}):`, ...report.hubs, '',
  `dropped (${report.dropped.length}):`, ...report.dropped, '',
  `choices ending a sequence (${report.hoisted.length}):`, ...report.hoisted, '',
  `errors (${errors.length}):`, ...errors, '',
].join('\n');
fs.writeFileSync(path.join(outDir, all ? 'report-all.txt' : 'report.txt'), rep);

if (errors.length) {
  console.error(errors.slice(0, 40).join('\n') + (errors.length > 40 ? `\n... ${errors.length - 40} more` : ''));
  console.error(`convert: ${errors.length} error(s); nothing written`);
  process.exit(1);
}
for (const [p, text] of written) {
  fs.mkdirSync(path.dirname(p), { recursive: true });
  fs.writeFileSync(p, text);
}
const stubPath = path.join(sagaRoot, all ? 'cutscene_stubs.json' : 'act1/cutscene_stubs.json');
fs.mkdirSync(path.dirname(stubPath), { recursive: true });
fs.writeFileSync(stubPath, JSON.stringify(stubs, null, 1) + '\n');
fs.writeFileSync(path.join(path.dirname(stubPath), 'text_extras.json'), JSON.stringify(extras, null, 1) + '\n');
console.log(rep);
