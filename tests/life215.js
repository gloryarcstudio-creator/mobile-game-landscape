// v215: splitting wood. A resident by a house takes a chock, stands it on the block, swings the axe and splits it; after four
// chocks the halves go onto a small stack. Forced with splitNow(); DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life215-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '215'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.split215)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v215-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v215-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.5); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[28, 22, .6], [16, 16, .6], [21, 28, .6], [12, 20, .6], [16, 16, 3.8], [10, 24, 2.2], [20, 14, .6], [28, 22, 3.8]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.splitNow()); console.log(nm, 'try', cx, cz, cy, ok); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); const B = R.site, look = (d, p, dy) => lookAt(B[0], B[1], d, yaw + (dy || 0), p);
      const hold = (st, e) => g(([st, e]) => window.__game.splitHold(st, e), [st, e]);
      await look(9, .62); await hold('fetch', .7); await until(() => window.__game.split215.st === 'fetch' && window.__game.split215.e >= .69, 150000); await page.waitForTimeout(600); await shot('fetch');
      await hold('raise', .97); await until(() => window.__game.split215.st === 'raise' && window.__game.split215.e >= .96, 30000); await page.waitForTimeout(600); await shot('raise');
      await hold('strike', .55); await until(() => window.__game.split215.st === 'strike' && window.__game.split215.e >= .54, 30000); await page.waitForTimeout(600); await shot('strike');
      await hold('rest', .08); await until(() => window.__game.split215.st === 'rest', 30000); await shot('split'); await hold(null, 0);
      await until(() => window.__game.split215.k >= 3 && window.__game.split215.st === 'fetch', 60000); await shot('mid');
      await until(() => window.__game.split215.st === 'stack' && window.__game.split215.stacked >= 5, 60000); await shot('stack');
      await until(() => window.__game.split215.st === 'off', 60000); await page.waitForTimeout(800); await shot('done');
      await look(9, .5, -.7); await page.waitForTimeout(400); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/колол[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('split215')));
      await g(() => window.__game.setSeason(0.5)); await page.waitForTimeout(1500); console.log(nm, 'spring ok', await g(() => window.__game.split215.ok));
    }); await pg.close(); }
};
