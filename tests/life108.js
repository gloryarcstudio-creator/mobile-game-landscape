// v108: geese at the farm walk in single file to the nearest water, swim near the shore and come back. Forced with geeseNow().
// DPR=2 close-ups of the line on the way, the geese on the water and the way back.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life108-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '108'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.geese108)));
      const shot = n => page.screenshot({ path: SP + 'v108-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 200000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'home', JSON.stringify(R));
      const ok = await g(() => window.__game.farmGeeseNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.geese108.t > 5); R = await S(); console.log(nm, 'walk', JSON.stringify(R)); await lookAt(R.lead[0], R.lead[1], 9, Math.PI + .5, .45); await page.waitForTimeout(300); await shot('walk');
      await until(() => window.__game.geese108.st === 'swim' && window.__game.geese108.t > 6); R = await S(); console.log(nm, 'swim', JSON.stringify(R)); await lookAt(R.fgeese[0][0], R.fgeese[0][1], 9, Math.PI + .5, .45); await page.waitForTimeout(300); await shot('swim');
      await until(() => window.__game.geese108.st === 'back' && window.__game.geese108.t > 4); R = await S(); console.log(nm, 'back', JSON.stringify(R)); await lookAt(R.lead[0], R.lead[1], 9, -.6, .45); await page.waitForTimeout(300); await shot('back');
      await until(() => window.__game.geese108.st === 'home'); R = await S(); console.log(nm, 'home again', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Гуси[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('geese108')));
    }); await pg.close(); }
};
