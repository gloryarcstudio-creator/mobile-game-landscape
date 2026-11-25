// v124: in spring a resident whitewashes the lower trunks of trees near the view, tree after tree. Forced with limeNow().
// DPR=2 close-ups cropped around the painter (scr = screen position from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life124-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.lime124)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v124-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v124-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const center = (yaw, pitch) => g(([yaw, pitch]) => { const G = window.__game, P = G.lime124.f; if (!P) return null; let b = null;
        for (let a = 0; a < 8; a++) for (const d of [0, 1, 2, 3, 4]) { G.cam.tx = P[0] + Math.sin(a * .785) * d; G.cam.tz = P[1] + Math.cos(a * .785) * d; G.cam.dist = 9; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); const q = G.lime124.scr; if (!q) continue; const e = Math.hypot(q[0] - innerWidth / 2, q[1] - innerHeight * .55); if (!b || e < b.e) b = { e, tx: G.cam.tx, tz: G.cam.tz }; }
        if (b) { G.cam.tx = b.tx; G.cam.tz = b.tz; G.applyCam(); } return b; }, [yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.5); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      await page.waitForTimeout(1500); const ok = await g(() => window.__game.limeNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.lime124.st === 'paint' && window.__game.lime124.e > 3); R = await S(); console.log(nm, 'paint', JSON.stringify(R));
      await center(.6, .45); await page.waitForTimeout(150); await shot('paint');
      await center(2.4, .45); await page.waitForTimeout(150); await shot('paint2');
      await until(() => window.__game.lime124.trees >= 1 && window.__game.lime124.st === 'paint' && window.__game.lime124.e > 5 || window.__game.lime124.st === 'off', 120000); R = await S(); console.log(nm, 'second', JSON.stringify(R)); if (R.f) { await center(1.2, .45); await page.waitForTimeout(150); await shot('paint3'); }
      await until(() => window.__game.lime124.st === 'off', 200000); R = await S(); console.log(nm, 'off', JSON.stringify(R));
      if (R.tree) { await lookAt(R.tree[0], R.tree[1], 9, .9, .9); await page.waitForTimeout(300); await page.screenshot({ path: SP + 'v124-' + nm + '-bands.png' }); }
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/побелили[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('lime124')));
    }); await pg.close(); }
};
