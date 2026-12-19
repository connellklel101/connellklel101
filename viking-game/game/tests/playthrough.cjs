#!/usr/bin/env node
/* The Wolf of Two Bloods: full-game integration test.
 *
 * Run from anywhere:   node viking-game/game/tests/playthrough.cjs [options]
 *
 * Options:
 *   --runs=N        number of seeded random playthroughs (default 40, minimum 40 for a full pass)
 *   --seed=N        first seed (default 1001)
 *   --only=a,b      run only these parts: validate,random,directed,coverage,save,chapters
 *   --verbose       print every run
 *
 * Parts (all must pass; the process exits 1 on any failure):
 *   (a) validate   Game.Debug.validate() must return no problems; the validator must also
 *                  catch a set of deliberately broken scenes (so it cannot silently go lax).
 *   (b) random     N seeded random playthroughs New Game -> act1_end with Debug.instant,
 *                  autoChoose 'random' (seeded) and a per-mini-game random autoResolve among
 *                  that mini-game's valid results. Fails on any Debug.errors entry, console
 *                  error, page error, or a run that does not reach act1_end within the budget.
 *   (c) directed   playthroughs that start at each hub with prepared states and visit every
 *                  option of every hub (so every side quest), then play on to act1_end.
 *   (d) coverage   visited scene ids vs all registered scenes; lists unvisited scenes.
 *   (e) save       autosave -> reload page -> Continue restores the scene and state; a manual
 *                  slot save made through the in-game menu loads back the same way.
 *   (f) chapters   Chapter Select starts every chapter (Begin and Your choices) and each one
 *                  plays through to act1_end.
 */
'use strict';
const path = require('path');
const { chromium } = require('playwright');

const GAME = path.resolve(__dirname, '..', 'index.html');
const URL = 'file://' + GAME;

const args = process.argv.slice(2);
function opt(name, dflt) {
  const a = args.find(x => x.startsWith('--' + name + '='));
  return a ? a.split('=')[1] : dflt;
}
const RUNS = Math.max(1, parseInt(opt('runs', '40'), 10));
const SEED0 = parseInt(opt('seed', '1001'), 10);
const ONLY = opt('only', '') ? opt('only', '').split(',') : null;
const VERBOSE = args.includes('--verbose');
const NODE_BUDGET = 40000;       // nodes per playthrough before it counts as stuck
const TIME_BUDGET = 120000;      // ms per playthrough

const failures = [];
const visitedAll = {};
let runCount = 0;

function want(part) { return !ONLY || ONLY.includes(part); }
function fail(where, msg) {
  failures.push(where + ': ' + msg);
  console.log('  FAIL ' + where + ': ' + msg);
}
function log(s) { console.log(s); }

/* ------------------------------------------------------------------ page helpers */
async function openPage(browser, opts) {
  opts = opts || {};
  const ctx = opts.context || await browser.newContext({
    viewport: opts.viewport || { width: 1280, height: 720 },
    deviceScaleFactor: 1,
    hasTouch: !!opts.hasTouch
  });
  const page = await ctx.newPage();
  const consoleErrors = [];
  page.on('console', m => { if (m.type() === 'error') consoleErrors.push(m.text()); });
  page.on('pageerror', e => consoleErrors.push('pageerror: ' + (e && e.message)));
  await page.goto(URL + (opts.query || ''));
  await page.waitForFunction(() => window.Game && Game.Runner && Game.UI && Game.UI.layers &&
    Game.UI.layers.title && !Game.UI.layers.title.classList.contains('hidden'), null, { timeout: 15000 });
  return { page, ctx, consoleErrors, ownContext: !opts.context };
}
async function closePage(h) {
  await h.page.close().catch(() => {});
  if (h.ownContext) await h.ctx.close().catch(() => {});
}

/* Installs the automation in the page. setup: { seed, choose: 'random'|'first'|'last'|'hubs',
 * resolve: 'random'|<result> }. 'hubs' = at every hub take the first option not yet taken this
 * run (continue last), everywhere else choose at random. Hub picks are logged. */
