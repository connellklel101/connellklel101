/* Engine smoke test (Node + Playwright).
 *   node tests/engine-sample.test.js [--full] [--shots=<dir>]
 * 1. validate() on the fixture returns no problems
 * 2. Debug.instant + autoChoose + autoResolve run the fixture to its end node with zero errors
 *    (for autoChoose 'first', 'last' and 'random')
 * 3. A manual run through the real UI (typewriter, choices, cutscene, hub, fallbacks, end)
 *    at desktop size, with no errors.
 * Requires Playwright (preinstalled globally: NODE_PATH=$(npm root -g)).
 */
'use strict';
const path = require('path');
const fs = require('fs');
const { chromium } = require('playwright');

const FULL = process.argv.includes('--full');
const shotArg = process.argv.find((a) => a.startsWith('--shots='));
const SHOTS = shotArg ? shotArg.slice(8) : null;
const URL = 'file://' + path.resolve(__dirname, 'engine-sample.html') + (FULL ? '?full=1' : '');

let failures = 0;
function check(cond, msg) {
  if (cond) console.log('  ok   ' + msg);
  else { failures++; console.log('  FAIL ' + msg); }
}

async function newPage(browser, opts) {
  const ctx = await browser.newContext(Object.assign({ viewport: { width: 1280, height: 720 }, deviceScaleFactor: 1 }, opts || {}));
  const page = await ctx.newPage();
  const consoleErrors = [];
  page.on('pageerror', (e) => consoleErrors.push('pageerror: ' + e.message));
  // Missing optional module files (while teammates are still writing them) are not engine errors.
  page.on('console', (m) => { if (m.type() === 'error' && !/Failed to load resource|module missing/.test(m.text())) consoleErrors.push(m.text()); });
  await page.goto(URL);
  await page.waitForFunction(() => window.Game && window.Game.UI && window.Game.UI.mode === 'title');
  return { ctx, page, consoleErrors };
}

async function autoRun(browser, choose) {
  const { ctx, page, consoleErrors } = await newPage(browser);
  const result = await page.evaluate(async (choose) => {
    const G = window.Game;
    G.Debug.autoplay({ choose: choose, resolve: 'win', seed: 7 });
    G.Runner.newGame();
    const t0 = Date.now();
    while (!G.Debug.endReached && Date.now() - t0 < 15000) await new Promise((r) => setTimeout(r, 20));
    return { end: G.Debug.endReached, errors: G.Debug.errors.slice(), mode: G.UI.mode, trace: G.Debug.trace.length,
      choices: G.state.choicesLog.length, flags: G.state.flags };
  }, choose);
  check(result.end === 'smp_end', `autoChoose=${choose}: reached end node (got ${result.end}, ${result.trace} nodes, ${result.choices} choices)`);
  check(result.errors.length === 0, `autoChoose=${choose}: zero Debug.errors ${result.errors.length ? JSON.stringify(result.errors) : ''}`);
  check(result.mode === 'end', `autoChoose=${choose}: end screen shown`);
  check(consoleErrors.length === 0, `autoChoose=${choose}: zero console errors ${consoleErrors.length ? JSON.stringify(consoleErrors) : ''}`);
  await ctx.close();
}

async function snap(page, name) {
  if (!SHOTS) return;
  fs.mkdirSync(SHOTS, { recursive: true });
  await page.screenshot({ path: path.join(SHOTS, name + '.png') });
}

