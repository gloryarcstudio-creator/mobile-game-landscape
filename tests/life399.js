// v399: a tapir mother and her striped calf come out of the Far land forest to bathe in the sea, then go back.
// Stepped with tprSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life399', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 25, tz: 86, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.tprSite() === 0 && G.tpr399.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.ibsSite(); G.ibsSim(1); G.tprSite(); G.tprSim(1); return G.tpr399; });
    console.log('SITE', JSON.stringify({ E: A.E, F: A.F, D: A.D, W: A.W, n: A.n, ibs: A.ibs, why: A.why, k: A.k, st: A.st }));
    const dI = A.ibs && A.E ? Math.hypot(A.E[0] - A.ibs[0], A.E[1] - A.ibs[1]) : 9;
    console.log('a bathing place on the sea shore', A.E && A.k === 1 && A.st === 'away' && dI >= 4 ? 'OK' : 'FAIL', dI);
    const FL = await g(() => { const G = window.__game, T = G.tpr399, H = G.heights || null; return G.tprFlatChk ? G.tprFlatChk() : -1; });
    console.log('the walk to the water is level', FL === 1 ? 'OK' : 'FAIL', FL);
    const I2 = await g(() => { const G = window.__game; G.ibsSite(); const p = G.ibs396.patch, E = G.tpr399.E; return p && E ? Math.hypot(p.x - E[0], p.z - E[1]) : -1; });
    console.log('a new ibis patch keeps away from the tapirs', I2 >= 4 ? 'OK' : 'FAIL', I2);
    const B = await g(() => { const G = window.__game; G.tprReset(); const b0 = G.tpr399.baths, d0 = G.tpr399.dunks; G.tprCome(); let sts = [], mWet = 0, cWet = 0, cDry = 0, last = '', vis = 0;
      for (let q = 0; q < 1400; q++) { G.tprSim(.05); const k = G.tpr399; if (k.st !== last) { sts.push(k.st); last = k.st; } vis = Math.max(vis, k.vis); if (k.st === 'bathe') { if (k.m.wet) mWet++; if (k.c.wet) cWet++; else cDry++; } if (k.st === 'away' && sts.length > 3) break; }
      const k = G.tpr399; return { sts: sts.join('>'), baths: k.baths - b0, dunks: k.dunks - d0, splashes: k.splashes, bad: k.bad, depth: k.maxDepth, mWet, cWet, cDry, vis, end: k.vis, chron: k.chron }; });
    console.log('BATH', JSON.stringify(B));
    console.log('they come out, the mother wades in and dunks, the calf splashes at the edge, they go back', B.sts === 'in>wade>bathe>out>away' && B.baths === 1 && B.dunks >= 2 && B.bad === 0 && B.depth > .15 && B.mWet > 100 && B.cWet > 60 && B.vis === 1 && B.end === 0 && B.chron ? 'OK' : 'FAIL');
    const R = await g(() => { const G = window.__game; const b0 = G.tpr399.baths; G.tprSim(75); return G.tpr399.baths - b0; });
    console.log('they come again by themselves', R >= 1 ? 'OK' : 'FAIL', R);
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.tprSim(3); return { ev: +G.eve.toFixed(2), k: G.tpr399.k, c: G.tpr399.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.tprSim(6); return { k: G.tpr399.k, c: G.tpr399.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['bathe', 'walk']) {
      await view(); const o = await g(name => { const G = window.__game; G.tprSim(3); let n = 0; while (n++ < 2000 && G.tpr399.st !== 'away') G.tprSim(.05); G.tprCome();
        n = 0; while (n++ < 600 && G.tpr399.st !== (name === 'bathe' ? 'bathe' : 'in')) G.tprSim(.05); G.tprSim(name === 'bathe' ? 3.2 : 2.5); return G.tpr399; }, name);
      const yaw = Math.atan2(o.n[0], o.n[1]) + (name === 'bathe' ? .5 : 1.3);
      await aim(o.m.x, o.m.y + .3, o.m.z, 5, .45, yaw); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.tpr399); console.log('shot', name, JSON.stringify({ st: q.st, m: q.m, c: q.c, scr: q.scr }));
      await page.screenshot({ path: SP + 'life399-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('444 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
