// v363: a guillemot chick jumps from a colony ledge on the Bird Island down to the sea at dusk, where its father waits.
// Forced with krnNow(); krnHold(T) + krnStep(sec) stop the scene clock for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life363', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    console.log('closed island', await g(() => window.__game.krnNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(6, true); G.lift345(); G.setEve(.5); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); Object.assign(G.cam, { tx: 61.4, tz: 87, dist: 20, pitch: .55, yaw: 0 }); G.applyCam(); G.bclSim(6); });
    await page.waitForTimeout(1000);
    const T0 = [[61.4, 87], [58.5, 89], [64, 85], [60, 84], [63, 90], [59, 86], [62.5, 83]];
    const start = () => g(T0 => { const G = window.__game; for (const [x, z] of T0) { Object.assign(G.cam, { tx: x, tz: z }); G.applyCam(); const r = G.krnNow(); if (r === 1) return [x, z]; } return G.krn363.why; }, T0);
    const at = await start(); console.log('start', Array.isArray(at) ? 'OK' : 'FAIL', JSON.stringify(at));
    const R = await g(() => { const G = window.__game, WL = .93, o = { steps: 0, minY: 9, fatherDry: 0, seen: {} }; const s0 = G.krn363; o.s0 = { E: s0.E, W: s0.W, Tl: s0.Tl, dist: s0.dist, clr: s0.clr, spot: s0.spot };
      while (G.krn363.st !== 'off' && o.steps < 600) { G.krnStep(.05); const k = G.krn363; if (k.st === 'off') break; o.steps++; o.minY = Math.min(o.minY, k.chick[1]); if (!G.waterAtXZ(k.father[0], k.father[2])) o.fatherDry++; o.last = k; }
      const L = o.last; o.endSea = G.waterAtXZ(L.chick[0], L.chick[2]); o.pair = Math.hypot(L.chick[0] - L.father[0], L.chick[2] - L.father[2]); o.T = L.T; o.jumps = G.krn363.jumps; o.chron = G.krn363.chron; o.splash = L.splash; delete o.last; return o; });
    console.log('SCENE', JSON.stringify(R));
    console.log('jump to the sea', R.jumps === 1 && R.splash && R.endSea && R.s0.clr >= .06 && R.minY > .9 ? 'OK' : 'FAIL');
    console.log('father on the water', R.fatherDry === 0 && R.pair < .3 ? 'OK' : 'FAIL', R.fatherDry, R.pair);
    console.log('scene ends', R.T > 12 && R.T < 17 && R.chron ? 'OK' : 'FAIL', R.T);
    const N = await g(() => { const G = window.__game, n0 = G.krn363.n; for (let q = 0; q < 2400; q++) G.krnStep(.05); return G.krn363.n - n0; }); console.log('natural at dusk', N >= 1 ? 'OK' : 'FAIL', N);
    await g(() => { const G = window.__game; while (G.krn363.st !== 'off') G.krnStep(1); G.setEve(0); }); await page.waitForTimeout(800);
    const Nd = await g(() => { const G = window.__game; const n0 = G.krn363.n; for (let q = 0; q < 1200; q++) G.krnStep(.05); G.setEve(.5); return G.krn363.n - n0; }); await page.waitForTimeout(800); console.log('not by day', Nd === 0 ? 'OK' : 'FAIL', Nd);
    // close-ups: the chick on its ledge, mid-jump (side view), chick and father on the water
    for (const name of ['ledge', 'jump', 'meet']) {
      const o = await g(([name, T0]) => { const G = window.__game; G.krnHold(); let k = 0; while (G.krn363.st !== 'off' && k++ < 40) G.krnStep(1);
        for (const [x, z] of T0) { Object.assign(G.cam, { tx: x, tz: z }); G.applyCam(); if (G.krnNow() === 1) break; }
        const s = G.krn363; const T = name === 'ledge' ? 1.5 : name === 'jump' ? 3.7 + (s.Tl - 3.7) * .45 : s.Tl + 1.9; G.krnHold(T); G.krnStep(T + 1); return Object.assign(G.krn363, { ry: Math.atan2(s.W[0] - s.E[0], s.W[1] - s.E[2]) }); }, [name, T0]);
      const c = o.chick; if (!c) { console.log('shot', name, 'FAIL no scene'); continue; }
      if (name === 'ledge') await aim(c[0], c[1], c[2], 4.2, .42, o.ry); else if (name === 'jump') await aim(c[0], c[1], c[2], 5.5, .3, o.ry + 1.35); else await aim(c[0], c[1] + .1, c[2], 3.6, .45, o.ry + .6);
      await page.waitForTimeout(1500); await hideUI(); const q = await g(() => window.__game.krn363); console.log('shot', name, JSON.stringify({ T: q.T, scr: q.scr, chick: q.chick }));
      await page.screenshot({ path: SP + 'life363-' + name + '.png' });
    }
    await g(() => window.__game.krnHold());
    console.log('help count', await g(() => document.body.innerHTML.includes('408 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
