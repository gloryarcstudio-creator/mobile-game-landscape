// v137: three kids play tag on a lawn: «it» (red cap) chases the nearest, a touch passes «it» on. Forced with tagNow() three times.
// DPR=2 close-ups cropped around the play cell (scr from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life137-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '136'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.tag137)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v137-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v137-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); console.log(nm, n, JSON.stringify(R)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = [await g(() => window.__game.tagNow()), await g(() => window.__game.tagNow()), await g(() => window.__game.tagNow())]; R = await S(); console.log(nm, 'start', ok, JSON.stringify(R));
      await until(() => window.__game.tag137.at >= 2 && window.__game.tag137.cap > 0, 90000); R = await S();
      const c = R.cell, cx = c % 70 + .5, cz = Math.floor(c / 70) + .5; await lookAt(cx, cz, 9, .6, .55); await page.waitForTimeout(600); await shot('chase1');
      for (let k = 2; k <= 6; k++) { await page.waitForTimeout(700); await shot('chase' + k); }
      await until(() => window.__game.tag137.tags >= 1 && window.__game.tag137.frozen > .3, 60000); await shot('tagged');
      await lookAt(cx, cz, 9, 2.6, .5); await page.waitForTimeout(800); await shot('chase7'); await page.waitForTimeout(800); await shot('chase8');
      await page.waitForTimeout(8000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/салки[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('tag137')));
    }); await pg.close(); }
};
