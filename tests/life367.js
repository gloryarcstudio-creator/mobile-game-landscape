// v367: orcas off the southern lands: a family of three swims past (the bull's fin cuts the water), they roll up and blow,
// and once a pass one spy-hops. Forced with kasNow()/kasSpy(); kasHold(true) + kasStep(sec) stop the scene clock for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life367', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = () => g(() => { const G = window.__game; Object.assign(G.cam, { tx: 52, tz: 88, dist: 24, pitch: .6, yaw: 0 }); G.applyCam(); });
    await home();
    console.log('closed lands', await g(() => window.__game.kasNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const start = () => g(() => { const G = window.__game; for (let q = 0; q < 12; q++) { const r = G.kasNow(); if (r === 1) return 1; } return G.kas367.why || 'fail'; });
    const r0 = await start(); console.log('start', r0 === 1 ? 'OK' : 'FAIL', r0, JSON.stringify((await g(() => window.__game.kas367)).P));
    if (r0 !== 1) return;
    const R = await g(() => { const G = window.__game, k0 = G.kas367, o = { steps: 0, finMax: -9, bodyMin: 9, spyTop: -9, b0: k0.blows, s0: k0.surf, p0: k0.spies, d0: k0.dry, gapMax: 0 };
      while (G.kas367.st !== 'off' && o.steps < 1400) { G.kasStep(.05); const k = G.kas367; if (k.st === 'off') break; o.steps++; const b = k.o[0];
        if (b.s > 2 && b.s < k.P[4] - 2 && b.u < 0 && b.spy === null) { o.finMax = Math.max(o.finMax, b.dy); o.bodyMin = Math.min(o.bodyMin, b.dy); }
        const c = k.o[2], m = k.o[1]; if (c.s > 2 && c.s < k.P[4] - 2) o.gapMax = Math.max(o.gapMax, Math.hypot(c.x - m.x, c.z - m.z)); o.last = k; }
      const L = o.last; o.T = L.T; o.blows = L.blows - o.b0; o.surf = L.surf - o.s0; o.spies = L.spies - o.p0; o.spyTop = L.spyTop; o.dry = L.dry - o.d0; o.chron = G.kas367.chron; o.L = L.P[4]; delete o.last; return o; });
    console.log('PASS', JSON.stringify(R));
    console.log('stays in the sea', R.dry === 0 ? 'OK' : 'FAIL', R.dry);
    console.log('swims just under the water', R.finMax < -.3 && R.bodyMin > -.45 ? 'OK' : 'FAIL', R.finMax, R.bodyMin);
    console.log('rolls up and blows', R.blows >= 4 && R.surf >= 4 && R.chron ? 'OK' : 'FAIL', R.blows, R.surf);
    console.log('one spy-hop, head out', R.spies === 1 && R.spyTop > .35 ? 'OK' : 'FAIL', R.spies, R.spyTop);
    console.log('calf by its mother', R.gapMax < 1.2 ? 'OK' : 'FAIL', R.gapMax);
    console.log('pass ends', R.T > (R.L + 1.5) / .75 && R.T < (R.L + 2) / .75 + 6 ? 'OK' : 'FAIL', R.T, R.L);
    const N = await g(() => { const G = window.__game, n0 = G.kas367.n; for (let q = 0; q < 4400; q++) G.kasStep(.05); return G.kas367.n - n0; }); console.log('natural', N >= 1 ? 'OK' : 'FAIL', N);
    await g(() => { const G = window.__game; while (G.kas367.st !== 'off') G.kasStep(1); Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); });
    const Nn = await g(() => { const G = window.__game, n0 = G.kas367.n; for (let q = 0; q < 4400; q++) G.kasStep(.05); return G.kas367.n - n0; }); console.log('not in the north', Nn === 0 ? 'OK' : 'FAIL', Nn);
    // close-ups: a roll with the spout, the spy-hop (the camera is set first, so the orca turns its chin toward it)
    for (const name of ['blow', 'spy']) {
      await home(); let o = await g(() => { const G = window.__game; G.kasHold(false); for (let q = 0; q < 12; q++) if (G.kasNow() === 1) break; if (G.kas367.st === 'off') return { r: G.kas367.why };
        G.kas367; let k = 0; while (k++ < 400) { G.kasStep(.05); const b = G.kas367.o[0]; if (b.s > 3 && b.u < 0 && !b.spy) break; } return G.kas367; });
      if (!o.P) { console.log('shot', name, 'FAIL', o.r); continue; }
      let b = o.o[0]; await aim(b.x, o.wl, b.z, (o.wl - 1.2) / Math.sin(.42) + 5, .42, b.ry + Math.PI / 2 + .35); await page.waitForTimeout(300);
      if (name === 'blow') o = await g(() => { const G = window.__game; G.kas367; let k = 0; G.kasSpy && 0; const q = () => G.kas367.o[0]; let n = 0; while (n++ < 300 && !(q().u > .36 && q().u < .5)) G.kasStep(.05); G.kasHold(true); return G.kas367; });
      else o = await g(() => { const G = window.__game; G.kasSpy(); let n = 0; while (n++ < 300 && !(G.kas367.o[0].spy !== null && G.kas367.o[0].spy > 2.4)) G.kasStep(.05); G.kasHold(true); return G.kas367; });
      b = o.o[0]; await aim(b.x, o.wl + (name === 'spy' ? .2 : .05), b.z, (o.wl - 1.2) / Math.sin(.42) + (name === 'spy' ? 3.6 : 4.6), .42, (await g(() => window.__game.cam.yaw)));
      await page.waitForTimeout(1200); await hideUI(); const q = await g(() => window.__game.kas367); console.log('shot', name, JSON.stringify({ T: q.T, b: q.o[0], scr: q.scr, spyK: q.spyK }));
      await page.screenshot({ path: SP + 'life367-' + name + '.png' });
    }
    await g(() => window.__game.kasHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('412 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
