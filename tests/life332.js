// v332: «Тучка с дождём». A small dark cloud drifts past the view and rains on one spot (streaks, a veil, rings on water).
// Forced with tchNow(); tchHold(true) + tchStep(sec) stop the scene at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life332-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '332'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.tch332)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v332-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v332-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [30, 20], [16, 16], [15, 35], [20, 26], [14, 30], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const yw of [.6, 2.2]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(600); ok = await g(() => window.__game.tchNow()); console.log(nm, 'try', cx, cz, yw, ok); if (ok === 1) { yaw = yw; break; } } if (ok === 1) break; }
      if (ok !== 1) return; await g(() => window.__game.tchHold(true));
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const at = async (t) => { const r = await S(); if (t > r.t) await g(d => window.__game.tchStep(d), t - r.t); return S(); };
      for (const [t, n, d, p] of [[3, 'form', 14, .55], [16, 'rain', 14, .55], [32, 'near', 14, .55], [32, 'side', 13, .3], [32, 'wide', 22, .55], [48, 'later', 14, .55], [62, 'melt', 14, .55]]) { const r = await at(t); await lookY(r.c[0], r.y0 - 1.8, r.c[1], d, yaw, p); await page.waitForTimeout(2500); await shot(n); }
      await g(() => window.__game.tchHold(false)); await g(() => window.__game.tchStep(4)); console.log(nm, 'end', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*[Тт]учк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('tch332')));
    }); await pg.close(); }
};
