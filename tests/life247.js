// v247: goldfinches on thistles in late summer. goldNow() grows a thistle clump near the view and brings the flock.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life247-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '247'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.goldfinch247)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v247-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v247-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.8); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(2500); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0; for (const [cx, cz] of [[16, 16], [21, 28], [28, 22], [12, 20]]) { await lookAt(cx, cz, 14, .6, .55); await page.waitForTimeout(300); ok = await g(() => window.__game.goldNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; await g(() => { window.__game.goldfinch247; }); }
      if (ok !== 1) return;
      let R = await S(); await page.waitForTimeout(1000); await shot('wide');
      await lookY(R.at[0], R.at[1], R.at[2], 3.6, .6, .45); await page.waitForTimeout(300); await shot('arrive');
      await until(() => window.__game.goldfinch247.birds.every(s => s === 'sit'), 30000); await page.waitForTimeout(2500); await shot('sit');
      await lookY(R.at[0], R.at[1], R.at[2], 3.6, .6 + 1.4, .4); await page.waitForTimeout(2500); await shot('side');
      await until(() => window.__game.goldfinch247.pecks >= 20, 90000); await lookY(R.at[0], R.at[1], R.at[2], 3.6, .6, .45); await page.waitForTimeout(1500); await shot('peck');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/щеглов[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('gold247')));
      await g(() => window.__game.setEve(.8)); await until(() => window.__game.goldfinch247.st === 'out', 20000); await page.waitForTimeout(800); await shot('leave');
      await until(() => window.__game.goldfinch247.st === 'off', 30000); console.log(nm, 'off', JSON.stringify(await S()));
      await g(() => { window.__game.setEve(.1); window.__game.setSeason(3.3); }); await until(() => window.__game.goldfinch247.th === -1, 60000); console.log(nm, 'winter', JSON.stringify(await S()));
    }); await pg.close(); }
};
