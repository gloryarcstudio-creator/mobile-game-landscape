// v390: a rhea father with striped chicks on a meadow of the Far land; now and then he runs in zig-zags and the chicks follow.
// Stepped with rhaSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life390', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.rhaSite() === 0 && G.rha390.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2500);
    await view();
    const A = await g(() => { const G = window.__game; G.rhaSim(4); return G.rha390; });
    console.log('SITE', JSON.stringify({ C: A.C, drf: A.drf, why: A.why, k: A.k, male: A.male }));
    const dd = A.drf && A.C ? Math.hypot(A.C[0] - A.drf[0], A.C[1] - A.drf[1]) : 9;
    console.log('a father with chicks on the meadow', A.C && A.k === 1 && A.count === 1 && A.legs === 2 && A.chickN === 8 && dd >= 3.5 ? 'OK' : 'FAIL', dd);
    const B = await g(() => { const G = window.__game; G.rhaReset(); const r0 = G.rha390.runs; let far = 0; for (let q = 0; q < 1200; q++) { G.rhaSim(.05); const k = G.rha390; if (k.male.dC > far) far = k.male.dC; } const k = G.rha390; return { runs: k.runs - r0, bad: k.bad, lag: k.maxLag, far, chron: k.chron }; });
    console.log('WANDER', JSON.stringify(B));
    console.log('they stay on the meadow', B.bad === 0 && B.far <= 2.45 ? 'OK' : 'FAIL', B.bad, B.far);
    console.log('he takes fright by himself and runs', B.runs >= 2 && B.chron ? 'OK' : 'FAIL', B.runs);
    console.log('chicks keep close', B.lag < 2.4 ? 'OK' : 'FAIL', B.lag);
    const R = await g(() => { const G = window.__game; while (['run', 'alert'].includes(G.rha390.male.st)) G.rhaSim(.05); let ok = 0; for (let t = 0; t < 20 && ok !== 1; t++) { ok = G.rhaRun(); if (ok !== 1) G.rhaSim(1); } let n = 0, path = 0, last = null, maxV = 0, legs = G.rha390.male.legs;
      while (n++ < 200) { G.rhaSim(.05); const k = G.rha390; if (last) { const s = Math.hypot(k.male.x - last[0], k.male.z - last[1]); path += s; maxV = Math.max(maxV, s / .05); } last = [k.male.x, k.male.z]; if (k.male.st === 'look') break; }
      return { ok, legs, path, maxV, st: G.rha390.male.st }; });
    console.log('RUN', JSON.stringify(R));
    console.log('a zig-zag run', R.ok === 1 && R.legs >= 2 && R.path > 1.8 && R.maxV > .9 && R.maxV < 1.3 && R.st === 'look' ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.rhaSim(3); return { ev: +G.eve.toFixed(2), k: G.rha390.k, c: G.rha390.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.rhaSim(6); return { k: G.rha390.k, c: G.rha390.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['graze', 'run']) {
      await view(); const o = await g(name => { const G = window.__game; G.rhaSim(3); while (['run', 'alert', 'look'].includes(G.rha390.male.st)) G.rhaSim(.05); if (name === 'run') { G.rhaRun(); let n = 0; while (n++ < 100 && G.rha390.male.st !== 'run') G.rhaSim(.05); G.rhaSim(.6); } return G.rha390; }, name);
      await aim(o.male.x, 1.5, o.male.z, 4, .35, .5); await page.waitForTimeout(250); await hideUI();
      const q = await g(() => window.__game.rha390); console.log('shot', name, JSON.stringify({ st: q.male.st, scr: q.scr }));
      await page.screenshot({ path: SP + 'life390-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('435 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
