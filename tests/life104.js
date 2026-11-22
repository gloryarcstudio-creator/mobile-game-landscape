// v104: hail in a summer thunderstorm: pellets fall near the view, bounce, lie and melt. Forced with hailNow().
// DPR=2 close-ups of the falling hail, the pellets on the ground and the melting.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life104-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '104'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.hail104)));
      const shot = n => page.screenshot({ path: SP + 'v104-' + nm + '-' + n + '.png' });
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.cam.tx = 30; G.cam.tz = 30; G.cam.dist = 9; G.cam.yaw = .5; G.cam.pitch = .5; G.applyCam(); });
      await page.waitForTimeout(1500);
      console.log(nm, 'start', await g(() => window.__game.hailNow(14)));
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'falling', JSON.stringify(R)); await shot('falling');
      await page.waitForTimeout(4000); R = await S(); console.log(nm, 'hail', JSON.stringify(R)); await shot('hail');
      await page.waitForFunction(() => !window.__game.hail104.on, null, { timeout: 120000, polling: 200 }).catch(() => console.log(nm, 'timeout end'));
      await page.waitForTimeout(1500); R = await S(); console.log(nm, 'lying', JSON.stringify(R)); await shot('lying');
      await page.waitForFunction(() => window.__game.hail104.live === 0, null, { timeout: 240000, polling: 500 }).catch(() => console.log(nm, 'timeout melt'));
      R = await S(); console.log(nm, 'melted', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/град[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('hail104')));
    }); await pg.close(); }
};