async function manualRun(browser) {
  const { ctx, page, consoleErrors } = await newPage(browser);
  await snap(page, 'd01-title');
  // This run tests the runner's fallback panels for missing mini-game modules. With --full the
  // real modules are loaded (they are played in tests/playthrough.cjs), so take them away here.
  if (FULL) await page.evaluate(() => { delete window.Game.Combat; delete window.Game.ShieldWall; delete window.Game.Stealth; });
  // Instant text but real UI for everything else
  await page.evaluate(() => { window.Game.state.settings.textSpeed = 'fast'; });
  await page.click('text=New Game');
  await page.waitForSelector('.card-layer.in');
  await snap(page, 'd02-card');
  await page.click('.card-layer');
  await page.waitForSelector('.dlg:not(.hidden)');
  // Advance lines until the cutscene starts
  for (let i = 0; i < 30; i++) {
    const cs = await page.evaluate(() => window.Game.Cutscene.active);
    if (cs) break;
    await page.keyboard.press('Space');
    await page.waitForTimeout(120);
  }
  check(await page.evaluate(() => window.Game.Cutscene.active), 'cutscene started');
  await page.waitForTimeout(1800);
  await snap(page, 'd03-cutscene');
  for (let i = 0; i < 12 && await page.evaluate(() => window.Game.Cutscene.active); i++) {
    await page.mouse.click(640, 360);
    await page.waitForTimeout(700);
  }
  await page.waitForFunction(() => !window.Game.Cutscene.active, null, { timeout: 15000 });
  // Advance to the choice
  for (let i = 0; i < 10; i++) {
    if (await page.$('.choices:not(.hidden)')) break;
    await page.keyboard.press('Enter');
    await page.waitForTimeout(150);
  }
  await page.waitForSelector('.choices:not(.hidden)');
  await page.waitForTimeout(400);
  await snap(page, 'd04-choice');
  const locked = await page.$$eval('.choice.locked', (els) => els.length);
  const visibleOpts = await page.$$eval('.choice', (els) => els.length);
  check(locked === 1 && visibleOpts === 3, `choice shows 3 options with 1 locked (got ${visibleOpts}/${locked})`);
  await page.keyboard.press('2');
  await page.waitForTimeout(400);
  // HUD + journal
  await page.keyboard.press('h');
  await page.waitForTimeout(400);
  await snap(page, 'd05-hud');
  await page.keyboard.press('h');
  await page.keyboard.press('j');
  await page.waitForSelector('.panel-journal');
  await snap(page, 'd06-journal');
  await page.keyboard.press('Escape');
  // Run on to the hub
  for (let i = 0; i < 40; i++) {
    if (await page.evaluate(() => window.Game.UI.mode === 'hub')) break;
    await page.keyboard.press('Space');
    await page.waitForTimeout(120);
  }
  check(await page.evaluate(() => window.Game.UI.mode === 'hub'), 'hub reached');
  await page.waitForTimeout(500);
  await snap(page, 'd07-hub');
  await page.keyboard.press('1');
  for (let i = 0; i < 20; i++) {
    if (await page.$('.choices:not(.hidden)')) break;
    await page.keyboard.press('Space');
    await page.waitForTimeout(150);
  }
  await page.waitForTimeout(350);
  await page.keyboard.press('1');
  await page.waitForFunction(() => window.Game.UI.mode === 'hub');
  const hubCards = await page.$$eval('.hub-card', (els) => els.length);
  check(hubCards === 1, `side quest hidden after its done flag (cards left: ${hubCards})`);
  // Boar quest -> combat module missing -> fallback panel
  await page.keyboard.press('1');
  await page.waitForSelector('.mg-fallback', { timeout: 5000 });
  await snap(page, 'd08-fallback');
  await page.click('.mg-fallback .btn.primary');
  await page.waitForFunction(() => window.Game.UI.mode === 'hub');
  await page.click('.hub-continue');
  await page.waitForSelector('.confirm');
  await snap(page, 'd09-confirm');
  await page.click('.confirm .dlg-yes');
  await page.waitForSelector('.card-layer.in');
  await page.keyboard.press('Space');
  // combat / shieldwall / stealth fallbacks, then the timed choice
  for (let i = 0; i < 60; i++) {
    if (await page.evaluate(() => window.Game.UI.mode === 'end')) break;
    const fb = await page.$('.mg-fallback .btn.primary');
    if (fb) { await fb.click(); await page.waitForTimeout(150); continue; }
    if (await page.$('.choice-timer:not(.hidden)')) {
      await page.waitForTimeout(1500);
      await snap(page, 'd10-timed');
      // let the timer run out to test default
      await page.waitForFunction(() => window.Game.UI.mode === 'end' || !document.querySelector('.choice-timer:not(.hidden)') || document.querySelector('.choices.hidden'), null, { timeout: 12000 });
      continue;
    }
    await page.keyboard.press('Space');
    await page.waitForTimeout(150);
  }
  check(await page.evaluate(() => window.Game.UI.mode === 'end'), 'manual run reached the end screen');
  check(await page.evaluate(() => window.Game.state.flags.captured_by_beornoth === true), 'timed choice auto-picked the default option');
  await page.waitForTimeout(700);
  await snap(page, 'd11-end');
  const errs = await page.evaluate(() => window.Game.Debug.errors.filter((e) => !/module missing/.test(e)));
  check(errs.length === 0, 'manual run: no unexpected Debug.errors ' + (errs.length ? JSON.stringify(errs) : ''));
  check(consoleErrors.filter((e) => !/module missing/.test(e)).length === 0, 'manual run: no console errors ' + JSON.stringify(consoleErrors.filter((e) => !/module missing/.test(e))));
  // Return to title, Continue exists
  await page.click('text=Return to Title');
  await page.waitForFunction(() => window.Game.UI.mode === 'title');
  check(!!(await page.$('text=Continue')), 'Continue offered after playing');
  await ctx.close();
}


