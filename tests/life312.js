// v312: leaves on the water. In autumn leaves drop from trees by the water onto it and drift slowly, turning.
// Forced with lvwNow() (ten leaves at once and the effect kept on for 90 s whatever the season).
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life312-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '312'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.lvw312)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v312-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v312-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.5); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500);
      console.log(nm, 'before', JSON.stringify(await S()));
      const yaw = .6; let ok = 0;
      for (const [cx, cz] of [[13, 22], [20, 26], [16, 16], [26, 34], [15, 35], [14, 30], [30, 20], [34, 28], [20, 40], [12, 20], [24, 14], [36, 36]]) { await lookAt(cx, cz, 12, yaw, .55); await page.waitForTimeout(600); ok = await g(() => window.__game.lvwNow()); console.log(nm, 'try', cx, cz, ok); if (ok === 1) break; }
      if (ok !== 1) { console.log(nm, 'no tree by water'); return; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await g(() => window.__game.lvwStep(1.3)); R = await S(); await lookY(R.xy[0], .95, R.xy[1], 5, yaw, .45); await page.waitForTimeout(1500); await shot('fall');
      await g(() => window.__game.lvwStep(3)); R = await S(); await lookY(R.xy[0], .95, R.xy[1], 5, yaw, .45); await page.waitForTimeout(1500); await shot('float');
      await g(() => window.__game.lvwStep(12)); R = await S(); await lookY(R.xy[0], .95, R.xy[1], 5, yaw, .45); await page.waitForTimeout(1500); await shot('float2');
      await lookY(R.xy[0], .95, R.xy[1], 2.6, yaw, .5); await page.waitForTimeout(1500); await shot('close');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*листья[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('lvw312')));
    }); await pg.close(); }
};
