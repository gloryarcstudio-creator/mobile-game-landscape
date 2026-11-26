// v229: poplar fluff. In early summer fluff drifts over the land near the view, settles and gathers in small drifts; rain knocks it
// down. fluffSim(sec) steps only the fluff to fill the ground quickly.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life229-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '229'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.fluff229)));
      const shot = async (n, p) => { const R = await S(); await page.screenshot({ path: SP + 'v229-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v229-' + nm + '-' + n + '.json', JSON.stringify(p || [w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.2); G.setEve(.1); G.weather('clear', 999); });
      await lookAt(16, 16, 14, .6, .5); await page.waitForTimeout(3000); console.log(nm, 'early', JSON.stringify(await S()));
      await g(() => window.__game.setSeason(1.5)); await page.waitForTimeout(1500);
      await until(() => window.__game.fluff229.k > .6, 90000); console.log(nm, 'on', JSON.stringify(await S()));
      await g(() => window.__game.fluffSim(60)); await page.waitForTimeout(800); await shot('air');
      await lookAt(17, 17, 9, .6, .45); await g(() => window.__game.fluffSim(30)); await page.waitForTimeout(800); await shot('ground');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/пух[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('fluff229')));
      await g(() => window.__game.weather('rain', 999)); await page.waitForTimeout(1500); await g(() => window.__game.fluffSim(15)); console.log(nm, 'rain', JSON.stringify(await S()));
      await g(() => { const G = window.__game; G.weather('clear', 999); G.setSeason(1.85); }); await page.waitForTimeout(1500); await g(() => window.__game.fluffSim(40)); console.log(nm, 'late', JSON.stringify(await S()));
    }); await pg.close(); }
};
