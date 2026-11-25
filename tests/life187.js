// v187: bathing the horse. A lad rides a horse bareback into the water at a low bank near the view, splashes it; the horse paws, drinks, shakes, turns and walks out.
// Forced with horsebathNow() at a few camera spots in summer; DPR=2 close-ups of the wade, the bath acts and the walk out.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life187-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '187'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.horsebath187)));
      const shot = n => page.screenshot({ path: SP + 'v187-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms, arg) => page.waitForFunction(cond, arg === undefined ? null : arg, { timeout: ms || 60000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 110)));
      const snap = async (n) => { const R = await S(); fs.writeFileSync(SP + 'v187-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); await shot(n); return R; };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[16, 19], [16, 16], [12, 20], [20, 14], [21, 28], [28, 22], [15, 35], [22, 12], [10, 24]]) { if (ok) break;
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.horsebathNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      const side = await g(() => window.__game.cam.yaw); await lookAt(R.bank[0], R.bank[1], 5, side, .4);
      await until(() => window.__game.horsebath187.st === 'wade', 60000); await until(() => window.__game.horsebath187.u > 1.6, 30000); R = await snap('wade'); console.log(nm, 'wade', JSON.stringify(R));
      await until(() => window.__game.horsebath187.st === 'bathe', 60000); await lookAt(R.bank[0] + Math.sin(R.a) * .8, R.bank[1] + Math.cos(R.a) * .8, 4, side, .35);
      const seen = {}; for (let k = 0; k < 40 && Object.keys(seen).length < 4; k++) { await until(() => { const X = window.__game.horsebath187; return X.act && X.act !== 'turn' || X.st !== 'bathe'; }, 30000); R = await S(); if (R.st !== 'bathe') break;
        if (!seen[R.act]) { seen[R.act] = 1; await page.waitForTimeout(R.act === 'paw' ? 450 : R.act === 'drink' ? 900 : 300); R = await snap('act-' + R.act); console.log(nm, 'act', R.act, JSON.stringify(R)); }
        await until((a) => window.__game.horsebath187.act !== a, 30000, R.act); }
      await until(() => window.__game.horsebath187.st === 'out', 60000); await page.waitForTimeout(1200); R = await snap('out'); console.log(nm, 'out', JSON.stringify(R));
      await until(() => window.__game.horsebath187.st === 'off', 90000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/купали коня[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('horsebath187')));
    }); await pg.close(); }
};