async function installAuto(page, setup) {
  await page.evaluate((s) => {
    const D = Game.Debug;
    D.errors.length = 0;
    D.trace.length = 0;
    D.visited = {};
    D.endReached = null;
    D.instant = true;
    D.seed(s.seed);
    window.__hubPicks = [];
    window.__miniLog = [];
    const isHubScene = () => {
      const ns = Game.Scenes[Game.state.scene] || [];
      return ns.some(n => n && n.t === 'hub');
    };
    const rnd = (n) => Math.floor(Game.util.rng() * n);
    D.autoChoose = function (options, avail) {
      const atHub = isHubScene() && options.length && options.every(o => o && typeof o.scene === 'string');
      let pick;
      if (atHub) {
        // avail is ordered: fresh options first, continue last (the UI guarantees this)
        if (s.choose === 'hubs' || s.choose === 'first') pick = avail[0];
        else if (s.choose === 'last') pick = avail[avail.length - 1];
        else pick = avail[rnd(avail.length)];
        window.__hubPicks.push(Game.state.scene + '>' + options[pick].scene);
        return pick;
      }
      if (s.choose === 'first') return avail[0];
      if (s.choose === 'last') return avail[avail.length - 1];
      return avail[rnd(avail.length)];
    };
    D.autoResolve = function (type, config, valid) {
      let r;
      if (s.resolve === 'random') r = valid[rnd(valid.length)];
      else r = valid.indexOf(s.resolve) >= 0 ? s.resolve : valid[0];
      window.__miniLog.push(type + ':' + (config.mission || (config.enemies || []).map(e => e.id || e).join('+')) + '=' + r);
      return r;
    };
  }, setup);
}

/* Waits until the act1_end screen is up (or an error / budget overrun) and checks the run. */
async function finishRun(h, label, startCount) {
  const { page, consoleErrors } = h;
  const t0 = Date.now();
  let outcome = null;
  while (Date.now() - t0 < TIME_BUDGET) {
    outcome = await page.evaluate((start) => ({
      end: Game.Debug.endReached,
      errors: Game.Debug.errors.slice(),
      nodes: Game.Debug.nodeCount - start,
      scene: Game.state.scene,
      running: Game.Runner.running,
      endShown: !Game.UI.layers.end.classList.contains('hidden') && !!Game.UI.layers.end.querySelector('.end-title'),
      title: !Game.UI.layers.title.classList.contains('hidden')
    }), startCount);
    if (outcome.errors.length || outcome.nodes > NODE_BUDGET) break;
    if (outcome.end && outcome.endShown) break;
    if (outcome.title && !outcome.running && (outcome.nodes > 0 || Date.now() - t0 > 10000)) break;
    await page.waitForTimeout(40);
  }
  const visited = await page.evaluate(() => Object.assign({}, Game.Debug.visited));
  Object.keys(visited).forEach(k => { visitedAll[k] = (visitedAll[k] || 0) + visited[k]; });
  const extra = await page.evaluate(() => ({ hubPicks: window.__hubPicks || [], mini: window.__miniLog || [], flags: Object.keys(Game.state.flags).filter(f => Game.state.flags[f]) }));
  runCount++;
  let ok = true;
  if (outcome.errors.length) { fail(label, 'Debug.errors: ' + outcome.errors.slice(0, 5).join(' | ')); ok = false; }
  if (consoleErrors.length) { fail(label, 'console errors: ' + consoleErrors.slice(0, 5).join(' | ')); ok = false; }
  if (outcome.nodes > NODE_BUDGET) { fail(label, 'node budget exceeded (' + outcome.nodes + ' nodes) at scene ' + outcome.scene); ok = false; }
  if (ok && !(outcome.end === 'act1_end' && outcome.endShown)) {
    fail(label, 'did not reach the act1_end screen (stopped in ' + outcome.scene + ', end=' + outcome.end + ', title=' + outcome.title + ')');
    ok = false;
  }
  if (VERBOSE || !ok) log('  ' + (ok ? 'ok  ' : 'BAD ') + label + ' | ' + outcome.nodes + ' nodes, ' + Object.keys(visited).length + ' scenes | ' + extra.mini.join(' '));
  return { ok, visited, outcome, extra };
}

