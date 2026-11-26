// v236: glowing sea. On some warm summer nights waves run to the shore as lines of blue sparks. glowseaForce(k) pins it for close-ups.
const fs = require('fs'), SP = require('path').join(__dirname,'shots') + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life236-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '236'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.glowsea236)));
      const shot = async (n) => { const R = await S(); await page.screenshot({ path: SP + 'v236-' + nm + '-' + n + '.png' }); fs.writeFileSync(SP + 'v236-' + nm + '-' + n + '.json', JSON.stringify([w / 2, h / 2])); console.log(nm, n, JSON.stringify(R)); return R; };
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 120000, polling: 50 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 120)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.5); G.setEve(.92); G.weather('clear', 999); });
      await lookAt(18, 22, 12, .6, .55); await page.waitForTimeout(3000); console.log(nm, 'natural', JSON.stringify(await S()));
      await g(() => window.__game.glowseaForce(1)); await until(() => window.__game.glowsea236.k > .9, 60000); await page.waitForTimeout(300); await shot('view');
      let R = await S(); if (R.at) await lookAt(R.at[0], R.at[1], 6, .6, .6); await page.waitForTimeout(800); await shot('close');
      await page.waitForTimeout(900); await shot('close2');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/море[^,]*/g)), 'obs', await g(() => window.__game.obs.seen.includes('glowsea236')));
      await g(() => window.__game.glowseaForce(0)); await until(() => window.__game.glowsea236.lit === 0, 60000); console.log(nm, 'off', JSON.stringify(await S()));
      await g(() => { window.__game.glowseaForce(-1); window.__game.setEve(.1); }); await page.waitForTimeout(1500); console.log(nm, 'day', JSON.stringify(await S()));
    }); await pg.close(); }
};
