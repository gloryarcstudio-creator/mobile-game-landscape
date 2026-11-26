// v201: crayfish by lantern. On a summer night a resident wades into the shallows at a low bank with a lantern, grabs crayfish and
// tosses them into a bucket on the bank, then carries the bucket home. Forced with crayfishNow(); DPR=2 close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life201-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '201'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.crayfish201)));
      const shot = n => page.screenshot({ path: SP + 'v201-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v201-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      let YAW = .6; const follow = async (d, p) => { const R = await S(); if (R.at) await lookAt(R.at[0], R.at[1], d || 3.5, YAW, p || .45); };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.4); G.setEve(.9); G.weather('clear', 999); G.cam.tx = 16; G.cam.tz = 19; G.cam.dist = 12; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 19], [20, 26], [12, 20], [16, 16], [8, 14], [24, 12], [14, 30]]) { if (ok === 1) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.crayfishNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); YAW = R.a + .6;
      await page.waitForTimeout(2500); await follow(4, .5); await page.waitForTimeout(300); R = await snap('go'); console.log(nm, 'go', JSON.stringify(R));
      await until(() => window.__game.crayfish201.st === 'wade', 120000); await page.waitForTimeout(2500); await follow(3.5, .45); R = await snap('wade'); console.log(nm, 'wade', JSON.stringify(R));
      await until(() => window.__game.crayfish201.st === 'peer', 60000); await page.waitForTimeout(1500); await follow(3, .45); R = await snap('peer'); console.log(nm, 'peer', JSON.stringify(R));
      await until(() => window.__game.crayfish201.st === 'lift', 90000); await page.waitForTimeout(1200); await follow(2.6, .35); R = await snap('lift'); console.log(nm, 'lift', JSON.stringify(R));
      await until(() => window.__game.crayfish201.fly, 30000); await page.waitForTimeout(300); R = await snap('toss'); console.log(nm, 'toss', JSON.stringify(R));
      await until(() => window.__game.crayfish201.st === 'pick' || window.__game.crayfish201.st === 'home', 400000); await follow(3.5, .45); R = await snap('pick'); console.log(nm, 'pick', JSON.stringify(R));
      await until(() => window.__game.crayfish201.st === 'home', 30000); await page.waitForTimeout(3000); await follow(4, .5); R = await snap('home'); console.log(nm, 'home', JSON.stringify(R));
      await until(() => window.__game.crayfish201.st === 'off', 200000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/раков[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('crayfish201')));
      await g(() => { const G = window.__game; G.setEve(.1); }); await page.waitForTimeout(500); console.log(nm, 'day', await g(() => window.__game.crayfish201.ok));
    }); await pg.close(); }
};
