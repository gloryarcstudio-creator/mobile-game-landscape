// v294: crows mob a kite. A black kite circles over the view, five crows fly up and dive at it, it flees and the crows turn
// back. Forced with vrkNow(); vrkHold(st,e) + vrkStep(sec) freeze it for the shots.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life294-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '294'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.vrk294)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v294-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v294-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.2); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; const tries = [[26, 34], [15, 35], [20, 26], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36], [10, 12], [40, 22], [16, 16], [28, 44], [44, 30]];
      for (const yw of [.6, 2.2, 3.8]) { for (const [cx, cz] of tries) { await lookAt(cx, cz, 14, yw, .55); await page.waitForTimeout(800); ok = await g(() => window.__game.vrkNow()); if (ok !== 1) console.log(nm, 'fail', cx, cz, yw, JSON.stringify((await S()).dbg), JSON.stringify((await S()).br)); if (ok === 1) { yaw = yw; console.log(nm, 'try', cx, cz, yw, ok); break; } } if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no site', ok, JSON.stringify(await S())); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      for (const [st, e, n] of [['glide', .8, 'glide'], ['mob', .15, 'mob1'], ['mob', .5, 'mob2'], ['mob', .85, 'mob3'], ['flee', .25, 'flee1'], ['flee', .6, 'flee2'], ['back', .4, 'back']]) {
        const got = await g(([st, e]) => { const G = window.__game; G.vrkHold(st, e); return G.vrkStep(60); }, [st, e]); R = await S();
        if (got !== st) { console.log(nm, 'missed', st, got, JSON.stringify(R)); continue; }
        await lookY(R.K[0], R.K[1], R.K[2], 7, yaw, .62); await page.waitForTimeout(2500); await shot(n); }
      await g(() => { const G = window.__game; G.vrkHold(null); return G.vrkStep(60); }); console.log(nm, 'gone', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*коршуна[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('vrk294')));
          }); await pg.close(); }
};
