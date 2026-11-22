// v102: a rooster at each farm. Forced crow with roosterNow(), then morning: the evening ends and the roosters crow in turn.
// DPR=2 close-ups of the stretch, the wing flaps and the crow.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life102-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '102'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.rooster102)));
      const shot = n => page.screenshot({ path: SP + 'v102-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 30000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.5); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2500); let R = await S(); console.log(nm, 'farms', JSON.stringify(R), 'hens', await g(() => window.__game.hens)); if (!R.n) return;
      let ok = await g(() => window.__game.roosterNow()); R = await S(); console.log(nm, 'crow', ok, JSON.stringify(R)); if (!ok) return;
      await lookAt(R.at[0], R.at[1], 3.2, .5, .32); await shot('a0');
      await until(() => window.__game.rooster102.e > .3); R = await S(); console.log(nm, 'flap', JSON.stringify(R)); await shot('flap');
      await until(() => window.__game.rooster102.e > 1.2); R = await S(); console.log(nm, 'cry', JSON.stringify(R)); await shot('cry');
      await until(() => window.__game.rooster102.crow < 0); R = await S(); console.log(nm, 'done', JSON.stringify(R)); await page.waitForTimeout(1500); await shot('walk');
      // morning: the evening ends, the roosters answer each other
      await lookAt(R.at ? R.at[0] : 14, R.at ? R.at[1] : 16, 16, .5, .8);
      await g(() => window.__game.setEve(.9)); await page.waitForTimeout(1500); await g(() => window.__game.setEve(0)); await page.waitForTimeout(300);
      R = await S(); const c0 = R.crows; console.log(nm, 'dawn', JSON.stringify(R));
      await page.waitForTimeout(1800); await shot('dawn');
      await until(() => window.__game.rooster102.q === 0 && window.__game.rooster102.crow < 0, 20000); R = await S(); console.log(nm, 'dawn done', R.crows - c0 + 1, 'crows', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/петух[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('rooster102')));
    }); await pg.close(); }
};
