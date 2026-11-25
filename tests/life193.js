// v193: the herbalist. A resident picks four flowering tufts on a summer lawn, then hangs herb bunches on a string at a house front to dry.
// Forced with herbNow() from camera spots in summer with the camera on the front (+z) side; DPR=2 shots of picking, hanging and drying.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life193-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '193'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.herb193)));
      const shot = n => page.screenshot({ path: SP + 'v193-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async (n, key) => { const R = await S(); fs.writeFileSync(SP + 'v193-' + nm + '-' + n + '.json', JSON.stringify(R[key || 'scr'] || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(.08); G.weather('clear', 999); G.cam.dist = 11; G.cam.yaw = .15; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[8, 16], [7, 15], [10, 16], [16, 16], [41, 16], [12, 18], [20, 14], [11, 15], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.herbNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const mx = R.mid[0], mz = R.mid[1], lx = R.lawn[0] + .5, lz = R.lawn[1] + .5;
      await until(() => window.__game.herb193.st === 'pick' && window.__game.herb193.picked >= 1, 90000); await lookAt(lx, lz, 4, .15, .45); await page.waitForTimeout(400); R = await snap('pick', 'lscr'); console.log(nm, 'pick', JSON.stringify(R));
      await until(() => window.__game.herb193.st === 'hang' && window.__game.herb193.hung >= 2, 90000); await lookAt(mx, mz + .5, 4, .12, .3); await page.waitForTimeout(100); R = await snap('hang'); console.log(nm, 'hang', JSON.stringify(R));
      await until(() => window.__game.herb193.st === 'off', 60000); await page.waitForTimeout(500); R = await snap('hung'); console.log(nm, 'hung', JSON.stringify(R));
      await until(() => window.__game.herb193.dry > 90, 600000); R = await snap('dry'); console.log(nm, 'dry', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/травы[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('herb193')));
    }); await pg.close(); }
};
