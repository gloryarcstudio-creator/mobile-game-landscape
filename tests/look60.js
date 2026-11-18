// v60 close-ups: planing with shavings, the cart with cones, the lowered sweep, the swimmer, a net, parrots, lizards, the eagle, ptarmigans, heat lightning low over the horizon
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look60', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'worldSheet']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.getElementById('panel').hidden = true; const t = document.getElementById('toast'); if (t) t.style.display = 'none'; });
    const look = (p, d, pitch) => g(([p, d, pitch]) => { const G = window.__game; G.cam.tx = p[0] + .5; G.cam.tz = p[1] + .5; G.cam.dist = d; if (pitch) G.cam.pitch = pitch; G.applyCam(); }, [p, d, pitch]);
    const clip = (c) => ({ x: Math.max(0, Math.min(844 - 240, c[0] - 120)), y: Math.max(0, Math.min(390 - 190, c[1] - 110)), width: 240, height: 190 });
    const snap = async (n, p, dy) => { const c = await g(([p, dy]) => window.__game.scr(p[0] + .5, window.__game.cellY(Math.floor(p[0] + .5), Math.floor(p[1] + .5)) + (dy || 0), p[1] + .5), [p, dy]); await page.screenshot({ path: SP + 'l60-' + n + '.png', clip: clip(c) }); };
    await hide(); await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.sim(25); }); await page.waitForTimeout(1500); await hide();
    const spots = await g(() => { const G = window.__game, L = []; for (const k of ['workbench', 'icecart', 'shadoof']) { for (let r = 2; r <= 9; r++) { const q = G.freeInland(10 + L.length * 3, 15 - L.length, r); if (q && G.putDecor(q[0], q[1], k)) { L.push([q[0], q[1], k]); break; } } }
      const hb = G.buildings[0]; let best = null, bd = 1e9; for (let j = 1; j < G.H - 1; j++) for (let i = 1; i < G.W - 1; i++) { if (!G.reach[j * G.W + i] || !G.swimSpotAt(i, j)) continue; const d = Math.hypot(i - hb.i, j - hb.j); if (d < bd) { bd = d; best = [i, j]; } }
      if (best && G.putDecor(best[0], best[1], 'jetty')) L.push([best[0], best[1], 'jetty']); return L; });
    const at = k => spots.find(q => q[2] === k);
    await g(() => { const G = window.__game; G.restNow(74, 1); G.restNow(75, 3); G.restNow(76, 1); G.swimAlways = 1; G.restNow(32, 1); });
    for (let q = 0; q < 16; q++) { await g(() => window.__game.sim(2)); await page.waitForTimeout(300); const a = await g(() => [window.__game.benches.workers, window.__game.carts.cones, window.__game.shadoofs.users, window.__game.swim.swimmers]); if (a[0] && a[1] >= 2 && a[2] && a[3]) break; }
    await page.waitForTimeout(3000); await look(at('workbench'), 9); await page.waitForTimeout(1500); await snap('bench', at('workbench'), .3);
    await look(at('shadoof'), 9); for (let k = 0; k < 20; k++) { await page.waitForTimeout(300); const th = await g(() => window.__game.shadoofs.th[0]); if (th < -.4) break; } await snap('well-down', at('shadoof'), .5);
    for (let k = 0; k < 30; k++) { await page.waitForTimeout(300); const th = await g(() => window.__game.shadoofs.th[0]); if (th > .4) break; } await snap('well-up', at('shadoof'), .5);
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.creamKids()); await g(() => window.__game.kidSim(4)); } for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(300); const q = await g(() => window.__game.carts); if (q.kids && q.cones >= 3) break; } }
    await look(at('icecart'), 9); await page.waitForTimeout(1200); await snap('cart', at('icecart'), .4);
    { const p = await g(() => window.__game.swimXY()); if (p) { await look(p, 9); await page.waitForTimeout(600); const q = await g(() => window.__game.swimXY()); await snap('swim', q || p, -.3); } }
    { let n = 0; for (let k = 0; k < 6 && n < 2; k++) { n += await g(() => window.__game.netNow()); await g(() => window.__game.kidSim(4)); } for (let k = 0; k < 14; k++) { await g(() => window.__game.kidSim(3)); await page.waitForTimeout(300); const q = await g(() => window.__game.nets); if (q.kids) break; }
      const p = await g(() => window.__game.netXY()); if (p) { await look(p, 9); await page.waitForTimeout(800); const q = await g(() => window.__game.netXY()); await snap('net-a', q || p, .2); await page.waitForTimeout(1600); const r = await g(() => window.__game.netXY()); await snap('net-b', r || p, .2); } }
    for (const [k, kind, d, dy] of [['jungle', 'parrot', 10, 1.3], ['sand', 'lizard', 9, 0], ['snow', 'ptarmigan', 9, 0]]) {
      await g(k => window.__game.setBiome(k), k); await look(at('workbench'), 12); await page.waitForTimeout(6000);
      const p = await g(k => window.__game.lifeXY(k), kind); if (p) { await look(p, d); await page.waitForTimeout(400); const q = await g(k => window.__game.lifeXY(k), kind); await snap('life-' + kind, q || p, dy); } }
    await g(() => window.__game.setBiome('rock')); await look(at('workbench'), 30); await page.waitForTimeout(6000); await page.screenshot({ path: SP + 'l60-eagle.png' });
    await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(1500);
    await look(at('workbench'), 30, .3); await g(() => window.__game.setEve(.85)); await page.waitForTimeout(5000); await page.screenshot({ path: SP + 'l60-eve.png' }); await g(() => window.__game.heatNow()); await page.waitForTimeout(150); await page.screenshot({ path: SP + 'l60-heat.png' });
    console.log('look60', JSON.stringify(await g(() => ({ b: window.__game.benches, c: window.__game.carts, w: window.__game.shadoofs, s: window.__game.swim, n: window.__game.nets, h: window.__game.heat, l: window.__game.life60 }))));
  }); await pg.close();
};
