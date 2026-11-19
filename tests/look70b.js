// v70: picture sequence of the stable's cart leaving the yard, standing at a construction site, turning round and coming home
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look70b', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship', 'wishBox', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.body.classList.add('photo'); });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    await g(() => { const G = window.__game; G.setSeason(0.4); G.setEve(0); G.weather('clear', 999); [1, 2, 3].forEach(k => G.revealLand(k, true)); });
    const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) await g(a => window.__game.bridgeTo(...a), m.slice(1).map(Number)); await g(() => window.__game.sim(3));
    const place = (kind, x0, z0) => g(([kind, x0, z0]) => { const G = window.__game; G.give(80, 80, 80, 0);
      for (let r = 2; r < 22; r++) for (let j = Math.round(z0) - r; j <= Math.round(z0) + r; j++) for (let i = Math.round(x0) - r; i <= Math.round(x0) + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r - 1) continue; if (G.buildAt(kind, i, j)) return [i, j]; } return null; }, [kind, x0, z0]);
    const ps = await place('stable', 23, 26); await g(() => { const G = window.__game; G.finishB('stable'); G.sim(1); G.festEnd(); }); if (!ps) return;
    const sx = ps[0] + 1, sz = ps[1] + 1; const ph = await place('house', sx - 6, sz + 4); console.log('stable', ps, 'house', ph);
    await hide(); await look(sx + .3, sz + 1.2, 6.5, .35, .55); await page.waitForTimeout(1500);
    let n = 0; const snap = async (tag) => { await page.waitForTimeout(500); await page.screenshot({ path: SP + 'look70b-' + String(n++).padStart(2, '0') + '-' + tag + '.png' }); };
    await snap('home'); await g(() => window.__game.cartGo());
    for (let q = 0; q < 7; q++) { await g(() => window.__game.life70(.6)); const c = await g(() => window.__game.stable70); await snap('out-' + c.cart + (c.pv ? '-pivot' : '')); }
    for (let q = 0; q < 40; q++) { const c = await g(() => window.__game.stable70); if (c.cart === 'site') break; await g(() => window.__game.life70(.5)); }
    const c = await g(() => window.__game.stable70); await look(c.xz[0], c.xz[1], 5, .5, .5); await snap('site'); console.log('site', JSON.stringify(c));
    await g(() => { for (let q = 0; q < 400; q++) { const c = window.__game.stable70; if (c.cart === 'go') break; window.__game.life70(.1); } });
    for (let q = 0; q < 4; q++) { await g(() => window.__game.life70(.45)); const c = await g(() => window.__game.stable70); await snap('turn-' + c.cart + (c.pv ? '-pivot' : '')); }
    await g(() => { for (let q = 0; q < 400; q++) { const c = window.__game.stable70; const p = c.p; if (Math.hypot(c.xz[0] - p[0], c.xz[1] - p[1]) < 4.2) break; window.__game.life70(.1); } });
    await look(sx + .3, sz + 1.2, 6.5, .35, .55);
    for (let q = 0; q < 8; q++) { await g(() => window.__game.life70(.6)); const c = await g(() => window.__game.stable70); await snap('back-' + c.cart + (c.pv ? '-pivot' : '')); }
    console.log('end', JSON.stringify(await g(() => window.__game.stable70)));
  }); await pg.close();
};
