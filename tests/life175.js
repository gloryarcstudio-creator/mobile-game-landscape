// v175: flower wreaths: two residents pick field flowers near the view, weave wreaths and put them on each other's heads.
// Forced with wreathNow(); the camera looks at the flower spot for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life175-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '175'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.wreath175)));
      const shot = n => page.screenshot({ path: SP + 'v175-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.wreath175; if (R.c >= 0) { G.cam.tx = R.ctr[0]; G.cam.tz = R.ctr[1]; G.cam.dist = d; G.cam.pitch = .5; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [20, 14], [21, 28], [28, 22], [15, 35]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.wreathNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await follow(9); await until(() => window.__game.wreath175.st === 'pick' || window.__game.wreath175.st === 'off' || window.__game.wreath175.st === 'left', 150000); await follow(9); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'pick', JSON.stringify(R)); await shot('pick');
      await until(() => window.__game.wreath175.st === 'weave' || window.__game.wreath175.st === 'left', 120000); await until(() => window.__game.wreath175.woven >= 6 || window.__game.wreath175.st !== 'weave', 60000); R = await S(); console.log(nm, 'weave', JSON.stringify(R)); await shot('weave');
      await until(() => window.__game.wreath175.st === 'crown' || window.__game.wreath175.st === 'left', 60000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'crown', JSON.stringify(R)); await shot('crown');
      await until(() => window.__game.wreath175.st === 'joy' || window.__game.wreath175.st === 'left', 60000); await page.waitForTimeout(800); R = await S(); console.log(nm, 'joy', JSON.stringify(R)); await shot('joy');
      await until(() => window.__game.wreath175.st === 'left', 60000); await page.waitForTimeout(4000); R = await S(); console.log(nm, 'wear', JSON.stringify(R)); await shot('wear');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/венк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('wreath175')));
    }); await pg.close(); }
};
