// v121: the wind blows a straw hat off a resident; it tumbles, rolls on its brim and lies; the resident runs after it and puts it back on. Forced with hatNow().
// DPR=2 close-ups cropped around the hat (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life121-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.hat121)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v121-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v121-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.hatNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await page.waitForTimeout(1500); R = await S(); await lookAt(R.f[0], R.f[1], 9, .6, .5); await page.waitForTimeout(150); await shot('walk');
      await until(() => window.__game.hat121.st === 'stand'); R = await S(); console.log(nm, 'stand', JSON.stringify(R)); await lookAt(R.f[0], R.f[1], 9, 1.0, .5); await page.waitForTimeout(150); await shot('stand');
      await until(() => window.__game.hat121.hs === 'fly' && window.__game.hat121.hat[1] > 0); await page.waitForTimeout(200); R = await S(); console.log(nm, 'fly', JSON.stringify(R)); await shot('fly');
      await until(() => window.__game.hat121.hs === 'roll', 20000); R = await S(); console.log(nm, 'roll', JSON.stringify(R)); await shot('roll');
      await until(() => window.__game.hat121.hs === 'lie', 20000); R = await S(); console.log(nm, 'lie', JSON.stringify(R)); await lookAt(R.hat[0], R.hat[2], 9, 2.2, .5); await page.waitForTimeout(150); await shot('lie');
      await until(() => window.__game.hat121.st === 'pick' && window.__game.hat121.e > .7, 40000); R = await S(); console.log(nm, 'pick', JSON.stringify(R)); await shot('pick');
      await until(() => window.__game.hat121.st === 'tail', 20000); R = await S(); console.log(nm, 'tail', JSON.stringify(R)); await shot('tail');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/шляп[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('hat121')));
    }); await pg.close(); }
};
