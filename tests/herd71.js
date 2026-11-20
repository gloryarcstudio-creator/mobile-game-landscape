// v71: the wisent herd keeps together (members route round obstacles), animals step off a cell that gets covered, the cranes find a lakeside spot
const fs = require('fs');
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  const pg = await run('herd71', 844, 390, async (page) => {
    await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
    await page.reload(); await page.waitForTimeout(6000);
    const g = (f, a) => page.evaluate(f, a);
    await g(() => { const G = window.__game; G.setSeason(0.4); G.setEve(0); G.weather('clear', 99999); G.revealLand(4, true); G.give(500, 500, 500, 500); G.cam.tx = 30; G.cam.tz = 54; G.cam.dist = 20; G.applyCam(); });
    await page.waitForTimeout(3000);
    let stacked = 0, worst = 0, farRun = 0, farMax = 0, chunks = 0, moves0 = (await g(() => window.__game.life71)).moves;
    for (let q = 0; q < 120; q++) {
      const L = await g(() => { const G = window.__game; G.life71sim(10); G.cam.tx = 30; G.cam.tz = 54; return G.life71; });
      if (!L.xz.length) { console.log('no herd at', q); continue; }
      chunks++; const [lx, lz] = L.xz[0]; let far = 0;
      for (let a = 0; a < L.xz.length; a++) for (let b = a + 1; b < L.xz.length; b++) if (Math.hypot(L.xz[a][0] - L.xz[b][0], L.xz[a][1] - L.xz[b][1]) < .2) stacked++;
      for (let k = 1; k < L.xz.length; k++) { const d = Math.hypot(L.xz[k][0] - lx, L.xz[k][1] - lz); worst = Math.max(worst, d); if (d > 3) far = 1; }
      farRun = far ? farRun + 10 : 0; farMax = Math.max(farMax, farRun);
    }
    const L1 = await g(() => window.__game.life71);
    console.log('HERD chunks', chunks, 'worst member-leader distance', worst.toFixed(1), 'longest time any member >3 away', farMax, 's', 'leader moves', L1.moves - moves0, 'pairs closer than .2 (of', chunks * 10, 'pair samples)', stacked);
    // cover a cow's cell with a flower bed: she steps off; cover the bull's cell: the herd fades in again elsewhere
    const cov = await g(() => { const G = window.__game, L = G.life71, [x, z] = L.xz[2], i = Math.floor(x), j = Math.floor(z); const ok = G.decorPut('flower', i, j); G.life71sim(4); const L2 = G.life71, [x2, z2] = L2.xz[2]; return { ok, from: [i, j], now: [Math.floor(x2), Math.floor(z2)], bisK: L2.bisK }; });
    console.log('COVER cow', JSON.stringify(cov), cov.ok ? (cov.now[0] !== cov.from[0] || cov.now[1] !== cov.from[1] ? 'stepped off' : 'STILL ON IT') : 'decor refused');
    const cov2 = await g(() => { const G = window.__game; let ok = false, i = 0, j = 0; for (let q = 0; q < 20 && !ok; q++) { G.life71sim(3); const [x, z] = G.life71.xz[0]; i = Math.floor(x); j = Math.floor(z); ok = G.decorPut('flower', i, j); } G.life71sim(.1); const L2 = G.life71; return { ok, from: [i, j], lead: L2.xz[0], bisK: L2.bisK, n: L2.bison }; });
    console.log('COVER bull', JSON.stringify(cov2), cov2.ok ? (cov2.bisK < .1 ? 'herd fades in again' : 'POPPED') : 'decor refused');
    // cranes
    await g(() => { const G = window.__game; G.cam.tx = 50.5; G.cam.tz = 52.6; G.cam.dist = 14; G.applyCam(); }); await page.waitForTimeout(3000);
    const C = []; for (let q = 0; q < 6; q++) { const r = await g(() => { const G = window.__game; G.life71sim(30); const L = G.life71; return { c: L.cxz, k: L.crnK, dances: L.dances, wings: L.wings }; }); C.push(r); }
    console.log('CRANES', JSON.stringify(C.map(r => [r.c.map(p => p.join(',')).join(' / '), r.k, r.dances])));
    const sep = C.filter(r => r.c.length === 2).map(r => Math.hypot(r.c[0][0] - r.c[1][0], r.c[0][1] - r.c[1][1]).toFixed(2));
    console.log('crane pair spacing', sep.join(' '));
  }); await pg.close();
};
