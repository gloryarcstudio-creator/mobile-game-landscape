// v79: sea turtles. Sand biome, summer: a turtle swims to a beach near the view, digs (sand puffs), lays, covers (mound), swims away;
// the nest hatches (forced) and five hatchlings run to the sea. Meadow: no turtles. DPR=2 gives close-ups.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life79-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = () => g(() => JSON.stringify(window.__game.turtle79));
      const shot = n => page.screenshot({ path: SP + 'v79-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setBiome('sand'); G.setSeason(1.4); G.setEve(0); G.weather('clear', 999); });
      await lookAt(20, 20, 22, .3, .6); await page.waitForTimeout(4000);
      console.log(nm, 'sand summer', await S(), 'spot', await g(() => window.__game.turtleNow()));
      await until(() => window.__game.turtle79.st === 'swim'); const R = JSON.parse(await S()); console.log(nm, 'swim', JSON.stringify(R));
      await lookAt(R.s[0] + .5, R.s[1] + .5, 8, .3, .8);
      await until(() => window.__game.turtle79.st === 'dig'); await page.waitForTimeout(1500); console.log(nm, 'dig', await S()); await shot('dig');
      await until(() => window.__game.turtle79.st === 'turn'); await page.waitForTimeout(800); console.log(nm, 'nest', await S()); await shot('nest');
      await until(() => window.__game.turtle79.st === 'away' || window.__game.turtle79.st === 'off'); console.log(nm, 'away', await S());
      console.log(nm, 'hatch', await g(() => window.__game.turtleHatch())); await until(() => window.__game.turtle79.shown >= 3, 60000); await page.waitForTimeout(1200); console.log(nm, 'babies', await S()); await shot('babies');
      await until(() => window.__game.turtle79.babies === 0, 150000); console.log(nm, 'babies in the sea', await S(), 'chron', await g(() => (window.__game.chron || []).toString().match(/череп[^,]*/g)));
      await g(() => window.__game.setBiome('meadow')); await page.waitForTimeout(2500); console.log(nm, 'meadow', await S());
    }); await pg.close(); }
};
