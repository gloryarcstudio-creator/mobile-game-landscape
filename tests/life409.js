// v409: a harpy eagle's nest on a Far land crown: a white chick, and the parent flying in to feed it now and then.
// Stepped with hpySim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life409', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.hpySite() === 0 && G.hpy409.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.tcnSim(1); G.kpcSim(1); G.ipeSim(1); G.hwlSite(); G.hwlSim(1.5); G.slvSite(); G.slvSim(1.5); G.hpySite(); G.hpySim(1.5); return G.hpy409; });
    console.log('SITE', JSON.stringify({ c: A.c, N: A.N, why: A.why, k: A.k, nest: A.nest, chick: A.chick, count: A.count, tcn: A.tcn, kpc: A.kpc, hwl: A.hwl, slv: A.slv }));
    const dd = P => P ? Math.hypot(P[0] - A.N[0], P[1] - A.N[2]) : 9;
    console.log('a nest with a chick on a free crown', A.c >= 0 && A.nest === 1 && A.chick === 1 && A.count === 0 && A.k === 1 && dd(A.hwl) >= 2.5 && dd(A.slv) >= 2.5 && !A.hwlT.includes(A.c) && A.c !== A.slvC ? 'OK' : 'FAIL', dd(A.hwl), dd(A.slv));
    const B = await g(() => { const G = window.__game; const ok = G.hpyCome(); const seq = []; let maxW = 0, maxCW = 0, perchCount = 0;
      for (let q = 0; q < 700; q++) { G.hpySim(.05); const k = G.hpy409; if (seq[seq.length - 1] !== k.st) seq.push(k.st); maxW = Math.max(maxW, k.wings); maxCW = Math.max(maxCW, k.cw); if (k.st === 'perch' && k.count === 1) perchCount++; if (k.st === 'away' && seq.length > 3) break; }
      const k = G.hpy409; return { ok, seq: seq.join(','), maxW, maxCW, perchCount, lands: k.lands, bows: k.bows, low: k.low, chron: k.chron, next: k.next }; });
    console.log('VISIT', JSON.stringify(B));
    console.log('the parent flies in, lands, bows to feed the begging chick and flies off', B.ok === 1 && B.seq === 'in,land,perch,off,out,away' && B.maxW === 2 && B.maxCW === 2 && B.perchCount > 100 && B.lands === 1 && B.bows === 4 && B.low >= 1.2 && B.chron && B.next >= 35 ? 'OK' : 'FAIL');
    const D = await g(() => { const G = window.__game; const v0 = G.hpy409.visits; for (let q = 0; q < 4800; q++) { G.tcnSim(.05); G.kpcSim(.05); G.hwlSim(.05); G.slvSim(.05); G.hpySim(.05); } const k = G.hpy409; return { visits: k.visits - v0, bad: k.bad, low: k.low, k: k.k }; });
    console.log('RATE', JSON.stringify(D));
    console.log('it comes back every minute or so, and no toucan or capuchin uses the nest tree', D.visits >= 3 && D.visits <= 6 && D.bad === 0 && D.low >= 1.2 && D.k === 1 ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(.95)); await page.waitForTimeout(800);
    const Nt = await g(() => { const G = window.__game; for (let i = 0; i < 2000 && G.hpy409.st !== 'away'; i++) G.hpySim(.05); const v0 = G.hpy409.visits; G.hpySim(90); return { visits: G.hpy409.visits - v0, chick: G.hpy409.chick }; });
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(800);
    console.log('no visits at night, the chick stays', Nt.visits === 0 && Nt.chick === 1 ? 'OK' : 'FAIL', JSON.stringify(Nt));
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.hpySim(6); return { k: G.hpy409.k, c: G.hpy409.chick }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    await view(); await g(() => { const G = window.__game; G.hpySim(3); });
    for (const [name, dist, pitch] of [['feed', 4.5, .85], ['fly', 5, .35], ['far', 14, .65]]) {
      const o = await g(name => { const G = window.__game; G.hpyHold(false); for (let i = 0; i < 3000 && G.hpy409.st !== 'away'; i++) G.hpySim(.05);
        G.hpyCome(); const want = name === 'fly' ? (k => k.st === 'in' && k.t > 2.2) : (k => k.st === 'perch' && k.t > 2.4); for (let i = 0; i < 400 && !want(G.hpy409); i++) G.hpySim(.05);
        G.hpyHold(true); return G.hpy409; }, name);
      const T = name === 'fly' ? o.pos : o.N; await aim(T[0], T[1], T[2], dist, pitch, name === 'fly' ? o.dir + 1.57 : 0); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.hpy409); console.log('shot', name, JSON.stringify({ st: q.st, t: q.t, count: q.count, wings: q.wings, cw: q.cw, scr: q.scr }));
      await page.screenshot({ path: SP + 'life409-' + name + '.png' });
    }
    await g(() => window.__game.hpyHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('454 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
