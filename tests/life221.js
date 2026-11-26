// v221: a fir from the forest. In winter a resident pulls a sled to a forest edge, saws a small fir, hauls it to a house near the
// view and decorates it with lights and a star. Forced with firNow(); firHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life221-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '221'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.fir221)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v221-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v221-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.firHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.3); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[16, 16, .6], [21, 28, .6], [28, 22, .6], [12, 20, .6], [10, 24, 2.2], [20, 14, .6], [30, 36, .6], [15, 35, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.firNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg), JSON.stringify((await S()).dbg2)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); const fol = async (d, p, dy) => { const Q = await S(); const at = Q.res || Q.fir; await lookAt(at[0], at[1], d, yaw + (dy || 0), p); };
      await until(() => window.__game.fir221.st === 'go' && window.__game.fir221.res && Math.hypot(window.__game.fir221.res[0] - window.__game.fir221.sled[0], window.__game.fir221.res[1] - window.__game.fir221.sled[1]) > .38, 60000); await page.waitForTimeout(1500); await fol(9, .5); await page.waitForTimeout(400); await shot('go', (await S()).scrR);
      await hold('saw', .5); await until(() => window.__game.fir221.st === 'saw' && window.__game.fir221.e >= .49, 150000); await fol(9, .45); await page.waitForTimeout(600); await shot('saw');
      await hold('load', .5); await until(() => window.__game.fir221.st === 'load' && window.__game.fir221.e >= .49, 30000); await page.waitForTimeout(500); await shot('load');
      await hold(null, 0); await until(() => window.__game.fir221.st === 'haul', 30000); await page.waitForTimeout(5000); await fol(9, .5); await page.waitForTimeout(400); await shot('haul', (await S()).scrR);
      await hold('deco', .75); await until(() => window.__game.fir221.st === 'deco' && window.__game.fir221.e >= .74, 120000); await fol(9, .45); await page.waitForTimeout(600); await shot('deco');
      await hold(null, 0); await until(() => window.__game.fir221.st === 'left', 30000); await g(() => window.__game.setEve(.62)); await page.waitForTimeout(2500); R = await S(); await lookAt(R.stand[0], R.stand[1], 9, yaw, .42); await page.waitForTimeout(500); await shot('evening');
      await lookAt(R.stand[0], R.stand[1], 9, yaw - .8, .4); await page.waitForTimeout(400); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/ёлк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('fir221')));
      await g(() => window.__game.setSeason(.5)); await until(() => window.__game.fir221.st === 'off', 60000); console.log(nm, 'spring', JSON.stringify(await S()));
    }); await pg.close(); }
};
