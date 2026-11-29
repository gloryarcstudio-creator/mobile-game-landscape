// v407: a sloth hangs under a branch of a Far land tree and now and then very slowly climbs down the trunk and back.
// Stepped with slvSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life407', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.slvSite() === 0 && G.slv407.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.tcnSim(1); G.kpcSim(1); G.ipeSim(1); G.hwlSite(); G.hwlSim(1.5); G.slvSite(); G.slvSim(1.5); return G.slv407; });
    console.log('SITE', JSON.stringify({ c: A.c, x: A.x, z: A.z, sc: A.sc, hB: A.hB, gy: A.gy, ry: A.ry, blocked: A.blocked, why: A.why, k: A.k, count: A.count, st: A.st, tcn: A.tcn, kpc: A.kpc, hwl: A.hwl }));
    const dd = P => P ? Math.hypot(P[0] - A.x, P[1] - A.z) : 9;
    console.log('a sloth hangs on a free big tree', A.c >= 0 && A.count === 1 && A.k === 1 && A.st === 'hang' && dd(A.tcn) >= 2.5 && dd(A.kpc) >= 2.5 && dd(A.hwl) >= 2.5 && !A.hwlT.includes(A.c) ? 'OK' : 'FAIL', dd(A.tcn), dd(A.kpc), dd(A.hwl));
    const B = await g(() => { const G = window.__game; G.slvDown(); const seq = []; let jump = 0, prev = null, minRel = 9;
      for (let q = 0; q < 960; q++) { G.slvSim(.05); const k = G.slv407; if (seq[seq.length - 1] !== k.st) seq.push(k.st); if (prev) jump = Math.max(jump, Math.hypot(k.p[0] - prev[0], k.p[1] - prev[1], k.p[2] - prev[2])); prev = k.p; minRel = Math.min(minRel, k.p[1] - k.gy); }
      const k = G.slv407; return { seq: seq.join(','), jump: +jump.toFixed(3), minRel: +minRel.toFixed(3), bases: k.bases, st: k.st, s: k.s, chron: k.chron }; });
    console.log('DOWN', JSON.stringify(B));
    console.log('it climbs down to the foot of the trunk and back up smoothly', B.seq === 'in,turn,down,base,up,turn2,out,hang' && B.jump < .08 && B.minRel > .05 && B.minRel < .16 && Math.abs(B.s - .47) < .06 && B.bases >= 1 && B.chron ? 'OK' : 'FAIL');
    const D = await g(() => { const G = window.__game; const d0 = G.slv407.descents; for (let q = 0; q < 6000; q++) { G.tcnSim(.05); G.kpcSim(.05); G.hwlSim(.05); G.slvSim(.05); } const k = G.slv407; return { desc: k.descents - d0, share: k.share, st: k.st, c: k.c, k: k.k }; });
    console.log('RATE', JSON.stringify(D));
    console.log('it goes down now and then by itself and the toucans and capuchins keep off its tree', D.desc >= 1 && D.desc <= 2 && D.share === 0 && D.k === 1 ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.slvSim(6); return { k: G.slv407.k, c: G.slv407.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    await view(); await g(() => { const G = window.__game; G.slvSim(3); });
    for (const [name, dist, pitch] of [['hang', 3.2, .3], ['trunk', 3.4, .3], ['far', 12, .6]]) {
      const o = await g(name => { const G = window.__game; G.slvHold(false); const until = f => { for (let i = 0; i < 3000 && !f(G.slv407); i++) G.slvSim(.05); };
        until(k => k.st === 'hang'); G.slvSim(2);
        if (name === 'trunk') { G.slvDown(); until(k => k.st === 'down' && k.t > 4); }
        G.slvHold(true); return G.slv407; }, name);
      await aim(o.p[0], o.p[1], o.p[2], dist, pitch, 0); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.slv407); console.log('shot', name, JSON.stringify({ st: q.st, p: q.p, rx: q.rx, s: q.s, scr: q.scr }));
      await page.screenshot({ path: SP + 'life407-' + name + '.png' });
    }
    await g(() => window.__game.slvHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('452 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
