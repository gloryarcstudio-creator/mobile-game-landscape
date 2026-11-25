// v172: the golden oriole flies in, sings on tree tops near the view, hops from tree to tree and flies off.
// Forced with orioleNow(); the camera looks at the bird's tree for DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life172-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '172'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.oriole172)));
      const shot = n => page.screenshot({ path: SP + 'v172-' + nm + '-' + n + '.png' });
      const follow = d => g(([d]) => { const G = window.__game, R = G.oriole172; if (R.on) { G.cam.tx = R.pos[0]; G.cam.tz = R.pos[2]; G.cam.dist = d; G.cam.pitch = .42; G.applyCam(); } }, [d]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[21, 28], [28, 22], [15, 35], [20, 14], [16, 16]]) { ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.orioleNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      await page.waitForTimeout(1200); await follow(9); await page.waitForTimeout(300); R = await S(); console.log(nm, 'in', JSON.stringify(R)); await shot('in');
      await until(() => window.__game.oriole172.st === 'sing' || !window.__game.oriole172.on, 60000); await follow(9); await page.waitForTimeout(250); R = await S(); console.log(nm, 'sing', JSON.stringify(R)); await shot('sing');
      await until(() => window.__game.oriole172.st === 'hop' || !window.__game.oriole172.on, 60000); await page.waitForTimeout(500); R = await S(); console.log(nm, 'hop', JSON.stringify(R)); await shot('hop');
      await until(() => window.__game.oriole172.st === 'sit' || !window.__game.oriole172.on, 60000); await follow(9); await page.waitForTimeout(400); R = await S(); console.log(nm, 'sit2', JSON.stringify(R)); await shot('sit2');
      await until(() => window.__game.oriole172.st === 'sing' || !window.__game.oriole172.on, 60000); await page.waitForTimeout(250); R = await S(); console.log(nm, 'sing2', JSON.stringify(R)); await shot('sing2');
      await until(() => window.__game.oriole172.st === 'out' || !window.__game.oriole172.on, 120000); await page.waitForTimeout(600); R = await S(); console.log(nm, 'out', JSON.stringify(R)); await shot('out');
      await until(() => !window.__game.oriole172.on, 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/иволг[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('oriole172')));
    }); await pg.close(); }
};
