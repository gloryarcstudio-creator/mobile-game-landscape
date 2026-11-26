// v242: sunbeam spot. zayNow() sends up to three home kids: the first holds a mirror, a sun spot dances on the grass, the others chase it.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life242-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '242'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.zay242)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v242-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v242-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(2500); console.log(nm, 'before', JSON.stringify(await S()));
      let tot = 0; for (const [cx, cz] of [[16, 16], [21, 28], [28, 22], [12, 20]]) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); const k = await g(() => window.__game.zayNow()); tot += k; console.log(nm, 'try', cx, cz, k); if (tot) break; }
      if (!tot) return;
      for (let k = 0; k < 20 && (await S()).kids.length < 3; k++) { await page.waitForTimeout(2500); tot += await g(() => window.__game.zayNow()); }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.zay242.on, 120000); R = await S();
      for (const [n, yw, pt] of [['spot', .6, .6], ['spot2', .6, 1.0]]) { await lookAt(R.at[0], R.at[2], 5, yw, pt); await page.waitForTimeout(800); await shot(n); }
      await until(() => window.__game.zay242.kids.filter(k => k[0] === 'play').length >= 2, 90000); R = await S();
      for (const [n, yw, pt] of [['chase', .6, .6], ['chase2', .6, .8], ['chase3', .6, .6]]) { await lookAt(R.at[0], R.at[2], 5, yw, pt); await page.waitForTimeout(1500); await shot(n); }
      await until(() => window.__game.zay242.stomps >= 2, 90000); console.log(nm, 'stomps', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/зайчик[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('zay242')));
      await g(() => window.__game.setEve(.7)); await until(() => window.__game.zay242.cells === 0, 120000); console.log(nm, 'evening', JSON.stringify(await S()));
    }); await pg.close(); }
};
