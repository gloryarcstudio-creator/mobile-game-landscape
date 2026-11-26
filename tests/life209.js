// v209: sand martins. A colony in a steep bank at the water near the view: burrows in the bank face, birds loop over the water,
// dart into burrows and fly out. Forced with martinNow(); DPR=2 close-ups facing the bank.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life209-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '209'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.martin209)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v209-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v209-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(8, 17, 14, 0, .55); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[8, 17], [16, 19], [21, 28], [28, 22], [15, 35], [30, 36], [8, 30], [34, 14]]) { for (const yaw of [0, 1.57, 3.14, 4.71]) {
        await lookAt(cx, cz, 14, yaw, .55); await page.waitForTimeout(150); ok = await g(() => window.__game.martinNow()); if (ok === 1) { console.log(nm, 'found', cx, cz, yaw); break; } } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site'); return; }
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); const [c, sx, sz, d] = R.site, yaw = Math.atan2(d[0], d[1]);
      await lookAt(sx + d[0] * .6, sz + d[1] * .6, 4, yaw + .3, .3); await page.waitForTimeout(4000); await shot('colony');
      await page.waitForTimeout(3000); await shot('colony2');
      await lookAt(sx + d[0] * .4, sz + d[1] * .4, 2.6, yaw - .25, .2); await page.waitForTimeout(2500); await shot('holes');
      await page.waitForFunction(() => window.__game.martin209.modes.includes('hole'), null, { timeout: 60000, polling: 50 }).catch(() => console.log('no hole'));
      await page.waitForFunction(() => window.__game.martin209.modes.includes('out'), null, { timeout: 60000, polling: 30 }).catch(() => console.log('no out')); await shot('out');
      await lookAt(sx, sz, 9, yaw + .5, .5); await page.waitForTimeout(800); await shot('wide');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/береговушки[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('martin209')));
      await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'autumn', R.ok, R.on, R.holes);
      await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'winter', R.ok, R.on, R.holes);
    }); await pg.close(); }
};
