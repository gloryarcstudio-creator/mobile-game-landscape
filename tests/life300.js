// v300: the crow and the fox. A crow with cheese lands on a boulder, a fox sits below and praises it, the crow caws, the cheese
// falls, the fox catches it and runs off, the crow flaps and flies away. Forced with kryNow(); kryHold(st,e) + kryStep(sec).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life300-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '300'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.kry300)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v300-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v300-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36], [10, 12], [40, 22], [16, 16], [28, 44], [44, 30]];
      for (const yw of [.6, 2.2, 3.8]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.kryNow()); if (ok !== 1) console.log(nm, 'fail', cx, cz, yw, JSON.stringify((await S()).dbg), JSON.stringify((await S()).br)); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      for (const [st, e, n] of [['land', .6, 'land'], ['perch', .4, 'perch'], ['come', .6, 'come'], ['sit', .95, 'sit'], ['praise', .3, 'praise'], ['praise', .68, 'stretch'], ['caw', .9, 'caw'], ['drop', .35, 'drop'], ['drop', .9, 'catch'], ['run', .3, 'run'], ['run', .6, 'run2'], ['after', .5, 'after'], ['away', .35, 'away']]) {
        const got = await g(([st, e]) => { const G = window.__game; G.kryHold(st, e); return G.kryStep(60); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY((R.P[0] + R.F[0]) / 2 + R.W[0], R.gy + .2, (R.P[1] + R.F[1]) / 2 + R.W[1], 5.5, yaw, .5); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.kryHold(null); return G.kryStep(60); }); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*сыр[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('kry300')));
          }); await pg.close(); }
};
