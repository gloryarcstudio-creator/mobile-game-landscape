// v176: the bittern: on spring evenings it booms in the reeds by a pond near the view, and takes the sky pose when someone comes near.
// Forced with bitternNow() and bitternSky(); the camera looks at the bird for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life176-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '176'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.bittern176)));
      const shot = n => page.screenshot({ path: SP + 'v176-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.bittern176; if (R.on) { G.cam.tx = R.pos[0]; G.cam.tz = R.pos[2]; G.cam.dist = d; G.cam.pitch = .45; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.6); G.setEve(.45); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [20, 14], [21, 28], [28, 22], [15, 35]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.bitternNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await until(() => window.__game.bittern176.st === 'hunch' || !window.__game.bittern176.on, 120000); await follow(9); await page.waitForTimeout(1200); R = await S(); console.log(nm, 'hunch', JSON.stringify(R)); await shot('hunch');
      await until(() => window.__game.bittern176.st === 'boom' || !window.__game.bittern176.on, 120000); await until(() => window.__game.bittern176.nx >= 1.4 || !window.__game.bittern176.on, 60000); R = await S(); console.log(nm, 'boom', JSON.stringify(R)); await shot('boom');
      await page.waitForTimeout(700); R = await S(); console.log(nm, 'ring', JSON.stringify(R)); await shot('ring');
      await until(() => window.__game.bittern176.st === 'hunch' || !window.__game.bittern176.on, 120000); console.log(nm, 'sky?', await g(() => window.__game.bitternSky())); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'sky', JSON.stringify(R)); await shot('sky');
      await until(() => window.__game.bittern176.st === 'out' || !window.__game.bittern176.on, 400000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'out', JSON.stringify(R)); await shot('out');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/выпь[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('bittern176')));
    }); await pg.close(); }
};
