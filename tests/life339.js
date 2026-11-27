// v339: «Волк и рысь летом». The wolf howls on a far hill on a summer night and another answers; the lynx pounces into grass at summer dusk.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life339-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '339'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a);
      const shot = async (n, scr) => { await page.screenshot({ path: SP + 'v339-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v339-' + nm + '-' + n + '.json', JSON.stringify(scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).then(() => true).catch(() => { console.log(nm, 'timeout', cond.toString().slice(6, 120)); return false; });
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.5); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave());
      // the lynx at dusk
      let L = null; for (const [cx, cz] of [[20, 26], [24, 30], [30, 20], [14, 30], [34, 28], [20, 40], [16, 16], [36, 36]]) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(600); L = await g(() => window.__game.lynxNow()); console.log(nm, 'lynx try', cx, cz, L); if (L === 1) break; }
      if (L === 1) { const ok = await until(() => ['dig', 'crouch', 'pounce'].includes(window.__game.lynx151.st), 150000); const R = await g(() => window.__game.lynx151); console.log(nm, 'lynx', ok, JSON.stringify(R).slice(0, 300));
        const at = R.pos; if (at) { await g(() => window.__game.lynxHold && 0); await lookAt(at[0], at[1], 9, .6, .45); await page.waitForTimeout(500); const R2 = await g(() => window.__game.lynx151); await shot('lynx', R2.scr); console.log(nm, 'lynx2', R2.st, JSON.stringify(R2.pos)); } }
      // the wolf at night
      await g(() => { const G = window.__game; G.setEve(.8); G.wolfNow(); });
      let W = null; for (const [cx, cz] of [[24, 30], [20, 26], [30, 20], [34, 28], [20, 40], [36, 36]]) { await lookAt(cx, cz, 14, .6, .55); await g(() => window.__game.wolfNow()); await page.waitForTimeout(2500); W = await g(() => window.__game.wolf86); console.log(nm, 'wolf try', cx, cz, W.ok, W.st); if (W.st !== 'off') break; }
      const okW = await until(() => window.__game.wolf86.answers > 0, 150000); W = await g(() => window.__game.wolf86); console.log(nm, 'wolf', okW, JSON.stringify(W).slice(0, 300));
      await lookAt(W.at[0], W.at[1], 9, .6, .45); await page.waitForTimeout(1500); await shot('wolf', null);
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*(волк|рысь)[^,]*/gi)), 'obs', await g(() => ['wolf86', 'lynx151'].filter(k => window.__game.obs.seen.includes(k)).join(',')));
    }); await pg.close(); }
};
