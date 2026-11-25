// v161: the night watchman walks round the houses near the view with a lantern (glow and a pool of light) and knocks a wooden rattle.
// Forced with watchNow() at night at several camera spots; DPR=2 close-ups while walking and at a house.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life161-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '161'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.watch161)));
      const shot = n => page.screenshot({ path: SP + 'v161-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(.95); G.weather('clear', 999); G.cam.dist = 16; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[28, 22], [16, 16], [21, 28], [15, 35], [30, 36], [8, 30], [34, 14], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.watchNow(); }, [cx, cz]); R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await page.waitForTimeout(6000); R = await S(); await lookAt(R.f[0], R.f[1], 6, .6, .45); await page.waitForTimeout(600); R = await S(); console.log(nm, 'walk', JSON.stringify(R)); await shot('walk');
      await until(() => window.__game.watch161.st === 'stop', 150000); await page.waitForTimeout(500); R = await S(); await lookAt(R.f[0], R.f[1], 5, 1.4, .4); await page.waitForTimeout(400); console.log(nm, 'stop', JSON.stringify(R)); await shot('stop');
      await lookAt(R.f[0], R.f[1], 12, .6, .6); await page.waitForTimeout(400); await shot('wide');
      await until(() => window.__game.watch161.st === 'off', 400000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/сторож[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('watch161')));
    }); await pg.close(); }
};
