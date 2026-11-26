// v204: the wild-honey gatherer. In late summer a resident climbs a tree near the view with a rope loop, smokes the bees, opens the
// board of the hollow, takes a honeycomb into the tub and carries it home. Forced with bortNow(); DPR=2 close-ups at the tree.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life204-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '204'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.bort204)));
      const shot = n => page.screenshot({ path: SP + 'v204-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v204-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const YAW = .6, look = async (d, p) => { const R = await S(); if (R.tr) await lookAt(R.tr[0], R.tr[1], d || 4, R.ry || YAW, p || .4); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.7); G.setEve(.1); G.weather('clear', 999); G.bearLeave(); });
      await lookAt(20, 14, 14, YAW, .55); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[20, 14], [16, 16], [21, 28], [28, 22], [15, 35], [30, 36], [8, 30], [34, 14]]) {
        await lookAt(cx, cz, 14, YAW, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.bortNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.bort204.st === 'climb', 120000); await page.waitForTimeout(300); await look(4, .4); R = await snap('rope'); console.log(nm, 'climb', JSON.stringify(R));
      await until(() => window.__game.bort204.st === 'smoke', 60000); await page.waitForTimeout(1500); R = await snap('smoke'); console.log(nm, 'smoke', JSON.stringify(R));
      await until(() => window.__game.bort204.st === 'take', 60000); await page.waitForTimeout(1200); await look(3, .35); R = await snap('take'); console.log(nm, 'take', JSON.stringify(R));
      await until(() => window.__game.bort204.st === 'down', 60000); await page.waitForTimeout(300); R = await snap('down'); console.log(nm, 'down', JSON.stringify(R));
      await until(() => window.__game.bort204.st === 'home', 60000); await page.waitForTimeout(2500); await look(5, .5); R = await snap('home'); console.log(nm, 'home', JSON.stringify(R));
      await until(() => window.__game.bort204.st === 'off', 90000); R = await S(); console.log(nm, 'after', JSON.stringify(R)); await page.waitForTimeout(500); await look(4, .4); await snap('board');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Бортник[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('bort204')));
      await g(() => { const G = window.__game; G.setSeason(3.4); }); await page.waitForTimeout(1500); console.log(nm, 'winter ok', await g(() => window.__game.bort204.ok));
    }); await pg.close(); }
};
