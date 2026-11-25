// v151: a lynx at a forest edge in winter: comes out of the trees, looks round, walks leaving prints, pounces into the snow, goes back.
// Forced with lynxNow() at several camera spots; DPR=2 close-ups of the look, the walk, the pounce and the prints left behind.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life151-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '151'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.lynx151)));
      const shot = n => page.screenshot({ path: SP + 'v151-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); G.cam.dist = 16; G.cam.yaw = .6; G.cam.pitch = .6; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[15, 35], [21, 28], [30, 36], [8, 30], [34, 14], [16, 16], [28, 22], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.lynxNow(); }, [cx, cz]); R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.pos[0], R.pos[1], 9, .6, .5);
      await until(() => window.__game.lynx151.st === 'look', 60000); await page.waitForTimeout(1200); R = await S(); console.log(nm, 'look', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[1], 9, .6, .5); await page.waitForTimeout(150); R = await S(); await shot('look');
      await until(() => window.__game.lynx151.st === 'walk', 60000); await page.waitForTimeout(2500); R = await S(); console.log(nm, 'walk', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[1], 9, .6, .5); await page.waitForTimeout(150); R = await S(); console.log(nm, 'walk2', JSON.stringify(R)); await shot('walk');
      await until(() => window.__game.lynx151.st === 'crouch', 150000); R = await S(); await lookAt(R.pos[0], R.pos[1], 9, .6, .5); await page.waitForTimeout(250); R = await S(); console.log(nm, 'crouch', JSON.stringify(R)); await shot('crouch');
      await until(() => window.__game.lynx151.st === 'dig', 30000); R = await S(); console.log(nm, 'dig', JSON.stringify(R)); await shot('pounce');
      await until(() => !window.__game.lynx151.on, 150000); R = await S(); console.log(nm, 'end', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[1], 10, .6, .6); await page.waitForTimeout(300); await shot('prints');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/рысь[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('lynx151')));
    }); await pg.close(); }
};
