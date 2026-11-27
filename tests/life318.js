// v318: snow rollers. Snow cover, windSet(2.4,.8), clear weather: the wind rolls snow rollers downwind near the view, leaving grooves.
// First waits for rollers to start on their own, then srlNow() forces more; srlHold(true) freezes them for the close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life318-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '318'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.srl318)));
      const shot = async (n, c) => { const R = await S(); await page.screenshot({ path: SP + 'v318-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v318-' + nm + '-' + n + '.json', JSON.stringify(c ? [w / 2, h / 2] : (R.scr || [w / 2, h / 2]))); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.3); G.setEve(.1); G.weather('clear', 999); G.windSet(2.4, .2); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'calm', JSON.stringify(await S()));
      const best = await g(() => { let B = [0, 16, 16]; for (let z = 6; z <= 56; z += 3) for (let x = 6; x <= 64; x += 3) { const n = window.__game.pozLand(x, z); if (n > B[0]) B = [n, x, z]; } return B; }); console.log(nm, 'best', JSON.stringify(best));
      const bx = best[1], bz = best[2];
      await lookAt(bx, bz, 12, .6, .55); await g(() => window.__game.windSet(2.4, .8)); await until(() => window.__game.srl318.roll >= 1, 60000); console.log(nm, 'natural', JSON.stringify(await S()));
      await page.waitForTimeout(5000); await shot('mid', 1);
      await g(() => window.__game.srlNow()); await page.waitForTimeout(1500); await g(() => window.__game.srlStep(4));
      let R = await S(); await g(() => window.__game.srlHold(true)); R = await S();
      if (R.xy) { await lookAt(R.xy[0], R.xy[1], 9, .6, .5); await page.waitForTimeout(2500); await shot('close'); await lookAt(R.xy[0], R.xy[1], 9, 2.2, .5); await page.waitForTimeout(2500); await shot('close2'); }
      await g(() => window.__game.srlHold(false)); await g(() => window.__game.srlStep(5)); R = await S(); await g(() => window.__game.srlHold(true));
      if (R.xy) { await lookAt(R.xy[0], R.xy[1], 9, .6, .5); await page.waitForTimeout(2500); await shot('later'); }
      await g(() => window.__game.srlHold(false)); await lookAt(bx, bz, 20, .6, .65); await page.waitForTimeout(3000); await shot('wide', 1);
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[^,]*валики[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('srl318')));
      await g(() => window.__game.srlStep(70)); console.log(nm, 'after70', JSON.stringify(await S()));
    }); await pg.close(); }
};
