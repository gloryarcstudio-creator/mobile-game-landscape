// v128: laundry on a line. Forced with laundryNow(); laundryDry() skips the drying wait; a second run starts rain while the
// laundry is out, so a resident hurries to take it down. DPR=2 close-ups cropped around the resident or the line.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life128-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.laundry128)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v128-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v128-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); return R; };
      const center = (yaw, pitch) => g(([yaw, pitch]) => { const G = window.__game, L = G.laundry128.line; if (!L) return null; let b = null;
        for (let a = 0; a < 8; a++) for (const d of [0, 1, 2, 3, 4]) { G.cam.tx = L[0] + Math.sin(a * .785) * d; G.cam.tz = L[1] + Math.cos(a * .785) * d; G.cam.dist = 9; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); const q = G.laundry128.scr; if (!q) continue; const e = Math.hypot(q[0] - innerWidth / 2, q[1] - innerHeight * .55); if (!b || e < b.e) b = { e, tx: G.cam.tx, tz: G.cam.tz }; }
        if (b) { G.cam.tx = b.tx; G.cam.tz = b.tz; G.applyCam(); } return b; }, [yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = await g(() => window.__game.laundryNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.laundry128.st === 'hang' && window.__game.laundry128.e > 3.2, 120000); R = await S(); console.log(nm, 'hang', JSON.stringify(R));
      const yaw0 = R.line ? R.line[2] + .5 : .6;
      await center(yaw0, .5); await page.waitForTimeout(150); await shot('hang');
      await until(() => window.__game.laundry128.st === 'dry', 60000); R = await S(); console.log(nm, 'dry', JSON.stringify(R));
      await center(yaw0, .45); await page.waitForTimeout(300); await shot('dry'); await center(yaw0 + 2.6, .45); await page.waitForTimeout(300); await shot('dry2');
      await g(() => window.__game.laundryDry());
      await until(() => window.__game.laundry128.st === 'take' && window.__game.laundry128.e > 2, 120000); R = await S(); console.log(nm, 'take', JSON.stringify(R));
      await center(yaw0, .5); await page.waitForTimeout(150); await shot('take');
      await until(() => window.__game.laundry128.st === 'off', 120000); R = await S(); console.log(nm, 'off', JSON.stringify(R));
      ok = await g(() => window.__game.laundryNow()); console.log(nm, 'again', ok);
      await until(() => window.__game.laundry128.st === 'dry', 120000); await g(() => window.__game.weather('rain', 999));
      await until(() => window.__game.laundry128.st === 'back' || window.__game.laundry128.st === 'take', 60000); R = await S(); console.log(nm, 'rain', JSON.stringify(R));
      await until(() => window.__game.laundry128.st === 'off', 120000); R = await S(); console.log(nm, 'off2', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/бельё[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('laundry128')));
      await g(() => window.__game.weather('clear', 999));
    }); await pg.close(); }
};
