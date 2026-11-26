// v237: a moose swims across water near the view: back, raised head and antlers above the water, shakes off on the far bank. mooseSwimNow() starts one.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life237-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '237'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.mooseswim237)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v237-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v237-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.05); G.weather('clear', 999); });
      let ok = 0;
      for (const [x, z] of [[16, 16], [22, 22], [12, 26], [26, 14], [20, 30], [30, 24]]) { await lookAt(x, z, 14, .6, .55); await page.waitForTimeout(800); for (let k = 0; k < 4 && ok !== 1; k++) ok = await g(() => window.__game.mooseSwimNow()); console.log(nm, 'try', x, z, ok); if (ok === 1) break; }
      let R = await S(); console.log(nm, 'start', JSON.stringify(R)); if (ok !== 1) return;
      await until(() => window.__game.mooseswim237.k > .95, 30000); R = await S(); await lookAt(R.at[0], R.at[1], 8, R.ry + Math.PI / 2, .5); await shot('bank');
      await until(() => window.__game.mooseswim237.w > .95, 60000); await page.waitForTimeout(1500); R = await S();
      await lookAt(R.at[0], R.at[1], 6, R.ry + Math.PI / 2, .45); await shot('swim');
      R = await S(); await lookAt(R.at[0], R.at[1], 5, R.ry + Math.PI * .8, .4); await shot('front');
      await until(() => window.__game.mooseswim237.st === 'shake', 200000); await page.waitForTimeout(600); R = await S();
      await lookAt(R.at[0], R.at[1], 6, R.ry + Math.PI / 2, .45); await shot('shake');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/Лось впервые[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('mooseswim237')));
      await until(() => !window.__game.mooseswim237.on, 120000); console.log(nm, 'end', JSON.stringify(await S()));
    }); await pg.close(); }
};
