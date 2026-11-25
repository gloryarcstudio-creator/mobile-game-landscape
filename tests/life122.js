// v122: a resident milks the farm cow on a stool (streams, the pail fills) and carries the pail to the farm. Forced with milkNow().
// DPR=2 close-ups cropped around the milker (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life122-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.milk122)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v122-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v122-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (let k = 0; k < 4 && !ok; k++) { ok = await g(() => window.__game.milkNow()); if (!ok) await page.waitForTimeout(4000); } R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.milk122.st === 'milk' && window.__game.milk122.e > 3 || window.__game.milk122.st === 'off', 300000); R = await S(); if (R.st === 'off') { console.log(nm, 'ended', JSON.stringify(R)); return; } console.log(nm, 'milk', JSON.stringify(R));
      await lookAt(R.f[0], R.f[1], 9, .6, .45); await page.waitForTimeout(150); await shot('milk');
      await lookAt(R.f[0], R.f[1], 9, 2.4, .45); await page.waitForTimeout(150); await shot('milk2');
      await until(() => window.__game.milk122.e > 10); R = await S(); console.log(nm, 'mid', JSON.stringify(R)); await lookAt(R.f[0], R.f[1], 9, 3.8, .45); await page.waitForTimeout(150); await shot('milk3');
      await until(() => window.__game.milk122.st === 'carry'); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'carry', JSON.stringify(R)); await lookAt(R.f[0], R.f[1], 9, 1.2, .45); await page.waitForTimeout(150); await shot('carry');
      await until(() => window.__game.milk122.st === 'off', 60000); R = await S(); console.log(nm, 'off', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/подоили[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('milk122')));
    }); await pg.close(); }
};
