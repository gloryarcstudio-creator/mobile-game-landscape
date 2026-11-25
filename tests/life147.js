// v147: brushwood. In autumn a resident picks dry sticks at a forest edge, ties a bundle and carries it home on the back.
// Forced with brushNow() at several camera spots; DPR=2 close-ups of picking, the tied bundle, the walk home and the bundle by the house.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life147-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '147'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.brush147)));
      const shot = n => page.screenshot({ path: SP + 'v147-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(2.4); G.setEve(0); G.weather('clear', 999); G.cam.dist = 16; G.cam.yaw = .6; G.cam.pitch = .6; G.applyCam(); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [15, 35], [28, 22], [40, 30], [22, 12], [10, 24], [34, 14], [50, 20]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.brushNow(); }, [cx, cz]); R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.brush147.st === 'pick', 90000); R = await S(); console.log(nm, 'arrived', JSON.stringify(R));
      await lookAt(R.pile[0], R.pile[1], 6, .6, .5);
      await until(() => window.__game.brush147.got >= 2 && window.__game.brush147.sub === 'bend', 60000); await page.waitForTimeout(700); R = await S(); console.log(nm, 'pick', JSON.stringify(R)); await shot('pick');
      await until(() => window.__game.brush147.st === 'tie' && window.__game.brush147.bundle > 0, 90000); R = await S(); console.log(nm, 'tie', JSON.stringify(R)); await lookAt(R.pile[0], R.pile[1], 5, .6, .45); await page.waitForTimeout(150); await shot('tie');
      await until(() => window.__game.brush147.st === 'haul', 30000); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'haul', JSON.stringify(R));
      if (R.f) { await lookAt(R.f[0], R.f[1], 5, .6, .4); await page.waitForTimeout(150); R = await S(); console.log(nm, 'haul2', JSON.stringify(R)); await shot('haul'); }
      await until(() => window.__game.brush147.st === 'left' || window.__game.brush147.st === 'off', 120000); R = await S(); console.log(nm, 'left', JSON.stringify(R));
      if (R.house) { await lookAt(R.bpos[0], R.bpos[1], 5, .6, .45); await page.waitForTimeout(300); await shot('left'); }
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/хворост[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('brush147')));
    }); await pg.close(); }
};
