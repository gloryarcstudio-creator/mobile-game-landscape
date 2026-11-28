// v347: red deer on the Far land: graze, listen, walk as a group; a scare makes them bound away; the camera scares them too
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life347', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    await g(() => { localStorage.clear(); }); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    console.log('closed', await g(() => JSON.stringify(window.__game.deer347)));
    await g(() => { const G = window.__game; for (const k of [1, 4, 2, 3, 5, 6]) G.revealLand(k, true); G.lift345(); });
    await cam(26, 87.5, 30, .9); await page.waitForTimeout(400);
    const A = await g(() => { const G = window.__game, R = G.regionXA, H = G.h, W = 70; let bad = 0, far = 0, fawn = 0, graze = 0, samples = 0; G.derSim(10); const k0 = G.deer347.k;
      for (let q = 0; q < 60; q++) { G.derSim(2); const p = G.deer347.pos; samples++; for (const d of p) { const c = Math.floor(d[1]) * W + Math.floor(d[0]); if (R[c] !== 5 || H[c] < 2) bad++; if (d[2] === 2) graze++; }
        if (Math.hypot(p[1][0] - p[0][0], p[1][1] - p[0][1]) > 5 || Math.hypot(p[2][0] - p[0][0], p[2][1] - p[0][1]) > 5) far++; if (Math.hypot(p[3][0] - p[1][0], p[3][1] - p[1][1]) > 2) fawn++; }
      return JSON.stringify({ k0, n: G.deer347.n, bad, far, fawn, graze, samples, st: G.deer347.startles }); });
    console.log('GROUP', A); const a = JSON.parse(A);
    console.log('herd', a.k0 > .9 && a.n === 4 && a.bad === 0 ? 'OK' : 'FAIL', '| together', a.far <= 6 && a.fawn <= 12 ? 'OK' : 'FAIL', '| grazing', a.graze > 10 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; const p0 = G.deer347.pos; const ok = G.derScare(); G.derSim(1.2); const mid = G.deer347; G.derSim(8); const p1 = G.deer347.pos;
      return JSON.stringify({ ok, run: mid.run, running: mid.pos.filter(p => p[3]).length, moved: p1.map((p, k) => +Math.hypot(p[0] - p0[k][0], p[1] - p0[k][1]).toFixed(1)), after: G.deer347.run, startles: G.deer347.startles }); });
    console.log('SCARE', B); const b = JSON.parse(B); console.log('flight', b.ok && b.running >= 3 && b.moved.filter(x => x > 2.5).length >= 3 && b.after === 0 ? 'OK' : 'FAIL');
    // the camera comes close: they run off
    const s0 = await g(() => window.__game.deer347.pos[0]);
    await g(() => window.__game.derSim(25)); const s1 = await g(() => window.__game.deer347.pos[0]); await cam(s1[0], s1[1], 12, .9); const C = await g(() => { const G = window.__game; G.derSim(1); return JSON.stringify(G.deer347); }); console.log('CAM', C, JSON.parse(C).camScares >= 1 ? 'OK' : 'FAIL');
    await g(() => window.__game.derSim(12));
    // close-ups: the group grazing, then a flight
    const p = await g(() => window.__game.deer347.pos); await cam(p[0][0] + .3, p[0][1] + .2, 6.5, .95, .7); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life347-graze.png' });
    await cam(p[0][0] + .3, p[0][1] + .2, 16, .7, .7); await g(() => { const G = window.__game; G.derScare(); G.derSim(.9); }); await page.waitForTimeout(300); await hideUI(); await page.screenshot({ path: SP + 'life347-run.png' });
    await g(() => window.__game.derSim(9)); const q = await g(() => window.__game.deer347.pos); await cam(q[1][0], q[1][1], 6, .9, -1.2); await page.waitForTimeout(2500); await hideUI(); await page.screenshot({ path: SP + 'life347-hind.png' });
    console.log('help count', await g(() => document.body.innerHTML.includes('396 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
