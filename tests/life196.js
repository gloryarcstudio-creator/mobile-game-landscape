// v196: the lapwing. A lapwing settles on a spring meadow near the view, runs and pecks, rises into a tumbling display flight
// and swoops round a resident's head crying «чьи вы?». Forced with lapwingNow() at (21,28) in spring; lapwingDisplay() and lapwingMob() force the flights.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life196-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '196'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.lapwing196)));
      const shot = n => page.screenshot({ path: SP + 'v196-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v196-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const follow = async (d, p, back) => { const R = await S(); await lookAt(R.at[0] - Math.sin(.6) * (back || 0), R.at[2] - Math.cos(.6) * (back || 0), d || 4, .6, p || .45); };
      const ground = () => ['stand', 'run', 'peck'].includes(window.__game.lapwing196.st);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.6); G.setEve(.1); G.weather('clear', 999); G.cam.tx = 21; G.cam.tz = 28; G.cam.dist = 10; G.cam.yaw = .6; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[21, 28], [16, 16], [12, 18], [24, 22], [10, 24]]) { if (ok === 1) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.lapwingNow(); }, [cx, cz]); console.log(nm, 'try', cx, cz, ok); }
      if (ok !== 1) return;
      R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await until(() => window.__game.lapwing196.st === 'stand', 40000); await follow(); await page.waitForTimeout(250); R = await snap('stand'); console.log(nm, 'stand', JSON.stringify(R));
      await until(() => window.__game.lapwing196.st === 'peck', 40000); await follow(); R = await snap('peck'); console.log(nm, 'peck', JSON.stringify(R));
      await until(ground, 40000); console.log(nm, 'display', await g(() => window.__game.lapwingDisplay()));
      await until(() => window.__game.lapwing196.st === 'circle' && Math.abs(window.__game.lapwing196.roll) > .9, 40000); await follow(5, .35, 2.4); R = await snap('disp'); console.log(nm, 'disp', JSON.stringify(R));
      await until(() => window.__game.lapwing196.st === 'fly' && window.__game.lapwing196.next === 'land', 60000); await until(ground, 30000);
      R = await S(); console.log(nm, 'landed', JSON.stringify(R));
      await page.waitForTimeout(800); console.log(nm, 'mob', await g(() => window.__game.lapwingMob()));
      await until(() => { const L = window.__game.lapwing196; return L.st === 'circle' && L.mode === 'mob' && L.mf && Math.hypot(L.at[0] - L.mf[0], L.at[2] - L.mf[1]) < 1.1; }, 240000);
      R = await S(); if (!R.mf) { console.log(nm, 'nomob', JSON.stringify(R)); return; }
      await follow(5, .35, 1.8); await page.waitForTimeout(300); R = await snap('mob'); console.log(nm, 'mob', JSON.stringify(R));
      await until(() => window.__game.lapwing196.st !== 'circle', 60000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/чибис[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('lapwing196')));
    }); await pg.close(); }
};
