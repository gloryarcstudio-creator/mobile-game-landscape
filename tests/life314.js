// v314: king of the hill. Kids pile a snow mound in winter; the king on top is pushed off and slides down, the pusher jumps for joy.
// Forced with tsgNow() (sends up to three home kids) and kidSim; tsgBuild(g) sets the mound size, tsgHold(u) freezes the round clock.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life314-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '314'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.tsg314)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v314-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v314-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.4); G.setEve(.2); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      await lookAt(14, 15, 14, .6, .55); await page.waitForTimeout(800);
      let n = 0; for (let k = 0; k < 8 && !n; k++) { n = await g(() => window.__game.tsgNow()); console.log(nm, 'sent', n, JSON.stringify((await g(() => window.__game.kids)).map(q => q[2] + ':' + q[5]))); if (!n) await page.waitForTimeout(4000); }
      if (!n) { console.log(nm, 'no kids', JSON.stringify(await S())); return; }
      let R; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(4)); R = await S(); if (R.kids.length < 3) await g(() => window.__game.tsgNow()); if (R.kids.length >= 3 && R.kids.every(q => q[0] === 'play')) break; }
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); if (!R.kids.some(q => q[0] === 'play')) return;
      const c = R.cell, ci = c % 70, cj = Math.floor(c / 70), yaw = R.ry, y0 = R.pos.length ? Math.min(...R.pos.map(p => p[2])) : 1.2;
      await g(() => window.__game.tsgBuild(.55)); await g(() => window.__game.kidSim(1.5)); await lookY(ci + .5, y0 + .15, cj + .5, 4.6, yaw, .42); await page.waitForTimeout(2500); await shot('pile');
      await g(() => window.__game.tsgBuild(1));
      for (const [u, nn] of [[1.6, 'king'], [3.0, 'climb'], [4.15, 'push'], [4.8, 'slide'], [5.6, 'down'], [6.3, 'newking'], [6.8, 'walk'], [10.15, 'push2']]) {
        await g(u => window.__game.tsgHold(u), u); await page.waitForTimeout(2500); await shot(nn); }
      await g(() => window.__game.tsgHold()); await page.waitForTimeout(12000); R = await S(); console.log(nm, 'free run', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*царя горы[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('tsg314')));
      await g(() => window.__game.setSeason(0.3)); await page.waitForTimeout(8000); console.log(nm, 'spring', JSON.stringify(await S()));
    }); await pg.close(); }
};
