// v395: a giant anteater on a meadow of the Far land: it ambles between termite mounds, tears one open, flicks its tongue in,
// and after every second meal lies down under its tail. Stepped with atrSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life395', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 28, tz: 87.6, dist: a[0], pitch: a[1], yaw: 0 }); G.applyCam(); }, [d || 20, p || .7]);
    await view();
    console.log('closed lands', await g(() => { const G = window.__game; return G.atrSite() === 0 && G.atr395.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(4000);
    await view();
    const A = await g(() => { const G = window.__game; G.atrSim(4); return G.atr395; });
    console.log('SITE', JSON.stringify({ C: A.C, arm: A.arm, drf: A.drf, rha: A.rha, why: A.why, k: A.k, a: A.a, m: A.m }));
    const dd = (P) => P && A.C ? Math.hypot(A.C[0] - P[0], A.C[1] - P[1]) : 9;
    const md = A.m.length === 3 ? Math.min(Math.hypot(A.m[0].x - A.m[1].x, A.m[0].z - A.m[1].z), Math.hypot(A.m[0].x - A.m[2].x, A.m[0].z - A.m[2].z), Math.hypot(A.m[1].x - A.m[2].x, A.m[1].z - A.m[2].z)) : 0;
    console.log('an anteater and three mounds on the meadow', A.C && A.k === 1 && A.count === 1 && A.mounds === 3 && md >= 1.7 && dd(A.arm) >= 4.5 && dd(A.drf) >= 4.5 && dd(A.rha) >= 4.5 ? 'OK' : 'FAIL', md, dd(A.arm));
    const B = await g(() => { const G = window.__game; G.atrReset(); const k0 = G.atr395, f0 = k0.feeds, r0 = k0.rests, s0 = k0.strikes; let far = 0, bugs = 0, tng = 0, sts = {}, scar = 0, tgs = {};
      for (let q = 0; q < 2400; q++) { G.atrSim(.05); const k = G.atr395; far = Math.max(far, k.a.dC); sts[k.a.st] = 1; tgs[k.a.tg] = 1; bugs = Math.max(bugs, k.bugs); tng = Math.max(tng, k.a.tng); for (const o of k.m) scar = Math.max(scar, o.scar); }
      const k = G.atr395; return { feeds: k.feeds - f0, rests: k.rests - r0, strikes: k.strikes - s0, bad: k.bad, cross: k.cross, far, bugs, tng, scar, sts: Object.keys(sts).join(','), tgs: Object.keys(tgs).join(','), chron: k.chron }; });
    console.log('WANDER', JSON.stringify(B));
    console.log('it stays on the meadow and walks round the mounds', B.bad === 0 && B.cross === 0 && B.far <= 4.2 && B.far > .8 ? 'OK' : 'FAIL');
    console.log('it tears mounds and licks termites', B.feeds >= 4 && B.strikes >= 6 && B.bugs >= 5 && B.tng > .9 && B.scar > .7 && B.tgs.split(',').filter(x => x !== '-1').length >= 2 && B.chron ? 'OK' : 'FAIL');
    console.log('it rests under its tail', B.rests >= 2 && B.sts.includes('rest') ? 'OK' : 'FAIL');
    await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game; G.atrSim(3); return { ev: +G.eve.toFixed(2), k: G.atr395.k, c: G.atr395.count }; });
    console.log('not at night', E.ev > .75 && E.k === 0 && E.c === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    const N = await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.atrSim(6); return { k: G.atr395.k, c: G.atr395.count }; });
    console.log('none in the north', N.k === 0 && N.c === 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    for (const name of ['feed', 'rest', 'side']) {
      await view(); const o = await g(name => { const G = window.__game; G.atrSim(3); let n = 0; const want = name === 'side' ? 'feed' : name;
        while (n++ < 3000 && G.atr395.a.st !== want) G.atrSim(.05); G.atrSim(want === 'feed' ? 2.6 : 2); return G.atr395; }, name);
      const a = o.a;
      if (name === 'feed') await aim(a.x, 1.5, a.z, 5, .95, 0.6); else await aim(a.x, 1.5, a.z, 5, .55, Math.atan2(23.5 - a.x, 88.8 - a.z));
      await page.waitForTimeout(250); await hideUI();
      const q = await g(() => window.__game.atr395); console.log('shot', name, JSON.stringify({ st: q.a.st, tng: q.a.tng, scr: q.scr }));
      await page.screenshot({ path: SP + 'life395-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('440 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
