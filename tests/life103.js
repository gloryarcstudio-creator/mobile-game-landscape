// v103: dandelions on the meadow near the view: yellow in late spring, white clocks, fluff carried off by the wind.
// Forced with setSeason(); DPR=2 close-ups of the yellow meadow, the white clocks and the flying seeds.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life103-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '103'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.dandelion103)));
      const shot = n => page.screenshot({ path: SP + 'v103-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.45); G.setEve(0); G.weather('clear', 999); G.windSet(1.2, .7); });
      let best = null;
      for (const [x, z] of [[14, 16], [20, 22], [26, 18], [30, 30], [10, 26], [36, 22], [22, 34], [40, 14]]) { await lookAt(x, z, 12, .5, .5); await page.waitForTimeout(700); const Q = await S(); console.log(nm, 'try', x, z, Q.list); if (!best || Q.list > best[2]) best = [x, z, Q.list]; }
      await lookAt(best[0], best[1], 12, .5, .5); await page.waitForTimeout(2500);
      let R = await S(); console.log(nm, 'yellow', JSON.stringify(R)); if (!R.at) return;
      await lookAt(best[0], best[1], 9, .5, .5); await page.waitForTimeout(1200); R = await S(); console.log(nm, 'yellow near', JSON.stringify(R)); await shot('yellow');
      await g(() => window.__game.setSeason(.66)); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'closing', JSON.stringify(R)); await shot('closing');
      await g(() => window.__game.setSeason(.86)); await page.waitForTimeout(3500); R = await S(); console.log(nm, 'white', JSON.stringify(R)); await shot('white');
      console.log(nm, 'blow', await g(() => window.__game.dandelionBlow())); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'blowing', JSON.stringify(R)); await shot('blowing');
      await page.waitForTimeout(2500); R = await S(); console.log(nm, 'blowing2', JSON.stringify(R)); await shot('seeds');
      await g(() => window.__game.setSeason(1.2)); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'bald', JSON.stringify(R)); await shot('bald');
      await g(() => window.__game.setSeason(1.5)); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'summer', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/одуванч[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('dandelion103')));
    }); await pg.close(); }
};
