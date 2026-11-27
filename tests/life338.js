// v338: «Гонки на лодках». Two rowing boats race side by side on open water; the winner raises both oars.
// Forced with rgtNow(); rgtHold(u) + rgtStep(sec) stop the race at a given time for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life338-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '338'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.rgt338)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v338-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v338-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.15); G.weather('clear', 999); G.windSet(0, .2); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[24, 22], [20, 18], [30, 26], [16, 22], [28, 16], [36, 20], [12, 14], [40, 30]];
      for (const yw of [.6, 2.2, 3.8]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.rgtNow()); console.log(nm, 'try', cx, cz, yw, ok); if (ok === 1) { yaw = yw; break; } } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no spot'); return; }
      await g(() => window.__game.rgtHold(0)); let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const view = async () => { R = await S(); const b = R.B, s = (b[0][0] + b[1][0]) / 2, x = R.at[0] + Math.sin(R.ry) * s, z = R.at[1] + Math.cos(R.ry) * s; await lookAt(x, z, 9, yaw, .5); await page.waitForTimeout(2200); };
      for (const [u, n] of (process.env.QUICK ? [[1.2, 'line']] : [[1.2, 'line'], [2.3, 'catch'], [2.75, 'drive'], [5.2, 'race']])) { await g(([u]) => { window.__game.rgtHold(u); return window.__game.rgtStep(60); }, [u]); await view(); await shot(n); }
      for (let k = 0; k < 120; k++) { R = await S(); if (R.win >= 0) break; await g(([u]) => { window.__game.rgtHold(u); return window.__game.rgtStep(5); }, [R.u + .5]); }
      await g(([u]) => { window.__game.rgtHold(u); return window.__game.rgtStep(5); }, [R.u + .6]); await view(); await shot('finish');
      await g(([u]) => { window.__game.rgtHold(u); return window.__game.rgtStep(5); }, [R.u + 1.6]); await view(); await shot('after');
      await g(() => { window.__game.rgtHold(null); return window.__game.rgtStep(30); }); console.log(nm, 'end', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*гонки[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('rgt338')));
    }); await pg.close(); }
};
