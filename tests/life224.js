// v224: bath brooms. In early summer a resident cuts birch twigs at a tree near the view, ties two brooms and hangs them to dry on
// a little rack by a house. Forced with broomNow(); broomHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life224-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '224'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.broom224)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v224-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v224-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.broomHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.2); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[16, 16, .6], [21, 28, .6], [28, 22, .6], [12, 20, .6], [10, 24, 2.2], [20, 14, .6], [30, 36, .6], [15, 35, .6], [16, 12, .6], [24, 18, .6], [18, 24, .6], [12, 28, .6]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.broomNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await hold('cut', .62); await until(() => window.__game.broom224.st === 'cut' && window.__game.broom224.e >= .61, 150000); R = await S(); await lookY(R.stand[0], R.tree[1] + .35, R.stand[1], 9, yaw, .42); await page.waitForTimeout(700); await shot('cut');
      await hold('tie', .7); await until(() => window.__game.broom224.st === 'tie' && window.__game.broom224.e >= .69, 60000); await page.waitForTimeout(400); await shot('tie');
      await hold(null, 0); await until(() => window.__game.broom224.st === 'carry', 30000); await page.waitForTimeout(4000); R = await S(); if (R.res) { await lookY(R.res[0], R.tree[1] + .3, R.res[1], 9, yaw, .45); await page.waitForTimeout(400); await shot('carry'); }
      await hold('hang', .6); await until(() => window.__game.broom224.st === 'hang' && window.__game.broom224.e >= .59, 150000); R = await S(); await lookY(R.rack[0], R.rackY + .35, R.rack[1], 9, yaw, .42); await page.waitForTimeout(700); await shot('hang');
      await hold(null, 0); await until(() => window.__game.broom224.st === 'left', 30000); await page.waitForTimeout(3000); R = await S(); await lookY(R.rack[0], R.rackY + .3, R.rack[1], 9, yaw - .7, .4); await page.waitForTimeout(500); await shot('left');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/веник[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('broom224')));
      await g(() => window.__game.setSeason(2.3)); await until(() => window.__game.broom224.st === 'off', 90000); console.log(nm, 'autumn', JSON.stringify(await S()));
    }); await pg.close(); }
};
