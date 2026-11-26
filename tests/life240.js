// v240: kids jump into puddles after rain. puddleNow(n) makes full puddles near the view, luzhaNow() sends up to two home kids.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life240-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '240'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.luzha240)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v240-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v240-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(2000);
      console.log(nm, 'made', await g(() => window.__game.puddleNow(5)));
      let tot = 0; for (let k = 0; k < 12 && tot < 2; k++) { tot += await g(() => window.__game.luzhaNow()); if (tot < 2) await page.waitForTimeout(2000); }
      let R = await S(); console.log(nm, 'start', tot, JSON.stringify(R)); if (!tot) return;
      await until(() => window.__game.luzha240.jumps >= 1, 120000); R = await S();
      for (const [n, yw, pt] of [['jump', 2.17, .6], ['jump2', -0.97, .6], ['jump3', .6, 1.0], ['jump4', 3.74, 1.0]]) { await lookAt(R.at[0], R.at[1], 5, yw, pt); await page.waitForTimeout(700); await shot(n); }
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/по лужам[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('luzha240')));
      await until(() => window.__game.luzha240.kids.length === 0, 300000); console.log(nm, 'dry', JSON.stringify(await S()));
    }); await pg.close(); }
};
