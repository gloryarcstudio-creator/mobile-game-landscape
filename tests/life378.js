// v378: great bustards on a meadow of the Far land: females graze, the male turns into a white feather ball now and then.
// Stepped with drfSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life378', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: .7, yaw: 0 }); G.applyCam(); }, [x, z, d || 20]);
    await view(28, 87.6);
    console.log('closed lands', await g(() => window.__game.drfSite()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    let home = null;
    for (const v of [[28, 87.6], [32, 89], [20, 90], [40, 87]]) {
      await view(v[0], v[1]); const r = await g(() => { const G = window.__game, s = G.drfSite(); return { s, C: G.drf378.C }; });
      console.log('SITE', JSON.stringify(v), JSON.stringify(r)); if (r.s === 1 && !home) home = v;
    }
    console.log('finds a meadow', home ? 'OK' : 'FAIL');
    if (!home) return;
    await view(home[0], home[1]); await g(() => window.__game.drfSite());
    const A = await g(() => { const G = window.__game; G.drfSim(2); const a = G.drf378; G.drfShow(); G.drfSim(1.2); const b = G.drf378; return { k: a.k, count: a.count, dk: b.birds[0].dk, st: b.birds[0].st, disp: b.disp, chron: b.chron }; });
    console.log('BIRDS', JSON.stringify(A));
    console.log('bustards appear', A.k > .9 && A.count === 4 ? 'OK' : 'FAIL');
    console.log('the male displays', A.st === 'disp' && A.dk > .9 && A.disp >= 1 && A.chron ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game, d0 = G.drf378.disp; let bad = 0, far = 0, walk = 0, peck = 0;
      for (let q = 0; q < 120; q++) { G.drfSim(.5); for (const b of G.drf378.birds) { if (!b.ok) bad++; far = Math.max(far, b.d); if (b.st === 'walk') walk++; if (b.st === 'peck') peck++; } }
      return { disp: G.drf378.disp - d0, bad, far: +far.toFixed(2), walk, peck }; });
    console.log('LIFE', JSON.stringify(B));
    console.log('walk and peck on the meadow', B.bad === 0 && B.far <= 1.7 && B.walk > 20 && B.peck > 20 ? 'OK' : 'FAIL');
    console.log('displays again and again', B.disp >= 3 ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); G.drfSim(3); return G.drf378; });
    console.log('gone in the north', N.k === 0 && N.count === 0 ? 'OK' : 'FAIL');
    await view(home[0], home[1]); await g(() => { const G = window.__game; G.drfSim(3); G.setEve(1); }); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve; G.drfSim(3); return { ev: +ev.toFixed(2), k: G.drf378.k }; });
    console.log('not at night', E.ev > .75 && E.k === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    await view(home[0], home[1]); await g(() => window.__game.drfSim(3));
    for (const [name, pt, dd, yaw, show] of [['display', .75, 4, .5, true], ['side', .55, 4, 2, true], ['wide', .8, 9, 0, false]]) {
      if (show) await g(() => { const G = window.__game; G.drfShow(); G.drfSim(1.5); });
      const q = await g(() => window.__game.drf378), b = q.birds[0];
      await aim(b.x, q.C[2] * .6 + .2, b.z, Math.max(9, (q.C[2] * .6 + .2 - 1.2) / Math.sin(pt) + dd), pt, yaw); await page.waitForTimeout(1000); await hideUI();
      const r = await g(() => window.__game.drf378); console.log('shot', name, JSON.stringify({ st: r.birds.map(x => x.st), dk: r.birds[0].dk, scr: r.scr }));
      await page.screenshot({ path: SP + 'life378-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('423 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
