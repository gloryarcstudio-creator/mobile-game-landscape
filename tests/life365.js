// v365: an eagle owl glides in to the highest rock of the Far land near the view at dusk, hoots, turns its head and flies off.
// Forced with filNow()/filHoot(); filHold(true) + filStep(sec) stop the scene clock for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life365', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const aim = (x, y, z, dist, pitch, yaw) => g(a => { const G = window.__game, sh = (a[1] - 1.2) / Math.tan(a[4]); Object.assign(G.cam, { tx: a[0] - Math.sin(a[5]) * sh, tz: a[2] - Math.cos(a[5]) * sh, dist: a[3], pitch: a[4], yaw: a[5] }); G.applyCam(); }, [x, y, z, dist, pitch, yaw]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    await g(() => { const G = window.__game; Object.assign(G.cam, { tx: 8.1, tz: 85.6, dist: 22, pitch: .55, yaw: 0 }); G.applyCam(); });
    console.log('closed land', await g(() => window.__game.filNow()) === 'closed' ? 'OK' : 'FAIL');
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(.6); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); }); await page.waitForTimeout(2000);
    const r0 = await g(() => window.__game.filNow()); console.log('start', r0 === 1 ? 'OK' : 'FAIL', r0, JSON.stringify(await g(() => window.__game.fil365)));
    if (r0 !== 1) return;
    const R = await g(() => { const G = window.__game, o = { steps: 0, landErr: 9 }; const f0 = G.fil365; o.f0 = { P: f0.P, A: f0.A, D: f0.D, clr: f0.clr, clr2: f0.clr2, stay: f0.stay };
      while (G.fil365.st !== 'off' && o.steps < 2000) { G.filStep(.05); const f = G.fil365; if (f.st === 'off') break; o.steps++; if (f.T > 3.6 && f.T < 4) o.landErr = Math.min(o.landErr, Math.hypot(f.pos[0] - f.P[0], f.pos[1] - f.P[1], f.pos[2] - f.P[2])); o.last = f; }
      const L = o.last; o.T = L.T; o.hoots = L.hoots; o.turns = L.turns; o.chron = G.fil365.chron; delete o.last; return o; });
    console.log('SCENE', JSON.stringify(R));
    console.log('way in and out clear', R.f0.clr >= .15 && R.f0.clr2 >= .15 ? 'OK' : 'FAIL');
    console.log('lands on the rock', R.landErr < .02 ? 'OK' : 'FAIL', R.landErr);
    console.log('hoots and turns', R.hoots >= 4 && R.turns >= 3 && R.chron ? 'OK' : 'FAIL', R.hoots, R.turns);
    console.log('scene ends', R.T > 47 && R.T < 69 ? 'OK' : 'FAIL', R.T);
    const N = await g(() => { const G = window.__game, n0 = G.fil365.n; for (let q = 0; q < 2400; q++) G.filStep(.05); return G.fil365.n - n0; }); console.log('natural at dusk', N >= 1 ? 'OK' : 'FAIL', N);
    await g(() => { const G = window.__game; while (G.fil365.st !== 'off') G.filStep(1); G.setEve(0); }); await page.waitForTimeout(800);
    const Nd = await g(() => { const G = window.__game, n0 = G.fil365.n; for (let q = 0; q < 2400; q++) G.filStep(.05); return G.fil365.n - n0; }); console.log('not by day', Nd === 0 ? 'OK' : 'FAIL', Nd);
    await g(() => window.__game.setEve(.6)); await page.waitForTimeout(800);
    // close-ups: gliding in, hooting on the rock, the same at night (eyes). applyCam looks at y 1.2, so a point at height y needs
    // dist (y-1.2)/sin(pitch) + the wanted distance for the camera to be above it and close.
    const fresh = () => g(() => { const G = window.__game; G.filHold(false); let k = 0; while (G.fil365.st !== 'off' && k++ < 90) G.filStep(1); Object.assign(G.cam, { tx: 8.1, tz: 85.6 }); G.applyCam(); const r = G.filNow(); if (r !== 1) return { r }; G.filHold(true); return G.fil365; });
    for (const name of ['fly', 'hoot', 'night']) { // night: the eyes stay bright
      if (name === 'night') { await g(() => window.__game.setEve(.95)); await page.waitForTimeout(800); }
      let o = await fresh(); if (!o.P) { console.log('shot', name, 'FAIL', o.r); continue; }
      if (name === 'fly') { o = await g(() => { const G = window.__game; G.filStep(1.6); return G.fil365; }); const yaw = Math.atan2(o.A[2] - o.P[2], -(o.A[0] - o.P[0])); await aim(o.pos[0], o.pos[1], o.pos[2], (o.pos[1] - 1.2) / Math.sin(.8) + 3, .8, yaw); }
      else { await g(() => window.__game.filStep(4)); await aim(o.P[0], o.P[1] + .35, o.P[2], (o.P[1] + .35 - 1.2) / Math.sin(.35) + 2.4, .35, .4); o = await g(() => { const G = window.__game; G.filStep(2.5); G.filHoot(); G.filStep(.45); return G.fil365; }); }
      await page.waitForTimeout(1500); await hideUI(); const q = await g(() => window.__game.fil365); console.log('shot', name, JSON.stringify({ T: q.T, scr: q.scr, hoot: q.hoot, sw: q.sw }));
      await page.screenshot({ path: SP + 'life365-' + name + '.png' });
    }
    await g(() => window.__game.filHold(false));
    console.log('help count', await g(() => document.body.innerHTML.includes('410 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
