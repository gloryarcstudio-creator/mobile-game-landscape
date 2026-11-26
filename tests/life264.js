// v264: goldeneye ducklings jump from a tree hole to their mother and follow her to the water. Forced with gglNow(); gglHold(t) freezes the scene clock for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life264-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '264'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.goldeneye264)));
      const shot = async (n, key) => { const R = await S(); await page.screenshot({ path: SP + 'v264-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v264-' + nm + '-' + n + '.json', JSON.stringify(R[key || 'scr'] || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = t => g(t => window.__game.gglHold(t), t);
      const at = t => until(new Function('const c=window.__game.goldeneye264; return c.t>=' + (t - .01)), 150000);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.7); G.setEve(.2); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0; const tries = [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36], [10, 12], [40, 22]];
      for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.gglNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const H = R.hole; await lookY(H[0] + .15, H[1] - .12, H[2] + .2, 3.6, .6, .5); await page.waitForTimeout(300);
      const Tw = R.Tw, len = R.len;
      for (const [t, n, key] of [[.45, 'emerge'], [1.2, 'down'], [2.8, 'peek'], [3.25, 'jump'], [3.7, 'land'], [2.4 + 1.2 * 3 + .85, 'many'], [Tw - .3, 'cluster']]) { await hold(t); await at(t); await page.waitForTimeout(400); await shot(n, key); }
      R = await S(); await lookY(R.duck[0], H[1] - .2, R.duck[1], 5, .6, .5);
      for (const [t, n] of [[Tw + 2.5, 'walk'], [Tw + (len + .3) / .32, 'swim']]) { await hold(t); await at(t); R = await S(); await lookY(R.duck[0], H[1] - .2, R.duck[1], 4, .6, .5); await page.waitForTimeout(500); await shot(n, 'scrD'); }
      await hold(null); await until(() => !window.__game.goldeneye264.on, 120000); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Гоголята[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('goldeneye264')));
      await g(() => window.__game.setSeason(2.3)); await page.waitForTimeout(2500); console.log(nm, 'autumn', JSON.stringify(await S()));
    }); await pg.close(); }
};
