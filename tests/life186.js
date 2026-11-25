// v186: morning exercises. A leader and three residents gather on a lawn near the view and exercise to the leader's count.
// Forced with exerciseNow() at a few camera spots in summer; DPR=2 close-ups of the bend, twist/side bend and squats or jumps; then the dawn trigger.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life186-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '186'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.exercise186)));
      const shot = n => page.screenshot({ path: SP + 'v186-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.2); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0, yaw = .6; for (const [cx, cz] of [[16, 16], [20, 14], [12, 20], [21, 28], [28, 22], [15, 35], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.exerciseNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.exercise186.st === 'ex', 70000); R = await S(); console.log(nm, 'ex', JSON.stringify(R));
      yaw = await g(() => window.__game.cam.yaw); await lookAt(R.ctr[0], R.ctr[1], 5, yaw, .35);
      for (const ex of ['bend', 'twist', 'side', 'squat', 'jump']) { const pk = { bend: .5, twist: .25, side: .25, squat: .5, jump: .5 }[ex]; await page.waitForFunction(([e, pk]) => { const X = window.__game.exercise186; return X.ex === e && X.ph >= 1 && Math.abs(X.ph % 1 - pk) < .06; }, [ex, pk], { timeout: 60000, polling: 30 }).catch(() => console.log(nm, 'no', ex)); R = await S(); console.log(nm, ex, JSON.stringify(R.f)); fs.writeFileSync(SP + 'v186-' + nm + '-' + ex + '.json', JSON.stringify(R.scr)); await shot(ex); }
      await until(() => window.__game.exercise186.st === 'off', 40000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/утреннюю зарядку[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('exercise186')));
      await g(() => { const G = window.__game; G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 14; G.applyCam(); G.setEve(.8); }); await page.waitForTimeout(2500); await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'dawn', R.dawn, R.mw, R.done);
      await until(() => window.__game.exercise186.done, 150000); R = await S(); console.log(nm, 'dawn start', JSON.stringify(R));
    }); await pg.close(); }
};
