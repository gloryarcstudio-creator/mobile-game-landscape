// v230: water striders. A handful of water striders rest on calm summer water near the view and skate in jerks. Forced with striderNow().
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life230-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '230'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.strider230)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v230-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v230-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0; for (const [cx, cz] of [[18, 15], [16, 16], [12, 20], [8, 17], [21, 28], [20, 14], [10, 24], [15, 35]]) {
        await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.striderNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.strider230.g >= 1, 30000); await lookY(R.at[0], R.wy, R.at[1], 9, .6, .62); await page.waitForTimeout(1500); await shot('rest');
      const g0 = (await S()).glides; await until(new Function('return window.__game.strider230.glides>' + (g0 + 2)), 30000); await shot('glide');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/водомерк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('strider230')));
      await lookAt(R.at[0] + 20, R.at[1], 14, .6, .55); await until(() => !window.__game.strider230.on, 60000); console.log(nm, 'away', JSON.stringify(await S()));
    }); await pg.close(); }
};
