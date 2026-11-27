// v334: «Лошадь валяется». A horse of the wild herd lies down, rolls on its back with its legs up, gets up and shakes.
// Forced with hrlNow(); hrlHold(true) + hrlStep(sec) stop the roll at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life334-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '334'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.hrl334)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v334-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v334-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      let yaw = .6, R; await lookAt(30, 34, 14, yaw, .55); await until(() => window.__game.hrl334.k > .75, 90000); R = await S(); console.log(nm, 'look', JSON.stringify(R));
      if (!(R.k > .7 && R.wild.length)) return;
      let H = R.wild[0]; await lookAt(H[0], H[1], 9, yaw, .55); await page.waitForTimeout(1500);
      const ok = await g(() => window.__game.hrlNow()); await g(() => window.__game.hrlHold(true)); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (ok !== 1) return;
      H = R.wild.find(q => q[2] > 0);
      { const W = R.wild.filter(q => q[2] === 0); let best = 1e9; for (const y of [R.ra, R.ra + Math.PI, R.ra + .5, R.ra - .5, R.ra + Math.PI + .5, R.ra + Math.PI - .5]) { const dx = Math.sin(y), dz = Math.cos(y); let c = (Math.abs(Math.sin(y - R.ra)) > .1 ? .5 : 0) + (await g(([x, z, y]) => window.__game.hrlClear(x, z, y), [H[0], H[1], y]) ? 0 : 10); for (const q of W) { const vx = q[0] - H[0], vz = q[1] - H[1], along = vx * dx + vz * dz, lat = Math.abs(vx * dz - vz * dx); if (along > -.6 && lat < 1.3) c++; } if (c < best) { best = c; yaw = y; } } console.log(nm, 'yaw', yaw.toFixed(2), 'blockers', best); }
      const at = async (t) => { const r = await S(), h = r.wild.find(q => q[2] > 0); if (h && t > h[2]) await g(d => window.__game.hrlStep(d), t - h[2]); return S(); };
      for (const [t, n, d, p] of [[1.0, 'kneel', 9, .5], [1.9, 'side', 9, .5], [3.3, 'back', 9, .5], [3.3, 'backlow', 9, .3], [4.6, 'wriggle', 9, .5], [6.8, 'up', 9, .5], [7.6, 'shake', 9, .5]]) { await at(t); await lookAt(H[0], H[1], d, yaw, p); await page.waitForTimeout(2500); await shot(n); }
      await g(() => window.__game.hrlHold(false)); await g(() => window.__game.hrlStep(2)); console.log(nm, 'end', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*[Лл]ошадь[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('hrl334')));
    }); await pg.close(); }
};
