// v60: the workbench (planing, shavings), the ice-cream cart (umbrella, vendor, cones for residents and children), the well sweep,
// swimming from the jetty, butterfly nets, heat lightning, the life of each look of the valley; notebook 85, catalog 78
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const only = process.env.ONLY ? process.env.ONLY.split(',') : null;
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844], ['s', 667, 375]]) { if (only && !only.includes(nm)) continue; const pg = await run('life60-' + nm, w, h, async (page) => {
    await page.evaluate(s => { const set = localStorage.setItem.bind(localStorage); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); window.addEventListener('pagehide', () => set('living-landscape-proto-v4', s)); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; });
    const look = (p, d) => g(([p, d]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; G.applyCam(); }, [p, d]);
    const toast = () => g(() => document.getElementById('toast').textContent);
    const shot = (n, clip) => page.screenshot(clip ? { path: SP + 'v60-' + nm + '-' + n + '.png', clip } : { path: SP + 'v60-' + nm + '-' + n + '.png' });
    const CL = { x: 247, y: 40, width: 350, height: 280 };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    console.log(nm, 'notebook total:', JSON.stringify((await g(() => window.__game.obs)).total));
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['workbench', 'icecart', 'shadoof']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 2, 14 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } }
      const hb = G.buildings[0]; let best = null, bd = 1e9; for (let j = 1; j < G.H - 1; j++) for (let i = 1; i < G.W - 1; i++) { if (!G.reach[j * G.W + i] || !G.swimSpotAt(i, j)) continue; const d = Math.hypot(i - hb.i, j - hb.j); if (d < bd) { bd = d; best = [i, j]; } }
      if (best && G.putDecor(best[0], best[1], 'jetty')) L.push([best[0], best[1], 'jetty']); return L; });
    console.log(nm, 'placed:', JSON.stringify(spots)); const at = k => spots.find(q => q[2] === k);
    // planing, ice cream, the sweep
    console.log(nm, 'to the bench:', await g(() => window.__game.restNow(74, 1)), 'to the cart:', await g(() => window.__game.restNow(75, 3)), 'to the well:', await g(() => window.__game.restNow(76, 1)));
    { let q = null; for (let k = 0; k < 16; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(400); q = await g(() => [window.__game.benches, window.__game.carts, window.__game.shadoofs]); if (q[0].workers && q[1].vendors && q[2].users) break; }
      await page.waitForTimeout(5000); console.log(nm, 'bench:', JSON.stringify(await g(() => window.__game.benches)), '| cart:', JSON.stringify(await g(() => window.__game.carts)), '| well:', JSON.stringify(await g(() => window.__game.shadoofs)), '| toast', await toast());
      if (nm === 'l') { await look(at('workbench'), 9); await page.waitForTimeout(1500); await shot('bench', CL); await look(at('icecart'), 9); await page.waitForTimeout(1200); await shot('cart', CL); await look(at('shadoof'), 9); await page.waitForTimeout(600); await shot('well-a', CL); await page.waitForTimeout(1600); await shot('well-b', CL); } }
    // children come for ice cream
    { console.log(nm, 'more buyers:', await g(() => window.__game.restNow(75, 2))); let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.creamKids()); await g(() => window.__game.kidSim(4)); } console.log(nm, 'kids to the cart:', n);
      let q = null; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(400); q = await g(() => window.__game.carts); if (q.kids && q.cones >= 2) break; }
      await page.waitForTimeout(2000); console.log(nm, 'cart with kids:', JSON.stringify(await g(() => window.__game.carts)));
      if (nm === 'l') { await look(at('icecart'), 8); await page.waitForTimeout(1000); await shot('cream', CL); } }
    // swimming from the jetty
    if (at('jetty')) { await g(() => { window.__game.swimAlways = 1; }); console.log(nm, 'to the jetty:', await g(() => window.__game.restNow(32, 1)));
      let q = null; for (let k = 0; k < 16; k++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); q = await g(() => window.__game.swim); if (q.swimmers) break; } console.log(nm, 'swim start:', JSON.stringify(q));
      await look(at('jetty'), 9); for (let k = 0; k < 10; k++) { await page.waitForTimeout(800); q = await g(() => window.__game.swim); if (q.phase[0] >= 2) break; }
      console.log(nm, 'swim:', JSON.stringify(q), '| toast', await toast()); if (nm === 'l') { await page.waitForTimeout(1500); const p = await g(() => window.__game.swimXY()); if (p) await look(p, 8); await page.waitForTimeout(500); await shot('swim', CL); }
      for (let k = 0; k < 40; k++) { await page.waitForTimeout(1000); q = await g(() => window.__game.swim); if (!q.swimmers) break; } console.log(nm, 'swim end:', JSON.stringify(q)); await g(() => { window.__game.swimAlways = 0; }); }
    // butterfly nets
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.netNow()); await g(() => window.__game.kidSim(4)); } console.log(nm, 'kids with nets:', n);
      let q = null; for (let k = 0; k < 14; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(400); q = await g(() => window.__game.nets); if (q.kids && q.swings) break; } console.log(nm, 'nets:', JSON.stringify(q), '| toast', await toast());
      const p = await g(() => window.__game.netXY()); if (p) { await look(p, 7); await page.waitForTimeout(1200); if (nm === 'l') { await shot('net-a', CL); await page.waitForTimeout(1300); await shot('net-b', CL); } } }
    // heat lightning on a summer evening
    { await hide(); await look(at('workbench'), 26); await g(() => window.__game.setEve(.85)); await page.waitForTimeout(4000); await g(() => window.__game.heatNow()); await page.waitForTimeout(120);
      console.log(nm, 'heat:', JSON.stringify(await g(() => window.__game.heat))); if (nm === 'l') await shot('heat'); await page.waitForTimeout(6000); console.log(nm, 'heat later:', JSON.stringify(await g(() => window.__game.heat)));
      await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500); }
    // the life of each look of the valley
    for (const [k, kind] of [['jungle', 'parrot'], ['sand', 'lizard'], ['rock', 'eagle'], ['snow', 'ptarmigan']]) {
      await g(k => window.__game.setBiome(k), k); await look(at('workbench'), 14); await page.waitForTimeout(5000);
      console.log(nm, 'biome', k, JSON.stringify(await g(() => window.__game.life60)));
      if (nm === 'l') { const p = await g(k => window.__game.lifeXY(k), kind); if (p) { await look(p, kind === 'eagle' ? 22 : 8); await page.waitForTimeout(800); await shot('life-' + kind, kind === 'eagle' ? null : CL); } } }
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(3000); console.log(nm, 'meadow life:', JSON.stringify(await g(() => window.__game.life60)));
    // winter: the umbrella folds, nobody swims, shavings are covered
    { await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(6000); console.log(nm, 'winter cart:', JSON.stringify(await g(() => window.__game.carts)), '| bench', JSON.stringify(await g(() => window.__game.benches)), '| swim', JSON.stringify(await g(() => window.__game.swim)));
      if (nm === 'l') { await look(at('icecart'), 9); await page.waitForTimeout(800); await shot('winter-cart', CL); } await g(() => window.__game.setSeason(1.4)); await page.waitForTimeout(800); }
    if (nm === 'l') { for (const ty of ['workbench', 'icecart', 'shadoof']) console.log(nm, 'wish', ty, ':', await g(t => window.__game.wishNow(t), ty)); }
    // the notebook, the building list and the news
    await hide(); await page.click('#taskBtn', { force: true }); await page.waitForTimeout(500); await page.click('#jObsBtn', { force: true }); await page.waitForTimeout(500);
    console.log(nm, 'notebook:', JSON.stringify(await g(() => { const L = document.getElementById('obsList'), c = document.querySelector('#obsSh .card'); return { rows: L.querySelectorAll('.goal').length, seen: L.querySelectorAll('.goal:not(.dim)').length, overflow: c.scrollWidth - c.clientWidth }; })), JSON.stringify((await g(() => window.__game.obs)).seen.filter(k => ['workbench', 'icecream', 'shadoof', 'swim', 'net', 'heatflash', 'parrot', 'lizard', 'eagle', 'ptarmigan'].includes(k))));
    await hide();
    await page.click('[data-mode="build"]', { force: true }); await page.waitForTimeout(700); await page.click('#placeBtn', { force: true }); await page.waitForTimeout(400); await page.click('.ctab[data-tab="d"]'); await page.waitForTimeout(300);
    console.log(nm, 'catalog items', await g(() => document.querySelectorAll('#catList .item').length), 'new badges', await g(() => [...document.querySelectorAll('#catList .nwb')].map(e => e.parentElement.textContent).join(', ')));
    if (nm === 'l') { await page.waitForTimeout(1500); await g(() => { const e = [...document.querySelectorAll('#catList .item')].find(b => b.textContent.includes('Тележка с мороженым')); if (e) e.scrollIntoView({ block: 'center' }); }); await page.waitForTimeout(400); await shot('cat'); }
    await hide(); await page.click('[data-mode="camera"]', { force: true }).catch(() => {});
    await g(() => { document.getElementById('news').hidden = false; }); console.log(nm, 'news first:', (await g(() => document.querySelector('#news .list .goal span').textContent)).slice(0, 60)); await hide();
    console.log(nm, 'chron:', JSON.stringify((await g(() => window.__game.chron)).slice(-12)));
  }); await pg.close(); }
};
