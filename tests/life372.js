// v372: peregrine falcons over the Bird Island: the male brings prey from the sea and drops it, the female rolls belly up and catches it,
// then eats on the crag. Stepped with prgHold/prgStep/prgSim.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life372', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    const home = (d, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: 61.4, tz: 89, dist: a[0], pitch: .7, yaw: a[1] || 0 }); G.applyCam(); }, [d, yaw]);
    await home(20);
    console.log('closed lands', await g(() => window.__game.prgNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.revealLand(6, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const runs = [];
    for (const yaw of [0, 1.6, 3.1, -1.6]) {
      await home(20, yaw);
      const r = await g(() => { const G = window.__game, s = G.prgNow(); if (s !== 1) return { s }; G.prgHold(true); const a = G.prg372, out = { s, clr: a.clr, clr2: a.clr2, P: a.P, Q: a.Q, D: a.D, F0: a.F0 };
        G.prgStep(4.9); out.pre = G.prg372.caught; G.prgStep(.2); const c = G.prg372; out.caught = c.caught; out.gap = c.gap; out.T = c.T;
        G.prgStep(4.2); const b = G.prg372; out.home = Math.hypot(b.fp[0] - b.P[0], b.fp[1] - b.P[1], b.fp[2] - b.P[2]); out.preyNear = Math.hypot(b.prey[0] - b.fp[0], b.prey[2] - b.fp[2]);
        G.prgStep(5); const m = G.prg372; out.maleR = Math.hypot(m.mp[0] - 61.4, m.mp[2] - 87); out.maleY = m.mp[1];
        G.prgStep(12); out.end = G.prg372.st; G.prgHold(false); return out; });
      runs.push(r); console.log('RUN', yaw, JSON.stringify(r));
    }
    const ok = runs.filter(r => r.s === 1);
    console.log('starts from every side', ok.length === 4 ? 'OK' : 'FAIL');
    console.log('paths clear the ground', ok.every(r => r.clr >= .25 && r.clr2 >= .25) ? 'OK' : 'FAIL');
    console.log('catch in the air', ok.every(r => !r.pre && r.caught && r.gap < .2) ? 'OK' : 'FAIL');
    console.log('back on the crag with the prey', ok.every(r => r.home < .05 && r.preyNear < .3 && r.preyNear > .15) ? 'OK' : 'FAIL');
    console.log('male circles then the pass ends', ok.every(r => r.maleR > 1.5 && r.maleR < 4.5 && r.end === 'off') ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game, n0 = G.prg372.n; G.prgSim(140); const a = G.prg372; return { n: a.n - n0, st: a.st, chron: a.chron, catches: a.catches, calls: a.calls }; });
    console.log('starts by itself', N.n >= 1 && N.chron && N.calls > 0 ? 'OK' : 'FAIL', JSON.stringify(N));
    await g(() => { const G = window.__game; G.prgSim(30); G.setEve(1); }); await page.waitForTimeout(1500);
    const X = await g(() => { const G = window.__game, ev = G.eve, n0 = G.prg372.n; G.prgSim(160); const n1 = G.prg372.n; G.setEve(0); G.prgSim(30); Object.assign(G.cam, { tx: 30, tz: 40 }); G.applyCam(); const n2 = G.prg372.n; G.prgSim(160); return { ev: +ev.toFixed(2), night: n1 - n0, far: G.prg372.n - n2 }; });
    await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500);
    console.log('not at night or far away', X.ev > .8 && X.night === 0 && X.far === 0 ? 'OK' : 'FAIL', JSON.stringify(X));
    // shots
    await home(20, 0); const S = await g(() => { const G = window.__game; G.prgNow(); G.prgHold(true); return G.prg372; });
    const yawV = Math.atan2(S.Q[0] - S.P[0], S.Q[2] - S.P[2]);
    for (const [name, T, pt, dd, tgt] of [['approach', 3.3, .3, 7, 'D'], ['catch', 5.04, .25, 4.5, 'F0'], ['crag', 12, .5, 3.2, 'P']]) {
      const q = await g(T => { const G = window.__game; G.prgHold(false); G.prgHold(true); const t0 = G.prg372.T; G.prgStep(T - t0); return G.prg372; }, T);
      const p = tgt === 'D' ? q.D : tgt === 'F0' ? q.F0 : q.P;
      await aim(p[0], p[1], p[2], (p[1] - 1.2) / Math.sin(pt) + dd, pt, yawV); await page.waitForTimeout(1500); await hideUI();
      const r = await g(() => window.__game.prg372); console.log('shot', name, JSON.stringify({ T: r.T, scr: r.scr, caught: r.caught, gap: r.gap }));
      await page.screenshot({ path: SP + 'life372-' + name + '.png' });
    }
    await g(() => window.__game.prgHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('417 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
