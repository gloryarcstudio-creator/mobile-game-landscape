// v231: sun shower. A short warm rain falls on a bright summer day; ripples on the water; often a rainbow after. Forced with sunrainNow().
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life231-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '231'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.sunrain231)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v231-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v231-' + nm + '-' + n + '.json', JSON.stringify(p || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(18, 15, 14, .6, .5); await page.waitForTimeout(3000); console.log(nm, 'before', JSON.stringify(await S()));
      console.log(nm, 'start', await g(() => window.__game.sunrainNow()));
      await until(() => window.__game.sunrain231.k >= 1, 60000); await page.waitForTimeout(500); await shot('shower');
      await lookAt(19, 15.5, 9, .6, .45); await page.waitForTimeout(800); await shot('close');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/грибной[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('sunrain231')));
      await lookAt(18, 15, 20, .6, .3); await until(() => window.__game.sunrain231.st === 'off', 200000); await page.waitForTimeout(6000); await shot('after');
    }); await pg.close(); }
};
