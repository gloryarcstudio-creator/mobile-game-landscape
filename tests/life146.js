// v146: a whirlwind runs across the land near the view on a windy day: summer dust and autumn leaves.
// Forced with whirlNow() after windSet; DPR=2 close-ups of the column at its start, middle and fading.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life146-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '146'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.whirl146)));
      const shot = n => page.screenshot({ path: SP + 'v146-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      for (const [season, tag] of [[1.5, 'summer'], [2.4, 'autumn']]) {
        await g(s => { const G = window.__game; G.setSeason(s); G.setEve(0); G.weather('clear', 999); G.windSet(.9, .85); G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 16; G.cam.yaw = .6; G.cam.pitch = .6; G.applyCam(); }, season);
        await page.waitForTimeout(2500); let R = await S(); console.log(nm, tag, 'before', JSON.stringify(R));
        let ok = 0; for (const [cx, cz] of [[16, 16], [15, 35], [28, 22], [40, 30], [22, 12]]) { if (ok) break; ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.whirlNow(); }, [cx, cz]); } R = await S(); console.log(nm, tag, 'start', ok, JSON.stringify(R)); if (!ok) continue;
        await lookAt(R.pos[0], R.pos[1], 9, .6, .45);
        await until(() => window.__game.whirl146.k > .9, 30000); R = await S(); console.log(nm, tag, 'full', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[1], 9, .6, .45); await page.waitForTimeout(200); await shot(tag + '-full');
        await page.waitForTimeout(3000); R = await S(); console.log(nm, tag, 'mid', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[1], 9, 1.6, .35); await page.waitForTimeout(200); await shot(tag + '-mid');
        await until(() => !window.__game.whirl146.on, 90000); R = await S(); console.log(nm, tag, 'end', JSON.stringify(R));
      }
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/вихрь[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('whirl146')));
    }); await pg.close(); }
};
