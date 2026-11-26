// v205: great crested grebes dance on the water in spring: surface, swim together, head-shake face to face, dive, come up with weed,
// rush together and rise breast to breast, then swim off side by side. Forced with grebeNow(); DPR=2 close-ups side-on.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life205-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '205'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.grebe205)));
      const shot = n => page.screenshot({ path: SP + 'v205-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v205-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const YAW = .6, look = async (d, p) => { const R = await S(); if (R.c) await lookAt(R.c[0], R.c[1], d || 3.5, Math.atan2(R.u[0], R.u[1]), p || .4); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.5); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 19, 14, YAW, .55); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 19], [20, 14], [21, 28], [28, 22], [15, 35], [30, 36], [8, 30], [34, 14], [34, 28]]) {
        await lookAt(cx, cz, 14, YAW, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.grebeNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); await look(4, .45);
      await until(() => window.__game.grebe205.st === 'shake', 60000); await page.waitForTimeout(1200); await look(3, .4); R = await snap('shake'); console.log(nm, 'shake', JSON.stringify(R));
      await until(() => window.__game.grebe205.st === 'rush', 60000); await page.waitForTimeout(500); R = await snap('rush'); console.log(nm, 'rush', JSON.stringify(R));
      await until(() => window.__game.grebe205.st === 'dance', 60000); await page.waitForTimeout(1500); await look(2.6, .3); R = await snap('dance'); console.log(nm, 'dance', JSON.stringify(R));
      await until(() => window.__game.grebe205.st === 'pair', 60000); await page.waitForTimeout(2500); await look(3.5, .45); R = await snap('pair'); console.log(nm, 'pair', JSON.stringify(R));
      await until(() => window.__game.grebe205.st === 'off', 60000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/чомги[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('grebe205')));
      await g(() => { const G = window.__game; G.setSeason(2.5); }); await page.waitForTimeout(1500); console.log(nm, 'autumn ok', await g(() => window.__game.grebe205.ok));
    }); await pg.close(); }
};
