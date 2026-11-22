// v93: the lamplighter. At dusk the lanterns near the view stay dark; a resident with a long pole walks from one to the next and lights them.
// The test looks at the densest lantern cluster, brings the evening (setEve), follows the lamplighter with close-ups, then ends the evening.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life93-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.lamp93)));
      const shot = n => page.screenshot({ path: SP + 'v93-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      // the test save has no lanterns: put six around the village square (lanterns are free decor; residents walk among them)
      const C = await g(() => { const G = window.__game, P = []; for (const [i, j] of [[16, 11], [19, 13], [20, 17], [17, 20], [13, 19], [11, 16]]) { for (let r = 0; r <= 3; r++) { const q = G.freeInland(i, j, r); if (q && G.putDecor(q[0], q[1], 'lantern')) { P.push(q); break; } } } const L = G.decor().filter(d => d[2] === 11); return [[16, 16], P, L.length]; });
      console.log(nm, 'cluster', JSON.stringify(C));
      const cx = C[0][0] + .5, cz = C[0][1] + .5;
      await lookAt(cx, cz, 22, .5, .86); await page.waitForTimeout(2500); await shot('day');
      await g(() => window.__game.setEve(.75)); await page.waitForTimeout(1500);
      let R = await S(); console.log(nm, 'start', JSON.stringify(R));
      await shot('dark');
      if (R.f) { await lookAt(R.f[0], R.f[1], 10, .5, .7); await page.waitForTimeout(500); await shot('walk'); }
      await until(() => window.__game.lamp93.st === 'light', 60000); await page.waitForTimeout(700); R = await S(); console.log(nm, 'light1', JSON.stringify(R));
      if (R.f) { await lookAt(R.f[0], R.f[1], 9, .5, .62); await page.waitForTimeout(250); await shot('light1'); await lookAt(R.f[0], R.f[1], 9, .5 + Math.PI / 2, .62); await page.waitForTimeout(250); await shot('light1b'); }
      await until(() => window.__game.lamp93.done >= 2 && window.__game.lamp93.st === 'light', 60000); await page.waitForTimeout(900); R = await S(); console.log(nm, 'light2', JSON.stringify(R));
      if (R.f) { await lookAt(R.f[0], R.f[1], 9, .5 + Math.PI, .62); await page.waitForTimeout(200); await shot('light2'); }
      await lookAt(cx, cz, 22, .5, .86); await page.waitForTimeout(400); await shot('mid'); R = await S(); console.log(nm, 'mid', JSON.stringify(R));
      await until(() => window.__game.lamp93.st === 'off', 150000); await page.waitForTimeout(1500); R = await S(); console.log(nm, 'after', JSON.stringify(R));
      await shot('lit');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Фонарщик[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('lamp93')));
      await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500); console.log(nm, 'day', JSON.stringify(await S()));
      await g(() => window.__game.setEve(.75)); await page.waitForTimeout(1500); console.log(nm, 'again', JSON.stringify(await S()));
    }); await pg.close(); }
};
