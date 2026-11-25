// v180: feeding the ducks. A resident throws bread crumbs from a low bank, the ducks swim to them, dip and quack.
// Forced with duckfeedNow() (the ducks live near the hall); DPR=2 close-ups of throwing, ducks at the crumbs and a dip, from two sides.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life180-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '180'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.duckfeed180)));
      const shot = n => page.screenshot({ path: SP + 'v180-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      const ok = await g(() => window.__game.duckfeedNow()) === 1; R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.duckfeed180.st === 'throw', 120000); R = await S(); console.log(nm, 'throw', JSON.stringify(R));
      const yaw = -R.a + 1.2;
      await lookAt(R.stand[0] + Math.sin(R.a) * .5, R.stand[1] + Math.cos(R.a) * .5, 6, yaw, .5);
      await until(() => window.__game.duckfeed180.thrown >= 2, 30000); await page.waitForTimeout(300); R = await S(); console.log(nm, 'thrown', JSON.stringify(R)); await shot('throw');
      await until(() => window.__game.duckfeed180.eaten >= 1, 60000); R = await S(); console.log(nm, 'eat1', JSON.stringify(R)); await shot('eat');
      await lookAt(R.stand[0] + Math.sin(R.a) * .5, R.stand[1] + Math.cos(R.a) * .5, 6, yaw + 1.6, .5); await page.waitForTimeout(600); R = await S(); console.log(nm, 'side2', JSON.stringify(R)); await shot('side2');
      await until(() => window.__game.duckfeed180.st === 'off', 120000); R = await S(); console.log(nm, 'end', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/уток[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('duckfeed180')));
    }); await pg.close(); }
};
