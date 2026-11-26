// v270: mending a fishing net. A resident by a house near the view knots the hole in a net hung between two poles, then steps back
// and nods. Forced with netsNow(); netsHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life270-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '270'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.nets270)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v270-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v270-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.netsHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[28, 22, .6], [16, 16, .6], [21, 28, .6], [12, 20, .6], [16, 16, 3.8], [10, 24, 2.2], [20, 14, .6], [28, 22, 3.8], [28, 22, 2.2], [16, 16, 2.2], [21, 28, 3.8], [12, 20, 5.4], [20, 14, 3.8], [21, 28, 5.4], [28, 22, 5.4], [16, 16, 5.4]]) {
        await lookAt(cx, cz, 14, cy, .55); await page.waitForTimeout(1200); ok = await g(() => window.__game.netsNow()); console.log(nm, 'try', cx, cz, cy, ok, JSON.stringify((await S()).dbg)); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await hold('mend', .2); await until(() => window.__game.nets270.st === 'mend' && window.__game.nets270.e >= .19, 200000); R = await S(); await lookY(R.at[0], R.at[1] + .25, R.at[2], 9, yaw, .42); await page.waitForTimeout(2500); await shot('mend');
      await hold('mend', .65); await until(() => window.__game.nets270.st === 'mend' && window.__game.nets270.e >= .64, 120000); await page.waitForTimeout(2500); await shot('mend2');
      await hold('check', .6); await until(() => window.__game.nets270.st === 'check' && window.__game.nets270.e >= .59, 120000); await page.waitForTimeout(2500); await shot('check');
      await hold(null, 0); await until(() => window.__game.nets270.st === 'left', 60000); await page.waitForTimeout(3500); R = await S(); await shot('left'); await lookY(R.at[0], R.at[1] + .2, R.at[2], 9, yaw - .7, .45); await page.waitForTimeout(2500); await shot('left2');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*сеть[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('nets270')));
      await lookAt(R.at[0] + 30, R.at[2], 14, yaw, .55); await until(() => window.__game.nets270.st === 'off', 150000); console.log(nm, 'away', JSON.stringify(await S()));
    }); await pg.close(); }
};
