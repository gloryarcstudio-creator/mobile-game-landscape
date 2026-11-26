// v206: tadpoles. In spring kids crouch at a low bank with a jar, scoop tadpoles, look at them and pour them back. Forced with tadpNow().
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life206-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '206'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.tadp206)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v206-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v206-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.6); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 12; G.cam.yaw = .6; G.cam.pitch = .5; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (let k = 0; k < 6 && !ok; k++) { ok = await g(() => window.__game.tadpNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) await page.waitForTimeout(4000); }
      await until(() => window.__game.tadp206.kids.some(k => k[0] === 'play' && k[2]), 200000); R = await S();
      const ln = async (d, p) => { const R = await S(); if (R.at) { const yaw = await g(() => window.__game.cam.yaw); await lookAt(R.at[0], R.at[1], d, R.wa + .45, p); } };
      await ln(3, .4); await page.waitForTimeout(400);
      await until(() => window.__game.tadp206.kids.some(k => k[2] === 'scoop'), 60000); await page.waitForTimeout(900); await ln(3, .55); await shot('scoop');
      await until(() => window.__game.tadp206.kids.some(k => k[2] === 'look'), 60000); await page.waitForTimeout(900); await ln(2.6, .5); await shot('look');
      await until(() => window.__game.tadp206.kids.some(k => k[2] === 'pour'), 60000); await page.waitForTimeout(500); await shot('pour');
      await lookAt(R.at[0], R.at[1], 9, .6, .55); await page.waitForTimeout(500); await shot('wide');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/головастик[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('tadp206')));
      await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(1500); console.log(nm, 'autumn ok', await g(() => window.__game.tadp206.ok));
    }); await pg.close(); }
};
