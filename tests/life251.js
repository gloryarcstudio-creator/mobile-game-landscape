// v251: позёмка. Snow cover, windSet(2.4,.8), clear weather: drifts run along the snow near the view; close-up and wide shots; calm wind and rain stop them.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life251-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '251'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.pozem251)));
      const shot = async (n, c) => { const R = await S(); await page.screenshot({ path: SP + 'v251-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v251-' + nm + '-' + n + '.json', JSON.stringify(c ? [w / 2, h / 2] : (R.scr || [w / 2, h / 2]))); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.3); G.setEve(.1); G.weather('clear', 999); G.windSet(2.4, .2); });
      await lookAt(16, 16, 14, .6, .55); await page.waitForTimeout(4000); console.log(nm, 'calm', JSON.stringify(await S()));
      const best = await g(() => { let B = [0, 16, 16]; for (let z = 6; z <= 56; z += 3) for (let x = 6; x <= 64; x += 3) { const n = window.__game.pozLand(x, z); if (n > B[0]) B = [n, x, z]; } return B; }); console.log(nm, 'best', JSON.stringify(best));
      const bx = best[1], bz = best[2];
      await lookAt(bx, bz, 14, .6, .55); await g(() => window.__game.windSet(2.4, .8)); await until(() => window.__game.pozem251.k > .9, 60000); await page.waitForTimeout(3000);
      await shot('mid', 1); await lookAt(bx, bz, 9, .6, .5); await page.waitForTimeout(2500); await shot('close', 1); await page.waitForTimeout(700); await shot('close2', 1);
      await lookAt(bx, bz, 10, 2.4, .5); await page.waitForTimeout(2500); await shot('other', 1);
      await lookAt(bx, bz, 24, .6, .7); await page.waitForTimeout(3000); await shot('wide', 1);
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/позёмка[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('pozem251')));
      await lookAt(bx, bz, 14, .6, .55); await g(() => window.__game.windSet(2.4, .2)); await until(() => window.__game.pozem251.k === 0 && window.__game.pozem251.live === 0, 60000); console.log(nm, 'calm2', JSON.stringify(await S()));
      await g(() => window.__game.windSet(2.4, .8)); await page.waitForTimeout(4000); await g(() => window.__game.weather('rain', 999)); await until(() => window.__game.pozem251.k === 0, 60000); console.log(nm, 'snowfall', JSON.stringify(await S()));
    }); await pg.close(); }
};
