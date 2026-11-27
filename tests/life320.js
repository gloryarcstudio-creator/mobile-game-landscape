// v320: chalk drawings. Kids squat on a path and draw with coloured chalk; the drawing stays until rain washes it away.
// Forced with melNow() (sends up to three home kids) and kidSim; melFin(g) sets how much of the drawing is done.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life320-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '320'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.mel320)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v320-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v320-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      await lookAt(14, 15, 14, .6, .55); await page.waitForTimeout(800);
      let n = 0; for (let k = 0; k < 8 && !n; k++) { n = await g(() => window.__game.melNow()); console.log(nm, 'sent', n); if (!n) await page.waitForTimeout(4000); }
      if (!n) { console.log(nm, 'no kids', JSON.stringify(await S())); return; }
      let R; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(4)); R = await S(); const L = R.list.find(q => q[0] === R.cell); if (L && L[5].split('/').filter(x => x === 'play').length >= 2) break; if (k === 3) await g(() => window.__game.melNow()); }
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); if (R.cell < 0) return;
      const c = R.cell, ci = c % 70, cj = Math.floor(c / 70), y0 = 1.2;
      for (const [v, nn] of [[.3, 'draw1'], [.7, 'draw2']]) { await g(v => window.__game.melFin(v), v); await g(() => window.__game.kidSim(.6)); await lookY(ci + .5, y0, cj + .5, 9, .6, .5); await page.waitForTimeout(2500); await shot(nn); }
      await g(() => window.__game.melFin(1)); await g(() => window.__game.kidSim(.4)); await page.waitForTimeout(2000); await shot('done');
      await lookY(ci + .5, y0, cj + .5, 9, .6, .8); await page.waitForTimeout(2500); await shot('top');
      await g(() => window.__game.kidSim(40)); await page.waitForTimeout(2500); await shot('left');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*мелом[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('mel320')));
      await g(() => window.__game.weather('rain', 999)); await page.waitForTimeout(20000); console.log(nm, 'rain', JSON.stringify(await S()));
    }); await pg.close(); }
};
