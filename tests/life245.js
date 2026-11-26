// v245: cloud shadows drift downwind over the land on clear breezy days. windSet() fixes the wind, cloudShNow() sends one over the view.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life245-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '245'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.cloudsh245)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v245-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v245-' + nm + '-' + n + '.json', JSON.stringify([w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 30 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.setEve(.1); G.weather('clear', 999); G.windSet(2.4, .75); });
      await lookAt(16, 16, 18, .6, .6); await page.waitForTimeout(2500); console.log(nm, 'before', JSON.stringify(await S()));
      console.log(nm, 'now', await g(() => window.__game.cloudShNow())); await page.waitForTimeout(8000); await shot('over');
      await page.waitForTimeout(6000); await shot('move'); await page.waitForTimeout(6000); await shot('move2');
      await lookAt(18, 18, 30, .6, .75); await page.waitForTimeout(8000); await shot('wide');
      await until(() => window.__game.cloudsh245.n >= 3, 120000); await shot('natural');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/тени облаков[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('cloudsh245')));
      await g(() => window.__game.setEve(.8)); await page.waitForTimeout(6000); console.log(nm, 'evening', JSON.stringify(await S()));
      await g(() => { const G = window.__game; G.setEve(.1); G.weather('rain', 999); }); await until(() => window.__game.cloudsh245.k === 0, 60000); console.log(nm, 'rain', JSON.stringify(await S()));
    }); await pg.close(); }
};
