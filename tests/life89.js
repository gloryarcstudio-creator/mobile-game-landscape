// v89: a housewarming: residents walk to a house, hop in front of it, confetti from the roof, then they go back to their day.
// Forced with houseNow() (a new house calls the same hwStart from finishBuilding). DPR=2 close-up.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life89-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.house89)));
      const shot = n => page.screenshot({ path: SP + 'v89-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await lookAt(20, 14, 20, .4, .6); await page.waitForTimeout(3000);
      let n = 0; for (let k = 0; k < 6 && !n; k++) { n = await g(() => window.__game.houseNow()); if (!n) await page.waitForTimeout(3000); }
      let R = await S(); console.log(nm, 'start', n, JSON.stringify(R));
      await lookAt(R.at[0], R.at[2], 9, .3, .72); await until(() => window.__game.house89.arr); await page.waitForTimeout(700); R = await S(); console.log(nm, 'party', JSON.stringify(R)); await shot('party');
      await page.waitForTimeout(1500); await lookAt(R.at[0], R.at[2], 9, .3 + Math.PI, .72); await page.waitForTimeout(800); await shot('party2');
      await until(() => window.__game.house89.t <= 0 && window.__game.house89.there === 0, 200000); console.log(nm, 'after', JSON.stringify(await S()), 'chron', await g(() => (window.__game.chron || []).toString().match(/новоселье/g)));
    }); await pg.close(); }
};
