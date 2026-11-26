// v216: watering a flower bed. A resident brings a watering can to a flower bed near the view and waters it from two sides;
// drops glint on the flowers afterwards. Forced with waterNow(); waterHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life216-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '216'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.water216)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v216-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v216-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.waterHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.5); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[16, 16, .6], [28, 22, .6], [21, 28, .6], [12, 20, .6], [10, 24, 2.2], [20, 14, .6], [30, 36, .6], [15, 35, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.waterNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); const B = R.bed, look = (d, p, dy) => lookAt(B[0], B[1], d, yaw + (dy || 0), p);
      await look(9, .62); await hold('pour', .5); await until(() => window.__game.water216.st === 'pour' && window.__game.water216.e >= .49, 150000); await page.waitForTimeout(1500); await shot('pour');
      await hold(null, 0); await until(() => window.__game.water216.st === 'move' && window.__game.water216.e > .4, 30000); await shot('move');
      await hold('pour', .55); await until(() => window.__game.water216.st === 'pour' && window.__game.water216.pours === 1 && window.__game.water216.e >= .5, 30000); await page.waitForTimeout(1500); await shot('pour2');
      await hold(null, 0); await until(() => window.__game.water216.st === 'off', 60000); await page.waitForTimeout(800); await shot('glint');
      await look(9, .5, -.7); await page.waitForTimeout(400); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/полил[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('water216')));
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(1500); console.log(nm, 'winter ok', await g(() => window.__game.water216.ok));
    }); await pg.close(); }
};
