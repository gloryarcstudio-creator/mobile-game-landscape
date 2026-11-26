// v227: the pheasant. A cock pheasant walks out from under a tree at a forest edge near the view, pecks, crows and flushes when a
// resident comes close. Forced with pheasantNow(); pheasantHold()/pheasantDo() freeze or trigger a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life227-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '227'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.pheasant227)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v227-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v227-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.pheasantHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.25); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz] of [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20]]) {
        await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.pheasantNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await hold('in', .55); await until(() => window.__game.pheasant227.st === 'in' && window.__game.pheasant227.e >= .54, 30000); R = await S(); await lookY(R.home[0], R.at[1] + .1, R.home[1], 9, yaw, .4); await page.waitForTimeout(800); await shot('in');
      await hold(null, 0); await until(() => ['walk', 'peck', 'look'].includes(window.__game.pheasant227.st) && window.__game.pheasant227.st !== 'in', 30000);
      await hold('peck', .15); await until(() => window.__game.pheasant227.st === 'peck' && window.__game.pheasant227.e >= .14, 60000); await page.waitForTimeout(300); await shot('peck');
      await hold('crow', .45); await g(() => window.__game.pheasantDo('crow')); await until(() => window.__game.pheasant227.st === 'crow' && window.__game.pheasant227.e >= .44, 30000); await page.waitForTimeout(300); await shot('crow');
      await hold('out', .3); await g(() => window.__game.pheasantDo('out')); await until(() => window.__game.pheasant227.st === 'out' && window.__game.pheasant227.e >= .29, 30000); await page.waitForTimeout(300); await shot('out');
      await hold(null, 0); await until(() => !window.__game.pheasant227.on, 30000); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/фазан[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('pheasant227')));
      // winter: the bird on the snow
      await g(() => window.__game.setSeason(3.3)); await page.waitForTimeout(2500); await lookAt(R.home[0], R.home[1], 14, .6, .55); await page.waitForTimeout(300);
      let ok2 = await g(() => window.__game.pheasantNow()); console.log(nm, 'winter', ok2);
      if (ok2 === 1) { await hold('look', .5); await until(() => window.__game.pheasant227.st === 'look' && window.__game.pheasant227.e >= .49, 60000); R = await S(); await lookY(R.at[0], R.at[1] + .1, R.at[2], 9, yaw, .4); await page.waitForTimeout(800); await shot('snow'); await hold(null, 0); }
    }); await pg.close(); }
};
