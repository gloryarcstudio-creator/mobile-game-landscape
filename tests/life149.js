// v149: a blackbird hops on a lawn, listens with its head tilted and pulls a worm out of the ground.
// Forced with blackbirdNow() at several camera spots; DPR=2 close-ups of listening, pulling and swallowing.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life149-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '149'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.blackbird149)));
      const shot = n => page.screenshot({ path: SP + 'v149-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [15, 35], [28, 22], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.blackbirdNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.blackbird149.st === 'listen', 60000); R = await S(); console.log(nm, 'listen', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 9, .6, .4); await page.waitForTimeout(250); R = await S(); await shot('listen');
      await until(() => window.__game.blackbird149.st === 'pull', 90000); await page.waitForTimeout(2600); R = await S(); console.log(nm, 'pull', JSON.stringify(R)); await lookAt(R.pos[0], R.pos[2], 9, .6, .4); await page.waitForTimeout(150); R = await S(); console.log(nm, 'pull2', JSON.stringify(R)); await shot('pull');
      await until(() => window.__game.blackbird149.st === 'eat', 60000); await page.waitForTimeout(500); R = await S(); console.log(nm, 'eat', JSON.stringify(R)); await shot('eat');
      await until(() => !window.__game.blackbird149.on, 150000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/дрозд[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('blackbird149')));
    }); await pg.close(); }
};
