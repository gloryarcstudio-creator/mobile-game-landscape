// v96: a hot-air balloon drifts with the wind across the view on calm clear days; the burner roars and lifts it, its shadow slides over the land.
// Forced with balloonNow(). The camera aims at the balloon itself (the target moves along the view line so the balloon is centred).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life96-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.balloon96)));
      const shot = n => page.screenshot({ path: SP + 'v96-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const aim = (R, d, yaw, pitch) => { const o = (R.at[1] - 1.2) / Math.tan(pitch); return lookAt(R.at[0] - Math.sin(yaw) * o, R.at[2] - Math.cos(yaw) * o, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 200 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      await lookAt(16, 16, 26, .4, .86); await page.waitForTimeout(2500);
      await g(() => window.__game.balloonNow()); let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.balloon96.dist > 11, 150000); R = await S(); console.log(nm, 'near', JSON.stringify(R));
      await lookAt(16, 16, 26, .4, .86); await page.waitForTimeout(150); await shot('wide');
      R = await S(); await aim(R, 30, .4, .5); await page.waitForTimeout(150); await shot('side');
      await until(() => window.__game.balloon96.flame, 30000); R = await S(); console.log(nm, 'burn', JSON.stringify(R));
      await aim(R, 18, .4 + Math.PI / 2, .45); await page.waitForTimeout(100); await shot('burn');
      R = await S(); await aim(R, 22, .4 - Math.PI / 2, .7); await page.waitForTimeout(150); await shot('above');
      await lookAt(R.at[0], R.at[2], 24, .4, 1.25); await page.waitForTimeout(150); await shot('top');
      await until(() => !window.__game.balloon96.on, 480000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/воздушный шар[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('balloon96')));
    }); await pg.close(); }
};
