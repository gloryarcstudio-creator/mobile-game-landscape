// v331: «Лошадки на палочках». Kids gallop round a lawn cell on hobby horses. Forced with lshNow(); kidSim(sec) moves only kids.
// Close-ups at several moments; the props follow the kids' frames.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life331-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '331'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(9000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.lsh331)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v331-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v331-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const lookY = (x, y, z, d, yaw, pitch) => { const k = (y - 1.2) / Math.tan(pitch); return lookAt(x - Math.sin(yaw) * k, z - Math.cos(yaw) * k, d, yaw, pitch); };
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 40 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.3); G.weather('clear', 999); });
      await until(() => window.__game.time > 2, 120000); await page.waitForTimeout(1500); await g(() => window.__game.bearLeave()); console.log(nm, 'before', JSON.stringify(await S()));
      await lookAt(14, 15, 14, .6, .55); await page.waitForTimeout(800);
      let n = 0, yaw = .6; for (let k = 0; k < 8 && !n; k++) { yaw = [.6, 2.2, 3.8, 5.4][k % 4]; await lookAt(14, 15, 14, yaw, .55); n = await g(() => window.__game.lshNow()); console.log(nm, 'sent', n, yaw); if (!n) await page.waitForTimeout(3000); }
      if (!n) { console.log(nm, 'no kids', JSON.stringify(await S())); return; }
      let R; for (let k = 0; k < 12; k++) { await g(() => window.__game.kidSim(4)); R = await S(); if (R.kids.filter(x => x.startsWith('play')).length >= 2) break; if (k === 3) await g(() => window.__game.lshNow()); }
      R = await S(); console.log(nm, 'start', JSON.stringify(R)); if (R.c < 0) return;
      const c = R.c, ci = c % 70, cj = Math.floor(c / 70), y0 = R.y || 1.2;
      for (const [nn, d, p, sim] of [['gallop1', 8, .5, 1], ['gallop2', 8, .5, .7], ['low', 6, .36, .5], ['top', 9, .85, .4], ['wide', 14, .55, 2]]) { await g(s => window.__game.kidSim(s), sim); await lookY(ci + .5, y0, cj + .5, d, yaw, p); await page.waitForTimeout(2500); await shot(nn); }
      await g(() => window.__game.kidSim(40)); console.log(nm, 'later', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*лошадк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('lsh331')));
    }); await pg.close(); }
};
