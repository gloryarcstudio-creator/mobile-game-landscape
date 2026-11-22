// v82: reeds at small ponds (summer green, autumn golden, winter straw) and the oasis palms on the sandy terraces. DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life82-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.reeds82));
      const shot = n => page.screenshot({ path: SP + 'v82-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.reedsNow(); });
      await page.waitForTimeout(2000); const R = JSON.parse(await S()); console.log(nm, 'summer', JSON.stringify(R));
      if (!R.first) return;
      await lookAt(R.first[0], R.first[1], 9, .5, .65); await page.waitForTimeout(1200); await shot('summer');
      await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(2500); console.log(nm, 'autumn', await S()); await shot('autumn');
      await g(() => window.__game.setSeason(3.4)); await page.waitForTimeout(2500); console.log(nm, 'winter', await S()); await shot('winter');
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setBiome('sand'); }); await page.waitForTimeout(2500); await g(() => window.__game.reedsNow()); await page.waitForTimeout(2500);
      const O = JSON.parse(await S()); console.log(nm, 'sand', JSON.stringify(O), 'chron', await g(() => (window.__game.chron || []).toString().match(/(камыш|оазис)[^,]*/g)));
      if (O.palm) { await lookAt(O.palm[0], O.palm[1], 11, .5, .55); await page.waitForTimeout(1500); await shot('oasis'); }
    }); await pg.close(); }
};