/* ------------------------------------------------------------------ (a) validate */
async function partValidate(browser) {
  log('\n(a) Static validation');
  const h = await openPage(browser);
  const res = await h.page.evaluate(() => ({ problems: Game.Debug.validate(), lint: Game.Debug.lint, scenes: Object.keys(Game.Scenes).length, warnings: Game.Debug.warnings }));
  log('  ' + res.scenes + ' scenes registered; validate() -> ' + res.problems.length + ' problem(s)');
  res.problems.forEach(p => fail('validate', p));
  res.warnings.forEach(w => fail('registration', w));
  if (res.lint.length) log('  lint notes (heuristic, not failures): ' + res.lint.length);

  // The validator must catch broken content. Each case registers one bad scene and must
  // produce a problem mentioning the given text.
  const cases = await h.page.evaluate(() => {
    const ok = [{ t: 'goto', scene: 'pro_start' }];
    const C = [
      ['unknown node type', [{ t: 'sayy', who: 'eydis', text: 'x' }].concat(ok), 'unknown node type'],
      ['missing goto target', [{ t: 'goto', scene: 'no_such_scene' }], 'does not exist'],
      ['missing choice target', [{ t: 'choice', options: [{ text: 'a', goto: 'nowhere_x' }] }], 'does not exist'],
      ['missing hub target', [{ t: 'hub', id: 'zz_bad', title: 'x', text: 'x', bg: 'black', options: [{ text: 'a', scene: 'nope_x' }], continue: { text: 'c', scene: 'pro_start' } }], 'does not exist'],
      ['unknown bg', [{ t: 'bg', bg: 'moon_base' }].concat(ok), 'unknown bg'],
      ['unknown speaker', [{ t: 'say', who: 'gandalf', text: 'x' }].concat(ok), 'unknown speaker'],
      ['unknown effects key', [{ t: 'effects', effects: { kinn: 5 } }].concat(ok), 'unknown effects key'],
      ['unknown condition key', [{ t: 'if', cond: { flagg: 'x' }, then: [] }].concat(ok), 'unknown condition key'],
      ['falls off the end', [{ t: 'narrate', text: 'x' }], 'without goto/hub/end'],
      ['branch falls off', [{ t: 'choice', options: [{ text: 'a', goto: 'pro_start' }, { text: 'b', then: [{ t: 'narrate', text: 'x' }] }] }], 'without goto/hub/end'],
      ['typo in option field', [{ t: 'choice', options: [{ text: 'a', efects: { kin: 1 }, goto: 'pro_start' }] }], 'unknown option field'],
      ['unknown sfx', [{ t: 'sfx', name: 'kazoo' }].concat(ok), 'unknown sfx'],
      ['unknown item', [{ t: 'effects', effects: { item: 'laser_sword' } }].concat(ok), 'ITEMS'],
      ['unknown mission', [{ t: 'stealth', config: { mission: 'moon' }, branches: {} }].concat(ok), 'unknown stealth mission'],
      ['unknown enemy', [{ t: 'combat', config: { mode: 'duel', enemies: ['dragon'] }, branches: {} }].concat(ok), 'combat roster'],
      ['flag read never set', [{ t: 'if', cond: { flag: 'zz_never_set_flag' }, then: [] }].concat(ok), 'never set'],
      ['unprefixed new flag', [{ t: 'effects', effects: { flag: 'random_flag' } }].concat(ok), 'file-prefixed'],
      ['timed choice without default', [{ t: 'choice', timer: 5, options: [{ text: 'a', goto: 'pro_start' }] }], 'no default'],
      ['unknown branch', [{ t: 'shieldwall', config: { mission: 'training' }, branches: { victory: ok } }].concat(ok), 'unknown branch']
    ];
    const out = [];
    C.forEach(([name, nodes, expect], i) => {
      const id = 'zz_validator_case_' + i;
      Game.Scenes[id] = nodes;
      const probs = Game.Debug.validate().filter(p => p.indexOf(id) === 0 || p.indexOf('zz_') >= 0);
      delete Game.Scenes[id];
      out.push({ name, caught: probs.some(p => p.indexOf(expect) >= 0), probs: probs.slice(0, 3) });
    });
    return out;
  });
  cases.forEach(c => {
    if (!c.caught) fail('validator self-test', 'did not catch "' + c.name + '" (got: ' + c.probs.join(' | ') + ')');
  });
  log('  validator self-test: ' + cases.filter(c => c.caught).length + '/' + cases.length + ' broken cases caught');
  if (h.consoleErrors.length) fail('validate', 'console errors on boot: ' + h.consoleErrors.join(' | '));
  await closePage(h);
}

