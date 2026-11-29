// v396: scarlet ibises on the shore of the Far land lake: they wade and probe, and now and then the flock circles the lake
// and lands on another stretch of shore. Stepped with ibsSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life396', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 25, tz: 88.5, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.ibsSite() === 0 && G.ibs396.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.ibsSite(); G.ibsSim(2); return G.ibs396; });
    console.log('SITE', JSON.stringify({ C: A.C, R: A.R, why: A.why, k: A.k, pts: A.pts, patch: A.patch, wl: A.wl, cpb: A.cpb, b: A.b }));
    console.log('a flock of ibises on the shore', A.C && A.k === 1 && A.count === 7 && A.pts >= 12 && A.patch && A.patch.n >= 10 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; G.ibsReset(); const p0 = G.ibs396.probes; let wet = 0, dry = 0;
      for (let q = 0; q < 700; q++) { G.ibsSim(.05); if (G.ibs396.st !== 'ground') break; for (const b of G.ibs396.b) { if (b.wet) wet++; else dry++; } }
      const k = G.ibs396; return { probes: k.probes - p0, bad: k.bad, minSep: k.minSep, wet, dry, st: k.st }; });
    console.log('GROUND', JSON.stringify(B));
    console.log('they walk and probe along the shore, some wading', B.probes >= 15 && B.bad === 0 && B.minSep >= .2 && B.wet > 0 && B.dry > 0 ? 'OK' : 'FAIL');
    const F = await g(() => { const G = window.__game; let n = 0; while (n++ < 400 && G.ibs396.st !== 'ground') G.ibsSim(.05); G.ibsReset(); const p0 = G.ibs396.patch; const f0 = G.ibs396.flights; const ok = G.ibsFly(); let air = 0, maxAir = 0;
      n = 0; while (n++ < 600) { G.ibsSim(.05); const k = G.ibs396; const a = k.b.filter(b => b.st === 'circle').length; maxAir = Math.max(maxAir, a); if (k.st === 'ground') break; air += .05; }
      const k = G.ibs396; return { ok, flights: k.flights - f0, air, maxAir, hi: k.hi, far: k.far, R: k.R, st: k.st, moved: Math.hypot(k.patch.x - p0.x, k.patch.z - p0.z), bad: k.bad, chron: k.chron, sts: k.b.map(b => b.st).join(',') }; });
    console.log('FLIGHT', JSON.stringify(F));
    console.log('the flock circles the lake and lands again', F.ok === 1 && F.maxAir === 7 && F.hi > 2 && F.far <= 1.15 && F.st === 'ground' && F.air < 20 && F.bad === 0 && F.chron ? 'OK' : 'FAIL');
    const T = await g(() => { const G = window.__game; const f0 = G.ibs396.flights; G.ibsSim(65); return G.ibs396.flights - f0; });
    console.log('they take off by themselves', T >= 1 ? 'OK' : 'FAIL', T);
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.ibsSim(3); return { ev: +G.eve.toFixed(2), k: G.ibs396.k, c: G.ibs396.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.ibsSim(6); return { k: G.ibs396.k, c: G.ibs396.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['probe', 'flight']) {
      await view(); const o = await g(name => { const G = window.__game; G.ibsSim(3); let n = 0; while (n++ < 600 && G.ibs396.st !== 'ground') G.ibsSim(.05);
        if (name === 'flight') { G.ibsFly(); G.ibsSim(5); } else G.ibsSim(1); return G.ibs396; }, name);
      let cx = 0, cy = 0, cz = 0; for (const b of o.b) { cx += b.x / o.b.length; cy += b.y / o.b.length; cz += b.z / o.b.length; }
      if (name === 'probe') await aim(cx, 1.5, cz, 6, .5, Math.atan2(o.C[0] - cx, o.C[1] - cz)); else await aim(o.C[0], 2.4, o.C[1], 10, .4, 2.2);
      await page.waitForTimeout(200); await hideUI();
      const q = await g(() => window.__game.ibs396); console.log('shot', name, JSON.stringify({ st: q.st, b0: q.b[0], scr: q.scr }));
      await page.screenshot({ path: SP + 'life396-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('441 запись')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
