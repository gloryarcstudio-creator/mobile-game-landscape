// v222: a flying squirrel looks out of a hollow at dusk, runs up into the crown and glides from tree to tree.
// Forced with gliderNow(); gliderHold() freezes a phase for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life222-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '222'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.glider222)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v222-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v222-' + nm + '-' + n + '.json', JSON.stringify(p || R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      const hold = (st, e) => g(([st, e]) => window.__game.gliderHold(st, e), [st, e]);
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.45); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .5); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      let ok = 0, yaw = .6; for (const [cx, cz, cy] of [[16, 16, .6], [21, 28, .6], [28, 22, .6], [12, 20, .6], [10, 24, 2.2], [20, 14, .6], [30, 36, .6], [15, 35, .6]]) {
        await lookAt(cx, cz, 14, cy, .5); await page.waitForTimeout(300); ok = await g(() => window.__game.gliderNow()); console.log(nm, 'try', cx, cz, cy, ok); if (ok === 1) { yaw = cy; break; } }
      if (ok !== 1) return;
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await hold('peek', .7); await page.waitForTimeout(800); R = await S(); await lookY(R.at[0], R.at[1], R.at[2], 9, yaw, .42); await page.waitForTimeout(700); await shot('peek');
      await hold('glide', .5); await until(() => window.__game.glider222.st === 'glide' && window.__game.glider222.e >= .49, 120000); R = await S(); await lookY(R.at[0], R.at[1], R.at[2], 9, yaw, .45); await page.waitForTimeout(700); await shot('glide');
      await lookY(R.at[0], R.at[1], R.at[2], 9, yaw + 1.2, .45); await page.waitForTimeout(500); await shot('glide2');
      await hold('land', .6); await until(() => window.__game.glider222.st === 'land' && window.__game.glider222.e >= .59, 90000); R = await S(); await lookY(R.at[0], R.at[1], R.at[2], 9, yaw, .42); await page.waitForTimeout(700); await shot('land');
      await hold('glide', .3); await until(() => window.__game.glider222.st === 'glide' && window.__game.glider222.e >= .29 || window.__game.glider222.st === 'off', 30000); R = await S(); if (R.st === 'glide') { await lookY(R.at[0], R.at[1], R.at[2], 9, yaw, .45); await page.waitForTimeout(600); await shot('glide3'); }
      await hold(null, 0); await until(() => window.__game.glider222.st === 'off', 60000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/летяга[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('glider222')));
      await g(() => window.__game.setEve(.1)); await page.waitForTimeout(500); console.log(nm, 'day', JSON.stringify(await S()));
    }); await pg.close(); }
};
