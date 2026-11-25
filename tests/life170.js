// v170: tug of war: two teams of residents pull a rope across a chalk line on a lawn near the view; the winners fall back and hop.
// Forced with tugNow(); the camera looks at the site for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life170-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '170'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.tug170)));
      const shot = n => page.screenshot({ path: SP + 'v170-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.tug170; if (R.c >= 0) { G.cam.tx = R.ctr[0]; G.cam.tz = R.ctr[1]; G.cam.dist = d; G.cam.pitch = .62; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [20, 14], [21, 28], [28, 22], [15, 35]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.tugNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await page.waitForTimeout(3000); await follow(9); await page.waitForTimeout(400); R = await S(); console.log(nm, 'go', JSON.stringify(R)); await shot('go');
      await until(() => window.__game.tug170.st === 'pull' || window.__game.tug170.st === 'off', 120000); await page.waitForTimeout(1500); await follow(9); await page.waitForTimeout(400); R = await S(); console.log(nm, 'pull', JSON.stringify(R)); await shot('pull');
      await page.waitForTimeout(3000); await follow(9); await page.waitForTimeout(300); R = await S(); console.log(nm, 'pull2', JSON.stringify(R)); await shot('pull2');
      await until(() => window.__game.tug170.st === 'win' || window.__game.tug170.st === 'off', 120000); await page.waitForTimeout(1200); R = await S(); console.log(nm, 'win', JSON.stringify(R)); await shot('win');
      await page.waitForTimeout(3500); R = await S(); console.log(nm, 'win2', JSON.stringify(R)); await shot('win2');
      await until(() => window.__game.tug170.st === 'off', 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/канат[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('tug170')));
    }); await pg.close(); }
};
