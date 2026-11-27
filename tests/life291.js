// v291: a dog and a stick. A resident walks out to a meadow, a ginger dog runs up, and the resident throws it a stick three times;
// the dog brings it back each time. Forced with sbkNow(); sbkHold(st,e) + sbkStep(sec) (which also moves residents) freeze it.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life291-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '291'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sbk291)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v291-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v291-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.2); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36], [10, 12], [40, 22], [16, 16], [28, 44], [44, 30]];
      for (const yw of [.6, 2.2, 3.8]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.sbkNow()); if (ok !== 1) console.log(nm, 'fail', cx, cz, yw, JSON.stringify((await S()).dbg), JSON.stringify((await S()).br)); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      for (const [st, e, n] of [['come', .7, 'come'], ['beg', .6, 'beg'], ['wind0', .8, 'wind0'], ['fly0', .45, 'fly0'], ['grab1', .7, 'grab1'], ['ret1', .5, 'ret1'], ['give2', .5, 'give2'], ['pat', .5, 'pat']]) {
        const got = await g(([st, e]) => { const G = window.__game; G.sbkHold(st, e); return G.sbkStep(150); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY(R.E[0] + R.q[0] * 1.2, R.gy + .2, R.E[1] + R.q[1] * 1.2, 6, yaw, .6); await page.waitForTimeout(2500); await shot(n); }
      await g(() => window.__game.sbkHold(null));
      for (let q = 0; q < 12; q++) { const o = await g(() => { const G = window.__game; const a = G.sbkStep(1); const r = G.sbk291; return [a, r.st, r.n, r.T, r.cnt.join(','), r.why]; }); console.log(nm, 'p', q, JSON.stringify(o)); if (o[1] === 'off') break; }
      await page.waitForTimeout(1500); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*собаке палку[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sbk291')));
          }); await pg.close(); }
};
