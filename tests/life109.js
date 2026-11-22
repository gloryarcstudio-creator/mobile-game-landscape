// v109: raking leaves: a resident rakes the fallen leaves into a heap from all sides. Forced with rakeNow().
// DPR=2 close-ups of the rake swinging out and pulling back, from two sides.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life109-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '109'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.rake109)));
      const shot = n => page.screenshot({ path: SP + 'v109-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.5); G.setEve(0); G.weather('clear', 999); });
      await until(() => window.__game.rake109.piles >= 2, 240000); let R = await S(); console.log(nm, 'piles', JSON.stringify(R));
      const ok = await g(() => window.__game.rakeNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.pile[0], R.pile[1], 9, .6, .4);
      await until(() => window.__game.rake109.st === 'rake' && window.__game.rake109.e > 2.3); R = await S(); console.log(nm, 'rake', JSON.stringify(R)); await shot('rake1');
      await page.waitForTimeout(400); await shot('rake2');
      await until(() => window.__game.rake109.e > 6.5); R = await S(); console.log(nm, 'rake later', JSON.stringify(R)); await lookAt(R.pile[0], R.pile[1], 9, 2.4, .4); await page.waitForTimeout(200); await shot('rake3');
      await until(() => window.__game.rake109.st === 'off'); R = await S(); console.log(nm, 'done', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/граблями[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('rake109')));
    }); await pg.close(); }
};
