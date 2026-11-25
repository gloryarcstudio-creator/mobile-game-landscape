// v182: crabs come out of the sand at the water's edge near the view, scuttle sideways, spar, and run into the water.
// Forced with crabNow() at several camera spots; DPR=2 close-ups of the crabs out, sparring (if it happens) and fleeing, cropped by the getter scr.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life182-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '182'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.crab182)));
      const shot = n => page.screenshot({ path: SP + 'v182-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 19], [19, 15], [21, 28], [15, 35], [28, 22], [40, 30], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.crabNow(); }, [cx, cz]) === 1; console.log(nm, 'try', cx, cz, ok); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.home[0], R.home[1], 6, .6, .45); await page.waitForTimeout(300);
      await until(() => window.__game.crab182.sts.filter(s => s === 'pause' || s === 'scuttle' || s === 'spar').length >= 2, 30000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'out', JSON.stringify(R)); fs.writeFileSync(SP + 'v182-' + nm + '-out.json', JSON.stringify(R.scr)); await shot('out');
      await lookAt(R.home[0], R.home[1], 6, 2.2, .45); await page.waitForTimeout(400); R = await S(); fs.writeFileSync(SP + 'v182-' + nm + '-out2.json', JSON.stringify(R.scr)); await shot('out2');
      await until(() => window.__game.crab182.sts.includes('spar'), 40000); await page.waitForTimeout(400); R = await S(); console.log(nm, 'spar', JSON.stringify(R)); fs.writeFileSync(SP + 'v182-' + nm + '-spar.json', JSON.stringify(R.scr)); await shot('spar');
      await g(() => window.__game.crabFlee()); await until(() => window.__game.crab182.sts.includes('sink'), 20000); R = await S(); console.log(nm, 'flee', JSON.stringify(R)); fs.writeFileSync(SP + 'v182-' + nm + '-flee.json', JSON.stringify(R.scr)); await shot('flee');
      await until(() => !window.__game.crab182.on, 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/краб[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('crab182')));
    }); await pg.close(); }
};
