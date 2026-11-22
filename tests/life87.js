// v87: crows on the farm fields: fly in, peck and hop, leave (or are startled by a walking resident); with a scarecrow they only circle.
// Winter and evening: none. DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life87-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.crow87)));
      const shot = n => page.screenshot({ path: SP + 'v87-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await lookAt(20, 14, 26, .4, .6); await page.waitForTimeout(3000); await g(() => window.__game.crowNow());
      await until(() => window.__game.crow87.st === 'in'); let R = await S(); console.log(nm, 'in', JSON.stringify(R));
      await lookAt(R.f[0], R.f[1], 9, .4, .5); await until(() => window.__game.crow87.st !== 'in'); R = await S(); console.log(nm, 'landed', JSON.stringify(R)); await page.waitForTimeout(800); await shot('ground');
      await until(() => window.__game.crow87.st === 'off', 200000); console.log(nm, 'off', JSON.stringify(await S()));
      // with a scarecrow: they only circle
      await g(() => window.__game.crowNow(true)); await until(() => window.__game.crow87.st === 'circle'); R = await S(); console.log(nm, 'circle', JSON.stringify(R)); await shot('circle');
      await until(() => window.__game.crow87.st === 'off', 200000); console.log(nm, 'off2', JSON.stringify(await S()), 'chron', await g(() => (window.__game.chron || []).toString().match(/[Вв]орон[^,]*/g)));
      await g(() => { window.__game.setSeason(3.5); window.__game.crowNow(); }); await page.waitForTimeout(5000); console.log(nm, 'winter (none)', JSON.stringify(await S()));
    }); await pg.close(); }
};
