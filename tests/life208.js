// v208: wattle fence. In spring a resident drives five stakes by a house near the view and weaves rods between them row by row.
// Forced with wattleNow(); DPR=2 close-ups face-on to the fence.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life208-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '208'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.wattle208)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v208-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v208-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.5); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [28, 22], [21, 28], [20, 14], [15, 35], [30, 36]]) {
        await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.wattleNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); const F = R.fence, look = (d, p, dy) => lookAt(F[0], F[1], d, F[2] + (dy || 0), p);
      await until(() => window.__game.wattle208.st === 'stakes', 150000); await page.waitForTimeout(3000); await look(3.2, .4, .3); await shot('stakes');
      await until(() => window.__game.wattle208.st === 'weave', 60000); await page.waitForTimeout(4000); await shot('weave');
      await until(() => window.__game.wattle208.fence && window.__game.wattle208.fence[3] > .7, 120000); await shot('weave2');
      await until(() => window.__game.wattle208.st === 'off', 60000); await page.waitForTimeout(1500); await look(2.8, .35, 0); await shot('done');
      await look(3, .45, .9); await page.waitForTimeout(400); await shot('side');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/плетень[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('wattle208')));
      await g(() => window.__game.setSeason(2.5)); await page.waitForTimeout(1500); console.log(nm, 'autumn ok', await g(() => window.__game.wattle208.ok));
    }); await pg.close(); }
};
