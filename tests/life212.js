// v212: tarring a boat. In spring a resident lights a fire on a low bank, heats a pot of tar and tars an upturned boat segment by
// segment. Forced with tarNow(); DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life212-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '212'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.tarboat212)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v212-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v212-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.5); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[16, 16, .6], [12, 20, .6], [8, 17, 0], [21, 28, .6], [20, 14, .6], [10, 24, 2.2], [15, 35, .6], [30, 36, .6], [28, 22, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.tarNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); const B = R.boat, look = (d, p, dy) => lookAt(B[0], B[1], d, yaw + (dy || 0), p);
      await look(9, .7); await until(() => window.__game.tarboat212.st === 'heat', 150000); await page.waitForTimeout(1500); await shot('heat');
      await until(() => window.__game.tarboat212.k >= 2 && window.__game.tarboat212.st === 'paint', 90000); await page.waitForTimeout(1200); await shot('paint');
      await until(() => window.__game.tarboat212.st === 'dip', 60000); await page.waitForTimeout(300); await shot('dip');
      await until(() => window.__game.tarboat212.st === 'off', 120000); await page.waitForTimeout(1500); await shot('done');
      await look(9, .5, -.7); await page.waitForTimeout(400); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/смолил[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('tarboat212')));
      await g(() => window.__game.setSeason(1.5)); await page.waitForTimeout(1500); console.log(nm, 'summer ok', await g(() => window.__game.tarboat212.ok));
    }); await pg.close(); }
};
