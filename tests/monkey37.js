// Soak test with random but purposeful actions: build, decorate, dig, clear, move, assign, demolish. Looks for page errors and broken state.
module.exports = async (run) => {
  await run('monkey37', 844, 390, async page => {
    await page.click('#helpGo');
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); document.addEventListener('visibilitychange', () => set('living-landscape-proto-v4', s)); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-seen', '1'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); }, require('fs').readFileSync(__dirname + '/latesave.json', 'utf8'));
    await page.reload(); await page.waitForTimeout(1500);
    let seed = Number(process.env.SEED || 7); const rnd = () => (seed = (seed * 1103515245 + 12345) & 0x7fffffff) / 0x7fffffff, ri = n => Math.floor(rnd() * n);
    const O = { timeout: 2500, force: true };
    const vis = async s => { const l = page.locator(s).first(); return (await l.count()) && await l.isVisible() ? l : null; };
    const tapIf = async s => { try { const l = await vis(s); if (l && await l.isEnabled()) { await l.click(O); return true; } } catch (e) { console.log('  tapIf timeout', s); } return false; };
    const closeSheets = async () => { for (const s of ['#wX', '#jClose', '#catalog .btn.no', '#trade .btn.no', '#shipClose', '#finGo', '#newsClose', '#helpGo']) await tapIf(s); };
    const P = async (x, z) => page.evaluate(([x, z]) => window.__game.project(x, z), [x, z]);
    const cell = () => [6 + ri(38), 5 + ri(15)];
    const onScreen = p => p && p[0] > 20 && p[0] < 824 && p[1] > 60 && p[1] < 320;
    const tapCell = async c => { const p = await P(c[0] + .5, c[1] + .5); if (onScreen(p)) await page.mouse.click(p[0], p[1]); };
    const dragCells = async (a, b) => { const p = await P(a[0] + .5, a[1] + .5), q = await P(b[0] + .5, b[1] + .5); if (!onScreen(p) || !onScreen(q)) return; await page.mouse.move(p[0], p[1]); await page.mouse.down(); for (let k = 1; k <= 5; k++) await page.mouse.move(p[0] + (q[0] - p[0]) * k / 5, p[1] + (q[1] - p[1]) * k / 5); await page.mouse.up(); };
    const mode = async m => { /* v74: «Земля» toggles, a second click would leave the earth mode */ if (await page.evaluate(m => document.querySelector('[data-mode="' + m + '"]').getAttribute('aria-pressed') === 'true', m)) return; return page.click('[data-mode="' + m + '"]', O); }, tool = t => page.click('.row.tools:not([hidden]) [data-tool="' + t + '"]', O);
    const check = async tag => { const r = await page.evaluate(() => { const g = window.__game, bad = []; ['wood', 'stone', 'food', 'planks'].forEach(k => { if (!(g[k] >= 0) || !isFinite(g[k])) bad.push(k + '=' + g[k]); });
      g.folk.forEach((f, n) => { if (!isFinite(f.x) || !isFinite(f.z) || !isFinite(f.g.position.y)) bad.push('folk' + n + ' NaN'); if (f.role >= g.buildings.length) bad.push('folk' + n + ' role ' + f.role); });
      if (g.free < 0 || g.free > g.pop) bad.push('free ' + g.free + '/' + g.pop); return { bad, s: 'w' + g.wood + ' p' + g.planks + ' s' + g.stone + ' f' + g.food + ' pop' + g.pop + ' free' + g.free + ' b' + g.buildings.length + ' decor' + g.decor().length + ' resting' + g.resting().length + ' goal' + g.goalIdx() }; }); if (r.bad.length) console.log('BROKEN at', tag, r.bad.join(', ')); return r.s; };
    const builds = ['Жилой дом', 'Дом лесорубов', 'Хижина собирателя', 'Склад', 'Ферма', 'Лесопилка', 'Каменоломня', 'Рыбацкая хижина', 'Пекарня', 'Столярная'], decors = ['Клумба', 'Фонарь', 'Скамья', 'Колодец', 'Ограда', 'Фонтан', 'Цветущее дерево', 'Собачья будка', 'Голубятня', 'Подсолнухи', 'Карусель'];
    const pickItem = async name => { await tool('place'); await page.waitForTimeout(120); const sel = '#catalog .item:has-text("' + name + '")'; let k = await vis(sel);
      for (const t of ['b', 'd']) { if (k) break; const tb = await vis('.ctab[data-tab="' + t + '"]'); if (tb) { await tb.click(O); await page.waitForTimeout(80); } k = await vis(sel); } // v46: the list has two tabs
      if (k) { await k.click(O); return true; } await closeSheets(); return false; };
    const count = {}; let fails = 0;
    for (let n = 0; n < Number(process.env.N || 150); n++) {
      const a = ri(100); let m = '';
      try {
        await page.evaluate(() => { const g = window.__game; g.cam.tx = 24; g.cam.tz = 12; g.cam.dist = 44; g.applyCam(); });
        if (a < 20) { m = 'build'; await mode('build'); if (await pickItem(builds[ri(builds.length)])) { let ok = false; for (let q = 0; q < 7 && !ok; q++) { await tapCell(cell()); await page.waitForTimeout(150); ok = await page.evaluate(() => /подходит/.test(document.getElementById('confirm').textContent)); } await tapIf(ok ? '#yesBtn' : '#noBtn'); } }
        else if (a < 34) { m = 'decor'; await mode('build'); if (await pickItem(decors[ri(decors.length)])) { await tapCell(cell()); await tapCell(cell()); } }
        else if (a < 46) { m = 'earth'; await mode('earth'); await tool(['extend', 'raise', 'lower'][ri(3)]); const c = cell(); await dragCells(c, [c[0] + ri(5) - 2, c[1] + ri(5) - 2]); if (rnd() < .8) await tapIf('#yesBtn') || await tapIf('#noBtn'); }
        else if (a < 56) { m = 'clear'; await mode('build'); await tool('clear'); const t = await page.evaluate(k => { const g = window.__game, a = []; for (let c = 0; c < g.obj.length; c++) if (g.obj[c] && g.obj[c] < 10) a.push(c); const c = a[k % a.length]; return [c % g.W, Math.floor(c / g.W)]; }, ri(1000)); await tapCell(t); }
        else if (a < 61) { m = 'demolish'; await mode('build'); await tool('clear'); const bs = await page.evaluate(() => window.__game.buildings.map(b => [b.i + .5, b.j + .5])); if (bs.length > 4) { await tapCell(bs[4 + ri(bs.length - 4)]); if (rnd() < .6) await tapIf('#yesBtn'); else await tapIf('#noBtn'); } }
        else if (a < 71) { m = 'move'; await mode('build'); await tool('move'); const d = await page.evaluate(() => window.__game.decor()); if (d.length) { const q = d[ri(d.length)]; await dragCells([q[0], q[1]], cell()); } }
        else if (a < 77) { m = 'path'; await mode('build'); await tool('path'); const c = cell(); await dragCells(c, [c[0] + ri(7) - 3, c[1] + ri(5) - 2]); }
        else if (a < 81) { m = 'bridge'; await mode('build'); await tool(rnd() < .6 ? 'bridge' : 'stair'); const c = cell(); await dragCells(c, [c[0] + ri(7) - 3, c[1] + ri(7) - 3]); if (rnd() < .7) await tapIf('#yesBtn'); else await tapIf('#noBtn'); }
        else if (a < 88) { m = 'work'; await page.click('#chipFolk', O); await page.waitForTimeout(120); const b = await page.locator('.wrow .btn:not([disabled])').all(); for (let k = 0; k < 2 && b.length; k++) { try { await b[ri(b.length)].click(O); } catch (e) {} } await tapIf('#wX'); }
        else if (a < 93) { m = 'panel'; await mode('camera'); const bs = await page.evaluate(() => window.__game.buildings.map(b => [b.i + .5, b.j + .5])); await tapCell(bs[ri(bs.length)]); for (const s of ['#pPlus', '#pMinus', '#pAct']) if (rnd() < .5) await tapIf(s); if (rnd() < .4) { const fp = await page.evaluate(k => window.__game.folkPos(k), ri(5)); if (onScreen(fp)) { await page.mouse.click(fp[0], fp[1] - 4); await tapIf('#pAct'); } } await closeSheets(); }
        else if (a < 95) { m = 'journal'; await page.click('#taskBtn', O); if (rnd() < .5) await tapIf('#jGoals'); if (rnd() < .3) await tapIf('#jGoals'); const r = rnd(); if (r < .35) await tapIf('#wShow'); else if (r < .5) await tapIf('#wSkip'); await tapIf('#jClose'); }
        else if (a < 97) { m = 'ship'; await mode('camera'); await page.evaluate(() => { const g = window.__game; g.shipNow(); g.openShip(); }); await page.waitForTimeout(150); const r = rnd(); if (r < .45) await tapIf('#shipBuy'); else if (r < .7) await tapIf('#shipGo'); await tapIf('#shipClose'); if (r < .45) { await tapCell(cell()); await tapCell(cell()); } }
        else if (a < 98) { m = 'wish'; await page.evaluate(() => window.__game.wishNow()); }
        else { m = 'sim'; await tapIf('#noBtn'); await page.evaluate(() => window.__game.sim(25)); }
        count[m] = (count[m] || 0) + 1; if (process.env.TRACE) console.log('  #' + n + ' ' + m + ' a' + a);
      } catch (e) { fails++; if (fails < 5) console.log('  fail ' + m + ' ' + String(e.message).split('\n')[0].slice(0, 160)); await closeSheets(); }
      if (n % 34 === 33) { await closeSheets(); console.log(n + 1, await check(n)); }
    }
    await closeSheets(); await tapIf('#noBtn'); await page.evaluate(() => window.__game.sim(60)); console.log('end', await check('end'), 'fails', fails, JSON.stringify(count));
    await page.screenshot({ path: '/tmp/claude-0/-home-claude/2299b5b6-fa9f-5a41-875a-30f6cf0ace19/scratchpad/monkey-end.png' });
    await page.waitForTimeout(3500); await page.reload(); await page.waitForTimeout(1500); console.log('reload', await check('reload'));
  });
};
