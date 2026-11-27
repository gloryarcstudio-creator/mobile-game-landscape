// v340: «Тачка». One kid walks on its hands, the other holds its feet; they swap each leg. Forced with whbNow(); kidSim(sec) moves only kids.
// Phases frozen with whbHold(v) for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life340-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '340'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.whb340)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v340-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v340-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      await lookAt(14, 15, 14, .6, .55); await page.waitForTimeout(800);
      let n = 0, yaw = .6; for (let k = 0; k < 8 && !n; k++) { yaw = [.6, 2.2, 3.8, 5.4][k % 4]; await lookAt(14, 15, 14, yaw, .55); n = await g(() => window.__game.whbNow()); console.log(nm, 'sent', n, yaw); if (!n) await page.waitForTimeout(3000); }
      if (!n) { console.log(nm, 'no kids', JSON.stringify(await S())); return; }
      let R; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(4)); R = await S(); if (R.kids.filter(x => x.startsWith('play')).length >= 2 && R.on) break; if (k === 3) await g(() => window.__game.whbNow()); }
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); if (R.c < 0) return;
      const c = R.c, ci = c % 70, cj = Math.floor(c / 70), y0 = R.y || 1.2;
      await g(() => window.__game.kidSim(3)); R = await S(); console.log(nm, 'paired', JSON.stringify(R));
      const fl = R.fl || [0, 0, 0, 0], fk = fl.indexOf(1);
      const plan = [['ready', -0.3, 8, .5], ['walk', 3.2, 8, .5], ['walk2', 5.6, 6, .38], ['down', 7.9, 8, .5], ['swap', 9.5, 8, .5], ['back', 13.8, 8, .5], ['top', 4.4, 9, .85]];
      if (fk >= 0) plan.splice(3, 0, ['flop', fk * 10 + 1 + 6 * .52, 8, .5]);
      for (const [nn, v, d, p] of plan) { await g(v => window.__game.whbHold(v), v); await g(() => window.__game.kidSim(.1)); await lookY(ci + .5, y0, cj + .5, d, yaw, p); await page.waitForTimeout(1500); await shot(nn); }
      await g(() => window.__game.whbHold(null)); await lookY(ci + .5, y0, cj + .5, 14, yaw, .55); await page.waitForTimeout(500); await shot('wide');
      await g(() => window.__game.kidSim(40)); console.log(nm, 'later', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*тачк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('whb340')));
    }); await pg.close(); }
};
