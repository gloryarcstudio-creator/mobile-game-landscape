// v234: jellyfish. A bloom of moon jellies drifts under the surface of the open sea near the view. jellyNow() starts one at once.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life234-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '234'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.jelly234)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v234-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v234-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.55); G.setEve(.05); G.weather('clear', 999); });
      await page.waitForTimeout(1000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0;
      for (const [x, z] of [[22, 22], [16, 16], [26, 14], [12, 26], [30, 24]]) { await lookAt(x, z, 14, .6, .55); await page.waitForTimeout(800); for (let k = 0; k < 4 && ok !== 1; k++) ok = await g(() => window.__game.jellyNow()); console.log(nm, 'try', x, z, ok); if (ok === 1) break; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); if (ok !== 1) return;
      await until(() => window.__game.jelly234.k > .95, 30000); R = await S();
      await lookAt(R.c[0], R.c[1], 10, .6, .6); await page.waitForTimeout(200); await shot('wide');
      R = await S(); await lookAt(R.list[0][0], R.list[0][1], 5, .6, .75); await page.waitForTimeout(100); await shot('close');
      await page.waitForTimeout(700); R = await S(); await lookAt(R.list[0][0], R.list[0][1], 5, .6, .75); await shot('close2');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/медуз[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('jelly234')));
      await lookAt(R.c[0] + 20, R.c[1], 14, .6, .55); await until(() => !window.__game.jelly234.on, 30000); console.log(nm, 'away', JSON.stringify(await S()));
    }); await pg.close(); }
};
