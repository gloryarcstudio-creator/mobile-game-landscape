// v197: Easter egg rolling. Two or three residents set up a wooden tray on a lawn near the view and take turns rolling dyed eggs down it;
// a hit on someone else's egg wins it. Forced with eggsNow() in spring at the first spot found on a 6-cell grid away from the v84 bear (at (21,28) the bear walks by in spring and the residents leave); DPR=2 close-ups of the set-up, a placed egg, a roll and the eggs on the grass.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life197-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '197'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.eggs197)));
      const shot = n => page.screenshot({ path: SP + 'v197-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v197-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const look = async (lx, d, p) => { const R = await S(); const c = Math.cos(R.pry), s = Math.sin(R.pry); await lookAt(R.c[0] + lx * c, R.c[1] - lx * s, d, R.pry, p); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.55); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 21; G.cam.tz = 28; G.cam.dist = 10; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; const spots = [[16, 16], [12, 18], [24, 22], [10, 24], [20, 20], [30, 16], [36, 20]]; for (let j = 8; j < 58; j += 6) for (let i = 8; i < 64; i += 6) spots.push([i, j]);
      for (const [cx, cz] of spots) { if (ok === 1) break;
        ok = await g(([cx, cz]) => { const G = window.__game, B = G.bear84; if (B.st !== 'off' && Math.hypot(B.at[0] - cx, B.at[1] - cz) < 12 || Math.hypot(21 - cx, 29 - cz) < 6) return 'bear'; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.eggsNow(); }, [cx, cz]); if (ok === 1) console.log(nm, 'try', cx, cz, ok); }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.eggs197.st === 'set' || window.__game.eggs197.st === 'off', 120000); R = await S(); if (R.st !== 'set') { console.log(nm, 'abort', JSON.stringify(R), JSON.stringify(await g(() => window.__game.bear84))); ok = 0; for (let q = 0; q < 12 && ok !== 1; q++) { await page.waitForTimeout(10000); ok = await g(() => window.__game.eggsNow()); console.log(nm, 'retry', ok, JSON.stringify(await g(() => { const B = window.__game.bear84; return [B.st, B.at]; }))); } await until(() => window.__game.eggs197.st === 'set', 120000); } await look(-.4, 4, .5); await page.waitForTimeout(300); R = await snap('set'); console.log(nm, 'set', JSON.stringify(R));
      await until(() => window.__game.eggs197.st === 'place', 30000); await page.waitForTimeout(250); R = await snap('place'); console.log(nm, 'place', JSON.stringify(R));
      await until(() => window.__game.eggs197.st === 'roll' && window.__game.eggs197.moving > 0 && window.__game.eggs197.pos.some(p => p[2] === 'g'), 30000); R = await snap('roll'); console.log(nm, 'roll', JSON.stringify(R));
      await until(() => window.__game.eggs197.rolls >= 5, 200000); await look(0, 4.5, .55); await page.waitForTimeout(200); R = await snap('grass'); console.log(nm, 'grass', JSON.stringify(R));
      await until(() => window.__game.eggs197.st === 'collect', 200000); await page.waitForTimeout(600); R = await snap('collect'); console.log(nm, 'collect', JSON.stringify(R));
      await until(() => window.__game.eggs197.st === 'off', 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/яйц[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('eggs197')));
    }); await pg.close(); }
};
