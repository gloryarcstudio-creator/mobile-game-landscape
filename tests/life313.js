// v313: a bully gander. A resident looks at the farm geese; the gander hisses, charges, the resident runs, the gander honks in triumph.
// Forced with zbkNow(); zbkHold(st,e) + zbkStep(sec) stop the scene at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  // the save's only farm sits on a narrow strip between houses and water, so a second farm on open land in the south is put first
  const SV = JSON.parse(fs.readFileSync(__dirname + '/latesave70.json', 'utf8')); SV.b.unshift({ t: 'farm', i: 18, j: 29, done: true, prog: 1, lvl: 1, ruin: false, workers: 0 }); const save = JSON.stringify(SV);
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life313-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '313'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.zbk313)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v313-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v313-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.35); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = await g(() => window.__game.zbkNow()); console.log(nm, 'first', ok); await page.waitForTimeout(2500);
      const GE = await g(() => window.__game.geese108); console.log(nm, 'geese', JSON.stringify(GE)); if (!GE.farm) { console.log(nm, 'no farm'); return; }
      let yaw = .6; ok = 0;
      for (const yw of [.6, 2.2, 3.8, 5.4]) { await lookAt(GE.farm[0] + 1, GE.farm[1] + 1, 12, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.zbkNow()); console.log(nm, 'try', yw, ok); if (ok === 1) { yaw = yw; break; } }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const cx = (R.G[0] + R.QE[0]) / 2, cz = (R.G[2] + R.QE[1]) / 2;
      for (const [st, e, n] of [['set', .9, 'set'], ['look', .3, 'look'], ['look', .95, 'alert'], ['hiss', .5, 'hiss'], ['charge', .3, 'charge'], ['charge', .75, 'charge2'], ['win', .3, 'win'], ['win', .7, 'shake'], ['back', .5, 'back']]) {
        const got = await g(([st, e]) => { const G = window.__game; G.zbkHold(st, e); return G.zbkStep(60); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY(cx, R.G[1] + .15, cz, 5.5, yaw, .4); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.zbkHold(null); return G.zbkStep(3); }); R = await S(); console.log(nm, 'end', JSON.stringify(R)); await page.waitForTimeout(1500);
      await page.screenshot({ path: SP + 'v313-' + nm + '-home.png' }); fs.writeFileSync(SP + 'v313-' + nm + '-home.json', JSON.stringify([w / 2, h / 2]));
      console.log(nm, 'geese after', JSON.stringify(await g(() => window.__game.geese108)));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*Гусак[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('zbk313')));
    }); await pg.close(); }
};
