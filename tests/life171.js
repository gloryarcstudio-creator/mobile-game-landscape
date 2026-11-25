// v171: knitting and the cat's ball of yarn: a resident knits on a stool by a house, the house cat bats the ball of yarn about.
// Forced with knitNow(); the camera looks at the seat from the front of the house for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life171-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '171'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.knit171)));
      const shot = n => page.screenshot({ path: SP + 'v171-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.knit171; if (R.c < 0) return; G.cam.tx = R.seat[0] + .3; G.cam.tz = R.seat[1] + .2; G.cam.dist = d; G.cam.pitch = .5; let by = 0, bd = -9;
        for (let y = 0; y < 6.28; y += .2) { G.cam.yaw = y; G.applyCam(); const c = G.knit171.camDir, cl = Math.hypot(c[0], c[1]) || 1, q = c[1] / cl; if (q > bd) { bd = q; by = y; } }
        G.cam.yaw = by + .45; G.applyCam(); }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [20, 14], [14, 12], [21, 28], [28, 22], [15, 35]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.knitNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await until(() => window.__game.knit171.st === 'knit' || window.__game.knit171.st === 'off', 120000); await follow(9); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'knit', JSON.stringify(R)); await shot('knit');
      await until(() => window.__game.knit171.cs === 'eye' || window.__game.knit171.st === 'off', 120000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'eye', JSON.stringify(R)); await shot('eye');
      await until(() => window.__game.knit171.bats >= 1 || window.__game.knit171.st === 'off', 60000); await page.waitForTimeout(700); R = await S(); console.log(nm, 'bat', JSON.stringify(R)); await shot('bat');
      await until(() => window.__game.knit171.bats >= 2 || window.__game.knit171.st === 'off', 60000); await page.waitForTimeout(900); R = await S(); console.log(nm, 'bat2', JSON.stringify(R)); await shot('bat2');
      await until(() => window.__game.knit171.cs === 'sit' || window.__game.knit171.st === 'off', 60000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'sit', JSON.stringify(R)); await shot('sit');
      await until(() => window.__game.knit171.rw || window.__game.knit171.st === 'off', 60000); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'rewind', JSON.stringify(R)); await shot('rewind');
      await until(() => window.__game.knit171.st === 'off', 120000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/клубк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('knit171')));
    }); await pg.close(); }
};
