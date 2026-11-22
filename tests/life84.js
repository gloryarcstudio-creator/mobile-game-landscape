// v84: a brown bear at the forest edge: walks with two cubs (spring/early summer), rears and growls, sleeps in a den in winter, wakes in spring.
// Jungle: none. DPR=2 close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life84-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.bear84));
      const shot = n => page.screenshot({ path: SP + 'v84-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.2); G.setEve(0); G.weather('clear', 999); });
      await lookAt(15, 35, 26, .4, .6); await page.waitForTimeout(3000); await g(() => window.__game.bearNow());
      await until(() => window.__game.bear84.st !== 'off'); await until(() => window.__game.bear84.vis > .9); let R = JSON.parse(await S()); console.log(nm, 'walk', JSON.stringify(R));
      await lookAt(R.at[0], R.at[1], 6, .4, .55); await page.waitForTimeout(1200); R = JSON.parse(await S()); await lookAt(R.at[0], R.at[1], 6, .4, .55); await shot('walk');
      await until(() => ['walk', 'sniff'].includes(window.__game.bear84.st)); await g(() => window.__game.bearRear()); await until(() => window.__game.bear84.rear > .9); R = JSON.parse(await S());
      await lookAt(R.at[0], R.at[1], 6, .4 + Math.PI / 2, .45); await page.waitForTimeout(300); console.log(nm, 'rear', await S()); await shot('rear');
      // winter: to the den
      await g(() => window.__game.setSeason(3.5)); await until(() => window.__game.bear84.st === 'den', 200000); R = JSON.parse(await S()); console.log(nm, 'den', JSON.stringify(R));
      await lookAt(R.den[0] + .5, R.den[1] + .5, 6, .4, .55); await page.waitForTimeout(2500); await shot('den');
      // spring: wakes with cubs
      await g(() => window.__game.setSeason(.3)); await until(() => window.__game.bear84.st !== 'den', 200000); await until(() => window.__game.bear84.vis > .9); R = JSON.parse(await S());
      await page.waitForTimeout(4000); R = JSON.parse(await S()); await lookAt(R.at[0], R.at[1], 6, .4, .55); console.log(nm, 'wake', JSON.stringify(R)); await shot('wake');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/медвед[^,]*/g)));
      await g(() => window.__game.setBiome('jungle')); await page.waitForTimeout(2000); console.log(nm, 'jungle', await S());
      await g(() => window.__game.setBiome('rock')); await g(() => window.__game.bearNow()); await page.waitForTimeout(8000); console.log(nm, 'rock', await S());
    }); await pg.close(); }
};
