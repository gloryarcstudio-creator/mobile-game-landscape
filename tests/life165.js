// v165: spinning tops: two kids squat on a lawn cell and launch tops that hum, drift, clack, fall over and are picked up again.
// Forced with topNow(); DPR=2 close-ups centred on the play cell.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life165-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '165'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.top165)));
      const shot = n => page.screenshot({ path: SP + 'v165-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 100)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(0); G.weather('clear', 999); });
      await page.waitForTimeout(2000); let R = await S(); console.log(nm, 'before', JSON.stringify(R));
      let ok = 0; for (let k = 0; k < 30 && ok < 2; k++) { ok += await g(() => window.__game.topNow()); if (ok < 2) await page.waitForTimeout(500); }
      R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.top165.st.includes('spin'), 120000); R = await S(); console.log(nm, 'spin', JSON.stringify(R));
      const c = R.cell, cx = c % 70 + .5, cz = Math.floor(c / 70) + .5;
      await lookAt(cx, cz, 9, .6, .5); await page.waitForTimeout(200); R = await S(); console.log(nm, 's1', JSON.stringify(R)); await shot('s1');
      await until(() => window.__game.top165.kids >= 2 && window.__game.top165.st.filter(s => s === 'spin').length >= 2, 90000); R = await S(); console.log(nm, 'both', JSON.stringify(R)); await shot('s2');
      await until(() => window.__game.top165.st.includes('lie'), 90000); R = await S(); console.log(nm, 'lie', JSON.stringify(R)); await shot('lie');
      await until(() => window.__game.top165.st.includes('wind'), 60000); R = await S(); console.log(nm, 'wind', JSON.stringify(R)); await shot('wind');
      await until(() => window.__game.top165.launches >= 4, 120000); R = await S(); console.log(nm, 'later', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/юлу[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('top165')));
    }); await pg.close(); }
};
