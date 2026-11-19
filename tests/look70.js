// v70 close-ups (DPR=2): the travellers at the inn's table, the evening fiddle, the inn at night, travellers walking from the pier,
// the stable with the horse in the paddock and the parked cart, the loaded cart on the road, the stable in winter; then a reload
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave.json', 'utf8');
  const pg = await run('look70', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(9000);
    const g = (f, a) => page.evaluate(f, a);
    const hide = () => g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'snap', 'catalog', 'obsSh', 'chron', 'worldSheet', 'ship']) { const e = document.getElementById(id); if (e) e.hidden = true; } document.body.classList.add('photo'); });
    const look = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
    const shot = n => page.screenshot({ path: SP + 'look70-' + n + '.png' });
    await g(() => { const G = window.__game; G.setSeason(0.4); G.setEve(0); G.weather('clear', 999); [1, 2, 3].forEach(k => G.revealLand(k, true)); });
    const br = await g(() => window.__game.landBridge(1)); const m = br.match(/at (\d+),(\d+)->(\d+),(\d+)/); if (m) await g(a => window.__game.bridgeTo(...a), m.slice(1).map(Number)); await g(() => window.__game.sim(3));
    const place = (kind, x0, z0) => g(([kind, x0, z0]) => { const G = window.__game; G.give(80, 80, 80, 0);
      for (let r = 2; r < 22; r++) for (let j = Math.round(z0) - r; j <= Math.round(z0) + r; j++) for (let i = Math.round(x0) - r; i <= Math.round(x0) + r; i++) { if (Math.max(Math.abs(i - x0), Math.abs(j - z0)) < r - 1) continue; if (G.buildAt(kind, i, j)) return [i, j]; } return null; }, [kind, x0, z0]);
    const pi = await place('inn', 17, 30); await g(() => { window.__game.finishB('inn'); window.__game.sim(1); });
    const ps = await place('stable', 23, 26); await g(() => { window.__game.finishB('stable'); window.__game.sim(1); });
    console.log('inn at', pi, '| stable at', ps); if (!pi || !ps) return;
    const ix = pi[0] + 1, iz = pi[1] + 1, sx = ps[0] + 1, sz = ps[1] + 1;
    await g(() => { window.__game.festEnd(); window.__game.innSpawn(); window.__game.life70(3); window.__game.innSpawn(); window.__game.life70(12); });
    await hide(); await page.waitForTimeout(800);
    await look(ix, iz + .4, 5.5, .2, .42); await page.waitForTimeout(1500); await shot('inn-day'); console.log('day:', JSON.stringify(await g(() => window.__game.inn70)));
    await look(ix + .6, iz + .2, 9, -.7, .5); await page.waitForTimeout(1200); await shot('inn-side');
    await g(() => window.__game.setEve(.55)); await page.waitForTimeout(2500); await g(() => { window.__game.innTuneNow(); window.__game.life70(.5); });
    await look(ix - .45, iz - .2, 3.2, .15, .35); await page.waitForTimeout(1500); await shot('fiddle'); console.log('evening:', JSON.stringify(await g(() => window.__game.inn70)));
    await g(() => window.__game.setEve(.95)); await page.waitForTimeout(2500); await g(() => window.__game.life70(12)); await look(ix + .5, iz + .3, 10, .35, .45); await page.waitForTimeout(2500); await shot('inn-night'); console.log('night:', JSON.stringify(await g(() => window.__game.inn70)));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(2500); await g(() => window.__game.life70(25));
    // the stable: the horse in the paddock, the cart parked in the yard
    await look(sx, sz + .5, 7, .35, .5); await page.waitForTimeout(1500); await shot('stable'); console.log('stable:', JSON.stringify(await g(() => window.__game.stable70)));
    await look(sx, sz, 8, 3.0, .45); await page.waitForTimeout(1200); await shot('stable-back');
    // the loaded cart on its way to a construction site
    const ph = await place('house', sx + 6, sz + 3); console.log('house site at', ph);
    for (let q = 0; q < 30; q++) { const c = await g(() => window.__game.stable70); if (c.cart === 'home') break; await g(() => window.__game.life70(2)); }
    await g(() => { window.__game.cartGo(); window.__game.life70(3.2); }); const c = await g(() => window.__game.stable70); console.log('cart:', JSON.stringify(c));
    await look(c.xz[0], c.xz[1], 4.5, .6, .4); await page.waitForTimeout(1200); await shot('cart-road');
    // travellers walking from the pier
    await g(() => window.__game.shipNow()); await g(() => window.__game.life70(16)); const q = await g(() => window.__game.gst70); const wk = q.find(x => x[2] === 'go' && !x[6]);
    if (wk) { await look(wk[0], wk[1], 4.5, .5, .45); await page.waitForTimeout(1200); await shot('travellers'); } console.log('travellers:', JSON.stringify(q));
    // winter at the stable and the inn
    await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(1500); await look((ix + sx) / 2, (iz + sz) / 2 + .5, 11, .3, .5); await page.waitForTimeout(2500); await shot('winter');
    // a reload: travellers come out of the inn again
    await g(() => window.__game.save()); await page.reload(); await page.waitForTimeout(6000);
    await g(() => { const G = window.__game; G.setEve(0); G.weather('clear', 999); }); await page.waitForTimeout(9000);
    console.log('after reload:', JSON.stringify(await g(() => window.__game.inn70)), JSON.stringify(await g(() => window.__game.gst70)), '| fps-ish time', await g(() => window.__game.eve));
  }); await pg.close();
};
