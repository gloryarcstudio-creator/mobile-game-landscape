// v195: mending the roof. A resident leans a ladder on a house front near the view, climbs onto the roof, prises off three old tiles,
// lays and hammers new ones, climbs down. The roof is ~2 above the view target height (1.2), so the close-up target sits 3.2 behind the patch. Forced with roofNow() with the camera on the front (+z) side; DPR=2 shots of each stage.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life195-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '195'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.roof195)));
      const shot = n => page.screenshot({ path: SP + 'v195-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v195-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(.08); G.weather('clear', 999); G.cam.dist = 11; G.cam.yaw = .15; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[8, 16], [7, 15], [10, 16], [16, 16], [41, 16], [12, 18], [20, 14], [11, 15], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.roofNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const px = R.patch[0], pz = R.patch[2];
      await until(() => window.__game.roof195.st === 'climb', 90000); await lookAt(px - .5, pz - 3.2, 5, .15, .55); await page.waitForTimeout(500); R = await snap('climb'); console.log(nm, 'climb', JSON.stringify(R));
      await until(() => window.__game.roof195.st === 'work' && window.__game.roof195.fall >= 1, 40000); await page.waitForTimeout(250); R = await snap('pry'); console.log(nm, 'pry', JSON.stringify(R));
      await until(() => window.__game.roof195.st === 'work' && window.__game.roof195.ham >= 1 && window.__game.roof195.k >= 1, 40000); R = await snap('hammer'); console.log(nm, 'hammer', JSON.stringify(R));
      await until(() => window.__game.roof195.st === 'cdown', 60000); R = await snap('down'); console.log(nm, 'down', JSON.stringify(R));
      await until(() => window.__game.roof195.st === 'off', 60000); await page.waitForTimeout(500); R = await snap('patch'); console.log(nm, 'patch', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/крыш[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('roof195')));
    }); await pg.close(); }
};
