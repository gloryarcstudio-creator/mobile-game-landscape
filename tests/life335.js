// v335: «Красят холсты». A resident dips three white cloths into tubs of blue, red and yellow dye and hangs them on a rack to dry.
// Forced with kraNow(); kraHold(st,e) + kraStep(sec) stop the scene at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life335-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '335'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.kra335)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v335-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v335-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.35); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[16, 16], [26, 34], [30, 20], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const yw of [.6, 2.2, 3.8]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.kraNow()); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } else console.log(nm, 'try', cx, cz, yw, ok); } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      for (const [st, e, n, d] of (process.env.QUICK ? [['set', .5, 'set', 3.2], ['work', 2.45/27, 'dip', 3.2], ['dry', .3, 'dry', 3.2], ['pack', .5, 'pack', 3.2]] : [['set', .9, 'set', 3.2], ['work', 1.1/27, 'pick', 3.2], ['work', 2.45/27, 'dip', 3.2], ['work', 3.6/27, 'stir', 3.2], ['work', 5.3/27, 'lift', 3.2], ['work', 6.9/27, 'carry', 3.2], ['work', 12.6/27, 'stir2', 3.2], ['work', 23.4/27, 'lift3', 3.2], ['admire', .8, 'admire', 3.2], ['dry', .3, 'dry', 3.2], ['dry', .95, 'dried', 3.2], ['pack', .5, 'pack', 3.2]])) {
        const got = await g(([st, e]) => { const G = window.__game; G.kraHold(st, e); return G.kraStep(90); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY(R.at[0], R.at[1] + .3, R.at[2], d, yaw, .5); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.kraHold(null); return G.kraStep(3); }); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
      await page.waitForTimeout(1500); await shot('after');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*холст[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('kra335')));
    }); await pg.close(); }
};