/* ------------------------------------------------------------------ (b) random runs */
async function partRandom(browser) {
  log('\n(b) ' + RUNS + ' seeded random playthroughs (New Game -> act1_end)');
  let passed = 0;
  const miniSeen = {};
  for (let i = 0; i < RUNS; i++) {
    const seed = SEED0 + i;
    const h = await openPage(browser);
    await installAuto(h.page, { seed, choose: 'random', resolve: 'random' });
    // New Game through the real title button.
    const start = await h.page.evaluate(() => Game.Debug.nodeCount);
    await h.page.click('.title-btn:has-text("New Game")');
    const r = await finishRun(h, 'random seed ' + seed, start);
    r.extra.mini.forEach(m => { miniSeen[m] = (miniSeen[m] || 0) + 1; });
    if (r.ok) passed++;
    await closePage(h);
  }
  log('  ' + passed + '/' + RUNS + ' random runs reached act1_end cleanly');
  log('  mini-game results seen: ' + Object.keys(miniSeen).length + ' distinct (mission/enemy=result)');
  return miniSeen;
}

/* ------------------------------------------------------------------ (c) directed runs */
/* Each variant prepares the state a hub would see and starts at the hub. 'hubs' choose mode
 * takes every hub option once before continuing; the run then plays on to act1_end. */
const VARIANTS = [
  // hub_winter: before Chapter 2 (presets for chapters 1)
  { label: 'winter, Bjarki dead, rich', hub: 'hub_winter', upto: 1,
    fx: { silver: 80, flags: { bjarki_dead: true, ch1_took_bjarki_axe: true }, item: 'bjarki_axe', bond: { eydis: 3 } } },
  { label: 'winter, Bjarki spared, poor', hub: 'hub_winter', upto: 1,
    fx: { silver: -100, flags: { bjarki_spared: true, thor_hammer_given: true }, item: 'thor_hammer' } },
  { label: 'winter, Bjarki dead, poor, folk low', hub: 'hub_winter', upto: 1,
    fx: { silver: -100, folk: -40, kin: 40, flags: { bjarki_dead: true } } },
  { label: 'winter, lost to Bjarki', hub: 'hub_winter', upto: 1,
    fx: { flags: { lost_to_bjarki: true, yielded_to_bjarki: true }, army: 20 } },
  // hub_spring: before Chapter 4 (presets for chapters 1-3)
  { label: 'spring, Cenwulf freed, monks freed, Bjarki dead', hub: 'hub_spring', upto: 3,
    fx: { silver: 80, flags: { bjarki_dead: true, bjarki_spared: false } } },
  { label: 'spring, Cenwulf sold, monastery burned', hub: 'hub_spring', upto: 3,
    fx: { silver: -100, folk: -50, flags: { cenwulf_freed: false, cenwulf_sold: true, monks_freed: false, monastery_burned: true, met_cenwulf: true }, trust: { wynstan: -4 } } },
  { label: 'spring, Cenwulf bought, Wynstan thrall', hub: 'hub_spring', upto: 3,
    fx: { silver: 60, flags: { cenwulf_freed: false, cenwulf_bought: true, monks_freed: false, wynstan_thrall: true, met_cenwulf: true }, trust: { wynstan: 4 } } },
  { label: 'spring, never met Cenwulf', hub: 'hub_spring', upto: 3,
    fx: { flags: { met_cenwulf: false, cenwulf_freed: false, cenwulf_sold: true, sq_thrall_helped: true } } },
  { label: 'spring, after winter quests', hub: 'hub_spring', upto: 3,
    fx: { flags: { sq_thrall_done: true, sq_thrall_helped: true, sq_odin_done: true, horse_sacrificed: true, sq_boar_done: true, eydis_romance: true }, item: ['raven_feather', 'boar_tusk'] } }
];

