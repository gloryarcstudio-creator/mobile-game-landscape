// v157: a photographer with a tripod camera takes a picture of three residents by a house: they face the camera, flash, smoke, hops.
// Forced with photoNow() at several camera spots; DPR=2 close-ups of the pose, the flash, the smoke and the cheer.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life157-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '157'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.photo157)));
      const shot = n => page.screenshot({ path: SP + 'v157-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); G.cam.dist = 16; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[28, 22], [16, 16], [21, 28], [15, 35], [30, 36], [8, 30], [34, 14], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.photoNow(); }, [cx, cz]); R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.site[0], R.site[1], 12, .6, .55);
      await until(() => window.__game.photo157.st !== 'go', 150000); R = await S(); console.log(nm, 'arrived', JSON.stringify(R));
      await lookAt(R.site[0] , R.site[1], 4.5, .6, .45);
      await until(() => window.__game.photo157.st === 'pose', 20000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'pose', JSON.stringify(R)); await shot('pose');
      await until(() => window.__game.photo157.flash, 20000); await page.waitForTimeout(60); R = await S(); console.log(nm, 'flash', JSON.stringify(R)); await shot('flash');
      await until(() => window.__game.photo157.st === 'cheer', 20000); await page.waitForTimeout(400); R = await S(); console.log(nm, 'cheer', JSON.stringify(R)); await shot('cheer');
      await until(() => window.__game.photo157.st === 'off', 20000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Фотограф[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('photo157')));
    }); await pg.close(); }
};
