// v90: the moon path: on a clear evening the moon's reflection and a column of glints lie on the sea; phases full, half, crescent, new.
// moonSpot() moves the view to a coast where the moon falls on water; moonNow(p) forces the phase. DPR=2.
const fs = require('fs'), SP = (process.env.SHOTS || require('path').join(__dirname, 'shots')) + '/';
module.exports = async (run) => {
  const save = fs.readFileSync(__dirname + '/latesave70.json', 'utf8');
  for (const [nm, w, h] of [['l', 844, 390], ['p', 390, 844]].filter(v => !process.env.ONLY || process.env.ONLY.split(',').includes(v[0]))) {
    const pg = await run('life90-' + nm, w, h, async (page) => {
      await page.evaluate(s => { localStorage.clear(); localStorage.setItem('living-landscape-proto-v4', s); localStorage.setItem('living-landscape-proto-v3-gfx', 'high'); localStorage.setItem('living-landscape-proto-v3-ver', '99'); localStorage.setItem('living-landscape-proto-v3-seen', '1'); }, save);
      await page.reload(); await page.waitForTimeout(7000);
      const g = (f, a) => page.evaluate(f, a), S = async () => JSON.parse(await g(() => JSON.stringify(window.__game.moon90)));
      const shot = n => page.screenshot({ path: SP + 'v90-' + nm + '-' + n + '.png' });
      const lookAt = (x, z, d, yaw, pitch) => g(([x, z, d, yaw, pitch]) => { const G = window.__game; G.cam.tx = x; G.cam.tz = z; G.cam.dist = d; G.cam.yaw = yaw; G.cam.pitch = pitch; G.applyCam(); }, [x, z, d, yaw, pitch]);
      const until = (cond, ms) => page.waitForFunction(cond, null, { timeout: ms || 150000, polling: 250 }).catch(() => console.log(nm, 'timeout', cond.toString().slice(6, 90)));
      await g(() => { for (const id of ['help', 'news', 'toast', 'finale', 'journal', 'hint']) { const e = document.getElementById(id); if (e) e.hidden = true; } const G = window.__game; G.setSeason(1.3); G.weather('clear', 999); G.setEve(1); });
      await lookAt(20, 14, 27, .5, .86); await page.waitForTimeout(1500);
      const spot = await g(() => window.__game.moonSpot()); console.log(nm, 'spot', JSON.stringify(spot));
      for (const [ph, tag] of [[4, 'full'], [2, 'half'], [1, 'cres'], [0, 'new']]) { await g(p => window.__game.moonNow(p), ph); await page.waitForTimeout(1800); console.log(nm, tag, JSON.stringify(await S())); if (ph) await shot(tag); }
      await g(() => { const G = window.__game; G.moonNow(4); G.cam.dist = 15; G.applyCam(); G.moonSpot(); }); await page.waitForTimeout(1800); console.log(nm, 'close', JSON.stringify(await S())); await shot('close');
      await g(() => window.__game.setEve(0)); await page.waitForTimeout(1500); console.log(nm, 'day', JSON.stringify(await S()));
      await g(() => { const G = window.__game; G.setSeason(3.2); G.setEve(1); }); await page.waitForTimeout(2500); console.log(nm, 'winter', JSON.stringify(await S())); await shot('winter');
      console.log(nm, 'chron', await g(() => (window.__game.chron || []).toString().match(/полная луна/g)), 'obs', await g(() => window.__game.obs.seen.includes('moon90')));
    }); await pg.close(); }
};
