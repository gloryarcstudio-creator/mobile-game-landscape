// v330: «Павлин». A peacock and a peahen walk across a lawn; he fans his tail, shivers it and shows off; she pecks on and turns her back.
// Forced with pvlNow(); pvlHold(true) + pvlStep(sec) stop the scene at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life330-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '330'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.pvl330)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v330-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v330-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [30, 20], [16, 16], [15, 35], [20, 26], [14, 30], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const yw of [.6, 2.2]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(600); ok = await g(() => window.__game.pvlNow()); console.log(nm, 'try', cx, cz, yw, ok); if (ok === 1) { yaw = yw; break; } } if (ok === 1) break; }
      if (ok !== 1) return; await g(() => window.__game.pvlHold(true));
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const at = async (t) => { const r = await S(); if (t > r.t) await g(d => window.__game.pvlStep(d), t - r.t); return S(); };
      const [px, pz] = R.P, py = R.A[1] || 1.2;
      for (const [t, n, d] of [[3, 'walk', 9], [7, 'turn', 9], [8.3, 'open', 9], [9.7, 'shiver', 9], [12.5, 'show', 9], [12.5, 'wide', 16], [18.7, 'court', 9], [20.6, 'fold', 9], [25, 'leave', 9]]) { const r = await at(t); await lookY(px, (r.A[1] || py) + .3, pz, d, yaw, .55); await page.waitForTimeout(2500); await shot(n); }
      await g(() => window.__game.pvlHold(false)); await g(() => window.__game.pvlStep(6)); console.log(nm, 'end', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*[Пп]авлин[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('pvl330')));
    }); await pg.close(); }
};
