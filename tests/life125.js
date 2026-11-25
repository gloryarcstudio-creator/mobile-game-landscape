// v125: two kids play leapfrog on a lawn: one bends over, the other leaps over and bends in front; after two leaps they turn round.
// Forced with leapNow(); DPR=2 close-ups cropped around the first kid (scr from the getter).
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life125-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '117'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.leap125)));
      const shot = async n => { const R = await S(); await page.screenshot({ path: SP + 'v125-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v125-' + nm + '-' + n + '.json', JSON.stringify(R.scr)); return R; };
      const center = (yaw, pitch) => g(([yaw, pitch]) => { const G = window.__game, P = G.leap125.pos[0]; if (!P) return null; let b = null;
        for (let a = 0; a < 8; a++) for (const d of [0, 1, 2, 3]) { G.cam.tx = P[0] + Math.sin(a * .785) * d; G.cam.tz = P[1] + Math.cos(a * .785) * d; G.cam.dist = 9; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); const q = G.leap125.scr; if (!q) continue; const e = Math.hypot(q[0] - innerWidth / 2, q[1] - innerHeight * .55); if (!b || e < b.e) b = { e, tx: G.cam.tx, tz: G.cam.tz }; }
        if (b) { G.cam.tx = b.tx; G.cam.tz = b.tz; G.applyCam(); } return b; }, [yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (let k = 0; k < 20 && !ok; k++) { ok = await g(() => window.__game.leapNow()); if (!ok) await page.waitForTimeout(500); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.leap125.go, 90000); R = await S(); console.log(nm, 'pair', JSON.stringify(R));
      await center(.6, .85); await page.waitForTimeout(100);
      await until(() => { const L = window.__game.leap125; return L.st === 'leap' && L.e > .7 && L.e < .85; }, 20000); R = await shot('fly'); console.log(nm, 'fly', JSON.stringify(R));
      await until(() => { const L = window.__game.leap125; return L.st === 'leap' && L.e > .2 && L.e < .45; }, 20000); R = await shot('ready'); console.log(nm, 'ready', JSON.stringify(R));
      await until(() => window.__game.leap125.st === 'turn' && window.__game.leap125.e > .6, 20000); R = await shot('turn'); console.log(nm, 'turn', JSON.stringify(R));
      await center(2.2, .8); await until(() => { const L = window.__game.leap125; return L.st === 'leap' && L.e > .72 && L.e < .82; }, 20000); R = await shot('fly2'); console.log(nm, 'fly2', JSON.stringify(R));
      await until(() => window.__game.leap125.leaps >= 6, 60000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      await until(() => window.__game.leap125.kids === 0, 200000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/чехарду[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('leap125')));
    }); await pg.close(); }
};
