// v173: digging potatoes: a resident digs six hills by a house with a fork, picks the potatoes into a basket and carries it home.
// Forced with harvestNow(); the camera looks at the patch for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life173-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '173'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.harvest173)));
      const shot = n => page.screenshot({ path: SP + 'v173-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.harvest173; if (R.c >= 0) { G.cam.tx = R.ctr[0]; G.cam.tz = R.ctr[1]; G.cam.dist = d; G.cam.pitch = .55; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.25); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [20, 14], [21, 28], [28, 22], [15, 35]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.harvestNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await until(() => window.__game.harvest173.st === 'step' || window.__game.harvest173.st === 'off', 120000); await follow(9); await page.waitForTimeout(400); R = await S(); console.log(nm, 'start', JSON.stringify(R)); await shot('start');
      await until(() => window.__game.harvest173.dug >= 1 || window.__game.harvest173.st === 'off', 60000); await page.waitForTimeout(500); R = await S(); console.log(nm, 'dug', JSON.stringify(R)); await shot('dug');
      await until(() => window.__game.harvest173.st === 'pick' || window.__game.harvest173.st === 'off', 60000); await page.waitForTimeout(900); R = await S(); console.log(nm, 'pick', JSON.stringify(R)); await shot('pick');
      await until(() => window.__game.harvest173.dug >= 4 || window.__game.harvest173.st === 'off', 120000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'dug4', JSON.stringify(R)); await shot('dug4');
      await until(() => window.__game.harvest173.st === 'home' || window.__game.harvest173.st === 'put' || window.__game.harvest173.st === 'left' || window.__game.harvest173.st === 'off', 120000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'home', JSON.stringify(R)); await shot('home');
      await until(() => window.__game.harvest173.st === 'left' || window.__game.harvest173.st === 'off', 120000); R = await S(); console.log(nm, 'left', JSON.stringify(R)); await shot('left');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/картошк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('harvest173')));
    }); await pg.close(); }
};
