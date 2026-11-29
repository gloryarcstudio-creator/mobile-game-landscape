// v386: a stream of monarch butterflies crosses the Far land now and then.
// Stepped with mnrSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life386', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const view = (x, z, d, p) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: 0 }); G.applyCam(); }, [x, z, d || 20, p || .7]);
    await view(28, 87.6);
    console.log('closed lands', await g(() => window.__game.mnrGo()) === 0 ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    await view(28, 87.6);
    const A0 = await g(() => { const G = window.__game; const h = G.mnr386.here; G.mnrSim(24); return { here: h, m: G.mnr386 }; });
    console.log('FIRST', JSON.stringify(A0));
    console.log('a stream comes by itself', A0.here && A0.m.streams === 1 && A0.m.st === 'on' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.mnrSim(40); G.mnrReset(); });
    const B = await g(() => { const G = window.__game, ok = G.mnrGo(); G.mnrSim(9); const a = G.mnr386; G.mnrSim(30); const b = G.mnr386; return { ok, a, b }; });
    console.log('STREAM', JSON.stringify(B.a)); console.log('END', JSON.stringify({ st: B.b.st, alive: B.b.alive, count: B.b.count }));
    const ca = B.a.c ? Math.abs((28 - B.a.c[0]) * B.a.u[1] - (87.6 - B.a.c[1]) * B.a.u[0]) : 99;
    console.log('a river of butterflies crosses the view', B.ok === 1 && B.a.alive > 60 && B.a.count === B.a.alive && B.a.wings === B.a.alive && ca < 4 && B.a.chron ? 'OK' : 'FAIL', ca.toFixed(2));
    console.log('they fly above the ground', B.a.minClr > .3 ? 'OK' : 'FAIL', B.a.minClr);
    console.log('and fly away', B.b.st === 'off' && B.b.count === 0 ? 'OK' : 'FAIL');
    const C = await g(() => { const G = window.__game, n0 = G.mnr386.streams; G.mnrSim(110); return G.mnr386.streams - n0; });
    console.log('again later', C >= 1 ? 'OK' : 'FAIL', C);
    await g(() => window.__game.mnrSim(40));
    const N = await g(() => { const G = window.__game, n0 = G.mnr386.streams; Object.assign(G.cam, { tx: 30, tz: 40, dist: 20 }); G.applyCam(); G.mnrSim(130); return { d: G.mnr386.streams - n0, here: G.mnr386.here }; });
    console.log('none in the north', N.d === 0 && !N.here ? 'OK' : 'FAIL', JSON.stringify(N));
    await view(28, 87.6); await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, ev = G.eve, n0 = G.mnr386.streams; G.mnrSim(130); return { ev: +ev.toFixed(2), d: G.mnr386.streams - n0 }; });
    console.log('none at night', E.ev > .7 && E.d === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    for (const [name, d, p, T] of [['wide', 16, .5, 10], ['close', 9, .25, 4], ['top', 12, 1.0, 4]]) {
      await view(28, 87.6, d, p); const q = await g(T => { const G = window.__game; G.mnrSim(40); G.mnrGo(); G.mnrSim(T); return G.mnr386; }, T);
      if (name === 'close' && q.c) await aim(q.c[0], 1.6, q.c[1], 9, p, Math.atan2(-q.u[1], q.u[0]));
      await page.waitForTimeout(500); await hideUI();
      const r = await g(() => window.__game.mnr386); console.log('shot', name, JSON.stringify({ alive: r.alive, scr: r.scr }));
      await page.screenshot({ path: SP + 'life386-' + name + '.png' });
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('431 запись')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
