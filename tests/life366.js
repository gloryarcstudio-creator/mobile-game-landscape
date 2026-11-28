// v366: the red deer fawn races in circles around its mother on the Far land, then suckles at her side.
// Forced with fwnNow(); the herd is stepped with derSim(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const pg = await run('life366', 1280, 800, async (page) => {
    const g = (f, a) => page.evaluate(f, a);
    const hideUI = () => g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint', 'nameSheet', 'explore73']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
    const cam = (tx, tz, dist, pitch, yaw) => g(a => { const G = window.__game; Object.assign(G.cam, { tx: a[0], tz: a[1], dist: a[2], pitch: a[3], yaw: a[4] }); G.applyCam(); }, [tx, tz, dist, pitch, yaw || 0]);
    const save = fs.readFileSync(require('path').join(__dirname, 'save344.json'), 'utf8');
    await g(t => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', t); }, save); await page.reload(); await page.waitForTimeout(9000); await hideUI();
    await g(() => { const G = window.__game; G.revealLand(5, true); G.lift345(); G.setEve(0); try { G.weather('clear', 999); } catch (e) {} G.festEnd(); Object.assign(G.cam, { tx: 14, tz: 88, dist: 18, pitch: .55, yaw: .4 }); G.applyCam(); });
    await page.waitForTimeout(1500);
    const start = () => g(() => { const G = window.__game; for (let q = 0; q < 30; q++) { const r = G.fwnNow(); if (r === 1) return 1; if (r === 'noherd' || r === 'ground' || r === 'far') G.derReset(); G.derSim(1); } return G.fwn366.why || 'fail'; });
    const r0 = await start(); console.log('start', r0 === 1 ? 'OK' : 'FAIL', r0);
    const R = await g(() => { const G = window.__game, o = { steps: 0, sts: {}, runMin: 9, runMax: 0, momMove: 0, nurseD: 9, face: 9, lapsS: G.fwn366.laps }; const m0 = G.fwn366.mom;
      while (o.steps < 900) { G.derSim(.05); const f = G.fwn366; o.steps++; if (!f.st) break; o.sts[f.st] = (o.sts[f.st] || 0) + 1;
        if (f.st === 'run') { o.runMin = Math.min(o.runMin, f.dist); o.runMax = Math.max(o.runMax, f.dist); o.momMove = Math.max(o.momMove, Math.hypot(f.mom[0] - m0[0], f.mom[1] - m0[1])); }
        if (f.st === 'nurse') { o.nurseD = Math.min(o.nurseD, f.dist); let da = f.fawn[2] - f.mom[2] - Math.PI; da = Math.atan2(Math.sin(da), Math.cos(da)); o.face = Math.min(o.face, Math.abs(da)); } }
      const f = G.fwn366; o.laps = f.laps - o.lapsS; o.nurses = f.nurses; o.chron = f.chron; o.end = f.st; o.runT = f.runT; return o; });
    console.log('GAME', JSON.stringify(R));
    console.log('laps around her', R.sts.run > 40 && R.runMin > .25 && R.runMax < 1.4 && R.momMove < .2 && R.laps === 1 ? 'OK' : 'FAIL');
    console.log('suckles at her side', R.sts.nurse > 60 && R.nurseD < .3 && R.face < .5 && R.chron ? 'OK' : 'FAIL');
    console.log('ends', R.end === null && R.runT === 0 ? 'OK' : 'FAIL');
    const N = await g(() => { const G = window.__game, n0 = G.fwn366.n; while (G.fwn366.st) G.derSim(1); for (let q = 0; q < 8; q++) G.derSim(40); return [G.fwn366.n - n0, G.fwn366.tries, G.fwn366.ground, G.fwn366.why, G.fwn366.cool]; }); console.log('natural', N[0] >= 1 ? 'OK' : 'FAIL', JSON.stringify(N));
    // a fright ends the game
    const S = await g(() => { const G = window.__game; for (let q = 0; q < 40 && G.fwn366.runT > 0; q++) G.derSim(1); let r = 0; for (let q = 0; q < 20 && r !== 1; q++) { r = G.fwnNow(); if (r !== 1) { if (r === 'noherd' || r === 'ground' || r === 'far') G.derReset(); G.derSim(1); } } if (r !== 1) return { r }; G.derSim(.5); const sc = G.derScare(); G.derSim(.1); return { r, sc, st: G.fwn366.st }; });
    console.log('fright ends it', S.r === 1 && S.sc && S.st === null ? 'OK' : 'FAIL', JSON.stringify(S));
    // close-ups: racing round her, suckling
    for (const name of ['race', 'suckle']) {
      const o = await g(name => { const G = window.__game; for (let q = 0; q < 40 && G.fwn366.runT > 0; q++) G.derSim(1); let r = 0; for (let q = 0; q < 20 && r !== 1; q++) { r = G.fwnNow(); if (r !== 1) { if (r === 'noherd' || r === 'ground' || r === 'far') G.derReset(); G.derSim(1); } } if (r !== 1) return { r };
        if (name === 'race') G.derSim(1.3); else for (let q = 0; q < 300 && G.fwn366.st !== 'nurse'; q++) G.derSim(.05); if (name === 'suckle') G.derSim(.8); return G.fwn366; }, name);
      if (!o.mom) { console.log('shot', name, 'FAIL', o.r); continue; }
      await cam(o.mom[0], o.mom[1], name === 'race' ? 4.2 : 3.2, 1.0, .4); await page.waitForTimeout(700); await hideUI(); await page.screenshot({ path: SP + 'life366-' + name + '.png' });
      console.log('shot', name, JSON.stringify({ st: o.st, dist: o.dist }));
    }
    console.log('help count', await g(() => document.body.innerHTML.includes('411 записей')) ? 'OK' : 'FAIL');
  }); await pg.close();
};
