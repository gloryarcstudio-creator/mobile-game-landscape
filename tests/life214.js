// v214: sandpipers. A small flock runs at the water's edge near the view, chases the little waves, probes the sand and loops over
// the water. Forced with sandpiperNow() and sandpiperFly(); DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life214-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '214'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sandpiper214)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v214-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v214-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.7); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[18, 15, .6], [16, 16, .6], [12, 20, .6], [8, 17, 0], [21, 28, .6], [20, 14, .6], [10, 24, 2.2], [15, 35, .6], [30, 36, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.sandpiperNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); const C = R.centre, look = (d, p, dy) => lookAt(C[0], C[1], d, yaw + (dy || 0), p);
      await look(9, .7); await until(() => window.__game.sandpiper214.st === 'feed', 60000); await page.waitForTimeout(2500); await shot('feed');
      await page.waitForTimeout(1400); await shot('wave');
      await g(() => window.__game.sandpiperFly()); await page.waitForTimeout(5000); await shot('fly');
      await until(() => window.__game.sandpiper214.st === 'feed', 60000); await page.waitForTimeout(1500); R = await S(); await lookAt(R.centre[0], R.centre[1], 9, yaw, .7); await page.waitForTimeout(300); await shot('land');
      await lookAt(R.centre[0], R.centre[1], 9, yaw - .7, .5); await page.waitForTimeout(300); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/куликов[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sandpiper214')));
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(4000); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
