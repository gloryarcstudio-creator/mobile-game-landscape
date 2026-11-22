// v81: the kite festival. Summer, strong wind: the festival starts, children run out, up to 10 kites fly; calm summer: none starts.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life81-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.kitefest81));
      const shot = n => page.screenshot({ path: SP + 'v81-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 500 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.windSet(1.2, .2); });
      await lookAt(14, 12, 26, .3, .5); await page.waitForTimeout(3000);
      console.log(nm, 'calm summer', await S());
      await g(() => window.__game.windSet(1.2, .85)); console.log(nm, 'start', await g(() => window.__game.kiteFestNow()), await S());
      await until(() => window.__game.kitefest81.kites >= 5); await page.waitForTimeout(1500); console.log(nm, 'festival', await S()); await shot('fest');
      await until(() => window.__game.kitefest81.kites >= 7, 90000); console.log(nm, 'more', await S()); await shot('fest2');
      await until(() => !window.__game.kitefest81.on, 300000); await page.waitForTimeout(2000); console.log(nm, 'after', await S(), 'chron', await g(() => (window.__game.chron || []).toString().includes('змеев')));
    }); await pg.close(); }
};
