// v94: the chimney sweep. In autumn and winter on a dry day a resident in black with a top hat leans a ladder on a house near the view,
// climbs onto the roof and cleans the chimney with a brush ball on a rope; soot puffs out. Forced here with sweepNow(). DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life94-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sweep94)));
      const shot = n => page.screenshot({ path: SP + 'v94-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 200 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.3); G.setEve(0); G.weather('clear', 999); });
      await lookAt(16, 16, 20, .4, .86); await page.waitForTimeout(2500);
      const n = await g(() => window.__game.sweepNow()); let R = await S(); console.log(nm, 'start', n, JSON.stringify(R));
      if (!R.house) return;
      const hx = R.house[0] + .5, hz = R.house[1] + .5;
      if (R.f) { await lookAt(R.f[0], R.f[1], 10, .4, .7); await page.waitForTimeout(400); await shot('walk'); }
      await until(() => window.__game.sweep94.st === 'climb' && window.__game.sweep94.e > .9, 120000); R = await S(); console.log(nm, 'climb', JSON.stringify(R));
      await lookAt(hx - .6, hz, 9, -.5, .55); await page.waitForTimeout(150); await shot('climb');
      await until(() => window.__game.sweep94.st === 'roof' && window.__game.sweep94.soot > 0, 60000); R = await S(); console.log(nm, 'roof', JSON.stringify(R));
      await lookAt(R.f[0] + .4, R.f[1] - .8, 9, -.5, .55); await page.waitForTimeout(100); await shot('roof');
      await lookAt(R.f[0] + .4, R.f[1] - .8, 9, -.5 + Math.PI / 2, .5); await page.waitForTimeout(300); await shot('roof2');
      await lookAt(R.f[0] + .4, R.f[1] - .8, 9, .4, .7); await page.waitForTimeout(300); await shot('roof3'); R = await S(); console.log(nm, 'roof3', JSON.stringify(R));
      await until(() => window.__game.sweep94.st === 'down', 60000); await lookAt(hx - .6, hz, 9, -.5, .55); await page.waitForTimeout(300); await shot('down');
      await until(() => window.__game.sweep94.st === 'off', 60000); await page.waitForTimeout(1000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Трубочист[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sweep94')));
      console.log(nm, 'again', await g(() => window.__game.sweepNow()), JSON.stringify(await S()));
    }); await pg.close(); }
};
