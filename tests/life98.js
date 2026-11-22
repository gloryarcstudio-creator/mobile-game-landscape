// v98: a whale crosses the open sea near the view: it blows a spout, shows its back, dives with the flukes up and rises again further on.
// Forced with whaleNow() (the game sends one every few minutes of fitting weather). DPR=2 close-ups of the spout, the back and the dive.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life98-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.whale98)));
      const shot = n => page.screenshot({ path: SP + 'v98-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      let ok = false;
      for (const [x, z] of [[22, 22], [16, 16], [26, 14], [12, 26], [40, 30]]) { await lookAt(x, z, 26, .4, .86); await page.waitForTimeout(1500); for (let k = 0; k < 5 && !ok; k++) { ok = await g(() => window.__game.whaleNow()); if (!ok) await page.waitForTimeout(800); } if (ok) break; }
      let R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      // side view of where the body will be: 1.15 ahead of the tail stock, a little further on by the time it breathes
      const side = async (ahead, d, p) => { const r = await S(), a = Math.atan2(r.dir[0], r.dir[1]); await lookAt(r.at[0] + r.dir[0] * ahead, r.at[1] + r.dir[1] * ahead, d, a + Math.PI / 2 + .35, p); return r; };
      await side(1.6, 10, .42);
      await until(() => window.__game.whale98.spout > .3, 30000); R = await S(); console.log(nm, 'blow', JSON.stringify(R)); await shot('blow');
      await until(() => window.__game.whale98.ph === 1 && window.__game.whale98.u > .8, 30000); R = await S(); console.log(nm, 'back', JSON.stringify(R)); await shot('back');
      await lookAt(R.at[0], R.at[1], 22, Math.atan2(R.dir[0], R.dir[1]) + 2.2, .8); await page.waitForTimeout(100); await shot('wide');
      await side(.6, 9, .32);
      await until(() => window.__game.whale98.ph === 2 && window.__game.whale98.u > 1.05, 30000); R = await S(); console.log(nm, 'dive', JSON.stringify(R)); await shot('dive');
      await until(() => window.__game.whale98.ph === 3, 30000); R = await S(); console.log(nm, 'under', JSON.stringify(R));
      await side(2.2, 10, .42);
      await until(() => window.__game.whale98.blows >= 2 || !window.__game.whale98.on, 40000); R = await S(); console.log(nm, 'blow2', JSON.stringify(R)); await page.waitForTimeout(250); await shot('blow2');
      await until(() => !window.__game.whale98.on, 120000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/кит[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('whale98')));
    }); await pg.close(); }
};
