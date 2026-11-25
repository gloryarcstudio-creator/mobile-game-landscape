// v174: a hawk over the farm: it circles and calls, the farm hens hide in the furrows between the crop rows, it swoops once and flies off.
// Forced with hawkNow(); the camera looks at the farm for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life174-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '174'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.hawk174)));
      const shot = n => page.screenshot({ path: SP + 'v174-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.hawk174; if (R.ctr) { G.cam.tx = R.ctr[0]; G.cam.tz = R.ctr[1]; G.cam.dist = d; G.cam.pitch = .55; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[21, 28], [16, 16], [20, 14], [28, 22], [15, 35]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.cam.pitch = .55; G.cam.dist = 11; G.applyCam(); return G.hawkNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await follow(11); await until(() => window.__game.hawk174.alarm || !window.__game.hawk174.on, 120000); await page.waitForTimeout(1200); await follow(11); R = await S(); console.log(nm, 'run', JSON.stringify(R)); await shot('run');
      await until(() => window.__game.hawk174.hidden >= 2 || window.__game.hawk174.st === 'dive' || !window.__game.hawk174.on, 120000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'hidden', JSON.stringify(R)); await shot('hidden');
      await until(() => window.__game.hawk174.st === 'dive' || !window.__game.hawk174.on, 120000); await until(() => window.__game.hawk174.low <= 1.0 || window.__game.hawk174.st !== 'dive', 60000); R = await S(); console.log(nm, 'dive', JSON.stringify(R)); await shot('dive');
      await until(() => window.__game.hawk174.st === 'out' || !window.__game.hawk174.on, 60000); await page.waitForTimeout(500); R = await S(); console.log(nm, 'out', JSON.stringify(R)); await shot('out');
      await until(() => !window.__game.hawk174.alarm, 60000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'after', JSON.stringify(R)); await shot('after');
      await until(() => window.__game.hawk174.out === 0, 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/ястреб[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('hawk174')));
    }); await pg.close(); }
};
