// v126: in late autumn a flock of fieldfares lands on rowans / fruit trees / trees near the view, pecks, swaps seats, drops to the
// ground; a resident walking up flushes the flock. Forced with fieldfareNow(); DPR=2 close-ups cropped around a sitting bird.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life126-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.fieldfare126)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v126-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v126-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); return R; };
      const center = (yaw, pitch) => g(([yaw, pitch]) => { const G = window.__game, P = G.fieldfare126.pos; if (!P) return null; let b = null;
        for (let a = 0; a < 8; a++) for (const d of [0, 1, 2, 3, 4]) { G.cam.tx = P[0] + Math.sin(a * .785) * d; G.cam.tz = P[1] + Math.cos(a * .785) * d; G.cam.dist = 9; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); const q = G.fieldfare126.scr; if (!q) continue; const e = Math.hypot(q[0] - innerWidth / 2, q[1] - innerHeight * .55); if (!b || e < b.e) b = { e, tx: G.cam.tx, tz: G.cam.tz }; }
        if (b) { G.cam.tx = b.tx; G.cam.tz = b.tz; G.applyCam(); } return b; }, [yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(2.7); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R), 'rowans', JSON.stringify(await g(() => window.__game.rowans.n)));
      const ok = await g(() => window.__game.fieldfareNow()); R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.fieldfare126.sit >= 4, 90000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'sit', JSON.stringify(R));
      await center(.6, .6); await page.waitForTimeout(150); R = await shot('sit'); console.log(nm, 'sitshot', JSON.stringify(R.scr));
      await center(2.4, .6); await page.waitForTimeout(150); R = await shot('sit2');
      await until(() => window.__game.fieldfare126.swaps + window.__game.fieldfare126.ground >= 3, 90000); R = await S(); console.log(nm, 'moves', JSON.stringify(R));
      await until(() => window.__game.fieldfare126.peck >= 1, 60000); R = await S(); console.log(nm, 'peck', JSON.stringify(R));
      const fx = await g(() => { const G = window.__game, P = G.fieldfare126.pos, f = G.folk.find(f => f.state === 'idle' || f.state === 'walk'); if (!f || !P) return null; f.x = P[0] + .3; f.z = P[1] + .3; return [f.x, f.z]; });
      await page.waitForTimeout(300); R = await S(); console.log(nm, 'scare', JSON.stringify(fx), JSON.stringify(R));
      await until(() => window.__game.fieldfare126.st === 'off', 90000); R = await S(); console.log(nm, 'off', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/рябинники[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('fieldfare126')));
    }); await pg.close(); }
};
