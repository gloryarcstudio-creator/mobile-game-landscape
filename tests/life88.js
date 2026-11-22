// v88: a winter blizzard: heavy winter snowfall + forced blizzard: flakes stream along the wind, streaks, white-out; summer rain never.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life88-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.blizzard88));
      const shot = n => page.screenshot({ path: SP + 'v88-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 500 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); });
      await lookAt(20, 14, 26, .4, .6); await page.waitForTimeout(3000); await shot('before');
      await g(() => { window.__game.blizzardNow(); window.__game.weather('rain', 999); }); await until(() => window.__game.blizzard88.k > .85); console.log(nm, 'blizzard', await S()); await shot('blizzard');
      await lookAt(20, 14, 12, .4, .35); await page.waitForTimeout(1500); await shot('blizzard-close');
      await g(() => window.__game.weather('clear', 999)); await until(() => window.__game.blizzard88.k === 0); console.log(nm, 'calm', await S());
      await g(() => { const G = window.__game; G.setSeason(1.3); }); await page.waitForTimeout(1500); await g(() => { window.__game.weather('rain', 999); }); await until(() => window.__game.blizzard88.wk > .6); await page.waitForTimeout(4000); console.log(nm, 'summer rain', await S());
    }); await pg.close(); }
};
