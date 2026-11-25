// v190: washing the windows. On a fine spring day a resident with a bucket soaps a dusty house window, wipes it clean and it twinkles.
// Forced with windowNow() from a few camera spots in spring with the camera on the front (+z) side; DPR=2 close-ups of soap, wipe and shine.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life190-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '190'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.window190)));
      const shot = n => page.screenshot({ path: SP + 'v190-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const snap = async n => { const R = await S(); fs.writeFileSync(SP + 'v190-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); await shot(n); return R; };
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(.55); G.setEve(.05); G.weather('clear', 999); G.cam.dist = 11; G.cam.yaw = .15; G.cam.pitch = .45; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 16], [8, 16], [7, 15], [10, 16], [12, 18], [41, 16], [20, 14], [11, 15], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.windowNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const wx = R.win[0], wz = R.win[2];
      await until(() => window.__game.window190.st === 'dip', 70000); await lookAt(wx, wz + .4, 5, .15, .4); await page.waitForTimeout(150); R = await snap('dip'); console.log(nm, 'dip', JSON.stringify(R));
      await until(() => window.__game.window190.st === 'soap' && window.__game.window190.foam >= 6, 20000); await lookAt(wx, wz + .3, 2.6, .12, .25); await page.waitForTimeout(80); R = await snap('soap'); console.log(nm, 'soap', JSON.stringify(R));
      await until(() => window.__game.window190.st === 'wipe' && window.__game.window190.dirt <= 2, 20000); R = await snap('wipe'); console.log(nm, 'wipe', JSON.stringify(R));
      await until(() => window.__game.window190.st === 'shine' && window.__game.window190.glint >= 1, 20000); R = await snap('shine'); console.log(nm, 'shine', JSON.stringify(R));
      await until(() => window.__game.window190.st === 'off', 30000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      await until(() => window.__game.window190.glint >= 1, 20000); await lookAt(wx, wz + .4, 4, .15, .35); await page.waitForTimeout(60); R = await snap('after'); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/окн[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('window190')));
    }); await pg.close(); }
};
