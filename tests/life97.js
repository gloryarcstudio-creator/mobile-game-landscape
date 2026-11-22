// v97: a sailing boat runs along open water near the view on breezy days, the sail out to leeward, heeling; turns about and sails back.
// Forced with sailNow() (the game sends one every few minutes of fitting weather). DPR=2 close-ups while sailing, turning and on the way back.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life97-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sail97)));
      const shot = n => page.screenshot({ path: SP + 'v97-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 200 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      let ok = false;
      for (const [x, z] of [[22, 22], [16, 16], [26, 14], [12, 26]]) { await lookAt(x, z, 26, .4, .86); await page.waitForTimeout(1500); for (let k = 0; k < 5 && !ok; k++) { ok = await g(() => window.__game.sailNow()); if (!ok) await page.waitForTimeout(800); } if (ok) break; }
      let R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (!ok) return;
      await until(() => window.__game.sail97.k > .95 && window.__game.sail97.s > 2, 90000); R = await S(); console.log(nm, 'sail', JSON.stringify(R));
      await shot('wide');
      await lookAt(R.at[0], R.at[1], 9, R.ry + Math.PI / 2, .5); await page.waitForTimeout(100); await shot('side'); R = await S();
      await lookAt(R.at[0], R.at[1], 9, R.ry + Math.PI * .8, .6); await page.waitForTimeout(100); await shot('front');
      await until(() => window.__game.sail97.turn > 0, 120000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'turn', JSON.stringify(R));
      await lookAt(R.at[0], R.at[1], 9, .4, .6); await page.waitForTimeout(100); await shot('turn');
      await until(() => window.__game.sail97.leg === 1 && window.__game.sail97.s > 2, 60000); R = await S(); console.log(nm, 'back', JSON.stringify(R));
      await lookAt(R.at[0], R.at[1], 9, R.ry - Math.PI / 2, .5); await page.waitForTimeout(100); await shot('back');
      await until(() => !window.__game.sail97.on, 150000); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/парусом[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sail97')));
    }); await pg.close(); }
};
