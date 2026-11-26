// v274: gathering shells. A resident strolls along a low bank with a basket, bends for three shells, holds the big spiral one to the
// ear, nods and walks on. Forced with shellNow(); shellHold(st,e,stop) + shellStep(sec) stop the scene at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life274-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '274'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.shell274)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v274-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v274-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[16, 16], [26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const yw of [.6, 2.2, 3.8]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.shellNow()); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } else console.log(nm, 'try', cx, cz, yw, ok); } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      let first = true;
      for (const [st, e, k, n] of [['walk', .6, 1, 'walk'], ['bend', .36, 1, 'bend'], ['bend', .7, 2, 'big'], ['listen', .45, null, 'listen'], ['walk', .4, 3, 'after']]) {
        const got = await g(([st, e, k]) => { const G = window.__game; G.shellHold(st, e, k); return G.shellStep(45); }, [st, e, k]); R = await S();
        if (got !== st || (k != null && R.stop !== k)) { console.log(nm, 'missed', st, k, got, JSON.stringify(R)); continue; }
        if (first) { first = false; } await lookY(R.res[0], R.at[1] + .2, R.res[1], 6, yaw, .42); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.shellHold(null); return G.shellStep(3); }); R = await S(); await page.waitForTimeout(1500); await shot('home');
      await g(() => window.__game.shellStep(16)); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*ракушк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('shell274')));
    }); await pg.close(); }
};
