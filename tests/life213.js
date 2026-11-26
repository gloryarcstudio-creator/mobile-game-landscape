// v213: threshing. Two residents thresh sheaves with flails on a canvas near the farm by the view; chaff flies, grain heaps up.
// Forced with threshNow(); DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life213-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '213'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.thresh213)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v213-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v213-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.8); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[16, 16, .6], [16, 16, 2.2], [16, 16, 3.8], [16, 16, 5.3], [12, 20, .6], [12, 20, 3.8], [8, 17, 0], [21, 28, .6], [20, 14, .6], [10, 24, 2.2], [15, 35, .6], [30, 36, .6], [28, 22, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.threshNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); const B = R.site, look = (d, p, dy) => lookAt(B[0], B[1], d, yaw + (dy || 0), p);
      await look(9, .7); await until(() => window.__game.thresh213.st === 'thresh', 150000); await page.waitForTimeout(2600); await shot('thresh');
      await page.waitForTimeout(500); await shot('blow');
      await until(() => window.__game.thresh213.st === 'thresh' && window.__game.thresh213.hits > 16, 90000); await shot('mid');
      await until(() => window.__game.thresh213.st === 'done', 90000); await page.waitForTimeout(1500); await shot('done');
      await until(() => window.__game.thresh213.st === 'off', 60000); await page.waitForTimeout(800); await look(9, .55, -.7); await page.waitForTimeout(400); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/молотили[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('thresh213')));
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(1500); console.log(nm, 'winter ok', await g(() => window.__game.thresh213.ok));
    }); await pg.close(); }
};
