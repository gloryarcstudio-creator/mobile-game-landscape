// v219: a calf. In spring the farm cow nearest the view has a calf that follows her, bucks and suckles. Forced with calfNow(),
// a frolic or a feed forced with calfAct().
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life219-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '219'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.calf219)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v219-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v219-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.5); G.setEve(.1); G.weather('clear', 999); });
      const yaw = -Math.PI / 2 - .3; await lookAt(13.2, 20.6, 10, yaw, .5); await until(() => window.__game.calf219.on, 70000); let R = await S(); console.log(nm, 'auto', JSON.stringify(R));
      if (!R.on) console.log(nm, 'now', await g(() => window.__game.calfNow()));
      await page.waitForTimeout(3000); R = await S(); if (!R.on) return; const fol = async (d, p, dy) => { const Q = await S(); await lookAt(Q.pos[0], Q.pos[1], d, yaw + (dy || 0), p); };
      for (const [k, dy] of [['a', 0], ['b', .8]]) { await fol(9, .45, dy); await page.waitForTimeout(700); await shot('follow-' + k); } await fol(9, .45);
      await g(() => window.__game.calfAct('frolic')); await page.waitForTimeout(550); await shot('buck1'); await page.waitForTimeout(450); await shot('buck2');
      await until(() => window.__game.calf219.st === 'follow', 30000); await page.waitForTimeout(1500);
      await g(() => window.__game.calfAct('nurse')); await until(() => window.__game.calf219.st === 'nurse' && window.__game.calf219.e > .45, 40000); for (const [k, dy, pt] of [['a', 0, .75], ['b', .8, .75], ['c', -.8, .6]]) { await fol(9, pt, dy); await page.waitForTimeout(500); await shot('nurse-' + k); }
      await until(() => window.__game.calf219.st === 'follow', 40000); await page.waitForTimeout(6000); await fol(9, .45); await page.waitForTimeout(500); await shot('later');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/телён[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('calf219')));
      await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(4000); console.log(nm, 'autumn', JSON.stringify(await S()));
    }); await pg.close(); }
};
