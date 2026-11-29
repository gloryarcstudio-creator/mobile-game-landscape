// v400: a band of coatis trots in single file across the Far land meadow, tails up, stops twice to nose in the ground.
// Stepped with nshSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life400', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.nshSite() === 0 && G.nsh400.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.kpcSim(1); G.atrSim && G.atrSim(1); G.tprSim(1); G.nshSite(); G.nshSim(1); return G.nsh400; });
    console.log('SITE', JSON.stringify({ R: A.R, L: A.L, why: A.why, k: A.k, st: A.st }));
    console.log('a route across the meadow', A.R && A.R.length === 4 && A.L >= 6 && A.k === 1 && A.st === 'away' ? 'OK' : 'FAIL');
    const D = await g(() => { const G = window.__game; const ar = G.atrSite(), aw = G.atr395.why; const m0 = G.nsh400.moved; G.nshSim(3.2); const k = G.nsh400, C = k.atr; let dm = 99;
      if (C && k.R) for (let i = 1; i < 4; i++) for (let f = 0; f <= 1; f += .05) dm = Math.min(dm, Math.hypot(k.R[i - 1][0] + (k.R[i][0] - k.R[i - 1][0]) * f - C[0], k.R[i - 1][1] + (k.R[i][1] - k.R[i - 1][1]) * f - C[1]));
      return { ar, aw, moved: k.moved - m0, dm, atr: C, R: k.R, why: k.why }; });
    console.log('the route keeps away from the anteater meadow', D.R && D.atr && D.dm >= 3.9 ? 'OK' : 'FAIL', JSON.stringify(D));
    const B = await g(() => { const G = window.__game; G.nshReset(); const f0 = G.nsh400.forages, d0 = G.nsh400.digs; G.nshCome(); let sts = [], last = '', vis = 0, five = 0, dig = 0;
      for (let q = 0; q < 1400; q++) { G.nshSim(.05); const k = G.nsh400; if (k.st !== last) { sts.push(k.st); last = k.st; } vis = Math.max(vis, k.vis); five = Math.max(five, k.a.filter(a => a.vis > .9).length); dig = Math.max(dig, k.a.filter(a => a.dig > .9).length); if (k.st === 'away' && sts.length > 3) break; }
      const k = G.nsh400; return { minAt: k.minAt, sts: sts.join('>'), forages: k.forages - f0, digs: k.digs - d0, bad: k.bad, minSep: k.minSep, vis, five, dig, end: k.vis, chron: k.chron, trips: k.trips }; });
    console.log('TRIP', JSON.stringify(B));
    console.log('five coatis trot along the route, stop twice to dig, then slip away', B.sts === 'walk>forage>walk>forage>walk>away' && B.forages === 2 && B.digs >= 10 && B.bad === 0 && B.minSep > .25 && B.five === 5 && B.dig >= 4 && B.end === 0 && B.chron ? 'OK' : 'FAIL');
    const R = await g(() => { const G = window.__game; const t0 = G.nsh400.trips; G.nshSim(90); return G.nsh400.trips - t0; });
    console.log('they come again by themselves', R >= 1 ? 'OK' : 'FAIL', R);
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.nshSim(3); return { ev: +G.eve.toFixed(2), k: G.nsh400.k, c: G.nsh400.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.nshSim(6); return { k: G.nsh400.k, c: G.nsh400.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['walk', 'dig']) {
      await view(); const o = await g(name => { const G = window.__game; G.nshSim(3); let n = 0; while (n++ < 3000 && G.nsh400.st !== 'away') G.nshSim(.05); G.nshCome();
        n = 0; if (name === 'walk') G.nshSim(4.2); else { while (n++ < 600 && G.nsh400.st !== 'forage') G.nshSim(.05); G.nshSim(1.6); } const k = G.nsh400; return { a: k.a, st: k.st }; }, name);
      const v = o.a.filter(a => a.vis > .5), cx = v.reduce((s, a) => s + a.x, 0) / v.length, cz = v.reduce((s, a) => s + a.z, 0) / v.length, cy = v.reduce((s, a) => s + a.y, 0) / v.length;
      await aim(cx, cy + .15, cz, 3.6, .55, name === 'walk' ? .6 : 2.4); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.nsh400); console.log('shot', name, JSON.stringify({ st: q.st, a: q.a, scr: q.scr }));
      await page.screenshot({ path: SP + 'life400-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('445 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
