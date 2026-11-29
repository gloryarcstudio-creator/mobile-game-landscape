// v392: a kettle of condors circles over the Far land in a thermal, then glides away; shadows sweep the ground.
// Stepped with cndSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life392', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: a[2] }); G.applyCam(); }, [d || 22, p || .6, yaw || 0]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.cndGo() === 0 && G.cnd392.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2500);
    await view();
    const A = await g(() => { const G = window.__game, n0 = G.cnd392.n; G.cndSim(26); return { d: G.cnd392.n - n0, k: G.cnd392 }; });
    console.log('a kettle comes by itself', A.d === 1 && A.k.st === 'on' && A.k.here ? 'OK' : 'FAIL', A.d, A.k.st);
    const B = await g(() => { const G = window.__game; G.cndSim(60); G.cndReset(); const ok = G.cndGo(); G.cndSim(10); const a = G.cnd392; G.cndSim(8); const b = G.cnd392; let n = 0; while (G.cnd392.st === 'on' && n++ < 1200) G.cndSim(.05); return { ok, a, b, end: G.cnd392, secs: 18 + n * .05 }; });
    console.log('KETTLE', JSON.stringify({ Tc: B.a.Tc, base: B.a.base, b: B.a.b, leaveAt: B.a.leaveAt }));
    console.log('five condors circle the thermal', B.ok === 1 && B.a.b.every(q => q.st === 'circle' && q.dC > 1.1 && q.dC < 2.6) && B.a.count === 5 && B.a.shadows === 5 && B.a.chron ? 'OK' : 'FAIL');
    console.log('rising as they circle', B.b.b.every((q, i) => q.st !== 'circle' || q.y > B.a.b[i].y + .2) ? 'OK' : 'FAIL');
    console.log('high above the ground', B.end.minClr > 1.8 ? 'OK' : 'FAIL', B.end.minClr);
    console.log('then they glide away', B.end.st === 'off' && B.end.count === 0 && B.secs > 30 && B.secs < 60 ? 'OK' : 'FAIL', B.secs);
    const C = await g(() => { const G = window.__game, n0 = G.cnd392.n; G.cndSim(125); return G.cnd392.n - n0; });
    console.log('again later', C >= 1 ? 'OK' : 'FAIL', C);
    await g(() => { const G = window.__game; let n = 0; while (G.cnd392.st === 'on' && n++ < 2000) G.cndSim(.05); });
    const N = await g(() => { const G = window.__game, n0 = G.cnd392.n; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.cndSim(130); return { d: G.cnd392.n - n0, here: G.cnd392.here }; });
    console.log('none in the north', N.d === 0 && !N.here ? 'OK' : 'FAIL', JSON.stringify(N));
    await view(); await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, n0 = G.cnd392.n; G.cndSim(130); return { ev: +G.eve.toFixed(2), d: G.cnd392.n - n0 }; });
    console.log('none at night', E.ev > .75 && E.d === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    for (const [name, d, p] of [['kettle', 22, .6], ['close', 14, .45], ['shadows', 16, 1.1]]) {
      await view(d, p); const o = await g(() => { const G = window.__game; G.cndGo(); G.cndSim(12); return G.cnd392; });
      if (name === 'close' && o.Tc) await g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1] + 3 }); G.applyCam(); }, o.Tc);
      if (name === 'shadows' && o.Tc) await g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1] }); G.applyCam(); }, o.Tc);
      await page.waitForTimeout(400); await hideUI(); const q = await g(() => window.__game.cnd392); console.log('shot', name, JSON.stringify({ st: q.st, scr: q.scr }));
      await page.screenshot({ path: SP + 'life392-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('437 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
