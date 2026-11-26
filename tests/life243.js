// v243: lunar eclipse. moonSpot() puts the moon reflection on water; eclipseNow(q) forces a full-moon eclipse starting at progress q.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life243-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '243'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.eclipse243)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v243-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v243-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.weather('clear', 999); G.setEve(1); });
      await lookAt(20, 14, 27, .5, .86); await page.waitForTimeout(1500);
      await g(() => { const G = window.__game; G.moonNow(4); G.cam.dist = 15; G.applyCam(); G.moonSpot(); }); await page.waitForTimeout(1800); await shot('full');
      for (const [n, q] of [['part', .22], ['deep', .36], ['total', .5], ['out', .78]]) { await g(q => window.__game.eclipseNow(q), q); await page.waitForTimeout(1500); await shot(n); }
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/затмени[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('eclipse243')));
      await g(() => window.__game.eclipseNow(.93)); await until(() => !window.__game.eclipse243.on, 120000); await page.waitForTimeout(800); await shot('after');
      await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500); console.log(nm, 'day', JSON.stringify(await S()));
    }); await pg.close(); }
};
