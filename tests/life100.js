// v100: in late spring a resident kneels by a sheep and shears it; tufts fly onto a white pile; the shorn sheep is slim and trots off.
// Forced with shearNow(). DPR=2 close-ups while shearing and after.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life100-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '100'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.shear100)));
      const shot = n => page.screenshot({ path: SP + 'v100-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 100 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.8); G.setEve(0); G.weather('clear', 999); });
      await lookAt(14, 16, 24, .4, .86); await page.waitForTimeout(2500);
      console.log(nm, 'sheep', JSON.stringify(await S()));
      let ok = 0; for (let k = 0; k < 8 && !ok; k++) { ok = await g(() => window.__game.shearNow()); if (!ok) await page.waitForTimeout(1000); }
      let R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.sheep[0], R.sheep[1], 16, .4, .75); await page.waitForTimeout(300); await shot('walk');
      await until(() => window.__game.shear100.st === 'shear' && window.__game.shear100.e > 3, 90000); R = await S(); console.log(nm, 'shear', JSON.stringify(R));
      const yaw = R.sheep[2] + .9; await lookAt(R.sheep[0], R.sheep[1], 9, yaw, .5); await page.waitForTimeout(150); await shot('shear');
      await lookAt(R.sheep[0], R.sheep[1], 9, yaw + 2.2, .55); await page.waitForTimeout(150); await shot('shear-b');
      await until(() => window.__game.shear100.st === 'shear' && window.__game.shear100.e > 7.5, 30000); R = await S(); console.log(nm, 'shear2', JSON.stringify(R)); await lookAt(R.sheep[0], R.sheep[1], 9, yaw, .5); await shot('shear2');
      const at = R.sheep;
      await until(() => window.__game.shear100.st === 'off', 30000); await page.waitForTimeout(700); R = await S(); console.log(nm, 'after', JSON.stringify(R)); await shot('after');
      await page.waitForTimeout(6000); await shot('later'); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/остригли[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('shear100')));
    }); await pg.close(); }
};
