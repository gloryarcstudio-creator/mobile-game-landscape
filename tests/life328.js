// v328: «Шалаш». Kids build a hut of sticks and leafy branches at a wood's edge, plant a flag and sit inside.
// Forced with hutNow() (sends up to three home kids) and kidSim; hutSet(c,g) sets how much of the hut is done.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life328-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '328'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.hut328)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v328-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v328-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      await lookAt(14, 15, 14, .6, .55); await page.waitForTimeout(800);
      let n = 0, yaw = .6; for (let k = 0; k < 8 && !n; k++) { yaw = [.6, 2.2, 3.8, 5.4][k % 4]; await lookAt(14, 15, 14, yaw, .55); n = await g(() => window.__game.hutNow()); console.log(nm, 'sent', n, yaw); if (!n) await page.waitForTimeout(3000); }
      if (!n) { console.log(nm, 'no kids', JSON.stringify(await S())); return; }
      let R; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(4)); R = await S(); if (R.kids.filter(x => x === 'play').length >= 2) break; if (k === 3) await g(() => window.__game.hutNow()); }
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); if (R.c < 0) return;
      const c = R.c, ci = c % 70, cj = Math.floor(c / 70), y0 = (R.huts.find(q => q.c[0] === ci && q.c[1] === cj) || { y: 1.2 }).y;
      for (const [v, nn, sim] of [[.35, 'build1', .6], [.62, 'build2', 2.2], [.86, 'leaves', .6]]) { await g(([c, v]) => window.__game.hutSet(c, v), [c, v]); await g(s => window.__game.kidSim(s), sim); await page.waitForTimeout(400); await lookY(ci + .5, y0, cj + .5, 9, yaw, .5); await page.waitForTimeout(2500); await shot(nn); }
      await g(([c]) => window.__game.hutSet(c, 1), [c]); await g(() => window.__game.kidSim(.5)); await page.waitForTimeout(2000); await shot('done');
      await g(() => window.__game.kidSim(3)); await page.waitForTimeout(2000); await shot('inside');
      await lookY(ci + .5, y0, cj + .5, 7, yaw, .38); await page.waitForTimeout(2500); await shot('door');
      await lookY(ci + .5, y0, cj + .5, 9, yaw, .85); await page.waitForTimeout(2500); await shot('top');
      await g(() => window.__game.kidSim(60)); await lookY(ci + .5, y0, cj + .5, 12, yaw, .55); await page.waitForTimeout(2500); await shot('left');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*шалаш[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('hut328')));
    }); await pg.close(); }
};
