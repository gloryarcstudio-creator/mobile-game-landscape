// v95: a rider on a bay horse rides along the paths near the view in the warm seasons, stops to look around, rides on.
// Forced with rideNow() (the game brings him for ~1.5 min every few minutes). DPR=2 close-ups from three sides, then winter sends him away.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life95-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.ride95)));
      const shot = n => page.screenshot({ path: SP + 'v95-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 200 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      await lookAt(16, 16, 18, .4, .86); await page.waitForTimeout(2500);
      await g(() => window.__game.rideNow()); await until(() => window.__game.ride95.shown && window.__game.ride95.k > .8 && window.__game.ride95.run > 1, 90000);
      let R = await S(); console.log(nm, 'riding', JSON.stringify(R));
      await shot('wide');
      await lookAt(R.at[0], R.at[2], 9, .4, .6); await page.waitForTimeout(120); await shot('near1'); R = await S();
      await lookAt(R.at[0], R.at[2], 9, .4 + Math.PI / 2, .5); await page.waitForTimeout(120); await shot('near2'); R = await S();
      await lookAt(R.at[0], R.at[2], 9, .4 - Math.PI / 2, .45); await page.waitForTimeout(120); await shot('near3');
      await until(() => !window.__game.ride95.mv && window.__game.ride95.shown, 60000); R = await S(); console.log(nm, 'stop', JSON.stringify(R));
      await lookAt(R.at[0], R.at[2], 9, .4 + Math.PI, .55); await page.waitForTimeout(150); await shot('stop');
      await page.waitForTimeout(20000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/всадник[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('ride95')));
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(9000); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
