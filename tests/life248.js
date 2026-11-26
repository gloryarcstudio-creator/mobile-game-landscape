// v248: «Резиночка». rezNow() sends three home kids to one cell; kidSim steps to fixed moments (press, raise, knee hop, miss, win, swap).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life248-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '248'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.rez248)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v248-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v248-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const seek = async (pred, sec) => { const ok = await g(([p, sec]) => { const G = window.__game, f = new Function('R', 'return ' + p); for (let k = 0; k < sec / .05; k++) { const R = G.rez248; if (f(R)) return true; if (!R.cells) return false; G.kidSim(.05); } return false; }, [pred, sec]); if (!ok) console.log(nm, 'seek failed', pred); await page.waitForTimeout(120); return ok; };
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(2500); console.log(nm, 'before', JSON.stringify(await S()));
      let tot = 0; for (const [cx, cz] of [[16, 16], [21, 28], [28, 22], [12, 20]]) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); const k = await g(() => window.__game.rezNow()); tot += k; console.log(nm, 'try', cx, cz, k); if (tot) break; }
      if (!tot) return;
      for (let k = 0; k < 25 && (await S()).kids.length < 3; k++) { await page.waitForTimeout(2500); tot += await g(() => window.__game.rezNow()); }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      const aim = async () => { await until(() => window.__game.rez248.kids.filter(k => k[0] === 'play').length >= 3, 150000); await until(() => window.__game.rez248.on, 30000); R = await S();
        const c = R.cell, ci = c % 70, cj = Math.floor(c / 70), y = R.gy; await lookY(ci + .5, (y || 1.2) + .1, cj + .5, 4.5, .6, .5); await page.waitForTimeout(300); };
      const again = async () => { console.log(nm, 'again', JSON.stringify(await S())); await until(() => window.__game.rez248.cells === 0, 60000); await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(500);
        for (let k = 0; k < 25 && (await S()).kids.length < 3; k++) { await g(() => window.__game.rezNow()); await page.waitForTimeout(2500); } await aim(); };
      await aim(); await shot('start');
      if (await seek("R.mode==='jump'&&R.lv===0&&(R.press[0]>.9||R.press[1]>.9)", 30)) await shot('press');
      if (await seek("R.mode==='raise'", 30)) await shot('raise');
      if (await seek("R.mode==='jump'&&R.lv===1&&((R.q-5.1)%.55)>.15&&((R.q-5.1)%.55)<.22", 40)) await shot('knee');
      console.log(nm, 'force', await g(() => window.__game.rezForce(1, 3)));
      if (await seek("R.mode==='miss'&&R.pull", 200)) await shot('miss');
      if (await seek("R.mode==='swap'&&R.q>0", 60)) { await g(() => window.__game.kidSim(.6)); await page.waitForTimeout(120); await shot('swap'); }
      for (let a = 0; a < 3; a++) { if (await seek("R.mode==='win'&&R.q>14.9", 200)) { await shot('win'); break; } await again(); }
      for (let a = 0; a < 3; a++) { if (await seek("R.mode==='jump'&&R.lv===2&&((R.q-10.2)%.55)>.15&&((R.q-10.2)%.55)<.22", 200)) { await shot('hip'); break; } await again(); }
      console.log(nm, 'after', JSON.stringify(await S()));
      await page.waitForTimeout(3000);
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/резиночку[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('rez248')));
      await g(() => window.__game.setSeason(3.3)); await until(() => window.__game.rez248.cells === 0, 120000); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
