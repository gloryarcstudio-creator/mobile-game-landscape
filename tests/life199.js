// v199: the cormorant. A cormorant lands on a low bank near the view, dries its wings spread wide, swims low, dives, comes up with a fish
// and swallows it, then climbs back to dry. Forced with cormorantNow() in summer at banks near the village; DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life199-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '199'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.cormorant199)));
      const shot = n => page.screenshot({ path: SP + 'v199-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v199-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      let YAW = .6; const follow = async (d, p) => { const R = await S(); await lookAt(R.at[0], R.at[2], d || 3.5, YAW, p || .4); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 16; G.cam.tz = 16; G.cam.dist = 10; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[20, 26], [12, 20], [16, 16], [8, 14], [24, 12], [14, 30], [30, 20]]) { if (ok === 1) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.cormorantNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); YAW = .6;
      await until(() => window.__game.cormorant199.st === 'dry' && window.__game.cormorant199.wingK > .95, 60000); await follow(3.5, .35); await page.waitForTimeout(400); R = await snap('dry'); console.log(nm, 'dry', JSON.stringify(R));
      await until(() => window.__game.cormorant199.st === 'swim', 120000); await follow(4, .45); await page.waitForTimeout(500); R = await snap('swim'); console.log(nm, 'swim', JSON.stringify(R));
      await until(() => window.__game.cormorant199.st === 'gulp' || window.__game.cormorant199.dives >= 3, 120000); await follow(4, .45); R = await snap('gulp'); console.log(nm, 'gulp', JSON.stringify(R));
      await until(() => window.__game.cormorant199.st === 'climb' || window.__game.cormorant199.st === 'dry' && window.__game.cormorant199.dives === 0 && window.__game.cormorant199.life > 20, 300000); R = await S(); console.log(nm, 'back', JSON.stringify(R));
      await until(() => window.__game.cormorant199.st === 'dry' && window.__game.cormorant199.wingK > .9, 60000); await follow(3.5, .35); R = await snap('dry2'); console.log(nm, 'dry2', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/баклан[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('cormorant199')));
    }); await pg.close(); }
};
