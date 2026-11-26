// v235: an ice yacht races across a frozen pond on a windy winter day. iceyachtNow() starts one on any frozen pond.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life235-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '235'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.iceyacht235)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v235-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v235-' + nm + '-' + n + '.json', JSON.stringify(R.scr || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(3.5); G.setEve(0); G.weather('clear', 999); });
      await until(() => window.__game.iceyacht235.ice, 60000); await page.waitForTimeout(1500); console.log(nm, 'winter', JSON.stringify(await S()));
      let ok = 0; for (let k = 0; k < 6 && ok !== 1; k++) { ok = await g(() => window.__game.iceyachtNow()); if (ok !== 1) await page.waitForTimeout(1000); }
      let R = await S(); console.log(nm, 'start', ok, JSON.stringify(R)); if (ok !== 1) return;
      await lookAt(R.at[0], R.at[1], 12, R.ry + Math.PI / 2, .55); await until(() => window.__game.iceyacht235.v > 1, 20000); R = await S();
      await lookAt(R.at[0], R.at[1], 7, R.ry + Math.PI / 2, .5); await shot('run');
      await until(() => window.__game.iceyacht235.turn > .5, 20000); R = await S(); await lookAt(R.at[0], R.at[1], 6, R.ry + Math.PI * .7, .5); await shot('turn');
      await until(() => { const r = window.__game.iceyacht235; return r.leg === 1 && r.v > .9; }, 20000); R = await S();
      await lookAt(R.at[0], R.at[1], 5, R.ry - Math.PI * .35, .45); await shot('back');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/буер[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('iceyacht235')));
      await until(() => !window.__game.iceyacht235.on, 30000); console.log(nm, 'end', JSON.stringify(await S()));
    }); await pg.close(); }
};
