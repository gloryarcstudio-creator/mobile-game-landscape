// v169: a grass snake crawls onto a boulder near the view, lies in a coil flicking its tongue, then slips away into the grass.
// Forced with snakeNow(); the camera looks at the boulder for DPR=2 close-ups, then snakeAway() sends it off.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life169-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '169'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.snake169)));
      const shot = n => page.screenshot({ path: SP + 'v169-' + nm + '-' + n + '.png' });
      const follow = (d, yaw, pitch) => g(([d, yaw, pitch]) => { const G = window.__game, R = G.snake169; if (R.st !== 'off') { G.cam.tx = R.rock[0]; G.cam.tz = R.rock[1]; G.cam.dist = d; if (yaw != null) G.cam.yaw = yaw; if (pitch != null) G.cam.pitch = pitch; G.applyCam(); } }, [d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[21, 28], [28, 22], [15, 35], [20, 14], [16, 16]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.snakeNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await follow(9, .6, .72); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'in', JSON.stringify(R)); await shot('in');
      await until(() => window.__game.snake169.st !== 'in', 120000); await page.waitForTimeout(2500); await follow(9, .6, .72); await page.waitForTimeout(400); R = await S(); console.log(nm, 'coil', JSON.stringify(R)); await shot('coil');
      await follow(9, 2.2, .6); await page.waitForTimeout(600); R = await S(); console.log(nm, 'coil2', JSON.stringify(R)); await shot('coil2');
      await follow(9, 3.8, .9); await page.waitForTimeout(600); R = await S(); console.log(nm, 'coil3', JSON.stringify(R)); await shot('coil3');
      await follow(9, .6, .72); await page.waitForTimeout(400); console.log(nm, 'away?', await g(() => window.__game.snakeAway()));
      await page.waitForTimeout(1500); R = await S(); console.log(nm, 'away', JSON.stringify(R)); await shot('away');
      await until(() => window.__game.snake169.st === 'off', 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/уж[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('snake169')));
    }); await pg.close(); }
};
