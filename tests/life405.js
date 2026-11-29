// v405: howler monkeys sit on two Far land tree tops and roar in chorus, more often at dusk.
// Stepped with hwlSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life405', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.hwlSite() === 0 && G.hwl405.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.tcnSim(1); G.kpcSim(1); G.ipeSim(1); G.hwlSite(); G.hwlSim(1.5); return G.hwl405; });
    console.log('SITE', JSON.stringify({ C: A.C, T: A.T, tops: A.tops, why: A.why, k: A.k, count: A.count, tcn: A.tcn, kpc: A.kpc }));
    const dT = A.tcn ? Math.hypot(A.tcn[0] - A.C[0], A.tcn[1] - A.C[1]) : 9, dK = A.kpc ? Math.hypot(A.kpc[0] - A.C[0], A.kpc[1] - A.C[1]) : 9;
    console.log('two crowns with four howlers', A.T.length === 2 && A.count === 4 && A.k === 1 && dT >= 3 && dK >= 3 ? 'OK' : 'FAIL', dT, dK);
    const B = await g(() => { const G = window.__game; const c0 = G.hwl405.choruses, r0 = G.hwl405.roars; G.hwlChorus(); let all = 0;
      for (let q = 0; q < 60; q++) { G.hwlSim(.05); all = Math.max(all, G.hwl405.howl.filter(h => h > .9).length); } const k = G.hwl405; return { all, roars: k.roars - r0, chorus: k.choruses - c0, chron: k.chron }; });
    console.log('CHORUS', JSON.stringify(B));
    console.log('all four roar in a chorus', B.all === 4 && B.roars === 4 && B.chron ? 'OK' : 'FAIL');
    const D = await g(() => { const G = window.__game; G.hwlReset(); let c0 = G.hwl405.choruses; for (let q = 0; q < 1200; q++) { G.tcnSim(.05); G.kpcSim(.05); G.hwlSim(.05); } const day = G.hwl405.choruses - c0; return { day, share: G.hwl405.share }; });
    await g(() => window.__game.setEve(.6)); await page.waitForTimeout(800);
    const U = await g(() => { const G = window.__game; const c0 = G.hwl405.choruses; G.hwlSim(60); return { dusk: G.hwl405.choruses - c0, k: G.hwl405.k }; });
    console.log('RATE', JSON.stringify({ D, U }));
    console.log('they roar now and then by day, more often at dusk, and the toucans and capuchins keep off their trees', D.day >= 1 && D.day <= 3 && U.dusk >= 4 && U.k === 1 && D.share === 0 ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.hwlSim(3); return { ev: +G.eve.toFixed(2), k: G.hwl405.k, c: G.hwl405.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.hwlSim(6); return { k: G.hwl405.k, c: G.hwl405.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    await view(); await g(() => { const G = window.__game; G.hwlSim(3); });
    const o = await g(() => window.__game.hwl405);
    for (const [name, yaw] of [['sit', .5], ['roar', 2.4]]) {
      if (name === 'roar') await g(() => { const G = window.__game; G.hwlChorus(); G.hwlSim(1.6); });
      await aim(o.C[0], o.tops[0][1], o.C[1], 4.5, .32, yaw); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.hwl405); console.log('shot', name, JSON.stringify({ howl: q.howl, scr: q.scr }));
      await page.screenshot({ path: SP + 'life405-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('450 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
