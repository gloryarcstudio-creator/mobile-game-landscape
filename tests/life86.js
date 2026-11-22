// v86: a wolf howling on a winter evening: walks up to a hilltop, stands side-on, howls 2-3 times, trots off. Not in summer or by day.
// DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life86-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.wolf86)));
      const shot = n => page.screenshot({ path: SP + 'v86-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); });
      await lookAt(15, 35, 30, .4, .6); await page.waitForTimeout(3000); await g(() => window.__game.wolfNow()); await page.waitForTimeout(4000); console.log(nm, 'day (none)', JSON.stringify(await S()));
      await g(() => window.__game.setEve(1)); await g(() => window.__game.wolfNow());
      await until(() => window.__game.wolf86.st !== 'off'); let R = await S(); console.log(nm, 'in', JSON.stringify(R));
      await until(() => window.__game.wolf86.st === 'howl' && window.__game.wolf86.hp > .85); R = await S(); console.log(nm, 'howl', JSON.stringify(R)); await shot('howl-far');
      await lookAt(R.at[0], R.at[1], 9, .4, .3); await page.waitForTimeout(300); await shot('howl');
      await until(() => window.__game.wolf86.st === 'off', 200000); console.log(nm, 'off', JSON.stringify(await S()), 'chron', await g(() => (window.__game.chron || []).toString().match(/волк[^,]*/g)));
      await g(() => { window.__game.setSeason(1.3); window.__game.wolfNow(); }); await page.waitForTimeout(5000); console.log(nm, 'summer (none)', JSON.stringify(await S()));
    }); await pg.close(); }
};
