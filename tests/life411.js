// v411: the map grows south (70x100 -> 70x130): «Тёплая земля» (land 7) with a smoking hill and «Коралловый атолл» (land 8)
// under clouds, voyages 7-8, bridges from the Far land and to the atoll, old saves (70x74 and 70x100) padded; the ground is drawn in strips
const fs = require('fs'), path = require('path'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life411', 1280, 800, async (page) => { await page.evaluate(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); });
  const g = (f, a) => pg.evaluate(f, a), ok = (c, m, x) => console.log(m, c ? 'OK' : 'FAIL', x === undefined ? '' : JSON.stringify(x));
  let L = await g(() => window.__game.lands411);
  ok(L.H === 130 && L.cells[0] > 500 && L.cells[1] > 80 && L.hid7 && L.hid8 && L.caches[0] === 2 && L.caches[1] === 1, 'fresh world: two new lands under clouds', L);
  const st = await g(() => window.__game.strips411); ok(st.length === 26 && st.filter(v => v > 0).length >= 18, 'ground strips', st);
  await g(() => { const G = window.__game; for (const k of [1, 2, 3, 4, 5, 6]) G.revealLand(k, true); });
  const y7 = await g(() => window.__game.lands345.yard); ok(/из 8/.test(y7) && /самый юг:/.test(y7), 'the shipyard offers the 7th voyage', y7);
  await g(() => window.__game.revealLand(7, true)); const b7 = await g(() => window.__game.landBridge(7, true));
  const y8 = await g(() => window.__game.lands345.yard); ok(/самый юго-восток/.test(y8), 'then the 8th voyage', y8);
  await g(() => { const G = window.__game; G.revealLand(8, true); G.lift345(); }); const b8 = await g(() => window.__game.landBridge(8, true)), y9 = await g(() => window.__game.lands345.yard);
  ok(/^[1-9]/.test(b7) && / at \d+,9\d->/.test(b7) && /^[1-9]/.test(b8) && /Все новые земли/.test(y9), 'a bridge reaches the warm land from the Far land, another the atoll', [b7, b8, y9]);
  L = await g(() => window.__game.lands411); ok(L.open.every(v => v) && L.next === 0 && !L.hid7 && !L.hid8, 'all eight lands open', L);
  const view = async (n, a) => { await g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, a); await pg.waitForTimeout(2500);
    const r = await g(() => window.__game.rinfo411); await pg.screenshot({ path: SP + 'life411-' + n + '.png' }); console.log('shot', n, JSON.stringify(r)); return r; };
  await view('south', [33, 113, 66, 1.0, 0]);
  await view('volcano', [44.6, 115.4, 20, .72, .5]);
  await view('atoll', [61.5, 116, 19, .85, -.4]);
  await view('meadow', [25, 112, 24, .66, .2]);
  await view('north', [20, 16, 24, .8, 0]);
  console.log('ground tris (all strips)', await g(() => window.__game.tris));
  for (const f of ['save344.json', 'save410.json']) {
    const t = fs.readFileSync(path.join(__dirname, f), 'utf8'); await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, t); await pg.reload(); await pg.waitForTimeout(8000);
    L = await g(() => window.__game.lands411); const n = await g(() => window.__game.h.length);
    ok(n === 9100 && L.hid7 && L.hid8 && L.open[0] === 1 && L.open[3] === 1 && L.cells[0] > 500, 'old save ' + f + ' loads, new rows padded', { n, L });
  }
  await pg.close();
};
