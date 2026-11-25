// v144: a turkey at each farm displays: the tail rises into a fan, the body puffs, the wings droop, it turns and gobbles; it answers the rooster.
// Forced with turkeyNow(); DPR=2 close-ups of the walking turkey, the opening fan, the full display; then a rooster crow and the answer.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life144-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '144'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.turkey144)));
      const shot = n => page.screenshot({ path: SP + 'v144-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 30000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'farms', JSON.stringify(R)); if (!R.n) return;
      await g(() => { window.__game.turkey144; }); await lookAt(R.at[0], R.at[1], 3.2, .5, .32); await page.waitForTimeout(400); await shot('walk');
      await until(() => window.__game.turkey144.d < 0, 20000);
      let ok = await g(() => window.__game.turkeyNow()); R = await S(); console.log(nm, 'show', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.at[0], R.at[1], 3.2, .5, .32);
      await until(() => window.__game.turkey144.e > .3); R = await S(); console.log(nm, 'rise', JSON.stringify(R)); await shot('rise');
      await until(() => window.__game.turkey144.e > 1.2); R = await S(); console.log(nm, 'fan', JSON.stringify(R)); await shot('fan');
      await until(() => window.__game.turkey144.e > 3); R = await S(); console.log(nm, 'turn', JSON.stringify(R)); await lookAt(R.at[0], R.at[1], 3.2, 2.2, .3); await page.waitForTimeout(200); await shot('turn');
      await until(() => window.__game.turkey144.d < 0); R = await S(); console.log(nm, 'done', JSON.stringify(R)); await page.waitForTimeout(800); await shot('after');
      const s0 = R.shows; console.log(nm, 'rooster', await g(() => window.__game.roosterNow())); await page.waitForFunction(s0 => window.__game.turkey144.shows > s0, s0, { timeout: 40000, polling: 50 }).catch(() => console.log(nm, 'timeout answer')); R = await S(); console.log(nm, 'answer', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/индюк[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('turkey144')));
    }); await pg.close(); }
};
