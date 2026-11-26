// v253: the chipmunk. At a forest edge near the view a chipmunk runs from its burrow to a stump, sits up, stuffs seeds into its
// cheeks (they puff up), runs home and dives in. Forced with chipNow(); chipHold()/chipDo() freeze or trigger a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life253-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '253'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.chip253)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v253-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v253-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.chipHold(st, e), [st, e]);
      const at = (st, e, extra) => until(new Function('const c=window.__game.chip253; return c.st===' + JSON.stringify(st) + '&&c.e>=' + (e - .01) + (extra ? '&&' + extra : '')), 60000);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.25); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz] of [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]]) {
        await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.chipNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await hold('out', .6); await at('out', .6); R = await S(); await lookY(R.stump[0], R.stump[1] + .12, R.stump[2], 5, yaw, .4); await page.waitForTimeout(800); await shot('out');
      await hold('run', .5); await at('run', .5); await page.waitForTimeout(200); await shot('run');
      await hold('sit', .6); await at('sit', .6); await page.waitForTimeout(200); await shot('sit');
      await hold('stuff', .2); await at('stuff', .2); await page.waitForTimeout(200); await shot('lean');
      await hold('stuff', .45); await at('stuff', .45); await page.waitForTimeout(200); await shot('seed');
      await hold('look', .3); await at('look', .3); await page.waitForTimeout(200); await shot('full');
      await hold('home', .5); await at('home', .5); await page.waitForTimeout(200); await shot('home');
      await hold('in', .5); await at('in', .5); await page.waitForTimeout(200); await shot('in');
      await hold('sit', .7); await at('sit', .7, 'c.trips>=2'); await page.waitForTimeout(200); await shot('trip2');
      await hold(null, 0); await g(() => window.__game.chipDo('flee')); await page.waitForTimeout(250); await shot('flee');
      await until(() => !window.__game.chip253.on, 30000); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/бурундук[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('chip253')));
      // winter: no chipmunk (it sleeps)
      await g(() => window.__game.setSeason(3.3)); await page.waitForTimeout(2500); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
