// v218: balloon seller. In summer a resident brings a bunch of balloons to a lawn near the houses; kids come one by one, get a
// balloon each and walk about with it; sometimes a balloon slips away and floats up. Forced with blnNow(), kids called with
// blnCall(), a slip forced with blnSlip().
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life218-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '218'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.bln218)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v218-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v218-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[16, 16, .6], [21, 28, .6], [28, 22, .6], [12, 20, .6], [10, 24, 2.2], [20, 14, .6], [30, 36, .6], [15, 35, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.blnNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); const A = R.at, look = (d, p, dy) => lookAt(A[0], A[1], d, yaw + (dy || 0), p);
      await look(9, .5); await until(() => window.__game.bln218.st === 'sell', 150000); console.log(nm, 'call', await g(() => window.__game.blnCall(3)));
      await page.waitForTimeout(1500); await shot('bunch');
      await until(() => window.__game.bln218.sv, 90000); await page.waitForTimeout(250); await shot('give');
      await until(() => window.__game.bln218.given >= 2 && !window.__game.bln218.sv, 90000); await page.waitForTimeout(1200); await shot('kids');
      await g(() => window.__game.blnCall(4)); await until(() => window.__game.bln218.given >= 4, 40000); await page.waitForTimeout(2500); await shot('more');
      console.log(nm, 'slip', await g(() => window.__game.blnSlip())); await page.waitForTimeout(2500); R = await S(); if (R.flyAt) { await lookAt(R.flyAt[0], R.flyAt[1], 9, yaw, .4); await page.waitForTimeout(1200); } R = await S(); await shot('fly', R.flyScr);
      await look(9, .5, -.9); await page.waitForTimeout(400); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/шарик[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('bln218')));
      await until(() => window.__game.bln218.st === 'off' || window.__game.bln218.st === 'leave', 200000); console.log(nm, 'end', JSON.stringify(await S()));
      await g(() => window.__game.setSeason(3.5)); await page.waitForTimeout(1500); console.log(nm, 'winter ok', await g(() => window.__game.bln218.ok));
    }); await pg.close(); }
};
