// v232: morning dew. Dew beads and glints on the grass near the view on clear summer mornings. dewForce(k) pins the dew for close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life232-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '232'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.dew232)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v232-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v232-' + nm + '-' + n + '.json', JSON.stringify(p || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.25); G.setEve(.05); G.weather('clear', 999); });
      await lookAt(12, 26, 14, .6, .5); await page.waitForTimeout(3000); console.log(nm, 'natural', JSON.stringify(await S()));
      await g(() => window.__game.dewForce(1)); await until(() => window.__game.dew232.k > .9, 60000); await page.waitForTimeout(500); await shot('view');
      await lookAt(12.5, 26.5, 8, .6, .55); await page.waitForTimeout(1200); await shot('close');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/роса[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('dew232')));
      await g(() => window.__game.dewForce(0)); await until(() => window.__game.dew232.beads === 0, 60000); console.log(nm, 'dry', JSON.stringify(await S()));
      await g(() => window.__game.dewForce(-1)); await page.waitForTimeout(1000); console.log(nm, 'free', JSON.stringify(await S()));
    }); await pg.close(); }
};
