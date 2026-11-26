// v207: sack race. In summer 2-3 kids race in sacks on a lawn near the houses, some fall, the winner jumps, they race back. Forced with sackNow().
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life207-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '207'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sack207)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v207-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v207-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 12; G.cam.yaw = .6; G.cam.pitch = .5; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (let k = 0; k < 8 && !ok; k++) { ok = await g(() => window.__game.sackNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) await page.waitForTimeout(4000); }
      await until(() => window.__game.sack207.n >= 2, 200000); R = await S(); console.log(nm, 'pair', JSON.stringify(R));
      const c = R.c, cx = c % 70 + .5, cz = Math.floor(c / 70) + .5, side = R.a + Math.PI / 4;
      await lookAt(cx, cz, 4.5, side, .45); await page.waitForTimeout(400);
      await until(() => window.__game.sack207.st === 'race', 60000); await page.waitForTimeout(2500); await shot('race');
      await until(() => window.__game.sack207.falls > 0 || window.__game.sack207.done > 0, 60000); await page.waitForTimeout(500); await shot('race2');
      await until(() => window.__game.sack207.st === 'fin', 60000); await page.waitForTimeout(400); await shot('fin');
      await until(() => window.__game.sack207.st === 'race', 60000); await page.waitForTimeout(3500); await shot('back');
      await lookAt(cx, cz, 9, .6, .55); await page.waitForTimeout(500); await shot('wide');
      await until(() => window.__game.sack207.races >= 2, 120000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/мешках[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sack207')));
      await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(1500); console.log(nm, 'autumn ok', await g(() => window.__game.sack207.ok));
    }); await pg.close(); }
};
