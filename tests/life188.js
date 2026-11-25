// v188: seine fishing. Two residents wade in at a straight low bank near the view, sweep a seine net, haul it out with flopping fish.
// Forced with seineNow() at a few camera spots in summer; DPR=2 close-ups of the wade, the sweep with jumping fish, the haul and the catch.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life188-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '188'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.seine188)));
      const shot = n => page.screenshot({ path: SP + 'v188-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const snap = async (n) => { const R = await S(); fs.writeFileSync(SP + 'v188-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); await shot(n); return R; };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 19], [21, 28], [16, 16], [12, 20], [20, 14], [28, 22], [15, 35], [22, 12], [10, 24], [30, 30]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.seineNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const yaw = await g(() => window.__game.cam.yaw), cx = R.bank[0] + Math.sin(R.a) * .6, cz = R.bank[1] + Math.cos(R.a) * .6;
      await until(() => window.__game.seine188.st === 'wade', 70000); await lookAt(cx, cz, 5, yaw, .45);
      await until(() => window.__game.seine188.u > 2.4, 30000); R = await snap('wade'); console.log(nm, 'wade', JSON.stringify(R));
      await until(() => window.__game.seine188.st === 'sweep' && window.__game.seine188.u > 2.5, 40000); R = await snap('sweep'); console.log(nm, 'sweep', JSON.stringify(R));
      await until(() => window.__game.seine188.st === 'haul' && window.__game.seine188.u > 2.4, 40000); R = await snap('haul'); console.log(nm, 'haul', JSON.stringify(R));
      await until(() => window.__game.seine188.st === 'pick' && window.__game.seine188.u > 1.2, 40000); await lookAt(R.bank[0], R.bank[1], 4, yaw, .7); await page.waitForTimeout(200); R = await snap('pick'); console.log(nm, 'pick', JSON.stringify(R));
      await until(() => window.__game.seine188.st === 'off', 40000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/неводом[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('seine188')));
    }); await pg.close(); }
};