async function featureRun(browser) {
  const { ctx, page, consoleErrors } = await newPage(browser);
  // Save / load restarts from the scene start (or last checkpoint) with no doubled effects.
  const r = await page.evaluate(async () => {
    const G = window.Game;
    const wait = (ms) => new Promise((res) => setTimeout(res, ms));
    const until = async (fn, ms) => { const t = Date.now(); while (!fn() && Date.now() - t < (ms || 5000)) await wait(15); return fn(); };
    const out = {};
    G.Debug.instant = true;
    G.Debug.autoChoose = 'first';
    G.Debug.autoResolve = 'win';
    G.Debug.stopAt = 'smp_hub';
    G.Runner.start('smp_start');
    await until(() => G.UI.mode === 'hub');
    out.unlocked = G.Runner.isUnlocked('smp_prologue');
    out.lastHub = G.state.lastHub;
    // the 'save' checkpoint in smp_start was replaced by the scene-start autosave of smp_hub
    const info = G.State.saveInfo('auto');
    out.autoScene = info.meta.scene;
    out.autoIndex = info.index;
    const silverBefore = G.state.silver;
    G.Debug.autoChoose = null;
    // manual save while at the hub, change state, then load: silver must come back
    G.State.save('1');
    G.state.silver = 999;
    G.Runner.loadSlot('1');
    await until(() => G.UI.mode === 'hub');
    out.silverRestored = G.state.silver === silverBefore;
    // checkpoint resume: run smp_start until just after its save node, then load auto
    // Chapter select default state
    G.Runner.startChapter('smp_ch1');
    await until(() => G.state.scene === 'smp_fight');
    out.presetName = G.state.playerName;
    out.presetFlags = !!(G.state.flags.scar_given && G.state.flags.spared_saxon_boy);
    out.presetCodex = G.state.codex.length;
    G.Runner.stop();
    // Conditions
    G.State.reset();
    G.state.factions.kin = 12; G.state.bond.eydis = 2; G.state.flags.a = true; G.state.items.push('charter');
    const C = G.State.check;
    out.conds = [
      C({ min: { kin: 10 } }), !C({ min: { kin: 13 } }), C({ max: { army: 0 } }), C({ min: { bond_eydis: 2 } }),
      C({ flag: 'a', item: 'charter' }), !C({ notFlag: 'a' }), C({ any: [{ flag: 'zz' }, { flag: 'a' }] }),
      !C({ all: [{ flag: 'zz' }, { flag: 'a' }] }), C({ not: { flag: 'zz' } }), C((s) => s.factions.kin === 12), C(undefined)
    ].every(Boolean);
    out.tiers = [100, 75, 74, 40, 39, 10, 9, -9, -10, -39, -40, -74, -75, -100].map(G.State.tierOf).join(',');
    G.State.apply({ kin: 500, name: -50, oath: 9, silver: -1000, hp: -500, playerName: 'Ulfr' }, { silent: true });
    out.clamps = [G.state.factions.kin, G.state.name, G.state.oath, G.state.silver, G.state.hp].join(',');
    out.interp = G.State.interpolate('{player} has {silver} silver and {oath} tokens');
    out.describe = G.State.describeEffects({ kin: 10, army: -5, flag: 'x', item: 'charter' }).map((d) => d.label).join(' | ');
    out.errors = G.Debug.errors.slice();
    return out;
  });
  check(r.unlocked, 'reaching a chapter card unlocks it');
  check(r.lastHub === 'smp_hub', 'hub sets lastHub');
  check(r.autoScene === 'smp_hub' && r.autoIndex === 0, `autosave at hub scene start (${r.autoScene}@${r.autoIndex})`);
  check(r.silverRestored, 'loading a manual save restores state');
  check(r.presetName === 'Ulfr' && r.presetFlags && r.presetCodex > 5, 'chapter select default preset applied');
  check(r.conds, 'condition checks');
  check(r.tiers === 'Sworn,Sworn,Honoured,Honoured,Trusted,Trusted,Neutral,Neutral,Distrusted,Distrusted,Hostile,Hostile,Blood-Enemy,Blood-Enemy', 'tiers: ' + r.tiers);
  check(r.clamps === '100,-10,5,0,1', 'clamping: ' + r.clamps);
  check(r.interp === 'Ulfr has 0 silver and 5 tokens', 'interpolate: ' + r.interp);
  check(r.describe === 'Kin +10 | Great Army \u22125', 'describeEffects: ' + r.describe);
  check(r.errors.length === 0, 'feature run: no errors ' + JSON.stringify(r.errors));

  // Keyboard: Esc opens the menu during play, Esc closes it; skip mode fast-forwards to a choice.
  await page.evaluate(() => { const G = window.Game; G.Debug.instant = false; G.Debug.autoChoose = null; G.Debug.autoResolve = 'win'; G.Runner.start('smp_sq_a'); });
  await page.waitForSelector('.dlg:not(.hidden)');
  await page.keyboard.press('Escape');
  check(await page.evaluate(() => window.Game.UI.panelOpen() === 'menu'), 'Esc opens the menu');
  await page.keyboard.press('Escape');
  check(await page.evaluate(() => window.Game.UI.panelOpen() === null), 'Esc closes the menu');
  await page.keyboard.press('s');
  await page.waitForSelector('.choices:not(.hidden)', { timeout: 4000 });
  check(await page.evaluate(() => window.Game.UI.skip === false), 'skip stops at a choice');
  // reduce motion toggles the root class
  await page.evaluate(() => { window.Game.UI.openPanel('settings'); });
  await page.click('.panel-settings .set-row:has-text("Reduce motion") .toggle');
  const rm = await page.evaluate(() => window.Game.state.settings.reduceMotion);
  check(rm === true, 'reduce motion setting toggles');
  await page.evaluate(() => { window.Game.State.setSetting('reduceMotion', false); window.Game.UI.closePanel(); });
  check(consoleErrors.length === 0, 'feature run: no console errors ' + JSON.stringify(consoleErrors));
  await ctx.close();
}

(async () => {
  const browser = await chromium.launch();
  console.log('Engine sample test' + (FULL ? ' (full modules)' : ' (engine only)'));
  {
    const { ctx, page } = await newPage(browser);
    const problems = await page.evaluate(() => window.Game.Debug.validate());
    check(problems.length === 0, 'validate() finds no problems ' + (problems.length ? JSON.stringify(problems, null, 1) : ''));
    await ctx.close();
  }
  for (const c of ['first', 'last', 'random']) await autoRun(browser, c);
  await featureRun(browser);
  await manualRun(browser);
  await browser.close();
  console.log(failures ? `\n${failures} check(s) FAILED` : '\nAll checks passed');
  process.exit(failures ? 1 : 0);
})().catch((e) => { console.error(e); process.exit(2); });
