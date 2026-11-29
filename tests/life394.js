// v394: armadillos on a meadow of the Far land: they trundle about, dig little holes and roll up into a ball when startled.
// Stepped with armSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life394', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.armSite() === 0 && G.arm394.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2500);
    await view();
    const A = await g(() => { const G = window.__game; G.armSim(4); return G.arm394; });
    console.log('SITE', JSON.stringify({ C: A.C, drf: A.drf, rha: A.rha, why: A.why, k: A.k, a: A.a }));
    const dd = (P) => P && A.C ? Math.hypot(A.C[0] - P[0], A.C[1] - P[1]) : 9;
    console.log('two armadillos on the meadow', A.C && A.k === 1 && A.count === 2 && A.balls === 2 && dd(A.drf) >= 3 && dd(A.rha) >= 3 ? 'OK' : 'FAIL', dd(A.drf), dd(A.rha));
    const B = await g(() => { const G = window.__game; G.armReset(); const k0 = G.arm394, d0 = k0.digs, c0 = k0.curls; let far = 0, holes = 0, dirt = 0, sts = {};
      for (let q = 0; q < 1400; q++) { G.armSim(.05); const k = G.arm394; for (const a of k.a) { far = Math.max(far, a.dC); sts[a.st] = 1; } holes = Math.max(holes, k.holes); dirt = Math.max(dirt, k.dirt); }
      const k = G.arm394; return { digs: k.digs - d0, curls: k.curls - c0, bad: k.bad, far, holes, dirt, sts: Object.keys(sts).join(','), chron: k.chron }; });
    console.log('WANDER', JSON.stringify(B));
    console.log('they stay on the meadow', B.bad === 0 && B.far <= 2.45 ? 'OK' : 'FAIL', B.bad, B.far);
    console.log('they dig holes, dirt flies', B.digs >= 3 && B.holes >= 2 && B.dirt >= 2 ? 'OK' : 'FAIL');
    console.log('now and then one rolls up by itself', B.curls >= 1 ? 'OK' : 'FAIL', B.curls);
    const R = await g(() => { const G = window.__game; let n = 0; while (n++ < 600 && !(['walk', 'idle', 'dig'].includes(G.arm394.a[0].st) && G.arm394.a[0].cool <= 0)) G.armSim(.05);
      const a = G.arm394.a[0]; Object.assign(G.cam, { tx: a.x + .6, tz: a.z + .4, dist: 8 }); G.applyCam(); const cx = G.cam.tx, cz = G.cam.tz; G.armSim(.1); const s1 = G.arm394.a[0].st; G.armSim(.6); const s2 = G.arm394.a[0].st, c2 = G.arm394.a[0].c;
      n = 0; while (n++ < 200 && ['ball', 'uncurl'].includes(G.arm394.a[0].st)) G.armSim(.05); const s3 = G.arm394.a[0].st, b = G.arm394.a[0], d0 = Math.hypot(b.x - cx, b.z - cz);
      n = 0; while (n++ < 200 && G.arm394.a[0].st === 'flee') G.armSim(.05); const e = G.arm394.a[0], d1 = Math.hypot(e.x - cx, e.z - cz);
      return { s1, s2, c2, s3, d0, d1, s4: e.st, dist: G.cam.dist, chron: G.arm394.chron }; });
    console.log('STARTLE', JSON.stringify(R));
    console.log('the view comes close: it rolls up, waits, unrolls and scurries off', R.s1 === 'curl' && R.s2 === 'ball' && R.c2 === 1 && R.s3 === 'flee' && R.d1 > R.d0 + .4 && R.chron ? 'OK' : 'FAIL');
    await view();
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.armSim(3); return { ev: +G.eve.toFixed(2), k: G.arm394.k, c: G.arm394.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.armSim(6); return { k: G.arm394.k, c: G.arm394.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['dig', 'ball']) {
      await view(); const o = await g(name => { const G = window.__game; G.armCalm(1); G.armSim(3); let n = 0;
        if (name === 'dig') { while (n++ < 1200 && G.arm394.a[0].st !== 'dig') G.armSim(.05); G.armSim(.8); }
        else { while (n++ < 600 && !['walk', 'idle', 'dig'].includes(G.arm394.a[0].st)) G.armSim(.05); G.armCurl(0); G.armSim(.6); }
        return G.arm394; }, name);
      const a = o.a[0], yaw = Math.atan2(a.x - o.C[0], a.z - o.C[1]) + 2.4;
      await aim(a.x, 1.5, a.z, 4, .95, yaw); await page.waitForTimeout(250); await hideUI();
      const q = await g(() => window.__game.arm394); console.log('shot', name, JSON.stringify({ st: q.a[0].st, a1: q.a[1].st, scr: q.scr, dist: await 0 }));
      await page.screenshot({ path: SP + 'life394-' + name + '.png' });
    }
    await g(() => window.__game.armCalm(0));
    console.log('help count', await g(() => document.body.innerHTML.includes('439 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