async function partDirected(browser) {
  log('\n(c) Directed playthroughs: every option of every hub');
  const h0 = await openPage(browser);
  const hubInfo = await h0.page.evaluate(() => {
    const out = {};
    Object.keys(Game.Scenes).forEach(id => {
      (Game.Scenes[id] || []).forEach(n => {
        if (n && n.t === 'hub') out[id] = { options: n.options.map(o => o.scene), cont: n.continue.scene };
      });
    });
    return out;
  });
  await closePage(h0);
  const picked = {};
  const modes = [['hubs', 'random'], ['hubs', 'win'], ['hubs', 'lose'], ['hubs', 'caught'], ['hubs', 'partial'], ['last', 'random'], ['first', 'random']];
  let n = 0, passed = 0;
  for (const v of VARIANTS) {
    for (let m = 0; m < modes.length; m++) {
      const [choose, resolve] = modes[m];
      const seed = 5000 + n * 7;
      n++;
      const h = await openPage(browser);
      await installAuto(h.page, { seed, choose, resolve });
      const start = await h.page.evaluate((v) => {
        Game.State.reset();
        for (let k = 1; k <= v.upto; k++) if (Game.Runner.PRESETS[k]) Game.State.apply(Game.Runner.PRESETS[k], { silent: true });
        Game.State.apply(v.fx, { silent: true });
        const c = Game.Debug.nodeCount;
        Game.Runner.start(v.hub);
        return c;
      }, v);
      const r = await finishRun(h, 'directed [' + v.label + '] ' + choose + '/' + resolve, start);
      r.extra.hubPicks.forEach(p => { picked[p] = true; });
      if (r.ok) passed++;
      await closePage(h);
    }
  }
  log('  ' + passed + '/' + n + ' directed runs reached act1_end cleanly');
  // Every option of every hub must have been taken at least once, and the continue button too.
  let total = 0, got = 0;
  Object.keys(hubInfo).forEach(hub => {
    hubInfo[hub].options.concat([hubInfo[hub].cont]).forEach(sc => {
      total++;
      if (picked[hub + '>' + sc]) got++;
      else fail('directed', 'hub option ' + hub + ' -> ' + sc + ' was never picked');
    });
  });
  log('  hub options picked: ' + got + '/' + total);
  // Every side quest must have finished (its done flag) in at least one run: checked via visits.
}

/* ------------------------------------------------------------------ (d) coverage */
async function partCoverage(browser) {
  log('\n(d) Scene coverage');
  const h = await openPage(browser);
  const all = await h.page.evaluate(() => Object.keys(Game.Scenes).sort());
  await closePage(h);
  const unvisited = all.filter(id => !visitedAll[id]);
  log('  visited ' + (all.length - unvisited.length) + '/' + all.length + ' registered scenes over ' + runCount + ' runs');
  if (unvisited.length) {
    log('  unvisited: ' + unvisited.join(', '));
    fail('coverage', unvisited.length + ' scene(s) never visited');
  }
}

