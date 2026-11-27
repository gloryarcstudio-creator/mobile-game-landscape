// v324: neighbours on a bench. Three residents sit on a bench by a house, chat with picture bubbles, laugh, and all watch a passer-by.
// Forced with psdNow(); psdHold(st,e) + psdStep(sec) stop the scene at a given moment for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life324-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '324'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.psd324)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v324-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v324-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.35); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[16, 16], [26, 34], [30, 20], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]];
      for (const yw of [.6, 2.2, 3.8]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.psdNow()); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } else console.log(nm, 'try', cx, cz, yw, ok); } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const LA = R.laugh && R.laugh < 29 ? R.laugh / 40 : .3;
      for (const [st, e, n, d, w] of [['set', .9, 'set', 3.2], ['chat', .05, 'talk', 3.2], ['chat', .1875, 'talk2', 3.2], ['chat', LA, 'laugh', 3.2], ['chat', .775, null, 0], ['chat', .8, 'watch', 3.2, 1], ['chat', .875, 'gossip', 3.2], ['up', .5, 'up', 3.2]]) {
        if (w === undefined && n === null) { await g(() => { const G = window.__game; G.psdHold('chat', .775); G.psdStep(90); G.psdWatch(-2.4, 1.3, 2.4, 1.3, 3); }); continue; }
        const got = await g(([st, e]) => { const G = window.__game; G.psdHold(st, e); return G.psdStep(90); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY(R.at[0], R.at[1] + .25, R.at[2], d, yaw, .38); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.psdHold(null); return G.psdStep(3); }); R = await S(); console.log(nm, 'gone', JSON.stringify(R));
      await page.waitForTimeout(1500); await shot('after');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*лавочке[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('psd324')));
    }); await pg.close(); }
};
