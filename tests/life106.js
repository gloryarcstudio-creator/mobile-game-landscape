// v106: a cow at each farm: grazes with the sheep, swishes its tail, lifts its head and moos. Forced moo with cowMooNow().
// DPR=2 close-ups of the cow grazing and mooing from two sides.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life106-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '106'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.cow106)));
      const shot = n => page.screenshot({ path: SP + 'v106-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'cows', JSON.stringify(R)); if (!R.n) return;
      const c = R.cows[0];
      await lookAt(c[0], c[1], 9, Math.PI + .5, .42); await page.waitForTimeout(1500); await shot('graze');
      console.log(nm, 'moo', await g(() => window.__game.cowMooNow())); await page.waitForTimeout(600); R = await S(); console.log(nm, 'mooing', JSON.stringify(R)); await shot('moo');
      await lookAt(R.cows[0][0], R.cows[0][1], 9, -Math.PI / 2 - .3, .35); await page.waitForTimeout(2500); await shot('side');
      R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/корова[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('cow106')));
    }); await pg.close(); }
};
