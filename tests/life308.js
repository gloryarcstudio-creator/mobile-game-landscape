// v308: watermelon. A resident carries a watermelon to a lawn, knocks on it, cuts it open, eats a slice spitting seeds and leaves the rind.
// Forced with arbNow(); arbHold(st,e) + arbStep(sec) stop the scene at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life308-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '308'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.arb308)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v308-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v308-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.6); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[16, 16], [26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const yw of [.6, 2.2, 3.8]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.arbNow()); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } else console.log(nm, 'try', cx, cz, yw, ok); } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      for (const [st, e, n] of [['set', .12, 'carry'], ['knock', .3, 'knock'], ['cut', .6, 'cut'], ['open', .7, 'open'], ['slice', .9, 'slice'], ['lift', .6, 'lift'], ['eat', .2, 'eat'], ['eat', .6, 'eat2'], ['drop', .6, 'drop']]) {
        const got = await g(([st, e]) => { const G = window.__game; G.arbHold(st, e); return G.arbStep(60); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY(R.res[0], R.at[1] + .25, R.res[1], 5.5, yaw, .38); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.arbHold(null); return G.arbStep(1.5); }); R = await S(); await page.waitForTimeout(1500); await shot('home');
      await g(() => window.__game.arbStep(16)); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*арбуз[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('arb308')));
    }); await pg.close(); }
};
