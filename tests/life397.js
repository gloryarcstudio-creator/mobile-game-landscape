// v397: toucans on the crowns of Far land trees: they look about, croak, toss and catch berries and fly from tree to tree.
// Stepped with tcnSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life397', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.tcnSite() === 0 && G.tcn397.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.tcnSite(); G.tcnSim(2); return G.tcn397; });
    console.log('SITE', JSON.stringify({ C: A.C, why: A.why, k: A.k, a: A.a }));
    const trees = new Set(A.a.map(q => q.c));
    console.log('three toucans on three tree tops', A.C && A.k === 1 && A.count === 3 && trees.size === 3 && A.a.every(q => q.tree && q.y > 1.5) ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; G.tcnReset(); const k0 = G.tcn397, t0 = k0.tosses, f0 = k0.flights, c0 = k0.calls; let ber = 0, maxY = 0, far = 0, sts = {};
      for (let q = 0; q < 1800; q++) { G.tcnSim(.05); const k = G.tcn397; ber = Math.max(ber, k.ber); for (const a of k.a) { sts[a.st] = 1; if (a.st === 'fly') maxY = Math.max(maxY, a.y); far = Math.max(far, Math.hypot(a.x - k.C[0], a.z - k.C[1])); } }
      const k = G.tcn397; return { tosses: k.tosses - t0, flights: k.flights - f0, calls: k.calls - c0, bad: k.bad, far, maxY, sts: Object.keys(sts).join(','), n: k.count, chron: k.chron, trees: k.a.every(a => a.tree || a.st === 'fly') }; });
    console.log('LIFE', JSON.stringify(B));
    console.log('they toss berries, call and fly between trees', B.tosses >= 3 && B.flights >= 3 && B.calls >= 3 && B.bad === 0 && B.far <= 7.8 && B.n === 3 && B.trees && B.chron ? 'OK' : 'FAIL');
    const F = await g(() => { const G = window.__game; let n = 0; while (n++ < 400 && G.tcn397.a[0].st !== 'perch') G.tcnSim(.05); const a0 = G.tcn397.a[0], ok = G.tcnFly(0); let path = [], st = '';
      n = 0; while (n++ < 200) { G.tcnSim(.05); const a = G.tcn397.a[0]; path.push(a.y); if (a.st !== 'fly') { st = a.st; break; } }
      const a = G.tcn397.a[0]; return { ok, st, top: Math.max(...path), y0: a0.y, y1: a.y, moved: Math.hypot(a.x - a0.x, a.z - a0.z), newTree: a.c !== a0.c && a.tree }; });
    console.log('FLIGHT', JSON.stringify(F));
    console.log('a flight lands on another tree top', F.ok === 1 && F.st === 'perch' && F.moved >= 1.4 && F.newTree && F.top > Math.max(F.y0, F.y1) + .3 ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.tcnSim(3); return { ev: +G.eve.toFixed(2), k: G.tcn397.k, c: G.tcn397.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.tcnSim(6); return { k: G.tcn397.k, c: G.tcn397.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['toss', 'fly']) {
      await view(); const o = await g(name => { const G = window.__game; G.tcnSim(3); let n = 0; while (n++ < 600 && G.tcn397.a[0].st !== 'perch') G.tcnSim(.05);
        if (name === 'toss') { G.tcnToss(0); G.tcnSim(.3); } else { G.tcnFly(0); G.tcnSim(.5); } return G.tcn397; }, name);
      const a = o.a[0];
      await aim(a.x, a.y, a.z, 4, .3, Math.atan2(a.x - o.C[0], a.z - o.C[1])); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.tcn397); console.log('shot', name, JSON.stringify({ st: q.a[0].st, ber: q.ber, scr: q.scr }));
      await page.screenshot({ path: SP + 'life397-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('442 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
