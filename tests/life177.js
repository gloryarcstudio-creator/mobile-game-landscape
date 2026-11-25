// v177: puddles: in rain they spread near the view with rings from the drops, residents splash through them, afterwards they dry up.
// Rain is forced with G.weather('rain'); the camera stays at (16,16) for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life177-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '177'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.puddle177)));
      const shot = n => page.screenshot({ path: SP + 'v177-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.puddle177; if (R.c >= 0) { G.cam.tx = R.ctr[0]; G.cam.tz = R.ctr[1]; G.cam.dist = d; G.cam.pitch = .55; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 11; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      await g(() => { const G = window.__game; G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 11; G.cam.pitch = .55; G.applyCam(); G.weather('rain', 90); });
      await until(() => window.__game.puddle177.big >= 5, 240000); R = await S(); console.log(nm, 'rain', JSON.stringify(R)); await shot('rain');
      await g(() => window.__game.weather('clear', 999)); await until(() => window.__game.puddle177.rain < .05, 60000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'clear', JSON.stringify(R)); await shot('clear');
      await until(() => window.__game.puddle177.drops >= 3, 120000); R = await S(); console.log(nm, 'splash', JSON.stringify(R)); await shot('splash');
      await page.waitForTimeout(30000); R = await S(); console.log(nm, 'drying', JSON.stringify(R)); await shot('drying');
      await until(() => window.__game.puddle177.n === 0, 400000); R = await S(); console.log(nm, 'dry', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/лужам[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('puddle177')));
    }); await pg.close(); }
};
