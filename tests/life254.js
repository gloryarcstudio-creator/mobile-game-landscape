// v254: the nuthatch. On a tree trunk near the view a nuthatch runs down head first, whistles, wedges a seed into the bark and
// splits it, then flies off. Forced with nuthatchNow(); nuthatchHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life254-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '254'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.nuthatch254)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v254-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v254-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.nuthatchHold(st, e), [st, e]);
      const at = (st, e, extra) => until(new Function('const c=window.__game.nuthatch254; return c.st===' + JSON.stringify(st) + '&&c.e>=' + (e - .01) + (extra ? '&&' + extra : '')), 60000);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.nuthatchNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const T = R.tree; await lookY(T[0], T[1] + .2 * T[3], T[2], 5, yaw, .45); await page.waitForTimeout(300);
      await hold('in', .6); await at('in', .6); await page.waitForTimeout(400); await shot('in');
      await hold('hop', .3); await at('hop', .3); await page.waitForTimeout(200); await shot('hop');
      await hold('look', .5); await at('look', .5); await page.waitForTimeout(200); await shot('look');
      await hold('wedge', .8); await at('wedge', .8); await page.waitForTimeout(200); await shot('wedge');
      await hold('hammer', .45); await at('hammer', .45); await page.waitForTimeout(200); await shot('hammer');
      await hold('look', .5); await at('look', .5, 'c.hits>0'); await page.waitForTimeout(200); await shot('look2');
      await hold('out', .25); await at('out', .25); await page.waitForTimeout(200); await shot('out');
      await hold(null, 0); await until(() => !window.__game.nuthatch254.on, 30000); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/поползень[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('nuthatch254')));
      // winter: on a bare trunk over the snow
      await g(() => window.__game.setSeason(3.3)); await page.waitForTimeout(2500); await lookAt(T[0], T[2], 14, .6, .55); await page.waitForTimeout(300);
      let ok2 = await g(() => window.__game.nuthatchNow()); console.log(nm, 'winter', ok2);
      if (ok2 === 1) { R = await S(); await lookY(R.tree[0], R.tree[1] + .2 * R.tree[3], R.tree[2], 5, yaw, .45); await hold('look', .5); await at('look', .5); await page.waitForTimeout(500); await shot('snow'); await hold(null, 0); }
    }); await pg.close(); }
};
