// v85: swans on a pond (meadow): fly in, swim with three cygnets (spring), heart and feeding, fly off in late autumn, come back in spring.
// DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life85-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.swan85)));
      const shot = n => page.screenshot({ path: SP + 'v85-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(.8); G.setEve(0); G.weather('clear', 999); });
      await lookAt(20, 14, 26, .4, .6); await page.waitForTimeout(3000); await g(() => window.__game.swanNow());
      await until(() => window.__game.swan85.st === 'arrive'); let R = await S(); console.log(nm, 'arrive', JSON.stringify(R));
      await lookAt(R.c[0], R.c[1], 12, .4, .45); await until(() => window.__game.swan85.u > .55); await shot('fly-in');
      await until(() => window.__game.swan85.st === 'swim'); await page.waitForTimeout(5000); R = await S(); console.log(nm, 'swim', JSON.stringify(R));
      await lookAt(R.a[0], R.a[1], 5, .4, .5); await shot('swim');
      await g(() => window.__game.swanAct('heart')); await page.waitForTimeout(3500); R = await S(); await lookAt((R.a[0] + R.b[0]) / 2, (R.a[1] + R.b[1]) / 2, 5, .4 + Math.PI / 2, .45); console.log(nm, 'heart', JSON.stringify(R)); await shot('heart');
      await until(() => window.__game.swan85.act === ''); await g(() => window.__game.swanAct('feed')); await until(() => window.__game.swan85.ap > 1); R = await S(); await lookAt(R.a[0], R.a[1], 5, .4, .5); console.log(nm, 'feed', JSON.stringify(R)); await shot('feed');
      await g(() => window.__game.setSeason(2.85)); await until(() => window.__game.swan85.st === 'leave'); await until(() => window.__game.swan85.u > .3); R = await S(); console.log(nm, 'leave', JSON.stringify(R)); await shot('leave');
      await until(() => window.__game.swan85.st === 'gone'); console.log(nm, 'gone', JSON.stringify(await S()));
      await g(() => window.__game.setSeason(.2)); await until(() => window.__game.swan85.st === 'swim', 200000); console.log(nm, 'back', JSON.stringify(await S()));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/[Лл]ебед[^,]*/g)));
      await g(() => window.__game.setBiome('rock')); await page.waitForTimeout(2000); console.log(nm, 'rock', JSON.stringify(await S()));
    }); await pg.close(); }
};
