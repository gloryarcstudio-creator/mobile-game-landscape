// v112: hoarfrost on late-autumn mornings. Forced with frostNow(1); compares the same view without and with frost.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life112-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '112'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.frost112)));
      const shot = n => page.screenshot({ path: SP + 'v112-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.75); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(1500); let R = await S(); console.log(nm, 'natural', JSON.stringify(R));
      await g(() => window.__game.frostNow(0)); await page.waitForTimeout(4000); await lookAt(16, 16, 16, .7, .55); await page.waitForTimeout(300); R = await S(); console.log(nm, 'off', JSON.stringify(R)); await shot('off');
      await g(() => window.__game.frostNow(1)); await page.waitForTimeout(6000); R = await S(); console.log(nm, 'on', JSON.stringify(R)); await shot('on');
      await lookAt(14.3, 17.6, 9, 2.1, .45); await page.waitForTimeout(300); await shot('near');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/иней[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('frost112')), 'toast', await g(() => document.getElementById('toast').textContent));
      await g(() => window.__game.frostNow(-1)); const seen = [];
      for (let k = 0; k < 40; k++) { R = await S(); seen.push(R.want + '/' + R.k); await page.waitForTimeout(500); } console.log(nm, 'release', seen.join(' '));
      await g(() => window.__game.setSeason(1.3)); await page.waitForTimeout(3000); R = await S(); console.log(nm, 'summer', JSON.stringify(R));
    }); await pg.close(); }
};
