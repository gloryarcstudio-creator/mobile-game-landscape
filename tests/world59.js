// v59: the «Мастерская мира» changes: the «Мир» sheet and five looks of the valley, the 3x3 brush with the preview outline,
// confirm refused while a changed cell cannot be reached, layer lines and motes toggles, 8 levels
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { const pg = await run('world59-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'w59-' + nm + '-' + n + '.png', clip } : { path: SP + 'w59-' + nm + '-' + n + '.png' });
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(10); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'start:', JSON.stringify(await g(() => { const G = window.__game; return { MAXL: G.MAXL, biome: G.biome, brush: G.brush, details: G.details, shore: G.shore, motes: G.motes, contours: G.contours, btn: document.getElementById('worldBtn').textContent }; })));
    // the «Мир» button and sheet
    console.log(nm, 'HUD right:', JSON.stringify(await g(() => { const r = e => { const b = document.getElementById(e).getBoundingClientRect(); return [Math.round(b.left), Math.round(b.top), Math.round(b.right), Math.round(b.bottom)]; }; return { world: r('worldBtn'), help: r('helpBtn'), task: r('taskBtn'), folk: r('chipFolk'), vw: innerWidth }; })));
    await page.click('#worldBtn', { force: true }); await page.waitForTimeout(600); await shot('sheet');
    console.log(nm, 'sheet:', JSON.stringify(await g(() => { const c = document.querySelector('#worldSheet .card'); return { open: !document.getElementById('worldSheet').hidden, items: document.querySelectorAll('#biomeList .item').length, overflowX: c.scrollWidth - c.clientWidth, scroll: (c.scrollHeight / c.clientHeight).toFixed(2) }; })));
    const hall = await g(() => { const b = window.__game.buildings[0]; return [b.i, b.j]; });
    for (const k of (process.env.ONLYBRUSH ? [] : ['snow', 'rock', 'sand', 'jungle', 'meadow'])) {
      await g(() => { document.getElementById('worldSheet').hidden = false; }); await page.click('[data-biome="' + k + '"]', { force: true }); await page.waitForTimeout(2500);
      console.log(nm, 'biome', k, JSON.stringify(await g(() => { const G = window.__game; return { biome: G.biome, details: G.details, shore: G.shore, motes: G.motes, sheetOpen: !document.getElementById('worldSheet').hidden, btn: document.getElementById('worldBtn').textContent, toast: document.getElementById('toast').textContent.slice(0, 50) }; })));
      if (nm === 'l') { await hide(); await look(hall, 26); await page.waitForTimeout(1500); await shot('b-' + k); await look([hall[0] - 3, hall[1] - 2], 11); await page.waitForTimeout(1200); await shot('c-' + k); }
    }
    // the 3x3 brush: a tap in «Поднять» raises a 3x3 patch and the preview shows the outline, the count and the levels
    await hide(); await page.click('[data-mode="earth"]', { force: true }); await page.waitForTimeout(400); await page.click('[data-tool="raise"]', { force: true }); await page.click('#brushBtn', { force: true }); await page.waitForTimeout(300);
    console.log(nm, 'brush:', await g(() => window.__game.brush), JSON.stringify(await g(() => document.getElementById('brushBtn').textContent)), '| hint', (await g(() => document.getElementById('hint').textContent)).slice(0, 120));
    const spot = await g(() => { const G = window.__game, W = G.W, R = G.reach; let best = null, bd = 1e9; const hb = G.buildings[0];
      for (let j = 2; j < G.H - 2; j++) for (let i = 2; i < W - 2; i++) { let ok = true; const h0 = G.heights[j * W + i];
        for (let dj = -1; dj <= 1 && ok; dj++) for (let di = -1; di <= 1 && ok; di++) { const c = (j + dj) * W + i + di; if (!R[c] || Math.abs(G.heights[c] - h0) > 1 || G.earthWhy(c, 1)) ok = false; }
        if (!ok) continue; const d = Math.hypot(i - hb.i, j - hb.j); if (d < bd) { bd = d; best = [i, j]; } } return best; });
    console.log(nm, 'spot:', JSON.stringify(spot));
    if (spot) { await look(spot, 12); await page.waitForTimeout(800);
      const tap = async () => { const p = await g(q => { const G = window.__game; return G.scr(q[0] + .5, G.cellY(q[0], q[1]), q[1] + .5); }, spot); await page.mouse.move(p[0], p[1]); await page.mouse.down(); await page.waitForTimeout(80); await page.mouse.up(); await page.waitForTimeout(700); };
      await tap(); const o1 = await g(() => { const o = window.__game.op; return o ? { cells: o.cells.size, bad: o.bad, lost: o.lost, blocked: o.blocked, edges: window.__game.previewN, note: document.getElementById('note').textContent, yesDisabled: document.getElementById('yesBtn').disabled } : null; }); console.log(nm, 'one tap:', JSON.stringify(o1));
      if (nm === 'l') await shot('brush');
      await tap(); const o2 = await g(() => { const o = window.__game.op; return o ? { cells: o.cells.size, bad: o.bad, lost: o.lost, note: document.getElementById('note').textContent, yesDisabled: document.getElementById('yesBtn').disabled } : null; }); console.log(nm, 'second tap (2 levels up):', JSON.stringify(o2));
      await page.click('#yesBtn', { force: true }); await page.waitForTimeout(300); console.log(nm, 'after yes on a bad change: op still open', await g(() => !!window.__game.op), '| toast', (await g(() => document.getElementById('toast').textContent)).slice(0, 80));
      if (nm === 'l') await shot('bad');
      await g(() => window.__game.cancelOp ? window.__game.cancelOp() : document.getElementById('noBtn').click()); await page.click('#noBtn', { force: true }).catch(() => {}); await page.waitForTimeout(300);
      await tap(); await page.click('#yesBtn', { force: true }); await page.waitForTimeout(1500); console.log(nm, 'after yes on a good change: op', await g(() => !!window.__game.op), 'heights', JSON.stringify(await g(q => { const G = window.__game, L = []; for (let dj = -1; dj <= 1; dj++) for (let di = -1; di <= 1; di++) L.push(G.heights[(q[1] + dj) * 50 + q[0] + di]); return L; }, spot)));
    }
    await page.click('#brushBtn', { force: true }); await page.click('[data-mode="camera"]', { force: true }); await page.waitForTimeout(300);
    // toggles
    await page.click('#worldBtn', { force: true }); await page.waitForTimeout(300); await page.click('#contourBtn', { force: true }); await page.click('#atmoBtn', { force: true }); await page.waitForTimeout(800);
    console.log(nm, 'toggles off:', JSON.stringify(await g(() => ({ contours: window.__game.contours, motes: window.__game.motes, a: document.getElementById('atmoBtn').textContent, c: document.getElementById('contourBtn').textContent, prefs: [localStorage.getItem('living-landscape-proto-v3-atmo'), localStorage.getItem('living-landscape-proto-v3-contour'), localStorage.getItem('living-landscape-proto-v3-biome')] }))));
    if (nm === 'l') { await hide(); await look([hall[0] - 3, hall[1] - 2], 11); await page.waitForTimeout(1200); await shot('nolines'); }
    await page.click('#worldBtn', { force: true }); await page.waitForTimeout(300); await page.click('#contourBtn', { force: true }); await page.click('#atmoBtn', { force: true }); await page.click('#worldClose', { force: true }); await page.waitForTimeout(300);
    console.log(nm, 'toggles on:', JSON.stringify(await g(() => ({ contours: window.__game.contours, motes: window.__game.motes, sheet: !document.getElementById('worldSheet').hidden }))));
    // the biome survives a reload
    await g(() => window.__game.setBiome('rock')); await page.reload(); await page.waitForTimeout(6000); console.log(nm, 'after reload biome:', await g(() => window.__game.biome), await g(() => document.getElementById('worldBtn').textContent)); await g(() => window.__game.setBiome('meadow'));
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 70)); await hide();
  }); await pg.close(); }
};
