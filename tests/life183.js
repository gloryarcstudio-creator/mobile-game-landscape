// v183: sparrows bathe in the dust on a path near the view, hop, peck, flutter with dust puffs, and burst away.
// Forced with sparrowNow() at several camera spots; DPR=2 close-ups of the flock, a dust bath (two sides) and the burst away.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life183-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '183'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sparrow183)));
      const shot = n => page.screenshot({ path: SP + 'v183-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [16, 19], [20, 14], [28, 22], [21, 28], [15, 35], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.sparrowNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.ctr[0], R.ctr[1], 5, .6, .5); await page.waitForTimeout(300);
      await until(() => window.__game.sparrow183.sts.includes('bath') && window.__game.sparrow183.puffs > 4, 60000); await page.waitForTimeout(300); R = await S(); console.log(nm, 'bath', JSON.stringify(R)); fs.writeFileSync(SP + 'v183-' + nm + '-bath.json', JSON.stringify(R.scr)); await shot('bath');
      await lookAt(R.ctr[0], R.ctr[1], 4, 2.2, .45); await page.waitForTimeout(200); await until(() => window.__game.sparrow183.sts.includes('bath'), 30000); await page.waitForTimeout(400); R = await S(); console.log(nm, 'bath2', JSON.stringify(R)); fs.writeFileSync(SP + 'v183-' + nm + '-bath2.json', JSON.stringify(R.scr)); await shot('bath2');
      await g(() => window.__game.sparrowOut()); await page.waitForTimeout(500); R = await S(); console.log(nm, 'out', JSON.stringify(R)); fs.writeFileSync(SP + 'v183-' + nm + '-out.json', JSON.stringify(R.scr)); await shot('out');
      await until(() => !window.__game.sparrow183.on, 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R)); await shot('after');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/воробь[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sparrow183')));
    }); await pg.close(); }
};
