// v336: «Лиса мышкует летом». The fox hunts on summer meadows: listens, leaps, dives into the grass (grass bits) and may catch a mouse.
// Forced with foxNow(); foxHold(true, catch) freezes it and foxStep(sec, until) advances it for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life336-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '336'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.fox336)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v336-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v336-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      let R = null; const tries = [[24, 30], [20, 26], [30, 20], [14, 30], [34, 28], [20, 40], [36, 36], [16, 16]];
      for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, .6, .55); await g(() => window.__game.foxNow()); await page.waitForTimeout(1200); R = await S(); console.log(nm, 'try', cx, cz, R.on, R.st); if (R.on) break; }
      if (!R || !R.on) { console.log(nm, 'no fox'); return; }
      await g(() => window.__game.foxHold(true, 1)); await g(() => window.__game.foxStep(1.5)); R = await S();
      let yaw = R.rot + Math.PI / 2, best = 1e9; for (const y of [R.rot + Math.PI / 2, R.rot - Math.PI / 2, R.rot + 1.1, R.rot - 1.1]) { const c = (await g(([x, z, y]) => window.__game.hrlClear(x, z, y), [R.x, R.z, y]) ? 0 : 10) + Math.abs(Math.abs(Math.sin(y - R.rot)) - 1); if (c < best) { best = c; yaw = y; } }
      console.log(nm, 'yaw', yaw.toFixed(2), best);
      const at = async (n, st, extra) => { const got = st ? await g(([st]) => window.__game.foxStep(30, st), [st]) : st; if (extra) await g(([e]) => window.__game.foxStep(e), [extra]); R = await S(); if (got !== st) console.log(nm, 'missed', st, got); await lookAt(R.x, R.z, 9, yaw, .42); await page.waitForTimeout(2000); await shot(n); };
      await lookAt(R.x, R.z, 9, yaw, .42); await page.waitForTimeout(2000); await shot('trot');
      await at('listen', 'listen', .6); await at('leap', 'pounce', .3); await at('dive', null, .28); await at('dig', 'dig', .15); await at('prey', 'prey', .7);
      await g(() => window.__game.foxStep(2.5)); R = await S(); await lookAt(R.x, R.z, 9, yaw, .42); await page.waitForTimeout(2000); await shot('away');
      await g(() => window.__game.foxHold(false)); await page.waitForTimeout(3000); console.log(nm, 'end', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*[Лл]иса[^,]*/g)));
    }); await pg.close(); }
};
