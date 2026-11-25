// v150: maple seeds spin down from the trees on a windy autumn day, singly and in gusts, and lie on the ground.
// Forced with mapleNow() (a gust) at several camera spots; DPR=2 close-ups of the gust, the fall and the seeds on the ground.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life150-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '150'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.maple150)));
      const shot = n => page.screenshot({ path: SP + 'v150-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(2.4); G.setEve(0); G.weather('clear', 999); G.windSet(.8, .6); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .5; G.applyCam(); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[21, 28], [15, 35], [16, 16], [28, 22], [40, 30], [22, 12]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.mapleNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.pos[0], R.pos[2], 9, .6, .62); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'gust', JSON.stringify(R)); await shot('gust');
      await g(() => window.__game.mapleNow()); await page.waitForTimeout(3500); R = await S(); console.log(nm, 'fall', JSON.stringify(R)); await shot('fall');
      await until(() => window.__game.maple150.ground >= 4, 60000); R = await S(); const gp = await g(() => { const L = window.__game.maple150; return L.pos; }); console.log(nm, 'ground', JSON.stringify(R));
      await page.waitForTimeout(1500); await shot('ground');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/крылатк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('maple150')));
    }); await pg.close(); }
};
