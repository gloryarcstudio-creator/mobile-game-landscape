// v387: a whale shark swims past the southern lands at the surface and filter-feeds on a plankton patch.
// Forced with wshNow(); wshHold(true) + wshStep(sec) stop the scene clock for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life387', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = () => g(() => { const G = window.__game; Object.assign(G.cam, { tx: 52, tz: 88, dist: 24, pitch: .6, yaw: 0 }); G.applyCam(); });
    await home();
    console.log('closed lands', await g(() => { const G = window.__game; return G.wshNow() === 0 && G.wsh387.why === 'closed'; }) ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    await home();
    const start = () => g(() => { const G = window.__game; for (let q = 0; q < 12; q++) { if (G.wshNow() === 1) return 1; } return G.wsh387.why || 'fail'; });
    const r0 = await start(); console.log('start', r0 === 1 ? 'OK' : 'FAIL', r0, JSON.stringify((await g(() => window.__game.wsh387)).P));
    if (r0 !== 1) return;
    const R = await g(() => { const G = window.__game, k0 = G.wsh387, o = { steps: 0, finMin: 9, finMax: -9, backMin: 9, backMax: -9, pil: 9, gapeAfter: -1, d0: k0.dry, f0: k0.feeds, e0: k0.eaten, r0: k0.ripples, sp0: k0.specks };
      while (o.steps < 2400) { G.wshStep(.05); const k = G.wsh387; if (k.st === 'off') break; o.steps++;
        if (k.s > 2 && k.s < k.P.L - 2 && k.count) { if (k.gape < .05) { o.finMin = Math.min(o.finMin, k.finTop); o.finMax = Math.max(o.finMax, k.finTop); o.backMin = Math.min(o.backMin, k.y - k.wl); o.backMax = Math.max(o.backMax, k.y - k.wl); } o.pil = Math.min(o.pil, k.pilots); }
        if (k.s + 1 > k.sK + 2.6 && o.gapeAfter < 0) o.gapeAfter = k.gape; o.last = k; }
      const L = o.last; o.T = L.T; o.Lp = L.P.L; o.dry = L.dry - o.d0; o.feeds = L.feeds - o.f0; o.eaten = L.eaten - o.e0; o.ripples = L.ripples - o.r0; o.maxGape = L.maxGape; o.chron = G.wsh387.chron; o.end = G.wsh387; delete o.last; return o; });
    console.log('PASS', JSON.stringify(R));
    console.log('stays in the sea', R.dry === 0 ? 'OK' : 'FAIL', R.dry);
    console.log('back at the surface, dorsal fin out', R.backMin > -.17 && R.backMax < -.1 && R.finMin > .15 ? 'OK' : 'FAIL', R.backMin, R.backMax, R.finMin);
    console.log('opens its mouth at the plankton and eats it', R.maxGape > .9 && R.feeds === 1 && R.eaten >= 20 && R.chron ? 'OK' : 'FAIL', R.maxGape, R.feeds, R.eaten);
    console.log('closes it again', R.gapeAfter >= 0 && R.gapeAfter < .5 ? 'OK' : 'FAIL', R.gapeAfter);
    console.log('pilot fish ahead', R.pil === 6 ? 'OK' : 'FAIL', R.pil);
    console.log('wake ripples', R.ripples >= 10 ? 'OK' : 'FAIL', R.ripples);
    console.log('pass ends', R.end.st === 'off' && R.end.count === 0 && R.end.specks === 0 && R.T > R.Lp / .5 && R.T < R.Lp / .5 + 12 ? 'OK' : 'FAIL', R.T, R.Lp);
    const N = await g(() => { const G = window.__game, n0 = G.wsh387.n; for (let q = 0; q < 4400; q++) G.wshStep(.05); return G.wsh387.n - n0; }); console.log('natural', N >= 1 ? 'OK' : 'FAIL', N);
    await g(() => { const G = window.__game; while (G.wsh387.st !== 'off') G.wshStep(1); Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); });
    const Nn = await g(() => { const G = window.__game, n0 = G.wsh387.n; for (let q = 0; q < 4400; q++) G.wshStep(.05); return G.wsh387.n - n0; }); console.log('not in the north', Nn === 0 ? 'OK' : 'FAIL', Nn);
    await home(); await g(() => window.__game.setEve(1)); await page.waitForTimeout(1500);
    const E = await g(() => { const G = window.__game, n0 = G.wsh387.n; for (let q = 0; q < 4400; q++) G.wshStep(.05); return { ev: +G.eve.toFixed(2), d: G.wsh387.n - n0 }; });
    console.log('not at night', E.ev > .8 && E.d === 0 ? 'OK' : 'FAIL', JSON.stringify(E));
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    for (const name of ['swim', 'feed', 'top']) {
      await home(); const o = await g(name => { const G = window.__game; G.wshHold(false); for (let q = 0; q < 12; q++) if (G.wshNow() === 1) break; if (G.wsh387.st === 'off') return { r: G.wsh387.why };
        let n = 0; if (name === 'feed') { while (n++ < 900 && G.wsh387.gape < .92) G.wshStep(.05); } else while (n++ < 900 && G.wsh387.s < 3.2) G.wshStep(.05);
        G.wshHold(true); return G.wsh387; }, name);
      if (!o.P) { console.log('shot', name, 'FAIL', o.r); continue; }
      const fx = o.x + o.P.dx * .5, fz = o.z + o.P.dz * .5, d0 = (o.wl - 1.2) / Math.sin(.42);
      if (name === 'swim') await aim(fx, o.wl, fz, d0 + 6, .42, o.ry + Math.PI / 2 + .35);
      else if (name === 'feed') await aim(o.x + o.P.dx * 1.1, o.wl + .1, o.z + o.P.dz * 1.1, d0 + 4.6, .42, o.ry + .75);
      else await aim(fx, o.wl, fz, (o.wl - 1.2) / Math.sin(1.0) + 6.5, 1.0, o.ry + Math.PI / 2);
      await page.waitForTimeout(1200); await hideUI(); const q = await g(() => window.__game.wsh387); console.log('shot', name, JSON.stringify({ s: q.s, gape: q.gape, specks: q.specks, scr: q.scr }));
      await page.screenshot({ path: SP + 'life387-' + name + '.png' });
    }
    await g(() => window.__game.wshHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('432 записи')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
