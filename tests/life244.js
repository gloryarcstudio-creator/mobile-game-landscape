// v244: kids catch snowflakes on their tongues while snow falls. flakeNow() sends up to three home kids.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life244-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '244'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.flake244)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v244-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v244-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.3); G.setEve(.1); G.weather('rain', 999); });
      await lookAt(16, 16, 14, .6, .55); await until(() => window.__game.flake244.ok, 60000); console.log(nm, 'before', JSON.stringify(await S()));
      let tot = 0; for (let k = 0; k < 15 && tot < 2; k++) { tot += await g(() => window.__game.flakeNow()); if (tot < 2) await page.waitForTimeout(2000); }
      let R = await S(); console.log(nm, 'start', tot, JSON.stringify(R)); if (!tot) return;
      await until(() => window.__game.flake244.flakes >= 1, 120000); R = await S();
      for (const [n, yw, pt, wt] of [['fall', .6, .45, 300], ['fall2', .6, .45, 2500], ['fall3', .6, .65, 3000], ['fall4', 2.2, .45, 3000], ['fall5', 2.2, .45, 2500]]) { await lookY(R.at[0], R.at[1] + .2, R.at[2], 4, yw, pt); await page.waitForTimeout(wt); await shot(n); }
      await until(() => window.__game.flake244.catches >= 3, 90000); console.log(nm, 'catches', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/снежинки[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('flake244')));
      await g(() => window.__game.weather('clear', 999)); await until(() => window.__game.flake244.kids.every(k => k[0] !== 'play'), 120000); console.log(nm, 'clear', JSON.stringify(await S()));
    }); await pg.close(); }
};
