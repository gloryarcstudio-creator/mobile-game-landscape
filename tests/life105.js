// v105: breath in the frost: residents near the view breathe out puffs of steam on snowy winter days.
// DPR=2 close-ups of residents standing and walking in the snow.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life105-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '105'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.breath105)));
      const shot = n => page.screenshot({ path: SP + 'v105-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.3); G.setEve(0); G.weather('clear', 999); });
      await lookAt(14, 16, 12, .5, .55); await page.waitForTimeout(3000);
      let R = await S(); console.log(nm, 'winter', JSON.stringify(R));
      const F = R.folk;
      for (let k = 0; k < F.length; k++) { const p = F[k]; console.log(nm, 'folk', k, JSON.stringify(p));
        await lookAt(p[0], p[1], 9, .6 + k * 2, .32); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'near', k, JSON.stringify(R)); await shot('folk' + k); }
      await g(() => window.__game.setSeason(1.5)); await page.waitForTimeout(3000); R = await S(); console.log(nm, 'summer', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/пар изо рта[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('breath105')));
    }); await pg.close(); }
};
