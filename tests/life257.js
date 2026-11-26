// v257: the nightjar. On a summer evening a nightjar lands at a forest edge near the view, churrs flat on the ground, then flies a loop
// after a pale moth, claps its wings twice and glides. Forced with nightjarNow(); nightjarHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life257-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '257'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.nightjar257)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v257-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v257-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.nightjarHold(st, e), [st, e]);
      const at = (st, e, extra) => until(new Function('const c=window.__game.nightjar257; return c.st===' + JSON.stringify(st) + '&&c.e>=' + (e - .01) + (extra ? '&&' + extra : '')), 60000);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.5); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.nightjarNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const T = R.spot; await lookY(T[0], T[1] + .25, T[2], 5, yaw, .45); await page.waitForTimeout(300);
      await hold('in', .55); await at('in', .55); await page.waitForTimeout(300); await shot('in');
      await hold('churr', .5); await at('churr', .5); await page.waitForTimeout(200); await shot('churr');
      await hold('hunt', .25); await at('hunt', .25); await page.waitForTimeout(200); await shot('hunt');
      await hold('hunt', .44); await at('hunt', .44); await page.waitForTimeout(200); await shot('clap');
      await hold('hunt', .56); await at('hunt', .56); await page.waitForTimeout(200); await shot('glide');
      await hold('hunt', .8); await at('hunt', .8); await page.waitForTimeout(200); await shot('back');
      await hold('out', .3); await at('out', .3); await page.waitForTimeout(200); await shot('out');
      await hold(null, 0); await until(() => !window.__game.nightjar257.on, 30000); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/козодой[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('nightjar257')));
      // a resident walks close: the bird flies off
      ok = await g(() => window.__game.nightjarNow()); console.log(nm, 'again', ok);
      if (ok === 1) { R = await S(); await g(([x, z]) => { const f = window.__game.folk[0]; if (f) { f.x = x + .5; f.z = z + .3; } }, [R.spot[0], R.spot[2]]); await page.waitForTimeout(3500); console.log(nm, 'scared', JSON.stringify(await S())); }
      // winter: no nightjar
      await g(() => window.__game.setSeason(3.3)); await page.waitForTimeout(2500); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
