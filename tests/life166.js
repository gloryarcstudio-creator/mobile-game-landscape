// v166: a walk with a pram: a resident pushes a pram along the paths near the view, stops to rock it, then takes it home.
// Forced with pramNow(); the camera follows the resident for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life166-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '166'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.pram166)));
      const shot = n => page.screenshot({ path: SP + 'v166-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.pram166; if (R.f) { G.cam.tx = R.f[0]; G.cam.tz = R.f[1]; G.cam.dist = d; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [20, 14], [21, 28], [28, 22], [15, 35]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.pramNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await page.waitForTimeout(3000); await follow(9); await page.waitForTimeout(300); R = await S(); console.log(nm, 'walk', JSON.stringify(R)); await shot('walk');
      await until(() => window.__game.pram166.st === 'stop', 120000); await follow(9); await page.waitForTimeout(600); R = await S(); console.log(nm, 'stop', JSON.stringify(R)); await shot('stop');
      await until(() => window.__game.pram166.st === 'walk', 60000); await page.waitForTimeout(2500); await follow(9); await page.waitForTimeout(300); R = await S(); console.log(nm, 'walk2', JSON.stringify(R)); await shot('walk2');
      await until(() => window.__game.pram166.st === 'park' || window.__game.pram166.st === 'off', 300000); await follow(9); await page.waitForTimeout(200); R = await S(); console.log(nm, 'park', JSON.stringify(R)); await shot('park');
      await until(() => window.__game.pram166.st === 'off', 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/коляск[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('pram166')));
    }); await pg.close(); }
};