/* ------------------------------------------------------------------ (e) save / reload */
function pickState(s) {
  return {
    scene: s.scene, playerName: s.playerName, playerAge: s.playerAge, factions: s.factions, name: s.name,
    oath: s.oath, silver: s.silver, hp: s.hp, weapon: s.weapon, flags: s.flags, items: s.items,
    bond: s.bond, trust: s.trust, codex: s.codex, quests: s.quests, lastHub: s.lastHub
  };
}
/* Clicks through cutscenes and title cards until a dialogue line, a choice or a hub is up. */
function diff(a, b) {
  return Object.keys(Object.assign({}, a, b)).filter(k => JSON.stringify(a[k]) !== JSON.stringify(b[k]))
    .map(k => k + ': ' + JSON.stringify(a[k]).slice(0, 120) + ' vs ' + JSON.stringify(b[k]).slice(0, 120)).join('; ');
}
async function waitForLine(page, timeout) {
  const t0 = Date.now();
  while (Date.now() - t0 < (timeout || 20000)) {
    const st = await page.evaluate(() => {
      const vis = (s) => { const e = document.querySelector(s); return !!e && !e.classList.contains('hidden'); };
      return {
        line: vis('.dlg') && document.querySelector('.dlg .dlg-text').textContent.length > 0,
        choice: vis('.choices'), hub: vis('.hub-layer'), cut: vis('.cutscene-layer'), card: vis('.card-layer')
      };
    });
    if (st.line || st.choice || st.hub) return;
    if (st.cut) await page.click('.cutscene-layer', { force: true }).catch(() => {});
    else if (st.card) await page.click('.card-layer', { force: true }).catch(() => {});
    await page.waitForTimeout(120);
  }
  throw new Error('no dialogue line, choice or hub appeared');
}
async function partSave(browser) {
  log('\n(e) Save -> reload -> continue');
  const ctx = await browser.newContext({ viewport: { width: 1280, height: 720 }, deviceScaleFactor: 1 });
  try {
    // 1. Play automatically into the middle of Chapter 2, then hand control back.
    const STOP = 'ch2_chapel';
    let h = await openPage(browser, { context: ctx });
    await installAuto(h.page, { seed: 4242, choose: 'first', resolve: 'win' });
    await h.page.evaluate((stop) => { Game.Debug.stopAt = stop; Game.Runner.newGame(); }, STOP);
    await h.page.waitForFunction((stop) => Game.state.scene === stop && !Game.Debug.instant, STOP, { timeout: 60000 });
    await waitForLine(h.page);
    const expected = await h.page.evaluate(() => {
      const rp = Game.Runner.resumePoint;
      return { snap: rp.snapshot, live: JSON.parse(JSON.stringify(Game.state)), at: Game.Runner.current.index, index: rp.index, chapter: Game.Runner.chapterFor(Game.state.scene).id };
    });
    if (expected.chapter !== 'ch2') fail('save', 'stop scene is not in chapter 2 (' + expected.chapter + ')');
    // Advance a few lines by clicking, so the live state is mid-scene.
    for (let i = 0; i < 6; i++) {
      const choicesUp = await h.page.evaluate(() => !document.querySelector('.choices').classList.contains('hidden'));
      if (choicesUp) break;
      await h.page.click('.dlg', { force: true });
      await h.page.waitForTimeout(60);
      await h.page.click('.dlg', { force: true });
      await h.page.waitForTimeout(60);
    }
    const midIndex = await h.page.evaluate(() => Game.Runner.current.index);
    if (!(midIndex > 0)) fail('save', 'did not advance inside the scene (index ' + midIndex + ')');

    // 2. Manual save into slot 1 through the in-game menu (Esc -> Save -> Slot 1).
    await h.page.keyboard.press('Escape');
    await h.page.click('.menu-btn:has-text("Save")');
    await h.page.click('.slot:has-text("Slot 1")');
    await h.page.waitForTimeout(200);
    const slotOk = await h.page.evaluate(() => Game.State.hasSave('1'));
    if (!slotOk) fail('save', 'slot 1 was not written by the menu');
    await h.page.keyboard.press('Escape');
    await h.page.waitForTimeout(100);
    if (h.consoleErrors.length) fail('save', 'console errors before reload: ' + h.consoleErrors.join(' | '));

    // 3. Reload the page and Continue from the title screen.
    await h.page.reload();
    await h.page.waitForFunction(() => window.Game && Game.UI && Game.UI.layers && !Game.UI.layers.title.classList.contains('hidden'));
    const hasCont = await h.page.$('.title-btn:has-text("Continue")');
    if (!hasCont) fail('save', 'no Continue button after reload');
    else {
      await hasCont.click();
      await h.page.waitForFunction((stop) => Game.state.scene === stop && Game.Runner.running, STOP, { timeout: 10000 });
      await waitForLine(h.page);
      const after = await h.page.evaluate(() => ({ state: Game.state, snap: Game.Runner.resumePoint.snapshot, current: Game.Runner.current, errors: Game.Debug.errors }));
      // The restored scene-start state must equal the saved one, and the live state at the
      // first line must equal the live state the first time round (effects not doubled).
      const a = JSON.stringify(pickState(after.snap)), e = JSON.stringify(pickState(expected.snap));
      if (a !== e) fail('save', 'scene-start state after Continue differs from the saved one: ' + diff(pickState(after.snap), pickState(expected.snap)));
      if (after.current.index === expected.at) {
        const la = JSON.stringify(pickState(after.state)), le = JSON.stringify(pickState(expected.live));
        if (la !== le) fail('save', 'live state at the first line differs after Continue: ' + diff(pickState(after.state), pickState(expected.live)));
      } else fail('save', 'first line after Continue is at node ' + after.current.index + ', the first time it was ' + expected.at);
      if (after.current.scene !== STOP) fail('save', 'Continue resumed in ' + after.current.scene);
      if (after.errors.length) fail('save', 'errors after Continue: ' + after.errors.join(' | '));
      log('  Continue after reload -> ' + after.current.scene + ' @' + after.current.index + ' (state matches: ' + (a === e) + ')');
    }

    // 4. Load slot 1 through Menu -> Load.
    await h.page.keyboard.press('Escape');
    await h.page.click('.menu-btn:has-text("Load")');
    await h.page.click('.slot:has-text("Slot 1")');
    await h.page.waitForTimeout(300);
    // Loading may ask for confirmation.
    const yes = await h.page.$('.dlg-yes');
    if (yes) { await yes.click(); await h.page.waitForTimeout(300); }
    await waitForLine(h.page);
    const loaded = await h.page.evaluate(() => ({ snap: Game.Runner.resumePoint.snapshot, current: Game.Runner.current }));
    if (loaded.current.scene !== STOP) fail('save', 'slot 1 load resumed in ' + loaded.current.scene);
    if (JSON.stringify(pickState(loaded.snap)) !== JSON.stringify(pickState(expected.snap))) fail('save', 'slot 1 state differs from the saved scene-start state: ' + diff(pickState(loaded.snap), pickState(expected.snap)));
    else log('  Load slot 1 -> ' + loaded.current.scene + ' (state matches)');

    // 5. A hub autosave resumes at the hub.
    await installAuto(h.page, { seed: 99, choose: 'first', resolve: 'win' });
    await h.page.evaluate(() => { Game.Debug.stopAt = 'hub_winter'; Game.Runner.startChapter('ch1'); });
    await h.page.waitForFunction(() => Game.state.scene === 'hub_winter' && !Game.UI.layers.hub.classList.contains('hidden'), null, { timeout: 60000 });
    const hubState = await h.page.evaluate(() => JSON.stringify(Game.state.factions) + Game.state.silver);
    await h.page.reload();
    await h.page.waitForFunction(() => window.Game && Game.UI && Game.UI.layers && !Game.UI.layers.title.classList.contains('hidden'));
    await h.page.click('.title-btn:has-text("Continue")');
    await h.page.waitForFunction(() => Game.state.scene === 'hub_winter' && !Game.UI.layers.hub.classList.contains('hidden'), null, { timeout: 10000 });
    const hubAfter = await h.page.evaluate(() => JSON.stringify(Game.state.factions) + Game.state.silver);
    if (hubAfter !== hubState) fail('save', 'hub state differs after reload');
    else log('  Continue after reload at a hub -> hub_winter (state matches)');
    const errs = await h.page.evaluate(() => Game.Debug.errors);
    if (errs.length) fail('save', 'Debug.errors: ' + errs.join(' | '));
    if (h.consoleErrors.length) fail('save', 'console errors: ' + h.consoleErrors.join(' | '));
    await h.page.close();
  } finally {
    await ctx.close();
  }
}

