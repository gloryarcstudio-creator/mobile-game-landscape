// v257: the nightjar. On a summer evening a nightjar lands at a forest edge near the view, churrs flat on the ground, then flies a loop
// after a pale moth, claps its wings twice and glides. Forced with roeNow(); roeHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life262-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '262'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.roe262)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v262-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v262-' + nm + '-' + n + '.json', JSON.stringify(p || (R.scr && R.scrF ? [Math.round((R.scr[0] + R.scrF[0]) / 2), Math.round((R.scr[1] + R.scrF[1]) / 2)] : R.scr) || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.roeHold(st, e), [st, e]);
      const at = (st, e, extra) => until(new Function('const c=window.__game.roe262; return c.st===' + JSON.stringify(st) + '&&c.e>=' + (e - .01) + (extra ? '&&' + extra : '')), 60000);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.25); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.roeNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const T = R.spot; await lookY(T[0], T[1] + .25, T[2], 5, yaw, .45); await page.waitForTimeout(300);
      for (const [st, e, n] of [['in', .6, 'in'], ['look', .8, 'look'], ['rise', .6, 'rise'], ['run', .5, 'run'], ['nurse', .5, 'nurse'], ['graze', .25, 'hop'], ['graze', .85, 'graze'], ['out', .2, 'bark'], ['out', .5, 'flee']]) {
        await hold(st, e); await at(st, e); await page.waitForTimeout(400); await shot(n); }
      await hold(null, 0); await until(() => !window.__game.roe262.on, 40000); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/косул[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('roe262')));
      // a resident walks close: the bird flies off
      ok = await g(() => window.__game.roeNow()); console.log(nm, 'again', ok);
      if (ok === 1) { await until(() => window.__game.roe262.st !== 'in', 60000); console.log(nm, 'look', JSON.stringify(await S()));
        for (let q = 0; q < 40 && (await S()).st !== 'out'; q++) { await g(() => { const G = window.__game, R = G.roe262, f = G.folk[0]; if (f && R.doe) { f.x = R.doe[0] + .6; f.z = R.doe[1] + .4; } }); await page.waitForTimeout(500); }
        console.log(nm, 'scared', JSON.stringify(await S())); await until(() => !window.__game.roe262.on, 60000); console.log(nm, 'gone2', JSON.stringify(await S())); }
      // winter: no nightjar
      await g(() => window.__game.setSeason(3.3)); await page.waitForTimeout(2500); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
