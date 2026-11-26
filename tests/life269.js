// v269: owlets sit in a row on a low branch at dusk, the mother brings a mouse. Forced with sovNow(); sovHold(t) freezes the scene clock for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life269-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '269'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.owlet269)));
      const shot = async (n, key) => { const R = await S(); await page.screenshot({ path: SP + 'v269-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v269-' + nm + '-' + n + '.json', JSON.stringify(R[key || 'scr'] || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = t => g(t => window.__game.sovHold(t), t);
      const at = t => until(new Function('const c=window.__game.owlet269; return c.t>=' + (t - .01)), 300000);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.2); G.setEve(.5); G.weather('clear', 999); });
      await page.waitForTimeout(2500); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36], [10, 12], [40, 22], [16, 16], [28, 44], [44, 30]];
      for (const yw of [.6, 2.2]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(1200); ok = await g(() => window.__game.sovNow()); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site', JSON.stringify(await S())); return; }
      await hold(.05); let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const M = R.mid; await lookY(M[0], M[1], M[2], 9, yaw, .45); await page.waitForTimeout(300);
      for (const [t, n, key] of [[1.2, 'sit'], [3, 'heads'], [5.2, 'fly', 'scrM'], [6.4, 'tip'], [6.9, 'give'], [8, 'gulp'], [8.6, 'off'], [14, 'idle']]) { await hold(t); await at(t); await page.waitForTimeout(2500); await shot(n, key); }
      await hold(null); await until(() => !window.__game.owlet269.on, 300000); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*совятам[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('owlet269')));
      await g(() => window.__game.setEve(.05)); await page.waitForTimeout(2500); console.log(nm, 'day', JSON.stringify(await S()));
    }); await pg.close(); }
};