/* ------------------------------------------------------------------ (f) chapter select */
async function partChapters(browser) {
  log('\n(f) Chapter select');
  const ctx = await browser.newContext({ viewport: { width: 1280, height: 720 }, deviceScaleFactor: 1 });
  try {
    // Fresh profile: only the first chapter is open.
    let h = await openPage(browser, { context: ctx });
    await h.page.click('.title-btn:has-text("Chapter Select")');
    await h.page.waitForSelector('.chap-list');
    const fresh = await h.page.evaluate(() => Array.from(document.querySelectorAll('.chap')).map(r => !r.classList.contains('locked')));
    if (!(fresh[0] && fresh.slice(1).every(x => !x))) fail('chapters', 'fresh profile should unlock only the first chapter, got ' + JSON.stringify(fresh));
    await h.page.keyboard.press('Escape');
    // Unlock everything by playing once (chapter cards unlock their chapter).
    await installAuto(h.page, { seed: 77, choose: 'random', resolve: 'random' });
    let start = await h.page.evaluate(() => Game.Debug.nodeCount);
    await h.page.click('.title-btn:has-text("New Game")');
    await finishRun(h, 'unlock run', start);
    const chapters = await h.page.evaluate(() => Game.Chapters.map(c => ({ id: c.id, start: c.start, number: c.number, open: Game.Runner.isUnlocked(c.id), snap: Game.Runner.hasSnapshot(c.id) })));
    chapters.forEach(c => { if (!c.open) fail('chapters', c.id + ' is still locked after a full playthrough'); });
    await closePage(h);

    for (const c of chapters) {
      for (const mode of ['Begin', 'Your choices']) {
        if (mode === 'Your choices' && !(c.snap && c.number)) continue;
        h = await openPage(browser, { context: ctx });
        await installAuto(h.page, { seed: 300 + c.number, choose: 'random', resolve: 'random' });
        await h.page.click('.title-btn:has-text("Chapter Select")');
        await h.page.waitForSelector('.chap-list');
        const rows = await h.page.$$('.chap');
        const idx = chapters.indexOf(c);
        const btn = await rows[idx].$('button:has-text("' + mode + '")');
        if (!btn) { fail('chapters', c.id + ': no "' + mode + '" button'); await closePage(h); continue; }
        // Record the first scene entered.
        await h.page.evaluate(() => { window.__firstScene = null; const D = Game.Debug; const v = {}; D.visited = new Proxy(v, { set(t, k, val) { if (!window.__firstScene) window.__firstScene = k; t[k] = val; return true; } }); });
        start = await h.page.evaluate(() => Game.Debug.nodeCount);
        await btn.click();
        const r = await finishRun(h, 'chapter ' + c.id + ' (' + mode + ')', start);
        const first = await h.page.evaluate(() => window.__firstScene);
        if (first !== c.start) fail('chapters', c.id + ' (' + mode + ') started in ' + first + ', expected ' + c.start);
        if (r.ok && first === c.start) log('  ' + c.id + ' (' + mode + '): starts at ' + first + ', plays to act1_end');
        await closePage(h);
      }
    }
  } finally {
    await ctx.close();
  }
}

/* ------------------------------------------------------------------ main */
(async () => {
  const t0 = Date.now();
  const browser = await chromium.launch();
  try {
    if (want('validate')) await partValidate(browser);
    if (want('random')) await partRandom(browser);
    if (want('directed')) await partDirected(browser);
    if (want('save')) await partSave(browser);
    if (want('chapters')) await partChapters(browser);
    if (want('coverage') && runCount) await partCoverage(browser);
  } catch (e) {
    fail('harness', e && e.stack || String(e));
  } finally {
    await browser.close();
  }
  const secs = ((Date.now() - t0) / 1000).toFixed(1);
  log('\n' + (failures.length ? 'FAILED: ' + failures.length + ' problem(s)' : 'PASSED') + ' (' + runCount + ' playthroughs, ' + secs + 's)');
  process.exit(failures.length ? 1 : 0);
})();
