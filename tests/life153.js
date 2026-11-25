// v153: a brood hen with chicks at a farm in late spring: the chicks trail behind her and peck, then she settles and hides them under her.
// Forced with broodNow() at several camera spots; DPR=2 close-ups of the walk, the hiding (broodSit) and the chicks coming out again.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life153-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '153'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.brood153)));
      const shot = n => page.screenshot({ path: SP + 'v153-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.75); G.setEve(0); G.weather('clear', 999); G.cam.dist = 16; G.cam.yaw = .6; G.cam.pitch = .6; G.applyCam(); });
      await page.waitForTimeout(5000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = R.on ? 1 : 0; for (const [cx, cz] of [[21, 28], [15, 35], [30, 36], [28, 22], [16, 16], [8, 30], [34, 14], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.broodNow(); }, [cx, cz]); R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.pos[0], R.pos[1], 4.5, .6, .5); await page.waitForTimeout(4000); R = await S(); await lookAt(R.pos[0], R.pos[1], 4.5, .6, .5); await page.waitForTimeout(200); R = await S(); console.log(nm, 'walk', JSON.stringify(R)); await shot('walk');
      await page.waitForTimeout(5000); R = await S(); await lookAt(R.pos[0], R.pos[1], 4, .6, .55); await page.waitForTimeout(200); R = await S(); console.log(nm, 'walk2', JSON.stringify(R)); await shot('walk2');
      await g(() => window.__game.broodSit()); await until(() => window.__game.brood153.st === 'sit' && window.__game.brood153.hid >= 5, 20000); await page.waitForTimeout(800);
      R = await S(); await lookAt(R.pos[0], R.pos[1], 4, .6, .55); await page.waitForTimeout(200); R = await S(); console.log(nm, 'sit', JSON.stringify(R)); await shot('sit');
      await until(() => window.__game.brood153.st === 'walk', 30000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'out', JSON.stringify(R)); await shot('out');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/наседк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('brood153')));
    }); await pg.close(); }
};
