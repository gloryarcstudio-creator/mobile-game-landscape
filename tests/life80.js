// v80: tumbleweeds. Sand biome, summer, strong wind: three twig balls roll past the view, hop up steps, end in the sea or fade;
// calm wind and the green valley: none. DPR=2 gives the close-up 'roll'.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life80-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.tumble80));
      const shot = n => page.screenshot({ path: SP + 'v80-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setBiome('sand'); G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); G.windSet(1.2, .85); });
      await lookAt(16, 12, 15, .3, .7); await page.waitForTimeout(3000);
      console.log(nm, 'windy sand', await S());
      for (let k = 0; k < 3; k++) console.log(nm, 'spawn', await g(() => window.__game.tumbleNow()));
      await page.waitForTimeout(2500); console.log(nm, "rolling", await S()); await shot('roll');
      await page.waitForTimeout(4000); console.log(nm, 'later', await S()); await shot('later');
      await until(() => window.__game.tumble80.hops > 0 || window.__game.tumble80.sea > 0, 90000); console.log(nm, 'hop/sea', await S());
      await until(() => window.__game.tumble80.n === 0, 150000); console.log(nm, 'gone', await S(), 'chron', await g(() => (window.__game.chron || []).toString().includes('перекати')));
      await g(() => window.__game.windSet(1.2, .2)); await page.waitForTimeout(1500); console.log(nm, 'calm', await S());
      await g(() => { window.__game.windSet(1.2, .85); window.__game.setBiome('meadow'); }); await page.waitForTimeout(2500); console.log(nm, 'meadow', await S());
    }); await pg.close(); }
};
