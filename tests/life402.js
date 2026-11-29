// v402: a jaguar wades the shallow shelf along the Far land coast, crouches and pounces at a fish with a splash, then wades on.
// Stepped with jgrSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life402', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 25, tz: 86, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.jgrSite() === 0 && G.jgr402.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.ibsSite(); G.ibsSim(1); G.tprSim(1); G.nshSim(1); G.jgrSite(); G.jgrSim(1); return G.jgr402; });
    console.log('SITE', JSON.stringify({ P: A.P, L: A.L, why: A.why, k: A.k, st: A.st, wl: A.wl }));
    console.log('a walk along the shallows', A.P && A.P.length >= 8 && A.L >= 6 && A.k === 1 && A.st === 'away' ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; G.jgrReset(); const p0 = G.jgr402.pounces, r0 = G.jgr402.ripples, s0 = G.jgr402.splashes; G.jgrCome(); let sts = ['walk'], last = 'walk', vis = 0, ys = [], sp = 0;
      for (let q = 0; q < 1400; q++) { G.jgrSim(.05); const k = G.jgr402; if (k.st !== last) { sts.push(k.st); last = k.st; } vis = Math.max(vis, k.vis); sp = Math.max(sp, k.sp); if (k.vis > .5) ys.push(k.y - k.wl); if (k.st === 'away') break; }
      const k = G.jgr402; return { sts: sts.join('>'), pounces: k.pounces - p0, ripples: k.ripples - r0, splashes: k.splashes - s0, sp, bad: k.bad, vis, end: k.vis, chron: k.chron, ymin: Math.min(...ys), ymax: Math.max(...ys) }; });
    console.log('WALK', JSON.stringify(B));
    console.log('the jaguar wades the shallows, crouches and pounces with a splash, then wades on', B.sts === 'walk>stalk>pounce>look>back>walk>away' && B.pounces === 1 && B.ripples >= 8 && B.splashes === 1 && B.sp >= 8 && B.bad === 0 && B.vis === 1 && B.end === 0 && B.chron && B.ymin > -.27 && B.ymax < .035 ? 'OK' : 'FAIL');
    const R = await g(() => { const G = window.__game; const t0 = G.jgr402.trips; G.jgrSim(100); return G.jgr402.trips - t0; });
    console.log('it comes again by itself', R >= 1 ? 'OK' : 'FAIL', R);
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.jgrSim(3); return { ev: +G.eve.toFixed(2), k: G.jgr402.k, c: G.jgr402.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.jgrSim(6); return { k: G.jgr402.k, c: G.jgr402.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['walk', 'pounce']) {
      await view(); const o = await g(name => { const G = window.__game; G.jgrSim(3); let n = 0; while (n++ < 3000 && G.jgr402.st !== 'away') G.jgrSim(.05); G.jgrCome();
        n = 0; if (name === 'pounce') { while (n++ < 1200 && G.jgr402.st !== 'pounce') G.jgrSim(.05); G.jgrSim(.45); } else G.jgrSim(6); return G.jgr402; }, name);
      await aim(o.x, o.y + .3, o.z, 4.5, name === 'pounce' ? .5 : .6, name === 'pounce' ? 1.0 : 2.6); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.jgr402); console.log('shot', name, JSON.stringify({ st: q.st, x: q.x, z: q.z, cr: q.cr, sp: q.sp, scr: q.scr }));
      await page.screenshot({ path: SP + 'life402-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('447 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
