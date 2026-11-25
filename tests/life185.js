// v185: feeding the hens. A resident with a bowl walks to the farm near the view, calls «цып-цып», throws grain; the hens run over and peck.
// Forced with henfeedNow() in summer, retried every 3 s (hens on a ledge no resident can reach are skipped); DPR=2 close-ups of the throw, the pecking hens and a side view.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life185-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '185'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.henfeed185)));
      const shot = n => page.screenshot({ path: SP + 'v185-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 60000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } });
      await g(() => { const G = window.__game; G.setSeason(1.2); G.setEve(0); G.weather('clear', 999); G.cam.dist = 14; G.cam.yaw = .6; G.cam.pitch = .55; G.applyCam(); });
      await page.waitForTimeout(3000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (const [cx, cz] of [[11, 19], [11, 19], [11, 19], [11, 19], [11, 19], [11, 19], [11, 19], [11, 19], [16, 16], [12, 20], [20, 14], [28, 22], [21, 28], [15, 35], [40, 30], [22, 12], [10, 24], [30, 12]]) { if (ok) break; await page.waitForTimeout(3000);
        ok = await g(([cx, cz]) => { const G = window.__game; G.cam.tx = cx; G.cam.tz = cz; G.applyCam(); return G.henfeedNow(); }, [cx, cz]) === 1; R = await S(); console.log(nm, 'try', cx, cz, ok, R.why, R.hens); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.henfeed185.st !== 'go', 60000); R = await S(); console.log(nm, 'arrived', JSON.stringify(R));
      await lookAt(R.stand[0] + Math.sin(R.a) * .5, R.stand[1] + Math.cos(R.a) * .5, 5, R.a + .5, .55);
      await until(() => window.__game.henfeed185.thrown >= 2, 20000); await page.waitForTimeout(250); R = await S(); console.log(nm, 'throw', JSON.stringify(R)); fs.writeFileSync(SP + 'v185-' + nm + '-throw.json', JSON.stringify([w / 2, h / 2])); await shot('throw');
      await until(() => window.__game.henfeed185.eaten >= 6, 20000); R = await S(); console.log(nm, 'peck', JSON.stringify(R)); await lookAt(R.stand[0] + Math.sin(R.a) * .6, R.stand[1] + Math.cos(R.a) * .6, 4, R.a - .4, .6); await page.waitForTimeout(150); R = await S(); console.log(nm, 'hp', JSON.stringify(R.hp)); fs.writeFileSync(SP + 'v185-' + nm + '-peck.json', JSON.stringify([w / 2, h / 2])); await shot('peck');
      await lookAt(R.stand[0] + Math.sin(R.a) * .5, R.stand[1] + Math.cos(R.a) * .5, 5, R.a, 1.05); await page.waitForTimeout(400); R = await S(); fs.writeFileSync(SP + 'v185-' + nm + '-side.json', JSON.stringify([w / 2, h / 2])); await shot('side');
      await until(() => window.__game.henfeed185.st === 'off', 40000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      await page.waitForTimeout(4000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/кур зерном[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('henfeed185')));
    }); await pg.close(); }
};
