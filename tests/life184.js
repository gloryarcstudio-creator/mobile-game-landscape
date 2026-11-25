// v184: lambs by the sheep at the farm or weaver near the view: they follow their mothers, pronk, bleat and suckle.
// Forced with lambNow() at several camera spots in spring; DPR=2 close-ups of a pronk, suckling and following.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life184-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '184'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.lamb184)));
      const shot = n => page.screenshot({ path: SP + 'v184-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.5); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [12, 20], [20, 14], [28, 22], [21, 28], [15, 35], [40, 30], [22, 12], [10, 24], [30, 12]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.lambNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why, R.sheepOk); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await page.waitForTimeout(1500); R = await S(); await lookAt(R.pos[0][0], R.pos[0][1], 6, .6, .45);
      await until(() => window.__game.lamb184.sts.includes('frolic'), 60000); await page.waitForTimeout(150); R = await S(); console.log(nm, 'frolic', JSON.stringify(R)); { const k = R.sts.indexOf('frolic'); await lookAt(R.pos[k][0], R.pos[k][1], 5, .6, .4); } await page.waitForTimeout(80); R = await S(); fs.writeFileSync(SP + 'v184-' + nm + '-frolic.json', JSON.stringify(R.scrs[R.sts.indexOf('frolic')] || R.scr)); await shot('frolic');
      await until(() => window.__game.lamb184.sts.includes('nurse'), 90000); await page.waitForTimeout(1200); R = await S(); console.log(nm, 'nurse', JSON.stringify(R)); { const k = R.sts.indexOf('nurse'); if (k >= 0) await lookAt(R.pos[k][0], R.pos[k][1], 5, 1.4, .4); } await page.waitForTimeout(150); R = await S(); fs.writeFileSync(SP + 'v184-' + nm + '-nurse.json', JSON.stringify(R.scrs[R.sts.indexOf('nurse')] || R.scr)); await shot('nurse');
      await lookAt(R.pos[0][0], R.pos[0][1], 6, 2.4, .4); await page.waitForTimeout(400); R = await S(); fs.writeFileSync(SP + 'v184-' + nm + '-side.json', JSON.stringify(R.scr)); await shot('side');
      await page.waitForTimeout(8000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      await g(() => window.__game.setSeason(1.3)); await until(() => !window.__game.lamb184.on, 30000); R = await S(); console.log(nm, 'summer', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/ягнят[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('lamb184')));
    }); await pg.close(); }
};
