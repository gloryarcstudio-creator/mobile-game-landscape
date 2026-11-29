// v408: burrowing owls at three burrows on the Far land meadow: bow, swivel heads, dive in and pop out, hop between burrows.
// Stepped with sycSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life408', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: 0 }); G.applyCam(); }, [x, z, d || 18, p || .7]);
    await view(28, 87.6);
    console.log('closed lands', await g(() => { const G = window.__game; return G.sycSite() === 0 && G.syc408.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    let V = null;
    for (const v of [[28, 87.6], [30, 92], [24, 95], [33, 84], [20, 82], [35, 95]]) { await view(v[0], v[1]); const ok = await g(() => { const G = window.__game; for (const f of ['nshSim', 'atrSim', 'armSim', 'lctSim', 'rhaSim', 'slvSim']) if (G[f]) G[f](1); return G.sycSite(); }); if (ok === 1) { V = v; break; } }
    const A = await g(() => { const G = window.__game; G.sycSim(1.5); return G.syc408; });
    console.log('SITE', JSON.stringify({ V, C: A.C, B: A.B, why: A.why, k: A.k, count: A.count, mounds: A.mounds, near: A.near }));
    const n = A.near, dC = P => P ? Math.hypot(P[0] - A.C[0], P[1] - A.C[1]) : 9;
    const clear = A.B.every(b => (!n.atr || Math.hypot(b[0] - n.atr[0], b[1] - n.atr[1]) >= 4.2) && (!n.arm || Math.hypot(b[0] - n.arm[0], b[1] - n.arm[1]) >= 2) && ['lct', 'rha', 'tts', 'drf', 'kvl'].every(k => !n[k] || Math.hypot(b[0] - n[k][0], b[1] - n[k][1]) >= 3.5) && (!n.nsh || n.nsh.every(p => Math.hypot(b[0] - p[0], b[1] - p[1]) >= 2)));
    console.log('three burrows and four owls on clear flat ground', V && A.count === 4 && A.mounds === 3 && A.k === 1 && clear ? 'OK' : 'FAIL');
    const F = await g(() => { const G = window.__game; G.sycDive(0); G.sycSim(.7); const a = G.syc408; const r1 = { st: a.a[0][0], count: a.count }; G.sycHop(2); G.sycSim(.45); const b = G.syc408; const r2 = { st: b.a[2][0], wings: b.wings }; G.sycSim(6); return { r1, r2, back: G.syc408.a.map(q => q[0]) }; });
    console.log('FORCED', JSON.stringify(F));
    console.log('an owl dives into its burrow, another hops with its wings out', F.r1.st === 'in' && F.r1.count === 3 && F.r2.st === 'hop' && F.r2.wings === 2 ? 'OK' : 'FAIL');
    const B = await g(() => { const G = window.__game; const k0 = G.syc408; let maxW = 0;
      for (let q = 0; q < 2400; q++) { for (const f of ['nshSim', 'atrSim', 'armSim']) if (G[f]) G[f](.05); G.sycSim(.05); maxW = Math.max(maxW, G.syc408.wings); }
      const k = G.syc408; return { dives: k.dives - k0.dives, pops: k.pops - k0.pops, hops: k.hops - k0.hops, bobs: k.bobs - k0.bobs, turns: k.turns - k0.turns, bad: k.bad, clash: k.clash, maxW, count: k.count, chron: k.chron, sites: k.sites - k0.sites, slots: k.a.map(q => q[1] + ':' + q[2]) }; });
    console.log('LIFE', JSON.stringify(B));
    const uniq = new Set(B.slots).size === 4;
    console.log('over two minutes they bow, look round, dive, pop up and hop, never sharing a spot', B.dives >= 4 && B.pops >= 3 && B.hops >= 2 && B.bobs >= 40 && B.turns >= 2 && B.bad === 0 && B.maxW === 2 && B.sites === 0 && uniq && B.chron ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(.9)); await page.waitForTimeout(800);
    const Nt = await g(() => { const G = window.__game; G.sycSim(8); return { count: G.syc408.count, maxIn: G.syc408.maxIn, st: G.syc408.a.map(q => q[0]) }; });
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(800);
    const Dy = await g(() => { const G = window.__game; G.sycSim(8); return { count: G.syc408.count }; });
    console.log('NIGHT', JSON.stringify({ Nt, Dy }));
    console.log('at night they all go under, by day they come out', Nt.count === 0 && Nt.maxIn === 4 && Dy.count >= 3 ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.sycSim(6); return { k: G.syc408.k, c: G.syc408.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    await view(V[0], V[1]); await g(() => { const G = window.__game; G.sycSim(3); });
    for (const [name, dist, pitch] of [['owls', 3.4, .32], ['hop', 3.8, .35], ['far', 12, .6]]) {
      const o = await g(name => { const G = window.__game; G.sycHold(false); for (let i = 0; i < 400 && G.syc408.a.some(q => q[0] !== 'stand'); i++) G.sycSim(.05);
        if (name === 'hop') { for (let n = 0; n < 4; n++) if (G.sycHop(n)) break; G.sycSim(.4); }
        G.sycHold(true); return G.syc408; }, name);
      const B0 = o.B[0]; await aim(o.C[0], B0[2] + .1, o.C[1], dist, pitch, 0); await page.waitForTimeout(150); await hideUI();
      const q = await g(() => window.__game.syc408); console.log('shot', name, JSON.stringify({ a: q.a.map(x => x[0]), count: q.count, wings: q.wings, scr: q.scr }));
      await page.screenshot({ path: SP + 'life408-' + name + '.png' });
    }
    await g(() => window.__game.sycHold(false));
    console.log('help count and renamed sloth row', await g(() => document.body.innerHTML.includes('453 записи') && document.body.innerHTML.includes('Ленивец Дальней земли')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
