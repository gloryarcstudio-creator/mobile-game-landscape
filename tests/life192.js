// v192: the first snow. In late autumn big soft flakes fall over the valley once a year, the ground turns faintly white, residents look up.
// Waits for the natural start in late autumn (forces it with firstSnowNow() if it does not come); DPR=2 shots before, during and after.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life192-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '192'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.firstsnow192)));
      const shot = n => page.screenshot({ path: SP + 'v192-' + nm + '-' + n + '.png' });
      const snap = async n => { fs.writeFileSync(SP + 'v192-' + nm + '-' + n + '.json', JSON.stringify([w / 2, h / 2])); await shot(n); return S(); };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(2.84); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 10; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(1500); let R = await snap('before'); console.log(nm, 'before', JSON.stringify(R));
      await until(() => window.__game.firstsnow192.on, 200000); R = await S(); console.log(nm, 'natural', JSON.stringify(R));
      if (!R.on) { console.log(nm, 'force', await g(() => window.__game.firstSnowNow())); }
      await until(() => window.__game.firstsnow192.k > .9, 60000); R = await snap('fall'); console.log(nm, 'fall', JSON.stringify(R));
      await until(() => window.__game.firstsnow192.looking >= 1, 30000); R = await snap('look'); console.log(nm, 'look', JSON.stringify(R));
      await until(() => window.__game.firstsnow192.d > .25, 120000); R = await snap('white'); console.log(nm, 'white', JSON.stringify(R));
      await until(() => !window.__game.firstsnow192.on, 200000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      await until(() => window.__game.firstsnow192.d < .02, 300000); R = await snap('melt'); console.log(nm, 'melt', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/первый снег[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('firstsnow192')));
    }); await pg.close(); }
};
