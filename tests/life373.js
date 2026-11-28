// v373: flying fish off the southern shores: a school bursts out of the sea, spreads its fins and glides over the waves.
// Stepped with lrbHold/lrbStep/lrbSim.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life373', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = (yaw) => g(y => { const G = window.__game; Object.assign(G.cam, { tx: 52, tz: 88, dist: 24, pitch: .6, yaw: y || 0 }); G.applyCam(); }, yaw);
    await home(0);
    console.log('closed lands', await g(() => window.__game.lrbNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const runs = [];
    for (const yaw of [0, .8, -.8, 0]) {
      await home(yaw);
      const r = await g(() => { const G = window.__game; let s = G.lrbNow(); for (let k = 0; k < 4 && s !== 1; k++) s = G.lrbNow(); if (s !== 1) return { s }; G.lrbHold(true); const a = G.lrb373, out = { s, P: a.P, h: a.h, two: a.two, end: a.end };
        G.lrbStep(1.0); const b = G.lrb373; out.air1 = b.air; out.drops1 = b.drops; G.lrbStep(9); const c = G.lrb373; out.st = c.st; out.maxH = c.maxH; out.maxS = c.maxS; out.dry = c.dry; out.splash = c.splash; G.lrbHold(false); return out; });
      runs.push(r); console.log('RUN', yaw, JSON.stringify(r));
    }
    const ok = runs.filter(r => r.s === 1);
    console.log('starts from every side', ok.length === 4 ? 'OK' : 'FAIL');
    console.log('fish glide over the sea', ok.every(r => r.air1 >= 3 && r.drops1 > 0 && r.maxH > .25 && r.maxH < .5 && r.maxS > 3 && r.maxS < 8.2 && r.dry === 0) ? 'OK' : 'FAIL');
    console.log('all splash in and the school ends', ok.every(r => r.splash === 7 && r.st === 'off') ? 'OK' : 'FAIL');
    console.log('some fish glide twice', ok.reduce((a, r) => a + r.two, 0) >= 6 ? 'OK' : 'FAIL');
    await home(0); const N = await g(() => { const G = window.__game, n0 = G.lrb373.n; G.lrbSim(100); const a = G.lrb373; return { n: a.n - n0, chron: a.chron }; });
    console.log('starts by itself', N.n >= 1 && N.chron ? 'OK' : 'FAIL', JSON.stringify(N));
    await g(() => { const G = window.__game; G.lrbSim(12); G.setEve(1); }); await page.waitForTimeout(1500);
    const X = await g(() => { const G = window.__game, ev = G.eve; G.lrbSim(12); const n0 = G.lrb373.n; G.lrbSim(90); const n1 = G.lrb373.n; G.setEve(0); G.lrbSim(12); Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); const n2 = G.lrb373.n; G.lrbSim(90); return { ev: +ev.toFixed(2), night: n1 - n0, far: G.lrb373.n - n2 }; });
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    console.log('not at night or in the north', X.ev > .85 && X.night === 0 && X.far === 0 ? 'OK' : 'FAIL', JSON.stringify(X));
    // shots: across the view, from behind the school's line
    await home(0); const S = await g(() => { const G = window.__game; for (let k = 0; k < 6 && G.lrbNow() !== 1; k++); G.lrbHold(true); return G.lrb373; });
    for (const [name, T, pt, dd] of [['wide', 1.3, .45, 9], ['close', 1.1, .3, 3.2], ['taxi', .3, .3, 3.2]]) {
      const q = await g(T => { const G = window.__game; const t0 = G.lrb373.T; if (T > t0) G.lrbStep(T - t0); return G.lrb373; }, T);
      const p = q.fp || q.P, wl = q.wl;
      await aim(p[0], wl, p[1], (wl - 1.2) / Math.sin(pt) + dd, pt, q.h - Math.PI / 2 + .5); await page.waitForTimeout(1500); await hideUI();
      const r = await g(() => window.__game.lrb373); console.log('shot', name, JSON.stringify({ T: r.T, air: r.air, alive: r.alive, scr: r.scr }));
      await page.screenshot({ path: SP + 'life373-' + name + '.png' });
      if (name === 'close') { await home(0); await g(() => { const G = window.__game; for (let k = 0; k < 6 && G.lrbNow() !== 1; k++); G.lrbHold(true); }); }
    }
    await g(() => window.__game.lrbHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('418 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
