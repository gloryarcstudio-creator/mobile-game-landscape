// v403: leafcutter ants carry leaf pieces from a Far land bush to their nest along a cleared trail.
// Stepped with lctSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life403', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.lctSite() === 0 && G.lct403.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.atrSim(1); G.kpcSim(1); G.nshSim(1); G.lctSite(); G.lctSim(1.5); return G.lct403; });
    console.log('SITE', JSON.stringify({ C: A.C, B: A.B, N: A.N, L: A.L, why: A.why, k: A.k }));
    console.log('a trail from a bush to a nest', A.C && A.L >= 1.5 && A.L <= 4.5 && A.k === 1 && A.nest === 1 && A.ants === 30 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; G.lctReset(); const c0 = G.lct403.cut, d0 = G.lct403.delivered; let minL = 99, maxL = 0, maxW = 0;
      for (let q = 0; q < 1200; q++) { G.lctSim(.05); const k = G.lct403; minL = Math.min(minL, k.leaves); maxL = Math.max(maxL, k.leaves); maxW = Math.max(maxW, k.waiting); }
      const k = G.lct403; return { cut: k.cut - c0, delivered: k.delivered - d0, bad: k.bad, minL, maxL, maxW, chron: k.chron }; });
    console.log('TRAIL', JSON.stringify(B));
    console.log('loaded ants carry leaves to the nest, empty ones run back and cut more', B.cut >= 10 && B.delivered >= 10 && B.bad === 0 && B.minL >= 5 && B.maxL <= 26 && B.maxW >= 1 && B.chron ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.lctSim(3); return { ev: +G.eve.toFixed(2), k: G.lct403.k, c: G.lct403.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.lctSim(6); return { k: G.lct403.k, c: G.lct403.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    await view(); await g(() => window.__game.lctSim(3));
    const o = await g(() => window.__game.lct403);
    for (const [name, d, p, yaw] of [['trail', 3.2, .75, .5], ['close', 2.2, .55, 2.0]]) {
      await aim(o.C[0], 1.25, o.C[1], d, p, yaw); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.lct403); console.log('shot', name, JSON.stringify({ C: q.C, ants: q.ants, leaves: q.leaves, scr: q.scr }));
      await page.screenshot({ path: SP + 'life403-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('448 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
